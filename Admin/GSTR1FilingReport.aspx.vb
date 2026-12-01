Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls
Imports DBAccess.DBAccess
Imports DevExpress.Web
Imports System.IO
Imports System.Reflection
Imports System.Linq
Imports System.Xml
Imports System.Collections.Generic
Imports Microsoft.Office.Interop
Imports System.Runtime.InteropServices
Imports System.Globalization
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrintingLinks
'Imports Microsoft.Office.Interop.Excel
Imports DevExpress.Web.ASPxRichEdit.Export
Imports DevExpress.SpreadsheetSource.Implementation
Imports System.Data.OleDb
Partial Class Masters_GSTR1FilingReport
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim modRights As New ModuleRights
    Dim strdatime As String
    Dim dsData As New DataSet
    Dim STRDATA As String, ardata As New ArrayList
    Dim arsql As New ArrayList
    Dim ArSQL1 As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim ds As New System.Data.DataSet
    Dim strPath As String = ""
    Dim Exlflag As Integer = 0
    Dim cEF As New clsExcelFormat
    'Dim cEF As New clsExcelFormat
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            modRights.sb_RightsProc(ArSQL1, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL1, ArParam, ArTblNm)
            sb_Rights()
            If Not IsPostBack Then
                loadDropDown()
                'ddlmonth.SelectedIndex = 0
                'cboStates.SelectedIndex = 0
                cboExport.SelectedIndex = 0
                Session("B2B") = Nothing
                Session("B2CL") = Nothing
                Session("B2CS") = Nothing
                Session("EXP") = Nothing
                Session("HSN") = Nothing
                Session("DsData") = Nothing
                Session("HSN(B2B)") = Nothing
                Session("HSN(B2C)") = Nothing
            End If
            GridView1.DataSource = Session("B2B")
            GridView1.DataBind()
            GridView2.DataSource = Session("B2CL")
            GridView2.DataBind()
            GridView3.DataSource = Session("B2CS")
            GridView3.DataBind()
            GridView4.DataSource = Session("EXP")
            GridView4.DataBind()
            GridView5.DataSource = Session("HSN")
            GridView5.DataBind()
            GridView6.DataSource = Session("HSN(B2B)")
            GridView6.DataBind()
            GridView7.DataSource = Session("HSN(B2C)")
            GridView7.DataBind()

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub loadDropDown()
        Try
            Dim ds As New DataSet
            Dim dsmonth As New DataSet
            ds = dbac.fn_sp_DataSet("SP_10944_S_mStates", "")
            dbac.sb_SelectInAssign_SI(cboStates, "StateName", "stateID", ds.Tables(0))
            If cboStates.Items.Count = 2 Then
                cboStates.SelectedIndex = 1
            Else
                cboStates.SelectedIndex = 0
            End If

            Dim strparam As String = ""
            strparam &= dbac.fn_concat("FinYear", EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            dsmonth = dbac.fn_sp_DataSet("SP_20371_S_Month", strparam)
            dbac.sb_SelectInAssign_SI(ddlmonth, "months", "GSTRFiled_Month", dsmonth.Tables(0))
            If ddlmonth.Items.Count = 2 Then
                ddlmonth.SelectedIndex = 1
            Else
                ddlmonth.SelectedIndex = 0
            End If

        Catch ex As Exception

        End Try
    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GSTFilingReport
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_Rights()

        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    If ds.Tables("ModulesUserRights2").Rows(0)("report") = 0 Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Sub FillGrid()
        Dim StateID As Integer = cboStates.SelectedItem.Value
        Dim Month As String = ""
        'If ddlmonth.SelectedValue="1" Then
        '    Month = "Jan"
        'ElseIf ddlmonth.SelectedValue = "2" Then
        '    Month = "Feb"
        'ElseIf ddlmonth.SelectedValue = "3" Then
        '    Month = "Mar"
        'ElseIf ddlmonth.SelectedValue = "4" Then
        '    Month = "Apr"
        'ElseIf ddlmonth.SelectedValue = "5" Then
        '    Month = "May"
        'ElseIf ddlmonth.SelectedValue = "6" Then
        '    Month = "Jun"
        'ElseIf ddlmonth.SelectedValue = "7" Then
        '    Month = "Jul"
        'ElseIf ddlmonth.SelectedValue = "8" Then
        '    Month = "Aug"
        'ElseIf ddlmonth.SelectedValue = "9" Then
        '    Month = "Sep"
        'ElseIf ddlmonth.SelectedValue = "10" Then
        '    Month = "Oct"
        'ElseIf ddlmonth.SelectedValue = "11" Then
        '    Month = "Nov"
        'ElseIf ddlmonth.SelectedValue = "12" Then
        '    Month = "Dec"
        'End If
        Month = ddlmonth.SelectedItem.Value
        Dim strdate As String = "01-" + Month
        'Dim strdate As string = "01-" + Month + "-" + Session("FinYear").ToString
        strSQL = ""
        strparam = ""
        strSQL = "SP_20370_S_GSTFilingReport"
        'strSQL = "SP_20370_S_GSTFilingReport_New"
        strparam &= dbac.fn_concat("Ason", EnumDbtype.DbTypeVarChar, strdate, 1)
        strparam &= dbac.fn_concat("StateID", EnumDbtype.DbTypeInteger, StateID, 0)
        dsData = dbac.fn_sp_DataSet(strSQL, strparam)
        Session("DsData") = dsData




        If Not dsData Is Nothing Then
            If dsData.Tables(6).Rows(0)("NilReturn") = 0 Then
                lbl_NilReturn.Text = "Nil Return Filed"
                Pnl_hideShow.Style.Add("display", "none")
                pnl_export.Style.Add("display", "none")
            Else
                Pnl_hideShow.Style.Add("display", "table-cell")
                pnl_export.Style.Add("display", "table-cell")
                lbl_NilReturn.Text = ""
                Session("B2B") = dsData.Tables(0)
                Session("B2CL") = dsData.Tables(1)
                Session("B2CS") = dsData.Tables(2)
                Session("EXP") = dsData.Tables(3)
                Session("HSN") = dsData.Tables(4)
                Session("HSN(B2B)") = dsData.Tables(7)
                Session("HSN(B2C)") = dsData.Tables(8)
                GridView1.DataSource = dsData.Tables(0)
                GridView1.DataBind()
                GridView2.DataSource = dsData.Tables(1)
                GridView2.DataBind()
                GridView3.DataSource = dsData.Tables(2)
                GridView3.DataBind()
                GridView4.DataSource = dsData.Tables(3)
                GridView4.DataBind()
                GridView5.DataSource = dsData.Tables(4)
                GridView5.DataBind()
                GridView6.DataSource = dsData.Tables(7)
                GridView6.DataBind()
                GridView7.DataSource = dsData.Tables(8)
                GridView7.DataBind()
                If Not dsData.Tables(5) Is Nothing Then
                    Dim b2bValue As String

                    b2bValue = IIf(IsDBNull(dsData.Tables(5).Rows(0)("Taxable Value")), 0, dsData.Tables(5).Rows(0)("Taxable Value"))
                    b2bValue = String.Format(System.Globalization.CultureInfo.CreateSpecificCulture("hi-IN"), "{0:#,0.00}", Convert.ToDouble(b2bValue))

                    'b2bValue = Format(IIf(IsDBNull(dsData.Tables(4).Rows(0)("Taxable Value")), 0, dsData.Tables(4).Rows(0)("Taxable Value")), "#,##,##,##,##,###.##")

                    If b2bValue = "" Then
                        lbl_b2bValue.Text = "0.00"
                    Else
                        lbl_b2bValue.Text = b2bValue
                    End If

                    'lbl_b2bValue.Text = b2bvalue
                    Dim B2CLValue As String
                    'B2CLValue = Format(IIf(IsDBNull(dsData.Tables(4).Rows(1)("Taxable Value")), 0, dsData.Tables(4).Rows(1)("Taxable Value")), "#,##,##,##,##,###.##")
                    B2CLValue = IIf(IsDBNull(dsData.Tables(5).Rows(1)("Taxable Value")), 0, dsData.Tables(5).Rows(1)("Taxable Value"))
                    B2CLValue = String.Format(System.Globalization.CultureInfo.CreateSpecificCulture("hi-IN"), "{0:#,0.00}", Convert.ToDouble(B2CLValue))

                    If B2CLValue = "" Then
                        lbl_B2CLValue.Text = "0.00"
                    Else
                        lbl_B2CLValue.Text = B2CLValue
                    End If
                    'lbl_B2CLValue.Text = B2CLValue
                    Dim B2CSValue As String
                    'B2CSValue = Format(IIf(IsDBNull(dsData.Tables(4).Rows(2)("Taxable Value")), 0, dsData.Tables(4).Rows(2)("Taxable Value")), "#,##,##,##,##,###.##")
                    B2CSValue = IIf(IsDBNull(dsData.Tables(5).Rows(2)("Taxable Value")), 0, dsData.Tables(5).Rows(2)("Taxable Value"))
                    B2CSValue = String.Format(System.Globalization.CultureInfo.CreateSpecificCulture("hi-IN"), "{0:#,0.00}", Convert.ToDouble(B2CSValue))

                    If B2CSValue = "" Then
                        lbl_B2CSValue.Text = "0.00"
                    Else
                        lbl_B2CSValue.Text = B2CSValue
                    End If
                    'lbl_B2CSValue.Text = B2CSValue

                    Dim EXPValue As String
                    'B2CSValue = Format(IIf(IsDBNull(dsData.Tables(4).Rows(2)("Taxable Value")), 0, dsData.Tables(4).Rows(2)("Taxable Value")), "#,##,##,##,##,###.##")
                    EXPValue = IIf(IsDBNull(dsData.Tables(5).Rows(3)("Taxable Value")), 0, dsData.Tables(5).Rows(3)("Taxable Value"))
                    EXPValue = String.Format(System.Globalization.CultureInfo.CreateSpecificCulture("hi-IN"), "{0:#,0.00}", Convert.ToDouble(EXPValue))

                    If EXPValue = "" Then
                        lbl_EXPValue.Text = "0.00"
                    Else
                        lbl_EXPValue.Text = EXPValue
                    End If

                    Dim HSNValue As String
                    'HSNValue = Format(IIf(IsDBNull(dsData.Tables(4).Rows(3)("Taxable Value")), 0, dsData.Tables(4).Rows(3)("Taxable Value")), "#,##,##,##,##,###.##")
                    HSNValue = IIf(IsDBNull(dsData.Tables(5).Rows(4)("Taxable Value")), 0, dsData.Tables(5).Rows(4)("Taxable Value"))
                    HSNValue = String.Format(System.Globalization.CultureInfo.CreateSpecificCulture("hi-IN"), "{0:#,0.00}", Convert.ToDouble(HSNValue))

                    If HSNValue = "" Then
                        lbl_HSNValue.Text = "0.00"
                    Else
                        lbl_HSNValue.Text = HSNValue
                    End If
                    'lbl_HSNValue.Text = HSNValue
                    Dim CrosscheckValue As String
                    'CrosscheckValue = Format((CDec(lbl_b2bValue.Text) + CDec(lbl_B2CLValue.Text) + CDec(lbl_B2CSValue.Text)) - CDec(lbl_HSNValue.Text), "#,##,##,##,##,###.##")
                    CrosscheckValue = (CDec(lbl_b2bValue.Text) + CDec(lbl_B2CLValue.Text) + CDec(lbl_B2CSValue.Text) + CDec(lbl_EXPValue.Text)) - CDec(lbl_HSNValue.Text)
                    CrosscheckValue = String.Format(System.Globalization.CultureInfo.CreateSpecificCulture("hi-IN"), "{0:#,0.00}", Convert.ToDouble(CrosscheckValue))

                    If CrosscheckValue = "" Then
                        lbl_CrosscheckValue.Text = "0.00"
                        lbl_CrosscheckValue.ForeColor = System.Drawing.Color.Green
                    Else
                        lbl_CrosscheckValue.Text = CrosscheckValue
                        lbl_CrosscheckValue.ForeColor = System.Drawing.Color.Red
                    End If
                End If

                For Each column As GridViewColumn In GridView1.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To GridView1.VisibleRowCount - 1
                            Dim value As Object = GridView1.GetRowValues(inti, col.FieldName)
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

                For Each column As GridViewColumn In GridView2.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To GridView2.VisibleRowCount - 1
                            Dim value As Object = GridView2.GetRowValues(inti, col.FieldName)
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

                For Each column As GridViewColumn In GridView3.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To GridView3.VisibleRowCount - 1
                            Dim value As Object = GridView3.GetRowValues(inti, col.FieldName)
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

                For Each column As GridViewColumn In GridView4.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To GridView4.VisibleRowCount - 1
                            Dim value As Object = GridView4.GetRowValues(inti, col.FieldName)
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

                For Each column As GridViewColumn In GridView5.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To GridView5.VisibleRowCount - 1
                            Dim value As Object = GridView5.GetRowValues(inti, col.FieldName)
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

                For Each column As GridViewColumn In GridView6.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To GridView6.VisibleRowCount - 1
                            Dim value As Object = GridView6.GetRowValues(inti, col.FieldName)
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

                For Each column As GridViewColumn In GridView7.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To GridView7.VisibleRowCount - 1
                            Dim value As Object = GridView7.GetRowValues(inti, col.FieldName)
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

            End If
        End If
    End Sub


    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            'ddlmonth.SelectedIndex = 0
            'cboStates.SelectedIndex = 0
            loadDropDown()
            lbl_NilReturn.Text = ""
            cboExport.SelectedIndex = 0
            DisableControls()
            GridView1.ClearSort()
            GridView2.ClearSort()
            GridView3.ClearSort()
            GridView4.ClearSort()
            GridView5.ClearSort()
            GridView6.ClearSort()
            GridView7.ClearSort()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            cboExport.SelectedIndex = 0
            FillGrid()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ExportToXls(ByVal ds As DataSet)
        Try
            Dim filename As String = Server.MapPath("~/TempGSTFiling/GSTFiledReport.xls")
            Dim a_sErrorMessage As String = String.Empty
            Dim bRetVal As Boolean = False
            Dim dsDataSet As New DataSet
            Try
                dsDataSet = ds
                Dim xlObject As New Excel.Application
                Dim xlWB As Excel.Workbook = Nothing
                Dim xlSh As Excel.Worksheet = Nothing
                Dim rg As Excel.Range = Nothing

                Try
                    xlObject = New Excel.Application()
                    xlObject.AlertBeforeOverwriting = False
                    xlObject.DisplayAlerts = False

                    ''This Adds a new woorkbook, you could open the workbook from file also
                    xlWB = xlObject.Workbooks.Add(Type.Missing)
                    For item As Integer = 0 To ds.Tables.Count - 1
                        Dim sheetName As String = ""
                        xlWB.SaveAs(filename, 56, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Excel.XlSaveAsAccessMode.xlNoChange, Missing.Value, Missing.Value, Missing.Value, Missing.Value)
                        If item = 0 Then
                            sheetName = "B2B"
                        ElseIf item = 1 Then
                            sheetName = "B2CL"
                        ElseIf item = 2 Then
                            sheetName = "B2CS"
                        ElseIf item = 3 Then
                            sheetName = "EXP"
                        ElseIf item = 4 Then
                            sheetName = "HSN"
                        End If
                        xlSh = DirectCast(xlObject.ActiveWorkbook.Sheets.Add(), Excel.Worksheet)
                        xlSh.Name = sheetName

                        For j As Integer = 0 To dsDataSet.Tables(item).Columns.Count - 1
                            xlSh.Cells(1, j + 1) = dsDataSet.Tables(item).Columns(j).ToString()
                            xlSh.Cells(1, j + 1).Font.Bold = True
                        Next

                        For i As Integer = 1 To dsDataSet.Tables(item).Rows.Count
                            For j As Integer = 0 To dsDataSet.Tables(item).Columns.Count - 1
                                xlSh.Cells(i + 1, j + 1) = dsDataSet.Tables(item).Rows(i - 1)(j).ToString()
                            Next
                        Next
                        xlSh.Columns.AutoFit()

                        If String.IsNullOrEmpty(filename) Then
                            xlObject.Caption = "untitled"
                        Else
                            xlObject.Caption = filename
                        End If
                        xlWB.Save()

                    Next
                    For item As Integer = 1 To 3
                        xlWB.Sheets("Sheet" & item.ToString).Delete()
                        xlWB.Save()
                    Next
                    Dim xCount As Integer
                    xCount = xlObject.ActiveWorkbook.Worksheets.Count
                    For i As Integer = 1 To xCount - 1
                        xlObject.Worksheets(1).Move(After:=xlObject.Worksheets(xCount - i + 1))
                    Next
                    xlWB.Save()
                    bRetVal = True
                Catch ex As System.Runtime.InteropServices.COMException
                    If ex.ErrorCode = -2147221164 Then
                        a_sErrorMessage = "Error in export: Please install Microsoft Office (Excel) to use the Export to Excel feature."
                    ElseIf ex.ErrorCode = -2146827284 Then
                        a_sErrorMessage = "Error in export: Excel allows only 65,536 maximum rows in a sheet."
                    Else
                        a_sErrorMessage = (("Error in export: " & ex.Message) + Environment.NewLine & " Error: ") + ex.ErrorCode
                    End If
                Catch ex As Exception
                    a_sErrorMessage = "Error in export: " & ex.Message
                Finally
                    Try
                        If xlWB IsNot Nothing Then
                            xlWB.Close(Nothing, Nothing, Nothing)
                        End If
                        xlObject.Workbooks.Close()
                        xlObject.Quit()
                        If rg IsNot Nothing Then
                            Marshal.ReleaseComObject(rg)
                        End If
                        If xlSh IsNot Nothing Then
                            Marshal.ReleaseComObject(xlSh)
                        End If
                        If xlWB IsNot Nothing Then
                            Marshal.ReleaseComObject(xlWB)
                        End If
                        If xlObject IsNot Nothing Then
                            Marshal.ReleaseComObject(xlObject)
                        End If

                    Catch
                    End Try
                    xlSh = Nothing
                    xlWB = Nothing
                    xlObject = Nothing
                    ' force final cleanup!
                    GC.Collect()
                    GC.WaitForPendingFinalizers()
                End Try

            Catch ex As Exception
                a_sErrorMessage = "Error in export: " & ex.Message
            End Try

        Catch ex As Exception

        End Try
    End Sub
    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
        ' Verifies that the control is rendered
    End Sub
    Private Sub DisableControls()
        Try
            Session("B2B") = Nothing
            Session("B2CL") = Nothing
            Session("B2CS") = Nothing
            Session("EXP") = Nothing
            Session("HSN") = Nothing
            Session("HSN(B2B)") = Nothing
            Session("HSN(B2C)") = Nothing
            GridView1.DataSource = Nothing
            GridView1.DataBind()
            GridView2.DataSource = Nothing
            GridView2.DataBind()
            GridView3.DataSource = Nothing
            GridView3.DataBind()
            GridView4.DataSource = Nothing
            GridView4.DataBind()
            GridView5.DataSource = Nothing
            GridView5.DataBind()
            GridView6.DataSource = Nothing
            GridView6.DataBind()
            GridView7.DataSource = Nothing
            GridView7.DataBind()
            Pnl_hideShow.Style.Add("display", "none")
            cboExport.SelectedIndex = 0
            pnl_export.Style.Add("display", "none")
            UpdatePanel2.Update()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub Menu1_MenuItemClick(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs) Handles Menu1.MenuItemClick
        Try
            Dim index As Integer = e.Item.Value
            MultiView1.ActiveViewIndex = index
            UpdatePanel2.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Export.Click
        Try
            If cboExport.SelectedValue = "-1" Then
                strPath = Server.MapPath(ConfigurationManager.AppSettings("TempFolder"))
                PrePareExcel(strPath)
            Else
                Dim dsdata As New DataSet
                dsdata = Session("DsData")
                Response.Clear()
                Response.Buffer = True
                Dim Filename As String = ""
                Dim dt As New DataTable
                If cboExport.SelectedValue = 1 Then
                    dt = dsdata.Tables(0)
                    Filename = "B2B.csv"
                ElseIf cboExport.SelectedValue = 2 Then
                    dt = dsdata.Tables(1)
                    Filename = "B2CL.csv"
                ElseIf cboExport.SelectedValue = 3 Then
                    dt = dsdata.Tables(2)
                    Filename = "B2CS.csv"
                ElseIf cboExport.SelectedValue = 4 Then
                    dt = dsdata.Tables(3)
                    Filename = "EXP.csv"
                ElseIf cboExport.SelectedValue = 5 Then
                    dt = dsdata.Tables(4)
                    Filename = "HSN.csv"
                ElseIf cboExport.SelectedValue = 6 Then
                    dt = dsdata.Tables(7)
                    Filename = "hsn(b2b).csv"
                ElseIf cboExport.SelectedValue = 7 Then
                    dt = dsdata.Tables(8)
                    Filename = "hsn(b2c).csv"
                End If
                If Not dt Is Nothing Then
                    Response.AddHeader("content-disposition", "attachment;filename=" & Filename)
                    Response.Charset = ""
                    Response.ContentType = "application/csv"
                    Dim sb As New StringBuilder()
                    For k As Integer = 0 To dt.Columns.Count - 1
                        sb.Append(dt.Columns(k).ColumnName + ","c)
                    Next
                    'append new line
                    sb.Append(vbCr & vbLf)
                    For i As Integer = 0 To dt.Rows.Count - 1
                        For k As Integer = 0 To dt.Columns.Count - 1
                            'add separator
                            sb.Append(dt.Rows(i)(k).ToString().Replace(",", ";") + ","c)
                        Next
                        'append new line
                        sb.Append(vbCr & vbLf)
                    Next
                    Response.Output.Write(sb.ToString())
                    Response.Flush()
                    Response.End()
                End If
            End If
            
            'Response.Clear()
            'Response.Buffer = True
            'Dim Filename As String = ""
            'Dim dt As New System.Data.DataTable

            'Dim ps As New PrintingSystemBase()

            'Dim link1 As New PrintableComponentLinkBase(ps)
            'link1.Component = GridView1

            'Dim link2 As New PrintableComponentLinkBase(ps)
            'link2.Component = GridView2

            'Dim link3 As New PrintableComponentLinkBase(ps)
            'link3.Component = GridView3

            'Dim link4 As New PrintableComponentLinkBase(ps)
            'link4.Component = GridView4

            'Dim compositeLink As New CompositeLinkBase(ps)
            'compositeLink.Links.AddRange(New Object() {link1, link2, link3, link4})

            'compositeLink.CreatePageForEachLink()


            'Using stream As New MemoryStream()
            '    Dim options As New XlsxExportOptions()
            '    options.ExportMode = XlsxExportMode.SingleFilePageByPage
            '    compositeLink.PrintingSystemBase.ExportToXlsx(stream, options)
            '    Response.Clear()
            '    Response.Buffer = False
            '    Response.AppendHeader("Content-Type", "application/xlsx")
            '    Response.AppendHeader("Content-Transfer-Encoding", "binary")
            '    Response.AppendHeader("Content-Disposition", "attachment; filename=GSTR1Filing.xlsx")
            '    Response.BinaryWrite(stream.ToArray())
            '    Response.End()
            'End Using
            'ps.Dispose()

            'Dim ps As PrintingSystemBase = New PrintingSystemBase()
            'Dim link1 As PrintableComponentLinkBase = New PrintableComponentLinkBase(ps)
            'link1.Component = Exporter1
            'Dim link2 As PrintableComponentLinkBase = New PrintableComponentLinkBase(ps)
            'link2.Component = Exporter2
            'Dim link3 As PrintableComponentLinkBase = New PrintableComponentLinkBase(ps)
            'link3.Component = Exporter3
            'Dim link4 As PrintableComponentLinkBase = New PrintableComponentLinkBase(ps)
            'link4.Component = Exporter4
            'Dim compositeLink1 As CompositeLinkBase = New CompositeLinkBase(ps)
            'compositeLink1.Links.AddRange(New Object() {link1, link2, link3, link4})
            'Dim compositeLinkCommon As CompositeLinkBase = New CompositeLinkBase(ps)
            'compositeLinkCommon.Links.AddRange(New Object() {compositeLink1})
            'compositeLinkCommon.CreatePageForEachLink()

            'Using stream As MemoryStream = New MemoryStream()
            '    Dim options As XlsxExportOptions = New XlsxExportOptions()
            '    options.ExportMode = XlsxExportMode.SingleFilePageByPage
            '    compositeLinkCommon.PrintingSystemBase.ExportToXlsx(stream, options)
            '    Response.Clear()
            '    Response.Buffer = False
            '    Response.AppendHeader("Content-Type", "application/xlsx")
            '    Response.AppendHeader("Content-Transfer-Encoding", "binary")
            '    Response.AppendHeader("Content-Disposition", "attachment; filename=TestFile.xlsx")
            '    stream.Position = 0
            '    Dim workbook As Workbook = New Workbook()
            '    workbook.LoadDocument(stream, DocumentFormat.OpenXml)
            '    Dim worksheets As WorksheetCollection = workbook.Worksheets
            '    workbook.Worksheets(0).Name = "TestSheet1"

            '    Using outputStream As MemoryStream = New MemoryStream()
            '        workbook.SaveDocument(outputStream, DocumentFormat.OpenXml)
            '        Response.BinaryWrite(outputStream.ToArray())
            '        Response.[End]()
            '    End Using
            'End Using

            'ps.Dispose()

            'If cboExport.SelectedValue = 1 Then
            '    dt = dsdata.Tables(0)
            '    Filename = "B2B.csv"
            'ElseIf cboExport.SelectedValue = 2 Then
            '    dt = dsdata.Tables(1)
            '    Filename = "B2CL.csv"
            'ElseIf cboExport.SelectedValue = 3 Then
            '    dt = dsdata.Tables(2)
            '    Filename = "B2CS.csv"
            'ElseIf cboExport.SelectedValue = 4 Then
            '    dt = dsdata.Tables(3)
            '    Filename = "HSN.csv"
            'End If
            'If Not dt Is Nothing Then
            '    Response.AddHeader("content-disposition", "attachment;filename=" & Filename)
            '    Response.Charset = ""
            '    Response.ContentType = "application/csv"
            '    Dim sb As New StringBuilder()
            '    For k As Integer = 0 To dt.Columns.Count - 1
            '        sb.Append(dt.Columns(k).ColumnName + ","c)
            '    Next
            '    'append new line
            '    sb.Append(vbCr & vbLf)
            '    For i As Integer = 0 To dt.Rows.Count - 1
            '        For k As Integer = 0 To dt.Columns.Count - 1
            '            'add separator
            '            sb.Append(dt.Rows(i)(k).ToString().Replace(",", ";") + ","c)
            '        Next
            '        'append new line
            '        sb.Append(vbCr & vbLf)
            '    Next
            '    Response.Output.Write(sb.ToString())
            '    Response.Flush()
            '    Response.End()
            'End If
        Catch ex As Exception

        End Try
    End Sub
    Private Function PrePareExcel(ByVal strPath As String) As Boolean

        'Dim xlApp As New Excel.Application
        'Dim misValue As Object = System.Reflection.Missing.Value
        'Dim xlWorkBooks As Excel.Workbooks = Nothing
        'Dim xlWorkSheets As Excel.Sheets = Nothing
        'xlApp = New Excel.ApplicationClass
        Dim Excelconn As New OleDbConnection
        Dim CMD As OleDbCommand
        Dim strConnString As String = ""
        Dim dr As DataRow
      
        Dim strFileName As String = ""
        Dim strFileNameA As String = ""
        Dim strFinYear As String = ""
        Dim alAttachment As New ArrayList
        Dim strSQLHeader As String = ""
        'Dim DTHeader As New System.Data.DataTable
        'Dim DTHCHeader As New DataColumn("Header")
        'DTHeader.Columns.Add(DTHCHeader)
        'Dim dtDRow As DataRow
        'DeleteFiles(strPath, True)
        Try


            strFileName = strPath & "GSTR1 Filing Report.xlsx"
            DeleteFiles(strFileName, False)
            alAttachment.Add(strFileName)
            'strConnString = "Provider=Microsoft.ACE.OLEDB.12.0;" & "Data Source=" & strFileName & ";Extended Properties=Excel 12.0"
            'strConnString = "Provider=Microsoft.ACE.OLEDB.12.0;" & "Data Source=" & strFileName & ";Extended Properties=Excel 8.0"
            'strConnString = "Provider=Microsoft.ACE.OLEDB.12.0;" & "Data Source=" & strFileName & ";Extended Properties=Excel 12.0 Xml;HDR=YES"
            'strConnString = "Provider=Microsoft.ACE.OLEDB.12.0;" & "Data Source=" & strFileName & ";Extended Properties=Excel 12.0 Xml"

            strConnString = "Provider=Microsoft.ACE.OLEDB.12.0;" & "Data Source=" & strFileName & ";Extended Properties=Excel 12.0 Xml"
            Excelconn = New System.Data.OleDb.OleDbConnection(strConnString)

            'strConnString = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Data Source=" & strFileName + ";" & "Extended Properties=" & Convert.ToChar(34).ToString() & "Excel 8.0" + Convert.ToChar(34).ToString() & ";"
            'Excelconn = New OleDbConnection(strConnString)
            Excelconn.Open()
           
            Dim bolFlag As Boolean = False

            Dim dsdata As New DataSet
            dsdata = Session("DsData")

            If Not dsdata Is Nothing Then
                bolFlag = True
                Dim strSQL As String = ""

                If Not dsdata.Tables(0) Is Nothing Then
                    strSQL = strSQL & "CREATE TABLE [B2B]" & _
                                    "([GSTIN/UIN of Recipient] VARCHAR(15), [Receiver Name] VARCHAR(100),[Invoice Number] Int, [Invoice date] VARCHAR(12), [Invoice Value] Decimal(18,2), " & _
                                      "[Place Of Supply] VARCHAR(100), [Reverse Charge] VARCHAR(15), [Invoice Type] VARCHAR(50), [E-Commerce GSTIN] VARCHAR(50), " & _
                                      "[Rate] Decimal(18,2), [Taxable Value] Decimal(18,2), [Cess Amount] VARCHAR(18))"
                    CMD = New OleDbCommand(strSQL, Excelconn)
                    CMD.ExecuteNonQuery()
                    strSQL = ""
                End If

                If Not dsdata.Tables(1) Is Nothing Then
                    strSQL = strSQL & "CREATE TABLE [B2CL]" & _
                                    "([Invoice Number] Int, [Invoice date] VARCHAR(12), [Invoice Value] Decimal(18,2), " & _
                                      "[Place Of Supply] VARCHAR(100), [Rate] Decimal(18,2), [Taxable Value] Decimal(18,2), [Cess Amount] VARCHAR(18)," & _
                                      "[E-Commerce GSTIN] VARCHAR(50))"
                    CMD = New OleDbCommand(strSQL, Excelconn)
                    CMD.ExecuteNonQuery()
                    strSQL = ""
                End If

                If Not dsdata.Tables(2) Is Nothing Then
                    strSQL = strSQL & "CREATE TABLE [B2CS]" & _
                                    "([Type] VARCHAR(50), [Place Of Supply] VARCHAR(100),[Rate] Decimal(18,2), [Taxable Value] Decimal(18,2)," & _
                                      "[Cess Amount] VARCHAR(18),[E-Commerce GSTIN] VARCHAR(50))"
                    CMD = New OleDbCommand(strSQL, Excelconn)
                    CMD.ExecuteNonQuery()
                    strSQL = ""
                End If

                If Not dsdata.Tables(3) Is Nothing Then
                    strSQL = strSQL & "CREATE TABLE [EXP]" & _
                                    "([Export Type] VARCHAR(50),[Invoice Number] Int, [Invoice date] VARCHAR(12),[Invoice Value] Decimal(18,2),[Port code] VARCHAR(50)," & _
                                      "[Shipping Bill Number] VARCHAR(50),[Shipping Bill Date] VARCHAR(12), [Rate] Decimal(18,2), [Taxable Value] Decimal(18,2)," & _
                                      "[Cess Amount] VARCHAR(18))"
                    CMD = New OleDbCommand(strSQL, Excelconn)
                    CMD.ExecuteNonQuery()
                    strSQL = ""
                End If

                If Not dsdata.Tables(4) Is Nothing Then
                    strSQL = strSQL & "CREATE TABLE [HSN]" & _
                                    "([HSN] VARCHAR(50), [Description] LONGTEXT,[UQC] VARCHAR(50), [Total Quantity] Decimal(18,2), [Total Value] Decimal(18,2), " & _
                                      "[Rate] Decimal(18,2),[Taxable Value] Decimal(18,2),[Integrated Tax Amount] Decimal(18,2),[Central Tax Amount] Decimal(18,2), " & _
                                      "[State/UT Tax Amount] Decimal(18,2), [Cess Amount] VARCHAR(18))"
                    CMD = New OleDbCommand(strSQL, Excelconn)
                    CMD.ExecuteNonQuery()
                    strSQL = ""
                End If

                If Not dsdata.Tables(7) Is Nothing Then
                    strSQL = strSQL & "CREATE TABLE [HSN(B2B)]" & _
                                    "([HSN] VARCHAR(50), [Description] LONGTEXT,[UQC] VARCHAR(50), [Total Quantity] Decimal(18,2), [Total Value] Decimal(18,2), " & _
                                      "[Rate] Decimal(18,2),[Taxable Value] Decimal(18,2),[Integrated Tax Amount] Decimal(18,2),[Central Tax Amount] Decimal(18,2), " & _
                                      "[State/UT Tax Amount] Decimal(18,2), [Cess Amount] VARCHAR(18))"
                    CMD = New OleDbCommand(strSQL, Excelconn)
                    CMD.ExecuteNonQuery()
                    strSQL = ""
                End If

                If Not dsdata.Tables(8) Is Nothing Then
                    strSQL = strSQL & "CREATE TABLE [HSN(B2CS)]" & _
                                    "([HSN] VARCHAR(50), [Description] LONGTEXT,[UQC] VARCHAR(50), [Total Quantity] Decimal(18,2), [Total Value] Decimal(18,2), " & _
                                      "[Rate] Decimal(18,2),[Taxable Value] Decimal(18,2),[Integrated Tax Amount] Decimal(18,2),[Central Tax Amount] Decimal(18,2), " & _
                                      "[State/UT Tax Amount] Decimal(18,2), [Cess Amount] VARCHAR(18))"
                    CMD = New OleDbCommand(strSQL, Excelconn)
                    CMD.ExecuteNonQuery()
                    strSQL = ""
                End If
               


                If dsdata.Tables(0).Rows.Count > 0 And dsdata.Tables(0).Columns.Count > 0 Then
                    For intI As Integer = 0 To dsdata.Tables(0).Rows.Count - 1
                        dr = dsdata.Tables(0).Rows(intI)
                        strSQL = "INSERT INTO [B2B] VALUES("
                        strSQL &= "'" & dr("GSTIN/UIN of Recipient") & "'" & ", "
                        strSQL &= "'" & dr("Receiver Name") & "'" & ", "
                        strSQL &= dr("Invoice Number") & ", "
                        strSQL &= "'" & dr("Invoice date") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Invoice Value")) & ", "
                        strSQL &= "'" & dr("Place Of Supply") & "'" & ", "
                        strSQL &= "'" & dr("Reverse Charge") & "'" & ", "
                        strSQL &= "'" & dr("Invoice Type") & "'" & ", "
                        strSQL &= "'" & dr("E-Commerce GSTIN") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Rate")) & ", "
                        strSQL &= ZeroToNull(dr("Taxable Value")) & ", "
                        strSQL &= "'" & (dr("Cess Amount")) & "'"
                        strSQL &= ")"
                        CMD = New OleDbCommand(strSQL, Excelconn)
                        CMD.ExecuteNonQuery()
                        strSQL = ""
                    Next
                End If

                If dsdata.Tables(1).Rows.Count > 0 And dsdata.Tables(1).Columns.Count > 0 Then
                    For intI As Integer = 0 To dsdata.Tables(1).Rows.Count - 1
                        dr = dsdata.Tables(1).Rows(intI)
                        strSQL = "INSERT INTO [B2CL] VALUES("
                        strSQL &= dr("Invoice Number") & ", "
                        strSQL &= "'" & dr("Invoice date") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Invoice Value")) & ", "
                        strSQL &= "'" & dr("Place Of Supply") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Rate")) & ", "
                        strSQL &= ZeroToNull(dr("Taxable Value")) & ", "
                        strSQL &= "'" & (dr("Cess Amount")) & "'" & ", "
                        strSQL &= "'" & dr("E-Commerce GSTIN") & "'"
                        strSQL &= ")"
                        CMD = New OleDbCommand(strSQL, Excelconn)
                        CMD.ExecuteNonQuery()
                        strSQL = ""
                    Next
                End If

                If dsdata.Tables(2).Rows.Count > 0 And dsdata.Tables(2).Columns.Count > 0 Then
                    For intI As Integer = 0 To dsdata.Tables(2).Rows.Count - 1
                        dr = dsdata.Tables(2).Rows(intI)
                        strSQL = "INSERT INTO [B2CS] VALUES("
                        strSQL &= "'" & dr("Type") & "'" & ", "
                        strSQL &= "'" & dr("Place Of Supply") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Rate")) & ", "
                        strSQL &= ZeroToNull(dr("Taxable Value")) & ", "
                        strSQL &= "'" & (dr("Cess Amount")) & "'" & ", "
                        strSQL &= "'" & dr("E-Commerce GSTIN") & "'"
                        strSQL &= ")"
                        CMD = New OleDbCommand(strSQL, Excelconn)
                        CMD.ExecuteNonQuery()
                        strSQL = ""
                    Next
                End If

                If dsdata.Tables(3).Rows.Count > 0 And dsdata.Tables(3).Columns.Count > 0 Then
                    For intI As Integer = 0 To dsdata.Tables(3).Rows.Count - 1
                        dr = dsdata.Tables(3).Rows(intI)
                        strSQL = "INSERT INTO [EXP] VALUES("
                        strSQL &= "'" & dr("Export Type") & "'" & ", "
                        strSQL &= dr("Invoice Number") & ", "
                        strSQL &= "'" & dr("Invoice date") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Invoice Value")) & ", "
                        strSQL &= "'" & dr("Port code") & "'" & ", "
                        strSQL &= "'" & dr("Shipping Bill Number") & "'" & ", "
                        strSQL &= "'" & dr("Shipping Bill Date") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Rate")) & ", "
                        strSQL &= ZeroToNull(dr("Taxable Value")) & ", "
                        strSQL &= "'" & (dr("Cess Amount")) & "'"
                        strSQL &= ")"
                        CMD = New OleDbCommand(strSQL, Excelconn)
                        CMD.ExecuteNonQuery()
                        strSQL = ""
                    Next
                End If

                If dsdata.Tables(4).Rows.Count > 0 And dsdata.Tables(4).Columns.Count > 0 Then
                    For intI As Integer = 0 To dsdata.Tables(4).Rows.Count - 1
                        dr = dsdata.Tables(4).Rows(intI)
                        strSQL = "INSERT INTO [HSN] VALUES("
                        strSQL &= "'" & dr("HSN") & "'" & ", "
                        strSQL &= "'" & dr("Description") & "'" & ", "
                        strSQL &= "'" & dr("UQC") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Total Quantity")) & ", "
                        strSQL &= ZeroToNull(dr("Total Value")) & ", "
                        strSQL &= ZeroToNull(dr("Rate")) & ", "
                        strSQL &= ZeroToNull(dr("Taxable Value")) & ", "
                        strSQL &= ZeroToNull(dr("Integrated Tax Amount")) & ", "
                        strSQL &= ZeroToNull(dr("Central Tax Amount")) & ", "
                        strSQL &= ZeroToNull(dr("State/UT Tax Amount")) & ", "
                        strSQL &= "'" & (dr("Cess Amount")) & "'"
                        strSQL &= ")"
                        CMD = New OleDbCommand(strSQL, Excelconn)
                        CMD.ExecuteNonQuery()
                        strSQL = ""
                    Next
                End If


                If dsdata.Tables(7).Rows.Count > 0 And dsdata.Tables(4).Columns.Count > 0 Then
                    For intI As Integer = 0 To dsdata.Tables(4).Rows.Count - 1
                        dr = dsdata.Tables(4).Rows(intI)
                        strSQL = "INSERT INTO [HSN(B2B)] VALUES("
                        strSQL &= "'" & dr("HSN") & "'" & ", "
                        strSQL &= "'" & dr("Description") & "'" & ", "
                        strSQL &= "'" & dr("UQC") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Total Quantity")) & ", "
                        strSQL &= ZeroToNull(dr("Total Value")) & ", "
                        strSQL &= ZeroToNull(dr("Rate")) & ", "
                        strSQL &= ZeroToNull(dr("Taxable Value")) & ", "
                        strSQL &= ZeroToNull(dr("Integrated Tax Amount")) & ", "
                        strSQL &= ZeroToNull(dr("Central Tax Amount")) & ", "
                        strSQL &= ZeroToNull(dr("State/UT Tax Amount")) & ", "
                        strSQL &= "'" & (dr("Cess Amount")) & "'"
                        strSQL &= ")"
                        CMD = New OleDbCommand(strSQL, Excelconn)
                        CMD.ExecuteNonQuery()
                        strSQL = ""
                    Next
                End If



                If dsdata.Tables(8).Rows.Count > 0 And dsdata.Tables(4).Columns.Count > 0 Then
                    For intI As Integer = 0 To dsdata.Tables(4).Rows.Count - 1
                        dr = dsdata.Tables(4).Rows(intI)
                        strSQL = "INSERT INTO [HSN(B2CS)] VALUES("
                        strSQL &= "'" & dr("HSN") & "'" & ", "
                        strSQL &= "'" & dr("Description") & "'" & ", "
                        strSQL &= "'" & dr("UQC") & "'" & ", "
                        strSQL &= ZeroToNull(dr("Total Quantity")) & ", "
                        strSQL &= ZeroToNull(dr("Total Value")) & ", "
                        strSQL &= ZeroToNull(dr("Rate")) & ", "
                        strSQL &= ZeroToNull(dr("Taxable Value")) & ", "
                        strSQL &= ZeroToNull(dr("Integrated Tax Amount")) & ", "
                        strSQL &= ZeroToNull(dr("Central Tax Amount")) & ", "
                        strSQL &= ZeroToNull(dr("State/UT Tax Amount")) & ", "
                        strSQL &= "'" & (dr("Cess Amount")) & "'"
                        strSQL &= ")"
                        CMD = New OleDbCommand(strSQL, Excelconn)
                        CMD.ExecuteNonQuery()
                        strSQL = ""
                    Next
                End If

            End If

            Excelconn.Close()
            Exlflag = 1

            'HttpContext.Current.Session("XlsHeader") = DTHeader

            If Exlflag = 1 And bolFlag = True Then
                cEF.sbExcelStyle(strFileName, strPath)
                Response.ContentType = ContentType
                Response.AppendHeader("Content-Disposition", ("attachment; filename=" + Path.GetFileName(strFileName)))
                Response.WriteFile(strFileName)
                Response.End()
                'cEF.sbExcelStyle(strFileName, strPath)
                'Exlflag = 0
            End If

        Catch ex As Exception
            'System.IO.File.AppendAllText(ConfigurationManager.AppSettings("LogErrorFilePath"), "Connection After Open " & ex.Message)
            PrePareExcel = False
            Throw ex
        Finally
            If Excelconn.State = ConnectionState.Open Then
                Excelconn.Close()
            End If
            Excelconn.Dispose()
            Excelconn = Nothing
        End Try
        'PrePareExcel1(dteToDate, strPath)
    End Function
    Private Function ZeroToNull(ByVal dblValue As Object) As String
        If (dblValue & "") = 0 Then
            Return "NULL"
        Else
            Return dblValue
        End If
    End Function
    Private Function DeleteFiles(ByVal strPath As String, Optional ByVal bolMultiple As Boolean = True, Optional ByVal strWildCards As String = "") As Boolean
        Dim strFiles() As String
        Dim intLoop As Integer
        Dim strFileName As String
        Try
            If Not bolMultiple Then
                If File.Exists(strPath) Then
                    File.Delete(strPath)
                End If
            Else
                If strWildCards > "" Then
                    strFiles = Directory.GetFiles(strPath, strWildCards)
                Else
                    strFiles = Directory.GetFiles(strPath)
                End If

                For intLoop = 0 To strFiles.Length - 1
                    strFileName = Mid(strFiles(intLoop), InStrRev(strFiles(intLoop), "\") + 1)
                    If File.Exists(strFiles(intLoop)) Then
                        File.Delete(strFiles(intLoop))
                    End If
                Next intLoop

                For intLoop = 0 To strFiles.Length - 1
                    strFileName = Mid(strFiles(intLoop), InStrRev(strFiles(intLoop), "\") + 1)
                    strFileName = strFileName.ToString().Replace("xls", "xlsx")
                    If File.Exists(strFiles(intLoop)) Then
                        File.Delete(strFiles(intLoop))
                    End If
                Next intLoop



            End If
            Return True
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Private Function fnRepZero(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            ElseIf Val(objField) = "0.00" Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Throw ex
            Return objReturn
        End Try
    End Function
    Private Sub PrintingSystem_XlSheetCreated(ByVal sender As Object, ByVal e As XlSheetCreatedEventArgs)
        If e.Index = 0 Then e.SheetName = "New name1"
        If e.Index = 1 Then e.SheetName = "New name2"
    End Sub
    Protected Sub GridView1_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles GridView1.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Invoice Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Invoice Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Taxable Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Taxable Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Cess Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Cess Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub GridView2_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles GridView2.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Invoice Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Invoice Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Taxable Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Taxable Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Cess Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Cess Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub GridView3_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles GridView3.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Taxable Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Taxable Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Cess Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Cess Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub GridView4_CustomColumnDisplayText(ByVal sender As Object, ByVal e As ASPxGridViewColumnDisplayTextEventArgs) Handles GridView4.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Invoice Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Invoice Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Taxable Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Taxable Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Cess Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Cess Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    
    Protected Sub GridView5_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles GridView5.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Total Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Total Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Taxable Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Taxable Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Integrated Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Integrated Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Central Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Central Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "State/UT Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "State/UT Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Cess Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"

                Else
                    If e.Column.FieldName = "Cess Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub GridView6_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles GridView6.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Total Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Total Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Taxable Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Taxable Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Integrated Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Integrated Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Central Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Central Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "State/UT Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "State/UT Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Cess Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Cess Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub GridView7_CustomColumnDisplayText(sender As Object, e As ASPxGridViewColumnDisplayTextEventArgs) Handles GridView7.CustomColumnDisplayText
        Try
            Dim HiIn As CultureInfo = New CultureInfo("HI-In")
            If e.Column.FieldName = "Total Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Total Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Taxable Value" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Taxable Value" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Integrated Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Integrated Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Central Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Central Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "State/UT Tax Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "State/UT Tax Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
            If e.Column.FieldName = "Cess Amount" Then
                If e.Value Is DBNull.Value Then
                    e.DisplayText = "0.00"
                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                Else
                    If e.Column.FieldName = "Cess Amount" Then
                        Dim price As Decimal = Convert.ToDecimal(e.Value)
                        Dim pre As Integer = e.Value.ToString.IndexOf(".") + 1
                        If e.Value = "0" Then
                            e.DisplayText = "0.00"
                            e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                        Else
                            If e.Value.ToString.Substring(pre) = "0000" Or pre = 0 Then
                                e.DisplayText = String.Format(HiIn, "{0:#,#.00;;""}", price)
                                e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right

                            Else
                                If e.Value.ToString.Substring(pre + 1) = "0" Or e.Value.ToString.Substring(pre + 1) = "" Then
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.#0;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                Else
                                    e.DisplayText = String.Format(HiIn, "{0:#,#.##;;""}", price)
                                    e.Column.CellStyle.HorizontalAlign = HorizontalAlign.Right
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
