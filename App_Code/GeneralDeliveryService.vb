Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
    Public Class GeneralDeliveryService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    'Dim dbac As New DBAccess.DBAccess()
    Dim dbac As New ClsDBAccess.ClsDBAccess
    Dim CurrentDate = Format(Now, "dd-MMM-yyyy")
    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim inti As Integer
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim dt As New System.Data.DataTable
            Dim strretval As String = ""
            Dim strData As String
            Dim ArData As New ArrayList
            Dim ArSql As New ArrayList
            Dim qtysplit() As String = strparam.Split("^")
            strparam = qtysplit(0)
            Guidid = qtysplit(1)

            Dim strsparamplit() As String = strparam.Split("~")
            ' dbac.fn_StrRetVal(strparam, "AdhocStockInType")
            Dim strtypesplit As String = dbac.fn_StrRetVal(strparam, "GeneralOutType")
            'strsparamplit(10).Split("$")
            Dim inttotalqty As Double
            Dim strparamchk As String = ""
            Dim strerror As String = ""



            If (Not HttpContext.Current.Session("SessGDelivery" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessGDelivery" & "_" & Guidid), System.Data.DataTable)

                If strtypesplit = 1 Then
                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    Dim strGenINWID As String = dbac.fn_StrRetVal(strparam, "GeneralInID")
                    'strsparamplit(11).Split("$")

                    For inti = 0 To dt.Rows.Count - 1
                        strparamchk = dbac.fn_concat("GeneralOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        strparamchk &= dbac.fn_concat("GeneralInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("GeneralInDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01145_S_GENINALLQTY")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If

                    For inti = 0 To dt.Rows.Count - 1
                        If dt.Rows(inti)("Qty") > ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") Then
                            strerror &= "Item " & dt.Rows(inti)("Item") & "  <= GenINW Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") & Chr(13)
                        End If
                    Next
                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GDELIVERY, "", "", 1, strerror)
                        Return strerror
                    End If
                End If

                For inti = 0 To dt.Rows.Count - 1
                    inttotalqty = inttotalqty + CType(dt.Rows(inti)("Qty"), Double)
                Next
                strparam &= dbac.fn_concat("TotalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, inttotalqty, 1)
                strparam &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                strparam = dbac.fn_StrReplace(strparam, "BranchID", HttpContext.Current.Session("BranchID"))
                ArData.Add(strparam)
                ArSql.Add("SP_01134_I_GENERALOUT")

                Dim Dv As New Data.DataView
                For inti = 0 To dt.Rows.Count - 1
                    strData = dbac.fn_concat("GeneralOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                    strData &= dbac.fn_concat("GeneralOutID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, "autonumid", 1)
                    strData &= dbac.fn_concat("GeneralInID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("GeneralInID"), 1)
                    strData &= dbac.fn_concat("GeneralInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("GeneralInDetailID"), 1)
                    strData &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("Item"), 1)
                    strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dt.Rows(inti)("Qty"), 1)
                    strData &= dbac.fn_concat("UOM", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("UOM"), 1)
                    If strtypesplit = 2 Then
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dt.Rows(inti)("DueDate"), 0)
                    Else
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 0)
                    End If
                    ArData.Add(strData)
                    ArSql.Add("SP_01135_IU_GENERALOUTDet")
                Next
            End If

            ' ''If strtypesplit = 1 Then
            ' ''    For inti = 0 To dt.Rows.Count - 1
            ' ''        strData = dbac.fn_concat("GeneralInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("GeneralInDetailID"), 0)
            ' ''        ArData.Add(strData)
            ' ''        ArSql.Add("SP_01143_U_GINQtyAgainstDel")
            ' ''        'ArSql.Add("SP_01143_U_GINQtyret")
            ' ''    Next
            ' ''End If

            If inttotalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GDELIVERY, "", "", 1, strretval)
                Return strretval
            End If

            strretval = dbac.fn_InsMasDet_RetAutos(ArSql, ArData)
            If strretval.IndexOf(":") >= 1 Then
                Dim strTraIDNOSplit() As String = strretval.Split(":")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GDELIVERY, strTraIDNOSplit(0), strTraIDNOSplit(1), 1)
                sb_SessClear()
            End If

            Return strretval
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete

        Dim strReturn As String
        Dim strTraNo() As String = strparam.Split("^")
        strparam = strTraNo(0)
        Guidid = strTraNo(2)
        Dim dt As New DataTable
        Dim strData As String = ""
        Dim ArData As New ArrayList
        Dim ArSql As New ArrayList
        Try
            ArData.Add(strparam)
            ArSql.Add("SP_01140_D_GENERALOUT")

            ' ''If (Not HttpContext.Current.Session("SessGDelivery") Is Nothing) Then
            ' ''    dt = CType(HttpContext.Current.Session("SessGDelivery"), System.Data.DataTable)

            ' ''    For inti = 0 To dt.Rows.Count - 1
            ' ''        strData = dbac.fn_concat("GeneralInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("GeneralInDetailID"), 0)
            ' ''        ArData.Add(strData)
            ' ''        ArSql.Add("SP_01143_U_GINQtyAgainstDel")
            ' ''    Next
            ' ''End If
            strReturn = (dbac.fn_sp_Execute(ArSql, ArData))

            If strReturn = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "GeneralOutID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GDELIVERY, strTraID, strTraNo(1), 3)
            End If
            Return strReturn
        Catch ex As Exception
            Return "-1"
        End Try
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            If strparam = "" Then
                Return ""
            End If
            Dim dt As New System.Data.DataTable
            Dim strretval As String = ""
            Dim strData As String
            Dim ArData As New ArrayList
            Dim ArSql As New ArrayList
            Dim strsplit() As String = strparam.Split("^")
            Dim strgriddel As String = strsplit(1)

            strparam = strsplit(0)
            Guidid = strsplit(3)
            Dim strsparamplit() As String = strparam.Split("~")
            Dim strtypesplit As String = dbac.fn_StrRetVal(strparam, "GeneralOutType")
            Dim strVoucherID As String = dbac.fn_StrRetVal(strparam, "GeneralOutID")
            'strsparamplit(9).Split("$")
            Dim strparamdel As String
            Dim inttotalqty As Double
            Dim strparamchk As String = ""
            Dim strerror As String = ""


            If strgriddel.Trim <> "" Then
                Dim strsplitdel() As String = strgriddel.Split(",")
                For inti = 0 To UBound(strsplitdel)
                    strparamdel = dbac.fn_concat("GeneralOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitdel(inti), 0)
                    ArData.Add(strparamdel)
                    ArSql.Add("SP_01139_D_GENERALOUTDet")
                Next
            End If
            If (Not HttpContext.Current.Session("SessGDeliveryID" & "_" & Guidid) Is Nothing) Then
                strparamdel = CType(HttpContext.Current.Session("SessGDeliveryID" & "_" & Guidid), String)
                If strparamdel.Trim <> "" Then
                    Dim strsplitdel() As String = strparamdel.Split(",")
                    For inti = 0 To UBound(strsplitdel)
                        strparamdel = dbac.fn_concat("GeneralOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitdel(inti), 0)
                        ArData.Add(strparamdel)
                        ArSql.Add("SP_01139_D_GENERALOUTDet")
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("SessGDelivery" & "_" & Guidid) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessGDelivery" & "_" & Guidid), System.Data.DataTable)
                Dim Dv() As Data.DataRow
                If strtypesplit = 1 Then

                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    Dim strGenINWID As String = dbac.fn_StrRetVal(strparam, "GeneralInID")
                    'strsparamplit(10).Split("$")

                    Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

                    'strparamchk = dbac.fn_concat("GeneralInID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strGenINWID(2), 0)
                    'ds = dbac.fn_sp_DataSet("SP_01144_S_GENERALIN", strparamchk)

                    'For inti = 0 To dt.Rows.Count - 1
                    '    If dt.Rows(inti)("Qty") > ds.Tables(0).Rows(inti)("qty") Then
                    '        strerror = "Item " & dt.Rows(inti)("Item") & " Less then GenINW Qty" & ds.Tables(0).Rows(inti)("Qty") & Chr(13)
                    '    End If
                    'Next

                    For inti = 0 To Dv.Length - 1
                        strparamchk = dbac.fn_concat("GeneralOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("GeneralOutDetailID"), 1)
                        strparamchk &= dbac.fn_concat("GeneralInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("GeneralInDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01145_S_GENINALLQTY")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If

                    For inti = 0 To Dv.Length - 1
                        If Dv(inti)("Qty") > ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") Then
                            strerror &= "Item " & Dv(inti)("Item") & "  <= GenINW Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("EQty") & Chr(13)
                        End If
                    Next

                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GDELIVERY, strVoucherID, strsplit(2), 2, strerror)
                        Return strerror
                    End If
                End If
                If strtypesplit = 2 Then
                    Dim ArDataChk As New ArrayList
                    Dim ArSqlChk As New ArrayList
                    Dim ArTabNChk As New ArrayList
                    Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)

                    For inti = 0 To Dv.Length - 1
                        strparamchk = dbac.fn_concat("GeneralOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("GeneralOutDetailID"), 0)
                        ArDataChk.Add(strparamchk)
                        ArSqlChk.Add("SP_01145_S_GENOUTEDITABLEQTY")
                        ArTabNChk.Add("QtyChk" & CStr(inti))
                    Next

                    If (ArSqlChk.Count > 0) Then
                        ds = dbac.fn_sp_DataSetTblNm(ArSqlChk, ArDataChk, ArTabNChk)
                    End If

                    'For inti = 0 To Dv.Length - 1
                    '    If Dv(inti)("Qty") < ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") Then
                    '        strerror = "Item " & Dv(inti)("Item") & " Greater then GenDC Qty" & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") & Chr(13)
                    '    End If
                    'Next

                    For inti = 0 To Dv.Length - 1
                        If Dv(inti)("GeneralOutDetailID") <> 0 Then
                            If Dv(inti)("Qty") < ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") Then
                                strerror &= "Item " & Dv(inti)("Item") & "  >= GenDC Qty  " & ds.Tables("QtyChk" & CStr(inti)).Rows(0)("AllowQty") & Chr(13)
                            End If
                        End If
                    Next


                    If strerror <> "" Then
                        lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GDELIVERY, strVoucherID, strsplit(2), 2, strerror)
                        Return strerror
                    End If
                End If

                For inti = 0 To dt.Rows.Count - 1
                    inttotalqty = inttotalqty + CType(dt.Rows(inti)("Qty"), Double)
                Next
                strparam &= dbac.fn_concat("TotalQty", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, inttotalqty, 1)
                strparam &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                strparam &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                ArData.Add(strparam)
                ArSql.Add("SP_01138_U_GENERALOUT")


                Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)


                For inti = 0 To Dv.Length - 1
                    strData = dbac.fn_concat("GeneralOutDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("GeneralOutDetailID"), 1)
                    strData &= strsparamplit(0) & "~"
                    strData &= dbac.fn_concat("GeneralInID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("GeneralInID"), 1)
                    strData &= dbac.fn_concat("GeneralInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(inti)("GeneralInDetailID"), 1)
                    strData &= dbac.fn_concat("Item", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Dv(inti)("Item"), 1)
                    strData &= dbac.fn_concat("Quantity", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, Dv(inti)("Qty"), 1)
                    strData &= dbac.fn_concat("UOM", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("UOM"), 1)
                    If strtypesplit = 2 Then
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Dv(inti)("DueDate"), 0)
                    Else
                        strData &= dbac.fn_concat("DueDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 0)
                    End If
                    ArData.Add(strData)
                    ArSql.Add("SP_01135_IU_GENERALOUTDet")
                Next
            End If

            ' ''If strtypesplit = 1 Then
            ' ''    For inti = 0 To dt.Rows.Count - 1
            ' ''        strData = dbac.fn_concat("GeneralInDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dt.Rows(inti)("GeneralInDetailID"), 0)
            ' ''        ArData.Add(strData)
            ' ''        ArSql.Add("SP_01143_U_GINQtyAgainstDel")
            ' ''        'ArSql.Add("SP_01143_U_GINQtyret")
            ' ''    Next
            ' ''End If

            If inttotalqty <= 0 Then
                strretval = "Caution: It seems you have double clicked, here after kindly click once."
            End If
            If strretval <> "" Then
                lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.GDELIVERY, strVoucherID, strsplit(2), 2, strretval)
                Return strretval
            End If

            strretval = dbac.fn_sp_Execute(ArSql, ArData)
            If strretval.Contains("Already Exists") Then
                Return strretval
            End If
            If strretval = "1" Then
                Dim strTraID As String = dbac.fn_StrRetVal(strparam, "GeneralOutID")
                dbac.fn_Tranaction_Log(ModuleRights.ModuleEnumtype.GDELIVERY, strTraID, strsplit(2), 2) 'strsplit(2) is voucherNo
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
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function

    Sub sb_SessClear()
        'HttpContext.Current.Session("GenDeliveryflag") = Nothing
        HttpContext.Current.Session("SessGDeliveryID" & "_" & Guidid) = Nothing
        If Not (Session("SessGDelivery" & "_" & Guidid) Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessGDelivery" & "_" & Guidid), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessGDelivery" & "_" & Guidid) = dt
        End If
    End Sub
End Class
