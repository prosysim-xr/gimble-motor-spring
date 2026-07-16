using UnityEngine;

// Drives a single motor shaft around its own local Z axis from one slider value,
// and directly rotates the shared sphere pivot around its own "dir" axis.
// If a Pilot is assigned, the slider is pulled from one of its two channels
// each frame; otherwise the slider field below can be set/tested directly.
[ExecuteAlways]
public class Motor : MonoBehaviour
{
    public enum PilotChannel { Slider1, Slider2 }

    [Header("References")]
    public Transform axisMotor;
    public Transform spherePivot;
    public Pilot pilot;
    public PilotChannel pilotChannel = PilotChannel.Slider1;

    [Header("Sphere Drive")]
    public Vector3 dir = Vector3.right; // sphere-local axis this motor rotates

    [Header("Slider")]
    [Range(-1f, 1f)] public float slider = 0f;

    [Header("Settings")]
    public float maxAngle = 45f;

    // The rotation this motor previously applied to the pivot, so it can be
    // replaced without disturbing whatever the other motor contributed.
    Quaternion appliedContribution = Quaternion.identity;

    void Update()
    {
        if (pilot) slider = pilotChannel == PilotChannel.Slider1 ? pilot.CurrentSlider1 : pilot.CurrentSlider2;

        RotateMotorShaft(slider);
        RotateSpherePivot();
    }

    public void RotateMotorShaft(float value)
    {
        if (!axisMotor) return;
        axisMotor.localRotation = Quaternion.Euler(0f, 0f, value * maxAngle);
    }

    public void RotateSpherePivot()
    {
        if (!spherePivot) return;

        Quaternion newContribution = Quaternion.AngleAxis(slider * maxAngle, dir);
        spherePivot.localRotation = newContribution * Quaternion.Inverse(appliedContribution) * spherePivot.localRotation;
        appliedContribution = newContribution;
    }
}
