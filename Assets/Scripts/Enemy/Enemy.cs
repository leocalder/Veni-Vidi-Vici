using UnityEngine;

// Every enemy MUST be a child of the room it's in
public abstract class Enemy : MonoBehaviour
{
    public abstract void WakeUp();
}
