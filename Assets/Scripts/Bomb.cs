using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public GameObject explosionParticlePrefab;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] public float Speed = 4f;
    [SerializeField] public int Damage = 3;
    [SerializeField] public float SplashRange = 1f;

    private Transform target;

    public void SetTarget(Transform _target)
    {
        target = _target;
    }

    private void FixedUpdate()
    {
        if (!target) return;

        Vector2 direction = (target.position - transform.position).normalized;

        rb.velocity = direction * Speed;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (SplashRange > 0)
        {
            var hitColliders = Physics2D.OverlapCircleAll(transform.position, SplashRange);
            foreach (var hitCollider in hitColliders)
            {
                var enemy = hitCollider.GetComponent<Health>();
                if(enemy)
                {
                    var closetPoint = hitCollider.ClosestPoint(transform.position);
                    var distance =  Vector3.Distance(closetPoint, transform.position);

                    var damagePercent = Mathf.InverseLerp(SplashRange, 0, distance);
                    enemy.TakeDamage(Mathf.RoundToInt(damagePercent * Damage));
                }
                Destroy(gameObject);
            }
        }
        else
        {


            var enemy = other.GetComponent<Health>();
            if (enemy)
            {
                enemy.TakeDamage(Damage);
                Instantiate(explosionParticlePrefab, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }
           
        }
       
    }
}
