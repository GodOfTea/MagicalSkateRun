using __Game.Scripts.Magic;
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
            Player.SetInput(InputHandler);
            MagicController.SetInput(InputHandler);
        }
    }
}