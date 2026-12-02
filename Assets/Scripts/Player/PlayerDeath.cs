using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] Animator animator;

    public void Death()
    {
        // Disable components
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;
        GetComponent<Movement>().enabled = false;
        GetComponent<PlayerSlash>().enabled = false;
        GetComponent<PlayerController>().enabled = false;

        // Blood splatter

        // Blood decals

        // Death animation
        animator.SetTrigger("Death");
    }
}
