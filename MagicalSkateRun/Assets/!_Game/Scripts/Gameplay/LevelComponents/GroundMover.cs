using __Game.Scripts.Gameplay;
using UnityEngine;

namespace Gameplay.LevelComponents
{
    public class GroundMover : MonoBehaviour
    {
        public Transform GroundMovePart;

        private bool _isMoving = false;

        public void Disable() => 
            _isMoving = false;
        public void Enable() => 
            _isMoving = true;
        
        private void Update()
        {
            Move();
        }

        private void Move()
        {
            if (_isMoving == false)
                return;
        
            GroundMovePart.position += Vector3.left * (GameSpeed.GS.WorldSpeed * Time.deltaTime * GameSpeed.GS.MoveModifier);
        }
    }
}