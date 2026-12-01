Imports System.Data
Imports System.Xml
Partial Class Search_GN_DCSaleReturn_SonoSearch
    Inherits System.Web.UI.Page
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Session("sessionPopUpQuery") = " tm.customerid =" & Request.QueryString("customerid") & " and tm.branchid=" & Session("branchid")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub

    Sub fnSelectData()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        Try
            Dim srfn As New SearchFns()
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm, strSessDtId As String

            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_DCSalesReturn"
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
            Dim intsono, intsoid, intSODetailid, intIDis, intCDis, intRatetype As Int16
            Dim intRate, dblsalrate As Double
            Dim strSORef As String

            intsoid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__DCSaleID")
            intsono = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__DCSaleNo")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA07__ItemName")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA08__ItemId")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA05__DCSItem_DetailId")
            intSODetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA06__DCSItem_DetailId_id")
            intUOM = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA11__UOM")
            intUOMid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA12__uomid")
            intuomscale = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA13__Uomscale")
            intRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR09__Rate")
            intRatetype = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA14__RateType")
            strSORef = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA03__SORef")
            'intIDis = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA9__IDisPer")
            'intCDis = srfn.GetGridViewColumnIndex(GVItems.Columns, "RA10__CDisPer")

            For Each row In GVItems.Rows
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If



                Dim drUpdate() As DataRow
                drUpdate = dt.Select("DCSItem_DetailId_id='" & row.Cells(intSODetailid).Text & "'")
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        'dr("DCSaleNo") = row.Cells(intsono).Text
                        Dim strSplit() As String = row.Cells(intsono).Text.Split("/")
                        If strSplit(1) <> HttpContext.Current.Session("FinYear") Then
                            dr("BillNo") = row.Cells(intsono).Text
                        Else
                            dr("BillNo") = strSplit(0)
                        End If
                        dr("DCSaleID") = row.Cells(intsoid).Text
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("DCSItem_DetailId_id") = row.Cells(intSODetailid).Text
                        dr("ItemName") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        dr("Rate") = row.Cells(intRate).Text
                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        'dr("IDisPer") = row.Cells(intIDis).Text
                        'dr("CDisPer") = row.Cells(intCDis).Text
                        'dblsalrate = Val(dr("Rate")) - ((Val(dr("Rate")) * Val(dr("IDisPer"))) / 100)
                        'dr("SaleRate") = dblsalrate - (dblsalrate * Val(dr("CDisPer")) / 100)
                        dr("UOM") = row.Cells(intUOM).Text
                        dr("UOMId") = row.Cells(intUOMid).Text
                        dr("DCSalesRetDetailId") = 0
                        dr("Amount") = dr("Rate") * dr("Qty")
                        dr("UOMScale") = row.Cells(intuomscale).Text
                        dr("AllowDeletion") = 0
                        dr("RateType") = row.Cells(intRatetype).Text
                        dr("SORef") = row.Cells(strSORef).Text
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
            srfn.sb_DataTblDeleteNODEL(dt, "Qty", strSessDtId, "DCSalesRetDetailId")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception

        End Try
    End Sub
End Class




