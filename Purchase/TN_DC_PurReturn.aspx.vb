Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Purchase_System_DC_PurReturn
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Dim modRights As New ModuleRights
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

            lblLastDCPurRetNO.Text = lngsearchlist.fnLastVNO("tmDCPurchaseReturns")
            pnlDCPurRetNo.Update()
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Session("PurchaseIndex") = "7"
            Session("SerialIndex") = "8"
            Session("SalesIndex") = Nothing
            Session("PurchaseIndexPopup") = True
            Session("sessionquery") = " tmDC.branchid=" & Session("branchid") & " and tmDC.year=" & Session("Finyear")
            '  Session("sessionquery") = " tmDCPurchaseReturns.branchid=" & Session("branchid")
            txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidyear.Value = Session("FinYear")
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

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

            specificRootName = "GD_DCPurchaseReturn"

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

            If Not Page.IsPostBack Then
                HttpContext.Current.Session("SessPurReturnID") = Nothing
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_DCPurchaseReturn", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                Dim pn As TextBox = CType(usrctrlSupplier.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)
            End If

            If (Not Request.QueryString("Supplierid") Is Nothing) Then
                hidSid.Value = Request.QueryString("Supplierid")
            Else
                hidSid.Value = ""
            End If
          
            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("Dcpurretflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("Dcpurretflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("Dcpurretflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close2", "<script language='javascript'>fnload(1);</script>")

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))


            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("mStockPoints")
            ArParam.Add(strparam)
            strparam = ""

            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("DCPurchaseReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                ArSQL.Add("SP_00373_S_MTPurret")
                ArTblNm.Add("PurReturn")
                ArParam.Add(strparam)
            End If
            'Ramakrishnan for MultiUom 09-Aug-2011 
            strparam = dbac.fn_concat("key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.MultipleUom, 0)
            ArSQL.Add("USP_00252_Options")
            ArTblNm.Add("aOpt")
            ArParam.Add(strparam)

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
                If cboStockPoint.Items.Count > 2 Then
                    If Not IsDBNull(ds.Tables("mStockPoints").Rows(0)("BranchID")) Then
                        Dim i As Integer = 0
                        For Each row As DataRow In ds.Tables("mStockPoints").Rows
                            Dim SID As Integer = CInt(row("BranchID"))
                            i += 1
                            If SID > 0 Then
                                cboStockPoint.Enabled = True
                                cboStockPoint.SelectedIndex = i
                                Exit For

                            End If
                        Next
                    End If
                Else
                    cboStockPoint.Enabled = True
                    cboStockPoint.SelectedIndex = "1"
                End If
            End If


            If Not ds Is Nothing Then
                sb_Rights()
                'Ramakrishnan for Assign hidden filed for DCPurchaseReturn HideCol 09-Aug-2011
                If Not IsDBNull(ds.Tables("aOpt").Rows(0)("Value")) Then
                    hidMultiUomController.Value = ds.Tables("aOpt").Rows(0)("Value")
                End If
                If (hidid.Value <> "0") Then
                    If ds.Tables("PurReturn").Rows.Count > 0 Then

                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()

                        If hidyear.Value = ds.Tables("PurReturn").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("No")) Then
                                txtVNO.Text = ds.Tables("PurReturn").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("No")) Then
                                txtVNO.Text = ds.Tables("PurReturn").Rows(0)("No") & "/" & ds.Tables("PurReturn").Rows(0)("Year")
                            End If
                        End If
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("Date")) Then
                            txtreqdt.Text = Format(ds.Tables("PurReturn").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("PurReturn").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("SupplierID")) Then
                            hidSid.Value = ds.Tables("PurReturn").Rows(0)("SupplierID")
                        End If

                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("SupplierName")) Then

                            usrctrlSupplier.UsrCtrlText = ds.Tables("PurReturn").Rows(0)("SupplierName")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("PurReturn").Rows(0)("SupplierID")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("StockPointID")) Then
                            cboStockPoint.SelectedValue = ds.Tables("PurReturn").Rows(0)("StockPointID")
                            hidStockPoint.Value = ds.Tables("PurReturn").Rows(0)("StockPointID")
                            cboStockPoint.Enabled = False
                        End If
                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("PurReturn").Rows(0)("Remarks")
                        End If
                        btnSearch.Style.Add("display", "none")
                        btnnew.Style.Add("display", "none")

                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("Year")) Then
                            If ds.Tables("PurReturn").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("PurReturn").Rows(0)("BranchID")) Then
                            If ds.Tables("PurReturn").Rows(0)("BranchID") <> Session("BranchID") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                    End If
                End If

               

            End If
            'Session("sessionPopUpQuery") = " supplierid =" & usrctrlSupplier.UsrCtrlValue & " and branchid=" & Session("branchid")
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASERETURN
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try

            HttpContext.Current.Session("DT_SalesDCPurRetSerialNoID" & "_" & hidGID.Value) = Nothing
            HttpContext.Current.Session("serialDCPurRetSummDelFlag" & "_" & hidGID.Value) = Nothing

            If Not (Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value) = dt
                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If
            If Not (Session("DT_DCPurRetSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_DCPurRetSNoSummary" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_DCPurRetSNoSummary" & "_" & hidGID.Value) = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            HttpContext.Current.Session("SessPurReturnID" & "_" & hidGID.Value) = Nothing
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessPurReturn" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurReturn" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurReturn" & "_" & hidGID.Value) = dt
            End If
            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            Me.THIRDLEVEL.gridFill()
            hidmode.Value = "0"
            Session("Dcpurretflag") = Nothing
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String
            cboStockPoint.Items.Clear()
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("StockPoints")
            ArParam.Add(strparam)
            Dim ds1 As New DataSet

            ds1 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not ds1 Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds1.Tables("StockPoints"))
            End If

            If cboStockPoint.Items.Count > 2 Then
                If Not IsDBNull(ds1.Tables("StockPoints").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds1.Tables("StockPoints").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then

                            cboStockPoint.Enabled = True
                            cboStockPoint.SelectedIndex = i
                            pnlstockpoint.Update()
                            Exit For
                        Else
                            cboStockPoint.SelectedIndex = "-1"
                            pnlstockpoint.Update()
                        End If
                    Next
                       
                       
                End If
            Else
                ' cboStockPoint.Items.Clear()
                cboStockPoint.Enabled = True
                cboStockPoint.SelectedIndex = "1"
                pnlstockpoint.Update()
            End If

            ' pnlstockpoint.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sbSupplierselect(ByVal sender As Object, ByVal e As EventArgs) Handles hidSupplierselect.ValueChanged
        Try
            HttpContext.Current.Session("SessPurReturnID" & "_" & hidGID.Value) = Nothing
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessPurReturn" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurReturn" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurReturn" & "_" & hidGID.Value) = dt
            End If
            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            Me.THIRDLEVEL.gridFill()
            hidmode.Value = "0"
            Session("Dcpurretflag") = Nothing
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(cboStockPoint)

            If cboStockPoint.Items.Count = 2 Then
                cboStockPoint.SelectedIndex = "1"
                pnlstockpoint.Update()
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
            IDSerialNoGrid.sb_SerialNo()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim DDL_PNNO As Usr_Ctrl_SearchListVer2
            Dim txt_PONO As Usr_Ctrl_SearchListVer2
            'Dim txt_Item As Usr_Ctrl_SearchListVer2

            DDL_PNNO = CType(headerRow.FindControl("txt_DCPurchaseNo"), Usr_Ctrl_SearchListVer2)
            txt_PONO = CType(headerRow.FindControl("dd_DCPurItem_PurDetailId"), Usr_Ctrl_SearchListVer2)
            'txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_PONO.UsrCtrlText = txt_PONO.UsrCtrlText
            txt_PONO.UsrCtrlValue = txt_PONO.UsrCtrlValue
            txt_PONO.UsrCtrlEnabled = False

            txt_PONO.UsrCtrl_AcceptChanges()
            DDL_PNNO.UsrCtrlText = DDL_PNNO.UsrCtrlText
            DDL_PNNO.UsrCtrlValue = DDL_PNNO.UsrCtrlValue
            DDL_PNNO.UsrCtrlEnabled = False

            DDL_PNNO.UsrCtrl_AcceptChanges()
            'txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            'txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            'txt_Item.UsrCtrlEnabled = False
            'txt_Item.UsrCtrl_AcceptChanges()

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            HttpContext.Current.Session("serialDCPurRetSummDelFlag" & "_" & hidGID.Value) = Nothing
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
            Dim intind As Integer = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub hidSerialSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialSessClear.ValueChanged
        Try
            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value) Is Nothing) Then
                If hid_RowStatus.Value = 0 Then
                    dts = CType(HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value), DataTable)
                    dts.Rows.Clear()
                    dts.AcceptChanges()
                    HttpContext.Current.Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value) = dts
                End If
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
    'Protected Sub Page_LoadComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LoadComplete
    '    Try
    '        Dim dtItem As New DataTable
    '        Dim dtSummary As New DataTable
    '        Dim dtSerialNo As New DataTable
    '        dtItem = CType(Session("SessDCPurReturn"), DataTable)

    '        If Not dtItem Is Nothing Then
    '            Dim drSno() As DataRow
    '            drSno = dbac.fn_UpdateDetail_Dt_X(dtItem)

    '            If drSno.Length <= 0 Then
    '                dtSummary = CType(Session("DT_DCPurRetSNoSummary"), DataTable)
    '                If Not dtSummary Is Nothing Then
    '                    dtSummary.Rows.Clear()
    '                    dtSummary.AcceptChanges()
    '                End If
    '                Session("DT_DCPurRetSNoSummary") = dtSummary
    '                upnlSerialNo.Update()
    '            End If
    '        Else
    '            dtSummary = CType(Session("DT_DCPurRetSNoSummary"), DataTable)
    '            If Not dtSummary Is Nothing Then
    '                dtSummary.Rows.Clear()
    '                dtSummary.AcceptChanges()
    '            End If
    '            Session("DT_DCPurRetSNoSummary") = dtSummary
    '            upnlSerialNo.Update()
    '        End If

    '    Catch ex As Exception
    '        lblQtyErrMsg.Text = ex.Message
    '    End Try
    'End Sub
    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        HttpContext.Current.Session("DT_SalesPurRetSerialNoID" & "_" & hidGID.Value) = Nothing
        HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & hidGID.Value) = Nothing

        If Not (Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCPurRetSerialNo" & "_" & hidGID.Value) = dt
        End If
        If Not (Session("DT_DCPurRetSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_DCPurRetSNoSummary" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_DCPurRetSNoSummary" & "_" & hidGID.Value) = dt
        End If
    End Sub
End Class
