using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;

namespace Beatsprint.Editor
{
    // A request in Temp allows local automation without changing the user's open scene.
    [InitializeOnLoad]
    public sealed class PrototypeSceneBuilder : EditorWindow
    {
        const string Root = "Assets/_Beatsprint";
        public const string ScenePath = Root + "/Scenes/Prototype_01.unity";
        const string Request = "Temp/BeatsprintBuild.request";
        [SerializeField] float bpm = 120, phaseOffsetSeconds;
        static bool importing;
        static PrototypeSceneBuilder() { EditorApplication.update += CheckRequest; }
        static void CheckRequest()
        {
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EnsureTextResources()) return;
            File.Delete(Request);
            try { Build(120, 0); File.WriteAllText("Temp/BeatsprintBuild.result", "PASS: compiled and generated " + ScenePath); }
            catch (Exception e) { Debug.LogException(e); File.WriteAllText("Temp/BeatsprintBuild.result", "FAIL: " + e); }
        }
        [MenuItem("Tools/Beatsprint/Build Prototype Scene")]
        static void ShowBuilder() { GetWindow<PrototypeSceneBuilder>("BEATSPRINT Phase 01"); }
        void OnGUI()
        {
            GUILayout.Label("Deterministic three-lane prototype", EditorStyles.boldLabel);
            bpm = EditorGUILayout.FloatField("BPM", bpm);
            phaseOffsetSeconds = EditorGUILayout.FloatField("Phase offset (seconds)", phaseOffsetSeconds);
            EditorGUILayout.HelpBox("Rebuild after changing BPM or phase. Uses 120 beats at trot speed 6. Existing user scenes are preserved. Generated scene is replaced only if it carries our generator marker.", MessageType.Info);
            if (GUILayout.Button("Build / Rebuild Prototype Scene"))
            {
                if (EnsureTextResources()) Build(Mathf.Clamp(bpm, 90, 160), Mathf.Clamp(phaseOffsetSeconds, 0, 2));
                else Debug.Log("BEATSPRINT: importing bundled TMP Essentials. Press Build again after import completes.");
            }
            if (GUILayout.Button("Open Generated Scene") && File.Exists(ScenePath))
            {
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
            }
        }
        static bool EnsureTextResources()
        {
            if (File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset")) return true;
            if (!importing)
            {
                importing = true;
                AssetDatabase.importPackageCompleted += OnImported;
                TMP_PackageResourceImporter.ImportResources(true, false, false);
            }
            return false;
        }
        static void OnImported(string package) { importing = false; AssetDatabase.importPackageCompleted -= OnImported; }
        public static void Build(float bpm, float phase)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play mode before generating.");
            foreach (var folder in new[] { "Scenes", "Materials", "Prefabs", "Scripts/Core", "Scripts/Player", "Scripts/Audio", "Scripts/Level", "Scripts/UI", "Editor" }) Directory.CreateDirectory(Root + "/" + folder);
            AssetDatabase.Refresh();
            var old = SceneManager.GetActiveScene();
            var loaded = SceneManager.GetSceneByPath(ScenePath);
            if (loaded.IsValid() && loaded.isLoaded) throw new InvalidOperationException("Close the generated prototype scene before rebuilding; open another scene first. Your edits are preserved.");
            string marker = ScenePath + ".beatsprint-generated";
            if (File.Exists(ScenePath) && !File.Exists(marker)) throw new InvalidOperationException("Refusing to overwrite an unmarked user scene: " + ScenePath);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            try
            {
                Material cyan = Mat("Proxy_Cyan", new Color(.04f, .87f, .95f));
                Material white = Mat("Proxy_White", new Color(.94f, .98f, 1));
                Material blue = Mat("Electric_Blue", new Color(.035f, .18f, .8f));
                Material pink = Mat("Hazard_Pink", new Color(1, .12f, .48f));
                Material yellow = Mat("Nova_Yellow", new Color(1, .85f, .04f));
                yellow.shader = Shader.Find("Universal Render Pipeline/Unlit");
                yellow.color = new Color(1, .85f, .04f);
                EditorUtility.SetDirty(yellow);
                Material track = Mat("Track_Pastel", new Color(.5f, .79f, .92f));
                Material mint = Mat("Lane_Mint", new Color(.6f, .98f, .86f));
                float beatDistance = 6 * 60 / bpm;
                float end = 120 * beatDistance + phase * 6;
                var run = new GameObject("Run Director").AddComponent<PrototypeRun>();
                var clock = new GameObject("Visual Beat Clock - no soundtrack").AddComponent<BeatClock>();
                clock.Configure(run, bpm, phase);
                var player = new GameObject("Bunnybot - A D lanes W sprint Space jump S feedback");
                var cc = player.AddComponent<CharacterController>();
                cc.height = 1.65f; cc.radius = .32f; cc.center = new Vector3(0, .85f, 0); cc.skinWidth = .035f; cc.stepOffset = .15f;
                var motor = player.AddComponent<RunnerMotor>();
                var model = new GameObject("Primitive Bunnybot").transform; model.SetParent(player.transform, false);
                Shape("Body", PrimitiveType.Capsule, new Vector3(0, .73f, 0), new Vector3(.72f, .5f, .6f), cyan, model);
                Shape("Head", PrimitiveType.Sphere, new Vector3(0, 1.4f, .02f), new Vector3(.92f, .75f, .7f), white, model);
                for (int side = -1; side <= 1; side += 2)
                {
                    var ear = Shape("Antenna Ear", PrimitiveType.Capsule, new Vector3(side * .24f, 2, 0), new Vector3(.2f, .43f, .2f), cyan, model);
                    ear.transform.localRotation = Quaternion.Euler(0, 0, -side * 12);
                    Shape("Foot", PrimitiveType.Cube, new Vector3(side * .24f, .16f, .08f), new Vector3(.28f, .25f, .48f), white, model);
                    Shape("Eye", PrimitiveType.Sphere, new Vector3(side * .18f, 1.44f, .34f), Vector3.one * .12f, blue, model);
                }
                Shape("Back battery", PrimitiveType.Cube, new Vector3(0, 1, -.34f), new Vector3(.38f, .45f, .12f), blue, model);
                var flash = Shape("POP / placeholder attack feedback", PrimitiveType.Sphere, new Vector3(0, 1, .7f), Vector3.one, pink, player.transform);
                flash.SetActive(false); motor.Configure(run, model, flash);
                var camObject = new GameObject("Main Camera"); camObject.tag = "MainCamera";
                var cam = camObject.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.65f, .87f, 1); cam.fieldOfView = 63; cam.farClipPlane = 180;
                camObject.AddComponent<AudioListener>();
                var follow = camObject.AddComponent<FollowCamera>(); follow.Configure(player.transform); follow.Snap();
                var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.25f; sun.transform.rotation = Quaternion.Euler(45, -30, 0); sun.shadows = LightShadows.Soft;
                RenderSettings.ambientLight = new Color(.7f, .8f, .95f); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
                RenderSettings.fog = true; RenderSettings.fogColor = cam.backgroundColor; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 75; RenderSettings.fogEndDistance = 170;
                var course = new GameObject("Deterministic Course - 120 beats").transform;
                for (int lane = -1; lane <= 1; lane++)
                    Shape("Lane " + lane, PrimitiveType.Cube, new Vector3(lane * 3, -.3f, end / 2), new Vector3(3, .6f, end + 30), lane == 0 ? mint : track, course, true);
                for (int side = -1; side <= 1; side += 2)
                    Shape("Safety Rail", PrimitiveType.Cube, new Vector3(side * 4.7f, .35f, end / 2), new Vector3(.25f, .7f, end + 30), blue, course, true);
                for (int beat = 0; beat <= 120; beat++)
                {
                    float z = beat * beatDistance + phase * 6;
                    Shape("Beat line " + beat, PrimitiveType.Cube, new Vector3(0, .012f, z), new Vector3(8.8f, .025f, beat % 4 == 0 ? .16f : .06f), beat % 4 == 0 ? white : cyan, course);
                }
                for (int lane = -1; lane <= 0; lane++)
                    Shape("Lane divider", PrimitiveType.Cube, new Vector3(lane * 3 + 1.5f, .025f, end / 2), new Vector3(.07f, .05f, end + 24), white, course);
                var novas = new List<NovaPickup>();
                Mesh star = StarMesh();
                novas.Add(Nova(run, 0, 9, yellow, star, course)); novas.Add(Nova(run, 0, 15, yellow, star, course));
                int[] safeLanes = { -1, 1, 0, -1, 0, 1, -1, 1, 0, 1, -1, 0, 1 };
                for (int station = 0; station < safeLanes.Length; station++)
                {
                    float z = (8 + station * 8) * beatDistance + phase * 6;
                    int safe = safeLanes[station];
                    for (int lane = -1; lane <= 1; lane++)
                    {
                        if (lane == safe || (station % 3 == 0 && lane == 0)) continue;
                        float height = (station + lane) % 3 == 0 ? .65f : 2.7f;
                        var hazard = Shape(height < 1 ? "Jumpable pink hurdle" : "Pink blocker - change lane", PrimitiveType.Cube, new Vector3(lane * 3, height / 2, z), new Vector3(2.15f, height, .85f), pink, course, true);
                        hazard.AddComponent<Hazard>();
                        Shape("Hazard crown", PrimitiveType.Cube, new Vector3(lane * 3, height + .04f, z), new Vector3(2.2f, .08f, .9f), yellow, course);
                    }
                    novas.Add(Nova(run, safe, z - beatDistance * 2, yellow, star, course));
                    novas.Add(Nova(run, safe, z + beatDistance, yellow, star, course));
                }
                for (int i = 0; i < 25; i++)
                {
                    float z = i * end / 24;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Shape("Metro pylon", PrimitiveType.Cube, new Vector3(side * 8, 1.5f + (i % 3), z), new Vector3(1.5f, 3 + (i % 3) * 2, 1.5f), i % 2 == 0 ? cyan : white, course);
                        Shape("Aero bubble", PrimitiveType.Sphere, new Vector3(side * 13, 5 + i % 4, z + 6), Vector3.one * (2 + i % 3), i % 2 == 0 ? pink : mint, course);
                    }
                }
                var gate = new GameObject("FINISH"); gate.transform.position = new Vector3(0, 2, end);
                var finishCollider = gate.AddComponent<BoxCollider>(); finishCollider.isTrigger = true; finishCollider.size = new Vector3(9, 6, 1);
                var body = gate.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
                gate.AddComponent<FinishGate>().Configure(run);
                Shape("Finish banner", PrimitiveType.Cube, new Vector3(0, 4, end), new Vector3(9, .5f, .5f), yellow, course);
                for (int side = -1; side <= 1; side += 2) Shape("Finish post", PrimitiveType.Cylinder, new Vector3(side * 4.2f, 2, end), new Vector3(.25f, 2, .25f), cyan, course);
                run.Configure(motor, clock, follow, novas.ToArray(), end);
                BuildHud(run, clock);
                if (!EditorSceneManager.SaveScene(scene, ScenePath)) throw new IOException("Failed to save prototype scene.");
                File.WriteAllText(marker, "BEATSPRINT Phase 01 generator-owned scene.\n");
                AssetDatabase.SaveAssets();
                Debug.Log($"BEATSPRINT: saved {ScenePath}. BPM {bpm}, phase {phase}, {end / 6:F1}s trot, {novas.Count} NOVAS. Open this scene and press Play.");
            }
            finally { if (old.IsValid() && old.isLoaded) SceneManager.SetActiveScene(old); EditorSceneManager.CloseScene(scene, true); }
        }
        static Material Mat(string name, Color color)
        {
            string path = Root + "/Materials/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing) return existing;
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) throw new InvalidOperationException("URP Lit shader missing.");
            var material = new Material(shader) { name = name, color = color };
            material.SetFloat("_Smoothness", .4f); AssetDatabase.CreateAsset(material, path); return material;
        }
        static GameObject Shape(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material, Transform parent, bool solid = false)
        {
            var go = GameObject.CreatePrimitive(type); go.name = name; go.transform.SetParent(parent, false);
            go.transform.localPosition = position; go.transform.localScale = scale; go.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid) DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }
        static Mesh StarMesh()
        {
            string path = Root + "/Prefabs/NovaStar.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (existing) return existing;
            var vertices = new List<Vector3> { Vector3.zero }; var triangles = new List<int>();
            for (int i = 0; i < 8; i++) { float angle = i * Mathf.PI / 4; float radius = i % 2 == 0 ? .48f : .16f; vertices.Add(new Vector3(Mathf.Sin(angle) * radius, Mathf.Cos(angle) * radius, 0)); }
            for (int i = 0; i < 8; i++) { int a = i + 1, b = (i + 1) % 8 + 1; triangles.AddRange(new[] { 0, a, b, 0, b, a }); }
            var mesh = new Mesh { name = "Original four-point NOVA" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); AssetDatabase.CreateAsset(mesh, path); return mesh;
        }
        static NovaPickup Nova(PrototypeRun run, int lane, float z, Material material, Mesh mesh, Transform parent)
        {
            var go = new GameObject("NOVA"); go.transform.SetParent(parent); go.transform.position = new Vector3(lane * 3, 1.05f, z);
            go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().sharedMaterial = material;
            var trigger = go.AddComponent<SphereCollider>(); trigger.radius = .62f; trigger.isTrigger = true;
            var body = go.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
            var nova = go.AddComponent<NovaPickup>(); nova.Configure(run); return nova;
        }
        static void BuildHud(PrototypeRun run, BeatClock clock)
        {
            var go = new GameObject("Prototype HUD", typeof(Canvas), typeof(UnityEngine.UI.CanvasScaler), typeof(UnityEngine.UI.GraphicRaycaster));
            go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<UnityEngine.UI.CanvasScaler>(); scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
            var root = go.transform;
            var backdrop = Image("HUD panel", root, new Vector2(0, 1), new Vector2(365, -110), new Vector2(690, 175), new Color(.035f, .09f, .24f, .92f));
            var stats = Text("Stats", root, new Vector2(0, 1), new Vector2(375, -110), new Vector2(650, 160), 32, TextAlignmentOptions.MidlineLeft);
            var pulse = Image("Beat pulse", root, new Vector2(1, 1), new Vector2(-90, -85), new Vector2(80, 80), Color.cyan);
            Text("Beat label", root, new Vector2(1, 1), new Vector2(-90, -150), new Vector2(170, 40), 22, TextAlignmentOptions.Center).text = "VISUAL BEAT";
            Text("Controls", root, new Vector2(.5f, 0), new Vector2(0, 65), new Vector2(1680, 80), 29, TextAlignmentOptions.Center).text = "A / D  LANES     HOLD W  SPRINT     SPACE  JUMP     S  ATTACK FX     ESC  PAUSE\nPink = hazard   /   Yellow stars = NOVAS   /   R = restart after finish";
            var fade = Image("Death fade", root, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero, Color.clear);
            var fadeRect = fade.rectTransform; fadeRect.anchorMin = Vector2.zero; fadeRect.anchorMax = Vector2.one; fadeRect.offsetMin = fadeRect.offsetMax = Vector2.zero;
            var message = Text("Run message", root, new Vector2(.5f, .5f), new Vector2(0, 110), new Vector2(1250, 240), 74, TextAlignmentOptions.Center);
            var buttonImage = Image("Restart", root, new Vector2(.5f, .5f), new Vector2(0, -110), new Vector2(380, 90), new Color(.04f, .25f, .65f)); buttonImage.raycastTarget = true;
            var button = buttonImage.gameObject.AddComponent<UnityEngine.UI.Button>(); button.targetGraphic = buttonImage;
            Text("Restart label", button.transform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(370, 80), 34, TextAlignmentOptions.Center).text = "RESTART  /  R";
            button.gameObject.SetActive(false);
            go.AddComponent<PrototypeHud>().Configure(run, clock, stats, message, pulse, fade, button);
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }
        static RectTransform Rect(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); rect.SetParent(parent, false); rect.anchorMin = rect.anchorMax = anchor; rect.anchoredPosition = position; rect.sizeDelta = size; return rect;
        }
        static UnityEngine.UI.Image Image(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        { var image = Rect(name, parent, anchor, position, size).gameObject.AddComponent<UnityEngine.UI.Image>(); image.color = color; image.raycastTarget = false; return image; }
        static TMP_Text Text(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size, int fontSize, TextAlignmentOptions alignment)
        {
            var text = Rect(name, parent, anchor, position, size).gameObject.AddComponent<TextMeshProUGUI>(); text.font = TMP_Settings.defaultFontAsset; text.fontSize = fontSize; text.alignment = alignment; text.color = Color.white; text.raycastTarget = false;
            text.outlineWidth = .16f; text.outlineColor = new Color32(10, 25, 65, 255); return text;
        }
    }
}
