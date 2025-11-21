using UnityEngine;

public class Item : MonoBehaviour
{
    [Header("Settings")]
    public int baseScoreValue = 1;
    public string itemName = "Gem";
    public float rotationSpeed = 180f;
    public bool healPlayer = false;
    public int healAmount = 1;

    [Header("Runtime")]
    private bool _isCollected;
    private int _actualScoreValue;

    private void Start()
    {
        _isCollected = false;
        _actualScoreValue = baseScoreValue;
        RandomizeRotationSpeed();
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    // PARAMETRELÝ METHOD (Player ile etkileþim)
    public void Collect(PlayerController player)
    {
        if (_isCollected) return;
        _isCollected = true;

        GameManager.Instance.AddScore(_actualScoreValue);

        if (healPlayer && player != null)
        {
            player.Heal(healAmount);
        }

        if (player != null)
        {
            player.AddCollectedItem(this);
        }

        Debug.Log("Item collected: " + itemName + " | Score: " + _actualScoreValue);

        Destroy(gameObject);
    }

    // RETURN VALUE
    public int GetScoreValue()
    {
        return _actualScoreValue;
    }

    public void SetScoreValue(int value)
    {
        _actualScoreValue = Mathf.Max(0, value);
    }

    // OVERLOADED METHOD
    public void SetScoreValue(int value, bool isBonus)
    {
        _actualScoreValue = Mathf.Max(0, value);
        if (isBonus)
        {
            _actualScoreValue *= 2;
        }
    }

    public bool IsCollected()
    {
        return _isCollected;
    }

    private void RandomizeRotationSpeed()
    {
        rotationSpeed = Random.Range(90f, 270f);
    }
}
