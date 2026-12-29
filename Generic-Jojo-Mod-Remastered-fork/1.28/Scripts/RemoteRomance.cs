using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;

namespace Mod
{
  public class RemoteRomance : MonoBehaviour
  {
      public GameObject Clone;
      bool enabled = false;

      public void Update()
      {
          if (Clone != null)
          {
              var p = Clone.gameObject.GetComponent<PersonBehaviour>();
              var u = transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject.GetComponent<PersonBehaviour>();

              p.Limbs[0].gameObject.transform.position = u.Limbs[0].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[0].transform.rotation = u.Limbs[0].gameObject.transform.rotation;

              p.Limbs[1].gameObject.transform.position = u.Limbs[1].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[1].transform.rotation = u.Limbs[1].gameObject.transform.rotation;

              p.Limbs[2].gameObject.transform.position = u.Limbs[2].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[2].transform.rotation = u.Limbs[2].gameObject.transform.rotation;

              p.Limbs[3].gameObject.transform.position = u.Limbs[3].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[3].transform.rotation = u.Limbs[3].gameObject.transform.rotation;

              p.Limbs[4].gameObject.transform.position = u.Limbs[4].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[4].transform.rotation = u.Limbs[4].gameObject.transform.rotation;

              p.Limbs[5].gameObject.transform.position = u.Limbs[5].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[5].transform.rotation = u.Limbs[5].gameObject.transform.rotation;

              p.Limbs[6].gameObject.transform.position = u.Limbs[6].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[6].transform.rotation = u.Limbs[6].gameObject.transform.rotation;

              p.Limbs[7].gameObject.transform.position = u.Limbs[7].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[7].transform.rotation = u.Limbs[7].gameObject.transform.rotation;

              p.Limbs[8].gameObject.transform.position = u.Limbs[8].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[8].transform.rotation = u.Limbs[8].gameObject.transform.rotation;

              p.Limbs[9].gameObject.transform.position = u.Limbs[9].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[9].transform.rotation = u.Limbs[9].gameObject.transform.rotation;

              p.Limbs[10].gameObject.transform.position = u.Limbs[10].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[10].transform.rotation = u.Limbs[10].gameObject.transform.rotation;

              p.Limbs[11].gameObject.transform.position = u.Limbs[11].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[11].transform.rotation = u.Limbs[11].gameObject.transform.rotation;

              p.Limbs[12].gameObject.transform.position = u.Limbs[12].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[12].transform.rotation = u.Limbs[12].gameObject.transform.rotation;

              p.Limbs[13].gameObject.transform.position = u.Limbs[13].gameObject.transform.position + Vector3.right * 7f;
              p.Limbs[13].transform.rotation = u.Limbs[13].gameObject.transform.rotation;
          }
      }

      public void Use()
      {
        if (!enabled)
        {
            var skina = Instantiate(transform.root.gameObject.GetComponent<StandToUser>().User.transform.root.gameObject);
            var skin = skina.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject.GetComponent<LimbBehaviour>().SkinMaterialHandler.renderer.sprite.texture;
            Clone = GameObject.Instantiate(ModAPI.FindSpawnable("Human").Prefab);
            Clone.gameObject.GetComponent<PersonBehaviour>().SetBodyTextures(skin);
            enabled = true;
            Destroy(skina);
        }
        else
        {
            Destroy(Clone);
            enabled = false;
        }
      }
  }
}
