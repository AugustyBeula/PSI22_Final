Imports System.Data
Imports System.Data.SqlClient
Imports DBAccess.DBAccess
Partial Class General_GN_BooksnLedgersPopup
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        dbac = New DBAccess.DBAccess
        If (Not Page.IsPostBack) Then
            If (Not Request.QueryString("id") Is Nothing) Then
                Dim strVoucherID As Int32 = Request.QueryString("id").Trim
                Dim strparam As String = ""
                strparam = dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 0)
                ds = dbac.fn_sp_DataSetTblNm("RP_FA_00018_GetVoucherTrackingURL_New", strparam, "URL")
                Dim strURL As String = ""
                Dim strTransactionID As String = ""
                If Not ds Is Nothing Then
                    If ds.Tables.Count > 0 Then
                        If ds.Tables("URL").Rows.Count > 0 Then
                            strURL = RepNull(ds.Tables("URL").Rows(0)("PageUrl"))
                            strTransactionID = ds.Tables("URL").Rows(0)("TransactionID")

                            If strURL <> "" And strTransactionID <> "" Then
                                Response.Redirect(strURL & strTransactionID)
                                'ElseIf strTransactionID <> "" Then
                                '    Response.Redirect("../FA/TN_Voucher.aspx?FA_VFlag=1&id=" & strTransactionID)
                            End If
                        End If
                    End If
                Else
                    Me.RegisterStartupScript("close1", "<script language='javascript'>window.open('', '_self', '');window.close();</script>")
                End If

            End If
        End If
    End Sub

    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function
End Class
