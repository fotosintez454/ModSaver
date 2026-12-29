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
        OriginalItem = ModAPI.FindSpawnable("Pistol"),
        NameOverride = "Yellogun",
        DescriptionOverride = "World War era pistol developed by the Germans.",
        CategoryOverride = ModAPI.FindCategory("Firearms"),
        ThumbnailOverride = ModAPI.LoadSprite("pistol.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("pistol.png");
            Instance.FixColliders();

            var firearm = Instance.GetComponent<FirearmBehaviour>();

            Cartridge customCartridge = ModAPI.FindCartridge("9mm");
            customCartridge.name = "7.63×25mm Mauser";
            customCartridge.Damage *= 0.6f;
            customCartridge.StartSpeed *= 1.5f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f;
            customCartridge.Recoil *= 0.7f;
            customCartridge.ImpactForce *= 0.7f;

            firearm.Cartridge = customCartridge;

            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("c96_1.wav"),
                ModAPI.LoadSound("c96_2.wav"),
                ModAPI.LoadSound("c96_3.wav"),
            };

            Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
        NameOverride = "AK47",
        DescriptionOverride = "russian gun.",
        CategoryOverride = ModAPI.FindCategory("Firearms"),
        ThumbnailOverride = ModAPI.LoadSprite("ak.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("ak.png");

            var firearm = Instance.GetComponent<FirearmBehaviour>();

            Cartridge customCartridge = ModAPI.FindCartridge("9mm");
            customCartridge.name = "7.63×25mm ak";
            customCartridge.Damage *= 0.8f;
            customCartridge.StartSpeed *= 1.5f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.5f;
            customCartridge.Recoil *= 0.7f;
            customCartridge.ImpactForce *= 0.7f;

            firearm.Cartridge = customCartridge;

            firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("c96_1.wav"),
                ModAPI.LoadSound("c96_2.wav"),
                ModAPI.LoadSound("c96_3.wav"),
            };

            Instance.FixColliders();
        }
    }
);

            
        }
    }
}
