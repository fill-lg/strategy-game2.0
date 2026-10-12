using System;
using System.Collections;
using UnityEngine;

public class AutoCarCreate : MonoBehaviour
{
    [NonSerialized] public bool IsEnemy = false;
    public GameObject car;
    public float timeCreate = 5f;

    private void Start() {
        StartCoroutine(SpawnCar());
    }

    IEnumerator SpawnCar()
    {
        for (int i = 1; i <= 3; i++)
        {
            yield return new WaitForSeconds(timeCreate);
            
            if (transform.childCount > 0)
            {
                Vector3 pos = transform.GetChild(0).position;
                GameObject spawn = Instantiate(car, pos, Quaternion.identity);

                if (IsEnemy)
                {
                    spawn.tag = "Enemy";
                }
            }
        }
    }
}