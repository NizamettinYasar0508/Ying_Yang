using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menü: YinYang > Harita Kur
public static class HaritaKurucu
{
    static Transform root;
    static Sprite groundL, groundS, platL, platS;

    static GameObject Find(string prefix)
    {
        return EditorSceneManager.GetActiveScene().GetRootGameObjects()
            .FirstOrDefault(g => g.name.ToLower().StartsWith(prefix));
    }

    static Sprite Art(string name)
    {
        return AssetDatabase.LoadAllAssetsAtPath("Assets/tasarımlar_son/" + name + ".png")
            .OfType<Sprite>().First();
    }

    [MenuItem("YinYang/Harita Kur")]
    static void Build()
    {
        GameObject button = Find("buton_"), gate = Find("butonlu_kapi"), box = Find("tahta_kutu"),
            flip = Find("golge_kapi"), shrine = Find("sunak"), grave = Find("mezar");
        Respawn respawn = Object.FindAnyObjectByType<Respawn>();
        CharacterSwitcher sw = Object.FindAnyObjectByType<CharacterSwitcher>();
        if (new Object[] { button, gate, box, flip, shrine, grave, respawn, sw }.Any(o => o == null))
        {
            Debug.LogError("Harita Kur: sahnede eksik obje var");
            return;
        }
        groundL = Art("zemin_isik"); groundS = Art("zemin_golge");
        platL = Art("platform_isik"); platS = Art("platform_golge");

        foreach (string n in new[] { "kule_otomatik", "harita", "bolumkurucu", "bolum_otomatik" })
        {
            GameObject old = Find(n);
            if (old != null) Undo.DestroyObjectImmediate(old);
        }
        root = new GameObject("Harita").transform;
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Harita Kur");

        // 1) Atlama
        Floor(-8, 8, 0); Floor(10.5f, 44, 0);
        Wall(-8.5f, 0, 8);
        // 2) İkili buton kapısı
        var a = Button(button, 13, 0); var b = Button(button, 19, 0);
        Gate(gate, 16, 0, Color.white, false, a, b);
        Point(shrine, 22, 0);
        // 3) Kutuyu butona it
        var box1 = Box(box, 25, 0);
        Gate(gate, 32, 0, Color.white, false, Button(button, 29, 0));
        // 4) Enerji topuyla açılan kapı (mavi)
        Gate(gate, 37, 0, new Color(0.4f, 0.85f, 1f), true);
        Point(grave, 40, 0);
        // 5) Asansör
        Lift(45, 8, Button(button, 42, 0), Button(button, 49, 8));
        Floor(46, 56, 8);
        Point(shrine, 52, 8);
        // 6) Işık ve gölge köprüleri
        Fixed(WorldObject.World.Isik, 58, 8); Fixed(WorldObject.World.Isik, 62.5f, 8);
        Fixed(WorldObject.World.Golge, 59, 9.5f); Fixed(WorldObject.World.Golge, 63, 9.5f);
        Floor(66, 82.5f, 8);
        Point(grave, 68, 8);
        // 7) Taraf değiştiren kapı
        Flip(flip, 71.5f, 8, false);
        // 8) Gölge tırmanır, butona basar: ışığın asansörü çıkar
        Fixed(WorldObject.World.Golge, 76.8f, 10.2f);
        Fixed(WorldObject.World.Golge, 79, 12.2f);
        Fixed(WorldObject.World.Golge, 81.2f, 14.2f);
        var c = Button(button, 86, 16);
        Lift(83.5f, 8, c, c, 8);
        Floor(84.5f, 98, 16);
        Point(shrine, 88, 16);
        // 9) Tersi: ışık tırmanır, butona basar: gölgenin asansörü çıkar
        Fixed(WorldObject.World.Isik, 92.3f, 18.2f);
        Fixed(WorldObject.World.Isik, 94.5f, 20.2f);
        Fixed(WorldObject.World.Isik, 96.7f, 22.2f);
        var d = Button(button, 101.5f, 24);
        Lift(99, 8, d, d, 16);
        Floor(100, 118, 24);
        Point(grave, 103.5f, 24);
        // 10) Kutu + buton tekrar
        var box2 = Box(box, 106, 24);
        Gate(gate, 114, 24, Color.white, false, Button(button, 110, 24));
        // 11) Son boşluk: iki karakterin de kendi basamağı var
        Fixed(WorldObject.World.Isik, 121, 24);
        Fixed(WorldObject.World.Golge, 121, 25.5f);
        Floor(124, 134, 24);
        Point(shrine, 127, 24); Point(grave, 131, 24);
        Wall(134.5f, 24, 8);

        foreach (GameObject g in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            string n = g.name.ToLower();
            if (n.StartsWith("zemin_") || g == button || g == gate || g == box || g == flip || g == shrine || g == grave)
            { Undo.RecordObject(g, "Harita Kur"); g.SetActive(false); }
        }

        respawn.boxes = new[] { box1, box2 };
        respawn.deathY = -8;
        EditorUtility.SetDirty(respawn);
        Place(sw.yang, -3);
        Place(sw.yin, -5);
        Camera.main.transform.position = new Vector3(-3, 1.5f, -10);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    static void Place(PlayerController p, float x)
    {
        p.transform.position = new Vector3(x, 1.2f, 0);
        p.jumpForce = 12f;
        EditorUtility.SetDirty(p);
        EditorUtility.SetDirty(p.transform);
    }

    static void Fit(GameObject g, float x, float y, float width, float height)
    {
        SpriteRenderer r = g.GetComponent<SpriteRenderer>();
        Vector3 s = g.transform.localScale;
        s.x *= width / r.bounds.size.x;
        s.y *= height / r.bounds.size.y;
        g.transform.localScale = s;
        g.transform.position += new Vector3(x - r.bounds.center.x, y - r.bounds.min.y, 0);
    }

    static GameObject Visual(Transform parent, Sprite sprite, WorldObject.World world, float x, float top, float width, float height, int order)
    {
        GameObject g = new GameObject("gorsel_" + world);
        SpriteRenderer r = g.AddComponent<SpriteRenderer>();
        r.sprite = sprite;
        r.sortingOrder = order;
        Fit(g, x, top - height, width, height);
        g.transform.SetParent(parent, true);
        g.AddComponent<WorldObject>().world = world;
        return g;
    }

    static GameObject Body(string name, float x, float top, float width, float height)
    {
        GameObject g = new GameObject(name);
        g.transform.SetParent(root);
        g.transform.position = new Vector3(x, top - height / 2, 0);
        g.AddComponent<BoxCollider2D>().size = new Vector2(width, height);
        return g;
    }

    // Tek çarpışma kutusu, iki dünyanın görseli
    static void Floor(float from, float to, float top)
    {
        Transform t = Body("zemin", (from + to) / 2, top, to - from, 0.6f).transform;
        int count = Mathf.CeilToInt((to - from) / 5f);
        float w = (to - from) / count;
        for (int i = 0; i < count; i++)
        {
            Visual(t, groundL, WorldObject.World.Isik, from + w * (i + 0.5f), top, w, 1.3f, 1);
            Visual(t, groundS, WorldObject.World.Golge, from + w * (i + 0.5f), top, w, 1.3f, 1);
        }
    }

    static void Wall(float x, float bottom, float height)
    {
        Transform t = Body("duvar", x, bottom + height, 1, height).transform;
        Visual(t, groundL, WorldObject.World.Isik, x, bottom + height, 1, height, 1);
        Visual(t, groundS, WorldObject.World.Golge, x, bottom + height, 1, height, 1);
    }

    static GameObject Copy(GameObject template)
    {
        GameObject g = Object.Instantiate(template, root);
        g.name = template.name;
        g.SetActive(true);
        return g;
    }

    static PressureButton Button(GameObject template, float x, float y)
    {
        GameObject g = Copy(template);
        Fit(g, x, y, 1.4f, 0.5f);
        g.GetComponent<SpriteRenderer>().sortingOrder = 2;
        return g.GetComponent<PressureButton>();
    }

    static void Gate(GameObject template, float x, float y, Color tint, bool ball, params PressureButton[] buttons)
    {
        GameObject g = Copy(template);
        Fit(g, x, y, 1, 6);
        SpriteRenderer r = g.GetComponent<SpriteRenderer>();
        r.color = tint;
        r.sortingOrder = 2;
        Door d = g.GetComponent<Door>();
        d.buttons = buttons;
        d.opensWithBall = ball;
    }

    static Rigidbody2D Box(GameObject template, float x, float y)
    {
        GameObject g = Copy(template);
        Fit(g, x, y, 1, 1);
        g.GetComponent<SpriteRenderer>().sortingOrder = 2;
        return g.GetComponent<Rigidbody2D>();
    }

    static void Flip(GameObject template, float x, float y, bool isLight)
    {
        GameObject g = Copy(template);
        FlipDoor f = g.GetComponent<FlipDoor>();
        f.isLight = isLight;
        f.lightSprite = Art("isik_kapi");
        f.shadowSprite = Art("golge_kapi");
        SpriteRenderer r = g.GetComponent<SpriteRenderer>();
        r.sprite = isLight ? f.lightSprite : f.shadowSprite;
        r.sortingOrder = 2;
        Fit(g, x, y, 1, 7);
    }

    static void Point(GameObject template, float x, float y)
    {
        GameObject g = Copy(template);
        SpriteRenderer r = g.GetComponent<SpriteRenderer>();
        r.sortingOrder = -1;
        g.transform.position += new Vector3(x - r.bounds.center.x, y - r.bounds.min.y, 0);
    }

    static void Lift(float x, float height, PressureButton a, PressureButton b, float y = 0)
    {
        GameObject g = Body("asansor", x, y, 2, 0.3f);
        Visual(g.transform, platL, WorldObject.World.Isik, x, y, 2, 0.3f, 2);
        Visual(g.transform, platS, WorldObject.World.Golge, x, y, 2, 0.3f, 2);
        g.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        Lift l = g.AddComponent<Lift>();
        l.buttons = new[] { a, b };
        l.height = height;
    }

    static GameObject Platform(WorldObject.World world, float x, float top)
    {
        GameObject g = new GameObject("platform_" + world);
        g.AddComponent<SpriteRenderer>().sprite = world == WorldObject.World.Isik ? platL : platS;
        g.GetComponent<SpriteRenderer>().sortingOrder = 2;
        Fit(g, x, top - 0.3f, 1.9f, 0.3f);
        g.transform.SetParent(root, true);
        g.AddComponent<BoxCollider2D>();
        g.AddComponent<WorldObject>().world = world;
        return g;
    }

    static void Fixed(WorldObject.World world, float x, float top)
    {
        Platform(world, x, top);
    }

    static void Step(WorldObject.World world, float x, float top)
    {
        WorldObject w = Platform(world, x, top).GetComponent<WorldObject>();
        w.flippable = true;
        w.lightSprite = platL;
        w.shadowSprite = platS;
        w.hiddenAlpha = 0.08f;
    }
}
