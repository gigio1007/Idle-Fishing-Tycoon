//using UnityEngine;
//using TMPro;

//public class MoneyManager : MonoBehaviour
//{
//    public static MoneyManager instance;

//    [Header("Money")]
//    public int money = 10;

//    [Header("UI")]
//    public TextMeshProUGUI moneyText;

//    void Awake()
//    {
//        instance = this;
//    }

//    void Start()
//    {
//        money = PlayerPrefs.GetInt("Money", 0);
//        UpdateUI();
//    }

//    public void AddMoney(int amount)
//    {
//        money += amount;
//        SaveMoney();
//        UpdateUI();
//    }

//    public void RemoveMoney(int amount)
//    {
//        money -= amount;
//        SaveMoney();
//        UpdateUI();
//    }

//    public void SaveMoney()
//    {
//        PlayerPrefs.SetInt("Money", money);
//        PlayerPrefs.Save();
//    }

//    void UpdateUI()
//    {
//        moneyText.text = money.ToString() + " $";
//    }
//}

using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager instance;

    public int money = 0;
    public TextMeshProUGUI moneyText;

    void Awake()
    {
        instance = this;
        money = PlayerPrefs.GetInt("Money", 0);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        money += amount;
        PlayerPrefs.SetInt("Money", money);
        PlayerPrefs.Save();
        UpdateUI();
    }

    public void RemoveMoney(int amount)
    {
        money -= amount;

        if (money < 0)
            money = 0;

        PlayerPrefs.SetInt("Money", money);
        PlayerPrefs.Save();
        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text = money.ToString() + " $";
        }
    }
}
