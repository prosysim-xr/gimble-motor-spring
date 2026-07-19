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
    public float returnToZeroSpeed = 1.5f;
    public float easeOutPower = 3f;

    [Header("Debug")]
    [Range(-1f, 1f)] public float normalizedAngle;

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

    // Eases the shaft's rotation back to zero: reads its current angle as a
    // -1..1 value (relative to maxAngle, shown live in the Debug slider) and
    // Lerps that toward 0 with an eased-out step, then snaps the last sliver
    // to exactly 0 so it settles cleanly like a physical device instead of
    // crawling toward it forever.
    public void AntiRotateMotorShaft()
    {
        if (!axisMotor) return;

        float currentAngle = ShaftAngle();

        normalizedAngle = currentAngle / maxAngle;

        float linearStep = Mathf.Clamp01(Time.deltaTime * returnToZeroSpeed);
        float easedStep = 1f - Mathf.Pow(1f - linearStep, easeOutPower);
        normalizedAngle = Mathf.Lerp(normalizedAngle, 0f, easedStep);

        if (Mathf.Abs(normalizedAngle) < 0.001f) normalizedAngle = 0f;

        axisMotor.localRotation = Quaternion.Euler(0f, 0f, normalizedAngle * maxAngle);
    }

    float ShaftAngle()
    {
        float shaftAngle = axisMotor.localEulerAngles.z;
        if (shaftAngle > 180f) shaftAngle -= 360f;
        return shaftAngle;
    }
}
