Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Xml
Imports System.IO
Partial Class Service_TN_ProductionEntry
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim objSearchList As New SearchList
    Dim ds As New DataSet
    Dim odtSummaryGrid As New DataTable
    Dim lngsearchlist As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("empid") Is Nothing Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()

            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmProductionEntrys")
            pnlLastVoucherNo.Update()

            Me.ClientScript.RegisterStartupScript(Me.GetType, "SIDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Session("sessionquery") = " tmPE.branchid=" & Session("branchid") & " and tmPE.year=" & Session("Finyear")
            txtVNo.Enabled = False

            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("ManufacturIndex") = 6

            If (Not Request.QueryString("id") Is Nothing) Then
                hidPEID.Value = Request.QueryString("id").ToString()
                Session("ProdIssueflag") = 1 'shan After Refersh View the Detail in Update mode
            Else
                hidPEID.Value = 0
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("ProdIssueflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("ProdEntryflag")
            Else
                hidmode.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")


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

            specificRootName = "GD_ProductionEntry"
          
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
                sbAddSummaryGridCols()
                'lblLastVoucherNo.Text = objSearchList.fnLastVNO("")
                'pnlLastVoucherNo.Update()
               
                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
                hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
                hidyear.Value = Session("FinYear")

                Session("SessProdEntryID" + "_" + hidGID.Value) = Nothing
                ScriptManager1.SetFocus(cboDepartment)

                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_ProductionEntry", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

                Dim ArSQL As New ArrayList()
                Dim ArTableName As New ArrayList()
                Dim ArParam As New ArrayList()
                Dim strParam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTableName, ArParam, dbac.ModuleId, Session("empid"))
                strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                ArSQL.Add("SP_10503_S_Departments")
                ArTableName.Add("Departments")
                ArParam.Add(strParam)

                strParam = ""
                strParam = dbac.fn_concat("ID", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, 0, 0)
                ArSQL.Add("SP_10523_S_Resources")
                ArTableName.Add("Resource")
                ArParam.Add(strParam)

                strParam = ""
                strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, Session("empid"), 1)
                strParam &= dbac.fn_concat("VoucherDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtreqdt.Text, 0)
                ArSQL.Add("SP_10427_S_Operators")
                ArTableName.Add("Operator")
                ArParam.Add(strParam)

                strParam = ""
                strParam = dbac.fn_concat("ID", DBAccess.DBAccess1.EnumDbtype.DbTypeInteger, 0, 0)
                ArSQL.Add("SP_10428_S_Shifts")
                ArTableName.Add("Shift")
                ArParam.Add(strParam)

                If Request.QueryString("id") <> 0 And Session("ProdEntryflag") <> Nothing Then
                    strParam = ""
                    strParam = dbac.fn_concat("ProductionEntryId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("SP_10508_S_ProductionEntryDetails")
                    ArParam.Add(strParam)
                    ArTableName.Add("ProdEntryDetails")
                End If

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTableName)

                If Not ds Is Nothing Then
                    sb_Rights()
                    dbac.sb_SelectInAssign_SI(cboDepartment, "Name", "DepartmentID", ds.Tables("Departments"))
                    dbac.sb_SelectInAssign_SI(cboShift, "Name", "ShiftID", ds.Tables("Shift"))
                    dbac.sb_SelectInAssign_SI(cboResource, "Name", "ResourceID", ds.Tables("Resource"))
                    'dbac.sb_SelectInAssign_SI(cboOperator, "Name", "ExecutiveID", ds.Tables("Operator"))

                    If cboDepartment.Items.Count = 2 Then
                        cboDepartment.SelectedIndex = 1
                    End If

                    If cboShift.Items.Count = 2 Then
                        cboShift.SelectedIndex = 1
                    End If

                    If cboResource.Items.Count = 2 Then
                        cboResource.SelectedIndex = 1
                    End If

                    'If cboOperator.Items.Count = 2 Then
                    '    cboOperator.SelectedIndex = 1
                    'End If
                   
                    If Request.QueryString("id") <> 0 And Session("ProdEntryflag") <> Nothing Then
                        If ds.Tables("ProdEntryDetails").Rows.Count > 0 Then
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            If hidyear.Value = ds.Tables("ProdEntryDetails").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("No")) Then
                                    txtVNo.Text = ds.Tables("ProdEntryDetails").Rows(0)("No")
                                    txtVNo.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("No")) Then
                                    txtVNo.Text = ds.Tables("ProdEntryDetails").Rows(0)("No") & "/" & ds.Tables("ProdEntryDetails").Rows(0)("Year")
                                    txtVNo.Enabled = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("Date")) Then
                                txtreqdt.Text = ds.Tables("ProdEntryDetails").Rows(0)("Date")
                            End If

                            If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("Dapartment")) Then
                                cboDepartment.SelectedValue = ds.Tables("ProdEntryDetails").Rows(0)("Dapartment")
                            End If

                            If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("Shift")) Then
                                cboShift.SelectedValue = ds.Tables("ProdEntryDetails").Rows(0)("Shift")
                            End If

                            'If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("Dapartment")) Then
                            '    cboMachine.SelectedValue = ds.Tables("ProdEntryDetails").Rows(0)("Dapartment")
                            'End If

                            If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("Resource")) Then
                                cboResource.SelectedValue = ds.Tables("ProdEntryDetails").Rows(0)("Resource")
                            End If

                            If Not IsDBNull(ds.Tables("ProdEntryDetails").Rows(0)("Operator")) Then
                                'cboOperator.SelectedValue = ds.Tables("ProdEntryDetails").Rows(0)("Operator")
                                usrctrlOperator.UsrCtrlText = ds.Tables("ProdEntryDetails").Rows(0)("OperatorName")
                                usrctrlOperator.UsrCtrlValue = ds.Tables("ProdEntryDetails").Rows(0)("Operator")
                                usrctrlOperator.UsrCtrl_AcceptChanges()
                            End If
                        End If
                    End If


                End If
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
            .Columns.Add("UOM")
            .AcceptChanges()
        End With
        Session("DT_PE_SummaryGrid" + "_" + hidGID.Value) = odtSummaryGrid
    End Sub
    Sub sb_Rights()
        Try
            Dim btnReport As HtmlInputButton
            btnReport = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)

            If ds.Tables("ModulesUserRights").Rows.Count > 0 Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If

            If Session("isSupervisor") = False Then
                If ((ds.Tables("ModulesUserRights1").Rows.Count = 0) And (ds.Tables("ModulesUserRights2").Rows.Count = 0)) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
            Dim hidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            hidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = hidRights.Value
            Dim arRights = strRights.Split("_")

            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If strDateRights = UCase("Y") Then
                divdt.Style.Add("display", "table-cell")
            Else
                divdt.Style.Add("display", "none")
            End If

            If (arRights(4).ToLower = "y") Then
                btnReport.Style.Add("Display", "table-cell")
            Else
                btnReport.Style.Add("Display", "none")
            End If


        Catch ex As Exception
            CType(AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message

        End Try
    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.MFGPRODUCTIONENTRY
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            CType(AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub hidGridFill_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Protected Sub sessionclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSessclr.ValueChanged
        Try


            Session("ProdEntryflag") = Nothing
            If Not Session("SessProdEntry" + "_" + hidGID.Value) Is Nothing Then
                Dim dt As DataTable
                dt = CType(Session("SessProdEntry" + "_" + hidGID.Value), DataTable)
                dt.Clear()
                dt.AcceptChanges()
                Session("SessProdEntry" + "_" + hidGID.Value) = dt
            End If

            If cboDepartment.Items.Count = 2 Then
                cboDepartment.SelectedIndex = 1
            Else
                cboDepartment.SelectedIndex = 0
            End If
            pnlDepartment.Update()

            If cboShift.Items.Count = 2 Then
                cboShift.SelectedIndex = 1
            Else
                cboShift.SelectedIndex = 0
            End If
            pnlShift.Update()

            If cboResource.Items.Count = 2 Then
                cboResource.SelectedIndex = 1
            Else
                cboResource.SelectedIndex = 0
            End If
            pnlMachine.Update()
            'If cboOperator.Items.Count = 2 Then
            '    cboOperator.SelectedIndex = 1
            'Else
            '    cboOperator.SelectedIndex = 0
            'End If
            'pnlOperator.Update()

            usrctrlOperator.UsrCtrlText = ""
            usrctrlOperator.UsrCtrlValue = ""
            usrctrlOperator.UsrCtrl_AcceptChanges()

            hidOperatorID.Value = ""

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"

            If Not Session("DT_PE_SummaryGrid" + "_" + hidGID.Value) Is Nothing Then
                Dim dtSummary As DataTable
                dtSummary = CType(Session("DT_PE_SummaryGrid" + "_" + hidGID.Value), DataTable)
                dtSummary.Clear()
                Session("DT_PE_SummaryGrid" + "_" + hidGID.Value) = dtSummary
            End If
            grdSummaryGrid.DataSource = Session("DT_PE_SummaryGrid" + "_" + hidGID.Value)
            grdSummaryGrid.DataBind()
            pnlSummaryGrid.Update()
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(cboDepartment)
            pnlRightsUsrCtrl.Update()

        Catch ex As Exception
            CType(AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
