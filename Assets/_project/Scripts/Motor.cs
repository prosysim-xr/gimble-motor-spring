using UnityEngine;

// Drives a single motor shaft. Which one leads depends on useMotor:
//  - true:  the shaft eases its own angle back to zero; MotorController
//           recomposes the shared sphere pivot from all motors' angles.
//  - false: the sphere pivot is driven elsewhere (e.g. by Pilot), and the
//           shaft follows the sphere pivot (passive/back-driven).
[ExecuteAlways]
public class Motor : MonoBehaviour
{
    [Header("References")]
    public Transform axisMotor;
    public Transform spherePivot;
    public MotorController motorController;

    [Header("Sphere Drive")]
    public Vector3 dir = Vector3.right; // sphere-local axis this motor rotates

    [Header("Settings")]
    public float maxAngle = 45f; // degrees corresponding to a normalized value of 1
    public float springStiffness = 120f; // pull-to-zero strength; higher = faster, more oscillation for the same damping
    public float springDamping = 8f;     // resistance to oscillation; below ~2*sqrt(springStiffness) it will overshoot and ring

    [Header("Debug")]
    [Range(-1f, 1f)] public float normalizedAngle;
    float springVelocity; // normalized units/sec

    bool UseMotor => !motorController || motorController.UseMotor;

    // Shaft's current angle in degrees, for MotorController to read when
    // recomposing the sphere pivot.
    public float CurrentAngle => axisMotor ? ShaftAngle() : 0f;

    void Update()
    {
        if (UseMotor) AntiRotateMotorShaft();
        else RotateMotorShaft();
    }

    // Motor shaft follows the sphere: extracts the sphere's twist around dir
    // (swing-twist decomposition) and applies that angle to the shaft.
    public void RotateMotorShaft()
    {
        if (!axisMotor || !spherePivot) return;

        float twistAngle = GimbleStates.GetTwistAngle(spherePivot.localRotation, dir);
        axisMotor.localRotation = Quaternion.Euler(0f, 0f, twistAngle);
    }

    // Springs the shaft's rotation back to zero: reads its current angle as a
    // -1..1 value (relative to maxAngle, shown live in the Debug slider) and
    // integrates a damped spring (semi-implicit Euler) toward 0, so it can
    // overshoot and ring like a physical return spring instead of just
    // easing in one direction. Snaps the last sliver to exactly 0 so it
    // settles cleanly rather than ringing forever.
    public void AntiRotateMotorShaft()
    {
        if (!axisMotor) return;

        normalizedAngle = ShaftAngle() / maxAngle;

        float acceleration = -springStiffness * normalizedAngle - springDamping * springVelocity;
        springVelocity += acceleration * Time.deltaTime;
        normalizedAngle += springVelocity * Time.deltaTime;

        if (Mathf.Abs(normalizedAngle) < 0.001f && Mathf.Abs(springVelocity) < 0.001f)
        {
            normalizedAngle = 0f;
            springVelocity = 0f;
        }

        axisMotor.localRotation = Quaternion.Euler(0f, 0f, normalizedAngle * maxAngle);
    }

    float ShaftAngle()
    {
        float shaftAngle = axisMotor.localEulerAngles.z;
        if (shaftAngle > 180f) shaftAngle -= 360f;
        return shaftAngle;
    }
}
