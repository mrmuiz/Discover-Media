## Version 1.4.2.53 (beta)

Beta release: pinch zoom removed again; tap still enlarges the poster on phones.

- **Detail popup:** tap the poster to see it full screen, tap again to go back.

## Version 1.4.2.52 (beta)

Beta release: pinch to enlarge the poster works again on phones.

- **Detail popup:** two-finger pinch on the enlarged poster is caught before the page sees it.

## Version 1.4.2.51 (beta)

Beta release: tap or pinch to enlarge the poster on phones.

- **Detail popup:** on phones, tap the poster to see it full screen; tap again to go back. Two fingers zoom it up to 4 times.

## Version 1.4.2.50 (beta)

Beta release: larger poster in the detail popup on phones.

- **Detail popup:** on phones the poster is larger and centered above the title.

## Version 1.4.2.49

Stable release: review fixes, follow-up.

- **Sonarr:** after a time-out on the v5 API, v3 is used for an hour, so each request does not wait for the time-out again.
- **Cards:** when the library lookup fails, the popup falls back to the channel view instead of doing nothing.
- **Threads:** shared Seerr and Sonarr caches are read safely across threads.

## Version 1.4.2.48

Stable release: review fixes and "Partially available" series.

- **Cards:** a series that is only partly in your library shows "Partially available" (new label, Dutch "Deels beschikbaar"). Its request button stays on, so the missing seasons can be requested.
- **Sonarr:** a series counts as available only when all its episodes are there, also without Seerr or Ombi.
- **Seerr:** an unreadable media answer counts as unreachable instead of "no requests".
- **Removal:** outside Seerr, users without admin rights can no longer remove requests. Admins are not affected.
- **Blocked users:** a user whose id cannot be read is refused when a block list is set.
- **Emby:** a series that is in Emby is no longer shown as available by default.

## Version 1.4.2.47

Stable release: partly available series.

- **Cards:** a series that is only partly in your library no longer shows "Available" on the card; it shows "Requested" until all of it is there. The detail page still shows "Partially available".

## Version 1.4.2.46

Stable release: fixes from the eighth review.

- **GitHub token:** an invalid or revoked token no longer breaks the update check. The check retries once without the token. A token with spaces is not used.
- **Seerr:** an unreadable answer from Seerr counts as unreachable, not as "no requests", so removal is refused in that case.

## Version 1.4.2.45

Stable release: optional GitHub token for the update check.

- **Settings:** new optional field "GitHub token" under Updates. With a token, the update check gets 5000 requests per hour instead of 60. No extra rights are needed for this public repository.

## Version 1.4.2.44

Stable release: fixes from the seventh review.

- **Sonarr v3 without v5:** a v5 lookup that hangs now falls back to v3 again. Writes are still never repeated after a timeout.
- **Seerr:** after a successful user-list fetch, the "Seerr unreachable" state is cleared at once.
- **Removing requests:** if too many Seerr requests exist to check them all, removal is refused instead of trusting an incomplete list.
- **Links:** only https links are used as a link target in the Discover page.

## Version 1.4.2.43

Stable release: the last open points from the review.

- **Removing requests:** with Seerr, a user can only remove a title when they are the only requester in Seerr as well as in Discover. Requests made directly in Seerr by someone else now block removal.
- **OMDb:** permanent errors (for example "movie not found" style answers other than the known ones) are no longer asked again on every popup opening. Quota and key errors are still not kept.

## Version 1.4.2.42

Stable release: fixes from the sixth review.

- **Sonarr v5:** a slow lookup that times out is no longer repeated on v3, so calls no longer take up to 30 seconds longer.
- **Update check:** the cached release list and its ETag are stored together, so a concurrent check cannot show an outdated list.

## Version 1.4.2.41

Stable release: a clearer update check.

- **Update check:** the plugin remembers GitHub's answer and asks with an ETag, so repeated checks use fewer requests.
- **Error message:** when the GitHub limit is reached, the Updates tab shows the time it resets, instead of only "HTTP 403".

## Version 1.4.2.40

Stable release with two fixes from the latest bug report.

- **Play button:** a request made with Afspelen is only saved as your own request when the title was actually added. If Radarr or Sonarr already had it, it no longer counts toward your request limit or your right to remove it.
- **Timeouts:** a slow source (TMDB, TVmaze, Seerr, Ombi, the download clients) no longer breaks a whole popup, card or list. Only a real cancellation stops a request now.

## Version 1.4.2.39

Stable release with the fixes of 1.4.2.37 and 1.4.2.38 and one more.

- **Removing requests:** when a title is removed from Radarr/Sonarr, the remembered requests of that title are removed too. Before, an old record stayed behind: it counted for the request limit, could show up again in "My requests" and gave a user with delete rights the right to remove that title again later as "own request".

## Version 1.4.2.38 (beta)

Beta with the rest of the fixes from the sixth review of the plugin (second and third round).

- **Ratings (OMDb):** an error answer such as "Request limit reached!" or "Invalid API key!" is no longer cached for 24 hours; only a real "not found" is. The next time the title is opened it asks again.
- **Cards:** the card text "Already in Radarr/Sonarr" is only used when files are present. A title or season that is only requested keeps "Requested", and the pre-created card is the right variant. The card file name now includes the plugin language, so changing the language no longer plays old cards in the old language.
- **Home and search:** a late Home response no longer overwrites search results (or an error message overwrites them), and a late search response no longer overwrites Home after pressing Home or Back.
- **Library check:** titles in non-Latin scripts (Japanese, Chinese, Russian, Arabic, ...) are no longer all treated as the same title when they share a year, so they are no longer hidden from the extra rows as "in library".
- **Item page:** a temporary error while looking up the item no longer hides the extra rows ("More like this", collection, filmography) until a reload; it is retried. A temporary error while checking the user rights is retried too, so administrators get their remove button back.
- **Network filter:** "Films" for a network that is not a streaming service no longer returns series.
- **Downloads:** completed torrents in qBittorrent and Transmission are marked as done and are no longer linked to a recent request as "queued".
- **Title logo:** a temporary TMDB error no longer caches "no logo" (in memory and for a day).
- **Folder tiles:** a failed or cancelled logo download no longer leaves a temporary file behind.
- **Opening a title:** quickly clicking two titles no longer opens the popup (or navigates to) the first one.
- **Smaller fixes:** Back from a person page refreshes "My requests" and the extra rows; a late "load more" response no longer writes into a row that was replaced; a failed background refresh of a TMDB page no longer starts a new refresh on every request (pause of 2 minutes); the fallback language option `nl-NL` is labelled "Nederlands".

## Version 1.4.2.37 (beta)

Beta with fixes from the sixth review of the plugin (first round).

- **Removing requests:** only an administrator can delete files from disk. A user with the right to delete media can still remove their own request, but never the files, even if the client asks for it. A title that was already in Radarr/Sonarr when someone pressed Request no longer creates a request record for that user.
- **Seasons:** if loading the season list fails, nothing is cached any more and an error is shown. Before, the next click on Request or 4K requested the whole series.
- **Download queue:** an HTTP time-out of one source (SABnzbd, NZBGet, qBittorrent, Transmission, Radarr, Sonarr, TMDB extra page) is no longer treated as a cancelled request, so one slow source no longer empties the whole queue.
- **Web loader:** a failed first load of the channel info is retried after 30 seconds instead of keeping the Discover tile dead for the whole page session.

## Version 1.4.2.36

Stable release with the fixes from the fifth review of the plugin.

- **Removing requests:** users with the right to delete media can only remove their own requests, and only titles nobody else requested. Administrators can remove anything.
- **Next episode:** a TVmaze or TMDB error is no longer cached as "no next episode" for six hours.
- **Caching:** Seerr and Ombi lists fetched just before a new request no longer overwrite the cache with the old list.
- **Sonarr v5:** a write is only retried on v3 after a 404 from v5, so a series or search is never sent twice.
- **Smaller fixes:** a TMDB list without items no longer drops the whole watchlist row; a cancelled request no longer leaves missing cast and genres for others.

## Version 1.4.2.35

Stable release with the fixes from the beta series 1.4.2.33 and 1.4.2.34 (and their reviews).

- **Seerr:** when Seerr is unreachable, the message says so instead of "account not linked".
- **Requests file:** a failed save keeps the old file; if the file cannot be read on load, it is never overwritten until Emby restarts.
- **Season trailers:** resolved as TV, so a cache miss can no longer request an unrelated movie in Radarr.
- **Caching:** Trakt/TMDB watchlist rows, title logos and next-episode lookups are not cached after a temporary error; TVmaze rate limits no longer count as "unknown show" for a week.

## Version 1.4.2.34 (beta)

Beta with fixes from a full review of the plugin.

- **Season trailers:** the request now resolves the series as a TV show, so a cache miss can no longer request an unrelated movie in Radarr.
- **Requests file:** if the file cannot be read on load, it is never overwritten until Emby restarts.
- **Caching:** Trakt/TMDB watchlist rows, title logos and next-episode lookups are not cached after a temporary error; TVmaze rate limits no longer count as "unknown show" for a week.

## Version 1.4.2.33 (beta)

Beta with two small reliability fixes from the review of 1.4.2.32.

- **Seerr:** when the Seerr user list cannot be fetched, the message now says Seerr is temporarily unreachable instead of "account not linked".
- **Requests file:** if saving the request history fails, the old file is kept unchanged (it is no longer overwritten with a copy that could be cut off halfway).

## Version 1.4.2.32

Stable release with fixes from the review of 1.4.2.31.

- **Error messages:** specific messages again (for example "account not linked") instead of the generic text; only unexpected errors are generic.
- **Settings:** saving stays blocked until the settings have really loaded; an unselected profile no longer shows a bogus "not found" entry; a typed http:// or https:// and the scheme list always agree; an empty address is not saved.
- **Dialogs:** the default focus of confirmation dialogs is "No".
- **Downloads:** the Radarr/Sonarr status "unknown" applies per type; release matching on prefix plus separator; a port number is no longer read as an HTTP status.
- **Smaller fixes:** a missing home response no longer breaks the page; a search still running when leaving the page is ignored; the loader retries an empty result after 30 seconds.

## Version 1.4.2.31

Stable release. Collects everything from the 1.4.2.26 to 1.4.2.30 betas, plus the last review fixes.

- **Navigation:** the Android back button closes popups and inner pages (no more start page drawn over Trending or a series popup); selected cast members are visible on phone and TV.
- **Updates tab:** shows the installed version correctly, preselects the newest version for your channel, and asks before installing an older version.
- **Protocol per service:** each service has an http:// / https:// choice (default http) and a warning when a secret is sent over http.
- **Fixes:** popup crash on partly downloaded items; repeated re-rendering on item pages (TV lag); wrong item when a series lookup fails; "My requests" during a Radarr/Sonarr outage; Enter in confirmation dialogs; missing saved profiles shown instead of silently replaced; SABnzbd/NZBGet timeouts; partial Seerr user cache; stale person and search responses; search errors shown.
- **Trending:** the mixed row no longer comes back empty when only a year or sort is set.
- **Paging:** a temporary TMDB error no longer ends a row; the same page is retried.
- **Access:** item lookups by id only return items the user is allowed to see.
- **Libraries:** no unfiltered search when no regular library is available (Live TV recordings stay out).
- **Settings:** saving is blocked after a failed load, so blank values cannot overwrite stored keys and passwords.
- **Privacy:** server paths are removed from download and Arr messages; API error details stay in the log.
- **Downloads:** safer matching of releases to requests; invalid addresses give a readable message; the request history is saved more safely.
- **Caches and retries:** temporary errors are retried; update checks are remembered for 10 minutes after a failure; TMDB rate limits honour Retry-After.

## Version 1.4.2.30 (beta)

- **Trending row:** with only a year or sort selected, the mixed Trending row no longer comes back empty.
- **Library search on Live TV:** when no regular library is available, nothing is searched instead of everything, so Live TV recordings no longer count as "in your library".
- **Settings:** a failed settings load is reported, and saving is blocked until the page is reloaded, so blank values cannot overwrite stored keys and passwords.
- **Path privacy:** download-client and Arr messages have server paths removed before they are shown to users.
- **SABnzbd matching:** a release is only matched to a request when the names really match as a prefix, not on any shared fragment.
- **Downloads:** an invalid address shows a readable message, and a bad address no longer crashes the referrer header.
- **Save safety:** the request history is overwritten in place; if that fails the old file stays.
- **Channel lookup:** a missing Discover channel is remembered for a minute instead of rescanning every time.
- **Caches and retries:** temporary errors in row, cast and loader caches are retried after 30 seconds (15 seconds for the redirect check); a single failed loader request no longer hides the tile redirect for a minute.
- **Logo and observers:** logo checks time out after 8 seconds, and row arrow observers are not left behind on re-render.
- **Fallback colour:** the background colour for folder tiles is checked before it goes into ffmpeg.
- **Admin pages:** the clip for the status page is prepared only for administrators; the admin check and TVDB lookups are logged when they fail.

## Version 1.4.2.29 (beta)

- **Protocol per service:** each service in the settings (Radarr, Sonarr, Seerr, Ombi, SABnzbd, NZBGet, qBittorrent, Transmission) has an `http://` / `https://` choice next to its address. The default is `http://`, as before. A scheme you type in the address field wins. A warning shows when a password or API key is stored over `http://`.
- **Fix: popup crash on partly downloaded items:** the size text used a variable that shadowed the translation function, so the detail popup did not open and the queue polling stopped.
- **Fix: repeated re-rendering on item pages:** the request button was moved on every tick, which kept the page busy (TV lag). It now moves only when needed.
- **Fix: wrong item on request:** a movie with the same TMDB id as a series could be requested when the series lookup failed. A known type is no longer guessed.
- **Fix: "My requests" during a Radarr/Sonarr outage:** requests were hidden and admin status showed "removed". They are now shown, and the admin list shows "unknown".
- **Fix: Enter in confirmation dialogs:** Enter confirmed even when Cancel had focus. Enter now follows the focused button.
- **Updates tab:** asking to install an older version (for example stable while a beta is installed) now asks for confirmation.
- **Settings:** a saved Radarr/Sonarr profile or root folder that no longer exists is shown as "not found" instead of being silently replaced by the first option.
- **SABnzbd / NZBGet:** a timeout on the history or status call no longer drops the whole download list.
- **Seerr:** a partly loaded user list is no longer cached for 10 minutes.
- **Person page and search:** an older response no longer overwrites a newer person page or search result, and search errors are shown.
- **Smaller fixes:** transient errors no longer end a row or stay cached for the whole session; the Emby channel map refreshes after 5 minutes; a logo probe times out after 8 seconds; failed update checks are remembered for 10 minutes; TMDB rate limits honour Retry-After (max 10 s); background images larger than 10 MB are skipped; a wrong-password message needs a real qBittorrent "Fails." or 401; a failed Updater download no longer leaves a temporary file; the queue cache does not keep results from before an invalidation.
- **Less detail to users:** unexpected server errors show a generic message; the details are in the log.
- **Admin-only work:** the clip for the status page is prepared only for administrators.
- **Logging:** a failed TVDB lookup and a failed administrator check are now logged instead of silently ignored.

## Version 1.4.2.28 (beta)

- **Updates tab:** the version list now preselects the newest version for your channel, instead of the version that is running. "Deze versie installeren" therefore no longer installs an older version by accident.
- **Updates tab wording:** "Nu kijken" is now "Nu controleren", and the other update texts use "controleren" too.

## Version 1.4.2.27 (beta)

- **TV:** the actor you have focused in the detail window now shows a clear accent ring, so you can see which actor you are about to open.

## Version 1.4.2.26 (beta)

- **Cast in the detail window:** the tapped actor is marked with an accent border and name until the actor's page opens, so you can see which one was selected.

## Version 1.4.2.25

- **Trending and the other pages inside Discover open again.** Opening a page no longer makes Emby reload the start page over it.
- **Detail window, season picker, quick view and trailer** open without the start page drawn over them.
- **Android back button:** closes an open window first; on a page inside Discover it returns to the start page; on the start page it leaves Discover as normal.
- The temporary diagnostic box has been removed.

## Version 1.4.2.24 (beta)

Beta: the detail window, season picker, quick view and trailer open again without the start page being drawn over them. The plugin no longer adds history steps, because Emby reloaded the start page each time it did. The Android back button is now handled through the app's back command: it closes an open window first, and on pages inside Discover it returns to the start page. Still to be verified on a device. The diagnostic box is still there for now.

## Version 1.4.2.23 (beta)

Beta: Trending and the other pages inside Discover open again. Opening a page no longer adds a history step, because that made Emby rebuild the start page on top of it. Side effect: the back button on those pages goes back as it did before, so it may leave Discover from a page instead of returning to the start page. This will be fixed in a later beta. The diagnostic box is still there for now.

## Version 1.4.2.22 (beta)

Diagnostic beta. The box at the bottom of the screen now also logs which code redraws the start page. This box is temporary.

## Version 1.4.2.21 (beta)

Diagnostic beta. The box at the bottom of the screen now also logs whether the page content element is still the visible one after the history step when a browse page opens. This box is temporary.

## Version 1.4.2.20 (beta)

Diagnostic beta. The box at the bottom of the screen now also logs whether the page content element is still the visible one when a browse page opens. This box is temporary.

## Version 1.4.2.19 (beta)

Diagnostic beta. The box at the bottom of the screen now also logs when a browse page is opened, when its data is requested, and whether it arrived or failed. This box is temporary.

## Version 1.4.2.18 (beta)

Diagnostic beta for the back button. The box at the bottom of the screen now also shows JavaScript errors and failed promises. This box is temporary.

- Back button: no extra history step is added while the back button is being handled.
- Back button: a stray overlay step without a visible overlay no longer blocks the back button.

## Version 1.4.2.17 (beta)

Diagnostic beta for the back button. A small box at the bottom of the screen shows what happens when you press back. This box is temporary.

## Version 1.4.2.16 (beta)

Beta: the Android back button goes back one page inside Discover, and leaves Discover only from the start page.

- **Back button closes the open window first.** The detail window, the season picker, the quick view and the trailer close with the back button.
- **Back button returns to the start page.** "Show all" pages and person pages go back to the Discover start page.

## Version 1.4.2.15 (beta)

Beta: the Android back button closes Discover's windows first.

- **Back button closes the open window.** The detail window, the season picker, the quick view and the trailer close with the back button instead of leaving Discover.
- **Pages inside Discover are unchanged.** "Show all" and person pages still behave as before in this beta.

## Version 1.4.2.14

Fix for 1.4.2.13. The Android back button behaves as before again.

- **Back button restored.** The change in 1.4.2.13 that caught the back button in Discover's windows and pages is removed, because it could leave you stuck. The back button works as it did in 1.4.2.12.
- **Strict mode stays off** on the Discover page script.

## Version 1.4.2.13

The Android back button now closes Discover's own windows and pages before it leaves Discover.

- **Back button closes the open window first.** The detail window, the season picker, the quick view and the trailer close with the back button, instead of leaving Discover.
- **Back button returns from inner pages.** "Show all" pages and person pages go back to the Discover start page. Only the start page leaves Discover.
- **Strict mode removed from the Discover page.** Version 1.4.2.11 enabled strict mode on the Discover page script, which could break parts of the page. It is off again.

## Version 1.4.2.12

Fix for 1.4.2.11, where the settings page could not load.

- **Settings are shown and saved again.** In 1.4.2.11 the settings page stopped while loading, so all fields stayed empty, including the update settings and the version list. The page now loads its settings again.

## Version 1.4.2.11

Fresh-eyes review of 1.4.2.10. Fixes for races, error handling, cache safety, and a few translation and escaping details.

- **Requests are not added twice.** Two people requesting the same title at the same moment no longer both send an add to Radarr or Sonarr. The check and the add now run one at a time.
- **Radarr movie list stays correct while you add movies.** A list fetched while a movie was being added is no longer stored over the newer state.
- **Sonarr v5 writes are not repeated on v3.** A failed add or change on v5 is no longer sent again to v3 when v5 did answer. Only missing v5 endpoints and connection failures fall back to v3.
- **Error messages no longer show server responses.** Radarr, Sonarr, Seerr and Ombi error bodies are written to the diagnostics log; the message shown in Discover has the status and a short text only.
- **Play-triggered requests are always counted.** If the TMDB details fail after a request started from Play, the request is still stored and counts toward the limit.
- **IMDb scores: a failed lookup is retried.** A TMDB error is no longer remembered for seven days as "no IMDb id".
- **IMDb dataset: a bad download does not replace the good file.** The new file is checked before it replaces the old one, and the scores are loaded as one consistent set.
- **Cache cleaner and statistics survive a file disappearing.** A file that is removed while the cache is being measured counts as zero bytes instead of stopping the clean-up.
- **Web client loader: no double apply.** Applying the loader from a settings save and from the background check is now serialised.
- **Update download is size-limited.** An update larger than 64 MB is refused before it is kept in memory.
- **Lookup cache keeps lookups in progress.** When old entries are dropped, finished lookups go first.
- **Settings page: safer text.** Language names and person ids are escaped in the settings and Discover pages.
- **Dates and names follow the interface language.** Discover now uses the locale of the chosen language for dates and language names, not only Dutch, German and Norwegian.
- **More texts are translatable.** The audience label, the "clip not ready" message and the missing-font message now come from the language files.
- **Clean-up.** Unused code removed (an old language constant, an unused note, an unused setting flag and an unused DTO). Outdated comments about the loader setting corrected. The settings page script now starts in strict mode.

## Version 1.4.2.10

- **Most texts are now translated.** About 240 texts that were English in most languages (admin notices, log messages, row and error texts) now have a translation in cs, da, de, es, fr, it, ja, nb, pl, pt-br, ru, sv, zh-cn and zh-tw. Brand names and a few technical terms stay in English on purpose.
- **Plugin settings are copied before they are changed.** Background tasks no longer briefly see half-changed settings, and a failed save leaves the settings as they were.
- **The browser loader gets a new cache stamp when it changes.** The stamp is taken from the loader's contents, so a reinstall of the same version with a changed loader loads the new file in browsers.

## Version 1.4.2.9

A second review pass on 1.4.2.8. Fixes for races, a few security details and leftovers.

- **Series list stays correct while you add series.** A list that was fetched while a series was being added could drop that series again, so it vanished from "Recently added" until the next refresh. Now a stale list is not stored at all.
- **Adding two series at the same time no longer loses one.** The series cache is updated in one step.
- **Updates only download from GitHub.** The download address must start with https://github.com/. The SHA-256 checksum comes from the same GitHub response as the file, so it protects against a damaged download, not against a tampered release.
- **Request limit is counted without a gap.** A request is stored and its reservation released in one step, so it is never counted twice for a moment.
- **IMDb ratings file.** A file that cannot be read is not parsed again on every request, and a half-downloaded file is removed.
- **More texts follow the language.** The "Trending" and "Search results" row titles, the SABnzbd and ffmpeg messages, the plugin configuration message and two messages on the settings page are now translatable.
- **Quieter browser console.** The loader no longer writes to the browser console on every page; use the debug helper for details.
- Removed unused row titles from the code.

## Version 1.4.2.8

A review pass over the whole plugin. Security fixes first, then correctness, then the wording.

- **Security: an update is refused when GitHub gives no checksum.** The installer used to check the file header and size only when the release had no SHA-256 digest, so an older version without one could be installed unchecked. Now the install stops with "Nothing was changed" unless the SHA-256 matches.
- **Security: the TMDB connection test always checks certificates.** With "Accept self-signed certificates" on (for a local Radarr or Sonarr), the TMDB test also skipped certificate checks, so the API key could go over an unverified connection. TMDB calls now always use normal certificate checking.
- **Request limit can no longer be passed by sending several requests at once.** The check and the count of a request now happen in one step, so five requests sent together no longer all get through a limit of two. Applies to direct Radarr/Sonarr and Ombi requests, and to requests from the play button.
- **Decimal separator follows the language.** Czech, Danish, Spanish, French, Italian, Polish, Portuguese (Brazil), Russian and Swedish showed a dot; they now use their own separator.
- **Error messages follow the language.** The SABnzbd, TMDB, MDBList, update and card-clip error messages were in Dutch or English for every language. They are now translatable texts.
- **Missing translations filled in.** Admin-only notices, the Emby and "yes" labels, the "script already active" message and the decimal separator were missing in several languages and showed English. A blank word in log lines now shows "-".
- **A newly requested series shows up at once.** The series cache could drop a series that was requested while the list was being refreshed, so a second click sent a duplicate request. Refreshes that overlap a change are now discarded.
- **Sonarr v5 is only remembered as missing on a 404.** A temporary error no longer switches Discover to the v3 API for an hour.
- **Download status is not guessed.** When the status of NZBGet cannot be read, the pause and speed state is no longer shown as if it were known.
- **Web client patch is only rewritten when something changed.** The loader tag keeps its cache stamp within the same version, so the index.html file is no longer rewritten on every start.
- **A failed settings save no longer leaves the in-memory settings different from the saved ones.** This applies to the first-start loader setting and to the old-card cleanup marker.
- **"Clear cache" keeps the folder tiles.** Emby still points to them, so clearing the cache used to leave broken images. They are now kept, as the code comment always said.
- **News has its own colour on tiles.** The News genre on series tiles fell back to black.
- Removed unused code (an old peek helper, a language-culture helper, a translation coverage helper, an unused next-episode lookup and its cache) and the debug messages in the browser console.

## Version 1.4.2.7

- **Every genre tile gets its own picture.** Many genre tiles (Comedy, Crime, Drama ...) showed the same backdrop, because each genre picked its picture independently. The tiles now share one selection per list: each genre takes the first of its top titles' backdrops that no earlier genre uses (a duplicate is only allowed when all of them are taken). The new pictures are generated automatically.
- **Requests are validated.** Requesting or removing a title now needs a type of "movie" or "tv" and a valid TMDB id, and an empty request gets a short "Invalid request." message instead of an error.
- **A few null-checks** around the genre pictures, so an empty TMDB answer no longer breaks the genre tiles.

If you like Discover, you can support it here: https://ko-fi.com/mrmuiz

## Version 1.4.2.6

The stable release of the genre filter from the 1.4.2.3–1.4.2.5 betas, with a bit of polish.

- **A genre filter on every browse page where it makes sense.** The pages with the Type / Year / Score / Language bar now have a Genre dropdown: Trending, Upcoming movies, Upcoming series, and the studio / network / streaming-service pages (Netflix and the like), next to Popular which already had it. Pick a genre and the page is fetched again for that genre only, so the results stay full instead of being thinned out. Trending (and the provider pages) mix films and series, and TMDB keeps separate genres for the two (Action is "Action & Adventure" for series), so the list is merged by name and each choice is applied with the right id per kind; a genre that exists for only one of the two returns nothing on the other. Search is left as is — TMDB does not allow a genre filter together with a text search.
- **No more "The page at file:// says" above the confirmations.** The install, restart and clear-cache buttons on the settings page used the browser's native confirm(), which Emby for Android frames with that file:// header. They now use a small in-page confirmation in the Discover style, with Escape to cancel and Enter to confirm.

## Version 1.4.2.5 (beta)

- **A genre filter on every browse page where it makes sense.** The pages with the Type / Year / Score / Language bar now have a Genre dropdown: the streaming/studio/network pages (Netflix and the like), and the full-screen rows — Trending, Upcoming movies, Upcoming series — next to Popular, which already had it. Pick a genre and the page is fetched again for that genre only, so the results stay full instead of being thinned out. For Trending (which mixes films and series) and the provider pages, TMDB's separate film/series genres (Action is "Action & Adventure" for series) are merged by name and each choice is applied with the right id per kind; a genre that exists for only one of the two returns nothing on the other. Search is left as is — TMDB does not allow a genre filter together with a text search.
- **No more "The page at file:// says" over the confirmations.** The install, restart and clear-cache buttons on the settings page used the browser's native confirm(), which Emby for Android frames with that file:// header. They now use a small in-page confirmation in the Discover style instead.

## Version 1.4.2.2

A small follow-up to 1.4.2.1 with one visible fix and some tidying.

- **The status of a series on the card now follows your language.** "Returning", "Ended", "Canceled" and the rest were still translated only into Dutch and German; every other language saw the English word on the card. They now use the same sixteen-language list as the info block in the popup, so a French viewer reads "Terminée" and a Spanish one "Finalizada". Dutch and German are unchanged.
- Fix: on the request-management page, arming the delete button showed the raw template `Delete "{0}" from {1} AND delete its files from disk?` with the braces visible, because the button text was filled without its values. It now reads a short "Press again to confirm", while the full question stays in the message that pops up.
- Cleanup: removed code and texts that were no longer used — an old way of putting request badges on an actor's filmography (replaced long ago), two unused helper methods, an unused constant, and a few orphaned translation keys.
- Cleanup: removed the inert "channel tiles" escape hatch. It was meant to let the channel open with the plain tiles once without turning Discover off, but the button that switched it on never existed, so nothing used it. The setting to turn the whole redirect on or off already covers this.

## Version 1.4.2.1

**Security: in Seerr mode a request from an unmapped user was sent as the administrator.**

When Discover requests through Seerr (Jellyseerr/Overseerr), it sends the request with the requesting user's Seerr identity so that Seerr applies that user's approval rules, request quota and 4K permission. If the Emby user could not be matched to a Seerr user, the request was instead sent with no user at all — that is, as the owner of the Seerr API key, the administrator.

The effect: any signed-in Emby user whose account was not linked in Seerr had their requests made as the admin. They were auto-approved, counted against no one's quota, and could ask for the 4K version. The user does not control whether their account is linked, so this happened silently wherever an Emby account was missing from Seerr — a common situation.

A request from a user who cannot be matched to a Seerr user is now refused, with a message asking them to have the administrator link their account in Seerr. An administrator is the owner of the key, so an administrator's own request still goes through. A user who is correctly linked notices no change.

This only affects setups that request through Seerr; Ombi and direct Radarr/Sonarr are unaffected.

## Version 1.4.2.0

The first stable release since 1.4.1.1. It gathers the work of the three betas that followed (1.4.1.2, 1.4.1.3 and 1.4.1.4); each of them is described in full further down. The short version:

**Discover speaks the viewer's language**

Since 1.4.1.0 the channel's item names are translated, but the browser script still recognised Discover's own items by their Dutch, German or English name. In the other thirteen languages it therefore no longer recognised them: the Play button was not renamed, the ✓/⏳ status was missing, the duplicate request tile stayed visible and the season card did not load. In the worst case requesting a season could add a completely unrelated film to Radarr. The server now tells the browser what kind of item it is, derived from the id the channel handed out, so no language can break it.

On top of that, five tables of text still lived in the code with a column for Dutch, English, German and Norwegian: the labels of the info block in the request popup, the names of languages and countries, the status words of a series and a film, six qBittorrent messages, and the names of genres. Those are in the language files now, translated into all sixteen languages. Genre names follow TMDB in the viewer's language, release dates and age ratings come from the country that belongs to the chosen language instead of always the United States, and dates are written the way that language writes them.

**Four crashes in the browser**

A local variable named `t` shadowed the translation function in four places, which threw a `TypeError` every time that code ran: the button kept saying "Requesting…", "Available"/"Requested" never appeared, the request badges in an actor's filmography were missing, and the "+" buttons on a film collection did nothing.

**Two ways the plugin could damage something**

- Writing the web client's `index.html` deleted the file first and then moved the new one into place. If that move failed, the web client was gone for every user. There is a one-time backup now (`index.html.discover-bak`) and an atomic replace, with the backup restored if anything still goes wrong.
- Title folders in the channel were left empty after Emby's "Refresh Internet Channels", because the plugin threw an error for every folder during that background crawl and Emby stored the empty result.

**Private things stay private**

The settings page and the diagnostics report could be opened by anyone who was signed in and knew the address. Both now check for an administrator. `/Discover/Status` likewise handed the activity log (which contains user names), server paths and counters to every logged-in user; those fields are filled for administrators only. Emby itself never handed the stored keys to a non-administrator, so no key was ever readable — but the pages should not have been building those screens at all.

**Much less load with many users**

The loader asked the server something every three seconds on every page of every user, IMDb scores were fetched one request per poster, and OMDb, MDBList and TMDB detail lookups ran once per viewer instead of once per title. All of that is now shared, batched or slowed down to a sane interval, every memory cache has an upper bound, and the page observer no longer walks the whole document on every change — which is what made the remote lag on a TV.

**Requests**

- Pressing Play twice sent two requests and counted both against the limit; the same title from the same user is one request for half a minute. A playback event without a user went past both the block list and the limit, and now falls back to the user of the session.
- A request limit above 50 silently did nothing; it now works up to 500.
- When fetching the Seerr user list failed, an empty list was cached for ten minutes, and every request in that window was sent as the owner of the API key, bypassing Seerr's own limits and approval. A failed fetch is no longer cached.
- A season without a description stayed empty unless Sonarr already knew it.
- Every Sonarr call was made twice on Sonarr v4, because the plugin tried Sonarr v5's `/api/v5` before each v3 call. The answer is remembered now.

Everything else, including the page name changes, is listed under the three beta entries below.

## Version 1.4.1.4 (beta)

- **The settings page and the diagnostics report are for the server owner only.** A plugin page can be opened by anyone who is signed in and knows the address, and both pages then rendered what only the owner should see: the settings hold the TMDB, Radarr, Sonarr, Seerr and MDBList keys plus the list of users, and the report names the Emby version, the operating system, which services are configured and who can see the channel. Both pages now check for an administrator and show a single line instead. Emby refuses to hand the stored settings themselves to anyone but an administrator, so the keys were never actually readable — but the page should not be building that screen at all, and the report was assembling genuinely private information.
- **Discover speaks the viewer's language everywhere now, not in three languages.** Five tables of text still lived in the code itself, with a column for Dutch, English, German and Norwegian — so for the other twelve languages they could only ever be English. It was the seventeen labels of the info block in the request popup (Original title, First aired, Seasons, Runtime, Release dates, Original language, Production countries, Created by, Director, Network, Studios and the rest), the names of twenty languages and twenty-five countries, the status words of a series and a film (Returning, Ended, Released, Post-production...), six messages from qBittorrent, and the names of all genres. They are keys in the language files now, and translated into all sixteen languages. Genre names follow what TMDB itself returns in the viewer's language, with the checked Dutch and German names still taking precedence. Dates outside Dutch and German use the long date of their own culture, so Japanese reads 2026年11月23日 where it used to read November 23, 2026.
- Fix: **the two info blocks on an item page could disagree.** "Original language" and "Production country" next to the poster came from .NET's English name list while the popup used its own, so one block said Dutch and the other Nederlands. Both read the same list now.
- Fix: **release dates and age ratings came from the United States for thirteen languages.** The plugin only knew which country to use for Dutch, German and Norwegian; it now derives the country from the chosen language, so Spanish gets Spain, Japanese gets Japan, and Brazilian Portuguese gets Brazil.
- Fix: **a season without a description stayed empty unless Sonarr already knew it.** TMDB often has a season description only in English; the plugin does fetch that as a fallback, but the fallback was tied to the hourglass marker, which only appears for seasons already in Sonarr. Every season without text now gets it.
- Fix: **pressing Play twice sent two requests** and counted both against the per-user limit. The same title from the same user is one request for half a minute. Related: a playback event that arrives without a user went past both the block list and the request limit; it now falls back to the user of the session, so a blocked user stays blocked.
- Fix: **every Sonarr call was made twice on Sonarr v4.** Some calls need Sonarr v5's `/api/v5` and fall back to `/api/v3`, but the plugin tried v5 again before every single call. Whether this Sonarr has v5 is now remembered for an hour, and forgotten when the Sonarr settings change.
- Fix: the "series without a tmdbId" line in the log counted nearly every series in Sonarr, because its condition hung off the wrong check.
- Change: page names bumped (`discoverconfig1121`, `discoverconfigjs1402`, `discoverstatus1081`, `discoverstatusjs1109`).

## Version 1.4.1.3 (beta)

- Fix: **title folders in the channel were always empty** ("No items found", no Request/Trailer tiles) after Emby's "Refresh Internet Channels". The plugin threw an error for every title and season folder in that background crawl, and Emby kept those folders as empty. They are now built normally (without the extra per-title TMDB call during the background crawl), and the channel's data version changed so folders that were stored empty are read again.

- The plugin-resource line on the Discover page shows its real text again for a non-administrator who has diagnostics switched on. In 1.4.1.2 it moved into the administrator-only part of the status, where it said "unknown"; it is a fixed translated line without paths or names, so everyone may see it.

## Version 1.4.1.2 (beta)

A full re-read of the plugin with many users in mind. Twenty-two findings, all fixed in this one release.

**Four crashes in the browser**

A local variable named `t` shadowed the translation function `t()` in four places, which made the code throw a `TypeError` every time it ran. Visible effects: after a successful request the button kept saying "Requesting…" until you reloaded the page, "Available"/"Requested" never appeared, the administrator's cancel button kept an untranslated label, the request badges in an actor's filmography were missing, and the "+" buttons on a film collection in the popup did nothing.

**Discover works in every language again, not just three**

The browser script recognised Discover items by their displayed name, with Dutch, German and English hardcoded. Since 1.4.1.0 those names are translated, so in the other thirteen languages the plugin no longer recognised its own channel items: the Play button was not renamed, the ✓/⏳ status was missing, the duplicate request tile stayed visible and the season card did not load. In the worst case a season tile fell through to a title search that tries movies before series, so requesting a season could add a completely unrelated movie to Radarr (TMDB ids for movies and series overlap).

The server now tells the browser what kind of item it is, derived from the id the channel itself handed out. That is language-independent, and the browser no longer guesses from words. Three related fixes:

- The ✓/⏳ marker moved behind the title in an earlier version (so it would not affect sorting) but was still only stripped from the front, which made every already-requested title fall back to a title search.
- `/Discover/Resolve` accepts the kind of item and no longer tries a movie first when the browser already knows it is a series.
- Cached TMDB lists now record whether they hold series. This was derived from the cache key, which missed series genre lists (`gt_18`) and network lists, so a series opened through a genre or network tile was reported as a movie.

**index.html can no longer disappear**

Writing the web client's `index.html` deleted the file and then moved the new one into place. If that move failed — permissions, a virus scanner holding the file on Windows, Emby being stopped at that exact moment — the web client was gone for every user, with no way back except reinstalling it. The plugin now keeps a one-time backup (`index.html.discover-bak`) and uses an atomic replace, with the backup restored if anything still goes wrong. The stored request list is written the same way.

**Less load with many users**

- The loader script asked the server every three seconds, on every page of every user, whether one setting was on, and kept doing so in background tabs. That is now once a minute, and not at all in a hidden tab. Opening the channel still reads the setting fresh, so the switch works as immediately as before.
- IMDb scores were fetched one request per poster: sixty posters meant sixty requests per user, each looking up an IMDb id at TMDB. They now go in groups of 25, and the server looks up each id only once even when many viewers ask at the same time.
- OMDb, MDBList and the TMDB detail lookups now do one fetch per title instead of one per viewer. With twenty people opening the same popup, that is the difference between one and twenty calls — and the free OMDb key allows a thousand a day.
- All memory caches are now bounded. They checked their expiry when read but never removed anything, so expired entries stayed until Emby restarted.
- A movie request no longer throws away the whole Radarr and Sonarr cache; the new movie is added to it, the way series requests already did.
- The browser no longer re-reads the entire library index every five minutes, but every thirty, with an upper bound.
- The diagnostics page no longer fires one request per user simultaneously; it goes eight at a time.
- Genre, studio and network tiles get the same shared time budget the main folders already had, so a cold cache no longer makes Emby wait minutes.
- Finishing a series request polls Sonarr for up to 90 seconds; at most two of those now run at once.
- The page observer no longer walks every text node on every single DOM change, which is what made the remote lag on a TV.

**Privacy and limits**

- `/Discover/Status` returned the activity log (which contains user names), server paths and the counters to every logged-in user. "Show diagnostics" only hid that in the screens. Those fields are now only filled for administrators; the texts, the language list and the display settings stay available to everyone, because the pages need them.
- A request limit above 50 silently did nothing: the server kept 50 requests per user and counted the limit from that list. It now keeps as many as the limit needs, up to 500.
- When fetching the Seerr user list failed, an empty list was cached for ten minutes, and in that window every request was sent as the owner of the API key — bypassing Seerr's own limits and approval. A failed fetch is no longer cached.

**Smaller things**

- The status page judged the loader line by matching Dutch words, so in any other language the verdict disappeared; the server now sends that verdict as a fixed code.
- Leftovers from the language conversion removed (dead `uiLanguage`, `languageText`, `setLanguage`, `translateEvent`), the "automatic" TMDB language now shows the right culture code for all sixteen languages instead of `en-US`, and the last hardcoded Dutch labels in the request and cancel buttons are gone.
- `DiscoverStrings.Reload()` could throw a `NullReferenceException` in a reader that happened to be in between; the table is now handed out instead of read from the field.
- The activity log keeps 200 lines instead of 30 — with several people on the server a problem used to scroll out of view within seconds.
- Change: page names bumped (`discoverui1156`, `discoveruijs1459`, `discoverbuttonjs1440`, `discoverconfig1120`, `discoverconfigjs1401`, `discoverstatus1080`, `discoverstatusjs1108`).

## Version 1.4.1.1

- Fix: **the Discover page did not open** and the tile fell back to the channel tiles. The page asked for its own script under a name the plugin no longer registered (`discoveruijs1456` against 1457), so the script was never found and the page stayed empty. One file was missed when the page names were bumped in 1.4.0.25.
- The build now checks that every page name used in the HTML and JavaScript is actually registered, so this cannot happen again unnoticed.
- Change: page names bumped (`discoverui1155`, `discoveruijs1458`).

## Version 1.4.1.0

**Discover speaks 15 languages**

Nederlands, English, Deutsch, Norsk, Español, Français, Italiano, Português (Brasil), Polski, Svenska, Dansk, Čeština, Русский, 简体中文, 繁體中文 and 日本語.

The plugin follows the language of your Emby server, or you pick one under *Plugin language*; with "Follow Emby server language" each viewer sees the Discover page in the language of their own Emby app. The list is built from the languages that are actually installed and shows a small flag next to each one, drawn by the plugin itself (no emoji, so it also works on Windows, and nothing is fetched from outside).

**Under the hood: one place for every text**

All 845 texts now live in language files (`Lang/*.json`) under a key, instead of being written out per language in the code. That matters for three reasons:

- The **recent activity list on the status page** is now produced by the server in the language of whoever is looking, instead of being translated back from Dutch in the browser with 218 regular expressions. A reworded message can no longer quietly break a translation.
- Adding a language is **one file and no code change**. A file carries its own name ("Italiano") and appears in the settings by itself.
- You can **add or correct a language yourself** without waiting for a release: drop a `.json` file in the `discover-languages` folder next to the plugin data (for example `es.json` to fix a word, or `fi.json` for a new language). Those files win over the ones shipped in the plugin. Send a good one in and it goes into the next release — see the README.

The ~210 diagnostic lines on the status page are translated into Dutch, English and German; in the other languages they stay English, which is also the language to paste on the forum.

**Settings page**

- The **user list** no longer grows into one endless column. It is laid out in columns, scrolls once it gets long, and has a search box above it with a counter ("12 of 14 may request"). With a search term, *Allow everyone* and *Allow no one* only apply to the users you see.
- Picking another plugin language now changes the page right away, before saving.
- The language list and the theme-colour dropdown follow Emby's light and dark theme instead of being dark either way.
- Texts that sit in the page as plain HTML are English now; they are replaced by the chosen language as the page loads.

Known gap: the confirmation clip exists in Dutch, English, German and Norwegian. The twelve new languages get the English clip for now.

- Fix: Emby's own dropdown arrow no longer sits next to the new language list, and the list uses the full width of the field.
- Change: page names bumped (`discoverui1154`, `discoveruijs1457`, `discoverbuttonjs1439`, `discoverconfig1119`, `discoverconfigjs1400`, `discoverstatusjs1107`).

## Version 1.4.0.24

- New: **Background photo on the Discover page** can be switched off, under *Appearance*. That is the large photo behind the page which changes along with the title you are on. Off gives a calm, plain background and saves loading work on a TV. Emby's own "Backdrops" display setting still applies on top of this, as before.

**From a full review of the plugin**

- Fix: the **recent activity list on the status page** was still largely Dutch for English and German users. All 214 lines the plugin can write are translated now (the table went from about 50 entries to 218), so the report you copy from the status page is in your own language from top to bottom.
- Fix: requesting **only the specials (season 0)** through Ombi requested the whole series instead. Season 0 is now sent like any other season, and a request without a valid season gives a clear message instead of quietly requesting everything.
- Fix: two Radarr/Sonarr error messages ("no quality profile found", "no root folder found") were Dutch for everyone; they follow the Discover language now.
- Fix: the web client loader line on the status page said `uit` in every language when the loader had not run yet; it now says off/aus like the other values.
- Fix: a damaged or unexpected channel item id no longer raises a raw parse error but gives a readable "Unknown Discover item" message.
- Fix: **Maximum cache size** ignored the folder tiles, while the size shown on the status page counted them. The tiles are still never deleted (Emby points at them), but their bytes now count towards the limit, so the setting and the reported size agree.
- Change: the request button script kept four timers running on every Emby page for the whole session. Two of them are merged, and all of them now pause while the browser tab is in the background, so an idle tab costs nothing. On a TV nothing changes.
- Change: page names bumped (`discoverui1153`, `discoveruijs1456`, `discoverbuttonjs1438`, `discoverconfig1113`, `discoverconfigjs1394`, `discoverstatusjs1105`).

## Version 1.4.0.23

- New: **Ombi** can now be used as the request service, next to Radarr/Sonarr and Seerr. Pick it under *Requests > Request through*, fill in the URL and the API key from Ombi's *Settings > Configuration > General*, and press **Test connection**. Movies, series and single seasons are requested through Ombi's own API, and the request status fills the marks on the Discover page and the channel.
- Note on Ombi: through an API key Ombi cannot request on behalf of another user, so every request arrives under the owner of the key with the requester's name added as a label. Ombi's per-user quotas therefore do not apply per person, and Discover's own request limit stays in effect instead.
- Note on Ombi: Ombi has no queue the plugin can read, and deleting a request does not remove the title from Radarr or Sonarr. Choose **Ombi + Radarr & Sonarr** and fill those in as well, and Discover uses them for the titles already in your library, the download progress and cancelling a request.
- Change: page names bumped (`discoverconfig1112`, `discoverconfigjs1393`, `discoverstatusjs1104`).

## Version 1.4.0.22 (beta)

- Fix: playing a season request card now submits only that season to Sonarr or Seerr.
- Fix: the cached Discover item cleanup remains eligible for retry if deleting any item fails. This beta retries cleanup even if 1.4.0.21 had already recorded it as complete.
- Fix: availability notifications are only marked delivered after successful sending; if delivery fails for some active sessions, those sessions are retried without resending to sessions that already received the message.

## Version 1.4.0.21 (beta)

- Fix: **cards that Emby had already cached before 1.4.0.20 kept the old `Tmdb` id** and so still showed up in "Continue Watching" (and picked up the playback position of library movies, even of movies that were removed). Three minutes after Emby starts, Discover now removes all cached Discover channel items (lists and cards) once and starts a channel refresh, so the lists are rebuilt with the new id. They are only a cache of the channel. Your library, your requests and your settings are not touched.

## Version 1.4.0.20 (beta)

- Fix: after you stopped a movie from your library halfway, **"Continue Watching" also showed the Discover request cards of that movie**. Emby shares the playback position between items with the same TMDB id. Discover items now store their TMDB id under their own name (`DiscoverTmdb`), so they no longer share anything with your library. Emby re-reads the cached cards automatically (cache version bumped).
- Fix: Emby's built-in **"Refresh Internet Channels"** task crawled the whole Discover channel (every list, title and season, thousands of TMDB requests, timeouts and rate limiting). The title and season folders are now skipped when Emby opens them in the background without a user (no TMDB requests for them any more).
- Change: the log line `Discover: channel opened ...` now also shows the user id (0 = Emby itself), which helps to see what triggers a request.
- Fix: since 1.4.0.17 the **recent activity list on the status page** showed English lines instead of your Discover language (the status page translates these lines itself, and the English rewrite broke that). The lines are back to their original form and are translated again. The Emby log itself stays in English.
- Fix: card clips: Discover now uses the ffmpeg that **Emby itself is set to use** (Emby Settings > Transcoding) before it searches for one. On some Linux installs the default `/opt/emby-server/bin/ffmpeg` cannot be started by the plugin ("No such file or directory") and the fixed confirmation clip was used instead.
- Change: the remaining Dutch texts (ffmpeg errors, the "API key rejected" message, two row titles) are now English or follow the Discover language.
- Change: page names bumped (`discoverui1152`, `discoveruijs1455`, `discoverbuttonjs1436`).

## Version 1.4.0.19 (beta)

- Fix: requesting some series through Sonarr failed with "This series has no TVDB id" (for example *Thunderbirds: The Anniversary Episodes*), because TMDB does not list a TVDB id for them. Discover now asks Sonarr to find the series itself (by TMDB id, IMDb id, then title and year) before giving up.
- Change: when the series really is not on TheTVDB, the message now says so ("This series is not on TheTVDB, so Sonarr cannot add it").
- Fix: in the Emby app on phones the red/green messages ("Failed: …", "Requested") fell behind the bottom menu bar (Start, Search, Downloads, Live TV). They now appear above it.
- Change: page names bumped (`discoverui1151`, `discoveruijs1454`, `discoverbuttonjs1435`).

## Version 1.4.0.18 (beta)

- Fix: **qBittorrent 5.2 and newer**: the login always failed ("login failed, check username and password"), even with the right password. qBittorrent 5.2 answers a successful login with "204 No Content" instead of "Ok."; Discover now accepts both.
- New: optional **API key** for qBittorrent 5.2+ (qBittorrent: Options → WebUI → API Key). When filled in, Discover uses it instead of username and password, so no login is needed at all.
- Fix: when qBittorrent has temporarily banned the IP after failed logins (HTTP 403), Discover now says so instead of "check username and password".
- Fix: after a failed qBittorrent login, Discover waited a few minutes before trying again even when the username or password had been changed. The pause now only applies to the same credentials.
- Change: page names bumped (`discoverconfig1111`, `discoverconfigjs1392`).

## Version 1.4.0.17 (beta)

- Fix: **qBittorrent** login failed ("login failed, check username and password") when the username or password contained symbols. The login form is now encoded explicitly as UTF-8 with strict percent-encoding, so every character reaches qBittorrent exactly as typed.
- Fix: error messages of the qBittorrent, Transmission and NZBGet connection (login failed, wrong password, no valid response, …) were always Dutch; they now follow the Discover language.
- Change: no more hard-coded Dutch in the server code. Messages shown to users (errors, channel texts, status page) follow the Discover language (Dutch, English, German); log and diagnostics lines, and the API route descriptions, are now in English.
- Docs: README explains how to make the web client folder writable on native (non-Docker) Linux installs.

## Version 1.4.0.16 (beta)

- Fix: closing the trailer by clicking next to it only hid the video; the sound kept playing. Closing (X, click outside, Back, leaving the page) now really stops the trailer.
- Fix: **Chromecast with Google TV** and other Android TVs (e.g. Philips) were not recognised as a TV when they don't say "Android TV" in their user agent: the popup and posters were far too big and fell off the screen. Android devices without touch screen and mouse (remote only) now get the TV layout.
- Fix: on a TV the remote can now reach the row titles (such as "Upcoming movies ›") to open the full list.
- Change: page names bumped (`discoveruijs1453`, `discoverbuttonjs1434`).

## Version 1.4.0.15

- Change: the **Previous versions** list looks like the theme colour list: larger, with white text on a dark field, easy to read in both themes.
- Change: page names bumped (`discoverconfig1110`, `discoverconfigjs1391`).

## Version 1.4.0.14

- Fix: **Check now** and **Change time** hardly looked like buttons in the light theme, because the update box had the same grey. The box now has a thin border and no fill.
- Fix: the version list always opens on the installed version (or on the new version when there is an update).
- Change: page names bumped (`discoverconfig1108`, `discoverconfigjs1389`).

## Version 1.4.0.13

- Fix: the version list was always dark, also with a light theme. It now uses Emby's own select and follows the theme.
- Change: the version list is now called **Previous versions**, with an **Install this version** button.
- Change: the release notes moved into the update box, under the buttons, as a **What's new in …** section that is closed by default and scrolls when the notes are long.
- Fix: the **Check now** button could switch to Dutch after a check.
- Change: page names bumped (`discoverconfig1107`, `discoverconfigjs1388`).

## Version 1.4.0.12

- New: **Install another version** (Updates tab): a list of all versions on GitHub (also older ones and betas, with their date) to go back one or more versions, or to a beta. Versions before 1.4.0.10 are marked "no updater": from those, updating again is manual. Below the list, a **What's new** box shows the release notes of the chosen version.
- Change: release builds keep the pre-release setting you chose on GitHub.
- Change: page name bumped (`discoverconfigjs1386`).

## Version 1.4.0.11 (beta)

- Updates moved to their own **Updates** tab; the tab gets a green dot when a new version is available.
- Change: page names bumped (`discoverconfig1105`, `discoverconfigjs1386`).
- Also a test release for the new update function. Published as a pre-release, so only servers with "Include test versions (beta)" see it.

## Version 1.4.0.10

- New: **Updates from GitHub** (General tab). Discover checks daily (04:00, scheduled task "Discover Media: check for updates") for a new release and shows it on the settings page with an **Update** button. The download is checked against GitHub's SHA-256, the old DLL is kept as `.bak`, and a **Restart Emby** button activates it. **Change time** opens the scheduled task to pick your own time(s). Options: include test versions (beta / pre-releases), install automatically, and then restart Emby automatically as soon as nobody is watching (waits up to 3 hours).
- Fix: in **Firefox** (Android) the tile "Discover Media" on the home screen opened the channel tiles instead of the Discover page. The loader now also checks every second whether the route just went to the channel, as a safety net next to the Navigation API.
- Fix: on phones the season buttons of an announced season ("coming soon") were cut off ("Season 2..."), and "Choose a season to request" was squeezed into one column. The tag now sits on its own line under the season name.
- Change: an announced season without a date now says "TBA" instead of "coming soon".
- Change: page names bumped (`discoverui1150`, `discoveruijs1451`, `discoverconfig1101`, `discoverconfigjs1381`).

## Version 1.4.0.9

- Fix: libraries are no longer skipped because of their **name** (for example a normal TV library called "Recorded TV"). Only libraries of type Live TV are skipped; Live TV recordings elsewhere are still recognised per episode.
- New: **Accept self-signed certificates** (Requests tab, off by default). For Radarr, Sonarr, Seerr, qBittorrent, Transmission, NZBGet and SABnzbd over https with a certificate that does not validate, for example a self-signed one or a connection by IP address. Only affects these services, never TMDb or other internet sources.
- Fix: the error messages of **Test connection** were always in Dutch; they now follow the language setting. A certificate error now also points to the new option.
- Change: page names bumped (`discoverui1149`, `discoveruijs1450`, `discoverbuttonjs1433`, `discoverconfig1098`, `discoverconfigjs1377`).

## Version 1.4.0.8

- New: **Minimum availability** for Radarr (Requests tab): *Announced*, *In Cinemas* or *Released* (default, as before). Administrators can also choose it per movie: a small selector next to Request in the popup (web client, Radarr mode, movies not requested yet).
- Fix: **Live TV recordings** (OTA/DVR) no longer count as "in your library". Discover now only looks in the normal movie and TV libraries when it checks whether a title or season is already there (Open in Emby, owned seasons, owned-by-actor rows, the Request button on Emby's pages), so a recorded series can still be requested from Sonarr. Libraries of type Live TV, or named Recordings, are skipped, and episodes that Emby lists as Live TV recordings do not mark a season as "In library" (in the season picker on Emby's pages and in the popup), also when the recordings sit in a normal TV library.
- Change: page names bumped (`discoverconfig1097`, `discoverconfigjs1376`, `discoverui1148`, `discoveruijs1449`, `discoverbuttonjs1432`).

## Version 1.4.0.7

- Fix: the **"Requested" confirmation clip** was always in Dutch ("Aangevraagd ... verstuurd naar Radarr of Sonarr"), also on an English server. Apps that play the clip themselves (for example the Emby iOS app) show it when the request card could not be made. The clip now exists in **English, Dutch, German and Norwegian** and follows the plugin language. The text no longer mentions Radarr/Sonarr (it was wrong in Seerr mode).
- Fix: the name of the request clip in the apps ("Aangevraagd") now follows the plugin language too.
- New: the popup shows the **title logo** instead of the title as text (Appearance tab, on by default). For a title that is already in the library, the logo Emby itself has for it is used first (the one chosen under Edit images). Otherwise the logo comes from TMDB in the plugin language, or English; when TMDB has none and an optional **fanart.tv API key** is set (Sources tab), fanart.tv is asked. Without a logo the title stays as text. The year moves to the line below the logo.
- New: SABnzbd post-processing now shows its **progress per step**, not only for a script: "Extracting 2/5", "Repairing 41%", "Verifying 12/30" on the tile, in the popup and on the row buttons; the bar in the popup follows that step.
- New: optional **MDBList** key (Sources tab, with a test button). The popup then shows the scores of **IMDb, Rotten Tomatoes (critics and audience), Metacritic, Letterboxd and Trakt** from one free key. MDBList comes before OMDb; OMDb stays the fallback.
- New: for a running series the popup's info box shows the **next episode** with its date (e.g. "Next episode: S03E05 · November 13, 2026"), from **TVmaze** (free, no key). Setting on the Appearance tab, on by default.
- New: the **info box in the popup is a table** (label left, value right): original title, status, release dates per kind (cinema, digital, physical) for the plugin language's country, runtime, revenue and budget, original language, production countries with flags, director or creator, studios or networks, and for series the next episode. The **scores** move to the top of that box (Rotten Tomatoes shown as tomato and popcorn), and a row of **links** sits at the bottom: Emby (when in the library), TMDB, IMDb, Trakt, Letterboxd, Rotten Tomatoes and TVmaze. Links and score labels use each site's own icon (favicon, loaded from Google's favicon service). Studios and networks show at most 4. On a wide screen the popup is laid out in two columns: the title logo at the top left with the buttons on one line below it: the main button keeps its text, Trailer, Open in Emby, Delete and Cancel request become compact buttons with an icon and a short word ("Trailer", "Emby", "Delete", "Cancel"; the delete confirmation still shows its full text), and 4K becomes a small "4K" button, then description and genres; the download status (wider, thicker progress bar) and the collection sit at the bottom of the left column, just above the cast (posters sized to the screen height, up to 100×150; the warning only shows while confirming "Request collection"); the info box sits on the right from the top, and the cast runs across the full width at the bottom. The popup may now use 97% of the screen height (was 88%). While something downloads, the progress block in the two-column popup is compact (status line, bar, size; the release name shows on hover) and the collection posters get a bit smaller so nothing has to scroll. On a TV (16:9) the popup now uses the same two-column layout, nearly full-screen (92% wide) and with larger text, posters, cast photos and buttons; the info box is the same table (without emoji, which old TV browsers cannot show); everything stays reachable with the remote arrows. The links to outside sites (IMDb, TMDB, ...) are left out on a TV, because they opened inside the app with no way back; the Emby link stays.
- Change: the settings tab **TMDB** is now called **Sources**: it holds TMDB, MDBList, OMDb and fanart.tv.
- New: small **Star** (GitHub) and **Ko-fi** buttons at the top right of the plugin settings page. Only administrators see that page; nothing is added for regular users.
- Cleanup: removed build output (`obj/`) that had ended up in the repository.
- New: **Films / Series choice** on the pages of a studio and of a streaming service (Netflix, Disney+, Prime Video, Apple TV+, Hulu, HBO/Max, discovery+): "All", "Movies" or "Series" at the start of the filter bar. A studio now also shows its series (it used to show movies only). For a streaming service "Series" stays its own series as before, and "Movies" shows the movies you can watch on that service with a subscription in your country (TMDB watch providers, country from the plugin language). "All" mixes both by popularity. Ordinary TV networks (ABC, NBC, ...) keep showing series only.
- Fix (TV): the **filter bar** (year, score, language, the check boxes and the new Films/Series choice) can now be used with the remote: on the TV page every filter is a button, OK picks the next value or switches the check on/off, and the bar is one row in the arrow-key navigation. The parts no longer stick together.
- Fix (TV): Rotten Tomatoes scores show as "RT" and "POP" again outside the info table (old TV browsers showed the tomato and popcorn emoji as blobs).
- Fix (TV): the **cast** names no longer run into each other (old TV browsers do not support flex gaps).
- Fix (phone): the **year on the season buttons** was cut off (three buttons side by side); on a narrow screen the year now sits on a second line under the season name.
- Fix (phone): the **title logo** was shown huge and cropped on a narrow screen (it got the poster's size); it is now limited to 320×80.
- Change: page names bumped (`discoverconfig1096`, `discoverconfigjs1375`, `discoverui1146`, `discoveruijs1447`, `discoverbuttonjs1430`).

## Version 1.4.0.6

- Fix: the **download progress now updates live** in the popup and on the posters/rows. With SABnzbd configured, progress, size done and time left come from SABnzbd itself (Radarr/Sonarr/Seerr only refresh their queue about once a minute, so the percentage used to stand still).
- Change: the queue is refreshed every **3 seconds** while something is downloading or the popup is open (was 15 s), and the server cache is 2 s (was 8 s). When nothing is downloading it keeps checking every 15 s, so a download started elsewhere shows up by itself.
- Fix: opening the popup always starts the refresh, also when nothing was in the queue yet.
- New: while SABnzbd runs a **post-processing script**, the last line the script prints (e.g. "Script uitvoeren: [###  ] 16%") is shown on the tile, in the popup and on the row buttons, instead of only "Running script".
- Change: the Request button in the popup no longer repeats the download status; it stays on "Requested" and the status is shown in the progress block below it.
- Fix: when SABnzbd has finished a download but Radarr/Sonarr/Seerr still report "downloading", the status now switches to **Importing** instead of staying on "Downloading 100%".
- New: third choice in **Requests → Request through**: **Seerr + Radarr & Sonarr (for the status)**. Requests still go to Seerr (approval and limits from Seerr), and the plugin also reads the Radarr and Sonarr queues to give each Seerr download the real status: waiting to import, importing, import blocked, the reason for a problem, and (administrators) release, download client and indexer. A download is matched by download ID, else by release name (a movie by title). Existing settings keep working unchanged.
- Change: for a series with several episodes in the queue, the tile and the popup now show **only the episode that is downloading now** (e.g. "S02E05 · Downloading 40% · 2 min · 42 MB/s") with its own progress bar, instead of a combined bar or a long list.

- New: the **status is written on the progress bar** and in the popup: "Downloading 73%", "Queued", "Paused", "Importing", "Problem". Time left and (with SABnzbd) speed follow after it.
- Change: the **import phases are separated**. Before, waiting to import, importing and import blocked were all "importing", so a blocked import looked like a running one. Now: "Waiting to import", "Importing" and "Import blocked" (Radarr/Sonarr `importPending`, `importing`, `importBlocked`/`importFailed`). Download failures and warnings show as "Problem" instead of "Waiting for download".
- Change: the **reason** (Radarr/Sonarr error or status message) is now shown to every user under a blocked import or a problem, not only to administrators. Release name, download client and indexer stay administrator-only.
- Change: **colours per status** on the poster bar, the wide cards, the popup and the Request buttons in the rows on Emby's pages: yellow (theme colour) downloading, blue importing (incl. waiting to import and the SABnzbd stages), red problem / import blocked, grey paused and queued.
- Change: in the popup the **size** (e.g. 8.2 of 11.2 GB), download client and indexer are on one line under each download.
- New: optional **SABnzbd connection** (Requests tab: URL and API key, with a test button). Adds, only when set:
  - the download **speed** (e.g. 42 MB/s),
  - the **stages after 100%**: verifying, repairing, extracting, moving and running a script (a download no longer looks stuck at 100% while SABnzbd unpacks),
  - SABnzbd's **overall state** in the popup: paused or a speed limit.
  A download is matched to SABnzbd by its download ID (Radarr/Sonarr). With Seerr the ID is used when Seerr sends it, otherwise the match is made on the release name.
- New: optional connections to **NZBGet**, **qBittorrent** and **Transmission** (Requests tab: URL, username and password, each with a test button). Per download: the speed, the stages after 100% (NZBGet: verifying, repairing, unpacking, moving, script; torrents: verifying and moving), and for torrents the number of **seeders** and the **ratio**. NZBGet also reports its overall state (paused, speed limit) like SABnzbd. Matching uses the download ID from Radarr/Sonarr (torrent hash, NZBGet ID) and falls back to the release name. qBittorrent waits a few minutes after a failed login so a wrong password does not get the server's IP banned.

- Fix: a **movie that was requested before** stayed on "Requested" and never downloaded. If the movie is already in Radarr without a file, requesting it again now sets it to monitored and starts a search in Radarr (`MoviesSearch`); the message is "Requested" instead of "Already in Radarr". Series already worked this way (since 1.3.5.1).
- Fix: with **Seerr**, requesting a title that is already in Seerr now retries a failed request (`POST /request/{id}/retry`) and, when Radarr / Sonarr are also set up in the plugin, monitors the title there and searches for missing releases. A request that is still waiting for approval is left alone.
- Fix: the **year** now shows in the season choice (popup and the season buttons on TV): `/Discover/Seasons` did not send the air date. Seasons that have not started yet get the "coming soon" tag there too.
- New: **Specials** (season 0) as a choice in the season picker and the season buttons, with a setting to switch them off (Appearance tab: "Show Specials in the season choice", on by default). "All seasons" still means all regular seasons; tick Specials separately. With Seerr, Specials only work when Seerr itself allows requesting them.

- Change: the popup has less empty space above the title (top padding `min(150px,15vh)` → `min(64px,7vh)`), so a movie without download info no longer has to scroll.
- Change: on a wide screen the popup uses both columns: description, genres, seasons, download status and cast on the left, the info box and the collection on the right (in the empty space under the info box). The popup no longer has to scroll for a movie with a collection. On a phone and on TV the order stays as it was.
- Change: the cast row in the popup fades out at the edge where more actors follow (and at the start once scrolled), so it no longer looks like the actors slide behind the info column.
- Fix: a new download showed up late (only after about a minute, at 30-40% on a fast line), because Radarr and Sonarr refresh their queue only once a minute. While a request from the last 15 minutes is not in the queue yet, the plugin now asks Radarr/Sonarr (at most every 10 s) to refresh their downloads right away (`RefreshMonitoredDownloads`).
- Fix: a request that is already downloading or being post-processed in the downloader, but is not (or no longer) in the Radarr/Sonarr/Seerr queue, is now shown anyway: requests from the last 6 hours are matched to the SABnzbd queue and history by name (title + year for a movie, title + SxxEyy for a series). Before, the status only appeared after Radarr's next refresh and vanished again while SABnzbd ran a post-processing script.

- Change: page names bumped (`discoverconfig1092`, `discoverconfigjs1372`, `discoverui1120`, `discoveruijs1421`, `discoverbuttonjs1415`).

## Version 1.4.0.4

- New: choose the **score below the posters**: TMDB, IMDb or none. The IMDb score comes from the free official IMDb dataset (`title.ratings.tsv.gz`, non-commercial use only): no API key or limit; downloaded weekly into the plugin data folder, ~14 MB in memory, fetched lazily for visible posters; without IMDb data the TMDB score stays. The existing TMDB-score setting migrates to TMDB. The popup (OMDb) is unchanged.
- Fix: the **Theme colour** setting is a plain native dropdown with a colour swatch (large text, high contrast, 9 colours incl. Red, value `#rrggbb`, default yellow) instead of the button row of 1.4.0.3.
- Fix: our floating buttons and overlays are hidden while a video is playing.
- Fix: our floating buttons appear only on a real item page (`#!/item?id=...`), a folder list and our Discover page, and are removed everywhere else.
- Fix: the bottom-bar logic runs only on item/Discover pages and never on TVs (webOS/Tizen/`layout-tv`).
- Fix: Emby's own now-playing footer bar (loose pause/stop buttons) is hidden on the sessions / "what is playing" views; the buttons inside the session cards are untouched.

## Version 1.4.0.3

- Fix: the **Theme colour** setting showed an empty box on some browsers/TVs (Emby's select list did not render) so no colour could be chosen and the pages stayed yellow. It is now a row of colour buttons (selected one outlined, Red included); the default stays yellow when nothing is chosen.

## Version 1.4.0.2

- Fix: **scroll arrows on TV with a pointer** (LG Magic Remote). The arrows only appeared when the device reported a "fine pointer"; LG webOS 24 does not, so rows could not be scrolled with the pointer there. Arrows now appear on hover as soon as the pointer is used (also on Emby's own pages), and hide again when the arrow keys are used.
- Fix: the scroll arrow to the right was sometimes missing on rows (e.g. "More like this · not in your library"): a row made while the page was still sliding in measured 0 wide. Arrows are now recalculated when the row gets its size and when you hover it.
- New: **theme colour** (Appearance tab): choose the colour of buttons, focus and accents (yellow, Emby green, blue, turquoise, purple, pink, red, orange, white). Applies to the Discover page, the popup and the rows on Emby's own pages, for everyone on the server.
- New: **poster captions** (Appearance tab): show or hide the year and the TMDB score under the posters.
- New: **IMDb, Rotten Tomatoes and Metacritic scores** in the popup via your own (free) OMDb API key, with a test button and an on/off switch. Cached 24 hours per title (`GET /Discover/Ratings`, `POST /Discover/TestOmdb`).
- New: **collections** in the popup of a movie that belongs to a series of films (e.g. Saw): all films in order, with a small status badge on the poster (✓ in library, ⏳ requested) and "This movie" under the film you are looking at. Request a single film with the **+** on its poster (e.g. parts 1–4 and 7, not 5 and 6), click a poster to open that film, or use **Request collection (N movies)**: a warning under the button says how many films that is, and the button asks for confirmation first (stops when the request limit is reached).
- New: **genre and sort** in Popular movies / Popular series: popular within a genre, newest or top rated (TMDB discover).
- New: **scroll arrows** on the cast row in the popup, large and centred on the photos like the row arrows.
- New: **TV remote navigation in the popup**: up/down moves between the rows (cast, collection, seasons, buttons) and left/right within a row; from the top row Up goes to the close button.
- Fix: in an app with its own (bundled) copy of the loader, e.g. the LG app, item and person pages could run a very old request-button script (no person rows, Emby's long filmography list, "More like this"). The server now tells the loader the current page names (`/Discover/LoaderConfig`: `UiPage`, `ButtonPage`), so the newest script is always loaded.
- Change: **all buttons light up on mouse-over** (Request, 4K, Trailer, seasons, collection, Request all, close); the Request buttons in the rows on Emby's pages now light up in the chosen theme colour instead of always yellow.
- Change: Emby's **back arrow on the Discover start** now does Emby's normal back (it did nothing there); inside Discover it still goes one step back.
- Fix: the **theme colour** could not be chosen on TV (empty selection, stayed yellow): the option values no longer contain `#`.
- Change: version strings in the scripts updated.

## Version 1.4.0.1

- New: **Appearance** tab in the settings with everything that changes what you see: the tiles (tile opens Discover, Trailer tile), the rows on the Discover page and your own lists (TMDB list, Trakt watchlist). TMDB now only holds the key and languages.
- New: every row at the top of the Discover page can be switched on or off: **Recently added**, **Recent requests**, **My requests** and **New seasons** (clearer description: series in your library that have a new season you don't have yet).
- New: **wide cards** for the short rows at the top (up to 3 titles): backdrop, small poster, title and status, with the download progress across the card. With 4 or more titles the row falls back to posters.
- New: **Discover home button** (compass) in the search bar: back to the Discover start from anywhere, popup closed and search cleared.
- New: studio and network tiles are slightly larger and show the **logo in its own colours** when possible. Discover checks all logo versions TMDB has and picks the one that is best visible on the dark tile (e.g. Netflix, Hulu, HBO, FOX, NBC, Peacock); logos without a suitable version stay white.
- Change: **Emby's back arrow** at the top always stays within Discover (one step back, closes the popup; does nothing on the Discover start). On TV the remote's Back key does the same. The in-page "Back" button is gone.
- Change: the diagnostics button is called **Run diagnostics**.
- Fix: the **trailer** played behind the popup.
- Fix: the **close button** of the popup was hard to hit: Emby's header lay on top of it. While a popup or trailer is open the header is now hidden and not clickable, so the close button and clicking next to the popup always work.
- Fix: a removed TMDB list (or another extra row) stayed on the Discover page until a full reload; extra rows are now fetched again on every visit.
- Fix: the tile → Discover redirect did not work in browsers without the Navigation API (e.g. LG webOS 6 / Chrome 79, Firefox), because Emby navigates with pushState. The loader now also checks the route every second there.
- Change: own apps can set `window.__discoverAlwaysTile = true` before the loader so the tile always opens Discover, regardless of the browser setting.

## Version 1.4.0.0

- New: **request limit per user** (Users tab): at most N requests per X days through Discover to Radarr/Sonarr, also when pressing Play in the channel. Administrators are exempt; in Seerr mode Seerr's own quotas apply.
- New: **overview of all requests** for administrators (Users tab, `GET /Discover/AllRequests`): title, user, date and status (requested / available / removed), with a count per user.
- New: **"… is available to watch" notification** in Emby for the requester once a requested title has files (Radarr/Sonarr or Seerr). Checked every 10 minutes; if the user is not active, the message follows on a later check (up to 30 days). No messages for old requests.
- New: **New seasons** row on the Discover page (`GET /Discover/ContinueSeries`): series in your library where TMDB already has a later aired season. Per user (only libraries they can see), cached 3 hours; can be turned off.
- New: optional **Trakt watchlist** (username + Client ID, public watchlist) and **TMDB list** (id or link) rows, each with a test button, and **Request all** on those rows (stops when the limit is reached). `GET /Discover/Watchlist`, `POST /Discover/TestWatchlist`.
- New: quick menu (right-click / long press), filters in the grid (year, score, language, not in library), people results in search, 4K request button (Seerr with a 4K server), and a backdrop behind the Discover page.
- New: the short rows at the top of the Discover page (My requests, New seasons, watchlists) sit **side by side** while they fit; a row with many titles gets the full width.
- New: clicking a poster in the "More like this / not in your library" rows (and a title in the filmography list on a person page) opens the **Discover popup on the page you are on**, instead of jumping to the Discover page. Closing it returns you to the same spot. The popup is the same as on the Discover page (embedded controller, loaded once).
- New: **cast with round photos** in the popup (name and role, up to 15). On the Discover page a click opens the Discover person page; above an Emby page it opens Emby's own person page when that person is in your library, otherwise the Discover person page.
- New: **person page in Discover** (`GET /Discover/Person`): photo, born/died with age, place of birth, biography (English fallback, "More"), a backdrop of their best-known title, and rows **In your library** (opens the title in Emby), **Movies · not in your library** and **Series · not in your library**, newest first. Up to 150 credits.
- Change: the person page rows are called **More movies with <name>** and **More series with <name>** ("by <name>" for directors), each card shows the **role** (character or "Director") under the year, and duplicate TMDB entries of the same title (same type and year with nearly the same title, or the same poster) are shown once (also in the rows on Emby's person pages).
- Change: on Emby's person pages the plugin row is split into **More movies with <name>** and **More series with <name>** (titles not in your library), the same names as on the Discover person page.
- New: **Cast row with round photos** under Discover channel pages in the web client: a title folder, the "Request: <series>" season list, request items and the trailer item (`GET /Discover/ItemCast?Id=<Emby item id>`, up to 20). A click opens Emby's person page when that person is in your library, otherwise the Discover person page.
- Fix: the Discover popup above an Emby page now loads the **download progress** right away and keeps refreshing it (every 15 s while something downloads) as long as it is open.
- Change: on a season request page ("Season 1") the season info now sits **to the right of the poster**, under the description: season name, TMDB score, aired from–to, status, network, original language, country and streaming services (`GET /Discover/SeriesCard?TmdbId=&Season=`). The blocks **About**, **Links (Trakt)** and **Media information** are hidden there; this also works on the Emby 4.11 detail page layout (`.itemView`).
- Fix: the bar at the top of a Discover channel page could flicker now and then: Emby and the plugin kept replacing each other's backdrop. On a channel page where Emby shows its own backdrop, the plugin now leaves it to Emby.
- New: **"All seasons" tile** made from a backdrop of the series (centre cut to a portrait tile, darker towards the bottom) with the **series logo** from TMDB (or the name as text), a yellow line, "All seasons" and the number of seasons. Without a backdrop the series poster is used; without ffmpeg the series poster as before.
- New: the **"All seasons" description** shows series info like the trailer page (tagline, start, status, seasons/episodes, genres, network, creators, summary), also in the TV/mobile apps. Season items show "Aired from …".
- New: **announced seasons** are marked **"Coming soon"** in the channel ("Season 3 · Coming soon", "Coming soon: from 12 March 2027") and with a small "coming soon" tag on the season buttons in the Discover popup. They can be requested already: if Sonarr does not know that season yet, the series is set to monitor new seasons, so Sonarr picks it up as soon as it appears. "All seasons" on a series already in Sonarr now also sets "monitor new seasons". In Seerr mode Seerr decides and its message is shown.
- New: compact **info block above the list of a Discover folder** (season list, title folder) in the web client: title, score, year, tagline, status/seasons/network, a 3-line description with "More" and the cast as small round photos. Visible right away, also with 31 seasons.
- Fix: the **Cast row** now also shows on trailer and movie request pages (hiding the "About" block hid everything after it, including the plugin's own sections).
- Change: Emby's **play button in the middle of the poster** (and the tile buttons on Discover folder tiles) is hidden on Discover pages, where playing means requesting or the trailer. The season info card is placed after the Request button and the text below it.
- Change: channel DataVersion 74 so Emby picks up the new descriptions and tiles.
- Fix: Emby 4.11 opens a channel folder as a list (`#!/list/list.html?parentId=…`) instead of `#!/item?id=…`. The plugin now recognises those pages as Discover folders too: the info block and cast appear, and Play/Shuffle are hidden.
- Fix: no backdrop on Discover channel pages since the previous build: an empty backdrop element of Emby already counted as "Emby has its own backdrop". Now only a real, visible image counts.
- Fix: stray "✓" next to the checkboxes on the settings page in Emby 4.11 (old checkbox outline markup that 4.11 no longer styles).
- Fix: the "Request"/"Trailer" text on the tiles of a title folder disappeared after a channel refresh without a user (scheduled refresh, DataVersion change): the refresh used the plain backdrop. It now reuses the tiles that were already made, without starting ffmpeg.
- Fix: a **renamed channel** (e.g. "Aanvragen" instead of "Discover Media") was not recognised by the web scripts and the status page, so the info block, cast and hidden Play/Shuffle buttons did not appear on Discover folders. New `GET /Discover/ChannelInfo` finds the Discover channel by its content (folder ids "ask…"/"tr…"), whatever its name. The status page uses it too, so "who can see the channel" is correct again and the hint names the channel as it is called in Emby.
- Fix: Emby 4.11 often shows channel folders from its own database without asking the plugin, so the "Request"/"Trailer" text tiles were never made "on open". Missing tiles are now made in the background (one at a time) during a channel refresh; when that queue is done the plugin starts "Refresh Internet Channels" itself (at most once every 3 hours, not while it is already running), so the tiles with text appear without doing anything. Channel DataVersion 75.
- Fix: the "All seasons" tile failed for series whose TMDB logo is an SVG (ffmpeg cannot read SVG). PNG logos are preferred, an SVG logo is fetched as PNG, and if the logo still cannot be used the series name is drawn as text.
- Fix: Emby only sets the image of a channel item when it creates the item, so a text tile made later never showed up. Once the "Request"/"Trailer" tile (or the new "All seasons" tile) is ready, the item now gets a slightly different id (suffix `:x`), so Emby creates it again with the tile. The same goes for the "Request: <series>" season folder. The suffix is stripped wherever the plugin reads these ids (play, request on play, season list, item lookups).
- Fix: **Emby 4.11 no longer returns `ChannelId`** for channel items, so the web script did not recognise Discover folders and tiles (no info block, cast, hidden Play/Shuffle or tile buttons). New `GET /Discover/IsDiscoverItem?Id=` / `?Ids=a,b,c` answers from the item's ExternalId; the script uses it wherever it used `ChannelId`.
- Change: in a title folder with only the Request and Trailer tiles, the two tiles have a little more space between them (web client).
- Fix: clicking an actor (or a poster that falls back to the Discover page) sometimes only opened the Discover home page: Emby can drop the extra parameters or reuse the open Discover page without a new `viewshow`. Emby 4.11 even creates a second, hidden copy of the Discover page when the address has extra parameters. The plugin now opens the plain Discover address (so Emby reuses its page) and passes the person or title via sessionStorage. (Emby 4.11 creates a new Discover page on every visit; it first shows an old copy and then replaces it, so every Discover page that appears within 10 seconds opens the target once; then it expires.)
- Note: backdrops for channel items in the native TV/mobile apps are not possible (Emby has no backdrop field for channel items); they work in the web client.
- Fix: the settings page always opens on the **General** tab (it remembered the last tab, so it could open straight on Diagnostics).
- Fix: an actor click from a channel page now waits up to 30 seconds for the Discover page (the first load after a restart can take longer than 10 seconds).
- Fix: **Back** on a person page goes back to where you came from: the Emby or channel page you clicked the actor on, or, inside Discover, the search results, list or home page exactly as you left them.
- Fix: text in the Discover popup no longer runs off the right edge for titles with a long cast row.
- Change: on a request page of something that is already requested (⏳) the button says **Request again**.
- Change: channel DataVersion 76.

## Version 1.3.5.6

- New: **requests through Seerr** as an alternative to Radarr & Sonarr. The settings tab *Radarr & Sonarr* is now called **Requests** and starts with **Send requests to**: *Radarr & Sonarr (directly)* (default, unchanged) or *Seerr*. With Seerr you only fill in the Seerr URL and API key (Seerr > Settings > General); Seerr passes requests on to its own Radarr and Sonarr, so Radarr and Sonarr do not have to be set up in the plugin. **Test connection** shows the Seerr version and how many Radarr/Sonarr servers Seerr has.
- In Seerr mode everything goes through the Seerr API (`/api/v1`): requesting a movie, a whole series (`seasons: "all"`) or single seasons; the ✓/⏳ status, partially available series and the season checkmarks (from Seerr's media and season status); the "recently added" order; download progress (from Seerr's `downloadStatus`, which Seerr reads from its Radarr/Sonarr queues); and **Delete / Cancel request** (removes the title from Radarr/Sonarr through Seerr and clears the request in Seerr; deleting an available title without files keeps Radarr/Sonarr untouched).
- Requests are made by the Seerr account of whoever is signed in to Emby. Seerr users imported from Emby are matched on their Emby user id and the request is sent with `X-Api-User`, so that user's permissions, quotas and approval rules in Seerr apply. Without a match the request is made as the owner of the API key (Diagnostics shows a line). If Seerr needs approval, the message says "Requested (awaiting approval)". Seerr errors such as quota or permission messages are shown as they are.
- Change: messages and confirmations name the service that is actually used ("Already in Seerr", "Delete … from Seerr"), and the status page shows "Requests go through: Seerr" and tests the Seerr connection instead of Radarr/Sonarr.
- Fix: the **genre tiles on the Discover page** (Movie Genres, Series Genres) show a photo in the genre colour again, like the channel tiles and Seerr (backdrop of a popular title in that genre with a duotone filter, cached 12 hours). If no photo can be fetched, the plain colour stays.
- New: the titles of the rows **Trending, Popular movies, Upcoming movies, Popular series and Upcoming series** are clickable (round arrow icon) and open the whole list in a grid with **Load more**, like Seerr. Back returns to the Discover page.
- Change: coloured buttons in the Discover popup: **Trailer** blue, **Open in Emby** Emby green, **Delete / Cancel request** red; on hover they get slightly brighter instead of turning yellow.
- Change: for series the **Trailer** button sits in the row with the season buttons (on phones it stays in the button bar pinned to the bottom of the popup, so it is always visible).
- Change: the **Channel tiles** button on the Discover page is gone. The channel folders are still reachable through Emby's own channel view.
- New: **backdrop for the "Discover Media" tile on the Emby home screen**, like Emby does for the other libraries: hovering or selecting the tile shows a random backdrop of a currently trending movie or series full screen (TMDB trending, `GET /Discover/Backdrops`, cached 6 hours). Only when *Enable backdrops* is on in the user's Emby display settings; the image goes into Emby's own backdrop layer so Emby's dimming applies. Web client only (browser and apps that load the server's web client); needs the web loader in index.html.
- New: **backdrops inside the Discover channel** (same setting and web-client conditions): the channel root and the row/genre folders show a random trending backdrop; a title folder ("Request" / "Trailer"), the "Request: <series>" season list, a season item and the trailer item show the backdrop of that title. Hovering a title in a channel list switches to its backdrop, like in an Emby library. New endpoint `GET /Discover/ItemBackdrop?Id=<Emby item id>` (recognises channel items by their external id, cached).
- After updating, restart Emby once and hard-refresh the browser (Ctrl+F5).

## Version 1.3.5.5

- New: **download progress**, read from the Radarr and Sonarr queue (`GET /Discover/Queue`, the same source Seerr uses). Posters on the Discover page get a thin yellow progress bar and a status line ("↓ 45% · 12 min", "Paused · 32%", "Queued", "Importing"); for series the episodes are added up ("5 eps. · ↓ 32% · 18 min"). The popup lists every download with its own bar and time left, with a clean name ("S03E05 · Chapter 5") instead of the release name. In the "More like this" / "Not in your library" rows the Request button turns into the status. Everyone sees the progress; release name, download client, indexer and error messages are shown to administrators only. The queue is cached for 8 seconds on the server and the browser only refreshes (every 15 s) while something is downloading or was just requested.
- New: **My requests** row at the top of the Discover page, only when you requested something yourself. Shows your requests with their progress and "Available" once they are in Radarr/Sonarr with files (kept for 14 days). Requests are remembered per user in `discover-requests.json` in Emby's data folder (user, TMDB id, title, date; the last 50 per user), both from the Discover page/rows and from pressing Play on a request item in the channel. Requests made directly in Radarr, Sonarr or Seerr have no requester and do not appear there (their progress does show on the posters). New route `GET /Discover/MyRequests`.
- New: yellow **left/right arrow buttons** in the "More like this", collection and "Not in your library" rows on item and person pages, the same style as the Discover page. The Discover page arrows are now yellow too. Arrows hide at the start/end of a row and when everything fits; they are not focusable and are hidden on TV and touch screens. The grey scrollbar under the rows is gone (swiping and mouse-wheel scrolling still work).
- New: **clearer highlight** on the selected poster in those rows: 3px yellow border, 5% larger and a soft shadow (150 ms transition), on hover, keyboard focus and TV remote focus. The focused poster scrolls into view.
- Change: the arrow buttons (rows on item/person pages and the Discover page) look and behave like Emby's own rows: round and white, shown while the mouse is over the row, hidden at the start/end.
- Change: the "More like this" / collection / "Not in your library" rows now use Emby's own section and title classes and take the poster size and spacing from Emby's cards on the same page, so they line up with Emby's rows. They are placed directly under Emby's own "More Like This" (on person pages after the last poster row) instead of at the bottom of the page.
- New: in those rows the Request button and the title light up together with the selected poster (hover, keyboard and TV focus). The browser tooltip with the title over the poster is gone.
- Change: thicker progress bar (10px, 12px on TV), slightly larger status line, and long times shown in days ("10d 3h" instead of "243h 21m").
- Fix: the yellow focus ring on buttons (e.g. **Trailer** in the popup) no longer stays visible after a mouse click. It now uses `:focus-visible`, so it only shows when navigating with keyboard or remote; on TV (`layout-tv`, webOS, Tizen) it always shows, because older TV browsers do not support `:focus-visible`.
- Change: on person pages Emby's own filmography list is hidden while the "Not in your library" poster row is shown (what you own is already in Emby's poster rows, what you don't own is in the plugin row). Without the plugin row the list stays. The yellow "Request" labels in that list are no longer needed.
- Change: the plugin row on movie/series pages is called "More like this · not in your library", so it is not confused with Emby's own "More Like This", and it always stays below Emby's row (also when Emby builds its row later).
- Change: with plugin language "Automatic" the rows and the Discover page follow the language of the Emby app (`html lang`) instead of the server language.
- Fix: **broken images on the channel tiles** (Movie Genres, Studios, Popular Movies, …), e.g. in the Windows app. The cleanup removed tile images older than the retention period even while Emby still pointed to them ("The file '/data/discover-tiles/…jpg' could not be found"); browsers often still showed them from their own cache. Folder tiles (lists, genres, studios, networks) are no longer cleaned up, a tile that is still used keeps a fresh date, and when the cleanup does remove tiles the channel DataVersion changes so Emby asks for the folders again and the plugin recreates the images. DataVersion bumped to 73 so missing images are recreated right after updating.
- Fix: the **"Request" and "Trailer" text** on the two tiles of a title is back. Since 1.3.5.0 it was only made with "Pre-create cards and tiles" on; now it is made when a user opens the title (not during "Refresh Internet Channels").
- After updating, restart Emby once and hard-refresh the browser (Ctrl+F5).

## Version 1.3.5.4

- Fix: on phones the **Trailer** button in the Discover popup was partly hidden behind Emby's bottom navigation bar. The mobile height limit of the popup was overridden by the general `max-height: 92vh` rule (wrong CSS order), so the popup was taller than the free space. The mobile rule now wins, so the popup always ends above the bottom bar.
- Change: on phones (max 600px wide) the buttons below the seasons (Request, Trailer, Open in Emby, Delete) are full width and pinned to the bottom of the popup, so Trailer stays visible even for a series with many seasons. TV and desktop are unchanged.
- After updating, rebuild the plugin, restart Emby once and hard-refresh the browser (on the phone: clear the site cache or reload).

## Version 1.3.4.6

- Add: season buttons in the Discover popup for series. Next to Request there is now an **All seasons** button and one button per season (Season 1, Season 2, ...). A season button requests only that season; All seasons requests the whole series, including seasons released later. For series the single Request button is hidden while the season buttons are shown; if the seasons cannot be loaded, the normal Request button stays.
- Change: a series that is already in your Emby library no longer jumps straight to its Emby page. The Discover popup opens first, so missing seasons can still be requested, and an **Open in Emby** button takes you to the series. Movies still open directly in Emby.
- Add: seasons that are already in your Emby library (at least one episode) show a checkmark in the popup and cannot be clicked again. **All seasons** stays clickable.
- Change: **Delete** and **Cancel request** are now available to administrators and to users who have Emby's *Allow media deletion* permission (before: administrators only). `/Discover/RemoveItem` checks this on the server too, so a user without the permission gets "You are not allowed to delete." even when calling the endpoint directly.
- Fix: the green checkmarks on the **Season N** and **All seasons** request tiles are hidden. They were Emby's own "played" marker (set when you press Play to request) and did not mean the season is in your library. The checkmark in the tile label ("Season 1 ✓") is the real availability indicator.
- After updating, rebuild the plugin, restart Emby once and hard-refresh the browser (Ctrl+F5).

## Version 1.3.5.1

- New: requesting a series that is **already in Sonarr** no longer does nothing. The requested seasons (All seasons: every season except specials) are set to monitored, the series itself is set to monitored if needed, and a search starts for aired episodes without a file (`SeriesSearch` for All seasons, `SeasonSearch` per season otherwise). Seasons that were already monitored are never switched off. If there was nothing to do, the message stays "Already in Sonarr". The season flag uses the same endpoint as for new series (Sonarr v5); on v4 only the episodes are updated and Diagnostics shows a line.
- Change: the **All seasons** item now has a neutral grey-blue portrait tile with the text "All seasons" (in the plugin language) instead of a series poster. If the tile cannot be made (no ffmpeg, tile text images off), the series poster is used. Its description was updated. Season folder ID bumped to `ask25seasons:` so Emby re-reads the list.

## Version 1.3.5.0

- Fix: **Refresh Internet Channels no longer creates a card and tile for every title.** Until now the refresh opened every title folder, which started a background ffmpeg job per title (and per season). The scheduled task finished, but the queue kept running for hours and wrote tens of GB (e.g. 23,860 cards = 22 GB and 13,248 tile images). Cards and per-title tiles are now only created when someone actually plays or requests a title. The old behaviour is available as **Pre-create cards and tiles for every title** (Storage tab, off by default).
- New: **automatic cleanup** of `discover-cards` and `discover-tiles`, independent of creating files. It runs 2 minutes after startup and every 24 hours: first files older than the retention (cards 14 days, tiles 30 days, configurable), then the oldest files until the total is under the maximum size (2048 MB, configurable; 0 = unlimited). A card that is still being used keeps its date. The old cleanup that scanned the whole folder after every new file is removed.
- New: **Users tab**: tick which Emby users may make requests. Users without a tick can still browse and watch trailers, but pressing Play on Request does nothing in Radarr/Sonarr (playback is stopped and a message is shown), and the Request button on the Discover page returns a message. New users are allowed by default. Stored as `BlockedUserIds`.
- New: **Storage tab** with the size of the stored cards and tiles, the retention settings, and the buttons **Clean up now** and **Delete everything** (admins only; `GET /Discover/Cache`, `POST /Discover/Cache/Clean`).
- Change: the settings page is split into tabs: General, TMDB, Radarr & Sonarr, Users, Storage and Diagnostics. One Save button for all tabs; the last used tab is remembered. Settings page `discoverconfig1080` / `discoverconfigjs1350`.
- New: **Request all seasons** button in the season picker (Discover page, item pages and the rows). One click requests the whole series and, unlike ticking every season, Sonarr also monitors seasons that are released later. The old *All* button is now *Select all*, and the confirm button is *Request selected*.
- New: the channel's season folder ("Request: <series>") now starts with an **All seasons** item. Press ▶ on it to request the whole series at once, including seasons released later; the individual season items still request only that season. The season folder ID and the channel DataVersion were bumped so Emby drops its cached folder contents and shows the new item.
- After updating, restart Emby once and hard-refresh the browser (Ctrl+F5). Existing card and tile files are cleaned up by the new retention rules; use **Delete everything** on the Storage tab to free the space at once.

## Version 1.3.4.5

- Add: on-phone debug panel for the item-page buttons. Open any Discover item page with `?dcdebug=1` appended (or set `localStorage.dcDebug='1'`; `?dcdebug=0` turns it off). It shows the script build, the detected bottom bar, `--dc-bottom-clear`, the scroller, the Request button rect and its ancestor chain, and the viewport sizes. Tap the panel to hide it for 4 seconds.
- Fix: Emby's own fixed/sticky button bar is lifted above the bottom bar, and on mobile (narrow or touch) a minimum clearance of 88px + safe-area is always applied, even if detection fails.
- Add: the status page shows the DLL build, the DLL file time and the script build loaded in this browser. The Discover page diagnostic line shows the script build too.
- Fix: a read-only web client folder (e.g. Docker `:ro`) is reported as a warning (not an error), leaves no `.tmp` files and explains that the Discover page and buttons still work after opening Discover.
- Fix: on phones (mobile browser, narrow screens) the Request/Trailer buttons on item pages and the bottom of the Discover page are no longer hidden behind Emby's floating bottom navigation bar: the height of the bar is now measured in the browser (any fixed element at the bottom edge) and used as bottom padding of the scrolling item page, the Discover page and the floating button, so it works without relying on Emby class names or breakpoints. Desktop is unchanged.
- Change: the settings text for **Tile opens Discover page** is shorter and no longer wraps in a narrow column (Dutch, English, German), and now describes how it actually works: the loader stays in `index.html`, the switch takes effect right after saving, and when off the tile opens the channel tiles.

- Fix: on the Discover page (web client) the header text "Discover", the back arrow and the icons top right (cast, user, settings) are now white, also on hover/focus, instead of dark on the dark page. Scoped to the Discover page only (a body class that is set while that page is active); other pages and the side drawer are untouched.

- Fix: the status marker (checkmark / hourglass) is now placed after the title instead of before it, so it no longer affects title sorting in the channel lists. Channel DataVersion bumped so Emby refreshes cached names.
- Change: **Tile opens the Discover page** is now on by default, and enabled once for existing installs (you can still turn it off in the settings; it is then not re-enabled). The Discover Media entry under My Media now opens the Discover page in the web client, and the extra rows load on every detail page.
- Change: the switch takes effect immediately, no server restart needed. The web loader stays injected and reads the setting at runtime from `GET /emby/Discover/LoaderConfig` (needs the logged-in web client's token; check it in the browser console, filter "Discover web", or run `__discoverDebug()`). If the setting cannot be read, there is no redirect.
- New: a **Channel tiles** button on the Discover page opens the channel folders (Genres, Popular Movies, ...) even when the tile redirect is on; Back from inside the channel no longer bounces to Discover.
- Fix: on actor/person pages the "Not in your library" row also appears when Emby's page layout has no standard container. Web client only: the official Emby apps cannot run plugin scripts and cannot show this row.
- After updating, restart Emby once and hard-refresh the browser (Ctrl+F5).
## Version 1.3.4.4

- New: **Exclude languages** setting. Titles whose original language is in this list (e.g. `ja, ko, hi`) are hidden from the Discover rows and channel folders; search still shows them. Changes apply immediately, no cache wait.
- Fix: on TVs the popup cut the description off after four lines. It is now scrollable: with the focus on Request/Trailer, press **down** to read further and **up** to go back (up at the top still moves to the close button). A soft fade shows there is more text; the buttons always stay on screen.
- Fix: on TVs Emby's page title ("Discover Media") overlapped the Discover search bar; the page now leaves room for Emby's taller TV header.
- New: **Norwegian** (Norsk) as a selectable plugin language. The most visible parts (channel folders, buttons, the Discover page) are translated; anything not yet translated falls back to English.
- New: **regional TMDB languages** (en-GB, pt-BR, es-MX, zh-TW, ...) in the TMDB language list, in addition to the base languages.
- Fix: on TVs you can now scroll the **More like this** / actor rows with the remote (left/right between posters, up/down to the Request button); posters use a fixed height so they render on webOS.
- New: the actor page's **Filmography** entries are now requestable: clicking a title you do not have opens the Discover popup with Request (titles already in your library open as before). A small Request badge marks the requestable entries.
- Fix: the poster links in the extra rows pointed at an old Discover page name; they now open the current page.
- Technical: plugin and request-button script version 1.3.4.4; resource names `discoveruijs1371`, `discoverbuttonjs1371` and page `discoverui1078`; settings page `discoverconfig1080` / `discoverconfigjs1301`.

## Version 1.3.4.2

Everything below works the same for every Emby client. The **Discover Media channel** (browse, Request and Trailer tiles, requesting through Radarr/Sonarr) works in all Emby apps, including the official TV and mobile apps. The **Discover page**, the tile shortcut and the Request button / extra rows on normal detail pages run in the Emby **web client** (browser); the official Emby apps ship their own built-in client, which a plugin cannot extend, so there Discover works through the channel.

**Discover page**
- New: **poster captions** with title, year and TMDB rating under every poster.
- New: **clearer focus on TVs**: the selected poster grows, gets a bright amber outline and its title is highlighted.
- New: **skeleton loading** (animated placeholder posters) instead of "Loading...", on the start page and while searching.
- Fix: posters and captions did not render on LG webOS TVs (Chromium 79): `aspect-ratio` and flex `gap` are not supported there and were replaced by fixed heights and margins. The page name was bumped so TVs load the fresh page instead of a cached one.

**Remote control on TVs**
- Fix: **Android TV / Fire TV remote** on the Discover page. The page now handles the remote itself through Emby's `command` events: left/right within a row, up/down between the search bar and the rows, focus starts on the first title, and in the popup you move between Request, Trailer, Delete and Close. Left on the first title still opens Emby's side menu; Back closes the trailer or popup first, then a genre/studio overview, then the page.
- Fix: Android TV is now recognised as a TV (Emby's `layout-tv`), so it gets the TV flow: tapping a title opens the popup with Request directly.
- Fix: the popup on TV no longer falls outside the screen (sizes based on the screen, overscan margins, long texts shortened so the buttons stay visible).
- Fix: on TVs the remote could stop responding in **Emby's own Settings/Dashboard** after visiting Discover. Two causes, both fixed: the global request-button script now stays completely idle on settings, dashboard and plugin pages, and the Discover page's remote handler only acts when the Discover page is really the current route.

**Trailers**
- Fix: trailers no longer hang in apps that load the web client from the server. The choice is made on origin: over `http(s)` the embedded YouTube player is used; only a packaged client served from `file://` uses the Emby player.

**Optional: tile opens the Discover page (off by default)**
- New setting: a tap on the **Discover Media** tile or menu entry jumps straight to the Discover page instead of showing the channel folders, and the Request button works on normal detail pages without opening Discover first. The plugin adds a small loader script to the web client's `index.html`; it is re-applied on every server start (Emby updates overwrite the web client) and removed cleanly when the setting is turned off. If the web client is in a non-standard location, set **Web client path**; otherwise it is found automatically. If the folder is missing or not writable, the plugin logs it and keeps working. Docker: Emby's web client folder may be read-only for the Emby user; see Troubleshooting. `/Discover/Status` reports the result.
- This only affects the web client (browser and apps that load the web client from the server). The official Emby apps are not affected.

**Technical**
- Plugin and request-button script version 1.3.4.2; resource names `discoveruijs1370`, `discoverbuttonjs1370` and page `discoverui1077` (avoid cached scripts). New embedded resource `discover-web-loader.js`, new server entry point `WebClientInjector`, new settings `InjectWebClientLoader` and `DashboardUiPath`.
- An experimental "webOS app mode" from a development build was removed; if it was ever enabled, its leftover snippet is removed from `index.html` on server start.

## Version 1.3.4.1

- Fix: the setting to turn the Trailer tile on or off was missing from the plugin settings. It is back as a checkbox ("Show the Trailer tile next to Request", on by default). With it off, the channel shows only the Request tile per title (series: only the season folder) and the Discover popup hides the Trailer button. The channel DataVersion changes with the setting, so Emby refreshes the title folders. `/Discover/Status` reports `ShowTrailerTile` again.
- Technical: plugin version and request-button script version are both 1.3.4.1.

## Version 1.3.4.0

- New: **More like this** on movie and series pages in the web client: TMDB recommendations (or similar titles) that are not in your library yet, each with a Request button. Clicking a poster opens the title in the Discover popup.
- New: **collection row** on movie pages: the other parts of the film series (TMDB collection) that you do not have yet, in the same layout.
- New: **Not in your library** on actor and director pages: their other movies and series from TMDB. Appearances as themselves, talk shows, news and reality series are skipped. Series open the season picker.
- Requesting from a row turns the button into the status (Requested / Available) and shows a confirmation.
- New routes: `/Discover/Related`, `/Discover/PersonCredits` and `/Discover/Seasons`.
- Titles that are already in Emby are filtered by TMDB id, with title + year as fallback. Series without a TMDB id in Emby are matched through their TVDB or IMDb id.
- Technical: script resource names changed (`discoveruijs1340`, `discoverbuttonjs1340`) to avoid cached browser scripts.

## Version 1.3.3.2

- Fix: LG webOS and Samsung Tizen TV apps. The Discover page detects TV clients and opens the title popup with the Request button directly instead of channel pages. Focus stays inside the popup and the Back key closes it.
- Fix: the Discover settings page could not load ("Load failed: configurationpage?name=discoverconfigjs...") because `configPage.html` pointed to a script name that `Plugin.cs` no longer registered. Both now use `discoverconfigjs1300`.
- Fix: the "Status" button on the settings page opened `discoverstatus1078`; the page is registered as `discoverstatus1079`.
- New: cancelling a request also removes its running downloads from the Radarr/Sonarr queue and the download client.
- New: routes `/Discover/TrailerKey` and `/Discover/Title`.
- Fix: the plugin version and the request-button script version are now both 1.3.3.2 (the script reported 1.1.3 while the Discover page expected 1.3.3.1).
- Technical: script resource names changed (`discoveruijs1336`, `discoverbuttonjs1331`, `discoverconfigjs1300`) to avoid cached browser scripts.

## Version 1.1.3

- Fix: the diagnostics on the Discover page still showed the request-button script as v1.1.0 while the plugin was newer. The plugin version and the script version are now the same everywhere (1.1.3), so the yellow diagnostics lines match.
- Compatibility: the plugin is now built against the Emby SDK package `MediaBrowser.Server.Core` 4.10.0.1-beta (was 4.11.0.5-beta6), so the same dll loads on Emby Server 4.10.2 and on the 4.11 beta. Before, Emby Server 4.10.2 could not load the plugin ("Could not load file or assembly MediaBrowser.Model, Version=4.11.0.5"). Installing was seen on both versions; not every function has been tested extensively on both.
- Technical: no functional changes, channel version and resource names stay the same.
