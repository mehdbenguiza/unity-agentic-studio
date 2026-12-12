using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace AgenticStudio.Editor
{
    /// <summary>
    /// Read-only scan for light passing between rooms. In the Built-in pipeline (and for unshadowed
    /// lights in URP) a light without shadows lights every surface in its range, walls notwithstanding.
    /// For each point/spot light without shadows, rays are cast from the light; the first surface each ray
    /// hits is assigned to the <see cref="RoomVolume"/> that contains it. Surfaces in a room other than the
    /// light's own room, which the unshadowed light would still reach through walls, are reported as leaks.
    /// </summary>
    public static class LightLeakScanner
    {
        public sealed class Leak
        {
            public Light Light;
            public string LightPath;
            public string SourceRoom;
            /// <summary>Rooms behind the first occluder that the light still reaches, with an estimated intensity.</summary>
            public Dictionary<string, float> ReachedRooms = new Dictionary<string, float>();
        }

        public sealed class Report
        {
            public readonly List<Leak> Leaks = new List<Leak>();
            public int LightsScanned;
            public int LightsWithoutRoom;

            public string Summary()
            {
                var sb = new StringBuilder();
                sb.AppendLine($"Light-leak scan: {LightsScanned} unshadowed lights, {Leaks.Count} leaking, {LightsWithoutRoom} outside every RoomVolume.");
                foreach (var l in Leaks.OrderByDescending(l => l.ReachedRooms.Values.Max()))
                {
                    string rooms = string.Join(", ", l.ReachedRooms.OrderByDescending(kv => kv.Value)
                                                                  .Select(kv => kv.Key + " (" + kv.Value.ToString("0.000", CultureInfo.InvariantCulture) + ")"));
                    sb.AppendLine($"  {l.LightPath}  [{l.SourceRoom}] → {rooms}");
                }
                return sb.ToString();
            }
        }

        /// <param name="rootPath">Hierarchy root to scan (e.g. "House2"); empty = every loaded light.</param>
        /// <param name="raysPerLight">Fibonacci-sphere directions per light.</param>
        /// <param name="threshold">Minimum estimated intensity at a surface to count as a leak.</param>
        public static Report Scan(string rootPath = "", int raysPerLight = 600, float threshold = 0.015f)
        {
            var report = new Report();
            var rooms = Object.FindObjectsByType<RoomVolume>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            var lights = Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(l => l.enabled && (l.type == LightType.Point || l.type == LightType.Spot) && l.shadows == LightShadows.None)
                .Where(l => HierarchyPath.IsUnder(HierarchyPath.Of(l.transform), rootPath))
                .ToList();
            report.LightsScanned = lights.Count;

            var dirs = FibonacciSphere(raysPerLight);
            int i = 0;
            foreach (var light in lights)
            {
                if (EditorUtility.DisplayCancelableProgressBar("Light-leak scan", HierarchyPath.Of(light.transform), (float)i++ / lights.Count)) break;
                Vector3 origin = light.transform.position;
                string source = RoomOf(rooms, origin);
                if (source == null) { report.LightsWithoutRoom++; continue; }

                var leak = new Leak { Light = light, LightPath = HierarchyPath.Of(light.transform), SourceRoom = source };
                foreach (var d in dirs)
                {
                    if (light.type == LightType.Spot && Vector3.Angle(light.transform.forward, d) > light.spotAngle * 0.5f) continue;
                    // Walk through successive surfaces: everything after the first hit would be shadowed if shadows were on.
                    Vector3 o = origin;
                    float travelled = 0f;
                    bool first = true;
                    for (int hop = 0; hop < 4 && travelled < light.range; hop++)
                    {
                        if (!Physics.Raycast(o, d, out var hit, light.range - travelled, ~0, QueryTriggerInteraction.Ignore)) break;
                        travelled += hit.distance;
                        if (!first)
                        {
                            string room = RoomOf(rooms, hit.point - d * 0.05f);
                            if (room != null && room != source)
                            {
                                float att = Attenuation(travelled, light.range) * light.intensity * Mathf.Max(0f, Vector3.Dot(hit.normal, -d));
                                if (att >= threshold)
                                {
                                    leak.ReachedRooms.TryGetValue(room, out float prev);
                                    leak.ReachedRooms[room] = Mathf.Max(prev, att);
                                }
                            }
                        }
                        first = false;
                        o = hit.point + d * 0.02f;
                        travelled += 0.02f;
                    }
                }
                if (leak.ReachedRooms.Count > 0) report.Leaks.Add(leak);
            }
            EditorUtility.ClearProgressBar();
            return report;
        }

        private static string RoomOf(RoomVolume[] rooms, Vector3 p)
        {
            foreach (var r in rooms) if (r != null && r.Contains(p)) return r.RoomId;
            return null;
        }

        // Approximation of the Built-in pipeline's point-light falloff (normalised to range).
        private static float Attenuation(float distance, float range)
        {
            float x = Mathf.Clamp01(distance / range);
            return 1f / (1f + 25f * x * x) * (1f - x);
        }

        private static List<Vector3> FibonacciSphere(int n)
        {
            var list = new List<Vector3>(n);
            float golden = Mathf.PI * (3f - Mathf.Sqrt(5f));
            for (int k = 0; k < n; k++)
            {
                float y = 1f - (k + 0.5f) * 2f / n;
                float r = Mathf.Sqrt(1f - y * y);
                float t = golden * k;
                list.Add(new Vector3(Mathf.Cos(t) * r, y, Mathf.Sin(t) * r));
            }
            return list;
        }

        [MenuItem("Tools/Agentic Studio/Scan Light Leaks (selection root)")]
        private static void ScanMenu()
        {
            string root = Selection.activeTransform != null ? HierarchyPath.Of(Selection.activeTransform) : string.Empty;
            Debug.Log(Scan(root).Summary());
        }
    }
}
