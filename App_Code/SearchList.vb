Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.IO

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class SearchList
    Inherits System.Web.Services.WebService
    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemData(ByVal searchtest As String) As String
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
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetCustData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        'astrData.Add(dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        'astrSql.Add("SP_CustSearch")
        strparam = dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
        astrData.Add(strparam)
        astrSql.Add("SP_01132_s_CustSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Name", "CustomerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetSuppData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("SupplierName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_SuppSearch")
        astrtblnm.Add("Supplier")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("Supplier"), "Name", "SupplierID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetSupCusExeData(ByVal searchtest As String, ByVal searchdelivery As Int16) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String
        Dim ret As String = ""
        If searchdelivery = 1 Then
            astrData.Add(dbac.fn_concat("SupplierName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_01131_s_SuppSearch")
            astrtblnm.Add("Supplier")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Supplier"), "Name", "SupplierID")
        ElseIf searchdelivery = 2 Then
            strparam = dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            astrData.Add(strparam)
            astrSql.Add("SP_01132_s_CustSearch")
            astrtblnm.Add("Customer")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Customer"), "Name", "CustomerID")
        ElseIf searchdelivery = 3 Then
            strparam = dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            astrData.Add(strparam)
            astrSql.Add("SP_01133_s_ExecSearch")
            astrtblnm.Add("Executive")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")
        End If
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetLedgerOpen(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_LedgerSearch")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("OpenLedger"), "Name", "FA_LedgerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function GetLedgervoucher(ByVal searchtest As String, ByVal ACtype As String, ByVal FA_VoucherTypeID As String) As String
        Dim ds As Data.DataSet
        Dim strparam As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        strparam = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ACtype, 1)
        strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, FA_VoucherTypeID, 1)
        strparam &= dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        'strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
        astrData.Add(strparam)
        astrSql.Add("SP_VocLedgerSearch")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("OpenLedger"), "Name", "FA_LedgerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function fnCustomers(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("CustomerName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01210_S_Customers", strData, "Customer")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Customer"), "Name", "CustomerID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    'Contact Search List

    <WebMethod(EnableSession:=True)> _
         Public Function fnCustContacts(ByVal searchtest As String, ByVal CustID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            If searchtest <> "" Then
                strData = dbac.fn_concat("CustomerID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustID, 1)
                strData &= dbac.fn_concat("ContactName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_01211_S_CustContacts", strData, "Contact")
            Else
                strData = dbac.fn_concat("CustomerID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CustID, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_01211_S_CustContactsAll", strData, "Contact")
            End If
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Contact"), "Name", "CustomerContactID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    ' MachineGroup Search List

    <WebMethod(EnableSession:=True)> _
     Public Function fnMachineGroup(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("MachineGroupName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01212_S_MachineGroups", strData, "MachineGroup")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("MachineGroup"), "Name", "MachineGroupID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    ' Executive Search List
    <WebMethod(EnableSession:=True)> _
     Public Function fnExecutives(ByVal searchtest As String) As String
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


    ' MachineGroup Items Search

    <WebMethod(EnableSession:=True)> _
     Public Function fnMachineGroupItem(ByVal searchtest As String, ByVal strMachineID As String, ByVal Aoption As Int16) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            Dim cv As New ConvertDtToStr
            If Aoption = 1 Then
                strData = dbac.fn_concat("MachineGroupID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strMachineID, 1)
                strData &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_01216_s_MachineItems", strData, "MachineGItem")
                ret = cv.ConvertDtToStr(ds.Tables("MachineGItem"), "PartNumber", "ItemID")
            ElseIf Aoption = 0 Then
                strData = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_ItemSearch", strData, "Items")
                If Not ds Is Nothing Then
                    ret = cv.ConvertDtToStr(ds.Tables("Items"), "PartNumber", "itemid")
                End If
            End If
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    'Stock Object Stock Display

    <WebMethod(EnableSession:=True)> _
     Public Function fnStockObject(ByVal strParam As String) As String
        Try
            Dim strParamSplit() As String = strParam.Split("~")
            Dim itemid() As String = strParamSplit(0).Split("$")
            Dim voucherID() As String = strParamSplit(1).Split("$")
            Dim txtPhysicalStock As String = "0"
            Dim txtAvailableStock As String = "0"
            Dim txtReservedStock As String = "0"
            Dim ds As New DataSet
            Dim strdata As String
            Dim stockpointid As Integer = ConfigurationManager.AppSettings("StockPointID")
            Dim dbac As New DBAccess.DBAccess
            strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 1)
            strdata &= dbac.fn_concat("StockPoint", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stockpointid, 1)
            strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, itemid(2), 1)
            strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, voucherID(2), 1)
            strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.QUOTATION, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00841_S_Stock", strdata, "stock")
            If (Not ds Is Nothing) Then
                If (ds.Tables("stock").Rows.Count > 0) Then
                    txtPhysicalStock = ds.Tables("stock").Rows(0)("stock")
                    txtAvailableStock = ds.Tables("stock").Rows(0)("stock")
                    txtReservedStock = "0"
                End If
            End If
            Return txtPhysicalStock & "^" & txtAvailableStock & "^" & txtReservedStock
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnLastVNO(ByVal strTableName As String) As Long
        Try
            Dim ds As New DataSet
            Dim strdata As String
            Dim lngLastVNo As Long
            Dim dbac As New DBAccess.DBAccess
            strdata = dbac.fn_concat("TabNam", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strTableName, 1)
            strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            strdata &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_MaxVocNo", strdata, "LastVNo")
            If (Not ds Is Nothing) And ds.Tables("LastVNo").Rows.Count > 0 Then
                lngLastVNo = ds.Tables("LastVNo").Rows(0)("LastNO")
            End If
            Return lngLastVNo
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
       Public Function fnLastVNO_FA(ByVal strTableName As String, ByVal intVoucherTypeID As Integer, ByVal intCompanyID As Integer) As Long
        Try
            Dim ds As New DataSet
            Dim strdata As String
            Dim lngLastVNo As Long
            Dim dbac As New DBAccess.DBAccess
            strdata = dbac.fn_concat("TabNam", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strTableName, 1)
            strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strdata &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            strdata &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherTypeID, 1)
            strdata &= dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intCompanyID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_FA_MaxVocNo", strdata, "LastVNo")
            If (Not ds Is Nothing) And ds.Tables("LastVNo").Rows.Count > 0 Then
                lngLastVNo = ds.Tables("LastVNo").Rows(0)("LastNO")
            End If
            Return lngLastVNo
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function fnLastJobNO(ByVal strTableName As String) As Long
        Try
            Dim ds As New DataSet
            Dim strdata As String
            Dim lngLastVNo As Long
            Dim dbac As New DBAccess.DBAccess
            strdata = dbac.fn_concat("TabNam", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strTableName, 1)
            strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
            strdata &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("branchid"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_MaxJobNo", strdata, "LastJNo")
            If (Not ds Is Nothing) And ds.Tables("LastJNo").Rows.Count > 0 Then
                lngLastVNo = ds.Tables("LastJNo").Rows(0)("LastNO")
            End If
            Return lngLastVNo
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Function UsrctrlPartNumber(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("PartNumber", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        'astrSql.Add("SP_10302_s_PartNumber")
        astrSql.Add("SP_10302_NonServiceItem_PartNumber")
        astrtblnm.Add("RPPart")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("RPPart"), "PartNumber", "ItemID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function UsrctrlItemName(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        'astrSql.Add("SP_10303_s_ItemName")
        astrSql.Add("SP_10303_NonService_ItemName")
        astrtblnm.Add("RPItem")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("RPItem"), "ItemName", "ItemID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function Usrctrlpropertyvalue(ByVal searchtest As String, ByVal strPropertyID As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        strparam = dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strPropertyID, 1)
        strparam &= dbac.fn_concat("PropertyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        astrData.Add(strparam)
        astrSql.Add("sp_02207_Gs_Item_Properties")
        astrtblnm.Add("RPProperty")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("RPProperty"), "Value", "PropertyID")
        Return ret
    End Function
    'Panneer Function -> 10-Jan-2010
    <WebMethod(EnableSession:=True)> _
Public Function GetCustDataOfRanch(ByVal searchtest As String, ByVal intBranchID As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        strparam = dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(intBranchID = 0, "", intBranchID), 0)
        astrData.Add(strparam)
        astrSql.Add("SP_00208_S_Customer")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Name", "CustomerID")
        Return ret
    End Function


    <WebMethod(EnableSession:=True)> _
         Public Function fnExecutives_SpecificBR(ByVal searchtest As String, ByVal intBranchID As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""

            If intBranchID = 0 Then
                Return fnAllBranchExecutives(searchtest)
            End If

            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intBranchID, 1)
            strData &= dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("RP_00207_S_Executives", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
         Public Function fnExecutivesByBR(ByVal intBranchID As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""

            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intBranchID, 0)
            ds = dbac.fn_sp_DataSetTblNm("RP_00206_S_ExecutivesByBranch", strData, "Executive")

            Dim cv As New ConvertDtToStr
            If ds.Tables(0).Rows.Count = 1 Then
                ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")
            End If

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnAllBranchExecutives(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("RP_00204_S_AllBranchExecutives", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
Public Function fnBranchExecutiveName(ByVal searchtest As String, ByVal BranchID As String) As String
        Dim ds As Data.DataSet
        Dim strData As String = ""
        Dim ret As String = ""
        strData &= dbac.fn_concat("Name ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        If BranchID = 0 Then
            strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        Else
            strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, BranchID, 0)
        End If

        ds = dbac.fn_sp_DataSetTblNm("RP_00171_S_ExecutiveName", strData, "Executive")
        Dim cv As New ConvertDtToStr
        ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

        Return ret
    End Function


    <WebMethod(EnableSession:=True)> _
     Public Function fnBranchCustomerName(ByVal searchtest As String, ByVal BranchID As String) As String
        Dim ds As Data.DataSet
        Dim strData As String = ""
        Dim ret As String = ""
        strData &= dbac.fn_concat("Name ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        If BranchID = 0 Then
            strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 0)
        Else
            strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, BranchID, 0)
        End If

        ds = dbac.fn_sp_DataSetTblNm("SP_02105_S_BranchCustomers", strData, "Customer")
        Dim cv As New ConvertDtToStr
        ret = cv.ConvertDtToStr(ds.Tables("Customer"), "Name", "CustomerID")

        Return ret
    End Function

    'Panneer Function -> 10-Jan-2010
    <WebMethod(EnableSession:=True)> _
   Public Function GetMechanicData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        strparam = dbac.fn_concat("MechanicName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
        astrData.Add(strparam)
        astrSql.Add("SP_10404_s_MechSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("AG"), "Name", "ExecutiveID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
      Public Function GetLedgersForBinding(ByVal searchtest As String, ByVal strLAIE As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        strparam = dbac.fn_concat("LAIE", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Replace(strLAIE, ":", ","), 1)
        strparam &= dbac.fn_concat("SearchText", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        astrData.Add(strparam)
        astrSql.Add("SP_FA_1061_S_LAIELedgersForLedgerBinding")
        astrtblnm.Add("BindingLedgers")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("BindingLedgers"), "Name", "FA_LedgerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Function fnFormName(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim strData As String = ""
        Dim ret As String = ""
        strData &= dbac.fn_concat("Name ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        ds = dbac.fn_sp_DataSetTblNm("RP_00172_S_FormName", strData, "Form")
        Dim cv As New ConvertDtToStr
        ret = cv.ConvertDtToStr(ds.Tables("Form"), "Name", "ModuleID")
        Return ret
    End Function

    <WebMethod(enableSession:=True)> _
   Public Function GetCustomerAddress(ByVal strParam As String) As String
        Dim strAdd1 As String = ""
        Dim strAdd2 As String = ""
        Dim strCity As String = ""
        Dim strPincode As String = ""

        Dim ds2 As New DataSet
        ds2 = dbac.fn_sp_DataSetTblNm("SP_02211_S_CustomerAddress", strParam, "CustAddress")
        If Not ds2 Is Nothing Then
            If ds2.Tables("CustAddress").Rows.Count > 0 Then
                strAdd1 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address1"))
                strAdd2 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address2"))
                strCity = RepNull(ds2.Tables("CustAddress").Rows(0)("City"))
                strPincode = RepNull(ds2.Tables("CustAddress").Rows(0)("Pincode"))
            End If
        End If
        Return strAdd1 & "^" & strAdd2 & "^" & strCity & "^" & strPincode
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

    '  <WebMethod(EnableSession:=True)> _
    'Public Function GetUOMList(ByVal searchtest As String) As String
    '      Try
    '          Dim ds As Data.DataSet
    '          Dim astrData As New ArrayList
    '          Dim astrSql As New ArrayList
    '          Dim astrtblnm As New ArrayList
    '          Dim strParam As String = ""
    '          strParam = dbac.fn_concat("UOMName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
    '          astrData.Add(strParam)
    '          astrSql.Add("SP_UOMSearch")
    '          astrtblnm.Add("AG")
    '          ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
    '          Dim cv As New ConvertDtToStr, ret As String
    '          ret = cv.ConvertDtToStr(ds.Tables("ag"), "UOM", "UOMID")
    '          Return ret
    '      Catch ex As Exception
    '          Return ex.Message
    '      End Try
    '  End Function

    <WebMethod(EnableSession:=True)> _
       Public Function GetUOMList(ByVal searchtest As String, ByVal strItemID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""
            strParam = dbac.fn_concat("UOMName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 0)
            astrData.Add(strParam)
            astrSql.Add("SP_UOMSearch")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "UOM", "UOMID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    'Nathan - 8-Feb-2011
    <WebMethod(EnableSession:=True)> _
    Public Function GetConvertUOMData(ByVal bytConvMode As Byte, ByVal TransUOM As Integer, ByVal dblQty As Double, ByVal dblRate As Double, ByVal dblSPGravity As Double, ByVal intItemID As Integer, ByVal intStockPointID As Integer, ByVal lngVoucherID As Long, ByVal lngConvertBoth As Long) As String
        Try
            Dim dsConvQty As New DataSet
            Dim dsConvRate As New DataSet
            Dim dbac As New DBAccess.DBAccess
            'Dim strParamSplit() As String = Split(strParam, "^")
            Dim strConvQty As String = "0"
            Dim strConvCostPrice As String = "0"
            Dim strConvRate As String = "0"


            Dim strparam As String = ""

            If bytConvMode = 1 Then    'Cost Price mode

                If TransUOM = 1 Then
                    strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                ElseIf TransUOM = 2 Then
                    strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                End If

                strparam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblQty, 1)
                strparam &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblRate, 1)
                strparam &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblSPGravity, 0)

                dsConvQty = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion_1", strparam)

                If Not dsConvQty Is Nothing Then
                    If (dsConvQty.Tables(0).Rows.Count > 0) Then
                        strConvQty = dsConvQty.Tables(0).Rows(0)("Quantity")

                        If intItemID <> 0 And intStockPointID <> 0 Then
                            strConvCostPrice = GetTransCostPrice(strConvQty, intItemID, intStockPointID, lngVoucherID)

                            strparam = ""

                            If TransUOM = 1 Then
                                strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                            ElseIf TransUOM = 2 Then
                                strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                            End If

                            strparam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strConvQty, 1)
                            strparam &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strConvCostPrice, 1)
                            strparam &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblSPGravity, 0)

                            dsConvRate = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion_1", strparam)
                            If Not dsConvRate Is Nothing Then
                                If (dsConvRate.Tables(0).Rows.Count > 0) Then
                                    strConvRate = dsConvRate.Tables(0).Rows(0)("Rate")
                                End If
                            End If
                        End If
                    End If
                End If

            ElseIf bytConvMode = 2 Then    'Sale Rate mode

                If TransUOM = 1 Then
                    strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                ElseIf TransUOM = 2 Then
                    strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                End If

                strparam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblQty, 1)
                strparam &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblRate, 1)
                strparam &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblSPGravity, 0)

                dsConvQty = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion_1", strparam)


                If Not dsConvQty Is Nothing Then
                    If (dsConvQty.Tables(0).Rows.Count > 0) Then
                        strConvQty = dsConvQty.Tables(0).Rows(0)("Quantity")
                        strConvCostPrice = dblRate

                        If lngConvertBoth = 1 Then
                            strConvRate = dsConvQty.Tables(0).Rows(0)("Rate")
                        Else
                            strparam = ""

                            If TransUOM = 1 Then
                                strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                            ElseIf TransUOM = 2 Then
                                strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                            End If

                            strparam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strConvQty, 1)
                            strparam &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strConvCostPrice, 1)
                            strparam &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblSPGravity, 0)

                            dsConvRate = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion_1", strparam)
                            If Not dsConvRate Is Nothing Then
                                If (dsConvRate.Tables(0).Rows.Count > 0) Then
                                    strConvRate = dsConvRate.Tables(0).Rows(0)("Rate")
                                End If
                            End If
                        End If
                    End If
                End If
            ElseIf bytConvMode = 3 Then    'Purchase Rate mode

                If TransUOM = 1 Then
                    strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                ElseIf TransUOM = 2 Then
                    strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 2, 1)
                End If

                strparam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblQty, 1)
                strparam &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblRate, 1)
                strparam &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblSPGravity, 0)

                dsConvQty = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion_1", strparam)

                If Not dsConvQty Is Nothing Then
                    If (dsConvQty.Tables(0).Rows.Count > 0) Then
                        strConvQty = dsConvQty.Tables(0).Rows(0)("Quantity")
                        strConvCostPrice = dsConvQty.Tables(0).Rows(0)("Rate")
                        strConvRate = strConvCostPrice
                    End If
                End If

            End If

            Return strConvQty & "^" & strConvRate & "^" & strConvCostPrice
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
       Public Function GetTransCostPrice(ByVal dblSaleQty As Double, ByVal intItemID As Integer, ByVal intStockPointID As Integer, ByVal lngVoucherID As Long) As String
        Dim arCdata As New ArrayList
        Dim arCsql As New ArrayList
        Dim arCTName As New ArrayList
        Dim ds As New DataSet
        Try
            Dim strItemID As String = intItemID
            Dim strQty As String = dblSaleQty
            Dim strStockPointID As String = intStockPointID
            Dim strVoucherID As String = lngVoucherID
            Dim strData As String = ""
            Dim retstring As String = ""
            Dim strCurrentStock As String = ""
            Dim strCurrentCostPrice As String = 0

            strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
            strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
            strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strVoucherID, 1)
            strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKOUTBRANCH, 0)
            arCdata.Add(strData)
            arCsql.Add("sp_00841_S_Stock")
            arCTName.Add("stock")
            ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

            arCdata.Clear()
            arCsql.Clear()
            arCTName.Clear()

            strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 1)
            strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 1)
            strData &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strQty, 1)
            If ds.Tables("stock").Rows.Count > 0 Then
                strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ds.Tables("stock").Rows(0)("Stock"), 0)
                strCurrentStock = ds.Tables("stock").Rows(0)("Stock")
            Else
                strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                strCurrentStock = 0
            End If

            arCdata.Add(strData)
            arCsql.Add("SP_10262_S_CostPriceValue")
            arCTName.Add("CostRate")
            ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)
            If ds.Tables("CostRate").Rows.Count > 0 Then
                strCurrentCostPrice = ds.Tables("CostRate").Rows(0)("CostPrice")
            End If
            retstring = strCurrentCostPrice
            Return retstring

        Catch ex As Exception
            Return ex.Message.ToString
        End Try
    End Function

    'Call Based on VB file
    <WebMethod(EnableSession:=True)> _
  Public Function GetConvUOMResult(ByVal bytType As Byte, ByVal dblQty As Double, ByVal dblRate As Double, ByVal dblSPGravity As Double) As String
        Dim dsConvUOM As New DataSet
        Dim dbac As New DBAccess.DBAccess
        Dim strConvQty As String = "0"
        Dim strConvRate As String = "0"
        Dim strparam As String = ""
        Try

            strparam = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, bytType, 1)
            strparam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblQty, 1)
            strparam &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblRate, 1)
            strparam &= dbac.fn_concat("SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblSPGravity, 0)

            dsConvUOM = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion_1", strparam)

            If Not dsConvUOM Is Nothing Then
                If (dsConvUOM.Tables(0).Rows.Count > 0) Then
                    strConvQty = dsConvUOM.Tables(0).Rows(0)("Quantity")
                    strConvRate = dsConvUOM.Tables(0).Rows(0)("Rate")
                End If
            End If

            Return strConvQty & "^" & strConvRate
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetFinishSemiFinishedItems(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_02213_S_GetFinish_SemiFinishItems")
        astrtblnm.Add("FSF")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("FSF"), "PartNumber", "ItemID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function GetSemiFinishRawMaterialItems(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_02214_S_GetSemiFinishRawMaterialItems")
        astrtblnm.Add("SF")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("SF"), "PartNumber", "ItemID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function GetConUOMData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strQuantity As Decimal
            Dim strRate As Decimal

            ds = dbac.fn_sp_DataSet("sp_10301_S_UOMConversion", strParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strQuantity = ds.Tables(0).Rows(0)("Quantity")
                End If
                If (ds.Tables(1).Rows.Count > 0) Then
                    strRate = ds.Tables(1).Rows(0)("Rate")
                End If
            End If

            retstring = strQuantity & "^" & strRate
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetCostCentreSearch(ByVal strSearchTxt As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("CostCentre", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSearchTxt, 0))
            astrSql.Add("USP_20177_S_CostCentre")
            astrtblnm.Add("CostCentre")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("CostCentre"), "FA_CCName", "FA_CostCentreID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetCostCentreSearchWOGroup(ByVal strSearchTxt As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("CostCentre", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSearchTxt, 0))
            astrSql.Add("USP_20187_S_WOGroupCostCentre")
            astrtblnm.Add("CostCentre")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("CostCentre"), "FA_CCName", "FA_CostCentreID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetTransUOMList(ByVal searchtest As String, ByVal strItemID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String = ""
            strParam = dbac.fn_concat("UOMName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strItemID, 0)
            astrData.Add(strParam)
            astrSql.Add("USP_20179_UOMSearch")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ag"), "UOM", "UOMID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function


    '    <WebMethod(EnableSession:=True)> _
    'Public Function UsrctrlCustName(ByVal searchtest As String) As String
    '        Dim ds As Data.DataSet
    '        Dim astrData As New ArrayList
    '        Dim astrSql As New ArrayList
    '        Dim astrtblnm As New ArrayList
    '        astrData.Add(dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
    '        astrSql.Add("USP_G_10103_S_CustomerSearch")
    '        astrtblnm.Add("CustName")
    '        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
    '        Dim cv As New ConvertDtToStr, ret As String
    '        ret = cv.ConvertDtToStr(ds.Tables("CustName"), "CustomerName", "CustomerID")
    '        Return ret
    '    End Function

    '    <WebMethod(EnableSession:=True)> _
    ' Public Function UsrctrlCustpropertyvalue(ByVal searchtest As String, ByVal strPropertyID As String) As String
    '        Dim ds As Data.DataSet
    '        Dim astrData As New ArrayList
    '        Dim astrSql As New ArrayList
    '        Dim astrtblnm As New ArrayList
    '        Dim strparam As String = ""
    '        strparam = dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strPropertyID, 1)
    '        strparam &= dbac.fn_concat("PropertyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
    '        astrData.Add(strparam)
    '        astrSql.Add("USP_G_10104_S_Customer_Properties")
    '        astrtblnm.Add("CustProperty")
    '        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
    '        Dim cv As New ConvertDtToStr, ret As String
    '        ret = cv.ConvertDtToStr(ds.Tables("CustProperty"), "Value", "PropertyID")
    '        Return ret
    '    End Function

    <WebMethod(EnableSession:=True)> _
Public Function UsrctrlCustName(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("USP_G_10103_S_CustomerSearch")
        astrtblnm.Add("CustName")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("CustName"), "CustomerName", "CustomerID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
 Public Function UsrctrlCustpropertyvalue(ByVal searchtest As String, ByVal strPropertyID As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        strparam = dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strPropertyID, 1)
        strparam &= dbac.fn_concat("PropertyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        astrData.Add(strparam)
        astrSql.Add("USP_G_10104_S_Customer_Properties")
        astrtblnm.Add("CustProperty")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("CustProperty"), "Value", "PropertyID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function GetSerialNoDatawithRights(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal blnShowAllitemRights As Boolean, ByVal intSaleOrderid As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strParam As String = ""
        Dim intShowAllitemRights As Integer

        If blnShowAllitemRights = True Then
            intShowAllitemRights = 1
        Else
            intShowAllitemRights = 0
        End If

        strParam = dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemID, 1)
        strParam &= dbac.fn_concat("SerialNo_Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intSerialNoItemType, 1)
        strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockPointID, 1)
        strParam &= dbac.fn_concat("ShowAllitemRights", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intShowAllitemRights, 1)
        strParam &= dbac.fn_concat("SaleOrderid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intSaleOrderid, 0)
        astrData.Add(strParam)
        astrSql.Add("USP_00055_S_InvSerialNoList")
        astrtblnm.Add("SerialNo")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("SerialNo"), "SerialNo", "ItemID")
            Return ret
        Else
            Return ""
        End If

    End Function

    <WebMethod(EnableSession:=True)> _
Public Function fnVoucherDateValidation(ByVal strData As String) As String
        Try
            Dim strStatus As String = ""
            Dim strDayInfo As String = ""
            Dim strDesc As String = ""
            Dim ds As Data.DataSet
            ds = dbac.fn_sp_DataSetTblNm("USP_S_HolidayValidator", strData, "DayInfo")
            If Not ds Is Nothing Then
                strDayInfo = RepNull(ds.Tables("DayInfo").Rows("0")("DayName"))
                strStatus = RepNull(ds.Tables("DayInfo").Rows("0")("Status"))
                strDesc = RepNull(ds.Tables("DayInfo").Rows("0")("Description"))
            End If

            If strStatus <> "0" Then
                Return strDayInfo & IIf(strDesc <> "", " - " & ds.Tables("DayInfo").Rows("0")("Description"), "") & "^" & strStatus & "^" & Session("isSupervisor")
            Else
                Return strDayInfo
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    '   <WebMethod(EnableSession:=True)> _
    'Public Function fn_GetItemStock(ByVal strParam As String) As String
    '       Dim Str
    '       Dim ds As Data.DataSet
    '       Dim strItemID As String
    '       Dim ardata As New ArrayList
    '       Dim arsql As New ArrayList
    '       Dim arTbl As New ArrayList
    '       Dim inti As Integer
    '       Dim intj As Integer
    '       If (Not strParam Is Nothing) Then
    '           If strParam.Trim <> "" Then
    '               Str = strParam.Split(",")
    '               For inti = 0 To UBound(Str)
    '                   strItemID = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
    '                   strItemID &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
    '                   strItemID &= dbac.fn_concat("AsonDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
    '                   strItemID &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
    '                   strItemID &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
    '                   strItemID &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Str(inti), 0)
    '                   ardata.Add(strItemID)
    '                   arsql.Add("USP_ItemStockforMulItem")
    '                   arTbl.Add("ItemStock" & CStr(inti))
    '               Next
    '           End If
    '       End If
    '       ds = dbac.fn_sp_DataSetTblNm(arsql, ardata, arTbl)
    '       Dim strResult As String
    '       If Not ds Is Nothing Then
    '           If ds.Tables.Count > 0 Then
    '               For inti = 0 To ds.Tables.Count - 1
    '                   For intj = 0 To ds.Tables("ItemStock" & CStr(inti)).Rows.Count - 1
    '                       If strResult = "" Then
    '                           strResult = ds.Tables("ItemStock" & CStr(inti)).Rows(intj)("STOCK")
    '                       Else
    '                           strResult = strResult & "^" & ds.Tables("ItemStock" & CStr(inti)).Rows(intj)("STOCK")
    '                       End If
    '                   Next

    '               Next
    '           End If
    '       End If
    '       Return strResult
    '   End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemStock(ByVal strParam As String) As String
        Dim Str
        Dim ds As Data.DataSet
        Dim strItemID As String
        Dim ardata As New ArrayList
        Dim arsql As New ArrayList
        Dim arTbl As New ArrayList
        Dim inti As Integer
        Dim intj As Integer
        If (Not strParam Is Nothing) Then
            If strParam.Trim <> "" Then
                Str = strParam.Split(",")
                For inti = 0 To UBound(Str)
                    strItemID = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strItemID &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strItemID &= dbac.fn_concat("AsonDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strItemID &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strItemID &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strItemID &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Str(inti), 0)
                    ardata.Add(strItemID)
                    arsql.Add("USP_ItemStockforMulItem")
                    arTbl.Add("ItemStock" & CStr(inti))
                Next
            End If
        End If
        ds = dbac.fn_sp_DataSetTblNm(arsql, ardata, arTbl)
        Dim strResult As String
        If Not ds Is Nothing Then
            If ds.Tables.Count > 0 Then
                For inti = 0 To ds.Tables.Count - 1
                    For intj = 0 To ds.Tables("ItemStock" & CStr(inti)).Rows.Count - 1
                        If strResult = "" Then
                            strResult = ds.Tables("ItemStock" & CStr(inti)).Rows(intj)("STOCK")
                        Else
                            strResult = strResult & "^" & ds.Tables("ItemStock" & CStr(inti)).Rows(intj)("STOCK")
                        End If
                    Next

                Next
            End If
        End If
        Return strResult
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function fnGetPartno(ByVal strData As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strData, 0))
            astrSql.Add("SP_ItemSearch_ItemID")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

            Dim ret As String
            ret = ds.Tables("AG").Rows(0)("itemid") & "^" & ds.Tables("AG").Rows(0)("PartNumber")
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
      Public Function fnExecutives_GenDlyReg(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strData &= dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01500_S_Executives", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
 Public Function UsrctrlItemGeneralTrans(ByVal searchtest As String, ByVal ReportID As Integer) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        If ReportID = 0 Then
            astrSql.Add("SP_20346_s_GeneralInTransItem")
        Else
            astrSql.Add("SP_20347_s_GeneralOutTransItem")
        End If
        astrtblnm.Add("GenItems")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("GenItems"), "ItemName", "ID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetNotServiceItemData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_20362_S_ItemNotServiceSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetNonServiceItemData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_NonServiceItemSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
        Return ret
    End Function



    <WebMethod(EnableSession:=True)> _
  Public Function GetUsrCtrlItemName(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_10303_NonService_ItemName")
        'astrSql.Add("SP_10303_s_ItemName")
        astrtblnm.Add("RPItem")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("RPItem"), "ItemName", "ItemID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetSupCusExeCnct(ByVal searchtest As String, ByVal searchdelivery As Int16, ByVal Supid As Int16) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String
        Dim ret As String = ""

        strparam = dbac.fn_concat("DeliveryTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, searchdelivery, 1)
        strparam &= dbac.fn_concat("MemberID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Supid, 1)
        strparam &= dbac.fn_concat("MemberNAme", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
        astrData.Add(strparam)
        astrSql.Add("SP_01234_S_Master")
        astrtblnm.Add("ContactList")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr
        ret = cv.ConvertDtToStr(ds.Tables("ContactList"), "Name", "ContactID")

        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetCustExeCnct(ByVal searchtest As String, ByVal MemberID As Int16) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String
        Dim ret As String = ""
        strparam = dbac.fn_concat("MemberID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, MemberID, 1)
        strparam &= dbac.fn_concat("MemberNAme", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)

        astrData.Add(strparam)
        astrSql.Add("SP_20373_S_Master")
        astrtblnm.Add("ContactList")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr
        ret = cv.ConvertDtToStr(ds.Tables("ContactList"), "Name", "ContactID")

        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetItemNameData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_ItemNameSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Item", "itemid")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetSupplierGST(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim StateID As Integer
            Dim GSTApplicable As Integer
            Dim retstring As String = ""
            Dim intGSTScheme As Integer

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
    <WebMethod(EnableSession:=True)> _
Public Function GetMemberList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ExecutiveName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_S_10416_MemberList")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "Executivename", "ExecutiveID")
            Return ret
        Catch ex As Exception

        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetmoduleList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ModuleGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_S_10417_ModuleList")
            astrtblnm.Add("AG")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("AG"), "ModuleGroup", "Priority")
            Return ret

        Catch ex As Exception

        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
   Public Function fnExecutives_BRandALL(ByVal searchtest As String, ByVal intBranchID As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""

            If intBranchID = 0 Then
                Return fnAllBranchExecutives(searchtest)
            End If
            strData = dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intBranchID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_00512_S_ExecutivesBranchAndALL", strData, "Executive")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetData(ByVal searchtest As String, ByVal intLedgerType As Integer) As String
        Try

            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String = ""

            If intLedgerType = 1 Then

                strparam = dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strparam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
                astrData.Add(strparam)
                astrSql.Add("SP_01132_s_CustSearch")
                astrtblnm.Add("AG")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr, ret As String
                ret = cv.ConvertDtToStr(ds.Tables("ag"), "Name", "CustomerID")
                Return ret

            ElseIf intLedgerType = 2 Then

                astrData.Add(dbac.fn_concat("SupplierName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
                astrSql.Add("SP_SuppSearch")
                astrtblnm.Add("Supplier")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr, ret As String
                ret = cv.ConvertDtToStr(ds.Tables("Supplier"), "Name", "SupplierID")
                Return ret

            End If

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Public Sub fn_Event_Log(ByVal strModuleID As String, ByVal strTransactionID As String, ByVal strTransactionNO As String, ByVal strActivity As String, ByVal strError As String, Optional ByVal intOptionalFinYear As Integer = 0, Optional ByVal intOptionalVoucherDate As String = "")
        Try
            Dim strParam As String = ""
            Dim strretval As String = ""
            strParam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strModuleID, 1)
            strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            strParam &= dbac.fn_concat("TransactionID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strTransactionID, 1)
            strParam &= dbac.fn_concat("NO", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strTransactionNO, 1)
            If intOptionalFinYear = 0 Then
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            Else
                strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intOptionalFinYear, 1)
            End If
            strParam &= dbac.fn_concat("DateTime", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strParam &= dbac.fn_concat("VoucherDateTime", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
            strParam &= dbac.fn_concat("Activity", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, strActivity, 1)
            strParam &= dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 1)
            strParam &= dbac.fn_concat("IPAddress", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, HttpContext.Current.Session("IPAddress"), 1)
            strParam &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strError, 0)
            strretval = dbac.fn_sp_Execute("USP_00081_I_EventLog", strParam)
        Catch ex As Exception
            'sb_dbConClose()
        End Try
    End Sub

    <WebMethod(EnableSession:=True)> _
    Public Function fnEventLogFormName(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData &= dbac.fn_concat("Name ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_S_50078_FormName", strData, "Form")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("Form"), "Name", "ModuleID")
            Return ret
        Catch ex As Exception
        End Try
    End Function
<WebMethod(EnableSession:=True)> _
    Public Function GetConsolidateItemPartNumberList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_ItemConsItemSearch")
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
    Public Function GetConsolidateGetItemData(ByVal strPartNo As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intItemID As Int16 = 0
            Dim strUOMName As String = ""
            Dim intUOMID As Int16 = 0
            Dim intUOMScale As Int16 = 0
            Dim strItemCode As String
            Dim strParam As String = ""

            strParam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strPartNo, 0)
            ds = dbac.fn_sp_DataSet("sp_00422_S_ItemsDetConsItem", strParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")
                    strUOMName = ds.Tables(0).Rows(0)("uomname")
                    intUOMID = ds.Tables(0).Rows(0)("uomid")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMSacle")
                    strItemCode = ds.Tables(0).Rows(0)("PartNumber")
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & strItemCode
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetCustNewData(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparam As String = ""
        'astrData.Add(dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        'astrSql.Add("SP_CustSearch")
        strparam = dbac.fn_concat("CustomerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strparam &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
        astrData.Add(strparam)
        astrSql.Add("SP_01132_s_CustSearch_New")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Name", "CustomerID")
        Return ret
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetCancelInvAgainstRefNo(ByVal searchtest As String, ByVal BranchID As String, ByVal Against As String) As String
        Try
            Dim ds As Data.DataSet
            Dim strData As String = ""
            Dim ret As String = ""
            strData = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)

            strData &= dbac.fn_concat("Against", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Against, 1)

            If BranchID <= 0 Then
                strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
            Else
                strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, BranchID, 1)
            End If

            strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_50064_S_CancelInvAgainstRefNo", strData, "AgainstRefNo")
            Dim cv As New ConvertDtToStr
            ret = cv.ConvertDtToStr(ds.Tables("AgainstRefNo"), "NO", "ID")

            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    ''' <summary>
    ''' Returns all active modules from aModuleMaster as a JSON array.
    ''' SP_GetModules queries aModuleMaster (dedicated navigation table — not zModules).
    ''' Columns: ModuleID, ModuleName, ModuleGroup, Icon, Color, BgColor, PagePath, SortOrder.
    ''' Each row becomes one card: id = baseId = ModuleID.
    ''' </summary>
    <WebMethod(EnableSession:=True)>
    Public Function GetModules() As String
        Try
            ' SP_GetModules takes no parameters — use ArrayList overload for reliability
            Dim astrSql As New ArrayList
            Dim astrData As New ArrayList
            Dim astrtbl As New ArrayList
            astrSql.Add("SP_GetModules")
            astrData.Add("")          ' no parameters
            astrtbl.Add("Modules")
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtbl)
            If ds Is Nothing OrElse ds.Tables("Modules") Is Nothing OrElse
               ds.Tables("Modules").Rows.Count = 0 Then Return "[]"
            Dim sb As New System.Text.StringBuilder
            sb.Append("[")
            Dim first As Boolean = True
            For Each row As DataRow In ds.Tables("Modules").Rows
                If Not first Then sb.Append(",")
                first = False
                ' SP_GetModules columns: CardID, BaseModuleID, CardName, ModuleGroup,
                '                        Icon, Color, BgColor, PagePath, SortOrder, CardType
                ' CardType: 1=Form, 2=Report, 3=Report2
                Dim cardType As Integer = Convert.ToInt32(row("CardType"))
                Dim cardTypeStr As String = If(cardType = 1, "form", If(cardType = 2, "report", "report2"))
                sb.Append("{")
                sb.Append("""id"":" & row("CardID").ToString())
                sb.Append(",""baseId"":" & row("BaseModuleID").ToString())
                sb.Append(",""name"":""" & EscapeJson(row("CardName").ToString()) & """")
                sb.Append(",""module"":""" & EscapeJson(row("ModuleGroup").ToString()) & """")
                sb.Append(",""icon"":""" & EscapeJson(row("Icon").ToString()) & """")
                sb.Append(",""color"":""" & EscapeJson(row("Color").ToString()) & """")
                sb.Append(",""bg"":""" & EscapeJson(row("BgColor").ToString()) & """")
                sb.Append(",""path"":""" & EscapeJson(row("PagePath").ToString()) & """")
                sb.Append(",""cardType"":""" & cardTypeStr & """")
                sb.Append(",""visits"":0")
                sb.Append("}")
            Next
            sb.Append("]")
            Return sb.ToString()
        Catch ex As Exception
            ' Return error as a comment prefix so the JS console log reveals it
            ' but JSON.parse will still fail safely and fall back to MODULES_STATIC
            Return "/* ERR:" & ex.Message.Replace("*", "") & " */[]"
        End Try
    End Function

    Private Function EscapeJson(s As String) As String
        Return s.Replace("\", "\\").Replace("""", "\""").Replace(Chr(13), "").Replace(Chr(10), "")
    End Function

    ''' <summary>
    ''' Reads a 0/1 right flag from a rights result table, trying several column-name
    ''' aliases. Returns True if any matching column holds 1. Safe on Nothing/empty.
    ''' </summary>
    Private Function HasRightFlag(ByVal t As DataTable, ByVal ParamArray names As String()) As Boolean
        If t Is Nothing OrElse t.Rows.Count = 0 Then Return False
        For Each nm As String In names
            Try
                If t.Columns.Contains(nm) AndAlso Not IsDBNull(t.Rows(0)(nm)) AndAlso
                   CInt(t.Rows(0)(nm)) = 1 Then
                    Return True
                End If
            Catch
                ' ignore column/convert mismatch and try the next alias
            End Try
        Next
        Return False
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function GetUserModules() As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return ""

            ' Supervisor / admin → show ALL modules (JS fallback when "" is returned).
            Dim isSup As Object = HttpContext.Current.Session("isSupervisor")
            If isSup IsNot Nothing AndAlso CBool(isSup) = True Then Return ""

            ' ── Step 1: get distinct base module IDs from aModuleMaster ──────
            ' SP_GetModules returns Form + Report cards (CardID, BaseModuleID).
            ' We only need unique BaseModuleIDs for the rights check.
            Dim dsMods As DataSet = dbac.fn_sp_DataSetTblNm("SP_GetModules", "", "AllMods")
            If dsMods Is Nothing OrElse dsMods.Tables("AllMods") Is Nothing OrElse
               dsMods.Tables("AllMods").Rows.Count = 0 Then Return ""

            Dim baseIds As New List(Of Integer)
            Dim formBaseIds As New List(Of Integer)   ' base modules that own a FORM card
            Dim hasCardTypeCol As Boolean = dsMods.Tables("AllMods").Columns.Contains("CardType")
            For Each row As DataRow In dsMods.Tables("AllMods").Rows
                Dim bid As Integer = CInt(row("BaseModuleID"))
                If Not baseIds.Contains(bid) Then baseIds.Add(bid)
                ' CardType 1 = Form. Remember which base modules have a form card, so a
                ' form's View right is NOT mistaken for a right on the report cards that
                ' share the same BaseModuleID (e.g. Sales Order form vs its register reports).
                If hasCardTypeCol AndAlso Not IsDBNull(row("CardType")) Then
                    If CInt(row("CardType")) = 1 AndAlso Not formBaseIds.Contains(bid) Then formBaseIds.Add(bid)
                End If
            Next

            ' ── Step 2: batch rights check — same SP individual forms use ────
            ' SP_00261_S_UserRights(@ModuleId, @ExecutiveId) returns THREE result sets:
            '   "Mod{id}"   – module master info  (1 row if module exists)
            '   "Mod{id}1"  – group-level rights for this exec   (empty = no group access)
            '   "Mod{id}2"  – individual-level rights for this exec (empty = no override)
            ' Access granted when "Mod{id}1" OR "Mod{id}2" has at least one row —
            ' exactly the same logic individual forms use before allowing entry.
            Dim ArSQL As New ArrayList
            Dim ArTblNm As New ArrayList
            Dim ArParam As New ArrayList

            For Each modId As Integer In baseIds
                ArSQL.Add("SP_00261_S_UserRights")
                ArTblNm.Add("Mod" & modId.ToString())
                Dim p As String = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, modId, 1)
                p &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 0)
                ArParam.Add(p)
            Next

            Dim dsRights As DataSet = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If dsRights Is Nothing Then Return ""

            ' ── Step 3: collect form IDs and report IDs separately ───────────
            ' Return format:  "formId1,formId2,...|reportId1,reportId2,..."
            '   formIds   = modules where exec can open the form (t1 OR t2 has rows)
            '   reportIds = modules where exec has the Report right (group t1 OR indiv t2),
            '               OR the View right (t1/t2) for PURE report modules only
            '               (base modules with no form card). Some standalone reports use
            '               the View checkbox instead of Report; but a FORM module's View
            '               must NOT reveal the report cards sharing its BaseModuleID.
            ' The pipe "|" separator lets JS filter Form cards and Report cards
            ' independently.
            Dim formIds As New System.Text.StringBuilder
            Dim reportIds As New System.Text.StringBuilder

            For Each modId As Integer In baseIds
                Dim t1 As DataTable = dsRights.Tables("Mod" & modId.ToString() & "1") ' group rights
                Dim t2 As DataTable = dsRights.Tables("Mod" & modId.ToString() & "2") ' processed rights

                ' Form access: executive's group OR individual has any rights row
                Dim hasAccess As Boolean =
                    (t1 IsNot Nothing AndAlso t1.Rows.Count > 0) OrElse
                    (t2 IsNot Nothing AndAlso t2.Rows.Count > 0)

                If hasAccess Then
                    If formIds.Length > 0 Then formIds.Append(",")
                    formIds.Append(modId)

                    ' Report / View rights can be granted at the GROUP level (t1) OR the
                    ' individual level (t2) — check BOTH. Otherwise a group's Report right
                    ' (stored in t1) is ignored and the report cards never show. SP_00261
                    ' names the Report flag "report"/"urReports", the View flag "View"/"urView".
                    Dim hasReport As Boolean = HasRightFlag(t1, "report", "urReports") OrElse
                                               HasRightFlag(t2, "report", "urReports")
                    Dim hasView As Boolean = HasRightFlag(t1, "View", "urView") OrElse
                                             HasRightFlag(t2, "View", "urView")

                    ' View grants a report card ONLY for PURE report modules (those with
                    ' no form card). For a form module, View is the form's own right and
                    ' must NOT reveal the report cards that share its BaseModuleID.
                    Dim viewGrantsReport As Boolean = hasView AndAlso Not formBaseIds.Contains(modId)
                    If hasReport OrElse viewGrantsReport Then
                        If reportIds.Length > 0 Then reportIds.Append(",")
                        reportIds.Append(modId)
                    End If
                End If
            Next

            ' Return "formIds|reportIds" — pipe separates the two lists
            Return formIds.ToString() & "|" & reportIds.ToString()

        Catch ex As Exception
            Return "" ' On any error the JS fallback shows all modules safely
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function GetUserFavourites() As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return ""
            Dim ds As DataSet
            Dim strData As String = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_GetUserFavourites", strData, "Favs")
            If ds Is Nothing OrElse ds.Tables("Favs").Rows.Count = 0 Then Return ""
            Dim ids As New System.Text.StringBuilder
            For Each row As DataRow In ds.Tables("Favs").Rows
                If ids.Length > 0 Then ids.Append(",")
                ids.Append(row("ModuleID").ToString())
            Next
            Return ids.ToString()
        Catch ex As Exception
            Return ""
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function AddUserFavourite(ByVal moduleId As Integer) As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return "ERR"
            Dim strData As String = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 1)
            strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, moduleId, 0)
            dbac.fn_sp_Execute("SP_AddUserFavourite", strData)
            Return "OK"
        Catch ex As Exception
            Return "ERR"
        End Try
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function RemoveUserFavourite(ByVal moduleId As Integer) As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return "ERR"
            Dim strData As String = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 1)
            strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, moduleId, 0)
            dbac.fn_sp_Execute_Del("SP_RemoveUserFavourite", strData)
            Return "OK"
        Catch ex As Exception
            Return "ERR"
        End Try
    End Function

    ' ── PAGE VISIT TRACKING ─────────────────────────────────────────

    ''' <summary>
    ''' Records a page visit for the current executive.
    ''' On first visit inserts a new row; on repeat visits increments VisitCount and updates LastVisited.
    ''' </summary>
    <WebMethod(EnableSession:=True)>
    Public Function TrackPageVisit(ByVal moduleId As Integer) As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return "ERR"
            Dim strData As String = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 1)
            strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, moduleId, 0)
            dbac.fn_sp_Execute("SP_TrackPageVisit", strData)
            Return "OK"
        Catch ex As Exception
            Return "ERR"
        End Try
    End Function

    ''' <summary>
    ''' Returns up to 6 recently visited pages as CSV: "moduleId|minutesAgo,..."
    ''' MinutesAgo is computed in SQL via DATEDIFF(MINUTE, LastVisited, GETDATE()).
    ''' </summary>
    <WebMethod(EnableSession:=True)>
    Public Function GetRecentPages() As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return ""
            Dim ds As DataSet
            Dim strData As String = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_GetRecentPages", strData, "Recent")
            If ds Is Nothing OrElse ds.Tables("Recent").Rows.Count = 0 Then Return ""
            Dim result As New System.Text.StringBuilder
            For Each row As DataRow In ds.Tables("Recent").Rows
                If result.Length > 0 Then result.Append(",")
                result.Append(row("ModuleID").ToString())
                result.Append("|")
                result.Append(row("MinutesAgo").ToString())
            Next
            Return result.ToString()
        Catch ex As Exception
            Return ""
        End Try
    End Function

    ''' <summary>
    ''' Returns up to 6 most visited pages as CSV: "moduleId|visitCount,..."
    ''' Ordered by VisitCount DESC.
    ''' </summary>
    <WebMethod(EnableSession:=True)>
    Public Function GetMostActivePages() As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return ""
            Dim ds As DataSet
            Dim strData As String = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_GetMostActivePages", strData, "Active")
            If ds Is Nothing OrElse ds.Tables("Active").Rows.Count = 0 Then Return ""
            Dim result As New System.Text.StringBuilder
            For Each row As DataRow In ds.Tables("Active").Rows
                If result.Length > 0 Then result.Append(",")
                result.Append(row("ModuleID").ToString())
                result.Append("|")
                result.Append(row("VisitCount").ToString())
            Next
            Return result.ToString()
        Catch ex As Exception
            Return ""
        End Try
    End Function

    ''' <summary>
    ''' Records a page visit for the current executive BY PAGE PATH.
    ''' Resolves the path to a CardID via the module catalog (SP_GetModules) and
    ''' then reuses SP_TrackPageVisit. Tracking by CardID (not BaseModuleID) keeps a
    ''' form and its register report distinct — they share a BaseModuleID but have
    ''' different CardIDs. This lets ANY page opened anywhere in the app (not just the
    ''' WelcomMenu cards) feed Recently Visited / Most Viewed.
    ''' Returns "OK" (tracked), "SKIP" (no session / path not in catalog), "ERR".
    ''' </summary>
    <WebMethod(EnableSession:=True)>
    Public Function TrackPageVisitByPath(ByVal path As String) As String
        Try
            Dim exeID As String = HttpContext.Current.Session("empid")
            If String.IsNullOrEmpty(exeID) Then Return "SKIP"
            If String.IsNullOrEmpty(path) Then Return "SKIP"

            Dim moduleId As Integer = ResolveModuleIdByPath(path)
            If moduleId <= 0 Then Return "SKIP"   ' page not in catalog — nothing to attribute

            Dim strData As String = dbac.fn_concat("ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, exeID, 1)
            strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, moduleId, 0)
            dbac.fn_sp_Execute("SP_TrackPageVisit", strData)
            Return "OK"
        Catch ex As Exception
            Return "ERR"
        End Try
    End Function

    ''' <summary>
    ''' Maps a page path (e.g. "./Sales/TN_Sales_Order.aspx?id=0") to a CardID
    ''' using the module catalog. Two-tier match on the last "folder/file" segment:
    '''   1) exact folder/file + query   (distinguishes e.g. Item ?SngMltid=1 vs 2)
    '''   2) folder/file ignoring query  (handles dynamic queries like ?id=5)
    ''' Returns the CardID (unique per card, so a form and its register report are
    ''' distinct even though they share a BaseModuleID), or -1 when not in the catalog.
    ''' </summary>
    Private Function ResolveModuleIdByPath(ByVal rawPath As String) As Integer
        Try
            Dim p As String = rawPath.Trim()
            Dim inQuery As String = ""
            Dim qi As Integer = p.IndexOf("?"c)
            If qi >= 0 Then
                inQuery = p.Substring(qi + 1)
                p = p.Substring(0, qi)
            End If
            Dim inFF As String = LastTwoSegments(p).ToLowerInvariant()
            If inFF = "" Then Return -1
            inQuery = inQuery.ToLowerInvariant()

            Dim map As DataTable = GetModulePathMap()
            If map Is Nothing OrElse map.Rows.Count = 0 Then Return -1

            Dim fallback As Integer = -1
            For Each row As DataRow In map.Rows
                If row("ff").ToString() = inFF Then
                    Dim qq As String = row("qq").ToString()
                    If qq = inQuery Then Return CInt(row("cid"))          ' tier 1: exact
                    If fallback = -1 OrElse qq = "" Then fallback = CInt(row("cid")) ' tier 2
                End If
            Next
            Return fallback
        Catch
            Return -1
        End Try
    End Function

    ''' <summary>
    ''' Builds (and caches for 10 min) a lookup of the module catalog:
    ''' columns ff = "folder/file" (lower), qq = query (lower), BaseModuleID.
    ''' Sourced from SP_GetModules so it stays in sync with the WelcomMenu cards.
    ''' </summary>
    Private Function GetModulePathMap() As DataTable
        Dim cache As System.Web.Caching.Cache = HttpContext.Current.Cache
        Dim cached As Object = cache("psi_modulePathMap")
        If cached IsNot Nothing AndAlso TypeOf cached Is DataTable Then
            Return DirectCast(cached, DataTable)
        End If

        Dim t As New DataTable()
        t.Columns.Add("ff", GetType(String))
        t.Columns.Add("qq", GetType(String))
        t.Columns.Add("cid", GetType(Integer))   ' CardID — unique per card, so a form and its report differ

        Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_GetModules", "", "Modules")
        If ds IsNot Nothing AndAlso ds.Tables("Modules") IsNot Nothing Then
            For Each row As DataRow In ds.Tables("Modules").Rows
                Dim pagePath As String = row("PagePath").ToString().Trim()
                If pagePath = "" Then Continue For
                Dim q As String = ""
                Dim pp As String = pagePath
                Dim pqi As Integer = pp.IndexOf("?"c)
                If pqi >= 0 Then
                    q = pp.Substring(pqi + 1)
                    pp = pp.Substring(0, pqi)
                End If
                Dim ff As String = LastTwoSegments(pp)
                If ff = "" Then Continue For
                Dim nr As DataRow = t.NewRow()
                nr("ff") = ff.ToLowerInvariant()
                nr("qq") = q.ToLowerInvariant()
                nr("cid") = CInt(row("CardID"))   ' CardID, NOT BaseModuleID: a form & its report share a base
                t.Rows.Add(nr)
            Next
        End If

        If t.Rows.Count > 0 Then
            cache.Insert("psi_modulePathMap", t, Nothing,
                         DateTime.Now.AddSeconds(60),
                         System.Web.Caching.Cache.NoSlidingExpiration)
        End If
        Return t
    End Function

    ''' <summary>
    ''' Returns the last "folder/file" of a path (strips protocol/host/./..).
    ''' e.g. "/PSI22/Sales/TN_Sales_Order.aspx" → "Sales/TN_Sales_Order.aspx".
    ''' </summary>
    Private Function LastTwoSegments(ByVal p As String) As String
        p = p.Replace("\", "/")
        Dim parts() As String = p.Split("/"c)
        Dim clean As New List(Of String)
        For Each s As String In parts
            If s <> "" AndAlso s <> "." AndAlso s <> ".." Then clean.Add(s)
        Next
        If clean.Count = 0 Then Return ""
        If clean.Count = 1 Then Return clean(0)
        Return clean(clean.Count - 2) & "/" & clean(clean.Count - 1)
    End Function

    ' ── REAL-TIME DASHBOARD ─────────────────────────────────────────────
    ''' <summary>
    ''' Returns 6 business KPI metrics for the WelcomMenu dashboard.
    ''' Calls SP_GetDashboardData with BranchID and FinYear from Session.
    ''' Returns pipe-delimited string:
    '''   salesCount|salesAmt|purCount|purAmt|pendingJobs|pendingWO|rctCount|rctAmt|payCount|payAmt
    ''' Each numeric value is safe-defaulted to 0 on error.
    ''' </summary>
    <WebMethod(EnableSession:=True)>
    Public Function GetDashboardData() As String
        Try
            Dim branchID As String = If(HttpContext.Current.Session("branchid") IsNot Nothing, HttpContext.Current.Session("branchid").ToString(), "0")
            Dim finYear  As String = If(HttpContext.Current.Session("FinYear")   IsNot Nothing, HttpContext.Current.Session("FinYear").ToString(),   "0")

            Dim strParam As String = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, branchID, 1)
            strParam &= dbac.fn_concat("FinYear",   DBAccess.DBAccess.EnumDbtype.DbTypeInteger, finYear,  0)

            ' Build multi-table call — each of the 6 result sets gets its own table name
            Dim ArSQL  As New ArrayList
            Dim ArData As New ArrayList
            Dim ArTbl  As New ArrayList
            For i As Integer = 0 To 5
                ArSQL.Add("SP_GetDashboardData")
                ArData.Add(strParam)
                ArTbl.Add("D" & i)
            Next

            ' SP returns 6 result sets in ONE call — use single-SP multi-result-set path
            Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_GetDashboardData", strParam, "D0")

            ' Helper: safely read a numeric cell from a DataSet table
            Dim safeVal As Func(Of String, String, String) =
                Function(tblName As String, colName As String) As String
                    Try
                        If ds Is Nothing Then Return "0"
                        Dim tbl As DataTable = ds.Tables(tblName)
                        If tbl Is Nothing OrElse tbl.Rows.Count = 0 Then Return "0"
                        If Not tbl.Columns.Contains(colName) Then Return "0"
                        Dim v As Object = tbl.Rows(0)(colName)
                        Return If(IsDBNull(v), "0", v.ToString())
                    Catch
                        Return "0"
                    End Try
                End Function

            ' SP_GetDashboardData returns 6 result sets numbered Table, Table1..Table5
            ' ADO.NET names them: "D0", "D01", "D02" ... when using single-call overload
            ' Use index-based access for safety
            Dim GetCell As Func(Of Integer, String, String) =
                Function(tblIdx As Integer, colName As String) As String
                    Try
                        If ds Is Nothing OrElse ds.Tables.Count <= tblIdx Then Return "0"
                        Dim tbl As DataTable = ds.Tables(tblIdx)
                        If tbl Is Nothing OrElse tbl.Rows.Count = 0 Then Return "0"
                        If Not tbl.Columns.Contains(colName) Then Return "0"
                        Dim v As Object = tbl.Rows(0)(colName)
                        Return If(IsDBNull(v), "0", v.ToString())
                    Catch
                        Return "0"
                    End Try
                End Function

            ' SP result-set order (matches CreateSP_GetDashboardData.sql):
            '  [0] Quotation       TodayPurCount / TodayPurAmt
            '  [1] Sales Order     TodayPurCount / TodayPurAmt
            '  [2] Sales Invoice   TodaySalesCount / TodaySalesAmt
            '  [3] Purchase Bills  TodayPurCount / TodayPurAmt
            '  [4] Receipts        TodayRctCount / TodayRctAmt
            '  [5] Payments        TodayPayCount / TodayPayAmt
            Dim quotCount As String = GetCell(0, "TodayPurCount")
            Dim quotAmt As String = GetCell(0, "TodayPurAmt")
            Dim soCount As String = GetCell(1, "TodayPurCount")
            Dim soAmt As String = GetCell(1, "TodayPurAmt")
            Dim salesCount As String = GetCell(2, "TodaySalesCount")
            Dim salesAmt As String = GetCell(2, "TodaySalesAmt")
            Dim purCount As String = GetCell(3, "TodayPurCount")
            Dim purAmt As String = GetCell(3, "TodayPurAmt")
            Dim rctCount As String = GetCell(4, "TodayRctCount")
            Dim rctAmt As String = GetCell(4, "TodayRctAmt")
            Dim payCount As String = GetCell(5, "TodayPayCount")
            Dim payAmt As String = GetCell(5, "TodayPayAmt")

            ' 12 pipe-delimited values:
            ' quotCount|quotAmt|soCount|soAmt|salesCount|salesAmt|purCount|purAmt|rctCount|rctAmt|payCount|payAmt
            Return quotCount & "|" & quotAmt & "|" & soCount & "|" & soAmt & "|" &
                   salesCount & "|" & salesAmt & "|" & purCount & "|" & purAmt & "|" &
                   rctCount & "|" & rctAmt & "|" & payCount & "|" & payAmt
        Catch ex As Exception
            Return "0|0|0|0|0|0|0|0|0|0|0|0"
        End Try
    End Function


    <WebMethod(EnableSession:=True)>
    Public Function GetFormlist(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("FormName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_formSearch")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("ag"), "Name", "ModuleID")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)>
    Public Function GetKeywords(ByVal strparam As String) As String
        Dim ds As Data.DataSet
        Dim keywords As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(strparam)
        astrSql.Add("SP_ChatKeywordsList")
        astrtblnm.Add("AG")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)

        If Not ds Is Nothing Then
            If ds.Tables("AG").Rows.Count > 0 Then
                keywords = ds.Tables("AG").Rows(0)("ChatKeywords")
            End If
        End If
        Return keywords
    End Function

End Class
