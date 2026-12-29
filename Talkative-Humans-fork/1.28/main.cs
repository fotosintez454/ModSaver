using UnityEngine;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Human"),
                NameOverride = "Talkative Human",
                DescriptionOverride = "A human who comments on what happens around them.",
                CategoryOverride = ModAPI.FindCategory("Entities"),
                ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                AfterSpawn = instance =>
                {
                    if (instance != null && instance.GetComponent<TalkativeHuman>() == null)
                    {
                        instance.AddComponent<TalkativeHuman>();
                    }
                }
            });

            ModAPI.Register(new Modification()
            {
                OriginalItem = ModAPI.FindSpawnable("Rod"),
                NameOverride = "Make Nearby Humans Talk",
                DescriptionOverride = "Give every living human in the scene a voice.",
                CategoryOverride = ModAPI.FindCategory("Entities"),
                ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                AfterSpawn = instance =>
                {
                    foreach (PersonBehaviour person in UnityEngine.Object.FindObjectsOfType<PersonBehaviour>())
                    {
                        if (person != null && person.gameObject.GetComponent<TalkativeHuman>() == null)
                        {
                            person.gameObject.AddComponent<TalkativeHuman>();
                        }
                    }

                    ModAPI.Notify("Nearby humans can now talk.");
                    if (instance != null) UnityEngine.Object.Destroy(instance);
                }
            });
        }
    }
}
