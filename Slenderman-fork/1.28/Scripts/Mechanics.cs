using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Mod
{
    public static class SlenderGlobals
    {
        private static float _slenderMultiplier = 1f;
        public static float SlenderMultiplier
        {
            get => _slenderMultiplier;
            set
            {
                if (_slenderMultiplier != value)
                {
                    _slenderMultiplier = value;
                    OnMultiplierChanged?.Invoke(_slenderMultiplier);
                }
            }
        }
        public static event Action<float> OnMultiplierChanged;

        public static void LoadSettings()
        {
            SlenderConfig.LoadConfig();
            JeffConfig.LoadConfig();
        }
    }

   public static class SlenderConfig
    {
        private static string configPath = Path.Combine(Environment.CurrentDirectory, "Mods", "SlenderConfig", "config.json");

        [Serializable]
        public class ConfigData
        {
            public bool IsInfinite = false;
            public int MaxPages = 8;
            public bool EnvironmentalChangesEnabled = true;
            public bool DeathEffectEnabled = true;
            public float FXIntensity = 100f; 
            public float SFXVolume = 100f;   
            public bool OnLoadVideoEnabled = true;
            public bool DisableAmbience = false;
            public bool StaticBody = true;
            public bool PrankUnlocked = false;
            public bool WeinerUnlocked = false;
            public Dictionary<string, float> CustomSkinHeights = new Dictionary<string, float>();
            public bool TentacleStretch = false;
            public bool HandacleStretch = false;
        }

        public static ConfigData Config = new ConfigData();

        public static void LoadConfig()
        {
            if (!File.Exists(configPath))
            {
                SaveConfig();
                return;
            }
            try
            {
                var data = JsonConvert.DeserializeObject<ConfigData>(File.ReadAllText(configPath));
                Config = data ?? new ConfigData();
                if (Config.CustomSkinHeights == null) Config.CustomSkinHeights = new Dictionary<string, float>();
            }
            catch
            {
                Config = new ConfigData();
                SaveConfig();
            }
        }

        public static void SaveConfig()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(configPath));
                File.WriteAllText(configPath, JsonConvert.SerializeObject(Config, Formatting.Indented));
            }
            catch { }
        }
    }
    
    public static class JeffConfig
    {
        private static string configPath = Path.Combine(Environment.CurrentDirectory, "Mods", "SlenderConfig", "JeffSettings.json");

        [Serializable]
        public class JeffConfigData
        {
            public float Speed = 5f;
            public float Range = 25f;
            public bool JeffUnlocked = false;
        }

        public static JeffConfigData Config = new JeffConfigData();

        public static void LoadConfig()
        {
            if (!File.Exists(configPath))
            {
                SaveConfig();
                return;
            }
            try
            {
                var data = JsonConvert.DeserializeObject<JeffConfigData>(File.ReadAllText(configPath));
                Config = data ?? new JeffConfigData();
            }
            catch
            {
                Config = new JeffConfigData();
                SaveConfig();
            }
        }

        public static void SaveConfig()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(configPath));
                File.WriteAllText(configPath, JsonConvert.SerializeObject(Config, Formatting.Indented));
            }
            catch { }
        }
    }

    public class SlenderAmbienceController : MonoBehaviour
    {
        private AudioSource src;
        void Start() { src = GetComponent<AudioSource>(); }
        void Update() { if (src != null) src.mute = SlenderConfig.Config.DisableAmbience; }
    }

   public class SlenderGameManager : MonoBehaviour
    {
        public static SlenderGameManager Instance;
        private AudioSource musicSource;
        private EnvironmentalSettings originalSettings;
        private bool hasOriginalSettings = false;
        private GameObject spawnedSlenderman;
        private bool isEnding = false;

        void Awake()
        {
            Instance = this;
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.minDistance = 1f;
            musicSource.maxDistance = 9999f;
            musicSource.volume = 1f;
            var global = FindObjectOfType<Global>();
            if (global != null) musicSource.outputAudioMixerGroup = global.SoundEffects;
            gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.2f;
            musicSource.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            PageManager.OnPageCollected += HandlePageCollected;
            PageManager.OnCountersShouldReset += HandleGameReset;
        }

        void OnDestroy()
        {
            PageManager.OnPageCollected -= HandlePageCollected;
            PageManager.OnCountersShouldReset -= HandleGameReset;
        }

        public void EndGame()
        {
            if (!isEnding)
            {
                isEnding = true;
                StartCoroutine(EndSequence());
            }
        }

        void HandleGameReset()
        {
            StopAllCoroutines();
            musicSource.Stop();
            if (spawnedSlenderman != null)
            {
                Destroy(spawnedSlenderman.transform.root.gameObject);
                spawnedSlenderman = null;
            }
            foreach (var person in FindObjectsOfType<PersonBehaviour>())
            {
                if (person.transform.root.name.Contains("Slenderman"))
                {
                    Destroy(person.transform.root.gameObject);
                }
            }
            foreach (var page in FindObjectsOfType<Page>())
            {
                Destroy(page.gameObject);
            }
            var persistentCounter = GameObject.Find("PageCounter");
            if (persistentCounter != null) Destroy(persistentCounter);
            var notificationCounter = GameObject.Find("TemporaryNotificationPageCounterCollectionSystem");
            if (notificationCounter != null) Destroy(notificationCounter);
            if (hasOriginalSettings)
            {
                MapConfig.Instance.ApplySettings(originalSettings);
                hasOriginalSettings = false;
            }
        }

        void HandlePageCollected(int pageCount, Vector2 pos)
        {
            if (pageCount == 1)
            {
                PlayMusic(Mod.m1);
                SpawnSlenderman(pos);
            }
            if (SlenderConfig.Config.EnvironmentalChangesEnabled)
            {
                if (pageCount == 3)
                {
                    PlayMusic(Mod.m2);
                    if (!hasOriginalSettings)
                    {
                        originalSettings = MapConfig.Instance.Settings.ShallowClone();
                        hasOriginalSettings = true;
                    }
                    var set = MapConfig.Instance.Settings.ShallowClone();
                    set.Floodlights = false;
                    MapConfig.Instance.ApplySettings(set);
                }
                else if (pageCount == 5)
                {
                    PlayMusic(Mod.m3);
                    if (!hasOriginalSettings)
                    {
                        originalSettings = MapConfig.Instance.Settings.ShallowClone();
                        hasOriginalSettings = true;
                    }
                    var set = MapConfig.Instance.Settings.ShallowClone();
                    set.Fog = true;
                    MapConfig.Instance.ApplySettings(set);
                }
                else if (pageCount >= 7)
                {
                    PlayMusic(Mod.m4);
                }
            }
            else
            {
                if (pageCount == 3) PlayMusic(Mod.m2);
                else if (pageCount == 5) PlayMusic(Mod.m3);
                else if (pageCount >= 7) PlayMusic(Mod.m4);
            }

            if (!PageManager.IsInfinite && pageCount >= PageManager.MaxPages)
            {
                StartCoroutine(EndSequence());
            }
        }

        void PlayMusic(AudioClip clip)
        {
            if (clip == null) return;
            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.Play();
        }

        void SpawnSlenderman(Vector2 pagePos)
        {
            Vector2 spawnPos = pagePos + new Vector2(10f, 0f);
            bool found = false;
            float radius = 15f;
            int attempts = 60;

            for (int i = 0; i < attempts; i++)
            {
                float angle = i * (360f / attempts) * Mathf.Deg2Rad;
                Vector2 candidate = pagePos + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                if (!Physics2D.OverlapBox(candidate, new Vector2(1f, 2f), 0f, LayerMask.GetMask("Ground", "Objects")))
                {
                    spawnPos = candidate;
                    found = true;
                    break;
                }
            }

            if (!found) return;

            var spawnable = ModAPI.FindSpawnable("Slenderman <b><color=purple>U</color><color=red>R</color></b>");
            if (spawnable != null)
            {
                var inst = UnityEngine.Object.Instantiate(spawnable.Prefab, spawnPos, Quaternion.identity);
                CatalogBehaviour.PerformAfterSpawn(spawnable, inst);
                if (pagePos.x < spawnPos.x)
                {
                    var scale = inst.transform.localScale;
                    inst.transform.localScale = new Vector3(-scale.x, scale.y, scale.z);
                }
                spawnedSlenderman = inst;
            }
        }

        public void ApplyPageProgression(int pageCount)
        {
            if (pageCount >= 7) PlayMusic(Mod.m4);
            else if (pageCount >= 5) PlayMusic(Mod.m3);
            else if (pageCount >= 3) PlayMusic(Mod.m2);
            else if (pageCount >= 1) PlayMusic(Mod.m1);
            else musicSource.Stop();

            if (SlenderConfig.Config.EnvironmentalChangesEnabled)
            {
                if (pageCount >= 7)
                {
                    if (!hasOriginalSettings)
                    {
                        originalSettings = MapConfig.Instance.Settings.ShallowClone();
                        hasOriginalSettings = true;
                    }
                    var set = MapConfig.Instance.Settings.ShallowClone();
                    set.Fog = true;
                    MapConfig.Instance.ApplySettings(set);
                }
                else if (pageCount >= 5)
                {
                    if (!hasOriginalSettings)
                    {
                        originalSettings = MapConfig.Instance.Settings.ShallowClone();
                        hasOriginalSettings = true;
                    }
                    var set = MapConfig.Instance.Settings.ShallowClone();
                    set.Fog = true;
                    MapConfig.Instance.ApplySettings(set);
                }
                else if (pageCount >= 3)
                {
                    if (!hasOriginalSettings)
                    {
                        originalSettings = MapConfig.Instance.Settings.ShallowClone();
                        hasOriginalSettings = true;
                    }
                    var set = MapConfig.Instance.Settings.ShallowClone();
                    set.Floodlights = false;
                    MapConfig.Instance.ApplySettings(set);
                }
                else if (hasOriginalSettings)
                {
                    MapConfig.Instance.ApplySettings(originalSettings);
                    hasOriginalSettings = false;
                }
            }
        }

        IEnumerator EndSequence()
        {
            float fxMult = SlenderConfig.Config.FXIntensity / 100f;
            float sfxMult = SlenderConfig.Config.SFXVolume / 100f;

            musicSource.Stop();
            if (hasOriginalSettings)
            {
                var tempSet = originalSettings.ShallowClone();
                tempSet.Fog = MapConfig.Instance.Settings.Fog;
                MapConfig.Instance.ApplySettings(tempSet);
                
                yield return new WaitForSeconds(0.5f);
                MapConfig.Instance.ApplySettings(originalSettings);
            }

            yield return new WaitForSeconds(UnityEngine.Random.Range(4.0f, 7.5f));

            GameObject ppObj = new GameObject("HeavyStaticPP");
            var ppl = Camera.main?.GetComponent<PostProcessLayer>();
            if (ppl != null)
                for (int i = 0; i < 32; i++)
                    if ((ppl.volumeLayer.value & (1 << i)) != 0) { ppObj.layer = i; break; }

            var ppVolume = ppObj.AddComponent<PostProcessVolume>();
            ppVolume.isGlobal = true;
            ppVolume.priority = 20000f;
            ppVolume.weight = 0f;  
            var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
            
            var grain = profile.AddSettings<Grain>();
            grain.active = true;
            grain.enabled.Override(true);
            grain.intensity.Override(80f * fxMult); 
            grain.size.Override(8f);

            var chrom = profile.AddSettings<ChromaticAberration>();
            chrom.active = true;
            chrom.enabled.Override(true);
            chrom.intensity.Override(1.5f * fxMult);

            var lens = profile.AddSettings<LensDistortion>();
            lens.active = true;
            lens.enabled.Override(true);
            lens.intensity.Override(50f * fxMult);
            lens.scale.Override(1.2f);
            
            ppVolume.profile = profile;

            GameObject staticAudioObj = new GameObject("HeavyStaticAudio");
            AudioSource sAudio = staticAudioObj.AddComponent<AudioSource>();
            sAudio.clip = Mod.hstatic;
            sAudio.loop = true;
            sAudio.volume = 0f;
            var global = FindObjectOfType<Global>();
            if (global != null) sAudio.outputAudioMixerGroup = global.SoundEffects;
            staticAudioObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            staticAudioObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            sAudio.Play();

            float lerpDuration = 2.5f;
            float elapsed = 0f;
            while (elapsed < lerpDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / lerpDuration;
                ppVolume.weight = t;
                sAudio.volume = t * sfxMult;
                yield return null;
            }

            ppVolume.weight = 1f;
            sAudio.volume = 1f * sfxMult;

            GameObject jumpscareAudioObj = new GameObject("JumpscareAudio");
            AudioSource jAudio = jumpscareAudioObj.AddComponent<AudioSource>();
            jAudio.clip = Mod.jumpscare;
            jAudio.loop = false;
            jAudio.volume = 1f * sfxMult;
            if (global != null) jAudio.outputAudioMixerGroup = global.SoundEffects;
            jumpscareAudioObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            jumpscareAudioObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            jAudio.Play();

            yield return new WaitForSeconds(0.6f);
            Destroy(ppObj);
            Destroy(staticAudioObj);

            yield return StartCoroutine(PlayJumpscareVideoWithTimeout(5.1f));

            if (spawnedSlenderman != null)
            {
                Destroy(spawnedSlenderman.transform.root.gameObject);
                spawnedSlenderman = null;
            }

            foreach (var person in FindObjectsOfType<PersonBehaviour>())
            {
                if (person.transform.root.name.Contains("Slenderman"))
                    Destroy(person.transform.root.gameObject);
            }

            foreach (var person in FindObjectsOfType<PersonBehaviour>())
            {
                foreach (var limb in person.Limbs)
                    limb.Health = float.NegativeInfinity;
            }

            var persistentCounter = GameObject.Find("PageCounter");
            if (persistentCounter != null) Destroy(persistentCounter);
            var notificationCounter = GameObject.Find("TemporaryNotificationPageCounterCollectionSystem");
            if (notificationCounter != null) Destroy(notificationCounter);
            PageManager.ResetPages();

            isEnding = false;
        }

        IEnumerator PlayJumpscareVideoWithTimeout(float timeout)
        {
            GameObject canvasObj = null;
            RenderTexture renderTexture = null;

            try
            {
                canvasObj = new GameObject("JumpscareCanvas");
                Canvas canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 32000;
                GameObject rawImageObj = new GameObject("JumpscareImage");
                rawImageObj.transform.SetParent(canvasObj.transform, false);
                RawImage rawImage = rawImageObj.AddComponent<RawImage>();
                rawImage.color = Color.white;
                rawImage.raycastTarget = false;
                
                RectTransform rt = rawImage.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.sizeDelta = Vector2.zero;
                rt.anchoredPosition = Vector2.zero;

                VideoPlayer vp = canvasObj.AddComponent<VideoPlayer>();
                vp.renderMode = VideoRenderMode.RenderTexture;
                vp.url = UnityEngine.Random.value > 0.5f ? "https://file.garden/akY2_gsvFxSDsHxf/Slendermod/slendermanjumpscare.mp4" : "https://file.garden/akY2_gsvFxSDsHxf/Slendermod/slendermanjumpscare2.mp4";
                vp.isLooping = false;
                vp.audioOutputMode = VideoAudioOutputMode.Direct;

                bool isReady = false;
                vp.prepareCompleted += (v) => isReady = true;
                vp.Prepare();

                float timer = 0f;
                while (!isReady && timer < timeout)
                {
                    timer += Time.deltaTime;
                    yield return null;
                }

                if (!isReady)
                {
                    Destroy(canvasObj);
                    yield break;
                }

                renderTexture = new RenderTexture((int)vp.width, (int)vp.height, 0);
                vp.targetTexture = renderTexture;
                rawImage.texture = renderTexture;
                
                yield return new WaitForSeconds(0.1f);
                
                vp.Play();

                yield return new WaitForSeconds(0.5f);
                while (vp.isPlaying) yield return null;
            }
            finally
            {
                if (canvasObj != null) Destroy(canvasObj);
                if (renderTexture != null) renderTexture.Release();
            }
        }
    }

   public class CreateButtonOnTheThing : MonoBehaviour
    {
        public string CharName;
        public Sprite Thumb;
        public string ModStringName;
        public string filepath;
        public int Skins = 0;
        public bool UseExpandButton = true;
        
        public List<string> SkinSuffixes = new List<string>();
        public List<Sprite> SkinThumbnails = new List<Sprite>();
        public List<string> SkinDescriptions = new List<string>();
        public List<string> SkinNames = new List<string>();
        
        public string TooltipTitle = "Character Variants";

        private Transform cachedParent;
        private GameObject expandPanel;

        void Start()
        {
            StartCoroutine(ButtonManagerRoutine());
        }

        private IEnumerator ButtonManagerRoutine()
        {
            while (true)
            {
                if (cachedParent != null && cachedParent.Find("SkinButton") != null)
                {
                    yield return new WaitForSeconds(1.0f);
                    continue;
                }

                var allTexts = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();

                foreach (var tmp in allTexts)
                {
                    if (tmp.text != null && tmp.text.Contains(CharName))
                    {
                        Transform parent = tmp.transform.parent;
                        if (parent == null || parent.GetComponent<Button>() == null) continue;
                        
                        if (parent.Find("SkinButton") != null) continue;

                        cachedParent = parent;
                        CreateSkinButtonLogic(parent);
                        break; 
                    }
                }

                yield return new WaitForSeconds(1.0f);
            }
        }

        private void CreateSkinButtonLogic(Transform parent)
        {
            GameObject childButtonGO = new GameObject("SkinButton");
            childButtonGO.transform.SetParent(parent, false);

            RectTransform childRect = childButtonGO.AddComponent<RectTransform>();
            childRect.sizeDelta = new Vector2(35, 35);
            childRect.anchorMin = new Vector2(1, 0);
            childRect.anchorMax = new Vector2(1, 0);
            childRect.anchoredPosition = new Vector2(-25, 25);

            Image childImage = childButtonGO.AddComponent<Image>();
            childImage.sprite = Mod.ArrowKey1;

            Button childButton = childButtonGO.AddComponent<Button>();
            childButton.onClick.AddListener(() =>
            {
                Skins++;
                if (Skins >= SkinSuffixes.Count) Skins = 0;
                SetSkinByIndex(parent, Skins);
            });

            if (UseExpandButton)
            {
                GameObject midButtonGO = new GameObject("SkinButtonMid");
                midButtonGO.transform.SetParent(parent, false);
                
                RectTransform midRect = midButtonGO.AddComponent<RectTransform>();
                midRect.sizeDelta = new Vector2(25, 25);
                midRect.anchorMin = new Vector2(1, 0);
                midRect.anchorMax = new Vector2(1, 0);
                midRect.anchoredPosition = new Vector2(-72.5f, 25);
                
                Image midImage = midButtonGO.AddComponent<Image>();
                midImage.sprite = Mod.ExpandIcon;
                if (midImage.sprite == null) midImage.color = Color.clear;

                Button midButton = midButtonGO.AddComponent<Button>();
                midButton.onClick.AddListener(() =>
                {
                    ToggleExpandPanel(parent);
                });
            }

            GameObject backButtonGO = new GameObject("SkinButtonBack");
            backButtonGO.transform.SetParent(parent, false);

            RectTransform backRect = backButtonGO.AddComponent<RectTransform>();
            backRect.sizeDelta = new Vector2(35, 35);
            backRect.anchorMin = new Vector2(1, 0);
            backRect.anchorMax = new Vector2(1, 0);
            backRect.anchoredPosition = new Vector2(-120f, 25);

            Image backImage = backButtonGO.AddComponent<Image>();
            backImage.sprite = Mod.ArrowKey2;

            Button backButton = backButtonGO.AddComponent<Button>();
            backButton.onClick.AddListener(() =>
            {
                Skins--;
                if (Skins < 0) Skins = SkinSuffixes.Count - 1;
                SetSkinByIndex(parent, Skins);
            });
        }

        private void ToggleExpandPanel(Transform parent)
        {
            if (expandPanel != null)
            {
                Destroy(expandPanel);
                return;
            }

            expandPanel = new GameObject("SkinExpandPanel");
            expandPanel.transform.SetParent(parent, false);

            int count = SkinSuffixes.Count;
            int maxCols = 5;
            int cols = Mathf.Min(count, maxCols);
            int rows = Mathf.CeilToInt((float)count / maxCols);

            float btnSize = 50f;
            float spacing = 5f;
            float padding = 5f;

            float panelWidth = (cols * btnSize) + ((cols - 1) * spacing) + (padding * 2);
            float panelHeight = (rows * btnSize) + ((rows - 1) * spacing) + (padding * 2);

            RectTransform panelRect = expandPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(1, 0);
            panelRect.anchorMax = new Vector2(1, 0);
            panelRect.pivot = new Vector2(1f, 0f); 
            panelRect.anchoredPosition = new Vector2(-10f, 60f); 
            panelRect.sizeDelta = new Vector2(panelWidth, panelHeight);

            Image panelImg = expandPanel.AddComponent<Image>();
            panelImg.color = new Color(0.1f, 0.1f, 0.1f, 0.95f);

            for (int i = 0; i < count; i++)
            {
                int index = i;
                int row = i / maxCols;
                int col = i % maxCols;

                GameObject btnObj = new GameObject("SkinBtn_" + i);
                btnObj.transform.SetParent(expandPanel.transform, false);

                RectTransform btnRect = btnObj.AddComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0, 1); 
                btnRect.anchorMax = new Vector2(0, 1);
                btnRect.pivot = new Vector2(0, 1);
                btnRect.sizeDelta = new Vector2(btnSize, btnSize);
                
                float xPos = padding + (col * (btnSize + spacing));
                float yPos = -padding - (row * (btnSize + spacing));
                btnRect.anchoredPosition = new Vector2(xPos, yPos);

                Image btnImg = btnObj.AddComponent<Image>();
                
                if (SkinThumbnails.Count > i && SkinThumbnails[i] != null)
                {
                    btnImg.sprite = SkinThumbnails[i];
                    btnImg.color = Color.white;
                }
                else
                {
                    btnImg.color = Color.clear;
                }

                Button btn = btnObj.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    Skins = index;
                    SetSkinByIndex(parent, Skins);
                    Destroy(expandPanel);
                });
            }
        }

        private void SetSkinByIndex(Transform parent, int skinIndex)
        {
            if (skinIndex < 0 || skinIndex >= SkinSuffixes.Count) return;

            string newSkinName = filepath + SkinSuffixes[skinIndex];
            SetModString(newSkinName);

            if (SkinThumbnails.Count > skinIndex && SkinThumbnails[skinIndex] != null)
            {
                Thumb = SkinThumbnails[skinIndex];
                parent.GetComponent<Image>().sprite = Thumb;
            }

            string desc = SkinDescriptions.Count > skinIndex && !string.IsNullOrEmpty(SkinDescriptions[skinIndex]) 
                ? SkinDescriptions[skinIndex] 
                : "Variant " + SkinSuffixes[skinIndex];

            string selName = SkinNames.Count > skinIndex && !string.IsNullOrEmpty(SkinNames[skinIndex])
                ? SkinNames[skinIndex]
                : "Unknown";

            var toolTip = cachedParent.gameObject.GetComponent<HasTooltipBehaviour>();
            if (toolTip != null)
            {
                toolTip.Text = "<color=yellow>" + TooltipTitle + "</color>\n<size=100%>" + desc + "\n<color=green>Currently Selected: " + selName + "</color></size>";
                toolTip.OnPointerEnter(null);
            }
        }

        private void SetModString(string value)
        {
            var field = typeof(Mod).GetField(ModStringName);
            if (field != null && field.FieldType == typeof(string))
            {
                field.SetValue(null, value);
                return;
            }

            var prop = typeof(Mod).GetProperty(ModStringName);
            if (prop != null && prop.CanWrite && prop.PropertyType == typeof(string))
            {
                prop.SetValue(null, value);
                return;
            }
        }
    }
    public class ButtonVisuals : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public Vector3 normalScale = Vector3.one;
        public Vector3 hoverScale = new Vector3(1.05f, 1.05f, 1f);
        public Vector3 pressScale = new Vector3(0.95f, 0.95f, 1f);
        public void OnPointerEnter(PointerEventData eventData) { transform.localScale = hoverScale; }
        public void OnPointerExit(PointerEventData eventData) { transform.localScale = normalScale; }
        public void OnPointerDown(PointerEventData eventData) { transform.localScale = pressScale; }
        public void OnPointerUp(PointerEventData eventData) { transform.localScale = hoverScale; }
    }

    public static class CounterFactory
    {
        public static GameObject CreatePersistent(int initialPages)
        {
            GameObject obj = new GameObject("PageCounter");
            var canvas = obj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            obj.AddComponent<CanvasScaler>();
            obj.AddComponent<GraphicRaycaster>();
            

           GameObject textObj = new GameObject("CounterText");
            textObj.transform.SetParent(obj.transform, false);
            Text text = textObj.AddComponent<Text>();
            text.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.color = Color.white;
            
            text.alignment = TextAnchor.MiddleRight; 
            text.fontSize = 18;
            text.raycastTarget = false;
            
            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            
            rect.anchoredPosition3D = new Vector3(725f, 450f, 0f); 
            rect.sizeDelta = new Vector2(200, 40);
            
            text.text = PageManager.IsInfinite
                ? $"Pages: {initialPages}/∞"
                : $"Pages: {initialPages}/{PageManager.MaxPages}";
                
            var updater = obj.AddComponent<PersistentCounterUpdater>();
            updater.counterText = text;
            return obj;
        }

        public static GameObject CreateNotification()
        {
            GameObject obj = new GameObject("TemporaryNotificationPageCounterCollectionSystem");
            var canvas = obj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            obj.AddComponent<CanvasScaler>();
            obj.AddComponent<GraphicRaycaster>();
            
            GameObject textObj = new GameObject("NotificationText");
            textObj.transform.SetParent(obj.transform);
            Text text = textObj.AddComponent<Text>();
            text.font = Mod.slenderFont != null ? Mod.slenderFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.color = new Color(1, 1, 1, 0);
            text.alignment = TextAnchor.MiddleCenter;
            text.fontSize = 25;
            text.raycastTarget = false;
            
            RectTransform rect = text.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0, -60);
            rect.sizeDelta = new Vector2(200, 50);
            
            var updater = obj.AddComponent<NotificationCounterUpdater>();
            updater.counterText = text;
            updater.Hide();
            return obj;
        }
    }

    public static class PageManager
    {
        public static int PagesCollected { get; private set; }
        public static bool IsInfinite
        {
            get => SlenderConfig.Config.IsInfinite;
            set
            {
                SlenderConfig.Config.IsInfinite = value;
                SlenderConfig.SaveConfig();
            }
        }
        public static int MaxPages
        {
            get => SlenderConfig.Config.MaxPages;
            set
            {
                SlenderConfig.Config.MaxPages = value;
                SlenderConfig.SaveConfig();
            }
        }
        public static event Action<int, Vector2> OnPageCollected;
        public static event Action OnCountersShouldReset;
        public static event Action OnFirstPageAfterReset;
        
        public static void SetPages(int count)
        {
            PagesCollected = Mathf.Clamp(count, 0, IsInfinite ? int.MaxValue : MaxPages);
            SlenderGlobals.SlenderMultiplier = PagesCollected > 0 ? PagesCollected : 1f;
            SlenderGameManager.Instance?.ApplyPageProgression(PagesCollected);
        }
        
        public static void CollectPage(Vector2 position)
        {
            if (SlenderGameManager.Instance == null)
            {
                var go = new GameObject("SlenderGameManager");
                go.AddComponent<SlenderGameManager>();
            }

            if (!IsInfinite && PagesCollected >= MaxPages) return;

            bool wasFirstPage = (PagesCollected == 0);
            PagesCollected++;
            if (wasFirstPage) OnFirstPageAfterReset?.Invoke();
            OnPageCollected?.Invoke(PagesCollected, position);
            SlenderGlobals.SlenderMultiplier = PagesCollected;
        }

        public static void ResetPages()
        {
            PagesCollected = 0;
            SlenderGlobals.SlenderMultiplier = 1f;
        }

        public static void SetInfiniteMode(bool enable)
        {
            if (IsInfinite && !enable)
            {
                ResetPages();
                OnCountersShouldReset?.Invoke();
            }
            IsInfinite = enable;
            if (enable)
            {
                var persistent = GameObject.Find("PageCounter");
                if (persistent != null) GameObject.Destroy(persistent);
                var notification = GameObject.Find("TemporaryNotificationPageCounterCollectionSystem");
                if (notification != null) GameObject.Destroy(notification);
            }
        }

        public static int GetVisualPageIndex()
        {
            if (PagesCollected == 0) return 1;
            return (PagesCollected % MaxPages) + 1;
        }
    }

    public class Page : MonoBehaviour
    {
        private bool collected = false;
        private GameObject collectionUI;

        void Update()
        {
            if (collected) return;
            if (Input.GetKeyDown(KeyCode.F) && SelectionController.Main != null)
            {
                var phys = GetComponent<PhysicalBehaviour>();
                if (phys != null && SelectionController.Main.SelectedObjects.Contains(phys))
                {
                    ShowCollectionUI();
                }
            }
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            if (collected) return;
            if (col.collider.CompareTag("Limb"))
            {
                var limb = col.collider.GetComponent<LimbBehaviour>();
                if (limb?.Person != null && !limb.transform.root.name.Contains("Slenderman") && limb.GetComponent<SlenderStats>() == null)
                {
                    Collect();
                }
            }
        }

       void ShowCollectionUI()
        {
            if (collectionUI != null) return;

            PlayPageSound();

            collectionUI = new GameObject("CollectionUI");
            var canvas = collectionUI.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            var scaler = collectionUI.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            collectionUI.AddComponent<GraphicRaycaster>(); 
            var canvasRect = collectionUI.GetComponent<RectTransform>();
            canvasRect.anchorMin = canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
            canvasRect.pivot = new Vector2(0.5f, 0.5f);
            canvasRect.anchoredPosition = new Vector2(1280, 540);
            canvasRect.sizeDelta = new Vector2(400, 400);

            GameObject pageImage = new GameObject("PageImage");
            pageImage.transform.SetParent(collectionUI.transform, false);
            RawImage rawImage = pageImage.AddComponent<RawImage>();
            rawImage.raycastTarget = false;
            
            int visualIndex = PageManager.GetVisualPageIndex();
            Sprite pageSprite = null;
            switch (visualIndex)
            {
                case 1: pageSprite = Mod.p1; break;
                case 2: pageSprite = Mod.p2; break;
                case 3: pageSprite = Mod.p3; break;
                case 4: pageSprite = Mod.p4; break;
                case 5: pageSprite = Mod.p5; break;
                case 6: pageSprite = Mod.p6; break;
                case 7: pageSprite = Mod.p7; break;
                case 8: pageSprite = Mod.p8; break;
            }
            rawImage.texture = pageSprite?.texture;
            rawImage.color = Color.white;

            if (Mod.noiseMaterial != null)
            {
                Material uiMat = new Material(Mod.noiseMaterial);
                float intensity = 0.1f + (PageManager.PagesCollected * 0.05f);
                uiMat.SetFloat("_Intensity", intensity);
                uiMat.SetFloat("_Scale", 100f);
                uiMat.SetFloat("_NoiseIntensity", intensity);
                uiMat.SetFloat("_NoiseScale", 100f);
                rawImage.material = uiMat;
            }

            RectTransform imgRect = pageImage.GetComponent<RectTransform>();
            imgRect.anchorMin = imgRect.anchorMax = new Vector2(0.5f, 0.5f);
            imgRect.pivot = new Vector2(0.5f, 0.5f);
            imgRect.anchoredPosition = Vector2.zero;
            imgRect.localScale = new Vector3(3, 4, 1);

            GameObject collectButton = new GameObject("CollectButton");
            collectButton.transform.SetParent(collectionUI.transform, false);
            
            collectButton.AddComponent<ButtonVisuals>();
            
            Button button = collectButton.AddComponent<Button>();
            Image btnImage = collectButton.AddComponent<Image>();

            button.targetGraphic = btnImage; 
            btnImage.color = Color.white; 

            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.1f, 0.1f, 0.1f, 0.4f); 
            colors.highlightedColor = new Color(0.2f, 0.2f, 0.2f, 0.6f);
            colors.pressedColor = new Color(0.05f, 0.05f, 0.05f, 0.8f);
            colors.selectedColor = new Color(0.1f, 0.1f, 0.1f, 0.4f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.1f;
            button.colors = colors;

            GameObject buttonText = new GameObject("ButtonText");
            buttonText.transform.SetParent(collectButton.transform, false);
            Text txt = buttonText.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.text = "Collect";
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.fontSize = 24;
            txt.raycastTarget = false; 
            
            RectTransform txtRect = buttonText.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.pivot = new Vector2(0.5f, 0.5f);
            txtRect.anchoredPosition = Vector2.zero;

            RectTransform btnRect = collectButton.GetComponent<RectTransform>();
            btnRect.anchorMin = btnRect.anchorMax = new Vector2(0.5f, 0.5f);
            btnRect.pivot = new Vector2(0.5f, 0.5f);
            btnRect.sizeDelta = new Vector2(160, 50);
            btnRect.anchoredPosition = new Vector2(0, -240);

            button.onClick.AddListener(() =>
            {
                if (collected) return;
                collected = true;
                DisableAllColliders();
                PlayCollectionSound(transform);
                PageManager.CollectPage(transform.position);
                UpdateCounters();
                Destroy(collectionUI);
                Destroy(gameObject);
            });
        }

        void Collect()
        {
            if (collected) return;
            collected = true;
            DisableAllColliders();
            PlayCollectionSound(transform);
            PageManager.CollectPage(transform.position);
            UpdateCounters();
            Destroy(gameObject);
        }

        private void DisableAllColliders()
        {
            Collider2D[] cols = GetComponentsInChildren<Collider2D>();
            foreach (var col in cols) col.enabled = false;
        }

        void PlayPageSound()
        {
            if (Mod.pageSound == null) return;
            GameObject soundObj = new GameObject("PageSound");
            soundObj.transform.position = transform.position;
            AudioSource src = soundObj.AddComponent<AudioSource>();
            src.clip = Mod.pageSound;
            src.volume = 1f;
            src.spatialBlend = 1f;
            src.minDistance = 5f;
            src.maxDistance = 50f;
            var global = FindObjectOfType<Global>();
            if (global != null) src.outputAudioMixerGroup = global.SoundEffects;
            soundObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.5f;
            soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            src.Play();
            Destroy(soundObj, Mod.pageSound.length);
        }

        void UpdateCounters()
        {
            var persistent = FindObjectOfType<PersistentCounterUpdater>();
            if (persistent == null)
                CounterFactory.CreatePersistent(PageManager.PagesCollected);
            else
                persistent.UpdateText(PageManager.PagesCollected, PageManager.MaxPages, PageManager.IsInfinite);

            var notification = FindObjectOfType<NotificationCounterUpdater>();
            if (notification == null)
                CounterFactory.CreateNotification();
            notification?.ShowTemporary();
        }

        void PlayCollectionSound(Transform user)
        {
            GameObject soundObj = new GameObject("PageCollectSound") { transform = { position = user.position } };
            AudioSource source = soundObj.AddComponent<AudioSource>();
            source.clip = Mod.Collect;
            source.outputAudioMixerGroup = FindObjectOfType<Global>().SoundEffects;
            source.spatialBlend = 1f;
            source.volume = 25f;
            source.maxDistance = 20f;
            source.minDistance = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            soundObj.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
            soundObj.AddComponent<AudioSourceTimeScaleBehaviour>();
            source.Play();
            Destroy(soundObj, 1f);
        }

        void OnDestroy()
        {
            if (collectionUI != null) Destroy(collectionUI);
        }
    }

    public class PersistentCounterUpdater : MonoBehaviour
    {
        public Text counterText;

       public void UpdateText(int collected, int max, bool isInfinite)
        {
            if (counterText == null) return;
            if (isInfinite && collected >= int.MaxValue)
                counterText.text = "Pages: ∞/∞";
            else if (isInfinite)
                counterText.text = $"Pages: {collected}/∞";
            else
                counterText.text = $"Pages: {collected}/{max}";
        }
    }

    public class NotificationCounterUpdater : MonoBehaviour
    {
        public Text counterText;
        private Coroutine fadeRoutine;

        public void ShowTemporary()
        {
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(ShowAndHide());
        }

        public void Hide()
        {
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            counterText.color = new Color(1, 1, 1, 0);
        }

        private IEnumerator ShowAndHide()
        {
            float fadeTime = 0.2f;
            float visibleTime = 0.5f;

           if (PageManager.IsInfinite && PageManager.PagesCollected >= int.MaxValue)
            counterText.text = "∞/∞ Collected";
        else if (PageManager.IsInfinite)
            counterText.text = $"{PageManager.PagesCollected}/∞ Collected";
        else
            counterText.text = $"{PageManager.PagesCollected}/{PageManager.MaxPages} Collected";

            yield return FadeAnimation(0f, 1f, fadeTime);
            yield return new WaitForSeconds(visibleTime);
            yield return FadeAnimation(1f, 0f, fadeTime);
        }

        private IEnumerator FadeAnimation(float from, float to, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float alpha = Mathf.Lerp(from, to, elapsed / duration);
                counterText.color = new Color(1f, 1f, 1f, alpha);
                elapsed += Time.deltaTime;
                yield return null;
            }
            counterText.color = new Color(1f, 1f, 1f, to);
        }
    }
    public class EntityMaterialManager : MonoBehaviour
    {
        public Material staticMat;
        public Material[] originalMats;
        public SpriteRenderer[] renderers;
        private bool wasStatic = false;

        void Start()
        {
            wasStatic = !SlenderConfig.Config.StaticBody; 
        }

        void Update()
        {
            bool isStatic = SlenderConfig.Config.StaticBody;
            if (isStatic != wasStatic)
            {
                wasStatic = isStatic;
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null)
                    {
                        renderers[i].material = isStatic ? staticMat : originalMats[i];
                    }
                }
            }
        }
    }
}
