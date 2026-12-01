Imports System.Xml
Imports System.Data

Partial Class Usr_Ctrl_InvoiceGridVer1
    Inherits System.Web.UI.UserControl

    Dim DBAC As New DBAccess.DBAccess
    Dim ddPOItemSecondLevel As DropDownList
    Dim txtPartnumber As TextBox
    Dim ddPOItems As DropDownList
    Dim txtPOId As TextBox
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Public Sub test()
        Me.SECONDLEVEL.bolHeaderFlag = False
        Me.SECONDLEVEL.GridView_DataBind()
        Me.SECONDLEVEL.GridHeader()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        GVIdeaGrid.FooterRow.Visible = False
        GVIdeaGrid.Rows(0).Visible = False
    End Sub
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim IntPurchaseIndex As Int16

            'Purchase System

            'Sales System

            IntPurchaseIndex = Session("SalesIndex")
            Select Case IntPurchaseIndex

                Case 4
                    Session("tagNm") = "GD_SalesInvoiceVer1"
                    Session("TabIndex") = "15"
                    Session("sessionquery") = " tmS.branchid=" & Session("branchid")
                    Page.RegisterStartupScript("Sales Invoice", "  <script language='JavaScript' src='../js/Grid_SalesInvoiceVer1Ver1.js' type='text/javascript' ></script>")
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

    'Sub AfterRowDelete(ByVal RowIndex As Short)

    'End Sub

    Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            If (GVIdeaGrid.Rows.Count >= 1) Then
                Me.SECONDLEVEL.GridHeader()
            End If

            DBAC = New DBAccess.DBAccess()
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")







            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Dim txtUOMScale As HiddenField
            Select Case intSaleIndex

                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.sb_LoadItems(GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"), txtChangeIndex)
                    Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)

                    If ddagainst.SelectedValue <> "1" Then
                        sb_FocusTxt("txt_qty")
                    End If

                    Dim hidreateoverride As HiddenField = CType(Me.Parent.FindControl("hidreateoverride"), HiddenField)
                    If hidreateoverride.Value = "0" Then
                        sb_FocusTxt("txt_qty")
                    End If

            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Function fn_GetItems(ByVal strSQL As String, ByVal strParamNm As String, ByVal strParamVal As String) As DataTable
        Try
            Dim ds As DataSet = New DataSet()
            ds = DBAC.fn_sp_DataSet(strSQL, DBAC.fn_concat(strParamNm, DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strParamVal, 0))
            If Not ds Is Nothing Then
                Return ds.Tables(0)
            Else
                Return Nothing
            End If
        Catch ex As Exception
            Return Nothing
        End Try

    End Function
    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            SECONDLEVEL.bolAfterGridLoadCancel = True
            'Dim GridViewbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            'GridViewbtnAdd.Attributes.Add("onclick", "return fnGridValidate()")


            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")

            Dim intSalesIndex As Int16
            intSalesIndex = Session("SalesIndex")
            Select Case intSalesIndex

                Case 4 'Invoice
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.sb_AferGridLoad(GVIdeaGrid, Request.QueryString("id"), lbl, Me.SECONDLEVEL)

                    If (GVIdeaGrid.Rows.Count >= 1) Then
                        Me.SECONDLEVEL.GridHeader()
                    End If
                    sbSelectMaxUomScale("SessSI")
                    'Dim intIndex As Int16
                    'For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                    '    GVIdeaGrid.Rows(intIndex).Cells(0).BackColor = Drawing.Color.DarkRed
                    '    GVIdeaGrid.Rows(intIndex).Cells(1).BackColor = Drawing.Color.DarkRed
                    '    GVIdeaGrid.Rows(intIndex).Cells(2).BackColor = Drawing.Color.DarkRed
                    '    GVIdeaGrid.Rows(intIndex).Cells(3).BackColor = Drawing.Color.DarkRed
                    'Next

            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try

    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim lbl As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow



            Dim intSalesIndex As Int16
            intSalesIndex = Session("SalesIndex")
            Select Case intSalesIndex

                Case 4 'Sales Invoice
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.LoadTaxGrid()
                    gridSalesInvoice.HideCol(GVIdeaGrid)
                    sbSelectMaxUomScale("SessSI")
                    Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
                    If ddagainst.SelectedValue = "1" Then
                        sb_FocusDDL("DDL_PN")
                    Else
                        sb_FocusDDL("DDL_NO")
                    End If
                    sb_CssDDLClear("DDL_PN")

                    sb_CssTxtClear("txt_Rate")
                    sb_CssTxtClear("txt_Qty")
                    sb_CssTxtClear("txt_IDisPer")
                    sb_CssTxtClear("txt_CDisPer")
                    sb_CssTxtClear("txt_SaleRate")
                    sb_CssTxtClear("txt_FixedRate")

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





            Dim intSalesIndex As Int16
            intSalesIndex = Session("SalesIndex")
            Select Case intSalesIndex

                Case 4 'Sales Invoice
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.BeforeRowAdd(intRow, Cancel, GVIdeaGrid, lbl)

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



            Dim intSalesIndex As Int16
            intSalesIndex = Session("salesindex")
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Dim txtUOMScale As HiddenField
            Select Case intSaleIndex

                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.sb_BeforeRowEdit(intRow, Cancel, GVIdeaGrid, Me.SECONDLEVEL.FindControl("lblerrmsg"))
                    sb_FocusTxt("txt_Qty")
                    sb_CssDDL("DDL_PN")

                    Dim qtyover As HiddenField = CType(Me.Parent.FindControl("hidqtyoverride"), HiddenField)
                    If qtyover.Value = "0" Then
                        sb_CssTxt("txt_Rate")
                        sb_CssTxt("txt_Qty")
                        sb_CssTxt("txt_IDisPer")
                        sb_CssTxt("txt_CDisPer")
                        sb_CssTxt("txt_SaleRate")
                        sb_CssTxt("txt_FixedRate")
                    End If
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Try


            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow


            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")

            Select Case intSaleIndex
                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.LoadTaxGrid()
                    gridSalesInvoice.HideCol(GVIdeaGrid)
                    Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
                    If ddagainst.SelectedValue = "1" Then
                        sb_FocusDDL("DDL_PN")
                    Else
                        sb_FocusDDL("DDL_NO")
                    End If
                    sb_CssDDLClear("DDL_PN")
                    sb_CssTxtClear("txt_Rate")
                    sb_CssTxtClear("txt_Qty")
                    sb_CssTxtClear("txt_IDisPer")
                    sb_CssTxtClear("txt_CDisPer")
                    sb_CssTxtClear("txt_SaleRate")
                    sb_CssTxtClear("txt_FixedRate")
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


            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")

            Select Case intSaleIndex
                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.HideCol(GVIdeaGrid)

            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)

        Try
            Cancel = True


            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")

            Select Case intSaleIndex

                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.BeforeRowDelete(intRow, Cancel)

            End Select


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        Try
            LoadTaxGrid()

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")

            Select Case intSaleIndex

                Case 4 ' Sales Invoice
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.LoadTaxGrid()
                    gridSalesInvoice.HideCol(GVIdeaGrid)
                    sbSelectMaxUomScale("SessSI")
                    Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
                    If ddagainst.SelectedValue = "1" Then
                        sb_FocusDDL("DDL_PN")
                    Else
                        sb_FocusDDL("DDL_NO")
                    End If

            End Select

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        Try

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
        Try

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)

        Try

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim intSaleIndex As Int16
            intSaleIndex = Session("SalesIndex")
            Select Case intSaleIndex
                Case 4
                    Dim gridSalesInvoice As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    gridSalesInvoice.GetParentObj(Me.Parent)
                    gridSalesInvoice.HideCol(GVIdeaGrid)
            End Select
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
        Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
        If ddagainst.SelectedValue = "1" Then
            sb_FocusDDL("DDL_PN")
        Else
            sb_FocusDDL("DDL_NO")
        End If

        sb_CssDDLClear("DDL_PN")


        sb_CssTxtClear("txt_Rate")
        sb_CssTxtClear("txt_Qty")
        sb_CssTxtClear("txt_IDisPer")
        sb_CssTxtClear("txt_CDisPer")
        sb_CssTxtClear("txt_SaleRate")
        sb_CssTxtClear("txt_FixedRate")
        LoadServiceTaxPercent()

        Dim sp As DropDownList = CType(Me.Parent.FindControl("cbobillagainst"), DropDownList)
        Dim obj As Object, FLEVEL As Object
        FLEVEL = Me.Parent.FindControl("THIRDLEVEL")
        obj = FLEVEL.FindControl("SECONDLEVEL")
        Dim btnadd As Button = CType(obj.FindControl("GridView_btnAdd"), Button)
       

        If sp.SelectedValue = "4" Then
            btnadd.Visible = False
        End If

       


    End Sub
    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable


            Dim intSalesIndex As Int16
            intSalesIndex = Session("Salesindex")
            Select Case intSalesIndex

                Case 4
                    dt = CType(Session("SessSI"), DataTable)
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
                    Dim inv As New Grid_SalesInvoiceVer1
                    inv.GetParentObj(Me.Parent)
                    inv.FillLaborCharge()
                    inv.HideCol(GVIdeaGrid)
                    inv.LoadTaxGrid()

                    Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
                    
                    sb_CssDDLClear("DDL_PN")

                    sb_CssTxtClear("txt_Rate")
                    sb_CssTxtClear("txt_Qty")
                    sb_CssTxtClear("txt_IDisPer")
                    sb_CssTxtClear("txt_CDisPer")
                    sb_CssTxtClear("txt_SaleRate")
                    sb_CssTxtClear("txt_FixedRate")
                    If ddagainst.SelectedValue = "1" Then
                        sb_FocusDDL("DDL_PN")
                    Else
                        sb_FocusDDL("DDL_NO")
                    End If

            End Select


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

                Case 4
                    Dim salesinv As Grid_SalesInvoiceVer1 = New Grid_SalesInvoiceVer1
                    salesinv.GetParentObj(Me.Parent)
                    salesinv.LoadTaxGrid()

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
                'Dim dv = dtuom.DefaultView
                'dv.Sort = "UomScale desc"
                'If (Not IsDBNull(dv(0)("UomScale"))) Then
                '    hidMaxUomScale.Value = dv(0)("UomScale")

            Else
                hidMaxUomScale.Value = "0"
                'End If
            End If

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try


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
    Public Sub sb_LoadInvoiceDet(ByVal saleid As Integer)
        Try
            Dim strparam As String = ""
            Dim ds As New DataSet
            Dim dt As New DataTable
            Dim dtother As New DataTable
            Dim dttax As New DataTable

            strparam = DBAC.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, saleid, 0)
            ds = DBAC.fn_sp_DataSet("sp_00479_S_SaleItemsDet", strparam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    dt = ds.Tables(0)
                    Session("SessSalesRet") = dt
                    dt = CType(Session("SessSalesRet"), System.Data.DataTable)
                    Session("SessSalesRet") = dt
                    ' gridFill()
                    Me.SECONDLEVEL.GridViewDataBind("SessSalesRet")

                    dtother = ds.Tables(1)
                    dttax = ds.Tables(2)
                    Session("DT_OthCharge") = dtother
                    Session("SalReturnTax") = dttax

                    'If dtother.Rows.Count > 0 Then
                    '    grdOthercharge.DataSource = dtother
                    '    grdOthercharge.DataBind()
                    'End If
                    'If dttax.Rows.Count > 0 Then
                    '    gvTax.DataSource = dttax
                    '    gvTax.DataBind()
                    'End If
                End If
            End If


        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        Dim scr As ScriptManager = Me.Parent.FindControl("scriptmanager1")
        scr.SetFocus(pn)
    End Sub
    Sub sb_CssDDL(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim txt_SearchCtrl As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        txt_SearchCtrl.CssClass = "txtbox_bold"
    End Sub
    Sub sb_CssDDLClear(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim txt_SearchCtrl As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        txt_SearchCtrl.CssClass = "txtbox"
    End Sub
    Sub sb_CssTxt(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        usrSL.CssClass = "txtbox_bold"
    End Sub
    Sub sb_CssTxtClear(ByVal StrctrlNm As String)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        usrSL.CssClass = "txtbox"
    End Sub

    Public Sub LoadServiceTaxPercent()

        Try

            Dim sp As HiddenField = CType(Me.Parent.FindControl("hidservicetaxpercent"), HiddenField)
            Dim obj As Object, FLEVEL As Object
            FLEVEL = Me.Parent.FindControl("FOURTHLEVEL")
            obj = FLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid2 As GridView
            GVIdeaGrid2 = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            If Not GVIdeaGrid2.HeaderRow Is Nothing Then
                Dim headerRow2 As GridViewRow = GVIdeaGrid2.HeaderRow
                Dim lblsp As Label = headerRow2.Cells(4).Controls(0)
                lblsp.Text = "Service Tax @ " & sp.Value & "%"
            End If

        Catch ex As Exception

        End Try


    End Sub
End Class
