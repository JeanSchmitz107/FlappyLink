using UnityEngine;

public class PillarMouvement : MonoBehaviour
{
    [SerializeField] private float speed = 40f;

    void FixedUpdate()
    {
        Vector3 positionPillar = transform.position;
        positionPillar.x -= (Time.fixedDeltaTime * speed);
        transform.position = positionPillar;
    }
}
