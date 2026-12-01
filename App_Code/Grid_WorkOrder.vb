Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_WorkOrder
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim grdWOItems As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session(fnSessionNm), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")

            If Not ID Is Nothing And Not HttpContext.Current.Session("WorkOrderFlag") Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("WorkOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("SP_10152_S_WorkOrder")
                    astrNme.Add("dtWO")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        dt = ds.Tables("dtWO1")
                        HttpContext.Current.Session(fnSessionNm) = dt
                        usrctrlSecondLevel.GridViewDataBind(fnSessionNm)
                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            Dim intIndex As Integer, bolAllowDelete As Boolean
            For intIndex = 0 To dt.Rows.Count - 1
                If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
                    If dt.Rows(intIndex)("AllowDeletion") = 1 Then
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

            objGridGen.sbSelectMaxUomScale(fnSessionNm, grdWOItems)

            DisabledGridCol()
            objGridGen.sbSelectMaxUomScale("SessWO" & "_" & GID, grdWOItems)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        objGridGen.sb_FocusDDL("txtPartNumber", ParentObj, usrctrlSecondLevel)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sbSelectMaxUomScale("SessWO" & "_" & GID, grdWOItems)
        DisabledGridCol()

    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sb_FocusDDL("txtPartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessWO" & "_" & GID, grdWOItems)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sb_FocusDDL("txtPartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessWO" & "_" & GID, grdWOItems)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim hidOptWOVsItem As HiddenField = CType(ParentObj.Parent.FindControl("hidOptWOVsItem"), HiddenField)

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdWOItems"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            If hidOptWOVsItem.Value = "ONE" Then
                Dim dt As DataTable
                dt = CType(HttpContext.Current.Session("SessWO" & "_" & GID), DataTable)
                If dt.Rows.Count >= 1 Then
                    lblerrmsg.Text = "Only One Item is allowed for a Work Order."
                    Cancel = False
                    Exit Try
                End If
            End If

            Cancel = CheckDuplicate()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Cancel = True

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdWOItems"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable
            dt = CType(HttpContext.Current.Session("SessWO" & "_" & GID), DataTable)
            If dt.Rows(intRow)("AllowDeletion") = 1 Then
                Cancel = False
                lblerrmsg.Text = dt.Rows(intRow)("PartNumber") & " : " & "cannot be removed, Job Card already raised"
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit

    End Sub


    Private Function CheckDuplicate() As Boolean
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("grdWOItems"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txtSODetailId As HiddenField = CType(headerRow.FindControl("txtSODetailId"), HiddenField)
        Dim txtItemid As HiddenField = CType(headerRow.FindControl("txtItemid"), HiddenField)

        Dim dtWO As DataTable = CType(HttpContext.Current.Session(fnSessionNm), DataTable)
        Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
        Dim dr() As DataRow


        'Umai 29-oct-2014 Avoid duplication
        Dim intIndex As Integer
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            If cboAgainst.SelectedValue = "1" Then
                If GVIdeaGrid.Rows(intIndex).Cells(6).Text = txtItemid.Value Then
                    lblerrmsg.Text = "Item - Duplication"
                    Return False
                End If
            Else
                If GVIdeaGrid.Rows(intIndex).Cells(9).Text = txtSODetailId.Value Then
                    lblerrmsg.Text = "Item - Duplication"
                    Return False
                End If
            End If
        Next

        'If cboAgainst.SelectedValue = 1 Then
        '    dr = dtWO.Select("ItemID=" & txtItemid.Value)
        '    If (dr.Length >= 1) Then
        '        lblerrmsg.Text = "Item - Duplication"
        '        Return False
        '    End If
        'Else
        '    dr = dtWO.Select("SODetailId=" & txtSODetailId.Value)
        '    If (dr.Length >= 1) Then
        '        lblerrmsg.Text = "Item - Duplication"
        '        Return False
        '    End If
        'End If

        Return True
    End Function

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
            'Cancel = CheckDuplicate()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        objGridGen.sb_FocusDDL("txtPartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessWO" & "_" & GID, grdWOItems)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessWO" & "_" & GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        grdWOItems = CType(ParentObj.FindControl("grdWOItems"), UserControl)
        usrctrlSecondLevel = CType(grdWOItems.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        DisabledGridCol()
        objGridGen.sb_FocusDDL("txtPartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessWO" & "_" & GID, grdWOItems)
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    'Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    'End Sub

    Public Sub DisabledGridCol()
        Try
            Dim inti As Integer
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim hidOptWOVsSO As HiddenField = CType(ParentObj.Parent.FindControl("hidOptWOVsSO"), HiddenField)
            Dim hidOptWODelDate As HiddenField = CType(ParentObj.Parent.FindControl("hidOptWODelDate"), HiddenField)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            If cboAgainst.SelectedValue = 1 Or hidOptWOVsSO.Value = "One" Then
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
            Else
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
            End If

            If hidOptWODelDate.Value = "COMMON" Then
                GVIdeaGrid.Columns(14).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(14).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(14).FooterStyle.CssClass = "hiddencol"
            Else
                GVIdeaGrid.Columns(14).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(14).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(14).FooterStyle.CssClass = "viscol"
            End If

            headerRow.Cells(headerRow.Cells.Count - 14).Enabled = False
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = False

            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                headerRow.Cells(headerRow.Cells.Count - 14).Enabled = False
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 14).Enabled = False
            Next

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class