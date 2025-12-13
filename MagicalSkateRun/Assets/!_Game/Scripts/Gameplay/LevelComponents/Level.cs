using System;
using Gameplay.LevelComponents;
using UnityEngine;

namespace Gameplay
{
    public class Level : MonoBehaviour
    {
        [SerializeField] private LevelTimer _levelTimer;
        [SerializeField] private GroundMover _groundMover;
        [SerializeField] private GroundSpawner _groundSpawner;
        [SerializeField] private ObstacleSpawner _obstacleSpawner;
        
        private GroundPartWithPortal _portalGP;

        public event Action ReachedEndLevelSection;
        public event Action PortalEntered;
        
        public void StartLevel()
        {
            _levelTimer.StartTimer();
            _groundMover.Enable();
            _obstacleSpawner.StartSpawning();
            _groundSpawner.StartSpawn();
            
            _levelTimer.TimerExpired += SpawnPortal;
        }

        public void Clear()
        {
            _groundSpawner.Clear();
        }

        public void SetStartGround(Transform startTransform)
        {
            _groundSpawner.SpawnGround(startTransform);
        }

        private void SpawnPortal()
        {
            _levelTimer.TimerExpired -= SpawnPortal;
            
            _obstacleSpawner.StopSpawning();
            _groundSpawner.StopSpawn();
            _portalGP = _groundSpawner.SpawnPortal();
            _portalGP.EnteredPortalArea += EndLevel;
            _portalGP.EnteredPortal += EnableNextLevel;
        }

        private void EndLevel()
        {
            _portalGP.EnteredPortalArea -= EndLevel;
            _groundMover.Disable();
            ReachedEndLevelSection?.Invoke();
        }

        private void EnableNextLevel()
        {
            _portalGP.EnteredPortal -= EnableNextLevel;
            PortalEntered?.Invoke();
        }
    }
}