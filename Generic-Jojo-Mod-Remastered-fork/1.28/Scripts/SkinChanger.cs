using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mod
{
    public class SkinChanger : MonoBehaviour
    {
      public string SkinName;
      public Texture2D Skin;
      public Texture2D defaultskin;
      public GameObject HatObject;
      public Sprite Hat;
      public Sprite Hat2;
      public Sprite Hat3;
      public Sprite Hat4;
      public Sprite Hat5;
      public Sprite Hat6;
      public Sprite Hat7;
      public Sprite Hat8;
      public string Skin2Name;
      public Texture2D Skin2;
      public string Skin3Name;
      public Texture2D Skin3;
      public string Skin4Name;
      public Texture2D Skin4;
      public string Skin5Name;
      public Texture2D Skin5;
      public string Skin6Name;
      public Texture2D Skin6;
      public string Skin7Name;
      public Texture2D Skin7;
      
      public Color ogcolor;
      public Color color1;
      public Color color2;
      public Color color3;
      public Color color4;
      public Color color5;
      public Color color6;
      public Color color7;

      public void UltSkin()
      {
        gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
          if (HatObject != null && Hat2 != null)
          {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
          }
      }

      public void RandomSkin()
      {
        float Skins = 1f;

        if (Skin2 != null)
            {
              Skins += 1f;
            }
            if (Skin3 != null)
            {
              Skins += 1f;
            }
            if (Skin4 != null)
            {
              Skins += 1f;
            }

        if (Skins == 1f)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        else
        {
          if (Skins == 2f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(2);
            if (number == 2)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
          }
          else
          {


            if (Skins == 3f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(3);
            if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
        }
        else
        {
          if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        }
          }

          else
          {
            if (Skins == 4f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(4);
            if (number == 4)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
        }
        else
        {
          if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
        }
        else
        {
          if (number == 2)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        }
        }
          }
          }


          }
        }
      }

      public void Start()
      {
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          ogcolor = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          ogcolor = transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color;
        }
        defaultskin = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
        {
          HatObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject;
          Hat = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
        }
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("def", "Change Skin to Default", "Change Skin to Default", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(defaultskin);
                  if (HatObject != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = ogcolor;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
        }
                })
            }));
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("change", "Change Skin to " + SkinName, "Change Skin to " + SkinName, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                  if (HatObject != null && Hat2 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color1;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color1;
        }
                })
            }));
            if (Skin2 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chang2e", "Change Skin to " + Skin2Name, "Change Skin to " + Skin2Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
                  if (HatObject != null && Hat3 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat3;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color2;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color2;
        }
                })
            }));
            }
            if (Skin3 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha3nge", "Change Skin to " + Skin3Name, "Change Skin to " + Skin3Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
                  if (HatObject != null && Hat4 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat4;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color3;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color3;
        }
                })
            }));
            }
            if (Skin4 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chan4ge", "Change Skin to " + Skin4Name, "Change Skin to " + Skin4Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
                  if (HatObject != null && Hat5 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat5;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color4;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color4;
        }
                })
            }));
            }
            if (Skin5 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha5nge", "Change Skin to " + Skin5Name, "Change Skin to " + Skin5Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin5);
                  if (HatObject != null && Hat6 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat6;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color5;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color5;
        }
                })
            }));
            }
            if (Skin6 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha6nge", "Change Skin to " + Skin6Name, "Change Skin to " + Skin6Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin6);
                  if (HatObject != null && Hat7 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat7;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color6;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color6;
        }
                })
            }));
            }
            if (Skin7 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha7nge", "Change Skin to " + Skin7Name, "Change Skin to " + Skin7Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin7);
                  if (HatObject != null && Hat8 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat8;
                  }
                  if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color7;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color7;
        }
                })
            }));
            }
      }
    }
    public class TuskChanger : MonoBehaviour
    {
      public string SkinName;
      public Texture2D Skin;
      public Texture2D defaultskin;
      public GameObject HatObject;
      public GameObject DressObject;
      public Sprite Hat;
      public Sprite Dress; 
      public Sprite Dress2; 
      public Sprite Dress3; 
      public Sprite Hat2;
      public Sprite Hat3;
      public Sprite Hat4;
      public Sprite Hat5;
      public string Skin2Name;
      public Texture2D Skin2;
      public string Skin3Name;
      public Texture2D Skin3;
      public string Skin4Name;
      public Texture2D Skin4;

      public void UltSkin()
      {
        gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    DressObject.GetComponent<SpriteRenderer>().sprite = Dress2;
      }

      public void Start()
      {
        defaultskin = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].transform.Find("brea2"))
        {
          HatObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("brea2").gameObject;
          DressObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea3").gameObject;
          Hat = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("brea2").gameObject.GetComponent<SpriteRenderer>().sprite;
          Dress = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea3").gameObject.GetComponent<SpriteRenderer>().sprite;
        }
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("def", "Change Skin to Default", "Change Skin to Default", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(defaultskin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat;
                    DressObject.GetComponent<SpriteRenderer>().sprite = Dress;
                })
            }));
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("change", "Change Skin to " + SkinName, "Change Skin to " + SkinName, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    DressObject.GetComponent<SpriteRenderer>().sprite = Dress2;
                })
            }));
            if (Skin2 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chang2e", "Change Skin to " + Skin2Name, "Change Skin to " + Skin2Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat3;
                    DressObject.GetComponent<SpriteRenderer>().sprite = Dress3;
                })
            }));
            }
            if (Skin3 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha3nge", "Change Skin to " + Skin3Name, "Change Skin to " + Skin3Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
                  if (HatObject != null && Hat4 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat4;
                  }
                })
            }));
            }
            if (Skin4 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chan4ge", "Change Skin to " + Skin4Name, "Change Skin to " + Skin4Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
                  if (HatObject != null && Hat5 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat5;
                  }
                })
            }));
            }
      }
      }
      public class TWChanger : MonoBehaviour
    {
      public string SkinName;
      public Texture2D Skin;
      public Texture2D defaultskin;
      public GameObject HatObject;
      public GameObject UpperObject;
      public GameObject MiddleObject;
      public GameObject LowerObject;
      public Sprite Hat;
      public Sprite Upper; 
      public Sprite Middle;
      public Sprite Lower;
      public Sprite Hat2;
      public Sprite Upper2; 
      public Sprite Middle2;
      public Sprite Lower2;
      public Sprite Hat3;
      public Sprite Upper3; 
      public Sprite Middle3;
      public Sprite Lower3;
      public string Skin2Name;
      public Texture2D Skin2;
      public string Skin3Name;
      public Texture2D Skin3;
      public string Skin4Name;
      public Texture2D Skin4;
      public Color ogcolor;
      public Color color1;
      public Color color2;
      public Color color3;
      public Color color4;

      public void UltSkin()
      {
        gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    UpperObject.GetComponent<SpriteRenderer>().sprite = Upper2;
                    MiddleObject.GetComponent<SpriteRenderer>().sprite = Middle2;
                    LowerObject.GetComponent<SpriteRenderer>().sprite = Lower2;
      }

      public void Start()
      {
        defaultskin = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          ogcolor = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          ogcolor = transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color;
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
        {
          HatObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject;
          UpperObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("brea2").gameObject;
          MiddleObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.Find("brea3").gameObject;
          LowerObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea5").gameObject;
          Hat = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
          Upper = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.transform.Find("brea2").gameObject.GetComponent<SpriteRenderer>().sprite;
          Middle = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.Find("brea3").gameObject.GetComponent<SpriteRenderer>().sprite;
          Lower = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea5").gameObject.GetComponent<SpriteRenderer>().sprite;
        }
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("def", "Change Skin to Default", "Change Skin to Default", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(defaultskin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat;
                    UpperObject.GetComponent<SpriteRenderer>().sprite = Upper;
                    MiddleObject.GetComponent<SpriteRenderer>().sprite = Middle;
                    LowerObject.GetComponent<SpriteRenderer>().sprite = Lower;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = ogcolor;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
        }
                })
            }));
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("change", "Change Skin to " + SkinName, "Change Skin to " + SkinName, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    UpperObject.GetComponent<SpriteRenderer>().sprite = Upper2;
                    MiddleObject.GetComponent<SpriteRenderer>().sprite = Middle2;
                    LowerObject.GetComponent<SpriteRenderer>().sprite = Lower2;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color1;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color1;
        }
                })
            }));
            if (Skin2 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chang2e", "Change Skin to " + Skin2Name, "Change Skin to " + Skin2Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat3;
                    UpperObject.GetComponent<SpriteRenderer>().sprite = Upper3;
                    MiddleObject.GetComponent<SpriteRenderer>().sprite = Middle3;
                    LowerObject.GetComponent<SpriteRenderer>().sprite = Lower3;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color2;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color2;
        }
                })
            }));
            }
            if (Skin3 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha3nge", "Change Skin to " + Skin3Name, "Change Skin to " + Skin3Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);

                })
            }));
            }
            if (Skin4 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chan4ge", "Change Skin to " + Skin4Name, "Change Skin to " + Skin4Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);

                })
            }));
            }
      }
      }
      public class DiamondChanger : MonoBehaviour
    {
      public string SkinName;
      public Texture2D Skin;
      public Texture2D defaultskin;
      public GameObject HatObject;
      public GameObject ArmObject1;
      public GameObject ArmObject2;
      public GameObject BallsObject;
      public Sprite Hat;
      public Sprite Arms;
      public Sprite Balls; 
      public Sprite Arms2;
      public Sprite Arms3;
      public Sprite Balls2; 
      public Sprite Balls3; 
      public Sprite Hat2;
      public Sprite Hat3;
      public Sprite Hat4;
      public Sprite Hat5;
      public string Skin2Name;
      public Texture2D Skin2;
      public string Skin3Name;
      public Texture2D Skin3;
      public string Skin4Name;
      public Texture2D Skin4;
      public Color ogcolor;
      public Color color1;
      public Color color2;
      public Color color3;
      public Color color4;

      public void UltSkin()
      {
        gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    BallsObject.GetComponent<SpriteRenderer>().sprite = Balls2;
                    ArmObject1.GetComponent<SpriteRenderer>().sprite = Arms2;
                    ArmObject2.GetComponent<SpriteRenderer>().sprite = Arms2;
      }

      public void Start()
      {
        defaultskin = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
         if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          ogcolor = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          ogcolor = transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color;
        }
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform.Find("brea"))
        {
          HatObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject;
          ArmObject1 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject.transform.Find("brea3").gameObject;
          ArmObject2 = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject.transform.Find("brea4").gameObject;
          BallsObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea5").gameObject;
          Hat = HatObject.gameObject.GetComponent<SpriteRenderer>().sprite;
          Balls = BallsObject.gameObject.GetComponent<SpriteRenderer>().sprite;
          Arms = ArmObject2.gameObject.GetComponent<SpriteRenderer>().sprite;
        }
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("def", "Change Skin to Default", "Change Skin to Default", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(defaultskin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat;
                    BallsObject.GetComponent<SpriteRenderer>().sprite = Balls;
                    ArmObject1.GetComponent<SpriteRenderer>().sprite = Arms;
                    ArmObject2.GetComponent<SpriteRenderer>().sprite = Arms;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = ogcolor;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = ogcolor;
        }
                })
            }));
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("change", "Change Skin to " + SkinName, "Change Skin to " + SkinName, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    BallsObject.GetComponent<SpriteRenderer>().sprite = Balls2;
                    ArmObject1.GetComponent<SpriteRenderer>().sprite = Arms2;
                    ArmObject2.GetComponent<SpriteRenderer>().sprite = Arms2;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color1;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color1;
        }
                })
            }));
            if (Skin2 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chang2e", "Change Skin to " + Skin2Name, "Change Skin to " + Skin2Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat3;
                    BallsObject.GetComponent<SpriteRenderer>().sprite = Balls3;
                    ArmObject1.GetComponent<SpriteRenderer>().sprite = Arms3;
                    ArmObject2.GetComponent<SpriteRenderer>().sprite = Arms3;
                    if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>())
        {
          transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<Summon>().GeneralColour = color2;
        }
        if (transform.root.gameObject.transform.Find("aura"))
        {
          transform.root.gameObject.transform.Find("aura").gameObject.GetComponent<SpriteRenderer>().color = color2;
        }
                })
            }));
            }
            if (Skin3 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha3nge", "Change Skin to " + Skin3Name, "Change Skin to " + Skin3Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
                  if (HatObject != null && Hat4 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat4;
                  }
                })
            }));
            }
            if (Skin4 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chan4ge", "Change Skin to " + Skin4Name, "Change Skin to " + Skin4Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
                  if (HatObject != null && Hat5 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat5;
                  }
                })
            }));
            }
      }
      }
      public class PucciSkinChanger : MonoBehaviour
    {
      public string SkinName;
      public Texture2D Skin;
      public Texture2D defaultskin;
      public GameObject HatObject;
      public Sprite Hat;
      public Sprite Hat2;
      public Sprite Hat3;
      public Sprite Hat4;
      public Sprite Hat5;
      public string Skin2Name;
      public Texture2D Skin2;
      public string Skin3Name;
      public Texture2D Skin3;
      public string Skin4Name;
      public Texture2D Skin4;

      public void RandomSkin()
      {
        float Skins = 1f;

        if (Skin2 != null)
            {
              Skins += 1f;
            }
            if (Skin3 != null)
            {
              Skins += 1f;
            }
            if (Skin4 != null)
            {
              Skins += 1f;
            }

        if (Skins == 1f)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        else
        {
          if (Skins == 2f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(2);
            if (number == 2)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
          }
          else
          {


            if (Skins == 3f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(3);
            if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
        }
        else
        {
          if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        }
          }

          else
          {
            if (Skins == 4f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(4);
            if (number == 4)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
        }
        else
        {
          if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
        }
        else
        {
          if (number == 2)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        }
        }
          }
          }


          }
        }
      }

      public void Start()
      {
        defaultskin = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.Find("brea"))
        {
          HatObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea").gameObject;
          Hat = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
        }
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("def", "Change Skin to Default", "Change Skin to Default", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(defaultskin);
                  if (HatObject != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat;
                  }
                })
            }));
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("change", "Change Skin to " + SkinName, "Change Skin to " + SkinName, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                  if (HatObject != null && Hat2 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                  }
                })
            }));
            if (Skin2 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chang2e", "Change Skin to " + Skin2Name, "Change Skin to " + Skin2Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
                  if (HatObject != null && Hat3 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat3;
                  }
                })
            }));
            }
            if (Skin3 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha3nge", "Change Skin to " + Skin3Name, "Change Skin to " + Skin3Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
                  if (HatObject != null && Hat4 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat4;
                  }
                })
            }));
            }
            if (Skin4 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chan4ge", "Change Skin to " + Skin4Name, "Change Skin to " + Skin4Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
                  if (HatObject != null && Hat5 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat5;
                  }
                })
            }));
            }
      }
    }
     public class CSkinChanger : MonoBehaviour
    {
      public string SkinName;
      public Texture2D Skin;
      public Texture2D defaultskin;
      public GameObject HatObject;
      public Sprite Hat;
      public Sprite Hair;
      public Sprite Hair2;
      public Sprite Hat2;
      public GameObject HairObject;
      public Sprite Hat3;
      public Sprite Hat4;
      public Sprite Hat5;
      public string Skin2Name;
      public Texture2D Skin2;
      public string Skin3Name;
      public Texture2D Skin3;
      public string Skin4Name;
      public Texture2D Skin4;

      public void RandomSkin()
      {
        float Skins = 1f;

        if (Skin2 != null)
            {
              Skins += 1f;
            }
            if (Skin3 != null)
            {
              Skins += 1f;
            }
            if (Skin4 != null)
            {
              Skins += 1f;
            }

        if (Skins == 1f)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        else
        {
          if (Skins == 2f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(2);
            if (number == 2)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
          }
          else
          {


            if (Skins == 3f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(3);
            if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
        }
        else
        {
          if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        }
          }

          else
          {
            if (Skins == 4f)
          {
            System.Random rand = new System.Random();
            var number = rand.Next(4);
            if (number == 4)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
        }
        else
        {
          if (number == 3)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
        }
        else
        {
          if (number == 2)
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
        }
        else
        {
          gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
        }
        }
        }
          }
          }


          }
        }
      }

      public void UltSkin()
      {
        gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                  if (HatObject != null && Hat2 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    HairObject.GetComponent<SpriteRenderer>().sprite = Hair2;
                  }
      }

      public void Start()
      {
        defaultskin = gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].transform.Find("brea2"))
        {
          HatObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea2").gameObject;
          Hat = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.transform.Find("brea2").gameObject.GetComponent<SpriteRenderer>().sprite;
          HairObject = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject;
          Hair = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.transform.Find("brea").gameObject.GetComponent<SpriteRenderer>().sprite;
        }
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("def", "Change Skin to Default", "Change Skin to Default", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(defaultskin);
                  if (HatObject != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat;
                    HairObject.GetComponent<SpriteRenderer>().sprite = Hair;
                  }
                })
            }));
        gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("change", "Change Skin to " + SkinName, "Change Skin to " + SkinName, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin);
                  if (HatObject != null && Hat2 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat2;
                    HairObject.GetComponent<SpriteRenderer>().sprite = Hair2;
                  }
                })
            }));
            if (Skin2 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chang2e", "Change Skin to " + Skin2Name, "Change Skin to " + Skin2Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin2);
                  if (HatObject != null && Hat3 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat3;
                  }
                })
            }));
            }
            if (Skin3 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("cha3nge", "Change Skin to " + Skin3Name, "Change Skin to " + Skin3Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin3);
                  if (HatObject != null && Hat4 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat4;
                  }
                })
            }));
            }
            if (Skin4 != null)
            {
              gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("chan4ge", "Change Skin to " + Skin4Name, "Change Skin to " + Skin4Name, new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                  gameObject.GetComponent<LimbBehaviour>().Person.SetBodyTextures(Skin4);
                  if (HatObject != null && Hat5 != null)
                  {
                    HatObject.GetComponent<SpriteRenderer>().sprite = Hat5;
                  }
                })
            }));
            }
      }
    }
}
