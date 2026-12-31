using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builds a temporary original RIYZONE blockout character and simple animation controller.
/// This is a greybox, not the final realistic character model or production rig.
/// Run: Tools > MYSTERY WORLDS > Build RIYZONE Placeholder Character.
/// </summary>
public static class RiyzonePlaceholderBuilder
{
    private const string RootFolder = "Assets/MysteryWorlds";
    private const string ModelFolder = RootFolder + "/Characters";
    private const string AnimationFolder = RootFolder + "/Animations/RIYZONE";
    private const string PrefabPath = ModelFolder + "/RIYZONE_Placeholder.prefab";
    private const string ControllerPath = AnimationFolder + "/RIYZONE.controller";

    [MenuItem("Tools/MYSTERY WORLDS/Build RIYZONE Placeholder Character")]
    public static void Build()
    {
        EnsureFolder("Assets", "MysteryWorlds");
        EnsureFolder(RootFolder, "Characters");
        EnsureFolder(RootFolder, "Animations");
        EnsureFolder(RootFolder + "/Animations", "RIYZONE");

        AnimatorController controller = CreateController();
        GameObject root = new GameObject("RIYZONE");
        root.transform.position = Vector3.zero;

        CharacterController character = root.AddComponent<CharacterController>();
        character.height = 2.0f;
        character.radius = 0.38f;
        character.center = new Vector3(0f, 1f, 0f);

        Transform visual = new GameObject("VisualRoot").transform;
        visual.SetParent(root.transform, false);

        Material blue = MakeMaterial("RIYZONE Blue", new Color(0.08f, 0.28f, 0.72f));
        Material lightBlue = MakeMaterial("RIYZONE Light Blue", new Color(0.25f, 0.65f, 0.95f));
        Material white = MakeMaterial("RIYZONE White", new Color(0.88f, 0.93f, 1f));
        Material dark = MakeMaterial("RIYZONE Dark", new Color(0.06f, 0.10f, 0.18f));
        Material skin = MakeMaterial("RIYZONE Face", new Color(0.72f, 0.52f, 0.39f));

        CreatePart("Torso", PrimitiveType.Capsule, visual, new Vector3(0f, 1.18f, 0f),
            new Vector3(0.72f, 0.88f, 0.42f), blue);
        CreatePart("Chest_Plate", PrimitiveType.Cube, visual, new Vector3(0f, 1.42f, 0.205f),
            new Vector3(0.48f, 0.34f, 0.06f), lightBlue);
        CreatePart("Head", PrimitiveType.Sphere, visual, new Vector3(0f, 1.92f, 0f),
            new Vector3(0.48f, 0.52f, 0.44f), skin);
        CreatePart("Hair_Helmet", PrimitiveType.Sphere, visual, new Vector3(0f, 2.08f, -0.025f),
            new Vector3(0.50f, 0.28f, 0.46f), dark);
        CreatePart("Cape", PrimitiveType.Cube, visual, new Vector3(0f, 1.30f, -0.30f),
            new Vector3(0.62f, 0.90f, 0.08f), white);

        Transform leftArm = CreateLimb("LeftArm", visual, new Vector3(-0.48f, 1.48f, 0f), blue);
        Transform rightArm = CreateLimb("RightArm", visual, new Vector3(0.48f, 1.48f, 0f), blue);
        Transform leftLeg = CreateLimb("LeftLeg", visual, new Vector3(-0.20f, 0.62f, 0f), dark);
        Transform rightLeg = CreateLimb("RightLeg", visual, new Vector3(0.20f, 0.62f, 0f), dark);
        leftArm.name = "LeftArm";
        rightArm.name = "RightArm";
        leftLeg.name = "LeftLeg";
        rightLeg.name = "RightLeg";

        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        root.AddComponent<RiyzoneAnimationDriver>();

        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        Selection.activeObject = prefab;
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("RIYZONE placeholder prefab and basic animation controller created. Replace the greybox with an original rigged model before production.");
    }

    private static AnimatorController CreateController()
    {
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);

        AnimationClip idle = MakeClip("Idle", false, 0f);
        AnimationClip walk = MakeClip("Walk", true, 0.55f);
        AnimationClip run = MakeClip("Run", true, 1f);
        AnimationClip jump = MakeClip("Jump", false, 0.8f);
        AnimationClip fall = MakeClip("Fall", false, 0.25f);

        AssetDatabase.CreateAsset(idle, AnimationFolder + "/Idle.anim");
        AssetDatabase.CreateAsset(walk, AnimationFolder + "/Walk.anim");
        AssetDatabase.CreateAsset(run, AnimationFolder + "/Run.anim");
        AssetDatabase.CreateAsset(jump, AnimationFolder + "/Jump.anim");
        AssetDatabase.CreateAsset(fall, AnimationFolder + "/Fall.anim");

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idleState = machine.AddState("Idle");
        AnimatorState walkState = machine.AddState("Walk");
        AnimatorState runState = machine.AddState("Run");
        AnimatorState jumpState = machine.AddState("Jump");
        AnimatorState fallState = machine.AddState("Fall");
        idleState.motion = idle; walkState.motion = walk; runState.motion = run;
        jumpState.motion = jump; fallState.motion = fall;
        machine.defaultState = idleState;

        AddFloatTransition(idleState, walkState, "Speed", AnimatorConditionMode.Greater, 0.08f);
        AddFloatTransition(walkState, idleState, "Speed", AnimatorConditionMode.Less, 0.08f);
        AddFloatTransition(walkState, runState, "Speed", AnimatorConditionMode.Greater, 0.72f);
        AddFloatTransition(runState, walkState, "Speed", AnimatorConditionMode.Less, 0.72f);

        AnimatorStateTransition anyJump = machine.AddAnyStateTransition(jumpState);
        anyJump.AddCondition(AnimatorConditionMode.If, 0f, "Jump");
        anyJump.hasExitTime = false; anyJump.duration = 0.08f;

        AnimatorStateTransition anyFall = machine.AddAnyStateTransition(fallState);
        anyFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsGrounded");
        anyFall.AddCondition(AnimatorConditionMode.Less, 0f, "VerticalSpeed");
        anyFall.hasExitTime = false; anyFall.duration = 0.1f;

        AddBoolTransition(jumpState, idleState, "IsGrounded", true);
        AddBoolTransition(fallState, idleState, "IsGrounded", true);
        return controller;
    }

    private static AnimationClip MakeClip(string clipName, bool cycle, float swing)
    {
        AnimationClip clip = new AnimationClip();
        clip.name = clipName;
        clip.frameRate = 30f;
        clip.wrapMode = cycle ? WrapMode.Loop : WrapMode.Once;
        float end = cycle ? 1f : 0.7f;
        SetRotation(clip, "VisualRoot/LeftArm", cycle ? swing : 0.0f, cycle ? -swing : -0.15f, end);
        SetRotation(clip, "VisualRoot/RightArm", cycle ? -swing : 0.0f, cycle ? swing : 0.15f, end);
        SetRotation(clip, "VisualRoot/LeftLeg", cycle ? -swing : 0.0f, cycle ? swing : -0.2f, end);
        SetRotation(clip, "VisualRoot/RightLeg", cycle ? swing : 0.0f, cycle ? -swing : 0.2f, end);
        return clip;
    }

    private static void SetRotation(AnimationClip clip, string path, float startAngle, float endAngle, float duration)
    {
        AnimationCurve curve = new AnimationCurve(
            new Keyframe(0f, startAngle),
            new Keyframe(duration * 0.5f, endAngle),
            new Keyframe(duration, startAngle));
        EditorCurveBinding binding = EditorCurveBinding.FloatCurve(path, typeof(Transform), "localEulerAnglesRaw.z");
        AnimationUtility.SetEditorCurve(clip, binding, curve);
    }

    private static void AddFloatTransition(AnimatorState from, AnimatorState to, string parameter,
        AnimatorConditionMode mode, float threshold)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.AddCondition(mode, threshold, parameter);
        transition.hasExitTime = false; transition.duration = 0.12f;
    }

    private static void AddBoolTransition(AnimatorState from, AnimatorState to, string parameter, bool value)
    {
        AnimatorStateTransition transition = from.AddTransition(to);
        transition.AddCondition(value ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0f, parameter);
        transition.hasExitTime = false; transition.duration = 0.12f;
    }

    private static Transform CreateLimb(string name, Transform parent, Vector3 position, Material material)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = position;
        GameObject limb = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        limb.name = name + "_Mesh";
        limb.transform.SetParent(pivot.transform, false);
        limb.transform.localPosition = new Vector3(0f, -0.28f, 0f);
        limb.transform.localScale = new Vector3(0.22f, 0.42f, 0.22f);
        limb.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(limb.GetComponent<Collider>());
        return pivot.transform;
    }

    private static void CreatePart(string name, PrimitiveType type, Transform parent,
        Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
    }

    private static Material MakeMaterial(string name, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader) { name = name, color = color };
        return material;
    }

    private static void EnsureFolder(string parent, string child)
    {
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, child);
    }
}
