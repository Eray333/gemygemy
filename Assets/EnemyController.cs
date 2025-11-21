using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public float baseMoveSpeed = 2f;
    public int damage = 1;
    public float detectionRange = 10f;
    public string enemyName = "Enemy";

    [Header("Runtime")]
    public bool isActive = true;
    public bool IsFrozen { get; private set; }
    private Transform _target;
    private float _currentSpeed;
    private Vector2 _startingPosition;

    // Property (sadece getter)
    public float MoveSpeed => _currentSpeed;

    private void Start()
    {
        _startingPosition = transform.position;
        _currentSpeed = baseMoveSpeed;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            _target = playerObj.transform;
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemy(this);
        }

        // Overload kullanýlan method
        InitEnemy(enemyName);
    }

    private void Update()
    {
        if (!isActive || IsFrozen || !GameManager.Instance.IsGameRunning()) return;
        if (_target == null) return;

        float distance = Vector2.Distance(transform.position, _target.position);

        if (distance <= detectionRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            PatrolAroundStart();
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector2 dir = (_target.position - transform.position).normalized;
        transform.position += (Vector3)dir * _currentSpeed * Time.deltaTime;
    }

    private void PatrolAroundStart()
    {
        float offset = Mathf.Sin(Time.time) * 0.5f;
        Vector2 patrolPos = _startingPosition + new Vector2(offset, 0f);
        transform.position = Vector2.Lerp(transform.position, patrolPos, Time.deltaTime);
    }

    public void FreezeEnemy(float duration)
    {
        if (!gameObject.activeInHierarchy) return;
        StartCoroutine(FreezeRoutine(duration));
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        IsFrozen = true;
        yield return new WaitForSeconds(duration);
        IsFrozen = false;
    }

    // OVERLOADED #1
    public void InitEnemy(string newName)
    {
        enemyName = newName;
        float difficulty = GameManager.Instance.GetDifficultyMultiplier();
        _currentSpeed = baseMoveSpeed * difficulty;
    }

    // OVERLOADED #2
    public void InitEnemy(string newName, float extraSpeedMultiplier)
    {
        enemyName = newName;
        float difficulty = GameManager.Instance.GetDifficultyMultiplier();
        _currentSpeed = baseMoveSpeed * difficulty * Mathf.Max(1f, extraSpeedMultiplier);
    }

    // RETURN VALUE
    public float GetDistanceToPlayer()
    {
        if (_target == null) return Mathf.Infinity;
        return Vector2.Distance(transform.position, _target.position);
    }

    // Enemy ? Player Damage
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameManager.Instance.IsGameRunning()) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage, enemyName);
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UnregisterEnemy(this);
        }
    }
}
