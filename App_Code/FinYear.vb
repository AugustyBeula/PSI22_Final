Imports Microsoft.VisualBasic
Imports System.Data
Public Class FinYear
    Public Function fn_SetFinancialDate() As String
        Try

            Dim Ds As New DataSet
            Dim dbac As New DBAccess.DBAccess
            Dim strParam As String = ""

            Ds = dbac.fn_sp_DataSetTblNm("SP_FA_01087_S_CompanyStartDate", strParam, "StDt")
            Dim strStartDate As String = Ds.Tables("StDt").Rows(0)("SDate")
            Dim strDateSplit() As String = strStartDate.Split("-")

            Dim strFinYearStDt As String
            Dim strFinYearEndDt As String

            'Dim strcheckdate As String = DateAdd(DateInterval.Day, 0, dbac.fn_LocalDt(Session("timeoffset")))

            strFinYearStDt = strDateSplit(0) & "-" & strDateSplit(1) & "-" & CInt(HttpContext.Current.Session("Finyear"))
            strFinYearEndDt = DateAdd(DateInterval.Day, -1, Date.Parse(strDateSplit(0) & "-" & strDateSplit(1) & "-" & HttpContext.Current.Session("Finyear") + 1))
            strFinYearEndDt = Format(CDate(strFinYearEndDt), "dd-MMM-yyyy")
            'Else
            'strFinYearStDt = strDateSplit(0) & "-" & strDateSplit(1) & "-" & Session("Finyear")
            'strFinYearEndDt = DateAdd(DateInterval.Day, -1, Date.Parse(strDateSplit(0) & "-" & strDateSplit(1) & "-" & CInt(Session("Finyear")) + 1))
            'strFinYearEndDt = Format(CDate(strFinYearEndDt), "dd-MMM-yyyy")
            'End If

            HttpContext.Current.Session("FinYearStDt") = strFinYearStDt
            HttpContext.Current.Session("FinYearEndDt") = strFinYearEndDt
            Return strFinYearStDt & "~" & strFinYearEndDt
            'hidStartDt.Value = strFinYearStDt
            'hidEndDt.Value = strFinYearEndDt
        Catch ex As Exception
            Return "-1"
        End Try
    End Function
End Class
