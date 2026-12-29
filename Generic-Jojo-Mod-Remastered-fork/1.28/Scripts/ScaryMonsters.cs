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
    public class MonsterSummon : MonoBehaviour
    {
        public GameObject user;

        public void Start()
        {
            if (gameObject.GetComponent<StandToUser>())
            {
                user = gameObject.GetComponent<StandToUser>().User;
                gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.AddComponent<MonsterUnsummon>();
                gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject.GetComponent<MonsterUnsummon>().user = user;
                foreach (var limbs2 in user.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs2.gameObject.layer = 0;
                            limbs2.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                            limbs2.gameObject.AddComponent<FreezeBehaviour>();
                            Destroy(limbs2.transform.root.transform.Find("aura").gameObject);
                            foreach(Transform child in limbs2.gameObject.transform)
                            {
                                if (child.gameObject.GetComponent<SpriteRenderer>())
                                {
                                    child.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                                }
                            }
                        }
                foreach (var limbs in gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Destroy(limbs.gameObject.GetComponent<StandDistance>());
                        }
                Destroy(gameObject.GetComponent<StandToUser>());
            }
        }
    }
    public class MonsterUnsummon : MonoBehaviour
    {
        public GameObject user;

        public void Use()
        {
            user.transform.root.gameObject.transform.position = transform.position;
            foreach (var limbs2 in user.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            limbs2.gameObject.layer = 9;
                            limbs2.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                            Destroy(limbs2.gameObject.GetComponent<FreezeBehaviour>());
                            foreach(Transform child in limbs2.gameObject.transform)
                            {
                                if (child.gameObject.GetComponent<SpriteRenderer>())
                                {
                                    child.gameObject.GetComponent<SpriteRenderer>().color = Color.white;
                                }
                            }
                        }
                        Destroy(transform.root.gameObject);
        }
    }
}
