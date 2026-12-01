Imports System.Data
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ProductDesignService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim intResult As Integer
    Dim ds As New DataSet
    Dim inti As Int16
    Dim intj As Integer
    Dim strResult As String = ""
    Dim dt As System.Data.DataTable
    Dim dtStage As System.Data.DataTable
    Dim arCdata As New ArrayList
    Dim arCsql As New ArrayList
    Dim arCTName As New ArrayList
    Dim intIndex As Integer
    Dim dsStock As New DataSet
    Dim dsCostPrice As New DataSet
    Dim Guidid As String = ""
    Dim ParentObj As Object
    Dim clsT As New Grid_ProductDesignStage
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strRetval1 As String = ""
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            If (Not HttpContext.Current.Session("SessProdDesStage" & "_" & Guidid) Is Nothing) Then
                If (Not HttpContext.Current.Session("SessAMF" & "_" & Guidid) Is Nothing) Then

                    dt = CType(HttpContext.Current.Session("SessAMF" & "_" & Guidid), System.Data.DataTable)
                    dtStage = CType(HttpContext.Current.Session("SessProdDesStage" & "_" & Guidid), System.Data.DataTable)

                    strparam = Replace(strparam, "pEID", HttpContext.Current.Session("empid"))
                    strparam = Replace(strparam, "pCDT", dbac.fn_LocalDt(Session("timeoffset")))

                    ardata.Add(strparam)
                    arsql.Add("SP_02210_IU_ProductDesign")

                    'Stage wise design Ramakrishnan 13-Jan-2012
                    For inti = 0 To dtStage.Rows.Count - 1
                        STRDATA = dbac.fn_concat("DesignStageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtStage.Rows(inti)("DesignStageID"), 1)
                        STRDATA &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                        STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtStage.Rows(inti)("Stage_Id"), 1)
                        STRDATA &= dbac.fn_concat("ProductionType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtStage.Rows(inti)("ProductionType_Id"), 1)
                        STRDATA &= dbac.fn_concat("ProductionPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtStage.Rows(inti)("ProductionPoint_Id"), 1)
                        STRDATA &= dbac.fn_concat("Expenses", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dtStage.Rows(inti)("Expenses"), 1)
                        STRDATA &= dbac.fn_concat("Consumable_Cost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dtStage.Rows(inti)("Consumable_Cost"), 0)

                        ardata.Add(STRDATA)
                        arsql.Add("USP_20131_IU_ProductDesignStages")
                    Next

                    For inti = 0 To dt.Rows.Count - 1
                        STRDATA = dbac.fn_concat("DesignDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("DesignDetailID"), 1)
                        STRDATA &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemID"), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("TransQty"), 1)
                        STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                        STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("TransUOMID"), 1)
                        STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemStage_Id"), 0)

                        ardata.Add(STRDATA)
                        arsql.Add("SP_02211_IU_ProductDesignDetails")
                    Next
                End If
            End If
            Dim strretval As String = ""

            strretval = dbac.fn_InsMasDet_RetAutos(arsql, ardata)

            If (strretval.Trim <> "-1" And strretval.Trim <> "-100") Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PRODUCTDESIGN, strretval, strretval, 1)
                sb_SessClear()
            End If

            Return strretval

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
        Try
            Dim strReturn As String = ""
            Dim strTraNo() As String = strparam.Split("^")
            strparam = strTraNo(0)
            Guidid = strTraNo(1)
            Dim strResult As String = ""
            strResult = dbac.fn_sp_Execute("SP_02218_D_ProductDesign", strparam)

            If strResult = "1" And strResult <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "DesignID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PRODUCTDESIGN, strTraID, strTraID, 3)
            End If
            sb_SessClear()

            Return strResult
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
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strRetval1 As String = ""
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            Dim strDesignID As String = dbac.fn_StrRetVal(strparam, "DesignID")


            If (Not HttpContext.Current.Session("SessPDesignID" & "_" & Guidid) Is Nothing) Then
                Dim strPDDdel As String
                Dim strDelsplit() As String
                strPDDdel = CType(HttpContext.Current.Session("SessPDesignID" & "_" & Guidid), String)
                If strPDDdel.Trim <> "" Then
                    strDelsplit = strPDDdel.Split(",")
                    For inti = 0 To UBound(strDelsplit)
                        strPDDdel = dbac.fn_concat("DesignDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                        ardata.Add(strPDDdel)
                        arsql.Add("SP_02216_D_ProductDesignDetail")
                    Next
                End If
            End If

            'Ramakrishnan Delete Stage In Update Mode 14-Jan-2012
            If (Not HttpContext.Current.Session("SessProdDesStageID" & "_" & Guidid) Is Nothing) Then
                Dim strStageDdel As String
                Dim strDelsplit() As String
                strStageDdel = CType(HttpContext.Current.Session("SessProdDesStageID" & "_" & Guidid), String)
                If strStageDdel.Trim <> "" Then
                    strDelsplit = strStageDdel.Split(",")
                    For inti = 0 To UBound(strDelsplit)
                        strStageDdel = dbac.fn_concat("DesignStageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                        ardata.Add(strStageDdel)
                        arsql.Add("USP_20132_D_ProductDesignStage")
                    Next
                End If
            End If

            If (Not HttpContext.Current.Session("SessProdDesStage" & "_" & Guidid) Is Nothing) Then
                If (Not HttpContext.Current.Session("SessAMF" & "_" & Guidid) Is Nothing) Then

                    dt = CType(HttpContext.Current.Session("SessAMF" & "_" & Guidid), System.Data.DataTable)
                    dtStage = CType(HttpContext.Current.Session("SessProdDesStage" & "_" & Guidid), System.Data.DataTable)

                    strparam = Replace(strparam, "pEID", HttpContext.Current.Session("empid"))
                    strparam = Replace(strparam, "pCDT", dbac.fn_LocalDt(Session("timeoffset")))

                    ardata.Add(strparam)
                    arsql.Add("SP_02210_IU_ProductDesign")

                    'Stage wise design Ramakrishnan 13-Jan-2012


                    Dim arDrStageDet() As Data.DataRow
                    arDrStageDet = dbac.fn_UpdateDetail_Dt(dtStage)

                    For inti = 0 To arDrStageDet.Length - 1
                        STRDATA = dbac.fn_concat("DesignStageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDrStageDet(inti)("DesignStageID"), 1)
                        STRDATA &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDesignID, 1)
                        STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrStageDet(inti)("Stage_Id"), 1)
                        STRDATA &= dbac.fn_concat("ProductionType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrStageDet(inti)("ProductionType_Id"), 1)
                        STRDATA &= dbac.fn_concat("ProductionPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrStageDet(inti)("ProductionPoint_Id"), 1)
                        STRDATA &= dbac.fn_concat("Expenses", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrStageDet(inti)("Expenses"), 1)
                        STRDATA &= dbac.fn_concat("Consumable_Cost", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrStageDet(inti)("Consumable_Cost"), 0)

                        ardata.Add(STRDATA)
                        arsql.Add("USP_20131_IU_ProductDesignStages")
                    Next


                    Dim arDrItemDet() As Data.DataRow
                    arDrItemDet = dbac.fn_UpdateDetail_Dt(dt)

                    For inti = 0 To arDrItemDet.Length - 1
                        STRDATA = dbac.fn_concat("DesignDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, arDrItemDet(inti)("DesignDetailID"), 1)
                        STRDATA &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDesignID, 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("ItemID"), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("TransQty"), 1)
                        STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, arDrItemDet(inti)("Qty"), 1)
                        STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("TransUOMID"), 1)
                        STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, arDrItemDet(inti)("ItemStage_Id"), 0)

                        ardata.Add(STRDATA)
                        arsql.Add("SP_02211_IU_ProductDesignDetails")
                    Next
                End If
            End If
            Dim strretval As String = ""

            strretval = dbac.fn_sp_Execute(arsql, ardata)

            If (strretval.Trim >= "1") And (strretval.Trim <> "-1" Or strretval.Trim <> "-100") Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.PRODUCTDESIGN, strDesignID, strDesignID, 2)
                sb_SessClear()
            End If

            Return strretval

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessPDesignID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SessProdDesStageID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("ProductDesignflag" & "_" & Guidid) = Nothing
        If Not (Session("SessAMF" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAMF" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAMF" & "_" & Guidid) = dt
        End If
        If Not (Session("SessProdDesStage" & "_" & Guidid) Is Nothing) Then
            Dim dtclear As DataTable
            dtclear = CType(Session("SessProdDesStage" & "_" & Guidid), DataTable)
            dtclear.Rows.Clear()
            dtclear.AcceptChanges()
            Session("SessProdDesStage" & "_" & Guidid) = dtclear
        End If
    End Sub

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
            Dim alSQL As New ArrayList
            Dim alParam As New ArrayList
            Dim alTblName As New ArrayList
            Dim bytIsExistDesign As Byte = 0
            Dim strDesignNo As String = ""

            alSQL.Add("SP_02215_S_GetFinishSemiFinishUOM")
            alParam.Add(strparam)
            alTblName.Add("GetUOM")

            alSQL.Add("SP_02219_S_ExistApprovedDesign")
            alParam.Add(strparam)
            alTblName.Add("GetExistDesign")

            ds = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblName)

            If Not ds Is Nothing Then

                If (ds.Tables("GetUOM").Rows.Count > 0) Then
                    With ds.Tables("GetUOM")
                        strUOM = RepNull(.Rows(0)("UOMName"))
                        strUOMID = RepNull(.Rows(0)("UOMId"))
                        strUOMScale = RepNull(.Rows(0)("UOMScale"))
                        'Ramakrishnan 14-Jan-2012 by Default SPGravity set 1
                        strBISPGravity = 1
                    End With
                End If

                If (ds.Tables("GetExistDesign").Rows.Count > 0) Then
                    strDesignNo = RepNull(ds.Tables("GetExistDesign").Rows(0)("DesignNo"))
                    bytIsExistDesign = 1
                End If
            End If
            retstring = strUOM & "^" & strUOMID & "^" & strUOMScale & "^" & strBISPGravity & "^" & strDesignNo & "^" & bytIsExistDesign
            Return retstring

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
            Dim struom As String

            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00854_S_ItemsDet", strparam, "stockitemdet")
            Dim intItemid As Integer = 0

            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim dblRate As Double = 0
            Dim dblAmount As Double
            Dim strSPGravity As String
            If Not ds Is Nothing Then

                If (ds.Tables("stockitemdet").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("stockitemdet").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("stockitemdet").Rows(0)("itemid"))
                    intqty = "0"
                    dblRate = ds.Tables("stockitemdet").Rows(0)("SaleRate")
                    struom = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMName"))
                    intuomid = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMId"))
                    dblUOMScale = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                    '  dblAmount = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                    strSPGravity = RepNull(ds.Tables("stockitemdet").Rows(0)("SPGravity"))
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & dblRate & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & strSPGravity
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

    <WebMethod(EnableSession:=True)> _
    Public Function GetCostPrice(ByVal strParam As String) As String
        Try
            Dim strItemID As String = dbac.fn_StrRetVal(strParam, "itemID")
            Dim strQty As String = dbac.fn_StrRetVal(strParam, "Qty")
            Dim strStockPointID As String = dbac.fn_StrRetVal(strParam, "StockPointID")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strParam, "VoucherID")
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
            retstring = strCurrentCostPrice & "," & strCurrentStock
            Return retstring

        Catch ex As Exception
            Return ex.Message.ToString
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
   Public Function GetProductionPoint(ByVal searchtest As String, ByVal strProductionType As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strParam As String
            strParam = dbac.fn_concat("Searchtxt", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("ProductionType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strProductionType, 0)
            astrData.Add(strParam)
            astrSql.Add("USP_20128_S_ProductionPoint")
            astrtblnm.Add("ProductionPoint")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("ProductionPoint"), "Name", "ID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
Public Function GetStages(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("Searchtxt", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("USP_20127_S_Stage")
        astrtblnm.Add("Stages")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        'HttpContext.Current.Session("StageID") = ds.Tables("Stages").Rows(0)("StageID")
        ret = cv.ConvertDtToStr(ds.Tables("Stages"), "Name", "Stage_Id")
        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetItemStages(ByVal searchtest As String, ByVal hidID As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList


            Dim dtStageGrid As New DataTable
            Dim StageGridID As String = ""
            Dim intLoop As Integer
            '   Dim cookie As HttpCookie = HttpContext.Current.Request.Cookies("UserGUID")
            Guidid = hidID

            dtStageGrid = CType(HttpContext.Current.Session("SessProdDesStage" & "_" & Guidid), DataTable)

            Dim drRow() As DataRow
            drRow = dtStageGrid.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
            If drRow.Length > 0 Then
                For intLoop = 0 To drRow.Length - 1
                    If StageGridID = "" Then
                        StageGridID = drRow(intLoop)("Stage_Id")
                    Else
                        StageGridID &= "," & drRow(intLoop)("Stage_Id")
                    End If
                Next
                If StageGridID <> "" Then
                    astrData.Add(dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StageGridID, 0))
                    astrSql.Add("USP_20129_S_ItemStages")
                    astrtblnm.Add("ItemStages")
                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                    Dim cv As New ConvertDtToStr, ret As String
                    ret = cv.ConvertDtToStr(ds.Tables("ItemStages"), "Name", "StageID")
                    Return ret
                End If
            End If
            Return ""
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function GetBasePartNo(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("USP_20130_S_GetBasePartNo_ProductDesign")
        astrtblnm.Add("FSF")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("FSF"), "PartNumber", "ItemID")
        Return ret
    End Function

  

End Class
