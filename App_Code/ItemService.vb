
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ItemService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Public Shared ItemId As String
    Public Shared ItemCode As String
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
     Public Overridable Overloads Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim ds As New DataSet
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arSqlDS As String()
            Dim strData As String
            Dim strSql As String
            Dim astrData As String()
            Dim astrSql As String()
            Dim intCnt As Integer
            'Selvakumar
            Dim strArrParam As String
            Dim strSqlDs As String()
            Dim intType As Integer
            Dim strResult As String
            Dim dtItem As System.Data.DataTable
            Dim strcode As String = ""
            Dim flag As Integer = 0

            'Selvakumar
            Dim qtysplit() As String = strparam.Split("#")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            strSqlDs = strparam.Split("?")
            strArrParam = strSqlDs(0)
            intType = strSqlDs(1)
            'dbac.OpenDatabase()
            'dbac.BeginDBTransaction()

            If intType = 1 Then 'Selvakumar
                arSqlDS = strArrParam.Split("^")
                strSql = arSqlDS(0)
                strData = arSqlDS(1)

                astrData = strData.Split("|")
                astrSql = strSql.Split(",")
                Dim strBaseItemID As String = dbac.fn_StrRetVal(astrData(0), "BaseItemID")
                Dim strBData As String
                Dim dsBItem As New DataSet
                strBData = dbac.fn_concat("BaseItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strBaseItemID, 1)
                strBData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                dsBItem = dbac.fn_sp_DataSetTblNm("USP_50021_S_BaseItem", strBData, "BaseItem")
                If Not dsBItem Is Nothing Then
                    If dsBItem.Tables("BaseItem").Rows.Count > 0 Then
                        Dim intBItemID As Integer
                        intBItemID = dsBItem.Tables("BaseItem").Rows(0)("CItemID")
                        If intBItemID > 0 Then
                            Return "Selected Base Part No - " & dsBItem.Tables("BaseItem").Rows(0)("BPartNo") & " Allready Refered in - " & dsBItem.Tables("BaseItem").Rows(0)("CPartNO")
                        End If
                    End If
                End If

                For intCnt = LBound(astrData) To UBound(astrData)
                    arData.Add(astrData(intCnt))
                Next

                arSql.Add("SP_00233_IUD_mItems_Ret")
                arSql.Add("SP_00234_IU_mxItem_Attributes_1")

                For intCnt = 1 To CInt(astrSql(0))
                    arSql.Add("SP_00235_IU_mxItem_Attributes_2")
                Next

                arSql.Add("SP_00225_IU_mxItem_Properties_1")

                For intCnt = 1 To CInt(astrSql(1))
                    arSql.Add("SP_00226_IU_mxItem_Properties_2")
                Next

                For intCnt = 1 To CInt(astrSql(2))
                    arSql.Add("SP_00229_IU_mxItems")
                Next
                '    Return (dbac.fn_InsMasDet_RetAutos(arSql, arData))
                'Catch ex As Exception
                '    Return "-1"
                'End Try
                'Dim strResult As String


                strResult = dbac.fn_InsMasDet_RetAutos(arSql, arData)
                ItemId = "New Item"
                ItemCode = dbac.fn_StrRetVal(strparam, "ItemCode")
            Else

                dtItem = CType(HttpContext.Current.Session("SessMulItem" & "_" & Guidid), System.Data.DataTable)
                Dim arSQLDup As New ArrayList
                Dim arDataDup As New ArrayList
                Dim arTblDup As New ArrayList
                Dim strDataDup As String
                For inti As Integer = 0 To dtItem.Rows.Count - 1
                    strDataDup = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtItem.Rows(inti)("Code"), 0)
                    arSQLDup.Add("SP_10922_S_MItemDuplication")
                    arDataDup.Add(strDataDup)
                    arTblDup.Add("ItemDup" & CStr(inti))
                Next
                Dim intIndex As Integer
                Dim strError As String = ""
                ds = dbac.fn_sp_DataSetTblNm(arSQLDup, arDataDup, arTblDup)

                If Not ds Is Nothing Then
                    For intIndex = 0 To dtItem.Rows.Count - 1
                        If Not ds.Tables("ItemDup" & CStr(intIndex)) Is Nothing Then
                            If ds.Tables("ItemDup" & CStr(intIndex)).Rows.Count > 0 Then
                                If Not IsDBNull(ds.Tables("ItemDup" & CStr(intIndex)).Rows(0)("ItemCode")) Then
                                    strError &= ds.Tables("ItemDup" & CStr(intIndex)).Rows(0)("ItemCode") & " - Already existing" & Chr(13)
                                End If
                            End If
                        End If
                    Next
                End If

                If strError <> "" Then
                    Return strError
                End If

                For inti As Integer = 0 To dtItem.Rows.Count - 1
                    strparam = dbac.fn_StrReplace(strparam, "ItemCode", dtItem.Rows(inti)("Code"))
                    strparam = dbac.fn_StrReplace(strparam, "Name", dtItem.Rows(inti)("DisplayName"))
                    'strparam = dbac.fn_StrReplace(strparam, "Property1", dtItem.Rows(inti)("DisplayName"))

                    strSqlDs = strparam.Split("?")
                    strArrParam = strSqlDs(0)
                    'intType = strSqlDs(1)

                    arSqlDS = strArrParam.Split("^")
                    strSql = arSqlDS(0)
                    strData = arSqlDS(1)

                    astrData = strData.Split("|")
                    astrSql = strSql.Split(",")

                    'astrData(4) = dbac.fn_StrReplace(astrData(4), "Value", dtItem.Rows(inti)("DisplayName"))

                    For intCnt = LBound(astrData) To UBound(astrData)
                        arData.Add(astrData(intCnt))
                    Next

                    arSql.Add("SP_00233_IUD_mItems_Ret")
                    arSql.Add("SP_00234_IU_mxItem_Attributes_1")

                    For intCnt = 1 To CInt(astrSql(0))
                        arSql.Add("SP_00235_IU_mxItem_Attributes_2")
                    Next

                    arSql.Add("SP_00225_IU_mxItem_Properties_1")

                    For intCnt = 1 To CInt(astrSql(1))
                        arSql.Add("SP_00226_IU_mxItem_Properties_2")
                    Next

                    For intCnt = 1 To CInt(astrSql(2))
                        arSql.Add("SP_00229_IU_mxItems")
                    Next
                    strResult = dbac.fn_InsMasDet_RetAutos(arSql, arData)
                    arSql.Clear()
                    arData.Clear()
                    'If strResult = "-100" Then
                    '    flag = 1
                    '    Exit For
                    'End If
                Next

            End If

            'If flag = 1 Then
            '    dbac.RollbackDBTransaction()
            'End If

            'dbac.CommitDBTransaction()
            Session("Row") = "New Item"
            'ItemId = "New Item"
            'ItemCode = dtItem.Rows(0)("Code")
            If strResult = "-1" Then
                Return strResult
            Else
                Return strResult
            End If

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            Return "-1"
        End Try


    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete

        Try

            Dim arSql As New ArrayList
            Dim arData As New ArrayList

            arSql.Add("SP_00233_IUD_mItems_Ret")
            arData.Add(strparam)

            Return (dbac.fn_sp_Execute_Del(arSql, arData))
        Catch ex As Exception
            Return ex.Message
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
     Public Overridable Overloads Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate

        Try
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arSqlDS As String()
            Dim strData As String
            Dim strSql As String
            Dim astrData As String()
            Dim astrSql As String()
            Dim intCnt As Integer
            Dim qtysplit() As String = strparam.Split("#")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)

            arSqlDS = strparam.Split("^")
            strSql = arSqlDS(0)
            strData = arSqlDS(1)

            astrData = strData.Split("|")
            astrSql = strSql.Split(",")

            Dim strBaseItemID As String = dbac.fn_StrRetVal(astrData(0), "BaseItemID")
            Dim strItemIDB As String = dbac.fn_StrRetVal(astrData(0), "ItemID")
            Dim strBData As String
            Dim dsBItem As New DataSet
            strBData = dbac.fn_concat("BaseItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strBaseItemID, 1)
            strBData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemIDB, 0)
            dsBItem = dbac.fn_sp_DataSetTblNm("USP_50021_S_BaseItem", strBData, "BaseItem")
            If Not dsBItem Is Nothing Then
                If dsBItem.Tables("BaseItem").Rows.Count > 0 Then
                    Dim intBItemID As Integer
                    intBItemID = dsBItem.Tables("BaseItem").Rows(0)("CItemID")
                    If intBItemID > 0 Then
                        Return "Selected Base Part No - " & dsBItem.Tables("BaseItem").Rows(0)("BPartNo") & " Allready Refered in - " & dsBItem.Tables("BaseItem").Rows(0)("CPartNO")
                    End If
                End If
                If dsBItem.Tables("BaseItem1").Rows.Count > 0 Then
                    Dim intBItemID As Integer
                    intBItemID = dsBItem.Tables("BaseItem1").Rows(0)("ItemID")
                    If intBItemID > 0 Then
                        Return "This Item -  " & dsBItem.Tables("BaseItem1").Rows(0)("PartNo") & "  Allready Refered for Base Item"
                    End If
                End If
            End If

            'Ramakrishnan checking stock for IsActive=False 21-Dec-2011
            Dim strIsActive As String
            Dim strItemID As String
            Dim astrIsAct() As String = astrData(0).Split("~")
            Dim astrIsAct2() As String = astrIsAct(8).Split("$")
            Dim astrItemID() As String = astrIsAct(0).Split("$")
            strIsActive = astrIsAct2(2)
            strItemID = astrItemID(2)
            If strIsActive <> "1" Then
                Dim str As String = sb_stockchecking(strItemID)
                If str <> "" Then
                    Return str
                End If
            End If
            For intCnt = LBound(astrData) To UBound(astrData)
                arData.Add(astrData(intCnt))
            Next

            arSql.Add("SP_00233_IUD_mItems_Ret")
            arSql.Add("SP_00234_IU_mxItem_Attributes_1")

            For intCnt = 1 To CInt(astrSql(0))
                arSql.Add("SP_00235_IU_mxItem_Attributes_2")
            Next

            arSql.Add("SP_00225_IU_mxItem_Properties_1")

            For intCnt = 1 To CInt(astrSql(1))
                arSql.Add("SP_00226_IU_mxItem_Properties_2")
            Next

            For intCnt = 1 To CInt(astrSql(2))
                arSql.Add("SP_00229_IU_mxItems")
            Next

            Session("Row") = strItemID
            ItemId = strItemID
            Return (dbac.fn_sp_Execute(arSql, arData))

        Catch ex As Exception
            Return "-1"
        End Try

    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("itemflag") Is Nothing) Then
                Session("itemflag") = Nothing
            End If
            'Selvakumar - 4-Feb-2011
            Dim dt As System.Data.DataTable
            dt = CType(HttpContext.Current.Session("SessMulItem" & "_" & Guidid), System.Data.DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            HttpContext.Current.Session("SessMulItem" & "_" & Guidid) = dt
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Overridable Overloads Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
       Public Overridable Overloads Function fnGetProperties(ByVal strGroup As String) As String

        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim ds As New DataSet
        Dim dr As DataRow
        Dim strData As String = ""

        arSql.Add("SP_00082_S_aItemProperties_Data")
        arData.Add("@PropertyGroup" & "$" & DBAccess.DBAccess.EnumDbtype.DbTypeVarChar & "$" & strGroup)

        ds = dbac.fn_sp_DataSet(arSql, arData)

        If Not ds Is Nothing Then

            If ds.Tables(0).Rows.Count > 0 Then

                For Each dr In ds.Tables(0).Rows
                    strData &= "#" & dr(0) & "^" & dr(1) & "^" & dr(2)
                Next
                strData = Right(strData, Len(strData) - 1)
            End If


        End If

        Return strData
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Overridable Overloads Function fnGetAttributes(ByVal strGroup As String) As String

        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim ds As New DataSet
        Dim dr As DataRow
        Dim strData As String = ""

        arSql.Add("SP_00222_S_aItemAttributes_Data")
        arData.Add("@PropertyGroup" & "$" & DBAccess.DBAccess.EnumDbtype.DbTypeVarChar & "$" & strGroup)

        ds = dbac.fn_sp_DataSet(arSql, arData)

        If Not ds Is Nothing Then
            If ds.Tables(0).Rows.Count > 0 Then

                For Each dr In ds.Tables(0).Rows
                    strData &= "#" & dr(0) & "^" & dr(1) & "^" & dr(2)
                Next
                strData = Right(strData, Len(strData) - 1)
            End If
        End If
        Return strData
    End Function

    Public Function sb_stockchecking(ByVal ItemID As String) As String
        Dim strdata As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrNme As New ArrayList
        Dim dsStock As New DataSet
        Dim i As Integer
        Try
            strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strdata &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strdata &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ItemID, 1)
            strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
            strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strdata &= dbac.fn_concat("RepType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strdata &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strdata &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strdata &= dbac.fn_concat("strWHProp", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strdata &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, "", 1)
            strdata &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)

            astrData.Add(strdata)
            astrSql.Add("sp_00842_S_Stock")
            astrNme.Add("AvailStock")
            dsStock = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
            If Not dsStock Is Nothing Then
                If dsStock.Tables("AvailStock").Rows.Count > 0 Then
                    For i = 0 To dsStock.Tables("AvailStock").Rows.Count - 1
                        If dsStock.Tables("AvailStock").Rows(i)("stock") > 0 Then
                            Return "InActive Item should be Nil Stock"
                        End If
                    Next
                End If
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    '
    <WebMethod(EnableSession:=True)> _
Public Function fnGetPartNo(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_ItemSearch")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function fnGetComodityCode(ByVal strCodeName As String) As String
        Try
            Dim ds As New DataSet
            Dim astrSql As New ArrayList
            Dim astrData As New ArrayList
            Dim astrtblnam As New ArrayList
            Dim res As String = ""
            Dim intI As Integer
            Dim intJ As Integer
            astrData.Add(dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strCodeName, 0))
            astrSql.Add("SP_01346_GetComodityCode")
            astrtblnam.Add("dtComCode")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnam)
            If Not ds Is Nothing Then
                If ds.Tables("dtComCode").Rows.Count > 0 Then
                    For intI = 0 To ds.Tables("dtComCode").Rows.Count - 1
                        Dim res1 = ""
                        For intJ = 0 To ds.Tables("dtComCode").Columns.Count - 1
                            If res1 = "" Then
                                res1 = ds.Tables("dtComCode").Rows(intI)(intJ)
                            Else
                                res1 &= "^" & ds.Tables("dtComCode").Rows(intI)(intJ)
                            End If
                        Next
                        res &= res1 & "#"
                    Next
                End If
            End If
            Dim result = res.Remove(res.Length - 1, 1)
            Return result
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class

