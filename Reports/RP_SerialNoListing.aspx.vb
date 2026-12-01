Imports System.Data.SqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports System.Data
Imports System.Data.OleDb
Imports DBAccess.DBAccess

Partial Class Reports_RP_SerialNoListing
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim DSNL As New DSSerialNoListing
    Dim ostrTitle As String
    Dim crReportDocument As New CrystalDecisions.CrystalReports.Engine.ReportDocument()
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            ostrTitle = "SerialNo Listing Report"
            If Not Page.IsPostBack Then
                FillDataSet()
                sb_LoadReport()
            Else
                sb_LoadReport()
            End If
        Catch ex As Exception
        End Try
    End Sub
    'Private Sub sb_LoadReport()
    '    alstrSQL = "USP_S_SERIALNOLISTING"
    '    strparam = dbac.fn_concat("SerialNoType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, 1, 0)

    '    Dim ds As New System.Data.DataSet
    '    Dim ReportFileName As String
    '    Try
    '        DSNL.Clear()
    '        dbac.fn_ReportDataSet(alstrSQL, strparam, DSNL, "DTSerialNoListing")

    '        ReportFileName = Server.MapPath(".") & "\rptSerialNoListing.rpt"


    '        crReportDocument.SetParameterValue("CompName", Session("companynm"))
    '        crReportDocument.SetParameterValue("RepTitle", ostrTitle)
    '        Dim strPageheading As String
    '        strPageheading = "SerialNo list for"
    '        crReportDocument.SetParameterValue("strPageheading", strPageheading)


    '        crReportDocument.Load(ReportFileName)
    '        crReportDocument.SetDataSource(DSNL)
    '        SerialNoReportViewer.ReportSource = crReportDocument
    '        'crReportDocument.VerifyDatabase()
    '        SerialNoReportViewer.DataBind()
    '        'SerialNoReportViewer.RefreshReport()
    '    Catch ex As Exception
    '    End Try
    'End Sub

    Private Sub FillDataSet()
        Try
            If Not Request.QueryString("id") Is Nothing Then
                alstrSQL = "USP_S_10042_S_SerialNoListing"
                strparam = dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 1)
                strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("ItemID"), 1)
                strparam &= dbac.fn_concat("ModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("MID"), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("BID"), 1)
                strparam &= dbac.fn_concat("InOut", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Request.QueryString("InOut"), 0)
            Else
                alstrSQL = "USP_S_10043_S_SerialNoListClsingStk"
                strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("ItemID"), 1)
                strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("BID"), 1)
                strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("StkPId"), 1)
                If Not Request.QueryString("FromDate") Is Nothing Then
                    strparam &= dbac.fn_concat("FromDt", DBAccess.DBAccess.EnumDbtype.DbTypeDate, Request.QueryString("FromDate"), 1)
                Else
                    strparam &= dbac.fn_concat("FromDt", DBAccess.DBAccess.EnumDbtype.DbTypeDate, "", 1)
                End If
                If Not Request.QueryString("ToDate") Is Nothing Then
                    strparam &= dbac.fn_concat("ToDt", DBAccess.DBAccess.EnumDbtype.DbTypeDate, Request.QueryString("ToDate"), 0)
                Else
                    strparam &= dbac.fn_concat("ToDt", DBAccess.DBAccess.EnumDbtype.DbTypeDate, "", 0)
                End If
            End If

            DSNL.Clear()
            dbac.fn_ReportDataSet(alstrSQL, strparam, DSNL, "DTSerialNoListing")
            Session("DSNL") = DSNL
        Catch ex As Exception

        End Try

    End Sub

    Private Sub sb_LoadReport()

        Dim ReportFileName As String
        Try
            DSNL = Session("DSNL")
            ReportFileName = Server.MapPath(".") & "\rptSerialNoListing.rpt"
            crReportDocument.Load(ReportFileName)
            crReportDocument.SetDataSource(DSNL)
            Dim strPageheading As String = ""
            Dim strBranch As String = ""
            Dim strStockPoint As String = ""
            If Not DSNL Is Nothing Then
                Dim dtDate As Date
                Dim dtAsonDate As Date
                If Not Request.QueryString("id") Is Nothing Then
                    dtDate = CDate(Request.QueryString("Dated"))
                Else

                    If Not Request.QueryString("FromDate") Is Nothing Then
                        dtAsonDate = DateAdd(DateInterval.Minute, 1, CDate(Request.QueryString("FromDate")))
                    End If
                    If Not Request.QueryString("ToDate") Is Nothing Then
                        dtAsonDate = CDate(Request.QueryString("ToDate"))
                    End If


                End If
                If DSNL.Tables("DTSerialNoListing").Rows.Count > 0 Then
                    If Not Request.QueryString("VNo") Is Nothing Then
                        strPageheading = "SerialNo list for '" & Trim(DSNL.Tables("DTSerialNoListing").Rows(0)("Item")) & "' by " & Trim(DSNL.Tables("DTSerialNoListing").Rows(0)("TransName")) & " vide V.No " & Request.QueryString("VNo") & " Dated " & Format(dtDate, "dd-MMM-yyyy")
                    Else
                        If Not Request.QueryString("FromDate") Is Nothing Then
                            strPageheading = "SerialNo list for '" & Trim(DSNL.Tables("DTSerialNoListing").Rows(0)("Item")) & "' by Opening Stock As On " & Format(dtAsonDate, "dd-MMM-yyyy")
                        End If
                        If Not Request.QueryString("ToDate") Is Nothing Then
                            strPageheading = "SerialNo list for '" & Trim(DSNL.Tables("DTSerialNoListing").Rows(0)("Item")) & "' by Closing Stock As On " & Format(dtAsonDate, "dd-MMM-yyyy")
                        End If
                    End If
                    strBranch = Trim(DSNL.Tables("DTSerialNoListing").Rows(0)("Branch"))
                    strStockPoint = Trim(DSNL.Tables("DTSerialNoListing").Rows(0)("StockPoint"))
                Else
                    strPageheading = "No SerialNo details to display"
                End If
                
            End If

            crReportDocument.SetParameterValue("CompName", Session("companynm"))
            crReportDocument.SetParameterValue("RepTitle", ostrTitle)
            crReportDocument.SetParameterValue("strPageheading", strPageheading)
            crReportDocument.SetParameterValue("RepBranch", strBranch)
            crReportDocument.SetParameterValue("RepStockPoint", strStockPoint)

            'crReportDocument.SetParameterValue("RepItemCode", strPartNo)
            'crReportDocument.SetParameterValue("RepItemName", strItemName)
            'crReportDocument.SetParameterValue("RepPGroup", strPGroup)
            'crReportDocument.SetParameterValue("RepBranch", strBranch)
            'crReportDocument.SetParameterValue("RepStockpoint", strStockPoint)
            'crReportDocument.SetParameterValue("RepFromDate", txtDtFrom.Value)
            'crReportDocument.SetParameterValue("RepToDate", txtDtTo.Value)


            SerialNoReportViewer.ReportSource = crReportDocument
            'crReportDocument.VerifyDatabase()
            SerialNoReportViewer.DataBind()
            'SerialNoReportViewer.RefreshReport()
        Catch ex As Exception
        End Try
    End Sub

End Class
