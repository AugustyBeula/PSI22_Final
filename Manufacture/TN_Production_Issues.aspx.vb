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
Partial Class Service_TN_Production_Issues
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Shared ds As New DataSet
    Dim lngsearchlist As New SearchList
    Dim ProductionIssuesService As New ProductionIssuesService
    Public Shared intind As Int16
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
            specificRootName = "GD_ProductionIssue"     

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

            Session("ManufacturIndex") = 4
            If Page.IsPostBack Then Exit Sub
            pnlPartNumber.Style.Add("display", "none")
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmProductionIssues")
            pnlLastVoucherNo.Update()
            Me.ClientScript.RegisterStartupScript(Me.GetType, "SIDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Session("sessionquery") = " tmPISP.branchid=" & Session("branchid") & " and tmPISP.year=" & Session("Finyear")

            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("ManufacturIndex") = 4
            Session("SerialIndex") = 12

            txtVNo.Enabled = False

            If (Not Request.QueryString("id") Is Nothing) Then
                hidspiss.Value = Request.QueryString("id").ToString()
                Session("ProdIssueflag") = 1 'shan After Refersh View the Detail in Update mode
            Else
                hidspiss.Value = 0
            End If

            'If (Not Request.QueryString("jobval") Is Nothing) Then
            '    HidPopUp.Value = Request.QueryString("jobval").ToString()
            'Else
            '    HidPopUp.Value = 0
            'End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)


            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("ProdIssueflag") = 1
            End If

            If (Session("ProdIssueflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("ProdIssueflag")
            Else
                hidmode.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            If Not Page.IsPostBack Then
                'Me.ClientScript.RegisterStartupScript(Me.GetType,"Laod1", "<script language=javascript> fnIssueAgainst()</script>")
                'chkShowAll.Attributes.Add("onclick", "ShowAddbtn()")
                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
                hidyear.Value = Session("FinYear")
                hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                HttpContext.Current.Session("SessProductIssID" + "_" + hidGID.Value) = Nothing
                ScriptManager1.SetFocus(cboStockPoint)
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_ProductionIssue", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                cboIssueAgainst.SelectedValue = 1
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

                strparam = ""
                strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 40009, 0) '40009 is Key Value Passed Statically
                ArSQL.Add("SP_10407_S_ShiftResourceStage")
                ArTblNm.Add("ShiftValue")
                ArParam.Add(strparam)

                strparam = ""
                strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 40010, 0) '40010 is Key Value Passed Statically
                ArSQL.Add("SP_10407_S_ShiftResourceStage")
                ArTblNm.Add("ResourceValue")
                ArParam.Add(strparam)

                strparam = ""
                strparam = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 40011, 0) '40011 is Key Value Passed Statically
                ArSQL.Add("SP_10407_S_ShiftResourceStage")
                ArTblNm.Add("StageValue")
                ArParam.Add(strparam)

                'Ramakrishnan 21-Jan-2012 Fill Stage Against options
                If cboIssueAgainst.SelectedValue = 1 Then
                    'strparam = ""
                    'strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
                    'ArSQL.Add("USP_20133_S_JobStages")
                    'ArTblNm.Add("Stage")
                    'ArParam.Add(strparam)
                Else
                    strparam = ""
                    strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                    ArSQL.Add("SP_10408_S_Stage")
                    ArTblNm.Add("Stage")
                    ArParam.Add(strparam)
                End If

                'strparam = ""
                'strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                'ArSQL.Add("SP_10408_S_Stage")
                'ArTblNm.Add("Stage")
                'ArParam.Add(strparam)


                strparam = ""
                strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                ArSQL.Add("SP_10409_S_Shifts")
                ArTblNm.Add("Shifts")
                ArParam.Add(strparam)


                strparam = ""
                strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                ArSQL.Add("SP_10410_S_Resources")
                ArTblNm.Add("Resource")
                ArParam.Add(strparam)


                strparam = ""
                strparam = dbac.fn_concat("DefaultValueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 15, 0)
                ArSQL.Add("SP_10421_S_DefaultValue")
                ArTblNm.Add("Def_Iss")
                ArParam.Add(strparam)

                strparam = ""
                strparam = dbac.fn_concat("DefaultValueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 16, 0)
                ArSQL.Add("SP_10421_S_DefaultValue")
                ArTblNm.Add("Def_Received")
                ArParam.Add(strparam)

                If Request.QueryString("id") <> 0 And Session("ProdIssueflag") <> Nothing Then
                    strparam = ""
                    strparam = dbac.fn_concat("ProductionIssueId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("SP_10418_S_ProdIssueDetails")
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

                    txtFormJJ.Enabled = False
                    btnFormJJ.Style.Add("display", "none")

                    dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                    dbac.sb_SelectInAssign_SI(cboIssuedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    dbac.sb_SelectInAssign_SI(cboReceivedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    dbac.sb_SelectInAssign_SI(cboShift, "Name", "ShiftID", ds.Tables("Shifts"))
                    dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", ds.Tables("Stage"))
                    dbac.sb_SelectInAssign_SI(cboResource, "Name", "ResourceID", ds.Tables("Resource"))

                    If LCase(ds.Tables("ShiftValue").Rows(0)("Value")) = "yes" Then
                        lblShift.Style.Add("display", "table-cell")
                        cboShift.Style.Add("display", "table-cell")
                    Else
                        lblShift.Style.Add("display", "none")
                        cboShift.Style.Add("display", "none")
                    End If

                    If LCase(ds.Tables("StageValue").Rows(0)("Value")) = "yes" Then
                        lblStage.Style.Add("display", "table-cell")
                        cboStage.Style.Add("display", "table-cell")
                    Else
                        lblStage.Style.Add("display", "none")
                        cboStage.Style.Add("display", "none")
                    End If

                    If LCase(ds.Tables("ResourceValue").Rows(0)("Value")) = "yes" Then
                        lblResource.Style.Add("display", "table-cell")
                        cboResource.Style.Add("display", "table-cell")
                    Else
                        lblResource.Style.Add("display", "none")
                        cboResource.Style.Add("display", "none")
                    End If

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

                    If ds.Tables("Def_Iss").Rows(0)("DefaultValue") = 0 Then
                        If cboIssuedBy.Items.Count = 2 Then
                            cboIssuedBy.SelectedIndex = "1"
                        Else
                            cboIssuedBy.SelectedIndex = "0"
                        End If
                    Else
                        If cboIssuedBy.Items.Count > 0 Then
                            If Not cboIssuedBy.Items.FindByValue(ds.Tables("Def_Iss").Rows(0)("DefaultValue")) Is Nothing Then
                                cboIssuedBy.SelectedValue = ds.Tables("Def_Iss").Rows(0)("DefaultValue")
                            Else
                                If cboIssuedBy.Items.Count = 2 Then
                                    cboIssuedBy.SelectedIndex = "1"
                                Else
                                    cboIssuedBy.SelectedIndex = "0"
                                End If
                            End If
                        End If
                    End If


                    If ds.Tables("Def_Received").Rows(0)("DefaultValue") = 0 Then
                        If cboReceivedBy.Items.Count = 2 Then
                            cboReceivedBy.SelectedIndex = "1"
                        Else
                            cboReceivedBy.SelectedIndex = "0"
                        End If
                    Else
                        If cboReceivedBy.Items.Count > 0 Then
                            If Not cboReceivedBy.Items.FindByValue(ds.Tables("Def_Received").Rows(0)("DefaultValue")) Is Nothing Then
                                cboReceivedBy.SelectedValue = ds.Tables("Def_Received").Rows(0)("DefaultValue")
                            Else
                                If cboReceivedBy.Items.Count = 2 Then
                                    cboReceivedBy.SelectedIndex = "1"
                                Else
                                    cboReceivedBy.SelectedIndex = "0"
                                End If
                            End If

                        End If

                    End If

                    If Request.QueryString("id") <> 0 Then
                        If (ds.Tables("SID").Rows.Count > 0) Then
                            'divjobno.Style.Add("display", "none")
                            'Ramakrishnan 26-Sep-2011
                            'Me.ClientScript.RegisterStartupScript(Me.GetType,"Print", "<script language='javascript'>fnPrint();</script>")

                            '' Always Visible Off Ramakrishnan 01-Aug-2012
                            ''If LCase(ds.Tables("aOPtions").Rows(0)("Value")) = "one" Then
                            ''    grdJobDetails.DataSource = ds.Tables("SID2")
                            ''    grdJobDetails.DataBind()
                            ''    upnlGrdJobDet.Update()
                            ''End If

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



                            If ds.Tables("SID").Rows(0)("Against") = 0 Then
                                divjobno.Style.Add("display", "none")
                                div_Formjj.Style.Add("display", "none")
                                'UpdatePanelSecond.Update()
                            ElseIf ds.Tables("SID").Rows(0)("Against") = 1 Then
                                divjobno.Style.Add("display", "table-cell")
                                div_Formjj.Style.Add("display", "table-cell")
                                'UpdatePanelSecond.Update()
                                If hidyear.Value = ds.Tables("SID1").Rows(0)("JobYear") Then
                                    If Not IsDBNull(ds.Tables("SID1").Rows(0)("JobNo")) Then
                                        txtJobNo.UsrCtrlText = ds.Tables("SID1").Rows(0)("JobNo")
                                        txtJobNo.UsrCtrlValue = ds.Tables("SID1").Rows(0)("JobID")
                                        txtJobNo.UsrCtrlEnabled = False
                                        txtJobNo.UsrCtrl_AcceptChanges()
                                        hidjobno.Value = ds.Tables("SID1").Rows(0)("JobNo")
                                        hidjobid.Value = ds.Tables("SID1").Rows(0)("JobID")
                                        hid_JobDate.Value = ds.Tables("SID1").Rows(0)("JobDate")
                                    End If
                                Else
                                    If Not IsDBNull(ds.Tables("SID1").Rows(0)("JobNo")) Then
                                        txtJobNo.UsrCtrlText = ds.Tables("SID1").Rows(0)("JobNo") & "/" & ds.Tables("SID1").Rows(0)("JobYear")
                                        txtJobNo.UsrCtrlValue = ds.Tables("SID1").Rows(0)("JobID")
                                        txtJobNo.UsrCtrlEnabled = False
                                        txtJobNo.UsrCtrl_AcceptChanges()
                                        hidjobno.Value = ds.Tables("SID1").Rows(0)("JobNo") & "/" & ds.Tables("SID1").Rows(0)("JobYear")
                                        hidjobid.Value = ds.Tables("SID1").Rows(0)("JobID")
                                        hid_JobDate.Value = ds.Tables("SID1").Rows(0)("JobDate")
                                    End If
                                End If

                                If Not IsDBNull(ds.Tables("SID1").Rows(0)("JobStatus")) Then
                                    If ds.Tables("SID").Rows(0)("Against") = 1 And ds.Tables("SID1").Rows(0)("JobStatus") = 1 Then
                                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Clear", "<script language=javascript>fnJobclear()</script>")
                                        chkShowAll.Style.Add("display", "none")

                                    End If
                                End If

                            End If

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

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("FormjjID")) Then
                                hid_Formjj.Value = ds.Tables("SID").Rows(0)("FormjjID")
                                If CInt(hid_Formjj.Value) > 0 Then
                                    chkFormJJ.Checked = True
                                End If
                            Else
                                hid_Formjj.Value = 0
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("FormJJNO")) Then
                                txtFormJJ.Text = ds.Tables("SID").Rows(0)("FormJJNO")
                                btnFormJJ.Style.Add("display", "table-cell")
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Issued_ExecutiveID")) Then
                                cboIssuedBy.SelectedValue = ds.Tables("SID").Rows(0)("Issued_ExecutiveID")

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



                            If Not IsDBNull(ds.Tables("SID").Rows(0)("ResourceID")) Then
                                cboResource.SelectedValue = ds.Tables("SID").Rows(0)("ResourceID")
                                cboResource.Enabled = True
                                pnlResource.Update()
                            End If

                            If ds.Tables("SID4").Rows.Count > 0 Then
                                dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", ds.Tables("SID4"))
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("StageID")) Then
                                cboStage.SelectedValue = ds.Tables("SID").Rows(0)("StageID")
                                'dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", ds.Tables("SID4"))
                                cboStage.Enabled = False
                                pnlStage.Update()
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("ProductionType")) Then
                                lblProductionType.Text = ds.Tables("SID").Rows(0)("ProductionType")
                                hid_prodIssue.Value = lblProductionType.Text
                                If lblProductionType.Text = "Production@ : Contractor" Then
                                    div_Formjj.Style.Add("display", "table-cell")
                                    Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrintDisable();</script>")
                                Else
                                    div_Formjj.Style.Add("display", "none")
                                    Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                                End If
                                upnlProductionType.Update()
                                UpdatePanelSecond.Update()
                            End If
                            If Not IsDBNull(ds.Tables("SID").Rows(0)("ProductionPoint")) Then
                                lblProductionPoint.Text = ds.Tables("SID").Rows(0)("ProductionPoint")
                                upnlProductionPoint.Update()
                            End If


                            If Not IsDBNull(ds.Tables("SID").Rows(0)("ShiftID")) Then
                                cboShift.SelectedValue = ds.Tables("SID").Rows(0)("ShiftID")
                                cboShift.Enabled = True
                            End If
                            Dim intIndex As Integer
                            Dim btnDelete As HtmlInputButton
                            btnDelete = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                            For intIndex = 0 To ds.Tables("SID1").Rows.Count - 1 '(0)("ProductionReturn_Quantity")
                                If ds.Tables("SID1").Rows(intIndex)("ProductionReturn_Quantity") > 0 Then
                                    btnDelete.Disabled = True
                                    Exit For
                                End If
                            Next

                            If ds.Tables("SID").Rows(0)("Against") = 0 Then
                                txtJobNo.UsrCtrlVisibility = False
                                txtJobNo.UsrCtrl_AcceptChanges()
                                chkShowAll.Style.Add("display", "none")
                                chkShowAllBatch.Style.Add("display", "none")
                                divjobno.Style.Add("display", "none")
                                lblJobNo.Style.Add("display", "none")
                                ''lblShowAll.Style.Add("display", "none")
                                'lblShowAllBatch.Style.Add("display", "none")
                                UpdatePaneljobno.Update()
                            End If

                            If Not IsDBNull(ds.Tables("SID").Rows(0)("Against")) Then
                                cboIssueAgainst.SelectedValue = ds.Tables("SID").Rows(0)("Against")
                                cboIssueAgainst.Enabled = False
                                pnlIssueAgainst.Update()

                                If ds.Tables("SID").Rows(0)("Against") = 0 Then

                                    cboStage.SelectedValue = "-1"
                                    cboResource.SelectedValue = "-1"
                                    cboShift.SelectedValue = "-1"
                                    cboStage.Style.Add("display", "none")
                                    cboResource.Style.Add("display", "none")
                                    cboShift.Style.Add("display", "none")
                                    lblStage.Style.Add("display", "none")
                                    lblShift.Style.Add("display", "none")
                                    lblResource.Style.Add("display", "none")
                                    lblProductionType.Text = ""
                                    lblProductionPoint.Text = ""
                                    divProductionTye.Style.Add("display", "none")
                                    divProductionPoint.Style.Add("display", "none")
                                    upnlProductionPoint.Update()
                                    upnlProductionType.Update()

                                Else

                                    cboStage.Style.Add("display", "table-cell")
                                    cboResource.Style.Add("display", "table-cell")
                                    cboShift.Style.Add("display", "table-cell")
                                    lblStage.Style.Add("display", "table-cell")
                                    lblShift.Style.Add("display", "table-cell")
                                    lblResource.Style.Add("display", "table-cell")
                                    divProductionTye.Style.Add("display", "table-cell")
                                    divProductionPoint.Style.Add("display", "table-cell")
                                    upnlProductionPoint.Update()
                                    upnlProductionType.Update()
                                End If
                            End If

                            If hid_FormRight.Value = 0 Then
                                chkFormJJ.Enabled = False
                            End If

                        End If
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
                    End If 'row count

                End If
                If (Not Request.QueryString("JobVal") Is Nothing And Not Request.QueryString("ItemId") Is Nothing) Then
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrtblnm As New ArrayList
                    Dim strjobparam As String
                    Dim dsJobStage As New DataSet
                    strjobparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("JobVal"), 1)
                    strjobparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 0)

                    astrData.Add(strjobparam)
                    astrSql.Add("SP_20351_S_ProdIssJobNo")
                    astrtblnm.Add("JobNo")

                    strjobparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("JobVal"), 1)
                    strjobparam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("ItemId"), 0)
                    astrData.Add(strjobparam)
                    astrSql.Add("SP_S_ProdIssuStage")
                    astrtblnm.Add("JobStage")

                    dsJobStage = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

                    txtJobNo.UsrCtrlText = dsJobStage.Tables("JobNo").Rows(0)("JobNo")
                    txtJobNo.UsrCtrlValue = dsJobStage.Tables("JobNo").Rows(0)("JobID")
                    txtJobNo.UsrCtrl_AcceptChanges()
                    hidjobno.Value = dsJobStage.Tables("JobNo").Rows(0)("JobNo")
                    hidjobid.Value = dsJobStage.Tables("JobNo").Rows(0)("JobID")
                    txtJobNo.UsrCtrlEnabled = False

                    dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", dsJobStage.Tables("JobStage"))

                    'If cboStage.SelectedItem.Value <> -1 Then
                    '    sb_StageChanged(sender, e)
                    'Else
                    '    lblProductionType.Text = ""
                    '    lblProductionPoint.Text = ""
                    '    divProductionTye.Style.Add("display", "none")
                    '    divProductionPoint.Style.Add("display", "none")
                    '    upnlProductionPoint.Update()
                    '    upnlProductionType.Update()
                    'End If

                    strparam = ""
                    Dim dsJobStageDet As New DataSet
                    If (cboStage.SelectedItem.Value <> "-1") Then
                        strparam = dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStage.SelectedItem.Value, 0)
                        dsJobStageDet = dbac.fn_sp_DataSet("USP_20133_S_JobStageDetails", strparam)
                        If Not dsJobStageDet Is Nothing Then
                            If dsJobStageDet.Tables(0).Rows.Count > 0 Then
                                divProductionPoint.Style.Add("display", "table-cell")
                                divProductionTye.Style.Add("display", "table-cell")
                                lblProductionType.Text = dsJobStageDet.Tables(0).Rows(0)("ProductionType")
                                lblProductionPoint.Text = dsJobStageDet.Tables(0).Rows(0)("ProductionPoint")
                                hid_prodIssue.Value = lblProductionType.Text
                                If lblProductionType.Text = "Production@ : Contractor" Then
                                    div_Formjj.Style.Add("display", "table-cell")
                                Else
                                    div_Formjj.Style.Add("display", "none")
                                End If

                                txtJobNo.UsrCtrlText = hidjobno.Value
                                txtJobNo.UsrCtrlValue = hidjobid.Value
                                If (Not Request.QueryString("JobVal") Is Nothing And Not Request.QueryString("ItemId") Is Nothing) Then
                                    txtJobNo.UsrCtrlEnabled = False
                                End If
                                txtJobNo.UsrCtrl_AcceptChanges()
                                upnlProductionPoint.Update()
                                upnlProductionType.Update()
                                UpdatePanelSecond.Update()
                            End If
                        Else
                            lblProductionType.Text = ""
                            lblProductionPoint.Text = ""
                            divProductionTye.Style.Add("display", "none")
                            divProductionPoint.Style.Add("display", "none")
                            upnlProductionPoint.Update()
                            upnlProductionType.Update()
                        End If
                    End If
                End If
                If (Not Request.QueryString("JobVal") Is Nothing) Then
                    HidPopUp.Value = Request.QueryString("jobval").ToString()
                Else
                    HidPopUp.Value = 0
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
                hid_FormRight.Value = 1
            Else
                btnMod.Style.Add("Display", "none")
                hid_FormRight.Value = 0
                chkFormJJ.Enabled = False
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

            If (arRights(8).ToLower = "y") Then
                hidShowAllItems.Value = "1"
            Else
                hidShowAllItems.Value = "0"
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MFGPRODUCTIONISSUES
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try


            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessProductionIss" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProductionIss" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProductionIss" + "_" + hidGID.Value) = dt
                grdJobDetails.Style.Add("display", "none")
                upnlGrdJobDet.Update()
            End If

            'HttpContext.Current.Session("DT_PIssuesSerialNoID") = Nothing
            Dim dts As New DataTable
            If Not (Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(Session("DT_PIssuesSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) = dts
            End If
            grdSerialNo.DataSource = dts
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            Session("DT_GRNSnoSummary" + "_" + hidGID.Value) = Nothing

            Dim dtSnoSummary As DataTable
            If Not Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) Is Nothing Then
                dtSnoSummary = CType(Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value), DataTable)
                dtSnoSummary.Rows.Clear()
                dtSnoSummary.AcceptChanges()
                Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
            End If
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Me.THIRDLEVEL.gridFill()
            THIRDLEVEL.sb_ctrlEnable()
            hidmode.Value = "0"
            UpdatePanelCtrl.Update()

            HttpContext.Current.Session("DT_PIssuesSerialNoID" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("serialSummaryDelFlag" + "_" + hidGID.Value) = Nothing

            'If cboIssuedBy.Items.Count = 2 Then
            '    cboIssuedBy.SelectedIndex = "1"
            '    pnlIssuedBy.Update()
            'End If

            'If cboReceivedBy.Items.Count = 2 Then
            '    cboReceivedBy.SelectedIndex = "1"
            '    pnlReceivedBy.Update()
            'End If


            If hidspiss.Value = 0 Then

                If ds.Tables("Def_Iss").Rows(0)("DefaultValue") = 0 Then
                    If cboIssuedBy.Items.Count = 2 Then
                        cboIssuedBy.SelectedIndex = "1"
                    Else
                        cboIssuedBy.SelectedIndex = "0"
                    End If
                Else
                    If cboIssuedBy.Items.Count > 0 Then
                        If Not cboIssuedBy.Items.FindByValue(ds.Tables("Def_Iss").Rows(0)("DefaultValue")) Is Nothing Then
                            cboIssuedBy.SelectedValue = ds.Tables("Def_Iss").Rows(0)("DefaultValue")
                            pnlIssuedBy.Update()
                        Else
                            If cboIssuedBy.Items.Count = 2 Then
                                cboIssuedBy.SelectedIndex = "1"
                            Else
                                cboIssuedBy.SelectedIndex = "0"
                            End If
                        End If
                    End If
                End If


                If ds.Tables("Def_Received").Rows(0)("DefaultValue") = 0 Then
                    If cboReceivedBy.Items.Count = 2 Then
                        cboReceivedBy.SelectedIndex = "1"
                    Else
                        cboReceivedBy.SelectedIndex = "0"
                    End If
                Else
                    If cboReceivedBy.Items.Count > 0 Then
                        If Not cboReceivedBy.Items.FindByValue(ds.Tables("Def_Received").Rows(0)("DefaultValue")) Is Nothing Then
                            cboReceivedBy.SelectedValue = ds.Tables("Def_Received").Rows(0)("DefaultValue")
                            pnlReceivedBy.Update()
                        Else
                            If cboReceivedBy.Items.Count = 2 Then
                                cboReceivedBy.SelectedIndex = "1"
                            Else
                                cboReceivedBy.SelectedIndex = "0"
                            End If
                        End If
                    End If

                End If
            End If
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

            dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", ds.Tables("Stage"))

            cboStage.Enabled = True
            cboShift.SelectedValue = -1
            pnlShift.Update()
            cboStage.SelectedValue = -1
            pnlStage.Update()
            cboResource.SelectedValue = -1
            pnlResource.Update()
            cboStockPoint.Enabled = True
            pnlstockpoint.Update()
            cboIssueAgainst.Enabled = True
            pnlIssueAgainst.Update()
            chkShowAll.Checked = False
            txtJobNo.UsrCtrlText = ""
            txtJobNo.UsrCtrlValue = ""
            txtJobNo.UsrCtrl_AcceptChanges()
            lblProductionType.Text = ""
            lblProductionPoint.Text = ""

            If cboIssueAgainst.SelectedItem.Value = 0 Then
                txtJobNo.UsrCtrlVisibility = False
                txtJobNo.UsrCtrl_AcceptChanges()
                chkShowAll.Style.Add("display", "none")
                chkShowAllBatch.Style.Add("display", "none")
                divjobno.Style.Add("display", "none")
                lblJobNo.Style.Add("display", "none")
                ''lblShowAll.Style.Add("display", "none")
                'lblShowAllBatch.Style.Add("display", "none")
                UpdatePaneljobno.Update()

                divShifts.Style.Add("display", "none")
                divResources.Style.Add("display", "none")
                divStage.Style.Add("display", "none")
                divProductionTye.Style.Add("display", "none")
                divProductionPoint.Style.Add("display", "none")
                pnlShift.Update()
                pnlStage.Update()
                pnlResource.Update()
                upnlProductionType.Update()
                upnlProductionPoint.Update()

                cboStage.SelectedValue = "-1"
                cboResource.SelectedValue = "-1"
                cboShift.SelectedValue = "-1"
                cboStage.Style.Add("display", "none")
                cboResource.Style.Add("display", "none")
                cboShift.Style.Add("display", "none")
                lblStage.Style.Add("display", "none")
                lblShift.Style.Add("display", "none")
                lblResource.Style.Add("display", "none")
                lblProductionType.Text = ""
                lblProductionPoint.Text = ""
                divProductionTye.Style.Add("display", "none")
                divProductionPoint.Style.Add("display", "none")
                upnlProductionPoint.Update()
                upnlProductionType.Update()
            Else
                txtJobNo.UsrCtrlVisibility = True
                txtJobNo.UsrCtrl_AcceptChanges()
                chkShowAll.Style.Add("display", "table-cell")
                chkShowAllBatch.Style.Add("display", "table-cell")
                divjobno.Style.Add("display", "table-cell")
                lblJobNo.Style.Add("display", "table-cell")
                ''lblShowAll.Style.Add("display", "table-cell")
                'lblShowAllBatch.Style.Add("display", "table-cell")
                UpdatePaneljobno.Update()

                divShifts.Style.Add("display", "table-cell")
                divResources.Style.Add("display", "table-cell")
                divStage.Style.Add("display", "table-cell")
                divProductionTye.Style.Add("display", "table-cell")
                divProductionPoint.Style.Add("display", "table-cell")
                pnlShift.Update()
                pnlStage.Update()
                pnlResource.Update()
                upnlProductionType.Update()
                upnlProductionPoint.Update()

                cboStage.SelectedValue = "-1"
                cboResource.SelectedValue = "-1"
                cboShift.SelectedValue = "-1"
                cboStage.Style.Add("display", "table-cell")
                cboResource.Style.Add("display", "table-cell")
                cboShift.Style.Add("display", "table-cell")
                lblStage.Style.Add("display", "table-cell")
                lblShift.Style.Add("display", "table-cell")
                lblResource.Style.Add("display", "table-cell")

                lblProductionType.Text = ""
                lblProductionPoint.Text = ""
                divProductionTye.Style.Add("display", "table-cell")
                divProductionPoint.Style.Add("display", "table-cell")
                upnlProductionPoint.Update()
                upnlProductionType.Update()


            End If

            '   End If
            dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", ds.Tables("Stage"))

            cboStage.Enabled = True
            cboShift.SelectedValue = -1
            pnlShift.Update()
            cboStage.SelectedValue = -1
            pnlStage.Update()
            cboResource.SelectedValue = -1
            pnlResource.Update()
            cboStockPoint.Enabled = True
            pnlstockpoint.Update()
            cboIssueAgainst.Enabled = True
            pnlIssueAgainst.Update()
            chkShowAll.Checked = False
            txtJobNo.UsrCtrlText = ""
            txtJobNo.UsrCtrlValue = ""
            txtJobNo.UsrCtrl_AcceptChanges()
            lblProductionType.Text = ""
            lblProductionPoint.Text = ""
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmProductionIssues")
            pnlLastVoucherNo.Update()
            ScriptManager1.SetFocus(cboStockPoint)
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Sb_AfterJobNoSelect(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidJobNoSelect.ValueChanged
        Try
            Dim strparam As String
            Dim dsJobStage As DataSet
            '       If hidspiss.Value = 0 Then

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            'Ramakrishnan 21-Jan-2012 Fill Stage Against options
            If hidjobid.Value <> "" And cboIssueAgainst.SelectedValue = 1 Then
                strparam = ""
                strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
                dsJobStage = dbac.fn_sp_DataSet("USP_20133_S_JobStages", strparam)
                dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", dsJobStage.Tables(0))
                pnlStage.Update()
                If cboStage.SelectedItem.Value <> -1 Then
                    sb_StageChanged(sender, e)
                Else
                    lblProductionType.Text = ""
                    lblProductionPoint.Text = ""
                    divProductionTye.Style.Add("display", "none")
                    divProductionPoint.Style.Add("display", "none")
                    upnlProductionPoint.Update()
                    upnlProductionType.Update()
                End If

                If Not (Session("SessProductionIss" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As DataTable
                    dt = CType(Session("SessProductionIss" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessProductionIss" + "_" + hidGID.Value) = dt
                    grdJobDetails.Style.Add("display", "none")
                    upnlGrdJobDet.Update()
                End If

                'HttpContext.Current.Session("DT_PIssuesSerialNoID") = Nothing
                Dim dts As New DataTable
                If Not (Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                    dts = CType(Session("DT_PIssuesSerialNo" + "_" + hidGID.Value), DataTable)
                    dts.Rows.Clear()
                    dts.AcceptChanges()
                    Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) = dts
                End If
                grdSerialNo.DataSource = dts
                grdSerialNo.DataBind()
                pnlSerialNo.Style.Add("display", "none")
                lblQtyErrMsg.Text = ""
                upnlSerialNo.Update()

                Session("DT_GRNSnoSummary" + "_" + hidGID.Value) = Nothing

                Dim dtSnoSummary As DataTable
                If Not Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) Is Nothing Then
                    dtSnoSummary = CType(Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value), DataTable)
                    dtSnoSummary.Rows.Clear()
                    dtSnoSummary.AcceptChanges()
                    Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
                End If
                grdSNOSummary.DataSource = dtSnoSummary
                grdSNOSummary.DataBind()
                upnlSNOSummary.Update()
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                Me.THIRDLEVEL.gridFill()
                THIRDLEVEL.sb_ctrlEnable()
                hidmode.Value = "0"
                UpdatePanelCtrl.Update()

                'If cboIssuedBy.Items.Count = 2 Then
                '    cboIssuedBy.SelectedIndex = "1"
                '    pnlIssuedBy.Update()
                'End If

                'If cboReceivedBy.Items.Count = 2 Then
                '    cboReceivedBy.SelectedIndex = "1"
                '    pnlReceivedBy.Update()
                'End If

                'umai 01-Aug-2015 while Jobno select issued by shouldnot change
                'If ds.Tables("Def_Iss").Rows(0)("DefaultValue") = 0 Then
                '    If cboIssuedBy.Items.Count = 2 Then
                '        cboIssuedBy.SelectedIndex = "1"
                '    Else
                '        cboIssuedBy.SelectedIndex = "0"
                '    End If
                'Else
                '    If cboIssuedBy.Items.Count > 0 Then
                '        If Not cboIssuedBy.Items.FindByValue(ds.Tables("Def_Iss").Rows(0)("DefaultValue")) Is Nothing Then
                '            cboIssuedBy.SelectedValue = ds.Tables("Def_Iss").Rows(0)("DefaultValue")
                '            pnlIssuedBy.Update()
                '        Else
                '            If cboIssuedBy.Items.Count = 2 Then
                '                cboIssuedBy.SelectedIndex = "1"
                '            Else
                '                cboIssuedBy.SelectedIndex = "0"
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

                'If cboStockPoint.Items.Count = 2 Then
                '    cboStockPoint.SelectedIndex = "1"
                'End If
                If hidjobid.Value <> 0 Then
                    txtJobNo.UsrCtrlText = hidjobno.Value
                    txtJobNo.UsrCtrlValue = hidjobid.Value
                    txtJobNo.UsrCtrl_AcceptChanges()
                Else
                    txtJobNo.UsrCtrlText = ""
                    txtJobNo.UsrCtrlValue = ""
                    txtJobNo.UsrCtrl_AcceptChanges()
                End If
                If cboIssueAgainst.SelectedItem.Value = 0 Then
                    txtJobNo.UsrCtrlVisibility = False
                    txtJobNo.UsrCtrl_AcceptChanges()
                    chkShowAll.Style.Add("display", "none")
                    chkShowAllBatch.Style.Add("display", "none")
                    divjobno.Style.Add("display", "none")
                    lblJobNo.Style.Add("display", "none")
                    divStage.Style.Add("display", "none")
                    divProductionTye.Style.Add("display", "none")
                    divShifts.Style.Add("display", "none")
                    divResources.Style.Add("display", "none")
                    divProductionPoint.Style.Add("display", "none")
                    UpdatePaneljobno.Update()
                Else
                    txtJobNo.UsrCtrlVisibility = True
                    txtJobNo.UsrCtrl_AcceptChanges()
                    chkShowAll.Style.Add("display", "table-cell")
                    chkShowAllBatch.Style.Add("display", "table-cell")
                    divjobno.Style.Add("display", "table-cell")
                    lblJobNo.Style.Add("display", "table-cell")
                    divStage.Style.Add("display", "table-cell")
                    divProductionTye.Style.Add("display", "table-cell")
                    divShifts.Style.Add("display", "table-cell")
                    divResources.Style.Add("display", "table-cell")
                    divProductionPoint.Style.Add("display", "table-cell")
                    UpdatePaneljobno.Update()
                End If

            Else
                strparam = ""
                strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                dsJobStage = dbac.fn_sp_DataSet("USP_20133_S_JobStages", strparam)
                dbac.sb_SelectInAssign_SI(cboStage, "Name", "StageID", dsJobStage.Tables(0))
                pnlStage.Update()
            End If

            'Umai 28-Jul-2015 Fill Item details Grid After Selecting Stage
            If (cboStage.SelectedItem.Value <> "-1") Then
                strparam = ""
                Dim dsItemGrid As New DataSet
                strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtJobNo.UsrCtrlValue, 1)
                strparam &= dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStage.SelectedItem.Value, 0)
                dsItemGrid = dbac.fn_sp_DataSet("SP_20354_S_ProdIssueItemDetls", strparam)
                Session("SessProductionIss" + "_" + hidGID.Value) = dsItemGrid.Tables(0)
                Me.THIRDLEVEL.gridFill()
            End If
            ScriptManager1.SetFocus(cboReceivedBy)
            '   End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub FillJobItems(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillRefInfo.ValueChanged
        Dim ds As DataSet
        Dim dsgrdJobDet As New DataSet
        Dim strParam As String
        Dim strGrdItemDet As String
        Dim strLastPartNumber As String = ""
        Dim ArSQL As New ArrayList()
        Dim ArTblNm As New ArrayList()
        Dim ArParam As New ArrayList()

        Dim dtAutoFill As DataTable = CType(HttpContext.Current.Session("SessProductionIss" + "_" + hidGID.Value), DataTable)

        Try
            strParam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_10415_AutoFillGridItems", strParam, "JobItemDet")
            'dsgrdJobDet = dbac.fn_sp_DataSetTblNm("SP_10422_S_grdJobDetails", strParam, "grdJobDet")


            strGrdItemDet = ""
            strGrdItemDet = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
            ArSQL.Add("SP_10422_S_grdJobDetails")
            ArTblNm.Add("grdJobDet")
            ArParam.Add(strGrdItemDet)

            strGrdItemDet = ""
            strGrdItemDet = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsItems, 0)
            ArSQL.Add("SP_10423_JobCardVsItems")
            ArTblNm.Add("aOptions")
            ArParam.Add(strGrdItemDet)
            dsgrdJobDet = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not dsgrdJobDet Is Nothing Then
                If LCase(dsgrdJobDet.Tables("aOptions").Rows(0)("Value")) = "one" Then
                    grdJobDetails.DataSource = dsgrdJobDet.Tables("grdJobDet")
                    grdJobDetails.DataBind()
                    grdJobDetails.Style.Add("display", "table-cell")
                    upnlGrdJobDet.Update()
                End If
            End If
            If Not ds Is Nothing Then
                dtAutoFill = ds.Tables("JobItemDet")
                Session("SessProductionIss" + "_" + hidGID.Value) = dtAutoFill
            End If

            Me.THIRDLEVEL.gridFill()
            txtJobNo.UsrCtrlValue = hidjobno.Value
            txtJobNo.UsrCtrlText = hidjobno.Value
            txtJobNo.UsrCtrl_AcceptChanges()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_StageChanged(ByVal sender As Object, ByVal e As EventArgs) Handles hidStageChanged.ValueChanged
        Dim strparam As String
        Dim dsJobStageDet As DataSet
        Try
            If cboStage.SelectedItem.Value = "-1" And hidjobid.Value <> "" Then
                sessionclear(sender, e)
            Else

                If Not (Session("SessProductionIss" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As DataTable
                    dt = CType(Session("SessProductionIss" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessProductionIss" + "_" + hidGID.Value) = dt
                    grdJobDetails.Style.Add("display", "none")
                    upnlGrdJobDet.Update()
                End If



                Dim dts As New DataTable
                If Not (Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                    dts = CType(Session("DT_PIssuesSerialNo" + "_" + hidGID.Value), DataTable)
                    dts.Rows.Clear()
                    dts.AcceptChanges()
                    Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) = dts
                End If
                grdSerialNo.DataSource = dts
                grdSerialNo.DataBind()
                pnlSerialNo.Style.Add("display", "none")
                lblQtyErrMsg.Text = ""
                upnlSerialNo.Update()

                Session("DT_GRNSnoSummary" + "_" + hidGID.Value) = Nothing

                Dim dtSnoSummary As DataTable
                If Not Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) Is Nothing Then
                    dtSnoSummary = CType(Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value), DataTable)
                    dtSnoSummary.Rows.Clear()
                    dtSnoSummary.AcceptChanges()
                    Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
                End If
                grdSNOSummary.DataSource = dtSnoSummary
                grdSNOSummary.DataBind()
                upnlSNOSummary.Update()
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                Me.THIRDLEVEL.gridFill()
                THIRDLEVEL.sb_ctrlEnable()

                UpdatePanelCtrl.Update()

                HttpContext.Current.Session("SessProductIssID" + "_" + hidGID.Value) = Nothing
                HttpContext.Current.Session("DT_PIssuesSerialNoID" + "_" + hidGID.Value) = Nothing
                HttpContext.Current.Session("serialSummaryDelFlag" + "_" + hidGID.Value) = Nothing

                strparam = ""
                strparam = dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStage.SelectedItem.Value, 0)
                dsJobStageDet = dbac.fn_sp_DataSet("USP_20133_S_JobStageDetails", strparam)
                If Not dsJobStageDet Is Nothing Then
                    If dsJobStageDet.Tables(0).Rows.Count > 0 Then
                        'lblProductionType.Visible = True
                        'lblProductionPoint.Visible = True
                        divProductionPoint.Style.Add("display", "table-cell")
                        divProductionTye.Style.Add("display", "table-cell")
                        lblProductionType.Text = dsJobStageDet.Tables(0).Rows(0)("ProductionType")
                        lblProductionPoint.Text = dsJobStageDet.Tables(0).Rows(0)("ProductionPoint")
                        hid_prodIssue.Value = lblProductionType.Text
                        If lblProductionType.Text = "Production@ : Contractor" Then
                            div_Formjj.Style.Add("display", "table-cell")
                            'Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrintDisable();</script>")
                        Else
                            div_Formjj.Style.Add("display", "none")
                            'Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")
                        End If

                        txtJobNo.UsrCtrlText = hidjobno.Value
                        txtJobNo.UsrCtrlValue = hidjobid.Value
                        If (Not Request.QueryString("JobVal") Is Nothing And Not Request.QueryString("ItemId") Is Nothing) Then
                            txtJobNo.UsrCtrlEnabled = False
                        End If
                        txtJobNo.UsrCtrl_AcceptChanges()
                        upnlProductionPoint.Update()
                        upnlProductionType.Update()
                        UpdatePanelSecond.Update()
                    End If
                End If
                'Umai 28-Jul-2015 Fill Item details Grid After Selecting Stage
                strparam = ""
                Dim dsItemGrid As New DataSet
                If (cboStage.SelectedItem.Value <> "-1") And (cboStage.Items.Count > 2) And (hidspiss.Value = 0) Then
                    strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtJobNo.UsrCtrlValue, 1)
                    strparam &= dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboStage.SelectedItem.Value, 0)
                    dsItemGrid = dbac.fn_sp_DataSet("SP_20354_S_ProdIssueItemDetls", strparam)
                    Session("SessProductionIss" + "_" + hidGID.Value) = dsItemGrid.Tables(0)
                    Me.THIRDLEVEL.gridFill()
                End If
            End If
            ScriptManager1.SetFocus(cboResource)
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_AgainstChanged(ByVal sender As Object, ByVal e As EventArgs) Handles hidAgainstChanged.ValueChanged
        
        Try
            If cboIssueAgainst.SelectedItem.Value = "0" Then
                lblProductionType.Text = ""
                lblProductionPoint.Text = ""
                'lblProductionType.Visible = False
                'lblProductionPoint.Visible = False
                divProductionTye.Style.Add("display", "none")
                divProductionPoint.Style.Add("display", "none")
                upnlProductionPoint.Update()
                upnlProductionType.Update()

            Else
                lblProductionType.Text = ""
                lblProductionPoint.Text = ""
                'lblProductionType.Visible = True
                'lblProductionPoint.Visible = True
                divProductionTye.Style.Add("display", "table-cell")
                divProductionPoint.Style.Add("display", "table-cell")
                upnlProductionPoint.Update()
                upnlProductionType.Update()
            End If
            

            If Not (Session("SessProductionIss" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProductionIss" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProductionIss" + "_" + hidGID.Value) = dt
                grdJobDetails.Style.Add("display", "none")
                upnlGrdJobDet.Update()
            End If



            Dim dts As New DataTable
            If Not (Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(Session("DT_PIssuesSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) = dts
            End If
            grdSerialNo.DataSource = dts
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            lblQtyErrMsg.Text = ""
            upnlSerialNo.Update()

            Session("DT_GRNSnoSummary" + "_" + hidGID.Value) = Nothing

            Dim dtSnoSummary As DataTable
            If Not Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) Is Nothing Then
                dtSnoSummary = CType(Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value), DataTable)
                dtSnoSummary.Rows.Clear()
                dtSnoSummary.AcceptChanges()
                Session("DT_PIssuesSNoSummary" + "_" + hidGID.Value) = dtSnoSummary
            End If
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Me.THIRDLEVEL.gridFill()
            THIRDLEVEL.sb_ctrlEnable()
            'ScriptManager1.SetFocus(cboStockPoint)
            UpdatePanelCtrl.Update()

            HttpContext.Current.Session("SessProductIssID" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("DT_PIssuesSerialNoID" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("serialSummaryDelFlag" + "_" + hidGID.Value) = Nothing

           

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            If hidShowAllItems.Value = "1" Then
                chkShowAllBatch.Checked = False
                pnlShowAllItems.Style.Add("display", "table-cell")
            Else
                chkShowAllBatch.Checked = False
                pnlShowAllItems.Style.Add("display", "none")
            End If

            IDSerialNoGrid.sb_SerialNo()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNoSessClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSerialSessClear.ValueChanged
        Dim dts As New DataTable
        If Not (HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            dts = CType(HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + hidGID.Value), DataTable)
            dts.Rows.Clear()
            dts.AcceptChanges()
            HttpContext.Current.Session("DT_PIssuesSerialNo" + "_" + hidGID.Value) = dts
        End If
        grdSerialNo.DataSource = dts
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()
    End Sub

    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged
        Try
            IDSerialNoGrid.sb_SNoSessionAdd()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdSerialNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdSerialNo.RowCommand
        If e.CommandName = "ADD" Then
            IDSerialNoGrid.grdSerialNo_RowCommand()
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

    Protected Sub Page_LoadComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LoadComplete
        Try

            'Dim dtItem As New DataTable
            'Dim dtSummary As New DataTable
            'Dim dtSerialNo As New DataTable
            'dtItem = CType(Session("SessProductionIss"), DataTable)
            ''Session("serialDCSummDelFlag") = Nothing

            'If Not dtItem Is Nothing Then
            '    Dim drSno() As DataRow
            '    drSno = dbac.fn_UpdateDetail_Dt_X(dtItem)

            '    If drSno.Length <= 0 Then
            '        'dtSerialNo = CType(Session("DT_PIssuesSerialNo"), DataTable)
            '        'If Not (Session("DT_PIssuesSerialNo") Is Nothing) Then
            '        '    dtSerialNo = CType(Session("DT_PIssuesSerialNo"), DataTable)
            '        '    dtSerialNo.Rows.Clear()
            '        '    dtSerialNo.AcceptChanges()
            '        'End If
            '        'Session("DT_PIssuesSerialNo") = dtSerialNo

            '        dtSummary = CType(Session("DT_PIssuesSNoSummary"), DataTable)
            '        If Not dtSummary Is Nothing Then
            '            dtSummary.Rows.Clear()
            '            dtSummary.AcceptChanges()
            '        End If
            '        Session("DT_PIssuesSNoSummary") = dtSummary
            '        upnlSerialNo.Update()
            '    End If
            'Else
            '    'dtSerialNo = CType(Session("DT_PIssuesSerialNo"), DataTable)
            '    'If Not (Session("DT_PIssuesSerialNo") Is Nothing) Then
            '    '    dtSerialNo = CType(Session("DT_PIssuesSerialNo"), DataTable)
            '    '    dtSerialNo.Rows.Clear()
            '    '    dtSerialNo.AcceptChanges()
            '    'End If
            '    'Session("DT_PIssuesSerialNo") = dtSerialNo

            '    dtSummary = CType(Session("DT_PIssuesSNoSummary"), DataTable)
            '    If Not dtSummary Is Nothing Then
            '        dtSummary.Rows.Clear()
            '        dtSummary.AcceptChanges()
            '    End If
            '    Session("DT_PIssuesSNoSummary") = dtSummary
            '    upnlSerialNo.Update()
            'End If
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
End Class
