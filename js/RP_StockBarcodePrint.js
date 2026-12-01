/* Stock Statement > Barcode Print
   Popups live in RP_OPeningStockStatement.aspx (ids bcp*), styles in css/stock-barcode-print.css.
   Data comes from the page WebMethods GetBarcodeItems / GetBarcodeSerials (last Search's filters).
   Labels are 2-up EPL, same layout and QR data (ItemCode^SerialNo^Name) as General/GN_BarcodePrint,
   sent straight to the Zebra printer through Zebra Browser Print. */
(function () {
    var B = { rows: [], type: "all", q: "", def: "stock", ctx: null };   // main popup
    var S = { row: null, sel: {}, q: "" };                              // serial picker
    var serialCache = {};
    var lastRows = [];
    var selectedPrinter = null;

    function $(id) { return document.getElementById(id); }
    function esc(s) {
        return String(s == null ? "" : s).replace(/[&<>"']/g, function (c) {
            return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c];
        });
    }
    function show(id) { $(id).classList.add("show"); }
    function hide(id) { $(id).classList.remove("show"); }
    function isShown(id) { return $(id).classList.contains("show"); }
    function toast(t) {
        var e = $("bcpToast"); e.textContent = t; e.classList.add("show");
        clearTimeout(e._t); e._t = setTimeout(function () { e.classList.remove("show"); }, 2600);
    }
    function fmtQty(n) { n = Number(n) || 0; return (Math.round(n * 1000) / 1000).toString(); }
    function digits(v, max) { v = String(v).replace(/[^0-9]/g, ""); return v.length > (max || 4) ? v.slice(0, max || 4) : v; }

    function alertBox(icon, title, html) {
        if (window.Swal) return Swal.fire({ icon: icon, title: title, html: html });
        alert(html.replace(/<br\s*\/?>/gi, "\n").replace(/<[^>]+>/g, "")); return Promise.resolve({ isConfirmed: true });
    }
    function confirmBox(title, html) {
        if (window.Swal) return Swal.fire({ icon: "question", title: title, html: html, showCancelButton: true }).then(function (r) { return r.isConfirmed; });
        return Promise.resolve(confirm(html.replace(/<br\s*\/?>/gi, "\n").replace(/<[^>]+>/g, "")));
    }

    // ASP.NET page method call -> resolves with the method's return value (the "d" member)
    function pageMethod(name, args) {
        var url = window.location.pathname + "/" + name;
        return fetch(url, {
            method: "POST", credentials: "same-origin", cache: "no-store",
            headers: { "Content-Type": "application/json; charset=utf-8" },
            body: JSON.stringify(args || {})
        }).then(function (res) {
            if (!res.ok) throw new Error(name + " failed (" + res.status + ")");
            return res.json();
        }).then(function (j) {
            var d = j && j.d;
            if (!d || !d.ok) throw new Error((d && d.msg) || (name + " failed"));
            return d;
        });
    }

    /* ---------------- main popup ---------------- */
    window.bcpOpen = function () {
        pageMethod("GetBarcodeItems").then(function (d) {
            B.ctx = d; serialCache = {};
            B.rows = d.items.map(function (it) {
                return { item: it, checked: false, isSer: it.st > 0, stickers: 0, sel: {}, avail: null };
            });
            if (!B.rows.length) { alertBox("warning", "warning!", "No records found"); return; }
            B.type = "all"; B.q = ""; $("bcpSearch").value = "";
            applyDefault("stock");
            $("bcpMainSub").textContent = "Stock Statement \u00b7 Branch " + d.branch + " \u00b7 Stock Point " + d.stockPoint +
                " \u00b7 As on " + d.asOn + (d.transit ? " \u00b7 incl. transit" : "") +
                " \u2014 enter stickers for non-serial items, select serial numbers for serial items";
            renderMain(); show("bcpMain");
            setTimeout(function () { $("bcpSearch").focus(); }, 50);
        }).catch(function (e) { alertBox("error", "Barcode Print", esc(e.message)); });
    };

    function applyDefault(d) {
        B.def = d;
        document.querySelectorAll("#bcpDefSeg button").forEach(function (b) { b.classList.toggle("on", b.getAttribute("data-d") === d); });
        B.rows.forEach(function (r) {
            if (!r.isSer) r.stickers = d === "stock" ? Math.max(Math.floor(r.item.qty), 0) : Number(d);
        });
    }
    function serCount(r) { var n = 0; for (var k in r.sel) n += r.sel[k]; return n; }
    function stickersOf(r) { return r.isSer ? serCount(r) : (Number(r.stickers) || 0); }
    function visibleRows() {
        var q = B.q.toLowerCase();
        return B.rows.filter(function (r) {
            if (B.type === "non" && r.isSer) return false;
            if (B.type === "ser" && !r.isSer) return false;
            if (q && (r.item.part + " " + r.item.name).toLowerCase().indexOf(q) < 0) return false;
            return true;
        });
    }
    var TYPE_NAMES = ["", "Single", "Pack", "Batch"];

    function renderMain() {
        var nNon = B.rows.filter(function (r) { return !r.isSer; }).length, nSer = B.rows.length - nNon;
        $("bcpTypeSeg").innerHTML = [["all", "All (" + B.rows.length + ")"], ["non", "Non-Serial (" + nNon + ")"], ["ser", "Serial (" + nSer + ")"]]
            .map(function (t) { return '<button type="button" data-t="' + t[0] + '" class="' + (B.type === t[0] ? "on" : "") + '">' + t[1] + "</button>"; }).join("");
        document.querySelectorAll("#bcpTypeSeg button").forEach(function (b) {
            b.onclick = function () { B.type = b.getAttribute("data-t"); renderMain(); };
        });

        var rows = visibleRows();
        if (!rows.length) $("bcpBody").innerHTML = '<tr><td colspan="8" class="bcp-nores">No items match.</td></tr>';
        else $("bcpBody").innerHTML = rows.map(function (r) {
            var i = B.rows.indexOf(r), it = r.item, sc = serCount(r), nsel = Object.keys(r.sel).length;
            var serCell = r.isSer
                ? '<button type="button" class="bcp-sbtn ' + (nsel ? "done" : "") + '" data-ser="' + i + '">' +
                  (nsel ? "\u2713 " + nsel + (r.avail ? " of " + r.avail.length : "") + " selected \u00b7 Edit" : "\u2630 Select Serials\u2026") + "</button>"
                : '<span class="bcp-dash">\u2014</span>';
            var stCell = r.isSer
                ? '<input type="text" class="bcp-qty" readonly value="' + sc + '" title="Sum of stickers for selected serials">'
                : '<input type="text" class="bcp-qty" data-st="' + i + '" value="' + r.stickers + '" inputmode="numeric" autocomplete="off">';
            return '<tr class="' + (r.checked ? "sel" : "") + '"><td class="c"><input type="checkbox" data-ck="' + i + '" ' + (r.checked ? "checked" : "") + "></td>" +
                '<td class="pn">' + esc(it.part) + "</td><td>" + esc(it.name) + '</td><td class="c">' + esc(it.uom) + '</td><td class="r">' + fmtQty(it.qty) + "</td>" +
                '<td class="c"><span class="bcp-badge ' + (r.isSer ? "ser" : "non") + '">' + (r.isSer ? (TYPE_NAMES[it.st] || "") + " Serial" : "Non-Serial") + "</span></td>" +
                '<td class="c">' + serCell + '</td><td class="c">' + stCell + "</td></tr>";
        }).join("");

        $("bcpAll").checked = rows.length > 0 && rows.every(function (r) { return r.checked; });
        $("bcpPager").innerHTML = "<span>Showing " + rows.length + " of " + B.rows.length + " item" + (B.rows.length === 1 ? "" : "s") + "</span>";

        document.querySelectorAll("#bcpBody [data-ck]").forEach(function (c) {
            c.onchange = function () { B.rows[c.getAttribute("data-ck")].checked = c.checked; renderMain(); };
        });
        document.querySelectorAll("#bcpBody [data-st]").forEach(function (t) {
            t.oninput = function () {
                t.value = digits(t.value);
                var r = B.rows[t.getAttribute("data-st")]; r.stickers = Number(t.value) || 0;
                if (r.stickers > 0 && !r.checked) {
                    r.checked = true; t.closest("tr").classList.add("sel");
                    t.closest("tr").querySelector("[data-ck]").checked = true;
                }
                updateTotals();
            };
        });
        document.querySelectorAll("#bcpBody [data-ser]").forEach(function (b) {
            b.onclick = function () { openSerials(Number(b.getAttribute("data-ser"))); };
        });
        updateTotals();
    }
    function updateTotals() {
        var sel = B.rows.filter(function (r) { return r.checked; });
        var selSt = sel.reduce(function (a, r) { return a + stickersOf(r); }, 0);
        var all = B.rows.reduce(function (a, r) { return a + stickersOf(r); }, 0);
        $("bcpTSel").textContent = sel.length; $("bcpTSelSt").textContent = selSt; $("bcpTAll").textContent = all;
        $("bcpOddWarn").style.display = (selSt % 2 === 1) ? "" : "none";
    }

    /* ---------------- serial picker ---------------- */
    function openSerials(i) {
        var r = B.rows[i];
        var load = serialCache[r.item.id]
            ? Promise.resolve(serialCache[r.item.id])
            : pageMethod("GetBarcodeSerials", { itemId: r.item.id }).then(function (d) { serialCache[r.item.id] = d.serials; return d.serials; });
        load.then(function (serials) {
            r.avail = serials;
            if (!serials.length) { alertBox("warning", "warning!", "No serial numbers in stock for <b>" + esc(r.item.part) + "</b>"); return; }
            S.row = r; S.sel = Object.assign({}, r.sel); S.q = "";
            $("bcpSSearch").value = ""; $("bcpRFrom").value = ""; $("bcpRTo").value = "";
            $("bcpSerStrip").innerHTML =
                "<div><span>Part #</span><br><b>" + esc(r.item.part) + "</b></div>" +
                "<div><span>Item</span><br><b>" + esc(r.item.name) + "</b></div>" +
                "<div><span>Stock Point</span><br><b>" + esc(B.ctx.stockPoint) + "</b></div>" +
                "<div><span>In stock</span><br><b>" + serials.length + " serial" + (serials.length === 1 ? "" : "s") + "</b></div>";
            $("bcpSTotal").textContent = serials.length;
            renderSerials(); show("bcpSer");
            setTimeout(function () { $("bcpSSearch").focus(); }, 50);
        }).catch(function (e) { alertBox("error", "Serial Numbers", esc(e.message)); });
    }
    function serVisible() {
        var q = S.q.toLowerCase();
        return S.row.avail.filter(function (s) { return !q || s.sn.toLowerCase().indexOf(q) >= 0; });
    }
    function perSer() { return Number($("bcpPerSer").value) || 1; }
    function renderSerials() {
        var vis = serVisible();
        $("bcpSBody").innerHTML = vis.length ? vis.map(function (s) {
            var on = S.sel.hasOwnProperty(s.sn);
            return '<tr class="' + (on ? "sel" : "") + '"><td class="c"><input type="checkbox" data-sn="' + esc(s.sn) + '" ' + (on ? "checked" : "") + "></td>" +
                '<td class="mono">' + esc(s.sn) + (S.row.item.st === 3 ? ' <span class="bcp-dash">(' + fmtQty(s.qty) + ")</span>" : "") + "</td>" +
                "<td>" + esc(s.sp) + "</td><td>" + esc(s.ref) + "</td>" +
                '<td class="c"><span class="bcp-pill ' + (s.transit ? "t" : "") + '">' + (s.transit ? "In Transit" : "In Stock") + "</span></td>" +
                '<td class="c"><input type="text" class="bcp-qty" style="width:60px" data-sq="' + esc(s.sn) + '" value="' + (on ? S.sel[s.sn] : 0) + '" ' + (on ? "" : "disabled") + ' autocomplete="off">' +
                (s.sn.length > 20 ? '<span class="bcp-err">&gt; 20 chars, may overlap</span>' : "") + "</td></tr>";
        }).join("") : '<tr><td colspan="6" class="bcp-nores">No serials match.</td></tr>';
        $("bcpSAll").checked = vis.length > 0 && vis.every(function (s) { return S.sel.hasOwnProperty(s.sn); });
        document.querySelectorAll("#bcpSBody [data-sn]").forEach(function (c) {
            c.onchange = function () {
                var sn = c.getAttribute("data-sn");
                if (c.checked) S.sel[sn] = perSer(); else delete S.sel[sn];
                renderSerials();
            };
        });
        document.querySelectorAll("#bcpSBody [data-sq]").forEach(function (t) {
            t.oninput = function () { t.value = digits(t.value, 3); S.sel[t.getAttribute("data-sq")] = Number(t.value) || 0; serTotals(); };
        });
        serTotals();
    }
    function serTotals() {
        var k = Object.keys(S.sel); $("bcpSCnt").textContent = k.length;
        $("bcpSSt").textContent = k.reduce(function (a, x) { return a + S.sel[x]; }, 0);
    }
    function closeSer() { hide("bcpSer"); }

    /* ---------------- print ---------------- */
    function doPrint(all) {
        var rows = all ? B.rows : B.rows.filter(function (r) { return r.checked; });
        if (!all && !rows.length) { alertBox("warning", "warning!", "Please check any row"); return; }
        var missing = rows.filter(function (r) { return r.isSer && !Object.keys(r.sel).length; });
        if (missing.length && !all) {
            alertBox("warning", "warning!", "Select serial numbers for:<br>" +
                missing.map(function (r) { return "<b>" + esc(r.item.part) + "</b> \u2013 " + esc(r.item.name); }).join("<br>"));
            return;
        }
        rows = rows.filter(function (r) { return stickersOf(r) > 0; });
        var total = rows.reduce(function (a, r) { return a + stickersOf(r); }, 0);
        if (total === 0) { alertBox("warning", "warning!", "Stickers count should be Greater than 0"); return; }

        var msg = "";
        rows.forEach(function (r) {
            if (r.isSer) Object.keys(r.sel).forEach(function (sn) {
                if (!msg && sn.length > 20) msg = "SerialNo : " + esc(sn) + " - Has more than 20 Characters which may gets Overlap.<br>";
            });
        });
        if (total % 2 === 1) msg += "The Given Stickers Count leaves one sticker empty.";
        var go = msg ? confirmBox("Hold on !!!", msg + " Do you want to continue?") : Promise.resolve(true);
        go.then(function (ok) { if (ok) preview(rows, total, all, missing); });
    }

    function buildLabels(rows) {
        var out = [];
        rows.forEach(function (r) {
            var it = r.item;
            if (r.isSer) Object.keys(r.sel).forEach(function (sn) {
                for (var k = 0; k < r.sel[sn]; k++) out.push({ part: it.part, serial: sn, code: it.part + "^" + sn + "^" + it.name });
            });
            else for (var k = 0; k < r.stickers; k++) out.push({ part: it.part, serial: "", code: it.part + "^**^" + it.name });
        });
        return out;
    }
    // EPL string field: escape backslash and double quote
    function q(s) { return '"' + String(s).replace(/\\/g, "\\\\").replace(/"/g, '\\"') + '"'; }
    function epl(labels) {
        var L = [], hdr = ["I8,A,001", "Q240,024", "q831", "rN", "S2", "D12", "ZT", "JF", "O", "R96,0", "f100", "N"];
        labels.forEach(function (l, i) {
            if (i % 2 === 0) {
                L = L.concat(hdr);
                L.push("A632,188,2,1,2,2,N," + q(l.part), "A632,152,2,3,1,1,N," + q(l.serial), "b437,5,Q,m2,s3,eL," + q(l.code));
            } else {
                L.push("A312,188,2,1,2,2,N," + q(l.part), "A312,152,2,3,1,1,N," + q(l.serial), "b117,5,Q,m2,s3,eL," + q(l.code), "P1");
            }
        });
        if (labels.length % 2 === 1) L.push("P1");
        return L.join("\r\n") + "\r\n";
    }
    function preview(rows, total, all, skipped) {
        var labels = buildLabels(rows), MAX = 120, nRows = Math.ceil(total / 2);
        $("bcpPvTitle").textContent = total + " label" + (total > 1 ? "s" : "") + " \u00b7 " + nRows + " row" + (nRows > 1 ? "s" : "") + " on 2-up roll";
        $("bcpPvSub").textContent = (all ? "Print All" : "Print (selected rows)") + " \u00b7 " + rows.length + " item(s)" +
            (skipped.length && all ? " \u00b7 skipped " + skipped.length + " serial item(s) with no serials selected" : "");
        var html = labels.slice(0, MAX).map(function (l) {
            return '<div class="bcp-lbl"><div class="qr" title="' + esc(l.code) + '"></div><div class="tx"><div class="p">' + esc(l.part) +
                '</div><div class="s">' + esc(l.serial) + "</div></div></div>";
        }).join("");
        if (labels.length <= MAX && labels.length % 2 === 1) html += '<div class="bcp-lbl blank">empty label</div>';
        $("bcpPvLabels").innerHTML = html;
        $("bcpPvNote").textContent = labels.length > MAX ? "Showing first " + MAX + " of " + labels.length + " labels." : "";
        $("bcpPvEpl").textContent = epl(labels);
        // compact rows for the server (it expands the sticker counts, like GN_BarcodePrint)
        lastRows = [];
        rows.forEach(function (r) {
            var it = r.item;
            if (r.isSer) Object.keys(r.sel).forEach(function (sn) { lastRows.push({ part: it.part, serial: sn, name: it.name, count: r.sel[sn] }); });
            else lastRows.push({ part: it.part, serial: "", name: it.name, count: Number(r.stickers) || 0 });
        });
        setPv("lbl"); show("bcpPrev");
    }
    function setPv(v) {
        document.querySelectorAll("#bcpPvSeg button").forEach(function (b) { b.classList.toggle("on", b.getAttribute("data-v") === v); });
        $("bcpPvLabels").style.display = v === "lbl" ? "" : "none";
        $("bcpPvEpl").style.display = v === "epl" ? "" : "none";
    }

    /* ===== Zebra Browser Print - same concept/code as General/GN_BarcodePrint.aspx (Purchase Receipt) ===== */

    // Path (relative to this page) of the EPL command file written by the server in WriteBarcodeFile.
    var PRN_FILE = "../Temp/BarCode.txt";

    // Grab the default Zebra printer as soon as the page is ready.
    function grabPrinter() {
        if (typeof BrowserPrint === "undefined") {
            console.error("BrowserPrint library not loaded. Check js/BrowserPrint-3.1.250.min.js");
            return;
        }
        BrowserPrint.getDefaultDevice("printer", function (device) {
            selectedPrinter = device;
            console.log("Zebra printer ready: " + (device ? device.name : "none"));
        }, function (err) {
            console.warn("Zebra Browser Print not connected yet: " + err);
        });
    }

    // Fetch the EPL command file produced by the server.
    function fetchPrnData() {
        return fetch(PRN_FILE + "?_=" + new Date().getTime(), { cache: "no-store" })
            .then(function (res) {
                if (!res.ok) throw new Error("Could not read " + PRN_FILE + " (" + res.status + ")");
                return res.text();
            });
    }

    // Send the fetched EPL commands to the selected Zebra printer.
    function sendPrn() {
        fetchPrnData().then(function (eplCommands) {
            selectedPrinter.send(eplCommands, function () {
                console.log("Barcode sent to printer.");
                hide("bcpPrev"); toast("Barcode sent to printer.");
            }, function (err) {
                alert("Printing failed: " + err);
            });
        }).catch(function (err) {
            alert("Printing failed: " + (err && err.message ? err.message : err));
        });
    }

    // Same as print() in GN_BarcodePrint.aspx - called after the server has written the label file.
    function printPrn() {
        if (typeof BrowserPrint === "undefined") {
            alert("Zebra Browser Print is not available. Make sure it is installed and running.");
            return;
        }
        if (selectedPrinter) {
            sendPrn();
        } else {
            // No printer grabbed yet - try once more, then print.
            BrowserPrint.getDefaultDevice("printer", function (device) {
                selectedPrinter = device;
                sendPrn();
            }, function (err) {
                alert("No Zebra printer found. Make sure Zebra Browser Print is installed and running, "
                    + "and a Zebra printer is connected.\n\n" + err);
            });
        }
    }

    // Send to printer: server writes ../Temp/BarCode.txt, then print it (like BtnPrint_Click + print()).
    function sendToPrinter() {
        var btn = $("bcpPvSend"); btn.disabled = true;
        pageMethod("WriteBarcodeFile", { rows: lastRows })
            .then(function () { printPrn(); })
            .catch(function (e) { alertBox("error", "Print", esc(e.message)); })
            .then(function () { btn.disabled = false; });
    }

    /* ---------------- wiring ---------------- */
    function wire() {
        if (!$("bcpMain")) return;
        grabPrinter();

        document.querySelectorAll("[data-bcp-close]").forEach(function (b) { b.onclick = function () { hide(b.getAttribute("data-bcp-close")); }; });
        document.querySelectorAll("#bcpDefSeg button").forEach(function (b) { b.onclick = function () { applyDefault(b.getAttribute("data-d")); renderMain(); }; });
        $("bcpSearch").oninput = function () { B.q = this.value; renderMain(); };
        $("bcpAll").onchange = function () { var v = this.checked; visibleRows().forEach(function (r) { r.checked = v; }); renderMain(); };
        $("bcpPrint").onclick = function () { doPrint(false); };
        $("bcpPrintAll").onclick = function () { doPrint(true); };

        $("bcpSSearch").oninput = function () { S.q = this.value; renderSerials(); };
        $("bcpSSearch").onkeydown = function (e) {
            if (e.key !== "Enter") return;
            e.preventDefault();
            var v = this.value.trim().toLowerCase(); if (!v) return;
            var hit = S.row.avail.filter(function (s) { return s.sn.toLowerCase() === v; })[0];
            if (hit) { S.sel[hit.sn] = S.sel[hit.sn] || perSer(); toast("Ticked " + hit.sn); this.value = ""; S.q = ""; renderSerials(); }
            else toast("Serial not found in stock: " + this.value);
        };
        $("bcpSAll").onchange = function () {
            var v = this.checked, p = perSer();
            serVisible().forEach(function (s) { if (v) { if (!S.sel.hasOwnProperty(s.sn)) S.sel[s.sn] = p; } else delete S.sel[s.sn]; });
            renderSerials();
        };
        $("bcpRBtn").onclick = function () {
            var a = $("bcpRFrom").value.trim().toUpperCase(), b = $("bcpRTo").value.trim().toUpperCase();
            if (!a || !b) { toast("Enter both From and To serials"); return; }
            if (a > b) { var t = a; a = b; b = t; }
            var p = perSer(), n = 0;
            S.row.avail.forEach(function (s) {
                var u = s.sn.toUpperCase();
                if (u >= a && u <= b && !S.sel.hasOwnProperty(s.sn)) { S.sel[s.sn] = p; n++; }
            });
            toast(n + " serial(s) added from range"); renderSerials();
        };
        $("bcpApply").onclick = function () { var p = Number($("bcpPerSer").value) || 0; Object.keys(S.sel).forEach(function (k) { S.sel[k] = p; }); renderSerials(); };
        $("bcpPerSer").oninput = function () { this.value = digits(this.value, 3); };
        $("bcpSerCancel").onclick = closeSer; $("bcpSerX").onclick = closeSer;
        $("bcpSerOk").onclick = function () {
            Object.keys(S.sel).forEach(function (k) { if (!S.sel[k]) delete S.sel[k]; });   // drop zero-sticker serials
            S.row.sel = S.sel;
            if (Object.keys(S.sel).length) S.row.checked = true;
            closeSer(); renderMain();
        };

        document.querySelectorAll("#bcpPvSeg button").forEach(function (b) { b.onclick = function () { setPv(b.getAttribute("data-v")); }; });
        $("bcpPvSend").onclick = sendToPrinter;

        // The popups sit inside the master page <form>: Enter in any popup field must not submit the page.
        document.querySelectorAll(".bcp-overlay").forEach(function (ov) {
            ov.addEventListener("keydown", function (e) { if (e.key === "Enter" && e.target.tagName === "INPUT") e.preventDefault(); });
        });
        document.addEventListener("keydown", function (e) {
            if (e.key !== "Escape" || (window.Swal && Swal.isVisible())) return;
            if (isShown("bcpPrev")) hide("bcpPrev");
            else if (isShown("bcpSer")) closeSer();
            else if (isShown("bcpMain")) hide("bcpMain");
        });
    }
    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", wire);
    else wire();
})();
