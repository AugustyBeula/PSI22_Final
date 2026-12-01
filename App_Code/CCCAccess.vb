Imports System
Imports System.Data
Imports System.Web
Imports System.Web.Caching
Imports System.Web.SessionState
Imports System.Collections
Imports System.Configuration

' ============================================================================
' Collection Command Center - who may see / do what, plus the result cache.
' Used by General/DB_CollectionCommandCenter.aspx and .ashx.
'
' Rights come from the standard User Group Rights screen once the dashboard is
' registered as a module and Web.config has <add key="CCC_ModuleId" value="nnn"/>.
' Flag positions are the same as every other form (see UserGroupRights.aspx):
'     0 Add       -> may log feedback on ANY bill in scope (not only own bills)
'     1 Modify    -> may assign collection incharges
'     4 Report    -> Mid Management view
'     8 Approval  -> Top Management view (and Mid)
' Everyone who can log in always gets the Entry view of their own bills.
' Supervisors get everything. Users whose branch is locked (SP_10923_S_ExeBranch
' returns rows, same rule the FA reports use) only see their login branch.
' Without CCC_ModuleId the dashboard falls back to: supervisor = all, else Entry.
' ============================================================================
Public Class CCCAccess
    Public IsSupervisor As Boolean
    Public CanTop As Boolean
    Public CanMid As Boolean
    Public CanAssign As Boolean
    Public CanFeedbackAll As Boolean
    Public LockedBranchID As Integer          ' 0 = may pick any branch
    Public Source As String = "default"       ' supervisor | rights | default
    Public Note As String = ""

    Private Const SessionKey As String = "CCC_Access"
    Private Const SessionAtKey As String = "CCC_AccessAt"

    ' Cached for 10 minutes per session so every click doesn't re-query rights.
    Public Shared Function ForSession(ByVal session As HttpSessionState) As CCCAccess
        Dim cached As CCCAccess = TryCast(session(SessionKey), CCCAccess)
        Dim at As Object = session(SessionAtKey)
        If cached IsNot Nothing AndAlso at IsNot Nothing AndAlso DateTime.Now.Subtract(CType(at, DateTime)).TotalMinutes < 10 Then
            Return cached
        End If
        Dim a As CCCAccess = Build(session)
        session(SessionKey) = a
        session(SessionAtKey) = DateTime.Now
        Return a
    End Function

    Private Shared Function Build(ByVal session As HttpSessionState) As CCCAccess
        Dim a As New CCCAccess
        Try
            a.IsSupervisor = CBool(session("isSupervisor"))
        Catch
        End Try
        If a.IsSupervisor Then
            a.CanTop = True : a.CanMid = True : a.CanAssign = True : a.CanFeedbackAll = True
            a.Source = "supervisor"
            Return a
        End If

        Dim empID As Integer = 0
        If session("empid") IsNot Nothing Then Integer.TryParse(session("empid").ToString(), empID)
        Dim dbac As New DBAccess.DBAccess

        ' --- module rights (only when the dashboard has been registered) ---
        Dim moduleID As Integer = 0
        Integer.TryParse(ConfigurationManager.AppSettings("CCC_ModuleId") & "", moduleID)
        If moduleID > 0 Then
            Try
                Dim arSQL As New ArrayList, arTbl As New ArrayList, arParam As New ArrayList
                arSQL.Add("SP_00261_S_UserRights")
                arTbl.Add("ModulesUserRights")
                arParam.Add(dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, moduleID, 1) &
                            dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, empID, 0))
                Dim ds As DataSet = dbac.fn_sp_DataSetTblNm(arSQL, arParam, arTbl)
                If ds IsNot Nothing AndAlso ds.Tables.Count >= 3 AndAlso
                   (ds.Tables(1).Rows.Count > 0 OrElse ds.Tables(2).Rows.Count > 0) Then
                    Dim flags() As String = (dbac.fn_Get2DTString(ds.Tables(0), ds.Tables(1), ds.Tables(2), False) & "").ToUpper().Split("_"c)
                    a.CanFeedbackAll = Flag(flags, 0)
                    a.CanAssign = Flag(flags, 1)
                    a.CanMid = Flag(flags, 4) OrElse Flag(flags, 8)
                    a.CanTop = Flag(flags, 8)
                    a.Source = "rights"
                Else
                    a.Note = "No User Group Rights set for this user on the dashboard module - showing own bills only."
                End If
            Catch ex As Exception
                a.Note = "Could not read User Group Rights (" & ex.Message & ") - showing own bills only."
            End Try
        End If

        ' --- branch lock (same rule as the FA reports) ---
        Try
            Dim arSQL As New ArrayList, arTbl As New ArrayList, arParam As New ArrayList
            arSQL.Add("SP_10923_S_ExeBranch")
            arTbl.Add("BranchRights")
            arParam.Add(dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, empID, 0))
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm(arSQL, arParam, arTbl)
            If ds IsNot Nothing AndAlso ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 AndAlso session("branchid") IsNot Nothing Then
                Integer.TryParse(session("branchid").ToString(), a.LockedBranchID)
            End If
        Catch
        End Try
        Return a
    End Function

    Private Shared Function Flag(ByVal flags() As String, ByVal i As Integer) As Boolean
        Return flags IsNot Nothing AndAlso flags.Length > i AndAlso flags(i).Trim() = "Y"
    End Function

    Public Shared Sub Forget(ByVal session As HttpSessionState)
        session.Remove(SessionKey)
        session.Remove(SessionAtKey)
    End Sub

    ' ------------------------------------------------------------------------
    ' Result cache: the dashboard SP is heavy, so its converted result sets are
    ' kept in HttpRuntime.Cache for a few minutes per filter combination.
    ' Any save (feedback / assign) bumps a generation number, which makes every
    ' cached entry stale at once.
    ' ------------------------------------------------------------------------
    Private Const GenKey As String = "CCC_CacheGen"

    Public Shared Function CacheKey(ByVal ParamArray parts() As Object) As String
        Dim gen As Object = HttpRuntime.Cache(GenKey)
        Return "CCC|" & If(gen Is Nothing, "0", gen.ToString()) & "|" & String.Join("|", Array.ConvertAll(parts, Function(p) p & ""))
    End Function

    Public Shared Sub BumpCacheGeneration()
        Dim gen As Integer = 0
        Dim cur As Object = HttpRuntime.Cache(GenKey)
        If cur IsNot Nothing Then gen = CInt(cur)
        HttpRuntime.Cache.Insert(GenKey, gen + 1, Nothing, Cache.NoAbsoluteExpiration, Cache.NoSlidingExpiration, CacheItemPriority.NotRemovable, Nothing)
    End Sub
End Class
