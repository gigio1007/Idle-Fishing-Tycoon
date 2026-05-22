using UnityEngine;

public class AmoCatchFiume : MonoBehaviour
{
    public Transform FishHolder;
    [SerializeField] private GameObject panelFine;
    [SerializeField] private AmmazzaPesci ammazzaPesci; 

    private void Start()
    {
        panelFine.SetActive(false);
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
        if (ammazzaPesci != null)
            ammazzaPesci.Ammazza();
        else
            Debug.LogWarning("Riferimento a AmmazzaPesci non assegnato in inspector.");
    }
}