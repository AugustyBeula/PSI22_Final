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

Partial Class ITEMA_TN_Quotation_ITEMA
    Inherits System.Web.UI.Page
    Public Shared intind As Int16
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim dt As New DataTable

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Session("PurchaseIndex") = Nothing
        Session("OtherChargesIndex") = "8"
        Session("SalesIndex") = "8"
        Try


            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            sb_ModuleDet()
            If Not Request.QueryString("id") Is Nothing Then
                hidQNo.Value = Request.QueryString("id")
            Else
                hidQNo.Value = "0"

            End If

            Session("sessionquery") = " tmQUOT.branchid=" & Session("branchid")

            If Page.IsPostBack Then Exit Sub
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)


            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))

            If (Session("Quotationflag") <> Nothing And hidQNo.Value <> "0") Then
                hidmode.Value = Session("Quotationflag")

            Else
                hidmode.Value = "0"
            End If

            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")

            hidpyear.Value = Session("FinYear")


            Me.RegisterStartupScript("DateScr", "<SCRIPT type='text/javascript'>Calendar.setup({ inputField     :    'IdeatecTransaction_ContentPlaceHolder1_txtDate', ifFormat       :    'dd-M-y', button         :    'btndt', singleClick    :    false}); </SCRIPT>")

            If Not Page.IsPostBack Then
                CalculateTotals()
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_Quotation", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidGridFormatOC.Value = dbac.fnFormatGridVer1("InvOtherChargesVer2", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))

                ' loadDropdown()
                Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)
            End If

            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList

            'User Rights
            modRights.sb_RightsProc(astrSql, astrNme, astrData, dbac.ModuleId, Session("empid"))
            'User Rights
            If hidQNo.Value <> "0" And Session("Quotationflag") <> Nothing Then
                astrData.Add(dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQNo.Value, 0))
                astrSql.Add("SP_01207_S_Quotation")
                astrNme.Add("QUOT")
            End If

            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

            If Not ds Is Nothing Then
                sb_Rights()
                If hidQNo.Value <> "0" And Session("Quotationflag") <> Nothing Then
                    If Page.IsPostBack Then Exit Sub

                    'Dim dtpb As System.Data.DataTable
                    'dtpb = CType(Session("SessQT"), System.Data.DataTable)
                    'dtpb = ds.Tables("QUOT1")
                    'Session("SessQT") = dtpb

                    'Dim dtother As System.Data.DataTable
                    'dtother = ds.Tables("QUOT2")
                    'Session("Quot_OthCharge") = dtother




                    Dim dttot As New DataTable()
                    Dim drtot As DataRow
                    Dim Description As New DataColumn("Description")
                    Dim Amount As New DataColumn("Amount")

                    dttot.Columns.Add(Description)
                    dttot.Columns.Add(Amount)

                    drtot = dttot.NewRow
                    drtot("Description") = "Total Amount"
                    drtot("Amount") = Format(ds.Tables("QUOT").Rows(0)("TotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Other Amount"
                    drtot("Amount") = Format(ds.Tables("QUOT").Rows(0)("TotalOtherAmount"), "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Grand Total Amount"
                    drtot("Amount") = Format(ds.Tables("QUOT").Rows(0)("GrandTotalAmount"), "F")
                    dttot.Rows.Add(drtot)
                    dttot.AcceptChanges()

                    gvtotal.DataSource = dttot
                    gvtotal.DataBind()
                    If ds.Tables("QUOT").Rows.Count > 0 Then

                        usrctrlCustomer.UsrCtrlEnabled = False
                        usrctrlCustomer.UsrCtrl_AcceptChanges()
                        Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("No")) Then
                            If Session("FinYear") <> ds.Tables("QUOT").Rows(0)("Year") Then
                                txtQuotationNo.Text = ds.Tables("QUOT").Rows(0)("No") & "/" & ds.Tables("QUOT").Rows(0)("Year")
                            Else
                                txtQuotationNo.Text = ds.Tables("QUOT").Rows(0)("No")
                            End If
                            txtQuotationNo.Enabled = False
                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("CustomerID")) Then
                            hidcustomerid.Value = ds.Tables("QUOT").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrlValue = ds.Tables("QUOT").Rows(0)("CustomerID")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()

                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("QUOT").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("Reference")) Then
                            txtReference.Text = ds.Tables("QUOT").Rows(0)("Reference")
                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("CustomerID")) Then
                            hidcustomerid.Value = ds.Tables("QUOT").Rows(0)("CustomerID")
                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("Name")) Then
                            usrctrlCustomer.UsrCtrlText = ds.Tables("QUOT").Rows(0)("Name")
                            usrctrlCustomer.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("CustomerReference")) Then
                            txtCustRef.Text = ds.Tables("QUOT").Rows(0)("CustomerReference")
                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("Validity")) Then
                            txtValidity.Text = ds.Tables("QUOT").Rows(0)("Validity")
                        End If
                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("QUOT").Rows(0)("Remarks")
                        End If

                        If Not IsDBNull(ds.Tables("QUOT").Rows(0)("Year")) Then
                            hidpyear.Value = ds.Tables("QUOT").Rows(0)("Year")
                        End If
                        btnSearch.Style.Add("display", "none")
                        btnnew.Style.Add("display", "none")
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Try
            Me.THIRDLEVEL.gridFill()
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
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

            If (arRights(5).ToLower = "y") Then
                hidqtyoverride.Value = "1"
            Else
                hidqtyoverride.Value = "0"
            End If


            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.QUOTATION
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub gridctrclear()
        Try

            THIRDLEVEL.LoadTaxGrid()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub loadDropdown()
        Try

            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            ArSQL.Add("sp_01206_s_OtherCharges")
            AlTabname.Add("OthCharge")
            ArParam.Add(strparam)
            ds2 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
            If Not ds2 Is Nothing Then
                If (ds2.Tables(0).Rows.Count > 0) Then
                    ' dbac.sb_SelectInAssign_SI(cboOthercharges, "Name", "OtherChargeID", ds2.Tables("OthCharge"))
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessionClear.ValueChanged
        Try
            Dim gv As GridView, obj As Object
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessQT") Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessQT"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessQT") = dt
            End If
            If Not (Session("Quot_OthCharge") Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("Quot_OthCharge"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("Quot_OthCharge") = dt
            End If
            obj = FIFTHLEVEL.FindControl("SECONDLEVEL") ' resetting other charges grid
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            gv.FooterRow.Visible = False
            gv.Rows(0).Visible = False
            'grdOthercharge.DataSource = dt
            'grdOthercharge.DataBind()
            'pnlOTherCharges.Update()
            Me.THIRDLEVEL.gridFill()
            FIFTHLEVEL.loadDropdown()
            CalculateTotals()
            hidmode.Value = "0"
            Session("Quotationflag") = Nothing
            UpdatePanelCtrl.Update()
            Me.THIRDLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Public Sub CalculateTotals()
        Try
            Dim gridQuot As Grid_Quotation = New Grid_Quotation
            gridQuot.GetParentObj(Me.THIRDLEVEL)
            gridQuot.CalculateTotals()
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
   End Class
