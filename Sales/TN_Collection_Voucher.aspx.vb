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
Imports System.Xml
Partial Class Collection_collection_voucher
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Session("CustSuppIndex") = Nothing
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = 19

            sb_ModuleDet()

            If IsPostBack Then
                Exit Sub
            End If
            Me.RegisterStartupScript("ReceiptDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

            If txtChqDate.Visible = True Then
                Me.RegisterStartupScript("ChqDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtChqDate',ifFormat:'dd-M-y',button:'btnChqDate',singleClick:false});</SCRIPT>")
            End If
            Session("sessionquery") = "tmRep.branchid=" & Session("branchid") & " and year=" & Session("FinYear")
           
            txtVoucherNo.Enabled = False
            txtUnAdjAmt.Enabled = False
            hidyear.Value = Session("FinYear")
            hiddate.Value = dbac.fn_LocalDt(Session("offset"))
            cboType.Attributes.Add("OnLoad", "return fntype1();")
            txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))

            If (Not Request.QueryString("id") Is Nothing) Then
                hidReceiptid.Value = Request.QueryString("id").ToString()
            Else
                hidReceiptid.Value = 0
            End If
            '  hidCustomerid.Value =  

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("Receiptflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("Receiptflag")
            Else
                hidmode.Value = "0"
            End If
            Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")
            Me.RegisterStartupScript("Type", "<script language='javascript'>fntype();</script>")

            chkCash.Checked = True
            If chkCash.Checked = True Then
                Me.RegisterStartupScript("ChCash", "<script language='javascript'>fnchequedel();</script>")
            End If

            If Not Page.IsPostBack Then

                hidGridFormat.Value = dbac.fnFormatGrid("GD_Receipts", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                strparam = ""
                ArSQL.Add("SP_01091_S_AdjTypes")
                ArTblNm.Add("AdjType")
                ArParam.Add(strparam)
                strparam = ""


                If Request.QueryString("id") <> 0 And Session("Receiptflag") <> Nothing Then
                    strparam = dbac.fn_concat("ReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("SP_01096_S_Receipts")
                    ArParam.Add(strparam)
                    ArTblNm.Add("Rep")
                End If


                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()

                    dbac.sb_SelectInAssign(cboAdjustmentType, "Name", "Adjustmentid", ds.Tables("AdjType"))
                    dbac.sb_SelectInList(cboAdjustmentType, -1)

                    If cboAdjustmentType.Items.Count = 2 Then
                        cboAdjustmentType.SelectedIndex = "1"
                    End If


                    If Request.QueryString("id") <> 0 And Session("Receiptflag") <> Nothing Then
                        If (ds.Tables("Rep").Rows.Count > 0) Then

                            usrctrlCustomer.UsrCtrlEnabled = False
                            usrctrlCustomer.UsrCtrl_AcceptChanges()

                            Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ReceiptType")) Then
                                dbac.sb_SelectIn_AddList(cboType, ds.Tables("Rep").Rows(0)("RepTypeName"), ds.Tables("Rep").Rows(0)("ReceiptType"))
                                cboType.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("AdjustmentTypeID")) Then
                                dbac.sb_SelectIn_AddList(cboAdjustmentType, ds.Tables("Rep").Rows(0)("AdjustmentType"), ds.Tables("Rep").Rows(0)("AdjustmentTypeID"))
                                cboAdjustmentType.Enabled = False
                            End If


                            If hidyear.Value = ds.Tables("Rep").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("Rep").Rows(0)("No")) Then
                                    txtVoucherNo.Text = ds.Tables("Rep").Rows(0)("No")
                                    txtVoucherNo.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("Rep").Rows(0)("No")) Then
                                    txtVoucherNo.Text = ds.Tables("Rep").Rows(0)("No") & "/" & ds.Tables("Rep").Rows(0)("Year")
                                    txtVoucherNo.Enabled = False
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Date")) Then
                                txtreqdt.Text = ds.Tables("Rep").Rows(0)("Date")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("Rep").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("CustomerName")) Then
                                'txtCustomer.Text = ds.Tables("Rep").Rows(0)("CustomerName")
                                'txtCustomer.Enabled = False
                                usrctrlCustomer.UsrCtrlText = ds.Tables("Rep").Rows(0)("CustomerName")
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("CustomerID")) Then
                                hidCustomerid.Value = ds.Tables("Rep").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrlValue = ds.Tables("Rep").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ChequeNumber")) Then
                                txtNo.Text = ds.Tables("Rep").Rows(0)("ChequeNumber")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ChequeDate")) Then
                                txtChqDate.Text = ds.Tables("Rep").Rows(0)("ChequeDate")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("ChequeBank")) Then
                                txtBankDeatails.Text = ds.Tables("Rep").Rows(0)("ChequeBank")
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Amount")) Then
                                txtAmount.Text = ds.Tables("Rep").Rows(0)("Amount")
                                txtAmount.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Against")) Then
                                hid_ChkAgainst.Value = ds.Tables("Rep").Rows(0)("Against")
                                dbac.sb_SelectIn_AddList(cboAgainst, ds.Tables("Rep").Rows(0)("AgainstName"), ds.Tables("Rep").Rows(0)("Against"))
                            End If

                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Against")) Then
                                Dim intAgainst As Integer = ds.Tables("Rep").Rows(0)("Against")
                                If intAgainst = 1 Then
                                    cboAgainst.Enabled = False
                                Else
                                    griddisplay(sender, e)
                                End If
                            End If
                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("UnAdjustedAmount")) Then
                                txtUnAdjAmt.Text = ds.Tables("Rep").Rows(0)("UnAdjustedAmount")

                            End If


                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Remarks")) Then
                                txtNarration.Text = ds.Tables("Rep").Rows(0)("Remarks")
                            End If
                            If Not IsDBNull(ds.Tables("Rep").Rows(0)("Mode")) Then
                                Dim inttype As Int16
                                inttype = ds.Tables("Rep").Rows(0)("Mode")
                                If inttype = 1 Then
                                    chkCash.Checked = True
                                ElseIf inttype = 2 Then
                                    chkCheque.Checked = True
                                Else
                                    chkDD.Checked = True
                                End If
                            End If
                            btnSearch.Style.Add("display", "none")
                            btnnew.Style.Add("display", "none")
                            btnfill.Visible = False
                        End If
                    End If

                End If
            End If
            '   Session("sessionPopUpQuery") = " tmsales.Customerid =" & hidCustomerid.Value & " and tmsales.branchid=" & Session("branchid")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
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
                End If
            End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            'If (strDateRights.ToLower = "y") Then
            '    divdt.Style.Add("Display", "table-cell")
            'Else
            '    divdt.Style.Add("Display", "none")
            'End If
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.RECEIPTS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub griddisplay(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidagainst.ValueChanged
        Try
            Dim dt As New DataTable
            Dim obj As Object
            hidcustomerchage.Value = True
            If cboAgainst.SelectedValue = "2" Then
                Me.THIRDLEVEL.Visible = False
                lblagainst.Visible = True
                pnlgrid.Update()
                txtUnAdjAmt.Text = txtAmount.Text
                pnlUnAdjAmount.Update()
                btnfill.Visible = False
                pnlAutofill.Update()
            Else
                Me.THIRDLEVEL.Visible = True
                'lblagainst.Text = ""
                lblagainst.Visible = False
                pnlgrid.Update()
                If hidReceiptid.Value = "0" Then
                    btnfill.Visible = True
                    pnlautofill.Update()
                End If

                End If
                If cboType.SelectedValue = 2 Then
                    'lblAdjtype.CssClass = "viscol"
                    'cboAdjustmentType.CssClass = "viscol"
                    'cboAgainst.Enabled = False
                    lblAdjtype.Style.Add("display", "table-cell")
                    cboAdjustmentType.Style.Add("display", "table-cell")
                    cboAgainst.Enabled = False
                Else
                    'lblAdjtype.CssClass = "hiddencol"
                    'cboAdjustmentType.CssClass = "hiddencol"
                    lblAdjtype.Style.Add("display", "none")
                    cboAdjustmentType.Style.Add("display", "none")
                    cboAgainst.Enabled = True
            End If
            If cboType.SelectedValue <> "2" Then
                If chkCash.Checked = True Then
                    pnlCheque.Style.Add("display", "none")
                Else
                    pnlCheque.Style.Add("display", "table-cell")
                End If
            End If
            If cboAgainst.SelectedValue = "2" Then
                If (Session("Receiptflag") <> Nothing And Request.QueryString("id") <> 0) Then
                    lblagainst.Text = "Actually Collected as Advance later Adjusted"
                    dt = CType(Session("SessReceipt"), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessReceipt") = dt
                    Me.THIRDLEVEL.gridFill()
                End If
            End If
            lblErr.Text = ""
            pnlLblError.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub dropdowndisplay(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidtype.ValueChanged
        'If cboType.SelectedValue = 2 Then
        '    cboAdjustmentType.Visible = True
        '    lblAdjtype.Visible = True
        '    UpdatePanelSecond.Update()
        '    pnlCheck.Visible = False
        '    pnlCheque.Visible = False
        '    cboAgainst.SelectedItem.Text = "Sales"
        '    cboAgainst.Enabled = False
        '    Me.THIRDLEVEL.Visible = True
        '    UpdatePanelSecond.Update()
        'Else
        '    cboAdjustmentType.Visible = False
        '    lblAdjtype.Visible = False
        '    UpdatePanelSecond.Update()
        '    pnlCheck.Visible = True
        '    pnlCheque.Visible = False
        '    cboAgainst.Enabled = True
        'End If
    End Sub

    Protected Sub displaycheque(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidchkdetails.ValueChanged
        'If chkCash.Checked = True Then
        '    pnlCheque.Visible = False
        '    UpdatePanelSecond.Update()
        'ElseIf chkCheque.Checked = True Then
        '    lblCheDel.Text = "Cheque Details"
        '    pnlCheque.Visible = True
        '    UpdatePanelSecond.Update()
        'ElseIf chkDD.Checked = True Then
        '    lblCheDel.Text = "DD Details"
        '    pnlCheque.Visible = True
        '    UpdatePanelSecond.Update()
        'End If
    End Sub

    'Protected Sub totalchk(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidtesting.ValueChanged

    '    Dim GVIdeaGrid As New GridView
    '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
    '    Dim txtCurrCollected As TextBox = CType(headerRow.FindControl("txt_CurrCollected"), TextBox)
    '    Dim dt As DataTable = CType(HttpContext.Current.Session("SessReceipt"), DataTable)
    '    Dim dritem() As DataRow
    '    If dt.Rows.Count > 0 Then
    '        hidtotal.Value = Val(hidtotal.Value) + Val(txtCurrCollected.Text) + dt.Rows(0)("CurrCollected")
    '    Else
    '        hidtotal.Value = Val(hidtotal.Value) + Val(txtCurrCollected.Text)
    '    End If
    'End Sub

    Protected Sub autofill(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidtesting.ValueChanged
        Try
            Dim dtinvoice As DataTable = CType(HttpContext.Current.Session("SessReceipt"), DataTable)
            Dim obj As Object
            Dim strparam
            strparam = dbac.fn_concat("CustomerId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidCustomerid.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01099_S_Invoices", strparam, "Autofill")
            dtinvoice = ds.Tables("Autofill")
            Dim dblAmount As Double
            Dim against As Integer
            dblAmount = CDbl(txtAmount.Text)
            against = cboAgainst.SelectedValue
            Dim intIndex As Int16
            hidtotal.Value = 0
            If against <> 2 Then
                For intIndex = 0 To dtinvoice.Rows.Count - 1
                    If (CDbl(dblAmount - hidtotal.Value) <= 0) Then
                        Exit For
                    End If
                    If (CDbl(dblAmount - hidtotal.Value) >= dtinvoice.Rows(intIndex)("PrevBalance")) Then
                        dtinvoice.Rows(intIndex)("CurrCollected") = dtinvoice.Rows(intIndex)("PrevBalance")
                        hidtotal.Value = CDbl(hidtotal.Value) + CDbl(dtinvoice.Rows(intIndex)("PrevBalance"))
                        dtinvoice.Rows(intIndex)("NewBalance") = 0
                    Else
                        dtinvoice.Rows(intIndex)("CurrCollected") = CDbl(dblAmount - hidtotal.Value)
                        hidtotal.Value = CDbl(hidtotal.Value) + CDbl(dblAmount - hidtotal.Value)
                        dtinvoice.Rows(intIndex)("NewBalance") = dtinvoice.Rows(intIndex)("PrevBalance") - dtinvoice.Rows(intIndex)("CurrCollected")
                    End If
                Next
            End If
            Dim drDel() As DataRow
            drDel = dtinvoice.Select("CurrCollected=0")
            For intIndex = 0 To drDel.Length - 1
                Dim delIndex As Int16 = dtinvoice.Rows.IndexOf(drDel(intIndex))
                dtinvoice.Rows(delIndex).Delete()
            Next
            dtinvoice.AcceptChanges()
            txtUnAdjAmt.Text = CDbl(txtAmount.Text) - CDbl(hidtotal.Value)
            pnlUnAdjAmount.Update()
            If ds.Tables("Autofill").Rows.Count > 0 Then
                Session("SessReceipt") = dtinvoice
                Me.THIRDLEVEL.gridFill()
                btnfill.Style.Add("display", "none")
                pnlautofill.Update()

                lblErr.Text = ""
                pnlLblError.Update()
            Else
                lblErr.Text = "Receipt Voucher Doesn't Existing for this Customer"
                pnlLblError.Update()

            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_Sessclr.ValueChanged
        Try
            Session("Receiptflag") = Nothing
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = Session("Receiptflag")
            If Not (Session("SessReceipt") Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessReceipt"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessReceipt") = dt
            End If
            Me.THIRDLEVEL.gridFill()
            txtAmount.Enabled = True
            txtUnAdjAmt.Enabled = True
            chkCash.Enabled = True
            chkCheque.Enabled = True
            chkDD.Enabled = True
            cboType.Enabled = True
            cboAdjustmentType.Style.Add("display", "none")
            lblAdjtype.Style.Add("display", "none")
            pnlCheque.Style.Add("display", "none")
            usrctrlCustomer.UsrCtrlText = " "
            usrctrlCustomer.UsrCtrlValue = "0"
            'btnfill.Style.Add("display", "table-cell")
            griddisplay(sender, e)
            btnfill.Visible = True
            pnlautofill.Update()
            THIRDLEVEL.sb_ctrlEnable()
            Session("Receiptflag") = Nothing
            lblErr.Text = ""
            pnlLblError.Update()
            'UpdatePanelSecond.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub CustomerChange(ByVal sender As Object, ByVal e As EventArgs) Handles hidcustomerchage.ValueChanged
        Try
            If hidReceiptid.Value = "0" Then
                If Not (Session("SessReceipt") Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessReceipt"), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessReceipt") = dt
                    Me.THIRDLEVEL.gridFill()
                End If
                btnfill.Style.Add("display", "table-cell")
                pnlautofill.Update()
                txtUnAdjAmt.Text = txtAmount.Text
                pnlUnAdjAmount.Update()
            End If
            lblErr.Text = ""
            pnlLblError.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
