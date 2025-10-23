using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FallingStone : MonoBehaviour
{
    [SerializeField] private float _fallHeight = 10f;
    [SerializeField] private float _rollForce = 5f;

    private Rigidbody _rb;
    private StonePool _pool;
    private Vector3 _initialPosition;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _initialPosition = transform.position;
    }

    public void Initialize(StonePool pool)
    {
        _pool = pool;
        ResetStone();
    }

    public void DropStone(Vector3 hillTopPosition)
    {
        transform.position = hillTopPosition + Vector3.up * _fallHeight;
        _rb.velocity = Vector3.zero;
        _rb.AddForce(Vector3.down * _rollForce, ForceMode.Impulse);
    }

    private void ResetStone()
    {
        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
        transform.position = _initialPosition;
        transform.rotation = Quaternion.identity;
    }
}
