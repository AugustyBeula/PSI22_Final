Imports System.Data
Partial Class General_GN_CustomerPopup
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Public strurl As String = ""
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        dbac = New DBAccess.DBAccess
        If (Not Page.IsPostBack) Then

            Dim urlflag As String = Request.QueryString("pathflag")
            Select Case urlflag
                Case "1"
                    txturl.Text = "../Sales/TN_Sales_Order.aspx"
                Case "2"
                    txturl.Text = "../Sales/TN_Sales_Delivery.aspx"
                Case "3"
                    txturl.Text = "../Sales/TN_Delivery_Return.aspx"
                Case "4"
                    txturl.Text = "../Sales/TN_Invoice.aspx"
                Case "5"
                    txturl.Text = "../Sales/TN_Proforma_Invoice.aspx"
                Case "6"
                    txturl.Text = "../Sales/TN_Sales_Return.aspx"
                Case "7"
                    txturl.Text = "../Service/TN_MachineRec_Notes.aspx"
                Case "8"
                    txturl.Text = "../Service/TN_Machine_Delivery.aspx"
            End Select

        End If
        strurl = txturl.Text
    End Sub
    Public Sub Custsearch(ByVal strsearch As String)
        Dim dsprod As DataSet
        Dim alstrSQL As New ArrayList
        Dim strparam As String = ""

        'strparam = dbac.fn_concat("Custsearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strsearch, 0)


        strparam = dbac.fn_concat("Custsearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strsearch, 1)
        strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 0)

        Try
            'dsprod = dbac.fn_sp_DataSet("SP_00136_S_Customers", strparam)
            dsprod = dbac.fn_sp_DataSet("SP_00136_S_CustomersPopup", strparam)
            If Not dsprod Is Nothing Then
                dlcust.DataSource = dsprod.Tables(0)
                dlcust.DataBind()
            End If
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Public Sub Custsearch(ByVal strsearch As String)
    '    Dim dsprod As DataSet
    '    Dim alstrSQL As New ArrayList
    '    Dim strparam As String = ""
    '    strparam = dbac.fn_concat("Custsearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strsearch, 0)
    '    Try
    '         dsprod = dbac.fn_sp_DataSet("SP_00136_S_Customers", strparam)
    '        If Not dsprod Is Nothing Then
    '            dlcust.DataSource = dsprod.Tables(0)
    '            dlcust.DataBind()
    '        End If
    '    Catch ex As Exception
    '        lblerrmsg.Text = ex.Message
    '    End Try
    'End Sub

    ' Reset every letter chip to its base style. The selected letter is
    ' re-flagged with the "az-btn--active" class in btnClear_Click.
    Sub btnsetColor()
        btnall.CssClass = "az-btn az-btn--all"
        btnA.CssClass = "az-btn"
        btnB.CssClass = "az-btn"
        btnC.CssClass = "az-btn"
        btnD.CssClass = "az-btn"
        btnE.CssClass = "az-btn"
        btnF.CssClass = "az-btn"
        btnG.CssClass = "az-btn"
        btnH.CssClass = "az-btn"
        btnI.CssClass = "az-btn"
        btnJ.CssClass = "az-btn"
        btnK.CssClass = "az-btn"
        btnL.CssClass = "az-btn"
        btnM.CssClass = "az-btn"
        btnN.CssClass = "az-btn"
        btnO.CssClass = "az-btn"
        btnP.CssClass = "az-btn"
        btnQ.CssClass = "az-btn"
        btnR.CssClass = "az-btn"
        btnS.CssClass = "az-btn"
        btnT.CssClass = "az-btn"
        btnU.CssClass = "az-btn"
        btnV.CssClass = "az-btn"
        btnW.CssClass = "az-btn"
        btnX.CssClass = "az-btn"
        btnY.CssClass = "az-btn"
        btnZ.CssClass = "az-btn"
    End Sub
    Private Sub btnA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnA.Click
        btnClear_Click(sender, e)
        Custsearch("A")
    End Sub

    Private Sub btnB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnB.Click
        btnClear_Click(sender, e)
        Custsearch("B")
    End Sub
    Private Sub btnC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnC.Click
        btnClear_Click(sender, e)
        Custsearch("C")
    End Sub
    Private Sub btnD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnD.Click
        btnClear_Click(sender, e)
        Custsearch("D")
    End Sub
    Private Sub btnE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnE.Click
        btnClear_Click(sender, e)
        Custsearch("E")
    End Sub
    Private Sub btnF_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnF.Click
        btnClear_Click(sender, e)
        Custsearch("F")
    End Sub
    Private Sub btnG_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnG.Click
        btnClear_Click(sender, e)
        Custsearch("G")
    End Sub
    Private Sub btnH_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnH.Click
        btnClear_Click(sender, e)
        Custsearch("H")
    End Sub
    Private Sub btnI_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnI.Click
        btnClear_Click(sender, e)
        Custsearch("I")
    End Sub
    Private Sub btnJ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnJ.Click
        btnClear_Click(sender, e)
        Custsearch("J")
    End Sub
    Private Sub btnK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnK.Click
        btnClear_Click(sender, e)
        Custsearch("K")
    End Sub
    Private Sub btnL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnL.Click
        btnClear_Click(sender, e)
        Custsearch("L")
    End Sub
    Private Sub btnM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnM.Click
        btnClear_Click(sender, e)
        Custsearch("M")
    End Sub
    Private Sub btnN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnN.Click
        btnClear_Click(sender, e)
        Custsearch("N")
    End Sub
    Private Sub btnO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnO.Click
        btnClear_Click(sender, e)
        Custsearch("O")
    End Sub
    Private Sub btnP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnP.Click
        btnClear_Click(sender, e)
        Custsearch("P")
    End Sub
    Private Sub btnQ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnQ.Click
        btnClear_Click(sender, e)
        Custsearch("Q")
    End Sub
    Private Sub btnR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnR.Click
        btnClear_Click(sender, e)
        Custsearch("R")
    End Sub
    Private Sub btnS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnS.Click
        btnClear_Click(sender, e)
        Custsearch("S")
    End Sub
    Private Sub btnT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnT.Click
        btnClear_Click(sender, e)
        Custsearch("T")
    End Sub
    Private Sub btnU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnU.Click
        btnClear_Click(sender, e)
        Custsearch("U")
    End Sub
    Private Sub btnV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnV.Click
        btnClear_Click(sender, e)
        Custsearch("V")
    End Sub
    Private Sub btnW_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnW.Click
        btnClear_Click(sender, e)
        Custsearch("W")
    End Sub
    Private Sub btnX_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnX.Click
        btnClear_Click(sender, e)
        Custsearch("X")
    End Sub
    Private Sub btnY_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnY.Click
        btnClear_Click(sender, e)
        Custsearch("Y")
    End Sub
    Private Sub btnZ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnZ.Click
        btnClear_Click(sender, e)
        Custsearch("Z")
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        btnsetColor()
        ' Highlight the clicked letter chip (skip the Search/Clear buttons,
        ' which also route through here).
        Dim btn As Button = TryCast(sender, Button)
        If btn IsNot Nothing AndAlso btn IsNot btnClear AndAlso btn IsNot btnSearch Then
            btn.CssClass &= " az-btn--active"
        End If
        txtsearch.Text = ""
        dlcust.DataSource = Nothing
        dlcust.DataBind()
    End Sub

    Private Sub btnall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnall.Click
        btnClear_Click(sender, e)
        Custsearch("")
    End Sub

    'Protected Sub dlcust_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlcust.ItemCommand
    '    If e.CommandName = "PassArg" Then
    '        Dim lnk As LinkButton = CType(dlcust.Items(e.Item.ItemIndex).FindControl("lnk_PassArg"), LinkButton)
    '        Dim StrCusCusId As String = e.CommandArgument & ":" & CStr(lnk.Text)
    '        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.fncustomerAssign('" & StrCusCusId & "');self.close();</script>")
    '    End If
    'End Sub

    Protected Sub dlcust_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlcust.ItemCommand
        If e.CommandName = "PassArg" Then
            Dim lnk As HiddenField = CType(dlcust.Items(e.Item.ItemIndex).FindControl("hid_Name"), HiddenField)
            Dim StrCusCusId As String = e.CommandArgument & ":" & CStr(lnk.Value)
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.fncustomerAssign('" & StrCusCusId & "');self.close();</script>")
        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Custsearch(txtsearch.Text)
    End Sub
End Class
