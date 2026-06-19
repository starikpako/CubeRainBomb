using System;
using System.Collections;
using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    [SerializeField] private CubeSpawner _Spawner;
    [SerializeField] private BombPool _pool;

    public event Action Deactivated;
    public BombPool Pool => _pool;

    private void OnEnable()
    {
        _Spawner.Deactivated += OnDeactivated;
    }

    private void OnDisable()
    {
        _Spawner.Deactivated -= OnDeactivated;
    }

    private void OnDeactivated(Vector3 position)
    {
        Spawn(position);
    }

    private void Spawn(Vector3 position)
    {
        Bomb bomb = _pool.GetObject();
        bomb.transform.position = position;
        bomb.transform.rotation = Quaternion.identity;

        bomb.Expired += OnExpired;
        bomb.gameObject.SetActive(true);
    }

    private void OnExpired(Bomb bomb)
    {
        bomb.Expired -= OnExpired;
        _pool.ReturnObject(bomb);
        Deactivated?.Invoke();
    }
}