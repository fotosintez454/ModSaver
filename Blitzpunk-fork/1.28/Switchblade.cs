using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Mod
{
    public class BswitchBehaviour : MonoBehaviour
    {
        private FirearmBehaviour firearm;
        private bool isFiring = false;
        private string spriteAPath = "Sprites/O6a.png";
        private string spriteBPath = "Sprites/O6b.png";

        private void Start()
        {
            firearm = GetComponent<FirearmBehaviour>();
            renderer = gameObject.GetComponent<SpriteRenderer>();

            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);

            UpdateState();

            if (firearm != null)
            {
                firearm.OnFire.AddListener(ChangeSpriteOnFire);
            }
        }

        private void ChangeSpriteOnFire()
        {
            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);

            isFiring = true;

            renderer.sprite = (renderer.sprite == A) ? B : A;

            renderer.enabled = false;
            renderer.enabled = true;

            isFiring = false;
        }

        private void UpdateState()
        {
            if (A == null) A = ModAPI.LoadSprite(spriteAPath);
            if (B == null) B = ModAPI.LoadSprite(spriteBPath);
            renderer.sprite = Activated ? B : A;
        }

        private void Use()
        {
            if (!base.enabled)
            {
                return;
            }
            audio.PlayOneShot(audioclip, 1f);
            SetActivated(!Activated);
        }

        private void SetActivated(bool activated)
        {
            Activated = activated;
            UpdateState();
        }

        public bool Activated = false;

        [SkipSerialisation]
        public SpriteRenderer renderer;
        [SkipSerialisation]
        public Sprite A;
        [SkipSerialisation]
        public Sprite B;

        [SkipSerialisation]
        public AudioSource audio;
        [SkipSerialisation]
        public AudioClip audioclip;
    }
}
