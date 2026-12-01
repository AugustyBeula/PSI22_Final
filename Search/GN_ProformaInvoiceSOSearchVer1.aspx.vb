Imports System.Data
Imports System.Xml
Partial Class Search_GN_ProformaInvoiceSOSearchVer1
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If


        Session("sessionPopUpQuery") = " customerid =" & Request.QueryString("customerid") & " AND Date<=" & Request.QueryString("Date") & " and tm.branchid=" & Session("branchid")

        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm As String


            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_ProformaInvoices"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText

            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim CA05__Item, CA06__Item As String
            Dim IA00__SOID, CA02__SO, CA03__Date, IA04__Item, CA07__Order As Int16
            Dim CA08__BalQty, IA09__SaleOrderDetailID, IA10__uomid, CA11__UOMdesc, IA12__Scale, IA13__TaxID, IA14__TaxPercent, IA15__isService As Int16


            IA00__SOID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__SOID")
            CA02__SO = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__SO NO")
            CA03__Date = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA03__Date")
            IA04__Item = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA04__Item Id")
            CA05__Item = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA05__Part Number")
            CA06__Item = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA06__Item")
            CA07__Order = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA07__Order Qty")
            CA08__BalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA08__BalQty")
            IA09__SaleOrderDetailID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA09__SaleOrderDetailID")
            IA10__uomid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA10__uomid")
            CA11__UOMdesc = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA11__UOM")
            IA12__Scale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA12__Scale")
            IA13__TaxID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__TaxID")
            IA14__TaxPercent = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA14__TaxPercent")
            IA15__isService = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA15__isService")


            For Each row In GVItems.Rows
                'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If


                Dim drUpdate() As DataRow
                drUpdate = dt.Select("Item_DetailId_id='" & row.Cells(IA09__SaleOrderDetailID).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strSplit() As String = row.Cells(CA02__SO).Text.Split("/")
                        If strSplit(1) <> HttpContext.Current.Session("FinYear") Then
                            dr("NO") = row.Cells(CA02__SO).Text
                        Else
                            dr("NO") = strSplit(0)
                        End If

                        dr("ID") = row.Cells(IA00__SOID).Text
                        dr("Item_DetailId") = row.Cells(CA05__Item).Text.Replace("&quot;", """")
                        dr("ItemName") = row.Cells(CA06__Item).Text.Replace("&quot;", """")
                        dr("Item_DetailId_id") = row.Cells(IA09__SaleOrderDetailID).Text
                        'dr("PartNumber") = row.Cells(CA05__Item).Text
                        dr("ItemId") = row.Cells(IA04__Item).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value

                        Dim strparam As String, dbac As New DBAccess.DBAccess
                        Dim strDate As String = Request.QueryString("Date").Substring(1, 11)

                        'Nathan Change for 8-Oct-2008
                        'Dim strId As String() = row.Cells(IA09__SaleOrderDetailID).Text.Split(",")

                        'strparam = dbac.fn_concat("SaleorderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strId(1), 1)
                        strparam = dbac.fn_concat("SaleorderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, row.Cells(IA09__SaleOrderDetailID).Text, 1)
                        strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, strDate, 1)
                        strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                        Dim ds As DataSet

                        ds = dbac.fn_sp_DataSet("sp_00493_S_SOItemsDet", strparam)

                        dr("Rate") = 0
                        dr("FixedRate") = 0
                        dr("IDisPer") = 0
                        dr("CDisPer") = 0
                        dr("SaleRate") = 0
                        dr("Amount") = 0

                        If Not ds Is Nothing Then
                            If ds.Tables(0).Rows.Count > 0 Then
                                If Request.QueryString("IsVat") = "1" Then
                                    'dr("Rate") = CDec(ds.Tables(0).Rows(0)("fixedrate") / (1 + (ds.Tables(0).Rows(0)("TaxPercent") / 100)))
                                    dr("Rate") = CDec(ds.Tables(0).Rows(0)("fixedrate"))
                                Else
                                    Dim ds2 As New DataSet
                                    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("taxid"), 0)
                                    ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                                    If Not ds2 Is Nothing Then
                                        If ds2.Tables("Tax").Rows.Count > 0 Then
                                            'dr("Rate") = CDec(ds.Tables(0).Rows(0)("fixedrate") / (1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100)))
                                            dr("Rate") = CDec(ds.Tables(0).Rows(0)("fixedrate"))
                                        End If
                                    End If
                                End If
                                If ds.Tables(0).Rows(0)("IsSORate") = False And ds.Tables(0).Rows(0)("RateType") = 1 Then

                                    dr("SaleRate") = dr("Rate")
                                    dr("IDisPer") = 0
                                    dr("CDisPer") = 0
                                Else

                                    dr("SaleRate") = dr("Rate") - ((dr("Rate") / 100) * ds.Tables(0).Rows(0)("idisc")) - ((dr("Rate") / 100) * ds.Tables(0).Rows(0)("cdisc"))
                                    dr("IDisPer") = ds.Tables(0).Rows(0)("idisc")
                                    dr("CDisPer") = ds.Tables(0).Rows(0)("cdisc")
                                End If

                                dr("FixedRate") = ds.Tables(0).Rows(0)("fixedrate")
                                dr("Amount") = CDec(dr("SaleRate") * dr("Qty"))
                            End If
                        End If

                        dr("UOM") = row.Cells(CA11__UOMdesc).Text
                        dr("UOMId") = row.Cells(IA10__uomid).Text
                        dr("ProInvDetailID") = 0

                        dr("UOMScale") = row.Cells(IA12__Scale).Text
                        dr("TaxID") = row.Cells(IA13__TaxID).Text
                        dr("TaxPercent") = row.Cells(IA14__TaxPercent).Text
                        dr("AllowDeletion") = 0
                        dr("ICURRENT_AMD") = "I"

                        dr("RateType") = ds.Tables(0).Rows(0)("RateType")

                        dr("PartNumber") = ds.Tables(0).Rows(0)("PartNumber")
                        dr("isService") = row.Cells(IA15__isService).Text
                        dr("Spec") = ds.Tables(0).Rows(0)("ItemDescription")
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("Amount") = drUpdate(0)("salerate") * drUpdate(0)("qty")
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDelete(dt, "Qty", "SessProInvID", "ProInvDetailID", "allowdeletion")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub

End Class
