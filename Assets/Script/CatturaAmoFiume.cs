using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AmoCatchFiume : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panelFine;
    [SerializeField] private TMP_Text timerDisplay;

    [Header("Timer")]
    [SerializeField] private float sessionTime = 10f;
    private float currentSessionTime;

    void Start()
    {
        StartSession();
    }

    public void StartSession()
    {
        panelFine.SetActive(false);

        currentSessionTime = sessionTime;

        UpdateTimerUI();

        Cursor.visible = false;

        // pulisce pesci vecchi
        if (FishingSession.instance != null)
            FishingSession.instance.Clear();
    }

    void Update()
    {
        if (currentSessionTime <= 0)
            return;

        currentSessionTime -= Time.deltaTime;

        UpdateTimerUI();

        if (currentSessionTime <= 0)
        {
            SessionEnd();
        }
    }

    void UpdateTimerUI()
    {
        timerDisplay.text = Mathf.Ceil(currentSessionTime).ToString();
    }

    public void SessionEnd()
    {
        panelFine.SetActive(true);

        Cursor.visible = true;

        gameObject.SetActive(false);

        // mostra risultati
        FishingResultsUI results = FindFirstObjectByType<FishingResultsUI>();

        if (results != null)
        {
            results.ShowResults();
        }
    }
}