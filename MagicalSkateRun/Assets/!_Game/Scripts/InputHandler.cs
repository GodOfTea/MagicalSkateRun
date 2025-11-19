using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace __Game.Scripts
{
    public class InputHandler : MonoBehaviour
    {
        private InputSystem_Actions inputActions;
        
        public event Action JumpPerformed;
        public event Action FireMagicPerformed;
        public event Action AirMagicPerformed;
        public event Action EarthMagicPerformed;
        public event Action WaterMagicPerformed;
        
        public void Enable()
        {
            inputActions = new InputSystem_Actions();
            
            inputActions.Player.Enable();
            inputActions.Player.Jump.performed += OnJump;
            inputActions.Player.FireMagic.performed += OnFireMagic;
            inputActions.Player.AirMagic.performed += OnAirMagic;
            inputActions.Player.EarthMagic.performed += OnEarthMagic;
            inputActions.Player.WaterMagic.performed += OnWaterMagic;
        }

        public void Disable()
        {
            inputActions.Player.Jump.performed += OnJump;
            inputActions.Player.FireMagic.performed += OnFireMagic;
            inputActions.Player.AirMagic.performed += OnAirMagic;
            inputActions.Player.EarthMagic.performed += OnEarthMagic;
            inputActions.Player.WaterMagic.performed += OnWaterMagic;
            inputActions.Player.Disable();
        }

        private void OnJump(InputAction.CallbackContext obj)
        {
            JumpPerformed?.Invoke();
        }

        private void OnFireMagic(InputAction.CallbackContext obj)
        {
            FireMagicPerformed?.Invoke();
        }

        private void OnAirMagic(InputAction.CallbackContext obj)
        {
            AirMagicPerformed?.Invoke();
        }

        private void OnEarthMagic(InputAction.CallbackContext obj)
        {
            EarthMagicPerformed?.Invoke();
        }

        private void OnWaterMagic(InputAction.CallbackContext obj)
        {
            WaterMagicPerformed?.Invoke();
        }
    }
}