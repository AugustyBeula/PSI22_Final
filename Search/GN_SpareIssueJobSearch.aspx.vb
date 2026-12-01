Imports System.Data
Imports System.Xml
Partial Class Search_GN_SpareIssueJobSearch
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Session("sessionPopUpQuery") = "  tmjobs.jobbranchid =" & Session("branchid")
        Dim jobid As String
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
    End Sub
    Sub fnSelectData(ByVal jobid As String)
        Try
            'Dim srfn As New SearchFns()
            'Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
            'Dim strnodenm As String
            'Dim m_xmld As New XmlDocument
            'Dim strSessDtNm As String

            'm_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            'strnodenm = "GD_SpareIssue"
            'strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText

            'strSessDtNm = "SessSpareIss" ' Request.QueryString("DtNm")
            'Dim strDetailFieldNm As String = "SessSpareIssId" 'Request.QueryString("DetailFieldNm")
            'Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            'Dim Qty As Double = 0
            'Dim txt As New HtmlInputText
            'Dim row As GridViewRow
            'Dim dt As New DataTable
            'dt = CType(Session(strSessDtNm), DataTable)
            'Dim GVItems As New GridView
            'GVItems = Me.GRID.FindControl("DbGrid")

            'Dim intJobNo, intJobNoId, intMachine, intdate, intSerialNo, intcustomername, intMRNNo, intMRNId, intMRNDate, intInvNo, intInvId, intAllowDeletion As Int16

            'intJobNo = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__JobNo")
            'intJobNoId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA05__JobID")

            'For Each row In GVItems.Rows
            '    If (CType(row.FindControl("rdSelect"), HtmlInputRadioButton).Checked = True) Then

            '  txt.Value = row.Cells(intJobNo).Text
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.fnJobSearch(" & jobid & ");self.close();</script>")

            '    End If
            'Next
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub

End Class
