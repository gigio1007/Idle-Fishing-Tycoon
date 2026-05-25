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

    void Start()
    {
        panelFine.SetActive(false);
    }

    GameObject GetPrefab(FishType type)
    {
        switch (type)
        {
            case FishType.Pesce1:
                return fishItemPrefab1;
            case FishType.Pesce2:
                return fishItemPrefab2;
            case FishType.Pesce3:
                return fishItemPrefab3;
            case FishType.Pesce4:
                return fishItemPrefab4;
        }
        return fishItemPrefab1;
    }

    public void ShowResults()
    {
        panelFine.SetActive(true);
        Debug.Log("risultati: ");

        int total = 0;

        // PULISCE VECCHI ELEMENTI
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        // CREA LISTA PESCI
        foreach (var fish in FishingSession.instance.caughtFish)
        {
            GameObject prefab = GetPrefab(fish.type);
            GameObject item = Instantiate(prefab, content);

            FishItemUI ui = item.GetComponent<FishItemUI>();

            int value = fish.GetFinalValue();

            ui.Setup(
                fish.icon,
                fish.fishName,
                value,
                0f // bonus opzionale (se non lo usi puoi lasciarlo 0)
            );

            total += value;
        }

        // MOSTRA TOTALE
        totalText.text = "Totale: " + total + " 💰";

        // AGGIUNGE SOLDI
        MoneyManager.instance.AddMoney(total);
    }

    // =========================
    // BOTTONI
    // =========================

    public void NewFishing()
    {
        FishingSession.instance.Clear();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToUpgrades()
    {
        SceneManager.LoadScene("UpgradeScene");
    }
}