using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public static class SignalLink
	{
		private static readonly List<MonitorBehaviour> monitors = new List<MonitorBehaviour>();
		private static readonly List<ComputerBehaviour> computers = new List<ComputerBehaviour>();
		private static readonly Dictionary<MonitorBehaviour, ComputerBehaviour> links =
			new Dictionary<MonitorBehaviour, ComputerBehaviour>();

		private const float ActiveInterval = 0.4f;
		private const float IdleInterval = 2f;

		private static float timer;

		public static int MonitorCount
		{
			get { return Prune(monitors); }
		}

		public static int ComputerCount
		{
			get { return Prune(computers); }
		}

		public static void Register(MonitorBehaviour monitor)
		{
			if (monitor != null && !monitors.Contains(monitor))
			{
				monitors.Add(monitor);
				timer = IdleInterval;
			}
		}

		public static void Register(ComputerBehaviour computer)
		{
			if (computer != null && !computers.Contains(computer))
			{
				computers.Add(computer);
				timer = IdleInterval;
			}
		}

		public static void Unregister(MonitorBehaviour monitor)
		{
			monitors.Remove(monitor);
			links.Remove(monitor);
		}

		public static void Unregister(ComputerBehaviour computer)
		{
			computers.Remove(computer);
			timer = IdleInterval;
		}

		public static void Tick(float deltaTime, bool active)
		{
			timer += deltaTime;
			if (timer < (active ? ActiveInterval : IdleInterval))
			{
				return;
			}

			Refresh();
		}

		public static void Refresh()
		{
			timer = 0f;
			Rebuild();
		}

		private static void Rebuild()
		{
			links.Clear();
			if (Prune(monitors) == 0 || Prune(computers) == 0)
			{
				return;
			}

			WireBehaviour[] wires = Object.FindObjectsOfType<WireBehaviour>();
			for (int w = 0; w < wires.Length; w++)
			{
				WireBehaviour wire = wires[w];
				if (wire == null)
				{
					continue;
				}

				PhysicalBehaviour a = wire.physicalBehaviour;
				PhysicalBehaviour b = wire.otherPhysicalBehaviour;
				if (a == null || b == null)
				{
					continue;
				}

				TryLink(a, b);
				TryLink(b, a);
			}
		}

		private static void TryLink(PhysicalBehaviour maybeMonitor, PhysicalBehaviour maybeComputer)
		{
			MonitorBehaviour monitor = maybeMonitor.GetComponent<MonitorBehaviour>();
			ComputerBehaviour computer = maybeComputer.GetComponent<ComputerBehaviour>();
			if (monitor == null || computer == null)
			{
				return;
			}

			if (!links.ContainsKey(monitor))
			{
				links.Add(monitor, computer);
			}
		}

		private static int Prune<T>(List<T> list) where T : MonoBehaviour
		{
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i] == null)
				{
					list.RemoveAt(i);
				}
			}

			return list.Count;
		}

		public static ComputerBehaviour ComputerFor(MonitorBehaviour monitor)
		{
			if (monitor == null)
			{
				return null;
			}

			ComputerBehaviour computer;
			if (links.TryGetValue(monitor, out computer) && computer != null)
			{
				return computer;
			}

			return null;
		}
	}
}
