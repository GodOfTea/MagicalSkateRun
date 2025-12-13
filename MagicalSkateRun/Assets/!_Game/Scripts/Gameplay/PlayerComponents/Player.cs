using System;
using __Game.Scripts.Gameplay;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Transform _defaultPlayerPoint;
    
    private Rigidbody2D rb;
    private bool _inPortalArea;

    public event Action EnteredPortalArea;
    public event Action ExitedPortalArea;
    
    public Rigidbody2D Rb => rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }
    
    public void TakeDamage()
    {
        Debug.Log("Player took damage!");
    }

    public void MovePlayerToPortal()
    {
        _inPortalArea = true;
    }

    public void ResetPlayer()
    {
        _inPortalArea = false;
        transform.position = _defaultPlayerPoint.position;
    }
    
    public void StartMove()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

    private void Update()
    {
        if (_inPortalArea == false)
            return;
        
        transform.position += Vector3.right * (GameSpeed.GS.WorldSpeed * Time.deltaTime);
    }
}