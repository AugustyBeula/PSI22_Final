Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ExchangeRateService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim strerrmsg As String
    Dim ds As New DataSet
    Dim inti As Integer
    Dim dt As New System.Data.DataTable
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim dt As System.Data.DataTable
            Dim strData As String = ""
            Dim Ardata As New ArrayList
            Dim Arsql As New ArrayList
            Dim intIndex As Int16
            Dim strResult As String = ""
            If (Not HttpContext.Current.Session("SessExRate") Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessExRate"), DataTable)
                Dim dr() As DataRow
                dr = dbac.fn_UpdateDetail_Dt_NDX(dt)
                If dr.Length > 0 Then
                    For intIndex = 0 To dr.Length - 1
                        strData = dbac.fn_concat("ExchangeRateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intIndex)("ExchangeRateID"), 1)
                        strData &= dbac.fn_concat("CurrencyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intIndex)("Currency_ID"), 1)
                        strData &= strparam
                        strData &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dr(intIndex)("NExchangeRate"), 1)
                        If dr(intIndex)("ExchangeRateID") = 0 Then
                            strData &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                            strData &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        Else
                            strData &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                            strData &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        End If
                        Ardata.Add(strData)
                        Arsql.Add("SP_01283_IU_ExchangeRate")
                    Next
                End If
            End If
            'If (Not HttpContext.Current.Session("SessExRate") Is Nothing) Then
            '    dt = CType(HttpContext.Current.Session("SessExRate"), DataTable)
            '    If dt.Rows.Count > 0 Then
            '        For intIndex = 0 To dt.Rows.Count - 1
            '            strData = dbac.fn_concat("ExchangeRateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("ExchangeRateID"), 1)
            '            strData &= dbac.fn_concat("CurrencyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("Currency_ID"), 1)
            '            strData &= strparam
            '            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("Date"), 1)
            '            strData &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dt.Rows(intIndex)("NExchangeRate"), 1)
            '            strData &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            '            strData &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            '            Ardata.Add(strData)
            '            Arsql.Add("SP_01283_IU_ExchangeRate")
            '        Next
            '    End If
            'End If

            strResult = dbac.fn_sp_Execute(Arsql, Ardata)
            If strResult <> "-1" Then sb_SessClear()

            If strResult = "-1" Then
                Return strResult
            Else
                Return strResult
            End If

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return (dbac.fn_sp_Execute_Del("SP_01287_D_ExRateDate", strparam))
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim dt As System.Data.DataTable
            Dim strDelParamID As String = ""
            Dim strData As String = ""
            Dim Ardata As New ArrayList
            Dim Arsql As New ArrayList
            Dim intIndex As Int16
            Dim strResult As String = ""
            Dim strEXRateID() As String

            If (Not HttpContext.Current.Session("SessExRateID") Is Nothing) Then
                strDelParamID = CType(HttpContext.Current.Session("SessExRateID"), String)
                If strDelParamID.Trim <> "" Then
                    strEXRateID = strDelParamID.Split(",")
                    For inti = 0 To UBound(strEXRateID)
                        strDelParamID = dbac.fn_concat("CustomerItemRateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strEXRateID(inti), 0)
                        Ardata.Add(strDelParamID)
                        Arsql.Add("SP_01284_D_ExchangeRate")
                    Next
                End If
            End If


            If (Not HttpContext.Current.Session("SessExRate") Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessExRate"), DataTable)
                Dim dr() As DataRow
                dr = dbac.fn_UpdateDetail_Dt_NDX(dt)
                If dr.Length > 0 Then
                    For intIndex = 0 To dr.Length - 1
                        strData = dbac.fn_concat("ExchangeRateID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intIndex)("ExchangeRateID"), 1)
                        strData &= dbac.fn_concat("CurrencyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dr(intIndex)("Currency_ID"), 1)
                        strData &= strparam
                        'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("Date"), 1)
                        strData &= dbac.fn_concat("Rate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dr(intIndex)("NExchangeRate"), 1)
                        If dr(intIndex)("ExchangeRateID") = 0 Then
                            strData &= dbac.fn_concat("CreatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(Session("timeoffset")), 1)
                            strData &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        Else
                            strData &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
                            strData &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        End If
                        Ardata.Add(strData)
                        Arsql.Add("SP_01283_IU_ExchangeRate")
                    Next
                End If
            End If

            strResult = dbac.fn_sp_Execute(Arsql, Ardata)
            If strResult <> "-1" Then sb_SessClear()

            If strResult = "-1" Then
                Return strResult
            Else
                Return strResult
            End If

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function

    Sub sb_SessClear()
        HttpContext.Current.Session("ExchangeRateflag") = Nothing
        HttpContext.Current.Session("SessExRateID") = Nothing
        If Not (Session("SessExRate") Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("SessExRate"), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessExRate") = dt
        End If
    End Sub
    <WebMethod(EnableSession:=True)> _
  Public Function GetCurrencyList(ByVal searchtest As String) As String
        Try
            Dim ds As Data.DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            astrData.Add(dbac.fn_concat("CurrencyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
            astrSql.Add("SP_01281_S_CurrencySearch")
            astrtblnm.Add("Currency")
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            Dim cv As New ConvertDtToStr, ret As String
            ret = cv.ConvertDtToStr(ds.Tables("Currency"), "CurrencyName", "CurrencyID")
            Return ret
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function GetExchangeData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim strName As String = ""
            Dim intCurrencyID As Int16 = 0
            Dim dblCurrencyRate As Double = 0
            Dim strCurrencyDate As String = ""
            Dim intExchangeID As Int16 = 0
            Dim strSplitParam() As String = strParam.Split("~")
            Dim strParamDate() As String = strSplitParam(1).Split("$")

            ds = dbac.fn_sp_DataSetTblNm("SP_01282_S_GetExchangeData", strParam, "Exchange")

            If Not ds Is Nothing Then
                If (ds.Tables(0).Rows.Count > 0) Then

                    If Not IsDBNull(ds.Tables("Exchange").Rows(0)("Name")) Then
                        strName = ds.Tables("Exchange").Rows(0)("Name")
                    End If

                    If Not IsDBNull(ds.Tables("Exchange").Rows(0)("CurrencyID")) Then
                        intCurrencyID = ds.Tables("Exchange").Rows(0)("CurrencyID")
                    End If

                    If Not IsDBNull(ds.Tables("Exchange").Rows(0)("LExchangeDate")) Then
                        If ds.Tables("Exchange").Rows(0)("LExchangeDate") <> "" Then
                            strCurrencyDate = ds.Tables("Exchange").Rows(0)("LExchangeDate")
                        Else
                            strCurrencyDate = ""
                        End If
                    End If

                    If Not IsDBNull(ds.Tables("Exchange").Rows(0)("LExchangeRate")) Then
                        If ds.Tables("Exchange").Rows(0)("LExchangeRate") > 0 Then
                            dblCurrencyRate = ds.Tables("Exchange").Rows(0)("LExchangeRate")
                        Else
                            dblCurrencyRate = 0
                        End If
                    End If
                    If Not IsDBNull(ds.Tables("Exchange").Rows(0)("LExchangeDate")) Then
                        If ds.Tables("Exchange").Rows(0)("LExchangeDate") = strParamDate(2) Then
                            intExchangeID = ds.Tables("Exchange").Rows(0)("ExchangeRateID")
                        Else
                            intExchangeID = 0
                        End If
                    End If
                    End If
                End If

                retstring = strName & "^" & intCurrencyID & "^" & dblCurrencyRate & "^" & strCurrencyDate & "^" & intExchangeID
                Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function

End Class
