using UnityEngine;
using UnityEngine.SceneManagement;

public class ShadowStraightLine : MonoBehaviour
{
    [Header("Speed")]
    public float walkSpeed = 1f;
    public float runSpeed = 6f;
    public float maxDistance = 30f;
    public float gravity = 9.81f;
    public float turnSpeed = 300f;
    public float acceleration = 12f;
    public float losePlayerDistance = 45f;
    public float maxChaseDuration = 30f;

    [Header("Speed Animation")]
    public float crouchToStandDuration = 2.5f;
    public float walkDuration = 4f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 startPosition;
    private float stateTimer;
    private float verticalVelocity;
    private float currentSpeed;
    private bool hasBeenForcedToSprint;
    private bool startInSprintMode;
    private bool hasHitPlayer;
    private bool hasLostPlayer;
    private float chaseTimer;
    private Transform playerTransform;
    private DarknessManager darknessManager;
    private string chaseSceneName;

    private enum MonsterState { Rising, Walking, Running }
    private MonsterState currentState = MonsterState.Rising;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        startPosition = transform.position;
        SetState(startInSprintMode ? MonsterState.Running : MonsterState.Rising);
    }

    private void Update()
    {
        if (hasLostPlayer) return;
        stateTimer += Time.deltaTime;
        if (!hasBeenForcedToSprint) UpdateTimeline();

        float targetSpeed = currentState == MonsterState.Walking ? walkSpeed :
            currentState == MonsterState.Running ? runSpeed : 0f;
        Vector3 moveDirection = transform.forward;

        if (hasBeenForcedToSprint && playerTransform != null)
        {
            chaseTimer += Time.deltaTime;
            if (chaseTimer >= maxChaseDuration ||
                Vector3.Distance(transform.position, playerTransform.position) > losePlayerDistance ||
                (darknessManager != null && darknessManager.IsPlayerProtectedByStreetlight()) ||
                SceneManager.GetActiveScene().name != chaseSceneName)
            {
                LosePlayer();
                return;
            }

            Vector3 toPlayer = playerTransform.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.01f)
            {
                Vector3 desiredDirection = toPlayer.normalized;
                Quaternion targetRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
                moveDirection = desiredDirection;

                Vector3 origin = transform.position + Vector3.up * 0.8f;
                if (Physics.SphereCast(origin, 0.45f, moveDirection, out RaycastHit hit, 2.2f,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                    !hit.collider.transform.IsChildOf(playerTransform))
                {
                    Vector3 side = Vector3.Cross(Vector3.up, moveDirection);
                    Vector3 left = (moveDirection - side * 0.8f).normalized;
                    Vector3 right = (moveDirection + side * 0.8f).normalized;
                    bool leftBlocked = Physics.SphereCast(origin, 0.35f, left, out _, 1.8f,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                    bool rightBlocked = Physics.SphereCast(origin, 0.35f, right, out _, 1.8f,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                    if (!leftBlocked) moveDirection = left;
                    else if (!rightBlocked) moveDirection = right;
                }
            }
        }

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        moveDirection *= currentSpeed;

        if (controller != null)
        {
            verticalVelocity = controller.isGrounded ? -0.5f : verticalVelocity - gravity * Time.deltaTime;
            moveDirection.y = verticalVelocity;
            controller.Move(moveDirection * Time.deltaTime);
        }

        if (!hasBeenForcedToSprint && Vector3.Distance(startPosition, transform.position) >= maxDistance)
            Destroy(gameObject);
    }

    private void UpdateTimeline()
    {
        if (currentState == MonsterState.Rising && stateTimer >= crouchToStandDuration)
            SetState(MonsterState.Walking);
        else if (currentState == MonsterState.Walking && stateTimer >= walkDuration)
            SetState(MonsterState.Running);
    }

    private void SetState(MonsterState newState)
    {
        currentState = newState;
        stateTimer = 0f;
        if (animator == null) return;

        animator.SetBool("isStand", newState != MonsterState.Rising);
        animator.SetBool("isRunning", newState == MonsterState.Running);
    }

    public void ForceSprintAttack(Transform player)
    {
        if (player == null) return;
        hasBeenForcedToSprint = true;
        startInSprintMode = true;
        playerTransform = player;
        darknessManager = player.GetComponentInParent<DarknessManager>();
        chaseSceneName = SceneManager.GetActiveScene().name;
        chaseTimer = 0f;
        currentSpeed = runSpeed;
        SetState(MonsterState.Running);
    }

    private void LosePlayer()
    {
        hasLostPlayer = true;
        if (darknessManager != null) darknessManager.ShadowLostPlayer();
        if (animator != null)
        {
            animator.SetBool("isRunning", false);
            animator.SetBool("isStand", false);
        }
        Destroy(gameObject, 1.25f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer || !other.CompareTag("Player")) return;
        DarknessManager manager = other.GetComponentInParent<DarknessManager>();
        if (manager == null) manager = other.GetComponent<DarknessManager>();
        if (manager == null) return;

        hasHitPlayer = true;
        manager.PlayerDied();
    }
}
