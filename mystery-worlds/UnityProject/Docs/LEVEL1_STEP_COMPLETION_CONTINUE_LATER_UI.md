# Level 1 Step Completion: Continue Now or Play Later

## Intended player flow

After each of the first 14 creature victories, the progression component saves the completed step locally before it raises its victory event. The completion UI then displays:
- Title: **Congratulations!**
- A message confirming the completed step.
- **Continue Now**: starts the next ordered creature encounter immediately.
- **Play Later**: closes the panel and invokes a scene-navigation event that the project can wire to its Home/Menu flow.

After the 14th accepted creature victory, the same panel reports that the Golden Egg is unlocked. Continue Now invokes the dedicated Golden Egg step/reveal event; it does not claim the reward automatically.

## Unity scene setup

1. Add `MysteryWorldsLevel1StepCompletionUI` to the Level 1 UI controller object.
2. Assign the scene's `MysteryWorldsLevel1Progression` and `MysteryWorldsLevel1EncounterBridge`.
3. Assign a completion panel GameObject, a Unity UI `Text` for the title, a Unity UI `Text` for the message, and Continue Now / Play Later Buttons.
4. Initially keep the completion panel inactive; the component also hides it on Awake.
5. Wire `On Play Later Requested` in the Inspector to the existing Home/Menu navigation flow. Do not create a duplicate menu.
6. Wire `On Golden Egg Step Continue Requested` to the Golden Egg scene/reveal flow. This event is only a navigation request; the reward system must still grant the ordinary egg reward and then call `ConfirmGoldenEggRewardGranted`.
7. Ensure the encounter bridge's spawn request is connected to the configured real creature spawner. Confirm that each creature prefab has the correct exact ID.

## Save and resume behavior

- The progression's existing local PlayerPrefs save occurs before the completion UI event.
- Choosing Play Later does not reset or roll back progress.
- On a later launch, the existing progression component loads the completed creature count; the next encounter ID is the next uncompleted creature.
- An encounter that was in progress when the app closed is not resumed as an active fight; the player starts that same uncompleted step again. This avoids restoring a stale combat state.
- PlayerPrefs is local/offline development storage only; this is not secure cross-device or multiplayer cloud persistence.

## Acceptance checks in Unity

1. Complete Step 1 and verify the Congratulations panel appears.
2. Choose Play Later, exit/relaunch the scene, and verify Step 2 remains next.
3. Complete Step 2 and choose Continue Now; verify Step 3 starts through the encounter bridge.
4. Repeat through Step 14.
5. After Step 14, verify the panel says Golden Egg unlocked and Continue Now requests the egg reveal rather than spawning another creature.
6. Verify the egg is not marked claimed until the ordinary reward system confirms the grant.
7. Verify no duplicate event listeners or repeated encounter starts occur after opening/closing the panel.

This commit provides source code and wiring instructions only. Unity compilation, Play Mode testing, scene wiring, Android build and device testing remain pending.
