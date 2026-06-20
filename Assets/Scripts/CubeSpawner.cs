using System;
using System.Collections;
using UnityEngine;

public class CubeSpawner : MonoBehaviour, IStatsProvider
{
    private const float CenterDivider = 2f;

    [SerializeField] private CubePool _pool;
    [SerializeField] private float _spawnInterval = 0.1f;
    [SerializeField] private float _spawnHeight = 15f;
    [SerializeField] private float _areaWidth = 10f;
    [SerializeField] private float _areaLength = 10f;

    public event Action Changed;
    public event Action<Vector3> Deactivated;

    public int TotalSpawned => _pool.TotalSpawned;
    public int TotalCreated => _pool.TotalCreated;
    public int ActiveCount => _pool.ActiveCount;
    public CubePool Pool => _pool;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_spawnInterval);

        while (enabled)
        {
            Spawn();
            yield return wait;
        }
    }

    private void Spawn()
    {
        Cube cube = _pool.GetObject();

        float halfWidth = _areaWidth / CenterDivider;
        float halfLength = _areaLength / CenterDivider;

        float x = UnityEngine.Random.Range(-halfWidth, halfWidth);
        float z = UnityEngine.Random.Range(-halfLength, halfLength);

        cube.transform.position = new Vector3(x, _spawnHeight, z);
        cube.transform.rotation = Quaternion.identity;

        cube.Expired += OnExpired;
        cube.gameObject.SetActive(true);

        Changed?.Invoke();
    }

    private void OnExpired(Cube cube)
    {
        cube.Expired -= OnExpired;
        Vector3 deathPosition = cube.transform.position;

        _pool.ReturnObject(cube);
        Deactivated?.Invoke(deathPosition);

        Changed?.Invoke();
    }
}