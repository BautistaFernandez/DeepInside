using UnityEngine;

// ── HERENCIA/─────────────────────────────────────────────────────────

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float speed = 3f;

    public float Speed => speed;
}
