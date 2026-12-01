from pathlib import Path
import re
root = Path("android/app/src/main/java")
files = list(root.rglob("MainActivity.java")) + list(root.rglob("MainActivity.kt"))
if not files:
    raise SystemExit("Capacitor MainActivity not found")
p = files[0]
src = p.read_text()
if p.suffix == ".java":
    if "setMediaPlaybackRequiresUserGesture(false)" not in src:
        if "import android.os.Bundle;" not in src:
            src = src.replace("import com.getcapacitor.BridgeActivity;", "import android.os.Bundle;\nimport com.getcapacitor.BridgeActivity;")
        if re.search(r"public class MainActivity extends BridgeActivity\\s*\\{\\s*\\}", src):
            src = re.sub(
                r"public class MainActivity extends BridgeActivity\\s*\\{\\s*\\}",
                "public class MainActivity extends BridgeActivity {\\n"
                "    @Override\\n"
                "    public void onCreate(Bundle savedInstanceState) {\\n"
                "        super.onCreate(savedInstanceState);\\n"
                "        if (getBridge() != null && getBridge().getWebView() != null) {\\n"
                "            getBridge().getWebView().getSettings().setMediaPlaybackRequiresUserGesture(false);\\n"
                "        }\\n"
                "    }\\n"
                "}",
                src,
                count=1,
            )
        else:
            src = src.rsplit("}", 1)[0] + """
    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        if (getBridge() != null && getBridge().getWebView() != null) {
            getBridge().getWebView().getSettings().setMediaPlaybackRequiresUserGesture(false);
        }
    }
}
"""
    p.write_text(src)
else:
    if "mediaPlaybackRequiresUserGesture = false" not in src:
        src = src.rstrip()
        if src.endswith("}"):
            src = src[:-1] + """
    override fun onCreate(savedInstanceState: android.os.Bundle?) {
        super.onCreate(savedInstanceState)
        bridge?.webView?.settings?.mediaPlaybackRequiresUserGesture = false
    }
}
"""
        p.write_text(src)
print(f"Enabled WebView video autoplay in {p}")
