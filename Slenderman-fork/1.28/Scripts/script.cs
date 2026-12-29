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
    public class Mod
    {
        public static Dictionary<string, float> DefaultHeights = new Dictionary<string, float>()
        {
            { "Slender/Skin0", 2.2f },
            { "Slender/Skin1", 1.7f },
            { "Slender/Skin2", 2.25f },
            { "Slender/Skin3", 2.35f },
            { "Slender/Skin4", 2.8f },
            { "Slender/Skin5", 2.2f },
            { "Slender/Skin6", 2.2f },
            { "Slender/Skin7", 2.2f },
            { "Slender/Skin8", 2.2f },
            { "Slender/Skin9", 2.4f },
            { "Slender/Skin10", 1.75f },
            { "Slender/Skin11", 2.5f }
        };

        private static TMP_FontAsset _cachedSlenderFontAsset;

        public static void ApplySlenderFont(DialogBox dialog)
        {
            if (dialog == null || slenderFont == null) return;
            
            if (_cachedSlenderFontAsset == null)
            {
                _cachedSlenderFontAsset = TMP_FontAsset.CreateFontAsset(slenderFont);
            }

            var tmpTexts = dialog.gameObject.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var txt in tmpTexts)
            {
                txt.font = _cachedSlenderFontAsset;
            }
            
            var normalTexts = dialog.gameObject.GetComponentsInChildren<Text>(true);
            foreach (var txt in normalTexts)
            {
                txt.font = slenderFont;
            }
        }
        public static AudioClip kaboom;
        public static AudioClip punch;
        public static AudioClip punch2;
        public static AudioClip kick2;
        public static AudioClip kick;
        public static Sprite operatorSprite;
        public static Sprite xButtonSprite;
        public static Sprite[] modeSprites;
        public static string SlenderSkin = "Slender/Skin1";
        public static string OGSlenderSkin = "Slender/Skin0";
        public static Sprite ArrowKey1;
        public static Sprite ArrowKey2;
        public static Sprite ExpandIcon;
        public static Sprite TakenSprite;
        public static AudioClip returnSound;
        public static AudioClip extremeStatic;
        public static AudioClip boomm;
        public static AudioClip lstatic, mstatic, hstatic;
        public static AudioClip tentacleSound;
        public static AudioClip tentacleSound2;
        public static AudioClip[] tpSounds;
        public static AudioClip[] spSounds;
        public static AudioClip Collect;
        public static AudioClip m1, m2, m3, m4;
        public static AudioClip jumpscare;
        public static Sprite weinerSprite;
        public static AudioClip pageSound;
        public static AudioClip slenderdeath;
        public static AudioClip death;
        public static AudioClip ambience;
        public static AudioClip scream;
        public static AudioClip stab, stab2, stab3;
        public static Sprite cursorSprite;
        public static Sprite jeffSprite;
        public static Sprite jeffSprite2;
        public static Sprite pageSprite;
        public static Sprite p1, p2, p3, p4, p5, p6, p7, p8;
        public static Sprite tieSprite;
        public static Sprite upperSprite;
        public static Sprite redTieSprite;
        public static Sprite CPSTie;
        public static Sprite TieSprite;
        public static Material noiseMaterial;
        public static AudioClip Explode; 
        public static AudioClip launch;  
        public static Material weinerMat;
        public static GameObject weinerexplode;
        public static GameObject weinerfly;
        public static GameObject funny;
        public static GameObject funny2;
        public static GameObject funny3;
        public static Sprite TakenSprite2, TakenSprite3, TakenSprite4;
        public static Font slenderFont;
        public static AudioClip buttonSound;
        public static AudioClip pageTurn;
        public static AudioClip pageTurn2;
        public static AudioClip erase;
        public static Material ifEffect;
        public static string MapModName = "The Eight Pages";
        
        private static DialogBox currentSettingsDialog;

        public static string[] descriptions = new string[]
        {
            "Don't look or it takes you.",
            "No No No No No No",
            "Can't run",
            "Always Watches, No Eyes",
            "Follows",
            "Find My Pages"
        };

        public static void OnLoad()
        {      
            TakenSprite = ModAPI.LoadSprite("Sprites/Misc/taken.png");
            TakenSprite2 = ModAPI.LoadSprite("Sprites/Misc/taken2.png");
            TakenSprite3 = ModAPI.LoadSprite("Sprites/Misc/taken3.png");
            TakenSprite4 = ModAPI.LoadSprite("Sprites/Misc/taken4.png");
            returnSound = ModAPI.LoadSound("Audio/return.wav");
            extremeStatic = ModAPI.LoadSound("Audio/extreme_static.wav");
            lstatic = ModAPI.LoadSound("Audio/lstatic.wav");
            mstatic = ModAPI.LoadSound("Audio/mstatic.wav");
            hstatic = ModAPI.LoadSound("Audio/hstatic.wav");
            tentacleSound = ModAPI.LoadSound("Audio/tentacles.mp3");
            tentacleSound2 = ModAPI.LoadSound("Audio/tentacles2.wav");
            buttonSound = ModAPI.LoadSound("Audio/button.wav");
            pageTurn = ModAPI.LoadSound("Audio/pageturn.wav");
            pageTurn2 = ModAPI.LoadSound("Audio/pageturn2.wav");
            Collect = ModAPI.LoadSound("Audio/collect.wav");
            jumpscare = ModAPI.LoadSound("Audio/jumpscare.wav");
            pageSound = ModAPI.LoadSound("Audio/page.wav");
            m1 = ModAPI.LoadSound("Audio/m1.wav");
            m2 = ModAPI.LoadSound("Audio/m2.wav");
            m3 = ModAPI.LoadSound("Audio/m3.wav");
            m4 = ModAPI.LoadSound("Audio/m4.wav");
            erase = ModAPI.LoadSound("Audio/erase.wav");
            slenderdeath = ModAPI.LoadSound("Audio/slenderdeath.wav");
            death = ModAPI.LoadSound("Audio/death.wav");
            ambience = ModAPI.LoadSound("Audio/ambience.wav");
            scream = ModAPI.LoadSound("Audio/scream.wav");
            stab = ModAPI.LoadSound("Audio/stab.wav");
            stab2 = ModAPI.LoadSound("Audio/stab2.wav");
            stab3 = ModAPI.LoadSound("Audio/stab3.wav");
            Explode = ModAPI.LoadSound("Audio/explosion.wav"); 
            launch = ModAPI.LoadSound("Audio/launch.wav");     
            boomm = ModAPI.LoadSound("Audio/boomm.wav");     
            kick = ModAPI.LoadSound("Audio/kick.wav");
            kick2 = ModAPI.LoadSound("Audio/kick2.wav");
            punch = ModAPI.LoadSound("Audio/punch.wav");
            punch2 = ModAPI.LoadSound("Audio/punch2.wav");
            kaboom = ModAPI.LoadSound("Audio/kaboom.wav");
            
            try { ArrowKey1 = ModAPI.LoadSprite("Sprites/Misc/arrowKey1.png", 1f); } catch { }
            try { ArrowKey2 = ModAPI.LoadSprite("Sprites/Misc/arrowKey2.png", 1f); } catch { }
            try { ExpandIcon = ModAPI.LoadSprite("Sprites/Misc/expand.png", 1f); } catch { }
            try { operatorSprite = ModAPI.LoadSprite("Sprites/Misc/operator.png", 1f); } catch { }
            try { xButtonSprite = ModAPI.LoadSprite("Sprites/Misc/xbutton.png", 1f); } catch { }
            
            modeSprites = new Sprite[9];
            int[] fileMapping = new int[] { 2, 8, 5, 4, 7, 6, 1, 3, 9 };
            for (int i = 0; i < 9; i++)
            {
                try { modeSprites[i] = ModAPI.LoadSprite($"Sprites/Modes/mode{fileMapping[i]}.png"); } 
                catch { modeSprites[i] = pageSprite; }
            }

            tpSounds = new AudioClip[] {
                ModAPI.LoadSound("Audio/tp.wav"),
                ModAPI.LoadSound("Audio/tp2.wav"),
                ModAPI.LoadSound("Audio/tp3.wav"),
                ModAPI.LoadSound("Audio/tp4.wav"),
                ModAPI.LoadSound("Audio/tp5.wav")
            };

            spSounds = new AudioClip[14];
            for (int i = 0; i < 14; i++)
                spSounds[i] = ModAPI.LoadSound($"Audio/sp{i + 1}.wav");

            cursorSprite = ModAPI.LoadSprite("Sprites/Misc/cursor.png");
            jeffSprite = ModAPI.LoadSprite("Sprites/Misc/jtk.png");
            jeffSprite2 = ModAPI.LoadSprite("Sprites/Misc/jtka.png");
            pageSprite = ModAPI.LoadSprite("Sprites/Pages/page.png");
            p1 = ModAPI.LoadSprite("Sprites/Pages/p1.png");
            p2 = ModAPI.LoadSprite("Sprites/Pages/p2.png");
            p3 = ModAPI.LoadSprite("Sprites/Pages/p3.png");
            p4 = ModAPI.LoadSprite("Sprites/Pages/p4.png");
            p5 = ModAPI.LoadSprite("Sprites/Pages/p5.png");
            p6 = ModAPI.LoadSprite("Sprites/Pages/p6.png");
            p7 = ModAPI.LoadSprite("Sprites/Pages/p7.png");
            p8 = ModAPI.LoadSprite("Sprites/Pages/p8.png");
            weinerSprite = ModAPI.LoadSprite("Sprites/Misc/hotdog.png");
            redTieSprite = ModAPI.LoadSprite("Sprites/Characters/Slender/Skin/upper.png");
            CPSTie = ModAPI.LoadSprite("Sprites/Characters/Slender/Skin3/redtie.png");
            upperSprite = ModAPI.LoadSprite("Sprites/Characters/Slender/Skin0/upper.png");
            TieSprite = ModAPI.LoadSprite("Sprites/Misc/tie.png");

            AssetBundle bundle = AssetBundle.LoadFromFile(Path.Combine(ModAPI.Metadata.MetaLocation, "Bundles/slendermanbundle"));
            if (bundle != null)
            {
                noiseMaterial = bundle.LoadAsset<Material>("SlenderNoiseMaterial");
                weinerMat = bundle.LoadAsset<Material>("weinermat");
                weinerexplode = bundle.LoadAsset<GameObject>("weinert");
                weinerfly = bundle.LoadAsset<GameObject>("weinerfly");
                funny = bundle.LoadAsset<GameObject>("Funny");
                funny2 = bundle.LoadAsset<GameObject>("Funny2");
                funny3 = bundle.LoadAsset<GameObject>("Funny3");
                ifEffect = bundle.LoadAsset<Material>("ifmat");
                bundle.Unload(false);
            }
            AssetBundle bundle2 = AssetBundle.LoadFromFile(Path.Combine(ModAPI.Metadata.MetaLocation, "Bundles/slenderfont"));
            if (bundle2 != null)
            {
                slenderFont = bundle2.LoadAsset<Font>("slender"); 
                bundle2.Unload(false);
            }
            
            SlenderGlobals.LoadSettings();

            if (PlayerPrefs.GetInt("SlenderEpilepsy", 0) == 0)
            {
                DialogBoxManager.Dialog("{Uranium Reactor Slenderman Mod} EPILEPSY WARNING\n\nThis mod is not intended to be played by photosensitive users.",
                    new DialogButton("OK", true, new UnityEngine.Events.UnityAction(() => { })),
                    new DialogButton("Do not show again", true, new UnityEngine.Events.UnityAction(() => {
                        PlayerPrefs.SetInt("SlenderEpilepsy", 1);
                        PlayerPrefs.Save();
                    }))
                );
            }
        
            GameObject bootstrapperObj = new GameObject("SlenderMenuBootstrapper");
            UnityEngine.Object.DontDestroyOnLoad(bootstrapperObj);
            bootstrapperObj.AddComponent<SlenderMenuBootstrapper>();
        }

        public static void ShowPageSettingsMenu()
        {
            if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
            
            currentSettingsDialog = DialogBoxManager.Dialog("<b><color=white>Page Settings</color></b>",
                new DialogButton($"<b>{(PageManager.IsInfinite ? "<color=yellow>Infinite Mode: ON</color>" : "<color=red>Infinite Mode: OFF</color>")}</b>", true, new UnityAction(() => {
                    PageManager.SetInfiniteMode(!PageManager.IsInfinite);
                    if (!PageManager.IsInfinite)
                    {
                        var persistent = GameObject.Find("PageCounter");
                        if (persistent != null) GameObject.Destroy(persistent);
                        var notification = GameObject.Find("TemporaryNotificationPageCounterCollectionSystem");
                        if (notification != null) GameObject.Destroy(notification);
                    }
                    DialogBoxManager.Notification(PageManager.IsInfinite ? "Infinite Mode Enabled" : "Infinite Mode Disabled");
                    ShowPageSettingsMenu();
                })),
                new DialogButton($"<b>{(SlenderConfig.Config.EnvironmentalChangesEnabled ? "<color=yellow>Environmental Effects: ON</color>" : "<color=red>Environmental Effects: OFF</color>")}</b>", true, new UnityAction(() => {
                    SlenderConfig.Config.EnvironmentalChangesEnabled = !SlenderConfig.Config.EnvironmentalChangesEnabled;
                    SlenderConfig.SaveConfig();
                    DialogBoxManager.Notification(SlenderConfig.Config.EnvironmentalChangesEnabled ? "Environmental Effects Enabled" : "Environmental Effects Disabled");
                    ShowPageSettingsMenu();
                })),
                new DialogButton("Set Max Pages", true, new UnityAction(() => {
                    DialogBox entryDlg = null;
                    entryDlg = DialogBoxManager.TextEntry("<b>Max Pages</b>", PageManager.MaxPages.ToString(),
                        new DialogButton("<b>Save</b>", true, new UnityAction(() => {
                            if (int.TryParse(entryDlg.EnteredText, out int val) && val > 0)
                            {
                                PageManager.MaxPages = val;
                                DialogBoxManager.Notification("Max Pages set to " + val);
                            }
                            else
                            {
                                DialogBoxManager.Notification("Invalid number");
                            }
                            ShowPageSettingsMenu();
                        })),
                        new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowPageSettingsMenu(); }))
                    );
                    if (entryDlg != null) 
                    {
                        entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                        ApplySlenderFont(entryDlg);
                    }
                })),
                new DialogButton($"<b>{(SlenderGameManager.Instance != null ? "<color=yellow>End Instance</color>" : "<color=white>No Active Instance</color>")}</b>", true, new UnityAction(() => {
                    if (SlenderGameManager.Instance != null)
                    {
                        SlenderGameManager.Instance.EndGame();
                        DialogBoxManager.Notification("Ended Instance.");
                    }
                    else
                    {
                        DialogBoxManager.Notification("No Instance/Game is running.");
                    }
                    ShowPageSettingsMenu();
                })),
                new DialogButton("Set Pages", true, new UnityAction(() => {
                    DialogBox entryDlg = null;
                    string prompt = PageManager.IsInfinite ? "Enter page count:" : $"Enter page count (1-{PageManager.MaxPages}):";
                    entryDlg = DialogBoxManager.TextEntry(prompt, PageManager.PagesCollected.ToString(),
                        new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                            if (int.TryParse(entryDlg.EnteredText, out int newCount))
                            {
                                PageManager.SetPages(newCount);
                                var persistent = UnityEngine.Object.FindObjectOfType<PersistentCounterUpdater>();
                                if (persistent != null) persistent.UpdateText(PageManager.PagesCollected, PageManager.MaxPages, PageManager.IsInfinite);
                                DialogBoxManager.Notification("Pages set to " + PageManager.PagesCollected);
                            }
                            else
                            {
                                DialogBoxManager.Notification("Invalid number");
                            }
                            ShowPageSettingsMenu();
                        })),
                        new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowPageSettingsMenu(); }))
                    );
                    if (entryDlg != null) 
                    {
                        entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                        ApplySlenderFont(entryDlg);
                    }
                })),
                new DialogButton("Back", true, new UnityAction(() => { ShowSettingsMenu(); }))
            );
            
            if (currentSettingsDialog != null) 
            {
                currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                ApplySlenderFont(currentSettingsDialog);
            }
        }

        public static void ShowSlenderSettingsMenu()
        {
            if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
            
            currentSettingsDialog = DialogBoxManager.Dialog("<b>Slender Settings</b>",
                new DialogButton("FX Intensity", true, new UnityAction(() => {
                    DialogBox entryDlg = null;
                    entryDlg = DialogBoxManager.TextEntry("<b>FX Intensity (0 - 200)</b>\nSet Visual Effects", SlenderConfig.Config.FXIntensity.ToString("F0"),
                        new DialogButton("<b>Save</b>", true, new UnityAction(() => {
                            if (float.TryParse(entryDlg.EnteredText, out float val))
                            {
                                SlenderConfig.Config.FXIntensity = Mathf.Clamp(val, 0f, 200f);
                                SlenderConfig.SaveConfig();
                                DialogBoxManager.Notification("FX Intensity set to " + SlenderConfig.Config.FXIntensity);
                            }
                            else DialogBoxManager.Notification("Invalid value");
                            ShowSlenderSettingsMenu();
                        })),
                        new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowSlenderSettingsMenu(); }))
                    );
                    if (entryDlg != null) 
                    {
                        entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                        ApplySlenderFont(entryDlg);
                    }
                })),
                new DialogButton("SFX Volume", true, new UnityAction(() => {
                    DialogBox entryDlg = null;
                    entryDlg = DialogBoxManager.TextEntry("<b>SFX Volume (0 - 100)</b>\nChange Audio Volume", SlenderConfig.Config.SFXVolume.ToString("F0"),
                        new DialogButton("<b>Save</b>", true, new UnityAction(() => {
                            if (float.TryParse(entryDlg.EnteredText, out float val))
                            {
                                SlenderConfig.Config.SFXVolume = Mathf.Clamp(val, 0f, 100f);
                                SlenderConfig.SaveConfig();
                                DialogBoxManager.Notification("SFX Volume set to " + SlenderConfig.Config.SFXVolume);
                            }
                            else DialogBoxManager.Notification("Invalid value");
                            ShowSlenderSettingsMenu();
                        })),
                        new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowSlenderSettingsMenu(); }))
                    );
                    if (entryDlg != null) 
                    {
                        entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                        ApplySlenderFont(entryDlg);
                    }
                })),
                new DialogButton($"<b>{(SlenderConfig.Config.DeathEffectEnabled ? "<color=yellow>Death Effect: ON</color>" : "<color=red>Death Effect: OFF</color>")}</b>", true, new UnityAction(() => {
                    SlenderConfig.Config.DeathEffectEnabled = !SlenderConfig.Config.DeathEffectEnabled;
                    SlenderConfig.SaveConfig();
                    DialogBoxManager.Notification(SlenderConfig.Config.DeathEffectEnabled ? "Death Effect Enabled" : "Death Effect Disabled");
                    ShowSlenderSettingsMenu();
                })),
                new DialogButton($"<b>{(SlenderConfig.Config.OnLoadVideoEnabled ? "<color=yellow>Main Menu Video: ON</color>" : "<color=red>Main Menu Video: OFF</color>")}</b>", true, new UnityAction(() => {
                    SlenderConfig.Config.OnLoadVideoEnabled = !SlenderConfig.Config.OnLoadVideoEnabled;
                    SlenderConfig.SaveConfig();
                    DialogBoxManager.Notification(SlenderConfig.Config.OnLoadVideoEnabled ? "Main Menu Video Enabled" : "Main Menu Video Disabled");
                    ShowSlenderSettingsMenu();
                })),
                new DialogButton($"<b>{(SlenderConfig.Config.DisableAmbience ? "<color=red>Ambience Disabled</color>" : "<color=yellow>Ambience Enabled</color>")}</b>", true, new UnityAction(() => {
                    SlenderConfig.Config.DisableAmbience = !SlenderConfig.Config.DisableAmbience;
                    SlenderConfig.SaveConfig();
                    DialogBoxManager.Notification(SlenderConfig.Config.DisableAmbience ? "Ambience Disabled" : "Ambience Enabled");
                    ShowSlenderSettingsMenu();
                })),
                 new DialogButton($"<b>{(SlenderConfig.Config.StaticBody ? "<color=green>Static Body: ON</color>" : "<color=red>Static Body: OFF</color>")}</b>", true, new UnityAction(() => {
                    SlenderConfig.Config.StaticBody = !SlenderConfig.Config.StaticBody;
                    SlenderConfig.SaveConfig();
                    DialogBoxManager.Notification(SlenderConfig.Config.StaticBody ? "Static Body Enabled" : "Static Body Disabled");
                    ShowSlenderSettingsMenu();
                })),
                new DialogButton("Skin Heights", true, new UnityAction(() => { ShowSkinHeightsMenu(); })),
                new DialogButton("Back", true, new UnityAction(() => { ShowSettingsMenu(); }))
            );
            
            if (currentSettingsDialog != null) 
            {
                currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                ApplySlenderFont(currentSettingsDialog);
            }
        }
public static void ShowSkinHeightsMenu(int page = 0)
        {
            if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);

            List<DialogButton> buttons = new List<DialogButton>();
            
            var validSkins = new List<KeyValuePair<string, float>>();
            foreach (var kvp in DefaultHeights)
            {
                if (kvp.Key == "Slender/Skin10" && !SlenderConfig.Config.WeinerUnlocked) continue;
                if (kvp.Key == "Slender/Skin11" && !SlenderConfig.Config.PrankUnlocked) continue;
                validSkins.Add(kvp);
            }

            int itemsPerPage = 5;
            int totalPages = Mathf.CeilToInt((float)validSkins.Count / itemsPerPage);
            int startIndex = page * itemsPerPage;
            int endIndex = Mathf.Min(startIndex + itemsPerPage, validSkins.Count);

            for (int i = startIndex; i < endIndex; i++)
            {
                var kvp = validSkins[i];
                string skinKey = kvp.Key;
                float defaultH = kvp.Value;
                
                string dispName = skinKey.Replace("Slender/", "");
                if (dispName == "Skin0") dispName = "OG Slender";

                float currentH = SlenderConfig.Config.CustomSkinHeights != null && SlenderConfig.Config.CustomSkinHeights.ContainsKey(skinKey) ? SlenderConfig.Config.CustomSkinHeights[skinKey] : defaultH;

                buttons.Add(new DialogButton($"<b>{dispName}</b>", true, new UnityAction(() => {
                    DialogBox entryDlg = null;
                    entryDlg = DialogBoxManager.TextEntry($"<b>Set {dispName} Height</b>\nCurrent: {currentH:F2} | Default: {defaultH:F2} (Max 4.0)", currentH.ToString("F2"),
                        new DialogButton("<b>Save</b>", true, new UnityAction(() => {
                            if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f && val <= 4f)
                            {
                                if (SlenderConfig.Config.CustomSkinHeights == null) SlenderConfig.Config.CustomSkinHeights = new Dictionary<string, float>();
                                SlenderConfig.Config.CustomSkinHeights[skinKey] = val;
                                SlenderConfig.SaveConfig();
                                DialogBoxManager.Notification($"{dispName} height set to {val:F2}");
                            }
                            else DialogBoxManager.Notification("Invalid height (Max 4.0)");
                            ShowSkinHeightsMenu(page);
                        })),
                        new DialogButton("<b>Reset</b>", true, new UnityAction(() => {
                            if (SlenderConfig.Config.CustomSkinHeights != null && SlenderConfig.Config.CustomSkinHeights.ContainsKey(skinKey))
                            {
                                SlenderConfig.Config.CustomSkinHeights.Remove(skinKey);
                                SlenderConfig.SaveConfig();
                            }
                            DialogBoxManager.Notification($"{dispName} height reset to default");
                            ShowSkinHeightsMenu(page);
                        })),
                        new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowSkinHeightsMenu(page); }))
                    );
                    if (entryDlg != null)
                    {
                        entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                        ApplySlenderFont(entryDlg);
                    }
                })));
            }

            buttons.Add(new DialogButton("<b>Reset All Heights</b>", true, new UnityAction(() => {
                SlenderConfig.Config.CustomSkinHeights = new Dictionary<string, float>();
                SlenderConfig.SaveConfig();
                DialogBoxManager.Notification("All heights reset to default");
                ShowSkinHeightsMenu(page);
            })));

            if (page > 0)
                buttons.Add(new DialogButton("<b>Previous Page</b>", true, new UnityAction(() => { ShowSkinHeightsMenu(page - 1); })));
            
            if (page < totalPages - 1)
                buttons.Add(new DialogButton("<b>Next Page</b>", true, new UnityAction(() => { ShowSkinHeightsMenu(page + 1); })));

            buttons.Add(new DialogButton("<b>Back</b>", true, new UnityAction(() => { ShowSlenderSettingsMenu(); })));

            currentSettingsDialog = DialogBoxManager.Dialog($"<b>Skin Heights (Page {page + 1}/{totalPages})</b>", buttons.ToArray());

            if (currentSettingsDialog != null)
            {
                currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                ApplySlenderFont(currentSettingsDialog);
            }
        }
       public static void ShowSettingsMenu()
        {
            if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
            
            string configPath = Path.Combine(Environment.CurrentDirectory, "Mods", "SlenderConfig");
            
            currentSettingsDialog = DialogBoxManager.Dialog("<b>Slender Mod Settings</b>",
                new DialogButton("Page Settings", true, new UnityAction(() => { ShowPageSettingsMenu(); })),
                new DialogButton("Slender Settings", true, new UnityAction(() => { ShowSlenderSettingsMenu(); })),
                new DialogButton("Open Config", true, new UnityAction(() => 
                {
                    if (!Directory.Exists(configPath)) Directory.CreateDirectory(configPath);
                    Application.OpenURL("file://" + configPath);
                })),
                new DialogButton("<color=red>Reset Config</color>", true, new UnityAction(() => {
                    SlenderConfig.Config = new SlenderConfig.ConfigData();
                    SlenderConfig.SaveConfig();
                    
                    JeffConfig.Config = new JeffConfig.JeffConfigData();
                    JeffConfig.SaveConfig();
                    
                    DialogBoxManager.Notification("All settings reset to default.");
                    ShowSettingsMenu();
                })),
                new DialogButton("Close", true, new UnityAction(() => {
                    if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                }))
            );
            
            if (currentSettingsDialog != null) 
            {
                currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                ApplySlenderFont(currentSettingsDialog);
            }
        }
        public static void ShowHHISettings(HungryHomeInvaderStats stats)
{
    if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);

    currentSettingsDialog = DialogBoxManager.Dialog("<b>Invader Settings</b>",
        new DialogButton($"<size=85%><b>Weiner Shooter: {(stats.shooterEnabled ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
            stats.shooterEnabled = !stats.shooterEnabled;
            ShowHHISettings(stats);
        })),
        new DialogButton("<size=85%><b>Set Speed Multiplier</b></size>", true, new UnityAction(() => {
            DialogBox entryDlg = null;
            entryDlg = DialogBoxManager.TextEntry("<b>Projectile Speed Multiplier</b>", stats.speedMultiplier.ToString("F1"),
                new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                    if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f) {
                        stats.speedMultiplier = val;
                        DialogBoxManager.Notification("Speed set to " + val);
                    }
                    ShowHHISettings(stats);
                })),
                new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowHHISettings(stats); }))
            );
            if (entryDlg != null) ApplySlenderFont(entryDlg);
        })),
        new DialogButton("<size=85%><b>Set Explosion Radius</b></size>", true, new UnityAction(() => {
            DialogBox entryDlg = null;
            entryDlg = DialogBoxManager.TextEntry("<b>Explosion Radius</b>\n(Not a multiplier. Default 25)", stats.explosionRadius.ToString("F1"),
                new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                    if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f) {
                        stats.explosionRadius = val;
                        DialogBoxManager.Notification("Radius set to " + val);
                    }
                    ShowHHISettings(stats);
                })),
                new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowHHISettings(stats); }))
            );
            if (entryDlg != null) ApplySlenderFont(entryDlg);
        })),
        new DialogButton("<size=85%><b>Set Force Multiplier</b></size>", true, new UnityAction(() => {
            DialogBox entryDlg = null;
            entryDlg = DialogBoxManager.TextEntry("<b>Force Multiplier</b>", stats.forceMultiplier.ToString("F1"),
                new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                    if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f) {
                        stats.forceMultiplier = val;
                        DialogBoxManager.Notification("Force set to " + val);
                    }
                    ShowHHISettings(stats);
                })),
                new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { ShowHHISettings(stats); }))
            );
            if (entryDlg != null) ApplySlenderFont(entryDlg);
        })),
        new DialogButton("<b>Close</b>", true, new UnityAction(() => {
            if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
        }))
    );

    if (currentSettingsDialog != null)
    {
        currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
        ApplySlenderFont(currentSettingsDialog);
    }
}
        public static string CurrentProxySkin = "Proxies/Skin0";
        public static void Main()
        {
            OnLoad();
            GameObject bgVid = GameObject.Find("BackgroundVideoPlank");
            if (bgVid != null)
            {
                UnityEngine.Object.Destroy(bgVid);
            }

            GameObject ogSkinBtn = new GameObject("OGSlenderSkinButton");
            var ogSkin = ogSkinBtn.AddComponent<CreateButtonOnTheThing>();
            ogSkin.CharName = "Slenderman <b><color=purple>U</color><color=red>R</color></b>";
            ogSkin.ModStringName = "OGSlenderSkin";
            ogSkin.filepath = "Slender/Skin";
            ogSkin.UseExpandButton = false; 
            ogSkin.SkinSuffixes = new List<string> { "0", "" }; 
            ogSkin.SkinDescriptions = new List<string> { "Always Watches, No Eyes", "Can't Run" };
            ogSkin.SkinNames = new List<string> { "Default", "Red Tie Alt" };
            ogSkin.SkinThumbnails = new List<Sprite> {
                ModAPI.LoadSprite("Sprites/Thumbnails/slenderthumb.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/redslenderthumb.png") 
            };
            ogSkin.TooltipTitle = "Slenderman <b><color=purple>U</color><color=red>R</color></b>";

           GameObject skinBtn = new GameObject("SlenderSkinButton");
            var slendSkin = skinBtn.AddComponent<CreateButtonOnTheThing>();
            slendSkin.CharName = "Slendermen <b><color=purple>U</color><color=red>R</color></b>";
            slendSkin.ModStringName = "SlenderSkin";
            slendSkin.filepath = "Slender/Skin";
            slendSkin.UseExpandButton = true;
            
            var slendSfxs = new List<string> { "1", "2", "3", "4", "5", "6", "7", "8", "9" }; 
            var slendDescs = new List<string> {
                "Collect all eight pages", 
                "I have plans for you Kate", 
                "probably the most known slenderman iteration", 
                "\"If I look at him he'll take me.\" - Morley Man from Morley Grove.", 
                "He gets in your head like a virus.",
                "\"we didn't want to go, we didn't want to kill them, but its persistent silence and outstretched arms horrified and comforted us at the same time...\"",
                "Kinderfresser",
                "\"They found people in the woods. These victims, Their organs were taken out. Put into plastic bags. \" - Description on what Slender and his Proxies does.",
                "Remodeled Design of Slender from Slender The Arrival"
            };
            var slendNms = new List<string> {
                "Slender - The Eight Pages",
                "Slender - Slender The Arrival",
                "Slenderman - Creepypasta",
                "Morley Man - Morley Grove",
                "Slenderman - 2018 Film",
                "Slenderman - Something Awful",
                "Slender - Slender Rising",
                "Slenderman - Proxy BlackboxTV Film",
                "Slender The Arrival Remake"
            };
            var slendThmbs = new List<Sprite> {
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin1.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin2.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin3.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin4.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin5.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin6.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin7.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin8.png"),
                ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin9.png")
            };

            if (SlenderConfig.Config != null && SlenderConfig.Config.WeinerUnlocked)
            {
                slendSfxs.Add("10");
                slendDescs.Add("He just wacked me with a warm weiner!");
                slendNms.Add("Hungry Home Invader");
                slendThmbs.Add(ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin10.png"));
            }

            if (SlenderConfig.Config != null && SlenderConfig.Config.PrankUnlocked)
            {
                slendSfxs.Add("11");
                slendDescs.Add("From Sa Wardenga's Slenderman Prank Video");
                slendNms.Add("Slenderman Prank");
                slendThmbs.Add(ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin11.png"));
            }

            slendSkin.SkinSuffixes = slendSfxs;
            slendSkin.SkinDescriptions = slendDescs;
            slendSkin.SkinNames = slendNms;
            slendSkin.SkinThumbnails = slendThmbs;
            slendSkin.TooltipTitle = "Slendermen <b><color=purple>U</color><color=red>R</color></b>";

            ModAPI.RegisterCategory("Slenderman", "Scary Tall And Slender Dude", ModAPI.LoadSprite("Sprites/Thumbnails/categorythumb.png"));
            ProxyRegistration.RegisterProxies();

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Plank"),
                NameOverride = "Slender Mod Settings",
                DescriptionOverride = "Spawn to open the Slender settings menu.",
                CategoryOverride = ModAPI.FindCategory("Slenderman"),
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Thumbnails/modsettingsthumb.png"),
                AfterSpawn = (Instance) =>
                {
                    ShowSettingsMenu();
                    UnityEngine.Object.Destroy(Instance);
                }
            });

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Stick"),
                NameOverride = "Slender Page <b><color=purple>U</color><color=red>R</color></b>",
                CategoryOverride = ModAPI.FindCategory("Slenderman"),
                DescriptionOverride = "Find my pages",
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Thumbnails/pagesthumb.png"),
                AfterSpawn = (Instance) =>
                {
                    if (Instance == null) return;
                    var sr = Instance.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.sprite = Mod.pageSprite;
                        if (Mod.noiseMaterial != null)
                        {
                            Material pageMat = new Material(Mod.noiseMaterial);
                            Action<float> updatePageMat = (newMult) =>
                            {
                                float intensity = 0.1f + (PageManager.PagesCollected * 0.05f);
                                pageMat.SetFloat("_Intensity", intensity);
                                pageMat.SetFloat("_Scale", 100f);
                                pageMat.SetFloat("_NoiseIntensity", intensity);
                                pageMat.SetFloat("_NoiseScale", 100f);
                            };
                            updatePageMat(1f);
                            SlenderGlobals.OnMultiplierChanged += updatePageMat;
                            var cleanup = Instance.GetComponent<SlenderCleanup>();
                            if (cleanup == null) cleanup = Instance.AddComponent<SlenderCleanup>();
                            cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updatePageMat;
                            sr.material = pageMat;
                        }
                    }
                    Instance.AddComponent<Page>();
                    var phys = Instance.GetComponent<PhysicalBehaviour>();
                    if (phys != null) phys.TrueInitialMass = 0.00001f;
                    var rb = Instance.GetComponent<Rigidbody2D>();
                    if (rb != null) rb.gravityScale = 0.5f;
                    if (phys != null) phys.Properties = ModAPI.FindPhysicalProperties("Soft");
                    Instance.FixColliders();
                }
            });
            
ModAPI.Register(new Modification()
{
    OriginalItem = ModAPI.FindSpawnable("Dynamite"), 
    NameOverride = "Warm Weiner <b><color=purple>U</color><color=red>R</color></b>",
    DescriptionOverride = "a weapon uses by hungry home invaders. Do not let it touch slenderman.",
    CategoryOverride = ModAPI.FindCategory("Explosives"),
    ThumbnailOverride = ModAPI.LoadSprite("Sprites/Thumbnails/wwt.png"), 
    AfterSpawn = (Instance) =>
    {
        foreach(var phys in Instance.GetComponentsInChildren<PhysicalBehaviour>()) 
        { 
            phys.SpawnSpawnParticles = false; 
        }
        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.0575f;
        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Soft");
        SpriteRenderer sr = Instance.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = Mod.weinerSprite; 
            sr.color = Color.white; 
        }
        Utils.FixColliders(Instance);
        Instance.transform.localScale = new Vector3(0.025f, 0.025f, 1f);

        Instance.AddComponent<weiner>();

        Instance.GetComponent<ExplosiveBehaviour>().Range = 25f;
        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 25f;
        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 250f;
        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 100f;
        Instance.GetComponent<ExplosiveBehaviour>().BigExplosion = false;
        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 0.05f;
        
        
        Instance.GetComponent<ExplosiveBehaviour>().OnExplode.AddListener(() =>
        {
            GameObject glowww = GameObject.Instantiate(ModAPI.FindSpawnable("Stick").Prefab, null);
            glowww.transform.position = Instance.transform.position;
            glowww.transform.rotation = Instance.transform.rotation;
            glowww.GetComponent<SpriteRenderer>().enabled = false;
            glowww.GetComponent<Rigidbody2D>().isKinematic = true;

            var physComponent = glowww.GetComponent<PhysicalBehaviour>();
            if (physComponent != null)
            {
                physComponent.Selectable = false;
                physComponent.Deletable = false;
            }

            foreach (var col in glowww.GetComponentsInChildren<Collider2D>())
            {
                col.enabled = false;
            }

            glowww.AddComponent<Optout>();

            var handler = glowww.AddComponent<DivineExplosionHandler>();
            handler.Detonate();
        });     
    }    
});
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Slenderman <b><color=purple>U</color><color=red>R</color></b>",
                DescriptionOverride = descriptions[UnityEngine.Random.Range(0, descriptions.Length)],
                CategoryOverride = ModAPI.FindCategory("Slenderman"),
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Thumbnails/slenderthumb.png"),
                AfterSpawn = (Instance) =>
                {
                    foreach(var phys in Instance.GetComponentsInChildren<PhysicalBehaviour>()) 
                    { 
                        phys.SpawnSpawnParticles = false; 
                    }

                    var person = Instance.GetComponent<PersonBehaviour>();
                    var head = Instance.transform.Find("Head").gameObject;
                    var up = Instance.transform.Find("Body/UpperBody").gameObject;
                    var mid = Instance.transform.Find("Body/MiddleBody").gameObject;
                    var low = Instance.transform.Find("Body/LowerBody").gameObject;
                    var uparmf = Instance.transform.Find("FrontArm/UpperArmFront").gameObject;
                    var uparmb = Instance.transform.Find("BackArm/UpperArm").gameObject;
                    var h1 = Instance.transform.Find("FrontArm/LowerArmFront").gameObject;
                    var h2 = Instance.transform.Find("BackArm/LowerArm").gameObject;
                    var upleg1 = Instance.transform.Find("FrontLeg/UpperLegFront").gameObject;
                    var upleg2 = Instance.transform.Find("BackLeg/UpperLeg").gameObject;
                    var leg1 = Instance.transform.Find("FrontLeg/LowerLegFront").gameObject;
                    var leg2 = Instance.transform.Find("BackLeg/LowerLeg").gameObject;
                    var foot1 = Instance.transform.Find("FrontLeg/FootFront").gameObject;
                    var foot2 = Instance.transform.Find("BackLeg/Foot").gameObject;

                    float pageMultiplier = SlenderGlobals.SlenderMultiplier;

                    CharacterUtilities.SetPersonSprites(Instance, Mod.OGSlenderSkin);
                    head.transform.localPosition = new Vector3(-0.0276f, 0.6094f, 0.0000f);
                    up.transform.localPosition = new Vector3(-0.0136f, 0.2393f, 0.0000f);
                    mid.transform.localPosition = new Vector3(0.0000f, 0.0000f, 0.0000f);
                    low.transform.localPosition = new Vector3(0.0001f, -0.3758f, 0.0000f);
                    uparmf.transform.localPosition = new Vector3(-0.0558f, -0.2940f, 0.0000f);
                    uparmb.transform.localPosition = new Vector3(-0.0438f, -0.2940f, 0.0000f);
                    h1.transform.localPosition = new Vector3(-0.0459f, -0.9017f, 0.0000f);
                    h2.transform.localPosition = new Vector3(-0.0444f, -0.9025f, 0.0000f);
                    upleg1.transform.localPosition = new Vector3(0.0422f, -0.7448f, 0.0000f);
                    upleg2.transform.localPosition = new Vector3(0.0422f, -0.7448f, 0.0000f);
                    leg1.transform.localPosition = new Vector3(0.0125f, -1.2471f, 0.0000f);
                    leg2.transform.localPosition = new Vector3(0.0125f, -1.2471f, 0.0000f);
                    foot1.transform.localPosition = new Vector3(0.0273f, -1.7597f, 0.0000f);
                    foot2.transform.localPosition = new Vector3(0.0273f, -1.7597f, 0.0000f);

                    uparmb.transform.localPosition = uparmf.transform.localPosition;
                    h2.transform.localPosition = h1.transform.localPosition;
                    upleg2.transform.localPosition = upleg1.transform.localPosition;
                    leg2.transform.localPosition = leg1.transform.localPosition;
                    foot2.transform.localPosition = foot1.transform.localPosition;

                    Vector3 centerOffset = mid.transform.localPosition;
                    foreach (var limb in person.Limbs)
                    {
                        limb.transform.localPosition -= centerOffset;
                    }

                    if (Mod.OGSlenderSkin == "Slender/Skin")
                    {
                        up.GetComponent<SpriteRenderer>().sprite = Mod.redTieSprite;
                    }

                    float baseHealth = 5000000f;
                    float baseDurability = 15f;
                    CharacterUtilities.SetPersonDurability(Instance, baseHealth, baseDurability);
                    CharacterUtilities.SetPersonMaterial(Instance, "Incredible");
                   CharacterUtilities.SuperHuman(Instance);
                    float ogHeight = 2.2f;
                    if (SlenderConfig.Config.CustomSkinHeights != null && SlenderConfig.Config.CustomSkinHeights.ContainsKey("Slender/Skin0"))
                    {
                        ogHeight = SlenderConfig.Config.CustomSkinHeights["Slender/Skin0"];
                    }
                    CharacterUtilities.SetPersonHeight(Instance, ogHeight);
                    Instance.AddComponent<ContextMenuFontFix>();

                    var cleanup = Instance.GetComponent<SlenderCleanup>();
                    if (cleanup == null) cleanup = Instance.AddComponent<SlenderCleanup>();

                    var ambientSource = Instance.AddComponent<AudioSource>();
                    ambientSource.clip = Mod.ambience;
                    ambientSource.loop = true;
                    ambientSource.spatialBlend = 0f;
                    ambientSource.volume = 0.5f;
                    ambientSource.minDistance = 1f;
                    ambientSource.maxDistance = 25f;
                    var global = UnityEngine.Object.FindObjectOfType<Global>();
                    if (global != null) ambientSource.outputAudioMixerGroup = global.SoundEffects;
                    Instance.AddComponent<AudioDistortionFilter>().distortionLevel = 0.3f;
                    ambientSource.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    Instance.AddComponent<SlenderAmbienceController>();
                    ambientSource.Play();

                   if (Mod.noiseMaterial != null)
                    {
                        var renderers = Instance.GetComponentsInChildren<SpriteRenderer>();
                        var matManager = Instance.AddComponent<EntityMaterialManager>();
                        matManager.staticMat = new Material(Mod.noiseMaterial);
                        matManager.originalMats = renderers.Select(r => r.material).ToArray();
                        matManager.renderers = renderers;

                        Action<float> updateSlenderMat = (newMult) =>
                        {
                            float intensity = 0.05f + (PageManager.PagesCollected * 0.01f);
                            matManager.staticMat.SetFloat("_Intensity", intensity);
                            matManager.staticMat.SetFloat("_Scale", 1f);
                            matManager.staticMat.SetFloat("_NoiseIntensity", intensity);
                            matManager.staticMat.SetFloat("_NoiseScale", 75f);
                        };
                        updateSlenderMat(1f);
                        SlenderGlobals.OnMultiplierChanged += updateSlenderMat;
                        cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateSlenderMat;
                    }

                    var immunity = Instance.AddComponent<SlenderImmunityToggler>();

                    if (pageMultiplier >= 5f)
                    {
                        foreach (var limb in person.Limbs)
                        {
                            if (!limb.gameObject.GetComponent<SlenderStats>())
                                limb.gameObject.AddComponent<SlenderStats>();
                        }
                    }


                     foreach (var Limb in person.Limbs)
                    {
                        Limb.gameObject.FixColliders();
                    }
                    var nocol = Instance.AddComponent<NoCollide>();
                    nocol.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                    nocol.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

                    bool isPrankSkin = Mod.SlenderSkin == "Slender/Skin11";

                    var damager1 = h1.AddComponent<damager>();
                    damager1.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    damager1.KnockbackForce = 0.5f * pageMultiplier;
                    damager1.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    damager1.isKick = false;
                    damager1.isSkin11 = false;

                    var damager2 = h2.AddComponent<damager>();
                    damager2.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    damager2.KnockbackForce = 0.5f * pageMultiplier;
                    damager2.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    damager2.isKick = false;
                    damager2.isSkin11 = false;

                    var kick = leg1.AddComponent<damager>();
                    kick.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick.KnockbackForce = 0.5f * pageMultiplier;
                    kick.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick.isKick = true;
                    kick.isSkin11 = false;

                    var kick2 = leg2.AddComponent<damager>();
                    kick2.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick2.KnockbackForce = 0.5f * pageMultiplier;
                    kick2.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick2.isKick = true;
                     kick2.isSkin11 = false;

                    var kick3 = foot1.AddComponent<damager>();
                    kick3.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick3.KnockbackForce = 0.5f * pageMultiplier;
                    kick3.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick3.isKick = true;
                     kick3.isSkin11 = false;

                    var kick4 = foot2.AddComponent<damager>();
                    kick4.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick4.KnockbackForce = 0.5f * pageMultiplier;
                    kick4.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick4.isKick = true;
                     kick4.isSkin11 = false;

                    var staticPresence = head.AddComponent<SlenderStatic>();
                    staticPresence.person = person;

                    var tp = head.AddComponent<Teleport>();
                    tp.user = Instance;

                    Tentacle tentacle = up.AddComponent<Tentacle>();
                    tentacle.MaxLength = tentacle.TentacleLength + (pageMultiplier - 1f);
                    tentacle.person = person;
                    tentacle.ownerRoot = Instance.transform.root;

                    up.AddComponent<TMC>().tentacle = tentacle;

                    Handacle handacle1 = uparmf.AddComponent<Handacle>();
                    handacle1.person = person;
                    handacle1.ownerRoot = Instance.transform.root;
                    handacle1.InitializeLimbs(h1, null);
                    uparmf.AddComponent<HandacleTMC>().handacle = handacle1;

                    Handacle handacle2 = uparmb.AddComponent<Handacle>();
                    handacle2.person = person;
                    handacle2.ownerRoot = Instance.transform.root;
                    handacle2.InitializeLimbs(h2, null);
                    uparmb.AddComponent<HandacleTMC>().handacle = handacle2;

                    var sharp1 = h1.AddComponent<LimbSharpToggler>();
                    var sharp2 = h2.AddComponent<LimbSharpToggler>();

                    var deathSequence = Instance.AddComponent<SlenderDeathSequence>();
                    deathSequence.ambientSource = ambientSource;
                    deathSequence.deathClip = Mod.slenderdeath;
                    var spawnEffect = head.AddComponent<SlenderSpawnEffect>();
                    
                    var abductionController = Instance.AddComponent<AbductionController>();

                    var armTake1 = h1.AddComponent<AbductionArm>();
                    armTake1.controller = abductionController;
                    var armTake2 = h2.AddComponent<AbductionArm>();
                    armTake2.controller = abductionController;
                    
                    var abilityMgr = Instance.AddComponent<SlenderAbilityManager>();
                    abilityMgr.person = person;
                    abilityMgr.d1 = damager1;
                    abilityMgr.d2 = damager2;
                    abilityMgr.k1 = kick;
                    abilityMgr.k2 = kick2;
                    abilityMgr.k3 = kick3;
                    abilityMgr.k4 = kick4;
                    abilityMgr.tentacle = tentacle;
                    abilityMgr.h1 = handacle1;
                    abilityMgr.h2 = handacle2;
                    abilityMgr.teleport = tp;
                    abilityMgr.abduction = abductionController;
                    abilityMgr.slenderStatic = staticPresence;
                    abilityMgr.sharp1 = sharp1;
                    abilityMgr.sharp2 = sharp2;
                    
                    var hotkeys = Instance.AddComponent<SlenderHotkeys>();
                    hotkeys.person = person;
                    hotkeys.lowerLimbs = new PhysicalBehaviour[] { leg1.GetComponent<PhysicalBehaviour>(), leg2.GetComponent<PhysicalBehaviour>(), foot1.GetComponent<PhysicalBehaviour>(), foot2.GetComponent<PhysicalBehaviour>() };
                    hotkeys.armLimbs = new PhysicalBehaviour[] { uparmf.GetComponent<PhysicalBehaviour>(), uparmb.GetComponent<PhysicalBehaviour>(), h1.GetComponent<PhysicalBehaviour>(), h2.GetComponent<PhysicalBehaviour>() };
                    hotkeys.torso = up.GetComponent<PhysicalBehaviour>();
                    hotkeys.head = head.GetComponent<PhysicalBehaviour>();
                    hotkeys.abductionController = abductionController;
                    hotkeys.tentacle = tentacle;
                    hotkeys.abilityMgr = abilityMgr;

                    var headPhys = head.GetComponent<PhysicalBehaviour>();
                    if (headPhys != null)
                    {
                        
                        var options = headPhys.ContextMenuOptions;
                        if (options != null && options.Buttons != null)
                        {
                            options.Buttons.Add(new ContextMenuButton(
                                "slenderVictimsMenu",
                                "<b>Victims</b>",
                                "<b>View and manage captured victims</b>",
                                new UnityAction[] { () => { abductionController.ShowVictimsMenu(); } }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderToggleDamage",
                                "<b>Toggle Damage</b>",
                                "<b>Toggle hand damage</b>",
                                new UnityAction[]
                                {
                                    () =>
                                    {
                                        if (abilityMgr != null)
                                        {
                                            abilityMgr.damagerAllowed = !abilityMgr.damagerAllowed;
                                            ModAPI.Notify(abilityMgr.damagerAllowed ? "Damage Enabled" : "Damage Disabled");
                                        }
                                    }
                                }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "cycleModeMenu",
                                "<b>Cycle Mode</b>",
                                "<b>Open Tentacle UI</b>",
                                new UnityAction[] { () => {
                                    if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    if (GameObject.Find("TentacleUICanvas") == null)
                                    {
                                        GameObject uiObj = new GameObject("TentacleUI");
                                        TentacleUIController ctrl = uiObj.AddComponent<TentacleUIController>();
                                        ctrl.tentacle = tentacle;
                                    }
                                } }
                            ));

                            Action showTentacleSettings = null;
                            Action showHandacleSettings = null;
                            Action showSicknessSettings = null;
                            Action showToggleAbilities = null;
                            Action showSlenderMenu = null;

                            showTentacleSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Tentacle Settings</b>",
                                    new DialogButton("<size=85%><b>Set Tentacle Length</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Length (1-48)</b>\n(Default: 3.0)", tentacle.TentacleLength.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val >= 1f && val <= 48f)
                                                {
                                                    tentacle.TentacleLength = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle length set to " + val.ToString("F1"));
                                                }
                                                else DialogBoxManager.Notification("Invalid length (1-48)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tentacle Count</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Count (1-24)</b>\n(Default: 6)", tentacle.TentacleCount.ToString(),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (int.TryParse(entryDlg.EnteredText, out int val) && val >= 1 && val <= 24)
                                                {
                                                    tentacle.TentacleCount = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle count set to " + val);
                                                }
                                                else DialogBoxManager.Notification("Invalid count (1-24)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tentacle Thickness</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Thickness</b>\n(Default: 0.15, Max: 2.0)", tentacle.TentacleThickness.ToString("F2"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f && val <= 2f)
                                                {
                                                    tentacle.TentacleThickness = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle thickness set to " + val.ToString("F2"));
                                                }
                                                else DialogBoxManager.Notification("Invalid thickness (Max 2.0)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Target Settings</b></size>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                        currentSettingsDialog = DialogBoxManager.Dialog("<b>Tentacle Target</b>",
                                            new DialogButton("<b>People</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.People;
                                                DialogBoxManager.Notification("Targeting: People");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Objects</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.Objects;
                                                DialogBoxManager.Notification("Targeting: Objects");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>All</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.All;
                                                DialogBoxManager.Notification("Targeting: All");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Back</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (currentSettingsDialog != null) 
                                        {
                                            currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(currentSettingsDialog);
                                        }
                                    })),
                                     new DialogButton($"<size=85%><b>Stretch To Target: {(tentacle.StretchToTarget ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                    tentacle.StretchToTarget = !tentacle.StretchToTarget;
                                    DialogBoxManager.Notification(tentacle.StretchToTarget ? "Stretch To Target Enabled" : "Stretch To Target Disabled");
                                    showTentacleSettings();
                                })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                           showHandacleSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Tendril Arms Settings</b>",
                                    new DialogButton("<size=85%><b>Set Tendril Length</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tendril Length (1-48)</b>", handacle1.HandacleLength.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val >= 1f && val <= 48f)
                                                {
                                                    handacle1.HandacleLength = val;
                                                    handacle2.HandacleLength = val;
                                                    handacle1.ApplySettings();
                                                    handacle2.ApplySettings();
                                                    DialogBoxManager.Notification("Tendril length set to " + val.ToString("F1"));
                                                }
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tendril Count</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tendril Count (1-24)</b>", handacle1.HandacleCount.ToString(),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (int.TryParse(entryDlg.EnteredText, out int val) && val >= 1 && val <= 24)
                                                {
                                                    handacle1.HandacleCount = val;
                                                    handacle2.HandacleCount = val;
                                                    handacle1.ApplySettings();
                                                    handacle2.ApplySettings();
                                                    DialogBoxManager.Notification("Tendril count set to " + val);
                                                }
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tendril Thickness</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tendril Thickness</b>", handacle1.HandacleThickness.ToString("F2"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f && val <= 2f)
                                                {
                                                    handacle1.HandacleThickness = val;
                                                    handacle2.HandacleThickness = val;
                                                    handacle1.ApplySettings();
                                                    handacle2.ApplySettings();
                                                    DialogBoxManager.Notification("Tendril thickness set to " + val.ToString("F2"));
                                                }
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Target Settings</b></size>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                        currentSettingsDialog = DialogBoxManager.Dialog("<b>Tendril Target</b>",
                                            new DialogButton("<b>People</b>", true, new UnityAction(() => {
                                                handacle1.CurrentTargetType = Handacle.TargetType.People;
                                                handacle2.CurrentTargetType = Handacle.TargetType.People;
                                                DialogBoxManager.Notification("Tendrils Targeting: People");
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Objects</b>", true, new UnityAction(() => {
                                                handacle1.CurrentTargetType = Handacle.TargetType.Objects;
                                                handacle2.CurrentTargetType = Handacle.TargetType.Objects;
                                                DialogBoxManager.Notification("Tendrils Targeting: Objects");
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>All</b>", true, new UnityAction(() => {
                                                handacle1.CurrentTargetType = Handacle.TargetType.All;
                                                handacle2.CurrentTargetType = Handacle.TargetType.All;
                                                DialogBoxManager.Notification("Tendrils Targeting: All");
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Back</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (currentSettingsDialog != null) 
                                        {
                                            currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(currentSettingsDialog);
                                        }
                                    })),
                                    new DialogButton($"<size=85%><b>Stretch To Target: {(handacle1.StretchToTarget ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        bool newState = !handacle1.StretchToTarget;
                                        handacle1.StretchToTarget = newState;
                                        handacle2.StretchToTarget = newState;
                                        DialogBoxManager.Notification(newState ? "Stretch To Target Enabled" : "Stretch To Target Disabled");
                                        showHandacleSettings();
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    Mod.ApplySlenderFont(currentSettingsDialog);
                                }
                            };
                            showSicknessSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Sickness Settings</b>",
                                    new DialogButton("<size=85%><b>Set Sickness Radius</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Sickness Radius</b>\n(Default: 35.0)", staticPresence.radius.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f)
                                                {
                                                    staticPresence.radius = val;
                                                    DialogBoxManager.Notification("Sickness Radius set to " + val.ToString("F1"));
                                                }
                                                else DialogBoxManager.Notification("Invalid radius");
                                                showSicknessSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showSicknessSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Sickness Power</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Sickness Power Multiplier</b>\n(Default: 1.0)", staticPresence.powerMultiplier.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f)
                                                {
                                                    staticPresence.powerMultiplier = val;
                                                    DialogBoxManager.Notification("Sickness Power set to " + val.ToString("F1") + "x");
                                                }
                                                else DialogBoxManager.Notification("Invalid power");
                                                showSicknessSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showSicknessSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            showToggleAbilities = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Toggle Abilities</b>",
                                    new DialogButton($"<size=85%><b>Damager: {(abilityMgr.damagerAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.damagerAllowed = !abilityMgr.damagerAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Tentacles: {(abilityMgr.tentaclesAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.tentaclesAllowed = !abilityMgr.tentaclesAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Tendril Arms: {(abilityMgr.handaclesAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.handaclesAllowed = !abilityMgr.handaclesAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Teleportation: {(abilityMgr.teleportAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.teleportAllowed = !abilityMgr.teleportAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Abduction: {(abilityMgr.abductionAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.abductionAllowed = !abilityMgr.abductionAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Slender Static: {(abilityMgr.staticAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.staticAllowed = !abilityMgr.staticAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Sharp Hands: {(abilityMgr.sharpAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.sharpAllowed = !abilityMgr.sharpAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Kicks: {(abilityMgr.kickAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.kickAllowed = !abilityMgr.kickAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            showSlenderMenu = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Slender Menu</b>",
                                    new DialogButton("<size=85%><b>Tentacle Settings</b></size>", true, new UnityAction(() => { showTentacleSettings(); })),
                                    new DialogButton("<size=85%><b>Tendril Arms Settings</b></size>", true, new UnityAction(() => { showHandacleSettings(); })),
                                    new DialogButton("<size=85%><b>Sickness Settings</b></size>", true, new UnityAction(() => { showSicknessSettings(); })),
                                    new DialogButton("<size=85%><b>Toggle Abilities</b></size>", true, new UnityAction(() => { showToggleAbilities(); })),
                                    new DialogButton($"<size=85%><b>Slender Immunity: {(immunity.immune ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        immunity.immune = !immunity.immune;
                                        DialogBoxManager.Notification(immunity.immune ? "Immunity Enabled" : "Immunity Disabled");
                                        showSlenderMenu();
                                    })),
                                    new DialogButton("<b>Close Menu</b>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            hotkeys.openSlenderMenu = showSlenderMenu;

                            hotkeys.openStaticIntensity = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog(
                                    "<b>Static Level</b>",
                                    new DialogButton(staticPresence.currentLevel == 0 ? "<color=green><b>Light</b></color>" : "<b>Light</b>", true, new UnityAction(() => { staticPresence.SetLevel(0); })),
                                    new DialogButton(staticPresence.currentLevel == 1 ? "<color=yellow><b>Medium</b></color>" : "<b>Medium</b>", true, new UnityAction(() => { staticPresence.SetLevel(1); })),
                                    new DialogButton(staticPresence.currentLevel == 2 ? "<color=red><b>Heavy</b></color>" : "<b>Heavy</b>", true, new UnityAction(() => { staticPresence.SetLevel(2); })),
                                    new DialogButton(staticPresence.currentLevel == 3 ? "<color=#FF00FF><b>Extreme</b></color>" : "<b>Extreme</b>", true, new UnityAction(() => { staticPresence.SetLevel(3); })),
                                    new DialogButton("<b>Close</b>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    }))
                                );
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderMenuMain",
                                "<b>Slender Menu</b>",
                                "<b>Open the main powers menu</b>",
                                new UnityAction[] { () => { showSlenderMenu(); } }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderStaticLevel",
                                "<b>Slender Static Intensity</b>",
                                "<b>Change the intensity of the static camera shake and effect</b>",
                                new UnityAction[] { () => { hotkeys.openStaticIntensity(); } }
                            ));
                        }
                    }

                     
                    Action<float> updateStats = (newMult) =>
                    {
                        float safeMult = Mathf.Min(newMult, 10f);

                        damager1.DamagePerVelocity = Mathf.Min((baseHealth * 0.05f) * newMult, baseHealth * 2.5f);
                        damager1.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        damager1.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        damager2.DamagePerVelocity = Mathf.Min((baseHealth * 0.05f) * newMult, baseHealth * 2.5f);
                        damager2.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        damager2.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        kick2.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick2.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick2.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick3.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick3.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick3.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick4.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick4.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick4.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        tentacle.MaxLength = Mathf.Min(tentacle.TentacleLength + (newMult - 1f), 48f);
                        handacle1.MaxLength = Mathf.Min(handacle1.HandacleLength + (newMult - 1f), 48f);
                        handacle2.MaxLength = Mathf.Min(handacle2.HandacleLength + (newMult - 1f), 48f);

                        if (person != null)
                        {
                            foreach (var limbBehaviour in person.Limbs)
                            {
                                limbBehaviour.Health = baseHealth;
                                limbBehaviour.InitialHealth = baseHealth;

                                if (newMult >= 5f)
                                {
                                    var stats = limbBehaviour.gameObject.GetComponent<SlenderStats>();
                                    if (stats == null)
                                        stats = limbBehaviour.gameObject.AddComponent<SlenderStats>();
                                    else
                                        stats.UpdateDynamicStats(newMult);
                                }
                            }
                        }
                    };
                    SlenderGlobals.OnMultiplierChanged += updateStats;
                    cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateStats;
                }
            });

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Slendermen <b><color=purple>U</color><color=red>R</color></b>",
                DescriptionOverride = "Collect all eight pages",
                CategoryOverride = ModAPI.FindCategory("Slenderman"),
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Thumbnails/SkinThumb/Skin1.png"),
                AfterSpawn = (Instance) =>
                {
                    foreach(var phys in Instance.GetComponentsInChildren<PhysicalBehaviour>()) 
                    { 
                        phys.SpawnSpawnParticles = false; 
                    }

                    var person = Instance.GetComponent<PersonBehaviour>();
                    var head = Instance.transform.Find("Head").gameObject;
                    var up = Instance.transform.Find("Body/UpperBody").gameObject;
                    var mid = Instance.transform.Find("Body/MiddleBody").gameObject;
                    var low = Instance.transform.Find("Body/LowerBody").gameObject;
                    var uparmf = Instance.transform.Find("FrontArm/UpperArmFront").gameObject;
                    var uparmb = Instance.transform.Find("BackArm/UpperArm").gameObject;
                    var h1 = Instance.transform.Find("FrontArm/LowerArmFront").gameObject;
                    var h2 = Instance.transform.Find("BackArm/LowerArm").gameObject;
                    var upleg1 = Instance.transform.Find("FrontLeg/UpperLegFront").gameObject;
                    var upleg2 = Instance.transform.Find("BackLeg/UpperLeg").gameObject;
                    var leg1 = Instance.transform.Find("FrontLeg/LowerLegFront").gameObject;
                    var leg2 = Instance.transform.Find("BackLeg/LowerLeg").gameObject;
                    var foot1 = Instance.transform.Find("FrontLeg/FootFront").gameObject;
                    var foot2 = Instance.transform.Find("BackLeg/Foot").gameObject;

                    float pageMultiplier = SlenderGlobals.SlenderMultiplier;
                    float baseHealth = 100000f;
                    float baseDurability = 2.5f;
                    float scaleHeight = 2.2f;
                    CharacterUtilities.SetPersonSprites(Instance, Mod.SlenderSkin);
                    
                    if (Mod.SlenderSkin == "Slender/Skin11")
                    {
                        head.transform.localPosition = new Vector3(1.0002f, 0.8681f, 0.0000f);
                        up.transform.localPosition = new Vector3(1.0146f, 0.4844f, 0.0000f);
                        mid.transform.localPosition = new Vector3(1.0011f, 0.1710f, 0.0000f);
                        low.transform.localPosition = new Vector3(1.0311f, 0.0179f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.9450f, -0.0505f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.9326f, -0.9349f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(1.0038f, -0.3980f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.9741f, -0.9003f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.9452f, -1.4400f, 0.0000f);

                        baseHealth = 50000000f;
                        baseDurability = 50f;
                        scaleHeight = 2.5f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin10")
                    {
                        head.transform.localPosition = new Vector3(-2.2028f, 0.0906f, 0.0000f);
                        up.transform.localPosition = new Vector3(-2.1641f, -0.2232f, 0.0000f);
                        mid.transform.localPosition = new Vector3(-2.2069f, -0.4983f, 0.0000f);
                        low.transform.localPosition = new Vector3(-2.2068f, -0.7986f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-2.2340f, -0.8901f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-2.2202f, -1.2231f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(-2.2065f, -1.1145f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(-2.2071f, -1.5350f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(-2.2220f, -1.7762f, 0.0000f);

                        baseHealth = 50000f;
                        baseDurability = 1f;
                        scaleHeight = 1.75f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin9")
                    {
                        head.transform.localPosition = new Vector3(-0.0067f, 0.7795f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.0108f, 0.3807f, 0.0000f);
                        mid.transform.localPosition = new Vector3(-0.0009f, -0.0095f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.0565f, -0.2433f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-0.0159f, -0.1531f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(-0.0179f, -0.1551f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-0.0183f, -0.7669f, 0.0000f);
                        h2.transform.localPosition = new Vector3(-0.0192f, -0.7660f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.0564f, -0.5556f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.0564f, -0.5556f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.0559f, -0.9797f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.0559f, -0.9797f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0572f, -1.3485f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.0572f, -1.3485f, 0.0000f);

                        baseHealth = 500000f;
                        baseDurability = 5f;
                        scaleHeight = 2.4f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin8")
                    {
                        head.transform.localPosition = new Vector3(0.5945f, 0.6178f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.6385f, 0.2757f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.6242f, -0.0069f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.6529f, -0.2623f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.5530f, -0.3039f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(0.5512f, -0.3038f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.5955f, -0.9324f, 0.0000f);
                        h2.transform.localPosition = new Vector3(0.5955f, -0.9324f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.6252f, -0.6497f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.6252f, -0.6497f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.6825f, -1.1911f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.6825f, -1.1911f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.6830f, -1.5037f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.6830f, -1.5037f, 0.0000f);

                        baseHealth = 100000f;
                        baseDurability = 1.1f;
                        scaleHeight = 2.2f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin7")
                    {
                        head.transform.localPosition = new Vector3(-0.0137f, 0.5679f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.0150f, 0.2399f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.0020f, -0.0156f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.0021f, -0.3866f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-0.0416f, -0.2971f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(-0.0416f, -0.2971f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-0.0429f, -0.9109f, 0.0000f);
                        h2.transform.localPosition = new Vector3(-0.0434f, -0.9121f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(-0.0153f, -0.7168f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(-0.0153f, -0.7168f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(-0.0422f, -1.2432f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(-0.0422f, -1.2432f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0147f, -1.6423f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.0147f, -1.6423f, 0.0000f);

                        baseHealth = 100000f;
                        baseDurability = 1.1f;
                        scaleHeight = 2.2f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin6")
                    {
                        head.transform.localPosition = new Vector3(0.0009f, 0.6892f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.0015f, 0.2696f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.0019f, -0.0105f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.0019f, -0.2430f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-0.0400f, -0.1900f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(-0.0400f, -0.1900f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-0.0252f, -0.7936f, 0.0000f);
                        h2.transform.localPosition = new Vector3(-0.0252f, -0.7936f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.0161f, -0.6125f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.0161f, -0.6125f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.0305f, -1.0963f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.0305f, -1.0963f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0865f, -1.3200f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.0865f, -1.3200f, 0.0000f);

                        baseHealth = 250000f;
                        baseDurability = 2.25f;
                        scaleHeight = 2.2f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin5")
                    {
                        head.transform.localPosition = new Vector3(0.5227f, 0.6165f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.5400f, 0.2164f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.5266f, -0.0093f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.5822f, -0.4203f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.4992f, -0.3025f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(0.4992f, -0.3025f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.4701f, -0.9657f, 0.0000f);
                        h2.transform.localPosition = new Vector3(0.4701f, -0.9657f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.5535f, -0.7373f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.5535f, -0.7373f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.5513f, -1.2482f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.5513f, -1.2482f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.5803f, -1.5873f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.5803f, -1.5873f, 0.0000f);

                        baseHealth = 1000000f;
                        baseDurability = 10f;
                        scaleHeight = 2.2f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin4")
                    {
                        head.transform.localPosition = new Vector3(0.8102f, 0.6819f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.7966f, 0.3120f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.8392f, -0.0311f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.8391f, -0.3876f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.7251f, -0.2248f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(0.7251f, -0.2248f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.7251f, -1.3242f, 0.0000f);
                        h2.transform.localPosition = new Vector3(0.7251f, -1.3242f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.8683f, -0.9612f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.8683f, -0.9612f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.8536f, -1.6012f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.8536f, -1.6012f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.8238f, -1.8970f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.8238f, -1.8970f, 0.0000f); 

                        baseHealth = 10000000f;
                        baseDurability = 20f;
                        scaleHeight = 2.8f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin3")
                    {
                        head.transform.localPosition = new Vector3(0.0018f, 0.7200f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.0158f, 0.3514f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.0014f, -0.0275f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.0015f, -0.2845f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(-0.0381f, -0.2058f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(-0.0381f, -0.2058f, 0.0000f);
                        h1.transform.localPosition = new Vector3(-0.0234f, -0.9042f, 0.0000f);
                        h2.transform.localPosition = new Vector3(-0.0234f, -0.9042f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.0154f, -0.5424f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.0154f, -0.5424f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.0432f, -1.1262f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.0432f, -1.1262f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0432f, -1.5106f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.0432f, -1.5106f, 0.0000f);

                        baseHealth = 750000f;
                        baseDurability = 7.5f;
                        scaleHeight = 2.35f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin2")
                    {
                        head.transform.localPosition = new Vector3(0.9698f, 0.7159f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.9845f, 0.3442f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.9693f, 0.0013f, 0.0000f);
                        low.transform.localPosition = new Vector3(0.9406f, -0.2962f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.9409f, -0.3212f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(0.9411f, -0.3176f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.9397f, -0.8725f, 0.0000f);
                        h2.transform.localPosition = new Vector3(0.9403f, -0.8689f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.9410f, -0.5255f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.9410f, -0.5255f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.9276f, -1.0633f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.9276f, -1.0633f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.8992f, -1.4905f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.8992f, -1.4905f, 0.0000f);

                        baseHealth = 500000f;
                        baseDurability = 5f;
                        scaleHeight = 2.25f;
                    }
                    else if (Mod.SlenderSkin == "Slender/Skin1")
                    {
                        head.transform.localPosition = new Vector3(0.0204f, 0.6348f, 0.0000f);
                        up.transform.localPosition = new Vector3(0.0029f, 0.3038f, 0.0000f);
                        mid.transform.localPosition = new Vector3(0.0321f, 0.0197f, 0.0000f);
                        low.transform.localPosition = new Vector3(-0.0118f, -0.2614f, 0.0000f);
                        uparmf.transform.localPosition = new Vector3(0.0177f, -0.3708f, 0.0000f);
                        uparmb.transform.localPosition = new Vector3(0.0177f, -0.3708f, 0.0000f);
                        h1.transform.localPosition = new Vector3(0.0176f, -1.0175f, 0.0000f);
                        h2.transform.localPosition = new Vector3(0.0176f, -1.0175f, 0.0000f);
                        upleg1.transform.localPosition = new Vector3(0.0086f, -0.7114f, 0.0000f);
                        upleg2.transform.localPosition = new Vector3(0.0086f, -0.7114f, 0.0000f);
                        leg1.transform.localPosition = new Vector3(0.0091f, -1.1392f, 0.0000f);
                        leg2.transform.localPosition = new Vector3(0.0091f, -1.1392f, 0.0000f);
                        foot1.transform.localPosition = new Vector3(0.0222f, -1.3923f, 0.0000f);
                        foot2.transform.localPosition = new Vector3(0.0222f, -1.3923f, 0.0000f);

                        baseHealth = 500000f;
                        baseDurability = 5f;
                        scaleHeight = 1.7f;
                    }

                    uparmb.transform.localPosition = uparmf.transform.localPosition;
                    h2.transform.localPosition = h1.transform.localPosition;
                    upleg2.transform.localPosition = upleg1.transform.localPosition;
                    leg2.transform.localPosition = leg1.transform.localPosition;
                    foot2.transform.localPosition = foot1.transform.localPosition;

                    Vector3 centerOffset = mid.transform.localPosition;
                    foreach (var limb in person.Limbs)
                    {
                        limb.transform.localPosition -= centerOffset;
                    }

                    CharacterUtilities.SetPersonDurability(Instance, baseHealth, baseDurability);
                    CharacterUtilities.SetPersonMaterial(Instance, "Incredible");
                    CharacterUtilities.SuperHuman(Instance);
                    if (SlenderConfig.Config.CustomSkinHeights != null && SlenderConfig.Config.CustomSkinHeights.ContainsKey(Mod.SlenderSkin))
                    {
                        scaleHeight = SlenderConfig.Config.CustomSkinHeights[Mod.SlenderSkin];
                    }
                    CharacterUtilities.SetPersonHeight(Instance, scaleHeight);
                    Instance.AddComponent<ContextMenuFontFix>();
                    var spawnEffect = head.AddComponent<SlenderSpawnEffect>();

                    var cleanup = Instance.GetComponent<SlenderCleanup>();
                    if (cleanup == null) cleanup = Instance.AddComponent<SlenderCleanup>();

                    var ambientSource = Instance.AddComponent<AudioSource>();
                    ambientSource.clip = Mod.ambience;
                    ambientSource.loop = true;
                    ambientSource.spatialBlend = 0f;
                    ambientSource.volume = 0.5f;
                    ambientSource.minDistance = 1f;
                    ambientSource.maxDistance = 25f;
                    var global = UnityEngine.Object.FindObjectOfType<Global>();
                    if (global != null) ambientSource.outputAudioMixerGroup = global.SoundEffects;
                    Instance.AddComponent<AudioDistortionFilter>().distortionLevel = 0.3f;
                    ambientSource.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
                    Instance.AddComponent<SlenderAmbienceController>();
                    ambientSource.Play();
                    
                    SpriteRenderer upperRenderer = up.GetComponent<SpriteRenderer>();
                    bool tieToggled = false;
                    Sprite originalSkin3Upper = upperRenderer.sprite;

                    if (Mod.noiseMaterial != null)
                    {
                        var renderers = Instance.GetComponentsInChildren<SpriteRenderer>();
                        var matManager = Instance.AddComponent<EntityMaterialManager>();
                        matManager.staticMat = new Material(Mod.noiseMaterial);
                        matManager.originalMats = renderers.Select(r => r.material).ToArray();
                        matManager.renderers = renderers;

                        Action<float> updateSlenderMat = (newMult) =>
                        {
                            float intensity = 0.05f + (PageManager.PagesCollected * 0.01f);
                            matManager.staticMat.SetFloat("_Intensity", intensity);
                            matManager.staticMat.SetFloat("_Scale", 1f);
                            matManager.staticMat.SetFloat("_NoiseIntensity", intensity);
                            matManager.staticMat.SetFloat("_NoiseScale", 75f);
                        };
                        updateSlenderMat(1f);
                        SlenderGlobals.OnMultiplierChanged += updateSlenderMat;
                        cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateSlenderMat;
                    }

                    var immunity = Instance.AddComponent<SlenderImmunityToggler>();

                    if (pageMultiplier >= 5f)
                    {
                        foreach (var limb in person.Limbs)
                        {
                            if (!limb.gameObject.GetComponent<SlenderStats>())
                                limb.gameObject.AddComponent<SlenderStats>();
                        }
                    }

                    foreach (var Limb in person.Limbs)
                    {
                        Limb.gameObject.FixColliders();
                    }
                    var nocol = Instance.AddComponent<NoCollide>();
                    nocol.NoCollideSetA = Instance.GetComponentsInChildren<Collider2D>();
                    nocol.NoCollideSetB = Instance.GetComponentsInChildren<Collider2D>();

bool isPrankSkin = Mod.SlenderSkin == "Slender/Skin11";

                    var damager1 = h1.AddComponent<damager>();
                    damager1.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    damager1.KnockbackForce = 0.5f * pageMultiplier;
                    damager1.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    damager1.isSkin11 = isPrankSkin;
                    damager1.isKick = false;

                    var damager2 = h2.AddComponent<damager>();
                    damager2.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    damager2.KnockbackForce = 0.5f * pageMultiplier;
                    damager2.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    damager2.isSkin11 = isPrankSkin;
                    damager2.isKick = false;

                    var kick = leg1.AddComponent<damager>();
                    kick.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick.KnockbackForce = 0.5f * pageMultiplier;
                    kick.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick.isSkin11 = isPrankSkin;
                    kick.isKick = true;

                    var kick2 = leg2.AddComponent<damager>();
                    kick2.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick2.KnockbackForce = 0.5f * pageMultiplier;
                    kick2.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick2.isSkin11 = isPrankSkin;
                    kick2.isKick = true;

                    var kick3 = foot1.AddComponent<damager>();
                    kick3.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick3.KnockbackForce = 0.5f * pageMultiplier;
                    kick3.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick3.isSkin11 = isPrankSkin;
                    kick3.isKick = true;

                    var kick4 = foot2.AddComponent<damager>();
                    kick4.DamagePerVelocity = (baseHealth * 0.01f) * pageMultiplier;
                    kick4.KnockbackForce = 0.5f * pageMultiplier;
                    kick4.CrushChanceMultiplier = 0.01f * pageMultiplier;
                    kick4.isSkin11 = isPrankSkin;
                    kick4.isKick = true;


                    var staticPresence = head.AddComponent<SlenderStatic>();
                    staticPresence.person = person;

                    var tp = head.AddComponent<Teleport>();
                    tp.user = Instance;

                    Tentacle tentacle = up.AddComponent<Tentacle>();
                    tentacle.MaxLength = tentacle.TentacleLength + (pageMultiplier - 1f);
                    tentacle.person = person;
                    tentacle.ownerRoot = Instance.transform.root;

                    up.AddComponent<TMC>().tentacle = tentacle;

                    Handacle handacle1 = uparmf.AddComponent<Handacle>();
                    handacle1.person = person;
                    handacle1.ownerRoot = Instance.transform.root;
                    handacle1.InitializeLimbs(h1, null);
                    uparmf.AddComponent<HandacleTMC>().handacle = handacle1;

                    Handacle handacle2 = uparmb.AddComponent<Handacle>();
                    handacle2.person = person;
                    handacle2.ownerRoot = Instance.transform.root;
                    handacle2.InitializeLimbs(h2, null);
                    uparmb.AddComponent<HandacleTMC>().handacle = handacle2;

                    var sharp1 = h1.AddComponent<LimbSharpToggler>();
                    var sharp2 = h2.AddComponent<LimbSharpToggler>();

                    var deathSequence = Instance.AddComponent<SlenderDeathSequence>();
                    deathSequence.ambientSource = ambientSource;
                    deathSequence.deathClip = Mod.slenderdeath;
                    
                    var abductionController = Instance.AddComponent<AbductionController>();

                    var armTake1 = h1.AddComponent<AbductionArm>();
                    armTake1.controller = abductionController;
                    var armTake2 = h2.AddComponent<AbductionArm>();
                    armTake2.controller = abductionController;
                    
                    var abilityMgr = Instance.AddComponent<SlenderAbilityManager>();
                    abilityMgr.person = person;
                    abilityMgr.d1 = damager1;
                    abilityMgr.d2 = damager2;
                    abilityMgr.k1 = kick;
                    abilityMgr.k2 = kick2;
                    abilityMgr.k3 = kick3;
                    abilityMgr.k4 = kick4;
                    abilityMgr.tentacle = tentacle;
                    abilityMgr.h1 = handacle1;
                    abilityMgr.h2 = handacle2;
                    abilityMgr.teleport = tp;
                    abilityMgr.abduction = abductionController;
                    abilityMgr.slenderStatic = staticPresence;
                    abilityMgr.sharp1 = sharp1;
                    abilityMgr.sharp2 = sharp2;
                    
                    var hotkeys = Instance.AddComponent<SlenderHotkeys>();
                    hotkeys.person = person;
                    hotkeys.lowerLimbs = new PhysicalBehaviour[] { leg1.GetComponent<PhysicalBehaviour>(), leg2.GetComponent<PhysicalBehaviour>(), foot1.GetComponent<PhysicalBehaviour>(), foot2.GetComponent<PhysicalBehaviour>() };
                    hotkeys.armLimbs = new PhysicalBehaviour[] { uparmf.GetComponent<PhysicalBehaviour>(), uparmb.GetComponent<PhysicalBehaviour>(), h1.GetComponent<PhysicalBehaviour>(), h2.GetComponent<PhysicalBehaviour>() };
                    hotkeys.torso = up.GetComponent<PhysicalBehaviour>();
                    hotkeys.head = head.GetComponent<PhysicalBehaviour>();
                    hotkeys.abductionController = abductionController;
                    hotkeys.tentacle = tentacle;
                    hotkeys.abilityMgr = abilityMgr;
                    if (Mod.SlenderSkin == "Slender/Skin10")
                    {
                        var shooter = h1.gameObject.AddComponent<WeinerShooter>();
                        var shooter2 = h2.gameObject.AddComponent<WeinerShooter>();
                        var hhiStats = head.gameObject.AddComponent<HungryHomeInvaderStats>();
                        var fly = mid.gameObject.AddComponent<SFlight>();
                    }
                    var headPhys = head.GetComponent<PhysicalBehaviour>();
                    if (headPhys != null)
                    {
                        var options = headPhys.ContextMenuOptions;
                        if (options != null && options.Buttons != null)
                        {

                              if (Mod.SlenderSkin == "Slender/Skin10")
                            {
                                var hhiStats = head.gameObject.GetComponent<HungryHomeInvaderStats>();

                                options.Buttons.Add(new ContextMenuButton(
                                    "invaderSettings",
                                    "<b>Invader Settings</b>",
                                    "<b>Configure Skin 10 Abilities</b>",
                                    new UnityAction[] { () => { ShowHHISettings(hhiStats); } }
                                ));
                            }

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderVictimsMenu",
                                "<b>Victims</b>",
                                "<b>View and manage captured victims</b>",
                                new UnityAction[] { () => { abductionController.ShowVictimsMenu(); } }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderToggleDamage",
                                "<b>Toggle Damage</b>",
                                "<b>Toggle hand damage</b>",
                                new UnityAction[]
                                {
                                    () =>
                                    {
                                        if (abilityMgr != null)
                                        {
                                            abilityMgr.damagerAllowed = !abilityMgr.damagerAllowed;
                                            ModAPI.Notify(abilityMgr.damagerAllowed ? "Damage Enabled" : "Damage Disabled");
                                        }
                                    }
                                }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "cycleModeMenu",
                                "<b>Cycle Mode</b>",
                                "<b>Open Tentacle UI</b>",
                                new UnityAction[] { () => {
                                    if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    if (GameObject.Find("TentacleUICanvas") == null)
                                    {
                                        GameObject uiObj = new GameObject("TentacleUI");
                                        TentacleUIController ctrl = uiObj.AddComponent<TentacleUIController>();
                                        ctrl.tentacle = tentacle;
                                    }
                                } }
                            ));

                            if (Mod.SlenderSkin == "Slender/Skin3")
                            {
                                options.Buttons.Add(new ContextMenuButton(
                                    "slenderToggleTie",
                                    "<b>Toggle Tie</b>",
                                    "<b>Toggle the upper body tie</b>",
                                    new UnityAction[]
                                    {
                                        () =>
                                        {
                                            if (upperRenderer != null)
                                            {
                                                tieToggled = !tieToggled;
                                                upperRenderer.sprite = tieToggled ? Mod.CPSTie : originalSkin3Upper;
                                                ModAPI.Notify("Tie toggled");
                                            }
                                        }
                                    }
                                ));
                            }

                            Action showTentacleSettings = null;
                            Action showHandacleSettings = null;
                            Action showSicknessSettings = null;
                            Action showToggleAbilities = null;
                            Action showSlenderMenu = null;

                            showTentacleSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Tentacle Settings</b>",
                                    new DialogButton("<size=85%><b>Set Tentacle Length</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Length (1-48)</b>\n(Default: 3.0)", tentacle.TentacleLength.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val >= 1f && val <= 48f)
                                                {
                                                    tentacle.TentacleLength = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle length set to " + val.ToString("F1"));
                                                }
                                                else DialogBoxManager.Notification("Invalid length (1-48)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tentacle Count</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Count (1-24)</b>\n(Default: 6)", tentacle.TentacleCount.ToString(),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (int.TryParse(entryDlg.EnteredText, out int val) && val >= 1 && val <= 24)
                                                {
                                                    tentacle.TentacleCount = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle count set to " + val);
                                                }
                                                else DialogBoxManager.Notification("Invalid count (1-24)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tentacle Thickness</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tentacle Thickness</b>\n(Default: 0.15, Max: 2.0)", tentacle.TentacleThickness.ToString("F2"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f && val <= 2f)
                                                {
                                                    tentacle.TentacleThickness = val;
                                                    tentacle.ApplySettings();
                                                    DialogBoxManager.Notification("Tentacle thickness set to " + val.ToString("F2"));
                                                }
                                                else DialogBoxManager.Notification("Invalid thickness (Max 2.0)");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Target Settings</b></size>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                        currentSettingsDialog = DialogBoxManager.Dialog("<b>Tentacle Target</b>",
                                            new DialogButton("<b>People</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.People;
                                                DialogBoxManager.Notification("Targeting: People");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Objects</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.Objects;
                                                DialogBoxManager.Notification("Targeting: Objects");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>All</b>", true, new UnityAction(() => {
                                                tentacle.CurrentTargetType = Tentacle.TargetType.All;
                                                DialogBoxManager.Notification("Targeting: All");
                                                showTentacleSettings();
                                            })),
                                            new DialogButton("<b>Back</b>", true, new UnityAction(() => { showTentacleSettings(); }))
                                        );
                                        if (currentSettingsDialog != null) 
                                        {
                                            currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(currentSettingsDialog);
                                        }
                                    })),
                                     new DialogButton($"<size=85%><b>Stretch To Target: {(tentacle.StretchToTarget ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                    tentacle.StretchToTarget = !tentacle.StretchToTarget;
                                    DialogBoxManager.Notification(tentacle.StretchToTarget ? "Stretch To Target Enabled" : "Stretch To Target Disabled");
                                    showTentacleSettings();
                                })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                           showHandacleSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Tendril Arms Settings</b>",
                                    new DialogButton("<size=85%><b>Set Tendril Length</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tendril Length (1-48)</b>", handacle1.HandacleLength.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val >= 1f && val <= 48f)
                                                {
                                                    handacle1.HandacleLength = val;
                                                    handacle2.HandacleLength = val;
                                                    handacle1.ApplySettings();
                                                    handacle2.ApplySettings();
                                                    DialogBoxManager.Notification("Tendril length set to " + val.ToString("F1"));
                                                }
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tendril Count</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tendril Count (1-24)</b>", handacle1.HandacleCount.ToString(),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (int.TryParse(entryDlg.EnteredText, out int val) && val >= 1 && val <= 24)
                                                {
                                                    handacle1.HandacleCount = val;
                                                    handacle2.HandacleCount = val;
                                                    handacle1.ApplySettings();
                                                    handacle2.ApplySettings();
                                                    DialogBoxManager.Notification("Tendril count set to " + val);
                                                }
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Tendril Thickness</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Tendril Thickness</b>", handacle1.HandacleThickness.ToString("F2"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f && val <= 2f)
                                                {
                                                    handacle1.HandacleThickness = val;
                                                    handacle2.HandacleThickness = val;
                                                    handacle1.ApplySettings();
                                                    handacle2.ApplySettings();
                                                    DialogBoxManager.Notification("Tendril thickness set to " + val.ToString("F2"));
                                                }
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Target Settings</b></size>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                        currentSettingsDialog = DialogBoxManager.Dialog("<b>Tendril Target</b>",
                                            new DialogButton("<b>People</b>", true, new UnityAction(() => {
                                                handacle1.CurrentTargetType = Handacle.TargetType.People;
                                                handacle2.CurrentTargetType = Handacle.TargetType.People;
                                                DialogBoxManager.Notification("Tendrils Targeting: People");
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Objects</b>", true, new UnityAction(() => {
                                                handacle1.CurrentTargetType = Handacle.TargetType.Objects;
                                                handacle2.CurrentTargetType = Handacle.TargetType.Objects;
                                                DialogBoxManager.Notification("Tendrils Targeting: Objects");
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>All</b>", true, new UnityAction(() => {
                                                handacle1.CurrentTargetType = Handacle.TargetType.All;
                                                handacle2.CurrentTargetType = Handacle.TargetType.All;
                                                DialogBoxManager.Notification("Tendrils Targeting: All");
                                                showHandacleSettings();
                                            })),
                                            new DialogButton("<b>Back</b>", true, new UnityAction(() => { showHandacleSettings(); }))
                                        );
                                        if (currentSettingsDialog != null) 
                                        {
                                            currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(currentSettingsDialog);
                                        }
                                    })),
                                    new DialogButton($"<size=85%><b>Stretch To Target: {(handacle1.StretchToTarget ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        bool newState = !handacle1.StretchToTarget;
                                        handacle1.StretchToTarget = newState;
                                        handacle2.StretchToTarget = newState;
                                        DialogBoxManager.Notification(newState ? "Stretch To Target Enabled" : "Stretch To Target Disabled");
                                        showHandacleSettings();
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    Mod.ApplySlenderFont(currentSettingsDialog);
                                }
                            };
                            showSicknessSettings = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Sickness Settings</b>",
                                    new DialogButton("<size=85%><b>Set Sickness Radius</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Sickness Radius</b>\n(Default: 35.0)", staticPresence.radius.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f)
                                                {
                                                    staticPresence.radius = val;
                                                    DialogBoxManager.Notification("Sickness Radius set to " + val.ToString("F1"));
                                                }
                                                else DialogBoxManager.Notification("Invalid radius");
                                                showSicknessSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showSicknessSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<size=85%><b>Set Sickness Power</b></size>", true, new UnityAction(() => {
                                        DialogBox entryDlg = null;
                                        entryDlg = DialogBoxManager.TextEntry("<b>Sickness Power Multiplier</b>\n(Default: 1.0)", staticPresence.powerMultiplier.ToString("F1"),
                                            new DialogButton("<b>Set</b>", true, new UnityAction(() => {
                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val > 0f)
                                                {
                                                    staticPresence.powerMultiplier = val;
                                                    DialogBoxManager.Notification("Sickness Power set to " + val.ToString("F1") + "x");
                                                }
                                                else DialogBoxManager.Notification("Invalid power");
                                                showSicknessSettings();
                                            })),
                                            new DialogButton("<b>Cancel</b>", true, new UnityAction(() => { showSicknessSettings(); }))
                                        );
                                        if (entryDlg != null) 
                                        {
                                            entryDlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            ApplySlenderFont(entryDlg);
                                        }
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            showToggleAbilities = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Toggle Abilities</b>",
                                    new DialogButton($"<size=85%><b>Damager: {(abilityMgr.damagerAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.damagerAllowed = !abilityMgr.damagerAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Tentacles: {(abilityMgr.tentaclesAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.tentaclesAllowed = !abilityMgr.tentaclesAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Tendril Arms: {(abilityMgr.handaclesAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.handaclesAllowed = !abilityMgr.handaclesAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Teleportation: {(abilityMgr.teleportAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.teleportAllowed = !abilityMgr.teleportAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Abduction: {(abilityMgr.abductionAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.abductionAllowed = !abilityMgr.abductionAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Slender Static: {(abilityMgr.staticAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.staticAllowed = !abilityMgr.staticAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Sharp Hands: {(abilityMgr.sharpAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.sharpAllowed = !abilityMgr.sharpAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton($"<size=85%><b>Kicks: {(abilityMgr.kickAllowed ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        abilityMgr.kickAllowed = !abilityMgr.kickAllowed;
                                        showToggleAbilities();
                                    })),
                                    new DialogButton("<b>Back</b>", true, new UnityAction(() => { showSlenderMenu(); }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            showSlenderMenu = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                
                                currentSettingsDialog = DialogBoxManager.Dialog("<b>Slender Menu</b>",
                                    new DialogButton("<size=85%><b>Tentacle Settings</b></size>", true, new UnityAction(() => { showTentacleSettings(); })),
                                    new DialogButton("<size=85%><b>Tendril Arms Settings</b></size>", true, new UnityAction(() => { showHandacleSettings(); })),
                                    new DialogButton("<size=85%><b>Sickness Settings</b></size>", true, new UnityAction(() => { showSicknessSettings(); })),
                                    new DialogButton("<size=85%><b>Toggle Abilities</b></size>", true, new UnityAction(() => { showToggleAbilities(); })),
                                    new DialogButton($"<size=85%><b>Slender Immunity: {(immunity.immune ? "<color=green>ON</color>" : "<color=red>OFF</color>")}</b></size>", true, new UnityAction(() => {
                                        immunity.immune = !immunity.immune;
                                        DialogBoxManager.Notification(immunity.immune ? "Immunity Enabled" : "Immunity Disabled");
                                        showSlenderMenu();
                                    })),
                                    new DialogButton("<b>Close Menu</b>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    }))
                                );
                                
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            hotkeys.openSlenderMenu = showSlenderMenu;

                            hotkeys.openStaticIntensity = () =>
                            {
                                if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                currentSettingsDialog = DialogBoxManager.Dialog(
                                    "<b>Static Level</b>",
                                    new DialogButton(staticPresence.currentLevel == 0 ? "<color=green><b>Light</b></color>" : "<b>Light</b>", true, new UnityAction(() => { staticPresence.SetLevel(0); })),
                                    new DialogButton(staticPresence.currentLevel == 1 ? "<color=yellow><b>Medium</b></color>" : "<b>Medium</b>", true, new UnityAction(() => { staticPresence.SetLevel(1); })),
                                    new DialogButton(staticPresence.currentLevel == 2 ? "<color=red><b>Heavy</b></color>" : "<b>Heavy</b>", true, new UnityAction(() => { staticPresence.SetLevel(2); })),
                                    new DialogButton(staticPresence.currentLevel == 3 ? "<color=#FF00FF><b>Extreme</b></color>" : "<b>Extreme</b>", true, new UnityAction(() => { staticPresence.SetLevel(3); })),
                                    new DialogButton("<b>Close</b>", true, new UnityAction(() => {
                                        if (currentSettingsDialog != null) UnityEngine.Object.Destroy(currentSettingsDialog.gameObject);
                                    }))
                                );
                                if (currentSettingsDialog != null) 
                                {
                                    currentSettingsDialog.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                    ApplySlenderFont(currentSettingsDialog);
                                }
                            };

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderMenuMain",
                                "<b>Slender Menu</b>",
                                "<b>Open the main powers menu</b>",
                                new UnityAction[] { () => { showSlenderMenu(); } }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "slenderStaticLevel",
                                "<b>Slender Static Intensity</b>",
                                "<b>Change the intensity of the static camera shake and effect</b>",
                                new UnityAction[] { () => { hotkeys.openStaticIntensity(); } }
                            ));
                        }
                    }

                    
                    Action<float> updateStats = (newMult) =>
                    {
                        float safeMult = Mathf.Min(newMult, 10f);

                        damager1.DamagePerVelocity = Mathf.Min((baseHealth * 0.05f) * newMult, baseHealth * 2.5f);
                        damager1.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        damager1.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        damager2.DamagePerVelocity = Mathf.Min((baseHealth * 0.05f) * newMult, baseHealth * 2.5f);
                        damager2.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        damager2.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        kick2.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick2.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick2.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick3.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick3.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick3.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);

                        kick4.DamagePerVelocity = Mathf.Min((baseHealth * 0.01f) * newMult, baseHealth * 2.5f);
                        kick4.KnockbackForce = Mathf.Min(0.5f * newMult, 5f);
                        kick4.CrushChanceMultiplier = Mathf.Min(0.01f * newMult, 0.2f);
                        
                        tentacle.MaxLength = Mathf.Min(tentacle.TentacleLength + (newMult - 1f), 48f);
                        handacle1.MaxLength = Mathf.Min(handacle1.HandacleLength + (newMult - 1f), 48f);
                        handacle2.MaxLength = Mathf.Min(handacle2.HandacleLength + (newMult - 1f), 48f);

                        if (person != null)
                        {
                            foreach (var limbBehaviour in person.Limbs)
                            {
                                limbBehaviour.Health = baseHealth;
                                limbBehaviour.InitialHealth = baseHealth;

                                if (newMult >= 5f)
                                {
                                    var stats = limbBehaviour.gameObject.GetComponent<SlenderStats>();
                                    if (stats == null)
                                        stats = limbBehaviour.gameObject.AddComponent<SlenderStats>();
                                    else
                                        stats.UpdateDynamicStats(newMult);
                                }
                            }
                        }
                    };
                    SlenderGlobals.OnMultiplierChanged += updateStats;
                    cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateStats;
                }
            });

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Stick"),
                NameOverride = "Black Tie <b><color=purple>U</color><color=red>R</color></b>",
                CategoryOverride = ModAPI.FindCategory("Slenderman"),
                DescriptionOverride = "A black slender tie for a slender man",
                ThumbnailOverride = ModAPI.LoadSprite("Sprites/Thumbnails/tiethumb.png"),
                AfterSpawn = (Instance) =>
                {
                    if (Instance == null) return;
                    foreach(var phys in Instance.GetComponentsInChildren<PhysicalBehaviour>()) 
                    { 
                        phys.SpawnSpawnParticles = false; 
                    }

                    var sr = Instance.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.sprite = Mod.TieSprite;
                        if (Mod.noiseMaterial != null)
                        {
                            Material tieMat = new Material(Mod.noiseMaterial);
                            Action<float> updateTieMat = (newMult) =>
                            {
                                float intensity = 0.1f + (PageManager.PagesCollected * 0.05f);
                                tieMat.SetFloat("_Intensity", intensity);
                                tieMat.SetFloat("_Scale", 100f);
                                tieMat.SetFloat("_NoiseIntensity", intensity);
                                tieMat.SetFloat("_NoiseScale", 100f);
                            };
                            updateTieMat(1f);
                            SlenderGlobals.OnMultiplierChanged += updateTieMat;
                            var cleanup = Instance.GetComponent<SlenderCleanup>();
                            if (cleanup == null) cleanup = Instance.AddComponent<SlenderCleanup>();
                            cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateTieMat;
                            sr.material = tieMat;
                        }
                    }
                    var mainPhys = Instance.GetComponent<PhysicalBehaviour>();
                    if (mainPhys != null) mainPhys.TrueInitialMass = 0.00001f;
                    var rb = Instance.GetComponent<Rigidbody2D>();
                    if (rb != null) rb.gravityScale = 0.5f;
                    if (mainPhys != null) mainPhys.Properties = ModAPI.FindPhysicalProperties("Soft");
                    Instance.FixColliders();
                    Instance.AddComponent<BlackTieEffect>();
                }
            });
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Stick"),
                NameOverride = "Jeff The Killer <b><color=purple>U</color><color=red>R</color></b>",
                CategoryOverride = ModAPI.FindCategory("Entities"),
                DescriptionOverride = "So could you, Tell me how your sleeping easy? How you're only thinking of yourself? Show me how you jestify, Telling all your lies like second nature. Listen, mark my words one day. You will pay, You will pay. Karma's gonna come collect your debt",
                ThumbnailOverride = UnityEngine.Random.value > 0.5f ? Mod.jeffSprite : Mod.jeffSprite2,
                AfterSpawn = (Instance) =>
                {
                    if (Instance == null) return;
                    var sr = Instance.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.sprite = Mod.jeffSprite;
                        if (Mod.noiseMaterial != null)
                        {
                            Material jeffMat = new Material(Mod.noiseMaterial);
                            Action<float> updateJeffMat = (newMult) =>
                            {
                                float intensity = 0.5f;
                                jeffMat.SetFloat("_Intensity", intensity);
                                jeffMat.SetFloat("_Scale", 100f);
                                jeffMat.SetFloat("_NoiseIntensity", intensity);
                                jeffMat.SetFloat("_NoiseScale", 100f);
                            };
                            updateJeffMat(1f);
                            SlenderGlobals.OnMultiplierChanged += updateJeffMat;
                            var cleanup = Instance.GetComponent<SlenderCleanup>();
                            if (cleanup == null) cleanup = Instance.AddComponent<SlenderCleanup>();
                            cleanup.onDestroyAction += () => SlenderGlobals.OnMultiplierChanged -= updateJeffMat;
                            sr.material = jeffMat;
                        }
                    }
                    var phys = Instance.GetComponent<PhysicalBehaviour>();
                    Instance.transform.localScale = new Vector3(0.5f, 0.5f, 1f);
                    if (phys != null) phys.TrueInitialMass = 5f;
                    if (phys != null) phys.Properties = ModAPI.FindPhysicalProperties("Human");
                    Instance.FixColliders();
                    
                    var jeff = Instance.AddComponent<JeffTheKillerAI>();
                    jeff.jeffSprite1 = Mod.jeffSprite;
                    jeff.jeffSprite2 = Mod.jeffSprite2;
                    jeff.screamClip = Mod.scream;
                    jeff.stabClips = new AudioClip[] { Mod.stab, Mod.stab2, Mod.stab3 };

                    var physBeh = Instance.GetComponent<PhysicalBehaviour>();
                    if (physBeh != null)
                    {
                        var options = physBeh.ContextMenuOptions;
                        if (options != null && options.Buttons != null)
                        {
                            options.Buttons.Add(new ContextMenuButton(
                                "jeffToggleSprite",
                                "<b>Toggle Sprite</b>",
                                "<b>Switch between Jeff's two appearances</b>",
                                new UnityAction[]
                                {
                                    () =>
                                    {
                                        jeff.ToggleSprite();
                                    }
                                }
                            ));

                            options.Buttons.Add(new ContextMenuButton(
                                "jeffSettings",
                                "<b>Jeff Settings</b>",
                                "<b>Configure speed and detection range</b>",
                                new UnityAction[]
                                {
                                    () =>
                                    {
                                        var dlg = DialogBoxManager.Dialog(
                                            "<b>Jeff Settings</b>",
                                            new DialogButton("<b>Set Speed</b>", true, new UnityAction[]
                                            {
                                                () =>
                                                {
                                                    DialogBox entryDlg = null;
                                                    entryDlg = DialogBoxManager.TextEntry("<b>Speed (1-1000)</b>", JeffConfig.Config.Speed.ToString("F1"),
                                                        new DialogButton("<b>Set</b>", true, new UnityAction[]
                                                        {
                                                            () =>
                                                            {
                                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val >= 1f && val <= 1000f)
                                                                {
                                                                    JeffConfig.Config.Speed = val;
                                                                    JeffConfig.SaveConfig();
                                                                    DialogBoxManager.Notification("Speed set to " + val.ToString("F1"));
                                                                }
                                                                else
                                                                {
                                                                    DialogBoxManager.Notification("Invalid speed (1-1000)");
                                                                }
                                                            }
                                                        }),
                                                        new DialogButton("<b>Cancel</b>", true)
                                                    );
                                                    if (entryDlg != null) Mod.ApplySlenderFont(entryDlg);
                                                }
                                            }),
                                            new DialogButton("<b>Set Range</b>", true, new UnityAction[]
                                            {
                                                () =>
                                                {
                                                    DialogBox entryDlg = null;
                                                    entryDlg = DialogBoxManager.TextEntry("<b>Range (5-9999999999)</b>", JeffConfig.Config.Range.ToString("F1"),
                                                        new DialogButton("<b>Set</b>", true, new UnityAction[]
                                                        {
                                                            () =>
                                                            {
                                                                if (float.TryParse(entryDlg.EnteredText, out float val) && val >= 5f && val <= 9999999999f)
                                                                {
                                                                    JeffConfig.Config.Range = val;
                                                                    JeffConfig.SaveConfig();
                                                                    DialogBoxManager.Notification("Range set to " + val.ToString("F1"));
                                                                }
                                                                else
                                                                {
                                                                    DialogBoxManager.Notification("Invalid range (5-9999999999)");
                                                                }
                                                            }
                                                        }),
                                                        new DialogButton("<b>Cancel</b>", true)
                                                    );
                                                    if (entryDlg != null) Mod.ApplySlenderFont(entryDlg);
                                                }
                                            }),
                                            new DialogButton("<b>Close</b>", true)
                                        );
                                        if (dlg != null) 
                                        {
                                            dlg.gameObject.GetComponent<LayoutElement>().minWidth = 1500f;
                                            Mod.ApplySlenderFont(dlg);
                                        }
                                    }
                                }
                            ));
                        }
                    }
                }
            });
        }
    }
    public class BackgroundVideoLoader : MonoBehaviour
    {
        private VideoPlayer vp;
        private GameObject canvasObj;
        private AudioSource audioSource;
        private bool isInitialized = false;
        private bool isLoading = false;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            bool configEnabled = SlenderConfig.Config.OnLoadVideoEnabled;

            if (!configEnabled)
            {
                if (canvasObj != null)
                {
                    Destroy(canvasObj);
                    isInitialized = false;
                    isLoading = false;
                }
                return;
            }

            bool inMenu = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Menu";

            if (inMenu && !isInitialized && !isLoading)
            {
                StartCoroutine(LoadVideo());
            }

            if (!isInitialized || canvasObj == null || vp == null) return;

            if (inMenu && !canvasObj.activeSelf)
            {
                canvasObj.SetActive(true);
                vp.Play();
            }
            else if (!inMenu && canvasObj.activeSelf)
            {
                canvasObj.SetActive(false);
                vp.Pause();
            }
        }

        private IEnumerator LoadVideo()
        {
            isLoading = true;
            
            yield return new WaitForSecondsRealtime(1.5f);

            canvasObj = new GameObject("PersistentVideoCanvas");
            canvasObj.transform.SetParent(transform, false);

            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -32000;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            GameObject rawImageObj = new GameObject("RawImage");
            rawImageObj.transform.SetParent(canvasObj.transform, false);
            RawImage rawImage = rawImageObj.AddComponent<RawImage>();
            rawImage.color = new Color(1, 1, 1, 0);
            rawImage.raycastTarget = false;

            RectTransform rt = rawImage.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            vp = canvasObj.AddComponent<VideoPlayer>();
            vp.url = "https://file.garden/akY2_gsvFxSDsHxf/Slendermod/Slender_The%20Arrival-MAIN%20THEME.mp4";
            vp.renderMode = VideoRenderMode.RenderTexture;
            vp.isLooping = true;
            
            audioSource = canvasObj.AddComponent<AudioSource>();
            audioSource.spatialBlend = 0f;
            
            AudioSource[] allSources = FindObjectsOfType<AudioSource>();
            foreach (var src in allSources)
            {
                if (src != audioSource && src.outputAudioMixerGroup != null)
                {
                    string mixerName = src.outputAudioMixerGroup.name.ToLower();
                    if (mixerName.Contains("music") || mixerName.Contains("ui") || mixerName.Contains("master"))
                    {
                        audioSource.outputAudioMixerGroup = src.outputAudioMixerGroup;
                        break;
                    }
                }
            }
            if (audioSource.outputAudioMixerGroup == null)
            {
                foreach (var src in allSources)
                {
                    if (src != audioSource && src.outputAudioMixerGroup != null)
                    {
                        audioSource.outputAudioMixerGroup = src.outputAudioMixerGroup;
                        break;
                    }
                }
            }

            vp.audioOutputMode = VideoAudioOutputMode.AudioSource;
            vp.SetTargetAudioSource(0, audioSource);
            vp.EnableAudioTrack(0, true);

            bool isReady = false;
            vp.prepareCompleted += (v) => isReady = true;
            vp.errorReceived += (v, message) => { ModAPI.Notify("Video Load Error: " + message); };
            vp.Prepare();

            float timer = 0f;
            while (!isReady && timer < 20f)
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            if (isReady)
            {
                RenderTexture rt2 = new RenderTexture(1920, 1080, 0);
                vp.targetTexture = rt2;
                rawImage.texture = rt2;

                float fadeTime = 0.5f;
                float elapsed = 0f;
                while (elapsed < fadeTime)
                {
                    elapsed += Time.unscaledDeltaTime;
                    rawImage.color = new Color(1, 1, 1, Mathf.Lerp(0, 1, elapsed / fadeTime));
                    yield return null;
                }
                rawImage.color = Color.white;
                isInitialized = true;
                vp.Play();
            }
            else
            {
                ModAPI.Notify("Slender Menu Video timed out or failed to load.");
                isLoading = false;
                Destroy(canvasObj);
            }
        }
    }
   public class SlenderMenuBootstrapper : MonoBehaviour
    {
        private TMP_FontAsset slenderFontAsset;
        
        private TMP_FontAsset defaultTMPFont = null;
        private Font defaultStandardFont = null;
        private string originalLogoText = null;
        private Dictionary<string, float> originalSizesTMP = new Dictionary<string, float>();
        private Dictionary<string, int> originalSizesText = new Dictionary<string, int>();

        private void Awake()
        {
            SlenderMenuBootstrapper[] existing = FindObjectsOfType<SlenderMenuBootstrapper>();
            if (existing.Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
            gameObject.name = "SlenderMasterBootstrapper";
        }

        private IEnumerator Start()
        {
            yield return new WaitUntil(() => GameObject.Find("Canvas/Main/Menu") != null);
            yield return new WaitForSecondsRealtime(0.5f);

            if (Mod.slenderFont != null)
            {
                slenderFontAsset = TMP_FontAsset.CreateFontAsset(Mod.slenderFont);
            }

            GameObject oldManager = GameObject.Find("SlenderPersistentVideoManager");
            if (oldManager != null) Destroy(oldManager);

            GameObject videoManager = new GameObject("SlenderPersistentVideoManager");
            videoManager.AddComponent<BackgroundVideoLoader>();

            while (true)
            {
                if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Menu")
                {
                    if (SlenderConfig.Config.OnLoadVideoEnabled)
                    {
                        if (slenderFontAsset != null) ApplyFonts();
                    }
                    else
                    {
                        RevertFonts();
                    }
                }
                yield return new WaitForSecondsRealtime(1.0f);
            }
        }

        private void ApplyFonts()
        {
            if (GameObject.Find("Canvas/Main/Menu") == null) return; 

            GameObject mainCanvas = GameObject.Find("Canvas");
            if (mainCanvas != null)
            {
                var menuTexts = mainCanvas.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var textObject in menuTexts)
                {
                    if (textObject != null && textObject.font != slenderFontAsset)
                    {
                        if (defaultTMPFont == null) defaultTMPFont = textObject.font;

                        textObject.font = slenderFontAsset;
                        string objName = textObject.gameObject.name;

                        if (objName == "Logo(Text)")
                        {
                            if (originalLogoText == null) originalLogoText = textObject.text;
                            textObject.text = "Slender Playground";
                        }
                        else if (objName == "Information" || objName.Contains("visual effects settings") || objName.Contains("ui settings"))
                        {
                            if (!originalSizesTMP.ContainsKey(objName)) originalSizesTMP[objName] = textObject.fontSize;

                            if (objName == "Information") textObject.fontSize = 27f;
                            else if (objName.Contains("visual effects settings")) textObject.fontSize = 25f;
                            else if (objName.Contains("ui settings")) textObject.fontSize = 26f;
                        }
                    }
                }

                var standardTexts = mainCanvas.GetComponentsInChildren<Text>(true);
                foreach (var textObject in standardTexts)
                {
                    if (textObject != null && textObject.font != Mod.slenderFont)
                    {
                        if (defaultStandardFont == null) defaultStandardFont = textObject.font;
                        textObject.font = Mod.slenderFont;

                        string objName = textObject.gameObject.name;
                        if (objName.Contains("visual effects settings") || objName.Contains("ui settings"))
                        {
                            if (!originalSizesText.ContainsKey(objName)) originalSizesText[objName] = textObject.fontSize;

                            if (objName.Contains("visual effects settings")) textObject.fontSize = 25;
                            else if (objName.Contains("ui settings")) textObject.fontSize = 26;
                        }
                    }
                }
            }
        }

        private void RevertFonts()
        {
            if (GameObject.Find("Canvas/Main/Menu") == null) return;

            GameObject mainCanvas = GameObject.Find("Canvas");
            if (mainCanvas != null)
            {
                if (defaultTMPFont == null)
                {
                    var allTMPs = mainCanvas.GetComponentsInChildren<TextMeshProUGUI>(true);
                    foreach (var t in allTMPs)
                    {
                        if (t.font != slenderFontAsset && t.font != null)
                        {
                            defaultTMPFont = t.font;
                            break;
                        }
                    }
                }

                var menuTexts = mainCanvas.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var textObject in menuTexts)
                {
                    if (textObject != null)
                    {
                        if (textObject.font == slenderFontAsset && defaultTMPFont != null)
                        {
                            textObject.font = defaultTMPFont;
                        }

                        string objName = textObject.gameObject.name;
                        
                        if (objName == "Logo(Text)" && textObject.text == "Slender Playground")
                        {
                            textObject.text = originalLogoText ?? "People Playground";
                        }
                        else if (objName == "Information" && textObject.fontSize == 27f)
                        {
                            textObject.fontSize = originalSizesTMP.ContainsKey(objName) ? originalSizesTMP[objName] : 24f;
                        }
                        else if (objName.Contains("visual effects settings") && textObject.fontSize == 25f)
                        {
                            textObject.fontSize = originalSizesTMP.ContainsKey(objName) ? originalSizesTMP[objName] : 20f;
                        }
                        else if (objName.Contains("ui settings") && textObject.fontSize == 26f)
                        {
                            textObject.fontSize = originalSizesTMP.ContainsKey(objName) ? originalSizesTMP[objName] : 20f;
                        }
                    }
                }

                var standardTexts = mainCanvas.GetComponentsInChildren<Text>(true);
                foreach (var textObject in standardTexts)
                {
                    if (textObject != null && textObject.font == Mod.slenderFont && defaultStandardFont != null)
                    {
                        textObject.font = defaultStandardFont;

                        string objName = textObject.gameObject.name;
                        if (originalSizesText.ContainsKey(objName))
                        {
                            if (objName.Contains("visual effects settings") || objName.Contains("ui settings"))
                            {
                                textObject.fontSize = originalSizesText[objName];
                            }
                        }
                    }
                }
            }
        }
    }
}
