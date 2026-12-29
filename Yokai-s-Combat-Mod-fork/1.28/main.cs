using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEngine.UI;
using System.Linq;
using TMPro;
using UnityEngine.Events;


namespace Mod
{
    public class Mod
    {
        public static void Main()
        {

category.Create("Yokai's Combat Mod", "", ModAPI.LoadSprite("yokaisawesomemod.png", 4));

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "YOKAI Shivo 12",
        DescriptionOverride = "Combat knife project. YOKAI Corporations civillian-classed SHIVO knife. Not stolen from karambit totally.",
        NameToOrderByOverride = "!",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"),
        ThumbnailOverride = ModAPI.LoadSprite("yokaishivothumb.png"),
        AfterSpawn = (Instance) =>
        { 
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaishivo12.png");
            Instance.FixColliders();
        }  
    }
);


ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Sword"),
        NameOverride = "YOKAI Annihilator",
        DescriptionOverride = "YOKAI katana. Very sharp.",
        NameToOrderByOverride = "!",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"),
        ThumbnailOverride = ModAPI.LoadSprite("yokaiannihilatorthumb.png"),
        AfterSpawn = (Instance) =>
        { 
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaiannihilator.png");
            Instance.FixColliders();
        }  
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "YOKAI Shivo 11",
        DescriptionOverride = "First YOKAI knife. Used for kitchen and quick combat purposes. Mostly military purposes.",
        NameToOrderByOverride = "!",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"),
        ThumbnailOverride = ModAPI.LoadSprite("yokaishivo11thumb.png"),
        AfterSpawn = (Instance) =>
        { 
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaishivo11.png");
            Instance.FixColliders();
        }  
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Knife"),
        NameOverride = "YOKAI Shivo 13",
        DescriptionOverride = "Newer Shivo 12 model, except not a collectors.",
        NameToOrderByOverride = "!",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"),
        ThumbnailOverride = ModAPI.LoadSprite("yed_model_2.png"),
        AfterSpawn = (Instance) =>
        { 
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yed_model_2.png");
            Instance.FixColliders();
        }  
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Pistol"),
        NameOverride = "YOKAI Kort 18",
        DescriptionOverride = "This is one of the sidearms from the YOKAI gun corperation. 1st model",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaikort18thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaikort18.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 40f;
            customCartridge.StartSpeed *= 74f;
            customCartridge.PenetrationRandomAngleMultiplier *= 1f;
            customCartridge.Recoil *= 8.4f;
            customCartridge.ImpactForce *= 0.5f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Pistol"),
        NameOverride = "YOKAI Kort 19",
        DescriptionOverride = "Improved Kort 18 with sights and better damage. Less accuracy though for longer ranges.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaikort19thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaikort19.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 65f;
            customCartridge.StartSpeed *= 95f;
            customCartridge.PenetrationRandomAngleMultiplier *= 1.6f;
            customCartridge.Recoil *= 6.5f;
            customCartridge.ImpactForce *= 7f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Revolver"),
        NameOverride = "YOKAI Retriever",
        DescriptionOverride = "Father of all revolvers. AKA FOAR",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokairetrieverthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokairetriever.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 80f;
            customCartridge.StartSpeed *= 75f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 8f;
            customCartridge.ImpactForce *= 10f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Pistol"),
        NameOverride = "YOKAI Xev 42",
        DescriptionOverride = "Modified revolver to become a pistol. Does revolver damage, fires like a pistol.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("xev42thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("xev42.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 25f;
            customCartridge.StartSpeed *= 30f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 4.5f;
            customCartridge.ImpactForce *= 10f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Shotgun"),
        NameOverride = "YOKAI B63 Compact",
        DescriptionOverride = "The smaller version of the in-the-works b63 shotgun. Still packs a punch.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaib63compactthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaib63compact.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 25f;
            customCartridge.StartSpeed *= 20f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 6.5f;
            customCartridge.ImpactForce *= 1.2f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Shotgun"),
        NameOverride = "YOKAI B63",
        DescriptionOverride = "Standard shotgun. Normally used for hunting animals.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaib63thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaib63.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 120f;
            customCartridge.StartSpeed *= 74f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.2f;
            customCartridge.Recoil *= 4.3f;
            customCartridge.ImpactForce *= 10f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Shotgun"),
        NameOverride = "YOKAI Huey 10",
        DescriptionOverride = "Combat shotgun. Newer version of the B63 compact.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("hue_62thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("hue_62thumb.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 120f;
            customCartridge.StartSpeed *= 94f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.2f;
            customCartridge.Recoil *= 4.3f;
            customCartridge.ImpactForce *= 11f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Assault Rifle"),
        NameOverride = "YOKAI D1A",
        DescriptionOverride = "First rifle of the D1A Class. Rivals the AUG A1",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaid1athunb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaid1a.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 120f;
            customCartridge.StartSpeed *= 55f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.2f;
            customCartridge.Recoil *= 4.3f;
            customCartridge.ImpactForce *= 8f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Assault Rifle"),
        NameOverride = "YOKAI Rattler-H",
        DescriptionOverride = "Does exactly what the model name says. Rattles and destroys.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokairattler-hthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokairattler-h.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 120f;
            customCartridge.StartSpeed *= 75f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.2f;
            customCartridge.Recoil *= 4.3f;
            customCartridge.ImpactForce *= 12f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Submachine Gun"),
        NameOverride = "YOKAI Yui 12",
        DescriptionOverride = "First SMG of the YOKAI corporation. Fire rate excellent, but bullets do less damage.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaiyui12thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaiyui12.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 30f;
            customCartridge.StartSpeed *= 50f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 3.4f;
            customCartridge.ImpactForce *= 4f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Submachine Gun"),
        NameOverride = "YOKAI Night Vector",
        DescriptionOverride = "Excelling firerate, better sights. More damage.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokainightvectorthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokainightvector.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 55f;
            customCartridge.StartSpeed *= 55f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 4f;
            customCartridge.ImpactForce *= 6.5f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Submachine Gun"),
        NameOverride = "YOKAI Dawn Vector",
        DescriptionOverride = "Rivals our Night Vector. Still has the same firerate, bullets fly faster and more penetration.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaidawnvectorthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaidawnvector.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 45f;
            customCartridge.StartSpeed *= 42f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 2.5f;
            customCartridge.ImpactForce *= 5f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Submachine Gun"),
        NameOverride = "YOKAI RSP-51",
        DescriptionOverride = "Compact SMG. Smaller version of the night vector.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("rsp51thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("rsp51.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 40f;
            customCartridge.StartSpeed *= 38f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.6f;
            customCartridge.Recoil *= 2.9f;
            customCartridge.ImpactForce *= 4f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);


ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Soviet Submachine Gun"),
        NameOverride = "YOKAI Thompson",
        DescriptionOverride = "This is a throwback to one of the scrapped YOKAI SMG's. This was supposed to be the 1st, but we did some remodeling.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaithompsonthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaithompson.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 30f;
            customCartridge.StartSpeed *= 32f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 3.4f;
            customCartridge.ImpactForce *= 4f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Soviet Submachine Gun"),
        NameOverride = "YOKAI Jax-21",
        DescriptionOverride = "Older SMG model. Was used in the war of people playground in 1920.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("jaks21thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("jaks21.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 47f;
            customCartridge.StartSpeed *= 32f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.4f;
            customCartridge.Recoil *= 3.2f;
            customCartridge.ImpactForce *= 3.7f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Light Machine Gun"),
        NameOverride = "YOKAI Chopper",
        DescriptionOverride = "YOKAI's largest bullet-feeding gun. Takes 50 bullets for 1 full clip. First MG of the YOKAI corporation",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokaichopperthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaichopper.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 45f;
            customCartridge.StartSpeed *= 31f;
            customCartridge.PenetrationRandomAngleMultiplier *= 0.2f;
            customCartridge.Recoil *= 6.5f;
            customCartridge.ImpactForce *= 6f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("AK-47"),
        NameOverride = "YOKAI RKB-50",
        DescriptionOverride = "First assault rifle made by the YOKAI corporation. Good accuracy, rivals the AK.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("yokairkb50thumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokairkb50.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 37f;
            customCartridge.StartSpeed *= 35;
            customCartridge.PenetrationRandomAngleMultiplier *= 1.1f;
            customCartridge.Recoil *= 7.9f;
            customCartridge.ImpactForce *= 0.2f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);

ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Sniper Rifle"),
        NameOverride = "YOKAI G13-Browning",
        DescriptionOverride = "High-Powered sniper rifle. Has recoil, but packs a punch. First YOKAI sniper.",
        CategoryOverride = ModAPI.FindCategory("Yokai's Combat Mod"), 
        ThumbnailOverride = ModAPI.LoadSprite("brownthumb.png"),
        NameToOrderByOverride = "!",
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("yokaig13browner.png");
            var firearm = Instance.GetComponent<FirearmBehaviour>();
            Cartridge customCartridge = ModAPI.FindCartridge("9mm"); 
            customCartridge.name = "ExampleCartridge";
            customCartridge.Damage *= 35f;
            customCartridge.StartSpeed *= 28f;
            customCartridge.PenetrationRandomAngleMultiplier *= 1.1f;
            customCartridge.Recoil *= 7.5f;
            customCartridge.ImpactForce *= 17.5f;
            firearm.Cartridge = customCartridge;
            Instance.FixColliders();
        }
    }
);









        }
    }
}
