Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Partial Class FA_Reports_RP_FA_StockLedgerDailyBalance
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim crReportDocument As New ReportDocument()
    Dim ReportFileName As String
    Dim dsMonthlyBalance As New DS_FA_LedgerMonthlyBalance
    Dim strFinYear As String
    Dim strCompAddress As String = ""
    Dim strPhone1 As String = ""
    Dim strFax As String = ""
    Dim strEmail As String = ""
    Dim strTIN As String = ""
    Dim strCST As String = ""
    Dim strPhone2 As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If Not Session("FinYear") Is Nothing Then
                hidFinStartDate.Value = Format(DateSerial(Session("FinYear"), 4, 1), "dd-MMM-yyyy")
                hidFinEndDate.Value = Format(DateSerial(Session("FinYear") + 1, 3, 31), "dd-MMM-yyyy")
            End If

            sb_LoadReport()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sb_LoadReport()
        Dim ds As New DataSet
        Dim alSQL As New ArrayList
        Dim alParam As New ArrayList
        'Dim alTblNm As New ArrayList
        Dim dblOpening As Double = 0
        Try
            strparam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("companyid"), 1)
            strparam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("BranchID"), 1)
            strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerID"), 1)
            strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 1)
            strparam &= dbac.fn_concat("DateFrom", DBAccess.DBAccess.EnumDbtype.DbTypeDate, Request.QueryString("FromDate"), 1)
            strparam &= dbac.fn_concat("DateTo", DBAccess.DBAccess.EnumDbtype.DbTypeDate, Request.QueryString("ToDate"), 0)

            dbac.fn_ReportDataSet("RP_FA_00028_GetStockLedgerDailyBalanceForEveryMonth", strparam, dsMonthlyBalance, "dtStockLedgerDailyBal")

            strparam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("companyid"), 1)
            strparam &= dbac.fn_concat("IsBranch", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, IIf(Request.QueryString("BranchID") = "", 0, Request.QueryString("BranchID")), 0)
            alSQL.Add("RP_FA_00003_S_Companies")
            alParam.Add(strparam)

            ds = dbac.fn_sp_DataSet(alSQL, alParam)

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        With ds.Tables(0)
                            If Not IsDBNull(.Rows(0)("Address1")) And Not IsDBNull(.Rows(0)("Address2")) Then
                                strCompAddress = .Rows(0)("Address1") & ", " & .Rows(0)("Address2")
                            ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                                strCompAddress = .Rows(0)("Address1")
                            ElseIf Not IsDBNull(.Rows(0)("Address1")) Then
                                strCompAddress = .Rows(0)("Address2")
                            End If

                            If Not IsDBNull(.Rows(0)("City")) Then
                                strCompAddress &= IIf(strCompAddress > "", ", ", "") & .Rows(0)("City")
                            End If

                            If Not IsDBNull(.Rows(0)("PinCode")) Then
                                strCompAddress &= IIf(strCompAddress > "", " - ", "") & .Rows(0)("PinCode")
                            End If
                        End With
                    End If
                End If

            End If

            If Not dsMonthlyBalance Is Nothing Then
               
                ReportFileName = Server.MapPath(".") & "\rptFA_StockLedgerDailyBalance.rpt"
                crReportDocument.Load(ReportFileName)
                crReportDocument.SetDataSource(dsMonthlyBalance.Tables("dtStockLedgerDailyBal"))
                crReportDocument.SetParameterValue("compname", IIf(Session("companynm") = Nothing, "", Session("companynm")))
                crReportDocument.SetParameterValue("rpLedgerName", Request.QueryString("LedgerName"))
                crReportDocument.SetParameterValue("rpCompAddress", strCompAddress)
                crReportDocument.SetParameterValue("rpCompPhone", strPhone1)
                crReportDocument.SetParameterValue("rpCompPhone1", strPhone2)
                crReportDocument.SetParameterValue("rpCompFax", strFax)
                crReportDocument.SetParameterValue("rpCompTIN", strTIN)
                crReportDocument.SetParameterValue("rpCompCST", strCST)
                crReportDocument.SetParameterValue("rpBranchName", Request.QueryString("BranchName"))
                crReportDocument.SetParameterValue("rpFinYear", Session("FinYear"))
                crReportDocument.SetParameterValue("rpBranchID", Request.QueryString("BranchID"))
                crReportDocument.SetParameterValue("rpFALedgerID", Request.QueryString("LedgerID"))
                crvStockLedgerDailyBal.ReportSource = crReportDocument

                crvStockLedgerDailyBal.DataBind()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Try
            crReportDocument.Close()
            crReportDocument.Dispose()

            GC.Collect()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

End Class
