using System.Collections.Generic;
using UnityEngine;

// Sunak veya mezara eklenir (Is Trigger collider ile).
public class Checkpoint : MonoBehaviour
{
    public AudioClip yangVoice;   // boş kalabilir
    public AudioClip yinVoice;    // boş kalabilir

    readonly HashSet<PlayerController> visited = new HashSet<PlayerController>();

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || !visited.Add(player)) return;   // her karakter bir kez

        // Karakter, değdiği andaki yerinde doğar
        FindAnyObjectByType<Respawn>().SetPoint(player, player.transform.position);

        CharacterSwitcher switcher = FindAnyObjectByType<CharacterSwitcher>();
        AudioClip clip = player == switcher.yang ? yangVoice : yinVoice;
        if (clip != null) AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }
}
