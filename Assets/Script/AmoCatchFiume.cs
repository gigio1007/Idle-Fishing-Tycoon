using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AmoCatchFiume : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panelFine;
    [SerializeField] private TMP_Text timerDisplay;

    [Header("Results")]
    [SerializeField] private FishingResultsUI resultsUI;

    private float currentSessionTime;
    private bool sessionEnded = false;
    void Start()
    {
        StartSession();
    }

    //public void StartSession()
    //{
    //    if (panelFine != null)
    //        panelFine.SetActive(false);

    //    currentSessionTime = sessionTime;

    //    UpdateTimerUI();

    //    Cursor.visible = false;

    //    if (FishingSession.instance != null)
    //        FishingSession.instance.Clear();
    //}
    public void StartSession()
    {
        Debug.Log("StartSession chiamato");

        FishingGameState.isFishingGameActive = true;
        sessionEnded = false;
        currentSessionTime = UpgradeStats.SessionTime;

        if (panelFine != null)
            panelFine.SetActive(false);

        UpdateTimerUI();

        Cursor.visible = false;

        if (FishingSession.instance != null)
            FishingSession.instance.Clear();
    }


    private void Update()
    {
        if (sessionEnded)
            return;

        currentSessionTime -= Time.deltaTime;

        if (currentSessionTime <= 0f)
        {
            currentSessionTime = 0f;
            UpdateTimerUI();
            SessionEnd();
            return;
        }

        UpdateTimerUI();
    }

    //void Update()
    //{
    //    if (sessionEnded)
    //        return;

    //    currentSessionTime -= Time.deltaTime;

    //    if (currentSessionTime <= 0f)
    //    {
    //        currentSessionTime = 0f;
    //        UpdateTimerUI();
    //        SessionEnd();
    //        return;
    //    }

    //    UpdateTimerUI();
    //}

    void UpdateTimerUI()
    {
        if (timerDisplay != null)
            timerDisplay.text = Mathf.CeilToInt(currentSessionTime).ToString();
    }

    public void SessionEnd()
    {
        if (sessionEnded)
            return;

        FishingGameState.isFishingGameActive = false;
        //panelFine.SetActive(true);
        sessionEnded = true;

        Cursor.visible = true;

        if (resultsUI != null)
        {
            Debug.Log("Mostra risultati");
            resultsUI.ShowResults();
        }
        else
        {
            Debug.Log("resultsUI non assegnato!");
        }

        //gameObject.SetActive(false);
        //enabled = false;
    }
}