from pathlib import Path

root = Path("android/app/src/main/java")
files = list(root.rglob("MainActivity.java")) + list(root.rglob("MainActivity.kt"))
if not files:
    raise SystemExit("Capacitor MainActivity not found")

p = files[0]
src = p.read_text()
marker = "RYZONE_WEBVIEW_AUTOPLAY"

if marker not in src:
    if p.suffix == ".java":
        if "import android.os.Bundle;" not in src:
            src = src.replace(
                "import com.getcapacitor.BridgeActivity;",
                "import android.os.Bundle;\nimport com.getcapacitor.BridgeActivity;",
                1,
            )
        method = """
    // RYZONE_WEBVIEW_AUTOPLAY
    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        enableRyzoneVideoAutoplay();
    }

    @Override
    public void onStart() {
        super.onStart();
        enableRyzoneVideoAutoplay();
    }

    @Override
    public void onResume() {
        super.onResume();
        enableRyzoneVideoAutoplay();
    }

    private void enableRyzoneVideoAutoplay() {
        if (getBridge() == null || getBridge().getWebView() == null) return;
        android.webkit.WebView webView = getBridge().getWebView();
        webView.getSettings().setMediaPlaybackRequiresUserGesture(false);
        webView.post(() -> webView.evaluateJavascript(
            "(function(){var v=document.getElementById('splashVideo');if(v){v.controls=false;v.removeAttribute('controls');v.muted=true;var p=v.play();if(p&&p.catch)p.catch(function(){});}})();",
            null
        ));
    }
"""
    else:
        method = """
    // RYZONE_WEBVIEW_AUTOPLAY
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableRyzoneVideoAutoplay()
    }

    override fun onStart() {
        super.onStart()
        enableRyzoneVideoAutoplay()
    }

    override fun onResume() {
        super.onResume()
        enableRyzoneVideoAutoplay()
    }

    private fun enableRyzoneVideoAutoplay() {
        val webView = bridge?.webView ?: return
        webView.settings.mediaPlaybackRequiresUserGesture = false
        webView.post {
            webView.evaluateJavascript(
                "(function(){var v=document.getElementById('splashVideo');if(v){v.controls=false;v.removeAttribute('controls');v.muted=true;var p=v.play();if(p&&p.catch)p.catch(function(){});}})();",
                null
            )
        }
    }
"""
    pos = src.rfind("}")
    if pos < 0:
        raise SystemExit("Could not find MainActivity class closing brace")
    src = src[:pos] + method + src[pos:]

p.write_text(src)
print(f"Enabled forced muted splash autoplay and hidden controls: {p}")
