using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// Yin veya Yang sunak_0'a değince final videosu oynar ve oyun biter.
// Elle eklemeye gerek yok: sahne açılınca sunak_0'a kendisi takılır
// (Harita yeniden kurulsa da çalışmaya devam eder).
public class SunakFinal : MonoBehaviour
{
    const string SunakAdi = "sunak_0";
    const string VideoAdi = "final";      // Assets/Resources/final.mp4
    const string MenuSahnesi = "AnaMenu";

    bool basladi, bitti;
    VideoPlayer player;
    RenderTexture ekran;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Kaydol()
    {
        SceneManager.sceneLoaded -= SahneAcildi;
        SceneManager.sceneLoaded += SahneAcildi;
    }

    static void SahneAcildi(Scene sahne, LoadSceneMode mod)
    {
        GameObject sunak = GameObject.Find(SunakAdi);
        if (sunak != null && sunak.GetComponent<SunakFinal>() == null)
            sunak.AddComponent<SunakFinal>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (basladi || other.GetComponent<PlayerController>() == null) return;
        basladi = true;
        OyunuDurdur();
        VideoyuBaslat();
    }

    void OyunuDurdur()
    {
        foreach (var s in FindObjectsByType<CharacterSwitcher>(FindObjectsSortMode.None))
            s.enabled = false;

        foreach (var p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
        {
            p.enabled = false;
            var skill = p.GetComponent<SkillShooter>();
            if (skill != null) skill.enabled = false;
            p.GetComponent<Rigidbody2D>().simulated = false;
        }

        foreach (var a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            a.Stop();
    }

    void VideoyuBaslat()
    {
        VideoClip klip = Resources.Load<VideoClip>(VideoAdi);
        if (klip == null)
        {
            Debug.LogWarning("Final videosu yok: Assets/Resources/" + VideoAdi + ".mp4 ekleyin.");
            bitti = true;
            return;
        }

        ekran = new RenderTexture((int)klip.width, (int)klip.height, 0);
        player = gameObject.AddComponent<VideoPlayer>();
        player.playOnAwake = false;
        // Ses saati takılırsa video siyah kalmasın: oyun saatine göre ilerlet
        player.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
        player.skipOnDrop = false;
        Application.runInBackground = true;
        player.clip = klip;
        player.renderMode = VideoRenderMode.RenderTexture;
        player.targetTexture = ekran;
        player.loopPointReached += v => MenuyeDon();
        player.errorReceived += (v, mesaj) => { Debug.LogError(mesaj); bitti = true; };
        player.prepareCompleted += v => v.Play();
        player.Prepare();
    }

    void MenuyeDon()
    {
        SceneManager.LoadScene(MenuSahnesi);
    }

    void Update()
    {
        // Video yoksa veya açılamadıysa: SON ekranından Enter ile menüye dön
        // Enter video sırasında da menüye geçer (sunumda takılırsa yedek)
        if (basladi && Input.GetKeyDown(KeyCode.Return)) MenuyeDon();
    }

    void OnGUI()
    {
        if (!basladi) return;

        GUI.depth = -1000;
        Rect tam = new Rect(0, 0, Screen.width, Screen.height);
        GUI.color = Color.black;
        GUI.DrawTexture(tam, Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (bitti)
        {
            var stil = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Screen.height / 10 };
            stil.normal.textColor = Color.white;
            GUI.Label(tam, "SON", stil);
        }
        else if (player != null && player.frame > 0)
        {
            GUI.DrawTexture(tam, ekran, ScaleMode.ScaleToFit);
        }
    }

    void OnDestroy()
    {
        if (ekran != null) ekran.Release();
    }
}
