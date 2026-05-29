using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishItemUI : MonoBehaviour
{
    [Header("UI")]
    public Image icon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI valueText;

    public void Setup(Sprite fishIcon, string fishName, int value, float bonus)
    {
        // icona pesce
        if (icon != null)
            icon.sprite = fishIcon;

        // nome
        if (nameText != null)
            nameText.text = fishName;

        // valore + bonus
        if (valueText != null)
        {
            float percent = bonus * 100f;
            valueText.text = value + " $ (+" + percent + "%)";
        }
    }
}
