using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyDeath : MonoBehaviour
{
    [SerializeField] Animator animator;

    public void Death()
    {
        // Disable components
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;

        // Blood splatter

        // Blood decals

        // Death animation
        animator.SetTrigger("Death");
    }
}
