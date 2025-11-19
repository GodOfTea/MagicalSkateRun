using UnityEngine;

public class GroundSpawner : MonoBehaviour
{
    public Transform StartPoint;
    public Transform Parent;
    public GroundPart groundPartPrefab;
    public GroundSpawnPoint GroundSpawnPoint;

    private void Awake()
    {
        SpawnGround(StartPoint);
    }

    private void OnEnable()
    {
        GroundSpawnPoint.OnGroundSpawn += SpawnGround;
    }
    
    private void OnDisable()
    {
        GroundSpawnPoint.OnGroundSpawn -= SpawnGround;
    }

    private void SpawnGround(Transform spawnPoint)
    {
        Vector2 position = spawnPoint.position;
        GroundPart newGroundPart = Instantiate(groundPartPrefab, Parent);
        newGroundPart.transform.position = position;
    }
}