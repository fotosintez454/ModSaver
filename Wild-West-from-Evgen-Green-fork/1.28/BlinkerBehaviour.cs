using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
        public class BlinkerBehaviuor : MonoBehaviour
        {
            public bool on;
            public LightSprite ScreenLight;
            public int color = 1;
            public int color2;
            public float light;
            public float floatneed;
            [SkipSerialisation]
            public Sprite A;
            [SkipSerialisation]
            public Sprite B;
            [SkipSerialisation]
            public Sprite C;

            public void Start()
            {
                if (gameObject.GetComponent<PhysicalBehaviour>().Wetness > 0f)
                {
                    gameObject.GetComponent<PhysicalBehaviour>().SendMessage("OnEMPHit", SendMessageOptions.DontRequireReceiver);
                }

                ScreenLight = ModAPI.CreateLight(transform, Color.red);

                ScreenLight.Brightness = 0f;
                ScreenLight.Radius = 30f;
                ScreenLight.transform.SetParent(this.gameObject.transform);
            }
            public void FixedUpdate()
            {
                if (on)
                {
                    floatneed += 0.1f;
                    if (floatneed >= 1)
                    {
                        floatneed = 0;
                        if (color == 1)
                        {
                            color = 0;
                            color2 = 1;
                        }
                        else if (color == 0)
                        {
                            color = 1;
                            color2 = 0;
                        }
                    }

                    if (color2 == 1)
                    {
                        if (on == true)
                        {
                            this.gameObject.GetComponent<SpriteRenderer>().sprite = A;
                        }
                        ScreenLight.Color = Color.red;
                    }
                    else if (color2 == 0)
                    {
                        if (on == true)
                        {
                            this.gameObject.GetComponent<SpriteRenderer>().sprite = B;
                        }
                        ScreenLight.Color = Color.blue;
                    }
                    light = 5;
                }
                else if (on == false)
                {
                    this.gameObject.GetComponent<SpriteRenderer>().sprite = C;
                    light = 0;
                }
                ScreenLight.Brightness = light;
            }
        public void Use()
        {
            on = !on;
        }
    }
public class BlinkerSoundBehaviuor : MonoBehaviour
{
    private bool playing = false;
    private AudioSource audioSource;
    private UseEventTrigger trigger;
    [SkipSerialisation]
    public AudioSource audio;
    [SkipSerialisation]
    public AudioClip audioclipA;

    void Start()
    {
        trigger = gameObject.AddComponent<UseEventTrigger>();
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = audioclipA as AudioClip;
        audioSource.spatialBlend = 1;
        gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
    }
    private void Update()
    {
        trigger.Action = () => {
            if (!playing)
            {
                audioSource.Play();
                playing = true;
            }
            else
            {
                audioSource.Stop();
                playing = false;
            }

        };

    }
        }
    }
