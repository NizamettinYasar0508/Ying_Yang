using UnityEngine;

// Butonlardan biri basılıyken yukarı çıkar, bırakılınca iner.
[RequireComponent(typeof(Rigidbody2D))]
public class Lift : MonoBehaviour
{
    public PressureButton[] buttons;
    public float height = 6f;
    public float speed = 2f;

    Rigidbody2D rb;
    Vector2 start;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        start = rb.position;
    }

    void FixedUpdate()
    {
        bool up = false;
        foreach (PressureButton b in buttons)
            if (b.IsPressed) up = true;
        Vector2 target = up ? start + Vector2.up * height : start;
        rb.MovePosition(Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime));
    }
}
