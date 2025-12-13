using System;
using UnityEngine;

[Serializable]
public class ObstacleData
{
    public string Name;
    public Obstacle ObstaclePrefab;
    [SerializeField, Range(0f,1f)] private float _spawnChance;
    
    public float SpawnChance => _actualChance;
    
    private float _actualChance;
    
    public void ResetChanceModifier()
    {
        _actualChance = _spawnChance;
    }
    
    public void IncreaseChanceModifier(float amount)
    {
        _actualChance += amount;
    }
}