using System.Collections;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ConstellationData
{
    public string markerName;
    public string title;
    public string summary;

    [TextArea(3, 10)]
    public string originText;

    [TextArea(3, 10)]
    public string meaningText;

    public GameObject starEffect;
    public GameObject[] starObjects;
    public GameObject starLine;
}
public class ConstellationUIController : MonoBehaviour
{
    public CanvasGroup uiGroup;

    public TMP_Text titleText;
    public TMP_Text summaryText;

    public ConstellationData[] constellations;

    public float starDelay = 0.12f;
    public float lineDelay = 0.4f;
    public float markerEffectScale = 0.5f;
    public float markerEffectLift = 0.03f;

    public GameObject infoPanel;
    public TMP_Text infoText;

    public float fadeDuration = 0.4f;

    ConstellationData currentData;
    string currentMarkerName;

    Coroutine showRoutine;
    Coroutine fadeRoutine;

    GameObject originButtonObject;
    GameObject meaningButtonObject;
    RectTransform closeButtonRect;

    void Start()
    {
        CacheUIObjects();
        HideConstellationUIInstant();
    }

    public void ShowConstellationUI(string markerName, Transform markerTransform)
    {
        if (currentMarkerName == markerName)
        {
            return;
        }

        ConstellationData nextData = FindConstellationData(markerName);

        if (nextData == null)
        {
            HideConstellationUI();
            return;
        }

        if (showRoutine != null)
        {
            StopCoroutine(showRoutine);
            showRoutine = null;
        }

        HideConstellationObjects(currentData);

        currentData = nextData;
        currentMarkerName = markerName;
        AttachConstellationToMarker(currentData, markerTransform);
        titleText.text = currentData.title;
        summaryText.text = currentData.summary;
        SetOverviewVisible(true);
        infoPanel.SetActive(false);

        showRoutine = StartCoroutine(ShowConstellationSequence());
    }

    ConstellationData FindConstellationData(string markerName)
    {
        foreach (ConstellationData data in constellations)
        {
            if (data != null && data.markerName == markerName)
            {
                return data;
            }
        }

        return null;
    }

    public void HideConstellationUI()
    {
        currentMarkerName = null;

        if (showRoutine != null)
        {
            StopCoroutine(showRoutine);
            showRoutine = null;
        }

        infoPanel.SetActive(false);
        SetOverviewVisible(false);
        HideConstellationObjects(currentData);
        currentData = null;

        StartFade(0f, false);
    }

    public void ShowOrigin()
    {
        if (currentData == null)
        {
            return;
        }

        ShowInfoText(currentData.originText);
    }

    public void ShowMeaning()
    {
        if (currentData == null)
        {
            return;
        }

        ShowInfoText(currentData.meaningText);
    }

    IEnumerator ShowConstellationSequence()
    {
        if (currentData == null)
        {
            yield break;
        }

        ConstellationData data = currentData;

        StartFade(0f, false);
        HideConstellationObjects(data);

        if (data.starEffect != null)
        {
            data.starEffect.SetActive(true);
        }

        if (data.starObjects != null)
        {
            foreach (GameObject star in data.starObjects)
            {
                if (star != null)
                {
                    star.SetActive(true);
                }

                yield return new WaitForSeconds(starDelay);
            }
        }

        yield return new WaitForSeconds(lineDelay);

        if (data.starLine != null)
        {
            data.starLine.SetActive(true);
        }

        yield return new WaitForSeconds(0.2f);

        StartFade(1f, true);
    }

    public void CloseInfo()
    {
        infoPanel.SetActive(false);
        SetOverviewVisible(true);
    }

    void HideConstellationUIInstant()
    {
        currentMarkerName = null;
        currentData = null;

        uiGroup.alpha = 0f;
        uiGroup.interactable = false;
        uiGroup.blocksRaycasts = false;
        infoPanel.SetActive(false);
        SetOverviewVisible(false);

        foreach (ConstellationData data in constellations)
        {
            HideConstellationObjects(data);
        }
    }

    void HideConstellationObjects(ConstellationData data)
    {

        if (data == null)
        {
            return;
        }

        if (data.starLine != null)
        {
            data.starLine.SetActive(false);
        }

        if (data.starObjects != null)
        {
            foreach (GameObject star in data.starObjects)
            {
                if (star != null)
                {
                    star.SetActive(false);
                }
            }
        }

        if (data.starEffect != null)
        {
            data.starEffect.SetActive(false);
        }
    }
    void AttachConstellationToMarker(ConstellationData data, Transform markerTransform)
    {
        if (data == null || data.starEffect == null || markerTransform == null)
        {
            return;
        }

        data.starEffect.transform.SetParent(markerTransform, false);
        data.starEffect.transform.localPosition = new Vector3(0f, 0f, markerEffectLift);
        data.starEffect.transform.localPosition = Vector3.zero;
        data.starEffect.transform.localRotation = Quaternion.identity;
        data.starEffect.transform.localScale = Vector3.one * markerEffectScale;
    }

    void StartFade(float targetAlpha, bool canInteractAfterFade)
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(FadeUI(targetAlpha, canInteractAfterFade));
    }

    IEnumerator FadeUI(float targetAlpha, bool canInteractAfterFade)
    {
        float startAlpha = uiGroup.alpha;
        float time = 0f;

        if (targetAlpha > 0f)
        {
            uiGroup.blocksRaycasts = true;
        }

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            float t = time / fadeDuration;
            uiGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        uiGroup.alpha = targetAlpha;
        uiGroup.interactable = canInteractAfterFade;
        uiGroup.blocksRaycasts = canInteractAfterFade;
    }


    void CacheUIObjects()
    {
        Transform root = uiGroup != null ? uiGroup.transform : transform;

        originButtonObject = FindChildObject(root, "OriginButton");
        meaningButtonObject = FindChildObject(root, "MeaningButton");

        GameObject closeButtonObject = FindChildObject(root, "CloseButton");
        closeButtonRect = closeButtonObject != null ? closeButtonObject.GetComponent<RectTransform>() : null;

        PlaceCloseButtonBelowInfoText();
    }

    GameObject FindChildObject(Transform root, string objectName)
    {
        if (root == null)
        {
            return null;
        }

        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == objectName)
            {
                return child.gameObject;
            }
        }

        return null;
    }

    void SetOverviewVisible(bool visible)
    {
        if (titleText != null)
        {
            titleText.gameObject.SetActive(visible);
        }

        if (summaryText != null)
        {
            summaryText.gameObject.SetActive(visible);
        }

        if (originButtonObject != null)
        {
            originButtonObject.SetActive(visible);
        }

        if (meaningButtonObject != null)
        {
            meaningButtonObject.SetActive(visible);
        }
    }

    void ShowInfoText(string text)
    {
        SetOverviewVisible(false);
        PlaceCloseButtonBelowInfoText();
        infoPanel.SetActive(true);
        infoText.text = text;
    }

    void PlaceCloseButtonBelowInfoText()
    {
        if (closeButtonRect == null)
        {
            return;
        }

        closeButtonRect.anchoredPosition = new Vector2(0f, -150f);
        closeButtonRect.sizeDelta = new Vector2(160f, 44f);
    }
}