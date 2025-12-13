using UnityEngine;

namespace UI
{
    public class Screens : MonoBehaviour
    {
        public static Screens Instance;
        
        public FadeScreen FadeScreen;
        public MenuScreen MenuScreen;
        
        private void Awake()
        {
            Instance = this;
        }
    }
}