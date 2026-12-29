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
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "Black knife",
        DescriptionOverride = "It is a black knife.",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("knifethumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("knife.png");
             Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "hole knife",
        DescriptionOverride = "It is a hole knife.",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("hknifethumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("hknife.png");
             Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Sword"),
        NameOverride = "Wood Katana",
        DescriptionOverride = "Japanese training weapon.",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("katanathumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("katana.png");
             Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "Steel dagger",
        DescriptionOverride = "Steel dagger.",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("daggerthumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("dagger.png");
             Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Hammer"),
        NameOverride = "Ban Hammer",
        DescriptionOverride = "ban npc .",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("humthumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("hum.png");
             Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Sword"),
        NameOverride = "shadow sword",
        DescriptionOverride = "shadow sword.",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("shadthumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("shadswo.png");
             Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Baseball Bat"),
        NameOverride = "bludgeon",
        DescriptionOverride = "bludgeon.",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("maczthumb.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("macz.png");
             Instance.FixColliders();
        }
    }
);



            
        }
    }
}
