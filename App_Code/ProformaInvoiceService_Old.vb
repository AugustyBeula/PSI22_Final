Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ProformaInvoiceService_Old
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    ' Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim strResult As String
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strretval As String = ""

            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim inti As Integer
            Dim strError As String = ""

            dt = CType(HttpContext.Current.Session("SessPI" & "_" & Guidid), System.Data.DataTable)
            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("Rate")) <= 0 Then
                    strError &= "Part Number " & dt.Rows(inti)("PartNumber") & " Rate Should be > 0 " & Chr(13)
                End If
            Next

            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, "", "", 1, strError)
                Return strError
            End If

            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("IDisPer")) > 0 And CDbl(dt.Rows(inti)("CDisPer")) > 0 Then
                    strError &= dt.Rows(inti)("Partnumber") & " Give any one discount" & Chr(13)
                End If
            Next

            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, "", "", 1, strError)
                Return strError
            End If

            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("Qty")
                totalamt += dt.Rows(j)("Amount")
            Next

            Dim CurrentDate = Format(Now, "dd-MMM-yyyy")

            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("Proforma_OthCharge" & "_" & Guidid), System.Data.DataTable)

            Dim intj As Integer, dbltotothamt As Double
            Dim Dvother() As Data.DataRow
            Dvother = dbac.fn_UpdateDetail_Dt_X(dtother)
            'dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If (Not HttpContext.Current.Session("Proforma_OthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To Dvother.Length - 1
                    If Dvother(intj)("OtherAmount") > 0 Then
                        dbltotothamt += CDbl(dtother.Rows(intj)("OtherAmount"))
                    End If
                Next
            End If


            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", totalamt + dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", HttpContext.Current.Session("offset"))
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", HttpContext.Current.Session("empid"))
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", "")



            ardata.Add(strparam)
            'arsql.Add("SP_00441_IU_tmProformaInvoices")
            arsql.Add("SP_00441_IU_tmProformaInvoices_Old")

            For intj = 0 To Dvother.Length - 1
                STRDATA = dbac.fn_concat("ProformaInvoiceOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(intj)("OtherCharges_Id"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(intj)("OtherAmount"), 0)
                ardata.Add(STRDATA)
                'arsql.Add("SP_00443_IU_txProformaInvoices_Other")
                arsql.Add("SP_00443_IU_txProformaInvoices_Other_Old")
            Next

            Dim i As Int16
            Dim Dv() As Data.DataRow

            Dv = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0


            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, "", "", 1, strretval)
                Return strretval
            End If

            For i = 0 To Dv.Length - 1
                If totalamt <> 0 Then
                    amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / totalamt)
                    amtoth = ((Dv(i)("Amount") * dbltotothamt) / totalamt)
                End If
                STRDATA = dbac.fn_concat("ProformaInvoiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                STRDATA &= dbac.fn_concat("ProformaInvoiceID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("IDisPer"), 1)
                STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CDisPer"), 1)
                STRDATA &= dbac.fn_concat("ProformaInvoiceRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SaleRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("RateType"), 0)


                ardata.Add(STRDATA)
                'arsql.Add("SP_00442_IU_txProformaInvoices")
                arsql.Add("SP_00442_IU_txProformaInvoices_Old")
            Next

            strResult = dbac.fn_InsMasDet_RetAutos(arsql, ardata)
            If strResult.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strResult.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If
            Return strResult

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        sb_SessClear()
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Try
            ardata.Add(strparam)
            'arsql.Add("SP_00447_D_ProformaInvoices")
            arsql.Add("SP_00447_D_ProformaInvoices_Old")
            strReturn = dbac.fn_sp_Execute_Del(arsql, ardata)
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "ProformaInvoiceID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""

            End If

            Dim dt As System.Data.DataTable
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strretval As String = ""
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "ProformaInvoiceID")
            Dim strparamdel As String
            Dim inti As Int16
            Dim strsplit As String()
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(2)
            If (Not HttpContext.Current.Session("SessPIID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessPIID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("ProformaInvoiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        'arsql.Add("SP_00445_D_txProformaInvoices")
                        arsql.Add("SP_00445_D_txProformaInvoices_Old")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("Proforma_OthChargeID") Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("Proforma_OthChargeID"), String)
                If strparamdel.Trim <> "" Then
                    strsplit = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplit)
                        strparamdel = dbac.fn_concat("ProformaInvoiceOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(inti), 0)
                        ardata.Add(strparamdel)
                        'arsql.Add("SP_00446_D_txProformaInvoices_Other")
                        arsql.Add("SP_00446_D_txProformaInvoices_Other_Old")
                    Next
                End If
            End If



            strsplit = strparam.Split("~")

            Dim j As Integer
            Dim totalqty As Double = 0
            Dim totalamt As Double = 0
            Dim strError As String = ""

            dt = CType(HttpContext.Current.Session("SessPI" & "_" & Guidid), System.Data.DataTable)
            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("Rate")) <= 0 Then
                    strError &= "Part Number " & dt.Rows(inti)("PartNumber") & " Rate Should be > 0 " & Chr(13)
                End If
            Next
            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, strTraID, strTraNo(1), 2, strError)
                Return strError
            End If

            For inti = 0 To dt.Rows.Count - 1
                If CDbl(dt.Rows(inti)("IDisPer")) > 0 And CDbl(dt.Rows(inti)("CDisPer")) > 0 Then
                    strError &= dt.Rows(inti)("Partnumber") & " Give any one discount " & Chr(13)
                End If
            Next

            If strError <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, strTraID, strTraNo(1), 2, strError)
                Return strError
            End If


            For j = 0 To dt.Rows.Count - 1
                totalqty += dt.Rows(j)("Qty")
                totalamt += dt.Rows(j)("Amount")
            Next
            Dim CurrentDate = Format(Now, "dd-MMM-yyyy")

            Dim dtother As New Data.DataTable, intj As Integer, dbltotothamt As Double

            dtother = CType(HttpContext.Current.Session("Proforma_OthCharge" & "_" & Guidid), System.Data.DataTable)

            Dim Dvother() As Data.DataRow

            Dvother = dbac.fn_UpdateDetail_Dt_DX(dtother)

            If (Not HttpContext.Current.Session("Proforma_OthCharge" & "_" & Guidid) Is Nothing) Then
                For intj = 0 To Dvother.Length - 1
                    dbltotothamt += CDbl(Dvother(intj)("OtherAmount"))
                Next
            End If


            Dvother = dbac.fn_UpdateDetail_Dt_NDX(dtother)

            For inti = 0 To Dvother.Length - 1
                If Dvother(inti)("ProformaOtherID") > 0 Then
                    STRDATA = dbac.fn_concat("ProformaInvoiceOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(inti)("ProformaOtherID"), 1)
                Else
                    STRDATA = dbac.fn_concat("ProformaInvoiceOtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                End If
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("OtherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dvother(inti)("OtherCharges_Id"), 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dvother(inti)("OtherAmount"), 0)
                ardata.Add(STRDATA)
                arsql.Add("SP_00443_IU_txProformaInvoices_Other_Old")
            Next



            Dim Dv() As Data.DataRow, i As Int16

            Dv = dbac.fn_UpdateDetail_Dt(dt)

            Dim amtitm As Decimal = 0
            Dim amtoth As Decimal = 0


            If totalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, strTraID, strTraNo(1), 2, strretval)
                Return strretval
            End If

            For i = 0 To Dv.Length - 1
                If totalamt <> 0 Then
                    amtitm = Dv(i)("Amount") + ((Dv(i)("Amount") * dbltotothamt) / totalamt)
                    amtoth = ((Dv(i)("Amount") * dbltotothamt) / totalamt)
                End If
                STRDATA = dbac.fn_concat("ProformaInvoiceDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("pidetailId"), 1)
                STRDATA &= strsplit(0) & "~"
                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("ItemId"), 1)
                STRDATA &= dbac.fn_concat("ItemRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Rate"), 1)
                STRDATA &= dbac.fn_concat("ItemDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("IDisPer"), 1)
                STRDATA &= dbac.fn_concat("CustomerDiscount", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("CDisPer"), 1)
                STRDATA &= dbac.fn_concat("ProformaInvoiceRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SaleRate"), 1)
                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(i)("Qty"), 1)
                STRDATA &= dbac.fn_concat("Amount_Item", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                STRDATA &= dbac.fn_concat("Amount_Other", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtoth, 1)
                STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, amtitm, 1)
                STRDATA &= dbac.fn_concat("RateType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("RateType"), 0)

                ardata.Add(STRDATA)
                arsql.Add("SP_00442_IU_txProformaInvoices_OLd")
            Next


            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
            strparam = dbac.fn_StrReplace(strparam, "TotalQuantity", totalqty)
            strparam = dbac.fn_StrReplace(strparam, "TotalAmount", totalamt)
            strparam = dbac.fn_StrReplace(strparam, "TotalOtherAmount", dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "GrandTotalAmount", totalamt + dbltotothamt)
            strparam = dbac.fn_StrReplace(strparam, "CreatedOn", CurrentDate)
            strparam = dbac.fn_StrReplace(strparam, "Created_ExecutiveID", "")
            strparam = dbac.fn_StrReplace(strparam, "UpdatedOn", "")
            strparam = dbac.fn_StrReplace(strparam, "Updated_ExecutiveID", HttpContext.Current.Session("empid"))
            ardata.Add(strparam)
            arsql.Add("SP_00441_IU_tmProformaInvoices_OLD")





            strResult = dbac.fn_sp_Execute(arsql, ardata)

            If strResult = "1" And strResult <> "-1" And Not strResult.Contains("Already Exists") Then

                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PROFORMAINVOICE, strTraID, strTraNo(1), 2)
                sb_SessClear()
            End If

            Return strResult

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()

        HttpContext.Current.Session("SessPIID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("Proforma_OthChargeID" & "_" & Guidid) = Nothing
        ' HttpContext.Current.Session("proformainvoiceflag") = Nothing
        If Not (HttpContext.Current.Session("SessPI" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("SessPI" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPI" & "_" & Guidid) = dt
        End If

        If Not (HttpContext.Current.Session("Proforma_OthCharge" & "_" & Guidid) Is Nothing) Then
            Dim dt As Data.DataTable
            dt = CType(Session("Proforma_OthCharge" & "_" & Guidid), Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("Proforma_OthCharge" & "_" & Guidid) = dt
        End If
    End Sub
    <WebMethod(EnableSession:=True)> _
Public Function fn_GetPartNumberList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            'astrSql.Add("SP_ItemSearch")
            astrSql.Add("SP_ItemSearch_Old")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("AG"), "PartNumber", "itemid")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function fn_GetItemData(ByVal strparam As String) As String


        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim RateType As Integer
            Dim txt_Rate As TextBox

            strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))


            'ds = dbac.fn_sp_DataSetTblNm("sp_00448_S_ItemsDet", strparam, "ItD")
            ds = dbac.fn_sp_DataSetTblNm("sp_00448_S_ItemsDet_Old", strparam, "ItD")

            Dim intItemid As Integer = 0
            Dim dblrate As Double = 0
            Dim dblSaleRate As Double = 0
            Dim dblItmdis As Double = 0
            Dim dblcdis As Double = 0
            Dim struom As String
            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim Rate As Double = 0


            If Not ds Is Nothing Then
                If (ds.Tables("itd").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("itd").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("itd").Rows(0)("itemid"))

                    If Not IsDBNull(ds.Tables(0).Rows(0)("fixedrate")) Then
                        If ds.Tables(0).Rows(0)("fixedrate") > 0 Then
                            dblrate = RepNull(ds.Tables("itd").Rows(0)("fixedrate"))
                            Rate = RepNull(ds.Tables("itd").Rows(0)("fixedrate"))
                        Else
                            dblrate = 0
                        End If
                    End If


                    If Not IsDBNull(ds.Tables(0).Rows(0)("IDisPer")) Then
                        If ds.Tables(0).Rows(0)("IDisPer") > 0 Then
                            dblItmdis = RepNull(ds.Tables("itd").Rows(0)("IDisPer"))
                        Else
                            dblItmdis = 0
                        End If
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("CDisPer")) Then
                        If ds.Tables(0).Rows(0)("CDisPer") > 0 Then
                            dblcdis = RepNull(ds.Tables("itd").Rows(0)("CDisPer"))
                        Else
                            dblItmdis = 0
                        End If
                    End If


                    struom = RepNull(ds.Tables("itd").Rows(0)("uomname"))
                    intuomid = RepNull(ds.Tables("itd").Rows(0)("uomid"))
                    dblUOMScale = RepNull(ds.Tables("itd").Rows(0)("uomscale"))

                    intqty = 0



                    If Not IsDBNull(ds.Tables(0).Rows(0)("RateType")) Then
                        If ds.Tables(0).Rows(0)("RateType") = True Then
                            RateType = 1
                            dblSaleRate = RepNull(ds.Tables("itd").Rows(0)("rate"))
                            dblItmdis = 0
                            dblcdis = 0
                        Else
                            RateType = 0
                            dblSaleRate = CDec(Rate) - ((CDec(Rate) / 100) * ds.Tables(0).Rows(0)("idisper")) - ((CDec(Rate) / 100) * ds.Tables(0).Rows(0)("CDisPer"))
                            dblItmdis = RepNull(ds.Tables(0).Rows(0)("IDisPer"))
                            dblcdis = RepNull(ds.Tables(0).Rows(0)("CDisPer"))
                        End If

                        RateType = ds.Tables(0).Rows(0)("RateType")
                    End If
                End If
            End If

            retstring = strItem & "^" & intItemid & "^" & dblrate & "^" & dblSaleRate & "^" & dblItmdis & "^" & dblcdis & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intqty & "^" & RateType
            Return retstring


        Catch ex As Exception
            Return ex.Message
        End Try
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

End Class
