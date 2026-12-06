# RIYZONE Native Demo (Capacitor)

This is an isolated Android wrapper project. It does not edit or replace the existing RIYZONE web app, Firebase setup, Cloudflare Worker, Razorpay integration, PWA files, or themes.

- Application ID: `com.ryzone.app`
- App name: `RIYZONE`
- Loads the existing live app: https://riyazryz.github.io/RYZONE/
- Android APK is built by GitHub Actions and uploaded as the `RIYZONE-Demo-APK` workflow artifact.

The demo requires an internet connection because it loads the existing hosted app. This is a Capacitor Android shell, not a fully offline native rewrite. No signing key is included; the workflow produces a debug APK for testing only.
