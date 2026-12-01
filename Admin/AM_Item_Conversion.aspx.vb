Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Admin_AM_Item_Conversion
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex, intADelet As Int16
    Public Shared intind As Int16
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()

        Session("PurchaseIndex") = "21"
        Session("SerialIndex") = "21"
        Me.ClientScript.RegisterStartupScript(Me.GetType, "Date", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btndt',singleClick:false});</SCRIPT>")

        Session("sessionquery") = " tmIC.branchid=" & Session("branchid") & " and year=" & Session("FinYear")
        hidyear.Value = Session("Finyear")
        txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
        hidbranchid.Value = Session("branchid")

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
        specificRootName = "GD_Item_Conversion"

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

            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = "0"
            End If
        End If

        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        If (Session("ItemConversionflag") <> Nothing And hidid.Value <> "0") Then
            hidmode.Value = Session("ItemConversionflag")
        Else
            hidmode.Value = "0"
        End If

        If (Request.QueryString("FA_VFlag") = 1) Then
            hidmode.Value = 1
            Session("ItemConversionflag") = 1
        End If

        Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""

        strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        ArSQL.Add("USP_S_50084_BranchStockPoint")
        ArTblNm.Add("mStockPoints")
        ArParam.Add(strparam)

        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

        If (Session("ItemConversionflag") <> Nothing And Request.QueryString("id") <> 0) Then
            Dim dbac As New DBAccess.DBAccess

            strparam = dbac.fn_concat("ItemConversionID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 0)

            ArSQL.Add("USP_50010_S_tmItemConversion")
            ArParam.Add(strparam)
            ArTblNm.Add("ItemConversion")

        End If

        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        sb_FocusTxt("txtPurpose")
        If Not Page.IsPostBack Then
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()
            M_pnlSerialNo.Style.Add("display", "none")
            M_upnlSerialNo.Update()
        End If

        If Not ds Is Nothing Then

            hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_Item_Conversion", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

            

            sb_Rights()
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
            If (Session("ItemConversionflag") <> Nothing And Request.QueryString("id") <> 0) Then
                If (ds.Tables("ItemConversion").Rows.Count > 0) Then
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                    If Not ds Is Nothing Then
                        If ds.Tables("ItemConversion").Rows.Count > 0 Then

                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("VNo")) Then
                                textVNo.Text = ds.Tables("ItemConversion").Rows(0)("VNo")
                            End If

                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("Date")) Then
                                txtDate.Text = Format(ds.Tables("ItemConversion").Rows(0)("Date"), "dd-MMM-yyyy")

                            End If
                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("Purpose")) Then
                                txtPurpose.Text = ds.Tables("ItemConversion").Rows(0)("Purpose")
                            End If
                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("ExecutiveName")) Then
                                InchargeSearch.UsrCtrlText = ds.Tables("ItemConversion").Rows(0)("ExecutiveName")
                                InchargeSearch.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("InchargeID")) Then
                                InchargeSearch.UsrCtrlValue = ds.Tables("ItemConversion").Rows(0)("InchargeID")
                                InchargeSearch.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("Remarks")) Then
                                txtRemarks.Text = ds.Tables("ItemConversion").Rows(0)("Remarks")
                            End If

                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("StockPointID")) Then
                                dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("ItemConversion").Rows(0)("StockPointName"), ds.Tables("ItemConversion").Rows(0)("StockPointID"))
                                cboStockPoint.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("Year")) Then
                                If ds.Tables("ItemConversion").Rows(0)("Year") <> Session("FinYear") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("ItemConversion").Rows(0)("BranchID")) Then
                                If ds.Tables("ItemConversion").Rows(0)("BranchID") <> Session("BranchID") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                        End If
                    End If
                End If
            End If
        End If
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEMCONVERSION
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
                End If
            End If
            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (HidRights.Value.Trim = "") Then
                If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNoSessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSerialSessClear.ValueChanged
        Dim dts As New DataTable
        If Not (HttpContext.Current.Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            dts = CType(HttpContext.Current.Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value), DataTable)
            dts.Rows.Clear()
            dts.AcceptChanges()
            HttpContext.Current.Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value) = dts
        End If
        grdSerialNo.DataSource = dts
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()

        Dim dtClear As New DataTable
        If Not (HttpContext.Current.Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value) Is Nothing) Then
            dtClear = CType(HttpContext.Current.Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value), DataTable)
            dtClear.Rows.Clear()
            dtClear.AcceptChanges()
            HttpContext.Current.Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value) = dtClear
        End If
        M_grdSerialNo.DataSource = dtClear
        M_grdSerialNo.DataBind()
        M_pnlSerialNo.Style.Add("display", "none")
        M_upnlSerialNo.Update()
    End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            chkShowAllBatch.Checked = False
            pnlShowAllItems.Style.Add("display", "none")

            If HidSerialType.Value = 3 Then
                If hidShowAllItems.Value = "1" Then
                    chkShowAllBatch.Checked = False
                    pnlShowAllItems.Style.Add("display", "table-cell")
                End If
            End If

            ' ''If hidShowAllItems.Value = "1" Then
            ' ''    chkShowAllBatch.Checked = False
            ' ''    pnlShowAllItems.Style.Add("display", "table-cell")
            ' ''Else
            ' ''    chkShowAllBatch.Checked = False
            ' ''    pnlShowAllItems.Style.Add("display", "none")
            ' ''End If

            IDSerialNoGrid.sb_SerialNo()
            If Hid_SNoType.Value = 1 Then
                M_pnlSerialNo.Style.Add("display", "table-cell")
                M_upnlSerialNo.Update()
            Else
                pnlSerialNo.Style.Add("display", "table-cell")
                upnlSerialNo.Update()
            End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged
        Try
            IDSerialNoGrid.sb_SNoSessionAdd()

            If Hid_SNoType.Value = 1 Then
                If M_lblQtyErrMsg.Text <> "" Then
                    Exit Sub
                Else
                    M_pnlSerialNo.Style.Add("display", "none")
                    M_upnlSerialNo.Update()

                    Dim obj As Object
                    obj = THIRDLEVEL.FindControl("SECONDLEVEL")
                    Dim GVIdeaGrid As GridView
                    GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                    Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
                    ScriptManager1.SetFocus(txtPacking)

                End If
            Else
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
            End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_Clrsess(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_stockpointClrsess.ValueChanged
        Try
            Dim dt As DataTable
            HttpContext.Current.Session("SessItemConversionID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessItemConversion" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SessItemConversion" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessItemConversion" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value) = dt
            End If
            If Not (Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value) = dt
            End If
            If Not (Session("DT_ItemConversionSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_ItemConversionSNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_ItemConversionSNoSummary" + "_" + hidGID.Value) = dt
            End If
            THIRDLEVEL.gridFill()
            upnlSerialNo.Update()
            M_upnlSerialNo.Update()
            upnlSNOSummary.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_formReset(ByVal sender As Object, ByVal e As EventArgs) Handles hid_formReset.ValueChanged
        Try
            Dim dt As DataTable
            HttpContext.Current.Session("SessItemConversionID" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("ItemConversionflag" + "_" + hidGID.Value) = Nothing

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = 0

            If Not (Session("SessItemConversion" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SessItemConversion" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessItemConversion" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_ItemConversionSerialNo" + "_" + hidGID.Value) = dt
            End If
            If Not (Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_ItemConversionSerialNo_Minus" + "_" + hidGID.Value) = dt
            End If
            If Not (Session("DT_ItemConversionSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("DT_ItemConversionSNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_ItemConversionSNoSummary" + "_" + hidGID.Value) = dt
            End If
            divdt.Style.Add("display", "table-cell")

            grdSerialNo.DataSource = Nothing
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")

            M_grdSerialNo.DataSource = Nothing
            M_grdSerialNo.DataBind()
            M_pnlSerialNo.Style.Add("display", "none")

            grdSNOSummary.DataSource = Nothing
            grdSNOSummary.DataBind()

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

            THIRDLEVEL.gridFill()
            upnlSerialNo.Update()
            M_upnlSerialNo.Update()
            upnlSNOSummary.Update()
            UpdatePanelCtrl.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(ScriptManager1.FindControl(StrctrlNm), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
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
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub M_grdSerialNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles M_grdSerialNo.RowCommand
        If e.CommandName = "ADD" Then
            IDSerialNoGrid.grdSerialNo_RowCommand()
            '''''for focus

            Dim inti As Integer = M_grdSerialNo.Rows.Count
            Dim txtSerialNo As TextBox = CType(M_grdSerialNo.Rows(inti - 1).FindControl("M_txtSerialNo"), TextBox)
            If txtSerialNo.Enabled = True Then
                ScriptManager1.SetFocus(txtSerialNo)
            End If
        End If
    End Sub

    Protected Sub M_grdSerialNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles M_grdSerialNo.RowDeleting
        Try
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
