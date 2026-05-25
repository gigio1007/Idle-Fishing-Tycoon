using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class UpgradeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Save")]
    public string saveID;

    [Header("Upgrade")]
    public int cost = 100;
    public int currentLevel = 0;
    public int maxLevel = 3;

    [Header("UI")]
    public Button button;
    public Image upgradeImage;

    [Header("Colori")]
    public Color lockedColor = Color.gray;
    public Color availableColor = Color.purple;
    public Color maxedColor = new Color(0.8f, 0.4f, 0f);

    [Header("Unlock")]
    public GameObject[] nextUpgrades;

    [Header("Tooltip")]
    public string title;
    [TextArea]
    public string description;
    [Header("Start")]
    public bool unlocked = false;

    void Start()
    {
        currentLevel = PlayerPrefs.GetInt(saveID, 0);
        if (currentLevel == 0)
        {
            unlocked = true;
        }
        button.interactable = unlocked;
        UpdateColor();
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

        MoneyManager.instance.RemoveMoney(cost);

        currentLevel++;
        Debug.Log("upgraded");

        PlayerPrefs.SetInt(saveID, currentLevel);
        PlayerPrefs.Save();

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
        TooltipUI.instance.panel.transform.position =
              transform.position + new Vector3(0, 75f, 0);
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