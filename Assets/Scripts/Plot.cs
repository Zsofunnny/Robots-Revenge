using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plot : MonoBehaviour
{

    [Header("Refrences")]
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Color hoverColor;

    private GameObject tower;
    private Color startColor;

    private void Start()
    {
        startColor = sr.color;
    }

    private void OnMouseEnter()
    {
        sr.color = hoverColor;
    }

    private void OnMouseExit()
    {
        sr.color = startColor;
    }

    private void OnMouseDown()
    {
        if (tower != null) return;

        BuyTower towerToBuild = BuildingManager.main.GetSelectedTower();

        if (towerToBuild.cost > GameManager.main.scraps)
        {
            Debug.Log("You can't afford this Tower!");
            return;
        }

        GameManager.main.SpendScraps(towerToBuild.cost);    
        
        tower = Instantiate(towerToBuild.prefab, transform.position, Quaternion.identity);
        
    }

}
