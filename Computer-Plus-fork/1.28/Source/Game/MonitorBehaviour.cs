using UnityEngine;

namespace Windoll98
{
	public sealed class MonitorBehaviour : MonoBehaviour
	{
		public PhysicalBehaviour Physical;

		private BreakModel breakModel;

		public bool IsBroken
		{
			get { return breakModel != null && breakModel.Broken; }
		}

		public bool IsUsable
		{
			get { return gameObject.activeInHierarchy && !IsBroken; }
		}

		public string BreakReason
		{
			get
			{
				if (breakModel == null || string.IsNullOrEmpty(breakModel.Reason))
				{
					return OsLang.Russian ? "МОНИТОР СЛОМАН" : "MONITOR IS BROKEN";
				}

				return breakModel.Reason;
			}
		}

		private void Awake()
		{
			Physical = GetComponent<PhysicalBehaviour>();
			breakModel = GetComponent<BreakModel>();
			if (breakModel == null)
			{
				breakModel = gameObject.AddComponent<BreakModel>();
			}

			OsRuntime.Ensure();
			SignalLink.Register(this);
		}

		private void OnDestroy()
		{
			SignalLink.Unregister(this);
			if (OsRuntime.Instance != null)
			{
				OsRuntime.Instance.NotifyMonitorGone(this);
			}
		}
	}
}
