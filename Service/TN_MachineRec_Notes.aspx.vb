Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Service_TN_MachineComp_Notes
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex As Int16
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
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmMachineReceipts")
            pnlLastVoucherNo.Update()

            txtJobNo.Enabled = False
            cboPrevJob.Enabled = False

            'Session("sessionquery") = "branchid=" & Session("branchid")
            Session("sessionquery") = " tmMRN.branchid=" & Session("branchid") & " and year=" & Session("Finyear")
            Session("PurchaseIndex") = Nothing

            Session("GeneralIndex") = Nothing
            Session("ServiceIndex") = 7
            Session("SalesIndex") = Nothing
            Session("StockIndex") = 12
            'pnlComplaint.Attributes.Add("display", "non")
            'pnlComplaint.Visible = False

            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closeduedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDueDate',ifFormat:'dd-M-y',button:'btnDueDate',singleClick:false});</SCRIPT>")
            hidyear.Value = Session("Finyear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            txtDueDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            optRework.Attributes.Add("onclick", "fnReworkpost();")
            optNew.Attributes.Add("onclick", "fnReworkpost();")
            Dim strDateTime As String = dbac.fn_LocalDtTime(Session("offset"))
            txtTime.Text = FormatDateTime(strDateTime, 4)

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

            specificRootName = "GD_MRN"
        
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

                Session("SessMRNID" + "_" + hidGID.Value) = Nothing
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_MRN", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                'ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))
                ' objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                optNew.Checked = True
                If (Not Request.QueryString("id") Is Nothing) Then
                    hidid.Value = Request.QueryString("id").ToString()
                Else
                    hidid.Value = 0
                End If
                sb_FocusDDL("usrctrlCustomer")
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Not Request.QueryString("id") Is Nothing) Then
                If hidid.Value <> "" Then
                    If (hidid.Value <> 0) Then
                        hidmode.Value = Session("MRNflag")
                    Else
                        hidmode.Value = "0"
                        hidjobcomid.Value = "0"
                    End If
                End If
            End If

            ''If (Not Request.QueryString("Customerid") Is Nothing) Then
            ''    hidcid.Value = Request.QueryString("Customerid")
            ''Else
            ''    hidcid.Value = ""
            ''End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "ComplaintPopup", "<script language='javascript'>fnCmplainPopup();</script>")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("SP_00911_s_Executive")
            ArTblNm.Add("Executive")
            ArParam.Add(strparam)


            If (hidid.Value <> "0") Then

                strparam = dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                ArSQL.Add("SP_00916_S_MRN")
                ArTblNm.Add("MRN")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            'If Not ds Is Nothing Then

            '    If (ds.Tables("Executive").Rows.Count > 0) Then
            '        dbac.sb_SelectInAssign(cboAssessor, "Name", "ExecutiveID", ds.Tables("Executive"))
            '    End If
            '    If cboAssessor.Items.Count = 2 Then
            '        cboAssessor.SelectedIndex = "1"
            '    End If
            'End If


            If Not ds Is Nothing Then
                sb_Rights()

                If (hidid.Value <> "0") Then
                    If ds.Tables("MRN").Rows.Count > 0 Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                        If hidyear.Value = ds.Tables("MRN").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("MRN").Rows(0)("No")) Then
                                txtJobNo.Text = ds.Tables("MRN").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("MRN").Rows(0)("No")) Then
                                txtJobNo.Text = ds.Tables("MRN").Rows(0)("No") & "/" & ds.Tables("MRN").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("MRN").Rows(0)("Date"), "dd-MMM-yyyy")
                            txtTime.Text = FormatDateTime(ds.Tables("MRN").Rows(0)("Date"), 4)
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("MRN").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("Customer")) Then
                            usrctrlCustomer.UsrCtrlText = ds.Tables("MRN").Rows(0)("Customer")
                            usrctrlCustomer.UsrCtrlValue = ds.Tables("MRN").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                            usrctrlCustomer.UsrCtrlEnabled = False
                        End If
                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("CustomerID")) Then
                            hidcid.Value = ds.Tables("MRN").Rows(0)("CustomerID")
                        End If

                        'If Not IsDBNull(ds.Tables("MRN").Rows(0)("Assessor_ExecutiveID")) Then
                        '    cboAssessor.SelectedValue = ds.Tables("MRN").Rows(0)("Assessor_ExecutiveID")
                        'End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("Assessor")) Then
                            usrctrlAssessor.UsrCtrlText = ds.Tables("MRN").Rows(0)("Assessor")
                            usrctrlAssessor.UsrCtrlValue = ds.Tables("MRN").Rows(0)("Assessor_ExecutiveID")
                            usrctrlAssessor.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("Assessor_ExecutiveID")) Then
                            hidAssessorsID.Value = ds.Tables("MRN").Rows(0)("Assessor_ExecutiveID")
                        End If


                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("DueDate")) Then
                            txtDueDate.Text = Format(ds.Tables("MRN").Rows(0)("DueDate"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("Type")) Then
                            Dim inttype As Int16
                            inttype = ds.Tables("MRN").Rows(0)("Type")
                            If inttype = 0 Then
                                optNew.Checked = True
                            Else
                                optRework.Checked = True
                                If Not IsDBNull(ds.Tables("MRN").Rows(0)("PrevJobID")) Then
                                    dbac.sb_SelectIn_AddList(cboPrevJob, ds.Tables("MRN").Rows(0)("PrevJobNo"), ds.Tables("MRN").Rows(0)("PrevJobID"))
                                End If
                            End If
                            optNew.Enabled = False
                            optRework.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("SecurityGuard")) Then
                            txtSecurityGuard.Text = ds.Tables("MRN").Rows(0)("SecurityGuard")
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("InPassNo")) Then
                            txtInPassNo.Text = ds.Tables("MRN").Rows(0)("InPassNo")
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("MachineReceivedFrom")) Then
                            If ds.Tables("MRN").Rows(0)("MachineReceivedFrom") <> "" Then
                                txtMRFName.Text = ds.Tables("MRN").Rows(0)("MachineReceivedFrom")
                                txtMRFContact.Enabled = True
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("MRF_Mobile")) Then
                            txtMRFContact.Text = ds.Tables("MRN").Rows(0)("MRF_Mobile")
                            txtMRFContact.Enabled = True
                        End If
                        'If Not IsDBNull(ds.Tables("MRN").Rows(0)("MachineReceivedFrom")) Then
                        '    If ds.Tables("MRN").Rows(0)("MachineReceivedFrom") <> "" Then
                        '        txtMRFContact.Enabled = True
                        '    End If
                        'End If
                        If Not IsDBNull(ds.Tables("MRN").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("MRN").Rows(0)("Remarks")
                        End If

                        If ds.Tables("MRN2").Rows.Count > 0 Then
                            Dim strCustAddress As String
                            strCustAddress = ds.Tables("MRN2").Rows(0)("Address1") & Chr(13)
                            strCustAddress += ds.Tables("MRN2").Rows(0)("Address2") & Chr(13)
                            strCustAddress += ds.Tables("MRN2").Rows(0)("City") & " - " & ds.Tables("MRN2").Rows(0)("Pincode")
                            txtAddress.Text = strCustAddress
                        End If

                        btnSearch.Style.Add("display", "none")
                        btnnew.Style.Add("display", "none")
                    End If
                End If
            End If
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
            If (arRights(5).ToLower = "y") Then
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
            End If
            If (arRights(7).ToLower = "y") Then
                txtTime.Enabled = True
            Else
                txtTime.Enabled = False
            End If
            If (HidRights.Value.Trim = "") Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MRN
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
 

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessMRN" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessMRN" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessMRN" + "_" + hidGID.Value) = dt
            End If

            If Not (Session("SessComplaint" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessComplaint" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessComplaint" + "_" + hidGID.Value) = dt
            End If
            txtTime.Text = ""
            Dim strDateTime As String = dbac.fn_LocalDtTime(Session("offset"))
            txtTime.Text = FormatDateTime(strDateTime, 4)
            Me.THIRDLEVEL.gridFill()
            hidmode.Value = "0"
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))
            hidid.Value = "0"
            'If cboAssessor.Items.Count = 2 Then
            '    cboAssessor.SelectedIndex = "1"
            '    pnlAssessor.Update()
            'End If
            optNew.Enabled = True
            optRework.Enabled = True
            optNew.Checked = True
            optRework.Checked = False
            pnlJobType.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sb_PPrevJob(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_Rework.ValueChanged
        If optRework.Checked = True Then
            cboPrevJob.Enabled = True
            Dim strparam As String
            strparam = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 1)
            strparam &= dbac.fn_concat("PYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(hidyear.Value - 1), 1)
            strparam &= dbac.fn_concat("CYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidyear.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_00922_s_PrevJob", strparam, "PJob")
            If Not ds Is Nothing Then
                'If ds.Tables("PJob").Rows.Count > 0 Then
                dbac.sb_SelectInAssign_SI(cboPrevJob, "JobNo", "JobID", ds.Tables("PJob"))
                'End If
            End If

        End If
        If optNew.Checked = True Then
            cboPrevJob.SelectedValue = "-1"
            cboPrevJob.Enabled = False
        End If
    End Sub
    Public Sub sb_loadComplaintGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidComppopup.ValueChanged
        If hidid.Value = "" Then
            hidid.Value = 0
        End If
        pnljobcomid.Update()
        If hidjobcomid.Value = "" Then
            hidjobcomid.Value = 0
        End If
        If (Session("MRNflag") <> Nothing And hidid.Value > 0 And hidjobcomid.Value = 1) Then
            Dim strparam As String
            strparam = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_00923_S_Complaints", strparam, "CG")
            If Not ds Is Nothing Then
                Session("SessComplaint" + "_" + hidGID.Value) = ds.Tables(0)
            End If
        End If
        FIFTHLEVEL.gridFill()
    End Sub


    Private Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Dim txt_Ctrl As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(txt_Ctrl)
    End Sub

    Protected Sub optRework_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles optRework.CheckedChanged

    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlCustomer, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

End Class
