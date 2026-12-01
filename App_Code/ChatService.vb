'Purpose: Phase-1 rule/keyword-based chat assistant "Mr.Perfect" (Help/FAQ + Report launcher).
'         Matches the user's question against TWO sources:
'           1. Curated how-to/FAQ entries in App_Data/ChatKnowledge.json (rich step answers).
'           2. The LIVE module catalog (SP_GetModules) - the same list the Smart Navigation
'              page uses - so every form/report is findable by its real name.
'         Read-only. No writes, no external calls.
'Project: PSI (Mehala)
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Web.Script.Serialization
Imports System.Web.Caching
Imports System.Data
Imports System.IO
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Linq
Imports System.Collections.Generic

' One knowledge entry (an FAQ/how-to, a form, or a report shortcut).
Public Class ChatKBEntry
    Public Property id As String
    Public Property keywords As List(Of String)
    Public Property title As String
    Public Property answer As String
    Public Property url As String
    Public Property linkText As String
    ' "faq" | "form" | "report" (filled in by the service, not required in JSON).
    Public Property type As String
    ' Data-driven chat behaviour for this page (ZMODULES.ChatIntent): "" | "ledger"
    ' | "outstanding" | "stock" | "pendingpo" | "pendingso" | "vouching" ...
    Public Property intent As String
End Class

Public Class ChatKnowledge
    Public Property faqs As List(Of ChatKBEntry)
    Public Property reports As List(Of ChatKBEntry)
End Class

' One document definition (data-driven; see App_Data/ChatDocuments.json).
Public Class ChatDoc
    Public Property docType As String
    Public Property label As String
    Public Property aliases As List(Of String)
    Public Property form As String
    Public Property idParam As String
    ' Session flag the target form checks when opening a specific voucher.
    Public Property flag As String
    ' Register report opened from a count card (with the period's date range).
    Public Property report As String
End Class

Public Class ChatDocList
    Public Property documents As List(Of ChatDoc)
End Class

<WebService(Namespace:="http://tempuri.org/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<System.Web.Script.Services.ScriptService()>
Public Class ChatService
    Inherits System.Web.Services.WebService

    Dim dbac As New DBAccess.DBAccess

    Private Const KB_PATH As String = "~/App_Data/ChatKnowledge.json"
    Private Const KB_CACHE_KEY As String = "PSI_ChatKnowledge_v2"
    Private Const MODULES_CACHE_KEY As String = "PSI_ChatModules_v1"
    Private Const RIGHTS_MAP_CACHE_KEY As String = "PSI_ChatPageModuleMap_v1"
    Private Const DOCS_PATH As String = "~/App_Data/ChatDocuments.json"
    Private Const DOCS_CACHE_KEY As String = "PSI_ChatDocuments_v1"
    Private Const MAX_RESULTS As Integer = 4
    Private Const MIN_SCORE As Integer = 2   ' an entry must clear this to be shown at all

    ' Generic words that carry no matching value on their own (keyword-token noise).
    Private Shared ReadOnly Stopwords As New HashSet(Of String)(New String() {
        "report", "reports", "create", "new", "add", "the", "an", "of", "to", "for",
        "list", "open", "show", "me", "my", "get", "want", "how", "do", "in", "on",
        "is", "view", "make", "raise", "please", "can", "you", "a", "and", "with",
        "record", "screen", "page", "form", "template"})

    ' Filler/verb/suffix words stripped when comparing the QUESTION to an entry TITLE,
    ' so "open customer master" -> {customer} and matches the "Customer" title exactly.
    ' (Kept separate from Stopwords: words like "report"/"order"/"receipt" are dropped
    '  as keyword noise but MUST stay in titles to tell entries apart.)
    Private Shared ReadOnly CoreStop As New HashSet(Of String)(New String() {
        "the", "a", "an", "of", "to", "for", "and", "with", "or", "on", "in", "is", "are", "be",
        "open", "show", "go", "goto", "launch", "view", "see", "get", "find",
        "me", "my", "our", "us", "please", "i", "want", "need", "would", "like",
        "how", "do", "does", "can", "could", "you", "your",
        "create", "new", "add", "record", "make", "edit", "update", "modify", "enter", "raise",
        "explain", "explains", "explanation", "tell", "about", "what", "whats", "which",
        "details", "detail", "screen", "page", "form", "template", "master"})

    ' Verbs that signal the user wants to NAVIGATE (open the page), not just read about it.
    ' When one of these is present and exactly one confident match is found, Mr.Perfect
    ' opens the page directly instead of showing a card.
    Private Shared ReadOnly OpenVerbs As New HashSet(Of String)(New String() {
        "open", "launch", "navigate", "goto", "load", "start"})

    ' Generic category words that don't name a specific page on their own. A query made
    ' up only of these is a broad search, so a rights block on it isn't a "no rights" page.
    Private Shared ReadOnly GenericNavWords As New HashSet(Of String)(New String() {
        "report", "reports", "register", "registers", "form", "forms",
        "page", "pages", "list", "screen", "view", "show", "all"})

    ' Phrase words removed when extracting the part-number the user is asking stock for.
    ' (Note: "item" is intentionally NOT here, so codes like "ITEM-001" survive.)
    Private Shared ReadOnly StockPhraseWords As New HashSet(Of String)(New String() {
        "show", "available", "availability", "stock", "of", "for", "the", "part", "number",
        "no", "how", "much", "many", "qty", "quantity", "current", "balance", "hand", "onhand",
        "in", "on", "please", "me", "tell", "whats", "what", "is", "are", "mr", "perfect",
        "give", "check", "find", "particular", "partnumber", "partno", "do", "have", "we",
        "there", "any", "get", "status", "a", "an", "and"})

    ' If a stock-related question also mentions one of these, it's a page/report request,
    ' NOT a live stock-quantity lookup -> let the normal matcher handle it.
    Private Shared ReadOnly StockNavWords As New HashSet(Of String)(New String() {
        "transfer", "report", "register", "inward", "outward", "adhoc", "request",
        "modification", "statement", "ageing", "index", "opening", "physical", "modify"})

    ' Words that signal the user wants a COUNT of documents.
    Private Shared ReadOnly CountWords As New HashSet(Of String)(New String() {
        "count", "counts", "many", "number", "numbers", "total", "totals", "nos", "no", "how"})

    ' Words that signal a time period (also enough to trigger a count on their own).
    Private Shared ReadOnly PeriodWords As New HashSet(Of String)(New String() {
        "today", "yesterday", "week", "weekly", "month", "monthly", "year", "yearly",
        "daily", "mtd", "ytd", "wtd", "finyear", "fy"})

    ' Entry point called by the Mr.Perfect widget. Returns a JSON string.
    <WebMethod(EnableSession:=True)>
    Public Function Ask(ByVal question As String) As String
        Dim ser As New JavaScriptSerializer()
        Try
            If question Is Nothing Then question = ""
            question = question.Trim()

            If question.Length = 0 Then
                Return ser.Serialize(New Dictionary(Of String, Object) From {
                    {"ok", True},
                    {"reply", "Ask me how to do something (e.g. ""create a quotation"") or type a form / report name (e.g. ""digital bill voucher"")."},
                    {"results", New List(Of Object)()}
                })
            End If

            ' Curated how-to entries first (richer answers), then the live module catalog.
            Dim kb As New List(Of ChatKBEntry)()
            kb.AddRange(GetKnowledge())
            kb.AddRange(GetModuleEntries())

            Dim qTokenList As List(Of String) = Tokenize(question)
            Dim qTokens As New HashSet(Of String)(qTokenList)
            Dim qJoined As String = " " & String.Join(" ", qTokenList) & " "
            Dim qCore As HashSet(Of String) = CoreTokens(question)
            Dim qCompact As String = CompactCore(question)

            ' "clear" / "reset" -> wipe the conversation and start fresh (client re-greets).
            Dim lowerAll As String = question.Trim().ToLower()
            If lowerAll = "clear" OrElse lowerAll = "reset" OrElse lowerAll = "clear chat" _
                OrElse lowerAll = "reset chat" OrElse lowerAll = "clear all" OrElse lowerAll = "start over" _
                OrElse lowerAll = "new chat" Then
                SetMode("")
                Return ser.Serialize(New Dictionary(Of String, Object) From {
                    {"ok", True}, {"reset", True}, {"reply", ""}, {"results", New List(Of Object)()}
                })
            End If

            ' "exit" / "esc" / "cancel" ... -> leave any command mode (works from anywhere).
            If lowerAll = "exit" OrElse lowerAll = "esc" OrElse lowerAll = "escape" OrElse lowerAll = "cancel" _
                OrElse lowerAll = "stop" OrElse lowerAll = "quit" OrElse lowerAll = "close" OrElse lowerAll = "done" Then
                SetMode("")
                Return ser.Serialize(New Dictionary(Of String, Object) From {
                    {"ok", True}, {"reply", "Okay. Ask me anything else."}, {"results", New List(Of Object)()}
                })
            End If

            ' Are we in a "keep asking" mode ("ledger" / "stock") from a prior turn?
            Dim currentMode As String = ""
            Dim modeState As Object = HttpContext.Current.Session("psiMode")
            If modeState IsNot Nothing Then currentMode = modeState.ToString()

            ' "help" / "commands" -> quick guide (works from any mode).
            Dim helpPayload As Dictionary(Of String, Object) = HandleHelp(question, qTokens, qJoined)
            If helpPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(helpPayload)
            End If

            ' Bare category word ("report" / "reports" / "register" / "form") -> list those
            ' pages. Done first, so plurals never get mis-caught by a data-flow handler.
            Dim catPayload As Dictionary(Of String, Object) = HandleCategoryList(qCore, qTokens)
            If catPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(catPayload)
            End If

            ' Explicit ledger pick from the B&L pick-list ("bl ledger <name>"): route
            ' straight to the ledger lookup FIRST, so names containing words like
            ' "payable" / "receivable" are not hijacked by the outstanding handler below.
            If question.Trim().ToLower().StartsWith("bl ledger ") Then
                If Not HasRightsForPage("RP_FinYearWiseBooksAndLedgers.aspx") Then
                    SetMode("")
                    Return ser.Serialize(RightsDenied())
                End If
                Dim pickName As String = question.Trim().Substring("bl ledger ".Length).Trim()
                Dim pickPayload As Dictionary(Of String, Object) = LedgerLookup(pickName)
                If pickPayload IsNot Nothing Then
                    SetMode("ledger")
                    Return ser.Serialize(pickPayload)
                End If
            End If

            ' Sticky B&L mode: once in ledger mode, treat EVERY line as a ledger name
            ' (until the user types Exit, which is handled above). This stops names that
            ' contain words like "payable" / "receivable" / "outstanding" from being
            ' grabbed by the outstanding or other command handlers that run below.
            If currentMode = "ledger" Then
                If Not HasRightsForPage("RP_FinYearWiseBooksAndLedgers.aspx") Then
                    SetMode("")
                    Return ser.Serialize(RightsDenied())
                End If
                Dim stickyLedger As Dictionary(Of String, Object) = LedgerLookup(question.Trim())
                If stickyLedger Is Nothing Then
                    stickyLedger = BLReply("No ledger found matching """ & question.Trim() & """. Type another ledger name, or type Exit to leave this command mode.", New List(Of Object)(), New List(Of Object)(), "")
                End If
                SetMode("ledger")
                Return ser.Serialize(stickyLedger)
            End If

            ' "vouchers without image attached" -> list vnos missing an attachment.
            Dim noImgPayload As Dictionary(Of String, Object) = HandleMissingImage(question)
            If noImgPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(noImgPayload)
            End If

            ' "open sales vono 123" / "open sales 6" -> resolve the number and open that voucher.
            ' Runs BEFORE inward/outward so "open sales 6" opens sales voucher 6 instead of being
            ' treated as a part search. (HandleOpenVoucher only fires when a doc alias is present,
            ' and it manages "voucher mode" itself so numbers can be entered continuously.)
            Dim openVoucherPayload As Dictionary(Of String, Object) = HandleOpenVoucher(question, qJoined, qTokens)
            If openVoucherPayload IsNot Nothing Then
                Return ser.Serialize(openVoucherPayload)
            End If

            ' "inward of 001" / "last purchase of 001" -> inward documents for a part.
            Dim inwardPayload As Dictionary(Of String, Object) = HandleInward(question)
            If inwardPayload IsNot Nothing Then
                SetMode("inward")
                Return ser.Serialize(inwardPayload)
            End If

            ' "outward of 001" / "last sales of 001" -> outward documents for a part.
            Dim outwardPayload As Dictionary(Of String, Object) = HandleOutward(question)
            If outwardPayload IsNot Nothing Then
                SetMode("outward")
                Return ser.Serialize(outwardPayload)
            End If

            ' "last vno of customer X" -> latest Sales Order / Quotation / Invoice / Proforma.
            Dim custDocPayload As Dictionary(Of String, Object) = HandleCustomerDocs(question)
            If custDocPayload IsNot Nothing Then
                SetMode("custdoc")
                Return ser.Serialize(custDocPayload)
            End If

            ' "last vno of supplier X" -> latest Purchase Order / Purchase Receipt.
            Dim supDocPayload As Dictionary(Of String, Object) = HandleSupplierDocs(question)
            If supDocPayload IsNot Nothing Then
                SetMode("supdoc")
                Return ser.Serialize(supDocPayload)
            End If

            ' "low stock" / "out of stock" -> reorder-level list (before stock lookup).
            Dim lowStockPayload As Dictionary(Of String, Object) = HandleLowStock(question)
            If lowStockPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(lowStockPayload)
            End If

            ' "pending bills" / "pending voucher upload" -> digital bill vouching counts.
            Dim vouchingPayload As Dictionary(Of String, Object) = HandleDigitalVouching(question)
            If vouchingPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(vouchingPayload)
            End If

            ' "pending sales/purchase orders" -> open order count.
            Dim pendingPayload As Dictionary(Of String, Object) = HandlePendingOrders(question)
            If pendingPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(pendingPayload)
            End If

            ' "overdue / outstanding customers|suppliers" -> list of parties with a balance.
            Dim overduePayload As Dictionary(Of String, Object) = HandleOverdueList(question)
            If overduePayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(overduePayload)
            End If

            ' "outstanding" -> menu (ledger / amount range / age range); handler sets its own mode.
            Dim outstandingPayload As Dictionary(Of String, Object) = HandleOutstanding(question)
            If outstandingPayload IsNot Nothing Then
                Return ser.Serialize(outstandingPayload)
            End If

            ' Live-data: "available stock of <part number>" -> answer + enter stock mode.
            Dim stockPayload As Dictionary(Of String, Object) = HandleStock(question, qTokens)
            If stockPayload IsNot Nothing Then
                SetMode("stock")
                Return ser.Serialize(stockPayload)
            End If

            ' "B&L" -> ask ledger, and enter ledger mode.
            Dim blPayload As Dictionary(Of String, Object) = HandleBooksLedger(question, qJoined)
            If blPayload IsNot Nothing Then
                SetMode("ledger")
                Return ser.Serialize(blPayload)
            End If

            ' "sales last voucher no" -> show last no + Yes/No to open.
            Dim lastVoucherPayload As Dictionary(Of String, Object) = HandleLastVoucher(qJoined, qTokens)
            If lastVoucherPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(lastVoucherPayload)
            End If

            ' Live-data: "how many invoices today / this week / this month" etc.
            Dim countPayload As Dictionary(Of String, Object) = HandleCount(question, qTokens, qJoined)
            If countPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(countPayload)
            End If

            ' Bare document word ("sales" / "invoice" / ...) -> action menu.
            Dim menuPayload As Dictionary(Of String, Object) = HandleDocMenu(qJoined, qTokens, qCore)
            If menuPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(menuPayload)
            End If

            ' "open sales" / "open invoice" / "open purchase receipt" / "open voucher" -> open
            ' that form directly (registry alias -> form), before the generic matcher can
            ' mis-rank it against look-alike FAQ cards like "Sales Order".
            Dim openFormPayload As Dictionary(Of String, Object) = HandleOpenForm(question, qJoined, qTokens, qCore)
            If openFormPayload IsNot Nothing Then
                SetMode("")
                Return ser.Serialize(openFormPayload)
            End If

            ' Still in a mode: treat this line as the next ledger / part number until the
            ' user types a real command (handled above) or an exit word.
            If currentMode = "ledger" OrElse currentMode = "stock" OrElse currentMode = "outstanding" OrElse currentMode = "outstandingamt" OrElse currentMode = "inward" OrElse currentMode = "outward" OrElse currentMode = "custdoc" OrElse currentMode = "supdoc" OrElse currentMode.StartsWith("voucher:") Then
                Dim lower As String = question.ToLower().Trim()
                If lower = "exit" OrElse lower = "cancel" OrElse lower = "stop" OrElse lower = "quit" OrElse lower = "close" OrElse lower = "done" OrElse lower = "esc" OrElse lower = "escape" Then
                    SetMode("")
                    Return ser.Serialize(New Dictionary(Of String, Object) From {
                        {"ok", True}, {"reply", "Okay. Ask me anything else."}, {"results", New List(Of Object)()}
                    })
                End If
                ' Rights gate for the active mode (same page the command that started it uses).
                Dim modePage As String = ""
                If currentMode = "ledger" Then
                    modePage = "RP_FinYearWiseBooksAndLedgers.aspx"
                ElseIf currentMode = "outstanding" OrElse currentMode = "outstandingamt" Then
                    modePage = "RP_AgeingOutstanding_Devexp.aspx"
                ElseIf currentMode = "stock" Then
                    modePage = "RP_StockValueStatement.aspx"
                End If
                If modePage.Length > 0 AndAlso Not HasRightsForPage(modePage) Then
                    SetMode("")
                    Return ser.Serialize(RightsDenied())
                End If

                Dim contPayload As Dictionary(Of String, Object) = Nothing
                If currentMode = "ledger" Then
                    contPayload = LedgerLookup(question.Trim())
                ElseIf currentMode = "outstanding" Then
                    contPayload = OutstandingLookup(question.Trim())
                ElseIf currentMode = "outstandingamt" Then
                    Dim amt As Double = ExtractAmount(question)
                    If amt > 0 Then
                        contPayload = OutstandingByAmount(amt)
                    Else
                        contPayload = BLReply("Please enter a valid amount (e.g. 100000 or 5 lakh).", New List(Of Object)(), New List(Of Object)(), "")
                    End If
                ElseIf currentMode = "inward" Then
                    contPayload = HandleInward("inward of " & question.Trim())
                ElseIf currentMode = "outward" Then
                    contPayload = HandleOutward("outward of " & question.Trim())
                ElseIf currentMode = "custdoc" Then
                    contPayload = HandleCustomerDocs("last vno of customer " & question.Trim())
                ElseIf currentMode = "supdoc" Then
                    contPayload = HandleSupplierDocs("last vno of supplier " & question.Trim())
                ElseIf currentMode.StartsWith("voucher:") Then
                    ' Continuous voucher entry: treat the whole line as the next voucher no
                    ' for this doc type and open it (stays in voucher mode).
                    Dim dt As String = currentMode.Substring("voucher:".Length)
                    Dim term As String = DocInfo(dt)(1)
                    Dim synthQ As String = "open " & term & " vono " & question.Trim()
                    Dim synthTokens As New HashSet(Of String)(Tokenize(synthQ))
                    contPayload = HandleOpenVoucher(synthQ, " " & String.Join(" ", Tokenize(synthQ)) & " ", synthTokens)
                Else
                    contPayload = StockLookup(question.Trim())
                End If
                ' Lookup found nothing for this mode -> STAY in the mode and say so,
                ' instead of dropping through to the generic form / report matcher.
                If contPayload Is Nothing Then
                    Dim typed As String = question.Trim()
                    Dim notFound As String = "No match for """ & typed & """. Type another, or type Exit to leave this command mode."
                    If currentMode = "ledger" Then
                        notFound = "No ledger found matching """ & typed & """. Type another ledger name, or type Exit to leave this command mode."
                    ElseIf currentMode = "outstanding" OrElse currentMode = "outstandingamt" Then
                        notFound = "No outstanding ledger found matching """ & typed & """. Type another name, or type Exit to leave this command mode."
                    ElseIf currentMode = "stock" Then
                        notFound = "No item found matching """ & typed & """. Type another part number, or type Exit to leave this command mode."
                    ElseIf currentMode = "inward" OrElse currentMode = "outward" Then
                        notFound = "No " & currentMode & " document found for """ & typed & """. Type another, or type Exit to leave this command mode."
                    ElseIf currentMode = "custdoc" Then
                        notFound = "No customer found matching """ & typed & """. Type another customer, or type Exit to leave this command mode."
                    ElseIf currentMode = "supdoc" Then
                        notFound = "No supplier found matching """ & typed & """. Type another supplier, or type Exit to leave this command mode."
                    End If
                    contPayload = BLReply(notFound, New List(Of Object)(), New List(Of Object)(), "")
                End If
                SetMode(currentMode)
                Return ser.Serialize(contPayload)
            End If

            ' Anything else -> normal matcher; leave any mode.
            SetMode("")

            Dim scored As New List(Of KeyValuePair(Of Integer, ChatKBEntry))()
            For Each entry As ChatKBEntry In kb
                Dim score As Integer = ScoreEntry(entry, qJoined, qTokens, qCore, qCompact)
                If score >= MIN_SCORE Then
                    scored.Add(New KeyValuePair(Of Integer, ChatKBEntry)(score, entry))
                End If
            Next

            ' Highest score first (stable so curated entries keep their order on ties).
            scored = scored.OrderByDescending(Function(x) x.Key).ToList()

            Dim results As New List(Of Object)()
            Dim seenUrls As New HashSet(Of String)()
            Dim firstTitle As String = ""
            Dim firstUrl As String = ""
            Dim blockedByRights As Boolean = False
            If scored.Count > 0 Then
                ' Only keep matches reasonably close to the best one, so a strong hit
                ' doesn't drag along weak, unrelated entries.
                Dim topScore As Integer = scored(0).Key
                Dim threshold As Integer = Math.Max(MIN_SCORE, CInt(Math.Ceiling(topScore * 0.7)))
                For Each kvp As KeyValuePair(Of Integer, ChatKBEntry) In scored
                    If results.Count >= MAX_RESULTS Then Exit For
                    If kvp.Key < threshold Then Exit For
                    Dim e As ChatKBEntry = kvp.Value
                    Dim urlKey As String = NormalizeUrl(e.url)
                    If urlKey.Length > 0 AndAlso seenUrls.Contains(urlKey) Then Continue For
                    ' Rights gate: hide ANY result whose linked page the user can't open
                    ' (forms, reports AND how-to cards that carry an Open link).
                    If Not String.IsNullOrEmpty(e.url) AndAlso Not HasRightsForPage(e.url) Then
                        blockedByRights = True
                        Continue For
                    End If
                    seenUrls.Add(urlKey)
                    If results.Count = 0 Then
                        firstTitle = e.title
                        firstUrl = e.url
                    End If
                    results.Add(New Dictionary(Of String, Object) From {
                        {"title", e.title},
                        {"answer", e.answer},
                        {"url", e.url},
                        {"linkText", If(String.IsNullOrEmpty(e.linkText), "Open", e.linkText)},
                        {"type", e.type}
                    })
                Next
            End If

            ' Every match was blocked by rights. Only say "no rights" when the query NAMED
            ' something specific (e.g. "customer report", "open purchase order"). A bare
            ' generic word like "report"/"register" is a broad search, not a denied page.
            If results.Count = 0 AndAlso blockedByRights Then
                Dim specific As Boolean = False
                For Each t As String In qCore
                    If Not GenericNavWords.Contains(t) Then
                        specific = True
                        Exit For
                    End If
                Next
                If specific Then
                    Return ser.Serialize(New Dictionary(Of String, Object) From {
                        {"ok", True}, {"reply", "You don't have rights to view this page. Please contact your administrator."}, {"results", New List(Of Object)()}
                    })
                End If
            End If

            ' Navigation intent: an open-verb present AND exactly one confident match
            ' with a URL -> tell the client to open the page directly.
            Dim navIntent As Boolean = False
            For Each v As String In OpenVerbs
                If qTokens.Contains(v) Then
                    navIntent = True
                    Exit For
                End If
            Next
            Dim autoOpen As Boolean = navIntent AndAlso results.Count = 1 AndAlso Not String.IsNullOrEmpty(firstUrl)

            Dim reply As String
            If results.Count = 0 Then
                reply = "Sorry, I couldn't find anything for that yet. Try a form or report name, or words like ""quotation"", ""purchase order"", ""digital bill voucher""."
            ElseIf autoOpen Then
                reply = "Opening " & firstTitle & "..."
            ElseIf results.Count = 1 Then
                reply = "Here's what I found:"
            Else
                reply = "Here are the closest matches:"
            End If

            Return ser.Serialize(New Dictionary(Of String, Object) From {
                {"ok", True},
                {"reply", reply},
                {"results", results},
                {"autoOpen", autoOpen},
                {"openUrl", firstUrl},
                {"openTitle", firstTitle}
            })

        Catch ex As Exception
            Return ser.Serialize(New Dictionary(Of String, Object) From {
                {"ok", False},
                {"reply", "Something went wrong on the server. Please try again."},
                {"results", New List(Of Object)()}
            })
        End Try
    End Function

    ' Score an entry against the question using WHOLE-WORD matching only.
    '  * a full keyword phrase present as whole words  -> +5
    '  * each distinct meaningful word shared (keyword/title vs question) -> +2
    ' Stopwords and short tokens are ignored so generic words like "report"
    ' or fragments like "po" inside "report" never cause false matches.
    Private Function ScoreEntry(ByVal entry As ChatKBEntry, ByVal qJoined As String, ByVal qTokens As HashSet(Of String), ByVal qCore As HashSet(Of String), ByVal qCompact As String) As Integer
        Dim score As Integer = 0
        Dim entryTokens As New HashSet(Of String)()

        ' Compact (spaces-removed) match so "salesorder" hits "Sales Order".
        If Not String.IsNullOrEmpty(qCompact) AndAlso qCompact.Length >= 4 Then
            Dim titleCompact As String = CompactCore(entry.title)
            If titleCompact.Length >= 4 Then
                If qCompact = titleCompact Then
                    score += 12
                ElseIf titleCompact.Contains(qCompact) OrElse qCompact.Contains(titleCompact) Then
                    score += 6
                End If
            End If
        End If

        ' ---- Keyword scoring -------------------------------------------------
        If entry.keywords IsNot Nothing Then
            For Each kw As String In entry.keywords
                Dim kwToks As List(Of String) = Tokenize(kw)
                If kwToks.Count = 0 Then Continue For

                ' Exact alias match (compact, no length gate) so short aliases from
                ' ZMODULES.ChatKeywords like "bl", "po", "so" still hit their page.
                Dim kwCompact As String = CompactCore(kw)
                If qCompact.Length >= 2 AndAlso kwCompact.Length >= 2 AndAlso qCompact = kwCompact Then
                    score += 15
                End If

                ' Strong bonus only for MULTI-WORD phrase matches (specific, e.g.
                ' "proforma invoice"). A lone common word like "invoice" must not get
                ' this bonus, or it would pull in every invoice-related entry.
                If kwToks.Count >= 2 Then
                    Dim kwJoined As String = " " & String.Join(" ", kwToks) & " "
                    If qJoined.Contains(kwJoined) Then
                        score += 5
                    End If
                End If

                For Each t As String In kwToks
                    If t.Length >= 3 AndAlso Not Stopwords.Contains(t) Then
                        entryTokens.Add(t)
                    End If
                Next
            Next
        End If

        ' +2 for each distinct meaningful keyword word shared with the question.
        For Each t As String In entryTokens
            If qTokens.Contains(t) Then
                score += 2
            End If
        Next

        ' ---- Title similarity (makes the entry NAMED like the query win) -----
        ' Compare the question's core words to the entry title's core words, so
        ' "open customer" strongly prefers the entry titled "Customer" over ones
        ' that merely mention the word customer (Sales Order, Receipt, ...).
        Dim titleCore As HashSet(Of String) = CoreTokens(entry.title)
        If qCore.Count > 0 AndAlso titleCore.Count > 0 Then
            If qCore.SetEquals(titleCore) Then
                score += 12                      ' the title IS what the user typed
            ElseIf qCore.IsSubsetOf(titleCore) Then
                score += 7                       ' title is about exactly this (plus more)
            ElseIf titleCore.IsSubsetOf(qCore) Then
                score += 5                       ' user typed the whole title plus extra
            Else
                Dim overlap As Integer = 0
                For Each t As String In qCore
                    If titleCore.Contains(t) Then overlap += 1
                Next
                score += overlap
            End If
        End If

        ' If the user asked for a "report" / "register", prefer report cards over the
        ' matching form (e.g. "stock in stock point register" -> the Register report).
        If qTokens.Contains("report") OrElse qTokens.Contains("register") OrElse qTokens.Contains("reg") OrElse qTokens.Contains("reports") Then
            If entry.type = "report" OrElse entry.type = "report2" Then
                score += 10
            End If
        End If

        Return score
    End Function

    ' True if the token is non-empty and all digits (a voucher number candidate).
    Private Function IsAllDigits(ByVal s As String) As Boolean
        If String.IsNullOrEmpty(s) Then Return False
        For Each c As Char In s
            If Not Char.IsDigit(c) Then Return False
        Next
        Return True
    End Function

    ' Core words of a phrase for TITLE-vs-QUESTION comparison (drops filler/verbs
    ' via CoreStop) so titles and questions can be compared on their real subject.
    Private Function CoreTokens(ByVal text As String) As HashSet(Of String)
        Dim s As New HashSet(Of String)()
        If String.IsNullOrEmpty(text) Then Return s
        For Each t As String In Tokenize(text)
            If t.Length >= 2 AndAlso Not CoreStop.Contains(t) Then
                s.Add(t)
            End If
        Next
        Return s
    End Function

    ' Core words joined with NO spaces, so run-together queries match: "salesorder"
    ' -> "Sales Order", "purchaseorder" -> "Purchase Order".
    Private Function CompactCore(ByVal text As String) As String
        Dim sb As New StringBuilder()
        If String.IsNullOrEmpty(text) Then Return ""
        For Each t As String In Tokenize(text)
            If t.Length >= 2 AndAlso Not CoreStop.Contains(t) Then sb.Append(t)
        Next
        Return sb.ToString()
    End Function

    ' ===== Live stock lookup (Phase 3) ====================================
    ' Returns a ready-to-serialize payload when the question is a stock-quantity
    ' request; otherwise Nothing so the normal matcher handles the question.
    ' Scoped to the logged-in branch / financial year (from Session) - a user only
    ' ever sees stock for their own branch.
    Private Function HandleStock(ByVal question As String, ByVal qTokens As HashSet(Of String)) As Dictionary(Of String, Object)
        If Not MatchesIntent(question, "stock") Then Return Nothing
        ' A stock PAGE/REPORT request (not a quantity lookup) -> defer to the matcher.
        For Each w As String In StockNavWords
            If qTokens.Contains(w) Then Return Nothing
        Next
        If Not HasRightsForPage("RP_StockValueStatement.aspx") Then Return RightsDenied()

        ' Extract the part-number term: strip the stock phrase words, keep the rest.
        Dim term As String = " " & question.ToLower() & " "
        For Each w As String In StockPhraseWords
            term = Regex.Replace(term, "\b" & Regex.Escape(w) & "\b", " ")
        Next
        term = Regex.Replace(term, "\s+", " ").Trim()

        ' Also drop the trigger ALIAS words (ZMODULES ChatKeywords for the stock page),
        ' so typing an alias like "svs" isn't mistaken for a part number.
        Dim aliasToks As HashSet(Of String) = IntentKeywordTokens("stock")
        If aliasToks.Count > 0 AndAlso term.Length > 0 Then
            Dim kept As New List(Of String)()
            For Each t As String In Tokenize(term)
                If Not aliasToks.Contains(t) Then kept.Add(t)
            Next
            term = String.Join(" ", kept).Trim()
        End If

        If term.Length = 0 Then
            Return StockReply("Which part number? For example: ""available stock of ABC123"".", New List(Of Object)())
        End If
        Return StockLookup(term)
    End Function

    ' Resolve a part-number term to its stock (per stock point + total). Reused by
    ' both the "stock of X" command and the persistent stock mode.
    Private Function StockLookup(ByVal term As String) As Dictionary(Of String, Object)
        If String.IsNullOrEmpty(term) Then Return Nothing
        Try
            ' Resolve the term to item(s) via the same SP the item picker uses.
            Dim pItem As String = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, term, 0)
            Dim dsItems As DataSet = dbac.fn_sp_DataSetTblNm("SP_ItemSearch", pItem, "ag")
            If dsItems Is Nothing OrElse dsItems.Tables("ag") Is Nothing OrElse dsItems.Tables("ag").Rows.Count = 0 Then
                Return StockReply("No item found matching """ & term & """. Type another part number, or  type  Exit to Leave this command mode...", New List(Of Object)())
            End If

            Dim branchNm As String = ""
            If HttpContext.Current.Session("branchnm") IsNot Nothing Then branchNm = HttpContext.Current.Session("branchnm").ToString()
            Dim asOn As String = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))

            ' Item Master expects this session flag set when opening a specific item.
            HttpContext.Current.Session("SngMltid") = 1

            Dim ctx As String = ""
            If branchNm.Length > 0 Then ctx = " at " & branchNm
            Dim totalItems As Integer = dsItems.Tables("ag").Rows.Count

            Dim results As New List(Of Object)()
            Dim shown As Integer = 0
            For Each row As DataRow In dsItems.Tables("ag").Rows
                If shown >= 5 Then Exit For
                Dim itemId As String = row("itemid").ToString()
                Dim disp As String = CleanPartNo(row("PartNumber").ToString())

                ' Per-stock-point rows for this item.
                Dim stockRows As List(Of String) = GetItemStockRows(itemId)
                Dim sb As New StringBuilder()
                sb.Append("Available stock" & ctx & " as on " & asOn & ":")
                If stockRows.Count = 0 Then
                    sb.Append(" 0")
                Else
                    Dim total As Double = 0
                    Dim parsedAny As Boolean = False
                    For Each sRow As String In stockRows
                        Dim nm As String = ""
                        Dim q As Double = 0
                        If ParseStock(sRow, nm, q) Then
                            sb.Append(Environment.NewLine & "- " & nm & ": " & q.ToString("0.####"))
                            total += q
                            parsedAny = True
                        Else
                            sb.Append(Environment.NewLine & "- " & sRow)
                        End If
                    Next
                    If parsedAny AndAlso stockRows.Count > 1 Then
                        sb.Append(Environment.NewLine & "Total: " & total.ToString("0.####"))
                    End If
                End If

                ' Deep-link buttons for this item (item master / ledger / stock statement).
                Dim segsPN As String() = row("PartNumber").ToString().Split(","c)
                Dim code As String = segsPN(0).Trim()
                Dim iname As String = ""
                If segsPN.Length >= 2 Then iname = segsPN(1).Trim()
                Dim branchId As String = ""
                If HttpContext.Current.Session("branchid") IsNot Nothing Then branchId = HttpContext.Current.Session("branchid").ToString()
                Dim itemActions As New List(Of Object)()
                itemActions.Add(New Dictionary(Of String, Object) From {{"label", "Item Master"}, {"url", "Masters/Item.aspx?id=" & itemId & "&PopID=1&SngMltid=1"}})
                itemActions.Add(New Dictionary(Of String, Object) From {{"label", "Item Ledger"}, {"url", "Reports/RP_ItemLedger.aspx?ItemCode=" & Uri.EscapeDataString(code) & "&BranchID=" & branchId & "&ItemName=" & Uri.EscapeDataString(iname)}})
                itemActions.Add(New Dictionary(Of String, Object) From {{"label", "Stock Statement"}, {"url", "Reports/RP_StockValueStatement.aspx?ItemCode=" & Uri.EscapeDataString(code) & "&ItemID=" & itemId & "&ItemName=" & Uri.EscapeDataString(iname)}})
                itemActions = FilterActions(itemActions)   ' show only the pages the user can open

                results.Add(New Dictionary(Of String, Object) From {
                    {"title", disp},
                    {"answer", sb.ToString()},
                    {"url", ""},
                    {"linkText", ""},
                    {"type", "stock"},
                    {"cardActions", itemActions}
                })
                shown += 1
            Next

            Dim reply As String
            If results.Count = 1 Then
                reply = "Here is the stock:"
            Else
                reply = "Found " & totalItems & " matching items"
                If totalItems > results.Count Then reply &= " (showing first " & results.Count & ")"
                reply &= ":"
            End If
            Return StockReply(reply, results, "Enter another part number, or type  Exit to Leave this command mode.")

        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the stock right now. Please try again.", New List(Of Object)())
        End Try
    End Function

    ' Per-stock-point stock rows for an item in the logged-in branch, as on today
    ' (the same call the app's item picker uses - SearchList.fn_GetItemStock).
    ' StockPointID = "" means "all stock points" -> one row per point.
    Private Function GetItemStockRows(ByVal itemId As String) As List(Of String)
        Dim list As New List(Of String)()
        Try
            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            p &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("AsonDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            p &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, itemId, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("USP_ItemStockforMulItem", p, "ItemStock")
            If ds IsNot Nothing AndAlso ds.Tables("ItemStock") IsNot Nothing Then
                For Each r As DataRow In ds.Tables("ItemStock").Rows
                    If Not IsDBNull(r("STOCK")) Then list.Add(r("STOCK").ToString())
                Next
            End If
        Catch ex As Exception
        End Try
        Return list
    End Function

    ' A stock row reads like "001 - Stock Point - DARK (5.0000 )".
    ' Pull out the stock-point name and the numeric quantity.
    Private Function ParseStock(ByVal s As String, ByRef name As String, ByRef qty As Double) As Boolean
        name = ""
        qty = 0
        Dim m As Match = Regex.Match(s, "Stock\s*Point\s*-\s*(.*?)\s*\(\s*([-\d.,]+)\s*\)", RegexOptions.IgnoreCase)
        If m.Success Then
            name = m.Groups(1).Value.Trim()
            Double.TryParse(m.Groups(2).Value.Replace(",", ""), qty)
            Return True
        End If
        Return False
    End Function

    ' SP_ItemSearch returns PartNumber as "code,name,itemid" - drop the trailing itemid.
    Private Function CleanPartNo(ByVal p As String) As String
        If String.IsNullOrEmpty(p) Then Return p
        Dim segs() As String = p.Split(","c)
        If segs.Length >= 2 Then
            Dim n As Integer
            If Integer.TryParse(segs(segs.Length - 1).Trim(), n) Then
                Return String.Join(",", segs.Take(segs.Length - 1)).Trim()
            End If
        End If
        Return p
    End Function

    Private Function StockReply(ByVal reply As String, ByVal results As List(Of Object), Optional ByVal footer As String = "") As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"ok", True},
            {"reply", reply},
            {"results", results},
            {"autoOpen", False},
            {"openUrl", ""},
            {"openTitle", ""},
            {"footer", footer}
        }
    End Function

    ' ===== Live document counts (Phase 3) =================================
    ' "how many invoices today / this week / this month" -> counts via a small
    ' dedicated SP (SP_ChatDocCount) that owns the schema/amendment details.
    ' Scoped to the logged-in branch + financial year (from Session).
    Private Function HandleCount(ByVal question As String, ByVal qTokens As HashSet(Of String), ByVal qJoined As String) As Dictionary(Of String, Object)
        ' Which document? (data-driven from the registry)
        Dim docType As String = DetectDoc(qJoined)
        If docType.Length = 0 Then Return Nothing
        Dim label As String = DocInfo(docType)(0)

        ' Require a count / period signal, otherwise it's a page request (e.g. "open invoice").
        Dim signal As Boolean = False
        For Each t As String In qTokens
            If CountWords.Contains(t) OrElse PeriodWords.Contains(t) Then
                signal = True
                Exit For
            End If
        Next
        If Not signal Then Return Nothing
        If Not HasRightsForPage(DocInfo(docType)(2)) Then Return RightsDenied()

        ' Which single period did they ask for? (default = today)
        ' Check the "last/previous" phrases first so "last week" != "this week".
        Dim periodCol As String = "Today"
        Dim periodNice As String = "today"
        If qJoined.Contains(" last year") OrElse qJoined.Contains(" previous year") _
            OrElse qJoined.Contains(" last finyear") OrElse qJoined.Contains(" last financial year") _
            OrElse qJoined.Contains(" previous finyear") OrElse qJoined.Contains(" last fy") Then
            periodCol = "LastYear" : periodNice = "last financial year"
        ElseIf qJoined.Contains(" last month") OrElse qJoined.Contains(" previous month") Then
            periodCol = "LastMonth" : periodNice = "last month"
        ElseIf qJoined.Contains(" last week") OrElse qJoined.Contains(" previous week") Then
            periodCol = "LastWeek" : periodNice = "last week"
        ElseIf qTokens.Contains("yesterday") Then
            periodCol = "Yesterday" : periodNice = "yesterday"
        ElseIf qTokens.Contains("year") OrElse qTokens.Contains("yearly") OrElse qTokens.Contains("ytd") _
            OrElse qTokens.Contains("finyear") OrElse qTokens.Contains("fy") OrElse qJoined.Contains(" financial year") Then
            periodCol = "ThisYear" : periodNice = "this financial year"
        ElseIf qTokens.Contains("month") OrElse qTokens.Contains("monthly") OrElse qTokens.Contains("mtd") Then
            periodCol = "ThisMonth" : periodNice = "this month"
        ElseIf qTokens.Contains("week") OrElse qTokens.Contains("weekly") OrElse qTokens.Contains("wtd") Then
            periodCol = "ThisWeek" : periodNice = "this week"
        End If

        ' Doc term (canonical alias) used to build the follow-up suggestion queries.
        Dim docTerm As String = DocInfo(docType)(1)

        Try
            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            p &= dbac.fn_concat("DocType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, docType, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_ChatDocCount", p, "C")

            If ds Is Nothing OrElse ds.Tables("C") Is Nothing OrElse ds.Tables("C").Rows.Count = 0 Then
                Return CountReply("I couldn't get the " & label & " counts right now.", New List(Of Object)())
            End If

            Dim r As DataRow = ds.Tables("C").Rows(0)
            Dim branchNm As String = ""
            If HttpContext.Current.Session("branchnm") IsNot Nothing Then branchNm = HttpContext.Current.Session("branchnm").ToString()
            Dim ctx As String = ""
            If branchNm.Length > 0 Then ctx = " at " & branchNm

            ' Only the asked period is shown.
            Dim ans As String = label & " " & periodNice & ctx & ": " & CountCell(r, periodCol)

            ' Link to the register report for this period's date range (only if user can open it).
            Dim reportUrl As String = ""
            Dim reportPage As String = DocInfo(docType)(5)
            If Not String.IsNullOrEmpty(reportPage) AndAlso HasRightsForPage(reportPage) Then
                Dim rng As String() = PeriodRange(periodCol)
                ' Pass the financial year of the period too (from the period's start date), so the
                ' report queries the correct year's data instead of the working FY.
                Dim reportFy As Integer = CInt(HttpContext.Current.Session("FinYear"))
                Dim dtFrom As Date
                If Date.TryParse(rng(0), dtFrom) Then reportFy = If(dtFrom.Month >= 4, dtFrom.Year, dtFrom.Year - 1)
                reportUrl = reportPage & "?ChatFrom=" & rng(0) & "&ChatTo=" & rng(1) & "&ChatFY=" & reportFy.ToString()
            End If

            Dim results As New List(Of Object)()
            results.Add(New Dictionary(Of String, Object) From {
                {"title", label & " count"},
                {"answer", ans},
                {"url", reportUrl},
                {"linkText", If(reportUrl = "", "", "Open " & label & " register")},
                {"type", "count"}
            })

            ' Offer the OTHER periods as one-tap follow-up chips.
            Dim suggestions As New List(Of Object)()
            Dim periodDefs As String()() = New String()() {
                New String() {"Today", "Today", "today"},
                New String() {"Yesterday", "Yesterday", "yesterday"},
                New String() {"ThisWeek", "This Week", "this week"},
                New String() {"LastWeek", "Last Week", "last week"},
                New String() {"ThisMonth", "This Month", "this month"},
                New String() {"LastMonth", "Last Month", "last month"},
                New String() {"ThisYear", "This Fin Year", "this finyear"},
                New String() {"LastYear", "Last Fin Year", "last finyear"}
            }
            For Each pd As String() In periodDefs
                If pd(0) <> periodCol Then
                    suggestions.Add(New Dictionary(Of String, Object) From {
                        {"label", pd(1)},
                        {"query", docTerm & " count " & pd(2)}
                    })
                End If
            Next

            Return CountReply("Here is the " & label & " count " & periodNice & ":", results, suggestions)

        Catch ex As Exception
            Return CountReply("Sorry, I couldn't fetch the counts right now.", New List(Of Object)())
        End Try
    End Function

    ' Safely read a count column (returns "0" if missing/null).
    Private Function CountCell(ByVal r As DataRow, ByVal col As String) As String
        Try
            If r.Table.Columns.Contains(col) AndAlso Not IsDBNull(r(col)) Then
                Return r(col).ToString()
            End If
        Catch ex As Exception
        End Try
        Return "0"
    End Function

    Private Function CountReply(ByVal reply As String, ByVal results As List(Of Object), Optional ByVal suggestions As List(Of Object) = Nothing) As Dictionary(Of String, Object)
        If suggestions Is Nothing Then suggestions = New List(Of Object)()
        Dim st As String = ""
        If suggestions.Count > 0 Then st = "Do you want another period?"
        Return New Dictionary(Of String, Object) From {
            {"ok", True},
            {"reply", reply},
            {"results", results},
            {"autoOpen", False},
            {"openUrl", ""},
            {"openTitle", ""},
            {"suggestions", suggestions},
            {"suggestTitle", st}
        }
    End Function

    ' ===== Document action menu + voucher open (Phase 3) ==================
    ' All document definitions come from App_Data/ChatDocuments.json (data-driven):
    ' add a document there - no code change needed here.

    ' Load the document registry (cached, auto-refreshes when the JSON changes).
    Private Function GetDocuments() As List(Of ChatDoc)
        Dim cache As Cache = HttpContext.Current.Cache
        Dim cached As Object = cache(DOCS_CACHE_KEY)
        If cached IsNot Nothing Then Return DirectCast(cached, List(Of ChatDoc))
        Dim docs As New List(Of ChatDoc)()
        Try
            Dim path As String = HttpContext.Current.Server.MapPath(DOCS_PATH)
            Dim data As ChatDocList = New JavaScriptSerializer().Deserialize(Of ChatDocList)(File.ReadAllText(path))
            If data IsNot Nothing AndAlso data.documents IsNot Nothing Then docs = data.documents
            cache.Insert(DOCS_CACHE_KEY, docs, New CacheDependency(path))
        Catch ex As Exception
        End Try
        Return docs
    End Function

    ' Which document is a question about? Longest matching alias wins.
    Private Function DetectDoc(ByVal qJoined As String) As String
        ' "voucher no/number" is a GENERIC phrase (= document number), not the Voucher
        ' document type - strip it so "sales last voucher no" detects Sales, not Voucher.
        Dim s As String = qJoined.Replace(" voucher number", " ").Replace(" voucher nos", " ").Replace(" voucher no", " ")
        Dim bestType As String = ""
        Dim bestLen As Integer = 0
        For Each d As ChatDoc In GetDocuments()
            If d.aliases Is Nothing Then Continue For
            For Each a As String In d.aliases
                If String.IsNullOrEmpty(a) Then Continue For
                If s.Contains(" " & a.ToLower()) AndAlso a.Length > bestLen Then
                    bestLen = a.Length
                    bestType = d.docType
                End If
            Next
        Next
        ' Fall back to ZMODULES-driven aliases (ChatKeywords on a page whose ChatIntent
        ' names a doc, e.g. "tax invoice"/"bill" -> Invoice).
        If bestType = "" Then bestType = DetectDocFromDb(qJoined)
        Return bestType
    End Function

    ' Keyword match for a catalog entry (exact-compact or all-words-present). No verb bypass.
    Private Function EntryKeywordMatch(ByVal question As String, ByVal e As ChatKBEntry) As Boolean
        If e.keywords Is Nothing Then Return False
        Dim qSet As New HashSet(Of String)(Tokenize(question))
        Dim qc As String = CompactCore(question)
        For Each kw As String In e.keywords
            Dim toks As List(Of String) = Tokenize(kw)
            If toks.Count = 0 Then Continue For
            Dim kwc As String = CompactCore(kw)
            If kwc.Length >= 2 AndAlso qc = kwc Then Return True
            Dim allPresent As Boolean = True
            For Each t As String In toks
                If Not qSet.Contains(t) Then
                    allPresent = False
                    Exit For
                End If
            Next
            If allPresent Then Return True
        Next
        Return False
    End Function

    ' Map a ChatIntent value to a doc registry docType ("sales"->INVOICE, "purchase"->
    ' PURRECEIPT, "voucher"->VOUCHER). Matches the doc's docType / label / aliases. "" if not a doc.
    Private Function DocTypeForIntent(ByVal intent As String) As String
        If String.IsNullOrEmpty(intent) Then Return ""
        Dim i As String = intent.ToLower()
        For Each d As ChatDoc In GetDocuments()
            If Not String.IsNullOrEmpty(d.docType) AndAlso d.docType.ToLower() = i Then Return d.docType
            If Not String.IsNullOrEmpty(d.label) AndAlso d.label.ToLower() = i Then Return d.docType
            If d.aliases IsNot Nothing Then
                For Each a As String In d.aliases
                    If a IsNot Nothing AndAlso a.ToLower() = i Then Return d.docType
                Next
            End If
        Next
        Return ""
    End Function

    ' DB-driven doc detection: a page whose ChatIntent names a doc and whose ChatKeywords
    ' match the query -> that docType.
    Private Function DetectDocFromDb(ByVal question As String) As String
        For Each e As ChatKBEntry In GetModuleEntries()
            If String.IsNullOrEmpty(e.intent) Then Continue For
            Dim dt As String = DocTypeForIntent(e.intent)
            If dt = "" Then Continue For
            If EntryKeywordMatch(question, e) Then Return dt
        Next
        Return ""
    End Function

    ' Per-document info {label, term, formUrl, idParam, sessionFlag} from the registry.
    Private Function DocInfo(ByVal docType As String) As String()
        For Each d As ChatDoc In GetDocuments()
            If d.docType = docType Then
                Dim term As String = ""
                If d.aliases IsNot Nothing AndAlso d.aliases.Count > 0 Then term = d.aliases(0)
                Return New String() {If(d.label, ""), term, If(d.form, ""), If(String.IsNullOrEmpty(d.idParam), "id", d.idParam), If(d.flag, ""), If(d.report, "")}
            End If
        Next
        Return New String() {"", "", "", "", "", ""}
    End Function

    ' The from/to dates for a period, matching SP_ChatDocCount's ranges.
    Private Function PeriodRange(ByVal periodCol As String) As String()
        Dim ci As System.Globalization.CultureInfo = System.Globalization.CultureInfo.InvariantCulture
        Dim today As Date = Date.Today
        Dim weekStart As Date = today.AddDays(-CInt(today.DayOfWeek))       ' Sunday start
        Dim monthStart As Date = New Date(today.Year, today.Month, 1)
        ' Financial year (1-Apr -> 31-Mar) from Session("FinYear").
        Dim fy As Integer = today.Year
        Dim fyObj As Object = HttpContext.Current.Session("FinYear")
        If fyObj IsNot Nothing AndAlso IsNumeric(fyObj.ToString()) Then fy = CInt(fyObj)
        Dim finYearStart As Date = New Date(fy, 4, 1)
        Dim finYearEnd As Date = New Date(fy + 1, 3, 31)
        Dim fromD As Date = today, toD As Date = today
        Select Case periodCol
            Case "Yesterday" : fromD = today.AddDays(-1) : toD = today.AddDays(-1)
            Case "ThisWeek" : fromD = weekStart : toD = today
            Case "LastWeek" : fromD = weekStart.AddDays(-7) : toD = weekStart.AddDays(-1)
            Case "ThisMonth" : fromD = monthStart : toD = today
            Case "LastMonth" : fromD = monthStart.AddMonths(-1) : toD = monthStart.AddDays(-1)
            Case "ThisYear" : fromD = finYearStart : toD = finYearEnd          ' this financial year
            Case "LastYear" : fromD = finYearStart.AddYears(-1) : toD = finYearStart.AddDays(-1)   ' last financial year
            Case Else : fromD = today : toD = today   ' Today
        End Select
        Return New String() {fromD.ToString("dd-MMM-yyyy", ci), toD.ToString("dd-MMM-yyyy", ci)}
    End Function

    ' Single-word aliases across all documents (to detect a bare document word).
    Private Function DocWordSet() As HashSet(Of String)
        Dim s As New HashSet(Of String)()
        For Each d As ChatDoc In GetDocuments()
            If d.aliases Is Nothing Then Continue For
            For Each a As String In d.aliases
                If a IsNot Nothing AndAlso a.IndexOf(" "c) < 0 Then s.Add(a.ToLower())
            Next
        Next
        Return s
    End Function

    ' "sales" / "invoice" / "purchase" / "voucher" typed alone -> offer an action menu.
    Private Function HandleDocMenu(ByVal qJoined As String, ByVal qTokens As HashSet(Of String), ByVal qCore As HashSet(Of String)) As Dictionary(Of String, Object)
        Dim docType As String = DetectDoc(qJoined)
        If docType.Length = 0 Then Return Nothing
        ' If they said "open ...", let the direct-open path handle it instead.
        For Each v As String In OpenVerbs
            If qTokens.Contains(v) Then Return Nothing
        Next
        ' Show the menu when the message is JUST a document word (JSON alias) OR when it
        ' matches a ZMODULES alias for a doc page ("bill", "tax invoice").
        Dim viaSingleWord As Boolean = (qCore.Count = 1 AndAlso DocWordSet().Contains(qCore.First()))
        Dim viaDbAlias As Boolean = (DetectDocFromDb(qJoined) <> "")
        If Not (viaSingleWord OrElse viaDbAlias) Then Return Nothing

        Dim info As String() = DocInfo(docType)
        Dim label As String = info(0)
        Dim term As String = info(1)
        If Not HasRightsForPage(info(2)) Then Return RightsDenied()

        Dim actions As New List(Of Object)()
        actions.Add(NewAction("Open", "open", info(2), "Opening " & label & "..."))
        actions.Add(NewAction("Today's count", "send", "", term & " count today"))
        actions.Add(NewAction("Last voucher no", "send", "", term & " last voucher no"))
        actions.Add(NewAction("Open particular vono", "ask", "", "open " & term & " vono"))

        Return ActionReply("What do you want to do with " & label & "?", New List(Of Object)(), actions)
    End Function

    ' "sales last voucher no" -> show the last number, then Yes/No to open it.
    Private Function HandleLastVoucher(ByVal qJoined As String, ByVal qTokens As HashSet(Of String)) As Dictionary(Of String, Object)
        Dim docType As String = DetectDoc(qJoined)
        If docType.Length = 0 Then Return Nothing
        If Not qTokens.Contains("last") Then Return Nothing
        If Not (qTokens.Contains("voucher") OrElse qTokens.Contains("vono") OrElse qTokens.Contains("vno")) Then Return Nothing
        ' "voucher count last week/month/year" names a TIME PERIOD (here "last" belongs to the
        ' period, not the voucher) -> it's a COUNT query, let HandleCount answer it. A plain
        ' "last voucher no" has no period word, so it still reaches this handler.
        For Each t As String In qTokens
            If PeriodWords.Contains(t) OrElse t = "count" OrElse t = "counts" Then Return Nothing
        Next

        Dim info As String() = DocInfo(docType)
        Dim label As String = info(0)
        If Not HasRightsForPage(info(2)) Then Return RightsDenied()
        Try
            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            p &= dbac.fn_concat("DocType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, docType, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_S_ChatLastVoucher", p, "V")
            If ds Is Nothing OrElse ds.Tables("V") Is Nothing OrElse ds.Tables("V").Rows.Count = 0 Then
                Return ActionReply("No " & label & " voucher found yet.", New List(Of Object)(), New List(Of Object)())
            End If
            Dim r As DataRow = ds.Tables("V").Rows(0)
            Dim vno As String = r("VoucherNo").ToString()
            Dim vid As String = r("VoucherID").ToString()

            Dim results As New List(Of Object)()
            results.Add(New Dictionary(Of String, Object) From {
                {"title", label & " - last voucher no"},
                {"answer", "Last " & label & " voucher no: " & vno},
                {"url", ""}, {"linkText", ""}, {"type", "count"}
            })

            SetVoucherFlag(info)   ' set the form's session flag ahead of the open
            ' "Yes, open it" routes through the open-voucher command (kind="send") rather than
            ' opening the URL directly, so it opens the voucher AND enters voucher mode -
            ' the user can then keep typing voucher numbers continuously.
            Dim term As String = info(1)
            Dim actions As New List(Of Object)()
            actions.Add(NewAction("Yes, open it", "send", "", "open " & term & " vono " & vno))
            actions.Add(NewAction("No", "say", "", "Thank you! Ask me anything else."))

            Return ActionReply("Do you want to open this voucher?", results, actions)
        Catch ex As Exception
            Return ActionReply("Sorry, I couldn't get the last " & label & " voucher no right now.", New List(Of Object)(), New List(Of Object)())
        End Try
    End Function

    ' "open sales vono 123" -> resolve the number to its id and open the form.
    Private Function HandleOpenVoucher(ByVal question As String, ByVal qJoined As String, ByVal qTokens As HashSet(Of String)) As Dictionary(Of String, Object)
        Dim docType As String = DetectDoc(qJoined)
        If docType.Length = 0 Then Return Nothing
        ' "last voucher no" belongs to HandleLastVoucher, not here.
        If qTokens.Contains("last") Then Return Nothing

        Dim hasNumber As Boolean = False
        For Each t As String In qTokens
            If IsAllDigits(t) Then hasNumber = True : Exit For
        Next
        Dim hasOpen As Boolean = False
        For Each v As String In OpenVerbs
            If qTokens.Contains(v) Then hasOpen = True : Exit For
        Next
        ' A voucher-number marker: vono / vno / "voucher no" / "no <number>".
        Dim hasMarker As Boolean = qTokens.Contains("vono") OrElse qTokens.Contains("vcno") OrElse qTokens.Contains("vno") _
            OrElse qJoined.Contains(" voucher no") OrElse (qTokens.Contains("no") AndAlso hasNumber)
        ' Accept either an explicit marker, OR a plain "open <doc> <number>" like "open sales 6"
        ' (open-verb + a number), so it opens that voucher instead of falling to a part search.
        If Not hasMarker AndAlso Not (hasOpen AndAlso hasNumber) Then Return Nothing
        ' Need a number or an open-verb; otherwise it's a count ("total vno of voucher").
        If Not (hasNumber OrElse hasOpen) Then Return Nothing
        If Not HasRightsForPage(DocInfo(docType)(2)) Then Return RightsDenied()

        ' Extract the number: text after the last marker word, else the last numeric token.
        Dim ql As String = question.ToLower()
        Dim vno As String = ""
        For Each m As String In New String() {"voucher no", "vono", "vno", " no ", "number", "vcno"}
            Dim mi As Integer = ql.LastIndexOf(m)
            If mi >= 0 Then
                vno = question.Substring(mi + m.Length).Trim()
                If vno.Length > 0 Then Exit For
            End If
        Next
        If vno.Length = 0 AndAlso hasNumber Then
            Dim toks() As String = question.Split(New Char() {" "c})
            For i As Integer = toks.Length - 1 To 0 Step -1
                If IsAllDigits(toks(i).Trim()) Then
                    vno = toks(i).Trim()
                    Exit For
                End If
            Next
        End If
        vno = vno.Trim(New Char() {" "c, ":"c, "-"c, "#"c, "."c, ","c})

        Dim info As String() = DocInfo(docType)
        Dim label As String = info(0)
        Dim term As String = info(1)

        ' No number yet -> ask for it, and enter "voucher mode" so the next lines are
        ' treated as voucher numbers for this doc (type Exit to leave).
        If vno.Length = 0 Then
            SetMode("voucher:" & docType)
            Dim actions As New List(Of Object)()
            actions.Add(NewAction("Enter voucher no", "ask", "", "open " & term & " vono"))
            Return ActionReply("Which " & label & " voucher no do you want to open? (type the no and press Enter; type Exit to leave)", New List(Of Object)(), actions)
        End If

        Try
            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            p &= dbac.fn_concat("DocType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, docType, 1)
            p &= dbac.fn_concat("VoucherNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, vno, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_S_ChatVoucherByNo", p, "V")
            ' Stay in voucher mode so the user can keep entering numbers for this doc.
            SetMode("voucher:" & docType)
            If ds Is Nothing OrElse ds.Tables("V") Is Nothing OrElse ds.Tables("V").Rows.Count = 0 Then
                Return ActionReply("No " & label & " voucher '" & vno & "' found. Type another no, or type Exit to leave.", New List(Of Object)(), New List(Of Object)())
            End If
            Dim vid As String = ds.Tables("V").Rows(0)("VoucherID").ToString()
            Dim openUrl As String = info(2) & "?" & info(3) & "=" & vid
            SetVoucherFlag(info)   ' e.g. Session("invoiceflag") = 1 so the form loads it

            Return New Dictionary(Of String, Object) From {
                {"ok", True},
                {"reply", "Opening " & label & " voucher " & vno & "... (type another no, or Exit to leave)"},
                {"results", New List(Of Object)()},
                {"autoOpen", True},
                {"openUrl", openUrl},
                {"openTitle", label & " " & vno}
            }
        Catch ex As Exception
            Return ActionReply("Sorry, I couldn't open " & label & " voucher '" & vno & "' right now.", New List(Of Object)(), New List(Of Object)())
        End Try
    End Function

    ' "open sales" / "open invoice" / "open purchase receipt" / "open voucher" -> open that
    ' registry form directly. Fires ONLY when the message is just an open-verb plus a document
    ' alias (no number / voucher marker, no extra word), so "open sales order", "open purchase
    ' order" and "open sales register" still fall through to the matcher.
    Private Function HandleOpenForm(ByVal question As String, ByVal qJoined As String, ByVal qTokens As HashSet(Of String), ByVal qCore As HashSet(Of String)) As Dictionary(Of String, Object)
        ' Must be an "open ..." request.
        Dim hasOpen As Boolean = False
        For Each v As String In OpenVerbs
            If qTokens.Contains(v) Then hasOpen = True : Exit For
        Next
        If Not hasOpen Then Return Nothing

        ' A number or a voucher-no marker means "open a specific voucher" -> HandleOpenVoucher.
        For Each t As String In qTokens
            If IsAllDigits(t) Then Return Nothing
        Next
        If qTokens.Contains("vono") OrElse qTokens.Contains("vno") OrElse qTokens.Contains("vcno") _
            OrElse qTokens.Contains("no") OrElse qJoined.Contains(" voucher no") Then Return Nothing

        Dim docType As String = DetectDoc(qJoined)
        If docType.Length = 0 Then Return Nothing

        ' Require the message to be JUST "open <alias>": every content word must be part of
        ' this doc's alias (open-verbs aside). Any leftover word (order / register / status...)
        ' means a different page, so defer to the matcher.
        Dim aliasToks As New HashSet(Of String)()
        For Each d As ChatDoc In GetDocuments()
            If d.docType = docType AndAlso d.aliases IsNot Nothing Then
                For Each a As String In d.aliases
                    For Each tk As String In Tokenize(a)
                        aliasToks.Add(tk)
                    Next
                Next
            End If
        Next
        For Each c As String In qCore
            If OpenVerbs.Contains(c) Then Continue For
            If Not aliasToks.Contains(c) Then Return Nothing
        Next

        Dim info As String() = DocInfo(docType)
        If info Is Nothing OrElse info.Length < 3 OrElse String.IsNullOrEmpty(info(2)) Then Return Nothing
        If Not HasRightsForPage(info(2)) Then Return RightsDenied()

        Dim openUrl As String = info(2)
        Return New Dictionary(Of String, Object) From {
            {"ok", True},
            {"reply", "Opening " & info(0) & "..."},
            {"results", New List(Of Object)() From {
                New Dictionary(Of String, Object) From {
                    {"title", info(0)}, {"answer", "Opens the " & info(0) & " form."},
                    {"url", openUrl}, {"linkText", "Open " & info(0)}, {"type", "form"}
                }
            }},
            {"autoOpen", True},
            {"openUrl", openUrl},
            {"openTitle", info(0)}
        }
    End Function

    ' Set the target form's session flag (e.g. invoiceflag = 1) before opening a
    ' specific voucher, so the form loads that record. info(4) is the flag name.
    Private Sub SetVoucherFlag(ByVal info As String())
        If info IsNot Nothing AndAlso info.Length >= 5 AndAlso Not String.IsNullOrEmpty(info(4)) Then
            HttpContext.Current.Session(info(4)) = 1
        End If
    End Sub

    ' Build one action button descriptor.
    Private Function NewAction(ByVal label As String, ByVal kind As String, ByVal url As String, ByVal query As String) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"label", label},
            {"kind", kind},
            {"url", url},
            {"query", query}
        }
    End Function

    Private Function ActionReply(ByVal reply As String, ByVal results As List(Of Object), ByVal actions As List(Of Object)) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"ok", True},
            {"reply", reply},
            {"results", results},
            {"autoOpen", False},
            {"openUrl", ""},
            {"openTitle", ""},
            {"actions", actions}
        }
    End Function

    ' ===== Books & Ledger summary (Phase 3) ===============================
    ' Flow:  "B&L" -> ask ledger -> user types a ledger -> total debit / credit /
    ' closing balance (with Dr/Cr indicator) for that ledger, current financial year.
    ' Remember (in Session) the current "keep asking" mode: "" | "ledger" | "stock".
    Private Sub SetMode(ByVal modeName As String)
        HttpContext.Current.Session("psiMode") = modeName
    End Sub

    ' ===== User / group rights =========================================
    ' A supervisor sees everything; otherwise the logged-in user needs the VIEW (or
    ' REPORT) permission set for that module - via a user grant (ModulesUserRights2)
    ' or a group grant (ModulesUserRights1), from SP_00261_S_UserRights. A row that
    ' exists with View unchecked counts as NO rights.
    Private Function HasModuleRights(ByVal moduleId As Integer) As Boolean
        Try
            Dim sup As Object = HttpContext.Current.Session("isSupervisor")
            If sup IsNot Nothing AndAlso CBool(sup) = True Then Return True

            Dim empidObj As Object = HttpContext.Current.Session("empid")
            If empidObj Is Nothing Then Return False

            Dim mr As New ModuleRights()
            Dim ArSQL As New System.Collections.ArrayList()
            Dim ArTblNm As New System.Collections.ArrayList()
            Dim ArParam As New System.Collections.ArrayList()
            mr.sb_RightsProc(ArSQL, ArTblNm, ArParam, moduleId.ToString(), CInt(empidObj))
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If ds Is Nothing Then Return True   ' fail-open: a rights-SP error must not lock everyone out
            ' Match the application's own page-access check (ModuleRights.sb_Rights): a user can
            ' open a module when a privilege row exists for them (group grant = ModulesUserRights1,
            ' user grant = ModulesUserRights2). The individual VIEW/REPORT flags are not gated here,
            ' because the app itself opens the page on row-existence alone.
            Dim c1 As Integer = If(ds.Tables.Contains("ModulesUserRights1"), ds.Tables("ModulesUserRights1").Rows.Count, 0)
            Dim c2 As Integer = If(ds.Tables.Contains("ModulesUserRights2"), ds.Tables("ModulesUserRights2").Rows.Count, 0)
            Return (c1 > 0 OrElse c2 > 0)
        Catch ex As Exception
            Return True   ' fail-open on any error
        End Try
    End Function

    ' Standard "no rights" reply.
    Private Function RightsDenied() As Dictionary(Of String, Object)
        Return StockReply("You can't view this data due to user-rights restrictions. Please contact your administrator.", New List(Of Object)())
    End Function

    ' Bare "report" / "register" / "form" -> list the pages of that kind the user can open
    ' (client shows 6 + "More options"). Returns Nothing if the query names something else.
    Private Function HandleCategoryList(ByVal qCore As HashSet(Of String), ByVal qTokens As HashSet(Of String)) As Dictionary(Of String, Object)
        ' Every meaningful word must be a generic category word (qCore drops stop-words, so
        ' it can be empty for e.g. "reports" - that's fine, the want-flags come from qTokens).
        If qCore IsNot Nothing Then
            For Each t As String In qCore
                If Not GenericNavWords.Contains(t) Then Return Nothing   ' a specific word -> normal search
            Next
        End If
        Dim wantRegister As Boolean = qTokens.Contains("register") OrElse qTokens.Contains("registers")
        Dim wantForm As Boolean = qTokens.Contains("form") OrElse qTokens.Contains("forms")
        Dim wantReport As Boolean = qTokens.Contains("report") OrElse qTokens.Contains("reports")
        If Not (wantRegister OrElse wantForm OrElse wantReport) Then Return Nothing

        Dim seen As New HashSet(Of String)()
        Dim sugg As New List(Of Object)()
        For Each e As ChatKBEntry In GetModuleEntries()
            If String.IsNullOrEmpty(e.url) Then Continue For
            Dim isReport As Boolean = (e.type = "report" OrElse e.type = "report2")
            Dim fn As String = PageFileName(e.url)
            Dim urlLower As String = e.url.ToLower()
            Dim titleLower As String = If(e.title, "").ToLower()
            ' Report-ish: a report card, a RP_/Reports page, or a report-sounding name.
            Dim looksReport As Boolean = isReport OrElse fn.StartsWith("rp_") _
                OrElse urlLower.Contains("/reports/") OrElse urlLower.Contains("/fa_reports/") _
                OrElse titleLower.Contains("report") OrElse titleLower.Contains("statement") _
                OrElse titleLower.Contains("register")
            Dim include As Boolean
            If wantRegister Then
                include = looksReport AndAlso titleLower.Contains("register")
            ElseIf wantForm Then
                include = (e.type = "form") AndAlso Not looksReport
            Else
                include = looksReport
            End If
            If Not include Then Continue For
            If String.IsNullOrEmpty(e.url) Then Continue For
            If Not HasRightsForPage(e.url) Then Continue For
            Dim key As String = NormalizeUrl(e.url)
            If key.Length > 0 AndAlso seen.Contains(key) Then Continue For
            seen.Add(key)
            Dim nm As String = e.title.Trim()
            sugg.Add(New Dictionary(Of String, Object) From {{"label", nm}, {"query", "open " & nm}})
            If sugg.Count >= 60 Then Exit For
        Next

        Dim kindLabel As String = If(wantRegister, "registers", If(wantForm, "forms", "reports"))
        If sugg.Count = 0 Then
            Return StockReply("You don't have access to any " & kindLabel & " right now.", New List(Of Object)())
        End If
        Return BLReply("Here are the " & kindLabel & " you can open (" & sugg.Count & "):", New List(Of Object)(), sugg, "", "", 6)
    End Function

    ' Rights for the module that OWNS a page, resolved live from the module catalog
    ' (SP_GetModules -> BaseModuleID) - no hard-coded module ids. A page that isn't
    ' in the catalog isn't gated (returns True).
    Private Function HasRightsForPage(ByVal page As String) As Boolean
        Dim mid As Integer = ModuleIdForPage(page)
        If mid <= 0 Then Return True
        Return HasModuleRights(mid)
    End Function

    ' Keep only the card action buttons whose target page the user has rights to open.
    Private Function FilterActions(ByVal actions As List(Of Object)) As List(Of Object)
        Dim outp As New List(Of Object)()
        If actions Is Nothing Then Return outp
        For Each a As Object In actions
            Dim d As Dictionary(Of String, Object) = TryCast(a, Dictionary(Of String, Object))
            If d Is Nothing Then Continue For
            Dim u As String = ""
            If d.ContainsKey("url") AndAlso d("url") IsNot Nothing Then u = d("url").ToString()
            If u.Length = 0 OrElse HasRightsForPage(u) Then outp.Add(a)
        Next
        Return outp
    End Function

    ' Data-driven trigger: True if the query matches the ChatKeywords of any page whose
    ' ChatIntent = intentName. The specific trigger words live in ZMODULES.ChatKeywords -
    ' code only names the intent. A generic OPEN/GOTO/LAUNCH verb means "just open the
    ' page" (the launcher), so it never fires a data flow.
    ' All keyword tokens of pages carrying a given intent (used to strip trigger aliases
    ' out of a free-text parameter, e.g. the part number in a stock lookup).
    Private Function IntentKeywordTokens(ByVal intentName As String) As HashSet(Of String)
        Dim s As New HashSet(Of String)()
        For Each e As ChatKBEntry In GetModuleEntries()
            If String.IsNullOrEmpty(e.intent) OrElse e.intent <> intentName Then Continue For
            If e.keywords Is Nothing Then Continue For
            For Each kw As String In e.keywords
                For Each t As String In Tokenize(kw)
                    s.Add(t)
                Next
            Next
        Next
        Return s
    End Function

    Private Function MatchesIntent(ByVal question As String, ByVal intentName As String) As Boolean
        Dim qToks As List(Of String) = Tokenize(question)
        Dim qSet As New HashSet(Of String)(qToks)
        For Each v As String In OpenVerbs
            If qSet.Contains(v) Then Return False
        Next
        Dim qc As String = CompactCore(question)
        For Each e As ChatKBEntry In GetModuleEntries()
            If String.IsNullOrEmpty(e.intent) OrElse e.intent <> intentName Then Continue For
            If e.keywords Is Nothing Then Continue For
            For Each kw As String In e.keywords
                Dim toks As List(Of String) = Tokenize(kw)
                If toks.Count = 0 Then Continue For
                ' exact compact alias ("bl", "postatus")
                Dim kwc As String = CompactCore(kw)
                If kwc.Length >= 2 AndAlso qc = kwc Then Return True
                ' all alias words present as whole words ("outstanding" in "outstanding of aaa")
                Dim allPresent As Boolean = True
                For Each t As String In toks
                    If Not qSet.Contains(t) Then
                        allPresent = False
                        Exit For
                    End If
                Next
                If allPresent Then Return True
            Next
        Next
        Return False
    End Function

    ' The BaseModuleID that owns a page (by file name), from the cached catalog. -1 if unknown.
    Private Function ModuleIdForPage(ByVal page As String) As Integer
        Dim fn As String = PageFileName(page)
        If fn.Length = 0 Then Return -1
        Dim map As Dictionary(Of String, Integer) = GetPageModuleMap()
        Dim mid As Integer
        If map.TryGetValue(fn, mid) Then Return mid
        Return -1
    End Function

    ' Reduce any path/url to its lower-case .aspx file name (drops folders + query string).
    Private Function PageFileName(ByVal p As String) As String
        If String.IsNullOrEmpty(p) Then Return ""
        Dim s As String = p.Trim()
        Dim q As Integer = s.IndexOf("?"c)
        If q >= 0 Then s = s.Substring(0, q)
        Dim sl As Integer = s.LastIndexOfAny(New Char() {"/"c, "\"c})
        If sl >= 0 Then s = s.Substring(sl + 1)
        Return s.Trim().ToLower()
    End Function

    ' page-file-name -> BaseModuleID, built from the live catalog. Fresh each message
    ' (per-request), so rights for a newly added form resolve immediately.
    Private Function GetPageModuleMap() As Dictionary(Of String, Integer)
        Dim items As System.Collections.IDictionary = HttpContext.Current.Items
        Dim cached As Object = items(RIGHTS_MAP_CACHE_KEY)
        If cached IsNot Nothing Then Return DirectCast(cached, Dictionary(Of String, Integer))

        Dim map As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Try
            Dim ds As DataSet = GetModulesDataSet()
            If ds IsNot Nothing AndAlso ds.Tables("Modules") IsNot Nothing Then
                For Each row As DataRow In ds.Tables("Modules").Rows
                    If IsDBNull(row("BaseModuleID")) OrElse IsDBNull(row("PagePath")) Then Continue For
                    Dim mid As Integer
                    If Not Integer.TryParse(row("BaseModuleID").ToString(), mid) Then Continue For
                    Dim fn As String = PageFileName(row("PagePath").ToString())
                    If fn.Length > 0 AndAlso Not map.ContainsKey(fn) Then map(fn) = mid
                Next
            End If
        Catch ex As Exception
            ' Swallow: on failure the map is empty -> pages aren't gated (fail-open).
        End Try
        items(RIGHTS_MAP_CACHE_KEY) = map
        Return map
    End Function

    ' "help" / "commands" / "?" -> a quick guide of what Mr.Perfect can do.
    Private Function HandleHelp(ByVal question As String, ByVal qTokens As HashSet(Of String), ByVal qJoined As String) As Dictionary(Of String, Object)
        Dim ql As String = question.ToLower().Trim()
        Dim isHelp As Boolean = qTokens.Contains("help") OrElse qTokens.Contains("commands") OrElse qTokens.Contains("command") _
            OrElse ql = "?" OrElse ql = "menu" OrElse qJoined.Contains(" what can you do") OrElse qJoined.Contains(" what can u do")
        If Not isHelp Then Return Nothing

        ' Help is shown as tappable icon rows: an icon, a short title + one-line
        ' description, and a "Try" button that runs the example query on tap.
        ' "color" picks the icon tint on the client (form / count / num / stock /
        ' ledger / cash / pending / in / out / doc / report).
        Dim rows As New List(Of Object)()
        ' A command containing a <placeholder> at the end is a fill-stub: tapping it
        ' puts the phrase in the input box with the placeholder pre-selected, so the
        ' user just types the part no / vno / name over it instead of running with a
        ' hard-coded sample value.
        rows.Add(HelpRow("ti-forms", "form", "Open a form", "Type a name, or open a form directly",
                         "sales", "open sales", "open purchase receipt no <number>||open purchase receipt no ", "open sales vono <number>||open sales vono "))
        rows.Add(HelpRow("ti-calculator", "count", "Counts", "sales / purchase / voucher by period",
                         "sales count today", "purchase count this month", "voucher count this year", "sales count yesterday"))
        rows.Add(HelpRow("ti-list-numbers", "num", "Last number", "Latest vno of any form",
                         "last vno of invoice", "last vno of voucher", "last vno of purchase receipt"))
        rows.Add(HelpRow("ti-box", "stock", "Stock of a part", "Live quantity, keeps asking for the next",
                         "available stock of <part no>||available stock of part no "))
        rows.Add(HelpRow("ti-alert-triangle", "stock", "Stock alerts", "Out of stock / low stock below N",
                         "out of stock items", "low stock below <qty>||low stock below "))
        rows.Add(HelpRow("ti-book", "ledger", "Books & Ledger", "Type B&L, then a ledger name",
                         "b&l"))
        rows.Add(HelpRow("ti-cash", "cash", "Outstanding", "By ledger / by amount / by age",
                         "outstanding", "outstanding of <ledger>||outstanding of ", "outstanding above <amount>||outstanding above ", "outstanding age >=89"))
        rows.Add(HelpRow("ti-clipboard-list", "pending", "Pending orders", "Open sales / purchase orders",
                         "pending sales order", "pending purchase order"))
        rows.Add(HelpRow("ti-arrow-down-left", "in", "Inward of a part", "Receipts, DC, adhoc-in, returns...",
                         "last inward of <part no>||last inward of part no "))
        rows.Add(HelpRow("ti-arrow-up-right", "out", "Outward of a part", "Invoice, delivery, issues...",
                         "last outward of <part no>||last outward of part no "))
        rows.Add(HelpRow("ti-user-search", "doc", "Customer / supplier docs", "Latest documents of a party",
                         "last vno of customer <name>||last vno of customer ", "last vno of supplier <name>||last vno of supplier "))
        rows.Add(HelpRow("ti-report", "report", "Reports", "Customer, stock value and more",
                         "customer report", "stock value statement report"))

        Return New Dictionary(Of String, Object) From {
            {"ok", True},
            {"reply", "Here's what I can do - tap Try on a row to see its commands:"},
            {"helpRows", rows},
            {"footer", "Tip: type 'exit' to leave any command mode (ledger / stock / outstanding / inward / outward / customer / supplier). Live data always follows your user rights."}
        }
    End Function

    ' One help row for the assistant's "help" output: an icon, a short title and
    ' one-line description, plus all the example commands for that topic. The Try
    ' button runs the command when there is only one, or reveals them all as chips
    ' when there are several.
    Private Function HelpRow(ByVal icon As String, ByVal color As String, ByVal title As String, ByVal desc As String, ByVal ParamArray queries As String()) As Dictionary(Of String, Object)
        Dim ex As New List(Of Object)()
        For Each q As String In queries
            ' "label||fill" marks a fill-stub: the chip shows <label> but tapping it just
            ' drops <fill> into the input box (cursor at end) for the user to complete.
            Dim label As String = q
            Dim fill As String = ""
            Dim sep As Integer = q.IndexOf("||")
            If sep >= 0 Then
                label = q.Substring(0, sep)
                fill = q.Substring(sep + 2)
            End If
            Dim d As New Dictionary(Of String, Object) From {{"label", label}, {"query", label}}
            If fill.Length > 0 Then d("fill") = fill
            ex.Add(d)
        Next
        Return New Dictionary(Of String, Object) From {
            {"icon", icon}, {"color", color}, {"title", title}, {"desc", desc}, {"examples", ex}
        }
    End Function

    ' "outstanding of <customer>" / "balance of <ledger>" -> that ledger's closing
    ' balance (reuses the Books & Ledger lookup - no new SP).
    Private Function HandleOutstanding(ByVal question As String) As Dictionary(Of String, Object)
        Dim qlc As String = question.ToLower()
        Dim ql As String = " " & qlc & " "
        If Not MatchesIntent(question, "outstanding") Then Return Nothing
        If Not HasRightsForPage("RP_AgeingOutstanding_Devexp.aspx") Then Return RightsDenied()

        ' --- By amount range: "outstanding amount <N>" (list) or "outstanding by amount" (ask).
        If ql.Contains(" amount") OrElse ql.Contains(" lakh") OrElse ql.Contains(" lac") OrElse ql.Contains(" crore") OrElse ql.Contains(" above") OrElse ql.Contains(" greater") Then
            Dim n As Double = ExtractAmount(question)
            If n > 0 Then
                SetMode("outstandingamt")
                Return OutstandingByAmount(n)
            End If
            SetMode("outstandingamt")
            Return BLReply("Enter an amount (e.g. 100000 or 5 lakh) to list ledgers with outstanding above it.", New List(Of Object)(), New List(Of Object)(), "")
        End If

        ' --- By age range: "outstanding by age"/"days" (menu) or "outstanding age <range>" (list).
        If ql.Contains(" age") OrElse ql.Contains(" days") OrElse ql.Contains(" bucket") Then
            SetMode("")
            Dim rl As String = ExtractAgeLabel(question)
            If rl.Length > 0 Then Return OutstandingByAge(rl)
            Return OutstandingAgeMenu()
        End If

        ' --- Particular ledger: "outstanding of X" / "outstanding ledger X" / "balance of X".
        Dim term As String = ""
        Dim mi As Integer = qlc.LastIndexOf(" of ")
        If mi >= 0 Then term = question.Substring(mi + 4).Trim()
        If term.Length = 0 Then
            Dim li As Integer = qlc.LastIndexOf(" ledger ")
            If li >= 0 Then term = question.Substring(li + 8).Trim()
        End If
        If term.Length > 0 Then
            SetMode("outstanding")
            Return OutstandingLookup(term)
        End If

        ' "outstanding by ledger" / "outstanding ledger" (no name) -> ask + stay in ledger mode.
        If qlc.Contains("ledger") Then
            SetMode("outstanding")
            Return BLReply("Which ledger? Type the customer / ledger name (e.g. AAA Test customer).", New List(Of Object)(), New List(Of Object)(), "")
        End If

        ' Bare "outstanding" -> show the top-level menu.
        SetMode("")
        Return OutstandingMenu()
    End Function

    ' Top-level outstanding menu: particular ledger / amount range / age range.
    Private Function OutstandingMenu() As Dictionary(Of String, Object)
        Dim actions As New List(Of Object)()
        actions.Add(NewAction("Particular ledger", "send", "", "outstanding by ledger"))
        actions.Add(NewAction("By amount range", "send", "", "outstanding by amount"))
        actions.Add(NewAction("By age range", "send", "", "outstanding by age"))
        Return ActionReply("Outstanding - what would you like to view?", New List(Of Object)(), actions)
    End Function

    ' Age-range menu (standard ageing buckets).
    Private Function OutstandingAgeMenu() As Dictionary(Of String, Object)
        Dim actions As New List(Of Object)()
        ' Build the age buttons from the "L1 Collection" age-bucket definition in the DB
        ' (tmFA_AgeBuckets / txFA_AgeBuckets) so they always match the Ageing report.
        Dim slabs As List(Of String) = L1AgeSlabs()
        If slabs.Count > 0 Then
            For Each s As String In slabs
                actions.Add(NewAction(s & " days", "send", "", "outstanding age " & s))
            Next
        Else
            ' Fallback to the L1 Collection ranges if the DB read fails.
            actions.Add(NewAction("0 - 30 days", "send", "", "outstanding age 0 - 30"))
            actions.Add(NewAction("31 - 60 days", "send", "", "outstanding age 31 - 60"))
            actions.Add(NewAction("61 - 88 days", "send", "", "outstanding age 61 - 88"))
            actions.Add(NewAction("> 88 days", "send", "", "outstanding age > 88"))
        End If
        Return ActionReply("Show ledgers with outstanding in age range:", New List(Of Object)(), actions)
    End Function

    ' The "L1 Collection" age-bucket definition id (tmFA_AgeBuckets). Default "1".
    Private Function L1AgeBucketId() As String
        Try
            Dim ds As DataSet = dbac.fn_SQL_DataSet("SELECT TOP 1 FA_AgeBucketID FROM tmFA_AgeBuckets WHERE Name='L1 Collection' ORDER BY FA_AgeBucketID")
            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
                Return ds.Tables(0).Rows(0)(0).ToString()
            End If
        Catch
        End Try
        Return "1"
    End Function

    ' The "L1 Collection" slab descriptions, ordered by Start
    ' (e.g. "0 - 30", "31 - 60", "61 - 88", "> 88"). These are both the button labels
    ' AND the column names the Ageing SP returns for this definition.
    Private Function L1AgeSlabs() As List(Of String)
        Dim outList As New List(Of String)()
        Try
            Dim ds As DataSet = dbac.fn_SQL_DataSet("SELECT d.Description FROM txFA_AgeBuckets d INNER JOIN tmFA_AgeBuckets m ON m.FA_AgeBucketID = d.FA_AgeBucketID WHERE m.Name='L1 Collection' ORDER BY d.Start")
            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 Then
                For Each r As DataRow In ds.Tables(0).Rows
                    Dim s As String = r(0).ToString().Trim()
                    If s.Length > 0 Then outList.Add(s)
                Next
            End If
        Catch
        End Try
        Return outList
    End Function

    ' Parse an amount from the query (supports plain digits and "lakh"/"crore").
    Private Function ExtractAmount(ByVal question As String) As Double
        Dim ql As String = question.ToLower()
        Dim num As Double = 0
        Dim m As Match = Regex.Match(ql, "([\d,]+(\.\d+)?)")
        If m.Success Then Double.TryParse(m.Groups(1).Value.Replace(",", ""), num)
        If num = 0 Then Return 0
        If ql.Contains("crore") OrElse ql.Contains(" cr") Then
            num *= 10000000
        ElseIf ql.Contains("lakh") OrElse ql.Contains("lac") Then
            num *= 100000
        End If
        Return num
    End Function

    ' Extract the age-range label after the word "age" (e.g. "<=30", "31-60"). "" -> menu.
    Private Function ExtractAgeLabel(ByVal question As String) As String
        Dim ql As String = question.ToLower()
        Dim idx As Integer = ql.IndexOf(" age ")
        If idx >= 0 Then Return question.Substring(idx + 5).Trim()
        Return ""
    End Function

    ' Ageing table for ALL ledgers (same SP + view the report uses). outstandings: 1=Receivable, 2=Payable.
    Private Function GetAgeingTableAll(ByVal outstandings As String) As DataTable
        Try
            Dim asOn As String = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            Dim companyId As String = "1"
            If HttpContext.Current.Session("companyid") IsNot Nothing Then companyId = HttpContext.Current.Session("companyid").ToString()

            Dim p As String = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, companyId, 1)
            p &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, asOn, 1)
            p &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("Outstandings", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, outstandings, 1)
            p &= dbac.fn_concat("CustGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("AgeBucketID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, L1AgeBucketId(), 0)

            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_FA_00027_AgeingOutstanding_BRS_New", p, "Age")
            If ds Is Nothing OrElse ds.Tables("Age") Is Nothing OrElse ds.Tables("Age").Rows.Count = 0 Then Return Nothing
            Return ds.Tables("Age")
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    ' List ledgers whose Total outstanding is >= threshold (same source as the ageing report).
    Private Function OutstandingByAmount(ByVal threshold As Double) As Dictionary(Of String, Object)
        Try
            Dim tbl As DataTable = GetAgeingTableAll("1")
            If tbl Is Nothing Then Return StockReply("No ledgers with outstanding above " & FmtMoney(threshold) & ".", New List(Of Object)(), "Enter another amount, or type  Exit to Leave this command mode..")

            Dim totalCol As String = ""
            For Each col As DataColumn In tbl.Columns
                If col.ColumnName.Replace(" ", "").ToLower() = "total" Then
                    totalCol = col.ColumnName
                    Exit For
                End If
            Next
            If totalCol.Length = 0 Then Return StockReply("Couldn't read the Total column from the ageing report.", New List(Of Object)(), "Enter another amount, or type  Exit to Leave this command mode..")

            Dim nameCol As String = If(tbl.Columns.Contains("LedgerName"), "LedgerName", If(tbl.Columns.Contains("Name"), "Name", ""))
            Dim picked As New List(Of KeyValuePair(Of Double, String))()
            For Each r As DataRow In tbl.Rows
                If IsDBNull(r(totalCol)) Then Continue For
                Dim amt As Double = 0
                If Not Double.TryParse(r(totalCol).ToString(), amt) Then Continue For
                If Math.Abs(amt) < threshold Then Continue For
                Dim nm As String = If(nameCol.Length > 0, r(nameCol).ToString(), "")
                picked.Add(New KeyValuePair(Of Double, String)(Math.Abs(amt), nm))
            Next
            picked.Sort(Function(a, b) b.Key.CompareTo(a.Key))

            Dim results As New List(Of Object)()
            Dim shown As Integer = 0
            For Each kv As KeyValuePair(Of Double, String) In picked
                If shown >= 15 Then Exit For
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", kv.Value}, {"answer", "Outstanding: " & FmtMoney(kv.Key)},
                    {"url", ""}, {"linkText", ""}, {"type", "ledger"}
                })
                shown += 1
            Next

            If picked.Count = 0 Then Return StockReply("No ledgers with outstanding above " & FmtMoney(threshold) & ".", New List(Of Object)(), "Enter another amount, or type  Exit to Leave this command mode..")
            Dim reply As String = "Ledgers with outstanding above " & FmtMoney(threshold) & " (" & picked.Count & ")"
            If picked.Count > shown Then reply &= " - showing top " & shown
            reply &= ":"
            Return StockReply(reply, results, "Enter another amount, or type Exit to leave this command.")
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch outstanding by amount right now.", New List(Of Object)())
        End Try
    End Function

    ' List ledgers with an amount in a particular ageing bucket (RP_FA_00027_AgeingOutstanding_BRS_New).
    Private Function OutstandingByAge(ByVal rangeLabel As String) As Dictionary(Of String, Object)
        Try
            Dim tbl As DataTable = GetAgeingTableAll("1")
            If tbl Is Nothing Then
                Return StockReply("No ledgers with outstanding in " & rangeLabel & ".", New List(Of Object)())
            End If

            ' Find the bucket column that matches the requested range label.
            Dim want As String = rangeLabel.Replace(" ", "").ToLower()
            Dim bucketCol As String = ""
            For Each col As DataColumn In tbl.Columns
                Dim cl As String = col.ColumnName.Replace(" ", "").ToLower()
                If cl = want Then
                    bucketCol = col.ColumnName
                    Exit For
                End If
            Next
            If bucketCol.Length = 0 Then
                For Each col As DataColumn In tbl.Columns
                    Dim cl As String = col.ColumnName.Replace(" ", "").ToLower()
                    If cl.Contains(want) OrElse want.Contains(cl) Then
                        bucketCol = col.ColumnName
                        Exit For
                    End If
                Next
            End If
            If bucketCol.Length = 0 Then
                Return StockReply("Couldn't find the age range """ & rangeLabel & """ in the report.", New List(Of Object)())
            End If

            Dim nameCol As String = If(tbl.Columns.Contains("LedgerName"), "LedgerName", If(tbl.Columns.Contains("Name"), "Name", ""))
            Dim picked As New List(Of KeyValuePair(Of Double, String))()
            For Each r As DataRow In tbl.Rows
                If IsDBNull(r(bucketCol)) Then Continue For
                Dim amt As Double = 0
                If Not Double.TryParse(r(bucketCol).ToString(), amt) Then Continue For
                If amt = 0 Then Continue For
                Dim nm As String = If(nameCol.Length > 0, r(nameCol).ToString(), "")
                picked.Add(New KeyValuePair(Of Double, String)(Math.Abs(amt), nm & "|" & amt.ToString()))
            Next
            picked.Sort(Function(a, b) b.Key.CompareTo(a.Key))

            Dim results As New List(Of Object)()
            Dim shown As Integer = 0
            For Each kv As KeyValuePair(Of Double, String) In picked
                If shown >= 15 Then Exit For
                Dim parts As String() = kv.Value.Split("|"c)
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", parts(0)}, {"answer", rangeLabel & " days outstanding: " & FmtMoney(kv.Key)},
                    {"url", ""}, {"linkText", ""}, {"type", "ledger"}
                })
                shown += 1
            Next

            If picked.Count = 0 Then Return StockReply("No ledgers with outstanding in " & rangeLabel & ".", New List(Of Object)())
            Dim reply As String = "Ledgers with outstanding in " & rangeLabel & " days (" & picked.Count & ")"
            If picked.Count > shown Then reply &= " - showing top " & shown
            reply &= ":"
            Return StockReply(reply, results)
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch outstanding by age right now.", New List(Of Object)())
        End Try
    End Function

    ' Resolve a ledger name to its outstanding summary (or a pick-list when several match).
    Private Function OutstandingLookup(ByVal ledgerText As String) As Dictionary(Of String, Object)
        If String.IsNullOrEmpty(ledgerText) Then Return Nothing
        Try
            Dim p As String = dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ledgerText, 0)
            Dim dsL As DataSet = dbac.fn_sp_DataSetTblNm("SP_LedgerSearch", p, "OpenLedger")
            If dsL Is Nothing OrElse dsL.Tables("OpenLedger") Is Nothing OrElse dsL.Tables("OpenLedger").Rows.Count = 0 Then
                Return BLReply("No ledger found matching """ & ledgerText & """. Type another ledger name.", New List(Of Object)(), New List(Of Object)(), "")
            End If
            Dim rows As DataRowCollection = dsL.Tables("OpenLedger").Rows
            ' Exact name match -> use it directly (picked from the list; avoids re-prompting
            ' when a name is a prefix of another, e.g. "X" vs "X Current A/C").
            For Each r As DataRow In rows
                If r("Name").ToString().Trim().Equals(ledgerText.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return OutstandingSummaryPayload(r("FA_LedgerID").ToString(), r("Name").ToString())
                End If
            Next
            If rows.Count > 1 Then
                Dim sugg As New List(Of Object)()
                Dim n As Integer = 0
                For Each r As DataRow In rows
                    If n >= 50 Then Exit For
                    Dim nm As String = r("Name").ToString()
                    sugg.Add(New Dictionary(Of String, Object) From {{"label", nm}, {"query", "outstanding of " & nm}})
                    n += 1
                Next
                Return BLReply("Found more than one ledger with this name - pick one:", New List(Of Object)(), sugg, "", "", 5)
            End If
            Return OutstandingSummaryPayload(rows(0)("FA_LedgerID").ToString(), rows(0)("Name").ToString())
        Catch ex As Exception
            Return BLReply("Sorry, I couldn't look up that ledger right now.", New List(Of Object)(), New List(Of Object)(), "")
        End Try
    End Function

    ' Outstanding ageing (range buckets + total) for a ledger + open-report button.
    Private Function OutstandingSummaryPayload(ByVal ledgerId As String, ByVal ledgerName As String) As Dictionary(Of String, Object)
        Try
            Dim branchNm As String = ""
            If HttpContext.Current.Session("branchnm") IsNot Nothing Then branchNm = HttpContext.Current.Session("branchnm").ToString()
            Dim asOn As String = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            Dim ctx As String = If(branchNm.Length > 0, " at " & branchNm, "")

            Dim net As Double = GetLedgerClosingNet(ledgerId)
            Dim outstandingsVal As String = If(net >= 0, "1", "2")   ' 1 = Receivable (Dr), 2 = Payable (Cr)
            Dim nature As String = If(net >= 0, "Receivable", "Payable")
            Dim ans As String = GetAgeingText(ledgerId, asOn, ctx, outstandingsVal, nature)
            If ans.Length = 0 Then
                ' Fallback: just the total closing if the ageing SP returns nothing.
                ans = nature & " outstanding as on " & asOn & ctx & ": " & FmtMoney(Math.Abs(net)) & " " & If(net >= 0, "Dr", "Cr")
            End If

            Dim branchId As String = ""
            If HttpContext.Current.Session("branchid") IsNot Nothing Then branchId = HttpContext.Current.Session("branchid").ToString()
            Dim repUrl As String = "FA_Reports/Rp_AgeingOutstanding_Devexp.aspx?ChatLedgerName=" & Uri.EscapeDataString(ledgerName) & "&ChatLedgerID=" & ledgerId & "&BranchID=" & branchId
            Dim acts As New List(Of Object)()
            acts.Add(New Dictionary(Of String, Object) From {{"label", "Open Ageing Outstanding report"}, {"url", repUrl}})
            acts = FilterActions(acts)

            Dim results As New List(Of Object)()
            results.Add(New Dictionary(Of String, Object) From {
                {"title", ledgerName}, {"answer", ans},
                {"url", ""}, {"linkText", ""}, {"type", "ledger"}, {"cardActions", acts}
            })
            Return BLReply("Here is the outstanding:", results, New List(Of Object)(), "", "Enter another ledger name, or type  Exit to Leave this command mode..")
        Catch ex As Exception
            Return BLReply("Sorry, I couldn't get the outstanding right now.", New List(Of Object)(), New List(Of Object)(), "")
        End Try
    End Function

    ' Ageing ranges + total for a ledger from RP_FA_00027_AgeingOutstanding_DevEx.
    ' Handles both a pivoted result (a column per range) and a normalised one
    ' (Range/Amount rows). Returns "" if nothing usable came back.
    Private Function GetAgeingText(ByVal ledgerId As String, ByVal asOn As String, ByVal ctx As String, ByVal outstandings As String, ByVal nature As String) As String
        Try
            Dim companyId As String = "1"
            If HttpContext.Current.Session("companyid") IsNot Nothing Then companyId = HttpContext.Current.Session("companyid").ToString()
            Dim p As String = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, companyId, 1)
            p &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, asOn, 1)
            p &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ledgerId, 1)
            p &= dbac.fn_concat("FA_LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("Outstandings", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, outstandings, 1)
            p &= dbac.fn_concat("CustGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("AgeBucketID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, L1AgeBucketId(), 0)

            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_FA_00027_AgeingOutstanding_BRS_New", p, "Age")
            If ds Is Nothing OrElse ds.Tables("Age") Is Nothing OrElse ds.Tables("Age").Rows.Count = 0 Then Return ""
            Dim tbl As DataTable = ds.Tables("Age")
            Dim sb As New StringBuilder()
            sb.Append(nature & " ageing as on " & asOn & ctx & ":")

            If tbl.Columns.Contains("Range") AndAlso tbl.Columns.Contains("Amount") Then
                ' Normalised: one row per range.
                Dim total As Double = 0
                For Each r As DataRow In tbl.Rows
                    Dim amt As Double = 0
                    If Not IsDBNull(r("Amount")) Then Double.TryParse(r("Amount").ToString(), amt)
                    sb.Append(Environment.NewLine & "- " & r("Range").ToString() & ": " & FmtMoney(amt))
                    total += amt
                Next
                sb.Append(Environment.NewLine & "Total: " & FmtMoney(total))
            Else
                ' Pivoted: a numeric column per range (skip id/name columns).
                Dim r As DataRow = tbl.Rows(0)
                Dim totalLine As String = ""
                For Each col As DataColumn In tbl.Columns
                    Dim cn As String = col.ColumnName
                    Dim cl As String = cn.ToLower()
                    If cl = "ledgername" OrElse cl = "fa_ledgerid" OrElse cl = "companyid" OrElse cl = "ledger" OrElse cl = "name" OrElse cl = "laie" Then Continue For
                    If IsDBNull(r(cn)) Then Continue For
                    Dim v As Double
                    If Not Double.TryParse(r(cn).ToString(), v) Then Continue For
                    If cl = "total" Then
                        totalLine = "Total: " & FmtMoney(v)
                    Else
                        sb.Append(Environment.NewLine & "- " & cn & ": " & FmtMoney(v))
                    End If
                Next
                If totalLine.Length > 0 Then sb.Append(Environment.NewLine & totalLine)
            End If
            Return sb.ToString()
        Catch ex As Exception
            Return ""
        End Try
    End Function

    ' Ledger net closing (signed: + = Dr) for the current FY, from the Books & Ledgers SP.
    Private Function GetLedgerClosingNet(ByVal ledgerId As String) As Double
        Try
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))
            Dim fromDate As String = "01-Apr-" & fy.ToString()
            Dim toDate As String = "31-Mar-" & (fy + 1).ToString()
            Dim companyId As String = "1"
            If HttpContext.Current.Session("companyid") IsNot Nothing Then companyId = HttpContext.Current.Session("companyid").ToString()

            Dim p As String = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, companyId, 1)
            p &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
            p &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, fromDate, 1)
            p &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, toDate, 1)
            p &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ledgerId, 1)
            p &= dbac.fn_concat("FA_AgainstLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("WhereAmtIs", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "", 0)

            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_FA_00014_FABooksAndLedgers", p, "BAndL")
            If ds Is Nothing OrElse ds.Tables("BAndL") Is Nothing Then Return 0
            Dim tbl As DataTable = ds.Tables("BAndL")
            Dim totD As Double = 0, totC As Double = 0, opening As Double = 0
            Dim gotOpening As Boolean = False
            For Each row As DataRow In tbl.Rows
                If tbl.Columns.Contains("Debit") AndAlso Not IsDBNull(row("Debit")) Then totD += CDbl(row("Debit"))
                If tbl.Columns.Contains("Credit") AndAlso Not IsDBNull(row("Credit")) Then totC += CDbl(row("Credit"))
                If Not gotOpening AndAlso tbl.Columns.Contains("Opening") AndAlso Not IsDBNull(row("Opening")) Then
                    opening = CDbl(row("Opening"))
                    gotOpening = True
                End If
            Next
            ' dataset debit/credit are voucher-side (opposite of report display) -> swap.
            Return opening + totC - totD
        Catch ex As Exception
            Return 0
        End Try
    End Function

    ' "overdue customers" / "outstanding customers" / "outstanding suppliers" ->
    ' list of parties with an outstanding balance (reuses RP_FA_00023_Outstandings).
    Private Function HandleOverdueList(ByVal question As String) As Dictionary(Of String, Object)
        Dim ql As String = question.ToLower()
        ' "outstanding OF <name>" is a single-ledger lookup -> let HandleOutstanding do it.
        If ql.Contains(" of ") Then Return Nothing
        If Not MatchesIntent(question, "outstanding") Then Return Nothing
        ' Sub-syntax: is this a LIST request (vs the outstanding menu)?
        Dim isList As Boolean = ql.Contains("overdue") OrElse ql.Contains("receivable") OrElse ql.Contains("payable") _
            OrElse ql.Contains("customer") OrElse ql.Contains("supplier") OrElse ql.Contains("vendor") _
            OrElse ql.Contains("parties") OrElse ql.Contains("party") OrElse ql.Contains("all") OrElse ql.Contains("list")
        If Not isList Then Return Nothing
        If Not HasRightsForPage("RP_AgeingOutstanding_Devexp.aspx") Then Return RightsDenied()

        Dim isSupplier As Boolean = ql.Contains("supplier") OrElse ql.Contains("payable") OrElse ql.Contains("vendor")
        ' EnumBasicLedgerTypes: 3 = PayableParty (suppliers), 4 = ReceivableParty (customers).
        Dim typeId As String = If(isSupplier, "3", "4")
        Dim label As String = If(isSupplier, "Suppliers", "Customers")

        Try
            Dim asOn As String = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            Dim companyId As String = "1"
            If HttpContext.Current.Session("companyid") IsNot Nothing Then companyId = HttpContext.Current.Session("companyid").ToString()

            Dim p As String = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, companyId, 1)
            p &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            p &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, asOn, 1)
            p &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, typeId, 1)
            p &= dbac.fn_concat("Outstandings", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("OrderBy", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "1", 1)
            p &= dbac.fn_concat("IsOpening", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            p &= dbac.fn_concat("ResultInTempTble", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            p &= dbac.fn_concat("Ledger", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("CustGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)

            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_FA_00023_Outstandings", p, "dtOutstandings")
            If ds Is Nothing OrElse ds.Tables("dtOutstandings") Is Nothing OrElse ds.Tables("dtOutstandings").Rows.Count = 0 Then
                Return StockReply("No outstanding " & label.ToLower() & " right now.", New List(Of Object)())
            End If

            Dim tbl As DataTable = ds.Tables("dtOutstandings")
            Dim hasName As Boolean = tbl.Columns.Contains("LedgerName")
            Dim hasAmt As Boolean = tbl.Columns.Contains("Amount")
            Dim results As New List(Of Object)()
            Dim shown As Integer = 0, total As Integer = 0
            For Each r As DataRow In tbl.Rows
                Dim amt As Double = 0
                If hasAmt AndAlso Not IsDBNull(r("Amount")) Then Double.TryParse(r("Amount").ToString(), amt)
                If amt = 0 Then Continue For
                total += 1
                If shown >= 15 Then Continue For
                Dim nm As String = If(hasName, r("LedgerName").ToString(), "")
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", nm}, {"answer", "Outstanding: " & FmtMoney(amt)},
                    {"url", ""}, {"linkText", ""}, {"type", "ledger"}
                })
                shown += 1
            Next

            If total = 0 Then Return StockReply("No outstanding " & label.ToLower() & " right now.", New List(Of Object)())
            Dim reply As String = label & " with outstanding (" & total & ")"
            If total > shown Then reply &= " - showing first " & shown
            reply &= ":"
            Return StockReply(reply, results)
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the outstanding list right now.", New List(Of Object)())
        End Try
    End Function

    ' "out of stock" (qty <= 0) and "low stock below N" (qty < N), from the Stock
    ' Value Statement report's SP (RP_02209_S_StockValueStatement) - no custom SP.
    Private Function HandleLowStock(ByVal question As String) As Dictionary(Of String, Object)
        Dim ql As String = question.ToLower()
        If Not MatchesIntent(question, "stock") Then Return Nothing
        ' Sub-syntax: out-of-stock vs low-stock (else it's an available-stock lookup -> HandleStock).
        Dim isOut As Boolean = ql.Contains("out of stock") OrElse ql.Contains("no stock") OrElse ql.Contains("zero stock") OrElse ql.Contains("nil stock")
        Dim isLow As Boolean = ql.Contains("low stock") OrElse ql.Contains("reorder") OrElse ql.Contains("stock alert") OrElse ql.Contains("short stock")
        If Not (isOut OrElse isLow) Then Return Nothing
        If Not HasRightsForPage("RP_StockValueStatement.aspx") Then Return RightsDenied()

        ' out-of-stock => qty <= 0 ; low stock => qty < N (N from text, default 10).
        Dim outMode As Boolean = isOut AndAlso Not isLow
        Dim threshold As Double = 10
        If Not outMode Then
            For Each t As String In ql.Split(New Char() {" "c})
                If IsAllDigits(t.Trim()) Then
                    Double.TryParse(t.Trim(), threshold)
                    Exit For
                End If
            Next
        End If

        Try
            Dim asOn As String = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            Dim p As String = dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            p &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, asOn, 1)
            p &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("SortBY", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "ITEMCODE", 1)
            p &= dbac.fn_concat("strWHProp", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("RepType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
            p &= dbac.fn_concat("WHQty", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_02209_S_StockValueStatement", p, "DTStock")
            If ds Is Nothing OrElse ds.Tables("DTStock") Is Nothing Then
                Return StockReply("Couldn't fetch stock right now.", New List(Of Object)())
            End If
            Dim tbl As DataTable = ds.Tables("DTStock")
            Dim hasQ As Boolean = tbl.Columns.Contains("Quantity")
            Dim hasCode As Boolean = tbl.Columns.Contains("ItemCode")
            Dim hasName As Boolean = tbl.Columns.Contains("ItemName")
            Dim hasUom As Boolean = tbl.Columns.Contains("UOM")

            Dim results As New List(Of Object)()
            Dim matched As Integer = 0
            For Each r As DataRow In tbl.Rows
                Dim q As Double = 0
                If hasQ AndAlso Not IsDBNull(r("Quantity")) Then Double.TryParse(r("Quantity").ToString(), q)
                Dim hit As Boolean = If(outMode, q <= 0, q < threshold)
                If Not hit Then Continue For
                matched += 1
                If results.Count >= 15 Then Continue For
                Dim nm As String = ""
                If hasCode Then nm = r("ItemCode").ToString()
                If hasName AndAlso Not IsDBNull(r("ItemName")) Then nm = (nm & " " & r("ItemName").ToString()).Trim()
                Dim uom As String = If(hasUom AndAlso Not IsDBNull(r("UOM")), " " & r("UOM").ToString(), "")
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", nm}, {"answer", "Stock: " & q.ToString("0.####") & uom},
                    {"url", ""}, {"linkText", ""}, {"type", "stock"}
                })
            Next

            Dim reply As String
            If matched = 0 Then
                reply = If(outMode, "No out-of-stock items.", "No items with stock below " & threshold.ToString("0.####") & ".")
            ElseIf outMode Then
                reply = "Out-of-stock items (" & matched & ")"
                If matched > results.Count Then reply &= " - showing first " & results.Count
                reply &= ":"
            Else
                reply = "Items with stock below " & threshold.ToString("0.####") & " (" & matched & ")"
                If matched > results.Count Then reply &= " - showing first " & results.Count
                reply &= ":"
            End If
            If matched = 0 Then Return StockReply(reply, New List(Of Object)())
            Dim acts As New List(Of Object)()
            acts.Add(NewAction("Open Stock Value Statement report", "open", "Reports/RP_StockValueStatement.aspx", ""))
            Return ActionReply(reply, results, acts)
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch stock items right now.", New List(Of Object)())
        End Try
    End Function

    ' "pending bills" / "pending voucher upload/approval" -> Digital Bill Vouching counts
    ' (USP_S_CountOFFiles: BillVouchingCount + VoucherApprovalCount) + open-page button.
    Private Function HandleDigitalVouching(ByVal question As String) As Dictionary(Of String, Object)
        Dim ql As String = question.ToLower()
        If Not MatchesIntent(question, "vouching") Then Return Nothing
        If Not HasRightsForPage("AM_UploadedFilesaspx.aspx") Then Return RightsDenied()
        ' Sub-syntax: which card(s) to show (bill / voucher / both).
        Dim isVou As Boolean = ql.Contains("voucher") AndAlso Not ql.Contains("bill")
        Dim isBill As Boolean = ql.Contains("bill") AndAlso Not ql.Contains("voucher")
        Dim isDigital As Boolean = ql.Contains("digital") OrElse (ql.Contains("bill") AndAlso ql.Contains("voucher")) OrElse (Not isVou AndAlso Not isBill)

        Try
            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("USP_S_CountOFFiles", p, "FilesCount")
            If ds Is Nothing OrElse ds.Tables("FilesCount") Is Nothing OrElse ds.Tables("FilesCount").Rows.Count = 0 Then
                Return StockReply("Couldn't get the digital bill / voucher counts right now.", New List(Of Object)())
            End If
            Dim r As DataRow = ds.Tables("FilesCount").Rows(0)
            Dim billCnt As String = If(IsDBNull(r("BillVouchingCount")), "0", r("BillVouchingCount").ToString())
            Dim vouCnt As String = If(IsDBNull(r("VoucherApprovalCount")), "0", r("VoucherApprovalCount").ToString())

            Dim onlyVou As Boolean = isVou AndAlso Not isBill AndAlso Not isDigital
            Dim onlyBill As Boolean = isBill AndAlso Not isVou AndAlso Not isDigital

            Dim results As New List(Of Object)()
            If Not onlyVou Then
                Dim billActs As New List(Of Object)()
                billActs.Add(New Dictionary(Of String, Object) From {{"label", "Open Uploaded Files"}, {"url", "Admin/AM_UploadedFilesaspx.aspx"}})
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", "Pending Bills"}, {"answer", "Pending: " & billCnt},
                    {"url", ""}, {"linkText", ""}, {"type", "count"}, {"cardActions", FilterActions(billActs)}
                })
            End If
            If Not onlyBill Then
                Dim vouActs As New List(Of Object)()
                vouActs.Add(New Dictionary(Of String, Object) From {{"label", "Open Pending Voucher Files"}, {"url", "Admin/AM_PendingVoucherFiles.aspx"}})
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", "Pending Voucher Approvals"}, {"answer", "Pending: " & vouCnt},
                    {"url", ""}, {"linkText", ""}, {"type", "count"}, {"cardActions", FilterActions(vouActs)}
                })
            End If

            ' For the combined "digital bill vouching" view, add a 3rd card: the report.
            If Not onlyBill AndAlso Not onlyVou Then
                Dim repActs As New List(Of Object)()
                repActs.Add(New Dictionary(Of String, Object) From {{"label", "Open Voucher Upload Register"}, {"url", "Reports/RP_VoucherUploadRegister.aspx"}})
                repActs = FilterActions(repActs)
                If repActs.Count > 0 Then
                    results.Add(New Dictionary(Of String, Object) From {
                        {"title", "Voucher Upload Register"}, {"answer", "View the voucher upload register report."},
                        {"url", ""}, {"linkText", ""}, {"type", "count"}, {"cardActions", repActs}
                    })
                End If
            End If

            Return StockReply("Here you go:", results)
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the digital bill / voucher counts right now.", New List(Of Object)())
        End Try
    End Function

    ' Drop a leading "part no" / "part number" / "partno" / "part" / "no" / "number" label
    ' that the help "Try" stubs leave in front of the actual part number
    ' (e.g. "part no 004" -> "004"), so the lookup sees just the value.
    Private Function StripPartLabel(ByVal term As String) As String
        If String.IsNullOrEmpty(term) Then Return term
        Dim t As String = Regex.Replace(term.Trim(), "^(part\s*number|part\s*no|partno|part|number|no)\b[\s:#-]*", "", RegexOptions.IgnoreCase)
        Return t.Trim(New Char() {" "c, ":"c, "-"c, "#"c})
    End Function

    ' "inward of 001" / "last purchase of 001" -> every inward document (receipts + returns)
    ' for a part number, each with an Open link. Reuses the Item Ledger SP (the stock query).
    Private Function HandleInward(ByVal question As String) As Dictionary(Of String, Object)
        ' Remove a "part no" / "part number" label up front (the help "Try" stub inserts it),
        ' so its stray " no " doesn't trip the voucher-number exclusion below.
        question = Regex.Replace(question, "\bpart\s*(number|no)\b", " ", RegexOptions.IgnoreCase)
        Dim ql As String = " " & question.ToLower() & " "
        ' Trigger word: "inward" or "purchase".
        If Not (ql.Contains(" inward") OrElse ql.Contains(" purchase")) Then Return Nothing
        ' But NOT when it's a form/report/order/count/receipt-no request (launcher/other handlers),
        ' nor a customer-documents request (that is HandleCustomerDocs, keyed by customer).
        If ql.Contains(" report") OrElse ql.Contains(" register") OrElse ql.Contains(" statement") OrElse ql.Contains(" form") _
            OrElse ql.Contains(" order") OrElse ql.Contains(" pending") OrElse ql.Contains(" count") OrElse ql.Contains(" status") _
            OrElse ql.Contains(" receipt") OrElse ql.Contains(" no ") OrElse ql.Contains(" vono") OrElse ql.Contains(" vno") _
            OrElse ql.Contains(" voucher") OrElse ql.Contains(" bill") OrElse ql.Contains(" customer") _
            OrElse ql.Contains(" supplier") OrElse ql.Contains(" vendor") Then Return Nothing

        ' Extract the part-number term.
        Dim term As String = ""
        Dim oi As Integer = question.ToLower().LastIndexOf(" of ")
        If oi >= 0 Then
            term = question.Substring(oi + 4).Trim()
        Else
            Dim t As String = " " & question.ToLower() & " "
            For Each w As String In New String() {"last", "inward", "purchase", "history", "of", "part", "partno", "part number", "number", "for", "show", "me"}
                t = Regex.Replace(t, "\b" & Regex.Escape(w) & "\b", " ")
            Next
            term = Regex.Replace(t, "\s+", " ").Trim()
            ' Without "of", require a digit so "general inward" / "stock inward" don't hijack a form search.
            If Not Regex.IsMatch(term, "\d") Then Return Nothing
        End If
        term = term.Trim(New Char() {" "c, ":"c, "-"c, "#"c})
        term = StripPartLabel(term)
        If term.Length = 0 Then
            Return StockReply("Which part number? For example: ""last inward of 001"".", New List(Of Object)())
        End If

        Try
            ' Resolve the term to an item (same SP the stock picker uses).
            Dim pItem As String = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, term, 0)
            Dim dsItems As DataSet = dbac.fn_sp_DataSetTblNm("SP_ItemSearch", pItem, "ag")
            If dsItems Is Nothing OrElse dsItems.Tables("ag") Is Nothing OrElse dsItems.Tables("ag").Rows.Count = 0 Then
                Return StockReply("No item found matching """ & term & """. Type another part number.", New List(Of Object)())
            End If
            Dim itemRows As DataRowCollection = dsItems.Tables("ag").Rows
            ' Exact code match -> use it; else if several, show a pick-list.
            Dim chosen As DataRow = Nothing
            For Each ir As DataRow In itemRows
                Dim c As String = ir("PartNumber").ToString().Split(","c)(0).Trim()
                If c.Equals(term.Trim(), StringComparison.OrdinalIgnoreCase) Then chosen = ir : Exit For
            Next
            If chosen Is Nothing AndAlso itemRows.Count = 1 Then chosen = itemRows(0)
            If chosen Is Nothing Then
                Dim isugg As New List(Of Object)()
                Dim ni As Integer = 0
                For Each ir As DataRow In itemRows
                    If ni >= 50 Then Exit For
                    Dim idisp As String = CleanPartNo(ir("PartNumber").ToString())
                    Dim icode As String = ir("PartNumber").ToString().Split(","c)(0).Trim()
                    isugg.Add(New Dictionary(Of String, Object) From {{"label", idisp}, {"query", "last inward of " & icode}})
                    ni += 1
                Next
                Return BLReply("Found more than one item with this part number - pick one:", New List(Of Object)(), isugg, "", "", 5)
            End If

            Dim itemId As String = chosen("itemid").ToString()
            Dim itemCode As String = chosen("PartNumber").ToString().Split(","c)(0).Trim()
            Dim disp As String = CleanPartNo(chosen("PartNumber").ToString())

            ' Pull the item's ledger for the current FY, then keep only the inward rows.
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))
            Dim p As String = dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
            p &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "01-Apr-" & fy.ToString(), 1)
            p &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "31-Mar-" & (fy + 1).ToString(), 1)
            p &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, itemCode, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_00141_S_ItemLedgerNew", p, "IL")
            If ds Is Nothing OrElse ds.Tables("IL") Is Nothing Then
                Return StockReply("Couldn't fetch the inward history right now.", New List(Of Object)())
            End If

            ' Transaction code -> friendly label (receipts + returns = inward).
            Dim labels As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
                {"Pur.Inw", "Purchase Receipt"}, {"DC.Pur", "DC Purchase"}, {"Adh.In", "Ad-hoc Stock In"},
                {"In.SP", "Stock In (Stock Point)"}, {"In.Br", "Stock In (Branch)"}, {"FGRN", "Finished Goods Receipt"},
                {"Dlvy.Rtn", "Delivery Return"}, {"Sal.Rtn", "Sales Return"}, {"Sp.Rtn", "Spares Return"}, {"Prd.Rtn", "Production Return"}}

            ' Collect matching inward rows, newest first.
            Dim tbl As DataTable = ds.Tables("IL")
            Dim rowsList As New List(Of Object())()
            For Each r As DataRow In tbl.Rows
                If IsDBNull(r("Transaction")) Then Continue For
                Dim tcode As String = r("Transaction").ToString().Trim()
                If Not labels.ContainsKey(tcode) Then Continue For
                If tbl.Columns.Contains("ItemID") AndAlso Not IsDBNull(r("ItemID")) AndAlso r("ItemID").ToString() <> itemId Then Continue For
                Dim dt As Date = Date.MinValue
                If Not IsDBNull(r("Date")) Then Date.TryParse(r("Date").ToString(), dt)
                rowsList.Add(New Object() {dt, tcode, r})
            Next
            rowsList.Sort(Function(a, b) DirectCast(b(0), Date).CompareTo(DirectCast(a(0), Date)))

            If rowsList.Count = 0 Then
                Return StockReply("No inward documents for " & disp & " in FY " & fy & "-" & (fy + 1) & ".", New List(Of Object)())
            End If

            Dim results As New List(Of Object)()
            Dim shown As Integer = 0
            Dim seenTypes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each ro As Object() In rowsList
                Dim r As DataRow = DirectCast(ro(2), DataRow)
                Dim tcode As String = ro(1).ToString()
                ' One (latest) voucher per form type - rows are newest-first.
                If seenTypes.Contains(tcode) Then Continue For
                seenTypes.Add(tcode)
                ' List a form type ONLY if the user has rights to it.
                Dim mid As Integer = 0
                If r.Table.Columns.Contains("ModuleID") AndAlso Not IsDBNull(r("ModuleID")) Then Integer.TryParse(r("ModuleID").ToString(), mid)
                If mid > 0 AndAlso Not HasModuleRights(mid) Then Continue For

                Dim label As String = labels(tcode)
                Dim vno As String = If(IsDBNull(r("Reference")), "", r("Reference").ToString())
                Dim dt As Date = DirectCast(ro(0), Date)
                Dim party As String = If(r.Table.Columns.Contains("Particulars") AndAlso Not IsDBNull(r("Particulars")), r("Particulars").ToString(), "")
                Dim qty As String = If(r.Table.Columns.Contains("PlusQty") AndAlso Not IsDBNull(r("PlusQty")), r("PlusQty").ToString(), "")

                ' Open link = PageUrl (normalised) + TransactionID.
                Dim openUrl As String = ""
                Dim pageUrl As String = If(r.Table.Columns.Contains("PageUrl") AndAlso Not IsDBNull(r("PageUrl")), r("PageUrl").ToString().Trim(), "")
                Dim transId As String = If(r.Table.Columns.Contains("TransactionID") AndAlso Not IsDBNull(r("TransactionID")), r("TransactionID").ToString(), "")
                If pageUrl.Length > 0 AndAlso transId.Length > 0 AndAlso transId <> "0" Then
                    Do While pageUrl.StartsWith("../") : pageUrl = pageUrl.Substring(3) : Loop
                    Do While pageUrl.StartsWith("./") : pageUrl = pageUrl.Substring(2) : Loop
                    openUrl = pageUrl & transId
                    ' Open in view mode so the item grid populates. The header loads for any id,
                    ' but item rows load only when the form is in view/edit mode. FA_VFlag=1 sets
                    ' ctrlmode=1 and the form's session flag; every inward/outward form honours it.
                    openUrl &= If(openUrl.IndexOf("?"c) >= 0, "&", "?") & "FA_VFlag=1"
                End If

                Dim ans As String = label & " - No " & vno & " - " & dt.ToString("dd-MMM-yyyy")
                If party.Length > 0 Then ans &= " - " & party
                If qty.Length > 0 Then ans &= " - Qty " & qty

                results.Add(New Dictionary(Of String, Object) From {
                    {"title", label & " No. " & vno},
                    {"answer", ans},
                    {"url", openUrl},
                    {"linkText", If(openUrl = "", "", "Open")},
                    {"type", "count"}
                })
                shown += 1
            Next

            If results.Count = 0 Then
                Return StockReply("You don't have rights to view the inward documents for " & disp & ".", New List(Of Object)())
            End If
            Dim reply As String = "Latest inward document per type for " & disp & " (" & shown & "):"
            Return StockReply(reply, results, "Enter another part number, or type Exit to leave.")
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the inward history right now.", New List(Of Object)())
        End Try
    End Function

    ' "last outward of 001" / "last sales of 001" -> latest outward (goods-out) document per
    ' form type for a part: Invoice, Sales Delivery (DC), Ad-hoc Out, Stock Out (SP/Branch),
    ' Purchase Return, DC Purchase Return, Spares/Production Issue, Item Consumption, Stock (-).
    ' Mirrors HandleInward. One latest voucher per type, rights-gated per form.
    Private Function HandleOutward(ByVal question As String) As Dictionary(Of String, Object)
        ' Remove a "part no" / "part number" label up front (the help "Try" stub inserts it),
        ' so its stray " no " doesn't trip the voucher-number exclusion below.
        question = Regex.Replace(question, "\bpart\s*(number|no)\b", " ", RegexOptions.IgnoreCase)
        Dim ql As String = " " & question.ToLower() & " "
        ' Trigger word: "outward" or "sales".
        If Not (ql.Contains(" outward") OrElse ql.Contains(" sales")) Then Return Nothing
        ' But NOT when it's a form/report/order/count/status request (launcher/other handlers),
        ' nor a customer-documents request (that is HandleCustomerDocs, keyed by customer).
        If ql.Contains(" report") OrElse ql.Contains(" register") OrElse ql.Contains(" statement") OrElse ql.Contains(" form") _
            OrElse ql.Contains(" order") OrElse ql.Contains(" pending") OrElse ql.Contains(" count") OrElse ql.Contains(" status") _
            OrElse ql.Contains(" receipt") OrElse ql.Contains(" no ") OrElse ql.Contains(" vono") OrElse ql.Contains(" vno") _
            OrElse ql.Contains(" voucher") OrElse ql.Contains(" bill") OrElse ql.Contains(" customer") _
            OrElse ql.Contains(" supplier") OrElse ql.Contains(" vendor") Then Return Nothing

        ' Extract the part-number term.
        Dim term As String = ""
        Dim oi As Integer = question.ToLower().LastIndexOf(" of ")
        If oi >= 0 Then
            term = question.Substring(oi + 4).Trim()
        Else
            Dim t As String = " " & question.ToLower() & " "
            For Each w As String In New String() {"last", "outward", "sales", "sale", "history", "of", "part", "partno", "part number", "number", "for", "show", "me"}
                t = Regex.Replace(t, "\b" & Regex.Escape(w) & "\b", " ")
            Next
            term = Regex.Replace(t, "\s+", " ").Trim()
            ' Without "of", require a digit so "sales order" / "stock outward" don't hijack a form search.
            If Not Regex.IsMatch(term, "\d") Then Return Nothing
        End If
        term = term.Trim(New Char() {" "c, ":"c, "-"c, "#"c})
        term = StripPartLabel(term)
        If term.Length = 0 Then
            Return StockReply("Which part number? For example: ""last outward of 001"".", New List(Of Object)())
        End If

        Try
            ' Resolve the term to an item (same SP the stock picker uses).
            Dim pItem As String = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, term, 0)
            Dim dsItems As DataSet = dbac.fn_sp_DataSetTblNm("SP_ItemSearch", pItem, "ag")
            If dsItems Is Nothing OrElse dsItems.Tables("ag") Is Nothing OrElse dsItems.Tables("ag").Rows.Count = 0 Then
                Return StockReply("No item found matching """ & term & """. Type another part number.", New List(Of Object)())
            End If
            Dim itemRows As DataRowCollection = dsItems.Tables("ag").Rows
            ' Exact code match -> use it; else if several, show a pick-list.
            Dim chosen As DataRow = Nothing
            For Each ir As DataRow In itemRows
                Dim c As String = ir("PartNumber").ToString().Split(","c)(0).Trim()
                If c.Equals(term.Trim(), StringComparison.OrdinalIgnoreCase) Then chosen = ir : Exit For
            Next
            If chosen Is Nothing AndAlso itemRows.Count = 1 Then chosen = itemRows(0)
            If chosen Is Nothing Then
                Dim isugg As New List(Of Object)()
                Dim ni As Integer = 0
                For Each ir As DataRow In itemRows
                    If ni >= 50 Then Exit For
                    Dim idisp As String = CleanPartNo(ir("PartNumber").ToString())
                    Dim icode As String = ir("PartNumber").ToString().Split(","c)(0).Trim()
                    isugg.Add(New Dictionary(Of String, Object) From {{"label", idisp}, {"query", "last outward of " & icode}})
                    ni += 1
                Next
                Return BLReply("Found more than one item with this part number - pick one:", New List(Of Object)(), isugg, "", "", 5)
            End If

            Dim itemId As String = chosen("itemid").ToString()
            Dim itemCode As String = chosen("PartNumber").ToString().Split(","c)(0).Trim()
            Dim disp As String = CleanPartNo(chosen("PartNumber").ToString())

            ' Pull the item's ledger for the current FY, then keep only the outward rows.
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))
            Dim p As String = dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
            p &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "01-Apr-" & fy.ToString(), 1)
            p &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "31-Mar-" & (fy + 1).ToString(), 1)
            p &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, itemCode, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_00141_S_ItemLedgerNew", p, "IL")
            If ds Is Nothing OrElse ds.Tables("IL") Is Nothing Then
                Return StockReply("Couldn't fetch the outward history right now.", New List(Of Object)())
            End If

            ' Transaction code -> friendly label (dispatches + issues + returns-to-supplier = outward).
            Dim labels As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
                {"Sale", "Sales Invoice"}, {"Sal.DC", "Sales Delivery (DC)"}, {"Adh.Out", "Ad-hoc Stock Out"},
                {"Out.SP", "Stock Out (Stock Point)"}, {"Out.Br", "Stock Out (Branch)"},
                {"Pur.Rtn", "Purchase Return"}, {"DCP.Rtn", "DC Purchase Return"},
                {"Sp.Iss", "Spares Issue"}, {"Prd.Iss", "Production Issue"},
                {"Itm.Con", "Item Consumption"}, {"Stk (-)", "Stock Modification (Out)"}}

            ' Collect matching outward rows, newest first.
            Dim tbl As DataTable = ds.Tables("IL")
            Dim rowsList As New List(Of Object())()
            For Each r As DataRow In tbl.Rows
                If IsDBNull(r("Transaction")) Then Continue For
                Dim tcode As String = r("Transaction").ToString().Trim()
                If Not labels.ContainsKey(tcode) Then Continue For
                If tbl.Columns.Contains("ItemID") AndAlso Not IsDBNull(r("ItemID")) AndAlso r("ItemID").ToString() <> itemId Then Continue For
                Dim dt As Date = Date.MinValue
                If Not IsDBNull(r("Date")) Then Date.TryParse(r("Date").ToString(), dt)
                rowsList.Add(New Object() {dt, tcode, r})
            Next
            rowsList.Sort(Function(a, b) DirectCast(b(0), Date).CompareTo(DirectCast(a(0), Date)))

            If rowsList.Count = 0 Then
                Return StockReply("No outward documents for " & disp & " in FY " & fy & "-" & (fy + 1) & ".", New List(Of Object)())
            End If

            Dim results As New List(Of Object)()
            Dim shown As Integer = 0
            Dim seenTypes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each ro As Object() In rowsList
                Dim r As DataRow = DirectCast(ro(2), DataRow)
                Dim tcode As String = ro(1).ToString()
                ' One (latest) voucher per form type - rows are newest-first.
                If seenTypes.Contains(tcode) Then Continue For
                seenTypes.Add(tcode)
                ' List a form type ONLY if the user has rights to it.
                Dim mid As Integer = 0
                If r.Table.Columns.Contains("ModuleID") AndAlso Not IsDBNull(r("ModuleID")) Then Integer.TryParse(r("ModuleID").ToString(), mid)
                If mid > 0 AndAlso Not HasModuleRights(mid) Then Continue For

                Dim label As String = labels(tcode)
                Dim vno As String = If(IsDBNull(r("Reference")), "", r("Reference").ToString())
                Dim dt As Date = DirectCast(ro(0), Date)
                Dim party As String = If(r.Table.Columns.Contains("Particulars") AndAlso Not IsDBNull(r("Particulars")), r("Particulars").ToString(), "")
                Dim qty As String = If(r.Table.Columns.Contains("MinusQty") AndAlso Not IsDBNull(r("MinusQty")), r("MinusQty").ToString(), "")

                ' Open link = PageUrl (normalised) + TransactionID.
                Dim openUrl As String = ""
                Dim pageUrl As String = If(r.Table.Columns.Contains("PageUrl") AndAlso Not IsDBNull(r("PageUrl")), r("PageUrl").ToString().Trim(), "")
                Dim transId As String = If(r.Table.Columns.Contains("TransactionID") AndAlso Not IsDBNull(r("TransactionID")), r("TransactionID").ToString(), "")
                If pageUrl.Length > 0 AndAlso transId.Length > 0 AndAlso transId <> "0" Then
                    Do While pageUrl.StartsWith("../") : pageUrl = pageUrl.Substring(3) : Loop
                    Do While pageUrl.StartsWith("./") : pageUrl = pageUrl.Substring(2) : Loop
                    openUrl = pageUrl & transId
                    ' Open in view mode so the item grid populates. The header loads for any id,
                    ' but item rows load only when the form is in view/edit mode. FA_VFlag=1 sets
                    ' ctrlmode=1 and the form's session flag; every inward/outward form honours it.
                    openUrl &= If(openUrl.IndexOf("?"c) >= 0, "&", "?") & "FA_VFlag=1"
                End If

                Dim ans As String = label & " - No " & vno & " - " & dt.ToString("dd-MMM-yyyy")
                If party.Length > 0 Then ans &= " - " & party
                If qty.Length > 0 Then ans &= " - Qty " & qty

                results.Add(New Dictionary(Of String, Object) From {
                    {"title", label & " No. " & vno},
                    {"answer", ans},
                    {"url", openUrl},
                    {"linkText", If(openUrl = "", "", "Open")},
                    {"type", "count"}
                })
                shown += 1
            Next

            If results.Count = 0 Then
                Return StockReply("You don't have rights to view the outward documents for " & disp & ".", New List(Of Object)())
            End If
            Dim reply As String = "Latest outward document per type for " & disp & " (" & shown & "):"
            Return StockReply(reply, results, "Enter another part number, or type Exit to leave.")
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the outward history right now.", New List(Of Object)())
        End Try
    End Function

    ' "last vno of customer <name>" -> the latest Sales Order / Quotation / Invoice /
    ' Proforma Invoice for that customer (current FY), each with an Open link (view mode).
    ' Name a type ("last invoice of customer X") to limit it; otherwise all four are shown.
    ' One latest voucher per type, rights-gated per form.
    Private Function HandleCustomerDocs(ByVal question As String) As Dictionary(Of String, Object)
        Dim ql As String = " " & question.ToLower() & " "
        ' Trigger: must mention a customer AND ask for last voucher(s)/documents.
        If Not ql.Contains(" customer") Then Return Nothing
        Dim wantsDoc As Boolean = ql.Contains(" last") OrElse ql.Contains(" vno") OrElse ql.Contains(" voucher") _
            OrElse ql.Contains(" latest") OrElse ql.Contains(" recent") OrElse ql.Contains(" sales order") _
            OrElse ql.Contains(" quotation") OrElse ql.Contains(" quote") OrElse ql.Contains(" invoice") _
            OrElse ql.Contains(" proforma") OrElse ql.Contains(" order")
        If Not wantsDoc Then Return Nothing    ' "new customer"/"customer master" etc. fall through

        ' Which document types? (invoice vs proforma are disambiguated by scrubbing "proforma invoice".)
        Dim scrub As String = ql.Replace(" proforma invoice", " ").Replace(" proforma", " ")
        Dim wantSO As Boolean = ql.Contains(" sales order") OrElse ql.Contains(" salesorder") OrElse ql.Contains(" order")
        Dim wantQ As Boolean = ql.Contains(" quotation") OrElse ql.Contains(" quote")
        Dim wantPro As Boolean = ql.Contains(" proforma")
        Dim wantInv As Boolean = scrub.Contains(" invoice")
        If Not (wantSO OrElse wantQ OrElse wantPro OrElse wantInv) Then
            wantSO = True : wantQ = True : wantInv = True : wantPro = True   ' generic "last vno of customer X"
        End If

        ' Extract the customer term: everything after "customer", cut at a type/connector marker.
        Dim term As String = ""
        Dim lc As String = question.ToLower()
        Dim ci As Integer = lc.IndexOf("customer")
        If ci >= 0 Then term = question.Substring(ci + 8)
        term = Regex.Replace(term, "^(?i)(\s*(name|of|for|is|:)\s+)+", "").Trim()
        Dim tl As String = term.ToLower()
        Dim cut As Integer = -1
        For Each m As String In New String() {" in ", " sales order", " salesorder", " quotation", " quote", " proforma", " invoice", " order", " vno", " voucher", " last", ","}
            Dim p As Integer = tl.IndexOf(m)
            If p >= 0 AndAlso (cut < 0 OrElse p < cut) Then cut = p
        Next
        If cut >= 0 Then term = term.Substring(0, cut)
        term = term.Trim(New Char() {" "c, ":"c, "-"c, "#"c, "."c, ","c})
        If term.Length = 0 Then
            Return StockReply("Which customer? For example: ""last vno of customer Priya"".", New List(Of Object)())
        End If

        Try
            ' Resolve the customer name (prefix search, same SP the customer picker uses).
            Dim pCust As String = dbac.fn_concat("Custsearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, term, 0)
            Dim dsC As DataSet = dbac.fn_sp_DataSetTblNm("sp_0000010_CustomerSearch", pCust, "C")
            If dsC Is Nothing OrElse dsC.Tables("C") Is Nothing OrElse dsC.Tables("C").Rows.Count = 0 Then
                Return StockReply("No customer found matching """ & term & """. Type another name.", New List(Of Object)())
            End If
            Dim custRows As DataRowCollection = dsC.Tables("C").Rows
            ' Exact-name match -> use it; else single row -> use; else show a pick-list.
            Dim chosen As DataRow = Nothing
            For Each cr As DataRow In custRows
                If cr("Name").ToString().Trim().Equals(term, StringComparison.OrdinalIgnoreCase) Then chosen = cr : Exit For
            Next
            If chosen Is Nothing AndAlso custRows.Count = 1 Then chosen = custRows(0)
            If chosen Is Nothing Then
                Dim csugg As New List(Of Object)()
                Dim nc As Integer = 0
                For Each cr As DataRow In custRows
                    If nc >= 50 Then Exit For
                    Dim cnm As String = cr("Name").ToString().Trim()
                    csugg.Add(New Dictionary(Of String, Object) From {{"label", cnm}, {"query", "last vno of customer " & cnm}})
                    nc += 1
                Next
                Return BLReply("Found more than one customer with this name - pick one:", New List(Of Object)(), csugg, "", "", 5)
            End If

            Dim custId As String = chosen("CustomerId").ToString()
            Dim custName As String = chosen("Name").ToString().Trim()
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))

            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
            p &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, custId, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_ChatCustomerDocs", p, "D")
            If ds Is Nothing OrElse ds.Tables("D") Is Nothing Then
                Return StockReply("Couldn't fetch the customer's documents right now.", New List(Of Object)())
            End If

            ' DocType -> {label, form page}. Open in view mode so the item grid loads.
            Dim meta As New Dictionary(Of String, String())(StringComparer.OrdinalIgnoreCase) From {
                {"SALESORDER", New String() {"Sales Order", "Sales/TN_Sales_Order.aspx"}},
                {"QUOTATION", New String() {"Quotation", "Sales/TN_Quotation.aspx"}},
                {"INVOICE", New String() {"Sales Invoice", "Sales/TN_InvoiceV1.aspx"}},
                {"PROFORMA", New String() {"Proforma Invoice", "Sales/TN_Proforma_Invoice.aspx"}}}
            Dim wanted As New Dictionary(Of String, Boolean)(StringComparer.OrdinalIgnoreCase) From {
                {"SALESORDER", wantSO}, {"QUOTATION", wantQ}, {"INVOICE", wantInv}, {"PROFORMA", wantPro}}

            ' Index the returned rows by DocType.
            Dim byType As New Dictionary(Of String, DataRow)(StringComparer.OrdinalIgnoreCase)
            For Each r As DataRow In ds.Tables("D").Rows
                If IsDBNull(r("DocType")) Then Continue For
                byType(r("DocType").ToString().Trim()) = r
            Next

            Dim results As New List(Of Object)()
            Dim missing As New List(Of String)()
            Dim noRights As Boolean = False
            For Each dtp As String In New String() {"SALESORDER", "QUOTATION", "INVOICE", "PROFORMA"}
                If Not wanted(dtp) Then Continue For
                Dim lbl As String = meta(dtp)(0)
                If Not byType.ContainsKey(dtp) Then
                    missing.Add(lbl)
                    Continue For
                End If
                Dim r As DataRow = byType(dtp)
                Dim mid As Integer = 0
                If Not IsDBNull(r("ModuleID")) Then Integer.TryParse(r("ModuleID").ToString(), mid)
                If mid > 0 AndAlso Not HasModuleRights(mid) Then
                    noRights = True
                    Continue For
                End If
                Dim vno As String = If(IsDBNull(r("VoucherNo")), "", r("VoucherNo").ToString())
                Dim vid As String = If(IsDBNull(r("VoucherID")), "", r("VoucherID").ToString())
                Dim dt As Date = Date.MinValue
                If Not IsDBNull(r("DocDate")) Then Date.TryParse(r("DocDate").ToString(), dt)
                Dim openUrl As String = meta(dtp)(1) & "?id=" & vid & "&FA_VFlag=1"
                Dim ans As String = lbl & " - No " & vno & " - " & dt.ToString("dd-MMM-yyyy")
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", lbl & " No. " & vno},
                    {"answer", ans},
                    {"url", openUrl},
                    {"linkText", "Open"},
                    {"type", "count"}
                })
            Next

            If results.Count = 0 Then
                If noRights Then
                    Return StockReply("You don't have rights to view these documents for " & custName & ".", New List(Of Object)())
                End If
                Return StockReply("No Sales Order / Quotation / Invoice / Proforma Invoice for " & custName & " in FY " & fy & "-" & (fy + 1) & ".", New List(Of Object)())
            End If

            Dim reply As String = "Latest document per type for " & custName & " (" & results.Count & "):"
            If missing.Count > 0 Then reply &= " No " & String.Join(", ", missing.ToArray()) & " this year."
            Return StockReply(reply, results, "Enter another customer name, or type Exit to leave.")
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the customer's documents right now.", New List(Of Object)())
        End Try
    End Function

    ' "last vno of supplier <name>" -> the latest Purchase Order / Purchase Receipt for that
    ' supplier (current FY), each with an Open link (view mode). Name a type to limit it;
    ' otherwise both are shown. One latest voucher per type, rights-gated per form.
    Private Function HandleSupplierDocs(ByVal question As String) As Dictionary(Of String, Object)
        Dim ql As String = " " & question.ToLower() & " "
        ' Trigger: must mention a supplier/vendor AND ask for last voucher(s)/documents.
        If Not (ql.Contains(" supplier") OrElse ql.Contains(" vendor")) Then Return Nothing
        Dim wantsDoc As Boolean = ql.Contains(" last") OrElse ql.Contains(" vno") OrElse ql.Contains(" voucher") _
            OrElse ql.Contains(" latest") OrElse ql.Contains(" recent") OrElse ql.Contains(" purchase order") _
            OrElse ql.Contains(" purchase receipt") OrElse ql.Contains(" purchase") OrElse ql.Contains(" receipt") _
            OrElse ql.Contains(" order") OrElse ql.Contains(" grn") OrElse ql.Contains(" po ")
        If Not wantsDoc Then Return Nothing    ' "new supplier"/"supplier master" etc. fall through

        ' Which document types?
        Dim wantPO As Boolean = ql.Contains(" purchase order") OrElse ql.Contains(" po ") OrElse ql.Contains(" order")
        Dim wantPR As Boolean = ql.Contains(" purchase receipt") OrElse ql.Contains(" receipt") OrElse ql.Contains(" grn")
        If Not (wantPO OrElse wantPR) Then
            wantPO = True : wantPR = True   ' generic "last vno of supplier X"
        End If

        ' Extract the supplier term: everything after "supplier"/"vendor", cut at a type/connector marker.
        Dim lc As String = question.ToLower()
        Dim kw As String = "supplier"
        Dim ci As Integer = lc.IndexOf("supplier")
        If ci < 0 Then
            ci = lc.IndexOf("vendor") : kw = "vendor"
        End If
        Dim term As String = ""
        If ci >= 0 Then term = question.Substring(ci + kw.Length)
        term = Regex.Replace(term, "^(?i)(\s*(name|of|for|is|:)\s+)+", "").Trim()
        Dim tl As String = term.ToLower()
        Dim cut As Integer = -1
        For Each m As String In New String() {" in ", " purchase order", " purchase receipt", " purchase", " order", " receipt", " grn", " vno", " voucher", " last", ","}
            Dim pp As Integer = tl.IndexOf(m)
            If pp >= 0 AndAlso (cut < 0 OrElse pp < cut) Then cut = pp
        Next
        If cut >= 0 Then term = term.Substring(0, cut)
        term = term.Trim(New Char() {" "c, ":"c, "-"c, "#"c, "."c, ","c})
        If term.Length = 0 Then
            Return StockReply("Which supplier? For example: ""last vno of supplier A1"".", New List(Of Object)())
        End If

        Try
            ' Resolve the supplier name (prefix search, same SP the supplier picker uses).
            Dim pSup As String = dbac.fn_concat("suppsearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, term, 0)
            Dim dsS As DataSet = dbac.fn_sp_DataSetTblNm("sp_0000010_SupplierSearch", pSup, "S")
            If dsS Is Nothing OrElse dsS.Tables("S") Is Nothing OrElse dsS.Tables("S").Rows.Count = 0 Then
                Return StockReply("No supplier found matching """ & term & """. Type another name.", New List(Of Object)())
            End If
            Dim supRows As DataRowCollection = dsS.Tables("S").Rows
            ' Exact-name match -> use it; else single row -> use; else show a pick-list.
            Dim chosen As DataRow = Nothing
            For Each sr As DataRow In supRows
                If sr("Name").ToString().Trim().Equals(term, StringComparison.OrdinalIgnoreCase) Then chosen = sr : Exit For
            Next
            If chosen Is Nothing AndAlso supRows.Count = 1 Then chosen = supRows(0)
            If chosen Is Nothing Then
                Dim ssugg As New List(Of Object)()
                Dim ns As Integer = 0
                For Each sr As DataRow In supRows
                    If ns >= 50 Then Exit For
                    Dim snm As String = sr("Name").ToString().Trim()
                    ssugg.Add(New Dictionary(Of String, Object) From {{"label", snm}, {"query", "last vno of supplier " & snm}})
                    ns += 1
                Next
                Return BLReply("Found more than one supplier with this name - pick one:", New List(Of Object)(), ssugg, "", "", 5)
            End If

            Dim supId As String = chosen("SupplierId").ToString()
            Dim supName As String = chosen("Name").ToString().Trim()
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))

            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
            p &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, supId, 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_ChatSupplierDocs", p, "D")
            If ds Is Nothing OrElse ds.Tables("D") Is Nothing Then
                Return StockReply("Couldn't fetch the supplier's documents right now.", New List(Of Object)())
            End If

            ' DocType -> {label, form page}. Open in view mode so the item grid loads.
            Dim meta As New Dictionary(Of String, String())(StringComparer.OrdinalIgnoreCase) From {
                {"PURCHASEORDER", New String() {"Purchase Order", "Purchase/TN_Purchase_Order.aspx"}},
                {"PURRECEIPT", New String() {"Purchase Receipt", "Purchase/TN_Purchase_Receipt.aspx"}}}
            Dim wanted As New Dictionary(Of String, Boolean)(StringComparer.OrdinalIgnoreCase) From {
                {"PURCHASEORDER", wantPO}, {"PURRECEIPT", wantPR}}

            Dim byType As New Dictionary(Of String, DataRow)(StringComparer.OrdinalIgnoreCase)
            For Each r As DataRow In ds.Tables("D").Rows
                If IsDBNull(r("DocType")) Then Continue For
                byType(r("DocType").ToString().Trim()) = r
            Next

            Dim results As New List(Of Object)()
            Dim missing As New List(Of String)()
            Dim noRights As Boolean = False
            For Each dtp As String In New String() {"PURCHASEORDER", "PURRECEIPT"}
                If Not wanted(dtp) Then Continue For
                Dim lbl As String = meta(dtp)(0)
                If Not byType.ContainsKey(dtp) Then
                    missing.Add(lbl)
                    Continue For
                End If
                Dim r As DataRow = byType(dtp)
                Dim mid As Integer = 0
                If Not IsDBNull(r("ModuleID")) Then Integer.TryParse(r("ModuleID").ToString(), mid)
                If mid > 0 AndAlso Not HasModuleRights(mid) Then
                    noRights = True
                    Continue For
                End If
                Dim vno As String = If(IsDBNull(r("VoucherNo")), "", r("VoucherNo").ToString())
                Dim vid As String = If(IsDBNull(r("VoucherID")), "", r("VoucherID").ToString())
                Dim dt As Date = Date.MinValue
                If Not IsDBNull(r("DocDate")) Then Date.TryParse(r("DocDate").ToString(), dt)
                Dim openUrl As String = meta(dtp)(1) & "?id=" & vid & "&FA_VFlag=1"
                Dim ans As String = lbl & " - No " & vno & " - " & dt.ToString("dd-MMM-yyyy")
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", lbl & " No. " & vno},
                    {"answer", ans},
                    {"url", openUrl},
                    {"linkText", "Open"},
                    {"type", "count"}
                })
            Next

            If results.Count = 0 Then
                If noRights Then
                    Return StockReply("You don't have rights to view these documents for " & supName & ".", New List(Of Object)())
                End If
                Return StockReply("No Purchase Order / Purchase Receipt for " & supName & " in FY " & fy & "-" & (fy + 1) & ".", New List(Of Object)())
            End If

            Dim reply As String = "Latest document per type for " & supName & " (" & results.Count & "):"
            If missing.Count > 0 Then reply &= " No " & String.Join(", ", missing.ToArray()) & " this year."
            Return StockReply(reply, results, "Enter another supplier name, or type Exit to leave.")
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the supplier's documents right now.", New List(Of Object)())
        End Try
    End Function

    ' "vouchers without image attached" / "sales orders with no image" / "purchase receipts
    ' missing attachment" -> open the form's own search LIST page (Search2005.aspx) pre-filtered
    ' to "Image Attached = No" for the current FY. Does NOT list the vnos in chat - it redirects
    ' to the list page (the filter is applied via Session("sessionquery"), which that page reads).
    ' Name a form to open its list directly; otherwise a per-form count summary with a link each.
    Private Function HandleMissingImage(ByVal question As String) As Dictionary(Of String, Object)
        Dim ql As String = " " & question.ToLower() & " "
        ' Needs an "image/attachment" word AND a "missing/without/no" word.
        Dim hasImgWord As Boolean = ql.Contains(" image") OrElse ql.Contains(" attachment") OrElse ql.Contains(" attach") _
            OrElse ql.Contains(" scan") OrElse ql.Contains(" photo")
        Dim hasNeg As Boolean = ql.Contains(" no ") OrElse ql.Contains(" not ") OrElse ql.Contains(" without") _
            OrElse ql.Contains(" missing") OrElse ql.Contains(" unattached") OrElse ql.Contains(" pending") OrElse ql.Contains(" no-")
        If Not (hasImgWord AndAlso hasNeg) Then Return Nothing

        ' Which form(s)?
        Dim wantV As Boolean = ql.Contains(" voucher")
        Dim wantSO As Boolean = ql.Contains(" sales order") OrElse ql.Contains(" salesorder") OrElse ql.Contains(" so ") OrElse ql.Contains(" order")
        Dim wantPR As Boolean = ql.Contains(" purchase receipt") OrElse ql.Contains(" receipt") OrElse ql.Contains(" grn")
        If Not (wantV OrElse wantSO OrElse wantPR) Then
            wantV = True : wantSO = True : wantPR = True
        End If

        ' DocType -> {label, search tgnm, drill-in query}.
        Dim meta As New Dictionary(Of String, String())(StringComparer.OrdinalIgnoreCase) From {
            {"VOUCHER", New String() {"Voucher", "sr_Voucher", "voucher without image"}},
            {"SALESORDER", New String() {"Sales Order", "sr_SalesOrder", "sales order without image"}},
            {"PURRECEIPT", New String() {"Purchase Receipt", "sr_PurReceipt", "purchase receipt without image"}}}
        Dim wanted As New List(Of String)()
        If wantV Then wanted.Add("VOUCHER")
        If wantSO Then wanted.Add("SALESORDER")
        If wantPR Then wanted.Add("PURRECEIPT")

        Try
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))
            Dim moduleOf As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
                {"VOUCHER", 150}, {"SALESORDER", 130}, {"PURRECEIPT", 127}}

            ' --- Single form requested: redirect to its search list, filtered to "no image". ---
            If wanted.Count = 1 Then
                Dim dtp As String = wanted(0)
                If Not HasModuleRights(moduleOf(dtp)) Then Return RightsDenied()
                Dim total As Integer = MissingImageCount(dtp, fy)
                If total = 0 Then
                    Return StockReply("Good news - every " & meta(dtp)(0) & " this year has an image attached.", New List(Of Object)())
                End If
                ' The search list reads Session("sessionquery") as its WHERE clause (we share the
                ' browser session). Set it so the list opens showing only the unattached vnos.
                HttpContext.Current.Session("sessionquery") = MissingImageWhere(dtp, fy)
                ' chatImgNo=1 tells the search page to also show its "Attached = No" dropdown as
                ' selected (cosmetic; the data is already filtered by sessionquery above).
                Dim listUrl As String = "Search/Search2005.aspx?tgnm=" & meta(dtp)(1) & "&chatImgNo=1"
                Dim results As New List(Of Object)()
                results.Add(New Dictionary(Of String, Object) From {
                    {"title", meta(dtp)(0) & " - no image attached"},
                    {"answer", total & " " & meta(dtp)(0) & " record(s) have no image attached this year. Open the filtered list:"},
                    {"url", listUrl}, {"linkText", "Open the list"}, {"type", "count"}})
                Return StockReply("Here you go:", results)
            End If

            ' --- Multiple forms: a per-form count summary + a link each to its filtered list. ---
            Dim summary As New List(Of Object)()
            Dim chips As New List(Of Object)()
            For Each dtp As String In wanted
                If Not HasModuleRights(moduleOf(dtp)) Then Continue For
                Dim total As Integer = MissingImageCount(dtp, fy)
                summary.Add(New Dictionary(Of String, Object) From {
                    {"title", meta(dtp)(0)},
                    {"answer", meta(dtp)(0) & ": " & total & " with no image attached"},
                    {"url", ""}, {"linkText", ""}, {"type", "count"}})
                chips.Add(New Dictionary(Of String, Object) From {{"label", "open " & meta(dtp)(0) & " list"}, {"query", meta(dtp)(2)}})
            Next
            If summary.Count = 0 Then Return RightsDenied()
            Return BLReply("Documents with no image attached this year - pick one to open its filtered list page:", summary, chips, "", "", 6)
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't check attachments right now.", New List(Of Object)())
        End Try
    End Function

    ' Count of current-FY records with no image attached for one doc type (session branch).
    Private Function MissingImageCount(ByVal docType As String, ByVal fy As Integer) As Integer
        Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
        p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
        p &= dbac.fn_concat("DocType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, docType, 1)
        p &= dbac.fn_concat("Top", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
        Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_ChatMissingImageDocs", p, "D")
        If ds Is Nothing OrElse ds.Tables("D") Is Nothing OrElse ds.Tables("D").Rows.Count = 0 Then Return 0
        If IsDBNull(ds.Tables("D").Rows(0)("TotalCount")) Then Return 0
        Dim c As Integer = 0
        Integer.TryParse(ds.Tables("D").Rows(0)("TotalCount").ToString(), c)
        Return c
    End Function

    ' The WHERE fragment the search list (Search2005.aspx) appends - current-FY, session branch,
    ' and no image attached. Aliases (tfv / tmSO / tmPR) match each sr_* base query; same shape
    ' the forms themselves set for Session("sessionquery").
    Private Function MissingImageWhere(ByVal docType As String, ByVal fy As Integer) As String
        Dim b As String = HttpContext.Current.Session("branchid").ToString()
        Select Case docType
            Case "VOUCHER"
                Return " tfv.FA_BranchID=" & b & " AND tfv.Year=" & fy & _
                       " AND ISNULL(tfv.ImageNotRequired,0)<>1" & _
                       " AND NOT EXISTS (SELECT 1 FROM tmImageUploadManager imgx WHERE imgx.TransRefID=tfv.FA_VoucherID AND imgx.TransModID=150)"
            Case "SALESORDER"
                Return " tmSO.branchid=" & b & " AND tmSO.Year=" & fy & _
                       " AND NOT EXISTS (SELECT 1 FROM tmImageUploadManager imgx WHERE imgx.TransRefID=tmSO.SaleOrderID AND imgx.TransModID=130)"
            Case Else   ' PURRECEIPT
                Return " tmPR.branchid=" & b & " AND tmPR.year=" & fy & _
                       " AND NOT EXISTS (SELECT 1 FROM tmImageUploadManager imgx WHERE imgx.TransRefID=tmPR.PurchaseReceiptID AND imgx.TransModID=127)"
        End Select
    End Function

    ' "pending sales/purchase orders" or "po status" / "so status" -> open order count.
    Private Function HandlePendingOrders(ByVal question As String) As Dictionary(Of String, Object)
        ' Trigger words come from ZMODULES (intent pendingpo / pendingso).
        Dim isPO As Boolean = MatchesIntent(question, "pendingpo")
        Dim isSO As Boolean = MatchesIntent(question, "pendingso")
        If Not (isPO OrElse isSO) Then Return Nothing
        Dim pendPage As String = If(isPO, "RP_PurchaseOrderStatus_Devexp.aspx", "RP_SalesOrderSatusDevExpress.aspx")
        If Not HasRightsForPage(pendPage) Then Return RightsDenied()

        Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))
        Dim fromDate As String = "01-Apr-" & fy.ToString()
        Dim toDate As String = "31-Mar-" & (fy + 1).ToString()

        Try
            Dim sp As String, tblName As String, idCol As String, label As String
            Dim reportUrl As String = ""
            Dim p As String
            If isPO Then
                ' Reuse the working DevExpress PO Status report SP (RP_00173_..._Devexp):
                ' one row per PO, NVARCHAR(MAX) internally (no truncation like the Crystal SP).
                label = "Purchase Order" : sp = "RP_00173_S_PurchaseOrderStatus_Devexp" : tblName = "PurchaseOrderStatus" : idCol = "PurchaseOrderID"
                reportUrl = "Reports/RP_PurchaseOrderStatus_Devexp.aspx?ChatPoStatus=0&ChatBalQty=1"
                p = dbac.fn_concat("PONoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                p &= dbac.fn_concat("PONoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                p &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                p &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                p &= dbac.fn_concat("Supplier", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                p &= dbac.fn_concat("DueFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                p &= dbac.fn_concat("DueTo", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                p &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                p &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
                p &= dbac.fn_concat("PoStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "0", 1)     ' 0 = Open (pending)
                p &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "1", 0)       ' 1 = balance > 0
            Else
                label = "Sales Order" : sp = "RP_00174_S_SalesOrderStatus" : tblName = "SalesOrderStatus" : idCol = "SaleOrderID"
                reportUrl = "Reports/RP_SalesOrderStatus.aspx?ChatStatus=1&ChatBalQty=1"
                p = dbac.fn_concat("SONoFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                p &= dbac.fn_concat("SONoTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                p &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, fromDate, 1)
                p &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, toDate, 1)
                p &= dbac.fn_concat("Customer", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                p &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                p &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                p &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "1", 1)   ' 1 = Open
                p &= dbac.fn_concat("BalQty", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "1", 1)   ' 1 = balance > 0
                p &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                p &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 0)
            End If

            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm(sp, p, tblName)
            If ds Is Nothing OrElse ds.Tables(tblName) Is Nothing Then
                Return StockReply("Couldn't get pending " & label & "s right now.", New List(Of Object)())
            End If
            Dim tbl As DataTable = ds.Tables(tblName)
            Dim ids As New HashSet(Of String)()
            Dim hasId As Boolean = tbl.Columns.Contains(idCol)
            For Each r As DataRow In tbl.Rows
                If hasId AndAlso Not IsDBNull(r(idCol)) Then ids.Add(r(idCol).ToString())
            Next
            Dim cnt As Integer = If(hasId, ids.Count, tbl.Rows.Count)

            ' Only offer the report link if the user can open it.
            If reportUrl.Length > 0 AndAlso Not HasRightsForPage(reportUrl) Then reportUrl = ""

            Dim results As New List(Of Object)()
            results.Add(New Dictionary(Of String, Object) From {
                {"title", "Pending " & label & "s"}, {"answer", "Pending: " & cnt},
                {"url", reportUrl}, {"linkText", If(reportUrl = "", "", "Open " & label & " Status report")}, {"type", "count"}
            })
            Return StockReply("Here you go:", results)
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch pending orders right now.", New List(Of Object)())
        End Try
    End Function

    ' "today's collection" -> receipt totals (today / this month / this year).
    Private Function HandleCollection(ByVal question As String) As Dictionary(Of String, Object)
        Dim ql As String = question.ToLower()
        If Not (ql.Contains("collection") OrElse ql.Contains("collected")) Then Return Nothing
        Try
            Dim p As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_ChatCollection", p, "C")
            If ds Is Nothing OrElse ds.Tables("C") Is Nothing OrElse ds.Tables("C").Rows.Count = 0 Then
                Return StockReply("Couldn't get the collection right now.", New List(Of Object)())
            End If
            Dim r As DataRow = ds.Tables("C").Rows(0)
            Dim ans As String =
                "Today: " & FmtMoney(r("Today")) & Environment.NewLine &
                "This Month: " & FmtMoney(r("ThisMonth")) & Environment.NewLine &
                "This Year: " & FmtMoney(r("ThisYear"))

            ' Report links for the collection (today / this month / this year).
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))
            Dim ci As System.Globalization.CultureInfo = System.Globalization.CultureInfo.InvariantCulture
            Dim rep As String = "Reports/RP_CollectionPerformanceReport.aspx?ChatCollFrom="
            Dim collActions As New List(Of Object)()
            collActions.Add(New Dictionary(Of String, Object) From {{"label", "Today"}, {"url", rep & Uri.EscapeDataString(PeriodRange("Today")(0)) & "&ChatCollTo=" & Uri.EscapeDataString(PeriodRange("Today")(1))}})
            collActions.Add(New Dictionary(Of String, Object) From {{"label", "This Month"}, {"url", rep & Uri.EscapeDataString(PeriodRange("ThisMonth")(0)) & "&ChatCollTo=" & Uri.EscapeDataString(PeriodRange("ThisMonth")(1))}})
            collActions.Add(New Dictionary(Of String, Object) From {{"label", "This Year"}, {"url", rep & Uri.EscapeDataString("01-Apr-" & fy.ToString()) & "&ChatCollTo=" & Uri.EscapeDataString(Date.Today.ToString("dd-MMM-yyyy", ci))}})

            Dim results As New List(Of Object)()
            results.Add(New Dictionary(Of String, Object) From {
                {"title", "Collection"}, {"answer", ans},
                {"url", ""}, {"linkText", ""}, {"type", "count"},
                {"cardActions", collActions}
            })
            Return StockReply("Here is the collection (tap a period to open the report):", results)
        Catch ex As Exception
            Return StockReply("Sorry, I couldn't fetch the collection right now.", New List(Of Object)())
        End Try
    End Function

    Private Function HandleBooksLedger(ByVal question As String, ByVal qJoined As String) As Dictionary(Of String, Object)
        Dim ql As String = question.ToLower()
        If Not MatchesIntent(question, "ledger") Then Return Nothing
        If Not HasRightsForPage("RP_FinYearWiseBooksAndLedgers.aspx") Then Return RightsDenied()

        ' Ledger name = whatever follows the word "ledger".
        Dim ledgerText As String = ""
        Dim li As Integer = ql.IndexOf("ledger")
        If li >= 0 Then ledgerText = question.Substring(li + 6).Trim()
        ledgerText = ledgerText.Trim(New Char() {" "c, ":"c, "-"c, "#"c})

        ' No ledger yet -> ask (ledger mode is turned on by the caller).
        If ledgerText.Length = 0 Then
            Return BLReply("Which ledger? Type the ledger name (e.g. A1 customer).", New List(Of Object)(), New List(Of Object)(), "")
        End If
        Return LedgerLookup(ledgerText)
    End Function

    ' Resolve a ledger name to its summary (or a pick-list when several match).
    Private Function LedgerLookup(ByVal ledgerText As String) As Dictionary(Of String, Object)
        If String.IsNullOrEmpty(ledgerText) Then Return Nothing
        Try
            Dim dsL As DataSet = SearchLedgers(ledgerText)
            ' Fuzzy fallback: if the exact phrase found nothing, retry with plurals stripped
            ' and filler words removed, e.g. "TDS Payables" -> "TDS Payable",
            ' "TDS receivable related ledgers" -> "TDS receivable".
            If dsL Is Nothing OrElse dsL.Tables("OpenLedger") Is Nothing OrElse dsL.Tables("OpenLedger").Rows.Count = 0 Then
                For Each cand As String In LedgerSearchCandidates(ledgerText)
                    dsL = SearchLedgers(cand)
                    If dsL IsNot Nothing AndAlso dsL.Tables("OpenLedger") IsNot Nothing AndAlso dsL.Tables("OpenLedger").Rows.Count > 0 Then Exit For
                Next
            End If
            If dsL Is Nothing OrElse dsL.Tables("OpenLedger") Is Nothing OrElse dsL.Tables("OpenLedger").Rows.Count = 0 Then
                Return BLReply("No ledger found matching """ & ledgerText & """. Type another ledger name.", New List(Of Object)(), New List(Of Object)(), "")
            End If

            Dim rows As DataRowCollection = dsL.Tables("OpenLedger").Rows
            ' If the typed name EXACTLY matches one result, use it (picked from the list) -
            ' avoids re-prompting when a name is a prefix of another (e.g. "X" vs "X Current A/C").
            For Each r As DataRow In rows
                If r("Name").ToString().Trim().Equals(ledgerText.Trim(), StringComparison.OrdinalIgnoreCase) Then
                    Return LedgerSummaryPayload(r("FA_LedgerID").ToString(), r("Name").ToString())
                End If
            Next
            ' More than one match -> list all (client shows 5 + "More options").
            If rows.Count > 1 Then
                Dim sugg As New List(Of Object)()
                Dim n As Integer = 0
                For Each r As DataRow In rows
                    If n >= 50 Then Exit For
                    Dim nm As String = r("Name").ToString()
                    sugg.Add(New Dictionary(Of String, Object) From {{"label", nm}, {"query", "bl ledger " & nm}})
                    n += 1
                Next
                Return BLReply("Found more than one ledger with this name - pick one:", New List(Of Object)(), sugg, "", "", 5)
            End If

            Return LedgerSummaryPayload(rows(0)("FA_LedgerID").ToString(), rows(0)("Name").ToString())
        Catch ex As Exception
            Return BLReply("Sorry, I couldn't look up that ledger right now.", New List(Of Object)(), New List(Of Object)(), "")
        End Try
    End Function

    ' Run the ledger name search SP for a single term.
    Private Function SearchLedgers(ByVal term As String) As DataSet
        Dim p As String = dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, term, 0)
        Return dbac.fn_sp_DataSetTblNm("SP_LedgerSearch", p, "OpenLedger")
    End Function

    ' Relaxed search terms to try when the exact ledger phrase finds nothing: drop filler
    ' words ("related", "ledger(s)", "account", ...) and strip plurals, then progressively
    ' shorten. e.g. "TDS receivable related ledgers" -> "tds receivable" -> "tds".
    Private Function LedgerSearchCandidates(ByVal term As String) As List(Of String)
        Dim outList As New List(Of String)()
        Dim fillers As New HashSet(Of String)(New String() {
            "related", "ledger", "ledgers", "account", "accounts", "ac", "the", "of", "and",
            "for", "all", "list", "show", "me", "detail", "details", "balance", "status", "report"})
        Dim kept As New List(Of String)()
        For Each t As String In Tokenize(term)
            If fillers.Contains(t) Then Continue For
            kept.Add(Depluralize(t))
        Next
        If kept.Count = 0 Then Return outList
        outList.Add(String.Join(" ", kept))                       ' de-pluralised, filler-free
        If kept.Count > 2 Then outList.Add(String.Join(" ", kept.GetRange(0, 2)))   ' first two words
        If kept.Count > 1 Then outList.Add(kept(0))               ' just the first word
        ' Drop duplicates while preserving order.
        Dim uniq As New List(Of String)()
        Dim seen As New HashSet(Of String)()
        For Each c As String In outList
            If c.Length > 0 AndAlso seen.Add(c) Then uniq.Add(c)
        Next
        Return uniq
    End Function

    ' Crude singular form: drop a trailing "s" (not "ss") on words longer than 3 chars.
    Private Function Depluralize(ByVal w As String) As String
        If w.Length > 3 AndAlso w.EndsWith("s") AndAlso Not w.EndsWith("ss") Then Return w.Substring(0, w.Length - 1)
        Return w
    End Function

    ' Debit/credit/closing for one ledger in the current financial year, using the
    ' report's OWN stored proc (RP_FA_00014_FABooksAndLedgers) so numbers match the
    ' Books & Ledgers report exactly. Totals = SUM(Debit)/SUM(Credit); the report's
    ' subtotals/closing are Crystal formulas, so we aggregate the rows here:
    '   Closing = Opening + Debit - Credit  (Opening is signed: Dr +ve / Cr -ve).
    Private Function LedgerSummaryPayload(ByVal ledgerId As String, ByVal ledgerName As String) As Dictionary(Of String, Object)
        Try
            Dim fy As Integer = CInt(HttpContext.Current.Session("FinYear"))
            Dim fromDate As String = "01-Apr-" & fy.ToString()
            Dim toDate As String = "31-Mar-" & (fy + 1).ToString()
            Dim companyId As String = "1"
            If HttpContext.Current.Session("companyid") IsNot Nothing Then companyId = HttpContext.Current.Session("companyid").ToString()

            ' Same parameters the report sends (unused filters left empty).
            Dim p As String = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, companyId, 1)
            p &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            p &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fy, 1)
            p &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, fromDate, 1)
            p &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, toDate, 1)
            p &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ledgerId, 1)
            p &= dbac.fn_concat("FA_AgainstLedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            p &= dbac.fn_concat("WhereAmtIs", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "", 1)
            p &= dbac.fn_concat("ViewType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            p &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("ReferenceNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            p &= dbac.fn_concat("CustGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("RP_FA_00014_FABooksAndLedgers_MultiYear", p, "BAndL")
            If ds Is Nothing OrElse ds.Tables("BAndL") Is Nothing Then
                Return BLReply("Couldn't get the summary for " & ledgerName & ".", New List(Of Object)(), New List(Of Object)(), "")
            End If

            Dim tbl As DataTable = ds.Tables("BAndL")
            Dim totD As Double = 0, totC As Double = 0, opening As Double = 0
            Dim hasD As Boolean = tbl.Columns.Contains("Debit")
            Dim hasC As Boolean = tbl.Columns.Contains("Credit")
            Dim hasO As Boolean = tbl.Columns.Contains("Opening")
            Dim gotOpening As Boolean = False
            For Each row As DataRow In tbl.Rows
                If hasD AndAlso Not IsDBNull(row("Debit")) Then totD += CDbl(row("Debit"))
                If hasC AndAlso Not IsDBNull(row("Credit")) Then totC += CDbl(row("Credit"))
                If hasO AndAlso Not gotOpening AndAlso Not IsDBNull(row("Opening")) Then
                    opening = CDbl(row("Opening"))
                    gotOpening = True
                End If
            Next

            ' The BAndL dataset stores debit/credit on the voucher side (opposite of the
            ' report's display), so swap them to match the Books & Ledgers report.
            Dim repDebit As Double = totC
            Dim repCredit As Double = totD
            Dim net As Double = opening + repDebit - repCredit
            Dim ct As String = If(net >= 0, "Dr", "Cr")
            Dim natureWord As String = If(ct = "Cr", "Credit balance", "Debit balance")

            Dim ans As String =
                "Total Debit: " & FmtMoney(repDebit) & Environment.NewLine &
                "Total Credit: " & FmtMoney(repCredit) & Environment.NewLine &
                "Closing Balance: " & FmtMoney(Math.Abs(net)) & " " & ct & "  (" & natureWord & ")"

            ' Deep-link to the full Books & Ledgers report, pre-loaded with this ledger.
            Dim branchId As String = ""
            If HttpContext.Current.Session("branchid") IsNot Nothing Then branchId = HttpContext.Current.Session("branchid").ToString()
            Dim repUrl As String = "FA_Reports/RP_FinYearWiseBooksAndLedgers.aspx?pathflag=2&FALFlag=1&FA_LedgerID=" &
                ledgerId & "&LedgerName=" & Uri.EscapeDataString(ledgerName) & "&BranchID=" & branchId &
                "&FromDate=" & Uri.EscapeDataString(fromDate) & "&ToDate=" & Uri.EscapeDataString(toDate)
            Dim ledgerActions As New List(Of Object)()
            ledgerActions.Add(New Dictionary(Of String, Object) From {{"label", "Open Books & Ledger report"}, {"url", repUrl}})
            ledgerActions = FilterActions(ledgerActions)

            Dim results As New List(Of Object)()
            results.Add(New Dictionary(Of String, Object) From {
                {"title", ledgerName},
                {"answer", ans},
                {"url", ""}, {"linkText", ""}, {"type", "ledger"},
                {"cardActions", ledgerActions}
            })
            Return BLReply("Here is the Books & Ledger summary:", results, New List(Of Object)(), "", "Enter another ledger name, or  type  Exit to Leave this command mode..")
        Catch ex As Exception
            Return BLReply("Sorry, I couldn't get the ledger summary right now.", New List(Of Object)(), New List(Of Object)(), "")
        End Try
    End Function

    ' Format a money value with Indian grouping (falls back to raw text).
    Private Function FmtMoney(ByVal v As Object) As String
        Try
            If v Is Nothing OrElse IsDBNull(v) Then Return "0.00"
            Dim d As Double
            If Double.TryParse(v.ToString(), d) Then
                Return d.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("en-IN"))
            End If
        Catch ex As Exception
        End Try
        Return v.ToString()
    End Function

    Private Function BLReply(ByVal reply As String, ByVal results As List(Of Object), ByVal suggestions As List(Of Object), ByVal pending As String, Optional ByVal footer As String = "", Optional ByVal suggestCollapse As Integer = 0) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {
            {"ok", True},
            {"reply", reply},
            {"results", results},
            {"autoOpen", False},
            {"openUrl", ""},
            {"openTitle", ""},
            {"suggestions", suggestions},
            {"suggestTitle", ""},
            {"suggestCollapse", suggestCollapse},
            {"pending", pending},
            {"footer", footer}
        }
    End Function

    ' Break text into lowercase word tokens.
    Private Function Tokenize(ByVal text As String) As List(Of String)
        Dim tokens As New List(Of String)()
        If String.IsNullOrEmpty(text) Then Return tokens
        Dim sb As New StringBuilder()
        For Each ch As Char In text.ToLower()
            If Char.IsLetterOrDigit(ch) Then
                sb.Append(ch)
            ElseIf ch = "-"c Then
                ' Keep hyphenated words joined: "Ad-hoc" -> "adhoc", "GSTR-2B" -> "gstr2b".
            Else
                If sb.Length > 0 Then
                    tokens.Add(sb.ToString())
                    sb.Clear()
                End If
            End If
        Next
        If sb.Length > 0 Then tokens.Add(sb.ToString())
        Return tokens
    End Function

    ' Normalise a URL/path for de-duplication (curated vs catalog can overlap).
    Private Function NormalizeUrl(ByVal url As String) As String
        If String.IsNullOrEmpty(url) Then Return ""
        Dim u As String = url.Trim().ToLower()
        Do While u.StartsWith("./") OrElse u.StartsWith("../") OrElse u.StartsWith("~/") OrElse u.StartsWith("/")
            If u.StartsWith("../") Then
                u = u.Substring(3)
            ElseIf u.StartsWith("./") OrElse u.StartsWith("~/") Then
                u = u.Substring(2)
            Else
                u = u.Substring(1)
            End If
        Loop
        Dim qi As Integer = u.IndexOf("?"c)
        If qi >= 0 Then u = u.Substring(0, qi)
        Return u
    End Function

    ' Load the curated how-to/FAQ entries (cached, auto-refreshes when the JSON changes).
    Private Function GetKnowledge() As List(Of ChatKBEntry)
        Dim cache As Cache = HttpContext.Current.Cache
        Dim cached As Object = cache(KB_CACHE_KEY)
        If cached IsNot Nothing Then
            Return DirectCast(cached, List(Of ChatKBEntry))
        End If

        Dim path As String = HttpContext.Current.Server.MapPath(KB_PATH)
        Dim json As String = File.ReadAllText(path)
        Dim ser As New JavaScriptSerializer()
        Dim data As ChatKnowledge = ser.Deserialize(Of ChatKnowledge)(json)

        Dim all As New List(Of ChatKBEntry)()
        If data IsNot Nothing Then
            If data.faqs IsNot Nothing Then
                For Each e As ChatKBEntry In data.faqs
                    e.type = "faq"
                    all.Add(e)
                Next
            End If
            If data.reports IsNot Nothing Then
                For Each e As ChatKBEntry In data.reports
                    e.type = "report"
                    all.Add(e)
                Next
            End If
        End If

        cache.Insert(KB_CACHE_KEY, all, New CacheDependency(path))
        Return all
    End Function

    ' The LIVE module catalog (SP_GetModules), fetched ONCE per request and kept in
    ' HttpContext.Items - so a form added to ZMODULES reflects on the very next message
    ' (no time cache), while a single message never queries it twice.
    Private Function GetModulesDataSet() As DataSet
        Dim items As System.Collections.IDictionary = HttpContext.Current.Items
        Dim key As String = MODULES_CACHE_KEY & "_ds"
        If items.Contains(key) Then Return TryCast(items(key), DataSet)
        Dim ds As DataSet = Nothing
        Try
            ds = dbac.fn_sp_DataSetTblNm("SP_GetModules", "", "Modules")
        Catch ex As Exception
            ' Swallow: catalog is a bonus source; curated entries still answer.
        End Try
        items(key) = ds
        Return ds
    End Function

    ' Build knowledge entries from the live module catalog so every navigable
    ' form/report is findable by its real name. Fresh each message (per-request).
    Private Function GetModuleEntries() As List(Of ChatKBEntry)
        Dim items As System.Collections.IDictionary = HttpContext.Current.Items
        Dim cached As Object = items(MODULES_CACHE_KEY)
        If cached IsNot Nothing Then Return DirectCast(cached, List(Of ChatKBEntry))

        Dim entries As New List(Of ChatKBEntry)()
        Try
            Dim ds As DataSet = GetModulesDataSet()
            If ds IsNot Nothing AndAlso ds.Tables("Modules") IsNot Nothing Then
                For Each row As DataRow In ds.Tables("Modules").Rows
                    Dim name As String = row("CardName").ToString().Trim()
                    Dim path As String = row("PagePath").ToString().Trim()
                    If name.Length = 0 OrElse path.Length = 0 Then Continue For

                    Dim cardType As Integer = 1
                    If Not IsDBNull(row("CardType")) Then Integer.TryParse(row("CardType").ToString(), cardType)
                    Dim kindWord As String = If(cardType = 1, "form", "report")

                    Dim e As New ChatKBEntry()
                    e.title = name
                    e.keywords = New List(Of String)() From {name}
                    ' Data-driven aliases from ZMODULES.ChatKeywords ("b&l|books and ledger|...").
                    If ds.Tables("Modules").Columns.Contains("ChatKeywords") AndAlso Not IsDBNull(row("ChatKeywords")) Then
                        For Each kw As String In row("ChatKeywords").ToString().Split("|"c)
                            Dim k As String = kw.Trim()
                            If k.Length > 0 Then e.keywords.Add(k)
                        Next
                    End If
                    ' Data-driven behaviour from ZMODULES.ChatIntent (what this page DOES in chat).
                    If ds.Tables("Modules").Columns.Contains("ChatIntent") AndAlso Not IsDBNull(row("ChatIntent")) Then
                        e.intent = row("ChatIntent").ToString().Trim().ToLower()
                    End If
                    e.answer = "Opens the " & name & " " & kindWord & "."
                    e.url = path
                    e.linkText = "Open " & name
                    e.type = kindWord
                    entries.Add(e)
                Next
            End If
        Catch ex As Exception
            ' Swallow: catalog is a bonus source; curated entries still answer.
        End Try

        items(MODULES_CACHE_KEY) = entries
        Return entries
    End Function

End Class
