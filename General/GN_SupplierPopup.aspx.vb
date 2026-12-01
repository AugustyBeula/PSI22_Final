Imports System.Data

Partial Class customerpopup
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Public strurl As String = ""

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        custsearch(txtsearch.Text)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        dbac = New DBAccess.DBAccess
        If (Not Page.IsPostBack) Then
            Dim urlflag As String = Request.QueryString("pathflag")
            Select Case urlflag
                Case "1"
                    txturl.Text = "../Purchase/PoTest.aspx"
                Case "2"
                    txturl.Text = "../Purchase/TN_DC_PurReturn.aspx"
                Case "3"
                    txturl.Text = "Transaction/TR_Invoice.aspx"
                Case "4"
                    txturl.Text = "pVAllocation.aspx"
                Case "5"
                    txturl.Text = "pVSerReqPenInProcess.aspx"
                Case "6"
                    txturl.Text = "pVService.aspx"
                Case "7"
                    txturl.Text = "pVServiceCompleted.aspx"
                Case "8"
                    txturl.Text = "pVSerReqTobeCancelled.aspx"
                Case "9"
                    txturl.Text = "pVServiceRequest.aspx"
                Case "10"
                    txturl.Text = "pSpot_Service.aspx"

                Case "11"
                    txturl.Text = "../Purchase/TN_Payment_Voucher.aspx"
            End Select

        End If
        strurl = txturl.Text
    End Sub
    Public Sub custsearch(ByVal strsearch As String)
        Dim dsprod As DataSet
        Dim strparam As String = ""
        
        strparam = dbac.fn_concat("suppsearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strsearch, 0)

        Try
            dsprod = dbac.fn_sp_DataSet("sp_0000010_SupplierSearch", strparam)

            If Not dsprod Is Nothing Then
                dlcust.DataSource = dsprod.Tables(0)
                dlcust.DataBind()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub btnsetColor()
        btnall.BackColor = Drawing.Color.Silver
        btnA.BackColor = Drawing.Color.Silver
        btnB.BackColor = Drawing.Color.Silver
        btnC.BackColor = Drawing.Color.Silver
        btnD.BackColor = Drawing.Color.Silver
        btnE.BackColor = Drawing.Color.Silver
        btnF.BackColor = Drawing.Color.Silver
        btnG.BackColor = Drawing.Color.Silver
        btnH.BackColor = Drawing.Color.Silver
        btnI.BackColor = Drawing.Color.Silver
        btnJ.BackColor = Drawing.Color.Silver
        btnK.BackColor = Drawing.Color.Silver
        btnL.BackColor = Drawing.Color.Silver
        btnM.BackColor = Drawing.Color.Silver
        btnN.BackColor = Drawing.Color.Silver
        btnO.BackColor = Drawing.Color.Silver
        btnP.BackColor = Drawing.Color.Silver
        btnQ.BackColor = Drawing.Color.Silver
        btnR.BackColor = Drawing.Color.Silver
        btnS.BackColor = Drawing.Color.Silver
        btnT.BackColor = Drawing.Color.Silver
        btnU.BackColor = Drawing.Color.Silver
        btnV.BackColor = Drawing.Color.Silver
        btnW.BackColor = Drawing.Color.Silver
        btnX.BackColor = Drawing.Color.Silver
        btnY.BackColor = Drawing.Color.Silver
        btnZ.BackColor = Drawing.Color.Silver
    End Sub
    Private Sub btnA_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnA.Click
        btnClear_Click(sender, e)
        custsearch("A")
    End Sub

    Private Sub btnB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnB.Click
        btnClear_Click(sender, e)
        custsearch("B")
    End Sub
    Private Sub btnC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnC.Click
        btnClear_Click(sender, e)
        custsearch("C")
    End Sub
    Private Sub btnD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnD.Click
        btnClear_Click(sender, e)
        custsearch("D")
    End Sub
    Private Sub btnE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnE.Click
        btnClear_Click(sender, e)
        custsearch("E")
    End Sub
    Private Sub btnF_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnF.Click
        btnClear_Click(sender, e)
        custsearch("F")
    End Sub
    Private Sub btnG_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnG.Click
        btnClear_Click(sender, e)
        custsearch("G")
    End Sub
    Private Sub btnH_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnH.Click
        btnClear_Click(sender, e)
        custsearch("H")
    End Sub
    Private Sub btnI_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnI.Click
        btnClear_Click(sender, e)
        custsearch("I")
    End Sub
    Private Sub btnJ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnJ.Click
        btnClear_Click(sender, e)
        custsearch("J")
    End Sub
    Private Sub btnK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnK.Click
        btnClear_Click(sender, e)
        custsearch("K")
    End Sub
    Private Sub btnL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnL.Click
        btnClear_Click(sender, e)
        custsearch("L")
    End Sub
    Private Sub btnM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnM.Click
        btnClear_Click(sender, e)
        custsearch("M")
    End Sub
    Private Sub btnN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnN.Click
        btnClear_Click(sender, e)
        custsearch("N")
    End Sub
    Private Sub btnO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnO.Click
        btnClear_Click(sender, e)
        custsearch("O")
    End Sub
    Private Sub btnP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnP.Click
        btnClear_Click(sender, e)
        custsearch("P")
    End Sub
    Private Sub btnQ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnQ.Click
        btnClear_Click(sender, e)
        custsearch("Q")
    End Sub
    Private Sub btnR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnR.Click
        btnClear_Click(sender, e)
        custsearch("R")
    End Sub
    Private Sub btnS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnS.Click
        btnClear_Click(sender, e)
        custsearch("S")
    End Sub
    Private Sub btnT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnT.Click
        btnClear_Click(sender, e)
        custsearch("T")
    End Sub
    Private Sub btnU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnU.Click
        btnClear_Click(sender, e)
        custsearch("U")
    End Sub
    Private Sub btnV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnV.Click
        btnClear_Click(sender, e)
        custsearch("V")
    End Sub
    Private Sub btnW_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnW.Click
        btnClear_Click(sender, e)
        custsearch("W")
    End Sub
    Private Sub btnX_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnX.Click
        btnClear_Click(sender, e)
        custsearch("X")
    End Sub
    Private Sub btnY_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnY.Click
        btnClear_Click(sender, e)
        custsearch("Y")
    End Sub
    Private Sub btnZ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnZ.Click
        btnClear_Click(sender, e)
        custsearch("Z")
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        btnsetColor()
        Dim btn As Button = CType(sender, Button)
        btn.BackColor = Drawing.Color.Red
        btnClear.BackColor = btnSearch.BackColor
        txtsearch.Text = ""
        dlcust.DataSource = Nothing
        dlcust.DataBind()
    End Sub

    Private Sub btnall_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnall.Click
        btnClear_Click(sender, e)
        btnall.BackColor = Drawing.Color.Red
        custsearch("")
    End Sub

    'Protected Sub dlcust_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlcust.ItemCommand
    '    If e.CommandName = "PassArg" Then
    '        Dim lnk As LinkButton = CType(dlcust.Items(e.Item.ItemIndex).FindControl("lnk_PassArg"), LinkButton)
    '        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.document.getElementById('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txt_SupplierID').value = '" + e.CommandArgument + "';window.opener.document.getElementById('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_txtSupplier').value = '" + CStr(lnk.Text) + "';self.close();</script>")
    '    End If
    'End Sub

    Protected Sub dlcust_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlcust.ItemCommand
        If e.CommandName = "PassArg" Then
            Dim lnk As LinkButton = CType(dlcust.Items(e.Item.ItemIndex).FindControl("lnk_PassArg"), LinkButton)
            Dim StrSupCusId As String = e.CommandArgument & ":" & CStr(lnk.Text)
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.fnsupplierAssign('" & StrSupCusId & "');self.close();</script>")
        End If
    End Sub
End Class


