using UnityEngine;

public class WorldObject : MonoBehaviour
{
    public enum World { Isik, Golge }

    public World world;
    [Range(0f, 1f)] public float hiddenAlpha = 0f;   // diğer dünyadayken görünürlük
    public float fadeTime = 0.6f;                    // geçiş süresi (saniye)

    CharacterSwitcher switcher;
    SpriteRenderer[] sprites;
    float alpha;

    void Start()
    {
        switcher = FindAnyObjectByType<CharacterSwitcher>();
        sprites = GetComponentsInChildren<SpriteRenderer>();

        // Işık objesine sadece Yang, gölge objesine sadece Yin çarpar
        PlayerController other = world == World.Isik ? switcher.yin : switcher.yang;
        foreach (Collider2D mine in GetComponentsInChildren<Collider2D>())
            foreach (Collider2D theirs in other.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(mine, theirs);

        alpha = Target();
        Apply();
    }

    void Update()
    {
        alpha = Mathf.MoveTowards(alpha, Target(), Time.deltaTime / fadeTime);
        Apply();
    }

    float Target()
    {
        bool visible = switcher.IsYang == (world == World.Isik);
        return visible ? 1f : hiddenAlpha;
    }

    void Apply()
    {
        foreach (SpriteRenderer s in sprites)
        {
            Color c = s.color;
            c.a = alpha;
            s.color = c;
        }
    }
}
