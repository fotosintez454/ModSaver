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
    public class Pose
    {
        public static void CreatePose(bool ShouldStandUpright, float UprightForceMultiplier, float AnimationSpeedMultiplier, float Rigidity, PersonBehaviour other, float HeadRotation, float UpperBodyRotation, float MiddleBodyRotation, float LowerBodyRotation, float UpperLegFrontRotation, float LowerLegFrontRotation, float FootFrontRotation, float UpperLegRotation, float LowerLegRotation, float FootRotation, float UpperArmFront, float LowerArmFront, float UpperArm, float LowerArm)
        {
            var pose = new RagdollPose
            {
                ShouldStandUpright = ShouldStandUpright,
                ForceMultiplier = 1f,
                State = PoseState.Sitting,
                UprightForceMultiplier = UprightForceMultiplier,
                AnimationSpeedMultiplier = AnimationSpeedMultiplier,
                Rigidity = Rigidity,
                ShouldStumble = false,
                Angles = new List<RagdollPose.LimbPose>()
            };

            float[] rotations = {
                HeadRotation, UpperBodyRotation, MiddleBodyRotation, LowerBodyRotation,
                UpperLegFrontRotation, LowerLegFrontRotation, FootFrontRotation,
                UpperLegRotation, LowerLegRotation, FootRotation,
                UpperArmFront, LowerArmFront, UpperArm, LowerArm
            };

            for (int i = 0; i < rotations.Length; i++)
            {
                pose.Angles.Add(new RagdollPose.LimbPose(other.Limbs[i], rotations[i]));
            }

            pose.ConstructDictionary();

            other.Poses.Add(pose);
            other.OverridePoseIndex = (other.Poses.Count - 1);
        }

        public static void ResetPose(PersonBehaviour other)
        {
            other.OverridePoseIndex = 0;
        }
    }
}
