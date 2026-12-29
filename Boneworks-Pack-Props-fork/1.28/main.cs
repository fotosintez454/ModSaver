using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod
{
        public static void Main()
        {
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Plastic Barrel"),
        NameOverride = "Melonbelly Barrel [BWP: Props]",
        DescriptionOverride = "",
        CategoryOverride = ModAPI.FindCategory("Misc."),
        ThumbnailOverride = ModAPI.LoadSprite("melonbelly/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("melonbelly/melonbelly.png");
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Crate"),
        NameOverride = "Bonebox [BWP: Props]",
        DescriptionOverride = "Open the comment section and comment on my awful recreation of the skull graphic with caution.",
        CategoryOverride = ModAPI.FindCategory("Misc."),
        ThumbnailOverride = ModAPI.LoadSprite("bonebox/thumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("bonebox/bonebox.png");
            Instance.FixColliders();
        }
    }
);

        }
    }
}
