using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediaBrowser.Controller.Net;
using MediaBrowser.Model.Logging;
using MediaBrowser.Model.Serialization;
using MediaBrowser.Model.Services;

namespace Emby.Plugins.Discover
{
    [Route("/Discover/Home", "GET", Summary = "Rows for the Discover page")]
    [Authenticated]
    public class DiscoverHomeRequest : IReturn<DiscoverHomeResponse>
    {
        /// <summary>Taal van de Emby-app van de kijker; telt alleen als de plugin op Automatisch staat.</summary>
        public string Lang { get; set; }
    }

    [Route("/Discover/List", "GET", Summary = "Next page of a row")]
    [Authenticated]
    public class DiscoverListRequest : IReturn<DiscoverRow>
    {
        public string Key { get; set; }
        public int Page { get; set; }
        /// <summary>Genre-id voor rijen van één soort (populair/aankomend): TMDB-genre-id (0 = alle).</summary>
        public int Genre { get; set; }
        /// <summary>Trending (film + serie): genre-id per soort, want TMDB heeft aparte id's (0 = alle).</summary>
        public int GenreMovie { get; set; }
        public int GenreTv { get; set; }
        /// <summary>Alleen Populaire films/series: "popular" (standaard), "new" (nieuwste) of "top" (best beoordeeld).</summary>
        public string Sort { get; set; }
        /// <summary>Jaarfilter (0 = alle): popular/upcoming-rijen. Aankomend: exact dat jaar; populair: dat jaar en nieuwer.</summary>
        public int Year { get; set; }
    }

    [Route("/Discover/Search", "GET", Summary = "Search movies and series")]
    [Authenticated]
    public class DiscoverSearchRequest : IReturn<DiscoverRow>
    {
        public string Query { get; set; }
    }

    [Route("/Discover/RequestItem", "POST", Summary = "Request a movie or series")]
    [Authenticated]
    public class DiscoverRequestItem : IReturn<DiscoverRequestResult>
    {
        /// <summary>"movie" of "tv"</summary>
        public string Type { get; set; }
        public int TmdbId { get; set; }
        /// <summary>Optioneel: seizoensnummers om te monitoren (alleen series). Leeg/null = alle seizoenen.</summary>
        public int[] Seasons { get; set; }
        /// <summary>Alleen in de Seerr-modus met een 4K-server: aanvraag voor de 4K-versie.</summary>
        public bool Is4k { get; set; }
        /// <summary>Films via Radarr, alleen voor beheerders: announced / inCinemas / released (leeg = instelling).</summary>
        public string MinimumAvailability { get; set; }
    }

    [Route("/Discover/RemoveItem", "POST", Summary = "Remove a movie or series from Radarr/Sonarr (administrators and users with Emby delete rights)")]
    [Authenticated]
    public class DiscoverRemoveItem : IReturn<DiscoverRequestResult>
    {
        /// <summary>"movie" of "tv"</summary>
        public string Type { get; set; }
        public int TmdbId { get; set; }
        /// <summary>true = ook de bestanden op schijf verwijderen.</summary>
        public bool DeleteFiles { get; set; }
    }

    [Route("/Discover/Resolve", "GET", Summary = "Find the TMDB item and status for an Emby channel item (for the Request button)")]
    [Authenticated]
    public class DiscoverResolveRequest : IReturn<DiscoverResolveResult>
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public string Overview { get; set; }
        /// <summary>Optioneel: TMDB-id uit de metadata van het item (Trailers-kanaal). Alleen voor films.</summary>
        public int TmdbId { get; set; }
        /// <summary>
        /// Optioneel: "tv" of "movie" als de browser het al zeker weet (van het id dat het kanaal uitdeelde).
        /// Zonder deze hint wordt eerst een film geprobeerd, en dat levert bij een serie de verkeerde titel op:
        /// TMDB-id's van films en series overlappen.
        /// </summary>
        public string Type { get; set; }
    }

    [Route("/Discover/Info", "GET", Summary = "Info text (release date, status, seasons, network/studio, genres) for the popup")]
    [Authenticated]
    public class DiscoverInfoRequest : IReturn<DiscoverInfoResult>
    {
        /// <summary>"movie" of "tv"</summary>
        public string Type { get; set; }
        public int TmdbId { get; set; }
    }

    public class DiscoverInfoResult
    {
        public List<string> Lines { get; set; } = new List<string>();
        /// <summary>Belangrijkste cast (max. 15) met foto, voor de ronde fotootjes in de popup.</summary>
        public List<DiscoverPersonDto> Cast { get; set; } = new List<DiscoverPersonDto>();
        /// <summary>Titellogo (volledige url) voor de kop van de popup; null = titel als tekst.</summary>
        public string Logo { get; set; }
        /// <summary>Instelling "Titellogo in de popup": dan mag de browser ook het logo uit de eigen Emby-bibliotheek gebruiken.</summary>
        public bool TitleLogo { get; set; }
        /// <summary>Infoblok als tabel (webclient); de tv-pagina gebruikt Lines.</summary>
        public string Tagline { get; set; }
        public List<DiscoverInfoRow> Rows { get; set; } = new List<DiscoverInfoRow>();
        public List<DiscoverInfoLink> Links { get; set; } = new List<DiscoverInfoLink>();
    }

    [Route("/Discover/TrailerKey", "GET", Summary = "YouTube key of the trailer of a movie or series")]
    [Authenticated]
    public class DiscoverTrailerKeyRequest : IReturn<DiscoverTrailerKeyResult>
    {
        /// <summary>"movie" of "tv"</summary>
        public string Type { get; set; }
        public int TmdbId { get; set; }
    }

    public class DiscoverTrailerKeyResult
    {
        public string Key { get; set; }
    }

    [Route("/Discover/Title", "GET", Summary = "A single movie or series (for a direct link to the popup)")]
    [Authenticated]
    public class DiscoverTitleRequest : IReturn<DiscoverTitleResult>
    {
        /// <summary>"movie" of "tv"</summary>
        public string Type { get; set; }
        public int TmdbId { get; set; }
    }

    public class DiscoverTitleResult
    {
        public bool Found { get; set; }
        public DiscoverItemDto Item { get; set; }
    }

    [Route("/Discover/SeriesCard", "GET", Summary = "Series data for the season detail card")]
    [Authenticated]
    public class DiscoverSeriesCardRequest : IReturn<DiscoverSeriesCardResult>
    {
        public int TmdbId { get; set; }
        /// <summary>Optioneel: seizoensnummer voor de seizoensgegevens.</summary>
        public int Season { get; set; }
    }

    public class DiscoverSeriesCardResult
    {
        public string Status { get; set; }
        public string FirstAirDate { get; set; }
        public string OriginalLanguage { get; set; }
        public string ProductionCountry { get; set; }
        public string Network { get; set; }
        public int TmdbRating { get; set; }
        public List<string> StreamingOn { get; set; } = new List<string>();
        public string SeasonName { get; set; }
        public string SeasonAirDate { get; set; }
        public string SeasonLastAirDate { get; set; }
        public int SeasonEpisodes { get; set; }
        public string SeasonOverview { get; set; }
        public int SeasonRating { get; set; }
    }

    public class DiscoverSeasonInfo
    {
        public int Number { get; set; }
        public string Name { get; set; }
        public int EpisodeCount { get; set; }
        /// <summary>Aangekondigd, nog niet begonnen (of nog zonder datum).</summary>
        public bool Upcoming { get; set; }
        /// <summary>Startdatum (yyyy-MM-dd) als TMDB die heeft.</summary>
        public string AirDate { get; set; }
    }

    public class DiscoverResolveResult
    {
        public bool Found { get; set; }
        /// <summary>"movie" of "tv"</summary>
        public string Type { get; set; }
        public int TmdbId { get; set; }
        public string Title { get; set; }
        /// <summary>Grote achtergrondafbeelding (TMDB) voor de detailpagina.</summary>
        public string Backdrop { get; set; }
        /// <summary>0 = niet aangevraagd, 1 = aangevraagd, 2 = beschikbaar</summary>
        public int Status { get; set; }
        /// <summary>Seizoenen van de serie (alleen Type=tv), specials (0) uitgesloten tenzij er afleveringen zijn.</summary>
        public List<DiscoverSeasonInfo> Seasons { get; set; }
    }

    [Route("/Discover/Status", "GET", Summary = "Status and recent channel activity")]
    [Authenticated]
    public class DiscoverStatusRequest : IReturn<DiscoverStatusResponse>
    {
        /// <summary>Taal van de Emby-app van de kijker; telt alleen als de plugin op Automatisch staat.</summary>
        public string Lang { get; set; }
        /// <summary>Voor de instellingenpagina: laat de meegestuurde taal altijd gelden, om een taal voor te kunnen vertonen.</summary>
        public bool Force { get; set; }
    }

    public class DiscoverStatusResponse
    {
        public string PluginVersion { get; set; }
        /// <summary>Alle teksten van de schermen, op sleutel, in de taal van de kijker.</summary>
        public Dictionary<string, string> Strings { get; set; }
        /// <summary>De talen die er zijn, voor de keuzelijst in de instellingen.</summary>
        public List<DiscoverLanguageInfo> Languages { get; set; }
        public bool PluginLanguageAuto { get; set; }
        public bool TmdbKeySet { get; set; }
        public bool ShowDiagnostics { get; set; }
        public bool ShowTrailerTile { get; set; }
        public string PluginLanguage { get; set; }
        public string TmdbLanguage { get; set; }
        public bool RadarrSet { get; set; }
        public bool SonarrSet { get; set; }
        /// <summary>"Seerr" in de Seerr-modus, anders leeg (rechtstreeks naar Radarr/Sonarr).</summary>
        public string RequestService { get; set; }
        /// <summary>Seerr heeft een 4K-server voor films / series: dan toont de popup "4K aanvragen".</summary>
        public bool Seerr4kMovie { get; set; }
        public bool Seerr4kTv { get; set; }
        /// <summary>Radarr minimum availability (setting), the default of the admin choice in the popup.</summary>
        public string RadarrMinimumAvailability { get; set; }
        /// <summary>Weergave: jaar / TMDB-score onder de posters, themakleur, OMDb-scores in de popup.</summary>
        public bool PosterShowYear { get; set; } = true;
        /// <summary>Grote achtergrondfoto op de Discover-pagina.</summary>
        public bool PageBackdrops { get; set; } = true;
        public bool ShowSpecials { get; set; } = true;
        public bool PosterShowScore { get; set; } = true;
        public string PosterScoreSource { get; set; }
        public string AccentColor { get; set; }
        public bool OmdbRatings { get; set; }
        public string LoadedAt { get; set; }
        public int ChannelCalls { get; set; }
        public int Requests { get; set; }
        public int RequestErrors { get; set; }
        public string ClipPath { get; set; }
        public string ClipError { get; set; }
        public string ButtonScript { get; set; }
        public string WebInject { get; set; }
        /// <summary>Hetzelfde als vaste code ("on", "already", "readonly", "notfound", "error", "removed", "off").</summary>
        public string WebInjectState { get; set; }
        public string ScriptBuild { get; set; }
        public string DllBuilt { get; set; }
        public List<string> Events { get; set; } = new List<string>();
    }

    public class DiscoverItemDto
    {
        public int TmdbId { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string Poster { get; set; }
        public string Backdrop { get; set; }
        public double Rating { get; set; }
        /// <summary>Oorspronkelijke taal (ISO 639-1), voor het taalfilter.</summary>
        public string Lang { get; set; }
        public string Overview { get; set; }
        /// <summary>0 = niet aangevraagd, 1 = aangevraagd, 2 = beschikbaar</summary>
        public int Status { get; set; }
    }

    public class DiscoverTileDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        /// <summary>Logo-URL (studio/netwerk), anders leeg.</summary>
        public string Image { get; set; }
        /// <summary>Andere logo-versies (studio/netwerk); de pagina kiest de versie die op een donkere tegel het best zichtbaar is.</summary>
        public List<string> Images { get; set; }
        public string Color { get; set; }
        /// <summary>Genre: achtergrondfoto in de genrekleur (duotone, zoals Seerr), anders leeg.</summary>
        public string Backdrop { get; set; }
    }

    [Route("/Discover/Browse", "GET", Summary = "Movies/series by genre, studio or network")]
    [Authenticated]
    public class DiscoverBrowseRequest : IReturn<DiscoverRow>
    {
        /// <summary>genre_movie, genre_tv, studio of network</summary>
        public string Kind { get; set; }
        public int Id { get; set; }
        public int Page { get; set; }
        /// <summary>Jaarfilter (0 = alle): alleen titels van dit jaar en nieuwer.</summary>
        public int Year { get; set; }
        /// <summary>Studio/streamingdienst: "movie", "tv" of leeg/"all" (beide).</summary>
        public string Media { get; set; }
        /// <summary>Genrefilter (0 = alle). Film en serie apart, want TMDB heeft aparte genre-id's;
        /// een bron waarvan de id 0 is (dat genre bestaat niet voor die soort) valt weg.</summary>
        public int GenreMovie { get; set; }
        public int GenreTv { get; set; }
    }

    public class DiscoverRow
    {
        public string Key { get; set; }
        public string Title { get; set; }
        /// <summary>posters of tiles</summary>
        public string Kind { get; set; } = "posters";
        public string TileKind { get; set; }
        public List<DiscoverTileDto> Tiles { get; set; } = new List<DiscoverTileDto>();
        /// <summary>Eerstvolgende TMDB-pagina die /Discover/List kan ophalen.</summary>
        public int NextPage { get; set; }
        /// <summary>True bij een tijdelijke fout (bv. TMDB-limiet): de client probeert dezelfde pagina later opnieuw.</summary>
        public bool Error { get; set; }
        public List<DiscoverItemDto> Items { get; set; } = new List<DiscoverItemDto>();
        /// <summary>Alleen bij zoeken: acteurs en regisseurs.</summary>
        public List<DiscoverPersonDto> People { get; set; } = new List<DiscoverPersonDto>();
    }

    public class DiscoverPersonDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Photo { get; set; }
        /// <summary>"Acting", "Directing", ...</summary>
        public string Department { get; set; }
        /// <summary>Rol (personage), alleen bij de cast in de popup.</summary>
        public string Character { get; set; }
    }

    public class DiscoverLanguageInfo
    {
        public string Code { get; set; }
        public string Culture { get; set; }
        /// <summary>Naam van de taal in die taal zelf.</summary>
        public string Name { get; set; }
    }

    public class DiscoverHomeResponse
    {
        /// <summary>Alle teksten van de schermen, op sleutel, in de taal van de kijker.</summary>
        public Dictionary<string, string> Strings { get; set; }
        public string Language { get; set; }
        public bool LanguageAuto { get; set; }
        public string Message { get; set; }
        public List<DiscoverRow> Rows { get; set; } = new List<DiscoverRow>();
    }

    [Route("/Discover/Cache", "GET", Summary = "Size of the stored card clips and tile images (administrators only)")]
    [Authenticated(Roles = "Admin")]
    public class DiscoverCacheRequest : IReturn<DiscoverCacheResult> { }

    [Route("/Discover/Cache/Clean", "POST", Summary = "Clean up card clips and tile images (administrators only)")]
    [Authenticated(Roles = "Admin")]
    public class DiscoverCacheCleanRequest : IReturn<DiscoverCacheResult>
    {
        /// <summary>true = alles verwijderen; false = alleen wat volgens de instellingen te oud of te veel is.</summary>
        public bool All { get; set; }
    }

    public class DiscoverCacheResult
    {
        public int CardFiles { get; set; }
        public long CardBytes { get; set; }
        public int TileFiles { get; set; }
        public long TileBytes { get; set; }
        public string Message { get; set; }
    }

    public class DiscoverRequestResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int Status { get; set; }
    }

    public class DiscoverApiService : IService, IRequiresRequest
    {
        private class RowDef
        {
            public string Key; public string Path; public bool Tv; public bool Mixed;
            public string Kind = "list";      // list, recent_added, recent_requests, tiles
            public string TileKind;           // genre_movie, genre_tv, studio, network
        }

        // Volgorde zoals op de Seerr-startpagina.
        private static readonly List<RowDef> Defs = new List<RowDef>
        {
            new RowDef { Key = "recent_added", Kind = "recent_added" },
            new RowDef { Key = "recent_requests", Kind = "recent_requests" },
            new RowDef { Key = "trending", Path = "/trending/all/week", Mixed = true },
            new RowDef { Key = "popular_movie", Path = "/movie/popular", Tv = false },
            new RowDef { Key = "genres_movie", Kind = "tiles", TileKind = "genre_movie" },
            new RowDef { Key = "upcoming_movie", Path = "/movie/upcoming", Tv = false },
            new RowDef { Key = "studios", Kind = "tiles", TileKind = "studio" },
            new RowDef { Key = "popular_tv", Path = "/tv/popular", Tv = true },
            new RowDef { Key = "genres_tv", Kind = "tiles", TileKind = "genre_tv" },
            new RowDef { Key = "upcoming_tv", Path = "/tv/upcoming", Tv = true },
            new RowDef { Key = "networks", Kind = "tiles", TileKind = "network" }
        };

        internal static readonly KeyValuePair<int, string>[] Studios =
        {
            new KeyValuePair<int, string>(2, "Walt Disney Pictures"),
            new KeyValuePair<int, string>(127928, "20th Century Studios"),
            new KeyValuePair<int, string>(34, "Sony Pictures"),
            new KeyValuePair<int, string>(174, "Warner Bros. Pictures"),
            new KeyValuePair<int, string>(33, "Universal Pictures"),
            new KeyValuePair<int, string>(4, "Paramount Pictures"),
            new KeyValuePair<int, string>(3, "Pixar"),
            new KeyValuePair<int, string>(521, "DreamWorks Animation"),
            new KeyValuePair<int, string>(420, "Marvel Studios"),
            new KeyValuePair<int, string>(9993, "DC"),
            new KeyValuePair<int, string>(41077, "A24")
        };

        /// <summary>
        /// Netwerken die ook een streamingdienst zijn: TMDB-netwerk-id → namen van de bijbehorende watch provider
        /// (genormaliseerd). Daarmee tonen we bij "Films" wat je in jouw land op die dienst kunt kijken.
        /// </summary>
        internal static readonly Dictionary<int, string[]> StreamingNetworks = new Dictionary<int, string[]>
        {
            { 213, new[] { "netflix" } },
            { 2739, new[] { "disneyplus" } },
            { 1024, new[] { "amazonprimevideo", "primevideo" } },
            { 2552, new[] { "appletvplus", "appletv" } },
            { 453, new[] { "hulu" } },
            { 49, new[] { "max", "hbomax", "hbo" } },
            { 4353, new[] { "discoveryplus" } }
        };

        internal static readonly KeyValuePair<int, string>[] Networks =
        {
            new KeyValuePair<int, string>(213, "Netflix"),
            new KeyValuePair<int, string>(2739, "Disney+"),
            new KeyValuePair<int, string>(1024, "Prime Video"),
            new KeyValuePair<int, string>(2552, "Apple TV+"),
            new KeyValuePair<int, string>(453, "Hulu"),
            new KeyValuePair<int, string>(49, "HBO"),
            new KeyValuePair<int, string>(4353, "discovery+"),
            new KeyValuePair<int, string>(2, "ABC"),
            new KeyValuePair<int, string>(19, "FOX"),
            new KeyValuePair<int, string>(359, "Cinemax"),
            new KeyValuePair<int, string>(174, "AMC"),
            new KeyValuePair<int, string>(67, "Showtime"),
            new KeyValuePair<int, string>(318, "Starz"),
            new KeyValuePair<int, string>(71, "The CW"),
            new KeyValuePair<int, string>(6, "NBC"),
            new KeyValuePair<int, string>(16, "CBS"),
            new KeyValuePair<int, string>(4330, "Paramount+"),
            new KeyValuePair<int, string>(4, "BBC One"),
            new KeyValuePair<int, string>(56, "Cartoon Network"),
            new KeyValuePair<int, string>(80, "Adult Swim"),
            new KeyValuePair<int, string>(13, "Nickelodeon"),
            new KeyValuePair<int, string>(3353, "Peacock")
        };

        private static readonly string[] Palette =
        {
            "#b91c1c", "#0e7490", "#7e22ce", "#047857", "#be185d", "#4d7c0f", "#1d4ed8", "#a16207",
            "#475569", "#c2410c", "#0369a1", "#6d28d9"
        };

        private static readonly Dictionary<string, TmdbItem> DetailCache = new Dictionary<string, TmdbItem>();

        private readonly TmdbClient _tmdb;
        private readonly ArrClient _arr;
        private readonly ILogger _logger;

        private readonly IAuthorizationContext _auth;
        private readonly IJsonSerializer _json;

        /// <summary>Wordt door Emby ingevuld (IRequiresRequest); nodig om te weten wie de aanvraag doet.</summary>
        public IRequest Request { get; set; }

        public DiscoverApiService(ILogManager logManager, IJsonSerializer json, IAuthorizationContext auth)
        {
            _auth = auth;
            _json = json;
            _logger = logManager.GetLogger("Discover");
            _tmdb = new TmdbClient(json);
            _arr = new ArrClient(json);
        }

        private static string EmbeddedScriptBuild()
        {
            try
            {
                var asm = typeof(Plugin).Assembly;
                using (var s = asm.GetManifestResourceStream(typeof(Plugin).Namespace + ".Resources.discover-request-button.js"))
                using (var r = new System.IO.StreamReader(s))
                {
                    var m = System.Text.RegularExpressions.Regex.Match(r.ReadToEnd(), "var DC_BUILD = '([^']*)'");
                    return m.Success ? m.Groups[1].Value : "?";
                }
            }
            catch { return "?"; }
        }

        private static string DllBuildTime()
        {
            try { return System.IO.File.GetLastWriteTime(typeof(Plugin).Assembly.Location).ToString("yyyy-MM-dd HH:mm:ss"); }
            catch { return "?"; }
        }

        /// <summary>Themakleur als #rrggbb; alles anders wordt het standaardgeel.</summary>
        internal static string AccentOf(string c)
        {
            c = (c ?? "").Trim();
            return System.Text.RegularExpressions.Regex.IsMatch(c, "^#[0-9a-fA-F]{6}$") ? c.ToLowerInvariant() : "#ffb400";
        }

        /// <summary>
        /// De taal voor de teksten die naar de browser gaan. Staat de plugin op Automatisch, dan volgt hij
        /// de Emby-app van de kijker (die stuurt zijn taal mee); anders geldt de ingestelde taal.
        /// </summary>
        private static string ViewerCode(string lang, bool force = false)
        {
            if (!string.IsNullOrWhiteSpace(lang) && (force || DiscoverLanguage.IsAuto)) { return DiscoverLanguage.ResolveCode(lang); }
            return DiscoverLanguage.Code;
        }

        public object Get(DiscoverStatusRequest request)
        {
            var cfg = Plugin.GetCurrentConfiguration();
            // Het klaarzetten van de clip (ffmpeg, schrijven naar schijf) alleen voor beheerders, zie hieronder.
            string clipError = null;
            string clipPath = null;
            var viewer = ViewerCode(request == null ? null : request.Lang, request != null && request.Force);
            var resp = new DiscoverStatusResponse
            {
                Strings = DiscoverStrings.Table(viewer),
                Languages = DiscoverLanguage.Available()
                    .Select(x => new DiscoverLanguageInfo { Code = x.Code, Culture = x.Culture, Name = x.Name }).ToList(),
                PluginVersion = typeof(Plugin).Assembly.GetName().Version.ToString(),
                TmdbKeySet = !string.IsNullOrWhiteSpace(cfg.TmdbApiKey),
                ShowDiagnostics = cfg.ShowDiagnostics,
                ShowTrailerTile = cfg.ShowTrailerTile,
                PluginLanguage = DiscoverLanguage.PluginLanguage,
                PluginLanguageAuto = DiscoverLanguage.IsAuto,
                TmdbLanguage = TmdbClient.Language(),
                RadarrSet = ArrClient.RadarrConfigured,
                SonarrSet = ArrClient.SonarrConfigured,
                RequestService = RequestHub.Name ?? "",
                Seerr4kMovie = RequestHub.Has4k(_json, false),
                Seerr4kTv = RequestHub.Has4k(_json, true),
                RadarrMinimumAvailability = ArrClient.MinimumAvailability(null),
                PosterShowYear = cfg.PosterShowYear,
                PageBackdrops = cfg.PageBackdrops,
                ShowSpecials = cfg.ShowSpecials,
                PosterShowScore = cfg.EffPosterScoreSource != "none",
                PosterScoreSource = cfg.EffPosterScoreSource,
                AccentColor = AccentOf(cfg.AccentColor),
                OmdbRatings = cfg.ShowOmdbRatings && (!string.IsNullOrWhiteSpace(cfg.OmdbApiKey) || !string.IsNullOrWhiteSpace(cfg.MdblistApiKey)),
                ScriptBuild = EmbeddedScriptBuild(),
                // Een vaste, vertaalde regel zonder paden of namen erin: die mag iedereen zien, want de
                // diagnoseregel op de Discover-pagina laat hem zien als "diagnose" aan staat.
                ButtonScript = DiscoverStrings.Get(viewer, "api.ok_emby_plugin_resource_open_discover_to"),
            };

            // Alles hieronder is beheerdersinformatie: het logboek (met namen van gebruikers erin), de paden op
            // de server en de tellers. Elke ingelogde gebruiker mag deze pagina opvragen voor de teksten en de
            // weergave-instellingen, maar hoeft dit niet te zien. ShowDiagnostics verborg het alleen in de
            // schermen; wie de URL zelf opvroeg kreeg het toch.
            if (!IsAdmin())
            {
                return resp;
            }
            clipPath = ClipPathOrError(out clipError);
            resp.LoadedAt = DiscoverDiagnostics.LoadedUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            resp.ChannelCalls = DiscoverDiagnostics.ChannelCalls;
            resp.Requests = DiscoverDiagnostics.Requests;
            resp.RequestErrors = DiscoverDiagnostics.RequestErrors;
            resp.ClipPath = clipPath;
            resp.ClipError = clipError;
            resp.WebInject = string.IsNullOrEmpty(DiscoverDiagnostics.WebInject)
                ? DiscoverStrings.Get(viewer, "web.off")
                : DiscoverDiagnostics.WebInject;
            resp.WebInjectState = string.IsNullOrEmpty(DiscoverDiagnostics.WebInject) ? "off" : (DiscoverDiagnostics.WebInjectState ?? "");
            resp.DllBuilt = DllBuildTime();
            resp.Events = DiscoverDiagnostics.Snapshot(viewer);
            return resp;
        }

        /// <summary>Is degene die dit opvraagt beheerder in Emby?</summary>
        private bool IsAdmin()
        {
            try
            {
                var info = _auth == null ? null : _auth.GetAuthorizationInfo(Request);
                return info != null && info.User != null && info.User.Policy != null && info.User.Policy.IsAdministrator;
            }
            catch { return false; }
        }

        public async Task<object> Get(DiscoverHomeRequest request)
        {
            var resp = new DiscoverHomeResponse
            {
                Strings = DiscoverStrings.Table(ViewerCode(request == null ? null : request.Lang)),
                Language = DiscoverLanguage.PluginLanguage,
                LanguageAuto = DiscoverLanguage.IsAuto
            };
            if (string.IsNullOrWhiteSpace(Plugin.GetCurrentConfiguration().TmdbApiKey))
            {
                resp.Message = DiscoverLanguage.T("api.enter_your_tmdb_api_key_in_the_plugin_settings");
                return resp;
            }

            try
            {
                var movieStatesTask = SafeStates(false);
                var tvStatesTask = SafeStates(true);
                await Task.WhenAll(movieStatesTask, tvStatesTask).ConfigureAwait(false);
                var ms = movieStatesTask.Result;
                var ts = tvStatesTask.Result;

                var pc = Plugin.GetCurrentConfiguration();
                var tasks = Defs
                    .Where(d => !(d.Kind == "recent_added" && !pc.ShowRecentlyAdded) && !(d.Kind == "recent_requests" && !pc.ShowRecentRequests))
                    .Select(d => BuildRow(d, ms, ts)).ToList();
                var rows = await Task.WhenAll(tasks).ConfigureAwait(false);
                foreach (var r in rows) if (r != null) resp.Rows.Add(r);
            }
            catch (Exception ex)
            {
                _logger.Error("Discover: loading home failed: {0}", ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_home_laden", ex.Message);
                resp.Message = DiscoverLanguage.T("api.loading_failed") + DiscoverLanguage.T("api.unexpected_error");
            }
            return resp;
        }

        private async Task<DiscoverRow> BuildRow(RowDef d, Dictionary<int, bool> ms, Dictionary<int, bool> ts)
        {
            var row = new DiscoverRow
            {
                Key = d.Key,
                Title = LocalizedRowTitle(d.Key),
                NextPage = TmdbClient.PagesPerRow + 1,
                Kind = d.Kind == "tiles" ? "tiles" : "posters",
                TileKind = d.TileKind
            };
            try
            {
                switch (d.Kind)
                {
                    case "list":
                        row.Items = ToDtos(await SafeList(d.Path).ConfigureAwait(false), d, ms, ts);
                        break;
                    case "recent_added":
                        row.Items = await RecentDtos(true, ms, ts).ConfigureAwait(false);
                        break;
                    case "recent_requests":
                        row.Items = await RecentDtos(false, ms, ts).ConfigureAwait(false);
                        break;
                    case "tiles":
                        row.Tiles = await TilesFor(d.TileKind).ConfigureAwait(false);
                        break;
                }

            }
            catch (Exception ex)
            {
                _logger.Error("Discover: row {0} failed: {1}", d.Key, ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_rij", d.Key, ex.Message);
            }
            return row;
        }

        private static string LocalizedRowTitle(string key)
        {
            switch (key)
            {
                case "recent_added": return DiscoverLanguage.T("api.recently_added");
                case "recent_requests": return DiscoverLanguage.T("api.recent_requests");
                case "trending": return DiscoverLanguage.T("api.trending");
                case "popular_movie": return DiscoverLanguage.T("api.popular_movies");
                case "genres_movie": return DiscoverLanguage.T("api.movie_genres");
                case "upcoming_movie": return DiscoverLanguage.T("api.upcoming_movies");
                case "studios": return DiscoverLanguage.T("api.studios");
                case "popular_tv": return DiscoverLanguage.T("api.popular_series");
                case "genres_tv": return DiscoverLanguage.T("api.series_genres");
                case "upcoming_tv": return DiscoverLanguage.T("api.upcoming_series");
                case "networks": return DiscoverLanguage.T("api.networks");
                default: return key;
            }
        }

        public async Task<object> Get(DiscoverListRequest request)
        {
            var row = new DiscoverRow { Key = request.Key, NextPage = request.Page + 1 };
            var def = Defs.FirstOrDefault(d => d.Key == request.Key && d.Kind == "list");
            if (def == null || request.Page < 1 || request.Page > 500) return row;
            try
            {
                var ms = SafeStates(false);
                var ts = SafeStates(true);
                bool upcoming = def.Key == "upcoming_movie" || def.Key == "upcoming_tv";
                var sort = (request.Sort ?? "").Trim().ToLowerInvariant();
                int year = ValidYear(request.Year);
                var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
                // Een genre (of jaar/sortering) binnen een rij: via /discover van TMDB, want de kale lijsten
                // (/trending, /upcoming) kennen geen genrefilter. Trending bevat films én series, dus die haalt
                // beide op en voegt ze samen; de andere rijen zijn één soort.
                bool genreSel = def.Mixed ? (request.GenreMovie > 0 || request.GenreTv > 0) : request.Genre > 0;
                // Gemengde rijen (trending) met alleen een jaar of sortering: de gewone lijst, niet de genre-tak (die is leeg zonder genre).
                bool useDiscover = def.Mixed ? genreSel : (genreSel || year > 0 || sort == "new" || sort == "top");

                if (useDiscover && !def.Mixed)
                {
                    string filter = request.Genre > 0 ? "&with_genres=" + request.Genre : "";
                    string sortBy = "popularity.desc";
                    if (upcoming)
                    {
                        filter += (def.Tv ? "&first_air_date.gte=" : "&primary_release_date.gte=") + today;
                        if (year > 0) filter += (def.Tv ? "&first_air_date.lte=" : "&primary_release_date.lte=") + year + "-12-31";
                        sortBy = def.Tv ? "first_air_date.asc" : "primary_release_date.asc";
                    }
                    else if (year > 0)
                    {
                        filter += (def.Tv ? "&first_air_date.gte=" : "&primary_release_date.gte=") + year + "-01-01";
                    }
                    if (sort == "new")
                    {
                        sortBy = def.Tv ? "first_air_date.desc" : "primary_release_date.desc";
                        filter += (def.Tv ? "&first_air_date.lte=" : "&primary_release_date.lte=") + today + "&vote_count.gte=" + (def.Tv ? "10" : "20");
                    }
                    else if (sort == "top")
                    {
                        sortBy = "vote_average.desc";
                        filter += "&vote_count.gte=" + (def.Tv ? "200" : "500");
                    }
                    var itemsTask = _tmdb.BrowsePages(def.Tv, filter, request.Page, request.Page, CancellationToken.None, sortBy);
                    await Task.WhenAll(ms, ts, itemsTask).ConfigureAwait(false);
                    row.Items = ToDtos(itemsTask.Result, def, ms.Result, ts.Result);
                }
                else if (useDiscover) // gemengd (trending) binnen een genre: film + serie, elk zijn eigen genre-id
                {
                    var parts = new List<KeyValuePair<bool, Task<List<TmdbItem>>>>();
                    if (request.GenreMovie > 0)
                        parts.Add(new KeyValuePair<bool, Task<List<TmdbItem>>>(false,
                            _tmdb.BrowsePages(false, "&with_genres=" + request.GenreMovie, request.Page, request.Page, CancellationToken.None, "popularity.desc")));
                    if (request.GenreTv > 0)
                        parts.Add(new KeyValuePair<bool, Task<List<TmdbItem>>>(true,
                            _tmdb.BrowsePages(true, "&with_genres=" + request.GenreTv, request.Page, request.Page, CancellationToken.None, "popularity.desc")));
                    await Task.WhenAll(new Task[] { ms, ts }.Concat(parts.Select(p => (Task)p.Value))).ConfigureAwait(false);
                    var combined = new List<TmdbItem>();
                    foreach (var p in parts)
                        foreach (var x in p.Value.Result) { x.media_type = p.Key ? "tv" : "movie"; combined.Add(x); }
                    row.Items = ToDtos(combined.OrderByDescending(x => x.popularity).ToList(), def, ms.Result, ts.Result);
                }
                else
                {
                    var itemsTask = _tmdb.GetListPages(def.Path, request.Page, request.Page, CancellationToken.None, year);
                    await Task.WhenAll(ms, ts, itemsTask).ConfigureAwait(false);
                    row.Items = ToDtos(itemsTask.Result, def, ms.Result, ts.Result);
                }
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.rij_pagina", request.Key, request.Page, ex.Message);
                // Tijdelijke fout: dezelfde pagina later opnieuw. Voorbij de laatste pagina geeft TMDB een andere fout: dan is de rij op.
                if (IsTransientError(ex)) { row.Error = true; row.NextPage = request.Page; }
            }
            return row;
        }

        public async Task<object> Get(DiscoverBrowseRequest request)
        {
            int page = request.Page < 1 ? 1 : request.Page;
            var row = new DiscoverRow { Key = "browse", NextPage = page + 2 };
            if (page > 250) return row;
            try
            {
                int byear = ValidYear(request.Year);
                // Per soort één of twee bronnen: (tv?, filter). Studio's en streamingdiensten kunnen films én series.
                var sources = new List<KeyValuePair<bool, string>>();
                string media = (request.Media ?? "").ToLowerInvariant();
                bool wantMovie = media != "tv", wantTv = media != "movie";
                switch (request.Kind)
                {
                    case "genre_movie": sources.Add(new KeyValuePair<bool, string>(false, "&with_genres=" + request.Id)); break;
                    case "genre_tv": sources.Add(new KeyValuePair<bool, string>(true, "&with_genres=" + request.Id)); break;
                    case "studio":
                        if (wantMovie) sources.Add(new KeyValuePair<bool, string>(false, "&with_companies=" + request.Id));
                        if (wantTv) sources.Add(new KeyValuePair<bool, string>(true, "&with_companies=" + request.Id));
                        break;
                    case "network":
                        if (wantTv)
                            sources.Add(new KeyValuePair<bool, string>(true, "&with_networks=" + request.Id));
                        if (wantMovie && StreamingNetworks.ContainsKey(request.Id))
                        {
                            var prov = await _tmdb.WatchProviderFilter(StreamingNetworks[request.Id], CancellationToken.None).ConfigureAwait(false);
                            if (prov != null) sources.Add(new KeyValuePair<bool, string>(false, prov));
                        }
                        break;
                    default: return row;
                }
                // Genrefilter: per bron de id van die soort erbij; een soort zonder passend genre valt weg
                // (bv. "Actie" bestaat wel voor films maar niet voor series, waar het "Actie & Avontuur" heet).
                if (request.GenreMovie > 0 || request.GenreTv > 0)
                {
                    sources = sources
                        .Where(src => (src.Key ? request.GenreTv : request.GenreMovie) > 0)
                        .Select(src => new KeyValuePair<bool, string>(src.Key,
                            src.Value + "&with_genres=" + (src.Key ? request.GenreTv : request.GenreMovie)))
                        .ToList();
                }
                if (sources.Count == 0) return row;
                var tasks = sources.Select(src =>
                {
                    var f = src.Value;
                    if (byear > 0) f += (src.Key ? "&first_air_date.gte=" : "&primary_release_date.gte=") + byear + "-01-01";
                    return _tmdb.BrowsePages(src.Key, f, page, page + 1, CancellationToken.None);
                }).ToList();
                var ms = sources.Any(x => !x.Key) ? SafeStates(false) : Task.FromResult<Dictionary<int, bool>>(null);
                var ts = sources.Any(x => x.Key) ? SafeStates(true) : Task.FromResult<Dictionary<int, bool>>(null);
                await Task.WhenAll(tasks.Cast<Task>().Concat(new Task[] { ms, ts })).ConfigureAwait(false);
                var all = new List<KeyValuePair<double, DiscoverItemDto>>();
                for (int k = 0; k < sources.Count; k++)
                {
                    bool tv = sources[k].Key;
                    all.AddRange(tasks[k].Result
                        .Where(x => !x.adult && !string.IsNullOrEmpty(x.poster_path) &&
                            (!tv || TmdbClient.IsDutchOrUsTv(x)))
                        .Select(x => new KeyValuePair<double, DiscoverItemDto>(x.popularity, ToDto(x, tv, tv ? ts.Result : ms.Result))));
                }
                row.Items = (sources.Count > 1 ? all.OrderByDescending(x => x.Key) : (IEnumerable<KeyValuePair<double, DiscoverItemDto>>)all)
                    .Select(x => x.Value).ToList();
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.browse_pagina", request.Kind, request.Id, page, ex.Message);
                if (IsTransientError(ex)) { row.Error = true; row.NextPage = page; }
            }
            return row;
        }

        // Tijdelijk = limiet (429), serverfout (5xx), netwerk of time-out. Andere HTTP-fouten (bv. voorbij de laatste pagina) niet.
        internal static bool IsTransientError(Exception ex)
        {
            if (ex is System.Net.Http.HttpRequestException)
            {
                // .NET meldt de status als: "Response status code does not indicate success: 429 (...)". Een poort (443) telt niet.
                var m = System.Text.RegularExpressions.Regex.Match(ex.Message ?? "", @"status code does not indicate success: (\d{3})");
                if (!m.Success) return true;
                int code = int.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                return code == 429 || code >= 500;
            }
            return ex is TaskCanceledException;
        }

        // ---------- tegels (genres, studio's, netwerken) ----------
        private async Task<List<DiscoverTileDto>> TilesFor(string kind)
        {
            var tiles = new List<DiscoverTileDto>();
            if (kind == "genre_movie" || kind == "genre_tv")
            {
                bool tvGenres = kind == "genre_tv";
                var genres = await _tmdb.GetGenres(tvGenres, CancellationToken.None).ConfigureAwait(false);
                DiscoverMediaChannel.RememberGenreNames(tvGenres, genres);
                // Foto per genre (zelfde bron en cache als de kanaaltegels); lukt het niet, dan blijft de effen kleur.
                string[] backs;
                try
                {
                    backs = await DiscoverMediaChannel.GenreBackdropsFor(_tmdb, tvGenres, genres.Select(g => g.id).ToList(), CancellationToken.None).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    DiscoverDiagnostics.Add("log.api.genrefoto_s_ophalen_mislukt", ex.Message);
                    backs = new string[genres.Count];
                }
                for (int gi = 0; gi < genres.Count; gi++)
                {
                    var g = genres[gi];
                    tiles.Add(new DiscoverTileDto
                    {
                        Id = g.id.ToString(),
                        Name = DiscoverMediaChannel.LocalizedGenreName(g.id, tvGenres, g.name),
                        Color = Palette[Math.Abs(g.id) % Palette.Length],
                        Backdrop = DiscoverMediaChannel.GenreImageUrl(g.id, backs[gi])
                    });
                }
                return tiles;
            }

            bool network = kind == "network";
            var src = network ? Networks : Studios;
            var logos = await Task.WhenAll(src.Select(x => _tmdb.GetLogo(network, x.Key, CancellationToken.None))).ConfigureAwait(false);
            List<string>[] variants;
            try { variants = await Task.WhenAll(src.Select(x => _tmdb.GetLogoVariants(network, x.Key, CancellationToken.None))).ConfigureAwait(false); }
            catch (Exception ex) { DiscoverDiagnostics.Add("log.api.logo_versies_ophalen_mislukt", ex.Message); variants = new List<string>[src.Length]; }
            for (int i = 0; i < src.Length; i++)
            {
                var alts = (variants[i] ?? new List<string>()).Where(p => p != logos[i]).Select(p => "https://image.tmdb.org/t/p/w300" + p).ToList();
                tiles.Add(new DiscoverTileDto
                {
                    Id = src[i].Key.ToString(),
                    Name = src[i].Value,
                    Image = string.IsNullOrEmpty(logos[i]) ? null : "https://image.tmdb.org/t/p/w300" + logos[i],
                    Images = alts.Count > 0 ? alts : null,
                    Color = "#1c2640"
                });
            }
            return tiles;
        }

        // ---------- onlangs toegevoegd / recente aanvragen (uit Radarr en Sonarr) ----------
        private async Task<TmdbItem> CachedDetail(bool tv, int id)
        {
            var key = TmdbClient.Language() + "|" + (tv ? "tv:" : "movie:") + id;
            lock (DetailCache) { TmdbItem c; if (DetailCache.TryGetValue(key, out c)) return c; }
            try
            {
                var item = tv ? await _tmdb.GetTv(id, CancellationToken.None).ConfigureAwait(false)
                              : await _tmdb.GetMovie(id, CancellationToken.None).ConfigureAwait(false);
                if (item != null) lock (DetailCache)
                    {
                        // Begrensd: anders blijft elke ooit geopende titel in het geheugen staan.
                        if (DetailCache.Count > 1500) { DetailCache.Clear(); }
                        DetailCache[key] = item;
                    }
                return item;
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.tmdb_detail_mislukt", key, ex.Message);
                return null;
            }
        }

        private async Task<List<DiscoverItemDto>> RecentDtos(bool onlyWithFiles, Dictionary<int, bool> ms, Dictionary<int, bool> ts)
        {
            var movies = ArrClient.RadarrConfigured ? await SafeRecent(false).ConfigureAwait(false) : new List<RecentEntry>();
            var series = ArrClient.SonarrConfigured ? await SafeRecent(true).ConfigureAwait(false) : new List<RecentEntry>();

            var pick = movies.Select(e => new { E = e, Tv = false })
                .Concat(series.Select(e => new { E = e, Tv = true }))
                .Where(x => !onlyWithFiles || x.E.HasFile)
                .OrderByDescending(x => x.E.Added ?? "")
                .Take(20)
                .ToList();

            var details = await Task.WhenAll(pick.Select(x => CachedDetail(x.Tv, x.E.TmdbId))).ConfigureAwait(false);
            var res = new List<DiscoverItemDto>();
            for (int i = 0; i < pick.Count; i++)
            {
                var d = details[i];
                if (d == null || string.IsNullOrEmpty(d.poster_path)) continue;
                res.Add(ToDto(d, pick[i].Tv, pick[i].Tv ? ts : ms));
            }
            return res;
        }

        private async Task<List<RecentEntry>> SafeRecent(bool tv)
        {
            try { return await _arr.GetRecent(tv, CancellationToken.None).ConfigureAwait(false); }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.fout_recent", (tv ? "Sonarr" : "Radarr"), ex.Message);
                return new List<RecentEntry>();
            }
        }

        private static List<DiscoverItemDto> ToDtos(List<TmdbItem> list, RowDef d, Dictionary<int, bool> ms, Dictionary<int, bool> ts)
        {
            var res = new List<DiscoverItemDto>();
            foreach (var x in list)
            {
                // Zonder poster of als volwassen-titel valt een kaart weg: dat zijn de "niet juiste" items.
                if (x.adult || string.IsNullOrEmpty(x.poster_path)) continue;
                bool tv = d.Tv;
                if (d.Mixed)
                {
                    if (string.Equals(x.media_type, "tv", StringComparison.OrdinalIgnoreCase)) tv = true;
                    else if (string.Equals(x.media_type, "movie", StringComparison.OrdinalIgnoreCase)) tv = false;
                    else continue; // personen e.d.
                }
                if (tv && !TmdbClient.IsDutchOrUsTv(x)) continue;
                res.Add(ToDto(x, tv, tv ? ts : ms));
            }
            return res;
        }

        private async Task<List<TmdbPersonHit>> SafePeople(string q)
        {
            try { return await _tmdb.SearchPeople(q, CancellationToken.None).ConfigureAwait(false); }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.personen_zoeken_mislukt", ex.Message);
                return new List<TmdbPersonHit>();
            }
        }

        public async Task<object> Get(DiscoverSearchRequest request)
        {
            var row = new DiscoverRow { Key = "search", Title = DiscoverLanguage.T("api.search_results") };
            if (string.IsNullOrWhiteSpace(request.Query)) return row;

            try
            {
                var q = request.Query.Trim();
                var movieStatesTask = SafeStates(false);
                var tvStatesTask = SafeStates(true);
                var movieTask = _tmdb.SearchTyped(q, false, 2, CancellationToken.None);
                var tvTask = _tmdb.SearchTyped(q, true, 2, CancellationToken.None);
                var peopleTask = SafePeople(q);
                await Task.WhenAll(movieStatesTask, tvStatesTask, movieTask, tvTask, peopleTask).ConfigureAwait(false);
                foreach (var p in peopleTask.Result.Where(p => !string.IsNullOrEmpty(p.profile_path) && p.popularity >= 1).Take(12))
                    row.People.Add(new DiscoverPersonDto
                    {
                        Id = p.id,
                        Name = p.name,
                        Photo = "https://image.tmdb.org/t/p/w185" + p.profile_path,
                        Department = p.known_for_department
                    });

                var combined = movieTask.Result.Select(i => new { Item = i, Tv = false })
                    .Concat(tvTask.Result.Select(i => new { Item = i, Tv = true }))
                    .Where(x => !x.Item.adult && (!string.IsNullOrEmpty(x.Item.poster_path) || x.Item.vote_count > 0))
                    // Exacte titel eerst, daarna op populariteit.
                    .OrderByDescending(x => string.Equals(TitleOf(x.Item, x.Tv), q, StringComparison.OrdinalIgnoreCase))
                    .ThenByDescending(x => x.Item.popularity)
                    .ToList();

                foreach (var x in combined)
                    row.Items.Add(ToDto(x.Item, x.Tv, x.Tv ? tvStatesTask.Result : movieStatesTask.Result));
            }
            catch (Exception ex)
            {
                _logger.Error("Discover: search failed: {0}", ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_zoeken", ex.Message);
            }
            return row;
        }


        public async Task<object> Get(DiscoverTrailerKeyRequest request)
        {
            var res = new DiscoverTrailerKeyResult();
            bool tv = string.Equals(request.Type, "tv", StringComparison.OrdinalIgnoreCase);
            if (request.TmdbId <= 0 || string.IsNullOrWhiteSpace(Plugin.GetCurrentConfiguration().TmdbApiKey)) return res;
            try
            {
                res.Key = await _tmdb.GetYoutubeTrailerKey(tv, request.TmdbId, CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.fout_trailer", request.Type, request.TmdbId, ex.Message);
                // Geen ruwe tekst naar de gebruiker; de details staan in het logboek. De knop toont dan "Trailer ophalen mislukt".
                throw new InvalidOperationException(DiscoverLanguage.T("api.unexpected_error"));
            }
            return res;
        }

        public async Task<object> Get(DiscoverTitleRequest request)
        {
            var res = new DiscoverTitleResult();
            try
            {
                bool tv = string.Equals(request.Type, "tv", StringComparison.OrdinalIgnoreCase);
                if (request.TmdbId <= 0 || string.IsNullOrWhiteSpace(Plugin.GetCurrentConfiguration().TmdbApiKey)) return res;
                var hit = tv ? await _tmdb.GetTv(request.TmdbId, CancellationToken.None).ConfigureAwait(false)
                             : await _tmdb.GetMovie(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                if (hit == null) return res;
                var states = await SafeStates(tv).ConfigureAwait(false);
                res.Item = ToDto(hit, tv, states);
                res.Found = true;
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.fout_titel", request.Type, request.TmdbId, ex.Message);
            }
            return res;
        }

        public async Task<object> Get(DiscoverInfoRequest request)
        {
            var res = new DiscoverInfoResult();
            try
            {
                bool tv = string.Equals(request.Type, "tv", StringComparison.OrdinalIgnoreCase);
                if (request.TmdbId <= 0 || string.IsNullOrWhiteSpace(Plugin.GetCurrentConfiguration().TmdbApiKey)) return res;
                res.TitleLogo = Plugin.GetCurrentConfiguration().ShowTitleLogo;
                var logoTask = Plugin.GetCurrentConfiguration().ShowTitleLogo
                    ? TitleLogo.Get(_json, _tmdb, tv, request.TmdbId, CancellationToken.None)
                    : Task.FromResult<string>(null);
                var x = await _tmdb.GetExtraCached(tv, request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                try { res.Logo = await logoTask.ConfigureAwait(false); } catch (Exception ex) {  }
                if (x == null) return res;
                var states = await SafeStates(tv).ConfigureAwait(false);
                if (tv && ArrClient.IsPartial(request.TmdbId))
                    res.Lines.Add(DiscoverLanguage.T("api.u2713_partially_available"));
                Tuple<string, DateTime?> next = null;
                if (tv && Plugin.GetCurrentConfiguration().ShowNextEpisode && x.next_episode_to_air == null)
                {
                    // TMDB kent de volgende aflevering niet: dan TVmaze (geen sleutel nodig).
                    try { next = await NextEpisode.Get(_json, _tmdb, request.TmdbId, CancellationToken.None).ConfigureAwait(false); }
                    catch (Exception ex) {  }
                    if (next != null)
                        res.Lines.Add(DiscoverLanguage.T("api.next_episode") + next.Item1 +
                                      (next.Item2.HasValue ? " \u00B7 " + InfoText.LongDate(next.Item2.Value) : ""));
                }
                res.Lines.AddRange(InfoText.Lines(null, x, tv, true));
                try
                {
                    var tag = (x.tagline ?? "").Trim().Trim('"', '\'', '\u201C', '\u201D').Trim();
                    res.Tagline = tag.Length > 0 ? tag : null;
                    res.Rows = InfoRows.Build(x, tv, next);
                    res.Links = InfoRows.Links(x, tv, request.TmdbId);
                }
                catch (Exception ex) { DiscoverDiagnostics.Add("log.api.infotabel", request.TmdbId, ex.Message); }
                if (x.credits != null && x.credits.cast != null)
                {
                    res.Cast = x.credits.cast
                        .Where(c => c != null && c.id > 0 && !string.IsNullOrWhiteSpace(c.name))
                        .OrderBy(c => c.order)
                        .Take(15)
                        .Select(c => new DiscoverPersonDto
                        {
                            Id = c.id,
                            Name = c.name.Trim(),
                            Character = string.IsNullOrWhiteSpace(c.character) ? null : c.character.Trim(),
                            Photo = string.IsNullOrEmpty(c.profile_path) ? null : "https://image.tmdb.org/t/p/w185" + c.profile_path,
                            Department = "Acting"
                        }).ToList();
                }
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.fout_info", request.Type, request.TmdbId, ex.Message);
            }
            return res;
        }

        public async Task<object> Get(DiscoverSeriesCardRequest request)
        {
            var result = new DiscoverSeriesCardResult();
            if (request.TmdbId <= 0 || string.IsNullOrWhiteSpace(Plugin.GetCurrentConfiguration().TmdbApiKey))
                return result;
            try
            {
                var detailTask = _tmdb.GetTvDetail(request.TmdbId, CancellationToken.None);
                var extraTask = _tmdb.GetExtraCached(true, request.TmdbId, CancellationToken.None);
                var providerTask = _tmdb.GetTvWatchProviders(request.TmdbId, CancellationToken.None);
                _ = providerTask.ContinueWith(t => { var _unused = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
                await Task.WhenAll(detailTask, extraTask).ConfigureAwait(false);
                var detail = await detailTask.ConfigureAwait(false);
                var extra = await extraTask.ConfigureAwait(false);
                TmdbWatchProviderCountry providers = null;
                try { providers = await providerTask.ConfigureAwait(false); }
                catch (Exception ex)
                {
                    DiscoverDiagnostics.Add("log.api.tmdb_streamingdiensten_mislukt", request.TmdbId, ex.Message);
                }

                if (detail == null) return result;
                result.Status = LocalizedSeriesStatus(extra?.status);
                DateTime firstAirDate;
                if (InfoText.TryDate(detail.first_air_date, out firstAirDate))
                    result.FirstAirDate = InfoText.LongDate(firstAirDate);
                result.OriginalLanguage = LanguageName(detail.original_language);
                result.ProductionCountry = CountryNames(detail.origin_country);
                result.Network = extra?.networks == null ? null : string.Join(", ",
                    extra.networks.Where(x => !string.IsNullOrWhiteSpace(x?.name))
                        .Select(x => x.name.Trim()).Distinct().Take(3));
                result.TmdbRating = (int)Math.Round((extra?.vote_average ?? detail.vote_average) * 10);
                if (providers != null)
                    result.StreamingOn = (providers.flatrate ?? new List<TmdbNamed>())
                        .Concat(providers.free ?? new List<TmdbNamed>())
                        .Concat(providers.ads ?? new List<TmdbNamed>())
                        .Where(x => !string.IsNullOrWhiteSpace(x?.name))
                        .Select(x => x.name.Trim()).Distinct().Take(5).ToList();

                if (request.Season > 0)
                {
                    var s = await _tmdb.GetTvSeasonDetail(request.TmdbId, request.Season, CancellationToken.None).ConfigureAwait(false);
                    if (s != null)
                    {
                        result.SeasonName = s.name;
                        result.SeasonOverview = s.overview;
                        var eps = s.episodes ?? new List<TmdbEpisodeBrief>();
                        result.SeasonEpisodes = eps.Count > 0 ? eps.Count : s.episode_count;
                        DateTime d;
                        if (InfoText.TryDate(s.air_date, out d)) result.SeasonAirDate = InfoText.LongDate(d);
                        var last = eps.Where(e => !string.IsNullOrEmpty(e.air_date)).Select(e => e.air_date).OrderBy(x => x, StringComparer.Ordinal).LastOrDefault();
                        if (last != null && InfoText.TryDate(last, out d) && last != s.air_date) result.SeasonLastAirDate = InfoText.LongDate(d);
                        result.SeasonRating = (int)Math.Round(s.vote_average * 10);
                    }
                }
            }
            catch (Exception ex)
            {
                DiscoverDiagnostics.Add("log.api.fout_seriekaart", request.TmdbId, ex.Message);
            }
            return result;
        }

        /// <summary>
        /// Haalt het statusteken van het kanaal (✓ / ⏳) van de titel af. Het staat achter de titel (zodat het niet
        /// meesorteert), maar oudere versies zetten het ervoor; beide kanten dus weghalen.
        /// </summary>
        internal static string StripStatusMark(string name)
        {
            var value = (name ?? "").Trim();
            while (value.Length > 1 && (value[0] == '✓' || value[0] == '⏳')) { value = value.Substring(1).TrimStart(); }
            while (value.Length > 1)
            {
                var last = value[value.Length - 1];
                if (last != '✓' && last != '⏳') { break; }
                value = value.Substring(0, value.Length - 1).TrimEnd();
            }
            return value;
        }

        public async Task<object> Get(DiscoverResolveRequest request)
        {
            var res = new DiscoverResolveResult();
            try
            {
                var name = StripStatusMark(request.Name);
                if (name.Length == 0 || string.IsNullOrWhiteSpace(Plugin.GetCurrentConfiguration().TmdbApiKey)) return res;

                // Weet de browser het soort al (uit het id van het kanaal), dan is er niets te raden.
                bool knowsType = string.Equals(request.Type, "tv", StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(request.Type, "movie", StringComparison.OrdinalIgnoreCase);
                bool wantTv = string.Equals(request.Type, "tv", StringComparison.OrdinalIgnoreCase);

                bool tv = false;
                TmdbItem hit = null;
                if (knowsType && request.TmdbId > 0)
                {
                    tv = wantTv;
                    try
                    {
                        hit = wantTv
                            ? await _tmdb.GetTv(request.TmdbId, CancellationToken.None).ConfigureAwait(false)
                            : await _tmdb.GetMovie(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        DiscoverDiagnostics.Add(wantTv ? "log.api.knop_tmdb_serie" : "log.api.knop_tmdb_film", request.TmdbId, ex.Message);
                    }
                }
                // Anders: eerst de kanaal-cache (die weet film vs serie), dan het meegegeven id.
                if (hit == null) { hit = DiscoverMediaChannel.FindCached(name, request.Year, request.Overview, out tv); }
                if (hit == null && request.TmdbId > 0 && !knowsType)
                {
                    // Trailers-kanaal of ProviderIds.Tmdb: probeer film, dan serie. Bij een bekend soort niet raden.
                    try
                    {
                        hit = await _tmdb.GetMovie(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                        tv = false;
                    }
                    catch (Exception ex)
                    {
                        DiscoverDiagnostics.Add("log.api.knop_tmdb_film", request.TmdbId, ex.Message);
                    }
                    if (hit == null)
                    {
                        try
                        {
                            hit = await _tmdb.GetTv(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                            tv = hit != null;
                        }
                        catch (Exception ex)
                        {
                            DiscoverDiagnostics.Add("log.api.knop_tmdb_serie", request.TmdbId, ex.Message);
                        }
                    }
                }
                if (hit == null && knowsType)
                {
                    // Het soort staat vast: alleen daar zoeken, nooit in de andere.
                    tv = wantTv;
                    hit = await FindBySearch(name, request.Year, wantTv).ConfigureAwait(false);
                }
                else if (hit == null)
                {
                    // Niet in cache: zoek op titel, eerst films, dan series.
                    hit = await FindBySearch(name, request.Year, false).ConfigureAwait(false);
                    tv = false;
                    if (hit == null)
                    {
                        hit = await FindBySearch(name, request.Year, true).ConfigureAwait(false);
                        tv = hit != null;
                    }
                }
                if (hit == null)
                {
                    DiscoverDiagnostics.Add("log.api.knop_geen_tmdb_item_gevonden_voor", name, request.Year);
                    return res;
                }

                var states = await SafeStates(tv).ConfigureAwait(false);
                int status = 0;
                bool hasFiles;
                if (states.TryGetValue(hit.id, out hasFiles)) status = ArrClient.CardStatus(tv, hit.id, hasFiles);

                res.Found = true;
                res.Type = tv ? "tv" : "movie";
                res.TmdbId = hit.id;
                res.Title = TitleOf(hit, tv);
                res.Backdrop = string.IsNullOrEmpty(hit.backdrop_path) ? null : "https://image.tmdb.org/t/p/w1280" + hit.backdrop_path;
                res.Status = status;

                if (tv)
                {
                    try
                    {
                        var detail = await _tmdb.GetTvDetail(hit.id, CancellationToken.None).ConfigureAwait(false);
                        if (detail?.seasons != null)
                        {
                            res.Seasons = detail.seasons
                                .Where(s => s.season_number > 0 || s.episode_count > 0)
                                .OrderBy(s => s.season_number)
                                .Select(s => new DiscoverSeasonInfo
                                {
                                    Number = s.season_number,
                                    Name = string.IsNullOrWhiteSpace(s.name) ? DiscoverLanguage.T("channel.season") + s.season_number : s.name,
                                    EpisodeCount = s.episode_count,
                                    AirDate = s.air_date,
                                    Upcoming = s.season_number > 0 && (string.IsNullOrEmpty(s.air_date) ||
                                        string.CompareOrdinal(s.air_date, DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) > 0)
                                })
                                .ToList();
                        }
                    }
                    catch (Exception ex)
                    {
                        DiscoverDiagnostics.Add("log.api.knop_seizoenen_ophalen_mislukt", ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("Discover: resolve failed: {0}", ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_knop_resolve", ex.Message);
            }
            return res;
        }

        // Titels vergelijken zonder hoofdletters, accenten en leestekens ("¡PIKA!" == "pika").
        private static string Norm(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new System.Text.StringBuilder();
            foreach (var c in s.Normalize(System.Text.NormalizationForm.FormD))
            {
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.NonSpacingMark) continue;
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }

        private async Task<TmdbItem> FindBySearch(string name, int year, bool tv)
        {
            var list = await _tmdb.SearchTyped(name, tv, 1, CancellationToken.None).ConfigureAwait(false);
            var want = Norm(name);
            TmdbItem best = null;
            foreach (var i in list)
            {
                // De titel in de ingestelde taal (nl) kan afwijken van de Engelse titel uit Trailers: ook de originele titel testen.
                var titles = new[] { Norm(TitleOf(i, tv)), Norm(tv ? i.original_name : i.original_title), Norm(i.title), Norm(i.name) };
                if (want.Length == 0 || Array.IndexOf(titles, want) < 0) continue;
                int y = YearOf(tv ? i.first_air_date : i.release_date);
                if (year > 0 && y > 0 && Math.Abs(y - year) > 1) continue;
                if (best == null || i.popularity > best.popularity) best = i;
            }
            return best;
        }

        private static string InvalidRequestMessage(string type, int tmdbId, bool hasRequest)
        {
            if (!hasRequest || tmdbId <= 0 ||
                !(string.Equals(type, "tv", StringComparison.OrdinalIgnoreCase) || string.Equals(type, "movie", StringComparison.OrdinalIgnoreCase)))
                return DiscoverLanguage.T("api.invalid_request");
            return null;
        }
        public async Task<object> Post(DiscoverRequestItem request)
        {
            var res = new DiscoverRequestResult();
            var invalid = InvalidRequestMessage(request != null ? request.Type : null, request != null ? request.TmdbId : 0, request != null);
            if (invalid != null) { res.Message = invalid; return res; }
            string reservationKey = null;
            try
            {
                object requesterId = null;
                object requesterGuid = null;   // Emby-gebruikers-id zoals de Emby-API het toont (voor de koppeling met Seerr)
                string requesterName = null;
                try
                {
                    var info = _auth.GetAuthorizationInfo(Request);
                    if (info != null)
                    {
                        requesterId = info.UserId;
                        requesterName = info.User != null ? info.User.Name : null;
                        requesterGuid = info.User != null ? (object)info.User.Id : info.UserId;
                    }
                }
                catch (Exception ex) { DiscoverDiagnostics.Add("log.api.gebruiker_bij_aanvraag_niet_te_bepalen", ex.Message); }
                if (!RequestAccess.IsAllowed(requesterId))
                {
                    DiscoverDiagnostics.Add("log.api.aanvraag_webpagina_geblokkeerd_voor_gebruiker", (requesterName ?? "?"), request.Type, request.TmdbId);
                    res.Success = false;
                    res.Message = RequestAccess.DeniedMessage();
                    return res;
                }
                bool isAdminRequester = false;
                try { var ai = _auth.GetAuthorizationInfo(Request); isAdminRequester = ai != null && ai.User != null && ai.User.Policy != null && ai.User.Policy.IsAdministrator; }
                catch (Exception ex) { DiscoverDiagnostics.Add("log.api.admin_check_mislukt", ex.Message); }
                string reservedKey;
                var limitMsg = RequestAccess.Reserve(_json, requesterId, isAdminRequester, out reservedKey);
                if (limitMsg != null)
                {
                    DiscoverDiagnostics.Add("log.api.aanvraag_webpagina_boven_de_limiet_voor", (requesterName ?? "?"), request.Type, request.TmdbId);
                    res.Success = false;
                    res.Message = limitMsg;
                    return res;
                }
                reservationKey = reservedKey;
                bool tv = string.Equals(request.Type, "tv", StringComparison.OrdinalIgnoreCase);
                bool added;
                TmdbItem requested;
                if (request.Is4k && RequestHub.External)
                {
                    requested = tv ? await _tmdb.GetTv(request.TmdbId, CancellationToken.None).ConfigureAwait(false)
                                   : await _tmdb.GetMovie(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                    int tvdb = 0;
                    if (tv)
                    {
                        try { var ext4k = await _tmdb.GetTvExternalIds(request.TmdbId, CancellationToken.None).ConfigureAwait(false); tvdb = ext4k?.tvdb_id ?? 0; }
                        catch (Exception ex) { DiscoverDiagnostics.Add("log.api.tvdb_opzoeken_mislukt", request.TmdbId, ex.Message); }
                    }
                    added = await RequestHub.Request(_json, tv, request.TmdbId, tvdb, request.Seasons, requesterGuid, requesterName, CancellationToken.None, true, isAdminRequester).ConfigureAwait(false);
                }
                else if (tv)
                {
                    var t = await _tmdb.GetTv(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                    var ext = await _tmdb.GetTvExternalIds(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                    int tvdbId = ext?.tvdb_id ?? 0;
                    if (tvdbId <= 0 && RequestHub.NeedsTvdbId)
                        tvdbId = await _arr.ResolveTvdbId(request.TmdbId, ext?.imdb_id, t.name ?? t.title, t.first_air_date, CancellationToken.None).ConfigureAwait(false);
                    if (tvdbId <= 0 && RequestHub.NeedsTvdbId)
                        throw new InvalidOperationException(DiscoverLanguage.T("channel.this_series_is_not_on_thetvdb_so_sonarr"));
                    added = await _arr.AddSeries(request.TmdbId, tvdbId, t.name ?? t.title, request.Seasons, CancellationToken.None, requesterGuid, requesterName, isAdminRequester).ConfigureAwait(false);
                    requested = t;
                }
                else
                {
                    var m = await _tmdb.GetMovie(request.TmdbId, CancellationToken.None).ConfigureAwait(false);
                    added = await _arr.AddMovie(request.TmdbId, m.title ?? m.name, YearOf(m.release_date), CancellationToken.None, requesterGuid,
                        isAdminRequester ? request.MinimumAvailability : null, requesterName, isAdminRequester).ConfigureAwait(false);
                    requested = m;
                }

                res.Success = true;
                res.Status = 1;
                // Alleen een echte aanvraag onthouden. Stond de titel al in Radarr/Sonarr (added == false), dan
                // is er niets aangevraagd en mag er ook geen eigen record komen: dat record geeft anders het recht
                // om die titel later te verwijderen.
                RequestAccess.StoreAndRelease(ref reservationKey, () => { if (added) RequestStore.Add(_json, requesterId, tv, requested, request.TmdbId); });
                DownloadQueue.Invalidate();
                string seasonNote = "";
                if (tv && request.Seasons != null && request.Seasons.Length > 0)
                    seasonNote = " (" + DiscoverLanguage.T("api.season") +
                        string.Join(", ", request.Seasons.OrderBy(x => x)) + ")";
                if (request.Is4k && RequestHub.External) seasonNote += " (4K)";
                res.Message = added
                    ? DiscoverLanguage.T("channel.requested_2") + seasonNote +
                        (RequestHub.WaitsForApproval(tv, request.TmdbId)
                            ? DiscoverLanguage.T("api.awaiting_approval")
                            : "")
                    : DiscoverLanguage.T("api.already_in") + ArrClient.ServiceName(tv);
                _logger.Info("Discover: {0} {1} {2}", tv ? "series" : "movie", request.TmdbId, res.Message);
                DiscoverDiagnostics.Add("log.api.log", DiscoverDiagnostics.W(tv ? "word.serie" : "word.film"), request.TmdbId, res.Message);
                DiscoverDiagnostics.CountRequest(true);
            }
            catch (Exception ex)
            {
                _logger.Error("Discover: request failed: {0}", ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_aanvraag_webpagina", ex.Message);
                DiscoverDiagnostics.CountRequest(false);
                // HTTP-fouten van Radarr/Sonarr/Seerr bevatten de antwoordtekst; die wordt bewust aan de gebruiker getoond.
                res.Message = ex is System.Net.Http.HttpRequestException ? DiscoverLanguage.T("api.upstream_failed", ex.Message) : ex is InvalidOperationException ? ex.Message : DiscoverLanguage.T("api.unexpected_error");
            }
            finally
            {
                RequestAccess.Release(reservationKey);
            }
            return res;
        }

        private static DiscoverCacheResult CacheResult(string message)
        {
            var st = CacheCleaner.GetStats();
            return new DiscoverCacheResult
            {
                CardFiles = st.CardFiles, CardBytes = st.CardBytes,
                TileFiles = st.TileFiles, TileBytes = st.TileBytes,
                Message = message
            };
        }

        public object Get(DiscoverCacheRequest request)
        {
            return CacheResult(null);
        }

        public object Post(DiscoverCacheCleanRequest request)
        {
            string msg;
            try { msg = CacheCleaner.Run(request != null && request.All); }
            catch (Exception ex) { msg = DiscoverLanguage.T("api.cleanup_failed") + ex.Message; }
            return CacheResult(msg);
        }

        public async Task<object> Post(DiscoverRemoveItem request)
        {
            var res = new DiscoverRequestResult();
            var invalid = InvalidRequestMessage(request != null ? request.Type : null, request != null ? request.TmdbId : 0, request != null);
            if (invalid != null) { res.Message = invalid; return res; }
            try
            {
                // Beheerders mogen alles. Gebruikers met het recht om media te verwijderen alleen hun eigen aanvraag,
                // en alleen als niemand anders die titel ook heeft aangevraagd.
                var authInfo = _auth.GetAuthorizationInfo(Request);
                var user = authInfo != null ? authInfo.User : null;
                var policy = user != null ? user.Policy : null;
                bool tv = string.Equals(request.Type, "tv", StringComparison.OrdinalIgnoreCase);
                if (policy == null || !(policy.IsAdministrator || policy.EnableContentDeletion))
                {
                    res.Message = DiscoverLanguage.T("api.you_are_not_allowed_to_delete");
                    return res;
                }
                if (!policy.IsAdministrator)
                {
                    var uid = RequestAccess.Normalize(user.Id);
                    var type = tv ? "tv" : "movie";
                    var all = RequestStore.All(_json);
                    bool mine = all.Any(r => r.UserId == uid && r.Type == type && r.TmdbId == request.TmdbId);
                    bool others = all.Any(r => r.UserId != uid && r.Type == type && r.TmdbId == request.TmdbId);
                    bool seerrMode = string.Equals(Plugin.GetCurrentConfiguration().RequestService, "seerr", StringComparison.OrdinalIgnoreCase);
                    // Buiten Seerr kan niet worden gecontroleerd wie er nog meer aanvraagt: dan niet verwijderen (fail-closed).
                    if (!seerrMode) others = true;
                    if (mine && !others && seerrMode)
                    {
                        // Discover-aanvragen gaan via Seerr: ook de Seerr-aanvragen voor deze titel controleren.
                        // Niet te koppelen gebruiker of een andere aanvrager = niet verwijderen (fail-closed).
                        var mapped = await SeerrClient.MapUser(_json, user.Id, CancellationToken.None).ConfigureAwait(false);
                        var seerrIds = await SeerrClient.GetRequesterIds(_json, request.TmdbId, tv, CancellationToken.None).ConfigureAwait(false);
                        others = !mapped.HasValue || seerrIds.Any(id => id != mapped.Value);
                    }
                    if (!mine || others)
                    {
                        res.Message = DiscoverLanguage.T("api.delete_only_own_requests");
                        return res;
                    }
                }
                // Bestanden van de schijf wissen mag alleen een beheerder; een gewone gebruiker met verwijderrecht
                // haalt hooguit zijn eigen aanvraag weg.
                bool deleteFiles = request.DeleteFiles && policy.IsAdministrator;
                bool removed = tv
                    ? await _arr.RemoveSeries(request.TmdbId, deleteFiles, CancellationToken.None).ConfigureAwait(false)
                    : await _arr.RemoveMovie(request.TmdbId, deleteFiles, CancellationToken.None).ConfigureAwait(false);

                res.Success = true;
                res.Status = 0;
                // Weg uit Radarr/Sonarr (of er al niet meer in): ook de onthouden aanvragen van die titel wissen.
                RequestStore.RemoveTitle(_json, tv, request.TmdbId);
                res.Message = removed
                    ? DiscoverLanguage.T("api.removed_from") + ArrClient.ServiceName(tv)
                    : DiscoverLanguage.T("api.was_no_longer_in") + ArrClient.ServiceName(tv);
                _logger.Info("Discover: {0} {1} {2}", tv ? "series" : "movie", request.TmdbId, res.Message);
                DiscoverDiagnostics.Add("log.api.log", DiscoverDiagnostics.W(tv ? "word.serie" : "word.film"), request.TmdbId, res.Message);
            }
            catch (Exception ex)
            {
                _logger.Error("Discover: removal failed: {0}", ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_verwijderen", ex.Message);
                res.Message = ex is System.Net.Http.HttpRequestException ? DiscoverLanguage.T("api.upstream_failed", ex.Message) : ex is InvalidOperationException ? ex.Message : DiscoverLanguage.T("api.unexpected_error");
            }
            return res;
        }

        // ---------- hulpjes ----------
        /// <summary>Probeert de clip nu al klaar te zetten, zodat de statuspagina een schrijfprobleem meteen toont.</summary>
        private static string ClipPathOrError(out string error)
        {
            error = null;
            try { return Plugin.Instance.EnsureClip(); }
            catch (Exception ex) { error = ex.Message; return null; }
        }

        private async Task<Dictionary<int, bool>> SafeStates(bool tv)
        {
            try
            {
                return tv ? await _arr.GetSeriesStates(CancellationToken.None).ConfigureAwait(false)
                          : await _arr.GetMovieStates(CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.Error("Discover: fetching status failed: {0}", ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_status", ArrClient.ServiceName(tv), ex.Message);
                return new Dictionary<int, bool>();
            }
        }

        private async Task<List<TmdbItem>> SafeList(string path)
        {
            try { return await _tmdb.GetListPages(path, 1, TmdbClient.PagesPerRow, CancellationToken.None).ConfigureAwait(false); }
            catch (Exception ex)
            {
                _logger.Error("Discover: TMDB {0} failed: {1}", path, ex.Message);
                DiscoverDiagnostics.Add("log.api.fout_tmdb", path, ex.Message);
                return new List<TmdbItem>();
            }
        }

        private static string TitleOf(TmdbItem i, bool tv) =>
            tv ? (i.name ?? i.title ?? "?") : (i.title ?? i.name ?? "?");

        // Status van een serie in de taal van de plugin. Dit stond eerder als een vaste nl/de-tabel,
        // waardoor de dertien andere talen Engels kregen; nu via dezelfde info.tvstatus.*-sleutels
        // als het infoblok van de popup, dus voor alle zestien talen.
        private static string LocalizedSeriesStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return null;
            return InfoText.StatusWord(status, true) ?? status.Trim();
        }

        // Taal en land in de taal van de plugin, uit dezelfde namenlijst als het infoblok van de popup,
        // zodat de twee blokken op een itempagina niet verschillende namen tonen.
        private static string LanguageName(string language) { return DiscoverNames.Language(language); }

        private static string CountryNames(IEnumerable<string> countries)
        {
            if (countries == null) { return null; }
            return DiscoverNames.Countries(countries.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Take(3));
        }

        internal static DiscoverItemDto ToDto(TmdbItem i, bool tv, Dictionary<int, bool> states)
        {
            int status = 0;
            if (states != null && states.TryGetValue(i.id, out var hasFiles)) status = ArrClient.CardStatus(tv, i.id, hasFiles);

            return new DiscoverItemDto
            {
                TmdbId = i.id,
                Type = tv ? "tv" : "movie",
                Title = tv ? (i.name ?? i.title ?? "?") : (i.title ?? i.name ?? "?"),
                Year = YearOf(tv ? i.first_air_date : i.release_date),
                Poster = string.IsNullOrEmpty(i.poster_path) ? null : "https://image.tmdb.org/t/p/w342" + i.poster_path,
                Backdrop = string.IsNullOrEmpty(i.backdrop_path) ? null : "https://image.tmdb.org/t/p/w780" + i.backdrop_path,
                Rating = i.vote_average,
                Lang = i.original_language,
                Overview = i.overview,
                Status = status
            };
        }

        private static int ValidYear(int y) => y >= 1900 && y <= 2100 ? y : 0;

        private static int YearOf(string date) =>
            !string.IsNullOrEmpty(date) && date.Length >= 4 && int.TryParse(date.Substring(0, 4), out var y) ? y : 0;
    }
}
