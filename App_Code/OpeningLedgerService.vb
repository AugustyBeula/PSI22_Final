Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class OpeningLedgerService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess
    Dim STRDATA As String
    Dim ardata As New ArrayList
    Dim arsql As New ArrayList
    Dim Guidid As String = ""

    <WebMethod(EnableSession:=True)> _
   Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd

        Dim dt As New DataTable
        Dim strparamdata
        Dim strDate As String
        strDate = "1-Apr-" & HttpContext.Current.Session("FinYear")
        Dim qtysplit() As String = strparam.Split("^")
        strparam = qtysplit(0)
        Guidid = qtysplit(1)
        Dim i As Integer
        Try
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0) 'dbac.fn_LocalDtTime(Session("offset")), 0)
            strparam = strparam.Replace("compid", HttpContext.Current.Session("companyid"))
            strparamdata = strparam.Split("~")
            dt = CType(HttpContext.Current.Session("SessOpenLed" & "_" & Guidid), System.Data.DataTable)
            Dim Dv() As DataRow
            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)
            For i = 0 To Dv.Length - 1
                STRDATA = dbac.fn_concat("FA_OpeningID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("OpeningID"), 1)
                STRDATA &= strparamdata(0) & "~"
                STRDATA &= strparamdata(1) & "~" 'dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                STRDATA &= strparamdata(2) & "~"
                STRDATA &= strparamdata(3) & "~"
                If Not Dv(i)("LedgerID") Is Nothing Then
                    STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("LedgerID"), 1)
                Else
                    STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                End If
                If Dv(i)("LedType") = "DB" Then
                    STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("Amount"), 1)
                Else
                    STRDATA &= (dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, -(Dv(i)("Amount")), 1))
                End If
                STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)

                arsql.Add("SP_FA_01042_I_OpeningLeg")
                ardata.Add(STRDATA)
            Next

            If (arsql.Count >= 1) Then
                Return dbac.fn_sp_Execute(arsql, ardata)
            Else
                Return "1"
            End If
        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    <WebMethod(EnableSession:=True)> _
       Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return ""
    End Function

    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Dim dt As New DataTable
        Dim strparamdata
        Dim strDate As String
        strDate = "1-Apr-" & HttpContext.Current.Session("FinYear")
        Dim i As Integer
        Dim qtysplit() As String = strparam.Split("^")
        strparam = qtysplit(0)
        Guidid = qtysplit(1)

        Try
            'NATHAN IDEATEC  1-7-2008

            'strparam &= dbac.fn_concat("updateddt", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            'strparam &= dbac.fn_concat("updatedby", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
            'strparam = strparam.Replace("compid", HttpContext.Current.Session("companyid"))
            'Return (dbac.fn_sp_Execute("SP_01023_U_LedgerTypes", strparam))
            strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strDate, 0) 'dbac.fn_LocalDtTime(Session("offset")), 0)
            strparam = strparam.Replace("compid", HttpContext.Current.Session("companyid"))
            strparamdata = strparam.Split("~")
            dt = CType(HttpContext.Current.Session("SessOpenLed" & "_" & Guidid), System.Data.DataTable)
            Dim DvDel() As DataRow
            DvDel = dbac.fn_UpdateDetail_Dt_NDX(dt)
            For i = 0 To DvDel.Length - 1
                If CInt(DvDel(i)("OpeningID")) > 0 Then
                    If CDbl(DvDel(i)("Amount")) = 0 Then
                        STRDATA = dbac.fn_concat("FA_OpeningID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvDel(i)("OpeningID"), 0)
                        arsql.Add("SP_FA_01500_D_OpeningLedger")
                        ardata.Add(STRDATA)
                    End If
                End If
            Next
            Dim Dv() As DataRow
            Dv = dbac.fn_UpdateDetail_Dt_NDX(dt)
            For i = 0 To Dv.Length - 1
                If CDbl(Dv(i)("Amount")) <> 0 Then


                    STRDATA = dbac.fn_concat("FA_OpeningID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, Dv(i)("OpeningID"), 1)
                    STRDATA &= strparamdata(0) & "~"
                    STRDATA &= strparamdata(1) & "~" 'dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
                    STRDATA &= strparamdata(2) & "~"
                    STRDATA &= strparamdata(3) & "~"
                    If Not Dv(i)("LedgerID") Is Nothing Then
                        STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("LedgerID"), 1)
                    Else
                        STRDATA &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                    End If
                    If Dv(i)("LedType") = "DB" Then
                        STRDATA &= dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, Dv(i)("Amount"), 1)
                    Else
                        STRDATA &= (dbac.fn_concat("Amount", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, -(Dv(i)("Amount")), 1))
                    End If
                    If Dv(i)("OpeningID") = 0 Then
                        STRDATA &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, HttpContext.Current.Session("offset"), 1)
                        STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                    Else
                        STRDATA &= dbac.fn_concat("UpdatedOn", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, HttpContext.Current.Session("offset"), 1)
                        STRDATA &= dbac.fn_concat("Updated_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                    End If


                    arsql.Add("SP_FA_01042_I_OpeningLeg")
                    ardata.Add(STRDATA)
                End If
            Next

            ' If (arsql.Count >= 1) Then
            Return dbac.fn_sp_Execute(arsql, ardata)
            'End If

            'NATHAN IDEATEC  1-7-2008
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            Guidid = strparam
            'HttpContext.Current.Session("SessOpenLed") = Nothing
            HttpContext.Current.Session("Openingledgerflag") = Nothing
            If Not (Session("SessOpenLed" & "_" & Guidid) Is Nothing) Then
                Dim dt As DataTable = CType(Session("SessOpenLed" & "_" & Guidid), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessOpenLed" & "_" & Guidid) = dt
            End If
            Return "1"
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function

    <WebMethod(EnableSession:=True)> _
      Public Function GetLedgerOpening(ByVal searchtest As String) As String
        Dim ds As Data.DataSet
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        astrData.Add(dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, searchtest, 0))
        astrSql.Add("SP_FA_01045_S_LedgerSearch")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Dim cv As New ConvertDtToStr, ret As String
        ret = cv.ConvertDtToStr(ds.Tables("OpenLedger"), "Name", "FA_LedgerID")
        Return ret
    End Function
    'GetItemData
    <WebMethod(EnableSession:=True)> _
    Public Function GetItemData(ByVal strParam As String) As String
        Try
            Dim ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim retstring As String = ""
            Dim dblAmount As Double
            Dim strddLedType As String = ""
            Dim strddLedType_ID As String = ""
            Dim strOpeningId As String = ""
            Dim strDelFlg As String = ""

            'strParam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_FA_01043_S_OpenLedger", strParam, "Openled")

            If Not ds Is Nothing Then
                If (ds.Tables("Openled").Rows.Count > 0) Then

                    If Not IsDBNull((ds.Tables("Openled").Rows(0)("Amount"))) Then
                        dblAmount = (ds.Tables("Openled").Rows(0)("Amount"))
                    Else
                        dblAmount = 0
                    End If

                    If dblAmount < 0 Then
                        strddLedType = 1
                        strddLedType_ID = 1
                    Else
                        strddLedType = 2
                        strddLedType_ID = 2
                    End If

                    If Not IsDBNull(ds.Tables("Openled").Rows(0)("OpeningID")) Then
                        strOpeningId = ds.Tables("Openled").Rows(0)("OpeningID")
                    Else
                        strOpeningId = "0"
                    End If

                    If Not IsDBNull(ds.Tables("Openled").Rows(0)("AllowDeletion")) Then
                        strDelFlg = ds.Tables("Openled").Rows(0)("AllowDeletion")
                    Else
                        strDelFlg = "0"
                    End If

                Else
                    dblAmount = "0"
                    strOpeningId = "0"
                    strddLedType = 1
                    strddLedType_ID = 1
                    strDelFlg = "0"
                End If
            End If

            retstring = Math.Abs(dblAmount) & "^" & strddLedType & "^" & strddLedType_ID & "^" & strOpeningId & "^" & strDelFlg
            Return retstring

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
End Class
