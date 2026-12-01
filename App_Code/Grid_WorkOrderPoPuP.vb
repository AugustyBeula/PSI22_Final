Imports Microsoft.VisualBasic

Public Class Grid_WorkOrderPoPuP
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            HideCol()
            Dim cbotype As HiddenField = CType(ParentObj.Parent.FindControl("hidPropertyid"), HiddenField)
            If cbotype.Value = 1 Then
                objGridGen.sb_FocusDDL("txt_PorPItemName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 2 Then
                objGridGen.sb_FocusDDL("txt_PorRName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 3 Then
                objGridGen.sb_FocusDDL("txt_PorHModule", ParentObj, usrctrlSecondLevel)
            End If

            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'Dim hidRightsRate As HiddenField
            'hidRightsRate = CType(amdvc.FindControl("hid_Rights"), HiddenField)
            'Dim strRights As String = hidRightsRate.Value
            'Dim arRights = strRights.Split("_")
            'Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_PoPRate"), TextBox)

            'If (arRights(6).ToLower = "y") Then
            '    txt_Rate.Attributes.Remove("disabled")
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim cbotype As HiddenField = CType(ParentObj.Parent.FindControl("hidPropertyid"), HiddenField)
            If cbotype.Value = 1 Then
                objGridGen.sb_FocusDDL("txt_PorPItemName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 2 Then
                objGridGen.sb_FocusDDL("txt_PorRName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 3 Then
                objGridGen.sb_FocusDDL("txt_PorHModule", ParentObj, usrctrlSecondLevel)
            End If

            objGridGen.sbSelectMaxUomScale("SessWOPoPuP" & "_" & GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim cbotype As HiddenField = CType(ParentObj.Parent.FindControl("hidPropertyid"), HiddenField)
            If cbotype.Value = 1 Then
                objGridGen.sb_FocusDDL("txt_PorPItemName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 2 Then
                objGridGen.sb_FocusDDL("txt_PorRName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 3 Then
                objGridGen.sb_FocusDDL("txt_PorHModule", ParentObj, usrctrlSecondLevel)
            End If

            objGridGen.sbSelectMaxUomScale("SessWOPoPuP" & "_" & GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim cbotype As HiddenField = CType(ParentObj.Parent.FindControl("hidPropertyid"), HiddenField)
            If cbotype.Value = 1 Then
                objGridGen.sb_FocusDDL("txt_PorPItemName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 2 Then
                objGridGen.sb_FocusDDL("txt_PorRName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 3 Then
                objGridGen.sb_FocusDDL("txt_PorHModule", ParentObj, usrctrlSecondLevel)
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            Dim cbotype As HiddenField = CType(ParentObj.Parent.FindControl("hidPropertyid"), HiddenField)
            If cbotype.Value = 1 Then
                objGridGen.sb_FocusDDL("txt_PorPItemName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 2 Then
                objGridGen.sb_FocusDDL("txt_PorRName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 3 Then
                objGridGen.sb_FocusDDL("txt_PorHModule", ParentObj, usrctrlSecondLevel)
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete

    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit

    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try
            Dim cbotype As HiddenField = CType(ParentObj.Parent.FindControl("hidPropertyid"), HiddenField)
            If cbotype.Value = 1 Then
                objGridGen.sb_FocusDDL("txt_PorPItemName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 2 Then
                objGridGen.sb_FocusDDL("txt_PorRName", ParentObj, usrctrlSecondLevel)
            ElseIf cbotype.Value = 3 Then
                objGridGen.sb_FocusDDL("txt_PorHModule", ParentObj, usrctrlSecondLevel)
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessWOPoPuP" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim cbotype As HiddenField = CType(ParentObj.Parent.FindControl("hidPropertyid"), HiddenField)

            If cbotype.Value = 1 Then
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(2).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(2).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(4).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(4).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(5).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(5).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(6).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(6).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(6).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(7).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(7).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(7).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(8).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(8).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(8).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(9).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(9).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(9).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(10).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(10).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(10).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(11).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(11).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(11).FooterStyle.CssClass = "hiddencol"
            ElseIf cbotype.Value = 2 Then
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(2).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(2).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(4).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(4).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(6).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(6).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(6).FooterStyle.CssClass = "viscol"

                GVIdeaGrid.Columns(7).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(7).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(7).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(8).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(8).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(8).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(9).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(9).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(9).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(10).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(10).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(10).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(11).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(11).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(11).FooterStyle.CssClass = "hiddencol"
            ElseIf cbotype.Value = 3 Then
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(2).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(2).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(4).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(4).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(5).FooterStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(6).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(6).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(6).FooterStyle.CssClass = "hiddencol"

                GVIdeaGrid.Columns(7).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(7).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(7).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(8).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(8).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(8).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(9).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(9).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(9).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(10).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(10).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(10).FooterStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(11).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(11).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(11).FooterStyle.CssClass = "viscol"
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    'Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    'End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
