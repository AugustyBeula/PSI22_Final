Imports System.Xml
Imports System.Data
Partial Class Usr_Ctrl_IdeaGrid_Stock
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
        ADHOCSTOCKIN = 2
        ADHOCSTOCKOUT = 3
        STOCKINSTOCKPOINT = 4
        STOCKINBRANCH = 6
        STOCKOUTSTOCKPOINT = 5
        STOCKOUTBRANCH = 7
        JOBSERVICELABOUR = 11
        COMPLAINTS = 12
        STOCKMODIFICATION = 1
        PHYSICALSTOCK = 13
        CustItemRate = 14
        STOCKREQUEST = 15
        JOBCARDSTAGEPLAN = 16
    End Enum
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntStockIndex As Int16
            IntStockIndex = Session("StockIndex")
            Select Case IntStockIndex
                Case GridIndex.ADHOCSTOCKIN
                    Session("tagNm") = "GD_AdhocStockIN"
                    Dim grdAdhocSIN As New Grid_Ad_hocStockIN
                    intGenInterface = CType(grdAdhocSIN, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("AdhocStockIN", "  <script language='JavaScript' src='../js/Grid_AdhocStockIN.js?v=1.2' type='text/javascript' ></script>")
                Case GridIndex.ADHOCSTOCKOUT
                    Session("tagNm") = "GD_AdhocStockOUT"
                    Dim grdAdhocSOUT As New Grid_Ad_hocStockOUT
                    intGenInterface = CType(grdAdhocSOUT, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("AdhocStockOUT", "  <script language='JavaScript' src='../js/Grid_AdhocStockOut.js?v=1.2' type='text/javascript' ></script>")
                Case GridIndex.STOCKINSTOCKPOINT
                    Session("tagNm") = "GD_StockInSP"
                    Dim grdstkin As New Grid_StockIn
                    intGenInterface = CType(grdstkin, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("StockInward", "  <script language='JavaScript' src='../js/Grid_StockInward.js' type='text/javascript' ></script>")

                Case GridIndex.STOCKINBRANCH
                    Session("tagNm") = "GD_StockInBranch"
                    Dim grdstkinbranch As New Grid_StockInBranch
                    intGenInterface = CType(grdstkinbranch, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("StockInBranch", "  <script language='JavaScript' src='../js/Grid_StockInBranch.js' type='text/javascript' ></script>")
                Case GridIndex.STOCKOUTSTOCKPOINT
                    Session("tagNm") = "GD_StockOutSP"
                    Dim grdstkoutsp As New Grid_StockOutSP
                    intGenInterface = CType(grdstkoutsp, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("StockOutSP", "  <script language='JavaScript' src='../js/Grid_StockOSP.js?v=1.1' type='text/javascript' ></script>")
                Case GridIndex.STOCKOUTBRANCH
                    Session("tagNm") = "GD_StockOutB"
                    Dim grdstkoutb As New Grid_StockOutB
                    intGenInterface = CType(grdstkoutb, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("StockOutB", "  <script language='JavaScript' src='../js/Grid_StockOutB_OLD.js?v=1' type='text/javascript' ></script>")

                Case GridIndex.JOBSERVICELABOUR
                    Session("tagNm") = "GD_JC_Labour"
                    Dim grdlab As New Grid_JC_Labour
                    intGenInterface = CType(grdlab, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("JobCompletion_Labour", "  <script language='JavaScript' src='../js/Grid_JC_Labour.js' type='text/javascript' ></script>")

                Case GridIndex.COMPLAINTS
                    Session("tagNm") = "GD_Complaints"
                    Dim grdcomplaints As New Grid_Complaints
                    intGenInterface = CType(grdcomplaints, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("Complaints", "  <script language='JavaScript' src='../js/Grid_Complaints.js' type='text/javascript' ></script>")

                Case GridIndex.STOCKMODIFICATION
                    Session("tagNm") = "GD_StockModification"
                    Dim grdStockModification As New Grid_StockModification
                    intGenInterface = CType(grdStockModification, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("StockModification", "  <script language='JavaScript' src='../js/Grid_StockModification.js' type='text/javascript' ></script>")

                Case GridIndex.PHYSICALSTOCK  'Physical Stock
                    Session("tagNm") = "GD_Physicalstock"
                    Dim grdPhysicalStock As New Grid_physicalStock
                    intGenInterface = CType(grdPhysicalStock, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("Physicalstock", "  <script language='JavaScript' src='../js/Physicalstock_Final.js?v=1' type='text/javascript' ></script>")

                Case GridIndex.CustItemRate ' CustomItemRate
                    Session("tagNM") = "GD_CustomerRate"
                    Dim grdcr As New Grid_CustRate
                    intGenInterface = CType(grdcr, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("CustRate", "  <script language='JavaScript' src='../js/Grid_CustRate.js' type='text/javascript' ></script>")

                Case GridIndex.STOCKREQUEST 'Selvakumar -9-Mar-2011
                    Session("tagNM") = "GD_StockRequest"
                    Dim grdsr As New Grid_StockRequest
                    intGenInterface = CType(grdsr, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("StockRequest", "<script language='JavaScript' src='../js/Grid_StockRequest.js' type='text/javascript'></script>")

                Case GridIndex.JOBCARDSTAGEPLAN
                    Session("tagNm") = "GD_JobCardStagePlan"
                    Dim grdJCStatge As New Grid_JobCardStagePlan
                    intGenInterface = CType(grdJCStatge, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("JCStagePlan", "  <script language='JavaScript' src='../js/Grid_JobCardStagePlan.js?v=1' type='text/javascript' ></script>")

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

        'Try
        '    intGenInterface.GetParentObj(Me.Parent)
        '    Dim GVIdeaGrid As GridView
        '    GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        '    Dim dt As DataTable
        '    dt = CType(Session(intGenInterface.fnSessionNm()), DataTable)
        '    If (dt.Rows.Count = 0 Or dt Is Nothing) Then
        '        Me.SECONDLEVEL.bolHeaderFlag = False
        '        Me.SECONDLEVEL.GridView_DataBind()
        '        Me.SECONDLEVEL.GridHeader()
        '        GVIdeaGrid.FooterRow.Visible = False
        '        GVIdeaGrid.Rows(0).Visible = False
        '    Else
        '        GVIdeaGrid.DataSource = dt
        '        GVIdeaGrid.DataBind()
        '        If (GVIdeaGrid.Rows.Count >= 1) Then
        '            Me.SECONDLEVEL.GridHeader()
        '        End If
        '    End If
        '    intGenInterface.GridFill()
        'Catch ex As Exception
        '    Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        '    lbex.Text = ex.Message
        'End Try
        Try
            intGenInterface.GetParentObj(Me.Parent)
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim dt As DataTable



            dt = CType(Session(intGenInterface.fnSessionNm()), DataTable)
            Dim dr() As DataRow
            dr = dt.Select("ICURRENT_AMD='X'")
            If (dt.Rows.Count = 0 Or dt Is Nothing Or dr.Length = 1) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridViewDataBind(intGenInterface.fnSessionNm())
            End If
            intGenInterface.GridFill()


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub CustRateDisable()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim btnItem As Button = CType(GVIdeaGrid.HeaderRow.FindControl("btn_Item"), Button)
        btnItem.CssClass = "hiddencol"
        Dim intIndex As Int16
        sb_ctrlDisable()
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 3).CssClass = "hiddencol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 4).CssClass = "hiddencol"
    End Sub
    Public Sub sb_ctrlDisable()
        Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
        Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
        gvbtnAdd.CssClass = "hiddencol"
        gvbtnUpdate.CssClass = "hiddencol"
        gvbtnClear.CssClass = "hiddencol"

        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim intIndex As Int16
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "hiddencol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "hiddencol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "hiddencol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "hiddencol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "hiddencol"
    End Sub
    'Public Sub LoadTaxGrid()
    '    Try

    '        Dim intSaleIndex As Int16
    '        intSaleIndex = Session("SalesIndex")
    '        Select Case intSaleIndex

    '            Case 8
    '                Dim grdquot As New Grid_Quotation
    '                grdquot.GetParentObj(Me.Parent)
    '                grdquot.CalculateTotals()
    '        End Select
    '    Catch ex As Exception
    '        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub
End Class
