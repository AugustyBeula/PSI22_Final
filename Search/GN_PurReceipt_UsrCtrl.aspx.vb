Imports System.Data
Imports System.Xml
Partial Class Search_GN_PurReceipt_UsrCtrl
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim HidGuid As String

    Sub fnSelectData()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim srfn As New SearchFns()
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm, strSessDtId As String
            HidGuid = Request.QueryString("GUID")

            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_PurchaseReceipt" 'Request.QueryString("tgnm")
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            strSessDtId = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDelIdName").InnerText

            '   strSessDtNm = "SessPurReceipt" 'Request.QueryString("DtNm")
            Dim Qty As Double = 0
            Dim dblQty As Double = 0
            Dim RecevQty As Double = 0
            Dim BaseRecQty As Double = 0
            Dim BaseRecQty1 As Double = 0
            Dim BalQty As Double = 0
            Dim BaseBalQty As Double = 0
            Dim BaseBalQty1 As Double = 0
            Dim dblBaseQty1 As Double = 0
            Dim dblBaseQty As Double = 0
            Dim inti As Int16 = 0
            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm & "_" & HidGuid), DataTable)

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")

            Dim intPartNumber, intItemid, intUOM, intUOMid, intuomscale As Int16
            Dim intItem, intpono, intpoid, intPODetailid, intTaxid, intTaxPer, intRate, intRateType As Int16
            Dim intBaseRate, intBaseRate1, intBaseUomId, intBaseUom, intBaseUom1, intBaseuomscale As Int16

            intpoid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__POID")
            intpono = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__PO NO")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA05__Part No")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA04__Item Id")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA06__Item")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA07__uomid")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA08__UOM")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA09__Uomscale")
            dblQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA10__Qty")
            intRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA11__Rate")

            dblBaseQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA12__BaseQty")
            dblBaseQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA12__BaseQty")
            intBaseRate1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA13__BaseRate")
            intBaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__BaseRate")

            intBaseUomId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA14__BaseUomId")
            intBaseUom = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA15__BaseUom")
            intBaseUom1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA15__BaseUom")
            intBaseuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA16__BaseUomscale")

            RecevQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA17__RecQty")
            BaseRecQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA18__BaseRecQty")
            BaseRecQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA18__BaseRecQty")

            BalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA20__BalQty")
            BaseBalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA19__BaseBalQty")
            BaseBalQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA19__BaseBalQty")


            intPODetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA21__purchAseorderdetailid")
            intTaxid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA22__TaxID")
            intTaxPer = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA23__TaxPre")
            intRateType = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA24__RateType")


            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If

                Dim drUpdate() As DataRow
                drUpdate = dt.Select("POItem_PODetailId_id='" & row.Cells(intPODetailid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strsplit() As String = row.Cells(intpono).Text.Split("/")
                        If strsplit(1) <> HttpContext.Current.Session("FinYear") Then
                            dr("PONo") = row.Cells(intpono).Text
                        Else
                            dr("PONo") = strsplit(0)
                        End If
                        dr("POID") = row.Cells(intpoid).Text
                        dr("POItem_PODetailId") = row.Cells(intPartNumber).Text.Replace("&quot;", """")

                        dr("POItem_PODetailId_id") = row.Cells(intPODetailid).Text
                        dr("PartNumber") = row.Cells(intPartNumber).Text.Replace("&quot;", """")
                        dr("Item") = row.Cells(intItem).Text.Replace("&quot;", """")
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("PurReceiptDetailId") = 0
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("Uomscale") = row.Cells(intuomscale).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("Rate") = row.Cells(intRate).Text
                        dr("Amount") = dr("Rate") * dr("Qty")
                        dr("BaseUOMID") = row.Cells(intBaseUomId).Text
                        dr("Baseuomscale") = row.Cells(intBaseuomscale).Text

                        If CInt(Trim(row.Cells(intBaseUomId).Text)) <> CInt(Trim(row.Cells(intUOMid).Text)) Then
                            If CDbl(Trim(row.Cells(RecevQty).Text)) = 0 Or CDbl(Trim(row.Cells(BaseRecQty1).Text)) = 0 Then
                                If CDbl(Trim(row.Cells(dblQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                    dr("BaseQty") = 0
                                    dr("BaseRate") = 0
                                    dr("BaseUOM") = row.Cells(intBaseUom1).Text
                                Else
                                    dr("BaseQty") = row.Cells(dblBaseQty1).Text
                                    dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(dblBaseQty1).Text)))
                                    dr("BaseUOM") = row.Cells(intBaseUom1).Text
                                End If
                            ElseIf CDbl(Trim(row.Cells(BalQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                dr("BaseQty") = 0
                                dr("BaseRate") = 0
                                dr("BaseUOM") = row.Cells(intBaseUom1).Text
                            Else
                                dr("BaseQty") = row.Cells(BaseBalQty1).Text
                                dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(BaseBalQty1).Text)))
                                dr("BaseUOM") = row.Cells(intBaseUom1).Text
                                'End If
                            End If
                        Else
                            dr("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            dr("BaseRate") = row.Cells(intRate).Text
                            dr("BaseUOM") = row.Cells(intUOM).Text
                        End If
                        'TaxPercent,'TaxID,'EnterableQty,'CurrentQty,'AllowDeletion,
                        dr("TaxPercent") = row.Cells(intTaxPer).Text
                        dr("TaxID") = row.Cells(intTaxid).Text
                        dr("EnterableQty") = 0

                        dr("CurrentQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("AllowDeletion") = 0
                        dr("RateType") = row.Cells(intRateType).Text
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    If CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim <> "" Then
                        If CDbl(CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim) <> CDbl(Trim(dt.Rows(inti)("Qty"))) Then
                            drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                            If CInt(Trim(drUpdate(0)("UOMId"))) <> CInt(Trim(drUpdate(0)("BaseUOMID"))) Then
                                If CDbl(Trim(row.Cells(RecevQty).Text)) = 0 Or CDbl(Trim(row.Cells(BaseRecQty1).Text)) = 0 Then
                                    If CDbl(Trim(row.Cells(dblQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                        drUpdate(0)("BaseQty") = 0
                                        drUpdate(0)("BaseRate") = 0
                                    Else
                                        drUpdate(0)("BaseQty") = row.Cells(dblBaseQty1).Text
                                        drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(dblBaseQty1).Text)))
                                    End If
                                ElseIf CDbl(Trim(row.Cells(BalQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                    drUpdate(0)("BaseQty") = 0
                                    drUpdate(0)("BaseRate") = 0
                                Else
                                    drUpdate(0)("BaseQty") = row.Cells(BaseBalQty1).Text
                                    drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(BaseBalQty1).Text)))
                                End If
                            Else
                                drUpdate(0)("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                                drUpdate(0)("BaseRate") = row.Cells(intRate).Text
                            End If
                            If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                                drUpdate(0)("ICURRENT_AMD") = "U"
                            End If
                            inti = inti + 1
                        End If
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDelete(dt, "Qty", strSessDtId & "_" & HidGuid, "PurReceiptDetailId", "allowdeletion")
            dt.AcceptChanges()
            Session(strSessDtNm & "_" & HidGuid) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub

  
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        '  Session("supplierid") = Request.QueryString("supplierid")
        If Request.QueryString("purchaseorderid") <> "" Then
            Session("sessionPopUpQuery") = " tm.supplierid =" & Request.QueryString("supplierid") & " and tm.branchid=" & Session("branchid") & " and tm.PurchaseOrderid =" & Request.QueryString("purchaseorderid")
        Else
            Session("sessionPopUpQuery") = " tm.supplierid =" & Request.QueryString("supplierid") & " and tm.branchid=" & Session("branchid") & " and tm.Completed =" & 0 & " and tm.Cancelled =" & 0
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData

    End Sub

End Class
