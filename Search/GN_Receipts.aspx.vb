Imports System.Xml
Imports System.Data
Partial Class Search_GN_Receipts
    Inherits System.Web.UI.Page

    Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Session("sessionPopUpQuery") = " mCustomers.CustomerID =" & Request.QueryString("customerid") & " and  tmsales.branchid=" & Session("branchid") & "And Date>=" & Request.QueryString("AODate")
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
            strnodenm = "GD_Receipts"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            strSessDtId = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDelIdName").InnerText


            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim intsaleid, intbillno, intBillAmount, intPrevCollected As Int16
            Dim intPrevBal, intDate, intAajust, intCname, intReceiptDetailid As Int16


            intsaleid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__SaleID")
            intbillno = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__BillNO")
            intDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA03__Date")
            intBillAmount = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR04__BillAmount")
            intPrevCollected = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR05__PrevCollected")
            intPrevBal = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR06__PrevBalance")
            intAajust = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA07__Adjustmentdate")
            intCname = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA08__CustomerName]")
            intReceiptDetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA09__ReceiptDetailID")


 
            For Each row In GVItems.Rows
                'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    Qty = 0
                End If

                Dim drUpdate() As DataRow
                'drUpdate = dt.Select("ReceiptDetailID='" & row.Cells(intsaleid).Text & "'")
                drUpdate = dt.Select("BillNo_ID='" & row.Cells(intsaleid).Text & "'")

                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("BillNo") = row.Cells(intbillno).Text
                        dr("BillNo_ID") = row.Cells(intsaleid).Text
                        dr("BillAmount") = row.Cells(intBillAmount).Text
                        dr("PrevCollected") = row.Cells(intPrevCollected).Text
                        dr("PrevBalance") = row.Cells(intPrevBal).Text
                        dr("CurrCollected") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("Adjustmentdate") = row.Cells(intAajust).Text
                        dr("NewBalance") = row.Cells(intPrevBal).Text - CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("ReceiptDetailID") = 0
                        dr("AllowDeletion") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("CurrCollected") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("NewBalance") = drUpdate(0)("PrevBalance") - drUpdate(0)("CurrCollected")

                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDeleteNODEL(dt, "CurrCollected", strSessDtId, "ReceiptDetailID")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
End Class
