Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_Items
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim objGridGen As New GridGen
    Dim lblerrmsg1 As Label

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessMulItem" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            objGridGen.sb_FocusTxt("txt_Code", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        objGridGen.sb_FocusTxt("txt_Code", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusTxt("txt_Code", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        objGridGen.sb_FocusTxt("txt_Code", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        'ParentObj = intRow
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("THIRDLEVEL"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("SECONDLEVEL"), usrctrl_IdeaGridVer21)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtcode As TextBox = CType(headerRow.FindControl("txt_Code"), TextBox)
            Dim dtMulItem As DataTable = CType(HttpContext.Current.Session("SessMulItem" + "_" + GID), DataTable)
            Dim dr() As DataRow
            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(1).Text = txtcode.Text Then
                    Cancel = False
                    lblerrmsg.Text = "Code - Duplication"
                    Exit For
                End If
            Next


            'dr = dtMulItem.Select("Code ='" & txtcode.Text & "'")
            'If dr.Length > 0 Then
            '    Cancel = False
            '    lblerrmsg.Text = "Code - Duplication"
            'End If
            'Cancel = True
        Catch ex As Exception
            'lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Cancel = True
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        objGridGen.sb_FocusTxt("txt_Code", ParentObj, usrctrlSecondLevel)
        'Cancel = True
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessMulItem" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("THIRDLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("SECONDLEVEL"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
