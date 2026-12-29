using System.Collections.Generic;
using UnityEngine;

namespace RealisticMelting
{
	public class MeltBody : MonoBehaviour
	{
		public float MeltingPointOverride = -1f;
		public bool MeltingEnabled = true;

		[SkipSerialisation]
		private PhysicalBehaviour m_Phys;

		[SkipSerialisation]
		private SpriteRenderer m_Renderer;

		[SkipSerialisation]
		private LimbBehaviour m_Limb;

		private float m_MeltingPoint;
		private bool m_MenuAdded;

		[SkipSerialisation]
		private float m_BaseDrag;

		[SkipSerialisation]
		private float m_BaseAngularDrag;

		[SkipSerialisation]
		private Vector3 m_BaseScale = Vector3.one;

		[SkipSerialisation]
		private float m_Softening = -1f;

		[SkipSerialisation]
		private Collider2D[] m_Colliders;

		[SkipSerialisation]
		private int m_CollisionCheck;

		[SkipSerialisation]
		private bool m_HasCollision = true;

		[SkipSerialisation]
		private bool m_Forced;

		private void Start()
		{
			m_Phys = GetComponent<PhysicalBehaviour>();
			m_Renderer = GetComponent<SpriteRenderer>();
			m_Limb = GetComponent<LimbBehaviour>();

			if (m_Phys == null || m_Renderer == null || m_Renderer.sprite == null)
			{
				Object.Destroy(this);
				return;
			}

			m_MeltingPoint = MeltingPointOverride > 0f
				? MeltingPointOverride
				: MeltConfig.Current.GetMeltingPoint(m_Phys);

			m_BaseScale = transform.localScale;

			if (m_Phys.rigidbody != null)
			{
				m_BaseDrag = m_Phys.rigidbody.drag;
				m_BaseAngularDrag = m_Phys.rigidbody.angularDrag;
			}

			AddContextMenu();
		}

		private void Update()
		{
			if (!MeltingEnabled || m_Phys == null || !MeltRuntime.LavaEnabled)
			{
				return;
			}

			if (m_Limb == null && !HasCollision())
			{
				return;
			}

			MeltConfig config = MeltConfig.Current;

			if (m_Phys.Temperature >= m_MeltingPoint)
			{
				Convert();
				return;
			}

			float fraction = Mathf.Clamp(config.SoftenStartFraction, 0.3f, 0.99f);
			float start = m_MeltingPoint * fraction;
			float band = Mathf.Max(20f, m_MeltingPoint - start);
			float raw = Mathf.Clamp01((m_Phys.Temperature - start) / band);

			Soften(config, raw * raw * (3f - 2f * raw));
		}

		private bool HasCollision()
		{
			if (m_Forced)
			{
				return true;
			}

			if (m_CollisionCheck > 0)
			{
				m_CollisionCheck--;

				return m_HasCollision;
			}

			m_CollisionCheck = 10;
			m_HasCollision = MeltUtils.HasCollision(m_Phys);

			if (!m_HasCollision)
			{
				return false;
			}

			m_HasCollision = false;

			try
			{
				if (m_Colliders == null || m_Colliders.Length == 0)
				{
					m_Colliders = GetComponentsInChildren<Collider2D>(true);
				}

				for (int i = 0; i < m_Colliders.Length; i++)
				{
					Collider2D collider = m_Colliders[i];

					if (collider == null || collider.isTrigger)
					{
						continue;
					}

					if (!collider.enabled || !collider.gameObject.activeInHierarchy)
					{
						continue;
					}

					m_HasCollision = true;
					break;
				}
			}
			catch
			{
				m_HasCollision = true;
			}

			return m_HasCollision;
		}

		private void Soften(MeltConfig config, float amount)
		{
			if (m_Limb != null)
			{
				return;
			}

			if (Mathf.Abs(amount - m_Softening) < 0.02f)
			{
				return;
			}

			m_Softening = amount;

			Rigidbody2D body = m_Phys.rigidbody;

			if (body != null)
			{
				body.drag = m_BaseDrag + config.SoftenDrag * amount;
				body.angularDrag = m_BaseAngularDrag + config.SoftenDrag * 1.5f * amount;
			}

			float swell = Mathf.Clamp(config.SoftenExpand, 0f, 0.5f) * amount;

			transform.localScale = new Vector3(
				m_BaseScale.x * (1f + swell),
				m_BaseScale.y * (1f + swell),
				m_BaseScale.z);

			try
			{
				m_Phys.ResetColliderArray();
			}
			catch
			{
			}
		}

		public void Convert()
		{
			if (!MeltRuntime.Ready)
			{
				MeltRuntime.Ensure();
			}

			if (!MeltRuntime.Ready)
			{
				MeltingEnabled = false;
				return;
			}

			if (m_Limb != null && (!m_Phys.Disintegratable || !m_Phys.Deletable))
			{
				MeltingEnabled = false;
				return;
			}

			MeltConfig config = MeltConfig.Current;
			Sprite sprite = m_Renderer.sprite;

			if (sprite == null)
			{
				Object.Destroy(this);
				return;
			}

			Texture2D texture = null;

			try
			{
				texture = MeltUtils.GetReadable(sprite.texture);
			}
			catch
			{
				texture = null;
			}

			if (texture == null)
			{
				MeltingEnabled = false;
				return;
			}

			Rect textureRect = sprite.textureRect;
			Bounds local = sprite.bounds;
			Bounds world = m_Renderer.bounds;

			int minX = CellWorld.ToCell(world.min.x);
			int maxX = CellWorld.ToCell(world.max.x);
			int minY = CellWorld.ToCell(world.min.y);
			int maxY = CellWorld.ToCell(world.max.y);

			float temperature = Mathf.Max(
				m_Phys.Temperature,
				m_MeltingPoint + Mathf.Max(0f, config.SuperheatOnMelt));
			Color fallback = m_Renderer.color;

			int needed = 0;

			for (int x = minX; x <= maxX; x++)
			{
				for (int y = minY; y <= maxY; y++)
				{
					Color sample;

					if (Sample(x, y, texture, textureRect, local, fallback, out sample))
					{
						needed++;
					}
				}
			}

			if (needed == 0)
			{
				Object.Destroy(this);
				return;
			}

			int perObject = Mathf.Max(200, config.MaxCellsPerObject);

			if (needed > perObject || CellWorld.Count + needed > CellWorld.Capacity)
			{
				MeltingEnabled = false;
				return;
			}

			int placed = 0;

			for (int x = minX; x <= maxX; x++)
			{
				for (int y = minY; y <= maxY; y++)
				{
					Color sample;

					if (!Sample(x, y, texture, textureRect, local, fallback, out sample))
					{
						continue;
					}

					Color32 tint = new Color32(
						(byte)(Mathf.Clamp01(sample.r) * 255f),
						(byte)(Mathf.Clamp01(sample.g) * 255f),
						(byte)(Mathf.Clamp01(sample.b) * 255f),
						255);

					if (CellWorld.Spawn(x, y, temperature, m_MeltingPoint, tint) >= 0)
					{
						placed++;
					}
				}
			}

			if (placed == 0)
			{
				MeltingEnabled = false;
				return;
			}

			Remove();
		}

		private void Remove()
		{
			if (m_Limb == null)
			{
				Object.Destroy(gameObject);
				return;
			}

			MeltingEnabled = false;

			try
			{
				if (!m_Phys.isDisintegrated)
				{
					m_Phys.Disintegrate();
				}
			}
			catch
			{
				gameObject.SetActive(false);
			}
		}

		private bool Sample(
			int x,
			int y,
			Texture2D texture,
			Rect textureRect,
			Bounds local,
			Color fallback,
			out Color colour)
		{
			colour = fallback;

			Vector2 world = CellWorld.ToWorld(x, y);
			Vector3 point = transform.InverseTransformPoint(world);

			float u = (point.x - local.min.x) / Mathf.Max(0.0001f, local.size.x);
			float v = (point.y - local.min.y) / Mathf.Max(0.0001f, local.size.y);

			if (u < 0f || u > 1f || v < 0f || v > 1f)
			{
				return false;
			}

			int px = Mathf.Clamp(
				Mathf.FloorToInt(textureRect.x + u * textureRect.width),
				0,
				texture.width - 1);

			int py = Mathf.Clamp(
				Mathf.FloorToInt(textureRect.y + v * textureRect.height),
				0,
				texture.height - 1);

			Color pixel;

			try
			{
				pixel = texture.GetPixel(px, py);
			}
			catch
			{
				return false;
			}

			if (pixel.a < 0.35f)
			{
				return false;
			}

			colour = pixel * fallback;
			return true;
		}

		private void AddContextMenu()
		{
			if (m_MenuAdded || m_Phys == null || m_Phys.ContextMenuOptions == null)
			{
				return;
			}

			m_MenuAdded = true;

			m_Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
				"melt_now",
				"Melt",
				"Melt",
				delegate
				{
					MeltingEnabled = true;
					m_Forced = true;
					m_Phys.Temperature = m_MeltingPoint * 1.4f;
				}));

			m_Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
				"melt_point",
				"Melting point",
				"Melting point",
				delegate
				{
					OpenMeltingPointDialog();
				}));

			m_Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
				"melt_style",
				delegate
				{
					return "Lava: " + MeltRuntime.SpeedName();
				},
				"Lava",
				delegate
				{
					MeltRuntime.CycleStyle();
				}));

			m_Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
				"melt_toggle",
				"Toggle melting",
				"Toggle melting",
				delegate
				{
					MeltingEnabled = !MeltingEnabled;
				}));

			m_Phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
				"melt_support",
				"Support",
				"Support",
				delegate
				{
					OpenSupport();
				}));
		}

		private static float s_SupportTime = -100f;

		private static void OpenSupport()
		{
			if (Time.realtimeSinceStartup - s_SupportTime < 2f)
			{
				return;
			}

			s_SupportTime = Time.realtimeSinceStartup;

			try
			{
				Application.OpenURL("https://www.donationalerts.com/r/doctor12");
			}
			catch
			{
			}
		}

		private static readonly List<MeltBody> s_Targets = new List<MeltBody>();

		private void CaptureTargets()
		{
			s_Targets.Clear();
			s_Targets.Add(this);

			try
			{
				if (SelectionController.Main == null || SelectionController.Main.SelectedObjects == null)
				{
					return;
				}

				for (int i = 0; i < SelectionController.Main.SelectedObjects.Count; i++)
				{
					PhysicalBehaviour other = SelectionController.Main.SelectedObjects[i];

					if (other == null)
					{
						continue;
					}

					MeltBody body = other.GetComponent<MeltBody>();

					if (body != null && !s_Targets.Contains(body))
					{
						s_Targets.Add(body);
					}
				}
			}
			catch
			{
			}
		}

		private void OpenMeltingPointDialog()
		{
			CaptureTargets();

			try
			{
				DialogBox dialog = null;

				dialog = DialogBoxManager.TextEntry(
					"Melting point in degrees",
					"1200",
					new DialogButton("Apply", true, delegate
					{
						ApplyMeltingPoint(dialog);
					}),
					new DialogButton("Cancel", true));

				dialog.EnteredText = Mathf.RoundToInt(m_MeltingPoint).ToString();
			}
			catch
			{
				m_MeltingPoint = NextMeltingPoint(m_MeltingPoint);
				MeltingPointOverride = m_MeltingPoint;
				m_Softening = -1f;
			}
		}

		private void ApplyMeltingPoint(DialogBox dialog)
		{
			if (dialog == null)
			{
				return;
			}

			float value;

			if (!float.TryParse(dialog.EnteredText, out value))
			{
				return;
			}

			float point = Mathf.Clamp(value, 40f, 8000f);

			ApplyPoint(point);

			for (int i = 0; i < s_Targets.Count; i++)
			{
				MeltBody body = s_Targets[i];

				if (body != null && body != this)
				{
					body.ApplyPoint(point);
				}
			}

			try
			{
				if (SelectionController.Main != null && SelectionController.Main.SelectedObjects != null)
				{
					for (int i = 0; i < SelectionController.Main.SelectedObjects.Count; i++)
					{
						PhysicalBehaviour other = SelectionController.Main.SelectedObjects[i];

						if (other == null)
						{
							continue;
						}

						MeltBody body = other.GetComponent<MeltBody>();

						if (body != null && body != this)
						{
							body.ApplyPoint(point);
						}
					}
				}
			}
			catch
			{
			}
		}

		public void ApplyPoint(float point)
		{
			m_MeltingPoint = point;
			MeltingPointOverride = point;
			m_Softening = -1f;
		}

		private static readonly float[] s_Points = new float[]
		{
			400f, 600f, 800f, 1000f, 1200f, 1500f, 2000f, 2500f
		};

		private static float NextMeltingPoint(float current)
		{
			for (int i = 0; i < s_Points.Length; i++)
			{
				if (current < s_Points[i] - 1f)
				{
					return s_Points[i];
				}
			}

			return s_Points[0];
		}
	}
}
