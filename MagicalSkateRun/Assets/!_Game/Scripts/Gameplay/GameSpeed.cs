using UnityEngine;

namespace __Game.Scripts.Gameplay
{
    public class GameSpeed : MonoBehaviour
    {
        public static GameSpeed GS;
        
        public float WorldSpeed;
        public float MoveModifier = 1f;
        [Space]
        [SerializeField] private float _startGameSpeed = 5f;
        [SerializeField] private float _increaseRate;
        
        private bool _isIncreasing = true;
        
        public void Awake()
        {
            GS = this;
            ResetWorldSpeed();
            PauseIncrease();
        }
        
        private void Update()
        {
            if (_isIncreasing == false)
                return;
            
            WorldSpeed += _increaseRate * Time.deltaTime;
        }

        public void ResetWorldSpeed()
        {
            WorldSpeed = _startGameSpeed;
        }
        
        public void PauseIncrease()
        {
            _isIncreasing = false;
        }

        public void ResumeIncrease()
        {
            _isIncreasing = true;
        }
        
        public void ReduceWorldSpeed()
        {
            WorldSpeed -= (WorldSpeed - _startGameSpeed)/2;
        }
    }
}