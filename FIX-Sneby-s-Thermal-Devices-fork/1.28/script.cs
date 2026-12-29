using UnityEngine;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                    NameOverride = "Infra Modulator",
                    NameToOrderByOverride = "gyro1",
                    DescriptionOverride = "Sends a <i>continuous</i> activation signal when heated above the specified temp [ <b>IN <color=red>FAHRENHEIT</color></b>, default is 212F ]. Activate for single/double trigger.",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("s1.png"),
                    AfterSpawn = delegate(GameObject instance)
                    {
                        instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("1.png");
                        instance.FixColliders();
                        instance.AddComponent<First>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                    NameOverride = "Volta Converter",
                    NameToOrderByOverride = "gyro2",
                    DescriptionOverride = "Turns high heat into electricity.",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("s2.png"),
                    AfterSpawn = delegate(GameObject instance)
                    {
                        instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("2.png");
                        instance.FixColliders();
                        instance.AddComponent<Volta>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                    NameOverride = "Thermal Dissipator",
                    NameToOrderByOverride = "gyro3",
                    DescriptionOverride = "A compacted ingot of a special alloy that allows it to cool faster than plain metal.",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("s3.png"),
                    AfterSpawn = delegate(GameObject instance)
                    {
                        instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("3.png");
                        instance.FixColliders();
                        instance.AddComponent<HeatSync>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Small I-Beam"),
                    NameOverride = "Burn Lamp",
                    NameToOrderByOverride = "gyro4",
                    DescriptionOverride = "A lamp powered by heat alone.",
                    CategoryOverride = ModAPI.FindCategory("Machinery"),
                    ThumbnailOverride = ModAPI.LoadSprite("s4.png"),
                    AfterSpawn = delegate(GameObject instance)
                    {
                        instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("4.png");
                        instance.FixColliders();
                        instance.AddComponent<Lamp>();
                    }
                }
            );
        }
    }
}
