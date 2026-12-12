using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AgenticStudio.Editor
{
    /// <summary>
    /// A bulk scene edit confined to one hierarchy root.
    /// 1. <see cref="Collect{T}"/> scans the whole open scene, keeps matches under the root and records
    ///    matches outside it as refused (so a too-broad filter is visible instead of silently applied).
    /// 2. <see cref="DryRunReport"/> lists what would change, grouped by top-level root.
    /// 3. <see cref="Apply{T}"/> changes only in-scope objects, with Undo and a rollback snapshot.
    /// </summary>
    public sealed class ScopedEdit
    {
        public string Root { get; }
        public string Label { get; }
        public RollbackLog Log { get; }

        private readonly List<string> accepted = new List<string>();
        private readonly List<string> refused = new List<string>();

        public ScopedEdit(string root, string label, string rollbackFolder = null)
        {
            Root = HierarchyPath.Normalize(root);
            if (Root.Length == 0)
                throw new ArgumentException("A ScopedEdit needs a hierarchy root, e.g. \"House2\". Whole-scene edits are not allowed.");
            if (!RootExists(Root))
                throw new ArgumentException($"Hierarchy root '{Root}' was not found in the open scenes.");
            Label = label;
            Log = new RollbackLog(label, rollbackFolder);
        }

        public bool HasRefusals => refused.Count > 0;
        public IReadOnlyList<string> Refused => refused;

        public bool InScope(Object o) => o != null && HierarchyPath.IsUnder(HierarchyPath.Of(o), Root);

        /// <summary>
        /// Finds every component of type T in the loaded scenes that matches the predicate.
        /// Returns only the ones under the root; the others are recorded as refused.
        /// </summary>
        public List<T> Collect<T>(Func<T, bool> predicate = null, bool includeInactive = true) where T : Component
        {
            var result = new List<T>();
            var all = Object.FindObjectsByType<T>(includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude,
                                                  FindObjectsSortMode.None);
            foreach (var c in all)
            {
                if (c == null || EditorUtility.IsPersistent(c)) continue;
                if (predicate != null && !predicate(c)) continue;
                string path = HierarchyPath.Of(c.transform);
                if (HierarchyPath.IsUnder(path, Root)) { result.Add(c); accepted.Add(path); }
                else refused.Add(path);
            }
            return result;
        }

        /// <summary>Text report of the collected objects, grouped by top-level root. Nothing is changed.</summary>
        public string DryRunReport(int maxPathsPerGroup = 10)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"DRY RUN '{Label}' — scope: {Root}/ — {accepted.Count} in scope, {refused.Count} refused");
            void Group(string title, List<string> paths)
            {
                foreach (var g in paths.GroupBy(HierarchyPath.TopLevel).OrderByDescending(g => g.Count()))
                {
                    sb.AppendLine($"  {title} {g.Key}/ : {g.Count()}");
                    foreach (var p in g.Take(maxPathsPerGroup)) sb.AppendLine("      " + p);
                    if (g.Count() > maxPathsPerGroup) sb.AppendLine($"      … {g.Count() - maxPathsPerGroup} more");
                }
            }
            Group("IN SCOPE", accepted);
            if (refused.Count > 0)
            {
                sb.AppendLine("  !! Matches OUTSIDE the scope were refused. If they were meant to change, the request");
                sb.AppendLine("  !! names a different zone; if not, your filter is too broad. Review before applying.");
                Group("REFUSED ", refused);
            }
            return sb.ToString();
        }

        /// <summary>Applies a change to in-scope objects only. Throws if any target is outside the root.</summary>
        public int Apply<T>(IEnumerable<T> targets, Action<T> change) where T : Object
        {
            var list = targets.Where(t => t != null).ToList();
            var outside = list.Where(t => !InScope(t)).Select(HierarchyPath.Of).ToList();
            if (outside.Count > 0)
                throw new InvalidOperationException($"ScopedEdit '{Label}': {outside.Count} target(s) outside '{Root}/', nothing applied:\n  " +
                                                    string.Join("\n  ", outside.Take(20)));
            foreach (var t in list)
            {
                Log.Snapshot(t);
                if (t is Component comp) Log.Snapshot(comp.gameObject);
                Undo.RecordObject(t, Label);
                change(t);
                EditorUtility.SetDirty(t);
            }
            MarkDirty();
            return list.Count;
        }

        /// <summary>Changes the active state of in-scope GameObjects (never deletes them).</summary>
        public int SetActive(IEnumerable<GameObject> objects, bool active)
        {
            return Apply(objects, g => g.SetActive(active));
        }

        /// <summary>Creates a GameObject under the root (or under root/relativeParent), recorded in the log.</summary>
        public GameObject CreateUnderRoot(string name, string relativeParent = null)
        {
            string parentPath = string.IsNullOrEmpty(relativeParent) ? Root : Root + "/" + HierarchyPath.Normalize(relativeParent);
            var parent = FindByPath(parentPath);
            if (parent == null) throw new ArgumentException($"Parent '{parentPath}' not found.");
            var go = new GameObject(name);
            Undo.RegisterCreatedObjectUndo(go, Label);
            go.transform.SetParent(parent, false);
            Log.RecordCreated(go);
            MarkDirty();
            return go;
        }

        private static void MarkDirty()
        {
            for (int i = 0; i < EditorSceneManager.sceneCount; i++)
            {
                var s = EditorSceneManager.GetSceneAt(i);
                if (s.isLoaded) EditorSceneManager.MarkSceneDirty(s);
            }
        }

        private static bool RootExists(string root) => FindByPath(root) != null;

        public static Transform FindByPath(string path)
        {
            path = HierarchyPath.Normalize(path);
            for (int i = 0; i < EditorSceneManager.sceneCount; i++)
            {
                var s = EditorSceneManager.GetSceneAt(i);
                if (!s.isLoaded) continue;
                foreach (var go in s.GetRootGameObjects())
                {
                    if (path == go.name) return go.transform;
                    if (path.StartsWith(go.name + "/", StringComparison.Ordinal))
                    {
                        var t = go.transform.Find(path.Substring(go.name.Length + 1));
                        if (t != null) return t;
                    }
                }
            }
            return null;
        }
    }
}
