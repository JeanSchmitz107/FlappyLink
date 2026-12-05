using UnityEngine;

public class DetectedTrigerScore : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("TRIGGER avec : " + collision.name);
    }
}
