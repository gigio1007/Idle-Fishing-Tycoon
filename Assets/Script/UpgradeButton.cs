using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class UpgradeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Upgrade")]
    public int cost = 100;

    public int currentLevel = 0;
    public int maxLevel = 3;

    [Header("UI")]
    public TextMeshProUGUI levelText;
    public Button button;
    public Image upgradeImage;

    [Header("Colori")]
    public Color lockedColor = Color.gray;
    public Color availableColor = Color.yellow;
    public Color maxedColor = new Color(0.8f, 0.4f, 0f);

    [Header("Unlock")]
    public GameObject[] nextUpgrades;

    [Header("Tooltip")]
    public string title;
    [TextArea]
    public string description;

    bool unlocked = false;

    void Start()
    {
        UpdateUI();

        if (!unlocked)
        {
            button.interactable = false;
            upgradeImage.color = lockedColor;
        }
    }

    void Update()
    {
        UpdateColor();
    }

    public void Unlock()
    {
        unlocked = true;
        button.interactable = true;
        UpdateColor();
    }

    public void BuyUpgrade()
    {
        if (!unlocked) return;

        if (MoneyManager.instance.money < cost) return;

        if (currentLevel >= maxLevel) return;

        MoneyManager.instance.money -= cost;

        currentLevel++;

        UpdateUI();

        if (currentLevel == 1)
        {
            foreach (GameObject upg in nextUpgrades)
            {
                upg.GetComponent<UpgradeButton>().Unlock();
            }
        }

        if (currentLevel >= maxLevel)
        {
            button.interactable = false;
        }

        UpdateColor();
    }

    void UpdateUI()
    {
        levelText.text = currentLevel + "/" + maxLevel;
    }

    void UpdateColor()
    {
        if (currentLevel >= maxLevel)
        {
            upgradeImage.color = maxedColor;
        }
        else if (unlocked && MoneyManager.instance.money >= cost)
        {
            upgradeImage.color = availableColor;
        }
        else
        {
            upgradeImage.color = lockedColor;
        }
    }

    // =========================
    // HOVER MOUSE
    // =========================

    public void OnPointerEnter(PointerEventData eventData)
    {
        TooltipUI.instance.Show(
            title,
            description,
            cost,
            currentLevel,
            maxLevel
        );
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        TooltipUI.instance.Hide();
    }
}