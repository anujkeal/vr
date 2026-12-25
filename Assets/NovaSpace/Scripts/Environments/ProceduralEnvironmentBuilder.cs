using NovaSpace.Core;
using UnityEngine;

namespace NovaSpace.Environments
{
    /// <summary>
    /// Builds lightweight procedural 3D environments (Mountain, Space, Studio) optimized for 60 FPS mobile XR.
    /// </summary>
    public sealed class ProceduralEnvironmentBuilder : MonoBehaviour
    {
        private static readonly int ZenithColorId = Shader.PropertyToID("_ZenithColor");
        private static readonly int HorizonColorId = Shader.PropertyToID("_HorizonColor");
        private static readonly int GroundColorId = Shader.PropertyToID("_GroundColor");
        private static readonly int StarIntensityId = Shader.PropertyToID("_StarIntensity");

        private GameObject _skyDome;
        private Material _skyMaterial;
        private GameObject _mountainRoot;
        private GameObject _spaceRoot;
        private GameObject _studioRoot;

        public void EnsureBuilt()
        {
            if (_skyDome != null) return;

            Shader skyShader = Shader.Find("NovaSpace/EnvironmentSky");
            if (skyShader == null)
            {
                skyShader = Shader.Find("Universal Render Pipeline/Unlit");
            }
            _skyMaterial = new Material(skyShader);

            _skyDome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            _skyDome.name = "SkyDome";
            _skyDome.transform.SetParent(transform, false);
            _skyDome.transform.localScale = Vector3.one * 80f;
            DestroyCollider(_skyDome);
            _skyDome.GetComponent<Renderer>().sharedMaterial = _skyMaterial;

            BuildMountainEnvironment();
            BuildSpaceEnvironment();
            BuildStudioEnvironment();
        }

        public void ApplyEnvironment(EnvironmentKind kind)
        {
            EnsureBuilt();

            bool showVirtual = kind != EnvironmentKind.Passthrough;
            _skyDome.SetActive(showVirtual);
            _mountainRoot.SetActive(kind == EnvironmentKind.Mountain);
            _spaceRoot.SetActive(kind == EnvironmentKind.Space);
            _studioRoot.SetActive(kind == EnvironmentKind.Studio);

            switch (kind)
            {
                case EnvironmentKind.Mountain:
                    SetSkyColors(
                        new Color(0.06f, 0.14f, 0.28f),
                        new Color(0.45f, 0.62f, 0.78f),
                        new Color(0.11f, 0.15f, 0.19f),
                        0.05f);
                    RenderSettings.ambientLight = new Color(0.45f, 0.55f, 0.68f);
                    break;

                case EnvironmentKind.Space:
                    SetSkyColors(
                        new Color(0.01f, 0.01f, 0.03f),
                        new Color(0.05f, 0.04f, 0.14f),
                        new Color(0.01f, 0.01f, 0.02f),
                        1.0f);
                    RenderSettings.ambientLight = new Color(0.18f, 0.20f, 0.35f);
                    break;

                case EnvironmentKind.Studio:
                    SetSkyColors(
                        new Color(0.10f, 0.12f, 0.16f),
                        new Color(0.18f, 0.21f, 0.27f),
                        new Color(0.07f, 0.08f, 0.11f),
                        0.0f);
                    RenderSettings.ambientLight = new Color(0.42f, 0.45f, 0.52f);
                    break;

                case EnvironmentKind.Passthrough:
                    RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.58f);
                    break;
            }
        }

        private void SetSkyColors(Color zenith, Color horizon, Color ground, float stars)
        {
            if (_skyMaterial == null) return;
            _skyMaterial.SetColor(ZenithColorId, zenith);
            _skyMaterial.SetColor(HorizonColorId, horizon);
            _skyMaterial.SetColor(GroundColorId, ground);
            _skyMaterial.SetFloat(StarIntensityId, stars);
        }

        private void BuildMountainEnvironment()
        {
            _mountainRoot = new GameObject("MountainEnvironment");
            _mountainRoot.transform.SetParent(transform, false);

            Material peakMat = CreateLitMaterial(new Color(0.22f, 0.28f, 0.36f));
            Material snowMat = CreateLitMaterial(new Color(0.82f, 0.88f, 0.94f));

            const int peakCount = 16;
            const float ringRadius = 26f;
            for (int i = 0; i < peakCount; i++)
            {
                float angle = (i / (float)peakCount) * Mathf.PI * 2f;
                float height = 6f + (i % 3) * 3.5f;
                float width = 7f + (i % 2) * 2.5f;

                GameObject peak = GameObject.CreatePrimitive(PrimitiveType.Cube);
                peak.name = $"AlpinePeak_{i}";
                peak.transform.SetParent(_mountainRoot.transform, false);
                peak.transform.position = new Vector3(Mathf.Cos(angle) * ringRadius, height * 0.35f - 2.5f, Mathf.Sin(angle) * ringRadius);
                peak.transform.rotation = Quaternion.Euler(12f, -angle * Mathf.Rad2Deg + 45f, 8f);
                peak.transform.localScale = new Vector3(width, height, width);
                DestroyCollider(peak);
                peak.GetComponent<Renderer>().sharedMaterial = i % 2 == 0 ? peakMat : snowMat;
            }

            CreateGroundDisc(_mountainRoot.transform, "ValleyFloor", new Color(0.14f, 0.19f, 0.24f), 32f, -2.0f);
        }

        private void BuildSpaceEnvironment()
        {
            _spaceRoot = new GameObject("SpaceEnvironment");
            _spaceRoot.transform.SetParent(transform, false);

            GameObject planet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            planet.name = "HorizonPlanet";
            planet.transform.SetParent(_spaceRoot.transform, false);
            planet.transform.position = new Vector3(12f, -5.5f, 24f);
            planet.transform.localScale = Vector3.one * 11f;
            DestroyCollider(planet);
            planet.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.20f, 0.35f, 0.62f));

            GameObject orbitalRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            orbitalRing.name = "OrbitalRing";
            orbitalRing.transform.SetParent(planet.transform, false);
            orbitalRing.transform.localRotation = Quaternion.Euler(24f, 12f, -15f);
            orbitalRing.transform.localScale = new Vector3(1.85f, 0.015f, 1.85f);
            DestroyCollider(orbitalRing);
            orbitalRing.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.55f, 0.68f, 0.88f));
        }

        private void BuildStudioEnvironment()
        {
            _studioRoot = new GameObject("StudioEnvironment");
            _studioRoot.transform.SetParent(transform, false);

            CreateGroundDisc(_studioRoot.transform, "StudioStage", new Color(0.15f, 0.17f, 0.21f), 14f, -1.5f);

            GameObject accentRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            accentRing.name = "StudioAccentPedestal";
            accentRing.transform.SetParent(_studioRoot.transform, false);
            accentRing.transform.position = new Vector3(0f, -1.48f, 0f);
            accentRing.transform.localScale = new Vector3(5.5f, 0.02f, 5.5f);
            DestroyCollider(accentRing);
            accentRing.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(new Color(0.24f, 0.28f, 0.36f));
        }

        private static void CreateGroundDisc(Transform parent, string objName, Color color, float radius, float yPos)
        {
            GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = objName;
            disc.transform.SetParent(parent, false);
            disc.transform.position = new Vector3(0f, yPos, 0f);
            disc.transform.localScale = new Vector3(radius * 2f, 0.05f, radius * 2f);
            DestroyCollider(disc);
            disc.GetComponent<Renderer>().sharedMaterial = CreateLitMaterial(color);
        }

        private static Material CreateLitMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.color = color;
            return mat;
        }

        private static void DestroyCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying)
                    Destroy(col);
                else
                    DestroyImmediate(col);
            }
        }
    }
}
