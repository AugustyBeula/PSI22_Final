Imports System.Data
Imports System.Data.DataSet
Imports System.Data.DataTable
Imports System.Globalization
Partial Class Reports_RP_ConvertToExcel
    Inherits System.Web.UI.Page
    Dim ds As New DataTable
    Dim Value As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Request.QueryString("flag") Is Nothing Then

                If Request.QueryString("flag") = 1 Then

                    ds = CType(Session("InputVatStatus"), DataTable)

                    Dim AssVal As Decimal
                    Dim VAmount As Decimal
                    Dim AssAmount As String
                    Dim Vatamount As String
                    Dim HiIn As CultureInfo = New CultureInfo("hi-In")

                    For inti As Integer = 0 To ds.Rows.Count - 1

                        AssVal = ds.Rows(inti)("Ass Val")
                        VAmount = ds.Rows(inti)("VAT Amount")
                        Dim Pre As Int16
                        Pre = AssVal.ToString.IndexOf(".") + 1
                        If AssVal.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                            AssAmount = String.Format(HiIn, "{0:#,#.#0;;""}", AssVal)
                        Else
                            AssAmount = String.Format(HiIn, "{0:#,#.##;;""}", AssVal)
                        End If
                        ds.Rows(inti)("Ass Val") = AssAmount

                        Dim Pre1 As Int16
                        Pre1 = VAmount.ToString.IndexOf(".") + 1
                        If VAmount.ToString.Substring(Pre1) = "00" Or Pre = 0 Then
                            Vatamount = String.Format(HiIn, "{0:#,#.#0;;""}", VAmount)
                        Else
                            Vatamount = String.Format(HiIn, "{0:#,#.##;;""}", VAmount)
                        End If
                        ds.Rows(inti)("VAT Amount") = Vatamount

                    Next

                    ds.AcceptChanges()

                ElseIf Request.QueryString("flag") = 2 Then
                    ds = CType(Session("OutputVatStatus"), DataTable)
                    Dim AssVal As Decimal
                    Dim VAmount As Decimal
                    Dim AssAmount As String
                    Dim Vatamount As String
                    Dim HiIn As CultureInfo = New CultureInfo("hi-In")

                    For inti As Integer = 0 To ds.Rows.Count - 1

                        AssVal = ds.Rows(inti)("AssVal")
                        VAmount = ds.Rows(inti)("VATAmount")
                        Dim Pre As Int16
                        Pre = AssVal.ToString.IndexOf(".") + 1
                        If AssVal.ToString.Substring(Pre) = "00" Or Pre = 0 Then
                            AssAmount = String.Format(HiIn, "{0:#,#.#0;;""}", AssVal)
                        Else
                            AssAmount = String.Format(HiIn, "{0:#,#.##;;""}", AssVal)
                        End If
                        ds.Rows(inti)("AssVal") = AssAmount

                        Dim Pre1 As Int16
                        Pre1 = VAmount.ToString.IndexOf(".") + 1
                        If VAmount.ToString.Substring(Pre1) = "00" Or Pre = 0 Then
                            Vatamount = String.Format(HiIn, "{0:#,#.#0;;""}", VAmount)
                        Else
                            Vatamount = String.Format(HiIn, "{0:#,#.##;;""}", VAmount)
                        End If
                        ds.Rows(inti)("VATAmount") = Vatamount

                    Next

                    ds.AcceptChanges()

                End If

                If Not ds Is Nothing Then
                    gvwConvertExcel.DataSource = ds
                    gvwConvertExcel.DataBind()
                End If

                Session.Remove("InputVatStatus")


                Response.Clear()
                Response.Buffer = True
                'Response.Charset = "UTF-8" 
                If Request.QueryString("flag") = 1 Then
                    Response.AppendHeader("Content-Disposition", "attachment;filename=TaxReport(Input).xls")
                ElseIf Request.QueryString("flag") = 2 Then
                    Response.AppendHeader("Content-Disposition", "attachment;filename=TaxReport(OutPut).xls")
                End If
                Response.ContentEncoding = System.Text.Encoding.GetEncoding("UTF-8")
                Response.ContentType = "application/ms-excel"
                Me.EnableViewState = False
                Dim myCItrad As New System.Globalization.CultureInfo("EN-US", True)
                Dim oStringWriter As New System.IO.StringWriter(myCItrad)
                Dim oHtmlTextWriter As New System.Web.UI.HtmlTextWriter(oStringWriter)
                gvwConvertExcel.RenderControl(oHtmlTextWriter)
                Response.Write(oStringWriter.ToString())
            End If

        Catch ex As Exception
            Response.Write(ex.Message)
        End Try
    End Sub
End Class
