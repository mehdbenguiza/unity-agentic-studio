using UnityEngine;

namespace AgenticStudio.Editor
{
    /// <summary>Hierarchy path helpers shared by the tools ("Root/Child/Leaf").</summary>
    public static class HierarchyPath
    {
        public static string Of(Transform t)
        {
            if (t == null) return string.Empty;
            string s = t.name;
            while (t.parent != null)
            {
                t = t.parent;
                s = t.name + "/" + s;
            }
            return s;
        }

        public static string Of(Object o)
        {
            if (o is Component c) return Of(c.transform);
            if (o is GameObject g) return Of(g.transform);
            return o != null ? o.name : string.Empty;
        }

        /// <summary>Normalises "House2/" or "/House2" to "House2".</summary>
        public static string Normalize(string root)
        {
            return (root ?? string.Empty).Trim().Trim('/');
        }

        /// <summary>True when <paramref name="path"/> is the root itself or below it.</summary>
        public static bool IsUnder(string path, string root)
        {
            root = Normalize(root);
            if (root.Length == 0) return true;
            return path == root || path.StartsWith(root + "/", System.StringComparison.Ordinal);
        }

        /// <summary>First segment of a path ("House2/Floor1/Door" → "House2").</summary>
        public static string TopLevel(string path)
        {
            int i = path.IndexOf('/');
            return i < 0 ? path : path.Substring(0, i);
        }
    }
}
