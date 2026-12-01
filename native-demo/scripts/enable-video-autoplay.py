from pathlib import Path
import re

root = Path("android/app/src/main/java")
files = list(root.rglob("MainActivity.java")) + list(root.rglob("MainActivity.kt"))
if not files:
    raise SystemExit("Capacitor MainActivity not found")

p = files[0]
src = p.read_text()

if p.suffix == ".java":
    setting = "getBridge().getWebView().getSettings().setMediaPlaybackRequiresUserGesture(false);"
    if setting not in src:
        if "import android.os.Bundle;" not in src:
            src = src.replace(
                "import com.getcapacitor.BridgeActivity;",
                "import android.os.Bundle;\nimport com.getcapacitor.BridgeActivity;",
                1,
            )
        method = """
    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        if (getBridge() != null && getBridge().getWebView() != null) {
            getBridge().getWebView().getSettings().setMediaPlaybackRequiresUserGesture(false);
        }
    }
"""
        if re.search(r"public\\s+void\\s+onCreate\\s*\\(", src):
            src = re.sub(
                r"(super\\.onCreate\\(savedInstanceState\\);)",
                r"\\1\n        if (getBridge() != null && getBridge().getWebView() != null) {\n"
                r"            getBridge().getWebView().getSettings().setMediaPlaybackRequiresUserGesture(false);\n"
                r"        }",
                src,
                count=1,
            )
        else:
            pos = src.rfind("}")
            if pos < 0:
                raise SystemExit("Could not find MainActivity class closing brace")
            src = src[:pos] + method + src[pos:]
else:
    setting = "mediaPlaybackRequiresUserGesture = false"
    if setting not in src:
        method = """
    override fun onCreate(savedInstanceState: android.os.Bundle?) {
        super.onCreate(savedInstanceState)
        bridge?.webView?.settings?.mediaPlaybackRequiresUserGesture = false
    }
"""
        if re.search(r"override\\s+fun\\s+onCreate\\s*\\(", src):
            src = re.sub(
                r"(super\\.onCreate\\(savedInstanceState\\))",
                r"\\1\n        bridge?.webView?.settings?.mediaPlaybackRequiresUserGesture = false",
                src,
                count=1,
            )
        else:
            pos = src.rfind("}")
            if pos < 0:
                raise SystemExit("Could not find MainActivity class closing brace")
            src = src[:pos] + method + src[pos:]

p.write_text(src)
print(f"Enabled Android WebView video autoplay in {p}")
