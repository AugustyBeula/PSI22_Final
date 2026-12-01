Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ProductionEntryService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim dt As DataTable
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim arTblNm As New ArrayList
            Dim strRetVal As String = ""
            Dim dtVoucherDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strIsValidVDate As String = ""
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)
            If Not HttpContext.Current.Session("SessProdEntry" & "_" & Guidid) Is Nothing Then
                dt = CType(HttpContext.Current.Session("SessProdEntry" & "_" & Guidid), DataTable)
                strparam = strparam.Replace("EID", Session("empid"))
                strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
                strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))

                arData.Add(strparam)
                arSQL.Add("SP_10506_IU_ProductionEntry")

                Dim strData As String = ""
                Dim dr() As DataRow
                strIsValidVDate = fnJobDateValidation(CDate(dtVoucherDate), dt)

                If strIsValidVDate <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONENTRY, "", "", 1, strIsValidVDate)
                    Return strIsValidVDate
                End If

                dr = dbac.fn_UpdateDetail_Dt_X(dt)
                For intLoop As Integer = 0 To dr.Length - 1
                    strData = dbac.fn_concat("ProdEntryDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    strData &= dbac.fn_concat("ProdEntryId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "autonumid", 1)
                    strData &= dbac.fn_concat("BarCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr(intLoop)("Barcode"), 1)
                    strData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobID"), 1)
                    strData &= dbac.fn_concat("JobDetID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobDetID"), 1)
                    strData &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("StageID"), 1)
                    strData &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("ItemId"), 1)
                    strData &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("TransQty"), 1)
                    strData &= dbac.fn_concat("Spec", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr(intLoop)("Spec"), 1)
                    strData &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("UOMID"), 1)
                    strData &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("Qty"), 0)

                    arData.Add(strData)
                    arSQL.Add("SP_10507_IU_ProductionEntryDetails")
                Next
            End If

            strRetVal = dbac.fn_InsMasDet_RetAutos(arSQL, arData)
            If strRetVal.IndexOf(":") >= 1 Then
                Dim strTransLogID() As String = strRetVal.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONENTRY, strTransLogID(0), strTransLogID(1), 1)
                sb_SessClear()
            End If
            Return strRetVal
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        Dim dt As System.Data.DataTable
        dt = CType(HttpContext.Current.Session("SessProdEntry" & "_" & Guidid), System.Data.DataTable)
        dt.Rows.Clear()
        dt.AcceptChanges()
        HttpContext.Current.Session("SessProdEntry" & "_" & Guidid) = dt
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try

            Dim strTrnNo() As String = strparam.Split("^")
            Dim strReturn As String = ""
            strparam = strTrnNo(0)
            Guidid = strTrnNo(2)
            strReturn = dbac.fn_sp_Execute("SP_10510_D_tmtxProductionEntrys", strparam)
            If strReturn <> "-1" And strReturn = "1" Then
                Dim strTransLogId As String = dbac.fn_StrRetVal(strparam, "ProductionEntryID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONENTRY, strTransLogId, strTrnNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim dt As DataTable
            Dim arSQL As New ArrayList
            Dim arData As New ArrayList
            Dim arTblNm As New ArrayList

            Dim strRetVal As String = ""
            Dim strDelete As String = ""
            Dim PrdEntryID As Integer = dbac.fn_StrRetVal(strparam, "ProductionEntryID")
            Dim dtVoucherDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strIsValidVDate As String = ""

            Dim strPENO = strparam.Split("^")
            strparam = strPENO(0)
            Guidid = strPENO(2)


            If Not HttpContext.Current.Session("SessProdEntryID" & "_" & Guidid) Is Nothing Then
                strDelete = CType(HttpContext.Current.Session("SessProdEntryID" & "_" & Guidid), String)

                If strDelete.Trim <> "" Then
                    Dim str = strDelete.Split(",")
                    For intCount As Integer = 0 To UBound(str)
                        strDelete = dbac.fn_concat("ProductionEntryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, str(intCount), 0)
                        arData.Add(strDelete)
                        arSQL.Add("SP_10509_D_ProductionEntry")
                    Next
                End If
            End If

            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("BID", HttpContext.Current.Session("BranchID"))
            strparam = strparam.Replace("CDATE", dbac.fn_LocalDt(Session("timeoffset")))
            arData.Add(strparam)
            arSQL.Add("SP_10506_IU_ProductionEntry")

            If Not HttpContext.Current.Session("SessProdEntry" & "_" & Guidid) Is Nothing Then
                dt = CType(HttpContext.Current.Session("SessProdEntry" & "_" & Guidid), DataTable)
                If dt.Rows.Count > 0 Then
                    Dim strData As String = ""

                    Dim dr() As DataRow

                    strIsValidVDate = fnJobDateValidation(CDate(dtVoucherDate), dt)

                    If strIsValidVDate <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONENTRY, PrdEntryID, strPENO(1), 2, strIsValidVDate)
                        Return strIsValidVDate
                    End If

                    dr = dbac.fn_UpdateDetail_Dt_DX(dt)

                    For intLoop As Integer = 0 To dr.Length - 1
                        strData = dbac.fn_concat("ProdEntryDetId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("PEntryDetailID"), 1)
                        strData &= dbac.fn_concat("ProdEntryId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, PrdEntryID, 1)
                        strData &= dbac.fn_concat("BarCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr(intLoop)("Barcode"), 1)
                        strData &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobID"), 1)
                        strData &= dbac.fn_concat("JobDetID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("JobDetID"), 1)
                        strData &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dr(intLoop)("StageID"), 1)
                        strData &= dbac.fn_concat("ItemId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("ItemId"), 1)
                        strData &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("TransQty"), 1)
                        strData &= dbac.fn_concat("Spec", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dr(intLoop)("Spec"), 1)
                        strData &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intLoop)("UOMID"), 1)
                        strData &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dr(intLoop)("Qty"), 0)

                        arData.Add(strData)
                        arSQL.Add("SP_10507_IU_ProductionEntryDetails")
                    Next
                End If
            End If

            strRetVal = dbac.fn_sp_Execute(arSQL, arData)
            If strRetVal <> "-1" And strRetVal <> "-100" And IsNumeric(strRetVal) Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGPRODUCTIONENTRY, PrdEntryID, strPENO(1), 2)
                sb_SessClear()
            End If
            Return strRetVal
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "-1"
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetJobNo(ByVal searchtest As String, ByVal PEDate As String) As String
        Try
            Dim dsJobNo As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim strParam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String
            strParam = dbac.fn_concat("JobNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
            strParam &= dbac.fn_concat("PEDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(PEDate), 0)

            ArParam.Add(strParam)
            ArSQL.Add("SP_10430_S_JobNos")
            ArTblNm.Add("JobNo")

            dsJobNo = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            ret = cv.ConvertDtToStr(dsJobNo.Tables("JobNo"), "JobNo", "JobId")
            If ret = "" Then
                ret = "Invalid Job Number"
            End If
            Return ret
        Catch ex As Exception
            Return "Invalid Job Number"
        End Try
    End Function
    ''To List PartNumber+ Item In List Based On JobID
    '<WebMethod(EnableSession:=True)> _
    'Public Function GetItemData(ByVal searchtest As String, ByVal jobid As Integer) As String
    '    Try
    '        Dim dsJobItems As New DataSet
    '        Dim ArSQL As New ArrayList()
    '        Dim ArTblNm As New ArrayList()
    '        Dim ArParam As New ArrayList()
    '        Dim strParam As String
    '        Dim cv As New ConvertDtToStr
    '        Dim ret As String = ""

    '        strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
    '        strParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 0)
    '        ArParam.Add(strParam)
    '        ArSQL.Add("SP_10429_S_JobItems")
    '        ArTblNm.Add("JobItem")
    '        dsJobItems = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
    '        ret = cv.ConvertDtToStr(dsJobItems.Tables("JobItem"), "PartNumber", "ItemID")
    '        Return ret
    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try
    'End Function
    'To List ItemDetails in Grid While selecting a partnumber
    <WebMethod(EnableSession:=True)> _
    Public Function fn_GetItemData(ByVal strParam As String) As String
        Try
            Dim dsBarCodeDet As New DataSet

            Dim strPartNumber As String = ""
            Dim strItem As String = ""
            Dim intItemID As Integer
            Dim intJobDetID As Integer
            Dim strSpec As String = ""
            Dim strStage As String = ""
            Dim intStageID As Integer
            Dim strUOM As String = ""
            Dim PEDetID As Integer
            Dim strReturn As String
            Dim intUOMID As Integer
            Dim intBaseUOMID As Integer
            Dim strUOMScale As String
            Dim strSPGravity As String
            Dim strBaseUOM As String

            dsBarCodeDet = dbac.fn_sp_DataSetTblNm("SP_10431_S_JobItemDetails", strParam, "ItemDet")

            If Not dsBarCodeDet Is Nothing Then
                If dsBarCodeDet.Tables("ItemDet").Rows.Count > 0 Then
                    strPartNumber = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("PartNumber"))
                    strItem = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("ItemName"))
                    intItemID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("ItemID"))
                    intJobDetID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("JobDetailID"))
                    strSpec = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("Spec"))
                    strStage = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("Stage"))
                    intStageID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("StageID"))
                    strUOM = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("UOM"))
                    PEDetID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("PEntryDetailID"))
                    intUOMID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("UOMID"))
                    intBaseUOMID = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("BaseUOMID"))
                    strUOMScale = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("UOMScale"))
                    strSPGravity = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("SPGravity"))
                    strBaseUOM = RepNull(dsBarCodeDet.Tables("ItemDet").Rows(0)("BaseUOM"))
                End If
            End If
            strReturn = strPartNumber & "^" & strItem & "^" & _
                        intItemID & "^" & intJobDetID & "^" & strSpec & "^" & _
                        strStage & "^" & intStageID & "^" & strUOM & "^" & PEDetID & "^" & _
                        intUOMID & "^" & intBaseUOMID & "^" & strUOMScale & "^" & strSPGravity & "^" & strBaseUOM
            Return strReturn
        Catch ex As Exception
            Return ex.Message
       
        End Try
    End Function
    'To List the Stages Based On the Job Item
    <WebMethod(EnableSession:=True)> _
    Public Function GetStageData(ByVal searchtest As String, ByVal jobDetID As Integer) As String
        Try
            Dim dsStages As New dataset
            Dim strStages As String = ""
            Dim strParam As String = ""
            Dim intStageID As Integer
            Dim strReturn As String
            Dim cv As New ConvertDtToStr

            strParam = dbac.fn_concat("JobDetID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobDetID, 0)

            dsStages = dbac.fn_sp_DataSetTblNm("SP_10432_S_JobStages", strParam, "JobStages")

            'If Not dsStages Is Nothing Then
            '    If dsStages.Tables("JobStages").Rows.Count > 0 Then
            '        strStages = dsStages.Tables("JobStages").Rows(0)("Stage")
            '        intStageID = dsStages.Tables("JobStages").Rows(0)("StageID")
            '    End If
            'End If
            strReturn = cv.ConvertDtToStr(dsStages.Tables("JobStages"), "Stage", "StageID")
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function fnGetBarCodes(ByVal SearchText As String) As String
        Try
            Dim dsBarCode As New DataSet

            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()

            Dim strParam As String
            Dim ret As String

            Dim cv As New ConvertDtToStr

            'strParam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SearchText, 1)
            strParam = dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("Finyear"), 1)
            strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)

            ArParam.Add(strParam)
            ArSQL.Add("SP_10504_S_BarCodes")
            ArTblNm.Add("BarCodes")

            dsBarCode = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            ret = cv.ConvertDtToStr(dsBarCode.Tables("BarCodes"), "BarCode", "JobID")
            If ret = "" Then
                ret = "Invalid BarCode"
            End If
            Return ret
        Catch ex As Exception
            Return "Invalid BarCode"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
      Public Function GetItemData(ByVal searchtest As String, ByVal jobid As Integer) As String
        Try
            Dim dsJobItems As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim strParam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""

            strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 0)
            ArParam.Add(strParam)
            ArSQL.Add("SP_10429_S_JobItems")
            ArTblNm.Add("JobItem")
            dsJobItems = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            ret = cv.ConvertDtToStr(dsJobItems.Tables("JobItem"), "PartNumber", "ItemID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
          Public Function GetItemNameData(ByVal searchtest As String, ByVal jobid As Integer) As String
        Try
            Dim dsJobItems As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim strParam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""

            strParam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobid, 0)
            ArParam.Add(strParam)
            ArSQL.Add("SP_10429_S_JobItemsName")
            ArTblNm.Add("JobItem")
            dsJobItems = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            ret = cv.ConvertDtToStr(dsJobItems.Tables("JobItem"), "Item", "ItemID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    'To List ItemDetails in Grid While selecting a partnumber
    <WebMethod(EnableSession:=True)> _
    Public Function fnGetBarCodeDetails(ByVal strParam As String) As String
        Try
            Dim dsBarCodeDet As New DataSet

            Dim strJobNo As String
            Dim intJobID As Integer
            Dim strPartNumber As String = ""
            Dim strItem As String = ""
            Dim intItemID As Integer
            Dim intJobDetID As Integer
            Dim strSpec As String = ""
            Dim strStage As String = ""
            Dim intStageID As Integer
            Dim strUOM As String = ""
            Dim PEDetID As Integer
            Dim intUOMID As Integer
            Dim intBaseUOMID As Integer
            Dim strUOMScale As String
            Dim strSPGravity As String
            Dim strBaseUOM As String
            Dim strReturn As String
            Dim intJobStatus As Integer
            Dim strJobDate As String

            dsBarCodeDet = dbac.fn_sp_DataSetTblNm("SP_10505_S_BarCodeDetails", strParam, "BarCodeDet")

            If Not dsBarCodeDet Is Nothing Then
                If dsBarCodeDet.Tables("BarCodeDet").Rows.Count > 0 Then
                    strJobNo = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobNo"))
                    intJobID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobID"))
                    strPartNumber = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("PartNumber"))
                    strItem = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("Item"))
                    intItemID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("ItemID"))
                    intJobDetID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobDetID"))
                    strSpec = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("Spec"))
                    strStage = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("Stage"))
                    intStageID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("StageID"))
                    strUOM = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("UOM"))
                    PEDetID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("PEntryDetailID"))
                    intUOMID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("UOMID"))
                    intBaseUOMID = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("BaseUOMID"))
                    strUOMScale = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("UOMScale"))
                    strSPGravity = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("SPGravity"))
                    strBaseUOM = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("BaseUOM"))
                    intJobStatus = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobStatus"))
                    strJobDate = RepNull(dsBarCodeDet.Tables("BarCodeDet").Rows(0)("JobDate"))
                End If
            End If
            strReturn = strJobNo & "^" & strPartNumber & "^" & strItem & "^" & _
                        intItemID & "^" & intJobDetID & "^" & strSpec & "^" & _
                        strStage & "^" & intStageID & "^" & strUOM & "^" & PEDetID & "^" & intJobID & "^" & _
                        intUOMID & "^" & intBaseUOMID & "^" & strUOMScale & "^" & strSPGravity & "^" & _
                        strBaseUOM & "^" & intJobStatus & "^" & strJobDate
            Return strReturn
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
    Sub sb_SessClear()
        Try
            HttpContext.Current.Session("SessProdEntryID" & "_" & Guidid) = Nothing
            'HttpContext.Current.Session("ProdEntryflag") = Nothing
            If Not (Session("SessProdEntry" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProdEntry" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProdEntry" & "_" & Guidid) = dt
            End If
        Catch ex As Exception
            Return
        End Try
    End Sub

    Protected Overrides Sub Finalize()
        MyBase.Finalize()
    End Sub
    Private Function fnJobDateValidation(ByVal dtVoucherDate As Date, ByVal dt As DataTable) As String
        Try
            Dim drRow() As DataRow
            Dim strMsg As String = ""
            drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
            For intLoop As Integer = 0 To drRow.Length - 1
                If dtVoucherDate < drRow(intLoop)("JobDate") Then
                    strMsg &= "Voucher Date :" & Format(dtVoucherDate, "dd-MMM-yyyy") & "should be >=  Job Date :" & Format(CDate(drRow(intLoop)("JobDate")), "dd-MMM-yyyy") & Chr(13)
                End If
            Next
            If strMsg <> "" Then
                Return strMsg
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function fnOperators(ByVal searchtext As String, ByVal VDate As String) As String
        Try
            Dim dsOperators As New DataSet
            Dim ArSQL As New ArrayList()
            Dim ArTblNm As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim strParam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String

            strParam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
            strParam &= dbac.fn_concat("PEDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, CDate(VDate), 0)

            ArParam.Add(strParam)
            ArSQL.Add("SP_10427_S_Operators")
            ArTblNm.Add("Operators")

            dsOperators = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            ret = cv.ConvertDtToStr(dsOperators.Tables("Operators"), "Name", "ExecutiveID")
            If ret = "" Then
                ret = "Invalid Operator"
            End If
            Return ret
        Catch ex As Exception
            Return "Invalid Operator"
        End Try
    End Function
End Class
