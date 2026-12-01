Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class General_InOut_General_Delivery
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim dsgen As New DataSet
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim strparam As String = ""
    Public Shared deliveryto, type, receivedid As String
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
            Session("GeneralInOutIndex") = "1"

            sb_ModuleDet()

            lblLastGDeliveryNO.Text = strSearchList.fnLastVNO("tmGeneralOuts")
            pnlLastGDeliveryNO.Update()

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
            specificRootName = "GD_GDelivery"
         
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
           

            Session("sessionquery") = " tmout.branchid=" & Session("branchid") & " and year=" & Session("Finyear")


            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'" & ConfigurationManager.AppSettings("TransactionId").ToString() & "_" & ConfigurationManager.AppSettings("ContentId").ToString() & "_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GDeliveryTo", "<script language='javascript'>fndeliveryto();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GType", "<script language='javascript'>fntype();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "GDeliverytochange", "<script language='javascript'>fnSuCuExe();</script>")
            txtDCNo.Enabled = False
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Date.Value = dbac.fn_LocalDt(Session("timeoffset"))
            hid_Year.Value = Session("Finyear")


            If Not IsPostBack Then
                Session("SessGDeliveryID") = Nothing
                hid_GridFormat.Value = dbac.fnFormatGridVer1("GD_GDelivery", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_ID.Value = Request.QueryString("id").ToString()
                Else
                    hid_ID.Value = "0"
                End If
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("GenDeliveryflag") <> Nothing And hid_ID.Value <> "0") Then
                hidmode.Value = Session("GenDeliveryflag")
            Else
                hidmode.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load3", "<script language='javascript'>fnload(1);</script>")



            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))


            strparam = ""
            strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Branchid"), 0)
            ArSQL.Add("SP_01136_S_Incharge")
            ArTblNm.Add("Incharge")
            ArParam.Add(strparam)
            strparam = ""


            If (hid_ID.Value <> "0" And Session("GenDeliveryflag") <> Nothing) Then
                strparam = dbac.fn_concat("GeneralOutID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ID.Value, 0)
                ArSQL.Add("SP_01137_S_GENERALOUT")
                ArTblNm.Add("Delivery")
                ArParam.Add(strparam)
            End If

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                If (Not Page.IsPostBack) Then
                    dbac.sb_SelectInAssign_SI(cboIncharge, "Name", "ExecutiveID", ds.Tables("Incharge"))
                End If
            End If
            sb_FocusDDL("usrctrlSupplier")
            If Not ds Is Nothing Then
                If (hid_ID.Value <> "0" And Session("GenDeliveryflag") <> Nothing) Then
                    If ds.Tables("Delivery").Rows.Count > 0 Then
                        usrctrlSupplier.UsrCtrlEnabled = False
                        usrctrlSupplier.UsrCtrl_AcceptChanges()
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")

                        If hid_Year.Value = ds.Tables("Delivery").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("Delivery").Rows(0)("No")) Then
                                txtDCNo.Text = ds.Tables("Delivery").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("Delivery").Rows(0)("No")) Then
                                txtDCNo.Text = ds.Tables("Delivery").Rows(0)("No") & "/" & ds.Tables("Delivery").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("Date")) Then
                            txtDate.Text = ds.Tables("Delivery").Rows(0)("Date")
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("Delivery").Rows(0)("Reference")
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("ReceivedFrom")) Then
                            dbac.sb_SelectIn_AddList(cboDeliveryTo, ds.Tables("Delivery").Rows(0)("ReceivedNameTxt"), ds.Tables("Delivery").Rows(0)("ReceivedFrom"))
                            'cboDeliveryTo.SelectedValue = ds.Tables("Delivery").Rows(0)("ReceivedFrom")
                            deliveryto = ds.Tables("Delivery").Rows(0)("ReceivedFrom")
                            cboDeliveryTo.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("ReceivedName")) Then
                            If ds.Tables("Delivery").Rows(0)("ReceivedFrom") = 4 Then
                                txtName.Text = ds.Tables("Delivery").Rows(0)("ReceivedName")
                                txtName.Enabled = False
                            Else
                                usrctrlSupplier.UsrCtrlText = ds.Tables("Delivery").Rows(0)("ReceivedName")
                                usrctrlSupplier.UsrCtrl_AcceptChanges()
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("ReceivedID")) Then
                            hid_SupplierID.Value = ds.Tables("Delivery").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrlValue = ds.Tables("Delivery").Rows(0)("ReceivedID")
                            usrctrlSupplier.UsrCtrl_AcceptChanges()
                            receivedid = ds.Tables("Delivery").Rows(0)("ReceivedID")
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("PartyReference")) Then
                            txtPartyRefNo.Text = ds.Tables("Delivery").Rows(0)("PartyReference")
                            txtPartyRefNo.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("GeneralOutType")) Then
                            dbac.sb_SelectIn_AddList(cboType, ds.Tables("Delivery").Rows(0)("TypeName"), ds.Tables("Delivery").Rows(0)("GeneralOutType"))
                            'cboType.SelectedValue = ds.Tables("Delivery").Rows(0)("GeneralOutType")
                            type = ds.Tables("Delivery").Rows(0)("GeneralOutType")
                            cboType.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("GeneralInID")) Then
                            If ds.Tables("Delivery").Rows(0)("GeneralOutType") = 1 Then
                                cboGenINWNo.CssClass = "hiddencol"
                                cboGenINWNoUpdate.CssClass = "txtbox"
                                'Dim lstGenINWNo As New ListItem
                                'lstGenINWNo = New ListItem(ds.Tables("Delivery").Rows(0)("GNNo"), ds.Tables("Delivery").Rows(0)("GeneralInID"))
                                'cboGenINWNo.Items.Add(lstGenINWNo)
                                'cboGenINWNoUpdate.Items.Add(lstGenINWNo)
                                'cboGenINWNoUpdate.SelectedValue = ds.Tables("Delivery").Rows(0)("GeneralInID")
                                'cboGenINWNo.SelectedValue = ds.Tables("Delivery").Rows(0)("GeneralInID")
                                dbac.sb_SelectIn_AddList(cboGenINWNo, ds.Tables("Delivery").Rows(0)("GNNo"), ds.Tables("Delivery").Rows(0)("GeneralInID"))
                                dbac.sb_SelectIn_AddList(cboGenINWNoUpdate, ds.Tables("Delivery").Rows(0)("GNNo"), ds.Tables("Delivery").Rows(0)("GeneralInID"))
                                'cboGenINWNo.SelectedValue = ds.Tables("Delivery").Rows(0)("GeneralInID")
                            End If
                            cboGenINWNo.Enabled = False
                            cboGenINWNoUpdate.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("Incharge_ExecutiveID")) Then
                            'cboIncharge.SelectedValue = ds.Tables("Delivery").Rows(0)("Incharge_ExecutiveID")
                            dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("Delivery").Rows(0)("IName"), ds.Tables("Delivery").Rows(0)("Incharge_ExecutiveID"))
                        End If
                        If Not IsDBNull(ds.Tables("Delivery").Rows(0)("Remarks")) Then
                            txtNarration.Text = ds.Tables("Delivery").Rows(0)("Remarks")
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

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.GDELIVERY
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Public Sub sbsessclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SupplierChange.ValueChanged
        Try
            Dim inti As Int16
            Dim strdel As String = ""
            cboGenINWNo.CssClass = "txtbox"
            cboGenINWNoUpdate.CssClass = "hiddencol"
            If (hid_ID.Value = "0") Then
                Session("GenDeliveryflag") = Nothing
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = Session("GenDeliveryflag")
                Session("SessGDeliveryID" + "_" + hidGID.Value) = Nothing
                'cboGenINWNo.SelectedValue = "-1"
                If Not (Session("SessGDelivery" + "_" + hidGID.Value) Is Nothing) Then
                    Dim dt As New DataTable
                    dt = CType(Session("SessGDelivery" + "_" + hidGID.Value), DataTable)
                    dt.Rows.Clear()
                    dt.AcceptChanges()
                    Session("SessGDelivery" + "_" + hidGID.Value) = dt
                    Me.THIRDLEVEL.gridFill()
                    cboGenINWNo.Items.Clear() 'shan
                    cboGenINWNo.SelectedValue = "-1" 'shan
                    pnlGenINW.Update() 'shan
                    cboGenINWNo.Enabled = False 'shan
                End If
                'hid_ID.Value = "0"
                If cboDeliveryTo.SelectedValue <> 4 Then
                    txtName.Enabled = False
                    usrctrlSupplier.UsrCtrlVisibility = True
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                Else
                    usrctrlSupplier.UsrCtrlVisibility = False
                    usrctrlSupplier.UsrCtrl_AcceptChanges()
                    txtName.Enabled = True
                End If
                'UpdatePanelSecond.Update()
            End If
            Me.THIRDLEVEL.sb_ctrlEnable()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub GenInwardNo(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenINNO.ValueChanged
        Try
            If hid_ID.Value = "0" Then
                Dim dtGIN As New DataTable
                Dim strparam
                strparam = dbac.fn_concat("GeneralInID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboGenINWNo.SelectedValue, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_01142_S_GENERALIN", strparam, "Autofill")
                dtGIN = ds.Tables("Autofill")
                If cboGenINWNo.SelectedValue = "-1" Then
                    dtGIN = CType(Session("SessGDelivery" + "_" + hidGID.Value), DataTable)
                    dtGIN.Rows.Clear()
                    dtGIN.AcceptChanges()
                    Session("SessGDelivery" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                Else
                    Session("SessGDelivery" + "_" + hidGID.Value) = dtGIN
                    Me.THIRDLEVEL.gridFill()
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub Genchange(ByVal sender As Object, ByVal e As EventArgs) Handles hid_GenChange.ValueChanged
        Try
            Dim grdGDelivery As New Grid_GDelivery
            If hid_ID.Value = "0" Then

                If cboType.SelectedValue = "1" Then
                    strparam = ""
                    strparam = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_Year.Value, 1)
                    strparam &= dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_SupplierID.Value, 1) 'usrctrlSupplier.UsrCtrlValue, 1)
                    strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, UCase(cboDeliveryTo.SelectedItem.Text), 0)
                    dsgen = dbac.fn_sp_DataSetTblNm("SP_01141_S_GENERALIN", strparam, "GenInNO")
                    'If Not ds Is Nothing Then
                    '    dbac.sb_SelectInAssign_SI(cboGenINWNo, "GNNo", "GeneralInID", dsgen.Tables("GenInNO"))
                    'End If
                    'If cboType.SelectedValue = 1 Then
                    '    pnlGenINW.Update()
                    'End If
                    If Not dsgen Is Nothing Then
                        dbac.sb_SelectInAssign_SI(cboGenINWNo, "GNNo", "GeneralInID", dsgen.Tables("GenInNO"))
                    End If
                    GenInwardNo(sender, e)
                    If cboType.SelectedValue = 1 Then
                        pnlGenINW.Update()
                    End If
                    If cboDeliveryTo.SelectedValue <> 4 Then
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
            If hid_ID.Value <> "0" And Session("GenDeliveryflag") <> Nothing Then
                cboGenINWNo.Enabled = False
            Else
                cboGenINWNo.Enabled = True
            End If
            Me.THIRDLEVEL.gridFill()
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
