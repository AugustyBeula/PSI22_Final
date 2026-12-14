/* ============================================================================
   Search / list page behaviour  (Search/Search2005.aspx)
   The page's server code is precompiled, so this script only rearranges and
   drives the controls it renders — every postback still goes through the
   original buttons (Search, Clear, Apply, First/Prev/Next/Last, JumpPage).
   Re-runs after every UpdatePanel refresh.
   Plain ES5, no libraries.
   ============================================================================ */
(function () {
    'use strict';

    var app = document.getElementById('srchApp');
    if (!app) return;
    app.classList.add('js-on');

    function $(id) { return document.getElementById(id); }
    function each(list, fn) { Array.prototype.forEach.call(list || [], fn); }
    function norm(s) { return String(s || '').toLowerCase().replace(/[^a-z0-9]/g, ''); }
    function textOf(el) { return (el && (el.textContent || el.innerText) || '').replace(/\s+/g, ' ').trim(); }
    function store(k, v) { try { if (v === undefined) return sessionStorage.getItem(k); sessionStorage.setItem(k, v); } catch (e) { return null; } }
    function clickServer(id) { var b = $(id); if (b && !b.disabled) b.click(); }

    /* ------------------------------------------------------------------
       1. Filters: regroup the generated label/control table into a grid of
          fields (label above control). Controls are MOVED, not copied, so
          their names/IDs — and therefore the postback — are unchanged.
       ------------------------------------------------------------------ */
    var CTRL = 'input:not([type="hidden"]):not([type="submit"]):not([type="button"]), select, textarea';
    function labelText(td) {
        var c = td.cloneNode(true);
        each(c.querySelectorAll('input, select, textarea, script, option'), function (x) { x.parentNode.removeChild(x); });
        return textOf(c).replace(/[:*]\s*$/, '').trim();
    }
    function buildFields() {
        var src = document.querySelector('.srch-fieldsrc');
        if (!src || src.querySelector('.srch-fields')) return;
        var tables = src.querySelectorAll(':scope > table, :scope > div > table');
        if (!tables.length) tables = src.getElementsByTagName('table');
        if (!tables.length) return;

        var fields = [], cur = null;
        each(src.querySelectorAll('td'), function (td) {
            if (td.querySelector('td')) return;                     // layout cell holding a nested table
            var ctrls = td.querySelectorAll(CTRL);
            var lbl = labelText(td);
            if (!ctrls.length) {
                if (!lbl) return;
                if (cur && /^(to|and|-|–)$/i.test(lbl)) { cur.sep = true; return; }
                cur = { label: lbl, nodes: [] };
                fields.push(cur);
                return;
            }
            if (lbl && (!cur || cur.nodes.length) && !/^(to|and|-|–)$/i.test(lbl)) {
                cur = { label: lbl, nodes: [] };
                fields.push(cur);
            }
            if (!cur) { cur = { label: '', nodes: [] }; fields.push(cur); }
            // move element children (controls, calendar icons, validators); drop loose label text
            each(Array.prototype.slice.call(td.childNodes), function (nd) {
                if (nd.nodeType === 1) cur.nodes.push(nd);
            });
        });
        fields = fields.filter(function (f) { return f.nodes.length; });
        if (!fields.length) return;                                  // unknown layout: keep the styled table

        var grid = document.createElement('div');
        grid.className = 'srch-fields';
        fields.forEach(function (f) {
            var box = document.createElement('div');
            box.className = 'srch-field';
            var inputs = f.nodes.filter(function (nd) { return nd.matches && nd.matches('input[type="text"], input:not([type])'); });
            var lab = document.createElement('label');
            lab.className = 'srch-field__lbl';
            lab.textContent = f.label || ' ';
            var first = f.nodes.filter(function (nd) { return nd.matches && nd.matches(CTRL); })[0];
            if (first && first.id) lab.htmlFor = first.id;
            var ctl = document.createElement('div');
            ctl.className = 'srch-field__ctl';
            var isDate = /\b(dt|date)\b/i.test(f.label);
            f.nodes.forEach(function (nd, i) {
                if (inputs.length === 2 && nd === inputs[1]) {
                    var sep = document.createElement('span');
                    sep.className = 'srch-field__sep';
                    sep.textContent = 'to';
                    ctl.appendChild(sep);
                }
                ctl.appendChild(nd);
            });
            if (inputs.length === 2) {
                box.className += ' srch-field--wide';
                if (!inputs[0].placeholder) inputs[0].placeholder = isDate ? 'From date' : 'From';
                if (!inputs[1].placeholder) inputs[1].placeholder = isDate ? 'To date' : 'To';
            } else if (inputs.length === 1 && !inputs[0].placeholder) {
                inputs[0].placeholder = isDate ? 'dd-mmm-yyyy' : 'Any';
            }
            each(ctl.querySelectorAll(CTRL), function (c) { c.setAttribute('autocomplete', 'off'); });
            box.appendChild(lab);
            box.appendChild(ctl);
            grid.appendChild(box);
        });
        src.insertBefore(grid, src.firstChild);
        each(tables, function (t) { t.style.display = 'none'; });     // leftover label cells / hidden inputs stay in the form
        markFilters();
    }
    function markFilters() {
        var n = 0;
        each(document.querySelectorAll('.srch-field'), function (f) {
            var set = false;
            each(f.querySelectorAll(CTRL), function (c) {
                if (c.tagName === 'SELECT') { if (c.selectedIndex > 0 && c.value !== '' && c.value !== '0' && !/^select$/i.test(textOf(c.options[c.selectedIndex]))) set = true; }
                else if ((c.value || '').trim() !== '') set = true;
            });
            f.classList.toggle('is-set', set);
            if (set) n++;
        });
        var badge = $('srchFilterCount');
        if (badge) { badge.hidden = !n; badge.textContent = n + ' active'; }
    }

    /* collapsible filter card (remembered for the session) */
    var toggle = $('srchFilterToggle');
    function setCollapsed(c) {
        var card = $('srchFilters');
        if (!card || !toggle) return;
        card.classList.toggle('is-collapsed', c);
        toggle.setAttribute('aria-expanded', c ? 'false' : 'true');
        store('srch-filters-collapsed', c ? '1' : '0');
    }
    if (toggle) toggle.addEventListener('click', function () { setCollapsed(toggle.getAttribute('aria-expanded') === 'true'); });
    if (store('srch-filters-collapsed') === '1') setCollapsed(true);

    /* ------------------------------------------------------------------
       2. Results grid: row click opens the record, numeric/Yes-No cells,
          sortable headers that drive the Sort-by dropdown, empty state.
       ------------------------------------------------------------------ */
    function sortMap() {
        var sel = $('SortBy'), map = {};
        if (!sel) return map;
        each(sel.options, function (o) { map[norm(o.text)] = o.value; map[norm(o.value)] = o.value; });
        return map;
    }
    /* Column captions and Sort-by options are often worded differently
       ("Quotation Number" vs "QUOT No", "TotAmt" vs "Total Amount"), so compare
       word by word with the app's usual abbreviations folded together. */
    var SYN = { number: 'no', num: 'no', nos: 'no', date: 'dt', amount: 'amt', quantity: 'qty', total: 'tot',
                customer: 'cust', customers: 'cust', reference: 'ref', invoice: 'inv', quotation: 'quot' };
    function words(s) {
        return String(s || '').replace(/([a-z])([A-Z])/g, '$1 $2').toLowerCase().split(/[^a-z0-9]+/)
            .filter(Boolean).map(function (w) { return SYN[w] || w; });
    }
    function sameWords(a, b) {
        if (!a.length || a.length !== b.length) return false;
        for (var i = 0; i < a.length; i++) {
            if (!(a[i] === b[i] || (a[i].length >= 3 && b[i].indexOf(a[i]) === 0) || (b[i].length >= 3 && a[i].indexOf(b[i]) === 0))) return false;
        }
        return true;
    }
    function matchSort(headerText, map) {
        var h = norm(headerText);
        if (!h) return null;
        if (map[h]) return map[h];
        var sel = $('SortBy'), hw = words(headerText), best = null;
        if (sel) each(sel.options, function (o) { if (!best && (sameWords(hw, words(o.text)) || sameWords(hw, words(o.value)))) best = o.value; });
        if (best) return best;
        Object.keys(map).forEach(function (k) {
            if (k.length >= 4 && (h.indexOf(k) >= 0 || k.indexOf(h) >= 0)) best = best || map[k];
        });
        return best;
    }
    function enhanceGrid() {
        var grid = $('DbGrid'), wrap = $('srchGridWrap'), emptyEl = $('srchEmpty');
        var rows = grid ? grid.rows : [];
        var hasData = rows.length > 1;
        if (wrap) wrap.hidden = !hasData;
        if (emptyEl) emptyEl.hidden = hasData;
        if (!hasData) return;

        // Search2005_NoSort.aspx (data-nosort="1"): the old list had no sortable headers — keep it that way.
        var app = $('srchApp'), noSort = !!(app && app.getAttribute('data-nosort') === '1');
        var head = rows[0], map = noSort ? {} : sortMap();
        var sortBy = $('SortBy'), sortDir = $('SortDir');
        var curSort = sortBy ? sortBy.value : null, desc = sortDir && sortDir.value === 'DESC';
        var snoCol = -1, centerCols = {};
        each(head.cells, function (th, i) {
            var t = textOf(th), tl = (t || '').trim().toLowerCase();
            if (/^s\.?\s*no\.?$/.test(tl)) snoCol = i;
            // Centre the document-number ("...No" / Number) and date columns (header + data).
            else if (/(^|[\s.])(no|no\.|nos|number)$/.test(tl) || /date/.test(tl) || /(^|\s)dt\.?$/.test(tl)) {
                centerCols[i] = true; th.classList.add('srch-center');
            }
            var v = noSort ? null : matchSort(t, map);
            if (!v) return;
            th.classList.add('is-sortable');
            th.setAttribute('data-sort', v);
            th.setAttribute('tabindex', '0');
            th.setAttribute('role', 'button');
            th.title = 'Sort by ' + t;
            if (!th.querySelector('.srch-sorticon')) {
                var ic = document.createElement('span');
                ic.className = 'srch-sorticon';
                ic.textContent = v === curSort ? (desc ? '▼' : '▲') : '⇅';
                th.appendChild(ic);
            }
            if (v === curSort) { th.classList.add('is-sorted'); th.setAttribute('aria-sort', desc ? 'descending' : 'ascending'); }
        });
        for (var r = 1; r < rows.length; r++) {
            var tr = rows[r];
            if (tr.classList.contains('grd_head')) continue;          // footer row
            if (tr.querySelector('a[href], a[onclick]')) tr.classList.add('srch-row');
            each(tr.cells, function (td, i) {
                var t = textOf(td);
                if (i === snoCol) { td.classList.add('srch-sno'); return; }
                if (centerCols[i]) td.classList.add('srch-center');
                if (td.children.length) return;
                if (/^-?[\d,]+(\.\d+)?$/.test(t) && t.length > 0) td.classList.add('srch-num');
                else if (t === 'Yes' || t === 'No') td.innerHTML = '<span class="srch-' + t.toLowerCase() + '">' + t + '</span>';
            });
        }
    }
    function applySort(value) {
        var sortBy = $('SortBy'), sortDir = $('SortDir');
        if (!sortBy) return;
        if (sortBy.value === value && sortDir) sortDir.value = sortDir.value === 'ASC' ? 'DESC' : 'ASC';
        else { sortBy.value = value; if (sortDir) sortDir.value = 'ASC'; }
        clickServer('UpdateDisplayButton');
    }

    /* ------------------------------------------------------------------
       3. Pager: disable dead links, and mirror the pager under the grid.
       ------------------------------------------------------------------ */
    var PAGER = [['FirstLink', '«', 'First page'], ['PreviousLink', '‹ Prev', 'Previous page'], ['NextLink', 'Next ›', 'Next page'], ['LastLink', '»', 'Last page']];
    function buildBottomPager() {
        var box = $('srchPagerBottom'), jump = $('JumpPage'), total = $('PgClbl');
        if (!box) return;
        var pages = total ? parseInt(textOf(total), 10) || 0 : 0;
        each(PAGER, function (p) {
            var a = $(p[0]);
            if (a && !a.getAttribute('href') && !a.getAttribute('onclick')) a.classList.add('is-disabled');
        });
        if (!jump || pages <= 1 || !$('DbGrid') || $('DbGrid').rows.length <= 1) { box.hidden = true; box.innerHTML = ''; return; }
        var cur = jump.selectedIndex + 1;
        var h = '';
        PAGER.forEach(function (p, i) {
            var real = $(p[0]);
            var dead = !real || real.classList.contains('is-disabled');
            if (i === 2) h += '<span class="srch-pager__page">Page <b class="srch-pager__total">' + cur + '</b> of <b class="srch-pager__total">' + pages + '</b></span>';
            h += '<button type="button" class="srch-pg' + (dead ? ' is-disabled' : '') + '" data-pg="' + p[0] + '" title="' + p[2] + '"' + (dead ? ' disabled' : '') + '>' + p[1] + '</button>';
        });
        box.innerHTML = h;
        box.hidden = false;
    }

    /* ------------------------------------------------------------------
       4. Events (delegated — the panels' HTML is replaced on every refresh)
       ------------------------------------------------------------------ */
    document.addEventListener('keydown', function (e) {
        var t = e.target;
        if (e.key === 'Enter' && t && t.closest && t.closest('.srch-filters__body') && /^(INPUT|SELECT)$/.test(t.tagName) && t.type !== 'submit') {
            e.preventDefault();
            clickServer('Button1');                                    // Enter in any filter = Search
            return;
        }
        if ((e.key === 'Enter' || e.key === ' ') && t && t.classList && t.classList.contains('is-sortable')) {
            e.preventDefault();
            applySort(t.getAttribute('data-sort'));
        }
    });
    document.addEventListener('change', function (e) {
        var id = e.target && e.target.id;
        if (id === 'SortBy' || id === 'SortDir' || id === 'SelectPageSize') clickServer('UpdateDisplayButton');   // no separate "Update Display" click
        if (e.target && e.target.closest && e.target.closest('.srch-filters__body')) markFilters();
    });
    document.addEventListener('input', function (e) {
        if (e.target && e.target.closest && e.target.closest('.srch-filters__body')) markFilters();
    });
    // Clear button: blank the filter inputs ourselves (capture phase, before the postback) so the
    // fields visibly reset and post empty -- the server's Clear doesn't always clear the dynamic
    // textboxes, which made "Clear" look like it did nothing.
    document.addEventListener('click', function (e) {
        var btn = e.target && e.target.closest && e.target.closest('.srch-filters__actions .srch-btn--ghost');
        if (!btn) return;
        each(document.querySelectorAll('.srch-filters__body input[type="text"], .srch-filters__body input:not([type]), .srch-filters__body textarea'), function (inp) { inp.value = ''; });
        each(document.querySelectorAll('.srch-filters__body select'), function (sel) { try { sel.selectedIndex = 0; } catch (x) { } });
        // Also reset the page size (ROWS) and sort (column + ASC/DESC) back to defaults.
        var ps = $('SelectPageSize');
        if (ps) { try { ps.selectedIndex = 0; } catch (x) { } }
        var sb = $('SortBy');
        if (sb) { try { sb.selectedIndex = 0; } catch (x) { } }
        var sd = $('SortDir');
        if (sd) { try { sd.selectedIndex = 0; } catch (x) { } }
        markFilters();
    }, true);
    app.addEventListener('click', function (e) {
        var t = e.target;
        if (!t.closest) return;
        var pg = t.closest('[data-pg]');
        if (pg) { e.preventDefault(); var real = $(pg.getAttribute('data-pg')); if (real) real.click(); return; }
        var th = t.closest('.is-sortable');
        if (th) { e.preventDefault(); applySort(th.getAttribute('data-sort')); return; }
        var row = t.closest('tr.srch-row');
        if (row && !t.closest('a, input, select, button, textarea, label')) {
            var link = row.querySelector('a[href], a[onclick]');
            if (link) link.click();                                    // whole row opens the record
        }
    });

    /* loading state + re-enhance after each partial postback */
    function busy(on) {
        var res = $('srchResults'), ld = $('srchLoading');
        if (res) res.classList.toggle('is-busy', on);
        if (ld) ld.hidden = !on;
    }
    function enhance() {
        try { buildFields(); } catch (e) { if (window.console) console.warn('search-list: filters', e); }
        try { enhanceGrid(); } catch (e) { if (window.console) console.warn('search-list: grid', e); }
        try { buildBottomPager(); } catch (e) { if (window.console) console.warn('search-list: pager', e); }
        busy(false);
    }
    if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        var clearing = false;
        prm.add_beginRequest(function (s, a) {
            busy(true);
            try { var el = a && a.get_postBackElement && a.get_postBackElement(); clearing = !!(el && /btnClear/i.test(el.id || '')); }
            catch (e) { clearing = false; }
        });
        prm.add_endRequest(function () {
            enhance();
            // The server's Clear keeps the old ROWS / sort in its own state, so after the Clear
            // postback we force the dropdowns back to defaults and re-run the display ONCE.
            if (clearing) {
                clearing = false;
                var ps = $('SelectPageSize'); if (ps) ps.selectedIndex = 0;   // ROWS -> 10
                var sb = $('SortBy'); if (sb) sb.selectedIndex = 0;            // default sort column
                var sd = $('SortDir'); if (sd) sd.selectedIndex = 0;           // ASC
                clickServer('UpdateDisplayButton');                           // apply (re-page + re-sort)
            }
        });
    }
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', enhance); else enhance();
})();
