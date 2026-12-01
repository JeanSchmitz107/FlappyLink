using UnityEngine;

public class BackgroundSpawner : MonoBehaviour
{
    public GameObject ObjectToSpawn;
    [SerializeField] private float spawnIntervalInitial = 5f;
    [SerializeField] private float spawnInterval = 5f;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnIntervalInitial)
        {
            Spawn();
            timer = 0f;
            spawnIntervalInitial = spawnInterval;
        }
    }

    public void Spawn()
    {
        GameObject newObject = Instantiate(ObjectToSpawn, transform.position, Quaternion.identity);
    }
}
