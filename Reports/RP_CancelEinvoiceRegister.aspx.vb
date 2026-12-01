Imports System.Data.SqlClient
Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports System.IO
Imports System.Globalization
Imports DevExpress.Web.ASPxGridView
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraExport
Imports DevExpress.XtraPrinting.PrintableComponentLink
Imports System.Xml
Imports DBAccess.DBAccess
Partial Class Reports_RP_CancelEinvoiceRegister
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dsRights As New DataSet
    Dim DCSaleID As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

            'Session("Intentinvflag") = 1
            'Page.ClientScript.RegisterStartupScript(Type.GetType("System.String"), "addScript", "scrResolution()", True)

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

            If hid_PartNumber.Value = "" Then
                hid_ItemId.Value = ""
            End If

            If Not Page.IsPostBack Then
                cboBranch.Focus()
                sb_ModuleDet()
                Call db_loaddropdown()
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                chkFilters.Checked = True
                sb_Rights()
                'hidCustomer.Value = ""
                If Not Session("FinYear") Is Nothing Then
                    hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                    hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
                    hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
                    txtDateFrom.Value = hidFinStartDate.Value
                    SetDefaultDate()
                End If
                chkReportType.Checked = False
                ChkCust.Checked = False
                ChkItem.Checked = False
                gv_SDMaster.DataSourceID = ""
                gv_SDDetail.DataSourceID = ""
                cboBranch.SelectedValue = Session("BranchID")
                'Dim cbo_PropertyGroup As DropDownList = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)
                'cbo_PropertyGroup.SelectedValue = "THREADS"

            ElseIf Not Session("EInvoiceCancel") Is Nothing Then
                sb_Load()
                sb_LoadReport()
                sb_Assignvalues_CustProperty() ' To Enable Customer Property Search must add default scripts USP_G_10102_S_CustProperties,USP_G_10101_S_CustPropertyGroup
                sb_Assignvalues_ItemProperty()
            End If

            If chkFilters.Checked = True Then
                PnlDateFilter.Style.Add("display", "block")
                PanelDateFilter2.Style.Add("display", "block")
                PanelDateFilter3.Style.Add("display", "block")
                PanelDateFilter4.Style.Add("display", "block")
                chkFilters.Checked = True
            End If

            HidFinYear.Value = HttpContext.Current.Session("FinYear")

            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>fnchkchange();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "Against", "<script language='javascript'>fnTypechange();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "CustGst", "<script language='javascript'>fnchkCust();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "ChkItem", "<script language='javascript'>fnchkItem();</script>")

        Catch Ex As Exception
            'lblErrMsg.Text = Ex.Message
        End Try
    End Sub
    Private Sub grd_columnvisible()
        Try

            Dim cbo_PropertyGroup_PartNumber = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            If ChkCust.Checked = True Then

                If chkReportType.Checked = True Then
                    gv_SDDetail.Columns("Address").Visible = True
                    gv_SDDetail.Columns("City").Visible = True
                    gv_SDDetail.Columns("State").Visible = True
                    gv_SDDetail.Columns("GSTNo").Visible = True

                    gv_SDDetail.Columns("Year").VisibleIndex = 1
                    gv_SDDetail.Columns("Month").VisibleIndex = 2
                    gv_SDDetail.Columns("Branch").VisibleIndex = 3
                    gv_SDDetail.Columns("InvType").VisibleIndex = 4
                    gv_SDDetail.Columns("No").VisibleIndex = 5
                    gv_SDDetail.Columns("Date").VisibleIndex = 6
                    gv_SDDetail.Columns("Reference").VisibleIndex = 7
                    gv_SDDetail.Columns("Customer").VisibleIndex = 8
                    gv_SDDetail.Columns("Address").VisibleIndex = 9
                    gv_SDDetail.Columns("City").VisibleIndex = 10
                    gv_SDDetail.Columns("State").VisibleIndex = 11
                    gv_SDDetail.Columns("GSTNo").VisibleIndex = 12
                    gv_SDDetail.Columns("Executive").VisibleIndex = 13
                    gv_SDDetail.Columns("Against").VisibleIndex = 14
                    gv_SDDetail.Columns("AgainstRefNos").VisibleIndex = 15
                    gv_SDDetail.Columns("DCSONo").VisibleIndex = 16
                    gv_SDDetail.Columns("CustomerPONos").VisibleIndex = 17
                    gv_SDDetail.Columns("StockPoint").VisibleIndex = 18
                    gv_SDDetail.Columns("PartNumber").VisibleIndex = 19
                    gv_SDDetail.Columns("Item").VisibleIndex = 20
                    gv_SDDetail.Columns("UOM").VisibleIndex = 21
                    gv_SDDetail.Columns("Qty").VisibleIndex = 22
                    gv_SDDetail.Columns("SaleRate").VisibleIndex = 23
                    gv_SDDetail.Columns("ItemAmount").VisibleIndex = 24
                    gv_SDDetail.Columns("Tax").VisibleIndex = 25
                    gv_SDDetail.Columns("TaxAmount").VisibleIndex = 26
                    gv_SDDetail.Columns("OtherAmounts").VisibleIndex = 27
                    gv_SDDetail.Columns("TotItemAmount").VisibleIndex = 28
                    gv_SDDetail.Columns("SaleRetNos").VisibleIndex = 29
                    gv_SDDetail.Columns("SaleRetQty").VisibleIndex = 30
                    gv_SDDetail.Columns("TotInvQty").VisibleIndex = 31
                    gv_SDDetail.Columns("TotalInvAmount").VisibleIndex = 32
                    gv_SDDetail.Columns("Remarks").VisibleIndex = 33

                    UpnlgrdDetail.Update()
                Else
                    gv_SDMaster.Columns("Address").Visible = True
                    gv_SDMaster.Columns("City").Visible = True
                    gv_SDMaster.Columns("State").Visible = True
                    gv_SDMaster.Columns("GSTNo").Visible = True

                    gv_SDMaster.Columns("Year").VisibleIndex = 1
                    gv_SDMaster.Columns("Month").VisibleIndex = 2
                    gv_SDMaster.Columns("Branch").VisibleIndex = 3
                    gv_SDMaster.Columns("InvType").VisibleIndex = 4
                    gv_SDMaster.Columns("No").VisibleIndex = 5
                    gv_SDMaster.Columns("Date").VisibleIndex = 6
                    gv_SDMaster.Columns("Reference").VisibleIndex = 7
                    gv_SDMaster.Columns("Customer").VisibleIndex = 8
                    gv_SDMaster.Columns("Address").VisibleIndex = 9
                    gv_SDMaster.Columns("City").VisibleIndex = 10
                    gv_SDMaster.Columns("State").VisibleIndex = 11
                    gv_SDMaster.Columns("GSTNo").VisibleIndex = 12
                    gv_SDMaster.Columns("Executive").VisibleIndex = 13
                    gv_SDMaster.Columns("Against").VisibleIndex = 14
                    gv_SDMaster.Columns("AgainstRefNos").VisibleIndex = 15
                    gv_SDMaster.Columns("DCSONo").VisibleIndex = 16
                    gv_SDMaster.Columns("CustomerPONos").VisibleIndex = 17
                    gv_SDMaster.Columns("StockPoint").VisibleIndex = 18
                    'gv_SDMaster.Columns("UOM").VisibleIndex = 19
                    gv_SDMaster.Columns("TotInvQty").VisibleIndex = 20
                    gv_SDMaster.Columns("TotItemAmount").VisibleIndex = 21
                    gv_SDMaster.Columns("TotTaxAmount").VisibleIndex = 22
                    gv_SDMaster.Columns("TotOtherCharges").VisibleIndex = 23
                    gv_SDMaster.Columns("RoundOffAmount").VisibleIndex = 24
                    gv_SDMaster.Columns("TotalInvAmount").VisibleIndex = 25
                    gv_SDMaster.Columns("SaleRetNos").VisibleIndex = 26
                    gv_SDMaster.Columns("SaleRetQty").VisibleIndex = 27
                    gv_SDMaster.Columns("Remarks").VisibleIndex = 28

                    UpnlgrdMaster.Update()
                End If

            Else

                If chkReportType.Checked = True Then
                    gv_SDDetail.Columns("Address").Visible = False
                    gv_SDDetail.Columns("City").Visible = False
                    gv_SDDetail.Columns("State").Visible = False
                    gv_SDDetail.Columns("GSTNo").Visible = False
                    UpnlgrdDetail.Update()
                Else
                    gv_SDMaster.Columns("Address").Visible = False
                    gv_SDMaster.Columns("City").Visible = False
                    gv_SDMaster.Columns("State").Visible = False
                    gv_SDMaster.Columns("GSTNo").Visible = False
                    UpnlgrdMaster.Update()
                End If

            End If

            If chkReportType.Checked = True Then
                If ChkItem.Checked = True And cbo_PropertyGroup_PartNumber.SelectedItem.Text = "GENERAL ITEMS" Then
                    gv_SDDetail.Columns("Articel").Visible = False
                    gv_SDDetail.Columns("Tkt").Visible = False
                    gv_SDDetail.Columns("Quality").Visible = False
                    gv_SDDetail.Columns("Brand").Visible = False
                    gv_SDDetail.Columns("Shade").Visible = False
                    gv_SDDetail.Columns("Size").Visible = False
                    gv_SDDetail.Columns("Color").Visible = False
                    gv_SDDetail.Columns("GName").Visible = True

                    gv_SDDetail.Columns("Year").VisibleIndex = 1
                    gv_SDDetail.Columns("Month").VisibleIndex = 2
                    gv_SDDetail.Columns("Branch").VisibleIndex = 3
                    gv_SDDetail.Columns("InvType").VisibleIndex = 4
                    gv_SDDetail.Columns("No").VisibleIndex = 5
                    gv_SDDetail.Columns("Date").VisibleIndex = 6
                    gv_SDDetail.Columns("Reference").VisibleIndex = 7
                    gv_SDDetail.Columns("Customer").VisibleIndex = 8

                    If ChkCust.Checked = True Then
                        gv_SDDetail.Columns("Address").VisibleIndex = 9
                        gv_SDDetail.Columns("City").VisibleIndex = 10
                        gv_SDDetail.Columns("State").VisibleIndex = 11
                        gv_SDDetail.Columns("GSTNo").VisibleIndex = 12
                    End If

                    gv_SDDetail.Columns("Executive").VisibleIndex = 13
                    gv_SDDetail.Columns("Against").VisibleIndex = 14
                    gv_SDDetail.Columns("AgainstRefNos").VisibleIndex = 15
                    gv_SDDetail.Columns("DCSONo").VisibleIndex = 16
                    gv_SDDetail.Columns("CustomerPONos").VisibleIndex = 17
                    gv_SDDetail.Columns("StockPoint").VisibleIndex = 18
                    gv_SDDetail.Columns("PartNumber").VisibleIndex = 19
                    gv_SDDetail.Columns("Item").VisibleIndex = 20
                    gv_SDDetail.Columns("GName").VisibleIndex = 28
                    gv_SDDetail.Columns("UOM").VisibleIndex = 29
                    gv_SDDetail.Columns("Qty").VisibleIndex = 30
                    gv_SDDetail.Columns("SaleRate").VisibleIndex = 31
                    gv_SDDetail.Columns("ItemAmount").VisibleIndex = 32
                    gv_SDDetail.Columns("Tax").VisibleIndex = 33
                    gv_SDDetail.Columns("TaxAmount").VisibleIndex = 34
                    gv_SDDetail.Columns("OtherAmounts").VisibleIndex = 35
                    gv_SDDetail.Columns("TotItemAmount").VisibleIndex = 36
                    gv_SDDetail.Columns("SaleRetNos").VisibleIndex = 37
                    gv_SDDetail.Columns("SaleRetQty").VisibleIndex = 38
                    gv_SDDetail.Columns("TotInvQty").VisibleIndex = 39
                    gv_SDDetail.Columns("TotalInvAmount").VisibleIndex = 40
                    gv_SDDetail.Columns("Remarks").VisibleIndex = 41

                    UpnlgrdDetail.Update()
                ElseIf ChkItem.Checked = True And cbo_PropertyGroup_PartNumber.SelectedItem.Text = "THREADS" Then
                    gv_SDDetail.Columns("Articel").Visible = True
                    gv_SDDetail.Columns("Tkt").Visible = True
                    gv_SDDetail.Columns("Quality").Visible = True
                    gv_SDDetail.Columns("Brand").Visible = True
                    gv_SDDetail.Columns("Shade").Visible = True
                    gv_SDDetail.Columns("Size").Visible = True
                    gv_SDDetail.Columns("Color").Visible = True
                    gv_SDDetail.Columns("GName").Visible = False

                    gv_SDDetail.Columns("Year").VisibleIndex = 1
                    gv_SDDetail.Columns("Month").VisibleIndex = 2
                    gv_SDDetail.Columns("Branch").VisibleIndex = 3
                    gv_SDDetail.Columns("InvType").VisibleIndex = 4
                    gv_SDDetail.Columns("No").VisibleIndex = 5
                    gv_SDDetail.Columns("Date").VisibleIndex = 6
                    gv_SDDetail.Columns("Reference").VisibleIndex = 7
                    gv_SDDetail.Columns("Customer").VisibleIndex = 8

                    If ChkCust.Checked = True Then
                        gv_SDDetail.Columns("Address").VisibleIndex = 9
                        gv_SDDetail.Columns("City").VisibleIndex = 10
                        gv_SDDetail.Columns("State").VisibleIndex = 11
                        gv_SDDetail.Columns("GSTNo").VisibleIndex = 12
                    End If

                    gv_SDDetail.Columns("Executive").VisibleIndex = 13
                    gv_SDDetail.Columns("Against").VisibleIndex = 14
                    gv_SDDetail.Columns("AgainstRefNos").VisibleIndex = 15
                    gv_SDDetail.Columns("DCSONo").VisibleIndex = 16
                    gv_SDDetail.Columns("CustomerPONos").VisibleIndex = 17
                    gv_SDDetail.Columns("StockPoint").VisibleIndex = 18
                    gv_SDDetail.Columns("PartNumber").VisibleIndex = 19
                    gv_SDDetail.Columns("Item").VisibleIndex = 20
                    gv_SDDetail.Columns("Articel").VisibleIndex = 21
                    gv_SDDetail.Columns("Tkt").VisibleIndex = 22
                    gv_SDDetail.Columns("Quality").VisibleIndex = 23
                    gv_SDDetail.Columns("Brand").VisibleIndex = 24
                    gv_SDDetail.Columns("Shade").VisibleIndex = 25
                    gv_SDDetail.Columns("Size").VisibleIndex = 26
                    gv_SDDetail.Columns("Color").VisibleIndex = 27
                    gv_SDDetail.Columns("UOM").VisibleIndex = 29
                    gv_SDDetail.Columns("Qty").VisibleIndex = 30
                    gv_SDDetail.Columns("SaleRate").VisibleIndex = 31
                    gv_SDDetail.Columns("ItemAmount").VisibleIndex = 32
                    gv_SDDetail.Columns("Tax").VisibleIndex = 33
                    gv_SDDetail.Columns("TaxAmount").VisibleIndex = 34
                    gv_SDDetail.Columns("OtherAmounts").VisibleIndex = 35
                    gv_SDDetail.Columns("TotItemAmount").VisibleIndex = 36
                    gv_SDDetail.Columns("SaleRetNos").VisibleIndex = 37
                    gv_SDDetail.Columns("SaleRetQty").VisibleIndex = 38
                    gv_SDDetail.Columns("TotInvQty").VisibleIndex = 39
                    gv_SDDetail.Columns("TotalInvAmount").VisibleIndex = 40
                    gv_SDDetail.Columns("Remarks").VisibleIndex = 41

                    UpnlgrdDetail.Update()
                ElseIf ChkItem.Checked = True And cbo_PropertyGroup_PartNumber.SelectedItem.Text = "Select" Then
                    gv_SDDetail.Columns("Articel").Visible = True
                    gv_SDDetail.Columns("Tkt").Visible = True
                    gv_SDDetail.Columns("Quality").Visible = True
                    gv_SDDetail.Columns("Brand").Visible = True
                    gv_SDDetail.Columns("Shade").Visible = True
                    gv_SDDetail.Columns("Size").Visible = True
                    gv_SDDetail.Columns("Color").Visible = True
                    gv_SDDetail.Columns("GName").Visible = True

                    gv_SDDetail.Columns("Year").VisibleIndex = 1
                    gv_SDDetail.Columns("Month").VisibleIndex = 2
                    gv_SDDetail.Columns("Branch").VisibleIndex = 3
                    gv_SDDetail.Columns("InvType").VisibleIndex = 4
                    gv_SDDetail.Columns("No").VisibleIndex = 5
                    gv_SDDetail.Columns("Date").VisibleIndex = 6
                    gv_SDDetail.Columns("Reference").VisibleIndex = 7
                    gv_SDDetail.Columns("Customer").VisibleIndex = 8

                    If ChkCust.Checked = True Then
                        gv_SDDetail.Columns("Address").VisibleIndex = 9
                        gv_SDDetail.Columns("City").VisibleIndex = 10
                        gv_SDDetail.Columns("State").VisibleIndex = 11
                        gv_SDDetail.Columns("GSTNo").VisibleIndex = 12
                    End If

                    gv_SDDetail.Columns("Executive").VisibleIndex = 13
                    gv_SDDetail.Columns("Against").VisibleIndex = 14
                    gv_SDDetail.Columns("AgainstRefNos").VisibleIndex = 15
                    gv_SDDetail.Columns("DCSONo").VisibleIndex = 16
                    gv_SDDetail.Columns("CustomerPONos").VisibleIndex = 17
                    gv_SDDetail.Columns("StockPoint").VisibleIndex = 18
                    gv_SDDetail.Columns("PartNumber").VisibleIndex = 19
                    gv_SDDetail.Columns("Item").VisibleIndex = 20
                    gv_SDDetail.Columns("Articel").VisibleIndex = 21
                    gv_SDDetail.Columns("Tkt").VisibleIndex = 22
                    gv_SDDetail.Columns("Quality").VisibleIndex = 23
                    gv_SDDetail.Columns("Brand").VisibleIndex = 24
                    gv_SDDetail.Columns("Shade").VisibleIndex = 25
                    gv_SDDetail.Columns("Size").VisibleIndex = 26
                    gv_SDDetail.Columns("Color").VisibleIndex = 27
                    gv_SDDetail.Columns("GName").VisibleIndex = 28
                    gv_SDDetail.Columns("UOM").VisibleIndex = 29
                    gv_SDDetail.Columns("Qty").VisibleIndex = 30
                    gv_SDDetail.Columns("SaleRate").VisibleIndex = 31
                    gv_SDDetail.Columns("ItemAmount").VisibleIndex = 32
                    gv_SDDetail.Columns("Tax").VisibleIndex = 33
                    gv_SDDetail.Columns("TaxAmount").VisibleIndex = 34
                    gv_SDDetail.Columns("OtherAmounts").VisibleIndex = 35
                    gv_SDDetail.Columns("TotItemAmount").VisibleIndex = 36
                    gv_SDDetail.Columns("SaleRetNos").VisibleIndex = 37
                    gv_SDDetail.Columns("SaleRetQty").VisibleIndex = 38
                    gv_SDDetail.Columns("TotInvQty").VisibleIndex = 39
                    gv_SDDetail.Columns("TotalInvAmount").VisibleIndex = 40
                    gv_SDDetail.Columns("Remarks").VisibleIndex = 41

                    UpnlgrdDetail.Update()
                Else
                    gv_SDDetail.Columns("Articel").Visible = False
                    gv_SDDetail.Columns("Tkt").Visible = False
                    gv_SDDetail.Columns("Quality").Visible = False
                    gv_SDDetail.Columns("Brand").Visible = False
                    gv_SDDetail.Columns("Shade").Visible = False
                    gv_SDDetail.Columns("Size").Visible = False
                    gv_SDDetail.Columns("Color").Visible = False
                    gv_SDDetail.Columns("GName").Visible = False
                    UpnlgrdDetail.Update()
                End If
            End If

        Catch ex As Exception
        End Try
    End Sub
    Public Sub SetDefaultDate()
        Dim dtTodayDate As Date
        dtTodayDate = dbac.fn_LocalDt(Session("date"))

        If dtTodayDate >= hidFinStartDate.Value And dtTodayDate <= hidFinEndDate.Value Then
            txtDateTo.Value = Format(dtTodayDate, "dd-MMM-yyyy")
            hidDefaultEndDate.Value = Format(dtTodayDate, "dd-MMM-yyyy")
        Else
            txtDateTo.Value = hidFinEndDate.Value
            hidDefaultEndDate.Value = hidFinEndDate.Value
        End If
    End Sub

    Private Sub db_loaddropdown()
        Try
            Dim ds As DataSet
            Dim stringparam = ""
            ds = dbac.fn_sp_DataSet("SP_00050_S_Branches", stringparam)
            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboBranch, "name", "BranchID", ds.Tables(0))
                cboBranch.Items(0).Text = "All"
            End If
            cboBranch.SelectedValue = Session("BranchID")
            If ds.Tables(0).Rows.Count = 1 Then
                cboBranch.Enabled = False
            End If
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_Load()
        Dim hidQuery As New HiddenField
        Dim GVCustProperties As DataList
        Dim cbo_PropertyGroup_Customer As DropDownList
        Dim GVItemProperties As DataList
        Dim cbo_PropertyGroup_PartNumber As DropDownList
        Dim strPropSQL As String = ""
        Dim gvCustIndex As Integer
        Dim strCustPropSQL As String = ""
        Dim strTable As String = ""
        Dim strTemp_Customer As String = ""
        Dim strTemp_Item As String = ""
        Dim strSQL As String = ""
        Dim dsSD As New DataSet

        Try
            Session("EInvoiceCancel") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            strparam = ""

            If txtVoucherFrom.Text <> "" Then
                strparam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeInteger, txtVoucherFrom.Text, 1)
            Else
                strparam &= dbac.fn_concat("VNoFrom", EnumDbtype.DbTypeInteger, "", 1)
            End If
            If txtVoucherTo.Text <> "" Then
                strparam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeInteger, txtVoucherTo.Text, 1)
            Else
                strparam &= dbac.fn_concat("VNoTo", EnumDbtype.DbTypeInteger, "", 1)
            End If

            strparam &= dbac.fn_concat("DateFrom", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateFrom.Value), 1)
            strparam &= dbac.fn_concat("DateTo", EnumDbtype.DbTypeDBDate, Format("dd-MMM-yyyy", txtDateTo.Value), 1)

            If cboBranch.SelectedItem.Value <> -1 Then
                strparam &= dbac.fn_concat("BranchID", CType(EnumDbtype.DbTypeInteger, Integer), cboBranch.SelectedItem.Value, 1)
            Else
                strparam &= dbac.fn_concat("BranchID", CType(EnumDbtype.DbTypeInteger, Integer), "", 1)
            End If

            If cboBillAgainst.SelectedValue <> 0 Then
                strparam &= dbac.fn_concat("Against", EnumDbtype.DbTypeInteger, cboBillAgainst.SelectedItem.Value, 1)
            Else
                strparam &= dbac.fn_concat("Against", EnumDbtype.DbTypeInteger, "", 1)
            End If

            If hidAgainstRefNo.Value <> "" Then
                Dim AgainstRefNoSplit() As String = hidAgainstRefNo.Value.Split("/")
                strparam &= dbac.fn_concat("AgainstRefNo", EnumDbtype.DbTypeVarChar, AgainstRefNoSplit(0), 1)
            Else
                strparam &= dbac.fn_concat("AgainstRefNo", EnumDbtype.DbTypeVarChar, "", 1)
            End If

            ''------------Shajudheen
            

            GVCustProperties = CType(Me.CustomerPropertyGRID.FindControl("GVProperties"), DataList)

            Dim txt_Cust As Usr_Ctrl_SearchListVer2 = CType(Me.CustomerPropertyGRID.FindControl("usrctrlCustName"), Usr_Ctrl_SearchListVer2)
            Dim txt_CustName As TextBox = CType(txt_Cust.FindControl("txtsearch"), TextBox)
            Dim hidCusName As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hid_usrctrlCustName"), HiddenField)
            Dim hid_CustId As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hidCustomerID"), HiddenField)
            txt_Cust.UsrCtrlText = hidCusName.Value
            txt_Cust.UsrCtrlValue = hid_CustId.Value
            txt_Cust.UsrCtrl_AcceptChanges()

            For gvCustIndex = 0 To GVCustProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
            Next


            For gvCustIndex = 0 To GVCustProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim lbl_Propertyid As HtmlGenericControl = CType(GVCustProperties.Items(gvCustIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVCustProperties.Items(gvCustIndex).FindControl("lblname"), HtmlGenericControl)
                Dim PropID As String = CStr(lbl_Propertyid.InnerText.Replace(" ", ""))

                If (propertyvaluetxt.Value.Trim <> "") Then
                    If strCustPropSQL.Trim <> "" Then
                        strCustPropSQL = strCustPropSQL & " And "
                    End If
                    Dim CustProp As String = " mxCP.property" & PropID.Trim
                    strCustPropSQL &= CustProp & " like '" & propertyvaluetxt.Value & "%' "
                End If
            Next

            Dim strTemp As String = ""
            Dim cbo_PropertyGroup As DropDownList
            cbo_PropertyGroup = CType(Me.CustomerPropertyGRID.FindControl("cboPropertyGroup"), DropDownList)
            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                    strTemp = cbo_PropertyGroup.SelectedItem.Text
                End If
            End If
            strparam &= dbac.fn_concat("CustPropertyGroup", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), strTemp, 1)

            If strCustPropSQL.Trim <> "" Then
                strparam &= dbac.fn_concat("CustPropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), strCustPropSQL, 1)
            Else
                strparam &= dbac.fn_concat("CustPropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 1)
            End If
            If chkReportType.Checked = True Then

                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_CustId.Value, 1) '

                Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
                Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
                Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
                Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
                Dim txt_Propertyusrctrltxt As TextBox

                Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
                Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
                Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)

                txt_ItemCode.Text = hid_PartNumber.Value
                txt_ItemName.Text = hid_ItemName.Value

                GVItemProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
                cbo_PropertyGroup_PartNumber = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

                For gvPIndex = 0 To GVItemProperties.Items.Count - 1
                    Dim propertyvaluetxt As HiddenField = CType(GVItemProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                    txt_Propertyusrctrl = CType(GVItemProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                    txt_Propertyusrctrltxt = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                    txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
                    txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
                Next

                For gvPIndex = 0 To GVItemProperties.Items.Count - 1
                    Dim propertyvaluetxt As HiddenField = CType(GVItemProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                    Dim lbl_Propertyid As HtmlGenericControl = CType(GVItemProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                    Dim lbl_name As HtmlGenericControl = CType(GVItemProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

                    If (propertyvaluetxt.Value.Trim <> "") Then

                        If strPropSQL.Trim <> "" Then
                            strPropSQL = strPropSQL & " And "
                        End If
                        strPropSQL &= "  mIP.property" & lbl_Propertyid.InnerText.Trim & " = '" & propertyvaluetxt.Value & "' "
                    End If
                Next

                If Not cbo_PropertyGroup_PartNumber.SelectedItem Is Nothing Then
                    If cbo_PropertyGroup_PartNumber.SelectedItem.Text <> "Select" Then
                        strTemp_Item = cbo_PropertyGroup_PartNumber.SelectedItem.Text
                    End If
                End If

                strparam &= dbac.fn_concat("PropertyGroup", CType(EnumDbtype.DbTypeVarChar, String), strTemp_Item, 1)

                If strPropSQL.Trim <> "" Then
                    strparam &= dbac.fn_concat("PropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), strPropSQL, 1)
                Else
                    strparam &= dbac.fn_concat("PropertyValue", CType(DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, String), "", 1)
                End If

                strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemName.Text, 1)
                strparam &= dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ItemId.Value, 1)
                ' strparam &= dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_ItemName.Value, 1)


                strparam &= dbac.fn_concat("IsService", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddlService.SelectedValue, 1)

                strparam &= dbac.fn_concat("InvType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddlinvType.SelectedValue, 0)

                strSQL = "RP_50060_S_CancelEInvoiceRegisterDetail"

            Else
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_CustId.Value, 1)

                If ddlService.SelectedValue <> "0" Then
                    strparam &= dbac.fn_concat("IsService", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddlService.SelectedValue, 1)
                Else
                    strparam &= dbac.fn_concat("IsService", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If

                If ddlinvType.SelectedValue <> "0" Then
                    strparam &= dbac.fn_concat("InvType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddlinvType.SelectedValue, 0)
                Else
                    strparam &= dbac.fn_concat("InvType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
                End If

                strSQL = "RP_50061_S_CancelEInvoiceRegisterMaster"

            End If
            ds.Clear()

            dbac.fn_ReportDataSet(strSQL, strparam, ds, "SalesDelivery")

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    Session("EInvoiceCancel") = ds
                End If
            End If

        Catch ex As Exception
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            If chkReportType.Checked = True Then
                If Not Session("EInvoiceCancel") Is Nothing Then
                    gv_SDDetail.DataSource = Session("EInvoiceCancel")
                    gv_SDDetail.DataBind()

                End If
            Else
                If Not Session("EInvoiceCancel") Is Nothing Then
                    gv_SDMaster.DataSource = Session("EInvoiceCancel")
                    gv_SDMaster.DataBind()
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub
    Sub sb_Assignvalues_CustProperty()

        Dim gvCustIndex As Integer
        Dim GVCustProperties As DataList

        ''Shajudheen

        Dim txt_Cust As Usr_Ctrl_SearchListVer2 = CType(Me.CustomerPropertyGRID.FindControl("usrctrlCustName"), Usr_Ctrl_SearchListVer2)
        Dim txt_CustName As TextBox = CType(txt_Cust.FindControl("txtsearch"), TextBox)
        Dim hidCusName As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hid_usrctrlCustName"), HiddenField)
        Dim hid_CustId As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hidCustomerID"), HiddenField)
        txt_Cust.UsrCtrlText = hidCusName.Value
        txt_Cust.UsrCtrlValue = hid_CustId.Value
        txt_Cust.UsrCtrl_AcceptChanges()

        hidCustName.Value = txt_CustName.Text

        GVCustProperties = CType(Me.CustomerPropertyGRID.FindControl("GVProperties"), DataList)
        For gvCustIndex = 0 To GVCustProperties.Items.Count - 1
            Dim propertyvaluetxt As HtmlInputHidden = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvaluetxt"), HtmlInputHidden)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVCustProperties.Items(gvCustIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
            Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
            txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
            txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
        Next
        ''Shajudheen
    End Sub
    Sub sb_Assignvalues_ItemProperty()
        Dim gvPIndex As Integer
        Dim GVProperties As DataList
        GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
        Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
        Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
        Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
        Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
        Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
        txt_PartNumber.UsrCtrlText = hid_PartNumber.Value
        txt_PartNumber.UsrCtrl_AcceptChanges()
        txt_Item.UsrCtrlText = hid_ItemName.Value
        txt_Item.UsrCtrl_AcceptChanges()

        If hid_PartNumber.Value <> "" Then
            txt_ItemCode.Text = False
        End If

        For gvPIndex = 0 To GVProperties.Items.Count - 1
            Dim propertyvaluetxt As HtmlInputHidden = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HtmlInputHidden)
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
            Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
            txt_Propertyusrctrl.UsrCtrlText = propertyvaluetxt.Value
            txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
        Next
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            db_loaddropdown()
            cboBranch.SelectedValue = Session("BranchID")
            UpnlBranch.Update()
            Dim i As Integer
            txtDateFrom.Value = hidFinStartDate.Value
            txtDateTo.Value = hidDefaultEndDate.Value
            SetDefaultDate()

            Dim GVCustProperties As DataList
            GVCustProperties = CType(Me.CustomerPropertyGRID.FindControl("GVProperties"), DataList)
            GVCustProperties.DataSource = Nothing
            GVCustProperties.DataBind()

            Dim txt_Cust As Usr_Ctrl_SearchListVer2 = CType(Me.CustomerPropertyGRID.FindControl("usrctrlCustName"), Usr_Ctrl_SearchListVer2)
            Dim txt_CustName As TextBox = CType(txt_Cust.FindControl("txtsearch"), TextBox)
            Dim hidCusName As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hid_usrctrlCustName"), HiddenField)
            Dim hid_CustId As HiddenField = CType(Me.CustomerPropertyGRID.FindControl("hidCustomerID"), HiddenField)
            hidCusName.Value = ""
            hid_CustId.Value = ""
            txt_Cust.UsrCtrlText = hidCusName.Value
            txt_Cust.UsrCtrlValue = hid_CustId.Value
            txt_Cust.UsrCtrl_AcceptChanges()

            Dim cboCustPropertyGroup As DropDownList
            cboCustPropertyGroup = CType(Me.CustomerPropertyGRID.FindControl("cboPropertyGroup"), DropDownList)
            'cboCustPropertyGroup.SelectedValue = "-1"
            cboCustPropertyGroup.SelectedIndex = 0
            CustomerPropertyGRID.cboPropertyGroup_SelectedIndexChanged(sender, e)

               Dim GVProperties As DataList
            Dim gvPIndex As Integer
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim cbo_PropertyGroup As DropDownList

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            hid_PartNumber.Value = ""
            hid_ItemName.Value = ""
            hid_ItemId.Value = ""


            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()

            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)


            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HtmlInputHidden = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HtmlInputHidden)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrl.UsrCtrlText = ""
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
                propertyvaluetxt.Value = ""
            Next
            cbo_PropertyGroup.SelectedValue = "-1"
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)
            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""

            upnlcusproperty.Update()

            If chkReportType.Checked = True Then
                gv_SDDetail.DataSourceID = ""
                gv_SDDetail.DataSource = Nothing
                gv_SDDetail.DataBind()
                gv_SDDetail.FilterExpression = String.Empty
                gv_SDDetail.ExpandAll()
                gv_SDDetail.CollapseAll()
                gv_SDDetail.ClearSort()
                gv_SDDetail.PageIndex = 0
                gv_SDDetail.DetailRows.CollapseAllRows()
                gv_SDDetail.FilterEnabled = False
                For i = 0 To gv_SDDetail.Columns.Count - 1
                    gv_SDDetail.Columns(i).Visible = True
                    gv_SDDetail.Columns(i).VisibleIndex = i
                Next
            Else
                gv_SDMaster.DataSourceID = ""
                gv_SDMaster.DataSource = Nothing
                gv_SDMaster.DataBind()
                gv_SDMaster.FilterExpression = String.Empty
                gv_SDMaster.ExpandAll()
                gv_SDMaster.CollapseAll()
                gv_SDMaster.ClearSort()
                gv_SDMaster.PageIndex = 0
                gv_SDMaster.DetailRows.CollapseAllRows()
                gv_SDMaster.FilterEnabled = False
                For i = 0 To gv_SDMaster.Columns.Count - 1
                    gv_SDMaster.Columns(i).Visible = True
                    gv_SDMaster.Columns(i).VisibleIndex = i
                Next
            End If
            cboExport.SelectedValue = 2
            cboBillAgainst.SelectedValue = 0
            'ddlStatus.SelectedValue = 0
            ChkCust.Checked = False
            ChkItem.Checked = False
            chkReportType.Checked = False
            chkReportType.Enabled = True
            'ddlStatus.SelectedValue = -1
            uplFilter.Update()
            'udpVouFrom.Update()
            'udpVouTo.Update()
            grd_columnvisible()

            sb_Clear()
        Catch ex As Exception
        End Try
    End Sub
    Sub sb_Rights()
        Try
            If (dsRights.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsRights.Tables("ModulesUserRights").Rows(0)("Name")
                'Me.Title = dsRights.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsRights.Tables("ModulesUserRights1").Rows.Count = 0 And dsRights.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else
                    Dim HidRights As String
                    HidRights = dbac.fn_Get2DTString(dsRights.Tables("ModulesUserRights"), dsRights.Tables("ModulesUserRights1"), dsRights.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights
                    Dim arRights = strRights.Split("_")
                    If arRights(4) = "Y" Then
                    Else
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CancelledEinvoiceRegister
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub btn_Search_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_Search.Click
        Try

            Dim i As Integer

            If chkReportType.Checked = True Then
                sb_Load()
                sb_LoadReport()
                PnlSDDetail.Style.Add("width", hdnScreenwid.Value + "px")
                gv_SDDetail.FilterExpression = String.Empty
                gv_SDDetail.ExpandAll()
                gv_SDDetail.CollapseAll()
                gv_SDDetail.ClearSort()
                gv_SDDetail.DetailRows.CollapseAllRows()
                gv_SDDetail.FilterEnabled = False
                gv_SDDetail.PageIndex = 0
                For i = 0 To gv_SDDetail.Columns.Count - 1
                    gv_SDDetail.Columns(i).Visible = True
                    gv_SDDetail.Columns(i).VisibleIndex = i
                Next
            Else
                sb_Load()
                sb_LoadReport()
                pnlSDMaster.Style.Add("width", hdnScreenwid.Value + "px")
                gv_SDMaster.FilterExpression = String.Empty
                gv_SDMaster.ExpandAll()
                gv_SDMaster.CollapseAll()
                gv_SDMaster.ClearSort()
                gv_SDMaster.DetailRows.CollapseAllRows()
                gv_SDMaster.FilterEnabled = False
                gv_SDMaster.PageIndex = 0
                For i = 0 To gv_SDMaster.Columns.Count - 1
                    gv_SDMaster.Columns(i).Visible = True
                    gv_SDMaster.Columns(i).VisibleIndex = i
                Next
            End If
            cboExport.SelectedValue = 2
            grd_columnvisible()

            If chkReportType.Checked = True Then
                UpnlgrdDetail.Update()
            Else
                UpnlgrdMaster.Update()
            End If
            uplFilter.Update()
            'ddlAgainst_SelectedIndexChanged(sender, e)
        Catch ex As Exception


        End Try
    End Sub

    Protected Sub gv_SDMaster_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SDMaster.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If
    End Sub

    Protected Sub gv_SDMaster_CustomGroupDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SDMaster.CustomGroupDisplayText
        If e.Column.FieldName = "VDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub

    Protected Sub btn_export_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_export.Click
        Try
            If Not Session("EInvoiceCancel") Is Nothing Then
                'Dim strSubscriber As String = ""
                'Dim Strheading As String = ""
                'Dim strReportName As String = ""
                'Dim expDate As String = ""
                'Dim ds As New System.Data.DataSet

                If chkReportType.Checked = True Then
                    gvexp_SD.GridViewID = "gv_SDDetail"
                Else
                    gvexp_SD.GridViewID = "gv_SDMaster"
                End If

                'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)
                'ds = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

                'If ds.Tables(0).Rows().Count > 0 Then
                '    If ds.Tables(0).Rows(0)("ComanyName") <> "" Then
                '        strSubscriber &= ds.Tables(0).Rows(0)("ComanyName")
                '    End If
                '    If ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                '        Strheading = ds.Tables(0).Rows(0)("Address1") & "," & ds.Tables(0).Rows(0)("Address2")
                '    ElseIf ds.Tables(0).Rows(0)("Address1") = "" And ds.Tables(0).Rows(0)("Address2") <> "" Then
                '        Strheading = ds.Tables(0).Rows(0)("Address2")
                '    ElseIf ds.Tables(0).Rows(0)("Address1") <> "" And ds.Tables(0).Rows(0)("Address2") = "" Then
                '        Strheading = ds.Tables(0).Rows(0)("Address1")
                '    End If
                '    If ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                '        Strheading &= "\par " & ds.Tables(0).Rows(0)("City") & "-" & ds.Tables(0).Rows(0)("Pincode")
                '    ElseIf ds.Tables(0).Rows(0)("City") = "" And ds.Tables(0).Rows(0)("Pincode") <> "" Then
                '        Strheading &= "\par " & ds.Tables(0).Rows(0)("Pincode")
                '    ElseIf ds.Tables(0).Rows(0)("City") <> "" And ds.Tables(0).Rows(0)("Pincode") = "" Then
                '        Strheading &= "\par " & ds.Tables(0).Rows(0)("City")
                '    End If
                '    strReportName = "Cancelled EInvoice Register"

                '    If cboBranch.SelectedItem.Text <> "" Then
                '        expDate &= " Branch : " + cboBranch.SelectedItem.Text
                '    End If

                '    If ddlmonth.SelectedItem.Text <> "-1" Then
                '        expDate &= " Month : " + ddlmonth.SelectedItem.Text
                '    End If

                '    If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                '        expDate &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value
                '    ElseIf txtDateFrom.Value <> "" Then
                '        expDate &= " Date From : " + txtDateFrom.Value
                '    ElseIf txtDateTo.Value <> "" Then
                '        expDate &= " Date To : " + txtDateTo.Value
                '    End If

                '    If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                '        expDate &= " V.No From : " + txtVoucherFrom.Text + " and To : " + txtVoucherTo.Text
                '    ElseIf txtVoucherFrom.Text <> "" Then
                '        expDate &= " V.No From  : " + txtVoucherFrom.Text
                '    ElseIf txtVoucherTo.Text <> "" Then
                '        expDate &= " To : " + txtVoucherTo.Text
                '    End If

                '    If cboBillAgainst.SelectedItem.Text <> "" Then
                '        expDate &= " Against : " + cboBillAgainst.SelectedItem.Text
                '    End If

                '    expDate &= " Invoice Type : " + ddlinvType.SelectedItem.Text

                '    expDate &= " is Service : " + ddlService.SelectedItem.Text

                '    'If ddlStatus.SelectedItem.Text <> "" Then
                '    '    expDate &= " Inv.Status : " + ddlStatus.SelectedItem.Text
                '    'End If

                'End If

                'Dim ReportHeader As String

                'ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expDate & " \par\par}"


                'gvexp_SD.ReportHeader = ReportHeader
                gvexp_SD.FileName = "Cancelled EInvoice Register"

                If cboExport.SelectedValue = 1 Then
                    gvexp_SD.Landscape = True
                    gvexp_SD.PageHeader.Right = String.Format("{0} {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                    gvexp_SD.PageFooter.Right = "[Page # of Pages #]"
                    gvexp_SD.WritePdfToResponse()
                ElseIf cboExport.SelectedValue = 2 Then
                    'Dim opts As XlsExportOptions = New XlsExportOptions()
                    '' opts.Ignore256ColumnsLimit = True
                    'gvexp_SD.WriteXlsToResponse(opts)
                    gvexp_SD.Landscape = True
                    Dim options As New DevExpress.XtraPrinting.XlsxExportOptionsEx
                    options.ExportType = DevExpress.Export.ExportType.WYSIWYG
                    options.SuppressMaxColumnsWarning = True
                    options.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Text
                    gvexp_SD.WriteXlsxToResponse(options)

                End If
            Else
                Me.ClientScript.RegisterStartupScript(Me.GetType(), "Exprtmsg", "<script language='javascript'>fnexport();</script>")
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidCustCheck_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidCustCheck.ValueChanged
        grd_columnvisible()
    End Sub

    Protected Sub hidCustCheckChanged_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidCustCheckChanged.ValueChanged
        grd_columnvisible()
        Session("EInvoiceCancel") = Nothing
        gv_SDDetail.DataSource = Nothing
        gv_SDDetail.DataBind()
        gv_SDMaster.DataSource = Nothing
        gv_SDMaster.DataBind()
        sb_Clear()
    End Sub

    Protected Sub gv_SDDetail_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SDDetail.CustomColumnDisplayText
        If e.Column.Caption = "S.No" Then
            e.DisplayText = e.VisibleRowIndex.ToString + 1
        End If
    End Sub

    Protected Sub gv_SDDetail_CustomGroupDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gv_SDDetail.CustomGroupDisplayText
        If e.Column.FieldName = "VDate" Then
            e.DisplayText = Convert.ToDateTime(e.Value).ToString("dd-MMM-yyyy")
        End If
    End Sub
    Public Sub sb_Clear()
        If hidDetail.Value = 1 Then
            PanelDateFilter3.Style.Add("display", "table-cell")
            pnlSDMaster.Style.Add("display", "none")
            PnlSDDetail.Style.Add("display", "table-cell")
            UpnlgrdDetail.Update()
            upnlproperty.Update()
        Else
            PanelDateFilter3.Style.Add("display", "none")
            pnlSDMaster.Style.Add("display", "table-cell")
            PnlSDDetail.Style.Add("display", "none")
            UpnlgrdMaster.Update()

            Dim GVProperties As DataList
            Dim gvPIndex As Integer
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim cbo_PropertyGroup As DropDownList

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            hid_PartNumber.Value = ""
            hid_ItemName.Value = ""
            hid_ItemId.Value = ""


            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()

            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            cbo_PropertyGroup.SelectedValue = -1
            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""
            upnlproperty.Update()
        End If
    End Sub

    Protected Sub btn_export_Load(sender As Object, e As EventArgs) Handles btn_export.Load
        Try
            Dim dsPrincipalAddr As New DataSet
            Dim Address As String = ""
            Dim PrincipalAddress As String = ""
            Dim Strheading As String = ""
            Dim str As String = ""
            Dim strName As String = ""
            Dim strReportName As String = ""
            Dim strSubscriber As String = ""
            Dim strparam As String = ""
            strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 0)

            dsPrincipalAddr = dbac.fn_sp_DataSet("USP_S_10067_S_CompanyaddressExport", strparam)

            If dsPrincipalAddr.Tables(0).Rows().Count > 0 Then
                If dsPrincipalAddr.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsPrincipalAddr.Tables(0).Rows(0)("ComanyName")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1") & "," & dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address2")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("Address1") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsPrincipalAddr.Tables(0).Rows(0)("Address1")
                End If
                If dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City") & "-" & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") = "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("Pincode")
                ElseIf dsPrincipalAddr.Tables(0).Rows(0)("City") <> "" And dsPrincipalAddr.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsPrincipalAddr.Tables(0).Rows(0)("City")
                End If
            End If

            strReportName = "Cancelled EInvoice Register"
            Dim expVno As String
            expVno = ""

            If cboBranch.SelectedItem.Text <> "" Then
                expVno &= " Branch : " + cboBranch.SelectedItem.Text + ", "
            End If

            If ddlmonth.SelectedItem.Text <> "-1" Then
                expVno &= " Month : " + ddlmonth.SelectedItem.Text + ", "
            End If

            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                expVno &= " Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                expVno &= " Date To : " + txtDateTo.Value + ", "
            End If

            If txtVoucherFrom.Text <> "" And txtVoucherTo.Text <> "" Then
                expVno = " V.No From: " + txtVoucherFrom.Text + " and V.No To " + txtVoucherTo.Text + ", "
            ElseIf txtVoucherFrom.Text <> "" Then
                expVno &= " V.No From : " + txtVoucherFrom.Text + ", "
            ElseIf txtVoucherTo.Text <> "" Then
                expVno &= " V.No To : " + txtVoucherTo.Text + ", "
            End If

            If cboBillAgainst.SelectedItem.Text <> "" Then
                expVno &= " Against : " + cboBillAgainst.SelectedItem.Text
            End If

            expVno &= " Invoice Type : " + ddlinvType.SelectedItem.Text

            expVno &= " is Service : " + ddlService.SelectedItem.Text

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & expVno & " \par\par}"
            gvexp_SD.ReportHeader = ReportHeader
        Catch ex As Exception

        End Try
    End Sub
End Class
