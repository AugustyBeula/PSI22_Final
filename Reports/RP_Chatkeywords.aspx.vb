Imports System.Data
Imports DevExpress.Web
Imports DevExpress.Data.Filtering
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Web.Export
Imports DevExpress.XtraGrid
Imports System.Globalization
Partial Class Reports_RP_Chatkeywords
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsCP As New DataSet
    Dim modRights As New ModuleRights
    Dim alstrSQL As String
    Dim strdatetime As String
    Dim dsmR As New DataSet


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            sb_Rights()
            sb_FocusDDL("usrctrlFormReport")
            If Not IsPostBack Then
            ElseIf Not Session("DS_CKW") Is Nothing Then
                sb_LoadReport()
            End If
            If hidFormReportID.Value <> "" Then
                usrctrlFormReport.UsrCtrlValue = hidFormReportID.Value
                usrctrlFormReport.UsrCtrlText = hidFormReport.Value
                usrctrlFormReport.UsrCtrl_AcceptChanges()

            End If
        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlFormReport, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataset()
        Try

            Dim strparam As String = ""

            If hidFormReportID.Value <> "" Then
                strparam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidFormReportID.Value, 0)
            Else
                strparam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
            End If

            dsCP.Clear()

            dsCP = dbac.fn_sp_DataSetTblNm("SP_S_ChatkeywordReport", strparam, "CommonItemPricing")

            If Not dsCP Is Nothing Then
                Session("DS_CKW") = dsCP
            End If
        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try

            If Not Session("DS_CKW") Is Nothing Then
                dsCP = CType(Session("DS_CKW"), DataSet)
            End If

            If Not dsCP Is Nothing Then
                gv_Chatkeywords.DataSource = dsCP
                gv_Chatkeywords.DataBind()

            End If
        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.ChatKeyWords
            Dim strPath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strPath.Substring(strPath.LastIndexOf("/"))
            Dim ArSql As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim ArTblNm As New ArrayList()
            modRights.sb_RightsProc(ArSql, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsmR = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTblNm)
        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_Rights()
        Try
            If (dsmR.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsmR.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsmR.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsmR.Tables("ModulesUserRights1").Rows.Count = 0 And dsmR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
                If (dsmR.Tables("ModulesUserRights1").Rows.Count = 0 And dsmR.Tables("ModulesUserRights2").Rows.Count > 0) Then
                    If (dsmR.Tables("ModulesUserRights2").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If

                If (dsmR.Tables("ModulesUserRights2").Rows.Count = 0 And dsmR.Tables("ModulesUserRights1").Rows.Count > 0) Then
                    If (dsmR.Tables("ModulesUserRights1").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sb_FillDataset()
            sb_LoadReport()
            UpnlgrdMaster.Update()

        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnClear.Click
        Try

            dsCP.Clear()

            gv_Chatkeywords.DataSource = ""
            gv_Chatkeywords.DataBind()
            Dim i As Integer
            For i = 0 To gv_Chatkeywords.Columns.Count - 1
                gv_Chatkeywords.UnGroup(gv_Chatkeywords.Columns(i))
            Next
            gv_Chatkeywords.FilterExpression = ""

            Session("DS_CKW") = Nothing

            usrctrlFormReport.UsrCtrlValue = ""
            usrctrlFormReport.UsrCtrlText = ""
            usrctrlFormReport.UsrCtrl_AcceptChanges()
            hidFormReport.Value = ""
            hidFormReportID.Value = ""
            cboExport.SelectedValue = "1"

        Catch ex As Exception
            lblErrorMessage.Text = ex.Message
        End Try
    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try

            gvExport_PurRegister.GridViewID = "gv_Chatkeywords"
            gvExport_PurRegister.FileName = "ChatKeywords Register"


            If cboExport.SelectedItem.Value = "1" Then
                gvExport_PurRegister.Landscape = True
                gvExport_PurRegister.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gvExport_PurRegister.PageFooter.Right = "[Page # of Pages #]"
                gvExport_PurRegister.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvExport_PurRegister.Landscape = True
                Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                options.SuppressMaxColumnsWarning = True
                options.TextExportMode = TextExportMode.Text
                gvExport_PurRegister.WriteXlsxToResponse(options)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Load(sender As Object, e As EventArgs) Handles btn_Export.Load
        ' Export streams a file to the response, which cannot happen through an async UpdatePanel.
        ' Register the button as a full-postback control (works even though it sits in a nested panel).
        Try : ScriptManager1.RegisterPostBackControl(btn_Export) : Catch : End Try
        'Protected Sub btn_Export_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Load
        Try

            Dim dsPrincipalAddr As New DataSet
            Dim Address As String = ""
            Dim PrincipalAddress As String = ""
            Dim Strheading As String = ""
            Dim str As String = ""
            Dim strName As String = ""
            Dim strReportName As String = ""
            Dim strSubscriber As String = ""
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            dsPrincipalAddr = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
                If dsPrincipalAddr.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("ComanyName")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1") & "," & dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City") & "-" & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "ChatKeywords Register "
            Dim expVno As String
            expVno = ""


            If usrctrlFormReport.UsrCtrlText <> "" Then
                expVno &= " Form/Report Name : " + usrctrlFormReport.UsrCtrlText + ", "
            End If


            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvExport_PurRegister.ReportHeader = ReportHeader

        Catch ex As Exception

        End Try
    End Sub

    Private Sub gv_Chatkeywords_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles gv_Chatkeywords.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleIndex.ToString + 1
        End If

    End Sub
End Class
