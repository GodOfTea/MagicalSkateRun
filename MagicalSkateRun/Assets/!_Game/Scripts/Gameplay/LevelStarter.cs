using UnityEngine;

namespace Gameplay
{
    public class LevelStarter : MonoBehaviour
    {
        [SerializeField] private Transform _startScreenPoint;

        private Player _player;
        private Level _level;

        public void Init(Player player)
        {
            _player = player;
        }
        
        public void SetLevel(Level level)
        {
            _level = level;
            _level.SetStartGround(_startScreenPoint);
        }

        public void Play()
        {
            _level.StartLevel();
            _player.StartMove();
        }
    }
}