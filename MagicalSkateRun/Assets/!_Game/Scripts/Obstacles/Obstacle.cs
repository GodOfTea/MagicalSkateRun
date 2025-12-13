using __Game.Scripts.Magic;
using UnityEngine;

public abstract class Obstacle : MonoBehaviour
{
    [SerializeField] private MagicType _obstacleType;

    protected Rigidbody2D _rigidbody;
    protected bool _isTriggered;

    public MagicType ObstacleType => _obstacleType;

    private void Start()
    {
        _isTriggered = false;
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player player))
        {
            player.TakeDamage();
            _isTriggered = true;
        }
    }

    public virtual void Hide()
    {
        
    }

    public void Remove()
    {
        Destroy(gameObject);
    }
}