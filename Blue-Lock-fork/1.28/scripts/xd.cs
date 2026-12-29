using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Mod;

namespace Lol {
    public static class AudioManager {
        public static AudioClip dash;
    }

    public class Teleportation : MonoBehaviour {
        public Transform person;
        private Light lightIndicator;
        private bool isTeleporting = false;
        private bool blow;

        public bool Blow {
            get { return blow; }
            set {
                blow = value;
                if (!blow) {
                    DeactivateBlowEffect();
                    isTeleporting = false;
                }
            }
        }

        void Awake() {
            lightIndicator = new GameObject("LightIndicator").AddComponent<Light>();
            lightIndicator.color = Color.yellow;
            lightIndicator.range = 3;
            lightIndicator.gameObject.SetActive(false);
        }

        void Update() {
            if (Blow && Input.GetKeyDown(KeyCode.H)) {
                isTeleporting = true;
                PlayDashSound();
            }

            if (isTeleporting) {
                Vector3 mousePosition = Input.mousePosition;
                mousePosition.z = 10;
                lightIndicator.transform.position = Camera.main.ScreenToWorldPoint(mousePosition);
                lightIndicator.gameObject.SetActive(true);

                if (Input.GetMouseButtonDown(0)) {
                    Vector3 targetPosition = lightIndicator.transform.position;
                    targetPosition.z = person.position.z;
                    person.position = targetPosition;

                    Debug.Log("Blow effect activated!");

                    isTeleporting = false;
                    lightIndicator.gameObject.SetActive(false);
                }
            }
        }

        private void PlayDashSound() {
            AudioSource audioSource = new GameObject("DashSound").AddComponent<AudioSource>();
            audioSource.outputAudioMixerGroup = GameObject.FindObjectOfType<Global>().SoundEffects;
            GameObject.FindObjectOfType<Global>().AddAudioSource(audioSource, false);
            audioSource.minDistance = 1;
            audioSource.maxDistance = 50;
            audioSource.volume = 1;
            audioSource.clip = AudioManager.dash; 
            audioSource.Play();        
        }

        private void DeactivateBlowEffect() {
            Debug.Log("Blow effect deactivated!");
        }
    }
}

public class Aiku : MonoBehaviour {
    public Transform person;
    public bool Blow = false;
    private GameObject defenceObject;
    private bool isDefenceActive = false;

    void Update() {
        if (Blow && Input.GetKeyDown(KeyCode.H)) {
            if (isDefenceActive) {
                DestroyDefence();
            } else {
                CreateDefence();
            }
        }
    }

    private void CreateDefence() {
        if (defenceObject != null) {
            Destroy(defenceObject);
        }

        defenceObject = new GameObject("Defence");
        defenceObject.transform.SetParent(person);
        defenceObject.transform.localPosition = new Vector3(0f, 0.01f, 0f);
        defenceObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        defenceObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

        var defenceSpriteRenderer = defenceObject.AddComponent<SpriteRenderer>();
        defenceSpriteRenderer.sprite = ModAPI.LoadSprite("effect/aikudefence.png");
        defenceSpriteRenderer.material = ModAPI.FindMaterial("VeryBright");
        defenceSpriteRenderer.color = new Color(1, 1, 1, 0.4f);
        defenceSpriteRenderer.sortingLayerName = "Top";

        var bolt = UnityEngine.Object.Instantiate(ModAPI.FindSpawnable("Particle Projector").Prefab.transform.Find("bolts").gameObject);
        if (bolt != null) {
            bolt.transform.SetParent(defenceObject.transform);
            bolt.transform.localPosition = Vector2.zero;
            bolt.transform.localScale = new Vector3(0.6f, 0.6f, 0.3f);
            var particleSystem = bolt.GetComponent<ParticleSystem>();
            if (particleSystem != null) {
                var main = particleSystem.main;
                main.startColor = new Color(1f, 0f, 0f, 0.2f);
                particleSystem.Stop();
            }
        }

        StartCoroutine(DestroyDefenceAfterTime(10f));
        isDefenceActive = true;
    }

    private void DestroyDefence() {
        if (defenceObject != null) {
            Destroy(defenceObject);
            isDefenceActive = false;
        }
    }

    private System.Collections.IEnumerator DestroyDefenceAfterTime(float time) {
        yield return new WaitForSeconds(time);
        DestroyDefence();
    }
}
public class appearordisappear : MonoBehaviour
{
public bool appear = false;
public bool disappear = false;
public bool deleteafter = true;
public float amount = 0.04f;
private SpriteRenderer spriteRenderer;
private TrailRenderer trailRenderer;
private float r;
private float g;
private float b;
private float opacityvalue;
private float currentopacityvalue = 0f;
private float tr;
private float tg;
private float tb;
private float topacityvalue;
public bool trailaswell = false;
public void Start()
{
if (GetComponent<TrailRenderer>() && trailaswell == true)
{
trailRenderer = GetComponent<TrailRenderer>();
tr = trailRenderer.material.color.r;
tg = trailRenderer.material.color.g;
tb = trailRenderer.material.color.b;
topacityvalue = trailRenderer.material.color.a;
}

spriteRenderer = transform.GetComponent<SpriteRenderer>();
r = spriteRenderer.material.color.r;
g = spriteRenderer.material.color.g;
b = spriteRenderer.material.color.b;
opacityvalue = spriteRenderer.material.color.a;
currentopacityvalue = 0f;
if (appear == true)
{
StartCoroutine(Appear());
}
if (disappear == true)
{
StartCoroutine(Disappear());
}
}
public IEnumerator Appear()
{

    if (currentopacityvalue < opacityvalue)
    {
        currentopacityvalue += amount;
        spriteRenderer.color = new Color(r, g, b, currentopacityvalue);
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(Appear());
    }
    else
    {
Destroy(GetComponent<appearordisappear>());
    }
}
public IEnumerator Disappear()
{

    if (opacityvalue > 0)
    {
        opacityvalue -= amount;
if (topacityvalue > 0)
{
topacityvalue -= amount;
trailRenderer.startColor = new Color(tr, tg, tb, topacityvalue);
}
        spriteRenderer.color = new Color(r, g, b, opacityvalue);
        yield return new WaitForSeconds(0.1f);
        StartCoroutine(Disappear());
    }
    else
    {
if (deleteafter == true)
{
Destroy(gameObject);
}

Destroy(GetComponent<appearordisappear>());
    }

}
}

public class dodge : MonoBehaviour
{

private bool on = false;
public bool Blow = false;
private int objectlayer;

private void Start()
{
objectlayer = gameObject.layer;
}

private void Use()
{
if (Blow == true)
{
if (on == true)
{
foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
{
body.gameObject.GetOrAddComponent<dodgeeffect>().Blow = false;
body.gameObject.layer = objectlayer;
}
on = false;
}
else
{
foreach (var body in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
{
body.gameObject.GetOrAddComponent<dodgeeffect>().Blow = true;
body.gameObject.layer = 10;
}
on = true;
}
}
}
}

public class dodgeeffect : MonoBehaviour
{
public bool Blow = false;

private void Start()
{
StartCoroutine(Dodgeeffectstart());
}

public IEnumerator Dodgeeffectstart()
{
if (Blow == true)
{
var dodgeObject = new GameObject("dodge");
dodgeObject.transform.localPosition = transform.position;
dodgeObject.transform.rotation = transform.rotation;
dodgeObject.transform.localScale = transform.localScale;
var dodgeSprite = dodgeObject.AddComponent<SpriteRenderer>();
dodgeSprite.sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
dodgeSprite.sortingLayerName = "Bottom";
dodgeObject.AddComponent<appearordisappear>().disappear = true;
dodgeObject.GetComponent<appearordisappear>().amount = 0.1f;

if (transform.Find("hair"))
{
Transform humanshair = transform.Find("hair");

var hairObject = new GameObject("hair");
hairObject.transform.localPosition = humanshair.position;
hairObject.transform.rotation = humanshair.rotation;
hairObject.transform.localScale = humanshair.localScale;
var hairSprite = hairObject.AddComponent<SpriteRenderer>();
hairSprite.sprite = humanshair.gameObject.GetComponent<SpriteRenderer>().sprite;
hairSprite.sortingLayerName = "Bottom";
hairSprite.sortingOrder = dodgeSprite.sortingOrder + 1;
hairObject.AddComponent<appearordisappear>().disappear = true;
hairObject.GetComponent<appearordisappear>().amount = 0.1f;
}

if (transform.Find("upper"))
{
Transform humanshair = transform.Find("upper");

var upperObject = new GameObject("upper");
upperObject.transform.localPosition = humanshair.position;
upperObject.transform.rotation = humanshair.rotation;
upperObject.transform.localScale = humanshair.localScale;
var upperSprite = upperObject.AddComponent<SpriteRenderer>();
upperSprite.sprite = humanshair.gameObject.GetComponent<SpriteRenderer>().sprite;
upperSprite.sortingLayerName = "Bottom";
upperSprite.sortingOrder = dodgeSprite.sortingOrder + 1;
upperObject.AddComponent<appearordisappear>().disappear = true;
upperObject.GetComponent<appearordisappear>().amount = 0.1f;
}
}
yield return new WaitForSeconds(0.05f);
StartCoroutine(Dodgeeffectstart());
}
}
