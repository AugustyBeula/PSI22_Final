Imports System.Data
Imports System.Xml
Imports System.Data.OleDb
Imports System.Collections.Generic
'Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Runtime.InteropServices
Imports System.Diagnostics
Imports System.IO
Partial Class FA_TN_DigitalBillVouching
    Inherits System.Web.UI.Page
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim dt As DataTable
    Dim ds As New DataSet
    Dim dscount As New DataSet
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Dim arsqlDET As New ArrayList()
    Dim ardataDET As New ArrayList()
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            dscount = dbac.fn_sp_DataSetTblNm("USP_S_CountOFFiles", strparam, "FilesCount")
            If Not Page.IsPostBack Then
                'sb_ModuleDet()
                'sb_Rights()
                If Not dscount Is Nothing Then
                    If dscount.Tables("FilesCount").Rows.Count > 0 Then
                        lblBillVouchingCount.Text = dscount.Tables("FilesCount").Rows(0)("BillVouchingCount")
                        lblVoucherApprovals.Text = dscount.Tables("FilesCount").Rows(0)("VoucherApprovalCount")
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    '    Private Sub sb_ModuleDet()
    '        dbac.ModuleId = ModuleRights.ModuleEnumtype.DigitalBillVouching
    '        Dim ArSQL As ArrayList = New ArrayList()
    '        Dim ArParam As ArrayList = New ArrayList()
    '        Dim ArTblNm As ArrayList = New ArrayList()
    '        Dim strparam As String = ""
    '        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
    '        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    '    End Sub

    '    Protected Sub sb_Rights()
    '        Try
    '            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
    '                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
    '                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
    '            End If
    '            If (Session("isSupervisor") = False) Then
    '                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
    '                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
    '                Else                 
    '                    HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
    '                    Dim strRights As String = HidRights.Value
    '                    Dim arRights = strRights.Split("_")
    '                    If (arRights(3).ToLower = "n") Then
    '                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
    '                    End If
    '                End If
    '            End If
    '        Catch ex As Exception

    '        End Try
    '    End Sub
End Class
