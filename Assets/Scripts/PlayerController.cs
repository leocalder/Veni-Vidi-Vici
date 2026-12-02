using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Movement))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] Animator animator;
    Movement movement;
    InputAction moveAction;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");

        movement = GetComponent<Movement>();
    }

    void Update()
    {
        Vector2 inputVector = moveAction.ReadValue<Vector2>();
        movement.Move(inputVector, speed);

        if (inputVector != Vector2.zero)
        {
            animator.SetBool("isMoving", true);
        }
        else
        {
            animator.SetBool("isMoving", false);
        }
    }
}
