using Activations;
using Mod;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.Events;
using UnityEngine.UI;
using static Messages;
using static Mod.Mod;

namespace MUtil
{
    public static class MUtil
    {
        private static Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
        private static Dictionary<string, Sprite> flippedSpriteCache = new Dictionary<string, Sprite>();

        private static Dictionary<string, Sprite> backSpriteCache = new Dictionary<string, Sprite>();
        private static Dictionary<string, Sprite> backFlippedSpriteCache = new Dictionary<string, Sprite>();
        private static Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>();
        private static Dictionary<string, Sprite> genericSpriteCache = new Dictionary<string, Sprite>();

        public static Sprite LoadSpriteCached(string path, float pixelsPerUnit = 1f)
        {
            if (genericSpriteCache.TryGetValue(path, out Sprite cached))
                return cached;

            Sprite sprite = ModAPI.LoadSprite(path, pixelsPerUnit);
            if (sprite != null)
                genericSpriteCache[path] = sprite;

            return sprite;
        }

        public static Texture2D LoadTextureCached(string path)
        {
            if (textureCache.TryGetValue(path, out Texture2D cached))
                return cached;

            Texture2D tex = ModAPI.LoadTexture(path);
            if (tex != null)
                textureCache[path] = tex;

            return tex;
        }

        public static void PreloadFleshAndBone()
        {
            var limbNames = new string[]
            {
        "head", "upperbody", "middlebody", "lowerbody",
        "upperleg", "lowerleg", "foot",
        "upperarm", "lowerarm"
            };

            foreach (string name in limbNames)
            {
                LoadTextureCached($"flesh/flesh {name}.png");
                LoadTextureCached($"bone/bone {name}.png");
            }

            LoadTextureCached("damage.png");

            Debug.Log("[MUtil] PreloadFleshAndBone finished");
        }

        public static void PreloadCapes()
        {
            string capesRoot = Path.Combine(ModAPI.Metadata.MetaLocation, "capes");
            if (!Directory.Exists(capesRoot)) return;

            foreach (string file in Directory.GetFiles(capesRoot, "*.png"))
            {
                string relativePath = "capes/" + Path.GetFileName(file);
                LoadTextureCached(relativePath);
            }

            Debug.Log("[MUtil] PreloadCapes finished");
        }

        public static void PreloadSkinSprites(string skinFolder, bool hasFlippedVersion = true, bool hasBackVersion = true)
        {
            string flippedFolder = skinFolder + "_Flipped";

            var limbNames = new string[]
            {
                "Head", "UpperBody", "MiddleBody", "LowerBody",
                "UpperLegFront", "LowerLegFront", "FootFront",
                "UpperLeg", "LowerLeg", "Foot",
                "UpperArmFront", "LowerArmFront", "UpperArm", "LowerArm"
            };

            foreach (string name in limbNames)
            {
                string baseName = name.Replace("Front", "");
                string cacheKey = $"{skinFolder}_{name}";

                bool isBackLimb = !name.Contains("Front") && !name.Contains("Body") && name != "Head";
                string targetFileName = baseName;

                Sprite mainSprite = null;

                if (isBackLimb && hasBackVersion)
                {
                    mainSprite = ModAPI.LoadSprite($"{skinFolder}/{baseName}_Back.png");
                }

                if (mainSprite == null)
                {
                    mainSprite = ModAPI.LoadSprite($"{skinFolder}/{baseName}.png");
                }

                if (mainSprite != null)
                {
                    spriteCache[cacheKey] = mainSprite;
                }


                if (hasFlippedVersion)
                {
                    Sprite flippedSprite = null;

                    if (isBackLimb)
                    {
                        flippedSprite = ModAPI.LoadSprite($"{flippedFolder}/{baseName}_Back.png");
                    }

                    if (flippedSprite == null)
                    {
                        flippedSprite = ModAPI.LoadSprite($"{flippedFolder}/{baseName}.png");
                    }

                    if (flippedSprite == null)
                    {
                        flippedSprite = mainSprite;
                    }

                    if (flippedSprite != null)
                    {
                        flippedSpriteCache[cacheKey] = flippedSprite;
                    }
                }
            }
            Debug.Log($"[SkinMenu] Preloaded finished for: {skinFolder}");
        }

        public static void ApplySimpleSkinToPerson(PersonBehaviour person, string skinFolder, bool useFlippedSprites = true, bool useBackSprites = true)
        {
            if (person == null) return;

            var rotator = person.gameObject.GetComponent<SkinRotator>();
            if (rotator == null)
            {
                rotator = person.gameObject.AddComponent<SkinRotator>();
                rotator.person = person;
            }
            rotator.currentSkinPath = skinFolder;


            bool isFlipped = person.Limbs[2].transform.lossyScale.x < 0;

            var limbMap = new Dictionary<int, string>
            {
                { 0, "Head" }, { 1, "UpperBody" }, { 2, "MiddleBody" }, { 3, "LowerBody" },
                { 4, "UpperLegFront" }, { 5, "LowerLegFront" }, { 6, "FootFront" },
                { 7, "UpperLeg" }, { 8, "LowerLeg" }, { 9, "Foot" },
                { 10, "UpperArmFront" }, { 11, "LowerArmFront" }, { 12, "UpperArm" }, { 13, "LowerArm" }
            };

            foreach (var kvp in limbMap)
            {
                int index = kvp.Key;
                string name = kvp.Value;

                if (index >= person.Limbs.Length || person.Limbs[index] == null) continue;

                string cacheKey = $"{skinFolder}_{name}";
                Sprite targetSprite = null;


                if (isFlipped && useFlippedSprites)
                {
                    if (flippedSpriteCache.TryGetValue(cacheKey, out Sprite fs))
                        targetSprite = fs;
                    else if (spriteCache.TryGetValue(cacheKey, out Sprite s))
                        targetSprite = s;
                }
                else
                {
                    if (spriteCache.TryGetValue(cacheKey, out Sprite s))
                        targetSprite = s;
                }

                if (targetSprite != null)
                {
                    SetLimbSprite(person.Limbs[index], targetSprite);
                }
            }
        }

        public static void SetLimbSprite(LimbBehaviour limb, Sprite sprite)
        {
            if (limb == null || sprite == null) return;

            var renderer = limb.GetComponent<SpriteRenderer>();
            if (renderer == null) return;

            renderer.sprite = sprite;
            limb.GetComponent<PhysicalBehaviour>().RefreshOutline();
        }

        public static void UpdateSpritesOnFlip(PersonBehaviour person, string skinFolder, bool useFlippedSprites, bool useBackSprites = false)
        {
            ApplySimpleSkinToPerson(person, skinFolder, useFlippedSprites, useBackSprites);
        }

        public static void ClearSpriteCache()
        {
            spriteCache.Clear();
            flippedSpriteCache.Clear();
            backSpriteCache.Clear();
            backFlippedSpriteCache.Clear();
        }

        public static void SetLimbTextures(LimbBehaviour limb, string spritePath, string fleshPath, string bonePath, string damagePath, float spriteScale = 1)
        {
            if (limb == null) return;
            var renderer = limb.GetComponent<SpriteRenderer>();
            if (renderer == null) return;

            Sprite loadedSprite = ModAPI.LoadSprite(spritePath, spriteScale);
            if (loadedSprite == null)
            {
                Debug.LogWarning($"[MUtil] Sprite not found: {spritePath}");
                return;
            }
            renderer.sprite = loadedSprite;

            int spriteWidth = loadedSprite.texture.width;
            int spriteHeight = loadedSprite.texture.height;

            Texture2D fleshTex = LoadTextureCached(fleshPath);
            Texture2D boneTex = LoadTextureCached(bonePath);
            Texture2D damageTex = LoadTextureCached(damagePath);

            if (fleshTex != null)
                renderer.material.SetTexture("_FleshTex", ResizeTextureByCropping(fleshTex, spriteWidth, spriteHeight));
            if (boneTex != null)
                renderer.material.SetTexture("_BoneTex", ResizeTextureByCropping(boneTex, spriteWidth, spriteHeight));
            if (damageTex != null)
                renderer.material.SetTexture("_DamageTex", ResizeTextureByCropping(damageTex, spriteWidth, spriteHeight));
        }

        private static Texture2D ResizeTextureByCropping(Texture2D source, int targetWidth, int targetHeight)
        {
            if (source == null) return null;
            Texture2D result = new Texture2D(targetWidth, targetHeight, TextureFormat.RGBA32, false);
            result.filterMode = FilterMode.Point;
            result.wrapMode = TextureWrapMode.Clamp;
            int offsetX = (source.width - targetWidth) / 2;
            int offsetY = (source.height - targetHeight) / 2;
            for (int y = 0; y < targetHeight; y++)
            {
                for (int x = 0; x < targetWidth; x++)
                {
                    int sourceX = x + offsetX;
                    int sourceY = y + offsetY;
                    Color pixel = (sourceX < 0 || sourceX >= source.width || sourceY < 0 || sourceY >= source.height) ? Color.clear : source.GetPixel(sourceX, sourceY);
                    result.SetPixel(x, y, pixel);
                }
            }
            result.Apply();
            return result;
        }

        public static void ApplyTexturesToPerson(PersonBehaviour person, string skinFolder)
        {
            var limbMap = new Dictionary<int, string>
            {
                { 0, "Head" }, { 1, "UpperBody" }, { 2, "MiddleBody" }, { 3, "LowerBody" },
                { 4, "UpperLegFront" }, { 5, "LowerLegFront" }, { 6, "FootFront" },
                { 7, "UpperLeg" }, { 8, "LowerLeg" }, { 9, "Foot" },
                { 10, "UpperArmFront" }, { 11, "LowerArmFront" }, { 12, "UpperArm" }, { 13, "LowerArm" }
            };

            foreach (var kvp in limbMap)
            {
                int index = kvp.Key;
                string name = kvp.Value;
                string spriteName = name.EndsWith("Front") ? name.Replace("Front", "") : name;

                string spriteFile = $"{skinFolder}/{spriteName}.png";
                string backSpriteFile = $"{skinFolder}/{spriteName}2.png";
                string finalSprite = File.Exists(ModAPI.Metadata.MetaLocation + "/" + backSpriteFile) ? backSpriteFile : spriteFile;

                string flesh = $"flesh/flesh {spriteName.ToLower()}.png";
                string bone = $"bone/bone {spriteName.ToLower()}.png";
                string damage = $"damage.png";

                SetLimbTextures(person.Limbs[index], finalSprite, flesh, bone, damage);
            }
        }

        public static void StaticHeight(GameObject instance, float height, float realheight = 1.7f)
        {
            float fscale = height / realheight;
            Vector3 scale = new Vector3(fscale, fscale, fscale);
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(instance.transform.localScale.x);
            instance.transform.localScale = scale;
        }

        public static List<Sprite> GetCachedSkinSprites(string skinFolder)
        {
            var names = new string[]
            {
        "Head", "UpperBody", "MiddleBody", "LowerBody",
        "UpperLegFront", "LowerLegFront", "FootFront",
        "UpperLeg", "LowerLeg", "Foot",
        "UpperArmFront", "LowerArmFront", "UpperArm", "LowerArm"
            };

            var result = new List<Sprite>();
            foreach (string name in names)
            {
                string cacheKey = $"{skinFolder}_{name}";
                if (spriteCache.TryGetValue(cacheKey, out Sprite s))
                    s.name = name;
                result.Add(s);
            }
            return result;
        }

        public static GameObject SpawnCustomAttachment(
            Transform parentLimb, string name, object spriteInput,
            Color color, Vector3 localPosition, Vector3 localScale,
            int orderOffset = 1, string sortingLayerName = null,
            bool receiveDamage = false,
            float passthroughRatio = 0.5f,
            float damageMultiplier = 1f)
        {
            if (parentLimb == null) return null;
            Sprite sprite = spriteInput is Sprite s ? s
                          : (spriteInput is string path ? ModAPI.LoadSprite(path) : null);
            if (sprite == null) return null;

            var attachment = new GameObject(name);
            attachment.transform.SetParent(parentLimb);
            attachment.transform.localPosition = localPosition;
            attachment.transform.localScale = localScale;
            attachment.transform.rotation = parentLimb.rotation;

            var spriteRenderer = attachment.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;

            var parentRenderer = parentLimb.GetComponent<SpriteRenderer>();
            if (parentRenderer != null)
            {
                spriteRenderer.sortingLayerName = sortingLayerName
                                                  ?? parentRenderer.sortingLayerName;
                spriteRenderer.sortingOrder = parentRenderer.sortingOrder + orderOffset;
            }

            if (receiveDamage)
            {
                var wearer = parentLimb.GetComponent<LimbBehaviour>();
                if (wearer != null)
                {
                    var dmgReceiver = attachment.AddComponent<WearableDamageReceiver>();
                    dmgReceiver.WearerLimb = wearer;
                    dmgReceiver.DamagePassthroughRatio = passthroughRatio;
                    dmgReceiver.DamageMultiplier = damageMultiplier;
                }
            }

            return attachment;
        }

        public static void SetMass(PersonBehaviour person, float level)
        {
            foreach (LimbBehaviour limb in person.Limbs)
            {
                limb.Vitality *= level + 1f;
                limb.BaseStrength *= level + 1f;
                var phys = limb.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    phys.InitialMass *= level;
                    phys.TrueInitialMass *= level;
                    phys.rigidbody.mass *= level;
                }
            }
        }

        public static void SetSprite(GameObject gameObject, string spritePath)
        {
            SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>() ?? gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = ModAPI.LoadSprite(spritePath);
        }

        public static void SetMassBySize(GameObject obj, float density = 1)
        {

            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            PhysicalBehaviour phys = obj.GetComponent<PhysicalBehaviour>();

            Sprite sprite = sr.sprite;
            Texture2D tex = sprite.texture;

            Rect rect = sprite.textureRect;
            Color[] pixels = tex.GetPixels(
                (int)rect.x,
                (int)rect.y,
                (int)rect.width,
                (int)rect.height
            );

            int pixelCount = 0;

            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a > 0.1f)
                    pixelCount++;
            }

            float mass = pixelCount * density * 0.0001f;

            if (phys != null)
            {
                phys.InitialMass = mass;
                phys.TrueInitialMass = mass;
                phys.rigidbody.mass = mass;
            }
        }

        public static BoxCollider2D BetterFixCollider2DBox(object objInput)
        {
            if (objInput == null)
                return null;

            GameObject obj = null;
            BoxCollider2D box = null;

            if (objInput is GameObject go)
            {
                obj = go;
                box = go.GetComponent<BoxCollider2D>();
            }
            else if (objInput is BoxCollider2D b)
            {
                box = b;
                obj = b.gameObject;
            }

            var sr = obj.GetComponent<SpriteRenderer>();

            if (sr == null || sr.sprite == null || box == null)
                return null;

            Sprite sprite = sr.sprite;
            Texture2D tex = sprite.texture;

            Rect rect = sprite.textureRect;
            Color32[] pixels = tex.GetPixels32();

            int texWidth = tex.width;

            int minX = int.MaxValue;
            int minY = int.MaxValue;
            int maxX = int.MinValue;
            int maxY = int.MinValue;

            bool found = false;

            for (int y = (int)rect.yMin; y < rect.yMax; y++)
            {
                for (int x = (int)rect.xMin; x < rect.xMax; x++)
                {
                    Color32 c = pixels[y * texWidth + x];

                    if (c.a > 0)
                    {
                        found = true;
                        minX = Mathf.Min(minX, x);
                        minY = Mathf.Min(minY, y);
                        maxX = Mathf.Max(maxX, x);
                        maxY = Mathf.Max(maxY, y);
                    }
                }
            }

            if (!found)
                return null;

            float ppu = sprite.pixelsPerUnit;

            Vector2 size = new Vector2(
                (maxX - minX + 1) / ppu,
                (maxY - minY + 1) / ppu
            );

            Vector2 center = new Vector2(
                ((minX + maxX + 1) * 0.5f - rect.xMin) / ppu - sprite.bounds.extents.x,
                ((minY + maxY + 1) * 0.5f - rect.yMin) / ppu - sprite.bounds.extents.y
            );

            box.size = size;
            box.offset = center;

            return box;
        }

        public static void SetAudio(GameObject gameObject, string audioPath, float distortionLevel = 0.75f, float volume = 1f, float maxDistance = 1000f)
        {
            AudioSource audioSource = gameObject.GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
            audioSource.clip = ModAPI.LoadSound(audioPath);
            audioSource.volume = volume;
            audioSource.spatialBlend = 1;
            audioSource.maxDistance = maxDistance;
            var distortionFilter = gameObject.GetComponent<AudioDistortionFilter>() ?? gameObject.AddComponent<AudioDistortionFilter>();
            distortionFilter.distortionLevel = distortionLevel;
            audioSource.Play();
        }
    }

    public class LimbController
    {
        private PersonBehaviour person;

        public LimbController(PersonBehaviour person)
        {
            this.person = person;
        }

        public class LimbConfig
        {
            public int LimbIndex;
            public int? ConnectedToIndex;
            public Vector2? Anchor;
            public Vector2? ConnectedAnchor;
            public bool AutoConfigureAnchor = false;
            public CirculationBehaviour[] PushesTo;
            public CirculationBehaviour Source;
            public string SortingLayerName;
            public int? SortingOrder;
            public bool? UseAngleLimits;
            public float? MinAngle;
            public float? MaxAngle;
        }

        public void ApplyConfig(LimbConfig config)
        {
            var limb = person.Limbs[config.LimbIndex];

            if (limb.Joint != null)
            {
                if (config.ConnectedToIndex.HasValue)
                {
                    limb.Joint.connectedBody = person.Limbs[config.ConnectedToIndex.Value]
                        .gameObject.GetComponent<Rigidbody2D>();
                }

                limb.Joint.autoConfigureConnectedAnchor = config.AutoConfigureAnchor;

                if (config.Anchor.HasValue)
                    limb.Joint.anchor = config.Anchor.Value;

                if (config.ConnectedAnchor.HasValue)
                    limb.Joint.connectedAnchor = config.ConnectedAnchor.Value;
            }

            if (config.PushesTo != null)
                limb.CirculationBehaviour.PushesTo = config.PushesTo;

            if (config.Source != null)
                limb.CirculationBehaviour.Source = config.Source;

            if (limb.Joint is HingeJoint2D hinge)
            {
                if (config.UseAngleLimits.HasValue)
                    hinge.useLimits = config.UseAngleLimits.Value;

                if (config.MinAngle.HasValue || config.MaxAngle.HasValue)
                {
                    var limits = hinge.limits;

                    if (config.MinAngle.HasValue)
                        limits.min = config.MinAngle.Value;

                    if (config.MaxAngle.HasValue)
                        limits.max = config.MaxAngle.Value;

                    hinge.limits = limits;
                }
            }

            var renderer = limb.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                if (!string.IsNullOrEmpty(config.SortingLayerName))
                    renderer.sortingLayerName = config.SortingLayerName;

                if (config.SortingOrder.HasValue)
                    renderer.sortingOrder = config.SortingOrder.Value;
            }
        }

        public void ApplyBatchConfig(int[] limbIndices, LimbConfig baseConfig)
        {
            foreach (int index in limbIndices)
            {
                var config = new LimbConfig
                {
                    LimbIndex = index,
                    ConnectedToIndex = baseConfig.ConnectedToIndex,
                    Anchor = baseConfig.Anchor,
                    ConnectedAnchor = baseConfig.ConnectedAnchor,
                    AutoConfigureAnchor = baseConfig.AutoConfigureAnchor,
                    PushesTo = baseConfig.PushesTo,
                    Source = baseConfig.Source,
                    UseAngleLimits = baseConfig.UseAngleLimits,
                    MinAngle = baseConfig.MinAngle,
                    MaxAngle = baseConfig.MaxAngle
                };
                ApplyConfig(config);
            }
        }

        public LimbBehaviour CreateLimb(string nameLimb, Sprite skin, LimbBehaviour parentLimb, Vector3 anchor, Vector3 connectedAnchor, JointAngleLimits2D angles)
        {
            GameObject newLimb = GameObject.Instantiate(parentLimb.gameObject);
            newLimb.transform.SetParent(parentLimb.transform);
            newLimb.transform.position = parentLimb.transform.position;
            newLimb.transform.rotation = parentLimb.transform.rotation;
            newLimb.transform.localScale = parentLimb.transform.localScale;
            newLimb.name = nameLimb + "Clone";

            PhysicalBehaviour physicalNewLimb = newLimb.GetComponent<PhysicalBehaviour>();
            LimbBehaviour newLimbBehaviour = newLimb.GetComponent<LimbBehaviour>();

            newLimbBehaviour.Person = person;
            newLimbBehaviour.Health = parentLimb.InitialHealth;
            newLimbBehaviour.InitialHealth = parentLimb.InitialHealth;
            newLimbBehaviour.BreakingThreshold = parentLimb.BreakingThreshold;
            newLimbBehaviour.BaseStrength = parentLimb.BaseStrength;
            newLimbBehaviour.Vitality = parentLimb.Vitality;

            newLimbBehaviour.ConnectedLimbs = new List<LimbBehaviour>()
        {
            parentLimb
        };

            newLimbBehaviour.NodeBehaviour = newLimb.GetComponent<ConnectedNodeBehaviour>();
            if (newLimbBehaviour.NodeBehaviour == null)
                newLimbBehaviour.NodeBehaviour = newLimb.AddComponent<ConnectedNodeBehaviour>();

            newLimbBehaviour.NearestLimbToBrain = parentLimb.NearestLimbToBrain;
            newLimbBehaviour.CirculationBehaviour.PushesTo = new CirculationBehaviour[] { parentLimb.CirculationBehaviour };
            newLimbBehaviour.SkinMaterialHandler.adjacentLimbs = new SkinMaterialHandler[] { parentLimb.SkinMaterialHandler };
            newLimbBehaviour.NodeBehaviour.Connections = new ConnectedNodeBehaviour[] { parentLimb.NodeBehaviour };

            var spriteRenderer = newLimb.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = skin;
            }

            newLimbBehaviour.Joint = newLimb.GetComponent<HingeJoint2D>();
            if (newLimbBehaviour.Joint == null)
                newLimbBehaviour.Joint = newLimb.AddComponent<HingeJoint2D>();

            newLimbBehaviour.Joint.autoConfigureConnectedAnchor = false;
            newLimbBehaviour.Joint.connectedBody = parentLimb.PhysicalBehaviour.rigidbody;
            newLimbBehaviour.Joint.anchor = anchor;
            newLimbBehaviour.Joint.connectedAnchor = connectedAnchor;
            newLimbBehaviour.Joint.limits = angles;
            newLimbBehaviour.Joint.useLimits = true;
            newLimbBehaviour.HasJoint = true;

            newLimbBehaviour.NodeBehaviour.IsRoot = false;
            newLimbBehaviour.CirculationBehaviour.Source = parentLimb.CirculationBehaviour;
            newLimbBehaviour.CirculationBehaviour.Limb = newLimbBehaviour;
            newLimbBehaviour.RoughClassification = LimbBehaviour.BodyPart.Arms;

            List<ConnectedNodeBehaviour> ncon = parentLimb.NodeBehaviour.Connections.ToList();
            ncon.Add(newLimbBehaviour.NodeBehaviour);
            parentLimb.NodeBehaviour.Connections = ncon.ToArray();

            List<CirculationBehaviour> pcircpushto = parentLimb.CirculationBehaviour.PushesTo.ToList();
            pcircpushto.Add(newLimbBehaviour.CirculationBehaviour);
            parentLimb.CirculationBehaviour.PushesTo = pcircpushto.ToArray();

            List<SkinMaterialHandler> pskinadjacent = parentLimb.SkinMaterialHandler.adjacentLimbs.ToList();
            pskinadjacent.Add(newLimbBehaviour.SkinMaterialHandler);
            parentLimb.SkinMaterialHandler.adjacentLimbs = pskinadjacent.ToArray();

            parentLimb.ConnectedLimbs.Add(newLimbBehaviour);

            var limbsList = person.Limbs.ToList();
            limbsList.Add(newLimbBehaviour);
            person.Limbs = limbsList.ToArray();

            try
            {
                newLimbBehaviour.SkinMaterialHandler.limb = newLimbBehaviour;
                newLimbBehaviour.SkinMaterialHandler.Sync();
                parentLimb.SkinMaterialHandler.Sync();
            }
            catch
            {
            }

            parentLimb.NodeBehaviour.RootPropagation();

            var colliders = newLimb.GetComponents<Collider2D>();
            foreach (var collider in colliders)
            {
                if (collider is BoxCollider2D boxCollider)
                {
                    boxCollider.size = spriteRenderer.sprite.bounds.size;
                }
            }

            var allLimbs = person.Limbs;
            foreach (var limb in allLimbs)
            {
                if (limb != null && limb.Collider != null && newLimbBehaviour.Collider != null)
                {
                    Physics2D.IgnoreCollision(limb.Collider, newLimbBehaviour.Collider, true);
                }
            }

            if (newLimb.TryGetComponent<GoreStringBehaviour>(out GoreStringBehaviour goreString))
            {
                goreString.Other = parentLimb.PhysicalBehaviour.rigidbody;
                goreString.OriginLine = new LineSegment(newLimbBehaviour.Joint.anchor, newLimbBehaviour.Joint.connectedAnchor);
                goreString.OtherLine = new LineSegment(newLimbBehaviour.Joint.anchor, newLimbBehaviour.Joint.connectedAnchor);
            }

            newLimb.transform.SetParent(person.transform.root);

            return newLimbBehaviour;
        }

        public LimbBehaviour CloneLimb(int sourceLimbIndex, Vector3? position = null)
        {
            var sourceLimb = person.Limbs[sourceLimbIndex];

            var clonedObj = GameObject.Instantiate(sourceLimb.gameObject);
            clonedObj.transform.SetParent(sourceLimb.transform.parent);

            if (position.HasValue)
                clonedObj.transform.position = position.Value;
            else
                clonedObj.transform.position = sourceLimb.transform.position + Vector3.right * 0.5f;

            var clonedLimb = clonedObj.GetComponent<LimbBehaviour>();

            clonedLimb.Person = person;
            clonedLimb.Health = sourceLimb.InitialHealth;
            clonedLimb.InitialHealth = sourceLimb.InitialHealth;
            clonedLimb.BreakingThreshold = sourceLimb.BreakingThreshold;
            clonedLimb.BaseStrength = sourceLimb.BaseStrength;
            clonedLimb.Vitality = sourceLimb.Vitality;
            clonedLimb.SpeciesIdentity = sourceLimb.SpeciesIdentity;
            clonedLimb.BloodLiquidType = sourceLimb.BloodLiquidType;
            clonedLimb.RoughClassification = sourceLimb.RoughClassification;
            clonedLimb.IsAndroid = sourceLimb.IsAndroid;
            clonedLimb.IsZombie = sourceLimb.IsZombie;

            if (clonedLimb.NodeBehaviour == null)
                clonedLimb.NodeBehaviour = clonedObj.AddComponent<ConnectedNodeBehaviour>();

            clonedLimb.NodeBehaviour.IsRoot = false;
            clonedLimb.NearestLimbToBrain = sourceLimb.NearestLimbToBrain;
            clonedLimb.DistanceToBrain = sourceLimb.DistanceToBrain + 1;

            if (clonedLimb.ConnectedLimbs == null)
                clonedLimb.ConnectedLimbs = new List<LimbBehaviour>();

            if (clonedLimb.Joint != null && sourceLimb.Joint != null)
            {
                clonedLimb.Joint.anchor = sourceLimb.Joint.anchor;
                clonedLimb.Joint.connectedAnchor = sourceLimb.Joint.connectedAnchor;
                clonedLimb.Joint.autoConfigureConnectedAnchor = sourceLimb.Joint.autoConfigureConnectedAnchor;
                clonedLimb.Joint.useLimits = sourceLimb.Joint.useLimits;
                if (sourceLimb.Joint.useLimits)
                {
                    clonedLimb.Joint.limits = sourceLimb.Joint.limits;
                }
                clonedLimb.Joint.useMotor = sourceLimb.Joint.useMotor;
                clonedLimb.Joint.motor = sourceLimb.Joint.motor;
                clonedLimb.HasJoint = true;
            }

            if (clonedLimb.CirculationBehaviour != null)
            {
                clonedLimb.CirculationBehaviour.Limb = clonedLimb;
                clonedLimb.CirculationBehaviour.IsPump = false;
            }

            if (clonedLimb.SkinMaterialHandler != null)
            {
                clonedLimb.SkinMaterialHandler.limb = clonedLimb;
            }

            if (clonedLimb.PhysicalBehaviour != null)
            {
                clonedLimb.PhysicalBehaviour.Temperature = sourceLimb.BodyTemperature;
            }

            var limbsList = person.Limbs.ToList();
            limbsList.Add(clonedLimb);
            person.Limbs = limbsList.ToArray();

            clonedObj.transform.SetParent(person.transform.root);

            return clonedLimb;
        }

        public int AddLimbToPerson(LimbBehaviour limb)
        {
            var limbsList = person.Limbs.ToList();
            limbsList.Add(limb);
            person.Limbs = limbsList.ToArray();

            return person.Limbs.Length - 1;
        }

        public List<LimbBehaviour> CloneLimbGroup(int[] limbIndices, Vector3 offset)
        {
            var clonedLimbs = new List<LimbBehaviour>();
            var limbMapping = new Dictionary<int, LimbBehaviour>();

            foreach (int index in limbIndices)
            {
                var cloned = CloneLimb(index, person.Limbs[index].transform.position + offset);
                clonedLimbs.Add(cloned);
                limbMapping[index] = cloned;
            }

            for (int i = 0; i < limbIndices.Length; i++)
            {
                var originalLimb = person.Limbs[limbIndices[i]];
                var clonedLimb = clonedLimbs[i];

                if (originalLimb.Joint != null && originalLimb.Joint.connectedBody != null)
                {
                    for (int j = 0; j < limbIndices.Length; j++)
                    {
                        if (person.Limbs[limbIndices[j]].gameObject.GetComponent<Rigidbody2D>() ==
                            originalLimb.Joint.connectedBody)
                        {
                            clonedLimb.Joint.connectedBody = clonedLimbs[j]
                                .gameObject.GetComponent<Rigidbody2D>();
                            break;
                        }
                    }
                }
            }

            return clonedLimbs;
        }

        public void DisableLimb(int index)
        {
            var limb = person.Limbs[index];
            if (limb.Joint != null)
            {
                limb.Joint.anchor = Vector2.zero;
                limb.Joint.connectedAnchor = Vector2.zero;
            }
            limb.PhysicalBehaviour.Disintegrate();
        }

        public void DisableLimbs(params int[] indices)
        {
            foreach (int index in indices)
            {
                DisableLimb(index);
            }
        }

        public void ResetAllCirculation()
        {
            foreach (var limb in person.Limbs)
            {
                limb.CirculationBehaviour.PushesTo = System.Array.Empty<CirculationBehaviour>();
            }
        }

        public void SetupCirculation(int limbIndex, int? sourceIndex, params int[] pushesToIndices)
        {
            var limb = person.Limbs[limbIndex];

            if (sourceIndex.HasValue)
                limb.CirculationBehaviour.Source = person.Limbs[sourceIndex.Value].CirculationBehaviour;
            else
                limb.CirculationBehaviour.Source = null;

            if (pushesToIndices != null && pushesToIndices.Length > 0)
            {
                limb.CirculationBehaviour.PushesTo = pushesToIndices
                    .Select(i => person.Limbs[i].CirculationBehaviour)
                    .ToArray();
            }
        }

        public void ConnectLimbs(int limbIndex1, int limbIndex2)
        {
            var limb1 = person.Limbs[limbIndex1];
            var limb2 = person.Limbs[limbIndex2];

            if (!limb1.ConnectedLimbs.Contains(limb2))
                limb1.ConnectedLimbs.Add(limb2);

            if (!limb2.ConnectedLimbs.Contains(limb1))
                limb2.ConnectedLimbs.Add(limb1);

            if (limb1.NodeBehaviour != null && limb2.NodeBehaviour != null)
            {
                var connections1 = limb1.NodeBehaviour.Connections.ToList();
                if (!connections1.Contains(limb2.NodeBehaviour))
                {
                    connections1.Add(limb2.NodeBehaviour);
                    limb1.NodeBehaviour.Connections = connections1.ToArray();
                }

                var connections2 = limb2.NodeBehaviour.Connections.ToList();
                if (!connections2.Contains(limb1.NodeBehaviour))
                {
                    connections2.Add(limb1.NodeBehaviour);
                    limb2.NodeBehaviour.Connections = connections2.ToArray();
                }

                limb1.NodeBehaviour.RootPropagation();
            }

            if (limb1.SkinMaterialHandler != null && limb2.SkinMaterialHandler != null)
            {
                var adjacent1 = limb1.SkinMaterialHandler.adjacentLimbs.ToList();
                if (!adjacent1.Contains(limb2.SkinMaterialHandler))
                {
                    adjacent1.Add(limb2.SkinMaterialHandler);
                    limb1.SkinMaterialHandler.adjacentLimbs = adjacent1.ToArray();
                }

                var adjacent2 = limb2.SkinMaterialHandler.adjacentLimbs.ToList();
                if (!adjacent2.Contains(limb1.SkinMaterialHandler))
                {
                    adjacent2.Add(limb1.SkinMaterialHandler);
                    limb2.SkinMaterialHandler.adjacentLimbs = adjacent2.ToArray();
                }
            }
        }

        public LimbBehaviour MirrorLimb(int sourceLimbIndex, bool flipX = true)
        {
            var cloned = CloneLimb(sourceLimbIndex);

            if (flipX)
            {
                var pos = cloned.transform.position;
                pos.x = -pos.x;
                cloned.transform.position = pos;

                var scale = cloned.transform.localScale;
                scale.x = -scale.x;
                cloned.transform.localScale = scale;
            }

            return cloned;
        }
    }

    public class LimbSetupExample
    {
        public static void SetupCustomPerson(PersonBehaviour person)
        {
            var controller = new LimbController(person);

            controller.ResetAllCirculation();

            controller.SetupCirculation(0, null, 10, 11, 13, 4, 7, 12);

            controller.SetupCirculation(5, 4);
            controller.SetupCirculation(8, 7);

            controller.SetupCirculation(10, 11);
            controller.SetupCirculation(12, 13);

            var config = new LimbController.LimbConfig
            {
                LimbIndex = 11,
                SortingLayerName = person.Limbs[10].GetComponent<SpriteRenderer>().sortingLayerName,
                SortingOrder = person.Limbs[10].GetComponent<SpriteRenderer>().sortingOrder + 1
            };
            controller.ApplyConfig(config);

            int[] uparmLimbs = { 10, 12 };
            controller.ApplyBatchConfig(uparmLimbs, new LimbController.LimbConfig
            {
                ConnectedToIndex = 0,
                AutoConfigureAnchor = false,
                Anchor = new Vector2(0, 0.058f),
                ConnectedAnchor = new Vector2(-0.0135f, 0.1725f)
            });

            int[] armLimbs = { 11, 13 };
            controller.ApplyBatchConfig(armLimbs, new LimbController.LimbConfig
            {
                AutoConfigureAnchor = false,
                Anchor = new Vector2(0, 0.225f),
                ConnectedAnchor = new Vector2(0, -0.22f)
            });

            int[] uplegLimbs = { 4, 7 };
            controller.ApplyBatchConfig(uplegLimbs, new LimbController.LimbConfig
            {
                ConnectedToIndex = 0,
                AutoConfigureAnchor = false,
                Anchor = new Vector2(0, 0.08f),
                ConnectedAnchor = new Vector2(0, -0.277f)
            });

            int[] legLimbs = { 5, 8 };
            controller.ApplyBatchConfig(legLimbs, new LimbController.LimbConfig
            {
                AutoConfigureAnchor = false,
                Anchor = new Vector2(-0.05f, 0.05f),
                ConnectedAnchor = new Vector2(-0.05f, -0.121f)
            });

            controller.DisableLimbs(6, 9, 1, 2, 3);


        }
    }

    public class SkinRotator : MonoBehaviour
    {
        public PersonBehaviour person;
        public string currentSkinPath;
        private bool lastFlipState;

        public event System.Action<bool> OnFlipChanged;

        void Start()
        {
            if (person == null) person = GetComponent<PersonBehaviour>();
            lastFlipState = person != null && person.Limbs[2].transform.lossyScale.x < 0;
            if (!string.IsNullOrEmpty(currentSkinPath))
                Invoke("ForceUpdate", 0.01f);
        }

        void Update()
        {
            if (person == null || string.IsNullOrEmpty(currentSkinPath)) return;
            bool currentFlip = person.Limbs[2].transform.lossyScale.x < 0;
            if (currentFlip != lastFlipState)
            {
                MUtil.ApplySimpleSkinToPerson(person, currentSkinPath);
                lastFlipState = currentFlip;
                OnFlipChanged?.Invoke(currentFlip);
            }
        }

        public void ForceUpdate()
        {
            if (person != null && !string.IsNullOrEmpty(currentSkinPath))
            {
                MUtil.ApplySimpleSkinToPerson(person, currentSkinPath);
                bool flip = person.Limbs[2].transform.lossyScale.x < 0;
                if (flip != lastFlipState)
                {
                    lastFlipState = flip;
                    OnFlipChanged?.Invoke(flip);
                }
            }
        }
    }

    public static class ColorHelper
    {
        public static void ChangeBruiseColor(PersonBehaviour person, Color32 color)
        {
            person.SetBruiseColor(color.r, color.g, color.b);
            person.SetSecondBruiseColor(color.r, color.g, color.b);
            person.SetThirdBruiseColor(color.r, color.g, color.b);
        }

        public static void ChangeBloodColor(PersonBehaviour person, Color32 color)
        {
            person.SetBloodColour(color.r, color.g, color.b);
        }
    }

    public class ExampleUsageAudio : MonoBehaviour
    {
        private void Start()
        {
            GameObject audioObject = new GameObject("AudioObject");

            MUtil.SetAudio(audioObject, "sounds/blast.wav");

            audioObject.transform.SetParent(transform, false);
        }
    }

    public class SpriteUtility : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;


        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetSprite(string spritePath)
        {
            spriteRenderer.sprite = ModAPI.LoadSprite(spritePath, 3);
        }

        public void FadeInSprite(float speed)
        {
            StartCoroutine(FadeIn(spriteRenderer, speed));
        }

        public void FadeOutSprite(float speed)
        {
            StartCoroutine(FadeOut(spriteRenderer, speed));
        }

        public static IEnumerator FadeIn(SpriteRenderer spriteRenderer, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                spriteRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(0f, 1f, t));
                elapsed += Time.deltaTime;
                yield return null;
            }

            spriteRenderer.color = new Color(1f, 1f, 1f, 1f);
        }

        public static IEnumerator FadeOut(SpriteRenderer spriteRenderer, float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                spriteRenderer.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, 0.05f, t));
                elapsed += Time.deltaTime;
                yield return null;
            }

            spriteRenderer.color = new Color(1f, 1f, 1f, 0.05f);
            spriteRenderer.color = Color.clear;
        }
        public static IEnumerator TransitionSprites(SpriteRenderer renderer, Sprite sprite1, Sprite sprite2, float duration)
        {
            if (sprite1 == null || sprite2 == null || renderer == null) yield break;

            int width = Mathf.Max(sprite1.texture.width, sprite2.texture.width);
            int height = Mathf.Max(sprite1.texture.height, sprite2.texture.height);

            Color[] pixels1 = PadToSize(sprite1, width, height);
            Color[] pixels2 = PadToSize(sprite2, width, height);

            Texture2D resultTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            resultTexture.filterMode = FilterMode.Point;

            Color[] resultPixels = new Color[width * height];

            float elapsedTime = 0f;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsedTime / duration);

                for (int i = 0; i < resultPixels.Length; i++)
                    resultPixels[i] = Color.Lerp(pixels1[i], pixels2[i], progress);

                resultTexture.SetPixels(resultPixels);
                resultTexture.Apply();

                renderer.sprite = Sprite.Create(resultTexture,
                    new Rect(0, 0, width, height),
                    new Vector2(0.5f, 0.5f),
                    sprite1.pixelsPerUnit);

                yield return null;
            }

            renderer.sprite = sprite2;
            renderer.gameObject.GetComponent<PhysicalBehaviour>()?.RefreshOutline();
        }

        private static Color[] PadToSize(Sprite sprite, int targetWidth, int targetHeight)
        {
            Color[] result = new Color[targetWidth * targetHeight];

            Texture2D tex = sprite.texture;
            int srcX = (int)sprite.textureRect.x;
            int srcY = (int)sprite.textureRect.y;
            int srcW = (int)sprite.textureRect.width;
            int srcH = (int)sprite.textureRect.height;

            Color[] src = tex.GetPixels(srcX, srcY, srcW, srcH);

            int offsetX = (targetWidth - srcW) / 2;
            int offsetY = (targetHeight - srcH) / 2;

            for (int y = 0; y < srcH; y++)
                for (int x = 0; x < srcW; x++)
                    result[(y + offsetY) * targetWidth + (x + offsetX)] = src[y * srcW + x];

            return result;
        }

        public static IEnumerator TransitionAllLimbs(MonoBehaviour context, PersonBehaviour person, List<Sprite> sprites, float duration)
        {
            if (person == null || sprites == null || sprites.Count == 0)
            {
                yield break;
            }

            Dictionary<string, Sprite> spriteDict = new Dictionary<string, Sprite>();
            foreach (var s in sprites)
            {
                if (s != null && !spriteDict.ContainsKey(s.name))
                {
                    spriteDict.Add(s.name, s);
                }
            }

            List<Coroutine> transitionCoroutines = new List<Coroutine>();

            foreach (var limb in person.Limbs)
            {
                var renderer = limb.GetComponent<SpriteRenderer>();
                if (renderer == null || renderer.sprite == null) continue;

                Sprite targetSprite = GetTargetSpriteForLimb(limb, spriteDict);

                if (targetSprite != null)
                {
                    Coroutine transition = context.StartCoroutine(
                        TransitionSprites(renderer, renderer.sprite, targetSprite, duration)
                    );
                    transitionCoroutines.Add(transition);
                }
            }

            yield return new WaitForSeconds(duration);
        }

        private static Sprite GetTargetSpriteForLimb(LimbBehaviour limb, Dictionary<string, Sprite> spriteDict)
        {
            Sprite candidate = null;

            if (limb.name.Contains("Head"))
            {
                spriteDict.TryGetValue("Head", out candidate);
            }
            else if (limb.name.Contains("UpperBody"))
            {
                spriteDict.TryGetValue("UpperBody", out candidate);
            }
            else if (limb.name.Contains("MiddleBody"))
            {
                spriteDict.TryGetValue("MiddleBody", out candidate);
            }
            else if (limb.name.Contains("LowerBody"))
            {
                spriteDict.TryGetValue("LowerBody", out candidate);
            }
            else if (limb.name.Contains("UpperArm"))
            {
                if (limb.name.Contains("Front"))
                {
                    if (!spriteDict.TryGetValue("UpperArmFront", out candidate))
                        spriteDict.TryGetValue("UpperArm", out candidate);
                }
                else
                {
                    spriteDict.TryGetValue("UpperArm", out candidate);
                }
            }
            else if (limb.name.Contains("LowerArm"))
            {
                if (limb.name.Contains("Front"))
                {
                    if (!spriteDict.TryGetValue("LowerArmFront", out candidate))
                        spriteDict.TryGetValue("LowerArm", out candidate);
                }
                else
                {
                    spriteDict.TryGetValue("LowerArm", out candidate);
                }
            }
            else if (limb.name.Contains("UpperLeg"))
            {
                if (limb.name.Contains("Front"))
                {
                    if (!spriteDict.TryGetValue("UpperLegFront", out candidate))
                        spriteDict.TryGetValue("UpperLeg", out candidate);
                }
                else
                {
                    spriteDict.TryGetValue("UpperLeg", out candidate);
                }
            }
            else if (limb.name.Contains("LowerLeg"))
            {
                if (limb.name.Contains("Front"))
                {
                    if (!spriteDict.TryGetValue("LowerLegFront", out candidate))
                        spriteDict.TryGetValue("LowerLeg", out candidate);
                }
                else
                {
                    spriteDict.TryGetValue("LowerLeg", out candidate);
                }
            }
            else if (limb.name.Contains("Foot"))
            {
                spriteDict.TryGetValue("Foot", out candidate);
            }

            return candidate;
        }
    }

    public class ExampleUsageFade : MonoBehaviour
    {
        private void Start()
        {
            Transform head = transform.Find("Head");
            SpriteUtility spriteUtility = head.gameObject.AddComponent<SpriteUtility>();
            spriteUtility.SetSprite("бывп.png");

            float fadeInSpeed = 1f;
            spriteUtility.FadeInSprite(fadeInSpeed);



            SpriteUtility spriteUtilityout = head.gameObject.AddComponent<SpriteUtility>();
            spriteUtilityout.SetSprite("бывп.png");

            float fadeOutSpeed = 1f;
            spriteUtilityout.FadeOutSprite(fadeOutSpeed);

        }
    }

    public class Consc : MonoBehaviour
    {
        public bool isActive = true;

        private PersonBehaviour personBehaviour;

        void Start()
        {







            personBehaviour = GetComponent<PersonBehaviour>();
        }

        void Update()
        {
            if (isActive && personBehaviour != null)
            {
                personBehaviour.Consciousness = 1f;


                personBehaviour.PainLevel = 0f;


                foreach (var limb in personBehaviour.Limbs)
                {
                    limb.HealBone();
                    limb.Person.OxygenLevel = 1f;
                    limb.Person.ShockLevel = 0f;
                    limb.Person.Consciousness = 1f;
                    limb.Person.PainLevel = 0f;
                }
            }
        }

        public void ToggleActivity(bool newState)
        {
            isActive = newState;
        }
    }

    public class BloodParticleController : MonoBehaviour
    {
        public ParticleSystem bloodParticles;

        void Start()
        {
            var emission = bloodParticles.emission;
            emission.rateOverTime = 10;

            var main = bloodParticles.main;
            main.maxParticles = 50;
            main.startLifetime = 1.0f;
            main.startSize = 0.3f;
            main.startColor = new Color(1f, 0f, 0f, 0.5f);
        }
    }

    public class HealthRegenerator : MonoBehaviour
    {
        [Header("Second Life Settings")]
        public bool Immortal = false;
        public bool IsRegenerating = true;
        [Tooltip("Сколько процентов здоровья восстанавливать в секунду (0.01 = 1%)")]
        [Range(0f, 1f)] public float healPercentPerSecond = 0.01f;

        [Header("Regeneration Tuning")]
        [Tooltip("Множитель уменьшения скорости кровотечения за каждый тик регенерации (0 — мгновенная остановка, 1 — без уменьшения)")]
        [Range(0f, 1f)] public float bleedReduceFactor = 0.9f;

        [Tooltip("Задержка перед началом регенерации после получения урона (в секундах)")]
        [Range(0f, 10f)] public float regenerationDelay = 0f;

        [Tooltip("Скорость уменьшения прогресса ожогов, кислоты и гниения (единиц в секунду). Для кислоты/гниения — в 2 раза медленнее")]
        [Range(0f, 1f)] public float regenerationProgress = 0.16f;

        [Tooltip("Фактор уменьшения повреждений кожи (0 — мгновенное восстановление, 1 — без восстановления). 0.5 ≈ уменьшение вдвое за секунду")]
        [Range(0f, 1f)] public float regenerationSkin = 0.5f;

        [Header("Advanced Settings")]
        public bool healBones = true;
        public bool healBurns = true;
        public bool healAcid = true;
        public bool healRot = true;
        public bool healSkinDamage = true;
        public bool stopBleeding = true;
        public bool restoreBlood = true;
        public float bloodRestoreAmount = 0.5f;

        [Header("Damage Reduction")]
        public bool reduceDamage = false;
        public float damageMultiplier = 0.5f;
        public float painMultiplier = 0.5f;

        private PersonBehaviour person;
        private float timeSinceDamage = 0f;
        private float lastHealth = 0f;

        void Start()
        {
            person = GetComponent<PersonBehaviour>();
            if (reduceDamage && person != null)
            {
                foreach (var limb in person.Limbs)
                {
                    limb.ImpactDamageMultiplier *= damageMultiplier;
                    limb.ImpactPainMultiplier *= painMultiplier;
                }
            }
            if (person != null)
            {
                lastHealth = GetTotalHealth();
            }
        }

        void FixedUpdate()
        {
            if (!IsRegenerating || !swithersouls.Health || person == null)
                return;

            if (person.IsAlive() || Immortal)
            {
                float currentHealth = GetTotalHealth();
                if (currentHealth < lastHealth)
                {
                    timeSinceDamage = 0f;
                }
                lastHealth = currentHealth;
                timeSinceDamage += Time.fixedDeltaTime;

                if (timeSinceDamage >= regenerationDelay)
                {
                    Healing();
                }
            }
        }

        private float GetTotalHealth()
        {
            if (person == null) return 0f;
            float total = 0f;
            foreach (var limb in person.Limbs)
                total += limb.Health;
            return total;
        }

        private void Healing()
        {
            person.Consciousness = 100f;
            person.PainLevel = 0f;
            person.AdrenalineLevel = 100f;
            person.Braindead = false;
            person.BrainDamaged = false;
            person.BrainDamagedTime = 0f;
            person.Heartbeat = 120f;
            person.OxygenLevel = 1f;

            foreach (var limb in person.Limbs)
            {
                if (limb.CirculationBehaviour.GetAmountOfBlood() <= 1.2f)
                {
                    if (restoreBlood)
                        limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid(limb.BloodLiquidType), bloodRestoreAmount);
                }

                limb.Numbness = 0f;

                if (stopBleeding)
                {
                    limb.CirculationBehaviour.BleedingRate *= bleedReduceFactor;
                    limb.CirculationBehaviour.InternalBleedingIntensity = 0f;
                    if (limb.CirculationBehaviour.GunshotWoundCount > 0)
                        limb.CirculationBehaviour.GunshotWoundCount -= 1;
                    if (limb.CirculationBehaviour.StabWoundCount > 0)
                        limb.CirculationBehaviour.StabWoundCount -= 1;
                    if (limb.CirculationBehaviour.BleedingRate < 0.01f)
                        limb.CirculationBehaviour.BleedingRate = 0f;
                }

                float healAmount = limb.InitialHealth * healPercentPerSecond * Time.fixedDeltaTime;
                limb.Health = Mathf.Min(limb.Health + healAmount, limb.InitialHealth);

                if (healBones)
                    limb.HealBone();

                if (limb.BruiseCount > 0)
                    limb.BruiseCount -= 1;

                limb.LungsPunctured = false;
                limb.CirculationBehaviour.BloodFlow = 1f;
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;

                if (healBurns)
                {
                    limb.PhysicalBehaviour.BurnProgress -= Time.fixedDeltaTime * regenerationProgress;
                    limb.PhysicalBehaviour.BurnProgress = Mathf.Max(0, limb.PhysicalBehaviour.BurnProgress);
                }

                if (healAcid)
                {
                    limb.SkinMaterialHandler.AcidProgress -= Time.fixedDeltaTime * (regenerationProgress / 2f);
                    limb.SkinMaterialHandler.AcidProgress = Mathf.Max(0, limb.SkinMaterialHandler.AcidProgress);
                }

                if (healRot)
                {
                    limb.SkinMaterialHandler.RottenProgress -= Time.fixedDeltaTime * (regenerationProgress / 2f);
                    limb.SkinMaterialHandler.RottenProgress = Mathf.Max(0, limb.SkinMaterialHandler.RottenProgress);
                }

                if (healSkinDamage)
                {
                    float factor = Mathf.Pow(regenerationSkin, Time.fixedDeltaTime);
                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        limb.SkinMaterialHandler.damagePoints[i].z *= factor;
                    }
                }

                limb.SkinMaterialHandler.Sync();
            }
        }

        public void SetRegeneration(bool enabled)
        {
            IsRegenerating = enabled;
        }
    }

    public class UltimateRegenerator : MonoBehaviour
    {
        private PersonBehaviour person;

        [Header("Main Settings")]
        public bool IsRegenerating = true;
        public bool Immortal = false;
        public float healthHealSpeed = 0.05f;

        [Header("Skin & Bleeding")]
        [Range(0f, 1f)] public float regenerationSkin = 0.9f;
        public bool stopBleeding = true;
        private float bleedStopFactor = 0.94f;

        [Header("Delays")]
        [Tooltip("Задержка перед хилом ожогов (в секундах)")]
        public float burnHealDelay = 2f;
        private float burnTimer = 0f;

        [Header("Advanced Toggles")]
        public bool healBones = false;
        public bool healAcid = false;
        public bool healBurns = true;
        public bool healRot = false;
        public bool restoreBlood = true;

        void Start()
        {
            person = GetComponent<PersonBehaviour>();
        }

        void FixedUpdate()
        {
            if (person == null || !IsRegenerating || !swithersouls.Health) return;

            if (Immortal)
            {
                if (!person.IsAlive()) RevivePerson();

                foreach (var limb in person.Limbs)
                {
                    if (limb.PhysicalBehaviour.OnFire)
                    {
                        limb.PhysicalBehaviour.Extinguish();
                    }

                    if (limb.PhysicalBehaviour.Temperature > 40f || limb.PhysicalBehaviour.Temperature < 10f)
                    {
                        limb.PhysicalBehaviour.Temperature = 20f;
                    }
                }
            }

            if (!person.IsAlive() && !Immortal) return;

            person.Consciousness = 1f;
            person.ShockLevel = 0f;
            person.PainLevel = 0f;
            person.Braindead = false;
            person.BrainDamaged = false;
            person.OxygenLevel = 1f;

            if (person.Heartbeat < 20f) person.Heartbeat = 72f;

            foreach (var limb in person.Limbs)
            {
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                ProcessLimbHealing(limb);
            }
        }

        private void RevivePerson()
        {
            foreach (var limb in person.Limbs)
            {
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                limb.CirculationBehaviour.BleedingRate = 0f;
                limb.CirculationBehaviour.InternalBleedingIntensity = 0f;
            }
        }

        private void ProcessLimbHealing(LimbBehaviour limb)
        {
            if (stopBleeding)
            {
                limb.CirculationBehaviour.InternalBleedingIntensity = 0f;
                limb.CirculationBehaviour.BleedingRate *= bleedStopFactor;

                if (limb.CirculationBehaviour.GunshotWoundCount > 0) limb.CirculationBehaviour.GunshotWoundCount--;
                if (limb.CirculationBehaviour.StabWoundCount > 0) limb.CirculationBehaviour.StabWoundCount--;

                if (limb.CirculationBehaviour.BleedingRate < 0.01f) limb.CirculationBehaviour.BleedingRate = 0f;
            }

            if (limb.Health < limb.InitialHealth && (limb.SkinMaterialHandler.AcidProgress < 0.8f || healAcid))
                limb.Health += healthHealSpeed * limb.InitialHealth * Time.fixedDeltaTime;

            if (restoreBlood && limb.CirculationBehaviour.GetAmountOfBlood() < 1f)
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid(limb.BloodLiquidType), 0.005f);

            limb.Numbness = Mathf.MoveTowards(limb.Numbness, 0, Time.fixedDeltaTime);

            if (healBurns && !limb.PhysicalBehaviour.OnFire && limb.PhysicalBehaviour.BurnProgress > 0)
            {
                burnTimer += Time.fixedDeltaTime;
                if (burnTimer >= burnHealDelay)
                {
                    limb.PhysicalBehaviour.BurnProgress -= Time.fixedDeltaTime * 0.2f;
                }
            }
            else if (limb.PhysicalBehaviour.OnFire)
            {
                burnTimer = 0f;
            }

            if (healBones && limb.Broken) limb.HealBone();
            if (healAcid) limb.SkinMaterialHandler.AcidProgress -= Time.fixedDeltaTime * 0.1f;
            if (healRot) limb.SkinMaterialHandler.RottenProgress -= Time.fixedDeltaTime * 0.1f;

            float skinFactor = Mathf.Pow(regenerationSkin, Time.fixedDeltaTime);
            for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                limb.SkinMaterialHandler.damagePoints[i].z *= skinFactor;

            limb.SkinMaterialHandler.Sync();
        }
    }

    public class NoFear : MonoBehaviour
    {
        public PersonBehaviour person;

        protected void Start()
        {
            person = GetComponent<PersonBehaviour>();
            person.ShockLevel = 0f;
            person.PainLevel = 0f;
            person.AdrenalineLevel = 0f;
        }

        void Update()
        {
            person.ShockLevel = Mathf.Clamp(person.ShockLevel, 0f, 0.5f);
            person.PainLevel = Mathf.Clamp(person.PainLevel, 0f, 0.5f);
        }
    }

    public class tier : MonoBehaviour
    {
        void Start()
        {
            foreach (LimbBehaviour Limbs in GetComponent<PersonBehaviour>().Limbs)
            {
                Limbs.Health *= 10000f;
                Limbs.InitialHealth *= 10000f;
                Limbs.Vitality *= 7f;
                Limbs.BaseStrength *= 7f;
                Limbs.BreakingThreshold *= 10000f;
                Limbs.RegenerationSpeed *= 90f;
                PhysicalBehaviour phys = Limbs.GetComponent<PhysicalBehaviour>();
                if (phys != null)
                {
                    float r_mass = phys.InitialMass * 5;
                    phys.InitialMass = r_mass;
                    phys.TrueInitialMass = r_mass;
                    phys.rigidbody.mass = r_mass;
                }
                phys.Disintegratable = true;
                phys.ChargeBurns = true;
                phys.ConductOverride = true;
                phys.ForceNoCharge = true;

            }
        }
    }

    public class particletoobj : MonoBehaviour
    {
        public GameObject objectforsetting;

        public void Update()
        {

            transform.position = objectforsetting.transform.position;

        }

    }

    public class ifdeltodel : MonoBehaviour
    {
        public GameObject deleteobject;
        public bool despawnparticlesiftheyareeventherelol = false;

        public void OnDestroy()
        {
            deleteobject.AddComponent<destroyparticle>().despawnparticles = despawnparticlesiftheyareeventherelol;
        }

    }

    public class destroyparticle : MonoBehaviour
    {
        public bool despawnparticles = false;

        public void Start()
        {
            StartCoroutine(delete());
        }

        private IEnumerator delete()
        {

            if (despawnparticles == true)
            {
                gameObject.GetComponent<ParticleSystem>().Stop();

                yield return new WaitForSeconds(1f);
            }

            Destroy(gameObject);
            yield return new WaitForSeconds(0f);
        }

    }

    public class BulletProof : MonoBehaviour
    {
        private LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();

            if (limb == null) return;

            limb.PhysicalBehaviour.BulletPenetration = false;
            limb.PhysicalBehaviour.Properties.ShotImpact = null;
            limb.PhysicalBehaviour.Properties.BulletSpeedAbsorptionPower = 0f;

            limb.ShotDamageMultiplier = 0f;
        }

        protected void Update()
        {
            if (limb == null) return;

            limb.ShotDamageMultiplier = 0f;

            if (limb.Person != null)
            {
                limb.Person.Braindead = false;
                limb.Person.BrainDamaged = false;
                limb.Person.ShockLevel = 0f;
                limb.Person.PainLevel = 0f;
            }

            if (limb.CirculationBehaviour != null)
            {
                limb.CirculationBehaviour.IsPump = true;
                limb.CirculationBehaviour.GunshotWoundCount = 0;
                limb.CirculationBehaviour.BleedingRate = 0f;
            }
        }
    }

    public class AddForBloodThing : MonoBehaviour
    {
        private LimbBehaviour limb;
        private bool conscious = true;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }

        protected void Update()
        {
            limb.CirculationBehaviour.IsPump = true;
            limb.CirculationBehaviour.GunshotWoundCount = 0;
            limb.CirculationBehaviour.HealBleeding();

            limb.Person.ShockLevel = 0f;
            limb.Person.PainLevel = 0f;
        }
    }

    public class dead : MonoBehaviour
    {
        private PersonBehaviour person;
        private float timer = 0f;
        private const float interval = 0.1f;
        private bool wasAlive = true;

        void Start()
        {
            person = GetComponent<PersonBehaviour>();
        }

        void Update()
        {
            bool headAlive = person.Limbs[0] != null && person.Limbs[0].IsConsideredAlive;
            bool upperBodyAlive = person.Limbs[1] != null && person.Limbs[1].IsConsideredAlive;

            if (!headAlive || !upperBodyAlive)
            {
                if (wasAlive)
                {
                    DisableLimbAwakening();
                    wasAlive = false;
                }

                timer += Time.deltaTime;
                if (timer >= interval)
                {
                    float damage = person.Limbs[0].InitialHealth * 0.01f;
                    foreach (LimbBehaviour limb in person.Limbs)
                    {
                        if (limb != null)
                            limb.Health -= damage;
                    }
                    timer = 0f;
                }
            }
            else
            {
                if (!wasAlive)
                {
                    EnableLimbAwakening();
                    wasAlive = true;
                }
                timer = 0f;
            }
        }

        private void DisableLimbAwakening()
        {
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb == null) continue;
                var awakening = limb.GetComponent<LimbAwakening>();
                if (awakening != null) awakening.enabled = false;
            }
        }

        private void EnableLimbAwakening()
        {
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb == null) continue;
                var awakening = limb.GetComponent<LimbAwakening>();
                if (awakening != null) awakening.enabled = true;
            }
        }
    }

    public class LimbAwakening : MonoBehaviour
    {
        private LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }

        protected void Update()
        {
            if (limb.IsConsideredAlive)
            {
                limb.Person.Heartbeat = 60f;
                limb.Person.BrainDamaged = false;
            }
        }
    }

    public class Immortal : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }

        protected void Update()
        {
            limb = GetComponent<LimbBehaviour>();
            limb.HealBone();
            limb.CirculationBehaviour.HealBleeding();
            limb.PhysicalBehaviour.BurnProgress = 0f;
            limb.SkinMaterialHandler.AcidProgress = 0f;
            limb.SkinMaterialHandler.RottenProgress = 0f;
            limb.InitialHealth = float.MaxValue;
            limb.Health = float.PositiveInfinity;
            limb.RegenerationSpeed = float.PositiveInfinity;
            limb.PhysicalBehaviour.ReflectsLasers = true;
            limb.IsLethalToBreak = false;
            limb.Numbness = float.NegativeInfinity;
            limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), float.PositiveInfinity);
            limb.CirculationBehaviour.ForceSetAllLiquid(float.PositiveInfinity);
            limb.ExplodeLiquidAmount = float.PositiveInfinity;
            limb.Person.ShockLevel = 0f;
            limb.Person.PainLevel = 0f;
            limb.GetComponent<LimbBehaviour>().Frozen = false;
            limb.BreakingThreshold = float.PositiveInfinity;
            limb.ImmuneToDamage = true;
            limb.CirculationBehaviour.ImmuneToDamage = true;
            limb.IsDismembered = false;
            limb.PhysicalBehaviour.Charge = 0f;
            limb.Person.AdrenalineLevel = float.PositiveInfinity;
            limb.BruiseCount = (ushort)0;
            limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
            limb.CirculationBehaviour.StabWoundCount = (ushort)0;
            limb.BloodDecal = null;
            limb.Person.BrainDamaged = false;
            limb.Person.Braindead = false;
            limb.LungsPunctured = false;
            limb.PhysicalBehaviour.Disintegratable = false;
            limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            limb.PhysicalBehaviour.Deletable = false;
            limb.PhysicalBehaviour.Resizable = true;
            limb.PhysicalBehaviour.ChargeBurns = false;
            limb.Person.Consciousness = float.PositiveInfinity;
            limb.Person.OxygenLevel = float.PositiveInfinity;
            limb.PhysicalBehaviour.SimulateTemperature = false;
            limb.CirculationBehaviour.IsPump = true;
            limb.DoStumble = false;
            limb.PhysicalBehaviour.Temperature = 37f;
            limb.PhysicalBehaviour.Properties.Flammability = 0f;
            limb.PhysicalBehaviour.Properties.ShotImpact = null;
            limb.gameObject.GetComponent<PhysicalBehaviour>().Temperature = 37f;
            Component[] components = limb.gameObject.GetComponents(typeof(Component));
        }
    }

    public class Undeath : MonoBehaviour
    {
        Coroutine coroutine0;
        public LimbBehaviour limb;
        public bool CanRegen = true;
        public bool CanResurect = true;
        public bool isOnFire = false;
        public float RegenSpeed = 0;
        float deltaTime = Time.deltaTime;
        readonly float Max = Mathf.Infinity;

        public void Awake()
        {
            limb = gameObject.GetComponent<LimbBehaviour>();
        }

        public void Start()
        {
            limb = GetComponent<LimbBehaviour>();
            coroutine0 = limb.StartCoroutine(BaseHeal(limb));
            limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            limb.CirculationBehaviour.IsDisconnected = false;
            limb.PhysicalBehaviour.Disintegratable = false;
            limb.IsDismembered = false;
            limb.IsLethalToBreak = false;
            limb.Joint.breakForce += deltaTime * Max;
            limb.Joint.breakTorque += deltaTime * Max;
            limb.BreakingThreshold += deltaTime * Max;
            limb.ExplodeLiquidAmount += deltaTime * Max;
            limb.Broken = false;
            limb.CirculationBehaviour.IsPump = true;
        }

        public void FixedUpdate()
        {
            if (!CanRegen)
            {
                StopCoroutine(BurnDamageHeal(limb));
                StopCoroutine(BulletHoleDamageHeal(limb));
                StopCoroutine(DamagePointHeal(limb));
                StopCoroutine(RotDamageHea(limb));
                StopCoroutine(AcidDamageHeal(limb));
                CanRegen = true;
            }
            limb.CirculationBehaviour.IsPump = true;
            limb.CirculationBehaviour.IsDisconnected = false;
            limb.PhysicalBehaviour.Disintegratable = false;
            limb.gameObject.GetComponent<PhysicalBehaviour>().Disintegratable = false;
            limb.BreakingThreshold += deltaTime * Max;
            limb.ExplodeLiquidAmount += deltaTime * Max;
            limb.IsDismembered = false;
            limb.IsLethalToBreak = false;
            limb.Joint.breakForce += deltaTime * Max;
            limb.Joint.breakTorque += deltaTime * Max;
            limb.Person.Consciousness += (deltaTime * limb.RegenerationSpeed) / 15;
            if (limb.Health < limb.InitialHealth)
            {
                limb.Health += 1f * 50 * Time.deltaTime;
            }
            ;
        }

        Coroutine coroutine1;
        Coroutine coroutine2;
        Coroutine coroutine3;
        Coroutine coroutine4;
        Coroutine coroutine5;


        private IEnumerator BaseHeal(LimbBehaviour limb)
        {
            if (CanResurect == true)
            {
                while (CanRegen == true)
                {
                    if ((limb.Person.Consciousness < 0.8) || (limb.LungsPunctured == true))
                    {
                        RegenSpeed += 5;
                    }
                    else if ((limb.Person.Consciousness >= 0.8) || (limb.LungsPunctured == false))
                    {
                        RegenSpeed += 3;
                    }
                    limb.HealBone();
                    if (limb.LungsPunctured == true)
                    {
                        limb.LungsPunctured = false;
                    }
                    if ((limb.HasBrain) && (limb.Person.BrainDamaged == true))
                    {
                        limb.Person.BrainDamaged = false;
                    }
                    if ((limb.HasBrain) && (limb.Person.Braindead == true))
                    {
                        limb.Person.Braindead = false;
                    }
                    limb.CirculationBehaviour.HealBleeding();
                    limb.Numbness = 0f;
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.CirculationBehaviour.BloodFlow += (deltaTime * limb.RegenerationSpeed) / 3;
                    if (limb.CirculationBehaviour.BloodFlow > 1f)
                    {
                        limb.CirculationBehaviour.BloodFlow = 1f;
                    }
                    if (limb.CirculationBehaviour.BloodAmount >= 1f)
                    {
                        limb.CirculationBehaviour.BloodAmount = 1f;
                    }
                    if (limb.CirculationBehaviour.BloodAmount < 1f)
                    {
                        limb.CirculationBehaviour.BloodAmount += (deltaTime * limb.RegenerationSpeed) / 3;
                    }
                    limb.BruiseCount = (ushort)0;
                    double num = (double)limb.CirculationBehaviour.AddLiquid(limb.GetOriginalBloodType(), Mathf.Max(0.0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                    limb.CirculationBehaviour.GunshotWoundCount = (ushort)0;
                    limb.CirculationBehaviour.StabWoundCount = (ushort)0;
                    limb.PhysicalBehaviour.Extinguish();
                    coroutine1 = StartCoroutine(BurnDamageHeal(limb));
                    coroutine2 = StartCoroutine(BulletHoleDamageHeal(limb));
                    coroutine3 = StartCoroutine(DamagePointHeal(limb));
                    coroutine4 = StartCoroutine(RotDamageHea(limb));
                    coroutine5 = StartCoroutine(AcidDamageHeal(limb));
                    CanRegen = false;
                    yield return new WaitForSeconds(RegenSpeed);
                }
            }
        }

        private IEnumerator DamagePointHeal(LimbBehaviour limb)
        {
            while ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.damagePoints).Min<Vector4>((Func<Vector4, float>)(c => c.z)) < 50.0)
            {
                for (int index = 0; index < limb.SkinMaterialHandler.damagePoints.Length; ++index)
                    limb.SkinMaterialHandler.damagePoints[index].z -= Time.deltaTime * 0.014f;
                limb.SkinMaterialHandler.Sync();
                yield return (object)new WaitForEndOfFrame();
            }
        }

        private IEnumerator BurnDamageHeal(LimbBehaviour limb)
        {
            limb.PhysicalBehaviour.Temperature = limb.BodyTemperature;
            while (limb.PhysicalBehaviour.BurnProgress > 0.02f)
            {
                limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.008f;
                yield return new WaitForEndOfFrame();
            }
            limb.PhysicalBehaviour.BurnProgress = 0f;
        }

        private IEnumerator AcidDamageHeal(LimbBehaviour limb)
        {
            while (limb.SkinMaterialHandler.AcidProgress > 0.02f)
            {
                limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.015f;
                yield return new WaitForEndOfFrame();
            }
            limb.SkinMaterialHandler.AcidProgress = 0f;
        }

        private IEnumerator RotDamageHea(LimbBehaviour limb)
        {
            while (limb.SkinMaterialHandler.RottenProgress > 0.02f)
            {
                limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.015f;
                yield return new WaitForEndOfFrame();
            }
            limb.SkinMaterialHandler.RottenProgress = 0f;
        }


        private IEnumerator BulletHoleDamageHeal(LimbBehaviour limb)
        {
            float factor = Mathf.Pow(0.5f, Time.deltaTime);
            while ((double)((IEnumerable<Vector4>)limb.SkinMaterialHandler.bulletHolePoints).Min<Vector4>((Func<Vector4, float>)(c => c.z)) < 50.0)
            {
                for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                {
                    Vector4[] damagePoints = limb.SkinMaterialHandler.damagePoints;
                    int num = i;
                    damagePoints[num].z = damagePoints[num].z * factor;
                }
                limb.SkinMaterialHandler.Sync();
                yield return new WaitForEndOfFrame();
            }
        }
    }

    public class BulletProff : MonoBehaviour
    {
        public void Awake()
        {
            gameObject.GetComponent<PhysicalBehaviour>().BulletPenetration = false;
            gameObject.GetComponent<LimbBehaviour>().ImmuneToDamage = true;
            gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.ImmuneToDamage = true;
            gameObject.GetComponent<PhysicalBehaviour>().Properties.ShotImpact = null;
        }

        public void Stabbed()
        {
            float CurrentHealth = gameObject.GetComponent<LimbBehaviour>().Health;

            gameObject.GetComponent<LimbBehaviour>().Health = CurrentHealth / 2;
            gameObject.GetComponent<LimbBehaviour>().Health -= (CurrentHealth * 0.005f) * UnityEngine.Random.Range(1f, 10f);

            if (gameObject.GetComponent<LimbBehaviour>().name == "Head")
            {
                gameObject.GetComponent<LimbBehaviour>().Person.Braindead = true;
            }

            else if (gameObject.GetComponent<LimbBehaviour>().name == "UpperBody")
            {
                gameObject.GetComponent<LimbBehaviour>().LungsPunctured = true;
            }
        }
    }

    public class ElectroProff : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            limb.GetComponent<PhysicalBehaviour>().ChargeBurns = false;
            limb.GetComponent<PhysicalBehaviour>().ConductOverride = false;
            limb.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
            limb.GetComponent<PhysicalBehaviour>().ForceNoChargeParticles = true;
            limb.GetComponent<PhysicalBehaviour>().Properties.Conducting = false;
            limb.PhysicalBehaviour.Charge = 0f;
            limb.PhysicalBehaviour.ChargeBurns = false;
        }
    }

    public class AcidProff : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            limb.SkinMaterialHandler.AcidProgress = 0f;
        }
    }

    public class RottProff : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            limb.SkinMaterialHandler.RottenProgress = 0f;
        }
    }

    public class SuperHeart : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Update()
        {
            limb = GetComponent<LimbBehaviour>();

            limb.CirculationBehaviour.IsPump = true;
        }
    }

    public class WakeUp : MonoBehaviour
    {
        public bool conscious = true;

        public void Update()
        {

            if (conscious == true)
            {
                gameObject.GetComponent<LimbBehaviour>().Numbness = float.NegativeInfinity;
                gameObject.GetComponent<LimbBehaviour>().Person.BrainDamaged = false;
                gameObject.GetComponent<LimbBehaviour>().Person.Consciousness = 1f;
                gameObject.GetComponent<LimbBehaviour>().CirculationBehaviour.HealBleeding();
            }
        }
    }

    public class SkinDamageImmunity : MonoBehaviour
    {
        public LimbBehaviour limb;
        public bool Blow = true;
        public bool Active = true;

        public void Awake()
        {
            limb = gameObject.GetComponent<LimbBehaviour>();

            limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("ESkinDamage", (Func<string>)(() => !this.Blow ? "Disable Skin Damage" : "Enable Skin Damage"), "Toggle Skin Damage",
            () =>
            {
                if (Blow == true)
                {
                    Active = true;
                }
                else
                {
                    Active = false;
                }

                if (Active == true)
                {
                    Blow = false;
                }
                else
                {
                    Blow = true;
                }
            }));
        }

        public void Update()
        {
            limb = gameObject.GetComponent<LimbBehaviour>();

            if (Active == true)
            {
                foreach (var Limbs in limb.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                {
                    Limbs.SkinMaterialHandler.ClearAllDamage();
                }
            }

            else
            {
            }
        }
    }

    public class Undeletable : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }

        public void Awake()
        {
            CreateContextMenuOptions();
        }

        private void CreateContextMenuOptions()
        {
            var cont = this.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons;

            cont.Add(new ContextMenuButton("Delete", "Delete", "Delete", () =>
            {
                Destroy(this.GetComponent<PhysicalBehaviour>().transform.root.gameObject);
            }));
        }

        protected void Update()
        {
            limb.PhysicalBehaviour.Disintegratable = false;
            limb.PhysicalBehaviour.Deletable = false;
        }
    }

    public class Unbreakable : MonoBehaviour
    {
        public LimbBehaviour limb;

        protected void Start()
        {
            limb = GetComponent<LimbBehaviour>();
        }
        protected void Update()
        {
            limb.HealBone();
            limb.IsLethalToBreak = false;
            limb.IsDismembered = false;
        }
    }

    public class AntiFreezeBehaviour : MonoBehaviour
    {
        public void Update()
        {
            if (this.gameObject.GetComponent<FreezeBehaviour>())
            {
                Destroy(this.gameObject.GetComponent<FreezeBehaviour>());
            }
        }
    }

    public class VenomProff : MonoBehaviour
    {
    }

    public class ExistIf : MonoBehaviour
    {
        public UnityEngine.Object obj;
        private void Update()
        {
            if (!obj)
            {
                Destroy(this.gameObject);
            }
        }
    }

    [DisallowMultipleComponent]
    public class DamageMessageInterceptor : MonoBehaviour,
        Messages.IShot, Messages.IExitShot, Messages.IDamage,
        Messages.IStabbed, Messages.ISlice
    {
        [HideInInspector] public DamageLimbBehaviour Target;

        public void Shot(Shot shot) { if (Target != null) Target.HandleShot(shot); }
        public void ExitShot(Shot shot) { if (Target != null) Target.HandleExitShot(shot); }
        public void Damage(float damage) { if (Target != null) Target.HandleDamage(damage); }
        public void Stabbed(Stabbing s) { if (Target != null) Target.Stabbed(s); }
        public void Slice() { if (Target != null) Target.Slice(); }
    }

    [System.Serializable]
    public struct DamageSettingsParams
    {
        public float threshold;
        public float multiplier;
        public float crushThreshold;
        public float numbness;
        public float vitalMultiplier;
        public float bluntMultiplier;

        public static DamageSettingsParams Default => new DamageSettingsParams
        {
            threshold = 0f,
            multiplier = 1f,
            crushThreshold = 150f,
            numbness = 0.5f,
            vitalMultiplier = 7f,
            bluntMultiplier = 4f,
        };
    }

    [System.Serializable]
    public class GlobalDamageSettings
    {
        public DamageSettingsParams Shot = DamageSettingsParams.Default;
        public DamageSettingsParams ExitShot = DamageSettingsParams.Default;
        public DamageSettingsParams Damage = DamageSettingsParams.Default;
        public DamageSettingsParams Stabbed = DamageSettingsParams.Default;

        public static GlobalDamageSettings Human()
        {
            var s = new GlobalDamageSettings();
            s.ExitShot.multiplier = 0.8f;
            s.Stabbed.vitalMultiplier = 2f;
            return s;
        }

        public static GlobalDamageSettings Uniform(DamageSettingsParams p)
        {
            return new GlobalDamageSettings
            {
                Shot = p,
                ExitShot = p,
                Damage = p,
                Stabbed = p,
            };
        }
    }

    public class DamageController : MonoBehaviour
    {
        public PersonBehaviour Person;
        public GlobalDamageSettings Settings = GlobalDamageSettings.Human();

        public static readonly Dictionary<Transform, DamageLimbBehaviour> Registry
            = new Dictionary<Transform, DamageLimbBehaviour>();

        void Awake()
        {
            if (Person == null)
                Person = GetComponent<PersonBehaviour>();

            if (Person == null)
            {
                Debug.LogError("DamageController: PersonBehaviour not found!");
                enabled = false;
            }
        }

        void Start()
        {
            foreach (var limb in Person.Limbs)
            {
                if (limb == null) continue;

                var interceptor = Utils.GetOrAddComponent<DamageMessageInterceptor>(limb.gameObject);

                var dlb = Utils.GetOrAddComponent<DamageLimbBehaviour>(limb.gameObject);
                dlb.Controller = this;

                interceptor.Target = dlb;
            }
        }

        public void ApplySettings(GlobalDamageSettings s) => Settings = s;

        void OnDestroy()
        {
            if (Person == null) return;
            foreach (var limb in Person.Limbs)
                if (limb != null) Registry.Remove(limb.transform);
        }
    }

    [DisallowMultipleComponent]
    public class DamageLimbBehaviour : MonoBehaviour
    {
        [HideInInspector] public DamageController Controller;

        private LimbBehaviour limb;
        private PersonBehaviour person;
        private float shotHeat;

        private GlobalDamageSettings S =>
            Controller != null ? Controller.Settings : GlobalDamageSettings.Human();


        void Start()
        {
            limb = GetComponent<LimbBehaviour>();
            person = limb?.Person;

            if (limb == null || Controller == null)
            {
                Debug.LogWarning($"DamageLimbBehaviour on {gameObject.name}: не готов.");
                return;
            }

            DamageController.Registry[transform] = this;
            limb.ImmuneToDamage = true;
            limb.CirculationBehaviour.ImmuneToDamage = true;
            limb.ImpactPainMultiplier = 0f;
            limb.ImpactDamageMultiplier = 0f;
            limb.ShotDamageMultiplier = 0f;
            limb.IsAndroid = true;

            limb.BaseStrength /= 3f;
        }

        void OnDestroy() => DamageController.Registry.Remove(transform);


        private bool IsReady() => limb != null && person != null && Controller != null;

        private float MassRatio()
        {
            if (limb?.PhysicalBehaviour == null || limb.PhysicalBehaviour.TrueInitialMass <= 0f)
                return 1f;
            return limb.PhysicalBehaviour.rigidbody.mass / limb.PhysicalBehaviour.TrueInitialMass;
        }


        public void HandleShot(Shot shot)
        {
            ProcessShot(shot, S.Shot);
        }

        public void HandleExitShot(Shot shot)
        {
            ProcessShot(shot, S.ExitShot);
        }


        public void HandleDamage(float damage)
        {
            if (!IsReady()) return;

            float compensation = damage * (1f - S.Damage.multiplier);
            limb.Health += compensation;

            if (damage * S.Damage.multiplier <= 0f) return;

            if (UserPreferenceManager.Current.StopAnimationOnDamage
                && !limb.IsZombie
                && damage * S.Damage.multiplier > S.Damage.threshold
                && limb.NodeBehaviour != null
                && limb.NodeBehaviour.IsConnectedToRoot)
            {
                person.OverridePoseIndex = -1;
            }

            if (limb.Health <= 0f && limb.CirculationBehaviour != null)
                limb.CirculationBehaviour.IsPump = false;
        }


        private void ProcessShot(Shot shot, DamageSettingsParams cfg)
        {
            if (!IsReady()) return;

            float dmg = shot.damage / MassRatio()
                        * UserPreferenceManager.Current.FragilityMultiplier
                        * cfg.multiplier;

            if (dmg <= cfg.threshold) return;

            shotHeat += dmg > 100f
                ? Mathf.Clamp(dmg * 0.005f, 0f, 2f)
                : dmg * 0.001f;

            if (limb.HasLungs && UnityEngine.Random.value > 0.9f)
                limb.LungsPunctured = true;

            bool vitalHit = limb.IsWorldPointInVitalPart(shot.point) && UnityEngine.Random.value > 0.05f;
            float effective = (vitalHit ? cfg.vitalMultiplier : cfg.bluntMultiplier * 0.025f) * dmg;

            SpawnImpactFx(shot.point, shot.normal, effective);
            NumbnessToConnected(cfg.numbness * Mathf.Clamp01(dmg / 10f));
            PersonReaction(effective, vitalHit, shot.normal, shot);
            TryCrushOrSlice(shot, dmg, cfg);
            ApplyLimbDamage(effective, vitalHit, cfg);

            limb.SkinMaterialHandler?.AddDamagePoint(
                DamageType.Bullet, shot.point, Mathf.Max(10f, dmg * 0.1f));
        }


        private ContactPoint2D[] contactBuffer = new ContactPoint2D[8];

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!IsReady() || limb == null) return;

            int contacts = collision.GetContacts(contactBuffer);
            float impulse = Utils.GetAverageImpulseRemoveOutliers(contactBuffer, contacts)
                              / MassRatio()
                              * UserPreferenceManager.Current.FragilityMultiplier
                              * 0.8f
                              * S.Damage.multiplier;

            Vector2 normal = contactBuffer[0].normal;
            Vector2 point = contactBuffer[0].point;

            PhysicalBehaviour phys;
            if (Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(
                    collision.transform, out phys)
                && phys.SimulateTemperature && phys.Temperature >= 70f)
            {
                limb.Health -= phys.Temperature / 140f * S.Damage.multiplier;
                limb.SkinMaterialHandler?.AddDamagePoint(
                    DamageType.Burn, point, phys.Temperature * 0.01f);

                if (limb.NodeBehaviour != null
                    && limb.NodeBehaviour.IsConnectedToRoot
                    && !limb.IsParalysed)
                    person.AddPain(1f);

                limb.Wince(150f);

                if (phys.Temperature >= 100f && limb.CirculationBehaviour != null)
                    limb.CirculationBehaviour.HealBleeding();
            }

            if (limb.HasBrain && impulse > 0.6f
                && UnityEngine.Random.value > 0.8f && limb.CirculationBehaviour != null)
                limb.CirculationBehaviour.InternalBleedingIntensity += impulse;

            if (impulse < 2f) return;

            limb.BruiseCount++;
            PropagateImpact(impulse, normal, point, 0, limb);

            if (limb.CirculationBehaviour != null
                && limb.CirculationBehaviour.GetAmountOfBlood() >= 0.2f)
            {
                if (UnityEngine.Random.value > 0.8f)
                    limb.CirculationBehaviour.Cut(point, normal);

                if (impulse >= 3f || limb.Health <= limb.InitialHealth * 0.2f)
                {
                    limb.PhysicalBehaviour.CreateImpactEffect(
                        point, normal, Mathf.Clamp(impulse / 4f, 1f, 2f));
                    collision.gameObject.SendMessage("Decal",
                        new DecalInstruction(limb.BloodDecal, point,
                            limb.CirculationBehaviour.GetComputedColor(
                                limb.GetOriginalBloodType().Color)),
                        SendMessageOptions.DontRequireReceiver);
                }
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!IsReady()) return;

            int contacts = collision.GetContacts(contactBuffer);
            float massRatio = MassRatio();
            var cfg = S.Damage;

            ContactPoint2D fc = Utils.GetFirstValidContact(contactBuffer, contacts);

            if (collision.relativeVelocity.sqrMagnitude
                * UserPreferenceManager.Current.FragilityMultiplier
                / massRatio
                > limb.FrictionBurnWoundMinSpeedSqrd)
            {
                limb.Health -= 1 * S.Damage.multiplier;
                limb.SkinMaterialHandler?.AddDamagePoint(DamageType.Burn, fc.point, 2f);
            }

            float raw = Utils.GetMinImpulse(contactBuffer, contacts)
                        * UserPreferenceManager.Current.CrushForceMultiplier
                        / massRatio
                        * UserPreferenceManager.Current.FragilityMultiplier;

            float threshold = Mathf.Max(10f, limb.BreakingThreshold)
                              * Mathf.Lerp((float)Physics2D.positionIterations / 16f, 1f, 0.2f)
                              * (cfg.crushThreshold / 150f);

            if (UserPreferenceManager.Current.LimbCrushing && raw >= threshold)
            {
                if (limb.CirculationBehaviour != null)
                    collision.gameObject.SendMessage("Decal",
                        new DecalInstruction(limb.BloodDecal, limb.transform.position,
                            limb.CirculationBehaviour.GetComputedColor(
                                limb.GetOriginalBloodType().Color)),
                        SendMessageOptions.DontRequireReceiver);
                limb.Crush();
            }
        }


        private void PropagateImpact(float impulse, Vector2 dir, Vector2 pos,
                                      int iter, LimbBehaviour origin)
        {
            if (!IsReady()) return;

            ActOnImpact(impulse, pos);

            if (iter >= 8 || limb.ConnectedLimbs == null) return;

            for (int i = 0; i < limb.ConnectedLimbs.Count; i++)
            {
                LimbBehaviour next = limb.ConnectedLimbs[i];
                if (next == null || next == origin) continue;

                float dot = Vector2.Dot(
                    (limb.transform.position - next.transform.position).normalized, dir);

                if (dot > 0f)
                {
                    DamageLimbBehaviour dlb;
                    if (DamageController.Registry.TryGetValue(next.transform, out dlb))
                        dlb.PropagateImpact(dot * impulse * 0.9f, dir, pos, iter + 1, limb);
                }
            }
        }

        private void ActOnImpact(float impulse, Vector2 pos)
        {
            if (!IsReady()) return;

            var cfg = S.Damage;

            float breakThreshold = limb.BreakingThreshold * MassRatio();

            if (impulse > breakThreshold && UnityEngine.Random.value > 0.2f)
                limb.BreakBone();

            float vitality = Mathf.Max(1f, limb.Vitality);
            if (impulse > breakThreshold * 0.5f / vitality
                && UnityEngine.Random.value > 0.8f / vitality
                && limb.CirculationBehaviour != null)
                limb.CirculationBehaviour.InternalBleedingIntensity +=
                    Mathf.Clamp(impulse * vitality, 0f, 1f);

            if (UserPreferenceManager.Current.BrainDamage
                && limb.HasBrain && UnityEngine.Random.value > 0.991f && impulse > 4f)
                person.BrainDamaged = true;
            else
            {
                float impactDmg = impulse * impulse * impulse * 2.8f * cfg.multiplier;
                limb.Health -= impactDmg;
            }

            limb.SkinMaterialHandler?.AddDamagePoint(
                DamageType.Blunt, pos, impulse * cfg.bluntMultiplier);

            float shock = impulse * (limb.Vitality + 1f) * 0.25f;

            if (!person.BrainDamaged && limb.HasBrain
                && shock > 1f && UnityEngine.Random.value > 0.5f)
                person.Consciousness *= UnityEngine.Random.value * 0.8f;

            if (limb.NodeBehaviour != null
                && limb.NodeBehaviour.IsConnectedToRoot
                && shock > 0.2f && !limb.IsZombie)
                person.ShockLevel += shock * 0.04f;
        }


        public void Stabbed(Stabbing stab)
        {
            if (!IsReady()) return;

            var cfg = S.Stabbed;
            float dmg = limb.Health * 0.5f
                             * (limb.IsZombie ? 0.1f : 1f)
                             * UserPreferenceManager.Current.FragilityMultiplier
                             * cfg.multiplier;
            bool vitalHit = limb.IsWorldPointInVitalPart(stab.point) && UnityEngine.Random.value > 0.05f;

            if (limb.CirculationBehaviour != null
                && limb.CirculationBehaviour.GetAmountOfBlood() > 0.2f)
                stab.stabber.SendMessage("Decal",
                    new DecalInstruction(limb.BloodDecal, stab.point,
                        limb.CirculationBehaviour.GetComputedColor(
                            limb.GetOriginalBloodType().Color)),
                    SendMessageOptions.DontRequireReceiver);

            if (limb.HasLungs && UnityEngine.Random.value > 0.9f)
                limb.LungsPunctured = true;

            limb.Damage(dmg * (vitalHit ? 2f : 1f) * S.Stabbed.multiplier);

            if (vitalHit && !limb.IsZombie && limb.CirculationBehaviour != null)
                limb.CirculationBehaviour.InternalBleedingIntensity += 5f * UnityEngine.Random.value;

            limb.Wince(165f);

            if (!limb.IsZombie && limb.NodeBehaviour.IsConnectedToRoot)
                person.ShockLevel += UnityEngine.Random.value;

            limb.Numbness = 1f;
            person.AdrenalineLevel += 1f;

            if (limb.HasBrain && vitalHit && (!limb.IsZombie || !(UnityEngine.Random.value > 0.5f)))
            {
                person.AddPain(90f);
                if (limb.CirculationBehaviour != null)
                    limb.CirculationBehaviour.InternalBleedingIntensity += 5f * UnityEngine.Random.value;
                limb.Health = 0f;
                if (UnityEngine.Random.value > 0.25f)
                    person.Consciousness = 0f;
            }
        }


        public void Slice()
        {
            if (!IsReady()) return;

            if (UserPreferenceManager.Current.StopAnimationOnDamage
                && limb.NodeBehaviour.IsConnectedToRoot)
                person.OverridePoseIndex = -1;

            person.AdrenalineLevel += 1f;

            if (limb.HasJoint)
            {
                limb.RegenerationSpeed = 0f;
                limb.Health = 0f;
                limb.BreakingThreshold = 0f;

                if (limb.CirculationBehaviour != null)
                    limb.CirculationBehaviour.InternalBleedingIntensity += 1f;
            }
        }


        private IEnumerator CrushNextFrame()
        {
            limb.SkinMaterialHandler?.AddDamagePoint(
                DamageType.Dismemberment, transform.position, 15f);
            yield return new WaitForEndOfFrame();
            yield return new WaitForFixedUpdate();
            limb.ImmuneToDamage = false;
            limb.Crush();
            yield return new WaitForEndOfFrame();
            limb.ImmuneToDamage = true;
        }


        private void SpawnImpactFx(Vector3 point, Vector3 normal, float effective)
        {
            if (UserPreferenceManager.Current.GorelessMode
                || !UserPreferenceManager.Current.ChunkyShotParticles) return;
            if (person?.PoolableImpactEffect == null) return;
            if (limb.PhysicalBehaviour.BurnProgress >= 0.6f
                || limb.SkinMaterialHandler.AcidProgress >= 0.7f) return;
            if (effective <= person.ImpactEffectShotDamageThreshold
                || UnityEngine.Random.value <= 0.8f) return;

            var fx = PoolGenerator.Instance.RequestPrefab(person.PoolableImpactEffect, point);
            if (fx != null) fx.transform.right = normal;
        }

        private void NumbnessToConnected(float amount)
        {
            if (limb?.ConnectedLimbs == null) return;
            foreach (var c in limb.ConnectedLimbs)
                if (c != null) c.Numbness += amount;
        }

        private void PersonReaction(float effective, bool vitalHit,
                                     Vector3 normal, Shot shot)
        {
            if (limb.NodeBehaviour == null || !limb.NodeBehaviour.IsConnectedToRoot) return;

            person.AdrenalineLevel += UnityEngine.Random.value;
            person.Consciousness -= UnityEngine.Random.Range(0.02f, 0.1f);

            if (!limb.IsZombie)
            {
                person.ShockLevel += effective * UnityEngine.Random.value * 0.0025f;
                person.Wince(300f);
                limb.Numbness = 1f;

                if (UnityEngine.Random.value * limb.Vitality > 0.5f
                    && UnityEngine.Random.value > 0.6f && !limb.IsParalysed)
                    person.AddPain(UnityEngine.Random.value * 2f);

                if (effective > 2f * UnityEngine.Random.value)
                    person.DesiredWalkingDirection +=
                        (normal.x > 0f == person.transform.localScale.x > 0f ? -1 : 1)
                        * UnityEngine.Random.value * 3f;

                person.SendMessage("Shot", shot, SendMessageOptions.DontRequireReceiver);
            }
        }

        private void TryCrushOrSlice(Shot shot, float dmg, DamageSettingsParams cfg)
        {
            if (limb.Health > 0f) return;

            bool canCrush = shot.CanCrush && UserPreferenceManager.Current.LimbCrushing;
            float crushChance = dmg / (dmg + cfg.crushThreshold * 3f);
            float heatChance = shotHeat / (shotHeat + cfg.crushThreshold * 2f);

            if (canCrush && UnityEngine.Random.value < crushChance)
                TriggerCrush();
            else if (shotHeat > 20f && UnityEngine.Random.value < heatChance)
            {
                if (limb.HasJoint && UnityEngine.Random.value > 0.8f)
                    Slice();
                else if (canCrush)
                    TriggerCrush();
            }
        }

        private void TriggerCrush()
        {
            if (UserPreferenceManager.Current.StopAnimationOnDamage)
                person.OverridePoseIndex = -1;
            StartCoroutine(CrushNextFrame());
        }

        private void ApplyLimbDamage(float effective, bool vitalHit, DamageSettingsParams cfg)
        {
            if (effective <= 0f) return;

            if (limb.IsZombie)
            {
                limb.Health -= effective * cfg.multiplier * 0.3f;
                return;
            }

            if (limb.CirculationBehaviour != null)
            {
                limb.CirculationBehaviour.InternalBleedingIntensity += effective * 0.5f;
                if (vitalHit)
                    limb.CirculationBehaviour.InternalBleedingIntensity +=
                        cfg.vitalMultiplier * 0.3f * effective;
            }

            limb.Health -= effective * 2f * cfg.multiplier;
        }
    }

    [Serializable]
    public class LimbSnapshot
    {
        public string transformPath;
        public int limbIndex;
        public int distanceToBrain;
        public bool isRoot;
        public float breakingThreshold;
        public float motorStrength;
        public float initialHealth;
        public Vector2 originalJointLimits;

        public int[] poseIndices;
        public int[] poseAngleIndices;

        public bool hasJoint;
        public Vector2 jointAnchor;
        public Vector2 jointConnectedAnchor;
        public JointAngleLimits2D jointLimits;
        public bool jointUseLimits;
        public float jointBreakForce;
        public float jointBreakTorque;
        public string jointConnectedBodyPath;
        public string jointAttachedBodyPath;
        public Quaternion jointConnectedBodyRotation;
        public string[] attachedHingePaths;

        public string[] connectedLimbPaths;
        public string[] pushToPaths;
        public string sourcePath;
        public string[] adjacentLimbPaths;
        public string nearestLimbToBrainPath;

        public string[] nodeConnectionPaths;
        public Dictionary<string, int> nodeIndexInNeighbour;
        public int nodeValue;

        public ColliderData[] colliders;

        public LimbSnapshot(LimbBehaviour limb, int index, Func<Transform, string> path)
        {
            transformPath = path(limb.transform);
            limbIndex = index;
            distanceToBrain = limb.DistanceToBrain;
            isRoot = limb.NodeBehaviour.IsRoot;
            breakingThreshold = limb.BreakingThreshold;
            motorStrength = limb.MotorStrength;
            initialHealth = limb.InitialHealth;
            originalJointLimits = limb.OriginalJointLimits;

            var poses = limb.Person.Poses;
            poseIndices = new int[poses.Count];
            poseAngleIndices = new int[poses.Count];
            for (int i = 0; i < poses.Count; i++)
            {
                poseIndices[i] = i;
            }

            if (limb.Joint != null && limb.Joint.connectedBody != null)
            {
                hasJoint = true;
                jointAnchor = limb.Joint.anchor;
                jointConnectedAnchor = limb.Joint.connectedAnchor;
                jointLimits = limb.Joint.limits;
                jointUseLimits = limb.Joint.useLimits;
                jointBreakForce = limb.Joint.breakForce;
                jointBreakTorque = limb.Joint.breakTorque;
                jointConnectedBodyPath = path(limb.Joint.connectedBody.transform);
                jointAttachedBodyPath = path(limb.Joint.attachedRigidbody.transform);
                jointConnectedBodyRotation = limb.Joint.connectedBody.transform.rotation;
            }
            else
            {
                hasJoint = false;
                jointConnectedBodyPath = "";
                jointAttachedBodyPath = "";
                jointAnchor = jointConnectedAnchor = Vector2.zero;
                jointLimits = new JointAngleLimits2D();
                jointUseLimits = false;
                jointBreakForce = jointBreakTorque = 0f;
                jointConnectedBodyRotation = Quaternion.identity;
            }

            attachedHingePaths = limb.ConnectedLimbs
                .Where(cl => cl != null && cl.Joint != null &&
                             cl.Joint.connectedBody != null &&
                             cl.Joint.connectedBody.transform == limb.transform)
                .Select(cl => path(cl.transform)).ToArray();

            connectedLimbPaths = limb.ConnectedLimbs.Select(cl => path(cl.transform)).ToArray();
            pushToPaths = limb.CirculationBehaviour.PushesTo.Select(cb => path(cb.transform)).ToArray();
            sourcePath = limb.CirculationBehaviour.Source != null
                                   ? path(limb.CirculationBehaviour.Source.transform) : "";
            adjacentLimbPaths = limb.SkinMaterialHandler.adjacentLimbs.Select(sm => path(sm.transform)).ToArray();
            nearestLimbToBrainPath = limb.NearestLimbToBrain != null ? path(limb.NearestLimbToBrain.transform) : "";

            nodeConnectionPaths = limb.NodeBehaviour.Connections.Select(n => path(n.transform)).ToArray();
            nodeIndexInNeighbour = new Dictionary<string, int>();
            foreach (var nb in limb.NodeBehaviour.Connections)
            {
                string p = path(nb.transform);
                int idx = nb.Connections.ToList().IndexOf(limb.NodeBehaviour);
                if (!nodeIndexInNeighbour.ContainsKey(p))
                    nodeIndexInNeighbour[p] = idx;
            }
            nodeValue = limb.NodeBehaviour.Value;

            SnapshotColliders(limb);
        }

        public void RefreshVisuals(LimbBehaviour limb) => SnapshotColliders(limb);

        private void SnapshotColliders(LimbBehaviour limb)
        {
            var cols = limb.GetComponents<Collider2D>();
            colliders = new ColliderData[cols.Length];
            for (int i = 0; i < cols.Length; i++)
                colliders[i] = new ColliderData(cols[i]);
        }
    }

    [Serializable]
    public class ColliderData
    {
        public string typeName;
        public bool isTrigger;
        public float density;
        public Vector2 offset;
        public Vector2 boxSize;
        public float circleRadius;
        public Vector2[] polygonPoints;
        public CapsuleDirection2D capsuleDirection;
        public Vector2 capsuleSize;

        public ColliderData(Collider2D col)
        {
            typeName = col.GetType().Name;
            isTrigger = col.isTrigger;
            density = col.density;
            offset = col.offset;

            if (col is BoxCollider2D box) boxSize = box.size;
            else if (col is CircleCollider2D circle) circleRadius = circle.radius;
            else if (col is PolygonCollider2D poly) polygonPoints = poly.points;
            else if (col is CapsuleCollider2D caps) { capsuleDirection = caps.direction; capsuleSize = caps.size; }
        }

        public void ApplyTo(Collider2D col)
        {
            col.isTrigger = isTrigger;
            col.density = density;
            col.offset = offset;

            if (col is BoxCollider2D box) box.size = boxSize;
            else if (col is CircleCollider2D circle) circle.radius = circleRadius;
            else if (col is PolygonCollider2D poly) poly.points = polygonPoints;
            else if (col is CapsuleCollider2D caps) { caps.direction = capsuleDirection; caps.size = capsuleSize; }
        }
    }

    public class LimbRegenerationSystem : MonoBehaviour
    {
        [Header("Основные настройки")]
        public PersonBehaviour person;
        public float regenerationDelay = 1.5f;
        public bool autoRegenerate = true;
        public bool debugMode = false;

        [Header("Placeholder")]
        [Tooltip("Показывать placeholder (культю) на месте отрезанной конечности.")]
        public bool showPlaceholders = true;

        private LimbSnapshot[] snapshots;
        private readonly HashSet<LimbBehaviour> locked = new HashSet<LimbBehaviour>();
        private readonly Dictionary<LimbBehaviour, GameObject> placeholders = new Dictionary<LimbBehaviour, GameObject>();
        private bool processingQueue = false;

        private static MethodInfo _destroyStab;
        private static MethodInfo _undoPen;

        void Start()
        {
            if (person == null) person = GetComponent<PersonBehaviour>();
            if (person == null) { Debug.LogError("[RegenSystem] PersonBehaviour не найден!"); return; }
            StartCoroutine(InitCoroutine());
        }

        private IEnumerator InitCoroutine()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            TakeSnapshots();
            InvokeRepeating(nameof(ProtectFromDisintegration), 0.1f, 0.1f);
            if (autoRegenerate)
                InvokeRepeating(nameof(CheckLimbs), 1f, 0.25f);
        }

        void OnDestroy()
        {
            CancelInvoke();
            StopAllCoroutines();
        }

        private void ProtectFromDisintegration()
        {
            if (person == null) return;
            try
            {
                var counter = person.GetComponent<DisintegrationCounterBehaviour>();
                if (counter != null) counter.DisintegrationCount = 0;
            }
            catch { }
        }

        public void TakeSnapshots()
        {
            snapshots = new LimbSnapshot[person.Limbs.Length];
            for (int i = 0; i < person.Limbs.Length; i++)
            {
                try { snapshots[i] = new LimbSnapshot(person.Limbs[i], i, GetPath); }
                catch (Exception e) { Debug.LogError($"[RegenSystem] Снимок [{i}] ошибка: {e.Message}"); }
            }
            if (debugMode) Debug.Log($"[RegenSystem] Снимки: {snapshots.Length} конечностей.");
        }

        public void RefreshSnapshots() => TakeSnapshots();

        private string GetPath(Transform t)
        {
            if (t == null) return "";
            string path = t.name;
            Transform current = t.parent;
            Transform root = person.transform.root;
            while (current != null && current != root)
            {
                path = current.name + "/" + path;
                current = current.parent;
            }
            return path;
        }

        private LimbBehaviour LimbByPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            return person.Limbs.FirstOrDefault(l => l != null && GetPath(l.transform) == path);
        }

        private LimbSnapshot SnapOf(LimbBehaviour limb)
        {
            if (snapshots == null || limb == null) return null;
            return snapshots.FirstOrDefault(s => s != null && s.transformPath == GetPath(limb.transform));
        }

        private void CheckLimbs()
        {
            if (person == null || snapshots == null) return;

            var damaged = new List<LimbBehaviour>();
            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb == null || locked.Contains(limb)) continue;
                if (NeedsRegen(limb) && SnapOf(limb) != null)
                    damaged.Add(limb);
            }
            if (damaged.Count == 0) return;

            foreach (var l in damaged) locked.Add(l);
            foreach (var l in damaged)
                if (showPlaceholders) SpawnPlaceholder(l);

            if (!processingQueue)
                StartCoroutine(ProcessBatch(damaged));
        }

        private bool NeedsRegen(LimbBehaviour limb)
        {
            if (limb == null) return false;

            if (limb.PhysicalBehaviour != null && limb.PhysicalBehaviour.isDisintegrated) return true;

            if (limb.IsDismembered) return true;

            if (limb.NodeBehaviour.IsRoot) return false;

            if (limb.Joint == null || limb.Joint.connectedBody == null)
            {
                LimbSnapshot snap = SnapOf(limb);
                if (snap != null && snap.hasJoint)
                    return true;
            }

            return false;
        }

        private void SpawnPlaceholder(LimbBehaviour limb)
        {
            try
            {
                if (placeholders.ContainsKey(limb)) return;
                LimbSnapshot snap = SnapOf(limb);
                if (snap == null || !snap.hasJoint) return;
                LimbBehaviour connBody = LimbByPath(snap.jointConnectedBodyPath);
                if (connBody == null) return;

                GameObject ph = new GameObject($"placeholder_{limb.name}");
                ph.transform.SetParent(connBody.transform);
                ph.transform.position = connBody.transform.TransformPoint(snap.jointConnectedAnchor);
                ph.transform.rotation = connBody.transform.rotation;

                var origSr = limb.GetComponent<SpriteRenderer>();
                if (origSr != null && origSr.sprite != null)
                {
                    SpriteRenderer sr = ph.AddComponent<SpriteRenderer>();
                    sr.sprite = origSr.sprite;
                    sr.color = new Color(1f, 1f, 1f, 0.3f);
                    sr.sortingLayerName = origSr.sortingLayerName;
                    sr.sortingOrder = origSr.sortingOrder;
                    StartCoroutine(PulsePlaceholder(sr));
                }
                placeholders[limb] = ph;
            }
            catch (Exception e) { if (debugMode) Debug.LogWarning($"[RegenSystem] SpawnPlaceholder: {e.Message}"); }
        }

        private IEnumerator PulsePlaceholder(SpriteRenderer sr)
        {
            float t = 0f;
            while (sr != null)
            {
                t += Time.deltaTime * 2f;
                float a = Mathf.Lerp(0.1f, 0.4f, (Mathf.Sin(t) + 1f) * 0.5f);
                sr.color = new Color(1f, 1f, 1f, a);
                yield return null;
            }
        }

        private void RemovePlaceholder(LimbBehaviour limb)
        {
            if (placeholders.TryGetValue(limb, out GameObject ph))
            {
                if (ph != null) Destroy(ph);
                placeholders.Remove(limb);
            }
        }

        private List<LimbBehaviour> TopologicalSort(List<LimbBehaviour> batch)
        {
            var result = new List<LimbBehaviour>();
            var inBatch = new HashSet<LimbBehaviour>(batch);
            var visited = new HashSet<LimbBehaviour>();

            void Visit(LimbBehaviour limb)
            {
                if (!inBatch.Contains(limb) || visited.Contains(limb)) return;
                visited.Add(limb);
                LimbSnapshot snap = SnapOf(limb);
                if (snap != null && !string.IsNullOrEmpty(snap.jointConnectedBodyPath))
                {
                    LimbBehaviour parent = LimbByPath(snap.jointConnectedBodyPath);
                    if (parent != null && inBatch.Contains(parent)) Visit(parent);
                }
                result.Add(limb);
            }

            var l0 = person.Limbs.Length > 0 ? person.Limbs[0] : null;
            var l1 = person.Limbs.Length > 1 ? person.Limbs[1] : null;
            var l2 = person.Limbs.Length > 2 ? person.Limbs[2] : null;

            if (l1 != null && inBatch.Contains(l1)) Visit(l1);
            if (l2 != null && inBatch.Contains(l2)) Visit(l2);
            if (l0 != null && inBatch.Contains(l0)) Visit(l0);

            foreach (var l in batch) Visit(l);
            return result;
        }

        private IEnumerator ProcessBatch(List<LimbBehaviour> batch)
        {
            processingQueue = true;
            List<LimbBehaviour> sorted = TopologicalSort(batch);
            yield return new WaitForSeconds(regenerationDelay);

            var regenedParents = new HashSet<LimbBehaviour>();

            foreach (LimbBehaviour limb in sorted)
            {
                RemovePlaceholder(limb);

                LimbSnapshot snap = SnapOf(limb);
                if (snap != null) snap.RefreshVisuals(limb);

                LimbBehaviour parent = ResolveParent(limb, snap);
                if (parent != null && NeedsRegen(parent) && !locked.Contains(parent))
                {
                    if (debugMode) Debug.Log($"[RegenSystem] Принудительный реген родителя {parent.name} для {limb.name}");
                    locked.Add(parent);
                    RemovePlaceholder(parent);
                    LimbSnapshot parentSnap = SnapOf(parent);
                    if (parentSnap != null) parentSnap.RefreshVisuals(parent);
                    try { RegenerateLimb(parent); }
                    catch (Exception e) { Debug.LogError($"[RegenSystem] Predregen {parent.name}: {e.Message}"); }
                    regenedParents.Add(parent);
                    yield return new WaitForFixedUpdate();
                    yield return new WaitForFixedUpdate();
                }

                try { RegenerateLimb(limb); }
                catch (Exception e) { Debug.LogError($"[RegenSystem] Ошибка {limb?.name}: {e.Message}\n{e.StackTrace}"); }
                regenedParents.Add(limb);

                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
            }

            try { NoChildCollide(person.gameObject); } catch { }

            RestoreStanding();

            foreach (var l in batch) locked.Remove(l);
            processingQueue = false;

            StartCoroutine(CascadeChildRegen(regenedParents));
        }

        private void RestoreStanding()
        {
            try
            {
                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (limb == null) continue;

                    limb.Health = limb.InitialHealth;
                    limb.Numbness = 0f;
                    limb.Broken = false;
                    limb.HealBone();

                    limb.CirculationBehaviour.HealBleeding();
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.CirculationBehaviour.BloodFlow = 1f;
                    try
                    {
                        limb.CirculationBehaviour.AddLiquid(
                            limb.GetOriginalBloodType(),
                            Mathf.Max(0f, 1f - limb.CirculationBehaviour.GetAmount(limb.GetOriginalBloodType())));
                    }
                    catch { }

                    limb.BruiseCount = 0;
                    limb.CirculationBehaviour.GunshotWoundCount = 0;
                    limb.CirculationBehaviour.StabWoundCount = 0;
                    limb.LungsPunctured = false;

                    LimbSnapshot snap = SnapOf(limb);
                    if (snap != null)
                        limb.OriginalJointLimits = snap.originalJointLimits;

                    if (snap != null && !string.IsNullOrEmpty(snap.nearestLimbToBrainPath))
                    {
                        LimbBehaviour nlb = LimbByPath(snap.nearestLimbToBrainPath);
                        if (nlb != null) limb.NearestLimbToBrain = nlb;
                    }
                }

                person.Consciousness = 1f;
                person.ShockLevel = 0f;
                person.PainLevel = 0f;
                person.OxygenLevel = 1f;
                person.AdrenalineLevel = 1f;
                person.Braindead = false;
                person.BrainDamaged = false;
                person.BrainDamagedTime = 0f;
                person.SeizureTime = 0f;

                RestorePoses();

                if (debugMode) Debug.Log("[RegenSystem] Standing restored.");
            }
            catch (Exception e)
            {
                if (debugMode) Debug.LogWarning($"[RegenSystem] RestoreStanding: {e.Message}");
            }
        }

        private void RestorePoses()
        {
            try
            {
                var poses = person.Poses;
                if (poses == null) return;

                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (limb == null) continue;
                    LimbSnapshot snap = SnapOf(limb);
                    if (snap == null) continue;

                    for (int i = 0; i < snap.poseIndices.Length; i++)
                    {
                        int poseIdx = snap.poseIndices[i];
                        int angleIdx = snap.poseAngleIndices[i];
                        if (poseIdx < 0 || poseIdx >= poses.Count) continue;
                        if (angleIdx < 0) continue;
                    }
                }
            }
            catch (Exception e)
            {
                if (debugMode) Debug.LogWarning($"[RegenSystem] RestorePoses: {e.Message}");
            }
        }

        private IEnumerator CascadeChildRegen(HashSet<LimbBehaviour> regenedParents)
        {
            yield return new WaitForSeconds(0.1f);

            var toRegen = new List<LimbBehaviour>();

            foreach (LimbBehaviour parent in regenedParents)
            {
                LimbSnapshot snap = SnapOf(parent);
                if (snap == null) continue;

                foreach (string childPath in snap.attachedHingePaths)
                {
                    LimbBehaviour child = LimbByPath(childPath);
                    if (child == null || locked.Contains(child)) continue;
                    if (SnapOf(child) == null) continue;
                    if (!toRegen.Contains(child)) toRegen.Add(child);
                }

                int parentDist = snap.distanceToBrain;
                foreach (string neighborPath in snap.connectedLimbPaths)
                {
                    LimbBehaviour neighbor = LimbByPath(neighborPath);
                    if (neighbor == null || locked.Contains(neighbor)) continue;
                    if (!NeedsRegen(neighbor) || SnapOf(neighbor) == null) continue;
                    LimbSnapshot nSnap = SnapOf(neighbor);
                    if (nSnap != null && nSnap.distanceToBrain > parentDist)
                        if (!toRegen.Contains(neighbor)) toRegen.Add(neighbor);
                }

                string parentPath = GetPath(parent.transform);
                foreach (LimbSnapshot s in snapshots)
                {
                    if (s == null || s.isRoot) continue;
                    if (s.jointConnectedBodyPath != parentPath) continue;
                    LimbBehaviour child = LimbByPath(s.transformPath);
                    if (child == null || locked.Contains(child)) continue;
                    if (!NeedsRegen(child) || SnapOf(child) == null) continue;
                    if (!toRegen.Contains(child)) toRegen.Add(child);
                }
            }

            if (toRegen.Count == 0) yield break;

            if (debugMode) Debug.Log($"[RegenSystem] Каскад: {toRegen.Count} дочерних конечностей.");

            foreach (var l in toRegen) locked.Add(l);
            foreach (var l in toRegen)
                if (showPlaceholders) SpawnPlaceholder(l);

            StartCoroutine(ProcessBatch(toRegen));
        }

        public void RegenerateLimb(LimbBehaviour limb)
        {
            if (limb == null) return;
            LimbSnapshot snap = SnapOf(limb);
            if (snap == null) { Debug.LogWarning($"[RegenSystem] Нет снимка: {limb.name}"); return; }

            ResetLimbState(limb, snap);
            RestoreColliders(limb, snap);
            RestoreConnections(limb, snap);
            RestoreJoint(limb, snap);

            try { NoChildCollide(person.gameObject); } catch { }
            try { if (limb.TryGetComponent(out GoreStringBehaviour g)) g.DestroyJoint(); } catch { }
            try { if (limb.TryGetComponent(out GripBehaviour g)) g.DropObject(); } catch { }

            if (debugMode) Debug.Log($"[RegenSystem] ✓ {limb.name}");
        }

        private void ResetLimbState(LimbBehaviour limb, LimbSnapshot snap)
        {
            try
            {
                CacheReflection();
                foreach (var p in limb.PhysicalBehaviour.penetrations.ToList())
                    _destroyStab?.Invoke(limb.PhysicalBehaviour, new object[] { p });
                foreach (var vp in limb.PhysicalBehaviour.victimPenetrations.ToList())
                {
                    vp.Active = false;
                    limb.PhysicalBehaviour.stabWoundCount--;
                    limb.PhysicalBehaviour.beingStabbedBy?.Remove(limb.PhysicalBehaviour);
                    vp.Stabber?.penetrations?.Remove(vp);
                    _undoPen?.Invoke(limb.PhysicalBehaviour, new object[] { vp });
                }
                limb.PhysicalBehaviour.victimPenetrations.Clear();
            }
            catch { }

            foreach (var c in limb.GetComponentsInChildren<Collider2D>()) c.enabled = true;
            foreach (var r in limb.GetComponentsInChildren<Renderer>()) r.enabled = true;
            foreach (var rb in limb.GetComponentsInChildren<Rigidbody2D>())
            {
                rb.simulated = true;
                rb.bodyType = RigidbodyType2D.Dynamic;
            }

            try { if (limb.TryGetComponent(out FreezeBehaviour f)) Destroy(f); } catch { }

            limb.SkinMaterialHandler.damagePoints = new Vector4[limb.SkinMaterialHandler.damagePoints.Length];
            limb.SkinMaterialHandler.damagePointTimeStamps = new float[limb.SkinMaterialHandler.damagePointTimeStamps.Length];
            limb.SkinMaterialHandler.currentDamagePointCount = 0;
            limb.SkinMaterialHandler.Sync();

            try { ClearOnCollisionBuffer(limb.PhysicalBehaviour); } catch { }

            try
            {
                var status = GetF<GameObject>(limb, "myStatus");
                if (status != null && Global.main.ShowLimbStatus) status.SetActive(true);
            }
            catch { }

            limb.gameObject.SetActive(true);
            limb.PhysicalBehaviour.isDisintegrated = false;
            limb.IsDismembered = false;
            limb.Broken = false;
            limb.BreakingThreshold = snap.breakingThreshold;
        }

        private void RestoreColliders(LimbBehaviour limb, LimbSnapshot snap)
        {
            if (snap.colliders == null || snap.colliders.Length == 0) return;

            foreach (var col in limb.GetComponents<Collider2D>())
                try { Destroy(col); } catch { }

            foreach (var colData in snap.colliders)
            {
                Collider2D newCol = null;
                if (colData.typeName == "BoxCollider2D") newCol = limb.gameObject.AddComponent<BoxCollider2D>();
                else if (colData.typeName == "CircleCollider2D") newCol = limb.gameObject.AddComponent<CircleCollider2D>();
                else if (colData.typeName == "PolygonCollider2D") newCol = limb.gameObject.AddComponent<PolygonCollider2D>();
                else if (colData.typeName == "CapsuleCollider2D") newCol = limb.gameObject.AddComponent<CapsuleCollider2D>();
                if (newCol != null) colData.ApplyTo(newCol);
            }
        }

        private static void ClearOnCollisionBuffer(PhysicalBehaviour pb)
        {
            var array = (object[])typeof(PhysicalBehaviour)
                .GetField("onCollisionStayBuffer", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                ?.GetValue(pb);
            if (array == null) return;
            for (int i = 0; i < array.Length; i++) array[i] = null;
            typeof(PhysicalBehaviour)
                .GetField("onCollisionStayBuffer", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                ?.SetValue(pb, array);
        }

        private void RestoreConnections(LimbBehaviour limb, LimbSnapshot snap)
        {
            limb.ConnectedLimbs = new List<LimbBehaviour>();
            foreach (string path in snap.connectedLimbPaths)
            {
                LimbBehaviour cl = LimbByPath(path);
                if (cl == null || NeedsRegen(cl)) continue;
                cl.IsDismembered = false;
                if (!limb.ConnectedLimbs.Contains(cl)) limb.ConnectedLimbs.Add(cl);
                if (!cl.ConnectedLimbs.Contains(limb)) cl.ConnectedLimbs.Add(limb);
            }

            limb.SkinMaterialHandler.adjacentLimbs = snap.adjacentLimbPaths
                .Select(p => LimbByPath(p)).Where(l => l != null)
                .Select(l => l.SkinMaterialHandler).ToArray();
            try { limb.SkinMaterialHandler.Sync(); } catch { }

            var pushList = new List<CirculationBehaviour>();
            foreach (string path in snap.pushToPaths)
            {
                LimbBehaviour pl = LimbByPath(path);
                if (pl == null) continue;
                pushList.Add(pl.CirculationBehaviour);
                if (pl.gameObject.activeSelf) pl.CirculationBehaviour.IsDisconnected = false;
            }
            limb.CirculationBehaviour.PushesTo = pushList.ToArray();
            limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
            limb.CirculationBehaviour.IsDisconnected = false;

            if (!string.IsNullOrEmpty(snap.sourcePath))
            {
                LimbBehaviour src = LimbByPath(snap.sourcePath);
                if (src != null) limb.CirculationBehaviour.Source = src.CirculationBehaviour;
            }

            limb.NodeBehaviour.Connections = snap.nodeConnectionPaths
                .Select(p => LimbByPath(p)).Where(l => l != null)
                .Select(l => l.NodeBehaviour).ToArray();

            foreach (var kv in snap.nodeIndexInNeighbour)
            {
                LimbBehaviour nb = LimbByPath(kv.Key);
                if (nb == null || NeedsRegen(nb)) continue;
                if (kv.Value >= 0 && kv.Value < nb.NodeBehaviour.Connections.Length)
                    nb.NodeBehaviour.Connections[kv.Value] = limb.NodeBehaviour;
            }

            limb.NodeBehaviour.Value = snap.nodeValue;
            limb.NodeBehaviour.IsRoot = snap.isRoot;
            limb.NodeBehaviour.RootPropagation();
            limb.IsDismembered = false;

            if (!string.IsNullOrEmpty(snap.nearestLimbToBrainPath))
            {
                LimbBehaviour nlb = LimbByPath(snap.nearestLimbToBrainPath);
                if (nlb != null) limb.NearestLimbToBrain = nlb;
            }
        }

        private LimbBehaviour ResolveParent(LimbBehaviour limb, LimbSnapshot snap)
        {
            if (snap == null || snap.isRoot || !snap.hasJoint) return null;

            LimbBehaviour direct = LimbByPath(snap.jointConnectedBodyPath);
            if (direct != null && direct.gameObject.activeSelf && !NeedsRegen(direct))
                return direct;

            return FindNearestLiveAncestor(snap.jointConnectedBodyPath);
        }

        private void RestoreJoint(LimbBehaviour limb, LimbSnapshot snap)
        {
            if (snap.isRoot || !snap.hasJoint) return;

            LimbBehaviour probablyGoodLimb = null;
            try
            {
                probablyGoodLimb = snap.attachedHingePaths
                    .Select(p => LimbByPath(p))
                    .FirstOrDefault(l => l != null && l.gameObject.activeSelf);
            }
            catch { }

            if (probablyGoodLimb != null)
            {
                limb.transform.position = probablyGoodLimb.transform.position;
                HingeJoint2D childJoint = GetOrCreateJoint(probablyGoodLimb);
                if (childJoint != null)
                {
                    LimbSnapshot childSnap = SnapOf(probablyGoodLimb);
                    if (childSnap != null)
                    {
                        childJoint.autoConfigureConnectedAnchor = false;
                        childJoint.anchor = childSnap.jointAnchor;
                        childJoint.connectedAnchor = childSnap.jointConnectedAnchor;
                        childJoint.breakForce = childSnap.jointBreakForce;
                        childJoint.breakTorque = childSnap.jointBreakTorque;
                        childJoint.limits = childSnap.jointLimits;
                        childJoint.useLimits = childSnap.jointUseLimits;
                        childJoint.useMotor = true;
                        childJoint.motor = new JointMotor2D { maxMotorTorque = probablyGoodLimb.MotorStrength, motorSpeed = 0f };
                        limb.transform.rotation = Quaternion.Euler(0f, 0f, probablyGoodLimb.PhysicalBehaviour.rigidbody.rotation);
                        childJoint.connectedBody = limb.PhysicalBehaviour.rigidbody;
                        probablyGoodLimb.Joint = childJoint;
                        probablyGoodLimb.HasJoint = true;
                        probablyGoodLimb.IsDismembered = false;
                        probablyGoodLimb.BreakingThreshold = childSnap.breakingThreshold;
                    }
                    try { if (probablyGoodLimb.TryGetComponent(out GoreStringBehaviour g)) g.DestroyJoint(); } catch { }
                    InvokeAfterDelay(2f, () => { if (childJoint) childJoint.autoConfigureConnectedAnchor = true; });
                }
            }

            LimbBehaviour connBody = ResolveParent(limb, snap);
            if (connBody == null || !connBody.gameObject.activeSelf)
            {
                if (debugMode) Debug.LogWarning($"[RegenSystem] {limb.name}: не найден живой родитель.");
                return;
            }

            if (limb.Joint != null)
            {
                try { Destroy(limb.Joint); } catch { }
                limb.Joint = null;
                limb.HasJoint = false;
            }

            limb.transform.position = connBody.transform.position;
            limb.transform.rotation = Quaternion.Euler(0f, 0f, connBody.PhysicalBehaviour.rigidbody.rotation);

            HingeJoint2D joint = limb.gameObject.AddComponent<HingeJoint2D>();
            joint.autoConfigureConnectedAnchor = false;
            joint.anchor = snap.jointAnchor;
            joint.connectedAnchor = snap.jointConnectedAnchor;
            joint.breakForce = snap.jointBreakForce;
            joint.breakTorque = snap.jointBreakTorque;
            joint.limits = snap.jointLimits;
            joint.useLimits = snap.jointUseLimits;
            joint.useMotor = true;
            joint.motor = new JointMotor2D { maxMotorTorque = snap.motorStrength, motorSpeed = 0f };
            limb.BreakingThreshold = snap.breakingThreshold;
            joint.connectedBody = connBody.PhysicalBehaviour.rigidbody;
            limb.Joint = joint;
            limb.HasJoint = true;
            limb.IsDismembered = false;

            InvokeAfterDelay(2f, () => { if (joint) joint.autoConfigureConnectedAnchor = true; });

            if (debugMode) Debug.Log($"[RegenSystem] {limb.name} → joint к {connBody.name}");
        }

        private HingeJoint2D GetOrCreateJoint(LimbBehaviour limb)
        {
            if (limb.Joint != null) return limb.Joint;
            LimbSnapshot snap = SnapOf(limb);
            if (snap != null && snap.hasJoint)
            {
                limb.Joint = limb.gameObject.AddComponent<HingeJoint2D>();
                limb.HasJoint = true;
                return limb.Joint;
            }
            return null;
        }

        private LimbBehaviour FindNearestLiveAncestor(string startPath)
        {
            string current = startPath;
            int depth = 0;
            while (!string.IsNullOrEmpty(current) && depth < 10)
            {
                LimbBehaviour c = LimbByPath(current);
                if (c != null && c.gameObject.activeSelf && !NeedsRegen(c)) return c;
                LimbSnapshot ps = snapshots?.FirstOrDefault(s => s != null && s.transformPath == current);
                if (ps == null) break;
                current = ps.jointConnectedBodyPath;
                depth++;
            }
            return null;
        }

        private static void CacheReflection()
        {
            if (_destroyStab != null) return;
            _destroyStab = typeof(PhysicalBehaviour).GetMethod("DestroyStabJoint", BindingFlags.NonPublic | BindingFlags.Instance);
            _undoPen = typeof(PhysicalBehaviour).GetMethod("UndoPenetrationNoCollision", BindingFlags.NonPublic | BindingFlags.Instance);
        }

        private static T GetF<T>(object obj, string name)
        {
            const BindingFlags f = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static;
            var fi = obj.GetType().GetField(name, f);
            if (fi != null) return (T)fi.GetValue(obj);
            var pi = obj.GetType().GetProperty(name, f);
            if (pi != null) return (T)pi.GetValue(obj);
            return default;
        }

        private void InvokeAfterDelay(float delay, Action action)
            => StartCoroutine(InvokeAfterDelayCoroutine(delay, action));

        private IEnumerator InvokeAfterDelayCoroutine(float delay, Action action)
        {
            yield return new WaitForSeconds(delay);
            try { action?.Invoke(); } catch { }
        }

        private void NoChildCollide(GameObject go, bool ignore = true)
        {
            Collider2D[] cols = go.GetComponentsInChildren<Collider2D>();
            for (int i = 0; i < cols.Length; i++)
                for (int j = i + 1; j < cols.Length; j++)
                    if (cols[i] && cols[j])
                        Physics2D.IgnoreCollision(cols[i], cols[j], ignore);
        }

        public void RegenerateAll()
        {
            if (person == null || snapshots == null) return;
            var damaged = person.Limbs
                .Where(l => l != null && !locked.Contains(l) && NeedsRegen(l) && SnapOf(l) != null)
                .ToList();
            if (damaged.Count == 0) return;
            foreach (var l in damaged)
            {
                locked.Add(l);
                if (showPlaceholders) SpawnPlaceholder(l);
            }
            StartCoroutine(ProcessBatch(damaged));
        }

        public void ManualRegenerate(LimbBehaviour limb)
        {
            if (limb == null || locked.Contains(limb)) return;
            locked.Add(limb);
            if (showPlaceholders) SpawnPlaceholder(limb);
            StartCoroutine(ProcessBatch(new List<LimbBehaviour> { limb }));
        }
    }

    public class WearableDamageReceiver : MonoBehaviour
    {
        [Header("Настройки урона")]
        [SkipSerialisation] public float DamageMultiplier = 1f;
        [SkipSerialisation] public bool TransferDamageToWearer = true;
        [SkipSerialisation] public float DamagePassthroughRatio = 0.5f;

        [Header("Дырки")]
        [SkipSerialisation] public float BulletHoleRadius = 0.01f;
        [SkipSerialisation] public float StabHoleRadius = 6f;
        [SkipSerialisation] public float SliceHoleRadius = 8f;
        [SkipSerialisation] public bool ShowBloodEdge = true;
        [SkipSerialisation] public float BloodEdgeWidth = 2f;

        [Header("Сброс на лимб")]
        [SkipSerialisation] public bool RedirectDamageToLimb = false;

        [SkipSerialisation] public LimbBehaviour WearerLimb;

        private SpriteRenderer _sr;
        private Texture2D _tex;
        private Sprite _originalSprite;
        private LimbMessageRelay _relay;

        private static readonly Collider2D[] _overlapBuffer = new Collider2D[8];

        private void Start()
        {
            if (!TryGetComponent(out _sr))
            {
                Debug.LogWarning($"[WearableDamageReceiver] {name}: SpriteRenderer не найден!");
                return;
            }

            if (WearerLimb == null)
            {
                Debug.LogWarning($"[WearableDamageReceiver] {name}: WearerLimb не назначен!");
                return;
            }

            _originalSprite = _sr.sprite;
            SetupEditableTexture();

            _relay = WearerLimb.PhysicalBehaviour
                                       .gameObject
                                       .AddComponent<LimbMessageRelay>();
            _relay.Target = this;
        }

        private void OnDestroy()
        {
            if (_relay != null) Destroy(_relay);
            if (_tex != null) Destroy(_tex);
        }


        private void SetupEditableTexture()
        {
            Texture2D source = _originalSprite.texture;

            _tex = new Texture2D(source.width, source.height,
                                 TextureFormat.RGBA32, false);
            _tex.filterMode = source.filterMode;
            _tex.wrapMode = source.wrapMode;

            Color32[] pixels = source.GetPixels32();
            _tex.SetPixels32(pixels);
            _tex.Apply();

            Rect rect = _originalSprite.rect;
            Vector2 pivot = _originalSprite.pivot /
                            new Vector2(rect.width, rect.height);

            _sr.sprite = Sprite.Create(
                _tex,
                new Rect(0, 0, _tex.width, _tex.height),
                pivot,
                _originalSprite.pixelsPerUnit);
        }


        private void BurnHole(Vector2 worldPoint, float radius)
        {
            if (_tex == null || _sr == null) return;

            if (RedirectDamageToLimb)
            {
                WearerLimb?.SkinMaterialHandler.AddDamagePoint(
                    DamageType.Bullet, worldPoint,
                    radius * HoleIntensityMultiplier());
                return;
            }

            Vector2 localPoint = WorldToTextureCoords(worldPoint);

            int cx = Mathf.RoundToInt(localPoint.x);
            int cy = Mathf.RoundToInt(localPoint.y);
            int r = Mathf.RoundToInt(radius);
            int rBlood = Mathf.RoundToInt(radius + BloodEdgeWidth);

            int xMin = Mathf.Clamp(cx - rBlood, 0, _tex.width - 1);
            int xMax = Mathf.Clamp(cx + rBlood, 0, _tex.width - 1);
            int yMin = Mathf.Clamp(cy - rBlood, 0, _tex.height - 1);
            int yMax = Mathf.Clamp(cy + rBlood, 0, _tex.height - 1);

            Color bloodColor = GetBloodColor();

            int blockW = xMax - xMin + 1;
            int blockH = yMax - yMin + 1;
            Color[] block = _tex.GetPixels(xMin, yMin, blockW, blockH);

            for (int y = 0; y < blockH; y++)
            {
                for (int x = 0; x < blockW; x++)
                {
                    int px = xMin + x;
                    int py = yMin + y;

                    float dist = Vector2.Distance(
                        new Vector2(px, py), new Vector2(cx, cy));

                    int idx = y * blockW + x;

                    if (dist <= r)
                    {
                        block[idx] = Color.clear;
                    }
                    else if (ShowBloodEdge && dist <= rBlood)
                    {
                        if (block[idx].a > 0.1f)
                        {
                            float t = (dist - r) / BloodEdgeWidth;
                            block[idx] = Color.Lerp(
                                bloodColor, block[idx], t);
                        }
                    }
                }
            }

            _tex.SetPixels(xMin, yMin, blockW, blockH, block);
            _tex.Apply(false);
        }


        private Vector2 WorldToTextureCoords(Vector2 worldPoint)
        {
            Vector2 local = transform.InverseTransformPoint(worldPoint);

            float ppu = _originalSprite.pixelsPerUnit;
            Vector2 pivot = _originalSprite.pivot;

            float texX = local.x * ppu + pivot.x;
            float texY = local.y * ppu + pivot.y;

            return new Vector2(texX, texY);
        }

        private float HoleIntensityMultiplier() => 10f;


        private Color GetBloodColor()
        {
            if (WearerLimb == null) return new Color(0.5f, 0f, 0f, 1f);

            Color c = WearerLimb.CirculationBehaviour
                                 .GetComputedColor(
                                     WearerLimb.GetOriginalBloodType().Color);
            c.a = 1f;
            return c;
        }


        private void SprayBloodAround(Vector2 worldPoint)
        {
            if (!ShowBloodEdge || WearerLimb == null) return;
            if (WearerLimb.CirculationBehaviour.GetAmountOfBlood() < 0.1f) return;

            Color blood = WearerLimb.CirculationBehaviour
                                     .GetComputedColor(
                                         WearerLimb.GetOriginalBloodType().Color);

            int count = Physics2D.OverlapCircleNonAlloc(
                worldPoint, 0.2f, _overlapBuffer);

            for (int i = 0; i < count; i++)
            {
                Collider2D col = _overlapBuffer[i];
                if (col == null || col.gameObject == gameObject) continue;
                col.gameObject.SendMessage(
                    "Decal",
                    new DecalInstruction(
                        WearerLimb.BloodDecal, worldPoint, blood),
                    SendMessageOptions.DontRequireReceiver);
            }
        }


        public void SetRedirectToLimb(bool redirect)
        {
            RedirectDamageToLimb = redirect;
        }

        public void ResetSprite()
        {
            if (_originalSprite == null || _sr == null) return;

            Destroy(_tex);
            _sr.sprite = _originalSprite;
            SetupEditableTexture();
        }


        private bool HasWearer() =>
            WearerLimb != null &&
            !WearerLimb.PhysicalBehaviour.isDisintegrated;

        private void PassthroughToWearer(float damage, Vector2 point,
                                          DamageType type)
        {
            if (!TransferDamageToWearer || !HasWearer()) return;

            float passed = damage * DamagePassthroughRatio;
            WearerLimb.Damage(passed);
            WearerLimb.SkinMaterialHandler.AddDamagePoint(type, point, passed * 2f);

            if (WearerLimb.NodeBehaviour.IsConnectedToRoot && !WearerLimb.IsParalysed)
            {
                WearerLimb.Person.AddPain(passed * 0.3f);
                WearerLimb.Wince(passed * 5f);
            }
        }


        public void Shot(Shot shot)
        {
            float dmg = shot.damage * DamageMultiplier;
            BurnHole(shot.point, BulletHoleRadius * dmg);
            SprayBloodAround(shot.point);
            PassthroughToWearer(dmg, shot.point, DamageType.Bullet);
        }

        public void ExitShot(Shot shot)
        {
            float dmg = shot.damage * DamageMultiplier;
            BurnHole(shot.point, BulletHoleRadius * dmg * 1.5f);
            SprayBloodAround(shot.point);
            PassthroughToWearer(
                shot.damage * DamageMultiplier * 0.7f,
                shot.point, DamageType.Bullet);
        }

        public void Stabbed(Stabbing stab)
        {
            BurnHole(stab.point, StabHoleRadius * DamageMultiplier);
            SprayBloodAround(stab.point);
            PassthroughToWearer(
                8f * DamageMultiplier, stab.point, DamageType.Stab);
        }

        public void Unstabbed(Stabbing stab)
        {
            BurnHole(stab.point, StabHoleRadius * 1.2f * DamageMultiplier);
            PassthroughToWearer(
                4f * DamageMultiplier, stab.point, DamageType.Stab);
        }

        public void Slice()
        {
            Vector2 pos = transform.position;
            for (int i = -2; i <= 2; i++)
            {
                Vector2 offset = new Vector2(
                    i * SliceHoleRadius * 0.5f, 0f);
                BurnHole(pos + offset, SliceHoleRadius * DamageMultiplier);
            }
            SprayBloodAround(pos);
            PassthroughToWearer(
                15f * DamageMultiplier, pos, DamageType.Dismemberment);
        }

        public void WaterImpact(float magnitude)
        {
            float dmg = magnitude * DamageMultiplier;
            if (dmg <= 30f) return;
            PassthroughToWearer(dmg * 0.5f, transform.position, DamageType.Blunt);
        }
    }

    public class LimbMessageRelay : MonoBehaviour,
        Messages.IShot, Messages.IExitShot, Messages.IStabbed,
        Messages.IUnstabbed, Messages.IWaterImpact, Messages.ISlice
    {
        [SkipSerialisation]
        public WearableDamageReceiver Target;

        public void Shot(Shot shot) => Target?.Shot(shot);
        public void ExitShot(Shot shot) => Target?.ExitShot(shot);
        public void Stabbed(Stabbing stab) => Target?.Stabbed(stab);
        public void Unstabbed(Stabbing stab) => Target?.Unstabbed(stab);
        public void WaterImpact(float mag) => Target?.WaterImpact(mag);
        public void Slice() => Target?.Slice();
    }
}
