using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Mod
{
    public class JeffTheKillerAI : MonoBehaviour
    {
        public Sprite jeffSprite1;
        public Sprite jeffSprite2;
        public AudioClip screamClip;
        public AudioClip[] stabClips;
        
        private SpriteRenderer sr;
        private Rigidbody2D rb;
        private PersonBehaviour targetPerson;
        private AudioSource screamSource;
        
        private float stuckTimer;
        private float personRefreshTimer;
        private float jumpCooldown;
        private float attackCooldown;
        private float leapCooldown;
        private float targetLostTimer;
        private float decisionInterval = 0.15f;
        private float lastDecisionTime;
        
        private bool isGrounded;
        private bool isCurrentlyBlocked;
        private GameObject lastObstacle;
        private float timeBlockedOnCurrentObstacle;
        
        private const float attackCooldownTime = 0.08f;
        private const float groundCheckDistance = 1.2f;
        private const float baseMoveSpeed = 38f;
        
        private LayerMask groundLayer;
        private PersonBehaviour[] allPersonsCache;
        private Collider2D[] envCollidersCache = new Collider2D[50];
        private List<Vector2> positionHistory = new List<Vector2>();
        private Vector2 targetVelocity;
        private Vector2 lastTargetPosition;
        private static bool cutscenePlaying;

        private enum AIState { Chasing, PredictiveIntercept, Flanking, BreakingObstacle }
        private AIState currentState = AIState.Chasing;

        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            rb = GetComponent<Rigidbody2D>();
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.gravityScale = 1.5f;

            screamSource = gameObject.AddComponent<AudioSource>();
            screamSource.clip = screamClip;
            screamSource.loop = true;
            screamSource.spatialBlend = 1f;
            screamSource.volume = 0.9f;
            screamSource.minDistance = 5f;
            screamSource.maxDistance = 150f;

            var global = FindObjectOfType<Global>();
            if (global != null) screamSource.outputAudioMixerGroup = global.SoundEffects;
            screamSource.gameObject.AddComponent<AudioDistortionFilter>().distortionLevel = 0.4f;
            screamSource.gameObject.AddComponent<AudioSourceTimeScaleBehaviour>();
            
            groundLayer = LayerMask.GetMask("Ground", "Objects");
            RefreshPersonCache();
        }

        void RefreshPersonCache()
        {
            allPersonsCache = FindObjectsOfType<PersonBehaviour>();
            personRefreshTimer = 1.0f;
        }

        public void ToggleSprite()
        {
            sr.sprite = sr.sprite == jeffSprite1 ? jeffSprite2 : jeffSprite1;
        }

        private bool IsPersonAlive(PersonBehaviour p)
        {
            return p != null && p.Limbs.Any(l => l.IsConsideredAlive);
        }

        void Update()
        {
            personRefreshTimer -= Time.deltaTime;
            if (personRefreshTimer <= 0f) RefreshPersonCache();

            isGrounded = Physics2D.BoxCast(transform.position, new Vector2(0.6f, 0.1f), 0f, Vector2.down, groundCheckDistance, groundLayer).collider != null;

            if (jumpCooldown > 0f) jumpCooldown -= Time.deltaTime;
            if (attackCooldown > 0f) attackCooldown -= Time.deltaTime;
            if (leapCooldown > 0f) leapCooldown -= Time.deltaTime;

            if (targetPerson == null || !IsPersonAlive(targetPerson))
            {
                FindNewTarget();
                targetLostTimer += Time.deltaTime;
                if (targetLostTimer > 0.5f && targetPerson == null)
                {
                    if (screamSource.isPlaying) screamSource.Stop();
                }
            }
            else
            {
                targetLostTimer = 0f;
                if (!screamSource.isPlaying) screamSource.Play();
                
                TrackTargetVelocity();
                ProcessEnvironmentAndDecide();
                ExecuteState();
                HandleLeap();
                HandleAttackIfClose();
            }

            UpdateSpriteFlip();
            ObstacleBreakCheck();
        }

        void TrackTargetVelocity()
        {
            if (lastTargetPosition != Vector2.zero)
            {
                targetVelocity = ((Vector2)targetPerson.transform.position - lastTargetPosition) / Time.deltaTime;
            }
            lastTargetPosition = targetPerson.transform.position;
        }

        void ProcessEnvironmentAndDecide()
        {
            if (Time.time - lastDecisionTime < decisionInterval) return;
            lastDecisionTime = Time.time;

            positionHistory.Add(transform.position);
            if (positionHistory.Count > 15) positionHistory.RemoveAt(0);

            Vector2 forward = sr.flipX ? Vector2.left : Vector2.right;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, forward, 3f, groundLayer);
            
            isCurrentlyBlocked = hit.collider != null && hit.collider.transform.root != transform.root && hit.collider.transform.root != targetPerson.transform.root;

            if (isCurrentlyBlocked)
            {
                if (lastObstacle == hit.collider.gameObject)
                {
                    timeBlockedOnCurrentObstacle += decisionInterval;
                }
                else
                {
                    lastObstacle = hit.collider.gameObject;
                    timeBlockedOnCurrentObstacle = 0f;
                }
            }
            else
            {
                timeBlockedOnCurrentObstacle = 0f;
                lastObstacle = null;
            }

            float distToTarget = Vector2.Distance(transform.position, targetPerson.transform.position);
            bool targetMovingFast = targetVelocity.magnitude > 6f;

            if (isCurrentlyBlocked)
            {
                if (timeBlockedOnCurrentObstacle > 0.6f)
                    currentState = AIState.BreakingObstacle;
                else
                    CalculateAndExecuteJump(hit.collider);
            }
            else if (targetMovingFast && distToTarget > 4f)
            {
                currentState = AIState.PredictiveIntercept;
            }
            else if (Mathf.Abs(targetPerson.transform.position.y - transform.position.y) > 4f)
            {
                currentState = AIState.Flanking;
            }
            else
            {
                currentState = AIState.Chasing;
            }
        }

        void ExecuteState()
        {
            switch (currentState)
            {
                case AIState.Chasing:
                    ChaseDirectly();
                    break;
                case AIState.PredictiveIntercept:
                    InterceptTarget();
                    break;
                case AIState.BreakingObstacle:
                    SmashThrough();
                    break;
                case AIState.Flanking:
                    FlankObstacle();
                    break;
            }
        }

        void FindNewTarget()
        {
            PersonBehaviour closest = null;
            float closestDist = float.MaxValue;
            
            foreach (var p in allPersonsCache)
            {
                if (p == null || !IsPersonAlive(p)) continue;
                if (p.transform.root == transform.root) continue;
                
                var immunity = p.GetComponent<SlenderImmunityToggler>();
                if (immunity != null && immunity.immune && !p.transform.root.name.Contains("Slenderman")) continue;

                float dist = Vector2.Distance(transform.position, p.transform.position);
                Vector2 dirToTarget = (p.transform.position - transform.position).normalized;
                
                RaycastHit2D losHit = Physics2D.Raycast(transform.position, dirToTarget, dist, groundLayer);
                if (losHit.collider == null) dist *= 0.3f; 

                if (dist < closestDist)
                {
                    closestDist = dist;
                    closest = p;
                }
            }
            targetPerson = closest;
            if (targetPerson != null) positionHistory.Clear();
        }

        void ChaseDirectly()
        {
            if (targetPerson == null) return;
            float currentSpeed = baseMoveSpeed;
            float dist = Vector2.Distance(transform.position, targetPerson.transform.position);
            if (dist < 12f) currentSpeed *= 1.25f;

            Vector2 direction = (targetPerson.transform.position - transform.position).normalized;
            rb.velocity = new Vector2(direction.x * currentSpeed, rb.velocity.y);
            CheckForGaps(direction.x);
        }

        void InterceptTarget()
        {
            if (targetPerson == null) return;
            float timeToIntercept = Vector2.Distance(transform.position, targetPerson.transform.position) / baseMoveSpeed;
            Vector2 predictedPos = (Vector2)targetPerson.transform.position + (targetVelocity * timeToIntercept * 0.85f);
            
            Vector2 direction = (predictedPos - (Vector2)transform.position).normalized;
            rb.velocity = new Vector2(direction.x * (baseMoveSpeed * 1.3f), rb.velocity.y);
            CheckForGaps(direction.x);
        }

        void FlankObstacle()
        {
            float direction = sr.flipX ? 1f : -1f; 
            rb.velocity = new Vector2(direction * baseMoveSpeed * 0.9f, rb.velocity.y);
            if (isGrounded && jumpCooldown <= 0f)
            {
                rb.velocity = new Vector2(rb.velocity.x, 22f);
                jumpCooldown = 0.6f;
            }
            if (timeBlockedOnCurrentObstacle > 2.0f) currentState = AIState.BreakingObstacle;
        }

        void SmashThrough()
        {
            if (lastObstacle != null)
            {
                BreakObject(lastObstacle);
            }
            BreakObstaclesAround(4f);
            
            if (isGrounded && jumpCooldown <= 0f)
            {
                rb.velocity = new Vector2(rb.velocity.x, 28f);
                jumpCooldown = 0.4f;
            }
            currentState = AIState.Chasing;
        }

        void CalculateAndExecuteJump(Collider2D obstacleCollider)
        {
            if (!isGrounded || jumpCooldown > 0f) return;

            float obstacleTopY = obstacleCollider.bounds.max.y;
            float heightDifference = obstacleTopY - transform.position.y;

            if (heightDifference > 10f) 
            {
                currentState = AIState.BreakingObstacle;
                return;
            }

            float gravity = Mathf.Abs(Physics2D.gravity.y * rb.gravityScale);
            float requiredVelocityY = Mathf.Sqrt(2f * gravity * (heightDifference + 2.0f));
            
            rb.velocity = new Vector2(rb.velocity.x, requiredVelocityY);
            jumpCooldown = 0.7f;
        }

        void CheckForGaps(float dirX)
        {
            if (!isGrounded || jumpCooldown > 0f) return;

            Vector2 forward = dirX > 0 ? Vector2.right : Vector2.left;
            Vector2 gapCheckStart = (Vector2)transform.position + forward * 2.5f;
            RaycastHit2D groundAhead = Physics2D.Raycast(gapCheckStart, Vector2.down, 5f, groundLayer);
            
            if (groundAhead.collider == null)
            {
                float targetYDiff = targetPerson.transform.position.y - transform.position.y;
                float jumpForce = targetYDiff > 1f ? 32f : 20f;
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpCooldown = 0.5f;
            }
        }

        void HandleLeap()
        {
            if (leapCooldown > 0f || targetPerson == null || !isGrounded) return;

            float dist = Vector2.Distance(transform.position, targetPerson.transform.position);
            if (dist > 3f && dist < 9f)
            {
                Vector2 dir = (targetPerson.transform.position - transform.position).normalized;
                rb.AddForce(new Vector2(dir.x * 25f, 30f), ForceMode2D.Impulse);
                leapCooldown = 1.5f;
                jumpCooldown = 0.5f;
            }
        }

        void HandleAttackIfClose()
        {
            if (attackCooldown > 0f || targetPerson == null) return;
            float distance = Vector2.Distance(transform.position, targetPerson.transform.position);
            
            if (distance < 3.5f)
            {
                if (targetPerson.transform.root.name.Contains("Slenderman")) return;

                foreach (var limb in targetPerson.Limbs)
                {
                    limb.Crush();
                    limb.Slice();
                    limb.BreakBone();
                }
                
                var targetRb = targetPerson.GetComponent<Rigidbody2D>();
                if (targetRb != null)
                {
                    Vector2 impactDir = (targetPerson.transform.position - transform.position).normalized;
                    targetRb.AddForce(impactDir * 65f, ForceMode2D.Impulse);
                }

                PlayRandomStabSound();
                attackCooldown = attackCooldownTime;
                targetPerson = null;
            }
        }

        void UpdateSpriteFlip()
        {
            if (targetPerson != null)
            {
                sr.flipX = targetPerson.transform.position.x < transform.position.x;
            }
            else if (Mathf.Abs(rb.velocity.x) > 0.1f)
            {
                sr.flipX = rb.velocity.x < -0.1f;
            }
        }

        void ObstacleBreakCheck()
        {
            Vector2 forward = sr.flipX ? Vector2.left : Vector2.right;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, forward, 1.8f, groundLayer);
            if (hit.collider != null && hit.collider.transform.root != transform.root)
            {
                if (rb.velocity.magnitude > 12f) 
                {
                    BreakObject(hit.collider.gameObject);
                }
            }
        }

        void BreakObstaclesAround(float radius)
        {
            int count = Physics2D.OverlapCircleNonAlloc(transform.position, radius, envCollidersCache, groundLayer);
            for (int i = 0; i < count; i++)
            {
                if (envCollidersCache[i].transform.root == transform.root) continue;
                BreakObject(envCollidersCache[i].gameObject);
            }
        }

        void BreakObject(GameObject obj)
        {
            if (obj == null) return;
            if (obj.GetComponent<DamagableMachineryBehaviour>() != null)
                obj.GetComponent<DamagableMachineryBehaviour>().ForceBreak();
            if (obj.GetComponent<DestroyableBehaviour>() != null)
                obj.GetComponent<DestroyableBehaviour>().Break(Vector2.zero);
            if (obj.GetComponent<BalloonBehaviour>() != null)
                obj.GetComponent<BalloonBehaviour>().Pop();

            var freeze = obj.GetComponent<FreezeBehaviour>();
            if (freeze != null) Destroy(freeze);

            var wire = obj.transform.Find("Wire");
            if (wire != null) Destroy(wire.gameObject);

            if (obj.GetComponent<FixedJoint2D>()) Destroy(obj.GetComponent<FixedJoint2D>());
            if (obj.GetComponent<DistanceJoint2D>()) Destroy(obj.GetComponent<DistanceJoint2D>());
            if (obj.GetComponent<FixedCableBehaviour>()) Destroy(obj.GetComponent<FixedCableBehaviour>());
            if (obj.GetComponent<ChainBehaviour>()) Destroy(obj.GetComponent<ChainBehaviour>());
            if (obj.GetComponent<SteelBindingBehaviour>()) Destroy(obj.GetComponent<SteelBindingBehaviour>());

            var pin = obj.GetComponent<PinBehaviour>();
            if (pin != null && pin.SpriteChild != null)
            {
                Destroy(pin.SpriteChild.gameObject);
                if (obj.GetComponent<HingeJoint2D>()) Destroy(obj.GetComponent<HingeJoint2D>());
                Destroy(pin);
            }
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (rb.velocity.magnitude > 10f)
            {
                BreakObject(collision.gameObject);
            }

            if (collision.collider.CompareTag("Limb"))
            {
                LimbBehaviour limb = collision.collider.GetComponent<LimbBehaviour>();
                if (limb == null || limb.Person == null) return;

                if (limb.Person.transform.root.name.Contains("Slenderman"))
                {
                    if (!cutscenePlaying)
                    {
                        cutscenePlaying = true;
                        Destroy(gameObject);
                        PlayCutscene();
                    }
                    return;
                }
            
                if (attackCooldown <= 0f)
                {
                    if (limb.Health <= 0f)
                    {
                        limb.Crush();
                        limb.Slice();
                    }
                    else
                    {
                        foreach (var l in limb.Person.Limbs)
                        {
                            l.Crush();
                            l.Slice();
                            l.BreakBone();
                        }
                    }
                    targetPerson = null;
                    PlayRandomStabSound();
                    attackCooldown = attackCooldownTime;
                }
            }
        }

       private void UnlockJeffConfig()
        {
            if (!JeffConfig.Config.JeffUnlocked)
            {
                JeffConfig.Config.JeffUnlocked = true;
                JeffConfig.SaveConfig();
                ModAPI.Notify("Unlocked Jeff the Killer Proxy Skin!");
            }
            if (!SlenderConfig.Config.PrankUnlocked)
            {
                SlenderConfig.Config.PrankUnlocked = true;
                SlenderConfig.SaveConfig();
                ModAPI.Notify("Unlocked Slenderman Prank Skin!");
            }
        }

        void PlayCutscene()
        {
            GameObject canvasObj = new GameObject("JeffSlenderCutscene");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject rawImageObj = new GameObject("VideoImage");
            rawImageObj.transform.SetParent(canvasObj.transform, false);
            var rawImage = rawImageObj.AddComponent<RawImage>();
            rawImage.color = Color.white;
            var rt = rawImage.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;

            var vp = canvasObj.AddComponent<VideoPlayer>();
            vp.renderMode = VideoRenderMode.RenderTexture;
            vp.url = "https://file.garden/akY2_gsvFxSDsHxf/Slendermod/holajeffholaslenderman.mp4";
            vp.isLooping = false;
            vp.audioOutputMode = VideoAudioOutputMode.Direct;
            vp.loopPointReached += (v) =>
            {
                Destroy(canvasObj);
                cutscenePlaying = false;
                UnlockJeffConfig();
            };
            vp.Prepare();
            vp.prepareCompleted += (v) =>
            {
                var rt2 = new RenderTexture((int)vp.width, (int)vp.height, 0);
                vp.targetTexture = rt2;
                rawImage.texture = rt2;
                vp.Play();
            };

            GameObject closeButton = new GameObject("CloseButton");
            closeButton.transform.SetParent(canvasObj.transform, false);
            var btn = closeButton.AddComponent<Button>();
            var btnImg = closeButton.AddComponent<Image>();
            btnImg.color = new Color(0.1f, 0.1f, 0.1f, 0.2f);
            btn.targetGraphic = btnImg;
            var colors = btn.colors;
            colors.normalColor = new Color(0.1f, 0.1f, 0.1f, 0.2f);
            colors.highlightedColor = new Color(0.3f, 0.3f, 0.3f, 0.4f);
            colors.pressedColor = new Color(0.05f, 0.05f, 0.05f, 0.6f);
            btn.colors = colors;

            var btnRect = closeButton.GetComponent<RectTransform>();
            btnRect.anchorMin = btnRect.anchorMax = new Vector2(0.5f, 0.5f);
            btnRect.pivot = new Vector2(0.5f, 0.5f);
            btnRect.sizeDelta = new Vector2(120, 40);
            btnRect.anchoredPosition = new Vector2(0, -200);

            var btnText = new GameObject("XText");
            btnText.transform.SetParent(closeButton.transform, false);
            var txt = btnText.AddComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            txt.text = "X";
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.fontSize = 24;
            txt.raycastTarget = false;
            var txtRect = btnText.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.pivot = new Vector2(0.5f, 0.5f);
            txtRect.anchoredPosition = Vector2.zero;

            btn.onClick.AddListener(() =>
            {
                Destroy(canvasObj);
                cutscenePlaying = false;
                UnlockJeffConfig();
            });
        }

        void PlayRandomStabSound()
        {
            if (stabClips != null && stabClips.Length > 0)
            {
                AudioSource.PlayClipAtPoint(stabClips[UnityEngine.Random.Range(0, stabClips.Length)], transform.position);
            }
        }
    }
}
