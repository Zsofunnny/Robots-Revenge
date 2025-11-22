using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private int hitPoints = 2;
    [SerializeField] private int scrapsWorth = 2;

    [Header("Audio")]
    [SerializeField] private AudioClip deathSoundClip;
    [SerializeField] private float deathSoundVolume = 1.0f;

    private bool isDestroyed = false;

    public void TakeDamage(int dmg)
    {
        hitPoints -= dmg;

        if (hitPoints <= 0 && !isDestroyed)
        {
            if (deathSoundClip != null)
            {
                AudioSource.PlayClipAtPoint(deathSoundClip, transform.position, deathSoundVolume);
            }
            EnemySpawner.onEnemyDestroyed.Invoke();
            GameManager.main.IncreaseScraps(scrapsWorth);
            
            isDestroyed = true;
            Destroy(gameObject);
        }
    }

}
