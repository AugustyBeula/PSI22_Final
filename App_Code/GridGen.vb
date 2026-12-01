Imports Microsoft.VisualBasic
Imports System.Data

Public Class GridGen

    Public Sub sb_CssTxt(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(IG.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        txt_Ctrl.CssClass = "txtbox_bold"
    End Sub
    Sub sb_CssTxtClear(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(IG.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        txt_Ctrl.CssClass = "txtbox"
    End Sub

    Public Sub sb_FocusTxt(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(IG.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As TextBox = CType(headerRow.FindControl(StrctrlNm), TextBox)
        Dim scr As ScriptManager = ParentObj.FindControl("scriptmanager1")
        scr.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_FocusDDL(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(IG.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        Dim scr As ScriptManager = ScriptManager.GetCurrent(ParentObj.Page)
        If scr IsNot Nothing AndAlso pn IsNot Nothing Then scr.SetFocus(pn)
    End Sub
    Sub sb_CssDDL(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(IG.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        pn.CssClass = "txtbox_bold"
    End Sub
    Sub sb_CssDDLClear(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(IG.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        pn.CssClass = "txtbox"
    End Sub
    Sub sb_FocusBtn(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim btn_Ctrl As Button = CType(IG.FindControl(StrctrlNm), Button)
        Dim scrScriptManger As ScriptManager = ScriptManager.GetCurrent(ParentObj.Page)
        If scrScriptManger IsNot Nothing AndAlso btn_Ctrl IsNot Nothing Then scrScriptManger.SetFocus(btn_Ctrl)
    End Sub
    Sub sb_Focusdd(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(IG.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_Ctrl As DropDownList = CType(headerRow.FindControl(StrctrlNm), DropDownList)
        Dim scr As ScriptManager = ScriptManager.GetCurrent(ParentObj.Page)
        If scr IsNot Nothing AndAlso txt_Ctrl IsNot Nothing Then scr.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_FocuscboParent(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim txt_Ctrl As DropDownList = CType(ParentObj.FindControl(StrctrlNm), DropDownList)
        Dim scrScriptManger As ScriptManager = ScriptManager.GetCurrent(ParentObj.Page)
        If scrScriptManger IsNot Nothing AndAlso txt_Ctrl IsNot Nothing Then scrScriptManger.SetFocus(txt_Ctrl)
    End Sub
    Sub sb_FocusDDLParent(ByVal StrctrlNm As String, ByRef ParentObj As System.Web.UI.Control, ByRef IG As usrctrl_IdeaGridVer21)
        Dim GVIdeaGrid As GridView
        Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(ParentObj.FindControl(StrctrlNm), Usr_Ctrl_SearchListVer2)
        Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
        Dim scr As ScriptManager = ScriptManager.GetCurrent(ParentObj.Page)
        If scr IsNot Nothing AndAlso pn IsNot Nothing Then scr.SetFocus(pn)
    End Sub
    Function IsColumnExists(ByVal Dt As DataTable, ByVal ColumnName As String) As Boolean
        Try

            Dim strName As String
            strName = Dt.Columns(ColumnName).ColumnName
            Return True
        Catch ex As Exception
            Return False
        End Try

    End Function
    'Sub sbSelectMaxUomScale(ByVal SessDtNm As String, ByRef IG As System.Web.UI.Control)
    '    Try
    '        Dim hidMaxUomScale As HiddenField = CType(IG.FindControl("hidMaxUomScale"), HiddenField)
    '        Dim dtuom As New DataTable
    '        If (Not HttpContext.Current.Session(SessDtNm) Is Nothing) Then
    '            dtuom = CType(HttpContext.Current.Session(SessDtNm), DataTable)
    '            If (dtuom.Rows.Count > 0) Then
    '                Dim aruom(dtuom.Rows.Count) As Int16
    '                Dim lindex As Int16
    '                For lindex = 0 To dtuom.Rows.Count - 1

    '                    If IsColumnExists(dtuom, "uomscale") Then
    '                        If (Not IsDBNull(dtuom.Rows(lindex)("uomscale"))) Then
    '                            aruom(lindex) = dtuom.Rows(lindex)("uomscale")
    '                        Else
    '                            aruom(lindex) = 0
    '                        End If
    '                    Else
    '                        If (Not IsDBNull(dtuom.Rows(lindex)("scale"))) Then
    '                            aruom(lindex) = dtuom.Rows(lindex)("scale")
    '                        Else
    '                            aruom(lindex) = 0
    '                        End If
    '                    End If
    '                Next
    '                Array.Sort(aruom)
    '                Array.Reverse(aruom)
    '                hidMaxUomScale.Value = aruom(0)
    '            Else
    '                hidMaxUomScale.Value = "0"
    '            End If
    '        Else
    '            hidMaxUomScale.Value = "0"
    '            'End If
    '        End If

    '    Catch ex As Exception
    '        Dim lbex As Label = CType(IG.FindControl("lblerrmsg"), Label)
    '        lbex.Text = ex.Message
    '    End Try
    'End Sub

    Sub sbSelectMaxUomScale(ByVal SessDtNm As String, ByRef IG As System.Web.UI.Control)
        Try
            Dim hidMaxUomScale As HiddenField = CType(IG.FindControl("hidMaxUomScale"), HiddenField)
            Dim dtuom As New DataTable
            If (Not HttpContext.Current.Session(SessDtNm) Is Nothing) Then
                dtuom = CType(HttpContext.Current.Session(SessDtNm), DataTable)
                If (dtuom.Rows.Count > 0) Then
                    Dim aruom(dtuom.Rows.Count) As Int16
                    Dim lindex As Int16
                    For lindex = 0 To dtuom.Rows.Count - 1

                        If IsColumnExists(dtuom, "uomscale") Then
                            If (Not IsDBNull(dtuom.Rows(lindex)("uomscale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("uomscale")
                            Else
                                aruom(lindex) = 0
                            End If
                        Else
                            If (Not IsDBNull(dtuom.Rows(lindex)("scale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("scale")
                            Else
                                aruom(lindex) = 0
                            End If
                        End If
                    Next
                    Array.Sort(aruom)
                    Array.Reverse(aruom)
                    hidMaxUomScale.Value = aruom(0)
                Else
                    hidMaxUomScale.Value = "0"
                End If
            Else
                hidMaxUomScale.Value = "0"
                'End If
            End If

        Catch ex As Exception
            Dim lbex As Label = CType(IG.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub sbSelectMaxBaseUomScale(ByVal SessDtNm As String, ByRef IG As System.Web.UI.Control)
        Try
            Dim hidMaxBaseUomScale As HiddenField = CType(IG.FindControl("hidMaxBaseUomScale"), HiddenField)
            Dim dtuom As New DataTable
            If (Not HttpContext.Current.Session(SessDtNm) Is Nothing) Then
                dtuom = CType(HttpContext.Current.Session(SessDtNm), DataTable)
                If (dtuom.Rows.Count > 0) Then
                    Dim aruom(dtuom.Rows.Count) As Int16
                    Dim lindex As Int16
                    For lindex = 0 To dtuom.Rows.Count - 1

                        If IsColumnExists(dtuom, "BaseUomScale") Then
                            If (Not IsDBNull(dtuom.Rows(lindex)("Baseuomscale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("Baseuomscale")
                            Else
                                aruom(lindex) = 0
                            End If
                        Else
                            If (Not IsDBNull(dtuom.Rows(lindex)("Basescale"))) Then
                                aruom(lindex) = dtuom.Rows(lindex)("Basescale")
                            Else
                                aruom(lindex) = 0
                            End If
                        End If
                    Next
                    Array.Sort(aruom)
                    Array.Reverse(aruom)
                    hidMaxBaseUomScale.Value = aruom(0)
                Else
                    hidMaxBaseUomScale.Value = "0"
                End If
            Else
                hidMaxBaseUomScale.Value = "0"
                'End If
            End If

        Catch ex As Exception
            Dim lbex As Label = CType(IG.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

    Sub sbSelectMaxAmountScale(ByVal SessDtNm As String, ByRef IG As System.Web.UI.Control)
        Try
            Dim hidMaxUomScale As HiddenField = CType(IG.FindControl("hidMaxUomScale"), HiddenField)
            hidMaxUomScale.Value = "2"
        Catch ex As Exception
            Dim lbex As Label = CType(IG.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub

End Class
