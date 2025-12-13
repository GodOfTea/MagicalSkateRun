using System;
using UnityEngine;

namespace Gameplay
{
    public class LevelTimer : MonoBehaviour
    {
        [SerializeField] private float _timeOnLevel = 180f;
        
        private float _currentTime;
        private bool _isRunning;

        public event Action TimerExpired;
        
        public float CurrentTime => _currentTime;
        public bool IsRunning => _isRunning;

        private void Update()
        {
            if (!_isRunning) 
                return;

            _currentTime += Time.deltaTime;
            if (_currentTime >= _timeOnLevel)
            {
                StopTimer();
                TimerExpired?.Invoke();
            }
        }

        public void StartTimer()
        {
            _isRunning = true;
            ResetTimer();
        }

        public void PauseTimer()
        {
            _isRunning = false;
        }

        public void ResumeTimer()
        {
            _isRunning = true;
        }

        public void StopTimer()
        {
            _isRunning = false;
            ResetTimer();
        }

        private void ResetTimer()
        {
            _currentTime = 0f;
        }

        public string GetFormattedTime()
        {
            int minutes = Mathf.FloorToInt(_currentTime / 60f);
            int seconds = Mathf.FloorToInt(_currentTime % 60f);
            return $"{minutes:00}:{seconds:00}";
        }
    }
}