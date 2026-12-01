Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Service_TN_Job_Card
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex As Integer
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Session("sessionquery") = " tmj.Jobbranchid=" & Session("branchid") & " and year=" & Session("Finyear")
            sb_ModuleDet()
            txtJobNo.Enabled = False
            cboPrevJob.Enabled = False
            txtCustomer.Enabled = False
            txtTotal.Enabled = False
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("ServiceIndex") = "8"
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btndate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate1", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDueDate',ifFormat:'dd-M-y',button:'btnDueDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate2", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtMRNDate',ifFormat:'dd-M-y',button:'btnMRNDate',singleClick:false});</SCRIPT>")
            hidyear.Value = Session("Finyear")
            txtdate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            txtDueDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            txtMRNDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            TAB.Attributes.Add("onclick", "fnformchange();")
            optRework.Attributes.Add("onclick", "fnReworkpost();")
            optNew.Attributes.Add("onclick", "fnReworkpost(1);")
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

            specificRootName = "GD_Jobcard"
       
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
                Session("SessJobDetailID" + "_" + hidGID.Value) = Nothing
                sb_crtllock()
                ScriptManager1.SetFocus(cboAssessor)
                optNew.Checked = True
                If (Not Request.QueryString("id") Is Nothing) Then
                    hidid.Value = Request.QueryString("id").ToString()
                Else
                    hidid.Value = 0
                End If
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (hidid.Value <> 0) Then
                hidmode.Value = Session("JobCardflag")
            Else
                hidmode.Value = "0"
            End If
            Dim AMDVC_btnAdd As HtmlInputButton = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
            AMDVC_btnAdd.Style.Add("display", "none")

            If (Not Request.QueryString("Customerid") Is Nothing) Then
                hidcid.Value = Request.QueryString("Customerid")
            Else
                hidcid.Value = ""
            End If
            If (Not Request.QueryString("Customername") Is Nothing) Then
                txtCustomer.Text = Request.QueryString("Customername")
            Else
                txtCustomer.Text = ""
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("SP_00982_s_Executive")
            ArTblNm.Add("Executive")
            ArParam.Add(strparam)

            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                ArSQL.Add("sp_00981_s_JobCard")
                ArTblNm.Add("JobCard")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                If (ds.Tables("Executive").Rows.Count > 0) Then
                    dbac.sb_SelectInAssign(cboAssessor, "Name", "ExecutiveID", ds.Tables("Executive"))
                End If
                If cboAssessor.Items.Count = 2 Then
                    cboAssessor.SelectedIndex = "1"
                End If
            End If
            If Not ds Is Nothing Then
                sb_Rights()
                If (hidid.Value <> "0") Then
                    If (ds.Tables("JobCard").Rows.Count > 0) Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        If hidyear.Value = ds.Tables("JobCard").Rows(0)("jobYear") Then
                            If Not IsDBNull(ds.Tables("JobCard").Rows(0)("JobNo")) Then
                                txtJobNo.Text = ds.Tables("JobCard").Rows(0)("JobNo")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("JobCard").Rows(0)("JobNo")) Then
                                txtJobNo.Text = ds.Tables("JobCard").Rows(0)("JobNo") & "/" & ds.Tables("JobCard").Rows(0)("jobYear")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Date")) Then
                            txtdate.Text = Format(ds.Tables("JobCard").Rows(0)("Date"), "dd-MMM-yyyy")
                            divdt.Style.Add("Display", "none")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("JobCard").Rows(0)("Reference")
                            txtReference.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Customer")) Then
                            txtCustomer.Text = ds.Tables("JobCard").Rows(0)("Customer")
                        End If
                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("CustomerID")) Then
                            hidcid.Value = ds.Tables("JobCard").Rows(0)("CustomerID")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Assessor_ExecutiveID")) Then
                            cboAssessor.SelectedValue = ds.Tables("JobCard").Rows(0)("Assessor_ExecutiveID")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("MachineReceiptNo")) Then
                            txtMRNNO.Text = ds.Tables("JobCard").Rows(0)("MachineReceiptNo")
                            txtMRNNO.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("MRNDate")) Then
                            txtMRNDate.Text = Format(ds.Tables("JobCard").Rows(0)("MRNDate"), "dd-MMM-yy")
                            divdtMRN.Style.Add("Display", "none")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Type")) Then
                            Dim inttype As Integer
                            inttype = ds.Tables("JobCard").Rows(0)("Type")
                            cboPrevJob.Enabled = False
                            optRework.Enabled = False
                            optNew.Enabled = False
                            If inttype = 0 Then
                                optNew.Checked = True
                                optNew.Enabled = False
                            Else
                                optRework.Checked = True

                                If Not IsDBNull(ds.Tables("JobCard").Rows(0)("PrevJobID")) Then
                                    dbac.sb_SelectIn_AddList(cboPrevJob, ds.Tables("JobCard").Rows(0)("PrevJobNo"), ds.Tables("JobCard").Rows(0)("PrevJobID"))
                                End If
                            End If
                        End If


                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Machine")) Then
                            txtMachine.Text = ds.Tables("JobCard").Rows(0)("Machine")
                            txtMachine.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("MachineID")) Then
                            hidmid.Value = ds.Tables("JobCard").Rows(0)("MachineID")
                        End If


                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("SerialNo")) Then
                            txtSerialNo.Text = ds.Tables("JobCard").Rows(0)("SerialNo")
                        End If


                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("SparesEstimate")) Then
                            txtSpares.Text = ds.Tables("JobCard").Rows(0)("SparesEstimate")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("ServiceEstimate")) Then
                            txtService.Text = ds.Tables("JobCard").Rows(0)("ServiceEstimate")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("TotalEstimate")) Then
                            txtTotal.Text = ds.Tables("JobCard").Rows(0)("TotalEstimate")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("DueDate")) Then
                            txtDueDate.Text = Format(ds.Tables("JobCard").Rows(0)("DueDate"), "dd-MMM-yyyy")
                            divdtDUE.Style.Add("Display", "none")
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Security")) Then
                            txtSecurity.Text = ds.Tables("JobCard").Rows(0)("Security")
                            txtSecurity.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("InPassNo")) Then
                            txtInPassNo.Text = ds.Tables("JobCard").Rows(0)("InPassNo")
                            txtInPassNo.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("JobCard").Rows(0)("Remarks")
                        End If
                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Deliverable")) Then
                            Dim boldeliverable As Boolean
                            boldeliverable = ds.Tables("JobCard").Rows(0)("Deliverable")
                            If boldeliverable = True Then
                                sb_crtllock()
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("Completed_ExecutiveID")) Then
                            Dim inti As Integer = ds.Tables("JobCard").Rows(0)("Completed_ExecutiveID")
                            If inti > 0 Then
                                sb_lockDel()
                                sb_lockUpdate()
                                sb_crtllock()
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("JobStatus")) Then
                            Dim inti As Integer = ds.Tables("JobCard").Rows(0)("JobStatus")
                            If inti > 0 Then
                                sb_lockDel()
                                sb_lockUpdate()
                                sb_crtllock()
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("JobCard").Rows(0)("SparesIssueID")) Then
                            Dim inti As Integer = ds.Tables("JobCard").Rows(0)("SparesIssueID")
                            If inti > 0 Then
                                sb_lockDel()
                            End If
                        End If
                    End If
                End If
            End If
            txtSpares.Attributes.Add("onchange", "fnspsrtot();")
            txtService.Attributes.Add("onchange", "fnspsrtot();")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message

        End Try
    End Sub
    Sub sb_lockDel()
        Dim btnDelete As HtmlInputButton
        btnDelete = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
        btnDelete.Disabled = True
    End Sub
    Sub sb_lockUpdate()
        Dim btnUpdate As HtmlInputButton
        btnUpdate = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
        btnUpdate.Disabled = True
    End Sub
    Sub sb_crtllock()
        txtJobNo.Enabled = False
        txtdate.Enabled = False
        txtReference.Enabled = False
        cboAssessor.Enabled = False
        cboPrevJob.Enabled = False
        txtSerialNo.Enabled = False
        txtCustomer.Enabled = False
        txtMRNNO.Enabled = False
        txtMRNDate.Enabled = False
        optNew.Enabled = False
        optRework.Enabled = False
        txtMachine.Enabled = False
        txtSpares.Enabled = False
        txtService.Enabled = False
        txtTotal.Enabled = False
        txtDueDate.Enabled = False
        txtSecurity.Enabled = False
        txtInPassNo.Enabled = False
        txtRemarks.Enabled = False
        divdt.Style.Add("Display", "none")
        divdtMRN.Style.Add("Display", "none")
        divdtDUE.Style.Add("Display", "none")
        '     Me.THIRDLEVEL.DisabledGrid()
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
            If (HidRights.Value.Trim = "") Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.JobCard
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Public Sub sb_PPrevJob(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_Rework.ValueChanged
        If optRework.Checked = True Then
            cboPrevJob.Enabled = True
            Dim strparam As String
            strparam = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 1)
            strparam &= dbac.fn_concat("PYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidyear.Value - 1), 1)
            strparam &= dbac.fn_concat("CYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidyear.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_00983_s_PrevJob", strparam, "PJob")
            If Not ds Is Nothing Then
                'If ds.Tables("PJob").Rows.Count > 0 Then
                dbac.sb_SelectInAssign(cboPrevJob, "JobNo", "JobID", ds.Tables("PJob"))
                'End If
                If cboPrevJob.Items.Count = 2 Then
                    cboPrevJob.SelectedIndex = "1"
                End If
            End If
            UpdatePanelSecond.Update()
        End If
        If optNew.Checked = True Then
            cboPrevJob.Enabled = False
            UpdatePanelSecond.Update()
        End If
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessJobDetail" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessJobDetail" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessJobDetail" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            hidmode.Value = "0"
            ScriptManager1.SetFocus(cboAssessor)
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
