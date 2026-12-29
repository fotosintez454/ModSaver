using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEngine.Events;
namespace Mod
{
    public class Mod
    {
        public static void Main()
        {
            Liquid.Register("synthblood", (Liquid)new synthblood());
            CategoryBuilder.Create("Blitz", "Punkerino",ModAPI.LoadSprite("t2.png"));

            	ModAPI.Register(
                	new Modification()
                	{
                    		OriginalItem = ModAPI.FindSpawnable("Car"),
                    		NameOverride = "Zarya Nova 30",
                    		NameToOrderByOverride = "A1",
                    		DescriptionOverride = "The Nova is a rugged, vehicle designed for war-torn roads of Eastern Europe. Born from the ashes of endless conflict and designed with only one purpose – to survive, no matter the odds. It’s the top choice of gang members, militia fighters, retired soldiers, and angry widows in their mid-thirties who’ve had just about enough of life. If you need a car that screams 'I’ve been through hell, and I’m still here', the Nova is your ride.",
                    		CategoryOverride = ModAPI.FindCategory("Blitz"),
                    		ThumbnailOverride = ModAPI.LoadSprite("Thumbs/VE2.png"), 
                    		AfterSpawn = (Instance) =>
                    		{
                        		var body = Instance.transform.GetChild(0);
                        		body.gameObject.GetComponent<CarBehaviour>().MotorSpeed = -1675f;

                        		bool firstSpawn = (body.localPosition == Vector3.zero); 

                        		Instance.transform.GetChild(6).gameObject.SetActive(false);
GameObject wheel1 = Instance.transform.Find("Wheel1").gameObject;
GameObject wheel2 = Instance.transform.Find("Wheel2").gameObject;

wheel1.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/VE2w.png", 1f);
wheel2.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/VE2w.png", 1f);

                        		WheelJoint2D[] wheels = body.gameObject.GetComponents<WheelJoint2D>();
                        		wheels[0].anchor = new Vector2(-1.78f, -0.97f);
                        		wheels[0].connectedBody.gameObject.GetComponent<CircleCollider2D>().radius = 0.42f;
                        		wheels[1].anchor = new Vector2(1.68f, -0.97f);
                        		wheels[1].connectedBody.gameObject.GetComponent<CircleCollider2D>().radius = 0.42f;

GameObject Light = new GameObject("Light");
Light.transform.parent = Instance.transform;
Light.transform.localRotation = body.localRotation;
Light.transform.localScale = Vector3.one;
Light.transform.localPosition = new Vector3(0f, 0f, 0f);  


SpriteRenderer LightRenderer = Light.AddComponent<SpriteRenderer>();
LightRenderer.sortingLayerName = "Default";  
LightRenderer.sortingOrder = 1; 
LightRenderer.sprite = ModAPI.LoadSprite("Sprites/VE2g.png");  


LightRenderer.sharedMaterial = ModAPI.FindMaterial("VeryBright");


Light.layer = LayerMask.NameToLayer("Objects");


Light.AddComponent<Rigidbody2D>().mass = 1f;
FixedJoint2D LightFixedJoint = Light.AddComponent<FixedJoint2D>();
LightFixedJoint.connectedBody = body.GetComponent<Rigidbody2D>();
LightFixedJoint.anchor = new Vector2(-0.1f, -0.05f);
LightFixedJoint.frequency = 25f;
LightFixedJoint.dampingRatio = 5f;
LightFixedJoint.breakForce = 5000f;


Light.AddComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");


Light.AddComponent<AudioSourceTimeScaleBehaviour>();


Light.AddComponent<Optout>();
Collider2D lightCollider = Light.GetComponent<Collider2D>();
if (lightCollider != null)
{
    lightCollider.enabled = false;
}

                        		var CarSprite = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite.Body = ModAPI.LoadSprite("Sprites/VE2.png");
                        		CarSprite.Background = ModAPI.LoadSprite("Sprites/VE2b.png");
                        		CarSprite.FrontDoor = ModAPI.LoadSprite("Sprites/VE2d.png");
                        		CarSprite.Bonnet = ModAPI.LoadSprite("Sprites/VE2a.png");
                        		CarSprite.Boot = ModAPI.LoadSprite("Sprites/VE2e.png");

                        		var CarSprite1 = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite1.Body = ModAPI.LoadSprite("Sprites/VE2f1.png");
                        		CarSprite1.Background = ModAPI.LoadSprite("Sprites/VE2b.png");
                        		CarSprite1.FrontDoor = ModAPI.LoadSprite("Sprites/VE2f2.png");
                        		CarSprite1.Bonnet = ModAPI.LoadSprite("Sprites/VE2a.png");
                        		CarSprite1.Boot = ModAPI.LoadSprite("Sprites/VE2e.png");

                        		var CarSprite2 = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite2.Body = ModAPI.LoadSprite("Sprites/VE2f3.png");
                        		CarSprite2.Background = ModAPI.LoadSprite("Sprites/VE2b.png");
                        		CarSprite2.FrontDoor = ModAPI.LoadSprite("Sprites/VE2f4.png");
                        		CarSprite2.Bonnet = ModAPI.LoadSprite("Sprites/VE2a.png");
                        		CarSprite2.Boot = ModAPI.LoadSprite("Sprites/VE2e.png");

                        		var CarSprite3 = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite3.Body = ModAPI.LoadSprite("Sprites/VE2f5.png");
                        		CarSprite3.Background = ModAPI.LoadSprite("Sprites/VE2b.png");
                        		CarSprite3.FrontDoor = ModAPI.LoadSprite("Sprites/VE2f6.png");
                        		CarSprite3.Bonnet = ModAPI.LoadSprite("Sprites/VE2a.png");
                        		CarSprite3.Boot = ModAPI.LoadSprite("Sprites/VE2e.png");

                        		body.gameObject.GetComponent<RandomCarTextureBehaviour>().Textures = new RandomCarTextureBehaviour.CarSprites[]
                        		{
                            			CarSprite,
                            			CarSprite1,
                        		        CarSprite2,
                        		        CarSprite3
                        		};

                        		var engine = Instance.transform.GetChild(7);
                                        engine.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/VE2s.png", 1f);
					if(firstSpawn)
					{
                            			engine.localPosition = new Vector2(1.83f, -0.04f);
					}
                        		var gastank = Instance.transform.GetChild(8);
					if(firstSpawn)
					{
                            			gastank.localPosition = new Vector2(-1.18f, 0.31f);
					}

                        		GameObject part2 = new GameObject("Chair");
                        		part2.transform.parent = body;
                        		part2.transform.localScale = Vector3.one;
                        		part2.transform.localPosition = new Vector3(0.05f, 0.01f);
                        		SpriteRenderer part2Renderer = part2.AddComponent<SpriteRenderer>();
                        		part2Renderer.sprite = ModAPI.LoadSprite("Sprites/VE2c.png");
                        		part2Renderer.sortingLayerName = "Foreground";
                        		part2.layer = LayerMask.NameToLayer("Objects");
                        		part2.AddComponent<Rigidbody2D>().mass = 0.5f;
                        		FixedJoint2D fixedJoint = part2.AddComponent<FixedJoint2D>();
                        		fixedJoint.connectedBody = body.gameObject.GetComponent<Rigidbody2D>();
                        		fixedJoint.breakForce = 875f;
                        		part2.AddComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Soft");
                        		part2.AddComponent<AudioSourceTimeScaleBehaviour>();
                            		var boxColl1 = part2.AddComponent<BoxCollider2D>();
					boxColl1.offset = new Vector2(-0.279263079f,0.00575792789f);
					boxColl1.size = new Vector2(0.19362998f,1.35521626f);
                            		var boxColl2 = part2.AddComponent<BoxCollider2D>();
					boxColl2.offset = new Vector2(0.0918133259f,-0.533767998f);
					boxColl2.size = new Vector2(0.578393221f,0.273626357f);

                        		var frontdoor = Instance.transform.GetChild(5);
					if(firstSpawn)
					{
						frontdoor.localPosition = new Vector2(0.36f, -0.04f);
					}
					frontdoor.gameObject.GetComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
					{
new Vector2(-0.76f, 0.81f),
new Vector2(-0.75f, -0.73f),
new Vector2(-0.66f, -0.81f),
new Vector2(0.72f, -0.81f),
new Vector2(0.78f, -0.70f),
new Vector2(0.78f, 0.10f),
new Vector2(0.67f, 0.28f),
new Vector2(0.15f, 0.81f)
					});

                        		var boot = Instance.transform.GetChild(4);
					if(firstSpawn)
					{
                                           boot.localPosition = new Vector2(-2.06f, 0.14f);
					}
                        		boot.gameObject.GetComponent<HingeJoint2D>().anchor = new Vector2(0.35112375f,0.697646141f);
					boot.gameObject.GetComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
					{
						new Vector2(0.0609658509f,0.416549206f),
						new Vector2(-0.0727346018f,0.205844373f),
						new Vector2(-0.308288932f,-0.208288833f),
						new Vector2(-0.312120557f,-0.704221129f),
						new Vector2(-0.257056057f,-0.662879348f),
						new Vector2(-0.255988121f,-0.217872545f),
						new Vector2(0.0711839199f,0.333926022f),
						new Vector2(0.367559075f,0.700244427f),
						new Vector2(0.317477107f,0.699759007f)
					});

                        		var bonnet = Instance.transform.GetChild(3);
					if(firstSpawn)
					{
                                               bonnet.localPosition = new Vector2(2.04f, 0.011f);
					}
					bonnet.gameObject.GetComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
					{
						new Vector2(-0.54923439f,0.195091248f),
						new Vector2(-0.837002754f,0.200699717f),
						new Vector2(-0.832484722f,0.143965393f),
						new Vector2(-0.536877394f,0.136177555f),
						new Vector2(0.107784033f,0.0754636824f),
						new Vector2(0.395412385f,0.00987207144f),
						new Vector2(0.827321053f,-0.198279381f),
						new Vector2(0.800697327f,-0.116814613f),
						new Vector2(0.256177545f,0.113566585f)
					});
                        		body.GetComponent<PolygonCollider2D>().pathCount = 1;
                        		body.gameObject.GetComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
					{
new Vector2(2.82703924f, -0.757646978f),
new Vector2(2.82093549f, -0.611665964f),
new Vector2(2.57927179f, -0.614469111f),
new Vector2(2.57292747f, -0.166046709f),
new Vector2(1.24782145f, -0.163634166f),
new Vector2(1.11315644f, -0.00333271176f),
new Vector2(1.11564291f, 0.161395505f),
new Vector2(1.04767513f, 0.16786167f),
new Vector2(0.389282882f, 0.845816374f),
new Vector2(0.222353414f, 0.897035122f),
new Vector2(0.269451082f, 0.789245248f),
new Vector2(0.810172617f, 0.233856201f),
new Vector2(0.886044145f, 0.0898309052f),
new Vector2(0.660168707f, 0.227934375f),
new Vector2(0.354629785f, 0.279628396f),
new Vector2(0.335819513f, 0.141592219f),
new Vector2(0.245648742f, 0.127083465f),
new Vector2(0.197553739f, 0.152003288f),
new Vector2(0.247170508f, 0.361015171f),
new Vector2(1.27217972f, -0.893644035f),
new Vector2(2.41831279f, -0.865194678f),
new Vector2(2.74715137f, -0.828469217f),
new Vector2(2.82703924f, -0.757646978f),
new Vector2(2.82093549f, -0.611665964f),
new Vector2(2.57927179f, -0.614469111f),
new Vector2(2.57292747f, -0.166046709f),
new Vector2(1.24782145f, -0.163634166f),
new Vector2(1.11315644f, -0.00333271176f),
new Vector2(1.11564291f, 0.161395505f),
new Vector2(1.04767513f, 0.16786167f),
new Vector2(0.389282882f, 0.845816374f),
new Vector2(0.222353414f, 0.897035122f),
new Vector2(-1.8661375f, 0.899358869f),
new Vector2(-1.95419145f, 0.849883974f),
new Vector2(-2.03214145f, 0.768152893f),
new Vector2(-1.84665692f, 0.792912662f),
new Vector2(0.269451082f, 0.789245248f),



					});
        }
    }
);
            	ModAPI.Register(
                	new Modification()
                	{
                    		OriginalItem = ModAPI.FindSpawnable("Car"),
                    		NameOverride = "Hayabusa Kage Fury ZX-1",
                    		NameToOrderByOverride = "A1",
                    		DescriptionOverride = "Once the pride of Asia’s deadliest riders, it has now found its place in Eastern Europe’s underworld, where its presence strikes fear into those who cross its path. With a growl that echoes in the silence of the night, the Kage Fury is more than just a motorcycle — it is a weapon of speed and destruction.",
                    		CategoryOverride = ModAPI.FindCategory("Blitz"),
                    		ThumbnailOverride = ModAPI.LoadSprite("Thumbs/VE1.png"), 
                    		AfterSpawn = (Instance) =>
                    		{
                        		var body = Instance.transform.GetChild(0);
                        		body.gameObject.GetComponent<CarBehaviour>().MotorSpeed = -1625f;


                        		bool firstSpawn = (body.localPosition == Vector3.zero); 

                        		Instance.transform.GetChild(6).gameObject.SetActive(false);
                        		Instance.transform.GetChild(5).gameObject.SetActive(false);
                        		Instance.transform.GetChild(4).gameObject.SetActive(false);
                        		Instance.transform.GetChild(3).gameObject.SetActive(false);

					Instance.transform.Find("Wheel1").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/VE1w.png", 1f);
            				Instance.transform.Find("Wheel2").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/VE1w.png", 1f);                  

                        		WheelJoint2D[] wheels = body.gameObject.GetComponents<WheelJoint2D>();
                        		wheels[0].anchor = new Vector2(-0.88f, -0.518999994f);
                        		wheels[0].connectedBody.gameObject.GetComponent<CircleCollider2D>().radius = 0.41f;
                        		wheels[1].anchor = new Vector2(0.941999972f,-0.518999994f);
                        		wheels[1].connectedBody.gameObject.GetComponent<CircleCollider2D>().radius = 0.41f;

                        		var CarSprite = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite.Body = ModAPI.LoadSprite("Sprites/VE1a.png");

                        		var CarSprite1 = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite1.Body = ModAPI.LoadSprite("Sprites/VE1a1.png");

                        		var CarSprite2 = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite2.Body = ModAPI.LoadSprite("Sprites/VE1a2.png");

                        		var CarSprite3 = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite3.Body = ModAPI.LoadSprite("Sprites/VE1a3.png");

                        		var CarSprite4 = new RandomCarTextureBehaviour.CarSprites();
                        		CarSprite4.Body = ModAPI.LoadSprite("Sprites/VE1a4.png");

                        		body.gameObject.GetComponent<RandomCarTextureBehaviour>().Textures = new RandomCarTextureBehaviour.CarSprites[]
                        		{
                            			CarSprite
						,CarSprite1
						,CarSprite2
						,CarSprite3
						,CarSprite4
                        		};

GameObject Light = new GameObject("Light");
Light.transform.parent = Instance.transform;
Light.transform.localRotation = body.localRotation;
Light.transform.localScale = Vector3.one;
Light.transform.localPosition = new Vector3(0f, 0f, 0f);  


SpriteRenderer LightRenderer = Light.AddComponent<SpriteRenderer>();
LightRenderer.sortingLayerName = "Default";  
LightRenderer.sortingOrder = 1; 
LightRenderer.sprite = ModAPI.LoadSprite("Sprites/VE1g.png");  


LightRenderer.sharedMaterial = ModAPI.FindMaterial("VeryBright");


Light.layer = LayerMask.NameToLayer("Objects");


Light.AddComponent<Rigidbody2D>().mass = 1f;
FixedJoint2D LightFixedJoint = Light.AddComponent<FixedJoint2D>();
LightFixedJoint.connectedBody = body.GetComponent<Rigidbody2D>();
LightFixedJoint.anchor = new Vector2(-0.1f, -0.05f);
LightFixedJoint.frequency = 25f;
LightFixedJoint.dampingRatio = 5f;
LightFixedJoint.breakForce = 5000f;


Light.AddComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");


Light.AddComponent<AudioSourceTimeScaleBehaviour>();


Light.AddComponent<Optout>();
Collider2D lightCollider = Light.GetComponent<Collider2D>();
if (lightCollider != null)
{
    lightCollider.enabled = false;
}
                        		var engine = Instance.transform.GetChild(7);
					engine.GetComponent<BoxCollider2D>().offset = new Vector2(-0.00535523891f,-0.114245057f);
					engine.GetComponent<BoxCollider2D>().size = new Vector2(0.438472331f,0.35280633f);
					engine.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/VE1e.png");
					if(firstSpawn)
					{
                            			engine.localPosition = new Vector3(0.0270000007f,-0.197999999f);
					}
                        		var gastank = Instance.transform.GetChild(8);
					gastank.GetComponent<BoxCollider2D>().offset = new Vector2(-0.00384683907f,-0.00307747722f);
					gastank.GetComponent<BoxCollider2D>().size = new Vector2(0.32465151f,0.176169038f);
					gastank.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/VE1t.png");
					if(firstSpawn)
					{
                            			gastank.localPosition = new Vector3(0.316000015f,0.243000001f);
					}

                        		GameObject part2 = new GameObject("Pipe");
                        		part2.transform.parent = body;
                        		part2.transform.localScale = Vector3.one;
                        		part2.transform.localPosition = new Vector3(-0.287f,-0.0590000004f);
                        		SpriteRenderer part2Renderer = part2.AddComponent<SpriteRenderer>();
                        		part2Renderer.sprite = ModAPI.LoadSprite("Sprites/VE1c.png");
                        		part2Renderer.sortingLayerName = "Background";
                        		part2.layer = LayerMask.NameToLayer("Objects");
                        		part2.AddComponent<Rigidbody2D>().mass = 0.5f;
                        		FixedJoint2D fixedJoint = part2.AddComponent<FixedJoint2D>();
                        		fixedJoint.connectedBody = body.gameObject.GetComponent<Rigidbody2D>();
                        		fixedJoint.breakForce = 575f;
                        		part2.AddComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Soft");
                        		part2.AddComponent<AudioSourceTimeScaleBehaviour>();
					part2.AddComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
					{
						new Vector2(0.00448617339f,-0.164625123f),
						new Vector2(0.052603215f,-0.121538982f),
						new Vector2(0.0623166561f,-0.0795832872f),
						new Vector2(-0.164293438f,0.0176548138f),
						new Vector2(-0.511734784f,0.225336626f),
						new Vector2(-0.656350851f,0.227924064f),
						new Vector2(-0.625585079f,0.116430372f),
						new Vector2(-0.0831550658f,-0.16930595f)
					});
                            		HingeJoint2D hingeJoint = part2.AddComponent<HingeJoint2D>();
                            		hingeJoint.connectedBody = body.gameObject.GetComponent<Rigidbody2D>();
                            		hingeJoint.anchor = new Vector2(0.606016994f,-0.180386335f);
                            		hingeJoint.breakForce = 1200f;
                            		hingeJoint.breakTorque = 1100f;
                            		hingeJoint.limits = new JointAngleLimits2D()
                            		{
                               			 min = -273.587f,
						 max = 3.027367f
					};
                            		hingeJoint.useLimits = true;

                        		foreach(BoxCollider2D boxCollider in Instance.transform.GetChild(0).gameObject.GetComponents<BoxCollider2D>())
                            		{
                                		GameObject.Destroy(boxCollider);
                            		}	
                        		body.GetComponent<PolygonCollider2D>().pathCount = 2;
                        		body.gameObject.GetComponent<PolygonCollider2D>().SetPath(0, new Vector2[]
					{
new Vector2(0.700f, 0.200f),
new Vector2(0.820f, 0.210f),
new Vector2(1.000f, 0.230f),
new Vector2(1.250f, 0.150f),
new Vector2(1.100f, 0.260f),
new Vector2(0.650f, 0.300f),
new Vector2(0.500f, 0.500f),
new Vector2(0.250f, 0.600f),
new Vector2(0.180f, 0.570f),
new Vector2(0.200f, 0.500f),
new Vector2(0.350f, 0.480f),
new Vector2(0.400f, 0.420f),
new Vector2(0.350f, 0.360f),
new Vector2(0.240f, 0.350f),
new Vector2(0.140f, 0.370f),
new Vector2(0.050f, 0.330f),
new Vector2(-0.450f, 0.290f),
new Vector2(-0.600f, 0.290f),
new Vector2(-1.150f, 0.320f),
new Vector2(-1.140f, 0.290f),
new Vector2(-0.750f, 0.230f),
new Vector2(-0.620f, 0.120f),
new Vector2(-0.550f, 0.010f),
new Vector2(-0.300f, -0.120f),
new Vector2(-0.270f, -0.290f),
new Vector2(-0.850f, -0.450f),
new Vector2(-0.900f, -0.500f),
new Vector2(-0.850f, -0.590f),
new Vector2(-0.250f, -0.450f),
new Vector2(-0.220f, -0.350f),
new Vector2(-0.100f, -0.500f),
new Vector2(0.100f, -0.500f),
new Vector2(0.270f, -0.360f),
new Vector2(0.280f, -0.220f),
new Vector2(0.430f, -0.090f),
new Vector2(0.580f, 0.120f),
new Vector2(0.930f, -0.570f),
new Vector2(1.020f, -0.530f)
					});
                        		body.gameObject.GetComponent<PolygonCollider2D>().SetPath(1, new Vector2[]
					{
						new Vector2(0.205567852f,-0.364533335f),
						new Vector2(0.0880911723f,-0.450017333f),
						new Vector2(-0.0789167881f,-0.44150123f),
						new Vector2(-0.149209931f,-0.361814469f),
						new Vector2(-0.166493282f,-0.211278901f),
						new Vector2(-0.0385366827f,-0.0715290383f),
						new Vector2(0.0938998759f,0.0577517301f),
						new Vector2(0.255062521f,0.0454215109f),
						new Vector2(0.315095067f,-0.0168557614f)
					});
                        		foreach (Collider2D collider in Instance.transform.GetChild(0).gameObject.GetComponentsInChildren<Collider2D>())
                                	{   
                                    		NoCollideWithBodyPart noCollide = Instance.transform.GetChild(0).gameObject.AddComponent<NoCollideWithBodyPart>();
                                    		noCollide.BodyPart = LimbBehaviour.BodyPart.Legs;
                                    		noCollide.Collider = collider;
                                	}
                        		foreach (Collider2D collider in Instance.transform.GetChild(7).gameObject.GetComponentsInChildren<Collider2D>())
                                	{   
                                    		NoCollideWithBodyPart noCollide = Instance.transform.GetChild(7).gameObject.AddComponent<NoCollideWithBodyPart>();
                                    		noCollide.BodyPart = LimbBehaviour.BodyPart.Legs;
                                    		noCollide.Collider = collider;
                                	}
                        		foreach (Collider2D collider in Instance.transform.GetChild(8).gameObject.GetComponentsInChildren<Collider2D>())
                                	{   
                                    		NoCollideWithBodyPart noCollide = Instance.transform.GetChild(8).gameObject.AddComponent<NoCollideWithBodyPart>();
                                    		noCollide.BodyPart = LimbBehaviour.BodyPart.Legs;
                                    		noCollide.Collider = collider;
                                	}

                        	}
			}
		);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Krautec Klingen",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Good old switchblade. To solve or start problems.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K1.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K1a.png");
                       Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K1o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K1.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                           Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K1a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K1b.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Krautec Messer KN-01",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Just a sharp blade that does exactly what you expect.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K2.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K2.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K2.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Milena Kitchen Knife",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "'Psycho Maid? Oh, darling, I'm just cleaning up the trash.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K22.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K22.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K22.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Krautec Zerschneider-07",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "To make the cuts even deeper.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K3.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K3.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K3.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K3g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Kalatek NR-28",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A russian traditional knife.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K7.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K7.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K7.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "Tramontina Peixeira 2055",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A machete made in Brazil by Tramontina. Cut just like knife in synthetic butter.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K4.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K4.png");
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
                        Instance.FixColliders();
        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.5f;
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, -0.1f, 0.1f, true, false),
                            new SharpAxis(Vector2.up, -0.1f, 0.1f, true, false),
                        };

                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new[]
{
                            new Vector3(0.0f, -0.5f)
                        };

                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Akasaru Tanto",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A blade for the swift and precise. Slit throats, pierce hearts, and leave no trace.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K12.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K12.png");
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.85f;

                        Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K12g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.5f;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "Tramontina Facão Matão",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A Brazilian classic. From chopping chickens to cyborgs. No job too small, no neck too tough.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K10.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K10.png");
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.5f;
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, -0.1f, 0.1f, true, false),
                            new SharpAxis(Vector2.up, -0.1f, 0.1f, true, false),
                        };

                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new[]
{
                            new Vector3(0.0f, -0.5f)
                        };

                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "Biker Cleaver",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A brutal, no-frills cleaver with a history of carving through more than just meat.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K20.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K20.png");
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.5f;
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, -0.1f, 0.1f, true, false),
                        };

                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new[]
{
                            new Vector3(0.0f, -0.3f)
                        };
        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Biker Throwing Knife",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Make every throw count, because second chances are for cowards.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K21.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.10f;
 
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K21.png");
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "BNM 'Highvolt' Shock Baton",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A favorite for crowd control and interrogation. It haves a sharp point too. And the voltage is very high.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K23.png"),
                    AfterSpawn = (Instance) =>
                    {

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K23.png");
                           Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.3f;
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.up, 0.0f, 0.1f, true, false),
                        };
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gtSprite = gObject.AddComponent<SpriteRenderer>();
                        gtSprite.sprite = ModAPI.LoadSprite("Sprites/K23g.png");
                        gtSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gtSprite.sortingLayerName = "Background";
                        gtSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K23o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
Instance.AddComponent<UseEventTrigger>().Action = () =>
{
    var chargeKeeper = Instance.GetComponent<ChargeKeeper>();

    if (chargeKeeper == null)
    {
        chargeKeeper = Instance.AddComponent<ChargeKeeper>();
        chargeKeeper.SetTarget(Instance.GetComponent<PhysicalBehaviour>(), 25f);
    }

    if (chargeKeeper.IsActive)
    {
        chargeKeeper.Deactivate();
    }
    else
    {
        chargeKeeper.Activate();
    }
};

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K23.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K23a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K23b.png");

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "BNM Elektro-Stit Nerede",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "This isn’t your average piece of metal to hide behind. The Oklopni Blitz Shield comes equipped with a high-voltage shock grid across its surface, designed to turn melee attackers into twitching heaps of regret.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K27.png"),
                    AfterSpawn = (Instance) =>
                    {

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K27.png");
                           Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.3f;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gtSprite = gObject.AddComponent<SpriteRenderer>();
                        gtSprite.sprite = ModAPI.LoadSprite("Sprites/K27g.png");
                        gtSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gtSprite.sortingLayerName = "Background";
                        gtSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K27o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
Instance.AddComponent<UseEventTrigger>().Action = () =>
{
    var chargeKeeper = Instance.GetComponent<ChargeKeeper>();

    if (chargeKeeper == null)
    {
        chargeKeeper = Instance.AddComponent<ChargeKeeper>();
        chargeKeeper.SetTarget(Instance.GetComponent<PhysicalBehaviour>(), 99f);
    }

    if (chargeKeeper.IsActive)
    {
        chargeKeeper.Deactivate();
    }
    else
    {
        chargeKeeper.Activate();
    }
};

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K23.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K27a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K27b.png");

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "BNM Sklopivi Stit",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Designed for maximum portability, this shield folds into a discreet, lightweight pack but expands into a formidable barrier with a single motion.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K28.png"),
                    AfterSpawn = (Instance) =>
                    {

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K28.png");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.4f;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K28o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
Instance.AddComponent<UseEventTrigger>().Action = () =>
{
    ModAPI.CreateParticleEffect("MetalHit", Instance.transform.position);
};

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K28.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                           Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K28a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K28b.png");

                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "BNM Vojni Noz",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Rugged combat machete, designed to be the ultimate choice for soldiers, paramilitaries, and warriors in high-tension territories.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K24.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K24.png");
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.5f;
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.up, 0.0f, 0.0f, true, false),
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, false),
                        };

                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new[]
{
                            new Vector3(0.0f, -0.3f)
                        };
        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "BNM Mesarski Noz",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Combat knife with a cleaver-like blade, used in brutal close encounters.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K25.png"),
                    AfterSpawn = (Instance) =>
                    {

            ModAPI.KeepExtraObjects();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K25.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, false),
                            new SharpAxis(Vector2.up, 0.0f, 0.3f, true, false),
                        };

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K25.png");
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Axe"),
                    NameToOrderByOverride = "A1",
                    NameOverride = "BNM Nocni Sekira",
                    DescriptionOverride = "A axe designed for executions. Blood grooves for intimidation.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K26.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var axeHandle = Instance.transform.GetChild(0);
                        axeHandle.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K26.png");
                        
                        var axeHead = axeHandle.GetChild(0);
                        axeHead.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K26h.png");
                        axeHead.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                        var properties = ModAPI.FindPhysicalProperties("Metal");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.right, 0f, 0.5f, true, false)
                        };
axeHead.gameObject.GetComponent<PhysicalBehaviour>().Properties = properties;
Instance.transform.FindChild("Axe handle").FindChild("Axe head").gameObject.GetOrAddComponent<LimbSlice>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "BNM Sklopivi Stit (Captured)",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Captured from the Bratstvo Nocnih Mesara by the anarcho-communist BDC, this retractable shield got a makeover.It’s less about defense and more about making a statement.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K30.png"),
                    AfterSpawn = (Instance) =>
                    {

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K30.png");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.4f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.4f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.4f;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K30o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
Instance.AddComponent<UseEventTrigger>().Action = () =>
{
    ModAPI.CreateParticleEffect("MetalHit", Instance.transform.position);
};

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K28.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                           Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K30a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K30b.png");

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Neochrome Legionary Personal Shield",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "The Legion marches with the past on their arms and genocide in their hearts.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K31.png"),
                    AfterSpawn = (Instance) =>
                    {

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K31.png");
                           Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.76f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.76f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.76f;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Baseball Bat"),
                    NameOverride = "Nail Baseball Bat",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "It hurts a lot.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K11.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K11.png");
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.75f;

                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var prop = ModAPI.FindPhysicalProperties("Metal");
                        prop.Sharp = true;
                        prop.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.up, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.down, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.left, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                        };
                        phys.Properties = prop;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "Akasaru M-21 Sword ",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A modernized katana. Ideal for collectors and warriors seeking top-tier performance.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K5.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K5.png");
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K5g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.FixColliders();
        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.5f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.5f;
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 1f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, -0.2f, 0.1f, true, false),
                            new SharpAxis(Vector2.up, -0.28f, 0.4f, true, false),
                        };

                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new[]
{
                            new Vector3(0.0f, -0.5f)
                        };

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Akasaru 'Rayden' Denken M-50kv",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Forged as a twisted inside joke about a white-haired cyborg swordsman, this katana is no laughing matter. It channels 50,000 volts through its edge, turning foes into charred remnants with a single strike. Swift, lethal, and merciless—a true executioner’s blade.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K29.png"),
                    AfterSpawn = (Instance) =>
                    {

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K29.png");
                           Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.3f;
        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, -0.2f, 0.01f, true, false),
                            new SharpAxis(Vector2.up, -0.28f, 0.4f, true, false),
                        };
                           Instance.FixColliders();
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gtSprite = gObject.AddComponent<SpriteRenderer>();
                        gtSprite.sprite = ModAPI.LoadSprite("Sprites/K29g.png");
                        gtSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gtSprite.sortingLayerName = "Background";
                        gtSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K29o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
Instance.AddComponent<UseEventTrigger>().Action = () =>
{
    var chargeKeeper = Instance.GetComponent<ChargeKeeper>();

    if (chargeKeeper == null)
    {
        chargeKeeper = Instance.AddComponent<ChargeKeeper>();
        chargeKeeper.SetTarget(Instance.GetComponent<PhysicalBehaviour>(), 25f);
    }

    if (chargeKeeper.IsActive)
    {
        chargeKeeper.Deactivate(); 
    }
    else
    {
        chargeKeeper.Activate(); 
    }
};

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K29.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K29a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K29b.png");

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Soap"),
                    NameOverride = "Akasaru Keimaku",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Originally conceived by KD Redprojekt, the Keimaku was meant to be the pinnacle of thermal katana technology. Promised to slice through enemies with unmatched precision and heat, the weapon became the stuff of legend. Unfortunately, after years of endless delays and empty promises, KD Redprojekt never delivered. That is, until Akasaru swooped in, acquired the rights, and finally completed the weapon with all the features they’d been teasing.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K33.png"),
                    AfterSpawn = (Instance) =>
                    {
 
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K33.png");
                           Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.3f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.3f;

        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 2f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, -0.2f, 0.01f, true, false),
                            new SharpAxis(Vector2.up, -0.28f, 0.4f, true, false),
                        };
                           Instance.FixColliders();

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gtSprite = gObject.AddComponent<SpriteRenderer>();
                        gtSprite.sprite = ModAPI.LoadSprite("Sprites/K33g.png");
                        gtSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gtSprite.sortingLayerName = "Background";
                        gtSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K33o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                    Instance.AddComponent<FireMeleeBehaviour>();

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K29.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K33a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K33b.png");

                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Akasaru X-5 Hikarigane",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "An explosive kunai, with a compact, high-yield explosive charge that detonates on activation.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K6.png"),
                    AfterSpawn = (Instance) =>
                    {
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K6.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K6g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K6.png");
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
           Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.10f;
                       Instance.AddComponent<UseEventTrigger>().Action = () =>
{
                            ExplosionCreator.Explode(new ExplosionCreator.ExplosionParameters
                            {
                                Position = Instance.transform.position,
                                CreateParticlesAndSound = true,
                                LargeExplosionParticles = false,
                                DismemberChance = 100f,
                                FragmentForce = 2,
                                FragmentationRayCount = 20,
                                Range = 1,
                            });
 UnityEngine.Object.Destroy(Instance);
                        };
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Axe"),
                    NameToOrderByOverride = "A1",
                    NameOverride = "Neochrome Legionary Personal Axe",
                    DescriptionOverride = "A classic nordic axe for the modern pagan soldier. Swing hard, hate harder.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K13.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var axeHandle = Instance.transform.GetChild(0);
                        axeHandle.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K13.png");
                        
                        var axeHead = axeHandle.GetChild(0);
                        axeHead.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K13h.png");
                        axeHead.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                        var properties = ModAPI.FindPhysicalProperties("Metal");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.right, 0f, 0.5f, true, false)
                        };
axeHead.gameObject.GetComponent<PhysicalBehaviour>().Properties = properties;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Axe"),
                    NameToOrderByOverride = "A1",
                    NameOverride = "Einherjar 'Blutstreuer' Axe",
                    DescriptionOverride = "Einherjar wields his massive battle axe with both precision and savagery. The weapon is an extension of his body, capable of cleaving enemies in two with a single swing. He uses the axe for crushing blows against armored foes and swift, precise strikes to mutilate his foes. His movements with it are almost ritualistic, as if enacting an ancient battle dance that terrifies his enemies before they even engage him.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K32.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var axeHandle = Instance.transform.GetChild(0);
                        axeHandle.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K32.png");
                        axeHandle.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                        axeHandle.gameObject.FixColliders();
                        axeHandle.gameObject.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                        axeHandle.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                        axeHandle.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.35f;
                        var axeHead = axeHandle.GetChild(0);
                        axeHead.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K32h.png");
                        axeHead.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                        axeHead.gameObject.FixColliders();
                        axeHead.gameObject.GetComponent<PhysicalBehaviour>().InitialMass = 0.76f;
                        axeHead.gameObject.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.76f;
                        axeHead.gameObject.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.76f;
                        var properties = ModAPI.FindPhysicalProperties("Metal");
                        properties.Sharp = true;
                        properties.LodgeStrengthMultiplier = 15f;
Vector2 adjustedPosition = axeHead.transform.position + new Vector3(0, 0.5f, 0); 
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.up, 0f, 0.01f, true, false),
                            new SharpAxis(Vector2.right, 0f, 0.01f, true, false),
new SharpAxis((adjustedPosition - (Vector2)axeHead.transform.position).normalized, 2f, 2f, true, false)
                        };
axeHead.gameObject.GetComponent<PhysicalBehaviour>().Properties = properties;
Instance.transform.FindChild("Axe handle").FindChild("Axe head").gameObject.GetOrAddComponent<LimbSlice>();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Akasaru T3-P Sankuro",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A blade with three razor-sharp tips. Perfect for precise strikes and efficient piercing.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K14.png"),
                    AfterSpawn = (Instance) =>
                    {
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K14g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K14.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K14.png");
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Akasaru S1-K Tetsukiba",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A ninja brass knuckles with lethal spikes. Deliver silent, deadly blows with brutal efficiency.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K15.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K15.png");
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.50f;

                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var prop = ModAPI.FindPhysicalProperties("Metal");
                        prop.Sharp = true;
                        prop.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.up, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.down, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.left, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                        };
                        phys.Properties = prop;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Akasaru M-K1 Kodachi",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A lightweight, shortened katana for rapid strikes. Designed for tight spaces, quick counters, or... seppuku.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K16.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K16.png");
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K16g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.FixColliders();
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 1f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.right, -0.2f, 0.1f, true, false),
                            new SharpAxis(Vector2.up, -0.28f, 0.4f, true, false),
                        };

                        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new[]
{
                            new Vector3(0.0f, -0.5f)
                        };

                    }
                }
            );
ModAPI.Register(
            new Modification()
            {

                OriginalItem = ModAPI.FindSpawnable("Knife"),
                NameOverride = "Akasaru K2-A Kaimetsu",
                NameToOrderByOverride = "A1",
                DescriptionOverride = "Coated in a volatile acid compound. Melts flesh on impact, ensuring no escape and prolonged agony.",
                CategoryOverride = ModAPI.FindCategory("Blitz"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K17.png"),
                AfterSpawn = (Instance) =>
                {
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K17.png");
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.75f;
                    Instance.AddComponent<PoisonedMeleeBehaviour>();
            Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Akasaru S5-C Hoshikiba",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A shuriken engineered for extreme sharpness. Capable of severing limbs and decapitating targets in a single throw.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K18.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K18.png");
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/K18g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
                        }
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.15f;

                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var prop = ModAPI.FindPhysicalProperties("Metal");
                        prop.Sharp = true;
                        prop.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.up, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.down, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.left, 0.0f, 0.0f, true, true),
                            new SharpAxis(Vector2.right, 0.0f, 0.0f, true, true),
                        };
                        phys.Properties = prop;
        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Axe"),
                    NameToOrderByOverride = "A1",
                    NameOverride = "Krautec Ätzschneider AX-22",
                    DescriptionOverride = "Precision meets corrosion in a single swing.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K8.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var axeHandle = Instance.transform.GetChild(0);
                        axeHandle.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K8.png");
                        
                        var axeHead = axeHandle.GetChild(0);
                        axeHead.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K8h.png");
                        axeHead.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Metal");
                        var properties = ModAPI.FindPhysicalProperties("Metal");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.right, 0f, 0.5f, true, false)
                        };
                        axeHead.gameObject.GetComponent<PhysicalBehaviour>().Properties = properties;
                       Instance.transform.FindChild("Axe handle").FindChild("Axe head").gameObject.AddComponent<PoisonedMeleeBehaviour>();
Instance.transform.FindChild("Axe handle").FindChild("Axe head").gameObject.GetOrAddComponent<LimbSlice>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = "Irontec 'Gladius' CAMR-25",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A cybernetic armblade designed for durability. The CAMR-25 integrates seamlessly into arm-mounted systems, delivering unparalleled cutting power.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K9.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K9a.png");
                       Instance.FixColliders();

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gtSprite = gObject.AddComponent<SpriteRenderer>();
                        gtSprite.sprite = ModAPI.LoadSprite("Sprites/K9g.png");
                        gtSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gtSprite.sortingLayerName = "Middle";
                        gtSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K9o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Middle";                      
                     childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K9.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                       Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K9a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K9b.png");
        Instance.gameObject.GetOrAddComponent<LimbSlice>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = "Akasaru Y1-B Tatsume",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A cybernetic japanese forearm blade that emerges seamlessly from the wrist. Lightweight, razor-sharp, and optimized for lethal precision in close combat. Swift as a strike, deadly as its name.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/K19.png"),
                    AfterSpawn = (Instance) =>
                   {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K19.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }

            Instance.FixColliders();
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/K19a.png");
                        var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                        phys.SharpForceThresholdMultiplier = 1f;
                        phys.Sharp = true;
                        phys.SharpAxes = new[]
                        {
                            new SharpAxis(Vector2.up, 0f, 0.1f, true, false),
                        };

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gtSprite = gObject.AddComponent<SpriteRenderer>();
                        gtSprite.sprite = ModAPI.LoadSprite("Sprites/K19g.png");
                        gtSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gtSprite.sortingLayerName = "Middle";
                        gtSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/K19o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Middle";                      
                     childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/K9.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/K19a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/K19b.png");

                    }
                }
            );
ModAPI.Register(
		    new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Einherjar 'Odin Judgement' Revolver",
                    DescriptionOverride = "On his left hip hangs a heavily modified Krautec revolver to chamber .44 AP rounds. The revolver fires high-caliber rounds capable of tearing through multiple targets in a single shot.Einherjar uses it for quick, precise eliminations when closing the distance is impractical or when a moment demands overwhelming force.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A51.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A51.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();   
                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A37s.png");
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A51.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A51g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                       Instance.FixColliders();
var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A51o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A6k.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A51.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A51c.png");

                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.36f, 0.10f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
  
                        firearm.ShotSounds = new AudioClip[]
                        {

                        ModAPI.LoadSound("Sounds/A51a.mp3"),
                        ModAPI.LoadSound("Sounds/A51b.mp3"),

                        };

                      Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = ".44 AP";
                        customCartridge.Damage *= 50f;
                        customCartridge.Recoil *= 1f;
                        customCartridge.ImpactForce *= 10f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = false;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Einherjar 'Feuerwolf' Incendiary Launcher",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Einherjar often uses the grenade launcher to flush enemies out of cover or to target groups of foes. He aims it with precision, making sure to hit areas where the flames can cause the most devastation. After firing, he reloads quickly, keeping the pressure on his enemies without missing a beat. His enemies never know where the next blast will come from.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A52.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A52.png");
                        Instance.FixColliders();   
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            ModAPI.CreateParticleEffect("FuseBlown", Instance.GetComponent<CanShoot>().BarrelPosition);
                        };
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A52g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("25mm Napalm");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 2.25f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.40f, 0.013f);
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
                    NameOverride = "25mm Napalm",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "One day, Einherjar forgot a round of 25mm Napalm in his car. The next morning, his car was burning, and he assumed the BDC had done it. Furious, he hunted down three BDC members and burned them alive in public.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A52k.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A52k.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().BallisticShrapnelCount = 1;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 10;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 3f;
                        Instance.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 25f;
                        Instance.GetComponent<ExplosiveBehaviour>().BurnPower = 10f;
                        Instance.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature = 15f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 100f;
                        Instance.GetComponent<ExplosiveBehaviour>().DestroyOnExplode = true;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 8f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 3f;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A52kg.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
var tra = Instance.AddComponent<TrailRenderer>();
                        tra.startWidth = 0.06f;
                        tra.material = ModAPI.FindMaterial("VeryBright").ShallowClone();
                        tra.time = 0.5f;
                        tra.endColor = Color.clear;
                        tra.startColor = new Color(0.5f, 0f, 0f);
                        tra.sortingOrder = -1;

                        BoxCollider2D circle = Instance.AddComponent<BoxCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.0f;
                        circle.sharedMaterial = mat;
                        circle.GetComponent<PhysicalBehaviour>().colliders = circle.GetComponentsInChildren<Collider2D>();
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Grozny 'Razdel' Makarov",
                    DescriptionOverride = "It had belonged to his father, once a prized possession in the family's collection of fine weapons. His father had wielded during his own violent days in the Soviet era. But to Konstantin, the Makarov was more than just a weapon. It was a symbol of everything his father had turned his back on. The gun was small, but it had a biting punch. A reminder of the family he had lost, the bond that had been severed, and the unspoken war that had raged between them. He had kept the Makarov close to him, as a silent witness to his rebellion and his rage.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A54.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");

                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A54s.png");


                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A54.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();      
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A54.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.05f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.16f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A14a.wav"),
                ModAPI.LoadSound("Sounds/A14b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 18f;
                        customCartridge.Recoil = 0.40f;
                        customCartridge.ImpactForce = 0.35f;
                        firearm.Cartridge = customCartridge;
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Grozny 'Vikhod' Saiga-80",
                    DescriptionOverride = "It's not the most elegant weapon in the world, but is reliable, versatile, and lethal. Konstantin had gotten it from a contact within a criminal arms dealer network after the collapse of the ICC. The Saiga-80 was a tool for chaos—a weapon meant for close quarters, urban combat, and the kind of messy, violent warfare that Konstantin thrived in.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A53.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A53s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A53.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A53.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 8;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.20f, 0.02f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.53f, 0.10f);

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A13ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A53o.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A53c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A53g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A13k.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {





                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A53a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A53b.png");



                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A13a.wav"),
                ModAPI.LoadSound("Sounds/A13b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "12g";
                        customCartridge.Damage = 20.0f;
                        customCartridge.Recoil = 0.75f;
                        customCartridge.ImpactForce = 0.20f;
                        firearm.Cartridge = customCartridge;
                        firearm.InitialInaccuracy = 0.06f;
                        firearm.EjectShells = true;
            	        firearm.AutomaticFireInterval = 0.20f;
                        firearm.Automatic = true;

        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Milena 'Mess Cleaner' Submachinegun",
                    DescriptionOverride = "'I love messes... because I get to clean them up with bullets!'",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A38.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A38s.png");

var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A38c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A38.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} 
Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A38.png"),
                  ModAPI.LoadSprite("Sprites/A38e.png"),
                  ModAPI.LoadSprite("Sprites/A38e1.png"),
                  ModAPI.LoadSprite("Sprites/A38e2.png"),
              };
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A38.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.04f, 0.15f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.38f, 0.18f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A38a.mp3"),
                ModAPI.LoadSound("Sounds/A38b.mp3"),
                ModAPI.LoadSound("Sounds/A38c.mp3"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 28f;
                        customCartridge.Recoil = 0.75f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.09f;
                        firearm.Automatic = true;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Brainskull Pistol",
                    DescriptionOverride = "Veselin's Jedinica SCK 45d is a beast of a pistol—.45 ACP with a 25-round extended mag and burst-fire mode for when 'one shot' just doesn’t cut it. Built like a tank, it’s perfect for a guy who’s half metal himself. The stopping power to drop anyone foolish enough to test it, this gun’s got one purpose: making sure bad guys stay down.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A55.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A55s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A55g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A55.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A55.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.34f, 0.11f);
                        var burst = Instance.AddComponent<BurstFireAdapter>();
                        burst.Interval = 0.05f;
                        burst.BurstCount = 3;
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A41.mp3"),
            };


                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = ".45";
                        customCartridge.Damage = 25f;
                        customCartridge.Recoil = 0.75f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Ägide P10",
                    DescriptionOverride = "A 10mm semi-automatic pistol developed by Krautec, reliable, mean, and ready to bark when things get ugly.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A1s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A1g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A1c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A1.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A1.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.29f, 0.10f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A1a.wav"),
                ModAPI.LoadSound("Sounds/A1b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "10mm";
                        customCartridge.Damage = 18f;
                        customCartridge.Recoil = 0.67f;
                        customCartridge.ImpactForce = 1f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Kraftpistole P380-N",
                    DescriptionOverride = "The P380-N punches harder, louder, and makes sure the target stays down permanently.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A16.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A16s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A16g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A16.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A16.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.29f, 0.10f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A16a.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "10mm";
                        customCartridge.Damage = 22f;
                        customCartridge.Recoil = 0.80f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Pfeifenpistole WP-10",
                    DescriptionOverride = "Because sometimes, the best argument is absolute silence, followed by a 10mm hole.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A18.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A18s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A18g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A18c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A18.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A18.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.28f, 0.10f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A18a.wav"),
                ModAPI.LoadSound("Sounds/A18b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "10mm";
                        customCartridge.Damage = 12f;
                        customCartridge.Recoil = 0.45f;
                        customCartridge.ImpactForce = 0.5f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Schattenspeer MP-400",
                    DescriptionOverride = "Krautec felt nostalgic, dusted off the MP40 and modernized it. The result? A submachine gun firing 9mm caseless rounds.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A2s.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A2g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A2.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A2.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.01f, 0.09f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.52f, 0.15f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A2a.wav"),
                ModAPI.LoadSound("Sounds/A2b.wav"),
                ModAPI.LoadSound("Sounds/A2c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 8f;
                        customCartridge.Recoil = 0.60f;
                        customCartridge.ImpactForce = 0.25f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.11f;
                        firearm.Automatic = true;
                        firearm.EjectShells = false;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Leisetöter LMP-9",
                    DescriptionOverride = "A 9mm submachine gun designed for those who prefer their chaos quiet. With integrated suppression and pinpoint accuracy, the Leisetöter makes eliminating targets as smooth as slicing through butter",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A24.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A24s.png");


                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A24c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A24g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A24.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A24.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.01f, 0.09f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.57f, 0.10f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A24a.wav"),
                ModAPI.LoadSound("Sounds/A24b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 6f;
                        customCartridge.Recoil = 0.50f;
                        customCartridge.ImpactForce = 0.15f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.09f;
                        firearm.Automatic = true;
                        firearm.EjectShells = true;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Krautec Donnerschlag KAUS",
                    DescriptionOverride = "If you’ve got enough brain cells to use it, you’ll love this shotgun. An incredibly over-engineered machinery that you probably don’t deserve.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A3s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A3.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} 
Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A3.png"),
                  ModAPI.LoadSprite("Sprites/A3e.png"),
              };
                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A3.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 8;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.65f, 0.02f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.8f, 0.01f);

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A3ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A3c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A3g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A3.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "12g";
                        customCartridge.Damage = 22.0f;

                        customCartridge.Recoil = 0.2f;
                        customCartridge.ImpactForce = 0.25f;
                        firearm.Cartridge = customCartridge;
                        firearm.InitialInaccuracy = 0.05f;
                        firearm.EjectShells = true;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Krautec Sturmbrecher G44",
                    DescriptionOverride = "If you screw up, don’t blame the rifle, blame yourself for not being efficiently German enough to handle this bizarre anomaly.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A4.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A4s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A4g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A4c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A4.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A4.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.72f, 0.03f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A4a.wav"),
                ModAPI.LoadSound("Sounds/A4b.wav"),
                ModAPI.LoadSound("Sounds/A4c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("5.56x45mm");
                        customCartridge.name = "4,7mm caseless";
                        customCartridge.Damage = 25f;
                        customCartridge.Recoil = 0.50f;
                        customCartridge.ImpactForce = 0.50f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
                        firearm.EjectShells = false;
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Krautec Nebelgeist AW11",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A bullpup sniper rifle that embodies ghostly precision, striking targets before they can even sense the threat.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A5.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A5s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A5g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A5c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";


                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A5.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A5.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 2;

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A5ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.17f, -0.05f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".50";
                        customCartridge.Damage = 225f;
                        customCartridge.Recoil = 2f;
                        customCartridge.ImpactForce = 2f;
                        customCartridge.PenetrationRandomAngleMultiplier = 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.58f, 0.02f);
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A5.wav"),
                        };
                    }
                }
            );
 ModAPI.Register(
		    new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Donner RG-44",
                    DescriptionOverride = "A .440 revolver that gets the job done with typical German efficiency.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A6.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A6s.png");
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A6.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A6g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                       Instance.FixColliders();
var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A6o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A6k.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A6.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A6c.png");

                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.32f, 0.10f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
  
                        firearm.ShotSounds = new AudioClip[]
                        {

                        ModAPI.LoadSound("Sounds/A6a.wav"),
                        ModAPI.LoadSound("Sounds/A6b.wav"),

                        };

                      Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".440 Cor";
                        customCartridge.Damage *= 1.6f;
                        customCartridge.Recoil *= 0.10f;
                        customCartridge.ImpactForce *= 2f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = false;
                    }
                }
            );
 ModAPI.Register(
		    new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Krautec Kriegfaust WFR-454",
                    DescriptionOverride = "A brutal hand-cannon for those who prefer raw stopping power over subtlety. Precision-machined with a reinforced titanium-alloy frame, the Kriegfaust delivers devastating kinetic energy, capable of punching through armor and bone alike.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A36.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A36s.png");
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A36.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A36g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                       Instance.FixColliders();
var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A36c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.43f, 0.10f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
  
                        firearm.ShotSounds = new AudioClip[]
                        {

                        ModAPI.LoadSound("Sounds/A36a.mp3"),
                        ModAPI.LoadSound("Sounds/A36b.mp3"),

                        };

                      Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".454 Casull";
                        customCartridge.Damage *= 2f;
                        customCartridge.Recoil *= 1f;
                        customCartridge.ImpactForce *= 5f;
                        firearm.casingPosition = new Vector2(0.10f, 0.10f);
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = true;
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Sturmbrecher G42-K",
                    DescriptionOverride = "They liked the G44 so much, they made a compact version. Chambered in standard 4.7mm, it's stripped down from caseless to conventional ammo but still delivers that reliable punch.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A7.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A7s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A7g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A7c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A7.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();
Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A7ca.png");          
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A7.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.50f, 0.03f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A4a.wav"),
                ModAPI.LoadSound("Sounds/A4b.wav"),
                ModAPI.LoadSound("Sounds/A4c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("5.56x45mm");
                        customCartridge.name = "4,7mm";
                        customCartridge.Damage = 20f;
                        customCartridge.Recoil = 0.25f;
                        customCartridge.ImpactForce = 0.25f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.08f;
                        firearm.Automatic = true;
                        firearm.casingPosition = new Vector2(0.10f, 0.02f);
firearm.casingDirection = new Vector2(0f, -1f);
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Krautec Schattenschlag MPX-08",
                    DescriptionOverride = "If you're too slow to dodge this, then you deserve what’s coming.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A8.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A8s.png");

var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A8c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A8.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A8.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.04f, 0.15f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.36f, 0.18f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A8a.wav"),
                ModAPI.LoadSound("Sounds/A8b.wav"),
                ModAPI.LoadSound("Sounds/A8c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 12f;
                        customCartridge.Recoil = 0.50f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.11f;
                        firearm.Automatic = true;
            
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Krautec Stachelgranatpistole K-69V",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Shoots flechettes that lodge deep in your target. They’ll be too busy screaming and trying to pull it out before the blast turns them into a mess.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A9.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A9.png");

                        Instance.FixColliders();
var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A9o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A9.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A9.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A9c.png");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("5.2mm Explosive Flechette");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 2f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();

Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.30f, 0.02f);
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow Bolt"),
                    NameOverride = "5.2mm Explosive Flechette",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "The tip, designed to lodge into the target on impact, contains a 0.3g nano-thermite charge capable of generating localized high-temperature explosions upon detonation.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A9k.png"),
                    AfterSpawn = (Instance) =>
                    {
            ModAPI.KeepExtraObjects();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A9k.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/A9kg.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.FixColliders();  
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A9k.png");
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
           Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.10f;
                       Instance.AddComponent<ActOnCollide>().ImpactForceThreshold = 2f;
{
            ExplosiveBehaviour baz = Instance.AddComponent<ExplosiveBehaviour>();
            ExplosiveBehaviour ook = ModAPI.FindSpawnable("Stielhandgranate").Prefab.GetComponent<ExplosiveBehaviour>();
            baz.VFXOverride = ook.VFXOverride;
            baz.Delay = 4f;
            baz.Range = ook.Range/3f;
            baz.ShockwaveStrength = ook.ShockwaveStrength/3;
            baz.FragmentationRayCount = ook.FragmentationRayCount/3;
            baz.DismemberChance = 100;
            baz.FragmentForce = ook.FragmentForce/40f;
            baz.Activate();
};
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Krautec Granatenwerfer GW-25",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Compact without sacrificing power. Simple, effective, and always ready to bring the boom.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A22.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A22.png");
                        Instance.FixColliders();
                        var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A22o.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A22g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("25mm");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 1.75f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.62f, 0.013f);
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A22.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A22.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A22c.png");
        }
    }
);

ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow Bolt"),
                    NameOverride = "25mm",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Will explode upon contact, kaboom!.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A22k.png"),
                    AfterSpawn = (Instance) =>
                    {
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A22k.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A22k.png");                        var phys = Instance.GetComponent<PhysicalBehaviour>();
           Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.10f;
                       Instance.AddComponent<ActOnCollide>().ImpactForceThreshold = 0f;
{
            ExplosiveBehaviour baz = Instance.AddComponent<ExplosiveBehaviour>();
            ExplosiveBehaviour ook = ModAPI.FindSpawnable("Landmine").Prefab.GetComponent<ExplosiveBehaviour>();
            baz.VFXOverride = ook.VFXOverride;
            baz.Delay = 12f;
            baz.Range = ook.Range/3f;
            baz.ShockwaveStrength = ook.ShockwaveStrength/3;
            baz.FragmentationRayCount = ook.FragmentationRayCount/3;
            baz.DismemberChance = 100;
            baz.FragmentForce = ook.FragmentForce/40f;
            baz.ExplodesOnFragmentHit = true;
            baz.ImpactForceThreshold = 0;
            baz.Activate();
};
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Krautec Verdammt VHG-17",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A high-tech grenade launcher originally designed for 25mm HE, now converted into a terrifying weapon of corrosive nightmare.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A32.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A32.png");
                        Instance.FixColliders();
                        var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A32o.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A32g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("25mm Toxic");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 1.75f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.28f, 0.08f);
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A22.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A32.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A32c.png");
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
        NameOverride = "25mm Toxic",
        NameToOrderByOverride = "A1",
        DescriptionOverride = "This round delivers a hellish cocktail of nerve agents and corrosive chemicals. Upon impact, the gas erupts into a sickening cloud that dissolves flesh, turning victims into charred skeletons in seconds.",
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A32k.png"),
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        AfterSpawn = (Instance) =>
        {
            
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A32k.png");
            Instance.FixColliders();
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A32kg.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
var tra = Instance.AddComponent<TrailRenderer>();
                        tra.startWidth = 0.06f;
                        tra.material = ModAPI.FindMaterial("VeryBright").ShallowClone();
                        tra.time = 0.5f;
                        tra.endColor = Color.clear;
                        tra.startColor = new Color(0.5f, 0f, 0.5f);
                        tra.sortingOrder = -1;

                        BoxCollider2D circle = Instance.AddComponent<BoxCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.0f;
                        circle.sharedMaterial = mat;
                        circle.GetComponent<PhysicalBehaviour>().colliders = circle.GetComponentsInChildren<Collider2D>();
Instance.AddComponent<AcidSyringe>();
Instance.AddComponent<FreezeSyringe>();

            
            var behaviour = Instance.AddComponent<GasExplosiveBehaviour>();
            UnityEngine.Object.Destroy(Instance.GetComponent<ExplosiveBehaviour>());

            
            var actOnCollide = Instance.AddComponent<ActOnCollide>();
            actOnCollide.ImpactForceThreshold = 0f;
            actOnCollide.DispatchChance = 1.0f;
            actOnCollide.Actions = new UnityEngine.Events.UnityEvent();

           
            actOnCollide.Actions.AddListener(() =>
            {
                behaviour.Explode();
            });
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek AKV-77",
                    DescriptionOverride = "Another AK reborn—because Russians don’t fix things that work, they just make them angrier.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A10.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A10s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A10g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A10c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A10.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A10.png"),
                  ModAPI.LoadSprite("Sprites/A10e.png"),
              };
                        Instance.FixColliders();       
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A10.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.70f, 0.07f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A10a.wav"),
                ModAPI.LoadSound("Sounds/A10b.wav"),
                ModAPI.LoadSound("Sounds/A10c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = "7,62";
                        customCartridge.Damage = 28f;
                        customCartridge.Recoil = 0.75f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.12f;
                        firearm.Automatic = true;
                        firearm.casingPosition = new Vector2(0.02f, 0.02f);
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Kalatek Groza P90-X",
                    DescriptionOverride = "A modernized Groza for urban warfare. Ideal for close-quarters combat where you need your enemies to regret every life choice they ever made.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A11.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A11s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A11g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A11c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A11.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();       
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A11.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.05f, 0.03f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.56f, -0.01f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A11.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm");
                        customCartridge.name = "5.7x28mm";
                        customCartridge.Damage = 22f;
                        customCartridge.Recoil = 0.50f;
                        customCartridge.ImpactForce = 0.65f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.08f;
                        firearm.Automatic = true;
        }
    }
);
 ModAPI.Register(
		    new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Kalatek 'Volk' GPR-44",
                    DescriptionOverride = "Constructed with a high-carbon steel frame and a matte black finish, the GPR-44 is a no-nonsense tool for soldiers, mercenaries, and survivalists alike. Its eight-round cylinder delivers consistent stopping power, making it ideal for both close-quarters combat and precision shots.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A37.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A37s.png");
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A37.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A37g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                       Instance.FixColliders();
var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A37o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A6k.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A37.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A37c.png");

                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.39f, 0.05f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();
  
                        firearm.ShotSounds = new AudioClip[]
                        {
                        ModAPI.LoadSound("Sounds/A37a.mp3"),
                        ModAPI.LoadSound("Sounds/A37b.mp3"),
                        };

                      Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = ".44";
                        customCartridge.Damage *= 10f;
                        customCartridge.Recoil *= 1f;
                        customCartridge.ImpactForce *= 1.76f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = false;
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Kalatek 'Удар' OT-45",
                    DescriptionOverride = " Every pull of the trigger feels like hammering nails into your enemy’s coffin. Clean, precise, and unapologetic.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A12.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A12s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A12.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A12c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A12.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.02f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.28f, 0.10f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A12.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = ".45";
                        customCartridge.Damage = 25f;
                        customCartridge.Recoil = 1.4f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek 'Gadyuka' SHP",
                    DescriptionOverride = "A versatile .41 magnum heavy pistol built for stealth operations. Its reinforced frame handles the immense recoil, making it a deadly companion for augmented users. With its advanced silencer turns the raw power of a Magnum into a whispering executioner.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A25.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A25s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A25.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.FixColliders();

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A25ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);
  
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A25c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A25g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A25.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.14f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.49f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A25a.wav"),
                ModAPI.LoadSound("Sounds/A25b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = ".41 Magnum";
                        customCartridge.Damage = 65f;
                        customCartridge.Recoil = 1.0f;
                        customCartridge.ImpactForce = 1.25f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek 'Дикий Гроза' Saiga-9000",
                    DescriptionOverride = "A beast built for annihilation. Unleash a hurricane of shotgun rounds, and watch everything in your path turn to rubble.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A13.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A13s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A13.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A13.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 8;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.15f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.94f, 0.04f);

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A13ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A13o.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A13b.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A13g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A13k.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A13.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A13c.png");

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A13a.wav"),
                ModAPI.LoadSound("Sounds/A13b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "12g";
                        customCartridge.Damage = 50.0f;
                        customCartridge.Recoil = 0.4f;
                        customCartridge.ImpactForce = 0.25f;
                        firearm.Cartridge = customCartridge;
                        firearm.InitialInaccuracy = 0.04f;
                        firearm.EjectShells = true;
            	        firearm.AutomaticFireInterval = 0.24f;
                        firearm.Automatic = true;
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek Katastrofa-19",
                    DescriptionOverride = "Hold the trigger, watch it spit 100 rounds, and pray it doesn’t jam before your enemies regret existing.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A14.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A14ca.png");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A14s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A14c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A14.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();      
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A14.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.64f, 0.03f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A14a.wav"),
                ModAPI.LoadSound("Sounds/A14b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 18f;
                        customCartridge.Recoil = 0.40f;
                        customCartridge.ImpactForce = 0.35f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.06f;
                        firearm.Automatic = true;
                        firearm.casingPosition = new Vector2(-0.23f, 0.02f);
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek 'Koshka' Lahtorez-VXX",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Powerful enough to take down targets at impressive distances, while staying silent enough to avoid detection.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A20.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A20s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A20g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A20.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A20.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 2;

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A20ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.21f, -0.05f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".50";
                        customCartridge.Damage = 200f;
                        customCartridge.Recoil = 2f;
                        customCartridge.ImpactForce = 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.40f, 0.02f);
                        firearm.casingDirection = new Vector2(0f, -1f);
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A20.wav"),
                        };
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek 'Безмолвие' МКС-762",
                    DescriptionOverride = "Small enough to carry in a briefcase. So quiet, you’ll wonder if you’ve even fired it.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A19.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");

                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A19s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A19c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A19g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A19.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A19.png"),
                  ModAPI.LoadSprite("Sprites/A19e.png"),
              };
                        Instance.FixColliders();      
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A19.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.43f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A19a.wav"),
                ModAPI.LoadSound("Sounds/A19b.wav"),
                ModAPI.LoadSound("Sounds/A19c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x39mm");
                        customCartridge.name = "7.62";
                        customCartridge.Damage = 20f;
                        customCartridge.Recoil = 0.45f;
                        customCartridge.ImpactForce = 0.45f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.28f, 0.05f);
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Kalatek 'Klebrik' KM-7",
                    DescriptionOverride = "A compact minigun: for those moments of pure rage when missing isn’t an option, and overkill feels just right.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A15.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A15s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A15.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A15.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.29f, -0.12f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.53f, -0.05f);
                        Instance.GetComponent<FirearmBehaviour>().casingDirection = new Vector2(0f, -1f);

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A15ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A15o.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A15b.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A15g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A15k.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A15.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A15c.png");

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A15a.wav"),
                ModAPI.LoadSound("Sounds/A15b.wav"),
                ModAPI.LoadSound("Sounds/A15c.wav"),
                ModAPI.LoadSound("Sounds/A15d.wav"),
                ModAPI.LoadSound("Sounds/A15e.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "14mm Russian";
                        customCartridge.Damage = 170f;
                        customCartridge.Recoil = 2f;
                        customCartridge.ImpactForce = 0.67f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = true;
            	        firearm.AutomaticFireInterval = 0.09f;
                        firearm.Automatic = true;
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "BDC Molotov",
        DescriptionOverride = "Need a light?",
        NameToOrderByOverride = "A1",
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A39.png"),
        AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A39.png");


                       Instance.AddComponent<UseEventTrigger>().Action = () =>
{
            ExplosiveBehaviour baz = Instance.AddComponent<ExplosiveBehaviour>();
            ExplosiveBehaviour ook = ModAPI.FindSpawnable("Red Barrel").Prefab.GetComponent<ExplosiveBehaviour>();
            baz.VFXOverride = ook.VFXOverride;
            baz.Delay = 1000f;
            baz.Range = 10f;
            baz.ShockwaveStrength = -0.1f;
            baz.ShockwaveLiftForce = -0.1f;
            baz.FragmentForce = 0f;
            baz.BurnPower = 1f;
            baz.ExplodeBurnProgressThreshold = 5f;
            baz.AffectVictimTemperature = 5f;
            baz.ExplodesOnFragmentHit = true;
            baz.ImpactForceThreshold = 0.20f;
            baz.Activate();
};
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A39o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A39g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A39.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
 
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A39a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A39b.png");
                    }
                }
            );
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Handgrenade"),
        NameOverride = "Krautec Hitzegranate-8",
        NameToOrderByOverride = "A1",
        DescriptionOverride = "A compact grenade developed by Krautec, designed to emit extreme heat in a concentrated explosion.",
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A40.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A40.png");
            Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A40c.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var physp = ModAPI.FindPhysicalProperties("Flammable metal").ShallowClone();
                        phys.Properties = physp;
                        physp.SoftImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),

                        };
                        physp.HardImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),
                        };
Instance.GetComponent<ExplosiveBehaviour>().Delay = 4;
                        Instance.GetComponent<ExplosiveBehaviour>().BurnPower = 5f;
                        Instance.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature = 15f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 8f;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 1.5f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 15f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().BallisticShrapnelCount = 0;
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A40g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        Instance.transform.Find("HandgrenadeLever").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A40s.png");
                        Instance.transform.Find("HandgrenadeLever").localPosition = new Vector3(0, 0, 0);
                        Instance.transform.Find("HandgrenadePin").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A40c.png");


                    }
                }
            );
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Handgrenade"),
        NameOverride = "Krautec Toxische Zerfallsgranate-8",
        NameToOrderByOverride = "A1",
        DescriptionOverride = "A cutting-edge toxic grenade engineered for maximum area denial. Designed to ensure total battlefield dominance, one breath is all it takes to be melted.",
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A49.png"),
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        AfterSpawn = (Instance) =>
        {
            
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A49.png");
            Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A40c.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var physp = ModAPI.FindPhysicalProperties("Flammable metal").ShallowClone();
                        phys.Properties = physp;
                        physp.SoftImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),

                        };
                        physp.HardImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),
                        };
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A49g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
Instance.AddComponent<AcidSyringe>();
Instance.AddComponent<FreezeSyringe>();
                        Instance.transform.Find("HandgrenadeLever").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A49s.png");
                        Instance.transform.Find("HandgrenadeLever").localPosition = new Vector3(0, 0, 0);
                        Instance.transform.Find("HandgrenadePin").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A49c.png");
            Instance.GetComponent<ExplosiveBehaviour>().Delay = 4;
            var behaviour = Instance.AddComponent<GasExplosiveBehaviour>();
            UnityEngine.Object.Destroy(Instance.GetComponent<ExplosiveBehaviour>());

            
                Instance.AddComponent<UseEventTrigger>().Action = () =>
                {
                    behaviour.StartCoroutine("DelayedExplosion", 4);
                };
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Handgrenade"),
        NameOverride = "Krautec Splittergranate-8",
        NameToOrderByOverride = "A1",
        DescriptionOverride = "A reliable, high-performance fragmentation grenade designed for rapid deployment.",
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A50.png"),
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        AfterSpawn = (Instance) =>
        {
            
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A50.png");
            Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A40c.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var physp = ModAPI.FindPhysicalProperties("Flammable metal").ShallowClone();
                        phys.Properties = physp;
                        physp.SoftImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),

                        };
                        physp.HardImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),
                        };
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A50g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        Instance.transform.Find("HandgrenadeLever").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A50s.png");
                        Instance.transform.Find("HandgrenadeLever").localPosition = new Vector3(0, 0, 0);
                        Instance.transform.Find("HandgrenadePin").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A50c.png");
        }
    }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Handgrenade"),
        NameOverride = "FARMA CO. AIDS",
        NameToOrderByOverride = "A1",
        DescriptionOverride = "Advanced Instant Deployment Serum. Upon detonation, it releases a cloud of nanobot-infused serum that seals wounds, restores stamina, and stabilizes critical injuries. Engineered for the chaotic battlefield, it's a lifesaver—literally.",
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A58.png"),
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        AfterSpawn = (Instance) =>
        {
            
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A58.png");
            Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A40c.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var physp = ModAPI.FindPhysicalProperties("Flammable metal").ShallowClone();
                        phys.Properties = physp;
                        physp.SoftImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),

                        };
                        physp.HardImpact = new[]{
                            ModAPI.LoadSound("Sounds/A40a.mp3"),
                            ModAPI.LoadSound("Sounds/A40b.mp3"),
                        };
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A58g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                Instance.AddComponent<LifeSyringe>();
                        Instance.transform.Find("HandgrenadeLever").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A58s.png");
                        Instance.transform.Find("HandgrenadeLever").localPosition = new Vector3(0, 0, 0);
                        Instance.transform.Find("HandgrenadePin").gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A58c.png");
            Instance.GetComponent<ExplosiveBehaviour>().Delay = 4;
            var behaviour = Instance.AddComponent<GasExplosiveBehaviour>();
            UnityEngine.Object.Destroy(Instance.GetComponent<ExplosiveBehaviour>());

            
                Instance.AddComponent<UseEventTrigger>().Action = () =>
                {
                    behaviour.StartCoroutine("DelayedExplosion", 4);
                };
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Irontec AM SSMG-9",
                    DescriptionOverride = "This bulky, arm-mounted SMG paved the way for today’s ultracompact caseless models. It holds a special place in our hearts. Ah, the glory days of 2020s cybernetic firepower.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A21.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A21s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A21.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A21g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        Instance.FixColliders();

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);         

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A21.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.10f, 0.03f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.10f, -0.35f);
                        Instance.GetComponent<FirearmBehaviour>().barrelDirection = new Vector2(0f, -1f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A18a.wav"),
                ModAPI.LoadSound("Sounds/A18b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "9mm";
                        customCartridge.Damage = 5f;
                        customCartridge.Recoil = 0.20f;
                        customCartridge.ImpactForce = 0.10f;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
                        firearm.Cartridge = customCartridge;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Irontec VX-Taipan Mk2 (Right)",
                    DescriptionOverride = "A cybernetic arm system designed for covert assassinations and tactical supremacy. Integrated seamlessly into the user's forearm, this biomechanical marvel fires 6mm acid-coated darts capable of melting flesh, bone, and light armor on impact.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A34.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A34.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A34.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A34g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("6mm Acid Composite Dart (L)");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 4f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();

Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(-0.10f, -0.50f);
Instance.GetComponent<ProjectileLauncherBehaviour>().barrelDirection = new Vector2(0f, -1f);
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";

            
            Instance.FixColliders();
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Irontec VX-Taipan Mk2 (Left)",
                    DescriptionOverride = "A cybernetic arm system designed for covert assassinations and tactical supremacy. Integrated seamlessly into the user's forearm, this biomechanical marvel fires 6mm acid-coated darts capable of melting flesh, bone, and light armor on impact.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A34l.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A34.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A34.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A34g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("6mm Acid Composite Dart (R)");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 4f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();

Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(-0.10f, -0.50f);
Instance.GetComponent<ProjectileLauncherBehaviour>().barrelDirection = new Vector2(0f, 1f);
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";

            
            Instance.FixColliders();
        }
    }
);
ModAPI.Register(
            new Modification()
            {

                OriginalItem = ModAPI.FindSpawnable("Crystal"),
                NameOverride = "6mm Acid Composite Dart (R)",
                NameToOrderByOverride = "A1",
                DescriptionOverride = "Its darts are coated with a proprietary corrosive compound, ensuring targets are not just pierced, but liquefied from the inside out.",
                CategoryOverride = ModAPI.FindCategory("Blitz"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A34kl.png"),
                AfterSpawn = (Instance) =>
                {
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K22.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A34kl.png");
   
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.5f;
                    Instance.AddComponent<PoisonedMeleeBehaviour>();
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var prop = ModAPI.FindPhysicalProperties("Metal");
                        prop.Sharp = true;
                        prop.SharpAxes = new[]
                        {
new SharpAxis(Vector2.up, 0.0f, 0.3f, true, true),
new SharpAxis(Vector2.up, 0.0f, 0.3f, true, true),
new SharpAxis(Vector2.up, 0.0f, 0.3f, true, true),
                        };
                        phys.Properties = prop;
                }
            });
ModAPI.Register(
            new Modification()
            {

                OriginalItem = ModAPI.FindSpawnable("Crystal"),
                NameOverride = "6mm Acid Composite Dart (L)",
                NameToOrderByOverride = "A1",
                DescriptionOverride = "Its darts are coated with a proprietary corrosive compound, ensuring targets are not just pierced, but liquefied from the inside out.",
                CategoryOverride = ModAPI.FindCategory("Blitz"),
                ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A34k.png"),
                AfterSpawn = (Instance) =>
                {
            ModAPI.KeepExtraObjects();

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/K22.png", 10);
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 1f;
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
            Instance.FixColliders();
                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A34k.png");
   
            Instance.GetComponent<PhysicalBehaviour>().StabReleaseSpeedModifier = 0.5f;
                    Instance.AddComponent<PoisonedMeleeBehaviour>();
                        var phys = Instance.GetComponent<PhysicalBehaviour>();
                        var prop = ModAPI.FindPhysicalProperties("Metal");
                        prop.Sharp = true;
                        prop.SharpAxes = new[]
                        {
new SharpAxis(Vector2.down, 0.0f, 0.3f, true, true),
new SharpAxis(Vector2.down, 0.0f, 0.3f, true, true),
new SharpAxis(Vector2.down, 0.0f, 0.3f, true, true),
                        };
                        phys.Properties = prop;
                }
            });
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Jedinica Razarac",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "An handheld mortar launcher that redefines firepower on the battlefield. This weapon brings unparalleled destructive capability to infantry and adaptable platforms, combining raw power with cutting-edge modularity. It has a removable trigger base to be seamlessly installed on vehicles, armor suits, fixed bases, and tripods for flexible deployment.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A57.png"),
                    AfterSpawn = (Instance) =>
                   {
                        Instance.GetComponent<SpriteRenderer>().sprite=ModAPI.LoadSprite("Sprites/A57.png");
                        Instance.FixColliders();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.43f, 0.06f);
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("57mm");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 5f;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 5f;


						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A56.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
            GameObject muzzleFlash = ModAPI.CreateParticleEffect("FuseBlown", Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition);

            muzzleFlash.transform.SetParent(Instance.transform);

            muzzleFlash.transform.localPosition = new Vector3(0.43f, 0.06f, 0);

                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} 
Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A57.png"),
                  ModAPI.LoadSprite("Sprites/A57e.png"),
                  ModAPI.LoadSprite("Sprites/A57eb.png"),
              };
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A57g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
          }
      }
  );
           ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Jedinica Razarac IM-E",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "An experimental mortar launcher engineered for cybernetic integration. Transforms its user into a walking artillery platform with Neural Uplink Tech (NUT) for precision targeting and thought-controlled firing. Catastrophic firepower, no physical inputs needed.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A56.png"),
                    AfterSpawn = (Instance) =>
                   {
                        Instance.GetComponent<SpriteRenderer>().sprite=ModAPI.LoadSprite("Sprites/A56b.png");

                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.43f, -0.02f);
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("57mm");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 5f;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 5f;
foreach (Collider2D c in Instance.GetComponents<Collider2D>())
{
    GameObject.Destroy(c);
}

						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A56.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
            GameObject muzzleFlash = ModAPI.CreateParticleEffect("FuseBlown", Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition);

            muzzleFlash.transform.SetParent(Instance.transform);

            muzzleFlash.transform.localPosition = new Vector3(0.43f, 0.06f, 0);


                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A56bg.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
GameObject basete = ModAPI.CreatePhysicalObject("Base", ModAPI.LoadSprite("Sprites/A56a.png"));
basete.FixColliders();
basete.transform.SetParent(Instance.transform, false);
basete.transform.localPosition = new Vector3(-0.1f, -0.2f, 0f);
basete.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");

Rigidbody2D baseteRb = basete.GetComponent<Rigidbody2D>();
if (baseteRb == null)
{
    baseteRb = basete.AddComponent<Rigidbody2D>();
}
baseteRb.bodyType = RigidbodyType2D.Kinematic;

HingeJoint2D hinge = Instance.AddComponent<HingeJoint2D>();
hinge.connectedBody = baseteRb;
hinge.useLimits = true;
hinge.anchor = new Vector2(0f, 0f);

JointAngleLimits2D limits = new JointAngleLimits2D();
limits.min = -20f;
limits.max = 20f;
hinge.limits = limits;

hinge.useMotor = true;
JointMotor2D motor = new JointMotor2D();
motor.motorSpeed = 0f;
motor.maxMotorTorque = 1000f;
hinge.motor = motor;

Instance.AddComponent<MortarControl>();

SpringJoint2D spring = Instance.AddComponent<SpringJoint2D>();
spring.connectedBody = baseteRb;
spring.autoConfigureDistance = false;
spring.distance = 0f;
spring.dampingRatio = 1f;
spring.frequency = 2.5f;

basete.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
basete.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
basete.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;

ArmorBehaviour armor = basete.AddComponent<ArmorBehaviour>();
armor.threepieces = false;
armor.armorTier = 4;
armor.stabResistance = 10f;
armor.armorPiece = "UpperBody";

Instance.gameObject.FixColliders();
        }
    }
);

           ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Dynamite"),
                    NameOverride = "57mm",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "57mm. Causes Big Boom.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A56k.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A56k.png");
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
                        Instance.FixColliders();
var tra = Instance.AddComponent<TrailRenderer>();
                        tra.startWidth = 0.06f;
                        tra.material = ModAPI.FindMaterial("VeryBright").ShallowClone();
                        tra.time = 0.5f;
                        tra.endColor = Color.clear;
                        tra.startColor = Color.red;
                        tra.sortingOrder = -1;

                        BoxCollider2D circle = Instance.AddComponent<BoxCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.0f;
                        circle.sharedMaterial = mat;
                        circle.GetComponent<PhysicalBehaviour>().colliders = circle.GetComponentsInChildren<Collider2D>();

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A56kg.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 100f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 10f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1f;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Irontec SM GL-230",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A damn grenade launcher strapped to your shoulder like a loyal warhound, this beast spits 90mm spheres grenades straight into the faces of those dumb enough to stand in your way.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A23.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A23.png");
                        Instance.FixColliders();

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A23g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("90mm HE Sphere");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 1.25f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(0.33f, 0.17f);
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();

        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
                    NameOverride = "90mm HE Sphere",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Perfect spheres. Perfect destruction.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A23k.png"),
                    AfterSpawn = (Instance) =>
                    {
            ModAPI.KeepExtraObjects();
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A23k.png", 10);
            foreach (var c in Instance.GetComponents<Collider2D>())
            {
GameObject.Destroy(c);
            }
var tra = Instance.AddComponent<TrailRenderer>();
                        tra.startWidth = 0.06f;
                        tra.material = ModAPI.FindMaterial("VeryBright").ShallowClone();
                        tra.time = 0.5f;
                        tra.endColor = Color.clear;
                        tra.startColor = Color.red;
                        tra.sortingOrder = -1;

                        BoxCollider2D circle = Instance.AddComponent<BoxCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.0f;
                        circle.sharedMaterial = mat;
                        circle.GetComponent<PhysicalBehaviour>().colliders = circle.GetComponentsInChildren<Collider2D>();

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A23kg.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
                        Instance.FixColliders();                        
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A23k.png");
                        Instance.GetComponent<ExplosiveBehaviour>().Use(new ActivationPropagation(true));
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 4f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().BallisticShrapnelCount = 0;
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Irontec SS SM-10",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "The Irontec Super Shotgun is a devastating 10-gauge shoulder-mounted shotgun designed for extreme close-quarters obliteration. Built with a reinforced frame to handle its monstrous recoil, it fires high-velocity shells capable of reducing targets to pulp in a single blast.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A35.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArm";
                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A35s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A35.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 8;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.18f, 0.37f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.53f, 0.37f);
Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A13ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A35c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
            Instance.FixColliders();
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A35g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A35.png");
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A6a.wav"),
                ModAPI.LoadSound("Sounds/A6b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("9mm");
                        customCartridge.name = "10g";
                        customCartridge.Damage = 150f;
                        customCartridge.Recoil = 0.2f;
                        customCartridge.ImpactForce = 5f;
                        firearm.Cartridge = customCartridge;
                        firearm.InitialInaccuracy = 0.15f;
                        firearm.EjectShells = true;
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "CSC Azazel SMG-666",
                    DescriptionOverride = "Forged in the shadowed halls of the Cult of Seven Cyberprinces, this unholy submachine gun unleashes three 4.5mm rounds imbued with Cybersatanic energy, leaving destruction and despair in its wake.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A17.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A17s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A17g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A17c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A17.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();
Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A17ca.png");          
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A17.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 3;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.62f, 0.03f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A17a.wav"),
                ModAPI.LoadSound("Sounds/A17b.wav"),
                ModAPI.LoadSound("Sounds/A17c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("5.56x45mm");
                        customCartridge.name = "4,5mm";
                        customCartridge.Damage = 25f;
                        customCartridge.Recoil = 0.10f;
                        customCartridge.ImpactForce = 0.25f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
                        firearm.InitialInaccuracy = 0.06f;
                        firearm.casingPosition = new Vector2(-0.25f, 0.10f);
        }
    }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
        NameOverride = "CSC Hellbreath Napalm Tank", 
        NameToOrderByOverride = "A1", 
        DescriptionOverride = "To fuel the Hellbreath Mask with Napalm C-7.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W37.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W37.png");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/W37g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 1f;
Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 1f;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.01f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.01f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.01f;
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Flamethrower"),
        NameOverride = "CSC Hellbreath Mask", 
        NameToOrderByOverride = "A1",
        DescriptionOverride = "The Cult of Seven Cyberprinces brings you the pinnacle of sinful engineering: the Hellbreath Mask. A blasphemous fusion of cybernetic precision and demonic fury, this mask doesn’t just cover your face, it turns it into a goddamn flamethrower.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A26.png"),
        AfterSpawn = (Instance) => 
        {

Instance.GetComponent<FlamethrowerBehaviour>().Muzzle.transform.localPosition = new Vector3(0.5f, -0.15f, 0f);
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A26.png");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A26g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.01f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.01f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.01f;
        Instance.FixColliders(); 
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Blaster"),
        NameOverride = "CSC Hellcaster-77", 
        NameToOrderByOverride = "A1",
        DescriptionOverride = "A weapon forged in the pits of sin itself. The Hellcaster-77 is a automatic laser cannon designed to scorch everything in its path. Your trigger is designed for both shoulder and hip use.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A27.png"),
        AfterSpawn = (Instance) => 
        {        
                        ModAPI.KeepExtraObjects();
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A27.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
        Instance.FixColliders(); 
Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A27.png");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A27g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
Instance.GetComponent<BlasterBehaviour>().Interval = 0.075f;
Instance.GetComponent<BlasterBehaviour>().Automatic = true;
Instance.GetComponent<BlasterBehaviour>().barrelPosition = new Vector2(0.97f, 0.11f);
                        foreach (Transform child in Instance.transform)
                            if (child.name.Contains("light"))
                                GameObject.Destroy(child.gameObject);
Instance.GetComponent<BlasterboltBehaviour>().damage = 80f;
      }
   }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "FARMA CO. FAPAR-76",
                    DescriptionOverride = "Fully Automatic Precision Assault Rifle. Master of all terrains, this 7.62mm assault rifle combines resilience with cutting-edge lethality.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A28.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");

                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A28s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A28c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A28g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A28.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A28.png"),
                  ModAPI.LoadSprite("Sprites/A28e.png"),
              };
                        Instance.FixColliders();      

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A28.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.67f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A28a.wav"),
                ModAPI.LoadSound("Sounds/A28b.wav"),
                ModAPI.LoadSound("Sounds/A28c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = "7.62";
                        customCartridge.Damage = 45f;
                        customCartridge.Recoil = 0.85f;
                        customCartridge.ImpactForce = 0.90f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(0.12f, 0.05f);
            	        firearm.AutomaticFireInterval = 0.08f;
                        firearm.Automatic = true;
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "FARMA CO. CLEIDE Mk1",
                    DescriptionOverride = "Clinical Lethal Enhanced Individual Defense Equipment. A compact .45 caseless pistol, that is brutally efficient, the CLEIDE Mk1 is your best friend in a firefight and your worst enemy’s last mistake.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A29.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A29s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A29.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A29c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A29g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A29.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.32f, 0.07f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A29a.wav"),
                ModAPI.LoadSound("Sounds/A29b.wav"),
                ModAPI.LoadSound("Sounds/A29c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = ".45 caseless";
                        customCartridge.Damage = 40f;
                        customCartridge.Recoil = 1.2f;
                        customCartridge.ImpactForce = 1f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = false;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "FARMA CO. GOZADA F12-GO60",
                    DescriptionOverride = "Gauss-Operated Zero-Air Discharge Armament.This 12-gauge gauss shotgun fires slugs at railgun speeds, turning close-quarters combat into a carnival of carnage.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A30.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A30s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A30.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A30.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 8;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.15f, 0.02f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.71f, 0.07f);
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            ModAPI.CreateParticleEffect("Spark", Instance.GetComponent<CanShoot>().BarrelPosition);
                        };
Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A30ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A30c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A30g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A30.mp3"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = "12g";
                        customCartridge.Damage = 92.0f;
                        customCartridge.Recoil = 0.2f;
                        customCartridge.ImpactForce = 0.50f;
                        firearm.Cartridge = customCartridge;
                        firearm.InitialInaccuracy = 0.10f;
                        firearm.EjectShells = true;
            
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "FARMA CO. CAVALO Mk2",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "Critical Anti-Vital Long-Range Ordinance. Turns enemies into fertilizer from a mile away. Semi-auto .50 for when overkill just isn't enough.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A31.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A31s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A31g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A31c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";


                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A31.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A31.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 2;

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A31ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} 
Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A31.png"),
                  ModAPI.LoadSprite("Sprites/A31e.png"),
              };
                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.09f, 0.02f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".50";
                        customCartridge.Damage = 225f;
                        customCartridge.Recoil = 2f;
                        customCartridge.ImpactForce = 4f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.42f, 0.02f);
                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A31a.mp3"),
                            ModAPI.LoadSound("Sounds/A31b.mp3"),
                                };
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "FARMA CO. RECORDE M5-D14L",
                    DescriptionOverride = "Rapid Engagement Caseless Operations Recoil Dampening Equipment. A 10mm caseless handgun built for unmatched efficiency and precision. The RECORDE features advanced recoil suppression and a self-cleaning mechanism. Ideal for field medics and high-stakes operatives, it’s a perfect blend of lethality and utility.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A59.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A59s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A59g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A59.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A59.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.25f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A1a.wav"),
                ModAPI.LoadSound("Sounds/A1b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "10mm";
                        customCartridge.Damage = 28f;
                        customCartridge.Recoil = 0.65f;
                        customCartridge.ImpactForce = 1.10f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = false;
            
        }
    }
);   
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "FARMA CO. DALVA Mk1",
                    DescriptionOverride = "Distributed Advanced Lightweight Versatile Armament. Favored by elite operatives and FARMA Team squads, it delivers clean, efficient lethality—a perfect balance between technological refinement and battlefield brutality. When diplomacy fails, DALVA ensures no one gets up to argue.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A33.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A33s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A33g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A33c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A33.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();     
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A33.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.36f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A33a.wav"),
                ModAPI.LoadSound("Sounds/A33b.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = "10mm";
                        customCartridge.Damage = 20f;
                        customCartridge.Recoil = 0.25f;
                        customCartridge.ImpactForce = 0.25f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.08f;
                        firearm.Automatic = true;
                        firearm.casingPosition = new Vector2(0.10f, 0.02f);
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Jedinica Kobre-45",
                    DescriptionOverride = "Small, deadly, and packs a punch. A .45 caliber round to finish it quick. Easy to conceal, brutal when it counts.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A41.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A41s.png");

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A41g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A41.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A41.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.29f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A41.mp3"),
            };


                        Cartridge customCartridge = ModAPI.FindCartridge("30-06");
                        customCartridge.name = ".45 AP";
                        customCartridge.Damage = 28f;
                        customCartridge.Recoil = 1.1f;
                        customCartridge.ImpactForce = 0.80f;
                        firearm.Cartridge = customCartridge;

            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("Pistol"),
                    NameOverride = "Jedinica Nocni Mac",
                    DescriptionOverride = "This lightweight SMG chambered in .45 ACP delivers a blistering rate of fire, perfect for shredding through close-quarters combat. Designed for maximum efficiency and minimal recoil, it’s a favorite for those who prefer to get up close and personal.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A42.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A42s.png");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A42c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A42g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A42.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A42.png"),
                  ModAPI.LoadSprite("Sprites/A42e.png"),
              };
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A42.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.11f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.49f, 0.08f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A38a.mp3"),
                ModAPI.LoadSound("Sounds/A38b.mp3"),
                ModAPI.LoadSound("Sounds/A38c.mp3"),
            };



                        Cartridge customCartridge = ModAPI.FindCartridge("5.56x45mm");
                        customCartridge.name = ".45";
                        customCartridge.Damage = 25f;
                        customCartridge.Recoil = 0.25f;
                        customCartridge.ImpactForce = 0.50f;
                        firearm.Cartridge = customCartridge;
	                firearm.AutomaticFireInterval = 0.07f;
                        firearm.Automatic = true;
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Jedinica Cekic-98",
                    DescriptionOverride = "Mesara lore says it's 'the only tool you need to fix any problem', whether it's an enemy combatant or an entire village with the wrong opinions.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A43.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A43s.png");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A43c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A43g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A43.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A43.png"),
                  ModAPI.LoadSprite("Sprites/A43e.png"),
                  ModAPI.LoadSprite("Sprites/A43eb.png"),
                  ModAPI.LoadSprite("Sprites/A43eba.png"),
              };
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A43.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.09f, 0.08f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.86f, 0.13f);

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A43a.mp3"),

            };
                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = "7.62";
                        customCartridge.Damage = 52f;
                        customCartridge.Recoil = 0.95f;
                        customCartridge.ImpactForce = 1f;
                        firearm.Cartridge = customCartridge;
            	        firearm.AutomaticFireInterval = 0.09f;
                        firearm.Automatic = true;
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Jedinica Tvrdava-12",
                    DescriptionOverride = "Devastating spread, reliable in urban warfare.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A44.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A44s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A44.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A44.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 10;
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(0.06f, 0.02f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.75f, 0.07f);
Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A13ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A44c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A44.mp3"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("38 Special");
                        customCartridge.name = "12g";
                        customCartridge.Damage = 35.0f;
                        customCartridge.Recoil = 0.05f;
                        customCartridge.ImpactForce = 0.25f;
                        firearm.Cartridge = customCartridge;
                        firearm.InitialInaccuracy = 0.10f;
                        firearm.EjectShells = true;
            
        }
    }
);
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Jedinica Grom-7",
                    DescriptionOverride = "Designed with a lightweight frame but an unyielding steel core, it’s brutal in both portability and devastation. This beast spits 5.56 rounds like a firestorm, shredding flesh, concrete, and hope in a relentless cascade.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A45.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A45s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A45.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}

                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A45.png");
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.28f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(0.92f, 0.09f);

var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A45h.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A45c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A45g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A45k.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A45.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A45b.png");

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A17a.wav"),
                ModAPI.LoadSound("Sounds/A17b.wav"),
                ModAPI.LoadSound("Sounds/A17c.wav"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("5.56x45mm");
                        customCartridge.name = "5.56mm";
                        customCartridge.Damage = 75.0f;
                        customCartridge.Recoil = 0.5f;
                        customCartridge.ImpactForce = 0.75f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = true;
            	        firearm.AutomaticFireInterval = 0.10f;
                        firearm.Automatic = true;
        }
    }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Jedinica Vuk-9",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "The Vuk-9 is the ultimate predator on the battlefield, engineered for long-range destruction with pinpoint accuracy. Firing high-velocity tungsten-core .308 armor-piercing rounds, this sniper rifle tears through helmets, body armor, and the unlucky bastards inside them with ease.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A46.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A46s.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A46c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A46g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A46.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        Instance.FixColliders();             
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A46.png");
                        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 1;
Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture = ModAPI.LoadTexture("Sprites/A46ca.png");

Instance.GetComponentInChildren<ParticleSystemRenderer>().material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                    Instance.transform.GetChild(2).localScale = new Vector3(0.4f, 0.4f, 0.4f);
                        Instance.FixColliders();
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.17f, 0.035f);
                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        Cartridge customCartridge = ModAPI.FindCartridge("50 BMG");
                        customCartridge.name = ".308 AP";
                        customCartridge.Damage = 200f;
                        customCartridge.Recoil = 1f;
                        customCartridge.ImpactForce = 6f;
                        firearm.Cartridge = customCartridge;
                        firearm.casingPosition = new Vector2(-0.59f, 0.02f);
                        firearm.AutomaticFireInterval = 0.091f;

                        firearm.ShotSounds = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/A46.mp3"),
                        };
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = "Jedinica Zmaj-40",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "A grenade launcher built for obliteration. Firing 40mm explosive rounds with a thunderous roar, it reduces barricades, vehicles, and anything unlucky enough to stand in its path to smoldering rubble.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A47.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A47.png");
                        Instance.FixColliders();
                        var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A47o.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/A47g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("40mm");
                        Instance.GetComponent<ProjectileLauncherBehaviour>().RemoveLaunchedObjectsWithMe = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().projectileLaunchStrength = 1.75f;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().IsAutomatic = true;
                        Instance.GetComponent<ProjectileLauncherBehaviour>().AutomaticInterval = 0.24f;
                        Instance.AddComponent<BoxCollider2D>();
                        Instance.GetComponent<PhysicalBehaviour>().colliders = Instance.GetComponentsInChildren<Collider2D>();
                        Instance.GetComponent<ProjectileLauncherBehaviour>().barrelPosition = new Vector2(1.00f, 0.045f);
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/A47.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/A47.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/A47c.png");
        }
    }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
                    NameOverride = "40mm",
                    NameToOrderByOverride = "A1",
                    DescriptionOverride = "40mm. Very Explosive. Boom, boom, boom and boom!",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A47k.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A47k.png");
                        Instance.FixColliders();
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 0f;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 5;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 25f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 100f;
                        Instance.GetComponent<ExplosiveBehaviour>().DestroyOnExplode = true;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 4f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 3f;
                    }
                }
            );
ModAPI.Register(
				new Modification()
				{
                    OriginalItem = ModAPI.FindSpawnable("M1 Garand"),
                    NameOverride = "Jedinica Oluja-42",
                    DescriptionOverride = "The Jedinica took the legendary MG-42—already infamous for its blistering rate of fire—and made it even deadlier. Redesigned for modern infantry, this beast spits out 7.92x57mm rounds with mechanical fury, shredding anything in its path like a meat grinder.",
                    NameToOrderByOverride = "A1",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/A48.png"),
                    AfterSpawn = (Instance) =>
                    {
                        ModAPI.KeepExtraObjects();

                        var GunSlide = Instance.transform.Find("Slide");
                        GunSlide.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A48s.png");

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Colliders/A48.png", 10f);
                        foreach (var c in Instance.GetComponents<Collider2D>())
                        {
                            GameObject.Destroy(c);
						}
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/A48.png"),
                  ModAPI.LoadSprite("Sprites/A48e.png"),
                  ModAPI.LoadSprite("Sprites/A48eb.png"),
                  ModAPI.LoadSprite("Sprites/A48eba.png"),
              };
                        Instance.FixColliders();             

                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/A48.png");
                        Instance.GetComponent<FirearmBehaviour>().casingPosition = new Vector2(-0.28f, 0.10f);
                        Instance.GetComponent<FirearmBehaviour>().barrelPosition = new Vector2(1.07f, 0.01f);

var arObject = new GameObject("cover2"); 
                        arObject.transform.SetParent(Instance.transform);
                        arObject.transform.localPosition = new Vector3(0f, 0f);
                        arObject.transform.localScale = new Vector3(1f, 1f);
                        arObject.transform.rotation = Instance.transform.rotation;
                        var raSprite = 
arObject.AddComponent<SpriteRenderer>();
raSprite.sprite = ModAPI.LoadSprite("Sprites/A48h.png");
                        raSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        raSprite.sortingLayerName = "Background";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/A48c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";

                        var firearm = Instance.GetComponent<FirearmBehaviour>();

                        firearm.ShotSounds = new AudioClip[]
            {
                ModAPI.LoadSound("Sounds/A48.mp3"),
            };

                        Cartridge customCartridge = ModAPI.FindCartridge("7.62x51mm");
                        customCartridge.name = "7,92x57mm";
                        customCartridge.Damage = 100f;
                        customCartridge.Recoil = 0.5f;
                        customCartridge.ImpactForce = 2f;
                        firearm.Cartridge = customCartridge;
                        firearm.EjectShells = true;
            	        firearm.AutomaticFireInterval = 0.05f;
                        firearm.Automatic = true;
        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'We clear the streets. Filth like you has no place here.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/N1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);


        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'A perfect world has no room for weaklings like you.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/N2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'The Reich of the future doesn’t tolerate insects!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N3.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/N3.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion 4",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'You think your upgrades make you tough? They just make you a better corpse.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N4.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/N4.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion 5",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Cyber or not, we were born superior!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N5.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/N5.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion Occultist 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Your soul’s already in the gutter, and I’m just here to drag it down deeper.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N13.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/N13.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion Occultist 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Chernobog demands blood, and I shall deliver it, drop by drop, until the world is cleansed.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N12.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/N12.png");
                        var flesh = ModAPI.LoadTexture("Sprites/N12f.png");
                        var bone = ModAPI.LoadTexture("Sprites/N12b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 
var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 


                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
            } 
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.ImpactPainMultiplier += 0.01f;
                            body.Health *= 25f;
                            body.InitialHealth *= 25f;
                            body.RegenerationSpeed += 0f;
                            body.ImpactPainMultiplier += 1f;
                            body.IsLethalToBreak = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion 6",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'This city belongs to the strong and the pure. The rest can crawl back to the dirt.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N9.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/N9.png");
                        var flesh = ModAPI.LoadTexture("Sprites/N9f.png");
                        var bone = ModAPI.LoadTexture("Sprites/N9b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 
var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 


                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
            } 
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.RegenerationSpeed += 0f;
                            body.ImpactPainMultiplier += 1f;
                            body.IsLethalToBreak = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion 7",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Your screams are music to my ears. Too bad you won’t last long enough to make it a symphony.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N10.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/N10.png");
                        var flesh = ModAPI.LoadTexture("Sprites/N10f.png");
                        var bone = ModAPI.LoadTexture("Sprites/N10b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
            } 
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;

                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion Cyborg 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Die like the inferior scum you are!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N6.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/N6.png");
                        var flesh = ModAPI.LoadTexture("Sprites/N6f.png");
                        var bone = ModAPI.LoadTexture("Sprites/N6b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/N6g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  


                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);

foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;
                        }
                      }
                }
            );

ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion Cyborg 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Superior genes, superior machines. You don’t stand a chance!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N7.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/N7.png");
                        var flesh = ModAPI.LoadTexture("Sprites/N7f.png");
                        var bone = ModAPI.LoadTexture("Sprites/N7b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);



   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/N7g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;

                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 2f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Neochrome Legion Cyborg 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Cybernetics don’t just make us stronger, they make us divine.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N8.png"),
                    AfterSpawn = (Instance) =>
        {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/N8.png");
                        var flesh = ModAPI.LoadTexture("Sprites/N8f.png");
                        var bone = ModAPI.LoadTexture("Sprites/N8b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);



   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/N8g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
           ModAPI.Register(
            new Modification()
            {
            OriginalItem = ModAPI.FindSpawnable("Human"),
            NameOverride = "Neochrome Legion Cyborg Shinobi",
            NameToOrderByOverride = "A2",
            DescriptionOverride = "'You exist for one purpose: to be erased by me.'",
            CategoryOverride = ModAPI.FindCategory("Blitz"),
            ThumbnailOverride = ModAPI.LoadSprite("Thumbs/N11.png"),
            AfterSpawn = (Instance) =>
            {
                       var skin = ModAPI.LoadTexture("Sprites/N11.png");
                        var flesh = ModAPI.LoadTexture("Sprites/N11f.png");
                        var bone = ModAPI.LoadTexture("Sprites/N11b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone, 1);

                var arm1 = Instance.transform.Find("FrontLeg").Find("FootFront");
                var arm2 = Instance.transform.Find("BackLeg").Find("Foot");
                var phys1 = arm1.GetComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Metal");

Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/N11g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top";

var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 2f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.35f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsAndroid = true;
                        }
                prop.Sharp = true;
                prop.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.down, 0f, 0.55f, false, true),
                       };
                phys1.Properties = prop;
                var phys2 = arm2.GetComponent<PhysicalBehaviour>();
                phys2.Properties = prop;
          }
      }
  );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Fascists bleed the same as the rich. Let’s make sure they never forget who’s in control!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Freedom comes with a price, and it’s paid in blood. Who’s ready to fight for it?'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C2.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'We're the future of this world!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C3.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective 4",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'You think you're safe in your towers? You think your walls will protect you? They won't!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C4.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C4.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective 5",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'If the state won’t fall, we’ll make it fall.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C5.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/C5.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective Elite 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Fascists, Capitalists... all the same. Fat pigs waiting for slaughter. And I’m the butcher.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C12.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C12.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective Elite 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'I'm doing the world a favor by tearing you apart. Consider this your final lesson in class warfare up close and personal, comrade.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C13.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C13.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective 6",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'We’ll burn their flags and their ideals. The revolution will rise from their ashes!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C6.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/C6.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C6f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C6b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 
var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
            } 
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective 7",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'You think this is over? I'll drag you to hell with me, you fascist pig!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C7.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/C7.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C7f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C7b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            } 
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective Cyborg 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Flesh is weak, but my thoughts are pure, unlike the capitalist filth you worship.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C8.png"),
                    AfterSpawn = (Instance) =>
        {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/C8.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C8f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C8b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/C8g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective Cyborg 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'While you’re stuck in your petty human weaknesses, I’ve evolved. Join us, or be crushed by your own outdated beliefs.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C9.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/C9.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C9f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C9b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);



   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/C9g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective Cyborg 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'They call me a machine, but I’m more human than you’ll ever be, you fascist piece of trash.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C10.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/C10.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C10f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C10b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);



   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/C10g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Black Dawn Collective Cyborg Ex-KGB",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'I do not sleep, I do not stop, and I do not miss. Your name is next on my list for the glory of the people.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/C11.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/C11.png");
                        var flesh = ModAPI.LoadTexture("Sprites/C11f.png");
                        var bone = ModAPI.LoadTexture("Sprites/C11b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);



   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/C11g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 



                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.35f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsAndroid = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "FARMA Team 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Dead or alive, FARMA CO. still bills you.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/F1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/F1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "FARMA Team 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Rioters? Just call them organ donors.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/F2.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/F2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);



        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "FARMA Team 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Ah, look at this chaos! Riots mean wounds, and wounds mean business!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/F5.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/F5.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);
        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "FARMA Team 4",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Are you kidding me? I’m supposed to save lives, not keep mowing down these damn thugs and psycho cyborgs! Every goddamn day, it’s more blood, more bodies, and less healing!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/F6.png"),
                    AfterSpawn = (Instance) =>
                    {

                        var skin = ModAPI.LoadTexture("Sprites/F6.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);
        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "FARMA Team 5",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'If saving your life means ending theirs, so be it.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/F3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/F3.png");
                        var flesh = ModAPI.LoadTexture("Sprites/F3f.png");
                        var bone = ModAPI.LoadTexture("Sprites/F3b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 
   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/F3g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top";

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
            } 
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "FARMA Team Cyborg",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Breathe, damn it! I’ll fight death itself if I have to!'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/F4.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/F4.png");
                        var flesh = ModAPI.LoadTexture("Sprites/F4f.png");
                        var bone = ModAPI.LoadTexture("Sprites/F4b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/F4g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 
var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Mesara 1",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Мислиш да си сигуран? Покажем ти шта стварни терор значи.' / 'You think you're safe? Let me show you what real terror feels like.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/D1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Mesara 2",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Крв ће текти као реке, и купаћу се у њој. / The blood will flow like rivers, and I will bathe in it.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D2.png"),
                    AfterSpawn = (Instance) =>
                    {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
                        var skin = ModAPI.LoadTexture("Sprites/D2.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Mesara 3",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Знаш, убио сам много људи који су молили за милост. Шта мислиш, шта тебе чини другачијим? / You know, I've killed many men who begged for mercy. What makes you think you're different?'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D3.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/D3.png");
                        var flesh = ModAPI.LoadTexture("Sprites/D3f.png");
                        var bone = ModAPI.LoadTexture("Sprites/D3b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  
                        var PersonBehaviourComponent = Instance.GetComponent<PersonBehaviour>();
 
                        PersonBehaviourComponent.SetBodyTextures(skin, flesh, bone, 1);

                        PersonBehaviourComponent.SetBruiseColor(226, 219, 196); 
                        PersonBehaviourComponent.SetSecondBruiseColor(211, 202, 171); 
                        PersonBehaviourComponent.SetThirdBruiseColor(196, 186, 151); 
                        PersonBehaviourComponent.SetRottenColour(171, 159, 119); 
                        PersonBehaviourComponent.SetBloodColour(240, 240, 230); 
                        
                        DecalDescriptor DecalDescriptor1 = ScriptableObject.CreateInstance<DecalDescriptor>();
 
                        foreach (LimbBehaviour Limb in PersonBehaviourComponent.Limbs)
                        {
                            DecalDescriptor1.Sprites = Limb.BloodDecal.Sprites;
                            DecalDescriptor1.IgnoreRadius = Limb.BloodDecal.IgnoreRadius;
                            DecalDescriptor1.Color = new Color(synthblood.RedColorValue, synthblood.GreenColorValue, synthblood.BlueColorValue, synthblood.TransparencyValue);
                            Limb.BloodDecal = DecalDescriptor1;
                            Limb.BloodLiquidType = "synthblood";
                            Limb.CirculationBehaviour.Drain(Limb.CirculationBehaviour.Limits.y);
                            double num = (double)Limb.CirculationBehaviour.AddLiquid(Liquid.GetLiquid("synthblood"), Limb.CirculationBehaviour.Limits.y);
            } 
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Gorse");
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Mesara 4",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Ovo je смртна јединица, пићкин син. Ne ostavljamo prezivele. / This is the death squad, motherfucker. We don’t leave survivors.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D4.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/D4.png");
                        var flesh = ModAPI.LoadTexture("Sprites/D4f.png");
                        var bone = ModAPI.LoadTexture("Sprites/D4b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone); 
   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/D4g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top";

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  
                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 1f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Mesara Exo Soldier",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Ово одело је моја кожа сада. Одсекао сам своје ноге да га носим. Одсекаћу тебе следећег.' / 'This suit is my skin now. I cut off my feets to wear it. I'll cut you off next.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D6.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var person = Instance.GetComponent<PersonBehaviour>();
                        var skin = ModAPI.LoadTexture("Sprites/D6.png");    
                        var meat = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");                 
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, meat, bone, 1);
                        foreach (var body in person.Limbs)
                        {
                            Instance.transform.Find("BackLeg").Find("Foot").gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                            Instance.transform.Find("FrontLeg").Find("FootFront").gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();                
       }
        }
    }
);                
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Mesara Cyborg",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Вриштиш као мала девојчица. Жалосно. / You scream like a little girl. Pathetic.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/D5.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/D5.png");
                        var flesh = ModAPI.LoadTexture("Sprites/D5f.png");
                        var bone = ModAPI.LoadTexture("Sprites/D5b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);



   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/D5g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 



                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 15f;
                            body.IsLethalToBreak = true;
                            body.IsAndroid = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Biker",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'You're dead meat...'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/P1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/P1.png");
                        var flesh = ModAPI.LoadTexture("0f_flesh.png");
                        var bone = ModAPI.LoadTexture("0f_bone.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 0f);

        }
    }
);
           ModAPI.Register(
            new Modification()
            {
            OriginalItem = ModAPI.FindSpawnable("Human"),
            NameOverride = "Milena 'Psycho Maid' Drazic (Normal)",
            NameToOrderByOverride = "A2",
            DescriptionOverride = "'If there's anything you need, just say the word. I'm here to make your life easier!'",
            CategoryOverride = ModAPI.FindCategory("Blitz"),
            ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M1e.png"),
            AfterSpawn = (Instance) =>
            {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
            var m1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var m1Object = new GameObject("a1");
            m1Object.transform.SetParent(m1);
            m1Object.transform.localPosition = new Vector3(0f, 0f);
            m1Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m1Object.transform.localScale = new Vector3(1f, 1f);
            var m1Sprite = m1Object.AddComponent<SpriteRenderer>();
            m1Sprite.sprite = ModAPI.LoadSprite("Sprites/M1t.png");
            m1Sprite.sortingLayerName = "Foreground";
            m1Sprite.sortingOrder += 1;    
            var m2 = Instance.transform.Find("BackArm").Find("UpperArm");
            var m2Object = new GameObject("a2");
            m2Object.transform.SetParent(m2);
            m2Object.transform.localPosition = new Vector3(0f, 0f);
            m2Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m2Object.transform.localScale = new Vector3(1f, 1f);
            var m2Sprite = m2Object.AddComponent<SpriteRenderer>();
            m2Sprite.sprite = ModAPI.LoadSprite("Sprites/M1t.png");
            m2Sprite.sortingLayerName = "Background";
            m2Sprite.sortingOrder -= 1;
            var m3 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var m3Object = new GameObject("a3");
            m3Object.transform.SetParent(m3);
            m3Object.transform.localPosition = new Vector3(0f, 0f);
            m3Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m3Object.transform.localScale = new Vector3(1f, 1f);
            var m3Sprite = m3Object.AddComponent<SpriteRenderer>();
            m3Sprite.sprite = ModAPI.LoadSprite("Sprites/M2t.png");
            m3Sprite.sortingLayerName = "Foreground";
            m3Sprite.sortingOrder += 2;    
            var m4 = Instance.transform.Find("BackArm").Find("LowerArm");
            var m4Object = new GameObject("a4");
            m4Object.transform.SetParent(m4);
            m4Object.transform.localPosition = new Vector3(0f, 0f);
            m4Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m4Object.transform.localScale = new Vector3(1f, 1f);
            var m4Sprite = m4Object.AddComponent<SpriteRenderer>();
            m4Sprite.sprite = ModAPI.LoadSprite("Sprites/M2t.png");
            m4Sprite.sortingLayerName = "Background";
            m4Sprite.sortingOrder += 1;
            var m5 = Instance.transform.Find("FrontLeg").Find("UpperLegFront");
            var m5Object = new GameObject("a5");
            m5Object.transform.SetParent(m5);
            m5Object.transform.localPosition = new Vector3(0f, 0f);
            m5Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m5Object.transform.localScale = new Vector3(1f, 1f);
            var m5Sprite = m5Object.AddComponent<SpriteRenderer>();
            m5Sprite.sprite = ModAPI.LoadSprite("Sprites/M3t.png");
            m5Sprite.sortingLayerName = "Foreground";
            m5Sprite.sortingOrder += 1;    
            var m6 = Instance.transform.Find("BackLeg").Find("UpperLeg");
            var m6Object = new GameObject("a6");
            m6Object.transform.SetParent(m6);
            m6Object.transform.localPosition = new Vector3(0f, 0f);
            m6Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m6Object.transform.localScale = new Vector3(1f, 1f);
            var m6Sprite = m6Object.AddComponent<SpriteRenderer>();
            m6Sprite.sprite = ModAPI.LoadSprite("Sprites/M3t.png");
            m6Sprite.sortingLayerName = "Background";
            m6Sprite.sortingOrder += 1;   
            var m7 = Instance.transform.Find("Head");
            var m7Object = new GameObject("a7");
            m7Object.transform.SetParent(m7);
            m7Object.transform.localPosition = new Vector3(0f, 0f);
            m7Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m7Object.transform.localScale = new Vector3(1f, 1f);
            var m7Sprite = m7Object.AddComponent<SpriteRenderer>();
            m7Sprite.sprite = ModAPI.LoadSprite("Sprites/M4t.png");
            m7Sprite.sortingLayerName = "Foreground";
            m7Sprite.sortingOrder = 1;
  
                       var skin = ModAPI.LoadTexture("Sprites/M1e.png");
                        var flesh = ModAPI.LoadTexture("Sprites/M1f.png");
                        var bone = ModAPI.LoadTexture("Sprites/M1b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone, 1);
var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  
var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
                            body.BaseStrength += 2f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ShotDamageMultiplier += 1f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsZombie = true;
                        }
          }
      }
  );
           ModAPI.Register(
            new Modification()
            {
            OriginalItem = ModAPI.FindSpawnable("Human"),
            NameOverride = "Milena 'Psycho Maid' Drazic (Mad)",
            NameToOrderByOverride = "A2",
            DescriptionOverride = "'Relax. This won't take long. A maid’s duty is to be EFFICIENT!'",
            CategoryOverride = ModAPI.FindCategory("Blitz"),
            ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M1.png"),
            AfterSpawn = (Instance) =>
            {
        var t1 = Instance.transform.Find("Body").Find("LowerBody");
        var t2 = Instance.transform.Find("Body").Find("MiddleBody");
        t1.transform.localScale = new Vector3(0.932061f, 1f);
        t2.transform.localScale = new Vector3(0.7867955f, 0.8994848f);
            var m1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var m1Object = new GameObject("a1");
            m1Object.transform.SetParent(m1);
            m1Object.transform.localPosition = new Vector3(0f, 0f);
            m1Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m1Object.transform.localScale = new Vector3(1f, 1f);
            var m1Sprite = m1Object.AddComponent<SpriteRenderer>();
            m1Sprite.sprite = ModAPI.LoadSprite("Sprites/M1tb.png");
            m1Sprite.sortingLayerName = "Foreground";
            m1Sprite.sortingOrder += 1;    
            var m2 = Instance.transform.Find("BackArm").Find("UpperArm");
            var m2Object = new GameObject("a2");
            m2Object.transform.SetParent(m2);
            m2Object.transform.localPosition = new Vector3(0f, 0f);
            m2Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m2Object.transform.localScale = new Vector3(1f, 1f);
            var m2Sprite = m2Object.AddComponent<SpriteRenderer>();
            m2Sprite.sprite = ModAPI.LoadSprite("Sprites/M1tb.png");
            m2Sprite.sortingLayerName = "Background";
            m2Sprite.sortingOrder -= 1;
            var m3 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var m3Object = new GameObject("a3");
            m3Object.transform.SetParent(m3);
            m3Object.transform.localPosition = new Vector3(0f, 0f);
            m3Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m3Object.transform.localScale = new Vector3(1f, 1f);
            var m3Sprite = m3Object.AddComponent<SpriteRenderer>();
            m3Sprite.sprite = ModAPI.LoadSprite("Sprites/M2tb.png");
            m3Sprite.sortingLayerName = "Foreground";
            m3Sprite.sortingOrder += 2;    
            var m4 = Instance.transform.Find("BackArm").Find("LowerArm");
            var m4Object = new GameObject("a4");
            m4Object.transform.SetParent(m4);
            m4Object.transform.localPosition = new Vector3(0f, 0f);
            m4Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m4Object.transform.localScale = new Vector3(1f, 1f);
            var m4Sprite = m4Object.AddComponent<SpriteRenderer>();
            m4Sprite.sprite = ModAPI.LoadSprite("Sprites/M2tb.png");
            m4Sprite.sortingLayerName = "Background";
            m4Sprite.sortingOrder += 1;
            var m5 = Instance.transform.Find("FrontLeg").Find("UpperLegFront");
            var m5Object = new GameObject("a5");
            m5Object.transform.SetParent(m5);
            m5Object.transform.localPosition = new Vector3(0f, 0f);
            m5Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m5Object.transform.localScale = new Vector3(1f, 1f);
            var m5Sprite = m5Object.AddComponent<SpriteRenderer>();
            m5Sprite.sprite = ModAPI.LoadSprite("Sprites/M3t.png");
            m5Sprite.sortingLayerName = "Foreground";
            m5Sprite.sortingOrder += 1;    
            var m6 = Instance.transform.Find("BackLeg").Find("UpperLeg");
            var m6Object = new GameObject("a6");
            m6Object.transform.SetParent(m6);
            m6Object.transform.localPosition = new Vector3(0f, 0f);
            m6Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m6Object.transform.localScale = new Vector3(1f, 1f);
            var m6Sprite = m6Object.AddComponent<SpriteRenderer>();
            m6Sprite.sprite = ModAPI.LoadSprite("Sprites/M3t.png");
            m6Sprite.sortingLayerName = "Background";
            m6Sprite.sortingOrder += 1;
            var m7 = Instance.transform.Find("Head");
            var m7Object = new GameObject("a7");
            m7Object.transform.SetParent(m7);
            m7Object.transform.localPosition = new Vector3(0f, 0f);
            m7Object.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            m7Object.transform.localScale = new Vector3(1f, 1f);
            var m7Sprite = m7Object.AddComponent<SpriteRenderer>();
            m7Sprite.sprite = ModAPI.LoadSprite("Sprites/M4t.png");
            m7Sprite.sortingLayerName = "Foreground";
            m7Sprite.sortingOrder = 1;
                       var skin = ModAPI.LoadTexture("Sprites/M1.png");
                        var flesh = ModAPI.LoadTexture("Sprites/M1f.png");
                        var bone = ModAPI.LoadTexture("Sprites/M1b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone, 1);
                var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
                var arm3 = Instance.transform.Find("Head");
                var phys1 = arm1.GetComponent<PhysicalBehaviour>();
                var phys3 = arm3.GetComponent<PhysicalBehaviour>();
                var prop = ModAPI.FindPhysicalProperties("Metal");
                var prop3 = ModAPI.FindPhysicalProperties("Metal");

Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/M1g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top";

var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.35f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.35f;
                            body.BaseStrength += 2f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.ShotDamageMultiplier += 1f;
                            body.IsLethalToBreak = false;
                            body.LungsPunctured = false;
                            body.HasLungs = false;
                            body.IsAndroid = true;
                        }

                prop.Sharp = true;
                prop.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.down, 0f, 0.0f, false, true),
                       };
                prop3.Sharp = true;
                prop3.SharpAxes = new[]
                {
                            new SharpAxis(Vector2.right, 0f, 0.1f, false, true),
                       };
                phys1.Properties = prop;
                var phys2 = arm2.GetComponent<PhysicalBehaviour>();
                phys2.Properties = prop;
                phys3.Properties = prop3;

          }
      }
  );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Árpád 'Einherjar' Kóvacs",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'My enemies do not scream for mercy; they scream because I exist.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM1.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/NM1.png");
                        var flesh = ModAPI.LoadTexture("Sprites/NM1f.png");
                        var bone = ModAPI.LoadTexture("Sprites/NM1b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/NM1g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 1f;
                            body.IsLethalToBreak = false;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Konstantin 'Grozny' Dragunov",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'The USSR is not dead, it only sleeps.'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM1.png"),
                    AfterSpawn = (Instance) =>
        {
                        var skin = ModAPI.LoadTexture("Sprites/CM1.png");
                        var flesh = ModAPI.LoadTexture("Sprites/CM1f.png");
                        var bone = ModAPI.LoadTexture("Sprites/CM1b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);


   Transform child = Instance.transform.GetChild(5);
                             GameObject gameObject1 = new GameObject("eye glow");
                             gameObject1.transform.SetParent(child);
                             gameObject1.transform.localPosition = new Vector3(0.0f, 0.0f);
                             gameObject1.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                             gameObject1.transform.localScale = new Vector3(1f, 1f);
                             SpriteRenderer spriteRenderer1 = gameObject1.AddComponent<SpriteRenderer>();
                             spriteRenderer1.sprite = ModAPI.LoadSprite("Sprites/CM1g.png", 1f, true);
                             spriteRenderer1.gameObject.AddComponent<GlowingEyeBehaviour>();
                             spriteRenderer1.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                             spriteRenderer1.sortingLayerName = "Top"; 

var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

                        var person = Instance.GetComponent<PersonBehaviour>();
                        person.SetBodyTextures(skin, flesh, bone, 1);
foreach (var body in person.Limbs)
                        {
                        body.GetComponent<PhysicalBehaviour>().InitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.11f;
                        body.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.11f;
            body.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
                            body.BaseStrength += 1f;
                            body.ShotDamageMultiplier += 1f;
                            body.IsLethalToBreak = true;
                            body.IsZombie = true;
                        }
            Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                      }
                }
            );
ModAPI.Register(
                new Modification() 
                {
                    OriginalItem = ModAPI.FindSpawnable("Human"),
                    NameOverride = "Veselin 'Brainskull' Markovic",
                    NameToOrderByOverride = "A2",
                    DescriptionOverride = "'Превише бринете. Посао је једноставан: убиј лоше момке, узми паре. Лако, зар не? / You guys worry too much. The job’s simple: kill bad guys, take the cash. Easy, right?'",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM1.png"),
                    AfterSpawn = (Instance) =>
                    {
                        var skin = ModAPI.LoadTexture("Sprites/GM1.png");
                        var flesh = ModAPI.LoadTexture("Sprites/GM1f.png");
                        var bone = ModAPI.LoadTexture("Sprites/GM1b.png");
                        Instance.GetComponent<PersonBehaviour>().SetBodyTextures(skin, flesh, bone);
var head = Instance.transform.Find("Head");
var headPhys = head.GetComponent<PhysicalBehaviour>();
var headProp = ModAPI.FindPhysicalProperties("Human");
headPhys.Properties = headProp;


var rot = Instance.GetComponentsInChildren<SkinMaterialHandler>(true);
            foreach (var r in rot)
            {
                r.ShouldRot = false;
            }  

var person = Instance.GetComponent<PersonBehaviour>();
person.SetBodyTextures(skin, flesh, bone, 1);

foreach (var body in person.Limbs)
{

    if (!body.name.Contains("Head"))
    {
        var phys = body.GetComponent<PhysicalBehaviour>();
        phys.InitialMass = 0.11f;
        phys.TrueInitialMass = 0.11f;
        phys.rigidbody.mass = 0.11f;
        phys.Properties = ModAPI.FindPhysicalProperties("AndroidArmour");
        body.BaseStrength += 1f;
        body.ShotDamageMultiplier += 1f;
        body.IsLethalToBreak = true;
        body.IsZombie = true;
    }
}
                      }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Blonde Hawk", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A mohawk for the modern fascist. Intimidating as a poorly coded propaganda bot.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Aryan Blaze", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A hairstyle so sharp and bright, it could cut through steel and your enemies confidence.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ragnarok Glow", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For those destined to burn bright until the end. Your hair will blaze with the power of the apocalypse.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Aureus Blaze", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Golden like the flames of Valhalla. Only the strongest can carry this fiery aura.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Freya’s Dread", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A gift fit for the goddess herself. Shining as bright as the heart of the sun.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Sunhammer Hawk", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Strike like Thor’s hammer with golden fury. Strong, fierce, and unyielding.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Solar Bald", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For those who dare embrace the sun’s burning fury without the burden of hair.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Odin’s Radiance", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Worthy of a god’s gaze, your hair shines like Odin’s eye—relentless, piercing, eternal.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Golden Valkyrie", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Chosen by the gods to ascend to greatness. Every strand a battle cry, every movement a victory.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Hel Wrath", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A ponytail forged in the fires of the underworld.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Sif's Glory", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A flowing masterpiece of golden strands, as radiant and untouchable as the goddess herself.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Fenrir Tail", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For those who embrace their inner predator.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H22.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H22.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Proletarian Pride", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "No bourgeois styling here. Just raw, unpolished defiance for those who work and fight.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Hammered Edge", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Perfect for smashing expectations and maybe a few windows.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Proletarian Tail", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "No bourgeois styling here.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Anarcho Mane", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Overthrowing the system doesn’t require excess fluff.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Purple Mess", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Messy, wild, and unapologetically loud. Because the revolution isn’t meant to be tidy.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Purple Comrade", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Built for endurance in both riots and revolutions.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Soviet Sweet", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "We the soviet people.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "BolsheVibe", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Messy but meaningful, a fiery statement against monotony and oppression.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Anarchy Bangs", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Ideal for those who live and breathe disruption.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H20.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ancom Hawk", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Perfect for those who think overthrowing capitalism starts with a bad haircut. Revolutionary style? Maybe. Practical? About as much as sharing toothbrushes in the commune.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H21.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Biker Hair", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Perfect for slicing your way through neon-soaked carnage while rocking that mysterious, brooding vibe.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H23.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H23.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Scalpel's Grace", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "This cut embodies the sharp focus of a surgeon and the cold detachment of a reaper.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H24.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Mortal Diagnosis", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "It’s neat, clean, and disturbingly mortal.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H25.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H25.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Clinical Pain", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "No hair out of place, yet it whispers of mortality. A cut as calculated as a doctor’s diagnosis, but twice as unsettling.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H26.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H26.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "The Anatomist", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For those who see beauty in the dissected and the delicate.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H27.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H27.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Suture Flow", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A sleek, layered hairstyle with lengths that cascade down the back like the smooth flow of sterile IV tubing.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H32.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H32.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Hemorrhage Mane", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "The BioLock Coating on each strand ensures that no amount of blood or grime will linger, letting medics stay bold, bloody, and efficient.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H33.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H33.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Bloodline Shred", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A savage style that screams dominance and raw power. Perfect for those who walk over bodies.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H34.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H34.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Rusty Grace", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Simple yet haunting, a style that signifies loyalty.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H35.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H35.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Iron Crown", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "A precise cut that reflects discipline and unyielding authority. Reserved for those who lead.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H36.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H36.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Death Mark", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Sharp and chaotic, this style mirrors the chaos left in the wake of destruction.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H37.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H37.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Bonebreaker Fade", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "The storm of violence is coming.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H38.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H38.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Nightblade Crest", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Dark, sleek, and intimidating. The mark of a killer who strikes from the shadows.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H39.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H39.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Wolf’s Howl", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Rugged and primal, it embodies the untamed ferocity of the Mesara spirit.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H40.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H40.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neat Milena Hair ", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Born amidst the chaos of the Balkan wars, Milena was forged in blood and survival. As a child, she became a soldier in the hands of Serbian paramilitaries, mastering weapons and hand-to-hand combat. Yet, the horrors and betrayal of war drove her to desert the army, seeking refuge from the torment.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H28.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H28.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Bloody Milena Hair ", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "In Poland, she found solace with a kind noble family who took her in from the streets. For the first time, Milena tasted peace and belonging. But when the Black Dawn Collective unleashed carnage upon her newfound home, her world was shattered.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H29.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H29.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Milena Clean Skirt", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Brutally wounded and left for dead, her latent military augmentations activated, repairing her broken body into a weapon of destruction.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M2.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/M2.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Milena Ripped Skirt", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Now, with vengeance coursing through her augmented veins, Milena has become a relentless predator of the Black Dawn Collective. Their operatives vanish without a trace, their safe houses become graveyards, and their leaders whisper her name in terror.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M3.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/M3.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Milena Muzzle", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Since her childhood, Milena developed a disturbing habit of biting people, a behavior that was ingrained during the brutal war in Serbia. Now, as a bloodthirsty killer, in her fits of madness, particularly when hunting down BDC members, Milena’s bites are more lethal than any bullet.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Milena Bloody Fake Jaw", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "For her, the message is clear: vengeance is personal, and death is her service.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/M5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/M5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Milena Savage Hair", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Victims found in BDC territories often bear signs of sheer, unrelenting brutality. Their faces are beyond recognition, mutilated by dozens of vicious stabs. These aren't simple stabbings—they’re frenzied, erratic, driven by a mind completely detached from any semblance of mercy.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H30.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H30.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Milena Clean Hair with Headband", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Milena's methods are surgical but soaked in cruelty, leaving behind a trail of carnage so grotesque that even hardened operatives of the FARMA Team find themselves queasy at the sight.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H31.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H31.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Einherjar Hair", 
        NameToOrderByOverride = "C1", 
        DescriptionOverride = "Árpád Kovács’s descent into darkness began at the age of 12 when his village was razed by Croat revolutionary forces. He watched helplessly as his family was brutally executed, their screams etched into his memory. As the barrel of a rifle was pressed to his own head, salvation came in the form of a nationalist Croatian ambush. The soldiers rescued Árpád and a handful of other survivors, but the boy's soul had already been scarred irreparably.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H41.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H41.png");

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Einherjar Sling (Up)", 
        NameToOrderByOverride = "C2", 
        DescriptionOverride = "After the destruction of his home, Árpád was sent to Belarus, where he became an orphan. Life there was anything but stable. Fueled by anger and hatred, he became entangled in local gangs and riots, finding solace in violence. He targeted anarchists, Antifa groups, and BDC members, savagely beating them in the streets. These encounters hardened him further, radicalizing and feeding his thirst for vengeance.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Einherjar Sling (Down)", 
        NameToOrderByOverride = "C3", 
        DescriptionOverride = "At 18, Árpád left the orphanage and wandered through Eastern Europe, eventually crossing paths with the Neochrome Legion. Their promises of order, retribution, and pagan revival aligned perfectly with his unyielding hatred for the leftist factions that had haunted his life. Rising through the ranks due to his ruthlessness and strategic brilliance, Árpád became a commander, leading elite Legionnaires into the heart of battle.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Einherjar .44 Belt", 
        NameToOrderByOverride = "C4", 
        DescriptionOverride = "Following his brutal initiation into the Neochrome Legion, he is convinced that he has been resurrected by Wotan as a warrior of the Einherjar, bound to fight an eternal war on behalf of the gods. His soul, he claims, was dragged from Valhalla and forced back into a body to lead humanity into the divine purging fire of Ragnarök.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Einherjar Small Cloak", 
        NameToOrderByOverride = "C5", 
        DescriptionOverride = "Within the Neochrome Legion's dark hierarchy, Einherjar is not merely a warrior but a living embodiment of their esoteric beliefs. To the occultists, he is a figure of divine wrath and supernatural power—a 'lord of the shadows' tasked with carrying out Wotan's will on the mortal plane.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/NM5a.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;	
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Einherjar Forearm Protection (Front)", 
        NameToOrderByOverride = "C6", 
        DescriptionOverride = "The occultists of the Neochrome Legion hold Einherjar in high regard. His actions, especially his brutal efficiency in battle and his unwavering devotion to the Legion’s cause, are interpreted as divine manifestations of Wotan's will.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM6a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerArm";
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Einherjar Forearm Protection (Back)", 
        NameToOrderByOverride = "C7", 
        DescriptionOverride = "Árpád embodies cold, calculated savagery. His hatred for his enemies drives him, but his leadership is marked by discipline and precision. He inspires fear and loyalty in equal measure, enforcing a strict hierarchy within his unit. Despite his violent tendencies, Árpád harbors a twisted sense of honor, ensuring that his men follow his orders with unwavering discipline.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM6b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerArmFront";
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Einherjar Small Pocket and Leg Shield", 
        NameToOrderByOverride = "C8", 
        DescriptionOverride = "In the BNM views, Einherjar is a constant thorn in their side, both symbolically and tactically. After he decimated one of their elite squads in a fiercely contested raid, Einherjar became their most wanted adversary. A bounty was placed on his head, so exorbitant that even BNM operatives boast about the fortune awaiting whoever claims it. With soldiers jesting about which of them will die first in the attempt.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM7.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Einherjar Leg Protection (Front)", 
        NameToOrderByOverride = "C9", 
        DescriptionOverride = "To the BDC, Einherjar is a walking nightmare—a symbol of the oppressive machine they claim to be fighting against. His brutality and unwavering loyalty to the Neochrome Legion’s twisted order make him a figure of fear and loathing.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM8a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM8.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/NM8a.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Einherjar Leg Protection (Back)", 
        NameToOrderByOverride = "D1", 
        DescriptionOverride = "One day, BDC assassinated a high-ranking NCL officer in broad daylight, broadcasting the execution live as a statement against the Legion's fascist tyranny. The officer, an staunch ally and friend of Einherjar, was publicly humiliated before being executed with a bullet to the head.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM8b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM8.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/NM8a.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Einherjar 25mm Napalm Rounds", 
        NameToOrderByOverride = "D2", 
        DescriptionOverride = "Einherjar's response came three nights later. In the ruins of an abandoned industrial complex on the outskirts of the city—a known BDC hideout. At the center of the hideout, Einherjar staged a horrifying tableau. The bodies of BDC operatives were impaled on rusted steel beams, their limbs splayed like grotesque marionettes. Above them, written in blood across a shattered wall, were the words:'EVERYONE IS EQUAL IN DEATH.'", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/NM9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/NM9.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Grozny Hair", 
        NameToOrderByOverride = "B1", 
        DescriptionOverride = "Born into a high-ranking Soviet family, Konstantin grew up in the lap of luxury, but his world crumbled when the Soviet Union collapsed in 2022. His family, well-versed in state secrets and with knowledge considered dangerous to the new government, was forced to flee Russia. They escaped to the U.S.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/H42.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/H42.png");

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Grozny Heavy Kevlar (Up)", 
        NameToOrderByOverride = "B2", 
        DescriptionOverride = "As he grew older in the States, the true horrors of the capitalist system began to dawn on him. At 18, he began to see the rot of the American empire, the greed, and the exploitation. His views became more radical, and by his 20s, he was a member of a radical Marxist group in California called Iron Coast Collective (ICC), hell-bent on shaking the foundations of the American corporate machine.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM3.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/CM3a.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/CM3g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 6f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Grozny Heavy Kevlar (Down)", 
        NameToOrderByOverride = "B3", 
        DescriptionOverride = "He participated in protests, organized small student groups to discuss socialist theory, did drugs, and attended nightclubs. His father, Anatoly Ivanov, was furious when he found out. The tension between them grew unbearable. Anatoly saw his son as a naïve idealist, throwing away the safety and success he had worked so hard to secure. Konstantin saw his father as a sellout, a man who had betrayed the Soviet dream for a comfortable life.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM4.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 6f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Grozny Makarov Clips", 
        NameToOrderByOverride = "B4", 
        DescriptionOverride = "His father, desperate to reign him in, gave him an ultimatum: abandon the ICC or be disowned. Konstantin chose the ICC without hesitation. True to his word, Anatoly disinherited him, transferring the family fortune to Konstantin younger brother, who had dutifully followed the path of corporate servitude.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Grozny Pocket USSR Flag", 
        NameToOrderByOverride = "B5", 
        DescriptionOverride = "Freed from any familial obligations, Konstantin fully immersed himself in the ICC, which had grown increasingly militant. The group began targeting corporate infrastructure—blowing up power stations, derailing supply trucks, violent riots, and hacking corporate servers. Konstantin role evolved from a foot soldier to a planner, and eventually, a leader.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM6.png");
                                    var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/CM6.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Grozny Makarov Holster", 
        NameToOrderByOverride = "B6", 
        DescriptionOverride = "The final break came during the Boltec bombing, an operation Konstantin planned with chilling precision. Though the group intended to sabotage the building and send a message, the resulting casualties—over 3,200 dead—were far beyond what Konstantin had anticipated.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM7.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Grozny Shotgun Leg Belt", 
        NameToOrderByOverride = "B7", 
        DescriptionOverride = "Boltec's agents—highly-trained assassins, military operatives, and corporate mercenaries—began hunting down members of the ICC one by one. The collective’s communications were swiftly intercepted, and their safe houses, once considered impenetrable, were breached with terrifying efficiency. It took only a few days for the ICC to be completely annihilated by Boltec and its agents.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM8.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Grozny Geiger & APDA", 
        NameToOrderByOverride = "B8", 
        DescriptionOverride = "Realizing his life was in danger, Konstantin fled America, first by sea to Europe and then on foot to Eastern Europe, where he eventually crossed paths with the Black Dawn Collective (BDC). The BDC recognized Konstantin potential and his ruthless past. Despite initially rejecting their anarchist ideology, Konstantin, a pure Marxist, found that there was a common enemy in the capitalist and imperialist systems they both despised.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/CM9g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/CM9a.mp3"),
                            ModAPI.LoadSound("Sounds/CM9b.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Grozny Heavy Respirator", 
        NameToOrderByOverride = "B9", 
        DescriptionOverride = "Eventually, Konstantin joined the BDC as an urban guerrilla, quickly rising to command the elite forces of the group, those who shared his vision of a return to the Soviet Union and the downfall of the capitalist powers. Konstantin is cold, calculating, and methodical. He believes in the cause with an almost religious fervor, and while he may not agree with all the anarchist ideologies of the BDC, he fights for a common goal", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/CM2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/CM2.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/CM2g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Brainskull Armor (Up)", 
        NameToOrderByOverride = "F0", 
        DescriptionOverride = "Veselin Markovic was a young Serbian soldier with an easy smile and an uncanny talent for handguns. During the height of the Balkan conflicts, his squad fell into a brutal ambush. Veselin was gravely injured by an explosion, losing half of his torso and most of his head. He was left for dead in the ruins.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM2.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/GM2g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 6f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Brainskull Armor (Down)", 
        NameToOrderByOverride = "F1", 
        DescriptionOverride = "A division, known back then as the Dragoslav Mesari, found his barely alive body and made a choice: salvage him, not out of compassion, but as an experiment. Veselin was rebuilt into a grotesque cyborg—just a brain connected to a titanium spine and a body of steel and synthetic muscle.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM3.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 6f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Pockets", 
        NameToOrderByOverride = "F2", 
        DescriptionOverride = "He didn’t move. He was nothing more than a body hooked up to a network of machines and tubes, feeding him, keeping him alive in a grotesque mockery of life. His brain was the only thing that remained human. He was kept in a dark, isolated base—hidden from the world—where he was kept alive by Dragoslav Mesari.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Brainskull Titanium Skull Targeter 8000", 
        NameToOrderByOverride = "F3", 
        DescriptionOverride = "For weeks, months maybe, he was there, sleeping, dreaming about something. In his dreams, life was... better. He’d be at home, sitting around the dinner table with his family, exchanging punches with his brothers over who got the last piece of bread. He'd be in Croatia, laughing as he shot guerrillas in the ruins of a village. All the usual stuff—laughing, joking, fighting. A simple, good life.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM5.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/GM5g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/GM5.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Armor Shoulder (Front)", 
        NameToOrderByOverride = "F4", 
        DescriptionOverride = "Then, one day, he's wakes up. The cyber-medics were serious, as they always were. Their faces were cold, their hands steady, as they worked on the final phase of the operation. Veselin’s body, a nightmare of wires and metal, lay still on the operating table, connected to a mess of tubes and machines. The medics stood in silence, waiting for any sign of life.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM6a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM6a.png");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/GM6ag.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Armor Shoulder (Back)", 
        NameToOrderByOverride = "F5", 
        DescriptionOverride = "And then, it happened. Veselin’s mechanical eye opened. He tried moving his hand, watching as the metal fingers slowly twitched. The sensation of control was… strangely satisfying. The cold metal felt unfamiliar, but it didn’t bother him. In fact, he kind of thought it was rad.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM6b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM6b.png");
                                    Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Armor Forearm (Front)", 
        NameToOrderByOverride = "F6", 
        DescriptionOverride = "Then, he glanced at the mirror across the room. The reflection staring back at him wasn’t just unfamiliar—it was a shock. The grotesque assembly of wires, circuits, and exposed brain... it was grotesque. The sight was so foreign that for a moment, he couldn’t even recognize himself.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM7a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM7a.png");
                                    Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/GM7ag.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Armor Forearm (Back)", 
        NameToOrderByOverride = "F7", 
        DescriptionOverride = "He stood there for a long moment, contemplating his new form. But in the end, after the initial shock, he simply exhaled and shook his head, letting the moment pass. The hair was gone, sure—but at least he was alive.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM7b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM7b.png");
                                                Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Brainskull Armor and Holster (Front)", 
        NameToOrderByOverride = "F8", 
        DescriptionOverride = "Despite the horror of his new form, Veselin didn’t seek revenge on his rescuers. The Dragoslav Mesari had saved his life, and to him, that was enough. He owed them nothing except his loyalty—for now.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM8a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM8a.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Brainskull Armor and Holster (Back)", 
        NameToOrderByOverride = "F9", 
        DescriptionOverride = "After the war, many former Dragoslav Mesari left their past behind and came together to form the Bratstvo Nocnih Mesara (BNM). And Veselin was one of them. With a new purpose, Veselin became part of this growing death squad, though his outlook remained peculiar.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM8b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM8b.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Armor Leg (Front)", 
        NameToOrderByOverride = "G0", 
        DescriptionOverride = "While the others thirsted for blood, relished in their violence and chaos, Veselin remained indifferent to their desires. He wasn’t interested in the bloodshed. He wasn’t interested in the war. Veselin driving force was simple: Make the world a better place by killing 'bad guys'.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM9a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM9a.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Armor Leg (Back)", 
        NameToOrderByOverride = "G1", 
        DescriptionOverride = "Fifteen years in the Mesara, and Veselin still here—alive, kicking, and making things awkward. Whether cracking jokes, 'cleaning' up the streets, or unnerving his squadmates by removing his titanium skull, Veselin is a nightmare machine with a heart of gold—well, mostly titanium.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM9b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM9b.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Brainskull Reflekzinsk (Upper)",
                    NameToOrderByOverride = "G2",
                    DescriptionOverride = "Veselin is a perpetual jokester, cracking jokes even in the midst of combat, his dry humor often leaving those around him unsettled. He is relentlessly optimistic, even in the face of impossible odds or overwhelming darkness.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM10a.png"),
                    AfterSpawn = (Instance) =>
                    {


                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM10a.png");
                    ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                    armor.stabResistance = 0.05f;
                    armor.armorPiece = "UpperBody";
                    armor.armorTier = 4;
                          Instance.FixColliders();

var tra = Instance.AddComponent<TrailRenderer>();
            tra.startWidth = 0.04f; 
            tra.material = ModAPI.FindMaterial("VeryBright").ShallowClone();
            tra.time = 0.5f;
            tra.endColor = new Color(0.5f, 0f, 0f, 0f); 
            tra.startColor = new Color(0.8f, 0f, 0f, 0.8f); 
            tra.sortingOrder = -1;
            tra.enabled = false; 

                        BoxCollider2D circle = Instance.AddComponent<BoxCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.0f;
                        circle.sharedMaterial = mat;
                        circle.GetComponent<PhysicalBehaviour>().colliders = circle.GetComponentsInChildren<Collider2D>();


Instance.AddComponent<UseEventTrigger>().Action = () =>
            {
                if (Global.main != null)
                {
                    ModAPI.Notify("Reflekzinsk");

                    Global.main.ToggleSlowmotion();
                }
                else
                {
                    ModAPI.Notify("Reflekzinsk");
                }

                var trail = Instance.GetComponent<TrailRenderer>();
                if (trail != null)
                {
                    trail.enabled = !trail.enabled;
                }
            };
            tra.enabled = false;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/GM10ao.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/GM10ag.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/W27.wav"),
                            ModAPI.LoadSound("Sounds/W27o.wav"),
                        };
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/F1.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/GM10aa.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/GM10ab.png");

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();
                            index++;
                            if (index == AudioData.Length) index = 0;
                        };
                    }
                }
            );
ModAPI.Register(
new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Brainskull Reflekzinsk (Middle)",
                    NameToOrderByOverride = "G3",
                    DescriptionOverride = "Unlike the other members of the BNM, who are driven by a bloodlust and an addiction to violence, Veselin only desire is to create a better world. Veselin reputation stretches far beyond the dark corners of the BNM. Across Eastern Europe—particularly in countries like Serbia, Bosnia, and even parts of Romania—his name has become synonymous with a strange sort of heroism.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM10b.png"),
                    AfterSpawn = (Instance) =>
                    {

                                            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM10b.png");
                       Instance.GetComponent<SpriteRenderer>().sortingOrder = 10;
                       ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                       armor.stabResistance = 0.70f;
                       armor.armorPiece = "MiddleBody";
                       armor.armorTier = 4;
                       var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                       phys.Sharp = false;

                       Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Brainskull Reflekzinsk (Lower)", 
        NameToOrderByOverride = "G4", 
        DescriptionOverride = "His fame, though somewhat controversial, has earned him high credibility among those who have crossed his path. To the average civilian, he’s a mysterious figure who shows up when things get truly bad. However, this reputation doesn't sit well with his comrades in the BNM. While they appreciate his skill in combat and his ability to get the job done, they absolutely despise when he takes on solo missions or does favors for civilians.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/GM10c.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/GM10c.png");
            var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/GM10cg.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Krautec Protective Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Built for durability and intimidation. Keeping the blood spray out of your teeth.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W1.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W1g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Krautec Protective Comm Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Because screaming orders is better when your face isn’t getting shot off.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W2.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W2g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Stahlhelm Mk1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For when your head needs more than just a helmet.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W3.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W3g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Krautec Kevlar (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Made by your typical german corporation.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Krautec Kevlar (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Neochrome Legion loves Krautec products.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Light Plate Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Light option for light goons.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Light Plate Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Exposed plate ready to protect.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Gear Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Three pocket belt, store anything on it.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Big Pocket Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Carries 9mm, .45, and even 10mm, ready for anything.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q16.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Armor Mk1 (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Worn with pride by the Neochrome Legion, it’s not just protection it’s an extension of their will to dominate.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Armor Mk1 (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Sturdy, reliable, and ready to absorb whatever comes its way.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Armor Mk1 (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Built for those who enjoy the heat of battle.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Tactical Sling (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Easy acess pockets.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Tactical Sling (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For the quick fellas.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Sneak Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Sneak like a snake.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Armor Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Tough. Simple. Effective.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q4a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Armor Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For when your shoulders need to take the hit.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q4b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Forearm (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Because your arms are too important to be blown off.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q5a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Forearm (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Built for blocking, built for fighting.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q5b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Backpack", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "From college books to explosives, it’s got room for everything.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Armor Leg (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "German steel made.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q7a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Armor Leg (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Well made.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Q7b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Q7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Stahlhelm Mk2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A solid piece of engineering designed to take a beating, while you dish it out.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W8.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W8g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Gasmaske", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Made for those who like their air as polluted as their thoughts.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W4.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W4g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 1;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Bright Face 1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The Legion built to antagonize and conceal, perfect for hiding your face while committing unspeakable acts.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W5.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W5g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Bright Face 2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Happy, yey :D.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W6.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W6g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Bright Face 3", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Perfect for those who think fear and bullets make a great combo.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W7.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W7g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Red Glasses", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "See the world through blood-tinted lenses.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W9.png");

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Protection Glasses", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Fashionable, but undeniably useful.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W10.png");

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 1;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Legionary Cranium", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Covers your skull, not your sins.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W11.png");
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W11g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Legionary Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For when you want to cosplay history and crush skulls doing it.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W12.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Bullet Belt Neck", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Whether you’re walking into a firefight or just need to look like you’ve got firepower to spare.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W32.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W32.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Occultist Gas Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "With its reinforced filtration, it doesn't just protect you from the poison in the air, it channels chemicals designed to keep your mind sharp, your senses heightened, and your aggression running high.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W33.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W33.png");
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W33g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();

                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Occultist Gas Mask Tank (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "This tank isn’t just for filtering out poison, it’s for pumping you full of the substances that will keep you sharp, aggressive, and dangerously alert during combat.",
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W34.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W34.png");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W34g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Occultist Gas Mask Tank (Bottom)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Pump those chemicals in your body. Don't shoot here, It's easily penetratable.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W36.png"),
        AfterSpawn = (Instance) => 
        {

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W36.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                Instance.AddComponent<UltraStrengthSyringe>();
                Instance.AddComponent<MendingSyringe>();
                Instance.AddComponent<CoagulationSyringe>();
                Instance.AddComponent<AdrenalineSyringe>();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Skirt 1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Perfect for kicking heads while staying stylish.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W13.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W13.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Skirt 2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "That's not cute, that's carnage. Designed for blood-soaked nights.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W25.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W25.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W25.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Balaclava Eyes and Mouth", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For when you want to stay anonymous.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Balaclava Skull", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Because nothing says ‘welcome to hell’ like a skull glaring back at your enemies.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Balaclava Half-Skull", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The bottom half says skull; the top half says ‘don’t mess with me’.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Sunglasses", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Stay cool, block the sun, and hide the sociopath in your eyes.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Stahlhelm with Mohawk", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Tradition meets punk chaos.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W18.png");
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W18g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Road Glasses", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Perfect for riding fast and leaving chaos in the dust.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Krautec Holster", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Hold your gun, hold your pride, nothing drops when you're strapped.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W20.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Jacket Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Pull it up, fade into the shadows, and disappear like the pro you are.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W21.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Neochrome Beanie", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Warm, simple, and ready for a street fight or a pub crawl.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W22.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W22.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Japanese Bandana", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For when you channel the spirit of bushido or just want to look cool slicing people up.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W23.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W23.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Nazi Armband", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Vintage hate to wrap around your arm.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W24.png");
                          if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/W24.png"),
                  ModAPI.LoadSprite("Sprites/W24e.png"),
                  ModAPI.LoadSprite("Sprites/W24eb.png"),
                  ModAPI.LoadSprite("Sprites/W24eba.png"),
              };
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Irontec Nocturnis-Eye Mk IV",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "With cutting-edge nocturnal optics and thermal overlay, these cybernetic eyes don’t just see in the dark—they own it. Spot enemies hiding in shadows, track heat signatures, and make sure you’re always the one pulling the trigger first.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W28.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W28.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W28o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/W28g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/W28.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/W28a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/W28b.png");
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Occultist Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Cloak your eyes, and your enemies will never see your soul.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W29.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W29.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				} 
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Occultist APDA", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "This digital assistant is for the NCL Occultists. Containing texts like Mein Kampf, Satanic Bible, and Eugenics for Newbies. Activate will make it tell something very scary.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W31.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W31.png");


            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W31g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/W31.wav"),
                            ModAPI.LoadSound("Sounds/W31b.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Occultist Robes 1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "To summon spirits of a lost age or casting curses on your enemies.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W30.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W30.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W30.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Occultist Robes 2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "These robes aren’t for the faint-hearted. They’re for the psychopaths and maniacs.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W35.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W35.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W35.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Neochrome Rice Farmer Hat", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Reinforced with lightweight alloys and lined with adaptive shading tech, made in Vietnam.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W26.png"),
        AfterSpawn = (Instance) => 
        {
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/W26g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W26.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Krautec Steinblitz (Upper)",
                    NameToOrderByOverride = "A3",
                    DescriptionOverride = "For the Übermensch in you.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W27a.png"),
                    AfterSpawn = (Instance) =>
                    {


                    Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W27a.png");
                    ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                    armor.stabResistance = 0.05f;
                    armor.armorPiece = "UpperBody";
                    armor.armorTier = 3;
                          Instance.FixColliders();


var tra = Instance.AddComponent<TrailRenderer>();
            tra.startWidth = 0.04f; 
            tra.material = ModAPI.FindMaterial("VeryBright").ShallowClone();
            tra.time = 0.5f;
            tra.endColor = new Color(0.5f, 0f, 0f, 0f); 
            tra.startColor = new Color(0.8f, 0f, 0f, 0.8f); 
            tra.sortingOrder = -1;
            tra.enabled = false; 

                        BoxCollider2D circle = Instance.AddComponent<BoxCollider2D>();
                        PhysicsMaterial2D mat = new PhysicsMaterial2D();
                        mat.bounciness = 0.0f;
                        circle.sharedMaterial = mat;
                        circle.GetComponent<PhysicalBehaviour>().colliders = circle.GetComponentsInChildren<Collider2D>();


Instance.AddComponent<UseEventTrigger>().Action = () =>
            {
                if (Global.main != null)
                {
                    ModAPI.Notify("Steinblitz");

                    Global.main.ToggleSlowmotion();
                }
                else
                {
                    ModAPI.Notify("Steinblitz");
                }

                var trail = Instance.GetComponent<TrailRenderer>();
                if (trail != null)
                {
                    trail.enabled = !trail.enabled;
                }
            };
            tra.enabled = false;

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W27ao.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/W27ag.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/W27.wav"),
                            ModAPI.LoadSound("Sounds/W27o.wav"),
                        };
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/F1.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/W27aa.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/W27ab.png");

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();
                            index++;
                            if (index == AudioData.Length) index = 0;
                        };
                    }
                }
            );
ModAPI.Register(
new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Krautec Steinblitz (Middle)",
                    NameToOrderByOverride = "A3",
                    DescriptionOverride = "Blitzkrieg Speed! React faster than bullets, because hesitation is for the weak.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W27b.png"),
                    AfterSpawn = (Instance) =>
                    {

                                            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W27b.png");
                       Instance.GetComponent<SpriteRenderer>().sortingOrder = 10;
                       ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                       armor.stabResistance = 0.70f;
                       armor.armorPiece = "MiddleBody";
                       armor.armorTier = 3;
                       var phys = Instance.GetComponent<PhysicalBehaviour>().Properties;
                       phys.Sharp = false;

                       Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Krautec Steinblitz (Lower)", 
        NameToOrderByOverride = "A3", 
        DescriptionOverride = "Master Race deserves Master Reflexes.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W27c.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W27c.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "NCL Winter Robes", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Heavy-duty black trench to protect your legs from the cold, cold winter.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W39.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W39.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W39.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "NCL Winter Hoodie",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Keeps you warm while looking cold as steel.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W38.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W38.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/W38o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/X24.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/W38a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/W38b.png");
                    }
                }
            );

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "NCL Ushanka", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Fully covered ushanka, fur-lined for maximum warmth, with a prominent swastika.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W40.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W40.png");
                          if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/W40.png"),
                  ModAPI.LoadSprite("Sprites/W40e.png"),
              };
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "NCL Biker Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Whether you're charging down the streets or ruling the roads, this helmet screams dominance and style.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/W41.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/W41.png");
                          if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/W41.png"),
                  ModAPI.LoadSprite("Sprites/W41e.png"),
                  ModAPI.LoadSprite("Sprites/W41eb.png"),
              };
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Sokol Classic", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Old-school taste for old-school rebels. Vintage smoke for vintage chaos.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T0.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/T0.png");
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/T0g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;            

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                    NameOverride = "Vatra Lighter",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "A Serbian windproof lighter featuring a refillable tank and a rugged flip-top design, making it an indispensable tool for both thrill-seekers and habitual smokers.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T1.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/T1.png");
                       Instance.FixColliders();

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/T1o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/T1g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/T1.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/T1a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/T1b.png");
                    }
                }
            );

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Field Hat", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Keeping your head cool while you treat injuries, or cause them.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Field Command Hat", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Part hat, part command center. Integrated HUD with a bio-USB-3Y cable—because saving lives should always come with upgrades.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G2.png");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G2g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Surgical Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Stops the germs, not the bullets.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Advanced Surgical Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Now with integrated toxin filters and voice modulator.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G4.png");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G4g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Combat Doctor Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Built to save lives under fire. Reinforced plating, integrated HUD and MP3 player, because surgery under gunfire needs a soundtrack.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G5.png");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G5g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Cybersurgery Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Precision for the operating room or the battlefield. Reinforced for snipers and surgeons alike where every shot counts.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G6.png");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G6g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "FARMA CO. Facial Protection",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Adaptive face shield with integrated HUD, perfect for precision surgeries or locking onto targets.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G23.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G23.png");
                       Instance.FixColliders();
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/G23g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/G23o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/G7.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/G23a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/G23b.png");
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "FARMA CO. Combat Armor Helmet Mk1",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Automated visor, HUD integration, and modular voice for when diplomacy or dominance is required.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G7.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G7.png");
                       Instance.FixColliders();
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/G7o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/G7.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/G7a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/G7b.png");
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Combat Armor Mk1 (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Protect the vital organs, heal the rest. For medics who refuse to stay down.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G8.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G8g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Combat Armor Mk1 (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Bullets now, bandages later. Carry just enough to handle both.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G9.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Combat Armor Mk1 (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Ammo on one side, lifesaving tools on the other, a gentle reminder that you're here to patch holes, not make more.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G10.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Combat Armor Shoulder Mk1(Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Engineered for balance and protection, because retreat isn't an option.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G11a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G11a.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Combat Armor Shoulder Mk1(Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Reinforced to take the brunt of chaos and keep your arms steady under fire.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G11b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G11b.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Combat Armor APDA Mk1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Your portable brain in the heat of battle. Tactical overlays, vitals monitoring, and encrypted comms in your arm.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G12g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/G12a.wav"),
                            ModAPI.LoadSound("Sounds/G12b.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Quick Medkit", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Patch 'em up fast or let 'em bleed. Sterile tools, instant sealants, and just enough morphine to keep 'em quiet.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Doctor Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Sterile, reinforced, and prepped for carnage. Protects your vitals while you protect theirs.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G14.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Doctor Armor (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Flexible, durable, and blood-resistant. Radio Included.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Holster", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Medic’s best friend isn’t always a scalpel.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Cybersurgeon Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Forged to protect the healer on the battlefield.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G17.png");
                        var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G17g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Cybersurgeon Armor (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Wired for action. The integrated circuitry keeps your surgical tools powered and your enemies guessing.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G18.png");
                        var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G18g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Cybersurgeon Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Packed with ammo, scalpels, and enough supplies to patch up a war.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Light Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Lightweight plating for medics who need to move faster than death itself.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G20.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Light Armor (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Swift, silent, and surgical.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G21.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 1f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. HIV", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Health Information Visualizer. The ultimate digital companion for the field medic with zero margin for error.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G22.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G22.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/G22g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/G22a.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Biker Paramedic Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A lightweight and durable helmet designed for high-speed emergency response. Equipped with a compact antenna for long-range communication and a basic filtration system.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G24.png");
                          if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/G24.png"),
                  ModAPI.LoadSprite("Sprites/G24e.png"),
                  ModAPI.LoadSprite("Sprites/G24eb.png"),
                  ModAPI.LoadSprite("Sprites/G24eba.png"),
              };
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Paramedic Sling (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A minimalist yet highly functional sling-style armor designed for combat cybermedics.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G25.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G25.png");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/G25g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 1f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Paramedic Sling (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Crafted with lightweight ballistic fibers for mobility and protection.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G26.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G26.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 1f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Paramedic Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Additional pocket for ammo, stimulants, and personal gear.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G27.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G27.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Paramedic Visor", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A sleek augmented-reality visor equipped with an AR medical scanner for analyzing vitals and injuries, a dynamic HUD displaying mission-critical data, enhanced visibility with polarized lenses for any condition.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G28.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G28.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/G28g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Leg Armor (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Universal modular leg armor designed for maximum protection and adaptability.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G29a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G29a.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Leg Armor (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Adjustable straps for a secure fit across all body types.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G29b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G29b.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Shin Guards (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Lightweight and durable shin guards crafted from reinforced ballistic polymer, offering superior impact protection and flexibility.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G30a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G30a.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "FARMA CO. Shin Guards (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Designed with universal straps for a secure fit and modular mounts for additional gear.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G30b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G30b.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "FARMA CO. Tracer", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "An advanced arm-mounted tracking device adhered to the upper arm, designed for real-time personnel location and biometric monitoring. Features include GPS tracking, a live vitals feed, and encrypted communication for seamless team coordination in high-risk environments.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/G31.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/G31.png");
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = 
gObject.AddComponent<SpriteRenderer>();
gSprite.sprite = ModAPI.LoadSprite("Sprites/G31g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oklopni Exo Armor Helmet",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Features a large, automated faceplate for maximum frontal protection. Lacks a traditional HUD but comes equipped with a thermal vision attachment for enhanced target detection in low-visibility conditions.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O6.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O6.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "Head";
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O6o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O6g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O6.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O6a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O6b.png");
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Torso (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Front chest plating with ballistic resistance and sensor integration.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O1.png");
           var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O1g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Torso (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Reinforced for spinal protection.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O2.png");
                       var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O2g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Industrial Gyrostabiliser"),
        NameOverride = "Oklopni Exo Armor Torso Core (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Houses the core energy system, crucial for weight stabilization. Provides protection for the lower back but has a critical vulnerability: if heavily damaged, the energy core shuts down. This failure causes the suit to lose its weight-balancing capability, rendering the wearer immobilized under the heavy armor.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O3.png"),
        AfterSpawn = (Instance) => 
        {
                        var Aluz = Instance.transform.Find("Active light");
                        Aluz.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O3p.png");

            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O3.png");
           Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerBody";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O3o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O3.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O3a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O3b.png");
 
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Upper Arm (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Designed to deflect projectiles and shocks.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O4a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O4a.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Upper Arm (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Enhancing durability and range of motion.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O4b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O4b.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Lower Arm (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Arm shield with embedded tactical enhancements.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O5a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O5.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Lower Arm (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Arm plating, providing balance between protection and agility.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O5b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O5b.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Exo Armor Leg Up (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Russian made.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O8.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O8g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Exo Armor Leg Up (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Well made.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O8b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O8.png");
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
                        var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O8g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Background";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "UpperLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Leg (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Russian made.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O7.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Exo Armor Leg (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Well made.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O7b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O7.png");
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Ion Thruster"),
        NameOverride = "Oklopni Exo Jetpack",
        NameToOrderByOverride = "A4",
        DescriptionOverride = "This high-performance jetpack features dual-thrust vectoring engines, providing unparalleled maneuverability and speed for both urban traversal and open-field operations. The Exo Torso Core is essential for the jetpack’s operation. No core, no flight—simple as that.",
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O31.png"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O31.png");
           Instance.FixColliders();
var thruster = Instance.GetComponent<IonThrusterBehaviour>();
thruster.LocalDirection = new Vector2(0f, -1f) * Mathf.Sign(Instance.transform.localScale.x);
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O31g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O31o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Bulletproof");

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O31.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
           Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O31a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O31b.png");
            

            ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
            armor.threepieces = false;
            armor.armorTier = 4;
            armor.stabResistance = 10f;
            armor.armorPiece = "MiddleBody";


            ParticleSystem[] particleSystems = Instance.GetComponentsInChildren<ParticleSystem>();
            foreach (var particleSystem in particleSystems)
            {
                particleSystem.Stop();
                particleSystem.Clear();
                particleSystem.gameObject.SetActive(false); 
            }


            foreach (Transform child in Instance.transform)
            {
                if (child.name.Contains("flame") || child.name.Contains("Particle"))
                {
                    GameObject.Destroy(child.gameObject);
                }
            }
        }
    }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Dampening Box"),
        NameOverride = "Oklopni Exo Leg Shock Absorber (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It counterbalances the jetpack’s thrust, slows your descent, and lets you glide gracefully instead of plummeting like a sack of regrets. IF YOU DON’T USE IT, YOUR JETPACK WILL TURN YOU INTO A HUMAN MISSILE.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O32a.png"),
        AfterSpawn = (Instance) => 
        {
                        ModAPI.KeepExtraObjects();
HoverboxBehaviour hoverbox = Instance.GetComponent<HoverboxBehaviour>();
if (hoverbox != null)
{
    hoverbox.Effects = null;
}
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O32.png");
            Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 1f;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O32g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O32o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLegFront";

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O32.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O32a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O32b.png");
        }
    }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Dampening Box"),
        NameOverride = "Oklopni Exo Leg Shock Absorber (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "So, unless you enjoy mid-air panic and subsequent broken bones, do yourself a favor. Get one. Or two. Your legs will thank you. I REPEAT: IF YOU DON’T USE THIS, YOU WILL BE SENT FLYING, AND GRAVITY WILL NOT BE KIND TO YOU WHEN YOU COME BACK DOWN.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O32b.png"),
        AfterSpawn = (Instance) => 
        {
                        ModAPI.KeepExtraObjects();
HoverboxBehaviour hoverbox = Instance.GetComponent<HoverboxBehaviour>();
if (hoverbox != null)
{
    hoverbox.Effects = null;
}
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O32.png");
            Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 1f;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O32g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder - 1;
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O32o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O32.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O32a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O32b.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "LowerLeg";
        }
    }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Whether you're storming a barricade or staring down an enemy, this helmet ensures you're the last thing they'll see.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Designed to intimidate and dominate, this mask turns the battlefield into a hunting ground, with you as the apex predator.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O15.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O15g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Forged to carry the weight of slaughter. It dares the enemy to strike at the heart that will never stop beating.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O9.png");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O9a.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Encasing the spine and ribcage, this segment is a killing machine's anchor.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O10.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);

ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The abdominal and lower torso plating is layered to repel shrapnel and blade strikes.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O11.png");
                                    var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O11c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Blood stains are seen as standard, not defects.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O12a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O12a.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Reinforced for smashing through walls", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O12b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O12b.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Forearm (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The forearm guards are heavy and brutal.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O13a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Forearm (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Close combat is never a problem, survivors are.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O13b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Forearm with 7,92 ammo (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The forearm guards are heavy and brutal. Now with ammo!", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O13ab.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O13a.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Leg (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Front-facing lower leg armor is brutal and unyielding.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O14a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Wolf Armor Leg (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Reinforced to prevent ambush tactics.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O14b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Srednja Zastita Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A versatile, medium-weight armor designed to balance mobility and defense.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O17.png");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O17g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Srednja Zastita Armor (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Crafted for operatives who need protection without sacrificing agility.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O18.png");
                        var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O18g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Srednja Zastita Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Exceptional resilience while maintaining tactical flexibility.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Laksa Zastita Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Is a light armor designed for high mobility without sacrificing protection.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O27.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O27.png");
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O27c.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O27g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Laksa Zastita Armor (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "This armor provides a balance of defense and agility.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O28.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O28.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Laksa Zastita Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Perfect for those who move swiftly and strike with deadly efficiency.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O29.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O29.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oklopni Combat Helmet I-53",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Equipped with a tri-zoom goggle for precise vision in the chaos. No more guessing, just execution.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O20.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O20.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O20o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O25.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O20a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O20b.png");
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oklopni Combat Helmet Standard I-53",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "No frills, no gimmicks. Just pure protection. This helmet is built to take a beating and keep your skull intact.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O23.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O23.png");
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/O23.png"),
                  ModAPI.LoadSprite("Sprites/O23e.png"),
                  ModAPI.LoadSprite("Sprites/O23eb.png"),
                  ModAPI.LoadSprite("Sprites/O23eba.png"),
              };
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oklopni Combat Helmet Standard I-60",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Equipped with advanced red phosphor night vision, offering superior contrast to make targets look more vivid before they die. When the action heats up, its facial shield locking mechanism activates instantly to guard your face from shrapnel, debris, and bone-crushing impacts.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O25.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O25.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 7f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O25o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O25g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O25.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O25a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O25b.png");
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Combat Helmet Standard I-59", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Designed to intimidate and dominate, this mask turns the battlefield into a hunting ground, with you as the apex predator.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O24.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O24.png");
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/O24.png"),
                  ModAPI.LoadSprite("Sprites/O24e.png"),
                  ModAPI.LoadSprite("Sprites/O24eb.png"),
              };
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O24g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Oklopni Combat Helmet Netcom I-55", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A favorite among the Mesara streamers for producing their real 'war documentaries' that no one gets to walk away from.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O30.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O30.png");
              if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/O30.png"),
                  ModAPI.LoadSprite("Sprites/O30e.png"),
              };
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/O30g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oklopni Riot Helmet Mk1",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Better to fear the wearer than the system. Turns brutality into an art form.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O21.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O21.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 5f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O21o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O21.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O21a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O21b.png");
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oklopni Riot Helmet Mk2",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Its reinforced visor keeps the blood off your face as you drown the world in it.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O22.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O22.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 7f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O22o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O22g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O21.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O22a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O22b.png");
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oklopni Riot Helmet Mk3",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "The Mk3 comes with a built-in intimidation factor: a jagged design that screams violence. Ideal for riot control or just creating a riot yourself.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/O26.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/O26.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 4;
                        armor.stabResistance = 10f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/O26o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/O26g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Foreground";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/O21.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {
            Instance.FixColliders();
                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/O26a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/O26b.png");
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Mesara Armband", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It’s not just identification; it’s a death warrant for anyone caught in its shadow.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Mesara APDA", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Direct connection to Mesara Command, transmitting kill orders, location data, and enemy positions. The feed includes chilling kill confirmations displayed in blood-red lettering. Mini adrenaline injector included.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/I2g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 4;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/I2a.mp3"),
                            ModAPI.LoadSound("Sounds/I2b.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Holster", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Supports light and heavy handguns.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Knife Holster", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "You are supposed to put a knife here.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Big Ammo Pocket", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Need to load up on .50 BMG rounds? No problem. Toss in grenades, shotgun shells, or even a couple of 40mm. Hell, you can fit a missile in here if you’re feeling spicy.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Ammo Pocket", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Built for small and medium calibers, this pocket keeps your essentials locked and loaded.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Mesara Facepaint 1", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Be the last thing they see.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Mesara Facepaint 2", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The grinning reaper variant.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Mesara Facepaint 3", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Is it blood or paint?", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "7.62 Rounds", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "It’s not just a style; it’s a warning.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Legwrap Shotgun Shell Holder", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Designed for quick access to shotgun shells.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I11.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Mesara Beretta", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Reliable, deadly, and cold as the men who wield it.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Sajkaca", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The iconic Serbian hat, now updated for the battlefield. Perfect for when you want to honor your ancestors while dishonoring your enemies.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I13.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Old Serbian Guard Beretta", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Probably from their dad… war crimes run in the family, huh?", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Eye patch", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A symbol of toughness rather than necessity. For those who could easily swap a real eye for a bionic one, this eye patch is all about style.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Oklopni Iron Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Designed for those who don't speak much.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/I16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/I16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Flat Cap", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Whether you're planning a utopia or just squatting on a curb with some sunflower seeds, this timeless accessory has you covered.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X1.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Black Jacket Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Whether you’re lurking in alleys or making a statement at protests, this hood’s got your back.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ancom Bandana", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Red and black, the bold colors of anarchy and communism.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X3.png");

ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Black Balaclava", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For those moments when you need to keep a low profile while planning your next 'revolution'.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Red Balaclava", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For those moments when you need to keep a low profile while planning your next 'revolution'. But red.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X5.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Black Eye Protection", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Keep your eyes safe, because someone’s gotta watch the world burn.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X6.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ancom Hat", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Perfect for fighting the power while sipping your latte and posting on social media.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Communist Beretta", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "For those who fight for the people. While occasionally shooting them in the back. Because what is a revolution without a little chaos?", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X8.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Black Beanie", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = " Warm, comfy, and a perfect match for your ideology.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Black Bandana", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Great for looking tough during protests, even if your biggest battle is just avoiding responsibility.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "BDC Ushanka", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Classic soviet style. Pretty warm by the way.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X11.png");
                                      if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/X11.png"),
                  ModAPI.LoadSprite("Sprites/X11e.png"),
              };
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Ancom Armband", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Wear it proudly while you 'fight for the people'.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X12.png");
                                                  if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/X12.png"),
                  ModAPI.LoadSprite("Sprites/X12e.png"),
                  ModAPI.LoadSprite("Sprites/X12eb.png"),
              };
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "BDC Biker Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = " A must-have for any two-wheeled revolutionary or part-time riot enthusiast.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X13.png");
                                      if (Instance.GetComponent<RandomSpriteBehaviour>() == null) {Instance.AddComponent<RandomSpriteBehaviour>().chosenIndex = 0;} Instance.GetComponent<RandomSpriteBehaviour>().sprites = new Sprite[]
              {
                  ModAPI.LoadSprite("Sprites/X13.png"),
                  ModAPI.LoadSprite("Sprites/X13e.png"),
              };
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Miami Biker Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A sleek, retro helmet with a blood-soaked flair, perfect for those who want to channel their inner 80s vigilante.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X14.png");
            Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/X14.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Skater Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "This helmet offers just enough protection to keep your rebellious streak alive while you dodge batons and some bullets.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Riot Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Liberated from the oppressive clutches of authority. Sturdy, intimidating, and perfect for shielding yourself from the system.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X16.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Ancom Ballistic Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Perfect for debates where words fail, and bricks fly.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Old Soviet Gas Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A relic of bygone tyranny, now repurposed for modern chaos. Filters out tear gas, smoke, and the ever-offensive capitalist stinkness.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A robust and reliable design from Kalatek, crafted for the battlefield and adapted for urban skirmishes.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V0.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V0.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/V0g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Helmet", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Whether you're storming a barricade or staring down an enemy, this helmet ensures you're the last thing they'll see.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V1.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V1.png");

var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/V1g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A chest plate built to handle everything from stray bullets to shrapnel.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V2.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V2.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor (Middle)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "The heart of the SN-44 set, protecting vital areas with precision engineering.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V3.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V3.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek SN-44 Armor (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Tough enough to handle the streets.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V4.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V4.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 3f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor Shoulder (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Forward-facing shoulder guards designed to deflect blows and bullets alike.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V5a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor Shoulder (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Built for the bold who never turn away from a fight.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V5b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V5.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor Forearm (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A design so tough, it could make Siberian winters feel like a breeze.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V6a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArmFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor Forearm (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Maximum protection without sacrificing awareness.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V6b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V6.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerArm";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek SN-44 Armor Backpack", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A durable and tactical design for carrying gear, ammo, and perhaps a bottle of vodka for morale.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V7.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V7.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 1;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor Leg (Front)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Front leg plates crafted for resilience, ready to charge into chaos like a T-34 tank.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V8a.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLegFront";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek SN-44 Armor Leg (Back)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Rear leg plating to keep you covered in the thick of things.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V8b.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V8.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 3;
                        armor.stabResistance = 4f;
                        armor.armorPiece = "LowerLeg";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek Kevlar (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A reliable defense for when the situation gets down and dirty.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V9.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V9.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek Kevlar (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Keeping critical areas shielded without sacrificing mobility.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V10.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V10.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Kalmar Karmany Triple K", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Durable and versatile tactical pouches designed for professionals by professionals.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V16.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V16.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Holster", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Put your gun down, comrade.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V17.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V17.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "UpperLegFront";
            Instance.FixColliders();
                                   }
				}
			     );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Chicom (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Reinforced with modular pouches, it’s built for those who reject authority and embrace chaos.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V18.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V18.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Chicom (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Built for the streets of Eastern Europe but whispers the legacy of the jungles of Vietnam.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Sling (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "A tactical upper-body sling designed for utility and quick access.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V11.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V11.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Sling (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Lightweight and versatile.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V12.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V12.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Stealth Gear (Up)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "To make you feel sneaky.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V13.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V13.png");
            var childObject = new GameObject("glow"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = childObject.AddComponent<SpriteRenderer>();
                        childSprite.sprite = ModAPI.LoadSprite("Sprites/V13g.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "UpperBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Stealth Gear (Down)", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Just like a KGB agent, comrade.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V14.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V14.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "MiddleBody";
            Instance.FixColliders();
      }
   }
);
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Stealth Gear Belt", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Storage ammo, cigars and venom.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/V15.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/V15.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
      }
   }
);
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
                    NameOverride = "Kalatek Nightvision",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "See the glorious future, comrade, even in the darkest hour.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X23.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X23.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/X23o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/X23g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/X23.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/X23a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/X23b.png");
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "BDC Winter Hoodie",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Keeps your head very warm, comrade.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X24.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X24.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/X24o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/X24.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/X24a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/X24b.png");
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "BDC Elite Winter Robes", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Keeps your legs warm, comrade. Now try to don't get shot in the snow, comrade.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X25.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X25.png");
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;
                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "LowerBody";
            Instance.FixColliders();
                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/X25.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                                   }
				}
			     );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "BDC Elite Winter Hoodie",
                    NameToOrderByOverride = "A4",
                    DescriptionOverride = "Keeps you smart head warm, comrade. It has a little protection too, comrade.",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X26.png"),
                    AfterSpawn = (Instance) =>
                   {
                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X26.png");
                       Instance.FixColliders();
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/X26o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Foreground";
                        childSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 1;
                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/X24.mp3");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/X26a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/X26b.png");
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Kalatek Protective Balaclava", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Protect that filth mouth, comrade.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X19.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X19.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Bowling Pin"),
        NameOverride = "Kalatek Tactical Hood", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "We put tactical in the name to sound more cool, comrade.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X20.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X20.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 0;
                        armor.stabResistance = 0f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = "Black Dawn Protective Mask", 
        NameToOrderByOverride = "A4", 
        DescriptionOverride = "Painted to look cool just like Adadis.", 
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/X21.png"),
        AfterSpawn = (Instance) => 
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/X21.png");
            
ArmorBehaviour armor = Instance.AddComponent<ArmorBehaviour>();
                        armor.threepieces = false;

                        armor.armorTier = 2;
                        armor.stabResistance = 2f;
                        armor.armorPiece = "Head";
            Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Neochrome Jukebox",
                    NameToOrderByOverride = "Z1",
                    DescriptionOverride = "COMPUTER, MASCHINE, PANZERMENSCH! / And One - Panzermensch",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z1.png"),
                    AfterSpawn = (Instance) =>
                   {

                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z1a.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/Z1o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/Z1g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/M1.mp3"),
                            ModAPI.LoadSound("Sounds/F1.wav"),
                        };
                           Instance.FixColliders();

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/Z1.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/Z1a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/Z1b.png");

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
                        };

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Black Dawn Jukebox",
                    NameToOrderByOverride = "Z1",
                    DescriptionOverride = "Drugs are shit / Narkotik kal - Hard Bass School",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z2.png"),
                    AfterSpawn = (Instance) =>
                   {

                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z2a.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/Z2o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/Z2g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/M2.mp3"),
                            ModAPI.LoadSound("Sounds/F1.wav"),
                        };
                           Instance.FixColliders();

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/Z1.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/Z2a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/Z2b.png");

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
                        };

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Mesara Jukebox",
                    NameToOrderByOverride = "Z1",
                    DescriptionOverride = "What do you want from me? / ULTRA SUNN - Night Is Mine",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z3.png"),
                    AfterSpawn = (Instance) =>
                   {

                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z3a.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/Z3o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/Z3g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/M5.mp3"),
                            ModAPI.LoadSound("Sounds/F1.wav"),
                        };
                           Instance.FixColliders();

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/Z1.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/Z3a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/Z3b.png");

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
                        };

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "FARMA Jukebox",
                    NameToOrderByOverride = "Z1",
                    DescriptionOverride = "CENTRAL NERVOUS SYSTEM OVERLOAD! / Qual - Cyber Care",
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    ThumbnailOverride = ModAPI.LoadSprite("Thumbs/Z4.png"),
                    AfterSpawn = (Instance) =>
                   {

                       Instance.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = true;
                       Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/Z4a.png");

                        var childObject = new GameObject("cover"); 
                        childObject.transform.SetParent(Instance.transform);
                        childObject.transform.localPosition = new Vector3(0f, 0f);
                        childObject.transform.localScale = new Vector3(1f, 1f);
                        childObject.transform.rotation = Instance.transform.rotation;
                        var childSprite = 
childObject.AddComponent<SpriteRenderer>();
childSprite.sprite = ModAPI.LoadSprite("Sprites/Z4o.png");
                        childSprite.sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        childSprite.sortingLayerName = "Background";
var gObject = new GameObject("glow"); 
                        gObject.transform.SetParent(Instance.transform);
                        gObject.transform.localPosition = new Vector3(0f, 0f);
                        gObject.transform.localScale = new Vector3(1f, 1f);
                        gObject.transform.rotation = Instance.transform.rotation;
                        var gSprite = gObject.AddComponent<SpriteRenderer>();
                        gSprite.sprite = ModAPI.LoadSprite("Sprites/Z4g.png");
                        gSprite.sharedMaterial = ModAPI.FindMaterial("VeryBright");
                        gSprite.sortingLayerName = "Background";
                        gSprite.GetComponent<SpriteRenderer>().sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder + 2;
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/M6.mp3"),
                            ModAPI.LoadSound("Sounds/F1.wav"),
                        };
                           Instance.FixColliders();

                       Instance.AddComponent(typeof(BswitchBehaviour));
                       var Bswitch = Instance.GetComponent<BswitchBehaviour>();
                       Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Objects";

                       AudioSource BswitchAudio = Instance.AddComponent(typeof(AudioSource)) as AudioSource;
                       Bswitch.audioclip = ModAPI.LoadSound("Sounds/Z1.wav");
                       Bswitch.audio = BswitchAudio;

                       Instance.AddComponent<UseEventTrigger>().Action = () =>
                       {

                       };
                       Bswitch.A = ModAPI.LoadSprite("Sprites/Z4a.png");
                       Bswitch.B = ModAPI.LoadSprite("Sprites/Z4b.png");

                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
                        };

                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Azazel unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U1a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U1a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/RAPAZ.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Azazel magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 50 4.5mm rounds, each splitting into three unholy shards upon firing.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U1b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U1b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "4.5mm Cybersatanic",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Engineered with a composite alloy core infused with nano-conductive filaments, these rounds harness latent cybersatanic energy stored in micro-capacitors. Upon impact, the energy discharges in a tri-arc fragmentation pattern, splitting the projectile into three high-velocity shards. It just works.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U1c.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U1c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "4.5mm Cybersatanic Casing",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Empty shell, waiting for unholy charge.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U1d.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U1d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Koshka unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U2a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U2a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/UEPA.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Koshka magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 8 .50 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U2b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U2b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "МКС-762 unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U3a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U3a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/QISSO.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "МКС-762 magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 20 7,62x38mm rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U3b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U3b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Pfeifenpistole unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U4a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U4a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/IAAA.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Pfeifenpistole magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 12 10mm rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U4b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U4b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Granatenwerfer unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U5b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U5b.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/AIPAI.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
                    NameOverride = "25mm round",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "25mm Round. Explosive. Handle with care. You don't want to lose a leg, don't you?",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U5a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U5a.png");
                        Instance.FixColliders();
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 1.5f;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 0;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 1f;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 0.05f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 0.75f;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Dynamite"),
                    NameOverride = "Granatenwerfer magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 9 25mm rounds. Be careful it explodes.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U5c.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U5c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Gadyuka unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U6a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U6a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/AIZE.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Gadyuka magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 14 .41 magnum rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U6b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U6b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".41 Magnum ",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "The .41 Magnum isn't just a round; it's a statement. Sitting comfortably between the raw brutality of the .44 Magnum and the practicality of the .357, it delivers the perfect cocktail of power, precision, and penetration.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U6c.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U6c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".41 Magnum Casing",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "It's empty, go feed it with powder.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U6d.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U6d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Leisetöter unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U7a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U7a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/ATUMALACA.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Leisetöter magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 42 9mm rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U7b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U7b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Hellcaster unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U8a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U8a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/COMIDA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Pink Explosive"),
                    NameOverride = "Hellcaster cybersatanic cell",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "The unholy battery that fuels the Hellcaster's wrath. Pure malevolence, contained.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U8b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U8b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "FAPAR unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U9a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U9a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/PARE.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "FAPAR magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 38 7,62 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U9b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U9b.png");
                        Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "CLEIDE unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will sing.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U10a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U10a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/M3.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "CLEIDE magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 10 .45 caseless rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U10b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U10b.png");
                        Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "GOZADA unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U11a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U11a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/AVIDACOMVOCE.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "12g Gauss Shell",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Electromagnetic devastation packed into a 12-gauge slug. Turns targets into red mist, no questions asked.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U11b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U11b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "CAVALO unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U12a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U12a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/CAVALO.wav"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "CAVALO magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 6 .50 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U12b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U12b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".50 FARMA CO.",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Developed in collaboration with Boltec. Designed for the FARMA CO. CAVALO, this .50 caliber cartridge boasts a polymer-tungsten composite core, ensuring maximum penetration against hardened targets while delivering catastrophic energy transfer to soft tissue. Because sometimes, medicine comes at 3,000 feet per second.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U12c.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U12c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".50 FARMA CO. Casing",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "It's empty, needs powder.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U12d.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U12d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "DALVA Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U13a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U13a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/DALVA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "DALVA Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 35 10mm rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U13b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U13b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Kriegfaust Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U14a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U14a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/RATINHO.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Kriegfaust Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 8 .454 casull rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U14b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U14b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Mess Cleaner Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will play Fukkireta, Milena favorite music.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U15a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U15a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/M4.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Mess Cleaner Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 42 9mm rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U15b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U15b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Saiga-80 Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U24a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U24a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/U24.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Saiga-80 Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 30 12g shells.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U24b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U24b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Makarov Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will scream at you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U25a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U25a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/U25.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Makarov Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 8 9mm rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U25b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U25b.png");
                        Instance.FixColliders();
                    }
                }
            );

            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Kobre Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U16a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U16a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/DANCA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Kobre Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 9 .45 AP rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U16b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U16b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Mac Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U17a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U17a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/ELEGOSTA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Mac Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 30 .45 AP rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U17b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U17b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Cekic Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U18a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U18a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/CANTADA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Cekic Extended Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 48 7,62 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U18b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U18b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Cekic Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 32 7,62 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U18c.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U18c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Cekic Guerrilla Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 48 7,62 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U18d.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U18d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Cekic Box Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 90 7,62 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U18e.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U18e.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Tvrdava Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U19a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U19a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/AIGOSTEI.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Tvrdava Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 14 12g shells.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U19b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U19b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Grom Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U20a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U20a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/NAOAFERROLHOS.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Grom Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 100 5,56 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U20b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U20b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Vuk Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U21a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U21a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/DEDONA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Vuk Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 6 .308 AP rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U21b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U21b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".308 AP Round",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "It pierces.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U21c.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U21c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ".308 AP Casing",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "It doesn't pierces.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U21d.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U21d.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Zmaj Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U22a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U22a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/EUTOLOCO.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Dynamite"),
                    NameOverride = "Zmaj Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 20 40mm rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U22b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U22b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Stielhandgranate"),
                    NameOverride = "40mm Round",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Little, little round, cute, cute, cuterino, woooo... :3",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U22c.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U22c.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oluja Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U23a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U23a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/MANDAMATA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Oluja Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 75 7,92 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U23b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U23b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "Feuerwolf Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will answer you.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U26a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U26a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/BOMDIA.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Red Barrel"),
                    NameOverride = "25mm Napalm Round",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Turns you into a charred skeleton.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U26b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U26b.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().InitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().TrueInitialMass = 0.1f;
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.mass = 0.1f;
                        Instance.GetComponent<ExplosiveBehaviour>().ImpactForceThreshold = 3f;
                        Instance.GetComponent<ExplosiveBehaviour>().BallisticShrapnelCount = 1;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentationRayCount = 10;
                        Instance.GetComponent<ExplosiveBehaviour>().FragmentForce = 3f;
                        Instance.GetComponent<ExplosiveBehaviour>().ExplodeBurnProgressThreshold = 25f;
                        Instance.GetComponent<ExplosiveBehaviour>().BurnPower = 10f;
                        Instance.GetComponent<ExplosiveBehaviour>().AffectVictimTemperature = 15f;
                        Instance.GetComponent<ExplosiveBehaviour>().DismemberChance = 100f;
                        Instance.GetComponent<ExplosiveBehaviour>().DestroyOnExplode = true;
                        Instance.GetComponent<ExplosiveBehaviour>().Range = 8f;
                        Instance.GetComponent<ExplosiveBehaviour>().ShockwaveStrength = 3f;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "SCK Unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will SCREAM.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U27a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U27a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/BEMVINDO.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "SCK Magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 25 .45 rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U27b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U27b.png");
                        Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "RECORDE unloaded",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Sleeping. If you activate it, it will sing.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U28a.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U28a.png");
                        Instance.FixColliders();
						AudioSource AS = Instance.AddComponent<AudioSource>();
                        AS.minDistance = 1;
                        AS.maxDistance = 3;
                        int index = 0;
                        AudioClip[] AudioData = new AudioClip[]
                        {
                            ModAPI.LoadSound("Sounds/CHEGOU.mp3"),
                        };
                        Instance.AddComponent<UseEventTrigger>().Action = () =>
                        {
                            AS.clip = AudioData[index];
                            AS.Play();

                            index++;
                            if (index == AudioData.Length) index = 0;
};
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "RECORDE magazine",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "Holds 12 10mm caseless rounds.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/U28b.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/U28b.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                    NameOverride = "Zarya Nova Wrecked",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "It's a good cover to be honest.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T3.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/T3.png");
                        Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Metal Cube"),
                    NameOverride = "Kage Fury Wrecked",
                    NameToOrderByOverride = "Z2",
                    DescriptionOverride = "It’s now just a pile of broken dreams and mangled metal.",
	        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T4.png"),
                    CategoryOverride = ModAPI.FindCategory("Blitz"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/T4.png");
                        Instance.FixColliders();
                    }
                }
            );
ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Soap"),
        NameOverride = "Amerikanika Burger",
        NameToOrderByOverride = "A1",
        DescriptionOverride = "Packed with calories, grease, and synthetic meat—it's almost like it brings you back to life.",
        ThumbnailOverride = ModAPI.LoadSprite("Thumbs/T2.png"),
        CategoryOverride = ModAPI.FindCategory("Blitz"),
        AfterSpawn = (Instance) =>
        {
            Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Sprites/T2.png");
            Instance.FixColliders();
                Instance.AddComponent<LifeSyringe>();
            Instance.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");
            var behaviour = Instance.AddComponent<GasExplosiveBehaviour>();
            UnityEngine.Object.Destroy(Instance.GetComponent<ExplosiveBehaviour>());

           var ainmedagatilho = Instance.AddComponent<UseEventTrigger>().Action = () =>
{
    behaviour.Explode();
};

            var actOnCollide = Instance.AddComponent<ActOnCollide>();
            actOnCollide.ImpactForceThreshold = 0.5f;
            actOnCollide.DispatchChance = 1.0f;
            actOnCollide.Actions = new UnityEngine.Events.UnityEvent();

actOnCollide.Actions.AddListener(() =>
{
    behaviour.Explode();
});

        }
    }
);
    }

public class MortarControl : MonoBehaviour
{
    private HingeJoint2D hinge;
    private JointMotor2D motor;

    void Start()
    {
        hinge = GetComponent<HingeJoint2D>();
        if (hinge != null)
        {
            motor = hinge.motor;
        }
    }

    void Update()
    {
        if (hinge != null)
        {
            if (Input.GetKey(KeyCode.S))
            {
                motor.motorSpeed = 10f;
            }
            else if (Input.GetKey(KeyCode.W))
            {
                motor.motorSpeed = -10f;
            }
            else
            {
                motor.motorSpeed = 0f;
            }

            hinge.motor = motor;
        }
    }
}
public class TemperatureKeeper : MonoBehaviour
{
    private PhysicalBehaviour target;
    private float constantTemperature;

    public bool IsActive { get; private set; } = false;

    public void SetTarget(PhysicalBehaviour target, float temperature)
    {
        this.target = target;
        this.constantTemperature = temperature;
    }

    public void Activate()
    {
        if (!IsActive && target != null)
        {
            target.Temperature = constantTemperature;
            IsActive = true;
        }
    }

    public void Deactivate()
    {
        if (IsActive)
        {
            target.Temperature = 0f;
            IsActive = false;
        }
    }

    private void Update()
    {
        if (IsActive && target != null)
        {
            target.Temperature = constantTemperature;
        }
    }
}
    public class FireMeleeBehaviour : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(CheckForLimb());
        }

        IEnumerator CheckForLimb()
        {
            yield return new WaitForSeconds(0.1f);
            foreach (var item in gameObject.GetComponents<SliderJoint2D>())
            {
                item.connectedBody.gameObject.GetComponent<PhysicalBehaviour>().Ignite();
                item.connectedBody.gameObject.GetComponent<PhysicalBehaviour>().BurnIntensity = 800;
            }
            StartCoroutine(CheckForLimb());
        }
    }
    public class BurstFireAdapter : MonoBehaviour
    {
        public float Interval = 0.1f;
        public int BurstCount = 3;

        private bool busy = false;

        private CanShoot firearm;

        private void Awake()
        {
            firearm = GetComponent<CanShoot>();
        }

        private void Use()
        {
            StartCoroutine(Burst());
        }

        private System.Collections.IEnumerator Burst()
        {
            if (busy) yield break;
            busy = true;
            for (int i = 0; i < BurstCount - 1; i++)
            {
                yield return new WaitForSeconds(Interval);
                firearm.Shoot();
            }
            busy = false;
        }
}
public class ChargeKeeper : MonoBehaviour
{
    private PhysicalBehaviour target;
    private float constantValue;
    private Coroutine chargeCoroutine;

    public bool IsActive { get; private set; } = false;

    public void SetTarget(PhysicalBehaviour target, float value)
    {
        this.target = target;
        this.constantValue = value;
    }

    public void Activate()
    {
        if (!IsActive && target != null)
        {
            chargeCoroutine = StartCoroutine(KeepChargeConstant());
            IsActive = true;
        }
    }

    public void Deactivate()
    {
        if (IsActive)
        {
            StopCoroutine(chargeCoroutine);
            IsActive = false;

            if (target != null)
            {
                target.Charge = 0f;
            }
        }
    }

    private IEnumerator KeepChargeConstant()
    {
        while (true)
        {
            if (target != null)
            {
                target.Charge = constantValue;
            }
            yield return null;
        }
}
}
    public class PoisonedMeleeBehaviour : MonoBehaviour
    {
        private string potion = "ACID";
        public void Start()
        {

            
            StartCoroutine(CheckForLimb());
        }

  IEnumerator CheckForLimb()
{
    yield return new WaitForSeconds(0.1f);
    foreach (var item in gameObject.GetComponents<SliderJoint2D>())
    {
        item.connectedBody.gameObject.GetComponent<CirculationBehaviour>().AddLiquid(Liquid.GetLiquid(potion), 100);
    }
            StartCoroutine(CheckForLimb());
     }
        }
    }
    public class synthblood : Blood
    {
        public new const string ID = "synthblood";
        public new const float RedColorValue = 0.95f;
        public new const float GreenColorValue = 0.95f;
        public new const float BlueColorValue = 0.85f;
        public new const float TransparencyValue = 1.0f;
 
        public synthblood() => this.Color = new Color(RedColorValue, GreenColorValue, BlueColorValue, TransparencyValue);
 
        public override void OnEnterContainer(BloodContainer container)
        {
 
        }
 
        public override void OnEnterLimb(LimbBehaviour limb)
        {
            if (limb.SpeciesIdentity == "Android")
                limb.PhysicalBehaviour.Charge += 0.1f;
            if (!(limb.SpeciesIdentity == "Gorse"))
                return;
            limb.Health -= 0.25f;
        }
 
        public override void OnExitContainer(BloodContainer container)
        {    
        
        }
    }
}
