using __Game.Scripts.UI;
using Magic.Water;
using UnityEngine;

namespace __Game.Scripts.Magic
{
    public class MagicController : MonoBehaviour
    {
        [SerializeField] private InputHandler _inputHandler;
        [SerializeField] private MagicPanel _magicPanel;
        
        [SerializeField] private AirMagic _airMagic;
        [SerializeField] private WaterMagic _waterMagic;
        [SerializeField] private FireMagic _fireMagic;
        [SerializeField] private EarthMagic _earthMagic;
        
        private MagicState _magicState;
        
        public void SetInput(InputHandler inputHandler)
        {
            _inputHandler = inputHandler;
            _inputHandler.FireMagicPerformed += OnFireMagic;
            _inputHandler.AirMagicPerformed += OnAirMagic;
            _inputHandler.EarthMagicPerformed += OnEarthMagic;
            _inputHandler.WaterMagicPerformed += OnWaterMagic;
        }

        private void Start()
        {
            _airMagic.Init();
            _waterMagic.Init();
            _fireMagic.Init();
            _earthMagic.Init();
        }

        private void OnEnable()
        {
            _magicState = MagicState.Free;
            _fireMagic.MagicStateChanged += ChangeMagicState;
            _airMagic.MagicStateChanged += ChangeMagicState;
            _earthMagic.MagicStateChanged += ChangeMagicState;
            _waterMagic.MagicStateChanged += ChangeMagicState;
            
            _fireMagic.MagicUsed += OnSomeMagicUsed;
            _airMagic.MagicUsed += OnSomeMagicUsed;
            _earthMagic.MagicUsed += OnSomeMagicUsed;
            _waterMagic.MagicUsed += OnSomeMagicUsed;
        }

        private void OnFireMagic()
        {
            if (_magicState == MagicState.Busy)
                return;
            
            _fireMagic.Perform();
        }

        private void OnAirMagic()
        {
            if (_magicState == MagicState.Busy)
                return;
            
            _airMagic.Perform();
        }

        private void OnEarthMagic()
        {
            if (_magicState == MagicState.Busy)
                return;
            
            _earthMagic.Perform();
        }

        private void OnWaterMagic()
        {
            if (_magicState == MagicState.Busy)
                return;
            
            _waterMagic.Perform();
        }

        private void ChangeMagicState(MagicState magicState)
        {
            _magicState = magicState;
        }

        private void OnSomeMagicUsed(MagicType magicType, float time)
        {
            _magicPanel.RefreshPanel(magicType, time);
        }
    }
}