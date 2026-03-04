using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

public class ReturnPool : MonoBehaviour
{
    public IObjectPool<GameObject> pool;

    void Start()
    {
        StartCoroutine(Wait());
    }
    IEnumerator Wait()
    {
        Debug.Log("prima");
        yield return new WaitForSeconds(3f);
        Debug.Log("dopo");
        Debug.Log(pool, gameObject);
        pool.Release(gameObject);
    }
}
