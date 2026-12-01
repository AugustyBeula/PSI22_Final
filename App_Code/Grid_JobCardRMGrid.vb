Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_JobCardRMGrid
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
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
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
            usrctrThirdLevel = CType(ParentObj.FindControl("grdRMGrid"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObjCal(ByRef varParentObj As System.Web.UI.Control)
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("grdRMGrid"), UserControl)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            objGridGen.sb_FocusDDL("txt_RStageName", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessJCRMGrid" & "_" & GID, usrctrThirdLevel)

            sbUpdateRMInvGrid()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            objGridGen.sb_FocusDDL("txt_RStageName", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessJCRMGrid" & "_" & GID, usrctrThirdLevel)

            sbUpdateRMInvGrid()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sbUpdateRMInvGrid()
        Dim dtInvRMGrid As New DataTable
        Dim dtRMSummaryGrid As New DataTable
        Dim strLastPartNumber As String = ""
        Dim intLoop As Integer
        Dim dtRM As DataTable
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Try
            dtRM = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & GID), DataTable)

            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim grdInvRMGrid As GridView = CType(ParentObj.Parent.FindControl("grdInvRMGrid"), GridView)
            Dim grdRMSummaryGrid As GridView = CType(ParentObj.Parent.FindControl("grdRMSummaryGrid"), GridView)
            Dim uplInvRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplInvRMGrid"), UpdatePanel)

            dtInvRMGrid = HttpContext.Current.Session("DT_RMGrid" & "_" & GID)
            dtRMSummaryGrid = HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID)

            If dtRM.Rows.Count > 0 Then
                For intLoop = 0 To dtRM.Rows.Count - 1
                    Dim drRow() As DataRow
                    If cboAgainst.SelectedItem.Value = 1 Then
                        drRow = dtInvRMGrid.Select("Convert(BaseItemID, 'System.Int32') = " & dtRM.Rows(intLoop)("BaseItemID") & " AND Convert(ItemID, 'System.Int32') = " & dtRM.Rows(intLoop)("ItemID") & " AND Convert(OrdNo, 'System.Int32') = " & dtRM.Rows(intLoop)("OrdNo"))
                        'drRow = dtInvRMGrid.Select("BaseItemID = " & dtRM.Rows(intLoop)("BaseItemID") & " AND ItemID = " & dtRM.Rows(intLoop)("ItemID") & " AND OrdNo = " & dtRM.Rows(intLoop)("OrdNo"))
                    Else
                        'Shanmuga 5-Feb-2015
                        drRow = dtInvRMGrid.Select(String.Format("BaseItemID = '{0}'", dtRM.Rows(intLoop)("BaseItemID")) & String.Format(" AND ItemID = '{0}'", dtRM.Rows(intLoop)("ItemID")) & String.Format(" AND RefDetailID = '{0}'", dtRM.Rows(intLoop)("RefDetailID")) & String.Format(" AND OrdNo = '{0}'", dtRM.Rows(intLoop)("OrdNo")))
                        'drRow = dtInvRMGrid.Select("BaseItemID = " & dtRM.Rows(intLoop)("BaseItemID") & " AND ItemID = " & dtRM.Rows(intLoop)("ItemID") & " AND RefDetailID = " & dtRM.Rows(intLoop)("RefDetailID") & " AND OrdNo = " & dtRM.Rows(intLoop)("OrdNo"))
                        'drRow = dtInvRMGrid.Select("BaseItemID = " & dtRM.Rows(intLoop)("BaseItemID") & " AND RefDetailID = " & dtRM.Rows(intLoop)("RefDetailID") & " AND OrdNo = " & dtRM.Rows(intLoop)("OrdNo"))
                    End If

                    If drRow.Length > 0 Then
                        drRow(0)("Qty") = dtRM.Rows(intLoop)("Qty")
                        drRow(0)("TransQty") = dtRM.Rows(intLoop)("TransQty")
                        dtInvRMGrid.AcceptChanges()
                    Else
                        dtInvRMGrid.ImportRow(dtRM.Rows(intLoop))
                        dtInvRMGrid.AcceptChanges()
                    End If
                Next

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
                        ' ''drRMRow = dtRMSummaryGrid.NewRow
                        ' ''drRMRow("PartNumber") = dvInvRMGrid(intLoop)("PartNumber")
                        ' ''drRMRow("ItemID") = dvInvRMGrid(intLoop)("ItemID")
                        ' ''drRMRow("Item") = dvInvRMGrid(intLoop)("Item")
                        ' ''drRMRow("UOM") = dvInvRMGrid(intLoop)("TransUOM")
                        ' ''drRMRow("Trans_UOMID") = dvInvRMGrid(intLoop)("TransUOMId")
                        ' ''drRMRow("Quantity") = CDbl(fnIIsDBNull(drRMRow("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                        ' ''drRMRow("Trans_Quantity") = CDbl(fnIIsDBNull(drRMRow("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                        ' ''drRMRow("IsSubJobApplicable") = False
                        ' ''drRMRow("AllowDeletion") = 0
                        ' ''dtRMSummaryGrid.Rows.Add(drRMRow)
                        ' ''dtRMSummaryGrid.AcceptChanges()

                        drRMRow = dtRMSummaryGrid.NewRow
                        drRMRow("PartNumber") = dvInvRMGrid(intLoop)("PartNumber")
                        drRMRow("ItemID") = dvInvRMGrid(intLoop)("ItemID")
                        drRMRow("Item") = dvInvRMGrid(intLoop)("Item")
                        drRMRow("UOM") = dvInvRMGrid(intLoop)("TransUOM")
                        drRMRow("Quantity") = CDbl(fnIIsDBNull(drRMRow("Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("Qty"))
                        drRMRow("Trans_Quantity") = CDbl(fnIIsDBNull(drRMRow("Trans_Quantity"), 0)) + CDbl(dvInvRMGrid(intLoop)("TransQty"))
                        drRMRow("IsSubJobApplicable") = False
                        drRMRow("Trans_UOMID") = dvInvRMGrid(intLoop)("TransUOMId")
                        drRMRow("JobRMPlanSummaryID") = ""
                        drRMRow("AllowDeletion") = 0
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

                dvInvRMGrid.Sort = "BaseItemID ASC,OrdNo ASC"
                dtInvRMGrid.AcceptChanges()
                grdInvRMGrid.DataSource = dtInvRMGrid
                grdInvRMGrid.DataBind()
                uplInvRMGrid.Update()
                HttpContext.Current.Session("DT_RMGrid" & "_" & GID) = dtInvRMGrid
            End If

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

    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
      
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try
            
            Cancel = True
            
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Dim dtInvRMGrid As DataTable
        Dim dtRMSummaryGrid As DataTable
        Dim intLoop As Integer
        Dim dtRM As DataTable
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Try
            Cancel = True
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            dtRM = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & GID), DataTable)

            If fnIIsDBNull(dtRM.Rows(intRow)("AllowDeletion"), 0) = 1 Or fnIIsDBNull(dtRM.Rows(intRow)("IsRollPlan"), 0) = 1 Then
                Cancel = False
                If fnIIsDBNull(dtRM.Rows(intRow)("AllowDeletion"), 0) = 1 Then
                    lblerrmsg.Text = "This Item " & dtRM.Rows(intRow)("PartNumber") & " Already referred."
                ElseIf fnIIsDBNull(dtRM.Rows(intRow)("IsRollPlan"), 0) = 1 Then
                    lblerrmsg.Text = "This Item " & dtRM.Rows(intRow)("PartNumber") & " Already referred in Roll Planning"
                End If
                Exit Sub
            End If

            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim grdInvRMGrid As GridView = CType(ParentObj.Parent.FindControl("grdInvRMGrid"), GridView)
            Dim grdRMSummaryGrid As GridView = CType(ParentObj.Parent.FindControl("grdRMSummaryGrid"), GridView)
            Dim uplInvRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplInvRMGrid"), UpdatePanel)

            dtInvRMGrid = CType(HttpContext.Current.Session("DT_RMGrid" & "_" & GID), DataTable)
            dtRMSummaryGrid = CType(HttpContext.Current.Session("DT_RMSummaryGrid" & "_" & GID), DataTable)

            Dim drRow() As DataRow
            If cboAgainst.SelectedItem.Value = 1 Then
                drRow = dtInvRMGrid.Select("BaseItemID = " & dtRM.Rows(intRow)("BaseItemID") & " AND ItemID = " & dtRM.Rows(intRow)("ItemID") & " AND OrdNo = " & dtRM.Rows(intRow)("OrdNo"))
            Else
                'Shanmuga 25-Feb-2015
                drRow = dtInvRMGrid.Select(String.Format("BaseItemID = '{0}'", dtRM.Rows(intRow)("BaseItemID")) & String.Format(" AND ItemID = '{0}'", dtRM.Rows(intRow)("ItemID")) & String.Format(" AND RefDetailID = '{0}'", dtRM.Rows(intRow)("RefDetailID")) & String.Format(" AND OrdNo = '{0}'", dtRM.Rows(intRow)("OrdNo")))
                'drRow = dtInvRMGrid.Select("BaseItemID = " & dtRM.Rows(intRow)("BaseItemID") & " AND ItemID = " & dtRM.Rows(intRow)("ItemID") & " AND RefDetailID = " & dtRM.Rows(intRow)("RefDetailID") & " AND OrdNo = " & dtRM.Rows(intRow)("OrdNo"))
            End If
            For intLoop = 0 To drRow.Length - 1
                dtInvRMGrid.Rows.Remove(drRow(intLoop))
            Next

            dtInvRMGrid.AcceptChanges()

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

            dvInvRMGrid.Sort = "BaseItemID ASC,OrdNo ASC"
            dtInvRMGrid.AcceptChanges()
            grdInvRMGrid.DataSource = dtInvRMGrid
            grdInvRMGrid.DataBind()
            HttpContext.Current.Session("DT_RMGrid" & "_" & GID) = dtInvRMGrid

            uplInvRMGrid.Update()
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
            Dim lblmsgdisplay As Label = CType(ParentObj.Parent.FindControl("lblmsgdisplay"), Label)
            'Dim lblmsgdisplay As HtmlGenericControl = CType(ParentObj.Parent.FindControl("lblmsgdisplay"), HtmlGenericControl)
            Dim uplRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplRMGrid"), UpdatePanel)
            lblmsgdisplay.Text = ""
            uplRMGrid.Update()

            objGridGen.sb_FocusDDL("txt_RStageName", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim bolAllowDelete As Boolean = True
            Dim bolAllowUpdate As Boolean = True
            'Dim hid_RateOverRide As HiddenField = CType(ParentObj.parent.findControl("hidreateoverride"), HiddenField)
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim hidJobcardVsItems As HiddenField = CType(ParentObj.Parent.FindControl("hidJobcardVsItems"), HiddenField)
            '''sathish
            ' ''If Not HttpContext.Current.Session("SessJCRMGridTemp") Is Nothing Then
            ' ''    HttpContext.Current.Session("SessJCRMGrid") = HttpContext.Current.Session("SessJCRMGridTemp")
            ' ''End If

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            If UCase(hidJobcardVsItems.Value) = "ONE" Then
                If (HttpContext.Current.Session("MfgJobCardflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                    Dim ds As DataSet
                    ds = dbac.fn_sp_DataSet("SP_02249_S_Job", dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                    dt = ds.Tables(2)

                    Dim lngJobItemID As Long = 0
                    Dim lngRefDetailID As Long = 0
                    Dim intOrdNo As Integer = 0
                    Dim intLoop As Integer
                    For intLoop = 0 To dt.Rows.Count - 1
                        If lngJobItemID <> CLng(dt.Rows(intLoop)("BaseItemID")) And lngRefDetailID <> CLng(dt.Rows(intLoop)("RefDetailID")) Then
                            intOrdNo = 1
                            lngJobItemID = CLng(dt.Rows(intLoop)("BaseItemID"))
                            lngRefDetailID = CLng(dt.Rows(intLoop)("RefDetailID"))
                        End If
                        dt.Rows(intLoop)("OrdNo") = intOrdNo
                        intOrdNo = intOrdNo + 1
                    Next intLoop

                    dt.AcceptChanges()

                    If dt.Rows.Count > 0 Then
                        HttpContext.Current.Session("SessJCRMGrid" & "_" & GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessJCRMGrid" & "_" & GID)
                    End If
                    HideCol()

                    'Fill Packing
                    Dim grdPackingPlan As GridView = CType(ParentObj.Parent.FindControl("grdPackingPlan"), GridView)
                    Dim dsPackingPlan As DataSet = CType(HttpContext.Current.Session("DS_PackingPlan" & "_" & GID), DataSet)
                    Dim cboBaseItems As DropDownList = CType(ParentObj.Parent.FindControl("cboBaseItems"), DropDownList)

                    If Not dsPackingPlan Is Nothing Then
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
                End If
            End If
            objGridGen.sbSelectMaxUomScale("SessJCRMGrid" & "_" & GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("grdRMGrid"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_RItemid"), HiddenField)
            Dim txtPartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_RPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txtTransUomID As HiddenField = CType(headerRow.FindControl("txt_RTransUomID"), HiddenField)
            Dim txtROrdNo As HiddenField = CType(headerRow.FindControl("txt_ROrdNo"), HiddenField)

            Dim txt_RStageID As HiddenField = CType(headerRow.FindControl("txt_RStageID"), HiddenField)
            Dim txt_RStageName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_RStageName"), Usr_Ctrl_SearchListVer2)

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & GID), DataTable)
            Dim dritem() As DataRow
            Dim drChkDup() As DataRow
            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(6).Text = txtItemID.Value And GVIdeaGrid.Rows(intIndex).Cells(17).Text <> txtTransUomID.Value Then
                    Cancel = False
                    lblerrmsg.Text = txtPartNumber.UsrCtrlText & " - with same UOM only allowed."
                    Exit For
                End If
            Next

            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(6).Text = txtItemID.Value And GVIdeaGrid.Rows(intIndex).Cells(3).Text = txt_RStageID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Same Stage and Item already Exist."
                    Exit For
                End If
            Next

            'If dt.Rows.Count > 0 Then
            '    dritem = dt.Select("ItemID = " & txtItemID.Value & " AND TransUOMId <> " & txtTransUomID.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = txtPartNumber.UsrCtrlText & " - with same UOM only allowed."
            '    End If

            '    '''''''''''
            '    drChkDup = dt.Select("ItemID = " & txtItemID.Value & " AND StageID = " & txt_RStageID.Value)
            '    If (drChkDup.Length >= 1) Then
            '        Cancel = False
            '        '''lblerrmsg.Text = "Same Stage " & txt_RStageName.UsrCtrlText & " and Same Item " & txtPartNumber.UsrCtrlText & " already Exist."
            '        lblerrmsg.Text = "Same Stage and Item already Exist."
            '    End If
            '    ''''''''''''
            'End If

            '
            ''''''''''''''''Reference Integrity
            'Dim drChkRow() As DataRow
            'Dim dtJS As DataTable
            'dtJS = CType(HttpContext.Current.Session("SessJCStageGrid"), DataTable)
            'drChkRow = dtJS.Select("StageID = " & txt_RStageID.Value)
            'If drChkRow.Length <= 0 Then
            '    Cancel = False
            '    lblerrmsg.Text = "Stage - Not Referred in Stage Details"
            'End If

            ''''''''''''''''''''''''''''''''''''''''''''''''''''''''
            '

            Dim dvRM As DataView = dt.DefaultView
            dvRM.Sort = "OrdNo DESC"

            If dvRM.Count > 0 Then
                txtROrdNo.Value = Val(dvRM(0)("OrdNo")) + 1
            Else
                txtROrdNo.Value = 1
            End If
            dvRM.Sort = "OrdNo ASC"

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Dim dtRM As DataTable
        Try
            'Dim strMsg As String = ""
            'dtRM = CType(HttpContext.Current.Session("SessJCRMGrid"), DataTable)

            'If dtRM.Rows(intRow)("IsRollPlan") = 1 Or dtRM.Rows(intRow)("AllowDeletion") = 1 Then
            '    Cancel = False
            '    strMsg = "Could not edit"
            'Else
            '    Cancel = True
            'End If
            Cancel = True
            'lblerrmsg1.Text = strMsg

            'lblErrMsg.InnerHtml &= ds.Tables("ReqItemDet").Rows(intLoop)("PartNumber") & " - Sale Rate (" & Math.Round(ds.Tables("ReqItemDet").Rows(intLoop)("SaleRate"), 2) & ") Should be > than Cost Price (" & Math.Round(CDbl(strCurrentCostPrice), 2) & ")" & "<br>"

            Dim lblmsgdisplay As HtmlGenericControl = CType(ParentObj.Parent.FindControl("lblmsgdisplay"), HtmlGenericControl)
            Dim uplRMGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("uplRMGrid"), UpdatePanel)

            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            dtRM = CType(HttpContext.Current.Session("SessJCRMGrid" & "_" & GID), DataTable)

            If fnIIsDBNull(dtRM.Rows(intRow)("AllowDeletion"), 0) = 1 Or fnIIsDBNull(dtRM.Rows(intRow)("IsRollPlan"), 0) = 1 Then
                Cancel = False
                If fnIIsDBNull(dtRM.Rows(intRow)("AllowDeletion"), 0) = 1 Then
                    lblmsgdisplay.InnerHtml = "This Item " & dtRM.Rows(intRow)("PartNumber") & " Already referred.<br> Cannot be Modified"
                ElseIf fnIIsDBNull(dtRM.Rows(intRow)("IsRollPlan"), 0) = 1 Then
                    lblmsgdisplay.InnerHtml = "This Item " & dtRM.Rows(intRow)("PartNumber") & " Already referred in Roll Planning. <br> Cannot be modified"
                End If
                uplRMGrid.Update()
                Exit Sub
            End If
            Cancel = True

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessJCRMGrid" & "_" & GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            Dim hidGID As HiddenField = CType(Me.ParentObj.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            objGridGen.sbSelectMaxUomScale("SessJCRMGrid" & "_" & GID, usrctrThirdLevel)
            HideCol()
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

        Dim hidid As HiddenField = CType(ParentObj.Parent.FindControl("hidid"), HiddenField)

        If hidid.Value <> "0" Then
            'Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            'btnGridAdd.Style.Add("display", "none")
            ' btnGridAdd.CssClass = "hiddencol"

            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
            btnGridClear.Style.Add("display", "table-cell")
            ' btnGridClear.CssClass = "hiddencol"

            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_RPartNumber"), Usr_Ctrl_SearchListVer2)
            usrSL.UsrCtrlEnabled = True

            'Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            'btn_Item.CssClass = "hiddencol"
        End If

        ''' Command no need to display off the add botton
        ' ''Dim dt As DataTable = CType(HttpContext.Current.Session("SessJCRMGrid"), DataTable)
        ' ''Dim intLoop As Integer
        ' ''Dim bolIsDesign As Boolean = False
        ' ''For intLoop = 0 To dt.Rows.Count - 1
        ' ''    If fnIIsDBNull(dt.Rows(intLoop)("DesignID"), 0) <> 0 And CStr(fnIIsDBNull(dt.Rows(intLoop)("DesignID"))) <> "" Then
        ' ''        bolIsDesign = True
        ' ''        Exit For
        ' ''    End If
        ' ''Next intLoop

        ' ''If bolIsDesign Then
        ' ''    Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        ' ''    btnGridAdd.Style.Add("display", "none")
        ' ''    'btnGridAdd.CssClass = "hiddencol"
        ' ''Else
        ' ''    Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        ' ''    'btnGridAdd.CssClass = "viscol"
        ' ''    btnGridAdd.Style.Add("display", "table-cell")
        ' ''    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "viscol"
        ' ''    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "viscol"
        ' ''    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "viscol"
        ' ''    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
        ' ''    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
        ' ''    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"
        ' ''End If

        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"

        'GVIdeaGrid.Enabled = False
        'headerRow.Enabled = False
    End Sub

    ' ''Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    ' ''End Sub
    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
