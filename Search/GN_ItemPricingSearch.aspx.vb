Imports System.Data
Partial Class Search_GN_ItemPricingSearch
    Inherits System.Web.UI.Page
    Shared strPurRight, strSalRight, strStockRight As String
    Dim HIDID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            strPurRight = Request.QueryString("PR")
            strSalRight = Request.QueryString("SR")
            strStockRight = Request.QueryString("StkRate")
            HIDID = Request.QueryString("GUID")
        End If
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        AddHandler GRID.SelectGroupData, AddressOf Me.fnSelectGroupData
    End Sub
    Sub fnSelectGroupData(ByVal productgroup As String)
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        HIDID = Request.QueryString("GUID")
        Try
            Dim strSessDtNm As String = "SessItem" + "_" + HIDID ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "ItemRateID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText

            Dim hidQuery As New HiddenField
            hidQuery = CType(Me.GRID.FindControl("hidQuery"), HiddenField)

            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
 
            Dim dsItem As New DataSet
            Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess
            Dim strparam As String = ""
            'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Request.QueryString("dt"), 1)
            'strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, productgroup, 0)
            'dsItem = dbac.fn_sp_DataSet("SP_00158_itemPricGroup", strparam)

            dsItem = dbac.fn_SQL_DataSet(hidQuery.Value)


            dt.Rows.Clear()
            Dim i As Int16
            If (Not dsItem Is Nothing) Then
                For i = 0 To dsItem.Tables(0).Rows.Count - 1
                    Dim drUpdate() As DataRow
                    drUpdate = dt.Select("ItemId='" & dsItem.Tables(0).Rows(i)("ItemId") & "'")
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = dsItem.Tables(0).Rows(i)("code")
                        dr("ItemName") = dsItem.Tables(0).Rows(i)("Name")
                        dr("ItemId") = dsItem.Tables(0).Rows(i)("itemid")
                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("ItemRateID"))) Then
                            dr("ItemRateID") = dsItem.Tables(0).Rows(i)("ItemRateID")
                        Else
                            dr("ItemRateID") = 0
                        End If
                        If strPurRight = 1 Then
                            If (Not IsDBNull(dsItem.Tables(0).Rows(i)("purchaserate"))) Then
                                dr("LastPurchaseRate") = dsItem.Tables(0).Rows(i)("purchaserate")
                            Else
                                dr("LastPurchaseRate") = ""
                            End If

                            If (Not IsDBNull(dsItem.Tables(0).Rows(i)("purchaseDate"))) Then
                                dr("purSetON") = dsItem.Tables(0).Rows(i)("purchaseDate")
                            Else
                                dr("purSetON") = ""
                            End If
                            dr("PurNewRate") = ""
                            dr("PurNewRateflag") = 0
                        Else
                            dr("LastPurchaseRate") = ""
                            dr("purSetON") = ""
                            dr("PurNewRate") = ""
                            dr("PurNewRateflag") = 0
                        End If
                    If strSalRight = 1 Then
                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("salerate"))) Then
                            dr("LastSalesRate") = dsItem.Tables(0).Rows(i)("salerate")
                        Else
                            dr("LastSalesRate") = ""
                        End If
                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("saleDate"))) Then
                            dr("salSetON") = dsItem.Tables(0).Rows(i)("saleDate")
                        Else
                            dr("salSetON") = ""
                        End If
                        dr("SalNewRate") = ""
                            dr("SalNewRateflag") = 0
                    Else
                        dr("LastSalesRate") = ""
                        dr("salSetON") = ""
                        dr("SalNewRate") = ""
                        dr("SalNewRateflag") = 0
                    End If
                    If strStockRight = 1 Then
                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("stockrate"))) Then
                            dr("LastStockRate") = dsItem.Tables(0).Rows(i)("stockrate")
                        Else
                            dr("LastStockRate") = ""
                        End If

                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("stockDate"))) Then
                            dr("StockSetON") = dsItem.Tables(0).Rows(i)("stockDate")
                        Else
                            dr("StockSetON") = ""
                        End If
                        dr("StockNewRate") = ""
                            dr("StockNewRateflag") = 0
                    Else
                        dr("LastStockRate") = ""
                        dr("StockSetON") = ""
                        dr("StockNewRate") = ""
                        dr("StockNewRateflag") = 0
                        End If
                    dr("BranchID") = Session("branchid")
                    dr(strCurrentMode) = "I"
                    dt.Rows.Add(dr)
                    End If
                Next
            End If
            dt.AcceptChanges() 
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")
                If (drDel.Length >= 1) Then
                    drDel(0).Delete()
                End If
            End If
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
    Sub fnSelectData()
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        HIDID = Request.QueryString("GUID")
        Try
            Dim strSessDtNm As String = "SessItem" + "_" + HIDID  ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "ItemRateID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intItem, intItemid, intQty, intUOM, intUOMid, intuomscale, intItemRateID As Int16
            Dim intPurchaseDate, intSaleDate, intStockDate As String
            Dim intSaleRate, intPurchaseRate, intStockRate As String

            intItemRateID = srfn.GetGridViewColumnIndex(GVItems.Columns, "ItemRateID")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "Code")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "itemid")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intPurchaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "purchaserate")
            intPurchaseDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "purchaseDate")
            intSaleRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "salerate")
            intSaleDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "saleDate")
            intStockRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockrate")
            intStockDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "stockDate")
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "Qty")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "scale")
            '  dt.Rows.Clear()
            For Each row In GVItems.Rows
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        If (row.Cells(intItemRateID).Text) > 0 Then
                            dr("ItemRateID") = row.Cells(intItemRateID).Text
                        Else
                            dr("ItemRateID") = 0
                        End If
                        If strPurRight = 1 Then

                            If row.Cells(intPurchaseRate).Text.Trim = "&nbsp;" Then
                                dr("LastPurchaseRate") = ""
                            Else
                                dr("LastPurchaseRate") = row.Cells(intPurchaseRate).Text
                            End If

                            If (row.Cells(intPurchaseDate).Text.Trim <> "" And row.Cells(intPurchaseDate).Text.Trim <> "&nbsp;") Then
                                dr("purSetON") = row.Cells(intPurchaseDate).Text
                            Else
                                dr("purSetON") = ""
                            End If
                            dr("PurNewRate") = ""
                            dr("PurNewRateflag") = 0
                        Else
                            dr("LastPurchaseRate") = ""
                            dr("purSetON") = ""
                            dr("PurNewRate") = ""
                            dr("PurNewRateflag") = 0
                        End If
                        If strSalRight = 1 Then
                            If row.Cells(intSaleRate).Text.Trim = "&nbsp;" Then
                                dr("LastSalesRate") = ""
                            Else
                                dr("LastSalesRate") = row.Cells(intSaleRate).Text
                            End If

                            If (row.Cells(intSaleDate).Text.Trim <> "" And row.Cells(intSaleDate).Text.Trim <> "&nbsp;") Then
                                dr("salSetON") = row.Cells(intSaleDate).Text
                            Else
                                dr("salSetON") = ""
                            End If
                            dr("SalNewRate") = ""
                            dr("SalNewRateflag") = 0
                        Else
                            dr("LastSalesRate") = ""
                            dr("salSetON") = ""
                            dr("SalNewRate") = ""
                            dr("SalNewRateflag") = 0
                        End If
                        If strStockRight = 1 Then
                            If row.Cells(intStockRate).Text.Trim = "&nbsp;" Then
                                dr("LastStockRate") = ""
                            Else
                                dr("LastStockRate") = row.Cells(intStockRate).Text
                            End If

                            If (row.Cells(intStockDate).Text.Trim <> "" And row.Cells(intStockDate).Text.Trim <> "&nbsp;") Then
                                dr("StockSetON") = row.Cells(intStockDate).Text
                            Else
                                dr("StockSetON") = ""
                            End If
                            dr("StockNewRate") = ""
                            dr("StockNewRateflag") = 0
                        Else
                            dr("LastStockRate") = ""
                            dr("StockSetON") = ""
                            dr("StockNewRate") = ""
                            dr("StockNewRateflag") = 0
                        End If
                        dr("BranchID") = Session("branchid")
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                        'Else
                        '    If (drUpdate.Length >= 1) Then
                        '        drUpdate(0).Delete()
                        '        dt.AcceptChanges()
                        '    End If
                    End If
                End If
            Next
            dt.AcceptChanges()

            For Each row In GVItems.Rows
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked = False) Then
                    If (drUpdate.Length >= 1) Then
                        drUpdate(0).Delete()
                        dt.AcceptChanges()
                    End If
                End If
            Next
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")
                If (drDel.Length >= 1) Then
                    drDel(0).Delete()
                End If
            End If
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
End Class
