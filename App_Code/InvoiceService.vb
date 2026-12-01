Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class InvoiceService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim strResult As String
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim dttax As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim strDate As String
        Dim arsql As New ArrayList
        Try


            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)

            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim totaltaxamt As Double = 0
            Dim intVat As Integer

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(9).Split("$")
            intVat = CInt(astrVat2(2))

            Dim intAgainst As Integer

            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrVat(8).Split("$")
            intAgainst = CInt(astrAgainst2(2))

            Dim astrDate() As String = astrVat(4).Split("$")
            strDate = astrDate(2)

            Dim strStockPointID() As String = astrVat(12).Split("$")
            Dim lngStockPointID As Long
            If intAgainst = 1 Or intAgainst = 2 Then
                lngStockPointID = CLng(strStockPointID(2))
            Else
                lngStockPointID = 0
            End If



            dt = CType(HttpContext.Current.Session("SessSI"), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            If (Not dt Is Nothing) Then
                Dvaq = dt.Select("ICURRENT_AMD<>'X'")
                For j = 0 To Dvaq.Length - 1
                    totalqty += Dvaq(j)("Qty")
                    totalamt += Dvaq(j)("Amount")
                Next
            End If


            dttax = CType(HttpContext.Current.Session("InvTax"), System.Data.DataTable)
            If (Not dttax Is Nothing) Then
                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U'")
                For j = 0 To Dvaq.Length - 1
                    totaltaxamt += (Dvaq(j)("Ass.Value") / 100) * Dvaq(j)("%")
                Next
            End If
            Dim CurrentDate As String = Format(Now, "dd-MMM-yyyy")

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("DT_OthCharge"), System.Data.DataTable)

            Dim intj As Integer, dbltotothamt As Double

            If (Not HttpContext.Current.Session("DT_OthCharge") Is Nothing) Then
                For intj = 0 To dtother.Rows.Count - 1
                    dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
                Next
            End If

            Dim dtlcg As System.Data.DataTable

            dtlcg = CType(HttpContext.Current.Session("InvLabChg"), System.Data.DataTable)
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal

            If (Not HttpContext.Current.Session("InvLabChg") Is Nothing) Then
                Dim drlcg() As DataRow = dtlcg.Select("ICURRENT_AMD<>'X'")
                For intj = 0 To drlcg.Length - 1
                    totalSeramt += CDbl(drlcg(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(drlcg(intj)("Amount_Tax"))
                Next
            End If

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceAmount", totalSeramt)
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceTaxAmount", totalSerTaxAmt)
            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", totaltaxamt)
            strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt, "F"))
            Dim subtot As Decimal = Format(dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt, "F")
            strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(Math.Ceiling(subtot) - (subtot), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(Math.Ceiling(subtot), "F"))
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", CurrentDate)
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", HttpContext.Current.Session("empid"))
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", "")



            ardata.Add(strparam)
            arsql.Add("SP_00481_IU_tmSales")

            For intj = 0 To dtother.Rows.Count - 1
                STRDATA = dbac.fn_concat("SaleOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtother.Rows(intj)("OtherChargesId"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dtother.Rows(intj)("OtherAmount"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00483_IU_txSales_Other")
            Next

            Dim i As Int16
            Dim Dv() As Data.DataRow
            If (Not dt Is Nothing) Then
                Dv = dbac.fn_UpdateDetail_Dt_DX(dt)
            End If

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0
            Dim amttottax As Decimal
            Dim bolAdded As Boolean = False


            For i = 0 To Dv.Length - 1

                If Dv(i)("FixedRate") = 0 Then Return "Fixed Rate is Zero"

                If intVat = 1 Then
                    amttottax = (Dv(i)("SaleRate") * Dv(i)("Qty") / 100) * dt.Rows(i)("TaxPercent")
                Else
                    amttottax = ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaq(0)("%")
                End If
                amtoth = 0
                amtitm = 0
                If totalamt <> 0 Then
                    amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / totalamt) + amttottax
                    amtoth = ((Dv(i)("Amount") * dbltotothamt) / totalamt)
                End If

                STRDATA = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)

                Dim strDetID() As String = Dv(i)("Item_Detailid_ID").ToString.Split(",")

                Select Case intAgainst

                    Case 1
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    Case 2
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID(1), 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)

                    Case 3
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID(1), 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    Case 4
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID(1), 1)

                End Select

                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("FixedRate"), 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("IDisPer"), 1)
                STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CDisPer"), 1)
                STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SaleRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                If intVat = 1 Then
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * dt.Rows(i)("TaxPercent"), 1)
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaq(0)("%"), 1)
                End If
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("IsCustomerRate", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(i)("IsCustomerRate"), 0)


                ardata.Add(STRDATA)
                arsql.Add("SP_00482_IU_txSales")
            Next
            If (Not dttax Is Nothing) Then
                For i = 0 To dttax.Rows.Count - 1
                    STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dttax.Rows(i)("TaxID"), 1)
                    STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dttax.Rows(i)("%"), 1)
                    STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Ass.Value"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dttax.Rows(i)("Amount"), 0)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00484_IU_txSales_Tax")
                Next
            End If

            Dim DTLC As DataTable = CType(HttpContext.Current.Session("InvLabChg"), DataTable)
            Dim DRLC() As DataRow

            DRLC = DTLC.Select("SaleServiceDetailID=0 AND ICURRENT_AMD<>'X'")

            If intAgainst = 4 Then



                For i = 0 To DRLC.Length - 1
                    STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobID"), 1)
                    STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobServiceID"), 1)
                    STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00501_ID_txSales_Service")

                Next
            ElseIf intAgainst = 1 Then
                For i = 0 To DRLC.Length - 1
                    STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00501_ID_txSales_Service")

                Next
            End If



            Dim strChkStock As String = CheckStock(intAgainst, lngStockPointID, strDate, 0)
            If strChkStock <> "" Then
                Return strChkStock
            End If


            If qtysplit(1) = "0" Then
                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(intAgainst, lngStockPointID, strDate, 0)
                If ChkResult <> "" Then
                    Return ChkResult
                End If
            End If

            strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            If strResult <> "-1" Then sb_SessClear()

            If strResult = "-1" Then
                Return strResult
            Else
                Return strResult
            End If


        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        sb_SessClear()
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Try

            ardata.Add(strparam)
            arsql.Add("SP_00491_D_Sales")
            Return dbac.fn_sp_Execute_Del(arsql, ardata)

            If strResult <> "-1" Then sb_SessClear()

            Return strResult

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Try
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)

            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit As String()

            If (Not HttpContext.Current.Session("SessSIID") Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessSIID"), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00490_D_txSales")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("DT_OthDelete") Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("DT_OthDelete"), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00489_D_txSales_Other")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("InvLabChgDel") Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("InvLabChgDel"), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00501_ID_txSales_Service")
                    Next
                End If
            End If

            strsplit = strparam.Split("~")


            Dim dttax As System.Data.DataTable


            Dim i As Int16
            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim totaltaxamt As Double = 0
            Dim intVat As Integer

            Dim astrVat() As String = strparam.Split("~")
            Dim astrVat2() As String = astrVat(9).Split("$")
            intVat = CInt(astrVat2(2))

            Dim intAgainst As Integer

            Dim astrAgainst() As String = strparam.Split("~")
            Dim astrAgainst2() As String = astrVat(8).Split("$")
            intAgainst = CInt(astrAgainst2(2))

            Dim astrDate() As String = astrVat(4).Split("$")
            Dim strDate As String = astrDate(2)

            Dim strStockPointID() As String = astrVat(12).Split("$")
            Dim lngStockPointID As Long
            If intAgainst = 1 Or intAgainst = 2 Then
                lngStockPointID = CLng(strStockPointID(2))
            Else
                lngStockPointID = 0
            End If




            dt = CType(HttpContext.Current.Session("SessSI"), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            Dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)


            For j = 0 To Dvaq.Length - 1
                totalqty += Dvaq(j)("Qty")
                totalamt += Dvaq(j)("Amount")
            Next

            dttax = CType(HttpContext.Current.Session("InvTax"), System.Data.DataTable)
            Dim DvTax() As Data.DataRow

            DvTax = dttax.Select("ICURRENT_AMD='D' AND SaleTaxID<>0")

            For i = 0 To DvTax.Length - 1
                STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvTax(i)("SaleTaxID"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00488_D_txSales_Tax")
            Next




            Dim Dvaqt() As Data.DataRow

            Dvaqt = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
            For j = 0 To Dvaqt.Length - 1
                totaltaxamt += (Dvaqt(j)("Ass.Value") / 100) * Dvaqt(j)("%")
            Next

            Dim CurrentDate As String = Format(Now, "dd-MMM-yyyy")

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("DT_OthCharge"), System.Data.DataTable)

            Dim intj As Integer, dbltotothamt As Double

            Dim Dvother() As Data.DataRow
            Dvother = dtother.Select


            If (Not HttpContext.Current.Session("DT_OthCharge") Is Nothing) Then
                For intj = 0 To Dvother.Length - 1
                    dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                Next
            End If



            Dim dtlcg As System.Data.DataTable

            dtlcg = CType(HttpContext.Current.Session("InvLabChg"), System.Data.DataTable)
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal

            If (Not HttpContext.Current.Session("InvLabChg") Is Nothing) Then
                Dim drlcg() As DataRow = dtlcg.Select("ICURRENT_AMD<>'X'")
                For intj = 0 To drlcg.Length - 1
                    totalSeramt += CDbl(drlcg(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(drlcg(intj)("Amount_Tax"))
                Next
            End If



            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceAmount", totalSeramt)
            strparam = dbac.fn_StrReplace(strparam, "TotalServiceTaxAmount", totalSerTaxAmt)
            strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", totaltaxamt)
            strparam = dbac.fn_StrReplace(strparam, "SubTotalAmount", Format(dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt, "F"))
            Dim subtot As Decimal = Format(dbltotothamt + totaltaxamt + totalamt + totalSeramt + totalSerTaxAmt, "F")
            strparam = dbac.fn_StrReplace(strparam, "RoundOff", Format(Math.Ceiling(subtot) - (subtot), "F"))
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", Format(Math.Ceiling(subtot), "F"))
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", "")
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", CurrentDate)
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))

            ardata.Add(strparam)
            arsql.Add("SP_00481_IU_tmSales")

            Dvother = dbac.fn_UpdateDetail_Dt(dtother)

            For intj = 0 To Dvother.Length - 1
                STRDATA = dbac.fn_concat("SaleOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(intj)("SaleOtherId"), 1)
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(intj)("OtherChargesId"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00483_IU_txSales_Other")
            Next


            Dim Dv() As Data.DataRow

            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0
            Dim amttottax As Decimal

            For i = 0 To Dv.Length - 1

                If Dv(i)("FixedRate") = 0 Then Return "Fixed Rate is Zero"

                If intVat = 1 Then
                    amttottax = (Dv(i)("SaleRate") * Dv(i)("Qty") / 100) * dt.Rows(i)("TaxPercent")
                Else
                    amttottax = ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaqt(0)("%")
                End If
                amtoth = 0
                amtitm = 0
                If totalamt <> 0 Then
                    amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / totalamt) + amttottax
                    amtoth = ((Dv(i)("Amount") * dbltotothamt) / totalamt)
                End If

                STRDATA = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("InvDetailID"), 1)
                STRDATA &= strsplit(0) & "~"

                Dim strDetID() As String = Dv(i)("Item_Detailid_ID").ToString.Split(",")

                Select Case intAgainst

                    Case 1
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)

                    Case 2
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID(1), 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)

                    Case 3
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID(1), 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    Case 4
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                        STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ID"), 1)
                        STRDATA &= dbac.fn_concat("JobSparesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDetID(1), 1)

                End Select


                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("FixedRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("FixedRate"), 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("IDisPer"), 1)
                STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CDisPer"), 1)
                STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SaleRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                If intVat = 1 Then
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * dt.Rows(i)("TaxPercent"), 1)
                Else
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ((Dv(i)("SaleRate") * Dv(i)("Qty")) / 100) * Dvaqt(0)("%"), 1)
                End If
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                STRDATA &= dbac.fn_concat("Quantity_Returned", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 1)
                STRDATA &= dbac.fn_concat("IsCustomerRate", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Dv(i)("IsCustomerRate"), 0)


                ardata.Add(STRDATA)
                arsql.Add("SP_00482_IU_txSales")
            Next

            For i = 0 To Dvaqt.Length - 1
                STRDATA = dbac.fn_concat("SaleTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaqt(i)("SaleTaxID"), 1)
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvaqt(i)("TaxID"), 1)
                STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dvaqt(i)("%"), 1)
                STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvaqt(i)("Ass.Value"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvaqt(i)("Amount"), 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_00484_IU_txSales_Tax")
            Next


            Dim DTLC As DataTable = CType(HttpContext.Current.Session("InvLabChg"), DataTable)
            Dim DRLC() As DataRow


            If intAgainst = 4 Then
                DRLC = DTLC.Select("SaleServiceDetailID=0 AND ICURRENT_AMD<>'X'")
                For i = 0 To DRLC.Length - 1
                    STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    STRDATA &= strsplit(0) & "~"
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobID"), 1)
                    STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("JobServiceID"), 1)
                    STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00501_ID_txSales_Service")
                Next
            ElseIf intAgainst = 1 Then
                DRLC = dbac.fn_UpdateDetail_Dt_NDX(DTLC)
                For i = 0 To DRLC.Length - 1
                    STRDATA = dbac.fn_concat("SaleServiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DRLC(i)("SaleServiceDetailID"), 1)
                    STRDATA &= strsplit(0) & "~"
                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("JobServiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
                    STRDATA &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, DRLC(i)("Description"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Item"), 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount_Tax"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, DRLC(i)("Amount"), 0)

                    ardata.Add(STRDATA)
                    arsql.Add("SP_00504_IU_txSales_Service")
                Next

            End If





            Dim strCurrentSaleID() As String = strsplit(0).Split("$")


            Dim strChkStock As String = CheckStock(intAgainst, lngStockPointID, strDate, CLng(strCurrentSaleID(2)))
            If strChkStock <> "" Then
                Return strChkStock
            End If

            If qtysplit(1) = "0" Then
                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(intAgainst, lngStockPointID, strDate, CLng(strCurrentSaleID(2)))
                If ChkResult <> "" Then
                    Return ChkResult
                End If
            End If


           


            strResult = dbac.fn_sp_Execute(arsql, ardata)

            If strResult <> "-1" Then sb_SessClear()

            Return strResult

        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()

        'HttpContext.Current.Session("invoiceflag") = Nothing
        HttpContext.Current.Session("SessSIID") = Nothing
        HttpContext.Current.Session("DT_OthDelete") = Nothing
        HttpContext.Current.Session("InvLabChgDel") = Nothing
        If Not (Session("InvLabChg") Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("InvLabChg"), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("InvLabChg") = dt
        End If
        If Not (Session("InvTax") Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("InvTax"), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("InvTax") = dt
        End If
        If Not (Session("SessSI") Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("SessSI"), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessSI") = dt
        End If

        If Not (Session("DT_OthCharge") Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("DT_OthCharge"), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("DT_OthCharge") = dt
        End If
    End Sub
    Private Function CheckQtyBeforeInsertUpdate(ByVal intAgainst As Integer, ByVal StockPointID As Long, ByVal AsOnDate As String, ByVal CurrentSaleID As Long) As String

        Dim astrSql As New ArrayList
        Dim astrData As New ArrayList
        Dim astrTN As New ArrayList

        Dim astrSqlS As New ArrayList
        Dim astrDataS As New ArrayList
        Dim astrTNS As New ArrayList

        Dim strmessage As String = ""

        Dim strparam As String = ""

        Dim dsq As New System.Data.DataSet, dt As System.Data.DataTable

        dt = CType(HttpContext.Current.Session("SessSI"), System.Data.DataTable)

        Dim dr() As Data.DataRow = dbac.fn_UpdateDetail_Dt_NDX(dt)

        Dim intCnt As Integer

        For intCnt = 0 To dr.Length - 1

            Select Case intAgainst
                Case 1 ' Direct

                    strparam = dbac.fn_concat("SaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("InvDetailId"), 0)

                    astrSql.Add("SP_00499_S_GetDRRetQty")
                    astrData.Add(strparam)
                    astrTN.Add(CStr(intCnt))

                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

                Case 2 ' Sales Order
                    Dim strSodID() As String = dr(intCnt)("Item_DetailId_id").ToString.Split(",")

                    strparam = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSodID(1), 1)
                    strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 0)

                    astrSql.Add("SP_00497_S_GetSOAllowableQty")
                    astrData.Add(strparam)
                    astrTN.Add(CStr(intCnt))

                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

                Case 3 ' DC Sales
                    Dim strDCID() As String = dr(intCnt)("Item_DetailId_id").ToString.Split(",")

                    strparam = dbac.fn_concat("SaleDeliveryDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDCID(1), 1)
                    strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 0)

                    astrSql.Add("SP_00498_S_GetDCAllowableQty")
                    astrData.Add(strparam)
                    astrTN.Add(CStr(intCnt))

                Case 4 ' Job No

            End Select
        Next

        dsq = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrTN)

        If Not dsq Is Nothing Then
            For intCnt = 0 To dr.Length - 1
                Select Case intAgainst
                    Case 1 ' Direct

                        If dsq.Tables(CStr(intCnt)).Rows.Count > 0 And dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("QtyRet") Or dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strmessage += "Qty for " & dr(intCnt)("ItemName") & " should be less than stock Qty - " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & Chr(13)
                                Else
                                    strmessage += "Qty for " & dr(intCnt)("ItemName") & " should be less than return Qty - " & dsq.Tables(CStr(intCnt)).Rows(0)("QtyRet") & Chr(13)
                                End If
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Stock for " & dr(intCnt)("ItemName") & " does not exist" & Chr(13)
                        ElseIf dsq.Tables(CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Data for " & dr(intCnt)("ItemName") & " does not exist" & Chr(13)
                        End If

                    Case 2 ' Sales Order

                        If dsq.Tables(CStr(intCnt)).Rows.Count > 0 And dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Or dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                    strmessage += "Qty for " & dr(intCnt)("Item_DetailId") & " and SONO  " & dr(intCnt)("No") & " should be less than " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & Chr(13)
                                Else
                                    strmessage += "Qty for " & dr(intCnt)("Item_DetailId") & " and SONO  " & dr(intCnt)("No") & " should be between " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & " and " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & Chr(13)
                                End If
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Stock for " & dr(intCnt)("Item_DetailId") & " and SONO  " & dr(intCnt)("No") & " does not exist" & Chr(13)
                        ElseIf dsq.Tables(CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Data for " & dr(intCnt)("Item_DetailId") & " and SONO  " & dr(intCnt)("No") & " does not exist" & Chr(13)
                        End If
                    Case 3 ' DC Sales

                        If dsq.Tables(CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") Or dr(intCnt)("Qty") < dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") Then
                                strmessage += "Qty for " & dr(intCnt)("Item_DetailId") & " and DCNO  " & dr(intCnt)("No") & " should be between " & dsq.Tables(CStr(intCnt)).Rows(0)("MinQty") & " and " & dsq.Tables(CStr(intCnt)).Rows(0)("MaxQty") & Chr(13)
                            End If
                        ElseIf dsq.Tables(CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Data for " & dr(intCnt)("Item_DetailId") & " and DCNO  " & dr(intCnt)("No") & " does not exist" & Chr(13)
                        End If

                    Case 4 ' Job No

                End Select
            Next
        End If
        Return strmessage
    End Function
    Private Function CheckStock(ByVal intAgainst As Integer, ByVal StockPointID As Long, ByVal AsOnDate As String, ByVal CurrentSaleID As Long) As String

        Dim astrSql As New ArrayList
        Dim astrData As New ArrayList
        Dim astrTN As New ArrayList

        Dim astrSqlS As New ArrayList
        Dim astrDataS As New ArrayList
        Dim astrTNS As New ArrayList
        Dim strmessage As String = ""
        Dim strparam As String = ""

        Dim dsq As New System.Data.DataSet, dt As System.Data.DataTable

        dt = CType(HttpContext.Current.Session("SessSI"), System.Data.DataTable)

        Dim dr() As Data.DataRow = dbac.fn_UpdateDetail_Dt_NDX(dt)

        Dim intCnt As Integer

        For intCnt = 0 To dr.Length - 1

            Select Case intAgainst
                Case 1 ' Direct


                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

                Case 2 ' Sales Order

                    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, StockPointID, 1)
                    strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, AsOnDate, 1)
                    strparam &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                    strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intCnt)("ItemID"), 1)
                    strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CurrentSaleID, 1)
                    strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ModuleRights.ModuleEnumtype.INVOICE, 0)

                    astrSql.Add("sp_00841_S_Stock")
                    astrData.Add(strparam)
                    astrTN.Add("S" & CStr(intCnt))

            End Select
        Next

        dsq = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrTN)

        If Not dsq Is Nothing Then
            For intCnt = 0 To dr.Length - 1
                Select Case intAgainst
                    Case 1 ' Direct

                        If dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                strmessage += "Qty for " & dr(intCnt)("PartNumber") & " should be less than stock Qty - " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & Chr(13)
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Stock for " & dr(intCnt)("PartNumber") & " does not exist" & Chr(13)
                        End If

                    Case 2 ' Sales Order
                        If dsq.Tables("S" & CStr(intCnt)).Rows.Count > 0 Then
                            If dr(intCnt)("Qty") > dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") Then
                                strmessage += "Qty for " & dr(intCnt)("PartNumber") & " and SONO  " & dr(intCnt)("No") & " should be less than stock Qty - " & dsq.Tables("S" & CStr(intCnt)).Rows(0)("Stock") & Chr(13)
                            End If
                        ElseIf dsq.Tables("S" & CStr(intCnt)).Rows.Count = 0 Then
                            strmessage += "Stock for " & dr(intCnt)("PartNumber") & " and SONO  " & dr(intCnt)("No") & " does not exist" & Chr(13)
                        End If

                End Select
            Next
        End If
        Return strmessage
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
   Public Function GetItemData(ByVal searchitem As String, ByVal CustomerID As String, ByVal CurDate As String, ByVal VatYN As String, ByVal TaxID As String) As String


        Try


            Dim ds As Data.DataSet, strparam As String
            Dim Rate As Double = 0, Salerate As Double = 0, Idisc As Double = 0, Cdisc As Double = 0, Fixedrate As Double = 0, ItemId As Integer = 0, UOM As String = "", UOMID As Integer = 0, UOMScale As Integer = 0, Qty As Double = 0, Amount As Double = 0, Item As String = "", vat As Double = 0, vtaxid As String = ""
            Dim retstring As String = "", ISCustomerRate As Integer


            strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchitem, 1)
            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CustomerID, 1)
            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CurDate, 0)

            ds = dbac.fn_sp_DataSet("sp_00494_S_ItemsDet", strparam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    vat = RepNull(ds.Tables(0).Rows(0)("TaxPercent"))
                    vtaxid = RepNull(ds.Tables(0).Rows(0)("TaxID"))

                    If VatYN = 1 Then
                        Rate = RepNull(ds.Tables(0).Rows(0)("fixedrate")) / (1 + (RepNull(ds.Tables(0).Rows(0)("TaxPercent") / 100)))
                    Else
                        Dim ds3 As New DataSet
                        Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, TaxID, 0)
                        ds3 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                        If Not ds3 Is Nothing Then
                            If ds3.Tables("Tax").Rows.Count > 0 Then
                                Rate = RepNull(ds.Tables(0).Rows(0)("fixedrate")) / (1 + (RepNull(ds3.Tables("Tax").Rows(0)("Tax") / 100)))
                            End If
                        End If
                    End If

                    If ds.Tables(0).Rows(0)("IsCustomerRate") = True Then
                        ISCustomerRate = 1
                        Salerate = Rate
                        Idisc = 0
                        Cdisc = 0
                    Else
                        ISCustomerRate = 0
                        Salerate = CDec(Rate) - ((CDec(Rate) / 100) * ds.Tables(0).Rows(0)("idisper")) - ((CDec(Rate) / 100) * ds.Tables(0).Rows(0)("cdisper"))
                        Idisc = RepNull(ds.Tables(0).Rows(0)("idisper"))
                        Cdisc = RepNull(ds.Tables(0).Rows(0)("cdisper"))
                    End If

                    Fixedrate = RepNull(ds.Tables(0).Rows(0)("FixedRate"))
                    ItemId = RepNull(ds.Tables(0).Rows(0)("itemid"))
                    UOM = RepNull(ds.Tables(0).Rows(0)("uomname"))
                    UOMID = RepNull(ds.Tables(0).Rows(0)("uomid"))
                    UOMScale = RepNull(ds.Tables(0).Rows(0)("Scale"))
                    Qty = 0
                    Amount = 0
                    Item = RepNull(ds.Tables(0).Rows(0)("itemname"))

                End If

            End If

            retstring = Rate & "^" & Salerate & "^" & Idisc & "^" & Cdisc & "^" & Fixedrate & "^" & ItemId & "^" & UOM & "^" & UOMID & "^" & UOMScale & "^" & Qty & "^" & Amount & "^" & Item & "^" & vat & "^" & vtaxid & "^" & ISCustomerRate


            Return retstring

        Catch ex As Exception
            Return ""
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetExeData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList

        ds = dbac.fn_SQL_DataSet("SELECT Name, ExecutiveID FROM MExecutives WHERE Name LIKE '" & searchtest & "%'")
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables(0), "Name", "ExecutiveID")
        Return ret
    End Function
End Class


