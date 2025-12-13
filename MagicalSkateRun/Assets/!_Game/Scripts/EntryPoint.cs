using __Game.Scripts.Magic;
using UI;
using UnityEngine;

namespace __Game.Scripts
{
    public class EntryPoint : MonoBehaviour
    {
        public InputHandler InputHandler;
        public Player Player;
        public MagicController MagicController;
        
        private void Awake()
        {
            InputHandler.Enable();
            MagicController.SetInput(InputHandler);
        }
    }
}