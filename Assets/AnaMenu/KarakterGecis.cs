using System.Collections.Generic;
using UnityEngine;

// Yin ve Yang arasinda Q ile gecis yapar.
// Sahneye bos bir nesne koy, bu script'i ekle, Yin ve Yang'i listeye surukle.
public class KarakterGecis : MonoBehaviour
{
    [Tooltip("Sirayla gecis yapilacak karakterler")]
    public List<PlayerController> karakterler = new List<PlayerController>();

    [Tooltip("Gecis tusu")]
    public KeyCode gecisTusu = KeyCode.Q;

    [Tooltip("Oyun basinda aktif olacak karakterin sirasi")]
    public int baslangicSirasi = 0;

    int aktif;
    bool ayarlandi;

    void Start()
    {
        AktifYap(baslangicSirasi);
    }

    void Update()
    {
        // Liste panelden sonradan doldurulduysa bir kez daha bagla.
        if (!ayarlandi && karakterler.Count >= 2)
            AktifYap(baslangicSirasi);

        if (karakterler.Count < 2) return;
        if (!Input.GetKeyDown(gecisTusu)) return;
        AktifYap((aktif + 1) % karakterler.Count);
    }

    public void AktifYap(int sira)
    {
        ayarlandi = true;
        aktif = Mathf.Clamp(sira, 0, Mathf.Max(0, karakterler.Count - 1));

        for (int i = 0; i < karakterler.Count; i++)
        {
            if (karakterler[i] == null)
            {
                Debug.LogWarning("Karakterler listesinin " + i + ". satiri bos.");
                continue;
            }
            karakterler[i].SetActive(i == aktif);
        }
    }

    // Play sirasinda bu metodu cagirinca karakterlerin durumunu yazar.
    public void Tani()
    {
        Debug.Log("--- TANI ---");
        for (int i = 0; i < karakterler.Count; i++)
        {
            var k = karakterler[i];
            if (k == null) { Debug.Log(i + ": bos"); continue; }
            var rb = k.GetComponent<Rigidbody2D>();
            Debug.Log(i + ": " + k.name
                + " | aktif=" + k.IsActive
                + " | bilesen=" + k.enabled
                + " | nesne=" + k.gameObject.activeInHierarchy
                + " | rigidbody=" + (rb != null ? rb.bodyType.ToString() : "YOK")
                + " | simulasyon=" + (rb != null ? rb.simulated.ToString() : "-"));
        }
    }
}
