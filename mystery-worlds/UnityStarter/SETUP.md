# First playable prototype — setup notes

This is the first code milestone for MYSTERY WORLDS, kept inside the existing RYZONE repository. It is a Unity C# starter slice, not a complete Unity project or a compiled game build.

## Included
- `Assets/Scripts/Player/RiyzoneController.cs`: third-person movement, gravity, jump, run, and mobile input hooks.
- `Assets/Scripts/Camera/RiyzoneCameraFollow.cs`: smooth follow camera.
- `Assets/Editor/MysteryForestSceneBuilder.cs`: creates a placeholder forest test scene from the Unity Editor.
- `Assets/Scripts/Gameplay/OrderedCrystalTrial.cs`: requires Moon, River, then Star crystal activation before showing the exit portal. Keyboard E and the mobile INTERACT button call the same interaction method.
- `Assets/Scripts/UI/FriendsInviteUI.cs`: displays an invite panel and locally queues invitations only for names in its Inspector allowlist. This is not an online invite service; connect it to authenticated friends/matchmaking data before release.
- `Assets/Scripts/UI/TeamLobbyUI.cs`: displays a four-player team roster; prototype data can be updated through `SetMember` and `ClearMember`. Online invites and matchmaking are not connected.
- `Assets/Scripts/UI/PlayerProfileUI.cs`: adds a prototype PROFILE button and panel with basic player progress display (local Inspector-configured values only).
- `Assets/Scripts/UI/MobileControlUI.cs`: creates a touch joystick, Run button and Jump button at runtime.
- `Assets/Scripts/Player/RiyzoneAnimationDriver.cs`: sends movement speed, grounded state, vertical speed and jump events to an Animator.
- `Assets/Editor/RiyzonePlaceholderBuilder.cs`: generates a temporary blue/white RIYZONE blockout prefab and basic Idle/Walk/Run/Jump/Fall animation clips/controller.
- `Assets/Editor/RiyzoneHumanoidRigSetup.cs`: prepares a selected original RIYZONE FBX for Unity Humanoid import and saves a prefab after checking Avatar validity.
- `Assets/Editor/RiyzoneCharacterValidator.cs`: checks a selected character prefab for a valid Humanoid Avatar, core body bones, skinned meshes, bone references and basic material/controller setup.

## Create and test locally
1. Install a supported Unity Editor version through Unity Hub on a computer.
2. Create a new 3D project named `MysteryWorlds`.
3. Copy this folder's `Assets` directory into the Unity project's `Assets` directory.
4. In Unity, select **Tools > MYSTERY WORLDS > Build Forest Test Scene**.
5. Select **Tools > MYSTERY WORLDS > Build RIYZONE Placeholder Character** to generate a temporary character prefab and simple animation assets.
6. If you have an original, properly modeled and rigged RIYZONE FBX, select it in the Project window and run **Tools > MYSTERY WORLDS > Prepare Selected RIYZONE FBX as Humanoid**. Check the FBX Rig tab and configure bone mapping if Unity reports an invalid Avatar. The utility saves `Assets/MysteryWorlds/Characters/RIYZONE_Humanoid.prefab`.
7. Select the saved `RIYZONE_Humanoid.prefab` and run **Tools > MYSTERY WORLDS > Validate Selected RIYZONE Character**. Resolve reported errors; warnings should also be reviewed.
8. Open `Assets/Scenes/MysteryForest_Test.unity` and press Play. For an early placeholder test, drag `Assets/MysteryWorlds/Characters/RIYZONE_Placeholder.prefab` into the scene and remove the old capsule. For the final model workflow, use the validated `RIYZONE_Humanoid.prefab`. Point the camera follow target to the character root.
9. For facial animation, add `RiyzoneFaceAnimator` to the character root, assign the face `SkinnedMeshRenderer`, then set the imported mesh's blink, mouth-open and smile blendshape indices in the Inspector. Leave an index at `-1` when that shape is not available. A voice/audio system can call `SetMouthOpen(0..1)`; expression logic can call `SetSmile(0..1)`.
10. Add the `MobileControlUI` component to the RIYZONE placeholder player. It creates the touch HUD at runtime. Tap **EDIT** to move the joystick, RUN and JUMP controls by dragging them; tap **SAVE** to finish. Their positions are saved locally on that device. In the Editor, set **Show In Editor** to test the touch UI with a mouse.
11. For desktop movement, use WASD/arrow keys, Shift to run, and Space to jump. On a touch device, use the joystick, RUN and JUMP buttons.
12. When an original RIYZONE rig and animation clips are ready, add an Animator to the character (or its child), create an Animator Controller with float `Speed`, bool `Grounded`, float `VerticalSpeed`, and trigger `Jump`, then add `RiyzoneAnimationDriver` to the player. Connect your own Idle/Walk/Run/Jump/Fall clips in the Animator Controller.

## Level 1 — The Silent Landing greybox

Use **Tools > MYSTERY WORLDS > Build Level 1 - The Silent Landing** to create a separate Mars-inspired greybox scene at `Assets/Scenes/Level01_SilentLanding_Test.unity`. This does not replace the forest test scene. The local mission flow is First Survey (3 markers) → Broken Beacon (3 components) → Signal Geometry (3 reflectors) → The Shelter (3 evidence objects) → Final Discovery (sealed route marker). Desktop uses E; mobile uses INTERACT. This is a greybox/proximity-interaction milestone only, not the final designed puzzles or production art. See `LEVEL_01_SILENT_LANDING_IMPLEMENTATION_STATUS.md` for limitations and completion gates.

## First forest crystal trial

When you run **Tools > MYSTERY WORLDS > Build Forest Test Scene**, the builder now places three memory crystals along the forest path and a hidden exit portal. Approach the crystals in this order: **Moon → River → Star**. Press **E** or **Space** on desktop, or tap **INTERACT** on the mobile HUD. Each correct crystal changes its appearance; the portal becomes visible after all three are activated. The portal interaction currently logs a trial-complete message.

The crystal order and portal visibility are local scene logic only. There is no save system, network validation, Guardian encounter, reward grant, or level progression connected yet. The builder creates placeholder geometry, not finished game art.

## Current limitations
- Forest geometry, water, trees and the player capsule are placeholders, not finished art.
- The generated RIYZONE prefab is a temporary primitive-shape blockout with simple generated motion clips. The Humanoid FBX utility only configures and validates a model supplied separately; it cannot create a realistic character mesh or invent a correct production skeleton. No final character art, sound, multiplayer, store, or mobile build is included yet.
- The desktop fallback uses Unity's legacy Input Manager. If the project is configured for the new Input System only, enable the old Input Manager or replace that input adapter.
- Test touch input, collisions, slopes, camera clipping, and device performance in Unity before calling this milestone complete.
- The scripts have not yet been imported into Unity or compiled/tested in the Editor.

## Next milestone
Import the original RIYZONE FBX, validate its Humanoid bone mapping and animation retargeting, then test the complete first forest loop in Unity.


## Team size prototype
The team lobby supports **1–4 players** (solo through four-player co-op). It displays the current occupied slots as TEAM SIZE: n / 4. The roster can be populated locally with SetMember and cleared with ClearMember. This does not yet search for online players or create network rooms; connect it to a trusted matchmaking service before online release.

- `Assets/Scripts/UI/RandomMatchUI.cs`: adds a Play button and a mode panel with Play Solo, Random Match and Friends Room. A future game/matchmaking adapter can subscribe to `SoloRequested`, `RandomMatchRequested` and `FriendsRoomRequested`, then report progress with `SetMatchStatus`. No online service is included yet.

- Random Match waiting state: clicking Random Match displays a searching message and reveals CANCEL SEARCH. A future trusted matchmaking adapter should subscribe to `RandomMatchRequested` and `CancelMatchmakingRequested`, then call `SetMatchStatus` or `SetMatchFound` only after receiving verified server results. This prototype does not connect to a server.

- Team room roster: `TeamLobbyUI` displays four slots, temporary avatar initials, player names and READY/NOT READY status. The local player can toggle READY; a future trusted server adapter can call `SetMember`, `SetMemberAvatarLabel` and `SetMemberReady`. `CanStartMatch` is true only when at least one player is present and every occupied slot is ready. This is local prototype logic; online synchronisation and server-authoritative room start are not implemented.


## Dress sharing prototype
- `Assets/Scripts/UI/DressSharingUI.cs`: creates a DRESS SHARE panel, shows owned and borrowed dress entries, and locally marks an owned dress as lent to the next name in the Inspector's approved-friends list for seven days. Borrowed dresses cannot be shared onward. The script exposes `TryShareDress`, `TryAcceptBorrowedDress` and `TryReturnBorrowedDress` for a future trusted inventory/friends service.
- The current prototype is local-session data only. It does not deliver a dress to another device, persist loans across sessions, verify real account ownership/friendship, or enforce expiry using server time. Those need backend integration before online use. Not compiled or tested in Unity.


## Shared Purchase Home Hall prototype
- Add `SharedPurchaseHomeHallUI.cs` to an active scene object. It creates a PURCHASE HOME HALL button and a hall panel with a visitor list, store entry points, TV 1–3 sponsor-ad placeholders and TV 4 Scam Alert.
- TV 4 currently offers Tamil, English and Hindi text alerts. Additional languages and reviewed translations can be added later.
- A trusted online-room adapter must call `SetVisitors(string[])` with verified members of the same room. The Inspector visitor names are sample data only.
- Subscribe to `PurchaseCategorySelected`, `SponsorTVSelected` and `ScamLanguageSelected` when connecting future services. No purchase, ad playback, online presence or server-side room sharing is implemented in this prototype.
- Not compiled or tested in Unity.


## Pre-game practice hall prototype
- `Assets/Scripts/UI/PreGamePracticeHallUI.cs`: adds a separate practice hall entered after choosing a team size from 1 to 4. All selected team members are intended to gather in the same hall.
- Players can select demo powers, use a 60-second countdown, and press READY. The countdown starts the Adventure automatically at zero; a trusted room service can call `SetEveryoneReady(true)` to start earlier when the whole team is ready.
- Sponsor TV messages rotate automatically in the background without requiring clicks or interrupting practice. These are visual placeholders only, not real ad playback or revenue integration.
- Connect `TeamSizeSelected`, `DemoPowerSelected` and `AdventureStartRequested` to the future game flow. The current UI does not create online rooms, synchronise players, or validate team readiness over a server.
- This Pre-Game Practice Hall is separate from the Shared Purchase Home Hall. Not compiled or tested in Unity.


## Practice hall player appearance showcase
- `Assets/Scripts/UI/PracticeHallPlayerShowcaseUI.cs`: adds a TEAM LOOKS panel for up to four players, showing each player's display name, selected avatar, outfit and pet.
- The room/profile adapter can update slots with `SetPlayerAppearance` or `SetTeamAppearances`, and clear a departing teammate with `ClearPlayer`.
- Attach this component to an active scene object alongside `PreGamePracticeHallUI`. The values currently shown are local preview defaults; connect them to verified profile and inventory data.
- This is a UI showcase only. Actual 3D avatar, outfit and pet models, animation, and online synchronisation are separate integration work. Not compiled or tested in Unity.


## Power purchase boxes prototype
- `Assets/Scripts/UI/PowerPurchaseBoxUI.cs`: adds a reusable POWER BOX interaction that can be placed at multiple Mystery checkpoints and Battle Arena stations. Configure each box's fixed-price power offers in the Inspector.
- Players select from clearly priced powers using earned in-game coins. The prototype does not use real-money checkout, paid random loot boxes, or randomised purchase outcomes.
- Attach the component to an active scene object at each intended checkpoint/station. Each instance can have a different offer list and position.
- This is local UI/demo wallet logic only. A trusted server must validate earned balance, purchase, inventory ownership, match eligibility and the one-power-per-battle rule before online release. Not compiled or tested in Unity.

## Player movement and mobile controls setup

The starter movement scripts are prototypes and require scene wiring in Unity:

1. Add a `CharacterController` and `RiyzoneController` to the player root. Adjust the controller capsule so it fits the character.
2. Add `RiyzoneCameraFollow` to the Main Camera and assign the active player Transform to its Target. Keep the camera offset and look height appropriate for the avatar.
3. Add `MobileControlUI` to a scene object and assign the active player's `RiyzoneController`. The script creates a touch joystick plus RUN and JUMP controls at runtime. Enable `Show In Editor` only when testing the touch HUD inside the Editor.
4. Ensure the scene has a suitable ground collider and that the player starts above the ground. Check that the camera does not clip through nearby geometry.
5. In Unity Player Settings, confirm the project's active Input Handling setting is compatible with the legacy Input Manager calls used by this prototype. If the project uses only the new Input System, migrate the input reads or enable Both.
6. Test walk, run, jump, camera-relative movement, UI safe areas and control layout on the target Android devices.

These scripts are not yet verified in Unity or on a physical device. The mobile joystick and buttons are prototype UI; production UI polish, accessibility, safe-area adaptation, animation wiring and multiplayer authority remain future work.



## Invite voice-message recorder prototype

- `Assets/Scripts/UI/InviteVoiceMessageRecorder.cs`: attach to the invite-panel GameObject. It requests Android microphone permission only after `RequestRecord()` is called, records up to 20 seconds, and exposes `StopAndPreparePreview()`, `PlayPreview()`, `StopPreview()` and `DiscardPreview()`.
- Subscribe to `RecordingStarted`, `PreviewReady` and `StatusChanged` to update the invite screen. Wire visible Record, Stop, Listen and Discard buttons to the public methods; this component does not create the screen UI itself.
- Audio stays in memory on the device. No upload, friend delivery, persistent storage, live voice chat, or server endpoint is included. Do not send the clip until a private authenticated storage and invite-validation service is implemented.
- Permission denial must leave the normal team invite usable. The player must explicitly tap Record before the microphone is requested.
- This is source-level prototype code only; Unity compilation, Android permission behaviour, microphone device compatibility and iOS testing are not yet verified.


## Rest & Play — Light Maze first code prototype

- `Assets/Scripts/Gameplay/LightMazeMiniGame.cs`: add this component to an empty active GameObject in a test scene. Press Play to generate a random 9×9 maze, a capsule player, walls and a glowing exit.
- Desktop movement uses the legacy Horizontal/Vertical input axes (WASD or arrow keys). On-screen directional controls are drawn for touch testing. Reach the green exit to complete the local trial.
- The player now uses CharacterController gravity and grounded settling while moving, rather than relying on horizontal movement alone. This is a source-level correction and still needs Unity collision testing.
- `CompletedLocally` reports the configured virtual-coin reward preview to a future adapter. It does not credit a wallet, charge an entry fee, or connect to a server.
- This is a standalone single-device prototype. The local Rest & Play menu and launcher can start it, but it does not yet create 1–4 player rooms, synchronise co-op players, persist scores, or connect Ads TV. Escape Room and Mystery Box also have local prototypes.
- Source has been committed to GitHub, but Unity compilation, scene wiring, Android touch testing and gameplay validation have not been performed. Treat it as unverified prototype code until those checks pass.


## Rest & Play — Escape Room first code prototype

- `Assets/Scripts/Gameplay/EscapeRoomMiniGame.cs`: add this component to an empty active GameObject in a test scene. It builds a small enclosed room, three clue panels, three consoles and a locked exit.
- Read all three wall clues and infer the order: Blue comes before Triangle, Triangle is not last, and Star comes after Triangle. Match the symbols to the labelled consoles, then use the on-screen buttons or keyboard 1/2/3; Backspace or RESET clears an attempt.
- The `CompletedLocally` event reports a virtual-coin reward preview. It does not credit a wallet, charge an entry fee or connect to a server.
- This remains a single-device prototype. The local Rest & Play menu and launcher can start it, but it does not yet support shared 1–4 player clue distribution, online room synchronisation, persistent progress or Ads TV. Mystery Box also has a local prototype.
- Source has been committed, but Unity compilation, scene wiring, Android touch testing and gameplay validation have not been performed.
- The touch console buttons now share the available screen width instead of using fixed button widths, so they are less likely to overflow on narrow phones. This is a source-level layout adjustment and still needs device testing.


## Rest & Play — four-clue Mystery Box prototype

- `Assets/Scripts/Gameplay/MysteryBoxCoopMiniGame.cs`: add this component to an empty active GameObject in a test scene. It builds a small chamber, a central mystery box and four clue stations.
- Four player slots each have a separate clue card. Select PLAYER 1–4 to inspect each slot's clue, share the information with the team, then enter the four-digit answer. The default test answer is 7294; the clue cards explain each digit's position.
- The keypad supports touch buttons and keyboard number keys. DEL removes the last digit, CLEAR resets the code, and OPEN checks the answer.
- `CompletedLocally` reports a virtual-coin reward preview only. There is no entry fee, wager, real-money prize, or wallet credit.
- Important limitation: the four clue tabs are a same-device demonstration, not private network delivery. Real co-op requires authenticated player-specific clue delivery, shared room state, server-side answer validation, anti-cheat checks and server-authoritative reward credit. This code does not implement those services.
- The clue panel and keypad UI now scale down on smaller displays. This does not replace testing on different phone aspect ratios and safe areas.
- The three Rest & Play mini-game source prototypes now exist: Light Maze, Escape Room and Mystery Box. The local Rest & Play menu and launcher are wired to start these prototypes, with local back-to-room and restart controls. Online 1–4 player rooms, network synchronisation, private clue delivery, server-authoritative coin rewards, Ads TV playback, Unity compilation, Android device testing, 3D art polish and multiplayer validation remain pending.

## Rest & Play Room menu prototype

- `Assets/Scripts/UI/RestAndPlayRoomMenuUI.cs`: adds a REST & PLAY button, menu entries for Light Maze, Escape Room and Mystery Box Challenge, and a room-size selector from 1 to 4 players. It raises `GameLaunchRequested(game, playerCount)` when a mini-game is selected.
- The menu can be added to a scene as a component on an active GameObject. It creates its own Canvas if the scene has none. Subscribe to `GameLaunchRequested` from a separate scene/room adapter to load the matching game.
- The sponsor TV area is only a labelled placeholder. It does not play ads. The mini-game selection is a local UI event; it does not create online rooms, synchronise players, deliver private clues, award coins, or load a game scene automatically.
- This component has not yet been imported into Unity, compiled, or tested on Android. Check panel scaling and button layout on the target device before treating it as complete.

## Rest & Play local mini-game launcher

- `Assets/Scripts/UI/RestAndPlayMiniGameLauncher.cs`: subscribes to `RestAndPlayRoomMenuUI.GameLaunchRequested` and launches the selected local prototype by adding its existing component to a fresh runtime root. It also positions a camera and ensures a light exists.
- Add both `RestAndPlayRoomMenuUI` and `RestAndPlayMiniGameLauncher` to active GameObjects in the same scene. The launcher auto-finds the menu if its field is empty. Selecting Light Maze, Escape Room or Mystery Box Challenge starts that local prototype.
- The room-size selector is currently a selection/display value only. One device runs one local game instance; it does not spawn 2–4 networked players, share private clues across devices, synchronise actions, or credit coins. The mini-games remain local prototypes and need Unity Editor/device validation.

- The launcher now hides the room menu while a mini-game is active and provides a **BACK TO ROOM** button. Mini-game-generated geometry is parented under its runtime root so switching games can clean up the previous local prototype.

- Escape Room now animates its exit door upward after a correct sequence and disables the door collider when open. The launcher also provides **RESTART GAME** alongside **BACK TO ROOM** for local retry/navigation.

## Rest & Play — procedural sound feedback

- `Assets/Scripts/Gameplay/MiniGameAudioFeedback.cs` creates short original tap, error and completion tones at runtime; it does not use third-party audio recordings.
- Light Maze plays a completion cue. Escape Room plays tap, incorrect-sequence and completion cues. Mystery Box plays keypad, incorrect-code and completion cues.
- Each mini-game adds this sound component to its own runtime object when it starts. The Rest & Play launcher reuses an existing AudioListener or adds one to its active camera when none exists.
- These are lightweight prototype cues, not final sound design. Unity compilation and Android audio playback testing remain pending.

## Four-player lobby UI wiring — current canonical component

Use `Assets/Scripts/Gameplay/MatchPartyCreatureRoster.cs` with `Assets/Scripts/UI/MatchLobbyReadyUI.cs` for the current four-slot lobby UI prototype.

1. Add one `MatchPartyCreatureRoster` component to the active match/lobby scene object.
2. Add one `MatchLobbyReadyUI` component to the lobby UI object and assign the roster reference.
3. Assign exactly four `PlayerCard` entries in the Inspector. For each card, connect its player-name, ready-status and leader-status Text fields, its Ready Button and label, and its Invite Button.
4. Assign the Leader Start Button, its label, lobby status Text, and the existing `FriendsInviteUI` component reference.
5. The trusted session adapter must call `StartMatch` for the authenticated host, populate/join verified members, and call `SetAuthenticatedLocalPlayer` with the authenticated local identity. Do not accept a player ID supplied by an untrusted UI field as authentication.
6. Verify that each player's Ready button is enabled only on that player's own client, empty slots show Invite, and Leader Start remains disabled until all connected members are Ready.

**Avoid duplicate lobby panels:** `TeamLobbyUI.cs` is an older, separate local prototype that creates its own TEAM button and panel. Do not attach/enable `TeamLobbyUI` and `MatchLobbyReadyUI` together in the same scene. Keep `TeamLobbyUI` source in the repository for compatibility; use `MatchLobbyReadyUI` as the single active lobby UI for this milestone. Do not delete or silently replace the older component.

**Known source-level limitations:** both components are local UI prototypes. The current `FriendsInviteUI` opens a local allowlist panel; it does not send online invites. `MatchPartyCreatureRoster` is not a network authority. Inspector assignment, Unity compilation, Play Mode, reconnect, multiplayer and Android device tests are still required.
