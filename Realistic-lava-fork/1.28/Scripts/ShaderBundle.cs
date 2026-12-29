using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace RealisticMelting
{
	public static class ShaderBundle
	{
		private static readonly string[] FileCandidates =
		{
			"Bundle/moltenmetal",
			"Bundle/moltenmetal.bundle",
			"Bundle/moltenmetal.unity3d",
			"Bundle/moltenmetal.assetbundle",
			"Bundle/MoltenMetal",
			"Bundle/MoltenMetal.bundle",
			"moltenmetal",
			"moltenmetal.bundle",
			"moltenmetal.unity3d",
			"MoltenMetal"
		};

		private static readonly string[] AssetCandidates =
		{
			"MoltenMetal",
			"moltenmetal",
			"assets/moltenmetal.shader",
			"assets/shaders/moltenmetal.shader",
			"assets/moltenmetal/moltenmetal.shader",
			"MoltenMetal.shader"
		};

		private static readonly string[] IgnoredExtensions =
		{
			".cs", ".json", ".png", ".jpg", ".jpeg", ".shader", ".meta", ".md",
			".txt", ".dll", ".wav", ".ogg", ".manifest", ".zip", ".pdb"
		};

		private const string ShaderName = "RealisticMelting/MoltenMetal";

		private static bool s_Attempted;
		private static Shader s_Shader;

		private static Type s_BundleType;
		private static MethodInfo s_LoadFromFile;
		private static MethodInfo s_LoadAsset;
		private static MethodInfo s_LoadAllAssets;

		public static Shader Resolve()
		{
			if (s_Attempted)
			{
				return s_Shader;
			}

			s_Attempted = true;

			try
			{
				Shader existing = Shader.Find(ShaderName);

				if (existing != null)
				{
					s_Shader = existing;

					return s_Shader;
				}

				string path = FindBundleFile();

				if (path == null)
				{
					return null;
				}

				if (!Bind())
				{
					return null;
				}

				object bundle = s_LoadFromFile.Invoke(null, new object[] { path });

				if (bundle == null)
				{
					return null;
				}

				s_Shader = PickShader(bundle);

				if (s_Shader == null)
				{
				}
				else
				{
				}
			}
			catch
			{
				s_Shader = null;
			}

			return s_Shader;
		}

		private static string FindBundleFile()
		{
			string root = ModAPI.Metadata.MetaLocation;

			for (int i = 0; i < FileCandidates.Length; i++)
			{
				string candidate = Path.Combine(root, FileCandidates[i]);

				if (File.Exists(candidate))
				{
					return candidate;
				}
			}

			string[] files;

			try
			{
				files = Directory.GetFiles(root, "*", SearchOption.AllDirectories);
			}
			catch
			{
				return null;
			}

			string named = null;
			string any = null;

			for (int i = 0; i < files.Length; i++)
			{
				string file = files[i];
				string extension = Path.GetExtension(file).ToLowerInvariant();
				string name = Path.GetFileName(file).ToLowerInvariant();

				bool ignored = false;

				for (int e = 0; e < IgnoredExtensions.Length; e++)
				{
					if (extension == IgnoredExtensions[e])
					{
						ignored = true;
						break;
					}
				}

				if (ignored)
				{
					continue;
				}

				if (named == null && name.Contains("molten"))
				{
					named = file;
				}

				if (any == null && (extension.Length == 0 || extension == ".bundle" || extension == ".unity3d" || extension == ".assetbundle"))
				{
					any = file;
				}
			}

			if (named != null)
			{
				return named;
			}

			if (any != null)
			{
				return any;
			}

			return null;
		}

		private static Shader PickShader(object bundle)
		{
			for (int i = 0; i < AssetCandidates.Length; i++)
			{
				Shader shader = s_LoadAsset.Invoke(bundle, new object[] { AssetCandidates[i], typeof(Shader) }) as Shader;

				if (shader != null)
				{
					return shader;
				}
			}

			if (s_LoadAllAssets == null)
			{
				return null;
			}

			UnityEngine.Object[] assets = s_LoadAllAssets.Invoke(bundle, new object[] { typeof(Shader) }) as UnityEngine.Object[];

			if (assets == null)
			{
				return null;
			}

			for (int i = 0; i < assets.Length; i++)
			{
				Shader shader = assets[i] as Shader;

				if (shader != null)
				{
					return shader;
				}
			}

			return null;
		}

		private static bool Bind()
		{
			if (s_LoadAsset != null)
			{
				return true;
			}

			s_BundleType = Type.GetType("UnityEngine.AssetBundle, UnityEngine.AssetBundleModule");

			if (s_BundleType == null)
			{
				s_BundleType = Type.GetType("UnityEngine.AssetBundle, UnityEngine");
			}

			if (s_BundleType == null)
			{
				return false;
			}

			s_LoadFromFile = s_BundleType.GetMethod("LoadFromFile", new[] { typeof(string) });
			s_LoadAsset = s_BundleType.GetMethod("LoadAsset", new[] { typeof(string), typeof(Type) });
			s_LoadAllAssets = s_BundleType.GetMethod("LoadAllAssets", new[] { typeof(Type) });

			if (s_LoadFromFile == null || s_LoadAsset == null)
			{
				return false;
			}

			return true;
		}
	}
}
