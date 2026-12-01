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
Partial Class TN_Adhoc_AdhocStock_Out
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
    Dim intindex, intADelet As Int16
    Dim lngsearchlist As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Session("CustSuppIndex") = Nothing
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("Stockindex") = "3"
            Session("SerialIndex") = "19"
            'Session("TobeRemoved") = "SessAdhocStockOUT#SessAdhocStockOUTID"

            sb_ModuleDet()
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmAdhocStockOUTs")
            pnlLastVoucherNo.Update()
            hid_SupplierID.Value = usrctrlSupplier.UsrCtrlValue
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

            specificRootName = "GD_AdhocStockOUT"          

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

            Session("sessionquery") = " tmout.branchid=" & Session("branchid") & " and  tmout.Year=" & Session("FinYear")

            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GDeliveryTo", "<script language='javascript'>fndeliveryto();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GType", "<script language='javascript'>fntype();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GDeliverytochange", "<script language='javascript'>fnSuCuExe();</script>")
            txtDCNo.Enabled = False
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Year.Value = Session("Finyear")
            hid_SupplierID.Value = usrctrlSupplier.UsrCtrlValue

            If Not IsPostBack Then
                pnlPartNumber.Style.Add("display", "none")
                BtnManageimg.Style.Add("display", "none")
                HidUpv.Value = 0
                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_ID.Value = Request.QueryString("id").ToString()
                    'ImageViewer()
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
                cboDeliveryTo.SelectedValue = "4"
                cboType.SelectedValue = "3"
            End If


            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("AdhocStockOutflag") <> Nothing And hid_ID.Value <> "0") Then
                hidmode.Value = Session("AdhocStockOutflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("AdhocStockOutflag") = 1
            End If

            If (hid_ID.Value <> 0) Then
                hidmode.Value = Session("AdhocStockOutflag")
                btnPrintWithValue.Style.Add("Display", "table-cell")
            Else
                hidmode.Value = "0"
                btnPrintWithValue.Style.Add("Display", "None")
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load3", "<script language='javascript'>fnload(1);</script>")

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)

            strparam = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("SP_01246_S_Incharge")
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


            If (hid_ID.Value <> "0") And Session("AdhocStockOutflag") <> Nothing Then
                strparam = dbac.fn_concat("AdhocStockOutID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ID.Value, 0)
                ArSQL.Add("SP_01245_S_AdhocSOUT")
                ArTblNm.Add("AdhocSOut")
                ArParam.Add(strparam)
            End If

            ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.AdhocStkOutBranch, 0))
            ArSQL.Add("SP_00502_S_GetKeyOptions")
            ArTblNm.Add("SelStkOutBr")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_AdhocStockOUT", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                sb_Rights()

                If ds.Tables("SelStkOutBr").Rows.Count > 0 Then
                    hidAdhocStkOutBranch.Value = ds.Tables("SelStkOutBr").Rows(0)("Value").ToString.ToLower
                Else
                    hidAdhocStkOutBranch.Value = ""
                End If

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

                txtFormJJ.Enabled = False
                txtForm57f3.Enabled = False
                btnFormJJ.Style.Add("display", "none")
                btnForm57f3.Style.Add("display", "none")
            End If

            'sb_FocusTxt("txtReference")


            If Not IsPostBack Then
                If cboDeliveryTo.SelectedValue = "4" Then
                    ScriptManager1.SetFocus(txtName)
                Else
                    sb_FocusDDL("usrctrlSupplier")
                End If
            End If


            If Not ds Is Nothing Then
                If hid_ID.Value <> "0" And Session("AdhocStockOutflag") <> Nothing Then
                    If ds.Tables("AdhocSOut").Rows.Count > 0 Then
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        txtName.Enabled = False
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                        If hid_Year.Value = ds.Tables("AdhocSOut").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("No")) Then
                                txtDCNo.Text = ds.Tables("AdhocSOut").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("No")) Then
                                txtDCNo.Text = ds.Tables("AdhocSOut").Rows(0)("No") & "/" & ds.Tables("AdhocSOut").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Date")) Then
                            txtDate.Text = ds.Tables("AdhocSOut").Rows(0)("Date")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("AdhocSOut").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("ReceivedFrom")) Then
                            dbac.sb_SelectIn_AddList(cboDeliveryTo, ds.Tables("AdhocSOut").Rows(0)("ReceivedNameTxt"), ds.Tables("AdhocSOut").Rows(0)("ReceivedFrom"))
                            deliveryto = ds.Tables("AdhocSOut").Rows(0)("ReceivedFrom")
                            cboDeliveryTo.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("ReceivedName")) Then
                            If ds.Tables("AdhocSOut").Rows(0)("ReceivedFrom") = 4 Then
                                txtName.Text = ds.Tables("AdhocSOut").Rows(0)("ReceivedName")
                                txtName.Enabled = False
                            Else
                                usrctrlSupplier.UsrCtrlText = ds.Tables("AdhocSOut").Rows(0)("ReceivedName")
                                usrctrlSupplier.UsrCtrl_AcceptChanges()
                            End If
                        End If

                        If (ds.Tables("AdhocSOut").Rows(0)("ReceivedFrom")) <> 4 Then
                            If ds.Tables("AdhocSOut3").Rows.Count > 0 Then
                                Dim strCustAddress As String
                                strCustAddress = ds.Tables("AdhocSOut3").Rows(0)("Address1") & Chr(13)
                                strCustAddress += ds.Tables("AdhocSOut3").Rows(0)("Address2") & Chr(13)
                                strCustAddress += ds.Tables("AdhocSOut3").Rows(0)("City") & " - " & ds.Tables("AdhocSOut3").Rows(0)("Pincode") & Chr(13)
                                strCustAddress += ds.Tables("AdhocSOut3").Rows(0)("StateName") & Chr(13)
                                strCustAddress += ds.Tables("AdhocSOut3").Rows(0)("GST") & Chr(13)
                                txtAddress.Text = strCustAddress
                                txtAddress.Enabled = False
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("ReceivedID")) Then
                            hid_SupplierID.Value = ds.Tables("AdhocSOut").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("AdhocSOut").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            receivedid = ds.Tables("AdhocSOut").Rows(0)("ReceivedID")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("PartyReference")) Then
                            txtPartyRefNo.Text = ds.Tables("AdhocSOut").Rows(0)("PartyReference")
                        End If

                        If cboDeliveryTo.SelectedValue = "4" Then
                            If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Name")) Then
                                txtNameExec.Text = ds.Tables("AdhocSOut").Rows(0)("Name")
                                ' txtNameExec.Enabled = False
                                UplNameExe.Update()
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Name")) Then
                                usrctrlNameExe.UsrCtrlText = ds.Tables("AdhocSOut").Rows(0)("Name")
                                usrctrlNameExe.UsrCtrlValue = ds.Tables("AdhocSOut").Rows(0)("Name")
                                usrctrlNameExe.UsrCtrl_AcceptChanges()
                            End If
                        End If


                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Number")) Then

                            txtNumber.Text = ds.Tables("AdhocSOut").Rows(0)("Number")
                            txtNumber.Enabled = False
                            UplNumber.Update()
                        End If
                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Email")) Then

                            txtEmail.Text = ds.Tables("AdhocSOut").Rows(0)("Email")
                            txtEmail.Enabled = False
                            UplEmail.Update()
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("NoofPacks")) Then
                            txtNoofpacks.Text = ds.Tables("AdhocSOut").Rows(0)("NoofPacks")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("AdhocStockOutType")) Then
                            dbac.sb_SelectIn_AddList(cboType, ds.Tables("AdhocSOut").Rows(0)("TypeName"), ds.Tables("AdhocSOut").Rows(0)("AdhocStockOutType"))

                            'cboType.SelectedValue = ds.Tables("AdhocSOut").Rows(0)("AdhocStockOutType")
                            type = ds.Tables("AdhocSOut").Rows(0)("AdhocStockOutType")
                            cboType.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("AdhocStockInID")) Then
                            If ds.Tables("AdhocSOut").Rows(0)("AdhocStockOutType") = 1 Then
                                cboGenINWNo.CssClass = "hiddencol"
                                cboGenINWNoUpdate.CssClass = "txtbox"
                                dbac.sb_SelectIn_AddList(cboGenINWNoUpdate, ds.Tables("AdhocSOut").Rows(0)("GNNo"), ds.Tables("AdhocSOut").Rows(0)("AdhocStockInID"))
                                'Dim lstGenINWNo As New ListItem
                                'lstGenINWNo = New ListItem(ds.Tables("AdhocSOut").Rows(0)("GNNo"), ds.Tables("AdhocSOut").Rows(0)("AdhocStockInID"))
                                'cboGenINWNo.Items.Add(lstGenINWNo)
                                'cboGenINWNoUpdate.Items.Add(lstGenINWNo)
                                'cboGenINWNoUpdate.SelectedValue = ds.Tables("AdhocSOut").Rows(0)("AdhocStockInID")
                                'cboGenINWNo.SelectedValue = ds.Tables("AdhocSOut").Rows(0)("AdhocStockInID")
                            End If
                            cboGenINWNo.Enabled = False
                            cboGenINWNoUpdate.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("StockPointID")) Then
                            dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("AdhocSOut").Rows(0)("SPName"), ds.Tables("AdhocSOut").Rows(0)("StockPointID"))
                            cboStockPoint.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Incharge_ExecutiveID")) Then
                            dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("AdhocSOut").Rows(0)("IName"), ds.Tables("AdhocSOut").Rows(0)("Incharge_ExecutiveID"))
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Remarks")) Then
                            txtNarration.Text = ds.Tables("AdhocSOut").Rows(0)("Remarks")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Purpose")) Then
                            dbac.sb_SelectIn_AddList(cboPurpose, ds.Tables("AdhocSOut").Rows(0)("Purpose"), ds.Tables("AdhocSOut").Rows(0)("PurposeID"))
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("ProcessToDo")) Then
                            txtNatureProcess.Text = ds.Tables("AdhocSOut").Rows(0)("ProcessToDo")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Duration")) Then
                            txtDuration.Text = ds.Tables("AdhocSOut").Rows(0)("Duration")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Transport")) Then
                            txtTransport.Text = ds.Tables("AdhocSOut").Rows(0)("Transport")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("TransportRefNo")) Then
                            txtTransportRefNo.Text = ds.Tables("AdhocSOut").Rows(0)("TransportRefNo")
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("PreparedByID")) Then
                            Preparedby.UsrCtrlValue = ds.Tables("AdhocSOut").Rows(0)("PreparedByID")
                            Preparedby.UsrCtrlText = ds.Tables("AdhocSOut").Rows(0)("PrepareBy")
                            Preparedby.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("FormJJID")) Then
                            hid_Formjj.Value = ds.Tables("AdhocSOut").Rows(0)("FormJJID")
                            If CInt(hid_Formjj.Value) > 0 Then
                                chkFormJJ.Checked = True
                            End If
                        Else
                            hid_Formjj.Value = 0
                        End If
                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("FormJJNO")) Then
                            txtFormJJ.Text = ds.Tables("AdhocSOut").Rows(0)("FormJJNO")
                            btnFormJJ.Style.Add("display", "table-cell")
                        End If

                        'For intindex = 0 To ds.Tables("AdhocSOut1").Rows.Count - 1
                        '    If Not IsDBNull(ds.Tables("AdhocSOut1").Rows(intindex)("AllowDeletion")) Then
                        '        intADelet = ds.Tables("AdhocSOut1").Rows(intindex)("AllowDeletion")
                        '    End If
                        '    If intADelet = 1 Then
                        '        'cboStockPointT0.Enabled = False
                        '        cboStockPoint.Enabled = False
                        '        Exit For
                        '    End If
                        'Next


                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Form57ID")) Then
                            hid_Form57F3.Value = ds.Tables("AdhocSOut").Rows(0)("Form57ID")
                            If CInt(hid_Form57F3.Value) > 0 Then
                                chkForm57f3.Checked = True
                            End If
                        Else
                            hid_Form57F3.Value = 0
                        End If
                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Form57NO")) Then
                            txtForm57f3.Text = ds.Tables("AdhocSOut").Rows(0)("Form57NO")
                            btnForm57f3.Style.Add("display", "table-cell")
                        End If

                        If hid_FormRight.Value = 0 Then
                            chkFormJJ.Enabled = False
                            chkForm57f3.Enabled = False
                        End If
                        btnSearch.Style.Add("display", "none")
                        btnNew.Style.Add("display", "none")

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("Year")) Then
                            If ds.Tables("AdhocSOut").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("AdhocSOut").Rows(0)("BranchID")) Then
                            If ds.Tables("AdhocSOut").Rows(0)("BranchID") <> Session("BranchID") Then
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

            If (arRights(5).ToLower = "y") Then
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
            End If
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

            If (arRights(1).ToLower = "y") Then
                hid_FormRight.Value = 1
            Else
                hid_FormRight.Value = 0
                chkFormJJ.Enabled = False
                chkForm57f3.Enabled = False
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


            sb_OptionalChanges(True)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        hid_ModID.Value = ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT
    End Sub

    Sub sb_OptionalChanges(ByVal flag)
        Try
            If (flag = True) Then
                If (ds.Tables("aOptionsMACGRP").Rows.Count > 0) Then
                    Dim dr() As DataRow = ds.Tables("aOptionsMACGRP").Select("FieldName='Incharge'")
                    If CInt(Session("BranchID")) = 2 Then
                        If (dr.Length = 1) Then
                            cboIncharge.SelectedValue = dr(0)("DefaultValue")
                            UpnlIncharge.Update()
                        End If
                    End If

                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='Purpose'")
                    If (dr.Length = 1) Then
                        cboPurpose.SelectedValue = dr(0)("DefaultValue")
                        UpnlPurpose.Update()
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sb_sessclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SupplierChange.ValueChanged
        Try
            Dim strdel As String = ""
            cboGenINWNo.CssClass = "txtbox"
            cboGenINWNoUpdate.CssClass = "hiddencol"

            If (hid_ID.Value = "0") Then
                
                Session("AdhocStockOutflag") = Nothing
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = Session("AdhocStockOutflag")
                Session("SessAdhocStockOUTID" + "_" + hidGID.Value) = Nothing
                If Not (Session("SessAdhocStockOUT" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessAdhocStockOUT" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessAdhocStockOUT" + "_" + hidGID.Value) = dt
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
                If cboDeliveryTo.SelectedValue <> 4 Then
                    txtName.Enabled = False
                    usrctrlSupplier.UsrCtrlVisibility = True
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                Else
                    usrctrlSupplier.UsrCtrlVisibility = False
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    txtName.Enabled = True
                End If

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                sb_OptionalChanges(True)

            End If

            If hid_ID.Value <> "0" Then
                btnPrintWithValue.Style.Add("Display", "table-cell")
            Else
                btnPrintWithValue.Style.Add("Display", "None")
            End If

            Me.THIRDLEVEL.sb_ctrlEnable()
            UpdatePanelCtrl.Update()
            'cboDeliveryTo.SelectedValue = "4"
            'cboType.SelectedValue = "3"
           ScriptManager1.SetFocus(txtName)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
         
            If Not (Session("SessAdhocStkOutSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessAdhocStkOutSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessAdhocStkOutSerialNo" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("SessAdhocStkOutSerialNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessAdhocStkOutSerialNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessAdhocStkOutSerialNoSummary" + "_" + hidGID.Value) = dt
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

            'cboGenINWNo.Enabled = False
            'cboGenINWNoUpdate.Enabled = False
            'cboGenINWNo.SelectedValue = ""
          
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_GenInwardNo(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenINNO.ValueChanged
        Try
            If hid_ID.Value = "0" Then
                Dim dtGIN As DataTable = Session("SessAdhocStockOUT" + "_" + hidGID.Value)
                Dim strparam As String
                strparam = dbac.fn_concat("AdhocStockInID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboGenINWNo.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_01252_S_AdhocIN", strparam, "Autofill")

                If Not ds Is Nothing Then
                    If ds.Tables("Autofill").Rows.Count > 0 Then
                        dtGIN = ds.Tables("Autofill")
                    End If
                End If

                If cboGenINWNo.SelectedValue = "-1" Then
                    dtGIN = CType(Session("SessAdhocStockOUT" + "_" + hidGID.Value), DataTable)

                    dtGIN.Rows.Clear()
                    dtGIN.AcceptChanges()

                    Session("SessAdhocStockOUT" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                Else
                    Session("SessAdhocStockOUT" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sb_Genchange(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenChange.ValueChanged
        Try
            If hid_ID.Value = "0" Then

                If cboType.SelectedValue = "1" Then
                    strparam = ""
                    strparam = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Year.Value, 1)
                    strparam &= dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1) 'usrctrlSupplier.UsrCtrlValue, 1)
                    strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, UCase(cboDeliveryTo.SelectedItem.Text), 1)
                    strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                    dsgen = dbac.fn_sp_DataSetTblNm("SP_01251_S_ADHOCSTOCKIN", strparam, "AdhocInNO")
                    If Not dsgen Is Nothing Then
                        dbac.sb_SelectInAssign_SI(cboGenINWNo, "GNNo", "AdhocStockInID", dsgen.Tables("AdhocInNO"))
                    End If
                    If cboType.SelectedValue = 1 Then
                        pnlGenINW.Update()
                    End If
                    If cboDeliveryTo.SelectedValue <> 4 Then
                        txtName.Enabled = False
                        txtNameExec.Enabled = False
                        usrctrlSupplier.UsrCtrlVisibility = True
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        usrctrlNameExe.UsrCtrlVisibility = True
                        usrctrlNameExe.UsrCtrl_AcceptChanges()
                    Else
                        usrctrlSupplier.UsrCtrlVisibility = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        usrctrlNameExe.UsrCtrlVisibility = False
                        usrctrlNameExe.UsrCtrl_AcceptChanges()
                        txtName.Enabled = True
                        txtNameExec.Enabled = True

                    End If
                End If
            End If

            If cboDeliveryTo.SelectedValue = "4" Then

                'txtNameExec.Visible = True
                txtNameExec.Style.Add("Display", "table-cell")
                usrctrlNameExe.UsrCtrlVisibility = False
                usrctrlNameExe.UsrCtrl_AcceptChanges()

            Else

                'txtNameExec.Visible = False
                txtNameExec.Style.Add("Display", "none")
                usrctrlNameExe.UsrCtrlVisibility = True
                usrctrlNameExe.UsrCtrl_AcceptChanges()
            End If

            If hid_ID.Value <> "0" And Session("AdhocStockOutflag") <> Nothing Then
                cboGenINWNo.Enabled = False
            Else
                cboGenINWNo.Enabled = True
                'pnlGenINW.Update()
            End If

            'sb_GenInwardNo(sender, e)
            'pnlGenINW.Update()
            If hid_ID.Value = "0" Then
                Dim dtGIN As DataTable
                dtGIN = CType(Session("SessAdhocStockOUT" + "_" + hidGID.Value), DataTable)
                dtGIN.Rows.Clear()
                dtGIN.AcceptChanges()
                Session("SessAdhocStockOUT" + "_" + hidGID.Value) = dtGIN
            End If
            Me.THIRDLEVEL.gridFill()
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
    Protected Sub sb_seeSPclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSPChange.ValueChanged
        Try
            If hid_ID.Value = "0" Or hid_ID.Value = "" Then
                Dim dt As DataTable

                Session("AdhocStockOutflag") = Nothing
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = Session("AdhocStockOutflag")
                Session("SessAdhocStockOUTID" + "_" + hidGID.Value) = Nothing

                If Not Session("SessAdhocStockOUT" + "_" + hidGID.Value) Is Nothing Then
                    dt = CType(Session("SessAdhocStockOUT" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessAdhocStockOUT" + "_" + hidGID.Value) = dt
                End If
                Me.THIRDLEVEL.gridFill()
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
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
    Protected Sub cboDeliveryTo_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboDeliveryTo.SelectedIndexChanged
        Try
            'If hid_ID.Value = "0" And Session("AdhocStockOutflag") = Nothing Then

            '    txtNameExec.Text = ""
            '    UplNameExe.Update()
            '    usrctrlNameExe.UsrCtrlText = ""
            '    txtNumber.Text = ""
            '    UplNumber.Update()
            '    txtEmail.Text = ""
            '    UplEmail.Update()
            '    txtAddress.Text = ""
            '    ' txtNameExec.Enabled = True
            '    usrctrlNameExe.UsrCtrlEnabled = True
            '    txtNumber.Enabled = True
            '    txtEmail.Enabled = True
            'End If


            If cboDeliveryTo.SelectedValue = "4" Then
                sb_FocusTxt("txtName")
            Else
                sb_FocusDDL("usrctrlSupplier")
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub cboType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboType.SelectedIndexChanged
        Try
            If cboType.SelectedValue = "1" Then
                SetCtrlFocus(cboGenINWNo)
            Else
                SetCtrlFocus(cboType)
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub cboStockPoint_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboStockPoint.SelectedIndexChanged
        Try
            SetCtrlFocus(cboStockPoint)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub SetCtrlFocus(ByVal ctl As Object)
        Dim SCMR As ScriptManager = ScriptManager.GetCurrent(Me.Page)
        SCMR.SetFocus(ctl)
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

    Protected Sub grdSerialNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdSerialNo.RowDeleting
        Try
            Dim intind As Integer
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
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
            If Not (HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("SessAdhocStkOutSerialNo" + "_" + hidGID.Value) = dts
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


            If Not Session("TBLPRIMARYV" + "_" + hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPRIMARYV" + "_" + hidGID.Value) = ds.Tables
            End If

            If Not Session("TBLPDF" + "_" + hidGID.Value) Is Nothing Then
                ds.Clear()
                Session("TBLPDF" + "_" + hidGID.Value) = ds.Tables
            End If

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
            'PDFViewer()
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
End Class