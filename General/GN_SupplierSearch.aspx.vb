Imports System.Data
Partial Class GN_CustomerSearch
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Public strurl As String = ""
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Suppsearch(txtsearch.Text)
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        '  Session("sessionquery") = " branchid=" & Session("branchid")
        dbac = New DBAccess.DBAccess
        sb_ModuleDet()
        If (Not Page.IsPostBack) Then
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrtblnm As New ArrayList
            modRights.sb_RightsProc(astrSql, astrtblnm, astrData, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
            If Not ds Is Nothing Then
                sb_Rights()
            End If

            Dim urlflag As String = Request.QueryString("pathflag")
            lblhead.Text = "Supplier Search - "
            Select Case urlflag
                Case "1"
                    lblhead.Text &= "Purchase Order"
                    txturl.Text = "../Purchase/TN_Purchase_Order.aspx"
                Case "2"
                    lblhead.Text &= "DC Purchase"
                    txturl.Text = "../Purchase/TN_DC_Purchase.aspx"
                Case "3"
                    lblhead.Text &= "Purchase Bill"
                    txturl.Text = "../Purchase/TN_Purchase_bill.aspx"
                Case "4"
                    lblhead.Text &= "Purchase Receipt"
                    txturl.Text = "../Purchase/TN_Purchase_Receipt.aspx"
                Case "5"
                    lblhead.Text &= "DC Purchase Return"
                    txturl.Text = "../Purchase/TN_DC_PurReturn.aspx"
                Case "6"
                    lblhead.Text &= "Purchase Return"
                    txturl.Text = "../Purchase/TN_Purchase_Return.aspx"
            End Select

        End If
        strurl = txturl.Text
    End Sub
    Public Sub Suppsearch(ByVal strsearch As String)
        Dim dsprod As DataSet
        Dim alstrSQL As New ArrayList
        Dim strparam As String = ""
        ' shan alstrSQL.Add("sp_0000010_CustomerSearch$0$0")



        ' strparam = "@suppsearch" & "$" & DBAccess.DBAccess.EnumDbtype.DbTypeVarChar & "$" & strsearch & "%"

        strparam = dbac.fn_concat("suppsearch", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strsearch, 0)
        Try
            'shan dsprod = dbac.dbALSQEXEC(alstrSQL, strparam)
            dsprod = dbac.fn_sp_DataSet("sp_0000010_SupplierSearch", strparam)
            If Not dsprod Is Nothing Then
                dlcust.DataSource = dsprod.Tables(0)
                dlcust.DataBind()
            End If
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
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
        Suppsearch("A")
    End Sub

    Private Sub btnB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnB.Click
        btnClear_Click(sender, e)
        Suppsearch("B")
    End Sub
    Private Sub btnC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnC.Click
        btnClear_Click(sender, e)
        Suppsearch("C")
    End Sub
    Private Sub btnD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnD.Click
        btnClear_Click(sender, e)
        Suppsearch("D")
    End Sub
    Private Sub btnE_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnE.Click
        btnClear_Click(sender, e)
        Suppsearch("E")
    End Sub
    Private Sub btnF_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnF.Click
        btnClear_Click(sender, e)
        Suppsearch("F")
    End Sub
    Private Sub btnG_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnG.Click
        btnClear_Click(sender, e)
        Suppsearch("G")
    End Sub
    Private Sub btnH_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnH.Click
        btnClear_Click(sender, e)
        Suppsearch("H")
    End Sub
    Private Sub btnI_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnI.Click
        btnClear_Click(sender, e)
        Suppsearch("I")
    End Sub
    Private Sub btnJ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnJ.Click
        btnClear_Click(sender, e)
        Suppsearch("J")
    End Sub
    Private Sub btnK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnK.Click
        btnClear_Click(sender, e)
        Suppsearch("K")
    End Sub
    Private Sub btnL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnL.Click
        btnClear_Click(sender, e)
        Suppsearch("L")
    End Sub
    Private Sub btnM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnM.Click
        btnClear_Click(sender, e)
        Suppsearch("M")
    End Sub
    Private Sub btnN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnN.Click
        btnClear_Click(sender, e)
        Suppsearch("N")
    End Sub
    Private Sub btnO_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnO.Click
        btnClear_Click(sender, e)
        Suppsearch("O")
    End Sub
    Private Sub btnP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnP.Click
        btnClear_Click(sender, e)
        Suppsearch("P")
    End Sub
    Private Sub btnQ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnQ.Click
        btnClear_Click(sender, e)
        Suppsearch("Q")
    End Sub
    Private Sub btnR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnR.Click
        btnClear_Click(sender, e)
        Suppsearch("R")
    End Sub
    Private Sub btnS_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnS.Click
        btnClear_Click(sender, e)
        Suppsearch("S")
    End Sub
    Private Sub btnT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnT.Click
        btnClear_Click(sender, e)
        Suppsearch("T")
    End Sub
    Private Sub btnU_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnU.Click
        btnClear_Click(sender, e)
        Suppsearch("U")
    End Sub
    Private Sub btnV_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnV.Click
        btnClear_Click(sender, e)
        Suppsearch("V")
    End Sub
    Private Sub btnW_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnW.Click
        btnClear_Click(sender, e)
        Suppsearch("W")
    End Sub
    Private Sub btnX_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnX.Click
        btnClear_Click(sender, e)
        Suppsearch("X")
    End Sub
    Private Sub btnY_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnY.Click
        btnClear_Click(sender, e)
        Suppsearch("Y")
    End Sub
    Private Sub btnZ_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnZ.Click
        btnClear_Click(sender, e)
        Suppsearch("Z")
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
        Suppsearch("")
    End Sub

    Protected Sub dlcust_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataListCommandEventArgs) Handles dlcust.ItemCommand
        If e.CommandName = "PassArg" Then
            Dim lnk As LinkButton = CType(dlcust.Items(e.Item.ItemIndex).FindControl("lnk_PassArg"), LinkButton)
        End If
    End Sub

    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim urlflag As String = Request.QueryString("pathflag")
        Dim strurl As String
        strurl = "../Search.aspx?tgnm="
        strurl = "../Search/Search2005.aspx?tgnm="
        Select Case urlflag
            Case "1"
                Session("sessionquery") = " tmPO.branchid=" & Session("branchid")
                strurl &= "sr_PurchaseOrder"
            Case "2"
                Session("sessionquery") = " tmDC.branchid=" & Session("branchid")
                strurl &= "sr_DCPurchase"
            Case "3"
                Session("sessionquery") = " branchid=" & Session("branchid")
                strurl &= "sr_DCPurchaseBill"
            Case "4"
                Session("sessionquery") = " tmPR.branchid=" & Session("branchid")
                strurl &= "sr_PurReceipt"
            Case "5"
                Session("sessionquery") = " tmDC.branchid=" & Session("branchid")
                strurl &= "sr_DCPurRet"
            Case "6"
                Session("sessionquery") = " tmPR.branchid=" & Session("branchid")
                strurl &= "sr_PurchaseReturn"
        End Select
        Response.Redirect(strurl)
    End Sub

    Protected Sub btnReport_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim urlflag As String = Request.QueryString("pathflag")
        Dim strurl As String
        strurl = "../Reports/"
        Select Case urlflag
            'Case "1"
            '    strurl &= "RP_PurchaseOrderReg.aspx"
            'Case "2"
            '    strurl &= "RP_DcPurchaseReg.aspx"
            'Case "3"
            '    strurl &= "sr_DCPurchaseBill"
            'Case "4"
            '    strurl &= "RP_PurchaseBillReg.aspx"
            'Case "5"
            '    '   strurl &= "sr_DCPurRet"
            'Case "6"
            '    strurl &= "RP_PurchaseReturnReg.aspx"
            Case "1"
                strurl &= "RP_PurchaseOrderReg.aspx"
            Case "2"
                strurl &= "RP_DcPurchaseReg.aspx"
            Case "3"
                strurl &= "RP_PurchaseBillReg.aspx"
            Case "4"
                strurl &= "RP_PurchaseReceiptReg.aspx"
            Case "5"
                strurl &= "RP_DcPurchaseReturnReg.aspx"
            Case "6"
                strurl &= "RP_PurchaseReturnReg.aspx"
        End Select
        Response.Redirect(strurl)
    End Sub

    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                '       Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If
            Dim strRights As String = ""
            strRights = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim arRights() As String
            If (strRights.Trim <> "") Then
                arRights = strRights.Split("_")
                If (arRights(3).ToUpper = "Y") Then
                    btnCancel.Style.Add("display", "table-cell")
                Else
                    btnCancel.Style.Add("display", "none")
                End If
                If (arRights(4).ToUpper = "Y") Then
                    btnReport.Style.Add("display", "table-cell")
                Else
                    btnReport.Style.Add("display", "none")
                End If

            End If

            If (strRights.Trim = "" Or strRights.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message

        End Try
    End Sub
    Sub sb_ModuleDet()
        Dim urlflag As String = Request.QueryString("pathflag")

        Select Case urlflag
            Case "1"
                dbac.ModuleId = ModuleRights.ModuleEnumtype.PO
            Case "2"
                dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASE
            Case "3"
                dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASEBILL
            Case "4"
                dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASERECEIPT
            Case "5"
                dbac.ModuleId = ModuleRights.ModuleEnumtype.DCPURCHASERETURN
            Case "6"
                dbac.ModuleId = ModuleRights.ModuleEnumtype.PURCHASERETURN
        End Select
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
