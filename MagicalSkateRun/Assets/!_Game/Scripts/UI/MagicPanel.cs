using System.Linq;
using __Game.Scripts.Magic;
using UnityEngine;

namespace __Game.Scripts.UI
{
    public class MagicPanel : MonoBehaviour
    {
        [SerializeField] private MagicElementView[] _magicPanels;
        
        public void RefreshPanel(MagicType magicType, float time)
        {
            _magicPanels.FirstOrDefault(o => o.MagicType == magicType)?.Restart(time);
        }
    }
}