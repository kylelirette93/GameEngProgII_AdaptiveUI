using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class DisplayResolution : MonoBehaviour
{
    public Label debugLabel;
    int screenWidth;
    int screenHeight;

    private void Awake()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        debugLabel = root.Q<Label>("DebugText");
    }

    private void Update()
    {
        screenWidth = Screen.currentResolution.width;
        screenHeight = Screen.currentResolution.height;
        Screen.SetResolution(screenWidth, screenHeight, false);
        debugLabel.text = Screen.currentResolution.ToString();
    }
}
