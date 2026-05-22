using UnityEngine;
using TMPro;

public class TooltipUI : MonoBehaviour
{
    public static TooltipUI instance;

    [Header("UI")]
    public GameObject panel;

    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descText;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI levelText;

    void Awake()
    {
        instance = this;
        panel.SetActive(false);
    }

    void Update()
    {
        // segue il mouse (effetto tooltip classico)
        panel.transform.position = Input.mousePosition + new Vector3(15f, -15f, 0f);
    }

    public void Show(string title, string desc, int cost, int level, int maxLevel)
    {
        panel.SetActive(true);

        titleText.text = title;
        descText.text = desc;

        costText.text = cost + " 💰";
        levelText.text = "Lv " + level + "/" + maxLevel;
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}