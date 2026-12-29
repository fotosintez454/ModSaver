using UnityEngine;

namespace HadoukenMod
{
    public class Mod
    {
        public static void OnLoad()
        {
            if (!InputSystem.Has(Tuning.InputId))
                ModAPI.RegisterInput("Hadouken (tap or hold)", Tuning.InputId, KeyCode.F);
        }

        public static void Main()
        {
            Assets.Load();
            Sounds.Load();

            if (!ModAPI.FindCategory(Tuning.CategoryName))
                ModAPI.RegisterCategory(Tuning.CategoryName, "Hadouken ability", Assets.CategoryIcon);

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Brick"),
                NameOverride = "Hadouken Ability Giver",
                NameToOrderByOverride = "Hadouken Ability Giver",
                DescriptionOverride = "Touch a living human with it to grant the Hadouken. Tap F for a quick blast, hold F to charge. Options are in the context menu of both hands.",
                CategoryOverride = ModAPI.FindCategory(Tuning.CategoryName),
                ThumbnailOverride = Assets.GiverThumb,
                AfterSpawn = (instance) =>
                {
                    instance.GetComponent<SpriteRenderer>().sprite = Assets.Giver;
                    instance.FixColliders();
                    instance.GetOrAddComponent<AbilityGiver>();
                }
            });
        }
    }
}
