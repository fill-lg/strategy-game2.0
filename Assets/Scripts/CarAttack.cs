using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CarAttack : MonoBehaviour
{
    [NonSerialized] public int _health = 100;
    public float radius = 70.0f;
    public GameObject bullet;
    private Coroutine _attackCoroutine;
    private NavMeshAgent _agent;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        StartCoroutine(DetectionLoop());
    }

    private IEnumerator DetectionLoop()
    {
        while (true)
        {
            DetectCollision();
            yield return new WaitForSeconds(0.2f);
        }
    }

    private void DetectCollision()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, radius);

        if (hitColliders.Length == 0)
        {
            if (_attackCoroutine != null)
            {
                StopCoroutine(_attackCoroutine);
                _attackCoroutine = null;
            }

            if (gameObject.CompareTag("Enemy") && _agent != null)
            {
                _agent.SetDestination(transform.position);
            }
            return;
        }

        foreach (var el in hitColliders)
        {
            if ((gameObject.CompareTag("Player") && el.gameObject.CompareTag("Enemy")) ||
                (gameObject.CompareTag("Enemy") && el.gameObject.CompareTag("Player")))
            {
                if (gameObject.CompareTag("Enemy") && _agent != null)
                {
                    _agent.SetDestination(el.transform.position);
                }

                if (_attackCoroutine == null)
                {
                    _attackCoroutine = StartCoroutine(StartAttack(el));
                }
            }
        }
    }

    IEnumerator StartAttack(Collider enemyPos)
    {
        if (transform.childCount > 1)
        {
            GameObject obj = Instantiate(bullet, transform.GetChild(1).position, Quaternion.Euler(new Vector3(0f, 90f, 90f)));
            if (obj.TryGetComponent<BulletControl>(out var bulletCtrl))
            {
                bulletCtrl.position = enemyPos.transform.position;
            }
        }
        
        yield return new WaitForSeconds(1.0f);
        _attackCoroutine = null;
    }
}