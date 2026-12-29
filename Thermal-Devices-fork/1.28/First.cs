using System;
using UnityEngine;

namespace Mod
{
	public class First : MonoBehaviour
	{
		private void Start()
		{
			phys = base.GetComponent<PhysicalBehaviour>();
		}

        private void Use()
        {
            if (!Z){
                Activated = !Activated;
                if (!Activated){
                    ModAPI.Notify("Double Trigger");
                }else{
                    ModAPI.Notify("Single Trigger");
                }
            }
        }

        private float C2F(float x)
        {
            return x*1.8f+32f;
        }

		private void FixedUpdate()
		{
            Y = !Activated;

            if (C2F(phys.Temperature) >= temp){
                if (X){
                    Z = true;
                    Utils.SendAllChannelIsolatedActivation(this);
                    X = false;
                }
                Utils.SendAllChannelContinuousIsolatedActivation(this);
            }else{
                if (Y && !X){
                    Z = true;
                    Utils.SendAllChannelIsolatedActivation(this);
                    X = true;
                }

                if (!Y){
                    X = true;
                }
            }

            if (Z){
                Z = false;
            }

		}

        private void Context()
        {
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("1Threshold", "+1 Threshold", "+1 Threshold", () =>
            {
                temp += 1;
                ModAPI.Notify(temp + "F temp threshold");
            }));
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("10Threshold", "+10 Threshold", "+10 Threshold", () =>
            {
                temp += 10;
                ModAPI.Notify(temp + "F temp threshold");
            }));
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("100Threshold", "+100 Threshold", "+100 Threshold", () =>
            {
                temp += 100;
                ModAPI.Notify(temp + "F temp threshold");
            }));
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("subtract1Threshold", "-1 Threshold", "-1 Threshold", () =>
            {
                temp -= 1;
                ModAPI.Notify(temp + "F temp threshold");
            }));
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("subtract10Threshold", "-10 Threshold", "-10 Threshold", () =>
            {
                temp -= 10;
                ModAPI.Notify(temp + "F temp threshold");
            }));
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("subtract100Threshold", "-100 Threshold", "-100 Threshold", () =>
            {
                temp -= 100;
                ModAPI.Notify(temp + "F temp threshold");
            }));
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("currentTemp", "Current Temp", "Current Temp", () =>
            {
                ModAPI.Notify("[ Temp: " + Mathf.Round(C2F(phys.Temperature)) + "F ], [ Threshold: " + temp + "F ]");
            }));
        }

        private void Awake() => Context();

		[SkipSerialisation]
		public PhysicalBehaviour phys;

        public bool Activated;

        private float temp = 212f;

        public bool X = true;

        public bool Y = true;

        public bool Z = false;
	}
}
