using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Mod
{
    public class TalkativeLimb : MonoBehaviour
    {
        private TalkativeHuman Owner
        {
            get
            {
                if (transform.root == null) return null;
                return transform.root.GetComponent<TalkativeHuman>();
            }
        }

        void Damage()
        {
            TalkativeHuman talker = Owner;
            if (talker != null) talker.ReactToHurt();
        }

        void Shot()
        {
            TalkativeHuman talker = Owner;
            if (talker != null) talker.ReactToHurt();
        }

        void Stabbed()
        {
            TalkativeHuman talker = Owner;
            if (talker != null) talker.ReactToHurt();
        }

        void Slice()
        {
            TalkativeHuman talker = Owner;
            if (talker != null) talker.ReactToHurt();
        }

        void Break()
        {
            TalkativeHuman talker = Owner;
            if (talker != null) talker.ReactToHurt();
        }
    }

    public class TalkativeHuman : MonoBehaviour
    {
        private TextMeshPro speechText;
        private GameObject speechObject;
        private bool speaking;
        private bool deathLinePlayed;
        private bool idleRoutineRunning;

        private readonly string[] greetings =
        {
            "Hey there!",
            "Hello. Nice map you have here.",
            "Anyone want to talk?",
            "What's happening?"
        };

        private readonly string[] idleLines =
        {
            "I wonder what's over there.",
            "I hope today stays peaceful.",
            "Is anybody listening?",
            "This place is kind of strange.",
            "I could really use a snack.",
            "I'm just standing here. Living my best life."
        };

        private readonly string[] hurtLines =
        {
            "Ow! That hurt!",
            "Hey, watch it!",
            "Could you not?",
            "I felt that!"
        };

        private readonly string[] deathLines =
        {
            "Well, that's unfortunate.",
            "Tell my story...",
            "I regret nothing.",
            "Goodbye, everybody."
        };

        private ContextMenuButton sayButton;
        private ContextMenuButton disableButton;

        void Start()
        {
            Transform head = transform.Find("Head");
            if (head == null) return;

            speechObject = new GameObject("TalkativeHumanSpeech");
            speechText = speechObject.AddComponent<TextMeshPro>();
            speechText.fontSize = 3f;
            speechText.alignment = TextAlignmentOptions.Center;
            speechText.color = Color.white;
            speechText.text = "";
            speechText.font = ModAPI.FindSpawnable("Holographic Display")
                .Prefab.transform.Find("Text").GetComponent<TextMeshPro>().font;

            sayButton = new ContextMenuButton(
                "talkativehuman_say",
                "Say something",
                "Make this human say something",
                OpenSayDialog
            );

            disableButton = new ContextMenuButton(
                "talkativehuman_disable",
                "Disable talking",
                "Remove this human's talking behaviour",
                DisableTalking
            );

            PhysicalBehaviour headPhysics = head.GetComponent<PhysicalBehaviour>();
            if (headPhysics != null && headPhysics.ContextMenuOptions != null)
            {
                headPhysics.ContextMenuOptions.Buttons.Add(sayButton);
                headPhysics.ContextMenuOptions.Buttons.Add(disableButton);
            }

            PersonBehaviour person = GetComponent<PersonBehaviour>();
            if (person != null)
            {
                foreach (var limb in person.Limbs)
                {
                    if (limb != null && limb.gameObject.GetComponent<TalkativeLimb>() == null)
                    {
                        limb.gameObject.AddComponent<TalkativeLimb>();
                    }
                }
            }

            Say(greetings[Random.Range(0, greetings.Length)]);
        }

        void Update()
        {
            if (speechObject == null) return;

            Transform head = transform.Find("Head");
            if (head != null)
            {
                speechObject.transform.position = head.position + head.up * 0.55f;
                speechObject.transform.rotation = Quaternion.identity;
            }
        }

        void FixedUpdate()
        {
            PersonBehaviour person = GetComponent<PersonBehaviour>();
            if (person == null) return;

            if (!person.IsAlive())
            {
                if (!deathLinePlayed)
                {
                    deathLinePlayed = true;
                    Say(deathLines[Random.Range(0, deathLines.Length)], true);
                }
                return;
            }

            if (!speaking && !idleRoutineRunning)
            {
                StartCoroutine(IdleComment());
            }
        }

        private void OpenSayDialog()
        {
            DialogBox dialog = null;
            dialog = DialogBoxManager.TextEntry(
                "Say something",
                "Type what this human should say",
                new DialogButton("Say", true, new UnityAction[1]
                {
                    () =>
                    {
                        if (dialog != null && !string.IsNullOrWhiteSpace(dialog.EnteredText))
                        {
                            Say(dialog.EnteredText);
                        }
                    }
                })
            );
        }

        private void DisableTalking()
        {
            Destroy(this);
        }

        public void ReactToHurt()
        {
            if (!speaking)
            {
                Say(hurtLines[Random.Range(0, hurtLines.Length)]);
            }
        }

        private void Say(string line, bool allowDead = false)
        {
            PersonBehaviour person = GetComponent<PersonBehaviour>();
            if (person == null || (!allowDead && !person.IsAlive())) return;
            if (speechText == null) return;

            StopAllCoroutines();
            StartCoroutine(DisplayLine(line));
        }

        private IEnumerator DisplayLine(string line)
        {
            speaking = true;
            speechText.text = line;
            yield return new WaitForSeconds(3.2f);
            if (speechText != null) speechText.text = "";
            yield return new WaitForSeconds(0.35f);
            speaking = false;
        }

        private IEnumerator IdleComment()
        {
            idleRoutineRunning = true;
            yield return new WaitForSeconds(Random.Range(7f, 13f));

            PersonBehaviour person = GetComponent<PersonBehaviour>();
            if (person != null && person.IsAlive() && !speaking)
            {
                Say(idleLines[Random.Range(0, idleLines.Length)]);
            }

            idleRoutineRunning = false;
        }

        void OnDestroy()
        {
            if (speechObject != null) Destroy(speechObject);

            Transform head = transform.Find("Head");
            if (head != null)
            {
                PhysicalBehaviour headPhysics = head.GetComponent<PhysicalBehaviour>();
                if (headPhysics != null && headPhysics.ContextMenuOptions != null)
                {
                    if (sayButton != null) headPhysics.ContextMenuOptions.Buttons.Remove(sayButton);
                    if (disableButton != null) headPhysics.ContextMenuOptions.Buttons.Remove(disableButton);
                }
            }
        }
    }
}
