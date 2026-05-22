using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;

    public int money = 500;

    public TextMeshProUGUI moneyText;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        moneyText.text = "$ " + money;
    }
}