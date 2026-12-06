using System.Diagnostics;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Before every build: writes today's date, the git short hash and the versionCode
// into Assets/Resources/BuildInfo.asset (creates it if missing).
// Also runnable by hand: Mino > Stamp Build Info.
public class BuildInfoStamper : IPreprocessBuildWithReport
{
    const string AssetPath = "Assets/Resources/BuildInfo.asset";
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report) => Stamp();

    [MenuItem("Mino/Stamp Build Info")]
    public static void Stamp()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var info = AssetDatabase.LoadAssetAtPath<BuildInfo>(AssetPath);
        if (!info)
        {
            info = ScriptableObject.CreateInstance<BuildInfo>();
            AssetDatabase.CreateAsset(info, AssetPath);
        }

        info.buildDate = System.DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm") + " UTC";
        info.gitHash = GitShortHash();
        info.versionCode = PlayerSettings.Android.bundleVersionCode;
        EditorUtility.SetDirty(info);
        AssetDatabase.SaveAssets();
        UnityEngine.Debug.Log($"[BuildInfo] {info.buildDate} {info.gitHash} versionCode {info.versionCode}");
    }

    static string GitShortHash()
    {
        try
        {
            var psi = new ProcessStartInfo("git", "rev-parse --short HEAD")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = System.IO.Directory.GetCurrentDirectory()
            };
            using var p = Process.Start(psi);
            string hash = p.StandardOutput.ReadToEnd().Trim();
            p.WaitForExit(3000);
            return hash;
        }
        catch
        {
            return ""; // git not on PATH: the About screen just omits the hash
        }
    }
}
