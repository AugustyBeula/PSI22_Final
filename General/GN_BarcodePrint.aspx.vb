Imports System.Data
Imports System.IO
Imports DevExpress.Web
Imports DocumentFormat.OpenXml.Office2010.Excel
Imports DocumentFormat.OpenXml.Wordprocessing
Imports NPOI.SS.Formula.Functions
Partial Class General_GN_BarcodePrint
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Public strurl As String = ""
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim dsBarCodes As DataSet


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        dbac = New DBAccess.DBAccess
        If (Not Page.IsPostBack) Then
            Session("BarCodes") = Nothing
            Dim dsprod As DataSet
            Dim alstrSQL As New ArrayList
            Dim strparam As String = ""
            If Not Request.QueryString("Id") Is Nothing Then
                strparam = dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, CInt(Request.QueryString("Id")), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                dsprod = dbac.fn_sp_DataSet("USP_S_50129_PurchasrReceipt_Barcode", strparam)
                If Not dsprod Is Nothing Then
                    grdBarCodes.DataSource = dsprod.Tables(0)
                    grdBarCodes.DataBind()
                    Session("BarCodes") = dsprod
                End If
            End If
        ElseIf Not Session("BarCodes") Is Nothing Then
            'txtQty_TextChanged(sender, e)
            'Dim ds As DataSet
            'ds = Session("BarCodes")
            'grdBarCodes.DataSource = ds.Tables(0)
            'grdBarCodes.DataBind()

        End If

    End Sub

    Protected Sub txtQty_TextChanged(sender As Object, e As EventArgs)
        Try
            dsBarCodes = CType(Session("BarCodes"), DataSet)
            If dsBarCodes Is Nothing Then
                Exit Sub
            End If
            HidClientConfirm.Value = ""
            upnlClientConfirm.Update()
            'Dim dr() As DataRow

            'Dim txt As ASPxTextBox = CType(sender, ASPxTextBox)
            'Dim gvwTC As GridViewDataItemTemplateContainer = CType(txt.NamingContainer, GridViewDataItemTemplateContainer)
            If grdBarCodes.VisibleRowCount > 0 Then
                For i As Integer = 0 To grdBarCodes.VisibleRowCount - 1
                    Dim colStickers As GridViewDataTextColumn = grdBarCodes.Columns("Stickers")
                    Dim txtQty As ASPxTextBox = TryCast(grdBarCodes.FindRowCellTemplateControl(i, colStickers, "txtQty"), ASPxTextBox)
                    dsBarCodes.Tables(0).Rows(i)("Stickers") = txtQty.Text
                Next
            End If

            dsBarCodes.AcceptChanges()
            Session("BarCodes") = dsBarCodes
            grdBarCodes.DataSource = dsBarCodes.Tables(0)
            grdBarCodes.DataBind()
            upnlBarCodes.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub BtnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click
        Try
            Dim intk As Integer
            Dim intsmall As Integer
            Dim flag As Integer = 0
            Dim Msg As String = ""
            Dim chkcount As Integer = 0

            dsBarCodes = CType(Session("BarCodes"), DataSet)
            Dim totalStickers As Integer = 0

            For i As Integer = 0 To dsBarCodes.Tables(0).Rows.Count - 1
                If grdBarCodes.Selection.IsRowSelected(i) Then
                    chkcount = 1
                End If
            Next

            If chkcount = 0 Then
                Msg = "Please check any row"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',html:'" & Msg & "'});}, 50);", True)
                Exit Try
            End If

            For Each row As DataRow In dsBarCodes.Tables(0).Rows

                        If Not IsDBNull(row("Stickers")) Then
                            totalStickers += Convert.ToInt32(row("Stickers"))
                        End If
                    Next

                    If totalStickers = 0 Then
                Msg = "Stickers count should be Greater than 0"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',html:'" & msg & "'});}, 50);", True)
                Exit Try
            End If

            Dim LongSerialNo As String = ""

            For Each row As DataRow In dsBarCodes.Tables(0).Rows
                If Not IsDBNull(row("SerialNo")) AndAlso Not IsDBNull(row("Stickers")) Then

                    Dim serialNo As String = row("SerialNo").ToString().Trim()

                    If serialNo.Length > 20 Then
                        LongSerialNo = serialNo
                        Msg = "SerialNo : " + LongSerialNo + " - Has more than 20 Characters which may gets Overlap." + "<br>"
                        Exit For
                    End If

                End If
            Next

            If totalStickers Mod 2 <> 0 Then
                Msg &= "The Given Stickers Count leaves one sticker empty."
            End If


            If Msg <> "" AndAlso HidClientConfirm.Value = "" Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SwalConfirm",
      "Swal.fire({" &
      "title: 'Hold on !!!'," &
       "html: '" & Msg.Replace("'", "\'") & " Do you want to continue?'," &
      "icon: 'question'," &
      "showCancelButton: true" &
      "}).then((result) => {" &
      "document.getElementById('" & HidClientConfirm.ClientID & "').value = result.isConfirmed ? '1' : '0';" &
      "document.getElementById('" & BtnPrint.ClientID & "').click();" &
      "});", True)
                HidClientConfirm.Value = 0
            End If

            If totalStickers Mod 2 <> 0 AndAlso HidClientConfirm.Value = "0" Then
                Exit Try
            End If

            Dim strretItem As String = ""

            Dim objStreamWriter As StreamWriter
            Dim strPath = "../Temp/BarCode.txt"
            objStreamWriter = File.CreateText(MapPath(strPath))

            Dim count As Integer
            count = 0

            For inti As Integer = 0 To dsBarCodes.Tables(0).Rows.Count - 1

                'Dim chk As ASPxCheckBox =
                '    CType(grdBarCodes.FindRowCellTemplateControl(inti, Nothing, "checkbox"), ASPxCheckBox)
                If grdBarCodes.Selection.IsRowSelected(inti) Then

                    If Not IsDBNull(dsBarCodes.Tables(0).Rows(inti)("Stickers")) Then
                        'If dsBarCodes.Tables(0).Rows(inti)("Stickers") <> "" Then
                        'If UCase(grdBarCodes.GetRowValues(inti, "AttType")) = "BIGONESTICKER" Then     '"Big - 1" Then 'big
                        For intj As Integer = 0 To dsBarCodes.Tables(0).Rows(inti)("Stickers") - 1
                            If count Mod 2 <> 0 Then
                                objStreamWriter.WriteLine("A312,188,2,1,2,2,N,""" & dsBarCodes.Tables(0).Rows(inti)("Partno") & """")
                                objStreamWriter.WriteLine("A312,152,2,3,1,1,N,""" & dsBarCodes.Tables(0).Rows(inti)("SerialNo") & """")
                                objStreamWriter.WriteLine("b117,5,Q,m2,s3,eL,""" & dsBarCodes.Tables(0).Rows(inti)("AssetBarcodeNo") & """")
                                objStreamWriter.WriteLine("P1")
                            Else
                                objStreamWriter.WriteLine("I8,A,001")
                                objStreamWriter.WriteLine("Q240,024")
                                objStreamWriter.WriteLine("q831")
                                objStreamWriter.WriteLine("rN")
                                objStreamWriter.WriteLine("S2")
                                objStreamWriter.WriteLine("D12")
                                objStreamWriter.WriteLine("ZT")
                                objStreamWriter.WriteLine("JF")
                                objStreamWriter.WriteLine("O")
                                objStreamWriter.WriteLine("R96,0")
                                objStreamWriter.WriteLine("f100")
                                objStreamWriter.WriteLine("N")
                                objStreamWriter.WriteLine("A632,188,2,1,2,2,N,""" & dsBarCodes.Tables(0).Rows(inti)("Partno") & """")
                                objStreamWriter.WriteLine("A632,152,2,3,1,1,N,""" & dsBarCodes.Tables(0).Rows(inti)("SerialNo") & """")
                                objStreamWriter.WriteLine("b437,5,Q,m2,s3,eL,""" & dsBarCodes.Tables(0).Rows(inti)("AssetBarcodeNo") & """")

                            End If
                            count = count + 1
                        Next
                        flag = 1


                        Me.ClientScript.RegisterStartupScript(Me.GetType(), "Printer", "<script language='javascript'>print()</script>")


                    End If


                End If
                'End If
            Next
            If count Mod 2 <> 0 Then
                objStreamWriter.WriteLine("P1")

            End If
            objStreamWriter.Close()

        Catch ex As Exception

            lblerrmsg.Text = ex.Message
        Finally
            'objStreamWriter.Close()
        End Try
    End Sub

    Private Sub BtnPrintAll_Click(sender As Object, e As EventArgs) Handles BtnPrintAll.Click
        Try
            Dim intk As Integer
            Dim intsmall As Integer
            Dim flag As Integer = 0
            Dim Msg As String = ""

            dsBarCodes = CType(Session("BarCodes"), DataSet)
            Dim totalStickers As Integer = 0

            For Each row As DataRow In dsBarCodes.Tables(0).Rows
                If Not IsDBNull(row("Stickers")) Then
                    totalStickers += Convert.ToInt32(row("Stickers"))
                End If
            Next

            If totalStickers = 0 Then
                Msg = "Stickers count should be Greater than 0"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',html:'" & Msg & "'});}, 50);", True)
                Exit Try
            End If

            Dim LongSerialNo As String = ""

            For Each row As DataRow In dsBarCodes.Tables(0).Rows
                If Not IsDBNull(row("SerialNo")) AndAlso Not IsDBNull(row("Stickers")) Then

                    Dim serialNo As String = row("SerialNo").ToString().Trim()

                    If serialNo.Length > 20 Then
                        LongSerialNo = serialNo
                        Msg = "SerialNo : " + LongSerialNo + " - Has more than 20 Characters which may gets Overlap." + "<br>"
                        Exit For
                    End If

                End If
            Next

            If totalStickers Mod 2 <> 0 Then
                Msg &= "The Given Stickers Count leaves one sticker empty."
            End If


            If Msg <> "" AndAlso HidClientConfirm.Value = "" Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "SwalConfirm",
      "Swal.fire({" &
      "title: 'Hold on !!!'," &
       "html: '" & Msg.Replace("'", "\'") & " Do you want to continue?'," &
      "icon: 'question'," &
      "showCancelButton: true" &
      "}).then((result) => {" &
      "document.getElementById('" & HidClientConfirm.ClientID & "').value = result.isConfirmed ? '1' : '0';" &
      "document.getElementById('" & BtnPrintAll.ClientID & "').click();" &
      "});", True)
                HidClientConfirm.Value = 0
            End If

            If totalStickers Mod 2 <> 0 AndAlso HidClientConfirm.Value = "0" Then
                Exit Try
            End If

            Dim strretItem As String = ""

            Dim objStreamWriter As StreamWriter
            Dim strPath = "../Temp/BarCode.txt"
            objStreamWriter = File.CreateText(MapPath(strPath))

            'For inti As Integer = 0 To grdBarCodes.VisibleRowCount - 1
            '    If grdBarCodes.Selection.IsRowSelected(inti) = True Then
            '        If grdBarCodes.GetRowValues(inti, "Stickers") <= 0 Then
            '            strretItem &= grdBarCodes.GetRowValues(inti, "PartNo") & "^"
            '        End If
            '    End If
            'Next

            'Dim arrItem() As String
            'arrItem = strretItem.Split("^")
            'If arrItem.Length > 1 Then
            '    Dim strErr As String
            '    strErr = "Sticker Qty not Entered for :" & "<br />"

            '    For interr As Integer = 0 To arrItem.Length - 1
            '        strErr &= "&nbsp" & arrItem(interr) & "<br />"
            '    Next
            '    'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerHtml = strErr
            '    lblerrmsg.Text = strErr
            '    Exit Sub
            'Else
            '    'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerHtml = ""
            '    lblerrmsg.Text = ""
            'End If
            Dim count As Integer
            count = 0

            For inti As Integer = 0 To dsBarCodes.Tables(0).Rows.Count - 1

                If Not IsDBNull(dsBarCodes.Tables(0).Rows(inti)("Stickers")) Then
                    'If dsBarCodes.Tables(0).Rows(inti)("Stickers") <> "" Then
                    'If UCase(grdBarCodes.GetRowValues(inti, "AttType")) = "BIGONESTICKER" Then     '"Big - 1" Then 'big
                    For intj As Integer = 0 To dsBarCodes.Tables(0).Rows(inti)("Stickers") - 1
                        If count Mod 2 <> 0 Then
                            objStreamWriter.WriteLine("A312,188,2,1,2,2,N,""" & dsBarCodes.Tables(0).Rows(inti)("Partno") & """")
                            objStreamWriter.WriteLine("A312,152,2,3,1,1,N,""" & dsBarCodes.Tables(0).Rows(inti)("SerialNo") & """")
                            objStreamWriter.WriteLine("b117,5,Q,m2,s3,eL,""" & dsBarCodes.Tables(0).Rows(inti)("AssetBarcodeNo") & """")
                            objStreamWriter.WriteLine("P1")
                        Else
                            objStreamWriter.WriteLine("I8,A,001")
                            objStreamWriter.WriteLine("Q240,024")
                            objStreamWriter.WriteLine("q831")
                            objStreamWriter.WriteLine("rN")
                            objStreamWriter.WriteLine("S2")
                            objStreamWriter.WriteLine("D12")
                            objStreamWriter.WriteLine("ZT")
                            objStreamWriter.WriteLine("JF")
                            objStreamWriter.WriteLine("O")
                            objStreamWriter.WriteLine("R96,0")
                            objStreamWriter.WriteLine("f100")
                            objStreamWriter.WriteLine("N")
                            objStreamWriter.WriteLine("A632,188,2,1,2,2,N,""" & dsBarCodes.Tables(0).Rows(inti)("Partno") & """")
                            objStreamWriter.WriteLine("A632,152,2,3,1,1,N,""" & dsBarCodes.Tables(0).Rows(inti)("SerialNo") & """")
                            objStreamWriter.WriteLine("b437,5,Q,m2,s3,eL,""" & dsBarCodes.Tables(0).Rows(inti)("AssetBarcodeNo") & """")

                        End If
                        count = count + 1
                    Next
                    flag = 1


                    Me.ClientScript.RegisterStartupScript(Me.GetType(), "Printer", "<script language='javascript'>print()</script>")


                End If
                'End If
            Next
            If count Mod 2 <> 0 Then
                objStreamWriter.WriteLine("P1")

            End If
            objStreamWriter.Close()

        Catch ex As Exception

            lblerrmsg.Text = ex.Message
        Finally
            'objStreamWriter.Close()
        End Try
    End Sub
End Class
