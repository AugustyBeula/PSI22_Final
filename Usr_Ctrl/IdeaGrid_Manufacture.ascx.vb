Imports System.Xml
Imports System.Data
Partial Class Usr_Ctrl_IdeaGrid_Manufacture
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
        'MasterFormulation stage details display add button during reset 24-feb-15 umai  
        gvbtnAdd.Style.Add("display", "table-cell")
        gvbtnClear.Style.Add("display", "table-cell")
        gvbtnAdd.Visible = True
        gvbtnUpdate.Visible = False
        'gvbtnClear.Visible = True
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
        WorkOrder = 2
        MFGPRODUCTIONISSUES = 4
        MFGPRODUCTIONRETURN = 5
        MFGPRODUCTIONENTRY = 6
        ProductDesign = 7
        WOPOPUP = 14
        ProductionExpenses = 15
        MFGJobCompletion = 16
    End Enum

    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntManufacturIndex As Int16
            'Sales System

            IntManufacturIndex = Session("ManufacturIndex")

            Dim dt As DataTable
            dt = HttpContext.Current.Session("SessProdDesStage")

            Select Case IntManufacturIndex

                Case GridIndex.WorkOrder
                    Session("tagNm") = "GD_WorkOrder"
                    Dim grdWO As New Grid_WorkOrder
                    intGenInterface = CType(grdWO, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("KeyWorkOrderJs", "  <script language='JavaScript' src='../js/Grid_WorkOrder.js?v=1' type='text/javascript' ></script>")

                Case GridIndex.MFGPRODUCTIONISSUES
                    Session("tagNm") = "GD_ProductionIssue"
                    Dim grdPrductionIssue As New Grid_ProductionIssues
                    intGenInterface = CType(grdPrductionIssue, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("ProductionIssue", "  <script language='JavaScript' src='../js/Grid_ProductionIssue.js?v=3.3' type='text/javascript' ></script>")

                Case GridIndex.MFGPRODUCTIONRETURN
                    Session("tagNm") = "GD_ProductionReturn"
                    Dim grdPrductionReturn As New Grid_ProductionReturn
                    intGenInterface = CType(grdPrductionReturn, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("ProductionReturn", "  <script language='JavaScript' src='../js/Grid_ProductionReturn.js' type='text/javascript' ></script>")

                Case GridIndex.MFGPRODUCTIONENTRY
                    Session("tagNm") = "GD_ProductionEntry"
                    Dim grdProductionEntry As New Grid_ProductionEntry
                    intGenInterface = CType(grdProductionEntry, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("ProductionEntry", "<script language='JavaScript' src='../js/Grid_ProductionEntry.js?v=1' type='text/javascript' ></script>")

                Case GridIndex.WOPOPUP
                    Session("tagNm") = "GD_WorkOrderPopup"
                    Dim grdWOSPoPuP As New Grid_WorkOrderPoPuP
                    intGenInterface = CType(grdWOSPoPuP, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("WOSPoPuP", "  <script language='JavaScript' src='../js/WorkOrderPOPuP.js' type='text/javascript' ></script>")

                Case GridIndex.ProductDesign
                    Session("tagNm") = "GD_ProductDesignStages"
                    Dim grdProdDesStage As New Grid_ProductDesignStage
                    intGenInterface = CType(grdProdDesStage, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("ProductDesign", "  <script language='JavaScript' src='../js/Grid_ProductDesign.js?v=1.2' type='text/javascript' ></script>")

                Case GridIndex.ProductionExpenses
                    Session("tagNm") = "GD_ProductionExpenses"
                    Dim GridProductionExpenses As New Grid_ProductionExpenses
                    intGenInterface = CType(GridProductionExpenses, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("ProductionExpenses", "  <script language='JavaScript' src='../js/Grid_ProductionExpenses.js?v=1' type='text/javascript' ></script>")
                Case GridIndex.MFGJobCompletion
                    Session("tagNm") = "GD_JCConsumableCost"
                    Dim GridMfgJobCompletion As New Grid_MfgJobCompletion
                    intGenInterface = CType(GridMfgJobCompletion, ITIdeaGRIDEvents)
                    Page.RegisterStartupScript("JCConsumableCost", "  <script language='JavaScript' src='../js/Grid_MfgJobCompletion.js' type='text/javascript' ></script>")
            End Select

            ' ''HttpContext.Current.Session("SeessTemp") = dt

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
            'Dim GVIdeaGrid As GridView
            'GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'SECONDLEVEL.bolAfterGridLoadCancel = True

            'Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            'Dim IntSalesIndex As Int16
            'IntSalesIndex = Session("SalesIndex")
            'Select Case IntSalesIndex
            '    Case GridIndex.SALESDELIVERY
            '        Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboAgainst"), DropDownList)
            '        Dim hid_Cid As HtmlInputHidden = CType(Me.Parent.FindControl("hidcid"), HtmlInputHidden)
            '        Dim gridSalesDelivery As SalesDelivery = New SalesDelivery
            '        gridSalesDelivery.GetParentObj(Me.Parent)
            '        gridSalesDelivery.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex, hid_Cid, cboAgainst)
            'End Select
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

End Class
