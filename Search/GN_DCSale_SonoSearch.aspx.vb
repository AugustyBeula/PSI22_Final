Imports System.Xml
Imports System.Data
Partial Class Search_GN_DCSale_SonoSearch
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        If Request.QueryString("salesorderid") <> "" Then
            Session("sessionPopUpQuery") = "tm.customerid =" & Request.QueryString("Customerid") & "and tm.branchid=" & Session("branchid") & " and tm.SaleOrderID=" & Request.QueryString("salesorderid")
        Else
            Session("sessionPopUpQuery") = "tm.customerid =" & Request.QueryString("Customerid") & "and tm.branchid=" & Session("branchid")
        End If
    End Sub
    Sub fnSelectData()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim srfn As New SearchFns()
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm, strSessDtId As String

            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_DCSales"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            strSessDtId = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDelIdName").InnerText


            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim intPartNumber, intItem, intItemid, intUOM, intUOMid, intuomscale As Int16
            Dim intsono, intsoid, intSODetailid, intRate, intIDis, intCDis, intRateType As Int16
            Dim dblsalrate As Double

            intsoid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__SOID")
            intsono = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__SO NO")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA15__ItemName")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA07__Item Id")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA4__SOItem_SODetailId")
            intSODetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA5__SOItem_SODetailId_Id")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA12__UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA14__Uomscale")
            intRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "RRA8__Rate")
            intIDis = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA9__IDisPer")
            intCDis = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA10__CDisPer")
            intRateType = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA15__RateType")


            For Each row In GVItems.Rows

                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    '           If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If



                Dim drUpdate() As DataRow
                drUpdate = dt.Select("SOItem_SODetailId_Id='" & row.Cells(intSODetailid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        Dim strSplit() As String = row.Cells(intsono).Text.Split("/")
                        If strSplit(1) <> HttpContext.Current.Session("FinYear") Then
                            dr("SONo") = row.Cells(intsono).Text
                        Else
                            dr("SONo") = strSplit(0)
                        End If
                        dr("SOID") = row.Cells(intsoid).Text
                        dr("SOItem_SODetailId") = row.Cells(intPartNumber).Text
                        dr("SOItem_SODetailId_Id") = row.Cells(intSODetailid).Text
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("Rate") = row.Cells(intRate).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("IDisPer") = row.Cells(intIDis).Text
                        dr("CDisPer") = row.Cells(intCDis).Text
                        dblsalrate = Val(dr("Rate")) - ((Val(dr("Rate")) * Val(dr("IDisPer"))) / 100)
                        dr("SaleRate") = dblsalrate - (dblsalrate * Val(dr("CDisPer")) / 100)
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("DCSalesDetailId") = 0
                        dr("Amount") = dr("SaleRate") * dr("Qty")
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("RateType") = row.Cells(intRateType).Text
                        dr("AllowDeletion") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDeleteNODEL(dt, "Qty", strSessDtId, "DCSalesDetailId")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub
End Class


