using UnityEngine;
 
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class EnergyBall : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 3f;
 
    GameObject owner;
 
    public void Launch(Vector2 dir, GameObject shooter)
    {
        owner = shooter;
        GetComponent<CircleCollider2D>().isTrigger = true;
 
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.linearVelocity = dir * speed;
 
        Destroy(gameObject, lifeTime);
    }
 
    void OnTriggerEnter2D(Collider2D other)
    {
        // Atan karakterin ve buton gibi trigger'ların içinden geçer
        if (other.gameObject == owner || other.isTrigger) return;
 
        Door door = other.GetComponent<Door>();
        if (door != null) door.HitByBall();
 
        FlipDoor flip = other.GetComponent<FlipDoor>();
        if (flip != null) flip.Flip();

        WorldObject platform = other.GetComponent<WorldObject>();
        if (platform != null) platform.Flip();
 
        Destroy(gameObject);
    }
}
 
