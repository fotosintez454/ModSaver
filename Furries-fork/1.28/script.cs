using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Security.Permissions;
using UnityEngine;
using UnityEngine.Events;

namespace furrymod {
public class BombCollar : MonoBehaviour
{
	void Awake()
	{
		this.Limb = gameObject.GetComponent < LimbBehaviour > ();
		this.Person = this.Limb.Person;
		StartCoroutine(Dropdown());
	}
	IEnumerator Dropdown() {
      while (true) {
        yield
        return new WaitForSeconds(1.0f);
        timer--;
		
        if (timer == 0 && this.Limb.IsConsideredAlive) {
          UnityEngine.Object.Destroy(gameObject.transform.parent.gameObject);
        }
        yield
        return null;
      }
    }
	void Update()
	{
		this.PainLevel = this.Person.PainLevel;
		if ( this.PainLevel > 0.8f || !Limb.IsConsideredAlive || Limb.IsDismembered)
		{
			 ModAPI.Notify("error: Instance.timer is undefined.");
			timer = timerdefault;
		}
	}
	[SkipSerialisation]
	public float timerdefault = 200f;
	public float timer = 200f;
	[SkipSerialisation]
	public float PainLevel;
	[SkipSerialisation]
	public LimbBehaviour Limb;
	[SkipSerialisation]
	public PersonBehaviour Person;
}
public class EmpExplode : MonoBehaviour 
{
	void OnEMPHit()
	{
		ExplosionCreator.CreateFragmentationExplosion(
            32, 
            transform.position, 
            4, 
            7, 
            true, 
            false, 
            0.5f);
	}
}
public class EffectRemoval : MonoBehaviour
{
	void Start()
	{
		StartCoroutine(Dropdown());
	}
	void checkforcomponents()
	{
}
	IEnumerator Dropdown() {
      while (true) {
        yield
        return new WaitForSeconds(1.0f);
        checkforcomponents();
        yield
        return null;
      }
    }
}
public class Mod {
    public static void Main() {
      ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Fox Fursona",
        DescriptionOverride = "Some Furry with a fox fursona. Kill at all cost.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("skin.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                     childObject.transform.position = Instance.transform.position;
                     childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObject.transform.localScale = new Vector3(1f, 1f);
                     var childSprite = childObject.AddComponent < SpriteRenderer > ();
                     childSprite.sprite = ModAPI.LoadSprite("fuckthem.png");
                     childSprite.sortingLayerName = "Top";
					 	var childObjectF = new GameObject("what");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("fur.png");
                     childSpriteF.sortingLayerName = "Top";
							  }
						  }
					   );
					   ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Chinese Goop Fursona",
        DescriptionOverride = "what. please burn it." + Environment.NewLine + Environment.NewLine + Environment.NewLine + Environment.NewLine + Environment.NewLine + "im pretty sure this is cum",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("chinesegoop.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			var childObject = new GameObject("what");
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                     childObject.transform.position = Instance.transform.position;
                     childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObject.transform.localScale = new Vector3(1f, 1f);
                     var childSprite = childObject.AddComponent < SpriteRenderer > ();
                     childSprite.sprite = ModAPI.LoadSprite("tail_goop.png");
                     childSprite.sortingLayerName = "Top";
					 	var childObjectF = new GameObject("what");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("chinesegoopwhitefur.png");
                     childSpriteF.sortingLayerName = "Top";
							  }
						  }
					   );
					   ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Wolf Fursuiter (Black and white)",
        DescriptionOverride = "MoonLight. jesus christ this one is annoying",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("moonlight.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                     childObject.transform.position = Instance.transform.position;
                     childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObject.transform.localScale = new Vector3(1f, 1f);
                     var childSprite = childObject.AddComponent < SpriteRenderer > ();
                     childSprite.sprite = ModAPI.LoadSprite("white_tail.png");
                     childSprite.sortingLayerName = "Top";
					 	var childObjectF = new GameObject("what");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0.056f, 0.044f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("mn_fur.png");
                     childSpriteF.sortingLayerName = "Top";
							  }
						  }
					   );
					   ModAPI.Register(
					   new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Shark Fursona",
        DescriptionOverride = "Im gonna be honest,i totally botched this sprite.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("shark.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
					 
					 	var childObjectF = new GameObject("Accesories");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0f, 0.2f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("shark_fur.png");
                     childSpriteF.sortingLayerName = "Top";
					 
					 var childObjectG = new GameObject("Fin");
                     childObjectG.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                     childObjectG.transform.position = Instance.transform.position;
                     childObjectG.transform.localPosition = new Vector3(-0.185f,0f);
                     childObjectG.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteG = childObjectG.AddComponent < SpriteRenderer > ();
                     childSpriteG.sprite = ModAPI.LoadSprite("sharkfin_middle.png");
					 childSpriteG.sortingOrder = Instance.transform.Find("Body").Find("MiddleBody").gameObject.GetComponent < SpriteRenderer > ().sortingOrder+1;
							  }
						  }
					   );
					   ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Protodegen",
        DescriptionOverride = "Some Furry with a fox fursona. Kill at all cost. EMP bombs could work but well,nah.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("protoview.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("skin.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EmpExplode));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                     childObject.transform.position = Instance.transform.position;
                     childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObject.transform.localScale = new Vector3(1f, 1f);
                     var childSprite = childObject.AddComponent < SpriteRenderer > ();
                     childSprite.sprite = ModAPI.LoadSprite("fuckthem.png");
                     childSprite.sortingLayerName = "Top";
					 	var childObjectF = new GameObject("what");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0.15f, 0.043f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("protohat.png");
                     childSpriteF.sortingLayerName = "Top";
							  }
						  }
					   );
					   ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Reviewer Protodegen",
        DescriptionOverride = "Mono. Bomb Collar enabled.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("revview.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("reviewerproto.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (BombCollar));
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EmpExplode));
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                     childObject.transform.position = Instance.transform.position;
                     childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObject.transform.localScale = new Vector3(1f, 1f);
                     var childSprite = childObject.AddComponent < SpriteRenderer > ();
                     childSprite.sprite = ModAPI.LoadSprite("reviewtail.png");
                     childSprite.sortingLayerName = "Top";
					 	var childObjectF = new GameObject("what");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0.13f, 0.057225f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("revieweredegen.png",2f);
                     childSpriteF.sortingLayerName = "Top";
							  }
						  }
					   );
					   ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Dr. K-ringe",
        DescriptionOverride = "This man is filled with hardcore cringe",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("labt.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("chineselab.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                     childObject.transform.position = Instance.transform.position;
                     childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObject.transform.localScale = new Vector3(1f, 1f);
                     var childSprite = childObject.AddComponent < SpriteRenderer > ();
                     childSprite.sprite = ModAPI.LoadSprite("white_tail.png");
                     childSprite.sortingLayerName = "Top";
					 	var childObjectF = new GameObject("what");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0.0282f, 0.043f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("labmask.png");
                     childSpriteF.sortingLayerName = "Top";
							  }
						  }
					   );
					    ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Italian Furry????",
        DescriptionOverride = "This guy actually might be a spy. Anyways, I'm an italian and this is accurate. Please don't kill this man ok? He might be a spy.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("italian.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                     childObject.transform.position = Instance.transform.position;
                     childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObject.transform.localScale = new Vector3(1f, 1f);
                     var childSprite = childObject.AddComponent < SpriteRenderer > ();
                     childSprite.sprite = ModAPI.LoadSprite("fuckthem.png");
                     childSprite.sortingLayerName = "Top";
					 
					 	var childObjectF = new GameObject("what");
                     childObjectF.transform.SetParent(Instance.transform.Find("Head"));
                     childObjectF.transform.position = Instance.transform.position;
                     childObjectF.transform.localPosition = new Vector3(0.085f, 0.04f);
                     childObjectF.transform.localScale = new Vector3(1f, 1f);
                     var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
                     childSpriteF.sprite = ModAPI.LoadSprite("italian_stuff.png");
                     childSpriteF.sortingLayerName = "Top";
							  }
						  }
					   );
					   
					   
					   
	ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Wolf Fursuiter (Black)",
        DescriptionOverride = "Furry who really is attatched to his character.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view_black.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("black_fur.png");
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
            childObject.transform.position = Instance.transform.position;
            childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObject.transform.localScale = new Vector3(1f, 1f);
            
			var childSprite = childObject.AddComponent < SpriteRenderer > ();
            childSprite.sprite = ModAPI.LoadSprite("black_tail.png");
            childSprite.sortingLayerName = "Top";
					 
			var childObjectF = new GameObject("what_3");
            childObjectF.transform.SetParent(Instance.transform.Find("Head"));
            childObjectF.transform.position = Instance.transform.position;
            childObjectF.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObjectF.transform.localScale = new Vector3(1f, 1f);
                     
			var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
            childSpriteF.sprite = ModAPI.LoadSprite("black_hats.png");
            childSpriteF.sortingLayerName = "Top";
        }
      }
	 );
	 
	 ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Arctic Fox",
        DescriptionOverride = "Would be useful in russia. At least.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view_black.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("arctic_fox.png");
			var person = Instance.GetComponent<PersonBehaviour>();
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
            person.SetBodyTextures(skin, null, null, 1);
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
            childObject.transform.position = Instance.transform.position;
            childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObject.transform.localScale = new Vector3(1f, 1f);
            
			var childSprite = childObject.AddComponent < SpriteRenderer > ();
            childSprite.sprite = ModAPI.LoadSprite("white_tail.png");
            childSprite.sortingLayerName = "Top";
					 
			var childObjectF = new GameObject("what_3");
            childObjectF.transform.SetParent(Instance.transform.Find("Head"));
            childObjectF.transform.position = Instance.transform.position;
            childObjectF.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObjectF.transform.localScale = new Vector3(1f, 1f);
                     
			var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
            childSpriteF.sprite = ModAPI.LoadSprite("white_fur.png");
            childSpriteF.sortingLayerName = "Top";
        }
      }
	 );
	 
	 ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Wolf Fursuiter (White + Lime)",
        DescriptionOverride = "Furry who really is attatched to his character.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("White_Furry.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
            childObject.transform.position = Instance.transform.position;
            childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObject.transform.localScale = new Vector3(1f, 1f);
            
			var childSprite = childObject.AddComponent < SpriteRenderer > ();
            childSprite.sprite = ModAPI.LoadSprite("white_tail.png");
            childSprite.sortingLayerName = "Top";
					 
			var childObjectF = new GameObject("what_3");
            childObjectF.transform.SetParent(Instance.transform.Find("Head"));
            childObjectF.transform.position = Instance.transform.position;
            childObjectF.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObjectF.transform.localScale = new Vector3(1f, 1f);
                     
			var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
            childSpriteF.sprite = ModAPI.LoadSprite("white_fur.png");
            childSpriteF.sortingLayerName = "Top";
        }
      }
	 );
	  	ModAPI.Register(
      new Modification() {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Puro (Chinese Furry)",
        DescriptionOverride = "Try putting it near Japanese troops during 1937! Or put it near a japenese furry!! I have a feeling this is going to offend a ton of people.",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("view_black.png"),
        AfterSpawn = (Instance) =>{
			var skin = ModAPI.LoadTexture("chinese_fur.png");
			var person = Instance.GetComponent<PersonBehaviour>();
            person.SetBodyTextures(skin, null, null, 1);
			Instance.transform.Find("Head").gameObject.AddComponent(typeof (EffectRemoval));
			var childObject = new GameObject("what");
            childObject.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
            childObject.transform.position = Instance.transform.position;
            childObject.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObject.transform.localScale = new Vector3(1f, 1f);
            
			var childSprite = childObject.AddComponent < SpriteRenderer > ();
            childSprite.sprite = ModAPI.LoadSprite("black_tail.png");
            childSprite.sortingLayerName = "Top";
					 
			var childObjectF = new GameObject("what_3");
            childObjectF.transform.SetParent(Instance.transform.Find("Head"));
            childObjectF.transform.position = Instance.transform.position;
            childObjectF.transform.localPosition = new Vector3(0.085f, 0.04f);
            childObjectF.transform.localScale = new Vector3(1f, 1f);
                     
			var childSpriteF = childObjectF.AddComponent < SpriteRenderer > ();
            childSpriteF.sprite = ModAPI.LoadSprite("chinese_ears.png");
            childSpriteF.sortingLayerName = "Top";
        }
      }
	 );
		}
  }
}
