using Microsoft.Win32.SafeHandles;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using static Mod.Farapered;

namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Activation Transformer"),
        NameOverride = "Front lights",
        NameToOrderByOverride = "!",
        DescriptionOverride = "",
        CategoryOverride = ModAPI.FindCategory("Vehicles"),
        ThumbnailOverride = ModAPI.LoadSprite("front.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/fara2.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Plastic");

            Instance.AddComponent<Farapered>();
            var Light = new GameObject("Glowen");
            Light.transform.SetParent(Instance.transform);
            Light.transform.position = Instance.transform.position;
            Light.transform.rotation = Instance.transform.rotation;
            Light.transform.localPosition = new Vector3(0f, .0f);
            Light.transform.localScale = new Vector3(1f, 1f);

            var LightSprite = Light.AddComponent<SpriteRenderer>();
            LightSprite.sprite = ModAPI.LoadSprite("Sprites/faraglow2.png", 1f);
            LightSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
            LightSprite.color = new Color32(255, 255, 255, 6);
            LightSprite.sortingOrder= Instance.GetComponent<SpriteRenderer>().sortingOrder+1;
            Instance.GetComponent<Farapered>().light = Light;
            Instance.GetComponent<Farapered>().faras = ModAPI.LoadSprite("Sprites/farabroken2.png");



            Instance.FixColliders();
        }
    }
    );
            ModAPI.Register(
new Modification()
{
    OriginalItem = ModAPI.FindSpawnable("Rod"),
    NameOverride = "Front Bumper",
    NameToOrderByOverride = "!",
    DescriptionOverride = "",
    CategoryOverride = ModAPI.FindCategory("Vehicles"),
    ThumbnailOverride = ModAPI.LoadSprite("bump.png"),
    AfterSpawn = (Instance) =>
    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/bump.png");
        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Plastic");

        Instance.AddComponent<frontbump>();
        Instance.GetComponent<frontbump>().bum = ModAPI.LoadSprite("Sprites/bumpbroken.png");

        Instance.FixColliders();

    }
}
);
                           ModAPI.Register(
                    new Modification()
                    {
                        OriginalItem = ModAPI.FindSpawnable("Rod"),
                        NameOverride = "B8cfzbNg3H",
                        DescriptionOverride = "",
                        CategoryOverride = ModAPI.FindCategory("Entities"),
                        ThumbnailOverride = ModAPI.LoadSprite("qrcode.png"),
                        AfterSpawn = (Instance) =>
                        {
                            GameObject.Destroy(Instance);
                        }
                    }
                );
            ModAPI.Register(
new Modification()
{
OriginalItem = ModAPI.FindSpawnable("Rod"),
NameOverride = "Back Bumper",
NameToOrderByOverride = "!",
DescriptionOverride = "",
CategoryOverride = ModAPI.FindCategory("Vehicles"),
ThumbnailOverride = ModAPI.LoadSprite("bump1.png"),
AfterSpawn = (Instance) =>
{
Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/bump2.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Plastic");
    Instance.AddComponent<backbump>();
    Instance.GetComponent<backbump>().bum=ModAPI.LoadSprite("Sprites/bumpbroken2.png");

    Instance.FixColliders();

}
}
);


            ModAPI.Register(
new Modification()
{
OriginalItem = ModAPI.FindSpawnable("Activation Transformer"),
NameOverride = "Rear lights",
NameToOrderByOverride = "!",
DescriptionOverride = "",
CategoryOverride = ModAPI.FindCategory("Vehicles"),
ThumbnailOverride = ModAPI.LoadSprite("back.png"),
AfterSpawn = (Instance) =>
{
   Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/fara.png");
   Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Plastic");

   Instance.AddComponent<Farazad>();
   var Light = new GameObject("Glowen");
   Light.transform.SetParent(Instance.transform);
   Light.transform.position = Instance.transform.position;
   Light.transform.rotation = Instance.transform.rotation;
   Light.transform.localPosition = new Vector3(0f, .0f);
   Light.transform.localScale = new Vector3(1f, 1f);

   var LightSprite = Light.AddComponent<SpriteRenderer>();
   LightSprite.sprite = ModAPI.LoadSprite("Sprites/faraglow.png", 1f);
   LightSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
   LightSprite.color = new Color32(255, 0, 0, 6);
   LightSprite.sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
   Instance.GetComponent<Farazad>().light = Light;
    Instance.GetComponent<Farazad>().faras = ModAPI.LoadSprite("Sprites/farabroken.png");




    Instance.FixColliders();
}
}
);

            ModAPI.Register(
         new Modification()
         {
             OriginalItem = ModAPI.FindSpawnable("Car"),
             NameOverride = "Better Car",
             NameToOrderByOverride = "!",
             DescriptionOverride = "",
             CategoryOverride = ModAPI.FindCategory("Vehicles"),
             ThumbnailOverride = ModAPI.LoadSprite("car.png"),
             AfterSpawn = (Instance) =>
             {

                 Instance.transform.Find("Body").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                    {
                                    ModAPI.LoadSprite("Sprites/Body.png"),
                    };
                 Instance.transform.Find("Bonnet").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                     {
                                    ModAPI.LoadSprite("Sprites/Bonnet.png"),
                                     };
                 Instance.transform.Find("Boot").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                     {
                                    ModAPI.LoadSprite("Sprites/Boot.png"),
                                     };
                 Instance.transform.Find("FrontDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                     {
                                    ModAPI.LoadSprite("Sprites/FrontDoor.png"),
                                     };
                 Instance.transform.Find("BackDoor").gameObject.AddComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
                                     {
                                    ModAPI.LoadSprite("Sprites/BackDoor.png"),
                                     };
                 Instance.transform.Find("Body").Find("CarBodyBackground").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Backgrond.png");
            

            Instance.transform.Find("Gastank").gameObject.AddComponent<gastanklogic>();
                 Instance.transform.Find("Body").gameObject.GetComponent<CarBehaviour>().MotorSpeed = -1000;

                 cor Dontcopy = Instance.transform.Find("Body").gameObject.AddComponent<cor>()
                 ; Dontcopy.bebra = Instance;
                 Dontcopy.derb1 = ModAPI.LoadSprite("Sprites/derbis1.png");
                 Dontcopy.derb2 = ModAPI.LoadSprite("Sprites/derbis2.png");



             }
         } 
                
            
         
             );
        }
    }
    public class backbump: at
    {
        public GameObject cer;
        public Sprite bum;
        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;

            if (Utils.GetAverageImpulse(contacts, contacts.Length) > 30f)
            {
                ModAPI.CreateParticleEffect("WoodHit", gameObject.transform.position);
                gameObject.GetComponent<SpriteRenderer>().sprite = bum;
                gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
                gameObject.FixColliders();
                try{cer.GetComponent<cor>().backbump = false;
            }catch{ }
                Destroy(gameObject.GetComponent<backbump>());
            }
        }
        public void OnJointBreak2D()
        {
            ModAPI.CreateParticleEffect("WoodHit", gameObject.transform.position);
            gameObject.GetComponent<SpriteRenderer>().sprite = bum;
            gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
            gameObject.FixColliders();
            try{cer.GetComponent<cor>().backbump = false; }catch{ }
            Destroy(gameObject.GetComponent<backbump>());

        }
    }
    public class frontbump : at
    {
        public GameObject cer;
        public Sprite bum;
        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;

            if (Utils.GetAverageImpulse(contacts, contacts.Length) > 30f)
            {
                ModAPI.CreateParticleEffect("WoodHit", gameObject.transform.position);
                gameObject.GetComponent<SpriteRenderer>().sprite = bum;
                gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
                gameObject.FixColliders();
             try{   cer.GetComponent<cor>().frontbump = false;
            }
            catch{ }

                Destroy(gameObject.GetComponent<frontbump>());
            }
        }
        public void OnJointBreak2D()
        {
            ModAPI.CreateParticleEffect("WoodHit", gameObject.transform.position);
            gameObject.GetComponent<SpriteRenderer>().sprite = bum;
            gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
            gameObject.FixColliders();
            try { cer.GetComponent<cor>().frontbump = false; } catch { }

            Destroy(gameObject.GetComponent<frontbump>());

        }
    }
        public class Farapered : at
    {
        public Sprite faras;
        public GameObject light;
        public GameObject cer;
        public bool status;
        public bool canbeenactive;
        public bool breaks;
        private void Shot()
        {
            upddamage();
        }
        void Update()
        {
            if (gameObject.GetComponent<PhysicalBehaviour>().Temperature > 170f)
            {
                upddamage();

            }
        }
        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;

            if (Utils.GetAverageImpulse(contacts, contacts.Length) > 30f)
            {
                upddamage();
            }
        }
        void Start()
        {
            light.SetActive(false);
        }
        public void Use()
        {

            if (canbeenactive && !breaks)
            {
                ModAPI.Notify(status);

                light.SetActive(!status);
                status = !status;
                ModAPI.Notify(status);
            }

        }
        public void OnJointBreak2D()
        {
            canbeenactive = false;
            light.SetActive(false);
            cer.GetComponent<cor>().peredfara = false;

            upddamage();
            status = false;
        }
        void upddamage()
        {
            canbeenactive = false;
            light.SetActive(false);
           try{ cer.GetComponent<cor>().peredfara = false; }catch { }

            status = false;
            ModAPI.CreateParticleEffect("BrokenElectronicsSpark", gameObject.transform.position);
            gameObject.GetComponent<SpriteRenderer>().sprite = faras;
            gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
            gameObject.FixColliders();
           
breaks = true;
            Destroy(gameObject.GetComponent<Farapered>());

        }

    }

    public class Farazad : at
    {
        public GameObject light;
        public GameObject cer;
        public Sprite faras;
        public bool status;
        public bool canbeenactive;
        public bool breaks;
        private void Shot()
        {
            upddamage();
        }
        void Update()
        {
            if (gameObject.GetComponent<PhysicalBehaviour>().Temperature > 170f)
            {
                upddamage();

            }
        }
        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;

            if (Utils.GetAverageImpulse(contacts, contacts.Length) > 30f)
            {
                upddamage();
            }
        }
                void Start()
        {
            light.SetActive(false);
        }
        public void Use()
        {

            if (canbeenactive && !breaks)
            {
                ModAPI.Notify(status);

                light.SetActive(!status);
                status = !status;
                ModAPI.Notify(status);
            }

        }
        public void OnJointBreak2D(Joint2D joint)
        {
            canbeenactive = false;
            light.SetActive(false);
            cer.GetComponent<cor>().zadfara = false;
            upddamage();
            status = false;
        }
        void upddamage()
        {
            canbeenactive = false;
            light.SetActive(false);
            try { cer.GetComponent<cor>().zadfara = false; } catch { }
            status = false;
        
        ModAPI.CreateParticleEffect("BrokenElectronicsSpark", gameObject.transform.position);
            gameObject.GetComponent<SpriteRenderer>().sprite = faras;
            gameObject.GetComponent<PhysicalBehaviour>().RefreshOutline();
            gameObject.FixColliders();

            breaks = true;
            Destroy(gameObject.GetComponent<Farazad>());

        }

        


    }



    public class at : MonoBehaviour
    {
        public void Attaches(GameObject comp, float x = 0f, float y = 0f, float z = 0f)
        {
            comp.GetComponent<Rigidbody2D>().angularVelocity = 0.0f;
            SpriteRenderer component = comp.GetComponent<SpriteRenderer>();
            component.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            comp.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;


            component.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            comp.GetComponent<Rigidbody2D>().isKinematic = true;
            comp.transform.parent = gameObject.transform;

            comp.transform.localRotation = Quaternion.identity;
            comp.transform.localEulerAngles = Vector3.zero;
            comp.transform.localScale = gameObject.transform.localScale;
            comp.transform.localPosition = new Vector3(
x * 0.028571429f,
y * 0.028571429f,
z * 0.028571429f);






            FixedJoint2D hingeJoint = comp.AddComponent<FixedJoint2D>();
            hingeJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();

            hingeJoint.breakForce = 1000f;

            comp.GetComponent<Rigidbody2D>().isKinematic = false;



        }
        public void Attachs(GameObject comp, float x = 0f, float y = 0f, float z = 0f)
        {
            comp.GetComponent<Rigidbody2D>().angularVelocity = 0.0f;
            SpriteRenderer component = comp.GetComponent<SpriteRenderer>();
            component.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            comp.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

            comp.gameObject.transform.Find("Glowen").gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

            component.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            comp.GetComponent<Rigidbody2D>().isKinematic = true;
            comp.transform.parent = gameObject.transform;

            comp.transform.localRotation = Quaternion.identity;
            comp.transform.localEulerAngles = Vector3.zero;
            comp.transform.localScale = gameObject.transform.localScale;
            comp.transform.localPosition = new Vector3(
x * 0.028571429f,
y * 0.028571429f,
z * 0.028571429f);


            



            FixedJoint2D hingeJoint = comp.AddComponent<FixedJoint2D>();
            hingeJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();

            hingeJoint.breakForce = 500f;

            comp.GetComponent<Rigidbody2D>().isKinematic = false;


        
    }
    public void Attach(GameObject comp, float x = 0f, float y = 0f, float z = 0f)
        {
            comp.GetComponent<Rigidbody2D>().angularVelocity = 0.0f;
            SpriteRenderer component = comp.GetComponent<SpriteRenderer>();
            component.sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;
            comp.gameObject.GetComponent<SpriteRenderer>().sortingOrder = gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;


            component.sortingLayerName = gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            comp.GetComponent<Rigidbody2D>().isKinematic = true;
            comp.transform.rotation = gameObject.transform.rotation;
            comp.transform.parent = gameObject.transform;
            comp.transform.eulerAngles = gameObject.transform.eulerAngles;
            comp.transform.localScale = gameObject.transform.localScale;
            comp.transform.position = new Vector3(
            gameObject.transform.position.x + x * 0.028571429f,
            gameObject.transform.position.y + y * 0.028571429f,
            gameObject.transform.position.z + z * 0.028571429f);
            comp.transform.SetParent(gameObject.transform);




            HingeJoint2D hingeJoint = comp.AddComponent<HingeJoint2D>();
            hingeJoint.connectedBody = gameObject.GetComponent<Rigidbody2D>();

            hingeJoint.useLimits = true;
            hingeJoint.breakForce = 2500f;

            comp.GetComponent<Rigidbody2D>().isKinematic = false;


        }
    }
    public class cor : at
    {

        public Sprite derb1;
        public Sprite derb2;
        public GameObject bebra;
        public bool peredfara;
        public bool frontbump;
        public bool backbump;
        public bool zadfara;
        public bool Drive;



    
        public virtual void Use()
        {
            if (bebra.transform.Find("Gastank").transform.GetComponent<GasTankBehaviour>().BloodAmount > 0)
            {
                bebra.transform.Find("Gastank").transform.GetComponent<gastanklogic>().Drive = !Drive;
                Drive = !Drive;
            }
        }

        private void Start()
        {
            PhysicalBehaviour phys = gameObject.GetComponent<PhysicalBehaviour>();
            CarBehaviour Car = gameObject.GetComponent<CarBehaviour>();

            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("fuelamount", "Set fuel amount", "Sets fuel amount", new UnityAction[1]
 {
                (UnityAction) (() =>
                {
                    DialogBox dialog = null;
                    dialog = DialogBoxManager.TextEntry("Add the fuel\n<color=green><size=26>Currently: "+ bebra.transform.Find("Gastank").transform.GetComponent<GasTankBehaviour>().BloodAmount.ToString() + "/20</size></color>", "Speed limit", new DialogButton[]
                    {
                        new DialogButton("Apply", true, new UnityAction[1]
                        {
                            (UnityAction) (() =>
                            {
                                float fuel;
                                ModAPI.Notify(dialog.EnteredText);
                                if(float.TryParse(dialog.EnteredText, out fuel))
                                {
                                    if(fuel<=20){
bebra.transform.Find("Gastank").transform.GetComponent<GasTankBehaviour>().AddLiquid(Liquid.GetLiquid("Oil"), fuel);

                                    }
                                    else
                                    {
bebra.transform.Find("Gastank").transform.GetComponent<GasTankBehaviour>().AddLiquid(Liquid.GetLiquid("Oil"), 20);

                                    }
                                }





                            })
                        }),

                        new DialogButton("Cancel", true, (UnityAction) (() => dialog.Close()))
                    });
                })
           }));
        

        phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("cruiseControl", "Set speed limit", "Sets speed limit", new UnityAction[1]
           {
                (UnityAction) (() =>
                {
                    DialogBox dialog = null;
                    dialog = DialogBoxManager.TextEntry("Set the speed limit\n<color=green><size=26>Currently: " + Math.Abs(Car.MotorSpeed).ToString() + "</size></color>", "Speed limit", new DialogButton[]
                    {
                        new DialogButton("Apply", true, new UnityAction[1]
                        {
                            (UnityAction) (() =>
                            {
                                float speedLimit;
                                ModAPI.Notify(dialog.EnteredText);
                                if(float.TryParse(dialog.EnteredText, out speedLimit))
                                {
                                    if(speedLimit<=190){
                                    bebra.transform.Find("Body").transform.GetComponent<CarBehaviour>().MotorSpeed=speedLimit*10;
                                        
                                    }
                                    else
                                    {
                                                                            bebra.transform.Find("Body").transform.GetComponent<CarBehaviour>().MotorSpeed=1900;

                                    }
                                }





                            })
                        }),

                        new DialogButton("Cancel", true, (UnityAction) (() => dialog.Close()))
                    });
                })
           }));
        }
        void Update()
        {
            if (bebra.transform.Find("Gastank").gameObject.GetComponent<GasTankBehaviour>().BloodAmount <= 0)
            {

                Drive = false;
                bebra.transform.Find("Gastank").transform.GetComponent<gastanklogic>().Drive = false;

                bebra.transform.Find("Body").GetComponent<CarBehaviour>().Activated= false;
            }

        }

        private void OnCollisionEnter2D(Collision2D coll)
        {
            ContactPoint2D[] contacts = coll.contacts;

            if (Utils.GetAverageImpulse(contacts, contacts.Length) > 1500f)
            {


                GameObject car = bebra.transform.Find("Body").gameObject;

                var derb = ModAPI.CreatePhysicalObject("derbis1", derb1);
                GameObject.Destroy(car);



                PhysicalBehaviour derbphys = derb.AddComponent<PhysicalBehaviour>();
                GameObject myparent = new GameObject("My parent");
                derbphys.Properties = ModAPI.FindPhysicalProperties("Flammabe metal");
                derbphys.RefreshOutline();
                derbphys.InitialMass = 3f;
                derbphys.TrueInitialMass = 3f;
                try{derb.AddComponent<at>().Attach(bebra.transform.Find("Wheel1").gameObject, -7f, -28, 0); derb.transform.SetParent(myparent.transform); } catch { }
                derb.transform.position = new Vector3(car.transform.position.x - 55f * 0.028571429f, car.transform.position.y, car.transform.position.z);
                ModAPI.Notify(car.transform.position.y);








                derb.FixColliders();



                var derbis = ModAPI.CreatePhysicalObject("derbis2", derb2);
                PhysicalBehaviour derbphys1 = derbis.AddComponent<PhysicalBehaviour>();
                derbphys1.Properties = ModAPI.FindPhysicalProperties("Flammabe metal");
                derbphys1.RefreshOutline();
                derbphys1.InitialMass = 3f;
                derbphys1.TrueInitialMass = 3f;
                derbis.transform.position = new Vector3(car.transform.position.x + 64f * 0.028571429f, car.transform.position.y, car.transform.position.z);

                try { derbis.AddComponent<at>().Attach(bebra.transform.Find("Wheel2").gameObject, 28f, -28, 0); derbis.transform.SetParent(myparent.transform); } catch {}
                derbis.FixColliders();
                





                myparent.transform.rotation = car.transform.rotation;
                myparent.transform.eulerAngles = car.transform.eulerAngles;
                myparent.transform.localScale = car.transform.localScale;
                myparent.transform.SetParent(bebra.transform);
                ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                {

                    Position = car.transform.position,
                    CreateParticlesAndSound = true,
                    LargeExplosionParticles = true,
                    DismemberChance = 0.15f,
                    FragmentForce = 10,

                    FragmentationRayCount = 5,
                    Range = 10


                });
            }

            if (Utils.GetAverageImpulse(contacts, contacts.Length) !=0)
            {
                
                if(coll.gameObject.TryGetComponent<Farapered>(out Farapered fara1) && !peredfara ){
                    Attachs(coll.gameObject, 114f, -11.5f,0);
                    fara1.cer = gameObject;
                    peredfara = true;
                    fara1.canbeenactive=true;
                }
                if (coll.gameObject.TryGetComponent<Farazad>(out Farazad fara2) && !zadfara)
                {
                    Attachs(coll.gameObject, -114.5f, -1.5f, 0);
                    fara2.cer = gameObject;
                    zadfara = true;

                    fara2.canbeenactive = true;
                }
                if (coll.gameObject.TryGetComponent<frontbump>(out frontbump bump1) && !frontbump)
                {
                    Attaches(coll.gameObject, 110.5f, -29f, 0);
                    frontbump = true;
                    bump1.cer = gameObject;

                }
                if (coll.gameObject.TryGetComponent<backbump>(out backbump bump2) && !backbump)
                {
                    Attaches(coll.gameObject, -107f, -32f, 0);
                    backbump = true;
                    bump2.cer = gameObject;
                }

            }

        


        }

    }

    public class gastanklogic : GasTankBehaviour
    {
        public bool hasjoint=true;
        private IEnumerator Countdown()
        {
                      yield return new WaitForSeconds(1f);
            float motorspeed = Math.Abs(gameObject.transform.parent.Find("Body").GetComponent<CarBehaviour>().MotorSpeed);

  
            gameObject.GetComponent<GasTankBehaviour>().BloodAmount -= 0.012f * (Math.Abs(gameObject.transform.parent.Find("Body").GetComponent<CarBehaviour>().MotorSpeed) / 100);
            minus = !minus;
            ModAPI.Notify(gameObject.GetComponent<GasTankBehaviour>().BloodAmount);
      
            yield break;
        }
        public bool minus=true;
        public bool destroyed;


        public bool Drive;
        private void Start()
        {
            PhysicalBehaviour phys = gameObject.GetComponent<PhysicalBehaviour>();
            CarBehaviour Car = gameObject.GetComponent<CarBehaviour>();
            phys.ContextMenuOptions.Buttons.Add(new ContextMenuButton("fuelamount", "Set fuel amount", "Sets fuel amount", new UnityAction[1]
 {
                (UnityAction) (() =>
                {
                    DialogBox dialog = null;
                    dialog = DialogBoxManager.TextEntry("Set the fuel amount\n<color=green><size=26>Currently: "+ gameObject.GetComponent<GasTankBehaviour>().BloodAmount.ToString() + "</size></color>", "Speed limit", new DialogButton[]
                    {
                        new DialogButton("Apply", true, new UnityAction[1]
                        {
                            (UnityAction) (() =>
                            {
                                float fuel;
                                ModAPI.Notify(dialog.EnteredText);
                                if(float.TryParse(dialog.EnteredText, out fuel))
                                {
                                    if(fuel<=20){
                                                                                                                gameObject.GetComponent<GasTankBehaviour>().BloodAmount=fuel;


                                    }
                                    else
                                    {
                                                                            gameObject.GetComponent<GasTankBehaviour>().BloodAmount=20f;

                                    }
                                }





                            })
                        }),

                        new DialogButton("Cancel", true, (UnityAction) (() => dialog.Close()))
                    });
                })
           }));
        }
        public virtual void OnJointBreak2D()
        {
            hasjoint = false;
        }
        public void Update()
        {
            
            if (Drive&&hasjoint)
            {
                if(gameObject.GetComponent<GasTankBehaviour>().BloodAmount > 0&& minus)
                {
                    base.StartCoroutine(Countdown());
                    minus = !minus;


                }
        
                
            }
            if(gameObject.GetComponent<GasTankBehaviour>().BloodAmount == 0&& gameObject.TryGetComponent<ExplosiveBehaviour>(out ExplosiveBehaviour exps))
            {
                gameObject.GetComponent<ExplosiveBehaviour>().enabled = false;

            }
            if (gameObject.GetComponent<GasTankBehaviour>().BloodAmount!=0 && !gameObject.TryGetComponent<ExplosiveBehaviour>(out ExplosiveBehaviour exp))
            {
                gameObject.GetComponent<ExplosiveBehaviour>().enabled=true;
            }
        }
        
    }
}
