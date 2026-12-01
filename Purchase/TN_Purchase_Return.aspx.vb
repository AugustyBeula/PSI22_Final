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

Partial Class Purchase_System_Purchase_Return
    Inherits System.Web.UI.Page
    Dim DBAC As New DBAccess.DBAccess
    Dim dt As New DataTable
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Public Shared intind As Int16
    Dim lngsearchlist As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim dtother As DataTable
            Dim dttax As New DataTable

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            lblLastPurRetNo.Text = lngsearchlist.fnLastVNO("tmPurchaseReturns")
            pnlPurRetNo.Update()
            Me.RegisterStartupScript("PurRetDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            cboAgainst.Attributes.Add("onchange", "fnagainstgrid();")
            Session("sessionquery") = " tmPR.branchid=" & Session("branchid") & " and tmPR.year=" & Session("Finyear")
            Session("PurchaseIndex") = "5"
            Session("SalesIndex") = Nothing
            hidpyear.Value = Session("FinYear")
            Session("OtherChargesIndex") = "5"
            Session("SerialIndex") = "5"

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim speRootIdOther As String
            Dim specificRootName As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
            Dim xpathQueryother As String
            Dim specificRootNodeother As XmlNode
            Dim sessionDtNameNodeother As XmlNode
            Dim sessionDtDelNodeother As XmlNode

            If Not Page.IsPostBack Then
                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString
            End If

            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            specificRootName = "GD_PurchaseReturn"
            speRootIdOther = "GD_PurchaseReturnOtherCharges"

            ' Construct the XPath query to select the specific root node For Item Grid
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")

            ' Construct the XPath query to select the specific root node for Othercharges
            xpathQueryother = String.Format("//{0}", speRootIdOther)
            specificRootNodeother = xmlDoc.SelectSingleNode(xpathQueryother)
            ' Select the nodes to be updated
            sessionDtNameNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDtName")
            sessionDtDelNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDelIdName")

            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
            End If
            If sessionDtNameNodeother IsNot Nothing Then
                sessionDtNameNodeother.InnerText &= "_" & hidGID.Value
            End If

            If sessionDtDelNodeother IsNot Nothing Then
                sessionDtDelNodeother.InnerText &= "_" & hidGID.Value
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

            If Page.IsPostBack Then Exit Sub

            chkGST.Checked = True
            chkGST.Enabled = False
            chkVat.Checked = False
            chkVat.Enabled = False
            cboTax.Enabled = False
            hidSupplierStateID.Value = 0
            'hidSupplierID.Value = Request.QueryString("Supplierid")
            'txtSupplier.Text = Request.QueryString("Suppliername")
            txtDate.Text = DBAC.fn_LocalDt(Session("timeoffset"))

            hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("PurchaseReturnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("PurchaseReturnflag")
            Else
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("PurchaseReturnflag") = 1
            End If

            Me.RegisterStartupScript("Load", "<script language='javascript'>fnload(1);</script>")
            'Me.RegisterStartupScript("test", "<script language='javascript'>RequestHandlerload();</script>")



            If (Not Request.QueryString("id") Is Nothing) Then
                hidpr.Value = Request.QueryString("id").ToString()
            Else
                hidpr.Value = 0
            End If

            hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))

            If Not Page.IsPostBack Then
                HttpContext.Current.Session("SessPurRetID" & "_" & hidGID.Value) = Nothing
                HttpContext.Current.Session("PurReturnTax" & "_" & hidGID.Value) = Nothing
                hidGridFormat.Value = DBAC.fnFormatGridVer1("GD_PurchaseReturn", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidGridFormatOC.Value = DBAC.fnFormatGridVer1("GD_PurchaseReturnOtherCharges", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim strparam As String = ""
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))
                strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("StockPoint")
                ArParam.Add(strparam)

                strparam = ""
                ArSQL.Add("sp_00411_s_OtherCharges")
                ArTblNm.Add("OthCharge")
                ArParam.Add(strparam)

                strparam = ""
                ArTblNm.Add("NVatTax")
                ArSQL.Add("sp_00401_s_TaxVat")
                ArParam.Add(strparam)

                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                If (Session("PurchaseReturnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                    'Dim dt As DataTable
                    'dt = CType(Session("SessPurRet"), DataTable)
                    strparam = DBAC.fn_concat("PurchaseReturnid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 1)
                    strparam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                    ArTblNm.Add("PurRet")
                    '   ArSQL.Add("SP_00415_S_PurRetItemDet")
                    ArSQL.Add("SP_00416_S_PurRetItemDet")
                    ArParam.Add(strparam)
                Else
                    '  Me.RegisterStartupScript("close3", "<SCRIPT type=text/javascript>fnagainstgrid();</SCRIPT>")
                End If

                ' strparam = DBAC.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DBAC.ModuleId, 0)
                strparam = DBAC.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.DCPurchase, 0)

                ArTblNm.Add("Options")
                ArSQL.Add("SP_00425_Options")
                ArParam.Add(strparam)

                strparam = DBAC.fn_concat("key", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, ModuleRights.ModuleOptions.MultipleUom, 0)

                ArTblNm.Add("aOpt")
                ArSQL.Add("USP_00252_Options")
                ArParam.Add(strparam)

                strparam = ""
                ArParam.Add(strparam)
                ArSQL.Add("SP_20367_S_GSTSchemeStatus")
                ArTblNm.Add("GSTScheme")

                ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                '  Session("PurReturnTax") = dt


                'gvTax.DataSource = dt
                'gvTax.DataBind()

                hidSupplierID.Value = Request.QueryString("Supplierid")
                Dim pn As TextBox = CType(usrctrlSupplier.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)

                If Not ds Is Nothing Then
                    sb_Rights()
                    If (ds.Tables("Options").Rows.Count > 0) Then
                        If (ds.Tables("Options").Rows(0)("Value").ToString.ToLower = "compulsory") Then
                            cboAgainst.Items.Remove(New ListItem("Purchase Receipt", 2))
                        End If
                        If (ds.Tables("Options").Rows(0)("Value").ToString.ToLower = "not required") Then

                            cboAgainst.Items.Remove(New ListItem("Purchase Bill", 1))
                        End If
                    End If
                    If Not IsDBNull(ds.Tables("aOpt").Rows(0)("Value")) Then
                        hidMultiUomController.Value = ds.Tables("aOpt").Rows(0)("Value")
                    End If
                    DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))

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
                    'DBAC.sb_SelectInList(cboStockPoint, -1)

                    DBAC.sb_SelectInAssign_SI(cboTax, "Name", "TaxID", ds.Tables("NVatTax"))
                    'DBAC.sb_SelectInList(cboTax, -1)

                    If ds.Tables("GSTScheme").Rows.Count > 0 Then
                        If ds.Tables("GSTScheme").Rows(0)("Value") = 1 Then
                            cboGSTScheme.Enabled = True
                        Else
                            cboGSTScheme.Enabled = False
                        End If
                    End If

                    If (Session("PurchaseReturnflag") <> Nothing And Request.QueryString("id") <> 0) Then
                        Dim bolisvat As String
                        If ds.Tables("PurRet").Rows.Count > 0 Then
                            Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")
                            usrctrlSupplier.UsrCtrlEnabled = False
                            usrctrlSupplier.UsrCtrl_AcceptChanges()

                            If hidpyear.Value = ds.Tables("PurRet").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("PurRet").Rows(0)("No")) Then
                                    txtVNO.Text = ds.Tables("PurRet").Rows(0)("No")
                                    txtVNO.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("PurRet").Rows(0)("No")) Then
                                    txtVNO.Text = ds.Tables("PurRet").Rows(0)("No") & "/" & ds.Tables("PurRet").Rows(0)("Year")
                                    txtVNO.Enabled = False
                                End If
                            End If

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Date")) Then
                                txtDate.Text = Format(ds.Tables("PurRet").Rows(0)("Date"), "dd-MMM-yyyy")
                            End If
                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("PurRet").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("SupplierName")) Then
                                usrctrlSupplier.UsrCtrlText = ds.Tables("PurRet").Rows(0)("SupplierName")
                                usrctrlSupplier.UsrCtrlValue = ds.Tables("PurRet").Rows(0)("SupplierId")
                                usrctrlSupplier.UsrCtrl_AcceptChanges()
                            End If

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("GSTSchemeID")) Then
                                DBAC.sb_SelectIn_AddList(cboGSTScheme, ds.Tables("PurRet").Rows(0)("GSTScheme"), ds.Tables("PurRet").Rows(0)("GSTSchemeID"))
                                cboGSTScheme.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("SupplierID")) Then
                                hidSupplierID.Value = ds.Tables("PurRet").Rows(0)("SupplierID")
                            End If
                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("StockPointId")) Then
                                cboStockPoint.SelectedValue = ds.Tables("PurRet").Rows(0)("StockPointId")
                                hidStockPoint.Value = ds.Tables("PurRet").Rows(0)("StockPointId")
                                cboStockPoint.Enabled = False
                            End If

                            'If Not IsDBNull(ds.Tables("PurRet").Rows(0)("StockPointId")) Then
                            '    cboStockPoint.SelectedIndex = ds.Tables("PurRet").Rows(0)("StockPointId")
                            'End If
                            If ds.Tables("PurRet").Rows(0)("isGST") = 1 Then
                                chkGST.Checked = True
                                chkGST.Enabled = False
                                chkVat.Checked = False
                                chkVat.Enabled = False
                                cboTax.Enabled = False
                            Else
                                If Not IsDBNull(ds.Tables("PurRet").Rows(0)("IsVat")) Then
                                    bolisvat = ds.Tables("PurRet").Rows(0)("IsVat")
                                    If bolisvat = True Then
                                        chkVat.Checked = True
                                    Else
                                        chkVat.Checked = False
                                        'If Not IsDBNull(ds.Tables("PurRet1").Rows(0)("Taxid")) Then
                                        '    cboTax.SelectedValue = ds.Tables("PurRet1").Rows(0)("Taxid")
                                        'End If
                                        If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Taxid")) Then
                                            '    cboTax.SelectedValue = ds.Tables("PurRet1").Rows(0)("Taxid")
                                            DBAC.sb_SelectIn_AddList(cboTax, ds.Tables("PurRet").Rows(0)("TaxName"), ds.Tables("PurRet").Rows(0)("Taxid"))
                                        End If
                                    End If
                                    chkGST.Checked = False
                                    chkGST.Enabled = False
                                End If
                                chkGST.Enabled = False
                                chkVat.Enabled = False
                                cboTax.Enabled = False
                            End If

                            hidSupplierStateID.Value = ds.Tables("PurRet").Rows(0)("SupplierStateID")
                            hidSupplierGST.Value = ds.Tables("PurRet").Rows(0)("GSTExempted")

                            'If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Against")) Then
                            '    cboAgainst.SelectedItem.Value = ds.Tables("PurRet").Rows(0)("Against")
                            'End If

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Against")) Then

                                DBAC.sb_SelectIn_AddList(cboAgainst, ds.Tables("PurRet").Rows(0)("AgainstName"), ds.Tables("PurRet").Rows(0)("Against"))
                                cboAgainst.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Type")) Then
                                cboType.SelectedValue = ds.Tables("PurRet").Rows(0)("Type")
                            End If

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Remarks")) Then
                                txtRemarks.Text = ds.Tables("PurRet").Rows(0)("Remarks")
                            End If
                            btnSearch.Style.Add("display", "none")
                            btnnew.Style.Add("display", "none")

                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("BranchID")) Then
                                If CInt(Session("BranchID")) <> CInt(ds.Tables("PurRet").Rows(0)("BranchID")) Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If

                            If (CInt(ds.Tables("PurRet").Rows(0)("Year"))) > 0 Then
                                If (CInt(ds.Tables("PurRet").Rows(0)("Year")) <> CInt(Session("FinYear"))) Then
                                    pnlAMDVC.Style.Add("display", "none")
                                End If
                            End If


                            If Not IsDBNull(ds.Tables("PurRet").Rows(0)("Audited")) Then
                                If ds.Tables("PurRet").Rows(0)("Audited") = 1 Then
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


                        dtother = CType(Session("PurRtn_OthCharge" & "_" & hidGID.Value), DataTable)
                        dtother = ds.Tables("PurRet3")
                        dttax = ds.Tables("PurRet4")
                        Session("PurRtn_OthCharge" & "_" & hidGID.Value) = dtother
                        Session("PurReturnTax" & "_" & hidGID.Value) = dttax
                        Session("PurchaseIndexPopup") = True
                        If dtother.Rows.Count > 0 Then
                            '   grdOthercharge.DataSource = dtother
                            '  grdOthercharge.DataBind()
                        End If
                        If dttax.Rows.Count > 0 Then
                            gvTax.DataSource = dttax
                            gvTax.DataBind()
                        End If
                        ' displaygridtotal()
                        CalculateTotals()
                    End If
                End If
            End If
            If (cboAgainst.SelectedItem.Value = "1") Then
                Session("sessionPopUpQuery") = " supplierid =" & usrctrlSupplier.UsrCtrlValue & " and tm.branchid=" & Session("branchid")
            Else
                Session("sessionPopUpQuery") = " supplierid =" & usrctrlSupplier.UsrCtrlValue & " and tm.branchid=" & Session("branchid")
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_Loadgridclear()
        Try
            HttpContext.Current.Session("SessPurRet" & "_" & hidGID.Value) = Nothing
            If Not (Session("SessPurRet" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurRet" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurRet" & "_" & hidGID.Value) = dt
            End If
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Header.FindControl("GV_IdeaGrid"), GridView)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    'Protected Sub loadDropdown()
    '    Try
    '        DBAC = New DBAccess.DBAccess()
    '        Dim ds As DataSet = New System.Data.DataSet()
    '        Dim strparam As String = ""
    '        ds = DBAC.fn_sp_DataSetTblNm("sp_00411_s_OtherCharges", strparam, "OthCharge")
    '        If Not ds Is Nothing Then
    '            '  If (ds.Tables(0).Rows.Count > 0) Then
    '            DBAC.sb_SelectInAssign_SI(cboOthercharges, "Name", "OtherChargeID", ds.Tables("OthCharge"))
    '            'End If
    '        End If
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    Sub gridctrclear()
        Try
            'btnOtherGridAdd.Visible = True
            'btnOtherGridUpdate.Visible = False
            'cboOthercharges.SelectedValue = "-1"
            'txtAmount.Text = ""
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    'Protected Sub grdOthercharge_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles grdOthercharge.RowCommand
    '    Try
    '        intind = e.CommandArgument
    '        dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
    '        If e.CommandName = "Select" Then
    '            'cboOthercharges.SelectedValue = dt.Rows(intind)("otherchargesid")
    '            'txtAmount.Text = dt.Rows(intind)("otheramount")
    '            'btnOtherGridAdd.Visible = False
    '            'btnOtherGridUpdate.Visible = True
    '        ElseIf e.CommandName = "Delete" Then
    '            dt.Rows(intind).Delete()
    '            dt.AcceptChanges()
    '            Session("DT_OthCharge") = dt
    '            'grdOthercharge.DataSource = dt
    '            'grdOthercharge.DataBind()
    '            THIRDLEVEL.LoadTaxGrid()
    '        End If
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub

    'Protected Sub btnOtherGridUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOtherGridUpdate.Click
    '    Try
    '        dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
    '        '  If txtAmount.Text <> "" Then
    '        If Not dt Is Nothing Then
    '            '    dt.Rows(intind)("OtherAmount") = txtAmount.Text
    '            dt.Rows(intind)("ICURRENT_AMD") = "U"
    '        End If
    '        ' End If
    '        dt.AcceptChanges()
    '        Session("DT_OthCharge") = dt
    '        ' grdOthercharge.DataSource = dt
    '        ' grdOthercharge.DataBind()
    '        Call gridctrclear()
    '        THIRDLEVEL.LoadTaxGrid()
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    'Protected Sub grdOthercharge_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles grdOthercharge.RowDeleting

    'End Sub

    'Protected Sub btnOtherGridReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOtherGridReset.Click
    '    Try
    '        gridctrclear()
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub

    Protected Sub cboOthercharges_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub

    ' Protected Sub btnOtherGridAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnOtherGridAdd.Click
    'Try
    '    dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
    '    Dim dr As DataRow
    '    If Not dt Is Nothing Then
    '        If txtAmount.Text <> "" Then
    '            dr = dt.NewRow
    '            dr("OtherChargesId") = cboOthercharges.SelectedItem.Value
    '            dr("OtherCharges") = cboOthercharges.SelectedItem.Text
    '            dr("OtherAmount") = txtAmount.Text
    '            dr("PurchaseReturnOtherID") = 0
    '            dr("ICURRENT_AMD") = "I"
    '            dt.Rows.Add(dr)
    '        End If
    '    End If
    '    dt.AcceptChanges()
    '    Session("DT_OthCharge") = dt
    '    grdOthercharge.DataSource = dt
    '    grdOthercharge.DataBind()
    '    Call gridctrclear()
    '    Exit Sub
    'Dim inti As Integer
    '    Try
    '        dt = CType(Session("DT_OthCharge"), System.Data.DataTable)
    'Dim dr As DataRow
    '        If Not dt Is Nothing Then
    ''   If txtAmount.Text <> "" Then
    '            dr = dt.NewRow
    ''For inti = 1 To dt.Rows.Count
    ''    If cboOthercharges.SelectedItem.Value = dt.Rows(inti - 1).Item("OtherChargesId") Then
    '            Call gridctrclear()
    ''lblerr.Text = "Item - Duplication"
    '            Exit Sub
    '        End If
    'Next
    '    dr("OtherChargesId") = cboOthercharges.SelectedItem.Value 'OtherChargesId
    '    dr("OtherCharges") = cboOthercharges.SelectedItem.Text
    '    dr("OtherAmount") = txtAmount.Text
    '    dr("PurchaseReturnOtherID") = 0
    '    dr("ICURRENT_AMD") = "I"
    '    dt.Rows.Add(dr)
    'End If
    'End If
    '        dt.AcceptChanges()
    '        Session("DT_OthCharge") = dt
    ''  grdOthercharge.DataSource = dt
    '' grdOthercharge.DataBind()
    '        Call gridctrclear()
    '        THIRDLEVEL.LoadTaxGrid()
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try


    'End Sub

    Protected Sub chkVat_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkVat.CheckedChanged
        'THIRDLEVEL.LoadTaxGrid()
    End Sub

    Protected Sub cboTax_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboTax.SelectedIndexChanged
        '  THIRDLEVEL.LoadTaxGrid()
    End Sub
    Protected Sub HidChangeIndex_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)

    End Sub
    Protected Sub sb_vattax(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hidvat_tax.ValueChanged
        'If Not Session("PurReturnTax") Is Nothing Then
        '    Dim dttax As DataTable = CType(Session("PurReturnTax"), DataTable)
        '    dttax.Rows.Clear()
        '    dttax.AcceptChanges()
        '    Session("PurReturnTax") = dttax
        'End If
        Dim ds2 As New DataSet
        Dim strparam2 As String = DBAC.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboTax.SelectedValue, 0)
        ds2 = DBAC.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
        If Not ds2 Is Nothing Then
            If ds2.Tables("Tax").Rows.Count > 0 Then
                taxpercent.Value = ds2.Tables("Tax").Rows(0)("Tax")
                pnlHidden.Update()
            End If
        End If

        Dim intIndex, intTaxable As Integer
        If Not Session("PurRtn_OthCharge" & "_" & hidGID.Value) Is Nothing Then
            Dim dt As DataTable = CType(Session("PurRtn_OthCharge" & "_" & hidGID.Value), DataTable)
            Dim dr() As DataRow
            dr = dt.Select("ICURRENT_AMD='X'")
            If dt.Rows.Count > 0 And dr.Length <= 0 Then
                For intIndex = 0 To dt.Rows.Count - 1
                    If CDbl(dt.Rows(intIndex)("TaxPercent")) > "0.00" Or CDbl(dt.Rows(intIndex)("TaxPercent")) > "0" Then
                        intTaxable = 1
                        Exit For
                    Else
                        intTaxable = 0
                    End If
                Next
            End If
            If intTaxable = 1 Then
                For intIndex = 0 To dt.Rows.Count - 1
                    If dt.Rows(intIndex)("PurchaseReturnOtherID") <> "0" Then
                        dt.Rows(intIndex)("ICURRENT_AMD") = "'D'"
                        Session("PurRtn_OthChargeID" & "_" & hidGID.Value) += dt.Rows(intIndex)("PurchaseReturnOtherID") & ","
                        dt.Rows(intIndex).Delete()
                    Else
                        dt.Rows.Clear()
                        Exit For
                    End If
                Next
                lblOtherError.Text = "Tax was changed should enter Taxable Other Charges as per changed Tax Value"
                Dim drNew As DataRow = dt.NewRow()
                drNew("ICURRENT_AMD") = "X"
                dt.Rows.Add(drNew)
                dt.AcceptChanges()
                Session("PurRtn_OthChargeID" & "_" & hidGID.Value) = dt
                FIFTHLEVEL.gridFill()
                pnlOTherCharges.Update()
            End If
        End If

        'ReCalculateTax()

        If chkGST.Checked = False And chkVat.Checked = True Then
            chkVat.Checked = True
            chkVat.Enabled = True
            cboTax.Enabled = False
            chkGST.Checked = False
        End If

        If chkGST.Checked = True Then
            chkVat.Enabled = False
        End If
        THIRDLEVEL.LoadTaxGrid()
    End Sub


    Sub sb_Rights()

        Try
            If (Not ds.Tables("ModulesUserRights") Is Nothing) Then
                If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                    DBAC.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                    Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
                End If
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1") Is Nothing And ds.Tables("ModulesUserRights2") Is Nothing) Then
                    ' If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    'End If
                End If
            End If
            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = DBAC.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "block")
            Else
                divdt.Style.Add("Display", "none")
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        DBAC.ModuleId = ModuleRights.ModuleEnumtype.PURCHASERETURN
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        DBAC.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

        Dim lodoptions As String
        lodoptions = ModuleRights.ModuleOptions.DCPurchase

    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try
            Dim gv As GridView, obj As Object

            HttpContext.Current.Session("DT_SalesPurRetSerialNoID" & "_" & hidGID.Value) = Nothing
            HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & hidGID.Value) = Nothing

            If Not (Session("DT_PurRetSerialNo" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_PurRetSerialNo" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurRetSerialNo" & "_" & hidGID.Value) = dt
                grdSerialNo.DataSource = dt
                grdSerialNo.DataBind()
            End If
            If Not (Session("DT_PurRetSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("DT_PurRetSNoSummary" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("DT_PurRetSNoSummary" & "_" & hidGID.Value) = dt
                grdSNOSummary.DataSource = dt
                grdSNOSummary.Style.Add("display", "none")
                upnlSNOSummary.Update()
            End If
            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessPurRet" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurRet" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurRet" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurRtn_OthCharge" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRtn_OthCharge" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRtn_OthCharge" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurReturnTax" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurReturnTax" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurReturnTax" & "_" & hidGID.Value) = dt
            End If
            ' ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            gvTax.DataSource = Session("PurReturnTax" & "_" & hidGID.Value)
            gvTax.DataBind()
            pnltax.Update()
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False
            Me.THIRDLEVEL.gridFill()
            Me.FIFTHLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()
            '  displaygridtotal()
            CalculateTotals()
            hidmode.Value = "0"
        
            Session("PurchaseReturnflag") = Nothing
            cboAgainst.Enabled = True
            '   UpdatePanel1.Update()
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            FIFTHLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            HttpContext.Current.Session("SessPurRetID" & "_" & hidGID.Value) = Nothing
            HttpContext.Current.Session("PurRtn_OthChargeID" & "_" & hidGID.Value) = Nothing
            HttpContext.Current.Session("PurchaseReturnflag") = Nothing
            hidpr.Value = "0"
            'Dim strparam As String = ""
            'Dim ArSQL As ArrayList = New ArrayList()
            'Dim ArParam As ArrayList = New ArrayList()
            'Dim ArTblNm As ArrayList = New ArrayList
            'modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))
            'strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            'ArSQL.Add("USP_S_50084_BranchStockPoint")
            'ArTblNm.Add("StockPoint")
            'ArParam.Add(strparam)
            'Dim ds1 As New DataSet
            'ds1 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            'DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds1.Tables("StockPoint"))
            'If cboStockPoint.Items.Count > 2 Then
            '    If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
            '        Dim i As Integer = 0
            '        For Each row As DataRow In ds1.Tables("StockPoint").Rows
            '            Dim SID As Integer = CInt(row("BranchID"))
            '            i += 1
            '            If SID > 0 Then
            '                cboStockPoint.Enabled = True
            '                cboStockPoint.SelectedIndex = i
            '                pnlstockpoint.Update()
            '                Exit For
            '            End If
            '        Next
            '    End If
            'Else
            '    cboStockPoint.Enabled = True
            '    cboStockPoint.SelectedIndex = "1"
            '    pnlstockpoint.Update()
            'End If
            If chkGST.Checked = False And chkVat.Checked = True Then
                chkVat.Checked = True
                chkVat.Enabled = True
                cboTax.Enabled = False
                chkGST.Checked = False
            End If

            If chkGST.Checked = True Then
                chkVat.Enabled = False
                chkGST.Enabled = False
                chkVat.Checked = False
                cboTax.Enabled = False
                cboTax.SelectedValue = "-1"
            End If

            If chkGST.Checked = False And chkVat.Checked = False Then
                If cboTax.Items.Count = 2 Then
                    cboTax.SelectedIndex = "1"
                    cboTax.Enabled = False
                    pnlcbotax.Update()
                End If
            End If
            lblOtherError.Text = ""
            pnlOTherCharges.Update()

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sbSupplierselect(ByVal sender As Object, ByVal e As EventArgs) Handles hidSupplierselect.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessPurRet" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPurRet" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPurRet" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurRtn_OthCharge" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurRtn_OthCharge" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurRtn_OthCharge" & "_" & hidGID.Value) = dt
            End If
            If Not (Session("PurReturnTax" & "_" & hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("PurReturnTax" & "_" & hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("PurReturnTax" & "_" & hidGID.Value) = dt
            End If
            ' ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
            gvTax.DataSource = Session("PurReturnTax" & "_" & hidGID.Value)
            gvTax.DataBind()
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False
            Me.THIRDLEVEL.gridFill()
            Me.FIFTHLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()
            '  displaygridtotal()
            CalculateTotals()
            hidmode.Value = "0"

            Session("PurchaseReturnflag") = Nothing
            cboAgainst.Enabled = True
            '   UpdatePanel1.Update()
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            FIFTHLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(cboStockPoint)
            HttpContext.Current.Session("SessPurRetID" & "_" & hidGID.Value) = Nothing
            HttpContext.Current.Session("PurRtn_OthChargeID" & "_" & hidGID.Value) = Nothing
            HttpContext.Current.Session("PurchaseReturnflag") = Nothing
            hidpr.Value = "0"
            If cboStockPoint.Items.Count = 2 Then
                cboStockPoint.SelectedIndex = "1"
                pnlstockpoint.Update()
            End If
            If cboTax.Items.Count = 2 Then
                cboTax.SelectedIndex = "1"
                pnlcbotax.Update()
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


    Protected Sub sb_seeclear(ByVal sender As Object, ByVal e As System.EventArgs) Handles Hid_against.ValueChanged
        '  Dim gv As GridView, obj As Object

        HttpContext.Current.Session("DT_SalesPurRetSerialNoID" & "_" & hidGID.Value) = Nothing
        HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & hidGID.Value) = Nothing

        If Not (Session("DT_PurRetSerialNo" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_PurRetSerialNo" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_PurRetSerialNo" & "_" & hidGID.Value) = dt
            grdSerialNo.DataSource = dt
            grdSerialNo.DataBind()
        End If
        If Not (Session("DT_PurRetSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_PurRetSNoSummary" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_PurRetSNoSummary" & "_" & hidGID.Value) = dt
            grdSNOSummary.DataSource = dt
            grdSNOSummary.Style.Add("display", "none")
            upnlSNOSummary.Update()
        End If
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()

        If Not (Session("SessPurRet" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As System.Data.DataTable
            dt = CType(Session("SessPurRet" & "_" & hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            Session("SessPurRet" & "_" & hidGID.Value) = dt

            '   ScriptManager1.SetFocus(usrctrlSupplier.FindControl("txtsearch"))
        End If
        Me.THIRDLEVEL.gridFill()
        'obj = THIRDLEVEL.FindControl("SECONDLEVEL")
        'obj.bolHeaderFlag = False
        'obj.GridView_DataBind()
        'obj.GridHeader()
        'gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
        'gv.FooterRow.Visible = False
        'gv.Rows(0).Visible = False
        '  CalculateTotals()
    End Sub


    Public Sub CalculateTotals()
        Try
            Dim gridPurret As Grid_PurchaseReturn = New Grid_PurchaseReturn
            gridPurret.GetParentObj(Me.THIRDLEVEL.Parent)
            gridPurret.CalculateTotals()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    'Private Sub displaygridtotal()
    '    Dim dttot As New DataTable()
    '    Dim drtot As DataRow
    '    Dim Description As New DataColumn("Description")
    '    Dim Amount As New DataColumn("Amount")

    '    dttot.Columns.Add(Description)
    '    dttot.Columns.Add(Amount)

    '    drtot = dttot.NewRow
    '    drtot("Description") = "Total Amount"
    '    drtot("Amount") = Format(ds.Tables("PurRet").Rows(0)("TotalAmount"), "F")
    '    dttot.Rows.Add(drtot)
    '    drtot = dttot.NewRow
    '    drtot("Description") = "Total Tax Amount"
    '    drtot("Amount") = Format(ds.Tables("PurRet").Rows(0)("TotalTaxAmount"), "F")
    '    dttot.Rows.Add(drtot)
    '    drtot = dttot.NewRow
    '    drtot("Description") = "Total Other Amount"
    '    drtot("Amount") = Format(ds.Tables("PurRet").Rows(0)("TotalOtherAmount"), "F")
    '    dttot.Rows.Add(drtot)
    '    drtot = dttot.NewRow
    '    drtot("Description") = "Grand Total Amount"
    '    drtot("Amount") = Format(ds.Tables("PurRet").Rows(0)("GrandTotalAmount"), "F")
    '    dttot.Rows.Add(drtot)
    '    dttot.AcceptChanges()

    '    gvtotal.DataSource = dttot
    '    gvtotal.DataBind()
    'End Sub

    Protected Sub sb_SerialNo(ByVal sender As Object, ByVal e As EventArgs) Handles HidSerialNo.ValueChanged
        Try
            IDSerialNoGrid.sb_SerialNo()
            pnlSerialNo.Style.Add("display", "block")
            upnlSerialNo.Update()
        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_SNoSessionAdd(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionAdd.ValueChanged
        Try
            IDSerialNoGrid.sb_SNoSessionAdd()

            If lblQtyErrMsg.Text <> "" Then
                Exit Sub
            Else
                pnlSerialNo.Style.Add("display", "none")
                upnlSerialNo.Update()

                Dim obj As Object
                obj = THIRDLEVEL.FindControl("SECONDLEVEL")
                Dim GVIdeaGrid As GridView
                GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
                Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
                ScriptManager1.SetFocus(txtPacking)
            End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub sb_SNoSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSNoSessionClear.ValueChanged
        Try
            IDSerialNoGrid.sb_SerialNo()

            Dim obj As Object
            obj = THIRDLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txt_NO As Usr_Ctrl_SearchListVer2
            Dim dd_Item_DetailId As Usr_Ctrl_SearchListVer2
            'Dim txt_item As Usr_Ctrl_SearchListVer2

            txt_NO = CType(headerRow.FindControl("txt_NO"), Usr_Ctrl_SearchListVer2)
            dd_Item_DetailId = CType(headerRow.FindControl("dd_Item_DetailId"), Usr_Ctrl_SearchListVer2)
            'txt_item = CType(headerRow.FindControl("txt_item"), Usr_Ctrl_SearchListVer2)

            txt_NO.UsrCtrlText = txt_NO.UsrCtrlText
            txt_NO.UsrCtrlValue = txt_NO.UsrCtrlValue
            txt_NO.UsrCtrlEnabled = False
            txt_NO.UsrCtrl_AcceptChanges()

            dd_Item_DetailId.UsrCtrlText = dd_Item_DetailId.UsrCtrlText
            dd_Item_DetailId.UsrCtrlValue = dd_Item_DetailId.UsrCtrlValue
            dd_Item_DetailId.UsrCtrlEnabled = False
            dd_Item_DetailId.UsrCtrl_AcceptChanges()

            'txt_item.UsrCtrlText = txt_item.UsrCtrlText
            'txt_item.UsrCtrlValue = txt_item.UsrCtrlValue
            'txt_item.UsrCtrlEnabled = False
            'txt_item.UsrCtrl_AcceptChanges()

            pnlSerialNo.Style.Add("display", "none")
            upnlSerialNo.Update()

            HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & hidGID.Value) = Nothing
            Dim txtPacking As TextBox = CType(headerRow.FindControl("txt_Packing"), TextBox)
            ScriptManager1.SetFocus(txtPacking)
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
            intind = e.RowIndex
            IDSerialNoGrid.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub hidSerialSessClear_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSerialSessClear.ValueChanged
        Try

            Dim dts As New DataTable
            If Not (HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & hidGID.Value) Is Nothing) Then
                dts = CType(HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & hidGID.Value), DataTable)
                dts.Rows.Clear()
                dts.AcceptChanges()
                HttpContext.Current.Session("DT_PurRetSerialNo" & "_" & hidGID.Value) = dts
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
        Try
            ''Dim dtItem As New DataTable
            ''Dim dtSummary As New DataTable
            ''Dim dtSerialNo As New DataTable
            ''dtItem = CType(Session("SessPurRet"), DataTable)

            ''If Not dtItem Is Nothing Then
            ''    Dim drSno() As DataRow
            ''    drSno = dbac.fn_UpdateDetail_Dt_X(dtItem)

            ''    If drSno.Length <= 0 Then
            ''        dtSummary = CType(Session("DT_PurRetSNoSummary"), DataTable)
            ''        If Not dtSummary Is Nothing Then
            ''            dtSummary.Rows.Clear()
            ''            dtSummary.AcceptChanges()
            ''        End If
            ''        Session("DT_PurRetSNoSummary") = dtSummary
            ''        upnlSerialNo.Update()
            ''    End If
            ''Else
            ''    dtSummary = CType(Session("DT_PurRetSNoSummary"), DataTable)
            ''    If Not dtSummary Is Nothing Then
            ''        dtSummary.Rows.Clear()
            ''        dtSummary.AcceptChanges()
            ''    End If
            ''    Session("DT_PurRetSNoSummary") = dtSummary
            ''    upnlSerialNo.Update()
            ''End If

        Catch ex As Exception
            lblQtyErrMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_hidpageUnload(ByVal sender As Object, ByVal e As EventArgs) Handles hidpageUnload.ValueChanged

        HttpContext.Current.Session("DT_SalesPurRetSerialNoID" & "_" & hidGID.Value) = Nothing
        HttpContext.Current.Session("serialPurRetSummDelFlag" & "_" & hidGID.Value) = Nothing

        If Not (Session("DT_PurRetSerialNo" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_PurRetSerialNo" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_PurRetSerialNo" & "_" & hidGID.Value) = dt
        End If
        If Not (Session("DT_PurRetSNoSummary" & "_" & hidGID.Value) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("DT_PurRetSNoSummary" & "_" & hidGID.Value), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_PurRetSNoSummary" & "_" & hidGID.Value) = dt
        End If
    End Sub
    Public Sub Stkclear(ByVal sender As Object, ByVal e As EventArgs) Handles HidSTkClear.ValueChanged
        Dim strparam As String = ""
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList
        strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        ArSQL.Add("USP_S_50084_BranchStockPoint")
        ArTblNm.Add("StockPoint")
        ArParam.Add(strparam)
        Dim ds1 As New DataSet
        ds1 = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        DBAC.sb_SelectInAssign_SI(cboStockPoint, "Name", "StockPointID", ds1.Tables("StockPoint"))
        If cboStockPoint.Items.Count > 2 Then
            If Not IsDBNull(ds1.Tables("StockPoint").Rows(0)("BranchID")) Then
                Dim i As Integer = 0
                For Each row As DataRow In ds1.Tables("StockPoint").Rows
                    Dim SID As Integer = CInt(row("BranchID"))
                    i += 1
                    If SID > 0 Then
                        cboStockPoint.Enabled = True
                        cboStockPoint.SelectedIndex = i
                        pnlstockpoint.Update()
                        Exit For
                    Else
                        cboStockPoint.Enabled = True
                        cboStockPoint.SelectedIndex = "-1"
                        pnlstockpoint.Update()
                    End If
                Next
            End If
        Else
            cboStockPoint.Enabled = True
            cboStockPoint.SelectedIndex = "1"
            pnlstockpoint.Update()
        End If
    End Sub
End Class
