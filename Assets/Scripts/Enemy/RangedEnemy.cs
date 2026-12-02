using Unity.VisualScripting;
using UnityEngine;

enum State
{
    Dormant,
    WakingUp,
    Positioning,
    Aiming,
    Recovering
}

[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(Rigidbody2D))]
public class RangedEnemy : Enemy
{
    [SerializeField] float moveRange = 5f;
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] Animator animator;

    Movement movement;
    Rigidbody2D rb2D;
    Room room;
    State currentState;
    Vector2 targetPosition;
    float timeInState = 0;


    void Awake()
    {
        room = GetComponentInParent<Room>();
    }
    
    void Start()
    {
        movement = GetComponent<Movement>();
        rb2D = GetComponent<Rigidbody2D>();

        currentState = State.Dormant;
    }

    public override void WakeUp()
    {
        ChangeState(State.WakingUp);
    }

    void Update()
    {
        timeInState += Time.deltaTime;

        switch (currentState)
        {
            case State.Dormant:
                // Do nothing
                break;
            case State.WakingUp:
                float wakeUpLength = 2f;
                if (timeInState < wakeUpLength)
                {
                    break;
                }
                else
                {
                    ChangeState(State.Positioning);
                    break;
                }

            case State.Positioning:
                if (!movement.HasReached(targetPosition))
                {
                    Vector2 direction = (targetPosition - rb2D.position).normalized;
                    animator.SetBool("isMoving", true);
                    movement.Move(direction, moveSpeed);
                }
                else
                {
                    movement.ZeroVelocity();
                    animator.SetBool("isMoving", false);
                    ChangeState(State.Aiming);
                }
                break;

            case State.Aiming:
                float aimingDuration = 0.6f;
                if (timeInState < aimingDuration)
                {
                    break;
                }
                else
                {
                    ShootProjectile();
                    ChangeState(State.Recovering);
                    break;
                }

            case State.Recovering:
                float recoveryDuration = 0.4f;
                if (timeInState < recoveryDuration)
                {
                    break;
                }
                else
                {
                    ChangeState(State.Positioning);
                    break;
                }
        }
    }

    void ShootProjectile()
    {

    }

    void ChangeState(State state)
    {
        currentState = state;

        timeInState = 0;

        switch (currentState)
        {
            case State.Dormant:
                // Do nothing
                break;
            case State.WakingUp:
                break;

            case State.Positioning:
                Vector2 pointInRange = (Vector2)transform.position + Random.insideUnitCircle * moveRange;
                targetPosition = room.ClampToBoundaries(pointInRange);
                break;

            case State.Aiming:
                break;

            case State.Recovering:
                break;

        }
    }
}
