using System;
using UnityEngine;

public class BulletControl : MonoBehaviour
{
    [NonSerialized] public Vector3 position;
    public float speed = 30f;
    public int damage = 20;

    private void Update() {
        float step = speed * Time.deltaTime;

        transform.position = Vector3.MoveTowards(transform.position, position, step);

        if (Vector3.Distance(transform.position, position) < 0.1f)
        {
            Destroy(gameObject);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Player"))
        {
            CarAttack attack = other.GetComponent<CarAttack>();
            if (attack != null)
            {
                attack._health -= damage;

                if (other.transform.childCount > 0)
                {
                    Transform healthBar = other.transform.GetChild(0);
                    healthBar.localScale = new Vector3(healthBar.localScale.x - 0.3f, healthBar.localScale.y, healthBar.localScale.z);
                }

                if (attack._health <= 0)
                {
                    Destroy(other.gameObject);
                }
            }
        }
    }
}