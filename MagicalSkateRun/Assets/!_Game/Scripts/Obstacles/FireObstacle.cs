using UnityEngine;

public class FireObstacle : DestructibleObstacle
{
    [SerializeField] private SpriteRenderer _visual;

    public override void Hide()
    {
        _visual.enabled = false;
    }
}