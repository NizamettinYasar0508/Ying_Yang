using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class SkillShooter : MonoBehaviour
{
    public EnergyBall ballPrefab;
    public float cooldown = 0.5f;

    PlayerController player;
    float nextShot;

    void Awake()
    {
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (!player.IsActive || Time.time < nextShot) return;
        if (!Input.GetKeyDown(KeyCode.E)) return;

        // W: yukarı, S: aşağı, hiçbiri: baktığı yön (sağ/sol)
        Vector2 dir = new Vector2(Mathf.Sign(transform.localScale.x), 0f);
        if (Input.GetKey(KeyCode.W)) dir = Vector2.up;
        else if (Input.GetKey(KeyCode.S)) dir = Vector2.down;

        EnergyBall ball = Instantiate(ballPrefab, transform.position, Quaternion.identity);
        ball.Launch(dir, gameObject);
        nextShot = Time.time + cooldown;
    }
}
