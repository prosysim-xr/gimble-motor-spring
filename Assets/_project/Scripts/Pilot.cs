using UnityEngine;

// Owns the sliders and drives the shared sphere pivot according to DriveMode:
//  - PilotDriven:      sliders drive the sphere directly.
//  - PilotResetDriven: sliders ease back to zero, still driving the sphere.
//  - MotorDriven:      Pilot stands down; Motor(s) drive the sphere instead.
[ExecuteAlways]
public class Pilot : MonoBehaviour
{
    public enum DriveMode { PilotDriven, PilotResetDriven, MotorDriven }

    [Header("References")]
    public Transform spherePivot;

    [Header("Sliders")]
    [Range(-1f, 1f)] public float slider1 = 0f;
    [Range(-1f, 1f)] public float slider2 = 0f;

    [Header("Sphere Drive")]
    public Vector3 dir1 = Vector3.right;
    public Vector3 dir2 = Vector3.forward;
    public float maxAngle = 45f;

    [Header("Pilot")]
    public DriveMode driveMode = DriveMode.PilotDriven;
    public float returnToZeroSpeed = 5f;

    float currentSlider1;
    float currentSlider2;

    void Start()
    {
        currentSlider1 = slider1;
        currentSlider2 = slider2;
    }

    void Update()
    {
        DriveSpherePivot();
    }

    float UpdateCurrentSlider(float initial, float final)
    {
        return Mathf.Lerp(initial, final, Time.deltaTime * returnToZeroSpeed);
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
