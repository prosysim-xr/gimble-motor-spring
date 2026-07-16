using UnityEngine;

// Drives a single motor shaft and the shared sphere pivot. Which one leads
// depends on useMotor:
//  - true:  the sphere pivot follows the motor shaft.
//  - false: the sphere pivot is driven elsewhere (e.g. by Pilot), and the
//           shaft instead follows the sphere pivot (passive/back-driven).
[ExecuteAlways]
public class Motor : MonoBehaviour
{
    [Header("References")]
    public Transform axisMotor;
    public Transform spherePivot;
    public MotorController motorController;

    [Header("Sphere Drive")]
    public Vector3 dir = Vector3.right; // sphere-local axis this motor rotates

    bool UseMotor => !motorController || motorController.useMotor;

    void Update()
    {
        if (UseMotor) RotateSpherePivot();
        else RotateMotorShaft();
    }

    // Sphere follows the motor shaft: reads the shaft's current Z angle and
    // applies it to the sphere around this motor's own dir axis.
    public void RotateSpherePivot()
    {
        if (!spherePivot || !axisMotor) return;

        float shaftAngle = axisMotor.localEulerAngles.z;
        if (shaftAngle > 180f) shaftAngle -= 360f;

        spherePivot.localRotation = Quaternion.AngleAxis(shaftAngle, dir);
    }

    // Motor shaft follows the sphere: extracts the sphere's twist around dir
    // (swing-twist decomposition) and applies that angle to the shaft.
    public void RotateMotorShaft()
    {
        if (!axisMotor || !spherePivot) return;

        float twistAngle = GetTwistAngle(spherePivot.localRotation, dir);
        axisMotor.localRotation = Quaternion.Euler(0f, 0f, twistAngle);
    }

    static float GetTwistAngle(Quaternion rotation, Vector3 axis)
    {
        axis.Normalize();

        Vector3 imaginary = new(rotation.x, rotation.y, rotation.z);
        Vector3 projection = Vector3.Project(imaginary, axis);
        Quaternion twist = new(projection.x, projection.y, projection.z, rotation.w);
        twist = twist.normalized;

        twist.ToAngleAxis(out float angle, out Vector3 twistAxis);
        if (Vector3.Dot(twistAxis, axis) < 0f) angle = -angle;
        if (angle > 180f) angle -= 360f;

        return angle;
    }
}
