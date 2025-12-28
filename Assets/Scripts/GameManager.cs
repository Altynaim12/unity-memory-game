using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;


public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public class GameManager : MonoBehaviour
{
    [Header("Card settings")]
    public Card cardPrefab;
    public Transform gridParent;
    public Sprite[] frontSprites; // животные, ягоды, цветы

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text levelText;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Timer")]
    public float easyTime = 60f;
    public float mediumTime = 45f;
    public float hardTime = 30f;

    private float timeRemaining;
    private bool timerRunning = false;

    private int rows;
    private int cols;
    private int totalPairs;
    private int foundPairs = 0;
    private int score = 0;

    private Card firstCard;
    private Card secondCard;
    private bool canClick = true;

    private Difficulty difficulty;

    private void Start()
    {
        difficulty = DifficultyHolder.chosenDifficulty;
        SetupDifficulty();
        SetupBoard();
        StartTimer();
    }

    private void SetupDifficulty()
    {
        switch (difficulty)
        {
            case Difficulty.Easy:
                rows = 2;
                cols = 3;
                timeRemaining = easyTime;
                levelText.text = "Level: Easy";
                break;
            case Difficulty.Medium:
                rows = 3;
                cols = 4;
                timeRemaining = mediumTime;
                levelText.text = "Level: Medium";
                break;
            case Difficulty.Hard:
                rows = 4;
                cols = 5;
                timeRemaining = hardTime;
                levelText.text = "Level: Hard";
                break;
        }

        totalPairs = rows * cols / 2;
    }

    private void SetupBoard()
    {
        // список ID пар
        List<int> ids = new List<int>();
        for (int i = 0; i < totalPairs; i++)
        {
            ids.Add(i);
            ids.Add(i); // по 2 карты каждого ID
        }

        // перемешиваем
        for (int i = 0; i < ids.Count; i++)
        {
            int rand = Random.Range(0, ids.Count);
            int tmp = ids[i];
            ids[i] = ids[rand];
            ids[rand] = tmp;
        }

        // создаём сетку карт
        GridLayoutGroup grid = gridParent.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = cols;
        }

        for (int i = 0; i < ids.Count; i++)
        {
            Card newCard = Object.Instantiate(cardPrefab, gridParent);
            int id = ids[i];
            Sprite front = frontSprites[id];
            newCard.Setup(front, id, this);
        }
    }

    private void Update()
    {
        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            timerRunning = false;
            GameOver(false);
        }

        timerText.text = timeRemaining.ToString("00.00");
    }

    private void StartTimer()
    {
        timerRunning = true;
    }

    public void OnCardClicked(Card card)
    {
        if (!canClick) return;

        if (firstCard == null)
        {
            firstCard = card;
            firstCard.Reveal();
        }
        else if (secondCard == null && card != firstCard)
        {
            secondCard = card;
            secondCard.Reveal();
            CoroutineRunner.Instance.StartCoroutine(CheckMatch());
        }
    }

    private IEnumerator CheckMatch()
    {
        canClick = false;
        yield return new WaitForSeconds(1f);

        if (firstCard.id == secondCard.id)
        {
            firstCard.SetMatched();
            secondCard.SetMatched();
            foundPairs++;
            score += 10;
            scoreText.text = "Score: " + score;

            if (foundPairs == totalPairs)
            {
                GameOver(true);
            }
        }
        else
        {
            firstCard.Hide();
            secondCard.Hide();
        }

        firstCard = null;
        secondCard = null;
        canClick = true;
    }

    private void GameOver(bool win)
    {
        timerRunning = false;

        if (win)
        {
            winPanel.SetActive(true);
        }
        else
        {
            losePanel.SetActive(true);
        }
    }

    // Кнопки UI
    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
