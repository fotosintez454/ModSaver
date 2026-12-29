using UnityEngine;
using UnityEngine.UI;

namespace Windoll98
{
	public static class HoverPrompt
	{
		private static GameObject root;
		private static RawImage image;
		private static RectTransform rect;
		private static Texture2D texture;
		private static string current;

		public static void Build()
		{
			if (root != null)
			{
				return;
			}

			root = new GameObject("Windoll98.Prompt");
			Object.DontDestroyOnLoad(root);
			Canvas canvas = root.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 29990;

			GameObject holder = new GameObject("Label");
			holder.transform.SetParent(root.transform, false);
			image = holder.AddComponent<RawImage>();
			image.raycastTarget = false;
			rect = holder.GetComponent<RectTransform>();
			rect.anchorMin = Vector2.zero;
			rect.anchorMax = Vector2.zero;
			rect.pivot = new Vector2(0f, 1f);
			image.uvRect = new Rect(0f, 1f, 1f, -1f);

			root.SetActive(false);
		}

		public static void Show(string text, Vector3 screenPosition, int scale)
		{
			Build();
			if (text != current)
			{
				Rebuild(text);
			}

			if (texture == null)
			{
				return;
			}

			int s = Mathf.Max(1, scale);
			rect.sizeDelta = new Vector2(texture.width * s, texture.height * s);
			rect.anchoredPosition = new Vector2(screenPosition.x + 18f, screenPosition.y - 6f);
			root.SetActive(true);
		}

		public static void Hide()
		{
			if (root != null)
			{
				root.SetActive(false);
			}
		}

		public static void Destroy()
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

			current = null;
		}

		private static void Rebuild(string text)
		{
			current = text;
			int width = Painter.TextWidth(text) + 10;
			int height = 16;
			Painter painter = new Painter(width, height);
			painter.R(0, 0, width, height, OsColors.Black);
			painter.Raised(0, 0, width - 1, height - 1, OsColors.Light);
			painter.T(5, 4, text, OsColors.Black);

			if (texture != null)
			{
				Object.Destroy(texture);
			}

			texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
			texture.filterMode = FilterMode.Point;
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.SetPixels32(painter.Pixels);
			texture.Apply(false);
			image.texture = texture;
		}
	}
}
