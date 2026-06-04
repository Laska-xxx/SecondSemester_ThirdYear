using UnityEngine;

public class ProceduralLimb : MonoBehaviour
{
    public LimbsController bodyController;

    [Header("Limb")]
    public HingeJoint hipJoint;
    public HingeJoint kneeJoint;
    public HingeJoint ankleJoint;

    [Header("Limb Step Settings")]
    public float hipAmplitude = 30f;
    public float kneeAmplitude = 45f;
    public float ankleAmplitude = 25f;

    public bool isLeadingLeg = true;

    private void FixedUpdate()
    {
        float phaseOffset = isLeadingLeg ? 0f : Mathf.PI;
        float currentPhase = bodyController.GlobalPhase + phaseOffset;

        float hipTarget = Mathf.Sin(currentPhase) * hipAmplitude;

        float swingPhase = Mathf.Sin(currentPhase);
        float kneeTarget = 0f;

        if (swingPhase > 0f)
        {
            kneeTarget += swingPhase * kneeAmplitude;
        }

        float ankleTarget = Mathf.Cos(currentPhase) * ankleAmplitude;

        SetJointTarget(hipJoint, hipTarget);
        SetJointTarget(kneeJoint, kneeTarget);
        SetJointTarget(ankleJoint, ankleTarget);
    }

    private void SetJointTarget(HingeJoint joint, float targetAngle)
    {
        JointSpring spring = joint.spring;
        spring.targetPosition = targetAngle;
        joint.spring = spring;
    }

}