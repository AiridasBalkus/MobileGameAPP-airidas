using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Survey "Fix the character": goggles + snorkel like the store icon, from Unity primitives.
// Select the Player capsule, then Mino > Build Diver Look. Everything goes under one child
// "DiverLook", so Ctrl+Z (or deleting that child) removes it. The player's own collider,
// Rigidbody and scale are never touched. Running it again rebuilds the look.
public static class DiverLookBuilder
{
    const string MenuPath = "Mino/Build Diver Look";
    const string UndoName = "Build Diver Look";
    const string RootName = "DiverLook";
    const string MatFolder = "Assets/Materials/Diver";

    // Sizes are in the capsule's local space (Unity capsule: radius 0.5, height 2, centre 0).
    // The player runs along +z, so the lenses face +z (seen on the Menu / store shots) and
    // the band and snorkel show from the chase camera behind.
    const float EyeY = 0.58f;

    [MenuItem(MenuPath, true)]
    static bool Validate() => Selection.activeGameObject != null && !EditorApplication.isPlaying;

    [MenuItem(MenuPath)]
    static void Build()
    {
        var player = Selection.activeGameObject;
        Undo.SetCurrentGroupName(UndoName);
        int group = Undo.GetCurrentGroup();

        var old = player.transform.Find(RootName);
        if (old) Undo.DestroyObjectImmediate(old.gameObject);

        var dark = GetMaterial("Diver_Dark", new Color(0.08f, 0.09f, 0.11f), 0.6f);
        var lens = GetMaterial("Diver_Lens", new Color(0.55f, 0.85f, 1f), 0.9f);
        var yellow = GetMaterial("Diver_Yellow", new Color(1f, 0.82f, 0.1f), 0.4f);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, UndoName);
        root.layer = player.layer;
        root.transform.SetParent(player.transform, false);

        // goggles: dark strap around the head plus two flat light-blue lenses
        Part(root, "Strap", PrimitiveType.Cylinder, dark,
            new Vector3(0f, EyeY, 0f), Vector3.zero, new Vector3(1.04f, 0.06f, 1.04f));
        Part(root, "Lens_L", PrimitiveType.Cylinder, lens,
            new Vector3(-0.16f, EyeY, 0.52f), new Vector3(90f, 0f, 0f), new Vector3(0.22f, 0.03f, 0.22f));
        Part(root, "Lens_R", PrimitiveType.Cylinder, lens,
            new Vector3(0.16f, EyeY, 0.52f), new Vector3(90f, 0f, 0f), new Vector3(0.22f, 0.03f, 0.22f));

        // snorkel: thin yellow tube up the right side, with a short tilted capsule as the bent top
        Part(root, "SnorkelTube", PrimitiveType.Cylinder, yellow,
            new Vector3(0.54f, 0.80f, 0.12f), Vector3.zero, new Vector3(0.07f, 0.35f, 0.07f));
        Part(root, "SnorkelTop", PrimitiveType.Capsule, yellow,
            new Vector3(0.50f, 1.18f, 0.12f), new Vector3(0f, 0f, 35f), new Vector3(0.07f, 0.08f, 0.07f));

        Selection.activeGameObject = player;
        Undo.CollapseUndoOperations(group);
        Debug.Log("[DiverLook] built under " + player.name + "/" + RootName + " (Ctrl+Z to undo)");
    }

    static void Part(GameObject root, string name, PrimitiveType type, Material mat,
                     Vector3 pos, Vector3 euler, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(go.GetComponent<Collider>()); // never touches the player's physics
        go.name = name;
        go.layer = root.layer;
        Undo.RegisterCreatedObjectUndo(go, UndoName);
        var t = go.transform;
        t.SetParent(root.transform, false);
        t.localPosition = pos;
        t.localRotation = Quaternion.Euler(euler);
        t.localScale = scale;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off; // tiny parts: skip the shadow pass
        r.receiveShadows = false;
    }

    // One shared material asset per colour (reused if it already exists), all on the same
    // shader so the SRP Batcher can draw them together.
    static Material GetMaterial(string name, Color color, float smoothness)
    {
        string path = MatFolder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat) return mat;

        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        if (!AssetDatabase.IsValidFolder(MatFolder)) AssetDatabase.CreateFolder("Assets/Materials", "Diver");

        var shader = Shader.Find("Universal Render Pipeline/Simple Lit")
                  ?? Shader.Find("Universal Render Pipeline/Lit");
        mat = new Material(shader) { name = name };
        mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        mat.enableInstancing = true;
        AssetDatabase.CreateAsset(mat, path);
        AssetDatabase.SaveAssets();
        return mat;
    }
}
