Imports System.Data
Imports DBAccess.DBAccess
Imports System.Data.SqlClient
Imports System.Xml
Imports System.IO

Partial Class Maintenance_TN_JobCard
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim dtInvRMGrid As New DataTable
    Dim dtInvJobStage As New DataTable
    Dim dtRMSummaryGrid As New DataTable
    Dim dsPackingPlan As New DataSet
    Dim dtCopyStage As New DataTable
    Dim blnIsFinishedGoodsReceipt As Boolean = False
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strParam As String = ""
        Dim intLoop, intInnerLoop As Integer

        Try
            'Response.Buffer = True
            'Response.ExpiresAbsolute = Now()
            'Response.Expires = -1
            'Response.CacheControl = "no-cache"

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If


            pnlCustomerLbl.Style.Add("display", "none")
            pnlCustomer.Style.Add("display", "none")
            'pnlRefNo.Style.Add("display", "none")
            cboProperty.Style.Add("display", "none")
            lblPropertyGroup.Style.Add("display", "none")

            Session("SalesIndex") = 13
            Session("MasterIndex") = 7
            Session("StockIndex") = 16

            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            usrctrlRefNo.UsrCtrlText = hidRefNo.Value
            usrctrlRefNo.UsrCtrlValue = hidRefID.Value
            usrctrlRefNo.UsrCtrl_AcceptChanges()

            usrctrlCustomer.UsrCtrlText = hidCustomer.Value
            usrctrlCustomer.UsrCtrlValue = hidCustomer.Value
            usrctrlCustomer.UsrCtrl_AcceptChanges()

            Me.ClientScript.RegisterStartupScript(Me.GetType, "JobDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "AppDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtApprovaldate',ifFormat:'dd-M-y',button:'btnAppDate',singleClick:false});</SCRIPT>")

            Session("sessionquery") = " tmJ.BranchID = " & Session("BranchID") & " AND tmJ.Year = " & Session("Finyear")

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootId As String
            Dim speRootIdOther As String
            Dim specificRootName As String
            Dim specificLbr As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
            Dim xpathQueryother As String
            Dim specificRootNodeother As XmlNode
            Dim sessionDtNameNodeother As XmlNode
            Dim sessionDtDelNodeother As XmlNode

            Dim xpathQuerylabr As String
            Dim sessionDtNameNodelbr As XmlNode
            Dim sessionDtDelNodelbr As XmlNode

            If Not Page.IsPostBack Then
                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString
            End If

            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            specificRootName = "GD_JobCard_ItemsGrid"
            speRootIdOther = "GD_JobCardStagePlan"
            specificLbr = "GD_JobCard_RMGrid"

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

            ' Construct the XPath query to select the specific root node for LabourCharges
            xpathQuerylabr = String.Format("//{0}", specificLbr)
            specificRootNodeother = xmlDoc.SelectSingleNode(xpathQuerylabr)
            ' Select the nodes to be updated
            sessionDtNameNodelbr = specificRootNodeother.SelectSingleNode("properties/SessionDtName")
            sessionDtDelNodelbr = specificRootNodeother.SelectSingleNode("properties/SessionDelIdName")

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

            If sessionDtNameNodelbr IsNot Nothing Then
                sessionDtNameNodelbr.InnerText &= "_" & hidGID.Value
            End If

            If sessionDtDelNodelbr IsNot Nothing Then
                sessionDtDelNodelbr.InnerText &= "_" & hidGID.Value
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
                txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
                hidpyear.Value = Session("FinYear")

                panelVNO.Style.Add("Display", "none")
                sbGetJobCardOptions()
                sbLoadDropdown()
                sbAddRMGridColumns()
                ControlVisibilityOnAgainst()
                'Govind
                'sbSnoSummary()

                pnlInvGrids.Style.Add("display", "none")

                Me.ClientScript.RegisterStartupScript(Me.GetType, "fnload", "<script language='javascript'>fnload(1);</script>")

                hidItemGridFormat.Value = dbac.fnFormatGridVer1("GD_JobCard_ItemsGrid", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidRMGridFormat.Value = dbac.fnFormatGridVer1("GD_JobCard_RMGrid", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

                If (Not Request.QueryString("id") Is Nothing) Then
                    hidid.Value = Request.QueryString("id").ToString()
                    Me.TAB.Visible = True
                    ' Me.TAB.FindControl("img1").Visible = False
                Else
                    hidid.Value = 0
                    Me.TAB.Visible = False
                End If

                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                If (hidid.Value <> "0" And Session("MfgJobCardflag") <> Nothing) Then
                    hidmode.Value = Session("MfgJobCardflag")
                Else
                    hidmode.Value = "0"
                End If

                If (hidid.Value <> "0") Then
                    strParam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                    ArSQL.Add("SP_02249_S_Job")
                    ArTblNm.Add("Jobs")
                    ArParam.Add(strParam)
                End If

                If UCase(hidJobcardJobType.Value) = "NOT REQUIRED" Then
                    strParam = dbac.fn_concat("JobType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 0)
                    ArSQL.Add("SP_02263_S_LastMfgJobNo")
                    ArTblNm.Add("LastVNo")
                    ArParam.Add(strParam)
                End If

                hidLoginID.Value = Session("empid")
                hidLoginName.Value = Session("empname")

                usrctrlPreparedUser.UsrCtrlText = Session("empname")
                usrctrlPreparedUser.UsrCtrlValue = Session("empid")
                If (Session("isSupervisor") = False) Then usrctrlPreparedUser.UsrCtrlEnabled = False
                usrctrlPreparedUser.UsrCtrl_AcceptChanges()
                hidIsSupervisor.Value = Session("isSupervisor")
                uplApprovedUser.Update()

                sb_ModuleDet()

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                If (ArSQL.Count > 0) Then
                    ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                End If

                If Not ds Is Nothing Then
                    sb_Rights()

                    If UCase(hidJobcardJobType.Value) = "NOT REQUIRED" Then
                        If ds.Tables("LastVNo").Rows.Count > 0 Then
                            lblLastJobCardNO.Text = fnIIsDBNull(ds.Tables("LastVNo").Rows(0)("LastVNo"), 0)
                        End If
                    End If

                    If (hidid.Value <> "0" And Session("MfgJobCardflag") <> Nothing) Then

                        If Not ds Is Nothing Then
                            With ds.Tables("Jobs")
                                If .Rows.Count > 0 Then
                                    Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                                    If hidJobcardJobType.Value.ToUpper = "REQUIRED" Then
                                        cboJobType.SelectedValue = fnIIsDBNull(.Rows(0)("JobTypeID"), -1)
                                        cboJobType.Enabled = False
                                    End If
                                    txtJCNO.Text = fnIIsDBNull(.Rows(0)("No"))
                                    txtDate.Text = fnIIsDBNull(.Rows(0)("Date"))
                                    cboAgainst.SelectedValue = fnIIsDBNull(.Rows(0)("Against"))
                                    cboAgainst.Enabled = False
                                    txtReference.Text = fnIIsDBNull(.Rows(0)("Reference"))
                                    If cboAgainst.SelectedItem.Value <> 1 Then
                                        ControlVisibilityOnAgainst()

                                        ' ''usrctrlRefNo.UsrCtrlEnabled = False
                                        ' ''usrctrlRefNo.UsrCtrl_AcceptChanges()

                                        If Not IsDBNull(ds.Tables("Jobs").Rows(0)("JobStatus")) Then
                                            Dim bolUpdate As Boolean
                                            If CInt(ds.Tables("Jobs").Rows(0)("JobStatus")) = 0 Then
                                                bolUpdate = False
                                            Else
                                                bolUpdate = True
                                            End If
                                            If bolUpdate = True Then
                                                Dim btnUpdate As HtmlInputButton
                                                btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                                btnUpdate.Disabled = True
                                            End If
                                        End If

                                        If hidJobcardVsCustomer.Value.ToUpper = "ONE" Then
                                            For intLoop = 0 To ds.Tables("Jobs1").Rows.Count - 1
                                                If fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("CustomerName")) <> "" Then
                                                    usrctrlCustomer.UsrCtrlValue = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("CustomerID"))
                                                    usrctrlCustomer.UsrCtrlText = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("CustomerName"))
                                                    usrctrlCustomer.UsrCtrlEnabled = False
                                                    usrctrlCustomer.UsrCtrl_AcceptChanges()

                                                    hidCustomer.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("CustomerName"))
                                                    hidCustomerID.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("CustomerID"))
                                                    Exit For
                                                End If
                                            Next intLoop
                                        End If

                                        If cboAgainst.SelectedItem.Value = 2 And hidJobcardVsSalesOrder.Value.ToUpper = "ONE" Then
                                            For intLoop = 0 To ds.Tables("Jobs1").Rows.Count - 1
                                                If fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo")) <> "" Then
                                                    usrctrlRefNo.UsrCtrlValue = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefID"))
                                                    usrctrlRefNo.UsrCtrlText = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo"))

                                                    hidRefNo.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo"))
                                                    hidRefID.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefID"))
                                                    Exit For
                                                End If
                                            Next intLoop
                                        ElseIf cboAgainst.SelectedItem.Value = 3 And hidJobcardVsWorkOrder.Value.ToUpper = "ONE" Then
                                            For intLoop = 0 To ds.Tables("Jobs1").Rows.Count - 1
                                                If fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo")) <> "" Then
                                                    usrctrlRefNo.UsrCtrlValue = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefID"))
                                                    usrctrlRefNo.UsrCtrlText = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo"))

                                                    hidRefNo.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo"))
                                                    hidRefID.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefID"))
                                                    Exit For
                                                End If
                                            Next intLoop
                                        ElseIf cboAgainst.SelectedItem.Value = 4 And hidJobcardVsJob.Value.ToUpper = "ONE" Then
                                            For intLoop = 0 To ds.Tables("Jobs1").Rows.Count - 1
                                                If fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo")) <> "" Then
                                                    usrctrlRefNo.UsrCtrlValue = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefID"))
                                                    usrctrlRefNo.UsrCtrlText = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo"))

                                                    hidRefNo.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo"))
                                                    hidRefID.Value = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefID"))
                                                    Exit For
                                                End If
                                            Next intLoop
                                        End If

                                    End If

                                    usrctrlPreparedUser.UsrCtrlText = fnIIsDBNull(.Rows(0)("PreparedByName"))
                                    usrctrlPreparedUser.UsrCtrlValue = fnIIsDBNull(.Rows(0)("PreparedBy"))

                                    ''If UCase(hidJobcardApproval.Value) = "MANUAL APPROVAL" Then
                                    '''''If (fnIIsDBNull(ds.Tables("Jobs").Rows(0)("RefJobID")) <> 0 Or fnIIsDBNull(ds.Tables("Jobs").Rows(0)("RefPrnIssJobID")) <> 0) Then
                                    If fnIIsDBNull(ds.Tables("Jobs").Rows(0)("RefJobID")) <> 0 Then
                                        blnIsFinishedGoodsReceipt = True
                                    End If


                                    If (fnIIsDBNull(ds.Tables("Jobs").Rows(0)("RefJobID")) <> 0 Or fnIIsDBNull(ds.Tables("Jobs").Rows(0)("RefPrnIssJobID")) <> 0 Or fnIIsDBNull(ds.Tables("Jobs").Rows(0)("RefMasJobID")) <> 0 Or fnIIsDBNull(ds.Tables("Jobs").Rows(0)("RefPrdnEntJobID")) <> 0) Then

                                        pnlApproval.Style.Add("display", "table-cell")
                                        divApp.Style.Add("display", "none")
                                        chkIsApproved.Checked = fnIIsDBNull(.Rows(0)("IsApproved"), False)
                                        txtApprovaldate.Text = fnIIsDBNull(.Rows(0)("ApprovedDate"))
                                        usrctrlApprovedUser.UsrCtrlText = fnIIsDBNull(.Rows(0)("ApprovedByName"))
                                        usrctrlApprovedUser.UsrCtrlValue = fnIIsDBNull(.Rows(0)("ApprovedBy"))
                                        If chkIsApproved.Checked = True Then
                                            chkIsApproved.Enabled = False
                                            usrctrlPreparedUser.UsrCtrlEnabled = False
                                            usrctrlPreparedUser.UsrCtrl_AcceptChanges()
                                            usrctrlApprovedUser.UsrCtrlEnabled = False
                                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                                        Else
                                            chkIsApproved.Enabled = True
                                        End If
                                    End If

                                    If UCase(hidJobcardApproval.Value) = "MANUAL" Then
                                        Dim bolApproved As Boolean = fnIIsDBNull(.Rows(0)("IsApproved"), False)
                                        pnlApproval.Style.Add("display", "table-cell")
                                        'divApp.Style.Add("display", "table-cell")
                                        chkIsApproved.Checked = fnIIsDBNull(.Rows(0)("IsApproved"), False)
                                        txtApprovaldate.Text = fnIIsDBNull(.Rows(0)("ApprovedDate"))
                                        usrctrlApprovedUser.UsrCtrlText = fnIIsDBNull(.Rows(0)("ApprovedByName"))
                                        usrctrlApprovedUser.UsrCtrlValue = fnIIsDBNull(.Rows(0)("ApprovedBy"))
                                        If bolApproved = True Then
                                            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>ResetAppCtrls(1);</SCRIPT>")
                                        Else
                                            Me.ClientScript.RegisterStartupScript(Me.GetType, "KeyEnableAppCtrl", "<SCRIPT type=text/javascript>ResetAppCtrls(0);</SCRIPT>")
                                        End If
                                    Else
                                        pnlApproval.Style.Add("display", "none")
                                    End If

                                    uplAppChk.Update()

                                    For intLoop = 0 To ds.Tables("Jobs1").Rows.Count - 1

                                        Dim strTableName As String = ""
                                        If cboAgainst.SelectedItem.Value <> 1 Then
                                            cboBaseItems.Items.Add(New ListItem(fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("PartNumber")) & "/" & fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo")), fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("ItemID")) & "^" & fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefDetailID"))))
                                            cklCopyItems.Items.Add(New ListItem(fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("PartNumber")) & "/" & fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefNo")), fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("ItemID")) & "^" & fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefDetailID"))))
                                            strTableName = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("ItemID")) & "^" & fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefDetailID"))
                                        Else
                                            cboBaseItems.Items.Add(New ListItem(fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("PartNumber")), fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("ItemID"))))
                                            cklCopyItems.Items.Add(New ListItem(fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("PartNumber")), fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("ItemID"))))
                                            strTableName = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("ItemID"))
                                        End If
                                        'JobItem more than one select anyone Umai 02-Jul-2015
                                        'cboBaseItems.SelectedIndex = 1
                                        If (cboBaseItems.Items.Count > 2) Then
                                            cboBaseItems.SelectedIndex = -1
                                        Else
                                            cboBaseItems.SelectedIndex = 1
                                        End If

                                        Dim lngBaseItemID As Long = fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("ItemID"))

                                        'Fill Item Stock
                                        If hidJobcardVsItems.Value.ToUpper = "ONE" Then
                                            Dim dsItemStock As DataSet
                                            Dim strStockParam As String = ""
                                            strStockParam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, lngBaseItemID, 1)
                                            strStockParam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                                            strStockParam &= dbac.fn_concat("Year", EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                                            strStockParam &= dbac.fn_concat("Date", EnumDbtype.DbTypeDBDate, txtDate.Text, 0)
                                            dsItemStock = dbac.fn_sp_DataSetTblNm("SP_02264_S_GetItemStockForJobCard", strStockParam, "ItemStock")

                                            If Not dsItemStock Is Nothing Then
                                                If dsItemStock.Tables.Count > 0 Then
                                                    grdItemStock.DataSource = dsItemStock.Tables(0)
                                                    grdItemStock.DataBind()
                                                    pnlItemStock.Update()
                                                End If
                                            End If

                                        End If

                                        'Fill Packing Plan
                                        dsPackingPlan = CType(Session("DS_PackingPlan" & "_" & hidGID.Value), DataSet)
                                        If Not dsPackingPlan Is Nothing Then
                                            If dsPackingPlan.Tables.Contains(strTableName) Then dsPackingPlan.Tables.Remove(strTableName)

                                            Dim dsPackings As DataSet
                                            strParam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeBigInt, lngBaseItemID, 0)
                                            dsPackings = dbac.fn_sp_DataSetTblNm("SP_02238_S_Packings", strParam, "Packings")
                                            If Not dsPackings Is Nothing Then
                                                Dim dtPackingPlan As New DataTable
                                                dtPackingPlan.TableName = strTableName
                                                dtPackingPlan.Columns.Add("ProductCode")
                                                dtPackingPlan.Columns.Add("Item")

                                                Dim drPackingPlan() As DataRow
                                                If cboAgainst.SelectedItem.Value <> 1 Then
                                                    drPackingPlan = ds.Tables("Jobs4").Select("BaseItemID = " & lngBaseItemID & " AND RefDetailID = " & fnIIsDBNull(ds.Tables("Jobs1").Rows(intLoop)("RefDetailID")))
                                                Else
                                                    drPackingPlan = ds.Tables("Jobs4").Select("BaseItemID = " & lngBaseItemID)
                                                End If

                                                For intInnerLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
                                                    dtPackingPlan.Columns.Add(CStr(dsPackings.Tables("Packings").Rows(intInnerLoop)("Packing"))).Caption = dsPackings.Tables("Packings").Rows(intInnerLoop)("PackingHeader")
                                                Next
                                                dtPackingPlan.AcceptChanges()

                                                Dim drPRow As DataRow
                                                drPRow = dtPackingPlan.NewRow
                                                drPRow("ProductCode") = ds.Tables("Jobs1").Rows(intLoop)("PartNumber")
                                                drPRow("Item") = ds.Tables("Jobs1").Rows(intLoop)("Item")
                                                For intInnerLoop = 0 To drPackingPlan.Length - 1
                                                    Dim drPackings() As DataRow = dsPackings.Tables("Packings").Select("PackingItemID = " & drPackingPlan(intInnerLoop)("ItemID"))
                                                    If drPackings.Length > 0 Then
                                                        drPRow(CStr(drPackings(0)("Packing"))) = drPackingPlan(intInnerLoop)("Trans_Quantity")
                                                    End If
                                                Next
                                                dtPackingPlan.Rows.Add(drPRow)

                                                drPRow = dtPackingPlan.NewRow
                                                For intInnerLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
                                                    drPRow(CStr(dsPackings.Tables("Packings").Rows(intInnerLoop)("Packing"))) = CStr(dsPackings.Tables("Packings").Rows(intInnerLoop)("PackingItemID"))
                                                Next
                                                dtPackingPlan.Rows.Add(drPRow)
                                                dtPackingPlan.AcceptChanges()

                                                dsPackingPlan.Tables.Add(dtPackingPlan)
                                                dsPackingPlan.AcceptChanges()
                                            End If
                                        End If
                                        Session("DS_PackingPlan" & "_" & hidGID.Value) = dsPackingPlan
                                    Next intLoop

                                    'Fill Invisible Raw Material Grid.
                                    dtInvRMGrid = CType(Session("DT_RMGrid" & "_" & hidGID.Value), DataTable)
                                    Dim lngJobItemID As Long = 0
                                    Dim lngRefDetailID As Long = 0
                                    Dim intOrdNo As Integer = 0
                                    For intLoop = 0 To ds.Tables("Jobs2").Rows.Count - 1
                                        If lngJobItemID <> CLng(ds.Tables("Jobs2").Rows(intLoop)("BaseItemID")) And lngRefDetailID <> CLng(ds.Tables("Jobs2").Rows(intLoop)("RefDetailID")) Then
                                            intOrdNo = 1
                                            lngJobItemID = CLng(ds.Tables("Jobs2").Rows(intLoop)("BaseItemID"))
                                            lngRefDetailID = CLng(ds.Tables("Jobs2").Rows(intLoop)("RefDetailID"))
                                        End If
                                        ds.Tables("Jobs2").Rows(intLoop)("OrdNo") = intOrdNo
                                        dtInvRMGrid.ImportRow(ds.Tables("Jobs2").Rows(intLoop))
                                        intOrdNo = intOrdNo + 1
                                    Next intLoop
                                    dtInvRMGrid.AcceptChanges()
                                    grdInvRMGrid.DataSource = dtInvRMGrid
                                    grdInvRMGrid.DataBind()
                                    Session("DT_RMGrid" & "_" & hidGID.Value) = dtInvRMGrid


                                    'Fill Invisible Stage Grid.
                                    dtInvJobStage = CType(Session("DT_JobStageGrid" & "_" & hidGID.Value), DataTable)
                                    For intLoop = 0 To ds.Tables("Jobs3").Rows.Count - 1
                                        dtInvJobStage.ImportRow(ds.Tables("Jobs3").Rows(intLoop))
                                    Next intLoop
                                    dtInvJobStage.AcceptChanges()
                                    grdInvJobStage.DataSource = dtInvJobStage
                                    grdInvJobStage.DataBind()
                                    Session("DT_JobStageGrid" & "_" & hidGID.Value) = dtInvJobStage


                                    'Fill Raw Material Summary
                                    dtRMSummaryGrid = CType(Session("DT_RMSummaryGrid" & "_" & hidGID.Value), DataTable)
                                    For intLoop = 0 To ds.Tables("Jobs5").Rows.Count - 1
                                        dtRMSummaryGrid.ImportRow(ds.Tables("Jobs5").Rows(intLoop))
                                    Next intLoop
                                    dtRMSummaryGrid.AcceptChanges()
                                    grdRMSummaryGrid.DataSource = dtRMSummaryGrid
                                    grdRMSummaryGrid.DataBind()
                                    Session("DT_RMSummaryGrid" & "_" & hidGID.Value) = dtRMSummaryGrid
                                    'chkIsAppSubJob_CheckedChanged(chkIsAppSubJob, CheckBox)
                                End If

                                'If cboBaseItems.Items.Count = 2 Then
                                '    cboBaseItems.SelectedIndex = 1
                                '    'hidFillRMGrid_ValueChanged(sender, e)
                                'End If

                                If fnIIsDBNull(.Rows(0)("AllowUpdation"), 1) = 0 Then
                                    Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    btnUpdate.Disabled = True

                                    cboBaseItems.Enabled = False

                                    'If cboBaseItems.Items.Count = 2 Then
                                    '    grdPackingPlan.Enabled = False
                                    'End If

                                    usrctrlPreparedUser.UsrCtrlEnabled = False
                                    usrctrlPreparedUser.UsrCtrl_AcceptChanges()
                                End If

                                If fnIIsDBNull(.Rows(0)("AllowDeletion"), 1) = 0 Then
                                    Dim btnDelete As HtmlInputButton = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnDelete.Disabled = True
                                    usrctrlRefNo.UsrCtrlEnabled = False
                                    usrctrlRefNo.UsrCtrl_AcceptChanges()
                                    pnlCopyItems.Style.Add("display", "none")

                                End If

                                If UCase(hidJobcardApproval.Value) = "MANUAL" And chkIsApproved.Checked = True And hidApproval.Value = "0" Then
                                    Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    btnUpdate.Disabled = True
                                End If

                            End With
                        End If
                    End If
                    ' ''sb_Rights()

                End If
                sb_FocusCbo("cboJobType")
            End If
            'uplbtnItems.Update()

            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "table-cell")

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub sbLoadDropdown()
        Dim dsMasters As DataSet
        Dim alSQL As New ArrayList
        Dim alData As New ArrayList
        Dim alTblName As New ArrayList
        Try
            alSQL.Add("SP_02239_S_JobTypes")
            alData.Add("")
            alTblName.Add("JobTypes")

            'alSQL.Add("SP_02209_S_PropertyGroup")
            'alData.Add("")
            'alTblName.Add("Property")

            dsMasters = dbac.fn_sp_DataSetTblNm(alSQL, alData, alTblName)

            If Not dsMasters Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboJobType, "Name", "JobTypeID", dsMasters.Tables("JobTypes"))
                'dbac.sb_SelectInAssign_SI(cboProperty, "propertygroup", "propertygroup", dsMasters.Tables("Property"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hidFillPropertyGroup_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillPropertyGroup.ValueChanged
        Dim dsMasters As DataSet
        Dim alSQL As New ArrayList
        Dim alData As New ArrayList
        Dim alTblName As New ArrayList
        Try
            If cboJobType.SelectedItem.Value <> -1 Then
                alSQL.Add("SP_02266_S_PropertyGroup")
                alData.Add(dbac.fn_concat("JobTypeID", EnumDbtype.DbTypeBigInt, cboJobType.SelectedItem.Value, 0))
                alTblName.Add("Property")

                dsMasters = dbac.fn_sp_DataSetTblNm(alSQL, alData, alTblName)

                If Not dsMasters Is Nothing Then
                    dbac.sb_SelectInAssign_SI(cboProperty, "propertygroup", "propertygroup", dsMasters.Tables("Property"))
                End If

            Else
                cboProperty.Items.Clear()
                cboProperty.Items.Add(New ListItem("Select", "-1"))
            End If
            udpPropertyGroup.Update()

            sbClearDataTables()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub sbGetJobCardOptions()
        Dim alParam As New ArrayList
        Dim alSQL As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsJCOptions As DataSet
        Try
            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckWOAgainstManufacture, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("WOAgainstManufacture")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckSOAgainstManufacture, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("SOAgainstManufacture")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsItems, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardVsItems")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsSalesOrder, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardVsSalesOrder")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsWorkOrder, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardVsWorkOrder")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsCustomer, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardVsCustomer")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsJob, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardVsJob")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardApproval, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardApproval")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardStagePlanning, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardStagePlanning")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardPackingPlan, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobcardPackingPlan")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobCardName, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobCardName")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobCardJobType, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JobCardJobType")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJCJobTypeDependency, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JCJobTypeDependency")

            alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.JobCardCopyItems, 0))
            alSQL.Add("SP_00502_S_GetKeyOptions")
            alTblNm.Add("JCJobCopyItems")

            If (alSQL.Count > 0) Then
                dsJCOptions = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

                'cboAgainst.Items.Remove(New ListItem("Direct", 1))

                If Not dsJCOptions Is Nothing Then
                    If UCase(dsJCOptions.Tables("WOAgainstManufacture").Rows(0)("Value")) = "NO" Then
                        cboAgainst.Items.Remove(New ListItem("Work Order", 3))
                    Else
                        cboAgainst.SelectedValue = 3
                    End If

                    If UCase(dsJCOptions.Tables("SOAgainstManufacture").Rows(0)("Value")) <> "JOB CARD" Then
                        cboAgainst.Items.Remove(New ListItem("Sale Order", 2))
                    End If

                    If UCase(dsJCOptions.Tables("JobcardPackingPlan").Rows(0)("Value")) = "NOT REQUIRED" Then
                        pnlPackingPlan.Style.Add("display", "none")
                    End If

                    If UCase(dsJCOptions.Tables("JobcardApproval").Rows(0)("Value")) = "AUTO APPROVAL" Then
                        pnlApproval.Style.Add("display", "none")
                        chkIsApproved.Checked = True
                    Else
                        pnlApproval.Style.Add("display", "table-cell")
                        chkIsApproved.Enabled = True
                        If chkIsApproved.Checked = False Then
                            divApp.Style.Add("display", "none")
                            usrctrlApprovedUser.UsrCtrlEnabled = False
                            usrctrlApprovedUser.UsrCtrl_AcceptChanges()
                        End If
                    End If
                    uplAppChk.Update()

                    If UCase(dsJCOptions.Tables("JobCardJobType").Rows(0)("Value")) = "NOT REQUIRED" Then
                        pnlJobType.Style.Add("display", "none")
                    End If

                    If UCase(dsJCOptions.Tables("JobcardStagePlanning").Rows(0)("Value")) = "NOT REQUIRED" Then
                        pnlStagePlan.Style.Add("display", "none")
                    End If

                    lblNo.Text = fnIIsDBNull(dsJCOptions.Tables("JobCardName").Rows(0)("Value"))
                    hidJobcardApproval.Value = fnIIsDBNull(dsJCOptions.Tables("JobcardApproval").Rows(0)("Value"))
                    hidJobcardVsItems.Value = fnIIsDBNull(dsJCOptions.Tables("JobcardVsItems").Rows(0)("Value"))
                    hidJobcardVsSalesOrder.Value = fnIIsDBNull(dsJCOptions.Tables("JobcardVsSalesOrder").Rows(0)("Value"))
                    hidJobcardVsWorkOrder.Value = fnIIsDBNull(dsJCOptions.Tables("JobcardVsWorkOrder").Rows(0)("Value"))
                    hidJobcardVsCustomer.Value = fnIIsDBNull(dsJCOptions.Tables("JobcardVsCustomer").Rows(0)("Value"))
                    hidJobcardVsJob.Value = fnIIsDBNull(dsJCOptions.Tables("JobcardVsJob").Rows(0)("Value"))
                    hidJobcardJobType.Value = fnIIsDBNull(dsJCOptions.Tables("JobCardJobType").Rows(0)("Value"))
                    hidJCJobTypeDependency.Value = fnIIsDBNull(dsJCOptions.Tables("JCJobTypeDependency").Rows(0)("Value"))
                    hidCopyItems.Value = fnIIsDBNull(dsJCOptions.Tables("JCJobCopyItems").Rows(0)("Value"))

                    'If hidCopyItems.Value = "1" Then
                    '    pnlCopyItems.Style.Add("display", "table-cell")
                    'Else
                    '    pnlCopyItems.Style.Add("display", "none")
                    'End If

                    If hidJobcardVsItems.Value.ToUpper = "ONE" Then
                        pnlRefNo.Style.Add("display", "none")
                    Else
                        pnlRefNo.Style.Add("display", "table-cell")
                    End If

                    If (hidCopyItems.Value <> "1" Or hidJobcardVsItems.Value.ToUpper = "ONE") Then
                        pnlCopyItems.Style.Add("display", "none")
                    Else
                        pnlCopyItems.Style.Add("display", "table-cell")
                    End If

                End If
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MFGJOBCARD

        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Private Sub sb_Rights()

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

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If

            If (arRights(5).ToLower = "y") Then
                hidQtyOverRide.Value = "1"
            Else
                hidQtyOverRide.Value = "0"
            End If

            If (arRights(8).ToLower = "y") Then
                hidApproval.Value = "1"
                chkIsApproved.Enabled = True
                divApp.Style.Add("display", "table-cell")
            Else
                hidApproval.Value = "0"
                chkIsApproved.Enabled = False
                divApp.Style.Add("Display", "none")
            End If

            If (Session("isSupervisor") = False) Then
                usrctrlPreparedUser.UsrCtrlEnabled = False
                usrctrlPreparedUser.UsrCtrl_AcceptChanges()
                usrctrlApprovedUser.UsrCtrlEnabled = False
                usrctrlApprovedUser.UsrCtrl_AcceptChanges()
            Else
                usrctrlPreparedUser.UsrCtrlEnabled = True
                usrctrlPreparedUser.UsrCtrl_AcceptChanges()
                usrctrlApprovedUser.UsrCtrlEnabled = True
                usrctrlApprovedUser.UsrCtrl_AcceptChanges()
            End If
            uplAppChk.Update()
            uplApprovaldate.Update()
            uplApprovedUser.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub ControlVisibilityOnAgainst()
        Dim usrCustomer As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlCustomer, Usr_Ctrl_SearchListVer2)
        Dim txtCustomer As TextBox = CType(usrCustomer.FindControl("txtsearch"), TextBox)
        Dim lstCustomer As ListBox = CType(usrCustomer.FindControl("lstItems"), ListBox)

        Dim usrRefNO As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlRefNo, Usr_Ctrl_SearchListVer2)
        Dim txtRefNO As TextBox = CType(usrRefNO.FindControl("txtsearch"), TextBox)
        Dim lstRefNO As ListBox = CType(usrRefNO.FindControl("lstItems"), ListBox)

        Select Case cboAgainst.SelectedItem.Value
            Case 2, 3, 4
                txtCustomer.Style.Add("visibility", "table-cell")
                lstCustomer.Style.Add("visibility", "table-cell")
                lblCustomer.Style.Add("visibility", "table-cell")
                txtRefNO.Style.Add("visibility", "table-cell")
                lstRefNO.Style.Add("visibility", "table-cell")
            Case Else
                txtCustomer.Style.Add("visibility", "hidden")
                lstCustomer.Style.Add("visibility", "hidden")
                lblCustomer.Style.Add("visibility", "hidden")
                txtRefNO.Style.Add("visibility", "hidden")
                lstRefNO.Style.Add("visibility", "hidden")
        End Select
    End Sub

    Private Sub sbAddRMGridColumns()
        Session("DS_PackingPlan" & "_" & hidGID.Value) = dsPackingPlan

        With dtInvRMGrid
            .Columns.Add("Name")
            .Columns.Add("Code")
            .Columns.Add("StageID")
            .Columns.Add("RefDetailID", GetType(Long))
            .Columns.Add("BaseItemID", GetType(Integer))
            .Columns.Add("PartNumber")
            .Columns.Add("Item")
            .Columns.Add("ItemID")
            .Columns.Add("RMDetailId")
            .Columns.Add("DesignID")
            .Columns.Add("Design_SPGravity")
            .Columns.Add("TransUOM")
            .Columns.Add("BaseUOMName")
            .Columns.Add("BaseUOMId")
            .Columns.Add("Qty")
            .Columns.Add("SPGravity")
            .Columns.Add("TransQty")
            .Columns.Add("TransUOMId")
            .Columns.Add("AllowDeletion")
            .Columns.Add("UOMScale")
            .Columns.Add("OrdNo", GetType(Integer))
            .Columns.Add("IsRollPlan")
            .Columns.Add("ICURRENT_AMD")
            .AcceptChanges()

            Session("DT_RMGrid" & "_" & hidGID.Value) = dtInvRMGrid
        End With

        With dtInvJobStage
            .Columns.Add("JoStageID")
            .Columns.Add("RefDetailID", GetType(Long))
            .Columns.Add("BaseItemID", GetType(Integer))
            .Columns.Add("Name")
            .Columns.Add("Code")
            .Columns.Add("StageID")
            .Columns.Add("JobStageID")

            .Columns.Add("ProductionType")
            .Columns.Add("ProductionType_id")
            .Columns.Add("ProductionPoint")
            .Columns.Add("ProductionPointID")

            .Columns.Add("AllowDeletion")
            .Columns.Add("ICURRENT_AMD")

            .AcceptChanges()

            Session("DT_JobStageGrid" & "_" & hidGID.Value) = dtInvJobStage
        End With

        With dtRMSummaryGrid
            .Columns.Add("PartNumber")
            .Columns.Add("ItemID")
            .Columns.Add("Item")
            .Columns.Add("UOM")
            .Columns.Add("Quantity")
            .Columns.Add("Trans_Quantity")
            .Columns.Add("IsSubJobApplicable")
            .Columns.Add("Trans_UOMID")
            .Columns.Add("JobRMPlanSummaryID")
            .Columns.Add("AllowDeletion")
            .AcceptChanges()

            Session("DT_RMSummaryGrid" & "_" & hidGID.Value) = dtRMSummaryGrid
        End With
    End Sub

    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function

    Protected Sub hidAgainstChange_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidAgainstChange.ValueChanged
        sbClearDataTables()
        sb_FocusCbo("cboAgainst")
    End Sub

    Private Sub sbClearDataTables()

        Try
            Dim dtJCItemGrid As DataTable
            dtJCItemGrid = Session("SessJCItemGrid" & "_" & hidGID.Value)
            dtJCItemGrid.Rows.Clear()
            Session("SessJCItemGrid" & "_" & hidGID.Value) = dtJCItemGrid
            grdItemsGrid.gridFill()


            Dim dtRMGrid As DataTable
            dtRMGrid = Session("SessJCRMGrid" & "_" & hidGID.Value)
            dtRMGrid.Rows.Clear()
            Session("SessJCRMGrid" & "_" & hidGID.Value) = dtRMGrid
            grdRMGrid.gridFill()

            Dim dtJCStagePlan As DataTable
            dtJCStagePlan = Session("SessJCStageGrid" & "_" & hidGID.Value)
            dtJCStagePlan.Rows.Clear()
            Session("SessJCStageGrid" & "_" & hidGID.Value) = dtJCStagePlan
            grdStagePlan.gridFill()


            dtInvRMGrid = Session("DT_RMGrid" & "_" & hidGID.Value)
            dtInvRMGrid.Rows.Clear()
            Session("DT_RMGrid" & "_" & hidGID.Value) = dtInvRMGrid
            grdInvRMGrid.DataSource = Nothing
            grdInvRMGrid.DataBind()

            dtInvJobStage = Session("DT_JobStageGrid" & "_" & hidGID.Value)
            dtInvJobStage.Rows.Clear()
            Session("DT_JobStageGrid" & "_" & hidGID.Value) = dtInvJobStage
            grdInvJobStage.DataSource = dtInvJobStage
            grdInvJobStage.DataBind()

            dtRMSummaryGrid = Session("DT_RMSummaryGrid" & "_" & hidGID.Value)
            dtRMSummaryGrid.Rows.Clear()
            Session("DT_RMSummaryGrid" & "_" & hidGID.Value) = dtRMSummaryGrid
            grdRMSummaryGrid.DataSource = Nothing
            grdRMSummaryGrid.DataBind()

            grdPackingPlan.Enabled = True
            grdPackingPlan.DataSource = Nothing
            grdPackingPlan.DataBind()

            txtTotalPackQty.Text = ""

            usrctrlRefNo.UsrCtrlEnabled = True
            usrctrlRefNo.UsrCtrl_AcceptChanges()
            uplInvRMGrid.Update()

            cboBaseItems.Items.Clear()
            cboBaseItems.Items.Add(New ListItem("Select", -1))
            cboBaseItems.Enabled = True
            uplBaseItems.Update()

            cklCopyItems.Items.Clear()
            uplCopyItems.Update()

            If cboAgainst.SelectedItem.Value <> 1 Then
                pnlPropertyGroup.Style.Add("display", "none")
            Else
                pnlPropertyGroup.Style.Add("display", "table-cell")
            End If
            ''ScriptManager1.SetFocus("cboJobType")
            sb_FocusCbo("cboJobType")
            udpPropertyGroup.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hidRefNOSel_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidRefNOSel.ValueChanged
        If usrctrlRefNo.UsrCtrlValue <> "" Then
            hidFillRefInfo_ValueChanged(sender, e)
        Else
            Dim dt As DataTable
            dt = Session("SessJCItemGrid" & "_" & hidGID.Value)
            dt.Rows.Clear()
            dt = Session("SessJCItemGrid" & "_" & hidGID.Value)
            Session("SessJCItemGrid" & "_" & hidGID.Value) = dt
            grdItemsGrid.gridFill()
        End If
    End Sub

    Protected Sub hidFillRefInfo_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillRefInfo.ValueChanged
        Dim ds As DataSet
        Dim strParam As String
        Dim intLoop As Integer
        Dim dsRM As DataSet
        Dim strDesignID, strDesignNo, strDesign_SPGravity As String
        Dim strLastPartNumber As String = ""
        Dim strLastUOMID As String = ""
        Dim dtItemsGrid As DataTable
        Try
            If usrctrlRefNo.UsrCtrlValue <> "" Then
                usrctrlCustomer.UsrCtrlEnabled = False
                usrctrlCustomer.UsrCtrl_AcceptChanges()

                strParam = dbac.fn_concat("RefID", EnumDbtype.DbTypeBigInt, usrctrlRefNo.UsrCtrlValue, 1)
                strParam &= dbac.fn_concat("RefType", EnumDbtype.DbTypeTinyInt, cboAgainst.SelectedItem.Value, 1)
                strParam &= dbac.fn_concat("JobID", EnumDbtype.DbTypeBigInt, "", 1)
                strParam &= dbac.fn_concat("JobTypeID", EnumDbtype.DbTypeInteger, cboJobType.SelectedItem.Value, 1)
                strParam &= dbac.fn_concat("Year", EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
                strParam &= dbac.fn_concat("Date", EnumDbtype.DbTypeDate, txtDate.Text, 0)

                ds = dbac.fn_sp_DataSetTblNm("SP_02232_S_RefNoItemsDet", strParam, "RefItemDet")

                dtItemsGrid = CType(Session("SessJCItemGrid" & "_" & hidGID.Value), DataTable)

                If (cboAgainst.SelectedItem.Value = 2 And UCase(hidJobcardVsSalesOrder.Value) = "ONE") Or _
                   (cboAgainst.SelectedItem.Value = 3 And UCase(hidJobcardVsWorkOrder.Value) = "ONE") Or _
                   (cboAgainst.SelectedItem.Value = 4 And UCase(hidJobcardVsJob.Value) = "ONE") Then

                    cboBaseItems.Items.Clear()
                    cboBaseItems.Items.Add(New ListItem("Select", -1))
                    dtItemsGrid.Rows.Clear()
                    dtItemsGrid.AcceptChanges()
                    Session("SessJCItemGrid" & "_" & hidGID.Value) = dtItemsGrid
                End If

                Dim drRemoveICur_AMD() As DataRow = dtItemsGrid.Select("ICURRENT_AMD='X'")
                If drRemoveICur_AMD.Length > 0 Then
                    dtItemsGrid.Rows.Remove(drRemoveICur_AMD(0))
                End If
                dtItemsGrid.AcceptChanges()

                dtInvRMGrid = CType(Session("DT_RMGrid" & "_" & hidGID.Value), DataTable)
                dtInvJobStage = CType(Session("DT_JobStageGrid" & "_" & hidGID.Value), DataTable)
                dtRMSummaryGrid = CType(Session("DT_RMSummaryGrid" & "_" & hidGID.Value), DataTable)
                dsPackingPlan = CType(Session("DS_PackingPlan" & "_" & hidGID.Value), DataSet)

                Dim dr() As DataRow

                If Not ds Is Nothing Then
                    For intLoop = 0 To ds.Tables("RefItemDet").Rows.Count - 1
                        dr = dtItemsGrid.Select("RefDetailID = " & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID") & " and ItemId = " & ds.Tables("RefItemDet").Rows(intLoop)("ItemID"))
                        If dr.Length >= 1 Then
                        Else
                            strDesignID = "0"
                            strDesignNo = ""
                            strDesign_SPGravity = "0"

                            cboBaseItems.Items.Add(New ListItem(ds.Tables("RefItemDet").Rows(intLoop)("PartNumber") & "/" & ds.Tables("RefItemDet").Rows(intLoop)("RefNo"), ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")))
                            cklCopyItems.Items.Add(New ListItem(ds.Tables("RefItemDet").Rows(intLoop)("PartNumber") & "/" & ds.Tables("RefItemDet").Rows(intLoop)("RefNo"), ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")))

                            'Raw Materials and Packing Materials
                            strParam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeBigInt, ds.Tables("RefItemDet").Rows(intLoop)("ItemID"), 1)
                            strParam &= dbac.fn_concat("Qty", EnumDbtype.DbTypeNumeric, ds.Tables("RefItemDet").Rows(intLoop)("Qty"), 1)
                            strParam &= dbac.fn_concat("TransUOMID", EnumDbtype.DbTypeInteger, ds.Tables("RefItemDet").Rows(intLoop)("TransUOMID"), 1)


                            If Not IsDBNull(ds.Tables("RefItemDet").Rows(intLoop)("DesignID")) Then
                                strParam &= dbac.fn_concat("DesignID", EnumDbtype.DbTypeBigInt, ds.Tables("RefItemDet").Rows(intLoop)("DesignID"), 1)
                            Else
                                strParam &= dbac.fn_concat("DesignID", EnumDbtype.DbTypeBigInt, "", 1)
                            End If
                            strParam &= dbac.fn_concat("Date", EnumDbtype.DbTypeDate, txtDate.Text, 0)
                            ''strParam &= dbac.fn_concat("DesignID", EnumDbtype.DbTypeBigInt, "", 0)

                            dsRM = dbac.fn_sp_DataSetTblNm("SP_02236_S_DesignRawMaterials", strParam, "RawMaterials")

                            If Not dsRM Is Nothing Then
                                Dim drRow As DataRow
                                Dim intOrdNo As Integer = 1
                                For Each drRow In dsRM.Tables("RawMaterials").Rows
                                    drRow("RefDetailID") = ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")
                                    drRow("OrdNo") = intOrdNo
                                    dtInvRMGrid.ImportRow(drRow)
                                    strDesignID = drRow("DesignID")
                                    strDesignNo = drRow("DesignNo")
                                    strDesign_SPGravity = fnIIsDBNull(drRow("Design_SPGravity"), "0")
                                    intOrdNo = intOrdNo + 1
                                Next
                            End If
                            ds.Tables("RefItemDet").Rows(intLoop)("DesignNo") = strDesignNo
                            ds.Tables("RefItemDet").Rows(intLoop)("DesignID") = strDesignID
                            ds.Tables("RefItemDet").Rows(intLoop)("Design_SPGravity") = strDesign_SPGravity
                            ds.Tables("RefItemDet").AcceptChanges()
                            dtItemsGrid.ImportRow(ds.Tables("RefItemDet").Rows(intLoop))

                            'Packing Plan
                            If dsPackingPlan.Tables.Contains(CStr(ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID"))) Then dsPackingPlan.Tables.Remove(CStr(ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")))
                            Dim dsPackings As DataSet
                            Dim intPLoop As Integer
                            strParam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeBigInt, ds.Tables("RefItemDet").Rows(intLoop)("ItemID"), 0)
                            dsPackings = dbac.fn_sp_DataSetTblNm("SP_02238_S_Packings", strParam, "Packings")

                            If Not dsPackings Is Nothing Then
                                Dim dtPackingPlan As New DataTable
                                dtPackingPlan.TableName = CStr(ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID"))
                                dtPackingPlan.Columns.Add("ProductCode")
                                dtPackingPlan.Columns.Add("Item")

                                For intPLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
                                    With dtPackingPlan
                                        .Columns.Add(CStr(dsPackings.Tables("Packings").Rows(intPLoop)("Packing"))).Caption = dsPackings.Tables("Packings").Rows(intPLoop)("PackingHeader")
                                    End With
                                Next
                                dtPackingPlan.AcceptChanges()

                                Dim drPRow As DataRow
                                drPRow = dtPackingPlan.NewRow
                                drPRow("ProductCode") = ds.Tables("RefItemDet").Rows(intLoop)("PartNumber")
                                drPRow("Item") = ds.Tables("RefItemDet").Rows(intLoop)("Item")
                                dtPackingPlan.Rows.Add(drPRow)

                                drPRow = dtPackingPlan.NewRow
                                For intPLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
                                    drPRow(CStr(dsPackings.Tables("Packings").Rows(intPLoop)("Packing"))) = CStr(dsPackings.Tables("Packings").Rows(intPLoop)("PackingItemID"))
                                Next

                                dtPackingPlan.Rows.Add(drPRow)
                                dtPackingPlan.AcceptChanges()

                                dsPackingPlan.Tables.Add(dtPackingPlan)
                                dsPackingPlan.AcceptChanges()


                                '''''''''''''''''''''''''''''''''' sathish
                                Dim strRefDetailID As String = ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")
                                If Not dsRM Is Nothing Then
                                    If dsRM.Tables.Count > 0 Then
                                        Dim drStRow As DataRow
                                        For Each drStRow In dsRM.Tables("RawMaterials1").Rows
                                            drStRow("RefDetailID") = strRefDetailID
                                            dtInvJobStage.ImportRow(drStRow)
                                        Next
                                    End If
                                End If

                                dtInvJobStage.AcceptChanges()

                                ''''''''''''''''''''''''''''''''''''''''''''''''''
                            End If
                        End If
                    Next intLoop

                    ''''''''''
                    Session("DT_JobStageGrid" & "_" & hidGID.Value) = dtInvJobStage

                    '''''''''''''''''''''''''''''''''
                    Session("DS_PackingPlan" & "_" & hidGID.Value) = dsPackingPlan
                    Session("SessJCItemGrid" & "_" & hidGID.Value) = dtItemsGrid

                    dtInvRMGrid.AcceptChanges()
                    grdInvRMGrid.DataSource = dtInvRMGrid
                    grdInvRMGrid.DataBind()

                    'dtRMSummaryGrid.Rows.Clear()

                    Dim dvInvRMGrid As DataView = dtInvRMGrid.DefaultView
                    dvInvRMGrid.Sort = "PartNumber ASC"
                    Dim drRMRow As DataRow
                    Dim drRMSRow() As DataRow

                    For intLoop = 0 To dtRMSummaryGrid.Rows.Count - 1
                        dtRMSummaryGrid.Rows(intLoop)("Quantity") = 0
                        dtRMSummaryGrid.Rows(intLoop)("Trans_Quantity") = 0
                    Next

                    For intLoop = 0 To dvInvRMGrid.Count - 1
                        'If strLastPartNumber <> dvInvRMGrid(intLoop)("PartNumber") And strLastUOMID <> dvInvRMGrid(intLoop)("TransUOMId") Then
                        drRMSRow = dtRMSummaryGrid.Select("PartNumber = '" & dvInvRMGrid(intLoop)("PartNumber") & "' AND Trans_UOMID = " & dvInvRMGrid(intLoop)("TransUOMId"))
                        If drRMSRow.Length = 0 Then
                            drRMRow = dtRMSummaryGrid.NewRow
                            drRMRow("PartNumber") = dvInvRMGrid(intLoop)("PartNumber")
                            drRMRow("ItemID") = dvInvRMGrid(intLoop)("ItemID")
                            drRMRow("Item") = dvInvRMGrid(intLoop)("Item")
                            drRMRow("UOM") = dvInvRMGrid(intLoop)("TransUOM")
                            drRMRow("Trans_UOMID") = dvInvRMGrid(intLoop)("TransUOMId")
                            drRMRow("Quantity") = CDbl(fnIIsDBNull(drRMRow("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                            drRMRow("Trans_Quantity") = CDbl(fnIIsDBNull(drRMRow("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                            drRMRow("AllowDeletion") = dvInvRMGrid(intLoop)("AllowDeletion")
                            drRMRow("IsSubJobApplicable") = False
                            dtRMSummaryGrid.Rows.Add(drRMRow)
                        Else
                            drRMSRow(0)("Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                            drRMSRow(0)("Trans_Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                            dtRMSummaryGrid.AcceptChanges()
                        End If
                        'strLastPartNumber = dvInvRMGrid(intLoop)("PartNumber")
                        'strLastUOMID = dvInvRMGrid(intLoop)("TransUOMId")
                        'End If
                        'If drRMSRow.Length = 0 Then

                        'Else
                        'End If
                    Next
                    dtRMSummaryGrid.AcceptChanges()
                    grdRMSummaryGrid.DataSource = dtRMSummaryGrid
                    grdRMSummaryGrid.DataBind()
                    Session("DT_RMSummaryGrid" & "_" & hidGID.Value) = dtRMSummaryGrid

                    uplInvRMGrid.Update()
                    Session("DT_RMGrid" & "_" & hidGID.Value) = dtInvRMGrid

                    uplBaseItems.Update()
                    uplCopyItems.Update()
                End If

                'Else
                '    Dim dt As DataTable
                '    dt = Session("SessJCItemGrid")
                '    dt.Rows.Clear()
                '    dt = Session("SessJCItemGrid")
                '    Session("SessJCItemGrid") = dt
            End If
            grdItemsGrid.gridFill()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


    Protected Sub hidFillRMGrid_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillRMGrid.ValueChanged
        Dim dtJCRMGrid As DataTable
        Dim dtJobStageGrid As DataTable
        Dim intLoop As Integer
        Try

            dtInvRMGrid = CType(Session("DT_RMGrid" & "_" & hidGID.Value), DataTable)
            dtJCRMGrid = CType(Session("SessJCRMGrid" & "_" & hidGID.Value), DataTable)

            dtInvJobStage = CType(Session("DT_JobStageGrid" & "_" & hidGID.Value), DataTable)
            dtJobStageGrid = CType(Session("SessJCStageGrid" & "_" & hidGID.Value), DataTable)


            If Not dtJCRMGrid Is Nothing Then
                dtJCRMGrid.Rows.Clear()
            End If

            If Not dtJobStageGrid Is Nothing Then
                dtJobStageGrid.Rows.Clear()
            End If

            'dtJobStageGrid.Rows.Clear()

            grdPackingPlan.DataSource = Nothing
            grdPackingPlan.DataBind()

            txtTotalPackQty.Text = ""

            sbRefillCopyItems()

            If cboBaseItems.SelectedValue <> "-1" Then
                'Raw Materials
                Dim drRow() As DataRow
                If cboAgainst.SelectedItem.Value = 1 Then
                    drRow = dtInvRMGrid.Select("BaseItemID = " & cboBaseItems.SelectedValue)
                Else
                    Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
                    If strSplit.Length > 0 Then
                        drRow = dtInvRMGrid.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                    End If
                End If

                For intLoop = 0 To drRow.Length - 1
                    dtJCRMGrid.ImportRow(drRow(intLoop))
                Next

                'Stages
                If cboAgainst.SelectedItem.Value = 1 Then
                    drRow = dtInvJobStage.Select("BaseItemID = " & cboBaseItems.SelectedValue)
                Else
                    Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
                    If strSplit.Length > 0 Then
                        drRow = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                    End If
                End If
                For intLoop = 0 To drRow.Length - 1
                    dtJobStageGrid.ImportRow(drRow(intLoop))
                Next

                dsPackingPlan = Session("DS_PackingPlan" & "_" & hidGID.Value)
                If dsPackingPlan.Tables.Contains(CStr(cboBaseItems.SelectedValue)) Then
                    Dim intj As Integer
                    Dim inti As Integer
                    intj = 2
                    With dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue))
                        For inti = 2 To 21
                            If intj <= .Columns.Count - 1 Then
                                grdPackingPlan.Columns(inti).HeaderText = .Columns(intj).Caption
                                intj = intj + 1
                                grdPackingPlan.Columns(inti).HeaderStyle.CssClass = "viscol"
                                grdPackingPlan.Columns(inti).FooterStyle.CssClass = "viscol"
                                grdPackingPlan.Columns(inti).ItemStyle.CssClass = "viscol"
                            Else
                                grdPackingPlan.Columns(inti).HeaderStyle.CssClass = "hiddencol"
                                grdPackingPlan.Columns(inti).FooterStyle.CssClass = "hiddencol"
                                grdPackingPlan.Columns(inti).ItemStyle.CssClass = "hiddencol"
                            End If
                        Next
                        grdPackingPlan.AutoGenerateColumns = False
                        grdPackingPlan.DataSource = dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue))
                        grdPackingPlan.DataBind()
                    End With
                End If
            End If
            uplInvRMGrid.Update()

            dtJCRMGrid.AcceptChanges()
            Session("SessJCRMGrid" & "_" & hidGID.Value) = dtJCRMGrid
            grdRMGrid.gridFill()

            dtJobStageGrid.AcceptChanges()
            'If dtJobStageGrid.Rows.Count > 0 Then
            Session("SessJCStageGrid" & "_" & hidGID.Value) = dtJobStageGrid
            grdStagePlan.gridFill()
            'End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Private Sub sbRefillCopyItems()
        Dim lstItem As ListItem
        cklCopyItems.Items.Clear()

        For Each lstItem In cboBaseItems.Items
            If lstItem.Value <> "-1" And lstItem.Value <> cboBaseItems.SelectedItem.Value Then
                cklCopyItems.Items.Add(lstItem)
            End If
        Next

        uplCopyItems.Update()
    End Sub

    Protected Sub hidUpdatePkgPlan_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidUpdatePkgPlan.ValueChanged
        Dim intColIndex As Integer
        Dim txtPackQty As TextBox
        Dim grdRow As TableRow
        Try
            dsPackingPlan = Session("DS_PackingPlan" & "_" & hidGID.Value)

            If cboBaseItems.SelectedValue <> "-1" Then
                With grdPackingPlan
                    Dim drRow As DataRow = dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue)).Rows(0)
                    grdRow = .Rows(0)
                    txtTotalPackQty.Text = ""
                    For intColIndex = 2 To dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue)).Columns.Count - 1
                        txtPackQty = CType(grdRow.Cells(intColIndex).FindControl("txtG" & intColIndex - 1), TextBox)
                        drRow(intColIndex) = txtPackQty.Text
                        txtTotalPackQty.Text = Val(txtTotalPackQty.Text) + (Val(txtPackQty.Text) * Val(dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue)).Columns(intColIndex).ColumnName))
                    Next

                    dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue)).AcceptChanges()
                    dsPackingPlan.AcceptChanges()

                    grdPackingPlan.DataSource = dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue))
                    grdPackingPlan.DataBind()

                    uplInvRMGrid.Update()

                    Session("DS_PackingPlan" & "_" & hidGID.Value) = dsPackingPlan
                End With
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub grdPackingPlan_RowCreated(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles grdPackingPlan.RowCreated
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                Select Case e.Row.RowIndex
                    Case 1
                        e.Row.Style.Add("display", "none")
                End Select
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub grdPackingPlan_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles grdPackingPlan.RowDataBound
        Dim txtPackQty As TextBox
        Dim intColIndex As Integer
        Try
            dsPackingPlan = Session("DS_PackingPlan" & "_" & hidGID.Value)

            If cboBaseItems.SelectedValue <> "-1" Then
                If e.Row.RowType = DataControlRowType.DataRow Then
                    With dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue))
                        txtTotalPackQty.Text = ""
                        For intColIndex = 2 To .Columns.Count - 1
                            txtPackQty = CType(e.Row.FindControl("txtG" & intColIndex - 1), TextBox)
                            txtPackQty.Text = fnIIsDBNull(.Rows(0)(intColIndex))
                            txtTotalPackQty.Text = Val(txtTotalPackQty.Text) + (Val(txtPackQty.Text) * Val(.Columns(intColIndex).ColumnName))
                        Next
                    End With
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hid_SessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_SessClear.ValueChanged

        Try
            'sbClearDataTables()
            'HttpContext.Current.Session("MfgJobCardflag")
            Session("MfgJobCardflag") = Nothing
            Session("SessJCItemGridID" & "_" & hidGID.Value) = Nothing
            Session("SessJCStageGridID" & "_" & hidGID.Value) = Nothing
            Session("DT_JobCardSnoSummary" & "_" & hidGID.Value) = Nothing
            blnIsFinishedGoodsReceipt = False

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            hidid.Value = "0"
            UpdatePanelCtrl.Update()

            'If UCase(hidJobcardApproval.Value) = "MANUAL" Then
            '    pnlApproval.Style.Add("display", "table-cell")
            '    chkIsApproved.Checked = fnIIsDBNull(ds.Rows(0)("IsApproved"), False)
            '    txtApprovaldate.Text = fnIIsDBNull(ds.Rows(0)("ApprovedDate"))
            '    usrctrlApprovedUser.UsrCtrlText = fnIIsDBNull(ds.Rows(0)("ApprovedByName"))
            '    usrctrlApprovedUser.UsrCtrlValue = fnIIsDBNull(ds.Rows(0)("ApprovedBy"))
            'Else
            '    pnlApproval.Style.Add("display", "none")
            'End If
            'sbAddRMGridColumns()

            'sbGetJobCardOptions()


            Dim dtJCItemGrid As DataTable
            dtJCItemGrid = Session("SessJCItemGrid" & "_" & hidGID.Value)
            dtJCItemGrid.Rows.Clear()
            Session("SessJCItemGrid" & "_" & hidGID.Value) = dtJCItemGrid
            grdItemsGrid.gridFill()

            Me.TAB.Visible = False
            pnlTabs.Update()
            panelVNO.Style.Add("Display", "none")
            pnlLastJCNO.Update()
            If hidJobcardVsItems.Value.ToUpper = "ONE" Then
                grdItemStock.DataSource = Nothing
                grdItemStock.DataBind()
                pnlItemStock.Update()
            End If

            ''ScriptManager1.SetFocus(cboJobType)

            cboAgainst.Enabled = True
            cboAgainst.SelectedValue = 3
            uplAgainst.Update()
            If hidApproval.Value = "1" Then
                chkIsApproved.Checked = False
                uplAppChk.Update()
                sbGetJobCardOptions()
            End If
            If hidCopyItems.Value = "1" Then
                pnlCopyItems.Style.Add("display", "table-cell")
            Else
                pnlCopyItems.Style.Add("display", "none")
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_FocusCbo(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As DropDownList = CType(ScriptManager1.FindControl(StrctrlNm), DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_PoploadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFillPoP.ValueChanged
        Try
            sb_PopupGrid()
            Me.grdItemsGrid.gridFill()
            If Not HttpContext.Current.Session("SessSOPoP" & "_" & hidGID.Value) Is Nothing Then
                Dim dt As New DataTable
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("SessSOPoP" & "_" & hidGID.Value) = dt
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_PopupGrid()
        Dim intIndex As Integer
        Dim dt As New DataTable
        dt = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & hidGID.Value), DataTable)

        Dim drRemoveICur_AMD() As DataRow = dt.Select("ICURRENT_AMD='X'")
        If drRemoveICur_AMD.Length > 0 Then
            dt.Rows.Remove(drRemoveICur_AMD(0))
        End If
        dt.AcceptChanges()

        Dim dtPOP As New DataTable
        dtPOP = CType(HttpContext.Current.Session("SessSOPoP" & "_" & hidGID.Value), DataTable)
        Try
            If Not dtPOP Is Nothing Then
                For intIndex = 0 To dtPOP.Rows.Count - 1
                    Dim dr As DataRow = dt.NewRow()
                    dr("RefNo") = 0
                    dr("RefID") = 0
                    dr("RefDetailId") = 0
                    dr("RefNoActual") = 0
                    dr("JobTypeID") = 0
                    dr("CustomerID") = 0
                    dr("JobDetailId") = 0
                    dr("DesignNo") = ""
                    dr("DesignID") = 0
                    dr("Design_SPGravity") = 0
                    dr("PartNumber") = dtPOP.Rows(intIndex)("PartNumber")
                    dr("Spec") = dtPOP.Rows(intIndex)("Spec")
                    dr("Item") = dtPOP.Rows(intIndex)("Item")
                    dr("ItemId") = dtPOP.Rows(intIndex)("ItemId")
                    dr("Qty") = dtPOP.Rows(intIndex)("Qty")
                    dr("TransUOM") = dtPOP.Rows(intIndex)("UOM")
                    dr("TransUOMId") = dtPOP.Rows(intIndex)("UOMId")
                    dr("UOMScale") = dtPOP.Rows(intIndex)("UOMScale")
                    dr("AllowDeletion") = "0"
                    dr("SPGravity") = 0
                    dr("BaseUOMName") = dtPOP.Rows(intIndex)("UOM")
                    dr("BaseUOMId") = dtPOP.Rows(intIndex)("UOMId")
                    dr("TransQty") = dtPOP.Rows(intIndex)("Qty")
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)

                Next
                dt.AcceptChanges()
                HttpContext.Current.Session("SessJCItemGrid" & "_" & hidGID.Value) = dt
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub chkIsAppSubJob_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim chkCheckBox As CheckBox = CType(sender, CheckBox)
            Dim grGridViewRow As GridViewRow = CType(chkCheckBox.Parent.Parent, GridViewRow)

            dtRMSummaryGrid = CType(Session("DT_RMSummaryGrid" & "_" & hidGID.Value), DataTable)

            Dim drRow As DataRow = dtRMSummaryGrid.Rows(grGridViewRow.DataItemIndex)
            If Not drRow Is Nothing Then
                If chkCheckBox.Checked = True Then
                    drRow("IsSubJobApplicable") = 1
                Else
                    drRow("IsSubJobApplicable") = 0
                End If
            End If
            dtRMSummaryGrid.AcceptChanges()

            grdRMSummaryGrid.DataSource = dtRMSummaryGrid
            grdRMSummaryGrid.DataBind()

            Session("DT_RMSummaryGrid" & "_" & hidGID.Value) = dtRMSummaryGrid

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    ' ''Protected Sub btnCopyItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCopyItems.Click
    ' ''    Dim drCopyRows() As DataRow
    ' ''    Dim drRemoveRows() As DataRow
    ' ''    Dim drInsertRow As DataRow
    ' ''    Dim lstItem As ListItem
    ' ''    Dim intLoop As Integer
    ' ''    Try
    ' ''        dtInvJobStage = CType(Session("DT_JobStageGrid"), DataTable)

    ' ''        If cboAgainst.SelectedItem.Value = 1 Then
    ' ''            drCopyRows = dtInvJobStage.Select("BaseItemID = " & cboBaseItems.SelectedValue)
    ' ''        Else
    ' ''            Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
    ' ''            If strSplit.Length > 0 Then
    ' ''                drCopyRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
    ' ''            End If
    ' ''        End If

    ' ''        For Each lstItem In cklCopyItems.Items
    ' ''            If lstItem.Selected = False Then Continue For

    ' ''            Dim intBaseItemID As Integer = 0
    ' ''            Dim lngRefDetailID As Long = 0

    ' ''            If cboAgainst.SelectedItem.Value = 1 Then
    ' ''                drRemoveRows = dtInvJobStage.Select("BaseItemID = " & lstItem.Value)
    ' ''                intBaseItemID = lstItem.Value
    ' ''            Else
    ' ''                Dim strSplit() As String = Split(lstItem.Value, "^")
    ' ''                If strSplit.Length > 0 Then
    ' ''                    drRemoveRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
    ' ''                    intBaseItemID = strSplit(0)
    ' ''                    lngRefDetailID = strSplit(1)
    ' ''                End If
    ' ''            End If

    ' ''            If Not drRemoveRows Is Nothing Then
    ' ''                For intLoop = 0 To drRemoveRows.Length - 1
    ' ''                    dtInvJobStage.Rows.Remove(drRemoveRows(intLoop))
    ' ''                Next
    ' ''            End If

    ' ''            For intLoop = 0 To drCopyRows.Length - 1
    ' ''                drInsertRow = dtInvJobStage.NewRow
    ' ''                drInsertRow("JoStageID") = 0
    ' ''                drInsertRow("RefDetailID") = lngRefDetailID
    ' ''                drInsertRow("BaseItemID") = intBaseItemID
    ' ''                drInsertRow("Name") = drCopyRows(intLoop)("Name")
    ' ''                drInsertRow("Code") = drCopyRows(intLoop)("Code")
    ' ''                drInsertRow("StageID") = drCopyRows(intLoop)("StageID")
    ' ''                drInsertRow("JobStageID") = 0


    ' ''                drInsertRow("ProductionType") = drCopyRows(intLoop)("ProductionType")
    ' ''                drInsertRow("ProductionType_id") = drCopyRows(intLoop)("ProductionType_id")
    ' ''                drInsertRow("ProductionPoint") = drCopyRows(intLoop)("ProductionPoint")
    ' ''                drInsertRow("ProductionPointID") = drCopyRows(intLoop)("ProductionPointID")

    ' ''                drInsertRow("AllowDeletion") = drCopyRows(intLoop)("AllowDeletion")
    ' ''                drInsertRow("ICURRENT_AMD") = "I"
    ' ''                dtInvJobStage.Rows.Add(drInsertRow)
    ' ''            Next

    ' ''            dtInvJobStage.AcceptChanges()
    ' ''        Next

    ' ''        Session("DT_JobStageGrid") = dtInvJobStage
    ' ''        grdInvJobStage.DataSource = dtInvJobStage
    ' ''        grdInvJobStage.DataBind()

    ' ''        uplInvRMGrid.Update()

    ' ''    Catch ex As Exception
    ' ''        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    ' ''    End Try
    ' ''End Sub



    '' ''Protected Sub btnCopyItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCopyItems.Click
    '' ''    ''''''New
    '' ''    Dim drCopyRows() As DataRow
    '' ''    Dim drRemoveRows() As DataRow
    '' ''    Dim drInsertRow As DataRow
    '' ''    Dim lstItem As ListItem
    '' ''    Dim intLoop As Integer
    '' ''    Try
    '' ''        dtInvJobStage = CType(Session("DT_JobStageGrid"), DataTable)
    '' ''        sbdtCopyStage()

    '' ''        For Each lstItem In cklCopyItems.Items

    '' ''            If lstItem.Selected = False Then Continue For

    '' ''            Dim intBaseItemID As Integer = 0
    '' ''            Dim lngRefDetailID As Long = 0

    '' ''            dtCopyStage.Rows.Clear()
    '' ''            dtCopyStage.AcceptChanges()

    '' ''            If cboAgainst.SelectedItem.Value = 1 Then
    '' ''                drCopyRows = dtInvJobStage.Select("BaseItemID = " & cboBaseItems.SelectedValue)
    '' ''            Else
    '' ''                Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
    '' ''                If strSplit.Length > 0 Then
    '' ''                    drCopyRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
    '' ''                    If drCopyRows.Length > 0 Then
    '' ''                        For intRow As Integer = 0 To drCopyRows.Length - 1
    '' ''                            dtCopyStage.ImportRow(drCopyRows(intRow))
    '' ''                        Next
    '' ''                        dtCopyStage.AcceptChanges()
    '' ''                    End If
    '' ''                End If
    '' ''            End If

    '' ''            If cboAgainst.SelectedItem.Value = 1 Then
    '' ''                drRemoveRows = dtInvJobStage.Select("BaseItemID = " & lstItem.Value)
    '' ''                intBaseItemID = lstItem.Value
    '' ''            Else
    '' ''                Dim strSplit() As String = Split(lstItem.Value, "^")
    '' ''                If strSplit.Length > 0 Then
    '' ''                    drRemoveRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
    '' ''                    intBaseItemID = strSplit(0)
    '' ''                    lngRefDetailID = strSplit(1)
    '' ''                End If
    '' ''            End If

    '' ''            If Not drRemoveRows Is Nothing Then
    '' ''                For intLoop = 0 To drRemoveRows.Length - 1
    '' ''                    Dim delRow() As DataRow
    '' ''                    delRow = dtCopyStage.Select("StageID = " & drRemoveRows(intLoop)("StageID"))
    '' ''                    For intdelRow As Integer = 0 To delRow.Length - 1
    '' ''                        dtCopyStage.Rows.Remove(delRow(intdelRow))
    '' ''                    Next
    '' ''                Next
    '' ''                dtCopyStage.AcceptChanges()
    '' ''            End If

    '' ''            drCopyRows = dtCopyStage.Select("BaseItemID " & "<> 0")

    '' ''            For intLoop = 0 To drCopyRows.Length - 1

    '' ''                drInsertRow = dtInvJobStage.NewRow
    '' ''                drInsertRow("JoStageID") = 0
    '' ''                drInsertRow("RefDetailID") = lngRefDetailID
    '' ''                drInsertRow("BaseItemID") = intBaseItemID
    '' ''                drInsertRow("Name") = drCopyRows(intLoop)("Name")
    '' ''                drInsertRow("Code") = drCopyRows(intLoop)("Code")
    '' ''                drInsertRow("StageID") = drCopyRows(intLoop)("StageID")
    '' ''                drInsertRow("JobStageID") = 0

    '' ''                drInsertRow("ProductionType") = drCopyRows(intLoop)("ProductionType")
    '' ''                drInsertRow("ProductionType_id") = drCopyRows(intLoop)("ProductionType_id")
    '' ''                drInsertRow("ProductionPoint") = drCopyRows(intLoop)("ProductionPoint")
    '' ''                drInsertRow("ProductionPointID") = drCopyRows(intLoop)("ProductionPointID")

    '' ''                drInsertRow("AllowDeletion") = drCopyRows(intLoop)("AllowDeletion")
    '' ''                drInsertRow("ICURRENT_AMD") = "I"
    '' ''                dtInvJobStage.Rows.Add(drInsertRow)
    '' ''            Next
    '' ''            dtInvJobStage.AcceptChanges()
    '' ''        Next

    '' ''        Session("DT_JobStageGrid") = dtInvJobStage
    '' ''        grdInvJobStage.DataSource = dtInvJobStage
    '' ''        grdInvJobStage.DataBind()
    '' ''        uplInvRMGrid.Update()

    '' ''    Catch ex As Exception
    '' ''        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '' ''    End Try
    '' ''End Sub

    'Govind 01-Mar-2011
    Private Sub sbdtCopyStage()
        With dtCopyStage
            .Columns.Add("JoStageID")
            .Columns.Add("RefDetailID")
            .Columns.Add("BaseItemID")
            .Columns.Add("Name")
            .Columns.Add("Code")
            .Columns.Add("StageID")
            .Columns.Add("JobStageID")
            .Columns.Add("ProductionType")
            .Columns.Add("ProductionType_id")
            .Columns.Add("ProductionPoint")
            .Columns.Add("ProductionPointID")
            .Columns.Add("AllowDeletion")
            .Columns.Add("ICURRENT_AMD")
            .AcceptChanges()
        End With
        'Session("DT_JobCardSnoSummary") = dtCopyStage
    End Sub

    Protected Sub grdRMSummaryGrid_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles grdRMSummaryGrid.RowDataBound
        Try

            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim intAllowDeltion As Integer = Val(e.Row.Cells(9).Text)
                Dim chkIsAppSubJob As CheckBox = CType(e.Row.FindControl("chkIsAppSubJob"), CheckBox)

                If intAllowDeltion = 1 Then
                    chkIsAppSubJob.Enabled = False
                    ' ''ElseIf hidJobcardVsItems.Value.ToUpper = "ONE" And blnIsFinishedGoodsReceipt = True Then
                ElseIf blnIsFinishedGoodsReceipt = True Then
                    chkIsAppSubJob.Enabled = False
                Else
                    chkIsAppSubJob.Enabled = True
                End If

            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnCopyItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCopyItems.Click
        Dim drCopyRows() As DataRow
        Dim drRemoveRows() As DataRow
        Dim drRMCopyRows() As DataRow
        Dim drRMRemoveRows() As DataRow
        Dim drInsertRow As DataRow
        Dim lstItem As ListItem
        Dim intLoop As Integer
        Try
            dtInvJobStage = CType(Session("DT_JobStageGrid" & "_" & hidGID.Value), DataTable)
            dtRMSummaryGrid = CType(Session("DT_RMSummaryGrid" & "_" & hidGID.Value), DataTable)
            Dim dtJCRMGrid As DataTable
            dtJCRMGrid = CType(Session("SessJCRMGrid" & "_" & hidGID.Value), DataTable)
            dtInvRMGrid = CType(Session("DT_RMGrid" & "_" & hidGID.Value), DataTable)

            If cboAgainst.SelectedItem.Value = 1 Then
                drCopyRows = dtInvJobStage.Select("BaseItemID = " & cboBaseItems.SelectedValue)
                drRMCopyRows = dtJCRMGrid.Select("BaseItemID = " & cboBaseItems.SelectedValue)
            Else
                Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
                If strSplit.Length > 0 Then
                    drCopyRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))

                    drRMCopyRows = dtJCRMGrid.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                End If
            End If

            For Each lstItem In cklCopyItems.Items
                If lstItem.Selected = False Then Continue For

                Dim intBaseItemID As Integer = 0
                Dim lngRefDetailID As Long = 0

                If cboAgainst.SelectedItem.Value = 1 Then
                    intBaseItemID = lstItem.Value
                Else
                    Dim strSplit() As String = Split(lstItem.Value, "^")
                    If strSplit.Length > 0 Then
                        intBaseItemID = strSplit(0)
                        lngRefDetailID = strSplit(1)
                        drRMRemoveRows = dtInvRMGrid.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                    End If
                End If

                ' ''If cboAgainst.SelectedItem.Value = 1 Then
                ' ''    drRemoveRows = dtInvJobStage.Select("BaseItemID = " & lstItem.Value)
                ' ''    intBaseItemID = lstItem.Value
                ' ''Else
                ' ''    Dim strSplit() As String = Split(lstItem.Value, "^")
                ' ''    If strSplit.Length > 0 Then
                ' ''        drRemoveRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                ' ''        intBaseItemID = strSplit(0)
                ' ''        lngRefDetailID = strSplit(1)

                ' ''        drRMRemoveRows = dtInvRMGrid.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                ' ''    End If
                ' ''End If

                ' ''If Not drRemoveRows Is Nothing Then
                ' ''    For intLoop = 0 To drRemoveRows.Length - 1
                ' ''        dtInvJobStage.Rows.Remove(drRemoveRows(intLoop))
                ' ''    Next
                ' ''    dtInvJobStage.AcceptChanges()
                ' ''End If

                ' ''If Not drRMRemoveRows Is Nothing Then
                ' ''    For intLoop = 0 To drRMRemoveRows.Length - 1
                ' ''        dtInvRMGrid.Rows.Remove(drRMRemoveRows(intLoop))
                ' ''    Next
                ' ''    dtInvRMGrid.AcceptChanges()
                ' ''End If

                For intLoop = 0 To drCopyRows.Length - 1

                    Dim drNewRowChk() As DataRow
                    If lngRefDetailID > 0 Then
                        drNewRowChk = dtInvJobStage.Select("BaseItemID = " & intBaseItemID & " AND RefDetailID = " & lngRefDetailID & " AND StageID = " & drCopyRows(intLoop)("StageID"))
                    Else
                        drNewRowChk = dtInvJobStage.Select("BaseItemID = " & intBaseItemID & " AND StageID = " & drCopyRows(intLoop)("StageID"))
                    End If

                    If drNewRowChk.Length <= 0 Then
                        drInsertRow = dtInvJobStage.NewRow
                        drInsertRow("JoStageID") = 0
                        drInsertRow("RefDetailID") = lngRefDetailID
                        drInsertRow("BaseItemID") = intBaseItemID
                        drInsertRow("Name") = drCopyRows(intLoop)("Name")
                        drInsertRow("Code") = drCopyRows(intLoop)("Code")
                        drInsertRow("StageID") = drCopyRows(intLoop)("StageID")
                        drInsertRow("JobStageID") = 0
                        drInsertRow("ProductionType") = drCopyRows(intLoop)("ProductionType")
                        drInsertRow("ProductionType_id") = drCopyRows(intLoop)("ProductionType_id")
                        drInsertRow("ProductionPoint") = drCopyRows(intLoop)("ProductionPoint")
                        drInsertRow("ProductionPointID") = drCopyRows(intLoop)("ProductionPointID")

                        drInsertRow("AllowDeletion") = drCopyRows(intLoop)("AllowDeletion")
                        drInsertRow("ICURRENT_AMD") = "I"
                        dtInvJobStage.Rows.Add(drInsertRow)
                    End If
                Next
                dtInvJobStage.AcceptChanges()

                Dim intOrdNoCount As Integer = drRMRemoveRows.Length

                For intLoop = 0 To drRMCopyRows.Length - 1

                    Dim drNewRowChk() As DataRow
                    If lngRefDetailID > 0 Then
                        'drNewRowChk = dtInvRMGrid.Select("BaseItemID = " & intBaseItemID & " AND RefDetailID = " & lngRefDetailID & " AND StageID = " & drRMCopyRows(intLoop)("StageID"))
                        'drNewRowChk = dtInvRMGrid.Select("BaseItemID = " & intBaseItemID & " AND RefDetailID = " & lngRefDetailID & " AND ItemID = " & drRMCopyRows(intLoop)("ItemID") & " AND StageID = " & drRMCopyRows(intLoop)("StageID"))
                        drNewRowChk = dtInvRMGrid.Select(String.Format("BaseItemID = '{0}'", intBaseItemID) & String.Format(" AND RefDetailID = '{0}'", lngRefDetailID) & String.Format(" AND ItemID = '{0}'", drRMCopyRows(intLoop)("ItemID")) & String.Format(" AND StageID = '{0}'", drRMCopyRows(intLoop)("StageID")))
                    Else
                        drNewRowChk = dtInvRMGrid.Select("BaseItemID = " & intBaseItemID & " AND StageID = " & drRMCopyRows(intLoop)("StageID"))
                    End If

                    If drNewRowChk.Length <= 0 Then
                        intOrdNoCount = intOrdNoCount + 1
                        drInsertRow = dtInvRMGrid.NewRow
                        drInsertRow("Name") = drRMCopyRows(intLoop)("Name")
                        drInsertRow("Code") = drRMCopyRows(intLoop)("Code")
                        drInsertRow("StageID") = drRMCopyRows(intLoop)("StageID")
                        drInsertRow("RefDetailID") = lngRefDetailID
                        drInsertRow("BaseItemID") = intBaseItemID
                        drInsertRow("PartNumber") = drRMCopyRows(intLoop)("PartNumber")
                        drInsertRow("Item") = drRMCopyRows(intLoop)("Item")
                        drInsertRow("ItemID") = drRMCopyRows(intLoop)("ItemID")
                        drInsertRow("RMDetailId") = drRMCopyRows(intLoop)("RMDetailId")
                        drInsertRow("DesignID") = drRMCopyRows(intLoop)("DesignID")
                        drInsertRow("TransUOM") = drRMCopyRows(intLoop)("TransUOM")
                        drInsertRow("BaseUOMName") = drRMCopyRows(intLoop)("BaseUOMName")
                        drInsertRow("BaseUOMId") = drRMCopyRows(intLoop)("BaseUOMId")
                        drInsertRow("Qty") = drRMCopyRows(intLoop)("Qty")
                        drInsertRow("SPGravity") = drRMCopyRows(intLoop)("SPGravity")
                        drInsertRow("TransQty") = drRMCopyRows(intLoop)("TransQty")
                        drInsertRow("TransUOMId") = drRMCopyRows(intLoop)("TransUOMId")
                        drInsertRow("AllowDeletion") = drRMCopyRows(intLoop)("AllowDeletion")
                        drInsertRow("UOMScale") = drRMCopyRows(intLoop)("UOMScale")
                        '''drInsertRow("OrdNo") = drRMCopyRows(intLoop)("OrdNo")
                        drInsertRow("OrdNo") = intOrdNoCount
                        drInsertRow("ICURRENT_AMD") = "I"
                        dtInvRMGrid.Rows.Add(drInsertRow)

                    End If
                Next
                dtInvRMGrid.AcceptChanges()
            Next

            Session("DT_RMGrid" & "_" & hidGID.Value) = dtInvRMGrid
            grdInvRMGrid.DataSource = dtInvRMGrid
            grdInvRMGrid.DataBind()

            Session("DT_JobStageGrid" & "_" & hidGID.Value) = dtInvJobStage
            grdInvJobStage.DataSource = dtInvJobStage
            grdInvJobStage.DataBind()
            '''''umai
            'sbUpdateRMInvGrid()
            uplInvRMGrid.Update()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    
    Private Sub sbUpdateRMInvGrid()
        Dim dtInvRMGrid As New DataTable
        Dim dtRMSummaryGrid As New DataTable
        Dim strLastPartNumber As String = ""
        Dim intLoop As Integer
        Dim dtRM As DataTable
        Try
            dtRM = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & hidGID.Value), DataTable)
            dtInvRMGrid = HttpContext.Current.Session("DT_RMGrid" & "_" & hidGID.Value)
            dtRMSummaryGrid = HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & hidGID.Value)

            If dtRM.Rows.Count > 0 Then
                For intLoop = 0 To dtRM.Rows.Count - 1
                    Dim drRow() As DataRow
                    If cboAgainst.SelectedItem.Value = 1 Then
                        drRow = dtInvRMGrid.Select("BaseItemID = " & dtRM.Rows(intLoop)("BaseItemID") & " AND ItemID = " & dtRM.Rows(intLoop)("ItemID") & " AND OrdNo = " & dtRM.Rows(intLoop)("OrdNo"))
                    Else
                        drRow = dtInvRMGrid.Select("BaseItemID = " & dtRM.Rows(intLoop)("BaseItemID") & " AND ItemID = " & dtRM.Rows(intLoop)("ItemID") & " AND RefDetailID = " & dtRM.Rows(intLoop)("RefDetailID") & " AND OrdNo = " & dtRM.Rows(intLoop)("OrdNo"))
                    End If

                    If drRow.Length > 0 Then
                        drRow(0)("Qty") = dtRM.Rows(intLoop)("Qty")
                        drRow(0)("TransQty") = dtRM.Rows(intLoop)("TransQty")
                        dtInvRMGrid.AcceptChanges()
                    Else
                        dtInvRMGrid.ImportRow(dtRM.Rows(intLoop))
                        dtInvRMGrid.AcceptChanges()
                    End If
                Next

                'dtRMSummaryGrid.Rows.Clear()
                Dim dvInvRMGrid As DataView = dtInvRMGrid.DefaultView
                dvInvRMGrid.Sort = "PartNumber ASC"
                Dim drRMRow As DataRow
                Dim drRMSRow() As DataRow

                For intLoop = 0 To dtRMSummaryGrid.Rows.Count - 1
                    dtRMSummaryGrid.Rows(intLoop)("Quantity") = 0
                    dtRMSummaryGrid.Rows(intLoop)("Trans_Quantity") = 0
                Next

                For intLoop = 0 To dvInvRMGrid.Count - 1
                    drRMSRow = dtRMSummaryGrid.Select("PartNumber = '" & dvInvRMGrid(intLoop)("PartNumber") & "' AND Trans_UOMID = " & dvInvRMGrid(intLoop)("TransUOMId"))

                    If drRMSRow.Length = 0 Then

                        drRMRow = dtRMSummaryGrid.NewRow
                        drRMRow("PartNumber") = dvInvRMGrid(intLoop)("PartNumber")
                        drRMRow("ItemID") = dvInvRMGrid(intLoop)("ItemID")
                        drRMRow("Item") = dvInvRMGrid(intLoop)("Item")
                        drRMRow("UOM") = dvInvRMGrid(intLoop)("TransUOM")
                        drRMRow("Quantity") = CDbl(fnIIsDBNull(drRMRow("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                        drRMRow("Trans_Quantity") = CDbl(fnIIsDBNull(drRMRow("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                        drRMRow("IsSubJobApplicable") = False
                        drRMRow("Trans_UOMID") = dvInvRMGrid(intLoop)("TransUOMId")
                        drRMRow("JobRMPlanSummaryID") = ""
                        drRMRow("AllowDeletion") = 0
                        dtRMSummaryGrid.Rows.Add(drRMRow)
                        dtRMSummaryGrid.AcceptChanges()

                    Else
                        drRMSRow(0)("Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                        drRMSRow(0)("Trans_Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                        dtRMSummaryGrid.AcceptChanges()
                    End If
                Next

                dtRMSummaryGrid.AcceptChanges()
                grdRMSummaryGrid.DataSource = dtRMSummaryGrid
                grdRMSummaryGrid.DataBind()
                HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & hidGID.Value) = dtRMSummaryGrid

                dvInvRMGrid.Sort = "BaseItemID ASC,OrdNo ASC"
                dtInvRMGrid.AcceptChanges()
                grdInvRMGrid.DataSource = dtInvRMGrid
                grdInvRMGrid.DataBind()
                uplInvRMGrid.Update()
                HttpContext.Current.Session("DT_RMGrid" & "_" & hidGID.Value) = dtInvRMGrid
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


    ' ''Protected Sub btnCopyItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCopyItems.Click
    ' ''    Dim drCopyRows() As DataRow
    ' ''    Dim drRemoveRows() As DataRow
    ' ''    Dim drRMCopyRows() As DataRow
    ' ''    Dim drRMRemoveRows() As DataRow
    ' ''    Dim drInsertRow As DataRow
    ' ''    Dim lstItem As ListItem
    ' ''    Dim intLoop As Integer
    ' ''    Try
    ' ''        dtInvJobStage = CType(Session("DT_JobStageGrid"), DataTable)
    ' ''        dtRMSummaryGrid = CType(Session("DT_RMSummaryGrid"), DataTable)
    ' ''        Dim dtJCRMGrid As DataTable
    ' ''        dtJCRMGrid = CType(Session("SessJCRMGrid"), DataTable)
    ' ''        dtInvRMGrid = CType(Session("DT_RMGrid"), DataTable)

    ' ''        If cboAgainst.SelectedItem.Value = 1 Then
    ' ''            drCopyRows = dtInvJobStage.Select("BaseItemID = " & cboBaseItems.SelectedValue)
    ' ''            drRMCopyRows = dtJCRMGrid.Select("BaseItemID = " & cboBaseItems.SelectedValue)
    ' ''        Else
    ' ''            Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
    ' ''            If strSplit.Length > 0 Then
    ' ''                drCopyRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))

    ' ''                drRMCopyRows = dtJCRMGrid.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
    ' ''            End If
    ' ''        End If

    ' ''        For Each lstItem In cklCopyItems.Items
    ' ''            If lstItem.Selected = False Then Continue For

    ' ''            Dim intBaseItemID As Integer = 0
    ' ''            Dim lngRefDetailID As Long = 0

    ' ''            If cboAgainst.SelectedItem.Value = 1 Then
    ' ''                drRemoveRows = dtInvJobStage.Select("BaseItemID = " & lstItem.Value)
    ' ''                intBaseItemID = lstItem.Value
    ' ''            Else
    ' ''                Dim strSplit() As String = Split(lstItem.Value, "^")
    ' ''                If strSplit.Length > 0 Then
    ' ''                    drRemoveRows = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
    ' ''                    intBaseItemID = strSplit(0)
    ' ''                    lngRefDetailID = strSplit(1)

    ' ''                    drRMRemoveRows = dtInvRMGrid.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
    ' ''                End If
    ' ''            End If

    ' ''            If Not drRemoveRows Is Nothing Then
    ' ''                For intLoop = 0 To drRemoveRows.Length - 1
    ' ''                    dtInvJobStage.Rows.Remove(drRemoveRows(intLoop))
    ' ''                Next
    ' ''                dtInvJobStage.AcceptChanges()
    ' ''            End If

    ' ''            If Not drRMRemoveRows Is Nothing Then
    ' ''                For intLoop = 0 To drRMRemoveRows.Length - 1
    ' ''                    dtInvRMGrid.Rows.Remove(drRMRemoveRows(intLoop))
    ' ''                Next
    ' ''                dtInvRMGrid.AcceptChanges()
    ' ''            End If

    ' ''            For intLoop = 0 To drCopyRows.Length - 1
    ' ''                drInsertRow = dtInvJobStage.NewRow
    ' ''                drInsertRow("JoStageID") = 0
    ' ''                drInsertRow("RefDetailID") = lngRefDetailID
    ' ''                drInsertRow("BaseItemID") = intBaseItemID
    ' ''                drInsertRow("Name") = drCopyRows(intLoop)("Name")
    ' ''                drInsertRow("Code") = drCopyRows(intLoop)("Code")
    ' ''                drInsertRow("StageID") = drCopyRows(intLoop)("StageID")
    ' ''                drInsertRow("JobStageID") = 0
    ' ''                drInsertRow("ProductionType") = drCopyRows(intLoop)("ProductionType")
    ' ''                drInsertRow("ProductionType_id") = drCopyRows(intLoop)("ProductionType_id")
    ' ''                drInsertRow("ProductionPoint") = drCopyRows(intLoop)("ProductionPoint")
    ' ''                drInsertRow("ProductionPointID") = drCopyRows(intLoop)("ProductionPointID")

    ' ''                drInsertRow("AllowDeletion") = drCopyRows(intLoop)("AllowDeletion")
    ' ''                drInsertRow("ICURRENT_AMD") = "I"
    ' ''                dtInvJobStage.Rows.Add(drInsertRow)
    ' ''            Next
    ' ''            dtInvJobStage.AcceptChanges()


    ' ''            For intLoop = 0 To drRMCopyRows.Length - 1
    ' ''                drInsertRow = dtInvRMGrid.NewRow
    ' ''                drInsertRow("Name") = drRMCopyRows(intLoop)("Name")
    ' ''                drInsertRow("Code") = drRMCopyRows(intLoop)("Code")
    ' ''                drInsertRow("StageID") = drRMCopyRows(intLoop)("StageID")
    ' ''                drInsertRow("RefDetailID") = lngRefDetailID
    ' ''                drInsertRow("BaseItemID") = intBaseItemID
    ' ''                drInsertRow("PartNumber") = drRMCopyRows(intLoop)("PartNumber")
    ' ''                drInsertRow("Item") = drRMCopyRows(intLoop)("Item")
    ' ''                drInsertRow("ItemID") = drRMCopyRows(intLoop)("ItemID")
    ' ''                drInsertRow("RMDetailId") = drRMCopyRows(intLoop)("RMDetailId")
    ' ''                drInsertRow("DesignID") = drRMCopyRows(intLoop)("DesignID")
    ' ''                drInsertRow("TransUOM") = drRMCopyRows(intLoop)("TransUOM")
    ' ''                drInsertRow("BaseUOMName") = drRMCopyRows(intLoop)("BaseUOMName")
    ' ''                drInsertRow("BaseUOMId") = drRMCopyRows(intLoop)("BaseUOMId")
    ' ''                drInsertRow("Qty") = drRMCopyRows(intLoop)("Qty")
    ' ''                drInsertRow("SPGravity") = drRMCopyRows(intLoop)("SPGravity")
    ' ''                drInsertRow("TransQty") = drRMCopyRows(intLoop)("TransQty")
    ' ''                drInsertRow("TransUOMId") = drRMCopyRows(intLoop)("TransUOMId")
    ' ''                drInsertRow("AllowDeletion") = drRMCopyRows(intLoop)("AllowDeletion")
    ' ''                drInsertRow("UOMScale") = drRMCopyRows(intLoop)("UOMScale")
    ' ''                drInsertRow("OrdNo") = drRMCopyRows(intLoop)("OrdNo")
    ' ''                drInsertRow("ICURRENT_AMD") = "I"
    ' ''                dtInvRMGrid.Rows.Add(drInsertRow)
    ' ''            Next
    ' ''            dtInvRMGrid.AcceptChanges()
    ' ''        Next

    ' ''        Session("DT_RMGrid") = dtInvRMGrid
    ' ''        grdInvRMGrid.DataSource = dtInvRMGrid
    ' ''        grdInvRMGrid.DataBind()

    ' ''        Session("DT_JobStageGrid") = dtInvJobStage
    ' ''        grdInvJobStage.DataSource = dtInvJobStage
    ' ''        grdInvJobStage.DataBind()
    ' ''        sbUpdateRMInvGrid()
    ' ''        uplInvRMGrid.Update()

    ' ''    Catch ex As Exception
    ' ''        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    ' ''    End Try
    ' ''End Sub
End Class
