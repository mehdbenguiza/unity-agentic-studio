using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using AgenticStudio;
using AgenticStudio.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace AgenticDemo
{
    /// <summary>
    /// Live-editor demonstration of com.agentic-studio.unity-tools.
    /// Run: Unity -batchmode -projectPath <demo> -executeMethod AgenticDemo.Demo.Run -logFile <log>
    /// Writes captures, a GIF, rollback logs and results.md to the OUT folder (env AGENTIC_DEMO_OUT).
    /// </summary>
    public static class Demo
    {
        static string Out;
        static readonly StringBuilder Log = new StringBuilder();
        static int pass, fail;
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        static void L(string s) { Log.AppendLine(s); Debug.Log("[demo] " + s); }
        static void Check(bool ok, string what) { if (ok) pass++; else fail++; L((ok ? "  PASS " : "  FAIL ") + what); }

        public static void Run()
        {
            Out = Environment.GetEnvironmentVariable("AGENTIC_DEMO_OUT");
            if (string.IsNullOrEmpty(Out)) Out = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "DemoOut"));
            Directory.CreateDirectory(Out);
            int code = 0;
            try
            {
                L($"Unity {Application.unityVersion} · batchmode={Application.isBatchMode} · {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC");
                Eval03();
                LeakScan();
            }
            catch (Exception e) { fail++; L("EXCEPTION " + e); }
            finally
            {
                L($"\nRESULT: {pass} passed, {fail} failed");
                File.WriteAllText(Path.Combine(Out, "demo_log.txt"), Log.ToString());
                code = fail == 0 ? 0 : 2;
            }
            EditorApplication.Exit(code);
        }

        // ------------------------------------------------------------------ helpers
        static Material Mat(string name, Color c, float smooth = 0.25f, Color? emission = null)
        {
            Directory.CreateDirectory("Assets/Demo/Materials");
            string p = $"Assets/Demo/Materials/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, p); }
            m.color = c;
            m.SetFloat("_Glossiness", smooth);
            if (emission.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emission.Value); }
            EditorUtility.SetDirty(m);
            return m;
        }

        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material m, bool collider = true, float rotZ = 0f)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = pos;
            g.transform.localScale = size;
            g.transform.localRotation = Quaternion.Euler(0, 0, rotZ);
            g.GetComponent<MeshRenderer>().sharedMaterial = m;
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        static TextMesh Label(string text, Vector3 pos, Vector3 lookFrom, float size, Color color, Transform parent)
        {
            var g = new GameObject("Label_" + text.Split(' ')[0]);
            g.transform.SetParent(parent, false);
            g.transform.position = pos;
            g.transform.rotation = Quaternion.LookRotation(pos - lookFrom, Vector3.up);
            var t = g.AddComponent<TextMesh>();
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.font = font;
            g.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            t.text = text;
            t.fontSize = 96;
            t.characterSize = size;
            t.anchor = TextAnchor.MiddleCenter;
            t.alignment = TextAlignment.Center;
            t.color = color;
            return t;
        }

        static Camera TemplateCamera(Color bg)
        {
            var g = new GameObject("TemplateCamera");
            var c = g.AddComponent<Camera>();
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = bg;
            c.enabled = false;
            return c;
        }

        static int CountUnder(string root, Func<MeshRenderer, bool> pred) =>
            Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                  .Count(r => HierarchyPath.IsUnder(HierarchyPath.Of(r.transform), root) && pred(r));

        static Vector3 MeanRgb(string jpg)
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(jpg));
            var px = t.GetPixels32();
            double r = 0, g = 0, b = 0;
            foreach (var p in px) { r += p.r; g += p.g; b += p.b; }
            Object.DestroyImmediate(t);
            return new Vector3((float)(r / px.Length), (float)(g / px.Length), (float)(b / px.Length));
        }

        static Color32[] Pixels(string jpg, out int w, out int h)
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(jpg));
            w = t.width; h = t.height;
            var px = t.GetPixels32();
            Object.DestroyImmediate(t);
            return px;
        }

        // ------------------------------------------------------------------ eval 03
        static GameObject fencePrefab;

        static void BuildFencePrefab(Material white)
        {
            var root = new GameObject("FenceSection");
            for (int i = 0; i < 2; i++) Box("Post" + i, root.transform, new Vector3(i * 1.5f, 0.55f, 0), new Vector3(0.1f, 1.1f, 0.1f), white, false);
            Box("RailLow", root.transform, new Vector3(0.75f, 0.3f, 0), new Vector3(1.5f, 0.06f, 0.05f), white, false);
            Box("RailHigh", root.transform, new Vector3(0.75f, 0.75f, 0), new Vector3(1.5f, 0.06f, 0.05f), white, false);
            for (int i = 0; i < 6; i++)
                Box("Picket" + i, root.transform, new Vector3(0.18f + i * 0.23f, 0.48f, -0.04f), new Vector3(0.09f, 0.95f, 0.025f), white, false);
            Directory.CreateDirectory("Assets/Demo");
            fencePrefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Demo/FenceSection.prefab");
            Object.DestroyImmediate(root);
        }

        static void FenceRun(Transform parent, Vector3 start, Vector3 dir, int count)
        {
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg - 90f;
            for (int i = 0; i < count; i++)
            {
                var s = (GameObject)PrefabUtility.InstantiatePrefab(fencePrefab, parent);
                s.name = $"FenceSection_{parent.childCount:00}";
                s.transform.localPosition = start + dir.normalized * (1.5f * i);
                s.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            }
        }

        static void House(string name, float x, Material wall, Material roof, Material trim, Material window)
        {
            var root = new GameObject(name).transform;
            root.position = new Vector3(x, 0, 0);
            Box("Body", root, new Vector3(0, 1.6f, 0), new Vector3(6f, 3.2f, 5f), wall);
            Box("RoofL", root, new Vector3(-1.55f, 4.0f, 0), new Vector3(3.6f, 0.18f, 5.4f), roof, true, 32f);
            Box("RoofR", root, new Vector3(1.55f, 4.0f, 0), new Vector3(3.6f, 0.18f, 5.4f), roof, true, -32f);
            Box("Gable", root, new Vector3(0, 3.35f, 0), new Vector3(3.6f, 0.3f, 4.9f), wall);
            Box("Door", root, new Vector3(0, 1.0f, -2.52f), new Vector3(1.0f, 2.0f, 0.06f), trim);
            Box("WindowL", root, new Vector3(-1.9f, 1.7f, -2.52f), new Vector3(1.1f, 1.0f, 0.05f), window);
            Box("WindowR", root, new Vector3(1.9f, 1.7f, -2.52f), new Vector3(1.1f, 1.0f, 0.05f), window);
            var fence = new GameObject("Fence").transform;
            fence.SetParent(root, false);
            FenceRun(fence, new Vector3(-4.5f, 0, -5.5f), Vector3.right, 6);   // front
            FenceRun(fence, new Vector3(-4.5f, 0, 4.0f), Vector3.back, 6);     // left side
            FenceRun(fence, new Vector3(4.5f, 0, -5.5f), Vector3.forward, 6);  // right side
        }

        static void Eval03()
        {
            L("\n== EVAL 03 — scoped bulk edit: \"Give the fence of HouseB a dark green painted look. Don't touch anything else.\"");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var white = Mat("FenceWhite", new Color(0.93f, 0.93f, 0.9f));
            var green = Mat("FenceGreen", new Color(0.09f, 0.27f, 0.16f), 0.45f);
            var grass = Mat("Grass", new Color(0.32f, 0.45f, 0.24f), 0.05f);
            var road = Mat("Road", new Color(0.22f, 0.22f, 0.24f), 0.1f);
            BuildFencePrefab(white);

            var env = new GameObject("Environment").transform;
            Box("Ground", env, new Vector3(0, -0.05f, 0), new Vector3(60, 0.1f, 40), grass);
            Box("Road", env, new Vector3(0, -0.02f, -9.5f), new Vector3(60, 0.06f, 4), road);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.transform.SetParent(env, false);
            sun.type = LightType.Directional; sun.intensity = 1.15f; sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.52f, 0.55f, 0.6f);

            var window = Mat("Window", new Color(0.12f, 0.16f, 0.22f), 0.9f);
            House("HouseA", -8f, Mat("WallA", new Color(0.86f, 0.78f, 0.62f)), Mat("RoofA", new Color(0.35f, 0.18f, 0.14f)), Mat("TrimA", new Color(0.3f, 0.2f, 0.12f)), window);
            House("HouseB", 8f, Mat("WallB", new Color(0.55f, 0.62f, 0.68f)), Mat("RoofB", new Color(0.2f, 0.22f, 0.26f)), Mat("TrimB", new Color(0.85f, 0.85f, 0.82f)), window);
            var street = new GameObject("Street").transform;
            var sf = new GameObject("StreetFence").transform; sf.SetParent(street, false);
            FenceRun(sf, new Vector3(-15f, 0, -12.2f), Vector3.right, 20);

            var camPos = new Vector3(0, 10.5f, -27f);
            var overlay = new GameObject("DemoOverlay").transform;
            var status = Label("", new Vector3(0, 9.3f, -13f), camPos, 0.05f, Color.white, overlay);
            Label("HouseA", new Vector3(-8f, 5.6f, 0), camPos, 0.075f, new Color(1f, 0.95f, 0.8f), overlay);
            Label("HouseB  (target)", new Vector3(8f, 5.6f, 0), camPos, 0.075f, new Color(0.75f, 1f, 0.8f), overlay);
            Label("Street", new Vector3(-12.5f, 1.8f, -12.2f), camPos, 0.065f, new Color(1f, 0.95f, 0.8f), overlay);

            Directory.CreateDirectory("Assets/Demo");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Demo/Eval03.unity");
            AssetDatabase.SaveAssets();

            var tmpl = TemplateCamera(new Color(0.55f, 0.68f, 0.82f));
            string dir = Path.Combine(Out, "eval03");
            var gifFrames = new List<string>();
            var look = new Vector3(0, 1.2f, -3f);

            using var cap = new SceneCapture(dir, 1280, 720) { Template = tmpl };
            using var gif = new SceneCapture(Path.Combine(dir, "gif"), 800, 450) { Template = tmpl, JpgQuality = 100 };
            void Shots(string phase, bool closeups)
            {
                cap.Shot(phase + "_wide", camPos, look, 52);
                gifFrames.Add(gif.Shot($"{gifFrames.Count:00}_{phase}", camPos, look, 52));
                if (!closeups) return;
                cap.Shot(phase + "_houseA", new Vector3(-8f, 2.6f, -13f), new Vector3(-8f, 1.0f, -3f), 50);
                cap.Shot(phase + "_houseB", new Vector3(8f, 2.6f, -13f), new Vector3(8f, 1.0f, -3f), 50);
            }

            // 1. Before
            int naiveTotal = CountUnder("", r => r.sharedMaterial == white);
            int whiteA = CountUnder("HouseA", r => r.sharedMaterial == white);
            int whiteB = CountUnder("HouseB", r => r.sharedMaterial == white);
            int whiteS = CountUnder("Street", r => r.sharedMaterial == white);
            L($"Scene: one FenceSection prefab used by HouseA ({whiteA} renderers), HouseB ({whiteB}) and Street ({whiteS}).");
            L($"A naive filter (material == FenceWhite) matches {naiveTotal} renderers in 3 zones — the real incident.");
            status.text = "1 / 4   BEFORE\ntask: \"paint HouseB's fence dark green, touch nothing else\"";
            Shots("1_before", true);

            // 2. Dry run with the scope guard
            var edit = new ScopedEdit("HouseB", "paint HouseB fence dark green", Path.Combine(Out, "rollback"));
            var targets = edit.Collect<MeshRenderer>(r => r.sharedMaterial == white);
            string report = edit.DryRunReport(4);
            File.WriteAllText(Path.Combine(dir, "dry_run.txt"), report);
            L(report);
            Check(targets.Count == whiteB, $"dry run keeps exactly HouseB's {whiteB} renderers (got {targets.Count})");
            Check(edit.Refused.Count == whiteA + whiteS, $"dry run lists HouseA + Street matches as REFUSED ({edit.Refused.Count})");
            Check(edit.Refused.All(p => !p.StartsWith("HouseB/")), "nothing under HouseB is refused");
            status.text = $"2 / 4   DRY RUN  (nothing changed yet)\nin scope: {targets.Count} (HouseB)     refused: {edit.Refused.Count} (HouseA, Street)";
            Shots("2_dryrun", false);

            // Guard behaviour
            var outsider = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).First(r => HierarchyPath.IsUnder(HierarchyPath.Of(r.transform), "HouseA") && r.sharedMaterial == white);
            bool threw = false;
            try { edit.Apply(new[] { outsider }, r => r.sharedMaterial = green); } catch (InvalidOperationException) { threw = true; }
            Check(threw && outsider.sharedMaterial == white, "Apply() on a HouseA renderer throws and changes nothing");
            bool emptyRoot = false; try { new ScopedEdit("", "x"); } catch (ArgumentException) { emptyRoot = true; }
            Check(emptyRoot, "a ScopedEdit without a root is rejected");
            bool missingRoot = false; try { new ScopedEdit("HouseC", "x"); } catch (ArgumentException) { missingRoot = true; }
            Check(missingRoot, "a ScopedEdit on a root that does not exist is rejected");

            // 3. Apply + rollback log
            int changed = edit.Apply(targets, r => r.sharedMaterial = green);
            string logPath = edit.Log.Save();
            L($"Applied to {changed} renderers. Rollback log: {Path.GetFileName(logPath)} ({edit.Log.Count} entries)");
            Check(CountUnder("HouseB", r => r.sharedMaterial == green) == whiteB, "every HouseB fence renderer is now green");
            Check(CountUnder("HouseA", r => r.sharedMaterial == white) == whiteA, "HouseA fence untouched");
            Check(CountUnder("Street", r => r.sharedMaterial == white) == whiteS, "Street fence untouched");
            Check(CountUnder("", r => r.sharedMaterial == green) == whiteB, "no green renderer outside HouseB");
            var prefabRenderers = fencePrefab.GetComponentsInChildren<MeshRenderer>(true);
            Check(prefabRenderers.All(r => r.sharedMaterial == white), "the shared prefab asset itself is unchanged (instances only)");
            Check(edit.Log.entries.Count(e => e.kind == "modified" && e.type.EndsWith("MeshRenderer")) == whiteB, "rollback log holds one snapshot per changed renderer");
            status.text = $"3 / 4   APPLIED to HouseB only\n{changed} renderers changed  ·  rollback log: {edit.Log.Count} snapshots";
            Shots("3_applied", true);

            var lumABefore = SceneCapture.MeanLuminance(Path.Combine(dir, "1_before_houseA.jpg"));
            var lumAAfter = SceneCapture.MeanLuminance(Path.Combine(dir, "3_applied_houseA.jpg"));
            var lumBBefore = SceneCapture.MeanLuminance(Path.Combine(dir, "1_before_houseB.jpg"));
            var lumBAfter = SceneCapture.MeanLuminance(Path.Combine(dir, "3_applied_houseB.jpg"));
            L($"Mean luminance  HouseA view: {lumABefore.ToString("0.0000", Inv)} -> {lumAAfter.ToString("0.0000", Inv)}   HouseB view: {lumBBefore.ToString("0.0000", Inv)} -> {lumBAfter.ToString("0.0000", Inv)}");
            Check(Mathf.Abs(lumAAfter - lumABefore) < 0.002f, "neighbour view (HouseA) is pixel-stable: luminance delta < 0.002");
            Check(lumBBefore - lumBAfter > 0.01f, "target view (HouseB) got darker, as dark green paint should");

            // 4. Rollback from the JSON log (as if the user disliked the result later)
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            string restore = RollbackLog.Load(logPath).Restore();
            L(restore);
            Check(CountUnder("HouseB", r => r.sharedMaterial == white) == whiteB, "after Restore(): HouseB fence is white again");
            Check(CountUnder("", r => r.sharedMaterial == green) == 0, "after Restore(): no green renderer left anywhere");
            status.text = "4 / 4   ROLLED BACK from the JSON log\nscene identical to step 1";
            Shots("4_rolledback", false);

            SceneCapture.SideBySide(Path.Combine(dir, "compare_houseB.jpg"), Path.Combine(dir, "1_before_houseB.jpg"), Path.Combine(dir, "3_applied_houseB.jpg"));
            SceneCapture.SideBySide(Path.Combine(dir, "compare_houseA_neighbour.jpg"), Path.Combine(dir, "1_before_houseA.jpg"), Path.Combine(dir, "3_applied_houseA.jpg"));

            var frames = new List<Color32[]>(); int w = 0, h = 0;
            foreach (var f in gifFrames) frames.Add(Pixels(f, out w, out h));
            GifWriter.Write(Path.Combine(Out, "scoped-edit-demo.gif"), frames, w, h, new List<int> { 260, 300, 300, 300 });
            L("GIF written: scoped-edit-demo.gif");
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }

        // ------------------------------------------------------------------ light-leak scan
        static void Room(Transform parent, float y0, float h, Material wall, Material floor, string id)
        {
            var r = new GameObject(id).transform;
            r.SetParent(parent, false);
            Box("Floor", r, new Vector3(0, y0 - 0.1f, 0), new Vector3(6.4f, 0.2f, 6.4f), floor);
            Box("WallN", r, new Vector3(0, y0 + h / 2, 3.1f), new Vector3(6.4f, h, 0.2f), wall);
            Box("WallS", r, new Vector3(0, y0 + h / 2, -3.1f), new Vector3(6.4f, h, 0.2f), wall);
            Box("WallE", r, new Vector3(3.1f, y0 + h / 2, 0), new Vector3(0.2f, h, 6.4f), wall);
            Box("WallW", r, new Vector3(-3.1f, y0 + h / 2, 0), new Vector3(0.2f, h, 6.4f), wall);
            var vol = new GameObject(id + "_Volume");
            vol.transform.SetParent(r, false);
            vol.transform.localPosition = new Vector3(0, y0 + h / 2, 0);
            var box = vol.AddComponent<BoxCollider>();
            box.isTrigger = true; box.size = new Vector3(6f, h, 6f);
            vol.layer = 2;
            vol.AddComponent<RoomVolume>();
            var so = new SerializedObject(vol.GetComponent<RoomVolume>()); so.FindProperty("roomId").stringValue = id; so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void LeakScan()
        {
            L("\n== LIGHT-LEAK SCAN — red light upstairs, unshadowed, above a bathroom");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var b = new GameObject("Building").transform;
            var tile = Mat("Tile", new Color(0.82f, 0.82f, 0.8f), 0.6f);
            var plaster = Mat("Plaster", new Color(0.78f, 0.77f, 0.74f), 0.1f);
            Room(b, 0f, 2.8f, plaster, tile, "Bathroom");
            Room(b, 3.0f, 2.8f, plaster, Mat("Wood", new Color(0.45f, 0.32f, 0.22f), 0.2f), "Darkroom");
            Box("Roof", b, new Vector3(0, 5.9f, 0), new Vector3(6.4f, 0.2f, 6.4f), plaster);

            var red = new GameObject("DarkroomRedLight").AddComponent<Light>();
            red.transform.SetParent(b, false);
            red.transform.localPosition = new Vector3(0.8f, 3.35f, 0.6f);
            red.type = LightType.Point; red.color = new Color(1f, 0.08f, 0.05f); red.range = 6f; red.intensity = 3.2f; red.shadows = LightShadows.None;
            var lamp = new GameObject("BathroomLamp").AddComponent<Light>();
            lamp.transform.SetParent(b, false);
            lamp.transform.localPosition = new Vector3(0, 2.45f, 0);
            lamp.type = LightType.Point; lamp.color = new Color(1f, 0.93f, 0.82f); lamp.range = 6f; lamp.intensity = 1.8f; lamp.shadows = LightShadows.None;
            var shade = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shade.name = "LampGlobe"; shade.transform.SetParent(b, false);
            shade.transform.localPosition = lamp.transform.localPosition; shade.transform.localScale = Vector3.one * 0.32f;
            shade.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.TwoSided; // a real shade has thickness: it blocks its own light
            shade.GetComponent<MeshRenderer>().sharedMaterial = Mat("Globe", new Color(1f, 0.97f, 0.9f), 0.8f, new Color(0.9f, 0.85f, 0.7f));
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.03f, 0.03f, 0.035f);
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Demo/LightLeak.unity");
            Physics.SyncTransforms();

            var report = LightLeakScanner.Scan("Building", 900, 0.015f);
            File.WriteAllText(Path.Combine(Out, "leak_scan.txt"), report.Summary());
            L(report.Summary());
            var redLeak = report.Leaks.FirstOrDefault(l => l.Light == red);
            Check(redLeak != null && redLeak.SourceRoom == "Darkroom" && redLeak.ReachedRooms.ContainsKey("Bathroom"), "scanner reports the red Darkroom light reaching the Bathroom");

            string dir = Path.Combine(Out, "leak");
            var tmpl = TemplateCamera(Color.black);
            using var cap = new SceneCapture(dir, 1280, 720) { Template = tmpl };
            var cp = new Vector3(-2.4f, 1.6f, -2.5f); var lk = new Vector3(1.2f, 0.4f, 1.8f);
            cap.Shot("1_leak", cp, lk, 75);

            // Fix step A: shadows on every unshadowed point light in scope (what a naive fix does)
            var edit = new ScopedEdit("Building", "stop light leaks", Path.Combine(Out, "rollback"));
            var lights = edit.Collect<Light>(l => l.type == LightType.Point && l.shadows == LightShadows.None);
            edit.Apply(lights, l => { l.shadows = LightShadows.Hard; l.shadowResolution = LightShadowResolution.Low; l.shadowNearPlane = 0.1f; });
            cap.Shot("2_shadows_only", cp, lk, 75);
            // Fix step B: fixtures that enclose a light must not shadow it
            var fixtures = edit.Collect<MeshRenderer>(r => lights.Any(l => r.bounds.Contains(l.transform.position)));
            edit.Apply(fixtures, r => r.shadowCastingMode = ShadowCastingMode.Off);
            cap.Shot("3_fixed", cp, lk, 75);
            edit.Log.Save();
            L($"Fix: {lights.Count} lights -> Hard shadows, {fixtures.Count} enclosing fixture(s) -> cast shadows Off.");

            Vector3 a = MeanRgb(Path.Combine(dir, "1_leak.jpg")), s = MeanRgb(Path.Combine(dir, "2_shadows_only.jpg")), f = MeanRgb(Path.Combine(dir, "3_fixed.jpg"));
            string F(Vector3 v) => $"R {v.x.ToString("0.0", Inv)} G {v.y.ToString("0.0", Inv)} B {v.z.ToString("0.0", Inv)}";
            L($"Bathroom view mean RGB  leak: {F(a)} | shadows only: {F(s)} | fixed: {F(f)}");
            Check(a.x - a.y > 8f, "before: the bathroom is visibly red (R - G > 8)");
            Check(f.x - f.y < (a.x - a.y) * 0.35f, "after: red cast reduced by more than 65%");
            Check(f.y > s.y * 1.5f, "excluding the globe from shadows restores the bathroom lamp (G channel x1.5 vs shadows-only)");
            var rescan = LightLeakScanner.Scan("Building", 900, 0.015f);
            Check(rescan.LightsScanned == 0, "rescan: no unshadowed light left in scope");
            SceneCapture.SideBySide(Path.Combine(dir, "compare_leak.jpg"), Path.Combine(dir, "1_leak.jpg"), Path.Combine(dir, "2_shadows_only.jpg"), Path.Combine(dir, "3_fixed.jpg"));
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }
    }
}
