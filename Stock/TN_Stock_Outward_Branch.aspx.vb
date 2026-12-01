Imports System.Data
Imports System.Xml
Imports System.IO

Partial Class Stock_TN_Stock_Outward_Branch
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex, intADelet As Int16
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
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmStockOut_Branches")
            pnlLastVoucherNo.Update()

            Session("sessionquery") = " tmSOB.branchid=" & Session("branchid") & " and year=" & Session("Finyear")
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("Stockindex") = "7"
            Session("GeneralIndex") = Nothing
            Session("SerialIndex") = "13"

            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            hidyear.Value = Session("Finyear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            btnChkList.Style.Add("display", "none")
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

            specificRootName = "GD_StockOutB"
          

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
            If Not IsPostBack Then

                If (Not Request.QueryString("id") Is Nothing) Then
                    hidid.Value = Request.QueryString("id").ToString()
                Else
                    hidid.Value = 0
                End If
                'btnChkList.visible = False
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (hidid.Value <> 0 And Session("SOBranchflag") <> Nothing) Then
                hidmode.Value = Session("SOBranchflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("SOBranchflag") = 1
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close3", "<script language='javascript'>fnload(1);</script>")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)

            If (Not Page.IsPostBack) Then
                HttpContext.Current.Session("SessSOBID" + "_" + hidGID.Value) = Nothing
                pnlPartNumber.Style.Add("display", "none")
                txtReference.Focus()
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_StockOutB", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("mStockPoints")
                ArParam.Add(strparam)

                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("sp_00856_S_Executive")
                ArTblNm.Add("Executive")
                ArParam.Add(strparam)

                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("sp_00860_S_Branch")
                ArTblNm.Add("Branch")
                ArParam.Add(strparam)

                '' ''Selvakumar - 12-Mar-2011
                ArSQL.Add("SP_10906_S_Aoptions")
                ArTblNm.Add("Aoptions")
                ArParam.Add("")

                ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.StockOutBranch, 0))
                ArSQL.Add("SP_00502_S_GetKeyOptions")
                ArTblNm.Add("SelStkOutBr")

                strparam = dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("finyear"), 0)
                ArSQL.Add("SP_10913_S_StockRequestNO")
                ArTblNm.Add("RequestNo")
                ArParam.Add(strparam)

                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()
            End If

            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                ArSQL.Add("SP_00857_S_SOBranch")
                ArTblNm.Add("SOBranch")
                ArParam.Add(strparam)
            End If

            If (ArSQL.Count > 0) Then
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            End If


            If Not ds Is Nothing Then

                sb_Rights()

                If ds.Tables("SelStkOutBr").Rows.Count > 0 Then
                    hidAdhocStkOutBranch.Value = ds.Tables("SelStkOutBr").Rows(0)("Value").ToString.ToLower
                Else
                    hidAdhocStkOutBranch.Value = ""
                End If

                If (Not Page.IsPostBack) Then
                    'If (ds.Tables("mStockPoints").Rows.Count > 0) Then
                    dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
                    dbac.sb_SelectInAssign(cboBranchT0, "Name", "BranchID", ds.Tables("Branch"))
                    'End If

                    ''Selvakumar - 24-Mar-2011
                    If ds.Tables("RequestNo").Rows.Count > 0 Then
                        dbac.sb_SelectInAssign(cboRequestOn, "ReqNo", "StockRequestID", ds.Tables("RequestNo"))
                        dbac.sb_SelectInList(cboRequestOn, -1)
                    End If

                    If cboStockPoint.Items.Count > 2 Then
                        If Not IsDBNull(ds.Tables("mStockPoints").Rows(0)("BranchID")) Then
                            Dim i As Integer = 0
                            For Each row As DataRow In ds.Tables("mStockPoints").Rows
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
                    If cboBranchT0.Items.Count = 2 Then
                        cboBranchT0.SelectedIndex = "1"
                    End If
                    If (ds.Tables("Executive").Rows.Count > 0) Then
                        dbac.sb_SelectInAssign(cboIncharge, "Name", "ExecutiveID", ds.Tables("Executive"))
                    End If
                    If cboIncharge.Items.Count = 2 Then
                        cboIncharge.SelectedIndex = "1"
                    End If

                    ''Selvakumar - 12-Mar-2011
                    If (hidid.Value = "0") Then
                        If cboAgainst.SelectedValue = 1 Then
                            pRequestOn.Style.Add("display", "none")
                        Else
                            pRequestOn.Style.Add("display", "table-cell")
                        End If
                    End If
                    
                    If ds.Tables("AOptions1").Rows.Count > 0 Then
                        hidAoptions.Value = OptionValue(ds.Tables("AOptions1"), 163)
                        If hidAoptions.Value = "NOT REQUIRED" Then
                            cboAgainst.SelectedValue = 1
                            cboAgainst.Enabled = False
                            pRequestOn.Style.Add("display", "none")
                        ElseIf hidAoptions.Value = "COMPULSORY" Then
                            cboAgainst.SelectedValue = 2
                            cboAgainst.Enabled = False
                            pRequestOn.Style.Add("display", "table-cell")
                        ElseIf hidAoptions.Value = "OPTIONAL" Then
                            cboAgainst.SelectedValue = 1
                           ' cboAgainst.Enabled = True 'New Shanmuga
                           cboAgainst.Enabled = False 'Old Shanmuga 
                        End If
                    End If


                    txtFormJJ.Enabled = False
                    txtForm57f3.Enabled = False
                    btnFormJJ.Style.Add("display", "none")
                    btnForm57f3.Style.Add("display", "none")
                End If
            End If

            If Not ds Is Nothing Then

                If (hidid.Value <> "0" And Session("SOBranchflag") <> Nothing) Then
                    
                    If (ds.Tables("SOBranch").Rows.Count > 0) Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        btnChkList.Style.Add("display", "table-cell")
                        'btnChkList.visible = True
                        If hidyear.Value = ds.Tables("SOBranch").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("No")) Then
                                txtVNO.Text = ds.Tables("SOBranch").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("No")) Then
                                txtVNO.Text = ds.Tables("SOBranch").Rows(0)("No") & "/" & ds.Tables("SOBranch").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("SOBranch").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("SOBranch").Rows(0)("Reference")
                        End If


                        

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("StockPointID")) Then
                            'cboStockPoint.SelectedValue = ds.Tables("SOBranch").Rows(0)("StockPointID")
                            dbac.sb_SelectIn_AddList(cboStockPoint, ds.Tables("SOBranch").Rows(0)("StockPoint"), ds.Tables("SOBranch").Rows(0)("StockPointID"))
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Incharge_ExecutiveID")) Then
                            'cboIncharge.SelectedValue = ds.Tables("SOBranch").Rows(0)("Incharge_ExecutiveID")
                            dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("SOBranch").Rows(0)("Executive"), ds.Tables("SOBranch").Rows(0)("Incharge_ExecutiveID"))
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("ToBranchID")) Then
                            'cboBranchT0.SelectedValue = ds.Tables("SOBranch").Rows(0)("ToBranchID")
                            dbac.sb_SelectIn_AddList(cboBranchT0, ds.Tables("SOBranch").Rows(0)("ToBranch"), ds.Tables("SOBranch").Rows(0)("ToBranchID"))
                            cboBranchT0.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Duration")) Then
                            txtDuration.Text = ds.Tables("SOBranch").Rows(0)("Duration")
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Purpose")) Then
                            dbac.sb_SelectIn_AddList(cboPurpose, ds.Tables("SOBranch").Rows(0)("Purpose"), ds.Tables("SOBranch").Rows(0)("PurposeID"))
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("AgainstName")) Then
                            dbac.sb_SelectIn_AddList(cboAgainst, ds.Tables("SOBranch").Rows(0)("AgainstName"), ds.Tables("SOBranch").Rows(0)("Against"))
                            If cboAgainst.SelectedValue = 1 Then
                                pRequestOn.Style.Add("display", "none")
                            Else
                                pRequestOn.Style.Add("display", "table-cell")
                            End If
                            cboAgainst.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("ProcessToDo")) Then
                            txtNatureProcess.Text = ds.Tables("SOBranch").Rows(0)("ProcessToDo")
                        End If


                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Transport")) Then
                            txtTransport.Text = ds.Tables("SOBranch").Rows(0)("Transport")
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("PreparedByID")) Then
                            Preparedby.UsrCtrlValue = ds.Tables("SOBranch").Rows(0)("PreparedByID")
                            Preparedby.UsrCtrlText = ds.Tables("SOBranch").Rows(0)("PrepareBy")
                            Preparedby.UsrCtrl_AcceptChanges()
                            'txtTransport.Text = ds.Tables("SOBranch").Rows(0)("Transport")
                        End If
                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("CheckedByID")) Then
                            Checkedby.UsrCtrlValue = ds.Tables("SOBranch").Rows(0)("CheckedByID")
                            Checkedby.UsrCtrlText = ds.Tables("SOBranch").Rows(0)("Checkedby")
                            Checkedby.UsrCtrl_AcceptChanges()
                            'txtTransport.Text = ds.Tables("SOBranch").Rows(0)("Transport")
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("SOBranch").Rows(0)("Remarks")
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("FormJJID")) Then
                            hid_Formjj.Value = ds.Tables("SOBranch").Rows(0)("FormJJID")
                            If CInt(hid_Formjj.Value) > 0 Then
                                chkFormJJ.Checked = True
                            End If
                        Else
                            hid_Formjj.Value = 0
                        End If
                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("FormJJNO")) Then
                            txtFormJJ.Text = ds.Tables("SOBranch").Rows(0)("FormJJNO")
                            btnFormJJ.Style.Add("display", "table-cell")
                        End If


                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Form57ID")) Then
                            hid_Form57F3.Value = ds.Tables("SOBranch").Rows(0)("Form57ID")
                            If CInt(hid_Form57F3.Value) > 0 Then
                                chkForm57f3.Checked = True
                            End If
                        Else
                            hid_Form57F3.Value = 0
                        End If
                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Form57NO")) Then
                            txtForm57f3.Text = ds.Tables("SOBranch").Rows(0)("Form57NO")
                            btnForm57f3.Style.Add("display", "table-cell")
                        End If

                        If hid_FormRight.Value = 0 Then
                            chkFormJJ.Enabled = False
                            chkForm57f3.Enabled = False
                        End If

                        For intindex = 0 To ds.Tables("SOBranch1").Rows.Count - 1
                            If Not IsDBNull(ds.Tables("SOBranch1").Rows(intindex)("AllowDeletion")) Then
                                intADelet = ds.Tables("SOBranch1").Rows(intindex)("AllowDeletion")
                            End If
                            If intADelet = 1 Then
                                cboBranchT0.Enabled = False
                                cboStockPoint.Enabled = False
                                Exit For
                            End If
                        Next

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Year")) Then
                            If ds.Tables("SOBranch").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("BranchID")) Then
                            If ds.Tables("SOBranch").Rows(0)("BranchID") <> Session("BranchID") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("SOBranch").Rows(0)("Audited")) Then
                            If ds.Tables("SOBranch").Rows(0)("Audited") = 1 Then
                                If (Session("isSupervisor") = False) Then
                                    Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                    Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                    btndel.Disabled = True
                                    btnMod.Disabled = True
                                End If
                                lblStatus.Text = "Audited"
                            Else
                                lblStatus.Text = ""
                            End If
                        End If

                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message & "1"
        End Try
    End Sub
    Protected Sub Against_SelectTextChange(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboAgainst.SelectedIndexChanged
        If cboAgainst.SelectedItem.Value = "1" Then
            pRequestOn.Visible = False
        Else
            pRequestOn.Visible = True
        End If
    End Sub
    Protected Function OptionValue(ByVal dt As DataTable, ByVal intKey As Integer)
        Dim dr() As DataRow
        Dim str As String = ""
        dr = dt.Select("[Key]=" & intKey)
        If dr.Length > 0 Then
            str = UCase(dr(0)("Value"))
        End If
        Return str
    End Function
    Protected Sub sb_seeclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hid_against.ValueChanged
        Try
            If hidid.Value = "0" Or hidid.Value = "" Then
                Dim dt As DataTable
                If Not Session("SessSOB" + "_" + hidGID.Value) Is Nothing Then
                    dt = CType(Session("SessSOB" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessSOB" + "_" + hidGID.Value) = dt
                End If
                Me.THIRDLEVEL.gridFill()
            End If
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
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If

            If (arRights(5).ToLower = "y") Then
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
            End If
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

            If (arRights(1).ToLower = "y") Then
                hid_FormRight.Value = 1
            Else
                hid_FormRight.Value = 0
                chkFormJJ.Enabled = False
                chkForm57f3.Enabled = False
            End If

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If

            sb_OptionalChanges(True)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKOUTBRANCH
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_OptionalChanges(ByVal flag)
        Try
            If (flag = True) Then
                If (ds.Tables("aOptionsMACGRP").Rows.Count > 0) Then
                    Dim dr() As DataRow = ds.Tables("aOptionsMACGRP").Select("FieldName='Incharge'")
                    If CInt(Session("BranchID")) = 2 Then
                        If (dr.Length = 1) Then
                            cboIncharge.SelectedValue = dr(0)("DefaultValue")
                            pnlIncharge.Update()
                        End If
                    End If
                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='Purpose'")
                    If (dr.Length = 1) Then
                        cboPurpose.SelectedValue = dr(0)("DefaultValue")
                        UpnlPurpose.Update()
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Session("SOBranchflag") = Nothing
            HttpContext.Current.Session("SessSOBID" + "_" + hidGID.Value) = Nothing
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            hidmode.Value = "0"
            hidid.Value = "0"
            'Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessSOB" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSOB" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSOB" + "_" + hidGID.Value) = dt
            End If

            If Not Session("SessStkOutBSerialNo" + "_" + hidGID.Value) Is Nothing Then
                Dim dttemp As DataTable
                dttemp = CType(Session("SessStkOutBSerialNo" + "_" + hidGID.Value), DataTable)
                dttemp.Rows.Clear()
                dttemp.AcceptChanges()
                Session("SessStkOutBSerialNo" + "_" + hidGID.Value) = dttemp
            End If

            If Not (Session("SessStkOutBSerialNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dttemp As DataTable
                dttemp = CType(Session("SessStkOutBSerialNoSummary" + "_" + hidGID.Value), DataTable)
                dttemp.Rows.Clear()
                dttemp.AcceptChanges()
                Session("SessStkOutBSerialNoSummary" + "_" + hidGID.Value) = dttemp
                grdSNOSummary.DataSource = dttemp
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Session("SessStkOutSummDelFlag" + "_" + hidGID.Value) = Nothing

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            UpdatePanelCtrl.Update()
            hidmode.Value = "0"
            pnlhid.Update()

            Dim pn As TextBox = txtReference
            ScriptManager1.SetFocus(pn)

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("StockPoint")
            ArParam.Add(strparam)
            Dim ds1 As New DataSet
            ds1 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If cboStockPoint.Items.Count > 2 Then
                If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds1.Tables("StockPoint").Rows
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

            If cboBranchT0.Items.Count = 2 Then
                cboBranchT0.SelectedIndex = "1"
                pnlBranchTO.Update()
            End If


            If cboIncharge.Items.Count = 2 Then
                cboIncharge.SelectedIndex = "1"
                pnlIncharge.Update()
            End If


            modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            sb_OptionalChanges(True)
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub hidSerialSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialSessClear.ValueChanged
        Try

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + hidGID.Value) = dts
            End If
            grdSerialNo.DataSource = dts
            grdSerialNo.DataBind()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            DisabledGridColumn()
            ScriptManager1.SetFocus(txtPacking)
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Sub DisabledGridColumn()
        Try

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_PartNumber.CtrlEnabled(False)
            txt_Item.CtrlEnabled(False)

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            If hidShowAllItems.Value = "1" Then
                chkShowAllBatch.Checked = False
                ' ''pnlShowAllItems.Style.Add("display", "table-cell")
            Else
                chkShowAllBatch.Checked = False
                ' ''pnlShowAllItems.Style.Add("display", "none")
            End If

            IDSerialNoGrid.sb_SerialNo()
            DisabledGridColumn()
            ''pnlSerialNo.Style.Add("display", "table-cell")
            upnlSerialNo.Update()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged
        Try
            IDSerialNoGrid.sb_SNoSessionAdd()

            If HidSerialFlag.Value = "" Then
                upnlSerialNo.Update()
                Exit Sub
            Else
                pnlSerialNo.Style.Add("display", "none")
            End If
            DisabledGridColumn()
            upnlSerialNo.Update()

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub grdSerialNo_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdSerialNo.RowCommand
        If e.CommandName = "ADD" Then
            IDSerialNoGrid.grdSerialNo_RowCommand()
            '''''for focus
            Dim inti As Integer = grdSerialNo.Rows.Count
            ' ''Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti - 1).FindControl("txtSerialNo"), TextBox)
            ' ''If txtSerialNo.Enabled = True Then
            ' ''    ScriptManager1.SetFocus(txtSerialNo)
            ' ''End If

            Dim UsrCtrlSerialNo As Usr_Ctrl_SearchListVer2 = CType(grdSerialNo.Rows(inti - 1).FindControl("UsrCtrlSerialNo"), Usr_Ctrl_SearchListVer2)
            Dim txtSerialNoList As TextBox = CType(UsrCtrlSerialNo.FindControl("txtsearch"), TextBox)
            ScriptManager1.SetFocus(txtSerialNoList)
            DisabledGridColumn()
        End If
    End Sub

    Protected Sub grdSerialNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdSerialNo.RowDeleting
        Try
            Dim intind As Integer
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub sb_SNoSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionClear.ValueChanged
        Try
            HideCol()
            'THIRDLEVEL.ControlClear(True)
            IDSerialNoGrid.sb_SerialNo()

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            ScriptManager1.SetFocus(txtPacking)
            HttpContext.Current.Session("SessStkOutSummDelFlag" + "_" + hidGID.Value) = Nothing
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Private Sub HideCol()
        Try
            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            txtPartnumber = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue
            txtPartnumber.UsrCtrlEnabled = False
            txtPartnumber.UsrCtrl_AcceptChanges()

            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidpageUnload.ValueChanged
        HttpContext.Current.Session("SessAdStkOutSerialNoID" + "_" + hidGID.Value) = Nothing
        HttpContext.Current.Session("SessStkOutSummDelFlag" + "_" + hidGID.Value) = Nothing

        If Not (Session("SessStkOutBSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessStkOutBSerialNo" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessStkOutBSerialNo" + "_" + hidGID.Value) = dt
        End If
        If Not (Session("SessStkOutBSerialNoSummary" + "_" + hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessStkOutBSerialNoSummary" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessStkOutBSerialNoSummary" + "_" + hidGID.Value) = dt
        End If
    End Sub
End Class
