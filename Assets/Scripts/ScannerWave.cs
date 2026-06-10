using UnityEngine;
using UnityEngine.InputSystem;


public class ScannerWave : MonoBehaviour
{
    public float speed = 15f;
    public float maxSize = 25f;

    void Update()
    {
        transform.localScale +=
            Vector3.one * speed * Time.deltaTime;

        if (transform.localScale.x > maxSize)
            Destroy(gameObject);
    }
}