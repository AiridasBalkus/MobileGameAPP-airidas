using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// About / Build Info screen: title, version, versionCode, build date, git hash, device.
public class BuildStamp : MonoBehaviour
{
    public TMP_Text label;
    static BuildInfo _info;

    void OnEnable()
    {
        if (!_info) _info = Resources.Load<BuildInfo>("BuildInfo");
        string guid = Application.buildGUID;
        string id = guid.Length >= 8 ? guid.Substring(0, 8) : guid;
        double hz = Screen.currentResolution.refreshRateRatio.value;

        string built = _info
            ? $"Build {_info.versionCode}, {_info.buildDate} {_info.gitHash}".TrimEnd()
            : "Build date unknown";

        label.text =
            $"{Application.productName}\n"
            + $"v{Application.version} ({id})\n"
            + $"{built}\n"
            + $"{SystemInfo.deviceModel}\n"
            + $"{SystemInfo.operatingSystem}\n"
            + $"{SystemInfo.systemMemorySize} MB RAM  "
            + $"{Screen.width}x{Screen.height} @ {hz:0} Hz\n\n"
            + "Feedback: https://forms.cloud.microsoft/e/YYyjNvHK6G";
        Debug.Log($"build={Application.version}/{id}");
    }

    public void OpenFeedbackForm() =>
        Application.OpenURL("https://forms.cloud.microsoft/e/YYyjNvHK6G");

    void Update()
    {
        // Android back button arrives as Escape in the Input System
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            gameObject.SetActive(false);
    }
}
