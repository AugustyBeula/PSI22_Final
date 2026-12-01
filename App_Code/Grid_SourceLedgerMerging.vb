Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_SourceLedgerMerging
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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SesssSourceLedgerMerging" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If
            ClearSession()
            objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)

            ClearSession()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
        ClearSession()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        ClearSession()
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)

        ClearSession()
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_FA_LedgerID As HiddenField = CType(headerRow.FindControl("txt_FA_LedgerID"), HiddenField)
            Dim dtSIM As DataTable = CType(HttpContext.Current.Session("SesssSourceLedgerMerging" + "_" + GID), DataTable)
            Dim dtDIM As DataTable = CType(HttpContext.Current.Session("SesssDestinationLedgerMerging" + "_" + GID), DataTable)

            Dim dr() As DataRow
            dr = dtSIM.Select("FA_LedgerID=" & txt_FA_LedgerID.Value)
            If (dr.Length >= 1) Then
                Cancel = False
                lblerrmsg.Text = "Ledger - Duplication"
            End If

            dr = dtDIM.Select("FA_LedgerID=" & txt_FA_LedgerID.Value)
            If (dr.Length >= 1) Then
                Cancel = False
                lblerrmsg.Text = "Ledger has been already selected in Destination Ledger"
            End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim dt As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dt = CType(HttpContext.Current.Session("SesssSourceLedgerMerging" + "_" + GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            Cancel = False
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
            Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SesssSourceLedgerMerging" + "_" + GID), DataTable)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SesssSourceLedgerMerging" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
        ClearSession()
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub DisabledGridAdd(ByVal cbotype As DropDownList)

    End Sub

    Private Sub ClearSession()
        Dim dtErrMsg As DataTable

        'Dim btnMerge As Button = CType(ParentObj.Parent.FindControl("btnMerge"), Button)
        'Dim pnlbtn As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlBtn"), UpdatePanel)
        'btnMerge.Enabled = False
        'pnlbtn.Update()

        Dim gvwgvwErrMsg As GridView = CType(ParentObj.Parent.FindControl("gvwErrMsg"), GridView)
        Dim lblerrmsg As Label = CType(ParentObj.Parent.FindControl("lblerrmsg"), Label)
        lblerrmsg.Text = ""

        If Not (HttpContext.Current.Session("ErrMsg") Is Nothing) Then
            dtErrMsg = CType(HttpContext.Current.Session("ErrMsg"), DataTable)
            dtErrMsg.Rows.Clear()
            dtErrMsg.AcceptChanges()
            HttpContext.Current.Session("ErrMsg") = dtErrMsg
        End If

        gvwgvwErrMsg.DataSource = dtErrMsg
        gvwgvwErrMsg.DataBind()

        Dim pnlErrMsg As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlErrMsg"), UpdatePanel)
        pnlErrMsg.Update()

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
