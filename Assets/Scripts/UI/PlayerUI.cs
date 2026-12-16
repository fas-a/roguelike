
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerInventory playerInventory;

    [Header("Health UI")]
    [SerializeField] private GameObject[] heartIcons;

    [Header("Sanity UI")]
    [SerializeField] private TextMeshProUGUI sanityText;

    [Header("Inventory UI")]
    [SerializeField] private Image[] itemIcons;

    private void Awake()
    {
        if (playerStats == null)
            playerStats = FindFirstObjectByType<PlayerStats>();

        if (playerInventory == null)
            playerInventory = FindFirstObjectByType<PlayerInventory>();
    }

    private void OnEnable()
    {
        if (playerStats != null)
            playerStats.OnStatsChanged += UpdateStatsUI;

        if (playerInventory != null)
            playerInventory.OnInventoryChanged += UpdateInventoryUI;
    }

    private void Start()
    {
        UpdateStatsUI();
        UpdateInventoryUI();
    }

    private void OnDisable()
    {
        if (playerStats != null)
            playerStats.OnStatsChanged -= UpdateStatsUI;

        if (playerInventory != null)
            playerInventory.OnInventoryChanged -= UpdateInventoryUI;
    }

    private void UpdateStatsUI()
    {
        UpdateHealthUI();
        UpdateSanityUI();
    }

    private void UpdateHealthUI()
    {
        for (int i = 0; i < heartIcons.Length; i++)
        {
            heartIcons[i].SetActive(i < playerStats.currentHealth);
        }
    }

    private void UpdateSanityUI()
    {
        sanityText.text = $"{playerStats.currentSanity}";
    }

    private void UpdateInventoryUI()
    {
        for (int i = 0; i < itemIcons.Length; i++)
        {
            if (i < playerInventory.Items.Count)
            {
                ItemData item = playerInventory.Items[i];

                itemIcons[i].sprite = item.icon;
                itemIcons[i].enabled = item.icon != null;
            }
            else
            {
                itemIcons[i].sprite = null;
                itemIcons[i].enabled = false;
            }
        }
    }
}
