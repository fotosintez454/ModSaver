using System;
using UnityEngine;

namespace Mod
{
	public class Volta : MonoBehaviour
	{
		private void Start()
		{
			phys = base.GetComponent<PhysicalBehaviour>();
		}

		private void FixedUpdate()
		{
            if (phys.Temperature >= 120f){
				phys.charge = phys.Temperature/2.5f;
            }
		}

		[SkipSerialisation]
		public PhysicalBehaviour phys;
	}
}
