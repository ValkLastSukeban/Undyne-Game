using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private PoolableObject _poolableObject;
    private protected Queue<GameObject> _objectPool = new Queue<GameObject>();
    internal void SetPoolableObject(PoolableObject poolableObject) => _poolableObject = poolableObject;
    private PoolableObject _newPoolableObject;
    internal virtual void AddObject(int _amountOfObjects)
    {
        for (int i = 0; i < _amountOfObjects; i++)
        {
            _newPoolableObject = Instantiate(_poolableObject.gameObject).GetComponent<PoolableObject>();
            _newPoolableObject.gameObject.SetActive(false);
            _newPoolableObject.SetOwnerPool(this);
            _objectPool.Enqueue(_newPoolableObject.gameObject);
        }
    }

    internal virtual GameObject GetPoolObject()
    {
        if (_objectPool.Count == 0)
        {
            AddObject(1);
        }
        return _objectPool.Dequeue();
    }

    internal virtual void ReturnObject(GameObject _objectToQueue)
    {
        _objectToQueue.SetActive(false);
        _objectPool.Enqueue(_objectToQueue);
    }
}
