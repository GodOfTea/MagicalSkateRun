using System;
using UnityEngine;

public class GroundSpawnPoint : MonoBehaviour
{
    public event Action<Transform> OnGroundSpawn;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("GroundSpawnPoint triggered by " + other.name);
        if (other.TryGetComponent(out GroundCollisionHandler groundCollision))
        {
            OnGroundSpawn?.Invoke(groundCollision.groundPart.SpawnPoint);
        }
    }
}
