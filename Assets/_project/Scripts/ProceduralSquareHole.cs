using UnityEngine;

// Drives 4 existing "wall" cubes so together they form a square frame
// with a square hole in the middle. Assign the 4 border cubes in the inspector.
//[ExecuteAlways]
public class ProceduralSquareHole : MonoBehaviour
{
    [Header("Frame Walls (assign the 4 border cubes)")]
    public Transform frontWall;
    public Transform backWall;
    public Transform leftWall;
    public Transform rightWall;

    [Header("Dimensions (meters)")]
    [Min(0.01f)] public float outerSize_m = 1f;
    [Min(0.01f)] public float holeSize_m = 0.4f;
    [Min(0.001f)] public float wallHeight_m = 0.1f;

    void OnEnable() => Generate();

    void OnValidate()
    {
        holeSize_m = Mathf.Min(holeSize_m, outerSize_m - 0.01f);
        Generate();
    }

    public void Generate()
    {
        if (!AllWallsAssigned()) return;

        FrameLayout layout = FrameLayout.Calculate(outerSize_m, holeSize_m, wallHeight_m);
        layout.Apply(frontWall, backWall, leftWall, rightWall);
    }

    bool AllWallsAssigned() => frontWall && backWall && leftWall && rightWall;

    // Pure math for where each wall cube should sit, kept separate from
    // the MonoBehaviour so it stays easy to read in isolation.
    struct FrameLayout
    {
        public Vector3 frontPos, frontScale;
        public Vector3 backPos, backScale;
        public Vector3 leftPos, leftScale;
        public Vector3 rightPos, rightScale;

        public static FrameLayout Calculate(float outerSize_m, float holeSize_m, float wallHeight_m)
        {
            float outerHalf = outerSize_m * 0.5f;
            float innerHalf = holeSize_m * 0.5f;
            float border = outerHalf - innerHalf; // beam width of each wall

            return new FrameLayout
            {
                // Front/back walls span the full outer width.
                frontScale = new Vector3(outerSize_m, wallHeight_m, border),
                frontPos = new Vector3(0f, 0f, innerHalf + border * 0.5f),

                backScale = new Vector3(outerSize_m, wallHeight_m, border),
                backPos = new Vector3(0f, 0f, -innerHalf - border * 0.5f),

                // Left/right walls only span the hole's height, filling the corners
                // left over by the front/back beams.
                leftScale = new Vector3(border, wallHeight_m, holeSize_m),
                leftPos = new Vector3(-innerHalf - border * 0.5f, 0f, 0f),

                rightScale = new Vector3(border, wallHeight_m, holeSize_m),
                rightPos = new Vector3(innerHalf + border * 0.5f, 0f, 0f),
            };
        }

        public readonly void Apply(Transform front, Transform back, Transform left, Transform right)
        {
            // Force identity rotation so scale always maps to clean world X/Z,
            // regardless of how these cubes were rotated during manual placement.
            front.SetLocalPositionAndRotation(frontPos, Quaternion.identity);
            front.localScale = frontScale;

            back.SetLocalPositionAndRotation(backPos, Quaternion.identity);
            back.localScale = backScale;

            left.SetLocalPositionAndRotation(leftPos, Quaternion.identity);
            left.localScale = leftScale;

            right.SetLocalPositionAndRotation(rightPos, Quaternion.identity);
            right.localScale = rightScale;
        }
    }
}
