using UnityEngine;

public class Door : MonoBehaviour
{
    public PressureButton[] buttons;   // Herhangi biri basılıysa açılır

    public bool opensWithBall;          // Enerji topuyla açılabilir mi?
    bool openedByBall;

    Collider2D col;
    SpriteRenderer sprite;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    public void HitByBall()
    {
        if (opensWithBall) openedByBall = true;
    }

    void Update()
    {
        bool open = openedByBall;
        foreach (PressureButton b in buttons)
            if (b.IsPressed) open = true;

        col.enabled = !open;

        Color c = sprite.color;
        c.a = open ? 0.25f : 1f;
        sprite.color = c;
    }
}
