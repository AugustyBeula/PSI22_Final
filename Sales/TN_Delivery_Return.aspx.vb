Imports System.Data
Imports System.Xml
Imports System.IO

Partial Class Sales_TN_Delivery_Return
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim strSearchList As New SearchList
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

            lblLastDCRNO.Text = strSearchList.fnLastVNO("tmdcsaleReturns")
            pnlLastDCRNO.Update()

            Session("sessionquery") = " tmdcsalereturns.branchid=" & Session("branchid") & " and year=" & Session("FinYear")
            Session("SalesIndex") = "3"
            Session("SerialIndex") = "7"
            Session("PurchaseIndex") = Nothing

            hidYear.Value = Session("Finyear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            txtDCNO.Enabled = False
            If (Not Request.QueryString("Customerid") Is Nothing) Then
                hidcid.Value = Request.QueryString("Customerid")
            Else
                hidcid.Value = ""
            End If
            'If (Not Request.QueryString("Customername") Is Nothing) Then
            '    txtCustomer.Text = Request.QueryString("Customername")
            'Else
            '    txtCustomer.Text = ""
            'End If

            ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()

            Dim specificRootName As String

            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode


            If Not Page.IsPostBack Then



                ' Generate a new GUID
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()
                '       Session("guidString") = guidString

                hidGID.Value = guidString



            End If


            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)



            specificRootName = "GD_DCSalesReturn"

            '  specificLbr = "InvoiceLabourBillVer1"
            ' Construct the XPath query to select the specific root node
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



            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = 0
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            ''If (hidid.Value <> 0) Then
            If (Session("deliveryreturnflage") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("deliveryreturnflage")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("deliveryreturnflage") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")
            If Not IsPostBack Then
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_DCSalesReturn", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Me.ClientScript.RegisterStartupScript(Me.GetType, "Date", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
                'Me.ClientScript.RegisterStartupScript(Me.GetType,"test", "<script language='javascript'>RequestHandlerload();</script>")
                Session("SessDCSalesRetID" + "_" + hidGID.Value) = Nothing
                sb_FocusDDL("usrctrlCustomer")
            End If

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("mStockPoints")
            ArParam.Add(strparam)

            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                ArSQL.Add("SP_00504_S_tmDeliveryreturn")
                ArTblNm.Add("TMDelRet")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                ' If (ds.Tables("mStockPoints").Rows.Count > 0) Then
                dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
                If cboStockPoint.Items.Count > 2 Then
                    If Not IsDBNull(ds.Tables("mStockPoints").Rows(0)("BranchID")) Then
                        Dim i As Integer = 0
                        For Each row As DataRow In ds.Tables("mStockPoints").Rows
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
                'End If
            End If
            sb_FocusDDL("usrctrlCustomer")

            If Not ds Is Nothing Then
                sb_Rights()
                If (hidid.Value <> "0") Then
                    If ds.Tables("TMDelRet").Rows.Count > 0 Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                        usrctrlCustomer.UsrCtrlEnabled = False
                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                        btnSearch.Style.Add("display", "none")
                        If hidYear.Value = ds.Tables("TMDelRet").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("No")) Then
                                txtDCNO.Text = ds.Tables("TMDelRet").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("No")) Then
                                txtDCNO.Text = ds.Tables("TMDelRet").Rows(0)("No") & "/" & ds.Tables("TMDelRet").Rows(0)("Year")
                            End If
                        End If
                        'If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("No")) Then
                        '    txtDCNO.Text = ds.Tables("TMDelRet").Rows(0)("No")
                        'End If
                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("TMDelRet").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("TMDelRet").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("CustomerID")) Then
                            hidcid.Value = ds.Tables("TMDelRet").Rows(0)("CustomerID")
                        End If

                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("CustomerName")) Then
                            usrctrlCustomer.UsrCtrlText = ds.Tables("TMDelRet").Rows(0)("CustomerName")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("CustomerID")) Then
                            usrctrlCustomer.UsrCtrlValue = ds.Tables("TMDelRet").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("StockPointID")) Then
                            'cboStockPoint.SelectedValue = ds.Tables("TMDelRet").Rows(0)("StockPointID")
                            dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("TMDelRet").Rows(0)("SName"), ds.Tables("TMDelRet").Rows(0)("StockPointID"))
                            hidStockPoint.Value = ds.Tables("TMDelRet").Rows(0)("StockPointID")
                            cboStockPoint.Enabled = False
                        End If
                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("TMDelRet").Rows(0)("Remarks")
                        End If

                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("Year")) Then
                            If ds.Tables("TMDelRet").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("TMDelRet").Rows(0)("BranchID")) Then
                            If ds.Tables("TMDelRet").Rows(0)("BranchID") <> Session("BranchID") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                    End If
                End If
            End If
            Session("sessionPopUpQuery") = "tm.customerid =" & hidcid.Value & "and tm.branchid=" & Session("branchid")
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DELIVERYRETURN
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlCustomer, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_Clear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            Session("deliveryreturnflage") = Nothing
            Session("SessDCSalesRetID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessDCSalesRet" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessDCSalesRet" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessDCSalesRet" + "_" + hidGID.Value) = dt
            End If

            Session("DT_DCSalesRetSerialNoID" + "_" + hidGID.Value) = Nothing
            Session("DCSalesRetSerialSummDelFlag" + "_" + hidGID.Value) = Nothing

            If Not (Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As New DataTable
                dt = CType(Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value) = dt
                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If

            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_DCSalesRetSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As New DataTable
                dt = CType(Session("DT_DCSalesRetSNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_DCSalesRetSNoSummary" + "_" + hidGID.Value) = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.DataBind()
            End If
            'Dim ArSQL As ArrayList = New ArrayList()
            'Dim ArParam As ArrayList = New ArrayList()
            'Dim ArTblNm As ArrayList = New ArrayList()
            'Dim strparam As String = ""
            'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            'ArSQL.Add("USP_S_50084_BranchStockPoint")
            'ArTblNm.Add("mStockPoints")
            'ArParam.Add(strparam)
            'Dim ds1 As New dataset
            'ds1 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            'If cbostockpoint.Items.Count > 2 Then
            '    If Not IsDBNull(ds1.Tables("mStockPoints").Rows(0)("BranchID")) Then
            '        Dim i As Integer = 0
            '        For Each row As DataRow In ds1.Tables("mStockPoints").Rows
            '            Dim SID As Integer = CInt(row("BranchID"))
            '            i += 1
            '            If SID > 0 Then
            '                cbostockpoint.SelectedIndex = i
            '                Exit For
            '            End If
            '        Next
            '    End If
            'Else
            '    cbostockpoint.SelectedIndex = "1"
            'End If



            upnlSNOSummary.Update()

            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            UpdatePanelCtrl.Update()
            sb_FocusDDL("usrctrlCustomer")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            chkShowAllBatch.Checked = False
            pnlShowAllItems.Style.Add("display", "none")

            If HidSerialType.Value = 3 Then
                ' ''If hidShowAllItems.Value = "1" Then
                ' ''    chkShowAllBatch.Checked = False
                ' ''    pnlShowAllItems.Style.Add("display", "table-cell")
                ' ''End If
            End If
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
    Protected Sub hidSerialSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialSessClear.ValueChanged
        Try

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value) = dts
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
            ScriptManager1.SetFocus(txtPacking)
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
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

            HttpContext.Current.Session("DCSalesRetSerialSummDelFlag" + "_" + hidGID.Value) = Nothing
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        If Not (Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            Dim dtSno As DataTable
            dtSno = CType(Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value), DataTable)
            dtSno.Rows.Clear()
            dtSno.AcceptChanges()
            Session("DT_DCSalesRetSerialNo" + "_" + hidGID.Value) = dtSno
        End If

        If Not (Session("DT_DCSalesRetSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
            Dim dtSnoSummary As DataTable
            dtSnoSummary = CType(Session("DT_DCSalesRetSNoSummary" + "_" + hidGID.Value), DataTable)
            dtSnoSummary.Rows.Clear()
            dtSnoSummary.AcceptChanges()
            Session("DT_DCSalesRetSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
        End If

        Session("DT_DCSalesRetSerialNoID" + "_" + hidGID.Value) = Nothing
        Session("DCSalesRetSerialSummDelFlag" + "_" + hidGID.Value) = Nothing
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
            Dim txt_BillNo As Usr_Ctrl_SearchListVer2
            txt_BillNo = CType(headerRow.FindControl("txt_BillNo"), Usr_Ctrl_SearchListVer2)
            txtPartnumber = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_BillNo.UsrCtrlText = txt_BillNo.UsrCtrlText
            txt_BillNo.UsrCtrlValue = txt_BillNo.UsrCtrlValue
            txt_BillNo.UsrCtrlEnabled = False
            txt_BillNo.UsrCtrl_AcceptChanges()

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

    Public Sub Stkclear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSTkClear.ValueChanged
        Dim strparam As String = ""
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList
        strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        ArSQL.Add("USP_S_50084_BranchStockPoint")
        ArTblNm.Add("StockPoint")
        ArParam.Add(strparam)
        Dim ds1 As New DataSet
        ds1 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds1.Tables("StockPoint"))
        If cboStockPoint.Items.Count > 2 Then
            If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
                Dim i As Integer = 0
                For Each row As DataRow In ds1.Tables("StockPoint").Rows
                    Dim SID As Integer = CInt(row("BranchID"))
                    i += 1
                    If SID > 0 Then
                        cboStockPoint.Enabled = True
                        cboStockPoint.SelectedIndex = i
                        pnlstockpoint.Update()
                        Exit For
                    Else
                        cboStockPoint.Enabled = True
                        cboStockPoint.SelectedIndex = "-1"
                        pnlstockpoint.Update()
                    End If
                Next
            End If
        Else
            cboStockPoint.Enabled = True
            cboStockPoint.SelectedIndex = "1"
            pnlstockpoint.Update()
        End If
    End Sub
End Class
'
