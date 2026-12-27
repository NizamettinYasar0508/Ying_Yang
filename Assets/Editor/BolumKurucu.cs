using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Assets/Editor klasörüne koy. Menü: YinYang > Bolum Kur
public static class BolumKurucu
{
    static Transform root;
    static GameObject ground, doorT, buttonT, boxT, flipT, shrine, grave;

    static GameObject Find(string prefix) =>
        EditorSceneManager.GetActiveScene().GetRootGameObjects()
            .FirstOrDefault(g => g.name.ToLower().StartsWith(prefix));

    static Sprite Art(string name)
    {
        foreach (string id in AssetDatabase.FindAssets(name + " t:Texture2D"))
        {
            Sprite s = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(id))
                .OfType<Sprite>().FirstOrDefault();
            if (s != null) return s;
        }
        return null;
    }

    [MenuItem("YinYang/Bolum Kur")]
    static void Build()
    {
        string[] names = { "zemin_golge", "butonlu_kapi", "buton_", "tahta_kutu", "golge_kapi", "sunak", "mezar" };
        GameObject[] t = names.Select(Find).ToArray();
        string missing = string.Join(", ", names.Where((n, i) => t[i] == null));
        Sprite light = Art("platform_isik"), shadow = Art("platform_golge");
        Respawn respawn = Object.FindAnyObjectByType<Respawn>();
        CharacterSwitcher sw = Object.FindAnyObjectByType<CharacterSwitcher>();
        if (missing != "" || light == null || shadow == null || respawn == null || sw == null)
        {
            EditorUtility.DisplayDialog("Eksik var",
                "Sahnede eksik obje: " + missing + "\nAyrıca platform_isik, platform_golge, Respawn ve CharacterSwitcher gerekli.", "Tamam");
            return;
        }
        ground = t[0]; doorT = t[1]; buttonT = t[2]; boxT = t[3]; flipT = t[4]; shrine = t[5]; grave = t[6];

        GameObject old = Find("bolum_otomatik");
        if (old != null) Undo.DestroyObjectImmediate(old);
        root = new GameObject("Bolum_Otomatik").transform;
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Bolum Kur");

        // Zemin parçaları (aralar uçurum)
        Ground(-6, 8);    Ground(10.5f, 16); Ground(18.5f, 58);
        Ground(67, 112);

        // 1) Atlama: iki uçurum (yukarıdaki boşluklar)

        // 2) İkili buton: biri basar diğeri geçer, sonra yer değişir
        var a = Button(21); var b = Button(29);
        Door(25, a, b);
        Checkpoint(shrine, 32);

        // 3) Kutuyu butona it
        var box1 = Box(36);
        Door(45, Button(41));

        // 4) Işık ve gölge yolları (58 - 67 arası boşluk)
        Platform(light, World.Isik, 60, 0);    Platform(light, World.Isik, 64, 0);
        Platform(shadow, World.Golge, 61, 1);  Platform(shadow, World.Golge, 64.5f, 1);
        Checkpoint(grave, 70);

        // 5) Taraf değiştiren kapı
        Flip(77, false);

        // 6) Final: kutu + buton kapısı, ardından ışık kapısı
        var box2 = Box(85);
        Door(95, Button(90));
        Flip(101, true);
        Checkpoint(shrine, 108);

        foreach (GameObject g in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            if (g.name.StartsWith("zemin_") || t.Skip(1).Contains(g))
            { Undo.RecordObject(g, "Bolum Kur"); g.SetActive(false); }

        Undo.RecordObject(respawn, "Bolum Kur");
        respawn.boxes = new[] { box1, box2 };
        respawn.deathY = -8;
        EditorUtility.SetDirty(respawn);

        Undo.RecordObject(sw.yang.transform, "Bolum Kur");
        Undo.RecordObject(sw.yin.transform, "Bolum Kur");
        sw.yang.transform.position = new Vector3(-2, 1.5f, 0);
        sw.yin.transform.position = new Vector3(0, 1.5f, 0);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    enum World { Isik, Golge }

    static GameObject Copy(GameObject template)
    {
        GameObject g = Object.Instantiate(template, root);
        g.name = template.name;
        g.SetActive(true);
        return g;
    }

    // Objeyi alt-orta noktası (x, y) olacak şekilde, istenen boyutta yerleştirir
    static void Place(GameObject g, float x, float y, float width, float height)
    {
        SpriteRenderer r = g.GetComponent<SpriteRenderer>();
        Vector3 s = g.transform.localScale;
        s.x *= width / r.bounds.size.x;
        s.y *= height / r.bounds.size.y;
        g.transform.localScale = s;
        g.transform.position += new Vector3(x - r.bounds.center.x, y - r.bounds.min.y, 0);
    }

    static void Ground(float from, float to)
    {
        GameObject g = Copy(ground);
        foreach (var w in g.GetComponents<WorldObject>()) Object.DestroyImmediate(w);
        if (g.GetComponent<Collider2D>() == null) g.AddComponent<BoxCollider2D>();
        Place(g, (from + to) / 2, -3, to - from, 3);
    }

    static PressureButton Button(float x)
    {
        GameObject g = Copy(buttonT);
        Place(g, x, 0, 1.4f, 0.5f);
        return g.GetComponent<PressureButton>();
    }

    static void Door(float x, params PressureButton[] buttons)
    {
        GameObject g = Copy(doorT);
        Place(g, x, 0, 1, 5);
        g.GetComponent<Door>().buttons = buttons;
    }

    static void Flip(float x, bool isLight)
    {
        GameObject g = Copy(flipT);
        FlipDoor f = g.GetComponent<FlipDoor>();
        f.isLight = isLight;
        g.GetComponent<SpriteRenderer>().sprite = isLight ? f.lightSprite : f.shadowSprite;
        Place(g, x, 0, 1, 5);
    }

    static Rigidbody2D Box(float x)
    {
        GameObject g = Copy(boxT);
        Place(g, x, 0, 1, 1);
        return g.GetComponent<Rigidbody2D>();
    }

    static void Checkpoint(GameObject template, float x)
    {
        GameObject g = Copy(template);
        g.transform.position += new Vector3(x - g.GetComponent<SpriteRenderer>().bounds.center.x,
                                            -g.GetComponent<SpriteRenderer>().bounds.min.y, 0);
    }

    static void Platform(Sprite sprite, World world, float x, float top)
    {
        GameObject g = new GameObject("platform_" + world);
        g.transform.SetParent(root);
        g.AddComponent<SpriteRenderer>().sprite = sprite;
        g.AddComponent<BoxCollider2D>();
        g.AddComponent<WorldObject>().world = (WorldObject.World)(int)world;
        Place(g, x, top - 0.4f, 1.8f, 0.4f);
    }
}
