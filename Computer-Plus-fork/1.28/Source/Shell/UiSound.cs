using UnityEngine;

namespace Windoll98
{
	public static class UiSound
	{
		private const int SampleRate = 22050;

		private static AudioSource source;
		private static AudioClip clip;

		public static void Attach(GameObject holder)
		{
			if (holder == null || source != null)
			{
				return;
			}

			source = holder.AddComponent<AudioSource>();
			source.playOnAwake = false;
			source.spatialBlend = 0f;
			source.loop = false;
			clip = Build(1200f, 0.03f);
		}

		private static AudioClip Build(float frequency, float duration)
		{
			int samples = Mathf.Max(1, (int)(SampleRate * duration));
			float[] data = new float[samples];
			for (int i = 0; i < samples; i++)
			{
				float t = (float)i / SampleRate;
				float phase = t * frequency;
				float square = (phase - Mathf.Floor(phase)) < 0.5f ? 1f : -1f;
				float envelope = Mathf.Exp(-t * 90f);
				data[i] = square * envelope * 0.5f;
			}

			AudioClip built = AudioClip.Create("Windoll98.Blip", samples, 1, SampleRate, false);
			built.SetData(data, 0);
			return built;
		}

		public static void Blip()
		{
			if (source == null || clip == null)
			{
				return;
			}

			WindollSettings settings = WindollSettings.Current;
			if (settings != null && !settings.UiSounds)
			{
				return;
			}

			int volume = settings == null ? 6 : Mathf.Clamp(settings.Volume, 0, 8);
			if (volume <= 0)
			{
				return;
			}

			source.PlayOneShot(clip, 0.35f * (volume / 8f));
		}
	}
}
