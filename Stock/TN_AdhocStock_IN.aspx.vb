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
Imports System.Data.SqlClient
Imports System.Xml
Imports System.IO

Partial Class Stock_TN_AdhocStock_IN
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim dsgen As New DataSet
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Public Shared deliveryto, type, receivedid As String
    Dim lngsearchlist As New SearchList
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String



    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'ScriptManager1.RegisterPostBackControl(BtnPdfItem)
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Session("CustSuppIndex") = Nothing
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("Stockindex") = "2"
            Session("SerialIndex") = "20"
            'Session("TobeRemoved") = "SessAdhocStockIN#SessAdhocStockINID"
            sb_ModuleDet()
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmAdhocStockINs")
            pnlLastVoucherNo.Update()
            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()      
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
            specificRootName = "GD_AdhocStockIN"         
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

            If Page.IsPostBack Then
                Exit Sub
            End If
            Session("sessionquery") = " tmIn.branchid=" & Session("branchid") & " and  tmIn.Year=" & Session("FinYear")

            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GDeliveryTo", "<script language='javascript'>fnReceivedFrom();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GType", "<script language='javascript'>fntype();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GDeliverytochange", "<script language='javascript'>fnSuCuExe();</script>")
            txtDCNo.Enabled = False
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Year.Value = Session("Finyear")

            If Not IsPostBack Then
                pnlPartNumber.Style.Add("display", "none")
                BtnManageimg.Style.Add("display", "none")
                Session("SessAdhocStockInID") = Nothing
                HidUpv.Value = 0
                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_ID.Value = Request.QueryString("id").ToString()
                    hidImage_ValueChanged(sender, e)
                Else
                    hid_ID.Value = "0"
                    ImgBtnItem.ImageUrl = Nothing
                    Hvrimg.Src = Nothing
                    ImgBtnItem.Visible = False
                    DivIMG.Visible = False
                    UplImage.Update()
                    'BtnPdfItem.Visible = False
                    DivPDF.Visible = False
                    UpnlPdf.Update()
                End If
            End If
          
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("AdhocStockINflag") <> Nothing And hid_ID.Value <> "0") Then
                hidmode.Value = Session("AdhocStockINflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("AdhocStockINflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load3", "<script language='javascript'>fnload(1);</script>")
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            strparam = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("SP_01261_S_Incharge")
            ArTblNm.Add("Incharge")
            ArParam.Add(strparam)

            strparam = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("StockPoint")
            ArParam.Add(strparam)
            strparam = ""

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            If (hid_ID.Value <> "0" And Session("AdhocStockINflag") <> Nothing) Then
                strparam = dbac.fn_concat("AdhocStockInID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ID.Value, 0)
                ArSQL.Add("SP_01265_S_AdhocStkIN")
                ArTblNm.Add("AdhocSIN")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_AdhocStockIN", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                sb_Rights()
                If (Not Page.IsPostBack) Then
                    dbac.sb_SelectInAssign_SI(cboIncharge, "Name", "ExecutiveID", ds.Tables("Incharge"))
                    dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))

                    If cboStockPoint.Items.Count > 2 Then
                        If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                            Dim i As Integer = 0
                            For Each row As DataRow In ds.Tables("StockPoint").Rows
                                Dim SID As Integer = CInt(row("BranchID"))
                                i += 1
                                If SID > 0 Then
                                    cboStockPoint.SelectedIndex = i
                                    Exit For
                                End If
                            Next
                        End If
                    Else
                        cboStockPoint.SelectedIndex = "1"
                    End If

                End If
            End If

            sb_FocusDDL("usrctrlSupplier")

            If Not ds Is Nothing Then
                If (hid_ID.Value <> "0") Then
                    If ds.Tables("AdhocSIN").Rows.Count > 0 Then
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        txtName.Enabled = False
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                        If hid_Year.Value = ds.Tables("AdhocSIN").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("No")) Then
                                txtDCNo.Text = ds.Tables("AdhocSIN").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("No")) Then
                                txtDCNo.Text = ds.Tables("AdhocSIN").Rows(0)("No") & "/" & ds.Tables("AdhocSIN").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("Date")) Then
                            txtDate.Text = ds.Tables("AdhocSIN").Rows(0)("Date")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("AdhocSIN").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("ReceivedFrom")) Then
                            dbac.sb_SelectIn_AddList(cboReceivedFrom, ds.Tables("AdhocSIN").Rows(0)("ReceivedNameTxt"), ds.Tables("AdhocSIN").Rows(0)("ReceivedFrom"))

                            'cboReceivedFrom.SelectedValue = ds.Tables("AdhocSIN").Rows(0)("ReceivedFrom")
                            deliveryto = ds.Tables("AdhocSIN").Rows(0)("ReceivedFrom")
                            cboReceivedFrom.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("ReceivedName")) Then
                            If ds.Tables("AdhocSIN").Rows(0)("ReceivedFrom") = 4 Then
                                txtName.Text = ds.Tables("AdhocSIN").Rows(0)("ReceivedName")
                                txtName.Enabled = False
                            Else
                                usrctrlSupplier.UsrCtrlText = ds.Tables("AdhocSIN").Rows(0)("ReceivedName")
                                usrctrlSupplier.UsrCtrl_AcceptChanges()
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("ReceivedID")) Then
                            hid_SupplierID.Value = ds.Tables("AdhocSIN").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("AdhocSIN").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            receivedid = ds.Tables("AdhocSIN").Rows(0)("ReceivedID")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("PartyReference")) Then
                            txtPartyRefNo.Text = ds.Tables("AdhocSIN").Rows(0)("PartyReference")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("AdhocStockInType")) Then
                            dbac.sb_SelectIn_AddList(cboType, ds.Tables("AdhocSIN").Rows(0)("TypeName"), ds.Tables("AdhocSIN").Rows(0)("AdhocStockInType"))

                            type = ds.Tables("AdhocSIN").Rows(0)("AdhocStockInType")
                            cboType.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("PartyInchargeID")) Then
                            usrctrlNameExe.UsrCtrlValue = ds.Tables("AdhocSIN").Rows(0)("PartyInchargeID")
                            usrctrlNameExe.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("PartyIncharge")) Then
                            usrctrlNameExe.UsrCtrlText = ds.Tables("AdhocSIN").Rows(0)("PartyIncharge")
                            usrctrlNameExe.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("PartyInchargePhone")) Then
                            txtNumber.Text = ds.Tables("AdhocSIN").Rows(0)("PartyInchargePhone")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("PartyInchargeEmail")) Then
                            txtEmail.Text = ds.Tables("AdhocSIN").Rows(0)("PartyInchargeEmail")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("AdhocStockOutID")) Then
                            If ds.Tables("AdhocSIN").Rows(0)("AdhocStockInType") = 1 Then
                                cboAdhocDCNo.CssClass = "hiddencol"
                                cboAdhocDCNoUpdate.CssClass = "txtbox"
                                dbac.sb_SelectIn_AddList(cboAdhocDCNoUpdate, ds.Tables("AdhocSIN").Rows(0)("GNNo"), ds.Tables("AdhocSIN").Rows(0)("AdhocStockOutID"))
                            End If
                            cboAdhocDCNo.Enabled = False
                            cboAdhocDCNoUpdate.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("StockPointID")) Then
                            dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("AdhocSIN").Rows(0)("SPName"), ds.Tables("AdhocSIN").Rows(0)("StockPointID"))
                            cboStockPoint.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("Incharge_ExecutiveID")) Then
                            dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("AdhocSIN").Rows(0)("IName"), ds.Tables("AdhocSIN").Rows(0)("Incharge_ExecutiveID"))
                        End If
                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("Remarks")) Then
                            txtNarration.Text = ds.Tables("AdhocSIN").Rows(0)("Remarks")
                        End If
                        btnSearch.Style.Add("display", "none")
                        btnNew.Style.Add("display", "none")

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("Year")) Then
                            If ds.Tables("AdhocSIN").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSIN").Rows(0)("BranchID")) Then
                            If ds.Tables("AdhocSIN").Rows(0)("BranchID") <> Session("BranchID") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                    End If
                End If
            End If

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
            If Session("isSupervisor") = False Then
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

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If

            If ((arRights(0).ToLower = "y") Or (arRights(1).ToLower = "y")) Then
                If (hid_ID.Value > 0) Then
                    BtnManageimg.Style.Add("display", "table-cell")
                End If
            Else
                BtnManageimg.Style.Add("display", "none")
            End If

            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ADHOCSTOCKIN
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        hid_ModID.Value = ModuleRights.ModuleEnumtype.ADHOCSTOCKIN
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try

            If Not (Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("SessAdhocStkInSerialNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessAdhocStkInSerialNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessAdhocStkInSerialNoSummary" + "_" + hidGID.Value) = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("StockPoint")
            ArParam.Add(strparam)
            Dim ds1 As New DataSet
            ds1 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If cboStockPoint.Items.Count > 2 Then
                If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds1.Tables("StockPoint").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            cboStockPoint.SelectedIndex = i

                            Exit For
                        Else
                            cboStockPoint.SelectedIndex = "-1"
                        End If
                    Next
                End If
            Else
                cboStockPoint.SelectedIndex = "1"
            End If
            cboStockPoint.Enabled = True
            pnlstockpoint.Update()
            Me.THIRDLEVEL.gridFill()
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_sessclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SupplierChange.ValueChanged
        Try
            Dim inti As Int16
            Dim strdel As String = ""
            cboAdhocDCNo.CssClass = "txtbox"
            cboAdhocDCNoUpdate.CssClass = "hiddencol"
            If (hid_ID.Value = "0") Then
                Session("AdhocStockINflag") = Nothing
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = Session("AdhocStockINflag")
                Session("SessAdhocStockInID" + "_" + hidGID.Value) = Nothing
                If Not (Session("SessAdhocStockIN" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessAdhocStockIN" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessAdhocStockIN" + "_" + hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                End If
                ImgBtnItem.ImageUrl = Nothing
                Hvrimg.Src = Nothing
                ImgBtnItem.Visible = False
                DivIMG.Visible = False
                UplImage.Update()
                DivPDF.Visible = False
                UpnlPdf.Update()
                ImgBtnItem.Style.Add("display", "none")

                If cboReceivedFrom.SelectedValue <> 4 Then
                    txtName.Enabled = False
                    usrctrlSupplier.UsrCtrlVisibility = True
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                Else
                    usrctrlSupplier.UsrCtrlVisibility = False
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    txtName.Enabled = True
                End If
            End If
            Me.THIRDLEVEL.sb_ctrlEnable()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sb_GenInwardNo(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenINNO.ValueChanged
        Try
            'If hid_ID.Value = "0" Then
            '    Dim dtGIN As New DataTable
            '    Dim strparam As String = ""
            '    strparam = dbac.fn_concat("AdhocStockOUTID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAdhocDCNo.SelectedValue, 0)
            '    ds = dbac.fn_sp_DataSetTblNm("SP_01263_S_AdhocStkOUT", strparam, "Autofill")
            '    If Not ds Is Nothing Then
            '        dtGIN = ds.Tables("Autofill")
            '    End If
            '    If cboAdhocDCNo.SelectedValue = "-1" Then
            '        dtGIN = CType(Session("SessAdhocStockIN"), DataTable)
            '        dtGIN.Rows.Clear()
            '        dtGIN.AcceptChanges()
            '        Session("SessAdhocStockIN") = dtGIN
            '        'Me.THIRDLEVEL.gridFill()
            '    Else
            '        Session("SessAdhocStockIN") = dtGIN
            '        'Me.THIRDLEVEL.gridFill()
            '    End If
            'End If
            If hid_ID.Value = "0" Then
                Dim dtGIN As New DataTable
                Dim strparam As String = ""
                strparam = dbac.fn_concat("AdhocStockOUTID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboAdhocDCNo.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_01263_S_AdhocStkOUT", strparam, "Autofill")
                If Not ds Is Nothing Then
                    dtGIN = ds.Tables("Autofill")
                End If
                If cboAdhocDCNo.SelectedValue = "-1" Then
                    dtGIN = CType(Session("SessAdhocStockIN" + "_" + hidGID.Value), DataTable)
                    dtGIN.Rows.Clear()
                    dtGIN.AcceptChanges()
                    Session("SessAdhocStockIN" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                Else
                    Session("SessAdhocStockIN" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sb_Genchange(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenChange.ValueChanged
        Try
            Dim dt As New DataTable
            If hid_ID.Value = "0" Then
                If cboType.SelectedValue = "1" Then
                    strparam = ""
                    strparam = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Year.Value, 1)
                    strparam &= dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1) 'usrctrlSupplier.UsrCtrlValue, 1)
                    strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, UCase(cboReceivedFrom.SelectedItem.Text), 1)
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                    dsgen = dbac.fn_sp_DataSetTblNm("SP_01264_S_ADHOCSTKOUT", strparam, "AdhocOutNO")
                    If Not dsgen Is Nothing Then
                        dbac.sb_SelectInAssign_SI(cboAdhocDCNo, "GNNo", "AdhocStockOutID", dsgen.Tables("AdhocOutNO"))
                    End If
                    'sb_GenInwardNo(sender, e)
                    If cboType.SelectedValue = 1 Then
                        pnlGenINW.Update()
                    End If
                    If cboReceivedFrom.SelectedValue <> 4 Then
                        txtName.Enabled = False
                        usrctrlSupplier.UsrCtrlVisibility = True
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                    Else
                        usrctrlSupplier.UsrCtrlVisibility = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        txtName.Enabled = True
                    End If
                End If
            End If

          

            If hid_ID.Value <> "0" And Session("AdhocStockINflag") <> Nothing Then
                cboAdhocDCNo.Enabled = False
            Else
                cboAdhocDCNo.Enabled = True
            End If
           

            If cboAdhocDCNo.Items.Count = 2 Then
                sb_GenInwardNo(sender, e)
            Else
                If hid_ID.Value = "0" Then
                    Dim dtGIN As New DataTable
                    dtGIN = CType(Session("SessAdhocStockIN" + "_" + hidGID.Value), DataTable)
                    dtGIN.Rows.Clear()
                    dtGIN.AcceptChanges()
                    Session("SessAdhocStockIN" + "_" + hidGID.Value) = dtGIN
                End If
                Me.THIRDLEVEL.gridFill()
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub sb_PopupGridFill(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Try
            Me.THIRDLEVEL.gridFill()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtReference, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlSupplier, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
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
            End If


            'If HidSerialFlag.Value = "" Then
            '    upnlSerialNo.Update()
            '    Exit Sub
            'Else
            '    pnlSerialNo.Style.Add("display", "none")
            'End If
            'DisabledGridColumn()
            'upnlSerialNo.Update()

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub HidSerialNo_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles HidSerialNo.ValueChanged
        Try
            If hidShowAllItems.Value = "1" Then
                chkShowAllBatch.Checked = False
                ' ''pnlShowAllItems.Style.Add("display", "table-cell")
            Else
                chkShowAllBatch.Checked = False
                ' ''pnlShowAllItems.Style.Add("display", "none")
            End If

            IDSerialNoGrid.sb_SerialNo()
            DisabledGridColumn()
            ''pnlSerialNo.Style.Add("display", "table-cell")
            upnlSerialNo.Update()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub DisabledGridColumn()
        Try

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_PartNumber.CtrlEnabled(False)
            txt_Item.CtrlEnabled(False)

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdSerialNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdSerialNo.RowCommand
        If e.CommandName = "ADD" Then
            IDSerialNoGrid.grdSerialNo_RowCommand()
            '''''for focus
            Dim inti As Integer = grdSerialNo.Rows.Count
            ' ''Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti - 1).FindControl("txtSerialNo"), TextBox)
            ' ''If txtSerialNo.Enabled = True Then
            ' ''    ScriptManager1.SetFocus(txtSerialNo)
            ' ''End If

            Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(inti - 1).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
            Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
            ScriptManager1.SetFocus(txtSerialNoList)
            DisabledGridColumn()
        End If
    End Sub
    Protected Sub sb_SNoSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionClear.ValueChanged
        Try
            HideCol()
            'THIRDLEVEL.ControlClear(True)
            IDSerialNoGrid.sb_SerialNo()

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            ScriptManager1.SetFocus(txtPacking)
            HttpContext.Current.Session("SessStkOutSummDelFlag" + "_" + hidGID.Value) = Nothing
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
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
    Private Sub HideCol()
        Try
            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            txtPartnumber = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue
            txtPartnumber.UsrCtrlEnabled = False
            txtPartnumber.UsrCtrl_AcceptChanges()

            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidSerialSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialSessClear.ValueChanged
        Try

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value) = dts
            End If
            grdSerialNo.DataSource = dts
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            DisabledGridColumn()
            ScriptManager1.SetFocus(txtPacking)
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_seeSPclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSPChange.ValueChanged
        Try
            If hid_ID.Value = "0" Or hid_ID.Value = "" Then
                Dim dt As DataTable

                Session("AdhocStockInflag") = Nothing
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = Session("AdhocStockInflag")
                Session("SessAdhocStockINID" + "_" + hidGID.Value) = Nothing

                If Not Session("SessAdhocStockIN" + "_" + hidGID.Value) Is Nothing Then
                    dt = CType(Session("SessAdhocStockIN" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessAdhocStockIN" + "_" + hidGID.Value) = dt
                End If
                Me.THIRDLEVEL.gridFill()
                ImgBtnItem.ImageUrl = Nothing
                Hvrimg.Src = Nothing
                ImgBtnItem.Visible = False
                UplImage.Update()
                DivIMG.Visible = False
                UplImage.Update()
                DivPDF.Visible = False
                UpnlPdf.Update()
                'BtnPdfItem.ImageUrl = Nothing
                'BtnPdfItem.Visible = False
                ImgBtnItem.Style.Add("display", "none")

            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub ImageViewer()
        Dim MainFolderName As String
        Dim SubFolderImage As String
        Dim SubFolderThmb As String

        MainFolderName = ConfigurationManager.AppSettings("MainFolder")
        SubFolderImage = ConfigurationManager.AppSettings("SubFolderImage")
        SubFolderThmb = ConfigurationManager.AppSettings("SubFolderThumb")

        Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
        Dim dS As New DataSet
        Dim dt As New DataTable
        Dim Path, Thmpath, FPath, imgName As String
        Path = Server.MapPath("~/")
        Dim con As SqlConnection = New SqlConnection(strcon)
        con.Open()
        Dim cmd As New SqlCommand("USP_S_PrimaryImageViewer", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@TransRefID", CInt(hid_ID.Value))
        cmd.Parameters.AddWithValue("@TransModID", CInt(hid_ModID.Value))
        Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
        Da.Fill(dS)
        If dS IsNot Nothing Then
            dt = dS.Tables(0)
            If dt.Rows.Count > 0 Then
                imgName = dt.Rows(0)("ImgName")
                For intI As Integer = 0 To dt.Rows.Count - 1
                    FPath = Path + MainFolderName + "\" + SubFolderImage + "\"
                    Dim fileStream As New FileStream(FPath + dt.Rows(intI)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intI)("OrgImgData"), 0, dt.Rows(intI)("OrgBytLength"))
                    fileStream.Close()
                Next
                For intJ As Integer = 0 To dt.Rows.Count - 1
                    Path = Server.MapPath("~/")
                    Thmpath = Path + MainFolderName + "\" + SubFolderThmb + "\thumb_"
                    Dim fileStream As New FileStream(Thmpath + dt.Rows(intJ)("ImgName"), FileMode.Create, FileAccess.ReadWrite)
                    fileStream.Write(dt.Rows(intJ)("ThmbImgData"), 0, dt.Rows(intJ)("ThmbBytLength"))
                    fileStream.Close()
                Next
                hid_Imght.Value = dt.Rows(0)("OrgImageht")
                hid_ImgWidth.Value = dt.Rows(0)("OrgImageWidth")
                hid_PImgURL.Value = "~/" + MainFolderName + "/" + SubFolderImage + "/" + imgName
                'ImgBtnItem.Visible = True
                'ImgBtnItem.ImageUrl = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName
                DivIMG.Visible = True
                'Hvrimg.Src = "~/" + MainFolderName + "/" + SubFolderThmb + "/thumb_" + imgName
                Hvrimg.Src = "~/images/FA_Image.png"
                con.Close()
            Else
                ImgBtnItem.ImageUrl = Nothing
                ImgBtnItem.Visible = False
                Hvrimg.Src = Nothing
                DivIMG.Visible = False
            End If
        Else
            ImgBtnItem.ImageUrl = Nothing
            Hvrimg.Src = Nothing
            ImgBtnItem.Visible = False
            DivIMG.Visible = False
        End If
        UplImage.Update()
    End Sub
    Protected Sub hidImage_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidImage.ValueChanged
        Try
            Dim strSQL As String
            Dim ds As New DataSet
            Dim strparam As String
            strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ID.Value, 1)
            strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
            strSQL = "USP_S_ImagePDFViewer"
            ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
            Session("TBLPRIMARY" + "_" + hidGID.Value) = ds.Tables(0)
            Dim DT As New DataTable
            DT = Session("TBLPRIMARY" + "_" + hidGID.Value)
            If ds.Tables(0).Rows.Count > 0 Then
                If DT.Rows(0)("FileType") = "application/pdf" Then
                    PDFViewer()
                    ImgBtnItem.ImageUrl = ""
                    Hvrimg.Src = Nothing
                    ImgBtnItem.Visible = False
                    DivIMG.Visible = False
                    'BtnPdfItem.Visible = True
                    DivPDF.Visible = True
                Else
                    ImageViewer()
                    'ImgBtnItem.Visible = True
                    'BtnPdfItem.Visible = False
                    DivIMG.Visible = True
                    DivPDF.Visible = False
                End If
            Else
                DivPDF.Visible = False
                DivIMG.Visible = False
            End If
             UplImage.Update()
            UpnlPdf.Update()
            If Not Page.IsPostBack Then
                ImageViewer()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub PDFViewer()
        Dim strSQL As String
        Dim ds As New DataSet
        Dim strparam As String
        strparam = dbac.fn_concat("TransRefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ID.Value, 1)
        strparam &= dbac.fn_concat("TransModID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ModID.Value, 0)
        strSQL = "USP_S_ImagePDFViewerSET"
        ds = dbac.fn_sp_DataSet(strSQL, strparam, 300)
        Session("TBLPDF" + "_" + hidGID.Value) = ds.Tables(0)
        Dim dt As New DataTable
        dt = Session("TBLPDF" + "_" + hidGID.Value)
        If ds.Tables(0).Rows.Count > 0 Then
            'BtnPdfItem.Visible = True
            DivPDF.Visible = True
        Else
            'BtnPdfItem.Visible = False
            DivPDF.Visible = False
        End If
        UpnlPdf.Update()
    End Sub


    'Protected Sub BtnImgBtnPdf_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles BtnPdfItem.Click
    '    Try
    '        Dim dt As New DataTable
    '        dt = Session("TBLPDF")
    '        Dim bytes As Byte()
    '        bytes = dt.Rows(0)("PDFData")
    '        Response.Clear()
    '        Response.Buffer = True
    '        Response.Charset = ""
    '        Response.Cache.SetCacheability(HttpCacheability.NoCache)
    '        Response.ContentType = "application/pdf"
    '        Response.AppendHeader("Content-Disposition", "attachment; filename=" + dt.Rows(0)("ImgName").ToString)
    '        Response.BinaryWrite(bytes)
    '        Response.Flush()
    '        Response.End()
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        If Not (Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            Dim dtSno As DataTable
            dtSno = CType(Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value), DataTable)
            dtSno.Rows.Clear()
            dtSno.AcceptChanges()
            Session("SessAdhocStkInSerialNo" + "_" + hidGID.Value) = dtSno
        End If

        If Not (Session("SessAdhocStkInSerialNoSummary" + "_" + hidGID.Value) Is Nothing) Then
            Dim dtSnoSummary As DataTable
            dtSnoSummary = CType(Session("SessAdhocStkInSerialNoSummary" + "_" + hidGID.Value), DataTable)
            dtSnoSummary.Rows.Clear()
            dtSnoSummary.AcceptChanges()
            Session("SessAdhocStkInSerialNoSummary" + "_" + hidGID.Value) = dtSnoSummary
        End If

        Session("SessAdhocStkInSummDelFlag" + "_" + hidGID.Value) = Nothing
        Session("SessAdhocStkInSerialNoID" + "_" + hidGID.Value) = Nothing
    End Sub
  
End Class
