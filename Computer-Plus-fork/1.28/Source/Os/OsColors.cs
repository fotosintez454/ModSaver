using UnityEngine;

namespace Windoll98
{
	public static class OsColors
	{
		public static readonly Color32 Black = new Color32(0, 0, 0, 255);
		public static readonly Color32 Steel = new Color32(88, 88, 88, 255);
		public static readonly Color32 Shadow = new Color32(128, 128, 128, 255);
		public static readonly Color32 Face = new Color32(192, 192, 192, 255);
		public static readonly Color32 Light = new Color32(224, 224, 224, 255);
		public static readonly Color32 White = new Color32(255, 255, 255, 255);
		public static readonly Color32 Navy = new Color32(0, 0, 128, 255);
		public static readonly Color32 Blue = new Color32(44, 108, 200, 255);
		public static readonly Color32 Teal = new Color32(62, 115, 115, 255);
		public static readonly Color32 TealDk = new Color32(42, 85, 85, 255);
		public static readonly Color32 Cyan = new Color32(88, 208, 208, 255);
		public static readonly Color32 Green = new Color32(40, 180, 40, 255);
		public static readonly Color32 Crt = new Color32(10, 42, 18, 255);
		public static readonly Color32 Yellow = new Color32(232, 200, 56, 255);
		public static readonly Color32 Orange = new Color32(208, 120, 40, 255);
		public static readonly Color32 Red = new Color32(176, 32, 32, 255);

		public static readonly Color32[] All = { Black, Steel, Shadow, Face, Light, White, Navy, Blue, Teal, TealDk, Cyan, Green, Crt, Yellow, Orange, Red };
		public const string Keys = "KDSFLWNBTVCGRYOX";
	}
}
