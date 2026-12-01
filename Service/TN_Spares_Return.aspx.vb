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
Partial Class Service_TN_Spares_Return
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim GVIdeaGrid As GridView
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

            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmSparesReturns")
            pnlLastVoucherNo.Update()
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

            specificRootName = "GD_SpareReturn"
         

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
            Session("ServiceIndex") = 5
            If Page.IsPostBack Then Exit Sub

            Me.ClientScript.RegisterStartupScript(Me.GetType, "SRDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Session("sessionquery") = " tmSPTN.branchid=" & Session("branchid") & " and year=" & Session("Finyear")

            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing

            hidyear.Value = Session("FinYear")
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            txtVNo.Enabled = False
            txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))

            If (Not Request.QueryString("id") Is Nothing) Then
                hidsprtn.Value = Request.QueryString("id").ToString()
                Session("SpareRtnflag") = 1 'shan After Refersh View the Detail in Update mode
            Else
                hidsprtn.Value = 0
            End If

            If (Not Request.QueryString("jobid") Is Nothing) Then
                HidPopUp.Value = Request.QueryString("jobid").ToString()
            Else
                HidPopUp.Value = 0
            End If


            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("SpareRtnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("SpareRtnflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("SpareRtnflag") = 1
            End If


            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")


            If Not Page.IsPostBack Then
                HttpContext.Current.Session("SessSpareRtnID" + "_" + hidGID.Value) = Nothing
                ScriptManager1.SetFocus(cboStockPoint)
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_SpareReturn", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("StockPoint")
                ArParam.Add(strparam)
                strparam = ""
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("sp_00942_s_Executive")
                ArTblNm.Add("Employee")
                ArParam.Add(strparam)

                If Request.QueryString("id") <> 0 And Session("SpareRtnflag") <> Nothing Then
                    strparam = dbac.fn_concat("SparesReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                    ArSQL.Add("SP_00948_s_SpareReturnDet")
                    ArParam.Add(strparam)
                    ArTblNm.Add("SRID")
                End If


                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()

                    dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                    dbac.sb_SelectInList(cboStockPoint, -1)

                    dbac.sb_SelectInAssign(cboReturnedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    dbac.sb_SelectInList(cboReturnedBy, -1)

                    dbac.sb_SelectInAssign(cboReceivedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    dbac.sb_SelectInList(cboReceivedBy, -1)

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

                    If cboReturnedBy.Items.Count = 2 Then
                        cboReturnedBy.SelectedIndex = "1"
                    End If
                    If cboReceivedBy.Items.Count = 2 Then
                        cboReceivedBy.SelectedIndex = "1"
                    End If


                    If Request.QueryString("id") <> 0 Then
                        If (ds.Tables("SRID").Rows.Count > 0) Then
                            divjobno.Style.Add("display", "none")
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                            If hidyear.Value = ds.Tables("SRID").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("SRID").Rows(0)("No")) Then
                                    txtVNo.Text = ds.Tables("SRID").Rows(0)("No")
                                    txtVNo.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("SRID").Rows(0)("No")) Then
                                    txtVNo.Text = ds.Tables("SRID").Rows(0)("No") & "/" & ds.Tables("SRID").Rows(0)("Year")
                                    txtVNo.Enabled = False
                                End If
                            End If

                            If hidyear.Value = ds.Tables("SRID").Rows(0)("JobYear") Then
                                If Not IsDBNull(ds.Tables("SRID").Rows(0)("JobNo")) Then
                                    txtJobNo.UsrCtrlText = ds.Tables("SRID").Rows(0)("JobNo")
                                    txtJobNo.UsrCtrlValue = ds.Tables("SRID").Rows(0)("JobId")
                                    txtJobNo.UsrCtrlEnabled = False
                                    txtJobNo.UsrCtrl_AcceptChanges()
                                    hidjobno.Value = ds.Tables("SRID").Rows(0)("JobNo")
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("SRID").Rows(0)("JobNo")) Then
                                    txtJobNo.UsrCtrlText = ds.Tables("SRID").Rows(0)("JobNo") & "/" & ds.Tables("SRID").Rows(0)("JobYear")
                                    txtJobNo.UsrCtrlValue = ds.Tables("SRID").Rows(0)("JobId")
                                    txtJobNo.UsrCtrlEnabled = False
                                    txtJobNo.UsrCtrl_AcceptChanges()
                                    hidjobno.Value = ds.Tables("SRID").Rows(0)("JobNo") & "/" & ds.Tables("SRID").Rows(0)("JobYear")
                                End If
                            End If



                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("SRID").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("Date")) Then
                                txtreqdt.Text = ds.Tables("SRID").Rows(0)("Date")
                            End If

                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("Remarks")) Then
                                txtRemarks.Text = ds.Tables("SRID").Rows(0)("Remarks")

                            End If
                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("Returned_ExecutiveID")) Then
                                cboReturnedBy.SelectedValue = ds.Tables("SRID").Rows(0)("Returned_ExecutiveID")
                            End If


                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("Received_ExecutiveID")) Then
                                cboReceivedBy.SelectedValue = ds.Tables("SRID").Rows(0)("Received_ExecutiveID")
                            End If

                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("StockPointID")) Then
                                cboStockPoint.SelectedValue = ds.Tables("SRID").Rows(0)("StockPointID")
                                hidStockPoint.Value = ds.Tables("SRID").Rows(0)("StockPointID")
                                cboStockPoint.Enabled = False
                            End If
                            sb_jobdetails(sender, e)

                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("Year")) Then
                                If ds.Tables("SRID").Rows(0)("Year") <> Session("FinYear") Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("SRID").Rows(0)("BranchID")) Then
                                If ds.Tables("SRID").Rows(0)("BranchID") <> Session("BranchID") Then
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
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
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
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SPARERETURNS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Protected Sub sb_jobdetails(ByVal sender As Object, ByVal e As System.EventArgs) Handles HidJob_chk.ValueChanged
        Dim ds1 As New DataSet
        Dim strparam As String = ""
        lblmsg.Text = ""

        Dim strdata As String
        Dim strsplit() As String
        'strdata = txtJobNo.Text
        strdata = hidjobno.Value
        strsplit = strdata.Split("/")

        strparam = dbac.fn_concat("JobNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)

        If strsplit.Length > 1 Then
            strparam &= dbac.fn_concat("JobYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
        Else
            strparam &= dbac.fn_concat("JobYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
        End If
        'If InStr(txtJobNo.UsrCtrlText, "/") Then

        'Else

        'End If
        strparam &= dbac.fn_concat("Jobbranchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 0)
        If Request.QueryString("id") <> 0 Then
            ds1 = dbac.fn_sp_DataSetTblNm("sp_00959_s_FindJobId", strparam, "Jobid")
        Else
            ds1 = dbac.fn_sp_DataSetTblNm("sp_00950_s_FindJobId", strparam, "Jobid")
        End If
 
        If Not ds1 Is Nothing Then
            If ds1.Tables("Jobid").Rows.Count > 0 Then
                hidjobid.Value = ds1.Tables("Jobid").Rows(0)("JobId")
                strparam = ""
                strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
                ds1 = dbac.fn_sp_DataSetTblNm("sp_00951_s_JobDetails", strparam, "JobDet")
                grdjobdetails.DataSource = ds1.Tables("JobDet")
                grdjobdetails.DataBind()
                grdjobdetails.Attributes.Add("display", "table-cell")
                pnlnjobbno.Update()
                lblmsg.Text = ""
                UpdatePaneljobno.Update()
                ScriptManager1.SetFocus(cboReturnedBy)

            Else
                grdjobdetails.DataSource = ds1.Tables("JobDet")
                grdjobdetails.DataBind()
                lblmsg.Text = "There Is No Job For This Id...Plz Enter Other Job Number"
                UpdatePaneljobno.Update()
            End If

            txtJobNo.UsrCtrlText = hidjobno.Value
            txtJobNo.UsrCtrlValue = hidjobid.Value
            txtJobNo.UsrCtrl_AcceptChanges()
        End If
    End Sub

    Protected Sub sb_jobdetails1(ByVal sender As Object, ByVal e As System.EventArgs) Handles HidJob_chkpop.ValueChanged
        Dim ds2 As New DataSet
        Dim strparam As String = ""

        strparam = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 0)
        ds2 = dbac.fn_sp_DataSetTblNm("sp_00898_s_JobDetails", strparam, "JobDet")
        If Not ds2 Is Nothing Then
            If ds2.Tables("JobDet").Rows.Count > 0 Then
                txtJobNo.UsrCtrlText = ds2.Tables(0).Rows(0)("JobNo")
                hidjobno.Value = ds2.Tables(0).Rows(0)("JobNo")
                hidjobid.Value = ds2.Tables(0).Rows(0)("JobId")
                grdjobdetails.DataSource = ds2.Tables("JobDet")
                grdjobdetails.DataBind()
                lblmsg.Text = ""
                grdjobdetails.Style.Add("display", "table-cell")
                pnlnjobbno.Update()
                UpdatePaneljobno.Update()
                ScriptManager1.SetFocus(cboReturnedBy)
            Else
                txtJobNo.UsrCtrlText = ""
                grdjobdetails.DataSource = ds2.Tables("JobDet")
                grdjobdetails.DataBind()
                lblmsg.Text = "There Is No Job For This Id...Plz Enter Other Job Number"
                UpdatePaneljobno.Update()
            End If
            txtJobNo.UsrCtrlText = hidjobno.Value
            txtJobNo.UsrCtrlValue = hidjobid.Value
            txtJobNo.UsrCtrl_AcceptChanges()
        End If
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessSpareRtn" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSpareRtn" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSpareRtn" + "_" + hidGID.Value) = dt
                grdjobdetails.Style.Add("display", "none")
                pnlnjobbno.Update()
            End If

            Me.THIRDLEVEL.gridFill()

            THIRDLEVEL.sb_ctrlEnable()
            hidmode.Value = "0"
            ScriptManager1.SetFocus(cboStockPoint)
            'UpdatePanelCtrl.Update()
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("mStockPoints")
            ArParam.Add(strparam)
            Dim ds1 As New DataSet
            ds1 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If cboStockPoint.Items.Count > 2 Then
                If Not IsDBNull(ds1.Tables("mStockPoints").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds1.Tables("mStockPoints").Rows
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

       
            cboStockPoint.Enabled = True
            pnlstockpoint.Update()



            If cboReceivedBy.Items.Count = 2 Then
                cboReceivedBy.SelectedIndex = "1"
                pnReceivedBy.Update()
            End If



            If cboReturnedBy.Items.Count = 2 Then
                cboReturnedBy.SelectedIndex = "1"
                pnReceivedBy.Update()
            End If

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

End Class
