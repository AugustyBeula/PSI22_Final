/* ============================================================================
   Collection Command Center — renderer for General/DB_CollectionCommandCenter.aspx
   Reads window.CCC_DATA (written by the code-behind from
   USP_DB_CollectionCommandCenter) and draws the Top / Mid / Entry views.
   Actions (feedback, history, assign) post to DB_CollectionCommandCenter.ashx.
   Plain ES5, no libraries.
   ============================================================================ */
(function () {
    'use strict';

    var D = window.CCC_DATA || {};
    var CEI_TARGET = 85;          // collection-efficiency target shown on the gauge
    var STALE_DAYS = 7;           // must match the SP's stale-account threshold
    var WORKLIST_CAP = 2000;      // must match TOP n in the SP's worklist result set
    var ACTION_URL = 'DB_CollectionCommandCenter.ashx';

    var app = document.getElementById('cccApp');
    var main = document.getElementById('cccMain');
    var rolesEl = document.getElementById('cccRoles');
    var filtersEl = document.getElementById('cccFilters');
    if (!main) return;

    /* ---------------- helpers ---------------- */
    function n(v) { v = parseFloat(v); return isNaN(v) ? 0 : v; }
    function esc(s) {
        return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
        });
    }
    function money(v) {
        v = n(v);
        var a = Math.abs(v), sign = v < 0 ? '-' : '';          // "-₹50,000", not "₹-50,000"
        if (a >= 1e7) return sign + '₹' + (a / 1e7).toFixed(2) + ' Cr';
        if (a >= 1e5) return sign + '₹' + (a / 1e5).toFixed(2) + 'L';
        return sign + '₹' + Math.round(a).toLocaleString('en-IN');
    }
    function moneyShort(v) { return money(v).replace('₹', ''); }
    function pct(a, b) { a = n(a); b = n(b); return b > 0 ? Math.round(a * 100 / b) : null; }
    function pctTxt(p) { return p == null ? '—' : p + '%'; }
    function tone(p, good, warn) {
        if (p == null) return 'muted';
        return p >= good ? 'ok' : (p >= warn ? 'warn' : 'crit');
    }
    function toneVar(t) { return t === 'muted' ? 'var(--text-3)' : 'var(--' + t + ')'; }
    var MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
    function parseD(s) {
        if (!s) return null;
        var p = String(s).split('-');
        return p.length === 3 ? new Date(+p[0], +p[1] - 1, +p[2]) : null;
    }
    function fmtDate(s) {
        var d = parseD(s);
        if (!d) return '—';
        return ('0' + d.getDate()).slice(-2) + '-' + MONTHS[d.getMonth()] + '-' + d.getFullYear();
    }
    function fmtMonth(s) { var d = parseD(s); return d ? MONTHS[d.getMonth()] + ' ' + d.getFullYear() : ''; }
    function dayDiff(a, b) { var x = parseD(a), y = parseD(b); return x && y ? Math.round((y - x) / 864e5) : null; }
    function rows(name) { return D[name] || []; }
    function url(params) {
        var q = [];
        var p = { view: D.view, br: D.branchID, ex: D.executiveID, on: D.asOnParam };
        for (var k in params) if (params.hasOwnProperty(k)) p[k] = params[k];
        for (var j in p) if (p.hasOwnProperty(j) && p[j] !== '' && p[j] != null && p[j] !== 0 && p[j] !== '0') q.push(j + '=' + encodeURIComponent(p[j]));
        return location.pathname + (q.length ? '?' + q.join('&') : '');
    }
    function attr(obj) { return esc(JSON.stringify(obj)); }
    function drillAttr(obj) { return ' data-drill="' + attr(obj) + '"'; }

    var S = rows('summary')[0];
    var AS_ON = (S && S.AsOn) || D.today;
    var PAST = !!D.asOnParam;
    var TAG_NOW = PAST ? 'As on ' + fmtDate(AS_ON) : 'As of Today';
    var TAG_MONTH = PAST ? fmtMonth(AS_ON) + ' to date' : 'This Month';
    // what this user may do (App_Code/CCCAccess.vb decides; the server enforces it too)
    var ACCESS = D.access || { top: !!D.isSupervisor, mid: !!D.isSupervisor, assign: !!D.isSupervisor, feedbackAll: !!D.isSupervisor, lockedBranchID: 0 };

    /* ---------------- building blocks ---------------- */
    function scopeTag(scope, fwd) {
        return scope ? '<span class="ccc-scopetag' + (fwd ? ' ccc-scopetag--fwd' : '') + '">' + esc(scope) + '</span>' : '';
    }
    function card(o) {
        var hd = '<div class="ccc-card__hd"><span class="ccc-card__title" title="' + esc(o.title) + '">' + esc(o.title) + '</span>' +
                 '<span class="ccc-card__spacer"></span>' + scopeTag(o.scope, o.fwd) +
                 (o.exp ? '<button type="button" class="ccc-iconlink" data-export="' + esc(o.exp) + '" title="Download as Excel (CSV)"><i class="ti ti-file-spreadsheet"></i> Export</button>' : '') +
                 (o.drill ? '<button type="button" class="ccc-card__link"' + drillAttr(o.drill.f) + '>' + esc(o.drill.text) + ' →</button>' : '') +
                 (o.link ? '<a class="ccc-card__link" href="' + esc(o.link.href) + '">' + esc(o.link.text) + ' →</a>' : '') + '</div>';
        return '<div class="ccc-card ' + (o.span || 's12') + (o.flush ? ' ccc-card--flush' : '') + '">' + hd + (o.body || '') +
               (o.foot ? '<div class="ccc-card__foot">' + o.foot + '</div>' : '') + '</div>';
    }
    function grid(html) { return '<div class="ccc-grid">' + html + '</div>'; }
    function gauge(p, label, color, sm) {
        return '<div class="ccc-gauge' + (sm ? ' ccc-gauge--sm' : '') + '" style="--pct:' + Math.max(0, Math.min(100, p == null ? 0 : p)) +
               ';--gauge-color:' + (color || 'var(--accent)') + '"><div class="ccc-gauge__ring"></div>' +
               '<div class="ccc-gauge__hole"><span class="ccc-gauge__pct">' + pctTxt(p) + '</span>' +
               '<span class="ccc-gauge__lbl">' + esc(label) + '</span></div></div>';
    }
    function chip(text, t, dot) {
        return '<span class="ccc-chip ccc-chip--' + (t || 'muted') + '">' + (dot ? '<span class="ccc-chip__dot"></span>' : '') + esc(text) + '</span>';
    }
    function empty(msg) { return '<div class="ccc-empty">' + esc(msg) + '</div>'; }
    /* heads: '#Name' = numeric column. rowDrills: optional drill filter per row. */
    function table(heads, body, emptyMsg, rowDrills) {
        if (!body.length) return empty(emptyMsg || 'Nothing to show.');
        var h = '<div class="ccc-tablewrap"><table class="ccc-dt"><thead><tr>';
        for (var i = 0; i < heads.length; i++) {
            var hh = heads[i], num = hh.charAt(0) === '#';
            h += '<th' + (num ? ' class="num"' : '') + '>' + esc(num ? hh.substr(1) : hh) + '</th>';
        }
        h += '</tr></thead><tbody>';
        for (var r = 0; r < body.length; r++) {
            var d = rowDrills && rowDrills[r];
            h += '<tr' + (d ? ' class="ccc-drill"' + drillAttr(d) + ' title="Show these accounts"' : '') + '>';
            for (var c = 0; c < body[r].length; c++) {
                var isNum = heads[c].charAt(0) === '#';
                h += '<td' + (isNum ? ' class="num"' : '') + '>' + body[r][c] + '</td>';
            }
            h += '</tr>';
        }
        return h + '</tbody></table></div>';
    }
    function rankRow(i, name, val, fill, sub, barCss, drill) {
        return '<div class="ccc-rankrow' + (drill ? ' ccc-drill' : '') + '"' + (drill ? drillAttr(drill) + ' title="Show these accounts"' : '') + '>' +
               '<span class="ccc-rankrow__n">' + (i == null ? '·' : i) + '</span>' +
               '<div class="ccc-rankrow__main"><span class="ccc-rankrow__name" title="' + esc(name) + '">' + esc(name) + '</span>' +
               '<div class="ccc-rankrow__barwrap"><div class="ccc-rankrow__bar" style="width:' + Math.max(0, Math.min(100, fill)) + '%' +
               (barCss ? ';background:' + barCss : '') + '"></div></div></div>' +
               '<div><div class="ccc-rankrow__val">' + val + '</div>' + (sub ? '<div class="ccc-rankrow__target">' + sub + '</div>' : '') + '</div></div>';
    }
    function barTone(p) {
        var t = tone(p, 85, 60);
        if (t === 'ok') return 'linear-gradient(90deg,var(--ok),var(--accent))';
        if (t === 'warn') return 'linear-gradient(90deg,var(--warn),var(--orange))';
        if (t === 'crit') return 'linear-gradient(90deg,var(--crit),var(--warn))';
        return '';
    }
    function spark(points) {
        if (points.length < 2) return '';
        var vals = points.map(function (p) { return n(p.Outstanding); });
        var min = Math.min.apply(null, vals), max = Math.max.apply(null, vals), rng = max - min || 1;
        var pts = vals.map(function (v, i) {
            return (i * 200 / (vals.length - 1)).toFixed(1) + ',' + (36 - (v - min) / rng * 30).toFixed(1);
        });
        return '<svg class="ccc-spark" viewBox="0 0 200 40" preserveAspectRatio="none" aria-hidden="true">' +
               '<path class="area" d="M' + pts.join(' L') + ' L200,40 L0,40 Z"></path>' +
               '<path class="line" d="M' + pts.join(' L') + '"></path></svg>';
    }
    function statusChip(name) {
        if (!name) return chip('No feedback', 'muted');
        var t = /receiv|paid|clear/i.test(name) ? 'ok' : (/problem|short|fund|dispute|avoid|no /i.test(name) ? 'crit' : 'warn');
        return chip(name, t);
    }
    function ageChip(days) {
        days = n(days);
        if (days > 60) return chip(days + 'd', 'crit');
        if (days > 0) return chip(days + 'd', 'warn');
        return chip(days === 0 ? 'Due today' : 'in ' + (-days) + 'd', 'muted');
    }
    function cei(o) {
        var open = n(o.OpeningAR), sales = n(o.SalesMonth), close = n(o.TotalAR != null ? o.TotalAR : o.Outstanding), cur = n(o.CurrentAR);
        var den = open + sales - cur;
        if (den <= 0) return null;
        return Math.max(0, Math.min(100, Math.round((open + sales - close) * 100 / den)));
    }
    // Phones/tablets: wa.me opens the WhatsApp app directly. Desktops: wa.me stops on WhatsApp's
    // "Open app / Continue to WhatsApp Web" page, so go straight to the chat in WhatsApp Web.
    var IS_MOBILE = /Android|iPhone|iPad|iPod|Mobile/i.test(navigator.userAgent || '');
    function phoneLinks(phone, message) {
        var digits = String(phone || '').replace(/[^\d]/g, '');
        if (digits.length < 8) return '<span class="ccc-muted">—</span>';
        var wa = digits.length === 10 ? '91' + digits : digits.replace(/^0+/, '');
        var text = message ? encodeURIComponent(message) : '';
        var waHref = IS_MOBILE
            ? 'https://wa.me/' + wa + (text ? '?text=' + text : '')
            : 'https://web.whatsapp.com/send?phone=' + wa + (text ? '&text=' + text : '');
        return '<span class="ccc-contact"><a href="tel:' + esc(digits) + '" title="Call ' + esc(phone) + '"><i class="ti ti-phone"></i></a>' +
               '<a href="' + esc(waHref) + '" target="_blank" rel="noopener" title="WhatsApp ' + esc(phone) + (message ? ' — opens with a payment reminder ready to edit and send' : '') + '">' +
               '<i class="ti ti-brand-whatsapp"></i></a>' +
               '<span class="ccc-contact__num">' + esc(phone) + '</span></span>';
    }
    /* Polite reminder pre-filled in the WhatsApp chat (the user reviews it and presses send). */
    function reminderText(c) {
        var over = c.bills.filter(function (b) { return n(b.DaysOver) > 0; });
        var list = over.length ? over : c.bills;
        var amt = over.length ? c.overdue : c.total;
        var nos = list.slice(0, 5).map(function (b) { return b.BillNo; }).join(', ') + (list.length > 5 ? ' and ' + (list.length - 5) + ' more' : '');
        var full = '₹' + n(amt).toLocaleString('en-IN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });   // exact amount, not "7.50L"
        return 'Dear ' + c.Customer + ',\n' +
               'This is a gentle reminder that ' + full + ' is ' + (over.length ? 'overdue' : 'outstanding') +
               ' against bill no. ' + nos + '.\n' +
               'Kindly arrange the payment at the earliest, or let us know the expected payment date.\n' +
               'Thank you.' + (D.companyName ? '\n' + D.companyName : '');
    }

    /* ---------------- chrome: role tabs + filters ---------------- */
    function renderChrome() {
        var roles = [];
        if (ACCESS.top) roles.push(['top', 'Top Management']);
        if (ACCESS.mid) roles.push(['mid', 'Mid Management']);
        roles.push(['entry', roles.length ? 'Entry Level' : 'My Collections']);
        var h = '';
        for (var i = 0; i < roles.length; i++) {
            var active = roles[i][0] === D.view;
            h += '<a role="tab" aria-selected="' + active + '" class="' + (active ? 'is-active' : '') + '" href="' +
                 esc(url({ view: roles[i][0], ex: roles[i][0] === 'mid' ? D.executiveID : 0, br: roles[i][0] === 'entry' ? 0 : D.branchID })) + '">' + roles[i][1] + '</a>';
        }
        if (rolesEl) rolesEl.innerHTML = h;

        var f = '';
        if (D.view === 'top' || D.view === 'mid') {
            var locked = n(ACCESS.lockedBranchID) > 0;
            f += '<div class="ccc-filter"><label for="cccBr">Branch' + (locked ? ' <i class="ti ti-lock" title="You can only view your own branch"></i>' : '') + '</label>' +
                 '<select id="cccBr"' + (locked ? ' disabled title="You can only view your own branch"' : '') + '>' + (locked ? '' : '<option value="0">All Branches</option>');
            rows('branchList').forEach(function (b) {
                if (locked && b.BranchID != ACCESS.lockedBranchID) return;
                f += '<option value="' + b.BranchID + '"' + (b.BranchID == D.branchID ? ' selected' : '') + '>' + esc(b.Name) + '</option>';
            });
            f += '</select></div>';
        }
        if (D.view === 'mid') {
            f += '<div class="ccc-filter"><label for="cccEx">Executive</label><select id="cccEx"><option value="0">All Executives</option>';
            rows('execList').forEach(function (e) {
                f += '<option value="' + e.ExecutiveID + '"' + (e.ExecutiveID == D.executiveID ? ' selected' : '') + '>' + esc(e.Name) + '</option>';
            });
            f += '</select></div>';
        }
        f += '<div class="ccc-filter"><label for="cccOn">As on</label><div class="ccc-filter__row">' +
             '<input type="date" id="cccOn" value="' + esc(AS_ON) + '" max="' + esc(D.today) + '" />' +
             (PAST ? '<button type="button" class="ccc-btn ccc-btn--ghost" id="cccOnToday">Today</button>' : '') + '</div></div>';
        if (D.view === 'entry') {
            f += '<div class="ccc-viewnote">Bills where <b>' + esc(D.empName || 'you') + '</b> is the collection incharge</div>';
        }
        if (ACCESS.note) f += '<div class="ccc-viewnote ccc-viewnote--info"><i class="ti ti-info-circle"></i> ' + esc(ACCESS.note) + '</div>';
        f += '<div class="ccc-filterbar__spacer"></div>';
        var age = n(D.cacheAgeMin);
        f += '<div class="ccc-asof' + (PAST ? ' ccc-asof--past' : '') + '">' + (PAST ? '<i class="ti ti-history"></i> Viewing <b>' + fmtDate(AS_ON) + '</b> · ' : '') +
             'data from <b title="' + esc(D.refreshed || '') + '">' + esc(String(D.refreshed || '').split(', ')[1] || D.refreshed || '') + '</b>' +
             (age > 0 ? ' <span class="ccc-asof__age">(' + age + ' min ago)</span>' : '') +
             '<button type="button" class="ccc-asof__btn" id="cccRefresh" title="Reload the latest figures from the database"><i class="ti ti-refresh"></i> Refresh</button></div>';
        if (filtersEl) filtersEl.innerHTML = f;
        var rf = document.getElementById('cccRefresh');
        if (rf) rf.onclick = function () {
            rf.disabled = true; rf.innerHTML = '<i class="ti ti-loader-2"></i> Refreshing…';
            main.classList.add('is-loading');
            location.href = url({ fresh: 1 });
        };

        var br = document.getElementById('cccBr'), ex = document.getElementById('cccEx');
        var on = document.getElementById('cccOn'), onToday = document.getElementById('cccOnToday');
        if (br) br.onchange = function () { location.href = url({ br: br.value, ex: 0 }); };
        if (ex) ex.onchange = function () { location.href = url({ ex: ex.value }); };
        if (on) on.onchange = function () {
            if (!on.value) return;
            var v = on.value > D.today ? D.today : on.value;
            location.href = url({ on: v === D.today ? '' : v });
        };
        if (onToday) onToday.onclick = function () { location.href = url({ on: '' }); };
    }

    /* ---------------- shared cards ---------------- */
    function noCallCard(span) {
        return card({
            span: span, title: 'No-Call Backlog', scope: TAG_NOW, drill: { text: 'View', f: { flag: 'nocall' } },
            body: '<div class="ccc-splitstat">' +
                  '<div class="ccc-drill"' + drillAttr({ flag: 'nocall', inchargeId: 'any' }) + '><span class="lbl">With Exec, 0 Calls</span><span class="val" style="color:var(--warn)">' + money(S.NoCallExecAmt) + '</span></div>' +
                  '<div class="ccc-drill"' + drillAttr({ flag: 'nocall', inchargeId: -1 }) + '><span class="lbl">Unassigned</span><span class="val" style="color:var(--crit)">' + money(S.NoCallUnassignedAmt) + '</span></div></div>' +
                  '<div class="ccc-stat__sub">' + n(S.NoCallAccounts) + ' accounts / ' + n(S.NoCallBills) + ' bills, ≥' + money(S.MinBal) +
                  ', overdue with zero calls since due date</div>' +
                  (n(S.BelowFloorBills) ? '<div class="ccc-footnote"><b>' + n(S.BelowFloorBills) + ' bills / ' + money(S.BelowFloorAmt) +
                  '</b> excluded — below ' + money(S.MinBal) + ' materiality floor</div>' : '')
        });
    }
    function coverageGauge(span, sm, label) {
        var p = pct(S.CovCalled, S.CovBase);
        return card({
            span: span, title: label || 'Call Coverage', scope: TAG_MONTH,
            body: gauge(p, sm ? 'Called' : 'Overdue bills called', toneVar(tone(p, 85, 65)), sm) +
                  '<div class="ccc-stat__sub" style="text-align:center">' + n(S.CovCalled) + ' of ' + n(S.CovBase) + ' overdue bills</div>'
        });
    }
    function onTimeGauge(span, sm, title) {
        var p = pct(S.BookedOnTime, S.BookedCalls);
        return card({
            span: span, title: title || 'Booked-Call On-Time %', scope: TAG_MONTH,
            body: gauge(p, 'On or before due', toneVar(tone(p, 85, 65)), sm) +
                  '<div class="ccc-stat__sub" style="text-align:center">' + n(S.BookedOnTime) + ' of ' + n(S.BookedCalls) + ' booked follow-ups</div>'
        });
    }
    function agingCard(span) {
        var ag = rows('aging');
        var colors = ['var(--ok)', 'var(--lime)', 'var(--warn)', 'var(--orange)', 'var(--crit)'];
        var total = n(S.TotalAR) || 1;
        var bar = '', leg = '';
        ag.forEach(function (a, i) {
            var w = n(a.Amt) * 100 / total, d = drillAttr({ bucket: a.Bucket });
            if (w > 0) bar += '<div class="ccc-stackbar__seg ccc-drill"' + d + ' title="' + esc(a.Label) + ': ' + money(a.Amt) + ' — click to see accounts" style="width:' + w.toFixed(2) +
                              '%;background:' + colors[i] + '">' + (w >= 9 ? moneyShort(a.Amt) : '') + '</div>';
            leg += '<span class="ccc-legend__row ccc-drill"' + d + '><span class="ccc-legend__dot" style="background:' + colors[i] + '"></span>' +
                   '<span class="ccc-legend__lbl">' + esc(a.Label) + '</span><span class="ccc-legend__val">' + moneyShort(a.Amt) + '</span></span>';
        });
        return card({
            span: span, title: 'Aging Distribution — ' + money(S.TotalAR) + ' total', scope: TAG_NOW,
            drill: { text: 'View accounts', f: { flag: 'all' } },
            body: '<div class="ccc-stackbar">' + bar + '</div><div class="ccc-stackbar__legend">' + leg + '</div>' +
                  '<div class="ccc-stat__sub">Days past due date (collection-plan due date, else bill date + credit days). Click a band to see its accounts.</div>'
        });
    }
    /* Donut centre: number and unit on separate lines, fewer decimals for big figures,
       and a smaller font step for long numbers so it always fits inside the ring. */
    function donutTotal(v) {
        v = n(v);
        var num, unit, a = Math.abs(v);
        if (a >= 1e7) { num = v / 1e7; unit = 'Cr'; }
        else if (a >= 1e5) { num = v / 1e5; unit = 'Lakh'; }
        else { num = v; unit = ''; }
        var an = Math.abs(num);
        var txt = unit ? num.toLocaleString('en-IN', { maximumFractionDigits: an >= 1000 ? 0 : an >= 100 ? 1 : 2, minimumFractionDigits: an >= 1000 ? 0 : an >= 100 ? 1 : 2 })
                       : Math.round(num).toLocaleString('en-IN');
        txt = '₹' + txt;
        var size = txt.length > 9 ? ' ccc-donut__total--sm' : txt.length > 7 ? ' ccc-donut__total--md' : '';
        return '<span class="ccc-donut__total' + size + '" title="' + esc(money(v)) + '">' + esc(txt) + '</span>' +
               (unit ? '<span class="ccc-donut__unit">' + unit + '</span>' : '');
    }
    // share of a total as a percentage; below 1% shows "<1%" rather than a misleading 0%
    function pctOf(v, total) {
        var p = n(v) * 100 / (n(total) || 1);
        return p > 0 && p < 1 ? '<1%' : Math.round(p) + '%';
    }
    function statusCard(span) {
        var st = rows('status');
        var palette = ['var(--crit)', 'var(--warn)', 'var(--accent)', '#6366f1', 'var(--lime)', '#94a3b8'];
        var list = st.slice(0, 5);
        if (st.length > 5) {
            var other = { Status: 'Other', Amt: 0, parts: st.slice(5) };
            st.slice(5).forEach(function (x) { other.Amt += n(x.Amt); });
            list.push(other);
        }
        var total = 0;
        list.forEach(function (x) { total += n(x.Amt); });
        if (!total) return card({ span: span, title: "Why It's Overdue", scope: TAG_NOW, body: empty('No overdue balance.') });
        var acc = 0, stops = [], leg = '';
        list.forEach(function (x, i) {
            var from = acc; acc += n(x.Amt) * 100 / total;
            stops.push(palette[i] + ' ' + from.toFixed(2) + '% ' + acc.toFixed(2) + '%');
            var canDrill = !x.parts;
            // "Other": hover (or keyboard focus) lists the statuses folded into it, each with its share of all overdue
            var tip = x.parts ? '<div class="ccc-othertip" role="tooltip"><div class="ccc-othertip__hd">Other includes ' + x.parts.length + ' statuses</div>' +
                x.parts.map(function (p) {
                    return '<div class="ccc-othertip__row ccc-drill"' + drillAttr({ status: p.Status === 'No feedback yet' ? '' : p.Status }) + ' title="Show these accounts">' +
                           '<span class="ccc-othertip__lbl">' + esc(p.Status) + '</span><span class="ccc-othertip__amt">' + moneyShort(p.Amt) +
                           '</span><b>' + pctOf(p.Amt, total) + '</b><i class="ti ti-chevron-right"></i></div>';
                }).join('') + '<div class="ccc-othertip__ft">Click a status to see its accounts, or click <b>Other</b> for all of them</div></div>' : '';
            leg += '<div class="ccc-legend__row' + (canDrill ? ' ccc-drill"' + drillAttr({ status: x.Status === 'No feedback yet' ? '' : x.Status })
                                                    : ' ccc-legend__row--other ccc-drill"' + drillAttr({ statuses: x.parts.map(function (p) { return p.Status === 'No feedback yet' ? '' : p.Status; }) }) + ' tabindex="0" aria-label="Other: ' + esc(x.parts.map(function (p) { return p.Status + ' ' + pctOf(p.Amt, total); }).join(', ')) + '"') +
                   '><span class="ccc-legend__dot" style="background:' + palette[i] + '"></span>' +
                   '<span class="ccc-legend__lbl"' + (canDrill ? ' title="' + esc(x.Status) + '"' : '') + '>' + esc(x.Status) +
                   (canDrill ? '' : ' <i class="ti ti-info-circle"></i>') + '</span>' +
                   '<span class="ccc-legend__val">' + Math.round(n(x.Amt) * 100 / total) + '%</span>' + tip + '</div>';
        });
        return card({
            span: span, title: "Why It's Overdue — " + money(total), scope: TAG_NOW,
            body: '<div class="ccc-donutrow"><div class="ccc-donut" style="--donut-bg:conic-gradient(' + stops.join(',') + ')">' +
                  '<div class="ccc-donut__ring"></div><div class="ccc-donut__hole">' + donutTotal(total) +
                  '<span class="ccc-donut__totallbl">Overdue</span></div></div><div class="ccc-legend">' + leg + '</div></div>' +
                  '<div class="ccc-stat__sub">Grouped by the latest collection-feedback status on each overdue bill</div>'
        });
    }
    function branchCards() {
        var br = rows('branches');
        if (!br.length) return empty('No branch data.');
        return '<div class="ccc-branchgrid">' + br.map(function (b) {
            var c = cei(b), p90 = pct(b.Over90AR, b.Outstanding);
            return '<a class="ccc-branchcard" href="' + esc(url({ br: b.BranchID })) + '" title="Filter the dashboard to ' + esc(b.Name) + '">' +
                   '<div class="ccc-branchcard__name"><span class="ccc-dot" style="background:' + toneVar(tone(c, CEI_TARGET, 65)) + '"></span><span class="nm">' + esc(b.Name) + '</span></div>' +
                   '<div class="ccc-kv">Outstanding <b>' + money(b.Outstanding) + '</b></div>' +
                   '<div class="ccc-kv">CEI <b>' + pctTxt(c) + '</b></div>' +
                   '<div class="ccc-kv">90+ days <b>' + pctTxt(p90) + '</b></div></a>';
        }).join('') + '</div>';
    }

    /* ======================================================================
       ACCOUNTS — customer-level worklist built from the worklist result set.
       Used as the "Accounts" tab (Top / Mid) and "My Worklist" tab (Entry);
       every clickable number on the dashboard drills into it.
       ====================================================================== */
    var WL = rows('worklist');
    var BUCKETS = ['Current (not yet due)', '1-30 days overdue', '31-60 days overdue', '61-90 days overdue', '90+ days overdue'];
    var FLAGS = [
        ['all', 'All open'], ['overdue', 'Overdue'], ['90', '90+ days'], ['risk', 'High risk'], ['nocall', 'No call since due'],
        ['followup', 'Follow-up due'], ['escalated', 'Escalated'], ['unassigned', 'Unassigned']
    ];
    /* Follow-up date coloured exactly like the Collection Follow-up report:
       0 red = date passed · 1 blue = within aOptions[208] days · 2 green = later / none */
    function fuChip(date, flag) {
        if (!date) return '<span class="ccc-muted">—</span>';
        flag = flag == null ? 2 : +flag;
        var tone = flag === 0 ? 'crit' : flag === 1 ? 'info' : 'ok';
        var tip = flag === 0 ? 'Follow-up date has passed' : flag === 1 ? 'Due within ' + n(S && S.FollowupPlusDays) + ' days' : 'Follow-up is later';
        return '<span class="ccc-chip ccc-chip--' + tone + '" title="' + tip + '"><span class="ccc-chip__dot"></span>' + fmtDate(date) + '</span>';
    }
    function escChip(r) {
        if (!r.EscalateTo) return '';
        return '<span class="ccc-chip ccc-chip--warn" title="Escalated on ' + fmtDate(r.EscDate) + (r.EscalateReason ? ' - ' + esc(r.EscalateReason) : '') +
               (r.OrigIncharge ? ' (was ' + esc(r.OrigIncharge) + ')' : '') + '"><i class="ti ti-arrow-big-up-lines"></i> Escalated</span>';
    }
    var ACC = { flag: 'overdue', q: '', bucket: null, customerId: null, inchargeId: null, status: null, risk: null,
                sort: 'overdue', dir: -1, limit: 100, open: {} };

    /* ---------------- customer risk score (0-100) ----------------
       Five transparent factors, each with a ceiling, so the popover can show
       exactly why a customer scores what it does:
         Oldest overdue age ....... up to 35  (180+ days = full)
         Share of balance overdue . up to 20
         Share of balance 90+ ..... up to 15
         Past payment lateness .... up to 20  (avg 60+ days late on bills paid in the last 12 months;
                                               8 if nothing was paid in that time)
         Engagement ............... up to 10  (overdue bill with no call since due = 10,
                                               latest status is a problem = 6)
       Bands: 70+ High, 40-69 Medium, below 40 Low.                        */
    var HIST = {};
    rows('custHistory').forEach(function (h) { HIST[h.CustomerID] = h; });
    var RISK = {};
    function riskFor(c) {
        var f = [];
        var total = c.total || 1;
        var age = Math.max(0, n(c.oldest));
        f.push({ label: 'Oldest overdue bill', detail: age > 0 ? age + ' days past due' : 'nothing overdue', pts: Math.min(35, age / 180 * 35), max: 35 });
        f.push({ label: 'Balance overdue', detail: Math.round(c.overdue * 100 / total) + '% of ' + money(c.total), pts: 20 * c.overdue / total, max: 20 });
        f.push({ label: 'Balance 90+ days', detail: Math.round(c.over90 * 100 / total) + '% (' + money(c.over90) + ')', pts: 15 * c.over90 / total, max: 15 });
        var h = HIST[c.CustomerID];
        if (h && n(h.PaidBills) > 0) {
            f.push({ label: 'Past payment lateness', detail: 'avg ' + Math.round(n(h.AvgDaysLate)) + ' days late on ' + n(h.PaidBills) + ' paid bill' + (n(h.PaidBills) === 1 ? '' : 's') +
                     ' (' + n(h.PaidOnTime) + ' on time)', pts: Math.min(20, n(h.AvgDaysLate) / 60 * 20), max: 20 });
        } else {
            f.push({ label: 'Past payment lateness', detail: 'no bills paid in the last 12 months', pts: 8, max: 20 });
        }
        var noCall = c.bills.some(function (b) { return n(b.DaysOver) > 0 && n(b.CallsSinceDue) === 0; });
        var problem = c.lastStatus && /problem|short|fund|dispute|avoid|no /i.test(c.lastStatus);
        f.push({ label: 'Engagement', detail: noCall ? 'overdue bill with no call since due' : (problem ? 'latest feedback: ' + c.lastStatus : 'being followed up'),
                 pts: noCall ? 10 : (problem ? 6 : 0), max: 10 });
        var score = 0;
        f.forEach(function (x) { x.pts = Math.round(x.pts); score += x.pts; });
        score = Math.min(100, score);
        return { score: score, band: score >= 70 ? 'high' : (score >= 40 ? 'medium' : 'low'), factors: f };
    }
    function computeRisk() {
        RISK = {};
        groupCustomers(WL).forEach(function (c) { RISK[c.CustomerID] = riskFor(c); });
    }
    var BAND = { high: ['High', 'crit'], medium: ['Medium', 'warn'], low: ['Low', 'ok'] };
    function riskBadge(cid) {
        var r = RISK[cid];
        if (!r) return '—';
        return '<button type="button" class="ccc-risk ccc-risk--' + r.band + '" data-risk="' + cid + '" aria-label="Risk ' + r.score + ' of 100, ' +
               BAND[r.band][0] + '. Show why">' + '<span class="ccc-risk__n">' + r.score + '</span><span class="ccc-risk__b">' + BAND[r.band][0] + '</span></button>';
    }
    var ACC_TAB = D.view === 'entry' ? 'worklist' : 'accounts';

    function bucketOf(days) { days = n(days); return days <= 0 ? 0 : days <= 30 ? 1 : days <= 60 ? 2 : days <= 90 ? 3 : 4; }
    function billPasses(r) {
        var f = ACC.flag, over = n(r.DaysOver) > 0;
        if (f === 'overdue' && !over) return false;
        if (f === '90' && n(r.DaysOver) <= 90) return false;
        if (f === 'nocall' && !(over && n(r.CallsSinceDue) === 0 && n(r.Balance) >= n(S.MinBal))) return false;
        if (f === 'followup' && !(r.NextFollowupOn && r.NextFollowupOn <= AS_ON)) return false;
        if (f === 'unassigned' && r.InchargeID) return false;
        if (f === 'escalated' && !r.EscalateTo) return false;
        if (ACC.bucket != null && bucketOf(r.DaysOver) !== ACC.bucket) return false;
        if (ACC.customerId != null && r.CustomerID != ACC.customerId) return false;
        if (ACC.inchargeId === -1 && r.InchargeID) return false;
        if (ACC.inchargeId === 'any' && !r.InchargeID) return false;
        if (typeof ACC.inchargeId === 'number' && ACC.inchargeId > 0 && r.InchargeID != ACC.inchargeId) return false;
        if (ACC.status != null && (!over || (Array.isArray(ACC.status) ? ACC.status.indexOf(r.LastStatus || '') < 0 : (r.LastStatus || '') !== ACC.status))) return false;
        if (f === 'risk' && !(RISK[r.CustomerID] && RISK[r.CustomerID].band === 'high')) return false;
        if (ACC.risk && !(RISK[r.CustomerID] && RISK[r.CustomerID].band === ACC.risk)) return false;
        if (ACC.q) {
            var hay = (r.Customer + ' ' + (r.City || '') + ' ' + r.BillNo + ' ' + (r.Incharge || '') + ' ' + (r.Phone || '')).toLowerCase();
            if (hay.indexOf(ACC.q) < 0) return false;
        }
        return true;
    }
    function groupCustomers(bills) {
        var map = {}, list = [];
        bills.forEach(function (r) {
            var c = map[r.CustomerID];
            if (!c) {
                c = map[r.CustomerID] = { CustomerID: r.CustomerID, Customer: r.Customer, City: r.City, Phone: r.Phone, Branch: r.Branch,
                                          bills: [], total: 0, overdue: 0, over90: 0, oldest: null, calls: 0, lastFb: null, lastStatus: null,
                                          next: null, nextFlag: 2, incharges: {}, unassigned: 0, unadj: n(r.CustUnAdj), escalated: 0 };
                list.push(c);
            }
            c.bills.push(r);
            if (r.EscalateTo) c.escalated++;
            c.total += n(r.Balance);
            if (n(r.DaysOver) > 0) c.overdue += n(r.Balance);
            if (n(r.DaysOver) > 90) c.over90 += n(r.Balance);
            if (c.oldest == null || n(r.DaysOver) > c.oldest) c.oldest = n(r.DaysOver);
            c.calls += n(r.Calls);
            if (r.LastFb && (!c.lastFb || r.LastFb > c.lastFb)) { c.lastFb = r.LastFb; c.lastStatus = r.LastStatus; }
            if (r.NextFollowupOn && (!c.next || r.NextFollowupOn < c.next)) { c.next = r.NextFollowupOn; c.nextFlag = r.ColorFlag == null ? 2 : +r.ColorFlag; }
            if (r.InchargeID) c.incharges[r.Incharge || ('#' + r.InchargeID)] = 1; else c.unassigned++;
        });
        return list;
    }
    function sortCustomers(list) {
        var key = ACC.sort, dir = ACC.dir;
        var val = {
            overdue: function (c) { return c.overdue; },
            balance: function (c) { return c.total; },
            oldest: function (c) { return n(c.oldest); },
            risk: function (c) { return RISK[c.CustomerID] ? RISK[c.CustomerID].score : 0; },
            name: function (c) { return String(c.Customer || '').toLowerCase(); },
            next: function (c) { return c.next || '9999'; }
        }[key] || function (c) { return c.overdue; };
        return list.sort(function (a, b) {
            var x = val(a), y = val(b);
            if (x < y) return -dir;
            if (x > y) return dir;
            return b.overdue - a.overdue;
        });
    }
    function sortHead(key, label, num) {
        var on = ACC.sort === key;
        return '<th' + (num ? ' class="num"' : '') + ' aria-sort="' + (on ? (ACC.dir > 0 ? 'ascending' : 'descending') : 'none') + '">' +
               '<button type="button" class="ccc-sorthd' + (on ? ' is-on' : '') + '" data-accsort="' + key + '">' + esc(label) +
               '<i class="ti ' + (on ? (ACC.dir > 0 ? 'ti-arrow-up' : 'ti-arrow-down') : 'ti-arrows-sort') + '"></i></button></th>';
    }
    function customerBills(customerId) {
        return WL.filter(function (r) { return r.CustomerID == customerId; })
                 .sort(function (a, b) { return n(b.DaysOver) - n(a.DaysOver); });
    }

    function accountsShell() {
        return '<div class="ccc-card ccc-card--flush s12 ccc-acc" id="cccAcc">' +
               '<div class="ccc-acc__bar">' +
               '<div class="ccc-acc__flags" role="group" aria-label="Show">' +
               FLAGS.filter(function (f) { return D.view !== 'entry' || f[0] !== 'unassigned'; }).map(function (f) {
                   return '<button type="button" class="ccc-pill" data-accflag="' + f[0] + '">' + f[1] + '</button>';
               }).join('') + '</div>' +
               '<div class="ccc-acc__search"><i class="ti ti-search"></i><input type="search" id="cccAccQ" placeholder="Search customer, bill no, city, phone…" autocomplete="off" /></div>' +
               '<button type="button" class="ccc-iconlink" data-export="accounts" title="Download the filtered bills as Excel (CSV)"><i class="ti ti-file-spreadsheet"></i> Export</button>' +
               '</div>' +
               '<div class="ccc-acc__active" id="cccAccActive"></div>' +
               '<div id="cccAccList"></div>' +
               '</div>';
    }
    function renderAccounts() {
        var box = document.getElementById('cccAcc');
        if (!box) return;
        computeRisk();          // cheap; keeps scores current after a feedback save or assignment
        Array.prototype.forEach.call(box.querySelectorAll('[data-accflag]'), function (b) {
            var on = b.getAttribute('data-accflag') === ACC.flag;
            b.classList.toggle('is-active', on);
            b.setAttribute('aria-pressed', on ? 'true' : 'false');
        });
        var q = document.getElementById('cccAccQ');
        if (q && q.value.toLowerCase() !== ACC.q) q.value = ACC.q;

        // active drill filters, each removable
        var act = [];
        if (ACC.bucket != null) act.push(['bucket', BUCKETS[ACC.bucket]]);
        if (ACC.customerId != null) {
            var cb = customerBills(ACC.customerId)[0];
            act.push(['customerId', 'Customer: ' + (cb ? cb.Customer : '#' + ACC.customerId)]);
        }
        if (ACC.inchargeId === -1) act.push(['inchargeId', 'Unassigned only']);
        else if (ACC.inchargeId === 'any') act.push(['inchargeId', 'Has an incharge']);
        else if (ACC.inchargeId) {
            var ex = null;
            rows('executives').concat(rows('execList')).forEach(function (e) { if (e.ExecutiveID == ACC.inchargeId) ex = e; });
            act.push(['inchargeId', 'Incharge: ' + (ex ? ex.Name : '#' + ACC.inchargeId)]);
        }
        if (ACC.status != null) act.push(['status', Array.isArray(ACC.status)
            ? 'Last status: Other (' + ACC.status.map(function (x) { return x || 'No feedback yet'; }).join(', ') + ')'
            : 'Last status: ' + (ACC.status || 'No feedback yet')]);
        if (ACC.risk) act.push(['risk', 'Risk: ' + BAND[ACC.risk][0]]);
        document.getElementById('cccAccActive').innerHTML = act.length
            ? act.map(function (a) {
                return '<span class="ccc-filterchip">' + esc(a[1]) + '<button type="button" data-accclear="' + a[0] + '" aria-label="Remove filter ' + esc(a[1]) + '">✕</button></span>';
            }).join('') + '<button type="button" class="ccc-linkbtn" data-accclear="*">Clear all</button>'
            : '';

        var bills = WL.filter(billPasses);
        var custs = sortCustomers(groupCustomers(bills));
        var totBal = 0, totOver = 0;
        custs.forEach(function (c) { totBal += c.total; totOver += c.overdue; });

        var entry = D.view === 'entry';
        var h = '<div class="ccc-acc__summary"><b>' + custs.length + '</b> customer' + (custs.length === 1 ? '' : 's') + ' · <b>' + bills.length + '</b> bill' +
                (bills.length === 1 ? '' : 's') + ' · balance <b>' + money(totBal) +
                '</b> · overdue <b>' + money(totOver) + '</b>' +
                (WL.length >= WORKLIST_CAP ? ' <span class="ccc-warnnote">Only the ' + WORKLIST_CAP + ' oldest open bills are loaded — filter by branch or executive to narrow.</span>' : '') + '</div>';
        if (!custs.length) {
            document.getElementById('cccAccList').innerHTML = h + empty('No accounts match these filters.');
            return;
        }
        h += '<div class="ccc-tablewrap ccc-tablewrap--tall"><table class="ccc-dt ccc-acc__table"><thead><tr>' +
             '<th style="width:28px"></th>' + sortHead('name', 'Customer') + (entry ? '' : '<th>Incharge</th>') +
             sortHead('risk', 'Risk') + '<th class="num">Bills</th>' + sortHead('balance', 'Balance', true) + sortHead('overdue', 'Overdue', true) +
             sortHead('oldest', 'Oldest', true) + '<th>Last Feedback</th>' + sortHead('next', 'Next Follow-up') + '<th>Contact</th><th>Actions</th></tr></thead><tbody>';
        custs.slice(0, ACC.limit).forEach(function (c) {
            var open = !!ACC.open[c.CustomerID];
            var inch = Object.keys(c.incharges);
            var nextLate = c.next && c.next <= AS_ON;
            h += '<tr class="ccc-acc__cust' + (open ? ' is-open' : '') + '">' +
                 '<td><button type="button" class="ccc-expander" data-acctoggle="' + c.CustomerID + '" aria-expanded="' + open + '" aria-label="Show bills for ' + esc(c.Customer) + '">' +
                 '<i class="ti ti-chevron-right"></i></button></td>' +
                 '<td><span class="cust">' + esc(c.Customer) + '</span><span class="cust__sub">' + esc([c.City, entry ? '' : c.Branch].filter(Boolean).join(' · ')) + '</span></td>' +
                 (entry ? '' : '<td>' + (inch.length ? esc(inch.join(', ')) : '') +
                     (c.escalated ? ' ' + chip(c.escalated + ' escalated', 'warn') : '') +
                     (c.unassigned ? (inch.length ? '<br>' : '') + (ACCESS.assign
                         ? '<button type="button" class="ccc-btn ccc-btn--warn ccc-btn--xs" data-assign="' + c.CustomerID + '">Assign (' + c.unassigned + ')</button>'
                         : chip('Unassigned', 'crit')) : '') + '</td>') +
                 '<td>' + riskBadge(c.CustomerID) + '</td>' +
                 '<td class="num">' + c.bills.length + '</td>' +
                 '<td class="num">' + moneyShort(c.total) +
                     (c.unadj > 0 ? '<span class="cust__sub" title="Unadjusted credit on this customer\'s ledger (advances / on-account receipts)">' + moneyShort(c.unadj) + ' unadj.</span>' : '') + '</td>' +
                 '<td class="num">' + (c.overdue ? '<b>' + moneyShort(c.overdue) + '</b>' : '—') + '</td>' +
                 '<td class="num">' + ageChip(c.oldest) + '</td>' +
                 '<td>' + statusChip(c.lastStatus) + (c.lastFb ? '<span class="cust__sub">' + fmtDate(c.lastFb) + ' · ' + c.calls + ' call' + (c.calls === 1 ? '' : 's') + '</span>' : '') + '</td>' +
                 '<td>' + fuChip(c.next, c.nextFlag) + '</td>' +
                 '<td>' + phoneLinks(c.Phone, reminderText(c)) + '</td>' +
                 '<td><div class="ccc-rowactions"><button type="button" data-feedback="' + c.CustomerID + '" title="Log a call / feedback"><i class="ti ti-message-plus"></i> Feedback</button></div></td>' +
                 '</tr>';
            if (open) {
                var cols = entry ? 11 : 12;
                h += '<tr class="ccc-acc__bills"><td colspan="' + cols + '"><div class="ccc-subtable"><table class="ccc-dt ccc-dt--sub"><thead><tr>' +
                     '<th>Bill Reference</th><th>Due Date</th><th class="num">Overdue</th><th class="num">Bill Amt</th><th class="num">Balance</th><th>Plan</th>' +
                     (entry ? '' : '<th>Follow-up Incharge</th>') + '<th class="num">Calls</th><th>Last Feedback</th><th>Next Follow-up</th><th>Actions</th></tr></thead><tbody>';
                c.bills.sort(function (a, b) { return n(b.DaysOver) - n(a.DaysOver); }).forEach(function (r) {
                    h += '<tr><td>' + esc(r.BillRef || r.BillNo) + '<span class="cust__sub">' + fmtDate(r.BillDate) + (r.AgeDays != null ? ' · ' + n(r.AgeDays) + 'd old' : '') + '</span></td>' +
                         '<td>' + fmtDate(r.DueDate) + (r.HasPlan == 0 ? '<span class="cust__sub" title="No collection plan - due date from credit days">no plan</span>' : '') + '</td>' +
                         '<td class="num">' + ageChip(r.DaysOver) + '</td>' +
                         '<td class="num">' + moneyShort(r.BillAmt) + '</td><td class="num">' + moneyShort(r.Balance) +
                         (n(r.Received) ? '<span class="cust__sub">recd ' + moneyShort(r.Received) + '</span>' : '') + '</td>' +
                         '<td>' + esc(r.PlanName || 'Credit days') + '</td>' +
                         (entry ? '' : '<td>' + (r.Incharge ? esc(r.Incharge) : chip('Unassigned', 'crit')) + (r.EscalateTo ? ' ' + escChip(r) : '') +
                              (r.EscalateTo && r.OrigIncharge && r.OrigIncharge !== r.Incharge ? '<span class="cust__sub">was ' + esc(r.OrigIncharge) + '</span>' : '') + '</td>') +
                         '<td class="num">' + (n(r.Calls) ? n(r.Calls) : chip('0', n(r.DaysOver) > 0 ? 'crit' : 'muted')) + '</td>' +
                         '<td>' + statusChip(r.LastStatus) + (r.Remarks ? '<span class="cust__sub ccc-tdnote" title="' + esc(r.Remarks) + '">' + esc(r.Remarks) + '</span>' : '') + '</td>' +
                         '<td>' + fuChip(r.NextFollowupOn, r.ColorFlag) + (entry && r.EscalateTo ? ' ' + escChip(r) : '') + '</td>' +
                         '<td><div class="ccc-rowactions">' +
                         '<button type="button" data-feedback="' + c.CustomerID + '" data-sale="' + r.SaleID + '"><i class="ti ti-message-plus"></i> Feedback</button>' +
                         '<a href="../Sales/TN_InvoiceV1.aspx?id=' + encodeURIComponent(r.SaleID) + '&amp;SessFlag=1" target="_blank" title="Open this invoice in edit mode">Open Bill</a>' +
                         '<a href="../Sales/TN_Receipts.aspx" target="_blank">Receipt</a></div></td></tr>';
                });
                h += '</tbody></table></div></td></tr>';
            }
        });
        h += '</tbody></table></div>';
        if (custs.length > ACC.limit) {
            h += '<div class="ccc-acc__more"><button type="button" class="ccc-btn ccc-btn--ghost" data-accmore="1">Show ' +
                 Math.min(100, custs.length - ACC.limit) + ' more of ' + (custs.length - ACC.limit) + ' remaining</button></div>';
        }
        document.getElementById('cccAccList').innerHTML = h;
        fitToScreen();
    }

    /* jump from any dashboard number into the Accounts tab with a filter */
    function drill(f) {
        ACC.bucket = f.bucket != null ? +f.bucket : null;
        ACC.customerId = f.customerId != null ? f.customerId : null;
        ACC.inchargeId = f.inchargeId === 'any' ? 'any' : (f.inchargeId != null ? +f.inchargeId : null);
        ACC.status = f.statuses ? f.statuses.slice() : (f.status != null ? f.status : null);
        ACC.risk = f.risk || null;
        if (f.risk) { ACC.sort = 'risk'; ACC.dir = -1; }
        ACC.q = '';
        ACC.flag = f.flag || (ACC.bucket != null || ACC.customerId != null ? 'all' : 'overdue');
        ACC.limit = 100;
        if (ACC.customerId != null) ACC.open[ACC.customerId] = true;
        if (TAB_SELECT[D.view]) TAB_SELECT[D.view](ACC_TAB);
        renderAccounts();
        var box = document.getElementById('cccAcc');
        if (box && box.scrollIntoView) box.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }

    /* ---------------- open escalations (Follow-up report's Escalate popup -> txSales_Escalate) ---------------- */
    function escalationsCard(span) {
        var es = rows('escalations');
        if (!es.length) {
            return card({ span: span, title: 'Open Escalations', scope: TAG_NOW,
                          body: empty('No open bills are escalated.') + '<div class="ccc-stat__sub">Escalations are raised from the Escalate link on the Collection Follow-up report.</div>' });
        }
        var byReason = {}, total = 0;
        es.forEach(function (e) {
            var k = e.Reason || 'Not specified';
            byReason[k] = byReason[k] || { n: 0, amt: 0 };
            byReason[k].n++; byReason[k].amt += n(e.Balance); total += n(e.Balance);
        });
        var reasons = Object.keys(byReason).sort(function (a, b) { return byReason[b].amt - byReason[a].amt; });
        var maxAmt = reasons.length ? byReason[reasons[0]].amt : 1;
        var bars = reasons.map(function (k) {
            return rankRow(null, k, moneyShort(byReason[k].amt), byReason[k].amt * 100 / maxAmt, byReason[k].n + ' bill' + (byReason[k].n === 1 ? '' : 's'),
                           'linear-gradient(90deg,var(--warn),var(--orange))', { flag: 'escalated' });
        }).join('');
        var tbl = table(['Customer', 'Bill', 'Reason', 'Escalated To', '#Escalated', '#Balance', 'Acted since'], es.slice(0, 25).map(function (e) {
            return ['<span class="cust">' + esc(e.Customer) + '<span class="cust__sub">was ' + esc(e.OrigIncharge || 'unassigned') + '</span></span>',
                    esc(e.BillRef), esc(e.Reason), esc(e.EscalatedTo || '—'),
                    fmtDate(e.EscDate) + '<span class="cust__sub">' + n(e.EscAgeDays) + 'd ago</span>',
                    moneyShort(e.Balance), n(e.ActedSince) ? chip('Feedback logged', 'ok') : chip('No action yet', 'crit')];
        }), 'No open escalations.', es.slice(0, 25).map(function (e) { return { customerId: e.CustomerID }; }));
        return card({
            span: span, flush: true, title: 'Open Escalations — ' + es.length + ' bill' + (es.length === 1 ? '' : 's') + ' · ' + money(total), scope: TAG_NOW, exp: 'open-escalations',
            drill: { text: 'View in Accounts', f: { flag: 'escalated' } },
            body: '<div class="ccc-escgrid"><div class="ccc-escgrid__bars">' + bars + '</div><div class="ccc-escgrid__tbl">' + tbl + '</div></div>'
        });
    }

    /* ---------------- risk summary card (Top + Mid) ---------------- */
    function riskCard(span) {
        computeRisk();
        var custs = groupCustomers(WL);
        var tot = { high: { n: 0, amt: 0 }, medium: { n: 0, amt: 0 }, low: { n: 0, amt: 0 } }, all = 0;
        custs.forEach(function (c) { var r = RISK[c.CustomerID]; tot[r.band].n++; tot[r.band].amt += c.total; all += c.total; });
        var tiles = ['high', 'medium', 'low'].map(function (b) {
            var share = all ? Math.round(tot[b].amt * 100 / all) : 0;
            return '<button type="button" class="ccc-band ccc-band--' + b + ' ccc-drill"' + drillAttr({ risk: b, flag: 'all' }) + '>' +
                   '<span class="ccc-band__hd">' + chip(BAND[b][0] + ' risk', BAND[b][1], true) + '</span>' +
                   '<span class="ccc-band__val">' + money(tot[b].amt) + '</span>' +
                   '<span class="ccc-band__sub">' + tot[b].n + ' customer' + (tot[b].n === 1 ? '' : 's') + ' · ' + share + '% of balance</span>' +
                   '<span class="ccc-band__bar"><span style="width:' + share + '%"></span></span></button>';
        }).join('');
        var top = custs.slice().sort(function (a, b) { return RISK[b.CustomerID].score - RISK[a.CustomerID].score || b.overdue - a.overdue; }).slice(0, 6);
        var list = top.length ? top.map(function (c, i) {
            var r = RISK[c.CustomerID];
            var why = r.factors.slice().sort(function (a, b) { return b.pts - a.pts; })[0];
            return rankRow(i + 1, c.Customer, r.score + ' <span class="ccc-muted">/100</span>', r.score, esc(why.label + ': ' + why.detail),
                           'var(--' + BAND[r.band][1] + ')', { customerId: c.CustomerID });
        }).join('') : empty('No open balances.');
        return card({
            span: span, title: 'Customer Risk', scope: TAG_NOW,
            body: '<div class="ccc-riskcard"><div class="ccc-bands">' + tiles + '</div>' +
                  '<div class="ccc-riskcard__list"><div class="ccc-riskcard__hd">Highest risk <button type="button" class="ccc-linkbtn" data-riskhelp="1">How is this scored?</button></div>' + list + '</div></div>'
        });
    }

    /* ======================================================================
       TRENDS — four small multiples on one shared month axis (never a dual
       axis). Hover/keyboard moves one crosshair across all four; click a
       month to reload the whole dashboard as on that month-end.
       ====================================================================== */
    var TR = { range: 12, hover: null, table: false };
    var TR_PANELS = [
        { key: 'ar', title: 'Outstanding vs 90+ days', unit: 'money', kind: 'line', goodUp: false,
          series: [{ k: 'out', name: 'Outstanding', c: 1 }, { k: 'o90', name: '90+ days', c: 2 }] },
        { key: 'cei', title: 'Collection efficiency (CEI)', unit: 'pct', kind: 'line', goodUp: true, max: 100, target: CEI_TARGET,
          series: [{ k: 'cei', name: 'CEI', c: 1 }] },
        { key: 'dso', title: 'Days sales outstanding (DSO)', unit: 'days', kind: 'line', goodUp: false,
          series: [{ k: 'dso', name: 'DSO', c: 1 }] },
        { key: 'flow', title: 'Billed vs collected', unit: 'money', kind: 'bar', goodUp: true,
          series: [{ k: 'sales', name: 'Billed', c: 1 }, { k: 'coll', name: 'Collected', c: 2 }] }
    ];
    var TR_HELP = {
        ar: 'Open balance at each month-end, and the part of it more than 90 days past due.',
        cei: '(Opening AR + month\'s billing − closing AR) ÷ (opening AR + billing − not-yet-due AR). Target ' + CEI_TARGET + '%.',
        dso: 'Outstanding ÷ last 3 months\' billing × days in those 3 months. Lower is better.',
        flow: 'Invoices raised vs receipts entered in each month.'
    };
    function trendPoints() {
        var t = rows('trend');
        var pts = t.map(function (r, i) {
            var prev = i > 0 ? t[i - 1] : null;
            var out = n(r.Outstanding), cur = n(r.CurrentAR), sales = n(r.SalesMonth), cei = null;
            if (prev) {
                var open = n(prev.Outstanding), den = open + sales - cur;
                if (den > 0) cei = Math.max(0, Math.min(100, (open + sales - out) * 100 / den));
            }
            var d = parseD(r.MonthEnd);
            var monthEnd = new Date(d.getFullYear(), d.getMonth() + 1, 0).getDate() === d.getDate();
            return {
                date: r.MonthEnd, d: d, partial: !monthEnd,
                label: MONTHS[d.getMonth()] + (monthEnd ? '' : ' ' + d.getDate()),
                out: out, o90: n(r.Over90AR), p90: out > 0 ? n(r.Over90AR) * 100 / out : null,
                cei: cei, dso: n(r.Sales3M) > 0 ? out / n(r.Sales3M) * n(r.Days3M) : null,
                sales: sales, coll: n(r.CollectedMonth)
            };
        });
        return pts.slice(1).slice(-TR.range);      // the first row only supplies the opening balance for CEI
    }
    function fmtUnit(unit, v) {
        if (v == null || isNaN(v)) return '—';
        if (unit === 'money') return money(v);
        if (unit === 'pct') return Math.round(v) + '%';
        return Math.round(v) + ' days';
    }
    function fmtAxis(unit, v) {
        if (unit === 'pct') return Math.round(v) + '%';
        if (unit === 'days') return Math.round(v) + 'd';
        var a = Math.abs(v);
        if (a >= 1e7) return '₹' + +(v / 1e7).toFixed(2) + 'Cr';     // + trims trailing zeros: 1.25, 2.5, 5
        if (a >= 1e5) return '₹' + +(v / 1e5).toFixed(2) + 'L';
        if (a >= 1e3) return '₹' + +(v / 1e3).toFixed(0) + 'k';
        return '₹' + Math.round(v);
    }
    function niceMax(v) {
        if (!(v > 0)) return 1;
        var e = Math.pow(10, Math.floor(Math.log(v) / Math.LN10)), f = v / e;
        return (f <= 1 ? 1 : f <= 2 ? 2 : f <= 2.5 ? 2.5 : f <= 5 ? 5 : 10) * e;
    }
    function trendsShell() {
        var h = '<div class="ccc-trbar">' +
                '<div class="ccc-seg" role="group" aria-label="Range">' +
                [6, 12].map(function (m) { return '<button type="button" data-trrange="' + m + '" class="' + (TR.range === m ? 'is-on' : '') + '" aria-pressed="' + (TR.range === m) + '">' + m + ' months</button>'; }).join('') +
                '</div>' +
                '<span class="ccc-trbar__hint"><i class="ti ti-hand-click"></i> Hover to compare months · click a month to open the dashboard as on that date</span>' +
                '<span class="ccc-card__spacer"></span>' +
                '<button type="button" class="ccc-iconlink" data-trtable="1" aria-pressed="' + TR.table + '"><i class="ti ti-table"></i> ' + (TR.table ? 'Charts' : 'Table') + '</button>' +
                '<button type="button" class="ccc-iconlink" data-export="trends"><i class="ti ti-file-spreadsheet"></i> Export</button>' +
                '</div>';
        h += '<div id="cccTrCharts" class="ccc-grid"' + (TR.table ? ' hidden' : '') + '>' + TR_PANELS.map(function (p) {
            return '<div class="ccc-card s6 ccc-trcard"><div class="ccc-card__hd"><span class="ccc-card__title">' + esc(p.title) + '</span>' +
                   '<span class="ccc-card__spacer"></span><span class="ccc-info" tabindex="0" title="' + esc(TR_HELP[p.key]) + '" aria-label="' + esc(TR_HELP[p.key]) + '"><i class="ti ti-info-circle"></i></span></div>' +
                   '<div class="ccc-trhead" id="cccTrHead-' + p.key + '"></div>' +
                   (p.series.length > 1 ? '<div class="ccc-trlegend">' + p.series.map(function (s) {
                       return '<span><i class="ccc-key ccc-key--' + p.kind + '" style="--k:var(--series-' + s.c + ')"></i>' + esc(s.name) + '</span>';
                   }).join('') + '</div>' : '') +
                   '<div class="ccc-chart" id="cccTr-' + p.key + '" tabindex="0" role="img" aria-label="' + esc(p.title) + ' trend. Use left and right arrow keys to read months, Enter to open that month."></div></div>';
        }).join('') + '</div>';
        h += '<div id="cccTrTable"' + (TR.table ? '' : ' hidden') + '></div>';
        return h;
    }
    function renderTrends() {
        var charts = document.getElementById('cccTrCharts');
        if (!charts) return;
        var pts = trendPoints();
        if (TR.table) { renderTrendTable(pts); return; }
        if (!charts.offsetParent) return;          // tab hidden — draw when it is shown
        TR_PANELS.forEach(function (p) { drawPanel(p, pts); });
        updateHover();
    }
    function renderTrendTable(pts) {
        var el = document.getElementById('cccTrTable');
        if (!el) return;
        el.innerHTML = '<div class="ccc-card ccc-card--flush s12">' + table(
            ['Month', '#Outstanding', '#90+ days', '#90+ share', '#CEI', '#DSO', '#Billed', '#Collected'],
            pts.map(function (p) {
                return [fmtDate(p.date) + (p.partial ? ' <span class="ccc-muted">(to date)</span>' : ''), moneyShort(p.out), moneyShort(p.o90),
                        fmtUnit('pct', p.p90), fmtUnit('pct', p.cei), fmtUnit('days', p.dso), moneyShort(p.sales), moneyShort(p.coll)];
            }), 'No history yet.', pts.map(function () { return null; })) + '</div>';
    }
    function drawPanel(p, pts) {
        var el = document.getElementById('cccTr-' + p.key);
        var head = document.getElementById('cccTrHead-' + p.key);
        if (!el) return;
        if (!pts.length) { el.innerHTML = empty('No history yet.'); return; }

        // headline: latest value + change vs the previous point, coloured by whether that's good
        var mainK = p.key === 'flow' ? 'coll' : p.series[0].k;
        var last = pts[pts.length - 1][mainK], prev = pts.length > 1 ? pts[pts.length - 2][mainK] : null;
        var dh = '';
        if (last != null && prev != null && prev !== 0) {
            var ch = p.unit === 'money' ? (last - prev) * 100 / Math.abs(prev) : last - prev;
            var good = (ch > 0) === p.goodUp;
            if (Math.abs(ch) >= 0.05) dh = '<span class="ccc-stat__delta ' + (good ? 'ccc-good' : 'ccc-bad') + '"><i class="ti ' + (ch > 0 ? 'ti-trending-up' : 'ti-trending-down') + '"></i> ' +
                (p.unit === 'money' ? Math.abs(ch).toFixed(1) + '%' : Math.abs(Math.round(ch)) + (p.unit === 'pct' ? ' pts' : ' days')) + ' vs ' + pts[pts.length - 2].label + '</span>';
        }
        if (head) head.innerHTML = '<span class="ccc-trhead__val">' + fmtUnit(p.unit, last) + '</span>' +
            (p.key === 'flow' ? '<span class="ccc-trhead__sub">collected in ' + pts[pts.length - 1].label + ' · billed ' + money(pts[pts.length - 1].sales) + '</span>'
                              : p.key === 'ar' ? '<span class="ccc-trhead__sub">90+ is ' + fmtUnit('pct', pts[pts.length - 1].p90) + ' of it</span>' : '') + dh;

        var W = Math.max(260, el.clientWidth), H = 200, m = { l: 50, r: 16, t: 14, b: 28 };
        var iw = W - m.l - m.r, ih = H - m.t - m.b, band = iw / pts.length;
        var vals = [];
        pts.forEach(function (pt) { p.series.forEach(function (s) { if (pt[s.k] != null) vals.push(pt[s.k]); }); });
        var max = p.max || niceMax(Math.max.apply(null, vals.concat([p.target || 0, 1])) * 1.05);
        var xOf = function (i) { return m.l + band * (i + 0.5); };
        var yOf = function (v) { return m.t + ih - Math.max(0, v) / max * ih; };

        var s = '<svg width="' + W + '" height="' + H + '" viewBox="0 0 ' + W + ' ' + H + '" class="ccc-svg" aria-hidden="true">';
        for (var t = 0; t <= 4; t++) {                                             // recessive grid + y labels
            var tv = max * t / 4, ty = yOf(tv);
            s += '<line x1="' + m.l + '" x2="' + (W - m.r) + '" y1="' + ty + '" y2="' + ty + '" class="ccc-gl' + (t === 0 ? ' is-base' : '') + '"/>' +
                 '<text x="' + (m.l - 8) + '" y="' + (ty + 3.5) + '" class="ccc-axis" text-anchor="end">' + fmtAxis(p.unit, tv) + '</text>';
        }
        var step = Math.max(1, Math.ceil(pts.length * 38 / iw));                   // thin x labels when narrow
        pts.forEach(function (pt, i) {
            if (i % step && i !== pts.length - 1) return;
            var lab = pt.label + (i === 0 || pt.d.getMonth() === 0 ? ' ' + String(pt.d.getFullYear()).slice(2) : '');
            s += '<text x="' + xOf(i) + '" y="' + (H - 8) + '" class="ccc-axis' + (i === pts.length - 1 ? ' is-now' : '') + '" text-anchor="middle">' + esc(lab) + '</text>';
        });
        if (p.target != null) {
            var yt = yOf(p.target);
            s += '<line x1="' + m.l + '" x2="' + (W - m.r) + '" y1="' + yt + '" y2="' + yt + '" class="ccc-target"/>' +
                 '<text x="' + (W - m.r) + '" y="' + (yt - 5) + '" class="ccc-axis" text-anchor="end">Target ' + p.target + '%</text>';
        }
        if (p.kind === 'bar') {
            var ns = p.series.length, bw = Math.max(3, Math.min(18, (band * 0.72 - (ns - 1) * 2) / ns));
            pts.forEach(function (pt, i) {
                var x0 = xOf(i) - (bw * ns + (ns - 1) * 2) / 2;
                p.series.forEach(function (se, j) {
                    var v = pt[se.k] || 0, y = yOf(v), x = x0 + j * (bw + 2), hgt = m.t + ih - y;
                    if (hgt < 0.5) return;
                    var r = Math.min(4, bw / 2, hgt);                             // 4px rounded data-end, square at the baseline
                    s += '<path class="ccc-bar" data-i="' + i + '" style="fill:var(--series-' + se.c + ')" d="M' + x + ',' + (m.t + ih) + 'V' + (y + r) + 'Q' + x + ',' + y + ' ' + (x + r) + ',' + y +
                         'H' + (x + bw - r) + 'Q' + (x + bw) + ',' + y + ' ' + (x + bw) + ',' + (y + r) + 'V' + (m.t + ih) + 'Z"/>';
                });
            });
        } else {
            var ends = [];
            p.series.forEach(function (se) {
                var d = '', pen = false, lastI = -1;
                pts.forEach(function (pt, i) {
                    var v = pt[se.k];
                    if (v == null) { pen = false; return; }
                    d += (pen ? 'L' : 'M') + xOf(i).toFixed(1) + ',' + yOf(v).toFixed(1);
                    pen = true; lastI = i;
                });
                s += '<path class="ccc-line" style="stroke:var(--series-' + se.c + ')" d="' + d + '"/>';
                if (lastI >= 0) ends.push({ se: se, x: xOf(lastI), y: yOf(pts[lastI][se.k]), v: pts[lastI][se.k] });
            });
            // end-point markers with a surface ring (values live in the headline + tooltip)
            ends.forEach(function (e) {
                s += '<circle cx="' + e.x + '" cy="' + e.y + '" r="4" class="ccc-dot" style="fill:var(--series-' + e.se.c + ')"/>';
            });
        }
        // crosshair + hover markers (positioned by updateHover), and the hit layer on top
        s += '<line class="ccc-xhair" y1="' + m.t + '" y2="' + (m.t + ih) + '" x1="0" x2="0" style="display:none"/>';
        p.series.forEach(function (se) { if (p.kind !== 'bar') s += '<circle class="ccc-hdot" data-s="' + se.k + '" r="4.5" cx="0" cy="0" style="display:none;fill:var(--series-' + se.c + ')"/>'; });
        s += '<rect class="ccc-hit" x="' + m.l + '" y="0" width="' + iw + '" height="' + H + '"/></svg>' +
             '<div class="ccc-tip" role="status" aria-live="polite" hidden></div>';
        el.innerHTML = s;
        el._geo = { p: p, pts: pts, xOf: xOf, yOf: yOf, band: band, m: m, W: W };
    }
    function setHover(i) { TR.hover = i; updateHover(); }
    function updateHover() {
        TR_PANELS.forEach(function (p) {
            var el = document.getElementById('cccTr-' + p.key);
            if (!el || !el._geo) return;
            var g = el._geo, i = TR.hover, svg = el.querySelector('svg'), tip = el.querySelector('.ccc-tip');
            var xh = svg.querySelector('.ccc-xhair');
            var on = i != null && i >= 0 && i < g.pts.length;
            var x = on ? g.xOf(i) : 0;
            xh.setAttribute('x1', x); xh.setAttribute('x2', x);
            xh.style.display = on ? '' : 'none';
            Array.prototype.forEach.call(svg.querySelectorAll('.ccc-hdot'), function (c) {
                var v = on ? g.pts[i][c.getAttribute('data-s')] : null;
                c.style.display = v == null ? 'none' : '';
                if (v != null) { c.setAttribute('cx', x); c.setAttribute('cy', g.yOf(v)); }
            });
            Array.prototype.forEach.call(svg.querySelectorAll('.ccc-bar'), function (b) {
                b.classList.toggle('is-dim', on && +b.getAttribute('data-i') !== i);
            });
            if (!on) { tip.hidden = true; return; }
            var pt = g.pts[i];
            // one tooltip, every series: value first (strong), name second, keyed by a short stroke
            tip.innerHTML = '<div class="ccc-tip__hd">' + (pt.partial ? fmtDate(pt.date) + ' (month to date)' : MONTHS[pt.d.getMonth()] + ' ' + pt.d.getFullYear()) + '</div>' +
                g.p.series.map(function (se) {
                    return '<div class="ccc-tip__row"><i class="ccc-key ccc-key--line" style="--k:var(--series-' + se.c + ')"></i><b>' + fmtUnit(g.p.unit, pt[se.k]) + '</b><span>' + esc(se.name) + '</span></div>';
                }).join('') +
                (g.p.key === 'ar' ? '<div class="ccc-tip__row ccc-tip__row--sub"><span>90+ share</span><b>' + fmtUnit('pct', pt.p90) + '</b></div>' : '') +
                (g.p.key === 'flow' ? '<div class="ccc-tip__row ccc-tip__row--sub"><span>Collected ÷ billed</span><b>' + (pt.sales ? Math.round(pt.coll * 100 / pt.sales) + '%' : '—') + '</b></div>' : '') +
                (pt.date !== AS_ON ? '<div class="ccc-tip__ft"><i class="ti ti-click"></i> Click to view as on ' + fmtDate(pt.date) + '</div>' : '<div class="ccc-tip__ft">This is the date you are viewing</div>');
            tip.hidden = false;
            var tw = tip.offsetWidth || 170;
            var left = x + 12;
            if (left + tw > g.W - 4) left = x - tw - 12;
            tip.style.left = Math.max(4, left) + 'px';
            tip.style.top = '8px';
        });
    }
    function trendIndexFromEvent(e, el) {
        var svg = el.querySelector('svg');
        if (!svg || !el._geo || !svg.createSVGPoint) return null;
        var pt = svg.createSVGPoint(); pt.x = e.clientX; pt.y = e.clientY;
        var loc = pt.matrixTransform(svg.getScreenCTM().inverse());
        var g = el._geo, i = Math.floor((loc.x - g.m.l) / g.band);
        return Math.max(0, Math.min(g.pts.length - 1, i));
    }
    function openTrendMonth(i) {
        var pts = trendPoints();
        if (i == null || !pts[i] || pts[i].date === AS_ON) return;
        main.classList.add('is-loading');
        location.href = url({ on: pts[i].date >= D.today ? '' : pts[i].date });
    }
    function exportTrends() {
        var lines = [['Month end', 'Outstanding', '90+ days', '90+ share %', 'CEI %', 'DSO days', 'Billed', 'Collected']];
        trendPoints().forEach(function (p) {
            lines.push([fmtDate(p.date) + (p.partial ? ' (to date)' : ''), p.out.toFixed(2), p.o90.toFixed(2), p.p90 == null ? '' : p.p90.toFixed(1),
                        p.cei == null ? '' : p.cei.toFixed(1), p.dso == null ? '' : p.dso.toFixed(0), p.sales.toFixed(2), p.coll.toFixed(2)]);
        });
        download('trends', lines);
    }

    /* ---------------- popover (risk breakdown / scoring help) ---------------- */
    var pop;
    function showPop(anchor, html) {
        if (!pop) { pop = document.createElement('div'); pop.className = 'ccc-pop'; pop.setAttribute('role', 'dialog'); app.appendChild(pop); }
        pop.innerHTML = html;
        pop.hidden = false;
        var z = parseFloat(document.body.style.zoom) || 1;          // the app bar CSS-zooms the page to fit
        var r = anchor.getBoundingClientRect();
        var pw = pop.offsetWidth, ph = pop.offsetHeight, vw = document.documentElement.clientWidth / z, vh = window.innerHeight / z;
        var left = Math.min(r.left / z, vw - pw - 12), top = r.bottom / z + 6;
        if (top + ph > vh - 8) top = r.top / z - ph - 6;
        pop.style.left = Math.max(8, left) + 'px';
        pop.style.top = Math.max(8, top) + 'px';
        pop._anchor = anchor;
        var close = pop.querySelector('[data-popclose]');
        if (close) close.focus();
    }
    function hidePop() {
        if (pop && !pop.hidden) { pop.hidden = true; if (pop._anchor && pop._anchor.focus) try { pop._anchor.focus(); } catch (e) { } }
    }
    function riskPopHtml(cid) {
        var r = RISK[cid], c = customerBills(cid)[0];
        if (!r || !c) return '';
        return '<div class="ccc-pop__hd"><b>' + esc(c.Customer) + '</b><button type="button" class="ccc-modal__x" data-popclose="1" aria-label="Close">✕</button></div>' +
               '<div class="ccc-pop__score">' + chip(BAND[r.band][0] + ' risk', BAND[r.band][1], true) + ' <b>' + r.score + '</b> / 100</div>' +
               r.factors.map(function (f) {
                   return '<div class="ccc-factor"><div class="ccc-factor__top"><span>' + esc(f.label) + '</span><b>' + f.pts + ' / ' + f.max + '</b></div>' +
                          '<div class="ccc-factor__bar"><span style="width:' + Math.round(f.pts * 100 / f.max) + '%"></span></div>' +
                          '<div class="ccc-factor__detail">' + esc(f.detail) + '</div></div>';
               }).join('') +
               '<div class="ccc-pop__ft">Score = sum of the five factors. 70+ High · 40–69 Medium · below 40 Low.</div>';
    }
    function riskHelpHtml() {
        return '<div class="ccc-pop__hd"><b>How the risk score works</b><button type="button" class="ccc-modal__x" data-popclose="1" aria-label="Close">✕</button></div>' +
               '<div class="ccc-pop__txt">Each customer gets up to 100 points from five things the dashboard already knows:</div>' +
               '<ul class="ccc-pop__list"><li><b>35</b> — how old the oldest overdue bill is (180+ days = full)</li>' +
               '<li><b>20</b> — share of the balance that is overdue</li><li><b>15</b> — share of the balance over 90 days</li>' +
               '<li><b>20</b> — how late they paid bills settled in the last 12 months (60+ days late = full; 8 if nothing was paid)</li>' +
               '<li><b>10</b> — engagement: an overdue bill with no call since due (10) or a problem status in the latest feedback (6)</li></ul>' +
               '<div class="ccc-pop__ft">70+ High · 40–69 Medium · below 40 Low. Click any score in Accounts to see its breakdown.</div>';
    }

    /* ---------------- TOP MANAGEMENT ---------------- */
    function renderTop() {
        var trend = rows('trend').slice(-6);
        var last = trend.length ? n(trend[trend.length - 1].Outstanding) : n(S.TotalAR);
        var prev = trend.length > 1 ? n(trend[trend.length - 2].Outstanding) : null;
        var delta = prev ? Math.round((last - prev) * 1000 / prev) / 10 : null;
        var deltaHtml = delta == null ? '' :
            '<span class="ccc-stat__delta ' + (delta > 0 ? 'ccc-bad' : (delta < 0 ? 'ccc-good' : 'ccc-neutral')) + '">' +
            (delta > 0 ? '▲ ' : (delta < 0 ? '▼ ' : '')) + Math.abs(delta) + '% vs last month-end</span>';
        var ceiP = cei(S);
        var tgtP = pct(S.CollectedMonth, S.TargetMonth);
        var tc = tabCollector('top');
        var h = '';

        h = tc.start('exposure', 'Exposure & Trend', 'ti-chart-line', h);
        h += grid(
            card({
                span: 's3', title: 'Total Outstanding (AR)', scope: TAG_NOW,
                body: '<div class="ccc-stat__value ccc-drill"' + drillAttr({ flag: 'all' }) + ' title="Show all open accounts">' + money(S.TotalAR) + '</div><div>' + deltaHtml + '</div>' + spark(trend) +
                      '<div class="ccc-stat__sub">' + (trend.length ? fmtMonth(trend[0].MonthEnd) + ' → ' + fmtMonth(trend[trend.length - 1].MonthEnd) + ' · ' : '') +
                      n(S.OpenBills) + ' open bills</div>' +
                      (n(S.UnadjustedAR) > 0 ? '<div class="ccc-stat__sub" title="Credits on these customers\' ledgers not yet adjusted to any bill (advances / on-account receipts) - the Follow-up report\'s UnAdjusted column">' +
                          'Unadjusted credits <b>' + money(S.UnadjustedAR) + '</b> · net <b>' + money(n(S.TotalAR) - n(S.UnadjustedAR)) + '</b></div>' : '')
            }) +
            card({
                span: 's3', title: 'Collection Efficiency', scope: TAG_MONTH,
                body: gauge(ceiP, 'Target ' + CEI_TARGET + '%', toneVar(tone(ceiP, CEI_TARGET, 65))) +
                      '<div class="ccc-stat__sub" style="text-align:center">(Opening AR + Sales − Closing AR) ÷ (Opening AR + Sales − Not-yet-due AR)</div>'
            }) +
            card({
                span: 's3', title: 'Collected This Month', scope: TAG_MONTH,
                body: '<div class="ccc-stat__value">' + money(S.CollectedMonth) + '</div>' +
                      '<div class="ccc-stat__sub">' + n(S.ReceiptsMonth) + ' receipts</div><div class="ccc-divider"></div>' +
                      '<div class="ccc-stat__sub">' + (n(S.TargetMonth) > 0 ? 'Target <b>' + money(S.TargetMonth) + '</b> · achieved <b>' + pctTxt(tgtP) + '</b>'
                                                                         : 'No executive targets set for this month') + '</div>'
            }) +
            card({
                span: 's3', title: 'Sales Order Backlog', scope: TAG_NOW,
                body: '<div class="ccc-stat__value">' + money(S.SOBacklogAmt) + '</div>' +
                      '<div class="ccc-stat__sub">' + n(S.SOBacklogCnt) + ' open, un-completed orders</div><div class="ccc-divider"></div>' +
                      '<div class="ccc-stat__sub ccc-drill"' + drillAttr({ flag: 'overdue' }) + '>Overdue AR <b style="color:var(--warn)">' + money(S.OverdueAR) + '</b> · ' + n(S.OverdueBills) + ' bills</div>'
            }) +
            agingCard('s7') +
            statusCard('s5')
        );

        h = tc.start('calling', 'Calling Coverage', 'ti-phone-call', h);
        h += grid(noCallCard('s4') + coverageGauge('s4') + onTimeGauge('s4'));

        h = tc.start('branches', 'Concentration & Branches', 'ti-building-community', h);
        var topc = rows('topCustomers'), maxC = topc.length ? n(topc[0].Amt) : 1;
        var tcHtml = topc.length ? topc.map(function (c, i) {
            return rankRow(i + 1, c.Name, moneyShort(c.Amt), n(c.Amt) * 100 / maxC, n(c.Bills) + ' bills · ' + moneyShort(c.OverdueAmt) + ' overdue', '',
                           { customerId: c.CustomerID });
        }).join('') : empty('No open balances.');
        h += grid(
            card({ span: 's5', title: 'Top Exposure — by Customer', scope: TAG_NOW, body: tcHtml }) +
            card({ span: 's7', title: 'Branch Comparison', scope: TAG_NOW, body: branchCards() }) +
            riskCard('s12')
        );

        h = tc.start('trends', 'Trends', 'ti-chart-histogram', h);
        h += trendsShell();

        h = tc.start('forward', 'Forward Look', 'ti-calendar-dollar', h);
        var fc = rows('forecast')[0] || {};
        var fmax = Math.max(n(fc.Due60), 1);
        var col = function (amt, lbl) {
            return '<div class="ccc-forecast__col"><span class="ccc-forecast__amt">' + money(amt) + '</span>' +
                   '<div class="ccc-forecast__bar" style="height:' + Math.max(3, Math.round(n(amt) * 100 / fmax)) + '%"></div>' +
                   '<span class="ccc-forecast__lbl">' + lbl + '</span></div>';
        };
        h += grid(card({
            span: 's12', title: 'Cash-Flow Forecast — bills falling due', scope: 'Next 60 Days', fwd: true,
            drill: { text: 'Not-yet-due accounts', f: { bucket: 0 } },
            body: '<div class="ccc-forecast">' + col(fc.Due7, 'Next 7 days') + col(fc.Due30, 'Next 30 days') + col(fc.Due60, 'Next 60 days') + '</div>' +
                  '<div class="ccc-footnote">Cumulative open balance of bills whose due date falls in the window. Separately, <b>' + money(fc.FollowUp7) +
                  '</b> of balance has a follow-up call booked in the next 7 days.</div>'
        }));

        h = tc.start('accounts', 'Accounts', 'ti-users', h);
        h += accountsShell();
        return tc.end(h);
    }

    /* ---------------- MID MANAGEMENT ---------------- */
    function renderMid() {
        var ex = rows('executives');
        var tc = tabCollector('mid');
        var h = '';

        h = tc.start('team', 'Team Performance', 'ti-trophy', h);
        var withT = ex.filter(function (e) { return n(e.Target) > 0 || n(e.Collected) > 0; });
        var lb = withT.length ? withT.slice(0, 10).map(function (e, i) {
            var p = pct(e.Collected, e.Target);
            return rankRow(i + 1, e.Name, moneyShort(e.Collected), p == null ? 100 : p,
                           n(e.Target) > 0 ? '/ ' + moneyShort(e.Target) + ' · ' + p + '%' : 'no target set', barTone(p), { inchargeId: e.ExecutiveID });
        }).join('') : empty('No targets or collections this month.');
        h += grid(
            card({ span: 's6', title: 'Executive Leaderboard — Collected vs Target', scope: TAG_MONTH, body: lb }) +
            onTimeGauge('s3', false, 'Follow-up Compliance') +
            card({
                span: 's3', title: 'Calls Logged', scope: TAG_MONTH,
                body: '<div class="ccc-stat__value">' + n(S.CallsMonth) + '</div>' +
                      '<div class="ccc-stat__sub">Collection feedback entries this month</div><div class="ccc-divider"></div>' +
                      '<div class="ccc-stat__sub">Coverage <b>' + pctTxt(pct(S.CovCalled, S.CovBase)) + '</b> of overdue bills</div>'
            })
        );

        h = tc.start('coverage', 'Calling Coverage by Executive', 'ti-phone-call', h);
        var covList = ex.filter(function (e) { return n(e.CovBase) > 0 || n(e.CallsMonth) > 0; });
        var covRows = covList.map(function (e) {
            var cp = pct(e.CovCalled, e.CovBase), op = pct(e.BookedOnTime, e.BookedCalls);
            return ['<span class="cust">' + esc(e.Name) + '</span>',
                    chip(pctTxt(cp), tone(cp, 85, 65)), chip(pctTxt(op), tone(op, 85, 65)),
                    String(n(e.CallsMonth)), moneyShort(e.NoCallAmt)];
        });
        h += grid(
            card({
                span: 's7', flush: true, title: 'No-Call Backlog — by Executive', scope: TAG_NOW, exp: 'no-call-by-executive',
                body: table(['Executive', '#Coverage %', '#On-Time %', '#Calls', '#No-Call ₹'], covRows, 'No overdue bills with an incharge.',
                            covList.map(function (e) { return { flag: 'nocall', inchargeId: e.ExecutiveID }; })),
                foot: '<div class="ccc-footnote">Balances below <b>' + money(S.MinBal) + '</b> excluded — <b>' + n(S.BelowFloorBills) + ' bills / ' +
                      money(S.BelowFloorAmt) + '</b> not counted above.</div>'
            }) +
            card({
                span: 's5', title: 'Unassigned Overdue Accounts', scope: TAG_NOW,
                drill: n(S.UnassignedAmt) > 0 ? { text: 'Assign now', f: { flag: 'unassigned' } } : null,
                body: '<div class="ccc-stat__value" style="color:' + (n(S.UnassignedAmt) > 0 ? 'var(--crit)' : 'var(--ok)') + '">' + money(S.UnassignedAmt) + '</div>' +
                      '<div class="ccc-stat__sub">' + n(S.UnassignedAccounts) + ' accounts with an overdue balance and no collection incharge</div>' +
                      (n(S.UnassignedAmt) > 0 ? '<div>' + chip('Needs manager assignment', 'crit', true) + '</div>' : '<div>' + chip('All overdue bills have an owner', 'ok', true) + '</div>') +
                      (D.executiveID ? '<div class="ccc-footnote">Filtered to one executive — unassigned bills are only counted under “All Executives”.</div>' : '')
            })
        );

        h = tc.start('effort', 'Call Effort vs. Outcome', 'ti-scale', h);
        var perCall = ex.filter(function (e) { return n(e.CallsMonth) > 0; }).map(function (e) { return n(e.Collected) / n(e.CallsMonth); }).sort(function (a, b) { return a - b; });
        var median = perCall.length ? perCall[Math.floor(perCall.length / 2)] : 0;
        var effList = ex.filter(function (e) { return n(e.CallsMonth) > 0 || n(e.OverdueAR) > 0 || n(e.Collected) > 0; });
        var effRows = effList.map(function (e) {
            var calls = n(e.CallsMonth), rpc = calls ? n(e.Collected) / calls : null;
            var t = rpc == null ? 'muted' : (rpc >= median ? 'ok' : (rpc >= median / 2 ? 'warn' : 'crit'));
            return ['<span class="cust">' + esc(e.Name) + '</span>',
                    n(e.CustomersCalled) ? (calls / n(e.CustomersCalled)).toFixed(1) : '—',
                    moneyShort(e.OverdueAR), moneyShort(e.Collected),
                    chip(rpc == null ? 'no calls' : Math.round(rpc).toLocaleString('en-IN'), t)];
        });
        h += grid(card({
            span: 's12', flush: true, title: 'Avg. Calls vs. Pending Due vs. Collected', scope: TAG_MONTH, exp: 'call-effort-vs-outcome',
            body: table(['Executive', '#Avg Calls / Customer', '#Pending Due', '#Collected', '#₹ Collected / Call'], effRows, 'No activity this month.',
                        effList.map(function (e) { return { inchargeId: e.ExecutiveID }; })),
            foot: '<div class="ccc-stat__sub">High calls with low ₹/call flags effort that isn\'t converting — a coaching signal, not just a coverage gap. ' +
                  'Colours compare against the team median (₹' + Math.round(median).toLocaleString('en-IN') + ' / call).</div>'
        }));

        h = tc.start('trends', 'Trends', 'ti-chart-histogram', h);
        h += trendsShell();

        h = tc.start('exceptions', 'Exceptions Requiring Action', 'ti-alert-octagon', h);
        h += grid(escalationsCard('s12') + riskCard('s12'));
        var bp = rows('brokenPromises').slice(0, 25);
        var st = rows('stale').slice(0, 25);
        var pa = rows('planAdherence');
        var saleCust = {};
        WL.forEach(function (r) { saleCust[r.SaleID] = r.CustomerID; });
        var maxOver = 1;
        ex.forEach(function (e) { maxOver = Math.max(maxOver, n(e.OverdueAR)); });
        var overdueByExec = ex.filter(function (e) { return n(e.OverdueAR) > 0; })
            .sort(function (a, b) { return n(b.OverdueAR) - n(a.OverdueAR); }).slice(0, 8)
            .map(function (e, i) {
                return rankRow(i + 1, e.Name, moneyShort(e.OverdueAR), n(e.OverdueAR) * 100 / maxOver, '90+: ' + moneyShort(e.Over90AR), '',
                               { flag: 'overdue', inchargeId: e.ExecutiveID });
            }).join('');
        h += grid(
            card({
                span: 's6', flush: true, title: 'Broken Promises — plan due date passed', scope: TAG_NOW, exp: 'broken-promises',
                body: table(['Customer', 'Plan', 'Due Date', '#Overdue', '#Balance'], bp.map(function (r) {
                    return ['<span class="cust">' + esc(r.Customer) + '<span class="cust__sub">' + esc(r.Incharge || 'Unassigned') + '</span></span>',
                            esc(r.PlanName), fmtDate(r.DueDate), ageChip(r.DaysOver), moneyShort(r.Balance)];
                }), 'No missed collection-plan dates.', bp.map(function (r) { return saleCust[r.SaleID] != null ? { customerId: saleCust[r.SaleID] } : null; }))
            }) +
            card({
                span: 's6', flush: true, title: 'Stale Accounts — silent > ' + STALE_DAYS + ' days', scope: TAG_NOW, exp: 'stale-accounts',
                body: table(['Customer', 'Incharge', 'Last Feedback', '#Silent For', '#Overdue'], st.map(function (r) {
                    return ['<span class="cust">' + esc(r.Customer) + '</span>', esc(r.Incharge || 'Unassigned'),
                            r.LastFeedback ? fmtDate(r.LastFeedback) : chip('Never', 'muted'),
                            chip(n(r.SilentDays) + 'd', n(r.SilentDays) > 14 ? 'crit' : 'warn'), moneyShort(r.Amt)];
                }), 'Every overdue account has recent feedback.', st.map(function (r) { return { customerId: r.CustomerID }; }))
            }) +
            card({
                span: 's7', title: 'Overdue — by Executive', scope: TAG_NOW,
                body: overdueByExec || empty('No overdue balances.')
            }) +
            card({
                span: 's5', title: 'Collection Plan Adherence — by Type', scope: TAG_MONTH,
                body: (pa.length ? pa.map(function (r) {
                    var p = pct(r.PaidBills, r.DueBills);
                    return rankRow(null, r.PlanName, pctTxt(p), p, n(r.PaidBills) + ' of ' + n(r.DueBills) + ' paid', 'var(--' + tone(p, 85, 60) + ')');
                }).join('') : empty('No bills fell due this month.')) +
                      '<div class="ccc-stat__sub">Bills due between the 1st and ' + (PAST ? fmtDate(AS_ON) : 'today') + ' that are now fully collected</div>'
            })
        );

        h = tc.start('accounts', 'Accounts', 'ti-users', h);
        h += accountsShell();
        return tc.end(h);
    }

    /* ---------------- ENTRY LEVEL ---------------- */
    function renderEntry() {
        var h = '';
        var me = null;
        rows('executives').forEach(function (e) { if (e.ExecutiveID == D.executiveID) me = e; });
        me = me || { Target: S.TargetMonth, Collected: S.CollectedMonth, Accounts: 0 };
        var fups = WL.filter(function (r) { return r.NextFollowupOn && r.NextFollowupOn <= AS_ON; })
                     .sort(function (a, b) { return a.NextFollowupOn < b.NextFollowupOn ? -1 : 1; });
        var bp = rows('brokenPromises');

        var escToMe = WL.filter(function (r) { return r.EscalateTo && r.EscalateTo == D.executiveID; });
        if (bp.length || fups.length || escToMe.length) {
            h += '<div class="ccc-alertbar"><i class="ti ti-alert-triangle"></i> You have <b>' + bp.length + ' broken promise' + (bp.length === 1 ? '' : 's') +
                 '</b> and <b class="ccc-drill"' + drillAttr({ flag: 'followup' }) + '>' + fups.length + ' follow-up' + (fups.length === 1 ? '' : 's') + '</b> due ' +
                 (PAST ? 'by ' + fmtDate(AS_ON) : 'today or earlier') + '.' +
                 (escToMe.length ? ' <b class="ccc-drill"' + drillAttr({ flag: 'escalated' }) + '>' + escToMe.length + ' bill' + (escToMe.length === 1 ? ' was' : 's were') +
                     ' escalated to you</b>.' : '') + '</div>';
        } else {
            h += '<div class="ccc-alertbar ccc-alertbar--ok"><i class="ti ti-circle-check"></i> You\'re all caught up — no follow-ups due and no missed plan dates.</div>';
        }

        var tp = pct(me.Collected, me.Target);
        var remaining = Math.max(0, n(me.Target) - n(me.Collected));
        var fuHtml = fups.length ? fups.slice(0, 6).map(function (r) {
            var late = r.NextFollowupOn < AS_ON;
            return '<div class="ccc-rankrow ccc-rankrow--2"><div class="ccc-rankrow__main ccc-drill"' + drillAttr({ customerId: r.CustomerID }) + '>' +
                   '<span class="ccc-rankrow__name" title="' + esc(r.Customer) + '">' + esc(r.Customer) + '</span>' +
                   '<span class="ccc-rankrow__target" style="text-align:left">Bill ' + esc(r.BillNo) + ' · ' + moneyShort(r.Balance) + '</span></div>' +
                   '<div class="ccc-fu__side">' + chip(late ? 'Overdue ' + fmtDate(r.NextFollowupOn) : 'Due today', late ? 'crit' : 'warn') +
                   '<button type="button" class="ccc-btn ccc-btn--xs" data-feedback="' + r.CustomerID + '" data-sale="' + r.SaleID + '"><i class="ti ti-message-plus"></i></button></div></div>';
        }).join('') + (fups.length > 6 ? '<button type="button" class="ccc-linkbtn"' + drillAttr({ flag: 'followup' }) + '>+' + (fups.length - 6) + ' more in My Worklist →</button>' : '')
            : empty(PAST ? 'No follow-ups were due by ' + fmtDate(AS_ON) + '.' : 'No follow-ups due today.');

        var custSet = {};
        WL.forEach(function (r) { custSet[r.CustomerID] = 1; });

        var tc = tabCollector('entry');          // alert bar above stays visible on every tab
        h = tc.start('today', 'My Day', 'ti-sun', h);
        h += grid(
            card({
                span: 's4', title: 'My Target', scope: TAG_MONTH,
                body: '<div class="ccc-mytarget">' + gauge(tp, 'Achieved', toneVar(tone(tp, 85, 60)), true) +
                      '<div class="ccc-mytarget__figs"><span class="big">' + money(me.Collected) + '</span>' +
                      '<span class="sub">' + (n(me.Target) > 0 ? 'of ' + money(me.Target) + ' target' : 'No target set this month') + '</span>' +
                      (n(me.Target) > 0 ? '<span class="sub">' + money(remaining) + ' remaining · ' + n(S.DaysLeftInMonth) + ' days left</span>' : '') +
                      '</div></div>'
            }) +
            card({ span: 's4', title: "Today's Follow-ups", scope: PAST ? TAG_NOW : 'Today', body: fuHtml }) +
            card({
                span: 's4', title: 'My Book Snapshot', scope: TAG_NOW,
                body: '<div class="ccc-kv ccc-drill"' + drillAttr({ flag: 'all' }) + '>Total assigned <b>' + money(S.TotalAR) + '</b></div>' +
                      '<div class="ccc-kv ccc-drill"' + drillAttr({ flag: 'overdue' }) + '>Overdue <b style="color:var(--warn)">' + money(S.OverdueAR) + '</b></div>' +
                      '<div class="ccc-kv ccc-drill"' + drillAttr({ flag: '90' }) + '>90+ days <b style="color:var(--crit)">' + money(S.Over90AR) + '</b></div>' +
                      '<div class="ccc-kv">Accounts on my list <b>' + (n(me.Accounts) || Object.keys(custSet).length) + '</b></div>' +
                      '<div class="ccc-kv">Open bills <b>' + n(S.OpenBills) + '</b></div>'
            })
        );

        h = tc.start('calling', 'My Calling Numbers', 'ti-phone-call', h);
        h += grid(
            coverageGauge('s3', true, 'My Coverage') +
            onTimeGauge('s3', true, 'My On-Time %') +
            card({
                span: 's3', title: 'My Calls', scope: TAG_MONTH,
                body: '<div class="ccc-stat__value">' + n(S.CallsMonth) + '</div><div class="ccc-stat__sub">feedback entries logged this month</div>'
            }) +
            card({
                span: 's3', title: 'My No-Call Bills', scope: TAG_NOW, drill: n(S.NoCallBills) ? { text: 'View', f: { flag: 'nocall' } } : null,
                body: '<div class="ccc-stat__value" style="color:' + (n(S.NoCallBills) ? 'var(--crit)' : 'var(--ok)') + '">' + n(S.NoCallBills) + '</div>' +
                      '<div class="ccc-stat__sub">' + money(S.NoCallExecAmt) + ' · zero calls since due date</div>' +
                      (n(S.BelowFloorBills) ? '<div class="ccc-footnote">' + n(S.BelowFloorBills) + ' more below ' + money(S.MinBal) + ' — not counted</div>' : '')
            })
        );

        h = tc.start('worklist', 'My Worklist (' + Object.keys(custSet).length + ')', 'ti-list-check', h);
        h += accountsShell();
        return tc.end(h);
    }

    /* ---------------- section tabs ----------------
       Tab choice is kept per view in sessionStorage so it survives the
       filter-change reloads; the page still works if storage is blocked. */
    var TAB_SELECT = {};
    function tabKey(group) { return 'ccc-tab-' + group; }
    function savedTab(group) { try { return sessionStorage.getItem(tabKey(group)); } catch (e) { return null; } }
    function tabs(group, panels) {
        var cur = savedTab(group), found = false;
        for (var i = 0; i < panels.length; i++) if (panels[i].key === cur) found = true;
        if (!found) cur = panels[0].key;
        var bar = '<div class="ccc-tabs" role="tablist" data-tabgroup="' + group + '">';
        var body = '';
        panels.forEach(function (p) {
            var on = p.key === cur;
            bar += '<button type="button" role="tab" id="ccc-tab-' + group + '-' + p.key + '" aria-controls="ccc-panel-' + group + '-' + p.key +
                   '" aria-selected="' + on + '" tabindex="' + (on ? '0' : '-1') + '" class="ccc-tab' + (on ? ' is-active' : '') +
                   '" data-tab="' + p.key + '"><i class="ti ' + p.icon + '"></i><span>' + esc(p.label) + '</span></button>';
            body += '<div class="ccc-tabpanel" role="tabpanel" id="ccc-panel-' + group + '-' + p.key + '" aria-labelledby="ccc-tab-' + group + '-' + p.key +
                    '" data-panel="' + p.key + '"' + (on ? '' : ' hidden') + '>' + p.html + '</div>';
        });
        return bar + '</div>' + body;
    }
    /* Collects a view's sections into tabs: call start() where a section begins
       (it closes the previous tab and returns '' to restart the html buffer);
       end() returns anything before the first tab + the tab strip. */
    function tabCollector(group) {
        var list = [], cur = null, pre = '';
        return {
            start: function (key, label, icon, h) {
                if (cur) cur.html = h; else pre = h;
                cur = { key: key, label: label, icon: icon, html: '' };
                list.push(cur);
                return '';
            },
            end: function (h) {
                if (cur) cur.html = h; else pre += h;
                return pre + (list.length ? tabs(group, list) : '');
            }
        };
    }
    function wireTabs(root) {
        var bars = root.querySelectorAll('.ccc-tabs');
        Array.prototype.forEach.call(bars, function (bar) {
            var group = bar.getAttribute('data-tabgroup');
            var btns = bar.querySelectorAll('.ccc-tab');
            function select(key, focus) {
                Array.prototype.forEach.call(btns, function (b) {
                    var on = b.getAttribute('data-tab') === key;
                    b.classList.toggle('is-active', on);
                    b.setAttribute('aria-selected', on ? 'true' : 'false');
                    b.setAttribute('tabindex', on ? '0' : '-1');
                    if (on && focus) b.focus();
                });
                Array.prototype.forEach.call(root.querySelectorAll('.ccc-tabpanel'), function (p) {
                    if (p.id.indexOf('ccc-panel-' + group + '-') === 0) p.hidden = p.getAttribute('data-panel') !== key;
                });
                try { sessionStorage.setItem(tabKey(group), key); } catch (e) { }
                hidePop();
                if (key === 'trends') renderTrends();   // charts are measured, so draw once visible
                fitToScreen();
            }
            TAB_SELECT[group] = select;
            bar.addEventListener('click', function (e) {
                var b = e.target.closest ? e.target.closest('.ccc-tab') : null;
                if (b) { e.preventDefault(); select(b.getAttribute('data-tab')); }
            });
            bar.addEventListener('keydown', function (e) {   // arrow-key navigation between tabs
                var list = Array.prototype.slice.call(btns), i = list.indexOf(document.activeElement);
                if (i < 0) return;
                var next = e.key === 'ArrowRight' ? i + 1 : e.key === 'ArrowLeft' ? i - 1 : e.key === 'Home' ? 0 : e.key === 'End' ? list.length - 1 : null;
                if (next == null) return;
                e.preventDefault();
                next = (next + list.length) % list.length;
                select(list[next].getAttribute('data-tab'), true);
            });
        });
    }

    /* ======================================================================
       ACTIONS — server calls, modal, toast, export
       ====================================================================== */
    function post(data, cb) {
        var body = [];
        for (var k in data) if (data.hasOwnProperty(k)) body.push(encodeURIComponent(k) + '=' + encodeURIComponent(data[k] == null ? '' : data[k]));
        var x = new XMLHttpRequest();
        x.open('POST', ACTION_URL, true);
        x.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded; charset=UTF-8');
        x.setRequestHeader('X-Requested-With', 'XMLHttpRequest');
        x.onreadystatechange = function () {
            if (x.readyState !== 4) return;
            var r;
            try { r = JSON.parse(x.responseText); } catch (e) { r = { ok: false, msg: 'Server error (' + x.status + '). Please try again.' }; }
            if (r.sessionExpired) { toast(r.msg, 'crit'); setTimeout(function () { location.reload(); }, 1500); }
            cb(r);
        };
        x.send(body.join('&'));
    }

    var toastTimer;
    function toast(msg, t, withReload) {
        var el = document.getElementById('cccToast');
        if (!el) { el = document.createElement('div'); el.id = 'cccToast'; el.className = 'ccc-toast'; el.setAttribute('role', 'status'); app.appendChild(el); }
        el.className = 'ccc-toast ccc-toast--' + (t || 'ok') + ' is-shown';
        el.innerHTML = esc(msg) + (withReload ? ' <button type="button" class="ccc-linkbtn" data-reload="1">Refresh totals</button>' : '');
        clearTimeout(toastTimer);
        toastTimer = setTimeout(function () { el.classList.remove('is-shown'); }, withReload ? 9000 : 4000);
    }

    /* ---- modal ---- */
    var modal, modalBox, lastFocus;
    function openModal(title, bodyHtml, footHtml, wide) {
        if (!modal) {
            modal = document.createElement('div');
            modal.className = 'ccc-modal';
            modal.innerHTML = '<div class="ccc-modal__backdrop" data-modalclose="1"></div>' +
                '<div class="ccc-modal__box" role="dialog" aria-modal="true" aria-labelledby="cccModalTitle">' +
                '<div class="ccc-modal__hd"><h3 id="cccModalTitle"></h3><button type="button" class="ccc-modal__x" data-modalclose="1" aria-label="Close">✕</button></div>' +
                '<div class="ccc-modal__body" id="cccModalBody"></div><div class="ccc-modal__ft" id="cccModalFt"></div></div>';
            app.appendChild(modal);
            modalBox = modal.querySelector('.ccc-modal__box');
            modal.addEventListener('keydown', function (e) {
                if (e.key === 'Escape') { e.preventDefault(); closeModal(); return; }
                if (e.key === 'Tab') {       // keep focus inside the dialog
                    var f = modalBox.querySelectorAll('button, [href], input, select, textarea');
                    f = Array.prototype.filter.call(f, function (x) { return !x.disabled && x.offsetParent !== null; });
                    if (!f.length) return;
                    if (e.shiftKey && document.activeElement === f[0]) { e.preventDefault(); f[f.length - 1].focus(); }
                    else if (!e.shiftKey && document.activeElement === f[f.length - 1]) { e.preventDefault(); f[0].focus(); }
                }
            });
        }
        lastFocus = document.activeElement;
        modalBox.classList.toggle('ccc-modal__box--wide', !!wide);
        document.getElementById('cccModalTitle').textContent = title;
        document.getElementById('cccModalBody').innerHTML = bodyHtml;
        document.getElementById('cccModalFt').innerHTML = footHtml;
        modal.classList.add('is-open');
        var first = modalBox.querySelector('select, input, textarea, button:not(.ccc-modal__x)');
        if (first) first.focus();
    }
    function closeModal() {
        if (!modal) return;
        modal.classList.remove('is-open');
        if (lastFocus && lastFocus.focus) try { lastFocus.focus(); } catch (e) { }
    }
    function modalError(msg) {
        var el = document.getElementById('cccModalErr');
        if (el) { el.textContent = msg || ''; el.hidden = !msg; }
    }

    /* ---- feedback (log a call) ---- */
    function openFeedback(customerId, saleId) {
        var bills = customerBills(customerId);
        if (!bills.length) return;
        var sel = saleId ? bills.filter(function (b) { return b.SaleID == saleId; })[0] : null;
        sel = sel || bills[0];
        var statuses = rows('statusList');
        var today = D.today;
        var body =
            '<div class="ccc-form">' +
            '<div class="ccc-field ccc-field--full"><label for="fbBill">Bill</label><select id="fbBill">' +
            bills.map(function (b) {
                return '<option value="' + b.SaleID + '"' + (b.SaleID == sel.SaleID ? ' selected' : '') + '>Bill ' + esc(b.BillNo) + ' · ' + fmtDate(b.BillDate) +
                       ' · balance ' + money(b.Balance) + (n(b.DaysOver) > 0 ? ' · ' + n(b.DaysOver) + 'd overdue' : ' · not yet due') + '</option>';
            }).join('') + '</select></div>' +
            '<div class="ccc-field"><label for="fbDate">Feedback date</label><input type="date" id="fbDate" value="' + today + '" max="' + today + '" required /></div>' +
            '<div class="ccc-field"><label for="fbStatus">Status</label><select id="fbStatus" required><option value="">Choose…</option>' +
            statuses.map(function (s) { return '<option value="' + s.CollectionStatusID + '">' + esc(s.Name) + '</option>'; }).join('') + '</select></div>' +
            '<div class="ccc-field"><label for="fbNext">Next follow-up <span class="ccc-opt">(optional)</span></label><input type="date" id="fbNext" min="' + today + '" /></div>' +
            '<div class="ccc-field"><label for="fbPhone">Contact phone <span class="ccc-opt">(optional)</span></label><input type="tel" id="fbPhone" maxlength="50" value="' + esc(sel.Phone || '') + '" /></div>' +
            '<div class="ccc-field ccc-field--full"><label for="fbRemarks">Remarks</label><textarea id="fbRemarks" rows="3" maxlength="500" placeholder="What did the customer say?"></textarea></div>' +
            '</div>' +
            '<div class="ccc-modal__err" id="cccModalErr" role="alert" hidden></div>' +
            '<div class="ccc-history"><div class="ccc-history__hd">Previous feedback on this bill</div><div id="fbHistory" class="ccc-history__list">Loading…</div></div>';
        var foot = '<button type="button" class="ccc-btn ccc-btn--ghost" data-modalclose="1">Cancel</button>' +
                   '<button type="button" class="ccc-btn" id="fbSave"><i class="ti ti-device-floppy"></i> Save feedback</button>';
        openModal('Log feedback — ' + sel.Customer, body, foot);

        var billSel = document.getElementById('fbBill'), dateIn = document.getElementById('fbDate'), nextIn = document.getElementById('fbNext');
        function loadHistory() {
            var hist = document.getElementById('fbHistory');
            hist.textContent = 'Loading…';
            post({ action: 'history', saleId: billSel.value }, function (r) {
                if (!document.getElementById('fbHistory')) return;
                if (!r.ok) { hist.textContent = r.msg || 'Could not load history.'; return; }
                hist.innerHTML = r.rows.length ? r.rows.map(function (x) {
                    return '<div class="ccc-history__row"><div>' + statusChip(x.Status) + ' <b>' + fmtDate(x.Date) + '</b>' +
                           (x.EnteredBy ? ' · ' + esc(x.EnteredBy) : '') + (x.NextFollowupOn ? ' · next ' + fmtDate(x.NextFollowupOn) : '') + '</div>' +
                           (x.Remarks ? '<div class="ccc-history__rem">' + esc(x.Remarks) + '</div>' : '') + '</div>';
                }).join('') : '<span class="ccc-muted">No feedback logged yet.</span>';
            });
        }
        billSel.onchange = loadHistory;
        dateIn.onchange = function () { nextIn.min = dateIn.value || today; };
        loadHistory();

        document.getElementById('fbSave').onclick = function () {
            var btn = this;
            var data = {
                action: 'save', saleId: billSel.value, date: dateIn.value, statusId: document.getElementById('fbStatus').value,
                next: nextIn.value,
                // the server strips these two (DBAccess uses them as delimiters) — do the same here so the row shows what's saved
                phone: document.getElementById('fbPhone').value.replace(/~/g, '-').replace(/\$/g, '').trim(),
                remarks: document.getElementById('fbRemarks').value.replace(/~/g, '-').replace(/\$/g, '').trim()
            };
            if (!data.date) return modalError('Please enter the feedback date.');
            if (data.date > today) return modalError('Feedback date cannot be in the future.');
            if (!data.statusId) { document.getElementById('fbStatus').focus(); return modalError('Please choose a status.'); }
            if (data.next && data.next < data.date) return modalError('Next follow-up cannot be before the feedback date.');
            modalError('');
            btn.disabled = true; btn.innerHTML = '<i class="ti ti-loader-2"></i> Saving…';
            post(data, function (r) {
                btn.disabled = false; btn.innerHTML = '<i class="ti ti-device-floppy"></i> Save feedback';
                if (!r.ok) return modalError(r.msg || 'Could not save feedback.');
                // reflect the new call on the bill right away
                var statusName = '';
                statuses.forEach(function (s) { if (String(s.CollectionStatusID) === String(data.statusId)) statusName = s.Name; });
                WL.forEach(function (b) {
                    if (String(b.SaleID) !== String(data.saleId)) return;
                    b.Calls = n(b.Calls) + 1;
                    if (data.date >= (S.MonthStart || '')) b.CallsMonth = n(b.CallsMonth) + 1;
                    if (data.date >= b.DueDate) b.CallsSinceDue = n(b.CallsSinceDue) + 1;
                    if (!b.LastFb || data.date >= b.LastFb) {
                        b.LastFb = data.date; b.LastStatus = statusName; b.NextFollowupOn = data.next || null; b.Remarks = data.remarks || null;
                    }
                });
                closeModal();
                renderAccounts();
                toast('Feedback saved.', 'ok', true);
            });
        };
    }

    /* ---- assign an incharge (supervisors) ---- */
    function openAssign(customerId) {
        var bills = customerBills(customerId).filter(function (b) { return !b.InchargeID; });
        if (!bills.length) return;
        var tot = 0; bills.forEach(function (b) { tot += n(b.Balance); });
        var execs = rows('execList');
        var body = '<p class="ccc-modal__lead"><b>' + bills.length + '</b> open bill' + (bills.length === 1 ? '' : 's') + ' (' + money(tot) + ') for <b>' + esc(bills[0].Customer) +
                   '</b> have no collection incharge' + (D.branchID ? ' in this branch' : '') + '. Bills that already have an incharge are not changed.</p>' +
                   '<div class="ccc-form"><div class="ccc-field ccc-field--full"><label for="asExec">Assign to</label><select id="asExec"><option value="">Choose an executive…</option>' +
                   execs.map(function (e) { return '<option value="' + e.ExecutiveID + '">' + esc(e.Name) + '</option>'; }).join('') + '</select></div></div>' +
                   (execs.length ? '' : '<div class="ccc-footnote">No executives are listed for this branch.</div>') +
                   '<div class="ccc-modal__err" id="cccModalErr" role="alert" hidden></div>';
        var foot = '<button type="button" class="ccc-btn ccc-btn--ghost" data-modalclose="1">Cancel</button>' +
                   '<button type="button" class="ccc-btn" id="asSave"><i class="ti ti-user-check"></i> Assign</button>';
        openModal('Assign collection incharge', body, foot);
        document.getElementById('asSave').onclick = function () {
            var btn = this, sel = document.getElementById('asExec');
            if (!sel.value) { sel.focus(); return modalError('Please choose an executive.'); }
            btn.disabled = true;
            post({ action: 'assign', customerId: customerId, inchargeId: sel.value, branchId: D.branchID || 0 }, function (r) {
                btn.disabled = false;
                if (!r.ok) return modalError(r.msg || 'Could not assign.');
                var name = sel.options[sel.selectedIndex].text;
                WL.forEach(function (b) {
                    if (b.CustomerID == customerId && !b.InchargeID && (!D.branchID || b.BranchID == D.branchID)) { b.InchargeID = +sel.value; b.Incharge = name; }
                });
                closeModal();
                renderAccounts();
                toast(r.msg || 'Assigned.', 'ok', true);
            });
        };
    }

    /* ---- check vs Collection Follow-up report (server runs both procedures) ---- */
    var LAST_COMPARE = null;
    function cmpVal(field, v) {
        if (v == null || v === '') return '<span class="ccc-muted">blank</span>';
        if (/^\d{4}-\d{2}-\d{2}$/.test(v)) return fmtDate(v);
        if (field === 'Balance' || field === 'Unadjusted') return money(v);
        if (field === 'Follow-up colour') return ['Red', 'Blue', 'Green'][+v] || esc(v);
        return esc(v);
    }
    function openCompare() {
        var brName = '';
        rows('branchList').forEach(function (b) { if (b.BranchID == D.branchID) brName = b.Name; });
        openModal('Check vs Collection Follow-up report',
            '<div class="ccc-cmp__loading"><span class="ccc-spinner"></span> Running the Follow-up report and the dashboard for ' +
            esc(brName || 'your login branch') + '…</div>', '<button type="button" class="ccc-btn ccc-btn--ghost" data-modalclose="1">Close</button>', true);
        post({ action: 'compare', branchId: D.branchID || 0 }, function (r) {
            var body = document.getElementById('cccModalBody');
            if (!body) return;
            if (!r.ok) { body.innerHTML = '<div class="ccc-modal__err">' + esc(r.msg || 'The check could not run.') + '</div>'; return; }
            LAST_COMPARE = r;
            rows('branchList').forEach(function (b) { if (b.BranchID == r.branchID) brName = b.Name; });
            var diffTotal = n(r.dashTotal) - n(r.reportTotal);
            var allGood = !n(r.onlyReportCount) && !n(r.onlyDashCount) && !n(r.diffCount) && Math.abs(diffTotal) < 1;
            var h = '<div class="ccc-cmp__verdict ccc-cmp__verdict--' + (allGood ? 'ok' : 'warn') + '"><i class="ti ti-' + (allGood ? 'circle-check' : 'alert-triangle') + '"></i> ' +
                    (allGood ? 'All ' + n(r.matched) + ' open bills match the Follow-up report for ' + esc(brName || ('branch ' + r.branchID)) + '.'
                             : 'Found differences for ' + esc(brName || ('branch ' + r.branchID)) + ' - details below.') + '</div>';
            h += '<div class="ccc-cmp__stats">' +
                 '<div><span>Follow-up report</span><b>' + money(r.reportTotal) + '</b><em>' + n(r.reportBills) + ' bills' + (n(r.reportDuplicates) ? ' (+' + n(r.reportDuplicates) + ' repeated rows)' : '') + '</em></div>' +
                 '<div><span>Dashboard</span><b>' + money(r.dashTotal) + '</b><em>' + n(r.dashBills) + ' bills</em></div>' +
                 '<div><span>Difference</span><b class="' + (Math.abs(diffTotal) < 1 ? 'ccc-good' : 'ccc-bad') + '">' + money(diffTotal) + '</b><em>' + n(r.matched) + ' bills on both</em></div></div>';
            var fc = r.fieldCounts || {}, keys = Object.keys(fc);
            if (keys.length) h += '<div class="ccc-cmp__fields">' + keys.map(function (k) { return chip(k + ': ' + fc[k], 'warn'); }).join(' ') + '</div>';
            function list(title, arr, count) {
                if (!count) return '';
                return '<div class="ccc-cmp__sec"><div class="ccc-cmp__hd">' + esc(title) + ' <b>' + count + '</b>' + (count > arr.length ? ' <span class="ccc-muted">(first ' + arr.length + ' shown)</span>' : '') + '</div>' +
                       table(['Customer', 'Bill Reference', '#Balance'], arr.map(function (x) { return [esc(x.Customer), esc(x.BillRef), moneyShort(x.Balance)]; }), '') + '</div>';
            }
            h += list('Only in the Follow-up report', r.onlyReport || [], n(r.onlyReportCount));
            h += list('Only on the dashboard', r.onlyDash || [], n(r.onlyDashCount));
            if (n(r.diffCount)) {
                h += '<div class="ccc-cmp__sec"><div class="ccc-cmp__hd">Different values <b>' + n(r.diffCount) + '</b>' + (n(r.diffCount) > (r.diffs || []).length ? ' <span class="ccc-muted">(first ' + r.diffs.length + ' shown)</span>' : '') + '</div>' +
                     table(['Customer', 'Bill Reference', 'Field', 'Follow-up report', 'Dashboard'], (r.diffs || []).map(function (x) {
                         return [esc(x.Customer), esc(x.BillRef), esc(x.Field), cmpVal(x.Field, x.Report), cmpVal(x.Field, x.Dashboard)];
                     }), '') + '</div>';
            }
            h += '<div class="ccc-footnote">Compared as today, all incharges, age range blank, Approved status "All" - the report\'s defaults. Bills without a collection plan are not compared on due date / overdue days (the report leaves those blank). Checked ' + esc(r.checkedAt || '') + '.</div>';
            body.innerHTML = h;
            document.getElementById('cccModalFt').innerHTML =
                (allGood ? '' : '<button type="button" class="ccc-iconlink" data-export="compare"><i class="ti ti-file-spreadsheet"></i> Export differences</button>') +
                '<button type="button" class="ccc-btn ccc-btn--ghost" data-modalclose="1">Close</button>';
        });
    }
    function exportCompare() {
        var r = LAST_COMPARE;
        if (!r) return;
        var lines = [['Type', 'Customer', 'Bill Reference', 'Field', 'Follow-up report', 'Dashboard']];
        (r.onlyReport || []).forEach(function (x) { lines.push(['Only in report', x.Customer, x.BillRef, 'Balance', n(x.Balance).toFixed(2), '']); });
        (r.onlyDash || []).forEach(function (x) { lines.push(['Only on dashboard', x.Customer, x.BillRef, 'Balance', '', n(x.Balance).toFixed(2)]); });
        (r.diffs || []).forEach(function (x) { lines.push(['Different', x.Customer, x.BillRef, x.Field, x.Report, x.Dashboard]); });
        download('followup-check', lines);
    }

    /* ---- export (CSV opens directly in Excel) ---- */
    function csvCell(v) {
        v = String(v == null ? '' : v).replace(/\s+/g, ' ').trim();
        return /[",\n]/.test(v) ? '"' + v.replace(/"/g, '""') + '"' : v;
    }
    function download(name, lines) {
        var csv = '﻿' + lines.map(function (l) { return l.map(csvCell).join(','); }).join('\r\n');
        var blob = new Blob([csv], { type: 'text/csv;charset=utf-8' });
        var fname = 'CollectionCC_' + name + '_' + AS_ON + '.csv';
        if (window.navigator && window.navigator.msSaveOrOpenBlob) { window.navigator.msSaveOrOpenBlob(blob, fname); return; }
        var a = document.createElement('a');
        a.href = URL.createObjectURL(blob);
        a.download = fname;
        document.body.appendChild(a);
        a.click();
        setTimeout(function () { URL.revokeObjectURL(a.href); a.remove(); }, 500);
    }
    function exportAccounts() {
        var bills = WL.filter(billPasses);
        var lines = [['Customer', 'City', 'Branch', 'Phone', 'Follow-up Incharge', 'Risk Score', 'Risk Band', 'Bill Reference', 'Bill Date', 'Due Date', 'Days Overdue', 'Bill Amount', 'Balance',
                      'Collection Plan', 'Calls', 'Last Feedback Date', 'Last Status', 'Remarks', 'Next Follow-up',
                      'Follow-up Colour', 'Bill Age (days)', 'Received', 'Customer Unadjusted', 'Escalated', 'Escalation Reason', 'Original Incharge']];
        var COLOUR = ['Red (passed)', 'Blue (due soon)', 'Green'];
        bills.forEach(function (r) {
            var rk = RISK[r.CustomerID];
            lines.push([r.Customer, r.City, r.Branch, r.Phone, r.Incharge || 'Unassigned', rk ? rk.score : '', rk ? BAND[rk.band][0] : '',
                        r.BillRef || r.BillNo, fmtDate(r.BillDate), fmtDate(r.DueDate), n(r.DaysOver),
                        n(r.BillAmt).toFixed(2), n(r.Balance).toFixed(2), r.PlanName || 'Credit days', n(r.Calls),
                        r.LastFb ? fmtDate(r.LastFb) : '', r.LastStatus || '', r.Remarks || '', r.NextFollowupOn ? fmtDate(r.NextFollowupOn) : '',
                        r.NextFollowupOn ? COLOUR[r.ColorFlag == null ? 2 : +r.ColorFlag] : '', r.AgeDays == null ? '' : n(r.AgeDays),
                        n(r.Received).toFixed(2), n(r.CustUnAdj).toFixed(2), r.EscalateTo ? 'Yes' : 'No', r.EscalateReason || '', r.OrigIncharge || '']);
        });
        if (lines.length === 1) return toast('Nothing to export for these filters.', 'warn');
        download('accounts', lines);
    }
    function exportTable(btn, name) {
        var cardEl = btn.closest('.ccc-card');
        var tbl = cardEl && cardEl.querySelector('table');
        if (!tbl) return toast('Nothing to export.', 'warn');
        var lines = [];
        Array.prototype.forEach.call(tbl.querySelectorAll('tr'), function (tr) {
            lines.push(Array.prototype.map.call(tr.children, function (td) {
                var subs = td.querySelectorAll('.cust__sub');
                if (!subs.length) return td.textContent;
                var clone = td.cloneNode(true);
                Array.prototype.forEach.call(clone.querySelectorAll('.cust__sub'), function (s) { s.textContent = ' (' + s.textContent + ')'; });
                return clone.textContent;
            }));
        });
        download(name, lines);
    }

    /* ---- one delegated click / input handler for everything above ---- */
    function onClick(e) {
        var t = e.target;
        if (!t.closest) return;
        var el;
        if ((el = t.closest('[data-modalclose]'))) { e.preventDefault(); closeModal(); return; }
        if ((el = t.closest('[data-reload]'))) { e.preventDefault(); location.reload(); return; }
        if ((el = t.closest('[data-export="compare"]'))) { e.preventDefault(); exportCompare(); return; }
        if (t.closest('.ccc-modal')) return;
        if ((el = t.closest('[data-popclose]'))) { e.preventDefault(); hidePop(); return; }
        if (t.closest('.ccc-pop')) return;
        if ((el = t.closest('[data-risk]'))) {
            e.preventDefault();
            if (pop && !pop.hidden && pop._anchor === el) { hidePop(); return; }
            showPop(el, riskPopHtml(el.getAttribute('data-risk')));
            return;
        }
        if ((el = t.closest('[data-riskhelp]'))) { e.preventDefault(); showPop(el, riskHelpHtml()); return; }
        hidePop();
        if ((el = t.closest('[data-trrange]'))) {
            e.preventDefault();
            TR.range = +el.getAttribute('data-trrange'); TR.hover = null;
            Array.prototype.forEach.call(document.querySelectorAll('[data-trrange]'), function (b) {
                var on = +b.getAttribute('data-trrange') === TR.range;
                b.classList.toggle('is-on', on); b.setAttribute('aria-pressed', on);
            });
            renderTrends();
            return;
        }
        if ((el = t.closest('[data-trtable]'))) {
            e.preventDefault();
            TR.table = !TR.table;
            el.setAttribute('aria-pressed', TR.table);
            el.innerHTML = '<i class="ti ti-' + (TR.table ? 'chart-line' : 'table') + '"></i> ' + (TR.table ? 'Charts' : 'Table');
            document.getElementById('cccTrCharts').hidden = TR.table;
            document.getElementById('cccTrTable').hidden = !TR.table;
            renderTrends();
            return;
        }
        if ((el = t.closest('.ccc-chart')) && el._geo) {
            var idx = trendIndexFromEvent(e, el);
            if (idx != null) openTrendMonth(idx);
            return;
        }
        if ((el = t.closest('[data-accsort]'))) {
            e.preventDefault();
            var sk = el.getAttribute('data-accsort');
            if (ACC.sort === sk) ACC.dir = -ACC.dir;
            else { ACC.sort = sk; ACC.dir = (sk === 'name' || sk === 'next') ? 1 : -1; }
            renderAccounts();
            var again2 = document.querySelector('[data-accsort="' + sk + '"]');
            if (again2) again2.focus();
            return;
        }
        if ((el = t.closest('[data-feedback]'))) { e.preventDefault(); openFeedback(el.getAttribute('data-feedback'), el.getAttribute('data-sale')); return; }
        if ((el = t.closest('[data-assign]'))) { e.preventDefault(); openAssign(el.getAttribute('data-assign')); return; }
        if ((el = t.closest('[data-compare]'))) { e.preventDefault(); openCompare(); return; }
        if ((el = t.closest('[data-export]'))) {
            e.preventDefault();
            var name = el.getAttribute('data-export');
            if (name === 'accounts') exportAccounts(); else if (name === 'trends') exportTrends(); else exportTable(el, name);
            return;
        }
        if ((el = t.closest('[data-acctoggle]'))) {
            e.preventDefault();
            var id = el.getAttribute('data-acctoggle');
            ACC.open[id] = !ACC.open[id];
            renderAccounts();
            var again = document.querySelector('[data-acctoggle="' + id + '"]');
            if (again) again.focus();
            return;
        }
        if ((el = t.closest('[data-accflag]'))) { e.preventDefault(); ACC.flag = el.getAttribute('data-accflag'); ACC.limit = 100; renderAccounts(); return; }
        if ((el = t.closest('[data-accclear]'))) {
            e.preventDefault();
            var k = el.getAttribute('data-accclear');
            if (k === '*') { ACC.bucket = ACC.customerId = ACC.inchargeId = ACC.status = ACC.risk = null; }
            else ACC[k] = null;
            renderAccounts();
            return;
        }
        if ((el = t.closest('[data-accmore]'))) { e.preventDefault(); ACC.limit += 100; renderAccounts(); return; }
        if ((el = t.closest('[data-drill]'))) {
            if (t.closest('a[href]') && !t.closest('a[href]').hasAttribute('data-drill')) return;
            e.preventDefault();
            try { drill(JSON.parse(el.getAttribute('data-drill'))); } catch (x) { }
        }
    }
    var searchTimer;
    function onInput(e) {
        if (e.target && e.target.id === 'cccAccQ') {
            clearTimeout(searchTimer);
            var v = e.target.value;
            searchTimer = setTimeout(function () { ACC.q = v.trim().toLowerCase(); ACC.limit = 100; renderAccounts(); }, 150);
        }
    }
    // The page sits inside the ASP.NET <form>: stop Enter in our inputs from posting it back.
    function onKeydown(e) {
        var t = e.target;
        if (e.key === 'Escape' && pop && !pop.hidden) { e.preventDefault(); hidePop(); return; }
        // trend charts: arrows read months (all four charts follow), Enter opens that month
        if (t && t.classList && t.classList.contains('ccc-chart') && t._geo) {
            var last = t._geo.pts.length - 1, i = TR.hover == null ? last : TR.hover;
            if (e.key === 'ArrowLeft') i = Math.max(0, i - 1);
            else if (e.key === 'ArrowRight') i = Math.min(last, i + 1);
            else if (e.key === 'Home') i = 0;
            else if (e.key === 'End') i = last;
            else if (e.key === 'Enter') { e.preventDefault(); openTrendMonth(i); return; }
            else if (e.key === 'Escape') { setHover(null); return; }
            else return;
            e.preventDefault();
            setHover(i);
            return;
        }
        if (e.key !== 'Enter') return;
        if (t && t.classList && t.classList.contains('ccc-legend__row--other')) {     // keyboard: Enter on "Other" = click
            e.preventDefault();
            try { drill(JSON.parse(t.getAttribute('data-drill'))); } catch (x) { }
            return;
        }
        var tag = t && t.tagName;
        if (tag === 'INPUT' || tag === 'SELECT') e.preventDefault();
    }
    function onPointerMove(e) {
        var el = e.target && e.target.closest && e.target.closest('.ccc-chart');
        if (!el || !el._geo) { if (TR.hover != null && !(document.activeElement && document.activeElement.classList.contains('ccc-chart'))) setHover(null); return; }
        var i = trendIndexFromEvent(e, el);
        if (i !== TR.hover) setHover(i);
    }
    function onFocusIn(e) {
        if (e.target && e.target.classList && e.target.classList.contains('ccc-chart') && e.target._geo && TR.hover == null) setHover(e.target._geo.pts.length - 1);
    }
    function onFocusOut(e) {
        if (e.target && e.target.classList && e.target.classList.contains('ccc-chart')) {
            var to = e.relatedTarget;
            if (!(to && to.classList && to.classList.contains('ccc-chart'))) setHover(null);
        }
    }

    /* Fill exactly the space left between the app bar and the footer: the footer sits at the
       bottom of the window on short tabs, and no scrollbar appears when everything fits.
       The app bar CSS-zooms <body>, so window pixels are divided by that zoom. */
    function fitToScreen() {
        if (!app) return;
        app.style.minHeight = '';
        var z = parseFloat(document.body.style.zoom) || 1;
        var bottom = 0;                    // where the page content really ends (scrollHeight never reports less than the window)
        Array.prototype.forEach.call(document.body.children, function (el) {
            var r = el.getBoundingClientRect();
            if (r.height && getComputedStyle(el).position !== 'fixed') bottom = Math.max(bottom, r.bottom + window.pageYOffset);
        });
        var spare = window.innerHeight - Math.ceil(bottom) - (parseFloat(getComputedStyle(document.body).marginBottom) || 0) * z;
        if (spare > 0) app.style.minHeight = Math.floor(app.offsetHeight + spare / z) + 'px';
    }

    /* ---------------- boot ---------------- */
    renderChrome();
    if (D.error || !S) {
        main.innerHTML = '<div class="ccc-error"><i class="ti ti-database-off"></i> ' + esc(D.error || 'No dashboard data was returned.') + '</div>';
        return;
    }
    main.innerHTML = D.view === 'mid' ? renderMid() : (D.view === 'entry' ? renderEntry() : renderTop());
    wireTabs(main);
    renderAccounts();
    renderTrends();
    app.addEventListener('click', onClick);
    app.addEventListener('input', onInput);
    app.addEventListener('keydown', onKeydown);
    app.addEventListener('pointermove', onPointerMove);
    app.addEventListener('pointerleave', function () { setHover(null); });
    app.addEventListener('focusin', onFocusIn);
    app.addEventListener('focusout', onFocusOut);
    var resizeT;
    window.addEventListener('resize', function () { clearTimeout(resizeT); resizeT = setTimeout(function () { hidePop(); renderTrends(); fitToScreen(); }, 150); });
    fitToScreen();
    setTimeout(fitToScreen, 300);          // again after the app bar has applied its page zoom
})();
