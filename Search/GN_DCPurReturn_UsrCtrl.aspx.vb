Imports System.Data
Imports System.Xml


Partial Class Search_GN_DCPurReturn_UsrCtrl
    Inherits System.Web.UI.Page
    ' Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim HidGuid As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        If Request.QueryString("DCPurchaseid") <> "" Then
            Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("Supplierid") & " and branchid=" & Session("branchid") & " and tm.DcPurchaseid=" & Request.QueryString("Dcpurchaseid")
        Else
            Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("Supplierid") & " and branchid=" & Session("branchid")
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
            strnodenm = "GD_DCPurchaseReturn" 'Request.QueryString("tgnm")
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            strSessDtId = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDelIdName").InnerText


            '   strSessDtNm = "SessPurReceipt" 'Request.QueryString("DtNm")
            Dim Qty As Double = 0
            Dim dblDCQty As Double = 0
            Dim dblDCBaseQty As Double = 0
            Dim dblDCBaseQty1 As Double = 0
            Dim dblRtnQty As Double = 0
            Dim dblRtnBaseQty As Double = 0
            Dim dblRtnBaseQty1 As Double = 0
            Dim dblBalQty As Double = 0
            Dim dblBalBaseQty As Double = 0
            Dim dblBalBaseQty1 As Double = 0

            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm & "_" & HidGuid), DataTable)

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim intPartNumber, intItem, intItemid, intUOM, intUOMid, intuomscale As Int16
            Dim intdcno, intdcid, intdcDetailid, intTaxid, intTaxPer, intRate, intRateType, intPORef As Int16
            Dim intBaseRate, intBaseRate1, intBaseUOM, intBaseUOM1, intBaseUomId, intBaseuomscale As Int16

            intdcid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__DCID")
            intdcno = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__DCPurchaseNo")
            intPORef = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA03__PORef")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA06__Part No")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA05__Item Id")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA07__Item")
            intdcDetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA22__dcpurchasedetailid_id")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA09__UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA08__uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA10__Uomscale")
            dblDCQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA11__DCQty")
            intRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA12__Rate")
            dblDCBaseQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__DCBaseQty")
            dblDCBaseQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA13__DCBaseQty")
            intBaseRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA14__BaseRate")
            intBaseRate1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA14__BaseRate")

            intBaseUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA16__BaseUOM")
            intBaseUOM1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA16__BaseUOM")
            intBaseUomId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA15__BaseUomId")
            intBaseuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA17__Baseuomscale")

            dblRtnQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA18__RetnQty")
            dblRtnBaseQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA19__BaseRetnQty")
            dblRtnBaseQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA19__BaseRetnQty")

            dblBalQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA21__BalQty")
            dblBalBaseQty = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA20__BaseBalQty")
            dblBalBaseQty1 = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA20__BaseBalQty")
            intRateType = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA23__RateType")

            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    If CType(row.FindControl("txtQty"), HtmlInputText).Value <> "" Then
                        Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    Else
                        Qty = 0
                    End If
                End If
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("DCPurItem_PurDetailId_id='" & row.Cells(intdcDetailid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strSplit() As String = row.Cells(intdcno).Text.Split("/")
                        If strSplit(1) <> HttpContext.Current.Session("FinYear") Then
                            dr("DCPurchaseNo") = row.Cells(intdcno).Text
                        Else
                            dr("DCPurchaseNo") = strSplit(0)
                        End If
                        dr("DCPurchaseID") = row.Cells(intdcid).Text
                        dr("PORef") = row.Cells(intPORef).Text
                        dr("DCPurItem_PurDetailId") = row.Cells(intPartNumber).Text
                        dr("DCPurItem_PurDetailId_id") = row.Cells(intdcDetailid).Text

                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("DCPurReturnDetailId") = 0

                        'BaseRate'BaseQty'BaseUOM'
                        If (row.Cells(intRate).Text.Trim <> "" And row.Cells(intRate).Text.Trim <> "&nbsp;") Then
                            dr("Rate") = row.Cells(intRate).Text
                        Else
                            dr("Rate") = "0"
                        End If
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("Uomscale") = row.Cells(intuomscale).Text
                        dr("Amount") = dr("Rate") * dr("Qty")
                        dr("RateType") = row.Cells(intRateType).Text
                        dr("BaseUOMId") = row.Cells(intBaseUomId).Text
                        dr("Baseuomscale") = row.Cells(intBaseuomscale).Text

                        If CInt(Trim(row.Cells(intBaseUomId).Text)) <> CInt(Trim(row.Cells(intUOMid).Text)) Then
                            If CDbl(Trim(row.Cells(dblRtnQty).Text)) = 0 Or CDbl(Trim(row.Cells(dblRtnBaseQty1).Text)) = 0 Then
                                If CDbl(Trim(row.Cells(dblDCQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                    dr("BaseQty") = 0
                                    dr("BaseRate") = 0
                                    dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                Else
                                    dr("BaseQty") = row.Cells(dblDCBaseQty1).Text
                                    dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(dblDCBaseQty1).Text)))
                                    dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                End If
                            ElseIf CDbl(Trim(row.Cells(dblBalQty).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                dr("BaseQty") = 0
                                dr("BaseRate") = 0
                                dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                            Else
                                dr("BaseQty") = row.Cells(dblBalBaseQty1).Text
                                dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(dblBalBaseQty1).Text)))
                                dr("BaseUOM") = row.Cells(intBaseUOM1).Text
                                'End If
                            End If
                        Else
                            dr("BaseQty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                            dr("BaseRate") = row.Cells(intRate).Text
                            dr("BaseUOM") = row.Cells(intUOM).Text
                        End If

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
                                If CDbl(Trim(row.Cells(dblRtnQty).Text)) = 0 Or CDbl(Trim(row.Cells(dblRtnBaseQty1).Text)) = 0 Then
                                    If CDbl(Trim(row.Cells(dblDCQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                        drUpdate(0)("BaseQty") = 0
                                        drUpdate(0)("BaseRate") = 0
                                    Else
                                        drUpdate(0)("BaseQty") = row.Cells(dblDCBaseQty1).Text
                                        drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(dblDCBaseQty1).Text)))
                                    End If
                                ElseIf CDbl(Trim(row.Cells(dblBalQty).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                    drUpdate(0)("BaseQty") = 0
                                    drUpdate(0)("BaseRate") = 0
                                Else
                                    drUpdate(0)("BaseQty") = row.Cells(dblBalBaseQty1).Text
                                    drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(dblBalBaseQty1).Text)))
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
            srfn.sb_DataTblDeleteNODEL(dt, "Qty", strSessDtId & "_" & HidGuid, "DCPurReturnDetailId")
            dt.AcceptChanges()
            Session(strSessDtNm & "_" & HidGuid) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub

   
End Class
