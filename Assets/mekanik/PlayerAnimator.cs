using UnityEngine;

[RequireComponent(typeof(Animator), typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour
{
    Animator anim;
    Rigidbody2D rb;
    PlayerController player;
    string current;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        string next;
        if (player.IsGrounded())
            next = Mathf.Abs(rb.linearVelocity.x) > 0.1f ? "run" : "idle";
        else
            next = rb.linearVelocity.y > 0.1f ? "jump" : "fall";

        if (next != current)
        {
            current = next;
            anim.Play(next);
        }
    }
}
