using System;
using System.Collections.Generic;
using System.IO;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Model.Drawing;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Emby.Plugins.Discover
{
    public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages, IHasThumbImage
    {
        private readonly IApplicationPaths _paths;
        private readonly IXmlSerializer _xmlSerializer;
        private readonly IServerConfigurationManager _serverConfigurationManager;
        private readonly object _configurationGate = new object();
        private PluginConfiguration _savedConfiguration;
        private long _configurationFileTicks;
        private long _configurationFileLength;

        public static Plugin Instance { get; private set; }

        /// <summary>Versie van de plugin als tekst, voor cache-busting van de webclient-lader.</summary>
        public static string VersionString
        {
            get
            {
                try { return typeof(Plugin).Assembly.GetName().Version.ToString(); }
                catch { return "1.4.2.23"; }
            }
        }

        public Plugin(
            IApplicationPaths applicationPaths,
            IXmlSerializer xmlSerializer,
            IServerConfigurationManager serverConfigurationManager)
            : base(applicationPaths, xmlSerializer)
        {
            _paths = applicationPaths;
            _xmlSerializer = xmlSerializer;
            _serverConfigurationManager = serverConfigurationManager;
            Instance = this;
        }

        /// <summary>
        /// Map waarin een gebruiker eigen taalbestanden kan zetten (es.json, pt-br.json, ...). Die
        /// overschrijven de meegeleverde teksten en kunnen ook een nieuwe taal toevoegen, zonder build.
        /// De map wordt niet aangemaakt; hij hoeft er alleen te zijn als iemand hem gebruikt.
        /// </summary>
        public string LanguageFolder
        {
            get
            {
                try { return Path.Combine(_paths.DataPath, "discover-languages"); }
                catch { return null; }
            }
        }

        /// <summary>Path of the ffmpeg that Emby itself uses (Settings > Transcoding), when one is set. Read without a compile-time reference.</summary>
        public string EmbyEncoderPath
        {
            get
            {
                try
                {
                    var cfg = _serverConfigurationManager.GetConfiguration("encoding");
                    var pi = cfg == null ? null : cfg.GetType().GetProperty("EncoderAppPath");
                    return pi == null ? null : pi.GetValue(cfg, null) as string;
                }
                catch { return null; }
            }
        }

        public string ServerUiCulture => _serverConfigurationManager.Configuration.UICulture;

        /// <summary>Emby's datamap (blijft bewaard bij updates en in Docker), voor de lijst met aanvragen per gebruiker.</summary>
        public string DataPath => _paths.DataPath;

        public static PluginConfiguration GetCurrentConfiguration()
        {
            var plugin = Instance;
            if (plugin == null) throw new InvalidOperationException(DiscoverLanguage.T("err.plugin_config_missing"));
            return plugin.ReadCurrentConfiguration().Copy();
        }

        private PluginConfiguration ReadCurrentConfiguration()
        {
            try
            {
                if (File.Exists(ConfigurationFilePath))
                {
                    var file = new FileInfo(ConfigurationFilePath);
                    lock (_configurationGate)
                    {
                        if (_savedConfiguration != null &&
                            _configurationFileTicks == file.LastWriteTimeUtc.Ticks &&
                            _configurationFileLength == file.Length)
                        {
                            return _savedConfiguration;
                        }

                        var saved = _xmlSerializer.DeserializeFromFile(typeof(PluginConfiguration), ConfigurationFilePath)
                            as PluginConfiguration;
                        if (saved != null)
                        {
                            _savedConfiguration = saved;
                            _configurationFileTicks = file.LastWriteTimeUtc.Ticks;
                            _configurationFileLength = file.Length;
                            return saved;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.plugin.fout_opgeslagen_plugininstellingen_laden", ex.Message);
            }

            return Configuration;
        }

        public static event EventHandler ConfigurationSaved;

        public override void UpdateConfiguration(BasePluginConfiguration configuration)
        {
            base.UpdateConfiguration(configuration);
            try { ConfigurationSaved?.Invoke(this, EventArgs.Empty); } catch { }
        }

        public override string Name => "Discover";

        public override string Description =>
            "Discover movies and series (TMDB) in Emby and request them through Radarr and Sonarr, or through Seerr.";

        // Emby stores plugin settings by this ID. Never change it between DLL versions.
        public override Guid Id => new Guid("7b0f3a52-4c1e-4a7b-9d2e-5f6c8a1b3d90");

        // Logo van de plugin (Dashboard > Plugins). Zelfde plaatje als het kanaal.
        public Stream GetThumbImage()
        {
            return GetType().Assembly.GetManifestResourceStream(
                GetType().Namespace + ".Resources.discover.png");
        }

        public ImageFormat ThumbImageFormat => ImageFormat.Png;

        public IEnumerable<PluginPageInfo> GetPages()
        {
            return new[]
            {
                new PluginPageInfo
                {
                    Name = "discoverconfig1124",
                    EmbeddedResourcePath = GetType().Namespace + ".Configuration.configPage.html",
                    EnableInMainMenu = true,
                    IsMainConfigPage = true
                },
                new PluginPageInfo
                {
                    Name = "discoverui1159",
                    DisplayName = "Discover",
                    EmbeddedResourcePath = GetType().Namespace + ".Configuration.discoverPage.html",
                    EnableInMainMenu = true,
                    EnableInUserMenu = true,
                    MenuIcon = "explore"
                },
                new PluginPageInfo
                {
                    Name = "discoveruijs1474",
                    EmbeddedResourcePath = GetType().Namespace + ".Configuration.discoverPage.js"
                },
                new PluginPageInfo
                {
                    Name = "discoverbuttonjs1444",
                    EmbeddedResourcePath = GetType().Namespace + ".Resources.discover-request-button.js"
                },
                new PluginPageInfo
                {
                    Name = "discoverstatus1081",
                    EmbeddedResourcePath = GetType().Namespace + ".Configuration.statusPage.html"
                },
                new PluginPageInfo
                {
                    Name = "discoverstatusjs1109",
                    EmbeddedResourcePath = GetType().Namespace + ".Configuration.statusPage.js"
                },
                new PluginPageInfo
                {
                    Name = "discoverconfigjs1406",
                    EmbeddedResourcePath = GetType().Namespace + ".Configuration.configPage.js"
                }
            };
        }

        /// <summary>Eerste map (data, cache, temp) waarin Emby een submap mag aanmaken en schrijven.</summary>
        internal string WorkDir(string sub)
        {
            var dirs = new List<string>();
            try { dirs.Add(_paths.DataPath); } catch { }
            try { dirs.Add(_paths.CachePath); } catch { }
            try { dirs.Add(_paths.TempDirectory); } catch { }
            try { dirs.Add(Path.GetTempPath()); } catch { }

            Exception last = null;
            foreach (var dir in dirs)
            {
                if (string.IsNullOrWhiteSpace(dir)) continue;
                try
                {
                    var target = Path.Combine(dir, sub);
                    Directory.CreateDirectory(target);
                    var probe = Path.Combine(target, ".w" + Guid.NewGuid().ToString("N"));
                    File.WriteAllText(probe, "x");
                    File.Delete(probe);
                    return target;
                }
                catch (Exception ex)
                {
                    last = ex;
                    DiscoverDiagnostics.Add("log.plugin.map_niet_beschrijfbaar", dir, ex.Message);
                }
            }
            throw new InvalidOperationException(DiscoverLanguage.T("err.card_folder", (last == null ? DiscoverLanguage.T("err.no_folder") : last.Message)));
        }

        /// <summary>
        /// Schrijft de bevestigingsclip naar schijf (eenmalig) en geeft het pad terug.
        /// Probeert meerdere mappen, want niet elke Emby-installatie (Docker, Linux-gebruiker,
        /// Windows-service) mag overal schrijven. Elke mislukte poging staat op de statuspagina.
        /// </summary>
        private static string ClipResourceName()
        {
            var lang = DiscoverLanguage.IsDutch ? "nl" : DiscoverLanguage.IsGerman ? "de" : DiscoverLanguage.IsNorwegian ? "nb" : "en";
            return "request-ok-" + lang + ".mp4";
        }

        public string EnsureClip()
        {
            var dirs = new List<string>();
            try { dirs.Add(_paths.DataPath); } catch { }
            try { dirs.Add(_paths.CachePath); } catch { }
            try { dirs.Add(_paths.TempDirectory); } catch { }
            try { dirs.Add(Path.GetTempPath()); } catch { }

            Exception last = null;
            foreach (var dir in dirs)
            {
                if (string.IsNullOrWhiteSpace(dir)) continue;
                try
                {
                    Directory.CreateDirectory(dir);
                    // Eén bevestigingsclip per taal (nl, en, de, nb), in de taal van de plugin.
                    var res = GetType().Namespace + ".Resources." + ClipResourceName();
                    var target = Path.Combine(dir, "discover-" + ClipResourceName());
                    long embeddedLen = -1;
                    try
                    {
                        using (var probe = GetType().Assembly.GetManifestResourceStream(res))
                            if (probe != null) embeddedLen = probe.Length;
                    }
                    catch { }
                    // Ook vervangen als de ingebouwde clip een andere grootte heeft (nieuwe versie van de plugin).
                    if (!File.Exists(target) || new FileInfo(target).Length == 0 ||
                        (embeddedLen > 0 && new FileInfo(target).Length != embeddedLen))
                    {
                        var tmp = target + "." + Guid.NewGuid().ToString("N") + ".tmp";
                        using (var src = GetType().Assembly.GetManifestResourceStream(res))
                        {
                            if (src == null) throw new InvalidOperationException(DiscoverLanguage.T("err.clip_missing"));
                            using (var dst = File.Create(tmp)) { src.CopyTo(dst); }
                        }
                        if (File.Exists(target)) File.Delete(target);
                        File.Move(tmp, target);
                    }
                    DiscoverDiagnostics.ClipPath = target;
                    return target;
                }
                catch (Exception ex)
                {
                    last = ex;
                    DiscoverDiagnostics.Add("log.plugin.clip_schrijven_mislukt_in", dir, ex.Message);
                }
            }
            throw new InvalidOperationException(
                DiscoverLanguage.T("err.clip_nowhere", (last == null ? DiscoverLanguage.T("err.no_folder") : last.Message)));
        }
    }
}
