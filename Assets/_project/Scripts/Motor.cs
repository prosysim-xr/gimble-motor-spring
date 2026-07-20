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

    [Header("Spring Tuning (2nd-order system)")]
    [Min(0.01f)] public float naturalFrequency = 11f; // ωn, rad/s — response speed if undamped
    [Range(0f, 2f)] public float dampingRatio = 0.36f; // ζ — 0=undamped/never settles, <1=overshoots & rings, 1=critical (fastest no-overshoot), >1=overdamped (slower, no overshoot). Floored at 0 by Range: negative ζ adds energy instead of removing it and diverges.

    [Header("Spring Response (read-only, derived from ωn/ζ)")]
    public float percentOvershoot; // % past 0 on the first swing-back
    public float peakTime;         // seconds to that first overshoot peak
    public float settlingTime;     // seconds to settle within ~2% of 0
    public float oscillationCount; // approx ring-back cycles within settlingTime

    [Header("Debug")]
    [Range(-1f, 1f)] public float normalizedAngle;
    float springVelocity; // normalized units/sec
    bool wasUsingMotor;

    bool UseMotor => !motorController || motorController.UseMotor;

    // Shaft's current angle in degrees, for MotorController to read when
    // recomposing the sphere pivot.
    public float CurrentAngle => axisMotor ? ShaftAngle() : 0f;

    void Update()
    {
        bool useMotor = UseMotor;

        // The overshoot/settling formulas below assume release-from-rest
        // (v0=0). Without this, regaining control after the shaft was
        // passively following the pilot resumes with whatever springVelocity
        // was last left at, so the actual motion drifts from the predicted
        // numbers.
        if (useMotor && !wasUsingMotor) springVelocity = 0f;

        if (useMotor) AntiRotateMotorShaft();
        else RotateMotorShaft();

        // Recomputed every frame (not just while the motor is driving) so
        // the read-only fields reflect ωn/ζ as soon as you edit them, even
        // while the pilot currently has the stick.
        UpdateSpringResponse(naturalFrequency, dampingRatio);

        wasUsingMotor = useMotor;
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

        float wn = naturalFrequency; // already floored to 0.01 by [Min] on the field
        float zeta = dampingRatio;   // already floored to 0 by [Range] on the field
        float stiffness = wn * wn;
        float damping = 2f * zeta * wn;

        float acceleration = -stiffness * normalizedAngle - damping * springVelocity;
        springVelocity += acceleration * Time.deltaTime;
        normalizedAngle += springVelocity * Time.deltaTime;

        if (Mathf.Abs(normalizedAngle) < 0.001f && Mathf.Abs(springVelocity) < 0.001f)
        {
            normalizedAngle = 0f;
            springVelocity = 0f;
        }

        axisMotor.localRotation = Quaternion.Euler(0f, 0f, normalizedAngle * maxAngle);
    }

    // Standard 2nd-order step-response formulas (the same ωn/ζ math used to
    // place PID dominant poles), so the read-only fields above translate the
    // spring's feel into physical terms instead of raw stiffness/damping.
    void UpdateSpringResponse(float wn, float zeta)
    {
        if (zeta < 1f) // underdamped: overshoots and rings
        {
            float wd = wn * Mathf.Sqrt(1f - zeta * zeta); // damped natural frequency
            percentOvershoot = Mathf.Exp(-zeta * Mathf.PI / Mathf.Sqrt(1f - zeta * zeta)) * 100f;
            peakTime = Mathf.PI / wd;
            settlingTime = zeta > 0.0001f ? 4f / (zeta * wn) : Mathf.Infinity; // 2% criterion
            float period = 2f * Mathf.PI / wd;
            oscillationCount = zeta > 0.0001f ? settlingTime / period : Mathf.Infinity;
        }
        else // critically/overdamped: monotonic, no overshoot
        {
            float slowestPole = zeta * wn - wn * Mathf.Sqrt(zeta * zeta - 1f);
            percentOvershoot = 0f;
            peakTime = 0f;
            oscillationCount = 0f;
            settlingTime = slowestPole > 0.0001f ? 4f / slowestPole : 0f;
        }
    }

    float ShaftAngle()
    {
        float shaftAngle = axisMotor.localEulerAngles.z;
        if (shaftAngle > 180f) shaftAngle -= 360f;
        return shaftAngle;
    }
}
