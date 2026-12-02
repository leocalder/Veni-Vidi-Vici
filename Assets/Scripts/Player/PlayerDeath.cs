using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public void Death()
    {
        // Disable components
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;

        // Blood splatter

        // Blood decals

        // Death animation
        GetComponent<Animator>().SetTrigger("Death");
    }
}
