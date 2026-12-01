Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class FA_TN_Production_Expenses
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
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmProductionExpenses")
        pnlLastVoucherNo.Update()
        txtVoucherNo.Enabled = False
        Session("ManufacturIndex") = 15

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
        specificRootName = "GD_ProductionExpenses"
    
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

        chkCash.Checked = True

        Session("sessionquery") = " tmPE.branchid=" & Session("branchid") & " and year=" & Session("FinYear")

        Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
        hidyear.Value = Session("Finyear")
        txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
        hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))

        If (Request.QueryString("id") <> Nothing And Request.QueryString("id") <> 0) Then
            hidID.Value = Request.QueryString("id")
        Else
            hidID.Value = "0"
        End If

        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        If (Session("ProductionExpensesflag") <> Nothing And Request.QueryString("id") <> 0) Then
            hidmode.Value = Session("ProductionExpensesflag")
        Else
            hidmode.Value = "0"
        End If

        'Print Button Disable indumathi 28-Jan-2015
        'Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
        'btnPrint.Style.Add("display", "none")

        Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")

        If Not IsPostBack Then
            Session("SessProdExpensesID" + "_" + hidGID.Value) = Nothing
            hidGridFormat.Value = dbac.fnFormatGridVer1("GD_ProductionExpenses", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
        End If
        If (Not Request.QueryString("jobid") Is Nothing) Then
            HidPopUp.Value = Request.QueryString("jobid").ToString()
        Else
            HidPopUp.Value = 0
        End If



        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""

        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))


        ArSQL.Add("sp_FA_01072_S_VoucherTypes")
        ArParam.Add(strparam)
        ArTblNm.Add("VoucherTypes")


        If (Session("ProductionExpensesflag") <> Nothing And hidID.Value <> "0") Then
            strparam = dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidID.Value, 0)
            ArSQL.Add("USP_50036_S_ProductionExpenses")
            ArTblNm.Add("ProductionExpenses")
            ArParam.Add(strparam)
        End If
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        If Not ds Is Nothing Then
            sb_Rights()
            If (Not Page.IsPostBack) Then
                'dbac.sb_SelectInAssign_SI(cboVoucherType, "Name", "FA_VoucherTypeID", ds.Tables("VoucherTypes"))
            End If
            If (Session("ProductionExpensesflag") <> Nothing And Request.QueryString("id") <> 0) Then
                If ds.Tables("ProductionExpenses").Rows.Count > 0 Then
                    'Print Enable Indumathi 28-Jan-2015
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                    If Not IsDBNull(ds.Tables("ProductionExpenses").Rows(0)("VoucherNo")) Then
                        txtVoucherNo.Text = ds.Tables("ProductionExpenses").Rows(0)("VoucherNo")
                    End If
                    If Not IsDBNull(ds.Tables("ProductionExpenses").Rows(0)("VoucherDATE")) Then
                        txtDate.Text = ds.Tables("ProductionExpenses").Rows(0)("VoucherDATE")
                    End If

                    If Not IsDBNull(ds.Tables("ProductionExpenses").Rows(0)("FA_VoucherTypeID")) Then
                        Dim intType As Integer
                        intType = ds.Tables("ProductionExpenses").Rows(0)("FA_VoucherTypeID")
                        If intType = 1 Then
                            chkCash.Checked = True
                        ElseIf intType = 2 Then
                            chkCredit.Checked = True
                        End If
                        'dbac.sb_SelectIn_AddList(cboVoucherType, ds.Tables("ProductionExpenses").Rows(0)("VoucherTypeName"), ds.Tables("ProductionExpenses").Rows(0)("FA_VoucherTypeID"))
                        'cboVoucherType.Enabled = False
                    End If

                    If Not IsDBNull(ds.Tables("ProductionExpenses").Rows(0)("LedgerName")) Then
                        usrctrlLedgerName.UsrCtrlText = ds.Tables("ProductionExpenses").Rows(0)("LedgerName")
                        usrctrlLedgerName.UsrCtrl_AcceptChanges()
                    End If

                    If Not IsDBNull(ds.Tables("ProductionExpenses").Rows(0)("FA_LedgerID")) Then
                        usrctrlLedgerName.UsrCtrlValue = ds.Tables("ProductionExpenses").Rows(0)("FA_LedgerID")
                        usrctrlLedgerName.UsrCtrl_AcceptChanges()
                    End If

                    If Not IsDBNull(ds.Tables("ProductionExpenses").Rows(0)("Remarks")) Then
                        txtRemarks.Text = ds.Tables("ProductionExpenses").Rows(0)("Remarks")
                    End If
                End If
            End If
        End If
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ProductionExpenses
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
            If (HidRights.Value.Trim = "") Then
                If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hid_SessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hid_SessClear.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            chkCash.Checked = True

            Session("ProductionExpensesflag") = Nothing
            Session("SessProdExpensesID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessProdExpenses" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProdExpenses" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProdExpenses" + "_" + hidGID.Value) = dt
            End If

            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            UpdatePanelCtrl.Update()
            'UpdatePanelSecond.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
