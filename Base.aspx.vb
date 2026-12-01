Imports DBAccess.DBAccess
Imports System.Data
Imports System.Data.OleDb
Imports System.IO
Partial Class Base
    Inherits System.Web.UI.Page
    Dim cDS As clsDaySummaryMail
    Dim cAOS As clsAgeingOutstanding
    Dim dbac As DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                cDS = New clsDaySummaryMail
                cAOS = New clsAgeingOutstanding
                dbac = New DBAccess.DBAccess
                'Dim strFiles() As String
                'cDS.DaySummaryMail(dbac.fn_LocalDt(Session("offset")), Server.MapPath(ConfigurationManager.AppSettings("TempFolder")))
                'If WeekdayName(Weekday(dbac.fn_LocalDt(Session("offset")))) = "Monday" Then
                'cAOS.sbAgeingOutStandings(dbac.fn_LocalDt(Session("offset")), Server.MapPath(ConfigurationManager.AppSettings("TempFolder1")))
                'End If
                'If WeekdayName(Weekday(dbac.fn_LocalDt(Session("offset")))) = "Thursday" Then
                '    strFiles = Directory.GetFiles(Server.MapPath(ConfigurationManager.AppSettings("TempFolder1")))
                '    For intLoop As Integer = 0 To strFiles.Length - 1
                '        If File.Exists(strFiles(intLoop)) Then
                '            File.Delete(strFiles(intLoop))
                '        End If
                '    Next
                'End If
            End If
        Catch ex As Exception
            CType(Me.ctrlLogin.FindControl("lblErrormsg"), Label).Text = ex.Message
        Finally
            cDS = Nothing
            dbac = Nothing
        End Try
    End Sub
End Class
