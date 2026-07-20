using UnityEngine;

// Global switch Motors check before actively rotating the sphere pivot.
// True whenever there's no Pilot assigned, or the Pilot has stood down
// (driveMode is MotorDriven).
[ExecuteAlways]
public class MotorController : MonoBehaviour
{
    public Pilot pilot;
    public GimbleStates gimbleStates;

    [Header("Sphere Drive")]
    public Rigidbody spherePivotBody;
    public Motor motorTheta; // x / lateral axis motor
    public Motor motorPhi;   // z / longitudinal axis motor

    [Header("Torque Drive (2nd-order system, see Motor.cs)")]
    [Min(0.01f)] public float naturalFrequency = 20f; // ωn, rad/s — response speed if undamped
    [Range(0f, 2f)] public float dampingRatio = 1f;    // ζ — 1=critical (fastest no-overshoot)

    public bool UseMotor => !pilot || pilot.driveMode == Pilot.DriveMode.MotorDriven;

    // Gimble's current angles, sourced from GimbleStates, for reference.
    public float Theta => gimbleStates ? gimbleStates.theta : 0f;
    public float Phi => gimbleStates ? gimbleStates.phi : 0f;

    // Recomposes the sphere pivot's target rotation fresh each physics step
    // from both motors' current shaft angles, in the same fixed order as
    // Pilot.RotateSpherePivot (theta/x first, phi/z second), so (0,0) always
    // resolves to exact identity instead of drifting via incremental
    // composition. Torque is applied toward that target rather than snapping
    // localRotation, so the sphere pivot stays physically perturbed.
    void FixedUpdate()
    {
        if (!UseMotor || !spherePivotBody || !motorTheta || !motorPhi) return;

        Quaternion contributionTheta = Quaternion.AngleAxis(motorTheta.CurrentAngle, motorTheta.dir);
        Quaternion contributionPhi = Quaternion.AngleAxis(motorPhi.CurrentAngle, motorPhi.dir);
        Quaternion targetLocalRotation = contributionTheta * contributionPhi;
        SpherePivotDrive.ApplyTorqueToward(spherePivotBody, targetLocalRotation, naturalFrequency, dampingRatio);
    }
}
