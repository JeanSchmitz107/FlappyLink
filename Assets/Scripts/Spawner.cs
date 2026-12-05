using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject ObjectToSpawn;
    //public GameObject ObjectToSpawnDown;

    //[SerializeField] private float objectInterval = 1f;

    [SerializeField] private float minPositionY = 1f;
    [SerializeField] private float maxPositionY = 2f;
    [SerializeField] private float minTimeRandom = 1f;
    [SerializeField] private float maxTimeRandom = 2f;
    [SerializeField] private float spawnInterval = 2f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            Spawn();
            timer = 0f;
            spawnInterval = Random.Range(minTimeRandom, maxTimeRandom);
        }
    }

    public void Spawn()
    {
        // [Up Object]

        GameObject newObject = Instantiate(ObjectToSpawn, transform.position, Quaternion.identity);
        Vector3 newPosition = newObject.transform.position;

        float newY = Random.Range(minPositionY, maxPositionY);
        newPosition.y = newY;
        newObject.transform.position = newPosition;


        //// [Down Object]

        //GameObject newObjectDown = Instantiate(ObjectToSpawnDown, transform.position, Quaternion.identity);
        //Vector3 newPositionDown = newObjectDown.transform.position;

        //float newYDown = Random.Range(minPositionY, maxPositionY);
        //newPositionDown.y = newYDown;
        //newObjectDown.transform.position = newPositionDown;
    }
}
