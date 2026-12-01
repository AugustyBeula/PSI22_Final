Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Purchase_System_DC_Purchase
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
           

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()

            hidGridFormat.Value = dbac.fnFormatGridVer1("GD_DCPurchase", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            Session("sessionquery") = " tmDC.branchid=" & Session("branchid") & " and tmDC.year=" & Session("Finyear")

            Dim objsearchlist As New SearchList
            lblLastVoucherNo.Text = objsearchlist.fnLastVNO("tmDCPurchases")
            pnlLastVoucherNo.Update()

            If (Session("DCPurchaseflag") = Nothing And Request.QueryString("id") = 0) Then
                btnBarcode.Style.Add("display", "none")
            End If

            Session("PurchaseIndex") = "2"
            Session("SalesIndex") = Nothing
            Session("SerialIndex") = "6"

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootId As String
            Dim specificRootName As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode

            If Not Page.IsPostBack Then

                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString

            End If

            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            specificRootName = "GD_DCPurchase"

            ' Construct the XPath query to select the specific root node For Item Grid
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")

            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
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
            '  Session("sessionquery" & "_" & hidGID.Value) = " tmDC.branchid=" & Session("branchid") & " and tmDC.year=" & Session("Finyear")
            If Page.IsPostBack Then Exit Sub

            If Not Page.IsPostBack Then
                pnlPartNumber.Style.Add("display", "none")
                HttpContext.Current.Session("SessDCID" & "_" & hidGID.Value) = Nothing
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr1", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtSuppDate', ifFormat       :    'dd-M-y', button         :    'btnsupdate', singleClick    :    false}); </SCRIPT>")

            ' Session("sessionquery") = "branchid=" & Session("branchid")

            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            'txtSuppDate.Text = dbac.fn_LocalDt(Session("timeoffset"))

            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")

            txtVNO.Enabled = False

            If Not Request.QueryString("id") Is Nothing Then
                hiddc.Value = Request.QueryString("id")
                ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            Else
                hiddc.Value = "0"

            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("DCPurchaseflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("DCPurchaseflag")
            Else
                hidmode.Value = "0"
                btnBarcode.Style.Add("display", "none")
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("DCPurchaseflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")


            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            modRights.sb_RightsProc(astrSql, astrtblnm, astrData, dbac.ModuleId, Session("empid"))

            astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 0))
            astrSql.Add("USP_S_50084_BranchStockPoint")
            astrtblnm.Add("SP")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PO, 0))
            astrSql.Add("SP_00425_Options")
            astrtblnm.Add("AG")
            Dim strParam As String = ""

            strParam = dbac.fn_concat("key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.MultipleUom, 0)
            astrSql.Add("USP_00252_Options")
            astrtblnm.Add("aOpt")
            astrData.Add(strParam)

            If hiddc.Value <> "0" Then
                strParam = dbac.fn_concat("DCPurchaseID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hiddc.Value, 1)
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                astrData.Add(strParam)
                astrSql.Add("SP_00367_S_DCPurchase")
                astrtblnm.Add("DCP")
            End If

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            If Not ds Is Nothing Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(ddstockpoint, "Name", "StockPointID", ds.Tables("SP"))
                If ddstockpoint.Items.Count > 2 Then
                    If Not IsDBNull(ds.Tables("SP").Rows(0)("BranchID")) Then
                        Dim i As Integer = 0
                        For Each row As DataRow In ds.Tables("SP").Rows
                            Dim SID As Integer = CInt(row("BranchID"))
                            i += 1
                            If SID > 0 Then
                                ddstockpoint.Enabled = True
                                ddstockpoint.SelectedIndex = i
                                pnlstp.Update()
                                Exit For
                            End If
                        Next
                    End If
                Else
                    ddstockpoint.Enabled = True
                    ddstockpoint.SelectedIndex = "1"
                    pnlstp.Update()
                End If

                If Not IsDBNull(ds.Tables("aOpt").Rows(0)("Value")) Then
                    hidMultiUomController.Value = ds.Tables("aOpt").Rows(0)("Value")
                End If

                If ds.Tables("AG").Rows.Count > 0 Then
                    If ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "not required" Then
                        cboAgainst.SelectedValue = "1"
                        cboAgainst.Enabled = False
                    ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "compulsory" Then
                        cboAgainst.SelectedValue = "2"
                        cboAgainst.Enabled = False
                        btnnew.Value = "View"
                        btnnew.Style.Add("display", "none")
                        pnlsupplier.Update()
                    ElseIf ds.Tables("AG").Rows(0)("Value").ToString.ToLower = "optional" Then
                        cboAgainst.Enabled = True
                        cboAgainst.SelectedValue = "1"
                    End If
                End If

                If Session("DCPurchaseflag") <> Nothing And hiddc.Value <> "0" Then
                    Dim dt As System.Data.DataTable
                    dt = CType(Session("SessDC" & "_" & hidGID.Value), System.Data.DataTable)
                    dt = ds.Tables("DCP1")
                    Session("SessDC" & "_" & hidGID.Value) = dt

                    If Page.IsPostBack Then Exit Sub

                    btnnew.Style("display") = "none"
                    btnSearch.Style("display") = "none"
                    If ds.Tables("DCP").Rows.Count > 0 Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        btnBarcode.Style.Add("display", "table-cell")
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Against")) Then
                            cboAgainst.SelectedValue = ds.Tables("DCP").Rows(0)("Against")
                        End If

                        cboAgainst.Enabled = False

                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("No")) Then
                            If ds.Tables("DCP").Rows(0)("Year") <> Session("FinYear") Then
                                txtVNO.Text = ds.Tables("DCP").Rows(0)("No") & "/" & ds.Tables("DCP").Rows(0)("Year")
                            Else
                                txtVNO.Text = ds.Tables("DCP").Rows(0)("No")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("DCP").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("DCP").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("SupplierID")) Then
                            hidsupplier.Value = ds.Tables("DCP").Rows(0)("SupplierID")
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Supplier")) Then
                            usrctrlSupplier.UsrCtrlText = ds.Tables("DCP").Rows(0)("Supplier")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("DCP").Rows(0)("SupplierID")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            usrctrlSupplier.UsrCtrlEnabled = False
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("SupplierDCNo")) Then
                            txtSuppRefNo.Text = ds.Tables("DCP").Rows(0)("SupplierDCNo")
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("SupplierDCDate")) Then
                            txtSuppDate.Text = Format(ds.Tables("DCP").Rows(0)("SupplierDCDate"), "dd-MMM-yyyy")
                        Else
                            txtSuppDate.Text = ""
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("StockPointID")) Then
                            '  ddstockpoint.SelectedValue = ds.Tables("DCP").Rows(0)("StockPointID")
                            dbac.sb_SelectIn_AddList(ddstockpoint, ds.Tables("DCP").Rows(0)("StockPoint"), ds.Tables("DCP").Rows(0)("StockPointID"))
                            hidStockPoint.Value = ds.Tables("DCP").Rows(0)("StockPointID")
                            ddstockpoint.Enabled = False
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("DCP").Rows(0)("Remarks")
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Completed")) Then
                            If ds.Tables("DCP").Rows(0)("Completed") = 0 Then
                                chkCompleted.Checked = False
                            Else
                                chkCompleted.Checked = True
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Cancelled")) Then
                            If ds.Tables("DCP").Rows(0)("Cancelled") = 0 Then
                                chkCancel.Checked = False
                            Else
                                chkCancel.Checked = True
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("Year")) Then
                            If ds.Tables("DCP").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("DCP").Rows(0)("BranchID")) Then
                            If ds.Tables("DCP").Rows(0)("BranchID") <> Session("BranchID") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                    End If
                End If
            End If
            ClientScript.RegisterStartupScript(Me.GetType, "close3", "<SCRIPT type=text/javascript>fnaggrid();</SCRIPT>")
            cboAgainst.Attributes.Add("onchange", "fnaggrid();AgainstChanged()")
            If (cboAgainst.SelectedItem.Value = "2") Then
                Session("sessionPopUpQuery") = " supplierid =" & hidsupplier.Value & " and branchid=" & Session("branchid")
            End If
            '   UpdatePanelCtrl.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hidAChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gv As GridView, obj As Object

        Dim dt As System.Data.DataTable
        dt = CType(Session("SessDC" & "_" & hidGID.Value), System.Data.DataTable)
        dt.Rows.Clear()
        Session("SessDC" & "_" & hidGID.Value) = dt

        obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        THIRDLEVEL.gridFill()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        
        Dim GDC As New Grid_DCPurchase
        GDC.GetParentObj(THIRDLEVEL.Parent)
        GDC.HideCol()
        If (cboAgainst.SelectedItem.Value = "2") Then
            Session("sessionPopUpQuery") = " supplierid =" & hidsupplier.Value & " and branchid=" & Session("branchid")
        End If
        If (cboAgainst.SelectedItem.Value = 2) Then
            btnnew.Value = "View"
            btnnew.Style.Add("display", "none")
            pnlsupplier.Update()
        Else
            btnnew.Value = "New"
            btnnew.Style.Add("display", "table-cell")
            pnlsupplier.Update()
        End If
        usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
        usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
        usrctrlSupplier.UsrCtrl_AcceptChanges()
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
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Protected Sub supplierselected_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            Dim obj As Object
            Dim dt As DataTable = CType(Session("sessdc" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("sessdc" & "_" & hidGID.Value) = dt

            thirdlevel.gridfill()

            Session("DT_DCPurchaseSerialNoID" & "_" & hidGID.Value) = Nothing
            Session("DCPurserialSummaryDelFlag" & "_" & hidGID.Value) = Nothing

            If Not (Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value) Is Nothing) Then
                Dim dts As DataTable
                dts = CType(Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value) = dts

                grdSerialNo.DataSource = dts
                grdSerialNo.DataBind()
            End If

            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
                Dim dts As DataTable
                dts = CType(Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value) = dts

                grdSNOSummary.DataSource = dts
                grdSNOSummary.DataBind()
            End If
            upnlSNOSummary.Update()

            obj = THIRDLEVEL.FindControl("SECONDLEVEL")

            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)


            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            If cboAgainst.SelectedItem.Value = 2 Then
                If hidSupplierID.Value = "" Then
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "New"
                    btnnew.Style.Add("display", "none")
                    pnlsupplier.Update()
                Else
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "View"
                    btnnew.Style.Add("display", "table-cell")
                    pnlsupplier.Update()
                End If
            Else
                If hidSupplierID.Value = "" Then
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "New"
                    pnlsupplier.Update()
                Else
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "View"
                    pnlsupplier.Update()
                End If
            End If
            'ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
        Catch ex As Exception

        End Try

    End Sub
    Protected Sub formreset_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            HttpContext.Current.Session("sessdcID" & "_" & hidGID.Value) = Nothing

            Dim dt As DataTable = CType(Session("sessdc" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("sessdc" & "_" & hidGID.Value) = dt
            Session("DCPurchaseflag") = Nothing

            ' ''THIRDLEVEL.gridFill()

            Session("DT_DCPurchaseSerialNoID" & "_" & hidGID.Value) = Nothing
            Session("DCPurserialSummaryDelFlag" & "_" & hidGID.Value) = Nothing

            If Not (Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value) Is Nothing) Then
                Dim dts As DataTable
                dts = CType(Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value) = dts

                grdSerialNo.DataSource = dts
                grdSerialNo.DataBind()
            End If

            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
                Dim dts As DataTable
                dts = CType(Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value) = dts

                grdSNOSummary.DataSource = dts
                grdSNOSummary.DataBind()
            End If
            upnlSNOSummary.Update()

            ' resetting branch year and date hidden fields
            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hiddc.Value = 0
         
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList

            astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 0))
            astrSql.Add("USP_S_50084_BranchStockPoint")
            astrtblnm.Add("SP")

            astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PO, 0))
            astrSql.Add("SP_00425_Options")
            astrtblnm.Add("AG")

            Dim ds3 As New DataSet
            ds3 = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            ' Opening an existing DC hides the Supplier search (…) button on the server
            ' (Page_Load). That hidden style persists in ViewState, so when pnlsupplier is
            ' re-rendered below it would stay hidden even though fnclear() showed it.
            btnSearch.Style("display") = "table-cell"

            If ds3.Tables("AG").Rows.Count > 0 Then
                If ds3.Tables("AG").Rows(0)("Value").ToString.ToLower = "not required" Then
                    cboAgainst.SelectedValue = "1"
                    cboAgainst.Enabled = False
                    btnnew.Value = "New"
                    btnnew.Style.Add("display", "table-cell")
                    pnlsupplier.Update()
                ElseIf ds3.Tables("AG").Rows(0)("Value").ToString.ToLower = "compulsory" Then
                    cboAgainst.SelectedValue = "2"
                    cboAgainst.Enabled = False
                    btnnew.Value = "View"
                    btnnew.Style.Add("display", "none")
                    pnlsupplier.Update()
                ElseIf ds3.Tables("AG").Rows(0)("Value").ToString.ToLower = "optional" Then
                    cboAgainst.Enabled = True
                    cboAgainst.SelectedValue = "1"
                    btnnew.Value = "New"
                    btnnew.Style.Add("display", "table-cell")
                    pnlsupplier.Update()
                End If
            End If
            pnlagainst.Update()
         
            hidmode.Value = "0"

            UpdatePanelCtrl.Update()

            ' ''pnlHidden.Update()

            'Dim dt As DataTable = CType(Session("sessdc"), DataTable)
            'dt.Rows.Clear()
            'dt.AcceptChanges()
            'Session("sessdc") = dt
            'Session("DCPurchaseflag") = Nothing
            'THIRDLEVEL.gridFill()

            Me.THIRDLEVEL.sb_ctrlEnable()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            'resetting main grid buttons
            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)
            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            THIRDLEVEL.gridFill()
            If hidsupplier.Value = "" Then
                ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            Else
                ScriptManager1.SetFocus("txtSuppRefNo")
            End If


            dbac.sb_SelectInAssign_SI(ddstockpoint, "Name", "StockPointID", ds3.Tables("SP"))
            'If ddstockpoint.Items.Count = 2 Then
            '    ddstockpoint.Enabled = True
            '    ddstockpoint.SelectedIndex = "1"
            '    pnlstp.Update()
            'End If
            If ddstockpoint.Items.Count > 2 Then
                If Not IsDBNull(ds3.Tables("SP").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds3.Tables("SP").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            ddstockpoint.Enabled = True
                            ddstockpoint.SelectedIndex = i
                            pnlstp.Update()
                            Exit For
                        Else
                            ddstockpoint.Enabled = True
                            ddstockpoint.SelectedIndex = "-1"
                            pnlstp.Update()
                        End If
                    Next
                End If
            Else
                ddstockpoint.Enabled = True
                ddstockpoint.SelectedIndex = "1"
                pnlstp.Update()
            End If
            btnBarcode.Style.Add("display", "none")
            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))


        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub fnSupplierSelected(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSupplierSelect.ValueChanged
        Try

            'Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            'HttpContext.Current.Session("sessdcID") = Nothing
            'Dim obj As Object

            ' resetting branch year and date hidden fields
            'hidbranch.Value = Session("BranchID")
            'hidpyear.Value = Session("FinYear")
            'txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            'hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            'hiddc.Value = 0

            'Dim astrData As New ArrayList
            'Dim astrSql As New ArrayList
            'Dim astrtblnm As New ArrayList

            'astrData.Add(dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidbranch.Value, 0))
            'astrSql.Add("SP_00362_S_StockPointsBranch")
            'astrtblnm.Add("SP")

            'astrData.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.PO, 0))
            'astrSql.Add("SP_00425_Options")
            'astrtblnm.Add("AG")

            'Dim ds3 As New DataSet
            'ds3 = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            'If ds3.Tables("AG").Rows.Count > 0 Then
            '    If ds3.Tables("AG").Rows(0)("Value").ToString.ToLower = "not required" Then
            '        cboAgainst.SelectedValue = "1"
            '        cboAgainst.Enabled = False
            '    ElseIf ds3.Tables("AG").Rows(0)("Value").ToString.ToLower = "compulsory" Then
            '        cboAgainst.SelectedValue = "2"
            '        cboAgainst.Enabled = False
            '    ElseIf ds3.Tables("AG").Rows(0)("Value").ToString.ToLower = "optional" Then
            '        cboAgainst.Enabled = True
            '        cboAgainst.SelectedValue = "1"
            '    End If
            'End If
            'pnlagainst.Update()

            'hidmode.Value = "0"

            'UpdatePanelCtrl.Update()

            '' ''pnlHidden.Update()

            'Dim dt As DataTable = CType(Session("sessdc"), DataTable)
            'dt.Rows.Clear()
            'dt.AcceptChanges()
            'Session("sessdc") = dt
            'Session("DCPurchaseflag") = Nothing

            'THIRDLEVEL.gridFill()

            'Me.THIRDLEVEL.sb_ctrlEnable()

            'dbac.sb_SelectInAssign_SI(ddstockpoint, "Name", "StockPointID", ds3.Tables("SP"))
            'If ddstockpoint.Items.Count = 2 Then
            '    ddstockpoint.SelectedIndex = "1"
            '    pnlstp.Update()
            'End If
            'btnBarcode.Style.Add("display", "none")
            If cboAgainst.SelectedItem.Value = 2 Then
                If hidSupplierID.Value = "" Then
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "New"
                    btnnew.Style.Add("display", "none")
                    pnlsupplier.Update()
                Else
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "View"
                    btnnew.Style.Add("display", "table-cell")
                    pnlsupplier.Update()
                End If
            Else
                If hidSupplierID.Value = "" Then
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "New"
                    pnlsupplier.Update()
                Else
                    usrctrlSupplier.UsrCtrlText = hidSupplierName.Value
                    usrctrlSupplier.UsrCtrlValue = hidSupplierID.Value
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    btnnew.Value = "View"
                    pnlsupplier.Update()
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            IDSerialNoGrid.sb_SerialNo()
            pnlSerialNo.Style.Add("display", "table-cell")
            upnlSerialNo.Update()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged
        Try
            IDSerialNoGrid.sb_SNoSessionAdd()

            If lblQtyErrMsg.Text <> "" Then
                Exit Sub
            Else
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                Dim obj As Object
                obj = THIRDLEVEL.FindControl("SECONDLEVEL")
                Dim GVIdeaGrid As GridView
                GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
                ScriptManager1.SetFocus(txtPacking)

            End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SNoSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionClear.ValueChanged
        Try
            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim DDL_PNNO As Usr_Ctrl_SearchListVer2
            Dim txt_PONO As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            DDL_PNNO = CType(headerRow.FindControl("DDL_PNNO"), Usr_Ctrl_SearchListVer2)
            txt_PONO = CType(headerRow.FindControl("txt_PONO"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            txt_PONO.UsrCtrlText = txt_PONO.UsrCtrlText
            txt_PONO.UsrCtrlValue = txt_PONO.UsrCtrlValue
            txt_PONO.UsrCtrlEnabled = False
            txt_PONO.UsrCtrl_AcceptChanges()
            DDL_PNNO.UsrCtrlText = DDL_PNNO.UsrCtrlText
            DDL_PNNO.UsrCtrlValue = DDL_PNNO.UsrCtrlValue
            DDL_PNNO.UsrCtrlEnabled = False
            DDL_PNNO.UsrCtrl_AcceptChanges()
            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()
            If hid_RowStatus.Value = 0 Then
                Dim dt As DataTable
                dt = HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value)
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value) = dt
            End If
            HttpContext.Current.Session("DCPurserialSummaryDelFlag" & "_" & hidGID.Value) = Nothing
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            ScriptManager1.SetFocus(txtPacking)

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdSerialNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdSerialNo.RowCommand
        If e.CommandName = "ADD" Then
            IDSerialNoGrid.grdSerialNo_RowCommand()
            '''''for focus
            Dim inti As Integer = grdSerialNo.Rows.Count
            Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti - 1).FindControl("txtSerialNo"), TextBox)
            If txtSerialNo.Enabled = True Then
                ScriptManager1.SetFocus(txtSerialNo)
            End If
        End If
    End Sub

    Protected Sub grdSerialNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdSerialNo.RowDeleting
        Try
            Dim intind As Integer
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        HttpContext.Current.Session("DT_SalesPurRetSerialNoID" & "_" & hidGID.Value) = Nothing
        HttpContext.Current.Session("DCPurserialSummaryDelFlag" & "_" & hidGID.Value) = Nothing

        If Not (Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCPurchaseSerialNo" & "_" & hidGID.Value) = dt
        End If
        If Not (Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCPurchaseSNoSummary" & "_" & hidGID.Value) = dt
        End If
    End Sub
End Class


