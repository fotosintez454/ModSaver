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
    public class KCR : MonoBehaviour
    {
        public bool Active = false;
        public GameObject Canvas;
        public GameObject human;
        public AudioClip speech = Mod.speech;
        public AudioSource audioSource;
        public GameObject Camera;
        public GameObject light;
        public GameObject decoy;
        public GameObject decoy2; 
        public int decoys = 6;


        public void Start()
      {
          audioSource = new GameObject().gameObject.AddComponent<AudioSource>();
    audioSource.transform.SetParent(transform, false);
    GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource,false);
    audioSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.75f;
    audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
    audioSource.spatialBlend = 1;
    audioSource.volume = 1;
        Canvas = FindObjectOfType<Canvas>().gameObject;
        Camera = FindObjectOfType<Camera>().gameObject;
      }

        public void Use()
        {
            if (!Active)
            {
                    var cast = Physics2D.CircleCast(this.transform.position, ModAPI.PixelSize * 3f, -this.transform.up, 15f, LayerMask.GetMask("Objects"));
                    if (cast.transform != null && cast.transform.root != this.transform.root)
                    {
                        if (cast.transform.gameObject.GetComponent<LimbBehaviour>())
                        {
                            Active = true;
                            human = cast.transform.root.gameObject;
                        StartCoroutine(RRRRRRR());
                        }
                    }
                    }
        }

        public void Update()
        {
            if (Active)
            {
                Camera.transform.position = human.transform.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                Camera.transform.rotation = human.transform.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.rotation;
                Global.main.CameraControlBehaviour.CurrentlyFollowing.AddRange((IEnumerable<PhysicalBehaviour>) SelectionController.Main.SelectedObjects);
                light.transform.position = new Vector3(human.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position.x, human.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position.y - 2f, human.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.transform.position.z);
            }
        }

        public IEnumerator RRRRRRR() 
        {
            audioSource.PlayOneShot(speech);
            var snow = MapConfig.Instance.Settings.ShallowClone();
            Canvas.SetActive(false);
            Global.main.CameraControlBehaviour.CurrentlyFollowing.Clear();
          Global.main.CameraControlBehaviour.CurrentlyFollowing.Add(gameObject.GetComponent<PhysicalBehaviour>());
            snow.Floodlights = false;
            snow.Fog = true;
            snow.Snow = true;
            snow.Lightning_chance = 0f;
            snow.Ambient_temperature = 10f;
            MapConfig.Instance.ApplySettings(snow);
            light = GameObject.Instantiate(ModAPI.FindSpawnable("Red cathode light").Prefab);
            light.gameObject.AddComponent<FreezeBehaviour>();
            light.gameObject.layer = 0;
            light.gameObject.GetComponent<GlowtubeBehaviour>().Activated = true;
            light.gameObject.GetComponent<GlowtubeBehaviour>().LightSprite.color = Color.red;
            light.gameObject.GetComponent<GlowtubeBehaviour>().ToToggle.color = Color.red;
            yield return new WaitForSeconds(3f);
            var g5 = ModAPI.CreateParticleEffect("PinkExplosion", human.transform.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position);
                g5.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
                yield return new WaitForSeconds(4f);
            foreach (var Limbs in human.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.layer = 10;
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.5f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.5f, ForceMode2D.Impulse);
                            }
                        }
            yield return new WaitForSeconds(2f);
            foreach (var Limbs in human.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.3f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.3f, ForceMode2D.Impulse);
                            }
                        }
                        yield return new WaitForSeconds(2f);
            decoy = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>king crimson requiem").Prefab);
            decoy2 = GameObject.Instantiate(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>king crimson requiem").Prefab);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>king crimson requiem"), decoy);
            CatalogBehaviour.PerformMod(ModAPI.FindSpawnable("<color=#d9caf2>GJMR <color=white>king crimson requiem"), decoy2);
            decoy.transform.position = human.transform.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            decoy2.transform.position = human.transform.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
            foreach (var Limbs in decoy.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.layer = 10;
                        }
                        foreach (var Limbs in decoy2.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.layer = 10;
                        }
            if (transform.root.transform.localScale.x < 0)
                            {
                            decoy.transform.localScale = new Vector3(-decoy.transform.localScale.x, decoy.transform.localScale.y, decoy.transform.localScale.z);
                            decoy2.transform.localScale = new Vector3(decoy2.transform.localScale.x, decoy2.transform.localScale.y, decoy2.transform.localScale.z);
                            foreach (var Limbs in decoy2.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
                        }
                        foreach (var Limbs in decoy.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
                        }
                            }
                            else
                            {
                            decoy.transform.localScale = new Vector3(decoy.transform.localScale.x, decoy.transform.localScale.y, decoy.transform.localScale.z);
                            decoy2.transform.localScale = new Vector3(-decoy2.transform.localScale.x, decoy2.transform.localScale.y, decoy2.transform.localScale.z);
                            foreach (var Limbs in decoy2.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 2f, ForceMode2D.Impulse);
                        }
                        foreach (var Limbs in decoy.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 2f, ForceMode2D.Impulse);
                        }
                            }
                            yield return new WaitForSeconds(6f);
                            var g = ModAPI.CreateParticleEffect("PinkExplosion", decoy.transform.position);
                g.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
                var g2 = ModAPI.CreateParticleEffect("PinkExplosion", decoy2.transform.position);
                g2.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
                Destroy(decoy);
            Destroy(decoy2);
            foreach (var Limbs in human.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                        }
                yield return new WaitForSeconds(3f);
                for (int i = 0; i < decoys; i++)
        {
                string name = human.transform.root.gameObject.name;
                decoy = GameObject.Instantiate(ModAPI.FindSpawnable(name).Prefab);
                CatalogBehaviour.PerformMod(ModAPI.FindSpawnable(name), decoy);
                decoy.transform.position = human.transform.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject.transform.position;
                if (transform.root.transform.localScale.x < 0)
                            {
                            decoy.transform.localScale = new Vector3(-decoy.transform.localScale.x, decoy.transform.localScale.y, decoy.transform.localScale.z);
                            }
                foreach (var Limbs in decoy.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            Limbs.gameObject.layer = 10;
                            if (transform.root.transform.localScale.x < 0)
                            {
                            decoy.transform.localScale = new Vector3(-decoy.transform.localScale.x, decoy.transform.localScale.y, decoy.transform.localScale.z);
                            Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                            else
                            {
                                Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                        }
                        yield return new WaitForSeconds(0.5f);
                        Destroy(decoy);
                        var g3 = ModAPI.CreateParticleEffect("PinkExplosion", decoy.transform.position);
                g3.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
        }
                foreach (var Limbs in human.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                        }
                        yield return new WaitForSeconds(3f);
                        foreach (var Limbs in human.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (transform.root.transform.localScale.x < 0)
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                            else
                            {
                              Limbs.gameObject.GetComponent<Rigidbody2D>().AddForce(-this.transform.right * 0.8f, ForceMode2D.Impulse);
                            }
                        }
                        yield return new WaitForSeconds(7f);
            var snow2 = MapConfig.Instance.Settings.ShallowClone();
            snow2.Floodlights = true;
            snow2.Fog = false;
            snow2.Snow = false;
            snow.Ambient_temperature = 19f;
            MapConfig.Instance.ApplySettings(snow2);
            var g4 = ModAPI.CreateParticleEffect("PinkExplosion", human.transform.position);
                g4.GetComponent<ParticleSystem>().startColor = new Color(1f, 0f, 0f);
            Destroy(light.gameObject);
            Destroy(human);
            Active = false;
            Canvas.SetActive(true);
        }

        public void UseContinuous(ActivationPropagation prop)
        {

        }
    }
}
