/* pagetracker.js — feeds the WelcomMenu (Central Command) dashboard's
   "Recently Visited" and "Most Viewed" panels.

   Included via the shared master pages, so it runs on every content page
   EXCEPT the Central Command page itself (WelcomMenu is excluded below).
   It reports the current page's path; the server (SearchList.asmx →
   TrackPageVisitByPath) maps that path to its ModuleID and reuses the
   existing SP_TrackPageVisit. Fire-and-forget: it must never disturb the
   host page, so every failure is swallowed. */
(function () {
  try {
    var loc = window.location;

    // current file name, e.g. "tn_sales_order.aspx"
    var segs = loc.pathname.split('/').filter(function (s) { return s !== ''; });
    if (!segs.length) return;
    var file = segs[segs.length - 1].toLowerCase();

    // only track real .aspx pages
    if (file.slice(-5) !== '.aspx') return;

    // pages that must NOT be tracked (Central Command + auth/error shells)
    var EXCLUDE = ['welcommenu.aspx', 'login.aspx', 'default.aspx',
                   'gn_session.aspx', 'gn_rights.aspx', 'gn_branch.aspx'];
    if (EXCLUDE.indexOf(file) !== -1) return;

    // Skip self-postbacks and F5 reloads: count only a fresh open.
    // A Web Forms postback keeps the same URL, so the referrer's file name
    // equals the current file name — in that case, don't count it again.
    var ref = document.referrer || '';
    if (ref) {
      var rsegs = ref.split('?')[0].split('/').filter(function (s) { return s !== ''; });
      var rfile = rsegs.length ? rsegs[rsegs.length - 1].toLowerCase() : '';
      if (rfile === file) return;
    }

    // Build a catalog-style relative path: "./folder/file.aspx?query".
    // The query is included so query-differentiated cards (e.g. Item Single
    // vs Multi via ?SngMltid=1/2) resolve to the correct module; the server
    // falls back to a path-only match for dynamic queries (e.g. ?id=5).
    var folderFile = segs.length >= 2
      ? segs[segs.length - 2] + '/' + segs[segs.length - 1]
      : segs[segs.length - 1];
    var query = (loc.search || '').replace(/^\?/, '');
    var rel = './' + folderFile + (query ? '?' + query : '');

    fetch('../WebService/SearchList.asmx/TrackPageVisitByPath', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json; charset=utf-8' },
      body: JSON.stringify({ path: rel }),
      credentials: 'same-origin',
      keepalive: true
    }).catch(function () { /* never disturb the host page */ });
  } catch (e) { /* swallow — tracking must never break a page */ }
})();
