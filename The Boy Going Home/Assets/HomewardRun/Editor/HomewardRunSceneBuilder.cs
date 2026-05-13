using HomewardRun;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HomewardRun.Editor
{
    public static class HomewardRunSceneBuilder
    {
        const string Root = "Assets/HomewardRun";
        const string ScenePath = Root + "/Scenes/HomewardRun.unity";
        const string MaterialPath = Root + "/Materials";

        static Material grass;
        static Material grassDark;
        static Material earth;
        static Material path;
        static Material bark;
        static Material leaf;
        static Material leafDark;
        static Material rock;
        static Material rockDark;
        static Material shirt;
        static Material skin;
        static Material hair;
        static Material clothDark;
        static Material roof;
        static Material wall;
        static Material warmWindow;
        static Material windMat;
        static Material fogMat;
        static Material flowerWhite;
        static Material flowerYellow;
        static Material mountainBlue;
        static Material hillSoft;
        static Material ravineDark;
        static Material fogGlow;
        static Material skyPirateMaterial;
        static PhysicMaterial lowFrictionPhysics;
        static GameObject importedBoy;
        static GameObject importedStudentStickman;
        static GameObject importedStylizedTree;

        [MenuItem("Homeward Run/Build Playable Scene")]
        public static void BuildScene()
        {
            EnsureFolders();
            EnsureRenderPipeline();
            CreateMaterials();
            LoadImportedModels();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "HomewardRun";

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.028f;
            RenderSettings.fogColor = new Color(0.61f, 0.75f, 0.86f);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.56f, 0.62f);

            GameObject world = new GameObject("Homeward Run - Playable Prototype");
            GameObject terrain = new GameObject("Layered Low-Poly Road");
            terrain.transform.SetParent(world.transform);
            GameObject obstacles = new GameObject("Wind Obstacles");
            obstacles.transform.SetParent(world.transform);
            GameObject scenery = new GameObject("Scenery");
            scenery.transform.SetParent(world.transform);

            CreateCameraAndLighting(world.transform);
            CreateGround(terrain.transform);
            CreateBackground(scenery.transform);
            CreateHouse(scenery.transform, new Vector3(56f, 1.15f, 4.9f));
            CreatePlayer(world.transform, new Vector3(-22f, 1.08f, 0f));
            CreateWeather(world.transform);
            CreateObstacles(obstacles.transform);
            CreateFailureZones(terrain.transform);
            CreateDecoration(scenery.transform);
            CreateGoal(new Vector3(53.6f, 1.4f, 0.1f), world.transform);
            CreatePostProcess(world.transform);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Homeward Run scene built at " + ScenePath);
        }

        static void EnsureRenderPipeline()
        {
            UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/URP-Performant.asset");
            if (pipeline == null)
            {
                Debug.LogWarning("URP-Performant.asset was not found. Materials will still be rebuilt, but the project should include a valid URP pipeline asset.");
                return;
            }

            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
        }

        static void EnsureFolders()
        {
            CreateFolder(Root, "Scenes");
            CreateFolder(Root, "Materials");
            if (!AssetDatabase.IsValidFolder("Assets/Settings") && Directory.Exists("Assets"))
            {
                AssetDatabase.CreateFolder("Assets", "Settings");
            }
        }

        static void CreateFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        static void CreateMaterials()
        {
            grass = Mat("Grass_Soft", new Color(0.38f, 0.58f, 0.29f), 0.62f, 0.02f);
            grassDark = Mat("Grass_Shadow", new Color(0.19f, 0.34f, 0.18f), 0.72f, 0.0f);
            earth = Mat("Earth_Cutaway", new Color(0.19f, 0.15f, 0.12f), 0.8f, 0.05f);
            path = Mat("Path_WornClay", new Color(0.64f, 0.52f, 0.36f), 0.82f, 0.0f);
            bark = Mat("Bark_Warm", new Color(0.37f, 0.22f, 0.13f), 0.75f, 0.0f);
            leaf = Mat("Leaves_Moss", new Color(0.36f, 0.53f, 0.22f), 0.78f, 0.0f);
            leafDark = Mat("Leaves_Pine", new Color(0.18f, 0.32f, 0.21f), 0.85f, 0.05f);
            rock = Mat("Rock_Ash", new Color(0.36f, 0.36f, 0.33f), 0.9f, 0.02f);
            rockDark = Mat("Rock_NightFace", new Color(0.22f, 0.23f, 0.23f), 0.95f, 0.01f);
            shirt = Mat("Boy_BlueCoat", new Color(0.05f, 0.28f, 0.62f), 0.5f, 0.0f);
            skin = Mat("Skin_Warm", new Color(0.86f, 0.62f, 0.43f), 0.48f, 0.12f);
            hair = Mat("Hair_Dark", new Color(0.09f, 0.055f, 0.04f), 0.75f, 0.08f);
            clothDark = Mat("Cloth_Dark", new Color(0.035f, 0.055f, 0.12f), 0.62f, 0.04f);
            roof = Mat("Roof_RedClay", new Color(0.58f, 0.13f, 0.09f), 0.72f, 0.08f);
            wall = Mat("Wall_WarmWhite", new Color(0.78f, 0.75f, 0.67f), 0.78f, 0.05f);
            warmWindow = Mat("Window_WarmGlow", new Color(1f, 0.56f, 0.19f), 0.2f, 0.0f, new Color(1f, 0.37f, 0.09f) * 2.6f);
            windMat = Mat("Wind_Translucent", new Color(0.72f, 0.91f, 1f, 0.35f), 0.2f, 0.0f);
            fogMat = Mat("Fog_Translucent", new Color(0.55f, 0.68f, 0.76f, 0.25f), 0.4f, 0.0f);
            flowerWhite = Mat("Flower_White", new Color(0.93f, 0.88f, 0.78f), 0.55f, 0f);
            flowerYellow = Mat("Flower_Yellow", new Color(0.95f, 0.68f, 0.16f), 0.52f, 0f);
            mountainBlue = Mat("Mountain_MistBlue", new Color(0.35f, 0.45f, 0.55f), 0.86f, 0f);
            hillSoft = Mat("Hill_SoftGreen", new Color(0.39f, 0.52f, 0.34f), 0.82f, 0f);
            ravineDark = Mat("Ravine_DarkMist", new Color(0.055f, 0.05f, 0.05f), 0.95f, 0f);
            fogGlow = Mat("Fog_GlowLayer", new Color(0.72f, 0.84f, 0.92f, 0.32f), 0.25f, 0f);
            skyPirateMaterial = CreateSkyPirateMaterial();
            lowFrictionPhysics = CreateLowFrictionPhysics();
        }

        static PhysicMaterial CreateLowFrictionPhysics()
        {
            string path = MaterialPath + "/Homeward_LowFriction.physicMaterial";
            PhysicMaterial material = AssetDatabase.LoadAssetAtPath<PhysicMaterial>(path);
            if (material == null)
            {
                material = new PhysicMaterial("Homeward Low Friction");
                AssetDatabase.CreateAsset(material, path);
            }

            material.dynamicFriction = 0.02f;
            material.staticFriction = 0.02f;
            material.bounciness = 0f;
            material.frictionCombine = PhysicMaterialCombine.Minimum;
            material.bounceCombine = PhysicMaterialCombine.Minimum;
            EditorUtility.SetDirty(material);
            return material;
        }

        static Material CreateSkyPirateMaterial()
        {
            Material material = Mat("Boy_SkyPirate_Texture", Color.white, 0.46f, 0f);
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/ImportedModels/SkyPirate/textures/ProtagFFA.tga.png");
            if (texture != null)
            {
                if (material.HasProperty("_BaseMap"))
                {
                    material.SetTexture("_BaseMap", texture);
                }

                if (material.HasProperty("_MainTex"))
                {
                    material.SetTexture("_MainTex", texture);
                }
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", new Color(1f, 0.96f, 0.9f, 1f));
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", new Color(1f, 0.96f, 0.9f, 1f));
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        static void LoadImportedModels()
        {
            importedBoy = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/ImportedModels/SkyPirate/source/The Sky Pirate.fbx");
            importedStudentStickman = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Professional-Stickman/Prefabs/Student-Stickman.prefab");
            importedStylizedTree = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/ImportedModels/StylizedTree/source/oak 01.fbx");
        }

        static Material Mat(string name, Color color, float smoothness, float metallic, Color? emission = null)
        {
            string path = MaterialPath + "/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, path);
            }
            else
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                if (shader != null)
                {
                    material.shader = shader;
                }
            }

            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", smoothness);
            }

            if (material.HasProperty("_Glossiness"))
            {
                material.SetFloat("_Glossiness", smoothness);
            }

            if (material.HasProperty("_Metallic"))
            {
                material.SetFloat("_Metallic", metallic);
            }
            if (emission.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
            }
            else
            {
                material.DisableKeyword("_EMISSION");
            }

            if (color.a < 0.99f)
            {
                material.SetFloat("_Surface", 1f);
                material.SetFloat("_Blend", 0f);
                material.SetOverrideTag("RenderType", "Transparent");
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = 3000;
            }
            else
            {
                material.SetFloat("_Surface", 0f);
                material.SetOverrideTag("RenderType", "Opaque");
                material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = -1;
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        static void CreateCameraAndLighting(Transform parent)
        {
            GameObject sunObj = new GameObject("Low Evening Sun");
            sunObj.transform.SetParent(parent);
            sunObj.transform.rotation = Quaternion.Euler(28f, -45f, 0f);
            Light sun = sunObj.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.25f;
            sun.color = new Color(1f, 0.82f, 0.62f);
            sun.shadows = LightShadows.Soft;

            GameObject cameraObj = new GameObject("Main Camera");
            cameraObj.tag = "MainCamera";
            cameraObj.transform.SetParent(parent);
            cameraObj.transform.position = new Vector3(-17f, 6.4f, -12f);
            cameraObj.transform.rotation = Quaternion.Euler(17f, 0f, 0f);
            Camera camera = cameraObj.AddComponent<Camera>();
            camera.fieldOfView = 38f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 140f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.55f, 0.73f, 0.92f);
            UniversalAdditionalCameraData cameraData = cameraObj.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraObj.AddComponent<AudioListener>();
            cameraObj.AddComponent<HomewardCameraFollow>();
            cameraObj.AddComponent<HomewardScreenEffects>();
        }

        static void CreateGround(Transform parent)
        {
            Cube("Main Grass Shelf", parent, new Vector3(17f, 0f, 0f), new Vector3(84f, 1.7f, 8.5f), grass);
            Cube("Dark Earth Underside", parent, new Vector3(17f, -1.24f, 0f), new Vector3(84f, 1.22f, 8.5f), earth);
            Cube("Foreground Soil Face", parent, new Vector3(17f, -0.82f, -4.34f), new Vector3(84f, 1.55f, 0.28f), earth);
            Cube("Grass Front Lip", parent, new Vector3(17f, 0.95f, -4.24f), new Vector3(84f, 0.22f, 0.38f), grassDark);
            GameObject road = Cube("Wide Worn Home Path Visual", parent, new Vector3(17f, 0.915f, 0f), new Vector3(80f, 0.08f, 5.65f), path);
            Object.DestroyImmediate(road.GetComponent<Collider>());

            for (int i = 0; i < 18; i++)
            {
                float x = -22f + i * 4.55f;
                GameObject patch = Cube("Path Patch " + i, parent, new Vector3(x, 0.965f, Random.Range(-2.15f, 2.15f)), new Vector3(Random.Range(1.25f, 3.4f), 0.026f, Random.Range(0.32f, 0.82f)), path);
                patch.transform.localRotation = Quaternion.Euler(0f, Random.Range(-9f, 9f), 0f);
                Object.DestroyImmediate(patch.GetComponent<Collider>());
            }

            CreateInvisibleBoundary("Back Road Boundary", parent, new Vector3(17f, 1.65f, 3.05f), new Vector3(84f, 1.55f, 0.2f));
            CreateInvisibleBoundary("Front Road Boundary", parent, new Vector3(17f, 1.65f, -3.05f), new Vector3(84f, 1.55f, 0.2f));
            CreateInvisibleBoundary("Road Start Boundary", parent, new Vector3(-25.5f, 1.65f, 0f), new Vector3(0.2f, 1.55f, 6.2f));
            CreateInvisibleBoundary("Home End Boundary", parent, new Vector3(55.4f, 1.65f, 0f), new Vector3(0.2f, 1.55f, 6.2f));
        }

        static void CreateBackground(Transform parent)
        {
            for (int i = 0; i < 6; i++)
            {
                GameObject mountain = CreateBoulderMesh("Blue Mountain Layer " + i, new Vector3(-35f + i * 18f, 1.2f, 24f), new Vector3(13f, 6.8f + i % 3, 2.4f), mountainBlue, parent, 10);
                mountain.transform.rotation = Quaternion.Euler(0f, Random.Range(-12f, 12f), 0f);
                RemoveColliders(mountain);
            }

            for (int i = 0; i < 7; i++)
            {
                GameObject hill = CreateBoulderMesh("Layered Hill " + i, new Vector3(-32f + i * 16f, -0.25f, 14f + i % 2 * 3.5f), new Vector3(12f, 4.2f + i % 3, 2.5f), i % 2 == 0 ? hillSoft : grassDark, parent, 10);
                hill.transform.rotation = Quaternion.Euler(0f, Random.Range(-18f, 18f), 0f);
                RemoveColliders(hill);
            }

            for (int i = 0; i < 18; i++)
            {
                CreatePine(parent, new Vector3(-35f + i * 6.3f, 0.25f, 8.8f + Random.Range(-0.6f, 1.2f)), Random.Range(0.75f, 1.55f));
            }

            for (int i = 0; i < 5; i++)
            {
                CreateCloud(parent, new Vector3(-24f + i * 20f, 9f + Random.Range(-0.5f, 1f), 13f + i), Random.Range(0.9f, 1.4f));
            }

            GameObject homeHill = CreateBoulderMesh("Home Hill Rise", new Vector3(55f, 0.45f, 5.4f), new Vector3(10f, 2.6f, 3.4f), hillSoft, parent, 10);
            homeHill.transform.rotation = Quaternion.Euler(0f, -8f, 0f);
            RemoveColliders(homeHill);
        }

        static void CreateHouse(Transform parent, Vector3 position)
        {
            GameObject house = new GameObject("Warm Home On Hill");
            house.transform.SetParent(parent);
            house.transform.position = position;
            Cube("House Body", house.transform, new Vector3(0f, 1.35f, 0f), new Vector3(4.25f, 2.7f, 3.1f), wall);
            Cube("House Side Shade", house.transform, new Vector3(2.16f, 1.38f, 0.15f), new Vector3(0.08f, 2.55f, 2.8f), Mat("Wall_CoolShade", new Color(0.54f, 0.58f, 0.62f), 0.82f, 0f));
            Cube("Door", house.transform, new Vector3(-0.85f, 0.78f, -1.58f), new Vector3(0.88f, 1.56f, 0.08f), bark);
            Cube("Door Glow", house.transform, new Vector3(-0.85f, 1.5f, -1.64f), new Vector3(0.62f, 0.26f, 0.05f), warmWindow);
            Cube("Window Glow Left", house.transform, new Vector3(0.72f, 1.75f, -1.62f), new Vector3(0.7f, 0.7f, 0.06f), warmWindow);
            Cube("Window Glow Right", house.transform, new Vector3(1.55f, 1.75f, -1.62f), new Vector3(0.52f, 0.52f, 0.06f), warmWindow);
            Cone("Roof", house.transform, new Vector3(0f, 3.18f, 0f), new Vector3(5.5f, 1.7f, 4.15f), roof, 4);
            Cylinder("Chimney", house.transform, new Vector3(1.35f, 4f, 0.5f), new Vector3(0.45f, 1.15f, 0.45f), bark, 8);
            ParticleSystem smoke = CreateAmbientParticles("Chimney Smoke", house.transform, new Vector3(1.35f, 4.7f, 0.5f), fogMat, 0.26f, 0.35f, 4f, 4f);
            ParticleSystem.ShapeModule smokeShape = smoke.shape;
            smokeShape.scale = new Vector3(0.35f, 0.1f, 0.35f);

            Light porch = new GameObject("Porch Warm Light").AddComponent<Light>();
            porch.transform.SetParent(house.transform);
            porch.transform.localPosition = new Vector3(-0.9f, 1.9f, -2.1f);
            porch.type = LightType.Point;
            porch.range = 9f;
            porch.color = new Color(1f, 0.52f, 0.18f);
            porch.intensity = 2.5f;
            porch.shadows = LightShadows.Soft;
            porch.gameObject.AddComponent<WarmLightFlicker>();

            for (int i = 0; i < 9; i++)
            {
                Cylinder("Fence Post " + i, house.transform, new Vector3(-6.2f + i * 1.55f, 0.55f, -2.18f), new Vector3(0.12f, 0.82f, 0.12f), bark, 6);
            }
            Cube("Fence Rail", house.transform, new Vector3(0f, 0.78f, -2.2f), new Vector3(13f, 0.13f, 0.1f), bark);
            Cube("Hill Footpath To Door", house.transform, new Vector3(-2.8f, -0.1f, -2.05f), new Vector3(5.8f, 0.06f, 0.75f), path).transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }

        static void CreatePlayer(Transform parent, Vector3 position)
        {
            GameObject player = new GameObject("PlayerBoy");
            player.transform.SetParent(parent);
            player.transform.position = position;
            Rigidbody rb = player.AddComponent<Rigidbody>();
            rb.mass = 1.2f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            CapsuleCollider capsule = player.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0f, 0.8f, 0f);
            capsule.height = 1.8f;
            capsule.radius = 0.32f;
            capsule.material = lowFrictionPhysics;

            GameObject visual = new GameObject("Stylized Boy Model");
            visual.transform.SetParent(player.transform);
            visual.transform.localPosition = Vector3.zero;
            bool usedImportedBoy = false;
            GameObject importedBoyInstance = null;
            GameObject coat = Capsule("Blue Hoodie Coat", visual.transform, new Vector3(0f, 0.84f, 0f), new Vector3(0.46f, 0.74f, 0.34f), shirt);
            Cube("Soft Hoodie", visual.transform, new Vector3(-0.13f, 1.18f, 0f), new Vector3(0.52f, 0.34f, 0.42f), shirt);
            Cube("Warm Scarf", visual.transform, new Vector3(0.08f, 1.25f, 0f), new Vector3(0.5f, 0.12f, 0.44f), Mat("Scarf_WarmRed", new Color(0.72f, 0.16f, 0.1f), 0.5f, 0f));
            Cube("Hoodie Pocket", visual.transform, new Vector3(0.31f, 0.78f, 0f), new Vector3(0.05f, 0.22f, 0.34f), Mat("Pocket_SoftGold", new Color(0.9f, 0.62f, 0.22f), 0.45f, 0f));
            GameObject head = Sphere("Head", visual.transform, new Vector3(0.1f, 1.58f, 0f), new Vector3(0.4f, 0.43f, 0.37f), skin);
            Sphere("Cheek", visual.transform, new Vector3(0.3f, 1.5f, -0.08f), new Vector3(0.12f, 0.08f, 0.08f), Mat("Cheek_Rose", new Color(0.82f, 0.42f, 0.36f), 0.48f, 0f));
            Sphere("Hair Cap", visual.transform, new Vector3(0f, 1.78f, 0f), new Vector3(0.47f, 0.22f, 0.41f), hair);
            Transform[] spikes = new Transform[5];
            for (int i = 0; i < 5; i++)
            {
                GameObject spike = Cone("Hair Spike " + i, visual.transform, new Vector3(-0.16f + i * 0.08f, 1.92f, -0.08f + i * 0.04f), new Vector3(0.16f, 0.22f, 0.14f), hair, 5);
                spike.transform.localRotation = Quaternion.Euler(0f, 0f, -28f + i * 10f);
                spikes[i] = spike.transform;
            }
            GameObject backpack = Cube("Small Backpack", visual.transform, new Vector3(-0.31f, 0.9f, 0.05f), new Vector3(0.2f, 0.56f, 0.44f), clothDark);
            GameObject leftArmPivot = Pivot("Left Arm Pivot", visual.transform, new Vector3(0.03f, 1.16f, 0.28f), Quaternion.Euler(0f, 0f, -5f));
            Cylinder("Left Sleeve", leftArmPivot.transform, new Vector3(0f, -0.25f, 0f), new Vector3(0.085f, 0.48f, 0.085f), shirt, 8);
            Cylinder("Left Wrist", leftArmPivot.transform, new Vector3(0f, -0.52f, 0f), new Vector3(0.065f, 0.12f, 0.065f), skin, 8);
            Sphere("Left Hand", leftArmPivot.transform, new Vector3(0f, -0.61f, 0f), new Vector3(0.105f, 0.105f, 0.105f), skin);
            GameObject rightArmPivot = Pivot("Right Arm Pivot", visual.transform, new Vector3(0.03f, 1.16f, -0.28f), Quaternion.Euler(0f, 0f, 5f));
            Cylinder("Right Sleeve", rightArmPivot.transform, new Vector3(0f, -0.25f, 0f), new Vector3(0.085f, 0.48f, 0.085f), shirt, 8);
            Cylinder("Right Wrist", rightArmPivot.transform, new Vector3(0f, -0.52f, 0f), new Vector3(0.065f, 0.12f, 0.065f), skin, 8);
            Sphere("Right Hand", rightArmPivot.transform, new Vector3(0f, -0.61f, 0f), new Vector3(0.105f, 0.105f, 0.105f), skin);
            GameObject leftLegPivot = Pivot("Left Leg Pivot", visual.transform, new Vector3(0.04f, 0.52f, 0.13f), Quaternion.Euler(0f, 0f, 2f));
            Cylinder("Left Leg", leftLegPivot.transform, new Vector3(0f, -0.29f, 0f), new Vector3(0.09f, 0.58f, 0.09f), clothDark, 8);
            GameObject leftShoe = Sphere("Left Shoe", leftLegPivot.transform, new Vector3(0.11f, -0.6f, 0f), new Vector3(0.22f, 0.09f, 0.13f), Mat("Shoe_DarkBlue", new Color(0.025f, 0.035f, 0.07f), 0.55f, 0f));
            Cube("Left Shoe Sole", leftLegPivot.transform, new Vector3(0.15f, -0.66f, 0f), new Vector3(0.22f, 0.035f, 0.12f), flowerWhite);
            GameObject rightLegPivot = Pivot("Right Leg Pivot", visual.transform, new Vector3(0.04f, 0.52f, -0.13f), Quaternion.Euler(0f, 0f, -2f));
            Cylinder("Right Leg", rightLegPivot.transform, new Vector3(0f, -0.29f, 0f), new Vector3(0.09f, 0.58f, 0.09f), clothDark, 8);
            GameObject rightShoe = Sphere("Right Shoe", rightLegPivot.transform, new Vector3(0.11f, -0.6f, 0f), new Vector3(0.22f, 0.09f, 0.13f), Mat("Shoe_DarkBlue", new Color(0.025f, 0.035f, 0.07f), 0.55f, 0f));
            Cube("Right Shoe Sole", rightLegPivot.transform, new Vector3(0.15f, -0.66f, 0f), new Vector3(0.22f, 0.035f, 0.12f), flowerWhite);
            Sphere("Ear", visual.transform, new Vector3(0.02f, 1.56f, 0.32f), new Vector3(0.08f, 0.1f, 0.045f), skin);
            Sphere("Nose", visual.transform, new Vector3(0.42f, 1.55f, 0f), new Vector3(0.08f, 0.07f, 0.07f), skin);
            Sphere("Eye", visual.transform, new Vector3(0.43f, 1.64f, -0.1f), new Vector3(0.035f, 0.04f, 0.035f), hair);
            Sphere("Eye Catchlight", visual.transform, new Vector3(0.452f, 1.652f, -0.112f), new Vector3(0.012f, 0.012f, 0.012f), flowerWhite);

            if (usedImportedBoy)
            {
                HideGeneratedFallbackModel(visual.transform, importedBoyInstance.transform);
            }

            RemoveColliders(visual);

            ParticleSystem wind = CreateWindParticles(player.transform);
            ParticleSystem fall = CreateFallParticles(player.transform);
            HomewardBoyAnimator animator = visual.AddComponent<HomewardBoyAnimator>();
            SerializedObject animatorData = new SerializedObject(animator);
            animatorData.FindProperty("body").objectReferenceValue = usedImportedBoy ? importedBoyInstance.transform : coat.transform;
            animatorData.FindProperty("head").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "head") : head.transform;
            animatorData.FindProperty("backpack").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "backpack", "bag", "pack") : backpack.transform;
            animatorData.FindProperty("leftArm").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "leftarm", "l_arm", "upperarm_l") : leftArmPivot.transform;
            animatorData.FindProperty("rightArm").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "rightarm", "r_arm", "upperarm_r") : rightArmPivot.transform;
            animatorData.FindProperty("leftLeg").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "leftupleg", "leftleg", "l_leg", "thigh_l") : leftLegPivot.transform;
            animatorData.FindProperty("rightLeg").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "rightupleg", "rightleg", "r_leg", "thigh_r") : rightLegPivot.transform;
            animatorData.FindProperty("leftShoe").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "leftfoot", "lefttoebase", "l_foot", "shoe_l") : leftShoe.transform;
            animatorData.FindProperty("rightShoe").objectReferenceValue = usedImportedBoy ? FindImportedPart(importedBoyInstance.transform, "rightfoot", "righttoebase", "r_foot", "shoe_r") : rightShoe.transform;
            SerializedProperty hairArray = animatorData.FindProperty("hairSpikes");
            hairArray.arraySize = spikes.Length;
            for (int i = 0; i < spikes.Length; i++)
            {
                hairArray.GetArrayElementAtIndex(i).objectReferenceValue = spikes[i];
            }
            animatorData.ApplyModifiedPropertiesWithoutUndo();

            HomewardRunPlayer controller = player.AddComponent<HomewardRunPlayer>();
            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("windParticles").objectReferenceValue = wind;
            so.FindProperty("fallParticles").objectReferenceValue = fall;
            so.FindProperty("visualRoot").objectReferenceValue = visual.transform;
            so.FindProperty("boyAnimator").objectReferenceValue = animator;
            so.ApplyModifiedPropertiesWithoutUndo();

            HomewardCameraFollow cam = Object.FindObjectOfType<HomewardCameraFollow>();
            if (cam != null)
            {
                cam.SetTarget(player.transform);
            }
        }

        static ParticleSystem CreateWindParticles(Transform parent)
        {
            GameObject obj = new GameObject("Wind Breath VFX");
            obj.transform.SetParent(parent);
            obj.transform.localPosition = new Vector3(0.65f, 1.15f, 0f);
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = 0.45f;
            main.startSpeed = 8f;
            main.startSize = 0.16f;
            main.startColor = new Color(0.75f, 0.9f, 1f, 0.38f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = false;
            main.duration = 0.25f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 52) });
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 11f;
            shape.radius = 0.2f;
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = windMat;
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 2.2f;
            return ps;
        }

        static ParticleSystem CreateFallParticles(Transform parent)
        {
            GameObject obj = new GameObject("Fall Dust VFX");
            obj.transform.SetParent(parent);
            obj.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = 0.72f;
            main.startSpeed = 2.8f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.24f);
            main.startColor = new Color(0.24f, 0.2f, 0.16f, 0.45f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = false;
            main.duration = 0.35f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 34) });
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.38f;
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = fogMat;
            return ps;
        }

        static ParticleSystem CreateCelebrationParticles(Transform parent)
        {
            GameObject obj = new GameObject("Home Firework Burst");
            obj.transform.SetParent(parent);
            obj.transform.localPosition = new Vector3(0.25f, 2.2f, -0.3f);
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.75f, 1.45f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2.4f, 5.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.16f);
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.78f, 0.24f, 0.95f),
                new Color(0.35f, 0.75f, 1f, 0.9f));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = false;
            main.duration = 1.6f;
            main.gravityModifier = -0.08f;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[]
            {
                new ParticleSystem.Burst(0f, 52),
                new ParticleSystem.Burst(0.45f, 38),
                new ParticleSystem.Burst(0.9f, 26)
            });
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = warmWindow;
            return ps;
        }

        static void CreateWeather(Transform parent)
        {
            GameObject weather = new GameObject("Dynamic Weather Director");
            weather.transform.SetParent(parent);
            HomewardWeatherDirector director = weather.AddComponent<HomewardWeatherDirector>();

            ParticleSystem fog = CreateAmbientParticles("Rolling Fog Sheets", weather.transform, new Vector3(18f, 1.3f, -2.5f), fogMat, 0.52f, 3.2f, 18f, 18f);
            ParticleSystem lowMist = CreateAmbientParticles("Ground Hugging Mist", weather.transform, new Vector3(18f, 1.08f, -1.2f), fogMat, 0.34f, 1.2f, 16f, 24f);
            ParticleSystem leaves = CreateAmbientParticles("Windblown Leaves", weather.transform, new Vector3(8f, 2.4f, -1.5f), leaf, 0.1f, 3.2f, 12f, 10f);
            ParticleSystem rain = CreateAmbientParticles("Slanted Storm Rain", weather.transform, new Vector3(18f, 5.2f, -2.1f), windMat, 0.065f, 12f, 1.2f, 0f);
            ParticleSystemRenderer rainRenderer = rain.GetComponent<ParticleSystemRenderer>();
            rainRenderer.renderMode = ParticleSystemRenderMode.Stretch;
            rainRenderer.lengthScale = 3.4f;
            CreateFogCurtains(weather.transform);
            Light sun = Object.FindObjectOfType<Light>();
            Camera sceneCamera = Object.FindObjectOfType<Camera>();
            GameObject homeLightObject = GameObject.Find("Porch Warm Light");

            SerializedObject so = new SerializedObject(director);
            so.FindProperty("sun").objectReferenceValue = sun;
            so.FindProperty("sceneCamera").objectReferenceValue = sceneCamera;
            so.FindProperty("fogSheets").objectReferenceValue = fog;
            so.FindProperty("lowMist").objectReferenceValue = lowMist;
            so.FindProperty("driftingLeaves").objectReferenceValue = leaves;
            so.FindProperty("rainStreaks").objectReferenceValue = rain;
            if (homeLightObject != null)
            {
                so.FindProperty("homeLight").objectReferenceValue = homeLightObject.GetComponent<Light>();
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static ParticleSystem CreateAmbientParticles(string name, Transform parent, Vector3 position, Material material, float size, float speed, float lifetime, float rate)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            obj.transform.position = position;
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = lifetime;
            main.startSpeed = speed;
            main.startSize = size;
            main.startColor = Color.white;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(95f, 3f, 8f);
            ParticleSystem.VelocityOverLifetimeModule velocity = ps.velocityOverLifetime;
            velocity.enabled = true;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.45f, 0.2f);
            velocity.y = new ParticleSystem.MinMaxCurve(-0.05f, 0.08f);
            velocity.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.08f);
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = material;
            renderer.sortingFudge = 2f;
            return ps;
        }

        static void CreateObstacles(Transform parent)
        {
            CreateStoneScatter(parent, new Vector3(-8f, 1.03f, 1.55f), 6);
            CreateWindRock(parent, "Practice Stone Windable", new Vector3(-6.2f, 1.1f, 1.35f), new Vector3(1.15f, 0.85f, 1.05f), WindableObstacle.WindResponse.PushAway, 1.1f);
            CreateSapling(parent, new Vector3(3.5f, 1f, -0.95f), 1.25f, 1.05f);
            CreateRockClusterGate(parent, new Vector3(6.4f, 1.05f, 0.35f), "Early Rubble Squeeze Gate", WindableObstacle.WindResponse.PushAway, 1.25f);
            CreateWindRock(parent, "Main Cracked Boulder Gate", new Vector3(10.8f, 1.36f, 0f), new Vector3(2.95f, 1.75f, 3.9f), WindableObstacle.WindResponse.BreakApart, 2.35f);
            CreateSapling(parent, new Vector3(12.9f, 1f, 1.45f), 1.15f, 1.0f);
            CreateRockClusterGate(parent, new Vector3(15.4f, 1.05f, 0f), "Split Stone Cluster Gate", WindableObstacle.WindResponse.PushAway, 1.65f);
            CreateWindRock(parent, "Side Loose Stone Windable", new Vector3(17.4f, 1.14f, -1.85f), new Vector3(1.15f, 0.9f, 1.15f), WindableObstacle.WindResponse.PushAway, 1.35f);
            CreateFallenTreeGate(parent, new Vector3(21.2f, 1.04f, 0f), -7f, 1.05f, WindableObstacle.WindResponse.BreakApart, 1.55f);
            CreateStoneScatter(parent, new Vector3(22f, 1.03f, -0.95f), 7);
            CreateFallenTreeGate(parent, new Vector3(24.1f, 1.03f, 0.25f), 17f, 1.05f, WindableObstacle.WindResponse.BreakApart, 1.65f);
            CreateWindRock(parent, "Wide Cracked Boulder Gate", new Vector3(26.7f, 1.34f, -0.15f), new Vector3(2.75f, 1.65f, 3.55f), WindableObstacle.WindResponse.BreakApart, 2.1f);
            CreateRockClusterGate(parent, new Vector3(30.4f, 1.05f, 0.1f), "Low Rubble Push Gate", WindableObstacle.WindResponse.PushAway, 1.45f);
            CreateSapling(parent, new Vector3(33f, 1f, 0f), 1.55f, 1.45f);
            CreateFallenTreeGate(parent, new Vector3(35.7f, 1.03f, 0f), 9f, 1.18f, WindableObstacle.WindResponse.BreakApart, 1.75f);
            CreateWindRock(parent, "Heavy Boulder Push Gate", new Vector3(39.2f, 1.35f, 0.05f), new Vector3(2.65f, 1.7f, 3.25f), WindableObstacle.WindResponse.PushAway, 3.4f);
            CreateRockClusterGate(parent, new Vector3(43.8f, 1.05f, -0.15f), "Late Broken Stone Maze", WindableObstacle.WindResponse.PushAway, 1.7f);
            CreateStoneScatter(parent, new Vector3(43.5f, 1.03f, 0.75f), 6);
            CreateWindRock(parent, "Final Loose Boulder Gate", new Vector3(47.2f, 1.22f, 0f), new Vector3(1.75f, 1.2f, 2.45f), WindableObstacle.WindResponse.PushAway, 1.8f);
            CreateSapling(parent, new Vector3(50.1f, 1f, -1.1f), 1.18f, 1.05f);
        }

        static void CreateFailureZones(Transform parent)
        {
            CreateRavine(parent, "Subtle Mist Crack A", new Vector3(6.8f, 0.985f, 0f), new Vector3(2.55f, 0.08f, 1.25f), new Vector2(3.5f, 17.5f), new Vector2(-2.35f, 2.35f));
            CreateRavine(parent, "Subtle Mist Crack B", new Vector3(20f, 0.985f, 0f), new Vector3(2.15f, 0.08f, 1.05f), new Vector2(14f, 30f), new Vector2(-2.45f, 2.45f));
            CreateRavine(parent, "Hidden Fog Crack C", new Vector3(32f, 0.985f, 0f), new Vector3(2.8f, 0.08f, 1.25f), new Vector2(26f, 43f), new Vector2(-2.35f, 2.35f));
            CreateRavine(parent, "Thin Grass Crack D", new Vector3(40f, 0.988f, 0f), new Vector3(1.75f, 0.075f, 0.92f), new Vector2(33f, 49f), new Vector2(-2.5f, 2.5f));
            CreateRavine(parent, "Near Home Hidden Crack E", new Vector3(48f, 0.988f, 0f), new Vector3(2.35f, 0.075f, 1.1f), new Vector2(41f, 51.5f), new Vector2(-2.35f, 2.35f));
        }

        static void CreateRavine(Transform parent, string name, Vector3 position, Vector3 size, Vector2 xRange, Vector2 zRange)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.position = position;
            GameObject drop = Cube("Dark Drop Opening Visual", root.transform, Vector3.zero, size, ravineDark);
            GameObject frontLip = Cube("Broken Grass Lip Front Visual", root.transform, new Vector3(0f, 0.06f, -size.z * 0.52f), new Vector3(size.x * 1.05f, 0.08f, 0.18f), grassDark);
            GameObject backLip = Cube("Broken Grass Lip Back Visual", root.transform, new Vector3(0f, 0.06f, size.z * 0.52f), new Vector3(size.x * 1.05f, 0.08f, 0.18f), grassDark);
            Object.DestroyImmediate(drop.GetComponent<Collider>());
            Object.DestroyImmediate(frontLip.GetComponent<Collider>());
            Object.DestroyImmediate(backLip.GetComponent<Collider>());
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.55f, 0f);
            trigger.size = new Vector3(size.x * 0.92f, 1.1f, size.z * 0.85f);
            FallHazard hazard = root.AddComponent<FallHazard>();
            SerializedObject so = new SerializedObject(hazard);
            so.FindProperty("fallPush").vector3Value = new Vector3(0.25f, -1f, 0f);
            so.FindProperty("randomXRange").vector2Value = xRange;
            so.FindProperty("randomZRange").vector2Value = zRange;
            so.FindProperty("randomYawRange").vector2Value = new Vector2(-18f, 18f);
            so.FindProperty("randomWidthScaleRange").vector2Value = new Vector2(0.78f, 1.45f);
            so.FindProperty("randomDepthScaleRange").vector2Value = new Vector2(0.72f, 1.32f);
            so.ApplyModifiedPropertiesWithoutUndo();

            for (int i = 0; i < 6; i++)
            {
                GameObject stone = CreateBoulderMesh("Loose Edge Stone " + i, root.transform.position + new Vector3(Random.Range(-size.x * 0.5f, size.x * 0.5f), 0.12f, Random.value > 0.5f ? -size.z * 0.65f : size.z * 0.65f), Vector3.one * Random.Range(0.18f, 0.38f), rockDark, root.transform, 8);
                RemoveColliders(stone);
            }
        }

        static void CreateRockClusterGate(Transform parent, Vector3 center, string name, WindableObstacle.WindResponse response, float resistance)
        {
            CreateWindRock(parent, name + " Left Slab", center + new Vector3(0f, 0.14f, -1.25f), new Vector3(1.45f, 1.05f, 1.25f), response, resistance);
            CreateWindRock(parent, name + " Middle Boulder", center + new Vector3(0.25f, 0.28f, 0f), new Vector3(1.9f, 1.35f, 1.55f), response, resistance + 0.25f);
            CreateWindRock(parent, name + " Right Slab", center + new Vector3(-0.18f, 0.12f, 1.22f), new Vector3(1.35f, 0.95f, 1.2f), response, resistance);
        }

        static void CreateFallenTreeGate(Transform parent, Vector3 position, float yaw, float scale, WindableObstacle.WindResponse response, float resistance)
        {
            GameObject root = new GameObject(response == WindableObstacle.WindResponse.BreakApart ? "Breakable Fallen Tree Gate" : "Pushable Fallen Tree Gate");
            root.transform.SetParent(parent);
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            root.transform.localScale = Vector3.one * scale;

            GameObject trunk = Cylinder("Cross Trunk", root.transform, new Vector3(0f, 0.55f, 0f), new Vector3(0.36f, 2.65f, 0.36f), bark, 9);
            trunk.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Cylinder("Short Branch A", root.transform, new Vector3(0.05f, 0.78f, -0.9f), new Vector3(0.12f, 0.9f, 0.12f), bark, 6).transform.localRotation = Quaternion.Euler(55f, 0f, -28f);
            Cylinder("Short Branch B", root.transform, new Vector3(-0.05f, 0.72f, 1.05f), new Vector3(0.1f, 0.78f, 0.1f), bark, 6).transform.localRotation = Quaternion.Euler(118f, 0f, 24f);
            Sphere("Fallen Leaf Clump A", root.transform, new Vector3(0.1f, 0.75f, -1.85f), new Vector3(0.72f, 0.48f, 0.68f), leaf);
            Sphere("Fallen Leaf Clump B", root.transform, new Vector3(-0.1f, 0.7f, 1.85f), new Vector3(0.62f, 0.42f, 0.58f), leafDark);

            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.72f, 0f);
            collider.size = new Vector3(0.85f, 1.05f, 4.95f);
            collider.material = lowFrictionPhysics;
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = Mathf.Max(4.5f, resistance * 3.2f);
            rb.drag = 1.2f;
            rb.angularDrag = 1.4f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            WindableObstacle obstacle = root.AddComponent<WindableObstacle>();
            SerializedObject so = new SerializedObject(obstacle);
            so.FindProperty("response").enumValueIndex = (int)response;
            so.FindProperty("resistance").floatValue = resistance;
            if (response == WindableObstacle.WindResponse.BreakApart)
            {
                so.FindProperty("breakParticles").objectReferenceValue = CreateLeafBreakParticles(root.transform);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        static void CreateWindRock(Transform parent, string name, Vector3 position, Vector3 scale, WindableObstacle.WindResponse response, float resistance)
        {
            GameObject rockObj = CreateBoulderMesh(name, position, scale, response == WindableObstacle.WindResponse.Immovable ? rockDark : rock, parent, 12);
            Rigidbody rb = rockObj.AddComponent<Rigidbody>();
            rb.mass = response == WindableObstacle.WindResponse.Immovable ? 1000f : Mathf.Max(3.5f, resistance * 3.2f);
            rb.drag = 1.15f;
            rb.angularDrag = 1.2f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.constraints = response == WindableObstacle.WindResponse.Immovable
                ? RigidbodyConstraints.FreezeAll
                : RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            SphereCollider collider = rockObj.AddComponent<SphereCollider>();
            collider.center = new Vector3(0f, 0.12f, 0f);
            collider.radius = 0.72f;
            collider.material = lowFrictionPhysics;
            WindableObstacle obstacle = rockObj.AddComponent<WindableObstacle>();
            SerializedObject so = new SerializedObject(obstacle);
            so.FindProperty("response").enumValueIndex = (int)response;
            so.FindProperty("resistance").floatValue = resistance;
            if (response == WindableObstacle.WindResponse.BreakApart)
            {
                so.FindProperty("breakParticles").objectReferenceValue = CreateRockBreakParticles(rockObj.transform);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static ParticleSystem CreateRockBreakParticles(Transform parent)
        {
            GameObject obj = new GameObject("Rock Break Burst");
            obj.transform.SetParent(parent);
            obj.transform.localPosition = Vector3.up * 0.55f;
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 1.1f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
            main.startColor = new Color(0.4f, 0.4f, 0.36f, 0.8f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = false;
            main.duration = 0.3f;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 30) });
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = rock;
            return ps;
        }

        static void CreateStoneScatter(Transform parent, Vector3 center, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-1.35f, 1.35f), 0f, Random.Range(-0.75f, 0.75f));
                GameObject pebble = CreateBoulderMesh("Loose Path Pebble " + i, center + offset, Vector3.one * Random.Range(0.18f, 0.34f), rock, parent, 8);
                RemoveColliders(pebble);
            }
        }

        static void CreateFallenTree(Transform parent, Vector3 position, bool windable)
        {
            GameObject root = new GameObject(windable ? "Fallen Tree Windable" : "Fallen Tree");
            root.transform.SetParent(parent);
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, 0f, -9f);
            Cylinder("Fallen Trunk", root.transform, Vector3.zero, new Vector3(0.42f, 4.7f, 0.42f), bark, 9).transform.rotation = Quaternion.Euler(0f, 0f, 82f);
            Sphere("Fallen Crown", root.transform, new Vector3(2f, 0.3f, 0.05f), new Vector3(1.15f, 0.75f, 0.9f), leaf);
            Cylinder("Broken Branch A", root.transform, new Vector3(-0.25f, 0.2f, 0.1f), new Vector3(0.12f, 1.4f, 0.12f), bark, 6).transform.rotation = Quaternion.Euler(0f, 0f, 38f);
            Cylinder("Broken Branch B", root.transform, new Vector3(0.8f, 0.35f, -0.1f), new Vector3(0.1f, 1.2f, 0.1f), bark, 6).transform.rotation = Quaternion.Euler(0f, 0f, 126f);
            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0.55f, 0.3f, 0f);
            collider.size = new Vector3(4.25f, 0.56f, 0.95f);
            collider.material = lowFrictionPhysics;
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = 3f;
            rb.drag = 0.6f;
            rb.angularDrag = 0.8f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            WindableObstacle obstacle = root.AddComponent<WindableObstacle>();
            SerializedObject so = new SerializedObject(obstacle);
            so.FindProperty("response").enumValueIndex = (int)WindableObstacle.WindResponse.PushAway;
            so.FindProperty("resistance").floatValue = 1.6f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void CreateSapling(Transform parent, Vector3 position, float scale = 1f, float resistance = 0.9f)
        {
            GameObject root = new GameObject("Brittle Tree Wind Gate");
            root.transform.SetParent(parent);
            root.transform.position = position;
            root.transform.localScale = Vector3.one * scale;
            Cylinder("Sapling Trunk", root.transform, new Vector3(0f, 0.82f, 0f), new Vector3(0.24f, 1.85f, 0.24f), bark, 7);
            Sphere("Sapling Leaves", root.transform, new Vector3(0f, 1.95f, 0f), new Vector3(1.25f, 0.95f, 1.05f), leaf);
            Sphere("Side Leaves", root.transform, new Vector3(0.7f, 1.58f, -0.15f), new Vector3(0.75f, 0.58f, 0.65f), leafDark);
            CapsuleCollider collider = root.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0f, 1.05f, 0f);
            collider.height = 2.45f;
            collider.radius = 0.58f;
            collider.material = lowFrictionPhysics;
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = Mathf.Max(3f, resistance * 2.6f);
            rb.drag = 1.1f;
            rb.angularDrag = 1.2f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            WindableObstacle obstacle = root.AddComponent<WindableObstacle>();
            SerializedObject so = new SerializedObject(obstacle);
            so.FindProperty("response").enumValueIndex = (int)WindableObstacle.WindResponse.BreakApart;
            so.FindProperty("resistance").floatValue = resistance;
            so.FindProperty("breakParticles").objectReferenceValue = CreateLeafBreakParticles(root.transform);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static ParticleSystem CreateLeafBreakParticles(Transform parent)
        {
            GameObject obj = new GameObject("Leaf Break Burst");
            obj.transform.SetParent(parent);
            obj.transform.localPosition = Vector3.up * 1.25f;
            ParticleSystem ps = obj.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.4f, 3.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = new Color(0.38f, 0.62f, 0.2f, 0.85f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.loop = false;
            main.duration = 0.35f;
            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 38) });
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.38f;
            ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.material = leaf;
            return ps;
        }

        static void CreateDecoration(Transform parent)
        {
            for (int i = 0; i < 18; i++)
            {
                CreateTree(parent, new Vector3(-25f + i * 7.2f, 1f, Random.value > 0.5f ? -3.6f : 3.5f), Random.Range(0.75f, 1.25f));
            }

            for (int i = 0; i < 54; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-28f, 52f), 1.02f, Random.Range(-3.6f, 3.6f));
                CreateGrassTuft(parent, pos, Random.Range(0.65f, 1.2f));
            }

            for (int i = 0; i < 26; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-28f, 52f), 1.08f, Random.Range(-3.7f, 3.7f));
                CreateFlower(parent, pos, Random.Range(0.65f, 1.1f), i % 2 == 0 ? flowerWhite : flowerYellow);
            }

            for (int i = 0; i < 14; i++)
            {
                GameObject pebble = CreateBoulderMesh("Scenery Pebble " + i, new Vector3(Random.Range(-24f, 52f), 1.02f, Random.Range(-3.8f, 3.8f)), Vector3.one * Random.Range(0.28f, 0.55f), rock, parent, 8);
                RemoveColliders(pebble);
            }
        }

        static void CreateGoal(Vector3 position, Transform parent)
        {
            GameObject goal = new GameObject("Home Arrival Trigger");
            goal.transform.SetParent(parent);
            goal.transform.position = position;
            BoxCollider collider = goal.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = new Vector3(3.6f, 3.2f, 4f);
            ParticleSystem fireworks = CreateCelebrationParticles(goal.transform);
            HomeGoal homeGoal = goal.AddComponent<HomeGoal>();
            SerializedObject so = new SerializedObject(homeGoal);
            so.FindProperty("celebrationParticles").objectReferenceValue = fireworks;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void CreatePostProcess(Transform parent)
        {
            GameObject volumeObject = new GameObject("Soft Camera Grade");
            volumeObject.transform.SetParent(parent);
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Homeward Run Soft Grade";
            Vignette vignette = profile.Add<Vignette>();
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.52f);
            Bloom bloom = profile.Add<Bloom>();
            bloom.intensity.Override(0.35f);
            bloom.threshold.Override(1.1f);
            ColorAdjustments color = profile.Add<ColorAdjustments>();
            color.saturation.Override(-6f);
            color.contrast.Override(8f);
            volume.profile = profile;
        }

        static GameObject Cube(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent);
            obj.transform.localPosition = localPosition;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        static GameObject Pivot(string name, Transform parent, Vector3 localPosition, Quaternion localRotation)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            obj.transform.localPosition = localPosition;
            obj.transform.localRotation = localRotation;
            obj.transform.localScale = Vector3.one;
            return obj;
        }

        static GameObject Sphere(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.name = name;
            obj.transform.SetParent(parent);
            obj.transform.localPosition = localPosition;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        static GameObject Capsule(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            obj.name = name;
            obj.transform.SetParent(parent);
            obj.transform.localPosition = localPosition;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        static GameObject Cylinder(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material, int sides)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            obj.name = name;
            obj.transform.SetParent(parent);
            obj.transform.localPosition = localPosition;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        static GameObject Cone(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material, int sides)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            obj.transform.localPosition = localPosition;
            obj.transform.localScale = scale;
            MeshFilter filter = obj.AddComponent<MeshFilter>();
            MeshRenderer renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;

            Vector3[] verts = new Vector3[sides + 2];
            int[] tris = new int[sides * 6];
            verts[0] = Vector3.up * 0.5f;
            verts[sides + 1] = Vector3.down * 0.5f;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides + Mathf.PI * 0.25f;
                verts[i + 1] = new Vector3(Mathf.Cos(angle) * 0.5f, -0.5f, Mathf.Sin(angle) * 0.5f);
            }

            int index = 0;
            for (int i = 0; i < sides; i++)
            {
                int next = i == sides - 1 ? 1 : i + 2;
                tris[index++] = 0;
                tris[index++] = i + 1;
                tris[index++] = next;
                tris[index++] = sides + 1;
                tris[index++] = next;
                tris[index++] = i + 1;
            }

            Mesh mesh = new Mesh { name = name + " Mesh", vertices = verts, triangles = tris };
            mesh.RecalculateNormals();
            filter.sharedMesh = mesh;
            obj.AddComponent<MeshCollider>().convex = true;
            return obj;
        }

        static GameObject CreateBoulderMesh(string name, Vector3 position, Vector3 scale, Material material, Transform parent, int points)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            obj.transform.position = position;
            obj.transform.localScale = scale;
            MeshFilter filter = obj.AddComponent<MeshFilter>();
            MeshRenderer renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;

            Vector3[] verts =
            {
                new Vector3(0f, 0.58f, 0f),
                new Vector3(-0.48f, 0.2f, -0.35f), new Vector3(0.1f, 0.22f, -0.55f), new Vector3(0.52f, 0.12f, -0.2f),
                new Vector3(0.45f, 0.16f, 0.35f), new Vector3(-0.12f, 0.2f, 0.58f), new Vector3(-0.55f, 0.12f, 0.22f),
                new Vector3(-0.36f, -0.45f, -0.26f), new Vector3(0.26f, -0.5f, -0.34f), new Vector3(0.5f, -0.42f, 0.18f),
                new Vector3(-0.08f, -0.48f, 0.5f), new Vector3(-0.55f, -0.36f, 0.02f)
            };

            int[] tris =
            {
                0,1,2, 0,2,3, 0,3,4, 0,4,5, 0,5,6, 0,6,1,
                1,7,2, 2,7,8, 2,8,3, 3,8,9, 3,9,4, 4,9,10,
                4,10,5, 5,10,11, 5,11,6, 6,11,7, 6,7,1,
                7,10,8, 8,10,9, 7,11,10
            };

            Mesh mesh = new Mesh { name = name + " Mesh", vertices = verts, triangles = tris };
            mesh.RecalculateNormals();
            filter.sharedMesh = mesh;
            return obj;
        }

        static void CreateTree(Transform parent, Vector3 position, float scale)
        {
            if (importedStylizedTree != null && scale > 0.82f && Random.value > 0.35f)
            {
                GameObject imported = InstantiateImported(importedStylizedTree, parent, position, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), 3.1f * scale);
                imported.name = "Imported Stylized Oak";
                RemoveColliders(imported);
                return;
            }

            GameObject tree = new GameObject("Low Poly Tree");
            tree.transform.SetParent(parent);
            tree.transform.position = position;
            tree.transform.localScale = Vector3.one * scale;
            Cylinder("Trunk", tree.transform, new Vector3(0f, 0.85f, 0f), new Vector3(0.28f, 1.7f, 0.28f), bark, 8);
            Sphere("Crown", tree.transform, new Vector3(0f, 2.1f, 0f), new Vector3(1.3f, 1.05f, 1.1f), leaf);
            Sphere("Small Crown", tree.transform, new Vector3(0.65f, 1.75f, -0.1f), new Vector3(0.72f, 0.58f, 0.55f), leafDark);
            RemoveColliders(tree);
        }

        static bool TryCreateImportedBoy(Transform parent, out GameObject boy)
        {
            boy = null;
            if (importedBoy == null)
            {
                return false;
            }

            boy = new GameObject("Imported Low Poly Boy");
            boy.transform.SetParent(parent);
            boy.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            boy.transform.localRotation = Quaternion.identity;
            boy.transform.localScale = Vector3.one;

            GameObject mesh = InstantiateImported(importedBoy, boy.transform, Vector3.zero, Quaternion.Euler(0f, 90f, 0f), 1.72f);
            mesh.name = "SkyPirate Mesh";
            CenterImportedModelOnPivot(boy.transform);
            boy.name = "Imported Low Poly Boy";
            RemoveColliders(boy);
            ApplyMaterialToRenderers(boy, skyPirateMaterial);
            return true;
        }

        static bool TryCreateStudentStickman(Transform parent, out GameObject boy)
        {
            boy = null;
            if (importedStudentStickman == null)
            {
                return false;
            }

            boy = InstantiateImported(importedStudentStickman, parent, new Vector3(0f, 0.01f, 0f), Quaternion.Euler(0f, 90f, 0f), 1.82f);
            boy.name = "Student Stickman Boy";
            boy.transform.localPosition = new Vector3(0f, 0.01f, 0f);
            CenterImportedModelOnPivot(boy.transform);
            RemoveColliders(boy);
            UpgradeRendererMaterials(boy);
            return true;
        }

        static void UpgradeRendererMaterials(GameObject instance)
        {
            if (instance == null)
            {
                return;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] materials = renderers[i].sharedMaterials;
                for (int j = 0; j < materials.Length; j++)
                {
                    if (materials[j] != null && shader != null)
                    {
                        materials[j].shader = shader;
                    }
                }
                renderers[i].sharedMaterials = materials;
            }
        }

        static void CenterImportedModelOnPivot(Transform pivot)
        {
            Renderer[] renderers = pivot.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                return;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            Vector3 localCenter = pivot.InverseTransformPoint(bounds.center);
            float localBottom = pivot.InverseTransformPoint(new Vector3(bounds.center.x, bounds.min.y, bounds.center.z)).y;
            for (int i = 0; i < pivot.childCount; i++)
            {
                Transform child = pivot.GetChild(i);
                child.localPosition -= new Vector3(localCenter.x, localBottom, localCenter.z);
            }
        }

        static Transform FindImportedPart(Transform root, params string[] tokens)
        {
            if (root == null || tokens == null)
            {
                return null;
            }

            Transform[] children = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < children.Length; i++)
            {
                    string normalized = children[i].name.ToLowerInvariant().Replace(" ", "").Replace("-", "").Replace("_", "").Replace(":", "");
                for (int j = 0; j < tokens.Length; j++)
                {
                    string token = tokens[j].ToLowerInvariant().Replace(" ", "").Replace("-", "").Replace("_", "").Replace(":", "");
                    if (normalized.Contains(token))
                    {
                        return children[i];
                    }
                }
            }

            return null;
        }

        static void ApplyMaterialToRenderers(GameObject instance, Material material)
        {
            if (instance == null || material == null)
            {
                return;
            }

            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Material[] materials = renderers[i].sharedMaterials;
                for (int j = 0; j < materials.Length; j++)
                {
                    materials[j] = material;
                }
                renderers[i].sharedMaterials = materials;
            }
        }

        static void HideGeneratedFallbackModel(Transform visualRoot, Transform importedRoot)
        {
            for (int i = visualRoot.childCount - 1; i >= 0; i--)
            {
                Transform child = visualRoot.GetChild(i);
                if (child == importedRoot || child.IsChildOf(importedRoot))
                {
                    continue;
                }

                child.gameObject.SetActive(false);
            }
        }

        static GameObject InstantiateImported(GameObject asset, Transform parent, Vector3 position, Quaternion rotation, float targetHeight)
        {
            GameObject instance = Object.Instantiate(asset, parent);
            instance.transform.localPosition = position;
            instance.transform.localRotation = rotation;
            instance.transform.localScale = Vector3.one;
            NormalizeHeight(instance, targetHeight);
            return instance;
        }

        static void NormalizeHeight(GameObject instance, float targetHeight)
        {
            Renderer[] renderers = instance.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                return;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            if (bounds.size.y <= 0.001f)
            {
                return;
            }

            float factor = targetHeight / bounds.size.y;
            instance.transform.localScale *= factor;
        }

        static void RemoveColliders(GameObject instance)
        {
            Collider[] colliders = instance.GetComponentsInChildren<Collider>();
            for (int i = colliders.Length - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(colliders[i]);
            }
        }

        static void CreateInvisibleBoundary(string name, Transform parent, Vector3 position, Vector3 scale)
        {
            GameObject boundary = new GameObject(name);
            boundary.transform.SetParent(parent);
            boundary.transform.localPosition = position;
            boundary.transform.localScale = scale;
            boundary.AddComponent<BoxCollider>();
        }

        static void CreateFogCurtains(Transform parent)
        {
            for (int i = 0; i < 7; i++)
            {
                float x = -12f + i * 10.5f;
                GameObject curtain = Cube("Soft Fog Curtain " + i, parent, new Vector3(x, 1.55f + Random.Range(-0.25f, 0.35f), -1.35f + Random.Range(-0.4f, 0.8f)), new Vector3(Random.Range(4.5f, 8.5f), 1.2f, 0.05f), fogGlow);
                curtain.transform.localRotation = Quaternion.Euler(0f, Random.Range(-5f, 5f), 0f);
                Object.DestroyImmediate(curtain.GetComponent<Collider>());
            }
        }

        static void CreatePine(Transform parent, Vector3 position, float scale)
        {
            GameObject pine = new GameObject("Background Pine");
            pine.transform.SetParent(parent);
            pine.transform.position = position;
            pine.transform.localScale = Vector3.one * scale;
            Cylinder("Pine Trunk", pine.transform, new Vector3(0f, 0.75f, 0f), new Vector3(0.18f, 1.5f, 0.18f), bark, 7);
            Cone("Pine Top", pine.transform, new Vector3(0f, 2.05f, 0f), new Vector3(1.35f, 2.2f, 1.35f), leafDark, 7);
            Cone("Pine Mid", pine.transform, new Vector3(0f, 1.45f, 0f), new Vector3(1.65f, 1.55f, 1.65f), leafDark, 7);
            RemoveColliders(pine);
        }

        static void CreateCloud(Transform parent, Vector3 position, float scale)
        {
            GameObject cloud = new GameObject("Low Cloud");
            cloud.transform.SetParent(parent);
            cloud.transform.position = position;
            cloud.transform.localScale = Vector3.one * scale;
            Material cloudMat = Mat("Cloud_Soft", new Color(0.78f, 0.82f, 0.86f), 0.8f, 0f);
            Sphere("Cloud A", cloud.transform, Vector3.zero, new Vector3(1.8f, 0.5f, 0.6f), cloudMat);
            Sphere("Cloud B", cloud.transform, new Vector3(0.9f, 0.1f, 0f), new Vector3(1.1f, 0.45f, 0.5f), cloudMat);
            Sphere("Cloud C", cloud.transform, new Vector3(-0.8f, 0.08f, 0f), new Vector3(1.2f, 0.42f, 0.48f), cloudMat);
            RemoveColliders(cloud);
        }

        static void CreateGrassTuft(Transform parent, Vector3 position, float scale)
        {
            GameObject tuft = new GameObject("Grass Tuft");
            tuft.transform.SetParent(parent);
            tuft.transform.position = position;
            tuft.transform.localScale = Vector3.one * scale;
            for (int i = 0; i < 3; i++)
            {
                GameObject blade = Cube("Blade", tuft.transform, new Vector3((i - 1) * 0.08f, 0.12f, 0f), new Vector3(0.045f, 0.24f + i * 0.04f, 0.045f), leafDark);
                blade.transform.localRotation = Quaternion.Euler(0f, 0f, -22f + i * 22f);
            }
            RemoveColliders(tuft);
        }

        static void CreateFlower(Transform parent, Vector3 position, float scale, Material blossom)
        {
            GameObject flower = new GameObject("Tiny Meadow Flower");
            flower.transform.SetParent(parent);
            flower.transform.position = position;
            flower.transform.localScale = Vector3.one * scale;
            Cylinder("Stem", flower.transform, new Vector3(0f, 0.13f, 0f), new Vector3(0.025f, 0.28f, 0.025f), leafDark, 5);
            Sphere("Petal A", flower.transform, new Vector3(0.05f, 0.32f, 0f), new Vector3(0.07f, 0.045f, 0.045f), blossom);
            Sphere("Petal B", flower.transform, new Vector3(-0.05f, 0.32f, 0f), new Vector3(0.07f, 0.045f, 0.045f), blossom);
            Sphere("Petal C", flower.transform, new Vector3(0f, 0.35f, 0.04f), new Vector3(0.055f, 0.045f, 0.055f), blossom);
            Sphere("Flower Center", flower.transform, new Vector3(0f, 0.32f, 0f), new Vector3(0.045f, 0.04f, 0.045f), flowerYellow);
            RemoveColliders(flower);
        }
    }
}












