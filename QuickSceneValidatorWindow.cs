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
        private readonly List<string> findings = new List<string>();
        private Vector2 scroll;
        private string sceneSource = "Global Build Settings";
        private int enabledScenesCount;
        private int missingScriptObjects;
        private int emptyGameObjects;
        private string lastRun = "-";

        [MenuItem("Tools/Meruto Labs/Quick Scene & Build Validator (Free)", priority = 90)]
        public static void ShowWindow()
        {
            var win = GetWindow<QuickSceneValidatorWindow>("Quick Scene Validator");
            win.minSize = new Vector2(560f, 420f);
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
                GUILayout.Label("Meruto Labs  ·  Quick Scene & Build Validator (Free)", EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Rescan", EditorStyles.toolbarButton, GUILayout.Width(72f)))
                    RunValidation();
                if (GUILayout.Button("Copy Checklist", EditorStyles.toolbarButton, GUILayout.Width(100f)))
                    EditorGUIUtility.systemCopyBuffer = BuildSummaryText();
            }

            EditorGUILayout.Space(6f);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(8f);
                DrawStat("Build Scenes", enabledScenesCount.ToString(), sceneSource);
                DrawStat("Missing Scripts", missingScriptObjects.ToString(), "In loaded scenes");
                DrawStat("Findings", findings.Count.ToString(), $"Last scan: {lastRun}");
                GUILayout.Space(8f);
            }

            EditorGUILayout.Space(6f);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (findings.Count == 0)
            {
                EditorGUILayout.HelpBox("All quick pre-build checks passed! Zero scene or build-list warnings.", MessageType.Info);
            }
            else
            {
                for (int i = 0; i < findings.Count; i++)
                {
                    EditorGUILayout.HelpBox(findings[i], MessageType.Warning);
                }
            }
            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space(4f);
            using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
            {
                GUILayout.Label("Need Full Texture/Audio RAM Audits, 1-Click Batch Fix & Unused Asset Cleaning?", EditorStyles.miniBoldLabel);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button("Project Health Auditor ($14)", GUILayout.Height(24f)))
                        Application.OpenURL("https://mertskz.gumroad.com/l/fwpdql");
                    if (GUILayout.Button("Build Size Cleaner ($19)", GUILayout.Height(24f)))
                        Application.OpenURL("https://mertskz.gumroad.com/l/gzwiev");
                    if (GUILayout.Button("All Meruto Labs Tools", GUILayout.Height(24f)))
                        Application.OpenURL("https://mertskz.gumroad.com");
                }
            }
        }

        public static List<string> EvaluateProject(out string source, out int enabledCount, out int missingScripts, out int emptyCount)
        {
            var issues = new List<string>();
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
                        issues.Add($"Missing enabled scene in {source}: '{s.path}'");
                    else if (!seen.Add(s.path))
                        issues.Add($"Duplicate enabled scene in {source}: '{s.path}'");
                }
            }

            if (enabledCount == 0)
                issues.Add($"Zero enabled scenes found in {source}. Add at least one scene before building.");

            if (EditorUserBuildSettings.development)
                issues.Add("Development Build is currently ENABLED in Build Settings. Disable for production release.");

            if (string.IsNullOrWhiteSpace(PlayerSettings.bundleVersion))
                issues.Add("PlayerSettings.bundleVersion is empty.");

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

            return issues;
        }

        private static void InspectHierarchy(Transform t, string sceneName, List<string> issues, ref int missingScripts, ref int emptyCount)
        {
            int m = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            if (m > 0)
            {
                missingScripts += m;
                issues.Add($"Scene '{sceneName}' -> '{t.name}' has {m} missing MonoBehaviour script(s).");
            }
            if (t.childCount == 0 && t.GetComponents<Component>().Length <= 1)
                emptyCount++;

            for (int i = 0; i < t.childCount; i++)
                InspectHierarchy(t.GetChild(i), sceneName, issues, ref missingScripts, ref emptyCount);
        }

        private void RunValidation()
        {
            findings.Clear();
            findings.AddRange(EvaluateProject(out sceneSource, out enabledScenesCount, out missingScriptObjects, out emptyGameObjects));
            lastRun = DateTime.Now.ToString("HH:mm:ss");
            Repaint();
        }

        private string BuildSummaryText()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"# Quick Scene & Build Validation ({DateTime.Now:yyyy-MM-dd HH:mm})");
            sb.AppendLine($"- Source: {sceneSource} ({enabledScenesCount} enabled scene(s))");
            sb.AppendLine($"- Missing Scripts in Loaded Scenes: {missingScriptObjects}");
            sb.AppendLine($"- Findings: {findings.Count}");
            for (int i = 0; i < findings.Count; i++) sb.AppendLine($"  - {findings[i]}");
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
