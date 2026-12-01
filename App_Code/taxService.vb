Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class taxService
    Inherits System.Web.Services.WebService
    Implements ITDBCall

    Dim dbac As New DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Try
            Dim STRDATA As String = ""
            Dim StrResult As String = ""
            Dim dsName As New DataSet
            Dim dsTax As New DataSet
            Dim dscount As New DataSet
            Dim strName As String = dbac.fn_StrRetVal(strparam, "tname")
            Dim strTax As Decimal = dbac.fn_StrRetVal(strparam, "tax")
            Dim intVat As Integer = dbac.fn_StrRetVal(strparam, "IsVAT")
            Dim intClassification As Integer = dbac.fn_StrRetVal(strparam, "Classification")

            If intClassification <> 1 Then
                STRDATA = dbac.fn_concat("Classification", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intClassification, 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                dscount = dbac.fn_sp_DataSetTblNm("SP_00535_S_ClassificationCount", STRDATA, "TaxCount")
            Else
                dscount = Nothing
            End If

            If Not dscount Is Nothing Then
                If dscount.Tables("TaxCount").Rows.Count > 0 Then
                    If dscount.Tables("TaxCount").Rows(0)("TaxID") > 0 Then
                        If intClassification = 2 Then
                            Return "One Tax only allowed under Non GST, it already exists."
                        ElseIf intClassification = 3 Then
                            Return "One Tax only allowed under GST Exempted, it already exists."
                        End If
                    End If
                End If
            End If

            If strName <> "" Then
                STRDATA = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strName, 1)
                STRDATA &= dbac.fn_concat("Isvat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVat, 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                dsName = dbac.fn_sp_DataSetTblNm("SP_00533_S_TaxName", STRDATA, "TaxName")
            Else
                dsName = Nothing
            End If

            If CStr(strTax) <> "" Then
                STRDATA = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strTax, 1)
                STRDATA &= dbac.fn_concat("Isvat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVat, 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intClassification, 0)
                dsTax = dbac.fn_sp_DataSetTblNm("SP_00534_S_TaxPer", STRDATA, "TaxPer")
            Else
                dsTax = Nothing
            End If

            If (Not dsName Is Nothing And Not dsTax Is Nothing) Then
                If dsName.Tables("TaxName").Rows.Count > 0 And dsTax.Tables("taxPer").Rows.Count > 0 Then
                    Return "Name And Tax Duplication"
                ElseIf dsName.Tables("TaxName").Rows.Count > 0 Then
                    Return "Name Duplication"
                ElseIf dsTax.Tables("taxPer").Rows.Count > 0 Then
                    Return "Tax Duplication"
                End If
            ElseIf Not dsName Is Nothing Then
                If dsName.Tables("TaxName").Rows.Count > 0 Then
                    Return "Name Duplication"
                End If
            ElseIf Not dsTax Is Nothing Then
                If dsTax.Tables("TaxPer").Rows.Count > 0 Then
                    Return "Tax Duplication"
                End If
            End If

            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            Return (dbac.fn_sp_Execute("sp_00021_i_Tax", strparam))


        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Try
            Return dbac.fn_sp_Execute_Del("SP_00024_d_Tax", strparam)
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim STRDATA As String = ""
            Dim StrResult As String = ""
            Dim dsName As New DataSet
            Dim dsTax As New DataSet
            Dim dscount As New DataSet
            Dim strName As String = dbac.fn_StrRetVal(strparam, "Name")
            Dim strTax As Decimal = dbac.fn_StrRetVal(strparam, "tax")
            Dim intVat As Integer = dbac.fn_StrRetVal(strparam, "IsVAT")
            Dim intClassification As Integer = dbac.fn_StrRetVal(strparam, "Classification")
            Dim intTaxID As Integer = dbac.fn_StrRetVal(strparam, "TaxId")

            If intClassification <> 1 Then
                STRDATA = dbac.fn_concat("Isvat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intClassification, 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intTaxID, 0)
                dscount = dbac.fn_sp_DataSetTblNm("SP_00535_S_ClassificationCount", STRDATA, "TaxCount")
            Else
                dscount = Nothing
            End If

            If Not dscount Is Nothing Then
                If dscount.Tables("TaxCount").Rows.Count > 0 Then
                    If dscount.Tables("TaxCount").Rows(0)("TaxID") > 0 Then
                        If intClassification = 2 Then
                            Return "One Tax only allowed under Non GST, it already exists."
                        ElseIf intClassification = 3 Then
                            Return "One Tax only allowed under GST Exempted, it already exists."
                        End If
                    End If
                End If
            End If

            If strName <> "" Then
                STRDATA = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strName, 1)
                STRDATA &= dbac.fn_concat("Isvat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVat, 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intTaxID, 0)
                dsName = dbac.fn_sp_DataSetTblNm("SP_00533_S_TaxName", STRDATA, "TaxName")
            Else
                dsName = Nothing
            End If

            If CStr(strTax) <> "" Then
                STRDATA = dbac.fn_concat("Tax", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, strTax, 1)
                STRDATA &= dbac.fn_concat("Isvat", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intVat, 1)
                STRDATA &= dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intTaxID, 1)
                STRDATA &= dbac.fn_concat("ClassificationID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intClassification, 0)
                dsTax = dbac.fn_sp_DataSetTblNm("SP_00534_S_TaxPer", STRDATA, "TaxPer")
            Else
                dsTax = Nothing
            End If

            If (Not dsName Is Nothing And Not dsTax Is Nothing) Then
                If dsName.Tables("TaxName").Rows.Count > 0 And dsTax.Tables("taxPer").Rows.Count > 0 Then
                    Return "Name And Tax Duplication"
                ElseIf dsName.Tables("TaxName").Rows.Count > 0 Then
                    Return "Name Duplication"
                ElseIf dsTax.Tables("taxPer").Rows.Count > 0 Then
                    Return "Tax Duplication"
                End If
            ElseIf Not dsName Is Nothing Then
                If dsName.Tables("TaxName").Rows.Count > 0 Then
                    Return "Name Duplication"
                End If
            ElseIf Not dsTax Is Nothing Then
                If dsTax.Tables("TaxPer").Rows.Count > 0 Then
                    Return "Tax Duplication"
                End If
            End If


            strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
            Return dbac.fn_sp_Execute("SP_00023_u_Tax", strparam)

            'strparam = strparam.Replace("EID", HttpContext.Current.Session("empid"))
            'strparam = strparam.Replace("dbdt", dbac.fn_LocalDtTime(Session("offset")))
            'Return dbac.fn_sp_Execute("SP_00023_u_Tax", strparam)
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Try
            If Not (Session("Taxflag") Is Nothing) Then
                Session("Taxflag") = Nothing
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
End Class
