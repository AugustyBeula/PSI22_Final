Imports System.Data

Partial Class Usr_Ctrl_usrCtrl_FinYear
    Inherits System.Web.UI.UserControl
 
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        hidStartDt.Value = Session("FinYearStDt")
        hidEndDt.Value = Session("FinYearEndDt")
    End Sub
    Public Sub fn_FinancialYear()
        Dim Ds As New DataSet
        Dim dbac As New DBAccess.DBAccess
        Dim strParam As String = ""

        Ds = dbac.fn_sp_DataSetTblNm("SP_S_CompanyStartDate", strParam, "StDt")
        Dim strStartDate As String = Ds.Tables("StDt").Rows(0)("SDate")
        Dim strDateSplit() As String = strStartDate.Split("-")

        Dim strFinYearStDt As String
        Dim strFinYearEndDt As String
 
        'Dim strcheckdate As String = DateAdd(DateInterval.Day, 0, dbac.fn_LocalDt(Session("timeoffset")))

        strFinYearStDt = strDateSplit(0) & "-" & strDateSplit(1) & "-" & CInt(Session("Finyear"))
        strFinYearEndDt = DateAdd(DateInterval.Day, -1, Date.Parse(strDateSplit(0) & "-" & strDateSplit(1) & "-" & Session("Finyear") + 1))
        strFinYearEndDt = Format(CDate(strFinYearEndDt), "dd-MMM-yyyy")
        'Else
        'strFinYearStDt = strDateSplit(0) & "-" & strDateSplit(1) & "-" & Session("Finyear")
        'strFinYearEndDt = DateAdd(DateInterval.Day, -1, Date.Parse(strDateSplit(0) & "-" & strDateSplit(1) & "-" & CInt(Session("Finyear")) + 1))
        'strFinYearEndDt = Format(CDate(strFinYearEndDt), "dd-MMM-yyyy")
        'End If



        hidStartDt.Value = strFinYearStDt
        hidEndDt.Value = strFinYearEndDt
    End Sub
End Class
