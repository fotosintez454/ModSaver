using UnityEngine;

namespace Windoll98
{
	public sealed class BackgroundBlur : MonoBehaviour
	{
		public RenderTexture Result;

		private RenderTexture half;
		private RenderTexture quarter;
		private RenderTexture eighth;
		private RenderTexture sixteenth;
		private int width;
		private int height;

		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			Graphics.Blit(source, destination);
			Ensure(source.width, source.height);
			if (Result == null)
			{
				return;
			}

			Graphics.Blit(source, half);
			Graphics.Blit(half, quarter);
			Graphics.Blit(quarter, eighth);
			Graphics.Blit(eighth, sixteenth);
			Graphics.Blit(sixteenth, eighth);
			Graphics.Blit(eighth, sixteenth);
			Graphics.Blit(sixteenth, eighth);
			Graphics.Blit(eighth, quarter);
			Graphics.Blit(quarter, Result);
		}

		private void Ensure(int sourceWidth, int sourceHeight)
		{
			if (Result != null && width == sourceWidth && height == sourceHeight)
			{
				return;
			}

			Release();
			width = sourceWidth;
			height = sourceHeight;
			half = Create(Mathf.Max(1, sourceWidth / 2), Mathf.Max(1, sourceHeight / 2));
			quarter = Create(Mathf.Max(1, sourceWidth / 4), Mathf.Max(1, sourceHeight / 4));
			eighth = Create(Mathf.Max(1, sourceWidth / 8), Mathf.Max(1, sourceHeight / 8));
			sixteenth = Create(Mathf.Max(1, sourceWidth / 16), Mathf.Max(1, sourceHeight / 16));
			Result = Create(Mathf.Max(1, sourceWidth / 2), Mathf.Max(1, sourceHeight / 2));
		}

		private RenderTexture Create(int w, int h)
		{
			RenderTexture texture = new RenderTexture(w, h, 0);
			texture.filterMode = FilterMode.Bilinear;
			texture.wrapMode = TextureWrapMode.Clamp;
			texture.Create();
			return texture;
		}

		private void Release()
		{
			if (half != null)
			{
				half.Release();
				Destroy(half);
				half = null;
			}

			if (quarter != null)
			{
				quarter.Release();
				Destroy(quarter);
				quarter = null;
			}

			if (eighth != null)
			{
				eighth.Release();
				Destroy(eighth);
				eighth = null;
			}

			if (sixteenth != null)
			{
				sixteenth.Release();
				Destroy(sixteenth);
				sixteenth = null;
			}

			if (Result != null)
			{
				Result.Release();
				Destroy(Result);
				Result = null;
			}

			width = 0;
			height = 0;
		}

		private void OnDisable()
		{
			Release();
		}
	}
}
