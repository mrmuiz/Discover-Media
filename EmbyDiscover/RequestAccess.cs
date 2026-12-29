using System;
using System.Globalization;
using System.Linq;

namespace Emby.Plugins.Discover
{
    /// <summary>
    /// Wie mag aanvragen? De instelling bewaart de gebruikers die NIET mogen (BlockedUserIds, komma-gescheiden),
    /// zodat een nieuwe gebruiker standaard wel mag. Een onbekende gebruiker (bv. geen gebruiker bij de sessie)
    /// wordt niet geblokkeerd.
    /// </summary>
    internal static class RequestAccess
    {
        internal static string Normalize(object id)
        {
            return (Convert.ToString(id, CultureInfo.InvariantCulture) ?? "").Replace("-", "").Trim().ToLowerInvariant();
        }

        internal static bool IsAllowed(object userId)
        {
            var key = Normalize(userId);
            var blocked = Plugin.GetCurrentConfiguration().BlockedUserIds ?? "";
            if (blocked.Length == 0) return true;
            if (key.Length == 0) return false;
            return !blocked.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Any(b => Normalize(b) == key);
        }

        /// <summary>
        /// Limiet per gebruiker. Seerr heeft eigen limieten per gebruiker, dus daar geldt deze niet;
        /// bij Ombi en bij Radarr/Sonarr rechtstreeks wel.
        /// null = mag aanvragen, anders de melding voor de gebruiker.
        /// </summary>
        private static string LimitMessage(MediaBrowser.Model.Serialization.IJsonSerializer json, object userId, bool isAdmin, int pending)
        {
            var cfg = Plugin.GetCurrentConfiguration();
            if (isAdmin || cfg.RequestLimit <= 0 || RequestHub.HasOwnLimits) return null;
            int days = cfg.RequestLimitDays > 0 ? cfg.RequestLimitDays : 7;
            var since = DateTime.UtcNow.AddDays(-days);
            var dates = RequestStore.DatesSince(json, userId, since);
            if (dates.Count + pending < cfg.RequestLimit) return null;
            // Telt een aanvraag die nog loopt mee; dan is de vrijkomsttijd ongeveer nu + de periode.
            var from = dates.Count >= cfg.RequestLimit ? dates[dates.Count - cfg.RequestLimit] : DateTime.UtcNow;
            var again = from.AddDays(days).ToLocalTime();
            return DiscoverLanguage.T("req.limit_reached", cfg.RequestLimit, days, again.ToString("d MMM HH:mm", DiscoverLanguage.Culture));
        }

        private static readonly object InFlightLock = new object();
        private static readonly System.Collections.Generic.Dictionary<string, int> InFlight =
            new System.Collections.Generic.Dictionary<string, int>();

        /// <summary>
        /// Controleert de limiet en reserveert in één stap een plek voor deze aanvraag, zodat meerdere
        /// gelijktijdige aanvragen van één gebruiker de limiet niet samen kunnen passeren.
        /// null = mag, en de reservering moet met Release(key) weer vrijgegeven worden.
        /// </summary>
        internal static string Reserve(MediaBrowser.Model.Serialization.IJsonSerializer json, object userId, bool isAdmin, out string key)
        {
            key = Normalize(userId);
            if (key.Length == 0) return LimitMessage(json, userId, isAdmin, 0);   // onbekende gebruiker: niet tellen
            lock (InFlightLock)
            {
                int pending;
                InFlight.TryGetValue(key, out pending);
                var msg = LimitMessage(json, userId, isAdmin, pending);
                if (msg != null) { key = null; return msg; }
                InFlight[key] = pending + 1;
                return null;
            }
        }

        internal static void Release(string key)
        {
            if (key == null) return;
            lock (InFlightLock) { ReleaseLocked(key); }
        }

        private static void ReleaseLocked(string key)
        {
            int pending;
            if (!InFlight.TryGetValue(key, out pending)) return;
            if (pending <= 1) InFlight.Remove(key); else InFlight[key] = pending - 1;
        }

        /// <summary>
        /// Bewaart de aanvraag en geeft de reservering in dezelfde stap vrij, zodat er geen moment is
        /// waarop de aanvraag dubbel telt (opgeslagen én nog gereserveerd).
        /// </summary>
        internal static void StoreAndRelease(ref string key, Action store)
        {
            lock (InFlightLock)
            {
                try { store(); }
                finally
                {
                    // Sleutel leegmaken in dezelfde stap, zodat de aanroeper nooit dubbel vrijgeeft.
                    if (key != null) { ReleaseLocked(key); key = null; }
                }
            }
        }

        internal static string DeniedMessage()
        {
            return DiscoverLanguage.T("requesta.you_are_not_allowed_to_make_requests_ask");
        }
    }
}
