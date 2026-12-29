using System.Collections.Generic;
using UnityEngine;

namespace RealisticMelting
{
	public class CellPhysics : MonoBehaviour
	{
		private GameObject m_CrustHolder;
		private readonly List<BoxCollider2D> m_Boxes = new List<BoxCollider2D>(256);
		private readonly List<int> m_Row = new List<int>(256);
		private readonly Dictionary<int, List<int>> m_Rows = new Dictionary<int, List<int>>(128);
		private readonly List<PhysicalBehaviour> m_Candidates = new List<PhysicalBehaviour>(64);
		private readonly List<Run> m_Runs = new List<Run>(512);

		private struct Run
		{
			public int Row;
			public int Left;
			public int Right;

			public Run(int row, int left, int right)
			{
				Row = row;
				Left = left;
				Right = right;
			}
		}

		private static int CompareRuns(Run a, Run b)
		{
			if (a.Left != b.Left)
			{
				return a.Left.CompareTo(b.Left);
			}

			if (a.Right != b.Right)
			{
				return a.Right.CompareTo(b.Right);
			}

			return a.Row.CompareTo(b.Row);
		}

		private PhysicsMaterial2D m_Surface;

		private int m_Step;

		private int m_CrustSum;

		private void Awake()
		{
			BuildCrustHolder();

			m_Surface = new PhysicsMaterial2D("MoltenCrust");
			m_Surface.bounciness = Mathf.Max(0f, MeltConfig.Current.SolidBounciness);
			m_Surface.friction = 0.75f;
		}

		private void BuildCrustHolder()
		{
			m_CrustHolder = new GameObject("SolidifiedMetalCrust");
			m_CrustHolder.layer = 9;

			m_CrustHolder.AddComponent<Optout>();

			Rigidbody2D body = m_CrustHolder.AddComponent<Rigidbody2D>();
			body.bodyType = RigidbodyType2D.Static;

			m_Boxes.Clear();
			m_CrustSum = 0;
		}

		private void FixedUpdate()
		{
			if (m_CrustHolder == null)
			{
				BuildCrustHolder();
			}

			if (CellWorld.Count == 0)
			{
				if (m_Boxes.Count > 0)
				{
					HideBoxes(0);
				}

				return;
			}

			m_Step++;

			MeltConfig config = MeltConfig.Current;

			int every = Mathf.Max(1, config.ColliderRefreshSteps);

			if (config.CrustHasCollision
				&& (CellWorld.CrustDirty || m_Step % (every * 4) == 0)
				&& m_Step % every == 0)
			{
				RebuildCrust(config);
				CellWorld.CrustDirty = false;
			}

			ApplyToObjects(config);
		}

		private void RebuildCrust(MeltConfig config)
		{
			foreach (KeyValuePair<int, List<int>> pair in m_Rows)
			{
				pair.Value.Clear();
			}

			int count = CellWorld.Count;
			int sum = 0;

			for (int i = 0; i < count; i++)
			{
				if (CellWorld.State[i] != CellWorld.Frozen
					&& CellWorld.Temperature[i]
						> CellWorld.MeltPoint[i] * Mathf.Clamp(config.CrustCollisionBelow, 0.2f, 3f))
				{
					continue;
				}

				int row = CellWorld.Y[i];
				List<int> cells;

				if (!m_Rows.TryGetValue(row, out cells))
				{
					cells = new List<int>(64);
					m_Rows[row] = cells;
				}

				cells.Add(CellWorld.X[i]);

				sum += (CellWorld.X[i] * 73856093) ^ (row * 19349663);
			}

			if (config.SkipStaticColliders && sum == m_CrustSum && m_Boxes.Count > 0)
			{
				return;
			}

			m_CrustSum = sum;

			float cell = CellWorld.CellSize;
			int used = 0;
			int budget = Mathf.Max(16, config.MaxColliders);

			m_Runs.Clear();

			foreach (KeyValuePair<int, List<int>> pair in m_Rows)
			{
				List<int> cells = pair.Value;

				if (cells.Count == 0)
				{
					continue;
				}

				m_Row.Clear();
				m_Row.AddRange(cells);
				m_Row.Sort();

				int runStart = m_Row[0];
				int previous = m_Row[0];

				for (int n = 1; n <= m_Row.Count; n++)
				{
					bool end = n == m_Row.Count;
					int current = end ? 0 : m_Row[n];

					if (end || current != previous + 1)
					{
						m_Runs.Add(new Run(pair.Key, runStart, previous));

						runStart = current;
					}

					previous = current;
				}
			}

			if (config.MergeColliders && m_Runs.Count > 1)
			{
				m_Runs.Sort(CompareRuns);

				int index = 0;

				while (index < m_Runs.Count && used < budget)
				{
					Run first = m_Runs[index];
					int height = 1;
					int next = index + 1;

					while (next < m_Runs.Count)
					{
						Run other = m_Runs[next];

						if (other.Left != first.Left
							|| other.Right != first.Right
							|| other.Row != first.Row + height)
						{
							break;
						}

						height++;
						next++;
					}

					int length = first.Right - first.Left + 1;

					BoxCollider2D box = GetBox(used);
					box.enabled = true;
					box.size = new Vector2(length * cell, height * cell);
					box.offset = new Vector2(
						(first.Left + length * 0.5f) * cell,
						(first.Row + height * 0.5f) * cell);

					used++;
					index = next;
				}
			}
			else
			{
				for (int n = 0; n < m_Runs.Count && used < budget; n++)
				{
					Run run = m_Runs[n];
					int length = run.Right - run.Left + 1;

					BoxCollider2D box = GetBox(used);
					box.enabled = true;
					box.size = new Vector2(length * cell, cell);
					box.offset = new Vector2(
						(run.Left + length * 0.5f) * cell,
						(run.Row + 0.5f) * cell);

					used++;
				}
			}

			HideBoxes(used);
		}

		private BoxCollider2D GetBox(int index)
		{
			while (m_Boxes.Count <= index)
			{
				BoxCollider2D box = m_CrustHolder.AddComponent<BoxCollider2D>();
				box.enabled = false;
				box.sharedMaterial = m_Surface;
				m_Boxes.Add(box);
			}

			return m_Boxes[index];
		}

		private void HideBoxes(int from)
		{
			for (int i = from; i < m_Boxes.Count; i++)
			{
				if (m_Boxes[i] != null && m_Boxes[i].enabled)
				{
					m_Boxes[i].enabled = false;
				}
			}
		}

		private void ApplyToObjects(MeltConfig config)
		{
			if (Global.main == null || Global.main.PhysicalObjectsInWorldByTransform == null)
			{
				return;
			}

			float cell = CellWorld.CellSize;
			float dt = Time.fixedDeltaTime;
			float resistance = MeltStyles.Resistance(MeltRuntime.CurrentStyle);
			float maxSink = Mathf.Max(0.05f, config.MaxSinkSpeed) / Mathf.Max(0.1f, resistance);

			m_Candidates.Clear();

			foreach (PhysicalBehaviour phys in Global.main.PhysicalObjectsInWorldByTransform.Values)
			{
				if (phys == null || phys.rigidbody == null)
				{
					continue;
				}

				if (phys.rigidbody.bodyType != RigidbodyType2D.Dynamic)
				{
					continue;
				}

				if (!MeltUtils.HasCollision(phys))
				{
					continue;
				}

				m_Candidates.Add(phys);
			}

			for (int n = 0; n < m_Candidates.Count; n++)
			{
				PhysicalBehaviour phys = m_Candidates[n];

				if (phys == null || phys.rigidbody == null)
				{
					continue;
				}

				Vector2[] points = phys.LocalColliderGridPoints;

				if (points == null)
				{
					continue;
				}

				int length = Mathf.Min(phys.LocalGridPointLength, points.Length);

				if (length <= 0)
				{
					continue;
				}

				int submerged = 0;
				float heat = 0f;
				Vector2 centre = Vector2.zero;

				for (int p = 0; p < length; p++)
				{
					Vector2 world = phys.transform.TransformPoint(points[p]);
					int slot;

					if (!CellWorld.TryGetCell(CellWorld.ToCell(world.x), CellWorld.ToCell(world.y), out slot))
					{
						continue;
					}

					if (CellWorld.State[slot] != CellWorld.Molten)
					{
						continue;
					}

					submerged++;
					heat += CellWorld.Temperature[slot];
					centre += world;

					if (config.ObjectsDisplaceMelt
						&& (phys.rigidbody.velocity.sqrMagnitude > 0.04f
							|| !CellWorld.IsInterior(CellWorld.X[slot], CellWorld.Y[slot])))
					{
						CellWorld.Displace(slot);
					}
				}

				if (submerged == 0)
				{
					continue;
				}

				float ratio = Mathf.Clamp01((float)submerged / length);
				float average = heat / submerged;
				centre /= submerged;

				Rigidbody2D body = phys.rigidbody;

				body.AddForce(-config.Buoyancy * resistance * ratio * body.mass * Physics2D.gravity);

				Vector2 drag = -config.DragStrength * resistance * ratio * body.mass * body.velocity * dt;
				body.AddForceAtPosition(drag, centre, ForceMode2D.Impulse);

				body.angularVelocity *= 1f - Mathf.Clamp01(config.Dampening * resistance * ratio * dt * 6f);

				Vector2 velocity = body.velocity;
				float limit = maxSink / Mathf.Max(0.15f, ratio);

				if (velocity.y < -limit)
				{
					velocity.y = -limit;
				}

				float sideLimit = limit * 1.5f;

				if (velocity.x > sideLimit)
				{
					velocity.x = sideLimit;
				}
				else if (velocity.x < -sideLimit)
				{
					velocity.x = -sideLimit;
				}

				body.velocity = velocity;

				if (phys.SimulateTemperature)
				{
					float transfer = Mathf.Clamp01(config.SubmergedHeatTransfer * ratio);
					phys.Temperature = Mathf.Lerp(phys.Temperature, average, transfer);

					CellWorld.AddHeat(centre, cell * 3f, -average * transfer * 0.02f);

					if (config.IgniteOnContact && average > 500f)
					{
						phys.Ignite();
					}
				}
			}
		}

		private void OnDestroy()
		{
			if (m_CrustHolder != null)
			{
				Object.Destroy(m_CrustHolder);
			}
		}
	}
}
