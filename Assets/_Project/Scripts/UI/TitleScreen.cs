using UnityEngine;
using UnityEngine.UI;

public sealed class TitleScreen : MonoBehaviour
{
    private void Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.04f, 0.09f, 0.08f);
        }

        var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        AddText(canvasObject.transform, GameInfo.Name, 160, new Vector2(0, 40));
        AddText(canvasObject.transform, "Version " + GameInfo.Version, 40, new Vector2(0, -120));
    }

    private static void AddText(Transform parent, string value, int size, Vector2 position)
    {
        var textObject = new GameObject(value, typeof(Text));
        textObject.transform.SetParent(parent, false);

        var text = textObject.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        RectTransform rect = text.rectTransform;
        rect.sizeDelta = new Vector2(1600, 220);
        rect.anchoredPosition = position;
    }
}
