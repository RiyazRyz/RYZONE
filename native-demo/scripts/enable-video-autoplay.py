from pathlib import Path

root = Path("android/app/src/main/java")
files = list(root.rglob("MainActivity.java")) + list(root.rglob("MainActivity.kt"))
if not files:
    raise SystemExit("Capacitor MainActivity not found")

p = files[0]
src = p.read_text()

if p.suffix == ".java":
    setting = "setMediaPlaybackRequiresUserGesture(false)"
    if setting not in src:
        if "import android.os.Bundle;" not in src:
            src = src.replace(
                "import com.getcapacitor.BridgeActivity;",
                "import android.os.Bundle;\nimport com.getcapacitor.BridgeActivity;",
                1,
            )
        injection = """        if (getBridge() != null && getBridge().getWebView() != null) {
            getBridge().getWebView().getSettings().setMediaPlaybackRequiresUserGesture(false);
        }"""
        super_call = "super.onCreate(savedInstanceState);"
        if "onCreate(" in src and super_call in src:
            src = src.replace(super_call, super_call + "\n" + injection, 1)
        else:
            method = """
    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
""" + injection + """
    }
"""
            pos = src.rfind("}")
            if pos < 0:
                raise SystemExit("Could not find MainActivity class closing brace")
            src = src[:pos] + method + src[pos:]
else:
    setting = "mediaPlaybackRequiresUserGesture = false"
    if setting not in src:
        injection = "        bridge?.webView?.settings?.mediaPlaybackRequiresUserGesture = false"
        super_call = "super.onCreate(savedInstanceState)"
        if "onCreate(" in src and super_call in src:
            src = src.replace(super_call, super_call + "\n" + injection, 1)
        else:
            method = """
    override fun onCreate(savedInstanceState: android.os.Bundle?) {
        super.onCreate(savedInstanceState)
""" + injection + """
    }
"""
            pos = src.rfind("}")
            if pos < 0:
                raise SystemExit("Could not find MainActivity class closing brace")
            src = src[:pos] + method + src[pos:]

p.write_text(src)
print(f"Enabled Android WebView video autoplay in {p}")
