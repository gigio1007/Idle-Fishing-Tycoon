//using UnityEngine;

//public class AmoCatchMare : MonoBehaviour
//{
//    public Transform FishHolder;

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        Debug.Log("collisione con " + collision.name);
//        Debug.Log("tag = " + collision.tag);

//        if (collision.CompareTag("Fish"))
//        {
//            Debug.Log("PESCE TROVATO");

//            MovimentoPesciMare fm = collision.GetComponent<MovimentoPesciMare>();

//            if (fm != null && !fm.Catturato)
//            {
//                Debug.Log("CATTURATO");

//                fm.Catturato = true;

//                collision.transform.SetParent(transform);
//                collision.transform.localPosition = new Vector3(0.12f, 0.5f, 0);
//                collision.transform.rotation = Quaternion.Euler(0, 0, 90);
//            }
//        }
//    }
//}

using TMPro;
using UnityEngine;

public class AmoCatchMare : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject panelFine;
    [SerializeField] private TMP_Text timerDisplay;

    [Header("Results")]
    [SerializeField] private FishingResultsUI resultsUI;

    private float currentSessionTime;
    private bool sessionEnded = false;

    private void Start()
    {
        StartSession();
    }

    public void StartSession()
    {
        Debug.Log("StartSession Mare chiamato");

        FishingGameState.isFishingGameActive = true;
        sessionEnded = false;
        currentSessionTime = UpgradeStats.SessionTime;

        if (panelFine != null)
            panelFine.SetActive(false);

        UpdateTimerUI();

        Cursor.visible = false;

        if (FishingSession.instance != null)
            FishingSession.instance.Clear();

        Debug.Log("Timer Mare: " + currentSessionTime);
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

    private void UpdateTimerUI()
    {
        if (timerDisplay != null)
            timerDisplay.text = Mathf.CeilToInt(currentSessionTime).ToString();
    }

    public void SessionEnd()
    {
        if (sessionEnded)
            return;


        FishingGameState.isFishingGameActive = false;
        sessionEnded = true;
        Cursor.visible = true;

        Debug.Log("SessionEnd Mare chiamato");

        if (resultsUI != null)
        {
            resultsUI.ShowResults();
        }
        else
        {
            Debug.LogError("AmoCatchMare: resultsUI non assegnato!");
        }
    }
}
