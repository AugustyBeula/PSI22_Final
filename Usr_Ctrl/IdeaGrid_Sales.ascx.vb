Imports System.Xml
Imports System.Data

Partial Class Usr_Ctrl_IdeaGrid_Sales
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim ddPOItemSecondLevel As DropDownList
    Dim txtPartnumber As TextBox
    Dim ddPOItems As DropDownList
    Dim txtPOId As TextBox
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim intGenInterface As ITIdeaGRIDEvents

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
   
    Public Sub sb_ctrlEnable()
        Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
        gvbtnAdd.Visible = True
        gvbtnUpdate.Visible = False
        gvbtnClear.Visible = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim intIndex As Int16
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        gvbtnAdd.CssClass = "btn"
        gvbtnUpdate.CssClass = "btn"
        gvbtnClear.CssClass = "btn"
    End Sub
    Enum GridIndex
        SALESORDER = 1
        Quotation = 8
        PROFORMAINVOICE = 7
        RECEIPTS = 9
        SALESDELIVERY = 2
        DCSALESRETUNR = 3
        SALESRETURN = 5
        DESITEAMMER = 10
        DESLEDGERMERGE = 11
        DESTICUSTOMER = 12
        JOBCARDITEMGRID = 13
        PROFORMAINVOICEOLD = 15
    End Enum
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntSalesIndex As Int16
            'Sales System

            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case GridIndex.Quotation
                    Session("tagNm") = "GD_Quotation"
                    Dim grdquot As New Grid_Quotation
                    intGenInterface = CType(grdquot, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("Quotation", "  <script language='JavaScript' src='../js/Grid_Quotation.js?v=1.6' type='text/javascript' ></script>")
                Case GridIndex.PROFORMAINVOICE
                    Session("tagNm") = "GD_Sales_ProformaInvoice"
                    Dim grdprof As New Grid_Proforma
                    intGenInterface = CType(grdprof, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("Sale Proforma Invoice", "  <script language='JavaScript' src='../js/Grid_SaleProformaInvoice.js?v=1' type='text/javascript' ></script>")
                Case GridIndex.RECEIPTS
                    Session("tagNm") = "GD_Receipts"
                    Dim grdrep As New Grid_Receipts
                    intGenInterface = CType(grdrep, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("Receipts", "  <script language='JavaScript' src='../js/Grid_Receipts.js?v=1.3' type='text/javascript' ></script>")

                Case GridIndex.SALESDELIVERY
                    Session("tagNm") = "GD_DCSales"
                    Dim grdsaldel As New SalesDelivery
                    intGenInterface = CType(grdsaldel, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("DC Sales", "  <script language='JavaScript' src='../js/Grid_DCSales.js?v=2.5' type='text/javascript' ></script>")


                Case GridIndex.DCSALESRETUNR
                    Session("tagNm") = "GD_DCSalesReturn"
                    Dim grdDCSalesReturn As New Grid_Deliveryreturn
                    intGenInterface = CType(grdDCSalesReturn, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("DC Sales Return", "  <script language='JavaScript' src='../js/Grid_DCSalesReturn.js?v=1.4' type='text/javascript' ></script>")

                Case GridIndex.SALESORDER
                    Session("tagNm") = "GD_SalesOrder"
                    Dim grdSalOrder As New Grid_SalesOrder
                    intGenInterface = CType(grdSalOrder, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("Sales Order", "  <script language='JavaScript' src='../js/Grid_SalesOrder.js?v=3.1' type='text/javascript' ></script>")

                Case GridIndex.SALESRETURN
                    Session("tagNm") = "GD_SalesReturn"
                    Dim grdSalRet As New Grid_SalesReturn
                    intGenInterface = CType(grdSalRet, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("Sales Return", "  <script language='JavaScript' src='../js/Grid_SalesReturn.js?v=1.2' type='text/javascript' ></script>")

                Case GridIndex.DESITEAMMER
                    Session("tagNm") = "GD_DESITEMMerg"
                    Dim grdDestItemMerging As New Grid_DesItemMerging
                    intGenInterface = CType(grdDestItemMerging, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("DestItemMerging", "  <script language='JavaScript' src='../js/DesItemMerging.js' type='text/javascript' ></script>")

                Case GridIndex.DESLEDGERMERGE
                    Session("tagNm") = "GD_DESLedgerMerge"
                    Dim grdDestLedgerMerging As New Grid_DesLedgerMerging
                    intGenInterface = CType(grdDestLedgerMerging, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("DestLedgerMerging", "  <script language='JavaScript' src='../js/DesLedgerMerging.js?v=1.3' type='text/javascript' ></script>")

                Case GridIndex.DESTICUSTOMER
                    Session("tagNm") = "GD_DestinationCustomer"
                    Dim grdDestCustMerge As New Grid_DestinationCustomer
                    intGenInterface = CType(grdDestCustMerge, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("DestCustomerMerging", "  <script language='JavaScript' src='../js/Grid_DestinationCustomer.js' type='text/javascript' ></script>")

                Case GridIndex.PROFORMAINVOICEOLD
                    'Session("tagNm") = "GD_Sales_ProformaInvoice"
                    Session("tagNm") = "GD_Sales_ProformaInvoice_Old"
                    Dim grdprof As New Grid_Proforma_Old
                    intGenInterface = CType(grdprof, ITIdeaGRIDEvents)
                    'Page.RegisterStartupScript("Sale Proforma Invoice", "  <script language='JavaScript' src='../js/Grid_SaleProformaInvoice.js' type='text/javascript' ></script>")
                    Page.RegisterStartupScript("Sale Proforma Invoice", "  <script language='JavaScript' src='../js/Grid_SaleProformaInvoice_Old.js?v=1.3' type='text/javascript' ></script>")

                Case GridIndex.JOBCARDITEMGRID
                    Session("tagNm") = "GD_JobCard_ItemsGrid"
                    Dim grdJobCardItemGrid As New Grid_JobCardItemGrid
                    intGenInterface = CType(grdJobCardItemGrid, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("JobCardItemGrid", "  <script language='JavaScript' src='../js/Grid_JobCardItemGrid.js?v=2.2' type='text/javascript' ></script>")
            End Select



            SECONDLEVEL.bolAfterGridLoadCancel = True

            AddHandler SECONDLEVEL.AfterGridStaticRowLoad, AddressOf Me.AfterGridLoad

            AddHandler SECONDLEVEL.AfterRowAdd, AddressOf Me.AfterRowAdd
            AddHandler SECONDLEVEL.BeforeRowAdd, AddressOf Me.BeforeRowAdd

            AddHandler SECONDLEVEL.AfterRowUpdate, AddressOf Me.AfterRowUpdate

            AddHandler SECONDLEVEL.BeforeRowUpdate, AddressOf Me.BeforeRowUpdate


            AddHandler SECONDLEVEL.BeforeRowEdit, AddressOf Me.BeforeRowEdit
            AddHandler SECONDLEVEL.AfterRowEdit, AddressOf Me.AfterRowEdit

            AddHandler SECONDLEVEL.BeforeRowDelete, AddressOf Me.BeforeRowDelete
            AddHandler SECONDLEVEL.BeforeColumnUpdate, AddressOf Me.BeforeColumnUpdate
            AddHandler SECONDLEVEL.AfterColumnUpdate, AddressOf Me.AfterColumnUpdate
            AddHandler SECONDLEVEL.ControlClear, AddressOf Me.ControlClear
            AddHandler SECONDLEVEL.BeforeColumnEdit, AddressOf Me.BeforeColumnEdit
            AddHandler SECONDLEVEL.AfterRowDelete, AddressOf Me.AfterRowDelete
        Catch ex As Exception

            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            SECONDLEVEL.bolAfterGridLoadCancel = True

            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case GridIndex.SALESDELIVERY
                    Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
                    Dim hid_Cid As HtmlInputHidden = CType(Me.Parent.FindControl("hidcid"), HtmlInputHidden)
                    Dim gridSalesDelivery As SalesDelivery = New SalesDelivery
                    gridSalesDelivery.GetParentObj(Me.Parent)
                    gridSalesDelivery.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex, hid_Cid, cboAgainst)
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            SECONDLEVEL.bolAfterGridLoadCancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.AfterGridLoad(bolAfterGridLoadCancel)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.AfterRowAdd(intRowIndex)
          
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.BeforeRowAdd(intRow, Cancel)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.BeforeRowEdit(intRow, Cancel)

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.BeforeRowUpdate(intRow, Cancel)
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterRowUpdate(intRow)

    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterRowEdit(intRow)
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            intGenInterface.GetParentObj(Me.Parent)
            intGenInterface.BeforeRowDelete(intRow, Cancel)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterRowDelete(RowIndex)
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.BeforeColumnEdit(intRow, intCol, Value)
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.BeforeColumnUpdate(intRow, intCol, Value)
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.AfterColumnUpdate(intRow, intCol, Value)
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.ControlClear(Cancel)
    End Sub
    Public Sub gridFill()

        Try
            intGenInterface.GetParentObj(Me.Parent)
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim dt As DataTable
            dt = CType(Session(intGenInterface.fnSessionNm()), DataTable)
            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                GVIdeaGrid.DataSource = dt
                GVIdeaGrid.DataBind()
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If
            intGenInterface.GridFill()
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub LoadTaxGrid()
        Try

            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Select Case intSaleIndex

                Case 8
                    Dim grdquot As New Grid_Quotation
                    grdquot.GetParentObj(Me.Parent)
                    grdquot.CalculateTotals()
                Case 5
                    Dim grdsalRet As New Grid_SalesReturn
                    grdsalRet.GetParentObj(Me.Parent)
                    grdsalRet.CalculateTotals()
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    ' Public Sub sb_LoadInvoiceDet(ByVal saleid As Integer)
    'Try
    '    Dim strparam As String = ""
    '    Dim ds As New DataSet
    '    Dim dt As New DataTable
    '    Dim dtother As New DataTable
    '    Dim dttax As New DataTable

    '    strparam = DBAC.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, saleid, 0)
    '    ds = DBAC.fn_sp_DataSet("sp_00479_S_SaleItemsDet", strparam)

    '    If Not ds Is Nothing Then
    '        If (ds.Tables(0).Rows.Count > 0) Then
    '            dt = ds.Tables(0)
    '            Session("SessSalesRet") = dt
    '            dt = CType(Session("SessSalesRet"), System.Data.DataTable)
    '            Session("SessSalesRet") = dt
    '            ' gridFill()
    '            Me.SECONDLEVEL.GridViewDataBind("SessSalesRet")

    '            dtother = ds.Tables(1)
    '            dttax = ds.Tables(2)
    '            Session("DT_OthCharge") = dtother
    '            Session("SalReturnTax") = dttax
    '        End If
    '    End If


    'Catch ex As Exception
    '    Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '    lbex.Text = ex.Message
    'End Try
    ' End Sub
    Public Sub HideCol()
        intGenInterface.GetParentObj(Me.Parent)
        intGenInterface.HideCol()
    End Sub
End Class
