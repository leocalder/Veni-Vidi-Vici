using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyDeath : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] ParticleSystem bloodParticlesPrefab;
    [SerializeField] SpriteRenderer[] bloodDecals;
    [SerializeField] AudioClip hitAudio;

    Room room;

    void Awake()
    {
        room = GetComponentInParent<Room>();
    }

    public void Death(Vector2 attackDirection)
    {
        // Let the room know
        room.OnEnemyDied();

        // Disable components
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().simulated = false;

        if (TryGetComponent(out RangedEnemy rangedEnemy))
        {
            rangedEnemy.enabled = false;
        }

        // Blood splatter
        Quaternion bloodRotation = Quaternion.LookRotation(Vector3.forward, attackDirection);
        ParticleSystem bloodParticles = Instantiate(bloodParticlesPrefab, 
            GetComponent<Collider2D>().bounds.center, bloodRotation);
        ParticleSystem.ShapeModule bloodShape = bloodParticles.shape;
        bloodShape.angle = UnityEngine.Random.Range(20f, 70f);

        // Blood decals
        SpriteRenderer bloodDecal = Instantiate(bloodDecals[UnityEngine.Random.Range(0, bloodDecals.Length)],
            (Vector2)GetComponent<Collider2D>().bounds.center + attackDirection * 0.2f, Quaternion.identity);
        bloodDecal.sortingOrder = 1;

        // Death animation
        animator.SetTrigger("Death");

        // Play death audio
        AudioManager.Instance.PlaySFX(hitAudio);
    }
}
