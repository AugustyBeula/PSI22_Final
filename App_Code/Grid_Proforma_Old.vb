Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_Proforma_Old
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim ds As DataSet = New DataSet()
    Dim strparam As String = ""
    Dim intRow As Int16
    Dim lblerrmsg As New Label
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim objGridGen As New GridGen
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)

        'Try

        '    Dim txt_Itemid As HiddenField
        '    Dim txtItem As TextBox
        '    Dim txt_Rate As TextBox
        '    Dim txt_uom As TextBox
        '    Dim txt_uomid As HiddenField
        '    Dim txt_Amount As TextBox
        '    Dim txt_Qty As TextBox
        '    Dim txtPartnumber As TextBox
        '    Dim txtUOMScale As HiddenField
        '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        '    lblerrmsg1 = lblerrmsg

        '    txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
        '    txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
        '    txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
        '    txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
        '    txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
        '    txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
        '    txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
        '    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
        '    txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)

        '    Dim txtIDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
        '    Dim txtSaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
        '    Dim txtCDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
        '    Dim txtcustomerid As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)
        '    Dim txtdate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)

        'Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
        'If hidreateoverride.Value = "0" Then
        '    txt_Rate.Attributes.Add("disabled", True)
        '    txtSaleRate.Attributes.Add("disabled", True)
        '    txtIDisPer.Attributes.Add("disabled", True)
        '    txtCDisPer.Attributes.Add("disabled", True)
        'End If




        '    Dim ds As DataSet = New DataSet()
        '    Dim strparam As String
        '    strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 1) & _
        '    dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1) & _
        '    dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtcustomerid.Value, 1) & _
        '    dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtdate.Text, 0)

        '    ds = dbac.fn_sp_DataSetTblNm("sp_00448_S_ItemsDet", strparam, "ItD")
        '    txtChangeIndex.Text = "-1"
        '    If Not ds Is Nothing Then
        '        If (ds.Tables("itd").Rows.Count > 0) Then
        '            txtItem.Text = ds.Tables("itd").Rows(0)("itemname")
        '            txt_Itemid.Value = ds.Tables("itd").Rows(0)("itemid")
        '            txt_Rate.Text = ds.Tables("itd").Rows(0)("rate")
        '            txtSaleRate.Text = ds.Tables("itd").Rows(0)("salerate")
        '            txtIDisPer.Text = ds.Tables("itd").Rows(0)("IDisPer")
        '            txtCDisPer.Text = ds.Tables("itd1").Rows(0)("CDisPer")
        '            txt_uom.Text = ds.Tables("itd").Rows(0)("uomname")
        '            txt_uomid.Value = ds.Tables("itd").Rows(0)("uomid")
        '            txt_Qty.Text = 0
        '            txtPartnumber.Attributes.Add("disabled", True)
        '        End If
        '    End If
        'Catch ex As Exception
        '    lblerrmsg.Text = ex.Message
        'End Try
    End Sub



    Public Sub CalculateTotals()

        Try

            Dim dbltotothamt As Double, totalamt As Double, j As Integer
            Dim Dvaq As DataView

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If Not HttpContext.Current.Session("SessPI" + "_" + GID) Is Nothing Then
                Dim dt As New DataTable
                dt = CType(HttpContext.Current.Session("SessPI" + "_" + GID), DataTable)
                If Not dt Is Nothing Then
                    If dt.Rows.Count > 0 Then
                        Dvaq = dt.DefaultView
                        Dvaq.RowFilter = "ICURRENT_AMD<>'D'" ' AND ICURRENT_AMD<>'X'"
                        For j = 0 To Dvaq.Count - 1
                            If Not IsDBNull(Dvaq(j)("Amount")) Then
                                totalamt += Dvaq(j)("Amount")
                            End If
                        Next
                    End If
                End If
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("Proforma_OthCharge" + "_" + GID), System.Data.DataTable)
            '   dtother = CType(HttpContext.Current.Session("Proforma_OthCharge"), System.Data.DataTable)

            Dim intj As Integer

            If (Not HttpContext.Current.Session("Proforma_OthCharge" + "_" + GID) Is Nothing) Then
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
            drtot("Description") = "Total Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            drtot("Amount") = Format(dbltotothamt + totalamt, "F")
            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()

            gvtotal.DataSource = dttot
            gvtotal.DataBind()

            pnlGridTotal.Update()

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess



            Dim dt As DataTable

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim txt_IDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            txt_IDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_SaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            txt_SaleRate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_CDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
            txt_CDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If Not HttpContext.Current.Request.QueryString("id") Is Nothing Then
                If (HttpContext.Current.Request.QueryString("id") <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList


                    astrData.Add(dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0))
                    'astrSql.Add("SP_00444_S_ProformaInvoices")
                    astrSql.Add("SP_00444_S_ProformaInvoices_Old")
                    astrNme.Add("SelPI")
                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    dt = ds.Tables("SelPI1")
                    HttpContext.Current.Session("SessPI" + "_" + GID) = dt
                    usrctrlSecondLevel.GridViewDataBind("SessPI" + "_" + GID)
                    objGridGen.sbSelectMaxUomScale("SessPI", usrctrThirdLevel)
                    objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                    objGridGen.sbSelectMaxUomScale("SessPI" + "_" + GID, usrctrThirdLevel)

                End If
            End If
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

        Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
        Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessPI" + "_" + GID), DataTable)
        Dim dr() As DataRow

        'Umai 29-oct-2014 Avoid duplication
        Dim intIndex As Integer
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtitemid.Value Then
                Cancel = False
                lblerrmsg1.Text = "Item - Duplication"
                Exit For
            End If
        Next

        'dr = dtPurBill.Select("ItemId=" & txtitemid.Value)
        'If (dr.Length >= 1) Then
        '    Cancel = False
        '    lblerrmsg1.Text = "Item - Duplication"
        'End If
        CalculateTotals()
    End Sub


    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub



    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        CalculateTotals()
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPI" + "_" + GID, usrctrThirdLevel)
        CalculateTotals()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
        CalculateTotals()
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        CalculateTotals()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPI" + "_" + GID, usrctrThirdLevel)

    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessPI" + "_" + GID), DataTable)
            If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
                If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True
                Else
                    Cancel = False
                End If
            End If
            CalculateTotals()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub



    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPI" + "_" + GID, usrctrThirdLevel)

    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessPI" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        CalculateTotals()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessPI" + "_" + GID, usrctrThirdLevel)
    End Sub

    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim txtSaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            Dim txtFixedRate As TextBox = CType(headerRow.FindControl("txt_FixedRate"), TextBox)
            Dim txtidisc As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            Dim txtcdisc As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then
                txt_Rate.Attributes.Add("disabled", True)
                txtSaleRate.Attributes.Add("disabled", True)
                txtFixedRate.Attributes.Add("disabled", True)
                txtidisc.Attributes.Add("disabled", True)
                txtcdisc.Attributes.Add("disabled", True)
            End If

            Cancel = True
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessPI" + "_" + GID, usrctrThirdLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub



    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
