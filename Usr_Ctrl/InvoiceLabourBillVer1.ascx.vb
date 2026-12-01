Imports System.Data
Partial Class InvoiceLabourBillVer1
    Inherits System.Web.UI.UserControl
    Dim DBAC As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GRID1_Load(sender, e)
    End Sub
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Session("tagNm") = "InvoiceLabourBillVer1"
            Page.RegisterStartupScript("InvoiceLabourBillVer1", "  <script language='JavaScript' src='../js/InvoiceLabourBillVer1.js' type='text/javascript' ></script>")
            Session("TabIndex") = "15"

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
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            SECONDLEVEL.bolAfterGridLoadCancel = True
            Dim GVbtnAdd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            GVbtnAdd.Attributes.Add("onclick", "return fnGridValidate();")
            Dim lbl As Label = Me.SECONDLEVEL.FindControl("lblerrmsg")
            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strParam As String = ""
            Dim inti As Integer
            Dim dt As DataTable
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_FAmount"), TextBox)
            ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Me.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            strParam = DBAC.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Request.QueryString("id"), 1)
            strParam &= DBAC.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

            astrData.Add(strParam)
            astrSql.Add("SP_00485_S_Sales")
            astrNme.Add("SelPI")
            ds = DBAC.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not ds Is Nothing Then
                Session("InvLabChg" + "_" + GID) = ds.Tables("SelPI4") ''---FOR SESSION HANDLING----'Sabari-5-july-24
                If ds.Tables("SelPI4").Rows.Count > 0 Then
                    SECONDLEVEL.GridViewDataBind("InvLabChg" + "_" + GID) ''---FOR SESSION HANDLING----'Sabari-5-july-24
                End If
            End If
            'Dim lblsp As Label = headerRow.Cells(4).Controls(0)
            'Nathan 3-Mar-2009
            'lblsp.Text = "S.Tax @ " '& CType(Me.Parent.FindControl("hidservicetaxpercent"), HiddenField).Value & "%"
            Dim cboAgainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
            If cboAgainst.SelectedValue = 5 Then
                sb_FocusTxt("txt_Description")
            End If

            If Not HttpContext.Current.Request.QueryString("VoucherFinYear") Is Nothing Then
                If HttpContext.Current.Request.QueryString("VoucherFinYear") <> HttpContext.Current.Session("Finyear") Then
                    headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    For inti = 0 To GVIdeaGrid.Rows.Count - 1
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                        GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                    Next
                End If
            End If

            HideCol()
            'Dim hidSwachhB_Cess_Per As HiddenField = CType(Me.Parent.FindControl("hidswacchtaxpercent"), HiddenField)
            'If hidSwachhB_Cess_Per.Value = 0 Then
            '    GVIdeaGrid.HeaderRow.Cells(6).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(6).Style.Add("display", "none")
            '    GVIdeaGrid.HeaderRow.Cells(7).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(7).Style.Add("display", "none")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(6).Style.Add("display", "none")
            '        GVIdeaGrid.Rows(inti).Cells(7).Style.Add("display", "none")
            '    Next
            'Else
            '    GVIdeaGrid.HeaderRow.Cells(6).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(6).Style.Add("display", "table-cell")
            '    GVIdeaGrid.HeaderRow.Cells(7).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(7).Style.Add("display", "table-cell")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(6).Style.Add("display", "table-cell")
            '        GVIdeaGrid.Rows(inti).Cells(7).Style.Add("display", "table-cell")
            '    Next
            'End If

            'Dim hidKrishiK_Cess_Per As HiddenField = CType(Me.Parent.FindControl("hidKrishitaxPercent"), HiddenField)
            'If hidKrishiK_Cess_Per.Value = 0 Then
            '    GVIdeaGrid.HeaderRow.Cells(8).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(8).Style.Add("display", "none")
            '    GVIdeaGrid.HeaderRow.Cells(9).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(9).Style.Add("display", "none")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(8).Style.Add("display", "none")
            '        GVIdeaGrid.Rows(inti).Cells(9).Style.Add("display", "none")
            '    Next
            'Else
            '    GVIdeaGrid.HeaderRow.Cells(8).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(8).Style.Add("display", "table-cell")
            '    GVIdeaGrid.HeaderRow.Cells(9).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(9).Style.Add("display", "table-cell")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(8).Style.Add("display", "table-cell")
            '        GVIdeaGrid.Rows(inti).Cells(9).Style.Add("display", "table-cell")
            '    Next
            'End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16)
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            SECONDLEVEL.bolAfterGridLoadCancel = True
            Dim inv As New Grid_SalesInvoiceVer1
            inv.GetParentObj(Me.Parent)
            inv.CalculateTotals()
            Dim ddagainst As DropDownList = CType(Me.Parent.FindControl("cboBillAgainst"), DropDownList)
            If ddagainst.SelectedValue = "1" Then
                sb_FocusTxt("txt_Description")
            End If

            HideCol()
            'Dim hidSwachhB_Cess_Per As HiddenField = CType(Me.Parent.FindControl("hidswacchtaxpercent"), HiddenField)
            'If hidSwachhB_Cess_Per.Value = 0 Then
            '    GVIdeaGrid.HeaderRow.Cells(6).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(6).Style.Add("display", "none")
            '    GVIdeaGrid.HeaderRow.Cells(7).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(7).Style.Add("display", "none")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(6).Style.Add("display", "none")
            '        GVIdeaGrid.Rows(inti).Cells(7).Style.Add("display", "none")
            '    Next
            'Else
            '    GVIdeaGrid.HeaderRow.Cells(6).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(6).Style.Add("display", "table-cell")
            '    GVIdeaGrid.HeaderRow.Cells(7).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(7).Style.Add("display", "table-cell")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(6).Style.Add("display", "table-cell")
            '        GVIdeaGrid.Rows(inti).Cells(7).Style.Add("display", "table-cell")
            '    Next
            'End If

            'Dim hidKrishiK_Cess_Per As HiddenField = CType(Me.Parent.FindControl("hidKrishitaxPercent"), HiddenField)
            'If hidKrishiK_Cess_Per.Value = 0 Then
            '    GVIdeaGrid.HeaderRow.Cells(8).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(8).Style.Add("display", "none")
            '    GVIdeaGrid.HeaderRow.Cells(9).Style.Add("display", "none")
            '    GVIdeaGrid.FooterRow.Cells(9).Style.Add("display", "none")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(8).Style.Add("display", "none")
            '        GVIdeaGrid.Rows(inti).Cells(9).Style.Add("display", "none")
            '    Next
            'Else
            '    GVIdeaGrid.HeaderRow.Cells(8).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(8).Style.Add("display", "table-cell")
            '    GVIdeaGrid.HeaderRow.Cells(9).Style.Add("display", "table-cell")
            '    GVIdeaGrid.FooterRow.Cells(9).Style.Add("display", "table-cell")
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        GVIdeaGrid.Rows(inti).Cells(8).Style.Add("display", "table-cell")
            '        GVIdeaGrid.Rows(inti).Cells(9).Style.Add("display", "table-cell")
            '    Next
            'End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Me.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtDesc As TextBox = CType(headerRow.FindControl("txt_Description"), TextBox)
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), DataTable) ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim dr() As DataRow
            dr = dtPurBill.Select("Description='" & txtDesc.Text & "'")
            If (dr.Length >= 1) Then
                Cancel = False
                lbex.Text = "Description - Duplication"
            End If
        Catch ex As Exception
            Dim lbex2 As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex2.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_FAmount"), TextBox)
            txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            sb_FocusTxt("txt_FAmount")

        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Me.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim txtDesc As TextBox = CType(headerRow.FindControl("txt_Description"), TextBox)
            Dim SaleServiceDetailID As HiddenField = CType(headerRow.FindControl("txt_SaleServiceDetailID"), HiddenField)
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), DataTable) ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim dr() As DataRow
            dr = dtPurBill.Select("Description ='" & txtDesc.Text & "' AND SaleServiceDetailID <> " & SaleServiceDetailID.Value)
            If (dr.Length > 0) Then
                Cancel = False
                lbex.Text = "Description - Duplication"
            End If
        Catch ex As Exception
            Dim lbex2 As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex2.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16)
        Dim inv As New Grid_SalesInvoiceVer1
        inv.GetParentObj(Me.Parent)
        inv.CalculateTotals()
        HideCol()
        sb_FocusTxt("txt_Description")
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16)
        Dim inv As New Grid_SalesInvoiceVer1
        inv.GetParentObj(Me.Parent)
        inv.CalculateTotals()
        HideCol()
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short)
        Try
            Dim inv As New Grid_SalesInvoiceVer1
            inv.GetParentObj(Me.Parent)
            inv.CalculateTotals()
            HideCol()
            sb_FocusTxt("txt_Description")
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
        Cancel = True
        sb_FocusTxt("txt_Description")
        LoadServiceTaxPercent()
    End Sub
    Public Sub gridFill()
        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable
            dt = Nothing
            ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(Me.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(Session("InvLabChg" + "_" + GID), DataTable) ''---FOR SESSION HANDLING----'Sabari-5-july-24
            Dim inv As New Grid_SalesInvoiceVer1
            inv.GetParentObj(Me.Parent)
            inv.CalculateTotals()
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
                'Dim lblsp As Label = headerRow2.Cells(4).Controls(0)
                'Nathan 3-Mar-2009
                ' lblsp.Text = "S.Tax @ " & sp.Value & "%"
            End If
        Catch ex As Exception
        End Try
    End Sub
    Public Sub HideCol()
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
        SECONDLEVEL.bolAfterGridLoadCancel = True
        Dim hidSwachhB_Cess_Per As HiddenField = CType(Me.Parent.FindControl("hidswacchtaxpercent"), HiddenField)
        If hidSwachhB_Cess_Per.Value = 0 Then
            GVIdeaGrid.HeaderRow.Cells(6).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(6).Style.Add("display", "none")
            GVIdeaGrid.HeaderRow.Cells(7).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(7).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(6).Style.Add("display", "none")
                GVIdeaGrid.Rows(inti).Cells(7).Style.Add("display", "none")
            Next
        Else
            GVIdeaGrid.HeaderRow.Cells(6).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(6).Style.Add("display", "table-cell")
            GVIdeaGrid.HeaderRow.Cells(7).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(7).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(6).Style.Add("display", "table-cell")
                GVIdeaGrid.Rows(inti).Cells(7).Style.Add("display", "table-cell")
            Next
        End If
        Dim hidKrishiK_Cess_Per As HiddenField = CType(Me.Parent.FindControl("hidKrishitaxPercent"), HiddenField)
        If hidKrishiK_Cess_Per.Value = 0 Then
            GVIdeaGrid.HeaderRow.Cells(8).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(8).Style.Add("display", "none")
            GVIdeaGrid.HeaderRow.Cells(9).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(9).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(8).Style.Add("display", "none")
                GVIdeaGrid.Rows(inti).Cells(9).Style.Add("display", "none")
            Next
        Else
            GVIdeaGrid.HeaderRow.Cells(8).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(8).Style.Add("display", "table-cell")
            GVIdeaGrid.HeaderRow.Cells(9).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(9).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(8).Style.Add("display", "table-cell")
                GVIdeaGrid.Rows(inti).Cells(9).Style.Add("display", "table-cell")
            Next
        End If
    End Sub
End Class