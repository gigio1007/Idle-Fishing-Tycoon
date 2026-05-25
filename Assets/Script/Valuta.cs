using TMPro;
using UnityEngine;

public class Valuta : MonoBehaviour
{

    public int valuta;
    [SerializeField] private int valorePesce;
    [SerializeField] private TMP_Text displayValore;

    public void AggiungiValuta()
    {
        valuta += valorePesce;
        displayValore.text = valuta.ToString();
    }
}