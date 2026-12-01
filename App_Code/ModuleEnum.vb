Imports Microsoft.VisualBasic
Public Enum Enum_PreCostingRowIDs
    pcrListPrice = 1
    pcrMRP = 2
    pcrAbbidavit = 3
    pcrAssessableValue = 4
    pcrProductCost = 5
    pcrPackingCost = 6
    pcrExciseDuty = 7
    pcrIndirectExpenses = 8
    pcrNettCost = 9
    pcrMargin = 10
    pcrMarginPercent = 11
    pcrIndirectExpensesPercent = 12
End Enum

Public Enum Enum_JobCardKeys
    jckWOAgainstManufacture = 40001
    jckSOAgainstManufacture = 40003
    jckJobcardVsItems = 40012
    jckJobcardVsSalesOrder = 40013
    jckJobcardVsWorkOrder = 40014
    jckJobcardVsCustomer = 40015
    jckJobcardVsJob = 40016
    jckJobcardApproval = 40017
    jckJobcardStagePlanning = 40018
    jckJobcardPackingPlan = 40019
    jckJobCardName = 40020
    jckJobCardJobType = 40021
    jckJCJobTypeDependency = 40022
    jckPolyBagTypeID = 40024
    JobCardCopyItems = 181
End Enum

Public Enum Enum_UOMs
    uKgs = 1
    uLtrs = 2
    uMtrs = 3
    uNos = 4
End Enum
Public Class ModuleEnum
    Public Moduleid As String
    Public Enum ModuleEnumtype
        PORT = 100
        COUNTRY = 101
    End Enum
    Public Enum ModuleError
        RELOAD = 200
    End Enum
    Public Enum EnumBasicLedgerTypes
        bltCashBook = 1
        bltBankBook = 2
        bltPayableParty = 3
        bltReceivableParty = 4
        bltPnLAccount = 5
        bltPurchase = 6
        bltSales = 7
        bltStockInHand = 8
    End Enum
    Public Enum EnumLedgerBindingKeys
        lbkCashLedger = 141
        lbkCrCardLedger = 142
        lbkLabourCharges = 143
        lbkServiceTax = 144
        lbkSTCPurchase = 145
        lbkSTCSales = 146
        lbkRoundOff = 147
    End Enum
    Public Enum GSTEnum
        IGST = 1
        CGST = 2
        SGST = 3
        IsVat = 4
        NonVat = 5
        NonGST = 6
        GSTExempted = 7
    End Enum
    Public Enum GSTR
        QRCodeGeneration = 3001
        EInvoiceGeneration = 3002
    End Enum
    Function PgDesign(ByVal oControl As Control)
        Dim frmCtrl As Control
        Dim str As String
        ' oArrayList = New ArrayList
        For Each frmCtrl In oControl.Controls
            str = frmCtrl.ID
            If TypeOf frmCtrl Is TextBox Then
                Dim txtc As TextBox
                txtc = frmCtrl
                If (txtc.ID.StartsWith("txtdd") Or txtc.ID = "txtproamt" Or txtc.ID = "txtconamt") Then
                    txtc.CssClass = "txtdback"
                    'ElseIf (txtc.ID = "txtproamt" Or txtc.ID = "txtconamt") Then
                    '   txtc.CssClass = "contentright"
                Else
                    txtc.CssClass = "txtback"
                End If

            End If
            If TypeOf frmCtrl Is ValidationSummary Then
                Dim VS As ValidationSummary
                VS = frmCtrl
                VS.CssClass = "content"
            End If
            If TypeOf frmCtrl Is DropDownList Then
                Dim ddc As DropDownList
                ddc = frmCtrl
                ddc.CssClass = "ddback"
            End If
            If TypeOf frmCtrl Is Button Then
                Dim btn As Button
                btn = frmCtrl
                btn.CssClass = "content"
            End If
            If TypeOf frmCtrl Is LinkButton Then
                Dim btn As LinkButton
                btn = frmCtrl
                btn.CssClass = "content"
            End If
            If TypeOf frmCtrl Is Label Then
                Dim lblc As Label
                lblc = frmCtrl
                If lblc.ID.StartsWith("lblh") Then
                    lblc.CssClass = "contenthead"
                ElseIf lblc.ID.StartsWith("lblsh") Then
                    lblc.CssClass = "contentsubhead"
                ElseIf lblc.ID.StartsWith("lblerrmsg") Then
                    lblc.CssClass = "contentheadred"
                Else
                    lblc.CssClass = "contentright"
                End If
            End If
            'If TypeOf frmCtrl Is Table Then
            '    Dim tblc As Table
            '    tblc = frmCtrl
            '    If tblc.ID.Equals("Table1") Then
            '        tblc.CssClass = "form_back"

            '    End If
            '    If tblc.ID.Equals("Table2") Then
            '        tblc.CssClass = "form_back2"

            '    End If
            'End If
            If TypeOf frmCtrl Is DataGrid Then
                Dim dbg As DataGrid
                dbg = frmCtrl
                dbg.CssClass = "dbgrid"
                dbg.HeaderStyle.CssClass = "dbgridhead"
                dbg.SelectedItemStyle.CssClass = "dbgridselect"
                '  dbg.AlternatingItemStyle.CssClass = "dbgridalter"
            End If



            'If frmCtrl.HasControls Then
            '    If Not TypeOf frmCtrl Is CrystalDecisions.Web.CrystalReportViewer Then
            '        PgDesign(frmCtrl)
            '    End If
            'End If
        Next
    End Function

End Class
