using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ZoneSelectionUI : MonoBehaviour
{
    [Header("Panel scelta zona")]
    public GameObject panelZone;

    [Header("Bottoni")]
    public Button fiumeButton;
    public Button lagoButton;
    public Button mareButton;

    [Header("Testi")]
    public TMP_Text fiumeText;
    public TMP_Text lagoText;
    public TMP_Text mareText;

    [Header("Scene")]
    public string scenaFiume = "Scena_Fiume";
    public string scenaLago = "Scena_Lago";
    public string scenaMare = "Scena_Mare";

    private void Start()
    {
        if (panelZone != null)
            panelZone.SetActive(false);

        RefreshButtons();
    }

    public void OpenZonePanel()
    {
        RefreshButtons();

        if (panelZone != null)
            panelZone.SetActive(true);
    }

    public void CloseZonePanel()
    {
        if (panelZone != null)
            panelZone.SetActive(false);
    }

    private void RefreshButtons()
    {
        bool lagoUnlocked = PlayerPrefs.GetInt("Zona_Lago_Sbloccata", 0) == 1;
        bool mareUnlocked = PlayerPrefs.GetInt("Zona_Mare_Sbloccata", 0) == 1;

        if (fiumeButton != null)
            fiumeButton.interactable = true;

        if (lagoButton != null)
            lagoButton.interactable = lagoUnlocked;

        if (mareButton != null)
            mareButton.interactable = mareUnlocked;

        if (fiumeText != null)
            fiumeText.text = "Fiume";

        if (lagoText != null)
            lagoText.text = lagoUnlocked ? "Lago" : "Lago\nBLOCCATO";

        if (mareText != null)
            mareText.text = mareUnlocked ? "Mare" : "Mare\nBLOCCATO";
    }

    public void GoToFiume()
    {
        SceneManager.LoadScene(scenaFiume);
    }

    public void GoToLago()
    {
        if (PlayerPrefs.GetInt("Zona_Lago_Sbloccata", 0) == 1)
            SceneManager.LoadScene(scenaLago);
        else
            Debug.Log("Lago bloccato");
    }

    public void GoToMare()
    {
        if (PlayerPrefs.GetInt("Zona_Mare_Sbloccata", 0) == 1)
            SceneManager.LoadScene(scenaMare);
        else
            Debug.Log("Mare bloccato");
    }
}