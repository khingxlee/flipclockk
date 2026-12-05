using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

static class P
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr LoadLibrary(string f);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    static string Lib;

    [STAThread]
    static void Main(string[] a)
    {
        // Windows runs screensavers with /s (show), /c (settings) or /p (preview).
        string s = a.Length > 0 ? a[0].ToLowerInvariant() : "";
        char m = (s.Length > 1 && (s[0] == '/' || s[0] == '-')) ? s[1] : ' ';
        if (m == 'p') return;
        try { SetProcessDPIAware(); } catch { }
        // The .scr lives in System32, so find the WebView2 files in the install folder.
        string b = AppDomain.CurrentDomain.BaseDirectory;
        Lib = File.Exists(Path.Combine(b, "Microsoft.Web.WebView2.Core.dll")) ? b
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "FlipClock");
        AppDomain.CurrentDomain.AssemblyResolve += (o, e) =>
        {
            string f = Path.Combine(Lib, new AssemblyName(e.Name).Name + ".dll");
            return File.Exists(f) ? Assembly.LoadFrom(f) : null;
        };
        try
        {
            string ar = Environment.Is64BitProcess ? "x64" : "x86";
            string l = new[] { Path.Combine(Lib, ar, "WebView2Loader.dll"), Path.Combine(Lib, "runtimes", "win-" + ar, "native", "WebView2Loader.dll") }.FirstOrDefault(File.Exists);
            if (l != null) LoadLibrary(l);
        }
        catch { }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Go(m == 's', m == 'c');
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Go(bool saver, bool cfg) { Application.Run(new Clock(saver, cfg)); }
}

class Clock : Form
{
    [DllImport("kernel32.dll")] static extern uint SetThreadExecutionState(uint f);
    readonly bool saver;
    readonly Microsoft.Web.WebView2.WinForms.WebView2 wv = new Microsoft.Web.WebView2.WinForms.WebView2();
    Point start;

    public Clock(bool saver, bool cfg)
    {
        this.saver = saver;
        Text = "Flip Clock";
        BackColor = Color.Black;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
        if (cfg)
        {
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1000, 620);
        }
        else
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = Screen.PrimaryScreen.Bounds;
            TopMost = saver;
            ShowInTaskbar = !saver;
        }
        if (!saver && !cfg) SetThreadExecutionState(0x80000002); // keep the screen on while the app is open
        wv.Dock = DockStyle.Fill;
        wv.DefaultBackgroundColor = Color.Black;
        Controls.Add(wv);
        Load += async (s, e) => await Init();
        if (saver)
        {
            Cursor.Hide();
            start = Cursor.Position;
            Timer t = new Timer { Interval = 150 };
            t.Tick += (s, e) =>
            {
                Point p = Cursor.Position;
                if (Math.Abs(p.X - start.X) + Math.Abs(p.Y - start.Y) > 15) Application.Exit();
            };
            t.Start();
        }
    }

    async Task Init()
    {
        try
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FlipClock");
            string app = Path.Combine(dir, "app");
            Directory.CreateDirectory(app);
            using (Stream r = Assembly.GetExecutingAssembly().GetManifestResourceStream("index.html"))
            using (FileStream f = File.Create(Path.Combine(app, "index.html")))
                r.CopyTo(f);
            var env = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null, Path.Combine(dir, "data"));
            await wv.EnsureCoreWebView2Async(env);
            var c = wv.CoreWebView2;
            c.SetVirtualHostNameToFolderMapping("flipclock.local", app, Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
            c.Settings.AreDefaultContextMenusEnabled = false;
            c.Settings.AreDevToolsEnabled = false;
            c.Settings.IsStatusBarEnabled = false;
            c.Settings.IsZoomControlEnabled = false;
            c.Settings.AreBrowserAcceleratorKeysEnabled = false;
            c.WebMessageReceived += (s, e) => { if (e.TryGetWebMessageAsString() == "exit") Application.Exit(); };
            c.Navigate("https://flipclock.local/index.html" + (saver ? "?saver=1" : ""));
        }
        catch (Exception ex)
        {
            if (!saver)
                MessageBox.Show("Flip Clock could not start its display engine (Microsoft Edge WebView2).\nIf the runtime is missing, get it from: https://go.microsoft.com/fwlink/p/?LinkId=2124703\n\n" + ex.GetType().Name + ": " + ex.Message + "\n\n" + (ex.StackTrace ?? "").Substring(0, Math.Min(600, (ex.StackTrace ?? "").Length)), "Flip Clock");
            Application.Exit();
        }
    }
}
