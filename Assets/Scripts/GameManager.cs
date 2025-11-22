using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int maxAllowedEnemies = 3;
    private int enemiesPassed = 0;

    public static GameManager main;

    public Transform StartPoint;
    public Transform[] path;

    public int scraps;

    private void Awake()
    {
        main = this;
    }

    private void Start()
    {
        scraps = 40;
    }

    public void IncreaseScraps(int amount)
    {
        scraps += amount;
    }

    public bool SpendScraps(int amount)
    {
        if (amount <= scraps)
        {
            scraps -= amount;
            return true;
        }
        else
        {
            Debug.Log("You do not have enough Scraps to purchase this.");
            return false;
        }
    }

    public void EnemyPassed()
    {
        enemiesPassed++;
        Debug.Log("An Enemy Passed! Total Passed: " + enemiesPassed);

        if (enemiesPassed >= maxAllowedEnemies)
        {
            GameOver();

        }

    }

    private void GameOver()
    {
        Debug.Log("GAME OVER - TOO MANY ENEMIES PASSED!");
        SceneManager.LoadScene("Defeat");
    }
}
