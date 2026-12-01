Imports System.Data
Imports System.Xml
Partial Class Search_GN_PRDCBillSearch
    Inherits System.Web.UI.Page
    Dim HidGuid As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        If Request.QueryString("RepNoid") <> "" Then
            Session("sessionPopUpQuery") = " tm.supplierid =" & Request.QueryString("supplierid") & " and tm.branchid=" & Session("branchid") & " and  tm.DCPurchaseBillID=" & Request.QueryString("RepNoid")
        Else
            Session("sessionPopUpQuery") = " tm.supplierid =" & Request.QueryString("supplierid") & " and tm.branchid=" & Session("branchid")
        End If
    End Sub

    Sub fnSelectData()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim srfn As New SearchFns()
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm, strSessDtId As String
            Dim inti As Int16 = 0
            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_PurchaseReturn"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            strSessDtId = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDelIdName").InnerText

            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm & "_" & HidGuid), DataTable)

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim intPartNumber, intItem, intItemid, intUOM, intUOMid, intuomscale As Int16
            Dim intpono, intRefno, intpoid, intPODetailid, intrate, intBaseRate, intBaseRate1, intTaxid, intTaxPer, intratetype As Int16
            Dim intBaseBalQty, intBaseBalQty1, intBaseRetQty, intBaseRetQty1, intBaseQty, intBaseQty1, intQty, intRetQty, intBalQty, intBaseUomId, intBaseUOM, intBaseUOM1, intBasescale As Int16

            Dim dblrate As Double

            intpoid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__RepID")
            intpono = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__Rep NO")
            intRefno = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA03__Ref NO")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA06__Part No")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA05__Item Id")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA07__Item")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA09__uomid")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA08__UOM")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA10__Uomscale")
            intQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA11__Qty")
            intrate = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA12__Rate")
            intBaseQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__BaseQty")
            intBaseQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA13__BaseQty")
            intBaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA14__BaseRate")
            intBaseRate1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA14__BaseRate")
            intBaseUomId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA16__BaseUomId")
            intBaseUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA15__BaseUOM")
            intBaseUOM1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA15__BaseUOM")
            intBasescale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA17__Baseuomscale")
            intRetQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA18__RtnQty")
            intBaseRetQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA19__BaseRtnQty")
            intBaseRetQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA19__BaseRtnQty")
            intBalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA21__BalQty")
            intBaseBalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA20__BaseBalQty")
            intBaseBalQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA20__BaseBalQty")
            intPODetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA22__DCPurchaseBillDetailid")
            intTaxPer = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA23__TAx")
            intTaxid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA24__TAxid")
            intratetype = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA25__RateType")

            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    If CType(row.FindControl("txtQty"), HtmlInputText).Value <> "" Then
                        Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    Else
                        Qty = 0
                    End If
                End If


                Dim drUpdate() As DataRow
                'drUpdate = dt.Select("Item_DetailId_id='" & row.Cells(11).Text & "'")
                drUpdate = dt.Select("Item_DetailId_id='" & row.Cells(intPODetailid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strSplit() As String = row.Cells(intpono).Text.Split("/")
                        If strSplit(1) <> HttpContext.Current.Session("FinYEar") Then
                            dr("No") = row.Cells(intpono).Text
                        Else
                            dr("No") = strSplit(0)
                        End If
                        Dim strRefNoSplit() As String = row.Cells(intRefno).Text.Split("/")
                        If strRefNoSplit(1) <> HttpContext.Current.Session("FinYEar") Then
                            dr("RefNo") = row.Cells(intRefno).Text
                        Else
                            dr("RefNo") = strRefNoSplit(0)
                        End If
                        dr("ID") = row.Cells(intpoid).Text
                        dr("Item_DetailId") = row.Cells(intPartNumber).Text
                        dr("Item_DetailId_id") = row.Cells(intPODetailid).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("PurReturnDetailId") = 0
                        dr("Rate") = row.Cells(intrate).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("Amount") = dr("Rate") * dr("Qty")
                        dr("BaseUOMId") = row.Cells(intBaseUomId).Text

                        If CInt(Trim(row.Cells(intBaseUomId).Text)) <> CInt(Trim(row.Cells(intUOMid).Text)) Then
                            If CDbl(Trim(row.Cells(intRetQty).Text)) = 0 Or CDbl(Trim(row.Cells(intBaseRetQty1).Text)) = 0 Then
                                If CDbl(Trim(row.Cells(intQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                    dr("BaseQty") = 0
                                    dr("BaseRate") = 0
                                    dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                Else
                                    dr("BaseQty") = row.Cells(intBaseQty1).Text
                                    dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(intBaseQty1).Text)))
                                    dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                End If
                            ElseIf CDbl(Trim(row.Cells(intBalQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                dr("BaseQty") = 0
                                dr("BaseRate") = 0
                                dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                            Else
                                dr("BaseQty") = row.Cells(intBaseBalQty1).Text
                                dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(intBaseBalQty1).Text)))
                                dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                'End If
                            End If
                        Else
                            dr("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            dr("BaseRate") = row.Cells(intrate).Text
                            dr("BaseUOM") = row.Cells(intUOM).Text
                        End If

                        dr("Uomscale") = row.Cells(intuomscale).Text
                        dr("Baseuomscale") = row.Cells(intBasescale).Text
                        dr("TaxID") = row.Cells(intTaxid).Text
                        dr("TaxPercent") = row.Cells(intTaxPer).Text
                        dr("AllowDeletion") = 0
                        dr("RateType") = row.Cells(intratetype).Text
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    If CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim <> "" Then
                        If CDbl(CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim) <> CDbl(Trim(dt.Rows(inti)("Qty"))) Then
                            drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                            If CInt(Trim(drUpdate(0)("UOMId"))) <> CInt(Trim(drUpdate(0)("BaseUOMID"))) Then
                                If CDbl(Trim(row.Cells(intRetQty).Text)) = 0 Or CDbl(Trim(row.Cells(intBaseRetQty1).Text)) = 0 Then
                                    If CDbl(Trim(row.Cells(intQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                        drUpdate(0)("BaseQty") = 0
                                        drUpdate(0)("BaseRate") = 0
                                    Else
                                        drUpdate(0)("BaseQty") = row.Cells(intBaseQty1).Text
                                        drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(intBaseQty1).Text)))
                                    End If
                                ElseIf CDbl(Trim(row.Cells(intBalQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                    drUpdate(0)("BaseQty") = 0
                                    drUpdate(0)("BaseRate") = 0
                                Else
                                    drUpdate(0)("BaseQty") = row.Cells(intBaseBalQty1).Text
                                    drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(intBaseBalQty1).Text)))
                                End If
                            Else
                                drUpdate(0)("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                                drUpdate(0)("BaseRate") = row.Cells(intrate).Text
                            End If
                        End If
                        If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                            drUpdate(0)("ICURRENT_AMD") = "U"
                        End If
                        inti = inti + 1
                    End If
                End If
                'If (drUpdate.Length >= 1) Then
                '    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                '    drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                '    drUpdate(0)(strCurrentMode) = "U"
                'End If

            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDelete(dt, "Qty", strSessDtId & "_" & HidGuid, "PurReturnDetailId", "AllowDeletion")
            dt.AcceptChanges()
            Session(strSessDtNm & "_" & HidGuid) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub
End Class
