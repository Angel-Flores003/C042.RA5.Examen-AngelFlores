using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.2f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump and gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpDelay = 0.2f; 

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.2f;

    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private Transform cameraTransform; 

    private CharacterController controller;
    private float verticalVelocity;
    private float standingHeight;
    private float jumpTimer = -1f;

    public float CurrentSpeed { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsGrounded => controller.isGrounded;
    public float VerticalVelocity => verticalVelocity;

    public event Action JumpStarted;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
    }

    private void OnEnable()
    {
        input.JumpPressed += OnJumpPressed;
        input.CrouchPressed += OnCrouchPressed;
    }

    private void OnDisable()
    {
        input.JumpPressed -= OnJumpPressed;
        input.CrouchPressed -= OnCrouchPressed;
    }

    private void Update()
    {
        Vector3 moveDirection = GetMoveDirection();
        float targetSpeed = GetTargetSpeed();

        // TODO


        RotateTowards(moveDirection);
        UpdateJumpPreparation();
        ApplyGravity();

        // TODO

    }

    private Vector3 GetMoveDirection()
    {
        // TODO
        //Vector2 

        return Vector3.zero;
    }

    private float GetTargetSpeed()
    {
        // TODO


        return walkSpeed;
    }

    private void RotateTowards(Vector3 direction)
    {
        // TODO

    }

    private void OnJumpPressed()
    {
		// TODO
		if (IsGrounded || IsCrouching || jumpTimer > 0) return;

		jumpTimer = 0;
		UpdateJumpPreparation();

        JumpStarted();
	}

    private void UpdateJumpPreparation()
    {
		// TODO
		if (IsGrounded || IsCrouching || jumpTimer > 0) return;

		jumpTimer = 0;
        OnJumpPressed();

		JumpStarted();
	}

	private void ApplyGravity()
    {
        // TODO
        if (verticalVelocity > 0)
        {
            verticalVelocity = -2;
        }
    }

    private void OnCrouchPressed()
    {
        // TODO

        IsCrouching = !IsCrouching;

        //controller.center = Vector3.zero;
	}
}
