Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Stock_TN_Stock_Outward_Stock
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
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
            sb_ModuleDet()
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmStockOut_StockPoints")
            pnlLastVoucherNo.Update()

            Session("sessionquery") = " tmSOSP.branchid=" & Session("branchid") & " and year=" & Session("Finyear")
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("Stockindex") = "5"
            Session("GeneralIndex") = Nothing
            Session("SerialIndex") = "32"

            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            hidyear.Value = Session("Finyear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))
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

            specificRootName = "GD_StockOutSP"
        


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
            If Not IsPostBack Then

                pnlPartNumber.Style.Add("display", "none")
                If (Not Request.QueryString("id") Is Nothing) Then
                    hidid.Value = Request.QueryString("id").ToString()
                Else
                    Session("SessStkOutSPSerialNoSummary" + "_" + hidGID.Value) = Nothing
                    Session("SessStkOutSPSerialNo" + "_" + hidGID.Value) = Nothing
                    hidid.Value = 0
                End If
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (hidid.Value <> 0) Then
                hidmode.Value = Session("StockOutSPflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("StockOutSPflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            If (Not Page.IsPostBack) Then
                HttpContext.Current.Session("SessSOSPID" + "_" + hidGID.Value) = Nothing
                txtReference.Focus()
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_StockOutSP", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("mStockPoints")
                ArParam.Add(strparam)

                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("sp_00806_S_Executive")
                ArTblNm.Add("Executive")
                ArParam.Add(strparam)
            End If

            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("StockOutSPID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                ArSQL.Add("SP_00807_S_StockOutSP")
                ArTblNm.Add("StockOutSP")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If (Not Page.IsPostBack) Then
                If Not ds Is Nothing Then

                    'If (ds.Tables("mStockPoints").Rows.Count > 0) Then
                    dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
                    dbac.sb_SelectInAssign(cboStockPointT0, "Name", "StockPointID", ds.Tables("mStockPoints"))
                    'End If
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

                    If cboStockPointT0.Items.Count = 2 Then
                        cboStockPointT0.SelectedIndex = "1"
                    End If
                    If (ds.Tables("Executive").Rows.Count > 0) Then
                        dbac.sb_SelectInAssign(cboIncharge, "Name", "ExecutiveID", ds.Tables("Executive"))
                    End If
                    If cboIncharge.Items.Count = 2 Then
                        cboIncharge.SelectedIndex = "1"
                    End If
                End If
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()
            End If
            If Not ds Is Nothing Then

                sb_Rights()


                'If (hidid.Value <> "0") Then
                If (hidid.Value <> "0" And Session("StockOutSPflag") <> Nothing) Then
                    If (ds.Tables("StockOutSP").Rows.Count > 0) Then
                        Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")
                        If hidyear.Value = ds.Tables("StockOutSP").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("No")) Then
                                txtVNO.Text = ds.Tables("StockOutSP").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("No")) Then
                                txtVNO.Text = ds.Tables("StockOutSP").Rows(0)("No") & "/" & ds.Tables("StockOutSP").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("StockOutSP").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("StockOutSP").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("StockPointID")) Then
                            cboStockPoint.SelectedValue = ds.Tables("StockOutSP").Rows(0)("StockPointID")
                            cboStockPoint.Enabled = False
                            ' dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("StockOutSP").Rows(0)("StockPoint"), ds.Tables("StockOutSP").Rows(0)("StockPointID"))
                        End If

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("Incharge_ExecutiveID")) Then
                            'cboIncharge.SelectedValue = ds.Tables("StockOutSP").Rows(0)("Incharge_ExecutiveID")
                            dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("StockOutSP").Rows(0)("Executive"), ds.Tables("StockOutSP").Rows(0)("Incharge_ExecutiveID"))
                        End If

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("ToStockPointID")) Then
                            'cboStockPointT0.SelectedValue = ds.Tables("StockOutSP").Rows(0)("ToStockPointID")
                            dbac.sb_SelectIn_AddList(cboStockPointT0, ds.Tables("StockOutSP").Rows(0)("ToStockPoint"), ds.Tables("StockOutSP").Rows(0)("ToStockPointID"))
                        End If

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("StockOutSP").Rows(0)("Remarks")
                        End If
                        For intindex = 0 To ds.Tables("StockOutSP1").Rows.Count - 1
                            If Not IsDBNull(ds.Tables("StockOutSP1").Rows(intindex)("AllowDeletion")) Then
                                intADelet = ds.Tables("StockOutSP1").Rows(intindex)("AllowDeletion")
                            End If
                            If intADelet = 1 Then
                                cboStockPointT0.Enabled = False
                                cboStockPoint.Enabled = False
                                Exit For
                            End If
                        Next

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("Year")) Then
                            If ds.Tables("StockOutSP").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("StockOutSP").Rows(0)("BranchID")) Then
                            If ds.Tables("StockOutSP").Rows(0)("BranchID") <> Session("BranchID") Then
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
                DBAC.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKOUTSP
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            HttpContext.Current.Session("SessSOSPID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessSOSP" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSOSP" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSOSP" + "_" + hidGID.Value) = dt
            End If

            HttpContext.Current.Session("StockOutSPflag" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("SessStkOutSPSerialNoID" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("SessStkOutSPSummDelFlag" + "_" + hidGID.Value) = Nothing



            If Not (Session("SessStkOutSPSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessStkOutSPSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessStkOutSPSerialNo" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("SessStkOutSPSerialNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessStkOutSPSerialNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessStkOutSPSerialNoSummary" + "_" + hidGID.Value) = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If

            Me.THIRDLEVEL.gridFill()
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            hidmode.Value = "0"
            hidid.Value = ""
            HidSerialFlag.Value = ""
            Dim pn As TextBox = txtReference
            ScriptManager1.SetFocus(pn)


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
                            ' pnlstockpoint.Update()
                        End If
                    Next
                End If
            Else
                cboStockPoint.SelectedIndex = "1"
                ' pnlstockpoint.Update()
            End If
            cboStockPoint.Enabled = True
            pnlstockpoint.Update()
            If cboStockPointT0.Items.Count = 2 Then
                cboStockPointT0.SelectedIndex = "1"
                pnlstockpointTO.Update()
            End If


            If cboIncharge.Items.Count = 2 Then
                cboIncharge.SelectedIndex = "1"
                pnlIncharge.Update()
            End If

            'txtReference.Focus()
            'pnlReference.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub hidSerialSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialSessClear.ValueChanged
        Try

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("SessStkOutSPSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("SessStkOutSPSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("SessStkOutSPSerialNo" + "_" + hidGID.Value) = dts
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
            HttpContext.Current.Session("SessStkOutSPSummDelFlag" + "_" + hidGID.Value) = Nothing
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

    Protected Sub hidSNoAddClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSNoAddClear.ValueChanged
        Try

            'Dim dts As New DataTable
            'If Not (HttpContext.Current.Session("SessStkOutSPSerialNo") Is Nothing) Then
            '    dts = CType(HttpContext.Current.Session("SessStkOutSPSerialNo"), DataTable)
            '    'Dim Dv() As Data.DataRow
            '    'Dv = dbac.fn_UpdateDetail_Dt(dts)
            '    If dts.Rows.Count > 0 Then
            '        Dim dr() As DataRow
            '        dr = dts.Select("Serialno<>''")
            '        For inti As Integer = 0 To dr.Length - 1

            '        Next

            '    End If

            '    'If (hidid.Value = "0") Then
            '    '    dts.Rows.Clear()
            '    '    dts.AcceptChanges()
            '    'End If
            '    HttpContext.Current.Session("SessStkOutSPSerialNo") = dts
            'End If
            'grdSerialNo.DataSource = dts
            'grdSerialNo.DataBind()
            'pnlSerialNo.Style.Add("display", "none")
            'upnlSerialNo.Update()

            IDSerialNoGrid.sb_SerialNo()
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

    Protected Sub hidBAChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidBAChange.ValueChanged

        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            HttpContext.Current.Session("SessSOSPID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessSOSP" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSOSP" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSOSP" + "_" + hidGID.Value) = dt
            End If

            HttpContext.Current.Session("StockOutSPflag" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("SessStkOutSPSerialNoID" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("SessStkOutSPSummDelFlag" + "_" + hidGID.Value) = Nothing



            If Not (Session("SessStkOutSPSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessStkOutSPSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessStkOutSPSerialNo" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("SessStkOutSPSerialNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessStkOutSPSerialNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessStkOutSPSerialNoSummary" + "_" + hidGID.Value) = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If

            Me.THIRDLEVEL.gridFill()
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
