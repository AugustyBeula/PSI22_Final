Imports Microsoft.VisualBasic
Imports System.Data
Public Class SearchFns
    Function GetGridViewColumnIndex(ByVal Columns As DataControlFieldCollection, ByVal DataColumnName As String) As Integer
        Dim columnIndex As Integer = -1
        For Each field As DataControlField In Columns
            If TypeOf field Is System.Web.UI.WebControls.BoundField Then
                If CType(field, BoundField).DataField.ToLower = DataColumnName.ToLower Then
                    columnIndex = Columns.IndexOf(field)
                End If
            End If
        Next
        Return columnIndex
    End Function
    Public Sub sb_DataTblDelete(ByRef dt As DataTable, ByVal qtyNm As String, ByVal sessDelid As String, ByVal strpk As String, ByVal delflagnm As String)
        Try
            Dim strCurrentMode As String = "ICURRENT_AMD='X'"
            Dim i As Int16
            If (dt.Rows.Count >= 1) Then
                Dim arlist As New ArrayList
                For i = 0 To dt.Rows.Count - 1
                    If (Not IsDBNull(dt.Rows(i)(qtyNm))) Then
                        If (CDbl(dt.Rows(i)(qtyNm)) = 0) Then 'allowdeletion
                            If (dt.Rows(i)(delflagnm) = 0) Then
                                arlist.Add(i)
                                If (dt.Rows(i)("ICURRENT_AMD").ToString.ToLower = "n" Or dt.Rows(i)("ICURRENT_AMD").ToString.ToLower = "u") Then
                                    HttpContext.Current.Session(sessDelid) = dt.Rows(i)(strpk) & ","
                                End If
                            End If
                        End If
                    End If
                Next
                If (arlist.Count > 0) Then
                    For i = 0 To arlist.Count - 1
                        dt.Rows(arlist(i)).Delete()
                    Next
                End If
            End If
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                        dt.Rows(delIndex).Delete()
                    Next
                End If
                dt.AcceptChanges()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub sb_DataTblDeleteNODEL(ByRef dt As DataTable, ByVal qtyNm As String, ByVal sessDelid As String, ByVal strpk As String)
        Try
            Dim strCurrentMode As String = "ICURRENT_AMD='X'"
            Dim i As Int16
            If (dt.Rows.Count >= 1) Then
                Dim arlist As New ArrayList
                For i = 0 To dt.Rows.Count - 1
                    If (Not IsDBNull(dt.Rows(i)(qtyNm))) Then
                        If (CDbl(dt.Rows(i)(qtyNm)) = 0) Then 'allowdeletion
                            arlist.Add(i)
                            If (dt.Rows(i)("ICURRENT_AMD").ToString.ToLower = "n" Or dt.Rows(i)("ICURRENT_AMD").ToString.ToLower = "u") Then
                                HttpContext.Current.Session(sessDelid) = dt.Rows(i)(strpk) & ","
                            End If
                        End If
                    End If
                Next
                If (arlist.Count > 0) Then
                    For i = 0 To arlist.Count - 1
                        dt.Rows(arlist(i)).Delete()
                    Next
                End If
            End If
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                        dt.Rows(delIndex).Delete()
                    Next
                End If
                dt.AcceptChanges()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub sb_DataTblFilter(ByRef dt As DataTable, ByVal qtyNm As String)
        Try
            Dim strCurrentMode As String = "ICURRENT_AMD='X'"
            Dim i As Int16
            If (dt.Rows.Count >= 1) Then

                Dim arlist As New ArrayList
                For i = 0 To dt.Rows.Count - 1
                    If (Not IsDBNull(dt.Rows(i)(qtyNm))) Then
                        If (CDbl(dt.Rows(i)(qtyNm)) = 0) Then
                            arlist.Add(i)
                        End If
                    End If
                Next
                If (arlist.Count > 0) Then
                    For i = 0 To arlist.Count - 1
                        dt.Rows(arlist(i)).Delete()
                    Next
                End If
            End If
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                        dt.Rows(delIndex).Delete()
                    Next
                End If
                dt.AcceptChanges()
            End If
        Catch ex As Exception

        End Try
    End Sub
     
    Public Sub sb_DataTblFilters(ByRef dt As DataTable, ByVal qtyNm As String, ByVal strPriKeyCol As String)
        Try
            Dim strCurrentMode As String = "ICURRENT_AMD='X'"
            Dim i As Int16
            If (dt.Rows.Count >= 1) Then

                Dim arlist As New ArrayList
                For i = 0 To dt.Rows.Count - 1
                    If (Not IsDBNull(dt.Rows(i)(qtyNm))) Then
                        If (CDbl(dt.Rows(i)(qtyNm)) = 0) Then
                            arlist.Add(i)
                        End If
                    End If
                Next
                If (arlist.Count > 0) Then
                    For i = 0 To arlist.Count - 1
                        dt.Rows(arlist(i)).Delete()
                    Next
                End If
            End If
            dt.AcceptChanges()
            If (dt.Rows.Count > 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                        dt.Rows(delIndex).Delete()
                    Next
                End If
                dt.AcceptChanges()
            End If
            If (dt.Rows.Count = 0) Then
                Dim newRow As DataRow = dt.NewRow()
                dt.Rows.Add(newRow)
                dt.AcceptChanges()
                dt.Rows(0)(strCurrentMode) = "X"
                dt.Rows(0)(strPriKeyCol) = "0"
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class
