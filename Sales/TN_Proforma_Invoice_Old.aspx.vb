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
Partial Class Sales_Proforma_Invoice_OLD
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim dt As DataTable
    Dim ds As DataSet
    Dim modRights As New ModuleRights
    Dim lngsearchlist As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("PurchaseIndex") = Nothing
        Session("GeneralIndex") = Nothing
        Session("SalesIndex") = "15"
        Session("OtherChargesIndex") = "15"


        Try
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
            UpdatePanelCtrl.Update()

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmProformaInvoices_Old")
            pnlLastVoucherNo.Update()


            If Not Request.QueryString("id") Is Nothing Then
                hidpb.Value = Request.QueryString("id")
            Else
                hidpb.Value = "0"
            End If
            'hidGridFormat.Value = dbac.fnFormatGridVer1("GD_Sales_ProformaInvoice", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormat.Value = dbac.fnFormatGridVer1("GD_Sales_ProformaInvoice_Old", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            hidGridFormatOC.Value = dbac.fnFormatGridVer1("ProformaOtherCharges_Old", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
            Session("sessionquery") = " tmPI.branchid=" & Session("branchid") & " and year=" & Session("Finyear")
            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootId As String
            Dim speRootIdOther As String
            Dim specificRootName As String
            Dim specificLbr As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
            Dim xpathQueryother As String
            Dim specificRootNodeother As XmlNode
            Dim sessionDtNameNodeother As XmlNode
            Dim sessionDtDelNodeother As XmlNode

            Dim xpathQuerylabr As String
            Dim sessionDtNameNodelbr As XmlNode
            Dim sessionDtDelNodelbr As XmlNode


            If Not Page.IsPostBack Then

                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString

            End If



            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)

            specificRootName = "GD_Sales_ProformaInvoice_Old"
            speRootIdOther = "ProformaOtherCharges_Old"
            '   specificLbr = "InvoiceLabourBillVer1"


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
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)



            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))

            If (Session("proformainvoiceflag") <> Nothing And hidpb.Value <> "0") Then
                hidmode.Value = Session("proformainvoiceflag")
                If Page.IsPostBack Then
                    Session("proformainvoiceflag") = Nothing
                End If
            Else
                hidmode.Value = "0"
            End If

            Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(1);</script>")


            hidbranch.Value = Session("BranchID")
            hidpyear.Value = Session("FinYear")
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))


            Me.ClientScript.RegisterStartupScript(Me.GetType, "DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")

            If Not Page.IsPostBack Then
                HttpContext.Current.Session("SessPIID" + "_" + hidGID.Value) = Nothing
                CalculateTotals()
                Dim dt1 As New DataTable()
                Dim OtherChargesId As New DataColumn("OtherChargesId")
                Dim OtherCharges As New DataColumn("OtherCharges")
                Dim Amount As New DataColumn("OtherAmount")
                Dim DCPurchaseBillOtherID As New DataColumn("ProformaInvoiceOtherID")
                Dim ICurrent_AMD As New DataColumn("ICurrent_AMD")
                dt1.Columns.Add(OtherCharges)
                dt1.Columns.Add(OtherChargesId)
                dt1.Columns.Add(Amount)
                dt1.Columns.Add(DCPurchaseBillOtherID)
                dt1.Columns.Add(ICurrent_AMD)

                Session("DT_OthCharge" + "_" + hidGID.Value) = dt1
                Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)
            End If


            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            'User Rights
            modRights.sb_aDefaultvalues(astrSql, astrNme, astrData, dbac.ModuleId)
            If hidpb.Value <> "0" Then
                astrData.Add(dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidpb.Value, 0))
                'astrSql.Add("SP_00444_S_ProformaInvoices")
                astrSql.Add("SP_00444_S_ProformaInvoices_Old")
                astrNme.Add("SelPI")
            End If

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then

                sb_Rights()
                If hidpb.Value <> "0" Then

                    If Page.IsPostBack Then Exit Sub

                    Dim dtpb As System.Data.DataTable
                    dtpb = CType(Session("SessPI" + "_" + hidGID.Value), System.Data.DataTable)
                    dtpb = ds.Tables("SelPI1")
                    Session("SessPI" + "_" + hidGID.Value) = dtpb

                    Dim dtother As System.Data.DataTable
                    dtother = ds.Tables("SelPI2")
                    Session("DT_OthCharge" + "_" + hidGID.Value) = dtother
                    If dtother.Rows.Count > 0 Then
                    End If

                    Dim dttot As New DataTable()
                    Dim drtot As DataRow
                    Dim Description As New DataColumn("Description")
                    Dim Amount As New DataColumn("Amount")

                    dttot.Columns.Add(Description)
                    dttot.Columns.Add(Amount)

                    drtot = dttot.NewRow
                    drtot("Description") = "Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Other Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("TotalOtherAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Grand Total Amount"
                    drtot("Amount") = Format(ds.Tables("SelPI").Rows(0)("GrandTotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    dttot.AcceptChanges()

                    gvtotal.DataSource = dttot
                    gvtotal.DataBind()
                    If ds.Tables("SelPI").Rows.Count > 0 Then
                        usrctrlCustomer.UsrCtrlEnabled = False
                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("No")) Then
                            If Session("FinYear") <> ds.Tables("SelPI").Rows(0)("Year") Then
                                txtPINVNO.Text = ds.Tables("SelPI").Rows(0)("No") & "/" & ds.Tables("SelPI").Rows(0)("Year")
                            Else
                                txtPINVNO.Text = ds.Tables("SelPI").Rows(0)("No")
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("SelPI").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("SelPI").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CustomerID")) Then
                            hidcustomerid.Value = ds.Tables("SelPI").Rows(0)("CustomerID")

                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Name")) Then
                            usrctrlCustomer.UsrCtrlText = ds.Tables("SelPI").Rows(0)("Name")
                            usrctrlCustomer.UsrCtrlValue = ds.Tables("SelPI").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("CustomerReference")) Then
                            txtCustRef.Text = ds.Tables("SelPI").Rows(0)("CustomerReference")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Validity")) Then
                            txtValidity.Text = ds.Tables("SelPI").Rows(0)("Validity")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("SelPI").Rows(0)("Remarks")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("BranchID")) Then
                            hidbranch.Value = ds.Tables("SelPI").Rows(0)("BranchID")
                        End If
                        If Not IsDBNull(ds.Tables("SelPI").Rows(0)("Year")) Then
                            hidpyear.Value = ds.Tables("SelPI").Rows(0)("Year")
                        End If
                        btnSearch.Style.Add("display", "none")
                        btnnew.Style.Add("display", "none")
                    End If
                End If
            End If
            'Dim astrData As New ArrayList
            'Dim astrSql As New ArrayList
            'Dim astrNme As New ArrayList
            'modRights.sb_aDefaultvalues(sb_aOptions(astrSql, astrNme, astrData, ModuleRights.ModuleEnumtype.QUOTATION))
            'ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            'If Not ds Is Nothing Then
            '    sb_OptionalChanges(True)
            '    UpdatePaneldefault.update()
            '    UpdatePanelremarks.update()
            'End If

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
            sb_OptionalChanges(True)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_OptionalChanges(ByVal flag)
        Try
            If (flag = True) Then
                If (ds.Tables("aOptionsMACGRP").Rows.Count > 0) Then

                    Dim dr() As DataRow = ds.Tables("aOptionsMACGRP").Select("FieldName='Remarks'")
                    If (dr.Length = 1) Then
                        'If Not IsDBNull(dr(0)("DefaultValue")) Then
                        txtRemarks.Text = dr(0)("DefaultValue")
                        'End If
                    End If

                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='Validity'")
                    If (dr.Length = 1) Then
                        'If Not IsDBNull(dr(0)("DefaultValue")) Then
                        txtValidity.Text = dr(0)("DefaultValue")
                        'End If
                    End If
                    dr = ds.Tables("aOptionsMACGRP").Select("FieldName='DeliveryTerms'")
                    If (dr.Length = 1) Then
                        txtCustRef.Text = dr(0)("DefaultValue")
                    End If
                End If
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.PROFORMAINVOICE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)

    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessPI" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPI" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPI" + "_" + hidGID.Value) = dt
            End If
            If Not (Session("Proforma_OthCharge" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("Proforma_OthCharge" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("Proforma_OthCharge" + "_" + hidGID.Value) = dt
            End If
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
            CalculateTotals()
            hidmode.Value = "0"
            Session("proformainvoiceflag") = Nothing
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))
            'Dhanam 02-Feb-2011
            'aDefaultvalues
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            modRights.sb_aDefaultvalues(astrSql, astrNme, astrData, dbac.ModuleId)
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                sb_OptionalChanges(True)
                UPRemarks.Update()
                upValidity.Update()
            End If
            'aDefaultvalues
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub CalculateTotals()
        Try
            Dim gridProf As Grid_Proforma = New Grid_Proforma
            gridProf.GetParentObj(Me.THIRDLEVEL.Parent)
            gridProf.CalculateTotals()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
