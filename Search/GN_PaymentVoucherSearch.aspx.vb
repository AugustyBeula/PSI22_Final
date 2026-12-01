Imports System.Xml
Imports System.Data
Partial Class Search_GN_PaymentVoucherSearch
    Inherits System.Web.UI.Page
    Dim HidGuid As String
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        If Request.QueryString("BillNo") <> "" Then
            Session("sessionPopUpQuery") = " mSuppliers.SupplierID =" & Request.QueryString("SupplierID") & " and Date<=" & Request.QueryString("CurDate") & " and no=" & Request.QueryString("BillNo") & " and  branchid=" & Session("branchid") & "And Date>=" & Request.QueryString("AODate")
        Else
            Session("sessionPopUpQuery") = " mSuppliers.SupplierID =" & Request.QueryString("SupplierID") & " and Date<=" & Request.QueryString("CurDate") & " and  branchid=" & Session("branchid") & "And Date>=" & Request.QueryString("AODate")
        End If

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
            strnodenm = "GD_Payment"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText
            strSessDtId = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDelIdName").InnerText

            Dim CAmount As Double = 0
            'Dim txt As New HtmlInputText
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm & "_" & HidGuid), DataTable)

            Dim row As GridViewRow
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")
            Dim intVtypeID, intBillid, intbillno, intBillAmount, intPrevPAyment As Int16
            Dim intPrevBal, intDate, intAajust, intSuppName, intPaymentDetailid As Int16

            intVtypeID = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA03__VType_id")
            intBillid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA00__BillNo_ID")
            intbillno = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA04__BillNO")
            intDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA05__Date")
            intBillAmount = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR06__BillAmount")
            intPrevPAyment = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR07__PrevPayment")
            intPrevBal = srfn.GetGridViewColumnIndex(GVItems.Columns, "RR08__PrevBalance")
            intAajust = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA09__Adjustmentdate")
            intSuppName = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA010__CustomerName]")
            intPaymentDetailid = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA011__PaymentDetailID")

            For Each row In GVItems.Rows

                If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value.Trim = "") Then
                    CAmount = CType(row.FindControl("txtQty"), HtmlInputText).Value
                Else
                    CAmount = 0
                End If

                Dim drUpdate() As DataRow
                drUpdate = dt.Select("BillNo_ID='" & row.Cells(intBillid).Text & "'")
                If (CAmount > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        If row.Cells(intVtypeID).Text = 1 Then
                            dr("VType") = "PurBill"
                            dr("VType_id") = 1
                        Else
                            dr("VType") = "PurReceipt"
                            dr("VType_id") = 2
                        End If
                        dr("BillNo") = row.Cells(intbillno).Text
                        dr("BillNo_ID") = row.Cells(intBillid).Text
                        dr("BillAmount") = row.Cells(intBillAmount).Text
                        dr("PrevPayment") = row.Cells(intPrevPAyment).Text
                        dr("PrevBalance") = row.Cells(intPrevBal).Text
                        dr("CurrPayment") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("Adjustmentdate") = row.Cells(intAajust).Text
                        dr("NewBalance") = row.Cells(intPrevBal).Text - CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("PaymentDetailID") = 0
                        dr("AllowDeletion") = 0
                        dr("ICURRENT_AMD") = "I"
                        dt.Rows.Add(dr)
                    End If
                End If
                If (drUpdate.Length >= 1) Then
                    drUpdate(0)("CurrPayment") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                    drUpdate(0)("NewBalance") = drUpdate(0)("PrevBalance") - drUpdate(0)("CurrPayment")
                    If (drUpdate(0)("ICURRENT_AMD") = "N") Then
                        drUpdate(0)("ICURRENT_AMD") = "U"
                    End If
                End If
            Next
            dt.AcceptChanges()
            'srfn.sb_DataTblFilter(dt, "Qty")
            srfn.sb_DataTblDeleteNODEL(dt, "CurrPayment", strSessDtId & "_" & HidGuid, "PaymentDetailID")
            dt.AcceptChanges()
            Session(strSessDtNm & "_" & HidGuid) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
End Class
