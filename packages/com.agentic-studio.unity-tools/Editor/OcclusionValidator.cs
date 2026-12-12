using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AgenticStudio.Editor
{
    /// <summary>
    /// Checks that baked occlusion culling never hides something that should be visible.
    /// Each view is rendered twice, with occlusion culling on and off, and the two images are compared pixel by
    /// pixel. A correct bake gives 0 % difference: occlusion must only remove what the camera cannot see anyway.
    /// Run it after marking new occluders or rebaking, from the views players really use (inside rooms, doorways,
    /// stairs, outside looking in) and from neighbouring areas.
    /// <code>
    /// var views = new List&lt;OcclusionValidator.View&gt; {
    ///     new OcclusionValidator.View("hall", new Vector3(4, 1.6f, -10), new Vector3(10, 1.4f, -12)) };
    /// var report = OcclusionValidator.Run(views, "Captures/occlusion");
    /// Debug.Log(report.Summary());   // fails loudly if any view differs
    /// </code>
    /// The check is read-only: the scene is not modified or dirtied. It does not measure the performance gain; use
    /// the profiler counters in Play Mode for that (batches with occlusion on vs off).
    /// </summary>
    public static class OcclusionValidator
    {
        public readonly struct View
        {
            public readonly string Name;
            public readonly Vector3 Position;
            public readonly Vector3 LookAt;
            public readonly float FieldOfView;

            public View(string name, Vector3 position, Vector3 lookAt, float fieldOfView = 75f)
            {
                Name = name;
                Position = position;
                LookAt = lookAt;
                FieldOfView = fieldOfView;
            }
        }

        public sealed class Result
        {
            public string View;
            /// <summary>Share of pixels whose RGB difference exceeds the tolerance, in percent.</summary>
            public float DifferentPercent;
            public string OnImage;
            public string OffImage;
        }

        public sealed class Report
        {
            public readonly List<Result> Results = new List<Result>();
            public float MaxAllowedPercent;
            public bool Passed
            {
                get
                {
                    foreach (var r in Results)
                        if (r.DifferentPercent > MaxAllowedPercent) return false;
                    return Results.Count > 0;
                }
            }

            public string Summary()
            {
                var sb = new StringBuilder();
                sb.AppendLine(Passed
                    ? "OCCLUSION OK: no view changes when occlusion culling is enabled."
                    : "OCCLUSION FAILED: occlusion culling hides visible geometry in at least one view.");
                foreach (var r in Results)
                {
                    string flag = r.DifferentPercent > MaxAllowedPercent ? "  <-- check " + r.OnImage + " vs " + r.OffImage : "";
                    sb.AppendLine("  " + r.View + ": " + r.DifferentPercent.ToString("0.00", CultureInfo.InvariantCulture) + " % different" + flag);
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// Renders every view with occlusion culling on and off and compares them.
        /// </summary>
        /// <param name="folder">Output folder for the image pairs (relative paths are relative to the project).</param>
        /// <param name="maxAllowedPercent">Tolerance for noise (animated materials, particles). Keep it near 0.</param>
        /// <param name="template">Optional game camera to copy (clear flags, rendering path, far plane).</param>
        public static Report Run(IList<View> views, string folder, float maxAllowedPercent = 0.05f, Camera template = null,
            int width = 640, int height = 360, int channelTolerance = 40)
        {
            if (views == null || views.Count == 0) throw new ArgumentException("At least one view is required.", nameof(views));
            string dir = Path.GetFullPath(Path.IsPathRooted(folder) ? folder : Path.Combine(Application.dataPath, "..", folder));
            Directory.CreateDirectory(dir);

            var report = new Report { MaxAllowedPercent = maxAllowedPercent };
            var host = new GameObject("__AgenticStudio_OcclusionCheck") { hideFlags = HideFlags.HideAndDontSave };
            var rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            var previousActive = RenderTexture.active;
            try
            {
                var cam = host.AddComponent<Camera>();
                cam.enabled = false;
                if (template != null) cam.CopyFrom(template);
                cam.enabled = false;
                cam.targetTexture = rt;

                foreach (var v in views)
                {
                    cam.transform.position = v.Position;
                    cam.transform.rotation = Quaternion.LookRotation((v.LookAt - v.Position).normalized, Vector3.up);
                    cam.fieldOfView = v.FieldOfView;

                    var on = Render(cam, rt, tex, true);
                    string onPath = Path.Combine(dir, v.Name + "_occlusion_on.jpg");
                    File.WriteAllBytes(onPath, tex.EncodeToJPG(85));
                    var off = Render(cam, rt, tex, false);
                    string offPath = Path.Combine(dir, v.Name + "_occlusion_off.jpg");
                    File.WriteAllBytes(offPath, tex.EncodeToJPG(85));

                    int different = 0;
                    for (int i = 0; i < on.Length; i++)
                    {
                        int d = Mathf.Abs(on[i].r - off[i].r) + Mathf.Abs(on[i].g - off[i].g) + Mathf.Abs(on[i].b - off[i].b);
                        if (d > channelTolerance) different++;
                    }
                    report.Results.Add(new Result
                    {
                        View = v.Name,
                        DifferentPercent = 100f * different / on.Length,
                        OnImage = onPath,
                        OffImage = offPath
                    });
                }
            }
            finally
            {
                RenderTexture.active = previousActive;
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
                Object.DestroyImmediate(host);
            }
            return report;
        }

        private static Color32[] Render(Camera cam, RenderTexture rt, Texture2D tex, bool occlusion)
        {
            cam.useOcclusionCulling = occlusion;
            cam.Render();
            RenderTexture.active = rt;
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            return tex.GetPixels32();
        }
    }
}
