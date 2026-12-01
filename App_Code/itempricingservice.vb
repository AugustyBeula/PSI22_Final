Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class itempricingservice
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As System.Data.DataTable
        Dim dbac As New DBAccess.DBAccess
        Dim STRDATA As String
        Dim ardata As New ArrayList
        Dim strparambran() As String
        Dim strparamdel As String
        Dim arsql As New ArrayList
        Dim i As Int16
        Dim str
        Dim strright As String = ""
        Dim strRateRights() As String = strparam.Split("^")
        strparam = strRateRights(0)
        Guidid = strRateRights(4)
        strparambran = strparam.Split("~")
        Try

            If strparam = "" Then
                Return ""
            End If

            If (Not HttpContext.Current.Session("SessItemID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessItemID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    str = strparamdel.Split(",")
                    For i = 0 To UBound(str)
                        strparamdel = dbac.fn_concat("ItemRateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, str(i), 0)
                        ardata.Add(strparamdel)
                        arsql.Add("SP_00154_D_tmItemRates")
                    Next
                End If
            End If

            Dim strret As String = ""
            If (Not HttpContext.Current.Session("SessItem" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessItem" & "_" & Guidid), System.Data.DataTable)
                Dim Dv As New DataView
                Dv = dt.DefaultView
                STRDATA = ""
                For i = 0 To Dv.Count - 1

                    If Dv(i)("PurNewRateflag") = "1" Then
                        STRDATA = strparambran(0) & "~"
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("itemid"), 1)
                        STRDATA &= strparambran(1) & "~"
                        STRDATA &= dbac.fn_concat("PurchaseRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("purNewRate"), 1)
                        STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00151_I_tmItemRates_Pur")
                    End If
                    If Dv(i)("SalNewRateflag") = "1" Then
                        STRDATA = strparambran(0) & "~"
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("itemid"), 1)
                        STRDATA &= strparambran(1) & "~"
                        STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("SalNewRate"), 1)
                        STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00151_I_tmItemRates_Sale")
                    End If

                    If Dv(i)("StockNewRateflag") = "1" Then
                        STRDATA = strparambran(0) & "~"
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("itemid"), 1)
                        STRDATA &= strparambran(1) & "~"
                        STRDATA &= dbac.fn_concat("StockRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("StockNewRate"), 1)
                        STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00151_I_tmItemRates_Stock")
                    End If

                    'arsql.Add("SP_00151_U_tmItemRates")
                    If Dv(i)("purNewRate") = "" And Dv(i)("SalNewRate") = "" And Dv(i)("StockNewRate") = "" Then
                        strret &= "Item  " & Dv(i)("itemName")
                    End If

                    'If Dv(i)("PurNewRateflag") = "1" Then
                    If strRateRights(1) = "1" Then
                        If Dv(i)("purNewRate") = "" And Dv(i)("SalNewRate") = "" And Dv(i)("StockNewRate") = "" Then
                            strret &= "  NewPurRate "
                            strright = "1"
                        End If
                    End If
                    'If Dv(i)("SalNewRateflag") = "1" Then
                    If strRateRights(2) = "1" Then
                        If Dv(i)("purNewRate") = "" And Dv(i)("SalNewRate") = "" And Dv(i)("StockNewRate") = "" Then
                            If strright = "1" Then
                                strret &= " (or) NewSalRate "
                            Else
                                strret &= "  NewSalRate  "
                                strright = "1"
                            End If
                        End If
                    End If
                    'If Dv(i)("StockNewRateflag") = "1" Then
                    If strRateRights(3) = "1" Then
                        If Dv(i)("purNewRate") = "" And Dv(i)("SalNewRate") = "" And Dv(i)("StockNewRate") = "" Then
                            If strright = "1" Then
                                strret &= " (or) NewStockRate "
                            Else
                                strret &= " NewStockRate  "
                            End If
                        End If
                    End If
                    If Dv(i)("purNewRate") = "" And Dv(i)("SalNewRate") = "" And Dv(i)("StockNewRate") = "" Then
                        strret &= " Should be > 0  " & Chr(13)
                        strright = ""
                    End If

                Next
                If (strret.Trim <> "") Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ITEMPRICING, "", "", 2, strret)
                    Return strret
                End If

                If (arsql.Count >= 1) Then
                    strret = dbac.fn_sp_Execute(arsql, ardata)
                    If (strret = "1") Then
                        sb_SessClear()
                        Return strret
                    Else
                        Return "-1"
                    End If
                Else
                    Return "1"
                End If
            End If
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessItemID" & "_" & Guidid) = Nothing
        'HttpContext.Current.Session("ItemPricingflag") = Nothing
        If Not (Session("SessItem" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessItem" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessItem" & "_" & Guidid) = dt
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
   Public Function GetItemList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_PartNumberSearch")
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
    Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim hidBranchID As String = ""
            Dim txtItemName As String = ""
            Dim txtItemID As String = ""
            Dim txtPurRate As String = ""
            Dim txtPurDate As String = ""
            Dim itemdate As String = dbac.fn_StrRetVal(strParam, "CurDate")
            Dim txtItemRateId As String = ""
            Dim txtSalesRate As String = ""
            Dim txtSalesDate As String = ""
            Dim txtStockRate As String = ""
            Dim txt_StockDate As String = ""
            Dim txtPartNumber As String = ""

            'strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("SP_00153_s_tmItemRates", strParam)

            Dim strdt As String = "" 'dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            If Not ds Is Nothing Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    hidBranchID = HttpContext.Current.Session("BranchID")

                    If Not IsDBNull(ds.Tables(0).Rows(0)("Name")) Then
                        txtItemName = ds.Tables(0).Rows(0)("Name")
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("ItemCode")) Then
                        txtPartNumber = ds.Tables(0).Rows(0)("ItemCode")
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("ItemId")) Then
                        txtItemID = ds.Tables(0).Rows(0)("ItemId")
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("PurRate")) Then
                        Dim arpurrate() As String
                        If (ds.Tables(0).Rows(0)("PurRate").ToString.IndexOf("$") > -1) Then
                            arpurrate = ds.Tables(0).Rows(0)("PurRate").ToString.Split("$")
                            txtPurRate = arpurrate(0)
                            txtPurDate = arpurrate(1)
                        Else
                            txtPurRate = 0
                            txtPurDate = strdt
                        End If
                    Else
                        txtPurRate = 0
                        txtPurDate = strdt
                    End If
                    If itemdate = txtPurDate Then
                        txtItemRateId = ds.Tables(0).Rows(0)("itemrateid")
                    Else
                        txtItemRateId = 0
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("SaleRate")) Then
                        Dim arsalerate() As String
                        If (ds.Tables(0).Rows(0)("SaleRate").ToString.IndexOf("$") > -1) Then
                            arsalerate = ds.Tables(0).Rows(0)("SaleRate").ToString.Split("$")
                            txtSalesRate = arsalerate(0)
                            txtSalesDate = arsalerate(1)
                        Else
                            txtSalesRate = 0
                            txtSalesDate = strdt
                        End If
                    Else
                        txtSalesRate = 0
                        txtSalesDate = strdt
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("StockRate")) Then

                        Dim arstockrate() As String
                        If (ds.Tables(0).Rows(0)("StockRate").ToString.IndexOf("$") > -1) Then
                            arstockrate = ds.Tables(0).Rows(0)("StockRate").ToString.Split("$")
                            txtStockRate = arstockrate(0)
                            txt_StockDate = arstockrate(1)

                        Else
                            txtStockRate = 0
                            txt_StockDate = strdt
                        End If
                    Else
                        txtStockRate = 0
                        txt_StockDate = strdt
                    End If
                End If
            End If
            retstring = hidBranchID & "^" & txtItemName & "^" & txtItemID & "^" & txtPurRate & "^" & txtPurDate & "^" & txtItemRateId & "^" & txtSalesRate & "^" & txtSalesDate & "^" & txtStockRate & "^" & txt_StockDate & "^" & txtPartNumber
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetItemDetails(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim hidBranchID As String = ""
            Dim txtItemName As String = ""
            Dim txtItemID As String = ""
            Dim txtPurRate As String = ""
            Dim txtPurDate As String = ""
            Dim itemdate As String = dbac.fn_StrRetVal(strParam, "CurDate")
            Dim txtItemRateId As String = ""
            Dim txtSalesRate As String = ""
            Dim txtSalesDate As String = ""
            Dim txtStockRate As String = ""
            Dim txt_StockDate As String = ""
            Dim txtPartNumber As String = ""

            'strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSet("SP_00153_s_tmItemRatesGetItems", strParam)

            Dim strdt As String = "" 'dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
            If Not ds Is Nothing Then

                If (ds.Tables(0).Rows.Count > 0) Then
                    hidBranchID = HttpContext.Current.Session("BranchID")

                    If Not IsDBNull(ds.Tables(0).Rows(0)("Name")) Then
                        txtItemName = ds.Tables(0).Rows(0)("Name")
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("ItemCode")) Then
                        txtPartNumber = ds.Tables(0).Rows(0)("ItemCode")
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("ItemId")) Then
                        txtItemID = ds.Tables(0).Rows(0)("ItemId")
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("PurRate")) Then
                        Dim arpurrate() As String
                        If (ds.Tables(0).Rows(0)("PurRate").ToString.IndexOf("$") > -1) Then
                            arpurrate = ds.Tables(0).Rows(0)("PurRate").ToString.Split("$")
                            txtPurRate = arpurrate(0)
                            txtPurDate = arpurrate(1)
                        Else
                            txtPurRate = 0
                            txtPurDate = strdt
                        End If
                    Else
                        txtPurRate = 0
                        txtPurDate = strdt
                    End If
                    If itemdate = txtPurDate Then
                        txtItemRateId = ds.Tables(0).Rows(0)("itemrateid")
                    Else
                        txtItemRateId = 0
                    End If

                    If Not IsDBNull(ds.Tables(0).Rows(0)("SaleRate")) Then
                        Dim arsalerate() As String
                        If (ds.Tables(0).Rows(0)("SaleRate").ToString.IndexOf("$") > -1) Then
                            arsalerate = ds.Tables(0).Rows(0)("SaleRate").ToString.Split("$")
                            txtSalesRate = arsalerate(0)
                            txtSalesDate = arsalerate(1)
                        Else
                            txtSalesRate = 0
                            txtSalesDate = strdt
                        End If
                    Else
                        txtSalesRate = 0
                        txtSalesDate = strdt
                    End If
                    If Not IsDBNull(ds.Tables(0).Rows(0)("StockRate")) Then

                        Dim arstockrate() As String
                        If (ds.Tables(0).Rows(0)("StockRate").ToString.IndexOf("$") > -1) Then
                            arstockrate = ds.Tables(0).Rows(0)("StockRate").ToString.Split("$")
                            txtStockRate = arstockrate(0)
                            txt_StockDate = arstockrate(1)

                        Else
                            txtStockRate = 0
                            txt_StockDate = strdt
                        End If
                    Else
                        txtStockRate = 0
                        txt_StockDate = strdt
                    End If
                End If
            End If
            retstring = hidBranchID & "^" & txtItemName & "^" & txtItemID & "^" & txtPurRate & "^" & txtPurDate & "^" & txtItemRateId & "^" & txtSalesRate & "^" & txtSalesDate & "^" & txtStockRate & "^" & txt_StockDate & "^" & txtPartNumber
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

End Class
