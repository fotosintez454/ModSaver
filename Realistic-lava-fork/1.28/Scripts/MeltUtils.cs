using System;
using System.Collections.Generic;
using UnityEngine;

namespace RealisticMelting
{
	public static class MeltUtils
	{
		private static readonly Dictionary<int, Texture2D> s_Readable = new Dictionary<int, Texture2D>();

		public static Texture2D GetReadable(Texture2D source)
		{
			if (source == null)
			{
				return null;
			}

			int id = source.GetInstanceID();
			Texture2D cached;

			if (s_Readable.TryGetValue(id, out cached))
			{
				return cached;
			}

			Texture2D result = null;

			try
			{
				source.GetPixel(0, 0);
				result = source;
			}
			catch
			{
				result = null;
			}

			if (result == null)
			{
				RenderTexture temporary = null;
				RenderTexture previous = RenderTexture.active;

				try
				{
					temporary = RenderTexture.GetTemporary(
						source.width,
						source.height,
						0,
						RenderTextureFormat.ARGB32);

					Graphics.Blit(source, temporary);
					RenderTexture.active = temporary;

					Texture2D copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
					copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0);
					copy.Apply(false);

					result = copy;
				}
				catch
				{
					result = null;
				}
				finally
				{
					RenderTexture.active = previous;

					if (temporary != null)
					{
						RenderTexture.ReleaseTemporary(temporary);
					}
				}
			}

			s_Readable[id] = result;

			return result;
		}

		public static float Noise(int x, int y, int frame)
		{
			unchecked
			{
				int hash = x * 73856093 ^ y * 19349663 ^ frame * 83492791;
				hash = (hash ^ (hash >> 13)) * 1274126177;
				hash = hash ^ (hash >> 16);

				return (hash & 0xFFFF) / 65535f;
			}
		}

		public static Color GetHeatColour(float temperature, float meltingPoint)
		{
			float capped = Mathf.Min(temperature, meltingPoint * 1.02f);
			float t = Mathf.Clamp((capped - meltingPoint * 0.45f) / Mathf.Max(1f, meltingPoint * 1.15f), 0.26f, 0.5f);

			Color dull = new Color(0.35f, 0.05f, 0.02f);
			Color red = new Color(0.95f, 0.18f, 0.03f);
			Color orange = new Color(1f, 0.52f, 0.08f);
			Color yellow = new Color(1f, 0.86f, 0.36f);
			Color white = new Color(1f, 0.98f, 0.88f);

			if (t < 0.25f)
			{
				return Color.Lerp(dull, red, t / 0.25f);
			}

			if (t < 0.5f)
			{
				return Color.Lerp(red, orange, (t - 0.25f) / 0.25f);
			}

			if (t < 0.78f)
			{
				return Color.Lerp(orange, yellow, (t - 0.5f) / 0.28f);
			}

			return Color.Lerp(yellow, white, (t - 0.78f) / 0.22f);
		}

		private static readonly Dictionary<int, int> s_Collision = new Dictionary<int, int>();

		private static int s_CollisionFrame = -1000;

		public static bool HasCollision(PhysicalBehaviour phys)
		{
			if (phys == null)
			{
				return false;
			}

			int frame = Time.frameCount;

			if (frame - s_CollisionFrame > 20)
			{
				s_Collision.Clear();
				s_CollisionFrame = frame;
			}

			int id = phys.GetInstanceID();
			int cached;

			if (s_Collision.TryGetValue(id, out cached))
			{
				return cached == 1;
			}

			bool result = Probe(phys);

			s_Collision[id] = result ? 1 : 0;

			return result;
		}

		private static bool Probe(PhysicalBehaviour phys)
		{
			try
			{
				if (phys.rigidbody != null && !phys.rigidbody.simulated)
				{
					return false;
				}

				if (((1 << phys.gameObject.layer) & CellWorld.WorldMask) == 0)
				{
					return false;
				}

				if (Ignored(phys.gameObject.layer))
				{
					return false;
				}

				Collider2D[] colliders = phys.GetComponentsInChildren<Collider2D>(true);

				if (colliders == null)
				{
					return false;
				}

				for (int i = 0; i < colliders.Length; i++)
				{
					Collider2D collider = colliders[i];

					if (collider == null || collider.isTrigger || !collider.enabled)
					{
						continue;
					}

					if (!collider.gameObject.activeInHierarchy)
					{
						continue;
					}

					return true;
				}

				return false;
			}
			catch
			{
				return true;
			}
		}

		private static readonly int[] SolidLayers = new int[] { 0, 9, 10, 11, 13 };

		private static bool Ignored(int layer)
		{
			try
			{
				for (int i = 0; i < SolidLayers.Length; i++)
				{
					if (!Physics2D.GetIgnoreLayerCollision(layer, SolidLayers[i]))
					{
						return false;
					}
				}

				return true;
			}
			catch
			{
				return false;
			}
		}

		public static bool IsAndroidLimb(PhysicalBehaviour phys)
		{
			if (phys == null)
			{
				return false;
			}

			LimbBehaviour limb = phys.GetComponent<LimbBehaviour>();

			if (limb == null)
			{
				return false;
			}

			return limb.IsAndroid || limb.SpeciesIdentity == Species.Android;
		}

		public static bool IsMetal(PhysicalBehaviour phys)
		{
			if (phys == null)
			{
				return false;
			}

			MeltConfig config = MeltConfig.Current;

			if (IsAndroidLimb(phys))
			{
				return config.MeltAndroids;
			}

			if (phys.Properties == null)
			{
				return false;
			}

			if (!phys.SimulateTemperature)
			{
				return false;
			}

			if (!config.IncludeLimbs && phys.GetComponent<LimbBehaviour>() != null)
			{
				return false;
			}

			if (phys.gameObject.layer == 11)
			{
				return false;
			}

			if (phys.GetComponent<GlowingHotMetalBehaviour>() != null)
			{
				return true;
			}

			if (config.IncludeAllConductingObjects)
			{
				PhysicalProperties properties = phys.Properties;

				if (properties.Conducting && properties.Flammability < 0.2f && properties.Softness < 0.5f)
				{
					return true;
				}

				string name = properties.name == null ? string.Empty : properties.name.ToLowerInvariant();

				if (name.Contains("metal") || name.Contains("steel") || name.Contains("iron")
					|| name.Contains("aluminium") || name.Contains("aluminum") || name.Contains("copper")
					|| name.Contains("brass") || name.Contains("bronze") || name.Contains("lead")
					|| name.Contains("silver") || name.Contains("gold") || name.Contains("tin"))
				{
					return true;
				}
			}

			return false;
		}
	}
}
