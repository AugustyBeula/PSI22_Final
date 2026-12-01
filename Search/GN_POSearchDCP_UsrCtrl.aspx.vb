Imports System.Data
Imports System.Xml
Partial Class Search_GN_POSearchDCP_UsrCtrl
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Dim HidGuid As String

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
    Sub fnSelectData()
        Try
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm As String
            Dim srfn As New SearchFns()
            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_DCPurchase" 'Request.QueryString("tgnm")
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText


            '   strSessDtNm = "SessPurReceipt" 'Request.QueryString("DtNm")
            Dim Qty As Double = 0
            Dim Quantity As Double = 0
            Dim BaseQty As Double = 0
            Dim BaseQty1 As Double = 0
            Dim BalQty As Double = 0
            Dim BaseBalQty As Double = 0
            Dim BaseBalQty1 As Double = 0
            Dim RecvQty As Double = 0
            Dim RecvQty1 As Double = 0
            Dim BaseRecvQty As Double = 0
            Dim BaseRecvQty1 As Double = 0

            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm & "_" & HidGuid), DataTable)
            Dim inti As Int16 = 0
            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim intPartNumber, intItem, intItemid, intUOM, intUOMid, intuomscale As Int16
            Dim intBaseUom, intBaseUom1, intBaseUomId, intBaseuomscale As Int16
            Dim intpono, intpoid, intPODetailid, intRate, intBaseRate, intBaseRate1 As Int16, intRateType As Int16

            intpoid = GetGridViewColumnIndex(GVItems.Columns, "IA00__POID")
            intpono = GetGridViewColumnIndex(GVItems.Columns, "CA02__PO NO")
            intPartNumber = GetGridViewColumnIndex(GVItems.Columns, "CA05__Part No")
            intItemid = GetGridViewColumnIndex(GVItems.Columns, "IA04__Item Id")
            intItem = GetGridViewColumnIndex(GVItems.Columns, "CA06__Item")
            intUOMid = GetGridViewColumnIndex(GVItems.Columns, "IA07__uomid")
            intUOM = GetGridViewColumnIndex(GVItems.Columns, "CA08__UOM")
            intuomscale = GetGridViewColumnIndex(GVItems.Columns, "IA09__uomscale")
            intRate = GetGridViewColumnIndex(GVItems.Columns, "RA11__Rate")
            intPODetailid = GetGridViewColumnIndex(GVItems.Columns, "IA21__purchASeorderdetailid")

            intBaseUomId = GetGridViewColumnIndex(GVItems.Columns, "IA14__BaseUomId")
            intBaseUom1 = GetGridViewColumnIndex(GVItems.Columns, "CA15__BaseUOM")
            intBaseUom = GetGridViewColumnIndex(GVItems.Columns, "IA15__BaseUOM")
            intBaseuomscale = GetGridViewColumnIndex(GVItems.Columns, "IA16__Baseuomscale")
            intBaseRate1 = GetGridViewColumnIndex(GVItems.Columns, "RA13__BaseRate")
            intBaseRate = GetGridViewColumnIndex(GVItems.Columns, "IA13__BaseRate")

            intRateType = GetGridViewColumnIndex(GVItems.Columns, "IA24_RateType")

            Quantity = GetGridViewColumnIndex(GVItems.Columns, "RA10__Qty")
            BaseQty1 = GetGridViewColumnIndex(GVItems.Columns, "RA12__BaseQty")
            RecvQty1 = GetGridViewColumnIndex(GVItems.Columns, "RA17__RecQty")
            BaseRecvQty1 = GetGridViewColumnIndex(GVItems.Columns, "RA18__BaseRecQty")

            BalQty = GetGridViewColumnIndex(GVItems.Columns, "RA23__BalQty")
            BaseBalQty1 = GetGridViewColumnIndex(GVItems.Columns, "RA22__BaseBalQty")
            BaseBalQty = GetGridViewColumnIndex(GVItems.Columns, "IA22__BaseBalQty")


            BaseQty = GetGridViewColumnIndex(GVItems.Columns, "IA12__BaseQty")
            RecvQty = GetGridViewColumnIndex(GVItems.Columns, "IA17__RecQty")
            BaseRecvQty = GetGridViewColumnIndex(GVItems.Columns, "IA18__BaseRecQty")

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
                drUpdate = dt.Select("POItem_PODetailId_id='" & row.Cells(intPODetailid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strSplit() As String = row.Cells(intpono).Text.Split("/")
                        If strSplit.Length > 1 Then
                            If strSplit(1) <> HttpContext.Current.Session("FinYear") Then
                                dr("PONo") = row.Cells(intpono).Text
                            Else
                                dr("PONo") = strSplit(0)
                            End If
                        Else
                            dr("PONo") = strSplit(0)
                        End If

                        dr("POID") = row.Cells(intpoid).Text
                        dr("POItem_PODetailId") = row.Cells(intPartNumber).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("POItem_PODetailId_id") = row.Cells(intPODetailid).Text
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("DCPurDetailId") = 0
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("uomscale") = row.Cells(intuomscale).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("Rate") = row.Cells(intRate).Text
                        dr("Amount") = dr("Rate") * dr("Qty")

                        dr("BaseUOMID") = row.Cells(intBaseUomId).Text
                        dr("Baseuomscale") = row.Cells(intBaseuomscale).Text

                        If CInt(Trim(row.Cells(intBaseUomId).Text)) <> CInt(Trim(row.Cells(intUOMid).Text)) Then
                            If CDbl(Trim(row.Cells(RecvQty1).Text)) = 0 Or CDbl(Trim(row.Cells(BaseRecvQty1).Text)) = 0 Then
                                If CDbl(Trim(row.Cells(Quantity).Text)) <> CDbl(Trim(dr("Qty"))) Then
                                    dr("BaseQty") = 0
                                    dr("BaseRate") = 0
                                    dr("BaseUOM") = row.Cells(intBaseUom1).Text
                                Else
                                    dr("BaseQty") = row.Cells(BaseQty1).Text
                                    dr("BaseRate") = (CDbl(Trim(dr("Amount"))) / CDbl(Trim(row.Cells(BaseQty1).Text)))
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

                        dr("RateType") = row.Cells(intRateType).Text
                        dr("delflg") = 0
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
                                If CDbl(Trim(row.Cells(RecvQty1).Text)) = 0 Or CDbl(Trim(row.Cells(BaseRecvQty1).Text)) = 0 Then
                                    If CDbl(Trim(row.Cells(Quantity).Text)) <> CDbl(Trim(drUpdate(0)("Qty"))) Then
                                        drUpdate(0)("BaseQty") = 0
                                        drUpdate(0)("BaseRate") = 0
                                    Else
                                        drUpdate(0)("BaseQty") = row.Cells(BaseQty1).Text
                                        drUpdate(0)("BaseRate") = (CDbl(Trim(drUpdate(0)("Amount"))) / CDbl(Trim(row.Cells(BaseQty1).Text)))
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
            srfn.sb_DataTblDelete(dt, "Qty", "SessDCID" & "_" & HidGuid, "dcPurDetailId", "delflg")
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

        HidGuid = Request.QueryString("GUID")

        If Request.QueryString("POId") = 0 Then
            If Request.QueryString("pono") <> "" Then
                Dim strno() As String = Request.QueryString("pono").Split("/")
                If strno.Length > 1 Then
                    Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("supid") & " and branchid=" & Session("branchid") & " AND tm.no=" & strno(0) & " AND tm.year=" & strno(1) & " and tm.Completed =" & 0 & " and tm.Cancelled =" & 0
                Else
                    Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("supid") & " and branchid=" & Session("branchid") & " AND tm.no=" & strno(0) & " and tm.Completed =" & 0 & " and tm.Cancelled =" & 0
                End If
            Else
                Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("supid") & " and branchid=" & Session("branchid") & " and tm.Completed =" & 0 & " and tm.Cancelled =" & 0
            End If
        Else
            Session("sessionPopUpQuery") = " supplierid =" & Request.QueryString("supid") & " and branchid=" & Session("branchid") & " and tm.PurchaseOrderID=" & Request.QueryString("POId")
        End If

        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
End Class
