Imports System.Data
Imports System.Xml
Imports System.IO

Partial Class Maintenance_Physical_StockFinal
    Inherits System.Web.UI.Page
    Dim DBAC As New DBAccess.DBAccess
    Dim txtPartNumber As TextBox
    Dim txtitem As TextBox
    Dim hiditemid As HiddenField
    Dim hiditemPhystockID As HiddenField
    Dim txtPhysicalStock As TextBox
    Dim txtUOM As TextBox
    Dim hidUOMId As HiddenField
    Dim hidBranchID As HiddenField
    Dim hidStockPointId As HiddenField
    Dim hidModeflag As HiddenField
    Dim gv As GridView
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intStockpointID As Int16
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Physicaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Session("sessionquery") = " tmi.branchid=" & Session("branchid") & " AND tmi.Year=" & Session("FinYear")
            sb_ModuleDet()
            hidyear.Value = Session("FinYear")
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "1"
            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
            btnsearch.Value = "List"

            ' Same button saves a new count or updates one opened from List:
            ' label it "Update" for an existing entry, "Save" for a new one.
            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            Dim bolEditMode As Boolean = (Session("Physicalstockflag") IsNot Nothing AndAlso Not String.IsNullOrEmpty(Request.QueryString("id")))
            btnupdate.Value = If(bolEditMode, "Update", "Save")
            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "none")
            'txtreqdt.Text = DBAC.fn_LocalDt(Session("timeoffset"))
            'hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")

            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            btndelete.Disabled = True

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
            specificRootName = "GD_Physicalstock"
           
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
                txtreqdt.Text = DBAC.fn_LocalDt(Session("timeoffset"))
                hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
                hiddiv.Value = "0"
                Session("SessPSID" & "_" & hidGID.Value) = Nothing
            End If


            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("Generalindex") = Nothing
            Session("Stockindex") = "13"

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))
            If Not Page.IsPostBack Then
                hid_GridFormat.Value = DBAC.fnFormatGridVer1("GD_Physicalstock", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                strparam = ""
                ArSQL.Add("sp_s_00191_Stock")
                ArParam.Add(strparam)
                ArTblNm.Add("PS")
            End If

            'If Session("Physicalstockflag") <> Nothing And Request.QueryString("id") <> "" Then
            '    strparam = DBAC.fn_concat("date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Request.QueryString("id"), 1)
            '    strparam &= DBAC.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 0)
            '    ArSQL.Add("SP_00199_S_PhysicalStock")
            '    ArParam.Add(strparam)
            '    ArTblNm.Add("PSS")
            'End If

            sb_FocusCBO("ddpPhyStock")
            'IdeaTec 28-Apr-2008 Nathan
            If Session("Physicalstockflag") <> Nothing And Request.QueryString("id") <> "" Then
                Dim strsplitDateSPB() As String = Request.QueryString("id").ToString.Split("~")
                intStockpointID = strsplitDateSPB(1)
                strparam = DBAC.fn_concat("date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strsplitDateSPB(2), 1)
                strparam &= DBAC.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(0), 1)
                strparam &= DBAC.fn_concat("StockpointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(1), 0)
                ArSQL.Add("SP_00199_S_PhysicalStock")
                ArParam.Add(strparam)
                ArTblNm.Add("PSS")
            End If
            'IdeaTec 28-Apr-2008 Nathan

            ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Session("Physicalstockflag") <> Nothing And Request.QueryString("id") <> "" Then
                DBAC.sb_SelectIn_AddList(ddpBranch, ds.Tables("PSS").Rows(0)("branchname"), ds.Tables("PSS").Rows(0)("BranchID"))
                DBAC.sb_SelectIn_AddList(ddpPhyStock, ds.Tables("PSS").Rows(0)("StockPoint"), ds.Tables("PSS").Rows(0)("StockPointID"))
                If Not ds Is Nothing Then
                    If Not IsDBNull(ds.Tables("PSS").Rows(0)("Date")) Then
                        txtreqdt.Text = ds.Tables("PSS").Rows(0)("Date")
                        divdt.Style.Add("display", "none")
                    End If
                End If
            End If


            If Not ds Is Nothing Then
                sb_Rights()
                If Not Page.IsPostBack Then
                    DBAC.sb_SelectInAssign_SI(ddpBranch, "Name", "BranchID", ds.Tables(3))
                    ddpBranch.SelectedValue = Session("branchid")
                    ddpBranch.Enabled = False
                    HidChangeIndex.Value = 2
                    sb_loadstockpoint()
                End If
            End If

            'IdeaTec 28-Apr-2008 Nathan
            
            If Session("Physicalstockflag") <> Nothing And Request.QueryString("id") <> "" Then
                ddpPhyStock.SelectedValue = intStockpointID
                ddpPhyStock.Enabled = False
                btndelete.Disabled = False
            End If
            'IdeaTec 28-Apr-2008 Nathan


        Catch ex As Exception
            'Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_loadstockpoint()
        Try
            DBAC = New DBAccess.DBAccess()
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String
            strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpBranch.SelectedItem.Value, 0)
            ds2 = DBAC.fn_sp_DataSet("USP_S_50084_BranchStockPoint", strparam)
            If Not ds2 Is Nothing Then
                DBAC.sb_SelectInAssign_SI(ddpPhyStock, "Name", "StockPointID", ds2.Tables(0))   'IDEATEC  - 4-APR-2008
            End If

            If ddpPhyStock.Items.Count > 2 Then
                If Not IsDBNull(ds2.Tables(0).Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds2.Tables(0).Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            ddpPhyStock.SelectedIndex = i
                            Exit For
                        End If
                    Next
                End If
            Else
                ddpPhyStock.SelectedIndex = "1"
            End If
        Catch ex As Exception
            'Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadGrid()
        Try

            Dim dt As DataTable
            dt = CType(Session("SessPS" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPS" + "_" + hidGID.Value) = dt
            If (ddpBranch.SelectedValue <> "-1" And ddpPhyStock.SelectedValue <> "-1" And txtreqdt.Text.Trim <> "") Then
                Dim strparam As String
                strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpBranch.SelectedValue, 1)
                strparam &= DBAC.fn_concat("StockpointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpPhyStock.SelectedValue, 1)
                strparam &= DBAC.fn_concat("PDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtreqdt.Text, 0)
                ds = DBAC.fn_sp_DataSet("sp_s_00194_Stock", strparam)
                If Not ds Is Nothing Then
                    Session("SessPS" + "_" + hidGID.Value) = ds.Tables(0)
                End If
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            'Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub hidGridFill_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Session("Physicalstockflag") = Nothing
        Session("SessPSID" + "_" + hidGID.Value) = Nothing
        If Not (Session("SessPS" + "_" + hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessPS" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPS" + "_" + hidGID.Value) = dt
        End If
        Me.THIRDLEVEL.gridFill()
        Me.THIRDLEVEL.sb_ctrlEnable()
        UpdatePanelCtrl.Update()
        sb_FocusCBO("ddpPhyStock")
        'hiddiv.Value = "0"
        'ddpPhyStock.SelectedValue = "-1"
        'ddpPhyStock.Enabled = True
        'txtreqdt.Text = DBAC.fn_LocalDt(Session("timeoffset"))
        'hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
        'Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
        'btndelete.Disabled = True
        'UpdatePanelCtrl.Update()

    End Sub
    Sub sb_FocusCBO(ByVal StrctrlNm As String)
        Try
            Dim usrSL As DropDownList = CType(Me.ddpPhyStock, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(usrSL)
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
            HidRights.Value = DBAC.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        DBAC.ModuleId = ModuleRights.ModuleEnumtype.PHYSICALSTOCK
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Public Sub STkclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSTkclr.ValueChanged

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        strparam = DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        ArSQL.Add("USP_S_50084_BranchStockPoint")
        ArTblNm.Add("StockPoint")
        ArParam.Add(strparam)
        Dim ds1 As New DataSet
        ds1 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        If ddpPhyStock.Items.Count > 2 Then
            If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
                Dim i As Integer = 0
                For Each row As DataRow In ds1.Tables("StockPoint").Rows
                    Dim SID As Integer = CInt(row("BranchID"))
                    i += 1
                    If SID > 0 Then
                        ddpPhyStock.SelectedIndex = i

                        Exit For
                    Else
                        ddpPhyStock.SelectedIndex = "-1"
                    End If
                Next
            End If
        Else
            ddpPhyStock.SelectedIndex = "1"
        End If
        ddpPhyStock.Enabled = True
        pnlstockpoint.Update()
    End Sub

End Class
