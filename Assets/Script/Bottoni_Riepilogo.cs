using UnityEngine;
using UnityEngine.SceneManagement;

public class Bottoni_RiepilogoFiume : MonoBehaviour
{
    public void NuovaPesca()
    {
        SceneManager.LoadScene("Scena_Fiume");
    }

    public void Upgrade()
    {
        SceneManager.LoadScene("Potenziamenti");
    }
}