Imports System.Data
Imports System.IO
Imports DevExpress.Web
Imports System.Xml
Partial Class Sales_Sales_Delivery
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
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

            txtEmail.Enabled = False
            txtNumber.Enabled = False
            sb_ModuleDet()


            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmDCSales")
            pnlLastVoucherNo.Update()

            'Session("sessionquery") = "branchid=" & Session("branchid")
            Session("sessionquery") = " tmDCSales.branchid=" & Session("branchid") & " and year=" & Session("Finyear")
            Session("SalesIndex") = "2"
            Session("SerialIndex") = "3"
            Session("GeneralIndex") = Nothing
            Session("OtherChargesIndex") = Nothing
            Session("PurchaseIndex") = Nothing

            cboAgainst.Attributes.Add("onchange", "fnaggrid();AgainsChange();")

            hidyear.Value = Session("Finyear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            txtDCNO.Enabled = False
            If (Not Request.QueryString("Customerid") Is Nothing) Then
                hidcid.Value = Request.QueryString("Customerid")
            Else
                hidcid.Value = ""
            End If
            ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
         
            Dim specificRootName As String

            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode

         
            If Not Page.IsPostBack Then



                ' Generate a new GUID
                Dim guid As Guid = guid.NewGuid()
                guidString = guid.ToString()
                '       Session("guidString") = guidString

                hidGID.Value = guidString

           

            End If


            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

    

            specificRootName = "GD_DCSales"

            '  specificLbr = "InvoiceLabourBillVer1"
            ' Construct the XPath query to select the specific root node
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
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            If (Not Request.QueryString("id") Is Nothing) Then
                hidid.Value = Request.QueryString("id").ToString()
            Else
                hidid.Value = 0
            End If
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (hidid.Value <> 0) Then
                hidmode.Value = Session("salesdeliveryflage")
                btnPrintWithValue.Style.Add("Display", "table-cell")
            Else
                hidmode.Value = "0"
                btnPrintWithValue.Style.Add("Display", "None")
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("salesdeliveryflage") = 1
            End If


            If Not IsPostBack Then
                HttpContext.Current.Session("SessDCSalesID" + "_" + hidGID.Value) = Nothing
                Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_DCSales", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
                'Me.ClientScript.RegisterStartupScript(Me.GetType,"test", "<script language='javascript'>RequestHandlerload();</script>")
                Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)
            End If


            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            strparam = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("SP_01246_S_Incharge")
            ArTblNm.Add("Incharge")
            ArParam.Add(strparam)

            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("mStockPoints")
            ArParam.Add(strparam)

            'ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dbac.ModuleId, 0))
            ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.IsSORequired, 0))
            ArSQL.Add("SP_00425_Options")
            ArTblNm.Add("Against")

            If (Not Page.IsPostBack) Then
                modRights.sb_aoptions(ArSQL, ArParam, ArTblNm, ModuleRights.ModuleOptions.Discount)
            End If

            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                ArSQL.Add("SP_00434_S_tmSalesDelivery")
                ArTblNm.Add("TMDCSales")
                ArParam.Add(strparam)
            End If
           

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If (Not Page.IsPostBack) Then
                dbac.sb_SelectInAssign_SI(cboIncharge, "Name", "ExecutiveID", ds.Tables("Incharge"))
            End If

            If Not IsPostBack Then
                pnlPartNumber.Style.Add("display", "none")
                If Not ds Is Nothing Then
                    'If (ds.Tables("mStockPoints").Rows.Count > 0) Then
                    dbac.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("mStockPoints"))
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
                    'End If

                    If ds.Tables("Against").Rows.Count > 0 Then
                        If ds.Tables("Against").Rows(0)("Value").ToString.ToLower = "not required" Then
                            cboAgainst.SelectedValue = "1"
                            cboAgainst.Enabled = False
                        ElseIf ds.Tables("Against").Rows(0)("Value").ToString.ToLower = "compulsory" Then
                            cboAgainst.SelectedValue = "2"
                            cboAgainst.Enabled = False
                        ElseIf ds.Tables("Against").Rows(0)("Value").ToString.ToLower = "optional" Then
                            cboAgainst.Enabled = True
                            'cboAgains.SelectedValue = "1"
                        End If
                    End If
                End If
            End If

            If Not ds Is Nothing Then
                sb_Rights()
                If (hidid.Value <> "0") Then
                    If ds.Tables("TMDCSales").Rows.Count > 0 Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        Dim bolCompleted As Boolean
                        Dim bolCancled As Boolean

                        If hidyear.Value = ds.Tables("TMDCSales").Rows(0)("Year") Then
                            If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("No")) Then
                                txtDCNO.Text = ds.Tables("TMDCSales").Rows(0)("No")
                            End If
                        Else
                            If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("No")) Then
                                txtDCNO.Text = ds.Tables("TMDCSales").Rows(0)("No") & "/" & ds.Tables("TMDCSales").Rows(0)("Year")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("TMDCSales").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("TMDCSales").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("CustomerID")) Then
                            hidcid.Value = ds.Tables("TMDCSales").Rows(0)("CustomerID")
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("CustomerName")) Then
                            usrctrlCustomer.UsrCtrlText = ds.Tables("TMDCSales").Rows(0)("CustomerName")
                            usrctrlCustomer.UsrCtrlValue = ds.Tables("TMDCSales").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrlEnabled = False
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If
                        If hidid.Value <> "0" Then
                            If ds.Tables("TMDCSales4").Rows.Count > 0 Then
                                Dim strCustAddress As String
                                strCustAddress = ds.Tables("TMDCSales4").Rows(0)("Address1") & Chr(13)
                                strCustAddress += ds.Tables("TMDCSales4").Rows(0)("Address2") & Chr(13)
                                strCustAddress += ds.Tables("TMDCSales4").Rows(0)("City") & " - " & ds.Tables("TMDCSales4").Rows(0)("Pincode") & Chr(13)
                                strCustAddress += ds.Tables("TMDCSales4").Rows(0)("StateName") & Chr(13)
                                strCustAddress += ds.Tables("TMDCSales4").Rows(0)("GST") & Chr(13)
                                txtAddress.Text = strCustAddress
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("StockPointID")) Then
                            cboStockPoint.SelectedValue = ds.Tables("TMDCSales").Rows(0)("StockPointID")
                            hidStockPoint.Value = ds.Tables("TMDCSales").Rows(0)("StockPointID")
                            cboStockPoint.Enabled = False
                        End If
                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("TMDCSales").Rows(0)("Remarks")
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Against")) Then
                            cboAgainst.SelectedValue = ds.Tables("TMDCSales").Rows(0)("Against")
                            cboAgainst.Enabled = False
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("PreparedByID")) Then
                            usrctrlPreparedby.UsrCtrlText = ds.Tables("TMDCSales").Rows(0)("PreparedBy")
                            usrctrlPreparedby.UsrCtrlValue = ds.Tables("TMDCSales").Rows(0)("PreparedByID")
                            'usrctrlPreparedby.UsrCtrlEnabled = False
                            usrctrlPreparedby.UsrCtrl_AcceptChanges()
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Purpose")) Then
                            txtPurpose.Text = ds.Tables("TMDCSales").Rows(0)("Purpose")
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("NoofPacks")) Then
                            TxtNoofBox.Text = ds.Tables("TMDCSales").Rows(0)("NoofPacks")
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Incharge_ExecutiveID")) Then
                            If ds.Tables("TMDCSales").Rows(0)("Incharge_ExecutiveID") <> 0 Then
                                dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("TMDCSales").Rows(0)("Exename"), ds.Tables("TMDCSales").Rows(0)("Incharge_ExecutiveID"))
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("KindAttentionID")) Then
                            If ds.Tables("TMDCSales").Rows(0)("KindAttentionID") <> 0 Then
                                usrctrlNameExe.UsrCtrlText = ds.Tables("TMDCSales").Rows(0)("KindAttName")
                                usrctrlNameExe.UsrCtrlValue = ds.Tables("TMDCSales").Rows(0)("KindAttentionID")
                                usrctrlNameExe.UsrCtrlEnabled = True
                                usrctrlNameExe.UsrCtrl_AcceptChanges()
                                If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("eMail")) Then
                                    txtEmail.Text = ds.Tables("TMDCSales").Rows(0)("eMail")
                                End If
                                If Not IsDBNull(txtNumber.Text = ds.Tables("TMDCSales").Rows(0)("Phone")) Then
                                    txtNumber.Text = ds.Tables("TMDCSales").Rows(0)("Phone")
                                End If
                                txtEmail.Enabled = False
                                txtNumber.Enabled = False
                            End If
                        End If

                        btnSearch.Style.Add("display", "none")
                        btnnew.Style.Add("display", "none")
                        'If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Completed")) Then
                        '    bolCompleted = ds.Tables("TMDCSales").Rows(0)("Completed")
                        '    If bolCompleted = True Then
                        '        chkCompleted.Checked = True
                        '    Else
                        '        chkCompleted.Checked = False
                        '    End If
                        'End If
                        'If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Cancelled")) Then
                        '    bolCancled = ds.Tables("TMDCSales").Rows(0)("Cancelled")
                        '    If bolCancled = True Then
                        '        chkCancel.Checked = True
                        '    Else
                        '        chkCancel.Checked = False
                        '    End If
                        'End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("Year")) Then
                            If ds.Tables("TMDCSales").Rows(0)("Year") <> Session("FinYear") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                        If Not IsDBNull(ds.Tables("TMDCSales").Rows(0)("BranchID")) Then
                            If ds.Tables("TMDCSales").Rows(0)("BranchID") <> Session("BranchID") Then
                                pnlAMDVC.Style.Add("display", "none")
                            End If
                        End If

                    End If
                End If
            End If
            'Session("sessionPopUpQuery") = "tm.customerid =" & usrctrlCustomer.UsrCtrlValue & "and tm.branchid=" & Session("branchid")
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
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If
            If (arRights(5).ToLower = "y") Then
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
            End If

            If (arRights(8).ToLower = "y") Then
                hidShowAllItems.Value = "1"
            Else
                hidShowAllItems.Value = "0"
            End If

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
            ''   sb_OptionalChanges(True)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SALESDELIVERY

        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Protected Sub sb_seeclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hid_against.ValueChanged
        If hidid.Value = "0" Or hidid.Value = "" Then
            Dim saleshidcoll As New SalesDelivery
            ' Dim gv As GridView, obj As Object
            Dim dt As System.Data.DataTable
            dt = CType(Session("SessDCSales" + "_" + hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            Session("SessDCSales" + "_" + hidGID.Value) = dt

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) = dts

                grdSerialNo.DataSource = dts
                grdSerialNo.DataBind()
            End If


            If Not (Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value) = dts
                grdSNOSummary.DataSource = dts
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If
            Session("DT_SalesDCSerialNoID" + "_" + hidGID.Value) = Nothing
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            THIRDLEVEL.gridFill()
            'obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            'obj.bolHeaderFlag = False
            'obj.GridView_DataBind()
            'obj.GridHeader()
            'gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            'gv.FooterRow.Visible = False
            'gv.Rows(0).Visible = False
            'saleshidcoll.sb_hidcoll(gv, cboAgainst)
        End If
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            UpdatePanelCtrl.Update()

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) = dts
            End If
            grdSerialNo.DataSource = dts
            grdSerialNo.DataBind()

            If Not (Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value) = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If
            Session("DT_SalesDCSerialNoID" + "_" + hidGID.Value) = Nothing
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            HttpContext.Current.Session("SessDCSalesID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessDCSales" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessDCSales" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessDCSales" + "_" + hidGID.Value) = dt
            End If
            ' Me.THIRDLEVEL.sb_ctrlEnable()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            'resetting main grid buttons
            Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
            Dim btnUpdate As Button = CType(obj.FindControl("GridView_btnUpdate"), Button)
            Dim btnClear As Button = CType(obj.FindControl("btnClear"), Button)
            btnadd.Visible = True
            btnUpdate.Visible = False
            btnClear.Visible = True

            Me.THIRDLEVEL.gridFill()
            usrctrlCustomer.UsrCtrlEnabled = True
            ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))

            hidid.Value = "0"
            'aoptions
            ''Dim astrData As New ArrayList
            ''Dim astrSql As New ArrayList
            ''Dim astrNme As New ArrayList
            ''modRights.sb_aoptions(astrSql, astrNme, astrData, ModuleRights.ModuleOptions.Discount)
            ''ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            ''If Not ds Is Nothing Then
            ''    sb_OptionalChanges(True)
            ''End If

            cboStockPoint.Enabled = True
            'If cboStockPoint.Items.Count = 2 Then
            '    cboStockPoint.SelectedIndex = "1"
            '    pnlstockpoint.Update()
            'Else
            '    cboStockPoint.SelectedIndex = "0"
            '    pnlstockpoint.Update()
            'End If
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
            If cbostockpoint.Items.Count > 2 Then
                If Not IsDBNull(ds1.Tables("mStockPoints").Rows(0)("BranchID")) Then
                    Dim i As Integer = 0
                    For Each row As DataRow In ds1.Tables("mStockPoints").Rows
                        Dim SID As Integer = CInt(row("BranchID"))
                        i += 1
                        If SID > 0 Then
                            cbostockpoint.SelectedIndex = i
                            pnlstockpoint.Update()
                            Exit For
                        Else
                            cboStockPoint.SelectedIndex = "-1"
                            pnlstockpoint.Update()
                        End If
                    Next
                End If
            Else
                cboStockPoint.SelectedIndex = "1"
                pnlstockpoint.Update()
            End If




            If hidmode.Value <> "0" Then
                btnPrintWithValue.Style.Add("Display", "table-cell")
            Else
                btnPrintWithValue.Style.Add("Display", "None")
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub

    Protected Sub hidreateoverride_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    'Sub sb_OptionalChanges(ByVal flag)
    '    Try
    '        Dim hidAOptionsMacGrp As HiddenField = CType(AMDVC.FindControl("hid_AOptionsMacGrp"), HiddenField)
    '        If (ds.Tables("aOptions").Rows.Count > 0) Then
    '            If (ds.Tables("aOptions").Rows(0)("value").ToString.ToLower = "required") Then
    '                hidAOptionsMacGrp.Value = "1"
    '            End If
    '        End If
    '        If (hidAOptionsMacGrp.Value = "0") Then
    '            'lblMachineGroup.CssClass = "hiddencol"
    '            'pnlMachineGroup.CssClass = "hiddencol"
    '        End If
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            chkShowAllBatch.Checked = False
            pnlShowAllItems.Style.Add("display", "none")

            If HidSerialType.Value = 3 Then
                If hidShowAllItems.Value = "1" Then
                    chkShowAllBatch.Checked = False
                    pnlShowAllItems.Style.Add("display", "table-cell")
                End If
            End If

            IDSerialNoGrid.sb_SerialNo()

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
            Dim txtSerialNo As TextBox = CType(grdSerialNo.Rows(inti - 1).FindControl("txtSerialNo"), TextBox)
            If txtSerialNo.Enabled = True Then
                ScriptManager1.SetFocus(txtSerialNo)
            End If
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

            ''IDSerialNoGrid.sb_SerialNo()
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            ScriptManager1.SetFocus(txtPacking)

            HttpContext.Current.Session("serialDCSummDelFlag" + "_" + hidGID.Value) = Nothing
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub


    Protected Sub hidSerialSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialSessClear.ValueChanged
        Try

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) = dts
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
            ScriptManager1.SetFocus(txtPacking)
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub Page_LoadComplete(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.LoadComplete
        'Try
        '    Dim dtItem As New DataTable
        '    Dim dtSummary As New DataTable
        '    Dim dtSerialNo As New DataTable
        '    dtItem = CType(Session("SessDCSales"), DataTable)

        '    If Not dtItem Is Nothing Then
        '        Dim drSno() As DataRow
        '        drSno = dbac.fn_UpdateDetail_Dt_X(dtItem)

        '        If drSno.Length <= 0 Then
        '            dtSummary = CType(Session("DT_SalesDeliverySNoSummary"), DataTable)
        '            If Not dtSummary Is Nothing Then
        '                dtSummary.Rows.Clear()
        '                dtSummary.AcceptChanges()
        '            End If
        '            Session("DT_SalesDeliverySNoSummary") = dtSummary
        '            upnlSerialNo.Update()
        '        End If
        '    Else
        '        dtSummary = CType(Session("DT_SalesDeliverySNoSummary"), DataTable)
        '        If Not dtSummary Is Nothing Then
        '            dtSummary.Rows.Clear()
        '            dtSummary.AcceptChanges()
        '        End If
        '        Session("DT_SalesDeliverySNoSummary") = dtSummary
        '        upnlSerialNo.Update()
        '    End If

        'Catch ex As Exception
        '    lblQtyErrMsg.Text = ex.Message
        'End Try
    End Sub

    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        HttpContext.Current.Session("DT_SalesDCSerialNoID" + "_" + hidGID.Value) = Nothing
        HttpContext.Current.Session("serialDCSummDelFlag" + "_" + hidGID.Value) = Nothing

        If Not (Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_SalesDCSerialNo" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_SalesDCSerialNo" + "_" + hidGID.Value) = dt
        End If
        If Not (Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_SalesDeliverySNoSummary" + "_" + hidGID.Value) = dt
        End If

    End Sub

    Private Sub HideCol()
        Try
            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txtSONo As Usr_Ctrl_SearchListVer2
            Dim txt_Item As Usr_Ctrl_SearchListVer2
            Dim ddSOItems As Usr_Ctrl_SearchListVer2
            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), Usr_Ctrl_SearchListVer2)
            txt_Item = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            txtSONo = CType(headerRow.FindControl("txt_SONo"), Usr_Ctrl_SearchListVer2)
            ddSOItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)

            txtPartnumber.UsrCtrlText = txtPartnumber.UsrCtrlText
            txtPartnumber.UsrCtrlValue = txtPartnumber.UsrCtrlValue
            txtPartnumber.UsrCtrlEnabled = False
            txtPartnumber.UsrCtrl_AcceptChanges()

            txt_Item.UsrCtrlText = txt_Item.UsrCtrlText
            txt_Item.UsrCtrlValue = txt_Item.UsrCtrlValue
            txt_Item.UsrCtrlEnabled = False
            txt_Item.UsrCtrl_AcceptChanges()

            txtSONo.UsrCtrlText = txtSONo.UsrCtrlText
            txtSONo.UsrCtrlValue = txtSONo.UsrCtrlValue
            txtSONo.UsrCtrlEnabled = False
            txtSONo.UsrCtrl_AcceptChanges()

            ddSOItems.UsrCtrlText = ddSOItems.UsrCtrlText
            ddSOItems.UsrCtrlValue = ddSOItems.UsrCtrlValue
            ddSOItems.UsrCtrlEnabled = False
            ddSOItems.UsrCtrl_AcceptChanges()

        Catch ex As Exception

        End Try
    End Sub
End Class
