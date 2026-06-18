using System;
using System.Collections;
using UnityEngine;

public class CubeSpawner : MonoBehaviour
{
    private const float CenterDivider = 2f;

    [SerializeField] private CubePool _pool;
    [SerializeField] private float _spawnInterval = 0.1f;
    [SerializeField] private float _spawnHeight = 15f;
    [SerializeField] private float _areaWidth = 10f;
    [SerializeField] private float _areaLength = 10f;

    public event Action<Vector3> CubeDeactivated;
    public CubePool Pool => _pool;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        var wait = new WaitForSeconds(_spawnInterval);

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

        cube.Expired += OnCubeExpired;
        cube.gameObject.SetActive(true);
    }

    private void OnCubeExpired(Cube cube)
    {
        cube.Expired -= OnCubeExpired;
        Vector3 deathPosition = cube.transform.position;

        _pool.ReturnObject(cube);
        CubeDeactivated?.Invoke(deathPosition);
    }
}