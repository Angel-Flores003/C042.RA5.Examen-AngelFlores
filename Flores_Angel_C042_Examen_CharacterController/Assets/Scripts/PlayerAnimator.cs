using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;  
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private float speedSmoothTime = 0.1f;

    private void OnEnable()
    {
        // TODO
        movement.JumpStarted += OnJumpStarted;
	}

    private void OnDisable()
    {
        // TODO
        movement.JumpStarted -= OnJumpStarted;
	}

    private void Update()
    {
		// TODO

	}

    private void OnJumpStarted()
    {
        // TODO
        //animator.avatar
    }
}
