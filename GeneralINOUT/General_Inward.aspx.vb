Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class General_InOut_General_Inward
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim dsgen As New DataSet
    Dim modRights As New ModuleRights
    Public Shared deliveryto, type, receivedid As String
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Dim strSearchList As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            Session("CustSuppIndex") = Nothing
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("GeneralInOutIndex") = "2"
            sb_ModuleDet()

            lblLastGInwardNO.Text = strSearchList.fnLastVNO("tmGeneralIns")
            pnlLastGInwardNO.Update()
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

            specificRootName = "GD_GInward"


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
            

            Session("sessionquery") = " tmin.branchid=" & Session("branchid") & " and year=" & Session("Finyear")


            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GReceivedFrom", "<script language='javascript'>fnReceivedFrom();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GType", "<script language='javascript'>fntype();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GInwardchange", "<script language='javascript'>fnSuCuExe();</script>")
            txtInwNo.Enabled = False
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Year.Value = Session("Finyear")

         

            If Not IsPostBack Then
                Session("SessGInwardID" + "_" + hidGID.Value) = Nothing
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_GInward", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_ID.Value = Request.QueryString("id").ToString()
                Else
                    hid_ID.Value = "0"
                End If
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("GenInwardflag") <> Nothing And hid_ID.Value <> "0") Then
                hidmode.Value = Session("GenInwardflag")
            Else
                hidmode.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load3", "<script language='javascript'>fnload(1);</script>")


           
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            strparam = ""
            strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Branchid"), 0)
            ArSQL.Add("SP_01156_S_Incharge")
            ArTblNm.Add("Incharge")
            ArParam.Add(strparam)

           
            If (hid_ID.Value <> "0" And Session("GenInwardflag") <> Nothing) Then
                strparam = dbac.fn_concat("GeneralInID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ID.Value, 0)
                ArSQL.Add("SP_01157_S_GENERALIN")
                ArTblNm.Add("Inward")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                If (Not Page.IsPostBack) Then
                    dbac.sb_SelectInAssign_SI(cboIncharge, "Name", "ExecutiveID", ds.Tables("Incharge"))
                    '  dbac.sb_SelectInAssign_SI(cboGenDCNo, "GNNo", "GeneralOutID", ds.Tables("GenDCNO"))
                End If
            End If
            sb_FocusDDL("usrctrlSupplier")
            If Not ds Is Nothing Then
                If (hid_ID.Value <> "0" and Session("GenInwardflag") <> Nothing) Then
                    If ds.Tables("Inward").Rows.Count > 0 Then
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                        If hid_Year.Value = ds.Tables("Inward").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("Inward").Rows(0)("No")) Then
                                txtInwNo.Text = ds.Tables("Inward").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("Inward").Rows(0)("No")) Then
                                txtInwNo.Text = ds.Tables("Inward").Rows(0)("No") & "/" & ds.Tables("Inward").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("Date")) Then
                            txtDate.Text = ds.Tables("Inward").Rows(0)("Date")
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("Inward").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("ReceivedFrom")) Then
                            dbac.sb_SelectIn_AddList(cboReceivedFrom, ds.Tables("Inward").Rows(0)("ReceivedNameTxt"), ds.Tables("Inward").Rows(0)("ReceivedFrom"))
                            'cboReceivedFrom.SelectedValue = ds.Tables("Inward").Rows(0)("ReceivedFrom")
                            deliveryto = ds.Tables("Inward").Rows(0)("ReceivedFrom")
                            cboReceivedFrom.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("ReceivedName")) Then
                            If ds.Tables("Inward").Rows(0)("ReceivedFrom") = 4 Then
                                txtName.Text = ds.Tables("Inward").Rows(0)("ReceivedName")
                                txtName.Enabled = False
                            Else
                                usrctrlSupplier.UsrCtrlText = ds.Tables("Inward").Rows(0)("ReceivedName")
                                usrctrlSupplier.UsrCtrl_AcceptChanges()
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("ReceivedID")) Then
                            hid_SupplierID.Value = ds.Tables("Inward").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("Inward").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            receivedid = ds.Tables("Inward").Rows(0)("ReceivedID")
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("PartyReference")) Then
                            txtPartyRefNo.Text = ds.Tables("Inward").Rows(0)("PartyReference")
                            txtPartyRefNo.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("GeneralInType")) Then
                            dbac.sb_SelectIn_AddList(cboType, ds.Tables("Inward").Rows(0)("TypeName"), ds.Tables("Inward").Rows(0)("GeneralInType"))
                            'cboType.SelectedValue = ds.Tables("Inward").Rows(0)("GeneralInType")
                            type = ds.Tables("Inward").Rows(0)("GeneralInType")
                            cboType.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("GeneralOutID")) Then
                            If ds.Tables("Inward").Rows(0)("GeneralInType") = 1 Then
                                'Dim lstGenDc As New ListItem
                                'lstGenDc = New ListItem(ds.Tables("Inward").Rows(0)("GNNo"), ds.Tables("Inward").Rows(0)("GeneralOutID"))
                                cboGenDCNo.CssClass = "hiddencol"
                                cboGenDCNoUpdate.CssClass = "txtbox"
                                'cboGenDCNoUpdate.Items.Add(lstGenDc)
                                'cboGenDCNo.Items.Add(lstGenDc)
                                'cboGenDCNo.SelectedValue = ds.Tables("Inward").Rows(0)("GeneralOutID")
                                'cboGenDCNoUpdate.SelectedValue = ds.Tables("Inward").Rows(0)("GeneralOutID")
                                dbac.sb_SelectIn_AddList(cboGenDCNo, ds.Tables("Inward").Rows(0)("GNNo"), ds.Tables("Inward").Rows(0)("GeneralOutID"))
                                dbac.sb_SelectIn_AddList(cboGenDCNoUpdate, ds.Tables("Inward").Rows(0)("GNNo"), ds.Tables("Inward").Rows(0)("GeneralOutID"))
                                'dbac.sb_SelectIn_AddList(cboGenDCNo, ds.Tables("Inward").Rows(0)("GNNo"), ds.Tables("Inward").Rows(0)("GeneralOutID"))
                                'cboGenDCNo.SelectedValue = ds.Tables("Inward").Rows(0)("GeneralOutID")
                            End If
                            cboGenDCNo.Enabled = False
                            cboGenDCNoUpdate.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("Incharge_ExecutiveID")) Then
                            dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("Inward").Rows(0)("IName"), ds.Tables("Inward").Rows(0)("Incharge_ExecutiveID"))
                            'cboIncharge.SelectedValue = ds.Tables("Inward").Rows(0)("Incharge_ExecutiveID")
                        End If
                        If Not IsDBNull(ds.Tables("Inward").Rows(0)("Remarks")) Then
                            txtNarration.Text = ds.Tables("Inward").Rows(0)("Remarks")
                        End If
                        btnSearch.Style.Add("display", "none")
                        btnNew.Style.Add("display", "none")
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

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GINWARD
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Public Sub sbsessclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SupplierChange.ValueChanged
        Try
            Dim strdel As String = ""
            cboGenDCNo.CssClass = "txtbox"
            cboGenDCNoUpdate.CssClass = "hiddencol"
            If (hid_ID.Value = "0") Then
                Session("GenInwardflag") = Nothing
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = Session("GenInwardflag")
                'cboGenDCNo.SelectedValue = "-1"
                Session("SessGInwardID" + "_" + hidGID.Value) = Nothing
                If Not (Session("SessGInward" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessGInward" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessGInward" + "_" + hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                    cboGenDCNo.Items.Clear() 'shan
                    'cboGenDCNo.SelectedValue = "-1" 'shan
                    dbac.sb_SelectIn_AddList(cboGenDCNo, "Select", "-1")
                    cboGenDCNo.Enabled = False
                    cboGenDCNoUpdate.Enabled = False
                    pnlGenDC.Update() 'shan
                End If

                'hid_ID.Value = "0"
                If cboReceivedFrom.SelectedValue <> 4 Then
                    txtName.Enabled = False
                    usrctrlSupplier.UsrCtrlVisibility = True
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                Else
                    usrctrlSupplier.UsrCtrlVisibility = False
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    txtName.Enabled = True
                End If
                'UpdatePanelSecond.Update()
                'ElseIf cboReceivedFrom.SelectedValue <> deliveryto Or cboType.SelectedValue <> type Or hid_SupplierID.Value <> receivedid Then
                '    Dim dt As New DataTable
                '    dt = CType(Session("SessGInward"), DataTable)
                '    If dt.Rows(inti)("GeneralInDetailID") <> 0 Then
                '        For inti = 0 To dt.Rows.Count - 1
                '            strdel = strdel & CType(dt.Rows(inti)("GeneralOutDetailID"), String) & ","
                '        Next
                '        strdel = strdel.TrimEnd(strdel, ",")
                '    End If
                '    dt.Rows.Clear()
                '    dt.AcceptChanges()
                '    Session("SessGInward") = dt
                '    Me.THIRDLEVEL.gridFill()
                '    hid_Delgrid.Value = strdel
                'UpdatePanelSecond.Update()
            End If
            Me.THIRDLEVEL.sb_ctrlEnable()
            'shan 22-Dec-2008

            'shan 22-Dec-2008


        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub GenDeliveryNo(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenDCNO.ValueChanged
        Try
            If hid_ID.Value = "0" Then
                Dim dtGIN As New DataTable
                Dim strparam
                strparam = dbac.fn_concat("GeneralOutID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboGenDCNo.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_01162_S_GENERALOUT", strparam, "Autofill")
                dtGIN = ds.Tables("Autofill")
                'If hid_ID.Value = "0" Then
                If cboGenDCNo.SelectedValue = "-1" Then
                    dtGIN = CType(Session("SessGInward" + "_" + hidGID.Value), DataTable)
                    dtGIN.Rows.Clear()
                    dtGIN.AcceptChanges()
                    Session("SessGInward" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                Else
                    Session("SessGInward" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                    'End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub Genchange(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenChange.ValueChanged
        Try
            If hid_ID.Value = "0" Then
                If cboType.SelectedValue = "1" Then
                    strparam = ""
                    strparam = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Year.Value, 1)
                    strparam &= dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1) 'usrctrlSupplier.UsrCtrlValue, 1)
                    strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, UCase(cboReceivedFrom.SelectedItem.Text), 0)
                    dsgen = dbac.fn_sp_DataSetTblNm("SP_01161_S_GENERALOUT", strparam, "GenDCNO")
                    If Not dsgen Is Nothing Then
                        dbac.sb_SelectInAssign_SI(cboGenDCNo, "GNNo", "GeneralOutID", dsgen.Tables("GenDCNO"))
                    End If
                    GenDeliveryNo(sender, e)
                    If cboType.SelectedValue = 1 Then
                        pnlGenDC.Update()
                        '    cboGenDCNo.Enabled = True
                        'Else
                        '    cboGenDCNo.Enabled = False
                    End If

                    If cboReceivedFrom.SelectedValue <> 4 Then
                        txtName.Enabled = False
                        usrctrlSupplier.UsrCtrlVisibility = True
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                    Else
                        usrctrlSupplier.UsrCtrlVisibility = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        txtName.Enabled = True
                    End If
                End If
            End If

            If hid_ID.Value <> "0" And Session("GenInwardflag") <> Nothing Then
                cboGenDCNo.Enabled = False
            Else
                cboGenDCNo.Enabled = True
            End If
            '' If usrctrlSupplier.UsrCtrlValue <> "" Then 'shan check
            Me.THIRDLEVEL.gridFill()
            ''    End If    'shan check
            'If cboType.SelectedValue = "-1" Then
            '    Me.THIRDLEVEL.Visible = False
            '    pnlgrid.Update()
            'Else
            '    Me.THIRDLEVEL.Visible = True
            '    pnlgrid.Update()
            'End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
        
    End Sub
    Protected Sub Page_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreRender
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlSupplier, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
