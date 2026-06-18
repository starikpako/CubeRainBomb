using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectPool<T> : MonoBehaviour where T : Component
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _initialPoolSize = 30;

    private Queue<T> _poolQueue = new Queue<T>();
    private int _totalCreated;
    private int _totalSpawned;

    public int TotalCreated => _totalCreated;
    public int TotalSpawned => _totalSpawned;
    public int ActiveCount => _totalCreated - _poolQueue.Count;

    protected virtual void Awake()
    {
        for (int i = 0; i < _initialPoolSize; i++)
        {
            CreateNewObject();
        }
    }

    private T CreateNewObject()
    {
        T obj = Instantiate(_prefab, transform);
        obj.gameObject.SetActive(false);
        _poolQueue.Enqueue(obj);
        _totalCreated++;
        return obj;
    }

    public T GetObject()
    {
        T obj = _poolQueue.Count == 0 ? CreateNewObject() : _poolQueue.Dequeue();
        _totalSpawned++;
        return obj;
    }

    public void ReturnObject(T obj)
    {
        obj.gameObject.SetActive(false);
        _poolQueue.Enqueue(obj);
    }
}