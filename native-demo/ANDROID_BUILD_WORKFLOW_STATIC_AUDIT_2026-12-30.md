# RIYZONE Android Build Workflow Static Audit — 2026-12-30

## Scope

Read-only inspection of the Android build workflow, Capacitor configuration, and the scripts/assets it uses. This document corrects the earlier path-check conclusion after inspecting the actual `native-demo/scripts` directory.

No workflow was run, edited, or deployed as part of this review.

## Confirmed repository structure

The workflow sets `working-directory: native-demo` for job run steps. The two referenced scripts **do exist** at the correct paths relative to that working directory:

- `native-demo/scripts/enable-video-autoplay.py`
- `native-demo/scripts/install-ryzone-launcher-icon.py`

The scripts were fetched and their contents inspected. The previous audit's statement that these scripts were missing was incorrect because the initial lookup checked repository-root `scripts/` rather than `native-demo/scripts/`. That earlier conclusion is superseded by this correction.

## Workflow and script review

1. The workflow generates an Android project with `npx cap add android`, then runs the autoplay script, then installs the launcher icon, syncs Capacitor, and builds a debug APK.
2. The autoplay script searches the generated Android Java/Kotlin source tree for `MainActivity`, adds lifecycle calls to disable the WebView media gesture requirement, and attempts to play the element with ID `splashVideo` muted while hiding its controls.
3. The autoplay script is guarded by a marker to avoid inserting the method more than once. It selects the first matching MainActivity found by recursive search.
4. The launcher-icon script reads the existing repository asset `assets/home page apk logo.jpg`, places it over a white circular background, and generates density-specific mipmap PNGs plus adaptive icon XML and a white background color resource.
5. The launcher script preserves the source artwork within a fitted square; it does not crop the image.
6. Capacitor config uses app ID `com.ryzone.app`, app name `RIYZONE`, and points to the live GitHub Pages app. The wrapper therefore depends on network access for the hosted app.
7. The workflow creates a debug APK artifact, not a signed Play Store release.

## Remaining technical checks

- Confirm that the actual web page contains the expected `splashVideo` element ID. If not, the injected JavaScript safely does nothing.
- Confirm the generated MainActivity source template and Capacitor API compatibility for the Java/Kotlin method calls by running CI; static inspection alone cannot prove compilation.
- Confirm that the launcher icon's adaptive foreground/background appearance is correct on Android launchers. The script writes the same composed artwork into legacy and adaptive foreground PNG resources, so device-level visual testing is still required.
- Confirm the required Android SDK packages and Gradle build work on the current GitHub runner image.
- Review whether automatic muted playback is desired across all app resumes; the script invokes the play attempt on create, start, and resume. Browser policy and device behavior may still prevent playback.

## Not verified

- No GitHub Actions run was started or inspected for this audit.
- No APK artifact was downloaded or installed.
- No physical-device checks were performed for login, navigation, video playback, icon masking, or app lifecycle.
- No release signing configuration was verified.

## Release gate

Keep the output classified as a debug/test APK until a reproducible successful build, signed release configuration, privacy/permission review, and physical-device testing are evidenced.
