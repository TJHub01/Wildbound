
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpForce = 7f;

    [Header("Mobile Controls")]
    public MobileJoystick mobileJoystick;
    private bool mobileJumpRequested = false;

    [Header("Player Sound Effects")]
    public AudioClip walkingSound;
    public AudioClip jumpingSound;

    public float footstepInterval = 0.35f;

    private AudioSource audioSource;
    private float footstepTimer = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (animator == null || rb == null)
            return;

        // Movement
        float movement = 0f;

        // Disable movement while dialogue is active
        if (!TouristInteraction.DialogueIsActive)
        {
            if (Input.GetKey(KeyCode.A) ||
                Input.GetKey(KeyCode.LeftArrow))
            {
                movement = -1f;
            }

            if (Input.GetKey(KeyCode.D) ||
                Input.GetKey(KeyCode.RightArrow))
            {
                movement = 1f;
            }
        }

        // Mobile joystick movement
        if (!TouristInteraction.DialogueIsActive &&
            mobileJoystick != null &&
            Mathf.Abs(mobileJoystick.Horizontal) > 0.15f)
        {
            movement = mobileJoystick.Horizontal;
        }

        bool keyboardRunning = movement != 0 &&
            (Input.GetKey(KeyCode.LeftShift) ||
             Input.GetKey(KeyCode.RightShift));

        bool joystickRunning =
            mobileJoystick != null &&
            Mathf.Abs(mobileJoystick.Horizontal) > 0.75f &&
            !TouristInteraction.DialogueIsActive;

        bool running = keyboardRunning || joystickRunning;

        bool walking = Mathf.Abs(movement) > 0.15f && !running;

        // Walking and running sound
        bool grounded = Mathf.Abs(rb.linearVelocity.y) < 0.01f;

        if (movement != 0 && grounded)
        {
            footstepTimer -= Time.deltaTime;

            if (footstepTimer <= 0f)
            {
                if (audioSource != null && walkingSound != null)
                {
                    audioSource.PlayOneShot(walkingSound, 0.6f);
                }

                footstepTimer = running ? 0.22f : footstepInterval;
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        float speed = running ? runSpeed : walkSpeed;

        rb.linearVelocity = new Vector2(
            movement * speed,
            rb.linearVelocity.y
        );

        animator.SetBool("isWalking", walking);
        animator.SetBool("isRunning", running);

        // Flip character direction
        if (spriteRenderer != null && movement != 0)
        {
            spriteRenderer.flipX = movement < 0;
        }

        // Talk and Wait animation
        animator.SetBool(
            "isTalking",
            Input.GetKey(KeyCode.T)
        );

        animator.SetBool(
            "isWaiting",
            Input.GetKey(KeyCode.Q)
        );

        // Jump only when dialogue is inactive
        if (!TouristInteraction.DialogueIsActive)
        {
            if ((Input.GetKeyDown(KeyCode.Space) || mobileJumpRequested) &&
                Mathf.Abs(rb.linearVelocity.y) < 0.01f)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );

                animator.SetBool("isJumping", true);
                mobileJumpRequested = false;

                // Jump sound
                if (audioSource != null && jumpingSound != null)
                {
                    audioSource.PlayOneShot(jumpingSound, 0.8f);
                }
            }
        }

        // Detect landing for keyboard and mobile jumping
        if (animator.GetBool("isJumping") &&
            Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            animator.SetBool("isJumping", false);
            animator.SetTrigger("isLanding");
        }

        // Clear unused mobile jump requests
        mobileJumpRequested = false;
    }

    public void MobileJump()
    {
        if (!TouristInteraction.DialogueIsActive)
        {
            mobileJumpRequested = true;
        }
    }
}
