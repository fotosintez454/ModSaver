using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class Mod : MonoBehaviour
    {
          public bool Automatic;

        public static void Main()
        {
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Sword"),
        NameOverride = "CTTC- \n ULTRA-BEAM SWORD",
        DescriptionOverride = "Activate To Shoot Beam \n MY EEEEYYYYEEES!!!!!!!!!!!!!!",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
        AfterSpawn = (Instance) =>
        {

                               Instance.AddComponent<EMP>();
        
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Red.png");          
            Instance.FixColliders();
        }
    }
);

            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "CTTC- \n HI-TECH SABER",
        DescriptionOverride = "Activate To Turn It On (will turn off automaticly after 15 seconds) \n This is a SHITTY lightsaber :/",
        CategoryOverride = ModAPI.FindCategory("Melee"),
        ThumbnailOverride = ModAPI.LoadSprite("thumb5.png"),
        AfterSpawn = (Instance) =>
        {

                               Instance.AddComponent<EMP4>();
        
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Red2.png");          
            Instance.FixColliders();
        }
    }
);
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Hammer"),
        NameOverride = "CTTC- \n SPACE BLASTER",
        DescriptionOverride = "ACTIVATE TO SHOOT \n Totally Made For Childs....",
        CategoryOverride = ModAPI.FindCategory("Firearms"),
        ThumbnailOverride = ModAPI.LoadSprite("thumb2.png"),
        AfterSpawn = (Instance) =>
        {

                        var childObject = new GameObject("glow");
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("gunR.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");

                               Instance.AddComponent<EMP2>();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Redgun.png");          
            Instance.FixColliders();
        }
    }
);
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Hammer"),
        NameOverride = "CTTC- \n GALAXY BLOWER",
        DescriptionOverride = "ACTIVATE TO SHOOT \n  THIS THING IS A BIG BOI",
        CategoryOverride = ModAPI.FindCategory("Firearms"),
        ThumbnailOverride = ModAPI.LoadSprite("thumb11.png"),
        AfterSpawn = (Instance) =>
        {

                               Instance.AddComponent<Awake4>();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("boom.png");          
            Instance.FixColliders();
        }
    }
);
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Hammer"),
        NameOverride = "CTTC- \n TACTICAL BLASTER",
        DescriptionOverride = "ACTIVATE TO SHOOT \n  I like this one alot",
        CategoryOverride = ModAPI.FindCategory("Firearms"),
        ThumbnailOverride = ModAPI.LoadSprite("thumb12.png"),
        AfterSpawn = (Instance) =>
        {

                               Instance.AddComponent<Awake1>();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Redgun2.png");          
            Instance.FixColliders();
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n TACTICAL SOLIDER",
                    DescriptionOverride = "Activate His Arms To Shoot A Rope \n  O SHI HE GOT 2 WHIPERS RUNN",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb4.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                        var head = Instance.transform.Find("Head");

arm1.gameObject.AddComponent<EMP3>();
arm2.gameObject.AddComponent<EMP3>();
arm1.gameObject.AddComponent<EMP7>();
arm2.gameObject.AddComponent<EMP7>();

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye3.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(0f, 1f, 1f, 0.25f);
                        eyeSprite.sortingLayerName = "Top";

                        var eye = ModAPI.CreateLight(head, Color.cyan, 2.5f, 2.5f);
                        eye.transform.localPosition = new Vector3(0.04f, 0.1f, 0f);


                        var skin = ModAPI.LoadTexture("super1.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n Corrupted Solider (???)",
                    DescriptionOverride = "Activate His Arms To Shoot A Huge Beam,  Activate His Chest To Shoot A Even Bigger Beam \n  Friend or Enemy?",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb10.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                        var head = Instance.transform.Find("Head");

arm1.gameObject.AddComponent<EMP9>();
upper.gameObject.AddComponent<EMP8>();
arm2.gameObject.AddComponent<EMP9>();

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye4.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(0f, 0.2f, 1f, 0.45f);
                        eyeSprite.sortingLayerName = "Top";

                       GameObject wing = new GameObject();
                        wing.transform.parent = upper;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape4.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(1f, 0f, 1f, 0.11f);
                        wingprite.sortingLayerName = "Top";

                        var eye = ModAPI.CreateLight(head, Color.blue, 2.5f, 2.5f);
                        eye.transform.localPosition = new Vector3(0.04f, 0.1f, 0f);


                        var skin = ModAPI.LoadTexture("super5.png");
                        var flesh = ModAPI.LoadTexture("hurt2.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 1000000000000f;
                            body.InitialHealth += 1000000000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 10000000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n XXL BEAM SOLIDER",
                    DescriptionOverride = "Activate His CHEST To Shoot A HUGE Beam \n  This guy is too powerful to not destroy the world",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb9.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                        var head = Instance.transform.Find("Head");

upper.gameObject.AddComponent<EMP11>();

                       GameObject wing = new GameObject();
                        wing.transform.parent = upper;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape4.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(0f, 1f, 0.5f, 0.11f);
                        wingprite.sortingLayerName = "Top";

                       GameObject win = new GameObject();
                        win.transform.parent = upper;
                        win.transform.localPosition = new Vector4(0f, 0f);
                        win.transform.localScale = new Vector4(1f, 1f);

                        var winprite = win.AddComponent<SpriteRenderer>();

                        winprite.sprite = ModAPI.LoadSprite("cape44.png");
                        winprite.material = ModAPI.FindMaterial("Sprites-Default");
                        winprite.color = new Color(1f, 1f, 1f, 1f);
                        winprite.sortingLayerName = "Top";

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(0f, 1f, 0f, 0.35f);
                        eyeSprite.sortingLayerName = "Top";


                        var skin = ModAPI.LoadTexture("super4.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
        }
    }
);

           
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n ARM-SABER SOLIDER",
                    DescriptionOverride = "Activate His Arms To Use The Arm Saber \n  hes gonna make ya a G cut",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb8.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                        var head = Instance.transform.Find("Head");

    arm1.gameObject.AddComponent<EMP10>();
    arm2.gameObject.AddComponent<EMP10>();
arm1.gameObject.AddComponent<EMP12>();
    arm2.gameObject.AddComponent<EMP12>();

                       GameObject wing = new GameObject();
                        wing.transform.parent = upper;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape3.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(1f, 1f, 1f, 0.12f);
                        wingprite.sortingLayerName = "Top";

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye3.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(1f, 1f, 1f, 0.25f);
                        eyeSprite.sortingLayerName = "Top";



                        var skin = ModAPI.LoadTexture("super3.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n HAND-BEAM SOLIDER",
                    DescriptionOverride = "Activate His Arms To Shoot A Beam \n  High Five! O wait...",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb16.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                        var head = Instance.transform.Find("Head");

    arm2.gameObject.AddComponent<Cyborg>();
arm1.gameObject.AddComponent<Cyborg>();

                       GameObject wing = new GameObject();
                        wing.transform.parent = upper;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape3.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(0f, 0.1f, 1f, 0.12f);
                        wingprite.sortingLayerName = "Top";

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye3.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(0f, 0.1f, 1f, 0.25f);
                        eyeSprite.sortingLayerName = "Top";



                        var skin = ModAPI.LoadTexture("super8.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n SUPER JUMP SOLIDER",
                    DescriptionOverride = "Activate One Of His Foot To Do Big Jump \n    hes like  i n  the moun :>",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb6.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var leg1 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
                        var leg2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                         var upper2 = Instance.transform.Find("Body").Find("LowerBody");
                        var head = Instance.transform.Find("Head");


                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye3.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(1f, 1f, 0f, 0.25f);
                        eyeSprite.sortingLayerName = "Top";

                        var eye = ModAPI.CreateLight(head, Color.yellow, 2.5f, 2.5f);
                        eye.transform.localPosition = new Vector3(0.04f, 0.1f, 0f);


                        var skin = ModAPI.LoadTexture("super2.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
List<GameObject> Jetts = new List<GameObject>();
            List<Collider2D> collider2Ds = new List<Collider2D>();
            bool Flying = false;


            foreach (var item in person.Limbs)
            {
                 if (item.gameObject.name == "Foot" || item.gameObject.name == "Foot" || item.gameObject.name == "Foot" || item.gameObject.name == "FootFront")
                {
                    item.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {


                        GameObject Brink = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Detached Laser Cannon").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.startColor = Color.yellow;
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.yellow;
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.colorGradient = new Gradient();
                        Brink.transform.localScale += new Vector3(1.1f, 1.5f, 0);
                        ModAPI.CreateParticleEffect("Flash", item.gameObject.transform.position);
                        item.gameObject.GetComponent<AudioSource>().Play();
                        Brink.transform.position = item.gameObject.transform.position;
                        Brink.transform.eulerAngles = item.gameObject.transform.eulerAngles;
                        if (person.transform.localScale.x < 0)
                            Brink.transform.eulerAngles += new Vector3(0, 0, 90);
                        else Brink.transform.eulerAngles += new Vector3(0, 0, -90);
                        AudioSource audio = item.gameObject.AddComponent<AudioSource>();
                        AudioClip Sound = ModAPI.LoadSound("reverse.wav");
                        audio.spatialBlend = 1;
                    };
                }
            }
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n SPACE SOLIDER",
                    DescriptionOverride = "Activate His Head To Shoot Laser \n Activate His Chest To Use Jetpack \n     Dam he stylish",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb3.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                        var head = Instance.transform.Find("Head");


                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(1f, 0f, 0f, 0.25f);
                        eyeSprite.sortingLayerName = "Top";

                        var eye = ModAPI.CreateLight(head, Color.red, 2.5f, 2.5f);
                        eye.transform.localPosition = new Vector3(0.04f, 0.1f, 0f);


                       GameObject wings = new GameObject();
                        wings.transform.parent = upper;
                        wings.transform.localPosition = new Vector4(-0.2f, 0f);
                        wings.transform.localScale = new Vector4(1f, 1f);

                        var wingsprite = wings.AddComponent<SpriteRenderer>();

                        wingsprite.sprite = ModAPI.LoadSprite("hand.png");
                        wingsprite.material = ModAPI.FindMaterial("Sprites-Default");
                        wingsprite.color = new Color(1f, 1f, 1f, 1f);
                        wingsprite.sortingLayerName = "Top";

                       GameObject wing = new GameObject();
                        wing.transform.parent = upper;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape3.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(1f, 0f, 0f, 0.12f);
                        wingprite.sortingLayerName = "Top";

                        var skin = ModAPI.LoadTexture("super.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }

 List<GameObject> Jetts = new List<GameObject>();
            List<Collider2D> collider2Ds = new List<Collider2D>();
            bool Flying = false;


            foreach (var item in person.Limbs)
            {
                 if (item.gameObject.name == "Head")
                {
                    item.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {


                        GameObject Brink = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.startColor = Color.red;
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.red;
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.colorGradient = new Gradient();
                        Brink.transform.localScale += new Vector3(1.1f, 1.5f, 0);
                        ModAPI.CreateParticleEffect("Flash", item.gameObject.transform.position);
                        item.gameObject.GetComponent<AudioSource>().Play();
                        Brink.transform.position = item.gameObject.transform.position;
                        Brink.transform.eulerAngles = item.gameObject.transform.eulerAngles;
                        if (person.transform.localScale.x < 0)
                            Brink.transform.eulerAngles += new Vector3(0, 0, 180);
                        else Brink.transform.eulerAngles += new Vector3(0, 0, 0);
                        AudioSource audio = item.gameObject.AddComponent<AudioSource>();
                        AudioClip Sound = ModAPI.LoadSound("reverse.wav");
                        audio.spatialBlend = 1;
                    };
                }
                else if (item.gameObject.name == "Body" || item.gameObject.name == "UpperBody")
                {
                    item.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {
                        
                        if (!Flying)
                        {
                            foreach (var item2 in person.Limbs)
                            {
                                Debug.Log(item.gameObject.name);
                                item2.PhysicalBehaviour.MakeWeightless();
                                
                                item2.PhysicalBehaviour.InitialMass = +0.3f;
                                if (item.gameObject.name == "Body" || item2.gameObject.name == "UpperBody")
                                {
                                    GameObject Jets = GameObject.Instantiate(ModAPI.FindSpawnable("Mini Thruster").Prefab);
                                    Jets.GetComponent<PhysicalBehaviour>().ShowOutline = false;
                                    Jets.GetComponent<PhysicalBehaviour>().Selectable = false;

                                    foreach (var item3 in person.Limbs)
                                    {
                                        Physics2D.IgnoreCollision(item3.GetComponent<Collider2D>(), Jets.GetComponent<Collider2D>());
                                    }
                                    foreach (var item4 in collider2Ds)
                                    {
                                        Physics2D.IgnoreCollision(item4, Jets.GetComponent<Collider2D>());
                                    }
                                    collider2Ds.Add(Jets.GetComponent<Collider2D>());
                                    Jets.transform.SetParent(item2.transform, false);
                                    Jets.transform.position = item2.transform.position;
                                    Jets.transform.eulerAngles = item2.transform.eulerAngles;
                                    Jets.transform.eulerAngles += new Vector3(0, 0, 81);
                                    Jets.transform.localPosition = new Vector4(-0.3f, 0f);
                                    
                                    Jets.GetComponent<ThrusterbedBehaviour>().ThrustingForce = 0f;
                                    Jets.GetComponent<PhysicalBehaviour>().MakeWeightless();
                                    Jets.GetComponent<SpriteRenderer>().sprite = null;
                                    item2.gameObject.AddComponent<FixedJoint2D>().connectedBody = Jets.GetComponent<Rigidbody2D>();
                                    foreach (var auds in Jets.GetComponents<AudioSource>())
                                    {
                                    }
                                    Jets.GetComponent<ThrusterbedBehaviour>().Activated = false;
                                    Jetts.Add(Jets);

                                }
                            }


                        }
                        else
                        {
                            foreach (var item2 in person.Limbs)
                            {
                                item2.PhysicalBehaviour.InitialMass = 0f;
                                item2.PhysicalBehaviour.MakeWeightful();
                             
                            }
                            foreach (var item5 in collider2Ds)
                            {
                                GameObject.Destroy(item5.gameObject);
                            }
                            collider2Ds = new List<Collider2D>();
                        }
                        Flying = !Flying;
                    };
                }
            }
        } 
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Gorse"),
                    NameOverride = "CTTC- \n Hi-Tech Gorse",
                    DescriptionOverride = "Activate His Head To Shoot Laser \n \n             guy:awww its so cute! \n             gorse:*turns back* \n             guy:AAAARRRGHH!!!!!!!!!!!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb7.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        
                        var skin = ModAPI.LoadTexture("Gorsus2.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, null, null);

                        var leg1 = Instance.transform.Find("body").Find("right bottom leg");
                        var leg2 = Instance.transform.Find("body").Find("right bottom leg background");
                        var leg3 = Instance.transform.Find("body").Find("left bottom leg");
                        var leg4 = Instance.transform.Find("body").Find("left bottom leg background");
                        var head = Instance.transform.Find("body");

head.gameObject.AddComponent<EMP5>();    

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0.02f, 0.25f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("turret.png");
                        eyeSprite.material = ModAPI.FindMaterial("Sprites-Default");
                        eyeSprite.color = new Color(1f, 1f, 1f, 1f);
                        eyeSprite.sortingLayerName = "Top";                 
                      

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = 0f;
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                        }
        } 
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n MULTI-SOLIDER",
                    DescriptionOverride = "Activate One Of His Foot To Do A Medium Jump,  Activate His Chest To Shoot Medium Beam, Activate His Head To Shoot Laser \n  He got alot of similar attacks to the other ones but they are a little bit less effective...",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb13.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var leg1 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
                        var leg2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                         var upper2 = Instance.transform.Find("Body").Find("LowerBody");
                        var head = Instance.transform.Find("Head");

head.gameObject.AddComponent<EMP2>(); 
upper.gameObject.AddComponent<Awake1>(); 

                       GameObject wing = new GameObject();
                        wing.transform.parent = upper;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape3.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(1f, 0.1f, 0.1f, 0.11f);
                        wingprite.sortingLayerName = "Top";

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(1f, 0f, 0.1f, 0.25f);
                        eyeSprite.sortingLayerName = "Top";

                        var eye = ModAPI.CreateLight(head, Color.red, 2.5f, 2.5f);
                        eye.transform.localPosition = new Vector3(0.04f, 0.1f, 0f);


                        var skin = ModAPI.LoadTexture("super6.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 100000000f;
                            body.InitialHealth += 100000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 1000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
body.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                       }
List<GameObject> Jetts = new List<GameObject>();
            List<Collider2D> collider2Ds = new List<Collider2D>();
            bool Flying = false;


            foreach (var item in person.Limbs)
            {
                 if (item.gameObject.name == "Foot" || item.gameObject.name == "Foot" || item.gameObject.name == "Foot" || item.gameObject.name == "FootFront")
                {
                    item.gameObject.AddComponent<UseEventTrigger>().Action = () =>
                    {


                        GameObject Brink = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Blaster Rifle").Prefab.GetComponent<BlasterBehaviour>().Bolt);
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.startColor = Color.red;
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.endColor = Color.red;
                        Brink.GetComponent<BlasterboltBehaviour>().Trail.colorGradient = new Gradient();
                        Brink.transform.localScale += new Vector3(1.1f, 1.5f, 0);
                        ModAPI.CreateParticleEffect("Spark", item.gameObject.transform.position);
                        item.gameObject.GetComponent<AudioSource>().Play();
                        Brink.transform.position = item.gameObject.transform.position;
                        Brink.transform.eulerAngles = item.gameObject.transform.eulerAngles;
                        if (person.transform.localScale.x < 0)
                            Brink.transform.eulerAngles += new Vector3(0, 0, 90);
                        else Brink.transform.eulerAngles += new Vector3(0, 0, -90);
                        AudioSource audio = item.gameObject.AddComponent<AudioSource>();
                        AudioClip Sound = ModAPI.LoadSound("reverse.wav");
                        audio.spatialBlend = 1;
                     };
                }
            }
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n Laser Solider",
                    DescriptionOverride = "Activate His Head To Shoot A Huge Beam \n  KAAA-BIIIIMMMMM!!!!!!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb14.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
                        var head = Instance.transform.Find("Head");

head.gameObject.AddComponent<Awake8>();

                        GameObject wing = new GameObject();
                        wing.transform.parent = head;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape4.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(0f, 1f, 1.1f, 0.31f);
                        wingprite.sortingLayerName = "Top";


                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(0f, 1f, 1.1f, 0.31f);
                        eyeSprite.sortingLayerName = "Top";


                        var skin = ModAPI.LoadTexture("super7.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 1000000000f;
                            body.InitialHealth += 1000000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 10000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = -2000000000000f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
        } 
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "CTTC- \n BLAST SOLIDER",
                    DescriptionOverride = "Activate His Chest, Middle Body Or Lower Body To Shoot Blasts \n    Pow! Pow! Pow!",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb15.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var person = Instance.GetComponent<PersonBehaviour>();

                        var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                        var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                        var upper = Instance.transform.Find("Body").Find("UpperBody");
var upper2 = Instance.transform.Find("Body").Find("MiddleBody");
var upper3 = Instance.transform.Find("Body").Find("LowerBody");
                        var head = Instance.transform.Find("Head");

head.gameObject.AddComponent<EMP2>();
upper.gameObject.AddComponent<EMP2>();
upper2.gameObject.AddComponent<EMP2>();
upper3.gameObject.AddComponent<EMP2>();

                        GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);

                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();

                        eyeSprite.sprite = ModAPI.LoadSprite("eye4.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(1f, 0f, 0f, 0.25f);
                        eyeSprite.sortingLayerName = "Top";

                        var eye = ModAPI.CreateLight(head, Color.red, 2.5f, 2.5f);
                        eye.transform.localPosition = new Vector3(0.04f, 0.1f, 0f);



GameObject ings = new GameObject();
                        ings.transform.parent = upper2;
                        ings.transform.localPosition = new Vector4(0f, 0f);
                        ings.transform.localScale = new Vector4(1f, 1f);

                        var ingsprite = ings.AddComponent<SpriteRenderer>();

                        ingsprite.sprite = ModAPI.LoadSprite("cape3.png");
                        ingsprite.material = ModAPI.FindMaterial("VeryBright");
                        ingsprite.color = new Color(1f, 0f, 0f, 1f);
                        ingsprite.sortingLayerName = "Top";

GameObject bings = new GameObject();
                        bings.transform.parent = upper3;
                        bings.transform.localPosition = new Vector4(0f, 0f);
                        bings.transform.localScale = new Vector4(1f, 1f);

                        var bingsprite = bings.AddComponent<SpriteRenderer>();

                        bingsprite.sprite = ModAPI.LoadSprite("cape3.png");
                        bingsprite.material = ModAPI.FindMaterial("VeryBright");
                        bingsprite.color = new Color(1f, 0f, 0f, 1f);
                        bingsprite.sortingLayerName = "Top";

                       GameObject wing = new GameObject();
                        wing.transform.parent = upper;
                        wing.transform.localPosition = new Vector4(0f, 0f);
                        wing.transform.localScale = new Vector4(1f, 1f);

                        var wingprite = wing.AddComponent<SpriteRenderer>();

                        wingprite.sprite = ModAPI.LoadSprite("cape3.png");
                        wingprite.material = ModAPI.FindMaterial("VeryBright");
                        wingprite.color = new Color(1f, 0f, 0f, 1f);
                        wingprite.sortingLayerName = "Top";

                        var skin = ModAPI.LoadTexture("super9.png");
                        var flesh = ModAPI.LoadTexture("hurt.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, null);
        person.SetBruiseColor(0, 1, 2);
        person.SetSecondBruiseColor(1, 5, 6);
        person.SetThirdBruiseColor(1, 1, 1);
        person.SetBloodColour(1, 5, 6);

                        foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 4f;
                            body.Health += 10000000000000f;
                            body.InitialHealth += 10000000000000f;
                            body.ShotDamageMultiplier *= 0f;
                            body.Vitality *= 4.5f;
                            body.ImpactPainMultiplier *= 0f;
                            body.Numbness *= 2f;
                            body.IsLethalToBreak = false;
                            body.BreakingThreshold += 55f;
                            body.RegenerationSpeed += 10000000000000f;
                            body.gameObject.AddComponent<Awake>();
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties.ShallowClone().Flammability = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().burnIntensity = 0f;
                            body.gameObject.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                            body.PhysicalBehaviour.ReflectsLasers = true;
                            body.CirculationBehaviour.BloodFlow *= 4f;
                       }
        } 
    }
);
       }
    }
}
