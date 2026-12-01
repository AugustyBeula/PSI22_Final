Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_DestinationCustomer
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim lblErrorMsg As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim objGridGen As New GridGen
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
            dt = CType(HttpContext.Current.Session("SessDesCustMerging" + "_" + GID), DataTable)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        objGridGen.sb_FocusDDL("txt_desCustomer", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("txt_desCustomer", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        objGridGen.sb_FocusDDL("txt_desCustomer", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrCtrl As New UserControl
            Dim usrCtrl1 As New UserControl

            usrCtrl = CType(ParentObj.FindControl("FOURTHLEVEL"), UserControl)
            usrCtrl1 = CType(usrCtrl.FindControl("SecondLevel"), UserControl)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrCtrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblErrMsg As Label = CType(usrCtrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow


            Dim txt_desCustomerID As HiddenField = CType(headerRow.FindControl("txt_desCustomerID"), HiddenField)
            Dim dtSrcCustomer As DataTable = CType(HttpContext.Current.Session("SessSrcCustMerging" + "_" + GID), DataTable)
            Dim dtDesCustomer As DataTable = CType(HttpContext.Current.Session("SessDesCustMerging" + "_" + GID), DataTable)

            If Not dtDesCustomer Is Nothing Then
                If dtDesCustomer.Rows.Count >= 1 Then
                    Cancel = False
                    lblErrMsg.Text = "Only one destinaion customer allowed"
                End If
            End If

            If Not dtSrcCustomer Is Nothing Then
                If dtSrcCustomer.Rows.Count > 0 Then
                    For intLoop As Integer = 0 To dtSrcCustomer.Rows.Count - 1
                        'Dim drRow() As DataRow
                        'drRow = dtSrcCustomer.Select("srcCustomerID =" & txt_desCustomerID.Value)

                        If Val(dtSrcCustomer.Rows(intLoop)("srcCustomerID")) = txt_desCustomerID.Value Then
                            Cancel = False
                            lblErrMsg.Text = "Customer has been already selected in source"
                        End If
                        'If drRow.Length > 0 Then
                        '    Cancel = False
                        '    lblErrMsg.Text = "Customer has been already selected in source"
                        'End If
                    Next
                End If
            End If
            
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete

    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit

    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear

    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessDesCustMerging" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("FOURTHLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        objGridGen.sb_FocusDDL("txt_desCustomer", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
