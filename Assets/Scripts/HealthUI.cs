using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (playerHealth != null)
            UpdateDisplay(playerHealth.Current, playerHealth.Max);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateDisplay;
            UpdateDisplay(playerHealth.Current, playerHealth.Max);
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= UpdateDisplay;
    }

    private void UpdateDisplay(float current, float max)
    {
        text.text = $"HP: {current:0}/{max:0}";
    }
}