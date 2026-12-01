Imports System.Data
Imports System.Xml
Partial Class Usr_Ctrl_SalesGrid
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
    Public Sub sb_ctrlEnableCSS()
        Try
            Dim gvbtnAdd As Button = CType(SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            Dim gvbtnClear As Button = CType(SECONDLEVEL.FindControl("btnClear"), Button)
            gvbtnAdd.CssClass = "btnusrctrl"
            gvbtnClear.CssClass = "btnusrctrl"
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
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
    Enum SalesGridtype
        SALESORDER = 1
        PROFORMAINVOICE = 7
    End Enum
    Protected Sub IdeaGrid_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    Session("tagNm") = "GD_SalesOrder"
                    Page.RegisterStartupScript("Sales Order", "  <script language='JavaScript' src='../js/Grid_SalesOrder.js' type='text/javascript' ></script>")
                Case SalesGridtype.PROFORMAINVOICE
                    Session("tagNm") = "GD_Sales_ProformaInvoice"
                    Page.RegisterStartupScript("Sale Proforma Invoice", "  <script language='JavaScript' src='../js/Grid_SaleProformaInvoice.js' type='text/javascript' ></script>")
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
    Sub sb_GridVisible()
        Dim cbotype As DropDownList = CType(Parent.FindControl("cboType"), DropDownList)
        Dim pnlgrid As UpdatePanel = CType(Parent.FindControl("pnlgrid"), UpdatePanel)
        If cbotype.SelectedValue = "-1" Then
            SECONDLEVEL.Visible = False
            pnlgrid.Update()
        Else
            SECONDLEVEL.Visible = True
            pnlgrid.Update()
        End If
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            SECONDLEVEL.bolAfterGridLoadCancel = True

            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    Dim gridSalesorder As Grid_SalesOrder = New Grid_SalesOrder
                    gridSalesorder.GetParentObj(Me.Parent)
                    '                    gridSalesorder.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessSO")

                    End If
                    sbSelectMaxUomScale("SessSO")

                Case SalesGridtype.PROFORMAINVOICE
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    '       grdpro.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), lbl, Me.SECONDLEVEL)
                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
                        SECONDLEVEL.GridViewDataBind("SessPI")
                        sb_FocusDDL("txt_PartNumber")
                    End If
                    sbSelectMaxUomScale("SessPI")
            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    sbSelectMaxUomScale("SessSO")
                    sb_FocusDDL("txt_PartNumber")
                Case SalesGridtype.PROFORMAINVOICE
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                    sbSelectMaxUomScale("SessPI")
                    sb_FocusDDL("txt_PartNumber")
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
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")

            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    Dim gridsalesorder As Grid_SalesOrder = New Grid_SalesOrder
                    '                    gridsalesorder.sb_beforerowadd(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), Cancel)
                Case SalesGridtype.PROFORMAINVOICE
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    '        grdpro.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)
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
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    Dim gridsalesorder As Grid_SalesOrder = New Grid_SalesOrder
                    gridsalesorder.GetParentObj(Me.Parent)
                    '                    gridsalesorder.BeforeRowEdit(intRow, Cancel, Me.SECONDLEVEL.FindControl("lblerrmsg"), GVIdeaGrid)
                Case SalesGridtype.PROFORMAINVOICE
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    '       grdpro.sb_BeforeRowEdit(intRow, Cancel, GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))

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
        Dim IntSalesIndex As Int16
        IntSalesIndex = Session("SalesIndex")
        Select Case IntSalesIndex
            Case SalesGridtype.SALESORDER
                sb_CssDDL("txt_Currency")
                sb_FocusTxt("txt_NExchangeRate")
            Case SalesGridtype.PROFORMAINVOICE

        End Select

    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    sb_FocusDDL("txt_Currency")
                    sb_CssDDLClear("txt_Currency")
                Case SalesGridtype.PROFORMAINVOICE
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()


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

            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    sb_FocusDDL("txt_Currency")
                    sb_CssDDLClear("txt_Currency")
                    sb_FocusTxt("txt_NExchangeRate")
                Case SalesGridtype.PROFORMAINVOICE
                    sb_FocusTxt("txt_Qty")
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

            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    Dim dt As DataTable = CType(Session("SessSO"), DataTable)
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
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    sbSelectMaxUomScale("SessSO")
                    sb_FocusDDL("txt_Currency")
                Case SalesGridtype.PROFORMAINVOICE
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                    sbSelectMaxUomScale("SessPI")
                    sb_FocusDDL("txt_PartNumber")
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
        Try
            Cancel = True
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    sb_FocusDDL("txt_PartNumber")
                    sb_CssDDLClear("txt_PartNumber")
                Case SalesGridtype.PROFORMAINVOICE
                    sb_FocusDDL("txt_PartNumber")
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
            Dim IntSalesIndex As Int16
            IntSalesIndex = Session("SalesIndex")
            Dim strDTName As String = ""
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                    dt = CType(Session("SessSO"), DataTable)
                Case SalesGridtype.PROFORMAINVOICE
                    dt = CType(Session("SessPI"), DataTable)
                    strDTName = "SessPI"
                    sbSelectMaxUomScale("SessPI")


            End Select

            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridViewDataBind(strDTName)
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If
            Select Case IntSalesIndex
                Case SalesGridtype.SALESORDER
                Case SalesGridtype.PROFORMAINVOICE
                    sb_FocusDDL("txt_PartNumber")
                    Dim grdpro As New Grid_Proforma
                    grdpro.GetParentObj(Me.Parent)
                    grdpro.CalculateTotals()
                    sbSelectMaxUomScale("SessPI")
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
    Public Sub ExchangeRateDisable()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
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
        Dim IntSalesIndex As Int16
        IntSalesIndex = Session("SalesIndex")
        Select Case IntSalesIndex
            Case SalesGridtype.SALESORDER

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
