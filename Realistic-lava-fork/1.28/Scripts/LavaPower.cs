using System.Collections.Generic;
using UnityEngine;

namespace RealisticMelting
{
	public static class LavaSource
	{
		public static int Pour(Vector2 centre, int amount, MeltConfig config)
		{
			if (amount <= 0 || config == null)
			{
				return 0;
			}

			float point = Mathf.Max(50f, config.MeltingPoint);
			float temperature = point + Mathf.Max(0f, config.PourSuperheat);

			Color32 tint = new Color32(255, 120, 40, 255);

			int radius = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(0.01f, config.PourRadius) / CellWorld.CellSize));
			int centreX = CellWorld.ToCell(centre.x);
			int centreY = CellWorld.ToCell(centre.y);
			int span = radius * radius;

			int placed = 0;
			int guard = amount * 12 + 24;

			while (placed < amount && guard > 0)
			{
				guard--;

				int x = centreX + Random.Range(-radius, radius + 1);
				int y = centreY + Random.Range(-radius, radius + 1);

				int dx = x - centreX;
				int dy = y - centreY;

				if (dx * dx + dy * dy > span)
				{
					continue;
				}

				if (CellWorld.Occupied(x, y) || CellWorld.IsWorldSolid(x, y))
				{
					continue;
				}

				if (CellWorld.Spawn(x, y, temperature, point, tint) >= 0)
				{
					placed++;
				}
			}

			return placed;
		}
	}

	public class LavaPowerTool : ToolBehaviour
	{
		public const string ToolType = "LavaPowerTool";

		private bool m_Chosen;
		private bool m_Pouring;
		private float m_Debt;

		public override void OnToolChosen()
		{
			m_Chosen = true;
			m_Pouring = false;
			m_Debt = 0f;
		}

		public override void OnToolUnchosen()
		{
			m_Chosen = false;
			m_Pouring = false;
			m_Debt = 0f;
		}

		public override void OnSelect()
		{
		}

		public override void OnHold()
		{
		}

		public override void OnFixedHold()
		{
		}

		public override void OnDeselect()
		{
		}

		private void Update()
		{
			if (!m_Chosen)
			{
				return;
			}

			if (InputSystem.Up("drag"))
			{
				m_Pouring = false;
			}

			if (DialogBox.IsAnyDialogboxOpen
				|| Global.ActiveUiBlock
				|| Global.main == null
				|| Global.main.UILock
				|| TriggerEditorBehaviour.IsBeingEdited)
			{
				return;
			}

			if (InputSystem.Down("drag"))
			{
				m_Pouring = true;
			}

			if (!m_Pouring || !MeltRuntime.LavaEnabled)
			{
				m_Debt = 0f;
				return;
			}

			MeltConfig config = MeltConfig.Current;

			if (CellWorld.Count >= CellWorld.Capacity)
			{
				return;
			}

			MeltRuntime.Ensure();

			if (!MeltRuntime.Ready)
			{
				return;
			}

			m_Debt += Mathf.Max(1f, config.PourRate) * Mathf.Min(Time.unscaledDeltaTime, 0.1f);

			int budget = (int)m_Debt;

			if (budget <= 0)
			{
				return;
			}

			m_Debt -= budget;

			LavaSource.Pour(Global.main.MousePosition, budget, config);
		}
	}

	public static class LavaPower
	{
		public static void Register(Sprite icon)
		{
			if (ToolLibrary.Instance == null)
			{
				return;
			}

			List<ToolLibrary.Tool> powers = ToolLibrary.Instance.Powers;

			if (powers == null)
			{
				return;
			}

			for (int i = 0; i < powers.Count; i++)
			{
				if (powers[i].Type == LavaPowerTool.ToolType)
				{
					return;
				}
			}

			ModAPI.RegisterPower<LavaPowerTool>("Lava", "Hold the left mouse button to pour lava", icon);
		}
	}
}
