using UnityEngine;

namespace Windoll98
{
	public sealed class ComputerBehaviour : MonoBehaviour
	{
		public readonly OsMachine Machine = new OsMachine();

		private BreakModel breakModel;

		public bool IsBroken
		{
			get { return breakModel != null && breakModel.Broken; }
		}

		public string BreakReason
		{
			get
			{
				if (breakModel == null || string.IsNullOrEmpty(breakModel.Reason))
				{
					return OsLang.Russian ? "КОМПЬЮТЕР СЛОМАН" : "COMPUTER IS BROKEN";
				}

				return breakModel.Reason;
			}
		}

		private void Awake()
		{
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
				OsRuntime.Instance.NotifyComputerGone(this);
			}
		}
	}
}
