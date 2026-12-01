Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class PurchaseOrderService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strError As String = ""
        Dim strretval As String = ""
        Dim strUomCtrl As String
        Dim StrItemRate As Double

        Try
            If strparam = "" Then
                Return ""
            End If

            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            strUomCtrl = qtysplit(1)
            Guidid = qtysplit(2)

            Dim astrXtr() As String = strparam.Split("~")
            Dim astrtaxExtra() As String = astrXtr(20).Split("$")
            Dim astrVat() As String = astrXtr(21).Split("$")
            Dim astrGST() As String = astrXtr(26).Split("$")

            Dim blntaxExtra As Boolean = astrtaxExtra(2)
            Dim blnVat As Boolean = astrVat(2)
            Dim blnGST As Boolean = astrGST(2)

            Dim dblWOTItemAmt As Double
            'Dim blntaxExtra As Boolean = dbac.fn_StrRetVal(strparam, "TaxExtra")

            If (Not HttpContext.Current.Session("SessPO" & "_" & Guidid) Is Nothing) Then
                Dim intj As Integer
                Dim dcltotalqty As Decimal = 0
                'Dim totalamt As Decimal = 0

                Dim dtOther As New DataTable
                Dim dtTax As New DataTable
                dtOther = CType(HttpContext.Current.Session("PurOrd_OthCharge" & "_" & Guidid), System.Data.DataTable)
                dtTax = CType(HttpContext.Current.Session("purOrdtax" & "_" & Guidid), System.Data.DataTable)

                dt = CType(HttpContext.Current.Session("SessPO" & "_" & Guidid), System.Data.DataTable)
                Dim arDr() As Data.DataRow
                arDr = dbac.fn_UpdateDetail_Dt_DX(dt)

                Dim DvTax() As Data.DataRow
                DvTax = dbac.fn_UpdateDetail_Dt_DX(dtTax)

                Dim Dvother() As Data.DataRow
                Dvother = dbac.fn_UpdateDetail_Dt_DX(dtOther)

                For intj = 0 To arDr.Length - 1
                    'dcltotalqty += CDbl(arDr(intj)("Qty"))
                    'totalamt += CDbl(arDr(intj)("Amount"))

                    '''''''''''''''''''''''''''''''''''''''''''''''''''
                    Dim dbltotalamt As Double, dblAmountItem As Double
                    dcltotalqty += CDec(arDr(intj)("Qty"))
                    dbltotalamt = CDec(arDr(intj)("Qty")) * CDbl(arDr(intj)("Rate"))

                    'Calc Amount based TaxXtra field
                    If blntaxExtra = True Then
                        If blnVat = True Or blnGST = True Then
                            dblAmountItem = dbltotalamt
                        Else
                            dblAmountItem = dbltotalamt
                        End If

                    Else
                        If blnVat = True Or blnGST = True Then
                            dblAmountItem = dbltotalamt / (1 + (CDbl(arDr(intj)("TaxPercent")) / 100))
                        Else
                            dblAmountItem = dbltotalamt / (1 + (CDbl(DvTax(0)("%")) / 100))
                        End If
                    End If
                    dblWOTItemAmt += dblAmountItem
                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                Next

                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

                Dim dbltotothamt As Double, dbltottaxamt As Double, dbltotalItemAmount As Double, dbltotgrandamt As Double
                If (Not HttpContext.Current.Session("PurOrd_OthCharge" & "_" & Guidid) Is Nothing) Then
                    For intj = 0 To Dvother.Length - 1
                        If Dvother(intj)("OtherAmount") <> 0 Then
                            dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                        End If
                    Next
                End If

                If (Not HttpContext.Current.Session("purOrdtax" & "_" & Guidid) Is Nothing) Then
                    For intj = 0 To DvTax.Length - 1
                        dbltottaxamt += DvTax(intj)("Amount")
                        dbltotalItemAmount += DvTax(intj)("Ass.Value")
                    Next
                End If

                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("totqty", dcltotalqty)
                'strparam = strparam.Replace("totamt", totalamt)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))

                dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dbltotalItemAmount)
                strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", dbltottaxamt)
                strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", dbltotgrandamt)


                ardata.Add(strparam)
                arsql.Add("SP_00162_IU_tmPurchaseOrder")

                Dim inti As Int16
                For inti = 0 To dt.Rows.Count - 1
                    If CDbl(dt.Rows(inti)("Rate")) <= 0 Then
                        strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " Rate Should be > 0 " & Chr(13)
                    End If
                Next
                'If strError <> "" Then
                '    Return strError
                'End If
                If strUomCtrl = "1" Then
                    For inti = 0 To dt.Rows.Count - 1
                        If CDbl(dt.Rows(inti)("BaseQty")) <= 0 Then
                            strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseQty Should be > 0 " & Chr(13)
                        End If
                    Next
                End If
                'If strError <> "" Then
                '    Return strError
                'End If
                If strUomCtrl = "1" Then
                    For inti = 0 To dt.Rows.Count - 1
                        If CDbl(dt.Rows(inti)("BaseRate")) <= 0 Then
                            strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseRate Should be > 0 " & Chr(13)
                        End If
                    Next
                End If

                If strError <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, "", "", 1, strError)
                    Return strError
                End If

                For intj = 0 To Dvother.Length - 1
                    STRDATA = dbac.fn_concat("PurchaseOrderOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    STRDATA &= dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvother(intj)("OtherCharges_Id"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("USP_20183_IU_PurOrdOtherCharge")
                Next

                If (Not HttpContext.Current.Session("purOrdtax" & "_" & Guidid) Is Nothing) Then
                    For inti = 0 To DvTax.Length - 1
                        STRDATA = dbac.fn_concat("PurchaseOrderTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                        STRDATA &= dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(inti)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(DvTax(inti)("Ass.Value")), 2), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round((CDbl(DvTax(inti)("Ass.Value")) / 100) * CDbl(DvTax(inti)("%")), 2), 0)

                        ardata.Add(STRDATA)
                        arsql.Add("USP_20184_IU_txPurOrder_Tax")
                    Next
                End If

                If dcltotalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, "", "", 1, strretval)
                    Return strretval
                End If

                For inti = 0 To arDr.Length - 1

                    Dim dblamtother As Double = 0
                    Dim dblamtitem As Double = 0
                    Dim dblTaxAmt As Double = 0
                    Dim dblItemtotalamt As Double

                    'Calc Amt and Tax& Amt Based on TaxXtra
                    If blntaxExtra = True Then
                        If blnVat = True Or blnGST = True Then
                            dblItemtotalamt = CDbl(arDr(inti)("Amount"))
                            dblTaxAmt = (dblItemtotalamt / 100) * arDr(inti)("TaxPercent")
                        Else
                            dblItemtotalamt = CDbl(arDr(inti)("Amount"))
                            dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                        End If

                    Else
                        If blnVat = True Or blnGST = True Then
                            dblItemtotalamt = CDbl(arDr(inti)("Amount")) / (1 + (CDbl(arDr(inti)("TaxPercent")) / 100))
                            dblTaxAmt = (dblItemtotalamt / 100) * arDr(inti)("TaxPercent")
                        Else
                            dblItemtotalamt = CDbl(arDr(inti)("Amount")) / (1 + (CDbl(DvTax(0)("%")) / 100))
                            dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                        End If

                    End If
                    Dim StrDiscountpercent As Double
                    Dim StrDiscountAmount As Double
                    If IsDBNull(arDr(inti)("DiscountPercent")) Then
                        StrDiscountpercent = 0
                    Else
                        StrDiscountpercent = arDr(inti)("DiscountPercent")
                    End If
                    If IsDBNull(arDr(inti)("DiscountAmount")) Then
                        StrDiscountAmount = 0
                    Else
                        StrDiscountAmount = arDr(inti)("DiscountAmount")
                    End If


                    If IsDBNull(arDr(inti)("ItemRate")) Then
                        StrItemRate = 0
                    Else
                        StrItemRate = arDr(inti)("ItemRate")
                    End If





                    dblamtother = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                    dblamtitem = dblItemtotalamt + dblamtother + dblTaxAmt

                    STRDATA = dbac.fn_concat("PurchaseOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    STRDATA &= dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDr(inti)("PODetailId"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDr(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("BaseQty"), 1)
                    'STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDr(inti)("RateType"), 1)

                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblItemtotalamt, 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTaxAmt, 1)
                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblamtother, 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblamtitem, 1)
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDr(inti)("TaxID"), 1)

                    'STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDr(inti)("BaseRate"), 1)
                    STRDATA &= dbac.fn_concat("TransQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("UOMId"), 1)
                    STRDATA &= dbac.fn_concat("TransScale", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDr(inti)("uomscale"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, arDr(inti)("ItemDescription"), 1)
                    STRDATA &= dbac.fn_concat("DiscountPercentage", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountpercent, 1)
                    STRDATA &= dbac.fn_concat("DiscountAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountAmount, 1)
                    STRDATA &= dbac.fn_concat("itemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrItemRate, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00164_IU_txPurchaseOrder")
                Next
            End If

            strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            If strretval.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If
            Return strretval
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim STRDATA As String, ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strError As String = ""
        Dim strretval As String = ""
        Dim strUomCtrl As String
        Dim dcltotalqty As Decimal = 0
        Dim DvTax() As Data.DataRow
        Dim StrItemRate As Double

        Try
            If strparam = "" Then
                Return ""
            End If
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            strUomCtrl = strTraNo(2)
            Guidid = strTraNo(3)
            Dim intj, inti As Integer
            Dim ds As New DataSet
            Dim astrXtr() As String = strparam.Split("~")

            Dim astrtaxExtra() As String = astrXtr(20).Split("$")
            Dim astrVat() As String = astrXtr(21).Split("$")
            Dim astrGST() As String = astrXtr(26).Split("$")

            Dim intVoucherID As String = dbac.fn_StrRetVal(strparam, "PurchaseOrderID")
            Dim blntaxExtra As Boolean = astrtaxExtra(2)
            Dim blnVat As Boolean = astrVat(2)
            Dim blnGST As Boolean = astrGST(2)
            Dim dblWOTItemAmt As Double

            If (Not HttpContext.Current.Session("SessPO" & "_" & Guidid) Is Nothing) Then
                Dim dtOther As New DataTable
                Dim dtTax As New DataTable
                Dim arDr() As Data.DataRow
                Dim Dvother() As Data.DataRow

                dt = CType(HttpContext.Current.Session("SessPO" & "_" & Guidid), System.Data.DataTable)
                dtOther = CType(HttpContext.Current.Session("PurOrd_OthCharge" & "_" & Guidid), System.Data.DataTable)
                dtTax = CType(HttpContext.Current.Session("purOrdtax" & "_" & Guidid), System.Data.DataTable)

                arDr = dbac.fn_UpdateDetail_Dt_DX(dt)
                Dvother = dbac.fn_UpdateDetail_Dt_DX(dtOther)
                DvTax = dbac.fn_UpdateDetail_Dt_DX(dtTax)

                For intj = 0 To arDr.Length - 1
                    'dcltotalqty += CDbl(arDr(intj)("Qty"))
                    'dbltotalamt += CDbl(arDr(intj)("Amount"))

                    '''''''''''''''''''''''''''''''''''''''''''''''''''
                    Dim dbltotalamt As Double, dblAmountItem As Double
                    dcltotalqty += CDec(arDr(intj)("Qty"))
                    dbltotalamt = CDec(arDr(intj)("Qty")) * CDbl(arDr(intj)("Rate"))

                    'Calc Amount based TaxEXtra field
                    If blntaxExtra = True Then
                        If blnVat = True Or blnGST = True Then
                            dblAmountItem = dbltotalamt
                        Else
                            dblAmountItem = dbltotalamt
                        End If

                    Else
                        If blnVat = True Or blnGST = True Then
                            dblAmountItem = dbltotalamt / (1 + (CDbl(arDr(intj)("TaxPercent")) / 100))
                        Else
                            dblAmountItem = dbltotalamt / (1 + (CDbl(DvTax(0)("%")) / 100))
                        End If
                    End If
                    dblWOTItemAmt += dblAmountItem
                    ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                Next

                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                Dim dbltotothamt As Double, dbltottaxamt As Double, dbltotalItemAmount As Double, dbltotgrandamt As Double
                If (Not HttpContext.Current.Session("PurOrd_OthCharge" & "_" & Guidid) Is Nothing) Then
                    For intj = 0 To Dvother.Length - 1
                        If Dvother(intj)("OtherAmount") <> 0 Then
                            dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                        End If
                    Next
                End If

                If (Not HttpContext.Current.Session("purOrdtax" & "_" & Guidid) Is Nothing) Then
                    For intj = 0 To DvTax.Length - 1
                        dbltottaxamt += DvTax(intj)("Amount")
                        dbltotalItemAmount += DvTax(intj)("Ass.Value")
                    Next
                End If

                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

                Dim POID = Split(strparam, "~")
                STRDATA = POID(0)
                STRDATA &= "~"

                ds = dbac.fn_sp_DataSet("sp_00197_s_POItem_RecQty", POID(0))
                Dim strerrmsg As String = ""
                Dim dv_sub As Data.DataView
                Dim dv_base() As DataRow
                dv_base = dbac.fn_UpdateDetail_Dt(dt)

                dv_sub = ds.Tables(0).DefaultView
                'Ramakrishnan changes the checking Qty ,BasdQty>=Received Qty,BaseRecQty 24-Aug-2011
                For inti = 0 To dv_base.Length - 1
                    dv_sub = ds.Tables(0).DefaultView
                    dv_sub.RowFilter = "ItemID=" & dv_base(inti)("ItemId")
                    If dv_sub.Count > 0 Then
                        If CDbl(dv_sub(0)("Qty_Received")) > CDbl(dv_base(inti)("Qty")) Then
                            strerrmsg &= Chr(13) & dv_base(inti)("PartNumber") & " :" & " Qty should be >= " & Math.Round(dv_sub(0)("Qty_Received"), dv_base(inti)("uomscale"))
                        End If
                    End If
                    If strUomCtrl = "1" Then
                        If dv_sub.Count > 0 Then
                            If CDbl(dv_sub(0)("BaseQty_Received")) > CDbl(dv_base(inti)("BaseQty")) Then
                                strerrmsg &= Chr(13) & dv_base(inti)("PartNumber") & " :" & " BaseQty should be >= " & Math.Round(dv_sub(0)("BaseQty_Received"), dv_base(inti)("Baseuomscale"))
                            End If
                        End If
                    End If
                Next

                If (strerrmsg.Length > 0) Then
                    strError = strerrmsg & " (T.Inw.Qty)"
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, intVoucherID, strTraNo(1), 2, strError)
                    Return strerrmsg & " (T.Inw.Qty)"
                End If

                'delete
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

                Dim strparamdel As String
                Dim str
                strparamdel = CType(HttpContext.Current.Session("SessPOID" & "_" & Guidid), String)

                If (Not HttpContext.Current.Session("SessPOID" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("SessPOID" & "_" & Guidid), String)
                    If strparamdel.Trim <> "" Then
                        str = strparamdel.Split(",")
                        For inti = 0 To UBound(str)
                            strparamdel = dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(inti), 0)
                            ardata.Add(strparamdel)
                            arsql.Add("SP_00168_D_PurchaseOrder")
                        Next
                    End If
                End If

                Dim strsplit() As String
                If (Not HttpContext.Current.Session("PurOrd_OthCharge" & "_" & Guidid) Is Nothing) Then
                    strparamdel = CType(HttpContext.Current.Session("PurOrd_OthChargeID" & "_" & Guidid), String)
                    If strparamdel <> "" Then
                        strsplit = strparamdel.Split(",")
                        For inti = 0 To UBound(strsplit)
                            strparamdel = dbac.fn_concat("PurchaseOrderOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                            ardata.Add(strparamdel)
                            arsql.Add("USP_20185_D_purOrdOthcharge")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("purOrdtax" & "_" & Guidid) Is Nothing) Then
                    Dim DvTaxDel() As Data.DataRow
                    DvTaxDel = dtTax.Select("ICURRENT_AMD='D'")
                    If DvTaxDel.Length > 0 Then
                        For inti = 0 To DvTaxDel.Length - 1
                            STRDATA = dbac.fn_concat("PurchaseOrderTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTaxDel(inti)("PurchaseOrderTaxID"), 0)
                            ardata.Add(STRDATA)
                            arsql.Add("USP_20186_D_txPurOrder_Tax")
                        Next
                    End If
                End If
                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


                strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
                strparam = strparam.Replace("totqty", dcltotalqty)
                ' ''strparam = strparam.Replace("totamt", dbltotalamt)
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))

                dbltotgrandamt = dbltotalItemAmount + dbltotothamt + dbltottaxamt
                strparam = dbac.fn_StrReplace(strparam, "TotalAmount", dbltotalItemAmount)
                strparam = dbac.fn_StrReplace(strparam, "TotalTaxAmount", dbltottaxamt)
                strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
                strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", dbltotgrandamt)

                ardata.Add(strparam)
                arsql.Add("SP_00162_IU_tmPurchaseOrder")

                Dim Dv As New Data.DataView
                Dv = dt.DefaultView

                Dim arDrItemDet() As Data.DataRow
                arDrItemDet = dbac.fn_UpdateDetail_Dt_DX(dt)

                For inti = 0 To dt.Rows.Count - 1
                    If CDbl(dt.Rows(inti)("Rate")) <= 0 Then
                        strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " Rate Should be > 0 " & Chr(13)
                    End If
                Next
                'If strError <> "" Then
                '    Return strError
                'End If
                If strUomCtrl = "1" Then
                    For inti = 0 To dt.Rows.Count - 1
                        If CDbl(dt.Rows(inti)("BaseQty")) <= 0 Then
                            strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseQty Should be > 0 " & Chr(13)
                        End If
                    Next
                End If
                'If strError <> "" Then
                '    Return strError
                'End If
                If strUomCtrl = "1" Then
                    For inti = 0 To dt.Rows.Count - 1
                        If CDbl(dt.Rows(inti)("BaseRate")) <= 0 Then
                            strError &= "" & dt.Rows(inti)("PartNumber") & " : " & " BaseRate Should be > 0 " & Chr(13)
                        End If
                    Next
                End If
                If strError <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, intVoucherID, strTraNo(1), 2, strError)
                    Return strError
                End If

                For intj = 0 To Dvother.Length - 1
                    STRDATA = dbac.fn_concat("PurchaseOrderOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvother(intj)("PurchaseOrderOtherID"), 1)
                    STRDATA &= POID(0) & "~"
                    STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvother(intj)("OtherCharges_Id"), 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 0)
                    ardata.Add(STRDATA)
                    arsql.Add("USP_20183_IU_PurOrdOtherCharge")
                Next

                If (Not HttpContext.Current.Session("purOrdtax" & "_" & Guidid) Is Nothing) Then
                    For inti = 0 To DvTax.Length - 1
                        STRDATA = dbac.fn_concat("PurchaseOrderTaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("PurchaseOrderTaxID"), 1)
                        STRDATA &= POID(0) & "~"
                        STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, DvTax(inti)("TaxID"), 1)
                        STRDATA &= dbac.fn_concat("Percent", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, DvTax(inti)("%"), 1)
                        STRDATA &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round(CDbl(DvTax(inti)("Ass.Value")), 2), 1)
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Math.Round((CDbl(DvTax(inti)("Ass.Value")) / 100) * CDbl(DvTax(inti)("%")), 2), 0)

                        ardata.Add(STRDATA)
                        arsql.Add("USP_20184_IU_txPurOrder_Tax")
                    Next
                End If

                If dcltotalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, intVoucherID, strTraNo(1), 2, strretval)
                    Return strretval
                End If

                Dim dblamtother As Double = 0

                For inti = 0 To arDrItemDet.Length - 1

                    Dim dblamtitem As Double = 0
                    Dim dblTaxAmt As Double = 0
                    Dim dblItemtotalamt As Double

                    'Calc Amt and Tax& Amt Based on TaxXtra
                    If blntaxExtra = True Then
                        If blnVat = True Or blnGST = True Then
                            dblItemtotalamt = CDbl(arDrItemDet(inti)("Amount"))
                            dblTaxAmt = (dblItemtotalamt / 100) * arDrItemDet(inti)("TaxPercent")
                        Else
                            dblItemtotalamt = CDbl(arDrItemDet(inti)("Amount"))
                            dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                        End If

                    Else
                        If blnVat = True Or blnGST = True Then
                            dblItemtotalamt = CDbl(arDrItemDet(inti)("Amount")) / (1 + (CDbl(arDrItemDet(inti)("TaxPercent")) / 100))
                            dblTaxAmt = (dblItemtotalamt / 100) * arDrItemDet(inti)("TaxPercent")
                        Else
                            dblItemtotalamt = CDbl(arDrItemDet(inti)("Amount")) / (1 + (CDbl(DvTax(0)("%")) / 100))
                            dblTaxAmt = (dblItemtotalamt / 100) * DvTax(0)("%")
                        End If

                    End If

                    ' ''dblamtother = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)

                    dblamtother = ((dblItemtotalamt * dbltotothamt) / dblWOTItemAmt)
                    ' ''dbltotAmtExp = ((dblItemtotalamt * dbltototheexamt) / dblWOTItemAmt)
                    ' ''dblCostPrice = ((dblItemtotalamt + dblTaxAmt + dbltotAmtExp + dblamtother) / Dv(inti)("BaseQty"))

                    dblamtitem = dblItemtotalamt + dblamtother + dblTaxAmt
                    Dim StrDiscountpercent As Double
                    Dim StrDiscountAmount As Double
                    If IsDBNull(arDr(inti)("DiscountPercent")) Then
                        StrDiscountpercent = 0
                    Else
                        StrDiscountpercent = arDr(inti)("DiscountPercent")
                    End If
                    If IsDBNull(arDr(inti)("DiscountAmount")) Then
                        StrDiscountAmount = 0
                    Else
                        StrDiscountAmount = arDr(inti)("DiscountAmount")
                    End If



                    If IsDBNull(arDr(inti)("ItemRate")) Then
                        StrItemRate = 0
                    Else
                        StrItemRate = arDr(inti)("ItemRate")
                    End If

                    STRDATA = POID(0)
                    STRDATA &= "~"
                    STRDATA &= dbac.fn_concat("PurchaseOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDrItemDet(inti)("PODetailId"), 1)
                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("ItemId"), 1)
                    STRDATA &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrItemDet(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("BaseQty"), 1)
                    ''STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrItemDet(inti)("Amount"), 1)
                    STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("RateType"), 1)

                    STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblItemtotalamt, 1)
                    STRDATA &= dbac.fn_concat("Amount_Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblTaxAmt, 1)
                    STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblamtother, 1)
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dblamtitem, 1)
                    STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("TaxID"), 1)
                    'STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrItemDet(inti)("Rate"), 1)
                    STRDATA &= dbac.fn_concat("TransRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, arDrItemDet(inti)("BaseRate"), 1)
                    STRDATA &= dbac.fn_concat("TransQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("Qty"), 1)
                    STRDATA &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("UOMId"), 1)
                    STRDATA &= dbac.fn_concat("TransScale", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("uomscale"), 1)
                    STRDATA &= dbac.fn_concat("ItemDescription", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, arDrItemDet(inti)("ItemDescription"), 1)
                    STRDATA &= dbac.fn_concat("DiscountPercentage", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountpercent, 1)
                    STRDATA &= dbac.fn_concat("DiscountAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrDiscountAmount, 1)
                    STRDATA &= dbac.fn_concat("itemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, StrItemRate, 0)
                    ardata.Add(STRDATA)
                    arsql.Add("SP_00164_IU_txPurchaseOrder")
                Next

            End If

            strretval = dbac.fn_sp_Execute(arsql, ardata)

            If (strretval <> "-1" Or strretval <> "-100") And IsNumeric(strretval) Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PurchaseOrderID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, strTraID, strTraNo(1), 2)
                sb_SessClear()
            End If
            Return strretval

        Catch ex As Exception
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            Dim dt As System.Data.DataTable
            dt = CType(HttpContext.Current.Session("SessPO" & "_" & Guidid), System.Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            HttpContext.Current.Session("SessPO" & "_" & Guidid) = dt
            Return "1"
        Catch ex As Exception
            Return "1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strReturn As String
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            strReturn = (dbac.fn_sp_Execute("SP_00167_D_PurchaseOrder", strparam))
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "PurchaseOrderID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PURCHASEORDER, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function
    
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        'Try

        '    Dim ds As DataSet = New DataSet()

        '    Dim strRet As String = ""
        '    strparam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, HttpContext.Current.Session("branchid"), 1)
        '    strparam &= dbac.fn_concat("currentdt", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 0)
        '    ds = dbac.fn_sp_DataSet("sp_00169_S_ItemsDet", strparam)


        '    If Not ds Is Nothing Then
        '        If (ds.Tables(0).Rows.Count > 0) Then
        '            strRet = ds.Tables(0).Rows(0)("itemname") & "#"
        '            strRet &= ds.Tables(0).Rows(0)("itemid") & "#"
        '            If (Not IsDBNull(ds.Tables(0).Rows(0)("purchaserate"))) Then
        '                strRet &= ds.Tables(0).Rows(0)("purchaserate") & "#"
        '            Else
        '                strRet &= "0" & "#"
        '            End If
        '            strRet &= ds.Tables(0).Rows(0)("uomname") & "#"
        '            strRet &= ds.Tables(0).Rows(0)("uomid") & "#"
        '            strRet &= ds.Tables(0).Rows(0)("uomscale")
        '        Else
        '            strRet = "-100"
        '        End If
        '    Else
        '        strRet = "-100"
        '    End If
        '    Return strRet
        'Catch ex As Exception
        '    Return "-1"
        'End Try
        'sb_SessClear()
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessPOID" & "_" & Guidid) = Nothing
        'HttpContext.Current.Session("PurchaseOrderflag") = Nothing
        If Not (Session("SessPO" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessPO" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPO" & "_" & Guidid) = dt
        End If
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

            Dim intBaseUomId As Int16 = 0
            Dim intBaseUomscale As Int16 = 0
            Dim strBaseUom As String = ""
            Dim dblTaxPercent As Double
            Dim intTaxid As Integer
            Dim intIsService As Integer
            Dim strItemDesc As String = ""

            strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("sp_00169_S_ItemsDetPO", strParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    Dim stritemsplit() As String = ds.Tables(0).Rows(0)("Purchaserate").ToString.Split("$")
                    If stritemsplit.Length > 1 Then
                        dblItemRate = stritemsplit(0)
                    Else
                        dblItemRate = ds.Tables(0).Rows(0)("Purchaserate")
                    End If
                    intRateType = ds.Tables(0).Rows(0)("RateType")
                    strUOMName = ds.Tables(0).Rows(0)("Uom")
                    intUOMID = ds.Tables(0).Rows(0)("UomId")
                    intUOMScale = ds.Tables(0).Rows(0)("uomscale")

                    intBaseUomId = ds.Tables(0).Rows(0)("BaseUomId")
                    intBaseUomscale = ds.Tables(0).Rows(0)("Baseuomscale")
                    strBaseUom = ds.Tables(0).Rows(0)("BaseUom")
                    dblTaxPercent = RepNull(ds.Tables(0).Rows(0)("TaxPercent"))
                    intTaxid = RepNull(ds.Tables(0).Rows(0)("TaxID"))
                    intIsService = ds.Tables(0).Rows(0)("IsService")
                    strItemDesc = ds.Tables(0).Rows(0)("ItemDescription")
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & dblItemRate & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & intRateType & "^" & intBaseUomId & "^" & intBaseUomscale & "^" & strBaseUom & "^" & dblTaxPercent & "^" & intTaxid & "^" & intIsService & "^" & strItemDesc
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
     Public Function GetItemList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_10304_s_ItemName_PartNumber")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "ItemName", "ItemID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetTax(ByVal searchtest As String, ByVal Taxtype As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        'astrData.Add(dbac.fn_concat("Tax", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        'astrSql.Add("USP_TaxSearch")
        strparam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("Taxtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Taxtype, 0)
        astrData.Add(strparam)
        astrSql.Add("USP_TaxSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "TaxPercent", "TaxID")
        Return ret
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
Public Function GetSupplierGST(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim StateID As Integer
            Dim GSTApplicable As Integer
            Dim intGSTScheme As Integer
            Dim retstring As String = ""

            ds = dbac.fn_sp_DataSetTblNm("SP_02212_S_SupplierGST", strparam, "GST")

            If Not ds Is Nothing Then
                If (ds.Tables("GST").Rows.Count > 0) Then
                    StateID = RepNull(ds.Tables("GST").Rows(0)("StateID"))
                    GSTApplicable = RepNull(ds.Tables("GST").Rows(0)("GSTApplicable"))
                    intGSTScheme = RepNull(ds.Tables("GST").Rows(0)("GSTScheme"))
                End If
            End If

            retstring = StateID & "^" & GSTApplicable & "^" & intGSTScheme

            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    '<WebMethod(EnableSession:=True)> _
    'Public Function GetSuppAddress(ByVal Strparam As String) As String
    '    Try
    '        Dim dsSupAddress As New DataSet
    '        Dim dbac As New DBAccess.DBAccess
    '        Dim SuppID As Integer
    '        Dim retstring As String = ""
    '        Dim strAdd1 As String = ""
    '        Dim strAdd2 As String = ""
    '        Dim strCity As String = ""
    '        Dim strPincode As String = ""
    '        Dim strMobile As String = ""
    '        Dim strPhone As String = ""
    '        dsSupAddress = dbac.fn_sp_DataSetTblNm("SP_S_10413_SupplierDetail", Strparam, "SupAddress")
    '        If Not dsSupAddress Is Nothing Then
    '            If (dsSupAddress.Tables("SupAddress").Rows.Count > 0) Then
    '                strAdd1 = RepNull(dsSupAddress.Tables("SupAddress").Rows(0)("Address1"))
    '                strAdd2 = RepNull(dsSupAddress.Tables("SupAddress").Rows(0)("Address2"))
    '                strCity = RepNull(dsSupAddress.Tables("SupAddress").Rows(0)("City"))
    '                strPincode = RepNull(dsSupAddress.Tables("SupAddress").Rows(0)("Pincode"))
    '                strMobile = RepNull(dsSupAddress.Tables("SupAddress").Rows(0)("Mobile"))
    '                strPhone = RepNull(dsSupAddress.Tables("SupAddress").Rows(0)("Phone"))
    '            End If
    '        End If
    '        retstring = strAdd1 & "^" & strAdd2 & "^" & strCity & "^" & strPincode & "^" & strMobile & "^" & strPhone
    '        Return retstring
    '    Catch ex As Exception
    '    End Try
    'End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnExecutives(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            'strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData = dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_20382_Executivesearch", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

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
        Dim strData As String = ""
        strData = dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        astrData.Add(strData)
        astrSql.Add("SP_20383_Executivesearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("AG"), "Name", "ExecutiveID")
        Return ret


    End Function
    <WebMethod(EnableSession:=True)> _
     Public Function GetSupplierContact(ByVal searchtest As String, ByVal SupplierID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim StrData As String
            Dim cv As New ConvertDtToStr, ret As String
            StrData = dbac.fn_concat("SupContact", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            StrData &= dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, SupplierID, 0)
            astrData.Add(StrData)
            astrSql.Add("SP_S_10414_SupplierContactDetails")
            astrtblnm.Add("ExeContact")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            ret = cv.ConvertDtToStr(ds.Tables("ExeContact"), "SInchargeName", "SupplierContactID")
            Return ret
        Catch ex As Exception
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
     Public Function GetInchargeContac(ByVal strparam As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim StrData As String
            Dim cv As New ConvertDtToStr, result As String
            'StrData = dbac.fn_concat("SupplierContactID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_S_10415_SupplierContactDetails")
            astrtblnm.Add("ExeContact")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            result = ds.Tables("ExeContact").Rows(0)("SInchargePhone") & "^" & ds.Tables("ExeContact").Rows(0)("SinchargeEmail") & "^" & ds.Tables("ExeContact").Rows(0)("Designation")
            Return result
        Catch ex As Exception
        End Try
    End Function
End Class
