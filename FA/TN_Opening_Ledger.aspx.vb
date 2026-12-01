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
Partial Class Finance_TN_Opening_Ledger
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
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
            'Me.RegisterStartupScript("SIDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Session("sessionquery") = "tmFAO.FA_branchid=" & Session("branchid") & " AND Year=" & Session("FinYear")
            hiddate.Value = dbac.fn_LocalDtTime(Session("offset"))
            hidyear.Value = Session("FinYear")

            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()

            Else
                hidid.Value = 0
            End If

            'NATHAN IDEATEC 1-7-2008

            'Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            'If (Session("SpareIssueflag") <> Nothing And Request.QueryString("id") <> 0) Then
            '    hidmode.Value = Session("SpareIssueflag")
            'Else
            '    hidmode.Value = "0"
            'End If
            'Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")

            'Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
            ''btnsearch.Style.Add("disabled", "none")
            ''btnsearch.Visible = False
            'btnsearch.Attributes.Add("disabled", "none")
            'Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            'btndelete.Style.Add("display", "none")
            'UpdatePanelCtrl.Update()
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = 1

            Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")

            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnupdate.Value = "Save"
            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "none")
            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            btndelete.Disabled = True

            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("FAIndex") = 1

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
            specificRootName = "GD_OpeningLedger"      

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
            'NATHAN IDEATEC 1-7-2008

            If Not Page.IsPostBack Then
                Session("SessOpenLedID" + "_" + hidGID.Value) = Nothing
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_OpeningLedger", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                strparam = ""
                ArSQL.Add("SP_FA_01041_S_Branch")
                ArTblNm.Add("Branch")
                ArParam.Add(strparam)
                strparam = ""

                If hidid.Value <> "0" Then
                    strparam = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 1)
                    strparam &= dbac.fn_concat("FA_FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("FinYear"), 0)
                    ArSQL.Add("SP_FA_01046_S_OpeningLedger")
                    ArTblNm.Add("OpeningLedger")
                    ArParam.Add(strparam)
                End If

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)


                If Not ds Is Nothing Then
                    sb_Rights()

                    dbac.sb_SelectInAssign_SI(cboBranchName, "Name", "FA_BranchID", ds.Tables("Branch"))
                    dbac.sb_SelectInList(cboBranchName, -1)

                    'Dim lst As New ListItem
                    'lst = New ListItem("{General}", 0)
                    'cboBranchName.Items.Add(lst)

                    If cboBranchName.Items.Count = 2 Then
                        cboBranchName.SelectedIndex = "1"
                    End If
                    ' If (Session("isSupervisor") = False) Then
                    cboBranchName.SelectedValue = Session("BranchID")
                    'End If

                    sb_FocusDDOWN("cboBranchName")

                    If Not ds Is Nothing Then
                        If hidid.Value <> "0" Then
                            If ds.Tables("OpeningLedger").Rows.Count > 0 Then
                                If Not IsDBNull(ds.Tables("OpeningLedger").Rows(0)("FA_BranchID")) Then
                                    'cboBranchName.SelectedValue = ds.Tables("OpeningLedger").Rows(0)("FA_BranchID")
                                    dbac.sb_SelectIn_AddList(cboBranchName, ds.Tables("OpeningLedger").Rows(0)("BName"), ds.Tables("OpeningLedger").Rows(0)("FA_BranchID"))
                                    cboBranchName.Enabled = False
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    'Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
    '    Me.THIRDLEVEL.gridFill()
    'End Sub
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

            'If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            'If (strDateRights.ToLower = "y") Then
            '    divdt.Style.Add("Display", "table-cell")
            'Else
            '    divdt.Style.Add("Display", "none")
            'End If
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.OPENINGLEDGER
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Session("SessOpenLedID" + "_" + hidGID.Value) = Nothing
            Session("Openingledgerflag") = Nothing
            If Not (Session("SessOpenLed" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessOpenLed" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessOpenLed" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            sb_FocusDDOWN("cboBranchName")
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GridFill.ValueChanged
        Dim dt As New DataTable
        Try
            If Not (HttpContext.Current.Session("SessOpenLed" + "_" + hidGID.Value) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessOpenLed" + "_" + hidGID.Value), DataTable)
            End If
            If Not (HttpContext.Current.Session("FillGridOpen" + "_" + hidGID.Value) Is Nothing) Then
                Dim strret As String = HttpContext.Current.Session("FillGridOpen" + "_" + hidGID.Value)
                Dim strLedSplit() As String = strret.Split(":")
                Dim inti As Integer
                Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm") & "='X'"
                dt.AcceptChanges()
                Dim dr As DataRow = dt.NewRow()
                dr("LedType") = "DB"
                dr("LedType_id") = 2
                dr("Ledger") = strLedSplit(5)
                dr("LedgerId") = strLedSplit(3)
                dr("OpeningID") = 0
                dr("Amount") = 0
                dr("AllowDeletion") = 0
                dr("ICURRENT_AMD") = "I"
                dt.Rows.Add(dr)
                dt.AcceptChanges()
                If (dt.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dt.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For inti = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(inti))
                            dt.Rows(delIndex).Delete()
                        Next
                    End If
                    dt.AcceptChanges()
                End If
                dt.AcceptChanges()
                HttpContext.Current.Session("SessOpenLed" + "_" + hidGID.Value) = dt
            End If

            Me.THIRDLEVEL.gridFill()

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_FocusDDOWN(ByVal StrctrlNm As String)
        Try
            Dim usrSL As DropDownList = CType(Me.cboBranchName, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(usrSL)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnLoadGrid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadGrid.Click
        Dim strParam As String = ""
        strParam = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, cboBranchName.SelectedValue, 1)
        strParam &= dbac.fn_concat("FA_FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Session("FinYear"), 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_FA_01046_S_OpeningLedger", strParam, "OpeningLedger")
        If ds.Tables("OpeningLedger").Rows.Count > 0 Then
            Session("SessOpenLed" + "_" + hidGID.Value) = ds.Tables("OpeningLedger")
            THIRDLEVEL.gridFill()
        Else
            lblLoadMessage.Text = "There is no Opening Ledgers in this Branch"
            pnlLoadMessage.update()
        End If
    End Sub
End Class
