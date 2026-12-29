using System.Collections.Generic;
using UnityEngine;

namespace RealisticMelting
{
	public class CellRender : MonoBehaviour
	{
		private class Chunk
		{
			public GameObject Holder;
			public SpriteRenderer Renderer;
			public Texture2D Texture;
			public Material Material;
			public Color32[] Pixels;
			public bool Used;
			public bool WasUsed;
			public int Sum;
			public int LastSum = -1;
			public int ChunkX;
			public int ChunkY;
			public int MinX;
			public int MinY;
			public int MaxX = -1;
			public int MaxY = -1;
			public readonly List<int> Cells = new List<int>(128);
		}

		private static readonly Color32 Empty = new Color32(0, 0, 0, 0);

		private readonly Dictionary<long, Chunk> m_Chunks = new Dictionary<long, Chunk>(64);
		private readonly List<long> m_Retired = new List<long>(16);
		private readonly List<Chunk> m_Ready = new List<Chunk>(64);

		private bool m_ThreadsBroken;

		private int m_ChunkCells = 48;
		private int m_Pad = 2;
		private int m_Size = 52;
		private Shader m_Shader;

		private int[] m_KernelX = new int[0];
		private int[] m_KernelY = new int[0];
		private byte[] m_KernelWeight = new byte[0];

		public int ChunkCount
		{
			get { return m_Chunks.Count; }
		}

		private void Awake()
		{
			MeltConfig config = MeltConfig.Current;

			m_ChunkCells = Mathf.Clamp(config.ChunkCells, 16, 128);

			BuildKernel(config);

			if (config.UseShaderBundle)
			{
				Shader shader = ShaderBundle.Resolve();

				if (shader != null && shader.isSupported)
				{
					m_Shader = shader;
				}
			}
		}

		private void BuildKernel(MeltConfig config)
		{
			int radius = config.RoundDroplets ? Mathf.Clamp(config.DropletRadius, 1, 4) : 0;
			float softness = Mathf.Clamp(config.DropletSoftness, 0.05f, 2f);

			m_Pad = Mathf.Max(1, radius);
			m_Size = m_ChunkCells + m_Pad * 2;

			List<int> xs = new List<int>();
			List<int> ys = new List<int>();
			List<byte> ws = new List<byte>();

			float reach = radius + 0.75f;

			for (int dy = -radius; dy <= radius; dy++)
			{
				for (int dx = -radius; dx <= radius; dx++)
				{
					float distance = Mathf.Sqrt(dx * dx + dy * dy);

					if (distance > reach)
					{
						continue;
					}

					float t = Mathf.Clamp01(1f - distance / reach);
					float weight = t * t * (3f - 2f * t);

					if (dx != 0 || dy != 0)
					{
						weight *= softness;
					}

					int value = Mathf.RoundToInt(255f * Mathf.Clamp01(weight));

					if (value <= 2)
					{
						continue;
					}

					xs.Add(dx);
					ys.Add(dy);
					ws.Add((byte)value);
				}
			}

			m_KernelX = xs.ToArray();
			m_KernelY = ys.ToArray();
			m_KernelWeight = ws.ToArray();
		}

		private void LateUpdate()
		{
			MeltConfig config = MeltConfig.Current;

			PurgeDeadChunks();

			foreach (KeyValuePair<long, Chunk> pair in m_Chunks)
			{
				Chunk chunk = pair.Value;
				chunk.WasUsed = chunk.Used;
				chunk.Used = false;
				chunk.Sum = 0;
				chunk.Cells.Clear();
				chunk.MinX = m_Size;
				chunk.MinY = m_Size;
				chunk.MaxX = -1;
				chunk.MaxY = -1;
			}

			int frame = CellWorld.Tick / Mathf.Max(1, config.NoiseInterval);
			int count = CellWorld.Count;

			for (int i = 0; i < count; i++)
			{
				Assign(i, CellWorld.X[i], CellWorld.Y[i]);
			}

			bool threshold = m_Shader == null && config.RoundDroplets;
			byte cutoff = (byte)Mathf.Clamp(Mathf.RoundToInt(255f * Mathf.Clamp01(config.MergeThreshold)), 1, 250);
			float sharpness = Mathf.Clamp(config.MergeSharpness, 0.2f, 6f);

			m_Retired.Clear();
			m_Ready.Clear();

			foreach (KeyValuePair<long, Chunk> pair in m_Chunks)
			{
				if (pair.Value.Used)
				{
					m_Ready.Add(pair.Value);
				}
			}

			if (m_Ready.Count > 0)
			{
				RunChunks(config, frame, threshold, cutoff, sharpness);
			}

			foreach (KeyValuePair<long, Chunk> pair in m_Chunks)
			{
				Chunk chunk = pair.Value;

				if (chunk.Used)
				{
					bool forced = ((CellWorld.Tick + chunk.ChunkX * 7 + chunk.ChunkY * 13) & 31) == 0;

					if (!config.SkipStaticUploads || !chunk.WasUsed || chunk.Sum != chunk.LastSum || forced)
					{
						chunk.Texture.SetPixels32(chunk.Pixels);
						chunk.Texture.Apply(false);
						chunk.LastSum = chunk.Sum;
					}

					if (!chunk.Renderer.enabled)
					{
						chunk.Renderer.enabled = true;
					}

					if (chunk.MaxX >= chunk.MinX)
					{
						for (int ly = chunk.MinY; ly <= chunk.MaxY; ly++)
						{
							int row = ly * m_Size;

							for (int lx = chunk.MinX; lx <= chunk.MaxX; lx++)
							{
								chunk.Pixels[row + lx] = Empty;
							}
						}
					}
				}
				else if (chunk.WasUsed)
				{
					chunk.Renderer.enabled = false;
					m_Retired.Add(pair.Key);
				}
			}

			for (int i = 0; i < m_Retired.Count; i++)
			{
				Chunk chunk;

				if (!m_Chunks.TryGetValue(m_Retired[i], out chunk))
				{
					continue;
				}

				m_Chunks.Remove(m_Retired[i]);
				Release(chunk);
			}
		}

		private void PurgeDeadChunks()
		{
			m_Retired.Clear();

			foreach (KeyValuePair<long, Chunk> pair in m_Chunks)
			{
				Chunk chunk = pair.Value;

				if (chunk == null
					|| chunk.Holder == null
					|| chunk.Renderer == null
					|| chunk.Texture == null)
				{
					m_Retired.Add(pair.Key);
				}
			}

			for (int i = 0; i < m_Retired.Count; i++)
			{
				Chunk chunk;

				if (m_Chunks.TryGetValue(m_Retired[i], out chunk))
				{
					m_Chunks.Remove(m_Retired[i]);
					Release(chunk);
				}
			}

			m_Retired.Clear();
		}

		private void Assign(int slot, int x, int y)
		{
			int ownerX = Mathf.FloorToInt((float)x / m_ChunkCells);
			int ownerY = Mathf.FloorToInt((float)y / m_ChunkCells);

			for (int dy = -1; dy <= 1; dy++)
			{
				for (int dx = -1; dx <= 1; dx++)
				{
					int chunkX = ownerX + dx;
					int chunkY = ownerY + dy;

					int localX = x - chunkX * m_ChunkCells + m_Pad;
					int localY = y - chunkY * m_ChunkCells + m_Pad;

					if (localX + m_Pad < 0 || localY + m_Pad < 0 || localX - m_Pad >= m_Size || localY - m_Pad >= m_Size)
					{
						continue;
					}

					bool owner = dx == 0 && dy == 0;
					Chunk chunk = owner ? GetChunk(chunkX, chunkY) : Find(chunkX, chunkY);

					if (chunk == null)
					{
						continue;
					}

					chunk.Used = true;
					chunk.Cells.Add(slot);
				}
			}
		}

		private void RunChunks(MeltConfig config, int frame, bool threshold, byte cutoff, float sharpness)
		{
			if (config.WorkerThreads && !m_ThreadsBroken && m_Ready.Count > 1)
			{
				try
				{
					System.Threading.Tasks.Parallel.For(0, m_Ready.Count, index =>
					{
						Paint(m_Ready[index], config, frame);

						if (threshold)
						{
							Surface(m_Ready[index], cutoff, sharpness);
						}
					});

					return;
				}
				catch
				{
					m_ThreadsBroken = true;
				}
			}

			for (int index = 0; index < m_Ready.Count; index++)
			{
				Paint(m_Ready[index], config, frame);

				if (threshold)
				{
					Surface(m_Ready[index], cutoff, sharpness);
				}
			}
		}

		private void Paint(Chunk chunk, MeltConfig config, int frame)
		{
			List<int> cells = chunk.Cells;
			int originX = chunk.ChunkX * m_ChunkCells - m_Pad;
			int originY = chunk.ChunkY * m_ChunkCells - m_Pad;
			int count = CellWorld.Count;

			for (int n = 0; n < cells.Count; n++)
			{
				int slot = cells[n];

				if (slot >= count)
				{
					continue;
				}

				int x = CellWorld.X[slot];
				int y = CellWorld.Y[slot];

				bool interior = CellWorld.IsInterior(x, y);
				Color32 colour = Shade(slot, config, frame, interior && config.InteriorSmooth);

				if (config.InteriorFill && interior)
				{
					Blend(chunk, x - originX, y - originY, colour, 255);

					continue;
				}

				for (int k = 0; k < m_KernelWeight.Length; k++)
				{
					Blend(chunk, x + m_KernelX[k] - originX, y + m_KernelY[k] - originY, colour, m_KernelWeight[k]);
				}
			}
		}

		private void Blend(Chunk chunk, int localX, int localY, Color32 colour, byte weight)
		{
			if (localX < 0 || localY < 0 || localX >= m_Size || localY >= m_Size)
			{
				return;
			}

			int index = localY * m_Size + localX;

			chunk.Sum += index * 31 + colour.r * 7 + colour.g * 13 + colour.b * 17 + weight * 23;

			if (localX < chunk.MinX)
			{
				chunk.MinX = localX;
			}

			if (localX > chunk.MaxX)
			{
				chunk.MaxX = localX;
			}

			if (localY < chunk.MinY)
			{
				chunk.MinY = localY;
			}

			if (localY > chunk.MaxY)
			{
				chunk.MaxY = localY;
			}

			Color32 existing = chunk.Pixels[index];
			int total = existing.a + weight;

			if (existing.a == 0)
			{
				colour.a = weight;
				chunk.Pixels[index] = colour;

				return;
			}

			byte red = (byte)((existing.r * existing.a + colour.r * weight) / total);
			byte green = (byte)((existing.g * existing.a + colour.g * weight) / total);
			byte blue = (byte)((existing.b * existing.a + colour.b * weight) / total);
			byte sum = (byte)(total > 255 ? 255 : total);

			chunk.Pixels[index] = new Color32(red, green, blue, sum);
		}

		private void Surface(Chunk chunk, byte cutoff, float sharpness)
		{
			if (chunk.MaxX < chunk.MinX)
			{
				return;
			}

			Color32[] pixels = chunk.Pixels;
			float range = Mathf.Max(1f, (255 - cutoff) / sharpness);

			for (int ly = chunk.MinY; ly <= chunk.MaxY; ly++)
			{
				int row = ly * m_Size;

				for (int lx = chunk.MinX; lx <= chunk.MaxX; lx++)
				{
					int p = row + lx;
					int alpha = pixels[p].a;

					if (alpha == 0)
					{
						continue;
					}

					if (alpha < cutoff)
					{
						pixels[p] = Empty;
						continue;
					}

					float t = Mathf.Clamp01((alpha - cutoff) / range);
					Color32 pixel = pixels[p];

					pixel.a = (byte)Mathf.Clamp(Mathf.RoundToInt(120f + 135f * t), 0, 255);
					pixels[p] = pixel;
				}
			}
		}

		private Color32 Shade(int slot, MeltConfig config, int frame, bool smooth)
		{
			float temperature = CellWorld.Temperature[slot];
			float point = CellWorld.MeltPoint[slot];

			float variation = 1f;

			if (!smooth)
			{
				float grain = MeltUtils.Noise(CellWorld.X[slot], CellWorld.Y[slot], 11);
				float flow = MeltUtils.Noise(CellWorld.X[slot], CellWorld.Y[slot], frame);

				variation = 1f + (grain * 0.6f + flow * 0.4f - 0.5f) * Mathf.Clamp01(config.SurfaceNoise) * 2f;
			}

			Color result;

			if (CellWorld.State[slot] == CellWorld.Frozen)
			{
				float residual = Mathf.Clamp01((temperature - point * 0.35f) / Mathf.Max(1f, point * 0.65f));
				Color cold = new Color(0.17f, 0.15f, 0.19f)
					* (1.6f - Mathf.Clamp01(config.CrustDarkness) * 0.7f);
				Color glow = MeltUtils.GetHeatColour(temperature, point);

				result = Color.Lerp(cold, glow, residual * 0.7f) * variation;
			}
			else
			{
				Color hot = MeltUtils.GetHeatColour(temperature, point);

				result = hot * Mathf.Max(0.5f, config.Emission) * variation;
			}

			return new Color32(
				(byte)(Mathf.Clamp01(result.r) * 255f),
				(byte)(Mathf.Clamp01(result.g) * 255f),
				(byte)(Mathf.Clamp01(result.b) * 255f),
				255);
		}

		private Chunk Find(int chunkX, int chunkY)
		{
			Chunk chunk;

			m_Chunks.TryGetValue(CellWorld.Key(chunkX, chunkY), out chunk);

			return chunk;
		}

		private Chunk GetChunk(int chunkX, int chunkY)
		{
			long key = CellWorld.Key(chunkX, chunkY);
			Chunk chunk;

			if (m_Chunks.TryGetValue(key, out chunk))
			{
				return chunk;
			}

			float cell = CellWorld.CellSize;

			Texture2D texture = new Texture2D(m_Size, m_Size, TextureFormat.RGBA32, false);

			texture.filterMode = FilterMode.Bilinear;
			texture.wrapMode = TextureWrapMode.Clamp;

			Color32[] pixels = new Color32[m_Size * m_Size];

			for (int i = 0; i < pixels.Length; i++)
			{
				pixels[i] = Empty;
			}

			texture.SetPixels32(pixels);
			texture.Apply(false);

			Sprite sprite = Sprite.Create(
				texture,
				new Rect(0f, 0f, m_Size, m_Size),
				Vector2.zero,
				1f / cell,
				0,
				SpriteMeshType.FullRect);

			GameObject holder = new GameObject("MoltenMetalChunk");
			holder.layer = 9;

			holder.AddComponent<Optout>();

			holder.transform.position = new Vector3(
				(chunkX * m_ChunkCells - m_Pad) * cell,
				(chunkY * m_ChunkCells - m_Pad) * cell,
				0f);

			SpriteRenderer renderer = holder.AddComponent<SpriteRenderer>();
			renderer.sprite = sprite;
			renderer.sortingLayerName = "Top";
			renderer.sortingOrder = 4;

			chunk = new Chunk();
			chunk.ChunkX = chunkX;
			chunk.ChunkY = chunkY;
			chunk.Holder = holder;
			chunk.Renderer = renderer;
			chunk.Texture = texture;
			chunk.Pixels = pixels;

			chunk.Material = BuildMaterial(texture);

			if (chunk.Material != null)
			{
				renderer.material = chunk.Material;
			}

			m_Chunks[key] = chunk;

			return chunk;
		}

		private Material BuildMaterial(Texture2D texture)
		{
			if (m_Shader == null)
			{
				return null;
			}

			MeltConfig config = MeltConfig.Current;
			Material material = null;

			try
			{
				material = new Material(m_Shader);
				material.mainTexture = texture;
				material.SetTexture("_MainTex", texture);
				material.SetFloat("_Emission", config.ShaderEmission);
				material.SetFloat("_NoiseScale", config.ShaderNoiseScale);
				material.SetFloat("_NoiseStrength", config.ShaderNoiseStrength);
				material.SetFloat("_FlowSpeed", config.ShaderFlowSpeed);
				material.SetFloat("_CrustContrast", config.ShaderCrustContrast);
				material.SetFloat("_Sheen", config.ShaderSheen);
				material.SetFloat("_EdgeSoftness", config.ShaderEdgeSoftness);
				material.SetFloat("_Rim", config.ShaderRim);

				return material;
			}
			catch
			{
				if (material != null)
				{
					Object.Destroy(material);
				}

				m_Shader = null;

				return null;
			}
		}

		private void Release(Chunk chunk)
		{
			if (chunk == null)
			{
				return;
			}

			if (chunk.Holder != null)
			{
				Object.Destroy(chunk.Holder);
			}

			if (chunk.Texture != null)
			{
				Object.Destroy(chunk.Texture);
			}

			if (chunk.Material != null)
			{
				Object.Destroy(chunk.Material);
			}
		}

		public void Wipe()
		{
			foreach (KeyValuePair<long, Chunk> pair in m_Chunks)
			{
				Release(pair.Value);
			}

			m_Chunks.Clear();
			m_Retired.Clear();
			m_Ready.Clear();
		}

		private void OnDestroy()
		{
			Wipe();
		}
	}
}
