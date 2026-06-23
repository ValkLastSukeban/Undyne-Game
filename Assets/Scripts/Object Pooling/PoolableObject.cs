using UnityEngine;

public class PoolableObject : MonoBehaviour
{
    private ObjectPool ownerPool;

    internal void SetOwnerPool(ObjectPool pool) => ownerPool = pool;

    internal virtual void ReturnToPool()
    {
        ownerPool.ReturnObject(gameObject);
    }
}
