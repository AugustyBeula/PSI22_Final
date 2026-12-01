Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_AdhocStockIN
    Dim ParentObj As System.Web.UI.Control
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            Dim cbotype As DropDownList = CType(ParentObj.Parent.FindControl("cboType"), DropDownList)
            If cbotype.SelectedValue = 1 Then
                GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
            Else
                GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidid As HiddenField = CType(ParentObj.Parent.FindControl("hid_id"), HiddenField)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable

            If (hidid.Value <> "0" And HttpContext.Current.Session("AdhocStockINflag") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_01265_S_AdhocStkIN", dbac.fn_concat("AdhocStockInID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0))
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessAdhocStockIN" + "_" + GID) = dt

                Dim i As Integer, bolAllowDelete As Boolean

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

                If Not bolAllowDelete Then
                    Dim amdvc As Object, btnDelete As HtmlInputButton
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
        ParentObj = varParentObj
    End Sub
    Sub sb_AferRowAdd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal intRowIndex As Int16)

    End Sub
    Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessAdhocStockIN" + "_" + GID), DataTable)
            Dim dritem() As DataRow
            If dt.Rows.Count > 0 Then
                dritem = dt.Select("ItemID=" & txtitemID.Value)
                If (dritem.Length >= 1) Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
