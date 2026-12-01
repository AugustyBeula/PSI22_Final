Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Purchase_System_Purchase_bill
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim lngsearchlist As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("PurchaseIndex") = "3"
        Session("SalesIndex") = Nothing
        Session("OtherChargesIndex") = 3
        Session("OtherExpensesIndex") = 5

        hidbranch.Value = Session("BranchID")
        hidpyear.Value = Session("FinYear")

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If


        'lblLastVoucherNo.Text = sl.fnLastVNO("tmDCPurchaseBills")
        'pnlLastVoucherNo.Update()

        Dim strBill As Long
        Dim strReceipt As Long
        strBill = CLng(lngsearchlist.fnLastVNO("tmDCPurchaseBills"))
        strReceipt = CLng(lngsearchlist.fnLastVNO_FA("tmPurchaseReceipts", 1, 0))
        If strBill > strReceipt Then
            'lblLastPurReceiptNO.Text = lngsearchlist.fnLastVNO("tmPurchaseReceipts")
            lblLastVoucherNo.Text = strBill
            pnlLastVoucherNo.Update()
        Else
            lblLastVoucherNo.Text = strReceipt
            pnlLastVoucherNo.Update()
        End If

        sb_ModuleDet()

        Dim ReportFileNameMainMaster As String
        Dim xmlDoc As New XmlDocument()
        Dim speRootIdOther As String
        Dim specificRootName As String
        Dim speRootIdExp As String
        Dim xpathQuery As String
        Dim specificRootNode As XmlNode
        Dim sessionDtNameNode As XmlNode
        Dim sessionDelIdNameNode As XmlNode
        Dim xpathQueryother As String
        Dim specificRootNodeother As XmlNode
        Dim sessionDtNameNodeother As XmlNode
        Dim sessionDtDelNodeother As XmlNode
        Dim xpathQueryExp As String
        Dim specificRootNodeExp As XmlNode
        Dim sessionDtNameNodeExp As XmlNode
        Dim sessionDtDelNodeExp As XmlNode

        If Not Page.IsPostBack Then
            Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
            guidString = guid.ToString()
            hidGID.Value = guidString
        End If

        'Loading XML
        ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
        xmlDoc.Load(ReportFileNameMainMaster)

        specificRootName = "GD_PurchaseBill"
        speRootIdOther = "GD_PurBillOtherCharges"
        speRootIdExp = "GD_PurBillOtherExpense"

        ' Construct the XPath query to select the specific root node For Item Grid
        xpathQuery = String.Format("//{0}", specificRootName)
        specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
        ' Select the nodes to be updated
        sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
        sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")

        ' Construct the XPath query to select the specific root node for Othercharges
        xpathQueryother = String.Format("//{0}", speRootIdOther)
        specificRootNodeother = xmlDoc.SelectSingleNode(xpathQueryother)
        ' Select the nodes to be updated
        sessionDtNameNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDtName")
        sessionDtDelNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDelIdName")

        ' Construct the XPath query to select the specific root node for Othercharges
        xpathQueryExp = String.Format("//{0}", speRootIdExp)
        specificRootNodeExp = xmlDoc.SelectSingleNode(xpathQueryExp)
        ' Select the nodes to be updated
        sessionDtNameNodeExp = specificRootNodeExp.SelectSingleNode("properties/SessionDtName")
        sessionDtDelNodeExp = specificRootNodeExp.SelectSingleNode("properties/SessionDelIdName")

        ' Check if nodes are found and update their values by appending the GUID
        If sessionDtNameNode IsNot Nothing Then
            sessionDtNameNode.InnerText &= "_" & hidGID.Value
        End If

        If sessionDelIdNameNode IsNot Nothing Then
            sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
        End If
        If sessionDtNameNodeother IsNot Nothing Then
            sessionDtNameNodeother.InnerText &= "_" & hidGID.Value
        End If

        If sessionDtDelNodeother IsNot Nothing Then
            sessionDtDelNodeother.InnerText &= "_" & hidGID.Value
        End If

        If sessionDtNameNodeExp IsNot Nothing Then
            sessionDtNameNodeExp.InnerText &= "_" & hidGID.Value
        End If

        If sessionDtDelNodeExp IsNot Nothing Then
            sessionDtDelNodeExp.InnerText &= "_" & hidGID.Value
        End If

        'With retrys and delays Makes XML load easier while working in multiple systems at same time
        Dim maxRetries As Integer = 3
        Dim retryDelay As Integer = 2000 ' milliseconds
        Dim retryCount As Integer = 0
        While retryCount < maxRetries
            Try
                Dim xmlFilePath As String = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8_New.xml"
                xmlDoc.Save(xmlFilePath)
                Exit While ' Exit loop if save is successful
            Catch ex As IOException
                retryCount += 1
                System.Threading.Thread.Sleep(retryDelay)
            End Try
        End While

        If retryCount >= maxRetries Then
            ' Handle failure after multiple retries
            MsgBox("Failed to save XML file after multiple retries.")
        End If

        ''CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
        ''UpdatePanelCtrl.Update() 'shan table-cell
        If Page.IsPostBack Then Exit Sub

        If Not Page.IsPostBack Then
            HttpContext.Current.Session("SessPurBillID" & "_" & hidGID.Value) = Nothing
            hidSupplierStateID.Value = 0
            HidGSTScheme.Value = 0
            Dim straOpt As String = ""
            Dim dsaOpt As DataSet
            dsaOpt = dbac.fn_sp_DataSet("USP_00425_Options", straOpt)
            If Not dsaOpt Is Nothing Then
                If dsaOpt.Tables(0).Rows.Count > 0 Then
                    hidUomConvesion.Value = dsaOpt.Tables(0).Rows(0)("UomCnVersion")
                End If
            End If
        End If

        hidGridFormat.Value = dbac.fnFormatGridVer1("GD_PurchaseBill", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
        hidGridFormatOC.Value = dbac.fnFormatGridVer1("GD_PurBillOtherCharges", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

        Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")

        Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr1", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtSuppDate', ifFormat       :    'dd-M-y', button         :    'btnsuppdt', singleClick    :    false}); </SCRIPT>")

        txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        '  txtSuppDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

        Session("sessionquery") = "tmDC.branchid=" & Session("branchid") & " and tmDC.year=" & Session("Finyear")
        '  Session("sessionquery") = " tmDC.branchid=" & Session("branchid")

        If Not Request.QueryString("id") Is Nothing Then
            hidpb.Value = Request.QueryString("id")
        Else
            hidpb.Value = "0"
        End If

        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

        If (Session("PurchaseBillflag") <> Nothing And Request.QueryString("id") <> 0) Then
            hidmode.Value = Session("PurchaseBillflag")
        Else
            hidmode.Value = "0"
        End If

        If (Request.QueryString("FA_VFlag") = 1) Then
            hidmode.Value = 1
            Session("PurchaseBillflag") = 1
        End If

        Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrNme As New ArrayList

        astrData.Add("")
        astrSql.Add("sp_00401_s_TaxVat")
        astrNme.Add("SelVAT")

        astrData.Add("")
        astrSql.Add("SP_20357_S_aOptionsGST")
        astrNme.Add("GST")

        modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
        chkGST.Checked = True
        chkGST.Enabled = False
        chkIsVat.Checked = False
        chkIsVat.Enabled = False
        cboTax.Enabled = False
        Dim strParam As String = ""
        If hidpb.Value <> "0" And Session("PurchaseBillflag") <> Nothing Then
            strParam = dbac.fn_concat("DCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
            astrData.Add(strParam)
            astrSql.Add("SP_00389_S_DCPurchaseBills")
            astrNme.Add("SelDC")
        End If

        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

        If Not ds Is Nothing Then
            sb_Rights()
            dbac.sb_SelectInAssign_SI(cboTax, "Name", "TaxID", ds.Tables("SelVAT"))
            ' dbac.sb_SelectInList(cboTax, "-1")

            If ds.Tables("GST").Rows.Count > 0 Then
                hidGSTApplicable.Value = ds.Tables("GST").Rows(0)("GSTApplicable")
            End If

            If CDate(txtDate.Text) < CDate(hidGSTApplicable.Value) Then
                chkGST.Checked = True
                chkGST.Enabled = False
                chkIsVat.Enabled = False
                chkIsVat.Checked = False
                cboTax.Enabled = False
            Else
                chkGST.Checked = True
                chkGST.Enabled = False
                chkIsVat.Enabled = False
                chkIsVat.Checked = False
                cboTax.Enabled = False
            End If

            If hidpb.Value <> "0" And Session("PurchaseBillflag") <> Nothing Then

                Dim dtpb As System.Data.DataTable
                dtpb = CType(Session("SessPurBill" & "_" & hidGID.Value), System.Data.DataTable)
                dtpb = ds.Tables("SelDC1")
                Session("SessPurBill" & "_" & hidGID.Value) = dtpb

                Dim dtother As System.Data.DataTable
                dtother = ds.Tables("SelDC2")
                Session("PurBill_OthCharge" & "_" & hidGID.Value) = dtother


                dtpb = New Data.DataTable
                dtpb = ds.Tables("SelDC3")

                Session("PurBillTax" & "_" & hidGID.Value) = dtpb

                gvtax.DataSource = dtpb
                gvtax.DataBind()


                Dim dttot As New DataTable()
                Dim drtot As DataRow
                Dim Description As New DataColumn("Description")
                Dim Amount As New DataColumn("Amount")

                dttot.Columns.Add(Description)
                dttot.Columns.Add(Amount)

                drtot = dttot.NewRow
                drtot("Description") = "Total Amount"
                drtot("Amount") = Format(ds.Tables("SelDC").Rows(0)("TotalAmount"), "F")
                dttot.Rows.Add(drtot)
                drtot = dttot.NewRow
                drtot("Description") = "Total Tax Amount"
                drtot("Amount") = Format(ds.Tables("SelDC").Rows(0)("TotalTaxAmount"), "F")
                dttot.Rows.Add(drtot)
                drtot = dttot.NewRow
                drtot("Description") = "Total Other Amount"
                drtot("Amount") = Format(ds.Tables("SelDC").Rows(0)("TotalOtherAmount"), "F")
                dttot.Rows.Add(drtot)
                drtot = dttot.NewRow
                drtot("Description") = "Grand Total Amount"
                drtot("Amount") = Format(ds.Tables("SelDC").Rows(0)("GrandTotalAmount"), "F")
                dttot.Rows.Add(drtot)
                dttot.AcceptChanges()

                gvtotal.DataSource = dttot
                gvtotal.DataBind()

                If ds.Tables("SelDC").Rows.Count > 0 Then
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("No")) Then
                        If Session("FinYear") <> ds.Tables("SelDC").Rows(0)("Year") Then
                            txtVNO.Text = ds.Tables("SelDC").Rows(0)("No") & "/" & ds.Tables("SelDC").Rows(0)("Year")
                        Else
                            txtVNO.Text = ds.Tables("SelDC").Rows(0)("No")
                        End If
                    End If
                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("Type")) Then
                        cboType.Text = ds.Tables("SelDC").Rows(0)("Type")
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("PaymentAmountFlag")) Then
                        Dim intType As Integer = CInt(ds.Tables("SelDC").Rows(0)("PaymentAmountFlag"))
                        If intType = 1 Then
                            cboType.Enabled = False
                        End If
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("Date")) Then
                        txtDate.Text = Format(ds.Tables("SelDC").Rows(0)("Date"), "dd-MMM-yyyy")
                    End If
                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("Reference")) Then
                        txtReference.Text = ds.Tables("SelDC").Rows(0)("Reference")
                    End If
                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("SupplierID")) Then
                        hidsupplier.Value = ds.Tables("SelDC").Rows(0)("SupplierID")
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("GSTScheme")) Then
                        HidGSTScheme.Value = ds.Tables("SelDC").Rows(0)("GSTScheme")
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("Supplier")) Then
                        usrctrlSupplier.UsrCtrlText = ds.Tables("SelDC").Rows(0)("Supplier")
                        usrctrlSupplier.UsrCtrlValue = ds.Tables("SelDC").Rows(0)("SupplierID")
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                    End If
                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("SupplierInvoiceNo")) Then
                        txtSuppRefNo.Text = ds.Tables("SelDC").Rows(0)("SupplierInvoiceNo")
                    End If
                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("SupplierInvoiceDate")) Then
                        txtSuppDate.Text = Format(ds.Tables("SelDC").Rows(0)("SupplierInvoiceDate"), "dd-MMM-yyyy")
                    End If
                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("Remarks")) Then
                        txtRemarks.Text = ds.Tables("SelDC").Rows(0)("Remarks")
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("GSTApplicable")) Then
                        hidSupplierGST.Value = ds.Tables("SelDC").Rows(0)("GSTApplicable")
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("StateID")) Then
                        hidSupplierStateID.Value = ds.Tables("SelDC").Rows(0)("StateID")
                    End If


                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("Audited")) Then
                        If ds.Tables("SelDC").Rows(0)("Audited") = 1 Then
                            If (Session("isSupervisor") = False) Then
                                Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                btndel.Disabled = True
                                btnMod.Disabled = True
                            End If
                            lblStatus.Text = "Audited"
                        Else
                            lblStatus.Text = ""
                        End If
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("IsGST")) Then
                        Dim bolisGST As Boolean = ds.Tables("SelDC").Rows(0)("IsGST")
                        If bolisGST = True Then
                            chkGST.Checked = True
                            chkGST.Enabled = False
                            cboTax.Enabled = False
                            chkIsVat.Enabled = False
                            chkIsVat.Checked = False
                        Else
                            chkGST.Checked = False
                            chkGST.Enabled = False
                        End If
                    End If

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("IsVat")) Then
                        Dim bolIsVat As Boolean = ds.Tables("SelDC").Rows(0)("IsVat")
                        If bolIsVat = True Then
                            chkGST.Checked = False
                            chkGST.Enabled = False
                            chkIsVat.Checked = True
                            chkIsVat.Enabled = False
                            cboTax.Enabled = False
                        Else
                            If chkGST.Checked = False Then
                                If Not IsDBNull(ds.Tables("SelDC").Rows(0)("TaxID")) Then
                                    dbac.sb_SelectIn_AddList(cboTax, ds.Tables("SelDC").Rows(0)("TaxName"), ds.Tables("SelDC").Rows(0)("TaxID"))
                                End If
                                cboTax.Enabled = False
                                chkIsVat.Checked = False
                                chkIsVat.Enabled = False
                                chkGST.Enabled = False
                            End If
                        End If
                    End If
                    pnlIsVat.Update()

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("IsCapitalgoods")) Then
                        Dim bolIsCap As Boolean = ds.Tables("SelDC").Rows(0)("IsCapitalgoods")
                        If bolIsCap = True Then
                            chkCapGoods.Checked = True
                        Else
                            chkCapGoods.Checked = False
                        End If
                    End If
                    'for Adding GST - Mohana
                    'If Not IsDBNull(ds.Tables("SelDC").Rows(0)("TaxID")) Then
                    '    dbac.sb_SelectIn_AddList(cboTax, ds.Tables("SelDC").Rows(0)("TaxName"), ds.Tables("SelDC").Rows(0)("TaxID"))

                    'End If  
                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("TaxExtra")) Then
                        Dim bolIsVat As Boolean = ds.Tables("SelDC").Rows(0)("TaxExtra")
                        If bolIsVat = True Then
                            chkExcTax.Checked = True
                        Else
                            chkExcTax.Checked = False
                        End If
                    End If

                    btnnew.Style.Add("display", "none")
                    btnSearch.Style.Add("display", "none")

                    If Not IsDBNull(ds.Tables("SelDC").Rows(0)("BranchID")) Then
                        If CInt(Session("BranchID")) <> CInt(ds.Tables("SelDC").Rows(0)("BranchID")) Then
                            AMDVC.Visible = False
                        End If
                    End If
                    If (CInt(Request.QueryString("FinYear"))) > 0 Then
                        If (CInt(Request.QueryString("FinYear")) <> CInt(Session("FinYear"))) Then
                            AMDVC.Visible = False
                        End If
                    End If

                End If
            End If
        End If
        ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
        Session("sessionPopUpQuery") = " supplierid =" & hidsupplier.Value & " and  tm.branchid=" & Session("branchid")
        '  UpdatePanelCtrl.Update()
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
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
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
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
            End If



        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEBILL
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Public Sub CalculateTotals()

        Try

            Dim PurBill As Grid_DCPurchaseBill = New Grid_DCPurchaseBill
            PurBill.GetParentObj(THIRDLEVEL.Parent)
            PurBill.CalculateTotals()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub Hidvat_tax_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidvat_tax.ValueChanged
        Dim PurBill As Grid_DCPurchaseBill = New Grid_DCPurchaseBill
        PurBill.GetParentObj(THIRDLEVEL.Parent)
        PurBill.LoadTaxGrid()
    End Sub

    Protected Sub sb_hidChkStatus(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidChkStatus.ValueChanged
        Dim dt As DataTable = CType(Session("SessPurBill" & "_" & hidGID.Value), DataTable)
        Dim dr() As DataRow
        dr = dt.Select("ICURRENT_AMD<>'X'")
        'If dr.Length > 0 Then
        THIRDLEVEL.HideCol()
        'End If
    End Sub


   
    Protected Sub supplierselected_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            Dim obj As Object
            Dim dt As DataTable = CType(Session("SessPurBill" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPurBill" & "_" & hidGID.Value) = dt

            THIRDLEVEL.gridFill()

            obj = THIRDLEVEL.FindControl("SECONDLEVEL")



            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            Dim PurBill As Grid_DCPurchaseBill = New Grid_DCPurchaseBill
            PurBill.GetParentObj(THIRDLEVEL.Parent)
            PurBill.LoadTaxGrid()

            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
        Catch ex As Exception

        End Try

    End Sub
    Protected Sub formreset_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles formreset.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            HttpContext.Current.Session("PurchaseBillflag") = Nothing
            If Not (Session("SessPurBill" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable = CType(Session("SessPurBill" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurBill" & "_" & hidGID.Value) = dt
                Session("PurchaseBillflag") = Nothing
            End If

            If Not (Session("PurBill_OthCharge" & "_" & hidGID.Value) Is Nothing) Then
                dt = CType(Session("PurBill_OthCharge" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurBill_OthCharge" & "_" & hidGID.Value) = dt
            End If

            If Not (Session("PurBillTax" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurBillTax" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurBillTax" & "_" & hidGID.Value) = dt
            End If


            If Not (Session("PurBill_OthExpenses" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurBill_OthExpenses" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurBill_OthExpenses" & "_" & hidGID.Value) = dt
            End If

            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False


            THIRDLEVEL.gridFill()
            FIFTHLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()
            CalculateTotals()
            hidmode.Value = "0"

            obj = SIXTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False

            SIXTHLEVEL.gridFill()
            SIXTHLEVEL.loadDropdown()
            SIXTHLEVEL.sb_ctrlEnable()

            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()

            'ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            FIFTHLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))


            '  Dim obj As Object




            ' resetting branch year and date hidden fields
            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hidpb.Value = 0


            'btnnew.Style("display") = "table-cell"
            'btnSearch.Style("display") = "table-cell"

            'usrctrlSupplier.UsrCtrlEnabled = True
            'usrctrlSupplier.UsrCtrl_AcceptChanges()
            'pnlsupplier.Update()


            ' obj = THIRDLEVEL.FindControl("SECONDLEVEL")


            'resetting main grid buttons


            'Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            'Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            'Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)


            'btnadd.Visible = True
            'btnUpdate.Visible = False
            'btnClear.Visible = True


            'obj = FIFTHLEVEL.FindControl("SECONDLEVEL")


            'resetting main grid buttons


            'Dim btnaddoc As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            'Dim btnUpdateoc As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            'Dim btnClearoc As Button = CType(obj.FindControl("btnClear"), Button)


            'btnaddoc.Visible = True
            'btnUpdateoc.Visible = False
            'btnClearoc.Visible = True




            '' setting amdvc to add mode
            'Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            'hidmode.Value = "0"

            'Me.ClientScript.RegisterStartupScript(Me.GetType, "close1567", "<script language='javascript'>fnload(1);</script>")

            ''clearing any temporary data in the grid textboxes

            'Me.ClientScript.RegisterStartupScript(Me.GetType, "clearboxes", "<script language='javascript'>clearboxes();</script>")

            'pnlhidden.Update()
            'UpdatePanelCtrl.Update()


            'Dim PurBill As Grid_DCPurchaseBill = New Grid_DCPurchaseBill
            'PurBill.GetParentObj(THIRDLEVEL.Parent)
            'PurBill.LoadTaxGrid()

            chkGST.Checked = True
            chkGST.Enabled = False
            chkIsVat.Checked = False
            chkIsVat.Enabled = False
            cboTax.Enabled = False
            chkCapGoods.Enabled = False
            chkCapGoods.Checked = False
            pnlIsVat.Update()

            'for hiding GST work - Mohana
            'chkIsVat.Style.Add("display", "table-cell")
            'chkIsVat.Checked = True
            'cboTax.Enabled = False
            'pnlIsVat.Update()
            'cboType.Enabled = True
            'cboType.SelectedValue = 1

            Dim straOpt As String = ""
            Dim dsaOpt As DataSet
            dsaOpt = dbac.fn_sp_DataSet("USP_00425_Options", straOpt)
            If Not dsaOpt Is Nothing Then
                If dsaOpt.Tables(0).Rows.Count > 0 Then
                    hidUomConvesion.Value = dsaOpt.Tables(0).Rows(0)("UomCnVersion")
                End If
            End If

            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))

            hidSupplierStateID.Value = 0

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    
End Class