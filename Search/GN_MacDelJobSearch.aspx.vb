Imports System.Data
Imports System.Xml
Partial Class Search_GN_MacDelJobSearch
    Inherits System.Web.UI.Page
    Dim HidGuid As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        HidGuid = Request.QueryString("GUID")
        AddHandler GRID.SelectData, AddressOf Me.fnSelectData
        Session("sessionPopUpQuery") = " tmjobs.Customerid =" & Request.QueryString("customerid") & " and mMR.branchid=" & Session("branchid")
    End Sub

    Sub fnSelectData()
        Try
            Dim srfn As New SearchFns()
            Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm")
            Dim strnodenm As String
            Dim m_xmld As New XmlDocument
            Dim strSessDtNm As String
            HidGuid = Request.QueryString("GUID")
            m_xmld.Load(Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM")))
            strnodenm = "GD_MachineDelivery"
            strSessDtNm = m_xmld.SelectSingleNode("/GridViewDefinition/" & strnodenm & "/properties/SessionDtName").InnerText

            strSessDtNm = "SessMacDel" + "_" + HidGuid ' Request.QueryString("DtNm")
            Dim strDetailFieldNm As String = "SessMacDelId" + "_" + HidGuid 'Request.QueryString("DetailFieldNm")
            Dim strModIndex As String = "1" 'Request.QueryString("ModIndex")
            Dim Qty As Double = 0
            Dim txt As New HtmlInputText
            Dim row As GridViewRow
            Dim dt As New DataTable
            dt = CType(Session(strSessDtNm), DataTable)
            Dim GVItems As New GridView
            GVItems = Me.GRID.FindControl("DbGrid")

            Dim intJobNo, intJobNoId, intMachine, intMachineId, intSerialNo, intMDDetailID, intMRNNo, intMRNId, intMRNDate, intInvNo, intInvId, intAllowDeletion As Int16

            intJobNo = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA02__JobNo")
            intJobNoId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA05__JobID")
            intMachine = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA04__Machine")
            intMachineId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA03__MachineId")
            intSerialNo = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA09__SerialNo")
            intMRNNo = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA07__MRNNo")
            intMRNId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA06__MRNId")
            intMRNDate = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA08__MRNDate")
            intInvNo = srfn.GetGridViewColumnIndex(GVItems.Columns, "CA10__InvNo")
            intInvId = srfn.GetGridViewColumnIndex(GVItems.Columns, "IA11__InvID")
            intAllowDeletion = srfn.GetGridViewColumnIndex(GVItems.Columns, "AllowDeletion")

            For Each row In GVItems.Rows
                'If (Not CType(row.FindControl("txtQty"), HtmlInputText).Value Is Nothing) Then
                '    Qty = CType(row.FindControl("txtQty"), HtmlInputText).Value
                'Else
                '    Qty = 0
                'End If
                Dim drUpdate() As DataRow
                drUpdate = dt.Select("JobNoId='" & row.Cells(intJobNoId).Text & "'")
                'If (Qty > 0) Then
                If (CType(row.FindControl("chkSelect"), HtmlInputCheckBox).Checked = True) Then
                    If (drUpdate.Length <= 0) Then
                        Dim dr As DataRow = dt.NewRow()
                        dr("JobNo") = row.Cells(intJobNo).Text
                        dr("JobNoId") = row.Cells(intJobNoId).Text
                        dr("Machine") = row.Cells(intMachine).Text
                        dr("MachineId") = row.Cells(intMachineId).Text
                        dr("SerialNo") = row.Cells(intSerialNo).Text
                        dr("MDDetailID") = 0
                        dr("MRNNo") = row.Cells(intMRNNo).Text
                        dr("MRNId") = row.Cells(intMRNId).Text
                        dr("MRNDate") = row.Cells(intMRNDate).Text
                        dr("InvNo") = 0
                        If (row.Cells(intInvNo).Text.Trim <> "" And row.Cells(intInvNo).Text.Trim <> "&nbsp;") Then
                            dr("InvNo") = row.Cells(intInvNo).Text
                        Else
                            dr("InvNo") = ""
                        End If
                        dr("InvId") = "0"
                        ' If (row.Cells(intInvId).Text.Trim <> "" And row.Cells(intInvId).Text.Trim <> "&nbsp;") Then
                        If CInt(intInvId) > 0 Then
                            dr("InvId") = row.Cells(intInvId).Text
                        Else
                            dr("InvId") = "0"
                        End If
                        'dr("InvNo") = row.Cells(intInvNo).Text
                        'dr("InvId") = row.Cells(intInvId).Text
                        dr("AllowDeletion") = "0"
                        dr(strCurrentMode) = "I"
                        dt.Rows.Add(dr)

                    Else
                        If (drUpdate.Length >= 1) Then
                            drUpdate(0).Delete()
                            dt.AcceptChanges()
                        End If
                    End If

                End If
                'If (drUpdate.Length >= 1) Then
                '    drUpdate(0)("Qty") = CType(row.FindControl("txtQty"), HtmlInputText).Value
                '    drUpdate(0)("Amount") = drUpdate(0)("rate") * drUpdate(0)("qty")
                '    If (drUpdate(0)(strCurrentMode).ToString.ToLower = "n") Then
                '        drUpdate(0)(strCurrentMode) = "U"
                '    End If
                'End If
            Next
            dt.AcceptChanges()
            If (dt.Rows.Count >= 1) Then
                Dim drDel() As DataRow
                drDel = dt.Select(strCurrentMode & "='X'")
                If (drDel.Length >= 1) Then
                    drDel(0).Delete()
                End If
            End If
            'srfn.sb_DataTblFilter(dt, "Qty")

            '   srfn.sb_DataTblDelete(dt, "Qty", "SessPOID", "PODetailId", "allowdeletion")
            dt.AcceptChanges()
            Session(strSessDtNm) = dt
            Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.postBackHiddenField('" & ConfigurationManager.AppSettings("TransactionId") & "_" & ConfigurationManager.AppSettings("ContentId") & "_hidGridFill');self.close();</script>")
        Catch ex As Exception
            Dim lblerr As Label
            lblerr = CType(GRID.FindControl("lblerrmsg"), Label)
            lblerr.Text = ex.Message
        End Try
    End Sub

End Class
