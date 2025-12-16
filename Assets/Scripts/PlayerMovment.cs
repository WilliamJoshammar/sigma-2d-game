using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private float horizontalInput;

    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpHeight = 10f;

    private SpriteRenderer sprite;
    private Animator anim;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [SerializeField] private AudioSource jumpSound;

    private bool isGrounded;

    private int remainingJumps = 2;   // <-- dubbelhopp

    private enum Movementstate { idle, running, jumping, falling, doubleJumping };
    Movementstate state = Movementstate.idle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Reset jumps when grounded
        if (isGrounded)
        {
            remainingJumps = 2;
        }

        horizontalInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);

        state = Movementstate.idle;

        if (rb.linearVelocity.x < -0.1f)
        {
            sprite.flipX = true;
            state = Movementstate.running;
        }
        if (rb.linearVelocity.x > 0.1f)
        {
            sprite.flipX = false;
            state = Movementstate.running;
        }

        // Jump & Double Jump
        if (Input.GetKeyDown(KeyCode.Space) && remainingJumps > 0)
        {
            jumpSound.Play();
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpHeight);

            if (remainingJumps == 2)
                state = Movementstate.jumping;
            else
                state = Movementstate.doubleJumping;

            remainingJumps--;
        }

        if (rb.linearVelocity.y > 0.1f)
        {
            if (remainingJumps == 1)  // dvs första hoppet är gjort, andra finns kvar
                state = Movementstate.jumping;
        }
        else if (rb.linearVelocity.y < -0.1f)
        {
            state = Movementstate.falling;
        }

        anim.SetInteger("state", (int)state);
    }
}
