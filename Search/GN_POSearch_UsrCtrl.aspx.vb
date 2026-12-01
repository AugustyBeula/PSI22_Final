Imports System.Data
Partial Class Search_GN_POSearch_UsrCtrl
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"


    Sub fnSelectData()
        Try

            Dim strSessDtNm As String = "SessDc" 'Request.QueryString("DtNm")

            Dim Qty As Double = 0
            Dim txt As New HtmlInputText

            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim dbitem As DataGridItem
            Dim dbgrid As New DataGrid
            dbgrid = Me.GRID.FindControl("dbGrid")

            'Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
            'intPartNumber = GetGridViewColumnIndex(dbgrid.Columns, "Code")
            'intItemid = GetGridViewColumnIndex(dbgrid.Columns, "itemid")
            'intItem = GetGridViewColumnIndex(dbgrid.Columns, "Name")
            'intPurchaseRate = GetGridViewColumnIndex(dbgrid.Columns, "purchaserate")
            'intSaleRate = GetGridViewColumnIndex(dbgrid.Columns, "salerate")
            'intStockRate = GetGridViewColumnIndex(dbgrid.Columns, "stockrate")
            'intQty = GetGridViewColumnIndex(dbgrid.Columns, "Qty")
            'intUOM = GetGridViewColumnIndex(dbgrid.Columns, "UOM")
            'intUOMid = GetGridViewColumnIndex(dbgrid.Columns, "uomid")
            'intuomscale = GetGridViewColumnIndex(dbgrid.Columns, "scale")


            For Each dbitem In DbGrid.Items
                Qty = CType(dbitem.FindControl("txtQty"), HtmlInputText).Value
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("POItem_PODetailId_Id='" & dbitem.Cells(11).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()

                        dr("PONo") = dbitem.DataItem("IA00__POID") 'Cells(2).Text
                        dr("POID") = dbitem.Cells(0).Text

                        dr("POItem_PODetailId") = dbitem.Cells(6).Text
                        dr("POItem_PODetailId_Id") = dbitem.Cells(11).Text
                        dr("PartNumber") = dbitem.Cells(5).Text
                        dr("ItemId") = dbitem.Cells(4).Text
                        dr("Rate") = 1
                        dr("Qty") = CType(dbitem.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = dbitem.Cells(13).Text
                        dr("UOMId") = dbitem.Cells(12).Text
                        dr("DCPurDetailId") = 0
                        dr("Amount") = dr("Rate") * dr("Qty")
                        dr("EnterableQty") = dbitem.Cells(10).Text
                        dr("Scale") = dbitem.Cells(14).Text
                        dr("CurrentQty") = CType(dbitem.FindControl("txtQty"), HtmlInputText).Value
                        dr("DelFlg") = 0
                        dt.Rows.Add(dr)
                    Else
                        If (drUpdate.Length >= 1) Then
                            drUpdate(0)("Qty") = CType(dbitem.FindControl("txtQty"), HtmlInputText).Value
                            drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                        End If
                    End If
                End If
            Next
            dt.AcceptChanges()

            Dim i As Int16
            If (dt.Rows.Count > 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                        dt.Rows(delIndex).Delete()
                    Next
                End If
            End If
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub
   
    Function GetGridViewColumnIndex(ByVal Columns As DataControlFieldCollection, ByVal DataColumnName As String) As Integer
        Dim columnIndex As Integer = -1
        For Each field As DataControlField In Columns
            If TypeOf field Is System.Web.UI.WebControls.BoundField Then
                If CType(field, BoundField).DataField = DataColumnName Then
                    columnIndex = Columns.IndexOf(field)
                End If
            End If
        Next
        Return columnIndex
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
End Class
