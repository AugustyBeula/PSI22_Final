
Imports System.Data
Imports DevExpress.Web

Partial Class Reports_RP_GSTValidationReport
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim alstrSQL As String
    Dim DSGSTValidation As New DataSet
    Dim strdatime As String
    Dim strfinyear As String
    Dim strFromDate As String
    Dim strToDate As String
    Dim strCurdate As String
    Dim strcurrdate As String

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        strdatime = dbac.fn_LocalDt(Session("offset"))
        strfinyear = Session("Finyear")
        strcurrdate = CDate(strdatime)
        hidCurrDt.Value = strdatime

        Me.ClientScript.RegisterStartupScript(Me.GetType, "test", "<script language='javascript'>RequestHandlerload();</script>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btndtfrm',singleClick:false});</SCRIPT>")
        Me.ClientScript.RegisterStartupScript(Me.GetType, "txtDateTo", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateTo',ifFormat:'dd-M-y',button:'btndtto',singleClick:false});</SCRIPT>")

        If Not Page.IsPostBack Then
            Session("DSGSTValidation") = Nothing
            txtDateFrom.Value = hidCurrDt.Value
            txtDateTo.Value = hidCurrDt.Value
        End If


        gvwGSTValidationViewer.DataSource = Session("DSGSTValidation")
        gvwGSTValidationViewer.DataBind()


    End Sub

    Private Sub sb_FillDataSets()

        Try
            Dim strfinyear As String
            strfinyear = ""
            alstrSQL = "USP_S_50075_S_GSTValidationReport"
            strparam = ""
            strparam &= dbac.fn_concat("FromDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateFrom.Value, 1)
            strparam &= dbac.fn_concat("ToDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Me.txtDateTo.Value, 0)

            DSGSTValidation = dbac.fn_sp_DataSet(alstrSQL, strparam)
            gvwGSTValidationViewer.DataSource = DSGSTValidation
            gvwGSTValidationViewer.DataBind()

            Session("DSGSTValidation") = DSGSTValidation


        Catch Ex As Exception
            lblErrMsg.Text = Ex.Message
        End Try

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        sb_FillDataSets()
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtDateFrom.Value = hidCurrDt.Value
        txtDateTo.Value = hidCurrDt.Value

        sb_LoadReportClear()
        Session("DSGSTValidation") = Nothing
        gvwGSTValidationViewer.DataSource = Session("DSGSTValidation")
        gvwGSTValidationViewer.DataBind()


    End Sub

    Protected Sub sb_LoadReportClear()
        Try


            gvwGSTValidationViewer.DetailRows.CollapseAllRows()
            gvwGSTValidationViewer.FilterEnabled = False
            gvwGSTValidationViewer.FilterExpression = ""
            Dim i As Integer
            For i = 0 To gvwGSTValidationViewer.Columns.Count - 1
                gvwGSTValidationViewer.UnGroup(gvwGSTValidationViewer.Columns(i))
            Next
            For i = 1 To gvwGSTValidationViewer.Columns.Count - 1
                gvwGSTValidationViewer.Columns(i).Visible = True
                gvwGSTValidationViewer.Columns(i).VisibleIndex = i
            Next


            gvwGSTValidationViewer.PageIndex = 0

        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btn_Export_Click(sender As Object, e As EventArgs) Handles btn_Export.Click
        Try
            Dim strSubscriber As String = ""
            Dim Strheading As String = ""
            Dim strReportName As String = ""
            Dim StrFilter As String = ""
            Dim dsNew As New System.Data.DataSet


            dsNew = dbac.fn_sp_DataSet("USP_S_10066_S_CompanyaddressExport", "")

            If dsNew.Tables(0).Rows().Count > 0 Then
                If dsNew.Tables(0).Rows(0)("ComanyName") <> "" Then
                    strSubscriber &= dsNew.Tables(0).Rows(0)("ComanyName")
                End If
                If dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1") & "," & dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") = "" And dsNew.Tables(0).Rows(0)("Address2") <> "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address2")
                ElseIf dsNew.Tables(0).Rows(0)("Address1") <> "" And dsNew.Tables(0).Rows(0)("Address2") = "" Then
                    Strheading = dsNew.Tables(0).Rows(0)("Address1")
                End If
                If dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City") & "-" & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") = "" And dsNew.Tables(0).Rows(0)("Pincode") <> "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("Pincode")
                ElseIf dsNew.Tables(0).Rows(0)("City") <> "" And dsNew.Tables(0).Rows(0)("Pincode") = "" Then
                    Strheading &= "\par " & dsNew.Tables(0).Rows(0)("City")
                End If
            End If
            strReportName = "GST Validation Register"


            If txtDateFrom.Value <> "" And txtDateTo.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + " and Date To : " + txtDateTo.Value + ", "
            ElseIf txtDateFrom.Value <> "" Then
                StrFilter &= "Date From : " + txtDateFrom.Value + ", "
            ElseIf txtDateTo.Value <> "" Then
                StrFilter &= "Date To : " + txtDateTo.Value + ", "
            End If

            Dim ReportHeader As String
            ReportHeader = "{\rtf1\ansi\ansicpg1252\deff0\deflang1033{\fonttbl{\f0\fnil\fcharset0 Times New Roman;}}\viewkind4\uc1\pard\qc\b\fs28 " & strSubscriber & "\fs32\par\b0\fs22 " & Strheading & "\par\fs10\par\b\fs24 " & strReportName & "\par\b0\fs20\par " & StrFilter & " \par\par}"

            gweGSTValidation.ReportHeader = ReportHeader

            If cboExport.SelectedItem.Value = "1" Then
                gweGSTValidation.WriteCsvToResponse()
                gweGSTValidation.Landscape = True

            ElseIf cboExport.SelectedItem.Value = "2" Then
                gweGSTValidation.Landscape = True
                gweGSTValidation.PageHeader.Right = String.Format("{0}  {1}", DateTime.Now.ToString("dd-MMM-yyyy"), DateTime.Now.ToString(" h:mm tt"))
                gweGSTValidation.PageFooter.Right = "[Page # of Pages #]"

                gweGSTValidation.WritePdfToResponse()

            ElseIf cboExport.SelectedItem.Value = "3" Then
                gweGSTValidation.WriteXlsToResponse()
                gweGSTValidation.Landscape = True
            ElseIf cboExport.SelectedItem.Value = "4" Then
                gweGSTValidation.WriteRtfToResponse()
                gweGSTValidation.Landscape = True
            End If


        Catch ex As Exception

        End Try
    End Sub
End Class
