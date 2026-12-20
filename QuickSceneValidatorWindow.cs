using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
#if UNITY_6000_0_OR_NEWER
using UnityEditor.Build.Profile;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MerutoLabs.QuickSceneValidator.Editor
{
    public sealed class QuickSceneValidatorWindow : EditorWindow
    {
        public sealed class Finding
        {
            public string Message;
            public MessageType Severity;
            public UnityEngine.Object Target;
        }

        private readonly List<Finding> findings = new List<Finding>();
        private Vector2 scroll;
        private string sceneSource = "Global Build Settings";
        private int enabledScenesCount;
        private int missingScriptObjects;
        private int readWriteTextures;
        private int emptyGameObjects;
        private string lastRun = "-";

        [MenuItem("Tools/Meruto Labs/Quick Scene & Build Validator (Free)", priority = 90)]
        public static void ShowWindow()
        {
            var win = GetWindow<QuickSceneValidatorWindow>("Quick Scene Validator");
            win.minSize = new Vector2(600f, 440f);
            win.Show();
        }

        private void OnEnable()
        {
            RunValidation();
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("Meruto Labs  ·  Quick Scene & Build Validator v1.1 (Free)", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Rescan", EditorStyles.toolbarButton, GUILayout.Width(72f)))
                    RunValidation();
                if (GUILayout.Button("Copy Checklist", EditorStyles.toolbarButton, GUILayout.Width(104f)))
                    EditorGUIUtility.systemCopyBuffer = BuildSummaryText();
            }

            EditorGUILayout.Space(6f);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(8f);
                DrawStat("Build Scenes", enabledScenesCount.ToString(), sceneSource);
                DrawStat("Missing Scripts", missingScriptObjects.ToString(), "In loaded scenes");
                DrawStat("R/W Textures", readWriteTextures.ToString(), "2x RAM footprint");
                DrawStat("Findings", findings.Count.ToString(), $"Last scan: {lastRun}");
                GUILayout.Space(8f);
            }

            EditorGUILayout.Space(6f);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (findings.Count == 0)
            {
                EditorGUILayout.HelpBox("All quick pre-build checks passed! Zero scene, script, or texture R/W warnings.", MessageType.Info);
            }
            else
            {
                for (int i = 0; i < findings.Count; i++)
                {
                    Finding f = findings[i];
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.HelpBox(f.Message, f.Severity);
                        if (f.Target != null && GUILayout.Button("Select", GUILayout.Width(64f), GUILayout.Height(38f)))
                        {
                            Selection.activeObject = f.Target;
                            EditorGUIUtility.PingObject(f.Target);
                        }
                    }
                }
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(4f);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Label("Need 1-Click Batch Texture/Audio Fixes, Unused Asset Cleaning & Dependency Graphs?", EditorStyles.miniBoldLabel);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Winter Mega Bundle ($29 · 8 Packs)", GUILayout.Height(24f)))
                        Application.OpenURL("https://itch.io/s/237606/unity-6-dev-horrorkit-winter-mega-bundle-all-8-packages");
                    if (GUILayout.Button("6-Tool Studio Suite ($34)", GUILayout.Height(24f)))
                        Application.OpenURL("https://mertskz.gumroad.com/l/pixbm");
                    if (GUILayout.Button("All Meruto Labs Tools", GUILayout.Height(24f)))
                        Application.OpenURL("https://meruto-labs.github.io/");
                }
            }
        }

        /// <summary>Backward-compatible v1.0 overload returning plain message strings.</summary>
        public static List<string> EvaluateProject(out string source, out int enabledCount, out int missingScripts, out int emptyCount)
        {
            List<Finding> list = EvaluateProject(out source, out enabledCount, out missingScripts, out _, out emptyCount);
            var msgs = new List<string>(list.Count);
            for (int i = 0; i < list.Count; i++) msgs.Add(list[i].Message);
            return msgs;
        }

        public static List<Finding> EvaluateProject(out string source, out int enabledCount, out int missingScripts, out int rwTextures, out int emptyCount)
        {
            var issues = new List<Finding>();
            source = "Global Build Settings";
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;

#if UNITY_6000_0_OR_NEWER
            BuildProfile activeProfile = BuildProfile.GetActiveBuildProfile();
            if (activeProfile != null && activeProfile.overrideGlobalScenes)
            {
                scenes = activeProfile.scenes;
                source = $"Build Profile ({activeProfile.name})";
            }
#endif
            enabledCount = 0;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (scenes != null)
            {
                for (int i = 0; i < scenes.Length; i++)
                {
                    var s = scenes[i];
                    if (s == null || !s.enabled) continue;
                    enabledCount++;
                    if (string.IsNullOrEmpty(s.path) || AssetDatabase.LoadAssetAtPath<SceneAsset>(s.path) == null)
                        issues.Add(new Finding { Message = $"Missing enabled scene in {source}: '{s.path}'", Severity = MessageType.Error });
                    else if (!seen.Add(s.path))
                        issues.Add(new Finding { Message = $"Duplicate enabled scene in {source}: '{s.path}'", Severity = MessageType.Warning });
                }
            }

            if (enabledCount == 0)
                issues.Add(new Finding { Message = $"Zero enabled scenes found in {source}. Add at least one scene before building.", Severity = MessageType.Error });

            if (EditorUserBuildSettings.development)
                issues.Add(new Finding { Message = "Development Build is currently ENABLED in Build Settings. Disable for production release.", Severity = MessageType.Warning });

            if (string.IsNullOrWhiteSpace(PlayerSettings.bundleVersion))
                issues.Add(new Finding { Message = "PlayerSettings.bundleVersion is empty.", Severity = MessageType.Warning });

            missingScripts = 0;
            emptyCount = 0;
            for (int s = 0; s < SceneManager.sceneCount; s++)
            {
                Scene sc = SceneManager.GetSceneAt(s);
                if (!sc.isLoaded) continue;
                GameObject[] roots = sc.GetRootGameObjects();
                for (int r = 0; r < roots.Length; r++)
                    InspectHierarchy(roots[r].transform, sc.name, issues, ref missingScripts, ref emptyCount);
            }

            // Fast Read/Write Enabled texture spot-check under Assets/ (bounded to keep rescan instant)
            rwTextures = 0;
            UnityEngine.Object firstRwTex = null;
            string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets" });
            int limit = Math.Min(texGuids.Length, 1200);
            for (int i = 0; i < limit; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(texGuids[i]);
                if (string.IsNullOrEmpty(path)) continue;
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer != null && importer.isReadable)
                {
                    rwTextures++;
                    if (firstRwTex == null)
                        firstRwTex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                }
            }

            if (rwTextures > 0)
            {
                issues.Add(new Finding
                {
                    Message = $"Found {rwTextures} texture(s) under Assets/ with Read/Write Enabled (doubles runtime RAM). Select to inspect or batch-fix in Project Health Auditor.",
                    Severity = MessageType.Warning,
                    Target = firstRwTex
                });
            }

            return issues;
        }

        private static void InspectHierarchy(Transform t, string sceneName, List<Finding> issues, ref int missingScripts, ref int emptyCount)
        {
            int m = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            if (m > 0)
            {
                missingScripts += m;
                issues.Add(new Finding
                {
                    Message = $"Scene '{sceneName}' -> '{t.name}' has {m} missing MonoBehaviour script(s).",
                    Severity = MessageType.Error,
                    Target = t.gameObject
                });
            }
            if (t.childCount == 0 && t.GetComponents<Component>().Length <= 1)
                emptyCount++;

            for (int i = 0; i < t.childCount; i++)
                InspectHierarchy(t.GetChild(i), sceneName, issues, ref missingScripts, ref emptyCount);
        }

        private void RunValidation()
        {
            findings.Clear();
            findings.AddRange(EvaluateProject(out sceneSource, out enabledScenesCount, out missingScriptObjects, out readWriteTextures, out emptyGameObjects));
            lastRun = DateTime.Now.ToString("HH:mm:ss");
            Repaint();
        }

        private string BuildSummaryText()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"# Quick Scene & Build Validation ({DateTime.Now:yyyy-MM-dd HH:mm})");
            sb.AppendLine($"- Source: {sceneSource} ({enabledScenesCount} enabled scene(s))");
            sb.AppendLine($"- Missing Scripts in Loaded Scenes: {missingScriptObjects}");
            sb.AppendLine($"- Read/Write Enabled Textures: {readWriteTextures}");
            sb.AppendLine($"- Findings: {findings.Count}");
            for (int i = 0; i < findings.Count; i++) sb.AppendLine($"  - [{findings[i].Severity}] {findings[i].Message}");
            return sb.ToString();
        }

        private static void DrawStat(string title, string val, string sub)
        {
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox, GUILayout.Height(56f)))
            {
                GUILayout.Label(title, EditorStyles.miniBoldLabel);
                GUILayout.Label(val, new GUIStyle(EditorStyles.boldLabel) { fontSize = 16 });
                GUILayout.Label(sub, EditorStyles.miniLabel);
            }
        }
    }
}
