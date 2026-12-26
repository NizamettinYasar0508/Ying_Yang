using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 11f;
    public float fallMultiplier = 1.6f;   // düşerken ek yerçekimi

    Rigidbody2D rb;
    float move;
    bool jumpRequested;
    bool isActive;

    public bool IsActive => isActive;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetActive(bool value)
    {
        isActive = value;
        move = 0f;
        jumpRequested = false;

        // Bekleyen karakter yatayda kilitlenir: kaymaz, itilmez
        rb.constraints = value
            ? RigidbodyConstraints2D.FreezeRotation
            : RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
        rb.WakeUp();
    }

    void Update()
    {
        if (!isActive) return;

        move = 0f;
        if (Input.GetKey(KeyCode.A)) move -= 1f;
        if (Input.GetKey(KeyCode.D)) move += 1f;

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            jumpRequested = true;

        // Baktığı yöne dönsün (ileride skill için de lazım)
        if (move != 0f)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * move;
            transform.localScale = s;
        }
    }

    void FixedUpdate()
    {
        float y = rb.linearVelocity.y;
        if (jumpRequested)
        {
            y = jumpForce;
            jumpRequested = false;
        }
        // Düşerken ya da Space erken bırakılınca daha hızlı yere in
        bool shortJump = isActive && y > 0f && !Input.GetKey(KeyCode.Space);
        if (y < 0f || shortJump)
            y += Physics2D.gravity.y * rb.gravityScale * (fallMultiplier - 1f) * Time.fixedDeltaTime;

        rb.linearVelocity = new Vector2(move * moveSpeed, y);
    }

    public bool IsGrounded()
    {
        // Altında bir şeye değiyor mu? (zemin, kutu veya diğer karakter)
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = false;
        filter.SetNormalAngle(45f, 135f);
        return rb.IsTouching(filter);
    }
}