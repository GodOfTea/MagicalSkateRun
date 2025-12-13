using __Game.Scripts.Obstacles;
using DG.Tweening;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField] private float _chanceModifier;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _movePartParent;
    [SerializeField] private ObstacleSpawnHandler _obstacleSpawnHandler;
    [Header("Randomization Settings")]
    [SerializeField] private Vector2 _randomDelay;
    [Header("Data")]
    [SerializeField] private ObstacleData[] _obstacles;

    private bool _isSpawning;

    public void StartSpawning()
    {
        foreach (ObstacleData obstacle in _obstacles)
            obstacle.ResetChanceModifier();

        _obstacleSpawnHandler.ObstacleEntered += SpawnObstacle;
        _obstacleSpawnHandler.ObstacleExited += DestroyObstacle;
        _isSpawning = true;
        SpawnObstacle();
    }

    public void StopSpawning()
    {
        _obstacleSpawnHandler.ObstacleEntered -= SpawnObstacle;
        _obstacleSpawnHandler.ObstacleExited -= DestroyObstacle;
        _isSpawning = false;
    }

    private void SpawnObstacle()
    {
        if (_isSpawning == false)
            return;
        
        var selectedObstacle = SelectRandomObstacle();
        float randomDelay = Random.Range(_randomDelay.x, _randomDelay.y);

        DOVirtual.DelayedCall(randomDelay, () =>
        {
            var spawnedObstacle = Instantiate(selectedObstacle.ObstaclePrefab, _movePartParent, true);
            spawnedObstacle.transform.position += _spawnPoint.position;
            ChangeChances(selectedObstacle);

            Debug.Log(selectedObstacle.Name + " spawned.");
        });
    }

    private ObstacleData SelectRandomObstacle()
    {
        ObstacleData selectedObstacle = null;
        float totalChance = 0f;
        foreach (var obstacle in _obstacles)
            totalChance += obstacle.SpawnChance;
        
        float randomValue = Random.Range(0f, totalChance);
        float currentChance = 0f;

        foreach (var obstacle in _obstacles)
        {
            currentChance += obstacle.SpawnChance;
            if (randomValue <= currentChance)
            {
                selectedObstacle = obstacle;
                break;
            }
        }

        return selectedObstacle;
    }

    private void DestroyObstacle(Obstacle obstacle)
    {
        obstacle.Remove();
    }

    private void ChangeChances(ObstacleData chosenObstacle)
    {
        foreach (var obstacle in _obstacles)
        {
            if (obstacle == chosenObstacle)
                obstacle.ResetChanceModifier();
            else
                obstacle.IncreaseChanceModifier(_chanceModifier);
        }
    }
}