Imports System
Imports System.Data
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Data.Filtering
Imports DBAccess.DBAccess
Imports DevExpress.Web.Export
Imports System.Threading
Imports System.Drawing.Printing
Imports System.Globalization
Partial Class Reports_RP_PurchaseRatehistory
    Inherits System.Web.UI.Page
    Dim strparam As String
    Dim dbac As New DBAccess.DBAccess
    Dim dsItemlist As New DataSet
    Dim modRights As New ModuleRights
    Dim dsRights As DataSet
    Dim ostrdateTime As String
    Dim strSQL As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
            lblerrmsg.Text = ""
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            Me.btnSearch.Attributes.Add("OnClick", "return fnFromToDateCompareValidate();")


            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")

            sb_ModuleDet()

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            sb_Rights()
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            If Not Page.IsPostBack Then
                SetDefaultDate()
            Else
                If Not Session("DS_PurchaseRateHis") Is Nothing Then
                    sb_LoadReport()
                End If

            End If
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlItem.UsrCtrlText = hiditem.Value
            usrctrlItem.UsrCtrl_AcceptChanges()

            'If hidPartNumber.Value <> "" Then
            '    Me.usrctrlItem.UsrCtrlEnabled = False
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'Else
            '    usrctrlItem.UsrCtrlEnabled = True
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Private Sub sb_LoadReport()
        Try

            If Not Session("DS_PurchaseRateHis") Is Nothing Then
                gvwItems.DataSource = Session("DS_PurchaseRateHis")
                gvwItems.DataBind()

            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub FillDataSet()
        Try
            Session("DS_PurchaseRateHis") = Nothing
            Dim intfromFinYear As Integer = CDate(txtDateFrom.Value).Year
            Dim inttoFinYear As Integer = CDate(txtDateTo.Value).Year
            Dim intFromDateMon As Integer = CDate(txtDateFrom.Value).Month
            Dim intTODateMon As Integer = CDate(txtDateTo.Value).Month
            If intFromDateMon <= 3 Then
                intfromFinYear = intfromFinYear - 1
            End If
            If intTODateMon <= 3 Then
                inttoFinYear = inttoFinYear - 1
            End If


            Dim intYearDiff As Integer = inttoFinYear - intfromFinYear
            Dim intIndex As Integer
            For intIndex = 0 To intYearDiff
                strparam = ""
                strparam = dbac.fn_concat("FinYear", EnumDbtype.DbTypeInteger, intfromFinYear + intIndex, 1)
                strparam &= dbac.fn_concat("FromDate", EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)
                strparam &= dbac.fn_concat("ToDate", EnumDbtype.DbTypeDBDate, txtDateTo.Value, 1)
                strparam &= dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hidItemId.Value, 1)
                strparam &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Me.hiditem.Value, 0)
                strSQL = "RP_S_10068_ItePurchaseRateHistory"
                dbac.fn_ReportDataSet(strSQL, strparam, dsItemlist, "ItemReport", 500)
                If ((intfromFinYear + intIndex) = CInt(Session("FinYear"))) Then
                    Exit For
                End If
            Next

            If Not dsItemlist Is Nothing Then
                If dsItemlist.Tables.Count > 0 Then
                    Session("DS_PurchaseRateHis") = dsItemlist
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            'If hidPartNumber.Value <> "" Then
            '    Me.usrctrlItem.UsrCtrlEnabled = False
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'Else
            '    usrctrlItem.UsrCtrlEnabled = True
            '    Me.usrctrlItem.UsrCtrl_AcceptChanges()
            'End If
            Call FillDataSet()
            sb_LoadReport()
            sb_LoadReportClear()

            For Each column As GridViewColumn In gvwItems.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwItems.VisibleRowCount - 1
                        Dim value As Object = gvwItems.GetRowValues(inti, col.FieldName)
                        If value IsNot Nothing Then
                            If Not TypeOf value Is DBNull Then
                                If TypeOf value Is String Then
                                    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                    Exit For
                                Else
                                    Exit For
                                End If
                            End If
                        Else
                            Exit For
                        End If
                    Next
                End If
            Next

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            Session("DS_PurchaseRateHis") = Nothing
            gvwItems.DataSource = Nothing
            gvwItems.DataBind()
            'Call FillDataSet()
            'sb_LoadReport()
            cboExport.SelectedValue = "-1"
            sb_LoadReportClear()
            SetDefaultDate()
            hiditem.Value = ""
            hidPartNumber.Value = ""
            hidItemId.Value = ""
            usrctrlItem.UsrCtrlEnabled = True
            Me.usrctrlItem.UsrCtrl_AcceptChanges()
            usrctrlPartNumber.UsrCtrlText = hidPartNumber.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            usrctrlItem.UsrCtrlText = hiditem.Value
            usrctrlItem.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASERATEHISTORY
            Dim strpath = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_Rights()
        Try
            If (dsRights.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsRights.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsRights.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsRights.Tables("ModulesUserRights1").Rows.Count = 0 And dsRights.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_LoadReportClear()
        Try


            gvwItems.DetailRows.CollapseAllRows()
            gvwItems.FilterEnabled = False
            gvwItems.FilterExpression = ""
            Dim i As Integer
            For i = 0 To gvwItems.Columns.Count - 1
                gvwItems.UnGroup(gvwItems.Columns(i))
            Next
            For i = 0 To gvwItems.Columns.Count - 1
                gvwItems.Columns(i).Visible = True
                gvwItems.Columns(i).VisibleIndex = i
            Next

            gvwItems.PageIndex = 0

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub gvwItems_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwItems.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If

            Dim HiIn As CultureInfo = New CultureInfo("hi-In")


            If e.Value Is DBNull.Value Then

                If e.Column.FieldName = "Rate" Then
                End If
            Else
                If e.Column.FieldName = "Rate" Then
                    Dim Price As Decimal
                    Price = Convert.ToDecimal(e.Value)
                    Dim Pre As Int16
                    Pre = Price.ToString.IndexOf(".") + 1
                    If e.Value = "0" Then
                        e.DisplayText = "0.00"
                    ElseIf e.Value.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                        e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", Price)
                    Else
                        If e.Value.ToString.Substring(Pre + 1) = "0" Or e.Value.ToString.Substring(Pre + 1) = "" Then
                            e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", Price)
                        Else
                            e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", Price)
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
        End Try

    End Sub
    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click

        Try
            Dim strSubscriber As String = ""
            Dim Strheading As String = ""
            Dim strReportName As String = ""
            Dim StrFilter As String = ""
            Dim dsNew As New System.Data.DataSet
            dsNew = dbac.fn_sp_DataSet("RP_00173_S_PurchaseOrderExportDetail_Devexp", "")

            If dsNew.Tables(0).Rows().Count > 0 Then
                If dsNew.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsNew.Tables(0).Rows(0)("ComanyName")
                End If
                If dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1") & "," & dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") = "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1")
                End If
                If dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City") & "-" & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") = "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City")
                End If
            End If
            strReportName = "Purchase Rate History Report"



            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & StrFilter & " \par\par}"
            gvexport_PurchaseRateHistory.ReportHeader = ReportHeader



            If cboExport.SelectedItem.Value = "1" Then
                gvexport_PurchaseRateHistory.WriteCsvToResponse()
            ElseIf cboExport.SelectedItem.Value = "2" Then
                gvexport_PurchaseRateHistory.Landscape = True
                gvexport_PurchaseRateHistory.WritePdfToResponse()
            ElseIf cboExport.SelectedItem.Value = "3" Then
                gvexport_PurchaseRateHistory.WriteXlsToResponse()
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gvexport_PurchaseRateHistory.Landscape = True
                gvexport_PurchaseRateHistory.WriteRtfToResponse()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub SetDefaultDate()
        Dim dteTo As Date
        Dim dteFrom As Date

        dteFrom = "1-Apr-" & Session("FinYear")
        If Year(CDate(ostrdateTime)) <> Session("FinYear") Then
            dteTo = "31-Mar-" & Session("FinYear") + 1
        Else
            dteTo = ostrdateTime
        End If

        txtDateFrom.Value = dteFrom.ToString("dd-MMM-yyyy")
        txtDateTo.Value = dteTo.ToString("dd-MMM-yyyy")
    End Sub

End Class