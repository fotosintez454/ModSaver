using System.Collections.Generic;
using UnityEngine;

namespace RealisticMelting
{
	public static class CellWorld
	{
		public const byte Molten = 0;
		public const byte Frozen = 1;

		public static int Count;
		public static int Capacity;

		public static int[] X = new int[0];
		public static int[] Y = new int[0];
		public static float[] Temperature = new float[0];
		public static float[] MeltPoint = new float[0];
		public static Color32[] Tint = new Color32[0];
		public static byte[] State = new byte[0];
		public static byte[] Rest = new byte[0];
		public static byte[] Still = new byte[0];
		public static sbyte[] Dir = new sbyte[0];
		public static int[] FallTo = new int[0];
		public static float[] FallVel = new float[0];
		public static float[] FallRem = new float[0];

		public static bool CrustDirty = true;

		public static int WorldMask = (1 << 0) | (1 << 9) | (1 << 10) | (1 << 11) | (1 << 13);

		private const int GridBits = 6;
		private const int GridSpan = 1 << GridBits;
		private const int GridMask = GridSpan - 1;

		private static readonly Dictionary<long, int[]> s_Grid = new Dictionary<long, int[]>(256);

		[System.ThreadStatic]
		private static long s_CacheKey;

		[System.ThreadStatic]
		private static int[] s_CacheChunk;

		private static int[] GridChunk(int x, int y, bool create)
		{
			long key = Key(x >> GridBits, y >> GridBits);

			if (s_CacheChunk != null && s_CacheKey == key)
			{
				return s_CacheChunk;
			}

			int[] chunk;

			if (!s_Grid.TryGetValue(key, out chunk))
			{
				if (!create)
				{
					return null;
				}

				chunk = new int[GridSpan * GridSpan];
				s_Grid[key] = chunk;
			}

			s_CacheKey = key;
			s_CacheChunk = chunk;

			return chunk;
		}

		private static int GridGet(int x, int y)
		{
			int[] chunk = GridChunk(x, y, false);

			if (chunk == null)
			{
				return 0;
			}

			return chunk[((y & GridMask) << GridBits) | (x & GridMask)];
		}

		private static void GridSet(int x, int y, int value)
		{
			int[] chunk = GridChunk(x, y, value != 0);

			if (chunk == null)
			{
				return;
			}

			chunk[((y & GridMask) << GridBits) | (x & GridMask)] = value;
		}

		private static void WakeAround(int x, int y)
		{
			for (int dy = -1; dy <= 1; dy++)
			{
				for (int dx = -1; dx <= 1; dx++)
				{
					int value = GridGet(x + dx, y + dy);

					if (value != 0)
					{
						Still[value - 1] = 0;
					}
				}
			}
		}
		private static readonly List<int> s_Order = new List<int>(16384);
		private static readonly List<int> s_Riders = new List<int>(4096);
		private static readonly List<PhysicalBehaviour> s_Carriers = new List<PhysicalBehaviour>(16);
		private static int[] s_Buckets = new int[0];
		private static int[] s_Sorted = new int[0];
		private static readonly Dictionary<long, bool> s_SolidCache = new Dictionary<long, bool>(16384);
		private static readonly Dictionary<long, bool> s_WaterCache = new Dictionary<long, bool>(4096);
		private static readonly Dictionary<long, bool> s_LavaCache = new Dictionary<long, bool>(4096);

		private static Collider2D[] s_SolidHits = new Collider2D[128];
		private static int s_SolidHitCount;
		private static Vector2 s_SolidMin;
		private static Vector2 s_SolidMax;
		private static bool s_SolidBroad;
		private static WaterBehaviour[] s_Waters = new WaterBehaviour[0];
		private static LavaBehaviour[] s_Lavas = new LavaBehaviour[0];
		private static int s_LiquidScan = -10000;

		private static void RefreshLiquids()
		{
			if (s_Tick - s_LiquidScan < 120)
			{
				return;
			}

			s_LiquidScan = s_Tick;

			try
			{
				s_Waters = Object.FindObjectsOfType<WaterBehaviour>();
			}
			catch
			{
				s_Waters = new WaterBehaviour[0];
			}

			try
			{
				s_Lavas = Object.FindObjectsOfType<LavaBehaviour>();
			}
			catch
			{
				s_Lavas = new LavaBehaviour[0];
			}
		}

		public static float SlowFactor = 1f;

		public const float Gravity = 0.22f;

		private static void RefreshSolids()
		{
			s_SolidHitCount = 0;

			if (Count == 0)
			{
				return;
			}

			int minX = X[0];
			int maxX = X[0];
			int minY = Y[0];
			int maxY = Y[0];

			for (int i = 1; i < Count; i++)
			{
				if (X[i] < minX) minX = X[i];
				if (X[i] > maxX) maxX = X[i];
				if (Y[i] < minY) minY = Y[i];
				if (Y[i] > maxY) maxY = Y[i];
			}

			s_SolidMin = new Vector2(minX * s_CellSize - 4f, minY * s_CellSize - 4f);
			s_SolidMax = new Vector2((maxX + 1) * s_CellSize + 4f, (maxY + 1) * s_CellSize + 4f);

			try
			{
				s_SolidHitCount = Physics2D.OverlapAreaNonAlloc(s_SolidMin, s_SolidMax, s_SolidHits, WorldMask);

				if (s_SolidHitCount >= s_SolidHits.Length && s_SolidHits.Length < 1024)
				{
					s_SolidHits = new Collider2D[s_SolidHits.Length * 2];
					s_SolidHitCount = Physics2D.OverlapAreaNonAlloc(s_SolidMin, s_SolidMax, s_SolidHits, WorldMask);
				}

				s_SolidBroad = s_SolidHitCount > 192;
			}
			catch
			{
				s_SolidHitCount = 0;
				s_SolidBroad = true;
			}
		}
		private static readonly List<int> s_Doomed = new List<int>(256);

		private static float[] s_Scratch = new float[0];

		private static int[] s_Wait = new int[0];

		private static byte[] s_Phase = new byte[0];

		private static bool s_ThreadingBroken;

		private static float s_CellSize = 0.028f;
		private static int s_Tick;

		public static float CellSize
		{
			get { return s_CellSize; }
		}

		public static int Tick
		{
			get { return s_Tick; }
		}

		public static void Configure(float cellSize, int capacity)
		{
			capacity = Mathf.Clamp(capacity, 2000, 400000);

			if (Count == 0)
			{
				s_CellSize = Mathf.Clamp(cellSize, 0.012f, 0.15f);
			}

			if (Capacity == capacity && X.Length == capacity)
			{
				return;
			}

			if (Count > 0)
			{
				return;
			}

			Capacity = capacity;

			X = new int[capacity];
			Y = new int[capacity];
			Temperature = new float[capacity];
			MeltPoint = new float[capacity];
			Tint = new Color32[capacity];
			State = new byte[capacity];
			Rest = new byte[capacity];
			Still = new byte[capacity];
			Dir = new sbyte[capacity];
			FallTo = new int[capacity];
			FallVel = new float[capacity];
			FallRem = new float[capacity];
		}

		public static void Clear()
		{
			Count = 0;

			foreach (KeyValuePair<long, int[]> pair in s_Grid)
			{
				System.Array.Clear(pair.Value, 0, pair.Value.Length);
			}
			s_Order.Clear();
			s_SolidCache.Clear();
			s_WaterCache.Clear();
			s_LavaCache.Clear();

			CrustDirty = true;

			ResetLimits();
		}

		public static long Key(int x, int y)
		{
			return ((long)x << 32) ^ (uint)y;
		}

		public static int ToCell(float world)
		{
			return Mathf.FloorToInt(world / s_CellSize);
		}

		public static Vector2 ToWorld(int x, int y)
		{
			return new Vector2((x + 0.5f) * s_CellSize, (y + 0.5f) * s_CellSize);
		}

		public static bool Occupied(int x, int y)
		{
			return GridGet(x, y) != 0;
		}

		public static bool TryGetCell(int x, int y, out int slot)
		{
			int value = GridGet(x, y);

			slot = value - 1;

			return value != 0;
		}

		public static bool IsWorldSolid(int x, int y)
		{
			long key = Key(x, y);
			bool solid;

			if (s_SolidCache.TryGetValue(key, out solid))
			{
				return solid;
			}

			Vector2 point = ToWorld(x, y);
			bool inside = s_SolidHitCount > 0
				&& !s_SolidBroad
				&& point.x > s_SolidMin.x
				&& point.x < s_SolidMax.x
				&& point.y > s_SolidMin.y
				&& point.y < s_SolidMax.y;

			if (inside)
			{
				solid = false;

				for (int i = 0; i < s_SolidHitCount; i++)
				{
					Collider2D collider = s_SolidHits[i];

					if (collider == null)
					{
						continue;
					}

					Bounds box = collider.bounds;

					if (point.x < box.min.x || point.x > box.max.x || point.y < box.min.y || point.y > box.max.y)
					{
						continue;
					}

					if (collider.OverlapPoint(point))
					{
						solid = true;
						break;
					}
				}
			}
			else
			{
				try
				{
					solid = Physics2D.OverlapPoint(point, WorldMask) != null;
				}
				catch
				{
					solid = false;
				}
			}

			s_SolidCache[key] = solid;

			return solid;
		}

		public static bool IsWater(int x, int y)
		{
			if (s_Waters.Length == 0)
			{
				return false;
			}

			long key = Key(x, y);
			bool water;

			if (s_WaterCache.TryGetValue(key, out water))
			{
				return water;
			}

			Vector2 point = ToWorld(x, y);

			try
			{
				water = WaterBehaviour.IsPointUnderWater(point);
			}
			catch
			{
				water = false;
			}

			s_WaterCache[key] = water;

			return water;
		}

		public static bool IsGameLava(int x, int y)
		{
			if (s_Lavas.Length == 0)
			{
				return false;
			}

			long key = Key(x, y);
			bool lava;

			if (s_LavaCache.TryGetValue(key, out lava))
			{
				return lava;
			}

			try
			{
				lava = LavaBehaviour.IsPointInLava(ToWorld(x, y));
			}
			catch
			{
				lava = false;
			}

			s_LavaCache[key] = lava;

			return lava;
		}

		public static float CoolFloor(int slot)
		{
			float ambient = PhysicalBehaviour.AmbientTemperature;
			float span = Mathf.Max(0f, MeltPoint[slot] - ambient);

			return ambient + span * Mathf.Clamp01(MeltConfig.Current.CoolFloorFraction);
		}

		private static bool Open(int x, int y)
		{
			return GridGet(x, y) == 0 && !IsWorldSolid(x, y);
		}

		private static bool Free(int x, int y)
		{
			return Open(x, y) && !IsWater(x, y);
		}

		public static int Spawn(int x, int y, float temperature, float meltPoint, Color32 tint)
		{
			if (Count >= Capacity)
			{
				return -1;
			}

			if (GridGet(x, y) != 0)
			{
				return -1;
			}

			int slot = Count;
			Count++;

			X[slot] = x;
			Y[slot] = y;
			Temperature[slot] = temperature;
			MeltPoint[slot] = meltPoint;
			Tint[slot] = tint;
			State[slot] = Molten;
			Rest[slot] = 0;
			Still[slot] = 0;
			Dir[slot] = Random.value < 0.5f ? (sbyte)(-1) : (sbyte)1;
			FallTo[slot] = y;
			FallVel[slot] = 0f;
			FallRem[slot] = 0f;

			GridSet(x, y, slot + 1);

			if (State[slot] == Frozen)
			{
				CrustDirty = true;
			}

			return slot;
		}

		public static void RemoveAt(int slot)
		{
			if (slot < 0 || slot >= Count)
			{
				return;
			}

			int wakeX = X[slot];
			int wakeY = Y[slot];

			GridSet(wakeX, wakeY, 0);

			int last = Count - 1;

			if (slot != last)
			{
				X[slot] = X[last];
				Y[slot] = Y[last];
				Temperature[slot] = Temperature[last];
				MeltPoint[slot] = MeltPoint[last];
				Tint[slot] = Tint[last];
				State[slot] = State[last];
				Rest[slot] = Rest[last];
				Still[slot] = Still[last];
				Dir[slot] = Dir[last];
				FallTo[slot] = FallTo[last];
				FallVel[slot] = FallVel[last];
				FallRem[slot] = FallRem[last];

				GridSet(X[slot], Y[slot], slot + 1);
			}

			Count = last;
			CrustDirty = true;

			WakeAround(wakeX, wakeY);
		}

		public static void RemoveMany(List<int> slots)
		{
			if (slots == null || slots.Count == 0)
			{
				return;
			}

			slots.Sort();

			for (int i = slots.Count - 1; i >= 0; i--)
			{
				RemoveAt(slots[i]);
			}
		}

		private static void MoveTo(int slot, int x, int y)
		{
			int oldX = X[slot];
			int oldY = Y[slot];

			GridSet(oldX, oldY, 0);

			X[slot] = x;
			Y[slot] = y;
			Still[slot] = 0;

			GridSet(x, y, slot + 1);

			WakeAround(oldX, oldY);
		}

		public static void Step(float dt)
		{
			if (Count == 0)
			{
				return;
			}

			s_Tick++;

			if ((s_Tick & 1) == 0)
			{
				s_SolidCache.Clear();
				RefreshSolids();
			}

			if ((s_Tick & 63) == 0)
			{
				s_WaterCache.Clear();
				s_LavaCache.Clear();
			}

			RefreshLiquids();

			SimulateHeat(dt);
			EvictStuck(MeltConfig.Current);
			Advect(dt, MeltConfig.Current);
			MoveCells();
			Prune();
		}

		private static void SimulateHeat(float dt)
		{
			MeltConfig config = MeltConfig.Current;
			float ambient = PhysicalBehaviour.AmbientTemperature;
			float conduction = Mathf.Clamp01(config.HeatConduction * dt);

			if (s_Scratch.Length < Count)
			{
				s_Scratch = new float[Mathf.Max(Capacity, Count)];
			}

			bool threaded = config.WorkerThreads && !s_ThreadingBroken && Count > 1500;

			if (threaded)
			{
				try
				{
					float cooling = config.CoolingRate;

					float surfaceCooling = config.SurfaceCooling;

					System.Threading.Tasks.Parallel.For(0, Count, index =>
					{
						s_Scratch[index] = Conduct(index, conduction, ambient, cooling, surfaceCooling, dt);
					});
				}
				catch
				{
					s_ThreadingBroken = true;
					threaded = false;
				}
			}

			if (!threaded)
			{
				for (int index = 0; index < Count; index++)
				{
					s_Scratch[index] = Conduct(index, conduction, ambient, config.CoolingRate, config.SurfaceCooling, dt);
				}
			}

			for (int i = 0; i < Count; i++)
			{
				float temperature = s_Scratch[i];

				int cx = X[i];
				int cy = Y[i];
				int above;
				bool capped = Occupied(cx, cy + 1);

				if (!capped || !Occupied(cx, cy - 1) || !Occupied(cx - 1, cy) || !Occupied(cx + 1, cy))
				{
					if (config.WaterCooling > 0f && (IsWater(cx, cy - 1) || IsWater(cx, cy)))
					{
						temperature -= config.WaterCooling * dt;
					}

					if (config.TopCooling > 0f && !TryGetCell(cx, cy + 1, out above))
					{
						temperature -= config.TopCooling * dt;
					}

					if (IsGameLava(cx, cy))
					{
						temperature = Mathf.Max(temperature, MeltPoint[i] + config.SuperheatOnMelt);
					}
				}

				float floor = CoolFloor(i);

				if (temperature < floor)
				{
					temperature = floor;
				}

				Temperature[i] = temperature;
				State[i] = Molten;
			}
		}

		private static float Conduct(int slot, float conduction, float ambient, float coolingRate, float surfaceCooling, float dt)
		{
			int x = X[slot];
			int y = Y[slot];

			if ((s_Tick & 3) != (slot & 3)
				&& Occupied(x - 1, y)
				&& Occupied(x + 1, y)
				&& Occupied(x, y - 1)
				&& Occupied(x, y + 1))
			{
				return Temperature[slot];
			}

			float sum = 0f;
			int neighbours = 0;

			int other;

			if (TryGetCell(x - 1, y, out other))
			{
				sum += Temperature[other];
				neighbours++;
			}

			if (TryGetCell(x + 1, y, out other))
			{
				sum += Temperature[other];
				neighbours++;
			}

			if (TryGetCell(x, y - 1, out other))
			{
				sum += Temperature[other];
				neighbours++;
			}

			if (TryGetCell(x, y + 1, out other))
			{
				sum += Temperature[other];
				neighbours++;
			}

			float temperature = Temperature[slot];

			if (neighbours > 0)
			{
				temperature += (sum / neighbours - temperature) * conduction;
			}

			float exposure = (4 - neighbours) * 0.25f;

			if (!Occupied(x, y + 1))
			{
				exposure += Mathf.Clamp(surfaceCooling, 0f, 6f);
			}

			if (exposure > 0f)
			{
				temperature = Mathf.Max(ambient, temperature - coolingRate * exposure * dt);
			}

			return temperature;
		}

		private static void EvictStuck(MeltConfig config)
		{
			if (!config.EvictStuckCells || Count == 0)
			{
				return;
			}

			int share = Mathf.Clamp(config.EvictShare, 1, 16);

			for (int i = s_Tick % share; i < Count; i += share)
			{
				if (!IsWorldSolid(X[i], Y[i]))
				{
					continue;
				}

				if (IsInterior(X[i], Y[i]))
				{
					continue;
				}

				Displace(i);
			}
		}

		private static int ColumnAbove(int x, int y, int limit)
		{
			int count = 0;

			for (int step = 1; step <= limit; step++)
			{
				if (!Occupied(x, y + step))
				{
					break;
				}

				count++;
			}

			return count;
		}

		private static void Prepare(MeltConfig config, float thickness)
		{
			if (s_Wait.Length < Count)
			{
				s_Wait = new int[Mathf.Max(Capacity, Count)];
				s_Phase = new byte[Mathf.Max(Capacity, Count)];
			}

			if (config.WorkerThreads && !s_ThreadingBroken && Count > 1500)
			{
				try
				{
					System.Threading.Tasks.Parallel.For(0, Count, index =>
					{
						Classify(index, config, thickness);
					});

					return;
				}
				catch
				{
					s_ThreadingBroken = true;
				}
			}

			for (int index = 0; index < Count; index++)
			{
				Classify(index, config, thickness);
			}
		}

		private static void Classify(int slot, MeltConfig config, float thickness)
		{
			MeltPhase phase = MeltPhases.Of(Temperature[slot], MeltPoint[slot], config);

			s_Phase[slot] = (byte)phase;
			s_Wait[slot] = ViscosityTicks(slot, config, thickness, phase);
		}

		private static int ViscosityTicks(int slot, MeltConfig config, float thickness, MeltPhase phase)
		{
			float over = Temperature[slot] - MeltPoint[slot];
			float hot = Mathf.Clamp01(over / Mathf.Max(1f, config.FullyMoltenMargin));

			float ticks = Mathf.Lerp(config.ViscosityTicksCold, config.ViscosityTicksHot, hot) * thickness;

			ticks *= MeltPhases.Thickness(phase);
			ticks /= Mathf.Clamp(config.FlowMultiplier, 0.25f, 16f);
			ticks *= Mathf.Clamp(SlowFactor, 1f, 20f);

			return Mathf.Clamp(Mathf.RoundToInt(ticks), 1, 600);
		}

		private static int MoltenNeighbours(int x, int y)
		{
			int count = 0;

			if (Occupied(x - 1, y))
			{
				count++;
			}

			if (Occupied(x + 1, y))
			{
				count++;
			}

			if (Occupied(x, y + 1))
			{
				count++;
			}

			if (Occupied(x - 1, y + 1))
			{
				count++;
			}

			if (Occupied(x + 1, y + 1))
			{
				count++;
			}

			return count;
		}

		private static void MoveCells()
		{
			MeltConfig config = MeltConfig.Current;
			MeltStyle style = MeltRuntime.CurrentStyle;
			float thickness = MeltStyles.Thickness(style);
			float flowChance = MeltStyles.FlowChance(style) * Mathf.Clamp(config.FlowMultiplier, 0.25f, 16f);
			int sticky = MeltStyles.Sticky(style);
			int fall = Mathf.Clamp(config.FallSpeed, 1, 4);
			int air = Mathf.Clamp(config.AirFallBonus, 0, 8);
			int spread = Mathf.Clamp(config.MaxSpread, 1, 16);
			int leveling = Mathf.Max(1, config.LevelingPressure);
			float slowGate = Mathf.Clamp(SlowFactor, 1f, 20f);

			BuildOrder();

			Prepare(config, thickness);

			sbyte bias = (s_Tick & 1) == 0 ? (sbyte)1 : (sbyte)(-1);

			for (int n = 0; n < s_Order.Count; n++)
			{
				int i = s_Order[n];

				if (i >= Count)
				{
					continue;
				}

				if (Still[i] < 250)
				{
					Still[i]++;
				}

				int x = X[i];
				int y = Y[i];

				if (IsWater(x, y))
				{
					if (Open(x, y + 1))
					{
						MoveTo(i, x, y + 1);
						Still[i] = 0;
					}
					else if (Free(x - 1, y))
					{
						MoveTo(i, x - 1, y);
						Still[i] = 0;
					}
					else if (Free(x + 1, y))
					{
						MoveTo(i, x + 1, y);
						Still[i] = 0;
					}

					continue;
				}

				if (config.SleepSettled && Still[i] >= config.SleepTicks && ((s_Tick + i) & 7) != 0)
				{
					continue;
				}

				if (config.SleepSettled
					&& Still[i] >= config.SleepTicks
					&& !Free(x, y - 1)
					&& !Free(x - 1, y)
					&& !Free(x + 1, y)
					&& !Free(x - 1, y - 1)
					&& !Free(x + 1, y - 1))
				{
					continue;
				}

				MeltPhase phase = (MeltPhase)s_Phase[i];

				bool airborne = Free(x, y - 1) && Free(x, y - 2);

				if (!airborne && Rest[i] < s_Wait[i])
				{
					Rest[i]++;
					continue;
				}

				Rest[i] = 0;

				int dropped = 0;
				int limit = airborne ? fall + air : fall;

				if (airborne)
				{
					int scan = Y[i] - 1;
					int reach = Y[i] - 64;

					while (scan > reach && Free(X[i], scan))
					{
						scan--;
					}

					FallTo[i] = scan + 1;

					float velocity = FallVel[i];

					if (velocity < fall)
					{
						velocity = fall;
					}

					velocity += Gravity;

					float ceiling = fall + air + 8f;

					if (velocity > ceiling)
					{
						velocity = ceiling;
					}

					FallVel[i] = velocity;
					FallRem[i] += velocity / slowGate;

					int fallSteps = (int)FallRem[i];

					if (fallSteps > 24)
					{
						fallSteps = 24;
					}

					FallRem[i] -= fallSteps;
					limit = fallSteps;

					int target = FallTo[i];

					while (dropped < limit && Y[i] - 1 >= target && GridGet(X[i], Y[i] - 1) == 0)
					{
						MoveTo(i, X[i], Y[i] - 1);
						dropped++;
					}

					if (dropped < limit)
					{
						FallVel[i] = 0f;
						FallRem[i] = 0f;
					}
				}
				else
				{
					FallVel[i] = 0f;
					FallRem[i] = 0f;
				}

				while (dropped < limit && Free(X[i], Y[i] - 1))
				{
					MoveTo(i, X[i], Y[i] - 1);
					dropped++;
				}

				if (dropped > 0)
				{
					continue;
				}

				x = X[i];
				y = Y[i];

				sbyte dir = Dir[i] == 0 ? bias : Dir[i];

				float slump = MeltPhases.Slump(phase);

				if (slump >= 1f || Random.value < slump)
				{
					if (Free(x + dir, y - 1))
					{
						MoveTo(i, x + dir, y - 1);
						continue;
					}

					if (Free(x - dir, y - 1))
					{
						Dir[i] = (sbyte)(-dir);
						MoveTo(i, x - dir, y - 1);
						continue;
					}
				}

				int pressure = ColumnAbove(x, y, spread + 2);
				bool pressed = pressure >= leveling;

				if (pressed)
				{
					if (Free(x + dir, y - 1))
					{
						MoveTo(i, x + dir, y - 1);
						continue;
					}

					if (Free(x - dir, y - 1))
					{
						Dir[i] = (sbyte)(-dir);
						MoveTo(i, x - dir, y - 1);
						continue;
					}
				}

				bool peak = false;

				if (config.LevelSurface && !Occupied(x, y + 1))
				{
					if (!Occupied(x + dir, y) && !Occupied(x + dir, y - 1))
					{
						peak = true;
					}
					else if (!Occupied(x - dir, y) && !Occupied(x - dir, y - 1))
					{
						dir = (sbyte)(-dir);
						Dir[i] = dir;
						peak = true;
					}
				}

				if (!pressed && !peak)
				{
					if (MoltenNeighbours(x, y) >= sticky + MeltPhases.StickyBonus(phase))
					{
						continue;
					}

					if (Random.value > flowChance * MeltPhases.Flow(phase))
					{
						continue;
					}
				}

				int steps = 1;

				if (pressed)
				{
					steps = Mathf.Clamp(Mathf.RoundToInt(pressure * MeltPhases.Flow(phase)), 1, spread);
				}

				if (peak)
				{
					steps = Mathf.Max(steps, Mathf.Clamp(config.SurfaceSlide, 1, spread));
				}

				int slid = 0;
				bool cohesion = config.Cohesion;

				while (slid < steps && Free(X[i] + dir, Y[i]))
				{
					if (cohesion && NeighboursAround(X[i] + dir, Y[i], X[i], Y[i]) == 0)
					{
						break;
					}

					MoveTo(i, X[i] + dir, Y[i]);
					slid++;

					if (Free(X[i], Y[i] - 1))
					{
						break;
					}
				}

				if (slid > 0)
				{
					continue;
				}

				dir = (sbyte)(-dir);
				Dir[i] = dir;

				while (slid < steps && Free(X[i] + dir, Y[i]))
				{
					if (cohesion && NeighboursAround(X[i] + dir, Y[i], X[i], Y[i]) == 0)
					{
						break;
					}

					MoveTo(i, X[i] + dir, Y[i]);
					slid++;

					if (Free(X[i], Y[i] - 1))
					{
						break;
					}
				}
			}
		}

		private static int CompareByHeight(int a, int b)
		{
			return Y[a].CompareTo(Y[b]);
		}

		private static void BuildOrder()
		{
			s_Order.Clear();

			if (Count == 0)
			{
				return;
			}

			int lowest = int.MaxValue;
			int highest = int.MinValue;

			for (int i = 0; i < Count; i++)
			{
				int y = Y[i];

				if (y < lowest)
				{
					lowest = y;
				}

				if (y > highest)
				{
					highest = y;
				}
			}

			int span = highest - lowest + 1;

			if (span < 1 || span > 8192)
			{
				for (int i = 0; i < Count; i++)
				{
					s_Order.Add(i);
				}

				s_Order.Sort(CompareByHeight);

				return;
			}

			if (s_Buckets.Length < span)
			{
				s_Buckets = new int[span];
			}

			for (int i = 0; i < span; i++)
			{
				s_Buckets[i] = 0;
			}

			for (int i = 0; i < Count; i++)
			{
				s_Buckets[Y[i] - lowest]++;
			}

			int running = 0;

			for (int i = 0; i < span; i++)
			{
				int held = s_Buckets[i];
				s_Buckets[i] = running;
				running += held;
			}

			if (s_Sorted.Length < Count)
			{
				s_Sorted = new int[Mathf.Max(Capacity, Count)];
			}

			for (int i = 0; i < Count; i++)
			{
				int bucket = Y[i] - lowest;
				s_Sorted[s_Buckets[bucket]] = i;
				s_Buckets[bucket]++;
			}

			for (int i = 0; i < Count; i++)
			{
				s_Order.Add(s_Sorted[i]);
			}
		}

		public static bool IsInterior(int x, int y)
		{
			if (!Occupied(x - 1, y) || !Occupied(x + 1, y) || !Occupied(x, y - 1) || !Occupied(x, y + 1))
			{
				return false;
			}

			if (!Occupied(x - 1, y - 1) || !Occupied(x + 1, y - 1))
			{
				return false;
			}

			return Occupied(x - 1, y + 1) && Occupied(x + 1, y + 1);
		}

		private static int NeighboursAround(int x, int y, int skipX, int skipY)
		{
			int found = 0;

			for (int dy = -1; dy <= 1; dy++)
			{
				for (int dx = -1; dx <= 1; dx++)
				{
					if (dx == 0 && dy == 0)
					{
						continue;
					}

					int nx = x + dx;
					int ny = y + dy;

					if (nx == skipX && ny == skipY)
					{
						continue;
					}

					if (Occupied(nx, ny))
					{
						found++;
					}
				}
			}

			return found;
		}

		private static readonly Dictionary<int, Vector2> s_Drift = new Dictionary<int, Vector2>(16);

		public static void Advect(float dt, MeltConfig config)
		{
			if (!config.CarryWithContainers || Count == 0)
			{
				return;
			}

			if (Global.main == null || Global.main.PhysicalObjectsInWorldByTransform == null)
			{
				return;
			}

			float least = Mathf.Max(0.004f, config.CarrySpeed);
			int room = Mathf.Clamp(config.MaxCarriers, 1, 16);

			s_Carriers.Clear();

			if (s_Drift.Count > 64)
			{
				s_Drift.Clear();
			}

			foreach (PhysicalBehaviour phys in Global.main.PhysicalObjectsInWorldByTransform.Values)
			{
				if (phys == null || phys.rigidbody == null)
				{
					continue;
				}

				if (phys.rigidbody.velocity.sqrMagnitude < least * least)
				{
					continue;
				}

				s_Carriers.Add(phys);

				if (s_Carriers.Count >= room)
				{
					break;
				}
			}

			for (int c = 0; c < s_Carriers.Count; c++)
			{
				Carry(s_Carriers[c], dt);
			}
		}

		private static void Carry(PhysicalBehaviour phys, float dt)
		{
			Collider2D shape = phys.GetComponent<Collider2D>();

			if (shape == null)
			{
				return;
			}

			Bounds box = shape.bounds;
			Vector2 speed = phys.rigidbody.velocity;

			int id = phys.GetInstanceID();
			Vector2 drift;

			if (!s_Drift.TryGetValue(id, out drift))
			{
				drift = Vector2.zero;
			}

			drift.x += speed.x * dt / s_CellSize;
			drift.y += speed.y * dt / s_CellSize;

			int stepX = Mathf.Clamp(Mathf.RoundToInt(drift.x), -10, 10);
			int stepY = Mathf.Clamp(Mathf.RoundToInt(drift.y), -10, 10);

			drift.x -= stepX;
			drift.y -= stepY;

			if (drift.x > 6f || drift.x < -6f)
			{
				drift.x = 0f;
			}

			if (drift.y > 6f || drift.y < -6f)
			{
				drift.y = 0f;
			}

			s_Drift[id] = drift;

			if (stepX == 0 && stepY == 0)
			{
				return;
			}

			int left = ToCell(box.min.x) - 1;
			int right = ToCell(box.max.x) + 1;
			int bottom = ToCell(box.min.y) - 1;
			int top = ToCell(box.max.y) + 1;

			if (right <= left || top <= bottom)
			{
				return;
			}

			s_Riders.Clear();

			for (int i = 0; i < Count; i++)
			{
				int x = X[i];
				int y = Y[i];

				if (x < left || x > right || y < bottom || y > top)
				{
					continue;
				}

				s_Riders.Add(i);
			}

			if (s_Riders.Count == 0)
			{
				return;
			}

			Shift(stepX, 0);
			Shift(0, stepY);

			for (int n = 0; n < s_Riders.Count; n++)
			{
				int slot = s_Riders[n];

				if (slot >= Count)
				{
					continue;
				}

				if (IsWorldSolid(X[slot], Y[slot]))
				{
					Displace(slot);
				}
			}
		}

		private static void Shift(int stepX, int stepY)
		{
			if (stepX == 0 && stepY == 0)
			{
				return;
			}

			int dirX = stepX > 0 ? 1 : (stepX < 0 ? -1 : 0);
			int dirY = stepY > 0 ? 1 : (stepY < 0 ? -1 : 0);
			int moves = Mathf.Max(Mathf.Abs(stepX), Mathf.Abs(stepY));

			for (int pass = 0; pass < moves; pass++)
			{
				if (dirX > 0 || dirY > 0)
				{
					for (int n = s_Riders.Count - 1; n >= 0; n--)
					{
						StepRider(s_Riders[n], dirX, dirY);
					}
				}
				else
				{
					for (int n = 0; n < s_Riders.Count; n++)
					{
						StepRider(s_Riders[n], dirX, dirY);
					}
				}
			}
		}

		private static void StepRider(int slot, int dirX, int dirY)
		{
			if (slot >= Count)
			{
				return;
			}

			int nx = X[slot] + dirX;
			int ny = Y[slot] + dirY;

			if (!Free(nx, ny))
			{
				return;
			}

			MoveTo(slot, nx, ny);
			Still[slot] = 0;
		}

		private static bool s_LimitsReady;
		private static float s_LimitMinX = -1000f;
		private static float s_LimitMaxX = 1000f;
		private static float s_LimitMinY = -1000f;
		private static float s_LimitMaxY = 1000f;

		public static void ResetLimits()
		{
			s_LimitsReady = false;
		}

		private static void EnsureLimits()
		{
			if (s_LimitsReady)
			{
				return;
			}

			s_LimitsReady = true;

			s_LimitMinX = -1000f;
			s_LimitMaxX = 1000f;
			s_LimitMinY = -1000f;
			s_LimitMaxY = 1000f;

			try
			{
				Collider2D[] all = Object.FindObjectsOfType<Collider2D>();
				bool found = false;
				Bounds total = new Bounds();

				for (int i = 0; i < all.Length; i++)
				{
					Collider2D collider = all[i];

					if (collider == null || collider.gameObject.layer != 11)
					{
						continue;
					}

					if (!found)
					{
						total = collider.bounds;
						found = true;
					}
					else
					{
						total.Encapsulate(collider.bounds);
					}
				}

				if (found && total.size.x > 1f && total.size.y > 1f)
				{
					const float margin = 200f;

					s_LimitMinX = total.min.x - margin;
					s_LimitMaxX = total.max.x + margin;
					s_LimitMinY = total.min.y - margin;
					s_LimitMaxY = total.max.y + margin;
				}
			}
			catch
			{
			}
		}

		private static void Prune()
		{
			EnsureLimits();

			float size = s_CellSize;
			int minX = Mathf.FloorToInt(s_LimitMinX / size);
			int maxX = Mathf.FloorToInt(s_LimitMaxX / size);
			int minY = Mathf.FloorToInt(s_LimitMinY / size);
			int maxY = Mathf.FloorToInt(s_LimitMaxY / size);

			s_Doomed.Clear();

			for (int i = 0; i < Count; i++)
			{
				if (Y[i] < minY || Y[i] > maxY || X[i] > maxX || X[i] < minX)
				{
					s_Doomed.Add(i);
				}
			}

			RemoveMany(s_Doomed);
		}

		public static bool Displace(int slot)
		{
			int x = X[slot];
			int y = Y[slot];

			for (int step = 1; step <= 10; step++)
			{
				if (Free(x, y + step))
				{
					MoveTo(slot, x, y + step);
					return true;
				}

				if (Free(x - step, y))
				{
					MoveTo(slot, x - step, y);
					return true;
				}

				if (Free(x + step, y))
				{
					MoveTo(slot, x + step, y);
					return true;
				}
			}

			return false;
		}

		public static void AddHeat(Vector2 centre, float radius, float amount)
		{
			if (Count == 0)
			{
				return;
			}

			int cx = ToCell(centre.x);
			int cy = ToCell(centre.y);
			int range = Mathf.Max(1, Mathf.CeilToInt(radius / s_CellSize));
			int rangeSquared = range * range;

			for (int dx = -range; dx <= range; dx++)
			{
				for (int dy = -range; dy <= range; dy++)
				{
					if (dx * dx + dy * dy > rangeSquared)
					{
						continue;
					}

					int slot;

					if (TryGetCell(cx + dx, cy + dy, out slot))
					{
						Temperature[slot] += amount;
					}
				}
			}
		}

		public static void CoolAll()
		{
			for (int i = 0; i < Count; i++)
			{
				Temperature[i] = CoolFloor(i);
				State[i] = Molten;
			}
		}
	}
}
