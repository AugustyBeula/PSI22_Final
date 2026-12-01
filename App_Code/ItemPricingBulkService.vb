Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class ItemPricingBulkService
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As DBAccess.DBAccess
    <WebMethod(EnableSession:=True)> _
    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Dim dt As System.Data.DataTable
        Dim dbac As New DBAccess.DBAccess
        Dim STRDATA As String
        Dim ardata As New ArrayList
        Dim strparambran() As String
        Dim arsql As New ArrayList

        Dim strretItem As String = ""
        Dim i As Int16
        strparambran = strparam.Split("~")

        Try
            Dim strret As String = ""

            If (Not HttpContext.Current.Session("GD_Itemlist") Is Nothing) Then
                dt = CType(HttpContext.Current.Session("GD_Itemlist"), DataTable)

                Dim Dv As New DataView
                Dim dNewSalPer As Double
                Dv = dt.DefaultView
                STRDATA = ""

                For i = 0 To Dv.Count - 1
                    If IsDBNull(Dv(i)("SaleRate")) Then
                        strretItem &= Dv(i)("PartNumber") & "^"
                    End If
                Next

                If (strretItem.Trim <> "") Then
                    Return "~" & strretItem
                End If


                For i = 0 To Dv.Count - 1
                    Dim dPurRate As Double = 0, dSalRate As Double = 0, dNewSalRate As Double = 0
                    dNewSalPer = CDbl(dbac.fn_StrRetVal(strparam, "RatePer") / 100)

                    If IsDBNull(Dv(i)("PurchaseRate")) Then
                        dPurRate = 0
                    Else
                        dPurRate = CDbl(Dv(i)("PurchaseRate"))
                    End If

                    If IsDBNull(Dv(i)("SaleRate")) Then
                        dSalRate = 0
                    Else
                        dSalRate = CDbl(Dv(i)("SaleRate"))
                    End If

                    If (dSalRate * dNewSalPer) <> 0 Then
                        dNewSalRate = dSalRate + (dSalRate * dNewSalPer)
                    End If

                    If dNewSalRate > CDbl(dPurRate) Then
                        STRDATA = strparambran(0) & "~"
                        STRDATA &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dv(i)("itemid"), 1)
                        STRDATA &= strparambran(2) & "~"
                        STRDATA &= dbac.fn_concat("SaleRate", DBAccess.DBAccess.EnumDbtype.DbTypeCurrency, dNewSalRate, 1)
                        STRDATA &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("empid"), 0)
                        ardata.Add(STRDATA)
                        arsql.Add("SP_00151_I_tmItemRates_Sale")
                    Else
                        strretItem &= Dv(i)("PartNumber") & "^"
                    End If

                Next

                If (strretItem.Trim <> "") Then
                    Return "#" & strretItem
                End If

                If (arsql.Count >= 1) Then
                    strret = dbac.fn_sp_Execute(arsql, ardata)
                    If (strret = "1") Then
                        'sb_SessClear()
                        Return strret
                    Else
                        Return "-1"
                    End If
                Else
                    Return "1"
                End If
            Else
                Return "Item Details Not Found"
            End If

        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return "0"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Return "-1"
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return "0"
    End Function

    Sub sb_SessClear()
        If Not (Session("Bulk_Itemlist") Is Nothing) Then
            Dim dt As DataTable
            dt = CType(Session("Bulk_Itemlist"), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("Bulk_Itemlist") = dt
        End If
    End Sub

    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = 0) As Object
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
End Class
