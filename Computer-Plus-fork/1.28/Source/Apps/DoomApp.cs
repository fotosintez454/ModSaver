using System.Collections.Generic;
using UnityEngine;

namespace Windoll98
{
	public sealed class DoomDemon
	{
		public float X;
		public float Y;
		public int Kind;
		public int Health;
		public bool Alive;
		public float NextAttack;
		public float HurtUntil;
	}

	public sealed class DoomShot
	{
		public float X;
		public float Y;
		public float Vx;
		public float Vy;
		public bool Alive;
	}

	public sealed class DoomPickup
	{
		public float X;
		public float Y;
		public bool Medkit;
		public bool Taken;
	}

	public sealed class DoomState
	{
		public int Level;
		public float Px;
		public float Py;
		public float DirX = 1f;
		public float DirY;
		public float PlaneX;
		public float PlaneY = 0.66f;

		public int Health = 100;
		public int Ammo = 32;
		public int Kills;
		public int Score;
		public bool Dead;
		public bool Won;

		public readonly List<DoomDemon> Demons = new List<DoomDemon>();
		public readonly List<DoomShot> Shots = new List<DoomShot>();
		public readonly List<DoomPickup> Pickups = new List<DoomPickup>();

		public float[] Depth;
		public float LastTime = -1f;
		public float MuzzleUntil = -1f;
		public float HurtUntil = -1f;
		public float FireReady;
		public float Bob;
		public string Message = string.Empty;
		public float MessageUntil = -1f;
	}

	public static class DoomApp
	{
		public const string Id = "doom";
		public static int Rays = 160;

		private static int ViewW = 320;
		private static int ViewH = 160;
		private const int HudHeight = 60;
		private const float FireDelay = 0.42f;

		private static readonly string[] LevelOne =
		{
			"################",
			"#P.....#......B#",
			"#..###.#.####..#",
			"#..#a..#....#..#",
			"#..#.##+###.#..#",
			"#..#.#E...#.#h.#",
			"#....#.##.#....#",
			"####.#.#E.#.####",
			"#....#.#..#....#",
			"#.##.#.####.##.#",
			"#.#h.#......#..#",
			"#.#..######.#..#",
			"#.#E.....a..#.E#",
			"#.##########.###",
			"#..............#",
			"################"
		};

		private static readonly string[] LevelTwo =
		{
			"################",
			"#P...=====....B#",
			"#.##.=...=.##..#",
			"#.#a.=.E.=..#..#",
			"#.#..=...=..#.h#",
			"#.#..==+==..#..#",
			"#.#.........####",
			"#.#.######E....#",
			"#.#.#B...#.###.#",
			"#...#.##.#.#a#.#",
			"###.#.#h.#.#.#.#",
			"#...#.#..#...#.#",
			"#.###.#E.#####.#",
			"#.....#..a.....#",
			"#######.########",
			"################"
		};

		private static readonly string[] LevelThree =
		{
			"################",
			"#P....++....E..#",
			"#.####+..+####.#",
			"#.#B..+..+..B#.#",
			"#.#.##+++##.#..#",
			"#.#.#a.....#.#h#",
			"#.#.#.#####..#.#",
			"#...#.#E.B#..#.#",
			"###.#.#...#..#.#",
			"#a..#.##.##..#.#",
			"#.###......#.#.#",
			"#.#..#####.#.#.#",
			"#.#B.#h.a#.#.#E#",
			"#.##.#...#.#.#.#",
			"#....#####...#.#",
			"################"
		};

		private static readonly string[][] Levels = { LevelOne, LevelTwo, LevelThree };

		private static readonly List<DoomDemon> ordered = new List<DoomDemon>();

		public static void Install()
		{
			Apps.Define(Id, "DOOMBOX", "dom16", "dom8", 24, 28, 332, 260, false);
			Apps.Install(Id, Create, Draw, Key);
		}

		private static object Create()
		{
			DoomState state = new DoomState();
			state.Depth = new float[Rays];
			Build(state, 0);
			return state;
		}

		private static string[] Map(DoomState state)
		{
			return Levels[Mathf.Clamp(state.Level, 0, Levels.Length - 1)];
		}

		private static void Restart(DoomState state)
		{
			state.Health = 100;
			state.Ammo = 32;
			state.Kills = 0;
			state.Score = 0;
			Build(state, 0);
		}

		private static void Build(DoomState state, int level)
		{
			state.Level = Mathf.Clamp(level, 0, Levels.Length - 1);
			state.Dead = false;
			state.Won = false;
			state.DirX = 1f;
			state.DirY = 0f;
			state.PlaneX = 0f;
			state.PlaneY = 0.66f;
			state.Px = 1.5f;
			state.Py = 1.5f;
			state.MuzzleUntil = -1f;
			state.HurtUntil = -1f;
			state.FireReady = 0f;
			state.Demons.Clear();
			state.Shots.Clear();
			state.Pickups.Clear();
			if (state.Depth == null || state.Depth.Length != Rays)
			{
				state.Depth = new float[Rays];
			}

			string[] map = Map(state);
			for (int y = 0; y < map.Length; y++)
			{
				string row = map[y];
				for (int x = 0; x < row.Length; x++)
				{
					char cell = row[x];
					if (cell == 'P')
					{
						state.Px = x + 0.5f;
						state.Py = y + 0.5f;
					}
					else if (cell == 'E' || cell == 'B')
					{
						DoomDemon demon = new DoomDemon();
						demon.X = x + 0.5f;
						demon.Y = y + 0.5f;
						demon.Kind = cell == 'B' ? 1 : 0;
						demon.Health = demon.Kind == 1 ? 9 : 4;
						demon.Alive = true;
						state.Demons.Add(demon);
					}
					else if (cell == 'h' || cell == 'a')
					{
						DoomPickup pickup = new DoomPickup();
						pickup.X = x + 0.5f;
						pickup.Y = y + 0.5f;
						pickup.Medkit = cell == 'h';
						state.Pickups.Add(pickup);
					}
				}
			}
		}

		private static bool Solid(DoomState state, float x, float y)
		{
			string[] map = Map(state);
			int cx = (int)x;
			int cy = (int)y;
			if (cy < 0 || cy >= map.Length || cx < 0 || cx >= map[cy].Length)
			{
				return true;
			}

			char cell = map[cy][cx];
			return cell == '#' || cell == '=' || cell == '+';
		}

		private static bool Clear(DoomState state, float x0, float y0, float x1, float y1)
		{
			float dx = x1 - x0;
			float dy = y1 - y0;
			float distance = Mathf.Sqrt(dx * dx + dy * dy);
			int steps = (int)(distance / 0.2f) + 1;
			for (int i = 1; i < steps; i++)
			{
				float t = (float)i / steps;
				if (Solid(state, x0 + dx * t, y0 + dy * t))
				{
					return false;
				}
			}

			return true;
		}

		private static void Layout(OsRect c)
		{
			int width = c.W - 12;
			if (width > 620)
			{
				width = 620;
			}

			if (width < 160)
			{
				width = 160;
			}

			ViewW = width - (width & 1);
			int height = c.H - HudHeight - 16;
			if (height > 420)
			{
				height = 420;
			}

			if (height < 96)
			{
				height = 96;
			}

			ViewH = height;
			Rays = ViewW / 2;
		}

		private static void Draw(Painter p, OsMachine machine, OsWindow w, OsRect c)
		{
			Layout(c);
			DoomState state = w.State as DoomState;
			if (state == null || state.Depth == null)
			{
				state = new DoomState();
				state.Depth = new float[Rays];
				Build(state, 0);
				w.State = state;
			}

			if (state.Depth.Length != Rays)
			{
				state.Depth = new float[Rays];
			}

			float dt = state.LastTime < 0f ? 0f : Mathf.Clamp(machine.Time - state.LastTime, 0f, 0.1f);
			state.LastTime = machine.Time;
			bool focused = WindowManager.Top(machine) == w && !w.Min;
			bool running = !state.Dead && !state.Won && Remaining(state) > 0;

			if (running)
			{
				if (focused)
				{
					Move(state, machine, dt);
				}

				UpdateDemons(state, machine, dt);
				UpdateShots(state, machine, dt);
				UpdatePickups(state, machine);
			}

			p.R(c.X, c.Y, c.W, c.H, OsColors.Face);
			int vx = c.X + 6;
			int vy = c.Y + 6;
			p.Sunken(c.X + 4, c.Y + 4, ViewW + 4, ViewH + 4, OsColors.Black);
			p.ClipPush(vx, vy, ViewW, ViewH);
			CastWalls(p, state, vx, vy);
			CastThings(p, state, machine, vx, vy);
			Weapon(p, state, machine, vx, vy);
			Overlay(p, state, machine, vx, vy);
			p.ClipPop();

			WidgetState view = Widgets.Wid("dmview", vx, vy, ViewW, ViewH, false);
			if (view.Down && running)
			{
				Fire(state, machine);
			}

			Hud(p, state, machine, c);
		}

		private static void Move(DoomState state, OsMachine machine, float dt)
		{
			bool running = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			float speed = (running ? 3.4f : 2.2f) * dt;
			float turn = 2.4f * dt;
			float forward = 0f;
			float strafe = 0f;
			float rotate = 0f;

			if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
			{
				forward += 1f;
			}

			if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
			{
				forward -= 1f;
			}

			if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
			{
				rotate -= 1f;
			}

			if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
			{
				rotate += 1f;
			}

			if (Input.GetKey(KeyCode.Q))
			{
				strafe -= 1f;
			}

			if (Input.GetKey(KeyCode.E))
			{
				strafe += 1f;
			}

			if (Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.LeftControl))
			{
				Fire(state, machine);
			}

			if (rotate != 0f)
			{
				float angle = rotate * turn;
				float cos = Mathf.Cos(angle);
				float sin = Mathf.Sin(angle);
				float dx = state.DirX;
				float dy = state.DirY;
				state.DirX = dx * cos - dy * sin;
				state.DirY = dx * sin + dy * cos;
				float px = state.PlaneX;
				float py = state.PlaneY;
				state.PlaneX = px * cos - py * sin;
				state.PlaneY = px * sin + py * cos;
			}

			float nx = state.Px + (state.DirX * forward - state.DirY * strafe) * speed;
			float ny = state.Py + (state.DirY * forward + state.DirX * strafe) * speed;
			if (!Solid(state, nx, state.Py))
			{
				state.Px = nx;
			}

			if (!Solid(state, state.Px, ny))
			{
				state.Py = ny;
			}

			if (forward != 0f || strafe != 0f)
			{
				state.Bob += dt * (running ? 11f : 8f);
			}
		}

		private static void UpdateDemons(DoomState state, OsMachine machine, float dt)
		{
			for (int i = 0; i < state.Demons.Count; i++)
			{
				DoomDemon demon = state.Demons[i];
				if (!demon.Alive)
				{
					continue;
				}

				float dx = state.Px - demon.X;
				float dy = state.Py - demon.Y;
				float distance = Mathf.Sqrt(dx * dx + dy * dy);
				if (distance > 11f || distance < 0.0001f)
				{
					continue;
				}

				bool visible = Clear(state, demon.X, demon.Y, state.Px, state.Py);

				float hold = demon.Kind == 1 ? 3.2f : 0.8f;
				float step = (demon.Kind == 1 ? 0.7f : 1.15f) * dt;
				if (distance > hold)
				{
					float nx = demon.X + dx / distance * step;
					float ny = demon.Y + dy / distance * step;
					if (!Solid(state, nx, demon.Y))
					{
						demon.X = nx;
					}

					if (!Solid(state, demon.X, ny))
					{
						demon.Y = ny;
					}
				}

				if (machine.Time < demon.NextAttack || !visible)
				{
					continue;
				}

				if (demon.Kind == 1)
				{
					demon.NextAttack = machine.Time + 2.4f;
					DoomShot shot = new DoomShot();
					shot.X = demon.X;
					shot.Y = demon.Y;
					shot.Vx = dx / distance * 3.4f;
					shot.Vy = dy / distance * 3.4f;
					shot.Alive = true;
					state.Shots.Add(shot);
					continue;
				}

				if (distance <= 0.9f)
				{
					demon.NextAttack = machine.Time + 0.8f;
					Hurt(state, machine, 9);
				}
			}
		}

		private static void UpdateShots(DoomState state, OsMachine machine, float dt)
		{
			for (int i = state.Shots.Count - 1; i >= 0; i--)
			{
				DoomShot shot = state.Shots[i];
				shot.X += shot.Vx * dt;
				shot.Y += shot.Vy * dt;
				float dx = state.Px - shot.X;
				float dy = state.Py - shot.Y;
				if (dx * dx + dy * dy < 0.16f)
				{
					Hurt(state, machine, 14);
					state.Shots.RemoveAt(i);
					continue;
				}

				if (Solid(state, shot.X, shot.Y))
				{
					state.Shots.RemoveAt(i);
				}
			}
		}

		private static void UpdatePickups(DoomState state, OsMachine machine)
		{
			for (int i = 0; i < state.Pickups.Count; i++)
			{
				DoomPickup pickup = state.Pickups[i];
				if (pickup.Taken)
				{
					continue;
				}

				float dx = state.Px - pickup.X;
				float dy = state.Py - pickup.Y;
				if (dx * dx + dy * dy > 0.36f)
				{
					continue;
				}

				if (pickup.Medkit)
				{
					if (state.Health >= 100)
					{
						continue;
					}

					state.Health = Mathf.Min(100, state.Health + 25);
					Say(state, machine, "MEDKIT +25 HEALTH");
				}
				else
				{
					state.Ammo += 12;
					Say(state, machine, "AMMO +12 SHELLS");
				}

				pickup.Taken = true;
				UiSound.Blip();
			}
		}

		private static void Hurt(DoomState state, OsMachine machine, int amount)
		{
			state.Health -= amount;
			state.HurtUntil = machine.Time + 0.22f;
			if (state.Health <= 0)
			{
				state.Health = 0;
				state.Dead = true;
				Say(state, machine, "YOU DIED");
			}
		}

		private static void Say(DoomState state, OsMachine machine, string message)
		{
			state.Message = message;
			state.MessageUntil = machine.Time + 2.5f;
		}

		private static void Sky(Painter p, int vx, int vy)
		{
			int half = ViewH / 2;
			p.R(vx, vy, ViewW, half / 3, OsColors.Shadow);
			p.R(vx, vy + half / 3, ViewW, half / 3, OsColors.Steel);
			p.R(vx, vy + half * 2 / 3, ViewW, half - half * 2 / 3, OsColors.Black);

			p.R(vx, vy + half, ViewW, half / 4, OsColors.Black);
			p.R(vx, vy + half + half / 4, ViewW, half / 4, OsColors.Steel);
			p.R(vx, vy + half + half / 2, ViewW, half / 2, OsColors.Shadow);

			for (int y = vy + half + half / 4; y < vy + ViewH; y += 2)
			{
				int spacing = y < vy + half + half / 2 ? 8 : 4;
				for (int x = vx + (y & 1) * 2; x < vx + ViewW; x += spacing)
				{
					p.Px(x, y, OsColors.Steel);
				}
			}
		}

		private static void CastWalls(Painter p, DoomState state, int vx, int vy)
		{
			Sky(p, vx, vy);
			string[] map = Map(state);
			int horizon = vy + ViewH / 2 + (int)(Mathf.Sin(state.Bob) * 2f);

			for (int ray = 0; ray < Rays; ray++)
			{
				float cameraX = 2f * ray / (Rays - 1) - 1f;
				float rayX = state.DirX + state.PlaneX * cameraX;
				float rayY = state.DirY + state.PlaneY * cameraX;
				int mapX = (int)state.Px;
				int mapY = (int)state.Py;
				float deltaX = rayX == 0f ? 1e30f : Mathf.Abs(1f / rayX);
				float deltaY = rayY == 0f ? 1e30f : Mathf.Abs(1f / rayY);
				int stepX = rayX < 0f ? -1 : 1;
				int stepY = rayY < 0f ? -1 : 1;
				float sideX = rayX < 0f
					? (state.Px - mapX) * deltaX
					: (mapX + 1f - state.Px) * deltaX;
				float sideY = rayY < 0f
					? (state.Py - mapY) * deltaY
					: (mapY + 1f - state.Py) * deltaY;

				int side = 0;
				char hit = '#';
				for (int guard = 0; guard < 64; guard++)
				{
					if (sideX < sideY)
					{
						sideX += deltaX;
						mapX += stepX;
						side = 0;
					}
					else
					{
						sideY += deltaY;
						mapY += stepY;
						side = 1;
					}

					if (mapY < 0 || mapY >= map.Length || mapX < 0 || mapX >= map[mapY].Length)
					{
						break;
					}

					char cell = map[mapY][mapX];
					if (cell == '#' || cell == '=' || cell == '+')
					{
						hit = cell;
						break;
					}
				}

				float distance = side == 0 ? sideX - deltaX : sideY - deltaY;
				if (distance < 0.05f)
				{
					distance = 0.05f;
				}

				state.Depth[ray] = distance;

				float wall = side == 0
					? state.Py + distance * rayY
					: state.Px + distance * rayX;
				wall -= Mathf.Floor(wall);
				int tx = (int)(wall * 16f) & 15;
				if ((side == 0 && rayX > 0f) || (side == 1 && rayY < 0f))
				{
					tx = 15 - tx;
				}

				int height = (int)(ViewH / distance);
				if (height > ViewH * 4)
				{
					height = ViewH * 4;
				}

				int tier = distance < 3f ? 0 : (distance < 6.5f ? 1 : 2);
				if (side == 1)
				{
					tier = Mathf.Min(tier + 1, 2);
				}

				int top = horizon - height / 2;
				int x = vx + ray * 2;

				for (int band = 0; band < 16; band++)
				{
					int y0 = top + band * height / 16;
					int y1 = top + (band + 1) * height / 16;
					if (y1 <= y0)
					{
						y1 = y0 + 1;
					}

					if (y1 <= vy || y0 >= vy + ViewH)
					{
						continue;
					}

					p.R(x, y0, 2, y1 - y0, Texel(hit, tx, band, tier));
				}
			}
		}

		private static Color32 Tier(Color32 near, Color32 mid, Color32 far, int tier)
		{
			if (tier <= 0)
			{
				return near;
			}

			return tier == 1 ? mid : far;
		}

		private static Color32 Texel(char cell, int tx, int ty, int tier)
		{
			if (cell == '=')
			{
				if (ty % 8 == 0 || tx % 8 == 0)
				{
					return Tier(OsColors.Steel, OsColors.Steel, OsColors.Black, tier);
				}

				if (tx % 8 == 4 && ty % 8 == 4)
				{
					return Tier(OsColors.White, OsColors.Light, OsColors.Face, tier);
				}

				return Tier(OsColors.Light, OsColors.Face, OsColors.Steel, tier);
			}

			if (cell == '+')
			{
				if (ty == 7 || ty == 8)
				{
					return Tier(OsColors.Cyan, OsColors.Teal, OsColors.TealDk, tier);
				}

				if (tx % 4 == 0)
				{
					return Tier(OsColors.TealDk, OsColors.TealDk, OsColors.Black, tier);
				}

				return Tier(OsColors.Teal, OsColors.TealDk, OsColors.Steel, tier);
			}

			int course = ty / 4;
			int shift = (course % 2) * 4;
			if (ty % 4 == 3 || (tx + shift) % 8 == 0)
			{
				return Tier(OsColors.Red, OsColors.Steel, OsColors.Black, tier);
			}

			return Tier(OsColors.Orange, OsColors.Red, OsColors.Steel, tier);
		}

		private static void CastThings(Painter p, DoomState state, OsMachine machine, int vx, int vy)
		{
			float determinant = state.PlaneX * state.DirY - state.DirX * state.PlaneY;
			if (Mathf.Abs(determinant) < 0.0001f)
			{
				return;
			}

			float inverse = 1f / determinant;
			for (int i = 0; i < state.Pickups.Count; i++)
			{
				DoomPickup pickup = state.Pickups[i];
				if (pickup.Taken)
				{
					continue;
				}

				float lift = 0.30f + Mathf.Sin(machine.Time * 2f + i) * 0.02f;
				Billboard(p, state, inverse, vx, vy,
					OsSprites.Get(pickup.Medkit ? "dmed" : "dmam"),
					pickup.X, pickup.Y, 0.4f, lift, false);
			}

			ordered.Clear();
			for (int i = 0; i < state.Demons.Count; i++)
			{
				DoomDemon demon = state.Demons[i];
				if (!demon.Alive)
				{
					continue;
				}

				float distance = Distance(state, demon.X, demon.Y);
				int at = ordered.Count;
				while (at > 0 && Distance(state, ordered[at - 1].X, ordered[at - 1].Y) < distance)
				{
					at--;
				}

				ordered.Insert(at, demon);
			}

			for (int i = 0; i < ordered.Count; i++)
			{
				DoomDemon demon = ordered[i];
				bool second = ((int)(machine.Time * 4f) & 1) == 1;
				string sprite = demon.Kind == 1
					? (second ? "dmb1" : "dmb0")
					: (second ? "dmi1" : "dmi0");
				Billboard(p, state, inverse, vx, vy, OsSprites.Get(sprite), demon.X, demon.Y,
					demon.Kind == 1 ? 1.15f : 0.9f, demon.Kind == 1 ? 0f : 0.05f,
					machine.Time < demon.HurtUntil);
			}

			OsSprite fire = OsSprites.Get("dfir");
			for (int i = 0; i < state.Shots.Count; i++)
			{
				DoomShot shot = state.Shots[i];
				Billboard(p, state, inverse, vx, vy, fire, shot.X, shot.Y, 0.35f, 0.05f, false);
			}
		}

		private static float Distance(DoomState state, float x, float y)
		{
			float dx = x - state.Px;
			float dy = y - state.Py;
			return dx * dx + dy * dy;
		}

		private static void Billboard(Painter p, DoomState state, float inverse, int vx, int vy,
			OsSprite sprite, float wx, float wy, float scale, float lift, bool flash)
		{
			if (sprite == null)
			{
				return;
			}

			float relX = wx - state.Px;
			float relY = wy - state.Py;
			float cameraX = inverse * (state.DirY * relX - state.DirX * relY);
			float depth = inverse * (-state.PlaneY * relX + state.PlaneX * relY);
			if (depth < 0.25f)
			{
				return;
			}

			int size = (int)(ViewH * scale / depth);
			if (size < 3)
			{
				size = 3;
			}

			if (size > ViewH * 3)
			{
				size = ViewH * 3;
			}

			int columns = Mathf.Max(1, size / 2);
			int top = vy + ViewH / 2 - size / 2 + (int)(lift * size);
			int centre = (int)(Rays * 0.5f * (1f + cameraX / depth));
			int first = Mathf.Max(0, vy - top);
			int last = Mathf.Min(size, vy + ViewH - top);

			for (int sx = 0; sx < columns; sx++)
			{
				int ray = centre - columns / 2 + sx;
				if (ray < 0 || ray >= Rays || state.Depth[ray] <= depth)
				{
					continue;
				}

				int textureX = sx * sprite.Width / columns;
				for (int sy = first; sy < last; sy++)
				{
					int textureY = sy * sprite.Height / size;
					int index = textureY * sprite.Width + textureX;
					if (!sprite.Solid[index])
					{
						continue;
					}

					p.R(vx + ray * 2, top + sy, 2, 1,
						flash ? OsColors.White : sprite.Pixels[index]);
				}
			}
		}

		private static void Weapon(Painter p, DoomState state, OsMachine machine, int vx, int vy)
		{
			int cx = vx + ViewW / 2;
			float since = machine.Time - (state.MuzzleUntil - 0.12f);
			int recoil = since >= 0f && since < 0.22f ? (int)((0.22f - since) * 40f) : 0;
			int sway = (int)(Mathf.Sin(state.Bob) * 3f);
			int gx = cx - 24 + sway;
			int gy = vy + ViewH - 46 + recoil;

			p.R(gx + 10, gy + 20, 28, 26, OsColors.Orange);
			p.R(gx + 10, gy + 20, 28, 2, OsColors.Yellow);
			p.R(gx + 34, gy + 24, 4, 22, OsColors.Red);

			p.R(gx + 6, gy + 12, 36, 10, OsColors.Steel);
			p.R(gx + 6, gy + 12, 36, 2, OsColors.Shadow);

			p.R(gx + 12, gy - 4, 8, 18, OsColors.Face);
			p.R(gx + 24, gy - 4, 8, 18, OsColors.Face);
			p.R(gx + 12, gy - 4, 8, 2, OsColors.Black);
			p.R(gx + 24, gy - 4, 8, 2, OsColors.Black);
			p.R(gx + 20, gy + 2, 4, 12, OsColors.Steel);

			if (machine.Time < state.MuzzleUntil)
			{
				p.R(gx + 8, gy - 14, 16, 10, OsColors.Yellow);
				p.R(gx + 22, gy - 14, 16, 10, OsColors.Yellow);
				p.R(gx + 14, gy - 22, 18, 10, OsColors.Orange);
				p.R(gx + 20, gy - 28, 6, 8, OsColors.White);
			}
		}

		private static void Overlay(Painter p, DoomState state, OsMachine machine, int vx, int vy)
		{
			int cx = vx + ViewW / 2;
			int cy = vy + ViewH / 2;
			p.R(cx - 6, cy, 4, 1, OsColors.White);
			p.R(cx + 3, cy, 4, 1, OsColors.White);
			p.R(cx, cy - 6, 1, 4, OsColors.White);
			p.R(cx, cy + 3, 1, 4, OsColors.White);

			if (machine.Time < state.HurtUntil)
			{
				p.R(vx, vy, ViewW, 3, OsColors.Red);
				p.R(vx, vy + ViewH - 3, ViewW, 3, OsColors.Red);
				p.R(vx, vy, 3, ViewH, OsColors.Red);
				p.R(vx + ViewW - 3, vy, 3, ViewH, OsColors.Red);
			}

			if (machine.Time < state.MessageUntil)
			{
				p.TC(vx, vy + 4, ViewW, state.Message, OsColors.Yellow);
			}

			if (state.Dead)
			{
				p.R(vx, cy - 20, ViewW, 40, OsColors.Black);
				p.TC(vx, cy - 14, ViewW, "GAME OVER", OsColors.Red);
				p.TC(vx, cy, ViewW, "LEVEL " + (state.Level + 1) + "  SCORE " + state.Score,
					OsColors.Steel);
				p.TC(vx, cy + 12, ViewW, "ENTER = RESTART", OsColors.White);
				return;
			}

			if (state.Won)
			{
				p.R(vx, cy - 20, ViewW, 40, OsColors.Black);
				p.TC(vx, cy - 14, ViewW, "ALL LEVELS CLEARED", OsColors.Green);
				p.TC(vx, cy, ViewW, "SCORE " + state.Score + "  KILLS " + state.Kills,
					OsColors.Cyan);
				p.TC(vx, cy + 12, ViewW, "ENTER = PLAY AGAIN", OsColors.White);
				return;
			}

			if (Remaining(state) == 0)
			{
				p.R(vx, cy - 16, ViewW, 32, OsColors.Black);
				p.TC(vx, cy - 10, ViewW, "LEVEL " + (state.Level + 1) + " CLEAR", OsColors.Green);
				p.TC(vx, cy + 4, ViewW,
					state.Level + 1 < Levels.Length ? "ENTER = NEXT LEVEL" : "ENTER = FINISH",
					OsColors.White);
			}
		}

		private static void Hud(Painter p, DoomState state, OsMachine machine, OsRect c)
		{
			int hy = c.Y + ViewH + 12;
			p.Sunken(c.X + 4, hy, ViewW + 4, HudHeight, OsColors.Face);
			int lx = c.X + 10;
			p.T(lx, hy + 6, "HEALTH", OsColors.Black);
			Widgets.Bar(p, lx + 44, hy + 4, 84, 12, state.Health / 100f,
				state.Health > 40 ? OsColors.Green : OsColors.Red);
			p.T(lx + 132, hy + 6, state.Health + "%", OsColors.Black);

			p.T(lx, hy + 21, "AMMO " + state.Ammo, OsColors.Black);
			p.T(lx + 62, hy + 21, "LEFT " + Remaining(state), OsColors.Red);
			p.T(lx + 132, hy + 21, "LVL " + (state.Level + 1) + "/" + Levels.Length,
				OsColors.Navy);
			p.T(lx, hy + 32, "KILLS " + state.Kills, OsColors.Black);
			p.T(lx + 62, hy + 32, "SCORE " + state.Score, OsColors.Black);
			p.T(lx, hy + 45, "WASD QE MOVE  SPACE/CLICK FIRE  SHIFT RUN", OsColors.Steel);

			int mx = c.X + ViewW - 48;
			if (Widgets.Btn(p, "dmrst", mx - 76, hy + 28, 68, 16, "RESTART", false))
			{
				Restart(state);
			}

			Minimap(p, state, mx, hy + 4);
		}

		private static void Minimap(Painter p, DoomState state, int mx, int my)
		{
			string[] map = Map(state);
			p.Sunken(mx, my, 52, 52, OsColors.Black);
			for (int y = 0; y < map.Length; y++)
			{
				for (int x = 0; x < map[y].Length; x++)
				{
					char cell = map[y][x];
					if (cell != '#' && cell != '=' && cell != '+')
					{
						continue;
					}

					Color32 colour = cell == '+'
						? OsColors.Teal
						: (cell == '=' ? OsColors.Face : OsColors.Steel);
					p.R(mx + 2 + x * 3, my + 2 + y * 3, 3, 3, colour);
				}
			}

			for (int i = 0; i < state.Pickups.Count; i++)
			{
				DoomPickup pickup = state.Pickups[i];
				if (pickup.Taken)
				{
					continue;
				}

				p.R(mx + 1 + (int)(pickup.X * 3f), my + 1 + (int)(pickup.Y * 3f), 2, 2,
					pickup.Medkit ? OsColors.White : OsColors.Yellow);
			}

			for (int i = 0; i < state.Demons.Count; i++)
			{
				DoomDemon demon = state.Demons[i];
				if (!demon.Alive)
				{
					continue;
				}

				p.R(mx + 1 + (int)(demon.X * 3f), my + 1 + (int)(demon.Y * 3f), 3, 3,
					demon.Kind == 1 ? OsColors.Orange : OsColors.Red);
			}

			for (int i = 1; i <= 5; i++)
			{
				float t = i * 0.35f;
				p.Px(mx + 2 + (int)((state.Px + state.DirX * t) * 3f),
					my + 2 + (int)((state.Py + state.DirY * t) * 3f), OsColors.Cyan);
			}

			p.R(mx + 1 + (int)(state.Px * 3f), my + 1 + (int)(state.Py * 3f), 3, 3,
				OsColors.Green);
		}

		private static int Remaining(DoomState state)
		{
			int count = 0;
			for (int i = 0; i < state.Demons.Count; i++)
			{
				if (state.Demons[i].Alive)
				{
					count++;
				}
			}

			return count;
		}

		private static void Key(OsMachine machine, OsWindow w, KeyCode key)
		{
			DoomState state = w.State as DoomState;
			if (state == null)
			{
				return;
			}

			if (key == KeyCode.R)
			{
				Restart(state);
				return;
			}

			if (key == KeyCode.Return || key == KeyCode.KeypadEnter)
			{
				Advance(state, machine);
				return;
			}

			if (key == KeyCode.Space && !state.Dead && !state.Won)
			{
				Fire(state, machine);
			}
		}

		private static void Advance(DoomState state, OsMachine machine)
		{
			if (state.Dead || state.Won)
			{
				Restart(state);
				return;
			}

			if (Remaining(state) > 0)
			{
				return;
			}

			if (state.Level + 1 >= Levels.Length)
			{
				state.Won = true;
				return;
			}

			int health = Mathf.Min(100, state.Health + 20);
			int ammo = state.Ammo + 16;
			int kills = state.Kills;
			int score = state.Score + 250;
			Build(state, state.Level + 1);
			state.Health = health;
			state.Ammo = ammo;
			state.Kills = kills;
			state.Score = score;
			Say(state, machine, "LEVEL " + (state.Level + 1));
		}

		private static void Fire(DoomState state, OsMachine machine)
		{
			if (state.Dead || state.Won || machine.Time < state.FireReady)
			{
				return;
			}

			if (state.Ammo <= 0)
			{
				state.FireReady = machine.Time + 0.5f;
				Say(state, machine, "OUT OF SHELLS");
				return;
			}

			state.Ammo--;
			state.FireReady = machine.Time + FireDelay;
			state.MuzzleUntil = machine.Time + 0.12f;
			UiSound.Blip();

			for (int pellet = -1; pellet <= 1; pellet++)
			{
				Pellet(state, machine, pellet * 0.09f);
			}
		}

		private static void Pellet(DoomState state, OsMachine machine, float spread)
		{
			float cos = Mathf.Cos(spread);
			float sin = Mathf.Sin(spread);
			float aimX = state.DirX * cos - state.DirY * sin;
			float aimY = state.DirX * sin + state.DirY * cos;

			DoomDemon best = null;
			float bestDistance = 0f;
			for (int i = 0; i < state.Demons.Count; i++)
			{
				DoomDemon demon = state.Demons[i];
				if (!demon.Alive)
				{
					continue;
				}

				float relX = demon.X - state.Px;
				float relY = demon.Y - state.Py;
				float along = relX * aimX + relY * aimY;
				if (along <= 0.2f || along > 12f)
				{
					continue;
				}

				float sideways = Mathf.Abs(relX * aimY - relY * aimX);
				if (sideways > 0.32f + along * 0.05f)
				{
					continue;
				}

				if (!Clear(state, state.Px, state.Py, demon.X, demon.Y))
				{
					continue;
				}

				if (best == null || along < bestDistance)
				{
					best = demon;
					bestDistance = along;
				}
			}

			if (best == null)
			{
				return;
			}

			int damage = bestDistance < 2.5f ? 3 : (bestDistance < 6f ? 2 : 1);
			best.Health -= damage;
			best.HurtUntil = machine.Time + 0.08f;
			if (best.Health > 0)
			{
				return;
			}

			best.Alive = false;
			state.Kills++;
			state.Score += best.Kind == 1 ? 150 : 75;
			state.Ammo += best.Kind == 1 ? 6 : 3;
			Say(state, machine, best.Kind == 1 ? "BRUTE DOWN" : "IMP DOWN");
		}
	}
}
