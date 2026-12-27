using System.Collections.Generic;
using UnityEngine;

// GameManager'a eklenir.
public class Respawn : MonoBehaviour
{
    public float deathY = -10f;       // bunun altına düşen ölür
    public Rigidbody2D[] boxes;       // tahta kutular

    readonly Dictionary<PlayerController, Vector3> points = new Dictionary<PlayerController, Vector3>();
    readonly Dictionary<Rigidbody2D, Vector3> boxPoints = new Dictionary<Rigidbody2D, Vector3>();
    readonly Dictionary<FlipDoor, bool> doorStates = new Dictionary<FlipDoor, bool>();

    readonly Dictionary<WorldObject, WorldObject.World> platformStates = new Dictionary<WorldObject, WorldObject.World>();

    void Start()
    {
        foreach (PlayerController p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            points[p] = p.transform.position;
        SaveWorld();
    }

    public void SetPoint(PlayerController player, Vector3 position)
    {
        points[player] = position;
        SaveWorld();
    }

    void SaveWorld()
    {
        foreach (Rigidbody2D b in boxes) boxPoints[b] = b.transform.position;
        foreach (FlipDoor d in FindObjectsByType<FlipDoor>(FindObjectsSortMode.None))
            doorStates[d] = d.isLight;
        foreach (WorldObject w in FindObjectsByType<WorldObject>(FindObjectsSortMode.None))
            platformStates[w] = w.world;
    }

    void Update()
    {
        // Düşen karakter kendi checkpoint'ine döner
        foreach (var pair in points)
            if (pair.Key.transform.position.y < deathY) Move(pair.Key.GetComponent<Rigidbody2D>(), pair.Value);

        foreach (var pair in boxPoints)
            if (pair.Key.transform.position.y < deathY) Move(pair.Key, pair.Value);

        // R: iki karakter, kutular ve kapılar son kayda döner
        if (Input.GetKeyDown(KeyCode.R))
        {
            foreach (var pair in points) Move(pair.Key.GetComponent<Rigidbody2D>(), pair.Value);
            foreach (var pair in boxPoints) Move(pair.Key, pair.Value);
            foreach (var pair in doorStates)
                if (pair.Key.isLight != pair.Value) pair.Key.Flip();
            foreach (var pair in platformStates)
                if (pair.Key.world != pair.Value) pair.Key.Flip();
        }
    }

    void Move(Rigidbody2D body, Vector3 position)
    {
        body.linearVelocity = Vector2.zero;
        body.position = position;
        body.transform.position = position;
    }
}
