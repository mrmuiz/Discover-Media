using System;
using System.Linq;
using System.Threading.Tasks;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Plugins;
using MediaBrowser.Model.Logging;

namespace Emby.Plugins.Discover
{
    /// <summary>
    /// Once after an update: removes cached Discover channel items (folders and cards),
    /// then asks for a channel refresh so the lists are rebuilt.
    /// Those cards share their playback position with library movies (they show up in "Continue Watching").
    /// They are only a cache of the channel: Emby recreates them (now with "DiscoverTmdb") when a user opens the channel.
    /// </summary>
    public class OldCardCleaner : IServerEntryPoint
    {
        private const string Marker = "1.4.0.22";
        private readonly ILibraryManager _library;
        private readonly ILogger _logger;

        public OldCardCleaner(ILibraryManager library, ILogManager logManager)
        {
            _library = library;
            _logger = logManager.GetLogger("Discover");
        }

        public void Dispose() { }

        public void Run()
        {
            Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(3)).ConfigureAwait(false);
                    var cfg = Plugin.GetCurrentConfiguration();
                    if (string.Equals(cfg.OldCardsCleanedFor, Marker, StringComparison.Ordinal)) return;
                    bool complete;
                    var removed = Clean(out complete);
                    if (complete)
                    {
                        cfg = Plugin.GetCurrentConfiguration();
                        var previous = cfg.OldCardsCleanedFor;
                        cfg.OldCardsCleanedFor = Marker;
                        try { Plugin.Instance.UpdateConfiguration(cfg); }
                        catch { cfg.OldCardsCleanedFor = previous; }
                    }
                    else
                    {
                        DiscoverDiagnostics.Add("log.cleanup.old_cached_items_cleanup_incomplete_will");
                    }
                    _logger.Info("Discover: removed {0} cached channel items", removed);
                    if (removed > 0) ChannelRefresher.Request("cached items removed");
                    DiscoverDiagnostics.Add("log.cleanup.cached_channel_items_removed", removed);
                }
                catch (Exception ex)
                {
                    _logger.Error("Discover: removing old cached cards failed: {0}", ex.Message);
                    DiscoverDiagnostics.Add("log.cleanup.removing_old_cached_cards_failed", ex.Message);
                }
            });
        }

        private static bool OurExternalId(string ext) =>
            !string.IsNullOrEmpty(ext) && (ext.StartsWith("ask", StringComparison.Ordinal) || ext.StartsWith("tr", StringComparison.Ordinal));

        private int Clean(out bool complete)
        {
            var removed = 0;
            complete = true;
            var channels = _library.GetItemList(new InternalItemsQuery { IncludeItemTypes = new[] { "Channel" } });
            foreach (var ch in channels)
            {
                var kids = _library.GetItemList(new InternalItemsQuery { ParentIds = new[] { ch.InternalId }, Limit = 25 });
                if (!kids.Any(k => OurExternalId(k.ExternalId)) && !string.Equals(ch.Name, "Discover Media", StringComparison.OrdinalIgnoreCase)) continue;

                var items = _library.GetItemList(new InternalItemsQuery { ParentIds = new[] { ch.InternalId }, Recursive = true });
                foreach (var it in items)
                {
                    if (it.InternalId == ch.InternalId || !OurExternalId(it.ExternalId)) continue;
                    try
                    {
                        _library.DeleteItem(it, new DeleteOptions { DeleteFileLocation = false }, false);
                        removed++;
                    }
                    catch (Exception ex)
                    {
                        complete = false;
                        DiscoverDiagnostics.Add("log.cleanup.removing_cached_card_failed", ex.Message);
                    }
                }
            }
            return removed;
        }
    }
}
