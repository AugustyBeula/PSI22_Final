Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_JobCardStagePlan
    Implements ITIdeaGRIDEvents

    Dim dbac As New DBAccess.DBAccess
    Dim lblerrmsg1 As Label
    Dim strparam As String
    Dim ParentObj As Object
    Dim objSL As Object
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim intRow As Int16

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Dim dt As DataTable
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dtSessJCStage As New DataTable

            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim bolAllowDelete As Boolean = True
            Dim bolAllowUpdate As Boolean = True
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)

            Dim hidJobcardVsItems As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsItems"), HiddenField)

            Dim hidPrint As HiddenField = CType(ParentObj.Parent.FindControl("hidPrint"), HiddenField)

            '''sathish
            ' ''If Not HttpContext.Current.Session("SessJCStageGridTemp") Is Nothing Then
            ' ''    HttpContext.Current.Session("SessJCStageGrid") = HttpContext.Current.Session("SessJCStageGridTemp")
            ' ''End If

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            If UCase(hidJobcardVsItems.Value) = "ONE" Then
                If (HttpContext.Current.Session("MfgJobCardflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                    Dim ds As DataSet
                    ds = dbac.fn_sp_DataSet("SP_02249_S_Job", dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                    dt = ds.Tables(3)
                    If dt.Rows.Count > 0 Then
                        HttpContext.Current.Session("SessJCStageGrid" & "_" & GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessJCStageGrid" & "_" & GID)
                    End If
                End If
            End If

            loadDropdown()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            loadDropdown()
            sbUpdateRMInvGrid()
            objGridGen.sb_FocusDDL("txt_StageName", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("grdStagePlan"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObjCal(ByRef varParentObj As System.Web.UI.Control)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("grdStagePlan"), UserControl)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Function fnIIsDBNull(ByVal objField As Object, Optional ByVal objReturn As Object = "") As Object
        Try
            If IsDBNull(objField) Then
                Return objReturn
            Else
                Return objField
            End If
        Catch ex As Exception
            Return objReturn
        End Try
    End Function

    Private Sub sbUpdateRMInvGrid()
        Dim dtInvJobStage As New DataTable
        Dim strLastPartNumber As String = ""
        Dim intLoop As Integer
        Dim dtJS As DataTable
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Try
            dtJS = CType(HttpContext.Current.Session("SessJCStageGrid" & "_" & GID), DataTable)

            Dim cboBaseItems As DropDownList = CType(ParentObj.Parent.FindControl("cboBaseItems"), DropDownList)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            Dim grdInvJobStage As GridView = CType(ParentObj.Parent.FindControl("grdInvJobStage"), GridView)
            Dim uplInvRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplInvRMGrid"), UpdatePanel)

            dtInvJobStage = HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID)

            For intLoop = 0 To dtJS.Rows.Count - 1
                If dtInvJobStage.Rows.Count > 0 Then
                    Dim drRow() As DataRow
                    'Nathan 13-Mar-2010
                    Dim strBrseItemID As String = cboBaseItems.SelectedItem.Value
                    Dim strBaseItemSplit() As String = strBrseItemID.Split("^")
                    'Nathan 
                    If cboAgainst.SelectedItem.Value = 1 Then
                        drRow = dtInvJobStage.Select("BaseItemID = " & strBaseItemSplit(0) & " AND StageID = " & dtJS.Rows(intLoop)("StageID"))
                    Else
                        drRow = dtInvJobStage.Select("BaseItemID = " & strBaseItemSplit(0) & " AND StageID = " & dtJS.Rows(intLoop)("StageID") & " AND RefDetailID = " & dtJS.Rows(intLoop)("RefDetailID"))
                    End If
                    If drRow.Length > 0 Then
                        drRow(0)("ProductionType") = dtJS.Rows(intLoop)("ProductionType")
                        drRow(0)("ProductionType_id") = dtJS.Rows(intLoop)("ProductionType_id")
                        drRow(0)("ProductionPoint") = dtJS.Rows(intLoop)("ProductionPoint")
                        drRow(0)("ProductionPointID") = dtJS.Rows(intLoop)("ProductionPointID")

                        dtInvJobStage.AcceptChanges()
                    Else
                        dtInvJobStage.ImportRow(dtJS.Rows(intLoop))
                        dtInvJobStage.AcceptChanges()
                    End If
                Else
                    dtInvJobStage.ImportRow(dtJS.Rows(intLoop))
                    dtInvJobStage.AcceptChanges()
                End If
            Next

            dtInvJobStage.AcceptChanges()
            grdInvJobStage.DataSource = dtInvJobStage
            grdInvJobStage.DataBind()
            uplInvRMGrid.Update()
            HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID) = dtInvJobStage

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("txt_StageName", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        objGridGen.sb_FocusDDL("txt_StageName", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Try
            sbUpdateRMInvGrid()
            loadDropdown()
            objGridGen.sb_FocusDDL("txt_StageName", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdStagePlan"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtStageID As HiddenField = CType(headerRow.FindControl("txt_StageID"), HiddenField)

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessJCStageGrid" & "_" & GID), DataTable)
            Dim drStage() As DataRow
            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtStageID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Stage - Duplication"
                    Exit For
                End If
            Next

            'If dt.Rows.Count > 0 Then
            '    drStage = dt.Select("StageID=" & txtStageID.Value)
            '    If (drStage.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Stage - Duplication"
            '    End If
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Dim dtInvJobStageGrid As DataTable
        Dim dtInvJobStageGridID As String
        Dim intLoop As Integer
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("grdStagePlan"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
        Dim dtJS As DataTable
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Try

            Cancel = True
            dtJS = CType(HttpContext.Current.Session("SessJCStageGrid" & "_" & GID), DataTable)
            If fnIIsDBNull(dtJS.Rows(intRow)("AllowDeletion"), 0) = 1 Then
                Cancel = False
                lblerrmsg.Text = "Stage - Already Referred"
            End If

            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            Dim grdInvJobStage As GridView = CType(ParentObj.Parent.FindControl("grdInvJobStage"), GridView)
            Dim uplInvRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplInvRMGrid"), UpdatePanel)

            dtInvJobStageGrid = CType(HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID), DataTable)
            dtInvJobStageGridID = CType(HttpContext.Current.Session("DT_JobStageGridID" & "_" & GID), String)
            Dim dtInvRMGrid As DataTable
            dtInvRMGrid = HttpContext.Current.Session("DT_RMGrid" & "_" & GID)

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            Dim drChkRow() As DataRow
            If cboAgainst.SelectedItem.Value = 1 Then
                drChkRow = dtInvRMGrid.Select("BaseItemID = " & dtJS.Rows(intRow)("BaseItemID") & " AND StageID = " & dtJS.Rows(intRow)("StageID"))
            Else
                drChkRow = dtInvRMGrid.Select("BaseItemID = " & dtJS.Rows(intRow)("BaseItemID") & " AND StageID = " & dtJS.Rows(intRow)("StageID") & " AND RefDetailID = " & dtJS.Rows(intRow)("RefDetailID"))
            End If

            If drChkRow.Length > 0 Then
                Cancel = False
                lblerrmsg.Text = "Stage - Referred in Rawmaterials Details"
            End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''

            Dim drRow() As DataRow
            If cboAgainst.SelectedItem.Value = 1 Then
                drRow = dtInvJobStageGrid.Select("BaseItemID = " & dtJS.Rows(intRow)("BaseItemID") & " AND StageID = " & dtJS.Rows(intRow)("StageID"))
            Else
                drRow = dtInvJobStageGrid.Select("BaseItemID = " & dtJS.Rows(intRow)("BaseItemID") & " AND StageID = " & dtJS.Rows(intRow)("StageID") & " AND RefDetailID = " & dtJS.Rows(intRow)("RefDetailID"))
            End If

            For intLoop = 0 To drRow.Length - 1
                If dtInvJobStageGridID <> "" Then
                    dtInvJobStageGridID = dtInvJobStageGridID & ","
                End If
                dtInvJobStageGridID = drRow(intLoop)("StageID")
                dtInvJobStageGrid.Rows.Remove(drRow(intLoop))
            Next
            dtInvJobStageGrid.AcceptChanges()
            grdInvJobStage.DataSource = dtInvJobStageGrid
            grdInvJobStage.DataBind()
            HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID) = dtInvJobStageGrid
            HttpContext.Current.Session("DT_JobStageGridID" & "_" & GID) = dtInvJobStageGridID
            uplInvRMGrid.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear

        Cancel = False
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim dbac As New DBAccess.DBAccess
        Dim txtDelFlg As HiddenField
        Dim txt_SPRefDetailID As HiddenField
        Dim txt_SPBaseItemID As HiddenField
        Dim txt_JobStageID As HiddenField
        Dim txt_ProdnPointID As HiddenField
        Dim txt_StageCode As TextBox
        Dim txt_StageID As HiddenField
        Dim dd_ProdnType As DropDownList
        Dim txt_ProductionType_id As HiddenField

        dd_ProdnType = CType(headerRow.FindControl("dd_ProdnType"), DropDownList)
        txt_ProductionType_id = CType(headerRow.FindControl("txt_ProductionType_id"), HiddenField)

        txt_StageCode = CType(headerRow.FindControl("txt_StageCode"), TextBox)
        txt_StageID = CType(headerRow.FindControl("txt_StageID"), HiddenField)
        txt_SPRefDetailID = CType(headerRow.FindControl("txt_SPRefDetailID"), HiddenField)
        txt_SPBaseItemID = CType(headerRow.FindControl("txt_SPBaseItemID"), HiddenField)
        txt_JobStageID = CType(headerRow.FindControl("txt_JobStageID"), HiddenField)
        txt_ProdnPointID = CType(headerRow.FindControl("txt_ProdnPointID"), HiddenField)
        txtDelFlg = CType(headerRow.FindControl("txt_SPDelFlg"), HiddenField)

        Dim txt_StageName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_StageName"), Usr_Ctrl_SearchListVer2)
        Dim txt_ProductionPoint As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_ProductionPoint"), Usr_Ctrl_SearchListVer2)

        txt_StageName.UsrCtrlText = ""
        txt_StageName.UsrCtrlValue = ""
        txt_StageName.UsrCtrl_AcceptChanges()
        txt_ProductionPoint.UsrCtrlText = ""
        txt_ProductionPoint.UsrCtrlValue = ""
        txt_ProductionPoint.UsrCtrl_AcceptChanges()

        dd_ProdnType.CssClass = "txtbox"
        dd_ProdnType.Enabled = True

        txt_StageCode.Text = ""
        txt_StageID.Value = "0"
        txt_SPRefDetailID.Value = "0"
        txt_SPBaseItemID.Value = "0"
        txt_JobStageID.Value = "0"
        txt_ProdnPointID.Value = "0"
        loadDropdown()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessJCStageGrid" & "_" & GID
    End Function

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        loadDropdown()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ddProductionType As DropDownList = CType(headerRow.FindControl("dd_ProdnType"), DropDownList)
            Dim ddProductionType_ID As HiddenField = CType(headerRow.FindControl("txt_ProductionType_id"), HiddenField)
            Dim lstACT As New ListItem

            ddProductionType.Items.Clear()

            lstACT = New ListItem("InHouse", 1)
            ddProductionType.Items.Add(lstACT)
            lstACT = New ListItem("Contractor", 2)
            ddProductionType.Items.Add(lstACT)
            ddProductionType_ID.Value = 1
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
