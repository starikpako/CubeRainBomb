using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombPool _pool;

    public BombPool Pool => _pool;

    private void OnEnable()
    {
        _cubeSpawner.CubeDeactivated += SpawnBomb;
    }

    private void OnDisable()
    {
        _cubeSpawner.CubeDeactivated -= SpawnBomb;
    }

    private void SpawnBomb(Vector3 position)
    {
        Bomb bomb = _pool.GetObject();
        bomb.transform.position = position;
        bomb.transform.rotation = Quaternion.identity;

        bomb.Expired += OnBombExpired;
        bomb.gameObject.SetActive(true);
    }

    private void OnBombExpired(Bomb bomb)
    {
        bomb.Expired -= OnBombExpired;
        _pool.ReturnObject(bomb);
    }
}