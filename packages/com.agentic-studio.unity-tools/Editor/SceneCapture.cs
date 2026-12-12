using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace AgenticStudio.Editor
{
    /// <summary>
    /// Off-screen scene captures for agents: fixed camera positions → JPG files, so a change can be
    /// compared before/after without touching the Game view. The temporary camera is hidden and destroyed.
    /// <code>
    /// using (var cap = new SceneCapture("Captures/porch"))
    ///     cap.Shot("before_wide", new Vector3(15, 1.7f, -58), new Vector3(15, 1.5f, -74));
    /// SceneCapture.SideBySide("Captures/porch/before_wide.jpg", "Captures/porch/after_wide.jpg", "Captures/porch/cmp_wide.jpg");
    /// </code>
    /// </summary>
    public sealed class SceneCapture : IDisposable
    {
        public string Folder { get; }
        public int Width { get; }
        public int Height { get; }
        public int JpgQuality { get; set; } = 88;
        /// <summary>Optional: copy clear flags, post-processing components, etc. from the game camera.</summary>
        public Camera Template { get; set; }

        private readonly GameObject host;
        private readonly Camera cam;
        private readonly RenderTexture rt;
        public readonly List<string> Written = new List<string>();

        public SceneCapture(string folder, int width = 1280, int height = 720)
        {
            Folder = Path.GetFullPath(Path.IsPathRooted(folder) ? folder : Path.Combine(Application.dataPath, "..", folder));
            Directory.CreateDirectory(Folder);
            Width = width;
            Height = height;
            host = new GameObject("__AgenticStudio_Capture") { hideFlags = HideFlags.HideAndDontSave };
            cam = host.AddComponent<Camera>();
            cam.enabled = false;
            cam.nearClipPlane = 0.03f;
            cam.farClipPlane = 1000f;
            rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
            cam.targetTexture = rt;
        }

        /// <summary>Renders one view and writes &lt;name&gt;.jpg. Returns the file path.</summary>
        public string Shot(string name, Vector3 position, Vector3 lookAt, float fieldOfView = 60f)
        {
            if (Template != null)
            {
                cam.CopyFrom(Template);
                cam.targetTexture = rt;
                cam.enabled = false;
            }
            cam.transform.position = position;
            cam.transform.rotation = Quaternion.LookRotation((lookAt - position).normalized, Vector3.up);
            cam.fieldOfView = fieldOfView;
            cam.aspect = (float)Width / Height;
            cam.Render();

            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;

            string file = Path.Combine(Folder, name + ".jpg");
            File.WriteAllBytes(file, tex.EncodeToJPG(JpgQuality));
            Object.DestroyImmediate(tex);
            Written.Add(file);
            return file;
        }

        /// <summary>
        /// Runs <paramref name="body"/> with a temporary neutral light setup (hidden sun + flat ambient) to judge
        /// shapes and materials, then restores the scene's ambient settings and removes the sun.
        /// </summary>
        public void WithNeutralDaylight(Action body, float sunIntensity = 1.1f)
        {
            var mode = RenderSettings.ambientMode;
            var ambient = RenderSettings.ambientLight;
            var intensity = RenderSettings.ambientIntensity;
            var sunGo = new GameObject("__AgenticStudio_Sun") { hideFlags = HideFlags.HideAndDontSave };
            try
            {
                var sun = sunGo.AddComponent<Light>();
                sun.type = LightType.Directional;
                sun.intensity = sunIntensity;
                sun.shadows = LightShadows.Soft;
                sunGo.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.5f);
                body();
            }
            finally
            {
                RenderSettings.ambientMode = mode;
                RenderSettings.ambientLight = ambient;
                RenderSettings.ambientIntensity = intensity;
                Object.DestroyImmediate(sunGo);
            }
        }

        /// <summary>Writes a horizontal montage of two or more JPG/PNG images of the same height.</summary>
        public static string SideBySide(string output, params string[] images)
        {
            if (images == null || images.Length < 2) throw new ArgumentException("Need at least two images.");
            var texs = new List<Texture2D>();
            try
            {
                foreach (var f in images)
                {
                    var t = new Texture2D(2, 2, TextureFormat.RGB24, false);
                    if (!t.LoadImage(File.ReadAllBytes(f))) throw new IOException("Cannot read image " + f);
                    texs.Add(t);
                }
                int h = texs[0].height, gap = 8, w = -gap;
                foreach (var t in texs) w += t.width + gap;
                var outTex = new Texture2D(w, h, TextureFormat.RGB24, false);
                var fill = new Color32[w * h];
                for (int i = 0; i < fill.Length; i++) fill[i] = new Color32(20, 20, 20, 255);
                outTex.SetPixels32(fill);
                int x = 0;
                foreach (var t in texs)
                {
                    int ch = Mathf.Min(h, t.height);
                    outTex.SetPixels(x, 0, t.width, ch, t.GetPixels(0, 0, t.width, ch));
                    x += t.width + gap;
                }
                outTex.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output)));
                File.WriteAllBytes(output, output.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? outTex.EncodeToPNG() : outTex.EncodeToJPG(90));
                Object.DestroyImmediate(outTex);
                return output;
            }
            finally
            {
                foreach (var t in texs) Object.DestroyImmediate(t);
            }
        }

        /// <summary>Mean luminance (0–1) of an image: a cheap numeric check that a room got darker or brighter.</summary>
        public static float MeanLuminance(string image)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGB24, false);
            try
            {
                t.LoadImage(File.ReadAllBytes(image));
                var px = t.GetPixels32();
                double sum = 0;
                foreach (var p in px) sum += 0.2126 * p.r + 0.7152 * p.g + 0.0722 * p.b;
                return (float)(sum / (px.Length * 255.0));
            }
            finally { Object.DestroyImmediate(t); }
        }

        public void Dispose()
        {
            if (cam != null) cam.targetTexture = null;
            if (rt != null) { rt.Release(); Object.DestroyImmediate(rt); }
            if (host != null) Object.DestroyImmediate(host);
        }
    }
}
