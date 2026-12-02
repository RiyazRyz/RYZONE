from pathlib import Path

root = Path("android/app/src/main/java")
files = list(root.rglob("MainActivity.java")) + list(root.rglob("MainActivity.kt"))
if not files:
    raise SystemExit("Capacitor MainActivity not found")

p = files[0]
src = p.read_text()

# Apply the WebView media policy in onStart, after Capacitor has created its Bridge/WebView.
if p.suffix == ".java":
    marker = "RYZONE_WEBVIEW_AUTOPLAY"
    if marker not in src:
        if "import android.os.Bundle;" not in src:
            src = src.replace(
                "import com.getcapacitor.BridgeActivity;",
                "import android.os.Bundle;\nimport com.getcapacitor.BridgeActivity;",
                1,
            )
        method = """
    // RYZONE_WEBVIEW_AUTOPLAY
    @Override
    public void onStart() {
        super.onStart();
        if (getBridge() != null && getBridge().getWebView() != null) {
            getBridge().getWebView().getSettings().setMediaPlaybackRequiresUserGesture(false);
        }
    }
"""
        pos = src.rfind("}")
        if pos < 0:
            raise SystemExit("Could not find MainActivity class closing brace")
        src = src[:pos] + method + src[pos:]
else:
    marker = "RYZONE_WEBVIEW_AUTOPLAY"
    if marker not in src:
        method = """
    // RYZONE_WEBVIEW_AUTOPLAY
    override fun onStart() {
        super.onStart()
        bridge?.webView?.settings?.mediaPlaybackRequiresUserGesture = false
    }
"""
        pos = src.rfind("}")
        if pos < 0:
            raise SystemExit("Could not find MainActivity class closing brace")
        src = src[:pos] + method + src[pos:]

p.write_text(src)
print(f"Enabled Android WebView video autoplay after Bridge initialization in {p}")
