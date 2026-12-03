using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer restartSpritePrefab;

    InputAction restartAction;

    bool isDead = false;

    void Start()
    {
        restartAction = InputSystem.actions.FindAction("Restart");
    }

    public void Death()
    {
        isDead = true;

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

        // Show restart UI
        Instantiate(restartSpritePrefab, transform.position - transform.up * 0.0625f * 40, Quaternion.identity);
    }

    void Update()
    {
        if (isDead)
        {
            if (restartAction.WasPressedThisFrame())
            {
                // Restart current scene
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}
