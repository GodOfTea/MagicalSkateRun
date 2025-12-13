using System;
using System.Collections;
using UnityEngine;

namespace __Game.Scripts.Magic
{
    public abstract class BaseMagic : MonoBehaviour
    {
        [SerializeField] private MagicType _magicType;
        [SerializeField] protected float _cooldownTime;
        
        protected bool _canUse = true;
        
        public event Action<MagicState> MagicStateChanged;
        public event Action<MagicType, float> MagicUsed;

        public MagicType MagicType => _magicType;
        
        public virtual void Init() {}
        
        public virtual void Perform()
        {
            if (_canUse == false)
            {
                return;
            }
        }

        protected virtual void SetOnCooldown()
        {
            _canUse = false;
            MagicStateChanged?.Invoke(MagicState.Busy);
            MagicUsed?.Invoke(_magicType, _cooldownTime);
            StartCoroutine(Cooldown());
        }
        
        private IEnumerator Cooldown()
        {
            yield return new WaitForSeconds(_cooldownTime);
            _canUse = true;
            MagicStateChanged?.Invoke(MagicState.Free);
        }
    }
}