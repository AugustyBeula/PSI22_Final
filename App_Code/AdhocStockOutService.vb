Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports Microsoft.VisualBasic
Imports System.Net.Mail
Imports System.Net
Imports System.IO

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class AdhocStockOutService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim strResult As String = ""
    'Dim dbac As New DBAccess.DBAccess
    Dim dbac As New ClsDBAccess.ClsDBAccess

    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim inti As Integer
    Dim intj As Integer
    Dim dt As New System.Data.DataTable

    Dim arCsql As New ArrayList
    Dim arCdata As New ArrayList
    Dim arCTName As New ArrayList
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim strretval1 As String = ""
            Dim strretval As String = ""
            Dim lngAdhocStkOutID As Long
            Dim strData As String
            Dim ArData As New ArrayList, ardataDET As New ArrayList, arsqlDET As New ArrayList
            Dim ArSql As New ArrayList
            Dim strFormSplit() As String = strparam.Split("^")
            Guidid = strFormSplit(6)
            Dim strsparamplit() As String = strparam.Split("~")
            'Dim strtypesplit() As String = strsparamplit(10).Split("$")
            Dim strtypesplit As String = dbac.fn_StrRetVal(strparam, "AdhocStockOutType")
            '   Threading.Thread.Sleep(3000)
            'Dim strStockpointspoint() As String = strsparamplit(12).Split("$")
            Dim strStockpointspoint As String = dbac.fn_StrRetVal(strparam, "StockPoint")
            Dim dbltotalqty As Double
            Dim dbltotalAmount As Double
            Dim strparamchk As String = ""
            Dim strerror As String = ""

            Dim strStockPointID As String = dbac.fn_StrRetVal(strparam, "StockPoint")

            '//Selvakumar 25-Jun-2011
            Dim strTransport As String = dbac.fn_StrRetVal(strparam, "Transport")
            Dim strTransportRefNo As String = dbac.fn_StrRetVal(strparam, "TransportRefNo")
            Dim strAdDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strRemarks As String = dbac.fn_StrRetVal(strparam, "Remarks")
            Dim strReceivedFrom As String = dbac.fn_StrRetVal(strparam, "ReceivedFrom")
            Dim strSupplierID As String = dbac.fn_StrRetVal(strparam, "SupplierID")
            Dim strCustomerID As String = dbac.fn_StrRetVal(strparam, "CustomerID")
            Dim strPurpose As String = dbac.fn_StrRetVal(strparam, "Purpose")
            'Selvakumar 25-Jun-2011//
            Dim dtSnoSummary As DataTable
            If (Not HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid), System.Data.DataTable)


                dtSnoSummary = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid), DataTable)
                Dim drSno() As DataRow
                If Not dtSnoSummary Is Nothing Then
                    drSno = dbac.fn_UpdateDetail_Dt_DX(dtSnoSummary)
                End If

                If strtypesplit = 1 Then
                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    'Dim strGenINWID() As String = strsparamplit(11).Split("$")
                    Dim strGenINWID As String = dbac.fn_StrRetVal(strparam, "AdhocStockInID")

                    For inti = 0 To dt.Rows.Count - 1
                        strparamchk = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        strparamchk &= dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockInDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01249_S_ADHOCINALLQTY")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If

                    For inti = 0 To dt.Rows.Count - 1
                        If ds.Tables("QtyChk" & CStr(inti)).Rows.Count > 0 Then
                            If dt.Rows(inti)("Qty") > ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") Then
                                strerror &= "Item " & dt.Rows(inti)("Item") & "  <= Ad-hoc Stock INW Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") & Chr(13)
                            End If
                        End If
                    Next
                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, "", "", 1, strerror)
                        Return strerror
                    End If
                End If

                strerror = ""
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("Rate") <= 0 Then
                        strerror &= "Item " & dt.Rows(inti)("Item") & " Rate Should be  > 0 " & Chr(13)
                    End If
                Next
                If strerror <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, "", "", 1, strerror)
                    Return strerror
                End If

                For inti = 0 To dt.Rows.Count - 1
                    dbltotalqty = dbltotalqty + CType(dt.Rows(inti)("Qty"), Double)
                    dbltotalAmount = dbltotalAmount + (CType(dt.Rows(inti)("Qty"), Double) * CType(dt.Rows(inti)("Rate"), Double))
                Next
                strparam &= dbac.fn_concat("TotalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dbltotalqty, 1)
                strparam &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotalAmount, 1)
                strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                'ArData.Add(strparam)
                'ArSql.Add("SP_01242_I_ADHOCSTOCKOUT")
               

                If dbltotalqty <= 0 Then
                    strretval = "Caution: It seems you have double clicked, here after kindly click once."
                End If
                If strretval <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, "", "", 1, strretval)
                    Return strretval
                End If


                'Govind 03-Jan-2011
                If HttpContext.Current.Session("IsOnlineSales") = 1 Then
                    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 0)
                    If strRtn <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, "", "", 1, strRtn)
                        Return strRtn
                    End If
                End If

                Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strStockpointspoint, 0)

                If ChkResult <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, "", "", 1, ChkResult)
                    Return ChkResult
                End If


                If strFormSplit(1) = 1 Then
                    strData = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFormSplit(2), 1)
                    strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
                    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                    ArData.Add(strData)
                    ArSql.Add("SP_02506_IU_AdhocOutFormJJ")
                End If
                If strFormSplit(3) = 1 Then
                    strData = dbac.fn_concat("FormJJ57F3", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFormSplit(4), 1)
                    strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
                    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
                    ArData.Add(strData)
                    ArSql.Add("SP_02507_IU_AdhocOutForm57F3")
                End If

                strretval = dbac.fn_InsMasDet_RetAutos(ArSql, ArData)

                Dim Dv As New Data.DataView

                For inti = 0 To dt.Rows.Count - 1
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockpointspoint, 1) 'ConfigurationManager.AppSettings("StockPointID"), 1)
                    strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1) 'dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 0)
                    arCdata.Add(strData)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("stock" & CStr(inti))
                Next
                ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                arCdata.Clear()
                arCsql.Clear()
                arCTName.Clear()

                For inti = 0 To dt.Rows.Count - 1
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockpointspoint, 1) 'ConfigurationManager.AppSettings("StockPointID"), 1)
                    strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemId"), 1)
                    strData &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    If ds.Tables("stock" & CStr(inti)).Rows.Count > 0 Then
                        strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ds.Tables("stock" & CStr(inti)).Rows(0)("STOCK"), 0)
                    Else
                        strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If

                    arCdata.Add(strData)
                    arCsql.Add("RP_10262_S_CostPriceValue")
                    arCTName.Add("CostRate" & CStr(inti))
                Next
                ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)



                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                ArData.Add(strparam)
                ArSql.Add("SP_01242_I_ADHOCSTOCKOUT")
                '   strResult = dbac.fn_sp_ExecuteScalar("SP_01242_I_ADHOCSTOCKOUT", strparam)
               
                'lngAdhocStkOutID = Val(strResult)
                'strretval = strResult

                For inti = 0 To dt.Rows.Count - 1
                    strData = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    strData &= dbac.fn_concat("AdhocStockInID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockInID"), 1)
                    'strData &= dbac.fn_concat("AdhocStockInID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strData &= dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockInDetailID"), 1)
                    strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(inti)("ItemID"), 1)
                    strData &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Rate"), 1)
                    strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    strData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(inti)("Amount"), 1)
                    If strtypesplit = 2 Then
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dt.Rows(inti)("DueDate"), 1)
                    Else
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                    End If
                    If ds.Tables("CostRate" & CStr(inti)).Rows.Count > 0 Then
                        strData &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ds.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice"), 1)
                    Else
                        strData &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                    End If
                    strData &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Packing"), 1)
                    strData &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Description"), 0)

                    ArData.Add(strData)
                    ArSql.Add("SP_01243_IU_AdhocSOUTDet")

                    '  strResult = dbac.fn_sp_ExecuteScalar("SP_01243_IU_AdhocSOUTDet", strData)

                    Dim lngAdhocStkOutDetailID As Long
                    lngAdhocStkOutDetailID = Val(strResult)
                    Dim dQty As Double
                    dQty = dt.Rows(inti)("Qty")
                    Dim strDetData As String = ""
                    If (drSno.Length > 0 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                        Dim dSerialQty As Double = 0
                        For intj = 0 To drSno.Length - 1
                            If dt.Rows(inti)("ItemId") = drSno(intj)("ItemID") Then
                                strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                                strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
                                strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockPointID, 0)
                                dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                '   strResult = dbac.fn_sp_ExecuteScalar("USP_20202_IU_AdhocStockOutSno", strDetData)
                                ardataDET.Add(strDetData)
                                arsqlDET.Add("USP_20202_IU_AdhocStockOutSno")
                            End If
                        Next

                        If (dQty <> dSerialQty And Val(dt.Rows(inti)("SerialNoType")) <> 3 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                            strretval1 = "Serial No Qty does not match for " & CStr(dt.Rows(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, "", "", 1, strretval1)
                            dbac.RollbackDBTransaction()
                            Return strretval1
                        End If
                    End If
                    If (drSno.Length = 0 And Val(dt.Rows(inti)("SerialNoType")) <> 0) Then
                        strretval1 = "Enter Serial Number for Part Number " & CStr(dt.Rows(inti)("PartNumber")) & "."
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, "", "", 1, strretval1)
                        dbac.RollbackDBTransaction()
                        Return strretval1
                    End If

                Next
            End If

            ' ''If strtypesplit = 1 Then
            ' ''    For inti = 0 To dt.Rows.Count - 1
            ' ''        strData = dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockInDetailID"), 0)
            ' ''        ArData.Add(strData)
            ' ''        ArSql.Add("SP_01248_U_AdhocINQtyAgainstDel")
            ' ''    Next
            ' ''End If


            'If dbltotalqty <= 0 Then
            '    strretval = "Caution: It seems you have double clicked, here after kindly click once."
            'End If
            'If strretval <> "" Then
            '    Return strretval
            'End If


            ''Govind 03-Jan-2011
            'If HttpContext.Current.Session("IsOnlineSales") = 1 Then
            '    Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 0)
            '    If strRtn <> "" Then
            '        Return strRtn
            '    End If
            'End If

            'Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strStockpointspoint, 0)

            'If ChkResult <> "" Then
            '    Return ChkResult
            'End If


            'If strFormSplit(1) = 1 Then
            '    strData = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFormSplit(2), 1)
            '    strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            '    strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            '    strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
            '    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
            '    ArData.Add(strData)
            '    ArSql.Add("SP_02506_IU_AdhocOutFormJJ")
            'End If
            'If strFormSplit(3) = 1 Then
            '    strData = dbac.fn_concat("FormJJ57F3", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strFormSplit(4), 1)
            '    strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            '    strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
            '    strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
            '    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 0)
            '    ArData.Add(strData)
            '    ArSql.Add("SP_02507_IU_AdhocOutForm57F3")
            'End If

            'strretval = dbac.fn_InsMasDet_RetAutos(ArSql, ArData)

            'If strretval.IndexOf(":") >= 1 Then
            '    Dim strTraIDNOSplit() As String = strretval.Split(":")
            '    Dim strMsg As String
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
            '    If strTransport <> "" And strTransportRefNo <> "" Then
            '        If strReceivedFrom = 1 Or strReceivedFrom = 2 Then
            '            strMsg = MailingDetails(strTransport, strTransportRefNo, strTraIDNOSplit(1), strAdDate, strRemarks, strSupplierID, strCustomerID, strFormSplit(5), strPurpose)
            '            strretval = strretval & ":" & strMsg
            '        End If
            '    End If
            '    sb_SessClear()
            'End If

            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(ArSql, arsqlDET, ArData, ardataDET, "AdhocStockOut", dtSnoSummary)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If
            If strretval.IndexOf(":") >= 1 Then
                dbac.CommitDBTransaction()
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If

            Return strretval
        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            End If
            Return "-1"
            'Return ex.Message
        End Try
    End Function
    Public Function MailingDetails(ByVal strTransport As String, ByVal strTransportRefNo As String, ByVal strTraIDNOSplit As String, ByVal strAdDate As String, ByVal strRemarks As String, ByVal strSupplierID As String, ByVal strCustomerID As String, ByVal strExecutive As String, ByVal strPurpose As String)

        Try
            Dim dt As DataTable
            Dim dsEmail As DataSet
            Dim arData As New ArrayList
            Dim arSql As New ArrayList
            Dim arTName As New ArrayList
            Dim strparam As String = ""
            Dim strFromMailID As String = ""
            Dim strEmailTo As String = ""
            Dim strCCMailID As String = ""
            Dim strbranch As String
            Dim strCompany As String


            Dim mailSubject As String
            Dim mailBody As String

            If strSupplierID <> "" Or strCustomerID <> "" Then
                If strSupplierID <> "" Then
                    strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSupplierID, 0)
                    arData.Add(strparam)
                    arSql.Add("USP_00152_S_SupplierEMail")
                    arTName.Add("Email")
                ElseIf strCustomerID <> "" Then
                    strparam = dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strCustomerID, 0)
                    arData.Add(strparam)
                    arSql.Add("USP_00151_S_CustomerEMail")
                    arTName.Add("Email")
                End If

                strbranch = HttpContext.Current.Session("BranchID")
                strCompany = HttpContext.Current.Session("companynm")

                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strbranch, 0)
                arData.Add(strparam)
                arSql.Add("USP_00153_S_BranchAddress")
                arTName.Add("BranchAddress")

                dsEmail = dbac.fn_sp_DataSetTblNm(arSql, arData, arTName)
                dt = CType(HttpContext.Current.Session("SessAdhocStockOUT"), DataTable)

                strFromMailID = ConfigurationManager.AppSettings("FromMailId")
                strCCMailID = ConfigurationManager.AppSettings("CCMailId")

                If Not dsEmail Is Nothing Then
                    If dsEmail.Tables.Count > 0 Then
                        If dsEmail.Tables("EMail").Rows.Count > 0 Then
                            strEmailTo = dsEmail.Tables("EMail").Rows(0)("EMail")

                            mailSubject = "Despatch Details M/s." & dsEmail.Tables("EMail").Rows(0)("Name")
                            mailBody = "Dear Sir/Madam <br><br> We have despatched the following Parts from our<b> " & dsEmail.Tables("BranchAddress").Rows(0)("Name") & "  </b>branch vide our Ad-hoc Stock Out. <b>     " & strTraIDNOSplit & "</b>  dt. <b>    " & strAdDate & "<br><br>"
                            mailBody &= "<table width=600 cellpaddiing=1 cellspacing=1 border=0>"
                            mailBody &= "<tr style='Background-color:#A3CAF6;font-family:Verdana; font-weight:bold; font-size:12px; color:#000000; text-align:left; width:120'><td><b>Part Number</b></td><td><b>Item Name</b></td><td><b>Qty</b></td></tr>"
                            If Not dt Is Nothing Then
                                For intLoop As Integer = 0 To dt.Rows.Count - 1
                                    If (intLoop Mod 2) = 0 Then
                                        mailBody &= "<tr style='Background-color:#BED9F7;font-family:Verdana; font-size:12px; color:#000000; text-align:left;'><td>" & fnIIsDBNull(dt.Rows(intLoop)("PartNumber")) & "</td><td>" & fnIIsDBNull(dt.Rows(intLoop)("Item")) & "</td><td>" & fnIIsDBNull(dt.Rows(intLoop)("Qty")) & "</td><tr>"
                                    Else
                                        mailBody &= "<tr style='Background-color:#EBF3FB;font-family:Verdana; font-size:12px; color:#000000; text-align:left;'><td>" & fnIIsDBNull(dt.Rows(intLoop)("PartNumber")) & "</td><td>" & fnIIsDBNull(dt.Rows(intLoop)("Item")) & "</td><td>" & fnIIsDBNull(dt.Rows(intLoop)("Qty")) & "</td><tr>"
                                    End If
                                Next
                            End If
                            If dsEmail.Tables.Count > 1 Then
                                If dsEmail.Tables("BranchAddress").Rows.Count > 0 Then
                                    mailBody &= "</table>" & "</b><br>Purpose &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: " & strPurpose & "<br> Transport &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;: " & strTransport & "<br>Transport Ref No &nbsp;&nbsp;: " & strTransportRefNo & "<br><br>" & "<b>Remarks :</b> " & UCase(strRemarks) & " <br><br>" & "Thanks & Regards " & "<br><br><b>" & strExecutive & "<br>----------------------------------------------------------<br>" & UCase(strCompany) & "</b><br>" & dsEmail.Tables("BranchAddress").Rows(0)("Address1") & "<br>" & dsEmail.Tables("BranchAddress").Rows(0)("Address2") & "<br>" & dsEmail.Tables("BranchAddress").Rows(0)("City") & " - " & dsEmail.Tables("BranchAddress").Rows(0)("Pincode") & "<br>Telephone : " & dsEmail.Tables("BranchAddress").Rows(0)("Phone1") & ", " & dsEmail.Tables("BranchAddress").Rows(0)("Phone2") & "<br>Mobile : " & dsEmail.Tables("BranchAddress").Rows(0)("Mobile") & "<br>EMail : " & dsEmail.Tables("BranchAddress").Rows(0)("Email")
                                End If
                            End If

                            If strEmailTo <> "" And Not strEmailTo Is Nothing Then
                                Dim myMail As New MailMessage '(strFromMailID, strEmailTo, mailSubject, mailBody)
                                myMail.From = New MailAddress(strFromMailID)
                                myMail.To.Add(strEmailTo)
                                myMail.IsBodyHtml = True
                                myMail.Body = mailBody
                                myMail.Subject = mailSubject

                                If Not strCCMailID = "" Then
                                    myMail.CC.Add(strCCMailID)
                                End If

                                Dim smtpclient As New SmtpClient
                                smtpclient.EnableSsl = True
                                smtpclient.Host = ConfigurationManager.AppSettings("Host")
                                smtpclient.Port = ConfigurationManager.AppSettings("Port")
                                smtpclient.Credentials = New NetworkCredential(ConfigurationManager.AppSettings("LoginUser"), ConfigurationManager.AppSettings("LoginPwd"))
                                smtpclient.Send(myMail)
                                myMail.Dispose()
                                Return "1"
                            Else
                                If strSupplierID <> "" Then
                                    Return "2"
                                Else
                                    Return "3"
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            Return "0"
        End Try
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
    Private Function CheckQtyBeforeInsertUpdate(ByVal intStockpointspoint As String, ByVal intVoucherID As String) As String
        Try
            Dim ds As New System.Data.DataSet
            Dim arData As New ArrayList
            Dim arSql As New ArrayList
            Dim arTName As New ArrayList
            Dim strparam As String = ""
            Dim strdata As String
            'Dim intIndex As Int16
            Dim intcnt As Integer
            Dim Dvaq() As DataRow
            Dim strMessage As String = ""
            dt = CType(HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid), DataTable)

            Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
            'Stock  Checking for Items in Interface in Update Mode
            For intcnt = 0 To Dvaq.Length - 1
                strdata = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                strdata &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intStockpointspoint, 1)
                strdata &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                strdata &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strdata &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                strdata &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intcnt)("ItemId"), 1)
                strdata &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVoucherID, 1)
                strdata &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 0)
                arData.Add(strdata)
                arSql.Add("sp_00841_S_Stock")
                arTName.Add("stock" & CStr(intcnt))
            Next
            ds = dbac.fn_sp_DataSetTblNm(arSql, arData, arTName)
            If Not ds Is Nothing Then
                For intcnt = 0 To Dvaq.Length - 1
                    If ds.Tables("stock" & CStr(intcnt)).Rows.Count > 0 Then
                        If Dvaq(intcnt)("Qty") > ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock") Then
                            strMessage &= " Stock for " & Dvaq(intcnt)("PartNumber") & " should be Less than " & ds.Tables("stock" & CStr(intcnt)).Rows(0)("stock") & Chr(13)
                        End If
                    Else
                        strMessage &= Dvaq(intcnt)("PartNumber") & " Stock Doesn't Exist for this Item" & Chr(13)
                    End If
                Next
            End If
            Return strMessage
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Dim strReturn As String = ""
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)

        Dim strparamdel As String
        Try
            Dim strData As String = ""
            Dim ArData As New ArrayList
            Dim ArSql As New ArrayList
            Dim strTraID As String = dbac.fn_StrRetVal(strparam, "AdhocStockOutID")

            If Not HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid) Is Nothing Then
                Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid), DataTable)
                If dtSnoSummary.Rows.Count > 0 Then
                    For inti = 0 To dtSnoSummary.Rows.Count - 1
                        strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtSnoSummary.Rows(inti)("HSerialID"), 1)
                        strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txAdhocStockOuts_SerialNos", 0)
                        ArData.Add(strparamdel)
                        ArSql.Add("Usp_00003_D_SerialHistory")
                    Next
                End If
            End If

            ArData.Add(strparam)
            ArSql.Add("SP_01250_D_ADHOCSOUT")

            'If (Not HttpContext.Current.Session("SessAdhocStockOUT") Is Nothing) Then
            '    dt = CType(HttpContext.Current.Session("SessAdhocStockOUT"), System.Data.DataTable)

            '    For inti = 0 To dt.Rows.Count - 1
            '        strData = dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockInDetailID"), 0)
            '        ArData.Add(strData)
            '        ArSql.Add("SP_01248_U_AdhocINQtyAgainstDel")
            '    Next
            'End If
            strReturn = dbac.fn_sp_Execute(ArSql, ArData)
            If Not String.IsNullOrEmpty(strReturn) Then
                If strReturn.Contains("already deleted") Then
                    Return strReturn
                End If
            End If

            If Not (strReturn <> "-1" And strReturn = "1") Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, strTraID, strTraNo(1), 3, strReturn)
            End If

            If strReturn <> "-1" And strReturn = "1" Then
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return ex.Message
        End Try
        'Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If

            Dim strretval1 As String = ""
            Dim strretval As String = ""
            Dim strretval2 As String = ""
            Dim strData As String
            Dim ArData As New ArrayList, arsqlDET As New ArrayList, ardataDET As New ArrayList
            Dim ArSql As New ArrayList
            Dim strsplit() As String = strparam.Split("^")
            Dim strgriddel As String = strsplit(1)
            strparam = strsplit(0)
            Guidid = strsplit(9)
            Threading.Thread.Sleep(3000)
            Dim strsparamplit() As String = strparam.Split("~")
            'Dim strtypesplit() As String = strsparamplit(9).Split("$")
            Dim strtypesplit As String = dbac.fn_StrRetVal(strparam, "AdhocStockOutType")

            'Dim strStockpointspoint() As String = strsparamplit(11).Split("$")
            Dim strStockpointspoint As String = dbac.fn_StrRetVal(strparam, "StockPoint")

            'Dim intVoucherID() As String = strsparamplit(0).Split("$")
            Dim intVoucherID As String = dbac.fn_StrRetVal(strparam, "AdhocStockOutID")


            Dim totalqty As Decimal = 0
            Dim totalamt As Decimal = 0
            Dim strparamdel As String
            Dim dbltotalqty As Double
            Dim dbltotalAmount As Double
            Dim strparamchk As String = ""
            Dim strerror As String = ""

            '//Selvakumar 25-Jun-2011
            Dim strTransport As String = dbac.fn_StrRetVal(strparam, "Transport")
            Dim strTransportRefNo As String = dbac.fn_StrRetVal(strparam, "TransportRefNo")
            Dim strAdDate As String = dbac.fn_StrRetVal(strparam, "Date")
            Dim strRemarks As String = dbac.fn_StrRetVal(strparam, "Remarks")
            Dim strReceivedFrom As String = dbac.fn_StrRetVal(strparam, "ReceivedFrom")
            Dim strSupplierID As String = dbac.fn_StrRetVal(strparam, "SupplierID")
            Dim strCustomerID As String = dbac.fn_StrRetVal(strparam, "CustomerID")
            Dim strPurpose As String = dbac.fn_StrRetVal(strparam, "Purpose")
            'Selvakumar 25-Jun-2011//

            Dim dtSnoSummary As DataTable = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid), DataTable)
            Dim drSno() As DataRow

            'Govind 03-Jan-2011
            If HttpContext.Current.Session("IsOnlineSales") = 1 And Val(intVoucherID) > 0 Then
                Dim strRtn As String = fnCheckStock_WithOLSOPendingQty(dbac.fn_LocalDt(HttpContext.Current.Session("offset")), Val(intVoucherID))
                If strRtn <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, strRtn)
                    Return strRtn
                End If
            End If


            Dim ChkResult As String = CheckQtyBeforeInsertUpdate(strStockpointspoint, intVoucherID)

            If ChkResult <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, ChkResult)
                Return ChkResult
            End If

            If (Not HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid), System.Data.DataTable)
            End If

            If strsplit(2) = 1 Then
                strData = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(3), 1)
                strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
                strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 0)
                ArData.Add(strData)
                ArSql.Add("SP_02506_IU_AdhocOutFormJJ")
            Else
                If strsplit(3) <> 0 Or strsplit(3) <> "" Then
                    strData = dbac.fn_concat("FormJJID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(3), 1)
                    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 0)
                    ArData.Add(strData)
                    ArSql.Add("SP_02508_D_AdhocOutFormJJ")
                End If
            End If
            If strsplit(4) = 1 Then
                strData = dbac.fn_concat("FormJJ57F3", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(5), 1)
                strData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
                strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 0)
                ArData.Add(strData)
                ArSql.Add("SP_02507_IU_AdhocOutForm57F3")
            Else
                If strsplit(5) <> 0 Or strsplit(5) <> "" Then
                    strData = dbac.fn_concat("FormJJ57F3", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(5), 1)
                    strData &= dbac.fn_concat("AdhocStockOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 0)
                    ArData.Add(strData)
                    ArSql.Add("SP_02508_D_AdhocOutForm57F3")
                End If
            End If

            strretval2 = dbac.fn_sp_Execute(ArSql, ArData)
          


            'If (Not HttpContext.Current.Session("SessAdhocStockOUTID") Is Nothing) Then
            '    strparamdel = CType(HttpContext.Current.Session("SessAdhocStockOUTID"), String)
            '    If strparamdel.Trim <> "" Then
            '        Dim strsplitdel() As String = strparamdel.Split(",")
            '        For inti = 0 To UBound(strsplitdel)
            '            strparamdel = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitdel(inti), 0)
            '            ArData.Add(strparamdel)
            '            ArSql.Add("SP_01253_D_AdhocStkOutDet")
            '        Next
            '    End If
            'End If


            If (Not HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid), System.Data.DataTable)
                Dim Dv() As Data.DataRow
                If strtypesplit = 1 Then

                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    'Dim strGenINWID() As String = strsparamplit(10).Split("$")
                    Dim strGenINWID As String = dbac.fn_StrRetVal(strparam, "AdhocStockInID")

                    Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)


                    For inti = 0 To Dv.Length - 1
                        strparamchk = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockOutDetailID"), 1)
                        strparamchk &= dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockInDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01249_S_ADHOCINALLQTY")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If

                    For inti = 0 To Dv.Length - 1
                        If Dv(inti)("Qty") > ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") Then
                            strerror &= "Item " & Dv(inti)("Item") & "  <= Ad-hoc Stock INW Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") & Chr(13)
                        End If
                    Next

                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, strerror)
                        Return strerror
                    End If
                End If
                If strtypesplit = 2 Then
                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

                    For inti = 0 To Dv.Length - 1
                        strparamchk = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockOutDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01254_S_AdhocStkINEditableQty")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If

                    For inti = 0 To Dv.Length - 1
                        If Dv(inti)("AdhocStockOutDetailID") <> 0 Then
                            If ds.Tables("QtyChk" & CStr(inti)).Rows.Count > 0 Then
                                If Dv(inti)("Qty") < ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") Then
                                    strerror &= "Item " & Dv(inti)("Item") & "  >= Ad-hoc Stock DC Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") & Chr(13)
                                End If
                            End If
                        End If
                    Next
                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, strerror)
                        Return strerror
                    End If
                End If

                strerror = ""
                For inti = 0 To dt.Rows.Count - 1
                    If dt.Rows(inti)("Rate") <= 0 Then
                        strerror &= "Item " & dt.Rows(inti)("Item") & " Rate Should be > 0 " & Chr(13)
                    End If
                Next
                If strerror <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, strerror)
                    Return strerror
                End If

                For inti = 0 To dt.Rows.Count - 1
                    dbltotalqty = dbltotalqty + CType(dt.Rows(inti)("Qty"), Double)
                    dbltotalAmount = dbltotalAmount + (CType(dt.Rows(inti)("Qty"), Double) * CType(dt.Rows(inti)("Rate"), Double))
                Next
                'strparam &= dbac.fn_concat("TotalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dbltotalqty, 1)
                'strparam &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotalAmount, 1)
                'strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                'strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                'ArData.Add(strparam)
                'ArSql.Add("SP_01244_U_ADHOCSTOCKOUT")


                Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

                For inti = 0 To Dv.Length - 1
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockpointspoint, 1) 'ConfigurationManager.AppSettings("StockPointID"), 1)
                    strData &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1) 'dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                    strData &= dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strData &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                    strData &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemId"), 1)
                    strData &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)
                    'strData &= strsparamplit(0) & "~" 'dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 0)
                    arCdata.Add(strData)
                    arCsql.Add("sp_00841_S_Stock")
                    arCTName.Add("stock" & CStr(inti))
                Next
                ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                arCdata.Clear()
                arCsql.Clear()
                arCTName.Clear()

                For inti = 0 To Dv.Length - 1
                    strData = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 1)
                    strData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockpointspoint, 1) 'ConfigurationManager.AppSettings("StockPointID"), 1)
                    strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemId"), 1)
                    strData &= dbac.fn_concat("SalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    If ds.Tables("stock" & CStr(inti)).Rows.Count > 0 Then
                        strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ds.Tables("stock" & CStr(inti)).Rows(0)("STOCK"), 0)
                    Else
                        strData &= dbac.fn_concat("StockQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, 0, 0)
                    End If

                    arCdata.Add(strData)
                    arCsql.Add("RP_10262_S_CostPriceValue")
                    arCTName.Add("CostRate" & CStr(inti))
                Next
                ds = dbac.fn_sp_DataSetTblNm(arCsql, arCdata, arCTName)

                dbac.OpenDatabase()
                dbac.BeginDBTransaction()
                ArData.Clear()
                ArSql.Clear()
                strparam &= dbac.fn_concat("TotalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dbltotalqty, 1)
                strparam &= dbac.fn_concat("TotalAmount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dbltotalAmount, 1)
                strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                ArData.Add(strparam)
                ArSql.Add("SP_01244_U_ADHOCSTOCKOUT")

                Dim strDelID() As String
                Dim strDelParam As String
                Dim strDeleteRow() As Data.DataRow
                Dim dtDel As DataTable
                Dim strparamdel1 As String
                If (Not HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid) Is Nothing) Then
                    dtDel = CType(HttpContext.Current.Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid), DataTable)
                    If dtDel.Rows.Count > 0 Then
                        strDeleteRow = dtDel.Select("ICURRENT_AMD='D'")
                        For inti = 0 To strDeleteRow.Length - 1
                            Dim strHserialID As String = strDeleteRow(inti)("HSerialID")
                            strparamdel1 = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strHserialID, 1)
                            strparamdel1 &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txAdhocStockOuts_SerialNos", 0)
                            '  strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel1)
                            ArData.Add(strparamdel1)
                            ArSql.Add("Usp_00003_D_SerialHistory")
                        Next
                    End If
                End If

                If (Not HttpContext.Current.Session("SessAdhocStkOutSerialNoID" & "_" & Guidid) Is Nothing) Then
                    strDelParam = HttpContext.Current.Session("SessAdhocStkOutSerialNoID" & "_" & Guidid)
                    strDelID = strDelParam.Split(",")
                    Dim strPrevDelid As String = ""
                    For inti = 0 To strDelID.Length - 1
                        If strPrevDelid <> strDelID(inti) Then
                            strparamdel = dbac.fn_concat("HSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelID(inti), 1)
                            strparamdel &= dbac.fn_concat("TblName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "txAdhocStockOuts_SerialNos", 0)
                            '    strResult = dbac.fn_sp_ExecuteScalar("Usp_00003_D_SerialHistory", strparamdel)
                            ArData.Add(strparamdel)
                            ArSql.Add("Usp_00003_D_SerialHistory")
                            strPrevDelid = strDelID(inti)
                        End If
                    Next
                End If

                If (Not HttpContext.Current.Session("SessAdhocStockOUTID" & "_" & Guidid) Is Nothing) Then
                    Dim strSODdel As String
                    Dim strDelsplit() As String
                    strSODdel = CType(HttpContext.Current.Session("SessAdhocStockOUTID" & "_" & Guidid), String)
                    If strSODdel.Trim <> "" Then
                        strDelsplit = strSODdel.Split(",")
                        For inti = 0 To UBound(strDelsplit)
                            strSODdel = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strDelsplit(inti), 0)
                            ArData.Add(strSODdel)
                            ArSql.Add("SP_01253_D_AdhocStkOutDet")
                            'dbac.fn_sp_ExecuteScalar("SP_01253_D_AdhocStkOutDet", strSODdel)
                        Next
                    End If
                End If

                'If (Not HttpContext.Current.Session("SessAdhocStockOUTID") Is Nothing) Then
                '    strparamdel = CType(HttpContext.Current.Session("SessAdhocStockOUTID"), String)
                '    If strparamdel.Trim <> "" Then
                '        Dim strsplitdel() As String = strparamdel.Split(",")
                '        For inti = 0 To UBound(strsplitdel)
                '            strparamdel = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitdel(inti), 0)
                '            ArData.Add(strparamdel)
                '            ArSql.Add("SP_01253_D_AdhocStkOutDet")
                '        Next
                '    End If
                'End If

               
                If (Not HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid) Is Nothing) Then
                    Dim j As Integer

                    dt = CType(HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid), System.Data.DataTable)
                    'For j = 0 To dt.Rows.Count - 1
                    '    totalqty += dt.Rows(j)("Qty")
                    'Next
                    For inti = 0 To dt.Rows.Count - 1
                        dbltotalqty = dbltotalqty + CType(dt.Rows(inti)("Qty"), Double)
                        dbltotalAmount = dbltotalAmount + (CType(dt.Rows(inti)("Qty"), Double) * CType(dt.Rows(inti)("Rate"), Double))
                    Next
                

                    ' strretval1 = dbac.fn_sp_ExecuteScalar("SP_01244_U_ADHOCSTOCKOUT", strparam)

                    'Dim arDrItemDet() As Data.DataRow
                    'arDrItemDet = dbac.fn_UpdateDetail_Dt_NDX(dt)
                    For inti = 0 To Dv.Length - 1
                        strData = dbac.fn_concat("AdhocStockOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockOutDetailID"), 1)
                        strData &= strsparamplit(0) & "~"
                        strData &= dbac.fn_concat("AdhocStockInID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockInID"), 1)
                        strData &= dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("AdhocStockInDetailID"), 1)
                        strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(inti)("ItemID"), 1)
                        strData &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Rate"), 1)
                        strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                        strData &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(inti)("Amount"), 1)
                        If strtypesplit = 2 Then
                            strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Dv(inti)("DueDate"), 1)
                        Else
                            strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
                        End If
                        If ds.Tables("CostRate" & CStr(inti)).Rows.Count > 0 Then
                            strData &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, ds.Tables("CostRate" & CStr(inti)).Rows(0)("CostPrice"), 1)
                        Else
                            strData &= dbac.fn_concat("CostPrice", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, 0, 1)
                        End If
                        strData &= dbac.fn_concat("Packing", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Packing"), 1)
                        strData &= dbac.fn_concat("Description", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(inti)("Description"), 0)

                        ArData.Add(strData)
                        ArSql.Add("SP_01243_IU_AdhocSOUTDet")

                        '  strResult = dbac.fn_sp_ExecuteScalar("SP_01243_IU_AdhocSOUTDet", strData)


                        Dim lngAdhocStkOutDetailID As Long
                        lngAdhocStkOutDetailID = Val(strResult)
                        Dim dQty As Double
                        Dim intj As Integer
                        dQty = Dv(inti)("Qty")

                        If Not dtSnoSummary Is Nothing Then
                            drSno = dtSnoSummary.Select("ItemID = " & Dv(inti)("ItemId") & " AND ICURRENT_AMD <>'D' AND ICURRENT_AMD <>'X'")
                        End If

                        Dim strDetData As String = ""
                        If (drSno.Length > 0 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                            Dim dSerialQty As Double = 0
                            For intj = 0 To drSno.Length - 1
                                ' ''If arDrItemDet(inti)("RQItem_RQDetailId_id") = drSno(intj)("VoucherDetailID") And arDrItemDet(inti)("ItemId") = drSno(intj)("ItemID") Then
                                If Dv(inti)("ItemId") = drSno(intj)("ItemID") Then
                                    strDetData = dbac.fn_concat("VoucherSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, drSno(intj)("VoucherSerialID"), 1)
                                    strDetData &= dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, intVoucherID, 1)
                                    '  strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, lngAdhocStkOutDetailID, 1)
                                    strDetData &= dbac.fn_concat("VoucherLineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "Detautonumid", 1)
                                    strDetData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, drSno(intj)("ItemID"), 1)
                                    strDetData &= dbac.fn_concat("SerialNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drSno(intj)("SerialNo"), 1)
                                    strDetData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("Quantity"), 1)
                                    strDetData &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 1)
                                    strDetData &= dbac.fn_concat("EHSerialID", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, drSno(intj)("EHSerialID"), 1)
                                    strDetData &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                                    strDetData &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strStockpointspoint, 0)
                                    dSerialQty = dSerialQty + drSno(intj)("Quantity")
                                    '   strResult = dbac.fn_sp_ExecuteScalar("USP_20202_IU_AdhocStockOutSno", strDetData)
                                    ardataDET.Add(strDetData)
                                    arsqlDET.Add("USP_20202_IU_AdhocStockOutSno")
                                End If
                            Next

                            If (dQty <> dSerialQty And Val(Dv(inti)("SerialNoType")) <> 3 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                                strretval = "Serial No Qty does not match for " & CStr(Dv(inti)("PartNumber")) & "."
                                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, strretval)
                                dbac.RollbackDBTransaction()
                                Return strretval
                            End If
                        End If
                        If (drSno.Length = 0 And Val(Dv(inti)("SerialNoType")) <> 0) Then
                            strretval = "Enter Serial Number for Part Number " & CStr(Dv(inti)("PartNumber")) & "."
                            lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, strretval)
                            dbac.RollbackDBTransaction()
                            Return strretval
                        End If
                    Next
                End If
            End If

            ' ''If strtypesplit = 1 Then
            ' ''    For inti = 0 To dt.Rows.Count - 1
            ' ''        strData = dbac.fn_concat("AdhocStockInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("AdhocStockInDetailID"), 0)
            ' ''        ArData.Add(strData)
            ' ''        ArSql.Add("SP_01248_U_AdhocINQtyAgainstDel")
            ' ''    Next
            ' ''End If
            If dbltotalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, intVoucherID, strsplit(2), 2, strretval)
                dbac.RollbackDBTransaction()
                Return strretval
            End If

            'If Val(strretval1) > 0 Then
            '    dbac.CommitDBTransaction()
            '    Dim strTraID As String = dbac.fn_StrRetVal(strparam, "StockOutSPID")
            '    dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.STOCKOUTSP, strTraID, strTraNo(1), 2)
            '    sb_SessClear()
            'Else
            '    dbac.RollbackDBTransaction()
            'End If
            'Return strretval1
            strretval = dbac.fn_InsMasDet_RetAutos11MDD_Session(ArSql, arsqlDET, ArData, ardataDET, "AdhocStockOut", dtSnoSummary)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If
            Dim strTraIDNOSplit() As String = strretval.Split(":")
            strretval1 = strTraIDNOSplit(0)
            If Val(strretval1) > 0 Then
                dbac.CommitDBTransaction()
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "AdhocStockOutID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, strTraID, strsplit(2), 2)
                sb_SessClear()
                'Dim strMsg As String
                'dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, strTraID, strsplit(2), 2) 'strsplit(2) is VoucherNo
                'If strTransport <> "" And strTransportRefNo <> "" Then
                '    If strReceivedFrom = 1 Or strReceivedFrom = 2 Then
                '        strMsg = MailingDetails(strTransport, strTransportRefNo, strsplit(7), strAdDate, strRemarks, strSupplierID, strCustomerID, strsplit(8), strPurpose)
                '        strretval = strretval & ":" & strMsg
                '    End If
                'End If
                'sb_SessClear()
            Else
                dbac.RollbackDBTransaction()
            End If

            Return strretval1

        Catch ex As Exception
            dbac.RollbackDBTransaction()
            If ex.Message.Contains("Already Exists") Then
                Return ex.Message
            End If
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        HttpContext.Current.Session("SessAdhocStockOUTID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SessAdhocStkOutSerialNoID" & "_" & Guidid) = Nothing
        If Not (Session("SessAdhocStockOUT" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStockOUT" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStockOUT" & "_" & Guidid) = dt
        End If

        If Not (Session("SessAdhocStkOutSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStkOutSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStkOutSerialNo" & "_" & Guidid) = dt
        End If

        If Not (Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid) = dt
        End If
        Return ""
    End Function
    Sub sb_SessClear()
        HttpContext.Current.Session("SessAdhocStockOUTID" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("AdhocStockOUTflag" & "_" & Guidid) = Nothing
        HttpContext.Current.Session("SessAdhocStkOutSerialNoID" & "_" & Guidid) = Nothing
        If Not (Session("SessAdhocStockOUT" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStockOUT" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStockOUT" & "_" & Guidid) = dt
        End If

        If Not (Session("SessAdhocStkOutSerialNo" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStkOutSerialNo" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStkOutSerialNo" & "_" & Guidid) = dt
        End If

        If Not (Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessAdhocStkOutSerialNoSummary" & "_" & Guidid) = dt
        End If
    End Sub
    '<WebMethod(EnableSession:=True)> _
    'Public Function GetPartNumberList(ByVal searchtest As String) As String
    '    Try
    '        Dim ds As Data.DataSet
    '        Dim astrData As New ArrayList
    '        Dim astrSql As New ArrayList
    '        Dim astrtblnm As New ArrayList
    '        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
    '        astrSql.Add("SP_ItemSearch")
    '        astrtblnm.Add("AG")
    '        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
    '        Dim cv As New ConvertDtToStr, ret As String
    '        ret = cv.ConvertDtToStr(ds.Tables("ag"), "PartNumber", "itemid")
    '        Return ret
    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try
    'End Function
    <WebMethod(EnableSession:=True)> _
   Public Function GetPartNumberList(ByVal searchtest As String, ByVal type As Integer, ByVal dcno As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String = ""
            strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, type, 1)
            strparam &= dbac.fn_concat("DcNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dcno, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_AdhocstkOutItemSearch")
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
            Dim intSerialNoType As Integer
            Dim strSerialName As String = ""

            strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)

            ds = dbac.fn_sp_DataSet("sp_01241_S_ItemsDet", strparam)

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    strItem = ds.Tables(0).Rows(0)("itemname")
                    intItemID = ds.Tables(0).Rows(0)("itemid")

                    Dim stritemsplit() As String = ds.Tables(0).Rows(0)("Rate").ToString.Split("$")
                    If stritemsplit.Length > 1 Then
                        dblItemRate = stritemsplit(0)
                    Else
                        dblItemRate = ds.Tables(0).Rows(0)("Rate")
                    End If

                    strUOMName = ds.Tables(0).Rows(0)("uomname")
                    intUOMID = ds.Tables(0).Rows(0)("uomid")
                    intUOMScale = ds.Tables(0).Rows(0)("UOMScale")
                    intSerialNoType = ds.Tables(0).Rows(0)("SerialNoType")
                    strSerialName = ds.Tables(0).Rows(0)("SerialNoName")
                End If
            End If

            retstring = strItem & "^" & intItemID & "^" & dblItemRate & "^" & strUOMName & "^" & intUOMID & "^" & intUOMScale & "^" & intSerialNoType & "^" & strSerialName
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
            Dim struom As String = ""
            Dim intSerialNoType As Integer

            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_00854_S_ItemsDet", strparam, "stockitemdet")
            Dim intItemid As Integer = 0

            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim dblRate As Double = 0
            Dim strSerialNoName As String = ""

            If Not ds Is Nothing Then

                If (ds.Tables("stockitemdet").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("stockitemdet").Rows(0)("itemname"))
                    intItemid = RepNull(ds.Tables("stockitemdet").Rows(0)("itemid"))
                    intqty = "0"
                    dblRate = ds.Tables("stockitemdet").Rows(0)("SaleRate")
                    struom = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMName"))
                    intuomid = RepNull(ds.Tables("stockitemdet").Rows(0)("UOMId"))
                    dblUOMScale = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                    intSerialNoType = RepNull(ds.Tables("stockitemdet").Rows(0)("SerialNoType"))
                    strSerialNoName = ds.Tables(0).Rows(0)("SerialNoName")
                    '  dblAmount = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & dblRate & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intSerialNoType & "^" & strSerialNoName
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
    Public Function GetSupCusExeData(ByVal searchtest As String, ByVal searchdelivery As Int16) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strData As String = ""
            Dim ret As String = ""
            If searchdelivery = 1 Then
                astrData.Add(dbac.fn_concat("SupplierName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
                astrSql.Add("SP_01131_s_SuppSearch")
                astrtblnm.Add("Supplier")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr
                ret = cv.ConvertDtToStr(ds.Tables("Supplier"), "Name", "SupplierID")
            ElseIf searchdelivery = 2 Then
                strData = dbac.fn_concat("CustomerName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
                astrData.Add(strData)
                astrSql.Add("SP_01132_s_CustSearch")
                astrtblnm.Add("Customer")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr
                ret = cv.ConvertDtToStr(ds.Tables("Customer"), "Name", "CustomerID")
            ElseIf searchdelivery = 3 Then
                strData = dbac.fn_concat("ExecutiveName ", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
                strData &= dbac.fn_concat("BranchID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
                astrData.Add(strData)
                astrSql.Add("SP_01133_s_ExecSearch")
                astrtblnm.Add("Executive")
                ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
                Dim cv As New ConvertDtToStr
                ret = cv.ConvertDtToStr(ds.Tables("Executive"), "Name", "ExecutiveID")
            End If

            Return ret

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

    'GOVIND
    <WebMethod(EnableSession:=True)> _
    Public Function fnCheckStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String) As String
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim drRow() As DataRow
        Dim dsStock As DataSet

        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList

        dt = CType(HttpContext.Current.Session("SessAdhocStockOUT" & "_" & Guidid), DataTable)
        drRow = dbac.fn_UpdateDetail_Dt_DX(dt)
        If drRow.Length > 0 Then
            For intI As Integer = 0 To drRow.Length - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, drRow(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("skipROL", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'skipROL = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)

            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To drRow.Length - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If Val(drRow(intLoop)("Qty")) > dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock") Then
                            strErrMsg &= "PartNumber - " & drRow(intLoop)("PartNumber") & " already referred in Online Sales, So Check your current branch stock " & Chr(13)
                        End If
                    Else
                        strErrMsg &= "No Stock Available \n"
                    End If
                Next
            End If
        End If
        Return strErrMsg
    End Function

    '<WebMethod(EnableSession:=True)> _
    ' Public Function GetItemList(ByVal searchtest As String) As String
    '    Try
    '        Dim ds As Data.DataSet
    '        Dim astrData As New ArrayList
    '        Dim astrSql As New ArrayList
    '        Dim astrtblnm As New ArrayList
    '        astrData.Add(dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
    '        astrSql.Add("SP_10304_s_ItemName_PartNumber")
    '        astrtblnm.Add("AG")
    '        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
    '        Dim cv As New ConvertDtToStr, ret As String
    '        ret = cv.ConvertDtToStr(ds.Tables("ag"), "ItemName", "ItemID")
    '        Return ret
    '    Catch ex As Exception
    '        Return ex.Message
    '    End Try
    'End Function
    <WebMethod(EnableSession:=True)> _
   Public Function GetItemList(ByVal searchtest As String, ByVal type As Integer, ByVal dcno As Integer) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            Dim strparam As String = ""
            strparam = dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 1)
            strparam &= dbac.fn_concat("type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, type, 1)
            strparam &= dbac.fn_concat("DcNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dcno, 0)
            astrData.Add(strparam)
            astrSql.Add("SP_S_AdhocInDCItemName_PartNumber")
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
            strData &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.ADHOCSTOCKOUT, 0)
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
    Public Function GetCommanRate(ByVal strparam As String) As String
        Try
            Dim strData As String = ""
            Dim retstring As String = ""
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("sp_02201_s_CommanSaleRate", strparam, "CommanSalRate")
            retstring = ds.Tables("CommanSalRate").Rows(0)("SALERATE")
            Return retstring
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
  Public Function GetSerialNoDatawithRights(ByVal searchtest As String, ByVal intSerialNoItemID As Integer, ByVal intSerialNoItemType As Integer, ByVal intStockPointID As Integer, ByVal blnShowAllitemRights As Boolean) As String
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
        strParam &= dbac.fn_concat("ShowAllitemRights", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intShowAllitemRights, 0)
        astrData.Add(strParam)
        astrSql.Add("USP_00097_S_AdSOSerialNoList")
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
   Public Function fn_GetDCItemData(ByVal strparam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strItem As String = ""
            Dim struom As String = ""
            Dim intSerialNoType As Integer

            'strparam = dbac.fn_concat("DcNo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dcNo, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01270_S_AdhocstkInItemdet", strparam, "dcitemdet")
            Dim intItemid As Integer = 0
            Dim Duedate As Date
            Dim intuomid As Integer
            Dim dblUOMScale As Double
            Dim intqty As Integer
            Dim dblRate As Double = 0
            Dim strSerialNoName As String = ""
            Dim AdhocStockInID As Integer
            Dim AdhocStockInDetailID As Integer
            Dim AdhocStockOutDetailID As Integer
            Dim intpacking As Integer



            If Not ds Is Nothing Then

                If (ds.Tables("dcitemdet").Rows.Count > 0) Then
                    strItem = RepNull(ds.Tables("dcitemdet").Rows(0)("Item"))
                    intItemid = RepNull(ds.Tables("dcitemdet").Rows(0)("ItemID"))
                    intqty = ds.Tables("dcitemdet").Rows(0)("Qty")
                    dblRate = ds.Tables("dcitemdet").Rows(0)("Rate")
                    struom = RepNull(ds.Tables("dcitemdet").Rows(0)("UOM"))
                    intuomid = RepNull(ds.Tables("dcitemdet").Rows(0)("UOMId"))
                    dblUOMScale = RepNull(ds.Tables("dcitemdet").Rows(0)("UOMScale"))
                    intSerialNoType = RepNull(ds.Tables("dcitemdet").Rows(0)("SerialNoType"))
                    strSerialNoName = ds.Tables("dcitemdet").Rows(0)("SerialNoName")
                    AdhocStockInID = ds.Tables("dcitemdet").Rows(0)("AdhocStockInID")
                    AdhocStockInDetailID = ds.Tables("dcitemdet").Rows(0)("AdhocStockInDetailID")
                    Duedate = ds.Tables("dcitemdet").Rows(0)("DueDate")
                    AdhocStockOutDetailID = ds.Tables("dcitemdet").Rows(0)("AdhocStockOutDetailID")
                    intpacking = ds.Tables("dcitemdet").Rows(0)("Packing")
                    '  dblAmount = RepNull(ds.Tables("stockitemdet").Rows(0)("uomscale"))
                End If
            End If
            retstring = strItem & "^" & intItemid & "^" & intqty & "^" & dblRate & "^" & struom & "^" & intuomid & "^" & dblUOMScale & "^" & intSerialNoType & "^" & strSerialNoName & "^" & AdhocStockInID & "^" & AdhocStockInDetailID & "^" & Duedate & "^" & AdhocStockOutDetailID & "^" & intpacking
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
Public Function GetContactdtl(ByVal strparam As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        Dim strparamsplit() As String = strparam.Split("~")
        Dim paramDelivery() As String = strparamsplit(0).Split("$")
        Dim paramContactid() As String = strparamsplit(1).Split("$")
        Dim ret As String = ""
        Dim strEmail As String = ""
        Dim strPhone As String = ""
        Dim strcount As String = ""


        strparam = dbac.fn_concat("DeliveryTo", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, paramDelivery(2), 1)
        strparam &= dbac.fn_concat("MemberID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, paramContactid(2), 0)

        astrData.Add(strparam)
        astrSql.Add("SP_01235_S_ContactDetails")
        astrtblnm.Add("ContactDetails")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)


        If Not ds Is Nothing Then


            If ds.Tables("ContactDetails").Rows.Count > 0 Then

                strEmail = IIf(IsDBNull(ds.Tables("ContactDetails").Rows(0)("eMail")), "", ds.Tables("ContactDetails").Rows(0)("eMail"))
                strPhone = IIf(IsDBNull(ds.Tables("ContactDetails").Rows(0)("Phone")), "", ds.Tables("ContactDetails").Rows(0)("Phone"))
                '  strcount = ds.Tables("ContactDetails").Rows.Count

            End If


        End If

        Dim cv As New ConvertDtToStr
        ' ret = cv.ConvertDtToStr(ds.Tables("ContactDetails"), "Name", "ContactID")
        ret = strEmail & "$" & strPhone

        Return ret
    End Function
    <WebMethod(enableSession:=True)> _
    Public Function GetCustSupAddress(ByVal strParam As String) As String
        Dim strAdd1 As String = ""
        Dim strAdd2 As String = ""
        Dim strCity As String = ""
        Dim strPincode As String = ""
        Dim intStateID As Integer
        Dim intGSTApplicable As Integer
        Dim StrState As String = ""
        Dim StrGst As String = ""

        Dim ds2 As New DataSet
        ds2 = dbac.fn_sp_DataSetTblNm("SP_20375_S_CustSupExcAddress", strParam, "CustAddress")
        If Not ds2 Is Nothing Then
            If ds2.Tables("CustAddress").Rows.Count > 0 Then
                strAdd1 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address1"))
                strAdd2 = RepNull(ds2.Tables("CustAddress").Rows(0)("Address2"))
                strCity = RepNull(ds2.Tables("CustAddress").Rows(0)("City"))
                strPincode = RepNull(ds2.Tables("CustAddress").Rows(0)("Pincode"))
                intStateID = RepNull(ds2.Tables("CustAddress").Rows(0)("StateID"))
                intGSTApplicable = RepNull(ds2.Tables("CustAddress").Rows(0)("GSTApplicable"))
                StrState = RepNull(ds2.Tables("CustAddress").Rows(0)("StateName"))
                StrGst = RepNull(ds2.Tables("CustAddress").Rows(0)("GST"))
            End If
        End If
        Return strAdd1 & "^" & strAdd2 & "^" & strCity & "^" & strPincode & "^" & intStateID & "^" & intGSTApplicable & "^" & StrState & "^" & StrGst
    End Function
End Class
