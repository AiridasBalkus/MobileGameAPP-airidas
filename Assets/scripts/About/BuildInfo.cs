using UnityEngine;

// Filled in automatically before every build by Assets/Editor/BuildInfoStamper.cs.
// Lives at Assets/Resources/BuildInfo.asset so BuildStamp can load it without scene wiring.
[CreateAssetMenu(menuName = "Game/Build Info")]
public class BuildInfo : ScriptableObject
{
    public string buildDate = "";   // UTC, set at build time
    public string gitHash = "";     // git rev-parse --short HEAD at build time
    public int versionCode;         // Android Bundle Version Code (Application doesn't expose it)
}
