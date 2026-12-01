Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_PurchaseOrderOther
    Implements ITIdeaGRIDEvents

    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        CalculateTotals()
        loadDropdown()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        CalculateTotals()
        loadDropdown()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        CalculateTotals()
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
        loadDropdown()
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim ddOtherCharges As DropDownList = CType(headerrow.FindControl("dd_OtherCharges"), DropDownList)
        Dim txtOtherCharges As HiddenField = CType(headerrow.FindControl("txt_OtherCharges"), HiddenField)
        Dim txtAmount As TextBox = CType(headerrow.FindControl("txt_Amount"), TextBox)
        Dim txtid As HiddenField = CType(headerrow.FindControl("txt_id"), HiddenField)
        txtOtherCharges.Value = "0"
        txtAmount.Text = ""
        txtid.Value = "0"
        ddOtherCharges.Enabled = True
        ddOtherCharges.CssClass = "txtbox"
        objGridGen.sb_Focusdd("dd_OtherCharges", ParentObj, usrctrlSecondLevel)
        loadDropdown()
        LoadServiceTaxPercent()

    End Sub

    Public Sub CalculateTotals()
        Try
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim Dvaq() As DataRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dttax As DataTable = CType(HttpContext.Current.Session("purOrdtax" & "_" & GID), System.Data.DataTable)

            If Not HttpContext.Current.Session("purOrdtax" & "_" & GID) Is Nothing Then
                Dvaq = dbac.fn_UpdateDetail_Dt_DX(dttax)
                'Dvaq = dttax.DefaultView
                'Dvaq.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'"
                For j = 0 To Dvaq.Length - 1
                    totaltaxamt += Dvaq(j)("Amount") '(Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                    totalamt += Dvaq(j)("Ass.Value")
                Next
            End If

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("PurOrd_OthCharge" & "_" & GID), System.Data.DataTable)

            Dim intj As Integer

            If (Not HttpContext.Current.Session("PurOrd_OthCharge" & "_" & GID) Is Nothing) Then
                For intj = 0 To dtother.Rows.Count - 1
                    If Not IsDBNull(dtother.Rows(intj)("OtherAmount")) Then
                        dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
                    End If
                Next
            End If

            Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)

            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            drtot("Amount") = Format(totalamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Total Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = Format(dbltotothamt + totaltaxamt + totalamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim strParam As String = ""
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            strParam = dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0)
            'strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
            astrData.Add(strParam)

            astrSql.Add("SP_00165_S_tmPurchaseOrder")
            astrNme.Add("PurOrder")
            If (HttpContext.Current.Session("PurchaseOrderflag") <> Nothing) Then
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                If Not ds Is Nothing Then
                    HttpContext.Current.Session("PurOrd_OthCharge" & "_" & GID) = ds.Tables("PurOrder2")
                    If ds.Tables("PurOrder2").Rows.Count > 0 Then
                        usrctrlSecondLevel.GridViewDataBind("PurOrd_OthCharge")
                    End If
                End If
            End If
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    'Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal Ideagrid As GridView, ByVal lbl As Label)
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtDesc As HiddenField = CType(headerRow.FindControl("txt_OtherCharges"), HiddenField)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("PurOrd_OthCharge" & "_" & GID), System.Data.DataTable)
            Dim dr() As DataRow

            'Umai 28-Oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtDesc.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Other Charges - Duplication"
                    Exit For
                End If
            Next

            'If Not dt Is Nothing Then
            '    dr = dt.Select("OtherCharges_Id=" & txtDesc.Value)
            '    If (dr.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Other Charges - Duplication"
            '    End If
            'End If

            CalculateTotals()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    '  Sub sb_BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal lblerrmsg As Label, ByVal GVIdeaGrid As GridView)
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
            'txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            loadDropdown()
            objGridGen.sb_FocusTxt("txt_Amount", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "PurOrd_OthCharge" & "_" & GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        CalculateTotals()
        loadDropdown()
    End Sub
    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        Try

            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String = ""
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim AlTabname As ArrayList = New ArrayList

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl("dd_OtherCharges"), DropDownList)

            txt_Ctrl.Enabled = True
            txt_Ctrl.CssClass = "txtbox"

            ArSQL.Add("sp_00411_s_OtherCharges")
            AlTabname.Add("OthCharge")
            ArParam.Add(strparam)
            ds2 = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, AlTabname)
            If Not ds2 Is Nothing Then
                If (ds2.Tables(0).Rows.Count > 0) Then
                    dbac.sb_SelectInAssign_SI(txt_Ctrl, "Name", "OtherChargeID", ds2.Tables("OthCharge"))
                End If
            End If
            Dim uptpnl As UpdatePanel = CType(usrctrThirdLevel.FindControl("UpdatePanelSecond"), UpdatePanel)
            uptpnl.Update()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Public Sub LoadServiceTaxPercent()

        Try

            Dim sp As HiddenField = CType(ParentObj.FindControl("hidservicetaxpercent"), HiddenField)
            Dim obj As Object, FLEVEL As Object
            FLEVEL = ParentObj.FindControl("FOURTHLEVEL")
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

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
