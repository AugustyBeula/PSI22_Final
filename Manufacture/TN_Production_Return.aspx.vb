'Imports System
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

Partial Class Service_TN_Production_Return
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Shared ds As New DataSet
    Dim lngsearchlist As New SearchList
    Dim ProductionIssuesService As New ProductionReturnService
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

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim speRootIdOther As String
            Dim specificRootName As String
            Dim specificLbr As String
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

            specificRootName = "GD_ProductionReturn"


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

            Session("ManufacturIndex") = 5
            If Page.IsPostBack Then Exit Sub

            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmProductionReturns")
            pnlLastVoucherNo.Update()
            Me.ClientScript.RegisterStartupScript(Me.GetType, "SIDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Session("sessionquery") = " tmPISP.branchid=" & Session("branchid") & " and tmPISP.year=" & Session("Finyear")

            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("ManufacturIndex") = 5

            txtVNo.Enabled = False

            If (Not Request.QueryString("id") Is Nothing) Then

                usrctrlIssueNo.UsrCtrlValue = Request.QueryString("id").ToString()
                usrctrlIssueNo.UsrCtrl_AcceptChanges()

                hidspiss.Value = Request.QueryString("id").ToString()
                Session("ProdReturnflag") = 1 'shan After Refersh View the Detail in Update mode
            Else
                hidspiss.Value = 0
            End If

            If Not Request.QueryString("ItemId") Is Nothing Then
                hid_ItemId.Value = Request.QueryString("ItemId")
            Else
                hid_ItemId.Value = 0
            End If

            If (Not Request.QueryString("jobval") Is Nothing) Then
                HidPopUp.Value = Request.QueryString("jobval").ToString()
            Else
                HidPopUp.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("ProdReturnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("ProdReturnflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("ProdReturnflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")
            'lblShift.Style.Add("display", "none")
            'lblResource.Style.Add("display", "none")
            'lblStage.Style.Add("display", "none")
            'lblAgainst.Style.Add("display", "none")

            If Not Page.IsPostBack Then
                'Me.RegisterStartupScript("Laod1", "<script language=javascript> fnIssueAgainst()</script>")
                'chkShowAll.Attributes.Add("onclick", "ShowAddbtn()")
                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
                hidyear.Value = Session("FinYear")
                hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

                HttpContext.Current.Session("SessProductRtnID" + "_" + hidGID.Value) = Nothing

                ScriptManager1.SetFocus(cboStockPoint)
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_ProductionReturn", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                'cboIssueAgainst.SelectedValue = 1
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("StockPoint")
                ArParam.Add(strparam)

                strparam = ""
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("sp_00892_s_Executive")
                ArTblNm.Add("Employee")
                ArParam.Add(strparam)

                'strparam = ""
                'strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 40009, 0) '40009 is Key Value Passed Statically
                'ArSQL.Add("SP_10407_S_ShiftResourceStage")
                'ArTblNm.Add("ShiftValue")
                'ArParam.Add(strparam)

                'strparam = ""
                'strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 40010, 0) '40010 is Key Value Passed Statically
                'ArSQL.Add("SP_10407_S_ShiftResourceStage")
                'ArTblNm.Add("ResourceValue")
                'ArParam.Add(strparam)

                'strparam = ""
                'strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 40011, 0) '40011 is Key Value Passed Statically
                'ArSQL.Add("SP_10407_S_ShiftResourceStage")
                'ArTblNm.Add("StageValue")
                'ArParam.Add(strparam)

                'strparam = ""
                'strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                'ArSQL.Add("SP_10408_S_Stage")
                'ArTblNm.Add("Stage")
                'ArParam.Add(strparam)

                'strparam = ""
                'strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                'ArSQL.Add("SP_10409_S_Shifts")
                'ArTblNm.Add("Shifts")
                'ArParam.Add(strparam)

                'strparam = ""
                'strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                'ArSQL.Add("SP_10410_S_Resources")
                'ArTblNm.Add("Resource")
                'ArParam.Add(strparam)


                'strparam = ""
                'strparam = dbac.fn_concat("DefaultValueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 11, 0)
                'ArSQL.Add("SP_10421_S_DefaultValue")
                'ArTblNm.Add("Def_Iss")
                'ArParam.Add(strparam)

                'strparam = ""
                'strparam = dbac.fn_concat("DefaultValueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 12, 0)
                'ArSQL.Add("SP_10421_S_DefaultValue")
                'ArTblNm.Add("Def_Received")
                'ArParam.Add(strparam)

                If Request.QueryString("id") <> 0 And Session("ProdReturnflag") <> Nothing Then
                    strparam = ""
                    strparam = dbac.fn_concat("ProductionReturnId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("SP_10810_S_ProdReturnDetails")
                    ArParam.Add(strparam)
                    ArTblNm.Add("SID")

                    strparam = ""
                    strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsItems, 0)
                    ArSQL.Add("SP_10423_JobCardVsItems")
                    ArTblNm.Add("aOptions")
                    ArParam.Add(strparam)

                End If

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()

                    dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                    dbac.sb_SelectInAssign_SI(cboReturnedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    dbac.sb_SelectInAssign_SI(cboReceivedBy, "Name", "ExecutiveID", ds.Tables("Employee"))

                    'dbac.sb_SelectInAssign_SI(cboShift, "Name", "ShiftID", ds.Tables("Shifts"))
                    'dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", ds.Tables("Stage"))
                    'dbac.sb_SelectInAssign_SI(cboResource, "Name", "ResourceID", ds.Tables("Resource"))

                    'If LCase(ds.Tables("ShiftValue").Rows(0)("Value")) = "yes" Then
                    '    lblShift.Style.Add("display", "table-cell")
                    '    cboShift.Style.Add("display", "table-cell")
                    'Else
                    '    lblShift.Style.Add("display", "none")
                    '    cboShift.Style.Add("display", "none")
                    'End If

                    'If LCase(ds.Tables("StageValue").Rows(0)("Value")) = "yes" Then
                    '    lblStage.Style.Add("display", "table-cell")
                    '    cboStage.Style.Add("display", "table-cell")
                    'Else
                    '    lblStage.Style.Add("display", "none")
                    '    cboStage.Style.Add("display", "none")
                    'End If

                    'If LCase(ds.Tables("ResourceValue").Rows(0)("Value")) = "yes" Then
                    '    lblResource.Style.Add("display", "table-cell")
                    '    cboResource.Style.Add("display", "table-cell")
                    'Else
                    '    lblResource.Style.Add("display", "none")
                    '    cboResource.Style.Add("display", "none")
                    'End If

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

                    'If ds.Tables("Def_Iss").Rows(0)("DefaultValue") = 0 Then
                    '    If cboReturnedBy.Items.Count = 2 Then
                    '        cboReturnedBy.SelectedIndex = "1"
                    '    Else
                    '        cboReturnedBy.SelectedIndex = "0"
                    '    End If
                    'Else
                    '    If cboReturnedBy.Items.Count > 0 Then
                    '        If Not cboReturnedBy.Items.FindByValue(ds.Tables("Def_Iss").Rows(0)("DefaultValue")) Is Nothing Then
                    '            cboReturnedBy.SelectedValue = ds.Tables("Def_Iss").Rows(0)("DefaultValue")
                    '        Else
                    '            If cboReturnedBy.Items.Count = 2 Then
                    '                cboReturnedBy.SelectedIndex = "1"
                    '            Else
                    '                cboReturnedBy.SelectedIndex = "0"
                    '            End If
                    '        End If
                    '    End If
                    'End If


                    'If ds.Tables("Def_Received").Rows(0)("DefaultValue") = 0 Then
                    '    If cboReceivedBy.Items.Count = 2 Then
                    '        cboReceivedBy.SelectedIndex = "1"
                    '    Else
                    '        cboReceivedBy.SelectedIndex = "0"
                    '    End If
                    'Else
                    '    If cboReceivedBy.Items.Count > 0 Then
                    '        If Not cboReceivedBy.Items.FindByValue(ds.Tables("Def_Received").Rows(0)("DefaultValue")) Is Nothing Then
                    '            cboReceivedBy.SelectedValue = ds.Tables("Def_Received").Rows(0)("DefaultValue")
                    '        Else
                    '            If cboReceivedBy.Items.Count = 2 Then
                    '                cboReceivedBy.SelectedIndex = "1"
                    '            Else
                    '                cboReceivedBy.SelectedIndex = "0"
                    '            End If
                    '        End If

                    '    End If

                    'End If

                    If Request.QueryString("id") <> 0 Then
                        If (ds.Tables("SID").Rows.Count > 0) Then
                            'divjobno.Style.Add("display", "none")
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            'lblShift.Style.Add("display", "table-cell")
                            'lblResource.Style.Add("display", "table-cell")
                            'lblStage.Style.Add("display", "table-cell")
                            'lblAgainst.Style.Add("display", "table-cell")

                            If LCase(ds.Tables("aOPtions").Rows(0)("Value")) = "one" Then
                                grdJobDetails.DataSource = ds.Tables("SID2")
                                grdJobDetails.DataBind()
                                upnlGrdJobDet.Update()
                            End If

                            If hidyear.Value = ds.Tables("SID").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("SID").Rows(0)("No")) Then
                                    txtVNo.Text = ds.Tables("SID").Rows(0)("No")
                                    txtVNo.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("SID").Rows(0)("No")) Then
                                    txtVNo.Text = ds.Tables("SID").Rows(0)("No") & "/" & ds.Tables("SID").Rows(0)("Year")
                                    txtVNo.Enabled = False
                                End If
                            End If

                            'If ds.Tables("SID").Rows(0)("Against") = 0 Then
                            'divjobno.Style.Add("display", "none")
                            'ElseIf ds.Tables("SID").Rows(0)("Against") = 1 Then
                            'divjobno.Style.Add("display", "table-cell")
                            If hidyear.Value = ds.Tables("SID").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("SID").Rows(0)("IssNo")) Then
                                    usrctrlIssueNo.UsrCtrlText = ds.Tables("SID").Rows(0)("IssNo")
                                    usrctrlIssueNo.UsrCtrlValue = ds.Tables("SID1").Rows(0)("ProductionIssueID")
                                    usrctrlIssueNo.UsrCtrlEnabled = False
                                    usrctrlIssueNo.UsrCtrl_AcceptChanges()
                                    hidjobno.Value = ds.Tables("SID").Rows(0)("IssNo")
                                    hidjobid.Value = ds.Tables("SID1").Rows(0)("ProductionIssueID")
                                    hid_JobDate.Value = ds.Tables("SID1").Rows(0)("JobDate")
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("SID").Rows(0)("IssNo")) Then
                                    usrctrlIssueNo.UsrCtrlText = ds.Tables("SID").Rows(0)("IssNo") & "/" & ds.Tables("SID").Rows(0)("Year")
                                    usrctrlIssueNo.UsrCtrlValue = ds.Tables("SID1").Rows(0)("ProductionIssueID")
                                    usrctrlIssueNo.UsrCtrlEnabled = False
                                    usrctrlIssueNo.UsrCtrl_AcceptChanges()
                                    hidjobno.Value = ds.Tables("SID").Rows(0)("IssNo") & "/" & ds.Tables("SID").Rows(0)("Year")
                                    hidjobid.Value = ds.Tables("SID1").Rows(0)("ProductionIssueID")
                                    hid_JobDate.Value = ds.Tables("SID1").Rows(0)("JobDate")
                                End If
                            End If
                            'If Not IsDBNull(ds.Tables("SID1").Rows(0)("JobStatus")) Then
                            '    If ds.Tables("SID").Rows(0)("Against") = 1 And ds.Tables("SID1").Rows(0)("JobStatus") = 1 Then
                            '        Me.RegisterStartupScript("Clear", "<script language=javascript>fnJobclear()</script>")
                            '    End If
                            'End If

                            'End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("SID").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Date")) Then
                                txtreqdt.Text = ds.Tables("SID").Rows(0)("Date")
                                'hidDate.Value = ds.Tables("SID").Rows(0)("Date")
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Remarks")) Then
                                txtRemarks.Text = ds.Tables("SID").Rows(0)("Remarks")
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Returned_ExecutiveID")) Then
                                cboReturnedBy.SelectedValue = ds.Tables("SID").Rows(0)("Returned_ExecutiveID")
                            End If


                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Received_ExecutiveID")) Then
                                cboReceivedBy.SelectedValue = ds.Tables("SID").Rows(0)("Received_ExecutiveID")
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("StockPointID")) Then
                                dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("SID").Rows(0)("StockPointName"), ds.Tables("SID").Rows(0)("StockPointID"))
                                'cboStockPoint.SelectedValue = ds.Tables("SID").Rows(0)("StockPointID")
                                cboStockPoint.Enabled = False
                                pnlstockpoint.Update()
                            End If

                            'If Not IsDBNull(ds.Tables("SID").Rows(0)("AgainstValue")) Then
                            '    If ds.Tables("SID").Rows(0)("AgainstValue") = 0 Then
                            '        'lblResource.Style.Add("display", "none")
                            '        lblShift.Style.Add("display", "none")
                            '        lblStage.Style.Add("display", "none")
                            '    Else
                            '        lblResource.Style.Add("display", "table-cell")
                            '        lblShift.Style.Add("display", "table-cell")
                            '        lblStage.Style.Add("display", "table-cell")
                            '    End If
                            'End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("RESOURCE")) Then
                                lblResource1.Text = ds.Tables("SID").Rows(0)("RESOURCE")
                                UpdatepanelResource.Update()
                            End If
                            If Not IsDBNull(ds.Tables("SID").Rows(0)("STAGE")) Then
                                lblStage1.Text = ds.Tables("SID").Rows(0)("STAGE")
                                UpdatepanelStage.Update()
                            End If
                            If Not IsDBNull(ds.Tables("SID").Rows(0)("SHIFT")) Then
                                lblShift1.Text = ds.Tables("SID").Rows(0)("SHIFT")
                                UpdatepanelShift.Update()
                            End If
                            If Not IsDBNull(ds.Tables("SID").Rows(0)("REMARKS")) Then
                                txtRemarks.Text = ds.Tables("SID").Rows(0)("REMARKS")
                                UpdatepanelRemark.Update()
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("AGAINST")) Then
                                lblAgainst1.Text = ds.Tables("SID").Rows(0)("AGAINST")
                            End If
                           

                            'If Not IsDBNull(ds.Tables("SID").Rows(0)("Against")) Then
                            '    cboIssueAgainst.SelectedValue = ds.Tables("SID").Rows(0)("Against")
                            '    cboIssueAgainst.Enabled = False
                            '    pnlIssueAgainst.Update()
                            'End If

                            'If Not IsDBNull(ds.Tables("SID").Rows(0)("ResourceID")) Then
                            '    cboResource.SelectedValue = ds.Tables("SID").Rows(0)("ResourceID")
                            '    cboResource.Enabled = True
                            '    pnlResource.Update()
                            'End If

                            'If Not IsDBNull(ds.Tables("SID").Rows(0)("StageID")) Then
                            '    cboStage.SelectedValue = ds.Tables("SID").Rows(0)("StageID")
                            '    cboStage.Enabled = True
                            'End If

                            'If Not IsDBNull(ds.Tables("SID").Rows(0)("ShiftID")) Then
                            '    cboShift.SelectedValue = ds.Tables("SID").Rows(0)("ShiftID")
                            '    cboShift.Enabled = True
                            'End If

                            'Dim intIndex As Integer
                            'Dim btnDelete As HtmlInputButton
                            'btnDelete = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                            'For intIndex = 0 To ds.Tables("SID1").Rows.Count - 1 '(0)("ProductionReturn_Quantity")
                            '    If ds.Tables("SID1").Rows(intIndex)("ProductionReturn_Quantity") > 0 Then
                            '        btnDelete.Disabled = True
                            '        Exit For
                            '    End If
                            'Next


                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Year")) Then
                                If ds.Tables("SID").Rows(0)("Year") <> Session("FinYear") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("BranchID")) Then
                                If ds.Tables("SID").Rows(0)("BranchID") <> Session("BranchID") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                        End If
                    End If 'row count
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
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

            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If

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
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            If hidspiss.Value = 0 Then

                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

                If Not (Session("SessProductionRtn" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As DataTable
                    dt = CType(Session("SessProductionRtn" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessProductionRtn" + "_" + hidGID.Value) = dt
                    grdJobDetails.Style.Add("display", "none")
                    upnlGrdJobDet.Update()
                End If

                Me.THIRDLEVEL.gridFill()
                THIRDLEVEL.sb_ctrlEnable()
                hidmode.Value = "0"
                HidPopUp.Value = 0
                hid_ItemId.Value = 0
                ScriptManager1.SetFocus(cboStockPoint)
                UpdatePanelCtrl.Update()

                '
                UpdatePanelSecond.Update()

               
                'If cboIssuedBy.Items.Count = 2 Then
                '    cboIssuedBy.SelectedIndex = "1"
                '    pnlIssuedBy.Update()
                'End If

                'If cboReceivedBy.Items.Count = 2 Then
                '    cboReceivedBy.SelectedIndex = "1"
                '    pnlReceivedBy.Update()
                'End If


                'If ds.Tables("Def_Iss").Rows(0)("DefaultValue") = 0 Then
                '    If cboReturnedBy.Items.Count = 2 Then
                '        cboReturnedBy.SelectedIndex = "1"
                '    Else
                '        cboReturnedBy.SelectedIndex = "0"
                '    End If
                'Else
                '    If cboReturnedBy.Items.Count > 0 Then
                '        If Not cboReturnedBy.Items.FindByValue(ds.Tables("Def_Iss").Rows(0)("DefaultValue")) Is Nothing Then
                '            cboReturnedBy.SelectedValue = ds.Tables("Def_Iss").Rows(0)("DefaultValue")
                '            pnlReturnedBy.Update()
                '        Else
                '            If cboReturnedBy.Items.Count = 2 Then
                '                cboReturnedBy.SelectedIndex = "1"
                '            Else
                '                cboReturnedBy.SelectedIndex = "0"
                '            End If
                '        End If
                '    End If
                'End If


                'If ds.Tables("Def_Received").Rows(0)("DefaultValue") = 0 Then
                '    If cboReceivedBy.Items.Count = 2 Then
                '        cboReceivedBy.SelectedIndex = "1"
                '    Else
                '        cboReceivedBy.SelectedIndex = "0"
                '    End If
                'Else
                '    If cboReceivedBy.Items.Count > 0 Then
                '        If Not cboReceivedBy.Items.FindByValue(ds.Tables("Def_Received").Rows(0)("DefaultValue")) Is Nothing Then
                '            cboReceivedBy.SelectedValue = ds.Tables("Def_Received").Rows(0)("DefaultValue")
                '            pnlReceivedBy.Update()
                '        Else
                '            If cboReceivedBy.Items.Count = 2 Then
                '                cboReceivedBy.SelectedIndex = "1"
                '            Else
                '                cboReceivedBy.SelectedIndex = "0"
                '            End If
                '        End If
                '    End If

                'End If

                If cboStockPoint.Items.Count > 2 Then
                    If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                        Dim i As Integer = 0
                        For Each row As DataRow In ds.Tables("StockPoint").Rows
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
                'cboShift.SelectedValue = -1
                pnlShift.Update()
                'cboStage.SelectedValue = -1
                pnlStage.Update()
                'cboResource.SelectedValue = -1
                pnlResource.Update()
                cboStockPoint.Enabled = True
                pnlstockpoint.Update()
                'cboIssueAgainst.Enabled = True
                'pnlIssueAgainst.Update()
                'chkShowAll.Checked = False
                lblAgainst1.Text = ""
                lblResource1.Text = ""
                lblShift1.Text = ""
                lblStage1.Text = ""
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub FillJobItems(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillInfo.ValueChanged
        Dim ds As DataSet
        Dim dsgrdJobDet As New DataSet
        Dim strParam As String
        Dim strGrdItemDet As String
        Dim strLastPartNumber As String = ""
        Dim ArSQL As New ArrayList()
        Dim ArTblNm As New ArrayList()
        Dim ArParam As New ArrayList()

        Dim dtAutoFill As DataTable = CType(HttpContext.Current.Session("SessProductionRtn" + "_" + hidGID.Value), DataTable)

        Try


            strParam = dbac.fn_concat("ProductionIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
            strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10805_S_IssHdData", strParam, "IssHdData")
            usrctrlIssueNo.UsrCtrlText = hidjobno.Value
            usrctrlIssueNo.UsrCtrlValue = hidjobid.Value
            usrctrlIssueNo.UsrCtrl_AcceptChanges()

            If Not ds Is Nothing Then
                If ds.Tables("IssHdData").Rows.Count > 0 Then
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("REFERENCE")) Then
                        txtReference.Text = ds.Tables("IssHdData").Rows(0)("REFERENCE")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("AgainstValue")) Then
                        lblAgainst1.Text = ds.Tables("IssHdData").Rows(0)("AGAINST")
                        'lblAgainst.Style.Add("display", "table-cell")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("STOCKPOINT")) Then
                        cboStockPoint.SelectedValue = ds.Tables("IssHdData").Rows(0)("STOCKPOINT")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("RESOURCE")) Then
                        lblResource1.Text = ds.Tables("IssHdData").Rows(0)("RESOURCE")
                        'lblResource.Style.Add("display", "table-cell")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("STAGE")) Then
                        lblStage1.Text = ds.Tables("IssHdData").Rows(0)("STAGE")
                        'lblStage.Style.Add("display", "table-cell")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("SHIFT")) Then
                        lblStage1.Text = ds.Tables("IssHdData").Rows(0)("SHIFT")
                        'lblShift.Style.Add("display", "table-cell")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("REMARKS")) Then
                        txtRemarks.Text = ds.Tables("IssHdData").Rows(0)("REMARKS")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("AgainstValue")) Then
                        hid_Against.Value = ds.Tables("IssHdData").Rows(0)("AgainstValue")
                    End If
                End If
            End If

            strParam = dbac.fn_concat("ProductionIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10814_S_IssDtData", strParam, "IssDtData")

            If Not ds Is Nothing Then
                dtAutoFill = ds.Tables("IssDtData")
                Session("SessProductionRtn" + "_" + hidGID.Value) = dtAutoFill
            End If

            Me.THIRDLEVEL.gridFill()
            UpdatePanelCtrl.Update()


            'strGrdItemDet = ""
            'strGrdItemDet = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
            'ArSQL.Add("SP_10422_S_grdJobDetails")
            'ArTblNm.Add("grdJobDet")
            'ArParam.Add(strGrdItemDet)

            'strGrdItemDet = ""
            'strGrdItemDet = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsItems, 0)
            'ArSQL.Add("SP_10423_JobCardVsItems")
            'ArTblNm.Add("aOptions")
            'ArParam.Add(strGrdItemDet)

            'dsgrdJobDet = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            'If Not dsgrdJobDet Is Nothing Then

            '    If LCase(dsgrdJobDet.Tables("aOptions").Rows(0)("Value")) = "one" Then
            '        grdJobDetails.DataSource = dsgrdJobDet.Tables("grdJobDet")
            '        grdJobDetails.DataBind()
            '        grdJobDetails.Style.Add("display", "table-cell")
            '        upnlGrdJobDet.Update()
            '    End If

            'End If
            'If Not ds Is Nothing Then
            '    dtAutoFill = ds.Tables("JobItemDet")
            '    Session("SessProductionIss") = dtAutoFill
            'End If

            'Me.THIRDLEVEL.gridFill()
            'usrctrlIssueNo.UsrCtrlValue = hidjobno.Value
            'usrctrlIssueNo.UsrCtrlText = hidjobno.Value
            'usrctrlIssueNo.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub FillItems(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillInfo1.ValueChanged
        Dim ds As DataSet
        Dim dsgrdJobDet As New DataSet
        Dim strParam As String
        Dim strGrdItemDet As String
        Dim strLastPartNumber As String = ""
        Dim ArSQL As New ArrayList()
        Dim ArTblNm As New ArrayList()
        Dim ArParam As New ArrayList()

        Try
            strParam = dbac.fn_concat("ProductionIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
            strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStockPoint.SelectedItem.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10805_S_IssHdData", strParam, "IssHdData")

            If Not (Session("SessProductionRtn" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProductionRtn" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProductionRtn" + "_" + hidGID.Value) = dt
                grdJobDetails.Style.Add("display", "none")
                upnlGrdJobDet.Update()
            End If

            Me.THIRDLEVEL.gridFill()
            THIRDLEVEL.sb_ctrlEnable()

            If Not ds Is Nothing Then
                If ds.Tables("IssHdData").Rows.Count > 0 Then
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("REFERENCE")) Then
                        txtReference.Text = ds.Tables("IssHdData").Rows(0)("REFERENCE")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("AGAINST")) Then
                        lblAgainst1.Text = ds.Tables("IssHdData").Rows(0)("AGAINST")
                        UpdatepanelAgainst.Update()
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("STOCKPOINT")) Then
                        cboStockPoint.SelectedValue = ds.Tables("IssHdData").Rows(0)("STOCKPOINT")
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("RESOURCE")) Then
                        lblResource1.Text = ds.Tables("IssHdData").Rows(0)("RESOURCE")
                        'UpdatepanelResource.Update()
                        pnlResource.Update()
                    Else
                        lblResource1.Text = ""
                        pnlResource.Update()
                    End If

                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("STAGE")) Then
                        lblStage1.Text = ds.Tables("IssHdData").Rows(0)("STAGE")
                        pnlStage.Update()
                    Else
                        lblStage1.Text = ""
                        pnlStage.Update()
                    End If

                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("SHIFT")) Then
                        lblShift1.Text = ds.Tables("IssHdData").Rows(0)("SHIFT")
                        'UpdatepanelShift.Update()
                        pnlShift.Update()
                    Else
                        lblShift1.Text = ""
                        pnlShift.Update()
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("REMARKS")) Then
                        txtRemarks.Text = ds.Tables("IssHdData").Rows(0)("REMARKS")
                        UpdatepanelRemark.Update()
                    End If
                    If Not IsDBNull(ds.Tables("IssHdData").Rows(0)("AgainstValue")) Then
                        hid_Against.Value = ds.Tables("IssHdData").Rows(0)("AgainstValue")
                    End If
                    'lblAgainst.Style.Add("display", "table-cell")
                    'lblShift.Style.Add("display", "table-cell")
                    'lblStage.Style.Add("display", "table-cell")
                    'lblResource.Style.Add("display", "table-cell")                   
                End If
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
