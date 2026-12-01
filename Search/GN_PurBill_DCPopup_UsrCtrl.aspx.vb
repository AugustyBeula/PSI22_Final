Imports System.Data
Imports System.Xml

Partial Class Search_GN_PurBill_DCPopup_UsrCtrl
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim HidGuid As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        If Request.QueryString("DCNoid") <> "" Then
            Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("supid") & " and  tm.branchid=" & Session("branchid") & " and tm.DCPurchaseID= " & Request.QueryString("DCNoid")
        Else
            Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("supid") & " and  tm.branchid=" & Session("branchid")
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm, strSessDtId As String


            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_PurchaseBill"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            strSessDtId = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDelIdName").InnerText
            Dim Qty As Double = 0
            Dim DCBaseQty As Double = 0
            Dim DCBaseQty1 As Double = 0
            Dim DCQty As Double = 0
            Dim balQty As Double = 0
            Dim BasebalQty As Double = 0
            Dim BasebalQty1 As Double = 0
            Dim billedQty As Double = 0
            Dim BaseBilledQty As Double = 0
            Dim BaseBilledQty1 As Double = 0

            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm & "_" & HidGuid), DataTable)
            Dim inti As Int16 = 0
            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim intPartNumber, intItem, intItemid, intUOM, intUOMid, intuomscale As Int16
            Dim intdcno, intdcid, intdcDetailid, intTaxid, intTaxPer, intRate, intPORef As Int16
            Dim intBaseRate, intMatchdcDetailid, intBaseRate1, intBaseUomId, intBaseUOM, intBaseUOM1, intBaseuomscale, intRateType As Int16

            intdcid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__DCID")
            intdcno = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__DC NO")
            intPORef = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA03__PORef")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA06__Part No")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA05__Item Id")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA07__Item")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA08__uomid")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA09__UOM")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA10__Uomscale")
            DCQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA11__DCQty")
            intRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR12__Rate")
            DCBaseQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__DCBaseQty")
            DCBaseQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA13__DCBaseQty")
            intBaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "IR14__BaseRate")
            intBaseRate1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR14__BaseRate")

            intBaseUomId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA15__BaseUomId")
            intBaseUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA16__BaseUOM")
            intBaseUOM1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA16__BaseUOM")
            intBaseuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA17__Baseuomscale")

            billedQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA18__BilledQty")
            BaseBilledQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA19__BaseBilledQty")
            BaseBilledQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA19__BaseBilledQty")

            balQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA21__BalQty")
            BasebalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA20__BaseBalQty")
            BasebalQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA20__BaseBalQty")

            intMatchdcDetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA22__dcpurchasedetailid")
            intdcDetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA25__dcpurchasedetailid")
            
            intTaxid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA23__TaxID")
            intTaxPer = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA24__TaxPercent")
            intRateType = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA26_RateType")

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


                Dim drUpdate() As DataRow
                drUpdate = dt.Select("DCPurItem_PurDetailId_id='" & row.Cells(intdcDetailid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strSplit() As String = row.Cells(intdcno).Text.Split("/")
                        If strSplit(1) <> HttpContext.Current.Session("FinYear") Then
                            dr("DCNO") = row.Cells(intdcno).Text
                        Else
                            dr("DCNO") = strSplit(0)
                        End If
                        dr("DCPurchaseID") = row.Cells(intdcid).Text
                        dr("PORef") = row.Cells(intPORef).Text
                        dr("DCPurItem_PurDetailId") = row.Cells(intPartNumber).Text.Replace("&quot;", """")
                        dr("DCPurItem_PurDetailId_id") = row.Cells(intdcDetailid).Text
                        dr("ItemName") = row.Cells(intItem).Text.Replace("&quot;", """")
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("DCPurBillDetailId") = 0
                        'Comment by Ramakrishnan 25-Aug-2011
                        'Dim ds As DataSet = New DataSet()
                        'Dim strpar As String
                        'Dim strit() As String = row.Cells(intdcDetailid).Text.Split(",")
                        'strpar = dbac.fn_concat("DCPurchaseDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strit(0), 1)
                        'strpar &= dbac.fn_concat("CurrentDCPurchaseBillID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        'strpar &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        'strpar &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Request.QueryString("dt"), 0)
                        'ds = dbac.fn_sp_DataSet("sp_00391_S_DCPurItemsDet", strpar)
                        'If Not ds Is Nothing Then
                        '    If (ds.Tables(0).Rows.Count > 0) Then
                        '        dr("Rate") = ds.Tables(0).Rows(0)("rate")
                        '        dr("RateType") = ds.Tables(0).Rows(0)("ratetype")
                        '        dr("BaseRate") = ds.Tables(0).Rows(0)("rate")
                        '    End If
                        'End If

                        'UOM,'UOMId,'Uomscale,'Qty,'Rate,'Amount,
                        'BaseUOM,'BaseUOMID,'Baseuomscale,'BaseQty,'BaseRate,

                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("Uomscale") = row.Cells(intuomscale).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("Rate") = row.Cells(intRate).Text
                        dr("Amount") = dr("Rate") * dr("Qty")
                        dr("BaseUOMID") = row.Cells(intBaseUomId).Text
                        dr("Baseuomscale") = row.Cells(intBaseuomscale).Text

                        If CInt(Trim(row.Cells(intBaseUomId).Text)) <> CInt(Trim(row.Cells(intUOMid).Text)) Then
                            If CDbl(Trim(row.Cells(billedQty).Text)) = 0 Or CDbl(Trim(row.Cells(BaseBilledQty1).Text)) = 0 Then
                                If CDbl(Trim(row.Cells(DCQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                    dr("BaseQty") = 0
                                    dr("BaseRate") = 0
                                    dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                Else
                                    dr("BaseQty") = row.Cells(DCBaseQty1).Text
                                    dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(DCBaseQty1).Text)))
                                    dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                End If
                            ElseIf CDbl(Trim(row.Cells(balQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                dr("BaseQty") = 0
                                dr("BaseRate") = 0
                                dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                            Else
                                dr("BaseQty") = row.Cells(BasebalQty1).Text
                                dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(BasebalQty1).Text)))
                                dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                'End If
                            End If
                        Else
                            dr("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            dr("BaseRate") = row.Cells(intRate).Text
                            dr("BaseUOM") = row.Cells(intUOM).Text
                        End If
                        'TaxPercent,'TaxID,'AllowDeletion,'RateType,
                        dr("TaxID") = row.Cells(intTaxid).Text
                        dr("TaxPercent") = row.Cells(intTaxPer).Text
                        dr("RateType") = row.Cells(intRateType).Text
                        dr("AllowDeletion") = 0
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
                                If CDbl(Trim(row.Cells(billedQty).Text)) = 0 Or CDbl(Trim(row.Cells(BaseBilledQty1).Text)) = 0 Then
                                    If CDbl(Trim(row.Cells(DCQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                        drUpdate(0)("BaseQty") = 0
                                        drUpdate(0)("BaseRate") = 0
                                    Else
                                        drUpdate(0)("BaseQty") = row.Cells(DCBaseQty1).Text
                                        drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(DCBaseQty1).Text)))
                                    End If
                                ElseIf CDbl(Trim(row.Cells(balQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                    drUpdate(0)("BaseQty") = 0
                                    drUpdate(0)("BaseRate") = 0
                                Else
                                    drUpdate(0)("BaseQty") = row.Cells(BasebalQty1).Text
                                    drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(BasebalQty1).Text)))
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
            srfn.sb_DataTblDelete(dt, "Qty", strSessDtId & "_" & HidGuid, "DCPurBillDetailId", "AllowDeletion")
            dt.AcceptChanges()
            Session(strSessDtNm & "_" & HidGuid) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub
End Class
