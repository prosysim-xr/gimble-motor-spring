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
    public bool usePilotResetter = false;
    public float returnToZeroSpeed = 5f;

    float currentSlider1;
    float currentSlider2;
    bool lastUsePilot = true;
    bool lastUsePilotResetter = false;

    void Start()
    {
        currentSlider1 = slider1;
        currentSlider2 = slider2;
    }

    void OnValidate()
    {
        BindUsePilotAndUsePilotRestter(ref usePilot, lastUsePilot, ref usePilotResetter);
        BindUsePilotAndUsePilotRestter(ref usePilotResetter, lastUsePilotResetter, ref usePilot);

        lastUsePilot = usePilot;
        lastUsePilotResetter = usePilotResetter;
    }

    // Keeps usePilot/usePilotResetter as exact opposites: if `field` actually
    // changed since the last validate (oldVal), forces `other` to match.
    void BindUsePilotAndUsePilotRestter(ref bool field, bool oldVal, ref bool other)
    {
        if (field == oldVal) return;
        other = !field;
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

            if (usePilotResetter)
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
