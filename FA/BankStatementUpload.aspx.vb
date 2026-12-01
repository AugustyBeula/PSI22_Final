Imports System.Data
Imports System.Xml
Imports System.Data.OleDb
Imports System.Collections.Generic
'Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Runtime.InteropServices
Imports System.Diagnostics
Imports System.IO
Imports OfficeOpenXml
Imports NPOI.SS.UserModel
Imports NPOI.HSSF.UserModel
Imports NPOI.XSSF.UserModel
Imports System.Globalization

Partial Class FA_BankStatementUpload
    Inherits System.Web.UI.Page
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim dt As DataTable
    Dim ds As New DataSet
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

            strparam = dbac.fn_concat("BasicLedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltBankBook, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_FA_1060_S_BankLedgerBinding", strparam, "BankLedgers")
            If Not Page.IsPostBack Then
                pnlStatement.Style.Add("display", "none")
                Session("BankStmtDT") = Nothing
                dbac.sb_SelectInAssign_SI(cboBankLedger, "Name", "FA_LedgerID", ds.Tables("BankLedgers"))
                LoadVoucherTypes()
                BindGridData()
                pnladdclear.Style.Add("display", "none")
                pnlBL.Style.Add("display", "none")
                cboBankLedger.Style.Add("display", "none")
                pnlup.Style.Add("display", "table-cell")
                sb_ModuleDet()
                sb_Rights()
            Else
                If Session("BankStmtDT") Is Nothing Then
                    pnlStatement.Style.Add("display", "none")
                Else
                    BindGridData()
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.BankStatement
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    End Sub

    Protected Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If

            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    If ds.Tables("ModulesUserRights2").Rows(0)("NEW") = 0 Then
                        btnSave.Visible = False
                        btnClear.Visible = False
                    Else
                        btnSave.Visible = True
                        btnClear.Visible = True
                    End If
                    If ds.Tables("ModulesUserRights2").Rows(0)("NEW") = 0 Then
                        If ds.Tables("ModulesUserRights2").Rows(0)("VIEW") = 0 Then
                            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnUpload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpload.Click
        Try

            lblFileErrMsg.Text = ""
            Upnlmsg.Update()

            If FileBnkStmtUpload.HasFile = False Then
                lblFileErrMsg.Text = "File not found"
                Upnlmsg.Update()
                Exit Sub
            End If

            Dim fileExt As String = Path.GetExtension(FileBnkStmtUpload.FileName).ToLower()

            If fileExt <> ".xls" AndAlso fileExt <> ".xlsx" Then
                lblFileErrMsg.Text = "Only Excel files (.xls, .xlsx) are allowed."
                Upnlmsg.Update()
                Exit Sub
            End If

            Dim fileName As String = Path.GetFileName(FileBnkStmtUpload.FileName)

            Dim filePath As String = Server.MapPath("~/Temp/" & fileName)
            FileBnkStmtUpload.SaveAs(filePath)

            Dim newDt As DataTable = ReadExcel(filePath)
            If newDt Is Nothing OrElse newDt.Rows.Count = 0 Then
                lblFileErrMsg.Text = "No data found in Excel."
                Upnlmsg.Update()
                Exit Sub
            End If

            RemoveExcelDummyColumns(newDt)

            fileName = Path.GetFileNameWithoutExtension(FileBnkStmtUpload.FileName).Trim()

            Dim parts() As String = fileName.Split("_"c)

            If parts.Length < 2 Then
                lblFileErrMsg.Text = "Invalid File Name Format "
                Upnlmsg.Update()
                Exit Sub
            End If

            hidAccountNo.Value = parts(1).Trim()

            Dim dsTemplate As New DataSet

            strparam = dbac.fn_concat("AccountNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidAccountNo.Value, 0)

            dbac.fn_ReportDataSet("USP_S_50089_BankStatementTemplate", strparam, dsTemplate, "dtTemplate")

            If Not dsTemplate Is Nothing Then
                If dsTemplate.Tables.Count > 0 Then
                    If dsTemplate.Tables("dtTemplate").Rows.Count > 0 Then
                        hidDateTxt.Value = dsTemplate.Tables("dtTemplate").Rows(0)("Date")
                        hidRefTxt.Value = dsTemplate.Tables("dtTemplate").Rows(0)("Reference")
                        hidRemTxt.Value = dsTemplate.Tables("dtTemplate").Rows(0)("Remarks")
                        hidDebitTxt.Value = dsTemplate.Tables("dtTemplate").Rows(0)("Debit")
                        hidCreditTxt.Value = dsTemplate.Tables("dtTemplate").Rows(0)("Credit")
                        hidBalTxt.Value = dsTemplate.Tables("dtTemplate").Rows(0)("Balance")
                        'hidBankLedger.Value = dsTemplate.Tables("dtTemplate").Rows(0)("BankLedegrID")
                        Dim SelectIndex As Integer = 0
                        If dsTemplate.Tables("dtTemplate").Rows(0)("BankLedegrID") > 0 Then
                            For Each item As ListItem In cboBankLedger.Items
                                Dim value() As String = item.Value.Split(":")
                                SelectIndex += 1
                                If value(0) = dsTemplate.Tables("dtTemplate").Rows(0)("BankLedegrID") Then
                                    cboBankLedger.SelectedIndex = SelectIndex - 1
                                    'cboBankLedger.SelectedItem.Value = dsTemplate.Tables("dtTemplate").Rows(0)("BankLedegrID")
                                    'cboBankLedger.SelectedItem.Text = dsTemplate.Tables("dtTemplate").Rows(0)("BankLedger")
                                End If
                            Next

                            'For inti = 0 To cboBankLedger.Items.Count - 1
                            '    Dim value() As String = cboBankLedger.Items(inti).Value.Split(":")
                            '    If value(0) = dsTemplate.Tables("dtTemplate").Rows(0)("BankLedegrID") Then
                            '        cboBankLedger.SelectedItem.Value = dsTemplate.Tables("dtTemplate").Rows(0)("BankLedegrID")
                            '        cboBankLedger.SelectedItem.Text = dsTemplate.Tables("dtTemplate").Rows(0)("BankLedger")
                            '    End If
                            'Next
                            'dbac.sb_SelectIn_AddList(cboBankLedger, dsTemplate.Tables("dtTemplate").Rows(0)("BankLedger"), dsTemplate.Tables("dtTemplate").Rows(0)("BankLedegrID"))

                        End If
                    Else
                        lblFileErrMsg.Text = "Need To Add Account Details In Table"
                        Upnlmsg.Update()
                        Exit Sub
                    End If
                End If
            End If

            Session("BankStmtDT") = newDt
            BindGridData()

            If grdStatement.PageCount > 0 Then
                pnlStatement.Style.Add("display", "table-cell")
                FileBnkStmtUpload.Style.Add("display", "none")
                pnlup.Style.Add("display", "none")
                'btnSave.Style.Add("display", "table-cell")
                'btnClear.Style.Add("display", "table-cell")
                'Upnladdclear.Update()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ShowPanel", "document.getElementById('" & pnladdclear.ClientID & "').style.display='block';", True)
                pnlBL.Style.Add("display", "table-cell")
                cboBankLedger.Style.Add("display", "table-cell")
            End If

        Catch ex As Exception
            lblFileErrMsg.Text = "Error: " & ex.Message
            Upnlmsg.Update()
            System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), ex.Message & vbCrLf)
        End Try
    End Sub

    Private Function ReadExcel(filePath As String) As DataTable

        Try

            Dim dt As New DataTable()

            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read)

                Dim wb As IWorkbook
                If Path.GetExtension(filePath).ToLower() = ".xls" Then
                    wb = New HSSFWorkbook(fs)
                Else
                    wb = New XSSFWorkbook(fs)
                End If

                Dim sheet = wb.GetSheetAt(0)
                Dim headerRow = sheet.GetRow(0)

                For i = 0 To headerRow.LastCellNum - 1
                    dt.Columns.Add(headerRow.GetCell(i).ToString().Trim())
                Next

                For i = 1 To sheet.LastRowNum
                    Dim row = sheet.GetRow(i)
                    If row Is Nothing Then Continue For

                    Dim dr = dt.NewRow()
                    Dim hasData As Boolean = False   ' 👈 ADD THIS

                    For j = 0 To headerRow.LastCellNum - 1
                        If row.GetCell(j) IsNot Nothing Then
                            Dim value As String = row.GetCell(j).ToString().Trim()
                            If value <> "" Then
                                dr(j) = value
                                hasData = True       ' 👈 MARK ROW AS VALID
                            End If
                        End If
                    Next

                    ' 👇 ADD ROW ONLY IF IT HAS DATA
                    If hasData Then
                        dt.Rows.Add(dr)
                    End If
                Next

            End Using

            Return dt

        Catch ex As Exception

        End Try

    End Function

    Private Function MergeDataTables(dt1 As DataTable, dt2 As DataTable) As DataTable
        ' Ensure dt1 has all columns from dt2
        For Each col As DataColumn In dt2.Columns
            If Not dt1.Columns.Contains(col.ColumnName) Then
                dt1.Columns.Add(col.ColumnName)
            End If
        Next

        ' Add rows from dt2 into dt1
        For Each dr2 As DataRow In dt2.Rows
            Dim newRow As DataRow = dt1.NewRow()
            For Each col As DataColumn In dt2.Columns
                newRow(col.ColumnName) = dr2(col.ColumnName)
            Next
            dt1.Rows.Add(newRow)
        Next

        Return dt1
    End Function

    Private Sub RemoveExcelDummyColumns(dt As DataTable)

        Dim colsToRemove As New List(Of DataColumn)

        For Each col As DataColumn In dt.Columns
            Dim colName As String = col.ColumnName.Trim()
            If colName = "" _
               OrElse colName.StartsWith("Column", StringComparison.OrdinalIgnoreCase) _
               OrElse System.Text.RegularExpressions.Regex.IsMatch(colName, "^F\d+$") Then
                colsToRemove.Add(col)
            End If
        Next
        For Each col As DataColumn In colsToRemove
            dt.Columns.Remove(col)
        Next

    End Sub

    Protected Sub CheckGridViewDuplicates()

        If grdStatement.Rows.Count > 0 Then
            Dim duplicateFound As Boolean = False
            Dim dict As New Dictionary(Of String, Integer)()

            ' Loop through GridView rows
            For Each row As GridViewRow In grdStatement.Rows
                ' Build a combined string of all cell values for that row
                Dim rowKey As String = ""
                For Each cell As TableCell In row.Cells
                    rowKey &= cell.Text.Trim() & "|"
                Next

                ' Check if this combination already exists
                If dict.ContainsKey(rowKey) Then
                    dict(rowKey) += 1
                    duplicateFound = True
                    ' Highlight duplicate row
                    row.BackColor = System.Drawing.Color.Yellow
                Else
                    dict.Add(rowKey, 1)
                End If
            Next

            If duplicateFound Then
                lblFileErrMsg.Text = "Duplicate rows found and highlighted."
                Upnlmsg.Update()
            End If
        End If

    End Sub

    Private Sub LoadVoucherTypes()

        Dim ArSQL1 As New ArrayList()
        Dim ArParam1 As New ArrayList()
        Dim ArTblNm1 As New ArrayList()

        Dim strparam As String = ""

        ArSQL1.Add("sp_FA_01072_S_VoucherTypes")
        ArParam1.Add(strparam)
        ArTblNm1.Add("VoucherTypes")

        Dim ds As DataSet = dbac.fn_sp_DataSetTblNm(ArSQL1, ArParam1, ArTblNm1)

        Session("VoucherTypesDT") = ds.Tables("VoucherTypes")

    End Sub

    Protected Sub grdStatement_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        Try

            If e.Row.RowType = DataControlRowType.Header Then
                Dim thSNo As New TableHeaderCell()
                thSNo.Text = "S.No"
                thSNo.Width = Unit.Pixel(50)
                thSNo.HorizontalAlign = HorizontalAlign.Center
                thSNo.CssClass = "freeze-col-1"
                e.Row.Cells.AddAt(0, thSNo)
                Dim thType As New TableHeaderCell
                thType.Text = "Type"
                thType.CssClass = "freeze-col-2"
                e.Row.Cells.Add(thType)
                Dim th As New TableHeaderCell()
                th.Text = "Ledger Name"
                th.CssClass = "freeze-col-3"
                e.Row.Cells.Add(th)
                Dim thVCType As New TableHeaderCell
                thVCType.Text = "Voucher Type"
                e.Row.Cells.Add(thVCType)
                Dim thVNo As New TableHeaderCell
                thVNo.Text = "V.No"
                thVNo.Visible = _showVoucherInfo
                e.Row.Cells.Add(thVNo)
                Dim thCreatedBy As New TableHeaderCell
                thCreatedBy.Text = "CreatedBy"
                thCreatedBy.Visible = _showVoucherInfo
                e.Row.Cells.Add(thCreatedBy)
                thCreatedBy.Style("white-space") = "nowrap"
                thCreatedBy.Style("width") = "auto"
            End If

            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim tdSNo As New TableCell()
                tdSNo.Width = Unit.Pixel(50)
                tdSNo.HorizontalAlign = HorizontalAlign.Center
                tdSNo.Text = (grdStatement.PageIndex * grdStatement.PageSize + e.Row.RowIndex + 1).ToString()
                tdSNo.CssClass = "freeze-col-1"
                e.Row.Cells.AddAt(0, tdSNo)

                Dim tdType As New TableCell()
                Dim cboType As New DropDownList()
                cboType.ID = "cboType_" & e.Row.RowIndex
                cboType.Width = Unit.Pixel(70)
                Dim lstACT As ListItem
                lstACT = New ListItem("CR", "1")
                cboType.Items.Add(lstACT)
                lstACT = New ListItem("DB", "2")
                cboType.Items.Add(lstACT)
                cboType.Items.Insert(0, New ListItem("Select", "0"))
                cboType.Attributes.Add("onchange", "fnTypeChange(" & e.Row.RowIndex & ")")
                tdType.CssClass = "freeze-col-2"
                tdType.Controls.Add(cboType)
                e.Row.Cells.Add(tdType)

                Dim tdLedger As New TableCell()
                Dim ctrl As Control = Page.LoadControl("~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx")
                Dim ledgerCtrl As Usr_Ctrl_SearchListVer2 = CType(ctrl, Usr_Ctrl_SearchListVer2)
                ledgerCtrl.ID = "usrctrlLedger_" & e.Row.RowIndex
                ledgerCtrl.WebServiceName = "VoucherService"
                ledgerCtrl.WebFunctionName = "GetLedgerBankStatementSearch"
                ledgerCtrl.ValidateJsFn = "fnvalidLedger(" & e.Row.RowIndex & ")"
                ledgerCtrl.ItemSelectedJsFn = "fnselectLedger(" & e.Row.RowIndex & ")"
                ledgerCtrl.DelayTime = 250
                ledgerCtrl.ListHeight = 75
                ledgerCtrl.UsrCtrlWidth = 255
                tdLedger.CssClass = "freeze-col-3"
                tdLedger.Controls.Add(ledgerCtrl)
                e.Row.Cells.Add(tdLedger)

                Dim tdVCType As New TableCell()
                Dim cboVoucherType As New DropDownList()
                Dim dtVoucher As DataTable = CType(Session("VoucherTypesDT"), DataTable)
                Dim dtNew As DataTable = dtVoucher.Clone()
                For Each row As DataRow In dtVoucher.Rows
                    Dim newRow As DataRow = dtNew.NewRow()
                    newRow("Name") = row("Name").ToString()
                    Dim idVal As String = row("FA_VoucherTypeID").ToString()
                    newRow("FA_VoucherTypeID") = idVal.Split(":"c)(0)
                    dtNew.Rows.Add(newRow)
                Next
                cboVoucherType.ID = "cboVoucherType_" & e.Row.RowIndex
                cboVoucherType.Width = Unit.Pixel(80)
                If dtNew IsNot Nothing Then
                    cboVoucherType.DataSource = dtNew
                    cboVoucherType.DataTextField = "Name"
                    cboVoucherType.DataValueField = "FA_VoucherTypeID"
                    cboVoucherType.DataBind()
                End If
                cboVoucherType.Items.Insert(0, New ListItem("Select", "-1"))
                tdVCType.Controls.Add(cboVoucherType)
                e.Row.Cells.Add(tdVCType)

                Dim tdVNo As New TableCell()
                Dim lblVNo As New Label()
                lblVNo.ID = "lblVNo_" & e.Row.RowIndex
                lblVNo.Width = Unit.Pixel(80)
                lblVNo.Visible = False
                tdVNo.Controls.Add(lblVNo)
                'e.Row.Cells.Add(tdVNo)

                Dim lnkVNo As New HyperLink()
                lnkVNo.ID = "lnkVNo_" & e.Row.RowIndex
                lnkVNo.Width = Unit.Pixel(80)
                lnkVNo.Visible = False
                tdVNo.Controls.Add(lnkVNo)
                e.Row.Cells.Add(tdVNo)

                Dim tdCreatedBy As New TableCell()
                Dim lblCreatedBy As New Label()
                lblCreatedBy.ID = "lblCreatedBy_" & e.Row.RowIndex
                'lblCreatedBy.Width = Unit.Pixel(80)
                lblCreatedBy.Visible = False
                tdCreatedBy.Controls.Add(lblCreatedBy)
                e.Row.Cells.Add(tdCreatedBy)

                Dim drv As DataRowView = CType(e.Row.DataItem, DataRowView)

                Dim strparam As String = ""
                Dim dsBank As DataSet
                Dim dblAmount As Decimal = 0.0

                'Dim dt As DateTime
                'dt = DateTime.ParseExact(drv("Date"), "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
                'drv("Date") = dt.ToString("dd-MMM-yyyy")

                Dim dt As DateTime
                Dim dateStr As String = ""

                If drv.Row.Table.Columns.Contains(hidDateTxt.Value) Then
                    dateStr = drv(hidDateTxt.Value).ToString()
                End If

                If Not DateTime.TryParseExact(dateStr, "dd-MMM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, dt) Then
                    dt = dateStr
                    If drv.Row.Table.Columns.Contains(hidDateTxt.Value) Then
                        drv(hidDateTxt.Value) = dt.ToString("dd-MMM-yyyy")
                        Dim colDate As Integer = drv.DataView.Table.Columns(hidDateTxt.Value).Ordinal
                        e.Row.Cells(colDate + 1).Text = dt.ToString("dd-MMM-yyyy")
                    End If
                End If

                Dim culture As New System.Globalization.CultureInfo("en-IN")

                If drv.Row.Table.Columns.Contains(hidCreditTxt.Value) Then
                    If drv(hidCreditTxt.Value) IsNot DBNull.Value Then
                        Dim colDep As Integer = drv.DataView.Table.Columns(hidCreditTxt.Value).Ordinal
                        'e.Row.Cells(colDep + 1).Text = Convert.ToDecimal(drv("Deposits")).ToString("N2", culture)
                        Dim value As String = drv(hidCreditTxt.Value).ToString().Trim()
                        If dblAmount <= 0 Then
                            dblAmount = value
                        End If
                        Dim depAmt As Decimal
                        If Decimal.TryParse(value, depAmt) Then
                            e.Row.Cells(colDep + 1).Text = depAmt.ToString("N2", culture)
                        End If
                    End If
                End If

                If drv.Row.Table.Columns.Contains(hidDebitTxt.Value) Then
                    If drv(hidDebitTxt.Value) IsNot DBNull.Value Then
                        Dim colWith As Integer = drv.DataView.Table.Columns(hidDebitTxt.Value).Ordinal
                        'e.Row.Cells(colWith + 1).Text = Convert.ToDecimal(drv("Withdrawals")).ToString("N2", culture)
                        Dim value As String = drv(hidDebitTxt.Value).ToString().Trim()
                        If dblAmount <= 0 Then
                            dblAmount = value
                        End If
                        Dim withAmt As Decimal
                        If Decimal.TryParse(value, withAmt) Then
                            e.Row.Cells(colWith + 1).Text = withAmt.ToString("N2", culture)
                        End If
                    End If
                End If

                If drv.Row.Table.Columns.Contains(hidBalTxt.Value) Then
                    Dim colBal As Integer = drv.DataView.Table.Columns(hidBalTxt.Value).Ordinal
                    e.Row.Cells(colBal + 1).Text = Convert.ToDecimal(drv(hidBalTxt.Value)).ToString("N2", culture)
                End If

                If drv.Row.Table.Columns.Contains(hidDateTxt.Value) Then
                    strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, drv(hidDateTxt.Value), 1)
                End If

                If drv.Row.Table.Columns.Contains(hidRefTxt.Value) Then
                    If drv(hidRefTxt.Value) IsNot DBNull.Value Then
                        strparam &= dbac.fn_concat("TransID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Regex.Replace(drv(hidRefTxt.Value).ToString(), "\s+", " ").Trim(), 1)
                    Else
                        strparam &= dbac.fn_concat("TransID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    End If
                End If

                If drv.Row.Table.Columns.Contains(hidRemTxt.Value) Then
                    If drv(hidRemTxt.Value) IsNot DBNull.Value Then
                        strparam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drv(hidRemTxt.Value), 1)
                    Else
                        strparam &= dbac.fn_concat("Remarks", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    End If
                End If

                strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblAmount, 1)


                If drv.Row.Table.Columns.Contains(hidDebitTxt.Value) Then
                    If drv(hidDebitTxt.Value) IsNot DBNull.Value Then
                        If drv(hidDebitTxt.Value) > 0 Then
                            strparam &= dbac.fn_concat("TypeID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, 2, 0)
                        Else
                            strparam &= dbac.fn_concat("TypeID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, 1, 0)
                        End If
                    Else
                        strparam &= dbac.fn_concat("TypeID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, 1, 0)
                    End If
                End If

                dsBank = dbac.fn_sp_DataSetTblNm("USP_S_50088_BankStatement", strparam, "Bank")

                If dsBank IsNot Nothing AndAlso dsBank.Tables.Count > 0 AndAlso dsBank.Tables(0).Rows.Count > 0 Then
                    e.Row.BackColor = System.Drawing.Color.MistyRose
                    e.Row.ForeColor = System.Drawing.Color.DarkRed

                    _showVoucherInfo = True

                    'lblVNo.Visible = True
                    lblCreatedBy.Visible = True

                    'lblVNo.Text = dsBank.Tables(0).Rows(0)("No").ToString()

                    lnkVNo.Visible = True
                    tdVNo.HorizontalAlign = HorizontalAlign.Center
                    lnkVNo.Text = dsBank.Tables(0).Rows(0)("No").ToString()
                    lnkVNo.NavigateUrl = "~/FA/TN_Voucher.aspx?FA_VFlag=1&id=" & dsBank.Tables(0).Rows(0)("FA_VoucherID").ToString()
                    lnkVNo.Target = "_blank"
                    lblCreatedBy.Text = dsBank.Tables(0).Rows(0)("Executive")
                    cboVoucherType.SelectedValue = dsBank.Tables(0).Rows(0)("FA_VoucherTypeID")
                    Dim LedgerID() As String
                    If ledgerCtrl IsNot Nothing Then
                        ledgerCtrl.UsrCtrlEnabled = False
                        LedgerID = dsBank.Tables(0).Rows(0)("FA_LedgerID").ToString.Split(":")
                        ledgerCtrl.UsrCtrlValue = LedgerID(0)
                        ledgerCtrl.UsrCtrlText = LedgerID(1)
                        ledgerCtrl.UsrCtrl_AcceptChanges()
                    End If

                End If

            End If

        Catch ex As Exception

        End Try

    End Sub

    Private _showVoucherInfo As Boolean = False
    'Private Sub CreateGridColumns(dt As DataTable)

    '    grdStatement.Columns.Clear()

    '    For Each col As DataColumn In dt.Columns
    '        Dim tf As New TemplateField()
    '        tf.HeaderText = col.ColumnName
    '        tf.ItemTemplate = New GridViewLabelTemplate(col.ColumnName)
    '        grdStatement.Columns.Add(tf)
    '    Next

    '    Dim ledgerField As New TemplateField()
    '    ledgerField.HeaderText = "Ledger Name"
    '    ledgerField.ItemTemplate = New LedgerControlTemplate()
    '    grdStatement.Columns.Add(ledgerField)

    'End Sub

    Private Sub BindGridData()
        dt = Session("BankStmtDT")
        grdStatement.DataSource = CType(Session("BankStmtDT"), DataTable)
        grdStatement.DataBind()

        'CheckGridViewDuplicates()
    End Sub

    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Try
            lblFileErrMsg.Text = ""
            Upnlmsg.Update()
            pnlStatement.Style.Add("display", "none")
            Session("BankStmtDT") = Nothing
            BindGridData()
            FileBnkStmtUpload.Style.Add("display", "table-cell")
            cboBankLedger.SelectedValue = "-1"
            pnlup.Style.Add("display", "table-cell")
            pnladdclear.Style.Add("display", "none")
            grdStatement.Enabled = True
            hidAccountNo.Value = ""
            hidDateTxt.Value = ""
            hidRefTxt.Value = ""
            hidRemTxt.Value = ""
            hidDebitTxt.Value = ""
            hidCreditTxt.Value = ""
            hidBalTxt.Value = ""
            Upnlhid.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim dt As DataTable = CType(Session("BankStmtDT"), DataTable)

            If grdStatement.Rows.Count > 0 Then

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                Dim isError As Boolean = False
                Dim strretval As String = ""

                For Each row As GridViewRow In grdStatement.Rows
                    Dim dr As DataRow = dt.Rows(row.RowIndex)

                    Dim cboType As DropDownList = CType(row.FindControl("cboType_" & row.RowIndex), DropDownList)

                    Dim ledgerCtrl As Usr_Ctrl_SearchListVer2 = CType(row.FindControl("usrctrlLedger_" & row.RowIndex), Usr_Ctrl_SearchListVer2)

                    Dim cboVoucherType As DropDownList = CType(row.FindControl("cboVoucherType_" & row.RowIndex), DropDownList)

                    Dim LedgerID() As String = ledgerCtrl.UsrCtrlValue.Split(":")

                    If ledgerCtrl Is Nothing OrElse LedgerID(0) = "" Then Continue For

                    Dim StrDate As String = ""

                    If dr.Table.Columns.Contains(hidDateTxt.Value) Then
                        StrDate = dr(hidDateTxt.Value).ToString()
                    End If

                    Dim StrRef As String = ""

                    If dr.Table.Columns.Contains(hidRefTxt.Value) Then
                        If dr(hidRefTxt.Value) Is DBNull.Value Then
                            StrRef = ""
                        Else
                            StrRef = Regex.Replace(dr(hidRefTxt.Value).ToString(), "\s+", " ").Trim()
                        End If
                    End If

                    Dim StrRemarks As String = ""

                    If dr.Table.Columns.Contains(hidRemTxt.Value) Then
                        StrRemarks = dr(hidRemTxt.Value)
                    End If

                    Dim deposit As Decimal = 0
                    Dim withdrawal As Decimal = 0

                    If dr.Table.Columns.Contains(hidCreditTxt.Value) Then
                        Decimal.TryParse(Convert.ToString(dr(hidCreditTxt.Value)), deposit)
                    End If

                    If dr.Table.Columns.Contains(hidDebitTxt.Value) Then
                        Decimal.TryParse(Convert.ToString(dr(hidDebitTxt.Value)), withdrawal)
                    End If

                    Dim amount As Decimal = If(deposit > 0, deposit, withdrawal)
                    If amount = 0 Then Continue For

                    Dim tranType As String = If(deposit > 0, "CR", "DB")

                    If LedgerID.Length > 1 Then
                        SaveVoucherForRow(cboType.SelectedValue, LedgerID(0), LedgerID(2), amount, cboVoucherType.SelectedValue, StrDate, StrRef, StrRemarks)

                        strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session_FA(ArSQL, arsqlDET, ArParam, ardataDET)

                        If strretval.IndexOf(":") < 1 Then
                            isError = True
                            lblFileErrMsg.Text = strretval
                            Upnlmsg.Update()
                            Exit For
                        End If
                    End If
                    'Dim strretvalSplit() As String = strretval.Split(":")

                    'If strretval.IndexOf(":") >= 1 Then
                    '    dbac.CommitDBTransaction()
                    '    Dim strTraIDNOSplit() As String = strretval.Split(":")
                    '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                    'Else
                    '    lblFileErrMsg.Text = strretval
                    '    Upnlmsg.Update()
                    'End If
                Next

                If isError Then
                    dbac.RollbackDBTransaction()
                Else
                    dbac.CommitDBTransaction()
                    Dim strTraIDNOSplit() As String = strretval.Split(":")
                    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.VOUCHER, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                    lblFileErrMsg.Text = "Bank Statement Added Successfully"
                    Upnlmsg.Update()
                    grdStatement.Enabled = False
                    upnlStatement.Update()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "AddClear",
        "document.getElementById('" & btnSave.ClientID & "').style.display='none'; document.getElementById('" & btnClear.ClientID & "').style.display='table-cell';", True)
                End If

            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            lblFileErrMsg.Text = ex.Message
            Upnlmsg.Update()
        End Try
    End Sub

    Private Sub SaveVoucherForRow(ByVal tranType As Integer, ByVal partyLedgerID As Integer, ByVal PartyBillref As Integer, ByVal amount As Decimal, ByVal VcType As Integer, ByVal Vdate As String, ByVal refNo As String, ByVal narration As String)
        Try
            ArSQL.Clear()
            ArParam.Clear()
            arsqlDET.Clear()
            ardataDET.Clear()

            Dim BankLedger() As String = cboBankLedger.SelectedValue.Split(":")

            Dim bankLedgerID As Integer = BankLedger(0)
            Dim BankBillref As Integer = BankLedger(1)
            Dim voucherDate As Date = Date.Now

            Dim bankAmount As Decimal
            Dim partyAmount As Decimal

            If tranType = 1 Then
                bankAmount = amount
                partyAmount = -amount
            Else
                bankAmount = -amount
                partyAmount = amount
            End If

            Dim dtDet As New DataTable
            dtDet.Columns.Add("LedgerID", GetType(Integer))
            dtDet.Columns.Add("Amount", GetType(Decimal))
            dtDet.Columns.Add("SiblingLedgerID", GetType(Integer))
            dtDet.Columns.Add("BillRef", GetType(Integer))

            dtDet.Rows.Add(bankLedgerID, bankAmount, partyLedgerID, BankBillref)
            dtDet.Rows.Add(partyLedgerID, partyAmount, bankLedgerID, PartyBillref)

            ArSQL.Add("SP_FA_01074_I_Vouchers")
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VcType, 1)
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            'Dim dt As DateTime = DateTime.ParseExact(Vdate, "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)
            'Vdate = dt.ToString("dd-MMM-yyyy")
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Vdate, 1)
            strparam &= dbac.fn_concat("Reference", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, refNo, 1)
            strparam &= dbac.fn_concat("Narration", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, narration, 1)
            strparam &= dbac.fn_concat("External", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, False, 1)
            strparam &= dbac.fn_concat("DetailsCount", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
            strparam &= dbac.fn_concat("AffectsBalance", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
            strparam &= dbac.fn_concat("FromTo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strparam &= dbac.fn_concat("ChequeBank", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strparam &= dbac.fn_concat("ChequeNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strparam &= dbac.fn_concat("ChequeDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            strparam &= dbac.fn_concat("ToBeReconsiled", DBAccess.DBAccess.EnumDbtype.DbTypeBoolean, True, 1)
            strparam &= dbac.fn_concat("ChequeType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            strparam &= dbac.fn_concat("IsImageRequired", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
            strparam &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amount, 1)
            strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArTblNm.Add("VoucherMaster")
            ArParam.Add(strparam)
            Dim partyDetailIndex As Integer = -1

            For i As Integer = 0 To dtDet.Rows.Count - 1
                Dim drDet As DataRow = dtDet.Rows(i)
                ArSQL.Add("SP_FA_01073_IU_VoucherDet")
                strparam = dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                strparam &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drDet("LedgerID"), 1)
                strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, drDet("Amount"), 1)
                strparam &= dbac.fn_concat("Sibling_FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drDet("SiblingLedgerID"), 1)
                strparam &= dbac.fn_concat("SiblingCount", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                ArTblNm.Add("VoucherDetails")
                ArParam.Add(strparam)

                If drDet("BillRef") = 1 Then
                    arsqlDET.Add("USP_20189_IU_BillReference")
                    strparam = dbac.fn_concat("FA_VoucherBRID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strparam &= dbac.fn_concat("FA_RefAgainst", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 4, 1)
                    strparam &= dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    strparam &= dbac.fn_concat("FA_VoucherDetailsID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                    strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drDet("LedgerID"), 1)
                    strparam &= dbac.fn_concat("Ext_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strparam &= dbac.fn_concat("Ext_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    If refNo = "" Then
                        strparam &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "Detautonumid" & "_" & Convert.ToString(drDet("LedgerID")), 1)
                    Else
                        strparam &= dbac.fn_concat("Particulars", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, refNo + "_" & "Detautonumid" & "_" & Convert.ToString(drDet("LedgerID")), 1)
                    End If
                    strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(tranType = 1, -amount, amount), 0)
                    ArTblNm.Add("BillReference")
                    ardataDET.Add(strparam)
                End If

            Next

        Catch ex As Exception
            lblFileErrMsg.Text = ex.Message
            Upnlmsg.Update()
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lblFileErrMsg.Text = ""
        Upnlmsg.Update()
        pnlStatement.Style.Add("display", "none")
        Session("BankStmtDT") = Nothing
        BindGridData()
        upnlStatement.Update()
        FileBnkStmtUpload.Style.Add("display", "table-cell")
        'UpnlfileBnkstmt.Update()
        pnlup.Style.Add("display", "table-cell")
        pnlBL.Style.Add("display", "none")
        pnladdclear.Style.Add("display", "none")
        grdStatement.Enabled = True
        dbac.sb_SelectInAssign_SI(cboBankLedger, "Name", "FA_LedgerID", ds.Tables("BankLedgers"))
        cboBankLedger.SelectedIndex = 0
        hidAccountNo.Value = ""
        hidDateTxt.Value = ""
        hidRefTxt.Value = ""
        hidRemTxt.Value = ""
        hidDebitTxt.Value = ""
        hidCreditTxt.Value = ""
        hidBalTxt.Value = ""
        Upnlhid.Update()
    End Sub

    Protected Sub grdStatement_PreRender(sender As Object, e As EventArgs) Handles grdStatement.PreRender

        If grdStatement.Rows.Count > 0 Then
            grdStatement.UseAccessibleHeader = True
            grdStatement.HeaderRow.TableSection = TableRowSection.TableHeader
        End If

        If grdStatement.HeaderRow Is Nothing Then Exit Sub

        ToggleColumnByHeaderText("V.No", _showVoucherInfo)
        ToggleColumnByHeaderText("CreatedBy", _showVoucherInfo)
    End Sub

    Private Sub ToggleColumnByHeaderText(headerText As String, visible As Boolean)

        ' Header
        For i As Integer = 0 To grdStatement.HeaderRow.Cells.Count - 1
            If grdStatement.HeaderRow.Cells(i).Text.Trim().Equals(headerText, StringComparison.OrdinalIgnoreCase) Then

                grdStatement.HeaderRow.Cells(i).Visible = visible

                ' Data rows
                For Each row As GridViewRow In grdStatement.Rows
                    row.Cells(i).Visible = visible
                Next

                Exit For
            End If
        Next

    End Sub

End Class

'Protected Sub btnUpload_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpload.Click
'    Try

'        If FileBnkStmtUpload.HasFile = False Then
'            lblFileErrMsg.Text = "File not found"
'            Exit Sub
'        End If

'        Dim fileName As String = Path.GetFileName(FileBnkStmtUpload.FileName)
'        Dim filePath As String = Server.MapPath("~/Temp/" & fileName)
'        FileBnkStmtUpload.SaveAs(filePath)

'        'Dim connStr As String =
'        '    "Provider=Microsoft.Jet.OLEDB.4.0;" &
'        '    "Data Source=" & filePath & ";" &
'        '    "Extended Properties='Excel 8.0;HDR=YES;IMEX=1';"

'        'Dim dt As New DataTable()

'        'Using con As New OleDbConnection(connStr)
'        '    con.Open()

'        '    Dim schema As DataTable = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
'        '    Dim sheetName As String = schema.Rows(0)("TABLE_NAME").ToString()

'        '    Dim cmd As New OleDbCommand("SELECT * FROM [" & sheetName & "]", con)
'        '    Dim da As New OleDbDataAdapter(cmd)
'        '    da.Fill(dt)
'        'End Using

'        dt = ReadExcel(filePath)

'        If Not dt Is Nothing Then
'            If dt.Rows.Count > 0 Then
'                RemoveExcelDummyColumns(dt)
'                'CreateGridColumns(dt)
'                Session("BankStmtDT") = dt

'                BindGridData()
'            End If
'        End If

'        If grdStatement.PageCount > 0 Then
'            pnlStatement.Style.Add("display", "table-cell")
'            pnladdclear.Style.Add("display", "table-cell")
'        End If

'    Catch ex As Exception
'        lblFileErrMsg.Text = "Error: " & ex.Message
'        System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogFilePath"), ex.Message & vbCrLf)
'    End Try
'End Sub

