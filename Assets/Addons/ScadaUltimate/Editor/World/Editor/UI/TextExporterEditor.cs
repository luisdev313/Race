using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Assets.ScadaUltimate.Editor.World.Editor.UI
{
    public class TextExporterEditor : EditorWindow
    {
        // ── EditorPrefs keys ──────────────────────────────────────────
        private const string PREF_COUNT = "TE_HistoryCount";
        private const string PREF_ITEM = "TE_History_";
        private const string PREF_PATH = "TE_ExportPath";

        // ── Font settings ─────────────────────────────────────────────
        private Font selectedFont;
        private int fontSize = 48;
        private Color textColor = Color.black;
        private Color bgColor = Color.clear; // Transparent background
        private FontStyle fontStyle = FontStyle.Normal;
        private TextAnchor textAlignment = TextAnchor.MiddleCenter;

        // ── Text ──────────────────────────────────────────────────────
        private const string AUTO_TEXT =
            "azertyuiopqsdfghjklmwxcvbnAZERTYUIOPQSDFGHJKLMWXCVBN1234567890";
        private string inputText = AUTO_TEXT;

        // ── Export settings ───────────────────────────────────────────
        private int texWidth = 1024;
        private int texHeight = 256;
        private string exportPath;

        // ── Export state ──────────────────────────────────────────────
        private bool _exportPending = false;
        private string _statusMsg = "";

        // ── History ───────────────────────────────────────────────────
        private List<string> history = new List<string>();
        private Vector2 histScroll;
        private bool showHistory = true;

        // ── UI foldouts ───────────────────────────────────────────────
        private bool showFont = true;
        private bool showExport = true;
        private bool showArrayExport = true;

        // ── Cached styles ─────────────────────────────────────────────
        private GUIStyle _header, _exportBtn, _statusStyle, _histRow, _histBtn, _delBtn;
        private bool _stylesOk;

        // ─────────────────────────────────────────────────────────────
        [MenuItem("Engine/Scada Ultimate/UI/Text/Text Generator")]
        public static void ShowWindow()
        {
            var w = GetWindow<TextExporterEditor>("✦ Text Exporter");
            w.minSize = new Vector2(460, 840);
        }

        private void OnEnable() { _stylesOk = false; LoadHistory(); }
        private void OnDisable() { SaveHistory(); }

        // ── Persistence ───────────────────────────────────────────────
        private string BuildPathFromText()
        {
            string name = inputText;
            foreach (char bad in Path.GetInvalidFileNameChars())
                name = name.Replace(bad.ToString(), "");
            name = name.Replace("\n", "").Replace("\r", "").Trim();
            if (name.Length == 0) name = "export";
            if (name.Length > 48) name = name.Substring(0, 48);

            string folder = "Assets";
            if (!string.IsNullOrEmpty(exportPath))
            {
                string d = Path.GetDirectoryName(exportPath);
                if (!string.IsNullOrEmpty(d)) folder = d;
            }
            return folder + "/" + name + ".png";
        }

        private void SaveHistory()
        {
            EditorPrefs.SetInt(PREF_COUNT, history.Count);
            for (int i = 0; i < history.Count; i++)
                EditorPrefs.SetString(PREF_ITEM + i, history[i]);
            EditorPrefs.SetString(PREF_PATH, exportPath ?? BuildPathFromText());
        }

        private void LoadHistory()
        {
            history.Clear();
            int n = EditorPrefs.GetInt(PREF_COUNT, 0);
            for (int i = 0; i < n; i++)
            {
                string e = EditorPrefs.GetString(PREF_ITEM + i, "");
                if (!string.IsNullOrEmpty(e)) history.Add(e);
            }
            exportPath = EditorPrefs.GetString(PREF_PATH, "Assets/" + AUTO_TEXT.Substring(0, 32) + ".png");
        }

        private void ClearHistory()
        {
            int n = EditorPrefs.GetInt(PREF_COUNT, 0);
            for (int i = 0; i < n; i++) EditorPrefs.DeleteKey(PREF_ITEM + i);
            EditorPrefs.DeleteKey(PREF_COUNT);
            EditorPrefs.DeleteKey(PREF_PATH);
            history.Clear();
            SaveHistory();
        }

        // ── Styles ────────────────────────────────────────────────────
        private void BuildStyles()
        {
            if (_stylesOk) return;
            _stylesOk = true;

            _header = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.9f, 0.85f, 1f) }
            };
            _exportBtn = new GUIStyle(GUI.skin.button)
            {
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                padding = new RectOffset(0, 0, 10, 10),
                normal = { textColor = Color.white, background = SolidTex(new Color(0.30f, 0.15f, 0.65f)) },
                hover = { textColor = Color.white, background = SolidTex(new Color(0.45f, 0.25f, 0.85f)) }
            };
            _statusStyle = new GUIStyle(EditorStyles.helpBox) { wordWrap = true };
            _histRow = new GUIStyle(EditorStyles.helpBox) { padding = new RectOffset(6, 6, 4, 4) };
            _histBtn = new GUIStyle(EditorStyles.miniButton) { alignment = TextAnchor.MiddleLeft, fontSize = 10 };
            _delBtn = new GUIStyle(EditorStyles.miniButton)
            {
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.4f, 0.4f) }
            };
        }

        private static Texture2D SolidTex(Color c)
        {
            var t = new Texture2D(2, 2); t.SetPixels(new[] { c, c, c, c }); t.Apply(); return t;
        }

        // ═════════════════════════════════════════════════════════════
        // OnGUI
        // ═════════════════════════════════════════════════════════════
        private void OnGUI()
        {
            BuildStyles();

            // Header
            EditorGUI.DrawRect(new Rect(0, 0, position.width, 48), new Color(0.18f, 0.10f, 0.35f));
            GUI.Label(new Rect(0, 8, position.width, 36), "✦  TEXT FONT  &  PNG EXPORTER", _header);
            GUILayout.Space(54);

            // Text input
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Text Content", EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("⚡ Auto-Generate", GUILayout.Width(130), GUILayout.Height(20)))
            { inputText = AUTO_TEXT; exportPath = BuildPathFromText(); GUI.FocusControl(null); }
            EditorGUILayout.EndHorizontal();
            EditorGUI.BeginChangeCheck();
            inputText = EditorGUILayout.TextArea(inputText, GUILayout.Height(60));
            if (EditorGUI.EndChangeCheck())
                exportPath = BuildPathFromText();
            GUILayout.Space(8);

            // Font settings
            showFont = EditorGUILayout.BeginFoldoutHeaderGroup(showFont, "  Font & Style Settings");
            if (showFont)
            {
                EditorGUI.indentLevel++;
                selectedFont = (Font)EditorGUILayout.ObjectField("Font Asset", selectedFont, typeof(Font), false);
                fontSize = EditorGUILayout.IntSlider("Font Size", fontSize, 8, 256);
                fontStyle = (FontStyle)EditorGUILayout.EnumPopup("Font Style", fontStyle);
                textAlignment = (TextAnchor)EditorGUILayout.EnumPopup("Alignment", textAlignment);
                textColor = EditorGUILayout.ColorField("Text Color", textColor);
                bgColor = EditorGUILayout.ColorField(new GUIContent("Background Color"), bgColor, true, true, false);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            GUILayout.Space(6);

            // Export settings (PNG)
            showExport = EditorGUILayout.BeginFoldoutHeaderGroup(showExport, "  Image Export Settings");
            if (showExport)
            {
                EditorGUI.indentLevel++;
                texWidth = EditorGUILayout.IntField("Width (px)", texWidth);
                texHeight = EditorGUILayout.IntField("Height (px)", texHeight);
                EditorGUILayout.BeginHorizontal();
                exportPath = EditorGUILayout.TextField("Output Path", exportPath);
                if (GUILayout.Button("Browse", GUILayout.Width(64)))
                {
                    string def = AUTO_TEXT.Length > 32 ? AUTO_TEXT.Substring(0, 32) : AUTO_TEXT;
                    string chosen = EditorUtility.SaveFilePanel("Save PNG", Application.dataPath, def, "png");
                    if (!string.IsNullOrEmpty(chosen))
                        exportPath = FileUtil.GetProjectRelativePath(chosen);
                }
                EditorGUILayout.EndHorizontal();
                if (GUILayout.Button("↺  Reset filename to Text Content", EditorStyles.miniButton))
                    exportPath = BuildPathFromText();
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            GUILayout.Space(6);

            // Array Export Section
            showArrayExport = EditorGUILayout.BeginFoldoutHeaderGroup(showArrayExport, "  Text & PNG Array Exporter");
            if (showArrayExport)
            {
                EditorGUI.indentLevel++;

                // PNG Array Export Button
                if (GUILayout.Button("🖼  Export Each Character as Individual PNG Array", GUILayout.Height(26)))
                    ExportPNGArrayToFolder();

                GUILayout.Space(4);

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Copy C# Array", EditorStyles.miniButton))
                    CopyTextArrayToClipboard(ArrayFormat.CSharp);
                if (GUILayout.Button("Copy JSON Array", EditorStyles.miniButton))
                    CopyTextArrayToClipboard(ArrayFormat.Json);
                if (GUILayout.Button("Copy CSV", EditorStyles.miniButton))
                    CopyTextArrayToClipboard(ArrayFormat.Csv);
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Save as .json File", EditorStyles.miniButton))
                    SaveArrayToFile("json", GetFormattedArray(ArrayFormat.Json));
                if (GUILayout.Button("Save as .txt File", EditorStyles.miniButton))
                    SaveArrayToFile("txt", GetFormattedArray(ArrayFormat.Lines));
                EditorGUILayout.EndHorizontal();
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            GUILayout.Space(10);

            // Apply to selection
            if (GUILayout.Button("Apply Font to Selected UI Text / TextMesh", GUILayout.Height(28)))
                ApplyToSelection();
            GUILayout.Space(8);

            // Preview
            DrawLivePreview();
            GUILayout.Space(8);

            // Single Image Export button
            if (GUILayout.Button("⬇  Export Single PNG", _exportBtn, GUILayout.Height(40)))
                ScheduleExport();

            // Status
            _statusStyle.normal.textColor = _statusMsg.StartsWith("✓")
                ? new Color(0.3f, 0.9f, 0.4f)
                : new Color(1f, 0.45f, 0.35f);
            GUILayout.Label(_statusMsg, _statusStyle, GUILayout.Height(32));

            GUILayout.Space(8);
            DrawHistory();
        }

        private void DrawLivePreview()
        {
            GUILayout.Label("Preview  (" + texWidth + " × " + texHeight + " px)", EditorStyles.boldLabel);

            float panelW = position.width - 20f;
            float aspect = texWidth > 0 ? (float)texHeight / texWidth : 0.25f;
            float panelH = Mathf.Clamp(panelW * aspect, 60f, 320f);
            Rect box = GUILayoutUtility.GetRect(panelW, panelH);

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                fontStyle = fontStyle,
                alignment = textAlignment,
                wordWrap = true,
                clipping = TextClipping.Clip,
                normal = { textColor = textColor }
            };
            if (selectedFont != null)
            {
                style.font = selectedFont;
                selectedFont.RequestCharactersInTexture(inputText, fontSize, fontStyle);
            }

            GUI.Label(box, inputText, style);

            Color bc = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            EditorGUI.DrawRect(new Rect(box.x, box.y, box.width, 1f), bc);
            EditorGUI.DrawRect(new Rect(box.x, box.yMax - 1f, box.width, 1f), bc);
            EditorGUI.DrawRect(new Rect(box.x, box.y, 1f, box.height), bc);
            EditorGUI.DrawRect(new Rect(box.xMax - 1f, box.y, 1f, box.height), bc);
        }

        // ═════════════════════════════════════════════════════════════
        // PNG ARRAY EXPORT TO FOLDER
        // ═════════════════════════════════════════════════════════════
        private void ExportPNGArrayToFolder()
        {
            if (string.IsNullOrEmpty(inputText))
            {
                _statusMsg = "✗ Input text is empty.";
                return;
            }

            string folder = EditorUtility.OpenFolderPanel("Select Folder to Export PNG Array", Application.dataPath, "");
            if (string.IsNullOrEmpty(folder)) return;

            char[] uniqueChars = inputText.Distinct().ToArray();
            int count = 0;
            int size = Mathf.Clamp(texHeight, 64, 1024); // Use square resolution for individual characters

            foreach (char c in uniqueChars)
            {
                if (char.IsWhiteSpace(c)) continue;

                Texture2D charTex = BakeText(c.ToString(), size, size);
                if (charTex == null) continue;

                byte[] pngData = charTex.EncodeToPNG();
                DestroyImmediate(charTex);

                string safeCharName = char.IsLetterOrDigit(c) ? c.ToString() : $"char_{(int)c}";
                string filePath = Path.Combine(folder, $"{safeCharName}.png");

                File.WriteAllBytes(filePath, pngData);
                count++;
            }

            AssetDatabase.Refresh();
            _statusMsg = $"✓ Exported {count} individual character PNGs to folder!";
            UnityEngine.Debug.Log($"[TextExporter] Exported {count} character PNGs to: {folder}");
        }

        // ═════════════════════════════════════════════════════════════
        // TEXT ARRAY EXPORT LOGIC
        // ═════════════════════════════════════════════════════════════
        private enum ArrayFormat { CSharp, Json, Csv, Lines }

        private string GetFormattedArray(ArrayFormat format)
        {
            string[] items = inputText.Select(c => c.ToString()).ToArray();

            switch (format)
            {
                case ArrayFormat.CSharp:
                    return "public static readonly string[] TextArray = new string[] {\n    \""
                        + string.Join("\", \"", items) + "\"\n};";

                case ArrayFormat.Json:
                    return "[\n  \"" + string.Join("\",\n  \"", items) + "\"\n]";

                case ArrayFormat.Csv:
                    return string.Join(",", items.Select(x => $"\"{x}\""));

                case ArrayFormat.Lines:
                    return string.Join("\n", items);

                default:
                    return "";
            }
        }

        private void CopyTextArrayToClipboard(ArrayFormat format)
        {
            string formatted = GetFormattedArray(format);
            EditorGUIUtility.systemCopyBuffer = formatted;
            _statusMsg = $"✓ Copied {format} array to clipboard!";
            UnityEngine.Debug.Log($"[TextExporter] Copied Array:\n{formatted}");
        }

        private void SaveArrayToFile(string extension, string content)
        {
            string path = EditorUtility.SaveFilePanel("Save Array File", Application.dataPath, "TextArray", extension);
            if (string.IsNullOrEmpty(path)) return;

            File.WriteAllText(path, content);
            AssetDatabase.Refresh();
            _statusMsg = $"✓ Exported array to file: {FileUtil.GetProjectRelativePath(path)}";
            UnityEngine.Debug.Log($"[TextExporter] File saved to {path}");
        }

        // ═════════════════════════════════════════════════════════════
        // EXPORT SINGLE PNG IMAGE BAKE
        // ═════════════════════════════════════════════════════════════
        private void ScheduleExport()
        {
            if (string.IsNullOrEmpty(exportPath))
            {
                _statusMsg = "✗  Set a valid output path first.";
                return;
            }

            Font font = selectedFont != null ? selectedFont : GUI.skin.font;
            font.RequestCharactersInTexture(inputText, fontSize, fontStyle);

            _exportPending = true;
            _statusMsg = "";
            Repaint();

            EditorApplication.delayCall += DoExport;
        }

        private void DoExport()
        {
            EditorApplication.delayCall -= DoExport;
            _exportPending = false;

            try
            {
                int w = Mathf.Clamp(texWidth, 8, 4096);
                int h = Mathf.Clamp(texHeight, 8, 4096);

                string absPath = Path.IsPathRooted(exportPath)
                    ? exportPath
                    : Path.Combine(
                        Application.dataPath.Replace("/Assets", ""),
                        exportPath.TrimStart('/', '\\'));

                string dir = Path.GetDirectoryName(absPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                Texture2D output = BakeText(inputText, w, h);

                if (output == null)
                {
                    _statusMsg = "✗  Bake failed — check Console.";
                    Repaint(); return;
                }

                byte[] png = output.EncodeToPNG();
                DestroyImmediate(output);

                if (png == null || png.Length == 0)
                    throw new System.Exception("EncodeToPNG returned empty data.");

                File.WriteAllBytes(absPath, png);

                string rel = FileUtil.GetProjectRelativePath(absPath);
                if (string.IsNullOrEmpty(rel)) rel = exportPath;
                if (!history.Contains(rel)) history.Add(rel);
                SaveHistory();

                AssetDatabase.Refresh();

                _statusMsg = "✓  Saved " + w + "×" + h + "px  →  " + rel;
                UnityEngine.Debug.Log("[TextExporter] ✓ " + absPath + "  (" + w + "×" + h + "px)");
                Repaint();
                EditorUtility.RevealInFinder(absPath);
            }
            catch (System.Exception ex)
            {
                _statusMsg = "✗  " + ex.Message;
                UnityEngine.Debug.LogError("[TextExporter] Export error: " + ex);
                Repaint();
            }
        }

        private Texture2D BakeText(string textToBake, int w, int h)
        {
            Font font = selectedFont != null ? selectedFont : GUI.skin.font;

            int bakeSize = fontSize;
            for (int attempt = 0; attempt < 20; attempt++)
            {
                font.RequestCharactersInTexture(textToBake, bakeSize, fontStyle);
                float totalW = 0f;
                foreach (char c in textToBake)
                {
                    CharacterInfo ci;
                    if (font.GetCharacterInfo(c, out ci, bakeSize, fontStyle))
                        totalW += ci.advance;
                }
                if (totalW <= w - 8f || bakeSize <= 4) break;
                bakeSize = Mathf.Max(4, bakeSize - 2);
            }

            font.RequestCharactersInTexture(textToBake, bakeSize, fontStyle);

            Texture srcAtlas = font.material.mainTexture;
            if (srcAtlas == null)
            {
                UnityEngine.Debug.LogError("[TextExporter] Font atlas is null.");
                return null;
            }

            var rt = RenderTexture.GetTemporary(
                srcAtlas.width, srcAtlas.height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
            Graphics.Blit(srcAtlas, rt);

            var savedRT = RenderTexture.active;
            RenderTexture.active = rt;
            var atlas = new Texture2D(srcAtlas.width, srcAtlas.height, TextureFormat.ARGB32, false);
            atlas.ReadPixels(new Rect(0, 0, srcAtlas.width, srcAtlas.height), 0, 0);
            atlas.Apply();
            RenderTexture.active = savedRT;
            RenderTexture.ReleaseTemporary(rt);

            var output = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = bgColor;

            float lineW = 0f;
            foreach (char c in textToBake)
            {
                CharacterInfo ci;
                if (font.GetCharacterInfo(c, out ci, bakeSize, fontStyle))
                    lineW += ci.advance;
            }

            float startX;
            switch (textAlignment)
            {
                case TextAnchor.UpperLeft:
                case TextAnchor.MiddleLeft:
                case TextAnchor.LowerLeft: startX = 4f; break;
                case TextAnchor.UpperRight:
                case TextAnchor.MiddleRight:
                case TextAnchor.LowerRight: startX = w - lineW - 4f; break;
                default: startX = (w - lineW) * 0.5f; break;
            }

            float baselineY;
            switch (textAlignment)
            {
                case TextAnchor.UpperLeft:
                case TextAnchor.UpperCenter:
                case TextAnchor.UpperRight:
                    baselineY = h - bakeSize * 0.8f; break;
                case TextAnchor.LowerLeft:
                case TextAnchor.LowerCenter:
                case TextAnchor.LowerRight:
                    baselineY = bakeSize * 0.3f; break;
                default:
                    baselineY = (h - bakeSize) * 0.5f + bakeSize * 0.2f; break;
            }

            float curX = startX;
            foreach (char c in textToBake)
            {
                CharacterInfo ci;
                if (!font.GetCharacterInfo(c, out ci, bakeSize, fontStyle))
                { curX += bakeSize * 0.5f; continue; }

                int aw = atlas.width;
                int ah = atlas.height;

                int gw = ci.glyphWidth > 0 ? ci.glyphWidth : Mathf.Abs(Mathf.RoundToInt((ci.uvTopRight.x - ci.uvBottomLeft.x) * aw));
                int gh = ci.glyphHeight > 0 ? ci.glyphHeight : Mathf.Abs(Mathf.RoundToInt((ci.uvTopRight.y - ci.uvBottomLeft.y) * ah));

                if (gw <= 0 || gh <= 0) { curX += ci.advance; continue; }

                int dstX0 = Mathf.RoundToInt(curX + ci.minX);
                int dstY0 = Mathf.RoundToInt(baselineY + ci.minY);

                for (int gy = 0; gy < gh; gy++)
                {
                    float tY = gh > 1 ? (float)gy / (gh - 1) : 0.5f;
                    float v = Mathf.Lerp(ci.uvBottomLeft.y, ci.uvTopRight.y, tY);
                    int srcY = Mathf.Clamp(Mathf.RoundToInt(v * ah), 0, ah - 1);

                    for (int gx = 0; gx < gw; gx++)
                    {
                        float tX = gw > 1 ? (float)gx / (gw - 1) : 0.5f;
                        float u = Mathf.Lerp(ci.uvBottomLeft.x, ci.uvTopRight.x, tX);
                        int srcX = Mathf.Clamp(Mathf.RoundToInt(u * aw), 0, aw - 1);

                        int px = dstX0 + gx;
                        int py = dstY0 + gy;
                        if (px < 0 || px >= w || py < 0 || py >= h) continue;

                        Color ap = atlas.GetPixel(srcX, srcY);
                        if (ap.a < 0.004f) continue;

                        int idx = py * w + px;
                        pixels[idx] = Color.Lerp(pixels[idx], textColor, ap.a);
                    }
                }

                curX += ci.advance;
            }

            DestroyImmediate(atlas);

            output.SetPixels(pixels);
            output.Apply();
            return output;
        }

        private void DrawHistory()
        {
            EditorGUILayout.BeginHorizontal();
            showHistory = EditorGUILayout.Foldout(showHistory,
                "  Export Path History  [" + history.Count + "]", true, EditorStyles.foldoutHeader);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Clear All", EditorStyles.miniButton, GUILayout.Width(70)))
                if (EditorUtility.DisplayDialog("Clear History", "Remove all saved paths?", "Yes", "Cancel"))
                    ClearHistory();
            EditorGUILayout.EndHorizontal();

            if (!showHistory) return;

            if (history.Count == 0)
            {
                EditorGUILayout.HelpBox("No exports yet — paths appear here after each successful export.", MessageType.None);
                return;
            }

            float rowH = Mathf.Min(history.Count * 28f + 8f, 160f);
            histScroll = EditorGUILayout.BeginScrollView(histScroll, GUILayout.Height(rowH));

            for (int i = history.Count - 1; i >= 0; i--)
            {
                string p = history[i];
                EditorGUILayout.BeginHorizontal(_histRow);
                GUILayout.Label("#" + (i + 1), EditorStyles.centeredGreyMiniLabel, GUILayout.Width(24));

                if (GUILayout.Button(p, _histBtn))
                { exportPath = p; GUI.FocusControl(null); }

                if (GUILayout.Button("📂", EditorStyles.miniButton, GUILayout.Width(26)))
                {
                    string abs = Path.IsPathRooted(p) ? p :
                        Path.Combine(Application.dataPath.Replace("/Assets", ""), p.TrimStart('/', '\\'));
                    if (File.Exists(abs)) EditorUtility.RevealInFinder(abs);
                    else EditorUtility.DisplayDialog("Not Found", "File not found:\n" + abs, "OK");
                }

                if (GUILayout.Button("✕", _delBtn, GUILayout.Width(22)))
                {
                    history.RemoveAt(i);
                    SaveHistory();
                    EditorGUILayout.EndHorizontal();
                    break;
                }
                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();
        }

        private void ApplyToSelection()
        {
            if (selectedFont == null)
            { EditorUtility.DisplayDialog("No Font", "Assign a Font Asset first.", "OK"); return; }

            int count = 0;
            foreach (var go in Selection.gameObjects)
            {
                var uiText = go.GetComponentInChildren<UnityEngine.UI.Text>(true);
                if (uiText != null)
                {
                    Undo.RecordObject(uiText, "Apply Font");
                    uiText.font = selectedFont; uiText.fontSize = fontSize;
                    uiText.fontStyle = fontStyle; uiText.color = textColor;
                    uiText.alignment = textAlignment;
                    EditorUtility.SetDirty(uiText);
                    count++;
                }
                var tm = go.GetComponentInChildren<TextMesh>(true);
                if (tm != null)
                {
                    Undo.RecordObject(tm, "Apply Font");
                    tm.font = selectedFont; tm.fontSize = fontSize;
                    tm.fontStyle = fontStyle; tm.color = textColor;
                    tm.anchor = textAlignment;
                    EditorUtility.SetDirty(tm);
                    count++;
                }
            }

            if (count == 0)
                EditorUtility.DisplayDialog("Nothing Found",
                    "No UI Text or TextMesh found.\n(TextMeshPro requires TMP variant)", "OK");
            else
                UnityEngine.Debug.Log("[TextExporter] ✓ Font applied to " + count + " component(s).");
        }
    }
}