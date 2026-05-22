using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AmoCatchFiume : MonoBehaviour
{
    public Transform FishHolder;
    [SerializeField] private GameObject panelFine;

    [SerializeField] private float sessionTime;
    private float currentSessionTime;
    [SerializeField] private TMP_Text timerDisplay;
    //[SerializeField] private MovimentoAmo amo;
    
    void Start()
    {
        StartSession();
    }

    public void StartSession()
    {
        panelFine.SetActive(false);
        currentSessionTime = sessionTime;
        timerDisplay.text = Mathf.Round(currentSessionTime).ToString();
        Cursor.visible = false;
    }

    void Update()
    {
        if(currentSessionTime <= 0)
        {
            SessionEnd();
            return;
        }
        currentSessionTime -= Time.deltaTime;
        timerDisplay.text = Mathf.Round(currentSessionTime).ToString();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("collisione con " + collision.name);
        Debug.Log("tag = " + collision.tag);

        if (collision.CompareTag("Fish"))
        {
            Debug.Log("PESCE TROVATO");

            MovimentoPesciFiume fm = collision.GetComponent<MovimentoPesciFiume>();

            if (fm != null && !fm.Catturato)
            {
                Debug.Log("CATTURATO");

                fm.Catturato = true;

                collision.transform.SetParent(transform);
                collision.transform.localPosition = new Vector3(0.12f, 0.5f, 0);
                collision.transform.rotation = Quaternion.Euler(0, 0, 90);
            }
        }
    }

    public void SessionEnd()
    {
        panelFine.SetActive(true);
        gameObject.SetActive(false);
        Cursor.visible = true;
    }
}