using System;
using UnityEngine;

namespace __Game.Scripts.Obstacles
{
    public class ObstacleSpawnHandler : MonoBehaviour
    {
        public ObstacleEnter obstacleEnter;
        public ObstacleExit obstacleExit;
        
        public event Action ObstacleEntered;
        public event Action<Obstacle> ObstacleExited;
        
        private void OnEnable()
        {
            obstacleEnter.Triggered += HandleObstacleEntered;
            obstacleExit.Triggered += HandleObstacleExited;
        }

        private void OnDisable()
        {
            obstacleEnter.Triggered -= HandleObstacleEntered;
            obstacleExit.Triggered -= HandleObstacleExited;
        }

        private void HandleObstacleEntered()
        {
            ObstacleEntered?.Invoke();
        }

        private void HandleObstacleExited(Obstacle obstacle)
        {
            ObstacleExited?.Invoke(obstacle);
        }
    }
}