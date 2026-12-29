using System;
using UnityEngine;

namespace Mod
{
	public class HeatSync : MonoBehaviour
	{
		private void Start()
		{
			phys = base.GetComponent<PhysicalBehaviour>();
		}

		private void FixedUpdate()
		{
            if (phys.Temperature >= 100f){
				phys.Temperature = phys.Temperature * 0.98f;
            }
		}

		[SkipSerialisation]
		public PhysicalBehaviour phys;
	}
}
