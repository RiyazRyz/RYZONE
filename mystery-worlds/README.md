# MYSTERY WORLDS — Game Development

This game is being developed inside the existing RiyazRyz/RYZONE repository. Keep the existing RYZONE app/site files intact. Game work belongs in this `mystery-worlds/` area; do not create a separate repository.

## Identity and creative direction
- Game title: MYSTERY WORLDS
- Hero: RIYZONE
- Genre: original open-world mystery adventure; not a PUBG/Free Fire-style battle royale.
- Visual target: realistic 3D environments, natural green landscapes, detailed water, forests, caves, lighting and weather; mobile quality settings.
- All characters, creatures, maps, story, UI, sounds, music and assets must be original or properly licensed. Do not copy identifiable assets from other games.

## Core gameplay
- 1,000 challenging but fair levels with varied exploration, creature encounters, powers, boss challenges, rescue/adventure missions and occasional puzzles. Avoid making every level a puzzle.
- World 1: Mystery Forest. Level 1: “The Lost Golden Egg”.
- Planned regions: Living Forest, Waterfall Valley, Rock Titan Territory, Secret Crystal Cave, Overgrown Root Cavern and Golden Egg Chamber.
- Confirmed creature name: Rock Titan.
- Hidden powers can be found through exploration and earned through fair creature/boss challenges. Optional purchases must not be required to finish levels or create pay-to-win advantages.
- Weather and day/night changes can affect clues, routes and creature behaviour.
- Secret dimensions may include Mirror, Time, Invisible, Floating and Shadow dimensions.
- Red Coin, Blue Coin and Black Hole are special adventure items for opening distinct secret routes/dimensions.

## Character and companions
- RIYZONE needs walk, run, jump, climb, swim, magic, shield and landing animations.
- Proposed AI avatar creator: player photo to a previewable avatar, with consent, privacy safeguards and guardian approval where required. A generated picture alone is not a rigged playable 3D character.
- Pet companions and an AI guide/clone are planned features; they may guide but must not complete challenges for the player.

## Multiplayer and safety
- Planned co-op: up to four players, with safe rejoin and progress synchronisation.
- Use age-appropriate communication, reporting, blocking and privacy controls. No open stranger voice/video chat by default.
- Keep combat non-graphic and skill-based.

## Sponsor and purchase hall
- A shared Purchase Home / Sponsor Hall is planned for players.
- Three large screens: TV 1, TV 2 and TV 3, each able to play different approved sponsor ads.
- Ads are optional; no forced viewing.
- Sponsor dresses must show the sponsor company name clearly on the front chest and back; logo may also appear.
- Sponsor missions can offer clearly described cosmetic rewards. No purchase should be required to complete a mission or the game.
- Any real-money purchase flow must follow platform rules and age/guardian protections.

## Development status
- This file records the agreed design direction; it does not mean a playable game has been built.
- First code milestone added under `mystery-worlds/UnityStarter/`: RIYZONE third-person movement controller (walk/run/jump/gravity with mobile UI hooks), smooth follow camera, and local Unity setup instructions. Files were verified on GitHub. They have not yet been imported into Unity or compiled/tested.
- Forest scene builder added: `UnityStarter/Assets/Editor/MysteryForestSceneBuilder.cs`. In Unity, use **Tools > MYSTERY WORLDS > Build Forest Test Scene** to generate a placeholder forest floor, tree layout, path, rocks, pool, waterfall landmark, RIYZONE capsule, lighting, fog and follow camera. This is an editor generator, not a prebuilt scene asset. It has not yet been run or compiled in Unity.
- Friends-only invite UI prototype added: `UnityStarter/Assets/Scripts/UI/FriendsInviteUI.cs` provides an approved-friends allowlist check, local pending-invite queue and a capped invite count. It intentionally does not send network invitations; the allowlist must later come from authenticated friend data and exclude blocked users. Online delivery/acceptance is not implemented. Not compiled or tested in Unity.\n- Four-player team lobby prototype added: `UnityStarter/Assets/Scripts/UI/TeamLobbyUI.cs` displays four roster slots and supports local roster updates through `SetMember`/`ClearMember`. It is a UI/data prototype only; online matchmaking, friend invitations, reconnect, chat and network synchronisation are not implemented. Friends-only access and no public stranger invites are the intended safety defaults. Not compiled or tested in Unity.\n- Player profile panel prototype added: `UnityStarter/Assets/Scripts/UI/PlayerProfileUI.cs` creates an in-game PROFILE button and a panel showing the display name, level, current world, lives and completed-level count. It is prototype/local display data only; account sync, editable profile photo/name, inventory and privacy settings are not connected yet. The script has not been compiled or tested in Unity.\n- Mobile touch-control milestone added: `UnityStarter/Assets/Scripts/UI/MobileControlUI.cs` creates a joystick plus RUN and JUMP buttons at runtime and forwards input to `RiyzoneController`. Customizable HUD layout added: `UnityStarter/Assets/Scripts/UI/MobileControlLayoutEditor.cs` lets players drag those controls in EDIT mode and save positions locally with SAVE. Updated `UnityStarter/SETUP.md`. Files were committed to GitHub, but Unity compilation and device testing have not been performed.
- Animation bridge milestone added: `UnityStarter/Assets/Scripts/Player/RiyzoneAnimationDriver.cs` passes movement speed, grounded state, vertical speed and jump events to a configured Animator.
- RIYZONE placeholder character builder added: `UnityStarter/Assets/Editor/RiyzonePlaceholderBuilder.cs` generates a temporary blue/white primitive-shape character prefab plus basic Idle/Walk/Run/Jump/Fall clips and an Animator Controller. This is a greybox for early tests, not the final realistic model or production rig. It has not been run or compiled in Unity.
- Humanoid rig preparation utility added: `UnityStarter/Assets/Editor/RiyzoneHumanoidRigSetup.cs` configures a selected FBX for Unity Humanoid import, attempts Avatar validation and saves a prefab instance. It requires a separately created original RIYZONE FBX with a correctly modeled mesh and bone skeleton; the utility does not generate those assets. It has not been run in Unity.
- Character validation utility added: `UnityStarter/Assets/Editor/RiyzoneCharacterValidator.cs` checks Avatar validity, key Humanoid bones, skinned meshes, bone references and basic setup, then reports errors/warnings. It has not been run in Unity.
- Facial animation driver added: `UnityStarter/Assets/Scripts/Player/RiyzoneFaceAnimator.cs` supports timed blinking plus externally driven mouth-open and smile blendshapes. It requires a face mesh containing the configured blendshapes; it has not been compiled or tested in Unity.
- Climb/swim traversal prototype added: `UnityStarter/Assets/Scripts/Player/RiyzoneTraversalZone.cs` marks trigger volumes as climb or swim areas; `RiyzoneTraversalController.cs` switches from ground movement to vertical climbing or water movement. `RiyzoneAnimationDriver.cs` exposes optional `Climbing` and `Swimming` Animator bools. Mobile joystick input must be forwarded to the traversal controller while in a zone. These scripts have not been compiled or tested in Unity.
- Next implementation milestone: obtain/create the original RIYZONE model and skeleton, validate bone mapping and animation retargeting in Unity, then test the forest movement loop.
- Keep changes incremental, test each milestone, and preserve all existing app functionality in this repository.


- Team-size decision confirmed: MYSTERY WORLDS supports **1–4 players**. A player can start solo, or play with 1, 2 or 3 teammates. The team lobby prototype now displays the occupied team count out of four. This is local UI logic only; real online Random Match, room discovery and network synchronisation still need a backend and testing.

- Play-mode selection UI added: `UnityStarter/Assets/Scripts/UI/RandomMatchUI.cs` provides Play Solo, Random Match and Friends Room choices, plus request events for a future game/online service. It does not fake a queue or connect to real players; authenticated matchmaking and room networking remain future work. Not compiled or tested in Unity.

- Matchmaking waiting-state UI extended in `RandomMatchUI.cs`: Random Match now shows a searching status, exposes a Cancel Search action/event, and provides `SetMatchFound` for a trusted backend adapter to display a validated 1–4 player room. This remains UI/event plumbing only; it does not perform real matchmaking or claim that a room was found. Not compiled/tested in Unity.

- Team room roster extended: `TeamLobbyUI.cs` now shows up to four player slots with temporary avatar initials, names, READY/NOT READY status, a local Ready toggle, and an all-ready gate (`CanStartMatch`). Trusted game-service code can update member names, avatar initials and ready states through public methods. Real avatar images, online sync and room start authority are not connected. Not compiled/tested in Unity.


- Dress sharing UI prototype added: `UnityStarter/Assets/Scripts/UI/DressSharingUI.cs` shows owned and borrowed dresses, supports sharing an owned cosmetic dress with a name in the local approved-friends list for a fixed seven-day loan, prevents borrowed/already-lent dresses from being shared onward, and tracks local expiry. This is local prototype logic only: friend verification, inventory ownership, persistent storage, server-authoritative time, cross-player delivery and automatic return on both accounts still require a trusted online service. Not compiled or tested in Unity.


- Shared Purchase Home Hall UI prototype added: `UnityStarter/Assets/Scripts/UI/SharedPurchaseHomeHallUI.cs` creates a common hall panel with a visitor roster, Dress/Power/Coin/Vehicle/Pet/Kingdom stores and Avatar Studio entry points, three optional sponsor-TV buttons, and TV 4 Scam Alert with Tamil/English/Hindi selection. `SetVisitors` is the integration point for a trusted online room service. This is local UI/event plumbing only: it does not create a real shared online room, verify player presence, process purchases, or play sponsor campaigns. The script has not been compiled or tested in Unity.


## Profile Avatar Studio prototype — 2027-01-02
- Added `UnityStarter/Assets/Scripts/UI/ProfileAvatarStudioUI.cs` as an additive Profile-only entry point.
- Players can choose a Male Avatar or Female Avatar, request an optional own-photo avatar, and open Profile Shop categories for Dresses, Shoes, Cars and Accessories.
- The own-photo action is consent-gated and only raises an integration event. This prototype does not access, upload, store or process a photo, generate a 3D clone, or expose a photo to other players.
- Before a real photo-avatar service is connected, it must provide clear privacy/storage/deletion information, required guardian approval, secure private processing, and a way to remove the source photo. Do not accept photos of another person without their permission.
- Shop category buttons only raise local selection events. They do not charge money, purchase items, grant ownership, or connect to a wallet/store.
- Connect `AvatarTypeSelected`, `OwnPhotoCloneRequested` and `ShopCategorySelected` to trusted profile/inventory services. The selected avatar and owned cosmetics must be saved server-side before online release.
- Source has been committed, but Unity compilation, UI layout checks, photo-service integration and Android device testing have not been performed.


- Profile Avatar Studio follow-up: Male/Female selection now persists locally on the current device using PlayerPrefs and exposes the selected type for a future character visual adapter. Shop category selection reports that the catalogue/purchase service is not connected. The photo-clone control explicitly states that guardian approval and a secure private service are required; it does not upload or process photos and now clearly reports that no photo was uploaded. This remains a local UI prototype, not a real avatar model, photo-clone pipeline, or commerce system. Unity compile and Android testing are still pending.

## Level 1 battle and team lobby prototype — 2027-01-02
- Added the six-power Level 1 fantasy battle prototype in `UnityStarter/Assets/Scripts/Gameplay/Level1FantasyBattlePowers.cs`, with optional cinematic feedback in `UnityStarter/Assets/Scripts/Camera/Level1CinematicBattleFeedback.cs`. These are local Unity prototypes; Inspector setup, compilation, Play Mode and device testing remain pending.
- Added `Level1SpectatorCamera.cs` and elimination guards so an eliminated player is restricted to spectating rather than active gameplay. The camera and scene references still require Inspector setup and Unity verification.
- Added `MatchLobbyReadyUI.cs` with four visible lobby slots, individual Ready state, leader-only Start gating, and an Invite entry point connected to the existing local `FriendsInviteUI` panel. This is not yet a live online lobby: server-side invitations, readiness synchronisation and authoritative Start remain pending.
- `FOUR_PLAYER_LOBBY_INVITE_READY_BACKEND_CONTRACT.md` records the proposed authenticated team API and server-side validation requirements. It is a contract document only; no production lobby API or database migration is claimed.
- Recall Key and optional consent-based life-transfer rules are documented in `RECALL_KEY_SYSTEM_SPEC.md`. This remains a design specification; authoritative inventory, atomic life transfer, safe respawn and network testing are not implemented.
