using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    public event Action<Enemy> Expired;

    private WaitForSeconds _waitForSeconds = new WaitForSeconds(2f);

    private Vector3 _direction;

    private void OnEnable()
    {
        StartCoroutine(ExpiredRoutine());
    }

    private void Update()
    {
        transform.position += _direction * _speed * Time.deltaTime;
    }

    private IEnumerator ExpiredRoutine()
    {
        yield return _waitForSeconds;
        Expired?.Invoke(this);
    }

    public void SetDirection(Vector3 direction) => _direction = direction;
}
