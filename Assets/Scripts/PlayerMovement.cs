using UnityEngine;

public class PlayerBovement : MonoBehaviour
{

    public float jumpForce = 0f;
    public float moveSpeed = 0f;
    public Transform GroundCheck;
    public LayerMask GroundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");

        animator.SetFloat("HorizontalSpeed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalSpeed", rb.linearVelocity.y);

        rb.linearVelocity = new Vector2 (moveInput*moveSpeed, rb.linearVelocityY);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !IsAttackPlaying())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
        }
        if (Input.GetKeyDown(KeyCode.Mouse1) &&
            isGrounded && !IsAttackPlaying())
        {
            animator.SetTrigger("Attack");
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(GroundCheck.position, 0.2f, GroundLayer);
    }

    private bool IsAttackPlaying()
    {
        AnimatorStateInfo currentState =
            animator.GetCurrentAnimatorStateInfo(0);

        if (currentState.IsName("Base Layer.NormalAttack"))
            return true;

        if (animator.IsInTransition(0))
        {
            AnimatorStateInfo nextState =
                animator.GetNextAnimatorStateInfo(0);

            return nextState.IsName("Base Layer.NormalAttack");
        }

        return false;
    }

}
