using UnityEngine;

namespace NaturalMotion
{
    public partial class AwarenessBrain
    {
        private float escapePolarity = 1f, escapeSampleAt, escapeSampleX, escapeSampleDirection, escapeSampleFacing, escapeLastCall = -10f;
        private int escapeCorrections;
        private float EscapeCommand(float worldDirection)
        {
            return -MotorSpace.WalkDirection(person, worldDirection) * escapePolarity;
        }
        private bool DriveEscape(float direction)
        {
            bool reset = Time.time - escapeLastCall > 0.15f || direction != escapeSampleDirection || Facing() != escapeSampleFacing;
            escapeLastCall = Time.time;
            if (reset)
            {
                escapeSampleAt = Time.time + 0.65f; escapeSampleX = torso.position.x;
                escapeSampleDirection = direction; escapeSampleFacing = Facing(); escapeCorrections = 0;
            }
            else if (Time.time >= escapeSampleAt)
            {
                float progress = (torso.position.x - escapeSampleX) * direction;
                if (progress < -0.06f && torso.velocity.x * direction < -0.08f
                    && Grounded() && Mathf.Abs(torso.angularVelocity) < 20f)
                {
                    if (++escapeCorrections > 1) return false;
                    escapePolarity = -escapePolarity;
                }
                escapeSampleAt = Time.time + 0.65f; escapeSampleX = torso.position.x;
            }
            person.DesiredWalkingDirection = 2.5f * EscapeCommand(direction);
            return true;
        }
    }
}
