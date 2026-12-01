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
Partial Class Service_Job_Completion
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Dim btnUpdate As HtmlInputButton
    Dim strParam As String = ""
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Session("PurchaseIndex") = Nothing
        Session("SalesIndex") = Nothing
        Session("Stockindex") = "11"
        Session("ServiceIndex") = "11"
        Session("GeneralIndex") = Nothing

        Try
            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & _
                                  ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & _
                                  ConfigurationManager.AppSettings("ContentId").ToString() & _
                                  "_txtCompleteDate', ifFormat       :    'dd-M-y', button         :    'btnreqdt', singleClick    :    false}); </SCRIPT>")

            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr2", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & _
                                    ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & _
                                    ConfigurationManager.AppSettings("ContentId").ToString() & _
                                    "_txtInspected', ifFormat       :    'dd-M-y', button         :    'btnInsdt', singleClick    :    false}); </SCRIPT>")

            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr3", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & _
                                   ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & _
                                   ConfigurationManager.AppSettings("ContentId").ToString() & _
                                   "_txtStartDate', ifFormat       :    'dd-M-y', button         :    'btnreqdt1', singleClick    :    false}); </SCRIPT>")

            Me.ClientScript.RegisterStartupScript(Me.GetType, "ed12", "<SCRIPT type='text/javascript'>fnedgrids(0); </SCRIPT>")


            sb_ModuleDet()

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            JobStatus.Attributes.Add("onchange", "fnJobStatusChanged()")
            btnCanclCompletion.Attributes.Add("onclick", "return fnCall('delete');")

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootName As String
            Dim xpathQuery As String
            Dim xpathQueryother As String
            Dim speRootIdOther As String
            Dim specificRootNodeother As XmlNode
            Dim sessionDtNameNodeother As XmlNode
            Dim sessionDtDelNodeother As XmlNode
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
            specificRootName = "GD_JC_Spares"
            speRootIdOther = "GD_JC_Labour"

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

            ' Check if nodes are found and update their values by appending the GUID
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


            If Page.IsPostBack Then Exit Sub

            hidGridFormat.Value = dbac.fnFormatGridVer1("GD_JC_Spares", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormatOC.Value = dbac.fnFormatGridVer1("GD_JC_Labour", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))


            Dim btnPrint As HtmlInputButton
            btnPrint = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style("display") = "none"

            If Not Page.IsPostBack Then
                divInsdt.Style.Add("display", "none")
                ScriptManager1.SetFocus(JobStatus)
            End If

            Dim btnClear As HtmlInputButton
            btnClear = CType(AMDVC.FindControl("btnClear"), HtmlInputButton)
            btnClear.Style("display") = "none"

            If (Session("JobCompletionFlag") <> Nothing And hidpb.Value <> "0") Then
                hidmode.Value = Session("JobCompletionFlag")
                Session("JobCompletionFlag") = Nothing
            Else

                hidmode.Value = "0"
            End If
            hidmode.Value = "1"
            ' hidmode.Value = "0"

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")


            'Me.clientscript.RegisterStartupScript("DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & _
            '                        ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & _
            '                        ConfigurationManager.AppSettings("ContentId").ToString() & _
            '                        "_txtCompleteDate', ifFormat       :    'dd-M-y', button         :    'btnreqdt', singleClick    :    false}); </SCRIPT>")

            'Me.clientscript.RegisterStartupScript("DateScr2", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    '" & _
            '                        ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & _
            '                        ConfigurationManager.AppSettings("ContentId").ToString() & _
            '                        "_txtInspected', ifFormat       :    'dd-M-y', button         :    'btnInsdt', singleClick    :    false}); </SCRIPT>")

            'Me.clientscript.RegisterStartupScript("ed12", "<SCRIPT type='text/javascript'>fnedgrids(0); </SCRIPT>")
            'divInsdt.Style.Add("display", "none")
            Dim strSplit() As String = Request.QueryString("id").Split("/")
            If strSplit.Length > 1 Then
                If Not strSplit(0) Is Nothing Then
                    hidpb.Value = strSplit(0)
                    TAB.Visible = False
                Else
                    hidpb.Value = "0"
                    TAB.Visible = False
                End If
            Else
                If Not strSplit(0) Is Nothing Then
                    hidpb.Value = strSplit(0)
                Else
                    hidpb.Value = "0"
                End If
            End If

            'If Not Request.QueryString("id") Is Nothing Then
            '    hidpb.Value = Request.QueryString("id")
            'Else
            '    hidpb.Value = "0"
            'End If

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            'User Rights

            astrData.Add("")
            astrSql.Add("SP_00967_S_Executive")
            astrNme.Add("Selexe")

            If hidpb.Value <> "" Then
                strParam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpb.Value, 1)
                strParam &= dbac.fn_concat("CompleteDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtCompleteDate.Text, 0)

                astrData.Add(strParam)
                astrSql.Add("SP_00966_S_JobCompletion")
                astrNme.Add("Seljc")
            End If

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                sb_Rights()

                '  dbac.sb_SelectInAssign_SI(cboIncharge, "Name", "ExecutiveId", ds.Tables("Selexe"))
                'dbac.sb_SelectInList(cboIncharge, "-1")
                ' dbac.sb_SelectInAssign_SI(cboInchargeIns, "Name", "ExecutiveId", ds.Tables("Selexe"))
                'dbac.sb_SelectInList(cboInchargeIns, "-1")

                If ds.Tables("Seljc").Rows.Count > 0 Then

                    JobDate.Value = Format(ds.Tables("Seljc").Rows(0)("Date"), "dd-MMM-yyyy")
                    pnlJobDate.Update()
                    'shanthi
                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("JobStatus")) Then
                        If ds.Tables("Seljc").Rows(0)("JobStatus") = 0 Then
                            JobStatus.Enabled = True
                            Dim btnUpdate As HtmlInputButton
                            btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                            btnUpdate.Disabled = True
                            btnCanclCompletion.Enabled = False
                        End If
                    End If
                    'shanthi

                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("JobStatus")) Then
                        If ds.Tables("Seljc").Rows(0)("JobStatus") = 2 Then
                            JobStatus.Enabled = False
                            chkJobInspected.Enabled = False
                            pnlchkjobins.Update()
                            JobStatus.SelectedValue = ds.Tables("Seljc").Rows(0)("JobStatus")
                            Dim btnUpdate As HtmlInputButton
                            btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                            btnUpdate.Disabled = True
                            If ds.Tables("Seljc").Rows(0)("MachineStatus") = 1 Then
                                btnCanclCompletion.Enabled = False
                            End If
                            CalculateTotals()
                            cboIncharge.UsrCtrlEnabled = False
                            cboIncharge.UsrCtrl_AcceptChanges()
                            cboInchargeIns.UsrCtrlEnabled = False
                            cboInchargeIns.UsrCtrl_AcceptChanges()
                        End If
                    Else
                        btnCanclCompletion.Enabled = False
                    End If



                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("JobStatus")) Then
                        If ds.Tables("Seljc").Rows(0)("JobStatus") > 0 Then    'shan Extra one Cond Chk 
                            JobStatus.Enabled = False
                            JobStatus.SelectedValue = ds.Tables("Seljc").Rows(0)("JobStatus")
                            If ds.Tables("Seljc").Rows(0)("JobStatus") = 1 Then
                                Session("gd_jc_spares" + "_" + hidGID.Value) = ds.Tables("Seljc2")
                                Session("gd_jc_labour" + "_" + hidGID.Value) = ds.Tables("Seljc1")
                                btnCanclCompletion.Enabled = True
                                UpdatePanelCancel.Update()
                                chkJobInspected.Enabled = False
                                pnlchkjobins.Update()
                            ElseIf ds.Tables("Seljc").Rows(0)("JobStatus") = 2 Then
                                Session("gd_jc_spares" + "_" + hidGID.Value) = ds.Tables("Seljc3")
                                If ds.Tables("Seljc").Rows(0)("MachineStatus") = 1 Then
                                    btnCanclCompletion.Enabled = False
                                End If
                            End If
                            CalculateTotals()
                        End If
                    Else
                        Session("gd_jc_spares" + "_" + hidGID.Value) = ds.Tables("Seljc3")
                    End If



                    Dim boldelinv As Boolean = False

                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("JobStatus")) Then

                        If Not IsDBNull(ds.Tables("Seljc").Rows(0)("CompletedOn")) Then
                            txtCompleteDate.Text = Format(ds.Tables("Seljc").Rows(0)("CompletedOn"), "dd-MMM-yyyy")
                            txtCompleteTime.text = FormatDateTime(ds.Tables("Seljc").Rows(0)("CompletedOn"), 4)
                        End If
                        If Not IsDBNull(ds.Tables("Seljc").Rows(0)("StartedOn")) Then
                            txtStartDate.Text = Format(ds.Tables("Seljc").Rows(0)("StartedOn"), "dd-MMM-yyyy")
                            txtStartTime.Text = FormatDateTime(ds.Tables("Seljc").Rows(0)("StartedOn"), 4)
                        End If


                        If ds.Tables("Seljc").Rows(0)("JobStatus") = 1 Then

                            If ds.Tables("Seljc4").Rows(0)("DelInv") = 0 Then
                                Me.ClientScript.RegisterStartupScript(Me.GetType, "ed1", "<SCRIPT type='text/javascript'>fnedgrids(1); </SCRIPT>")
                            Else
                                Me.ClientScript.RegisterStartupScript(Me.GetType, "ed1", "<SCRIPT type='text/javascript'>fnedgrids(0); </SCRIPT>")
                                If JobStatus.SelectedItem.Value <> "1" Then
                                    btnCanclCompletion.Enabled = False
                                End If
                                Dim btnUpdate As HtmlInputButton
                                btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                btnUpdate.Disabled = True
                                boldelinv = True
                            End If

                            If ds.Tables("Seljc").Rows.Count > 0 Then
                                If Not IsDBNull(ds.Tables("Seljc").Rows(0)("JobStatus")) Then

                                    JobStatus.SelectedValue = ds.Tables("Seljc").Rows(0)("JobStatus")
                                    JobStatus.Enabled = False
                                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("CompletedOn")) Then
                                        txtCompleteDate.Text = Format(ds.Tables("Seljc").Rows(0)("CompletedOn"), "dd-MMM-yyyy")
                                    End If
                                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("Completed_ExecutiveID")) Then
                                        ' cboIncharge.SelectedValue = ds.Tables("Seljc").Rows(0)("Completed_ExecutiveID")

                                        cboIncharge.UsrCtrlText = ds.Tables("Seljc").Rows(0)("CompExeName")
                                        cboIncharge.UsrCtrlValue = ds.Tables("Seljc").Rows(0)("Completed_ExecutiveID")
                                        cboIncharge.UsrCtrl_AcceptChanges()
                                    End If

                                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("Inspected_ExecutiveID")) Then
                                        'cboInchargeIns.SelectedValue = ds.Tables("Seljc").Rows(0)("Inspected_ExecutiveID")
                                        cboInchargeIns.UsrCtrlText = ds.Tables("Seljc").Rows(0)("InsExeName")
                                        cboInchargeIns.UsrCtrlValue = ds.Tables("Seljc").Rows(0)("Inspected_ExecutiveID")
                                        cboInchargeIns.UsrCtrl_AcceptChanges()
                                    End If

                                    If Not IsDBNull(ds.Tables("Seljc").Rows(0)("InspectedOn")) Then
                                        txtInspected.Text = Format(ds.Tables("Seljc").Rows(0)("InspectedOn"), "dd-MMM-yyyy")
                                        chkJobInspected.Checked = True
                                    Else
                                        chkJobInspected.Checked = False
                                    End If


                                    JobDate.Value = Format(ds.Tables("Seljc").Rows(0)("Date"), "dd-MMM-yyyy")
                                    pnlJobDate.Update()
                                    Dim dttot As New DataTable()
                                    Dim drtot As DataRow
                                    Dim Description As New DataColumn("Description")
                                    Dim Amount As New DataColumn("Amount")

                                    dttot.Columns.Add(Description)
                                    dttot.Columns.Add(Amount)

                                    drtot = dttot.NewRow
                                    drtot("Description") = "Total Service Amount"
                                    drtot("Amount") = ds.Tables("Seljc").Rows(0)("TotalServiceAmount")
                                    dttot.Rows.Add(drtot)
                                    drtot = dttot.NewRow
                                    drtot("Description") = "Total Spares Amount"
                                    drtot("Amount") = ds.Tables("Seljc").Rows(0)("TotalSparesAmount")
                                    dttot.Rows.Add(drtot)
                                    drtot = dttot.NewRow
                                    drtot("Description") = "Total Amount"
                                    drtot("Amount") = ds.Tables("Seljc").Rows(0)("TotalAmount")
                                    dttot.Rows.Add(drtot)

                                    dttot.AcceptChanges()

                                    gvtotal.DataSource = dttot
                                    gvtotal.DataBind()
                                    If boldelinv = False Then
                                        btnCanclCompletion.Enabled = True
                                    End If
                                Else
                                    btnCanclCompletion.Enabled = False

                                End If
                            End If

                        End If
                    End If
                End If
            End If

            'shanthi
            If JobStatus.SelectedItem.Value = "-1" Then
                cboIncharge.UsrCtrlEnabled = False
                cboIncharge.UsrCtrl_AcceptChanges()
                cboInchargeIns.UsrCtrlEnabled = False
                cboInchargeIns.UsrCtrl_AcceptChanges()
                btnCanclCompletion.Enabled = False

                btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                btnUpdate.Disabled = True
                Me.ClientScript.RegisterStartupScript(Me.GetType, "ed3", "<SCRIPT type='text/javascript'>fnedgrids(0);</SCRIPT>")
                UpdatePanelSecond.Update()  'shan check
                chkJobInspected.Enabled = False
                pnlchkjobins.Update()
                CalculateTotals()
            End If
            'shanthi

            'Nathan 30-Jan-2009
            If ds.Tables("Seljc5").Rows.Count > 0 Then
                If ds.Tables("Seljc5").Rows(0)("LDelInv") > 0 Then
                    btnCanclCompletion.Enabled = False
                    UpdatePanelCancel.Update()
                End If
            End If

            JobStatus.Attributes.Add("onchange", "fnJobStatusChanged()")
            btnCanclCompletion.Attributes.Add("onclick", "return fnCall('delete');")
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
                'divcompdt.Style.Add("Display", "table-cell")
                'divInsdt.Style.Add("Display", "table-cell")
            Else
                'divcompdt.Style.Add("Display", "none")
                divInsdt.Style.Add("Display", "none")
            End If

            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

            If (arRights(5).ToLower = "y") Then
                hidqtyoverride.Value = "1"
            Else
                hidqtyoverride.Value = "0"
            End If


            If (HidRights.Value.Trim = "") Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.JOBCOMPLETION
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Public Sub CalculateTotals()
        Try
            Dim jcspares As Grid_JC_Spares = New Grid_JC_Spares
            jcspares.GetParentObj(Me.THIRDLEVEL.Parent)
            jcspares.CalculateTotals()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub hidjobcompleted_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidjobcompleted.ValueChanged
        Dim astrdata As New ArrayList, astrsql As New ArrayList, astrnme As New ArrayList
        Dim ds2 As DataSet
        Dim gv As GridView, obj As New Object
        If txtCompleteDate.Text = "" Then
            txtCompleteDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        End If
        'shanthi
        'UpdatePanelCompdate.Update()
        ' ''cboIncharge.UsrCtrlValue = HttpContext.Current.Session("empid")
        ' ''cboIncharge.UsrCtrlText = HttpContext.Current.Session("empname")
        cboIncharge.UsrCtrlEnabled = True
        cboIncharge.UsrCtrl_AcceptChanges()
        pnlcompic.Update()

        Dim btnUpdate As HtmlInputButton
        btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
        btnUpdate.Disabled = False
        UpdatePanelCtrl.Update()

        'shanthi
        chkJobInspected.Enabled = True
        pnlchkjobins.Update()


        obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False
        gv.Enabled = True


        obj = FOURTHLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False
        gv.Enabled = True

        If JobStatus.SelectedValue <> 1 Then
            'Dim btnGridAdd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            'btnGridAdd.Style.Add("display", "none")
        Else
            Dim btnGridAdd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            btnGridAdd.Style.Add("display", "table-cell")
        End If


        gvtotal.Enabled = True
        pnlGridTotal.Update()
        strParam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpb.Value, 1)
        strParam &= dbac.fn_concat("CompleteDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtCompleteDate.Text, 0)

        astrdata.Add(strParam)
        astrsql.Add("SP_00966_S_JobCompletion")
        astrnme.Add("Seljc")

        astrdata.Add(dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0))
        astrsql.Add("SP_00966_S_JobCompletionDATE")
        astrnme.Add("SeljcDate")

        ds2 = dbac.fn_sp_DataSetTblNm(astrsql, astrdata, astrnme)
        If Not ds2 Is Nothing Then
            Session("gd_jc_spares" + "_" + hidGID.Value) = ds2.Tables("Seljc3")
            If ds2.Tables("Seljc3").Rows.Count > 0 Then
                THIRDLEVEL.gridFill()
                btnCanclCompletion.Enabled = False
                UpdatePanelCancel.Update()
            End If
            If ds2.Tables("Seljc1").Rows.Count > 0 Then
                Session("gd_jc_labour" + "_" + hidGID.Value) = ds2.Tables("Seljc1")
                FOURTHLEVEL.gridFill()
            End If
            If ds2.Tables("SeljcDate").Rows.Count > 0 Then
                JobDate.Value = ds2.Tables("SeljcDate").Rows(0)("DATE")
                pnlJobDate.Update()
            End If
        End If
        CalculateTotals()
        'jobsttaus enable checking
        'JobStatus.Enabled = True
        'pnlJobStatus.Update()
        'jobsttaus enable checking
    End Sub

    Protected Sub hidjobselect_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidjobselect.ValueChanged
        Dim gv As GridView, obj As Object
        Me.ClientScript.RegisterStartupScript(Me.GetType, "ed1", "<SCRIPT type='text/javascript'>fnedgrids(0); </SCRIPT>")
        Dim dt As System.Data.DataTable
        dt = CType(Session("gd_jc_spares" + "_" + hidGID.Value), System.Data.DataTable)
        dt.Rows.Clear()
        Session("gd_jc_spares" + "_" + hidGID.Value) = dt

        chkJobInspected.Checked = False
        divInsdt.Style.Add("Display", "None")

        obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False
        gv.Enabled = False
        gvtotal.Enabled = False
        pnlGridTotal.Update()
        chkJobInspected.Enabled = False
        pnlchkjobins.Update()

        dt = CType(Session("gd_jc_labour" + "_" + hidGID.Value), System.Data.DataTable)
        dt.Rows.Clear()
        Session("gd_jc_labour" + "_" + hidGID.Value) = dt

        obj = FOURTHLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False
        gv.Enabled = False

        Dim dttot As New DataTable()
        Dim Description As New DataColumn("Description")
        Dim Amount As New DataColumn("Amount")

        dttot.Columns.Add(Description)
        dttot.Columns.Add(Amount)

        gvtotal.DataSource = dttot
        gvtotal.DataBind()
        pnlGridTotal.Update()

        txtCompleteDate.Text = ""

        'cboIncharge.SelectedValue = -1
        'cboInchargeIns.SelectedValue = -1

        '  UpdatePanelCompdate.Update()
        '  UpdatePaneldate.Update()
        pnlcompic.Update()
        pnlinsic.Update()
        CalculateTotals()
        'jobsttaus enable checking
        JobStatus.Enabled = True
        pnlJobStatus.Update()
        'jobsttaus enable checking
    End Sub

    Protected Sub hidjobcancelled_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidjobcancelled.ValueChanged

        Dim astrdata As New ArrayList, astrsql As New ArrayList, astrnme As New ArrayList
        Dim ds2 As DataSet
        Dim gv As GridView, obj As New Object
        'shanthi
        If txtCompleteDate.Text = "" Then
            txtCompleteDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        End If

        '   UpdatePanelCompdate.Update()
        ' ''cboIncharge.UsrCtrlValue = HttpContext.Current.Session("empid")
        ' ''cboIncharge.UsrCtrlText = HttpContext.Current.Session("empname")

        chkJobInspected.Checked = False
        divInsdt.Style.Add("Display", "None")

        cboIncharge.UsrCtrlEnabled = True
        cboIncharge.UsrCtrl_AcceptChanges()
        pnlcompic.Update()
        Dim btnUpdate As HtmlInputButton
        btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
        btnUpdate.Disabled = False
        UpdatePanelCtrl.Update()

        chkJobInspected.Enabled = False
        pnlchkjobins.Update()

        obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False
        gv.Enabled = False

        gvtotal.Enabled = False
        pnlGridTotal.Update()
        obj = FOURTHLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False
        gv.Enabled = False
        'shanthi

        strParam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidpb.Value, 1)
        strParam &= dbac.fn_concat("CompleteDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtCompleteDate.Text, 0)

        astrdata.Add(strParam)
        astrsql.Add("SP_00966_S_JobCompletion")
        astrnme.Add("Seljc")


        ds2 = dbac.fn_sp_DataSetTblNm(astrsql, astrdata, astrnme)

        If Not ds2 Is Nothing Then
            '  Session("gd_jc_spares") = ds2.Tables("Seljc2")
            ' If ds2.Tables("Seljc2").Rows.Count > 0 Then
            Session("gd_jc_spares" + "_" + hidGID.Value) = ds2.Tables("Seljc3")
            If ds2.Tables("Seljc3").Rows.Count > 0 Then
                THIRDLEVEL.gridFill()
                btnCanclCompletion.Enabled = True
                UpdatePanelCancel.Update()
                JobStatus.Enabled = False
                pnlJobStatus.Update()
            End If
            If ds2.Tables("Seljc1").Rows.Count > 0 Then
                Session("gd_jc_labour" + "_" + hidGID.Value) = ds2.Tables("Seljc1")
                FOURTHLEVEL.gridFill()
            End If
        End If
        btnCanclCompletion.Enabled = False
        UpdatePanelCancel.Update()
        CalculateTotals()
    End Sub

    Protected Sub hidcancelcompletion_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim gv As GridView, obj As Object

        Dim dt As System.Data.DataTable
        dt = CType(Session("gd_jc_spares" + "_" + hidGID.Value), System.Data.DataTable)
        dt.Rows.Clear()
        Session("gd_jc_spares" + "_" + hidGID.Value) = dt

        obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False

        gv.Enabled = False
        dt = CType(Session("gd_jc_labour" + "_" + hidGID.Value), System.Data.DataTable)
        dt.Rows.Clear()
        Session("gd_jc_labour" + "_" + hidGID.Value) = dt

        obj = FOURTHLEVEL.FindControl("SECONDLEVEL")
        obj.bolHeaderFlag = False
        obj.GridView_DataBind()
        obj.GridHeader()
        gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        gv.FooterRow.Visible = False
        gv.Rows(0).Visible = False

        gv.Enabled = False
        Dim dttot As New DataTable()
        Dim Description As New DataColumn("Description")
        Dim Amount As New DataColumn("Amount")

        dttot.Columns.Add(Description)
        dttot.Columns.Add(Amount)

        gvtotal.DataSource = dttot
        gvtotal.DataBind()
        pnlGridTotal.Update()

        btnCanclCompletion.Enabled = False
        UpdatePanelCancel.Update()
        JobStatus.Enabled = True
        JobStatus.SelectedValue = -1
        pnlJobStatus.Update()

        Dim btnUpdate As HtmlInputButton
        btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
        btnUpdate.Disabled = True
        Dim btnDelete As HtmlInputButton
        btnDelete = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
        btnDelete.Style.Add("display", "none")
        Dim btnlist As HtmlInputButton
        btnlist = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
        btnlist.Style.Add("display", "none")
        Dim btnreport As HtmlInputButton
        btnreport = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
        btnreport.Style.Add("display", "none")
        UpdatePanelCtrl.Update()
        ScriptManager1.SetFocus(JobStatus)


    End Sub
    'shanthi
    Protected Sub hidCheckinspection(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidchkins.ValueChanged
        Dim astrdata As New ArrayList, astrsql As New ArrayList, astrnme As New ArrayList
        Dim obj As New Object, gv As GridView
     
        If chkJobInspected.Checked = True Then
            txtInspected.Text = dbac.fn_LocalDt(Session("timeoffset"))
            ' UpdatePaneldate.Update()

            ''cboInchargeIns.UsrCtrlValue = HttpContext.Current.Session("empid")
            ''cboInchargeIns.UsrCtrlText = HttpContext.Current.Session("empname")
            cboInchargeIns.UsrCtrlEnabled = True
            cboInchargeIns.UsrCtrl_AcceptChanges()
        ElseIf chkJobInspected.Checked = False Then
            txtInspected.Text = ""
            '   UpdatePaneldate.Update()

            cboInchargeIns.UsrCtrlValue = ""
            cboInchargeIns.UsrCtrlText = ""
            cboInchargeIns.UsrCtrlEnabled = False
            cboInchargeIns.UsrCtrl_AcceptChanges()
        End If
        pnlinsic.Update()
        'date checking date Enable Control
        divInsdt.Style.Add("Display", "table-cell")
        'Dim btnUpdate As HtmlInputButton
        'btnUpdate = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
        'btnUpdate.Disabled = False
        'UpdatePanelCtrl.Update()

        'obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        'obj.bolHeaderFlag = False
        'obj.GridView_DataBind()
        'obj.GridHeader()
        'gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        'gv.FooterRow.Visible = False
        'gv.Rows(0).Visible = False
        'gv.Enabled = True
        'gvtotal.Enabled = True
        'pnlGridTotal.Update()

        'obj = FOURTHLEVEL.FindControl("SECONDLEVEL")
        'obj.bolHeaderFlag = False
        'obj.GridView_DataBind()
        'obj.GridHeader()
        'gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        'gv.FooterRow.Visible = False
        'gv.Rows(0).Visible = False
        'gv.Enabled = True
        CalculateTotals()
    End Sub
    'shanthi

End Class
