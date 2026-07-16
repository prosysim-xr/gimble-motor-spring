using UnityEngine;

// Global switch Motors check before actively rotating the sphere pivot.
// If a Pilot is assigned, useMotor tracks the opposite of Pilot.usePilot,
// so Motors stand down whenever the Pilot is actively driving instead.
public class MotorController : MonoBehaviour
{
    public Pilot pilot;
    public bool useMotor = true;

    void Update()
    {
        if (pilot) useMotor = !pilot.usePilot;
    }
}
