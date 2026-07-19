using UnityEngine;

// Tracks the sphere pivot's current tilt as two angles, read via
// swing-twist decomposition of its local rotation:
//  - theta: x-axis / lateral angle (twist around Vector3.right)
//  - phi:   z-axis / longitudinal angle (twist around Vector3.forward)
// Exposed through MotorController as a read-only reference for the
// gimble's current state.
[ExecuteAlways]
public class GimbleStates : MonoBehaviour
{
    [Header("References")]
    public Transform spherePivot;

    [Header("Debug")]
    public float theta; // x / lateral angle, degrees
    public float phi;   // z / longitudinal angle, degrees

    void Update()
    {
        if (!spherePivot) return;

        theta = GetTwistAngle(spherePivot.localRotation, Vector3.right);
        phi = GetTwistAngle(spherePivot.localRotation, Vector3.forward);
    }

    public static float GetTwistAngle(Quaternion rotation, Vector3 axis)
    {
        axis.Normalize();

        Vector3 imaginary = new(rotation.x, rotation.y, rotation.z);
        Vector3 projection = Vector3.Project(imaginary, axis);
        Quaternion twist = new(projection.x, projection.y, projection.z, rotation.w);
        twist = twist.normalized;

        twist.ToAngleAxis(out float angle, out Vector3 twistAxis);
        if (Vector3.Dot(twistAxis, axis) < 0f) angle = -angle;

        return Mathf.DeltaAngle(0f, angle);
    }
}
