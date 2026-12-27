using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    public float fallMultiplier = 1.6f;

    Rigidbody2D rb;
    float move;
    bool jumpRequested;
    bool isActive;

    public bool IsActive => isActive;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // Başlangıçta pasif kalsın, KarakterGecis açılışta birini açar.
        if (!isActive)
            rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
    }

    public void SetActive(bool value)
    {
        isActive = value;
        move = 0f;
        jumpRequested = false;

        rb.constraints = value
            ? RigidbodyConstraints2D.FreezeRotation
            : RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        rb.WakeUp();

        Debug.Log(name + " -> aktif: " + value);
    }

    void Update()
    {
        if (!isActive) return;

        // Tuşların gerçekten okunduğunu görmek için geçici kontrol
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.Space))
            Debug.Log("Tus okundu: " + name);

        move = 0f;
        if (Input.GetKey(KeyCode.A)) move -= 1f;
        if (Input.GetKey(KeyCode.D)) move += 1f;

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            jumpRequested = true;

        if (move != 0f)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * move;
            transform.localScale = s;
        }
    }

    void FixedUpdate()
    {
        if (!isActive)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float y = rb.linearVelocity.y;
        if (jumpRequested)
        {
            y = jumpForce;
            jumpRequested = false;
        }

        bool shortJump = y > 0f && !Input.GetKey(KeyCode.Space);
        if (y < 0f || shortJump)
            y += Physics2D.gravity.y * rb.gravityScale * (fallMultiplier - 1f) * Time.fixedDeltaTime;

        rb.linearVelocity = new Vector2(move * moveSpeed, y);
    }

    public bool IsGrounded()
    {
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = false;
        filter.SetNormalAngle(45f, 135f);
        return rb.IsTouching(filter);
    }
}
