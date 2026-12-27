using UnityEngine;
using UnityEngine.SceneManagement;

// Geçici test scripti: sorun bulununca sil.
public class Teshis : MonoBehaviour
{
    string lastKey = "yok";

    void Update()
    {
        foreach (KeyCode k in new[] { KeyCode.A, KeyCode.D, KeyCode.Q, KeyCode.E, KeyCode.Space })
            if (Input.GetKeyDown(k)) lastKey = k.ToString();
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        string info = "Sahne: " + SceneManager.GetActiveScene().name
            + "\nTime Scale: " + Time.timeScale
            + "\nKare: " + Time.frameCount
            + "\nSon tus: " + lastKey
            + "\nSwitcher sayisi: " + FindObjectsByType<CharacterSwitcher>(FindObjectsSortMode.None).Length;

        foreach (PlayerController p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            info += "\n" + p.name + " aktif: " + p.IsActive
                  + " | kisit: " + p.GetComponent<Rigidbody2D>().constraints
                  + " | script acik: " + p.enabled;

        GUI.Label(new Rect(10, 10, 1000, 500), info);
    }
}
