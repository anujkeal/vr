using System.Collections.Generic;
using NovaSpace.Core;
using NovaSpace.Environments;
using NovaSpace.UI;
using NovaSpace.XR;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace NovaSpace.Editor
{
    /// <summary>
    /// One-click scene generator for NovaSpace Phase 1: builds NovaSpaceMain.unity with all 4 XR rigs,
    /// environments, curved home screen, onboarding/safety modals, and recenter HUD.
    /// </summary>
    public static class NovaSpaceSceneBuilder
    {
        private const string ScenePath = "Assets/NovaSpace/Scenes/NovaSpaceMain.unity";

        [MenuItem("NovaSpace/Build Main Scene")]
        public static void BuildMainScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Directional Light
            GameObject lightGo = new GameObject("Directional Light");
            Light dirLight = lightGo.AddComponent<Light>();
            dirLight.type = LightType.Directional;
            dirLight.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(42f, -30f, 0f);

            // 2. EventSystem
            GameObject eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<StandaloneInputModule>();

            // 3. Bootstrap & Mode Controller
            GameObject coreGo = new GameObject("NovaSpaceCore");
            coreGo.AddComponent<AppBootstrap>();
            DeviceCapabilityDetector detector = coreGo.AddComponent<DeviceCapabilityDetector>();
            SpatialModeController modeController = coreGo.AddComponent<SpatialModeController>();

            // 4. Rigs
            ARCoreRig arCoreRig = CreateARCoreRig();
            LiteARRig liteARRig = CreateLiteARRig();
            CardboardVRRig cardboardRig = CreateCardboardRig();
            FlatTouch3DRig flatRig = CreateFlatTouch3DRig();

            WireSerializedField(modeController, "capabilityDetector", detector);
            WireSerializedField(modeController, "arCoreRig", arCoreRig);
            WireSerializedField(modeController, "liteARRig", liteARRig);
            WireSerializedField(modeController, "cardboardVRRig", cardboardRig);
            WireSerializedField(modeController, "flatTouch3DRig", flatRig);

            // 5. Environments
            GameObject envGo = new GameObject("Environments");
            ProceduralEnvironmentBuilder envBuilder = envGo.AddComponent<ProceduralEnvironmentBuilder>();
            EnvironmentManager envManager = envGo.AddComponent<EnvironmentManager>();
            envBuilder.EnsureBuilt();
            WireSerializedField(envManager, "builder", envBuilder);
            WireSerializedField(envManager, "modeController", modeController);

            // 6. Home Space Anchor & Curved Launcher
            GameObject homeAnchor = new GameObject("HomeSpaceAnchor");
            RecenterController recenterController = homeAnchor.AddComponent<RecenterController>();
            WireSerializedField(recenterController, "modeController", modeController);
            WireSerializedField(recenterController, "homeSpaceAnchor", homeAnchor.transform);

            GameObject launcherGo = new GameObject("CurvedHomeLauncher");
            launcherGo.transform.SetParent(homeAnchor.transform, false);
            CurvedHomeLayout curvedLayout = launcherGo.AddComponent<CurvedHomeLayout>();

            Material glassMat = CreateGlassMaterial();
            List<FloatingAppIcon> icons = CreateAppIcons(launcherGo.transform, glassMat);
            curvedLayout.RegisterAndArrange(icons);

            // 7. HUD + Onboarding + Safety Warning
            BuildSystemOverlay(homeAnchor.transform, modeController, recenterController, envManager);

            // Save Scene
            System.IO.Directory.CreateDirectory("Assets/NovaSpace/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[NovaSpace] Built and saved {ScenePath}");
        }

        private static ARCoreRig CreateARCoreRig()
        {
            GameObject root = new GameObject("Rig_ARCore");
            ARSession session = root.AddComponent<ARSession>();
            XROrigin origin = root.AddComponent<XROrigin>();
            ARPlaneManager planeMgr = root.AddComponent<ARPlaneManager>();

            GameObject camOffset = new GameObject("Camera Offset");
            camOffset.transform.SetParent(root.transform, false);
            origin.CameraFloorOffsetObject = camOffset;

            GameObject camGo = new GameObject("AR Camera");
            camGo.transform.SetParent(camOffset.transform, false);
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 120f;
            camGo.AddComponent<ARCameraManager>();
            ARCameraBackground bg = camGo.AddComponent<ARCameraBackground>();
            origin.Camera = cam;

            ARCoreRig rig = root.AddComponent<ARCoreRig>();
            WireSerializedField(rig, "arSession", session);
            WireSerializedField(rig, "xrOrigin", origin);
            WireSerializedField(rig, "arCamera", cam);
            WireSerializedField(rig, "arCameraBackground", bg);
            WireSerializedField(rig, "planeManager", planeMgr);
            return rig;
        }

        private static LiteARRig CreateLiteARRig()
        {
            GameObject root = new GameObject("Rig_LiteAR");
            GameObject camGo = new GameObject("LiteAR Camera");
            camGo.transform.SetParent(root.transform, false);
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Depth;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 120f;

            GameObject canvasGo = new GameObject("PassthroughCanvas");
            canvasGo.transform.SetParent(root.transform, false);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 100f;

            GameObject rawGo = new GameObject("PassthroughFeed");
            rawGo.transform.SetParent(canvasGo.transform, false);
            RawImage raw = rawGo.AddComponent<RawImage>();
            RectTransform rt = raw.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            LiteARRig rig = root.AddComponent<LiteARRig>();
            WireSerializedField(rig, "rigRoot", root.transform);
            WireSerializedField(rig, "liteCamera", cam);
            WireSerializedField(rig, "passthroughFeedImage", raw);
            WireSerializedField(rig, "passthroughCanvas", canvas);
            return rig;
        }

        private static CardboardVRRig CreateCardboardRig()
        {
            GameObject root = new GameObject("Rig_CardboardVR");
            GameObject pivot = new GameObject("HeadPivot");
            pivot.transform.SetParent(root.transform, false);

            Camera left = CreateEyeCamera("LeftEyeCamera", pivot.transform, new Vector3(-0.032f, 0f, 0f));
            Camera right = CreateEyeCamera("RightEyeCamera", pivot.transform, new Vector3(0.032f, 0f, 0f));

            CardboardVRRig rig = root.AddComponent<CardboardVRRig>();
            WireSerializedField(rig, "headPivot", pivot.transform);
            WireSerializedField(rig, "leftEyeCamera", left);
            WireSerializedField(rig, "rightEyeCamera", right);
            return rig;
        }

        private static Camera CreateEyeCamera(string name, Transform parent, Vector3 localPos)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            Camera cam = go.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 120f;
            return cam;
        }

        private static FlatTouch3DRig CreateFlatTouch3DRig()
        {
            GameObject root = new GameObject("Rig_FlatTouch3D");
            GameObject camGo = new GameObject("Flat3D Camera");
            camGo.transform.SetParent(root.transform, false);
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 120f;

            FlatTouch3DRig rig = root.AddComponent<FlatTouch3DRig>();
            WireSerializedField(rig, "flatCamera", cam);
            return rig;
        }

        private static List<FloatingAppIcon> CreateAppIcons(Transform parent, Material glassMat)
        {
            var specs = new (AppId id, string title, string glyph, Color accent)[]
            {
                (AppId.Cinema, "Cinema", "▶", new Color(0.95f, 0.35f, 0.42f)),
                (AppId.Gallery3D, "3D Gallery", "❖", new Color(0.32f, 0.78f, 0.65f)),
                (AppId.Browser, "Browser", "◎", new Color(0.30f, 0.62f, 0.98f)),
                (AppId.Environments, "Environments", "⛰", new Color(0.58f, 0.48f, 0.95f)),
                (AppId.ControlCentre, "Control", "☰", new Color(0.96f, 0.68f, 0.25f)),
                (AppId.Settings, "Settings", "⚙", new Color(0.62f, 0.68f, 0.78f))
            };

            var list = new List<FloatingAppIcon>(specs.Length);
            foreach (var s in specs)
            {
                GameObject tile = new GameObject($"AppIcon_{s.id}");
                tile.transform.SetParent(parent, false);

                GameObject backing = GameObject.CreatePrimitive(PrimitiveType.Cube);
                backing.name = "GlassBacking";
                backing.transform.SetParent(tile.transform, false);
                backing.transform.localScale = new Vector3(0.42f, 0.30f, 0.025f);
                Renderer backingRenderer = backing.GetComponent<Renderer>();
                backingRenderer.sharedMaterial = glassMat;

                GameObject badge = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                badge.name = "AccentBadge";
                badge.transform.SetParent(tile.transform, false);
                badge.transform.localPosition = new Vector3(0f, 0.04f, -0.02f);
                badge.transform.localScale = new Vector3(0.11f, 0.11f, 0.03f);
                Object.DestroyImmediate(badge.GetComponent<Collider>());

                GameObject labelGo = new GameObject("Label");
                labelGo.transform.SetParent(tile.transform, false);
                labelGo.transform.localPosition = new Vector3(0f, -0.09f, -0.022f);
                TextMeshPro labelTmp = labelGo.AddComponent<TextMeshPro>();
                labelTmp.text = s.title;
                labelTmp.fontSize = 0.36f;
                labelTmp.alignment = TextAlignmentOptions.Center;
                labelTmp.color = Color.white;

                GameObject glyphGo = new GameObject("Glyph");
                glyphGo.transform.SetParent(tile.transform, false);
                glyphGo.transform.localPosition = new Vector3(0f, 0.04f, -0.04f);
                TextMeshPro glyphTmp = glyphGo.AddComponent<TextMeshPro>();
                glyphTmp.text = s.glyph;
                glyphTmp.fontSize = 0.55f;
                glyphTmp.alignment = TextAlignmentOptions.Center;
                glyphTmp.color = Color.white;

                FloatingAppIcon icon = tile.AddComponent<FloatingAppIcon>();
                WireSerializedField(icon, "glassTileRenderer", backingRenderer);
                WireSerializedField(icon, "badgeRenderer", badge.GetComponent<Renderer>());
                WireSerializedField(icon, "labelText", labelTmp);
                WireSerializedField(icon, "glyphText", glyphTmp);
                icon.Configure(s.id, s.title, s.glyph, s.accent);
                list.Add(icon);
            }
            return list;
        }

        private static void BuildSystemOverlay(
            Transform homeAnchor,
            SpatialModeController modeController,
            RecenterController recenterController,
            EnvironmentManager envManager)
        {
            GameObject overlayGo = new GameObject("NovaSpaceOverlayCanvas");
            Canvas canvas = overlayGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = overlayGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            overlayGo.AddComponent<GraphicRaycaster>();

            // Recenter & Env quick HUD (bottom-center)
            GameObject hudBar = CreatePanel("QuickHudBar", overlayGo.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 52f), new Vector2(440f, 64f), new Color(0.08f, 0.10f, 0.15f, 0.78f));
            Button recenterBtn = CreateButton("RecenterButton", hudBar.transform, "Recenter", new Vector2(-105f, 0f), new Vector2(180f, 44f));
            recenterBtn.onClick.AddListener(recenterController.RequestRecenter);

            Button envBtn = CreateButton("CycleEnvButton", hudBar.transform, "Environment", new Vector2(105f, 0f), new Vector2(180f, 44f));
            envBtn.onClick.AddListener(envManager.CycleEnvironment);

            // Safety Warning Modal
            GameObject safetyRoot = CreatePanel("SafetyWarningModal", overlayGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 440f), new Color(0.06f, 0.08f, 0.12f, 0.94f));
            TMP_Text safetyBody = CreateText("SafetyBody", safetyRoot.transform, string.Empty, new Vector2(0f, 35f), new Vector2(680f, 280f), 26f);
            Button safetyAckBtn = CreateButton("AcknowledgeButton", safetyRoot.transform, "I Understand", new Vector2(0f, -155f), new Vector2(260f, 56f));

            SafetyWarningController safetyCtrl = overlayGo.AddComponent<SafetyWarningController>();
            WireSerializedField(safetyCtrl, "modalRoot", safetyRoot);
            WireSerializedField(safetyCtrl, "warningBodyText", safetyBody);
            WireSerializedField(safetyCtrl, "acknowledgeButton", safetyAckBtn);

            // Onboarding Modal
            GameObject onboardRoot = CreatePanel("OnboardingModal", overlayGo.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 440f), new Color(0.07f, 0.09f, 0.15f, 0.94f));
            TMP_Text stepText = CreateText("StepCounter", onboardRoot.transform, "1 / 3", new Vector2(0f, 175f), new Vector2(200f, 36f), 22f);
            TMP_Text titleText = CreateText("OnboardingTitle", onboardRoot.transform, "Welcome to NovaSpace", new Vector2(0f, 120f), new Vector2(660f, 56f), 36f);
            TMP_Text bodyText = CreateText("OnboardingBody", onboardRoot.transform, string.Empty, new Vector2(0f, -10f), new Vector2(660f, 180f), 25f);
            Button nextBtn = CreateButton("NextButton", onboardRoot.transform, "Continue", new Vector2(0f, -155f), new Vector2(260f, 56f));
            TMP_Text nextLabel = nextBtn.GetComponentInChildren<TMP_Text>();

            OnboardingFlow onboarding = overlayGo.AddComponent<OnboardingFlow>();
            WireSerializedField(onboarding, "onboardingRoot", onboardRoot);
            WireSerializedField(onboarding, "titleText", titleText);
            WireSerializedField(onboarding, "bodyText", bodyText);
            WireSerializedField(onboarding, "stepCounterText", stepText);
            WireSerializedField(onboarding, "nextButton", nextBtn);
            WireSerializedField(onboarding, "nextButtonLabel", nextLabel);
            WireSerializedField(onboarding, "modeController", modeController);
        }

        private static GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            RectTransform rt = img.rectTransform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            return go;
        }

        private static TMP_Text CreateText(string name, Transform parent, string text, Vector2 anchoredPos, Vector2 size, float fontSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = TextAlignmentOptions.Center;
            RectTransform rt = tmp.rectTransform;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            return tmp;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.22f, 0.50f, 0.92f, 1f);
            RectTransform rt = img.rectTransform;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Button btn = go.AddComponent<Button>();
            CreateText("Label", go.transform, label, Vector2.zero, size, 24f);
            return btn;
        }

        private static Material CreateGlassMaterial()
        {
            Shader shader = Shader.Find("NovaSpace/FrostedGlass") ?? Shader.Find("Universal Render Pipeline/Lit");
            return new Material(shader);
        }

        private static void WireSerializedField(Object target, string fieldName, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
