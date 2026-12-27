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

    public bool flippable;        // enerji topu dünyasını değiştirir
    public Sprite lightSprite;
    public Sprite shadowSprite;

    void Start()
    {
        switcher = FindAnyObjectByType<CharacterSwitcher>();
        sprites = GetComponentsInChildren<SpriteRenderer>();
        Refresh();
        alpha = Target();
        Apply();
    }

    public void Flip()
    {
        if (!flippable) return;
        world = world == World.Isik ? World.Golge : World.Isik;
        Refresh();
    }

    // Işık objesine sadece Yang, gölge objesine sadece Yin çarpar
    void Refresh()
    {
        if (flippable) sprites[0].sprite = world == World.Isik ? lightSprite : shadowSprite;
        Ignore(switcher.yang, world != World.Isik);
        Ignore(switcher.yin, world != World.Golge);
    }

    void Ignore(PlayerController who, bool ignore)
    {
        foreach (Collider2D mine in GetComponentsInChildren<Collider2D>())
            foreach (Collider2D theirs in who.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(mine, theirs, ignore);
        who.GetComponent<Rigidbody2D>().WakeUp();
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
