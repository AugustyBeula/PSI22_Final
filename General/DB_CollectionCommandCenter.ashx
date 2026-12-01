<%@ WebHandler Language="VB" Class="DB_CollectionCommandCenterHandler" %>
' ============================================================================
' Actions for the Collection Command Center (General/DB_CollectionCommandCenter.aspx)
'   POST action=history  saleId                      -> feedback rows for a bill
'   POST action=save     saleId,date,statusId,next,phone,remarks  -> add feedback
'   POST action=assign   customerId,inchargeId,branchId           -> needs "assign" right
' Rights: App_Code/CCCAccess.vb. A successful save/assign clears the dashboard cache.
' Always answers JSON: { ok, msg, rows? }.
' Note: DBAccess passes SP parameters BY POSITION and splits them on "~" and "$",
' so every parameter is always sent in SP order and free text is cleaned of both.
' ============================================================================
Imports System
Imports System.Web
Imports System.Web.SessionState
Imports System.Data
Imports System.Globalization
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web.Script.Serialization

Public Class DB_CollectionCommandCenterHandler
    Implements IHttpHandler, IRequiresSessionState

    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        context.Response.ContentType = "application/json"
        context.Response.Cache.SetCacheability(HttpCacheability.NoCache)
        Dim result As New Dictionary(Of String, Object)
        result("ok") = False

        Try
            If context.Session("empid") Is Nothing Then
                result("msg") = "Your session has expired. Please log in again."
                result("sessionExpired") = True
            ElseIf context.Request.HttpMethod <> "POST" OrElse context.Request.Headers("X-Requested-With") <> "XMLHttpRequest" Then
                context.Response.StatusCode = 400
                result("msg") = "Bad request."
            Else
                Dim empID As Integer = 0
                Integer.TryParse(context.Session("empid").ToString(), empID)
                ' same rules as the page (App_Code/CCCAccess.vb) - enforced here, not just hidden in the UI
                Dim acc As CCCAccess = CCCAccess.ForSession(context.Session)

                ' the page posts action=...; also accept it on the query string in case a module in front of us consumed the form
                Dim action As String = LCase(Trim(If(context.Request.Form("action"), context.Request.QueryString("action")) & ""))
                Select Case action
                    Case "history" : History(context, result)
                    Case "save"
                        SaveFeedback(context, result, empID, acc)
                        If CBool(result("ok")) Then CCCAccess.BumpCacheGeneration()
                    Case "assign"
                        If acc.CanAssign Then
                            Assign(context, result, empID, acc)
                            If CBool(result("ok")) Then CCCAccess.BumpCacheGeneration()
                        Else
                            result("msg") = "You don't have rights to assign collection incharges."
                        End If
                    Case "compare"
                        If acc.CanMid OrElse acc.CanTop Then
                            CompareWithReport(context, result, acc)
                        Else
                            result("msg") = "You don't have rights to run this check."
                        End If
                    Case Else
                        result("msg") = "Unknown action '" & action & "' (" & context.Request.ContentType & ", " & context.Request.Form.Count & " form fields). Please refresh the page (Ctrl+F5) and try again."
                End Select
            End If
        Catch ex As Exception
            result("ok") = False
            result("msg") = "Something went wrong: " & ex.Message
        End Try

        context.Response.Write(New JavaScriptSerializer().Serialize(result))
    End Sub

    Private Sub History(ByVal context As HttpContext, ByVal result As Dictionary(Of String, Object))
        Dim saleID As Long = 0
        If Not Long.TryParse(context.Request.Form("saleId"), saleID) OrElse saleID <= 0 Then
            result("msg") = "Invalid bill." : Return
        End If
        Dim dbac As New DBAccess.DBAccess
        Dim ds As DataSet = dbac.fn_sp_DataSet("USP_DB_50091_CCC_FeedbackHistory",
            dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, saleID, 0))
        Dim rows As New List(Of Dictionary(Of String, Object))
        If ds IsNot Nothing AndAlso ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                Dim row As New Dictionary(Of String, Object)
                For Each col As DataColumn In ds.Tables(0).Columns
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
        End If
        result("ok") = True
        result("rows") = rows
    End Sub

    Private Sub SaveFeedback(ByVal context As HttpContext, ByVal result As Dictionary(Of String, Object),
                             ByVal empID As Integer, ByVal acc As CCCAccess)
        Dim f As NameValueCollectionReader = New NameValueCollectionReader(context.Request.Form)
        Dim saleID As Long = 0, statusID As Integer = 0
        Long.TryParse(f("saleId"), saleID)
        Integer.TryParse(f("statusId"), statusID)
        Dim fbDate As DateTime, nextDate As DateTime
        Dim hasDate As Boolean = DateTime.TryParseExact(f("date"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, fbDate)
        Dim hasNext As Boolean = DateTime.TryParseExact(f("next"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, nextDate)

        If saleID <= 0 Then result("msg") = "Invalid bill." : Return
        If Not hasDate Then result("msg") = "Please enter the feedback date." : Return
        If statusID <= 0 Then result("msg") = "Please choose a status." : Return

        Dim dbac As New DBAccess.DBAccess
        Dim p As String = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, saleID, 1)
        p &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, fbDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture), 1)
        p &= dbac.fn_concat("CollectionStatusID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, statusID, 1)
        p &= dbac.fn_concat("NextFollowupOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, If(hasNext, nextDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture), ""), 1)
        p &= dbac.fn_concat("ContactPhone", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Clean(f("phone"), 100), 1)
        p &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Clean(f("remarks"), 4000), 1)
        p &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, empID, 1)
        p &= dbac.fn_concat("IsSupervisor", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, If(acc.CanFeedbackAll, 1, 0), 1)
        p &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, acc.LockedBranchID, 0)
        ReadResult(dbac.fn_sp_DataSet("USP_DB_55092_CCC_SaveFeedback", p), result, "Could not save feedback.")
    End Sub

    Private Sub Assign(ByVal context As HttpContext, ByVal result As Dictionary(Of String, Object), ByVal empID As Integer, ByVal acc As CCCAccess)
        Dim customerID As Integer = 0, inchargeID As Integer = 0, branchID As Integer = 0
        Integer.TryParse(context.Request.Form("customerId"), customerID)
        Integer.TryParse(context.Request.Form("inchargeId"), inchargeID)
        Integer.TryParse(context.Request.Form("branchId"), branchID)
        If acc.LockedBranchID > 0 Then branchID = acc.LockedBranchID     ' branch-locked users only touch their branch
        If customerID <= 0 Then result("msg") = "Invalid customer." : Return
        If inchargeID <= 0 Then result("msg") = "Please choose an executive." : Return

        Dim dbac As New DBAccess.DBAccess
        Dim p As String = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, customerID, 1)
        p &= dbac.fn_concat("InchargeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, inchargeID, 1)
        p &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, branchID, 1)
        p &= dbac.fn_concat("UpdatedByID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, empID, 0)
        ReadResult(dbac.fn_sp_DataSet("USP_DB_50093_CCC_AssignIncharge", p), result, "Could not assign.")
    End Sub

    ' ------------------------------------------------------------------------
    ' Check vs Follow-up report: runs RP_10068_S_CollectionFollowUp (what
    ' FA_Reports/RP_CollectionFollowup.aspx shows) and the dashboard procedure
    ' for the same branch, today, all incharges, and compares them bill by bill.
    ' ------------------------------------------------------------------------
    Private Sub CompareWithReport(ByVal context As HttpContext, ByVal result As Dictionary(Of String, Object), ByVal acc As CCCAccess)
        Dim branchID As Integer = 0
        Integer.TryParse(context.Request.Form("branchId"), branchID)
        If acc.LockedBranchID > 0 Then branchID = acc.LockedBranchID
        If branchID <= 0 AndAlso context.Session("branchid") IsNot Nothing Then Integer.TryParse(context.Session("branchid").ToString(), branchID)
        If branchID <= 0 Then result("msg") = "Choose a branch first - the Follow-up report works one branch at a time." : Return

        Dim dbac As New DBAccess.DBAccess
        Dim I As DBAccess.DBAccess.EnumDbtype = DBAccess.DBAccess.EnumDbtype.DbTypeInteger
        ' report: same parameters the report page sends for "all incharges, no age range, approval = All"
        Dim pr As String = dbac.fn_concat("CollectionInchargeID", I, 0, 1) & dbac.fn_concat("BranchID", I, branchID, 1) &
                           dbac.fn_concat("AgeRangeFrom", I, "", 1) & dbac.fn_concat("AgeRangeTo", I, "", 1) &
                           dbac.fn_concat("ApprovedStatus", I, -1, 0)
        Dim dsR As DataSet = dbac.fn_sp_DataSet("RP_10068_S_CollectionFollowUp", pr)
        ' dashboard: same branch, all owners, today, whole worklist
        Dim pd As String = dbac.fn_concat("BranchID", I, branchID, 1) & dbac.fn_concat("ExecutiveID", I, 0, 1) &
                           dbac.fn_concat("FinYear", I, "", 1) &
                           dbac.fn_concat("AsOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, DateTime.Today.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture), 1) &
                           dbac.fn_concat("MinBal", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 500, 1) &
                           dbac.fn_concat("WorklistCap", I, 1000000, 0)
        Dim dsD As DataSet = dbac.fn_sp_DataSet("USP_DB_CollectionCommandCenter", pd)
        If dsR Is Nothing OrElse dsR.Tables.Count = 0 Then result("msg") = "Could not run RP_10068_S_CollectionFollowUp." : Return
        If dsD Is Nothing OrElse dsD.Tables.Count < 12 Then result("msg") = "Could not run USP_DB_CollectionCommandCenter - is the latest SQL script applied?" : Return

        Dim rep As DataTable = dsR.Tables(0), dash As DataTable = dsD.Tables(11)
        Dim repBy As New Dictionary(Of Long, DataRow), dashBy As New Dictionary(Of Long, DataRow)
        Dim dupes As Integer = 0
        For Each r As DataRow In rep.Rows
            Dim id As Long = CLng(Nz(r("SaleID"), 0))
            If repBy.ContainsKey(id) Then dupes += 1 Else repBy(id) = r
        Next
        For Each r As DataRow In dash.Rows
            dashBy(CLng(Nz(r("SaleID"), 0))) = r
        Next

        Dim repTotal As Decimal = 0, dashTotal As Decimal = 0
        For Each r As DataRow In repBy.Values : repTotal += CDec(Nz(r("BillBalance"), 0)) : Next
        For Each r As DataRow In dashBy.Values : dashTotal += CDec(Nz(r("Balance"), 0)) : Next

        Dim onlyRep As New List(Of Dictionary(Of String, Object)), onlyDash As New List(Of Dictionary(Of String, Object))
        Dim diffs As New List(Of Dictionary(Of String, Object)), fieldCounts As New Dictionary(Of String, Integer)
        For Each kv As KeyValuePair(Of Long, DataRow) In repBy
            If Not dashBy.ContainsKey(kv.Key) Then
                onlyRep.Add(Row(kv.Key, Nz(kv.Value("Ledger"), ""), Nz(kv.Value("BillReference"), ""), CDec(Nz(kv.Value("BillBalance"), 0))))
                Continue For
            End If
            Dim r As DataRow = kv.Value, d As DataRow = dashBy(kv.Key)
            Dim who As String = Nz(r("Ledger"), "") & "", ref As String = Nz(r("BillReference"), "") & ""
            Dim hasPlan As Boolean = CInt(Nz(d("HasPlan"), 0)) = 1
            AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Balance", CDec(Nz(r("BillBalance"), 0)), CDec(Nz(d("Balance"), 0)), True)
            If hasPlan Then
                AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Due date", AsDate(r("BillDueDate")), AsDate(d("DueDate")), False)
                Dim rOver As Integer = 0 : Integer.TryParse(Nz(r("BalanceDueDays"), "") & "", rOver)
                Dim dOver As Integer = Math.Max(0, CInt(Nz(d("DaysOver"), 0)))
                AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Overdue days", rOver, dOver, False)
            End If
            AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Follow-up date", AsDate(r("FollowupDate")), AsDate(d("NextFollowupOn")), False)
            AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Follow-up colour", CInt(Nz(r("ColorFlag"), 2)), CInt(Nz(d("ColorFlag"), 2)), False)
            AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Follow-up incharge", CInt(Nz(r("FollowupInchargeID"), 0)), CInt(Nz(d("InchargeID"), 0)), False)
            AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Last feedback", AsDate(r("LastFeedbackDate")), AsDate(d("LastFb")), False)
            AddDiff(diffs, fieldCounts, kv.Key, who, ref, "Unadjusted", Math.Abs(CDec(Nz(r("UnAjAmount"), 0))), Math.Abs(CDec(Nz(d("CustUnAdj"), 0))), True)
        Next
        For Each kv As KeyValuePair(Of Long, DataRow) In dashBy
            If Not repBy.ContainsKey(kv.Key) Then
                onlyDash.Add(Row(kv.Key, Nz(kv.Value("Customer"), ""), Nz(kv.Value("BillRef"), ""), CDec(Nz(kv.Value("Balance"), 0))))
            End If
        Next

        result("ok") = True
        result("branchID") = branchID
        result("reportBills") = repBy.Count
        result("reportRows") = rep.Rows.Count
        result("reportDuplicates") = dupes
        result("reportTotal") = repTotal
        result("dashBills") = dashBy.Count
        result("dashTotal") = dashTotal
        result("matched") = repBy.Keys.Where(Function(k) dashBy.ContainsKey(k)).Count()
        result("onlyReport") = onlyRep.Take(100).ToList()
        result("onlyReportCount") = onlyRep.Count
        result("onlyDash") = onlyDash.Take(100).ToList()
        result("onlyDashCount") = onlyDash.Count
        result("diffs") = diffs.Take(300).ToList()
        result("diffCount") = diffs.Count
        result("fieldCounts") = fieldCounts
        result("checkedAt") = DateTime.Now.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture)
    End Sub

    Private Shared Function Nz(ByVal v As Object, ByVal dflt As Object) As Object
        If v Is Nothing OrElse IsDBNull(v) OrElse (TypeOf v Is String AndAlso CStr(v).Trim() = "") Then Return dflt
        Return v
    End Function
    Private Shared Function AsDate(ByVal v As Object) As String
        v = Nz(v, Nothing)
        If v Is Nothing Then Return ""
        If TypeOf v Is DateTime Then Return CType(v, DateTime).ToString("yyyy-MM-dd")
        Dim d As DateTime
        If DateTime.TryParse(v.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, d) Then Return d.ToString("yyyy-MM-dd")
        Return v.ToString()
    End Function
    Private Shared Function Row(ByVal id As Long, ByVal who As Object, ByVal ref As Object, ByVal bal As Decimal) As Dictionary(Of String, Object)
        Return New Dictionary(Of String, Object) From {{"SaleID", id}, {"Customer", who & ""}, {"BillRef", ref & ""}, {"Balance", bal}}
    End Function
    Private Shared Sub AddDiff(ByVal diffs As List(Of Dictionary(Of String, Object)), ByVal counts As Dictionary(Of String, Integer),
                               ByVal id As Long, ByVal who As String, ByVal ref As String, ByVal field As String,
                               ByVal repVal As Object, ByVal dashVal As Object, ByVal isMoney As Boolean)
        Dim same As Boolean
        If isMoney Then same = Math.Abs(CDec(repVal) - CDec(dashVal)) < 0.5D Else same = (repVal & "") = (dashVal & "")
        If same Then Return
        If Not counts.ContainsKey(field) Then counts(field) = 0
        counts(field) += 1
        diffs.Add(New Dictionary(Of String, Object) From {{"SaleID", id}, {"Customer", who}, {"BillRef", ref}, {"Field", field},
                                                          {"Report", repVal & ""}, {"Dashboard", dashVal & ""}})
    End Sub

    ' SPs answer with one row: Result (> 0 = done, <= 0 = rejected / nothing done) and Msg.
    Private Sub ReadResult(ByVal ds As DataSet, ByVal result As Dictionary(Of String, Object), ByVal failMsg As String)
        If ds Is Nothing OrElse ds.Tables.Count = 0 OrElse ds.Tables(0).Rows.Count = 0 Then
            result("msg") = failMsg : Return
        End If
        Dim dr As DataRow = ds.Tables(0).Rows(0)
        Dim code As Integer = 0
        Integer.TryParse(dr("Result").ToString(), code)
        result("ok") = code > 0
        result("count") = code
        result("msg") = dr("Msg").ToString()
    End Sub

    ' Free text: trim, cap length, and drop the DBAccess delimiters (~ and $).
    Private Function Clean(ByVal s As String, ByVal maxLen As Integer) As String
        s = (s & "").Replace("~", "-").Replace("$", "").Trim()
        If s.Length > maxLen Then s = s.Substring(0, maxLen)
        Return s
    End Function

    Private Class NameValueCollectionReader
        Private ReadOnly _c As System.Collections.Specialized.NameValueCollection
        Public Sub New(ByVal c As System.Collections.Specialized.NameValueCollection)
            _c = c
        End Sub
        Default Public ReadOnly Property Item(ByVal key As String) As String
            Get
                Return (_c(key) & "").Trim()
            End Get
        End Property
    End Class
End Class
