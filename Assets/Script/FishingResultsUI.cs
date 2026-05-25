//using UnityEngine;
//using TMPro;
//using UnityEngine.SceneManagement;
//using Assets.Script;
//public class FishingResultsUI : MonoBehaviour
//{
//    [Header("UI")]
//    public GameObject panelFine;

//    [Header("Scroll View")]
//    public Transform content;
//    public GameObject fishItemPrefab1;
//    public GameObject fishItemPrefab2;
//    public GameObject fishItemPrefab3;
//    public GameObject fishItemPrefab4;

//    [Header("Totale")]
//    public TextMeshProUGUI totalText;

//    void Start()
//    {
//        panelFine.SetActive(false);
//    }

//    GameObject GetPrefab(FishType type)
//    {
//        switch (type)
//        {
//            case FishType.Pesce1:
//                return fishItemPrefab1;
//            case FishType.Pesce2:
//                return fishItemPrefab2;
//            case FishType.Pesce3:
//                return fishItemPrefab3;
//            case FishType.Pesce4:
//                return fishItemPrefab4;
//        }
//        return fishItemPrefab1;
//    }

//    public void ShowResults()
//    {
//        panelFine.SetActive(true);
//        Debug.Log("risultati: ");

//        int total = 0;

//        // PULISCE VECCHI ELEMENTI
//        foreach (Transform child in content)
//        {
//            Destroy(child.gameObject);
//        }

//        // CREA LISTA PESCI
//        foreach (var fish in FishingSession.instance.caughtFish)
//        {
//            GameObject prefab = GetPrefab(fish.type);
//            GameObject item = Instantiate(prefab, content);

//            FishItemUI ui = item.GetComponent<FishItemUI>();

//            int value = fish.GetFinalValue();

//            ui.Setup(
//                fish.icon,
//                fish.fishName,
//                value,
//                0f // bonus opzionale (se non lo usi puoi lasciarlo 0)
//            );

//            total += value;
//        }

//        // MOSTRA TOTALE
//        totalText.text = "Totale: " + total + " 💰";

//        // AGGIUNGE SOLDI
//        if (MoneyManager.instance != null)
//            MoneyManager.instance.AddMoney(total);
//        else
//            Debug.LogWarning("MoneyManager instance not found. Total money not added.");
//    }

//    // =========================
//    // BOTTONI
//    // =========================

//    public void NewFishing()
//    {
//        FishingSession.instance.Clear();
//        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
//    }

//    public void GoToUpgrades()
//    {
//        SceneManager.LoadScene("UpgradeScene");
//    }
//}

using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Assets.Script;

public class FishingResultsUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panelFine;

    [Header("Scroll View")]
    public Transform content;
    public GameObject fishItemPrefab1;
    public GameObject fishItemPrefab2;
    public GameObject fishItemPrefab3;
    public GameObject fishItemPrefab4;

    [Header("Totale")]
    public TextMeshProUGUI totalText;

    private bool soldiGiaAggiunti = false;

    void Start()
    {
        if (panelFine != null)
            panelFine.SetActive(false);
    }

    GameObject GetPrefab(FishType type)
    {
        if (type == FishType.Pesce1) return fishItemPrefab1;
        if (type == FishType.Pesce2) return fishItemPrefab2;
        if (type == FishType.Pesce3) return fishItemPrefab3;
        if (type == FishType.Pesce4) return fishItemPrefab4;

        return fishItemPrefab1;
    }

    public void ShowResults()
    {
        if (panelFine != null)
            panelFine.SetActive(true);

        if (content == null)
        {
            Debug.LogError("Content non collegato in FishingResultsUI");
            return;
        }

        if (totalText == null)
        {
            Debug.LogError("TotalText non collegato in FishingResultsUI");
            return;
        }

        int total = 0;

        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        if (FishingSession.instance == null)
        {
            totalText.text = "Totale: 0";
            Debug.LogError("FishingSession non trovata nella scena");
            return;
        }

        foreach (var fish in FishingSession.instance.caughtFish)
        {
            GameObject prefab = GetPrefab(fish.type);

            if (prefab == null)
            {
                Debug.LogError("Prefab pesce non collegato in FishingResultsUI");
                continue;
            }

            GameObject item = Instantiate(prefab, content);

            FishItemUI ui = item.GetComponent<FishItemUI>();

            int value = fish.GetFinalValue();

            if (ui != null)
            {
                ui.Setup(fish.icon, fish.fishName, value, 0f);
            }

            total += value;
        }

        totalText.text = "Totale: " + total + " monete";

        if (!soldiGiaAggiunti)
        {
            soldiGiaAggiunti = true;

            if (MoneyManager.instance != null)
            {
                MoneyManager.instance.AddMoney(total);
            }
            else
            {
                PlayerPrefs.SetInt("Money", PlayerPrefs.GetInt("Money", 0) + total);
                PlayerPrefs.Save();
                Debug.LogWarning("MoneyManager non presente: soldi salvati comunque.");
            }
        }
    }

    public void NewFishing()
    {
        if (FishingSession.instance != null)
            FishingSession.instance.Clear();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToUpgrades()
    {
        SceneManager.LoadScene("Potenziamenti");
    }
}
