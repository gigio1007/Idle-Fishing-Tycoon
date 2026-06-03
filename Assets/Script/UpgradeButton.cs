//using UnityEngine;
//using UnityEngine.UI;
//using TMPro;
//using UnityEngine.EventSystems;

//public class UpgradeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
//{
//    [Header("Save")]
//    public string saveID;

//    [Header("Upgrade")]
//    public int cost = 100;
//    public int currentLevel = 0;
//    public int maxLevel = 3;

//    [Header("UI")]
//    public Button button;
//    public Image upgradeImage;

//    [Header("Colori")]
//    public Color lockedColor = Color.gray;
//    public Color availableColor = Color.purple;
//    public Color maxedColor = new Color(0.8f, 0.4f, 0f);

//    [Header("Unlock")]
//    public GameObject[] nextUpgrades;

//    [Header("Tooltip")]
//    public string title;
//    [TextArea]
//    public string description;
//    [Header("Start")]
//    public bool unlocked = false;

//    void Start()
//    {
//        currentLevel = PlayerPrefs.GetInt(saveID, 0);
//        if (currentLevel == 0)
//        {
//            unlocked = true;
//        }
//        button.interactable = unlocked;
//        UpdateColor();
//    }

//    void Update()
//    {
//        UpdateColor();
//    }

//    public void Unlock()
//    {
//        unlocked = true;
//        button.interactable = true;
//        UpdateColor();
//    }

//    public void BuyUpgrade()
//    {
//        if (!unlocked) return;

//        if (MoneyManager.instance.money < cost) return;

//        if (currentLevel >= maxLevel) return;

//        MoneyManager.instance.RemoveMoney(cost);

//        currentLevel++;
//        Debug.Log("upgraded");

//        PlayerPrefs.SetInt(saveID, currentLevel);
//        PlayerPrefs.Save();

//        if (currentLevel == 1)
//        {
//            foreach (GameObject upg in nextUpgrades)
//            {
//                upg.GetComponent<UpgradeButton>().Unlock();
//            }
//        }

//        if (currentLevel >= maxLevel)
//        {
//            button.interactable = false;
//        }

//        UpdateColor();
//    }

//    void UpdateColor()
//    {
//        if (currentLevel >= maxLevel)
//        {
//            upgradeImage.color = maxedColor;
//        }
//        else if (unlocked && MoneyManager.instance.money >= cost)
//        {
//            upgradeImage.color = availableColor;
//        }
//        else
//        {
//            upgradeImage.color = lockedColor;
//        }
//    }

//    // =========================
//    // HOVER MOUSE
//    // =========================

//    public void OnPointerEnter(PointerEventData eventData)
//    {
//        TooltipUI.instance.panel.transform.position =
//              transform.position + new Vector3(0, 75f, 0);
//        TooltipUI.instance.Show(
//            title,
//            description,
//            cost,
//            currentLevel,
//            maxLevel
//        );
//    }

//    public void OnPointerExit(PointerEventData eventData)
//    {
//        TooltipUI.instance.Hide();
//    }
//}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public enum ZoneUnlockType
{
    Nessuna,
    Fiume,
    Lago,
    Mare
}

public class UpgradeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Save")]
    public string saveID;

    [Header("Upgrade")]
    public int cost = 100;
    public int currentLevel = 0;
    public int maxLevel = 3;

    [Header("CostoCrescente")]
    public float costMultiplierPerLevel = 0.5f; // Aumenta il costo del 50% ad ogni livello

    [Header("UI")]
    public Button button;
    public Image upgradeImage;

    [Header("Colori")]
    public Color lockedColor = Color.gray;
    public Color availableColor = Color.purple;
    public Color maxedColor = new Color(0.8f, 0.4f, 0f);

    [Header("Unlock altri upgrade")]
    public GameObject[] nextUpgrades;

    [Header("Sblocco Zona")]
    public ZoneUnlockType zoneToUnlock = ZoneUnlockType.Nessuna;

    [Header("Tooltip")]
    public string title;

    [TextArea]
    public string description;

    [Header("Start")]
    public bool unlocked = false;

    private string UnlockedKey
    {
        get { return saveID + "_unlocked"; }
    }

    private void Start()
    {
        if (string.IsNullOrEmpty(saveID))
        {
            saveID = gameObject.name;
            Debug.LogWarning("saveID vuoto su " + gameObject.name + ". Uso il nome dell'oggetto come saveID.");
        }

        // Mantiene il tuo vecchio sistema di salvataggio livello
        currentLevel = PlayerPrefs.GetInt(saveID, currentLevel);

        // Carica se era stato sbloccato da un upgrade precedente
        bool savedUnlocked = PlayerPrefs.GetInt(UnlockedKey, unlocked ? 1 : 0) == 1;

        // IMPORTANTISSIMO:
        // se in Inspector hai messo unlocked = true, rimane true.
        // se era stato salvato come unlocked, rimane true.
        // se è già stato comprato almeno una volta, rimane true.
        unlocked = unlocked || savedUnlocked || currentLevel > 0;

        if (unlocked)
        {
            PlayerPrefs.SetInt(UnlockedKey, 1);
            PlayerPrefs.Save();
        }

        if (currentLevel > 0)
        {
            UnlockNextUpgrades();
            UnlockZoneIfNeeded();
        }

        RefreshInteractable();
        UpdateColor();
    }

    private void Update()
    {
        UpdateColor();
    }

    public void Unlock()
    {
        unlocked = true;

        PlayerPrefs.SetInt(UnlockedKey, 1);
        PlayerPrefs.Save();

        RefreshInteractable();
        UpdateColor();

        Debug.Log("Upgrade sbloccato: " + saveID);
    }

    public void BuyUpgrade()
    {
        Debug.Log("Tentativo acquisto: " + saveID);

        if (!unlocked)
        {
            Debug.LogWarning("Upgrade bloccato: " + saveID);
            return;
        }

        if (MoneyManager.instance == null)
        {
            Debug.LogError("MoneyManager non trovato");
            return;
        }
       

        if (currentLevel >= maxLevel)
        {
            Debug.LogWarning("Upgrade già al massimo: " + saveID);
            return;
        }

        int currentCost = GetCurrentCost();

        if (MoneyManager.instance.money < cost)
        {
            Debug.LogWarning("Soldi insufficienti. Money: " + MoneyManager.instance.money + " / Costo: " + cost);
            return;
        }

        MoneyManager.instance.RemoveMoney(currentCost);

        currentLevel++;

        Debug.Log("Upgrade comprato: " + saveID + " livello " + currentLevel);

        // Vecchio sistema: salvo il livello direttamente con saveID
        PlayerPrefs.SetInt(saveID, currentLevel);

        // Nuovo sistema: salvo anche che il bottone è sbloccato
        PlayerPrefs.SetInt(UnlockedKey, 1);

        PlayerPrefs.Save();

        if (currentLevel == 1)
        {
            UnlockNextUpgrades();
            UnlockZoneIfNeeded();
        }

        RefreshInteractable();
        UpdateColor();
    }

    private void UnlockNextUpgrades()
    {
        foreach (GameObject upg in nextUpgrades)
        {
            if (upg == null)
                continue;

            UpgradeButton upgradeButton = upg.GetComponent<UpgradeButton>();

            if (upgradeButton != null)
            {
                upgradeButton.Unlock();
            }
            else
            {
                Debug.LogError("L'oggetto " + upg.name + " non ha UpgradeButton");
            }
        }
    }

    public int GetCurrentCost()
    {
        if(currentLevel >= maxLevel)
        {
            return 0;
        }

        float calculatedCost = cost * (1 + costMultiplierPerLevel * currentLevel);

        return Mathf.RoundToInt(calculatedCost);
    }



    private void UnlockZoneIfNeeded()
    {
        switch (zoneToUnlock)
        {
            case ZoneUnlockType.Fiume:
                PlayerPrefs.SetInt("Zona_Fiume_Sbloccata", 1);
                Debug.Log("Zona Fiume sbloccata");
                break;

            case ZoneUnlockType.Lago:
                PlayerPrefs.SetInt("Zona_Lago_Sbloccata", 1);
                Debug.Log("Zona Lago sbloccata");
                break;

            case ZoneUnlockType.Mare:
                PlayerPrefs.SetInt("Zona_Mare_Sbloccata", 1);
                Debug.Log("Zona Mare sbloccata");
                break;

            case ZoneUnlockType.Nessuna:
                break;
        }

        PlayerPrefs.Save();
    }

    private void RefreshInteractable()
    {
        if (button != null)
            button.interactable = unlocked && currentLevel < maxLevel;
    }

    private void UpdateColor()
    {
        if (upgradeImage == null)
            return;

        int money = 0;

        if (MoneyManager.instance != null)
            money = MoneyManager.instance.money;

        if (currentLevel >= maxLevel)
        {
            upgradeImage.color = maxedColor;
        }
        else if (unlocked && money >= cost)
        {
            upgradeImage.color = availableColor;
        }
        else
        {
            upgradeImage.color = lockedColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (TooltipUI.instance == null)
            return;

        TooltipUI.instance.panel.transform.position = transform.position + new Vector3(0, 145f, 0);

        TooltipUI.instance.Show(
            title,
            description,
            GetCurrentCost(),
            currentLevel,
            maxLevel
        );
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipUI.instance == null)
            return;

        TooltipUI.instance.Hide();
    }
}