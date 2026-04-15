using System.Collections.Generic;
using UnityEngine;

public class SyncManager : MonoBehaviour
{
    public static SyncManager Instance;

    private Queue<PlayerState> stateQueue = new Queue<PlayerState>();

    [Header("Settings")]
    public float delay = 0.1f;
    public int maxBufferSize = 200;

    void Awake()
    {
        Instance = this;
    }

    public void SendState(PlayerState state)
    {
        // 🔥 FIX: use unscaled time
        state.time = Time.unscaledTime;

        stateQueue.Enqueue(state);

        if (stateQueue.Count > maxBufferSize)
        {
            stateQueue.Dequeue();
        }
    }

    public bool TryGetState(out PlayerState state)
    {
        if (stateQueue.Count > 0 &&
            Time.unscaledTime - stateQueue.Peek().time >= delay) // 🔥 FIX
        {
            state = stateQueue.Dequeue();
            return true;
        }

        state = default;
        return false;
    }
}