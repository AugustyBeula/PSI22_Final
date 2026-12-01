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
Imports System.Collections.Generic
Imports System.Globalization


Partial Class Masters_GSTRFiling
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim strSQL As String
    Dim ds As New System.Data.DataSet
    Dim modRights As New ModuleRights
    Dim strdatime As String
    Dim dsData As New DataSet
    Dim STRDATA As String, ardata As New ArrayList
    Dim arsql As New ArrayList
    Dim ArSQL1 As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()

    Dim strGSTSearch As New CustomerService
    Dim dtGSTverification As New DataTable
    Dim lblMSG As New Label
    Dim Guidid As String = ""

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        Try
            LoadLinkButtons()
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            modRights.sb_RightsProc(ArSQL1, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL1, ArParam, ArTblNm)
            If Not Page.IsPostBack Then
                ' Generate a new GUID
                Dim guid As Guid = guid.NewGuid()
                hidGUID.Value = guid.ToString()
                '       Session("guidString") = guidString


            End If
            If Session("sessGRdtGSTverification" & "_" & hidGUID.Value) Is Nothing Then
                dtCollection()
            End If

            
            If Not IsPostBack Then
                sb_Rights()
                FillLink()
                loadDropDown()
                btn_Return.Visible = False
                'cboStates.SelectedIndex = 0
                cboStatusExport.SelectedIndex = 0

                btnValidate.Style.Add("visibility", "hidden")

            End If
            GvGSTRNonFilling.DataSource = Session("RptGSTDataset")
            gvwGSTRFilling.DataSource = Session("RptGSTDataset")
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

        Catch ex As Exception

        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GSTFiling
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
                    If ds.Tables("ModulesUserRights2").Rows(0)("view") = 1 Then
                        btnUpdate.Enabled = False
                        btnUpdateFile.Enabled = False
                        btn_Return.Visible = False
                    End If
                    If ds.Tables("ModulesUserRights2").Rows(0)("update") = 1 Then
                        btnUpdate.Enabled = True
                        btnUpdateFile.Enabled = True
                    Else
                        btnUpdate.Enabled = False
                        btnUpdateFile.Enabled = False
                        btn_Return.Visible = False
                    End If

                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub FillLink()
        Dim Ds As New DataSet
        strparam = ""
        strSQL = "SP_20364_S_GSTRFillingMonth"
        Ds = dbac.fn_sp_DataSet(strSQL, strparam)
        If Ds.Tables(0).Rows.Count > 0 Then
            'lnk_lastGSTRfilled.Text = Ds.Tables(0).Rows(0)("LastGSTRDate")
            'lnk_NextGSTRFilling.Text = Ds.Tables(0).Rows(0)("NextGSTRDate")
            lnk_lastGSTRfilled.Text = Ds.Tables(0).Rows(0)("lblPrevmonth")
            lnk_NextGSTRFilling.Text = Ds.Tables(0).Rows(0)("lblNextmonth")
            Session("NextGSTRDate") = "01-" & Ds.Tables(0).Rows(0)("NextGSTRDate")
            Session("LastGSTDate") = "01-" & Ds.Tables(0).Rows(0)("LastGSTRDate")
            Session("LastGSTFlag") = Ds.Tables(0).Rows(0)("GSTFlag")
            If Ds.Tables(0).Rows(0)("GSTRRemainingdays").ToString.Contains("-") Then
                lbl_Remainingdays.Text = "Due Date : " + Ds.Tables(0).Rows(0)("GSTRRemainingdate").ToString + "  ( " + Ds.Tables(0).Rows(0)("GSTRRemainingdays").ToString.Replace("-", " ") + " days Overdue" + " )"
                lbl_Remainingdays.ForeColor = Drawing.Color.Red
            Else
                lbl_Remainingdays.Text = "Due Date : " + Ds.Tables(0).Rows(0)("GSTRRemainingdate").ToString + "  ( " + Ds.Tables(0).Rows(0)("GSTRRemainingdays").ToString + " days Remaining " + " )"
                lbl_Remainingdays.ForeColor = Drawing.Color.Green
            End If
            If Ds.Tables(0).Rows(0)("NilReturn") = 0 Then
                lbl_NilReturn.Text = "Nil Return Filed"
                lnk_lastGSTRfilled.Enabled = False
            Else
                lnk_lastGSTRfilled.Enabled = True
                lbl_NilReturn.Text = ""
            End If
            'If Not Ds.Tables(0).Rows(0)("lblmonth") Is Nothing Then
            '    lbl_monthwise.Text = "[ " + Ds.Tables(0).Rows(0)("lblmonth") + " ]"
            'End If

        End If
    End Sub

    Sub LoadLinkButtons()
        Try
            Dim dslastmonth As New DataSet
            Dim strparam As String = ""
            strparam &= dbac.fn_concat("FinYear", EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            dslastmonth = dbac.fn_sp_DataSet("SP_20371_S_MonthID", strparam)
            If Not dslastmonth Is Nothing Then
                If dslastmonth.Tables(0).Rows.Count > 0 Then
                    Dim br As HtmlGenericControl
                    For i As Integer = 0 To dslastmonth.Tables(0).Rows.Count - 1
                        Dim lnk As New LinkButton
                        lnk.ID = "lblMonth" & i.ToString
                        lnk.Text = dslastmonth.Tables(0).Rows(i)("months")
                        lnk.CommandName = dslastmonth.Tables(0).Rows(i)("GSTRFiled_Month")
                        lnk.CommandArgument = dslastmonth.Tables(0).Rows(i)("GSTFiledFlag")
                        AddHandler lnk.Click, AddressOf DoSomething
                        ph_month.Controls.Add(lnk)
                        br = New HtmlGenericControl("br")
                        ph_month.Controls.Add(br)
                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DoSomething(ByVal sender As Object, ByVal e As EventArgs)
        'Handle click here
        Try
            Dim clickedButton As LinkButton
            clickedButton = CType(sender, LinkButton)
            Dim MonthVal As String = ""
            MonthVal = clickedButton.CommandName
            Dim GSTFalg As Integer = clickedButton.CommandArgument
            Dim Month As String = ""
            If MonthVal = "1" Then
                Month = "Jan"
            ElseIf MonthVal = "2" Then
                Month = "Feb"
            ElseIf MonthVal = "3" Then
                Month = "Mar"
            ElseIf MonthVal = "4" Then
                Month = "Apr"
            ElseIf MonthVal = "5" Then
                Month = "May"
            ElseIf MonthVal = "6" Then
                Month = "Jun"
            ElseIf MonthVal = "7" Then
                Month = "Jul"
            ElseIf MonthVal = "8" Then
                Month = "Aug"
            ElseIf MonthVal = "9" Then
                Month = "Sep"
            ElseIf MonthVal = "10" Then
                Month = "Oct"
            ElseIf MonthVal = "11" Then
                Month = "Nov"
            ElseIf MonthVal = "12" Then
                Month = "Dec"
            End If
            Dim strdate As String = "01-" + Month + "-" + Session("FinYear").ToString
            Session("Dateval") = Nothing
            Dim ds As New DataSet
            Dim Vstatus As Integer = cboStatusExport.SelectedItem.Value
            strparam = ""
            strparam &= dbac.fn_concat("VStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Vstatus, 1)
            strparam &= dbac.fn_concat("Date", EnumDbtype.DbTypeVarChar, strdate, 1)
            strparam &= dbac.fn_concat("Month", EnumDbtype.DbTypeInteger, GSTFalg, 0)
            strSQL = "SP_20367_S_GSTRFillingPerMonthFlags"
            ds = dbac.fn_sp_DataSet(strSQL, strparam)
            Session("RptGSTDataset") = ds
            GvGSTRNonFilling.Visible = False
            gvwGSTRFilling.Visible = True
            gvwGSTRFilling.DataSource = ds
            gvwGSTRFilling.DataBind()
            btnUpdate.Visible = False
            btnUpdateFile.Visible = False
            lblErrMsg.Text = ""
            lblErr.Text = ""
            gvwGSTRFilling.Enabled = True
            UpdatePanel1.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            Session("Dateval") = Nothing
            'Dim finyear As Integer = Session("Finyear")
            Dim fieldValues As List(Of Object) = GvGSTRNonFilling.GetSelectedFieldValues(New String() {"SNo", "ModuleType", "VID"})
            Dim index As Integer
            Dim Moduletype As String
            Dim VID As Integer
            For Each item As Object In fieldValues
                index = Convert.ToInt64(item(0).ToString)
                Moduletype = item(1).ToString
                VID = Convert.ToInt64(item(2).ToString)
                STRDATA = dbac.fn_concat("VID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VID, 1)
                STRDATA &= dbac.fn_concat("Module", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Moduletype, 1)
                STRDATA &= dbac.fn_concat("AsOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, CDate(Session("NextGSTRDate")), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_20365_U_GSTRFilling")
            Next
            Dim result As String = dbac.fn_sp_Execute(arsql, ardata)
            If result <> "-1" Then
                If ardata.Count > 0 Then
                    Dim Strarr As String = ""
                    Strarr &= dbac.fn_concat("Months", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, lnk_NextGSTRFilling.Text, 1)
                    Strarr &= dbac.fn_concat("AsOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, CDate(Session("NextGSTRDate")), 1)
                    Strarr &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, (Session("FinYear")), 0)
                    Dim StrarrSql, arrParam As New ArrayList
                    arrParam.Add(Strarr)
                    StrarrSql.Add("SP_20366_U_aOptionsGSTFiling1")
                    Dim rs As String = dbac.fn_sp_Execute(StrarrSql, arrParam)
                End If
                lblErrMsg.Text = "GST Filed Successfully"
                lblErr.Text = "GST Filed Successfully"
                GvGSTRNonFilling.Enabled = False
                btnUpdate.Visible = False
                btnUpdateFile.Visible = False
            End If
            FillLink()

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub lnk_lastGSTRfilled_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnk_lastGSTRfilled.Click
        Try
            Session("Dateval") = Nothing
            Dim ds As New DataSet
            Dim Vstatus As Integer = cboStatusExport.SelectedItem.Value
            Dim GSTFlag As Integer = Session("LastGSTFlag")
            Dim StateID As Integer = cboStates.SelectedValue
            strparam = ""
            strparam &= dbac.fn_concat("VStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Vstatus, 1)
            strparam &= dbac.fn_concat("GSTFlag", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, GSTFlag, 1)
            strparam &= dbac.fn_concat("StateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StateID, 0)
            strSQL = "SP_20367_S_GSTRFillingPerMonth"
            ds = dbac.fn_sp_DataSet(strSQL, strparam)
            Session("RptGSTDataset") = ds
            GvGSTRNonFilling.Visible = False
            gvwGSTRFilling.Visible = True
            gvwGSTRFilling.DataSource = ds
            gvwGSTRFilling.DataBind()
            btnUpdate.Visible = False
            btnUpdateFile.Visible = False
            btn_Return.Visible = False
            lblErrMsg.Text = ""
            lblErr.Text = ""
            gvwGSTRFilling.Enabled = True
            btnValidate.Style.Add("visibility", "table-cell")



            For Each column As GridViewColumn In gvwGSTRFilling.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwGSTRFilling.VisibleRowCount - 1
                        Dim value As Object = gvwGSTRFilling.GetRowValues(inti, col.FieldName)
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

            Pnl_hideShow.Style.Add("display", "table-cell")
            UpdatePanel1.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub lnk_NextGSTRFilling_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnk_NextGSTRFilling.Click
        Try
            Session("Dateval") = Nothing
            Dim Vstatus As Integer = cboStatusExport.SelectedItem.Value
            Dim ds As New DataSet
            Dim StateID As Integer = cboStates.SelectedValue
            strparam = ""
            strSQL = "SP_20363_S_GSTRNonFillingPerMonthID"
            strparam &= dbac.fn_concat("VStatus", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Vstatus, 1)
            strparam &= dbac.fn_concat("StateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StateID, 0)
            ds = dbac.fn_sp_DataSet(strSQL, strparam)
            Session("RptGSTDataset") = ds
            GvGSTRNonFilling.Visible = True
            gvwGSTRFilling.Visible = False
            GvGSTRNonFilling.DataSource = ds
            GvGSTRNonFilling.DataBind()

            For Each column As GridViewColumn In GvGSTRNonFilling.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To GvGSTRNonFilling.VisibleRowCount - 1
                        Dim value As Object = GvGSTRNonFilling.GetRowValues(inti, col.FieldName)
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

            Pnl_hideShow.Style.Add("display", "table-cell")
            If GvGSTRNonFilling.VisibleRowCount > 0 Then
                btnUpdate.Visible = True
                btnUpdateFile.Visible = True
                GvGSTRNonFilling.Selection.UnselectAll()
                GvGSTRNonFilling.Enabled = True
                btn_Return.Visible = False
                'btnUpdate.Enabled = True
                lblErrMsg.Text = ""
                lblErr.Text = ""
                btnValidate.Style.Add("visibility", "table-cell")
            Else
                btn_Return.Visible = True
                sb_Rights()
            End If

            UpdatePanel1.Update()


        Catch ex As Exception

        End Try
    End Sub
    
    Protected Sub btn_Clear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Clear.Click
        Try
            'cboStates.SelectedIndex = 0
            loadDropDown()
            Session("Dateval") = Nothing
            gvwGSTRFilling.DataSource = Nothing
            gvwGSTRFilling.DataBind()
            GvGSTRNonFilling.Selection.UnselectAll()
            GvGSTRNonFilling.DataSource = Nothing
            GvGSTRNonFilling.DataBind()
            Session("RptGSTDataset") = Nothing
            GvGSTRNonFilling.Visible = False
            gvwGSTRFilling.Visible = True
            btnUpdate.Visible = False
            btnUpdateFile.Visible = False
            btn_Return.Visible = False
            lblErrMsg.Text = ""
            lblErr.Text = ""
            FillLink()
            cboStatusExport.SelectedIndex = 0
            sb_Rights()
            UpdatePanel1.Update()
            Pnl_hideShow.Style.Add("display", "none")

            btnValidate.Style.Add("visibility", "hidden")
            lblMessage.Style.Add("visibility", "hidden")

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gvwGSTRFilling_HtmlRowPrepared(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewTableRowEventArgs) Handles gvwGSTRFilling.HtmlRowPrepared
        Try
            If Not Session("Dateval") Is Nothing Then
                Dim dateval As Date = Session("Dateval")
                Dim monthval As Integer
                Dim DatevalMonth As Integer
                DatevalMonth = Month(dateval)
                monthval = Month(CDate(e.GetValue("VDate")))
                If monthval = DatevalMonth Then
                    e.Row.BackColor = Drawing.Color.LightCyan
                End If
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub cboStatusExport_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboStatusExport.SelectedIndexChanged
        Try
            gvwGSTRFilling.DataSource = Nothing
            gvwGSTRFilling.DataBind()
            GvGSTRNonFilling.Selection.UnselectAll()
            GvGSTRNonFilling.DataSource = Nothing
            GvGSTRNonFilling.DataBind()
            Session("RptGSTDataset") = Nothing
            UpdatePanel1.Update()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnUpdateFile_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdateFile.Click
        Try
            Session("Dateval") = Nothing
            'Dim finyear As Integer = Session("Finyear")
            Dim fieldValues As List(Of Object) = GvGSTRNonFilling.GetSelectedFieldValues(New String() {"SNo", "ModuleType", "VID"})
            Dim index As Integer
            Dim Moduletype As String
            Dim VID As Integer
            For Each item As Object In fieldValues
                index = Convert.ToInt64(item(0).ToString)
                Moduletype = item(1).ToString
                VID = Convert.ToInt64(item(2).ToString)
                STRDATA = dbac.fn_concat("VID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VID, 1)
                STRDATA &= dbac.fn_concat("Module", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Moduletype, 1)
                STRDATA &= dbac.fn_concat("AsOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, CDate(Session("NextGSTRDate")), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_20365_U_GSTRFilling")
            Next
            Dim result As String = dbac.fn_sp_Execute(arsql, ardata)
            If result <> "-1" Then
                If ardata.Count > 0 Then
                    Dim Strarr As String = ""
                    Strarr &= dbac.fn_concat("Months", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, lnk_NextGSTRFilling.Text, 1)
                    Strarr &= dbac.fn_concat("AsOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, CDate(Session("NextGSTRDate")), 1)
                    Strarr &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, (Session("FinYear")), 0)
                    Dim StrarrSql, arrParam As New ArrayList
                    arrParam.Add(Strarr)
                    StrarrSql.Add("SP_20366_U_aOptionsGSTFiling1")
                    Dim rs As String = dbac.fn_sp_Execute(StrarrSql, arrParam)
                End If
                lblErrMsg.Text = "GST Filed Successfully"
                lblErr.Text = "GST Filed Successfully"
                GvGSTRNonFilling.Enabled = False
                btnUpdate.Visible = False
                btnUpdateFile.Visible = False
            End If
            FillLink()
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btn_Return_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Return.Click
        Try
            Dim Strarr As String = ""
            Dim StrarrSql, arrParam As New ArrayList
            Strarr &= dbac.fn_concat("Months", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, lnk_NextGSTRFilling.Text, 1)
            Strarr &= dbac.fn_concat("AsOn", DBAccess.DBAccess.EnumDbtype.DbTypeDate, CDate(Session("NextGSTRDate")), 1)
            Strarr &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, (Session("FinYear")), 0)
            arrParam.Add(Strarr)
            StrarrSql.Add("SP_20372_U_aoptionsNilReturn")
            Dim rs As String = dbac.fn_sp_Execute(StrarrSql, arrParam)
            If rs <> "-1" Then
                lblErrMsg.Text = "Nil Return Updated Successfully"
                lblErr.Text = "Nil Return Updated Successfully"
                btn_Return.Visible = False
            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Function fnCheckNeedtoValidate(ByVal GSTText As String, strFromDate As String, strToDate As String) As Boolean
        Try
            Dim ds As New DataSet
            Dim intVerified As Integer

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim StrParam As String

            StrParam = dbac.fn_concat("GSTINNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, GSTText, 1)
            StrParam += dbac.fn_concat("FROMDATE", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strFromDate, 1)
            StrParam += dbac.fn_concat("TODATE", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strToDate, 0)

            astrData.Add(StrParam)
            astrSql.Add("USP_S_50074_S_GetGSTVERIFIED")
            astrtblnm.Add("GSTIN")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            intVerified = 0
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    intVerified = ds.Tables("GSTIN").Rows(0)("IsVerified")
                End If
            End If

            If intVerified = 0 Then
                Return True
            Else
                Return False
            End If

        Catch ex As Exception

        End Try

    End Function

    Protected Sub dtCollection()
        Try
            dtGSTverification.Columns.Add("Name", GetType(String))
            dtGSTverification.Columns.Add("Value", GetType(String))
            dtGSTverification.AcceptChanges()
            Session("sessGRdtGSTverification" & "_" & hidGUID.Value) = dtGSTverification

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnValidate_Click(sender As Object, e As EventArgs) Handles btnValidate.Click
        Dim dsGST As New DataSet
        Dim dtGST As New DataTable
        Dim lngRec As Long
        Dim dtView As New DataView
        Dim dtdistinctValues As New DataTable
        Dim dsOptions As New DataSet
        Dim strGST As String
        Dim bolVerified As Boolean
        Dim strparam As String
        Dim arsql As New ArrayList()
        Dim ArTblNm As New ArrayList()
        Dim ArParam As New ArrayList()
        Dim strEmailID As String = ""
        Dim IsDemoValidation As Boolean
        Dim strClientID As String = ""
        Dim strClientSecretID As String = ""
        Dim strRegisterdate As String
        Dim strupDatedDate As String
        Dim tempdate As Date
        Dim strColumn(2) As String
        Dim strNameInMaster As String
        Dim intCustomerID As Integer
        Dim intBranchID As Integer
        Dim strSecutiryKey As String


        Try

            dsGST = Session("RptGSTDataset")
            dtGST = dsGST.Tables(0)

            dtView = New DataView(dtGST)
            strColumn(0) = "GSTIN"
            strColumn(1) = "Supplier/Customer Name"
            dtdistinctValues = dtGST.DefaultView.ToTable(True, "GSTIN", "Supplier/Customer Name", "CustomerID", "BranchID")
            'dtView.ToTable(True, "GSTIN")


            strparam = dbac.fn_concat("IsDemoGST", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsDemoGSTValidation, 1)
            strparam &= dbac.fn_concat("SecretKey", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.GSTSecretKey, 0)


            arsql.Add("[USP_S_50075_S_GetOptions_GSTVERIFIED]")
            ArTblNm.Add("aOpt")
            ArParam.Add(strparam)
            dsOptions = dbac.fn_sp_DataSetTblNm(arsql, ArParam, ArTblNm)

            strSecutiryKey = ""

            For lngRec = 0 To dsOptions.Tables("aOpt").Rows.Count - 1
                If Not IsDBNull(dsOptions.Tables("aOpt").Rows(lngRec)("Key")) Then

                    If dsOptions.Tables("aOpt").Rows(lngRec)("Key") = ModuleRights.ModuleOptions.IsDemoGSTValidation Then
                        If Not IsDBNull(dsOptions.Tables("aOpt").Rows(lngRec)("Value")) Then
                            If CInt(dsOptions.Tables("aOpt").Rows(lngRec)("Value")) = 1 Then
                                IsDemoValidation = True
                            Else
                                IsDemoValidation = False
                            End If
                        End If
                    End If


                    If dsOptions.Tables("aOpt").Rows(lngRec)("Key") = ModuleRights.ModuleOptions.GSTSecretKey Then
                        If Not IsDBNull(dsOptions.Tables("aOpt").Rows(lngRec)("Value")) Then
                            strSecutiryKey = dsOptions.Tables("aOpt").Rows(lngRec)("Value")
                        End If
                    End If

                End If

            Next

            For lngRec = 0 To dtdistinctValues.Rows.Count - 1
                'Session("GSTNOFILING") = dtdistinctValues.Rows(lngRec)(0)

                'If lngRec = 1 Then
                'strGST = "33AAGCC7144L6ZE"
                'Else
                strGST = dtdistinctValues.Rows(lngRec)(0)
                strNameInMaster = dtdistinctValues.Rows(lngRec)(1)
                intCustomerID = dtdistinctValues.Rows(lngRec)("CustomerID")
                intBranchID = dtdistinctValues.Rows(lngRec)("BranchID")
                'End If

                Dim strMonth As String
                Dim pre As Integer = lnk_lastGSTRfilled.Text.ToString.IndexOf("To") + 1

                'strMonth = ddlmonth.SelectedItem.Value
                Dim strTodate As String = dbac.fn_LocalDt(Session("timeoffset"))
                Dim strFromdate As String
                strFromdate = FormatDateTime(CDate(strTodate).AddDays(-30), DateFormat.LongDate)

                If strGST <> "GST Exempted" Then


                    bolVerified = fnCheckNeedtoValidate(strGST, strFromdate, strTodate)

                    If bolVerified Then

                        strGSTSearch.getGSTDetails(strGST, IsDemoValidation, strNameInMaster, strSecutiryKey, hidGUID.Value)

                        Dim STRDATA As String
                        Dim ardata As New ArrayList
                        Dim ArSQLScript As ArrayList = New ArrayList()
                        Dim strAddress As String

                        dtGSTverification = Session("sessGRdtGSTverification" & "_" & hidGUID.Value)

                        If dtGSTverification.Rows.Count > 0 Then

                            strRegisterdate = ""
                            If Not IsDBNull(dtGSTverification.Rows(3)("Value")) Then
                                If dtGSTverification.Rows(3)("Value") <> "" Then
                                    tempdate = DateTime.ParseExact(dtGSTverification.Rows(3)("Value"), "dd/MM/yyyy", CultureInfo.InvariantCulture)
                                    strRegisterdate = FormatDateTime(tempdate, DateFormat.LongDate)
                                End If
                            End If

                            strupDatedDate = ""
                            If Not IsDBNull(dtGSTverification.Rows(4)("Value")) Then
                                If dtGSTverification.Rows(4)("Value") <> "" Then
                                    tempdate = DateTime.ParseExact(dtGSTverification.Rows(4)("Value"), "dd/MM/yyyy", CultureInfo.InvariantCulture)
                                    strupDatedDate = FormatDateTime(tempdate, DateFormat.LongDate)
                                End If
                            End If

                            STRDATA = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 3, 1)
                            STRDATA &= dbac.fn_concat("GSTNoType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(2)("Value"), 1)
                            STRDATA &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(1)("Value"), 1)
                            STRDATA &= dbac.fn_concat("isValid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
                            STRDATA &= dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strNameInMaster, 1)
                            STRDATA &= dbac.fn_concat("CompanyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(0)("Value"), 1)

                            If dtGSTverification.Rows(5)("Value") <> "" Then
                                strAddress = dtGSTverification.Rows(5)("Value") & "," & dtGSTverification.Rows(6)("Value") & "," & dtGSTverification.Rows(7)("Value")
                            Else
                                strAddress = dtGSTverification.Rows(6)("Value") & "," & dtGSTverification.Rows(7)("Value")
                            End If

                            STRDATA &= dbac.fn_concat("Address", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAddress, 1)

                            STRDATA &= dbac.fn_concat("RegisteredDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strRegisterdate, 1)
                            STRDATA &= dbac.fn_concat("LastUpdatedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strupDatedDate, 1)
                            STRDATA &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(8)("Value"), 1)
                            STRDATA &= dbac.fn_concat("VerificationData", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("sessGRdtGSTverificationData" & "_" & hidGUID.Value), 1)
                            STRDATA &= dbac.fn_concat("VerificationDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                            STRDATA &= dbac.fn_concat("VerifiedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(Session("empid")), 1)
                            STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCustomerID, 1)
                            STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intBranchID, 0)
                        Else
                            STRDATA = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 3, 1)
                            STRDATA &= dbac.fn_concat("GSTNoType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                            STRDATA &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strGST, 1)
                            STRDATA &= dbac.fn_concat("isValid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                            STRDATA &= dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strNameInMaster, 1)
                            STRDATA &= dbac.fn_concat("CompanyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                            STRDATA &= dbac.fn_concat("Address", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                            STRDATA &= dbac.fn_concat("RegisteredDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                            STRDATA &= dbac.fn_concat("LastUpdatedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                            STRDATA &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                            STRDATA &= dbac.fn_concat("VerificationData", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("sessGRdtGSTverificationData" & "_" & hidGUID.Value), 1)
                            STRDATA &= dbac.fn_concat("VerificationDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                            STRDATA &= dbac.fn_concat("VerifiedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(Session("empid")), 1)
                            STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCustomerID, 1)
                            STRDATA &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intBranchID, 0)
                        End If

                        ardata.Add(STRDATA)
                        ArSQLScript.Add("USP_I_50074_zGST_VerificationStatus_Log")

                        Dim result As String = dbac.fn_sp_Execute(ArSQLScript, ardata)

                    End If
                End If

            Next


            'btnValidate.Visible = False
            'lblMessage.Visible = True
            'Me.lblMessage1.Text = "Validation Completed Successfully"

            lblMessage.Text = "Validation Completed Successfully"


        Catch ex As Exception
            lblMessage.Text = ex.ToString
        End Try

    End Sub

End Class
