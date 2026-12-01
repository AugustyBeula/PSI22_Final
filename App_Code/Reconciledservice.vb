Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<System.Web.Script.Services.ScriptService()> _
Public Class Reconciledservice
    Inherits System.Web.Services.WebService
    Implements ITDBCall
    Dim dbac As New DBAccess.DBAccess()
    Dim lngSearchList As New SearchList
    Dim Guidid As String = ""

    Public Function fnAdd(ByVal strparam As String) As String Implements ITDBCall.fnAdd
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnClear(ByVal strparam As String) As String Implements ITDBCall.fnClear
        Dim str = strparam.Split("^")
        strparam = str(0)
        Guidid = str(1)
        If Not (Session("DS_Voucher" & "_" & Guidid) Is Nothing) Then
            Session("DS_Voucher" & "_" & Guidid) = Nothing
        End If
        Return "1"
    End Function

    Public Function fnDelete(ByVal strparam As String) As String Implements ITDBCall.fnDelete
        Return ""
    End Function
    <WebMethod(EnableSession:=True)> _
    Public Function fnUpdate(ByVal strparam As String) As String Implements ITDBCall.fnUpdate
        Try
            Dim inti As Integer
            Dim j As Integer
            Dim intj As Integer
            Dim ds As New DataSet
            Dim arrData As New ArrayList
            Dim arrsql As New ArrayList
            Dim arrtblnm As New ArrayList
            Dim STRDATA As String
            Dim strretval As String = ""
            Dim strretval1 As String = ""
            Dim strrerrval As String = ""
            Dim strCurDate As String = dbac.fn_LocalDt(Session("offset"))
            Dim strVo() As ArrayList
     
            Dim str = strparam.Split("^")
            strparam = str(0)
            Guidid = str(2)
            Dim DvRc() As DataRow
            Dim dt As DataSet
            If Not HttpContext.Current.Session("DS_Voucher" & "_" & Guidid) Is Nothing Then
                dt = CType(HttpContext.Current.Session("DS_Voucher" & "_" & Guidid), DataSet)
                DvRc = dt.Tables("Voucher").Select("ICURRENT_AMD='U'")
                For j = 0 To DvRc.Length - 1
                    If CDate(DvRc(j)("VoucherDate")) > CDate(DvRc(j)("EffectiveDate")) Then
                        strretval1 &= "Voucher No " & DvRc(j)("VoucherNo") & " - Effective Date (" & DvRc(j)("EffectiveDate") & ") Should be >= Voucher Date (" _
                                        & DvRc(j)("VoucherDate") & ")" & Chr(13)
                    End If

                Next

                For j = 0 To DvRc.Length - 1
                    If CDate(DvRc(j)("EffectiveDate")) > CDate(strCurDate) Then
                        strretval1 &= "Voucher No " & DvRc(j)("VoucherNo") & " - Effective Date (" & DvRc(j)("EffectiveDate") & ") should be <= CurrentDate(" & strCurDate & ")" & Chr(13)
                    End If
                Next

                If strretval1 <> "" Then
                    lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.RECONCILE, "", "", 2, strretval1)
                    Return strretval1
                End If


                If Session("VoucherID") Is Nothing Then

                    Return 2
                Else
                    For inti = 0 To DvRc.Length - 1
                        If DvRc(inti)("Reconsiled") = 1 And DvRc(inti)("ChequeBounce") = 1 Then
                            STRDATA = dbac.fn_concat("Ref_FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvRc(inti)("FA_VoucherID"), 1)
                            STRDATA &= dbac.fn_concat("EffDate", DBAccess.DBAccess.EnumDbtype.DbTypeDate, DvRc(inti)("EffectiveDate"), 0)
                            arrData.Add(STRDATA)
                            arrsql.Add("USP_0020018_I_ChequeBounce_ReceiptAgain")
                        Else
                            STRDATA = dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, DvRc(inti)("FA_VoucherID"), 1)
                            STRDATA &= dbac.fn_concat("Reconsiled", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, DvRc(inti)("Reconsiled"), 1)
                            STRDATA &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, DvRc(inti)("EffectiveDate"), 0)
                            arrData.Add(STRDATA)
                            arrsql.Add("Usp_00111_U_VoucherReconciliations")
                        End If

                    Next
                    strretval = dbac.fn_sp_Execute(arrsql, arrData)
                    Return strretval
                End If

            Else
                Return 0

            End If

        Catch ex As Exception
            Return "-1"
        End Try
    End Function
    Public Function fnView(ByVal strparam As String) As String Implements ITDBCall.fnView
        Return ""
    End Function
End Class
