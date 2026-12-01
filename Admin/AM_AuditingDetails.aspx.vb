
Partial Class AM_AuditingDetails
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                Dim i As Integer = Request.QueryString("FA_VoucherID")
                If Request.QueryString("Mode") = 1 Then
                    DS_AuditingDetails.SelectParameters("FA_VoucherID").DefaultValue = Request.QueryString("FA_VoucherID")
                    DS_AuditingDetails.SelectParameters("Mode").DefaultValue = Request.QueryString("Mode")
                ElseIf Request.QueryString("Mode") = 2 Then
                    DS_AuditingDetails.SelectParameters("FA_VoucherID").DefaultValue = Request.QueryString("FA_VoucherID")
                    DS_AuditingDetails.SelectParameters("Mode").DefaultValue = Request.QueryString("Mode")
                    grdAuditingDetails.Columns("CreditAmount").Visible = True
                    grdAuditingDetails.Columns("DebitAmount").Visible = False
                Else
                    DS_AuditingDetails.SelectParameters("FA_VoucherID").DefaultValue = Request.QueryString("FA_VoucherID")
                    DS_AuditingDetails.SelectParameters("Mode").DefaultValue = Request.QueryString("Mode")
                    grdAuditingDetails.Columns("DebitAmount").Visible = True
                    grdAuditingDetails.Columns("CreditAmount").Visible = False
                End If

                lblDateValue.Text = Request.QueryString("Date")
                lblVNoValue.Text = Request.QueryString("VNo")
                lblVtypeValue.Text = Request.QueryString("VType")
                lblBranchValue.Text = Request.QueryString("Branch")
                lblAmountValue.Text = Request.QueryString("Amount")

            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
