using UnityEngine;

// Demonstrates binding two variables with SyncValue<T>: whichever one
// actually changed since the last Update — inspector edit, runtime code, or
// the other side of this same binding — drives the other to match, at
// runtime and in-editor alike (see Pilot.cs / GimbleStates.cs for the
// ExecuteAlways + Update pattern this reuses).
[ExecuteAlways]
public class VariablesBindingSample : MonoBehaviour
{
    public SyncValue<bool> syncValA = new SyncValue<bool>(false);
    public SyncValue<bool> syncValB = new SyncValue<bool>(false);

    void Start()
    {
        syncValA.Changed += syncValB.Set;
        syncValB.Changed += syncValA.Set;
    }

    void Update()
    {
        syncValA.Sync();
        syncValB.Sync();
    }
}
