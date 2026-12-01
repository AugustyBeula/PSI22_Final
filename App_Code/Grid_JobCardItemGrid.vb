Imports Microsoft.VisualBasic
Imports System.Data
Imports DBAccess.DBAccess
Public Class Grid_JobCardItemGrid
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim lblerrmsg1 As Label
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim strparam As String
    Dim ParentObj As Object
    Dim objSL As Object
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim Usr_Ctrl_SearchListVer2 As New Usr_Ctrl_SearchListVer2
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim objGridStagePlan As New Grid_JobCardStagePlan
    Dim intRow As Int16

    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObjCal(ByRef varParentObj As System.Web.UI.Control)
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            ''objGridGen.sb_FocusDDL("txt_IPartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sb_FocusDDL("txt_IRefNo", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessJCItemGrid" & "_" & GID, usrctrThirdLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            objGridGen.sb_FocusDDL("txt_IRefNo", ParentObj, usrctrlSecondLevel)
            ''objGridGen.sb_FocusDDL("txt_IPartNumber", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessJCItemGrid", usrctrThirdLevel)
            'sb_FillSnoSummary()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            ''objGridGen.sb_FocusDDL("txt_IPartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sb_FocusDDL("txt_IRefNo", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessJCItemGrid" & "_" & GID, usrctrThirdLevel)

            '' ''Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            '' ''Dim cboBaseItems As DropDownList = CType(ParentObj.Parent.FindControl("cboBaseItems"), DropDownList)
            '' ''Dim cklCopyItems As CheckBoxList = CType(ParentObj.Parent.FindControl("cklCopyItems"), CheckBoxList)
            '' ''Dim uplBaseItems As UpdatePanel = CType(ParentObj.Parent.FindControl("uplBaseItems"), UpdatePanel)
            '' ''Dim uplCopyItems As UpdatePanel = CType(ParentObj.Parent.FindControl("uplCopyItems"), UpdatePanel)

            '' ''If dt.Rows.Count > 0 Then
            '' ''    Dim drSno() As DataRow
            '' ''    drSno = dt.Select("ICURRENT_AMD='X'")

            '' ''    If drSno.Length > 0 Then
            '' ''        cboBaseItems.Items.Clear()
            '' ''        cboBaseItems.Items.Add(New ListItem("Select", -1))
            '' ''        cboBaseItems.Enabled = True
            '' ''        cklCopyItems.Items.Clear()

            '' ''        uplBaseItems.Update()
            '' ''        uplCopyItems.Update()
            '' ''    End If
            '' ''End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            'Dim usrctrl As New UserControl
            'usrctrl = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            'Dim usrctrl1 As New UserControl
            'usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            'Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            'Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            'lblerrmsg.Text = "Item - Already Refered"
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Dim dsRM As DataSet
        Dim dtInvRMGrid As New DataTable
        Dim dtRMSummaryGrid As New DataTable
        Dim intLoop As Integer
        Try
            Cancel = True
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_IItemid"), HiddenField)
            Dim txtRefID As HiddenField = CType(headerRow.FindControl("txt_IRefID"), HiddenField)
            Dim txtRefDetailId As HiddenField = CType(headerRow.FindControl("txt_IRefDetailId"), HiddenField)

            Dim ucRefNo As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IRefNo"), Usr_Ctrl_SearchListVer2)
            Dim txtQty As TextBox = CType(headerRow.FindControl("txt_IQty"), TextBox)
            Dim txtItem As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IItem"), Usr_Ctrl_SearchListVer2)
            Dim ucPartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim ucDesignNo As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IDesignNo"), Usr_Ctrl_SearchListVer2)
            Dim ucTransUOM As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_ITransUOM"), Usr_Ctrl_SearchListVer2)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & GID), DataTable)

            Dim cboBaseItems As DropDownList = CType(ParentObj.Parent.FindControl("cboBaseItems"), DropDownList)
            Dim uplBaseItems As UpdatePanel = CType(ParentObj.Parent.FindControl("uplBaseItems"), UpdatePanel)

            Dim grdInvRMGrid As GridView = CType(ParentObj.Parent.FindControl("grdInvRMGrid"), GridView)
            Dim grdRMSummaryGrid As GridView = CType(ParentObj.Parent.FindControl("grdRMSummaryGrid"), GridView)
            Dim uplInvRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplInvRMGrid"), UpdatePanel)

            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim txtDate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)

            dtInvRMGrid = HttpContext.Current.Session("DT_RMGrid" & "_" & GID)
            dtRMSummaryGrid = HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID)

            Dim dtInvJobStage As New DataTable
            dtInvJobStage = CType(HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID), DataTable)

            If ucDesignNo.UsrCtrlValue <> "" And ucDesignNo.UsrCtrlValue <> "0" Then
                Dim strSplit() As String = Split(ucDesignNo.UsrCtrlValue, ",")

                If strSplit.Length > 0 Then
                    strparam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeBigInt, txtitemid.Value, 1)
                    strparam &= dbac.fn_concat("Qty", EnumDbtype.DbTypeNumeric, txtQty.Text, 1)
                    strparam &= dbac.fn_concat("TransUOMID", EnumDbtype.DbTypeInteger, ucTransUOM.UsrCtrlValue, 1)
                    strparam &= dbac.fn_concat("DesignID", EnumDbtype.DbTypeBigInt, strSplit(0), 1)
                    strparam &= dbac.fn_concat("Date", EnumDbtype.DbTypeDate, txtDate.Text, 0)
                    dsRM = dbac.fn_sp_DataSetTblNm("SP_02236_S_DesignRawMaterials", strparam, "RawMaterials")

                    If Not dsRM Is Nothing Then
                        Dim drRemoveRows() As DataRow = dtInvRMGrid.Select("RefDetailID = " & txtRefDetailId.Value & " AND BaseItemID = " & txtitemid.Value)
                        For intLoop = 0 To drRemoveRows.Length - 1
                            dtInvRMGrid.Rows.Remove(drRemoveRows(intLoop))
                        Next

                        Dim drRow As DataRow
                        Dim intOrdNo As Integer = 1
                        For Each drRow In dsRM.Tables("RawMaterials").Rows
                            If cboAgainst.SelectedItem.Value <> 1 Then
                                drRow("RefDetailID") = txtRefDetailId.Value
                            End If
                            drRow("OrdNo") = intOrdNo
                            dtInvRMGrid.ImportRow(drRow)
                            intOrdNo = intOrdNo + 1
                        Next

                        ''''''''''''''''''''''''''''''''''
                        Dim drStRefRows() As DataRow = dtInvJobStage.Select("RefDetailID = " & txtRefDetailId.Value & " AND BaseItemID = " & txtitemid.Value)

                        If drStRefRows.Length <= 0 Then
                            'For intLoop = 0 To drStRefRows.Length - 1
                            '    dtInvJobStage.Rows.Remove(drStRefRows(intLoop))
                            'Next

                            Dim grdInvJobStage As GridView = CType(ParentObj.Parent.FindControl("grdInvJobStage"), GridView)
                            If Not dsRM Is Nothing Then
                                If dsRM.Tables.Count > 1 Then
                                    Dim drStRow As DataRow
                                    For Each drStRow In dsRM.Tables("RawMaterials1").Rows
                                        If cboAgainst.SelectedItem.Value <> 1 Then
                                            drStRow("RefDetailID") = txtRefDetailId.Value
                                        End If
                                        dtInvJobStage.ImportRow(drStRow)
                                    Next
                                End If
                            End If

                            dtInvJobStage.AcceptChanges()
                            grdInvJobStage.DataSource = dtInvJobStage
                            grdInvJobStage.DataBind()
                        End If
                        
                        uplInvRMGrid.Update()
                        HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID) = dtInvJobStage

                        ''''''''''''''''''''''''''''''''''''''''''''''''''
                    End If
                End If
            End If

            'dtRMSummaryGrid.Rows.Clear()

            Dim dvInvRMGrid As DataView = dtInvRMGrid.DefaultView
            dvInvRMGrid.Sort = "PartNumber ASC"
            Dim drRMRow As DataRow
            Dim drRMSRow() As DataRow

            For intLoop = 0 To dtRMSummaryGrid.Rows.Count - 1
                dtRMSummaryGrid.Rows(intLoop)("Quantity") = 0
                dtRMSummaryGrid.Rows(intLoop)("Trans_Quantity") = 0
            Next

            For intLoop = 0 To dvInvRMGrid.Count - 1
                drRMSRow = dtRMSummaryGrid.Select("PartNumber = '" & dvInvRMGrid(intLoop)("PartNumber") & "' AND Trans_UOMID = " & dvInvRMGrid(intLoop)("TransUOMId"))
                If drRMSRow.Length = 0 Then
                    drRMRow = dtRMSummaryGrid.NewRow
                    drRMRow("PartNumber") = dvInvRMGrid(intLoop)("PartNumber")
                    drRMRow("ItemID") = dvInvRMGrid(intLoop)("ItemID")
                    drRMRow("Item") = dvInvRMGrid(intLoop)("Item")
                    drRMRow("UOM") = dvInvRMGrid(intLoop)("TransUOM")
                    drRMRow("Trans_UOMID") = dvInvRMGrid(intLoop)("TransUOMId")
                    drRMRow("Quantity") = CDbl(fnIIsDBNull(drRMRow("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                    drRMRow("Trans_Quantity") = CDbl(fnIIsDBNull(drRMRow("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                    drRMRow("IsSubJobApplicable") = False
                    dtRMSummaryGrid.Rows.Add(drRMRow)
                    dtRMSummaryGrid.AcceptChanges()
                Else
                    drRMSRow(0)("Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                    drRMSRow(0)("Trans_Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                    dtRMSummaryGrid.AcceptChanges()
                End If
            Next
            dtRMSummaryGrid.AcceptChanges()
            grdRMSummaryGrid.DataSource = dtRMSummaryGrid
            grdRMSummaryGrid.DataBind()
            HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID) = dtRMSummaryGrid


            dtInvRMGrid.AcceptChanges()
            grdInvRMGrid.DataSource = dtInvRMGrid
            grdInvRMGrid.DataBind()
            uplInvRMGrid.Update()
            HttpContext.Current.Session("DT_RMGrid" & "_" & GID) = dtInvRMGrid

            uplBaseItems.Update()

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Dim dtInvRMGrid As New DataTable
        Dim dtInvStageGrid As New DataTable
        Dim dtRMSummaryGrid As New DataTable
        Dim dsPackingPlan As DataSet
        Dim strLastPartNumber As String = ""
        Dim strLastUOMID As String = ""
        Dim intLoop As Integer
        Dim dt As DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        dt = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & GID), DataTable)
        Try
            Cancel = True

            ' ''Dim chkIsApproved As CheckBox = CType(ParentObj.Parent.FindControl("chkIsApproved"), CheckBox)
            ' ''If chkIsApproved.Checked = True Then
            ' ''    Cancel = False
            ' ''    Exit Sub
            ' ''End If

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim cboBaseItems As DropDownList = CType(ParentObj.Parent.FindControl("cboBaseItems"), DropDownList)
            Dim cklCopyItems As CheckBoxList = CType(ParentObj.Parent.FindControl("cklCopyItems"), CheckBoxList)
            Dim uplBaseItems As UpdatePanel = CType(ParentObj.Parent.FindControl("uplBaseItems"), UpdatePanel)
            Dim uplCopyItems As UpdatePanel = CType(ParentObj.Parent.FindControl("uplCopyItems"), UpdatePanel)

            'Dim grdRMGrid As usrctrl_IdeaGridVer21 = CType(ParentObj.Parent.FindControl("grdRMGrid"), usrctrl_IdeaGridVer21)

            Dim grdInvRMGrid As GridView = CType(ParentObj.Parent.FindControl("grdInvRMGrid"), GridView)
            Dim grdInvJobStage As GridView = CType(ParentObj.Parent.FindControl("grdInvJobStage"), GridView)
            Dim grdRMSummaryGrid As GridView = CType(ParentObj.Parent.FindControl("grdRMSummaryGrid"), GridView)
            Dim grdPackingPlan As GridView = CType(ParentObj.Parent.FindControl("grdPackingPlan"), GridView)
            Dim uplInvRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplInvRMGrid"), UpdatePanel)

            dtInvRMGrid = HttpContext.Current.Session("DT_RMGrid" & "_" & GID)
            dtInvStageGrid = HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID)
            dtRMSummaryGrid = HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID)
            dsPackingPlan = CType(HttpContext.Current.Session("DS_PackingPlan" & "_" & GID), DataSet)

            If CDbl(fnIIsDBNull(dt.Rows(intRow)("AllowDeletion"), 0)) = 1 Then
                ''If dt.Rows(intRow)("AllowDeletion") = 1 Then
                Cancel = False
                lblerrmsg.Text = "Item - Already Refered"
                Exit Sub
            Else

                'cboBaseItems.SelectedIndex = 0
                'uplBaseItems.Update()

                If cboAgainst.SelectedItem.Value = 1 Then
                    If cboBaseItems.SelectedItem.Value = CStr(dt.Rows(intRow)("ItemID")) Then
                        Dim dtJCRMGrid As DataTable
                        dtJCRMGrid = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & GID), DataTable)
                        dtJCRMGrid.Rows.Clear()
                        HttpContext.Current.Session("SessJCRMGrid" & "_" & GID) = dtJCRMGrid
                        ParentObj.FindControl("grdRMGrid").gridfill()

                        Dim dtJobStageGrid As DataTable
                        dtJobStageGrid = CType(HttpContext.Current.Session("SessJCStageGrid" & "_" & GID), DataTable)
                        dtJobStageGrid.Rows.Clear()
                        HttpContext.Current.Session("SessJCStageGrid" & "_" & GID) = dtJobStageGrid
                        ParentObj.FindControl("grdStagePlan").gridfill()

                        grdPackingPlan.DataSource = Nothing
                        grdPackingPlan.DataBind()
                    End If
                Else
                    If cboBaseItems.SelectedItem.Value = CStr(dt.Rows(intRow)("ItemID") & "^" & dt.Rows(intRow)("RefDetailID")) Then
                        Dim dtJCRMGrid As DataTable
                        dtJCRMGrid = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & GID), DataTable)
                        dtJCRMGrid.Rows.Clear()
                        HttpContext.Current.Session("SessJCRMGrid" & "_" & GID) = dtJCRMGrid
                        ParentObj.FindControl("grdRMGrid").gridfill()

                        Dim dtJobStageGrid As DataTable
                        dtJobStageGrid = HttpContext.Current.Session("SessJCStageGrid" & "_" & GID)
                        dtJobStageGrid.Rows.Clear()
                        HttpContext.Current.Session("SessJCStageGrid" & "_" & GID) = dtJobStageGrid
                        ParentObj.FindControl("grdStagePlan").gridfill()

                        grdPackingPlan.DataSource = Nothing
                        grdPackingPlan.DataBind()
                    End If
                End If

                If Not dsPackingPlan Is Nothing Then
                    If dsPackingPlan.Tables.Contains(CStr(cboBaseItems.SelectedValue)) Then dsPackingPlan.Tables.Remove(CStr(cboBaseItems.SelectedValue))
                End If

                Dim drRow() As DataRow
                Dim drChk() As DataRow
                'Raw Material Plan
                If cboAgainst.SelectedItem.Value = 1 Then
                    drRow = dtInvRMGrid.Select("BaseItemID = " & dt.Rows(intRow)("ItemID"))
                    drChk = dtInvRMGrid.Select("BaseItemID = " & dt.Rows(intRow)("ItemID") & " AND AllowDeletion = 1")
                Else
                    ''drRow = dtInvRMGrid.Select("BaseItemID = " & dt.Rows(intRow)("ItemID") & " AND RefDetailID = " & dt.Rows(intRow)("RefDetailID"))
                    drRow = dtInvRMGrid.Select("BaseItemID = " & fnIIsDBNull(dt.Rows(intRow)("ItemID"), 0) & " AND RefDetailID = " & fnIIsDBNull(dt.Rows(intRow)("RefDetailID"), 0))
                    drChk = dtInvRMGrid.Select("BaseItemID = " & fnIIsDBNull(dt.Rows(intRow)("ItemID"), 0) & " AND RefDetailID = " & fnIIsDBNull(dt.Rows(intRow)("RefDetailID"), 0) & " AND AllowDeletion = 1")
                End If

                If drChk.Length > 0 Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Already Refered"
                    Exit Sub
                End If


                For intLoop = 0 To drRow.Length - 1
                    dtInvRMGrid.Rows.Remove(drRow(intLoop))
                Next
                dtInvRMGrid.AcceptChanges()

                'Stage Plan
                If cboAgainst.SelectedItem.Value = 1 Then
                    drRow = dtInvStageGrid.Select("BaseItemID = " & dt.Rows(intRow)("ItemID"))
                Else
                    ''drRow = dtInvStageGrid.Select("BaseItemID = " & dt.Rows(intRow)("ItemID") & " AND RefDetailID = " & dt.Rows(intRow)("RefDetailID"))
                    drRow = dtInvStageGrid.Select("BaseItemID = " & fnIIsDBNull(dt.Rows(intRow)("ItemID"), 0) & " AND RefDetailID = " & fnIIsDBNull(dt.Rows(intRow)("RefDetailID"), 0))
                End If
                For intLoop = 0 To drRow.Length - 1
                    dtInvStageGrid.Rows.Remove(drRow(intLoop))
                Next
                dtInvStageGrid.AcceptChanges()

                'Raw Material Summary
                'dtRMSummaryGrid.Rows.Clear()
                Dim dvInvRMGrid As DataView = dtInvRMGrid.DefaultView
                dvInvRMGrid.Sort = "PartNumber ASC"
                Dim drRMRow As DataRow
                Dim drRMSRow() As DataRow

                For intLoop = 0 To dtRMSummaryGrid.Rows.Count - 1
                    dtRMSummaryGrid.Rows(intLoop)("Quantity") = 0
                    dtRMSummaryGrid.Rows(intLoop)("Trans_Quantity") = 0
                Next

                For intLoop = 0 To dvInvRMGrid.Count - 1
                    drRMSRow = dtRMSummaryGrid.Select("PartNumber = '" & dvInvRMGrid(intLoop)("PartNumber") & "' AND Trans_UOMID = " & dvInvRMGrid(intLoop)("TransUOMId"))
                    If drRMSRow.Length = 0 Then
                        drRMRow = dtRMSummaryGrid.NewRow
                        drRMRow("PartNumber") = dvInvRMGrid(intLoop)("PartNumber")
                        drRMRow("ItemID") = dvInvRMGrid(intLoop)("ItemID")
                        drRMRow("Item") = dvInvRMGrid(intLoop)("Item")
                        drRMRow("UOM") = dvInvRMGrid(intLoop)("TransUOM")
                        drRMRow("Trans_UOMID") = dvInvRMGrid(intLoop)("TransUOMId")
                        drRMRow("Quantity") = CDbl(fnIIsDBNull(drRMRow("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                        drRMRow("Trans_Quantity") = CDbl(fnIIsDBNull(drRMRow("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                        drRMRow("IsSubJobApplicable") = False
                        dtRMSummaryGrid.Rows.Add(drRMRow)
                        dtRMSummaryGrid.AcceptChanges()
                    Else
                        drRMSRow(0)("Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                        drRMSRow(0)("Trans_Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                        dtRMSummaryGrid.AcceptChanges()
                    End If
                Next
                dtRMSummaryGrid.AcceptChanges()
                grdRMSummaryGrid.DataSource = dtRMSummaryGrid
                grdRMSummaryGrid.DataBind()
                HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID) = dtRMSummaryGrid


                'Raw Material Plan
                dtInvRMGrid.AcceptChanges()
                grdInvRMGrid.DataSource = dtInvRMGrid
                grdInvRMGrid.DataBind()
                HttpContext.Current.Session("DT_RMGrid" & "_" & GID) = dtInvRMGrid

                'Stage Plan
                dtInvStageGrid.AcceptChanges()
                grdInvJobStage.DataSource = dtInvStageGrid
                grdInvJobStage.DataBind()
                HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID) = dtInvStageGrid

                uplInvRMGrid.Update()

                ' ''If cboAgainst.SelectedItem.Value = 1 Then
                ' ''    cboBaseItems.Items.RemoveAt(cboBaseItems.Items.IndexOf(cboBaseItems.Items.FindByValue(dt.Rows(intRow)("ItemID"))))
                ' ''    cklCopyItems.Items.RemoveAt(cklCopyItems.Items.IndexOf(cklCopyItems.Items.FindByValue(dt.Rows(intRow)("ItemID"))))
                ' ''Else
                ' ''    ' ''cboBaseItems.Items.RemoveAt(cboBaseItems.Items.IndexOf(cboBaseItems.Items.FindByValue(dt.Rows(intRow)("ItemID") & "^" & dt.Rows(intRow)("RefDetailID"))))
                ' ''    ' ''cklCopyItems.Items.RemoveAt(cklCopyItems.Items.IndexOf(cklCopyItems.Items.FindByValue(dt.Rows(intRow)("ItemID") & "^" & dt.Rows(intRow)("RefDetailID"))))

                ' ''    cboBaseItems.Items.RemoveAt(cboBaseItems.Items.IndexOf(cboBaseItems.Items.FindByValue(fnIIsDBNull(dt.Rows(intRow)("ItemID"), 0) & "^" & fnIIsDBNull(dt.Rows(intRow)("RefDetailID"), 0))))
                ' ''    cklCopyItems.Items.RemoveAt(cklCopyItems.Items.IndexOf(cklCopyItems.Items.FindByValue(fnIIsDBNull(dt.Rows(intRow)("ItemID"), 0) & "^" & fnIIsDBNull(dt.Rows(intRow)("RefDetailID"), 0))))
                ' ''End If

                Dim drSno() As DataRow
                drSno = dt.Select("ICURRENT_AMD='X'")
                If drSno.Length > 0 Then
                    cboBaseItems.Items.Clear()
                    cboBaseItems.Items.Add(New ListItem("Select", -1))
                    cboBaseItems.Enabled = True
                    cklCopyItems.Items.Clear()
                Else

                    If cboAgainst.SelectedItem.Value = 1 Then
                        cboBaseItems.Items.RemoveAt(cboBaseItems.Items.IndexOf(cboBaseItems.Items.FindByValue(dt.Rows(intRow)("ItemID"))))
                        If cklCopyItems.Items.Count > 0 Then
                            cklCopyItems.Items.RemoveAt(cklCopyItems.Items.IndexOf(cklCopyItems.Items.FindByValue(dt.Rows(intRow)("ItemID"))))
                        End If

                    Else
                        ' ''cboBaseItems.Items.RemoveAt(cboBaseItems.Items.IndexOf(cboBaseItems.Items.FindByValue(dt.Rows(intRow)("ItemID") & "^" & dt.Rows(intRow)("RefDetailID"))))
                        ' ''cklCopyItems.Items.RemoveAt(cklCopyItems.Items.IndexOf(cklCopyItems.Items.FindByValue(dt.Rows(intRow)("ItemID") & "^" & dt.Rows(intRow)("RefDetailID"))))
                        If cboBaseItems.SelectedIndex = 0 And cklCopyItems.Items.Count > 0 Then
                            cklCopyItems.Items.RemoveAt(cklCopyItems.Items.IndexOf(cklCopyItems.Items.FindByValue(fnIIsDBNull(dt.Rows(intRow)("ItemID"), 0) & "^" & fnIIsDBNull(dt.Rows(intRow)("RefDetailID"), 0))))
                        End If

                        cboBaseItems.Items.RemoveAt(cboBaseItems.Items.IndexOf(cboBaseItems.Items.FindByValue(fnIIsDBNull(dt.Rows(intRow)("ItemID"), 0) & "^" & fnIIsDBNull(dt.Rows(intRow)("RefDetailID"), 0))))
                        
                    End If

                End If

                uplBaseItems.Update()
                uplCopyItems.Update()

                Dim hidJobcardVsItems As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsItems"), HiddenField)
                If hidJobcardVsItems.Value.ToUpper = "ONE" Then
                    Dim grdItemStock As GridView = CType(ParentObj.Parent.FindControl("grdItemStock"), GridView)
                    Dim pnlItemStock As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlItemStock"), UpdatePanel)
                    grdItemStock.DataSource = Nothing
                    grdItemStock.DataBind()
                    pnlItemStock.Update()
                End If

            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try

            ''objGridGen.sb_FocusDDL("txt_IPartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sb_FocusDDL("txt_IRefNo", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            DisabledGridCol()

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim i As Integer
            Dim bolAllowDelete As Boolean = True
            Dim bolAllowUpdate As Boolean = True
            Dim bolAllowAdd As Boolean = True
            'Dim hid_RateOverRide As HiddenField = CType(ParentObj.parent.findControl("hidreateoverride"), HiddenField)
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim uplItemsGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplItemsGrid"), UpdatePanel)
            Dim usrAMDVC As UserControl

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            If (HttpContext.Current.Session("MfgJobCardflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_02249_S_Job", dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)

                If dt.Rows.Count > 0 Then
                    HttpContext.Current.Session("SessJCItemGrid" & "_" & GID) = dt
                End If

                usrctrlSecondLevel.GridViewDataBind("SessJCItemGrid" & "_" & GID)

                ''objGridGen.sb_FocusDDL("txt_IPartNumber", ParentObj, usrctrlSecondLevel)
                objGridGen.sb_FocusDDL("txt_IRefNo", ParentObj, usrctrlSecondLevel)
                objGridGen.sb_FocusDDL("txt_IItem", ParentObj, usrctrlSecondLevel)
                If ds.Tables(0).Rows.Count > 0 Then
                    If ds.Tables(0).Rows(0)("AllowDeletion") = 0 Then
                        bolAllowAdd = False
                    End If
                End If

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

                usrAMDVC = ParentObj.FindControl("AMDVC")

                'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
                'If Not bolAllowAdd Then
                '    btnGridAdd.Style.Add("display", "none")
                'Else
                '    btnGridAdd.Style.Add("display", "table-cell")
                'End If

                If Not bolAllowUpdate Then
                    Dim btnUpdate As HtmlInputButton
                    btnUpdate = CType(usrAMDVC.FindControl("btnMod"), HtmlInputButton)
                    btnUpdate.Disabled = True
                    HideCol()
                End If

                If Not bolAllowDelete Then
                    Dim btnDelete As HtmlInputButton
                    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
                ' Update button lock, when the Quantity fully updated in Stock in SP
            End If

            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            If Not bolAllowAdd Then
                btnGridAdd.Style.Add("display", "none")
            Else
                btnGridAdd.Style.Add("display", "table-cell")
            End If
            uplItemsGrid.Update()

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            objGridGen.sbSelectMaxUomScale("SessJCItemGrid" & "_" & GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_IItemid"), HiddenField)
            Dim txtRefID As HiddenField = CType(headerRow.FindControl("txt_IRefID"), HiddenField)
            Dim txtRefDetailId As HiddenField = CType(headerRow.FindControl("txt_IRefDetailId"), HiddenField)
            Dim ucRefNo As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IRefNo"), Usr_Ctrl_SearchListVer2)
            Dim txtQty As TextBox = CType(headerRow.FindControl("txt_IQty"), TextBox)
            Dim txtItem As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IItem"), Usr_Ctrl_SearchListVer2)
            Dim ucPartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim ucDesignNo As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IDesignNo"), Usr_Ctrl_SearchListVer2)
            Dim ucTransUOM As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_ITransUOM"), Usr_Ctrl_SearchListVer2)

            Dim hidJobcardVsItems As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsItems"), HiddenField)
            Dim hidJobcardVsSalesOrder As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsSalesOrder"), HiddenField)
            Dim hidJobcardVsWorkOrder As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsWorkOrder"), HiddenField)
            Dim hidJobcardVsJob As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsJob"), HiddenField)
            Dim hidJobcardVsCustomer As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsCustomer"), HiddenField)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & GID), DataTable)
           
            If UCase(hidJobcardVsItems.Value) = "ONE" Then
                If dt.Rows.Count > 0 Then
                    Cancel = False
                    lblerrmsg.Text = "Add only one Item"
                    Exit Sub
                End If
            End If


            Dim drRow() As DataRow
            If dt.Rows.Count > 0 Then
                drRow = dt.Select("RefDetailID = " & txtRefDetailId.Value)
                If (drRow.Length = 0) Then

                    If cboAgainst.SelectedItem.Value = 2 Then
                        If UCase(hidJobcardVsSalesOrder.Value) = "ONE" Then
                            Cancel = False
                            lblerrmsg.Text = "Add only one Sale Order"
                            Exit Sub
                        End If
                    ElseIf cboAgainst.SelectedItem.Value = 3 Then
                        If UCase(hidJobcardVsWorkOrder.Value) = "ONE" Then
                            Cancel = False
                            lblerrmsg.Text = "Add only one Work Order"
                            Exit Sub
                        End If
                    ElseIf cboAgainst.SelectedItem.Value = 4 Then
                        If UCase(hidJobcardVsJob.Value) = "ONE" Then
                            Cancel = False
                            lblerrmsg.Text = "Add only one Job"
                            Exit Sub
                        End If
                    End If

                End If
            End If

            ' ''Dim strIsAllowDup As String = ConfigurationManager.AppSettings("ItemDuplication")
            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            'For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            If cboAgainst.SelectedItem.Value <> 1 And GVIdeaGrid.Rows.Count > 0 Then
                If GVIdeaGrid.Rows(intIndex).Cells(9).Text = txtitemid.Value And GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtRefDetailId.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    'Exit For
                Else
                    sbAddBaseItemsAndRM(ucPartNumber, ucDesignNo, txtitemid.Value, ucTransUOM, txtQty.Text, txtItem.UsrCtrlText, txtRefDetailId.Value, ucRefNo.UsrCtrlText, hidJobcardVsItems.Value)
                End If
            Else
                sbAddBaseItemsAndRM(ucPartNumber, ucDesignNo, txtitemid.Value, ucTransUOM, txtQty.Text, txtItem.UsrCtrlText, txtRefDetailId.Value, ucRefNo.UsrCtrlText, hidJobcardVsItems.Value)
            End If
            'Next

            'If dt.Rows.Count > 0 And cboAgainst.SelectedItem.Value <> 1 Then
            '    drRow = dt.Select("ItemId=" & txtitemid.Value & " AND RefDetailId = " & txtRefDetailId.Value)
            '    If (drRow.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '    Else
            '        sbAddBaseItemsAndRM(ucPartNumber, ucDesignNo, txtitemid.Value, ucTransUOM, txtQty.Text, txtItem.Text, txtRefDetailId.Value, ucRefNo.UsrCtrlText, hidJobcardVsItems.Value)
            '    End If
            'Else
            '    sbAddBaseItemsAndRM(ucPartNumber, ucDesignNo, txtitemid.Value, ucTransUOM, txtQty.Text, txtItem.Text, txtRefDetailId.Value, ucRefNo.UsrCtrlText, hidJobcardVsItems.Value)
            'End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Private Sub sbAddBaseItemsAndRM(ByRef ucPartNumber As Usr_Ctrl_SearchListVer2, ByRef ucDesignNo As Usr_Ctrl_SearchListVer2, ByVal intItemID As Integer, ByVal ucTransUOM As Usr_Ctrl_SearchListVer2, ByVal dblQty As Double, ByVal strItem As String, ByVal strRefDetailID As String, ByVal strRefNo As String, ByVal strJobCardVsItems As String)
        Try
            Dim strParam As String
            Dim dsRM As DataSet
            Dim dtInvRMGrid As New DataTable
            Dim dtRMSummaryGrid As New DataTable
            Dim dtJCItemGrid As New DataTable
            Dim dsPackingPlan As DataSet
            Dim strLastPartNumber As String = ""
            Dim intLoop As Integer

            Dim txtDate As TextBox = CType(ParentObj.Parent.FindControl("txtDate"), TextBox)
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

            Dim cboBaseItems As DropDownList = CType(ParentObj.Parent.FindControl("cboBaseItems"), DropDownList)
            Dim cklCopyItems As CheckBoxList = CType(ParentObj.Parent.FindControl("cklCopyItems"), CheckBoxList)
            Dim uplBaseItems As UpdatePanel = CType(ParentObj.Parent.FindControl("uplBaseItems"), UpdatePanel)
            Dim uplCopyItems As UpdatePanel = CType(ParentObj.Parent.FindControl("uplCopyItems"), UpdatePanel)

            Dim grdPackingPlan As GridView = CType(ParentObj.Parent.FindControl("grdPackingPlan"), GridView)

            Dim grdInvRMGrid As GridView = CType(ParentObj.Parent.FindControl("grdInvRMGrid"), GridView)
            Dim grdRMSummaryGrid As GridView = CType(ParentObj.Parent.FindControl("grdRMSummaryGrid"), GridView)
            Dim uplInvRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplInvRMGrid"), UpdatePanel)

            Dim dtInvJobStage As New DataTable

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            If cboAgainst.SelectedItem.Value = 1 Then
                cboBaseItems.Items.Add(New ListItem(ucPartNumber.UsrCtrlText, ucPartNumber.UsrCtrlValue))
                cklCopyItems.Items.Add(New ListItem(ucPartNumber.UsrCtrlText, ucPartNumber.UsrCtrlValue))
            Else
                cboBaseItems.Items.Add(New ListItem(ucPartNumber.UsrCtrlText & "/" & strRefNo, ucPartNumber.UsrCtrlValue & "^" & strRefDetailID))
                cklCopyItems.Items.Add(New ListItem(ucPartNumber.UsrCtrlText & "/" & strRefNo, ucPartNumber.UsrCtrlValue & "^" & strRefDetailID))
            End If

            dtInvRMGrid = HttpContext.Current.Session("DT_RMGrid" & "_" & GID)
            dtRMSummaryGrid = HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID)
            dsPackingPlan = HttpContext.Current.Session("DS_PackingPlan" & "_" & GID)
            dtJCItemGrid = HttpContext.Current.Session("SessJCItemGrid" & "_" & GID)

            dtInvJobStage = CType(HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID), DataTable)

            If ucDesignNo.UsrCtrlValue <> "" And ucDesignNo.UsrCtrlValue <> "0" Then
                Dim strSplit() As String = Split(ucDesignNo.UsrCtrlValue, ",")

                If strSplit.Length > 0 Then
                    strParam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeBigInt, intItemID, 1)
                    strParam &= dbac.fn_concat("Qty", EnumDbtype.DbTypeNumeric, dblQty, 1)
                    strParam &= dbac.fn_concat("TransUOMID", EnumDbtype.DbTypeInteger, ucTransUOM.UsrCtrlValue, 1)
                    strParam &= dbac.fn_concat("DesignID", EnumDbtype.DbTypeBigInt, strSplit(0), 1)
                    strParam &= dbac.fn_concat("Date", EnumDbtype.DbTypeDate, txtDate.Text, 0)

                    dsRM = dbac.fn_sp_DataSetTblNm("SP_02236_S_DesignRawMaterials", strParam, "RawMaterials")

                    If Not dsRM Is Nothing Then
                        Dim drRow As DataRow
                        Dim intOrdNo As Integer = 1
                        For Each drRow In dsRM.Tables("RawMaterials").Rows
                            If cboAgainst.SelectedItem.Value <> 1 Then
                                drRow("RefDetailID") = strRefDetailID
                            End If
                            drRow("OrdNo") = intOrdNo
                            dtInvRMGrid.ImportRow(drRow)
                            intOrdNo = intOrdNo + 1
                        Next
                    End If

                    ''''''''''''''''''''''''''''''''''

                    ' ''dtInvJobStage = CType(HttpContext.Current.Session("DT_JobStageGrid"), DataTable)
                    Dim dvJobStage As DataView = dtInvJobStage.DefaultView

                    Dim grdInvJobStage As GridView = CType(ParentObj.Parent.FindControl("grdInvJobStage"), GridView)
                    If Not dsRM Is Nothing Then
                        If dsRM.Tables.Count > 0 Then
                            Dim drStRow As DataRow
                            For Each drStRow In dsRM.Tables("RawMaterials1").Rows
                                If cboAgainst.SelectedItem.Value <> 1 Then
                                    drStRow("RefDetailID") = strRefDetailID
                                End If
                                dtInvJobStage.ImportRow(drStRow)
                            Next
                        End If
                    End If

                    dtInvJobStage.AcceptChanges()
                    grdInvJobStage.DataSource = dtInvJobStage
                    grdInvJobStage.DataBind()
                    uplInvRMGrid.Update()
                    HttpContext.Current.Session("DT_JobStageGrid" & "_" & GID) = dtInvJobStage

                    ''''''''''''''''''''''''''''''''''''''''''''''''''
                    ''Dim grdInvJobStage As GridView = CType(ParentObj.Parent.FindControl("grdInvJobStage"), GridView)
                    ''Dim pnlInvGrids As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlInvGrids"), UpdatePanel)
                    ''If Not dtInvJobStage Is Nothing Then
                    ''    If dsRM.Tables.Count > 0 Then
                    ''        grdInvJobStage.DataSource = dsRM.Tables("RawMaterials1")
                    ''        grdInvJobStage.DataBind()
                    ''        pnlInvGrids.Update()
                    ''    End If
                    ''End If
                    ''''''''''''''''''''''''''''''''''''

                End If
            End If

            'Packing Plan
            Dim strTableName As String = ""
            If cboAgainst.SelectedItem.Value = 1 Then
                strTableName = CStr(intItemID)
            Else
                strTableName = CStr(ucPartNumber.UsrCtrlValue & "^" & strRefDetailID)
            End If

            If dsPackingPlan.Tables.Contains(strTableName) Then dsPackingPlan.Tables.Remove(strTableName)

            Dim dsPackings As DataSet
            Dim intPLoop As Integer
            strParam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeBigInt, intItemID, 0)
            dsPackings = dbac.fn_sp_DataSetTblNm("SP_02238_S_Packings", strParam, "Packings")

            If Not dsPackings Is Nothing Then
                Dim dtPackingPlan As New DataTable
                dtPackingPlan.TableName = strTableName
                dtPackingPlan.Columns.Add("ProductCode")
                dtPackingPlan.Columns.Add("Item")

                For intPLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
                    With dtPackingPlan
                        .Columns.Add(CStr(dsPackings.Tables("Packings").Rows(intPLoop)("Packing"))).Caption = dsPackings.Tables("Packings").Rows(intPLoop)("PackingHeader")
                    End With
                Next
                dtPackingPlan.AcceptChanges()

                Dim drPRow As DataRow
                drPRow = dtPackingPlan.NewRow
                drPRow("ProductCode") = ucPartNumber.UsrCtrlText
                drPRow("Item") = strItem
                dtPackingPlan.Rows.Add(drPRow)

                drPRow = dtPackingPlan.NewRow
                For intPLoop = 0 To dsPackings.Tables("Packings").Rows.Count - 1
                    drPRow(CStr(dsPackings.Tables("Packings").Rows(intPLoop)("Packing"))) = CStr(dsPackings.Tables("Packings").Rows(intPLoop)("PackingItemID"))
                Next
                dtPackingPlan.Rows.Add(drPRow)
                dtPackingPlan.AcceptChanges()

                dsPackingPlan.Tables.Add(dtPackingPlan)
                dsPackingPlan.AcceptChanges()
            End If
            HttpContext.Current.Session("DS_PackingPlan" & "_" & GID) = dsPackingPlan

            'dtRMSummaryGrid.Rows.Clear()
            Dim dvInvRMGrid As DataView = dtInvRMGrid.DefaultView
            dvInvRMGrid.Sort = "PartNumber ASC"
            Dim drRMRow As DataRow
            Dim drRMSRow() As DataRow

            For intLoop = 0 To dtRMSummaryGrid.Rows.Count - 1
                dtRMSummaryGrid.Rows(intLoop)("Quantity") = 0
                dtRMSummaryGrid.Rows(intLoop)("Trans_Quantity") = 0
            Next

            For intLoop = 0 To dvInvRMGrid.Count - 1
                'If strLastPartNumber <> dvInvRMGrid(intLoop)("PartNumber") And strLastUOMID <> dvInvRMGrid(intLoop)("TransUOMId") Then
                drRMSRow = dtRMSummaryGrid.Select("PartNumber = '" & dvInvRMGrid(intLoop)("PartNumber") & "' AND Trans_UOMID = " & dvInvRMGrid(intLoop)("TransUOMId"))
                If drRMSRow.Length = 0 Then
                    drRMRow = dtRMSummaryGrid.NewRow
                    drRMRow("PartNumber") = dvInvRMGrid(intLoop)("PartNumber")
                    drRMRow("ItemID") = dvInvRMGrid(intLoop)("ItemID")
                    drRMRow("Item") = dvInvRMGrid(intLoop)("Item")
                    drRMRow("UOM") = dvInvRMGrid(intLoop)("TransUOM")
                    drRMRow("Trans_UOMID") = dvInvRMGrid(intLoop)("TransUOMId")
                    drRMRow("Quantity") = CDbl(fnIIsDBNull(drRMRow("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                    drRMRow("Trans_Quantity") = CDbl(fnIIsDBNull(drRMRow("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                    drRMRow("IsSubJobApplicable") = False
                    dtRMSummaryGrid.Rows.Add(drRMRow)
                    dtRMSummaryGrid.AcceptChanges()
                Else
                    drRMSRow(0)("Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                    drRMSRow(0)("Trans_Quantity") = CDbl(fnIIsDBNull(drRMSRow(0)("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                    dtRMSummaryGrid.AcceptChanges()
                End If
            Next
            dtRMSummaryGrid.AcceptChanges()
            grdRMSummaryGrid.DataSource = dtRMSummaryGrid
            grdRMSummaryGrid.DataBind()
            HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID) = dtRMSummaryGrid

            dtInvRMGrid.AcceptChanges()
            grdInvRMGrid.DataSource = dtInvRMGrid
            grdInvRMGrid.DataBind()
            uplInvRMGrid.Update()
            HttpContext.Current.Session("DT_RMGrid" & "_" & GID) = dtInvRMGrid

            If UCase(strJobCardVsItems) = "ONE" Then

                If cboBaseItems.Items.Count = 2 Then

                    cboBaseItems.SelectedIndex = 1

                    Dim dtJCRMGrid As DataTable
                    dtJCRMGrid = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & GID), DataTable)
                    dtJCRMGrid.Rows.Clear()

                    Dim dtJobStageGrid As DataTable
                    dtJobStageGrid = CType(HttpContext.Current.Session("SessJCStageGrid" & "_" & GID), DataTable)
                    dtJobStageGrid.Rows.Clear()

                    If cboBaseItems.SelectedValue <> "-1" Then
                        'Raw Materials
                        Dim drRow() As DataRow
                        If cboAgainst.SelectedItem.Value = 1 Then
                            drRow = dtInvRMGrid.Select("BaseItemID = " & cboBaseItems.SelectedValue)
                        Else
                            Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
                            If strSplit.Length > 0 Then
                                drRow = dtInvRMGrid.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                            End If
                        End If

                        For intLoop = 0 To drRow.Length - 1
                            dtJCRMGrid.ImportRow(drRow(intLoop))
                        Next

                        ''''Stages
                        If cboAgainst.SelectedItem.Value = 1 Then
                            drRow = dtInvJobStage.Select("BaseItemID = " & cboBaseItems.SelectedValue)
                        Else
                            Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
                            If strSplit.Length > 0 Then
                                drRow = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                            End If
                        End If
                        For intLoop = 0 To drRow.Length - 1
                            dtJobStageGrid.ImportRow(drRow(intLoop))
                        Next


                        'Stages
                        'If cboAgainst.SelectedItem.Value = 1 Then
                        '    drRow = dtInvJobStage.Select("BaseItemID = " & cboBaseItems.SelectedValue)
                        'Else
                        '    Dim strSplit() As String = Split(cboBaseItems.SelectedItem.Value, "^")
                        '    If strSplit.Length > 0 Then
                        '        drRow = dtInvJobStage.Select("BaseItemID = " & strSplit(0) & " AND RefDetailID = " & strSplit(1))
                        '    End If
                        'End If
                        'For intLoop = 0 To drRow.Length - 1
                        '    dtJobStageGrid.ImportRow(drRow(intLoop))
                        'Next

                        dsPackingPlan = HttpContext.Current.Session("DS_PackingPlan" & "_" & GID)
                        If dsPackingPlan.Tables.Contains(CStr(cboBaseItems.SelectedValue)) Then
                            Dim intj As Integer
                            Dim inti As Integer
                            intj = 2
                            With dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue))
                                For inti = 2 To 21
                                    If intj <= .Columns.Count - 1 Then
                                        grdPackingPlan.Columns(inti).HeaderText = .Columns(intj).Caption
                                        intj = intj + 1
                                        grdPackingPlan.Columns(inti).HeaderStyle.CssClass = "viscol"
                                        grdPackingPlan.Columns(inti).FooterStyle.CssClass = "viscol"
                                        grdPackingPlan.Columns(inti).ItemStyle.CssClass = "viscol"
                                    Else
                                        grdPackingPlan.Columns(inti).HeaderStyle.CssClass = "hiddencol"
                                        grdPackingPlan.Columns(inti).FooterStyle.CssClass = "hiddencol"
                                        grdPackingPlan.Columns(inti).ItemStyle.CssClass = "hiddencol"
                                    End If
                                Next
                                grdPackingPlan.AutoGenerateColumns = False
                                grdPackingPlan.DataSource = dsPackingPlan.Tables(CStr(cboBaseItems.SelectedValue))
                                grdPackingPlan.DataBind()
                            End With
                        End If
                    End If

                    dtJobStageGrid.AcceptChanges()
                    HttpContext.Current.Session("SessJCStageGrid" & "_" & GID) = dtJobStageGrid

                    Dim grdStagePlan As UserControl
                    Dim grdStagePlanControl As usrctrl_IdeaGridVer21
                    grdStagePlan = CType(ParentObj.Parent.FindControl("grdStagePlan"), UserControl)
                    grdStagePlanControl = CType(grdStagePlan.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
                    If dtJobStageGrid.Rows.Count > 0 Then
                        grdStagePlanControl.GridViewDataBind("SessJCStageGrid" & "_" & GID)

                        Dim GVIdeaGrid As GridView = CType(grdStagePlanControl.FindControl("GV_IdeaGrid"), GridView)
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

                    End If

                    dtJCRMGrid.AcceptChanges()
                    HttpContext.Current.Session("SessJCRMGrid" & "_" & GID) = dtJCRMGrid

                    Dim grdRMGrid As UserControl
                    Dim grdRMGridControl As usrctrl_IdeaGridVer21
                    grdRMGrid = CType(ParentObj.Parent.FindControl("grdRMGrid"), UserControl)
                    grdRMGridControl = CType(grdRMGrid.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
                    If dtJCRMGrid.Rows.Count > 0 Then
                        grdRMGridControl.GridViewDataBind("SessJCRMGrid" & "_" & GID)
                        objGridGen.sbSelectMaxUomScale("SessJCRMGrid" & "_" & GID, grdRMGrid)
                    End If

                End If

                Dim dsItemStock As DataSet
                strParam = dbac.fn_concat("ItemID", EnumDbtype.DbTypeInteger, intItemID, 1)
                strParam &= dbac.fn_concat("BranchID", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strParam &= dbac.fn_concat("Year", EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strParam &= dbac.fn_concat("Date", EnumDbtype.DbTypeDBDate, txtDate.Text, 0)
                dsItemStock = dbac.fn_sp_DataSetTblNm("SP_02264_S_GetItemStockForJobCard", strParam, "ItemStock")

                Dim grdItemStock As GridView = CType(ParentObj.Parent.FindControl("grdItemStock"), GridView)
                Dim pnlItemStock As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlItemStock"), UpdatePanel)
                If Not dsItemStock Is Nothing Then
                    If dsItemStock.Tables.Count > 0 Then
                        grdItemStock.DataSource = dsItemStock.Tables(0)
                        grdItemStock.DataBind()
                        pnlItemStock.Update()
                    End If
                End If

            End If

            uplInvRMGrid.Update()
            uplBaseItems.Update()
            uplCopyItems.Update()

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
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

    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True

            ' ''Dim chkIsApproved As CheckBox = CType(ParentObj.Parent.FindControl("chkIsApproved"), CheckBox)
            ' ''If chkIsApproved.Checked = True Then
            ' ''    Cancel = False
            ' ''End If

            'Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            ' ''Dim usrctrl As New UserControl
            ' ''usrctrl = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            ' ''Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            ' ''Dim usrctrl1 As New UserControl
            ' ''usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            ' ''Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)


            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim dt As New DataTable

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            dt = CType(HttpContext.Current.Session("SessJCItemGrid" & "_" & GID), DataTable)
            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'hidRightsRate = amdvc.FindControl("hid_Rate")
            'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            'If (hidRightsRate.Value.ToLower = "y") Then
            '    objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            '    txt_Rate.CssClass = "txtbox_bold"
            '    objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            'End If

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    If dt.Rows(intRow)("AllowDeletion") = 1 Then
                        'Job Completed item should not edit umai 08-Jul-2015
                        Cancel = False
                        lblerrmsg.Text = "Item - Already Refered"
                        Exit Sub
                    Else

                        Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
                        If hid_RateOverRide.Value = 1 Then
                            'txt_Rate.CssClass = "txtbox"
                            objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
                        Else
                            txt_Rate.Attributes.Remove("disabled")
                            txt_Rate.Attributes.Add("disabled", True)
                            txt_Rate.CssClass = "txtbox_bold"
                            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
                        End If

                    End If
                End If
            End If
            
            'objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessJCItemGrid" & "_" & GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            DisabledGridCol()
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            objGridGen.sbSelectMaxUomScale("SessJCItemGrid" & "_" & GID, usrctrThirdLevel)

            ''objGridGen.sb_FocusDDL("txt_IPartNumber", ParentObj, usrctrlSecondLevel)

            objGridGen.sb_FocusDDL("txt_IRefNo", ParentObj, usrctrlSecondLevel)

            'Dim usrctrl As New UserControl
            'usrctrl = CType(ParentObj.FindControl("grdItemsGrid"), UserControl)
            'Dim usrctrl1 As New UserControl
            'usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            'Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            'Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            'Dim inti As Integer
            'If GVIdeaGrid.Rows.Count >= 1 Then
            '    For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '        If GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).Text <> "&nbsp;" Then
            '            If GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).Text <= 0 Then
            '                GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).CssClass = "usrchange_ratezerored"
            '            End If
            '        End If
            '    Next
            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"

        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)


        If hidid.Value <> "0" Then
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            'btnGridAdd.Style.Add("display", "hiddencol")
            btnGridAdd.CssClass = "hiddencol"

            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
            'btnGridClear.Style.Add("display", "hiddencol")
            btnGridClear.CssClass = "hiddencol"

            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_IPartNumber"), Usr_Ctrl_SearchListVer2)
            usrSL.UsrCtrlEnabled = False

            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            btn_Item.CssClass = "hiddencol"

        End If
        'GVIdeaGrid.Enabled = False
        'headerRow.Enabled = False
    End Sub

    Public Sub DisabledGridCol()
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim cbotype As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            If cbotype.SelectedValue = 1 Then
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
            Else
                GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'Private Sub sb_FillSnoSummary()
    '    'Dim dtItemDetGrid As DataTable
    '    'Dim dtQuotDetails As DataTable
    '    'Dim strParam As String = ""


    '    'Dim upnlItemGrid As UpdatePanel = CType(Me.ParentObj.FindControl("upnlQuotItemDet"), UpdatePanel)
    '    'Dim grdQuotItemDet As GridView = CType(Me.ParentObj.FindControl("grdQuotItemDet"), GridView)
    '    'Dim hidPriceListID As HiddenField = CType(Me.ParentObj.FindControl("hidPriceListID"), HiddenField)

    '    'dtQuotDetails = CType(HttpContext.Current.Session("SessQuot"), DataTable)
    '    'dtItemDetGrid = CType(HttpContext.Current.Session("DT_QuotItemDet"), DataTable)

    '    'dtItemDetGrid.Rows.Clear()

    '    'If Not dtQuotDetails Is Nothing Then
    '    '    If dtQuotDetails.Rows.Count > 0 Then
    '    '        For intLoop As Integer = 0 To dtQuotDetails.Rows.Count - 1
    '    '            Dim drRow As DataRow
    '    '            If dtQuotDetails.Rows(intLoop)("GroupItem") = 0 Then
    '    '                drRow = dtItemDetGrid.NewRow
    '    '                drRow("ItemId") = dtQuotDetails.Rows(intLoop)("ItemId")
    '    '                drRow("PartNumber") = dtQuotDetails.Rows(intLoop)("PartNumber")
    '    '                drRow("Item") = dtQuotDetails.Rows(intLoop)("Item")
    '    '                drRow("ListPrice") = dtQuotDetails.Rows(intLoop)("ListPrice")
    '    '                drRow("DiscountPercent") = dtQuotDetails.Rows(intLoop)("DisPer")
    '    '                drRow("Rate") = dtQuotDetails.Rows(intLoop)("Rate")
    '    '                drRow("Quantity") = dtQuotDetails.Rows(intLoop)("Qty")
    '    '                drRow("Amount") = dtQuotDetails.Rows(intLoop)("Amount")

    '    '                dtItemDetGrid.Rows.Add(drRow)
    '    '                dtItemDetGrid.AcceptChanges()
    '    '            Else
    '    '                strParam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtQuotDetails.Rows(intLoop)("ItemId"), 1)
    '    '                strParam &= dbac.fn_concat("PriceListID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidPriceListID.Value, 0)

    '    '                Dim dsGroupItems As DataSet
    '    '                dsGroupItems = dbac.fn_sp_DataSetTblNm("USP_00225_S_LastQuotationNo", strParam, "ComboItem")

    '    '                If Not dsGroupItems Is Nothing Then
    '    '                    If dsGroupItems.Tables("ComboItem").Rows.Count > 0 Then
    '    '                        For intloop1 As Integer = 0 To dsGroupItems.Tables("ComboItem").Rows.Count - 1
    '    '                            drRow = dtItemDetGrid.NewRow
    '    '                            drRow("ItemId") = dsGroupItems.Tables("ComboItem").Rows(intloop1)("ItemID")
    '    '                            drRow("PartNumber") = dsGroupItems.Tables("ComboItem").Rows(intloop1)("PartNumber")
    '    '                            drRow("Item") = dsGroupItems.Tables("ComboItem").Rows(intloop1)("Item")
    '    '                            drRow("ListPrice") = Format(CDbl(dsGroupItems.Tables("ComboItem").Rows(intloop1)("LISTPRICE")), "0.00")
    '    '                            drRow("DiscountPercent") = dtQuotDetails.Rows(intLoop)("DisPer")
    '    '                            drRow("Rate") = CDbl(drRow("ListPrice")) - (CDbl(drRow("ListPrice")) * (drRow("DiscountPercent") / 100))
    '    '                            drRow("Quantity") = dtQuotDetails.Rows(intLoop)("Qty")
    '    '                            drRow("Amount") = CDbl(drRow("Rate")) * CDbl(drRow("Quantity"))

    '    '                            dtItemDetGrid.Rows.Add(drRow)
    '    '                            dtItemDetGrid.AcceptChanges()
    '    '                        Next
    '    '                    End If
    '    '                End If
    '    '            End If
    '    '        Next

    '    '        HttpContext.Current.Session("DT_QuotItemDet") = dtItemDetGrid

    '    '        grdQuotItemDet.DataSource = dtItemDetGrid
    '    '        grdQuotItemDet.DataBind()
    '    '        upnlItemGrid.Update()
    '    'End If
    '    '       End If

    '    'Dim DT_JobCardSnoSummary As DataTable
    '    Dim dtSno As New DataTable
    '    Dim drRow As DataRow

    '    Dim DT_JobCardSnoSummary As DataTable = CType(HttpContext.Current.Session("DT_JobCardSnoSummary"), DataTable)
    '    Dim dt As DataTable = CType(HttpContext.Current.Session("SessJCItemGrid"), DataTable)

    '    Dim upnlSNOSummary As UpdatePanel = CType(Me.ParentObj.FindControl("upnlSNOSummary"), UpdatePanel)
    '    Dim grdSNOSummary As GridView = CType(Me.ParentObj.FindControl("grdSNOSummary"), GridView)

    '    Dim hidid As HiddenField = CType(Me.ParentObj.FindControl("hidid"), HiddenField)
    '    Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
    '    Dim strSNO As String

    '    If cboAgainst.SelectedItem.Value = 2 Then
    '        strSNO = "S"
    '    ElseIf cboAgainst.SelectedItem.Value = 3 Then
    '        strSNO = "W"
    '    ElseIf cboAgainst.SelectedItem.Value = 4 Then
    '        strSNO = "J"
    '    End If

    '    If hidid.Value = "0" Then
    '        If Not dt Is Nothing Then
    '            If dt.Rows.Count > 0 Then

    '                For intLoop As Integer = 0 To dt.Rows.Count - 1
    '                    drRow = DT_JobCardSnoSummary.NewRow
    '                    drRow("VoucherSerialID") = 0
    '                    drRow("VoucherDetailID") = 0
    '                    drRow("VoucherID") = 0
    '                    drRow("VoucherLineID") = 0
    '                    drRow("ItemID") = dt.Rows(intLoop)("ItemID")
    '                    drRow("SerialNo") = strSNO & Right(HttpContext.Current.Session("FinYear"), 2) & "-" & dt.Rows(intLoop)("RefID")
    '                    drRow("Quantity") = dt.Rows(intLoop)("Qty")
    '                    drRow("HSerialID") = 0
    '                    drRow("AllowDeletion") = 0
    '                    drRow("ICURRENT_AMD") = "I"

    '                    DT_JobCardSnoSummary.Rows.Add(drRow)
    '                    DT_JobCardSnoSummary.AcceptChanges()
    '                Next
    '                HttpContext.Current.Session("DT_JobCardSnoSummary") = DT_JobCardSnoSummary

    '                grdSNOSummary.DataSource = HttpContext.Current.Session("DT_JobCardSnoSummary")
    '                grdSNOSummary.DataBind()
    '                upnlSNOSummary.Update()

    '            End If
    '        End If
    '    End If

    'End Sub

    ''Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    ''End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub

End Class
