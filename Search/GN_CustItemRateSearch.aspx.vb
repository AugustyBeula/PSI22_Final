Imports System.Data
Partial Class Search_GN_CustItemRateSearch
    Inherits System.Web.UI.Page
    Dim HIDID As String
    Dim dbac As New DBAccess.DBAccess
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        Session("CustomerID") = Request.QueryString("CID")
        HIDID = Request.QueryString("GUID")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        AddHandler GRID.SelectGroupData, AddressOf Me.fnSelectGroupData
    End Sub
    Sub fnSelectGroupData(ByVal productgroup As String)
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        HIDID = Request.QueryString("GUID")
        Try
            Dim strSessDtNm As String = "SessCustRate" + "_" + HIDID ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "CustomerItemRateID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText

            Dim hidQuery As New HiddenField
            hidQuery = CType(Me.GRID.FindControl("hidQuery"), HiddenField)

            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")

            Dim dsItem As New DataSet
            Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess
            Dim strparam As String = ""
            'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 1)
            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, Request.QueryString("dt"), 1)
            'strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, productgroup, 0)
            'dsItem = dbac.fn_sp_DataSet("SP_00158_itemPricGroup", strparam)

            dsItem = dbac.fn_SQL_DataSet(hidQuery.Value)


            dt.Rows.Clear()
            Dim i As Int16
            If (Not dsItem Is Nothing) Then
                For i = 0 To dsItem.Tables(0).Rows.Count - 1
                    Dim drUpdate() As DataRow
                    drUpdate = dt.Select("ItemId='" & dsItem.Tables(0).Rows(i)("ItemId") & "'")
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = dsItem.Tables(0).Rows(i)("PartNumber")
                        dr("Item") = dsItem.Tables(0).Rows(i)("Name")
                        dr("ItemID") = dsItem.Tables(0).Rows(i)("itemid")

                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("ItemRate"))) Then
                            dr("ItemRate") = dsItem.Tables(0).Rows(i)("ItemRate")
                        Else
                            dr("ItemRate") = 0
                        End If
                        dr("LCustRate") = dsItem.Tables(0).Rows(i)("LCustRate")

                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("LCustDate"))) Then
                            dr("CustDate") = dsItem.Tables(0).Rows(i)("LCustDate")
                        Else
                            dr("CustDate") = 0
                        End If

                        If (Not IsDBNull(dsItem.Tables(0).Rows(i)("LCustDate"))) Then
                            dr("CustDate") = dsItem.Tables(0).Rows(i)("LCustDate")
                        Else
                            dr("CustDate") = ""
                        End If
                        dr("NCustRate") = 0
                        If dsItem.Tables(0).Rows(i)("LCustDate") = dbac.fn_LocalDt(Session("timeoffset")) Then
                            If (dsItem.Tables(0).Rows(i)("CustomerItemRateID")) > 0 Then
                                dr("CustomerItemRateID") = dsItem.Tables(0).Rows(i)("CustomerItemRateID")
                            Else
                                dr("CustomerItemRateID") = 0
                            End If
                        Else
                            dr("CustomerItemRateID") = 0
                        End If
                        dr("AllowDeletion") = 0
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                    End If
                Next
            End If
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")
                If (drDel.Length >= 1) Then
                    drDel(0).Delete()
                End If
            End If
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hid_GridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
    Sub fnSelectData()
        Dim srfn As New SearchFns()
        Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
        HIDID = Request.QueryString("GUID")
        Try
            Dim strSessDtNm As String = "SessCustRate" + "_" + HIDID ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "CustomerItemRateID" 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("GVitems")
            Dim intPartNumber, intItem, intItemid, intSaleRate, intCustRate As Int16
            Dim intCustDate, intItemRateID As Int16

            intItemRateID = srfn.GetGridViewColumnIndex(GVItems.Columns, "CustomerItemRateID")
            intPartNumber = srfn.GetGridViewColumnIndex(GVItems.Columns, "PartNumber")
            intItemid = srfn.GetGridViewColumnIndex(GVItems.Columns, "ItemID")
            intItem = srfn.GetGridViewColumnIndex(GVItems.Columns, "Name")
            intSaleRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "ItemRate")
            intCustRate = srfn.GetGridViewColumnIndex(GVItems.Columns, "LCustRate")
            intCustDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "LCustDate")
            '  dt.Rows.Clear()
            For Each row In GVItems.Rows
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("PartNumber") = row.Cells(intPartNumber).Text
                        dr("Item") = row.Cells(intItem).Text
                        dr("ItemId") = row.Cells(intItemid).Text
                        If (row.Cells(intSaleRate).Text) > 0 Then
                            dr("ItemRate") = row.Cells(intSaleRate).Text
                        Else
                            dr("ItemRate") = 0
                        End If
                        dr("LCustRate") = row.Cells(intCustRate).Text
                        If (row.Cells(intCustDate).Text.Trim <> "" And row.Cells(intCustDate).Text.Trim <> "&nbsp;") Then
                            dr("CustDate") = row.Cells(intCustDate).Text
                        Else
                            dr("CustDate") = ""
                        End If
                        dr("NCustRate") = 0
                        If row.Cells(intCustDate).Text = dbac.fn_LocalDt(Session("timeoffset")) Then
                            If (row.Cells(intItemRateID).Text) > 0 Then
                                dr("CustomerItemRateID") = row.Cells(intItemRateID).Text
                            Else
                                dr("CustomerItemRateID") = 0
                            End If
                        Else
                            dr("CustomerItemRateID") = 0
                        End If
                        dr("AllowDeletion") = 0
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)
                        'Else
                        '    If (drUpdate.Length >= 1) Then
                        '        drUpdate(0).Delete()
                        '        dt.AcceptChanges()
                        '    End If
                    End If
                End If
            Next
            dt.AcceptChanges()

            For Each row In GVItems.Rows
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("ItemId='" & row.Cells(intItemid).Text & "'")
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked = False) Then
                    If (drUpdate.Length >= 1) Then
                        drUpdate(0).Delete()
                        dt.AcceptChanges()
                    End If
                End If
            Next
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")
                If (drDel.Length >= 1) Then
                    drDel(0).Delete()
                End If
            End If
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.focus();window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hid_GridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub
End Class
