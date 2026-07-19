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
    public Transform spherePivot;
    public Motor motorTheta; // x / lateral axis motor
    public Motor motorPhi;   // z / longitudinal axis motor

    public bool UseMotor => !pilot || pilot.driveMode == Pilot.DriveMode.MotorDriven;

    // Gimble's current angles, sourced from GimbleStates, for reference.
    public float Theta => gimbleStates ? gimbleStates.theta : 0f;
    public float Phi => gimbleStates ? gimbleStates.phi : 0f;

    // Recomposes the sphere pivot fresh each frame from both motors'
    // current shaft angles, in the same fixed order as Pilot.RotateSpherePivot
    // (theta/x first, phi/z second), so (0,0) always resolves to exact
    // identity instead of drifting via incremental composition.
    void LateUpdate()
    {
        if (!UseMotor || !spherePivot || !motorTheta || !motorPhi) return;

        Quaternion contributionTheta = Quaternion.AngleAxis(motorTheta.CurrentAngle, motorTheta.dir);
        Quaternion contributionPhi = Quaternion.AngleAxis(motorPhi.CurrentAngle, motorPhi.dir);
        spherePivot.localRotation = contributionTheta * contributionPhi;
    }
}
