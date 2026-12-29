using UnityEngine;
using UnityEngine.UI;

namespace Windoll98
{
	public sealed class OsScreen
	{
		public const float FitMargin = 0.94f;
		public const int MinPercent = 40;
		public const int MaxPercent = 100;

		public float Scale = 1f;
		public bool Visible;

		private GameObject root;
		private RawImage blurImage;
		private Image dimImage;
		private RawImage osImage;
		private RectTransform osRect;
		private Texture2D texture;
		private RawImage bezelImage;
		private RectTransform bezelRect;
		private Texture2D bezelTexture;

		public void Build()
		{
			if (root != null)
			{
				return;
			}

			root = new GameObject("Windoll98.Screen");
			Object.DontDestroyOnLoad(root);

			Canvas canvas = root.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 30000;
			root.AddComponent<GraphicRaycaster>();

			blurImage = CreateStretched<RawImage>("Blur");
			blurImage.color = Color.white;
			blurImage.uvRect = new Rect(0f, 0f, 1f, 1f);
			blurImage.enabled = false;

			dimImage = CreateStretched<Image>("Dim");
			dimImage.color = new Color(0f, 0f, 0f, 0.35f);

			GameObject bezelObject = new GameObject("Bezel");
			bezelObject.transform.SetParent(root.transform, false);
			bezelImage = bezelObject.AddComponent<RawImage>();
			bezelImage.raycastTarget = false;
			bezelTexture = OsBezel.Build();
			bezelImage.texture = bezelTexture;
			bezelRect = bezelObject.GetComponent<RectTransform>();
			bezelRect.anchorMin = new Vector2(0.5f, 0.5f);
			bezelRect.anchorMax = new Vector2(0.5f, 0.5f);
			bezelRect.pivot = new Vector2(0.5f, 0.5f);

			GameObject screenObject = new GameObject("Os");
			screenObject.transform.SetParent(root.transform, false);
			osImage = screenObject.AddComponent<RawImage>();
			osImage.raycastTarget = false;
			osRect = screenObject.GetComponent<RectTransform>();
			osRect.anchorMin = new Vector2(0.5f, 0.5f);
			osRect.anchorMax = new Vector2(0.5f, 0.5f);
			osRect.pivot = new Vector2(0.5f, 0.5f);

			texture = new Texture2D(M.W, M.H, TextureFormat.RGBA32, false);
			texture.filterMode = FilterMode.Point;
			texture.wrapMode = TextureWrapMode.Clamp;
			osImage.texture = texture;
			osImage.uvRect = new Rect(0f, 1f, 1f, -1f);

			root.SetActive(false);
			Layout();
		}

		private T CreateStretched<T>(string name) where T : Graphic
		{
			GameObject holder = new GameObject(name);
			holder.transform.SetParent(root.transform, false);
			T graphic = holder.AddComponent<T>();
			graphic.raycastTarget = false;
			RectTransform rect = holder.GetComponent<RectTransform>();
			rect.anchorMin = Vector2.zero;
			rect.anchorMax = Vector2.one;
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
			return graphic;
		}

		public void Layout()
		{
			if (osRect == null)
			{
				return;
			}

			int percent = WindollSettings.Current == null ? 0 : WindollSettings.Current.ScalePercent;
			float width = Mathf.Round(M.W * ScaleFor(percent));
			Scale = width / M.W;
			osRect.sizeDelta = new Vector2(width, Mathf.Round(M.H * Scale));
			osRect.anchoredPosition = Vector2.zero;

			if (bezelRect != null)
			{
				bezelRect.sizeDelta = new Vector2(Mathf.Round(OsBezel.Width * Scale),
					Mathf.Round(OsBezel.Height * Scale));
				bezelRect.anchoredPosition = new Vector2(0f, OsBezel.CentreOffset * Scale);
			}
		}

		public static float FitScale()
		{
			float byWidth = Screen.width * FitMargin / OsBezel.Width;
			float byHeight = Screen.height * FitMargin / OsBezel.Height;
			return Mathf.Max(0.5f, Mathf.Min(byWidth, byHeight));
		}

		public static float ScaleFor(int percent)
		{
			float fit = FitScale();
			if (percent <= 0)
			{
				return fit;
			}

			return fit * Mathf.Clamp(percent, MinPercent, MaxPercent) / 100f;
		}

		public void SetDim(float alpha)
		{
			if (dimImage != null)
			{
				dimImage.color = new Color(0f, 0f, 0f, Mathf.Clamp01(alpha));
			}
		}

		public void SetBlurTexture(Texture blurred)
		{
			if (blurImage == null)
			{
				return;
			}

			blurImage.texture = blurred;
			blurImage.enabled = blurred != null;
		}

		public void Show()
		{
			if (root == null)
			{
				return;
			}

			Visible = true;
			root.SetActive(true);
		}

		public void Hide()
		{
			if (root == null)
			{
				return;
			}

			Visible = false;
			root.SetActive(false);
		}

		public void Destroy()
		{
			if (root != null)
			{
				Object.Destroy(root);
				root = null;
			}

			if (texture != null)
			{
				Object.Destroy(texture);
				texture = null;
			}

			if (bezelTexture != null)
			{
				Object.Destroy(bezelTexture);
				bezelTexture = null;
			}

			Visible = false;
		}

		public void Apply(Painter painter)
		{
			if (texture == null || painter == null)
			{
				return;
			}

			texture.SetPixels32(painter.Pixels);
			texture.Apply(false);
		}

		public bool ScreenToOs(Vector3 screenPosition, out int x, out int y)
		{
			float left = Screen.width * 0.5f - M.W * Scale * 0.5f;
			float top = Screen.height * 0.5f + M.H * Scale * 0.5f;
			int px = Mathf.FloorToInt((screenPosition.x - left) / Scale);
			int py = Mathf.FloorToInt((top - screenPosition.y) / Scale);
			bool inside = px >= 0 && py >= 0 && px < M.W && py < M.H;
			x = Mathf.Clamp(px, 0, M.W - 1);
			y = Mathf.Clamp(py, 0, M.H - 1);
			return inside;
		}
	}
}
