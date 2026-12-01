Imports System.Data
Imports System.Globalization
Imports System.Collections.Generic
Imports System.Web.Caching
Imports System.Web.Script.Serialization

Partial Class General_DB_CollectionCommandCenter
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess

    ' Result-set order returned by USP_DB_CollectionCommandCenter (keep in sync with the SP).
    Private Shared ReadOnly ResultNames() As String = {
        "summary", "branches", "aging", "status", "topCustomers", "forecast", "trend",
        "executives", "brokenPromises", "stale", "planAdherence", "worklist",
        "branchList", "execList", "statusList", "custHistory", "escalations"}

    ' How long a result stays cached: today's view changes as people work, a past date doesn't.
    Private Const CacheMinutesToday As Integer = 5
    Private Const CacheMinutesPast As Integer = 30

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            Return
        End If

        ' ?fresh=1 (the Refresh button) re-reads rights and bypasses the cache.
        Dim fresh As Boolean = Request.QueryString("fresh") = "1"
        If fresh Then CCCAccess.Forget(Session)
        Dim acc As CCCAccess = CCCAccess.ForSession(Session)

        ' Which views this user may open - see App_Code/CCCAccess.vb for the rules.
        Dim view As String = LCase(Request.QueryString("view") & "")
        If view = "top" AndAlso Not acc.CanTop Then view = ""
        If view = "mid" AndAlso Not acc.CanMid Then view = ""
        If view <> "top" AndAlso view <> "mid" AndAlso view <> "entry" Then
            view = If(acc.CanTop, "top", If(acc.CanMid, "mid", "entry"))
        End If

        Dim empID As Integer = 0
        Integer.TryParse(Session("empid").ToString(), empID)
        Dim branchID As Integer = 0
        Dim execID As Integer = 0
        Integer.TryParse(Request.QueryString("br"), branchID)
        Integer.TryParse(Request.QueryString("ex"), execID)
        Select Case view
            Case "top"
                execID = 0
            Case "entry"
                branchID = 0
                execID = empID
        End Select
        If view <> "entry" AndAlso acc.LockedBranchID > 0 Then branchID = acc.LockedBranchID

        ' Optional as-on date (?on=yyyy-MM-dd), never later than today. When a past date is
        ' chosen the SP works out the target FY from that date instead of the session FY.
        Dim asOn As DateTime = Today
        Dim asOnGiven As Boolean = DateTime.TryParseExact(Request.QueryString("on") & "", "yyyy-MM-dd",
                                       CultureInfo.InvariantCulture, DateTimeStyles.None, asOn)
        If Not asOnGiven OrElse asOn > Today Then asOn = Today : asOnGiven = False
        If asOn = Today Then asOnGiven = False

        Dim finYear As String = ""
        If Not asOnGiven AndAlso Session("FinYear") IsNot Nothing Then finYear = Session("FinYear").ToString()

        Dim payload As New Dictionary(Of String, Object)
        payload("view") = view
        payload("isSupervisor") = acc.IsSupervisor
        payload("access") = New Dictionary(Of String, Object) From {
            {"top", acc.CanTop}, {"mid", acc.CanMid}, {"assign", acc.CanAssign},
            {"feedbackAll", acc.CanFeedbackAll}, {"lockedBranchID", acc.LockedBranchID},
            {"source", acc.Source}, {"note", acc.Note}}
        payload("branchID") = branchID
        payload("executiveID") = execID
        payload("empName") = If(Session("empname") IsNot Nothing, Session("empname").ToString(), "")
        payload("companyName") = If(Session("companynm") IsNot Nothing, Session("companynm").ToString(), "")
        payload("asOnParam") = If(asOnGiven, asOn.ToString("yyyy-MM-dd"), "")
        payload("today") = Today.ToString("yyyy-MM-dd")
        payload("empID") = empID

        ' ---- data: from cache when possible, else the SP ----
        Dim key As String = CCCAccess.CacheKey(branchID, execID, finYear, asOn.ToString("yyyyMMdd"))
        Dim results As Dictionary(Of String, Object) = Nothing
        If Not fresh Then results = TryCast(HttpRuntime.Cache(key), Dictionary(Of String, Object))

        If results Is Nothing Then
            Try
                ' DBAccess binds SP parameters by position - keep this order in step with the SP.
                Dim strParam As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, branchID, 1)
                strParam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, execID, 1)
                strParam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, finYear, 1)
                strParam &= dbac.fn_concat("AsOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate,
                                           asOn.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture), 0)

                Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("USP_DB_CollectionCommandCenter", strParam, "CCC")
                If ds Is Nothing OrElse ds.Tables.Count < ResultNames.Length Then
                    payload("error") = "Dashboard data is not available."
                Else
                    results = New Dictionary(Of String, Object)
                    For i As Integer = 0 To ResultNames.Length - 1
                        results(ResultNames(i)) = TableToList(ds.Tables(i))
                    Next
                    results("loadedAt") = Now
                    HttpRuntime.Cache.Insert(key, results, Nothing,
                                             Now.AddMinutes(If(asOnGiven, CacheMinutesPast, CacheMinutesToday)),
                                             System.Web.Caching.Cache.NoSlidingExpiration)
                End If
            Catch ex As Exception
                payload("error") = "Could not load dashboard data: " & ex.Message
            End Try
        End If

        If results IsNot Nothing Then
            For Each kv As KeyValuePair(Of String, Object) In results
                If kv.Key <> "loadedAt" Then payload(kv.Key) = kv.Value
            Next
            Dim loadedAt As DateTime = CType(results("loadedAt"), DateTime)
            payload("refreshed") = loadedAt.ToString("dd-MMM-yyyy, HH:mm")
            payload("cacheAgeMin") = CInt(Math.Floor(Now.Subtract(loadedAt).TotalMinutes))
        Else
            payload("refreshed") = Now.ToString("dd-MMM-yyyy, HH:mm")
            payload("cacheAgeMin") = 0
        End If

        Dim js As New JavaScriptSerializer()
        js.MaxJsonLength = Integer.MaxValue
        litData.Text = "<script type=""text/javascript"">window.CCC_DATA=" &
                       js.Serialize(payload).Replace("</", "<\/") & ";</script>"
    End Sub

    ' DataTable -> list of name/value rows the JavaScriptSerializer can emit.
    ' Dates go out as yyyy-MM-dd so the page can do day arithmetic without timezone drift.
    Private Function TableToList(ByVal dt As DataTable) As List(Of Dictionary(Of String, Object))
        Dim rows As New List(Of Dictionary(Of String, Object))
        For Each dr As DataRow In dt.Rows
            Dim row As New Dictionary(Of String, Object)
            For Each col As DataColumn In dt.Columns
                Dim v As Object = dr(col)
                If IsDBNull(v) Then
                    row(col.ColumnName) = Nothing
                ElseIf TypeOf v Is DateTime Then
                    row(col.ColumnName) = CType(v, DateTime).ToString("yyyy-MM-dd")
                Else
                    row(col.ColumnName) = v
                End If
            Next
            rows.Add(row)
        Next
        Return rows
    End Function
End Class
