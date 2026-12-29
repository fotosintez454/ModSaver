using System;
using UnityEngine;

namespace Mod
{
	public class Lamp : MonoBehaviour
	{
		private void Start()
		{
			phys = base.GetComponent<PhysicalBehaviour>();
			glow = ModAPI.CreateLight(transform, Color.red, 6f, 0f);
		}

		private void FixedUpdate()
		{
			if (phys.Temperature >= 0f){
				glow.Color = Color.red;
            	glow.Brightness = Mathf.Clamp((phys.Temperature - 40f)/4f, 0f, 400f);
			}else{
				glow.Color = Color.blue;
				glow.Brightness = Mathf.Clamp((-phys.Temperature)/2f, 0f, 400f);
			}
		}

		[SkipSerialisation]
		public PhysicalBehaviour phys;

		public LightSprite glow;
	}
}
