using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstacles;
    [SerializeField] private Transform superHighPos;
    [SerializeField] private Transform highPos;
    [SerializeField] private Transform lowPos;
    private float timer = 0;
    [SerializeField] private float spawnRate = 2f;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnObstacles();
            timer = 0;
        }
    }
    private void SpawnObstacles()
    {
        // Bảo đảm có đủ ít nhất 3 prefab
        if (obstacles == null || obstacles.Length < 3)
        {
            Debug.LogWarning("Cần ít nhất 3 obstacle prefabs (0,1,2).");
            return;
        }

        // Chọn ngẫu nhiên một trong ba vị trí: 0 = low, 1 = high, 2 = superHigh
        int posChoice = Random.Range(0, 3);

        Transform spawnPoint;
        int indexToSpawn;

        switch (posChoice)
        {
            case 0: // lowPos
                spawnPoint = lowPos;
                indexToSpawn = Random.Range(0, 3); // 0,1,2
                break;

            case 1: // highPos
                spawnPoint = highPos;
                indexToSpawn = 2;
                break;

            case 2: // superHighPos
                spawnPoint = superHighPos;
                indexToSpawn = 2;
                break;

            default:
                return;
        }

        // Tạo obstacle tại vị trí đã chọn
        Instantiate(obstacles[indexToSpawn], spawnPoint.position, Quaternion.identity);
    }

}
