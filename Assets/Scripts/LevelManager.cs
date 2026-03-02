using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager main;

    [SerializeField]private TextMeshProUGUI targetUI;
    [Space(10)]
    [SerializeField]private TextMeshProUGUI livesUI;
    [Space(10)]
    [SerializeField]private GameObject levelCompleteUI;
    [SerializeField]private TextMeshProUGUI levelCompleteTargetUI;
    [SerializeField]private TextMeshProUGUI levelCompleteLivesUI;
    [Space(10)]
   [SerializeField]private GameObject gameOverUI;



    public int targets, lives, maxLives;
    public bool outofLives;
    public bool levelCompleted;

    private void Awake()
    {
        main = this;
    }

    private void Start()
    {
        UpdateTargetUI();
        UpdateLivesUI();
    }
    public void IncreaseTargets()
    {
        targets++;
        UpdateTargetUI();
    }
    public void DecreaseLives()
    {
        lives--;
        UpdateLivesUI();
        if (lives <= maxLives)
        {
            outofLives = true;
        }
    }

    private void UpdateTargetUI()
    {
        targetUI.text = "Targets: " + targets;
    }
    private void UpdateLivesUI()
    {
        livesUI.text = lives + "/" + maxLives;
    }

    public void LevelComplete()
    {
        levelCompleted = true;

        levelCompleteTargetUI.text = "You got " + targets + " targets!";

        levelCompleteLivesUI.text = "You got " + lives + " lives left!";
        
        levelCompleteUI.SetActive(true);
    }
    
    public void GameOver()
    {
        gameOverUI.SetActive(true);
    }
}
