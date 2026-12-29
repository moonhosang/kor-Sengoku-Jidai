// Sengoku Jidai 한국어 패치 설치기 (.NET Framework 4, 추가 설치 불필요)
// 게임이 지원하는 언어 추가 방식을 쓴다: 한국어 파일을 새로 만들고, 원본 두 파일에는 언어 한 줄씩만 더한다.
// 엔진이 문자 코드 0~0x51D만 그리므로, 한글은 payload의 글꼴과 번역문에서 0x100~0x51D 자리로 옮겨 두었다(tools/build.py).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
[assembly: AssemblyTitle("Sengoku Jidai Korean Patch")]
[assembly: AssemblyVersion("1.0.0.0")]

class Patch
{
    const string Added = "KoreanPatch_files.txt";                 // 패치가 새로 만든 파일 목록
    const string LangLine = "[KOR]\r\n";
    const string NameLine = "\r\nIDS_LANG_KOR,\"Korean\",";        // 언어 목록에 보이는 이름
    static readonly string[] Roots = { "Data\\Text", "Campaigns", "Multiplayer" };
    static readonly Regex Source = new Regex(@"^text\d+\.txt$", RegexOptions.IgnoreCase);
    static readonly Regex Line = new Regex("^(\\s*[A-Za-z0-9_\\-]+\\s*,\\s*\")(.*?)(\"\\s*,?.*)$", RegexOptions.Singleline);
    static readonly Encoding Latin = Encoding.GetEncoding(28591);
    readonly string game; readonly Action<string, int> log;
    readonly Dictionary<string, byte[]> files = new Dictionary<string, byte[]>();
    readonly Dictionary<string, string> text = new Dictionary<string, string>();
    public int Matched, Total;

    public Patch(string g, Action<string, int> l) { game = g; log = l; }
    string At(string rel) { return Path.Combine(game, rel); }
    string Lang { get { return At("Core\\LANG.TXT"); } }
    string Text1 { get { return At("Data\\Text\\Text1.txt"); } }
    public static bool Valid(string g)
    {
        try { return !string.IsNullOrEmpty(g) && new[] { "SJIDAI.EXE", "Core\\LANG.TXT", "Data\\Text\\Text1.txt", "System\\font.txt" }.All(f => File.Exists(Path.Combine(g, f))); }
        catch (ArgumentException) { return false; }
    }
    public static bool Running() { return Process.GetProcessesByName("SJIDAI").Length > 0; }

    void Load()
    {
        using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload"))
        using (var z = new DeflateStream(s, CompressionMode.Decompress))
        using (var m = new MemoryStream())
        {
            z.CopyTo(m); m.Position = 0; var r = new BinaryReader(m);
            for (int n = r.ReadInt32(); n > 0; n--) { string k = Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32())); files[k.Replace('/', '\\')] = r.ReadBytes(r.ReadInt32()); }
            for (int n = r.ReadInt32(); n > 0; n--) { string k = Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32())); text[k] = Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32())); }
        }
    }
    static string ReadText(string p)
    {
        var b = File.ReadAllBytes(p);
        if (b.Length < 2 || b[0] != 0xFF || b[1] != 0xFE) return null; // 게임은 UTF-16 LE만 읽는다
        return Encoding.Unicode.GetString(b, 2, b.Length - 2);
    }
    static byte[] Utf16(string s) { return new byte[] { 0xFF, 0xFE }.Concat(Encoding.Unicode.GetBytes(s)).ToArray(); }
    static void Write(string p, byte[] b) { string t = p + ".kotmp"; File.WriteAllBytes(t, b); File.Copy(t, p, true); File.Delete(t); }

    // 영어 원문의 해시로 번역을 찾는다. 게임 업데이트로 바뀐 문장은 영어로 남는다.
    string Translate(string s, SHA1 sha, ref int hit)
    {
        var a = s.Split('\n');
        for (int i = 0; i < a.Length; i++)
        {
            var m = Line.Match(a[i]); if (!m.Success || m.Groups[2].Length == 0) continue;
            Total++; string ko;
            string h = BitConverter.ToString(sha.ComputeHash(Encoding.Unicode.GetBytes(m.Groups[2].Value)), 0, 8).Replace("-", "").ToLowerInvariant();
            if (text.TryGetValue(h, out ko)) { a[i] = m.Groups[1].Value + ko + m.Groups[3].Value; hit++; }
        }
        Matched += hit; return string.Join("\n", a);
    }
    // 원래 글꼴 설정에서 글꼴 이름만 바꾸고, 한글이 뭉개지는 작은 크기를 조금 키운다
    static string Fonts(string s)
    {
        return Regex.Replace(s, @"(?m)^\[(\w+)\][^\[]*", m =>
        {
            bool sans = Regex.IsMatch(m.Groups[1].Value, "^(SmallFont|TinyFont|SmallToolTipFont|PasswordFont)$");
            string t = Regex.Replace(m.Value, @"(?m)^name [^\r\n]+", "name " + (sans ? "KRSans" : "KRSerif"));
            return Regex.Replace(t, @"(?m)^height (\d+)", x => "height " + Math.Max(12, int.Parse(x.Groups[1].Value)));
        });
    }
    public void Install()
    {
        log("패치 데이터를 읽는 중...", 5); Load();
        var o = new Dictionary<string, byte[]>(files);
        string t1 = ReadText(Text1), lang = File.ReadAllText(Lang, Latin);
        if (t1 == null || !lang.Contains("[ENG]")) throw new Exception("게임 파일 형식이 예상과 다릅니다. Steam에서 '게임 파일 무결성 검사'를 한 뒤 다시 시도하세요. 파일은 변경하지 않았습니다.");
        log("한국어 텍스트를 만드는 중...", 15);
        using (var sha = SHA1.Create())
            foreach (var root in Roots.Where(r => Directory.Exists(At(r))))
                foreach (var f in Directory.GetFiles(At(root), "*.txt", SearchOption.AllDirectories).Where(f => Source.IsMatch(Path.GetFileName(f))))
                {
                    string s = ReadText(f); if (s == null) continue;
                    bool main = string.Equals(f, Text1, StringComparison.OrdinalIgnoreCase);
                    if (main) s = s.Replace(NameLine, "");
                    int hit = 0; s = Translate(s, sha, ref hit);
                    if (main) s = s.TrimEnd('\r', '\n') + "\r\nIDS_LANG_KOR,\"" + text["language"] + "\",\r\n";
                    if (hit > 0) o[Path.ChangeExtension(f, null).Substring(game.TrimEnd('\\').Length + 1) + "_KOR.txt"] = Utf16(s);
                }
        if (Matched < 8000) throw new Exception("게임 텍스트가 이 패치와 맞지 않습니다(일치 " + Matched + "줄). 파일은 변경하지 않았습니다.");
        o["System\\font_KOR.txt"] = Latin.GetBytes(Fonts(File.ReadAllText(At("System\\font.txt"), Latin)));
        log("파일을 설치하는 중...", 60);
        Write(At(Added), Encoding.UTF8.GetBytes("# 한국어 패치가 만든 파일 목록입니다. 복원할 때 필요하니 지우지 마세요.\r\n" + string.Join("\r\n", o.Keys.OrderBy(x => x, StringComparer.Ordinal)) + "\r\n"));
        int n = 0; foreach (var x in o) { Write(At(x.Key), x.Value); log("파일을 설치하는 중... " + (++n) + "/" + o.Count, 60 + n * 35 / o.Count); }
        // 원본 파일은 마지막에, 한 줄씩만 더한다
        if (!t1.Contains(NameLine)) Write(Text1, Utf16(t1 + NameLine));
        if (!Regex.IsMatch(lang, @"(?m)^\[KOR\]")) { var m = Regex.Matches(lang, @"(?m)^\[[A-Z]{3}\]\r\n"); int p = m[m.Count - 1].Index + m[m.Count - 1].Length; Write(Lang, Latin.GetBytes(lang.Insert(p, LangLine))); }
        log("설치 완료 (번역 " + Matched.ToString("N0") + "줄)", 100);
    }
    public bool Installed { get { return File.Exists(At(Added)) || File.Exists(At("System\\font_KOR.txt")); } }
    public void Restore()
    {
        if (!Installed) throw new Exception("패치가 설치되지 않은 상태라 복원할 것이 없습니다.");
        string lang = File.ReadAllText(Lang, Latin), t1 = ReadText(Text1);
        if (lang.Contains(LangLine)) Write(Lang, Latin.GetBytes(lang.Replace(LangLine, "")));
        if (t1 != null && t1.Contains(NameLine)) Write(Text1, Utf16(t1.Replace(NameLine, "")));
        log("패치 파일을 지우는 중...", 50);
        IEnumerable<string> l;
        if (File.Exists(At(Added))) l = File.ReadAllLines(At(Added), Encoding.UTF8).Where(x => x.Length > 0 && x[0] != '#');
        else { Load(); l = files.Keys.Concat(new[] { "System\\font_KOR.txt" }).Concat(Roots.Where(r => Directory.Exists(At(r))).SelectMany(r => Directory.GetFiles(At(r), "*_KOR.txt", SearchOption.AllDirectories)).Select(f => f.Substring(game.TrimEnd('\\').Length + 1))); }
        string full = Path.GetFullPath(game).TrimEnd('\\') + "\\";
        foreach (var x in l.ToArray()) { string f = Path.GetFullPath(At(x)); if (f.StartsWith(full, StringComparison.OrdinalIgnoreCase) && Regex.IsMatch(Path.GetFileName(f), @"^(text\d+_KOR\.txt|font_KOR\.txt|KR(Sans|Serif)\.ttf)$", RegexOptions.IgnoreCase) && File.Exists(f)) File.Delete(f); }
        if (File.Exists(At(Added))) File.Delete(At(Added));
        log("원본 복원 완료", 100);
    }
}

class Win : Form
{
    const string Folder = "Sengoku Jidai";
    readonly TextBox path = new TextBox(); readonly Label state = new Label(); readonly ProgressBar bar = new ProgressBar();
    readonly Button install = new Button(), restore = new Button(), browse = new Button();

    static string Find()
    {
        for (var d = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory); d != null; d = d.Parent) if (Patch.Valid(d.FullName)) return d.FullName; // 게임 폴더 안에 압축을 푼 경우
        var steam = new List<string>();
        foreach (var k in new[] { new[] { @"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath" }, new[] { @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath" } })
        { var v = Registry.GetValue(k[0], k[1], null) as string; if (v != null) steam.Add(v.Replace('/', '\\')); }
        foreach (var s in steam.ToArray())
        {
            string f = Path.Combine(s, "steamapps\\libraryfolders.vdf");
            if (File.Exists(f)) foreach (Match m in Regex.Matches(File.ReadAllText(f), "\"path\"\\s+\"([^\"]+)\"")) steam.Add(m.Groups[1].Value.Replace("\\\\", "\\"));
        }
        return steam.Select(s => Path.Combine(s, "steamapps\\common", Folder)).FirstOrDefault(Patch.Valid) ?? "";
    }
    void Check()
    {
        bool ok = Patch.Valid(path.Text.Trim());
        state.ForeColor = ok ? Color.FromArgb(20, 110, 60) : Color.FromArgb(180, 50, 20);
        state.Text = ok ? "게임을 찾았습니다. '한국어 패치 설치'를 누르세요." : "게임을 찾지 못했습니다. '찾기...'로 " + Folder + " 폴더를 지정하세요.";
    }
    public Win()
    {
        Text = "Sengoku Jidai 한국어 패치 1.0"; AutoScaleMode = AutoScaleMode.None; Font = new Font("맑은 고딕", 15f, FontStyle.Regular, GraphicsUnit.Pixel);
        ClientSize = new Size(660, 250); FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; StartPosition = FormStartPosition.CenterScreen;
        var a = new Label { Text = "게임 설치 폴더", Location = new Point(16, 14), AutoSize = true };
        path.SetBounds(16, 40, 540, 26); path.Text = Find(); browse.Text = "찾기..."; browse.SetBounds(564, 39, 80, 28);
        var b = new Label { Text = "설치 후 게임 메인 메뉴의 언어(국기) 버튼에서 'Korean'을 고르면\n한국어로 나옵니다. Steam 언어 설정은 바꾸지 않아도 됩니다.", Location = new Point(16, 76), Size = new Size(628, 48) };
        state.SetBounds(16, 128, 628, 24); bar.SetBounds(16, 156, 628, 18);
        install.Text = "한국어 패치 설치"; install.SetBounds(16, 192, 310, 42); restore.Text = "원본으로 복원"; restore.SetBounds(334, 192, 310, 42);
        Controls.AddRange(new Control[] { a, path, browse, b, state, bar, install, restore });
        path.TextChanged += (s, e) => Check(); Check();
        browse.Click += (s, e) => { using (var d = new FolderBrowserDialog { Description = Folder + " 폴더를 선택하세요" }) if (d.ShowDialog(this) == DialogResult.OK) path.Text = d.SelectedPath; };
        install.Click += (s, e) => Go(p => p.Install(), "설치가 끝났습니다.\n\n게임을 실행한 뒤 메인 메뉴의 언어(국기) 버튼에서 'Korean'을 고르세요.");
        restore.Click += (s, e) => Go(p => p.Restore(), "원본으로 복원했습니다.");
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); install.Select(); }
    async void Go(Action<Patch> job, string done)
    {
        string g = path.Text.Trim(), error = null;
        if (!Patch.Valid(g)) { MessageBox.Show(this, Folder + " 폴더가 아닙니다.", Text); return; }
        if (Patch.Running()) { MessageBox.Show(this, "게임을 종료한 뒤 다시 시도하세요.", Text); return; }
        install.Enabled = restore.Enabled = browse.Enabled = false; state.ForeColor = SystemColors.ControlText;
        Action<string, int> log = (m, v) => BeginInvoke((Action)(() => { state.Text = m; bar.Value = v; }));
        try { await Task.Run(() => job(new Patch(g, log))); }
        catch (UnauthorizedAccessException) { error = "파일에 쓸 권한이 없습니다. 이 프로그램을 우클릭하고 '관리자 권한으로 실행'을 누르세요."; }
        catch (Exception x) { error = x.Message; }
        install.Enabled = restore.Enabled = browse.Enabled = true; if (error != null) state.Text = "완료하지 못했습니다.";
        MessageBox.Show(this, error ?? done, Text, MessageBoxButtons.OK, error == null ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }
    [STAThread]
    static int Main(string[] v)
    {
        if (v.Length == 2 && (v[0] == "/install" || v[0] == "/restore"))
        {
            try { if (!Patch.Valid(v[1])) return 2; if (Patch.Running()) return 3; var p = new Patch(v[1], (m, x) => { }); if (v[0] == "/install") p.Install(); else p.Restore(); return 0; }
            catch (Exception x) { File.WriteAllText(Path.Combine(Path.GetTempPath(), "sjko_error.txt"), x.ToString()); return 1; }
        }
        Application.EnableVisualStyles(); Application.Run(new Win()); return 0;
    }
}
