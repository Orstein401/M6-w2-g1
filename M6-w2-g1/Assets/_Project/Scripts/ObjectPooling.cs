using System;
using UnityEngine;
using UnityEngine.Pool;
public class ObjectPooling : MonoBehaviour
{
    public bool collectionCheks;
    public int maxSizePool;

    [SerializeField] private GameObject prefab;
    public enum TypePool
    {
        Linkend,
        Stack
    }
    public TypePool poolType;

    private IObjectPool<GameObject> pool;

    public IObjectPool<GameObject> Pool
    {
        get
        {
            if (pool == null)
            {
                if (poolType == TypePool.Linkend)
                {
                    pool = new LinkedPool<GameObject>(CreateItemPool, TakeFromPool, ReturnToPool, DestroyItemPool, collectionCheks, maxSizePool);
                }
                else
                {
                    pool = new ObjectPool<GameObject>(CreateItemPool, TakeFromPool, ReturnToPool, DestroyItemPool, collectionCheks, 10, maxSizePool);
                }

            }
            return pool;
        }
    }

    private GameObject CreateItemPool()
    {
        var obj = Instantiate(prefab);
        var returnToPool = obj.AddComponent<ReturnPool>();
        returnToPool.pool= Pool;
        return obj;
    }
    private void TakeFromPool(GameObject Item)
    {
        Item.SetActive(true);
    }
    private void ReturnToPool(GameObject Item)
    {
        Item.SetActive(false);
    }

    private void DestroyItemPool(GameObject Item)
    {
        Destroy(Item);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var cube =Pool.Get();
            cube.transform.position= UnityEngine.Random.insideUnitSphere*10;
          
        }
    }
}
