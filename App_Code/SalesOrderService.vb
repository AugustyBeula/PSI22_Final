Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.Web.HttpResponse
Imports System
Imports System.Web.UI.Page
Imports System.Net.Mail
Imports System.Net
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class SalesOrderService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim DsSo As New DSSalesOrder
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Dim strparam As String
    Dim strSQL As String
    Dim strdatime As String
    Dim intSalesOrderID As Integer
    Dim strCompAddress As String = ""
    Dim strPhone As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strState As String = ""
    Dim strResult As String = ""
    Dim lngSOID As Integer

    Shared shrEMailAdd As String
    Shared shrProExecEMailAdd As String
    Shared shrCCMailAdd As String
    Dim strretval As String = ""
    Dim strretval1 As String
    Dim strEmailretval As String = ""
    Dim crvSalesOrder As New CrystalDecisions.Web.CrystalReportViewer
    Dim MyMail As New MailMessage
    Dim dSPDF As New DataSet
    Dim dSIMG As New DataSet
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)>
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList, ardataDET As New ArrayList, arsqlDET As New ArrayList
        Dim arsql As New ArrayList
        Dim strError As String = ""
        'Dim strretval As String = ""
        Dim intAgainst As Integer
        Dim intExecutiveID As Integer
        Dim intProcessExecutiveID As Integer
        Dim intInchargeExecutiveID As Integer
        Dim bolIsApproved As Boolean
        Dim dblOtherTaxValue As Double = "0.00"

        '  Threading.Thread.Sleep(5000)
        Dim strTraIDNOSplit() As String
        ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
        Dim intGST As Integer
        Dim intGSTBillType As Integer
        Dim totaltaxamt As Double = 0
        ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>
        Dim dtSnoSummary As DataTable
        Try
            If strparam = "" Then
                Return ""
            End If

            strretval = ""

            Dim intj As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0

            Dim strTraNo() As String = strparam.Split("^")

            strparam = strTraNo(0)
            Guidid = strTraNo(2)
            dt = CType(HttpContext.Current.Session("SessSO" & "_" & Guidid), System.Data.DataTable)
            intAgainst = dbac.fn_StrRetVal(strparam, "Against")
            intExecutiveID = dbac.fn_StrRetVal(strparam, "SalesExecutiveID")
            intProcessExecutiveID = dbac.fn_StrRetVal(strparam, "SalesProcessExecutiveID")
            bolIsApproved = dbac.fn_StrRetVal(strparam, "IsApproved")
            intInchargeExecutiveID = dbac.fn_StrRetVal(strparam, "IdeatecInchargeID")
            intGSTBillType = dbac.fn_StrRetVal(strparam, "GSTBillType")

            'For intj = 0 To dt.Rows.Count - 1
            '    totalqty += CType(dt.Rows(intj)("Qty"), Double)
            '    totalamt += CType(dt.Rows(intj)("Qty"), Double) * CType(dt.Rows(intj)("Rate"), Double)
            'Next

            ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
            If (Not HttpContext.Current.Session("SessSO" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(intj)("Qty")
                    If intGSTBillType <> 1 And intGSTBillType <> 3 And intGSTBillType <> 5 Then
                        totalamt += dt.Rows(intj)("Amount")
                    End If
                Next
            End If

            Dim dttax As System.Data.DataTable
            dttax = CType(HttpContext.Current.Session("SOTax" & "_" & Guidid), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            If (Not dttax Is Nothing) Then
                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U'")
                For j = 0 To Dvaq.Length - 1
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        totaltaxamt += Dvaq(j)("Amount")
                    Else
                        totaltaxamt = 0
                    End If

                    If (Dvaq(j)("TaxTypeID") <> 3) Then
                        totalamt += Dvaq(j)("Ass.Value")
                    End If
                Next
            End If

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("SO_OthCharge" & "_" & Guidid), System.Data.DataTable)
            Dim dvOther() As Data.DataRow
            dvOther = dbac.fn_UpdateDetail_Dt_X(dtother)

            Dim dbltotothamt As Double, dblTaxOtherCharge As Double = 0, dblNonTaxabletotothamt As Double = 0

            If (Not HttpContext.Current.Session("SO_OthCharge" & "_" & Guidid) Is Nothing) Then
                dvOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
                For intj = 0 To dvOther.Length - 1
                    Dim strTaxableID() As String = dvOther(intj)("OtherCharges_Id").ToString.Split("/")
                    If CDbl(dvOther(intj)("TaxPercent")) <> "0" Or CDbl(dvOther(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxOtherCharge += Format(CDbl(dvOther(intj)("OtherAmount")), "F")
                    End If
                    If dvOther(intj)("OtherAmount") <> 0 Then
                        dbltotothamt += CDbl(dvOther(intj)("OtherAmount"))
                    End If
                    If CDbl(dvOther(intj)("TaxPercent")) = "0" Or CDbl(dvOther(intj)("TaxPercent")) = "0.00" Then
                        dblNonTaxabletotothamt += CDbl(dvOther(intj)("OtherAmount"))
                    End If
                Next
            End If

            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", Format(totalamt - dblTaxOtherCharge, "F"))
            Else
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", Format(totalamt, "F"))
            End If
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(dblNonTaxabletotothamt + totalamt + totaltaxamt, "F"))
            Else
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format((totalamt + dbltotothamt), "F"))
            End If

            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", totaltaxamt)
            ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>


            strparam = strparam.Replace("totqty", totalqty)
            'strparam = strparam.Replace("totamt", totalamt)
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", DateTime.Now)
            'strparam = strparam.Replace("BID", 1)

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            '  ardata.Add(strparam)
            'arsql.Add("SP_00422_IU_tmSalesOrder")

            strResult = dbac.fn_sp_ExecuteScalar("SP_00422_IU_tmSalesOrder", strparam)
            Dim astrResult() As String = strResult.Split(":")
            lngSOID = CInt(astrResult(0))
            strretval = strResult

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0
            Dim amttottax As Decimal = 0
            Dim inti As Int16
            Dim Dv As New Data.DataView
            Dv = dt.DefaultView
            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("Rate")) <= 0 Then
                    strError &= "Part Number " & dt.Rows(inti)("PartNumber") & " Rate Should be > 0 " & Chr(13)
                End If
            Next
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESORDER, "", "", 1, strError)
                Return strError
            End If

            If totalqty <= 0 Then
                strretval1 = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval1 <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESORDER, "", "", 1, strretval1)
                Return strretval1
            End If

            For inti = 0 To dt.Rows.Count - 1
                ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    amttottax = (dt.Rows(inti)("Rate") * dt.Rows(inti)("Qty") / 100) * dt.Rows(inti)("TaxPercent")
                Else
                    amttottax = 0
                End If
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    If (totalamt - dblTaxOtherCharge) <> 0 Then
                        amtitm = dt.Rows(inti)("Amount") + ((dt.Rows(inti)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge)) + amttottax
                        amtoth = ((dt.Rows(inti)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge))
                    End If
                Else
                    If totalamt <> 0 Then
                        amtitm = dt.Rows(inti)("Amount") + ((dt.Rows(inti)("Amount") * dbltotothamt) / totalamt) + amttottax
                        amtoth = ((dt.Rows(inti)("Amount") * dbltotothamt) / totalamt)
                    End If
                End If
                ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>

                If intAgainst = 1 Then
                    STRDATA = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSOID, 1)
                    '  STRDATA = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                    STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("SODetailId"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1) ''Changed for GST
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dt.Rows(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("UOMId"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("FixedRate"), 1)
                    STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("IDisPer"), 1)
                    STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("CDisPer"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("ItemDescription"), 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)

                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("TaxID"), 1)

                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((dt.Rows(inti)("Rate") * dt.Rows(inti)("Qty")) / 100) * dt.Rows(inti)("TaxPercent"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "0", 0)
                    End If
                    ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>
                Else
                    STRDATA = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSOID, 1)
                    '    STRDATA = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                    STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("SODetailId"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, dt.Rows(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("UOMId"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("FixedRate"), 1)
                    STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("IDisPer"), 1)
                    STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("CDisPer"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("ItemDescription"), 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("ID"), 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("Item_DetailId_id"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)

                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("TaxID"), 1)

                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((dt.Rows(inti)("Rate") * dt.Rows(inti)("Qty")) / 100) * dt.Rows(inti)("TaxPercent"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "0", 0)
                    End If
                End If
                ' ardata.Add(STRDATA)
                ' arsql.Add("SP_00423_IU_txSalesOrder")

                strResult = dbac.fn_sp_ExecuteScalar("SP_00423_IU_txSalesOrder", STRDATA)

                Dim lngSODetailID As Long
                lngSODetailID = Val(strResult)

                If (Not HttpContext.Current.Session("SessConsolidateItemsPop" & "_" & Guidid) Is Nothing) Then
                    Dim dtPop As DataTable
                    dtPop = HttpContext.Current.Session("SessConsolidateItemsPop" & "_" & Guidid)
                    For intj = 0 To dtPop.Rows.Count - 1
                        If (dtPop.Rows(intj)("ItemDetailID") = dt.Rows(inti)("ItemId")) And (dtPop.Rows(intj)("QuotationDetailID") = dt.Rows(inti)("Item_DetailId_id")) Then
                            STRDATA = dbac.fn_concat("ConsolidateItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPop.Rows(intj)("ConsolidateItemID"), 1)
                            '  STRDATA &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                            STRDATA &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSOID, 1)

                            '  STRDATA &= dbac.fn_concat("VoucherDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                            STRDATA &= dbac.fn_concat("VoucherDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSODetailID, 1)

                            If intAgainst = 1 Then
                                STRDATA &= dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                                STRDATA &= dbac.fn_concat("QuotationDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                            Else
                                STRDATA &= dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPop.Rows(intj)("QuotationID"), 1)
                                STRDATA &= dbac.fn_concat("QuotationDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPop.Rows(intj)("QuotationDetailID"), 1)
                            End If
                            STRDATA &= dbac.fn_concat("ItemDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPop.Rows(intj)("ItemDetailID"), 1)
                            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPop.Rows(intj)("ItemId"), 1)
                            STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dtPop.Rows(intj)("Qty"), 1)
                            STRDATA &= dbac.fn_concat("UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPop.Rows(intj)("UOMId"), 1)
                            STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESORDER, 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_00424_IU_txSalesOrder_ConsolidateItems", STRDATA)
                            ' ardata.Add(STRDATA)
                            ' arsql.Add("USP_00424_IU_txSalesOrder_ConsolidateItems")
                        End If
                    Next
                End If

            Next
            '    strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(arsql, arsqlDET, ardata, ardataDET, "Salesorder", dtSnoSummary)
            If strretval.IndexOf(":") >= 1 Then
                strTraIDNOSplit = strretval.Split(":")
                lngSOID = strTraIDNOSplit(0)
            End If
            'dbac.OpenDatabase()
            'dbac.BeginDBTransaction()

            ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
            If (Not dttax Is Nothing) Then
                For i = 0 To dttax.Rows.Count - 1
                    If dttax.Rows(i)("ICURRENT_AMD") <> "D" Then
                        STRDATA = dbac.fn_concat("SaleOrderTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSOID, 1)
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttax.Rows(i)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Ass.Value"), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Amount"), 1)
                        STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("TaxTypeID"), 0)

                        'ardata.Add(ST_50122_IU_SaleOrderTax")RDATA)
                        'arsql.Add("USP
                        strResult = dbac.fn_sp_ExecuteScalar("USP_50122_IU_SaleOrderTax", STRDATA)
                    End If
                Next
            End If

            If Not dtother Is Nothing Then
                For intj = 0 To dvOther.Length - 1
                    STRDATA = dbac.fn_concat("SaleOrderOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSOID, 1)
                    Dim strOtherID() As String = dvOther(intj)("OtherCharges_Id").ToString.Split("/")
                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strOtherID(0), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dvOther(intj)("OtherAmount"), 1)
                    Dim strOtherTaxID() As String = dvOther(intj)("Tax_Id").ToString.Split("/")
                    If strOtherTaxID(0) <> "-1" Then
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                    Else
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    End If
                    dblOtherTaxValue = 0
                    'If strOtherTaxID(0) <> "-1" Then
                    '    dblOtherTaxValue = Format((dvOther(intj)("OtherAmount") / 100) * dvOther(intj)("TaxPercent"), "F")
                    'End If
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        If strOtherTaxID(0) <> "-1" Then
                            dblOtherTaxValue = Format((dvOther(intj)("OtherAmount") / 100) * dvOther(intj)("TaxPercent"), "F")
                        End If
                    Else
                        dblOtherTaxValue = 0
                    End If

                    'If intGSTBillType = 1 Then
                    STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                    'Else
                    'STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 0)
                    'End If
                    'ardata.Add(STRDATA)
                    'arsql.Add("USP_50121_IU_SalesOrderOther")
                    strResult = dbac.fn_sp_ExecuteScalar("USP_50121_IU_SalesOrderOther", STRDATA)
                Next
            End If
            ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>

            'strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)


            If strretval.IndexOf(":") >= 1 Then

                Dim strDBResult As String

                Dim dtCollectionPlan As New DataTable
                dtCollectionPlan = HttpContext.Current.Session("SOdtCollectionPlan" & "_" & Guidid)
                If Not dtCollectionPlan Is Nothing Then
                    If dtCollectionPlan.Rows.Count > 0 Then
                        For rowi As Integer = 0 To dtCollectionPlan.Rows.Count - 1
                            strparam = ""
                            'dbac.sb_dbConnection()
                            If dtCollectionPlan.Rows(rowi)("Mode") = "I" Then

                                strparam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraIDNOSplit(0), 1)
                                strparam &= dbac.fn_concat("CollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanID"), 1)
                                strparam &= dbac.fn_concat("CollectionType", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionType"), 1)
                                strparam &= dbac.fn_concat("CollectionPlanCovering", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanCoveringID"), 1)
                                strparam &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(IsDBNull(dtCollectionPlan.Rows(rowi)("CollectionPercent")), "", dtCollectionPlan.Rows(rowi)("CollectionPercent")), 1)
                                strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("Amount"), 0)
                                strDBResult = dbac.fn_sp_ExecuteScalar("USP_50073_I_txSaleOrder_CollectionPlan", strparam)


                            End If
                            If Not Val(strDBResult) > 0 Then
                                dbac.RollbackDBTransaction()
                                Return strDBResult
                            End If
                        Next
                    End If
                End If

                dbac.CommitDBTransaction()




                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)

                ' Sales Order made from an uploaded file: attach the file, mark it used, remember item links.
                ' Best effort after the commit: it never changes the save result.
                Try
                    SOUploadAutoFill.AfterSave(Guidid, CInt(Val(strTraIDNOSplit(0))), CInt(Val(dbac.fn_StrRetVal(strparam, "CustomerID"))))
                Catch
                End Try

                If bolIsApproved Then
                    shrEMailAdd = GetMailID(intExecutiveID)
                    shrProExecEMailAdd = GetMailID(intProcessExecutiveID)
                    shrCCMailAdd = GetMailID(intInchargeExecutiveID)

                    If shrProExecEMailAdd <> "" Then
                        If shrEMailAdd <> "" Then
                            If shrProExecEMailAdd <> shrEMailAdd Then
                                shrEMailAdd = shrEMailAdd + "," + shrProExecEMailAdd
                            End If
                        Else
                            shrEMailAdd = shrProExecEMailAdd
                        End If
                    End If

                    If shrEMailAdd.Trim = "" And shrProExecEMailAdd.Trim = "" Then
                        strretval = strretval & "^" & "4"
                    Else
                        CreatePDF(strTraIDNOSplit(0), strTraNo(1))
                    End If
                End If

                sb_SessClear()

            End If

            Return strretval

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            Dim dt As System.Data.DataTable
            dt = CType(HttpContext.Current.Session("SessSO" & "_" & Guidid), System.Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            HttpContext.Current.Session("SessSO" & "_" & Guidid) = dt

            Dim dtOth As System.Data.DataTable
            dtOth = CType(HttpContext.Current.Session("SO_OthCharge" & "_" & Guidid), System.Data.DataTable)
            dtOth.Rows.Clear()
            dtOth.AcceptChanges()
            HttpContext.Current.Session("SO_OthCharge" & "_" & Guidid) = dtOth

            Dim dtCons As System.Data.DataTable
            dtCons = CType(HttpContext.Current.Session("SessConsolidateItemsPop" & "_" & Guidid), System.Data.DataTable)
            dtCons.Rows.Clear()
            dtCons.AcceptChanges()
            HttpContext.Current.Session("SessConsolidateItemsPop" & "_" & Guidid) = dtCons

            Dim dtConsI As System.Data.DataTable
            dtConsI = CType(HttpContext.Current.Session("SessConsolidateItemDetails" & "_" & Guidid), System.Data.DataTable)
            dtConsI.Rows.Clear()
            dtConsI.AcceptChanges()
            HttpContext.Current.Session("SessConsolidateItemDetails" & "_" & Guidid) = dtConsI

            sb_SessClear()

            Return "1"
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            strReturn = (dbac.fn_sp_Execute("SP_00427_D_SalesOrder", strparam))
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SalesOrderID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraID, strTraNo(1), 3)
                Return strReturn
            End If

            sb_SessClear()
        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim ds As New Data.DataSet
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim inti As Integer
        Dim strError As String = ""
        'Dim strretval As String = ""
        Dim intAgainst As Integer
        Dim strTraNo() As String = strparam.Split("^")
        Dim intExecutiveID As Integer
        Dim intProcessExecutiveID As Integer
        Dim bolIsApproved As Boolean
        Dim intInchargeExecutiveID As Integer
        Dim strDBResult As String = ""
        '  Threading.Thread.Sleep(5000)

        ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
        Dim dblOtherTaxValue As Double = 0
        Dim intGST As Integer
        Dim intGSTBillType As Integer
        ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>
        strparam = strTraNo(0)
        Dim dtSnoSummary As DataTable
        Try
            If strparam = "" Then
                Return ""
            End If
            Guidid = strTraNo(3)
            strretval = ""

            intAgainst = dbac.fn_StrRetVal(strparam, "Against")
            intExecutiveID = dbac.fn_StrRetVal(strparam, "SalesExecutiveID")
            intProcessExecutiveID = dbac.fn_StrRetVal(strparam, "SalesProcessExecutiveID")
            bolIsApproved = dbac.fn_StrRetVal(strparam, "IsApproved")
            intInchargeExecutiveID = dbac.fn_StrRetVal(strparam, "IdeatecInchargeID")


            ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
            intGST = dbac.fn_StrRetVal(strparam, "isGST")
            intGSTBillType = dbac.fn_StrRetVal(strparam, "GStBillType")
            ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>


            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "SaleOrderID")
            dt = CType(HttpContext.Current.Session("SessSO" & "_" & Guidid), System.Data.DataTable)
            Dim POID = Split(strparam, "~")
            STRDATA = POID(0)
            STRDATA &= "~"
            'arsql.Add("sp_00426_S_ChkSaledelivery", POID(0))

            ds = dbac.fn_sp_DataSet("sp_00426_S_ChkSaledelivery", POID(0))
            Dim strerrmsg As String = ""
            Dim Dv_base, dv_sub As Data.DataView

            Dv_base = dbac.fn_UpdateDetail(dt)

            dv_sub = ds.Tables(0).DefaultView
            Dim IntItemcount As Int16 = 0
            For inti = 0 To Dv_base.Count - 1
                dv_sub.RowFilter = "SaleOrderDetailID=" & Dv_base(inti)("SODetailId")
                If dv_sub.Count > 0 Then
                    If CDbl(Dv_base(inti)("Qty")) < CDbl(dv_sub(0)("Quantity_Delivered")) Then
                        ' strerrmsg &= Dv_base(0)("PartNumber") & ">=" & dv_sub(0)("Quantity_Delivered") & ","
                        strerrmsg &= "Qty for " & Dv_base(inti)("Item") & " should  be >= " & dv_sub(0)("Quantity_Delivered") & ","
                        IntItemcount = IntItemcount + 1
                    End If
                End If
            Next

            If (IntItemcount > 0) Then
                strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraID, strTraNo(1), 2, strerrmsg)
                Return strerrmsg
            End If

            Dim Itemcount As Integer = 0
            strerrmsg = ""
            For inti = 0 To Dv_base.Count - 1
                If IsDBNull(Dv_base(inti)("PIQty")) = True Then
                    Dv_base(inti)("PIQty") = 0
                End If
                If CDbl(Dv_base(inti)("Qty")) < CDbl(Dv_base(inti)("PIQty")) Then
                    strerrmsg &= "Qty for " & Dv_base(inti)("Item") & " should  be >= " & Dv_base(inti)("PIQty") & ","
                    Itemcount = Itemcount + 1
                End If
                If CDbl(Dv_base(inti)("Qty")) < CDbl(Dv_base(inti)("PIQty")) Then
                    strerrmsg &= "Qty for " & Dv_base(inti)("Item") & " should  be >= " & Dv_base(inti)("PIQty") & ","
                    Itemcount = Itemcount + 1
                End If
            Next

            If (Itemcount > 0) Then
                strerrmsg = strerrmsg.Substring(0, strerrmsg.Length - 1)
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraID, strTraNo(1), 2, strerrmsg)
                Return strerrmsg
            End If

            'Dim strret As String = ""
            'strret = dbac.fn_sp_Execute(arsql, ardata)

            Dim intj As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim totaltaxamt As Double = 0 '''''--------@ FOR GST CALC-------
            dt = CType(HttpContext.Current.Session("SessSO" & "_" & Guidid), System.Data.DataTable)

            If (Not HttpContext.Current.Session("SessSO" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To dt.Rows.Count - 1
                    totalqty += dt.Rows(intj)("Qty")
                    If intGSTBillType <> 1 And intGSTBillType <> 3 And intGSTBillType <> 5 Then
                        totalamt += dt.Rows(intj)("Amount")
                    End If
                Next
            End If

            Dim dttax As System.Data.DataTable
            dttax = CType(HttpContext.Current.Session("SOTax" & "_" & Guidid), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            If (Not dttax Is Nothing) Then
                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U'")
                For j = 0 To Dvaq.Length - 1
                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        totaltaxamt += Dvaq(j)("Amount")
                    Else
                        totaltaxamt = 0
                    End If

                    If (Dvaq(j)("TaxTypeID") <> 3) Then
                        totalamt += Dvaq(j)("Ass.Value")
                    End If
                Next
            End If

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("SO_OthCharge" & "_" & Guidid), System.Data.DataTable)
            Dim dvOther() As Data.DataRow

            Dim dbltotothamt As Double, dblTaxOtherCharge As Double = 0, dblNonTaxabletotothamt As Double = 0

            If (Not HttpContext.Current.Session("SO_OthCharge" & "_" & Guidid) Is Nothing) Then
                dvOther = dbac.fn_UpdateDetail_Dt_DX(dtother)
                For intj = 0 To dvOther.Length - 1
                    Dim strTaxableID() As String = dvOther(intj)("OtherCharges_Id").ToString.Split("/")
                    If CDbl(dvOther(intj)("TaxPercent")) <> "0" Or CDbl(dvOther(intj)("TaxPercent")) <> "0.00" Then
                        dblTaxOtherCharge += Format(CDbl(dvOther(intj)("OtherAmount")), "F")
                    End If
                    If dvOther(intj)("OtherAmount") <> 0 Then
                        dbltotothamt += CDbl(dvOther(intj)("OtherAmount"))
                    End If
                    If CDbl(dvOther(intj)("TaxPercent")) = "0" Or CDbl(dvOther(intj)("TaxPercent")) = "0.00" Then
                        dblNonTaxabletotothamt += CDbl(dvOther(intj)("OtherAmount"))
                    End If
                Next
            End If

            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", Format(totalamt - dblTaxOtherCharge, "F"))
            Else
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", Format(totalamt, "F"))
            End If
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(dblNonTaxabletotothamt + totalamt + totaltaxamt, "F"))
            Else
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format((totalamt + dbltotothamt), "F"))
            End If

            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", totaltaxamt)


            strparam = strparam.Replace("totqty", totalqty)
            strparam = strparam.Replace("totamt", totalamt)
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            ' strparam = strparam.Replace("BID", 1)
            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", DateTime.Now)

            'ardata.Add(strparam)
            'arsql.Add("SP_00422_IU_tmSalesOrder")

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            'updatedelete

            Dim strparamdel As String
            Dim str
            strparamdel = CType(HttpContext.Current.Session("SessSOID" & "_" & Guidid), String)

            If (Not HttpContext.Current.Session("SessSOID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessSOID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For inti = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(inti), 0)
                        'ardata.Add(strparamdel)
                        'arsql.Add("SP_00427_D_ItemSalesOrder")
                        strDBResult = dbac.fn_sp_ExecuteScalar("SP_00427_D_ItemSalesOrder", strparamdel)
                    Next
                End If
            End If

            ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
            If (Not HttpContext.Current.Session("SO_OthChargeID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SO_OthChargeID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For inti = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("SaleOrderOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(inti), 0)
                        'ardata.Add(strparamdel)
                        'arsql.Add("USP_50123_D_SaleOrderOther")
                        strDBResult = dbac.fn_sp_ExecuteScalar("USP_50123_D_SaleOrderOther", strparamdel)
                    Next
                End If
            End If

            Dim Dvaqt() As Data.DataRow
            Dim DvTax() As Data.DataRow

            If Not HttpContext.Current.Session("SOTax" & "_" & Guidid) Is Nothing Then

                dttax = CType(HttpContext.Current.Session("SOTax" & "_" & Guidid), System.Data.DataTable)


                DvTax = dttax.Select("ICURRENT_AMD='D' AND SaleOrderTaxID<>0")

                For i = 0 To DvTax.Length - 1
                    STRDATA = dbac.fn_concat("SaleOrderTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvTax(i)("SaleOrderTaxID"), 0)
                    'ardata.Add(STRDATA)
                    'arsql.Add("USP_50123_D_SaleOrderTax")
                    strDBResult = dbac.fn_sp_ExecuteScalar("USP_50123_D_SaleOrderTax", STRDATA)
                Next
            End If

            ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>


            Dim strparamconsdel As String
            Dim strcons
            strparamconsdel = CType(HttpContext.Current.Session("SessConsolidateItemDetailsID" & "_" & Guidid), String)

            If (Not HttpContext.Current.Session("SessConsolidateItemDetailsID" & "_" & Guidid) Is Nothing) Then
                strparamconsdel = CType(HttpContext.Current.Session("SessConsolidateItemDetailsID" & "_" & Guidid), String)
                If strparamconsdel.Trim <> "" Then
                    strcons = strparamconsdel.Split(",")
                    For inti = 0 To UBound(strcons)
                        strparamconsdel = dbac.fn_concat("ConsolidateItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strcons(inti), 0)
                        'ardata.Add(strparamconsdel)
                        'arsql.Add("USP_00425_D_ConsolidateItemSalesOrder")
                        strDBResult = dbac.fn_sp_ExecuteScalar("USP_00425_D_ConsolidateItemSalesOrder", strparamconsdel)
                    Next
                End If
            End If

            'updatedelete

            strResult = dbac.fn_sp_ExecuteScalar("SP_00422_IU_tmSalesOrder", strparam)
            lngSOID = strResult
            strretval = strResult
            ' Dim POID = Split(strparam, "~")
            'Dim i As Int16

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0
            Dim amttottax As Decimal = 0
            Dim Dv() As Data.DataRow
            Dv = dbac.fn_UpdateDetail_Dt_DX(dt)
            For inti = 0 To Dv.Length - 1
                If CDbl(Dv(inti)("Rate")) <= 0 Then
                    strError &= "Part Number " & Dv(inti)("PartNumber") & "Rate Should be > 0 " & Chr(13)
                End If
            Next
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraID, strTraNo(1), 2, strError)
                dbac.RollbackDBTransaction()
                Return strError
            End If

            If totalqty <= 0 Then
                strretval1 = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval1 <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraID, strTraNo(1), 2, strretval1)
                dbac.RollbackDBTransaction()
                Return strretval1
            End If

            For inti = 0 To Dv.Length - 1

                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    amttottax = (dt.Rows(inti)("Rate") * dt.Rows(inti)("Qty") / 100) * dt.Rows(inti)("TaxPercent")
                Else
                    amttottax = 0
                End If
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    If (totalamt - dblTaxOtherCharge) <> 0 Then
                        amtitm = dt.Rows(inti)("Amount") + ((dt.Rows(inti)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge)) + amttottax
                        amtoth = ((dt.Rows(inti)("Amount") * dbltotothamt) / (totalamt - dblTaxOtherCharge))
                    End If
                Else
                    If totalamt <> 0 Then
                        amtitm = dt.Rows(inti)("Amount") + ((dt.Rows(inti)("Amount") * dbltotothamt) / totalamt) + amttottax
                        amtoth = ((dt.Rows(inti)("Amount") * dbltotothamt) / totalamt)
                    End If
                End If

                If intAgainst = 1 Then
                    STRDATA = POID(0)
                    STRDATA &= "~"
                    STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("SODetailId"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("UOMId"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("FixedRate"), 1)
                    STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("IDisPer"), 1)
                    STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("CDisPer"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(inti)("ItemDescription"), 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)

                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(inti)("TaxID"), 1)

                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(inti)("Rate") * Dv(inti)("Qty")) / 100) * Dv(inti)("TaxPercent"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "0", 0)
                    End If
                Else
                    STRDATA = POID(0)
                    STRDATA &= "~"
                    STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("SODetailId"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(inti)("RateType"), 1)
                    STRDATA &= dbac.fn_concat("Trans_UOMId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("UOMId"), 1)
                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("FixedRate"), 1)
                    STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("IDisPer"), 1)
                    STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("CDisPer"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(inti)("ItemDescription"), 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("ID"), 1)
                    STRDATA &= dbac.fn_concat("ProformaInvoiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("Item_DetailId_id"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)

                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(inti)("TaxID"), 1)

                    If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(inti)("Rate") * Dv(inti)("Qty")) / 100) * Dv(inti)("TaxPercent"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, "0", 0)
                    End If
                End If

                'ardata.Add(STRDATA)
                'arsql.Add("SP_00423_IU_txSalesOrder")

                strResult = dbac.fn_sp_ExecuteScalar("SP_00423_IU_txSalesOrder", STRDATA)
                If Not IsNumeric(strResult) Then
                    dbac.RollbackDBTransaction()
                    Return strResult
                End If
                Dim lngSODetailID As Long
                lngSODetailID = Val(strResult)

                If (Not HttpContext.Current.Session("SessConsolidateItemsPop" & "_" & Guidid) Is Nothing) Then
                    Dim dtPop As DataTable
                    dtPop = HttpContext.Current.Session("SessConsolidateItemsPop" & "_" & Guidid)
                    For intj = 0 To dtPop.Rows.Count - 1
                        If (dtPop.Rows(intj)("ItemDetailID") = dt.Rows(inti)("ItemId")) And (dtPop.Rows(intj)("QuotationDetailID") = dt.Rows(inti)("Item_DetailId_id")) Then
                            STRDATA = dbac.fn_concat("ConsolidateItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPop.Rows(intj)("ConsolidateItemID"), 1)
                            STRDATA &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSOID, 1)
                            If dtPop.Rows(intj)("VoucherDetailID") = "0" Then
                                STRDATA &= dbac.fn_concat("VoucherDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngSODetailID, 1)
                            Else
                                STRDATA &= dbac.fn_concat("VoucherDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPop.Rows(intj)("VoucherDetailID"), 1)
                            End If

                            If intAgainst = 1 Then
                                STRDATA &= dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                                STRDATA &= dbac.fn_concat("QuotationDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                            Else
                                STRDATA &= dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPop.Rows(intj)("QuotationID"), 1)
                                STRDATA &= dbac.fn_concat("QuotationDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtPop.Rows(intj)("QuotationDetailID"), 1)
                            End If
                            STRDATA &= dbac.fn_concat("ItemDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPop.Rows(intj)("ItemDetailID"), 1)
                            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPop.Rows(intj)("ItemId"), 1)
                            STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dtPop.Rows(intj)("Qty"), 1)
                            STRDATA &= dbac.fn_concat("UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtPop.Rows(intj)("UOMId"), 1)
                            STRDATA &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALESORDER, 0)
                            strResult = dbac.fn_sp_ExecuteScalar("USP_00424_IU_txSalesOrder_ConsolidateItems", STRDATA)
                        End If
                    Next
                End If

            Next

            'strretval = dbac.fn_sp_Execute(arsql, ardata)

            ''''<<<------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------
            If (Not dttax Is Nothing) Then
                For i = 0 To dttax.Rows.Count - 1
                    STRDATA = dbac.fn_concat("SaleOrderTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttax.Rows(i)("SaleOrderTaxID"), 1)
                    STRDATA &= POID(0) & "~"
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttax.Rows(i)("TaxID"), 1)
                    STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("%"), 1)
                    STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Ass.Value"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("TaxTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("TaxTypeID"), 0)

                    'ardata.Add(STRDATA)
                    'arsql.Add("USP_50122_IU_SaleOrderTax")
                    strResult = dbac.fn_sp_ExecuteScalar("USP_50122_IU_SaleOrderTax", STRDATA)
                Next
            End If

            For intj = 0 To dvOther.Length - 1
                STRDATA = dbac.fn_concat("SaleOrderOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dvOther(intj)("SaleOrderOtherID"), 1)
                STRDATA &= POID(0) & "~"
                Dim strOtherID() As String = dvOther(intj)("OtherCharges_Id").ToString.Split("/")
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strOtherID(0), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dvOther(intj)("OtherAmount"), 1)
                Dim strOtherTaxID() As String = dvOther(intj)("Tax_Id").ToString.Split("/")
                If strOtherTaxID(0) <> "-1" Then
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strOtherTaxID(0), 1)
                Else
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                End If
                dblOtherTaxValue = 0
                If strOtherTaxID(0) <> "-1" Then
                    dblOtherTaxValue = Format((dvOther(intj)("OtherAmount") / 100) * dvOther(intj)("TaxPercent"), "F")
                End If
                If intGSTBillType = 1 Or intGSTBillType = 3 Or intGSTBillType = 5 Then
                    STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblOtherTaxValue, 0)
                Else
                    STRDATA &= dbac.fn_concat("TaxAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 0)
                End If
                'ardata.Add(STRDATA)
                'arsql.Add("USP_50121_IU_SalesOrderOther")
                strResult = dbac.fn_sp_ExecuteScalar("USP_50121_IU_SalesOrderOther", STRDATA)

                If Not String.IsNullOrEmpty(strResult) Then
                    If strResult.Contains("Already Exists") Then
                        dbac.RollbackDBTransaction()
                        Return strResult
                    End If
                End If

            Next
            ''''------VIGNESH @ 06-SEP-2024 - FOR GST CALCULATION------>>>

            If strretval >= 1 Then

                Dim dtCollectionPlan As New DataTable
                'Dim strDBResult As String
                dtCollectionPlan = HttpContext.Current.Session("SOdtCollectionPlan" & "_" & Guidid)
                If Not dtCollectionPlan Is Nothing Then
                    If dtCollectionPlan.Rows.Count > 0 Then
                        For rowi As Integer = 0 To dtCollectionPlan.Rows.Count - 1
                            strparam = ""
                            If dtCollectionPlan.Rows(rowi)("Mode") = "I" Then
                                strparam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 1)
                                strparam &= dbac.fn_concat("CollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanID"), 1)
                                strparam &= dbac.fn_concat("CollectionType", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionType"), 1)
                                strparam &= dbac.fn_concat("CollectionPlanCovering", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanCoveringID"), 1)
                                strparam &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, IIf(IsDBNull(dtCollectionPlan.Rows(rowi)("CollectionPercent")), "", dtCollectionPlan.Rows(rowi)("CollectionPercent")), 1)
                                strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("Amount"), 0)
                                strDBResult = dbac.fn_sp_ExecuteScalar("USP_50073_I_txSaleOrder_CollectionPlan", strparam)

                            End If

                            If dtCollectionPlan.Rows(rowi)("Mode") = "U" Then
                                strparam &= dbac.fn_concat("SaleOrderCollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("SaleOrderCollectionPlanID"), 1)
                                strparam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTraID, 1)
                                strparam &= dbac.fn_concat("CollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanID"), 1)
                                strparam &= dbac.fn_concat("CollectionType", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionType"), 1)
                                strparam &= dbac.fn_concat("CollectionPlanCovering", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtCollectionPlan.Rows(rowi)("CollectionPlanCoveringID"), 1)
                                strparam &= dbac.fn_concat("CollectionPercent", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("CollectionPercent"), 1)
                                strparam &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtCollectionPlan.Rows(rowi)("Amount"), 0)
                                strDBResult = dbac.fn_sp_ExecuteScalar("USP_50074_U_txSaleOrder_CollectionPlan", strparam)
                            End If

                            If Not Val(strDBResult) > 0 Then
                                dbac.RollbackDBTransaction()
                                Return strDBResult
                            End If
                        Next
                    End If
                End If


                If Not HttpContext.Current.Session("SODelCollectionPlantable" & "_" & Guidid) Is Nothing Then
                    Dim delCollectionPlan As String = ""
                    delCollectionPlan = HttpContext.Current.Session("SODelCollectionPlantable" & "_" & Guidid)
                    Dim IntSplit As Integer
                    Dim SplitStr() As String
                    SplitStr = delCollectionPlan.Split(",")
                    For IntSplit = 0 To SplitStr.Length - 1
                        strparam = ""
                        strparam &= dbac.fn_concat("SaleOrderCollectionPlanID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SplitStr(IntSplit), 0)
                        strDBResult = dbac.fn_sp_ExecuteScalar("USP_50075_D_txSaleOrder_CollectionPlan", strparam)
                    Next

                End If

                dbac.CommitDBTransaction()

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.SALESORDER, strTraID, strTraNo(1), 2)

                If bolIsApproved Then

                    shrEMailAdd = GetMailID(intExecutiveID)
                    shrProExecEMailAdd = GetMailID(intProcessExecutiveID)
                    shrCCMailAdd = GetMailID(intInchargeExecutiveID)

                    If shrProExecEMailAdd <> "" Then
                        If shrEMailAdd <> "" Then
                            If shrProExecEMailAdd <> shrEMailAdd Then
                                shrEMailAdd = shrEMailAdd + "," + shrProExecEMailAdd
                            End If
                        Else
                            shrEMailAdd = shrProExecEMailAdd
                        End If
                    End If

                    If shrEMailAdd.Trim = "" And shrProExecEMailAdd.Trim = "" Then
                        strretval = strretval & "^" & "4"
                    Else
                        CreatePDF(strTraID, strTraNo(2))
                    End If

                End If

                sb_SessClear()
            End If


            Return strretval

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
        'Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
        sb_SessClear()
    End Function
    Sub sb_SessClear()
        Try
            'HttpContext.Current.Session("SalesOrderflag") = Nothing
            HttpContext.Current.Session("SessSOID" & "_" & Guidid) = Nothing
            HttpContext.Current.Session("SO_OthChargeID" & "_" & Guidid) = Nothing
            HttpContext.Current.Session("SessConsolidateItemDetailsID" & "_" & Guidid) = Nothing
            If Not (Session("SessSO" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSO" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSO" & "_" & Guidid) = dt
            End If
            If Not (HttpContext.Current.Session("SO_OthCharge" & "_" & Guidid) Is Nothing) Then
                Dim dt As Data.DataTable
                dt = CType(Session("SO_OthCharge" & "_" & Guidid), Data.DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SO_OthCharge" & "_" & Guidid) = dt
            End If
            If Not (HttpContext.Current.Session("SessConsolidateItemsPop" & "_" & Guidid) Is Nothing) Then
                Dim dt As Data.DataTable
                dt = CType(Session("SessConsolidateItemsPop" & "_" & Guidid), Data.DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessConsolidateItemsPop" & "_" & Guidid) = dt
            End If
            If Not (HttpContext.Current.Session("SessConsolidateItemDetails" & "_" & Guidid) Is Nothing) Then
                Dim dtSOI As DataTable
                dtSOI = CType(Session("SessConsolidateItemDetails" & "_" & Guidid), DataTable)
                dtSOI.Rows.Clear()
                dtSOI.AcceptChanges()
                Session("SessConsolidateItemDetails" & "_" & Guidid) = dtSOI
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub
    <WebMethod(EnableSession:=True)> _
     Public Function GetPartNumberList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_ItemSearch")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intItemID As Int16 = 0
            Dim dblItemRate As Double = 0
            Dim strUOMName As String = ""
            Dim intUOMID As Int16 = 0
            Dim intUOMScale As Int16 = 0
            Dim intRateType As Int16 = 0
            Dim intIsService As Int16
            Dim dbCustomerDiscount As Double
            Dim dbItemDiscount As Double
            Dim strItemDescription As String = ""
            Dim strItemCode As String
            Dim intConsolidatedItem As Integer
            Dim intTaxID As Integer
            Dim StrTaxPersent As String = ""

            strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)

            'ds = dbac.fn_sp_DataSet("sp_00421_S_ItemsDet", strParam)
            ds = dbac.fn_sp_DataSet("sp_00421_S_ItemsDet", strParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    Dim stritemsplit() As String = ds.Tables(0).Rows(0)("FixedRate").ToString.Split("$")
                    If stritemsplit.Length > 1 Then
                        dblItemRate = stritemsplit(0)
                    Else
                        dblItemRate = ds.Tables(0).Rows(0)("FixedRate")
                    End If
                    intRateType = ds.Tables(0).Rows(0)("RateType")
                    strUOMName = ds.Tables(0).Rows(0)("uomname")
                    intUOMID = ds.Tables(0).Rows(0)("uomid")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMSacle")
                    intIsService = ds.Tables(0).Rows(0)("IsService")
                    dbCustomerDiscount = ds.Tables(0).Rows(0)("CustomerDiscount")
                    dbItemDiscount = ds.Tables(0).Rows(0)("ItemDiscount")
                    strItemDescription = ds.Tables(0).Rows(0)("ItemDescription")
                    strItemCode = ds.Tables(0).Rows(0)("PartNumber")
                    intConsolidatedItem = ds.Tables(0).Rows(0)("isConsolidatedItem")
                    intTaxID = ds.Tables(0).Rows(0)("TaxID")
                    StrTaxPersent = ds.Tables(0).Rows(0)("TaxPercent")
                End If
            End If

            'Dim dt As New DataTable
            'dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails"), DataTable)
            'If Not (Session("SessConsolidateItemDetails") Is Nothing) Then
            '    dt = CType(Session("SessConsolidateItemDetails"), DataTable)
            '    dt.Rows.Clear()
            '    dt.AcceptChanges()
            '    Session("SessConsolidateItemDetails") = dt
            'End If

            retstring = strItem & "^" & intItemID & "^" & dblItemRate & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & intRateType & "^" & intIsService & "^" & dbCustomerDiscount & "^" & dbItemDiscount & "^" & strItemDescription & "^" & strItemCode & "^" & intConsolidatedItem & "^" & intTaxID & "^" & StrTaxPersent
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(enableSession:=True)> _
    Public Function GetCustomerAddress(ByVal strParam As String) As String
        Dim strAdd1 As String = ""
        Dim strAdd2 As String = ""
        Dim strCity As String = ""
        Dim strPincode As String = ""
        Dim intStateID As Integer
        Dim intGSTApplicable As Integer
        Dim intIdeatecInchargeID As Integer
        Dim strIdeatecIncharge As String
        Dim intGSTBillType As Integer
        Dim intCountryID As Integer

        Dim ds2 As New DataSet
        ds2 = dbac.fn_sp_DataSetTblNm("SP_02211_S_CustomerAddress", strParam, "CustAddress")
        If Not ds2 Is Nothing Then
            If ds2.Tables("CustAddress").Rows.Count > 0 Then
                strAdd1 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address1"))
                strAdd2 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address2"))
                strCity = RepNull(ds2.Tables("CustAddress").Rows(0)("City"))
                strPincode = RepNull(ds2.Tables("CustAddress").Rows(0)("Pincode"))
                intStateID = RepNull(ds2.Tables("CustAddress").Rows(0)("StateID"))
                intGSTApplicable = RepNull(ds2.Tables("CustAddress").Rows(0)("GSTApplicable"))
                intIdeatecInchargeID = RepNull(ds2.Tables("CustAddress").Rows(0)("IdeatecInchargeID"))
                strIdeatecIncharge = ds2.Tables("CustAddress").Rows(0)("IdeatecIncharge")
                intGSTBillType = RepNull(ds2.Tables("CustAddress").Rows(0)("GSTBillType"))
                intCountryID = RepNull(ds2.Tables("CustAddress").Rows(0)("CountryID"))
            End If
        End If
        Return strAdd1 & "^" & strAdd2 & "^" & strCity & "^" & strPincode & "^" & intStateID & "^" & intGSTApplicable & "^" & intIdeatecInchargeID & "^" & strIdeatecIncharge & "^" & intGSTBillType & "^" & intCountryID
    End Function
    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemList(ByVal searchtext As String, ByVal QuotID As Integer, ByVal hidid As Integer, ByVal Against As Integer) As String
        Try
            Dim ds As Data.DataSet
            'Dim astrData As New ArrayList
            'Dim astrSql As New ArrayList
            'Dim astrtblnm As New ArrayList
            'astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            'astrSql.Add("SP_10304_s_ItemName_PartNumber")
            'astrtblnm.Add("AG")
            'ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            'Dim cv As New ConvertDtToStr, ret As String
            'ret = cv.ConvertDtToStr(ds.Tables("ag"), "ItemName", "ItemID")
            'Return ret

            Dim strparam As String
            Dim strdata
            Dim strsplit() As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""

            'strsplit = no.Split("/")
            'strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
            'If strsplit.Length > 1 Then
            '    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
            'Else
            '    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            'End If
            'strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            'strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, customerid, 1)
            'strparam &= dbac.fn_concat("CurrentSOID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid, 1)
            'strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            If Against = 1 Then
                strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_10304_s_ItemName_PartNumber", strparam, "AG")
                If Not ds Is Nothing Then
                    ret = cv.ConvertDtToStr(ds.Tables("ag"), "ItemName", "ItemID")
                End If
            Else
                strparam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, QuotID, 1)
                strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
                strparam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_00440_S_QuotItems_ItemName", strparam, "ItemName")
                If Not ds Is Nothing Then
                    ret = cv.ConvertDtToStr(ds.Tables("ItemName"), "Item_DetailId", "Item_DetailId_id")
                End If
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
     Public Function GetExeData(ByVal searchtest As String) As String

        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1) & dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0))
        astrSql.Add("SP_00505_S_ExecutivesBranch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("AG"), "Name", "ExecutiveID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetQuotationNo(ByVal strParam As String, ByVal StrDate As Date, ByVal CustomerID As Integer, ByVal SaleOrderID As Integer) As String
        Try
            Dim dsQuotationNo As New DataSet
            Dim strQuotationparam As String = ""
            strQuotationparam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strParam, 1)
            strQuotationparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, HttpContext.Current.Session("finyear"), 1)
            strQuotationparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, StrDate, 1)
            strQuotationparam &= dbac.fn_concat("BranchId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchId"), 1)
            strQuotationparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustomerID, 1)
            strQuotationparam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, SaleOrderID, 0)

            dsQuotationNo = dbac.fn_sp_DataSetTblNm("SP_20364_S_ProformaInvoiceNO", strQuotationparam, "ProformaNo")

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(dsQuotationNo.Tables("ProformaNo"), "No", "QuotationID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Function GetPartNo(ByVal strParam As String, ByVal Proformainvoiceid As Integer, ByVal SaleOrderID As Integer) As String
        Try
            Dim dsItemCode As New DataSet
            Dim strNoparam As String = ""
            strNoparam = dbac.fn_concat("QuotationID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Proformainvoiceid, 1)
            strNoparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strParam, 1)
            strNoparam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, SaleOrderID, 0)
            dsItemCode = dbac.fn_sp_DataSetTblNm("SP_20365_S_ProformaInvoiceDetail", strNoparam, "ItemCode")

            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(dsItemCode.Tables("ItemCode"), "Item_DetailId", "Item_DetailId_id")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
 Public Function GetItemDetails(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intItemID As Int16 = 0
            Dim dblItemRate As Double = 0
            Dim strUOMName As String = ""
            Dim intUOMID As Int16 = 0
            Dim intUOMScale As Int16 = 0
            Dim intRateType As Int16 = 0
            Dim intIsService As Int16
            Dim intQty As Int16
            Dim dblcusdic As Double = 0
            Dim dblItemdis As Double = 0
            Dim strItemDes As String = ""
            Dim strItemCode As String
            Dim intConsolidatedItem As Integer
            Dim intTaxID As Integer
            Dim StrTaxPersent As String = ""

            strparam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)

            ds = dbac.fn_sp_DataSet("SP_20366_S_ItemsDet", strparam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    'Dim stritemsplit() As String = ds.Tables(0).Rows(0)("FixedRate").ToString.Split("$")
                    'If stritemsplit.Length > 1 Then
                    '    dblItemRate = stritemsplit(0)
                    'Else
                    '    dblItemRate = ds.Tables(0).Rows(0)("FixedRate")
                    'End If
                    dblItemRate = ds.Tables(0).Rows(0)("FixedRate")
                    intRateType = ds.Tables(0).Rows(0)("RateType")
                    strUOMName = ds.Tables(0).Rows(0)("uomname")
                    intUOMID = ds.Tables(0).Rows(0)("uomid")
                    intUOMScale = ds.Tables(0).Rows(0)("Uomscale")
                    intIsService = ds.Tables(0).Rows(0)("IsService")
                    intQty = ds.Tables(0).Rows(0)("Quantity")
                    dblcusdic = ds.Tables(0).Rows(0)("CustomerDiscount")
                    dblItemdis = ds.Tables(0).Rows(0)("ItemDiscount")
                    strItemDes = ds.Tables(0).Rows(0)("ItemDescription")
                    strItemCode = ds.Tables(0).Rows(0)("PartNumber")
                    intConsolidatedItem = ds.Tables(0).Rows(0)("isConsolidatedItem")
                    intTaxID = ds.Tables(0).Rows(0)("TaxID")
                    StrTaxPersent = ds.Tables(0).Rows(0)("TaxPercent")
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & dblItemRate & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & intRateType & "^" & intIsService & "^" & intQty & "^" & dblcusdic & "^" & dblItemdis & "^" & strItemDes & "^" & strItemCode & "^" & intConsolidatedItem & "^" & intTaxID & "^" & StrTaxPersent
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Private Sub CreatePDF(ByVal strSaleOrderID As String, ByVal intModID As Integer)
        Try
            Dim strReturnmsg As String = ""
            Dim strFromMailID As String = ""
            Dim alAttachment As New ArrayList

            strFromMailID = ConfigurationManager.AppSettings("FromMailId")
            'Dim strCompanyName As String = "MEHALA SALES CORPORATION"

            sb_LoadReport(strSaleOrderID)


            Dim PDFFileName As String = "Sale Order" & "_" & Replace(Replace(Replace(DateTime.Now, "/", ""), " ", "_"), ":", "") & ".pdf"
            Session("SaleOrderPDFNameForMail") = PDFFileName
            Dim filename As String = PDFFileName

            Dim exportOpts As New ExportOptions()
            Dim diskOpts As New DiskFileDestinationOptions()

            crReportDocument.ExportOptions.ExportDestinationType = ExportDestinationType.DiskFile
            crReportDocument.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
            crReportDocument.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperA4
            crReportDocument.PrintOptions.PaperOrientation = PaperOrientation.Portrait
            crReportDocument.PrintOptions.PaperSource = CrystalDecisions.Shared.PaperSource.Middle

            diskOpts.DiskFileName = Server.MapPath("../MailPDF/") & filename
            crReportDocument.ExportOptions.ExportDestinationOptions = diskOpts
            crReportDocument.Export()

            If shrEMailAdd.Trim <> "" Then

                strEmailretval = sentmail(strFromMailID, shrEMailAdd, "Sale Order ::" & DsSo.Tables("SalesOrders").Rows(0)("No") & "/" & Format(DsSo.Tables("SalesOrders").Rows(0)("Date"), "dd-MMM-yyyy"), "<br><b> Dear Sir/Mam </br> <br> <br> Find enclosed our Sale Order No. " & DsSo.Tables("SalesOrders").Rows(0)("No") & " Dated : " & Format(DsSo.Tables("SalesOrders").Rows(0)("Date"), "dd-MMM-yyyy") & "<br><br> Thanks & Regards,<br><b>" & Session("companynm") & "</b><br><br><br><div style='font-size:9px'> " & " This is an Auto Generated Mail,Please don't reply " & " </div>", strSaleOrderID, intModID)

                If strEmailretval <> "5" Then
                    'If File.Exists(Server.MapPath(ConfigurationManager.AppSettings("PDFFilePath")) & "\" & Session("SaleOrderPDFNameForMail")) Then
                    '    System.IO.File.Delete(Server.MapPath(ConfigurationManager.AppSettings("PDFFilePath")) & "\" & Session("SaleOrderPDFNameForMail"))
                    'End If

                    'For intRow = 0 To dSPDF.Tables(0).Rows.Count - 1
                    '    If (File.Exists(Server.MapPath("../MailPDF/") & dSPDF.Tables(0).Rows(intRow)("ImgName"))) Then
                    '        System.IO.File.Delete(Server.MapPath("../MailPDF/") & dSPDF.Tables(0).Rows(intRow)("ImgName"))
                    '    End If
                    'Next

                    ''For intRow = 0 To dSIMG.Tables(0).Rows.Count - 1
                    ''    If (File.Exists(Server.MapPath("../MailPDF/") & dSIMG.Tables(0).Rows(intRow)("ImgName"))) Then
                    ''        System.IO.File.Delete(Server.MapPath("../MailPDF/") & dSIMG.Tables(0).Rows(intRow)("ImgName"))
                    ''    End If
                    ''Next

                    'dSPDF.Clear()
                    'dSIMG.Clear()

                    strReturnmsg = "1"
                Else
                    strReturnmsg = "5"
                End If
            Else
                strReturnmsg = "2"
            End If


            'If shrEMailAdd <> shrProExecEMailAdd Then
            '    If shrProExecEMailAdd.Trim <> "" Then

            '        strEmailretval = sentmail(strFromMailID, shrProExecEMailAdd, "Sale Order ::" & DsSo.Tables("SalesOrders").Rows(0)("No") & "/" & Format(DsSo.Tables("SalesOrders").Rows(0)("Date"), "dd-MMM-yyyy"), "<br><b> Dear Sir/Mam </br> <br> <br> Find enclosed our Sale Order No. " & DsSo.Tables("SalesOrders").Rows(0)("No") & " Dated : " & Format(DsSo.Tables("SalesOrders").Rows(0)("Date"), "dd-MMM-yyyy") & "<br><br> Thanks & Regards,<br><b>" & Session("companynm") & "</b><br><br><br><div style='font-size:9px'> " & " This is an Auto Generated Mail,Please don't reply " & " </div>", strSaleOrderID, intModID)

            '        If strEmailretval <> "5" Then

            '            'For intRow = 0 To dSIMG.Tables(0).Rows.Count - 1
            '            '    If (File.Exists(Server.MapPath("../MailPDF/") & dSIMG.Tables(0).Rows(intRow)("ImgName"))) Then
            '            '        System.IO.File.Delete(Server.MapPath("../MailPDF/") & dSIMG.Tables(0).Rows(intRow)("ImgName"))
            '            '    End If
            '            'Next

            '            If strReturnmsg = 1 Then
            '                strReturnmsg = "1"
            '            End If
            '        Else
            '            strReturnmsg = "5"
            '        End If
            '    Else
            '        strReturnmsg = 3
            '    End If
            'End If

            If Not IsNothing(MyMail) Then
                MyMail.Dispose()
            End If

            If File.Exists(Server.MapPath(ConfigurationManager.AppSettings("PDFFilePath")) & "\" & Session("SaleOrderPDFNameForMail")) Then
                System.IO.File.Delete(Server.MapPath(ConfigurationManager.AppSettings("PDFFilePath")) & "\" & Session("SaleOrderPDFNameForMail"))
            End If

            For intRow = 0 To dSPDF.Tables(0).Rows.Count - 1
                If (File.Exists(Server.MapPath("../MailPDF/") & dSPDF.Tables(0).Rows(intRow)("ImgName"))) Then
                    System.IO.File.Delete(Server.MapPath("../MailPDF/") & dSPDF.Tables(0).Rows(intRow)("ImgName"))
                End If
            Next

            dSPDF.Clear()
            dSIMG.Clear()

            strretval = strretval & "^" & strReturnmsg

            'If strEmailretval = "3" Then
            '    'ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>window.opener.fnEmailStates('" & strEmailretval & "');self.close();</script>")
            '    strretval = strretval & "^" & strEmailretval
            'Else
            '    strretval = strretval & "^" & strReturnmsg
            '    'ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript>window.opener.fnEmailStates('" & strReturnmsg & "');self.close();</script>")
            'End If

        Catch ex As Exception
            strretval = strretval & "^" & "5"
        End Try
    End Sub

    Public Function sentmail(ByVal strMailFrom As String, ByVal strMailTo As String, ByVal strMailSubject As String, ByVal strMailBody As String, ByVal strSaleOrderID As String, ByVal intModID As Integer) As Integer
        Try
            Dim strCCToMailID As String = ""
            'strCCToMailID = ConfigurationManager.AppSettings("CCToMailID")
            'Dim strSSL As Boolean = ConfigurationManager.AppSettings("SSLEnable")
            If shrCCMailAdd <> "" Then
                strCCToMailID = shrCCMailAdd
            End If


            If strMailTo <> "" Then

                MyMail.From = New MailAddress(strMailFrom)
                MyMail.To.Add(strMailTo)
                If strCCToMailID <> "" Then
                    MyMail.CC.Add(strCCToMailID)
                End If
                MyMail.IsBodyHtml = True
                MyMail.Body = strMailBody
                MyMail.Subject = strMailSubject

                If MyMail.Attachments.Count = 0 Then

                    If Not Session("SaleOrderPDFNameForMail") Is Nothing Then MyMail.Attachments.Add(New Attachment(Server.MapPath(ConfigurationManager.AppSettings("PDFFilePath")) & "\" & Session("SaleOrderPDFNameForMail")))

                    ManageImage(strSaleOrderID, intModID)

                End If

                Dim smtpclient As New SmtpClient
                smtpclient.EnableSsl = True
                smtpclient.Host = ConfigurationManager.AppSettings("Host")
                smtpclient.Port = ConfigurationManager.AppSettings("Port")
                smtpclient.Credentials = New NetworkCredential(ConfigurationManager.AppSettings("LoginUser"), ConfigurationManager.AppSettings("LoginPwd"))
                'If strSSL = True Then
                '    smtpclient.EnableSsl = True
                'Else
                '    smtpclient.EnableSsl = False
                'End If
                smtpclient.Send(MyMail)
                sentmail = True
                'strEmailretval = "1"
                smtpclient.Dispose()
                'MyMail.Dispose()

            End If

            Return 1

        Catch ex As Exception
            'sentmail = 0
            Return 3
        End Try
    End Function

    Private Sub sb_LoadReport(ByVal strSaleOrderID As String)
        Try
            Dim strAmt As String = ""
            Dim dblAmt As Double = 0
            intSalesOrderID = CInt(strSaleOrderID)
            strdatime = dbac.fn_LocalDt(Session("offset"))

            strSQL = "RP_00039_SalesOrders"
            strparam = dbac.fn_concat("@SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSalesOrderID, 1)
            strparam &= dbac.fn_concat("@FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)

            Dim ds As New System.Data.DataSet
            Dim ReportFileName As String
            DsSo.Clear()
            dbac.fn_ReportDataSet(strSQL, strparam, DsSo, "SalesOrders")
            ReportFileName = Server.MapPath("..") & "\Reports\SalesOrder.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DsSo)
            dblAmt = DsSo.Tables("SalesOrders").Rows(0)("TotalAmount")
            Try
                strAmt = dbac.gWords(Math.Round(dblAmt, 2))
            Catch exx As Exception
                strAmt = ""
            End Try
            strAmt = "Rupees   :" & " " & strAmt
            If Not DsSo Is Nothing Then
                If DsSo.Tables("SalesOrders").Rows.Count > 0 Then
                    If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CAddress1")) Then
                        strCompAddress = DsSo.Tables("SalesOrders").Rows(0)("CAddress1")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CAddress2")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsSo.Tables("SalesOrders").Rows(0)("CAddress2")
                        End If
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CCity")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & ", "
                            strCompAddress = strCompAddress & DsSo.Tables("SalesOrders").Rows(0)("CCity")
                        End If
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CPincode")) Then
                            If strCompAddress > "" Then strCompAddress = strCompAddress & " - "
                            strCompAddress = strCompAddress & DsSo.Tables("SalesOrders").Rows(0)("CPincode")
                        End If

                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CPhone1")) Then strPhone = DsSo.Tables("SalesOrders").Rows(0)("CPhone1")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CFax")) Then strFax = DsSo.Tables("SalesOrders").Rows(0)("CFax")

                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CTIN")) Then strTIN = DsSo.Tables("SalesOrders").Rows(0)("CTIN")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("CCST")) Then strCST = DsSo.Tables("SalesOrders").Rows(0)("CCST")
                        If Not IsDBNull(DsSo.Tables("SalesOrders").Rows(0)("StateName")) Then strState = DsSo.Tables("SalesOrders").Rows(0)("StateName")
                    End If
                End If
            End If
            crReportDocument.SetParameterValue("AmtInword", strAmt)
            crReportDocument.SetParameterValue("CompName", IIf(Session("companynm") = Nothing, "", Session("companynm")))
            crReportDocument.SetParameterValue("RepDateTime", strdatime)
            crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
            crReportDocument.SetParameterValue("rpCompPhone", strPhone)
            crReportDocument.SetParameterValue("rpCompFax", strFax)
            crReportDocument.SetParameterValue("rpCompTIN", strTIN)
            crReportDocument.SetParameterValue("rpCompCST", strCST)
            crReportDocument.SetParameterValue("rpCompState", strState)
            crReportDocument.SetParameterValue("rpExecName", IIf(Session("empname") = Nothing, "", Session("empname")))
            crReportDocument.SetParameterValue("rpDateTime", IIf(Session("offset") = Nothing, "", dbac.fn_LocalDtTime(Session("offset"))))
            'crvSalesOrder.ReportSource = crReportDocument
            'crvSalesOrder.DataBind()
        Catch ex As Exception

        End Try
    End Sub


    Private Sub ManageImage(ByVal strSaleOrderID As String, ByVal intModID As Integer)
      
        Dim intIMGRow As Integer
        Dim bytes As Byte()
        Dim ImgName As String
        Dim BW As BinaryWriter
        Dim intPDFRow As Integer
        Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")

        Try

            Dim con As SqlConnection = New SqlConnection(strcon)
            con.Open()
            Dim cmd As New SqlCommand("USP_50077_S_GetSOPrimaryFile", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@TransRefID", CInt(strSaleOrderID))
            cmd.Parameters.AddWithValue("@TransModID", intModID)
            Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
            dSPDF.Clear()
            Da.Fill(dSPDF)
            con.Close()

            For intPDFRow = 0 To dSPDF.Tables(0).Rows.Count - 1

                If Not IsDBNull(dSPDF.Tables(0).Rows(intPDFRow)("PDFData")) Then
                    bytes = dSPDF.Tables(0).Rows(intPDFRow)("PDFData")
                Else
                    bytes = dSPDF.Tables(0).Rows(intPDFRow)("OrgImgData")
                End If

                ImgName = dSPDF.Tables(0).Rows(intPDFRow)("ImgName")
                File.WriteAllBytes(Server.MapPath("../MailPDF/") & ImgName, bytes)
                MyMail.Attachments.Add(New Attachment(Server.MapPath("../MailPDF/") & ImgName))

            Next


            'Dim con As SqlConnection = New SqlConnection(strcon)
            'con.Open()
            'Dim cmd As New SqlCommand("USP_S_PDFViewerGridBind", con)
            'cmd.CommandType = CommandType.StoredProcedure
            'cmd.Parameters.AddWithValue("@TransRefID", CInt(strSaleOrderID))
            'cmd.Parameters.AddWithValue("@TransModID", intModID)
            'Dim Da As SqlDataAdapter = New SqlDataAdapter(cmd)
            'dSPDF.Clear()
            'Da.Fill(dSPDF)
            'con.Close()

            'For intPDFRow = 0 To dSPDF.Tables(0).Rows.Count - 1
            '    bytes = dSPDF.Tables(0).Rows(intPDFRow)("PDFData")
            '    ImgName = dSPDF.Tables(0).Rows(intPDFRow)("ImgName")
            '    File.WriteAllBytes(Server.MapPath("../MailPDF/") & ImgName, bytes)
            '    MyMail.Attachments.Add(New Attachment(Server.MapPath("../MailPDF/") & ImgName))
            'Next


            'con.Open()
            'Dim cmd1 As New SqlCommand("USP_S_ImageManagerDisplay", con)
            'cmd1.CommandType = CommandType.StoredProcedure
            'cmd1.Parameters.AddWithValue("@TransRefID", CInt(strSaleOrderID))
            'cmd1.Parameters.AddWithValue("@TransModID", intModID)
            'Dim DaImg As SqlDataAdapter = New SqlDataAdapter(cmd1)
            'dSIMG.Clear()
            'DaImg.Fill(dSIMG)
            'con.Close()

            'For intIMGRow = 0 To dSIMG.Tables(0).Rows.Count - 1
            '    bytes = dSIMG.Tables(0).Rows(intIMGRow)("OrgImgData")
            '    ImgName = dSIMG.Tables(0).Rows(intIMGRow)("ImgName")
            '    File.WriteAllBytes(Server.MapPath("../MailPDF/") & ImgName, bytes)
            '    MyMail.Attachments.Add(New Attachment(Server.MapPath("../MailPDF/") & ImgName))

            'Next

        Catch ex As Exception

        End Try
    End Sub

    Private Function GetMailID(intExecutiveID As Integer) As String
        Try
            Dim dsExecutivesMail As New DataSet
            Dim strParam As String = ""

            strParam = dbac.fn_concat("intExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intExecutiveID, 0)

            dsExecutivesMail = dbac.fn_sp_DataSetTblNm("USP_50076_S_SOExecutivesEmailID", strParam, "Email")

            If Not dsExecutivesMail Is Nothing Then
                If dsExecutivesMail.Tables("Email").Rows.Count > 0 Then
                    GetMailID = dsExecutivesMail.Tables("Email").Rows(0)("EMail")
                End If
            End If

            Return GetMailID

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function


    <WebMethod(EnableSession:=True)> _
    Public Function GetDataIdeatechIncharge(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01213_S_Executives", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

End Class
