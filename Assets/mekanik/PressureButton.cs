using System.Collections.Generic;
using UnityEngine;

public class PressureButton : MonoBehaviour
{
    readonly HashSet<Collider2D> objects = new HashSet<Collider2D>();

    public bool IsPressed => objects.Count > 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Sadece hareket edebilen şeyler (karakterler, kutu) basabilir
        if (other.attachedRigidbody != null &&
            other.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
            objects.Add(other);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        objects.Remove(other);
    }
}
