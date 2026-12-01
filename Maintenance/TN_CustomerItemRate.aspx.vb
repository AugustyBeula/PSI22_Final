Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Maintenance_TN_CustomerItemRate
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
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
            Session("sessionquery") = " branchid=" & Session("branchid")

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "1"
            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
            btnsearch.Value = "List"

            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnupdate.Value = "Save"
            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            btndelete.Disabled = True
            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "none")
            Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
            btnReport.Style.Add("Display", "none")


            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load3", "<script language='javascript'>fnload(1);</script>")


            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("Stockindex") = "14"
            Session("FAIndex") = Nothing
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Year.Value = Session("Finyear")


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

            specificRootName = "GD_CustomerRate"
          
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
                pnlPartNumber.Style.Add("display", "none")
                Session("SessCustRateID" + "_" + hidGID.Value) = Nothing
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_id.Value = Request.QueryString("id").ToString()
                Else
                    hid_id.Value = "0"
                End If
            End If

            Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
            ScriptManager1.SetFocus(pn)

            strparam = ""
            ArSQL.Add("SP_01191_S_BRANCH")
            ArTblNm.Add("Branch")
            ArParam.Add(strparam)
            strparam = ""

            If Session("CustRateflag") <> Nothing And Request.QueryString("id") <> "" Then
                Dim strCustRateIdDate() As String = Request.QueryString("id").ToString.Split("~")
                hid_CustomerID.Value = strCustRateIdDate(0)
                txtDate.Text = strCustRateIdDate(1)
                strparam = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustRateIdDate(0), 1)
                strparam &= dbac.fn_concat("date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strCustRateIdDate(1), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("SP_01197_S_CustItemRates")
                ArParam.Add(strparam)
                ArTblNm.Add("CustRate")
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_CustomerRate", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                sb_Rights()
                If (Not Page.IsPostBack) Then
                    dbac.sb_SelectInAssign_SI(cboBranch, "Name", "BranchID", ds.Tables("Branch"))
                End If
            End If

            If Session("CustRateflag") <> Nothing And Request.QueryString("id") <> "" Then
                If ds.Tables("CustRate").Rows.Count > 0 Then
                    usrctrlCustomer.UsrCtrlEnabled = False
                    usrctrlCustomer.UsrCtrl_AcceptChanges()
                    'shan
                    btnNew.Style.Add("display", "none")
                    btnsearch.Style.Add("display", "none")
                    'shan
                    '  pnlCust.Update()
                    If Not IsDBNull(ds.Tables("CustRate").Rows(0)("Name")) Then
                        usrctrlCustomer.UsrCtrlText = ds.Tables("CustRate").Rows(0)("Name")
                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                    End If

                    If Not IsDBNull(ds.Tables("CustRate").Rows(0)("CustomerID")) Then
                        hid_CustomerID.Value = ds.Tables("CustRate").Rows(0)("CustomerID")
                        usrctrlCustomer.UsrCtrlValue = ds.Tables("CustRate").Rows(0)("CustomerID")
                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                    End If
                    'btnsearch.Visible = False
                    'btnsearch.Style.Add("display", "none")
                    'btnNew.Style.Add("display", "none")
                    'btnLoadList.Style.Add("display", "none")
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "ButtonDisp", "<script language='javascript'>fnBtnDisp();</script>")
                End If
            End If

            cboBranch.SelectedValue = Session("BranchID")
            cboBranch.Enabled = False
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
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
            'Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CUSTOMERITEMRATE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try
            If Not (Session("SessCustRate" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessCustRate" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessCustRate" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Session("CustRateflag") = Nothing
            cboBranch.SelectedValue = Session("BranchID")
            usrctrlCustomer.UsrCtrlEnabled = True
            usrctrlCustomer.UsrCtrlText = ""
            usrctrlCustomer.UsrCtrlValue = ""
            usrctrlCustomer.UsrCtrl_AcceptChanges()
            'btnNew.Style.Add("display", "table-cell")
            'btnSearch.Style.Add("display", "table-cell")
            pnlCust.Update()
            lblGridError.Text = ""
            pnlErrorLbl.Update()
            btnNew.Style.Add("display", "table-cell")
            Me.THIRDLEVEL.sb_ctrlEnable()
            sb_FocusDDL("usrctrlCustomer")

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(Me.THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnLoadList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadList.Click
        Try
            Dim dt As New DataTable
            strparam = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_CustomerID.Value, 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDate.Text, 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01198_S_CustItemRatesLoad", strparam, "LoadAll")
            dt = ds.Tables("LoadAll")
            If dt.Rows.Count > 0 Then
                Session("SessCustRate") = dt
                Me.THIRDLEVEL.gridFill()
                lblGridError.Text = ""
                pnlErrorLbl.Update()
                Me.THIRDLEVEL.CustRateDisable()
            Else
                lblGridError.Text = "Customer Item Rate Doesn't Existing for this Customer"
                pnlErrorLbl.Update()
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub customerchange(ByVal sender As Object, ByVal e As EventArgs) Handles hid_CustomerChange.ValueChanged
        Try

            Dim dt As New DataTable
            If Not (Session("SessCustRate" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(Session("SessCustRate" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessCustRate" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            lblGridError.Text = ""
            pnlErrorLbl.Update()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub sb_GridFill(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GridFill.ValueChanged
        Try
            Me.THIRDLEVEL.gridFill()
            lblGridError.Text = ""
            pnlErrorLbl.Update()


            'shan Me.THIRDLEVEL.sb_FocusDDL("txt_PartNumber")
            'shan Me.THIRDLEVEL.sb_CssDDLClear("txt_PartNumber")

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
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
