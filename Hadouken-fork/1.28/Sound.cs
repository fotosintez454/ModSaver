using UnityEngine;

namespace HadoukenMod
{
    public static class Sounds
    {
        public static AudioClip Charge, ChargeLoop, Fire, Explosion, Impact;

        public static void Load()
        {
            Charge = ModAPI.LoadSound("Sounds/charge.wav");
            ChargeLoop = ModAPI.LoadSound("Sounds/charge_loop.wav");
            Fire = ModAPI.LoadSound("Sounds/fire.wav");
            Explosion = ModAPI.LoadSound("Sounds/explosion.wav");
            Impact = ModAPI.LoadSound("Sounds/impact.wav");
        }

        public static AudioSource NewSource(string name, float volume)
        {
            GameObject go = new GameObject(name);
            AudioSource source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = volume * Tuning.SoundVolume;
            return source;
        }

        public static void Play(AudioClip clip, float volume)
        {
            if (!clip) return;
            AudioSource source = NewSource("HadoukenSound", volume);
            source.clip = clip;
            source.Play();
            Object.Destroy(source.gameObject, clip.length + 0.2f);
        }
    }
}
