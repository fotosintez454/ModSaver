using UnityEngine;
using System.Collections;

namespace Mod
{
    public class GlowingEyeBehaviour : MonoBehaviour
    {
        private LimbBehaviour limb;
        private bool fading;
        private bool dead;
        private IEnumerator coroutine;

        void Start()
        {
            limb = GetComponentInParent<LimbBehaviour>();
        }

        void Update()
        {
            if (limb == null) return;

            if (!limb.IsConsideredAlive || limb.Health <= 0f || limb.Broken)
            {
                if (!dead) 
                {
                    StartFade(1, 0, 0.05f);
                    dead = true;
                }
            }
            else if (dead)
            {
                StartFade(0, 1, -0.1f);
                dead = false;
            }
        }

        private void StartFade(int start, int goal, float rate)
        {
            if (fading) return;

            coroutine = Fade(start, goal, rate);
            StartCoroutine(coroutine);
            fading = true;
        }

        IEnumerator Fade(int start, int goal, float rate)
        {
            for (float I = start; I != goal; I -= rate)
            {
                fading = true;
                if ((goal == 0 && I <= .1f) || (goal == 1 && I >= .95f))
                {
                    I = goal;
                    fading = false;
                    SetColorAlpha(goal);
                    StopCoroutine(coroutine);
                    yield break;
                }

                SetColorAlpha(I);
                yield return null;
            }
        }

        private void SetColorAlpha(float alpha)
        {
            Color col = GetComponent<SpriteRenderer>().color;
            col.a = alpha;
            GetComponent<SpriteRenderer>().color = col;
        }
    }
}
