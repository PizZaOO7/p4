using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Сборка сцены задания №4 «Машина (картинг)».
/// Меню: Course → Build Assignment 04.
/// </summary>
public static class Assignment04SceneBuilder
{
    const string ScenePath = "Assets/Scenes/04-Karting.unity";
    const string InputPath = "Assets/Input/KartControls.inputactions";

    [MenuItem("Course/Build Assignment 04")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        BuildLight();
        BuildGround();

        var checkpoints = BuildTrack();
        var kart = BuildKart();
        var tracker = kart.AddComponent<LapTracker>();
        tracker.SetCheckpoints(checkpoints);

        BuildCamera(kart.transform);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorSceneManager.OpenScene(ScenePath);

        PlayerSettings.runInBackground = true;
        AssetDatabase.SaveAssets();

        Debug.Log("[Course] Assignment 04 scene built: " + ScenePath);
    }

    static void BuildLight()
    {
        var go = new GameObject("Directional Light");
        var light = go.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.color = new Color(1f, 0.96f, 0.88f);
        go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    static Material MakeMaterial(string name, Color color, float smoothness = 0.4f)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        var mat = new Material(shader);
        mat.name = name;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        else mat.color = color;
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        return mat;
    }

    static PhysicsMaterial MakeFrictionless()
    {
        var pm = new PhysicsMaterial("Frictionless");
        pm.dynamicFriction = 0f;
        pm.staticFriction = 0f;
        pm.bounciness = 0f;
        pm.frictionCombine = PhysicsMaterialCombine.Minimum;
        return pm;
    }

    static void BuildGround()
    {
        var groundMat = MakeMaterial("Ground", new Color(0.25f, 0.35f, 0.22f));
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(4000f, 1f, 4000f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // Разметка стартовой зоны — под контрольной точкой №1 (визуально, без коллайдеров).
        var lineMat = MakeMaterial("StartLine", new Color(0.92f, 0.92f, 0.9f), 0.3f);
        var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = "StartLine";
        line.transform.position = new Vector3(0f, 0.011f, 60f);
        line.transform.localScale = new Vector3(8f, 0.02f, 0.5f);
        line.GetComponent<Renderer>().sharedMaterial = lineMat;
        Object.DestroyImmediate(line.GetComponent<Collider>());
    }

    /// <summary>
    /// Круговая трасса: 8 контрольных точек по окружности радиуса 60 м.
    /// Точка №1 (индекс 0) — старт/финиш. Каждая точка: визуальный диск,
    /// триггер-коробка для фиксации прохождения и номер.
    /// </summary>
    static TrackCheckpoint[] BuildTrack()
    {
        const int count = 8;
        const float radius = 60f;

        var startMat = MakeMaterial("CheckpointStart", new Color(0.95f, 0.35f, 0.15f), 0.4f);
        var markMat = MakeMaterial("CheckpointMark", new Color(0.95f, 0.85f, 0.2f), 0.4f);
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var checkpoints = new TrackCheckpoint[count];
        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2f / count;   // 0 — направление +Z (курс картинга со старта)
            var pos = new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);

            var go = new GameObject("Checkpoint_" + (i + 1));
            go.transform.position = pos;

            // Визуальный диск (без коллайдера).
            var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = "Marker";
            disc.transform.SetParent(go.transform, false);
            disc.transform.localPosition = new Vector3(0f, 0.03f, 0f);
            disc.transform.localScale = new Vector3(8f, 0.03f, 8f);
            disc.GetComponent<Renderer>().sharedMaterial = i == 0 ? startMat : markMat;
            Object.DestroyImmediate(disc.GetComponent<Collider>());

            // Триггер: коробка 8×4×8 над землёй — картинг проходит сквозь неё.
            var trigger = new GameObject("Trigger");
            trigger.transform.SetParent(go.transform, false);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 2f, 0f);
            box.size = new Vector3(8f, 4f, 8f);

            // Номер точки, читаемый с центра круга.
            var number = new GameObject("Number");
            number.transform.SetParent(go.transform, false);
            number.transform.localPosition = new Vector3(0f, 5f, 0f);
            number.transform.rotation = Quaternion.LookRotation(pos.normalized);
            var text = number.AddComponent<TextMesh>();
            text.text = (i + 1).ToString();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.characterSize = 0.6f;
            text.fontSize = 48;
            text.color = Color.white;
            text.font = font;
            number.GetComponent<MeshRenderer>().sharedMaterial = font.material;

            var cp = go.AddComponent<TrackCheckpoint>();
            cp.SetIndex(i);
            checkpoints[i] = cp;
        }

        return checkpoints;
    }

    static GameObject BuildKart()
    {
        // --- Корпус Kart ---
        var kart = new GameObject("Kart");
        kart.transform.position = new Vector3(0f, 0f, 0f);

        var rb = kart.AddComponent<Rigidbody>();
        rb.mass = 220f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        var phys = MakeFrictionless();
        var box = kart.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.17f, 0f);
        box.size = new Vector3(1.1f, 0.3f, 1.8f);
        box.sharedMaterial = phys;

        // --- Визуальный корпус ---
        var chassisMat = MakeMaterial("KartBody", new Color(0.75f, 0.15f, 0.12f), 0.6f);
        var chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chassis.name = "Chassis";
        chassis.transform.SetParent(kart.transform, false);
        chassis.transform.localPosition = new Vector3(0f, 0.17f, 0f);
        chassis.transform.localScale = new Vector3(1.1f, 0.3f, 1.8f);
        chassis.GetComponent<Renderer>().sharedMaterial = chassisMat;
        Object.DestroyImmediate(chassis.GetComponent<Collider>());

        // Кабина/сиденье — для узнаваемости силуэта.
        var seatMat = MakeMaterial("KartSeat", new Color(0.12f, 0.12f, 0.14f), 0.3f);
        var seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seat.name = "Seat";
        seat.transform.SetParent(kart.transform, false);
        seat.transform.localPosition = new Vector3(0f, 0.42f, -0.35f);
        seat.transform.localScale = new Vector3(0.5f, 0.35f, 0.5f);
        seat.GetComponent<Renderer>().sharedMaterial = seatMat;
        Object.DestroyImmediate(seat.GetComponent<Collider>());

        // --- Четыре точки колёс (на уровне земли, локальный y = 0) ---
        var wheelMat = MakeMaterial("KartWheel", new Color(0.09f, 0.09f, 0.1f), 0.15f);
        Vector3[] points =
        {
            new Vector3(-0.55f, 0f, 0.6f),   // FrontLeft
            new Vector3( 0.55f, 0f, 0.6f),   // FrontRight
            new Vector3(-0.55f, 0f, -0.6f),  // RearLeft
            new Vector3( 0.55f, 0f, -0.6f)   // RearRight
        };
        string[] names = { "WheelPoint_FL", "WheelPoint_FR", "WheelPoint_RL", "WheelPoint_RR" };
        var pointsT = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            var p = new GameObject(names[i]);
            p.transform.SetParent(kart.transform, false);
            p.transform.localPosition = points[i];
            pointsT[i] = p.transform;

            // Визуальное колесо: цилиндр, радиус 0.3 м.
            var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Wheel_" + i;
            wheel.transform.SetParent(p.transform, false);
            wheel.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.6f, 0.1f, 0.6f);
            wheel.GetComponent<Renderer>().sharedMaterial = wheelMat;
            Object.DestroyImmediate(wheel.GetComponent<Collider>());
        }

        // --- Компоненты ---
        var engine = kart.AddComponent<KartEngine>();

        var controller = kart.AddComponent<KartController>();
        var so = new SerializedObject(controller);
        so.FindProperty("_frontLeftWheel").objectReferenceValue = pointsT[0];
        so.FindProperty("_frontRightWheel").objectReferenceValue = pointsT[1];
        so.FindProperty("_rearLeftWheel").objectReferenceValue = pointsT[2];
        so.FindProperty("_rearRightWheel").objectReferenceValue = pointsT[3];
        so.FindProperty("_engine").objectReferenceValue = engine;
        var actionsProp = so.FindProperty("actions");
        var inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
        if (inputAsset != null) actionsProp.objectReferenceValue = inputAsset;
        so.ApplyModifiedPropertiesWithoutUndo();

        var telemetry = kart.AddComponent<KartTelemetry>();
        telemetry.SetKart(controller);

        return kart;
    }

    static void BuildCamera(Transform target)
    {
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 60f;
        camGo.AddComponent<AudioListener>();

        var follow = camGo.AddComponent<CameraFollow>();
        follow.target = target;
        follow.offset = new Vector3(0f, 3.5f, -8f);
        follow.positionSmooth = 4f;
        follow.lookAhead = 6f;

        camGo.transform.position = target.position + new Vector3(0f, 3.5f, -8f);
        camGo.transform.LookAt(target.position + Vector3.forward * 6f);
    }
}
