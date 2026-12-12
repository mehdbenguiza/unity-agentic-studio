using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AgenticStudio.Editor
{
    /// <summary>
    /// JSON rollback log for agent scene edits. Before an object is changed, its serialized state is
    /// snapshotted (EditorJsonUtility). Created objects are recorded so they can be removed again.
    /// The log lives outside Library/ and survives editor restarts, unlike the Undo stack.
    /// </summary>
    [Serializable]
    public sealed class RollbackLog
    {
        [Serializable]
        public sealed class Entry
        {
            public string kind;        // "modified" | "created"
            public string globalId;    // GlobalObjectId string
            public string type;
            public string path;        // hierarchy path at snapshot time (for humans)
            public string json;        // serialized state before the change ("modified" only)
        }

        public string label;
        public string scenePath;
        public string createdUtc;
        public List<Entry> entries = new List<Entry>();

        [NonSerialized] private readonly HashSet<string> snapshotted = new HashSet<string>();
        [NonSerialized] public string FilePath;

        public RollbackLog(string label, string folder = null)
        {
            this.label = label;
            scenePath = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            createdUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            folder = string.IsNullOrEmpty(folder) ? DefaultFolder : folder;
            string safe = string.Join("_", label.Split(Path.GetInvalidFileNameChars())).Replace(' ', '_');
            FilePath = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + safe + ".json");
        }

        /// <summary>Default folder: &lt;project&gt;/AgentRollback (outside Assets, so Unity does not import it).</summary>
        public static string DefaultFolder => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "AgentRollback"));

        public int Count => entries.Count;

        /// <summary>Snapshot an object once, before its first change.</summary>
        public void Snapshot(Object obj)
        {
            if (obj == null) return;
            string id = GlobalObjectId.GetGlobalObjectIdSlow(obj).ToString();
            if (!snapshotted.Add(id)) return;
            entries.Add(new Entry
            {
                kind = "modified",
                globalId = id,
                type = obj.GetType().FullName,
                path = HierarchyPath.Of(obj),
                json = EditorJsonUtility.ToJson(obj)
            });
        }

        public void RecordCreated(GameObject go)
        {
            if (go == null) return;
            entries.Add(new Entry
            {
                kind = "created",
                globalId = GlobalObjectId.GetGlobalObjectIdSlow(go).ToString(),
                type = typeof(GameObject).FullName,
                path = HierarchyPath.Of(go)
            });
        }

        public string Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, JsonUtility.ToJson(this, true));
            return FilePath;
        }

        public static RollbackLog Load(string file)
        {
            var log = JsonUtility.FromJson<RollbackLog>(File.ReadAllText(file));
            log.FilePath = file;
            return log;
        }

        /// <summary>
        /// Restores every modified object to its snapshot and removes the objects this log created.
        /// Undo-registered, so the restore itself can be undone. Returns a human-readable summary.
        /// Note: objects created by the edit are only matched by GlobalObjectId once the scene was saved
        /// after the edit; unsaved created objects are reported as "not found".
        /// </summary>
        public string Restore()
        {
            int restored = 0, removed = 0, missing = 0;
            var notes = new List<string>();
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                var e = entries[i];
                Object obj = null;
                if (GlobalObjectId.TryParse(e.globalId, out var gid))
                    obj = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(gid);
                if (obj == null) { missing++; notes.Add("not found: " + e.path); continue; }

                if (e.kind == "created")
                {
                    Undo.DestroyObjectImmediate(obj);
                    removed++;
                }
                else
                {
                    Undo.RecordObject(obj, "Rollback " + label);
                    EditorJsonUtility.FromJsonOverwrite(e.json, obj);
                    EditorUtility.SetDirty(obj);
                    restored++;
                }
            }
            Undo.CollapseUndoOperations(group);
            UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
            return $"Rollback '{label}': {restored} restored, {removed} created objects removed, {missing} not found." +
                   (notes.Count > 0 ? "\n  " + string.Join("\n  ", notes) : string.Empty);
        }

        [MenuItem("Tools/Agentic Studio/Restore From Rollback Log…")]
        private static void RestoreMenu()
        {
            string file = EditorUtility.OpenFilePanel("Rollback log", DefaultFolder, "json");
            if (string.IsNullOrEmpty(file)) return;
            Debug.Log(Load(file).Restore());
        }
    }
}
