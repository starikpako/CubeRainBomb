using System;
using UnityEngine;

public class BombSpawner : MonoBehaviour, IStatsProvider
{
    [SerializeField] private CubeSpawner _Spawner;
    [SerializeField] private BombPool _pool;

    public event Action Changed;

    public int TotalSpawned => _pool.TotalSpawned;
    public int TotalCreated => _pool.TotalCreated;
    public int ActiveCount => _pool.ActiveCount;

    public event Action Deactivated;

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

        Changed?.Invoke();
    }

    private void OnExpired(Bomb bomb)
    {
        bomb.Expired -= OnExpired;
        _pool.ReturnObject(bomb);
        Deactivated?.Invoke();

        Changed?.Invoke();
    }
}