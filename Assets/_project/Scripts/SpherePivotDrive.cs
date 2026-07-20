using UnityEngine;

// Shared PD (spring-damper) torque law: drives a Rigidbody toward a target
// local rotation by applying torque, instead of snapping localRotation
// directly. Used by both Pilot (pilot-driven) and MotorController
// (motor-driven) so the sphere pivot is always physically perturbed rather
// than kinematically set, regardless of which one currently owns it.
public static class SpherePivotDrive
{
    public static void ApplyTorqueToward(Rigidbody rb, Quaternion targetLocalRotation, float naturalFrequency, float dampingRatio)
    {
        if (!rb) return;

        Transform t = rb.transform;
        Quaternion targetWorld = t.parent ? t.parent.rotation * targetLocalRotation : targetLocalRotation;
        Quaternion error = targetWorld * Quaternion.Inverse(t.rotation);

        error.ToAngleAxis(out float angleDeg, out Vector3 axis);
        if (angleDeg > 180f) angleDeg -= 360f;
        if (float.IsNaN(axis.x)) return;

        float stiffness = naturalFrequency * naturalFrequency;
        float damping = 2f * dampingRatio * naturalFrequency;

        Vector3 angularError = axis.normalized * (angleDeg * Mathf.Deg2Rad);
        Vector3 torque = stiffness * angularError - damping * rb.angularVelocity;
        rb.AddTorque(torque, ForceMode.Acceleration);
    }
}
