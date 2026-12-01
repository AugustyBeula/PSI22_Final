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
Imports System.Xml
Imports System.IO

Partial Class Stock_TN_Stock_Modification
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim strParam As String = ""
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("StockIndex") = 1
        Session("PurchaseIndex") = Nothing
        Session("SalesIndex") = Nothing
        Session("SerialIndex") = 17
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()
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
            specificRootName = "GD_StockModification"
           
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

            If Not Request.QueryString("id") Is Nothing Then
                hidSMNo.Value = Request.QueryString("id")
            Else
                hidSMNo.Value = "0"
            End If

            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            Session("sessionquery") = " SMM.branchid=" & Session("branchid") & " And SMM.Year=" & Session("FinYear")

            If Page.IsPostBack Then Exit Sub
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            If (Session("StkModflag") <> Nothing And hidSMNo.Value <> "0") Then
                hidmode.Value = Session("StkModflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("StkModflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

            hidfinyear.Value = Session("FinYear")
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "AsOndate", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtAsOnDate', ifFormat       :    'dd-M-y', button         :    'btnAsOndt', singleClick    :    false}); </SCRIPT>")

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            If Not Page.IsPostBack Then
                pnlPartNumber.Style.Add("display", "none")
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()
                M_pnlSerialNo.Style.Add("display", "none")
                M_upnlSerialNo.Update()

                chkAuthorized.Checked = True
                chkAuthorized.Enabled = False

                Session("SessStkModID") = Nothing
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_StockModification", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                astrSql.Add("SP_01221_S_BranchPurpose")
                astrNme.Add("BRPS")
                astrData.Add("")

                strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                astrSql.Add("USP_S_50084_BranchStockPoint")
                astrData.Add(strParam)
                astrNme.Add("StkPoint")


                Dim pn As TextBox = CType(ExecutiveSearch.FindControl("txtsearch"), TextBox)
                SetFocus(pn)
            End If

            ''User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            ''User Rights
            If hidSMNo.Value <> "0" And Session("StkModflag") <> Nothing Then
                astrData.Add(dbac.fn_concat("StockModificationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidSMNo.Value, 0))
                astrSql.Add("SP_01226_S_StockMod")
                astrNme.Add("STKM")
            End If

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                If Not Page.IsPostBack Then
                    Session("SessStkModID" + "_" + hidGID.Value) = Nothing
                    'If (ds.Tables("BRPS").Rows.Count > 0) Then
                    '    dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("BRPS"))
                    'End If
                    'Nathan Remove Stock Point

                    If (ds.Tables("StkPoint").Rows.Count > 0) Then
                        dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("StkPoint"))
                        If cboStockPoint.Items.Count > 2 Then
                            If Not IsDBNull(ds.Tables("StkPoint").Rows(0)("BranchID")) Then
                                Dim i As Integer = 0
                                For Each row As DataRow In ds.Tables("StkPoint").Rows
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
                        pnlStockPoint.Update()
                    End If

                    'Nathan Remove Stock Point
                    If (ds.Tables("BRPS1").Rows.Count > 0) Then
                        dbac.sb_SelectInAssign_SI(cbopurpose, "Name", "SMReasonID", ds.Tables("BRPS1"))
                    End If

                End If

                sb_Rights()

                If (Session("isSupervisor") = False) Then
                    If hidreateoverride.Value = 1 Then
                        divAuthorized.Disabled = False
                    Else
                        divAuthorized.Disabled = True
                    End If
                End If

                If hidSMNo.Value <> "0" And Session("StkModflag") <> Nothing Then
                    ExecutiveSearch.UsrCtrlEnabled = False
                    ExecutiveSearch.UsrCtrl_AcceptChanges()
                    divdate.Style("display") = "none"
                    If ds.Tables("STKM").Rows.Count > 0 Then

                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("No")) Then
                            If Session("FinYear") <> ds.Tables("STKM").Rows(0)("Year") Then
                                txtVNo.Text = ds.Tables("STKM").Rows(0)("No") & "/" & ds.Tables("STKM").Rows(0)("Year")
                            Else
                                txtVNo.Text = ds.Tables("STKM").Rows(0)("No")
                            End If
                            txtVNo.Enabled = False
                        End If

                        'If Not IsDBNull(ds.Tables("STKM").Rows(0)("BranchID")) Then
                        '    dbac.sb_SelectIn_AddList(cboBranch, ds.Tables("STKM").Rows(0)("BranchName"), ds.Tables("STKM").Rows(0)("BranchID"))
                        'End If

                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("Year")) Then
                            hidfinyear.Value = ds.Tables("STKM").Rows(0)("Year")
                        End If

                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("ExecutiveID")) Then
                            hidExecutiveid.Value = ds.Tables("STKM").Rows(0)("ExecutiveID")
                            ExecutiveSearch.UsrCtrlValue = ds.Tables("STKM").Rows(0)("ExecutiveID")
                            ExecutiveSearch.UsrCtrlText = (ds.Tables("STKM").Rows(0)("ExecutiveName"))
                            ExecutiveSearch.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("STKM").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("STKM").Rows(0)("Reference")
                        End If
                        'Nathan Remove Stock Point - 14-Oct-2008

                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("StockPointID")) Then
                            dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("STKM").Rows(0)("StockPoint"), ds.Tables("STKM").Rows(0)("StockPointID"))
                        End If

                        'Nathan Remove Stock Point - 14-Oct-2008
                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("AsOnDate")) Then
                            txtAsOnDate.Text = Format(ds.Tables("STKM").Rows(0)("AsOnDate"), "dd-MMM-yyyy")
                        End If


                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("SMReasonID")) Then
                            dbac.sb_SelectIn_AddList(cbopurpose, ds.Tables("STKM").Rows(0)("Purpose"), ds.Tables("STKM").Rows(0)("SMReasonID"))
                        End If

                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("Narration")) Then
                            txtNarration.Text = ds.Tables("STKM").Rows(0)("Narration")
                        End If


                        ' ''If Not IsDBNull(ds.Tables("STKM").Rows(0)("Authorized")) Then
                        ' ''    Dim bolAuthorized As Integer = ds.Tables("STKM").Rows(0)("Authorized")
                        ' ''    If bolAuthorized = "1" Then
                        ' ''        chkAuthorized.Checked = True
                        ' ''    Else
                        ' ''        chkAuthorized.Checked = False
                        ' ''    End If
                        ' ''End If

                        If chkAuthorized.Checked = True Then
                            chkAuthorized.Enabled = False
                            cbopurpose.Enabled = False
                            cboStockPoint.Enabled = False
                            txtNarration.Enabled = False
                            chkAuthorized.Style.Add("disabled", "table-cell")
                            'divdate.Disabled = True

                            Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                            btnUpdate.Disabled = True
                            Dim btnDelete As HtmlInputButton = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
                            btnDelete.Disabled = True
                        End If
                        btnSearch.Style("display") = "none"
                        btnnew.Style("display") = "none"

                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("Year")) Then
                            If ds.Tables("STKM").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("STKM").Rows(0)("BranchID")) Then
                            If ds.Tables("STKM").Rows(0)("BranchID") <> Session("BranchID") Then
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
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Try
            Me.THIRDLEVEL.gridFill()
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

            If (Session("isSupervisor") = False) Then
                If (arRights(8).ToLower = "y") Then
                    hidShowAllItems.Value = "1"
                Else
                    hidShowAllItems.Value = "0"
                End If
            Else
                hidShowAllItems.Value = "1"
            End If
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKMODIFICATION
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessStkMod" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessStkMod" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessStkMod" + "_" + hidGID.Value) = dt
            End If
            Session("SessStkModID" + "_" + hidGID.Value) = Nothing
            Session("StkModflag" + "_" + hidGID.Value) = Nothing

            Me.THIRDLEVEL.gridFill()
            hidmode.Value = "0"
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            lblQtyError.Text = ""
            pnlQtyErr.Update()
            cbopurpose.Enabled = True
            cboStockPoint.Enabled = True
            txtNarration.Enabled = True
            uplNarration.Update()
            ' ''chkAuthorized.Enabled = True
            ' ''chkAuthorized.Checked = False
            ' ''pnlAuthorized.Update()
            'divdate.Disabled = False
            'If hidStockModiClear.Value = "1" Then
            '    cboStockPoint.Items.Clear()
            '    cboStockPoint.DataSource = Nothing
            '    cboStockPoint.DataBind()
            '    'lblGridError.Text = ""
            '    pnlStockPoint.Update()
            '    cbopurpose.Enabled = True
            '    UpdatePanelSecond.Update()
            If hidSMNo.Value = "0" Or hidSMNo.Value = "" Then
                ScriptManager1.SetFocus(ExecutiveSearch.FindControl("txtsearch"))
            End If
            'End If
            'If hidStockModiClear.Value = "1" Then
            '    cboBranch.Enabled = True
            '    pnlBranch.Update()
            'End If
            'hidStockModiClear.Value = "0"

            HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("DT_STModificationSerialNoID" + "_" + hidGID.Value) = Nothing

            If Not (Session("DT_STModificationSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSno As DataTable
                dtSno = CType(Session("DT_STModificationSerialNo" + "_" + hidGID.Value), DataTable)
                dtSno.Rows.Clear()
                dtSno.AcceptChanges()
                Session("DT_STModificationSerialNo" + "_" + hidGID.Value) = dtSno
            End If
            grdSerialNo.DataSource = Nothing
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            If Not (Session("DT_STModificationSerialNo_Minus" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSno As DataTable
                dtSno = CType(Session("DT_STModificationSerialNo_Minus" + "_" + hidGID.Value), DataTable)
                dtSno.Rows.Clear()
                dtSno.AcceptChanges()
                Session("DT_STModificationSerialNo_Minus" + "_" + hidGID.Value) = dtSno
            End If
            M_grdSerialNo.DataSource = Nothing
            M_grdSerialNo.DataBind()
            M_pnlSerialNo.Style.Add("display", "none")
            M_lblQtyErrMsg.Text = ""
            M_upnlSerialNo.Update()

            If Not (Session("DT_STModifySNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dtSnoSummary As DataTable
                dtSnoSummary = CType(Session("DT_STModifySNoSummary" + "_" + hidGID.Value), DataTable)
                dtSnoSummary.Rows.Clear()
                dtSnoSummary.AcceptChanges()
                Session("DT_STModifySNoSummary" + "_" + hidGID.Value) = dtSnoSummary
            End If
            grdSNOSummary.DataSource = Nothing
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
            sb_SerialNoSessClear(sender, e)
            'Session("SeessReAssignProdIssue") = Nothing
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message()
        End Try
    End Sub
    Public Sub sbselection(ByVal sender As Object, ByVal e As EventArgs) Handles hid_StockPoint.ValueChanged
        'hidStockModiClear.Value = "0"
        'Dim strParam As String
        'Dim DSBranch As New DataSet
        'strParam = dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedValue, 0)
        'DSBranch = dbac.fn_sp_DataSetTblNm("SP_01229_S_StkPoint", strParam, "StkPoint")
        'If Not DSBranch Is Nothing Then
        '    If (DSBranch.Tables("StkPoint").Rows.Count > 0) Then
        '        dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", DSBranch.Tables("StkPoint"))
        '        pnlStockPoint.Update()
        '    End If
        '    'If hidStockModiClear.Value = "1" Then
        '    'cboBranch.Enabled = False
        '    'pnlBranch.Update()
        '    'End If
        'End If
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

    Protected Sub m_grdSerialNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles M_grdSerialNo.RowCommand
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

    Protected Sub grdSerialNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdSerialNo.RowDeleting
        Try
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub M_grdSerialNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles M_grdSerialNo.RowDeleting
        Try
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub sb_SerialNoSessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSerialSessClear.ValueChanged
        Dim dts As New DataTable
        If Not (HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            dts = CType(HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + hidGID.Value), DataTable)
            dts.Rows.Clear()
            dts.AcceptChanges()
            HttpContext.Current.Session("DT_STModificationSerialNo" + "_" + hidGID.Value) = dts
        End If
        grdSerialNo.DataSource = dts
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()

        Dim dtClear As New DataTable
        If Not (HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + hidGID.Value) Is Nothing) Then
            dtClear = CType(HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + hidGID.Value), DataTable)
            dtClear.Rows.Clear()
            dtClear.AcceptChanges()
            HttpContext.Current.Session("DT_STModificationSerialNo_Minus" + "_" + hidGID.Value) = dtClear
        End If
        M_grdSerialNo.DataSource = dtClear
        M_grdSerialNo.DataBind()
        M_pnlSerialNo.Style.Add("display", "none")
        M_upnlSerialNo.Update()
    End Sub

    Protected Sub Page_LoadComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LoadComplete
        Try

            Dim dtItem As New DataTable
            Dim dtSummary As New DataTable
            Dim dtSerialNo As New DataTable
            dtItem = CType(Session("SessStkMod" + "_" + hidGID.Value), DataTable)
            ' ''Session("STModificationSummaryDelFlag") = Nothing

            If Not dtItem Is Nothing Then
                Dim drSno() As DataRow
                drSno = dbac.fn_UpdateDetail_Dt_X(dtItem)

                If drSno.Length <= 0 Then
                    dtSummary = CType(Session("DT_STModifySNoSummary" + "_" + hidGID.Value), DataTable)
                    If Not dtSummary Is Nothing Then
                        dtSummary.Rows.Clear()
                        dtSummary.AcceptChanges()
                    End If
                    Session("DT_STModifySNoSummary" + "_" + hidGID.Value) = dtSummary
                    Session("STModificationSummaryDelFlag" + "_" + hidGID.Value) = Nothing
                    Session("DT_STModificationSerialNoID" + "_" + hidGID.Value) = Nothing
                    upnlSerialNo.Update()
                End If
            Else
                dtSummary = CType(Session("DT_STModifySNoSummary" + "_" + hidGID.Value), DataTable)
                If Not dtSummary Is Nothing Then
                    dtSummary.Rows.Clear()
                    dtSummary.AcceptChanges()
                End If
                Session("DT_STModifySNoSummary" + "_" + hidGID.Value) = dtSummary
                Session("STModificationSummaryDelFlag" + "_" + hidGID.Value) = Nothing
                Session("DT_STModificationSerialNoID" + "_" + hidGID.Value) = Nothing
                upnlSerialNo.Update()
            End If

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
            HttpContext.Current.Session("STModificationSummaryDelFlag" + "_" + hidGID.Value) = Nothing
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
    Public Sub Stkclear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSTkClear.ValueChanged
        Dim strparam As String = ""
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList
        strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        ArSQL.Add("USP_S_50084_BranchStockPoint")
        ArTblNm.Add("StockPoint")
        ArParam.Add(strparam)
        Dim ds1 As New DataSet
        ds1 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds1.Tables("StockPoint"))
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
                        pnlStockPoint.Update()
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
