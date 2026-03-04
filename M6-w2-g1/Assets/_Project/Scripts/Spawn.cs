using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("vendo premuto");
            var go = MyPooling.Instance.TakeFromPool();
            go.SetActive(true);
            //bullet.Shoot();
        }
    }
}
