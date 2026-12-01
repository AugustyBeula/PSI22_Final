Imports System.Data
Partial Class General_GN_ItemSearch
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim strCurrentMode As String = "ICURRENT_AMD='X'"
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If (Not Page.IsPostBack) Then
                Dim ds As New DataSet
                '    ds = dbac.fn_sp_DataSetTblNm("sp_temp", "", "propertygroup")
                ds = dbac.fn_sp_DataSetTblNm("sp_00521_S_PropertyGroup", "", "propertygroup")
                dbac.sb_SelectInAssign(cboPropertyGroup, "propertygroup", "propertygroup", ds.Tables("propertygroup"))
            End If
            sb_ItemSearch()
            lblerrmsg.Text = ""
            'If (Not Page.IsPostBack) Then
            '    sb_DataAssign()
            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "1"
        End Try
    End Sub
    Sub sb_DataAssign()
        Try
            Dim strSessDtNm As String = Request.QueryString("DtNm")
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            If (dt.Rows.Count > 0) Then
                For Each row In GVItems.Rows
                    Dim drSel() As DataRow
                    drSel = dt.Select("ItemId=" & row.Cells(0).Text)
                    If (drSel.Length >= 1) Then
                        CType(row.FindControl("txtQty"), HtmlInputText).Value = drSel(0)("Qty")
                    End If
                Next
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "2"
        End Try
    End Sub
    Sub grdView_PageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs) Handles GVItems.PageIndexChanging
        Try
            GVItems.PageIndex = e.NewPageIndex
            sb_ItemSearch()
            sb_DataAssign()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "3"
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        sb_ItemSearch()
    End Sub
    Sub sb_ItemSearch()
        Try
            Dim itemdt As String
            If (Not Request.QueryString("Dt") Is Nothing) Then
                itemdt = Request.QueryString("Dt")
            Else
                itemdt = dbac.fn_LocalDt(Session("offset"))
            End If



            Dim ds As New DataSet
            Dim strItemSQL As String = "SELECT itemid from mitems   "
            Dim strSearchSQL As String = ""
            If (txtCode.Text.Trim <> "") Then
                strSearchSQL = " itemcode like  '" + txtCode.Text + "%'"
            End If
            If (txtName.Text.Trim <> "") Then
                If (strSearchSQL.Trim <> "") Then
                    strSearchSQL &= " and "
                End If
                strSearchSQL &= "  name  like  '" + txtName.Text + "%' "
            End If

            If (cboPropertyGroup.SelectedItem.Value <> "-1") Then
                If (strSearchSQL.Trim <> "") Then
                    strSearchSQL &= " and "
                End If
                strSearchSQL &= " propertygroup='" + cboPropertyGroup.SelectedItem.Value + "'"
            End If
            If (strSearchSQL.Trim <> "") Then
                strItemSQL &= " where " & strSearchSQL
            Else
                strItemSQL &= strSearchSQL
            End If

            '  Dim strSQL As String = "SELECT itemid,itemcode as Code,itms.name as Name ,PropertyGroup as [Property Group],"
            Dim strSQL As String = "SELECT itms.itemid,itemcode as Code,itms.name as Name ,PropertyGroup as [Property Group],itms.uomid, isnull(dbo.fn_00523_S_PurchaseItemRates (itms.itemid,'" & itemdt & "'),0) as purchaserate,isnull(dbo.fn_00524_S_SaleItemRates (itms.itemid,'" & itemdt & "'),0) as salerate,isnull(dbo.fn_00525_S_StockItemRates (itms.itemid,'" & itemdt & "'),0)  as stockrate,scale,"
            Dim strPropSQL As String = ""
            Dim strBaseFromSQL As String
            If (cboPropertyGroup.SelectedItem.Value <> "-1") Then
                strBaseFromSQL = " from mitems  itms inner join mxitem_properties_1 on itms.itemid =mxitem_properties_1.itemid   inner join muoms on itms.uomid=muoms.uomid   "
            Else
                strBaseFromSQL = " from mitems  itms inner join muoms on itms.uomid=muoms.uomid "
            End If


            Dim gvPIndex As Int16
            Dim txtpropval As TextBox
            For gvPIndex = 0 To GVProperties.Items.Count - 1
                txtpropval = GVProperties.Items(gvPIndex).FindControl("propertyvalue")

                Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)

                strSQL &= "isnull(property" & lbl_Propertyid.InnerText & ",'')  as [" & lbl_name.InnerText & "],"
                If (txtpropval.Text.Trim <> "") Then
                    '    strSQL &= "property" & lbl_Propertyid.InnerText & " as " & lbl_name.InnerText & ","
                    If (strPropSQL.Trim <> "") Then
                        strPropSQL &= " and property" & lbl_Propertyid.InnerText & " like '" & txtpropval.Text & "%'"
                    Else
                        strPropSQL &= " property" & lbl_Propertyid.InnerText & " like '" & txtpropval.Text & "%'"
                    End If
                End If
            Next


            'For gvPIndex = 0 To GVProperties.Rows.Count - 1
            '    txtpropval = GVProperties.Rows(gvPIndex).FindControl("propertyvalue")
            '    If (txtpropval.Text.Trim <> "") Then
            '        strSQL &= "property" & GVProperties.Rows(gvPIndex).Cells(0).Text & " as " & GVProperties.Rows(gvPIndex).Cells(1).Text & ","
            '        If (strPropSQL.Trim <> "") Then
            '            strPropSQL &= " and property" & GVProperties.Rows(gvPIndex).Cells(0).Text & " like '" & txtpropval.Text & "%'"
            '        Else
            '            strPropSQL &= " property" & GVProperties.Rows(gvPIndex).Cells(0).Text & " like '" & txtpropval.Text & "%'"
            '        End If
            '    End If
            'Next
            Dim strFinalSQL As String
            strSQL &= "1 as Qty,muoms.name as UOM,"
            If (strPropSQL.Trim <> "") Then
                strFinalSQL = strSQL.Substring(0, strSQL.Length - 1) & strBaseFromSQL & " where " & strPropSQL & " and  " & " itms.itemid in (" & strItemSQL & ")"
            Else
                ' strFinalSQL = strSQL.Substring(0, strSQL.Length - 1) & strBaseFromSQL & " where mitems.itemid in (" & strItemSQL & ")"
                If (strItemSQL.Trim <> "") Then
                    strFinalSQL = strSQL.Substring(0, strSQL.Length - 1) & strBaseFromSQL & " where  itms.itemid in (" & strItemSQL & ")"
                Else
                    strFinalSQL = strSQL.Substring(0, strSQL.Length - 1) & strBaseFromSQL
                End If
            End If

            Label1.Text = strFinalSQL
            ds = dbac.fn_SQL_DataSet(strFinalSQL)
            Session("Item") = ds.Tables(0)
            If (Not ds Is Nothing) Then
                Session("Item") = ds.Tables(0)
                GridView_DataBind()
                'GVItems.DataSource = ds.Tables(0)
                'GVItems.DataBind()
                'Dim dc As New CheckBoxField
                'GVItems.Columns.Add(dc)
                'GVItems.DataBind()
            Else
                Session("Item") = Nothing
                GridView_DataBind()
                'GVItems.DataSource = Nothing
                'GVItems.DataBind()
            End If
            sb_DataAssign()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "4"
        End Try
    End Sub
    Protected Sub GVitems_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVItems.RowDataBound
        Try
            Select Case e.Row.RowType
                Case ListItemType.AlternatingItem, ListItemType.Item
                    Dim txtbx As New HtmlInputText
                    txtbx.ID = "txtQty"
                    txtbx.Value = "0"
                    txtbx.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event)")
                    txtbx.Attributes.Add("onchange", "fnChange(this," & e.Row.Cells(8).Text & ")")
                    e.Row.Cells(e.Row.Cells.Count - 2).Controls.Add(txtbx)
       


                    'SELECT itms.itemid,itemcode as Code,itms.name as Name ,PropertyGroup as [Property Group],itms.uomid,muoms.name, 0 as purchaserate,0 as salerate,0 as stockrate,Scale,
                    'Dim chkColumn As CheckBox = New CheckBox()
                    'chkColumn.ID = "ChkQty"
                    'e.Row.Cells(e.Row.Cells.Count - 1).Controls.Add(chkColumn)

                    'Dim row As GridViewRow
                    'For Each row In GVItems.Rows
                    '    lblerrmsg.Text &= CType(row.FindControl("txtQty"), HtmlInputText).Value
                    'Next
            End Select
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "5"
        End Try
    End Sub
    Protected Sub cboPropertyGroup_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPropertyGroup.SelectedIndexChanged
        Try
            Dim ds As New DataSet
            Dim strparam As String
            If (cboPropertyGroup.SelectedItem.Value = "-1") Then
                GVProperties.DataSource = Nothing
                GVProperties.DataBind()
                sb_ItemSearch()
                Exit Sub
            Else
                strparam = dbac.fn_concat("propertygroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPropertyGroup.SelectedItem.Value, 0)
            End If

            'ds = dbac.fn_sp_DataSetTblNm("sp_temp2", strparam, "Properties")
            ds = dbac.fn_sp_DataSetTblNm("sp_00522_S_Properties", strparam, "Properties")
            If (Not ds Is Nothing) Then
                GVProperties.DataSource = ds.Tables("Properties")
                GVProperties.DataBind()
                btnSearch_Click(sender, e)
            Else
                GVProperties.DataSource = Nothing
                GVProperties.DataBind()
                'GVItems.DataSource = Nothing
                'GVItems.DataBind()
                GridView_DataBind()
            End If
            sb_ItemSearch()
            '  UpdatePanel2.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "6"
        End Try
    End Sub

    Sub GridView_DataBind()
        Dim i As Int16
        'For i = 1 To GVItems.Columns.Count - 1
        '    GVItems.Columns(i).HeaderStyle.CssClass = "viscol"
        '    GVItems.Columns(i).ItemStyle.CssClass = "viscol"
        '    GVItems.Columns(i).FooterStyle.CssClass = "viscol"
        'Next

        Try
            If (Not Session("Item") Is Nothing) Then
                Dim dt As DataTable = CType(Session("Item"), DataTable)
                GVItems.DataSource = dt
                GVItems.DataBind()
            Else
                GVItems.DataSource = Nothing
                GVItems.DataBind()
            End If
            'lblerrmsg.Text = GVItems.Columns.Count
            Dim headerrow As GridViewRow = GVItems.HeaderRow
            For i = 0 To GVItems.Rows.Count - 1
                headerrow.Cells(8).CssClass = "hiddencol"
                headerrow.Cells(7).CssClass = "hiddencol"
                headerrow.Cells(6).CssClass = "hiddencol"
                headerrow.Cells(5).CssClass = "hiddencol"
                headerrow.Cells(4).CssClass = "hiddencol"
                headerrow.Cells(0).CssClass = "hiddencol"



                GVItems.Rows(i).Cells(8).CssClass = "hiddencol"
                GVItems.Rows(i).Cells(7).CssClass = "hiddencol"
                GVItems.Rows(i).Cells(6).CssClass = "hiddencol"
                GVItems.Rows(i).Cells(5).CssClass = "hiddencol"
                GVItems.Rows(i).Cells(4).CssClass = "hiddencol"
                GVItems.Rows(i).Cells(0).CssClass = "hiddencol"
            Next
 

            'GV_Items.rows(i).cells(8).style.display="none";
            'GV_Items.rows(i).cells(7).style.display="none";
            'GV_Items.rows(i).cells(6).style.display="none";
            'GV_Items.rows(i).cells(5).style.display="none";
            'GV_Items.rows(i).cells(4).style.display="none";
            'GV_Items.rows(i).cells(0).style.display="none";


            'GVItems.Columns(1).HeaderStyle.CssClass = "hiddencol"
            'GVItems.Columns(1).ItemStyle.CssClass = "hiddencol"
            'GVItems.Columns(1).FooterStyle.CssClass = "hiddencol"
            '    UpdatePanel2.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "7"
        End Try
    End Sub
    Sub GridView_DataBind1()
        Try
            If (Not Session("Item") Is Nothing) Then
                Dim dt As DataTable = CType(Session("Item"), DataTable)
                GVItems.DataSource = dt
                GVItems.DataBind()
            Else
                GVItems.DataSource = Nothing
                GVItems.DataBind()
            End If
            '  UpdatePanel2.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "8"
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            txtCode.Text = ""
            txtName.Text = ""
            cboPropertyGroup.SelectedValue = "-1"
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()
            Dim gvPIndex As Int16
            Dim txtpropval As TextBox
            For gvPIndex = 0 To GVProperties.Items.Count - 1
                txtpropval = GVProperties.Items(gvPIndex).FindControl("propertyvalue")
                txtpropval.Text = ""
            Next
            sb_ItemSearch()
            cboPropertyGroup_SelectedIndexChanged(sender, e)
            '  UpdatePanel2.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "9"
        End Try
    End Sub

    Protected Sub sb_SelectItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        fnSelectData()
        ' cboPropertyGroup_SelectedIndexChanged(sender, e)
        'UpdatePanel1.Update()
    End Sub

    Sub fnSelectData()
        Try

            Dim strSessDtNm As String = Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = Request.QueryString("ModIndex")

            Dim Qty As Double = 0
            ' Dim chk As New CheckBox
            Dim txt As New HtmlInputText
            lblerrmsg.Text = ""
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
 

            For Each row In GVItems.Rows
                '  chk = CType(row.FindControl("ChkQty"), CheckBox)
                Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value

                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId=" & row.Cells(0).Text)
                '  If (chk.Checked) Then
                If (Qty > 0) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        ' lblerrmsg.Text &= row.Cells(0).Text & "- " & CType(row.FindControl("txtQty"), HtmlInputText).Value & ":"
                        dr("PartNumber") = row.Cells(1).Text
                        dr("Item") = row.Cells(2).Text
                        dr("ItemId") = row.Cells(0).Text
                        dr(strDetailFieldNm) = 0
                        Select Case strModIndex
                            Case 1 ' Sales Module - Sale Rate
                                dr("Rate") = row.Cells(6).Text
                            Case 2 ' Purchase Module - Purchase Rate
                                dr("Rate") = row.Cells(5).Text
                            Case 3 ' Stock Module - Stock Rate
                                dr("Rate") = row.Cells(7).Text
                        End Select

                        dr("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        dr("UOM") = row.Cells(10).Text
                        dr("UOMId") = row.Cells(4).Text
                        dr("amount") = dr("Rate") * dr("Qty")
                        dr("QtyReceived") = "0"
                        dr("UOMScale") = row.Cells(8).Text
                        dr("allowdeletion") = "0"
                        dt.Rows.Add(dr)
                    Else
                        If (drUpdate.Length >= 1) Then
                            drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                        End If
                    End If
                End If
            Next
            dt.AcceptChanges()

            Dim i As Int16
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode)
                If (drDel.Length >= 1) Then
                    For i = 0 To drDel.Length - 1
                        Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
                        dt.Rows(delIndex).Delete()
                    Next
                End If
            End If
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
        Catch ex As Exception
            lblerrmsg.Text = ex.Message & "9"
        End Try
    End Sub

    Protected Sub Button1_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles Button1.Click
        fnSelectData()
        'Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") IdeatecTransaction$ContentPlaceHolder1$hidGridFill');self.close();</script>")
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "$" & ConfigurationManager.AppSettings("ContentId") & "$hidGridFill');self.close();</script>")
    End Sub
End Class
