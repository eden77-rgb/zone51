using UnityEngine;

public class ShadowStraightLine : MonoBehaviour
{
    [Header("Speed")]
    public float walkSpeed = 1f;
    public float runSpeed = 6f;
    public float maxDistance = 30f;
    public float gravity = 9.81f;
    
    [Header("Speed Animation")]
    public float crouchToStandDuration = 2.5f;
    public float walkDuration = 4f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 startPosition;
    private float stateTimer = 0f; 
    private float verticalVelocity = 0f;
    
    private enum MonsterState { Rising, Walking, Running }
    private MonsterState currentState = MonsterState.Rising;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        startPosition = transform.position;

        SetState(MonsterState.Rising);
    }

    // Update is called once per frame
    void Update()
    {
        stateTimer += Time.deltaTime;

        UpdateTimeline();

        Vector3 moveDirection = transform.forward;
        float currentSpeed = 0f;


        // Speed attribution & Movement
        if (currentState == MonsterState.Walking)
        {
            currentSpeed = walkSpeed;
        }

        else if (currentState == MonsterState.Running)
        {
            currentSpeed = runSpeed;
        }

        moveDirection *= currentSpeed;


        // Gravity
        if (controller.isGrounded)
        {
            verticalVelocity = -0.5f;
        }

        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        moveDirection.y = verticalVelocity;

        // Movement & End
        controller.Move(moveDirection * Time.deltaTime);
        if (Vector3.Distance(startPosition, transform.position) >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    void UpdateTimeline()
    {
        switch (currentState)
        {
            case MonsterState.Rising:
                if (stateTimer >= crouchToStandDuration)
                {
                    SetState(MonsterState.Walking);
                }
                break;

            case MonsterState.Walking:
                if (stateTimer >= walkDuration)
                {
                    SetState(MonsterState.Running);
                }
                break;
        }
    }

    void SetState(MonsterState newState) 
    {
        currentState = newState;
        stateTimer = 0f;

        if (currentState == MonsterState.Rising)
        {
            animator.SetBool("isStand", false);
            animator.SetBool("isRunning", false);
        }

        else if (currentState == MonsterState.Walking)
        {
            animator.SetBool("isStand", true);
        }

        else if (currentState == MonsterState.Running)
        {
            animator.SetBool("isRunning", true);
        }
    }
}
