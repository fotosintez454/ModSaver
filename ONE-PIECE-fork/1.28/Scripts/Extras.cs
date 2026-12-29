using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using System.IO;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;

namespace Mod
{
    public class ParticleParent : MonoBehaviour
    {
        public GameObject Parent;
        public bool Mouse = false;
        public bool Rotate = true;
        public bool Position = true;
        public float Up = 0;
        public float Right = 0;
        public bool Floor = false;
        public bool ScaleWithCamera = false;
        public Vector3 Euler;

        public void Update()
        {
            if (ScaleWithCamera && Parent != null)
            {
                var camera = GameObject.FindObjectOfType<Camera>().gameObject;

                var cameraOrthoSize = Camera.main.orthographicSize;
                var spriteSize = gameObject.GetComponent<SpriteRenderer>().sprite.bounds.size;
                var scale = new Vector2((cameraOrthoSize * 2f * (Screen.width / Screen.height) / spriteSize.x) * 1.8f, (cameraOrthoSize * 2f / spriteSize.y));
                transform.localScale = scale;

                transform.position = new Vector3(Camera.main.transform.position.x, Camera.main.transform.position.y);

                transform.rotation = Quaternion.Euler(0, 0, 0);
            }

            else if (Parent != null)
            {
                if (!Mouse)
                {
                    if (Position)
                    {
                        transform.position = Parent.transform.position + (Parent.transform.up * Up) + (Parent.transform.right * Right);
                    }

                    if (Rotate)
                    {
                        transform.rotation = Parent.transform.rotation;
                        transform.eulerAngles += Euler;
                    }
                }

                else
                {
                    transform.position = Global.main.MousePosition;
                }
            }

            else
            {
                if (gameObject.GetComponent<ParticleSystem>())
                {
                    gameObject.GetComponent<ParticleSystem>().Stop();

                    Destroy(gameObject, gameObject.GetComponent<ParticleSystem>().startLifetime + gameObject.GetComponent<ParticleSystem>().duration);
                }

                else
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    public class LimbRecorder : MonoBehaviour
    {
        public Vector2 OgLimits;
        public float OgMotorTorque;
        public bool OgUseLimits;
        public bool OgUseMotor;
        public Vector2 OgAnchor;
        public bool OgAutoConnectedAnchor;
        public Vector2 OgConnectedAnchor;
        public float OgBreakForce;
        public float OgBreakTorque;
        public Rigidbody2D OgConnectedBody;

        public void Awake()
        {
            if (gameObject.GetComponent<HingeJoint2D>())
            {
                OgBreakForce = gameObject.GetComponent<HingeJoint2D>().breakForce;
                OgBreakTorque = gameObject.GetComponent<HingeJoint2D>().breakTorque;
                OgLimits = gameObject.GetComponent<LimbBehaviour>().OriginalJointLimits;
                OgMotorTorque = gameObject.GetComponent<HingeJoint2D>().motor.maxMotorTorque;
                OgUseLimits = gameObject.GetComponent<HingeJoint2D>().useMotor;
                OgUseMotor = gameObject.GetComponent<HingeJoint2D>().useLimits;
                OgAnchor = gameObject.GetComponent<HingeJoint2D>().anchor;
                OgAutoConnectedAnchor = gameObject.GetComponent<HingeJoint2D>().autoConfigureConnectedAnchor;
                OgConnectedAnchor = gameObject.GetComponent<HingeJoint2D>().connectedAnchor;
                OgConnectedBody = gameObject.GetComponent<HingeJoint2D>().connectedBody;
            }
        }
    }

    public class SpecialPosition : MonoBehaviour
    {
        public static void Position(Transform Target1, Transform Target2, float Up, float Right, Vector3 GlobalMove)
        {
            var initialOffset = Target1.transform.position - Target1.transform.root.position;

            Target1.transform.position = Target2.transform.position + (Target2.transform.up * Up) + (Target2.transform.right * Right) + GlobalMove;

            Vector3 offsetChange = Target1.transform.position - (Target1.transform.root.position + initialOffset);

            foreach (var limbs in Target1.transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                if (limbs.transform != Target1.transform)
                {
                    limbs.transform.position += offsetChange;
                }
            }
        }
    }

    public class IgnoreRegen : MonoBehaviour
    {

    }

    public class OgPos : MonoBehaviour
    {
        public Vector3 OgPosition;
        public Vector2 AnchorPosition;

        public void Awake()
        {
            AnchorPosition = gameObject.GetComponent<LimbBehaviour>().Joint.connectedAnchor;

            var positionDifference = transform.position - gameObject.GetComponent<HingeJoint2D>().connectedBody.transform.position;
            var rootScale = transform.root.localScale;

            OgPosition = new Vector3(
                Mathf.Approximately(rootScale.x, 0f) ? 0f : positionDifference.x / rootScale.x,
                Mathf.Approximately(rootScale.y, 0f) ? 0f : positionDifference.y / rootScale.y,
                Mathf.Approximately(rootScale.z, 0f) ? 0f : positionDifference.z / rootScale.z
            );
        }
    }

    public class CameraMove : MonoBehaviour
    {
        public GameObject Target;
        public float Up;
        public float Right;
        public Vector3 GlobalMove;
        public Vector3 GlobalPos;

        public static void Position(GameObject User, GameObject Target, float Up, float Right, Vector3 GlobalMove, Vector3 GlobalPos)
        {
            User.GetOrAddComponent<CameraMove>().Target = Target;
            User.GetOrAddComponent<CameraMove>().Up = Up;
            User.GetOrAddComponent<CameraMove>().Right = Right;
            User.GetOrAddComponent<CameraMove>().GlobalMove = GlobalMove;
            User.GetOrAddComponent<CameraMove>().GlobalPos = GlobalPos;
        }

        public static void Reset(GameObject User)
        {
            Destroy(User.GetComponent<CameraMove>());
        }

        public void Update()
        {
            if (Target != null)
            {
                var cam = GameObject.FindObjectOfType<Camera>().gameObject;

                if (GlobalPos == Vector3.zero)
                {
                    typeof(CameraControlBehaviour).GetField("targetPos", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(cam.gameObject.GetComponent<CameraControlBehaviour>(), Target.transform.position + (Target.transform.up * Up) + (Target.transform.right * Right) + GlobalMove);
                }

                else
                {
                    typeof(CameraControlBehaviour).GetField("targetPos", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(cam.gameObject.GetComponent<CameraControlBehaviour>(), GlobalPos);
                }
            }
        }
    }

    public class AutoReposition : MonoBehaviour
    {
        public bool paused = false;
        public void Update()
        {
            var joint = gameObject.GetComponent<LimbBehaviour>().Joint;
            if (joint && !Global.main.Paused && !paused)
            {
                Vector2 Displacement = joint.connectedBody.gameObject.transform.TransformPoint(gameObject.GetComponent<OgPos>().AnchorPosition) - joint.connectedBody.gameObject.transform.TransformPoint(joint.connectedAnchor);
                this.transform.position = (Vector2)this.transform.position + Displacement;
            }
        }
    }
}
