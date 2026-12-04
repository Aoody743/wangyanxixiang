using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ResponsiveUILayout
{
    public static void ApplySceneLayout()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid())
        {
            return;
        }

        foreach (CanvasScaler scaler in Resources.FindObjectsOfTypeAll<CanvasScaler>())
        {
            if (IsSceneObject(scaler))
            {
                ConfigureCanvasScaler(scaler);
            }
        }

        ConfigureEvidenceUI();
        ConfigureSubtitle();
        ConfigureIntro();
        ConfigureDebate();
        ConfigureOutro();
    }

    private static void ConfigureCanvasScaler(CanvasScaler scaler)
    {
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

    private static void ConfigureEvidenceUI()
    {
        RectTransform evidenceText = FindSceneRect("EvidenceText");
        RectTransform closeGuide = FindSceneRect("CloseGuideText");

        Stretch(evidenceText, 0.08f, 0.12f, 0.92f, 0.86f);
        Anchor(closeGuide, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-48f, 32f), new Vector2(360f, 60f));
    }

    private static void ConfigureSubtitle()
    {
        RectTransform subtitle = FindSceneRect("SubtitleText");
        Stretch(subtitle, 0.08f, 0.04f, 0.92f, 0.16f);
    }

    private static void ConfigureIntro()
    {
        RectTransform introText = FindSceneRect("IntroText");
        RectTransform hintText = FindSceneRect("HintText");

        Stretch(introText, 0.08f, 0.12f, 0.92f, 0.88f);
        Anchor(hintText, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-48f, 32f), new Vector2(360f, 96f));
    }

    private static void ConfigureDebate()
    {
        RectTransform bambooBackground = FindSceneRect("BambooBG");
        RectTransform playerInput = FindSceneRect("PlayerInput");

        Stretch(bambooBackground, 0.08f, 0.16f, 0.92f, 0.92f);
        Stretch(playerInput, 0.18f, 0.05f, 0.82f, 0.16f);
    }

    private static void ConfigureOutro()
    {
        RectTransform soulDialoguePanel = FindSceneRect("SoulDialoguePanel");
        RectTransform scrollView = FindSceneRect("Scroll View");
        RectTransform soulInputField = FindSceneRect("SoulInputField");
        RectTransform normalText = FindSceneRect("NormalText");
        RectTransform titleText = FindSceneRect("TitleText");

        Stretch(soulDialoguePanel, 0.04f, 0.04f, 0.96f, 0.96f);
        Stretch(scrollView, 0.08f, 0.22f, 0.92f, 0.90f);
        Stretch(soulInputField, 0.18f, 0.08f, 0.82f, 0.18f);
        Stretch(normalText, 0.10f, 0.18f, 0.90f, 0.82f);
        Stretch(titleText, 0.20f, 0.42f, 0.80f, 0.58f);
    }

    private static void Stretch(RectTransform rect, float minX, float minY, float maxX, float maxY)
    {
        if (rect == null)
        {
            return;
        }

        rect.anchorMin = new Vector2(minX, minY);
        rect.anchorMax = new Vector2(maxX, maxY);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.anchoredPosition3D = new Vector3(0f, 0f, rect.anchoredPosition3D.z);
        rect.localScale = Vector3.one;
    }

    private static void Anchor(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 anchoredPosition, Vector2 size)
    {
        if (rect == null)
        {
            return;
        }

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    private static RectTransform FindSceneRect(string objectName)
    {
        foreach (RectTransform rect in Resources.FindObjectsOfTypeAll<RectTransform>())
        {
            if (IsSceneObject(rect) && rect.name == objectName)
            {
                return rect;
            }
        }

        return null;
    }

    private static bool IsSceneObject(Component component)
    {
        return component != null && component.gameObject.scene.IsValid();
    }
}
