using UnityEngine;

public class CharacterSwitcher : MonoBehaviour
{
    public PlayerController yang;   // Işık
    public PlayerController yin;    // Gölge
    public Transform cam;
    public float cameraSpeed = 5f;

    PlayerController current;

    public bool IsYang => current != yin;

    void Start()
    {
        current = yang;
        yang.SetActive(true);
        yin.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            current.SetActive(false);
            current = current == yang ? yin : yang;
            current.SetActive(true);
        }
    }

    void LateUpdate()
    {
        Vector3 target = current.transform.position;
        target.z = cam.position.z;
        cam.position = Vector3.Lerp(cam.position, target, cameraSpeed * Time.deltaTime);
    }
}
