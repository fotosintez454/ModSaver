using UnityEngine;

namespace Windoll98
{
	public static class MusicEngine
	{
		public const int Steps = 16;
		public const float StepSeconds = 0.15f;
		private const int SampleRate = 22050;

		public static readonly string[] TrackNames = { "CORRIDOR", "WALTZ 98", "GLITCH" };

		private static readonly int[][] Lead =
		{
			new int[] { 69, 72, 76, 72, 69, 72, 76, 79, 77, 74, 71, 74, 69, -1, 69, -1 },
			new int[] { 72, 76, 79, 76, 74, 77, 81, 77, 72, 76, 79, 84, 83, 79, 76, 72 },
			new int[] { 84, 60, 86, 62, 88, 64, 86, 62, 84, 72, 84, 96, 60, 84, 72, 60 }
		};

		private static readonly int[][] Bass =
		{
			new int[] { 45, -1, 45, -1, 50, -1, 50, -1, 43, -1, 43, -1, 45, -1, 52, -1 },
			new int[] { 48, -1, -1, 55, 50, -1, -1, 57, 48, -1, -1, 55, 53, -1, 48, -1 },
			new int[] { 36, 36, -1, 36, 38, 38, -1, 38, 36, 36, -1, 36, 41, -1, 43, -1 }
		};

		private static AudioSource source;
		private static AudioClip[] clips;
		private static int track;

		public static int TrackCount
		{
			get { return TrackNames.Length + BoomboxTracks.Count; }
		}

		public static int Track
		{
			get { return track; }
		}

		public static bool Playing
		{
			get { return source != null && source.isPlaying; }
		}

		public static bool IsExternal(int index)
		{
			return index >= TrackNames.Length;
		}

		public static string TrackName(int index)
		{
			if (index < 0)
			{
				return "NO TRACK";
			}

			if (index < TrackNames.Length)
			{
				return TrackNames[index];
			}

			return BoomboxTracks.Name(index - TrackNames.Length);
		}

		public static string Kind(int index)
		{
			return IsExternal(index) ? BoomboxTracks.Origin(index - TrackNames.Length) : "SYNTH";
		}

		public static float Position
		{
			get { return source == null ? 0f : source.time; }
		}

		public static float Length
		{
			get { return source == null || source.clip == null ? 0f : source.clip.length; }
		}

		public static int Step
		{
			get
			{
				if (!Playing || IsExternal(track))
				{
					return -1;
				}

				return Mathf.Clamp((int)(source.time / StepSeconds), 0, Steps - 1);
			}
		}

		private static void Ensure()
		{
			if (source != null)
			{
				return;
			}

			GameObject holder = new GameObject("Windoll98.Music");
			Object.DontDestroyOnLoad(holder);
			source = holder.AddComponent<AudioSource>();
			source.playOnAwake = false;
			source.spatialBlend = 0f;
			source.loop = true;

			clips = new AudioClip[TrackNames.Length];
			for (int i = 0; i < clips.Length; i++)
			{
				clips[i] = Build(i);
			}
		}

		private static AudioClip Build(int index)
		{
			int stepSamples = (int)(SampleRate * StepSeconds);
			int total = stepSamples * Steps;
			float[] data = new float[total];
			int[] lead = Lead[index];
			int[] bass = Bass[index];

			for (int step = 0; step < Steps; step++)
			{
				float leadFrequency = Frequency(lead[step]);
				float bassFrequency = Frequency(bass[step]);
				for (int i = 0; i < stepSamples; i++)
				{
					float t = (float)i / SampleRate;
					float value = 0f;
					if (leadFrequency > 0f)
					{
						value += Square(leadFrequency, t) * Mathf.Exp(-t * 7f) * 0.55f;
					}

					if (bassFrequency > 0f)
					{
						value += Square(bassFrequency, t) * Mathf.Exp(-t * 3f) * 0.35f;
					}

					data[step * stepSamples + i] = Mathf.Clamp(value * 0.6f, -1f, 1f);
				}
			}

			AudioClip clip = AudioClip.Create("Windoll98.Track" + index, total, 1, SampleRate, false);
			clip.SetData(data, 0);
			return clip;
		}

		private static float Square(float frequency, float t)
		{
			float phase = t * frequency;
			return (phase - Mathf.Floor(phase)) < 0.5f ? 1f : -1f;
		}

		private static float Frequency(int midi)
		{
			if (midi < 0)
			{
				return 0f;
			}

			return 440f * Mathf.Pow(2f, (midi - 69) / 12f);
		}

		private static AudioClip ClipAt(int index)
		{
			Ensure();
			if (index < 0)
			{
				return null;
			}

			if (index < clips.Length)
			{
				return clips[index];
			}

			return BoomboxTracks.Clip(index - clips.Length);
		}

		public static bool Rescan()
		{
			bool changed = BoomboxTracks.Scan();
			if (track >= TrackCount || (IsExternal(track) && ClipAt(track) == null))
			{
				Select(0);
			}

			return changed;
		}

		public static void RescanIfStale(float seconds)
		{
			if (BoomboxTracks.Stale(seconds))
			{
				Rescan();
			}
		}

		public static void Select(int index)
		{
			Ensure();
			int count = TrackCount;
			if (count <= 0)
			{
				return;
			}

			track = ((index % count) + count) % count;
			bool wasPlaying = source.isPlaying;
			source.Stop();
			source.clip = ClipAt(track);
			if (wasPlaying)
			{
				Play();
			}
		}

		public static void Play()
		{
			Ensure();
			WindollSettings settings = WindollSettings.Current;
			if (settings != null && !settings.Music)
			{
				return;
			}

			if (source.clip == null)
			{
				source.clip = ClipAt(track);
			}

			if (source.clip == null)
			{
				return;
			}

			ApplyVolume();
			source.Play();
		}

		public static void Stop()
		{
			if (source != null)
			{
				source.Stop();
			}
		}

		public static void Toggle()
		{
			if (Playing)
			{
				Stop();
			}
			else
			{
				Play();
			}
		}

		public static void ApplyVolume()
		{
			if (source == null)
			{
				return;
			}

			WindollSettings settings = WindollSettings.Current;
			int volume = settings == null ? 6 : Mathf.Clamp(settings.Volume, 0, 8);
			source.volume = 0.5f * (volume / 8f);
			if (settings != null && !settings.Music && source.isPlaying)
			{
				source.Stop();
			}
		}
	}
}
