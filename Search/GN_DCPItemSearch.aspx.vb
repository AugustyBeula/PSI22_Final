Imports System.Data
Partial Class Search_GN_DCPItemSearch
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim dbac As New DBAccess.DBAccess
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
            Dim strSessDtNm As String = "SessDC" ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "dcpurDetailId" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim inti As Int16
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intRateType, intItem, intItemid, intSaleRate, intPurchaseRate, intStockRate, intQty, intUOM, intUOMid, intuomscale As Int16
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
            intRateType = srfn.GetGridViewColumnIndex(GVItems.Columns, "PurchaseRateType")

            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    If CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim <> "" Then
                        Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    Else
                        Qty = 0
                    End If
                Else
                    Qty = 0
                End If
                Dim ds As New DataSet
                Dim strParam As String = ""
                Dim arTblName As New ArrayList
                'This Procedure USP_10441_S_POPopUpItemDet ref all Item Search PopUp(purchase) in direct mode Ramakrishnan 17-Sep-2011
                strParam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, row.Cells(intItemid).Text, 0)
                ds = dbac.fn_sp_DataSetTblNm("USP_10441_S_POPopUpItemDet", strParam, "Uoms")

                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId=" & row.Cells(intItemid).Text)
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        'PONo'POID'POItem_PODetailId'POItem_PODetailId_Id
                        'PartNumber'ItemId'ItemName'DCPurDetailId
                        'UOM'Qty'Rate'UOMId'uomscale
                        'Amount'BaseQty'BaseRate'BaseUOM'BaseUOMID'Baseuomscale
                        'DelFlg'RateType

                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("poitem_podetailid") = row.Cells(intPartNumber).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("dcpurdetailid") = 0
                        dr("pono") = 0
                        dr("poid") = 0
                        dr("poitem_podetailid_id") = "0,0"
                        dr("Rate") = row.Cells(intPurchaseRate).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("amount") = dr("Rate") * dr("Qty")

                        'Ramakrishnan by MultiUom Related 17-Sep-2011
                        dr("UOM") = ds.Tables("Uoms").Rows(0)("UOM")
                        dr("UOMId") = ds.Tables("Uoms").Rows(0)("UomId")
                        dr("uomscale") = ds.Tables("Uoms").Rows(0)("Uomscale")
                        dr("BaseUOM") = ds.Tables("Uoms").Rows(0)("BaseUom")
                        dr("BaseUOMID") = ds.Tables("Uoms").Rows(0)("BaseUomId")
                        dr("Baseuomscale") = ds.Tables("Uoms").Rows(0)("Baseuomscale")

                        If CDbl(dr("BaseUOMID")) <> CDbl(dr("UOMId")) Then
                            dr("BaseQty") = 0
                            dr("BaseRate") = 0
                        Else
                            dr("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            dr("BaseRate") = row.Cells(intPurchaseRate).Text
                        End If

                        dr("delflg") = "0"
                        dr("RateType") = row.Cells(intRateType).Text
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    'If CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim <> "" Then
                    '    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    'End If
                    'drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                    'If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                    '    drUpdate(0)("ICURRENT_AMD") = "U"
                    'End If
                    If CDbl(CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim) <> CDbl(Trim(dt.Rows(inti)("Qty"))) Then
                        drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                        'Ramakrishnan by MultiUom Related in UpdateMode 17-Sep-2011

                        If (drUpdate(0)("UOMId") = drUpdate(0)("BaseUOMID")) Then
                            drUpdate(0)("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        ElseIf CDbl(Trim(dt.Rows(inti)("Qty"))) = CDbl(Trim(drUpdate(0)("Qty"))) Then
                            drUpdate(0)("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        Else
                            drUpdate(0)("BaseQty") = 0
                            drUpdate(0)("BaseRate") = 0
                        End If
                        If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                            drUpdate(0)("ICURRENT_AMD") = "U"
                        End If
                        inti = inti + 1
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDelete(dt, "Qty", "SessDCID", "dcPurDetailId", "delflg")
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
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub

End Class
