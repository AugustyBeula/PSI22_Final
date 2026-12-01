Imports System.Data
Imports System.Xml
Imports System.IO

Partial Class Service_TN_GoodsReceivedNote
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Public ds As New DataSet
    Dim lngsearchlist As New SearchList
    Dim odtSummaryGrid As New DataTable
    Dim dtSnoSummary As New DataTable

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
            cboReceivedType.Attributes.Add("onchange", "cboReceivedTypeChange();")
            If cboReceivedType.SelectedValue = 2 Then
                cboStockPoint.SelectedValue = "-1"

            End If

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
            specificRootName = "GD_GoodsReceivedNote"    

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


            If Page.IsPostBack Then Exit Sub

            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmFinishedGoodsNotes")
            pnlLastVoucherNo.Update()

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Date", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")

            Session("sessionquery") = " tmFGN.branchid=" & Session("branchid") & " and tmFGN.year=" & Session("Finyear")

            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("ServiceIndex") = 14

            txtVNo.Enabled = False

            If (Not Request.QueryString("id") Is Nothing) Then
                hidID.Value = Request.QueryString("id").ToString()
                Session("FGNflag") = 1
            Else
                hidID.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("FGNflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("FGNflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("FGNflag") = 1
            End If

            If Not Page.IsPostBack Then
                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
                hidyear.Value = Session("FinYear")
                hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

                If (Session("isSupervisor") = False) Then
                    hidSupervisor.Value = 0
                Else
                    hidSupervisor.Value = 1
                End If

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""

                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_GoodsReceivedNote", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

                'Govind
                sbSnoSummary()

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("StockPoint")
                ArParam.Add(strparam)
               
                'strparam = ""
                'strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                'ArSQL.Add("sp_00892_s_Executive")
                'ArTblNm.Add("Employee")
                'ArParam.Add(strparam)

                If Request.QueryString("id") <> 0 And Session("FGNflag") <> Nothing Then
                    strparam = ""
                    strparam = dbac.fn_concat("FGNID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("SP_10519_S_FinishedGoodsNotes")
                    ArParam.Add(strparam)
                    ArTblNm.Add("FGNDetails")
                End If
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
              
                If Not ds Is Nothing Then
                    sb_Rights()
                    dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))

                    Me.ClientScript.RegisterStartupScript(Me.GetType, "cboStockPoint", "<script language='javascript'>fnValidateReceivedBy();</script>")

                    If cboStockPoint.Items.Count > 2 Then
                        If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                            Dim i As Integer = 0
                            For Each row As DataRow In ds.Tables("StockPoint").Rows
                                Dim SID As Integer = CInt(row("BranchID"))
                                i += 1
                                If SID > 0 Then
                                    cboStockPoint.SelectedIndex = i
                                    HidSTkClear.Value = i
                                    Exit For
                                End If
                            Next
                        End If
                    Else
                        cboStockPoint.SelectedIndex = "1"

                    End If
                    '     pnlstockpoint.Update()
                    ' dbac.sb_SelectInAssign_SI(cboReceivedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    If Request.QueryString("id") <> 0 Then
                        If ds.Tables("FGNDetails").Rows.Count > 0 Then
                            'Indumathi
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            If hidyear.Value = ds.Tables("FGNDetails").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("VNO")) Then
                                    txtVNo.Text = ds.Tables("FGNDetails").Rows(0)("VNO")
                                    txtVNo.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("VNO")) Then
                                    txtVNo.Text = ds.Tables("FGNDetails").Rows(0)("VNO") & "/" & ds.Tables("FGNDetails").Rows(0)("Year")
                                    txtVNo.Enabled = False
                                End If
                            End If

                            ' ''If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("ReceivedBy")) Then
                            ' ''    usrctrlReceivedBy.UsrCtrlText = ds.Tables("FGNDetails").Rows(0)("ReceivedBy")
                            ' ''    usrctrlReceivedBy.UsrCtrlValue = ds.Tables("FGNDetails").Rows(0)("ReceivedByID")
                            ' ''    usrctrlReceivedBy.UsrCtrl_AcceptChanges()
                            ' ''End If
                            If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("Date")) Then
                                txtreqdt.Text = ds.Tables("FGNDetails").Rows(0)("Date")
                            End If


                            If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("Remarks")) Then
                                txtRemarks.Text = RepNull(ds.Tables("FGNDetails").Rows(0)("Remarks"))
                            End If

                            If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("StockPoint")) Then
                                cboStockPoint.SelectedValue = ds.Tables("FGNDetails").Rows(0)("StockPoint")
                                cboStockPoint.Enabled = False
                                ' pnlstockpoint.Update()
                            End If

                            If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("ReceivedType")) Then
                                cboReceivedType.SelectedValue = ds.Tables("FGNDetails").Rows(0)("ReceivedType")
                                cboReceivedType.Enabled = False
                                If cboReceivedType.SelectedValue = 2 Then
                                    cboStockPoint.Style.Add("Display", "None")
                                    lblStockPoint.Style.Add("Display", "None")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("ReceivedBy")) Then
                                usrctrlReceivedBy.UsrCtrlText = ds.Tables("FGNDetails").Rows(0)("ReceivedBy")
                                usrctrlReceivedBy.UsrCtrlValue = ds.Tables("FGNDetails").Rows(0)("ReceivedByID")
                                usrctrlReceivedBy.UsrCtrl_AcceptChanges()
                                uplReceivedby.Update()
                            End If

                            If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("Year")) Then
                                If ds.Tables("FGNDetails").Rows(0)("Year") <> Session("FinYear") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("FGNDetails").Rows(0)("BranchID")) Then
                                If ds.Tables("FGNDetails").Rows(0)("BranchID") <> Session("BranchID") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                            If ds.Tables("FGNDetails2").Rows.Count > 0 Then
                                If IsDBNull(ds.Tables("FGNDetails2").Rows(0)("AllowDeletion")) = 1 Then
                                    Dim btnDelete As HtmlInputButton = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    btnDelete.Disabled = True
                                End If
                            End If

                        End If
                    End If
                End If
                sbAddSummaryGridCols()
                ScriptManager1.SetFocus(cboReceivedType)

                
                'Indumathi
                'Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
                'btnPrint.Style.Add("display", "None")
            End If
        Catch ex As Exception
            CType(AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Sub sbAddSummaryGridCols()
        With odtSummaryGrid
            .Columns.Add("JobID")
            .Columns.Add("JobNo")
            .Columns.Add("JobDetID")
            .Columns.Add("PartNumber")
            .Columns.Add("ItemId")
            .Columns.Add("Item")
            .Columns.Add("StageID")
            .Columns.Add("Stage")
            .Columns.Add("Qty")
            .Columns.Add("Pack")
            .Columns.Add("UOM")
            .AcceptChanges()
        End With
        Session("DT_GRN_SummaryGrid" + "_" + hidGID.Value) = odtSummaryGrid
    End Sub
    'Govind 01-Mar-2011
    Private Sub sbSnoSummary()
        With dtSnoSummary
            .Columns.Add("PartNumber")
            .Columns.Add("VoucherSerialID")
            .Columns.Add("VoucherDetailID")
            .Columns.Add("VoucherID")
            .Columns.Add("VoucherLineID")
            .Columns.Add("ItemID")
            .Columns.Add("SerialNo")
            .Columns.Add("Quantity")
            .Columns.Add("HSerialID")
            .Columns.Add("AllowDeletion")
            .Columns.Add("ICURRENT_AMD")
            .Columns.Add("RowNo")
            .AcceptChanges()
        End With
        Session("DT_GRNSnoSummary" + "_" + hidGID.Value) = dtSnoSummary
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GOODSRECEIVEDNOTE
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
            Dim btnAdd As HtmlInputButton
            Dim btnMod As HtmlInputButton
            Dim btnDel As HtmlInputButton
            Dim btnReport As HtmlInputButton

            btnAdd = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
            btnMod = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnDel = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            btnReport = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)

            If (arRights(0).ToLower = "y") Then
                btnAdd.Style.Add("Display", "table-cell")
            Else
                btnAdd.Style.Add("Display", "none")
            End If

            If (arRights(1).ToLower = "y") Then
                btnMod.Style.Add("Display", "table-cell")
            Else
                btnMod.Style.Add("Display", "none")
            End If

            If (arRights(2).ToLower = "y") Then
                btnDel.Style.Add("Display", "table-cell")
            Else
                btnDel.Style.Add("Display", "none")
            End If

            'If (arRights(3).ToLower = "y") Then
            '    btnMod.Style.Add("Display", "table-cell")
            'Else
            '    btnMod.Style.Add("Display", "none")
            'End If

            If (arRights(4).ToLower = "y") Then
                btnReport.Style.Add("Display", "table-cell")
            Else
                btnReport.Style.Add("Display", "none")
            End If

            If (arRights(5).ToLower = "y") Then
                hidqtyoverride.Value = "1"
            Else
                hidqtyoverride.Value = "0"
            End If

            If strDateRights = UCase("Y") Then
                divdt.Style.Add("display", "table-cell")
            Else
                divdt.Style.Add("display", "none")
            End If

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub sessionclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSessclr.ValueChanged
        Try
            

            usrctrlReceivedBy.UsrCtrlText = ""
            usrctrlReceivedBy.UsrCtrlValue = ""
            usrctrlReceivedBy.UsrCtrl_AcceptChanges()


            If Not Session("SessGRN" + "_" + hidGID.Value) Is Nothing Then
                Dim dt As DataTable
                dt = CType(Session("SessGRN" + "_" + hidGID.Value), DataTable)
                dt.Clear()
                dt.AcceptChanges()
                Session("SessGRN" + "_" + hidGID.Value) = dt
            End If

            If Not Session("DT_GRN_SummaryGrid" + "_" + hidGID.Value) Is Nothing Then
                Dim dtSummary As DataTable
                dtSummary = CType(Session("DT_GRN_SummaryGrid" + "_" + hidGID.Value), DataTable)
                dtSummary.Clear()
                Session("DT_GRN_SummaryGrid" + "_" + hidGID.Value) = dtSummary
            End If
            grdSummaryGrid.DataSource = Session("DT_GRN_SummaryGrid" + "_" + hidGID.Value)
            grdSummaryGrid.DataBind()
            pnlSummaryGrid.Update()

            Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) = Nothing

            If Not Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) Is Nothing Then
                Dim dtSnoSummary As DataTable
                dtSnoSummary = CType(Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value), DataTable)
                dtSnoSummary.Rows.Clear()
                dtSnoSummary.AcceptChanges()
                Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
            End If
            grdSNOSummary.DataSource = Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value)
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()

            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmFinishedGoodsNotes")
            pnlLastVoucherNo.Update()

            THIRDLEVEL.gridFill()
            THIRDLEVEL.sb_ctrlEnable()
            If cboStockPoint.Items.Count > 2 Then
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("StockPoint")
                ArParam.Add(strparam)
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds.Tables("StockPoint").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            cboStockPoint.SelectedIndex = i
                            cboStockPoint.Attributes.Add("Display", "Table-Cell")
                            ' pnlstockpoint.Update()
                            Exit For
                        End If
                    Next
                End If
            Else
                cboStockPoint.SelectedIndex = "1"
                cboStockPoint.Attributes.Add("Display", "Table-Cell")
                '    pnlstockpoint.Update()
                '  pnlstockpoint.Update()
            End If

            '     ScriptManager1.SetFocus(cboStockPoint)

            'pnlRightsUsrCtrl.Update()
        Catch ex As Exception
            CType(AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function

    Protected Sub sb_cboclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidcboReceivedType.ValueChanged
        Try
            '   Dim obj As Object
            If hidID.Value = "0" Or hidID.Value = "" Then

                Dim dt As System.Data.DataTable
                'HttpContext.Current.Session("purreceipttflag") = Nothing
                If Not (Session("SessGRN" + "_" + hidGID.Value) Is Nothing) Then
                    dt = CType(Session("SessGRN" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessGRN" + "_" + hidGID.Value) = dt
                End If
                Me.THIRDLEVEL.gridFill()

            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

End Class
