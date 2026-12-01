Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class JobCardService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function GetRefNoForJobCard(ByVal searchtest As String, ByVal strDate As String, ByVal CustomerID As Integer, ByVal bytAgainst As Byte, ByVal JobTypeID As Integer) As String
        Dim ds As Data.DataSet
        Dim strParam As String = ""
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""

        strParam = dbac.fn_concat("No", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
        strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 1)
        strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
        strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 1)
        strParam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(CustomerID = 0, "", CustomerID), 1)
        strParam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(JobTypeID = 0, "", JobTypeID), 1)
        strParam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, bytAgainst, 0)
        ds = dbac.fn_sp_DataSetTblNm("SP_02231_S_RefNoForJobCard", strParam, "RefNo")
        ret = cv.ConvertDtToStr(ds.Tables("RefNo"), "RefNo", "RefID")
        Return ret
    End Function

    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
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
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim strErrMsg As String = ""
        Dim dtItemsGrid As New DataTable
        Dim dtRMPlan As New DataTable
        Dim dtRMPlanSummary As New DataTable
        Dim dtStagePlan As New DataTable
        Dim dsPackingPlan As New DataSet
        Dim intI, intJ As Integer
        Dim bytAgainst As Byte
        Dim strValidateMsg As String = ""
        Dim strJobDate As String = ""

        Dim alParam As New ArrayList
        Dim alSQL As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsJCOptions As DataSet

        Dim strSplitParam() As String

        Dim lngJobID As Long = 0
        Dim lngJobDetailID As Long = 0
        Dim intJobTypeID As Integer = 0
        '  Threading.Thread.Sleep(5000)
        Try
            If strparam = "" Then
                Return ""
            End If

            strSplitParam = Split(strparam, "^")
            If strSplitParam.Length > 0 Then strparam = strSplitParam(0)
            Guidid = strSplitParam(2)

            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strRetVal As String = ""

            'Dim strErrMsgSerialNo As String = ""
            'strErrMsgSerialNo = fnSerialNoHandling()

            'If strErrMsgSerialNo <> "" Then
            '    Return strErrMsgSerialNo
            'End If


            dtItemsGrid = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid), DataTable)
            dtRMPlan = CType(HttpContext.Current.Session("DT_RMGrid" & "_" & Guidid), DataTable)
            dtRMPlanSummary = CType(HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & Guidid), DataTable)
            'dtStagePlan = CType(HttpContext.Current.Session("SessJCStageGrid"), DataTable)
            dtStagePlan = CType(HttpContext.Current.Session("DT_JobStageGrid" & "_" & Guidid), DataTable)
            dsPackingPlan = CType(HttpContext.Current.Session("DS_PackingPlan" & "_" & Guidid), DataSet)

            Dim drJCItem() As DataRow
            drJCItem = dbac.fn_UpdateDetail_Dt_DX(dtItemsGrid)

            If drJCItem.Length <= 0 Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, "", "", 1, "Item details not found")
                Return "Item details not found"
            End If

            'Dim dtSno As DataTable = CType(HttpContext.Current.Session("DT_JobCardSnoSummary"), DataTable)
            'Dim drSno() As DataRow
            'drSno = dbac.fn_UpdateDetail_Dt_DX(dtSno)

            '''''Validate Stage Duplication
            If Not dtStagePlan Is Nothing Then
                If dtStagePlan.Rows.Count > 0 Then
                    For intRow As Integer = 0 To dtStagePlan.Rows.Count - 1
                        Dim drChkRow() As DataRow
                        drChkRow = dtStagePlan.Select("BaseItemID = " & dtStagePlan.Rows(intRow)("BaseItemID") & " AND StageID = " & dtStagePlan.Rows(intRow)("StageID"))
                        If (drChkRow.Length > 1) Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, "", "", 1, "Stage - Duplication")
                            Return "Stage - Duplication"
                        End If
                    Next
                End If
            End If
            ''''''''''''''

            '''''''''''''''''Reference Integrity
            If Not dtRMPlan Is Nothing Then
                For intRow As Integer = 0 To dtRMPlan.Rows.Count - 1
                    If Not dtStagePlan Is Nothing Then
                        Dim drChkRow() As DataRow
                        drChkRow = dtStagePlan.Select("BaseItemID = " & dtRMPlan.Rows(intRow)("BaseItemID") & " AND StageID = " & dtRMPlan.Rows(intRow)("StageID"))
                        If (drChkRow.Length <= 0) Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, "", "", 1, "Stage - Not Referred in Stage Details")
                            Return "Stage - Not Referred in Stage Details"
                        End If
                    End If
                Next
            End If
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            bytAgainst = dbac.fn_StrRetVal(strparam, "Against")
            strJobDate = dbac.fn_StrRetVal(strparam, "Date")
            intJobTypeID = dbac.fn_StrRetVal(strparam, "JobTypeID")

            'Validate Grid Items based on aOptions
            strValidateMsg = fnValidateItemsGrid(bytAgainst)
            If strValidateMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, "", "", 1, strValidateMsg)
                Return strValidateMsg
            End If

            'Validate Ref.Date Should be less than or equal to Job Date.
            strValidateMsg = fnValidateRefDate(bytAgainst, strJobDate)
            If strValidateMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, "", "", 1, strValidateMsg)
                Return strValidateMsg
            End If

            'Validate Ref. Item Qty
            strValidateMsg = fnValidateRefQty(bytAgainst, strSplitParam(1), lngJobID, intJobTypeID, strJobDate)
            If strValidateMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, "", "", 1, strValidateMsg)
                Return strValidateMsg
            End If

            ''Validate Job Qty = Total Packing Qty
            'alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardPackingPlan, 0))
            'alSQL.Add("SP_00502_S_GetKeyOptions")
            'alTblNm.Add("JobcardPackingPlan")
            'If (alSQL.Count > 0) Then
            '    dsJCOptions = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            '    If Not dsJCOptions Is Nothing Then
            '        If UCase(fnIIsDBNull(dsJCOptions.Tables("JobcardPackingPlan").Rows(0)("Value"))) = "REQUIRED" Then
            '            strValidateMsg = fnValidateTotPackingQty(bytAgainst)
            '            If strValidateMsg <> "" Then
            '                Return strValidateMsg
            '            End If
            '        End If
            '    End If
            'End If


            strparam = Replace(strparam, "pEID", HttpContext.Current.Session("empid"))
            strparam = Replace(strparam, "pCDT", dbac.fn_LocalDtTime(Session("offset")))
            strparam = Replace(strparam, "pBranchID", HttpContext.Current.Session("BranchID"))
            strparam = Replace(strparam, "pYear", HttpContext.Current.Session("Finyear"))

            Dim strAgainst As String
            Dim snoPrefix
            strAgainst = dbac.fn_StrRetVal(strparam, "Against")

            If (strAgainst = 2) Then
                snoPrefix = "S"
            ElseIf (strAgainst = 3) Then
                snoPrefix = "W"
            ElseIf (strAgainst = 4) Then
                snoPrefix = "J"
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()


            strRetVal = dbac.fn_sp_ExecuteScalar("SP_02241_IU_Jobs", strparam)
            ' ardata.Add(strparam)
            ' arsql.Add("SP_02241_IU_Jobs")
            Dim strSplit() As String = Split(strRetVal, ":")
            If strSplit.Length > 0 Then
                lngJobID = strSplit(0)
            End If

            If lngJobID > 0 Then
                With dtItemsGrid
                    For intI = 0 To .Rows.Count - 1
                        Dim strSaleOrderID As String = ""
                        Dim strSaleOrderDetailID As String = ""
                        Dim strWorkOrderID As String = ""
                        Dim strWorkOrderSummaryID As String = ""
                        Dim strMaster_JobID As String = ""
                        Dim strJobRMPlanSummaryID As String = ""
                        Dim strCustomerID As String = ""
                        Dim strDesignID As String = ""
                        Dim strDesign_SPGravity As String = ""
                        Dim strJobDetailID As String = ""

                        If bytAgainst = 2 Then
                            strSaleOrderID = fnIIsDBNull(.Rows(intI)("RefID"))
                            strSaleOrderDetailID = fnIIsDBNull(.Rows(intI)("RefDetailId"))
                        ElseIf bytAgainst = 3 Then
                            strWorkOrderID = fnIIsDBNull(.Rows(intI)("RefID"))
                            strWorkOrderSummaryID = fnIIsDBNull(.Rows(intI)("RefDetailId"))
                        ElseIf bytAgainst = 4 Then
                            strMaster_JobID = fnIIsDBNull(.Rows(intI)("RefID"))
                            strJobRMPlanSummaryID = fnIIsDBNull(.Rows(intI)("RefDetailId"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("CustomerID")) <> "0" Then
                            strCustomerID = fnIIsDBNull(.Rows(intI)("CustomerID"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("DesignID")) <> "0" Then
                            strDesignID = fnIIsDBNull(.Rows(intI)("DesignID"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("Design_SPGravity")) <> "0" Then
                            strDesign_SPGravity = fnIIsDBNull(.Rows(intI)("Design_SPGravity"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("JobDetailID")) <> "0" Then
                            strJobDetailID = fnIIsDBNull(.Rows(intI)("JobDetailID"))
                        End If

                        STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleOrderID, 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleOrderDetailID, 1)
                        STRDATA &= dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strWorkOrderID, 1)
                        STRDATA &= dbac.fn_concat("WorkOrderSummaryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strWorkOrderSummaryID, 1)
                        STRDATA &= dbac.fn_concat("Master_JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strMaster_JobID, 1)
                        STRDATA &= dbac.fn_concat("JobRMPlanSummaryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobRMPlanSummaryID, 1)
                        STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(.Rows(intI)("ItemID")), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(.Rows(intI)("TransQty")), 1)
                        STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(.Rows(intI)("Qty")), 1)
                        STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(.Rows(intI)("TransUOMID")), 1)
                        STRDATA &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDesignID, 1)
                        STRDATA &= dbac.fn_concat("Design_SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strDesign_SPGravity, 1)
                        STRDATA &= dbac.fn_concat("Specification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, fnIIsDBNull(.Rows(intI)("Spec")), 1)
                        STRDATA &= dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobDetailID, 1)
                        STRDATA &= dbac.fn_concat("BatchNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(.Rows(intI)("SerialNoType") = "3", snoPrefix & Right(Session("FinYear"), 2) & "-" & .Rows(intI)("RefNo"), ""), 0)

                        lngJobDetailID = dbac.fn_sp_ExecuteScalar("SP_02242_IU_JobDetails", STRDATA)

                        If lngJobDetailID > 0 Then

                            'Raw Material Plan
                            Dim dvRMPlan As DataView = dtRMPlan.DefaultView
                            If bytAgainst = 1 Then
                                dvRMPlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID"))
                            Else
                                dvRMPlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID")) & " AND RefDetailID = " & fnIIsDBNull(.Rows(intI)("RefDetailID"))
                            End If

                            dvRMPlan.Sort = "OrdNo ASC"

                            For intJ = 0 To dvRMPlan.Count - 1
                                STRDATA = dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobDetailID, 1)
                                STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                                STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvRMPlan(intJ)("ItemID")), 1)
                                STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvRMPlan(intJ)("TransQty")), 1)
                                STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvRMPlan(intJ)("Qty")), 1)
                                STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvRMPlan(intJ)("TransUOMID")), 1)
                                STRDATA &= dbac.fn_concat("IsRollPlan", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, fnIIsDBNull(dvRMPlan(intJ)("IsRollPlan"), 0), 1)
                                STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvRMPlan(intJ)("StageID"), 0), 0)
                                dbac.fn_sp_ExecuteScalar("SP_02244_I_JobRawMaterialPlan", STRDATA)
                            Next intJ


                            'Stage Plan
                            Dim dvStagePlan As DataView = dtStagePlan.DefaultView
                            If bytAgainst = 1 Then
                                dvStagePlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID"))
                            Else
                                dvStagePlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID")) & " AND RefDetailID = " & fnIIsDBNull(.Rows(intI)("RefDetailID"))
                            End If

                            For intJ = 0 To dvStagePlan.Count - 1
                                STRDATA = dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobDetailID, 1)
                                STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                                STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvStagePlan(intJ)("StageID")), 1)
                                STRDATA &= dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvStagePlan(intJ)("JobStageID")), 1)
                                STRDATA &= dbac.fn_concat("ProductionTypeid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvStagePlan(intJ)("ProductionType_id")), 1)
                                STRDATA &= dbac.fn_concat("ProductionPointID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvStagePlan(intJ)("ProductionPointID")), 0)
                                dbac.fn_sp_ExecuteScalar("SP_02246_I_JobStage", STRDATA)
                            Next intJ


                            'Packing Plan
                            If Not dsPackingPlan Is Nothing Then
                                Dim strTableName As String = ""
                                If bytAgainst = 1 Then
                                    strTableName = CStr(fnIIsDBNull(.Rows(intI)("ItemID")))
                                Else
                                    strTableName = CStr(fnIIsDBNull(.Rows(intI)("ItemID")) & "^" & fnIIsDBNull(.Rows(intI)("RefDetailID")))
                                End If
                                If dsPackingPlan.Tables.Contains(strTableName) Then
                                    For intJ = 2 To dsPackingPlan.Tables(strTableName).Columns.Count - 1

                                        If fnIIsDBNull(dsPackingPlan.Tables(strTableName).Rows(0)(intJ)) <> "0" And fnIIsDBNull(dsPackingPlan.Tables(strTableName).Rows(0)(intJ)) <> "" Then

                                            STRDATA = dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobDetailID, 1)
                                            STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                                            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsPackingPlan.Tables(strTableName).Rows(1)(intJ), 1)
                                            STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsPackingPlan.Tables(strTableName).Rows(0)(intJ), 1)
                                            STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsPackingPlan.Tables(strTableName).Rows(0)(intJ), 0)

                                            dbac.fn_sp_ExecuteScalar("SP_02243_I_JobPackingPlan", STRDATA)
                                        End If

                                    Next intJ
                                End If
                            End If

                        End If
                    Next intI

                    'Raw Material Plan Summary
                    For intJ = 0 To dtRMPlanSummary.Rows.Count - 1
                        If fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Quantity"), 0) <> 0 And fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Trans_Quantity"), 0) <> 0 Then
                            STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("ItemID")), 1)
                            STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Trans_Quantity")), 1)
                            STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Quantity")), 1)
                            STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Trans_UOMID")), 1)
                            If fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("IsSubJobApplicable"), False) = False Then
                                STRDATA &= dbac.fn_concat("IsSubJobApplicable", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 1)
                            Else
                                STRDATA &= dbac.fn_concat("IsSubJobApplicable", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                            End If
                            STRDATA &= dbac.fn_concat("JobRMPlanSummaryID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("JobRMPlanSummaryID")), 0)

                            dbac.fn_sp_ExecuteScalar("SP_02245_I_JobRMPlan_Summary", STRDATA)
                        End If
                    Next intJ
                End With

                'Dim strSnoPar As String = ""
                'Dim strVal As String = ""
                'If drSno.Length > 0 Then
                '    For intLoop As Integer = 0 To drSno.Length - 1
                '        strSnoPar = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intJ)("VoucherSerialID"), 1)
                '        strSnoPar &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                '        strSnoPar &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobDetailID, 1)
                '        strSnoPar &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intJ)("ItemID"), 1)
                '        strSnoPar &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intJ)("SerialNo"), 1)
                '        strSnoPar &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intJ)("Quantity"), 1)
                '        strSnoPar &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.JobCard, 0)

                '        'strResult = dbac.fn_sp_ExecuteScalar("SP_02505_IU_PurReceiptSNo", strDetData)
                '        strVal = dbac.fn_sp_ExecuteScalar("USP_IU_TestJobCardSno", strSnoPar)
                '    Next
                'End If
            End If

            If strRetVal.IndexOf(":") >= 1 Then
                sb_SessClear()
                Dim strTraIDNOSplit() As String = strRetVal.Split(":")
                'dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCARD, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                dbac.CommitDBTransaction()

                Dim JobNo As String = ""
                JobNo = strTraIDNOSplit(1).Substring(1)
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCARD, strTraIDNOSplit(0), JobNo, 1)
            End If



            Return strRetVal

        Catch ex As Exception
            sbRollBackTrans()
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim strErrMsg As String = ""
        Dim dtItemsGrid As New DataTable
        Dim dtRMPlan As New DataTable
        Dim dtRMPlanSummary As New DataTable
        Dim dtStagePlan As New DataTable
        Dim dsPackingPlan As New DataSet
        Dim intI, intJ As Integer
        Dim bytAgainst As Byte
        Dim strValidateMsg As String = ""
        Dim strJobDate As String = ""
        '  Threading.Thread.Sleep(5000)
        Dim alParam As New ArrayList
        Dim alSQL As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsJCOptions As DataSet

        Dim strSplitParam() As String
        Dim lngJobID As Long = 0
        Dim lngJobDetailID As Long = 0
        Dim intJobTypeID As Integer = 0
        Dim StrVal As String = ""

        Try
            If strparam = "" Then
                Return ""
            End If

            strSplitParam = Split(strparam, "^")
            If strSplitParam.Length > 0 Then strparam = strSplitParam(0)
            Guidid = strSplitParam(3)
            Dim STRDATA As String, ardata As New ArrayList
            Dim arsql As New ArrayList
            Dim strRetVal As String = ""

            dtItemsGrid = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid), DataTable)
            dtRMPlan = CType(HttpContext.Current.Session("DT_RMGrid" & "_" & Guidid), DataTable)
            dtRMPlanSummary = CType(HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & Guidid), DataTable)
            dtStagePlan = CType(HttpContext.Current.Session("DT_JobStageGrid" & "_" & Guidid), DataTable)
            ''dtStagePlan = CType(HttpContext.Current.Session("SessJCStageGrid"), DataTable)

            dsPackingPlan = CType(HttpContext.Current.Session("DS_PackingPlan" & "_" & Guidid), DataSet)

            bytAgainst = dbac.fn_StrRetVal(strparam, "Against")
            strJobDate = dbac.fn_StrRetVal(strparam, "Date")
            lngJobID = dbac.fn_StrRetVal(strparam, "JobID")
            intJobTypeID = dbac.fn_StrRetVal(strparam, "JobTypeID")

            '''''Validate Stage Duplication
            If Not dtStagePlan Is Nothing Then
                If dtStagePlan.Rows.Count > 0 Then
                    For intRow As Integer = 0 To dtStagePlan.Rows.Count - 1
                        Dim drChkRow() As DataRow
                        drChkRow = dtStagePlan.Select("BaseItemID = " & dtStagePlan.Rows(intRow)("BaseItemID") & " AND StageID = " & dtStagePlan.Rows(intRow)("StageID"))
                        If (drChkRow.Length > 1) Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, lngJobID, strSplitParam(2).Substring(1), 2, "Stage - Duplication")
                            Return "Stage - Duplication"
                        End If
                    Next
                End If
            End If
            ''''''''''''''
            '''''''''''''''''Reference Integrity
            If Not dtRMPlan Is Nothing Then
                For intRow As Integer = 0 To dtRMPlan.Rows.Count - 1
                    If Not dtStagePlan Is Nothing Then
                        Dim drChkRow() As DataRow
                        drChkRow = dtStagePlan.Select("BaseItemID = " & dtRMPlan.Rows(intRow)("BaseItemID") & " AND StageID = " & dtRMPlan.Rows(intRow)("StageID"))
                        If (drChkRow.Length <= 0) Then
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, lngJobID, strSplitParam(2).Substring(1), 2, "Stage - Not Referred in Stage Details")
                            Return "Stage - Not Referred in Stage Details"
                        End If
                    End If
                Next
            End If
            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            'Validate Grid Items based on aOptions
            strValidateMsg = fnValidateItemsGrid(bytAgainst)
            If strValidateMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, lngJobID, strSplitParam(2).Substring(1), 2, strValidateMsg)
                Return strValidateMsg
            End If

            'Validate Ref.Date Should be less than or equal to Job Date.
            strValidateMsg = fnValidateRefDate(bytAgainst, strJobDate)
            If strValidateMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, lngJobID, strSplitParam(2).Substring(1), 2, strValidateMsg)
                Return strValidateMsg
            End If

            'Validate Production Issue Date
            strValidateMsg = fnValidateProdIssueDate(strJobDate, lngJobID)
            If strValidateMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, lngJobID, strSplitParam(2).Substring(1), 2, strValidateMsg)
                Return strValidateMsg
            End If

            'Validate Ref. Item Qty
            strValidateMsg = fnValidateRefQty(bytAgainst, strSplitParam(1), lngJobID, intJobTypeID, strJobDate)
            If strValidateMsg <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.JobCard, lngJobID, strSplitParam(2).Substring(1), 2, strValidateMsg)
                Return strValidateMsg
            End If

            ''Validate Job Qty = Total Packing Qty
            'alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardPackingPlan, 0))
            'alSQL.Add("SP_00502_S_GetKeyOptions")
            'alTblNm.Add("JobcardPackingPlan")
            'If (alSQL.Count > 0) Then
            '    dsJCOptions = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)
            '    If Not dsJCOptions Is Nothing Then
            '        If UCase(fnIIsDBNull(dsJCOptions.Tables("JobcardPackingPlan").Rows(0)("Value"))) = "REQUIRED" Then
            '            strValidateMsg = fnValidateTotPackingQty(bytAgainst)
            '            If strValidateMsg <> "" Then
            '                Return strValidateMsg
            '            End If
            '        End If
            '    End If
            'End If


            strparam = Replace(strparam, "pEID", HttpContext.Current.Session("empid"))
            strparam = Replace(strparam, "pCDT", dbac.fn_LocalDtTime(Session("offset")))
            strparam = Replace(strparam, "pBranchID", HttpContext.Current.Session("BranchID"))
            strparam = Replace(strparam, "pYear", HttpContext.Current.Session("Finyear"))

            Dim strAgainst As String
            Dim snoPrefix
            strAgainst = dbac.fn_StrRetVal(strparam, "Against")

            If (strAgainst = 2) Then
                snoPrefix = "S"
            ElseIf (strAgainst = 3) Then
                snoPrefix = "W"
            ElseIf (strAgainst = 4) Then
                snoPrefix = "J"
            End If

            dbac.OpenDatabase()
            dbac.BeginDBTransaction()

            If (Not HttpContext.Current.Session("SessJCItemGridID" & "_" & Guidid) Is Nothing) Then
                Dim strJobItemsdel As String
                Dim strJobItemsDelsplit() As String
                strJobItemsdel = CType(HttpContext.Current.Session("SessJCItemGridID" & "_" & Guidid), String)
                If strJobItemsdel.Trim <> "" Then
                    strJobItemsDelsplit = strJobItemsdel.Split(",")
                    For intI = 0 To UBound(strJobItemsDelsplit)
                        dbac.fn_sp_ExecuteScalar("SP_02250_D_JobItems", dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobItemsDelsplit(intI), 0))
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("SessJCStageGridID" & "_" & Guidid) Is Nothing) Then

                ' ''Dim strJobDetStagedel As String = ""
                ' ''Dim strJobDetStagedelsplit() As String
                ' ''strJobStagedel = CType(HttpContext.Current.Session("SessJCItemGridID"), String)
                ' ''If strJobStagedel.Trim <> "" Then
                ' ''    strJobStageDelsplit = strJobStagedel.Split(",")
                ' ''    For intI = 0 To UBound(strJobStageDelsplit)
                ' ''        dbac.fn_sp_ExecuteScalar("SP_02251_D_JobStage", dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobStageDelsplit(intI), 0))
                ' ''    Next
                ' ''End If

                Dim strJobStagedel As String = ""
                Dim strJobStageDelsplit() As String
                strJobStagedel = CType(HttpContext.Current.Session("SessJCStageGridID" & "_" & Guidid), String)
                If strJobStagedel.Trim <> "" Then
                    strJobStageDelsplit = strJobStagedel.Split(",")
                    For intI = 0 To UBound(strJobStageDelsplit)
                        dbac.fn_sp_ExecuteScalar("SP_02251_D_JobStage", dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobStageDelsplit(intI), 0))
                    Next
                End If
            End If

            ' ''If (Not HttpContext.Current.Session("DT_JobStageGridID") Is Nothing) Then
            ' ''    Dim strJobStagedel As String
            ' ''    Dim strJobStageDelsplit() As String
            ' ''    strJobStagedel = CType(HttpContext.Current.Session("DT_JobStageGridID"), String)
            ' ''    If strJobStagedel.Trim <> "" Then
            ' ''        strJobStageDelsplit = strJobStagedel.Split(",")
            ' ''        For intI = 0 To UBound(strJobStageDelsplit)
            ' ''            dbac.fn_sp_ExecuteScalar("SP_02251_D_JobStage", dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobStageDelsplit(intI), 0))
            ' ''        Next
            ' ''    End If
            ' ''End If


            'Delete Raw Material Plan and Packing Plan
            dbac.fn_sp_ExecuteScalar("SP_02253_D_JobPackingPlanAndRMPlan", dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 0))

            strRetVal = dbac.fn_sp_ExecuteScalar("SP_02241_IU_Jobs", strparam)

            If lngJobID > 0 Then
                With dtItemsGrid
                    For intI = 0 To .Rows.Count - 1
                        Dim strSaleOrderID As String = ""
                        Dim strSaleOrderDetailID As String = ""
                        Dim strWorkOrderID As String = ""
                        Dim strWorkOrderSummaryID As String = ""
                        Dim strMaster_JobID As String = ""
                        Dim strJobRMPlanSummaryID As String = ""
                        Dim strCustomerID As String = ""
                        Dim strDesignID As String = ""
                        Dim strDesign_SPGravity As String = ""
                        Dim strJobDetailID As String = ""

                        If bytAgainst = 2 Then
                            strSaleOrderID = fnIIsDBNull(.Rows(intI)("RefID"))
                            strSaleOrderDetailID = fnIIsDBNull(.Rows(intI)("RefDetailId"))
                        ElseIf bytAgainst = 3 Then
                            strWorkOrderID = fnIIsDBNull(.Rows(intI)("RefID"))
                            strWorkOrderSummaryID = fnIIsDBNull(.Rows(intI)("RefDetailId"))
                        ElseIf bytAgainst = 4 Then
                            strMaster_JobID = fnIIsDBNull(.Rows(intI)("RefID"))
                            strJobRMPlanSummaryID = fnIIsDBNull(.Rows(intI)("RefDetailId"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("CustomerID")) <> "0" Then
                            strCustomerID = fnIIsDBNull(.Rows(intI)("CustomerID"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("DesignID")) <> "0" Then
                            strDesignID = fnIIsDBNull(.Rows(intI)("DesignID"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("Design_SPGravity")) <> "0" Then
                            strDesign_SPGravity = fnIIsDBNull(.Rows(intI)("Design_SPGravity"))
                        End If

                        If fnIIsDBNull(.Rows(intI)("JobDetailID")) <> "0" Then
                            strJobDetailID = fnIIsDBNull(.Rows(intI)("JobDetailID"))
                            lngJobDetailID = strJobDetailID
                        End If

                        STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                        STRDATA &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleOrderID, 1)
                        STRDATA &= dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strSaleOrderDetailID, 1)
                        STRDATA &= dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strWorkOrderID, 1)
                        STRDATA &= dbac.fn_concat("WorkOrderSummaryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strWorkOrderSummaryID, 1)
                        STRDATA &= dbac.fn_concat("Master_JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strMaster_JobID, 1)
                        STRDATA &= dbac.fn_concat("JobRMPlanSummaryID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobRMPlanSummaryID, 1)
                        STRDATA &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(.Rows(intI)("ItemID")), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(.Rows(intI)("TransQty")), 1)
                        STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(.Rows(intI)("Qty")), 1)
                        STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(.Rows(intI)("TransUOMID")), 1)
                        STRDATA &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDesignID, 1)
                        STRDATA &= dbac.fn_concat("Design_SPGravity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, strDesign_SPGravity, 1)
                        STRDATA &= dbac.fn_concat("Specification", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, fnIIsDBNull(.Rows(intI)("Spec")), 1)
                        STRDATA &= dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strJobDetailID, 1)
                        STRDATA &= dbac.fn_concat("BatchNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, IIf(.Rows(intI)("SerialNoType") = "3", snoPrefix & Right(Session("FinYear"), 2) & "-" & .Rows(intI)("RefID"), ""), 0)

                        Dim strJDID As String = ""
                        strJDID = dbac.fn_sp_ExecuteScalar("SP_02242_IU_JobDetails", STRDATA)
                        If strJobDetailID = "" Then lngJobDetailID = strJDID

                        If lngJobDetailID > 0 Then

                            'Raw Material Plan
                            If Not dtRMPlan Is Nothing Then
                                Dim dvRMPlan As DataView = dtRMPlan.DefaultView
                                If bytAgainst = 1 Then
                                    dvRMPlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID"))
                                Else
                                    dvRMPlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID")) & " AND RefDetailID = " & fnIIsDBNull(.Rows(intI)("RefDetailID"))
                                End If

                                dvRMPlan.Sort = "OrdNo ASC"

                                For intJ = 0 To dvRMPlan.Count - 1
                                    STRDATA = dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobDetailID, 1)
                                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                                    STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvRMPlan(intJ)("ItemID")), 1)
                                    STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvRMPlan(intJ)("TransQty")), 1)
                                    STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvRMPlan(intJ)("Qty")), 1)
                                    STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvRMPlan(intJ)("TransUOMID")), 1)
                                    STRDATA &= dbac.fn_concat("IsRollPlan", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, fnIIsDBNull(dvRMPlan(intJ)("IsRollPlan"), 0), 1)
                                    STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvRMPlan(intJ)("StageID"), 0), 0)

                                    dbac.fn_sp_ExecuteScalar("SP_02244_I_JobRawMaterialPlan", STRDATA)
                                Next intJ
                            End If


                            If Not dtStagePlan Is Nothing Then
                                'Stage Plan
                                Dim dvStagePlan As DataView = dtStagePlan.DefaultView
                                If bytAgainst = 1 Then
                                    dvStagePlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID")) & " AND ICURRENT_AMD <> 'D'"
                                Else
                                    dvStagePlan.RowFilter = "BaseItemID = " & fnIIsDBNull(.Rows(intI)("ItemID")) & " AND RefDetailID = " & fnIIsDBNull(.Rows(intI)("RefDetailID")) & " AND ICURRENT_AMD <> 'D'"
                                End If

                                ' ''dvStagePlan.RowFilter = "ICURRENT_AMD <> 'D'"
                                For intJ = 0 To dvStagePlan.Count - 1
                                    STRDATA = dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobDetailID, 1)
                                    STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                                    STRDATA &= dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dvStagePlan(intJ)("StageID")), 1)
                                    STRDATA &= dbac.fn_concat("JobStageID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvStagePlan(intJ)("JobStageID")), 1)
                                    STRDATA &= dbac.fn_concat("ProductionTypeid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvStagePlan(intJ)("ProductionType_id")), 1)
                                    STRDATA &= dbac.fn_concat("ProductionPointID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dvStagePlan(intJ)("ProductionPointID")), 0)

                                    StrVal = dbac.fn_sp_ExecuteScalar("SP_02246_I_JobStage", STRDATA)
                                Next intJ
                            End If

                            'Packing Plan
                            If Not dsPackingPlan Is Nothing Then
                                Dim strTableName As String = ""
                                If bytAgainst = 1 Then
                                    strTableName = CStr(fnIIsDBNull(.Rows(intI)("ItemID")))
                                Else
                                    strTableName = CStr(fnIIsDBNull(.Rows(intI)("ItemID")) & "^" & fnIIsDBNull(.Rows(intI)("RefDetailID")))
                                End If
                                If dsPackingPlan.Tables.Contains(strTableName) Then
                                    For intJ = 2 To dsPackingPlan.Tables(strTableName).Columns.Count - 1
                                        If fnIIsDBNull(dsPackingPlan.Tables(strTableName).Rows(0)(intJ)) <> "0" And fnIIsDBNull(dsPackingPlan.Tables(strTableName).Rows(0)(intJ)) <> "" Then
                                            STRDATA = dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobDetailID, 1)
                                            STRDATA &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                                            STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dsPackingPlan.Tables(strTableName).Rows(1)(intJ), 1)
                                            STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsPackingPlan.Tables(strTableName).Rows(0)(intJ), 1)
                                            STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dsPackingPlan.Tables(strTableName).Rows(0)(intJ), 0)
                                            dbac.fn_sp_ExecuteScalar("SP_02243_I_JobPackingPlan", STRDATA)
                                        End If
                                    Next intJ
                                End If
                            End If
                        End If
                    Next intI

                    'Raw Material Plan Summary
                    For intJ = 0 To dtRMPlanSummary.Rows.Count - 1
                        '''                        If fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Quantity"), 0) = 0 And fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Trans_Quantity"), 0) = 0 And fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("JobRMPlanSummaryID"), 0) = 0 Then
                        If fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Quantity"), 0) = 0 And fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Trans_Quantity"), 0) = 0 And fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("JobRMPlanSummaryID"), 0) = "0" Then
                            Continue For
                        End If

                        STRDATA = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("ItemID")), 1)
                        STRDATA &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Trans_Quantity")), 1)
                        STRDATA &= dbac.fn_concat("Trans_Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Quantity")), 1)
                        STRDATA &= dbac.fn_concat("Trans_UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("Trans_UOMID")), 1)
                        If fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("IsSubJobApplicable"), False) = False Then
                            STRDATA &= dbac.fn_concat("IsSubJobApplicable", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 0, 1)
                        Else
                            STRDATA &= dbac.fn_concat("IsSubJobApplicable", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1)
                        End If
                        STRDATA &= dbac.fn_concat("JobRMPlanSummaryID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, fnIIsDBNull(dtRMPlanSummary.Rows(intJ)("JobRMPlanSummaryID")), 0)
                        dbac.fn_sp_ExecuteScalar("SP_02245_I_JobRMPlan_Summary", STRDATA)

                    Next intJ
                End With
            End If

            If (strRetVal.Trim = "1") And (strRetVal.Trim <> "-1" Or strRetVal.Trim <> "-100") Then
                sb_SessClear()
                'dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCARD, lngJobID, strSplitParam(2), 1)
                Dim JobNo As String = ""
                JobNo = strSplitParam(2).Substring(1)
                dbac.CommitDBTransaction()
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCARD, lngJobID, JobNo, 2)
            End If


            Return strRetVal

        Catch ex As Exception
            sbRollBackTrans()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            Else
                Return "-1"
            End If
        End Try
    End Function

    Private Function fnValidateRefDate(ByVal bytAgainst As Byte, ByVal strJobDate As String) As String
        Dim alSQLDate As New ArrayList
        Dim alParamDate As New ArrayList
        Dim dtItemsGrid As New DataTable
        Dim dsRefDates As DataSet
        Dim intLoop As Integer
        Dim strMessage As String = ""
        Dim strParam As String = ""

        If bytAgainst <> 1 Then

            dtItemsGrid = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid), DataTable)

            With dtItemsGrid.DefaultView
                .Sort = "RefID"

                Dim strRefID As String = ""

                For intLoop = 0 To .Count - 1
                    dsRefDates = Nothing
                    If strRefID <> CStr(fnIIsDBNull(.Item(intLoop)("RefID"))) Then
                        strParam = dbac.fn_concat("RefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, .Item(intLoop)("RefID"), 1)
                        strParam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, bytAgainst, 0)
                        alParamDate.Add(strParam)
                        alSQLDate.Add("SP_02248_S_GetJobRefDates")
                        strRefID = CStr(fnIIsDBNull(.Item(intLoop)("RefID")))
                    End If
                Next

                strRefID = ""
                dsRefDates = dbac.fn_sp_DataSet(alSQLDate, alParamDate)

                If Not dsRefDates Is Nothing Then
                    If dsRefDates.Tables.Count > 0 Then
                        If dsRefDates.Tables(0).Rows.Count > 0 Then
                            Dim intIndex As Integer = 0
                            For intLoop = 0 To .Count - 1
                                If strRefID <> CStr(fnIIsDBNull(.Item(intLoop)("RefID"))) Then
                                    If CDate(strJobDate) < CDate(dsRefDates.Tables(CStr(intIndex)).Rows(0)("Date")) Then
                                        strMessage &= CStr(.Item(intLoop)("RefNo")) & "/ " & Format(CDate(CStr(dsRefDates.Tables(CStr(intIndex)).Rows(0)("Date"))), "dd-MMM-yyyy") & ","
                                    End If
                                    intIndex = intIndex + 1
                                    strRefID = CStr(fnIIsDBNull(.Item(intLoop)("RefID")))
                                End If
                            Next
                        End If
                    End If
                End If
               
            End With
            If (strMessage.Length > 0) Then
                If bytAgainst = 2 Then
                    strMessage = "Voucher Date Should be >= SO Approved Date (SO -  " & Left(strMessage, strMessage.Length - 1) & " )"
                ElseIf bytAgainst = 3 Then
                    strMessage = "Voucher Date Should be >= WO Approved Date (WO -  " & Left(strMessage, strMessage.Length - 1) & " )"
                ElseIf bytAgainst = 4 Then
                    strMessage = "Voucher Date Should be >= Job Approved Date (Job -  " & Left(strMessage, strMessage.Length - 1) & " )"
                End If
            End If
        End If

        Return strMessage
    End Function

    Private Function fnValidateProdIssueDate(ByVal strJobDate As String, ByVal lngJobID As Long) As String
        Dim alSQLDate As New ArrayList
        Dim alParamDate As New ArrayList

        Dim dsProdIssueDates As DataSet
        Dim intLoop As Integer
        Dim strMessage As String = ""
        Dim strParam As String = ""


        strParam = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 0)
        alParamDate.Add(strParam)
        alSQLDate.Add("SP_02259_S_GetJobProdIssueDate")

        dsProdIssueDates = dbac.fn_sp_DataSet(alSQLDate, alParamDate)

        If Not dsProdIssueDates Is Nothing Then
            If dsProdIssueDates.Tables.Count > 0 Then
                For intLoop = 0 To dsProdIssueDates.Tables(0).Rows.Count - 1
                    If CDate(strJobDate) > CDate(dsProdIssueDates.Tables(0).Rows(intLoop)("Date")) Then
                        strMessage &= "JobCard Date should be <= " & CStr(dsProdIssueDates.Tables(0).Rows(intLoop)("Date")) & " (Date of Prd.Issue No - " & CStr(dsProdIssueDates.Tables(0).Rows(intLoop)("No")) & ")" & vbCrLf
                    End If
                Next
            End If
        End If

        Return strMessage
    End Function

    Private Function fnValidateTotPackingQty(ByVal bytAgainst As Byte) As String
        Dim dsPackingPlan As DataSet
        Dim dtItemsGrid As New DataTable
        Dim intIGrid, intPPL As Integer
        Dim strMessage As String = ""

        dsPackingPlan = CType(HttpContext.Current.Session("DS_PackingPlan" & "_" & Guidid), DataSet)
        dtItemsGrid = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid), DataTable)

        If Not dsPackingPlan Is Nothing Then
            Dim strTableName As String = ""
            Dim decJobQty, decTotPackQty As Decimal

            For intIGrid = 0 To dtItemsGrid.Rows.Count - 1
                decTotPackQty = 0
                decJobQty = fnIIsDBNull(dtItemsGrid.Rows(intIGrid)("TransQty"), 0)

                If bytAgainst = 1 Then
                    strTableName = CStr(fnIIsDBNull(dtItemsGrid.Rows(intIGrid)("ItemID")))
                Else
                    strTableName = CStr(fnIIsDBNull(dtItemsGrid.Rows(intIGrid)("ItemID")) & "^" & fnIIsDBNull(dtItemsGrid.Rows(intIGrid)("RefDetailID")))
                End If

                If dsPackingPlan.Tables.Contains(strTableName) Then
                    If dsPackingPlan.Tables(strTableName).Columns.Count > 2 Then
                        For intPPL = 2 To dsPackingPlan.Tables(strTableName).Columns.Count - 1
                            If fnIIsDBNull(dsPackingPlan.Tables(strTableName).Rows(0)(intPPL)) <> "0" And fnIIsDBNull(dsPackingPlan.Tables(strTableName).Rows(0)(intPPL)) <> "" Then
                                decTotPackQty += fnIIsDBNull(dsPackingPlan.Tables(strTableName).Rows(0)(intPPL), 0) * Val(dsPackingPlan.Tables(strTableName).Columns(intPPL).ColumnName)
                            End If
                        Next intPPL

                        If decJobQty <> decTotPackQty Then
                            strMessage += fnIIsDBNull(dtItemsGrid.Rows(intIGrid)("PartNumber")) & " - Total Packing Qty(" & decTotPackQty & ") should be equal to Job Quantity(" & decJobQty & ")." & vbCrLf
                        End If
                    End If
                End If
            Next intIGrid
        End If
        Return strMessage
    End Function

    Private Function fnValidateRefQty(ByVal bytAgainst As Byte, ByVal bytOverRideQty As Byte, ByVal lngJobID As Long, ByVal intJobTypeID As Integer, ByVal strJobDate As Date)
        Dim strMsg As String = ""
        Dim strLastRefID As String = ""
        Dim strParam As String = ""
        Dim dtItemsGrid As New DataTable
        Dim dsRefQty As DataSet
        Dim intLoop As Integer
        Dim alParam As New ArrayList
        Dim alSQL As New ArrayList
        Dim alTblNm As New ArrayList
        Dim strData As String = ""
        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim arTabNme As New ArrayList

        If bytAgainst <> 1 And bytOverRideQty = 0 Then
            dtItemsGrid = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid), DataTable)
            Dim dvItemsGrid As DataView = dtItemsGrid.DefaultView
            dvItemsGrid.Sort = "RefID ASC"

            For intLoop = 0 To dvItemsGrid.Count - 1
                ' ''If strLastRefID <> CStr(fnIIsDBNull(dvItemsGrid(intLoop)("RefID"))) Then
                ' ''    strParam = dbac.fn_concat("RefID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, fnIIsDBNull(dvItemsGrid(intLoop)("RefID")), 1)
                ' ''    strParam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, bytAgainst, 1)
                ' ''    strParam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                ' ''    strParam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intJobTypeID, 1)
                ' ''    strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Session("FinYear"), 0)

                ' ''    alParam.Add(strParam)
                ' ''    alSQL.Add("USP_20182_S_RefNoItemsDet")
                ' ''    alTblNm.Add(CStr(fnIIsDBNull(dvItemsGrid(intLoop)("RefID"))))
                ' ''    strLastRefID = fnIIsDBNull(dvItemsGrid(intLoop)("RefID"))
                ' ''End If

                If fnIIsDBNull(dvItemsGrid(intLoop)("JobDetailID")) <> 0 Then
                    Dim dsMfgQty As DataSet
                    strData = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngJobID, 1)
                    strData &= dbac.fn_concat("JobDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dvItemsGrid(intLoop)("JobDetailID"), 0)
                    dsMfgQty = dbac.fn_sp_DataSetTblNm("USP_20180_MfgJobs", strData, "MFGJobs")

                    If Not dsMfgQty Is Nothing Then
                        If dsMfgQty.Tables.Count > 0 Then
                            If dsMfgQty.Tables("MFGJobs").Rows.Count > 0 Then
                                If CDbl(dvItemsGrid(intLoop)("Qty")) < CDbl(dsMfgQty.Tables("MFGJobs").Rows(0)("Produced_Quantity")) Then
                                    strMsg &= dvItemsGrid(intLoop)("PartNumber") & " - Qty Should be >=" & CDbl(dsMfgQty.Tables("MFGJobs").Rows(0)("Produced_Quantity")) & Chr(13)
                                End If
                            End If
                        End If
                    End If
                End If

            Next

            ' ''dsRefQty = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            'Dim dsMfgQty As DataSet
            'dsMfgQty = dbac.fn_sp_DataSetTblNm(arSql, arData, arTabNme)

            ' ''If Not dsRefQty Is Nothing Then
            ' ''    Dim strRefName As String = ""
            ' ''    If bytAgainst = 2 Then
            ' ''        strRefName = "SO.No - "
            ' ''    ElseIf bytAgainst = 3 Then
            ' ''        strRefName = "WO.No - "
            ' ''    ElseIf bytAgainst = 4 Then
            ' ''        strRefName = "Job No - "
            ' ''    End If
            ' ''    For intLoop = 0 To dvItemsGrid.Count - 1
            ' ''        Dim drRow() As DataRow = dsRefQty.Tables(CStr(fnIIsDBNull(dvItemsGrid(intLoop)("RefID")))).Select("RefID = " & fnIIsDBNull(dvItemsGrid(intLoop)("RefID")) & " AND RefDetailID = " & fnIIsDBNull(dvItemsGrid(intLoop)("RefDetailID")) & " AND ItemID = " & fnIIsDBNull(dvItemsGrid(intLoop)("ItemID")))
            ' ''        If drRow.Length > 0 Then
            ' ''            If CDbl(fnIIsDBNull(dvItemsGrid(intLoop)("Qty"), 0)) > CDbl(fnIIsDBNull(drRow(0)("Qty"), 0)) Then
            ' ''                strMsg &= strRefName & fnIIsDBNull(dvItemsGrid(intLoop)("RefNo")) & " - " & fnIIsDBNull(dvItemsGrid(intLoop)("PartNumber")) & " Qty should be <= " & fnIIsDBNull(drRow(0)("Qty"), 0) & vbCrLf
            ' ''            End If
            ' ''        End If
            ' ''    Next
            ' ''End If

            ''''Validate Produced Qty
            'If Not dsMfgQty Is Nothing Then
            '    Dim strRefName As String = ""
            '    For intLoop = 0 To dvItemsGrid.Count - 1

            '        If Not dsMfgQty Is Nothing And dsMfgQty.Tables.Count > 0 Then
            '            If dsMfgQty.Tables("MFGJobs").Rows.Count > 0 Then
            '                If CDbl(dvItemsGrid(intLoop)("Qty")) < CDbl(dsMfgQty.Tables("MFGJobs").Rows(intLoop)("Produced_Quantity")) Then
            '                    strMsg &= dvItemsGrid(intLoop)("PartNumber") & " - Qty Should be >=" & CDbl(dsMfgQty.Tables("MFGJobs").Rows(intLoop)("Produced_Quantity")) & Chr(13)
            '                End If
            '            End If
            '        End If
            '    Next
            'End If
        End If

        Return strMsg
    End Function

    Private Function fnValidateItemsGrid(ByVal bytAgainst As Byte) As String
        Dim strMsg As String = ""
        Dim dtItemsGrid As New DataTable
        Dim strJobVsItems As String = ""
        Dim strJobVsSaleOrder As String = ""
        Dim strJobVsWorkOrder As String = ""
        Dim strJobVsJob As String = ""
        Dim intLoop As Integer

        Dim alParam As New ArrayList
        Dim alSQL As New ArrayList
        Dim alTblNm As New ArrayList
        Dim dsJCOptions As DataSet

        alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsItems, 0))
        alSQL.Add("SP_00502_S_GetKeyOptions")
        alTblNm.Add("JobcardVsItems")

        alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsSalesOrder, 0))
        alSQL.Add("SP_00502_S_GetKeyOptions")
        alTblNm.Add("JobcardVsSalesOrder")

        alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsWorkOrder, 0))
        alSQL.Add("SP_00502_S_GetKeyOptions")
        alTblNm.Add("JobcardVsWorkOrder")

        alParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsJob, 0))
        alSQL.Add("SP_00502_S_GetKeyOptions")
        alTblNm.Add("JobcardVsJob")

        If (alSQL.Count > 0) Then
            dsJCOptions = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            If Not dsJCOptions Is Nothing Then
                strJobVsItems = fnIIsDBNull(dsJCOptions.Tables("JobcardVsItems").Rows(0)("Value"))
                strJobVsSaleOrder = fnIIsDBNull(dsJCOptions.Tables("JobcardVsSalesOrder").Rows(0)("Value"))
                strJobVsWorkOrder = fnIIsDBNull(dsJCOptions.Tables("JobcardVsWorkOrder").Rows(0)("Value"))
                strJobVsJob = fnIIsDBNull(dsJCOptions.Tables("JobcardVsJob").Rows(0)("Value"))
            End If
        End If

        dtItemsGrid = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid), DataTable)

        Dim intRefCount As Integer = 0
        Dim strLastRefID As String = ""
        Dim dvItems As DataView = dtItemsGrid.DefaultView
        dvItems.Sort = "RefID ASC"

        If UCase(strJobVsItems) = "ONE" Then
            If dtItemsGrid.Rows.Count > 1 Then
                Return "Add only one Item"
            End If
        End If

        For intLoop = 0 To dvItems.Count - 1
            If strLastRefID <> CStr(fnIIsDBNull(dvItems(intLoop)("RefID"))) Then
                intRefCount += 1
                strLastRefID = fnIIsDBNull(dvItems(intLoop)("RefID"))
            End If
        Next

        If intRefCount > 1 Then
            If bytAgainst = 2 Then
                If UCase(strJobVsSaleOrder) = "ONE" Then
                    Return "Add only one Sale Order"
                End If
            ElseIf bytAgainst = 3 Then
                If UCase(strJobVsWorkOrder) = "ONE" Then
                    Return "Add only one Work Order"
                End If
            ElseIf bytAgainst = 4 Then
                If UCase(strJobVsJob) = "ONE" Then
                    Return "Add only one Job"
                End If
            End If
        End If

        Return ""
    End Function

    Private Sub sbRollBackTrans()
        Try
            dbac.RollbackDBTransaction()
        Catch ex As Exception
        End Try
    End Sub

    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Guidid = strparam
        sb_SessClear()
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Dim strData() As String = Split(strparam, "^")
            Guidid = strData(2)
            Dim strResult As String = ""
            strResult = dbac.fn_sp_Execute("SP_02252_D_Jobs", strData(0))

            If strResult = "1" And strResult <> "-1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strData(0), "JobID")
                'dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCARD, strTraID, strData(1), 3)
                Dim JobNo As String = ""
                JobNo = strData(1).Substring(1)
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.MFGJOBCARD, strTraID, JobNo, 3)
            End If
            sb_SessClear()

            Return strResult
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    Sub sb_SessClear()
        'HttpContext.Current.Session("MfgJobCardflag") = Nothing
        HttpContext.Current.Session("DT_JobStageGridID" & "_" & Guidid) = ""
        HttpContext.Current.Session("DT_JobCardSnoSummary" & "_" & Guidid) = Nothing

        If Not HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid) Is Nothing Then
            Dim dt As New DataTable
            dt = HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid)
            dt.Rows.Clear()
            HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid) = dt
        End If

        If Not HttpContext.Current.Session("SessJCStageGrid" & "_" & Guidid) Is Nothing Then
            Dim dt As DataTable
            dt = HttpContext.Current.Session("SessJCStageGrid" & "_" & Guidid)
            dt.Rows.Clear()
            HttpContext.Current.Session("SessJCStageGrid" & "_" & Guidid) = dt
        End If

        If Not HttpContext.Current.Session("DT_JobStageGrid" & "_" & Guidid) Is Nothing Then
            Dim dt As New DataTable
            dt = HttpContext.Current.Session("DT_JobStageGrid" & "_" & Guidid)
            dt.Rows.Clear()
            HttpContext.Current.Session("DT_JobStageGrid" & "_" & Guidid) = dt
        End If

        If Not HttpContext.Current.Session("DT_RMGrid" & "_" & Guidid) Is Nothing Then
            Dim dt As New DataTable
            dt = HttpContext.Current.Session("DT_RMGrid" & "_" & Guidid)
            dt.Rows.Clear()
            HttpContext.Current.Session("DT_RMGrid" & "_" & Guidid) = dt
        End If

        If Not HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & Guidid) Is Nothing Then
            Dim dt As New DataTable
            dt = HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & Guidid)
            dt.Rows.Clear()
            HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & Guidid) = dt
        End If

        If Not HttpContext.Current.Session("DS_PackingPlan" & "_" & Guidid) Is Nothing Then
            Dim dt As New DataTable
            Dim dsPackingPlan As New DataSet
            'dt = CType(HttpContext.Current.Session("DS_PackingPlan"), DataTable)
            'dt.Rows.Clear()
            HttpContext.Current.Session("DS_PackingPlan" & "_" & Guidid) = dsPackingPlan
        End If

    End Sub

    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function

    '<WebMethod(EnableSession:=True)> _
    'Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal customerid As Integer, ByVal intAgainst As String, ByVal JobTypeID As Integer, ByVal bytIsRMGrid As Byte) As String
    '    Dim strparam As String
    '    Dim strsplit() As String
    '    Dim cv As New ConvertDtToStr
    '    Dim ret As String = ""
    '    Dim ds As New DataSet

    '    If bytIsRMGrid = 1 Then
    '        strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
    '        ds = dbac.fn_sp_DataSetTblNm("sp_02265_S_RMItems", strparam, "Items")
    '    Else
    '        If intAgainst = 1 Then
    '            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
    '            strparam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, JobTypeID, 0)
    '            ds = dbac.fn_sp_DataSetTblNm("sp_02234_S_Items", strparam, "Items")
    '        Else
    '            strsplit = no.Split("/")

    '            Dim StrData As String = ""
    '            Dim RefNo As String
    '            StrData = strsplit(0).Trim

    '            If intAgainst = 4 Then
    '                RefNo = StrData.Substring(1)
    '            Else
    '                RefNo = strsplit(0)
    '            End If


    '            strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(RefNo), 1)
    '            If strsplit.Length > 1 Then
    '                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
    '            Else
    '                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
    '            End If

    '            strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
    '            strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(customerid = 0, "", customerid), 1)
    '            strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
    '            strparam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(JobTypeID = 0, "", JobTypeID), 1)
    '            strparam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, intAgainst, 0)
    '            ds = dbac.fn_sp_DataSetTblNm("sp_02233_S_RefItems", strparam, "Items")
    '        End If
    '    End If

    '    If Not ds Is Nothing Then
    '        ret = cv.ConvertDtToStr(ds.Tables("Items"), "PartNumber", "ItemID")
    '    End If

    '    Return ret
    'End Function

    <WebMethod(EnableSession:=True)> _
   Public Function fnGetPartNumberList(ByVal searchtext As String, ByVal no As String, ByVal customerid As Integer, ByVal intAgainst As String, ByVal JobTypeID As Integer, ByVal bytIsRMGrid As Byte, ByVal RefnoLen As Integer, ByVal JobId As Integer) As String
        Dim strparam As String
        Dim strsplit() As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        Dim ds As New DataSet

        If bytIsRMGrid = 1 Then
            strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_02265_S_RMItems", strparam, "Items")
        Else
            If intAgainst = 1 Then
                strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
                strparam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, JobTypeID, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_02234_S_Items", strparam, "Items")
            Else
                strsplit = no.Split("/")

                Dim StrData As String = ""
                Dim RefNo As String
                StrData = strsplit(0).Trim
                'Dim intRefnoLen As Integer = CInt(RefnoLen)
                If intAgainst = 4 Then
                    RefNo = StrData.Substring(RefnoLen)
                Else
                    RefNo = strsplit(0)
                End If


                strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(RefNo), 1)
                If strsplit.Length > 1 Then
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
                Else
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If

                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(customerid = 0, "", customerid), 1)
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
                strparam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(JobTypeID = 0, "", JobTypeID), 1)
                strparam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, intAgainst, 1)
                strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobId, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_02233_S_RefItems", strparam, "Items")
            End If
        End If

        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("Items"), "PartNumber", "ItemID")
        End If

        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
Public Function fnGetItemNameList(ByVal searchtext As String, ByVal no As String, ByVal customerid As Integer, ByVal intAgainst As String, ByVal JobTypeID As Integer, ByVal bytIsRMGrid As Byte, ByVal RefnoLen As Integer, ByVal JobId As Integer) As String
        Dim strparam As String
        Dim strsplit() As String
        Dim cv As New ConvertDtToStr
        Dim ret As String = ""
        Dim ds As New DataSet

        If bytIsRMGrid = 1 Then
            strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_02265_S_RMItemsName", strparam, "Items")
        Else
            If intAgainst = 1 Then
                strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
                strparam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, JobTypeID, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_02234_S_ItemsName", strparam, "Items")
            Else
                strsplit = no.Split("/")

                Dim StrData As String = ""
                Dim RefNo As String
                StrData = strsplit(0).Trim
                'Dim intRefnoLen As Integer = CInt(RefnoLen)
                If intAgainst = 4 Then
                    RefNo = StrData.Substring(RefnoLen)
                Else
                    RefNo = strsplit(0)
                End If


                strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(RefNo), 1)
                If strsplit.Length > 1 Then
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
                Else
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If

                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(customerid = 0, "", customerid), 1)
                strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
                strparam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, IIf(JobTypeID = 0, "", JobTypeID), 1)
                strparam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, intAgainst, 1)
                strparam &= dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobId, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_02233_S_RefItemsName", strparam, "Items")
            End If
        End If

        If Not ds Is Nothing Then
            ret = cv.ConvertDtToStr(ds.Tables("Items"), "ItemName", "ItemID")
        End If

        Return ret
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim intItemID As Int16 = 0
            Dim strUOMName As String = ""
            Dim intUOMID As Int16 = 0
            Dim intUOMScale As Int16 = 0
            Dim decGravity As Decimal
            Dim strDesignNo As String = ""
            Dim strDesignID As String = "0"
            Dim strDesignSPGravity As String = "0"
            Dim intserialnotype As Integer = "0"

            Dim alSQL As New ArrayList
            Dim alParam As New ArrayList

            alSQL.Add("SP_02235_S_ItemsDet")
            alParam.Add(strParam)

            alSQL.Add("SP_02261_S_DesignNo")
            alParam.Add(strParam)

            ds = dbac.fn_sp_DataSet(alSQL, alParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")

                    strUOMName = ds.Tables(0).Rows(0)("UOM")
                    intUOMID = ds.Tables(0).Rows(0)("UOMID")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMScale")
                    decGravity = Val(ds.Tables(0).Rows(0)("Gravity") & "")
                    intserialnotype = ds.Tables(0).Rows(0)("SerialNo_Type")
                End If

                If (ds.Tables(1).Rows.Count > 0) Then
                    strDesignNo = fnIIsDBNull(ds.Tables(1).Rows(0)("DesignNo"))
                    strDesignID = fnIIsDBNull(ds.Tables(1).Rows(0)("DesignID"))
                    strDesignSPGravity = fnIIsDBNull(ds.Tables(1).Rows(0)("SPGravity"))
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & decGravity & "^" & strDesignNo & "^" & strDesignID & "^" & strDesignSPGravity & "^" & intserialnotype
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    ' ''<WebMethod(EnableSession:=True)> _
    ' ''Public Function GetRefItemData(ByVal strParam As String) As String
    ' ''    Try
    ' ''        Dim ds As New DataSet
    ' ''        Dim dbac As New DBAccess.DBAccess
    ' ''        Dim retstring As String = ""
    ' ''        Dim strTransUomName As String = ""
    ' ''        Dim strTransUomID As String = ""
    ' ''        Dim strBaseUomName As String = ""
    ' ''        Dim strBaseUomID As String = ""
    ' ''        Dim strUOMScale As String = ""
    ' ''        Dim decQty, decTransQty As Decimal
    ' ''        Dim decGravity As Decimal
    ' ''        Dim strDesignNo As String = ""
    ' ''        Dim strDesignID As String = "0"
    ' ''        Dim strDesignSPGravity As String = "0"
    ' ''        Dim strSpec As String = ""
    ' ''        Dim snoType As String = ""

    ' ''        Dim alSQL As New ArrayList
    ' ''        Dim alParam As New ArrayList

    ' ''        Dim intRefID As Integer
    ' ''        Dim intRefType As Integer
    ' ''        Dim intJobTypeID As Integer
    ' ''        Dim dtJobDate As Date

    ' ''        intRefID = dbac.fn_StrRetVal(strParam, "RefID")
    ' ''        intRefType = dbac.fn_StrRetVal(strParam, "RefType")
    ' ''        intJobTypeID = dbac.fn_StrRetVal(strParam, "JobTypeID")
    ' ''        dtJobDate = dbac.fn_StrRetVal(strParam, "Date")

    ' ''        strParam = dbac.fn_concat("RefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefID, 1)
    ' ''        strParam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefType, 1)
    ' ''        strParam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intJobTypeID, 0)

    ' ''        alSQL.Add("SP_02247_S_RefItemDet")
    ' ''        alParam.Add(strParam)

    ' ''        strParam = dbac.fn_concat("RefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefID, 1)
    ' ''        strParam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefType, 1)
    ' ''        strParam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intJobTypeID, 1)
    ' ''        strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dtJobDate, 0)

    ' ''        alSQL.Add("SP_02262_S_RefItemDesignNo")
    ' ''        alParam.Add(strParam)

    ' ''        ds = dbac.fn_sp_DataSet(alSQL, alParam)

    ' ''        If Not ds Is Nothing Then
    ' ''            If (ds.Tables(0).Rows.Count > 0) Then
    ' ''                strTransUomName = ds.Tables(0).Rows(0)("TransUOMName")
    ' ''                strTransUomID = ds.Tables(0).Rows(0)("Trans_UOMID")
    ' ''                strBaseUomName = ds.Tables(0).Rows(0)("BaseUOMName")
    ' ''                strBaseUomID = ds.Tables(0).Rows(0)("BaseUOMID")
    ' ''                strUOMScale = ds.Tables(0).Rows(0)("UOMScale")
    ' ''                decQty = Val(ds.Tables(0).Rows(0)("Qty") & "")
    ' ''                decTransQty = Val(ds.Tables(0).Rows(0)("TransQty") & "")
    ' ''                decGravity = Val(ds.Tables(0).Rows(0)("Gravity") & "")
    ' ''                strSpec = fnIIsDBNull(ds.Tables(0).Rows(0)("Spec"))
    ' ''                snoType = ds.Tables(0).Rows(0)("SerialNoType")
    ' ''            End If

    ' ''            If (ds.Tables(1).Rows.Count > 0) Then
    ' ''                strDesignNo = fnIIsDBNull(ds.Tables(1).Rows(0)("DesignNo"))
    ' ''                strDesignID = fnIIsDBNull(ds.Tables(1).Rows(0)("DesignID"))
    ' ''                strDesignSPGravity = fnIIsDBNull(ds.Tables(1).Rows(0)("SPGravity"), 0)
    ' ''            End If
    ' ''        End If

    ' ''        retstring = strTransUomName & "^" & strTransUomID & "^" & strUOMScale & "^" & strBaseUomName & "^" & strBaseUomID & "^" & decQty & "^" & decTransQty & "^" & decGravity & "^" & strDesignNo & "^" & strDesignID & "^" & strDesignSPGravity & "^" & strSpec & "^" & snoType '& "^" & Right(Session("FinYear"), 2)
    ' ''        Return retstring

    ' ''    Catch ex As Exception
    ' ''        Return ex.Message
    ' ''    End Try
    ' ''End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetDesignNo(ByVal searchtext As String, ByVal intItemID As Integer, ByVal intUOMID As Integer) As String
        Try
            Dim strparam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            Dim ds As New DataSet

            strparam = dbac.fn_concat("DesignNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intItemID, 0)
            'strparam &= dbac.fn_concat("UOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intUOMID, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_02237_S_GetDesignNos", strparam, "DN")


            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("DN"), "DesignNo", "DesignID")
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function GetStages(ByVal searchtext As String) As String
        Try
            Dim strparam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            Dim ds As New DataSet

            strparam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_02240_S_Stages", strparam, "Stages")

            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("Stages"), "Name", "StageID")
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    'Govind 17-Dec-2010
    <WebMethod(EnableSession:=True)> _
    Public Function LastVno_Type(ByVal jobTypeID As Integer) As String
        Dim ds As New DataSet
        Dim strResult As String = ""
        Dim strParam As String = ""

        strParam = dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, jobTypeID, 1)
        strParam &= dbac.fn_concat("JobBranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
        strParam &= dbac.fn_concat("JobYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)

        ds = dbac.fn_sp_DataSetTblNm("SP_10534_S_LastJobNo_Type", strParam, "LastVno")
        If Not ds Is Nothing Then
            If ds.Tables("LastVno").Rows.Count > 0 Then
                strResult = ds.Tables("LastVno").Rows(0)("No")
            End If
        End If
        Return strResult
    End Function

    <WebMethod(EnableSession:=True)> _
  Public Function fnSerialNoHandling() As String
        Try
            Dim dsSerial As New DataSet
            Dim intIndexi As Integer
            Dim intIndexj As Integer
            Dim bolSer As Boolean = False
            Dim strErrMsg As String = ""
            Dim strData As String = ""
            Dim arSql As New ArrayList
            Dim arData As New ArrayList
            Dim arTabNme As New ArrayList

            Dim dtJobItemGrid As DataTable = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & Guidid), DataTable)
            Dim dtSerialnoSummary As DataTable = CType(HttpContext.Current.Session("DT_JobCardSnoSummary" & "_" & Guidid), System.Data.DataTable)
            'SerialNoType
            Dim drPur() As DataRow
            drPur = dtJobItemGrid.Select("SerialNoType <>" & 0 & " AND ICURRENT_AMD<>'D' AND ICURRENT_AMD <>'X'")
            For intIndexi = 0 To drPur.Length - 1
                For intIndexj = 0 To dtSerialnoSummary.Rows.Count - 1
                    If CInt(drPur(intIndexi)("ItemId")) = CInt(dtSerialnoSummary.Rows(intIndexj)("ItemId")) Then
                        bolSer = True
                        Exit For
                    End If
                Next
                If bolSer = False Then
                    strErrMsg &= "This " & drPur(intIndexi)("RefNo") & "-" & drPur(intIndexi)("PartNumber") & " Should Serial No " & Chr(13)
                End If
                bolSer = False
            Next

            For intIndexi = 0 To dtSerialnoSummary.Rows.Count - 1
                strData = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSerialnoSummary.Rows(intIndexi)("ItemId"), 0)
                'strData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtSerialnoSummary.Rows(intIndexi)("VoucherID"), 0)
                arSql.Add("SP_02509_S_SNoValidate")
                arData.Add(strData)
                arTabNme.Add("SerialNo" & CStr(intIndexi))
            Next
            dsSerial = dbac.fn_sp_DataSetTblNm(arSql, arData, arTabNme)

            For intIndexi = 0 To dtSerialnoSummary.Rows.Count - 1
                For intIndexj = 0 To dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows.Count - 1
                    If CInt(dtSerialnoSummary.Rows(intIndexi)("ItemId")) = CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("ItemId")) And dtSerialnoSummary.Rows(intIndexi)("SerialNo") = dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("SerialNo") And CInt(dtSerialnoSummary.Rows(intIndexi)("VoucherLineID")) <> CInt(dsSerial.Tables("SerialNo" & CStr(intIndexi)).Rows(intIndexj)("VoucherLineID")) Then
                        strErrMsg &= "This " & dtSerialnoSummary.Rows(intIndexi)("SerialNo") & " Serial No Already Exist " & Chr(13)
                    End If
                Next
            Next
            If strErrMsg <> "" Then
                Return strErrMsg
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
        Public Function GetProductionPoints(ByVal SearchText As String, ByVal ProdnTypeid As String) As String
        Try
            Dim strparam As String
            Dim ds As New DataSet
            Dim ret As String = ""
            Dim cv As New ConvertDtToStr
            strparam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, SearchText, 1)
            strparam += dbac.fn_concat("ProdnTypeid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ProdnTypeid, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_00058_S_ProductionPoint", strparam, "ProdnDet")
            If Not ds Is Nothing Then
                ret = cv.ConvertDtToStr(ds.Tables("ProdnDet"), "Name", "ID")
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function RMGetStages(ByVal searchtext As String, ByVal strGuidid As String) As String
        Try

            Dim dtStageGrid As New DataTable
            Dim StageGridID As String = ""
            Dim intLoop As Integer
            dtStageGrid = CType(HttpContext.Current.Session("SessJCStageGrid" & "_" & strGuidid), DataTable)

            Dim drRow() As DataRow
            drRow = dtStageGrid.Select("ICURRENT_AMD <>'X'")

            For intLoop = 0 To drRow.Length - 1
                If StageGridID <> "" Then
                    StageGridID = StageGridID & "," & drRow(intLoop)("StageID")
                Else
                    StageGridID = drRow(intLoop)("StageID")
                End If
            Next

            Dim strparam As String
            Dim cv As New ConvertDtToStr
            Dim ret As String = ""
            Dim ds As New DataSet

            strparam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtext, 1)
            strparam += dbac.fn_concat("StageID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, StageGridID, 0)
            ds = dbac.fn_sp_DataSetTblNm("USP_00059_S_Stages", strparam, "Stages")

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    ret = cv.ConvertDtToStr(ds.Tables("Stages"), "Name", "StageID")
                End If
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function


    <WebMethod(EnableSession:=True)> _
    Public Function GetRefItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strTransUomName As String = ""
            Dim strTransUomID As String = ""
            Dim strBaseUomName As String = ""
            Dim strBaseUomID As String = ""
            Dim strUOMScale As String = ""
            Dim decQty, decTransQty As Decimal
            Dim decGravity As Decimal
            Dim strDesignNo As String = ""
            Dim strDesignID As String = "0"
            Dim strDesignSPGravity As String = "0"
            Dim strSpec As String = ""
            Dim snoType As String = ""

            Dim alSQL As New ArrayList
            Dim alParam As New ArrayList

            Dim intRefID As Integer
            Dim intRefType As Integer
            Dim intJobTypeID As Integer
            Dim dtJobDate As Date

            intRefID = dbac.fn_StrRetVal(strParam, "RefID")
            intRefType = dbac.fn_StrRetVal(strParam, "RefType")
            intJobTypeID = dbac.fn_StrRetVal(strParam, "JobTypeID")
            dtJobDate = dbac.fn_StrRetVal(strParam, "Date")

            strParam = dbac.fn_concat("RefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefID, 1)
            strParam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefType, 1)
            strParam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intJobTypeID, 0)

            alSQL.Add("SP_02247_S_RefItemDet")
            alParam.Add(strParam)

            strParam = dbac.fn_concat("RefID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefID, 1)
            strParam &= dbac.fn_concat("RefType", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intRefType, 1)
            strParam &= dbac.fn_concat("JobTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intJobTypeID, 1)
            strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dtJobDate, 0)

            alSQL.Add("SP_02262_S_RefItemDesignNo")
            alParam.Add(strParam)

            ds = dbac.fn_sp_DataSet(alSQL, alParam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strTransUomName = ds.Tables(0).Rows(0)("TransUOMName")
                    strTransUomID = ds.Tables(0).Rows(0)("Trans_UOMID")
                    strBaseUomName = ds.Tables(0).Rows(0)("BaseUOMName")
                    strBaseUomID = ds.Tables(0).Rows(0)("BaseUOMID")
                    strUOMScale = ds.Tables(0).Rows(0)("UOMScale")
                    decQty = Val(ds.Tables(0).Rows(0)("Qty") & "")
                    decTransQty = Val(ds.Tables(0).Rows(0)("TransQty") & "")
                    decGravity = Val(ds.Tables(0).Rows(0)("Gravity") & "")
                    strSpec = fnIIsDBNull(ds.Tables(0).Rows(0)("Spec"))
                    snoType = ds.Tables(0).Rows(0)("SerialNoType")
                End If

                If (ds.Tables(1).Rows.Count > 0) Then
                    strDesignNo = fnIIsDBNull(ds.Tables(1).Rows(0)("DesignNo"))
                    strDesignID = fnIIsDBNull(ds.Tables(1).Rows(0)("DesignID"))
                    strDesignSPGravity = fnIIsDBNull(ds.Tables(1).Rows(0)("SPGravity"), 0)
                End If
            End If

            '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            retstring = strTransUomName & "^" & strTransUomID & "^" & strUOMScale & "^" & strBaseUomName & "^" & strBaseUomID & "^" & decQty & "^" & decTransQty & "^" & decGravity & "^" & strDesignNo & "^" & strDesignID & "^" & strDesignSPGravity & "^" & strSpec & "^" & snoType '& "^" & Right(Session("FinYear"), 2)
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    ''Private Function fnFillStageRawmaterialsGrid(ByVal intItemID As Int32, ByVal dblQty As Double, ByVal intTransUOMID As Integer, ByVal DesignID As Integer, ByVal strDate As String) As String
    ''    Dim strParam As String = ""

    ''    'Raw Materials and Packing Materials
    ''    strParam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intItemID, 1)
    ''    strParam &= dbac.fn_concat("Qty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dblQty, 1)
    ''    strParam &= dbac.fn_concat("TransUOMID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intTransUOMID, 1)


    ''    If Not IsDBNull(ds.Tables("RefItemDet").Rows(intLoop)("DesignID")) Then
    ''        strParam &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ds.Tables("RefItemDet").Rows(intLoop)("DesignID"), 1)
    ''    Else
    ''        strParam &= dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "", 1)
    ''    End If
    ''    strParam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDate.Text, 0)
    ''    ''strParam &= dbac.fn_concat("DesignID", EnumDbtype.DbTypeBigInt, "", 0)

    ''    dsRM = dbac.fn_sp_DataSetTblNm("SP_02236_S_DesignRawMaterials", strParam, "RawMaterials")

    ''    If Not dsRM Is Nothing Then
    ''        Dim drRow As DataRow
    ''        Dim intOrdNo As Integer = 1
    ''        For Each drRow In dsRM.Tables("RawMaterials").Rows
    ''            drRow("RefDetailID") = ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")
    ''            drRow("OrdNo") = intOrdNo
    ''            dtInvRMGrid.ImportRow(drRow)
    ''            strDesignID = drRow("DesignID")
    ''            strDesignNo = drRow("DesignNo")
    ''            strDesign_SPGravity = fnIIsDBNull(drRow("Design_SPGravity"), "0")
    ''            intOrdNo = intOrdNo + 1
    ''        Next
    ''    End If
    ''    ds.Tables("RefItemDet").Rows(intLoop)("DesignNo") = strDesignNo
    ''    ds.Tables("RefItemDet").Rows(intLoop)("DesignID") = strDesignID
    ''    ds.Tables("RefItemDet").Rows(intLoop)("Design_SPGravity") = strDesign_SPGravity
    ''    ds.Tables("RefItemDet").AcceptChanges()
    ''    dtItemsGrid.ImportRow(ds.Tables("RefItemDet").Rows(intLoop))

    ''    'Packing Plan
    ''    If dsPackingPlan.Tables.Contains(CStr(ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID"))) Then dsPackingPlan.Tables.Remove(CStr(ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")))
    ''    Dim dsPackings As DataSet
    ''    Dim intPLoop As Integer
    ''    strParam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ds.Tables("RefItemDet").Rows(intLoop)("ItemID"), 0)
    ''    dsPackings = dbac.fn_sp_DataSetTblNm("SP_02238_S_Packings", strParam, "Packings")

    ''    If Not dsPackings Is Nothing Then
    ''        Dim dtPackingPlan As New DataTable
    ''        dtPackingPlan.TableName = CStr(ds.Tables("RefItemDet").Rows(intLoop)("ItemID") & "^" & ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID"))
    ''        dtPackingPlan.Columns.Add("ProductCode")
    ''        dtPackingPlan.Columns.Add("Item")

    ''        For intPLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
    ''            With dtPackingPlan
    ''                .Columns.Add(CStr(dsPackings.Tables("Packings").Rows(intPLoop)("Packing"))).Caption = dsPackings.Tables("Packings").Rows(intPLoop)("PackingHeader")
    ''            End With
    ''        Next
    ''        dtPackingPlan.AcceptChanges()

    ''        Dim drPRow As DataRow
    ''        drPRow = dtPackingPlan.NewRow
    ''        drPRow("ProductCode") = ds.Tables("RefItemDet").Rows(intLoop)("PartNumber")
    ''        drPRow("Item") = ds.Tables("RefItemDet").Rows(intLoop)("Item")
    ''        dtPackingPlan.Rows.Add(drPRow)

    ''        drPRow = dtPackingPlan.NewRow
    ''        For intPLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
    ''            drPRow(CStr(dsPackings.Tables("Packings").Rows(intPLoop)("Packing"))) = CStr(dsPackings.Tables("Packings").Rows(intPLoop)("PackingItemID"))
    ''        Next

    ''        dtPackingPlan.Rows.Add(drPRow)
    ''        dtPackingPlan.AcceptChanges()

    ''        dsPackingPlan.Tables.Add(dtPackingPlan)
    ''        dsPackingPlan.AcceptChanges()


    ''        '''''''''''''''''''''''''''''''''' sathish
    ''        Dim strRefDetailID As String = ds.Tables("RefItemDet").Rows(intLoop)("RefDetailID")
    ''        If Not dsRM Is Nothing Then
    ''            If dsRM.Tables.Count > 0 Then
    ''                Dim drStRow As DataRow
    ''                For Each drStRow In dsRM.Tables("RawMaterials1").Rows
    ''                    drStRow("RefDetailID") = strRefDetailID
    ''                    dtInvJobStage.ImportRow(drStRow)
    ''                Next
    ''            End If
    ''        End If

    ''        dtInvJobStage.AcceptChanges()

    ''        ''''''''''''''''''''''''''''''''''''''''''''''''''
    ''    End If
    ''End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetStageRows(ByVal JobId As Integer) As Integer
        Try
            Dim strparam As String = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobId, 0)
            Dim dsStageCount As DataSet = dbac.fn_sp_DataSet("SP_20353_S_StageDetails", strparam)
            Return dsStageCount.Tables(0).Rows(0)("stages")
        Catch ex As Exception

        End Try
    End Function

End Class
