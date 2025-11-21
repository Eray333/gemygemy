using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    public int maxHealth = 3;
    public string playerName = "Player";

    [Header("Runtime")]
    private int _currentHealth;
    private bool _canMove;
    private Vector2 _inputDirection;
    private Rigidbody2D _rb;
    private List<Item> _collectedItems = new List<Item>();
    private int _totalCollectedScore;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _currentHealth = maxHealth;
        _canMove = false;
    }

    private void Start()
    {
        Debug.Log("PlayerController: Player health = " + _currentHealth);
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGameRunning()) return;

        ReadInput();
    }

    private void FixedUpdate()
    {
        if (!_canMove || !GameManager.Instance.IsGameRunning()) return;

        Vector2 velocity = _inputDirection * moveSpeed;
        Vector2 newPosition = _rb.position + velocity * Time.fixedDeltaTime;
        _rb.MovePosition(newPosition);
    }

    // INPUT OKUMA
    private void ReadInput()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        _inputDirection = new Vector2(h, v);

        if (_inputDirection.sqrMagnitude > 1f)
        {
            _inputDirection = _inputDirection.normalized; // Math kullanýmý
        }
    }

    // PARAMETRELÝ METHOD
    public void EnableControl(bool value)
    {
        _canMove = value;
    }

    // OVERLOADED METHOD #1
    public void TakeDamage(int amount)
    {
        TakeDamage(amount, "Unknown");
    }

    // OVERLOADED METHOD #2
    public void TakeDamage(int amount, string source)
    {
        if (!GameManager.Instance.IsGameRunning()) return;

        _currentHealth -= Mathf.Abs(amount);
        _currentHealth = Mathf.Clamp(_currentHealth, 0, maxHealth);

        Debug.Log("Player took damage from " + source + ". Current health: " + _currentHealth);

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        _currentHealth += Mathf.Abs(amount);
        _currentHealth = Mathf.Clamp(_currentHealth, 0, maxHealth);

        Debug.Log("Player healed. Current health: " + _currentHealth);
    }

    // RETURN VALUE
    public int GetCurrentHealth()
    {
        return _currentHealth;
    }

    public void AddCollectedItem(Item item)
    {
        if (!_collectedItems.Contains(item))
        {
            _collectedItems.Add(item);
            _totalCollectedScore += item.GetScoreValue();
        }
    }

    public int GetTotalCollectedScore()
    {
        return _totalCollectedScore;
    }

    private void Die()
    {
        Debug.Log("PlayerController: Player died.");
        GameManager.Instance.PlayerDied();
        _canMove = false;
    }

    // TRIGGER ile Item toplama
    private void OnTriggerEnter2D(Collider2D other)
    {
        Item item = other.GetComponent<Item>();
        if (item != null)
        {
            item.Collect(this);
            return;
        }

        // Ýstersek ileride baþka trigger türleri de eklenebilir
    }
}
