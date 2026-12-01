Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_ExchangeRate
    Dim ParentObj As System.Web.UI.Control
    Dim ds As New DataSet
    Dim strparam As String = ""
    Dim dbac As New DBAccess.DBAccess
    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ds As DataSet
            Dim dt As New DataTable
            Dim hid_Id As HiddenField = CType(ParentObj.Parent.FindControl("hid_id"), HiddenField)
            If (HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Session("ExchangeRateflag") <> Nothing) Then
                strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, hid_Id.Value, 0)
                ds = dbac.fn_sp_DataSet("SP_01285_S_ExchangeRate", strparam)
                'ds = dbac.fn_sp_DataSet("SP_01286_S_ExchangeRatesLoadtemp", strparam)
                dt = ds.Tables(0)
                HttpContext.Current.Session("SessExRate") = dt
            End If
        Catch ex As Exception
        End Try
    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
        ParentObj = varParentObj
    End Sub
    Sub sb_AferRowAdd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal intRowIndex As Int16)
        'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
        'Dim PartNumber As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        'Dim ScriptManager As ScriptManager = ParentObj.Parent.FindControl("ScriptManager1")
        'ScriptManager.SetFocus(PartNumber)
    End Sub
    Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim txtCurrencyID As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_CurrencyID"), Usr_Ctrl_SearchListVer2)
        Dim txtCurrencyID As HiddenField = CType(headerRow.FindControl("txt_CurrencyID"), HiddenField)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessExRate"), DataTable)
        Dim dritem() As DataRow
        If dt.Rows.Count > 0 Then
            dritem = dt.Select("Currency_ID=" & txtCurrencyID.Value)
            If (dritem.Length >= 1) Then
                Cancel = False
                lblerrmsg.Text = "Currency - Duplication"
            End If
        End If
    End Sub
End Class
