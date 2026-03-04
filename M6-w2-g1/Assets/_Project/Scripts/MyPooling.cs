using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyPooling : Singleton<MyPooling>
{
    [SerializeField] private GameObject prefab;

    [SerializeField] private int poolSize;

    Queue<GameObject> pool = new Queue<GameObject>();

    //List<GameObject> pool2 = new List<GameObject>();

    private void Awake()
    {
        CreateObject(poolSize);
    }
    public void CreateObject(int num)
    {
        for (int i = 0; i < num; i++)
        {
            var obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }
    public GameObject TakeFromPool()
    {
        if(pool.Count == 0)
        {
            CreateObject(1);
            
        }
        return pool.Dequeue();
    }

    public void ReturnToPool(GameObject obj)
    {
        pool.Enqueue(obj);
        obj.SetActive(false);
    }

    
}
