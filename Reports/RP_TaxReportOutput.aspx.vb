Imports System
Imports System.Data
Imports DevExpress.Web
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Data.Filtering
Imports DevExpress.Web.ASPxButton
Imports DBAccess.DBAccess
Imports System.Threading
Imports System.Globalization

Partial Class RP_TaxReportOutput
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ostrdateTime As String
    Dim odteFrom As Date
    Dim odteTo As Date
    Dim ostrTitle As String
    Dim DSTaxReportOutput As DataSet
    Dim modRights As New ModuleRights
    Dim dsRights As DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim bolDrillDown As Boolean = True
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            lblErrMsg.Text = ""

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnDtFrom',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnDtTo',singleClick:false});</SCRIPT>")
            ostrdateTime = dbac.fn_LocalDt(Session("offset"))
            ostrTitle = "VAT Annexure-A2"


            If Not IsPostBack Then
                sb_ModuleDet()
                sb_Rights()

                cboBranch.SelectedValue = Session("BranchID")
                hidButtunStatus.Value = 0
                Call db_loaddropdown()
                SetDefaultDate()
                Ctrl_Enable()
                If Request.QueryString("FromDate") Is Nothing Then
                    bolDrillDown = False
                ElseIf Not IsDate(Request.QueryString("FromDate")) Then
                    bolDrillDown = False
                Else
                    txtDateFrom.Value = Request.QueryString("FromDate")
                End If

                If Request.QueryString("ToDate") Is Nothing Then
                    bolDrillDown = False
                ElseIf Not IsDate(Request.QueryString("ToDate")) Then
                    bolDrillDown = False
                Else
                    txtDateTo.Value = Request.QueryString("ToDate")
                End If

                If bolDrillDown Then
                    sb_Load()
                    Ctrl_Enable()
                End If
            Else

                If Val(hidButtunStatus.Value) = 0 Then
                    hidButtunStatus.Value = 0
                    sb_Load()
                    Ctrl_Enable()
                End If
                hidButtunStatus.Value = 0
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub
    Public Sub Ctrl_Enable()
        Try
            Dim alSQL As ArrayList = New ArrayList()
            Dim alParam As ArrayList = New ArrayList()
            Dim alTblNm As ArrayList = New ArrayList()
            Dim dsCombos As DataSet
            Dim stlparam As String = ""
            Dim ddltaxarea As String = ""

            stlparam = dbac.fn_concat("@ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            alSQL.Add("SP_10924_S_ExeBranchWithTaxArea")
            alParam.Add(stlparam)
            alTblNm.Add("BranchRights")
            dsCombos = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            If Not dsCombos Is Nothing Then
                If Not dsCombos.Tables("BranchRights") Is Nothing Then
                    If dsCombos.Tables("BranchRights").Rows.Count > 0 Then
                        cboBranch.Enabled = False
                        ddltaxarea = dsCombos.Tables("BranchRights").Rows(0)("TaxAreaID")
                        ddl_taxarea.SelectedValue = ddltaxarea
                        ddl_taxarea.Enabled = False
                    Else
                        cboBranch.Enabled = True
                        ddl_taxarea.Enabled = True
                    End If
                Else
                    cboBranch.Enabled = True
                    ddl_taxarea.Enabled = True
                End If
            Else
                cboBranch.Enabled = True
                ddl_taxarea.Enabled = True
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub
    Private Sub SetDefaultDate()
        odteFrom = "1-Apr-" & Session("FinYear")

        odteTo = "31-Mar-" & Session("FinYear") + 1

        txtDateFrom.Value = odteFrom.ToString("dd-MMM-yyyy")
        txtDateTo.Value = odteTo.ToString("dd-MMM-yyyy")
    End Sub
    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            Dim lstBrItem As ListItem
            stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_FA_01041_S_Branch", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "Name", "FA_BranchID", ds.Tables(0))
                lstBrItem = cboBranch.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If
            stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_10924_S_GetTaxArea", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(ddl_taxarea, "TaxArea", "TaxAreaID", ds.Tables(0))
                lstBrItem = ddl_taxarea.Items.FindByValue("-1")
                lstBrItem.Text = "All"
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_Load()
        Vatdatasource.SelectParameters("FromDate").DefaultValue = txtDateFrom.Value
        Vatdatasource.SelectParameters("ToDate").DefaultValue = txtDateTo.Value
        Vatdatasource.SelectParameters("TaxAreaId").DefaultValue = ddl_taxarea.SelectedValue
        Vatdatasource.SelectParameters("BranchID").DefaultValue = cboBranch.SelectedValue
        Vatdatasource.SelectParameters("FinYear").DefaultValue = Session("FinYear")
        gvwTaxReportOutput.DataSource = Vatdatasource
        gvwTaxReportOutput.DataBind()
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try

            cboBranch.SelectedValue = Session("BranchID")
            ddl_taxarea.SelectedValue = -1
            SetDefaultDate()
            Ctrl_Enable()
            gvwTaxReportOutput.DataSource = Nothing
            gvwTaxReportOutput.DataBind()
            gvwTaxReportOutput.ClearSort()

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try

            Ctrl_Enable()
            Call sb_Load()

            For Each column As GridViewColumn In gvwTaxReportOutput.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwTaxReportOutput.VisibleRowCount - 1
                        Dim value As Object = gvwTaxReportOutput.GetRowValues(inti, col.FieldName)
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.VATAnnexureA2
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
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
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnExport(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPdfExports.Click
        Try
            If ddl_ExpFormat.SelectedItem.Value = "1" Then
                btn_grdViewExporter.WritePdfToResponse()
            End If

            If ddl_ExpFormat.SelectedItem.Value = "2" Then
                btn_grdViewExporter.WriteXlsToResponse()
            End If
            If ddl_ExpFormat.SelectedItem.Value = "3" Then
                btn_grdViewExporter.WriteRtfToResponse()
            End If
            If ddl_ExpFormat.SelectedItem.Value = "4" Then
                btn_grdViewExporter.WriteCsvToResponse()
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub gvwTaxReportOutput_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwTaxReportOutput.CustomColumnDisplayText
        Try
     
            Dim HiIn As CultureInfo = New CultureInfo("hi-In")
            If e.Column.FieldName = "Sales_Value" Or e.Column.FieldName = "VAT_CST_paid" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                Else
                    If e.Column.FieldName = "Sales_Value" Or e.Column.FieldName = "VAT_CST_paid" Then
                        Dim Price As Decimal
                        Price = Convert.ToDecimal(e.Value)
                        Dim Pre As Int16
                        Pre = e.Value.ToString.IndexOf(".") + 1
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
            End If


            If e.Column.Caption = "serial_no" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
