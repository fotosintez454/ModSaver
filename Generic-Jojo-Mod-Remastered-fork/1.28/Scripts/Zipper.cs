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
    public class Zipper : MonoBehaviour
    {
        public AudioClip lightning = Mod.lightning;
        public AudioSource audioSource;
        public GameObject portal1;
        public GameObject portal2;
        public Sprite ZipperPortal = Mod.zipper;
        public int Zippers = 0;

        public void Start()
        {
            audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        }

        public void Use()
        {
            var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (Zippers == 0)
                        {
                            Zippers = 1;
                            GameObject Item = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                            cast.transform.gameObject.AddComponent<FreezeBehaviour>();
                            cast.transform.gameObject.layer = 10;
                            portal1 = Item;
                            Item.transform.rotation = cast.transform.rotation;
                            Item.transform.SetParent(cast.transform);
                            Item.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                            Item.gameObject.GetComponent<SpriteRenderer>().sprite = ZipperPortal;
                            portal1.gameObject.AddComponent<Portal>();
                            portal1.gameObject.GetComponent<Portal>().portal = portal1;
                            Item.transform.localScale = cast.transform.lossyScale;
                            Item.transform.position = cast.transform.position;
                        }
                        else
                        {
                            if (Zippers == 1)
                            {
                                Zippers = 2;
                                GameObject Item = GameObject.Instantiate(ModAPI.FindSpawnable("Brick").Prefab);
                                cast.transform.gameObject.AddComponent<FreezeBehaviour>();
                            cast.transform.gameObject.layer = 10;
                            portal2 = Item;
                            Item.transform.rotation = cast.transform.rotation;
                            Item.transform.SetParent(cast.transform);
                            Item.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                            portal1.gameObject.GetComponent<Portal>().otherportal = portal2;
                            portal1.gameObject.GetComponent<Portal>().WalkingWhenImTalking();
                            Item.gameObject.GetComponent<SpriteRenderer>().sprite = ZipperPortal;
                            Item.transform.localScale = cast.transform.lossyScale;
                            Item.transform.position = cast.transform.position;
                            }
                        }
                    }
        }
        }
        public class Portal : MonoBehaviour
    {
        public GameObject otherportal;
        public GameObject portal;
        public float beforeAV;
        public Vector2 beforeV;
        public bool IsPortal = false;
        public GameObject remote;

        public void WalkingWhenImTalking()
        {
            portal.AddComponent<P1>();
            portal.GetComponent<P1>().P2 = otherportal;
            otherportal.gameObject.AddComponent<FreezeBehaviour>();
            otherportal.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
            otherportal.AddComponent<P2>();
            otherportal.GetComponent<P2>().P1 = portal;
        }
        
        public void Start()
        {
            portal.gameObject.AddComponent<FreezeBehaviour>();
            portal.gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
            }
    }
    public class P1 : MonoBehaviour
    {
        public GameObject P;
        public GameObject P2;
        

                public void OnTriggerEnter2D(Collider2D other)
        {
             Vector3 CurrentVelocity = other.gameObject.GetComponent<Rigidbody2D>().velocity;
            if (other.gameObject.layer == 9)
            {
                P2.gameObject.AddComponent<wait>();
            other.gameObject.transform.root.gameObject.transform.position = P2.gameObject.transform.position;
   other.gameObject.GetComponent<Rigidbody2D>().velocity = CurrentVelocity;
   
            }
    }
    }
    public class P2 : MonoBehaviour
    {
        public GameObject P;
        public GameObject P1;

                public void OnTriggerEnter2D(Collider2D other)
        {
             Vector3 CurrentVelocity = other.gameObject.GetComponent<Rigidbody2D>().velocity;
            if (other.gameObject.layer == 9)
            {
                P1.gameObject.AddComponent<wait>();
            other.gameObject.transform.root.gameObject.transform.position = P1.gameObject.transform.position;
   other.gameObject.GetComponent<Rigidbody2D>().velocity = CurrentVelocity;
            }
    }
    }
    public class wait :MonoBehaviour
    {

         public IEnumerator poop()
 {
			this.gameObject.layer = 10;
            yield return new WaitForSeconds(0.3f);
            this.gameObject.layer = 9;

 }
        public void Start()
        {
            StartCoroutine(poop());
        }
    }
}
