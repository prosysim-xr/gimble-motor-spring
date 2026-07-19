using UnityEngine;
using UnityEngine.InputSystem;

// Owns the sliders and drives the shared sphere pivot according to DriveMode:
//  - PilotDriven:      sliders drive the sphere directly.
//  - PilotResetDriven: sliders ease back to zero, still driving the sphere.
//  - MotorDriven:      Pilot stands down; Motor(s) drive the sphere instead.
public class Pilot : MonoBehaviour
{
    public enum DriveMode { PilotDriven, PilotResetDriven, MotorDriven }

    [Header("References")]
    public Transform spherePivot;
    public Transform stickKnob;
    public Transform stickTip;

    [Header("Sliders")]
    [Range(-1f, 1f)] public float slider1 = 0f;
    [Range(-1f, 1f)] public float slider2 = 0f;

    [Header("Stick Input")]
    public Camera inputCamera;
    public float stickReach = 0.5f; // world-space X/Z offset from stickTip that maps to slider ±1

    [Header("Sphere Drive")]
    public Vector3 dir1 = Vector3.right;
    public Vector3 dir2 = Vector3.forward;
    public float maxAngle = 45f;

    [Header("Pilot")]
    public DriveMode driveMode = DriveMode.PilotDriven;
    public float returnToZeroSpeed = 5f;

    float currentSlider1;
    float currentSlider2;

    bool draggingStick;

    void Start()
    {
        currentSlider1 = slider1;
        currentSlider2 = slider2;
    }

    void Update()
    {
        UpdateStick();
        DriveSpherePivot();
    }

    float UpdateCurrentSlider(float initial, float final)
    {
        return Mathf.Lerp(initial, final, Time.deltaTime * returnToZeroSpeed);
    }

    // Grabbing StickKnob hands control to the pilot; releasing it hands
    // control back to the motor(s) for force-feedback centering. Runs every
    // frame regardless of the current driveMode so a click can grab it back
    // even while the motor currently owns the sphere.
    void UpdateStick()
    {
        if (!stickKnob || !stickTip || !inputCamera || Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame && PointerHitsStickKnob())
            draggingStick = true;
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
            draggingStick = false;

        driveMode = draggingStick ? DriveMode.PilotDriven : DriveMode.MotorDriven;

        if (draggingStick)
            DragStickKnob();
        else
            stickKnob.position = Vector3.Lerp(stickKnob.position, stickTip.position, Time.deltaTime * returnToZeroSpeed);

        Vector3 deflection = stickKnob.position - stickTip.position;
        slider2 = -Mathf.Clamp(deflection.x / stickReach, -1f, 1f);
        slider1 = Mathf.Clamp(deflection.z / stickReach, -1f, 1f);
    }

    bool PointerHitsStickKnob()
    {
        Ray ray = inputCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        return Physics.Raycast(ray, out RaycastHit hit) &&
               (hit.transform == stickKnob || hit.transform.IsChildOf(stickKnob));
    }

    // Projects the pointer onto a horizontal plane through stickTip, so the
    // knob follows the cursor's world position rather than screen-space delta.
    void DragStickKnob()
    {
        Plane dragPlane = new(Vector3.up, stickTip.position);
        Ray ray = inputCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!dragPlane.Raycast(ray, out float distance)) return;

        Vector3 offset = ray.GetPoint(distance) - stickTip.position;
        stickKnob.position = stickTip.position + Vector3.ClampMagnitude(offset, stickReach);
    }

    public void RotateSpherePivot(float x, float y)
    {
        Quaternion contribution1 = Quaternion.AngleAxis(x * maxAngle, dir1);
        Quaternion contribution2 = Quaternion.AngleAxis(y * maxAngle, dir2);
        spherePivot.localRotation = contribution1 * contribution2;
    }

    public void DriveSpherePivot()
    {
        switch (driveMode)
        {
            case DriveMode.PilotDriven:
                currentSlider1 = slider1;
                currentSlider2 = slider2;
                RotateSpherePivot(currentSlider1, currentSlider2);
                break;

            case DriveMode.PilotResetDriven:
                currentSlider1 = UpdateCurrentSlider(currentSlider1, 0f);
                currentSlider2 = UpdateCurrentSlider(currentSlider2, 0f);
                RotateSpherePivot(currentSlider1, currentSlider2);
                break;

            case DriveMode.MotorDriven:
                break; // Motor(s) own the sphere pivot now.
        }
    }
}
