

using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using TMPro;

using Mod;

namespace Mod
{
    public class Direction : MonoBehaviour
    {
        public bool right = false;

        public void Start()
        {
        }
    }
    public class Punch : MonoBehaviour
    {
        public LimbBehaviour Limb;
        public bool activated = false;
        public float PowerMultiplier = 5f;
        public float KnockbackMultiplier = 5f;

        void Start(){
            if (Limb==null){
                Limb = gameObject.GetComponent<LimbBehaviour>();
            }

            List<ContextMenuButton> CMBs = Limb.Person.Limbs[0].PhysicalBehaviour.ContextMenuOptions.Buttons;

            bool Has = false;
            foreach (ContextMenuButton CMB in CMBs){
                if (CMB.Identity == "Toggle Punch"){
                    Has = true;
                    break;
                }
            }
            if (!Has){
                CMBs.Add(new ContextMenuButton("Toggle Punch", "Toggle Punch", "Toggle Punch", ()=>{
                    foreach (Punch PA in Limb.Person.transform.GetComponentsInChildren<Punch>()){
                        PA.activated = !PA.activated;
                    }
                }));
            }
        }
        void OnCollisionEnter2D(Collision2D other)
        {
            var head = transform.root.transform.Find("Head");
            var otherhead = other.transform.root.transform.Find("Head");

            if (!Limb.IsConsideredAlive || !activated) return;

            float adjustment;
            if (rigid.mass < 0.225f)
            {
                adjustment = 20f;
            }
            else
            {
                adjustment = 4f;
            }

            float Force = other.relativeVelocity.magnitude;
            if (Force >= 5f){
            other.rigidbody.AddForce(other.otherRigidbody.velocity.normalized * Force * (KnockbackMultiplier * 0.25f) * Mod.knockbackmultiplier * other.rigidbody.mass, ForceMode2D.Force);
                foreach (ContactPoint2D Contact in other.contacts){
                    GameObject Particle = ModAPI.CreateParticleEffect("Vapor", Contact.point);

                    ParticleSystem.MainModule MainModule = Particle.GetComponent<ParticleSystem>().main;
                    MainModule.startSize = Force / 10f;
                    if (Mod.shockwavesfornormalhits == true){MainModule.startColor = new Color(1f, 1f, 1f, 1f);}
                    if (Mod.shockwavesfornormalhits == false){MainModule.startColor = new Color(1f, 1f, 1f, 0f);}
                    CameraShakeBehaviour.main.Shake(Force / 10f, Contact.point);
                    }
                if (other.gameObject.TryGetComponent(out LimbBehaviour Limb)){
                    Limb.Damage((PowerMultiplier * Force) * 15f * Mod.powermultiplier);
                }
            }
            if (Force >= 85f){
                other.rigidbody.AddForce(other.otherRigidbody.velocity.normalized * Force * (KnockbackMultiplier * 0.95f) * Mod.knockbackmultiplier * other.rigidbody.mass, ForceMode2D.Force);
                foreach (ContactPoint2D Contact in other.contacts){
                    GameObject Particle = ModAPI.CreateParticleEffect("Vapor", Contact.point);

                    ParticleSystem.MainModule MainModule = Particle.GetComponent<ParticleSystem>().main;
                    MainModule.startSize = Force / 15f;
                    MainModule.startColor = new Color(1f, 0f, 0f, 1f);
                    CameraShakeBehaviour.main.Shake(Force / 15f, Contact.point);
                }
                if (other.gameObject.TryGetComponent(out LimbBehaviour Limb)){
                    Limb.Damage((PowerMultiplier * Force) * 15f * 1.5f * Mod.powermultiplier);
                }
                if (other.gameObject.GetComponent<DamagableMachineryBehaviour>()){
                    other.gameObject.GetComponent<DamagableMachineryBehaviour>().ForceBreak();
                }
                if (other.gameObject.GetComponent<DestroyableBehaviour>()){
                    other.gameObject.GetComponent<DestroyableBehaviour>().Break();
                }
                if (other.gameObject.GetComponent<SentryTurretBehaviour>()){
                    other.gameObject.GetComponent<SentryTurretBehaviour>().disabled = true;
                }
                if (other.gameObject.GetComponent<LaserTurretBehaviour>()){
                    other.gameObject.GetComponent<LaserTurretBehaviour>().IsBroken = true;
                }
                if (other.gameObject.transform.root.transform.Find("Head").gameObject.GetComponent<RingCollection>()){
                if (other.gameObject.transform.root.transform.Find("Head").gameObject.GetComponent<RingCollection>().ringcount >= 1){
                    other.gameObject.transform.root.transform.Find("Head").gameObject.GetComponent<RingCollection>().ringcount -= 1f;
                }}
            }
                    if (otherhead.gameObject.GetComponent<FakerInteraction>())
                    {
                    if (head.gameObject.GetComponent<FakerInteraction>())
                    {
                    head.gameObject.GetComponent<FakerInteraction>().shouldstart = true;
                    otherhead.gameObject.GetComponent<FakerInteraction>().shouldstart = true;
                    }
                    }
                    if (otherhead.gameObject.GetComponent<StrangeInteraction>())
                    {
                    if (head.gameObject.GetComponent<StrangeInteraction>())
                    {
                    head.gameObject.GetComponent<StrangeInteraction>().shouldstart = true;
                    otherhead.gameObject.GetComponent<StrangeInteraction>().shouldstart = true;
                    }
                    }
                    if (otherhead.gameObject.GetComponent<MyEmeraldInteraction>())
                    {
                    if (head.gameObject.GetComponent<MyEmeraldInteraction>())
                    {
                    head.gameObject.GetComponent<MyEmeraldInteraction>().shouldstart = true;
                    otherhead.gameObject.GetComponent<MyEmeraldInteraction>().shouldstart = true;
                    }
                    }
                    if (otherhead.gameObject.GetComponent<TalkingEggInteraction>())
                    {
                    if (head.gameObject.GetComponent<TalkingEggInteraction>())
                    {
                    head.gameObject.GetComponent<TalkingEggInteraction>().shouldstart = true;
                    otherhead.gameObject.GetComponent<TalkingEggInteraction>().shouldstart = true;
                    }
                    }
                    if (otherhead.gameObject.GetComponent<KnuckleheadInteraction>())
                    {
                    if (head.gameObject.GetComponent<KnuckleheadInteraction>())
                    {
                    head.gameObject.GetComponent<KnuckleheadInteraction>().shouldstart = true;
                    otherhead.gameObject.GetComponent<KnuckleheadInteraction>().shouldstart = true;
                    }
                    }
        }
    }

    public class SonicBoombox : MonoBehaviour
    {
        public bool alwaysplaying = false;
        public bool playing = false;
        public float order = 1f;
        
        public AudioSource soundeffect;

        public AudioClip song1 = Mod.sa2inthegroove;
        public AudioClip song2 = Mod.apotosday;
        public AudioClip song3 = Mod.soniccdspecialstage;
        public AudioClip song4 = Mod.openyourheart;
        public AudioClip song5 = Mod.eggmansong;
        public AudioClip song6 = Mod.liveandlearn;
        public AudioClip song7 = Mod.stardustspeedwaybadfuture;
        public AudioClip song8 = Mod.pumpkinhill;
        public AudioClip song9 = Mod.unknownfromme;

        public void Start()
        {
            soundeffect = new GameObject().gameObject.AddComponent<AudioSource>();
            soundeffect.transform.SetParent(transform);
            GameObject.FindObjectOfType<Global>().AddAudioSource(soundeffect, false);
            soundeffect.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0f;
            soundeffect.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            soundeffect.spatialBlend = 0;
            soundeffect.volume = 1;
            soundeffect.maxDistance = 9999999;
            soundeffect.ignoreListenerPause = true;
            soundeffect.loop = false;

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Boombox Settings", "Boombox Settings", "Boombox Settings", new UnityAction[1]
                        {
                (UnityAction) (() =>
                {
            DialogBox boomboxsettings = null;
            boomboxsettings = DialogBoxManager.Dialog("<b>|                                                     Boombox Settings                                                     |<b>",
            new DialogButton("<b><size=100%>Enable Slow Motion Play<b>", true, new UnityAction[1]
            {
                (() =>
                {
                    alwaysplaying = true;
                })
            }),
            new DialogButton("<b><size=100%>Disable Slow Motion Play<b>", true, new UnityAction[1]
            {
                (() =>
                {
                    alwaysplaying = false;
                })
            }),
            new DialogButton("<b><size=100%>Enable Loop<b>", true, new UnityAction[1]
            {
                (() =>
                {
                    soundeffect.loop = true;
                })
            }),
            new DialogButton("<b><size=100%>Disable Loop<b>", true, new UnityAction[1]
            {
                (() =>
                {
                    soundeffect.loop = false;
                })
            }));
                })
            }));
        }

        public void Use()
        {
            if (playing == false)
            {
                StartCoroutine(playsong());
                playing = true;
                return;
            }
            else
            {
                soundeffect.Stop();
                playing = false;
                if (order == 9)
                {
                    order = 1f;
                }
                else
                {
                    order += 1f;
                }
                return;
            }
        }

        public void Update()
        {
            if (alwaysplaying == true)
            {
                soundeffect.pitch = 1f;
            }
        }

        public IEnumerator playsong()
        {
            if (order == 1)
            {
                soundeffect.clip = song1;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: SA2... In The Groove - Sonic Adventure 2");
            }
            if (order == 2)
            {
                soundeffect.clip = song2;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: Apotos (Day) - Sonic Unleashed");
            }
            if (order == 3)
            {
                soundeffect.clip = song3;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: Special Stage - Sonic the Hedgehog CD");
            }
            if (order == 4)
            {
                soundeffect.clip = song4;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: Open Your Heart - Sonic Adventure");
            }
            if (order == 5)
            {
                soundeffect.clip = song5;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: E.G.G.M.A.N. - Sonic Adventure 2");
            }
            if (order == 6)
            {
                soundeffect.clip = song6;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: Live and Learn - Sonic Adventure 2");
            }
            if (order == 7)
            {
                soundeffect.clip = song7;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: Stardust Speedway (Bad Future) JP - Sonic the Hedgehog CD");
            }
            if (order == 8)
            {
                soundeffect.clip = song8;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: A Ghost's Pumpkin Soup (Pumpkin Hill) - Sonic Adventure 2");
            }
            if (order == 9)
            {
                soundeffect.clip = song9;
                soundeffect.Play();

                ModAPI.Notify("Now Playing: Unknown from M.E. ver.1 - Sonic Adventure");
            }
            yield return new WaitForSeconds(0f);
        }
    }

    public class tingy : MonoBehaviour
    {
        public void Update()
        {

                if (isred == true)
                {
                    gameObject.GetComponent<chaosparticles>().red = true;
                    gameObject.GetComponent<chaosparticles>().active = true;
                }
                else if (isyellow == true)
                {
                    gameObject.GetComponent<chaosparticles>().yellow = true;
                    gameObject.GetComponent<chaosparticles>().active = true;
                }
                else if (isgreen == true)
                {
                    gameObject.GetComponent<chaosparticles>().green = true;
                    gameObject.GetComponent<chaosparticles>().active = true;
                }
                else if (iscyan == true)
                {
                    gameObject.GetComponent<chaosparticles>().cyan = true;
                    gameObject.GetComponent<chaosparticles>().active = true;
                }
                else if (isblue == true)
                {
                    gameObject.GetComponent<chaosparticles>().blue = true;
                    gameObject.GetComponent<chaosparticles>().active = true;
                }
                else if (ispurple == true)
                {
                    gameObject.GetComponent<chaosparticles>().purple = true;
                    gameObject.GetComponent<chaosparticles>().active = true;
                }
                else if (iswhite == true)
                {
                    gameObject.GetComponent<chaosparticles>().white = true;
                    gameObject.GetComponent<chaosparticles>().active = true;
                }

            if (haslight == true)
            {
            if (light == true)
            {
                glow1.transform.position = gameObject.transform.position;
                glow2.transform.position = gameObject.transform.position;
                glow3.transform.position = gameObject.transform.position;
                glow4.transform.position = gameObject.transform.position;
                glow5.transform.position = gameObject.transform.position;
                glow6.transform.position = gameObject.transform.position;
                glow7.transform.position = gameObject.transform.position;
            }
            else
            {
                glow1.transform.position = new Vector2(-500, -500);
                glow2.transform.position = new Vector2(-500, -500);
                glow3.transform.position = new Vector2(-500, -500);
                glow4.transform.position = new Vector2(-500, -500);
                glow5.transform.position = new Vector2(-500, -500);
                glow6.transform.position = new Vector2(-500, -500);
                glow7.transform.position = new Vector2(-500, -500);
            }
            }
        }
    }


    public class InfiniteVoid : MonoBehaviour
    {
        public GameObject Void;
        public GameObject shakemaker;
        public AudioSource talk;
        public GameObject parentuser;

        public Color white1 = new Color(1f, 0f, 0f, 1f);
        public Color white2 = new Color(0.8f, 0f, 0f, 1f);
        public Color white3 = new Color(0.5f, 0f, 0f, 1f);
        public Color white4 = new Color(0.2f, 0f, 0f, 1f);
        public Color white5 = new Color(0f, 0f, 0f, 1f);

        public Color vaporcolor;
        public float vaporsize = 1f;

        public bool canuse = false;
        private bool spawned = false;
        public float radius = 400f;

        public bool shake = false;

        public TextMeshPro textstorage;
        public GameObject textstorageobject;

        public GameObject Light;
        public SpriteRenderer LightSprite;

        public void Start()
        {
            talk = new GameObject().gameObject.AddComponent<AudioSource>();
            talk.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            GameObject.FindObjectOfType<Global>().AddAudioSource(talk, false);
            talk.minDistance = 1;
            talk.maxDistance = 50;
            talk.volume = 1;
            AudioClip spawnclip = Mod.sukunadomain;
            talk.clip = spawnclip;

            textstorageobject = new GameObject("textstorageobject");
            textstorageobject.transform.SetParent(transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].transform);
            textstorage = textstorageobject.AddComponent<TextMeshPro>();
            textstorageobject.transform.localPosition = new Vector3(0f, 0.5f);
            textstorageobject.transform.rotation = transform.rotation;
            textstorage.text = " ";
            textstorage.fontSize = 1;
            textstorage.font = ModAPI.FindSpawnable("Holographic Display").Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;
            textstorage.alignment = TextAlignmentOptions.Center;
            textstorage.color = new Color(1f, 1f, 1f);
            textstorage.horizontalAlignment = HorizontalAlignmentOptions.Center;
            textstorage.verticalAlignment = VerticalAlignmentOptions.Middle;

            parentuser = transform.root.gameObject;
            vaporcolor = white1;
        }

        public void Use()
        {
            var head = transform.root.transform.Find("Head");

            if (canuse == true)
            {
            if (spawned == false)
            {
            canuse = false;

            talk.PlayOneShot(Mod.sukunadomainchant);

            StartCoroutine(animation());
            }

            if (spawned == true)
            {
            StartCoroutine(delete());
            }
            }
         }

        public void Update()
        {
            if (shake == true)
            {
            CameraShakeBehaviour.main.Shake(5f, transform.position);
            CameraShakeBehaviour.main.Shake(5f, transform.position);
            }
        }

        public void OnUserDelete()
        {
            StartCoroutine(delete());
        }

        public IEnumerator animation()
        {
            vaporsize = 1f;
            vaporcolor = white1;

            StartCoroutine(vaporsizing());
            StartCoroutine(vapor());
            StartCoroutine(vaporcoloring());

            yield return new WaitForSeconds(1.20f);
            textstorage.text = "Domain Expansion:";
            StartCoroutine(flash());
            yield return new WaitForSeconds(2f);
            textstorage.text = "";

            shakemaker = new GameObject("shakemaker");
            shakemaker.gameObject.AddComponent<SpriteRenderer>().sprite = Mod.air;
            CameraShakeBehaviour.main.Shake(1f, transform.position);

            yield return new WaitForSeconds(1.72f);
            textstorage.text = "Infinite Void.";
            yield return new WaitForSeconds(1f);
            shake = true;
            yield return new WaitForSeconds(1.5f);
            textstorage.text = "";
            shake = false;
            talk.Play();

            Void = GameObject.Instantiate(ModAPI.FindSpawnable("Metal Wheel").Prefab);
            Void.gameObject.GetComponent<PhysicalBehaviour>().SpawnSpawnParticles = false;
            Void.gameObject.GetComponent<PhysicalBehaviour>().DisplayBloodDecals = false;
            Void.gameObject.GetComponent<PhysicalBehaviour>().HasOutline = false;
            var VoidSprite = Void.gameObject.GetOrAddComponent<SpriteRenderer>();
            VoidSprite.sprite = Mod.flashwhite;
            Void.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Background";
            Void.gameObject.GetComponent<SpriteRenderer>().sortingOrder -= 1;
            Void.gameObject.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
            Void.transform.eulerAngles += new Vector3(0, 0, 0);
            Void.transform.localScale = new Vector2(5.5f, 5.5f);
            Void.transform.position = (Vector2)transform.position + new Vector2(0f, 0f);
            Void.GetComponent<PhysicalBehaviour>().MakeWeightless();
            Void.gameObject.GetComponent<CircleCollider2D>().isTrigger = true;
            Void.gameObject.GetComponent<CircleCollider2D>().radius = radius;
            Void.gameObject.AddComponent<InfiniteVoidImpact>().parentuser = parentuser;
            Void.gameObject.GetComponent<InfiniteVoidImpact>().active = false;
            Void.gameObject.AddComponent<InfiniteVoidAnim>();
            Void.gameObject.AddComponent<DoNotMove>();

            var DontCollideWithUser2 = transform.root.gameObject.AddComponent<NoCollide>();
            DontCollideWithUser2.NoCollideSetA = Void.transform.root.gameObject.GetComponentsInChildren<Collider2D>();
            DontCollideWithUser2.NoCollideSetB = transform.root.gameObject.GetComponentsInChildren<Collider2D>();

            spawned = true;

            yield return new WaitForSeconds(2f);

            Void.gameObject.GetComponent<InfiniteVoidImpact>().active = true;

            yield return new WaitForSeconds(0.5f);

            canuse = true;
        }

        public IEnumerator flash()
        {
            var head = transform.root.transform.Find("Head");
            
            Light = new GameObject("Glowing");
            Light.transform.position = head.transform.position;
            Light.transform.rotation = transform.rotation;
            Light.transform.localScale = new Vector3(5.5f, 5.5f);
            LightSprite = Light.AddComponent<SpriteRenderer>();
            LightSprite.sprite = Mod.flashblack;
            Light.GetComponent<SpriteRenderer>().material = ModAPI.FindMaterial("Sprites-Default");
            LightSprite.color = new Color(1f, 1f, 1f, 0f);
            LightSprite.sortingLayerName = "Bottom";

            LightSprite.color = new Color(1f, 1f, 1f, 0.35f);
            yield return new WaitForSeconds(0.5f);
            LightSprite.color = new Color(1f, 1f, 1f, 0.75f);
            yield return new WaitForSeconds(0.5f);
            LightSprite.color = new Color(1f, 1f, 1f, 1f);
            yield return new WaitForSeconds(6.22f);
            LightSprite.color = new Color(1f, 1f, 1f, 0f);
        }

        public IEnumerator delete()
        {
            Void.gameObject.GetComponent<InfiniteVoidImpact>().active = false;

            yield return new WaitForSeconds(1f);

            spawned = false;
            canuse = true;

            talk.Stop();

            Destroy(Void.gameObject);
            Destroy(shakemaker.gameObject);

            yield return new WaitForSeconds(0.1f);
        }

        public IEnumerator vaporcoloring()
        {
            vaporcolor = white1;
            yield return new WaitForSeconds(1f);
            vaporcolor = white2;
            yield return new WaitForSeconds(1f);
            vaporcolor = white3;
            yield return new WaitForSeconds(1f);
            vaporcolor = white4;
            yield return new WaitForSeconds(1f);
            vaporcolor = white5;
            yield return new WaitForSeconds(1f);
        }

        public IEnumerator vapor()
        {
            GameObject Particle = ModAPI.CreateParticleEffect("Vapor", transform.position);

            ParticleSystem.MainModule MainModule = Particle.GetComponent<ParticleSystem>().main;
            MainModule.startSize = vaporsize;
            MainModule.startColor = vaporcolor;
            CameraShakeBehaviour.main.Shake(0.1f, transform.position);
            yield return new WaitForSeconds(0.01f);
            if (vaporsize < 500f)
            {
            StartCoroutine(vapor());
            }
        }

        public IEnumerator vaporsizing()
        {
            if (vaporsize < 500f)
            {
                vaporsize += 1f;
                yield return new WaitForSeconds(0.01f);
                StartCoroutine(vaporsizing());
            }
        }

        private IEnumerator spawneffectwhite()
        {
            yield return new WaitForSeconds(0.1f);

            CameraShakeBehaviour.main.Shake(1f, Void.transform.position);

            var Disintegration = ModAPI.CreateParticleEffect("BrokenElectronicsSpark", Void.transform.position);
            var particle = Disintegration.GetComponent<ParticleSystem>();

            var spawnred = Disintegration.GetComponent<ParticleSystem>().main;
            spawnred.startColor = new Color(1f, 1f, 1f);

            var mainModule = particle.main;
            mainModule.startSize = 1f;
            mainModule.startSpeed = 5f;
            mainModule.startLifetime = 5f;
            mainModule.gravityModifier = 0f;

            yield return new WaitForSeconds(0.1f);
        }
    }

    public class InfiniteVoidImpact : MonoBehaviour
    {
        public GameObject Explosion;
        public float Damage = 350000f;
        public GameObject parentuser;
        public GameObject otherguy;

        public bool active = true;

        public void OnTriggerStay2D(Collider2D other)
        {
            if (other.gameObject.GetComponent<FugaImpact>())
            {
                return;
            }


            if (active == true)
            {
            if (other.gameObject.layer == 9)
            {
            if (other.gameObject.GetComponent<LimbBehaviour>())
            {
                other.gameObject.GetComponent<LimbBehaviour>().Frozen = true;
                other.gameObject.GetComponent<LimbBehaviour>().Person.BrainDamaged = true;
            }
            if (other.gameObject.GetComponent<Invincibility>())
            {
                other.gameObject.GetComponent<Invincibility>().prog = true;
            }
            }
            }
        }
        public void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.GetComponent<Invincibility>())
            {
                other.gameObject.GetComponent<Invincibility>().prog = false;
            }
        }
        
    }

            {
                head.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                upper.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                middle.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                lower.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                uarmf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                uarmb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                larmf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                larmb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                ulegf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                ulegb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                llegf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                llegb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                footf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                footb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 5 * speedmultiplier), ForceMode2D.Impulse);
            }
            else
            {
                head.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                upper.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                middle.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                lower.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                uarmf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                uarmb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                larmf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                larmb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                ulegf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                ulegb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                llegf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                llegb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                footf.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
                footb.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 5 * speedmultiplier), ForceMode2D.Impulse);
            }
        
                if (gameObject.transform.root.localScale.x > 0)
            {
                middle.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 8 * speedmultiplier), ForceMode2D.Impulse);
                lower.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (direction * 8 * speedmultiplier), ForceMode2D.Impulse);
            }
            else
            {
                middle.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 8 * speedmultiplier), ForceMode2D.Impulse);
                lower.gameObject.GetComponent<Rigidbody2D>().AddForce((Vector2) (-direction * 8 * speedmultiplier), ForceMode2D.Impulse);
            }
}
