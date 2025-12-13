using System;
using PortalComponents;
using UnityEngine;

namespace Gameplay.LevelComponents
{
    public class GroundPartWithPortal : GroundPart
    {
        [SerializeField] private Portal _portal;

        public event Action EnteredPortalArea;
        public event Action EnteredPortal;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Player player))
            {
                EnteredPortalArea?.Invoke();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent(out Player player))
            {
                EnteredPortal?.Invoke();   
            }
        }
    }
}