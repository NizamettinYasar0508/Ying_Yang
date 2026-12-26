using UnityEngine;

// Işık kapısından sadece Yang, gölge kapısından sadece Yin geçer.
// Enerji topu çarpınca kapı taraf değiştirir.
[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class FlipDoor : MonoBehaviour
{
    public bool isLight;          // başlangıçta ışık kapısı mı?
    public Sprite lightSprite;    // isik_kapi
    public Sprite shadowSprite;   // golge_kapi

    CharacterSwitcher switcher;

    void Start()
    {
        switcher = FindAnyObjectByType<CharacterSwitcher>();
        Apply();
    }

    public void Flip()
    {
        isLight = !isLight;
        Apply();
    }

    void Apply()
    {
        GetComponent<SpriteRenderer>().sprite = isLight ? lightSprite : shadowSprite;
        SetPass(switcher.yang, isLight);
        SetPass(switcher.yin, !isLight);
    }

    void SetPass(PlayerController who, bool canPass)
    {
        Collider2D door = GetComponent<Collider2D>();
        foreach (Collider2D c in who.GetComponentsInChildren<Collider2D>())
            Physics2D.IgnoreCollision(door, c, canPass);
    }
}
