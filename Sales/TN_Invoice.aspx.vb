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
Partial Class Sales_Invoice
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("PurchaseIndex") = Nothing
        Session("SalesIndex") = "4"
        
        Try
            '            Dim str As String = "<ControlDefinition>" _
            ' & "<Data        FieldNM='NO'                FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='ID'                FieldVal='0'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='Item_DetailId'     FieldVal='0'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='Item_DetailId_id'  FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='PartNumber'        FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='ItemId'            FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='ItemName'          FieldVal='test'                Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='TaxID'             FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='InvDetailId'       FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='FixedRate'         FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='Rate'              FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='IDisPer'           FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='CDisPer'           FieldVal='1'                   Insert='True' Update='True'></Data>" _
            ' & "<Data        FieldNM='SaleRate'          FieldVal='1'                   Insert='True' Update='True'></Data>" _
            '& "<Data        FieldNM='Qty'               FieldVal='1'                   Insert='True' Update='True'></Data>" _
            '& "<Txt         FieldNM='UOM'               FieldVal='1'                   Insert='True' Update='True'></Txt>" _
            '& "<Txt         FieldNM='UOMId'             FieldVal='1'                   Insert='True' Update='True'></Txt>" _
            '& "<Txt         FieldNM='Amount'            FieldVal='1'                   Insert='True' Update='True'></Txt>" _
            '& "<Txt         FieldNM='UOMScale'          FieldVal='1'                   Insert='True' Update='False'></Txt>" _
            ' & "<Txt         FieldNM='TaxPercent'        FieldVal='1'                   Insert='True' Update='True'></Txt>" _
            '& "<Txt         FieldNM='AllowDeletion'     FieldVal='1'                   Insert='True' Update='True'></Txt>" _
            '& "</ControlDefinition>"
            '            Session()("SIAddXMl") = str
            sb_ModuleDet()

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            lblocmessage.Text = ""
            UpdatePanelCtrl.Update()

           

            Dim astrData2 As New ArrayList
            Dim astrSql2 As New ArrayList
            Dim astrNme2 As New ArrayList
            Dim dspi As New DataSet

            astrData2.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1) & _
                        dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0))
            astrSql2.Add("SP_00503_S_GetPrevInvNo")
            astrNme2.Add("SelPrevInv")


            dspi = dbac.fn_sp_DataSetTblNm(astrSql2, astrData2, astrNme2)

            If Not dspi Is Nothing Then
                If dspi.Tables("SelPrevInv").Rows.Count > 0 Then
                    If Not IsDBNull(dspi.Tables("SelPrevInv").Rows(0)("LtNO")) Then
                        lblprevinvno.Text = dspi.Tables("SelPrevInv").Rows(0)("LtNO")
                        pnlprevinvno.Update()
                    End If
                End If
            End If

            dspi = Nothing
            Dim txt_SearchCtrl As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
            txt_SearchCtrl.CssClass = "txtbox"

            If Page.IsPostBack Then Exit Sub


            If Not Request.QueryString("id") Is Nothing Then
                hidpb.Value = Request.QueryString("id")
            Else
                hidpb.Value = "0"
            End If

            If (Session("invoiceflag") <> Nothing And hidpb.Value <> "0") Then
                hidmode.Value = Session("invoiceflag")
                Session("invoiceflag") = Nothing
            Else
                hidmode.Value = "0"
            End If
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")




            btnSearchExe.Attributes.Add("onclick", "fnExecutivePopup()")


            Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
            ScriptManager1.SetFocus(pn)

            hidGridFormat.Value = dbac.fnFormatGrid("GD_SalesInvoice", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormatLabour.Value = dbac.fnFormatGrid("InvoiceLabourBill", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            '-----------------------------------------------------------------------------
            Dim SNO As New DataColumn("SNO")
            Dim SaleServiceDetailID As New DataColumn("SaleServiceDetailID")
            Dim SaleID As New DataColumn("SaleID")
            Dim JobID As New DataColumn("JobID")
            Dim JobServiceID As New DataColumn("JobServiceID")
            Dim DescriptionLC As New DataColumn("Description")
            Dim Amount_Item As New DataColumn("Amount_Item")
            Dim Amount_Tax As New DataColumn("Amount_Tax")
            Dim AmountLC As New DataColumn("Amount")
            Dim ICURRENT_AMDLC As New DataColumn("ICURRENT_AMD")


            Dim DTLC As New DataTable
            DTLC.Columns.Add(SNO)
            DTLC.Columns.Add(SaleServiceDetailID)
            DTLC.Columns.Add(SaleID)
            DTLC.Columns.Add(JobID)
            DTLC.Columns.Add(JobServiceID)
            DTLC.Columns.Add(DescriptionLC)
            DTLC.Columns.Add(Amount_Item)
            DTLC.Columns.Add(Amount_Tax)
            DTLC.Columns.Add(AmountLC)
            DTLC.Columns.Add(ICURRENT_AMDLC)

            Session("InvLabChg") = DTLC


            '-----------------------------------------------------------------------------

            


            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")


            Me.RegisterStartupScript("DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & ConfigurationManager.AppSettings("ContentId").ToString() & "_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")

            If Not Page.IsPostBack Then
                Dim dt1 As New DataTable()
                Dim OtherChargesId As New DataColumn("OtherChargesId")
                Dim OtherCharges As New DataColumn("OtherCharges")
                Dim Amount As New DataColumn("OtherAmount")
                Dim DCPurchaseBillOtherID As New DataColumn("SaleOtherID")
                Dim ICurrent_AMD As New DataColumn("ICurrent_AMD")
                dt1.Columns.Add(OtherCharges)
                dt1.Columns.Add(OtherChargesId)
                dt1.Columns.Add(Amount)
                dt1.Columns.Add(DCPurchaseBillOtherID)
                dt1.Columns.Add(ICurrent_AMD)

                Session("DT_OthCharge") = dt1
                btnOtherGridUpdate.Visible = False
                btnOtherGridAdd.Attributes.Add("Onclick", "return fnothergrid();")
                btnOtherGridUpdate.Attributes.Add("Onclick", "return fnothergrid();")
                loadDropdown()
            End If


            If Not Request.QueryString("customerid") Is Nothing Then
                hidcustomerid.Value = Request.QueryString("customerid")
                usrctrlCustomer.UsrCtrlValue = Request.QueryString("customerid")
                usrctrlCustomer.UsrCtrl_AcceptChanges()
            Else
                hidcustomerid.Value = ""
            End If

            If Not Request.QueryString("customername") Is Nothing Then
                usrctrlCustomer.UsrCtrlText = Request.QueryString("customername")
                usrctrlCustomer.UsrCtrl_AcceptChanges()
            Else
                usrctrlCustomer.UsrCtrlText = ""
                usrctrlCustomer.UsrCtrl_AcceptChanges()
            End If




            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            'User Rights
            If hidpb.Value <> "0" Then
                astrData.Add(dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0))
                astrSql.Add("SP_00485_S_Sales")
                astrNme.Add("SelPI")
            End If


            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsServiceTaxRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSTR")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.ServiceTaxPercent_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSTP")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsSORequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelSO")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsSDCRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelDC")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.IsJobRequired_Invoice, 0))
            astrSql.Add("SP_00502_S_GetKeyOptions")
            astrNme.Add("SelJob")


            astrData.Add("")
            astrSql.Add("sp_00401_s_TaxVat")
            astrNme.Add("SelVAT")

            astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 0))
            astrSql.Add("SP_00362_S_StockPointsBranch")
            astrNme.Add("Selsp")

            astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 1) & _
             dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpyear.Value, 0))
            astrSql.Add("SP_00503_S_GetPrevInvNo")
            astrNme.Add("SelPrevInv")

            'astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 0))
            'astrSql.Add("sp_00806_S_Executive")
            'astrNme.Add("SalExe")


            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                sb_Rights()



                If ds.Tables("SelSTR").Rows.Count > 0 And ds.Tables("SelSTP").Rows.Count > 0 Then
                    hidservicetaxyesno.Value = ds.Tables("SelSTR").Rows(0)("Value").ToString.ToLower
                    If hidpb.Value = "0" Then
                        hidservicetaxpercent.Value = ds.Tables("SelSTP").Rows(0)("Value")
                        gvLabour.Columns(4).HeaderText = gvLabour.Columns(4).HeaderText & " " & hidservicetaxpercent.Value & "%"
                    Else
                        hidservicetaxpercent.Value = ds.Tables("SelPI").Rows(0)("ServiceTaxPercent")
                        gvLabour.Columns(4).HeaderText = gvLabour.Columns(4).HeaderText & " " & hidservicetaxpercent.Value & "%"
                    End If
                End If

                'dbac.sb_SelectInAssign_SI(cboSalesExecutive, "Name", "ExecutiveID", ds.Tables("SalExe"))
                'cboSalesExecutive.SelectedValue = Session("empid")

                Dim lstDirect As New ListItem("Direct", "1")
                Dim lstSO As New ListItem("Sales Order", "2")
                Dim lstDC As New ListItem("DC Sales", "3")
                Dim lstJob As New ListItem("Job No", "4")

                If ds.Tables("Seljob").Rows(0)("Value").ToString.ToLower = "required" Then
                    cboBillAgainst.Items.Add(lstJob)
                Else
                    If cboBillAgainst.Items.Contains(lstJob) Then
                        cboBillAgainst.Items.Remove(lstJob)
                    End If
                End If
                If ds.Tables("Seldc").Rows(0)("Value").ToString.ToLower = "required" Then
                    cboBillAgainst.Items.Add(lstDC)
                    If cboBillAgainst.Items.Contains(lstDirect) Then
                        cboBillAgainst.Items.Remove(lstDirect)
                    End If
                    If cboBillAgainst.Items.Contains(lstSO) Then
                        cboBillAgainst.Items.Remove(lstSO)
                    End If
                ElseIf ds.Tables("Seldc").Rows(0)("Value").ToString.ToLower = "not required" Then
                    If cboBillAgainst.Items.Contains(lstDC) Then
                        cboBillAgainst.Items.Remove(lstDC)
                    End If
                ElseIf ds.Tables("Seldc").Rows(0)("Value").ToString.ToLower = "optional" Then
                    cboBillAgainst.Items.Add(lstDC)
                    If ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "required" Then
                        cboBillAgainst.Items.Add(lstSO)
                    End If
                End If

                If ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "required" Then
                    cboBillAgainst.Items.Add(lstSO)
                ElseIf ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "optional" Then
                    cboBillAgainst.Items.Add(lstSO)
                    cboBillAgainst.Items.Add(lstDirect)
                ElseIf ds.Tables("Selso").Rows(0)("Value").ToString.ToLower = "not required" Then
                    cboBillAgainst.Items.Add(lstDirect)
                End If

                If cboBillAgainst.SelectedValue <> "1" Then
                    If cboBillAgainst.Items.Contains(lstDirect) Then
                        cboBillAgainst.SelectedValue = "1"
                    End If
                End If

                chkIsVat.Checked = True
                cboTax.Enabled = False

                If hidservicetaxyesno.Value = "yes" Then
                    gvLabour.Columns(4).Visible = True
                Else
                    gvLabour.Columns(4).Visible = False
                End If

                dbac.sb_SelectInAssign_SI(cboTax, "Name", "TaxID", ds.Tables("SelVAT"))
                ' dbac.sb_SelectInList(cboTax, "-1")
                dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("Selsp"))
                ' dbac.sb_SelectInList(cboStockPoint, "1")


                CalculateTotals()

                If hidpb.Value <> "0" Then

                    If Page.IsPostBack Then Exit Sub




                    txt_SearchCtrl.CssClass = "txtbox_bold"




                    Dim dtpb As System.Data.DataTable
                    dtpb = CType(Session("SessSI"), System.Data.DataTable)
                    dtpb = ds.Tables("SelPI1")
                    Session("SessSI") = dtpb

                  



                    Dim dtother As System.Data.DataTable
                    dtother = ds.Tables("SelPI2")
                    Session("DT_OthCharge") = dtother
                    If dtother.Rows.Count > 0 Then
                        grdOthercharge.DataSource = dtother
                        grdOthercharge.DataBind()
                    End If

                    dtpb = New Data.DataTable
                    dtpb = ds.Tables("SelPI3")

                    Session("InvTax") = dtpb

                    gvtax.DataSource = dtpb
                    gvtax.DataBind()

                    Session("InvLabChg") = ds.Tables("SelPI4")
                   
                    If ds.Tables("SelPI").Rows(0)("Against") = 4 Then
                        gvLabour.DataSource = ds.Tables("SelPI4")
                        gvLabour.DataBind()
                        Dim inv As New Grid_SalesInvoice
                        inv.GetParentObj(Me.THIRDLEVEL)
                        inv.FillLaborCharge()
                    End If

                    Dim dttot As New DataTable()
                    Dim drtot As DataRow
                    Dim Description As New DataColumn("Description")
                    Dim Amount As New DataColumn("Amount")

                    dttot.Columns.Add(Description)
                    dttot.Columns.Add(Amount)

                    drtot = dttot.NewRow
                    drtot("Description") = "Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Tax Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalTaxAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Other Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalOtherAmount"), "F")
                    dttot.Rows.Add(drtot)


                    usrctrlCustomer.UsrCtrlEnabled = False
                    usrctrlCustomer.UsrCtrl_AcceptChanges()

                    If ds.Tables("SelPI").Rows(0)("Against") = 4 Or ds.Tables("SelPI").Rows(0)("Against") = 1 Then
                        drtot = dttot.NewRow
                        drtot("Description") = "Total Labor Charges"
                        drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalServiceAmount"), "F")
                        dttot.Rows.Add(drtot)

                        If hidservicetaxyesno.Value = "yes" Then
                            drtot = dttot.NewRow
                            drtot("Description") = "Total Service Tax Amount"
                            drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalServiceTaxAmount"), "F")
                            dttot.Rows.Add(drtot)
                        End If
                    End If

                    drtot = dttot.NewRow
                    drtot("Description") = "Sub Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("SubTotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Round Off"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("RoundOff"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Grand Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("GrandTotalAmount"), "F")
                    dttot.Rows.Add(drtot)

                    dttot.AcceptChanges()

                    gvtotal.DataSource = dttot
                    gvtotal.DataBind()




                    If ds.Tables("SelPI").Rows.Count > 0 Then
                        Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("No")) Then
                            If Session("FinYear") <> ds.Tables("SelPI").Rows(0)("Year") Then
                                txtVNO.Text = ds.Tables("SelPI").Rows(0)("No") & "/" & ds.Tables("SelPI").Rows(0)("Year")
                            Else
                                txtVNO.Text = ds.Tables("SelPI").Rows(0)("No")
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("SelPI").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("SelPI").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CustomerID")) Then
                            hidcustomerid.Value = ds.Tables("SelPI").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Name")) Then
                            usrctrlCustomer.UsrCtrlText = ds.Tables("SelPI").Rows(0)("Name")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("SelPI").Rows(0)("Remarks")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("BranchID")) Then
                            hidbranch.Value = ds.Tables("SelPI").Rows(0)("BranchID")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Year")) Then
                            hidpyear.Value = ds.Tables("SelPI").Rows(0)("Year")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SaleType")) Then
                            cboInvoiceType.SelectedValue = ds.Tables("SelPI").Rows(0)("SaleType")
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("IsVat")) Then
                            If ds.Tables("SelPI").Rows(0)("IsVat") = 0 Then
                                chkIsVat.Checked = False
                                cboTax.Enabled = True
                                cboTax.SelectedValue = ds.Tables("SelPI").Rows(0)("TaxID")
                            Else
                                chkIsVat.Checked = True
                                cboTax.Enabled = False
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("StockPointID")) Then
                            cboStockPoint.SelectedValue = ds.Tables("SelPI").Rows(0)("StockPointID")
                        End If


                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("SalesExecutiveID")) Then
                            ExecutiveSearch.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("SalesExecutiveID")
                            ExecutiveSearch.UsrCtrlText = GetExecutiveName(ds.Tables("SelPI").Rows(0)("SalesExecutiveID"))
                            ExecutiveSearch.UsrCtrl_AcceptChanges()
                        End If


                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Against")) Then
                            cboBillAgainst.SelectedValue = ds.Tables("SelPI").Rows(0)("Against")
                            cboBillAgainst.Enabled = False

                            If ds.Tables("SelPI").Rows(0)("Against") = 1 Or ds.Tables("SelPI").Rows(0)("Against") = 2 Then

                                cboStockPoint.Enabled = True
                            Else
                                cboStockPoint.Enabled = False
                            End If
                            If ds.Tables("SelPI").Rows(0)("Against") = 1 Then
                                txtReference.Enabled = False
                                pnlFOURTHLEVEL.Style.Add("display", "table-cell")
                                ScriptManager1.SetFocus(ExecutiveSearch.FindControl("txtsearch"))
                            Else
                                txtReference.Enabled = True
                                pnlFOURTHLEVEL.Style.Add("display", "none")
                                ScriptManager1.SetFocus(txtReference)
                            End If

                            If ds.Tables("SelPI").Rows(0)("Against") = 4 Then
                                pLabour.Style.Add("display", "table-cell")
                            Else
                                pLabour.Style.Add("display", "none")
                            End If
                        End If

                    End If
                End If
            End If

            Me.RegisterStartupScript("close13", "<SCRIPT type=text/javascript>fnaggrid()</SCRIPT>")
            cboBillAgainst.Attributes.Add("onchange", "fnaggrid();BillAgainstChanged()")

            If (cboBillAgainst.SelectedItem.Value = "2") Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
            ElseIf cboBillAgainst.SelectedItem.Value = "3" Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
            ElseIf cboBillAgainst.SelectedItem.Value = "4" Then
                Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and jobbranchid=" & Session("branchid") & " and JobID NOT IN (SELECT ISNULL(JobID,0) FROM txSales)"
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub btnOtherGridAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
            Dim dr2() As DataRow = dt.Select("OtherChargesId=" & cboOthercharges.SelectedItem.Value)

            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
            UpdatePanelCtrl.Update()

            If dr2.Length > 0 Then
                lblocmessage.Text = "Other Charges Duplication"
                UpdatePanelCtrl.Update()
                Exit Sub
            End If
            Dim dr As DataRow
            If Not dt Is Nothing Then
                dr = dt.NewRow
                dr("OtherChargesId") = cboOthercharges.SelectedItem.Value
                dr("OtherCharges") = cboOthercharges.SelectedItem.Text
                dr("OtherAmount") = txtAmount.Text
                dr("SaleOtherID") = 0
                dr("ICURRENT_AMD") = "I"
                dt.Rows.Add(dr)
            End If
            dt.AcceptChanges()
            Session("DT_OthCharge") = dt
            grdOthercharge.DataSource = dt
            grdOthercharge.DataBind()
            CalculateTotals()
            Call gridctrclear()
            ScriptManager1.SetFocus(cboOthercharges)

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub btnOtherGridUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            CalculateTotals()

            dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
            

            If Not dt Is Nothing Then
                dt.Rows(intind)("OtherAmount") = txtAmount.Text
                dt.Rows(intind)("ICURRENT_AMD") = "U"
            End If
            dt.AcceptChanges()
            Session("DT_OthCharge") = dt
            grdOthercharge.DataSource = dt
            grdOthercharge.DataBind()
            CalculateTotals()
            Call gridctrclear()
            ScriptManager1.SetFocus(cboOthercharges)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub grdOthercharge_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdOthercharge.RowDeleting

    End Sub

    Protected Sub btnOtherGridReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOtherGridReset.Click
        gridctrclear()
        ScriptManager1.SetFocus(cboOthercharges)
    End Sub

    Sub gridctrclear()
        Try
            btnOtherGridAdd.Visible = True
            btnOtherGridUpdate.Visible = False
            cboOthercharges.SelectedValue = "-1"
            txtAmount.Text = ""
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub loadDropdown()
        Try

            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            ArSQL.Add("sp_00411_s_OtherCharges")
            AlTabname.Add("OthCharge")
            ArParam.Add(strparam)
            ds2 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
            If Not ds2 Is Nothing Then
                If (ds2.Tables(0).Rows.Count > 0) Then
                    dbac.sb_SelectInAssign_SI(cboOthercharges, "Name", "OtherChargeID", ds2.Tables("OthCharge"))
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub grdOthercharge_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdOthercharge.RowCommand
        Try

            intind = e.CommandArgument
            dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
            If e.CommandName = "Select" Then
                cboOthercharges.SelectedValue = dt.Rows(intind)("otherchargesid")
                txtAmount.Text = dt.Rows(intind)("OtherAmount")
                btnOtherGridAdd.Visible = False
                btnOtherGridUpdate.Visible = True
            ElseIf e.CommandName = "Delete" Then
                If dt.Rows(intind)("SaleOtherID") <> 0 Then
                    hidOtherDelete.Value += CType(dt.Rows(intind)("SaleOtherID"), String) & ","
                End If
                dt.Rows(intind).Delete()
                dt.AcceptChanges()
                Session("DT_OthCharge") = dt
                grdOthercharge.DataSource = dt
                grdOthercharge.DataBind()
                Session("DT_OthDelete") = hidOtherDelete.Value
            End If
            CalculateTotals()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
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

            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If

            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

            If (arRights(5).ToLower = "y") Then
                hidqtyoverride.Value = "1"
            Else
                hidqtyoverride.Value = "0"
            End If


            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.INVOICE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Protected Sub Hidvat_tax_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidvat_tax.ValueChanged

        Dim ds2 As New DataSet
        Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
        ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
        If Not ds2 Is Nothing Then
            If ds2.Tables("Tax").Rows.Count > 0 Then
                taxpercent.Value = ds2.Tables("Tax").Rows(0)("Tax")
                pnlHidden.Update()
            End If
        End If

        Call ReCalculateTax()
        THIRDLEVEL.LoadTaxGrid()
        Dim inv As New Grid_SalesInvoice
        Dim gv As GridView, obj As Object

        obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        inv.GetParentObj(Me.THIRDLEVEL)
        inv.HideCol(gv)

    End Sub
    Private Sub ReCalculateTax()

        Dim dt As DataTable, intCnt As Integer, bolModified As Boolean = False

        dt = CType(Session("SessSI"), DataTable)


        If chkIsVat.Checked = True Then
            For intCnt = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intCnt)("fixedrate")) Then
                    dt.Rows(intCnt)("Rate") = dt.Rows(intCnt)("fixedrate") / CDbl((1 + (dt.Rows(intCnt)("TaxPercent") / 100)))
                    dt.Rows(intCnt)("SaleRate") = dt.Rows(intCnt)("Rate") - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("IDisPer")) - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("CDisPer"))
                    dt.Rows(intCnt)("Amount") = dt.Rows(intCnt)("SaleRate") * dt.Rows(intCnt)("Qty")
                    dt.Rows(intCnt)("ICURRENT_AMD") = "U"
                    dt.AcceptChanges()
                    bolModified = True
                End If
            Next
        Else
            Dim ds2 As New DataSet
            Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
            ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
            If Not ds2 Is Nothing Then
                If ds2.Tables("Tax").Rows.Count > 0 Then
                    For intCnt = 0 To dt.Rows.Count - 1
                        If Not IsDBNull(dt.Rows(intCnt)("fixedrate")) Then
                            dt.Rows(intCnt)("Rate") = dt.Rows(intCnt)("fixedrate") / CDbl((1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                            dt.Rows(intCnt)("SaleRate") = dt.Rows(intCnt)("Rate") - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("IDisPer")) - ((dt.Rows(intCnt)("Rate") / 100) * dt.Rows(intCnt)("CDisPer"))
                            dt.Rows(intCnt)("Amount") = dt.Rows(intCnt)("SaleRate") * dt.Rows(intCnt)("Qty")
                            dt.Rows(intCnt)("ICURRENT_AMD") = "U"
                            dt.AcceptChanges()
                            bolModified = True
                        End If
                    Next
                End If
            End If
        End If

        Session("SessSI") = dt


        If bolModified Then Me.THIRDLEVEL.gridFill()

    End Sub
    Public Sub CalculateTotals()

        Try

            Dim salesinv As Grid_SalesInvoice = New Grid_SalesInvoice
            salesinv.GetParentObj(Me.THIRDLEVEL)
            salesinv.CalculateTotals()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub hidBAChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidBAChange.ValueChanged

        Dim gv As GridView, obj As Object

        Dim dt As System.Data.DataTable
        dt = CType(Session("SessSI"), System.Data.DataTable)
        dt.Rows.Clear()
        Session("SessSI") = dt

        obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False

        Dim dtLC As DataTable
        dtLC = CType(Session("InvLabChg"), DataTable)
        dtLC.Clear()
        Session("InvLabChg") = dtLC

        Dim pi As New Grid_SalesInvoice
        pi.GetParentObj(Me.THIRDLEVEL)
        pi.HideCol(gv)

        If cboBillAgainst.SelectedValue = "4" Then
            pi.FillLaborCharge()
        ElseIf cboBillAgainst.SelectedValue = "1" Then
            obj = FOURTHLEVEL.FindControl("SECONDLEVEL")
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False
        End If


        THIRDLEVEL.LoadTaxGrid()

        If (cboBillAgainst.SelectedItem.Value = "2") Then
            Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
        ElseIf cboBillAgainst.SelectedItem.Value = "3" Then
            Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and tm.branchid=" & Session("branchid")
        ElseIf cboBillAgainst.SelectedItem.Value = "4" Then
            Session("sessionPopUpQuery") = " customerid =" & hidcustomerid.Value & " and jobbranchid=" & Session("branchid") & " and JobID NOT IN (SELECT ISNULL(JobID,0) FROM txSales)"
        End If

    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Protected Sub customerselected_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        If cboBillAgainst.SelectedValue <> "1" Then
            hidBAChange_ValueChanged(sender, e)
            Exit Sub
        End If


        Dim dt As DataTable = CType(Session("SessSI"), System.Data.DataTable)
        Dim dr As DataRow, bolmodified As Boolean = False

        For Each dr In dt.Rows

            Dim strparam As String, ds3 As DataSet

            strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr("PartNumber"), 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcustomerid.Value, 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 0)

            ds3 = dbac.fn_sp_DataSet("sp_00494_S_ItemsDet", strparam)


            If Not ds3 Is Nothing Then

                If ds3.Tables(0).Rows.Count > 0 Then

                    dr("TaxPercent") = ds3.Tables(0).Rows(0)("TaxPercent")
                    dr("TaxID") = ds3.Tables(0).Rows(0)("TaxID")
                    If chkIsVat.Checked = True Then
                        dr("Rate") = ds3.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds3.Tables(0).Rows(0)("TaxPercent") / 100)))
                    Else
                        Dim ds4 As New DataSet
                        Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
                        ds4 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                        If Not ds4 Is Nothing Then
                            If ds4.Tables("Tax").Rows.Count > 0 Then
                                dr("Rate") = ds3.Tables(0).Rows(0)("fixedrate") / CDbl((1 + (ds4.Tables("Tax").Rows(0)("Tax") / 100)))
                                taxpercent.Value = ds4.Tables("Tax").Rows(0)("Tax")
                                pnlHidden.Update()
                            End If
                        End If
                    End If
                    If ds3.Tables(0).Rows(0)("IsCustomerRate") = True Then

                        dr("SaleRate") = dr("Rate")
                        dr("IDisPer") = 0
                        dr("CDisPer") = 0
                    Else

                        dr("SaleRate") = dr("Rate") - ((dr("Rate") / 100) * ds3.Tables(0).Rows(0)("idisper")) - ((dr("Rate") / 100) * ds3.Tables(0).Rows(0)("cdisper"))
                        dr("IDisPer") = ds3.Tables(0).Rows(0)("idisper")
                        dr("CDisPer") = ds3.Tables(0).Rows(0)("cdisper")
                    End If

                    dr("FixedRate") = ds3.Tables(0).Rows(0)("fixedrate")
                    dr("Amount") = dr("SaleRate") * dr("Qty")
                    dt.AcceptChanges()
                    bolmodified = True
                End If
            End If
        Next



        If bolmodified Then
            Session("SessSI") = dt
            THIRDLEVEL.LoadTaxGrid()
            Dim inv As New Grid_SalesInvoice
            Dim gv As GridView, obj As Object

            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            inv.GetParentObj(Me.THIRDLEVEL)
            inv.HideCol(gv)
            Me.THIRDLEVEL.gridFill()
        End If

    End Sub
    Protected Sub formreset_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)


        Session("invoiceflag") = Nothing
        hidBAChange_ValueChanged(sender, e)
        dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        Session("DT_OthCharge") = dt
        grdOthercharge.DataSource = dt
        grdOthercharge.DataBind()
        pnlOTherCharges.Update()
        hidbranch.Value = Session("BranchID")
        hidpyear.Value = Session("FinYear")
        txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
        '  UpdatePaneldate.Update()
        usrctrlCustomer.UsrCtrlEnabled = True
        usrctrlCustomer.UsrCtrl_AcceptChanges()

        Dim obj As Object

        obj = THIRDLEVEL.FindControl("SECONDLEVEL")



        Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
        Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
        Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)
        'btnadd.Style.Add("display", "table-cell")
        'btnUpdate.Style.Add("display", "none")
        'btnClear.Style.Add("display", "table-cell")

        btnadd.Visible = True
        btnUpdate.Visible = False
        btnClear.Visible = True

        obj = FOURTHLEVEL.FindControl("SECONDLEVEL")

        Dim btnaddl As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
        Dim btnUpdatel As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
        Dim btnClearl As Button = CType(obj.FindControl("btnClear"), Button)
        'btnaddl.Style.Add("display", "table-cell")
        'btnUpdatel.Style.Add("display", "none")
        'btnClearl.Style.Add("display", "table-cell")

        btnaddl.Visible = True
        btnUpdatel.Visible = False
        btnClearl.Visible = True


        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim lblsp As Label = headerRow.Cells(3).Controls(0)
        lblsp.Text = "Service Tax @ " & hidservicetaxpercent.Value & "%"









        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)


        hidmode.Value = "0"
        Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")
        Me.RegisterStartupScript("clearboxes", "<script language='javascript'>clearboxes();</script>")
        pnlHidden.Update()
        UpdatePanelCtrl.Update()
        ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))
       

    End Sub

    Protected Sub cboInvoiceType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    Protected Sub customerselected_ValueChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles customerselected.ValueChanged

    End Sub
    Private Function GetExecutiveName(ByVal ExecutiveID As Long) As String
        Dim dsexec As DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrNme As New ArrayList

        astrData.Add(dbac.fn_concat("@ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ExecutiveID, 0))
        astrSql.Add("SP_00122_S_Executives")
        astrNme.Add("SalExe")


        dsexec = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

        If Not dsexec Is Nothing Then
            If dsexec.Tables("SalExe").Rows.Count > 0 Then
                Return dsexec.Tables("SalExe").Rows(0)("Name")
            Else
                Return ""
            End If
        Else
            Return ""
        End If
    End Function

    Protected Sub formreset_ValueChanged1(ByVal sender As Object, ByVal e As System.EventArgs) Handles formreset.ValueChanged

    End Sub

    Protected Sub btnOtherGridAdd_Click1(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOtherGridAdd.Click

    End Sub
End Class
