Imports System.Data
Partial Class Search_GN_AdhocStockIN
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub


    Sub fnSelectData()
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim strSessDtNm As String = "SessAdhocStockIN" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "AdhocStockINDetailID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intPurchaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
            intSaleRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "salerate")
            intStockRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockrate")
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")

            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("Item") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("AdhocStockINDetailID") = 0
                        dr("Rate") = 0
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("amount") = dr("Rate") * dr("Qty")
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("DueDate") = dbac.fn_LocalDt(HttpContext.Current.Session("offset"))
                        dr("AdhocStockOutID") = "0"
                        dr("AdhocStockOutDetailID") = "0"
                        dr("allowdeletion") = "0"
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    'bharathi 
                    'If (CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then

                    '    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "u") Then
                    '        HttpContext.Current.Session("SessPOID") = HttpContext.Current.Session("SessPOID") & drUpdate(0)("PODetailId") & ","
                    '    End If
                    '    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "u" Or drUpdate(0)(strCurrentMode).ToString.ToLower = "n" Or drUpdate(0)(strCurrentMode).ToString.ToLower = "i") Then
                    '        Dim delIndex As Int16 = dt.Rows.IndexOf(drUpdate(0))
                    '        dt.Rows(delIndex).Delete()
                    '        dt.AcceptChanges()
                    '    End If
                    '    '   End If
                    'Else
                    'bharathi 

                    'working
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "n") Then
                        drUpdate(0)(strCurrentMode) = "U"
                    End If
                    'working

                    'bharathi 
                    '   End If
                    'bharathi 
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")

            srfn.sb_DataTblDelete(dt, "Qty", "SessAdhocStockINID", "AdhocStockINDetailID", "allowdeletion")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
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
End Class
