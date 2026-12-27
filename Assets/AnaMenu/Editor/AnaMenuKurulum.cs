using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

[InitializeOnLoad]
public static class AnaMenuKurulum
{
    const string Klasor = "Assets/AnaMenu/";
    const string Scenes = "Assets/Scenes/";
    const string MenuSahnesi = Scenes + "AnaMenu.unity";

    // Panelde menü sahnesini seçip Tools > Ana Menü Kur dersen çalışır.
    [MenuItem("Tools/Ana Menü Kur")]
    static void KurMenuden()
    {
        string secili = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (Path.GetExtension(secili) != ".unity")
        {
            EditorUtility.DisplayDialog("Ana Menü", "Önce Project panelinden bir sahne seç.", "Tamam");
            return;
        }
        Kur(secili);
    }

    // Menü sahnesi hiç yoksa dosyalar projeye girince kurulum kendiliğinden çalışır.
    static AnaMenuKurulum()
    {
        EditorApplication.delayCall += () =>
        {
            if (!Application.isBatchMode && !EditorApplication.isPlayingOrWillChangePlaymode && !File.Exists(MenuSahnesi))
                Kur(MenuSahnesi);
        };
    }

    static void Kur(string hedefSahne)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        var uxml = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Klasor + "AnaMenu.uxml");
        var tema = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Klasor + "AnaMenuTema.tss");
        if (uxml == null || tema == null)
        {
            Debug.LogError("AnaMenu dosyaları bulunamadı. AnaMenu klasörü doğrudan Assets içinde olmalı.");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        if (AssetImporter.GetAtPath(Klasor + "arkaplan.png") is TextureImporter resim)
        {
            resim.npotScale = TextureImporterNPOTScale.None;
            resim.mipmapEnabled = false;
            resim.SaveAndReimport();
        }

        const string panelYolu = Klasor + "AnaMenuPanel.asset";
        if (AssetDatabase.LoadAssetAtPath<PanelSettings>(panelYolu) == null)
        {
            var yeni = PanelSettings.CreateInstance<PanelSettings>();
            yeni.themeStyleSheet = tema;
            AssetDatabase.CreateAsset(yeni, panelYolu);
            AssetDatabase.SaveAssets();
        }

        var menu = File.Exists(hedefSahne)
            ? EditorSceneManager.OpenScene(hedefSahne, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        if (Object.FindAnyObjectByType<AnaMenu>() == null)
        {
            var nesne = new GameObject("AnaMenu");
            var belge = nesne.AddComponent<UIDocument>();
            belge.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(panelYolu);
            belge.visualTreeAsset = uxml;
            nesne.AddComponent<AnaMenu>();
            EditorSceneManager.MarkSceneDirty(menu);
        }

        if (!Directory.Exists(Scenes)) Directory.CreateDirectory(Scenes);
        EditorSceneManager.SaveScene(menu, hedefSahne);

        // Menü listede ilk sırada olsun ki oyun menüyle açılsın.
        var liste = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        liste.RemoveAll(s => s.path == hedefSahne);
        liste.Insert(0, new EditorBuildSettingsScene(hedefSahne, true));
        EditorBuildSettings.scenes = liste.ToArray();

        EditorUtility.DisplayDialog("Ana Menü", "Kurulum bitti: " + hedefSahne + "\nCtrl + P ile başlatabilirsin.", "Tamam");
    }
}
