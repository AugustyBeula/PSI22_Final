Imports System.Data
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class PreCostingService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim intResult As Integer
    Dim ds As New DataSet
    Dim intI As Integer
    Dim intJ As Integer
    Dim strResult As String = ""
    Dim intIndex As Integer
    Dim odtPreCosting As New DataTable
    Dim odsPackings As New DataSet

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim strErrMsg As String = ""
        Dim dtPMC As New DataTable
        Dim dtRMC As New DataTable
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strRetVal As String = ""

            If (Not HttpContext.Current.Session("PreCosting") Is Nothing) Then

                odtPreCosting = CType(HttpContext.Current.Session("PreCosting"), DataTable)
                '    odsPackings = CType(HttpContext.Current.Session("Packings"), DataSet)

                dtPMC = CType(HttpContext.Current.Session("PackingMaterialCost"), DataTable)
                dtRMC = CType(HttpContext.Current.Session("RawMaterialCost"), DataTable)

                strparam = Replace(strparam, "pEID", HttpContext.Current.Session("empid"))
                strparam = Replace(strparam, "pCDT", dbac.fn_LocalDtTime(Session("offset")))
                strparam = Replace(strparam, "pBranchID", HttpContext.Current.Session("BranchID"))
                strparam = Replace(strparam, "pYear", HttpContext.Current.Session("Finyear"))

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                'ardata.Add(strparam)
                'arsql.Add("SP_02226_IU_PreCosting")

                strRetVal = dbac.fn_sp_ExecuteScalar("SP_02226_IU_PreCosting", strparam)

                Dim lngPreCostingID As Long
                Dim strSplit() As String = Split(strRetVal, ":")
                If strSplit.Length > 0 Then
                    lngPreCostingID = strSplit(0)
                End If

                If lngPreCostingID > 0 Then
                    For intI = 0 To dtRMC.Rows.Count - 1
                        STRDATA = dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngPreCostingID, 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dtRMC.Rows(intI)("ItemID")), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Quantity")), 1)
                        STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Rate")), 1)
                        STRDATA &= dbac.fn_concat("RawMaterialCost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("RawMaterialCost")), 1)
                        STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Trans_Quantity")), 1)
                        STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Trans_Rate")), 1)
                        STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dtRMC.Rows(intI)("Trans_UOMID")), 1)
                        STRDATA &= dbac.fn_concat("SourceType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIsDBNull(dtRMC.Rows(intI)("SourceType")), 1)
                        STRDATA &= dbac.fn_concat("SourceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dtRMC.Rows(intI)("SourceID")), 1)
                        STRDATA &= dbac.fn_concat("SourceNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIsDBNull(dtRMC.Rows(intI)("SourceNo")), 1)
                        STRDATA &= dbac.fn_concat("SourceDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIsDBNull(dtRMC.Rows(intI)("SourceDate")), 0)


                        'ardata.Add(STRDATA)
                        'arsql.Add("SP_02229_I_PreCostingDetails")

                        dbac.fn_sp_ExecuteScalar("SP_02229_I_PreCostingDetails", STRDATA)
                    Next

                    'For intI = 0 To odsPackings.Tables("Packings").Rows.Count - 1
                    '    Dim strListPrice, strMRP, strAbbidavit, strAssValue, strProductCost, strPackingCost, strExciseDuty, strIndirExpensePer, strIndirExpense, strNettCost, strMargin, strMarginPercent As String
                    '    Dim strColumnName As String

                    '    strListPrice = ""
                    '    strMRP = ""
                    '    strAbbidavit = ""
                    '    strAssValue = ""
                    '    strProductCost = ""
                    '    strPackingCost = ""
                    '    strExciseDuty = ""
                    '    strIndirExpensePer = ""
                    '    strIndirExpense = ""
                    '    strNettCost = ""
                    '    strMargin = ""
                    '    strMarginPercent = ""

                    '    strColumnName = odsPackings.Tables("Packings").Rows(intI)("ItemID")
                    '    With odtPreCosting
                    '        For intJ = 0 To .Rows.Count - 1
                    '            If Enum_PreCostingRowIDs.pcrListPrice = .Rows(intJ)("RowID") Then
                    '                strListPrice = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrMRP = .Rows(intJ)("RowID") Then
                    '                strMRP = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrAbbidavit = .Rows(intJ)("RowID") Then
                    '                strAbbidavit = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrAssessableValue = .Rows(intJ)("RowID") Then
                    '                strAssValue = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrProductCost = .Rows(intJ)("RowID") Then
                    '                strProductCost = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrPackingCost = .Rows(intJ)("RowID") Then
                    '                strPackingCost = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrExciseDuty = .Rows(intJ)("RowID") Then
                    '                strExciseDuty = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrIndirectExpensesPercent = .Rows(intJ)("RowID") Then
                    '                strIndirExpensePer = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrIndirectExpenses = .Rows(intJ)("RowID") Then
                    '                strIndirExpense = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrNettCost = .Rows(intJ)("RowID") Then
                    '                strNettCost = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrMargin = .Rows(intJ)("RowID") Then
                    '                strMargin = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            ElseIf Enum_PreCostingRowIDs.pcrMarginPercent = .Rows(intJ)("RowID") Then
                    '                strMarginPercent = IIsDBNull(.Rows(intJ)(strColumnName))
                    '            End If
                    '        Next
                    '    End With

                    '    If Val(strProductCost) = 0 Then
                    '        strErrMsg &= "Please specify the product cost for this packing " & odsPackings.Tables("Packings").Rows(intI)("PackingHeader") & vbCrLf
                    '    ElseIf Val(strPackingCost) = 0 Then
                    '        strErrMsg &= "Please specify the cost for this packing " & odsPackings.Tables("Packings").Rows(intI)("PackingHeader") & vbCrLf
                    '    End If

                    '    STRDATA = dbac.fn_concat("PreCostingProductID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    '    STRDATA &= dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngPreCostingID, 1)
                    '    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strColumnName, 1)
                    '    STRDATA &= dbac.fn_concat("ProductValue", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strProductCost, 1)
                    '    STRDATA &= dbac.fn_concat("TotalPackingCost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strPackingCost, 1)
                    '    STRDATA &= dbac.fn_concat("MRPRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strMRP, 1)
                    '    STRDATA &= dbac.fn_concat("AbbidavitPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strAbbidavit, 1)
                    '    STRDATA &= dbac.fn_concat("AssessableValue", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strAssValue, 1)
                    '    STRDATA &= dbac.fn_concat("TotalExciseDuty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strExciseDuty, 1)
                    '    STRDATA &= dbac.fn_concat("IndirectPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strIndirExpensePer, 1)
                    '    STRDATA &= dbac.fn_concat("IndirectAmount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strIndirExpense, 1)
                    '    STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strNettCost, 1)
                    '    STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strListPrice, 1)
                    '    STRDATA &= dbac.fn_concat("Margin", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strMargin, 1)
                    '    STRDATA &= dbac.fn_concat("MarginPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strMarginPercent, 0)

                    '    'ardata.Add(STRDATA)
                    '    'arsql.Add("SP_02227_IU_PreCostingProducts")

                    '    If strErrMsg <> "" Then
                    '        dbac.RollbackDBTransaction()
                    '        Return strErrMsg
                    '    End If

                    '    Dim strRetPDID As String
                    '    strRetPDID = dbac.fn_sp_ExecuteScalar("SP_02227_IU_PreCostingProducts", STRDATA)

                    '    If Val(strRetPDID) > 0 Then
                    '        Dim intLoop As Integer
                    '        Dim dvPMC As DataView = dtPMC.DefaultView
                    '        dvPMC.RowFilter = "BaseItemID = " & strColumnName

                    '        For intLoop = 0 To dvPMC.Count - 1
                    '            STRDATA = dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngPreCostingID, 1)
                    '            STRDATA &= dbac.fn_concat("PreCostingProductID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strRetPDID, 1)
                    '            STRDATA &= dbac.fn_concat("ProductItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dvPMC(intLoop)("BaseItemID")), 1)
                    '            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dvPMC(intLoop)("ItemID")), 1)
                    '            STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dvPMC(intLoop)("Quantity")), 1)
                    '            STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dvPMC(intLoop)("Rate")), 1)
                    '            STRDATA &= dbac.fn_concat("PackingCost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dvPMC(intLoop)("PackingCost")), 1)
                    '            STRDATA &= dbac.fn_concat("SourceType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIsDBNull(dvPMC(intLoop)("SourceType")), 1)
                    '            STRDATA &= dbac.fn_concat("SourceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dvPMC(intLoop)("SourceID")), 1)
                    '            STRDATA &= dbac.fn_concat("SourceNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIsDBNull(dvPMC(intLoop)("SourceNo")), 1)
                    '            STRDATA &= dbac.fn_concat("SourceDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIsDBNull(dvPMC(intLoop)("SourceDate")), 0)

                    '            'ardata.Add(STRDATA)
                    '            'arsql.Add("SP_02230_I_PreCostingPacking")

                    '            dbac.fn_sp_ExecuteScalar("SP_02230_I_PreCostingPacking", STRDATA)
                    '        Next
                    '    End If
                    'Next
                End If
            End If

            If strRetVal.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strRetVal.Split(":")
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PRECOSTING, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If


            Return strRetVal

        Catch ex As Exception
            sbRollBackTrans()
            Return "-1"
        End Try
    End Function

    Private Sub sbRollBackTrans()
        Try
            dbac.RollbackDBTransaction()
        Catch ex As Exception
        End Try
    End Sub

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        sb_SessClear()
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strData() As String = Split(strparam, "^")

            Dim strResult As String = ""
            strResult = dbac.fn_sp_Execute("SP_02240_D_Precostings", strData(0))

            If strResult = "1" And strResult <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strData(0), "PreCostingID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PRECOSTING, strTraID, strData(1), 3)
            End If
            sb_SessClear()

            Return strResult
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim strErrMsg As String = ""
        Dim dtPMC As New DataTable
        Dim dtRMC As New DataTable
        Dim lngPreCostingID As Long = 0
        Dim strNo As String = ""
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strRetVal As String = ""

            If (Not HttpContext.Current.Session("PreCosting") Is Nothing And Not HttpContext.Current.Session("Packings") Is Nothing) Then

                odtPreCosting = CType(HttpContext.Current.Session("PreCosting"), DataTable)
                odsPackings = CType(HttpContext.Current.Session("Packings"), DataSet)

                dtPMC = CType(HttpContext.Current.Session("PackingMaterialCost"), DataTable)
                dtRMC = CType(HttpContext.Current.Session("RawMaterialCost"), DataTable)

                strparam = Replace(strparam, "pEID", HttpContext.Current.Session("empid"))
                strparam = Replace(strparam, "pCDT", dbac.fn_LocalDtTime(Session("offset")))
                strparam = Replace(strparam, "pBranchID", HttpContext.Current.Session("BranchID"))
                strparam = Replace(strparam, "pYear", HttpContext.Current.Session("Finyear"))

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                lngPreCostingID = dbac.fn_StrRetVal(strparam, "PreCostingID")
                strNo = dbac.fn_StrRetVal(strparam, "No")

                'Delete the rows from PreCosting extension tables
                strRetVal = dbac.fn_sp_ExecuteScalar("SP_02239_D_PrecostingDetails", dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngPreCostingID, 0))

               
                'Update the PreCosting Master
                strRetVal = dbac.fn_sp_ExecuteScalar("SP_02226_IU_PreCosting", strparam)

                If lngPreCostingID > 0 Then
                    For intI = 0 To dtRMC.Rows.Count - 1
                        STRDATA = dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngPreCostingID, 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dtRMC.Rows(intI)("ItemID")), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Quantity")), 1)
                        STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Rate")), 1)
                        STRDATA &= dbac.fn_concat("RawMaterialCost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("RawMaterialCost")), 1)
                        STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Trans_Quantity")), 1)
                        STRDATA &= dbac.fn_concat("Trans_Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dtRMC.Rows(intI)("Trans_Rate")), 1)
                        STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dtRMC.Rows(intI)("Trans_UOMID")), 1)
                        STRDATA &= dbac.fn_concat("SourceType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIsDBNull(dtRMC.Rows(intI)("SourceType")), 1)
                        STRDATA &= dbac.fn_concat("SourceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dtRMC.Rows(intI)("SourceID")), 1)
                        STRDATA &= dbac.fn_concat("SourceNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIsDBNull(dtRMC.Rows(intI)("SourceNo")), 1)
                        STRDATA &= dbac.fn_concat("SourceDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIsDBNull(dtRMC.Rows(intI)("SourceDate")), 0)

                        dbac.fn_sp_ExecuteScalar("SP_02229_I_PreCostingDetails", STRDATA)
                    Next

                    For intI = 0 To odsPackings.Tables("Packings").Rows.Count - 1
                        Dim strListPrice, strMRP, strAbbidavit, strAssValue, strProductCost, strPackingCost, strExciseDuty, strIndirExpensePer, strIndirExpense, strNettCost, strMargin, strMarginPercent As String
                        Dim strColumnName As String

                        strListPrice = ""
                        strMRP = ""
                        strAbbidavit = ""
                        strAssValue = ""
                        strProductCost = ""
                        strPackingCost = ""
                        strExciseDuty = ""
                        strIndirExpensePer = ""
                        strIndirExpense = ""
                        strNettCost = ""
                        strMargin = ""
                        strMarginPercent = ""

                        strColumnName = odsPackings.Tables("Packings").Rows(intI)("ItemID")
                        With odtPreCosting
                            For intJ = 0 To .Rows.Count - 1
                                If Enum_PreCostingRowIDs.pcrListPrice = .Rows(intJ)("RowID") Then
                                    strListPrice = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrMRP = .Rows(intJ)("RowID") Then
                                    strMRP = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrAbbidavit = .Rows(intJ)("RowID") Then
                                    strAbbidavit = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrAssessableValue = .Rows(intJ)("RowID") Then
                                    strAssValue = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrProductCost = .Rows(intJ)("RowID") Then
                                    strProductCost = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrPackingCost = .Rows(intJ)("RowID") Then
                                    strPackingCost = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrExciseDuty = .Rows(intJ)("RowID") Then
                                    strExciseDuty = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrIndirectExpensesPercent = .Rows(intJ)("RowID") Then
                                    strIndirExpensePer = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrIndirectExpenses = .Rows(intJ)("RowID") Then
                                    strIndirExpense = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrNettCost = .Rows(intJ)("RowID") Then
                                    strNettCost = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrMargin = .Rows(intJ)("RowID") Then
                                    strMargin = IIsDBNull(.Rows(intJ)(strColumnName))
                                ElseIf Enum_PreCostingRowIDs.pcrMarginPercent = .Rows(intJ)("RowID") Then
                                    strMarginPercent = IIsDBNull(.Rows(intJ)(strColumnName))
                                End If
                            Next
                        End With

                        If Val(strProductCost) = 0 Then
                            strErrMsg &= "Please specify the product cost for this packing " & odsPackings.Tables("Packings").Rows(intI)("PackingHeader") & vbCrLf
                        ElseIf Val(strPackingCost) = 0 Then
                            strErrMsg &= "Please specify the cost for this packing " & odsPackings.Tables("Packings").Rows(intI)("PackingHeader") & vbCrLf
                        End If

                        STRDATA = dbac.fn_concat("PreCostingProductID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngPreCostingID, 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strColumnName, 1)
                        STRDATA &= dbac.fn_concat("ProductValue", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strProductCost, 1)
                        STRDATA &= dbac.fn_concat("TotalPackingCost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strPackingCost, 1)
                        STRDATA &= dbac.fn_concat("MRPRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strMRP, 1)
                        STRDATA &= dbac.fn_concat("AbbidavitPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strAbbidavit, 1)
                        STRDATA &= dbac.fn_concat("AssessableValue", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strAssValue, 1)
                        STRDATA &= dbac.fn_concat("TotalExciseDuty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strExciseDuty, 1)
                        STRDATA &= dbac.fn_concat("IndirectPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strIndirExpensePer, 1)
                        STRDATA &= dbac.fn_concat("IndirectAmount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strIndirExpense, 1)
                        STRDATA &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strNettCost, 1)
                        STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strListPrice, 1)
                        STRDATA &= dbac.fn_concat("Margin", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strMargin, 1)
                        STRDATA &= dbac.fn_concat("MarginPercent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strMarginPercent, 0)

                        If strErrMsg <> "" Then
                            dbac.RollbackDBTransaction()
                            Return strErrMsg
                        End If

                        Dim strRetPDID As String
                        strRetPDID = dbac.fn_sp_ExecuteScalar("SP_02227_IU_PreCostingProducts", STRDATA)

                        If Val(strRetPDID) > 0 Then
                            Dim intLoop As Integer
                            Dim dvPMC As DataView = dtPMC.DefaultView
                            dvPMC.RowFilter = "BaseItemID = " & strColumnName

                            For intLoop = 0 To dvPMC.Count - 1
                                STRDATA = dbac.fn_concat("PreCostingID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngPreCostingID, 1)
                                STRDATA &= dbac.fn_concat("PreCostingProductID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strRetPDID, 1)
                                STRDATA &= dbac.fn_concat("ProductItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dvPMC(intLoop)("BaseItemID")), 1)
                                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dvPMC(intLoop)("ItemID")), 1)
                                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dvPMC(intLoop)("Quantity")), 1)
                                STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dvPMC(intLoop)("Rate")), 1)
                                STRDATA &= dbac.fn_concat("PackingCost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, IIsDBNull(dvPMC(intLoop)("PackingCost")), 1)
                                STRDATA &= dbac.fn_concat("SourceType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIsDBNull(dvPMC(intLoop)("SourceType")), 1)
                                STRDATA &= dbac.fn_concat("SourceID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIsDBNull(dvPMC(intLoop)("SourceID")), 1)
                                STRDATA &= dbac.fn_concat("SourceNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIsDBNull(dvPMC(intLoop)("SourceNo")), 1)
                                STRDATA &= dbac.fn_concat("SourceDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, IIsDBNull(dvPMC(intLoop)("SourceDate")), 0)

                                dbac.fn_sp_ExecuteScalar("SP_02230_I_PreCostingPacking", STRDATA)
                            Next
                        End If
                    Next
                End If
            End If


            If (strRetVal.Trim = "1") And (strRetVal.Trim <> "-1" Or strRetVal.Trim <> "-100") Then
                sb_SessClear()
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PRECOSTING, lngPreCostingID, strNo, 2)
            End If


            Return strRetVal

        Catch ex As Exception
            sbRollBackTrans()
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()
        'HttpContext.Current.Session("PreCostingflag") = Nothing          
    End Sub

    Private Function IIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetFinishSemiFinishUOM(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strUOM As String = ""
            Dim strUOMID As String = ""
            Dim strUOMScale As String = ""
            Dim strBISPGravity As String = ""
            ds = dbac.fn_sp_DataSetTblNm("SP_02215_S_GetFinishSemiFinishUOM", strparam, "GetUOM")

            If Not ds Is Nothing Then

                If (ds.Tables("GetUOM").Rows.Count > 0) Then
                    With ds.Tables("GetUOM")
                        strUOM = IIsDBNull(.Rows(0)("UOMName"))
                        strUOMID = IIsDBNull(.Rows(0)("UOMId"))
                        strUOMScale = IIsDBNull(.Rows(0)("UOMScale"))
                        strBISPGravity = IIsDBNull(.Rows(0)("SPGravity"))
                    End With
                End If
            End If
            retstring = strUOM & "^" & strUOMID & "^" & strUOMScale & "^" & strBISPGravity
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
