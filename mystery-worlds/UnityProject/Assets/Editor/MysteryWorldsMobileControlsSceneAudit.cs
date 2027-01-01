#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MysteryWorlds.Characters;

/// <summary>
/// Read-only audit for the mobile Hero control wiring in the currently open scene.
/// Does not create, move, or modify scene objects.
/// </summary>
public static class MysteryWorldsMobileControlsSceneAudit
{
    [MenuItem("MYSTERY WORLDS/Diagnostics/Audit Mobile Hero Controls")]
    private static void RunAudit()
    {
        var issues = new List<string>();
        var passed = new List<string>();

        MysteryWorldsHeroCharacterMotor[] motors =
            Object.FindObjectsByType<MysteryWorldsHeroCharacterMotor>(FindObjectsSortMode.None);
        MysteryWorldsHeroThirdPersonCamera[] cameras =
            Object.FindObjectsByType<MysteryWorldsHeroThirdPersonCamera>(FindObjectsSortMode.None);
        MysteryWorldsMobileVirtualJoystick[] joysticks =
            Object.FindObjectsByType<MysteryWorldsMobileVirtualJoystick>(FindObjectsSortMode.None);
        MysteryWorldsMobileCameraSwipe[] swipePanels =
            Object.FindObjectsByType<MysteryWorldsMobileCameraSwipe>(FindObjectsSortMode.None);
        MysteryWorldsMobileActionButton[] actionButtons =
            Object.FindObjectsByType<MysteryWorldsMobileActionButton>(FindObjectsSortMode.None);
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        EventSystem[] eventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);

        CheckCount("Hero Character Motor", motors.Length, 1, issues, passed);
        CheckCount("Third-person Camera", cameras.Length, 1, issues, passed);
        CheckCount("Movement Joystick", joysticks.Length, 1, issues, passed);
        CheckCount("Camera Swipe Panel", swipePanels.Length, 1, issues, passed);
        CheckCount("Mobile Action Buttons (Jump + Run)", actionButtons.Length, 2, issues, passed);
        CheckCount("Canvas", canvases.Length, 1, issues, passed);
        CheckCount("EventSystem", eventSystems.Length, 1, issues, passed);

        if (motors.Length == 1 && cameras.Length == 1)
        {
            SerializedObject motor = new SerializedObject(motors[0]);
            Transform cameraTransform = motor.FindProperty("cameraTransform").objectReferenceValue as Transform;
            if (cameraTransform == cameras[0].transform)
                passed.Add("Hero motor camera reference is assigned to the third-person camera.");
            else
                issues.Add("Hero motor Camera Transform is not assigned to the third-person camera.");
        }

        if (joysticks.Length == 1 && motors.Length == 1)
        {
            SerializedObject joystick = new SerializedObject(joysticks[0]);
            if (joystick.FindProperty("characterMotor").objectReferenceValue == motors[0])
                passed.Add("Joystick references the Hero motor.");
            else
                issues.Add("Joystick Character Motor reference is missing or points to another object.");

            if (joystick.FindProperty("joystickArea").objectReferenceValue == null)
                issues.Add("Joystick Area RectTransform is not assigned.");
            if (joystick.FindProperty("handle").objectReferenceValue == null)
                issues.Add("Joystick Handle RectTransform is not assigned.");
        }

        if (swipePanels.Length == 1 && cameras.Length == 1)
        {
            SerializedObject swipe = new SerializedObject(swipePanels[0]);
            if (swipe.FindProperty("targetCamera").objectReferenceValue == cameras[0])
                passed.Add("Camera swipe panel references the third-person camera.");
            else
                issues.Add("Camera swipe Target Camera reference is missing or incorrect.");

            Image image = swipePanels[0].GetComponent<Image>();
            if (image == null)
                issues.Add("Camera swipe panel needs an Image component to receive UI raycasts.");
            else if (!image.raycastTarget)
                issues.Add("Camera swipe panel Image has Raycast Target disabled.");
            else
                passed.Add("Camera swipe panel Image can receive pointer raycasts.");
        }

        if (actionButtons.Length >= 2 && motors.Length == 1)
        {
            int jumpCount = 0;
            int runCount = 0;
            foreach (MysteryWorldsMobileActionButton button in actionButtons)
            {
                SerializedObject action = new SerializedObject(button);
                if (action.FindProperty("characterMotor").objectReferenceValue != motors[0])
                    issues.Add(button.name + " does not reference the Hero motor.");

                int actionValue = action.FindProperty("action").intValue;
                if (actionValue == (int)MysteryWorldsMobileAction.Jump) jumpCount++;
                if (actionValue == (int)MysteryWorldsMobileAction.Run) runCount++;
            }

            if (jumpCount == 1 && runCount == 1)
                passed.Add("Exactly one Jump and one Run action button are configured.");
            else
                issues.Add("Configure exactly one Jump button and one Run button.");
        }

        if (eventSystems.Length == 1)
        {
            BaseInputModule inputModule = eventSystems[0].GetComponent<BaseInputModule>();
            if (inputModule != null)
                passed.Add("EventSystem has an input module: " + inputModule.GetType().Name);
            else
                issues.Add("EventSystem has no BaseInputModule component.");
        }

        foreach (Canvas canvas in canvases)
        {
            if (canvas.GetComponent<GraphicRaycaster>() == null)
                issues.Add(canvas.name + " Canvas has no GraphicRaycaster.");
        }

        Debug.Log("MYSTERY WORLDS MOBILE CONTROLS AUDIT\n\nPASS (" +
            passed.Count + ")\n• " + string.Join("\n• ", passed) +
            "\n\nISSUES (" + issues.Count + ")\n• " +
            (issues.Count == 0 ? "None" : string.Join("\n• ", issues)));

        EditorUtility.DisplayDialog(
            "Mobile Controls Audit",
            "Passed: " + passed.Count + "\nIssues: " + issues.Count +
            "\n\nFull report is in the Unity Console.\n\nThis audit is read-only.",
            "OK");
    }

    private static void CheckCount(
        string label, int actual, int minimum, List<string> issues, List<string> passed)
    {
        if (actual >= minimum)
            passed.Add(label + ": found " + actual + ".");
        else
            issues.Add(label + ": found " + actual + ", expected at least " + minimum + ".");
    }
}
#endif
