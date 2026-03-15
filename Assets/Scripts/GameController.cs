using UnityEngine;
using UnityEngine.UI;
using System;

// This component builds a very basic UI at runtime: a start button and a log
// text area. Clicking the button begins the text adventure and routes logs to
// the on-screen text. It also auto-instantiates itself when the scene loads so
// you don't have to manually add the component.
[DefaultExecutionOrder(100)]
public class GameController : MonoBehaviour
{
    private Text logText;
    private Button startButton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void EnsureExists()
    {
        // if there isn't already a GameController in the scene, create one
        if (FindObjectOfType<GameController>() == null)
        {
            var go = new GameObject("GameController");
            go.AddComponent<GameController>();
        }
    }

    void Awake()
    {
        CreateUI();
    }

    void CreateUI()
    {
        // Canvas
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        // Title label
        var titleGO = new GameObject("TitleText");
        titleGO.transform.SetParent(canvasGO.transform, false);
        var titleText = titleGO.AddComponent<Text>();
        titleText.text = "流浪汉冒险";
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.color = Color.white;
        titleText.fontSize = 32;
        var titleRT = titleGO.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 1);
        titleRT.anchorMax = new Vector2(0.5f, 1);
        titleRT.sizeDelta = new Vector2(400, 50);
        titleRT.anchoredPosition = new Vector2(0, -40);

        // Start Button
        var buttonGO = new GameObject("StartButton");
        buttonGO.transform.SetParent(canvasGO.transform, false);
        startButton = buttonGO.AddComponent<Button>();
        var btnImage = buttonGO.AddComponent<Image>();
        btnImage.color = Color.white;
        startButton.targetGraphic = btnImage;

        var btnTextGO = new GameObject("Text");
        btnTextGO.transform.SetParent(buttonGO.transform, false);
        var btnText = btnTextGO.AddComponent<Text>();
        btnText.text = "开始游戏";
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        btnText.color = Color.black;
        btnText.fontSize = 24;

        var rt = buttonGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(160, 30);
        rt.anchoredPosition = new Vector2(0, 100);

        startButton.onClick.AddListener(OnStartClicked);

        // Background panel for log area
        var panelGO = new GameObject("LogPanel");
        panelGO.transform.SetParent(canvasGO.transform, false);
        var panelImage = panelGO.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.5f);
        var panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0, 0);
        panelRT.anchorMax = new Vector2(1, 0.8f);
        panelRT.offsetMin = new Vector2(5, 5);
        panelRT.offsetMax = new Vector2(-5, -55);
        panelRT.sizeDelta = new Vector2(0, 0);

        // Log Text
        var logGO = new GameObject("LogText");
        logGO.transform.SetParent(canvasGO.transform, false);
        logText = logGO.AddComponent<Text>();
        logText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        logText.alignment = TextAnchor.UpperLeft;
        logText.color = Color.white;
        logText.fontSize = 18;
        logText.horizontalOverflow = HorizontalWrapMode.Wrap;
        logText.verticalOverflow = VerticalWrapMode.Truncate;

        var logRT = logGO.GetComponent<RectTransform>();
        logRT.anchorMin = new Vector2(0, 0);
        logRT.anchorMax = new Vector2(1, 0.8f);
        logRT.offsetMin = new Vector2(10, 10);
        logRT.offsetMax = new Vector2(-10, -60);
        logRT.sizeDelta = new Vector2(0, 0); // ensure it stretches
    }

    void OnStartClicked()
    {
        startButton.gameObject.SetActive(false);
        var adventure = gameObject.AddComponent<TextAdventure>();
        adventure.onLog += AppendLog;
        adventure.Begin();
    }

    void AppendLog(string text)
    {
        if (logText != null)
            logText.text += text + "\n";
    }
}
