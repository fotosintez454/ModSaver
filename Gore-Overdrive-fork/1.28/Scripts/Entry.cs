
using UnityEngine;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register<GoreController>();

            SpawnableAsset human = ModAPI.FindSpawnable("Human");
            if (human != null)
            {
                ModAPI.Register(new Modification
                {
                    OriginalItem = human,
                    NameOverride = "Gore Overdrive Human",
                    DescriptionOverride = "A human tuned for heavier bleeding, harsher impacts and more frequent limb shattering.",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("Assets/thumbnail.png"),
                    AfterSpawn = (instance) =>
                    {
                        PersonBehaviour person = instance.GetComponent<PersonBehaviour>();
                        if (person != null)
                        {
                            GoreController.ApplyToPerson(person, GoreController.Enabled);
                        }
                    }
                });
            }

            ModAPI.Notify("Gore Overdrive loaded. Press F8 to toggle the effects.");
        }
    }

    public class GoreController : MonoBehaviour
    {
        public static bool Enabled = true;

        private float scanTimer;
        private const float ScanInterval = 1.15f;

        private void Start()
        {
            RefreshAllPeople();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F8))
            {
                Enabled = !Enabled;
                RefreshAllPeople();
                ModAPI.Notify(Enabled
                    ? "Gore Overdrive: ON"
                    : "Gore Overdrive: OFF");
            }

            if (!Enabled)
            {
                return;
            }

            scanTimer += Time.unscaledDeltaTime;
            if (scanTimer < ScanInterval)
            {
                return;
            }

            scanTimer = 0f;
            RefreshAllPeople();
        }

        private static void RefreshAllPeople()
        {
            PersonBehaviour[] people = Object.FindObjectsOfType<PersonBehaviour>();
            for (int i = 0; i < people.Length; i++)
            {
                ApplyToPerson(people[i], Enabled);
            }
        }

        public static void ApplyToPerson(PersonBehaviour person, bool enabled)
        {
            if (person == null || person.Limbs == null)
            {
                return;
            }

            foreach (LimbBehaviour limb in person.Limbs)
            {
                if (limb == null)
                {
                    continue;
                }

                GoreOverdriveOriginals originals = limb.GetComponent<GoreOverdriveOriginals>();
                if (originals == null)
                {
                    originals = limb.gameObject.AddComponent<GoreOverdriveOriginals>();
                    originals.Store(limb);
                }

                if (enabled)
                {
                    limb.ImpactDamageMultiplier = Mathf.Max(
                        originals.ImpactDamageMultiplier,
                        originals.ImpactDamageMultiplier * 1.45f);

                    limb.BreakingThreshold = Mathf.Max(
                        0.05f,
                        originals.BreakingThreshold * 0.78f);

                    limb.ShatteredObjectChance = Mathf.Clamp01(
                        Mathf.Max(
                            originals.ShatteredObjectChance * 2.2f,
                            originals.ShatteredObjectChance + 0.18f));

                    if (limb.CirculationBehaviour != null && originals.HasCirculation)
                    {
                        limb.CirculationBehaviour.BloodLossRateMultiplier = Mathf.Max(
                            originals.BloodLossRateMultiplier * 2.8f,
                            originals.BloodLossRateMultiplier + 1.5f);
                    }
                }
                else
                {
                    limb.ImpactDamageMultiplier = originals.ImpactDamageMultiplier;
                    limb.BreakingThreshold = originals.BreakingThreshold;
                    limb.ShatteredObjectChance = originals.ShatteredObjectChance;

                    if (limb.CirculationBehaviour != null && originals.HasCirculation)
                    {
                        limb.CirculationBehaviour.BloodLossRateMultiplier = originals.BloodLossRateMultiplier;
                    }
                }
            }
        }
    }

    public class GoreOverdriveOriginals : MonoBehaviour
    {
        public float ImpactDamageMultiplier;
        public float BreakingThreshold;
        public float ShatteredObjectChance;
        public float BloodLossRateMultiplier;
        public bool HasCirculation;

        public void Store(LimbBehaviour limb)
        {
            ImpactDamageMultiplier = limb.ImpactDamageMultiplier;
            BreakingThreshold = limb.BreakingThreshold;
            ShatteredObjectChance = limb.ShatteredObjectChance;

            HasCirculation = limb.CirculationBehaviour != null;
            BloodLossRateMultiplier = HasCirculation
                ? limb.CirculationBehaviour.BloodLossRateMultiplier
                : 1f;
        }
    }
}
