using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class AnaMenu : MonoBehaviour
{
    const float CizimBoyutu = 2000f;
    const string SesAnahtari = "ses";

    [Tooltip("Oyna butonunun açacağı sahnenin adı")]
    [SerializeField] string oyunSahnesi = "Bolum_yedek_2712";

    VisualElement ekran, sahne, menuPaneli, sesPaneli, ayarlarPaneli;

    void OnEnable()
    {
        VisualElement kok = GetComponent<UIDocument>().rootVisualElement;
        ekran = kok.Q<VisualElement>("ekran");
        sahne = kok.Q<VisualElement>("sahne");
        menuPaneli = kok.Q<VisualElement>("menu-paneli");
        sesPaneli = kok.Q<VisualElement>("ses-paneli");
        ayarlarPaneli = kok.Q<VisualElement>("ayarlar-paneli");

        kok.Q<Button>("oyna").clicked += Oyna;
        kok.Q<Button>("ses").clicked += () => PanelGoster(sesPaneli);
        kok.Q<Button>("ayarlar").clicked += () => PanelGoster(ayarlarPaneli);
        kok.Q<Button>("ses-geri").clicked += AnaMenuPaneli;
        kok.Q<Button>("ayarlar-geri").clicked += AnaMenuPaneli;
        kok.Q<Button>("tam-ekran").clicked += TamEkran;
        kok.Q<Button>("sifirla").clicked += Sifirla;

        // Ses ayarı: hem Unity'nin genel sesi hem de kaydedilen değer.
        Slider ses = kok.Q<Slider>("ses-ayari");
        float kayitliSes = PlayerPrefs.GetFloat(SesAnahtari, 1f);
        AudioListener.volume = kayitliSes;
        ses.SetValueWithoutNotify(kayitliSes);
        ses.RegisterValueChangedCallback(e =>
        {
            AudioListener.volume = e.newValue;
            PlayerPrefs.SetFloat(SesAnahtari, e.newValue);
        });

        // Tam ekran butonunun yazısı mevcut duruma göre gelsin.
        TamEkranYazisiniGuncelle(kok.Q<Button>("tam-ekran"));

        ekran.RegisterCallback<GeometryChangedEvent>(_ => Olcekle());
        AnaMenuPaneli();
    }

    // Çizim ekranı her oranda doldurur; butonlar çerçeveyle birlikte ölçeklenir.
    void Olcekle()
    {
        float oran = Mathf.Max(ekran.layout.width, ekran.layout.height) / CizimBoyutu;
        if (oran > 0f)
            sahne.style.scale = new Scale(new Vector3(oran, oran, 1f));
    }

    void AnaMenuPaneli() => PanelGoster(menuPaneli);

    void PanelGoster(VisualElement acilacak)
    {
        menuPaneli.EnableInClassList("gizli", acilacak != menuPaneli);
        sesPaneli.EnableInClassList("gizli", acilacak != sesPaneli);
        ayarlarPaneli.EnableInClassList("gizli", acilacak != ayarlarPaneli);
    }

    void TamEkran()
    {
        bool tam = !Screen.fullScreen;
        Screen.fullScreen = tam;
        PlayerPrefs.SetInt("tamEkran", tam ? 1 : 0);
        TamEkranYazisiniGuncelle(ekran.Q<Button>("tam-ekran"));
    }

    void TamEkranYazisiniGuncelle(Button buton)
    {
        if (buton != null)
            buton.text = Screen.fullScreen ? "pencere" : "tam ekran";
    }

    void Sifirla()
    {
        PlayerPrefs.DeleteAll();
        AudioListener.volume = 1f;
        var ses = ekran.Q<Slider>("ses-ayari");
        if (ses != null) ses.SetValueWithoutNotify(1f);
        Screen.fullScreen = false;
        TamEkranYazisiniGuncelle(ekran.Q<Button>("tam-ekran"));
        PlayerPrefs.Save();
    }

    void Oyna()
    {
        if (Application.CanStreamedLevelBeLoaded(oyunSahnesi))
            SceneManager.LoadScene(oyunSahnesi);
        else
            Debug.LogError($"'{oyunSahnesi}' sahnesi bulunamadı. AnaMenu nesnesindeki Oyun Sahnesi alanına sahnenin adını yaz ve sahneyi Build Settings listesine ekle.");
    }
}
