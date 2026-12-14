namespace DebugToVS;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası. Exe'nin üzerine bir Debug klasörü sürüklenirse (veya komut satırından yol verilirse)
    /// o klasör açılışta yüklenir.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(args));
    }
}
