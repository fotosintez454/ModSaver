using MUtil;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Policy;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Diagnostics;
using UnityEngine.Events;
using UnityEngine.U2D;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using static DoAtTimeOnce;
using static Mod.Mod;


namespace Mod
{
    public class Mod
    {
        public static GameObject EMPParticle;
        public static int SpeedForceCount = 0;
        public static float TimeScaleMultiplier = 1f;
        internal static bool BLOCKADE = true;
        public static string ModName;
        public static string ModPath;

        public static Sprite Hook = ModAPI.LoadSprite("items/Hook.png");
        public static Sprite Grappling = ModAPI.LoadSprite("items/Grappling.png");
        public static Sprite GrapplingHook = ModAPI.LoadSprite("items/Grappling Hook.png");
        public static Texture2D DamageTexture = ModAPI.LoadSprite("damage.png").texture;

        public static Sprite Background = ModAPI.LoadSprite("skinmenuicons/Background.png");
        public static Sprite Exit = ModAPI.LoadSprite("skinmenuicons/ExitButton.png");
        public static Sprite Button = ModAPI.LoadSprite("skinmenuicons/button.png");

        public static string catname = "Absolute Batman";

        public static List<Sprite> LimbSprites(string FilePath)
        {
            List<Sprite> limbSprites = new List<Sprite>();
            string[] spriteNames = { "Head", "UpperBody", "MiddleBody", "LowerBody", "UpperArm", "UpperArmFront", "LowerArm", "LowerArmFront", "UpperLeg", "UpperLegFront", "LowerLeg", "LowerLegFront", "Foot", "FootFront" };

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

        public static class BasicColor
        {
            public static readonly Color32 Red = new Color32(255, 0, 0, 255);
            public static readonly Color32 Orange = new Color32(255, 165, 0, 255);
            public static readonly Color32 Yellow = new Color32(255, 255, 0, 255);
            public static readonly Color32 Green = new Color32(0, 255, 0, 255);
            public static readonly Color32 Cyan = new Color32(0, 255, 255, 255);
            public static readonly Color32 Blue = new Color32(0, 0, 255, 255);
            public static readonly Color32 Purple = new Color32(128, 0, 128, 255);
            public static readonly Color32 Custom = new Color32(255, 255, 255, 255);

            public static Color32 GetDarker(Color32 color, float factor)
            {
                factor = Mathf.Clamp01(factor);
                return new Color32(
                    (byte)(color.r * factor),
                    (byte)(color.g * factor),
                    (byte)(color.b * factor),
                    color.a
                );
            }

            public static Color32 DarkRed => GetDarker(Red, 0.5f);
            public static Color32 DarkOrange => GetDarker(Orange, 0.5f);
            public static Color32 DarkYellow => GetDarker(Yellow, 0.5f);
            public static Color32 DarkGreen => GetDarker(Green, 0.5f);
            public static Color32 DarkCyan => GetDarker(Cyan, 0.5f);
            public static Color32 DarkBlue => GetDarker(Blue, 0.5f);
            public static Color32 DarkPurple => GetDarker(Purple, 0.5f);
            public static Color32 DarkCustom => GetDarker(Custom, 0.5f);
        }

        public static void OnLoad()
        {
            ModName = ModAPI.Metadata.Name;
            ModPath = ModAPI.Metadata.MetaLocation;
        }

        public static void Main()
        {

            ModAPI.RegisterCategory(Mod.catname, "", ModAPI.LoadSprite("logo.png"));
            EMPParticle = ModAPI.FindSpawnable("EMP Generator").Prefab.GetComponent<EMPBehaviour>().Effect;

            #region items
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Bat-axe",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("items/bataxethumb.png"),
                    AfterSpawn = (instance) =>
                    {
                        instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("items/bataxe.png");

                        UnityEngine.Object.Destroy(instance.GetComponent<Collider2D>());
                        var soft = instance.GetOrAddComponent<SoftKatana>();
                        var boxcoll = instance.AddComponent<BoxCollider2D>();
                        boxcoll.size = new Vector2(0.09f, 0.519f);
                        boxcoll.offset = new Vector2(0f, -0.129f);
                        soft.MainCollider = boxcoll;

                        var polygonCollider = instance.AddComponent<PolygonCollider2D>();
                        polygonCollider.points = new Vector2[] {
                            new Vector2(-0.225f, 0.13f),
                            new Vector2(0.225f, 0.13f),
                            new Vector2(0.225f, 0.39f),
                            new Vector2(-0.225f, 0.39f)
                        };

                        instance.transform.localScale = new Vector3(1.23529411765f, 1.23529411765f, 1.23529411765f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Grapping Hook",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("items/Grappling Hookthumb.png"),
                    AfterSpawn = (instance) =>
                    {
                        instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("items/Grappling Hook.png");
                        instance.FixColliders();
                        instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Weapon");

                        instance.AddComponent<GrappingHook>();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Tear Gas Pellets",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("items/pellets2thumb.png"),
                    AfterSpawn = (instance) =>
                    {
                        var renderer = instance.GetComponent<SpriteRenderer>();
                        renderer.sprite = ModAPI.LoadSprite("items/Pellets.png");

                        var oldTrigger = instance.GetComponent<UseEventTrigger>();
                        if (oldTrigger != null)
                        {
                            UnityEngine.Object.Destroy(oldTrigger);
                        }

                        instance.FixColliders();
                        instance.AddComponent<SmokeBomb>();
                        var sprite = instance.GetComponent<SpriteRenderer>();
                        sprite.color = new Color(1f, 1, 1f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Acid Pellets",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("items/pellets1thumb.png"),
                    AfterSpawn = (instance) =>
                    {
                        var renderer = instance.GetComponent<SpriteRenderer>();
                        renderer.sprite = ModAPI.LoadSprite("items/Pellets.png");

                        var oldTrigger = instance.GetComponent<UseEventTrigger>();
                        if (oldTrigger != null)
                        {
                            UnityEngine.Object.Destroy(oldTrigger);
                        }

                        instance.FixColliders();
                        instance.AddComponent<SmokeBomb>();
                        instance.GetComponent<SmokeBomb>().acid = true;

                        renderer.color = new Color(0.56078431372f, 1f, 0.54117647058f, 1f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stick"),
                    NameOverride = "Explosive Pellets",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("items/pellets3thumb.png"),
                    AfterSpawn = (instance) =>
                    {
                        var renderer = instance.GetComponent<SpriteRenderer>();
                        renderer.sprite = ModAPI.LoadSprite("items/Pellets.png");

                        instance.FixColliders();

                        var oldTrigger = instance.GetComponent<UseEventTrigger>();
                        if (oldTrigger != null)
                        {
                            UnityEngine.Object.Destroy(oldTrigger);
                        }

                        UseEventTrigger useEventTrigger = instance.AddComponent<UseEventTrigger>();
                        useEventTrigger.Action = () =>
                        {
                            ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                            {
                                Position = instance.transform.position,
                                CreateParticlesAndSound = true,
                                LargeExplosionParticles = false,
                                DismemberChance = 0.1f,
                                FragmentForce = 8f,
                                FragmentationRayCount = 32,
                                Range = 5f
                            });

                            UnityEngine.Object.Destroy(instance);
                        };

                        var sprite = instance.GetComponent<SpriteRenderer>();
                        sprite.color = new Color(1, 0.56078431372f, 0.54117647058f);
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Flamethrower"),
                    NameOverride = "Bat-Flamethrower",
                    NameToOrderByOverride = "",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("items/Hand-held Flamethrowerthumb.png"),
                    AfterSpawn = (instance) =>
                    {
                        var renderer = instance.GetComponent<SpriteRenderer>();
                        renderer.sprite = ModAPI.LoadSprite("items/Hand-held Flamethrower.png");

                        instance.FixColliders();
                        instance.AddComponent<ArmConnector>();

                        instance.transform.localScale = new Vector3(1.23529411765f, 1.23529411765f, 1.23529411765f);
                    }
                }
            );
            #endregion

            #region Heros
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Absolute Batman",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(Mod.catname),
                    ThumbnailOverride = ModAPI.LoadSprite("skins/batman/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        PersonBehaviour person = Instance.GetComponent<PersonBehaviour>();

                        MUtil.ColorHelper.ChangeBruiseColor(person, BasicColor.DarkRed);
                        MUtil.MUtil.ApplyTexturesToPerson(person, "skins/batman");
                        MUtil.MUtil.SetMass(person, 4f);

                        person.gameObject.AddComponent<dead>();

                        foreach (LimbBehaviour limb in person.Limbs)
                        {
                            limb.gameObject.AddComponent<LimbAwakening>();

                            if (limb.name != "Head")
                            {
                                var properties = UnityEngine.Object.Instantiate(limb.PhysicalBehaviour.Properties);
                                properties.Softness = 0.6f;
                                properties.Brittleness = 0.4f;

                                limb.PhysicalBehaviour.Properties = properties;
                            }

                            limb.SkinMaterialHandler.intensityMultiplier = 0.25f;
                            limb.Health = 100000f;
                            limb.InitialHealth = 100000f;
                            limb.BreakingThreshold = 10000f;
                            limb.RegenerationSpeed = 500f;

                            if (limb.GetComponent<GripBehaviour>() != null)
                            {
                                var bag = limb.gameObject.AddComponent<BagSystem>();
                                bag.itemsToSpawn = new List<string> {
                                    "Bat-axe",
                                    "Bat-Flamethrower",
                                    "Grapping Hook",
                                    "Tear Gas Pellets",
                                    "Explosive Pellets",
                                    "Acid Pellets" };
                            }
                        }

                        MUtil.MUtil.StaticHeight(Instance, 2.20f);

                        var upperbody = person.Limbs[1].gameObject;
                        var cape = upperbody.AddComponent<Cape>();
                        cape.capeTexture = ModAPI.LoadTexture("capes/cape.png");
                        cape.numberOfPoints = 10;
                        cape.pointSpacing = 0.08f;
                    }
                }
            );
            #endregion

            #region Villains
            #endregion
        }
    }

    public class ArmConnector : MonoBehaviour
    {
        private bool isAttached = false;
        private FixedJoint2D grabJoint;
        private ContextMenuButton detachGloveButton;
        private Rigidbody2D connectedLimb;

        [SerializeField] private Vector2 attachmentOffset = Vector2.zero;
        [SerializeField] private float attachmentRotationOffset = -90f;

        void OnCollisionEnter2D(Collision2D collision)
        {
            string objName = collision.collider.gameObject.name;
            if (!isAttached && objName.Contains("LowerArm"))
            {
                AttachToLimb(collision.collider.attachedRigidbody);
                return;
            }
        }

        void Update()
        {
            if (isAttached)
            {
                if (connectedLimb != null)
                {
                    Vector2 targetPos = (Vector2)connectedLimb.transform.position +
                                        (Vector2)connectedLimb.transform.TransformDirection(attachmentOffset);

                    if (Vector2.Distance(transform.position, targetPos) > 0.001f)
                    {
                        transform.position = targetPos;
                    }
                }
            }
        }

        private void AttachToLimb(Rigidbody2D limbRb)
        {
            if (limbRb == null) return;

            connectedLimb = limbRb;

            DisableCollisionWithPerson(limbRb.gameObject, true);

            Vector2 attachPoint = limbRb.transform.position;

            transform.position = attachPoint + (Vector2)(limbRb.transform.TransformDirection(attachmentOffset));

            transform.rotation = limbRb.transform.rotation * Quaternion.Euler(0, 0, attachmentRotationOffset);

            transform.localScale = limbRb.gameObject.transform.localScale;

            grabJoint = gameObject.AddComponent<FixedJoint2D>();
            grabJoint.connectedBody = limbRb;
            grabJoint.autoConfigureConnectedAnchor = true;
            grabJoint.enableCollision = false;

            var limbRenderer = limbRb.GetComponent<SpriteRenderer>();
            var gauntletRenderer = GetComponent<SpriteRenderer>();
            if (limbRenderer != null && gauntletRenderer != null)
            {
                gauntletRenderer.sortingLayerID = limbRenderer.sortingLayerID;
                gauntletRenderer.sortingOrder = limbRenderer.sortingOrder + 1;
            }

            isAttached = true;

            detachGloveButton = new ContextMenuButton(
                "DetachFlamethrower", "Detach Flamethrower", "Detach Flamethrower from limb",
                () => StartCoroutine(DetachFromLimb()));
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(detachGloveButton);

            Debug.Log("Flamethrower attached to LowerArm");
        }

        private IEnumerator DetachFromLimb()
        {
            if (!isAttached)
            {
                Debug.LogWarning("[ArmConnector] Already detached!");
                yield break;
            }

            Debug.Log("[ArmConnector] Starting detachment...");

            var physBehaviour = GetComponent<PhysicalBehaviour>();
            if (physBehaviour != null && physBehaviour.ContextMenuOptions != null)
            {
                physBehaviour.ContextMenuOptions.Buttons.Remove(detachGloveButton);
            }

            if (grabJoint != null)
            {
                Destroy(grabJoint);
                grabJoint = null;
            }

            isAttached = false;

            yield return new WaitForSeconds(0.5f);

            if (connectedLimb != null)
            {
                DisableCollisionWithPerson(connectedLimb.gameObject, false);
                connectedLimb = null;
            }

            Debug.Log("[ArmConnector] Flamethrower detached from limb");
        }

        private void DisableCollisionWithPerson(GameObject limbObject, bool ignore)
        {
            var person = limbObject.GetComponentInParent<PersonBehaviour>();
            if (person == null)
            {
                Debug.LogWarning("[ArmConnector] PersonBehaviour not found!");
                return;
            }

            Collider2D[] itemColliders = GetComponentsInChildren<Collider2D>();

            Collider2D[] personColliders = person.GetComponentsInChildren<Collider2D>();

            foreach (var itemCol in itemColliders)
            {
                foreach (var personCol in personColliders)
                {
                    if (itemCol != null && personCol != null)
                    {
                        Physics2D.IgnoreCollision(itemCol, personCol, ignore);
                    }
                }
            }

            Debug.Log($"[ArmConnector] Collision with person {(ignore ? "disabled" : "enabled")}");
        }

        private void OnDestroy()
        {
            StopAllCoroutines();

            if (isAttached && connectedLimb != null)
            {
                DisableCollisionWithPerson(connectedLimb.gameObject, false);
            }
        }
    }

    public class GrappingHook : CanShoot
    {
        private bool isFired = false;
        private GameObject hookObject;

        public AudioClip[] audioClips;
        private AudioSource audioSource;

        public float launchForce = 1000f;
        public Vector2 barrelPosition = new Vector2(0.15f, 0.08f);
        public Vector2 barrelDirection = new Vector2(0.2f, 0f);
        public Vector2 grappleConnector = new Vector2(-0.1f, 0f);

        public float ropeLength = 15f;
        public float reelSpeed = 0.1f;
        public float minRopeLength = 0.25f;

        private Sprite gunLoaded;
        private Sprite gun;
        private Sprite hook;

        private DistanceJoint2D ropeJoint;

        public override Vector2 BarrelPosition
        {
            get
            {
                return transform.TransformPoint(barrelPosition);
            }
        }

        public Vector2 BarrelDirection
        {
            get
            {
                return transform.TransformDirection(barrelDirection) * transform.localScale.x;
            }
        }

        void Awake()
        {
            gunLoaded = Mod.GrapplingHook;
            gun = Mod.Grappling;
            hook = Mod.Hook;

            SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();
            if (renderer != null && gunLoaded != null)
            {
                renderer.sprite = gunLoaded;
            }
        }

        void Start()
        {
            if (TryGetComponent(out PhysicalBehaviour pb))
            {
                pb.ContextMenuOptions.Buttons.Add(new ContextMenuButton("setRopeLength", "set Rope Length", "", OnUserSpawn));
            }
        }

        void OnUserSpawn()
        {
            Utils.OpenTextInputDialog<PhysicalBehaviour>(
                ropeLength.ToString() ?? "1",
                GetComponent<PhysicalBehaviour>(),
                (_, input) =>
                {
                    if (float.TryParse(input, out float value))
                    {
                        value = Mathf.Clamp(value, 0f, 999999999999f);
                        SetRopeLength(value);
                        ModAPI.Notify($"Length set to: {value}");
                    }
                },
                "setRopeLength", "Length"
            );
        }

        public void SetRopeLength(float newLength)
        {
            newLength = Mathf.Max(minRopeLength, newLength);

            ropeLength = newLength;

            if (ropeJoint != null)
            {
                ropeJoint.distance = ropeLength;
            }

            ModAPI.Notify($"Длина верёвки установлена на {ropeLength:F2} м");
        }

        void Use()
        {
            Shoot();
        }

        public override void Shoot()
        {
            if (!isFired)
            {
                GameObject prefab = ModAPI.FindSpawnable("Rod")?.Prefab;
                if (prefab == null)
                {
                    Debug.LogWarning("Префаб крюка не найден!");
                    return;
                }

                SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();
                if (renderer != null && gun != null)
                {
                    renderer.sprite = gun;
                    PhysicalBehaviour phys = gameObject.GetComponent<PhysicalBehaviour>();
                    if (phys != null)
                    {
                        phys.RefreshOutline();
                    }
                }

                Vector2 startPos = BarrelPosition;
                hookObject = Instantiate(prefab, startPos, transform.rotation);

                SetupHook(hookObject);

                CreateRope(hookObject);

                isFired = true;
                Debug.Log("Гарпун выстрелил!");
            }
            else
            {
                if (ropeJoint != null)
                {
                    StartCoroutine(ReelIn(ropeJoint));
                }
            }
        }

        private void SetupHook(GameObject hook)
        {
            Rigidbody2D rb = hook.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.mass = 5f;
                Vector2 dir = BarrelDirection;
                rb.AddForce(dir * launchForce, ForceMode2D.Impulse);
            }

            SpriteRenderer renderer = hook.GetComponent<SpriteRenderer>();
            if (renderer != null && this.hook != null)
            {
                renderer.sprite = this.hook;
            }
            PhysicalBehaviour phys = hook.GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.Properties = ModAPI.FindPhysicalProperties("Metal");
                phys.SpawnSpawnParticles = false;
                var boxcoll1 = phys.gameObject.GetComponent<BoxCollider2D>();
                boxcoll1.size = new Vector2(0.15f, 0.3f);
                boxcoll1.offset = new Vector2(0f, 0f);
            }

            GrappingHookInp hookInp = hook.GetComponent<GrappingHookInp>();
            if (hookInp == null)
            {
                hookInp = hook.AddComponent<GrappingHookInp>();
            }

            AddNoCollide(gameObject, hook);
        }

        private void CreateRope(GameObject hookObj)
        {
            if (hookObj == null) return;

            RemoveRope();

            ropeJoint = gameObject.AddComponent<DistanceJoint2D>();

            Rigidbody2D hookRb = hookObj.GetComponent<Rigidbody2D>();
            if (hookRb == null) return;

            ropeJoint.connectedBody = hookRb;
            ropeJoint.maxDistanceOnly = true;
            ropeJoint.enableCollision = false;
            ropeJoint.autoConfigureDistance = false;
            ropeJoint.breakForce = Mathf.Infinity;
            ropeJoint.breakTorque = Mathf.Infinity;

            ropeJoint.anchor = transform.InverseTransformPoint(BarrelPosition);
            ropeJoint.connectedAnchor = Vector2.zero;

            ropeJoint.distance = ropeLength;

            EnergyWireBehaviour energyWire = gameObject.AddComponent<EnergyWireBehaviour>();
            energyWire.WireColor = new Color(0.4f, 0.4f, 0.4f);
            energyWire.WireMaterial = Resources.Load<Material>("Materials/Wire");
            energyWire.WireWidth = 0.025f;
            energyWire.typedJoint = ropeJoint;
        }

        System.Collections.IEnumerator ReelIn(DistanceJoint2D joint)
        {
            joint.distance = ropeLength;
            float startDistance = joint.distance;
            Debug.Log("Начинаю втягивание с дистанции: " + startDistance);

            while (joint != null && joint.distance >= minRopeLength)
            {
                float currentDistance = joint.distance;

                joint.distance -= reelSpeed;

                if (Mathf.Approximately(currentDistance, joint.distance))
                {
                    Debug.LogWarning("Дистанция не изменяется: " + joint.distance);
                }

                if (Mathf.FloorToInt(joint.distance * 10) % 10 == 0)
                {
                    Debug.Log("Текущая дистанция втягивания: " + joint.distance);
                }

                yield return new WaitForSeconds(0.01f);
            }

            Debug.Log("Втягивание завершено. Конечная дистанция: " + (joint != null ? joint.distance.ToString() : "соединение удалено"));
            Reset();
        }

        private void Reset()
        {
            RemoveRope();

            SpriteRenderer renderer = gameObject.GetComponent<SpriteRenderer>();
            if (renderer != null && gunLoaded != null)
            {
                renderer.sprite = gunLoaded;
            }

            PhysicalBehaviour phys = GetComponent<PhysicalBehaviour>();
            if (phys != null)
            {
                phys.Properties = ModAPI.FindPhysicalProperties("Weapon");
                phys.RefreshOutline();
            }

            if (hookObject != null)
            {
                Destroy(hookObject);
                hookObject = null;
            }

            isFired = false;
        }

        private void RemoveRope()
        {
            DistanceJoint2D[] joints = gameObject.GetComponents<DistanceJoint2D>();
            foreach (var joint in joints)
            {
                Destroy(joint);
            }
            ropeJoint = null;

            EnergyWireBehaviour[] wires = gameObject.GetComponents<EnergyWireBehaviour>();
            foreach (var wire in wires)
            {
                Destroy(wire);
            }
        }

        private void AddNoCollide(GameObject limb, GameObject item)
        {
            if (limb == null || item == null) return;

            var noCollide = limb.AddComponent<NoCollide>();
            if (noCollide != null)
            {
                noCollide.NoCollideSetA = item.GetComponentsInChildren<Collider2D>();
                noCollide.NoCollideSetB = limb.GetComponentsInChildren<Collider2D>();
            }
        }

        void Update()
        {
            if (isFired && (hookObject == null || ropeJoint == null))
            {
                Reset();
            }
        }
    }

    public class GrappingHookInp : MonoBehaviour
    {
        private bool isAttached = false;
        private Rigidbody2D rb;
        private GameObject attachedObject;
        private FixedJoint2D attachmentJoint;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!isAttached && collision.gameObject.layer != LayerMask.NameToLayer("Player"))
            {
                ContactPoint2D contact = collision.GetContact(0);

                Rigidbody2D targetRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (targetRb != null)
                {
                    AttachToObject(collision.gameObject, contact.point);

                    if (rb != null)
                    {
                        rb.velocity = Vector2.zero;
                        rb.angularVelocity = 0f;
                    }

                    Debug.Log("Крюк прикрепился к объекту: " + collision.gameObject.name);
                }
            }
        }

        void AttachToObject(GameObject target, Vector2 worldAttachPoint)
        {
            if (target == null || isAttached) return;

            isAttached = true;
            attachedObject = target;

            attachmentJoint = gameObject.AddComponent<FixedJoint2D>();
            attachmentJoint.connectedBody = target.GetComponent<Rigidbody2D>();
            attachmentJoint.autoConfigureConnectedAnchor = false;

            Vector2 attachmentLocalPoint = target.transform.InverseTransformPoint(worldAttachPoint);
            attachmentJoint.connectedAnchor = attachmentLocalPoint;

            attachmentJoint.enableCollision = false;
            attachmentJoint.breakForce = float.PositiveInfinity;
            attachmentJoint.breakTorque = float.PositiveInfinity;
        }

        public void Detach()
        {
            if (isAttached && attachmentJoint != null)
            {
                Destroy(attachmentJoint);
                isAttached = false;
                attachedObject = null;

                if (rb != null)
                {
                    rb.drag = 0;
                    rb.angularDrag = 0.05f;
                }

                Debug.Log("Крюк отсоединился");
            }
        }

        public bool IsAttached()
        {
            return isAttached;
        }
    }

    public class SmokeBomb : MonoBehaviour
    {
        private Rigidbody2D rb;
        public float detectionRadius = 2f;
        public bool acid = false;
        public float acidDuration = 3f;
        public float acidTickRate = 0.1f;
        public float acidStrength = 0.01f;
        public float smokeShockAmount = 0.8f;

        private HashSet<PersonBehaviour> affectedPersons = new HashSet<PersonBehaviour>();

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void CreateSmokeEffect()
        {
            try
            {
                GameObject effect = ModAPI.CreateParticleEffect("EnormousExplosion", transform.position);

                if (effect == null)
                {
                    Debug.LogWarning("[SmokeBomb] Failed to create particle effect!");
                    return;
                }

                effect.transform.localScale *= 0.1f;

                ParticleSystem ps = effect.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    var main = ps.main;
                    main.startColor = acid
                        ? new Color(0.717f, 1f, 0.541f, 0.8f)
                        : new Color(0.8f, 0.8f, 0.8f, 0.8f);

                    main.duration = acid ? acidDuration : 2f;
                    main.startLifetime = 3f;

                    var renderer = ps.GetComponent<ParticleSystemRenderer>();
                    if (renderer != null)
                    {
                        renderer.sortingLayerName = "Bubbles";
                        renderer.sortingOrder = 1;
                    }
                }

                Debug.Log($"[SmokeBomb] Smoke effect created at {transform.position}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[SmokeBomb] Error creating smoke effect: {e.Message}");
            }
        }

        private void AffectNearbyPeople()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

            if (hits.Length == 0)
            {
                Debug.Log("[SmokeBomb] No objects found in radius");
                return;
            }

            Debug.Log($"[SmokeBomb] Found {hits.Length} colliders in radius");

            foreach (var hit in hits)
            {
                if (hit == null) continue;

                PersonBehaviour person = hit.GetComponent<PersonBehaviour>();

                if (person == null)
                {
                    LimbBehaviour limb = hit.GetComponent<LimbBehaviour>();
                    if (limb != null && limb.Person != null)
                    {
                        person = limb.Person;
                    }
                }

                if (person != null && !affectedPersons.Contains(person))
                {
                    affectedPersons.Add(person);
                    Debug.Log($"[SmokeBomb] Affecting person: {person.name}");

                    person.ShockLevel = Mathf.Min(person.ShockLevel + smokeShockAmount, 1f);
                    person.PainLevel = Mathf.Min(person.PainLevel + smokeShockAmount, 1f);

                    if (acid)
                    {
                        AddAcidEffect(person);
                    }
                }
            }

            if (affectedPersons.Count == 0)
            {
                Debug.Log("[SmokeBomb] No persons found to affect");
            }
        }

        private void AddAcidEffect(PersonBehaviour person)
        {
            if (person == null || person.gameObject == null)
            {
                Debug.LogWarning("[SmokeBomb] Cannot add acid effect: person is null");
                return;
            }

            AcidDissolver existingAcid = person.GetComponent<AcidDissolver>();
            if (existingAcid != null)
            {
                existingAcid.ExtendDuration(acidDuration);
                Debug.Log($"[SmokeBomb] Extended acid effect on {person.name}");
            }
            else
            {
                AcidDissolver acidComponent = person.gameObject.AddComponent<AcidDissolver>();
                acidComponent.Initialize(acidDuration, acidTickRate, acidStrength);
                Debug.Log($"[SmokeBomb] Added acid effect to {person.name}");
            }
        }

        public void Use()
        {
            Debug.Log("[SmokeBomb] Use() called");

            CreateSmokeEffect();
            AffectNearbyPeople();

            Destroy(gameObject, 0.1f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = acid ? Color.green : Color.gray;
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }

    public class AcidDissolver : MonoBehaviour
    {
        private PersonBehaviour person;
        private float duration;
        private float tickRate;
        private float acidStrength;
        private float elapsed = 0f;
        private float remainingDuration;

        public void Initialize(float duration, float tickRate, float acidStrength)
        {
            this.duration = duration;
            this.tickRate = tickRate;
            this.acidStrength = acidStrength;
            this.remainingDuration = duration;

            person = GetComponent<PersonBehaviour>();

            if (person == null)
            {
                Debug.LogError("[AcidDissolver] PersonBehaviour not found!");
                Destroy(this);
                return;
            }

            StartCoroutine(DissolveCoroutine());
            Debug.Log($"[AcidDissolver] Initialized on {person.name} for {duration}s");
        }

        public void ExtendDuration(float additionalTime)
        {
            remainingDuration += additionalTime;
            Debug.Log($"[AcidDissolver] Duration extended by {additionalTime}s (total: {remainingDuration}s)");
        }

        private IEnumerator DissolveCoroutine()
        {
            while (remainingDuration > 0f)
            {
                if (person == null || person.gameObject == null)
                {
                    Debug.Log("[AcidDissolver] Person destroyed, stopping effect");
                    Destroy(this);
                    yield break;
                }

                foreach (LimbBehaviour limb in person.Limbs)
                {
                    if (limb != null && limb.SkinMaterialHandler != null)
                    {
                        limb.SkinMaterialHandler.AcidProgress =
                            limb.SkinMaterialHandler.AcidProgress + acidStrength;
                    }
                }

                elapsed += tickRate;
                remainingDuration -= tickRate;
                yield return new WaitForSeconds(tickRate);
            }

            Debug.Log($"[AcidDissolver] Acid effect completed on {person.name} after {elapsed}s");
            Destroy(this);
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
        }
    }

    public class SoftKatana : MonoBehaviour, Messages.IOnBeforeSerialise, Messages.IOnAfterDeserialise
    {
        public PhysicalBehaviour PhysicalBehaviour;
        public Collider2D MainCollider;
        public Collider2D BladeCollider;
        public float minimumVelocity = 1f;
        public float softnes = 20f;
        public LineSegment LocalBladeLine;
        public LayerMask LayerMask = 10752;
        public bool slicing = true;

        public float slicingChance = 2.5f;
        public float damageMultiplier = 5f;

        private readonly Collider2D[] buffer = new Collider2D[16];
        private static readonly RaycastHit2D[] rayBuffer = new RaycastHit2D[16];
        private readonly Dictionary<PhysicalBehaviour, SoftConnection> softConnections = new Dictionary<PhysicalBehaviour, SoftConnection>();
        public Guid[] SerialisableVictims = new Guid[0];

        private void Start()
        {
            PhysicalBehaviour = GetComponent<PhysicalBehaviour>();
            BladeCollider = GetComponent<PolygonCollider2D>();
        }

        private void FixedUpdate()
        {
            this.ProcessSoftConnections(true, softnes);
        }

        private void ProcessSoftConnections(bool shouldCut = true, float connectionStrength = 0.5f)
        {
            int num = this.BladeCollider.OverlapCollider(new ContactFilter2D
            {
                layerMask = this.LayerMask,
                useLayerMask = true
            }, this.buffer);

            foreach (KeyValuePair<PhysicalBehaviour, SoftConnection> kvp in this.softConnections)
            {
                kvp.Value.shouldBeDeleted = true;
            }

            float num2 = this.PhysicalBehaviour.Charge * 0.1f;
            float num3 = Time.fixedDeltaTime * 0.02f;
            bool flag = false;

            for (int i = 0; i < num; i++)
            {
                Collider2D collider2D = buffer[i];
                if (collider2D.transform.root == transform.root) continue;

                if (Global.main.PhysicalObjectsInWorldByTransform.TryGetValue(collider2D.transform, out PhysicalBehaviour otherPhys))
                {
                    if (this.softConnections.TryGetValue(otherPhys, out SoftConnection softConnection))
                    {
                        softConnection.shouldBeDeleted = (!softConnection.coll || !softConnection.joint || !softConnection.phys);
                        if (!softConnection.shouldBeDeleted)
                        {
                            flag = true;
                            Vector3 position = this.GetHitPoint(collider2D);
                            softConnection.joint.anchor = softConnection.phys.transform.InverseTransformPoint(position);
                            softConnection.joint.maxForce = connectionStrength;
                            softConnection.joint.maxTorque = connectionStrength;
                        }
                    }
                    else if (shouldCut && !Physics2D.GetIgnoreCollision(collider2D, this.MainCollider))
                    {
                        this.SoftConnect(otherPhys, collider2D, connectionStrength);
                    }
                }
            }

            while (true)
            {
                KeyValuePair<PhysicalBehaviour, SoftConnection>? toRemove = null;
                foreach (var kv in this.softConnections)
                {
                    if (kv.Value.shouldBeDeleted)
                    {
                        toRemove = kv;
                        if (kv.Value.coll)
                        {
                            IgnoreCollisionStackController.RequestDontIgnoreCollision(kv.Value.coll, this.BladeCollider);
                            break;
                        }
                        break;
                    }
                }

                if (toRemove == null) break;

                var entry = toRemove.Value;
                if (entry.Value.joint)
                {
                    UnityEngine.Object.Destroy(entry.Value.joint);
                }

                this.softConnections.Remove(entry.Key);
            }
        }

        private void OnDestroy()
        {
            foreach (var kvp in this.softConnections)
            {
                IgnoreCollisionStackController.RequestDontIgnoreCollision(kvp.Value.coll, this.BladeCollider);
                UnityEngine.Object.Destroy(kvp.Value.joint);
            }
        }

        private Vector2 GetHitPoint(Collider2D coll)
        {
            Vector3 a = transform.TransformPoint(this.LocalBladeLine.A);
            Vector3 b = transform.TransformPoint(this.LocalBladeLine.B);
            Vector3 v = b - a;
            int hits = Physics2D.CircleCastNonAlloc(a, 0.05f, v, SoftKatana.rayBuffer, v.magnitude);
            for (int i = 0; i < hits; i++)
            {
                if (SoftKatana.rayBuffer[i].collider == coll)
                {
                    return SoftKatana.rayBuffer[i].point;
                }
            }

            Vector2 position = coll.ClosestPoint(transform.position);
            return this.BladeCollider.ClosestPoint(position);
        }

        public void OnBeforeSerialise()
        {
            this.SerialisableVictims = this.softConnections
                .Where(p => !p.Value.shouldBeDeleted && p.Value.phys && p.Value.joint && p.Value.coll)
                .Select(p =>
                {
                    try
                    {
                        return p.Value.phys.GetComponent<SerialisableIdentity>().UniqueIdentity;
                    }
                    catch
                    {
                        Debug.LogWarning("SoftKatana victim missing SerialisableIdentity");
                        return default(Guid);
                    }
                }).ToArray();
        }

        public void OnAfterDeserialise(List<GameObject> gameobjects)
        {
            var ids = gameobjects.SelectMany(c => c.GetComponentsInChildren<SerialisableIdentity>());
            for (int i = 0; i < this.SerialisableVictims.Length; i++)
            {
                var id = this.SerialisableVictims[i];
                var match = ids.FirstOrDefault(s => s.UniqueIdentity == id);
                if (match != null && match.TryGetComponent(out PhysicalBehaviour phys))
                {
                    this.SoftConnect(phys, phys.GetComponent<Collider2D>(), 0.5f);
                }
                else
                {
                    Debug.LogWarning($"SoftKatana: Failed to reconnect victim {id}");
                }
            }
        }

        private void SoftConnect(PhysicalBehaviour otherPhys, Collider2D coll, float connectionStrength)
        {
            if (!otherPhys || !coll) return;

            Vector2 hitPoint = this.GetHitPoint(coll);
            ContactPoint2D[] contacts = new ContactPoint2D[10];
            int numContacts = coll.GetContacts(contacts);

            float actualConnectionStrength = connectionStrength;

            var joint = otherPhys.gameObject.AddComponent<FrictionJoint2D>();
            joint.autoConfigureConnectedAnchor = true;
            joint.enableCollision = true;
            joint.maxForce = actualConnectionStrength;
            joint.maxTorque = actualConnectionStrength;
            joint.connectedBody = this.PhysicalBehaviour.rigidbody;
            joint.anchor = otherPhys.transform.InverseTransformPoint(hitPoint);

            LimbBehaviour limb = otherPhys.GetComponent<LimbBehaviour>();

            otherPhys.BroadcastMessage("Stabbed", SendMessageOptions.DontRequireReceiver);
            otherPhys.BroadcastMessage("Shot", new Shot((transform.position - otherPhys.transform.position).normalized, hitPoint, 50f), SendMessageOptions.DontRequireReceiver);

            if (UnityEngine.Random.value >= slicingChance && !limb.ImmuneToDamage)
            {
                otherPhys.BroadcastMessage("Slice", SendMessageOptions.DontRequireReceiver);
            }

            IgnoreCollisionStackController.RequestIgnoreCollision(coll, this.BladeCollider);
            this.softConnections.Add(otherPhys, new SoftConnection(joint, otherPhys, coll));
        }
    }

    public class SoftConnection
    {
        public FrictionJoint2D joint;
        public PhysicalBehaviour phys;
        public Collider2D coll;
        public bool shouldBeDeleted;

        public SoftConnection(FrictionJoint2D joint, PhysicalBehaviour phys, Collider2D coll)
        {
            this.joint = joint;
            this.phys = phys;
            this.coll = coll;
            this.shouldBeDeleted = false;
        }
    }

    public class Cape : MonoBehaviour
    {
        public int numberOfPoints = 10;
        public float pointSpacing = 0.042f;
        public Vector3[] offsets = new Vector3[]
        {
            new Vector3(-0.2f, 0.12f, 0),
            new Vector3(-0.2f, 0.12f, 0),
            new Vector3(-0.2f, 0.12f, 0),
            new Vector3(-0.2f, 0.12f, 0),
            new Vector3(-0.2f, 0.12f, 0)
        };
        public float sizeMultiplier = 3f;
        public LineRenderer[] lineRenderers;
        public GameObject[][] capePointsArray;
        public Color capeColor = Color.white;
        private Vector3[][] positionsArray;
        public Texture2D capeTexture;
        private bool capeEnabled = true;
        private ContextMenuButton toggleCapeButton;
        public GameObject capeholder;
        public int layer = 1;
        public string layer2;
        public bool collided = true;

        private bool isTransitioning = false;
        private float transitionDuration = 1.0f;
        private float transitionTimer = 0f;
        public Color startColor;
        private Color originalColor;
        private Color targetColor = Color.black;

        private Vector3[][] fixedPointsLocalPositionsArray;

        private int numberOfCapes = 5;

        void Start()
        {
            lineRenderers = new LineRenderer[numberOfCapes];
            capePointsArray = new GameObject[numberOfCapes][];
            positionsArray = new Vector3[numberOfCapes][];
            fixedPointsLocalPositionsArray = new Vector3[numberOfCapes][];

            for (int capeIndex = 0; capeIndex < numberOfCapes; capeIndex++)
            {
                GameObject capeObject = new GameObject("Cape_" + capeIndex);
                capeObject.transform.parent = transform;
                capeObject.transform.localPosition = Vector3.zero;
                capeObject.transform.localRotation = Quaternion.identity;
                capeObject.transform.localScale = Vector3.one;

                lineRenderers[capeIndex] = capeObject.AddComponent<LineRenderer>();
                lineRenderers[capeIndex].positionCount = numberOfPoints;
                lineRenderers[capeIndex].startWidth = 0.1f * sizeMultiplier;
                lineRenderers[capeIndex].endWidth = 0.1f * sizeMultiplier;

                var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

                if (capeTexture != null)
                {
                    Material material = new Material(Shader.Find("Sprites/Default"));
                    material.mainTexture = capeTexture;
                    lineRenderers[capeIndex].material = material;
                    lineRenderers[capeIndex].startColor = capeColor;
                    lineRenderers[capeIndex].endColor = capeColor;

                    if (spriteRenderer != null)
                    {
                        if (layer2 == null)
                        {
                            lineRenderers[capeIndex].sortingLayerName = spriteRenderer.sortingLayerName;
                        }
                        else
                        {
                            lineRenderers[capeIndex].sortingLayerName = layer2;
                        }

                        lineRenderers[capeIndex].sortingOrder = spriteRenderer.sortingOrder + layer;
                    }
                }
                else
                {
                    lineRenderers[capeIndex].material = new Material(Shader.Find("Sprites/Default"));
                    lineRenderers[capeIndex].startColor = Color.red;
                    lineRenderers[capeIndex].endColor = Color.red;
                }

                startColor = lineRenderers[capeIndex].startColor;
                originalColor = lineRenderers[capeIndex].startColor;

                lineRenderers[capeIndex].useWorldSpace = false;
                lineRenderers[capeIndex].alignment = LineAlignment.View;

                capePointsArray[capeIndex] = new GameObject[numberOfPoints];
                positionsArray[capeIndex] = new Vector3[numberOfPoints];
                fixedPointsLocalPositionsArray[capeIndex] = new Vector3[2];

                Vector3 currentOffset = offsets[capeIndex % offsets.Length];

                for (int i = 0; i < numberOfPoints; i++)
                {
                    GameObject point = new GameObject("CapePoint_" + capeIndex + "_" + i);
                    point.transform.parent = transform;

                    Vector3 localPos;
                    if (i == 0)
                    {
                        localPos = currentOffset;
                    }
                    else
                    {
                        localPos = currentOffset + new Vector3(0, -i * pointSpacing * sizeMultiplier, 0);
                    }

                    point.transform.localPosition = localPos;

                    if (i < 2)
                    {
                        fixedPointsLocalPositionsArray[capeIndex][i] = localPos;
                    }

                    Rigidbody2D rb = point.AddComponent<Rigidbody2D>();

                    if (i < 2)
                    {
                        rb.bodyType = RigidbodyType2D.Kinematic;
                        rb.gravityScale = 0f;
                    }
                    else
                    {
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        rb.gravityScale = 1f;
                        rb.mass = 0.1f;
                        rb.drag = 1.2f;
                    }

                    CircleCollider2D collider = point.AddComponent<CircleCollider2D>();
                    collider.radius = 0.02f * sizeMultiplier;

                    point.gameObject.AddComponent<SpriteRenderer>();
                    point.gameObject.layer = collided ? 9 : 10;
                    var pointPhys = point.gameObject.GetOrAddComponent<PhysicalBehaviour>();
                    if (pointPhys != null)
                    {
                        var softProperties = ModAPI.FindPhysicalProperties("Soft");
                        if (softProperties != null)
                        {
                            pointPhys.Properties = softProperties;
                        }
                        pointPhys.HasOutline = false;
                        pointPhys.ShowOutline = false;
                        pointPhys.SpawnSpawnParticles = false;
                        pointPhys.DisplayBloodDecals = false;
                        pointPhys.InitialMass = 0.1f;
                        pointPhys.TrueInitialMass = 0.1f;
                    }

                    foreach (var col in transform.root.GetComponentsInChildren<Collider2D>())
                    {
                        Physics2D.IgnoreCollision(collider, col);
                    }

                    capePointsArray[capeIndex][i] = point;
                    positionsArray[capeIndex][i] = point.transform.localPosition;
                }

                for (int i = 0; i < numberOfPoints - 1; i++)
                {
                    DistanceJoint2D joint = capePointsArray[capeIndex][i].AddComponent<DistanceJoint2D>();
                    joint.connectedBody = capePointsArray[capeIndex][i + 1].GetComponent<Rigidbody2D>();
                    joint.autoConfigureDistance = false;
                    joint.distance = pointSpacing * sizeMultiplier;

                    HingeJoint2D hinge = capePointsArray[capeIndex][i].AddComponent<HingeJoint2D>();
                    hinge.connectedBody = capePointsArray[capeIndex][i + 1].GetComponent<Rigidbody2D>();
                    hinge.autoConfigureConnectedAnchor = true;
                    hinge.useLimits = true;

                    JointAngleLimits2D limits = new JointAngleLimits2D();
                    limits.min = -60f;
                    limits.max = 60f;
                    hinge.limits = limits;
                }
            }

            toggleCapeButton = new ContextMenuButton("toggleCape", "Toggle Cape", "Toggle Cape", ToggleCape);
            GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(toggleCapeButton);
        }

        public void NewCape(Texture2D tex)
        {
            var spriteRenderer = gameObject.GetComponent<SpriteRenderer>();

            for (int capeIndex = 0; capeIndex < numberOfCapes; capeIndex++)
            {
                if (tex != null)
                {
                    Material material = new Material(Shader.Find("Sprites/Default"));
                    material.mainTexture = tex;
                    lineRenderers[capeIndex].material = material;
                    lineRenderers[capeIndex].startColor = Color.white;
                    lineRenderers[capeIndex].endColor = Color.white;

                    if (spriteRenderer != null)
                    {
                        if (layer2 == null)
                        {
                            lineRenderers[capeIndex].sortingLayerName = spriteRenderer.sortingLayerName;
                        }
                        else
                        {
                            lineRenderers[capeIndex].sortingLayerName = layer2;
                        }

                        lineRenderers[capeIndex].sortingOrder = spriteRenderer.sortingOrder + layer;
                    }
                }
                else
                {
                    lineRenderers[capeIndex].material = new Material(Shader.Find("Sprites/Default"));
                    lineRenderers[capeIndex].startColor = Color.red;
                    lineRenderers[capeIndex].endColor = Color.red;
                }
            }
        }

        void Update()
        {
            if (!capeEnabled) return;

            for (int capeIndex = 0; capeIndex < numberOfCapes; capeIndex++)
            {
                for (int i = 0; i < 2; i++)
                {
                    if (capePointsArray[capeIndex][i] != null)
                    {
                        capePointsArray[capeIndex][i].transform.localPosition = fixedPointsLocalPositionsArray[capeIndex][i];

                        Rigidbody2D rb = capePointsArray[capeIndex][i].GetComponent<Rigidbody2D>();
                        if (rb != null)
                        {
                            rb.velocity = Vector2.zero;
                            rb.angularVelocity = 0f;
                        }
                    }
                }

                Vector3[] positions = new Vector3[(numberOfPoints - 1) * 10 + 1];

                for (int i = 0; i < numberOfPoints - 1; i++)
                {
                    Vector3 p0 = (i > 0) ? capePointsArray[capeIndex][i - 1].transform.localPosition : capePointsArray[capeIndex][i].transform.localPosition;
                    Vector3 p1 = capePointsArray[capeIndex][i].transform.localPosition;
                    Vector3 p2 = capePointsArray[capeIndex][i + 1].transform.localPosition;
                    Vector3 p3 = (i < numberOfPoints - 2) ? capePointsArray[capeIndex][i + 2].transform.localPosition : capePointsArray[capeIndex][i + 1].transform.localPosition;

                    for (int j = 0; j < 10; j++)
                    {
                        float t = j / 10f;
                        positions[i * 10 + j] = 0.5f * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (-p0 + 3 * p1 - 3 * p2 + p3) * t * t * t);
                    }
                }

                positions[positions.Length - 1] = capePointsArray[capeIndex][numberOfPoints - 1].transform.localPosition;

                lineRenderers[capeIndex].positionCount = positions.Length;
                lineRenderers[capeIndex].SetPositions(positions);

                if (transform.root.localScale.x < 0)
                {
                    lineRenderers[capeIndex].widthMultiplier = -1f;
                }
                else
                {
                    lineRenderers[capeIndex].widthMultiplier = 1f;
                }
            }
        }

        public void SetCapeColor(Color color)
        {
            for (int capeIndex = 0; capeIndex < numberOfCapes; capeIndex++)
            {
                if (lineRenderers[capeIndex] != null)
                {
                    lineRenderers[capeIndex].startColor = color;
                    lineRenderers[capeIndex].endColor = color;
                }
            }
        }

        public void ToggleCape()
        {
            capeEnabled = !capeEnabled;

            for (int capeIndex = 0; capeIndex < numberOfCapes; capeIndex++)
            {
                if (lineRenderers[capeIndex] != null)
                {
                    lineRenderers[capeIndex].enabled = capeEnabled;
                }

                if (capePointsArray[capeIndex] != null)
                {
                    for (int i = 0; i < capePointsArray[capeIndex].Length; i++)
                    {
                        var point = capePointsArray[capeIndex][i];
                        if (point == null) continue;

                        var collider = point.GetComponent<Collider2D>();
                        var rb = point.GetComponent<Rigidbody2D>();
                        var spriteRenderer = point.GetComponent<SpriteRenderer>();

                        if (capeEnabled)
                        {
                            if (spriteRenderer != null)
                                spriteRenderer.enabled = true;

                            if (collider != null)
                                collider.enabled = true;

                            if (rb != null)
                            {
                                if (i < 2)
                                {
                                    rb.gravityScale = 0f;
                                    rb.bodyType = RigidbodyType2D.Kinematic;
                                    point.transform.localPosition = fixedPointsLocalPositionsArray[capeIndex][i];
                                }
                                else
                                {
                                    rb.gravityScale = 1f;
                                    rb.bodyType = RigidbodyType2D.Dynamic;
                                }
                            }
                        }
                        else
                        {
                            if (spriteRenderer != null)
                                spriteRenderer.enabled = false;

                            if (collider != null)
                                collider.enabled = false;

                            if (rb != null)
                            {
                                rb.gravityScale = 0f;
                                rb.velocity = Vector2.zero;
                                rb.angularVelocity = 0f;
                            }
                        }
                    }
                }
            }

            if (capeholder != null)
            {
                capeholder.SetActive(capeEnabled);
            }
        }
    }

    public class BagSystem : MonoBehaviour
    {
        public static Sprite Background = Mod.Background;
        public static Sprite Exit = Mod.Exit;
        public static Sprite ButtonSprite = Mod.Button;

        [SerializeField] public List<string> itemsToSpawn;
        public Vector2 startPosition = new Vector2(0f, -0.5f);

        private GripBehaviour grip;
        private PhysicalBehaviour physical;
        private ActivationPropagation activation;
        private string selectedItemName = null;

        private GameObject ui;
        private TMPro.TextMeshProUGUI selectedNameText;
        private Transform buttonContainer;

        private Vector3 StartPosition => transform.TransformPoint(startPosition);

        void Start()
        {
            grip = GetComponent<GripBehaviour>();
            physical = GetComponent<PhysicalBehaviour>();
            activation = new ActivationPropagation();

            if (physical == null)
            {
                Debug.LogError("PhysicalBehaviour not found!");
                return;
            }

            CreateUI();

            physical.ContextMenuOptions.Buttons.Add(new ContextMenuButton(
                "ChooseItem", "Choose Item", "Select which item to spawn",
                () => ui.SetActive(true)
            ));
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.H)
                && SelectionController.Main.SelectedObjects.Contains(physical)
                && grip.CurrentlyHolding?.gameObject == null
                && !string.IsNullOrEmpty(selectedItemName))
            {
                StartCoroutine(SpawnAndActivateWithDelay(selectedItemName, 1f));
            }
        }

        private IEnumerator SpawnAndActivateWithDelay(string itemName, float delay)
        {
            SpawnItem(itemName);
            yield return null;
            grip.Use(activation);
        }

        private void CreateUI()
        {
            GameObject canvas = GameObject.Find("Canvas");

            ui = new GameObject("BagSystemUI");
            ui.transform.SetParent(canvas.transform);
            ui.transform.SetSiblingIndex(1);

            RectTransform uiTransform = ui.AddComponent<RectTransform>();
            uiTransform.localScale = Vector3.one;
            uiTransform.sizeDelta = new Vector2(900, 870f);
            uiTransform.anchoredPosition = Vector2.zero;

            Image backgroundImage = ui.AddComponent<Image>();
            backgroundImage.sprite = Background ?? null;
            if (backgroundImage.sprite == null)
                backgroundImage.color = new Color(0f, 0f, 0f, 0.75f);

            GameObject gridObj = new GameObject("Grid");
            gridObj.transform.SetParent(ui.transform);
            RectTransform gridTransform = gridObj.AddComponent<RectTransform>();
            gridTransform.anchorMin = new Vector2(0, 0);
            gridTransform.anchorMax = new Vector2(1, 1);
            gridTransform.offsetMin = new Vector2(20, -60);
            gridTransform.offsetMax = new Vector2(-20, -100);
            gridTransform.localScale = Vector3.one;

            GridLayoutGroup grid = gridObj.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(200, 200);
            grid.spacing = new Vector2(15, 15);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;

            buttonContainer = gridTransform;

            GameObject applyObj = new GameObject("ApplyButton");
            applyObj.transform.SetParent(ui.transform);
            var applyImage = applyObj.AddComponent<Image>();
            applyImage.sprite = ButtonSprite;

            Button applyBtn = applyObj.AddComponent<Button>();
            applyBtn.onClick.AddListener(() => ui.SetActive(false));

            RectTransform applyRect = applyObj.GetComponent<RectTransform>();
            applyRect.sizeDelta = new Vector2(250, 80);
            applyRect.anchorMin = new Vector2(0.5f, 0);
            applyRect.anchorMax = new Vector2(0.5f, 0);
            applyRect.pivot = new Vector2(0.5f, 0f);
            applyRect.anchoredPosition = new Vector2(0, 15);

            GameObject applyTextObj = new GameObject("ApplyText");
            applyTextObj.transform.SetParent(applyObj.transform);
            var textComponent = applyTextObj.AddComponent<TMPro.TextMeshProUGUI>();
            textComponent.text = "Close";
            textComponent.font = canvas.transform.Find("NotificationArea/Notification/TextMeshPro Text").GetComponent<TMPro.TextMeshProUGUI>().font;
            textComponent.fontSize = 45;
            textComponent.color = Color.white;
            textComponent.alignment = TMPro.TextAlignmentOptions.Center;

            RectTransform textRect = applyTextObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(ui.transform);
            var titleText = titleObj.AddComponent<TMPro.TextMeshProUGUI>();
            titleText.text = "Choose Item";
            titleText.font = canvas.transform.Find("NotificationArea/Notification/TextMeshPro Text").GetComponent<TMPro.TextMeshProUGUI>().font;
            titleText.fontSize = 35;
            titleText.color = Color.white;
            titleText.alignment = TMPro.TextAlignmentOptions.Center;

            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 1);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.pivot = new Vector2(0.5f, 1);
            titleRect.sizeDelta = new Vector2(0, 80);
            titleRect.anchoredPosition = new Vector2(0, -10);

            GameObject selName = new GameObject("SelectedItemName");
            selName.transform.SetParent(ui.transform);

            selectedNameText = selName.AddComponent<TMPro.TextMeshProUGUI>();
            selectedNameText.font = canvas.transform.Find("NotificationArea/Notification/TextMeshPro Text").GetComponent<TMPro.TextMeshProUGUI>().font;
            selectedNameText.fontSize = 28;
            selectedNameText.color = Color.white;
            selectedNameText.alignment = TMPro.TextAlignmentOptions.Center;
            selectedNameText.text = "";

            RectTransform selNameRect = selName.GetComponent<RectTransform>();
            selNameRect.anchorMin = new Vector2(0, 0);
            selNameRect.anchorMax = new Vector2(1, 0);
            selNameRect.pivot = new Vector2(0.5f, 0f);
            selNameRect.sizeDelta = new Vector2(0, 35);
            selNameRect.anchoredPosition = new Vector2(0, 100);

            GameObject closeObj = new GameObject("CloseButton");
            closeObj.transform.SetParent(ui.transform);
            var closeImg = closeObj.AddComponent<Image>();
            closeImg.sprite = Exit;

            RectTransform closeRect = closeObj.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1, 1);
            closeRect.anchorMax = new Vector2(1, 1);
            closeRect.pivot = new Vector2(1, 1);
            closeRect.anchoredPosition = new Vector2(-5, -5);
            closeRect.sizeDelta = new Vector2(60, 60);
            closeRect.localScale = Vector3.one * 0.7f;

            Button closeBtn = closeObj.AddComponent<Button>();
            closeBtn.onClick.AddListener(() => ui.SetActive(false));

            ui.SetActive(false);

            foreach (string item in itemsToSpawn)
            {
                var spawnable = ModAPI.FindSpawnable(item);
                Sprite previewSprite = spawnable?.ViewSprite;

                GameObject button = new GameObject(item);
                button.transform.SetParent(buttonContainer, false);

                Image buttonImage = button.AddComponent<Image>();
                buttonImage.sprite = previewSprite;

                RectTransform rect = button.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200, 200);
                rect.localScale = Vector3.one;

                Button uiButton = button.AddComponent<Button>();
                string copy = item;
                uiButton.onClick.AddListener(() =>
                {
                    selectedItemName = copy;
                    Debug.Log($"[BagSystem] Selected item: {selectedItemName}");
                    if (selectedNameText != null)
                        selectedNameText.text = $"<align=center>{copy}</align>";
                });
            }
        }

        private void SpawnItem(string name)
        {
            var spawnable = ModAPI.FindSpawnable(name);
            if (spawnable == null)
            {
                Debug.LogError($"[BagSystem] Spawnable not found for '{name}'");
                return;
            }

            var baseRotation = transform.rotation;
            var rot = baseRotation * (transform.root.localScale.x > 0 ? Quaternion.Euler(0, 0, -90) : Quaternion.Euler(0, 0, 90));

            GameObject spawned = Instantiate(spawnable.Prefab, StartPosition, rot);
            if (spawned == null)
            {
                Debug.LogError($"[BagSystem] Failed to instantiate '{name}'");
                return;
            }

            CatalogBehaviour.PerformMod(spawnable, spawned);

            Vector3 scale = spawned.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(transform.root.localScale.x);
            spawned.transform.localScale = scale;

            Debug.Log($"[BagSystem] Spawned: {name} at {StartPosition}");
        }
    }
}
