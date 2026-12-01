Imports System.Data
Imports System.Globalization

Partial Class Reports_RP_EInvoceDetail
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strparam As String
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim alSQL As New ArrayList
            Dim alParam As New ArrayList
            Dim alTblNm As New ArrayList
            Dim strParam As String = ""
            Dim SaleID As Int64
            Dim Flag As Integer

            If Not Request.QueryString("SaleID") Is Nothing And Request.QueryString("SaleID") > 0 Then
                SaleID = Request.QueryString("SaleID")
            Else
                SaleID = 0
            End If

            If Not Request.QueryString("Flag") Is Nothing And Request.QueryString("Flag") > 0 Then
                Flag = Request.QueryString("Flag")
            Else
                Flag = 0
            End If

            strParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, SaleID, 0)
            If Flag = 1 Then
                alSQL.Add("USP_00050_S_EInvoice")
            ElseIf Flag = 2 Then
                alSQL.Add("USP_00051_S_ESalesReturn")
            End If
            alParam.Add(strParam)
            alTblNm.Add("Einvoice")

            ds = dbac.fn_sp_DataSetTblNm(alSQL, alParam, alTblNm)

            'If Not ds Is Nothing Then
            '    If ds.Tables.Count > 0 Then
            '        If ds.Tables("Einvoice").Rows.Count > 0 Then
            '            gvEinvoice.DataSource = ds.Tables("Einvoice")
            '            gvEinvoice.DataBind()
            '        End If
            '    End If
            'End If

            'If gvEinvoice.VisibleRowCount > 0 Then
            '    gvexport_EInvoice.WriteXlsToResponse()
            'End If
            Dim txt As String = String.Empty
            Dim Header As String = ""

            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    Header = ds.Tables("Einvoice13").Rows(0)("No")
                    'Build the Text file data.

                    txt += "[" & vbCr & vbLf & "{" & vbCr & vbLf

                    For Each row As DataRow In ds.Tables("Einvoice6").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice6").Columns
                            'Add the Header row for Text file.
                            txt += row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    For Each row As DataRow In ds.Tables("Einvoice").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice").Columns
                            'Add the Header row for Text file.
                            txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    'txt += vbTab & vbTab

                    txt += "}," & vbCr & vbLf

                    For Each row As DataRow In ds.Tables("Einvoice7").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice7").Columns
                            'Add the Header row for Text file.
                            txt += row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    For Each row As DataRow In ds.Tables("Einvoice1").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice1").Columns
                            'Add the Header row for Text file.
                            txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    txt += "}," & vbCr & vbLf

                    For Each row As DataRow In ds.Tables("Einvoice8").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice8").Columns
                            'Add the Header row for Text file.
                            txt += row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    For Each row As DataRow In ds.Tables("Einvoice2").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice2").Columns
                            'Add the Header row for Text file.
                            txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    txt += "}," & vbCr & vbLf

                    For Each row As DataRow In ds.Tables("Einvoice9").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice9").Columns
                            'Add the Header row for Text file.
                            txt += row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    For Each row As DataRow In ds.Tables("Einvoice3").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice3").Columns
                            'Add the Header row for Text file.
                            txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    txt += "}," & vbCr & vbLf

                    For Each row As DataRow In ds.Tables("Einvoice10").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice10").Columns
                            'Add the Header row for Text file.
                            txt += row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next


                    For Each row As DataRow In ds.Tables("Einvoice4").Rows
                        Dim intX As Integer = 0
                        For Each column As DataColumn In ds.Tables("Einvoice4").Columns
                            'Add the Header row for Text file.
                            If intX = 0 Then
                                txt += vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                                intX += 1
                            Else
                                txt += "," & vbCr & vbLf & vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                            End If

                            'txt += vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString() & "," & vbCr & vbLf
                        Next
                    Next

                    txt += vbCr & vbLf & "}," & vbCr & vbLf

                    For Each row As DataRow In ds.Tables("Einvoice11").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice11").Columns
                            'Add the Header row for Text file.
                            txt += row(column.ColumnName).ToString() & vbCr & vbLf
                        Next
                    Next

                    For Each row As DataRow In ds.Tables("Einvoice12").Rows
                        For Each column As DataColumn In ds.Tables("Einvoice12").Columns
                            'Add the Header row for Text file.
                            txt += vbTab & row(column.ColumnName).ToString()
                        Next
                    Next
                    Dim intJ As Integer = 0
                    For Each row As DataRow In ds.Tables("Einvoice5").Rows
                        If intJ = 0 Then
                            txt += "{" & vbCr & vbLf
                            intJ += 1
                        Else
                            txt += "," & vbCr & vbLf & vbTab & vbTab & "{" & vbCr & vbLf
                        End If

                        Dim intK As Integer = 0
                        For Each column As DataColumn In ds.Tables("Einvoice5").Columns
                            'Add the Header row for Text file.

                            If intK = 0 Then
                                txt += vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                                intK += 1
                            Else
                                txt += "," & vbCr & vbLf & vbTab & vbTab & column.ColumnName & ":" & row(column.ColumnName).ToString()
                            End If

                        Next
                        txt += vbCr & vbLf & vbTab & vbTab & "}" & vbCr & vbLf
                    Next

                    txt += vbTab & vbTab & "]" & vbCr & vbLf & vbTab & "}" & vbCr & vbLf & "]"

                End If
            End If

            'Download the Text file.
            Response.Clear()
            Response.Buffer = True
            Response.AddHeader("content-disposition", "attachment;filename=" + Header + ".json")
            Response.Charset = ""
            Response.ContentType = "application/text"
            Response.Output.Write(txt)
            Response.Flush()
            Response.End()

        Catch ex As Exception

        End Try
    End Sub
End Class
