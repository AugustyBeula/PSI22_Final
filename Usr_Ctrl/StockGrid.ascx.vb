Imports System.Xml
Imports System.Data

Partial Class Usr_Ctrl_StockGrid
    Inherits System.Web.UI.UserControl

    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            IdeaGrid_Load(sender, e)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub DisabledGridAdd()
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim btnGridAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)

            If cbotype.SelectedValue = 2 Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"
            Else
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"
            End If
            If cbotype.SelectedValue = 1 Then
                btnGridAdd.Style.Add("display", "none")
            Else
                btnGridAdd.Style.Add("display", "table-cell")
            End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    'Public Sub sb_ctrlEnable()
    '    Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
    '    Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
    '    Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
    '    gvbtnAdd.Visible = True
    '    gvbtnUpdate.Visible = False
    '    gvbtnClear.Visible = True
    '    Dim GVIdeaGrid As GridView
    '    GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
    '    Dim intIndex As Int16
    '    For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
    '        GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
    '        GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
    '    Next
    '    GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
    '    GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
    '    GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
    '    GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
    '    gvbtnAdd.CssClass = "btn"
    '    gvbtnUpdate.CssClass = "btn"
    '    gvbtnClear.CssClass = "btn"
    'End Sub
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
    Public Sub sb_ctrlEnable()
        Try
            Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            Dim gvbtnUpdate As Button = CType(SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
            gvbtnAdd.Visible = True
            gvbtnUpdate.Visible = False
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub EmptyGridload()
        Try
            Me.SECONDLEVEL.bolHeaderFlag = False
            Me.SECONDLEVEL.GridView_DataBind()
            Me.SECONDLEVEL.GridHeader()
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            GVIdeaGrid.FooterRow.Visible = False
            GVIdeaGrid.Rows(0).Visible = False
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Enum StockGridtype
        StockModification = 1
        ADHOCSTOCKIN = 2
        ADHOCSTOCKOUT = 3
    End Enum
    Protected Sub IdeaGrid_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntStockIndex As Int16
            'Stock System
            IntStockIndex = Session("StockIndex")
            Select Case IntStockIndex
                Case StockGridtype.StockModification
                    Session("tagNm") = "GD_StockModification"
                    Page.RegisterStartupScript("StockModification", "  <script language='JavaScript' src='../js/Grid_StockModification.js' type='text/javascript' ></script>")
                Case StockGridtype.ADHOCSTOCKIN
                    Session("tagNm") = "GD_AdhocStockIN"
                    Page.RegisterStartupScript("AdhocStockIN", "  <script language='JavaScript' src='../js/Grid_AdhocStockIN.js' type='text/javascript' ></script>")
                Case StockGridtype.ADHOCSTOCKOUT
                    Session("tagNm") = "GD_AdhocStockOUT"
                    Page.RegisterStartupScript("AdhocStockOUT", "  <script language='JavaScript' src='../js/Grid_AdhocStockOut.js' type='text/javascript' ></script>")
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
            'Dim GVIdeaGrid As GridView
            'GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'If (GVIdeaGrid.Rows.Count >= 1) Then
            '    Me.SECONDLEVEL.GridHeader()
            'End If

            'DBAC = New DBAccess.DBAccess()
            'Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")


            'Dim IntStockIndex As Int16
            'IntStockIndex = Session("StockIndex")
            'Select Case IntStockIndex
            'End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
 
Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
    Try
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        SECONDLEVEL.bolAfterGridLoadCancel = True
       


        Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim intStockIndex As Int16
            intStockIndex = Session("Stockindex")
            Select Case intStockIndex
                Case StockGridtype.StockModification
                    Dim grdstockmod As New Grid_StockModification
                    grdstockmod.GetParentObj(Me.Parent)
                    '     grdstockmod.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), lbl, Me.SECONDLEVEL)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessPI")
                        sb_FocusDDL("txt_PartNumber")
                    End If
                    sbSelectMaxUomScale("SessStkMod")

                Case StockGridtype.ADHOCSTOCKOUT
                    Dim GridAdhocStockOut As Grid_AdhocStockOut = New Grid_AdhocStockOut
                    GridAdhocStockOut.GetParentObj(Me.Parent)
                    Dim dtPay As New DataTable
                    Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
                    GridAdhocStockOut.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessAdhocStockOUT")
                        sb_FocusDDL("txt_PartNumber")
                        sb_CssDDLClear("txt_PartNumber")
                    End If
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If
                    sbSelectMaxUomScale("SessAdhocStockOUT")
                Case StockGridtype.ADHOCSTOCKIN
                    Dim GridAdhocStockIN As Grid_AdhocStockIN = New Grid_AdhocStockIN
                    GridAdhocStockIN.GetParentObj(Me.Parent)
                    Dim dtPay As New DataTable
                    Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
                    GridAdhocStockIN.sb_AferGridLoad(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessAdhocStockIN")
                        sb_FocusDDL("txt_PartNumber")
                        sb_CssDDLClear("txt_PartNumber")
                    End If
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If
                    sbSelectMaxUomScale("SessAdhocStockIN")
            End Select
 
           
    Catch ex As Exception
        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        lbex.Text = ex.Message
    End Try

End Sub
Sub AfterRowAdd(ByVal intRowIndex As Int16)
    Try
            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Select Case intStockIndex
                Case StockGridtype.StockModification
                    Dim grdstockmod As New Grid_StockModification
                    grdstockmod.GetParentObj(Me.Parent)
                    '    grdstockmod.CalculateTotals()
                    sb_FocusDDL("txt_PartNumber")
                    sbSelectMaxUomScale("SessStkMod")


                Case StockGridtype.ADHOCSTOCKOUT
                    Dim GridAdhocStockOut As Grid_AdhocStockOut = New Grid_AdhocStockOut
                    GridAdhocStockOut.GetParentObj(Me.Parent)
                    GridAdhocStockOut.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRowIndex)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    Dim cbotype As DropDownList = CType(Me.Parent.FindControl("cboType"), DropDownList)
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                    sbSelectMaxUomScale("SessAdhocStockOUT")
                Case StockGridtype.ADHOCSTOCKIN
                    Dim GridAdhocStockIN As Grid_AdhocStockIN = New Grid_AdhocStockIN
                    GridAdhocStockIN.GetParentObj(Me.Parent)
                    GridAdhocStockIN.sb_AferRowAdd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), intRowIndex)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    Dim cbotype As DropDownList = CType(Me.Parent.FindControl("cboType"), DropDownList)
                    Dim btnGridAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
                    If cbotype.SelectedValue = 2 Then
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"
                    Else
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"
                    End If
                    If cbotype.SelectedValue = 1 Then
                        btnGridAdd.Style.Add("display", "none")
                    Else
                        btnGridAdd.Style.Add("display", "table-cell")
                    End If
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                    sbSelectMaxUomScale("SessAdhocStockIN")
            End Select

       

    Catch ex As Exception
        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        lbex.Text = ex.Message
    End Try
End Sub

Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
    Try
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim lbl As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        Cancel = True
            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")

            Select Case intStockIndex
                Case StockGridtype.StockModification
                    Dim grdstockmod As New Grid_StockModification
                    grdstockmod.GetParentObj(Me.Parent)
                    '  grdstockmod.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)
                    'sb_CssDDL("txt_PartNumber")
                    'sb_FocusTxt("txt_ModifyTo")
                    'shannow sbSelectMaxUomScale("SessStkMod")
                Case StockGridtype.ADHOCSTOCKOUT
                    Dim GridAdhocStockOut As Grid_AdhocStockOut = New Grid_AdhocStockOut
                    GridAdhocStockOut.GetParentObj(Me.Parent)
                    GridAdhocStockOut.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    sb_CssDDL("txt_PartNumber")
                    sb_FocusTxt("txt_qty")
                Case StockGridtype.ADHOCSTOCKIN
                    Dim GridAdhocStockIN As Grid_AdhocStockIN = New Grid_AdhocStockIN
                    GridAdhocStockIN.GetParentObj(Me.Parent)
                    GridAdhocStockIN.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                    sb_CssDDL("txt_PartNumber")
                    sb_FocusTxt("txt_qty")
            End Select

    Catch ex As Exception
        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        lbex.Text = ex.Message
    End Try
End Sub
Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
    Try
        Cancel = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")
            Select Case intStockIndex
                Case StockGridtype.StockModification
                    Dim grdstockmod As New Grid_StockModification
                    grdstockmod.GetParentObj(Me.Parent)
                    sb_FocusDDL("txt_PartNumber")
                    sb_FocusTxt("txt_ModifyTo")
                Case StockGridtype.ADHOCSTOCKOUT
                    sb_CssDDL("txt_PartNumber")
                    sb_FocusTxt("txt_qty")
                Case StockGridtype.ADHOCSTOCKIN
                    sb_CssDDL("txt_PartNumber")
                    sb_FocusTxt("txt_Rate")
            End Select
  
    Catch ex As Exception
        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        lbex.Text = ex.Message
    End Try


End Sub

Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim intStockIndex As Int16
        intStockIndex = Session("StockIndex")
        Select Case intStockIndex
            Case StockGridtype.StockModification
                Dim grdstockmod As New Grid_StockModification
                grdstockmod.GetParentObj(Me.Parent)
                sb_FocusDDL("txt_PartNumber")
            Case StockGridtype.ADHOCSTOCKOUT
                sb_CssDDL("txt_PartNumber")
                sb_FocusTxt("txt_qty")
            Case StockGridtype.ADHOCSTOCKIN
                sb_CssDDL("txt_PartNumber")
                sb_FocusTxt("txt_Rate")
        End Select

End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")
            Select Case intStockIndex
                Case StockGridtype.ADHOCSTOCKOUT
                    sbSelectMaxUomScale("SessAdhocStockOUT")
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                Case StockGridtype.ADHOCSTOCKIN
                    sbSelectMaxUomScale("SessAdhocStockIN")
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                Case StockGridtype.StockModification
                    sbSelectMaxUomScale("SessStkMod")
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")
            Select Case intStockIndex
                Case StockGridtype.ADHOCSTOCKOUT
                    sbSelectMaxUomScale("SessAdhocStockOUT")
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                    sb_FocusTxt("txt_qty")
                Case StockGridtype.ADHOCSTOCKIN
                    sbSelectMaxUomScale("SessAdhocStockIN")
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                    sb_FocusTxt("txt_Rate")
                Case StockGridtype.StockModification
                    sb_FocusTxt("txt_ModifyTo")
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)

    Try
        Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)

            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")
            Select Case intStockIndex
                Case StockGridtype.ADHOCSTOCKOUT
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessAdhocStockOUT"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
                Case StockGridtype.ADHOCSTOCKIN
                    Dim dt As DataTable = CType(HttpContext.Current.Session("SessAdhocStockIN"), DataTable)
                    If dt.Rows(intRow)("AllowDeletion") = 0 Then
                        Cancel = True
                    Else
                        Cancel = False
                    End If
            End Select

    Catch ex As Exception
        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        lbex.Text = ex.Message
    End Try


End Sub
Sub AfterRowDelete(ByVal RowIndex As Short)
        Try
            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Select Case intStockIndex
                Case StockGridtype.StockModification
                    Dim grdstockmod As New Grid_StockModification
                    grdstockmod.GetParentObj(Me.Parent)
                    ' grdstockmod.CalculateTotals()
                    sbSelectMaxUomScale("SessStkMod")
                    sb_FocusDDL("txt_PartNumber")
                Case StockGridtype.ADHOCSTOCKOUT
                    sbSelectMaxUomScale("SessAdhocStockOUT")
                Case StockGridtype.ADHOCSTOCKIN
                    sbSelectMaxUomScale("SessAdhocStockIN")
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
    
End Sub
Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
    
End Sub
Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        try
        Cancel = True
            Dim intStockIndex As Int16
            intStockIndex = Session("StockIndex")
            Select Case intStockIndex
                Case StockGridtype.StockModification
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                Case StockGridtype.ADHOCSTOCKOUT
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                Case StockGridtype.ADHOCSTOCKIN
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
Public Sub gridFill()

    Try
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable = Nothing
            Dim intStockIndex As Int16
            intStockIndex = Session("Stockindex")
            Dim strDTName As String = ""
            Select Case intStockIndex
                Case StockGridtype.StockModification
                    strDTName = "SessStkMod"
                    dt = CType(Session("SessStkMod"), DataTable)
                    sbSelectMaxUomScale("SessStkMod")
                    ' sb_FocusDDL("txt_PartNumber")
                Case StockGridtype.ADHOCSTOCKOUT
                    dt = CType(Session("SessAdhocStockOUT"), DataTable)
                    strDTName = "SessAdhocStockOUT"
                    sbSelectMaxUomScale("SessAdhocStockOUT")

                Case StockGridtype.ADHOCSTOCKIN
                    dt = CType(Session("SessAdhocStockIN"), DataTable)
                    strDTName = "SessAdhocStockIN"
                    sbSelectMaxUomScale("SessAdhocStockIN")
                    sb_FocusDDL("txt_PartNumber")
            End Select

            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridViewDataBind(strDTName)
                GVIdeaGrid.DataBind()
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If
            Select Case intStockIndex
                Case StockGridtype.StockModification

                Case StockGridtype.ADHOCSTOCKOUT
                    sb_FocusDDL("txt_PartNumber")
                Case StockGridtype.ADHOCSTOCKIN
                    sb_FocusDDL("txt_PartNumber")
                Case StockGridtype.StockModification
                    Dim grdstockmod As New Grid_StockModification
                    grdstockmod.GetParentObj(Me.Parent)
                    'grdstockmod.CalculateTotals()
                    sb_FocusDDL("txt_PartNumber")
                    sbSelectMaxUomScale("SessStkMod")

            End Select

    Catch ex As Exception
        Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
        lbex.Text = ex.Message
    End Try
End Sub
 
 
    Sub sbSelectMaxUomScale(ByVal SessDtNm As String)
        Try

            Dim dtuom As New DataTable
            If (Not Session(SessDtNm) Is Nothing) Then
                dtuom = CType(Session(SessDtNm), DataTable)
                If (dtuom.Rows.Count > 0) Then
                    Dim aruom(dtuom.Rows.Count) As Int16
                    Dim lindex As Int16
                    For lindex = 0 To dtuom.Rows.Count - 1

                        If IsColumnExists(dtuom, "uomscale") Then
                            If (Not IsDBNull(dtuom.Rows(lindex)("uomscale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("uomscale")
                            Else
                                aruom(lindex) = 0
                            End If
                        Else
                            If (Not IsDBNull(dtuom.Rows(lindex)("scale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("scale")
                            Else
                                aruom(lindex) = 0
                            End If
                        End If
                    Next
                    Array.Sort(aruom)
                    Array.Reverse(aruom)
                    hidMaxUomScale.Value = aruom(0)
                Else
                    hidMaxUomScale.Value = "0"
                End If
            Else
                hidMaxUomScale.Value = "0"
                'End If
            End If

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
    Public Sub DisabledGrid()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        SECONDLEVEL.bolAfterGridLoadCancel = True
        Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
        Dim GVbtnClear As Button = CType(Me.SECONDLEVEL.FindControl("btnClear"), Button)
        Dim gridJobDetail As Grid_JobDetail = New Grid_JobDetail
        gridJobDetail.GetParentObj(Me.Parent)
        gridJobDetail.sb_disabledGrid(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVbtnAdd, GVbtnClear)
    End Sub

    Public Sub loaddropdown(ByVal GVIdeaGrid As GridView)
        Dim ds As New DataSet
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim strparam As String
        Dim IntAdhocIndex As Int16
        IntAdhocIndex = Session("AdhocIndex")
        Select Case IntAdhocIndex

        End Select
    End Sub
Function IsColumnExists(ByVal Dt As DataTable, ByVal ColumnName As String) As Boolean
    Try

        Dim strName As String
        strName = Dt.Columns(ColumnName).ColumnName
        Return True
    Catch ex As Exception
        Return False
    End Try

End Function
 
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
            Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
            scr.SetFocus(pn)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub sb_CssDDL(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            pn.CssClass = "txtbox_bold"
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub sb_CssDDLClear(ByVal StrctrlNm As String)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            pn.CssClass = "txtbox"
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub sb_FocusBtn(ByVal StrctrlNm As String)
        Try
            Dim btn_Ctrl As Button = CType(Me.SECONDLEVEL.FindControl(StrctrlNm), Button)
            Dim scrScriptManger As ScriptManager = Me.Parent.FindControl("scriptmanager1")
            scrScriptManger.SetFocus(btn_Ctrl)
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
End Class
