Imports System.Data
Imports System.Xml
Imports System.IO

Partial Class Maintenance_Opening_StockFinal
    Inherits System.Web.UI.Page
    Dim DBAC As New DBAccess.DBAccess
    Dim PartNumber As TextBox
    Dim item As TextBox
    Dim itemid As HiddenField
    Dim OpeningstockID As HiddenField
    Dim OpeningStock As TextBox
    Dim UOM As TextBox
    Dim UOMId As HiddenField
    Dim BranchID As HiddenField
    Dim StockPointId As HiddenField
    Dim grddisp As GridView
    Dim ds As New DataSet
    Dim gv As GridView
    Dim CompanyID As String
    Dim modRights As New ModuleRights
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
            specificRootName = "GD_Openingstock"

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
            'Check to Current FY with Start FY 26-Feb-2011 Ramakrishnan
            CompanyID = Session("companyid")
            hidyear.Value = Session("FinYear")
            Session("SessOSID" + "_" + hidGID.Value) = Nothing
            Dim dsStartFY As DataSet
            Dim strCompanyID As String
            strCompanyID = DBAC.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, CompanyID, 0)
            dsStartFY = DBAC.fn_sp_DataSet("USP_00021_S_CompanyStartFY", strCompanyID)

            If Not dsStartFY Is Nothing Then
                hidStartFY.Value = dsStartFY.Tables(0).Rows(0)("FirstFY")
                If (hidyear.Value <> hidStartFY.Value) Then
                    Response.Redirect("..\General\OpeningStockRelocatingForm.aspx")
                    'Exit Sub
                Else
                    Session("sessionquery") = " tmItemOpenStocks.branchid=" & Session("branchid") & " and year=" & Session("Finyear")
                    Hiddate.Value = "01-Apr-" & Session("FinYear")
                    txtdate.Text = Format(Now, "dd-MMM-yyyy")
                    Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                    hidmode.Value = "1"
                    Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(24);</script>")

                    Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                    btnupdate.Value = "Save"
                    Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
                    btnPrint.Style.Add("display", "none")
                    Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                    btndelete.Disabled = True
                    'btndelete.Style.Add("display", "none")

                    'Session("PurchaseIndex") = "1"
                    Session("SalesIndex") = Nothing
                    Session("MasterIndex") = "16"
                    Session("SerialIndex") = "16"


                    Dim ArSQL As ArrayList = New ArrayList()
                    Dim ArParam As ArrayList = New ArrayList()
                    Dim ArTblNm As ArrayList = New ArrayList()
                    Dim strparam As String = ""
                    modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))

                    If Not Page.IsPostBack Then
                        hidGridFormat.Value = DBAC.fnFormatGridVer1("GD_Openingstock", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                        ArSQL.Add("sp_s_00201_Stock")
                        ArTblNm.Add("stock")
                        ArParam.Add(strparam)
                        sb_FocusDropdown("ddOpenStock")

                        pnlOpeningSTSNo.Style.Add("display", "none")
                        upnlOpeningSTNo.Update()

                    End If
                    If Session("Openingstockflag") <> Nothing And Request.QueryString("id") <> "" Then

                        Dim strsplitDateSPB() As String = Request.QueryString("id").ToString.Split("~")
                        strparam = DBAC.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(0), 1)
                        strparam &= DBAC.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(1), 1)
                        strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                        '   strparam &= DBAC.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplitDateSPB(2), 0)
                        ArSQL.Add("SP_00208_S_OpeningStock")
                        ArParam.Add(strparam)
                        ArTblNm.Add("OP")
                    End If

                    ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                    If Not ds Is Nothing Then
                        sb_Rights()
                        If Not Page.IsPostBack Then
                            If ds.Tables("stock").Rows.Count > 0 Then
                                DBAC.sb_SelectInAssign_SI(ddBranch, "Name", "BranchID", ds.Tables("stock"))     'IDEATEC  - 4-APR-2008
                                ddBranch.SelectedValue = Session("branchid")
                                ddBranch.Enabled = False
                                ddOpenStock.Items.Insert(0, "Select")
                                sb_loadSp()
                            End If
                        End If

                        If Session("Openingstockflag") <> Nothing And Request.QueryString("id") <> "" Then
                            If Not IsDBNull(ds.Tables("OP").Rows(0)("BranchID")) Then
                                DBAC.sb_SelectIn_AddList(ddBranch, ds.Tables("OP").Rows(0)("BranchName"), ds.Tables("OP").Rows(0)("BranchID"))
                            End If
                            If Not IsDBNull(ds.Tables("OP").Rows(0)("StockPointID")) Then
                                DBAC.sb_SelectIn_AddList(ddOpenStock, ds.Tables("OP").Rows(0)("StockPoint"), ds.Tables("OP").Rows(0)("StockPointID"))
                            End If
                            ' btndelete.Disabled = False
                            ddOpenStock.Enabled = False
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub loadDropdown()
        Try
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))

            ArSQL.Add("sp_s_00201_Stock")
            ArTblNm.Add("stock")
            ArParam.Add(strparam)
            ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                DBAC.sb_SelectInAssign_SI(ddBranch, "Name", "BranchID", ds.Tables("stock"))
                ddBranch.SelectedValue = Session("branchid")
                ddBranch.Enabled = False
                ddOpenStock.Items.Insert(0, "Select")
                sb_loadSp()
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Sub sb_loadSp()
        Try
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String
            strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedItem.Value, 0)
            ds2 = DBAC.fn_sp_DataSet("USP_S_50084_BranchStockPoint", strparam)
            If Not ds Is Nothing Then
                DBAC.sb_SelectInAssign_SI(ddOpenStock, "Name", "StockPointID", ds2.Tables(0))       'IDEATEC  - 4-APR-2008
            Else
                ddOpenStock.Items.Clear()
            End If
            If ddOpenStock.Items.Count > 2 Then
                If Not IsDBNull(ds2.Tables(0).Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds2.Tables(0).Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            ddOpenStock.SelectedIndex = i
                            Exit For
                        End If
                    Next
                End If
            Else
                ddOpenStock.SelectedIndex = "1"
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub hidGridFill_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Private Sub sessionclear()
        Try
            Session("DT_OpeningSTSNoID" + "_" + hidGID.Value) = Nothing
            If Not (Session("DT_OpeningSTSNo" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_OpeningSTSNo" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_OpeningSTSNo" + "_" + hidGID.Value) = dt
                grdOpeningSTSNo.DataSource = dt
                grdOpeningSTSNo.DataBind()
                upnlOpeningSTNo.Update()
            End If

            If Not (Session("DT_OpeningSTSNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_OpeningSTSNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_OpeningSTSNoSummary" + "_" + hidGID.Value) = dt
                grdOpeningSTSNOSummary.DataSource = dt
                grdOpeningSTSNOSummary.DataBind()
                upnlOpeningSTSNOSummary.Update()
            End If

            If Not (Session("SessOS" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessOS" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessOS" + "_" + hidGID.Value) = dt
            End If
            lblQtyErrMsg.Text = ""
            Me.THIRDLEVEL.gridFill()
            pnlOpeningSTSNo.Style.Add("display", "none")
            upnlOpeningSTNo.Update()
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
            If ddOpenStock.Items.Count > 2 Then
                If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds1.Tables("StockPoint").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            ddOpenStock.SelectedIndex = i

                            Exit For
                        Else
                            ddOpenStock.SelectedIndex = "-1"
                        End If
                    Next
                End If
            Else
                ddOpenStock.SelectedIndex = "1"
            End If
            ddOpenStock.Enabled = True
            pnlstockpoint.Update()
            '  ddOpenStock.SelectedValue = "-1"
            ddOpenStock.Enabled = True
            Session("Openingstockflag") = Nothing
            'Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            'btndelete.Disabled = True
            ddOpenStock.Focus()
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            sb_FocusDropdown("ddOpenStock")
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sessionclear1(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        sessionclear()
        ddOpenStock.Focus()
        UpdatePanelCtrl.Update()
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
        DBAC.ModuleId = ModuleRights.ModuleEnumtype.OPENINGSTOCK
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_FocusDropdown(ByVal StrctrlNm As String)
        Try
            Dim usrSL As DropDownList = CType(Me.ddOpenStock, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(usrSL)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            IDSerialNoGrid.sb_SerialNo()
            pnlOpeningSTSNo.Style.Add("display", "table-cell")
            upnlOpeningSTNo.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged
        Try
            If grdOpeningSTSNo.Rows.Count > 0 Then
                IDSerialNoGrid.sb_SNoSessionAdd()
                If hidSNOGridDisplayFlag.Value = "1" Then
                    pnlOpeningSTSNo.Style.Add("display", "table-cell")
                Else
                    pnlOpeningSTSNo.Style.Add("display", "none")
                End If
                hidSNOGridDisplayFlag.Value = "0"
                upnlOpeningSTNo.Update()
            Else
                lblQtyErrMsg.Text = "serial Item details should not be Empty"
            End If
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdOpeningSTSNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdOpeningSTSNo.RowCommand
        If e.CommandName = "ADD" Then
            IDSerialNoGrid.grdSerialNo_RowCommand()
        End If
    End Sub

    Protected Sub grdOpeningSTSNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdOpeningSTSNo.RowDeleting
        Try
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    'Protected Sub sb_SNoSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialGridClear.ValueChanged
    '    Try
    '        'If Not HttpContext.Current.Session("DT_OpeningSTSNo") Is Nothing Then
    '        '    Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNo"), DataTable)
    '        '    dtSerialNo.Rows.Clear()
    '        '    dtSerialNo.AcceptChanges()
    '        '    HttpContext.Current.Session("DT_OpeningSTSNo") = dtSerialNo
    '        Me.THIRDLEVEL.sb_ctrlEnable()
    '        'End If
    '    Catch ex As Exception
    '        lblQtyErrMsg.Text = ex.Message
    '    End Try
    'End Sub
 
End Class
