//using Assets.Script;
//using TMPro;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;
//using static UnityEngine.Rendering.DebugUI;

//public class FishingResultsUI : MonoBehaviour
//{
//    [Header("UI")]
//    public GameObject panelFine;

//    [Header("Scroll View")]
//    public Transform content;

//    public GameObject fishItemPrefab1;
//    public GameObject fishItemPrefab2;
//    public GameObject fishItemPrefab3;
//    public GameObject fishItemPrefab4;

//    [Header("Totale")]
//    public TextMeshProUGUI totalText;

//    public AmoCatchFiume amoCatchFiume;

//    private void Start()
//    {
//        if (panelFine != null)
//            panelFine.SetActive(false);
//        else
//            Debug.LogError("FishingResultsUI: panelFine NON assegnato!");
//    }

//    private GameObject GetPrefab(FishType type)
//    {
//        switch (type)
//        {
//            case FishType.Pesce1:
//                return fishItemPrefab1;

//            case FishType.Pesce2:
//                return fishItemPrefab2;

//            case FishType.Pesce3:
//                return fishItemPrefab3;

//            case FishType.Pesce4:
//                return fishItemPrefab4;

//            default:
//                return fishItemPrefab1;
//        }
//    }

//    public void ShowResults()
//    {
//        Debug.Log("FishingResultsUI: ShowResults chiamato");

//        Debug.Log("ShowResults chiamato");

//        if (panelFine == null)
//        {
//            Debug.LogError("ERRORE: panelFine non assegnato in FishingResultsUI");
//            return;
//        }

//        ForceCanvasVisible();
//        ForceShowPanel(panelFine);

//        if (content == null)
//        {
//            Debug.LogError("ERRORE: content non assegnato");
//            return;
//        }

//        if (totalText == null)
//        {
//            Debug.LogError("ERRORE: totalText non assegnato");
//            return;
//        }

//        if (FishingSession.instance == null)
//        {
//            Debug.LogError("ERRORE: FishingSession.instance è null");
//            totalText.text = "Totale: 0";
//            return;
//        }

//        foreach (Transform child in content)
//        {
//            Destroy(child.gameObject);
//        }

//        int total = 0;

//        foreach (var fish in FishingSession.instance.caughtFish)
//        {
//            GameObject prefab = GetPrefab(fish.type);

//            if (prefab == null)
//            {
//                Debug.LogError("ERRORE: prefab mancante per " + fish.type);
//                continue;
//            }

//            GameObject item = Instantiate(prefab, content);

//            FishItemUI ui = item.GetComponent<FishItemUI>();

//            if (ui == null)
//            {
//                Debug.LogError("ERRORE: FishItemUI mancante sul prefab " + prefab.name);
//                continue;
//            }

//            int value = fish.GetFinalValue();

//            ui.Setup(
//                fish.icon,
//                fish.fishName,
//                value,
//                0f
//            );

//            total += value;
//        }

//        totalText.text = "Totale: " + total;

//        if (MoneyManager.instance != null)
//            MoneyManager.instance.AddMoney(total);
//        else
//            Debug.LogWarning("MoneyManager.instance è null, soldi non aggiunti.");

//        Debug.Log("ShowResults completato correttamente. Totale = " + total);
//    }

//    //private void ForceShowPanel(GameObject panel)
//    //{
//    //    if (panel == null)
//    //        return;

//    //    Transform t = panel.transform;

//    //    while (t != null)
//    //    {
//    //        t.gameObject.SetActive(true);
//    //        t = t.parent;
//    //    }

//    //    panel.SetActive(true);
//    //    panel.transform.SetAsLastSibling();

//    //    RectTransform rect = panel.GetComponent<RectTransform>();

//    //    if (rect != null)
//    //    {
//    //        rect.anchorMin = Vector2.zero;
//    //        rect.anchorMax = Vector2.one;
//    //        rect.pivot = new Vector2(0.5f, 0.5f);
//    //        rect.anchoredPosition = Vector2.zero;
//    //        rect.sizeDelta = Vector2.zero;
//    //        rect.offsetMin = Vector2.zero;
//    //        rect.offsetMax = Vector2.zero;
//    //        rect.localScale = Vector3.one;
//    //        rect.localRotation = Quaternion.identity;
//    //    }

//    //    Canvas panelCanvas = panel.GetComponent<Canvas>();

//    //    if (panelCanvas == null)
//    //        panelCanvas = panel.AddComponent<Canvas>();

//    //    panelCanvas.overrideSorting = true;
//    //    panelCanvas.sortingOrder = 9999;
//    //    if (panel.GetComponent<GraphicRaycaster>() == null)
//    //        panel.AddComponent<GraphicRaycaster>();

//    //    CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();

//    //    if (canvasGroup == null)
//    //        canvasGroup = panel.AddComponent<CanvasGroup>();

//    //    canvasGroup.alpha = 1f;
//    //    canvasGroup.interactable = true;
//    //    canvasGroup.blocksRaycasts = true;

//    //    Canvas.ForceUpdateCanvases();

//    //    Debug.Log("FORCE PANEL VISIBILE: " + panel.name);
//    //}

//    //private void ForceShowPanel(GameObject panel)
//    //{
//    //    if (panel == null)
//    //    {
//    //        Debug.LogError("ForceShowPanel: panel nullo");
//    //        return;
//    //    }

//    //    // Attiva tutti i parent
//    //    Transform t = panel.transform;
//    //    while (t != null)
//    //    {
//    //        t.gameObject.SetActive(true);
//    //        t = t.parent;
//    //    }

//    //    panel.SetActive(true);
//    //    panel.transform.SetAsLastSibling();

//    //    RectTransform rect = panel.GetComponent<RectTransform>();

//    //    if (rect != null)
//    //    {
//    //        rect.anchorMin = Vector2.zero;
//    //        rect.anchorMax = Vector2.one;
//    //        rect.offsetMin = Vector2.zero;
//    //        rect.offsetMax = Vector2.zero;
//    //        rect.anchoredPosition = Vector2.zero;
//    //        rect.localScale = Vector3.one;
//    //        rect.localRotation = Quaternion.identity;
//    //    }

//    //    CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();

//    //    if (canvasGroup == null)
//    //        canvasGroup = panel.AddComponent<CanvasGroup>();

//    //    canvasGroup.alpha = 1f;
//    //    canvasGroup.interactable = true;
//    //    canvasGroup.blocksRaycasts = true;

//    //    // Forza visibili anche eventuali Image/Text figli con alpha a 0
//    //    Graphic[] graphics = panel.GetComponentsInChildren<Graphic>(true);

//    //    foreach (Graphic graphic in graphics)
//    //    {
//    //        Color c = graphic.color;
//    //        c.a = 1f;
//    //        graphic.color = c;
//    //        graphic.enabled = true;
//    //    }

//    //    // Forza il Canvas principale sopra tutto
//    //    Canvas rootCanvas = panel.GetComponentInParent<Canvas>();

//    //    if (rootCanvas != null)
//    //    {
//    //        rootCanvas.enabled = true;
//    //        rootCanvas.overrideSorting = true;
//    //        rootCanvas.sortingOrder = 9999;
//    //    }
//    //    else
//    //    {
//    //        Debug.LogError("ResultsPanel non ha un Canvas parent!");
//    //    }

//    //    Canvas.ForceUpdateCanvases();

//    //    Debug.Log("PANEL FORZATO VISIBILE: " + panel.name);
//    //    Debug.Log("activeSelf: " + panel.activeSelf);
//    //    Debug.Log("activeInHierarchy: " + panel.activeInHierarchy);
//    //}

//    private void ForceShowPanel(GameObject panel)
//    {
//        if (panel == null)
//        {
//            Debug.LogError("ForceShowPanel: panel nullo");
//            return;
//        }

//        Transform t = panel.transform;

//        while (t != null)
//        {
//            t.gameObject.SetActive(true);
//            t = t.parent;
//        }

//        panel.SetActive(true);
//        panel.transform.SetAsLastSibling();

//        RectTransform rect = panel.GetComponent<RectTransform>();

//        if (rect != null)
//        {
//            rect.anchorMin = Vector2.zero;
//            rect.anchorMax = Vector2.one;
//            rect.pivot = new Vector2(0.5f, 0.5f);
//            rect.anchoredPosition = Vector2.zero;
//            rect.sizeDelta = Vector2.zero;
//            rect.offsetMin = Vector2.zero;
//            rect.offsetMax = Vector2.zero;
//            rect.localScale = Vector3.one;
//            rect.localRotation = Quaternion.identity;
//        }

//        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();

//        if (canvasGroup == null)
//            canvasGroup = panel.AddComponent<CanvasGroup>();

//        canvasGroup.alpha = 1f;
//        canvasGroup.interactable = true;
//        canvasGroup.blocksRaycasts = true;

//        Graphic[] graphics = panel.GetComponentsInChildren<Graphic>(true);

//        foreach (Graphic graphic in graphics)
//        {
//            graphic.enabled = true;

//            Color c = graphic.color;
//            c.a = 1f;
//            graphic.color = c;
//        }

//        Canvas.ForceUpdateCanvases();

//        Debug.Log("Panel forzato visibile: " + panel.name);
//        Debug.Log("Panel activeSelf: " + panel.activeSelf);
//        Debug.Log("Panel activeInHierarchy: " + panel.activeInHierarchy);
//    }

//    public void GoToUpgrades()
//    {
//        SceneManager.LoadScene("Potenziamenti");
//    }

//    private void ForceCanvasVisible()
//    {
//        Canvas canvas = panelFine.GetComponentInParent<Canvas>(true);

//        if (canvas == null)
//        {
//            Debug.LogError("Nessun Canvas trovato sopra ResultsPanel!");
//            return;
//        }

//        canvas.gameObject.SetActive(true);
//        canvas.enabled = true;

//        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
//        canvas.overrideSorting = true;
//        canvas.sortingOrder = 9999;

//        CanvasGroup canvasGroup = canvas.GetComponent<CanvasGroup>();

//        if (canvasGroup != null)
//        {
//            canvasGroup.alpha = 1f;
//            canvasGroup.interactable = true;
//            canvasGroup.blocksRaycasts = true;
//        }
//        Debug.Log("Canvas forzato visibile: " + canvas.name);
//    }
//}

using Assets.Script;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FishingResultsUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject panelFine;

    [Header("Scroll View")]
    public Transform content;

    public GameObject fishItemPrefab1;
    public GameObject fishItemPrefab2;
    public GameObject fishItemPrefab3;
    public GameObject fishItemPrefab4;

    [Header("Totale")]
    public TextMeshProUGUI totalText;

    [Header("Replay")]
    public GameObject amoCatchController;

    private void Start()
    {
        if (panelFine != null)
            panelFine.SetActive(false);
        else
            Debug.LogError("FishingResultsUI: panelFine NON assegnato!");
    }

    private GameObject GetPrefab(FishType type)
    {
        switch (type)
        {
            case FishType.Pesce1:
                return fishItemPrefab1;

            case FishType.Pesce2:
                return fishItemPrefab2;

            case FishType.Pesce3:
                return fishItemPrefab3;

            case FishType.Pesce4:
                return fishItemPrefab4;

            default:
                return fishItemPrefab1;
        }
    }
    public void ShowResults()
    {
        Debug.Log("ShowResults chiamato");

        if (panelFine == null)
        {
            Debug.LogError("panelFine non assegnato!");
            return;
        }

        panelFine.SetActive(true);
        panelFine.transform.SetAsLastSibling();

        if (content == null)
        {
            Debug.LogError("Content non assegnato! Devi assegnare Scroll View / Viewport / Content");
            return;
        }

        Debug.Log("content assegnato: " + GetPath(content));
        ClearFishItems();

        if (FishingSession.instance == null)
        {
            Debug.LogError("FishingSession.instance è null");
            return;
        }

        int total = 0;

        foreach (var fish in FishingSession.instance.caughtFish)
        {
            GameObject prefab = GetPrefab(fish.type);

            if (prefab == null)
            {
                Debug.LogError("Prefab mancante per " + fish.type);
                continue;
            }

            GameObject item = Instantiate(prefab, content, false);
            item.SetActive(true);
            RectTransform itemRect = item.GetComponent<RectTransform>();

            if (itemRect != null)
            {
                itemRect.localScale = Vector3.one;
                itemRect.localRotation = Quaternion.identity;
                itemRect.anchoredPosition = Vector2.zero;
                itemRect.sizeDelta = new Vector2(500f, 90f);
            }

            FishItemUI ui = item.GetComponent<FishItemUI>();

            if (ui == null)
            {
                Debug.LogError("FishItemUI mancante sul prefab " + prefab.name);
                continue;
            }

            ui.Setup(
                fish.icon,
                fish.fishName,
                fish.finalValue,
                fish.bonusPercent
            );

            total += fish.finalValue;
        }

        if (totalText != null)
            totalText.text = "Totale: " + total + " $";

        if (MoneyManager.instance != null)
            MoneyManager.instance.AddMoney(total);

        Canvas.ForceUpdateCanvases();
        
        //
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(content as RectTransform);

        Debug.Log("Riepilogo mostrato. Pesci: " + FishingSession.instance.caughtFish.Count + " Totale: " + total);
    }

    private void ClearFishItems()
    {
        if (content == null)
            return;

        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }
    }

    private string GetPath(Transform current)
    {
        if (current == null)
        {
            return "NULL";
        }

        string path = current.name;
        while(current.parent != null)
        {
            current = current.parent;
            path = current.name + "/" + path;
        }
        return path;
    }


    //public void ShowResults()
    //{
    //    Debug.Log("FishingResultsUI: ShowResults chiamato");

    //    if (panelFine == null)
    //    {
    //        Debug.LogError("panelFine non assegnato!");
    //        return;
    //    }

    //    ForceShowPanel(panelFine);

    //    if (content == null)
    //    {
    //        Debug.LogError("content non assegnato!");
    //        return;
    //    }

    //    if (totalText == null)
    //    {
    //        Debug.LogError("totalText non assegnato!");
    //        return;
    //    }

    //    ClearFishItems();  

    //    if (FishingSession.instance == null)
    //    {
    //        Debug.LogError("FishingSession.instance è null");
    //        totalText.text = "Totale: 0 $";
    //        return;
    //    }

    //    int total = 0;

    //    foreach (var fish in FishingSession.instance.caughtFish)
    //    {
    //        GameObject prefab = GetPrefab(fish.type);

    //        if (prefab == null)
    //        {
    //            Debug.LogError("Prefab mancante per " + fish.type);
    //            continue;
    //        }

    //        GameObject item = Instantiate(prefab, content);

    //        FishItemUI ui = item.GetComponent<FishItemUI>();

    //        if (ui == null)
    //        {
    //            Debug.LogError("FishItemUI mancante sul prefab " + prefab.name);
    //            continue;
    //        }

    //        ui.Setup(
    //            fish.icon,
    //            fish.fishName,
    //            fish.finalValue,
    //            fish.bonusPercent
    //        );

    //        total += fish.finalValue;
    //    }

    //    totalText.text = "Totale: " + total + " $";

    //    if (MoneyManager.instance != null)
    //        MoneyManager.instance.AddMoney(total);
    //    else
    //        Debug.LogWarning("MoneyManager.instance è null, soldi non aggiunti.");

    //    Debug.Log("Riepilogo mostrato. Totale = " + total);
    //}

    //private void ClearFishItems()
    //{
    //    if(content == null)
    //    {
    //        Debug.LogError("content non assegnato!");
    //        return;
    //    }
    //    for(int i = content.childCount - 1; i >= 0; i--)
    //    {
    //        Destroy(content.GetChild(i).gameObject);
    //    }
    //}

    //private void ForceShowPanel(GameObject panel)
    //{
    //    Transform t = panel.transform;

    //    while (t != null)
    //    {
    //        t.gameObject.SetActive(true);
    //        t = t.parent;
    //    }

    //    panel.SetActive(true);
    //    panel.transform.SetAsLastSibling();

    //    RectTransform rect = panel.GetComponent<RectTransform>();

    //    if (rect != null)
    //    {
    //        rect.anchorMin = Vector2.zero;
    //        rect.anchorMax = Vector2.one;
    //        rect.pivot = new Vector2(0.5f, 0.5f);
    //        rect.anchoredPosition = Vector2.zero;
    //        rect.sizeDelta = Vector2.zero;
    //        rect.offsetMin = Vector2.zero;
    //        rect.offsetMax = Vector2.zero;
    //        rect.localScale = Vector3.one;
    //        rect.localRotation = Quaternion.identity;
    //    }

    //    CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();

    //    if (canvasGroup == null)
    //        canvasGroup = panel.AddComponent<CanvasGroup>();

    //    canvasGroup.alpha = 1f;
    //    canvasGroup.interactable = true;
    //    canvasGroup.blocksRaycasts = true;

    //    Canvas canvas = panel.GetComponentInParent<Canvas>();

    //    if (canvas != null)
    //    {
    //        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
    //        canvas.overrideSorting = true;
    //        canvas.sortingOrder = 9999;
    //        canvas.enabled = true;
    //    }

    //    Canvas.ForceUpdateCanvases();
    //}

    public void NewFishing()
    {
        if (FishingSession.instance != null)
            FishingSession.instance.Clear();

        ClearFishItems();

        if (totalText != null)
            totalText.text = "Totale: 0 $";

        if (panelFine != null)
            panelFine.SetActive(false);

        if (amoCatchController != null)
            amoCatchController.SendMessage("StartSession", SendMessageOptions.DontRequireReceiver);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToUpgrades()
    {
        SceneManager.LoadScene("Potenziamenti");
    }
}
