using UnityEngine;

namespace __Game.Scripts.Magic
{
    public class MagicController : MonoBehaviour
    {
        [SerializeField] private InputHandler _inputHandler;
        
        public void SetInput(InputHandler inputHandler)
        {
            _inputHandler = inputHandler;
            _inputHandler.FireMagicPerformed += OnFireMagic;
            _inputHandler.AirMagicPerformed += OnAirMagic;
            _inputHandler.EarthMagicPerformed += OnEarthMagic;
            _inputHandler.WaterMagicPerformed += OnWaterMagic;
        }

        /* TODO: Нажимаем кнопку происходит магия !!!ВЖУХ!!! */
        private void OnFireMagic()
        {
            
        }

        private void OnAirMagic()
        {
            
        }

        private void OnEarthMagic()
        {
            
        }

        private void OnWaterMagic()
        {
            
        }
    }
}