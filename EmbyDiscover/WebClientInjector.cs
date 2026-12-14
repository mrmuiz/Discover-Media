using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Logging;

namespace Emby.Plugins.Discover
{
    /// <summary>
    /// Zet de lader in de index.html van de Emby-webclient, zodat een tik op de tegel/menu-ingang
    /// "Discover Media" meteen de Discover-pagina opent en de Aanvragen-knop overal werkt. Wordt bij elke start
    /// opnieuw toegepast (Emby-updates overschrijven de webclient). De lader blijft altijd staan; de instelling
    /// "tegel opent Discover" wordt tijdens het draaien uit de server gelezen (/Discover/LoaderConfig).
    ///
    /// Alles is defensief: lukt het niet (map niet gevonden, geen schrijfrechten), dan logt het dat en blijft de
    /// rest van de plugin gewoon werken. De instelling staat standaard AAN.
    /// </summary>
    public class WebClientInjector : IServerEntryPoint
    {
        private const string LoaderFile = "discover-web-loader.js";
        private const string StartMark = "<!--discover-loader-start-->";
        private const string EndMark = "<!--discover-loader-end-->";

        // Restant van 1.3.6.0 (webOS app-modus, verwijderd): wordt bij elke start opgeruimd.
        private const string NsStart = "<!--discover-ns-start-->";
        private const string NsEnd = "<!--discover-ns-end-->";

        private readonly ILogger _logger;

        public WebClientInjector(ILogManager logManager)
        {
            _logger = logManager.GetLogger("Discover");
        }

        private System.Threading.Timer _timer;
        private bool? _lastApplied;

        public void Run()
        {
            Reapply();
            // Apply again whenever settings are saved, so switching the loader on/off takes effect right away (no restart).
            try { Plugin.ConfigurationSaved += OnConfigurationChanged; } catch { }
            // Safety net in case Emby saves the settings without going through UpdateConfiguration.
            _timer = new System.Threading.Timer(_ => CheckForChange(), null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));
        }

        private void OnConfigurationChanged(object sender, EventArgs e) { Reapply(); }

        private void CheckForChange()
        {
            try
            {
                var on = Plugin.GetCurrentConfiguration().InjectWebClientLoader;
                if (_lastApplied.HasValue && _lastApplied.Value != on) Reapply();
            }
            catch { }
        }

        private void Reapply()
        {
            try { Apply(); }
            catch (Exception ex)
            {
                DiscoverDiagnostics.WebInject = DiscoverLanguage.T("web.error") + ex.Message;
                DiscoverDiagnostics.WebInjectState = "error";
                try { _logger.Error("Discover: applying the web client loader failed: {0}", ex.Message); } catch { }
            }
        }

        public void Dispose() { try { Plugin.ConfigurationSaved -= OnConfigurationChanged; } catch { } if (_timer != null) _timer.Dispose(); }

        // Apply kan tegelijk vanuit de configuratie-gebeurtenis en de timer worden aangeroepen; één tegelijk.
        private readonly object _applyGate = new object();

        private void Apply()
        {
            lock (_applyGate) { ApplyLocked(); }
        }

        private void ApplyLocked()
        {
            bool loaderOn = false;
            string configuredPath = "";
            try
            {
                var cfg = Plugin.GetCurrentConfiguration();
                if (!cfg.LoaderDefaultApplied)
                {
                    bool oldLoader = cfg.InjectWebClientLoader;
                    cfg.LoaderDefaultApplied = true;
                    cfg.InjectWebClientLoader = true;
                    // Niet opgeslagen? Dan ook in het geheugen terugzetten, anders wijken beide van elkaar af.
                    try { Plugin.Instance.UpdateConfiguration(cfg); }
                    catch { cfg.LoaderDefaultApplied = false; cfg.InjectWebClientLoader = oldLoader; }
                }
                loaderOn = cfg.InjectWebClientLoader;
                _lastApplied = loaderOn;
                configuredPath = cfg.DashboardUiPath ?? "";
            }
            catch { }

            string indexPath = FindIndexHtml(configuredPath);
            if (indexPath == null)
            {
                DiscoverDiagnostics.WebInject = DiscoverLanguage.T("web.web_client_not_found_enter_the_web_client");
                DiscoverDiagnostics.WebInjectState = "notfound";
                return;
            }

            // The loader always stays injected: it reads the "tile opens Discover" switch from the server at runtime
            // (/Discover/LoaderConfig), so toggling takes effect at once without a restart or a changed index.html.
            string loaderState;
            DiscoverDiagnostics.WebInject = ApplyLoader(indexPath, out loaderState) +
                (loaderOn ? DiscoverLanguage.T("web.tile_discover_on") : DiscoverLanguage.T("web.tile_discover_off"));
            DiscoverDiagnostics.WebInjectState = loaderState;
            string ns = RemoveNativeShell(indexPath);
            try { _logger.Info("Discover: webclient-lader {0}; oude app-modus-shim {1}", DiscoverDiagnostics.WebInject, ns); } catch { }
        }

        // Lader (tegel -> Discover + knop globaal): een extern <script> voor </body>.
        private string ApplyLoader(string indexPath, out string state)
        {
            state = "error";
            string dir = Path.GetDirectoryName(indexPath);
            string loaderPath = Path.Combine(dir, LoaderFile);
            try
            {
                using (var src = GetType().Assembly.GetManifestResourceStream(GetType().Namespace + ".Resources." + LoaderFile))
                {
                    if (src == null) { return DiscoverLanguage.T("web.error_loader_missing_in_the_dll"); }
                    var tmp = loaderPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                    try
                    {
                        using (var dst = File.Create(tmp)) { src.CopyTo(dst); }
                        if (File.Exists(loaderPath)) File.Delete(loaderPath);
                        File.Move(tmp, loaderPath);
                    }
                    catch { try { if (File.Exists(tmp)) File.Delete(tmp); } catch { } throw; }
                }
                bool added = AddToIndex(indexPath);
                state = added ? "on" : "already";
                return (added ? DiscoverLanguage.T("web.active_in") : DiscoverLanguage.T("web.already_active_in")) + indexPath;
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
            {
                state = "readonly";
                return DiscoverLanguage.T("web.read_only_web_client_folder") + dir + DiscoverLanguage.T("web.is_not_writable") + ex.Message + DiscoverLanguage.T("web.loader_not_placed") +
                    DiscoverLanguage.T("web.the_discover_page_and_buttons_still_work");
            }
            catch (Exception ex) { return DiscoverLanguage.T("web.error") + ex.Message; }
        }

        // De webOS app-modus (NativeShell-shim, 1.3.6.0) is geschrapt. Stond die nog in de index.html,
        // dan halen we hem hier weg, zodat er na de update niets van achterblijft.
        private string RemoveNativeShell(string indexPath)
        {
            try
            {
                bool bom;
                string html = ReadText(indexPath, out bom);
                string cleaned = StripBlock(html, NsStart, NsEnd);
                if (cleaned == html) { return DiscoverLanguage.T("web.not_present"); }
                WriteText(indexPath, cleaned, bom);
                return DiscoverLanguage.T("web.removed_from") + indexPath;
            }
            catch (Exception ex) { return DiscoverLanguage.T("web.error") + ex.Message; }
        }

        private string StripBlock(string html, string start, string end)
        {
            int a = html.IndexOf(start, StringComparison.Ordinal);
            int b = html.IndexOf(end, StringComparison.Ordinal);
            if (a >= 0 && b > a)
            {
                int e = b + end.Length;
                string before = html.Substring(0, a).TrimEnd('\r', '\n', ' ', '\t');
                return before + html.Substring(e);
            }
            return html;
        }

        private string FindIndexHtml(string configuredPath)
        {
            foreach (var dir in CandidateDirs(configuredPath))
            {
                if (string.IsNullOrWhiteSpace(dir)) continue;
                try
                {
                    var p = Path.Combine(dir, "index.html");
                    if (File.Exists(p)) return p;
                }
                catch { }
            }
            return null;
        }

        private IEnumerable<string> CandidateDirs(string configuredPath)
        {
            var list = new List<string>();
            if (!string.IsNullOrWhiteSpace(configuredPath))
            {
                list.Add(configuredPath);
                // als het pad direct naar index.html wijst, ook de map proberen
                try { if (configuredPath.EndsWith("index.html", StringComparison.OrdinalIgnoreCase)) list.Add(Path.GetDirectoryName(configuredPath)); } catch { }
            }
            string baseDir = null;
            try { baseDir = AppContext.BaseDirectory; } catch { }
            if (string.IsNullOrWhiteSpace(baseDir))
            {
                try { baseDir = AppDomain.CurrentDomain.BaseDirectory; } catch { }
            }
            if (!string.IsNullOrWhiteSpace(baseDir))
            {
                string[] subs = { "dashboard-ui", "system/dashboard-ui", "../dashboard-ui", "web", "../web" };
                foreach (var s in subs)
                {
                    try { list.Add(Path.GetFullPath(Path.Combine(baseDir, s.Replace('/', Path.DirectorySeparatorChar)))); } catch { }
                }
            }
            return list;
        }

        private string ReadText(string path, out bool bom)
        {
            var bytes = File.ReadAllBytes(path);
            bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
            int start = bom ? 3 : 0;
            return Encoding.UTF8.GetString(bytes, start, bytes.Length - start);
        }

        /// <summary>
        /// Schrijft de index.html van de webclient. Dit is het enige bestand buiten de plugin dat we aanraken, en
        /// als het misgaat ziet iedere gebruiker een lege webclient. Daarom:
        ///   1. eenmalig een back-up ernaast (index.html.discover-bak), zodat er altijd iets is om terug te zetten;
        ///   2. File.Replace in plaats van verwijderen-en-verplaatsen, zodat het bestand nooit even weg is;
        ///   3. mislukt Replace (ander bestandssysteem, Docker-mount), dan pas verplaatsen, en bij een fout
        ///      halverwege de back-up terugzetten.
        /// </summary>
        private void WriteText(string path, string text, bool bom)
        {
            var body = Encoding.UTF8.GetBytes(text);
            var tmp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            var backup = path + ".discover-bak";
            try
            {
                using (var fs = File.Create(tmp))
                {
                    if (bom) fs.Write(new byte[] { 0xEF, 0xBB, 0xBF }, 0, 3);
                    fs.Write(body, 0, body.Length);
                }

                if (!File.Exists(path)) { File.Move(tmp, path); return; }

                // Eenmalig de originele index.html bewaren (alleen de eerste keer: later staat de lader er al in).
                try { if (!File.Exists(backup)) { File.Copy(path, backup); } }
                catch (Exception ex) { DiscoverDiagnostics.Add("log.web.backup_mislukt", backup, ex.Message); }

                try
                {
                    File.Replace(tmp, path, null);
                    return;
                }
                catch (Exception ex)
                {
                    DiscoverDiagnostics.Add("log.web.replace_mislukt_verplaatsen", ex.Message);
                }

                // Terugval: verwijderen en verplaatsen. Gaat het verplaatsen mis, dan de back-up terugzetten,
                // zodat de webclient niet zonder index.html achterblijft.
                File.Delete(path);
                try { File.Move(tmp, path); }
                catch
                {
                    try { if (!File.Exists(path) && File.Exists(backup)) { File.Copy(backup, path); } } catch { }
                    throw;
                }
            }
            catch { try { if (File.Exists(tmp)) File.Delete(tmp); } catch { } throw; }
        }

        private string StripExisting(string html)
        {
            int a = html.IndexOf(StartMark, StringComparison.Ordinal);
            int b = html.IndexOf(EndMark, StringComparison.Ordinal);
            if (a >= 0 && b > a)
            {
                int end = b + EndMark.Length;
                // ook een eventuele voorafgaande witregel opruimen
                string before = html.Substring(0, a).TrimEnd('\r', '\n', ' ', '\t');
                string after = html.Substring(end);
                return before + after;
            }
            return html;
        }

        private string LoaderStamp()
        {
            try
            {
                using (var src = GetType().Assembly.GetManifestResourceStream(GetType().Namespace + ".Resources." + LoaderFile))
                {
                    if (src != null)
                        using (var sha = System.Security.Cryptography.SHA256.Create())
                            return BitConverter.ToString(sha.ComputeHash(src)).Replace("-", "").Substring(0, 12).ToLowerInvariant();
                }
            }
            catch { }
            return DateTime.UtcNow.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        private bool AddToIndex(string indexPath)
        {
            bool bom;
            string html = ReadText(indexPath, out bom);
            string cleaned = StripExisting(html);
            // De stempel verandert mee met de inhoud van de loader: een andere loader krijgt een nieuwe URL,
            // dus browsers laden hem opnieuw. Zelfde inhoud = zelfde blok = geen onnodige herschrijving van index.html.
            string prefix = LoaderFile + "?v=" + Plugin.VersionString + ".";
            string stamp = LoaderStamp();
            string block = "\n" + StartMark +
                "<script src=\"" + prefix + stamp + "\" defer></script>" +
                EndMark + "\n";

            int bodyClose = cleaned.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
            string result;
            if (bodyClose >= 0) { result = cleaned.Substring(0, bodyClose) + block + cleaned.Substring(bodyClose); }
            else { result = cleaned + block; }

            if (result == html) return false;      // was al correct aanwezig
            WriteText(indexPath, result, bom);
            return true;
        }

    }
}
