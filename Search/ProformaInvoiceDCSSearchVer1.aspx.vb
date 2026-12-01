Imports System.Data
Imports System.Xml
Partial Class Search_ProformaInvoiceDCSSearchVer1
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Session("sessionPopUpQuery") = " customerid =" & Request.QueryString("customerid") & " And Date<=" & Request.QueryString("Date") & " and tm.branchid=" & Session("branchid")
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
            Dim dcid, dcno, dcDate, Itemid, Itemcode, Item, delivered, BalQty As Int16
            Dim DCSaleDetailID, uomid, UOMdesc, Scale, TaxID, TaxPercent, isservice As Int16

            dcid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__DCID")
            dcno = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__DC NO")
            dcDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA03__Date")
            Itemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA04__Item Id")
            Itemcode = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA05__Part Number")
            Item = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA06__Item")
            delivered = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA07__Delivered Qty")
            BalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA09__BalQty")
            DCSaleDetailID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA10__DCSaleDetailID")
            uomid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA11__uomid")
            UOMdesc = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA12__UOMdesc")
            Scale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__Scale")
            TaxID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA14__TaxID")
            TaxPercent = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA15__TaxPercent")
            isservice = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA19__isService")


            For Each row In GVItems.Rows
                'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If


                Dim drUpdate() As DataRow
                drUpdate = dt.Select("Item_DetailId_id='" & row.Cells(DCSaleDetailID).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strSplit() As String = row.Cells(dcno).Text.Split("/")
                        If strSplit(1) <> HttpContext.Current.Session("FinYear") Then
                            dr("NO") = row.Cells(dcno).Text
                        Else
                            dr("NO") = strSplit(0)
                        End If

                        dr("ID") = row.Cells(dcid).Text
                        dr("Item_DetailId") = row.Cells(Itemcode).Text.Replace("&quot;", """")
                        dr("ItemName") = row.Cells(Item).Text.Replace("&quot;", """")
                        dr("Item_DetailId_id") = row.Cells(DCSaleDetailID).Text
                        dr("PartNumber") = row.Cells(Itemcode).Text.Replace("&quot;", """")
                        dr("ItemId") = row.Cells(Itemid).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value

                        Dim strparam As String, dbac As New DBAccess.DBAccess
                        'Nathan Change for 8-Oct-2008
                        'Dim strId As String() = row.Cells(DCSaleDetailID).Text.Split(",")

                        'strparam = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strId(1), 1)
                        strparam = dbac.fn_concat("DCSaleDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, row.Cells(DCSaleDetailID).Text, 1)
                        strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                        Dim ds As DataSet

                        ds = dbac.fn_sp_DataSet("sp_00487_S_DCItemsDet", strparam)

                        dr("Rate") = 0
                        dr("FixedRate") = 0
                        dr("IDisPer") = 0
                        dr("CDisPer") = 0
                        dr("SaleRate") = 0
                        dr("Amount") = 0

                        If Not ds Is Nothing Then
                            If ds.Tables(0).Rows.Count > 0 Then
                                If Request.QueryString("IsVat") = "1" Then
                                    'dr("Rate") = CDec(ds.Tables(0).Rows(0)("itemrate") / CDbl((1 + (ds.Tables(0).Rows(0)("TaxPercent") / 100))))
                                    dr("Rate") = CDec(ds.Tables(0).Rows(0)("itemrate"))
                                Else
                                    Dim ds2 As New DataSet
                                    Dim strparam2 As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("taxid"), 0)
                                    ds2 = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam2, "Tax")
                                    If Not ds2 Is Nothing Then
                                        If ds2.Tables("Tax").Rows.Count > 0 Then
                                            'dr("Rate") = CDec(ds.Tables(0).Rows(0)("itemrate") / CDbl((1 + (ds2.Tables("Tax").Rows(0)("Tax") / 100))))
                                            dr("Rate") = CDec(ds.Tables(0).Rows(0)("itemrate"))
                                        End If
                                    End If
                                End If

                                dr("SaleRate") = CDec(dr("Rate") - ((dr("Rate") / 100) * ds.Tables(0).Rows(0)("idisc")) - ((dr("Rate") / 100) * ds.Tables(0).Rows(0)("cdisc")))
                                dr("IDisPer") = ds.Tables(0).Rows(0)("idisc")
                                dr("CDisPer") = ds.Tables(0).Rows(0)("cdisc")
                                dr("FixedRate") = ds.Tables(0).Rows(0)("itemrate")
                                dr("Amount") = CDec(dr("SaleRate") * dr("Qty"))
                            End If
                        End If

                        dr("UOM") = row.Cells(UOMdesc).Text
                        dr("UOMId") = row.Cells(uomid).Text
                        dr("ProInvDetailID") = 0

                        dr("UOMScale") = row.Cells(Scale).Text
                        dr("TaxID") = row.Cells(TaxID).Text
                        dr("TaxPercent") = row.Cells(TaxPercent).Text
                        dr("AllowDeletion") = 0
                        dr("ICURRENT_AMD") = "I"
                        dr("RateType") = 0
                        dr("isservice") = row.Cells(isservice).Text
                        dr("Spec") = ds.Tables(0).Rows(0)("ItemDescription")
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("Amount") = CDec(drUpdate(0)("salerate") * drUpdate(0)("qty"))
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            srfn.sb_DataTblDelete(dt, "Qty", "SessPurReceiptID", "PurReceiptDetailId", "allowdeletion")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub

End Class
