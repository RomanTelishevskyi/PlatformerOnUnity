// Herma - builds AnimationClips + an AnimatorController from the Herma_Animations folder.
// Put this file in any "Editor" folder inside Assets, then: Tools > Herma > Build Animations.
// It sets sprite import settings (pivot, PPU, no compression), creates clips where every
// sprite is held for its own duration (clips.json 'ticks'), correct looping, optional
// AnimationEvents (OnHit / OnFootstep) and an Animator Controller.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class HermaAnimationImporter
{
    [System.Serializable] class EventInfo { public int frame; public string function; }
    [System.Serializable] class ClipInfo
    {
        public string name; public bool loop; public int frames; public EventInfo[] events;
        public int loopStart; public int loopEnd; public float moveSpeed;
        public int[] ticks;            // hold of each frame, in samples of 1/fps
    }
    [System.Serializable] class ClipList { public float fps; public float ppu; public float pivotY; public ClipInfo[] clips; }

    [MenuItem("Tools/Herma/Build Animations (with events)")]
    static void BuildWithEvents() { Build(true); }

    [MenuItem("Tools/Herma/Build Animations (no events)")]
    static void BuildNoEvents() { Build(false); }

    static void Build(bool addEvents)
    {
        string abs = EditorUtility.OpenFolderPanel("Select the Herma_Animations folder (inside Assets)", Application.dataPath, "");
        if (string.IsNullOrEmpty(abs)) return;
        abs = abs.Replace('\\', '/');
        string data = Application.dataPath.Replace('\\', '/');
        if (!abs.StartsWith(data)) { EditorUtility.DisplayDialog("Herma", "The folder must be inside this project's Assets folder.", "OK"); return; }
        string root = "Assets" + abs.Substring(data.Length);
        string jsonPath = Path.Combine(abs, "clips.json");
        if (!File.Exists(jsonPath)) { EditorUtility.DisplayDialog("Herma", "clips.json not found in that folder.", "OK"); return; }
        var list = JsonUtility.FromJson<ClipList>(File.ReadAllText(jsonPath));

        // 1) sprite import settings
        var allPaths = new List<string>();
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var c in list.clips)
            {
                foreach (var p in FramePaths(root + "/" + c.name))
                {
                    allPaths.Add(p);
                    var ti = (TextureImporter)AssetImporter.GetAtPath(p);
                    if (ti == null) continue;
                    ti.textureType = TextureImporterType.Sprite;
                    ti.spriteImportMode = SpriteImportMode.Single;
                    var s = new TextureImporterSettings();
                    ti.ReadTextureSettings(s);
                    s.spriteAlignment = (int)SpriteAlignment.Custom;
                    s.spritePivot = new Vector2(0.5f, list.pivotY);
                    s.spritePixelsPerUnit = list.ppu;
                    s.spriteMeshType = SpriteMeshType.FullRect;
                    ti.SetTextureSettings(s);
                    ti.mipmapEnabled = false;
                    ti.alphaIsTransparency = true;
                    ti.filterMode = FilterMode.Bilinear;
                    ti.textureCompression = TextureImporterCompression.Uncompressed;
                    ti.SaveAndReimport();
                }
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();

        // 2) clips
        string clipDir = root + "/_Clips";
        if (!AssetDatabase.IsValidFolder(clipDir)) AssetDatabase.CreateFolder(root, "_Clips");
        var made = new Dictionary<string, AnimationClip>();
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        foreach (var c in list.clips)
        {
            var sprites = FramePaths(root + "/" + c.name).Select(AssetDatabase.LoadAssetAtPath<Sprite>).Where(s => s != null).ToList();
            if (sprites.Count == 0) continue;
            var clip = new AnimationClip { frameRate = list.fps };
            int n = sprites.Count;
            bool timed = c.ticks != null && c.ticks.Length == n;
            var start = new float[n + 1];
            for (int i = 0; i < n; i++) start[i + 1] = start[i] + (timed ? c.ticks[i] : 1) / list.fps;
            var keys = new ObjectReferenceKeyframe[n + 1];
            for (int i = 0; i < n; i++) keys[i] = new ObjectReferenceKeyframe { time = start[i], value = sprites[i] };
            // extra key so the last frame is held for its own duration
            keys[n] = new ObjectReferenceKeyframe { time = start[n], value = sprites[n - 1] };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = c.loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (addEvents && c.events != null && c.events.Length > 0)
                AnimationUtility.SetAnimationEvents(clip, c.events.Select(e => new AnimationEvent { time = start[Mathf.Clamp(e.frame, 0, n - 1)], functionName = e.function }).ToArray());

            string path = clipDir + "/" + c.name + ".anim";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(clip, path);
            made[c.name] = clip;
        }

        // 3) animator controller with one state per clip (wire transitions to your game logic)
        string ctrlPath = root + "/_Clips/Herma.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        int col = 0;
        foreach (var kv in made)
        {
            var st = sm.AddState(kv.Key, new Vector3(300 + (col % 4) * 220, (col / 4) * 70, 0));
            st.motion = kv.Value;
            if (kv.Key == "Idle") sm.defaultState = st;
            col++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"Herma: built {made.Count} clips at {list.fps} fps in {clipDir}" + (addEvents ? " (add HermaAnimationEvents to the sprite object to receive events)" : ""));
    }

    static IEnumerable<string> FramePaths(string folder)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return Enumerable.Empty<string>();
        return AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => Path.GetDirectoryName(p).Replace('\\', '/') == folder)
            .OrderBy(p => p, System.StringComparer.Ordinal);
    }
}
