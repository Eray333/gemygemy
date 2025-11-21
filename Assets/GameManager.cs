using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // ← ÖNEMLİ: Singleton

    [Header("Game Settings")]
    public int targetScore = 5;
    public float gameDuration = 60f;
    public int difficultyLevel = 1;

    [Header("Spawning")]
    public GameObject itemPrefab;
    public Transform[] itemSpawnPoints;
    public int startItemCount = 5;

    [Header("Runtime Info")]
    public int currentScore;
    public float currentTime;
    public bool isGameRunning;
    public bool isGameOver;

    private List<EnemyController> _enemies = new List<EnemyController>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        currentTime = gameDuration;
        isGameRunning = false;
        isGameOver = false;

        Debug.Log("GameManager: Scene loaded. Auto starting game...");
        StartGame();
    }

    private void Update()
    {
        if (!isGameRunning || isGameOver) return;

        currentTime -= Time.deltaTime;
        if (currentTime < 0f)
        {
            currentTime = 0f;
        }

        if (Mathf.Approximately(currentTime % 5f, 0f))
        {
            Debug.Log("Time left: " + currentTime.ToString("F1"));
        }

        if (currentTime <= 0f)
        {
            GameOver(false);
        }
    }

    public void StartGame()
    {
        Debug.Log("GameManager: Game started.");
        currentScore = 0;
        currentTime = gameDuration;
        isGameOver = false;
        isGameRunning = true;

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.EnableControl(true);
        }

        ClearExistingItems();
        SpawnItems(startItemCount);
    }

    public void RestartGame()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void AddScore(int amount)
    {
        AddScore(amount, false);
    }

    public void AddScore(int amount, bool isBonus)
    {
        if (isGameOver) return;

        int finalAmount = isBonus ? amount * 2 : amount;
        currentScore += finalAmount;

        Debug.Log("Score added: " + finalAmount + " | Total score: " + currentScore);

        if (currentScore >= targetScore)
        {
            GameOver(true);
        }
    }

    public bool IsGameRunning()
    {
        return isGameRunning && !isGameOver;
    }

    public void PlayerDied()
    {
        if (isGameOver) return;
        Debug.Log("GameManager: Player died.");
        GameOver(false);
    }

    private void GameOver(bool isWin)
    {
        isGameOver = true;
        isGameRunning = false;

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.EnableControl(false);
        }

        DebugEnemiesState();

        Debug.Log("Game Over! Result: " + (isWin ? "WIN" : "LOSE") +
                  " | Final Score: " + currentScore);
    }

    public void RegisterEnemy(EnemyController enemy)
    {
        if (!_enemies.Contains(enemy))
        {
            _enemies.Add(enemy);
        }
    }

    public void UnregisterEnemy(EnemyController enemy)
    {
        if (_enemies.Contains(enemy))
        {
            _enemies.Remove(enemy);
        }
    }

    public float GetDifficultyMultiplier()
    {
        float multiplier = Mathf.Clamp(0.5f + difficultyLevel * 0.5f, 0.5f, 3f);
        return multiplier;
    }

    public void SpawnItems(int count)
    {
        if (itemPrefab == null || itemSpawnPoints == null || itemSpawnPoints.Length == 0)
        {
            Debug.LogWarning("SpawnItems: spawn settings missing.");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, itemSpawnPoints.Length);
            Transform spawnPoint = itemSpawnPoints[index];

            if (spawnPoint == null)
            {
                continue;
            }

            Instantiate(itemPrefab, spawnPoint.position, Quaternion.identity);
        }
    }

    private void ClearExistingItems()
    {
        Item[] items = FindObjectsOfType<Item>();
        foreach (Item item in items)
        {
            Destroy(item.gameObject);
        }
    }

    private void DebugEnemiesState()
    {
        for (int i = 0; i < _enemies.Count; i++)
        {
            if (_enemies[i] == null)
            {
                continue;
            }

            Debug.Log("Enemy index: " + i + " speed: " + _enemies[i].MoveSpeed);

            if (_enemies[i].IsFrozen)
            {
                Debug.Log("Found a frozen enemy, breaking loop early.");
                break;
            }
        }
    }
}
