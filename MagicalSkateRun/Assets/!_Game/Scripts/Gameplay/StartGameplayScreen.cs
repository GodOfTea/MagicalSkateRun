using Gameplay.LevelComponents;
using UnityEngine;

namespace Gameplay
{
    public class StartGameplayScreen : MonoBehaviour
    {
        [SerializeField] private GroundPart _startGroundPart;

        public GroundPart StartGroundPart => _startGroundPart;
    }
}