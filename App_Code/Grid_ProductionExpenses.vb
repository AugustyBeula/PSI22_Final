Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_ProductionExpenses
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As New System.Web.UI.Control
    Dim objGridGen As New GridGen
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As New Label

    

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(HttpContext.Current.Session("SessProdExpenses" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("ProductionExpensesID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("USP_50036_S_ProductionExpenses")
                    astrNme.Add("ProductionExpenses")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        dt = ds.Tables("ProductionExpenses1")
                        HttpContext.Current.Session("SessProdExpenses" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessProdExpenses" + "_" + GID)
                        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            Dim intIndex As Integer, bolAllowDelete As Boolean
            For intIndex = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
                    If dt.Rows(intIndex)("AllowDeletion") > 0 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                End If
            Next
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If bolAllowDelete = False Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            Dim GVIdeaGrid As GridView
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtJobid As HiddenField = CType(headerRow.FindControl("txt_JobID"), HiddenField)
            Dim txtJobItemId As HiddenField = CType(headerRow.FindControl("txt_JobItemID"), HiddenField)
            Dim txtStageID As HiddenField = CType(headerRow.FindControl("txt_StageID"), HiddenField)
            Dim txt_ProdExpID As HiddenField = CType(headerRow.FindControl("txt_ProductionOExpensesid"), HiddenField)
            Dim dtProdExp As DataTable = CType(HttpContext.Current.Session("SessProdExpenses" + "_" + GID), DataTable)
            Dim dr() As DataRow
            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtJobid.Value And GVIdeaGrid.Rows(intIndex).Cells(4).Text = txtJobItemId.Value And GVIdeaGrid.Rows(intIndex).Cells(6).Text = txtStageID.Value And GVIdeaGrid.Rows(intIndex).Cells(8).Text = txt_ProdExpID.Value Then
                    Cancel = False
                    lbex.Text = "Job No,Job Item,Stage,ProductionExpenses Name - Duplication"
                    Exit For
                End If
            Next


            'dr = dtProdExp.Select("JobID=" & txtJobid.Value & " AND OtherID=" & txt_ProdExpID.Value)

            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lbex.Text = "Production Expenses Name- Duplication"
            'End If
        Catch ex As Exception
            lbex.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim dt As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        dt = CType(HttpContext.Current.Session("SessProdExpenses" + "_" + GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            lbex.Text = "Job No " & dt.Rows(intRow)("JobNo") & " : " & "cannot be removed"
            Cancel = False
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit

    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Cancel = True
        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessProdExpenses" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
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
