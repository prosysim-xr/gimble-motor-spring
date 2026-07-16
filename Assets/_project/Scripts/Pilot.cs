using UnityEngine;

// Owns the two top-level sliders, eases them back to zero when not actively
// piloting, and directly rotates the shared sphere pivot from both channels.
[ExecuteAlways]
public class Pilot : MonoBehaviour
{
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
    public bool usePilot = true;
    public bool useResetToZero = true;
    public float returnToZeroSpeed = 5f;

    float currentSlider1;
    float currentSlider2;

    public float CurrentSlider1 => currentSlider1;
    public float CurrentSlider2 => currentSlider2;
    void Start()
    {
        currentSlider1 = slider1;
        currentSlider2 = slider2;
    }
    void Update()
    {
        if (usePilot)
        {
            currentSlider1 =  slider1;
            currentSlider2 = slider2;
            RotateSpherePivot(currentSlider1, currentSlider2);
        }
        else
        {
            currentSlider1 = UpdateCurrentSlider(currentSlider1, 0f);
            currentSlider2 = UpdateCurrentSlider(currentSlider2, 0f);
            
            if (useResetToZero)
            {
                RotateSpherePivot(currentSlider1, currentSlider2);
            }
        }
        
    }

    float UpdateCurrentSlider(float initial, float final)
    {
        return Mathf.Lerp(initial,final, Time.deltaTime * returnToZeroSpeed);
    }

    public void RotateSpherePivot(float x, float y)
    {
        Quaternion contribution1 = Quaternion.AngleAxis(x * maxAngle, dir1);
        Quaternion contribution2 = Quaternion.AngleAxis(y * maxAngle, dir2);
        spherePivot.localRotation = contribution1 * contribution2;
    }
}
