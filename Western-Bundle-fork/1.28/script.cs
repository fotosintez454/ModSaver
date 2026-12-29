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
            CategoryBuilder.Create("Western Bundle", "Western things", ModAPI.LoadSprite("Cthumb.png"));
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Revolver"),
        NameOverride = "Revolver - WB",
        DescriptionOverride = "Revolver",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("revolver.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("revolver.png");

            var firearm = Instance.GetComponent<FirearmBehaviour>();

            Cartridge customCartridge = ModAPI.FindCartridge("9mm");
            customCartridge.name = "7.63×25mm Revolver";
            customCartridge.Damage *= 1f;
            customCartridge.StartSpeed *= 1.5f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.8f;
            customCartridge.Recoil *= 2.5f;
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
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Sheriff - WB",
        DescriptionOverride = "just sheriff",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("sheriff thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("sheriff.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Bandit - WB",
        DescriptionOverride = "just bandit",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("bandit thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("bandit.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
        NameOverride = "Rifle - WB",
        DescriptionOverride = "Rifle",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("rifle.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("rifle.png");

            var firearm = Instance.GetComponent<FirearmBehaviour>();

            Cartridge customCartridge = ModAPI.FindCartridge("9mm");
            customCartridge.name = "7.63×25mm M1Garand";
            customCartridge.Damage *= 2f;
            customCartridge.StartSpeed *= 1.5f;
            customCartridge.PenetrationRandomAngleMultiplier *= 1.4f;
            customCartridge.Recoil *= 3.5f;
            customCartridge.ImpactForce *= 0.9f;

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
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Barman - WB",
        DescriptionOverride = "just barman",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("barman thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("barman.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);




ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Soap"),
        NameOverride = "Material - WB",
        DescriptionOverride = "just material",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("material.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("material.png");
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Indian - WB",
        DescriptionOverride = "just an indian",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("indian thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("indian.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Spear"),
        NameOverride = "Spear - WB",
        DescriptionOverride = "just spear",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("spear.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("spear.png");
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Cowboy 1 - WB",
        DescriptionOverride = "just cowboy",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("cowboy1 thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("cowboy1.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "Knife - WB",
        DescriptionOverride = "just knife",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("knife.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("knife.png");
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Cowboy 2 - WB",
        DescriptionOverride = "just cowboy",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("cowboy2 thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("cowboy2.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Citizen1 - WB",
        DescriptionOverride = "just citizen",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("citizen1 thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("citizen1.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);



ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Woman Citizen1 - WB",
        DescriptionOverride = "just citizen",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("woman citizen1 thumb.png"),
        AfterSpawn = (Instance) =>
        {
            var skin = ModAPI.LoadTexture("woman citizen1.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var person = Instance.GetComponent<PersonBehaviour>();

            person.SetBodyTextures(skin, flesh, bone, 1);

            person.SetBruiseColor(86, 62, 130);
            person.SetSecondBruiseColor(154, 0, 7);
            person.SetThirdBruiseColor(207, 206, 120);
            person.SetRottenColour(202, 199, 104);
            person.SetBloodColour(108, 0, 4);
        }
    }
);




ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Shotgun"),
        NameOverride = "Double barrel shotgun - WB",
        DescriptionOverride = "just double barrel shotgun",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("Shotgun.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Shotgun.png");

            var firearm = Instance.GetComponent<FirearmBehaviour>();

            Cartridge customCartridge = ModAPI.FindCartridge("9mm");
            customCartridge.name = "7.63×25mm Shotgun";
            customCartridge.Damage *= 3f;
            customCartridge.StartSpeed *= 1.8f;
            customCartridge.PenetrationRandomAngleMultiplier *= 1.8f;
            customCartridge.Recoil *= 4f;
            customCartridge.ImpactForce *= 2f;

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
        OriginalItem = ModAPI.FindSpawnable("Shotgun"),
        NameOverride = "Double barrel shotgun - WB",
        DescriptionOverride = "just double barrel shotgun",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("Shotgun.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Shotgun.png");

            var firearm = Instance.GetComponent<FirearmBehaviour>();

            Cartridge customCartridge = ModAPI.FindCartridge("9mm");
            customCartridge.name = "7.63×25mm Shotgun";
            customCartridge.Damage *= 3f;
            customCartridge.StartSpeed *= 1.8f;
            customCartridge.PenetrationRandomAngleMultiplier *= 1.8f;
            customCartridge.Recoil *= 4f;
            customCartridge.ImpactForce *= 2f;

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
        NameOverride = "Lever action rifle - WB",
        DescriptionOverride = "just Lever action rifle",
        CategoryOverride = ModAPI.FindCategory("Western Bundle"),
        ThumbnailOverride = ModAPI.LoadSprite("LeverRifle.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("LeverRifle.png");

            var firearm = Instance.GetComponent<FirearmBehaviour>();

            Cartridge customCartridge = ModAPI.FindCartridge("9mm");
            customCartridge.name = "7.63×25mm Shotgun";
            customCartridge.Damage *= 1.8f;
            customCartridge.StartSpeed *= 2.2f;
            customCartridge.PenetrationRandomAngleMultiplier *= 3f;
            customCartridge.Recoil *= 2f;
            customCartridge.ImpactForce *= 1f;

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
