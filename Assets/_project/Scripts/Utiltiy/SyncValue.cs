using System;
using System.Collections.Generic;

// Wraps a value together with the "lastValue seen" copy needed to detect when it
// actually changed (vs. being reassigned to the same value) — the same
// cached-lastValue-value trick used ad hoc in Pilot.cs, generalized so runtime
// code can bind fields to each other via the Changed event instead of
// hand-rolling a pair of `lastX` fields per binding.
[Serializable]
public class SyncValue<T>
{
    public T value;
    T lastValue;

    public event Action<T> Changed;

    public SyncValue(T initialValue)
    {
        value = lastValue = initialValue;
    }

    // Call once per frame/validate. Fires Changed and updates the cached
    // copy only when value actually moved since the previous Sync.
    public void Sync()
    {
        if (EqualityComparer<T>.Default.Equals(value, lastValue)) return;
        lastValue = value;
        Changed?.Invoke(value);
    }

    // Assigns without treating it as a change, so a bound Sync() elsewhere
    // doesn't re-fire Changed in response to its own update.
    public void Set(T syncValue) => value = lastValue = syncValue;
}
