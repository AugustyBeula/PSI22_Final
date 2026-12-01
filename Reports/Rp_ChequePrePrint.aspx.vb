Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports DBAccess.DBAccess

Partial Class Reports_Rp_ChequePrePrint
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strdatime As String
    Dim strfinYear As String
    Dim VId As Integer = 0
    Dim DSCheqPrePrint As New DSCheqPrePrint
    Dim CrystalreportDoc As New ReportDocument
    Dim ReportFileName As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_LoadReport()
        DispPDF()
    End Sub
   
    Sub sb_LoadReport()
        Try
            VId = CInt(Request.QueryString("ID"))
            Dim CheqType As String = ""
            Dim PrintType As String = ""
            Dim StrDate As String = ""

            If Not Request.QueryString("Flag") Is Nothing Then PrintType = Request.QueryString("Flag")
            'If Not Request.QueryString("CheqType") Is Nothing Then CheqType = Request.QueryString("CheqType")

            Dim StrSql As String
            Dim StrParam As String
            Dim StrAmt As String = ""
            Dim strChqDate As String = ""
            Dim dblAmt As Decimal
            If VId > 0 Then
                If (PrintType = "PayVoucher") Then
                    StrSql = "Rp_S_VocherChequePreprint"
                    StrParam = dbac.fn_concat("PaymentID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VId, 0)
                    CheqType = 1
                ElseIf (PrintType = "FinVoucher") Then
                    StrSql = "RP_S_Finance_VocherPreprint"
                    StrParam = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VId, 0)
                End If
                dbac.fn_ReportDataSet(StrSql, StrParam, DSCheqPrePrint, "Dt_ChequePrint")
                If Session("Branchid") <> 5 Then
                    ReportFileName = Server.MapPath(".") & "\ChequePrePrint.rpt"
                ElseIf Session("Branchid") = 5 Then
                    ReportFileName = Server.MapPath(".") & "\CheqpunjabPrePrint.rpt"
                End If
                CrystalreportDoc.Load(ReportFileName)
                CrystalreportDoc.SetDataSource(DSCheqPrePrint.Tables("Dt_ChequePrint"))
                If Not DSCheqPrePrint.Tables("Dt_ChequePrint") Is Nothing Then
                    If DSCheqPrePrint.Tables("Dt_ChequePrint").Rows.Count > 0 Then
                        If Not IsDBNull(DSCheqPrePrint.Tables("Dt_ChequePrint").Rows(0).Item("Amount")) Then
                            dblAmt = DSCheqPrePrint.Tables("Dt_ChequePrint").Rows(0).Item("Amount")
                            StrAmt = dbac.gWords(dblAmt)
                            'StrAmt = dbac.gWords(123456789)
                        End If
                        If Not IsDBNull(DSCheqPrePrint.Tables("Dt_ChequePrint").Rows(0).Item("CheqDate")) Then
                            strChqDate = CStr(DSCheqPrePrint.Tables("Dt_ChequePrint").Rows(0).Item("CheqDate"))
                        End If
                        If Not IsDBNull(DSCheqPrePrint.Tables("Dt_ChequePrint").Rows(0).Item("ChequeType")) Then
                            If (PrintType = "FinVoucher") Then
                                CheqType = CStr(DSCheqPrePrint.Tables("Dt_ChequePrint").Rows(0).Item("ChequeType"))
                            End If
                        End If
                    End If
                End If


                'Amount In words in 2 lines
                Dim i, j As Integer
                Dim amt1() As String
                Dim strline1 As String = ""
                Dim strline2 As String = ""
                amt1 = Split(StrAmt, " ")
                If amt1.Length > 10 Then
                    For i = 0 To 9
                        strline1 = strline1 & amt1(i) & " "
                    Next
                    For j = 10 To amt1.Length - 1
                        strline2 = strline2 & amt1(j) & " "
                    Next
                Else
                    strline1 = StrAmt
                End If

                'Date Separation
                'Indus Bank
                If Session("BranchId") <> 5 Then
                    Dim L1 As Char() = strChqDate.ToCharArray()
                    Dim k As Integer
                    StrDate = ""
                    For k = 0 To L1.Length - 1
                        StrDate = StrDate & L1(k) & "     "
                    Next
                Else
                    'Punjab Bank
                    Dim L1 As Char() = strChqDate.ToCharArray()
                    Dim k As Integer
                    StrDate = " "
                    For k = 0 To L1.Length - 1
                        StrDate = StrDate & L1(k) & "    "
                    Next
                End If

                'Dim L1 As Char() = strChqDate.ToCharArray()
                'Dim k As Integer
                'Dim StrDate As String = " "
                'For k = 0 To L1.Length - 1
                '    If k = 0 Then
                '        StrDate = StrDate & L1(k) & "  "
                '    ElseIf k Mod 2 = 0 Then
                '        StrDate = StrDate & L1(k) & "   "
                '    Else
                '        StrDate = StrDate & L1(k) & "  "
                '    End If

                'Next

                Dim PAmount As String = ""
                Dim s As String = ""
                Dim s1 As String = ""
                Dim s2 As String = ""
                Dim s3 As String = ""

                Dim strArr As String() = Split(dblAmt, ".")


                Select Case strArr(0).Length
                    Case Is < 4
                        PAmount = strArr(0)
                    Case 4
                        s = strArr(0).ToString.Substring(0, 1)
                        s1 = strArr(0).ToString.Substring(1, 3)
                        PAmount = s + "," + s1
                    Case 5
                        s = strArr(0).ToString.Substring(0, 2)
                        s1 = strArr(0).ToString.Substring(2, 3)
                        PAmount = s + "," + s1
                    Case 6
                        s = strArr(0).ToString.Substring(0, 1)
                        s1 = strArr(0).ToString.Substring(1, 2)
                        s2 = strArr(0).ToString.Substring(3, 3)
                        PAmount = s + "," + s1 + "," + s2
                    Case 7
                        s = strArr(0).ToString.Substring(0, 2)
                        s1 = strArr(0).ToString.Substring(2, 2)
                        s2 = strArr(0).ToString.Substring(4, 3)
                        PAmount = s + "," + s1 + "," + s2
                    Case 8
                        s = strArr(0).ToString.Substring(0, 1)
                        s1 = strArr(0).ToString.Substring(1, 2)
                        s2 = strArr(0).ToString.Substring(3, 2)
                        s3 = strArr(0).ToString.Substring(5, 3)
                        PAmount = s + "," + s1 + "," + s2 + "," + s3
                    Case 9
                        s = strArr(0).ToString.Substring(0, 2)
                        s1 = strArr(0).ToString.Substring(2, 2)
                        s2 = strArr(0).ToString.Substring(4, 2)
                        s3 = strArr(0).ToString.Substring(6, 3)
                        PAmount = s + "," + s1 + "," + s2 + "," + s3
                    Case Else
                        PAmount = strArr(0)
                End Select

                If strArr.Length = 1 Then
                    PAmount = PAmount & ".00"
                Else
                    PAmount = PAmount & "." & strArr(1)
                End If

                CrystalreportDoc.SetParameterValue("ChequeType", CheqType)
                CrystalreportDoc.SetParameterValue("AmountInWords", StrAmt)
                CrystalreportDoc.SetParameterValue("AmtFirstLine", strline1)
                CrystalreportDoc.SetParameterValue("AmtLastLine", strline2)
                CrystalreportDoc.SetParameterValue("CheqDate", StrDate)
                CrystalreportDoc.SetParameterValue("PAmount", "**" & PAmount)
                crvChequePrePrint.ReportSource = CrystalreportDoc
                crvChequePrePrint.DataBind()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DispPDF()
        Try
            Response.Buffer = False
            Response.ClearContent()
            Response.ClearHeaders()
            'CrystalreportDoc.PrintOptions.PaperSize = PaperSize.PaperFanfoldStdGerman
            CrystalreportDoc.ExportToHttpResponse((ExportFormatType.PortableDocFormat), Response, True, "ChequePrePrint")
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        CrystalreportDoc.Close()
        CrystalreportDoc.Dispose()
    End Sub
End Class
