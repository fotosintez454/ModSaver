using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;

#pragma warning disable CS0618


namespace Mod
{
    public class Mod : MonoBehaviour
    {

        public static Texture2D DamageTexture = ModAPI.LoadSprite("Art/TempForScripts/DamageTexture.png").texture;

        public static Sprite NoPowerSprite = ModAPI.LoadSprite("Art/UI/Icons/None.png");

        public static AudioClip Electricity = ModAPI.LoadSound("Sounds/Electricity.wav");
        public static AudioClip Thunder = ModAPI.LoadSound("Sounds/Thunder.wav");
        public static AudioClip Wind = ModAPI.LoadSound("Sounds/Wind.wav");
        public static AudioClip Winder = ModAPI.LoadSound("Sounds/Winder.wav");
        public static AudioClip Vibrate = ModAPI.LoadSound("Sounds/Vibrate.wav");
        public static AudioClip HandVibrate = ModAPI.LoadSound("Sounds/HandVibrate.wav");
        public static string CategoryName = "Nova's Flash Mod";

        public static Sprite Background = ModAPI.LoadSprite("Art/UI/background.png");
        public static Sprite PBackground = ModAPI.LoadSprite("Art/UI/pbackground.png");
        public static Sprite closeSpriteButton = ModAPI.LoadSprite("Art/UI/x.png");
        public static Sprite buttonSprite = ModAPI.LoadSprite("Art/UI/button.png");
        public static Sprite ToggledSprite = ModAPI.LoadSprite("Art/UI/off.png");

        public struct ColorPlus
        {
            public static Color32 Teal = new Color32(0, 153, 255, 255);
            public static Color32 Brown = new Color32(139, 69, 19, 255);
            public static Color32 Tan = new Color32(210, 180, 140, 255);
            public static Color32 Orange = new Color32(255, 165, 0, 255);
            public static Color32 LightPink = new Color32(255, 182, 193, 255);
            public static Color32 Olive = new Color32(128, 128, 0, 255);
            public static Color32 Navy = new Color32(0, 0, 128, 255);
            public static Color32 Coral = new Color32(255, 127, 80, 255);
            public static Color32 Salmon = new Color32(250, 128, 114, 255);
            public static Color32 Mint = new Color32(189, 252, 201, 255);
            public static Color32 Lavender = new Color32(230, 230, 250, 255);
            public static Color32 Gold = new Color32(255, 215, 0, 255);
        }

        public struct ModAPIPlus
        {
            public static List<Sprite> LimbSprites(string FilePath)
            {
                List<Sprite> limbSprites = new List<Sprite>();

                string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArm", "LowerArm", "UpperLeg", "LowerLeg", "Foot" };

                foreach (string spriteName in spriteNames)
                {
                    try
                    {
                        Debug.Log(FilePath + spriteName + ".png");
                        var sprit = ModAPI.LoadSprite(FilePath + spriteName + ".png");
                        sprit.name = spriteName;
                        limbSprites.Add(sprit);
                    }
                    catch
                    {
                        Debug.Log("No " + spriteName + " Sprite");
                    }
                }

                return limbSprites;
            }

            public static void CreateHuman(string name, string description, string FileName, string Thumbname, Action<GameObject> AfterSpawn = null, string OrderOverride = null)
            {
                ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable("Human"),
                        NameOverride = "[" + CategoryName + "] " + name,
                        NameToOrderByOverride = OrderOverride,
                        DescriptionOverride = description,
                        CategoryOverride = ModAPI.FindCategory("Nova's Flash Mod"),
                        ThumbnailOverride = ModAPI.LoadSprite("Art/Thumbnails/" + Thumbname + ".png"),
                        AfterSpawn = (Instance) =>
                        {
                            var person = Instance.GetComponent<PersonBehaviour>();
                            var skin = ModAPI.LoadTexture("Art/Skins/" + FileName + "/Skin.png");
                            person.SetBodyTextures(skin);

                            Timtam.MakeCustomSkin(person, ModAPIPlus.LimbSprites("Art/Skins/" + FileName + "/"), false, true);
                        }
                        + AfterSpawn
                    }
                );
            }
        }

        public static void Main()
        {
            ModAPI.RegisterCategory(CategoryName, "Category for The Flash!", ModAPI.LoadSprite("icon.png"));

            ModAPI.Register<SlowMotionController>();

            ModAPIPlus.CreateHuman("The Flash", "The Fastest Man Alive", "Flash", "Flash", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));

                Speedster.SetPower(person, person.Limbs[0], Color.yellow, new Color(0.3686f, 0.1843f, 0.0157f, 0.4235f), ModAPI.LoadSprite("Art/UI/Icons/Speed.png"));
                person.Limbs[0].GetComponent<Speedster>().EnablePower();
                Vibration.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Vibration.png"));
                person.Limbs[1].GetComponent<Vibration>().EnablePower();
                SpeedMirage.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Mirage.png"));
                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();
                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Flash.png"), ModAPIPlus.LimbSprites("Art/Skins/Flash/"));
                menu.AddButton("Barry Allen", ModAPI.LoadSprite("Art/Thumbnails/Barry.png"), ModAPIPlus.LimbSprites("Art/AltSkins/Barry/"));
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();
                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        ThunderBolt.SetPower(person, limb, Color.yellow, ModAPI.LoadSprite("Art/UI/Icons/Thunderbolt.png"));
                        limb.GetComponent<ThunderBolt>().EnablePower();
                        HandPhase.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/HandPhase.png"));
                        TornadoArms.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Wind.png"));
                    }

                    limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Power Menus", "Power Menus", "Power Menus", new UnityAction[1]
                    {
                        (UnityAction) (() =>
                        {

                            person.Limbs[0].gameObject.GetComponent<PowerMenuChecker>().CheckAndDisplayPowerMenus();

                        })
                    }));
                }

                Instance.GetComponent<SpeedHealing>().EnablePower();

            });
            
            ModAPIPlus.CreateHuman("Zoom", "The Speed Demon", "Zoom", "Zoom", (Instance) =>
            {
                var person = Instance.GetComponent<PersonBehaviour>();
                person.Limbs[0].gameObject.AddComponent<PowerMenuChecker>();

                SpeedHealing.SetPower(person, ModAPI.LoadSprite("Art/UI/Icons/Heal.png"));

                Speedster.SetPower(person, person.Limbs[0], ColorPlus.Teal, new Color32(0, 61, 102, 150), ModAPI.LoadSprite("Art/UI/Icons/Speed.png"));
                person.Limbs[0].GetComponent<Speedster>().EnablePower();
                Vibration.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Vibration.png"));
                person.Limbs[1].GetComponent<Vibration>().EnablePower();
                SpeedMirage.SetPower(person, person.Limbs[1], ModAPI.LoadSprite("Art/UI/Icons/Mirage.png"));

                var menu = Instance.AddComponent<TextureMenu>();
                menu.CreateUI();
                menu.AddButton("Default", ModAPI.LoadSprite("Art/Thumbnails/Zoom.png"), ModAPIPlus.LimbSprites("Art/Skins/Zoom/"));

                foreach (var limb in person.Limbs)
                {
                    if (limb.name.Contains("LowerArm"))
                    {
                        ThunderBolt.SetPower(person, limb, ColorPlus.Teal, ModAPI.LoadSprite("Art/UI/Icons/Thunderbolt.png"));
                        limb.GetComponent<ThunderBolt>().EnablePower();
                        HandPhase.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/HandPhase.png"));
                        TornadoArms.SetPower(person, limb, ModAPI.LoadSprite("Art/UI/Icons/Wind.png"));
                    }

                    limb.gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Power Menus", "Power Menus", "Power Menus", new UnityAction[1]
                    {
                        (UnityAction) (() =>
                        {

                            person.Limbs[0].gameObject.GetComponent<PowerMenuChecker>().CheckAndDisplayPowerMenus();

                        })
                    }));
                }

                Instance.GetComponent<SpeedHealing>().EnablePower();
            });
        }
    }

    public class PowerMenuChecker : MonoBehaviour
    {
        public DialogBox CheckAndDisplayPowerMenus()
        {
            var root = transform.root;

            var powerMenus = root.GetComponentsInChildren<PowerMenu>();
            DialogBox dialogBox = DialogBoxManager.Dialog("<b>Power Menus</b>", buttons());
            dialogBox.DialogButtonPrefab.GetComponentInChildren<TextMeshProUGUI>().autoSizeTextContainer = true;
            var delt = dialogBox.DialogButtonPrefab.GetComponentInChildren<TextMeshProUGUI>().gameObject.GetComponent<RectTransform>().sizeDelta;
            dialogBox.DialogButtonPrefab.GetComponentInChildren<TextMeshProUGUI>().gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(delt.x *= 0.8f, delt.y *= 0.9f);
            return dialogBox;
        }

        public DialogButton[] buttons()
        {
            List<DialogButton> buttons = new List<DialogButton>();

            var root = transform.root;

            var powerMenus = root.GetComponentsInChildren<PowerMenu>();

            if (powerMenus.Length > 0)
            {
                foreach (var powerMenu in powerMenus)
                {
                    string objectName = powerMenu.gameObject.name;

                    if (objectName == "LowerArmFront")
                    {
                        buttons.Add(new DialogButton($"<b><size=25>Front Arm</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }
                    else if (objectName == "LowerArm")
                    {
                        buttons.Add(new DialogButton($"<b><size=25>Back Arm</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }
                    else if (objectName == "UpperBody")
                    {
                        buttons.Add(new DialogButton($"<b><size=25>Body</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }else
                    {
                        buttons.Add(new DialogButton($"<b><size=25>{objectName}</b>", true, new UnityAction[1]
                        {
                            () => powerMenu.ui.SetActive(true)
                        }));
                    }
                }
            }
            var internalmenu = root.GetComponent<InternalPowerMenu>();
            if (internalmenu != null)
            {
                buttons.Add(new DialogButton($"<b><size=23>Internal</b>", true, new UnityAction[1]
                {
                    () => internalmenu.ui.SetActive(true)
                }));
            }

            buttons.Add(new DialogButton($"<b><size=25>Cancel</b>", true, new UnityAction[1]
            {
                () => Debug.Log("closed")
            }));

            return buttons.ToArray();
        }
    }

    public class TornadoArms : Power
    {
        Sprite HandSprite;
        float Charge;
        public PhysicalBehaviour PhysicalBehaviour;
        public ParticleSystem ChargeUpParticleSystem;
        private Vector3 lastPosition;
        private AudioSource Sound;
        public PersonBehaviour person;
        public float vibrationDistance = 0.021f;
        public float vibrationSpeed = 35f;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public void OnDisable()
        {
            ChargeUpParticleSystem.emissionRate = 0;
            ChargeUpParticleSystem.maxParticles = 0;
            Sound.Stop();
        }

        public override void DisablePower()
        {
            ChargeUpParticleSystem.emissionRate = 0;
            ChargeUpParticleSystem.maxParticles = 0;
            Sound.Stop();
            base.DisablePower();
        }

        public static Power SetPower(PersonBehaviour person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var bolt2 = Instantiate(ModAPI.CreateParticleEffect("Vapor", TargetLimb.transform.position));
            bolt2.transform.parent = TargetLimb.transform;
            bolt2.name = "Wind";
            bolt2.transform.localPosition = Vector2.zero;
            bolt2.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            bolt2.GetComponent<ParticleSystem>().loop = true;
            bolt2.GetComponent<ParticleSystem>().startLifetime = 1;
            bolt2.GetComponent<ParticleSystem>().maxParticles = 0;
            var main = bolt2.GetComponent<ParticleSystem>().main;
            bolt2.GetComponent<ParticleSystem>().emissionRate = 0;
            var power = TargetLimb.gameObject.AddComponent<TornadoArms>();
            power.ChargeUpParticleSystem = bolt2.GetComponent<ParticleSystem>();
            power.icon = icon;
            power.Name = "Tornado Arms";
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }

            return power;
        }

        public override void Start()
        {
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            HandSprite = GetComponent<SpriteRenderer>().sprite;

            Sound = gameObject.AddComponent<AudioSource>();
            Sound.GetComponent<AudioSource>().playOnAwake = false;
            Sound.GetComponent<AudioSource>().clip = Mod.Electricity;
            Sound.GetComponent<AudioSource>().spatialBlend = 1;
            Sound.GetComponent<AudioSource>().volume = 1f;
            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            }

            lastPosition = transform.position;
            var leftClone = CreateVibrationClone(this.gameObject);
            var rightClone = CreateVibrationClone(this.gameObject);

            vibrationClones.Add(new GameObject[] { leftClone, rightClone });
            base.Start();
        }

        public float Radius = 10.0f;
        public float Angle = 30.0f;

        void FixedUpdate()
        {
            Vector2 origin = transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, Radius);

            foreach (var hitCollider in hits)
            {
                if (!GetComponent<PhysicalBehaviour>().IsBeingUsedContinuously() || Enabled == false)
                    return;

                Vector2 randomPoint = GetRandomPointInCone(origin, Radius, Angle);
                ModAPI.CreateParticleEffect("Vapor", randomPoint).transform.localScale *= UnityEngine.Random.Range(0.9f, 2f);

                var hitRb = hitCollider.attachedRigidbody;
                if (hitRb == null) continue;

                GameObject hitObj = hitRb.gameObject;
                var limb = hitObj.GetComponent<LimbBehaviour>();

                if (limb != null && limb.Person == this.GetComponent<LimbBehaviour>().Person)
                {
                    continue;
                }

                Vector2 directionToHit = (hitRb.position - origin).normalized;
                float distance = Vector2.Distance(origin, hitRb.position);

                float angleToTarget = Vector2.Angle(-transform.up, directionToHit);
                if (angleToTarget > Angle / 2) continue;

                float proximityMultiplier = Mathf.Clamp01(1 - (distance / Radius));
                Vector2 force = directionToHit * (Charge * .5f * proximityMultiplier);

                hitRb.AddForce(force, ForceMode2D.Impulse);
            }
        }

        Vector2 GetRandomPointInCone(Vector2 origin, float radius, float angle)
        {
            float distance = UnityEngine.Random.Range(0, radius);

            float randomAngle = UnityEngine.Random.Range(-angle / 2, angle / 2);

            Vector2 direction = Quaternion.Euler(0, 0, randomAngle) * -transform.up;

            return origin + direction * distance;
        }

        private void Update()
        {
            if (Enabled == false)
            {
                return;
            }

            float vibrationOffset = Mathf.Sin(Time.time * vibrationSpeed) * vibrationDistance;

            if (PhysicalBehaviour.StartedBeingUsedContinuously())
            {
                Sound.loop = false;
                Sound.PlayOneShot(Mod.Wind);
                GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
                foreach (var phase in vibrationClones)
                {
                    foreach (var clone in phase)
                    {
                        clone.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.75f);
                    }
                }
                ChargeUpParticleSystem.maxParticles = 1000;
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
            }

            if (PhysicalBehaviour.IsBeingUsedContinuously())
            {
                foreach (var clones in vibrationClones)
                {
                    clones[0].transform.localPosition = new Vector3(-vibrationOffset, 0, 0);
                    clones[1].transform.localPosition = new Vector3(vibrationOffset, 0, 0);
                }
                Charge += (Time.deltaTime / 5);
                if (ChargeUpParticleSystem.maxParticles != 1000)
                {
                    ChargeUpParticleSystem.maxParticles = 1000;
                }
                float num = Time.smoothDeltaTime / 3;

                if (Charge >= 0.9f)
                {
                    ChargeUpParticleSystem.transform.localScale = new Vector3(2f, 2f, 2f);
                    ChargeUpParticleSystem.emissionRate = 50;
                    vibrationDistance = Charge;
                }
                else
                {
                    ChargeUpParticleSystem.transform.localScale = new Vector3(Charge, Charge, Charge) * 2f;
                    ChargeUpParticleSystem.emissionRate = Charge * 15;
                    vibrationDistance = Charge;
                }
                lastPosition = transform.position;
            }

            if (PhysicalBehaviour.StoppedBeingUsedContinuously())
            {
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
                ChargeUpParticleSystem.emissionRate = 0;
                ChargeUpParticleSystem.maxParticles = 0;
                Sound.Stop();
                StartCoroutine(PlaySound(Mod.Winder));
                if (Charge >= 0.9f)
                {
                    ShootFullPower();
                }
                else if (Charge >= 0f)
                {
                    ShootLowPower();
                }

                Charge = 0f;
                GetComponent<SpriteRenderer>().color = Color.white;
                foreach (var phase in vibrationClones)
                {
                    foreach (var clone in phase)
                    {
                        clone.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0f);
                        clone.transform.localPosition = Vector3.zero;
                    }
                }
            }

            Charge = Mathf.Clamp01(Charge);
        }

        void ShootFullPower()
        {
            Vector2 origin = transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, Radius);

            foreach (var hitCollider in hits)
            {
                var hitRb = hitCollider.attachedRigidbody;
                if (hitRb == null) continue;

                GameObject hitObj = hitRb.gameObject;
                var limb = hitObj.GetComponent<LimbBehaviour>();

                if (limb != null && limb.Person == this.GetComponent<LimbBehaviour>().Person)
                {
                    continue;
                }

                Vector2 directionToHit = (hitRb.position - origin).normalized;
                float distance = Vector2.Distance(origin, hitRb.position);

                float angleToTarget = Vector2.Angle(-transform.up, directionToHit);
                if (angleToTarget > Angle / 2) continue;

                float proximityMultiplier = Mathf.Clamp01(1 - (distance / Radius));
                Vector2 force = directionToHit * (Charge * 20 * proximityMultiplier);

                hitRb.AddForce(force, ForceMode2D.Impulse);
            }
            Charge = 0;
        }

        void ShootLowPower()
        {
            Vector2 origin = transform.position;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, Radius);

            foreach (var hitCollider in hits)
            {
                var hitRb = hitCollider.attachedRigidbody;
                if (hitRb == null) continue;

                GameObject hitObj = hitRb.gameObject;
                var limb = hitObj.GetComponent<LimbBehaviour>();

                if (limb != null && limb.Person == this.GetComponent<LimbBehaviour>().Person)
                {
                    continue;
                }

                Vector2 directionToHit = (hitRb.position - origin).normalized;
                float distance = Vector2.Distance(origin, hitRb.position);

                float angleToTarget = Vector2.Angle(-transform.up, directionToHit);
                if (angleToTarget > Angle / 2) continue;

                float proximityMultiplier = Mathf.Clamp01(1 - (distance / Radius));
                Vector2 force = directionToHit * (Charge * 15 * proximityMultiplier);

                hitRb.AddForce(force, ForceMode2D.Impulse);
            }
            Charge = 0;
        }

        private GameObject CreateVibrationClone(GameObject limb)
        {
            GameObject clone = new GameObject("VibrationClone");
            clone.transform.SetParent(limb.transform);
            clone.transform.localPosition = Vector3.zero;
            clone.transform.localRotation = Quaternion.identity;
            clone.transform.localScale = Vector3.one * 0.95f;
            var spriteRenderer = clone.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = limb.GetComponent<SpriteRenderer>().sprite;
            spriteRenderer.color = new Color(1, 1, 1, 0.0f);
            spriteRenderer.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            clone.SetActive(true);

            return clone;
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

    }

    public class SpeedMirage : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;
        public float vibrationDistance = 0.01f;
        public float vibrationSpeed = 35f;
        public GameObject sound;
        public bool isClone = false;
        GameObject Clone;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public void OnDestroy()
        {
            if (Clone != null)
            {
                Destroy(Clone);
            }
            Destroy(sound);
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<SpeedMirage>();
            power.person = Person;
            power.icon = icon;
            power.Name = "Speed Mirage";
            power.targetLimb = TargettedLimb.Body;
            return power;
        }

        public override void DisablePower()
        {
            if (Vibrating && isClone == false)
            {
                Use(new ActivationPropagation());
            }
            base.DisablePower();
        }

        public override void Start()
        {
            sound = new GameObject();
            sound.name = "VibrationSFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = Mod.Vibrate;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 0.5f;
            sound.GetComponent<AudioSource>().loop = true;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();

            foreach (var limb in person.Limbs)
            {
                var leftClone = CreateVibrationClone(limb.gameObject);
                var rightClone = CreateVibrationClone(limb.gameObject);

                vibrationClones.Add(new GameObject[] { leftClone, rightClone });
            }

            base.Start();
        }

        private GameObject CreateVibrationClone(GameObject limb)
        {
            GameObject clone = new GameObject(limb.name);
            clone.transform.SetParent(limb.transform);
            clone.transform.localPosition = Vector3.zero;
            clone.transform.localRotation = Quaternion.identity;
            clone.transform.localScale = Vector3.one * 0.99f;
            var spriteRenderer = clone.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = limb.GetComponent<SpriteRenderer>().sprite;
            spriteRenderer.color = new Color(1, 1, 1, 0.1f);
            spriteRenderer.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            clone.SetActive(false);

            return clone;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled == false || isClone == true)
            {
                return;
            }

            Vibrating = !Vibrating;

            if (sound.GetComponent<AudioSource>().isPlaying)
            {
                sound.GetComponent<AudioSource>().Stop();
            }
            else
            {
                sound.GetComponent<AudioSource>().Play();
            }

            foreach (var limb in person.Limbs)
            {
                limb.GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.84f) : Color.white;
            }

            foreach (var clones in vibrationClones)
            {
                foreach (var clone in clones)
                {
                    clone.SetActive(Vibrating);
                }
            }

            if (Clone == null)
            {
                Clone = GameObject.Instantiate(ModAPI.FindSpawnable(person.name).Prefab, person.Limbs[2].transform.position, Quaternion.identity);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(person.name), Clone);
                Clone.transform.root.transform.localScale = transform.root.transform.localScale; 
                Clone.GetComponentInChildren<SpeedMirage>().isClone = true;
                Clone.GetComponentInChildren<SpeedMirage>().Vibrating = true;
                foreach (var limb1 in Clone.GetComponent<PersonBehaviour>().Limbs)
                {
                    limb1.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.84f);
                    limb1.PhysicalBehaviour.SpawnSpawnParticles = false;
                    foreach (var limb2 in person.Limbs)
                    {
                        if (limb1.name == limb2.name)
                        {
                            limb1.transform.position = limb2.transform.position;
                            limb1.transform.rotation = limb2.transform.rotation;
                        }
                        Physics2D.IgnoreCollision(limb1.GetComponent<Collider2D>(), limb2.GetComponent<Collider2D>(), true);
                    }
                }
            }else
            {
                Destroy(Clone);
            }
        }

        void FixedUpdate()
        {
            if (isClone == false && Clone != null)
            {
                foreach (var limb in Clone.GetComponent<PersonBehaviour>().Limbs)
                {
                    foreach (var limb2 in person.Limbs)
                    {
                        if (limb.name == limb2.name)
                        {
                            limb.Health = limb2.Health;
                            limb.SkinMaterialHandler.damagePoints = limb2.SkinMaterialHandler.damagePoints;
                        }
                    }
                }
            }

            if (isClone == true)
            {
                foreach (var limb in person.Limbs)
                {
                    limb.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0.84f);
                }
                foreach (var clone in vibrationClones)
                {
                    foreach (var clon in clone)
                    {
                        clon.SetActive(true);
                    }
                }
            }

            foreach (var clone in vibrationClones)
            {
                if (clone[0].GetComponent<SpriteRenderer>().sprite != clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite)
                {
                    clone[0].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                    clone[1].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        private void Update()
        {
            sound.transform.position = person.Limbs[2].transform.position;

            if (Vibrating)
            {
                float vibrationOffset = Mathf.Sin(Time.time * vibrationSpeed) * vibrationDistance;

                foreach (var clones in vibrationClones)
                {
                    clones[0].transform.localPosition = new Vector3(-vibrationOffset, 0, 0);
                    clones[1].transform.localPosition = new Vector3(vibrationOffset, 0, 0);
                }
            }
        }
    }

    public class HandPhase : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;
        public float vibrationDistance = 0.021f;
        public float vibrationSpeed = 34f;
        public GameObject sound;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<HandPhase>();
            power.person = Person;
            power.icon = icon;
            power.Name = "Hand Phase";
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }
            else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }
            return power;
        }

        public override void DisablePower()
        {
            if (Vibrating)
            {
                Use(new ActivationPropagation());
            }
            base.DisablePower();
        }

        public void OnDestroy()
        {
            Destroy(sound);
        }

        public override void Start()
        {
            sound = new GameObject();
            sound.name = "VibrationSFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = Mod.Vibrate;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.GetComponent<AudioSource>().loop = true;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();

            var leftClone = CreateVibrationClone(this.gameObject);
            var rightClone = CreateVibrationClone(this.gameObject);

            vibrationClones.Add(new GameObject[] { leftClone, rightClone });

            base.Start();
        }

        private GameObject CreateVibrationClone(GameObject limb)
        {
            GameObject clone = new GameObject("VibrationClone");
            clone.transform.SetParent(limb.transform);
            clone.transform.localPosition = Vector3.zero;
            clone.transform.localRotation = Quaternion.identity;
            clone.transform.localScale = Vector3.one * 0.95f;
            var spriteRenderer = clone.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = limb.GetComponent<SpriteRenderer>().sprite;
            spriteRenderer.color = new Color(1, 1, 1, 0.5f);
            spriteRenderer.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            clone.SetActive(false);

            return clone;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled == false)
            {
                return;
            }

            Vibrating = !Vibrating;

            if (sound.GetComponent<AudioSource>().isPlaying)
            {
                sound.GetComponent<AudioSource>().Stop();
            }
            else
            {
                sound.GetComponent<AudioSource>().Play();
            }

            gameObject.layer = Vibrating ? 10 : 9;
            GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.3f) : Color.white;

            foreach (var clones in vibrationClones)
            {
                foreach (var clone in clones)
                {
                    clone.SetActive(Vibrating);
                }
            }
        }

        public void FixedUpdate()
        {
            foreach (var clone in vibrationClones)
            {
                if (clone[0].GetComponent<SpriteRenderer>().sprite != clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite)
                {
                    clone[0].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                    clone[1].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                }
            }

            if (Vibrating)
            {
                Collider2D[] SuperNearObjects = Physics2D.OverlapBoxAll(transform.position, GetComponent<BoxCollider2D>().size, transform.rotation.z);

                foreach (var col in SuperNearObjects)
                {
                    if (col.TryGetComponent<LimbBehaviour>(out var limb))
                    {
                        if (limb.Person != person)
                        {
                            limb.Health -= 0.05f;
                            limb.SkinMaterialHandler.AddDamagePoint(DamageType.Blunt, (transform.position + limb.transform.position) / 2, 7);
                        }
                    }
                }
            }

        }

        private void Update()
        {
            sound.transform.position = person.Limbs[2].transform.position;

            if (Vibrating)
            {

                float vibrationOffset = Mathf.Sin(Time.time * vibrationSpeed) * vibrationDistance;

                foreach (var clones in vibrationClones)
                {
                    clones[0].transform.localPosition = new Vector3(-vibrationOffset, 0, 0);
                    clones[1].transform.localPosition = new Vector3(vibrationOffset, 0, 0);
                }
            }
        }
    }

    public class Vibration : Power, Messages.IUse
    {
        public bool Vibrating = false;
        public PersonBehaviour person;
        public float vibrationDistance = 0.02f;
        public float vibrationSpeed = 35f;
        public GameObject sound;

        private List<GameObject[]> vibrationClones = new List<GameObject[]>();

        public void OnDestroy()
        {
            Destroy(sound);
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Sprite icon)
        {
            var power = TargetLimb.gameObject.AddComponent<Vibration>();
            power.person = Person;
            power.Name = "Vibration";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Body;
            return power;
        }

        public override void DisablePower()
        {
            if (Vibrating)
            {
                Use(new ActivationPropagation());
            }
            base.DisablePower();
        }

        public override void Start()
        {
            sound = new GameObject();
            sound.name = "VibrationSFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = Mod.Vibrate;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.GetComponent<AudioSource>().loop = true;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();

            foreach (var limb in person.Limbs)
            {
                var leftClone = CreateVibrationClone(limb.gameObject);
                var rightClone = CreateVibrationClone(limb.gameObject);

                vibrationClones.Add(new GameObject[] { leftClone, rightClone });
            }

            base.Start();
        }

        private GameObject CreateVibrationClone(GameObject limb)
        {
            GameObject clone = new GameObject(limb.name);
            clone.transform.SetParent(limb.transform);
            clone.transform.localPosition = Vector3.zero;
            clone.transform.localRotation = Quaternion.identity;
            clone.transform.localScale = Vector3.one * 0.95f;
            var spriteRenderer = clone.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = limb.GetComponent<SpriteRenderer>().sprite;
            spriteRenderer.color = new Color(1, 1, 1, 0.5f);
            spriteRenderer.sortingLayerID = limb.GetComponent<SpriteRenderer>().sortingLayerID;
            spriteRenderer.sortingOrder = limb.GetComponent<SpriteRenderer>().sortingOrder + 1;

            clone.SetActive(false);

            return clone;
        }

        public void Use(ActivationPropagation activation)
        {
            if (Enabled == false)
            {
                return;
            }

            Vibrating = !Vibrating;

            if (sound.GetComponent<AudioSource>().isPlaying)
            {
                sound.GetComponent<AudioSource>().Stop();
            }
            else
            {
                sound.GetComponent<AudioSource>().Play();
            }

            foreach (var limb in person.Limbs)
            {
                limb.gameObject.layer = Vibrating ? 10 : 9;
                limb.GetComponent<SpriteRenderer>().color = Vibrating ? new Color(1, 1, 1, 0.3f) : Color.white;
            }

            foreach (var clones in vibrationClones)
            {
                foreach (var clone in clones)
                {
                    clone.SetActive(Vibrating);
                }
            }
        }

        void FixedUpdate()
        {
            foreach (var clone in vibrationClones)
            {
                if (clone[0].GetComponent<SpriteRenderer>().sprite != clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite)
                {
                    clone[0].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                    clone[1].GetComponent<SpriteRenderer>().sprite = clone[0].transform.parent.gameObject.GetComponent<SpriteRenderer>().sprite;
                }
            }
        }

        private void Update()
        {
            sound.transform.position = person.Limbs[2].transform.position;

            if (Vibrating)
            {
                float vibrationOffset = Mathf.Sin(Time.time * vibrationSpeed) * vibrationDistance;

                foreach (var clones in vibrationClones)
                {
                    clones[0].transform.localPosition = new Vector3(-vibrationOffset, 0, 0);
                    clones[1].transform.localPosition = new Vector3(vibrationOffset, 0, 0);
                }
            }
        }
    }

    public class ThunderBolt : Power
    {
        Sprite HandSprite;
        GameObject ZapThing;
        float Charge;
        public PhysicalBehaviour PhysicalBehaviour;
        public ParticleSystem ChargeUpParticleSystem;
        private Vector3 lastPosition;
        private AudioSource Sound;
        public Color LightningColor = Color.yellow;

        public void OnDisable()
        {
            ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            ChargeUpParticleSystem.Stop();
            Sound.Stop();
        }

        public override void DisablePower()
        {
            ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            ChargeUpParticleSystem.Stop();
            Sound.Stop();
            base.DisablePower();
        }

        public static Power SetPower(PersonBehaviour person, LimbBehaviour TargetLimb, Color lightningColor, Sprite icon)
        {
            var bolt2 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt2.transform.parent = TargetLimb.transform;
            bolt2.name = "notbolt";
            bolt2.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = (Color)lightningColor;
            bolt2.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = (Color)lightningColor;
            var boltmain2 = bolt2.GetComponent<ParticleSystem>().main;
            boltmain2.startColor = (Color)lightningColor;
            bolt2.transform.localPosition = Vector2.zero;
            bolt2.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            var power = TargetLimb.gameObject.AddComponent<ThunderBolt>();
            power.LightningColor = lightningColor;
            power.ChargeUpParticleSystem = bolt2.GetComponent<ParticleSystem>();
            power.icon = icon;
            power.Name = "Thunder Bolt Throw";
            if (power.name.Contains("Front"))
            {
                power.targetLimb = TargettedLimb.FrontArm;
            }else
            {
                power.targetLimb = TargettedLimb.BackArm;
            }
            return power;
        }

        public override void Start()
        {
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            HandSprite = GetComponent<SpriteRenderer>().sprite;

            Sound = gameObject.AddComponent<AudioSource>();
            Sound.GetComponent<AudioSource>().playOnAwake = false;
            Sound.GetComponent<AudioSource>().clip = Mod.Electricity;
            Sound.GetComponent<AudioSource>().spatialBlend = 1;
            Sound.GetComponent<AudioSource>().volume = 1f;
            if (!gameObject.GetComponent<AudioSourceTimeScaleBehaviour>())
            {
                gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            }
            ZapThing = new GameObject("ZapCharge");
            ZapThing.transform.parent = transform;
            ZapThing.transform.localPosition = Vector3.zero;
            ZapThing.transform.localRotation = Quaternion.identity;
            ZapThing.transform.localScale = Vector3.one * 1.03f;
            ZapThing.AddComponent<SpriteRenderer>().sprite = HandSprite;
            ZapThing.GetComponent<SpriteRenderer>().sortingLayerName = GetComponent<SpriteRenderer>().sortingLayerName;
            ZapThing.GetComponent<SpriteRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder - 1;
            ZapThing.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("VeryBright");
            ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);

            lastPosition = transform.position;
            base.Start();
        }

        private void Update()
        {
            if (Enabled == false)
            {
                return;
            }

            if (PhysicalBehaviour.StartedBeingUsedContinuously())
            {
                Sound.loop = false;
                Sound.PlayOneShot(Mod.Electricity);
                ChargeUpParticleSystem.Play();
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
                ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            }

            if (PhysicalBehaviour.IsBeingUsedContinuously())
            {
                float distanceMoved = Vector3.Distance(transform.position, lastPosition);
                Charge += (Time.deltaTime / 10) + distanceMoved * 0.1f;
                if (!ChargeUpParticleSystem.isPlaying)
                {
                    ChargeUpParticleSystem.Play();
                }
                float num = Time.smoothDeltaTime / 3;

                if (Charge >= 0.9f)
                {
                    ZapThing.GetComponent<SpriteRenderer>().material.SetFloat("_GlowIntensity", 4);
                    ZapThing.GetComponent<SpriteRenderer>().color = LightningColor;
                    ChargeUpParticleSystem.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                }
                else
                {
                    ChargeUpParticleSystem.transform.localScale += (new Vector3(num, num, num) / 3);
                }



                lastPosition = transform.position;
            }

            if (PhysicalBehaviour.StoppedBeingUsedContinuously())
            {
                ChargeUpParticleSystem.transform.localScale = Vector3.zero;
                ChargeUpParticleSystem.Stop();
                Sound.Stop();
                StartCoroutine(PlaySound(Mod.Thunder));
                if (Charge >= 0.9f)
                {
                    ShootFullPower();
                }
                else if (Charge >= 0f)
                {
                    ShootLowPower(Charge * 100);
                }

                Charge = 0f;
                ZapThing.GetComponent<SpriteRenderer>().material.SetFloat("_GlowIntensity", 0);
                ZapThing.GetComponent<SpriteRenderer>().color = new Color(0, 0, 0, 0);
            }
            Charge = Mathf.Clamp01(Charge);
        }

        public void ShootLowPower(float power)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up);
            GameObject purple;
            purple = Instantiate(ModAPI.FindSpawnable("Accelerator").Prefab.gameObject.GetComponent<AcceleratorGunBehaviour>().ProjectilePrefab.gameObject);
            purple.GetComponent<AcceleratorBoltBehaviour>().enabled = false;
            foreach (ParticleSystem par in purple.GetComponentsInChildren<ParticleSystem>())
                par.startColor = LightningColor;
            purple.transform.position = transform.position;
            var bolt3 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt3.transform.parent = purple.transform;
            bolt3.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            bolt3.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            var bolt3main2 = bolt3.GetComponent<ParticleSystem>().main;
            bolt3main2.startColor = LightningColor;
            bolt3.transform.localPosition = Vector2.zero;
            bolt3.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            bolt3.GetComponent<ParticleSystem>().Play();
            Vector2 moveDirection = -transform.up;

            StartCoroutine(ShootProjectile(purple, moveDirection, power));
        }

        public void ShootFullPower()
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, -transform.up);
            GameObject purple;
            purple = Instantiate(ModAPI.FindSpawnable("Accelerator").Prefab.gameObject.GetComponent<AcceleratorGunBehaviour>().ProjectilePrefab.gameObject);
            purple.GetComponent<AcceleratorBoltBehaviour>().enabled = false;
            foreach (ParticleSystem par in purple.GetComponentsInChildren<ParticleSystem>())
                par.startColor = LightningColor;
            purple.transform.position = transform.position;
            var bolt2 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt2.transform.parent = purple.transform;
            bolt2.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            bolt2.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            var boltmain2 = bolt2.GetComponent<ParticleSystem>().main;
            boltmain2.startColor = LightningColor;
            bolt2.GetComponent<ParticleSystem>().emissionRate *= 50;
            bolt2.transform.localPosition = Vector2.zero;
            bolt2.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            bolt2.GetComponent<ParticleSystem>().Play();
            var bolt3 = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
            bolt3.transform.parent = purple.transform;
            bolt3.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            bolt3.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = LightningColor;
            var bolt3main2 = bolt3.GetComponent<ParticleSystem>().main;
            bolt3main2.startColor = LightningColor;
            bolt3.transform.localPosition = Vector2.zero;
            bolt3.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            bolt3.GetComponent<ParticleSystem>().Play();
            Vector2 moveDirection = -transform.up;

            StartCoroutine(ShootProjectile(purple, moveDirection, 100));
        }

        private IEnumerator ShootProjectile(GameObject projectile, Vector2 direction, float power)
        {
            float elapsedTime = 0f;
            float shootDuration = 120;
            float moveSpeed = 75;

            while (elapsedTime < shootDuration)
            {

                projectile.transform.Translate(direction * moveSpeed * Time.deltaTime);

                Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(projectile.transform.position, 5);

                Collider2D[] SuperNearObjects = Physics2D.OverlapCircleAll(projectile.transform.position, 0.5f);

                foreach (var obj in SuperNearObjects)
                {
                    Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();

                    if (rb != null)
                    {
                        if (obj.GetComponent<LimbBehaviour>())
                        {
                            if (obj.GetComponent<LimbBehaviour>().Person != GetComponent<LimbBehaviour>().Person)
                            {

                                var emp = Instantiate(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect);
                                emp.transform.position = projectile.transform.position;
                                var main = emp.GetComponent<ParticleSystem>().main;
                                main.startColor = LightningColor;
                                emp.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = LightningColor;

                                Collider2D[] nearbyObjects2 = Physics2D.OverlapCircleAll(projectile.transform.position, 25);

                                foreach (var obj2 in nearbyObjects2)
                                {
                                    if (obj2.GetComponent<LimbBehaviour>())
                                    {
                                        if (obj2.GetComponent<LimbBehaviour>().Person != GetComponent<LimbBehaviour>().Person)
                                        {
                                            obj2.GetComponent<PhysicalBehaviour>().charge += power / 20;
                                        }
                                    }
                                    else if (obj2.GetComponent<PhysicalBehaviour>())
                                    {
                                        obj2.GetComponent<PhysicalBehaviour>().charge += power / 20;
                                    }
                                }

                                if (power > 90)
                                {
                                    ExplosionCreator.Explode(projectile.transform.position, power / 15);
                                }
                                else
                                {
                                    ExplosionCreator.CreatePulseExplosion(projectile.transform.position, 2, 15, false, false);
                                    var pf = ModAPI.CreateParticleEffect("IonExplosion", projectile.transform.position).GetComponent<ParticleSystem>();
                                    var mainn = pf.main;
                                    pf.transform.GetChild(1).GetComponent<ParticleSystem>().startColor = LightningColor;
                                    mainn.startColor = LightningColor;
                                }

                                StartCoroutine(PlaySound(Mod.Thunder));
                                Destroy(projectile);
                                yield break;
                            }
                        }
                        else
                        {

                            var emp = Instantiate(ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect);
                            emp.transform.position = projectile.transform.position;
                            var main = emp.GetComponent<ParticleSystem>().main;
                            main.startColor = LightningColor;
                            emp.transform.GetChild(0).GetComponent<ParticleSystem>().startColor = LightningColor;

                            Collider2D[] nearbyObjects2 = Physics2D.OverlapCircleAll(projectile.transform.position, 25);

                            foreach (var obj2 in nearbyObjects2)
                            {
                                if (obj2.GetComponent<LimbBehaviour>())
                                {
                                    if (obj2.GetComponent<LimbBehaviour>().Person != GetComponent<LimbBehaviour>().Person)
                                    {
                                        obj2.GetComponent<PhysicalBehaviour>().charge += .01f;
                                    }
                                }
                                else if (obj2.GetComponent<PhysicalBehaviour>())
                                {
                                    obj2.GetComponent<PhysicalBehaviour>().charge += .01f;
                                }
                            }

                            if (power > 90)
                            {
                                ExplosionCreator.Explode(projectile.transform.position, power / 15);
                            }
                            else
                            {
                                ExplosionCreator.CreatePulseExplosion(projectile.transform.position, 2, 15, false, false);
                                var pf = ModAPI.CreateParticleEffect("IonExplosion", projectile.transform.position).GetComponent<ParticleSystem>();
                                var mainn = pf.main;
                                pf.transform.GetChild(1).GetComponent<ParticleSystem>().startColor = LightningColor;
                                mainn.startColor = LightningColor;
                            }

                            StartCoroutine(PlaySound(Mod.Thunder));
                            Destroy(projectile);
                            yield break;
                        }
                    }
                }

                foreach (var obj in nearbyObjects)
                {
                    Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
                    if (rb != null && !obj.GetComponent<LimbBehaviour>() && !obj.GetComponent<DestroyableBehaviour>() && obj.gameObject.layer == 9)
                    {
                    }
                    else if (rb != null && obj.gameObject.layer == 9)
                    {
                        if (obj.TryGetComponent<PhysicalBehaviour>(out var phys))
                        {
                            if (obj.TryGetComponent<LimbBehaviour>(out var limb))
                            {
                                if (limb.Person != GetComponent<LimbBehaviour>().Person)
                                {
                                    limb.PhysicalBehaviour.charge += .1f;
                                }
                            }
                            else
                            {
                                phys.charge += .1f;
                            }
                        }
                    }
                }

                float shrinkAmount = 1f - (elapsedTime / shootDuration);
                projectile.transform.localScale = new Vector3(shrinkAmount, shrinkAmount, shrinkAmount);

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            Destroy(projectile);
        }

        IEnumerator PlaySound(AudioClip SoundToPlay)
        {
            var sound = new GameObject();
            sound.name = "SFX";
            sound.transform.position = gameObject.transform.position;
            sound.AddComponent<AudioSource>();
            sound.GetComponent<AudioSource>().playOnAwake = false;
            sound.GetComponent<AudioSource>().clip = SoundToPlay;
            sound.GetComponent<AudioSource>().spatialBlend = 1;
            sound.GetComponent<AudioSource>().volume = 2f;
            sound.AddComponent<AudioDistortionFilter>().distortionLevel = 0.85f;
            sound.AddComponent<AudioSourceTimeScaleBehaviour>();
            sound.GetComponent<AudioSource>().Play();

            yield return new WaitForSeconds(SoundToPlay.length);

            Destroy(sound);
        }

    }

    public class SpeedHealing : Power
    {
        public bool CanRegen = true;
        public bool onCooldown = false;
        public PersonBehaviour person;

        public void OnEnable()
        {
            onCooldown = false;
        }

        public override void EnablePower()
        {
            onCooldown = false;
            base.EnablePower();
        }

        public static Power SetPower(PersonBehaviour Personb, Sprite icon)
        {
            var power = Personb.gameObject.AddComponent<SpeedHealing>();
            power.person = Personb;
            power.icon = icon;
            power.Name = "Speed Healing";
            power.targetLimb = TargettedLimb.Internal;
            return power;
        }

        public override void Start()
        {
            person = GetComponent<PersonBehaviour>();
            foreach (var limb in person.Limbs)
            {
                limb.BreakingThreshold = Mathf.Infinity;
                if (limb.HasJoint)
                {
                    limb.Joint.breakForce = Mathf.Infinity;
                }
            }
            base.Start();
        }

        public void FixedUpdate()
        {
            if (!person.IsAlive() || Enabled == false)
            {
                return;
            }
            person.Consciousness = 100;
            person.PainLevel = 0;
            person.AdrenalineLevel = 100;
            person.Braindead = false;
            person.BrainDamagedTime = 0;
            person.BrainDamaged = false;
            person.Heartbeat = 666;
            foreach (var limb in person.Limbs)
            {
                limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("BLOOD"), 1);
                limb.Numbness = 0;
                limb.CirculationBehaviour.BleedingRate *= 0.9f;
                limb.CirculationBehaviour.InternalBleedingIntensity = 0;
                limb.Health = Mathf.Lerp(limb.Health, limb.InitialHealth, 0.0005f);
            }
            if (!onCooldown)
            {
                foreach (var limb in person.Limbs)
                {
                    limb.LungsPunctured = false;
                    limb.Person.Heartbeat = 100;
                    limb.CirculationBehaviour.IsPump = limb.CirculationBehaviour.WasInitiallyPumping;
                    limb.CirculationBehaviour.BloodFlow = 1f;
                    limb.CirculationBehaviour.BleedingRate *= 0.9f;
                    limb.Health = Mathf.Lerp(limb.Health, limb.InitialHealth, 0.0005f);
                    float factor = Mathf.Pow(0.5f, Time.deltaTime);
                    limb.HealBone();
                    limb.Numbness = 0f;
                    person.Consciousness = 1;
                    person.OxygenLevel = 1;
                    limb.PhysicalBehaviour.BurnProgress -= Time.deltaTime * 0.16f;
                    limb.SkinMaterialHandler.AcidProgress -= Time.deltaTime * 0.8f;
                    limb.SkinMaterialHandler.RottenProgress -= Time.deltaTime * 0.8f;
                    for (int i = 0; i < limb.SkinMaterialHandler.damagePoints.Length; i++)
                    {
                        limb.SkinMaterialHandler.damagePoints[i].z *= factor;
                    }

                    limb.SkinMaterialHandler.Sync();
                }
                StartCoroutine(CoolingDown(0.03f));
            }
        }

        public IEnumerator CoolingDown(float time)
        {
            onCooldown = true;
            yield return new WaitForSeconds(time);
            onCooldown = false;
        }

    }

    public class Speedster : Power
    {
        public bool SpeedOn = false;

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb, Color color, Color trailcolor, Sprite icon)
        {
            foreach (var limb in Person.Limbs)
            {
                limb.PhysicalBehaviour.ForceNoCharge = true;
                var Trail = limb.gameObject.AddComponent<TrailRenderer>();
                Trail.emitting = true;
                Trail.startColor = trailcolor;
                Trail.endColor = new Color(0, 0, 0, 0);
                Trail.startWidth = 0.2f;
                Trail.endWidth = 0.1f;
                Trail.time = 0.5f;
                Trail.sortingLayerName = "Background";
                Trail.sortingOrder = -1000;
                Trail.material = ModAPI.FindMaterial("VeryBright");
                Trail.enabled = false;

                var bolt = Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.FindChild("bolts").gameObject);
                bolt.transform.parent = limb.transform;
                bolt.transform.GetChild(0).gameObject.GetComponent<ParticleSystem>().startColor = color;
                bolt.transform.GetChild(1).gameObject.GetComponent<ParticleSystem>().startColor = color;
                var boltmain = bolt.GetComponent<ParticleSystem>().main;
                boltmain.startColor = color;
                bolt.transform.localPosition = Vector2.zero;
                bolt.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            }

            TargetLimb.gameObject.AddComponent<UseEventTrigger>().Action = () =>
            {
                TargetLimb.gameObject.GetComponent<Speedster>().Activate();
                if (TargetLimb.gameObject.GetComponent<Speedster>().SpeedOn == true)
                {

                    foreach (var limb in Person.Limbs)
                    {
                        limb.gameObject.GetComponent<TrailRenderer>().enabled = true;
                    }

                    foreach (var bolt in Person.transform.GetComponentsInChildren<ParticleSystem>())
                    {
                        if (bolt.name == "bolts(Clone)")
                        {
                            bolt.Play();
                        }
                    }
                }
                else
                {

                    foreach (var limb in Person.Limbs)
                    {
                        limb.gameObject.GetComponent<TrailRenderer>().enabled = false;
                    }

                    foreach (var bolt in Person.transform.GetComponentsInChildren<ParticleSystem>())
                    {
                        if (bolt.name == "bolts(Clone)")
                        {
                            bolt.Stop();
                        }
                    }
                }

            };

            var power = TargetLimb.gameObject.AddComponent<Speedster>();
            power.Name = "Flash Time";
            power.icon = icon;
            power.targetLimb = TargettedLimb.Head;
            return power;
        }

        public override void DisablePower()
        {
            if (SpeedOn == true)
            {
                Activate();
            }
            base.DisablePower();
        }

        public void OnDestroy()
        {
            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (FindObjectOfType<SlowMotionController>().IgnoreLimbs.Contains(limb))
                {
                    FindObjectOfType<SlowMotionController>().IgnoreLimbs.Remove(limb);
                }
            }
        }

        public void Activate()
        {
            if (Enabled == false)
            {
                return;
            }

            var slow = FindObjectOfType<SlowMotionController>();
            SpeedOn = !SpeedOn;

            foreach (var limb in GetComponent<LimbBehaviour>().Person.Limbs)
            {
                if (!slow.IgnoreLimbs.Contains(limb) && SpeedOn)
                {
                    slow.IgnoreLimbs.Add(limb);
                }
                else if (slow.IgnoreLimbs.Contains(limb) && !SpeedOn)
                {
                    slow.IgnoreLimbs.Remove(limb);

                    limb.GetComponent<Rigidbody2D>().velocity *= slow.slowFactor;
                    limb.GetComponent<Rigidbody2D>().angularVelocity *= slow.slowFactor;
                }
            }
        }

    }

    public class SlowMotionController : MonoBehaviour
    {
        public float slowFactor = 0.1f;
        public bool isSlowMotionActive = false;
        public bool FirstSlow = true;
        private Dictionary<ParticleSystem, float> originalParticleTimeScale = new Dictionary<ParticleSystem, float>();

        private Dictionary<LimbBehaviour, float> LimbStrength = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> LimbHitMult = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> LimbBreakThresh = new Dictionary<LimbBehaviour, float>();
        private Dictionary<LimbBehaviour, float> LimbForce = new Dictionary<LimbBehaviour, float>();

        private Dictionary<AudioSource, float> originalPitch = new Dictionary<AudioSource, float>();

        private Dictionary<Rigidbody2D, float> originalMass = new Dictionary<Rigidbody2D, float>();
        private Dictionary<Rigidbody2D, float> originalGravityScale = new Dictionary<Rigidbody2D, float>();
        public List<LimbBehaviour> IgnoreLimbs = new List<LimbBehaviour>();
        public List<Rigidbody2D> VelocityAddedAlready = new List<Rigidbody2D>();
        public List<Rigidbody2D> VelocityRemovedAlready = new List<Rigidbody2D>();

        public void OnDestroy()
        {
            RestoreNormalSpeed();
        }

        void Update()
        {
            if (IgnoreLimbs.Count == 0)
            {
                isSlowMotionActive = false;
            }
            else
            {
                isSlowMotionActive = true;
            }
        }

        void FixedUpdate()
        {
            if (isSlowMotionActive)
            {
                ApplySlowMotion();
            }
            else
            {
                RestoreNormalSpeed();
            }
        }
        private void ApplySlowMotion()
        {
            var rigidbodies = FindObjectsOfType<Rigidbody2D>();
            var particleSystems = FindObjectsOfType<ParticleSystem>();
            var audioSources = FindObjectsOfType<AudioSource>();

            VelocityAddedAlready = new List<Rigidbody2D>();
            FirstSlow = false;
            foreach (var aus in audioSources)
            {
                if (!originalPitch.ContainsKey(aus))
                {
                    originalPitch[aus] = aus.pitch;
                }

                if (!aus.gameObject.name.Contains("UI Sound"))
                    aus.pitch = slowFactor;
            }

            foreach (ParticleSystem ps in particleSystems)
            {
                if (!originalParticleTimeScale.ContainsKey(ps))
                {
                    originalParticleTimeScale[ps] = ps.main.simulationSpeed;
                }

                var main = ps.main;
                main.simulationSpeed = slowFactor;
            }

            foreach (var limbb in IgnoreLimbs)
            {
                var rb = limbb.GetComponent<Rigidbody2D>();
                if (!LimbStrength.ContainsKey(limbb))
                {
                    LimbStrength[limbb] = limbb.BaseStrength;
                }

                if (!LimbBreakThresh.ContainsKey(limbb))
                {
                    LimbBreakThresh[limbb] = limbb.BaseStrength;
                }

                if (!LimbHitMult.ContainsKey(limbb))
                {
                    LimbHitMult[limbb] = limbb.ImpactDamageMultiplier;
                }

                if (!LimbForce.ContainsKey(limbb))
                {
                    LimbForce[limbb] = limbb.FakeUprightForce;
                }

                if (!originalMass.ContainsKey(rb))
                {
                    originalMass[rb] = rb.mass;
                    originalGravityScale[rb] = rb.gravityScale;
                }
                limbb.Person.ActivePose.AnimationSpeedMultiplier = 1;
                limbb.BaseStrength = LimbStrength[limbb];
                limbb.BreakingThreshold = LimbBreakThresh[limbb];
                limbb.ImpactDamageMultiplier = LimbHitMult[limbb];
                limbb.FakeUprightForce = LimbForce[limbb];
                rb.mass = originalMass[rb];
                rb.gravityScale = originalGravityScale[rb];
            }

            foreach (var rb in rigidbodies)
            {
                if (rb.GetComponent<LimbBehaviour>())
                {
                    var limbb = rb.GetComponent<LimbBehaviour>();
                    if (!IgnoreLimbs.Contains(limbb) && rb.gameObject.layer == 9 && !limbb.Person.Limbs[0].GetComponent<SlowMotionController>())
                    {
                        limbb.Person.ActivePose.AnimationSpeedMultiplier = slowFactor;

                        if (!LimbStrength.ContainsKey(limbb))
                        {
                            LimbStrength[limbb] = limbb.BaseStrength;
                        }

                        if (!LimbBreakThresh.ContainsKey(limbb))
                        {
                            LimbBreakThresh[limbb] = limbb.BaseStrength;
                        }

                        if (!LimbHitMult.ContainsKey(limbb))
                        {
                            LimbHitMult[limbb] = limbb.ImpactDamageMultiplier;
                        }

                        if (!LimbForce.ContainsKey(limbb))
                        {
                            LimbForce[limbb] = limbb.FakeUprightForce;
                        }

                        if (limbb.BaseStrength != (LimbStrength[limbb] * slowFactor))
                        {
                            limbb.BaseStrength = (LimbStrength[limbb] * slowFactor);
                        }

                        if (limbb.FakeUprightForce != (LimbForce[limbb] * slowFactor))
                        {
                            limbb.FakeUprightForce = (LimbForce[limbb] * slowFactor);
                        }

                        if (limbb.BreakingThreshold != (LimbBreakThresh[limbb] * slowFactor))
                        {
                            limbb.BreakingThreshold = (LimbBreakThresh[limbb] * slowFactor);
                        }

                        if (limbb.ImpactDamageMultiplier != (LimbHitMult[limbb] / slowFactor))
                        {
                            limbb.ImpactDamageMultiplier = (LimbHitMult[limbb] / slowFactor);
                        }

                        if (!originalMass.ContainsKey(rb))
                        {
                            originalMass[rb] = rb.mass;
                            originalGravityScale[rb] = rb.gravityScale;
                        }

                        if (rb.mass != (originalMass[rb] / slowFactor))
                        {
                            rb.mass = (originalMass[rb] / slowFactor);
                        }

                        rb.gravityScale = originalGravityScale[rb] * slowFactor;

                        if (!VelocityRemovedAlready.Contains(rb))
                        {
                            rb.velocity *= slowFactor;
                            rb.angularVelocity *= slowFactor;
                            VelocityRemovedAlready.Add(rb);
                        }
                    }
                }
                else
                {

                    if (!originalMass.ContainsKey(rb))
                    {
                        originalMass[rb] = rb.mass;
                        originalGravityScale[rb] = rb.gravityScale;
                    }

                    if (rb.mass != (originalMass[rb] / slowFactor))
                    {
                        rb.mass = (originalMass[rb] / slowFactor);
                    }

                    rb.gravityScale = originalGravityScale[rb] * slowFactor;

                    if (!VelocityRemovedAlready.Contains(rb))
                    {
                        rb.velocity *= slowFactor;
                        rb.angularVelocity *= slowFactor;
                        VelocityRemovedAlready.Add(rb);
                    }
                }

            }
        }

        private void RestoreNormalSpeed()
        {
            var rigidbodies = FindObjectsOfType<Rigidbody2D>();
            var particleSystems = FindObjectsOfType<ParticleSystem>();
            var audioSources = FindObjectsOfType<AudioSource>();
            VelocityRemovedAlready = new List<Rigidbody2D>();

            if (FirstSlow)
            {
                return;
            }

            foreach (Rigidbody2D rb in rigidbodies)
            {
                if (rb.GetComponent<PhysicalBehaviour>())
                {
                    if (rb.TryGetComponent<LimbBehaviour>(out var limbb))
                    {
                        if (!limbb.Person.Limbs[0].GetComponent<SlowMotionController>())
                        {
                            if (!IgnoreLimbs.Contains(limbb))
                            {
                                if (!LimbStrength.ContainsKey(limbb))
                                {
                                    LimbStrength[limbb] = limbb.BaseStrength;
                                }

                                if (!LimbBreakThresh.ContainsKey(limbb))
                                {
                                    LimbBreakThresh[limbb] = limbb.BaseStrength;
                                }

                                if (!LimbHitMult.ContainsKey(limbb))
                                {
                                    LimbHitMult[limbb] = limbb.ImpactDamageMultiplier;
                                }

                                if (!LimbForce.ContainsKey(limbb))
                                {
                                    LimbForce[limbb] = limbb.FakeUprightForce;
                                }

                                if (!originalMass.ContainsKey(rb))
                                {
                                    originalMass[rb] = rb.mass;
                                    originalGravityScale[rb] = rb.gravityScale;
                                }
                                limbb.Person.ActivePose.AnimationSpeedMultiplier = 1;
                                limbb.BaseStrength = LimbStrength[limbb];
                                limbb.BreakingThreshold = LimbBreakThresh[limbb];
                                limbb.ImpactDamageMultiplier = LimbHitMult[limbb];
                                limbb.FakeUprightForce = LimbForce[limbb];
                                rb.mass = originalMass[rb];
                                rb.gravityScale = originalGravityScale[rb];
                                if (!VelocityAddedAlready.Contains(rb))
                                {
                                    rb.velocity /= slowFactor;
                                    rb.angularVelocity /= slowFactor;
                                    VelocityAddedAlready.Add(rb);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (!originalMass.ContainsKey(rb))
                        {
                            originalMass[rb] = rb.mass;
                            originalGravityScale[rb] = rb.gravityScale;
                        }

                        rb.mass = originalMass[rb];
                        rb.gravityScale = originalGravityScale[rb];
                        if (!VelocityAddedAlready.Contains(rb))
                        {
                            rb.velocity /= slowFactor;
                            rb.angularVelocity /= slowFactor;
                            VelocityAddedAlready.Add(rb);
                        }
                    }
                }
            }
            foreach (AudioSource aus in audioSources)
            {
                if (!originalPitch.ContainsKey(aus))
                {
                    originalPitch[aus] = aus.pitch;
                }

                if (Global.main.SlowMotion == false)
                {
                    aus.pitch = originalPitch[aus];
                }
            }
            foreach (ParticleSystem ps in particleSystems)
            {
                if (!originalParticleTimeScale.ContainsKey(ps))
                {
                    originalParticleTimeScale[ps] = ps.main.simulationSpeed;
                }
                var main = ps.main;
                main.simulationSpeed = originalParticleTimeScale[ps];
            }
        }
    }

    public class SuperMass : MonoBehaviour
    {
        public float Mass = 0.5f;
        public PersonBehaviour person;

        public void FixedUpdate()
        {
            foreach (var limb in person.Limbs)
            {
                limb.GetComponent<Rigidbody2D>().mass = Mass;
            }
        }

    }

    public class SuperPunch : MonoBehaviour
    {
        public bool works = false;
        void OnDisable()
        {
            works = false;
        }

        void OnEnable()
        {
            works = true;
        }

        public void OnCollisionEnter2D(Collision2D collision)
        {
            Vector2 relativeVelocity = collision.relativeVelocity;

            float impactStrength = relativeVelocity.magnitude * 2;

            if (collision.gameObject.GetComponent<Rigidbody2D>() && collision.relativeVelocity.magnitude > 3 && works == true)
            {
                Vector2 directionToThisObject = (GetComponent<Rigidbody2D>().position - collision.rigidbody.position).normalized;

                float dotProduct = Vector2.Dot(relativeVelocity, directionToThisObject);

                if (dotProduct > 0)
                {
                    collision.gameObject.GetComponent<Rigidbody2D>().velocity = -relativeVelocity.normalized * impactStrength;
                }

            }
        }
    }

    public class SpriteMergerAnimator : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;
        private Texture2D baseTexture;
        private Texture2D overlayTexture;
        private List<Vector2Int> remainingPixels;
        private Material material;

        private Texture2D centeredFleshTex;
        private Texture2D centeredBoneTex;
        private Texture2D centeredDamageTex;

        private Rect finalRect;
        private bool removeExcessTransparent;

        public void Initialize(Sprite baseSprite, Sprite overlaySprite, Material material, bool removeExcessTransparent = false, float Speedd = 0.00001f)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            this.material = material;
            this.removeExcessTransparent = removeExcessTransparent;

            int finalWidth = Mathf.Max((int)baseSprite.rect.width, (int)overlaySprite.rect.width);
            int finalHeight = Mathf.Max((int)baseSprite.rect.height, (int)overlaySprite.rect.height);
            finalRect = new Rect(0, 0, finalWidth, finalHeight);

            baseTexture = CreateTextureFromSprite(baseSprite, finalRect);
            overlayTexture = CreateTextureFromSprite(overlaySprite, finalRect);

            centeredFleshTex = CreateCenteredTexture(material.GetTexture("_FleshTex") as Texture2D, baseSprite.rect, finalRect);
            centeredBoneTex = CreateCenteredTexture(material.GetTexture("_BoneTex") as Texture2D, baseSprite.rect, finalRect);
            centeredDamageTex = CreateCenteredDamageTexture(Mod.DamageTexture, finalRect);

            remainingPixels = new List<Vector2Int>();
            for (int y = 0; y < overlayTexture.height; y++)
            {
                for (int x = 0; x < overlayTexture.width; x++)
                {
                    Color overlayPixel = overlayTexture.GetPixel(x, y);
                    Color basePixel = baseTexture.GetPixel(x, y);

                    if (overlayPixel.a > 0 || (removeExcessTransparent && basePixel.a > 0))
                    {
                        remainingPixels.Add(new Vector2Int(x, y));
                    }
                }
            }

            StartCoroutine(MergeSpritesOverTime(Speedd));
        }

        private IEnumerator MergeSpritesOverTime(float Speed)
        {
            while (remainingPixels.Count > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, remainingPixels.Count);
                Vector2Int pixelPos = remainingPixels[randomIndex];
                remainingPixels.RemoveAt(randomIndex);

                Color overlayColor = overlayTexture.GetPixel(pixelPos.x, pixelPos.y);
                Color baseColor = baseTexture.GetPixel(pixelPos.x, pixelPos.y);

                if (overlayColor.a > 0)
                {
                    baseTexture.SetPixel(pixelPos.x, pixelPos.y, overlayColor);
                }
                else if (removeExcessTransparent && baseColor.a > 0)
                {
                    baseTexture.SetPixel(pixelPos.x, pixelPos.y, new Color(0, 0, 0, 0));
                }

                UpdateShaderTextures(pixelPos);
                baseTexture.Apply();
                spriteRenderer.sprite = Sprite.Create(baseTexture, finalRect, new Vector2(0.5f, 0.5f), spriteRenderer.sprite.pixelsPerUnit);

                yield return new WaitForFixedUpdate();
            }
            gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();

            Destroy(this);
        }

        private void UpdateShaderTextures(Vector2Int pixelPos)
        {
            int xOffset = (baseTexture.width - centeredFleshTex.width) / 2;
            int yOffset = (baseTexture.height - centeredFleshTex.height) / 2;

            if (pixelPos.x - xOffset >= 0 && pixelPos.x - xOffset < centeredFleshTex.width &&
                pixelPos.y - yOffset >= 0 && pixelPos.y - yOffset < centeredFleshTex.height)
            {
                Color fleshColor = centeredFleshTex.GetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset);
                centeredFleshTex.SetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset, fleshColor);

                Color boneColor = centeredBoneTex.GetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset);
                centeredBoneTex.SetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset, boneColor);

                Color damageColor = centeredDamageTex.GetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset);
                centeredDamageTex.SetPixel(pixelPos.x - xOffset, pixelPos.y - yOffset, damageColor);
            }

            centeredFleshTex.Apply();
            centeredBoneTex.Apply();
            centeredDamageTex.Apply();

            material.SetTexture("_FleshTex", centeredFleshTex);
            material.SetTexture("_BoneTex", centeredBoneTex);
            material.SetTexture("_DamageTex", centeredDamageTex);
        }

        private Texture2D CreateTextureFromSprite(Sprite sprite, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;
            texture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - (int)sprite.rect.width) / 2;
            int yOffset = (height - (int)sprite.rect.height) / 2;

            for (int y = 0; y < (int)sprite.rect.height; y++)
            {
                for (int x = 0; x < (int)sprite.rect.width; x++)
                {
                    Color color = sprite.texture.GetPixel((int)sprite.rect.x + x, (int)sprite.rect.y + y);
                    texture.SetPixel(x + xOffset, y + yOffset, color);
                }
            }

            texture.Apply();
            return texture;
        }

        private Texture2D CreateCenteredTexture(Texture2D originalTexture, Rect originalRect, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - (int)originalRect.width) / 2;
            int yOffset = (height - (int)originalRect.height) / 2;

            for (int y = 0; y < (int)originalRect.height; y++)
            {
                for (int x = 0; x < (int)originalRect.width; x++)
                {
                    Color color = originalTexture.GetPixel((int)originalRect.x + x, (int)originalRect.y + y);
                    newTexture.SetPixel(x + xOffset, y + yOffset, color);
                }
            }

            newTexture.Apply();
            return newTexture;
        }

        private Texture2D CreateCenteredDamageTexture(Texture2D damageTexture, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - damageTexture.width) / 2;
            int yOffset = (height - damageTexture.height) / 2;

            for (int y = 0; y < damageTexture.height; y++)
            {
                for (int x = 0; x < damageTexture.width; x++)
                {
                    if (x + xOffset >= 0 && x + xOffset < width && y + yOffset >= 0 && y + yOffset < height)
                    {
                        Color color = damageTexture.GetPixel(x, y);
                        newTexture.SetPixel(x + xOffset, y + yOffset, color);
                    }
                }
            }

            newTexture.Apply();
            return newTexture;
        }
    }

    public class NoCollide : MonoBehaviour
    {
        public GameObject other;
        public Collider2D col;

        public void FixedUpdate()
        {
            if (other.GetComponent<Collider2D>() != col)
            {
                col = other.GetComponent<Collider2D>();
                foreach (Collider2D collider in GetComponents<Collider2D>())
                {
                    foreach (var collider2 in other.GetComponents<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(collider, collider2, true);
                    }
                }

            }
        }
    }

    public static class Timtam
    {

        public static Sprite MergeSpritesWithShaderHandling(Sprite baseSprite, Sprite overlaySprite, Material material)
        {
            if (baseSprite == null || overlaySprite == null || material == null)
                return baseSprite;

            Sprite mergedSprite = MergeSprites(baseSprite, overlaySprite);

            Texture2D fleshTex = material.GetTexture("_FleshTex") as Texture2D;
            Texture2D boneTex = material.GetTexture("_BoneTex") as Texture2D;

            Texture2D centeredFleshTex = CreateCenteredTexture(fleshTex, baseSprite.rect, mergedSprite.rect);
            Texture2D centeredBoneTex = CreateCenteredTexture(boneTex, baseSprite.rect, mergedSprite.rect);

            material.SetTexture("_FleshTex", centeredFleshTex);
            material.SetTexture("_BoneTex", centeredBoneTex);

            Texture2D damageTex = Mod.DamageTexture as Texture2D;
            Texture2D centeredDamageTex = CreateCenteredDamageTexture(damageTex, mergedSprite.rect);

            material.SetTexture("_DamageTex", centeredDamageTex);

            return mergedSprite;
        }

        private static Texture2D CreateCenteredTexture(Texture2D originalTexture, Rect originalRect, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - (int)originalRect.width) / 2;
            int yOffset = (height - (int)originalRect.height) / 2;

            for (int y = 0; y < (int)originalRect.height; y++)
            {
                for (int x = 0; x < (int)originalRect.width; x++)
                {
                    Color color = originalTexture.GetPixel((int)originalRect.x + x, (int)originalRect.y + y);
                    newTexture.SetPixel(x + xOffset, y + yOffset, color);
                }
            }

            newTexture.Apply();
            return newTexture;
        }

        private static Texture2D CreateCenteredDamageTexture(Texture2D damageTexture, Rect targetRect)
        {
            int width = (int)targetRect.width;
            int height = (int)targetRect.height;

            Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            newTexture.filterMode = FilterMode.Point;
            newTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    newTexture.SetPixel(x, y, clearColor);
                }
            }

            int xOffset = (width - damageTexture.width) / 2;
            int yOffset = (height - damageTexture.height) / 2;

            for (int y = 0; y < damageTexture.height; y++)
            {
                for (int x = 0; x < damageTexture.width; x++)
                {
                    if (x + xOffset >= 0 && x + xOffset < width && y + yOffset >= 0 && y + yOffset < height)
                    {
                        Color color = damageTexture.GetPixel(x, y);
                        newTexture.SetPixel(x + xOffset, y + yOffset, color);
                    }
                }
            }

            newTexture.Apply();
            return newTexture;
        }

        public static Sprite MergeSprites(Sprite baseSprite, Sprite overlaySprite)
        {
            if (baseSprite == null || overlaySprite == null)
                return baseSprite;

            Texture2D baseTexture = baseSprite.texture;
            Texture2D overlayTexture = overlaySprite.texture;

            Rect baseRect = baseSprite.rect;
            Rect overlayRect = overlaySprite.rect;

            int width = Mathf.Max((int)baseRect.width, (int)overlayRect.width);
            int height = Mathf.Max((int)baseRect.height, (int)overlayRect.height);

            Texture2D mergedTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            mergedTexture.filterMode = FilterMode.Point;
            mergedTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    mergedTexture.SetPixel(x, y, clearColor);
                }
            }

            int baseXOffset = (width - (int)baseRect.width) / 2;
            int baseYOffset = (height - (int)baseRect.height) / 2;

            for (int y = 0; y < (int)baseRect.height; y++)
            {
                for (int x = 0; x < (int)baseRect.width; x++)
                {
                    Color baseColor = baseTexture.GetPixel((int)baseRect.x + x, (int)baseRect.y + y);
                    mergedTexture.SetPixel(baseXOffset + x, baseYOffset + y, baseColor);
                }
            }

            int overlayXOffset = (width - (int)overlayRect.width) / 2;
            int overlayYOffset = (height - (int)overlayRect.height) / 2;

            for (int y = 0; y < (int)overlayRect.height; y++)
            {
                for (int x = 0; x < (int)overlayRect.width; x++)
                {
                    Color overlayColor = overlayTexture.GetPixel((int)overlayRect.x + x, (int)overlayRect.y + y);
                    if (overlayColor.a > 0)
                    {
                        mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, overlayColor);
                    }
                }
            }

            mergedTexture.Apply();

            Sprite mergedSprite = Sprite.Create(mergedTexture,
                new Rect(0, 0, mergedTexture.width, mergedTexture.height),
                new Vector2(0.5f, 0.5f),
                baseSprite.pixelsPerUnit);

            return mergedSprite;
        }

        public static Sprite MergeSpritesWithShaderHandling(Sprite baseSprite, Sprite overlaySprite, Material material, bool preserveBaseTransparency, bool IgnoreTransparentOnOverlay = false)
        {
            if (baseSprite == null || overlaySprite == null || material == null)
                return baseSprite;

            Sprite mergedSprite;
            if (IgnoreTransparentOnOverlay)
            {
                mergedSprite = MergeSpritesWithTransparency(baseSprite, overlaySprite, preserveBaseTransparency);
            }
            else
            {
                mergedSprite = MergeSprites(baseSprite, overlaySprite, preserveBaseTransparency);
            }

            Texture2D fleshTex = material.GetTexture("_FleshTex") as Texture2D;
            Texture2D boneTex = material.GetTexture("_BoneTex") as Texture2D;

            Texture2D centeredFleshTex = CreateCenteredTexture(fleshTex, baseSprite.rect, mergedSprite.rect);
            Texture2D centeredBoneTex = CreateCenteredTexture(boneTex, baseSprite.rect, mergedSprite.rect);

            material.SetTexture("_FleshTex", centeredFleshTex);
            material.SetTexture("_BoneTex", centeredBoneTex);

            Texture2D damageTex = Mod.DamageTexture as Texture2D;
            Texture2D centeredDamageTex = CreateCenteredDamageTexture(damageTex, mergedSprite.rect);

            material.SetTexture("_DamageTex", centeredDamageTex);

            return mergedSprite;
        }

        public static Sprite MergeSprites(Sprite baseSprite, Sprite overlaySprite, bool preserveBaseTransparency)
        {
            if (baseSprite == null || overlaySprite == null)
                return baseSprite;

            Texture2D baseTexture = baseSprite.texture;
            Texture2D overlayTexture = overlaySprite.texture;

            Rect baseRect = baseSprite.rect;
            Rect overlayRect = overlaySprite.rect;

            int width = Mathf.Max((int)baseRect.width, (int)overlayRect.width);
            int height = Mathf.Max((int)baseRect.height, (int)overlayRect.height);

            Texture2D mergedTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            mergedTexture.filterMode = FilterMode.Point;
            mergedTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    mergedTexture.SetPixel(x, y, clearColor);
                }
            }

            int baseXOffset = (width - (int)baseRect.width) / 2;
            int baseYOffset = (height - (int)baseRect.height) / 2;

            for (int y = 0; y < (int)baseRect.height; y++)
            {
                for (int x = 0; x < (int)baseRect.width; x++)
                {
                    Color baseColor = baseTexture.GetPixel((int)baseRect.x + x, (int)baseRect.y + y);
                    mergedTexture.SetPixel(baseXOffset + x, baseYOffset + y, baseColor);
                }
            }

            int overlayXOffset = (width - (int)overlayRect.width) / 2;
            int overlayYOffset = (height - (int)overlayRect.height) / 2;

            for (int y = 0; y < (int)overlayRect.height; y++)
            {
                for (int x = 0; x < (int)overlayRect.width; x++)
                {
                    Color overlayColor = overlayTexture.GetPixel((int)overlayRect.x + x, (int)overlayRect.y + y);
                    Color baseColor = mergedTexture.GetPixel(overlayXOffset + x, overlayYOffset + y);

                    if (overlayColor.a > 0)
                    {
                        if (baseColor.a > 0 || !preserveBaseTransparency)
                        {
                            float finalAlpha = overlayColor.a + baseColor.a * (1 - overlayColor.a);
                            Color blendedColor = (overlayColor * overlayColor.a + baseColor * baseColor.a * (1 - overlayColor.a)) / finalAlpha;
                            blendedColor.a = finalAlpha;
                            mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, blendedColor);
                        }
                    }
                }
            }

            mergedTexture.Apply();

            Sprite mergedSprite = Sprite.Create(mergedTexture,
                new Rect(0, 0, mergedTexture.width, mergedTexture.height),
                new Vector2(0.5f, 0.5f),
                baseSprite.pixelsPerUnit);

            return mergedSprite;
        }

        public static Sprite MergeSpritesWithTransparency(Sprite baseSprite, Sprite overlaySprite, bool preserveBaseTransparency = false, bool setBaseToOverlayTransparency = false)
        {
            if (baseSprite == null || overlaySprite == null)
                return baseSprite;

            Texture2D baseTexture = baseSprite.texture;
            Texture2D overlayTexture = overlaySprite.texture;

            Rect baseRect = baseSprite.rect;
            Rect overlayRect = overlaySprite.rect;

            int width = Mathf.Max((int)baseRect.width, (int)overlayRect.width);
            int height = Mathf.Max((int)baseRect.height, (int)overlayRect.height);

            Texture2D mergedTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            mergedTexture.filterMode = FilterMode.Point;
            mergedTexture.anisoLevel = 0;

            Color clearColor = new Color(0, 0, 0, 0);

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    mergedTexture.SetPixel(x, y, clearColor);
                }
            }

            int baseXOffset = (width - (int)baseRect.width) / 2;
            int baseYOffset = (height - (int)baseRect.height) / 2;

            for (int y = 0; y < (int)baseRect.height; y++)
            {
                for (int x = 0; x < (int)baseRect.width; x++)
                {
                    Color baseColor = baseTexture.GetPixel((int)baseRect.x + x, (int)baseRect.y + y);
                    mergedTexture.SetPixel(baseXOffset + x, baseYOffset + y, baseColor);
                }
            }

            int overlayXOffset = (width - (int)overlayRect.width) / 2;
            int overlayYOffset = (height - (int)overlayRect.height) / 2;

            for (int y = 0; y < (int)overlayRect.height; y++)
            {
                for (int x = 0; x < (int)overlayRect.width; x++)
                {
                    Color overlayColor = overlayTexture.GetPixel((int)overlayRect.x + x, (int)overlayRect.y + y);
                    Color baseColor = mergedTexture.GetPixel(overlayXOffset + x, overlayYOffset + y);

                    if (overlayColor.a > 0)
                    {
                        if (baseColor.a > 0 || !preserveBaseTransparency)
                        {
                            float finalAlpha = overlayColor.a + baseColor.a * (1 - overlayColor.a);
                            Color blendedColor = (overlayColor * overlayColor.a + baseColor * baseColor.a * (1 - overlayColor.a)) / finalAlpha;
                            blendedColor.a = finalAlpha;
                            mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, blendedColor);
                        }
                    }
                    else
                    {
                        mergedTexture.SetPixel(overlayXOffset + x, overlayYOffset + y, clearColor);
                    }
                }
            }

            for (int y = 0; y < (int)baseRect.height; y++)
            {
                for (int x = 0; x < (int)baseRect.width; x++)
                {
                    if (x + baseXOffset < overlayXOffset || x + baseXOffset >= overlayXOffset + (int)overlayRect.width ||
                        y + baseYOffset < overlayYOffset || y + baseYOffset >= overlayYOffset + (int)overlayRect.height)
                    {
                        mergedTexture.SetPixel(baseXOffset + x, baseYOffset + y, clearColor);
                    }
                }
            }

            mergedTexture.Apply();

            Sprite mergedSprite = Sprite.Create(mergedTexture,
                new Rect(0, 0, mergedTexture.width, mergedTexture.height),
                new Vector2(0.5f, 0.5f),
                baseSprite.pixelsPerUnit);

            return mergedSprite;
        }

        public static void MakeCustomSkin(PersonBehaviour person, Sprite HeadSprite, Sprite UpperBodySprite, Sprite MiddleBodySprite, Sprite LowerBodySprite, Sprite UpperArmSprite, Sprite LowerArmSprite, Sprite UpperLegSprite, Sprite LowerLegSprite, Sprite FootSprite, bool WrapOverBasically = false)
        {
            foreach (var limb in person.Limbs)
            {
                if (limb.name.Contains("Head"))
                {
                    if (HeadSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, HeadSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperBody"))
                {
                    if (UpperBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperBodySprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("MiddleBody"))
                {
                    if (MiddleBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, MiddleBodySprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerBody"))
                {
                    if (LowerBodySprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerBodySprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperArm"))
                {
                    if (UpperArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperArmSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerArm"))
                {
                    if (LowerArmSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerArmSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("UpperLeg"))
                {
                    if (UpperLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, UpperLegSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                else if (limb.name.Contains("LowerLeg"))
                {
                    if (LowerLegSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, LowerLegSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
                if (limb.name.Contains("Foot"))
                {
                    if (FootSprite != null)
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, FootSprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
            }

        }

        public static void MakeCustomSkin(PersonBehaviour person, List<Sprite> sprites, bool WrapOverBasically = false)
        {
            foreach (var limb in person.Limbs)
            {
                foreach (var sprite in sprites)
                {
                    if (limb.name.Contains("Head") && sprite.name == "Head")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("UpperBody") && sprite.name == "UpperBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("MiddleBody") && sprite.name == "MiddleBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("LowerBody") && sprite.name == "LowerBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("UpperArm") && sprite.name == "UpperArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerArm") && sprite.name == "LowerArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("UpperLeg") && sprite.name == "UpperLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerLeg") && sprite.name == "LowerLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    if (limb.name.Contains("Foot") && sprite.name == "Foot")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
            }

        }

        public static void MakeCustomSkin(PersonBehaviour person, List<Sprite> sprites, bool WrapOverBasically = false, bool OverlayOnly = false)
        {
            foreach (var limb in person.Limbs)
            {
                foreach (var sprite in sprites)
                {
                    if (limb.name.Contains("Head") && sprite.name == "Head")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("UpperBody") && sprite.name == "UpperBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("MiddleBody") && sprite.name == "MiddleBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("LowerBody") && sprite.name == "LowerBody")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();

                    }
                    else if (limb.name.Contains("UpperArm") && sprite.name == "UpperArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerArm") && sprite.name == "LowerArm")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("UpperLeg") && sprite.name == "UpperLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    else if (limb.name.Contains("LowerLeg") && sprite.name == "LowerLeg")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                    if (limb.name.Contains("Foot") && sprite.name == "Foot")
                    {
                        var Head = limb.GetComponent<SpriteRenderer>();
                        Head.sprite = Timtam.MergeSpritesWithShaderHandling(Head.sprite, sprite, Head.material, WrapOverBasically, OverlayOnly);
                        Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
                    }
                }
            }

        }

        public static void MakeCustomHead(GameObject Head, Sprite HeadSprite, Texture Flesh, Texture Bone, Texture Damage)
        {
            Head.GetComponent<SpriteRenderer>().sprite = HeadSprite;

            Head.GetComponent<SpriteRenderer>().material.SetTexture("_FleshTex", Flesh);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_BoneTex", Bone);
            Head.GetComponent<SpriteRenderer>().material.SetTexture("_DamageTex", Damage);

            Head.GetComponent<PhysicalBehaviour>().RefreshOutline();
        }
    }

    public class NoPower : Power
    {
        public override void Start()
        {
            AttemptAddingToList = false;
            base.Start();
        }

        public static Power SetPower(PersonBehaviour Person, LimbBehaviour TargetLimb)
        {
            var power = TargetLimb.gameObject.AddComponent<NoPower>();
            return power;
        }

        public static Power SetPower(PersonBehaviour Person)
        {
            var power = Person.gameObject.AddComponent<NoPower>();
            return power;
        }
    }

    public enum TargettedLimb
    {
        Head,
        Body,
        FrontArm,
        BackArm,
        Internal
    }

    public class Power : MonoBehaviour
    {
        public bool Enabled = false;
        public GameObject button = null;
        public TargettedLimb targetLimb;
        public Sprite icon;
        public string Name;
        public bool AttemptAddingToList = true;

        public virtual void Start()
        {
            if (AttemptAddingToList == false)
            {
                return;
            }

            if (targetLimb == TargettedLimb.Head)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[0].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[0].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[0].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[0].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[0].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[0].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.Body)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[1].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[1].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[1].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[1].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[1].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[1].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.FrontArm)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[11].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[11].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[11].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.Limbs[11].GetComponent<PowerMenu>())
                    {
                        var pmenu = person.Limbs[11].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.Limbs[11].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.BackArm)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.Limbs[13].GetComponent<PowerMenu>())
                    {
                        var pmenu = limb.Person.Limbs[13].gameObject.AddComponent<PowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.Limbs[13].gameObject.GetComponent<PowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.GetComponent<InternalPowerMenu>())
                    {
                        var pmenu = person.gameObject.AddComponent<InternalPowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.gameObject.GetComponent<InternalPowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
            else if (targetLimb == TargettedLimb.Internal)
            {
                if (TryGetComponent<LimbBehaviour>(out var limb))
                {
                    if (!limb.Person.GetComponent<InternalPowerMenu>())
                    {
                        var pmenu = limb.Person.gameObject.AddComponent<InternalPowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = limb.Person.gameObject.GetComponent<InternalPowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
                else if (TryGetComponent<PersonBehaviour>(out var person))
                {
                    if (!person.GetComponent<InternalPowerMenu>())
                    {
                        var pmenu = person.gameObject.AddComponent<InternalPowerMenu>();
                        pmenu.CreateUI();
                        pmenu.AddButton(Name, icon, this);
                    }
                    else
                    {
                        var pmenu = person.gameObject.GetComponent<InternalPowerMenu>();
                        pmenu.AddButton(Name, icon, this);
                    }
                }
            }
        }

        public virtual void EnablePower()
        {
            Enabled = true;
            button?.transform.GetChild(0)?.gameObject.SetActive(false);
        }

        public virtual void DisablePower()
        {
            Enabled = false;
            button?.transform.GetChild(0)?.gameObject.SetActive(true);
        }
    }

    public class InternalPowerMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.PBackground;
        public static Sprite closeSpriteButton = Mod.closeSpriteButton;
        public static Sprite ToggledSprite = Mod.ToggledSprite;
        public GameObject ui;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public Power CurrentPower;
        public GameObject currentButton;

        public void Start()
        {
            CreateUI();
            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Internal Power Menu", "Internal Power Menu", "Internal Power Menu", () =>
                {
                    ui.SetActive(true);
                }));
            }

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform);
                int row = i / 5;
                int col = i % 5;

                RectTransform buttonTransform = Buttons[i].GetComponent<RectTransform>();
                buttonTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                buttonTransform.anchorMin = new Vector2(0, 1);
                buttonTransform.anchorMax = new Vector2(0, 1);
                buttonTransform.pivot = new Vector2(0.5f, 0.5f);

                float buttonSpacing = ui.GetComponent<RectTransform>().rect.width / 5;
                float buttonWidth = buttonTransform.rect.width;
                float buttonHeight = buttonTransform.rect.height;

                float xPosition = col * buttonSpacing + buttonSpacing / 2;
                float yPosition = -row * buttonSpacing - buttonSpacing / 2 - 70;
                GameObject offThing = new GameObject("OffThing");
                offThing.transform.parent = buttonTransform.transform;
                offThing.AddComponent<Image>().sprite = ToggledSprite;
                offThing.GetComponent<RectTransform>().localScale = Vector3.one;
                offThing.GetComponent<RectTransform>().localPosition = Vector3.zero;
                offThing.SetActive(false);
                buttonTransform.anchoredPosition = new Vector2(xPosition, yPosition);
            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }

            GameObject canvas = GameObject.Find("Canvas");
            ui = new GameObject("InternalPowerChangeUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background;
            RectTransform uiTransform = ui.GetComponent<RectTransform>();
            uiTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            uiTransform.sizeDelta = new Vector2(720, 870f);
            uiTransform.anchoredPosition = Vector2.zero;


            GameObject selectedTextureButtonObject = new GameObject("SelectedTextureButton");
            selectedTextureButtonObject.transform.SetParent(ui.transform);
            var sl = selectedTextureButtonObject.AddComponent<Image>();
            sl.sprite = buttonSprite;

            Button acceptUIButton = selectedTextureButtonObject.AddComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangePower(CurrentPower));

            RectTransform selectedTextureButtonTransform = selectedTextureButtonObject.GetComponent<RectTransform>();
            selectedTextureButtonTransform.localScale = new Vector3(1f, 1f, 1f);
            selectedTextureButtonTransform.sizeDelta = new Vector2(320, 85);
            selectedTextureButtonTransform.anchorMin = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchorMax = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.pivot = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchoredPosition = new Vector2(0, 10);

            GameObject AcceptButton = new GameObject("ApplyText");
            AcceptButton.transform.SetParent(selectedTextureButtonObject.transform);

            var AcceptButtonText = AcceptButton.AddComponent<TMPro.TextMeshProUGUI>();
            AcceptButtonText.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            AcceptButtonText.fontSize = 50;
            AcceptButtonText.color = Color.white;
            AcceptButtonText.text = "Toggle";

            RectTransform AceptButtonRect = AcceptButton.GetComponent<RectTransform>();
            AceptButtonRect.sizeDelta = new Vector2(100, 85);
            AceptButtonRect.localScale = new Vector3(1f, 1f, 1f);
            AceptButtonRect.anchorMin = new Vector2(0.75f, 0f);
            AceptButtonRect.anchorMax = new Vector2(1f, -0.25f);
            AceptButtonRect.pivot = new Vector2(0.5f, 0.5f);
            AceptButtonRect.anchoredPosition = new Vector2(-90, 50);

            GameObject WindowName = new GameObject("CanvasNameThing");
            WindowName.transform.SetParent(ui.transform);

            var textt = WindowName.AddComponent<TMPro.TextMeshProUGUI>();
            textt.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            textt.fontSize = 35;
            textt.color = Color.white;
            textt.text = "Set Power";

            RectTransform sntf2 = WindowName.GetComponent<RectTransform>();
            sntf2.sizeDelta = new Vector2(320, 25);
            sntf2.localScale = new Vector3(1f, 1f, 1f);
            sntf2.anchorMin = new Vector2(0.65f, 0);
            sntf2.anchorMax = new Vector2(0.65f, 0);
            sntf2.pivot = new Vector2(0.5f, 0);
            textt.transform.localPosition = new Vector3(0, 390f, 0);
            sntf2.anchoredPosition = new Vector2(-20, 830);

            GameObject Selname = new GameObject("SelectedTextureName");
            Selname.transform.SetParent(ui.transform);

            Selnametext = Selname.AddComponent<TMPro.TextMeshProUGUI>();
            Selnametext.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            Selnametext.fontSize = 30;
            Selnametext.color = Color.white;
            Selnametext.text = "<align=center>Select a power</align>";

            RectTransform sntf = Selname.GetComponent<RectTransform>();
            sntf.sizeDelta = new Vector2(320, 25);
            sntf.localScale = new Vector3(1f, 1f, 1f);
            sntf.anchorMin = new Vector2(0.65f, 0);
            sntf.anchorMax = new Vector2(0.65f, 0);
            sntf.pivot = new Vector2(0.5f, 0);
            sntf.anchoredPosition = new Vector2(0, 50);
            Selnametext.transform.localPosition = new Vector3(0, -309f, 0);

            GameObject button = new GameObject("Button");
            button.transform.SetParent(ui.transform);
            Image buttonImage = button.AddComponent<Image>();
            buttonImage.sprite = closeSpriteButton;

            RectTransform buttonTransform = button.GetComponent<RectTransform>();
            buttonTransform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            buttonTransform.anchorMin = new Vector2(1, 1);
            buttonTransform.anchorMax = new Vector2(1, 1);
            buttonTransform.pivot = new Vector2(1, 1);
            buttonTransform.anchoredPosition = new Vector2(-5, -5);

            Button uiButton = button.AddComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);
        }

        public void AddButton(string name, Sprite sprite, Power power)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;

                RectTransform buttonTransform = button.GetComponent<RectTransform>();

                Button uiButton = button.AddComponent<Button>();
                uiButton.onClick.AddListener(() =>
                {
                    CurrentPower = power;
                    currentButton = button;
                    Selnametext.text = "<align=center>" + name + "</align>";
                });
                power.button = button;
                Buttons.Add(button);
                buttonCount++;
            }
        }

        void ChangePower(Power power)
        {
            if (!power.Enabled)
            {
                power.EnablePower();
                currentButton.transform.GetChild(0).gameObject.SetActive(false);
            }else
            {
                power.DisablePower();
                currentButton.transform.GetChild(0).gameObject.SetActive(true);
            }
        }

        private void OnDestroy()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
        }

    }

    public class PowerMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.PBackground;
        public static Sprite closeSpriteButton = Mod.closeSpriteButton;
        public GameObject ui;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public Power CurrentPower;

        public void Start()
        {
            CreateUI();

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Power Menu", "Power Menu", "Power Menu", () =>
            {
                ui.SetActive(true);
            }));

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform);
                int row = i / 5;
                int col = i % 5;

                RectTransform buttonTransform = Buttons[i].GetComponent<RectTransform>();
                buttonTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                buttonTransform.anchorMin = new Vector2(0, 1);
                buttonTransform.anchorMax = new Vector2(0, 1);
                buttonTransform.pivot = new Vector2(0.5f, 0.5f);

                float buttonSpacing = ui.GetComponent<RectTransform>().rect.width / 5;
                float buttonWidth = buttonTransform.rect.width;
                float buttonHeight = buttonTransform.rect.height;

                float xPosition = col * buttonSpacing + buttonSpacing / 2;
                float yPosition = -row * buttonSpacing - buttonSpacing / 2 - 70;

                buttonTransform.anchoredPosition = new Vector2(xPosition, yPosition);

            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }

            GameObject canvas = GameObject.Find("Canvas");
            ui = new GameObject("PowerChangeUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background;
            RectTransform uiTransform = ui.GetComponent<RectTransform>();
            uiTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            uiTransform.sizeDelta = new Vector2(720, 870f);
            uiTransform.anchoredPosition = Vector2.zero;

            GameObject selectedTextureButtonObject = new GameObject("SelectedTextureButton");
            selectedTextureButtonObject.transform.SetParent(ui.transform);
            var sl = selectedTextureButtonObject.AddComponent<Image>();
            sl.sprite = buttonSprite;

            Button acceptUIButton = selectedTextureButtonObject.AddComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangePower(CurrentPower));

            RectTransform selectedTextureButtonTransform = selectedTextureButtonObject.GetComponent<RectTransform>();
            selectedTextureButtonTransform.localScale = new Vector3(1f, 1f, 1f);
            selectedTextureButtonTransform.sizeDelta = new Vector2(320, 85);
            selectedTextureButtonTransform.anchorMin = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchorMax = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.pivot = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchoredPosition = new Vector2(0, 15);

            GameObject AcceptButton = new GameObject("ApplyText");
            AcceptButton.transform.SetParent(selectedTextureButtonObject.transform);

            var AcceptButtonText = AcceptButton.AddComponent<TMPro.TextMeshProUGUI>();
            AcceptButtonText.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            AcceptButtonText.fontSize = 50;
            AcceptButtonText.color = Color.white;
            AcceptButtonText.text = "Apply";

            RectTransform AceptButtonRect = AcceptButton.GetComponent<RectTransform>();
            AceptButtonRect.sizeDelta = new Vector2(100, 85);
            AceptButtonRect.localScale = new Vector3(1f, 1f, 1f);
            AceptButtonRect.anchorMin = new Vector2(0.75f, 0f);
            AceptButtonRect.anchorMax = new Vector2(1f, -0.25f);
            AceptButtonRect.pivot = new Vector2(0.5f, 0.5f);
            AceptButtonRect.anchoredPosition = new Vector2(-90, 50);

            GameObject WindowName = new GameObject("CanvasNameThing");
            WindowName.transform.SetParent(ui.transform);

            var textt = WindowName.AddComponent<TMPro.TextMeshProUGUI>();
            textt.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            textt.fontSize = 35;
            textt.color = Color.white;
            textt.text = "Set Power";

            RectTransform sntf2 = WindowName.GetComponent<RectTransform>();
            sntf2.sizeDelta = new Vector2(320, 25);
            sntf2.localScale = new Vector3(1f, 1f, 1f);
            sntf2.anchorMin = new Vector2(0.65f, 0);
            sntf2.anchorMax = new Vector2(0.65f, 0);
            sntf2.pivot = new Vector2(0.5f, 0);
            textt.transform.localPosition = new Vector3(0, 390f, 0);
            sntf2.anchoredPosition = new Vector2(-20, 830);

            GameObject Selname = new GameObject("SelectedTextureName");
            Selname.transform.SetParent(ui.transform);

            Selnametext = Selname.AddComponent<TMPro.TextMeshProUGUI>();
            Selnametext.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            Selnametext.fontSize = 30;
            Selnametext.color = Color.white;
            Selnametext.text = "<align=center>Select a power</align>";

            RectTransform sntf = Selname.GetComponent<RectTransform>();
            sntf.sizeDelta = new Vector2(320, 25);
            sntf.localScale = new Vector3(1f, 1f, 1f);
            sntf.anchorMin = new Vector2(0.65f, 0);
            sntf.anchorMax = new Vector2(0.65f, 0);
            sntf.pivot = new Vector2(0.5f, 0);
            sntf.anchoredPosition = new Vector2(0, 50);
            Selnametext.transform.localPosition = new Vector3(0, -309f, 0);

            GameObject button = new GameObject("Button");
            button.transform.SetParent(ui.transform);
            Image buttonImage = button.AddComponent<Image>();
            buttonImage.sprite = closeSpriteButton;

            RectTransform buttonTransform = button.GetComponent<RectTransform>();
            buttonTransform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            buttonTransform.anchorMin = new Vector2(1, 1);
            buttonTransform.anchorMax = new Vector2(1, 1);
            buttonTransform.pivot = new Vector2(1, 1);
            buttonTransform.anchoredPosition = new Vector2(-5, -5);

            Button uiButton = button.AddComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);

            if (!GetComponent<NoPower>())
                AddButton(" No Power", Mod.NoPowerSprite, NoPower.SetPower(gameObject.GetComponent<LimbBehaviour>().Person, gameObject.GetComponent<LimbBehaviour>()));
        }

        public void AddButton(string name, Sprite sprite, Power power)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;

                RectTransform buttonTransform = button.GetComponent<RectTransform>();

                Button uiButton = button.AddComponent<Button>();
                uiButton.onClick.AddListener(() =>
                {
                    CurrentPower = power;
                    Selnametext.text = "<align=center>" + name + "</align>";
                });

                Buttons.Add(button);
                buttonCount++;
            }
        }

        void ChangePower(Power power)
        {
            foreach (Power power2 in GetComponents<Power>())
            {
                if (power2 != power)
                    power2.DisablePower();
            }

            if (!power.Enabled)
            {
                power.EnablePower();
            }

            if (ui != null)
            {
                ui.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
        }

    }

    public class TextureMenu : MonoBehaviour
    {
        public static Sprite Background = Mod.Background;
        public static Sprite closeSpriteButton = Mod.closeSpriteButton;
        public GameObject ui;
        private int buttonCount = 0;
        private List<GameObject> Buttons = new List<GameObject>();
        public static Sprite buttonSprite = Mod.buttonSprite;
        public TMPro.TextMeshProUGUI Selnametext;
        public List<Sprite> SelectedSkin;

        public void Start()
        {
            CreateUI();
            foreach (var limb in GetComponent<PersonBehaviour>().Limbs)
            {
                limb.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Change Skin", "Change Skin", "Change Skin", () =>
                {
                    ui.SetActive(true);
                }));
            }

            for (int i = 0; i < Buttons.Count; i++)
            {
                Buttons[i].transform.SetParent(ui.transform);
                int row = i / 4;
                int col = i % 4;

                RectTransform buttonTransform = Buttons[i].GetComponent<RectTransform>();
                buttonTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                buttonTransform.anchorMin = new Vector2(0, 1);
                buttonTransform.anchorMax = new Vector2(0, 1);
                buttonTransform.pivot = new Vector2(0.5f, 0.5f);

                float buttonSpacing = ui.GetComponent<RectTransform>().rect.width / 4;
                float buttonWidth = buttonTransform.rect.width;
                float buttonHeight = buttonTransform.rect.height;

                float xPosition = col * buttonSpacing + buttonSpacing / 2;
                float yPosition = -row * buttonSpacing - buttonSpacing / 2 - 70;

                buttonTransform.anchoredPosition = new Vector2(xPosition, yPosition);

            }
        }

        public void CreateUI()
        {
            if (ui != null)
            {
                Destroy(ui);
            }

            GameObject canvas = GameObject.Find("Canvas");
            ui = new GameObject("SkinChangeUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);
            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background;
            RectTransform uiTransform = ui.GetComponent<RectTransform>();
            uiTransform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            uiTransform.sizeDelta = new Vector2(600, 870f);
            uiTransform.anchoredPosition = Vector2.zero;


            GameObject selectedTextureButtonObject = new GameObject("SelectedTextureButton");
            selectedTextureButtonObject.transform.SetParent(ui.transform);
            var sl = selectedTextureButtonObject.AddComponent<Image>();
            sl.sprite = buttonSprite;

            Button acceptUIButton = selectedTextureButtonObject.AddComponent<Button>();
            acceptUIButton.onClick.AddListener(() => ChangeTexture(SelectedSkin));

            RectTransform selectedTextureButtonTransform = selectedTextureButtonObject.GetComponent<RectTransform>();
            selectedTextureButtonTransform.localScale = new Vector3(1f, 1f, 1f);
            selectedTextureButtonTransform.sizeDelta = new Vector2(320, 85);
            selectedTextureButtonTransform.anchorMin = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchorMax = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.pivot = new Vector2(0.5f, 0);
            selectedTextureButtonTransform.anchoredPosition = new Vector2(0, 10);

            GameObject AcceptButton = new GameObject("ApplyText");
            AcceptButton.transform.SetParent(selectedTextureButtonObject.transform);

            var AcceptButtonText = AcceptButton.AddComponent<TMPro.TextMeshProUGUI>();
            AcceptButtonText.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            AcceptButtonText.fontSize = 50;
            AcceptButtonText.color = Color.white;
            AcceptButtonText.text = "Apply";

            RectTransform AceptButtonRect = AcceptButton.GetComponent<RectTransform>();
            AceptButtonRect.sizeDelta = new Vector2(100, 85);
            AceptButtonRect.localScale = new Vector3(1f, 1f, 1f);
            AceptButtonRect.anchorMin = new Vector2(0.75f, 0f);
            AceptButtonRect.anchorMax = new Vector2(1f, -0.25f);
            AceptButtonRect.pivot = new Vector2(0.5f, 0.5f);
            AceptButtonRect.anchoredPosition = new Vector2(-90, 50);

            GameObject WindowName = new GameObject("CanvasNameThing");
            WindowName.transform.SetParent(ui.transform);

            var textt = WindowName.AddComponent<TMPro.TextMeshProUGUI>();
            textt.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            textt.fontSize = 35;
            textt.color = Color.white;
            textt.text = "Change Skin";

            RectTransform sntf2 = WindowName.GetComponent<RectTransform>();
            sntf2.sizeDelta = new Vector2(320, 25);
            sntf2.localScale = new Vector3(1f, 1f, 1f);
            sntf2.anchorMin = new Vector2(0.65f, 0);
            sntf2.anchorMax = new Vector2(0.65f, 0);
            sntf2.pivot = new Vector2(0.5f, 0);
            textt.transform.localPosition = new Vector3(0, 390f, 0);
            sntf2.anchoredPosition = new Vector2(-20, 830);

            GameObject Selname = new GameObject("SelectedTextureName");
            Selname.transform.SetParent(ui.transform);

            Selnametext = Selname.AddComponent<TMPro.TextMeshProUGUI>();
            Selnametext.font = canvas.transform.FindChild("NotificationArea").FindChild("Notification").FindChild("TextMeshPro Text").GetComponent<TextMeshProUGUI>().font;
            Selnametext.fontSize = 30;
            Selnametext.color = Color.white;


            RectTransform sntf = Selname.GetComponent<RectTransform>();
            sntf.sizeDelta = new Vector2(320, 25);
            sntf.localScale = new Vector3(1f, 1f, 1f);
            sntf.anchorMin = new Vector2(0.65f, 0);
            sntf.anchorMax = new Vector2(0.65f, 0);
            sntf.pivot = new Vector2(0.5f, 0);
            sntf.anchoredPosition = new Vector2(0, 50);
            Selnametext.transform.localPosition = new Vector3(0, -330f, 0);

            GameObject button = new GameObject("Button");
            button.transform.SetParent(ui.transform);
            Image buttonImage = button.AddComponent<Image>();
            buttonImage.sprite = closeSpriteButton;

            RectTransform buttonTransform = button.GetComponent<RectTransform>();
            buttonTransform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
            buttonTransform.anchorMin = new Vector2(1, 1);
            buttonTransform.anchorMax = new Vector2(1, 1);
            buttonTransform.pivot = new Vector2(1, 1);
            buttonTransform.anchoredPosition = new Vector2(-5, -5);

            Button uiButton = button.AddComponent<Button>();
            uiButton.onClick.AddListener(() => ui.SetActive(false));
            ui.SetActive(false);
        }

        public void AddButton(string name, Sprite sprite, List<Sprite> limbs)
        {
            if (ui != null)
            {
                GameObject canvas = GameObject.Find("Canvas");
                GameObject button = new GameObject(name);
                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = sprite;

                RectTransform buttonTransform = button.GetComponent<RectTransform>();

                Button uiButton = button.AddComponent<Button>();
                uiButton.onClick.AddListener(() =>
                {
                    SelectedSkin = limbs;
                    Selnametext.text = "<align=center>" + name + "</align>";
                });

                Buttons.Add(button);
                buttonCount++;
            }
        }

        void ChangeTexture(List<Sprite> Skin)
        {
            Timtam.MakeCustomSkin(GetComponent<PersonBehaviour>(), Skin, false, true);

            if (ui != null)
            {
                ui.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (ui != null)
            {
                Destroy(ui);
            }
        }

    }
}
