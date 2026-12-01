Imports System.Data
Imports DBAccess.DBAccess
Imports System.Windows.Forms
Imports System.Xml
Imports System.IO

Partial Class Sales_TN_WorkOrder
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As DataSet
    Dim strSearchList As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim strparam As String
        Dim strUserParam As String

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        Session("ManufacturIndex") = 2
        Session("sessionquery") = " tmWO.Branchid=" & Session("Branchid") & " AND YEAR=" & Session("FinYear")

        'usrctrlCustomer.UsrCtrlText = hidCustomer.Value
        'usrctrlCustomer.UsrCtrlValue = hidCustomerID.Value
        'usrctrlCustomer.UsrCtrlEnabled = False
        'usrctrlCustomer.UsrCtrl_AcceptChanges()

        usrctrlSONO.UsrCtrlText = hidSONO.Value
        usrctrlSONO.UsrCtrlValue = hidSOID.Value
        usrctrlSONO.UsrCtrl_AcceptChanges()

        If Session("isSupervisor") = False Then
            usrctrlPreparedUser.UsrCtrlEnabled = False
            usrctrlPreparedUser.UsrCtrl_AcceptChanges()
        End If

        lblLastWONO.Text = strSearchList.fnLastVNO("tmWorkOrders")
        pnlLastWONO.Update()

        'usrctrlPreparedUser.UsrCtrlText = hidPreparedUser.Value
        'usrctrlPreparedUser.UsrCtrlValue = hidPreparedUserID.Value
        'usrctrlPreparedUser.UsrCtrl_AcceptChanges()
        'usrctrlApprovedUser.UsrCtrlText = hidApprovedUser.Value
        'usrctrlApprovedUser.UsrCtrlValue = hidApprovedUserID.Value

        Dim ReportFileNameMainMaster As String
        Dim xmlDoc As New XmlDocument()
        Dim speRootIdOther As String
        Dim specificRootName As String
        Dim xpathQuery As String
        Dim specificRootNode As XmlNode
        Dim sessionDtNameNode As XmlNode
        Dim sessionDelIdNameNode As XmlNode
        Dim xpathQueryother As String
        Dim specificRootNodeother As XmlNode
        Dim sessionDtNameNodeother As XmlNode
        Dim sessionDtDelNodeother As XmlNode

        If Not Page.IsPostBack Then
            Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
            guidString = guid.ToString()
            hidGID.Value = guidString
        End If

        'Loading XML
        ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
        xmlDoc.Load(ReportFileNameMainMaster)

        specificRootName = "GD_WorkOrder"
        speRootIdOther = "GD_WorkOrderPopup"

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
            pnlPartNumber.Style.Add("display", "none")
            usrctrlApprovedUser.UsrCtrlEnabled = False
            usrctrlApprovedUser.UsrCtrl_AcceptChanges()

            pnlShortClose.Style.Add("visibility", "hidden")
            pnlCancel.Style.Add("visibility", "hidden")

            sb_ModuleDet()

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyDeliveryDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDeliveryDate',ifFormat:'dd-M-y',button:'btnDelDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyApprovaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtApprovaldate',ifFormat:'dd-M-y',button:'btnAppDate',singleClick:false});</SCRIPT>")

            hidYear.Value = Session("FinYear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            txtDeliveryDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("WorkOrderFlag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("WorkOrderFlag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("id") <> Nothing And Request.QueryString("id") <> 0 And Session("WorkOrderFlag") <> Nothing) Then
                hidWorkOrderID.Value = Request.QueryString("id")
            Else
                hidWorkOrderID.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            hidGridFormat.Value = dbac.fnFormatGridVer1("GD_WorkOrder", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

            If (Session("WorkOrderFlag") <> Nothing And Request.QueryString("id") <> 0) Then
                Dim dbac As New DBAccess.DBAccess

                strparam = dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 0)

                ArSQL.Add("SP_10152_S_WorkOrder")
                ArParam.Add(strparam)
                ArTblNm.Add("dtWO")
            End If

            ArSQL.Add("SP_10149_S_Aoptions")
            ArParam.Add("")
            ArTblNm.Add("dtOptions")

            ArSQL.Add("SP_02209_S_PropertyGroup")
            'ArSQL.Add("USP_02209_S_PropertyGroup") 'from mzMfgJobTypes
            ArParam.Add("")
            ArTblNm.Add("Property")

            ArSQL.Add("USP_00057_S_UserRloe")
            strUserParam = dbac.fn_concat("EmpId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
            ArParam.Add(strUserParam)
            ArTblNm.Add("UserRole")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            hidOptWOVsItem.Value = OptionValue(ds.Tables("dtOptions"), 40002)
            hidOptWOVsSO.Value = OptionValue(ds.Tables("dtOptions"), 40004)
            hidOptWOVsCustomer.Value = OptionValue(ds.Tables("dtOptions"), 40005)
            hidOptWODelDate.Value = OptionValue(ds.Tables("dtOptions"), 40006)
            hidOptWOName.Value = OptionValue(ds.Tables("dtOptions"), 40007)
            hidOptWOApproval.Value = OptionValue(ds.Tables("dtOptions"), 40008)
            lblWONO.Text = hidOptWOName.Value
            hidOptWOVsManufact.Value = OptionValue(ds.Tables("dtOptions"), 40003)

            If hidOptWOVsManufact.Value = "WORK ORDER" Then
                cboAgainst.Items.Add(New ListItem("Sale Order", 2))
            End If

            If hidOptWODelDate.Value = "COMMON" Then
                lblDeliveryDate.Style.Add("visibility", "")
                txtDeliveryDate.Style.Add("visibility", "")
                divDelDate.Style.Add("visibility", "")
            Else
                lblDeliveryDate.Style.Add("visibility", "hidden")
                txtDeliveryDate.Style.Add("visibility", "hidden")
                divDelDate.Style.Add("visibility", "hidden")
            End If

            usrctrlPreparedUser.UsrCtrlValue = Session("empid")
            usrctrlPreparedUser.UsrCtrlText = Session("empName")
            usrctrlPreparedUser.UsrCtrl_AcceptChanges()

            If hidOptWOApproval.Value = "AUTO APPROVAL" Then
                Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyVisibleAppCtrl", "<SCRIPT type=text/javascript>VisibleAppCtrl(0);</SCRIPT>")
            Else
                Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyVisibleAppCtrl", "<SCRIPT type=text/javascript>VisibleAppCtrl(1);</SCRIPT>")
            End If

            hidEmpID.Value = Session("empid")
            hidEmpName.Value = Session("empName")
            hidUserRole.Value = ds.Tables("UserRole").Rows(0)("IsSupervisor")

            If Not ds Is Nothing Then
                sb_Rights()

                dbac.sb_SelectInAssign_SI(cboProperty, "Name", "Name", ds.Tables("Property"))

                If (Session("WorkOrderFlag") <> Nothing And Request.QueryString("id") <> 0) Then
                    If (ds.Tables("dtWO").Rows.Count > 0) Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        Dim dr As DataRow

                        dr = ds.Tables("dtWO").Rows(0)

                        If hidYear.Value = dr("Year") Then
                            If Not IsDBNull(dr("No")) Then
                                txtWONO.Text = dr("No")
                            End If
                        Else
                            If Not IsDBNull(dr("No")) Then
                                txtWONO.Text = dr("No") & "/" & dr("Year")
                            End If
                        End If

                        If Not IsDBNull(dr("Date")) Then
                            txtDate.Text = Format(dr("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(dr("Against")) Then
                            cboAgainst.SelectedValue = dr("Against")
                            cboAgainst.Enabled = False
                        End If

                        If Not IsDBNull(dr("DeliveryDate")) Then
                            txtDeliveryDate.Text = Format(dr("DeliveryDate"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(dr("PreparedExecutive")) Then
                            usrctrlPreparedUser.UsrCtrlText = dr("PreparedExecutive")
                        End If

                        If Not IsDBNull(dr("PreparedBy")) Then
                            usrctrlPreparedUser.UsrCtrlValue = dr("PreparedBy")
                        End If

                        usrctrlPreparedUser.UsrCtrl_AcceptChanges()

                        Dim bolApproved As Boolean = dr("IsApproved")
                        If bolApproved = True Then
                            chkIsApproved.Checked = True

                            If dr("LockApproval") = 1 Then
                                Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>EnableAppCtrls(2);</SCRIPT>")
                            Else
                                Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>EnableAppCtrls(1);</SCRIPT>")
                            End If

                            If Not IsDBNull(dr("ApprovedExecutive")) Then
                                usrctrlApprovedUser.UsrCtrlText = dr("ApprovedExecutive")
                            End If

                            If Not IsDBNull(dr("ApprovedBy")) Then
                                usrctrlApprovedUser.UsrCtrlValue = dr("ApprovedBy")
                            End If
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()

                            If Not IsDBNull(dr("ApprovedDate")) Then
                                txtApprovaldate.Text = Format(dr("ApprovedDate"), "dd-MMM-yyyy")
                            End If
                        Else
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>EnableAppCtrls(0);</SCRIPT>")
                            chkIsApproved.Checked = False
                        End If

                        If Not IsDBNull(dr("SaleOrderNo")) Then
                            usrctrlSONO.UsrCtrlText = dr("SaleOrderNo")
                        End If

                        If Not IsDBNull(dr("SaleOrderID")) Then
                            usrctrlSONO.UsrCtrlValue = dr("SaleOrderID")
                        End If

                        usrctrlSONO.UsrCtrl_AcceptChanges()

                        If Not IsDBNull(dr("Customer")) Then
                            usrctrlCustomer.UsrCtrlText = dr("Customer")
                        End If

                        If Not IsDBNull(dr("CustomerID")) Then
                            usrctrlCustomer.UsrCtrlValue = dr("CustomerID")
                        End If

                        usrctrlCustomer.UsrCtrl_AcceptChanges()

                        If Not IsDBNull(dr("Remarks")) Then
                            txtRemarks.Text = dr("Remarks")
                        End If

                        chkCancel.Checked = IIf(dr("Cancelled") = 1, True, False)
                        chkshortclose.Checked = IIf(dr("Completed") = 2, True, False)

                        If dr("Completed") = 0 And dr("Cancelled") = 0 Then
                            If dr("AllowShortClose") = 1 Then
                                pnlShortClose.Style.Add("visibility", "")
                            End If
                            If dr("AllowCancel") = 1 Then
                                pnlCancel.Style.Add("visibility", "")
                            End If
                            lblStatus.Text = "Open"
                        ElseIf dr("Completed") = 1 Then
                            lblStatus.Text = "Completed"
                        ElseIf dr("Completed") = 2 Then
                            pnlShortClose.Style.Add("visibility", "")
                            lblStatus.Text = "Short Closed"
                        ElseIf dr("Cancelled") = 1 Then
                            pnlCancel.Style.Add("visibility", "")
                            lblStatus.Text = "Cancelled"
                        End If
                    End If
                End If
            End If
        End If

        SetCtrlFocus()

        ControlVisibilityOnAgainst()
    End Sub

    Private Sub ControlVisibilityOnAgainst()
        Dim usrCustomer As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlCustomer, Usr_Ctrl_SearchListVer2)
        Dim txtCustomer As TextBox = CType(usrCustomer.FindControl("txtsearch"), TextBox)
        Dim lstCustomer As ListBox = CType(usrCustomer.FindControl("lstItems"), ListBox)

        Dim usrSONO As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlSONO, Usr_Ctrl_SearchListVer2)
        Dim txtSONO As TextBox = CType(usrSONO.FindControl("txtsearch"), TextBox)
        Dim lstSONO As ListBox = CType(usrSONO.FindControl("lstItems"), ListBox)

        If cboAgainst.SelectedItem.Value = 2 Then
            If hidOptWOVsCustomer.Value = "ONE" Then
                txtCustomer.Style.Add("visibility", "")
                lstCustomer.Style.Add("visibility", "")
                lblCustomer.Style.Add("visibility", "")
            Else
                txtCustomer.Style.Add("visibility", "hidden")
                lstCustomer.Style.Add("visibility", "hidden")
                lblCustomer.Style.Add("visibility", "hidden")
            End If

            'If hidOptWOVsSO.Value = "ONE" Then
            txtSONO.Style.Add("visibility", "")
            lstSONO.Style.Add("visibility", "")
            'Else
            '    txtSONO.Style.Add("visibility", "hidden")
            '    lstSONO.Style.Add("visibility", "hidden")
            'End If
            'lblSONO.Style.Add("visibility", "hidden")
        Else
            txtCustomer.Style.Add("visibility", "hidden")
            lstCustomer.Style.Add("visibility", "hidden")
            lblCustomer.Style.Add("visibility", "hidden")
            txtSONO.Style.Add("visibility", "hidden")
            lstSONO.Style.Add("visibility", "hidden")
            'lblSONO.Style.Add("visibility", "hidden")
        End If
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.WorkOrder
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Private Sub sb_Rights()

        Try
            Dim bolDateOverRide As Boolean = False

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

            If arRights(8) = "Y" Then
                chkIsApproved.Enabled = True
            Else
                chkIsApproved.Enabled = False
            End If

            hidQtyOverRide.Value = "0"

            If (Session("isSupervisor") = True) Then
                hidQtyOverRide.Value = "1"
                bolDateOverRide = True
            End If

            If ds.Tables("ModulesUserRights1").Rows.Count > 0 Then
                If ds.Tables("ModulesUserRights1").Rows(0)("OVERRIDE_QUANTITY") = 1 Then
                    hidQtyOverRide.Value = "1"
                End If

                If ds.Tables("ModulesUserRights1").Rows(0)("OVERRIDE_DATE") = 1 Then
                    bolDateOverRide = True
                End If
            End If

            If ds.Tables("ModulesUserRights2").Rows.Count > 0 Then
                If ds.Tables("ModulesUserRights2").Rows(0)("OVERRIDE_QUANTITY") = 1 Then
                    hidQtyOverRide.Value = "1"
                End If

                If ds.Tables("ModulesUserRights2").Rows(0)("OVERRIDE_DATE") = 1 Then
                    bolDateOverRide = True
                End If
            End If

            If bolDateOverRide Then
                divdt.Style.Add("Visibility", "")
            Else
                divdt.Style.Add("Visibility", "hidden")
            End If

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hidSONOSel_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSONOSel.ValueChanged
        Dim ds As DataSet
        Dim dtWO As New DataTable
        Dim strParam As String
        Dim intLoop As Integer
        Dim dr1() As DataRow
        Dim dr As DataRow

        If usrctrlSONO.UsrCtrlValue <> "" Then
            strParam = dbac.fn_concat("SaleOrderID", EnumDbtype.DbTypeBigInt, usrctrlSONO.UsrCtrlValue, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10143_S_SOItemsDet", strParam, "ItemDet")
            dtWO = Session("SessWO" & "_" & hidGID.Value)

            'Session("SessWO") = ds.Tables("ItemDet")
            'if hidOptWOVsSO.Value 

            If ds Is Nothing Then Exit Sub

            If Not ds.Tables("ItemDet") Is Nothing Then


                If hidOptWOVsSO.Value = "ONE" Then
                    dtWO.Rows.Clear()
                Else
                    For intLoop = dtWO.Rows.Count - 1 To 0 Step -1
                        If dtWO.Rows(intLoop)("ICURRENT_AMD") & "" = "X" Then
                            dtWO.Rows(intLoop).Delete()
                        End If
                    Next intLoop

                    For intLoop = ds.Tables("ItemDet").Rows.Count - 1 To 0 Step -1
                        dr1 = dtWO.Select("SODetailId=" & ds.Tables("ItemDet").Rows(intLoop)("SODetailId"))
                        If dr1.Length > 0 Then
                            ds.Tables("ItemDet").Rows(intLoop).Delete()
                        End If
                    Next
                End If

                ds.Tables("ItemDet").AcceptChanges()

                With ds.Tables("ItemDet")
                    For intLoop = 0 To .Rows.Count - 1
                        dr = dtWO.NewRow()
                        dr("SNO") = 0
                        dr("SONO") = .Rows(intLoop)("SONO")
                        dr("SOID") = .Rows(intLoop)("SOID")
                        dr("PartNumber") = .Rows(intLoop)("PartNumber")
                        dr("Item") = .Rows(intLoop)("Item")
                        dr("ItemID") = .Rows(intLoop)("ItemID")
                        dr("BaseItemID") = .Rows(intLoop)("BaseItemID")
                        dr("CustomerID") = .Rows(intLoop)("CustomerID")
                        dr("SODetailId") = .Rows(intLoop)("SODetailId")
                        dr("WODetailId") = .Rows(intLoop)("WODetailId")
                        dr("UOM") = .Rows(intLoop)("UOM")
                        dr("UOMId") = .Rows(intLoop)("UOMId")
                        dr("Qty") = .Rows(intLoop)("Qty")
                        dr("DeliveryDate") = .Rows(intLoop)("DeliveryDate")
                        dr("AllowDeletion") = .Rows(intLoop)("AllowDeletion")
                        dr("UOMScale") = .Rows(intLoop)("UOMScale")
                        dr("BaseUOM") = .Rows(intLoop)("BaseUOM")
                        dr("BaseUOMID") = .Rows(intLoop)("BaseUOMID")
                        dr("SPGravity") = .Rows(intLoop)("SPGravity")
                        dr("TransQty") = .Rows(intLoop)("TransQty")
                        dr("PackingValue") = .Rows(intLoop)("PackingValue")
                        dtWO.Rows.Add(dr)
                        dtWO.AcceptChanges()
                    Next intLoop
                End With
            End If

            Session("SessWO" & "_" & hidGID.Value) = dtWO
        Else
            Dim dt As DataTable
            dt = Session("SessWO" & "_" & hidGID.Value)
            dt.Rows.Clear()
            dt = Session("SessWO" & "_" & hidGID.Value)
            Session("SessWO" & "_" & hidGID.Value) = dt
        End If

        grdWOItems.gridFill()
    End Sub

    Protected Sub hidAgainstChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidAgainstChange.ValueChanged
        Dim dt As DataTable
        dt = Session("SessWO" & "_" & hidGID.Value)

        dt.Rows.Clear()
        dt = Session("SessWO" & "_" & hidGID.Value)
        Session("SessWO" & "_" & hidGID.Value) = dt
        grdWOItems.gridFill()
    End Sub

    Protected Sub hidSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSessClear.ValueChanged
        Try

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"

            

            HttpContext.Current.Session("SessWOID" & "_" & hidGID.Value) = Nothing
            HttpContext.Current.Session("WorkOrderFlag") = Nothing

            If Not (Session("SessWO" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessWO" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessWO" & "_" & hidGID.Value) = dt
            End If
            Me.grdWOItems.gridFill()
            Me.grdWOItems.sb_ctrlEnable()

            UpdatePanelCtrl.Update()

            SetCtrlFocus()
            If Session("isSupervisor") = False Then
                usrctrlPreparedUser.UsrCtrlEnabled = False
                usrctrlPreparedUser.UsrCtrl_AcceptChanges()
            End If
        Catch ex As Exception
        End Try
    End Sub


    Sub sb_PopupGrid()
        Dim intIndex As Integer
        Dim dt As New DataTable
        dt = CType(HttpContext.Current.Session("SessWO" & "_" & hidGID.Value), DataTable)
        Dim drMain() As DataRow
        drMain = dt.Select("ItemID >" & "0")
        Dim dtPOP As New DataTable
        dtPOP = CType(HttpContext.Current.Session("SessWOPoPuP" & "_" & hidGID.Value), DataTable)
        Try
            If drMain.Length >= 1 Then
                If Not dtPOP Is Nothing Then
                    For intIndex = 0 To dtPOP.Rows.Count - 1
                        Dim dr As DataRow = dt.NewRow()
                        dr("SONo") = 0
                        dr("SOID") = 0
                        dr("PartNumber") = dtPOP.Rows(intIndex)("PartNumber")
                        dr("Item") = dtPOP.Rows(intIndex)("Item")
                        dr("Spec") = dtPOP.Rows(intIndex)("Spec")
                        dr("ItemId") = dtPOP.Rows(intIndex)("ItemId")
                        dr("BaseItemID") = dtPOP.Rows(intIndex)("ItemId")
                        dr("CustomerID") = 0
                        dr("SODetailId") = 0
                        dr("WODetailId") = 0
                        dr("UOM") = dtPOP.Rows(intIndex)("UOM")
                        dr("UOMId") = dtPOP.Rows(intIndex)("UOMId")
                        dr("Qty") = dtPOP.Rows(intIndex)("Qty")
                        dr("DeliveryDate") = 0
                        dr("AllowDeletion") = "0"
                        dr("UOMScale") = dtPOP.Rows(intIndex)("UOMScale")
                        dr("BaseUOM") = dtPOP.Rows(intIndex)("UOM")
                        dr("BaseUOMId") = dtPOP.Rows(intIndex)("UOMId")
                        dr("SPGravity") = 0
                        dr("TransQty") = dtPOP.Rows(intIndex)("Qty")
                        dr("PackingValue") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)

                    Next
                    dt.AcceptChanges()
                    HttpContext.Current.Session("SessWO" & "_" & hidGID.Value) = dt
                End If
            Else
                If dtPOP.Rows.Count >= 1 Then
                    'HttpContext.Current.Session("SessWO") = HttpContext.Current.Session("SessSOPoP")
                    dt.Clear()
                    For intIndex = 0 To dtPOP.Rows.Count - 1
                        Dim dr As DataRow = dt.NewRow()
                        dr("SONo") = 0
                        dr("SOID") = 0
                        dr("PartNumber") = dtPOP.Rows(intIndex)("PartNumber")
                        dr("Item") = dtPOP.Rows(intIndex)("Item")
                        dr("Spec") = dtPOP.Rows(intIndex)("Spec")
                        dr("ItemId") = dtPOP.Rows(intIndex)("ItemId")
                        dr("BaseItemID") = dtPOP.Rows(intIndex)("ItemId")
                        dr("CustomerID") = 0
                        dr("SODetailId") = 0
                        dr("WODetailId") = 0
                        dr("UOM") = dtPOP.Rows(intIndex)("UOM")
                        dr("UOMId") = dtPOP.Rows(intIndex)("UOMId")
                        dr("Qty") = dtPOP.Rows(intIndex)("Qty")
                        dr("DeliveryDate") = 0
                        dr("AllowDeletion") = "0"
                        dr("UOMScale") = dtPOP.Rows(intIndex)("UOMScale")
                        dr("BaseUOM") = dtPOP.Rows(intIndex)("UOM")
                        dr("BaseUOMId") = dtPOP.Rows(intIndex)("UOMId")
                        dr("SPGravity") = 0
                        dr("TransQty") = dtPOP.Rows(intIndex)("Qty")
                        dr("PackingValue") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)

                    Next
                    dt.AcceptChanges()
                    HttpContext.Current.Session("SessWO" & "_" & hidGID.Value) = dt
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_PoploadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFillPoP.ValueChanged
        Try
            sb_PopupGrid()
            Me.grdWOItems.gridFill()
            If Not HttpContext.Current.Session("SessWOPoPuP" & "_" & hidGID.Value) Is Nothing Then
                Dim dt As New DataTable
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("SessWOPoPuP" & "_" & hidGID.Value) = dt
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


    Private Sub SetCtrlFocus()
        Dim SCMR As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
        SCMR.SetFocus(cboAgainst)
    End Sub

    Private Function OptionValue(ByVal dt As DataTable, ByVal intKey As Integer) As String
        Dim dr() As DataRow
        Dim str As String = ""

        dr = dt.Select("[Key]=" & intKey)
        If dr.Length > 0 Then
            str = UCase(dr(0)("Value"))
        End If

        Return str
    End Function
End Class