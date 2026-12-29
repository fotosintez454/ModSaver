using UnityEngine;

namespace Windoll98
{
	public sealed class OsRuntime : MonoBehaviour
	{
		public static OsRuntime Instance;

		private static readonly KeyCode[] ForwardedKeys =
		{
			KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow,
			KeyCode.Return, KeyCode.KeypadEnter, KeyCode.Backspace, KeyCode.Space,
			KeyCode.Tab, KeyCode.Minus, KeyCode.Period, KeyCode.Comma, KeyCode.Slash,
			KeyCode.Alpha0, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4,
			KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9,
			KeyCode.A, KeyCode.B, KeyCode.C, KeyCode.D, KeyCode.E, KeyCode.F, KeyCode.G,
			KeyCode.H, KeyCode.I, KeyCode.J, KeyCode.K, KeyCode.L, KeyCode.M, KeyCode.N,
			KeyCode.O, KeyCode.P, KeyCode.Q, KeyCode.R, KeyCode.S, KeyCode.T, KeyCode.U,
			KeyCode.V, KeyCode.W, KeyCode.X, KeyCode.Y, KeyCode.Z
		};

		private Painter painter;
		private OsScreen screen;
		private MonitorBehaviour activeMonitor;
		private MonitorBehaviour musicOwner;
		private readonly OsMachine offlineMachine = new OsMachine();
		private BackgroundBlur blur;
		private const float HoverInterval = 0.05f;

		private float attachTimer;
		private float hoverTimer;
		private MonitorBehaviour hoverMonitor;
		private int lastMonitorCount = -1;
		private bool exitPressed;
		private int lastScreenWidth;
		private int lastScreenHeight;
		private float lastClickTime = -1f;
		private int lastClickX;
		private int lastClickY;

		public static void Ensure()
		{
			if (Instance != null)
			{
				return;
			}

			GameObject holder = new GameObject("Windoll98.Runtime");
			DontDestroyOnLoad(holder);
			Instance = holder.AddComponent<OsRuntime>();
		}

		public static void RefreshScale()
		{
			if (Instance != null && Instance.screen != null)
			{
				Instance.screen.Layout();
			}
		}

		private void Awake()
		{
			Instance = this;

			OsFont.Initialise();
			OsSprites.Initialise();
			OsPatterns.Initialise();
			OsLang.Initialise();
			Apps.Initialise();
			AppSuite.InstallAll();
			UiSound.Attach(gameObject);

			painter = new Painter(M.W, M.H);
			screen = new OsScreen();
			screen.Build();
			HoverPrompt.Build();

			offlineMachine.Phase = OsPhase.Desktop;
			lastScreenWidth = Screen.width;
			lastScreenHeight = Screen.height;
		}

		private void OnDestroy()
		{
			if (screen != null)
			{
				screen.Destroy();
			}

			HoverPrompt.Destroy();
			MusicEngine.Stop();
			InputLock.Disable();
			if (Instance == this)
			{
				Instance = null;
			}
		}

		private void Update()
		{
			float dt = Time.unscaledDeltaTime;
			bool open = activeMonitor != null;
			SignalLink.Tick(dt, open);

			if (!open)
			{
				AttachScan(dt);
			}

			if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
			{
				lastScreenWidth = Screen.width;
				lastScreenHeight = Screen.height;
				screen.Layout();
				HoverPrompt.Hide();
			}

			if (open)
			{
				UpdateOpen(dt);
			}
			else
			{
				UpdateClosed(dt);
			}
		}

		private void UpdateClosed(float deltaTime)
		{
			WindollSettings settings = WindollSettings.Current;
			OsLang.Russian = settings.Russian;
			SilenceLostMusic();

			MonitorBehaviour monitor = HoverMonitor(deltaTime);
			if (monitor == null)
			{
				HoverPrompt.Hide();
				return;
			}

			bool usable = monitor.IsUsable;
			string text = usable
				? (OsLang.Russian ? "F - ВКЛЮЧИТЬ КОМПЬЮТЕР" : "F - TURN ON COMPUTER")
				: monitor.BreakReason;
			HoverPrompt.Show(text, Input.mousePosition, Mathf.Clamp(Mathf.RoundToInt(screen.Scale), 1, 3));

			if (usable && Input.GetKeyDown(settings.ResolveOpenKey()))
			{
				Open(monitor);
			}
		}

		private void UpdateOpen(float dt)
		{
			if (activeMonitor == null || !activeMonitor.IsUsable)
			{
				CloseInternal();
				return;
			}

			WindollSettings settings = WindollSettings.Current;

			ComputerBehaviour computer = SignalLink.ComputerFor(activeMonitor);
			OsMachine machine = null;
			string reason = string.Empty;
			if (computer == null)
			{
				reason = OsLang.Russian ? "НЕТ КАБЕЛЯ К КОМПЬЮТЕРУ" : "NO CABLE TO A COMPUTER";
			}
			else if (computer.IsBroken)
			{
				reason = computer.BreakReason;
			}
			else
			{
				machine = computer.Machine;
			}

			if (Input.GetKeyDown(settings.ResolveCloseKey()))
			{
				if (machine != null && machine.Menu != null)
				{
					machine.Menu = null;
				}
				else
				{
					CloseInternal();
					return;
				}
			}

			int mouseX;
			int mouseY;
			bool inside = screen.ScreenToOs(Input.mousePosition, out mouseX, out mouseY);
			Ui.MouseX = mouseX;
			Ui.MouseY = mouseY;

			bool hoverExit = inside && ExitCross.HitTest(mouseX, mouseY);
			bool pressedNow = Input.GetMouseButtonDown(0);
			bool releasedNow = Input.GetMouseButtonUp(0);

			if (pressedNow)
			{
				exitPressed = hoverExit;
			}

			if (releasedNow)
			{
				bool leave = exitPressed && hoverExit;
				exitPressed = false;
				if (leave)
				{
					CloseInternal();
					return;
				}
			}

			if (!Input.GetMouseButton(0))
			{
				exitPressed = false;
			}

			Ui.Down = Input.GetMouseButton(0) && !exitPressed;
			Ui.Pressed = pressedNow && inside && !hoverExit;
			Ui.Released = releasedNow && !hoverExit;

			if (machine != null)
			{
				machine.EverOpened = true;

				if (Ui.Pressed && !Shell.HandleMouseDown(machine))
				{
					Ui.Pressed = false;
				}

				if (pressedNow && inside && !hoverExit)
				{
					bool quick = Time.unscaledTime - lastClickTime < 0.35f;
					bool near = Mathf.Abs(mouseX - lastClickX) <= 3 && Mathf.Abs(mouseY - lastClickY) <= 3;
					if (quick && near)
					{
						Shell.HandleDoubleClick(machine);
						lastClickTime = -1f;
					}
					else
					{
						lastClickTime = Time.unscaledTime;
						lastClickX = mouseX;
						lastClickY = mouseY;
					}
				}

				if (inside && !hoverExit && Input.GetMouseButtonDown(1))
				{
					Shell.HandleRightClick(machine);
				}

				ForwardKeys(machine);

				machine.Update(dt);
				Shell.UpdateDrag(machine);
				Shell.ComputeOwner(machine);
			}
			else
			{
				offlineMachine.Update(dt);
				Ui.Input = "none";
			}

			if (hoverExit)
			{
				Ui.Input = "exit";
			}

			EnableBlur();
			screen.SetDim(settings.BlurDarken);
			Render(machine, reason, mouseX, mouseY, inside, hoverExit);
			Ui.EndFrame();
		}

		private void ForwardKeys(OsMachine machine)
		{
			for (int i = 0; i < ForwardedKeys.Length; i++)
			{
				if (Input.GetKeyDown(ForwardedKeys[i]))
				{
					Shell.HandleKey(machine, ForwardedKeys[i]);
				}
			}
		}

		private void Render(OsMachine machine, string reason, int mouseX, int mouseY,
			bool inside, bool hoverExit)
		{
			painter.ClipReset();
			if (machine == null)
			{
				BootSequence.DrawNoSignal(painter, offlineMachine, reason);
			}
			else
			{
				Shell.Draw(painter, machine);
			}

			painter.ClipReset();
			ExitCross.Draw(painter, hoverExit, hoverExit && exitPressed);
			if (hoverExit)
			{
				ExitCross.DrawTooltip(painter, mouseX, mouseY);
			}

			if (inside)
			{
				bool loading = machine != null && machine.Phase == OsPhase.Splash;
				OsSprite cursor = OsSprites.Get(loading ? "hour" : "cur");
				painter.Sprite(cursor, mouseX, mouseY);
			}

			screen.Apply(painter);
		}

		private void Open(MonitorBehaviour monitor)
		{
			activeMonitor = monitor;
			musicOwner = monitor;
			hoverMonitor = null;
			hoverTimer = 0f;
			SignalLink.Refresh();
			HoverPrompt.Hide();
			OsLang.Russian = WindollSettings.Current.Russian;
			Ui.Reset();
			Ui.MouseX = M.W / 2;
			Ui.MouseY = M.H / 2;
			lastClickTime = -1f;
			screen.Layout();
			screen.Show();
			InputLock.Enable();
			EnableBlur();
		}

		private void SilenceLostMusic()
		{
			if (!MusicEngine.Playing)
			{
				return;
			}

			if (musicOwner == null || !musicOwner.IsUsable)
			{
				MusicEngine.Stop();
				musicOwner = null;
				return;
			}

			ComputerBehaviour computer = SignalLink.ComputerFor(musicOwner);
			if (computer == null || computer.IsBroken)
			{
				MusicEngine.Stop();
				musicOwner = null;
			}
		}

		public void Close()
		{
			CloseInternal();
		}

		private void CloseInternal()
		{
			activeMonitor = null;
			exitPressed = false;
			Ui.Reset();
			screen.Hide();
			InputLock.Disable();
			if (blur != null)
			{
				blur.enabled = false;
			}
		}

		public void NotifyMonitorGone(MonitorBehaviour monitor)
		{
			if (activeMonitor == monitor)
			{
				CloseInternal();
			}
		}

		public void NotifyComputerGone(ComputerBehaviour computer)
		{
		}

		private void EnableBlur()
		{
			WindollSettings settings = WindollSettings.Current;
			Camera camera = Camera.main;
			if (!settings.BlurEnabled || camera == null)
			{
				screen.SetBlurTexture(null);
				return;
			}

			if (blur == null || blur.gameObject != camera.gameObject)
			{
				blur = camera.GetComponent<BackgroundBlur>();
				if (blur == null)
				{
					blur = camera.gameObject.AddComponent<BackgroundBlur>();
				}
			}

			blur.enabled = true;
			screen.SetBlurTexture(blur.Result);
		}

		private MonitorBehaviour HoverMonitor(float deltaTime)
		{
			hoverTimer -= deltaTime;
			if (hoverTimer > 0f)
			{
				return hoverMonitor;
			}

			hoverTimer = HoverInterval;
			hoverMonitor = SignalLink.MonitorCount == 0 ? null : MonitorUnderCursor();
			return hoverMonitor;
		}

		private MonitorBehaviour MonitorUnderCursor()
		{
			Camera camera = ItemProbe.ResolveCamera();
			if (camera == null)
			{
				return null;
			}

			Vector3 world = camera.ScreenToWorldPoint(Input.mousePosition);
			Collider2D[] hits = Physics2D.OverlapPointAll(new Vector2(world.x, world.y));
			for (int i = 0; i < hits.Length; i++)
			{
				if (hits[i] == null)
				{
					continue;
				}

				MonitorBehaviour monitor = hits[i].GetComponentInParent<MonitorBehaviour>();
				if (monitor != null)
				{
					return monitor;
				}
			}

			return null;
		}

		private void AttachScan(float deltaTime)
		{
			attachTimer += deltaTime;
			if (attachTimer < 5f)
			{
				return;
			}

			attachTimer = 0f;
			PhysicalBehaviour[] items = Object.FindObjectsOfType<PhysicalBehaviour>();
			for (int i = 0; i < items.Length; i++)
			{
				PhysicalBehaviour item = items[i];
				if (item == null)
				{
					continue;
				}

				string name = item.gameObject.name;
				if (ItemProbe.IsMonitorItem(name))
				{
					Entry.AttachMonitor(item.gameObject);
				}
				else if (ItemProbe.IsComputerItem(name))
				{
					Entry.AttachComputer(item.gameObject);
				}
			}

			int monitors = SignalLink.MonitorCount;
			if (monitors != lastMonitorCount)
			{
				lastMonitorCount = monitors;
				Debug.Log("[Windoll98] " + monitors + " monitor(s), "
					+ SignalLink.ComputerCount + " computer(s) recognised");
			}
		}
	}
}
