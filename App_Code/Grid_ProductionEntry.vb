Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_ProductionEntry
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As New System.Web.UI.Control
    Dim objGridGen As New GridGen
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As New Label
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'Dim hid_spiss As HtmlInputHidden = CType(headerRow.FindControl("hidspiss"), HtmlInputHidden)
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("ProdEntryflag") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_10508_S_ProductionEntryDetails", dbac.fn_concat("ProductionEntryId ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessProdEntry" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessProdEntry" + "_" + GID)
                objGridGen.sbSelectMaxUomScale("SessProdEntry" + "_" + GID, usrctrThirdLevel)
                objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
                sbCalcSummaryGrid()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        sbCalcSummaryGrid()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessProdEntry" + "_" + GID, usrctrThirdLevel)
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Private Sub sbCalcSummaryGrid()
        Dim dtSummaryGrid As DataTable
        Dim dtProEntryGrid As DataTable
        Dim intloop As Integer
        Dim drPERow() As DataRow
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dtSummaryGrid = CType(HttpContext.Current.Session("DT_PE_SummaryGrid" + "_" + GID), DataTable)
            Dim grdSummaryGrid As GridView = CType(ParentObj.Parent.FindControl("grdSummaryGrid"), GridView)
            Dim pnlSummaryGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlSummaryGrid"), UpdatePanel)

            dtProEntryGrid = CType(HttpContext.Current.Session("SessProdEntry" + "_" + GID), DataTable)
            dtSummaryGrid.Rows.Clear()
            For intloop = 0 To dtProEntryGrid.Rows.Count - 1
                drPERow = dtSummaryGrid.Select("JobID = " & dtProEntryGrid.Rows(intloop)("JobID") & " AND JobDetID = " & dtProEntryGrid.Rows(intloop)("JobDetID") & " AND StageID = " & dtProEntryGrid.Rows(intloop)("StageID"))
                If drPERow.Length > 0 Then
                    drPERow(0)("Qty") = Val(fnIIsDBNull(drPERow(0)("Qty"), 0)) + Val(fnIIsDBNull(dtProEntryGrid.Rows(intloop)("Qty"), 0))
                Else
                    Dim drRow As DataRow
                    drRow = dtSummaryGrid.NewRow
                    drRow("JobID") = dtProEntryGrid.Rows(intloop)("JobID")
                    drRow("JobNo") = dtProEntryGrid.Rows(intloop)("JobNo")
                    drRow("JobDetID") = dtProEntryGrid.Rows(intloop)("JobDetID")
                    drRow("PartNumber") = dtProEntryGrid.Rows(intloop)("PartNumber")
                    drRow("ItemId") = dtProEntryGrid.Rows(intloop)("ItemId")
                    drRow("Item") = dtProEntryGrid.Rows(intloop)("Item")
                    drRow("StageID") = dtProEntryGrid.Rows(intloop)("StageID")
                    drRow("Stage") = dtProEntryGrid.Rows(intloop)("Stage")
                    drRow("Qty") = dtProEntryGrid.Rows(intloop)("Qty")
                    drRow("UOM") = dtProEntryGrid.Rows(intloop)("UOM")
                    dtSummaryGrid.Rows.Add(drRow)
                    dtSummaryGrid.AcceptChanges()
                End If
            Next

            HttpContext.Current.Session("DT_PE_SummaryGrid" + "_" + GID) = dtSummaryGrid
            grdSummaryGrid.DataSource = dtSummaryGrid
            grdSummaryGrid.DataBind()
            pnlSummaryGrid.Update()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        sbCalcSummaryGrid()

        objGridGen.sbSelectMaxUomScale("SessProdEntry" + "_" + GID, usrctrThirdLevel)
    End Sub
    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub
    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        sbCalcSummaryGrid()
        objGridGen.sbSelectMaxUomScale("SessProdEntry" + "_" + GID, usrctrThirdLevel)
    End Sub
    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub
    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub
    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrCtrl As New UserControl
            Dim usrCtrl1 As New UserControl
            Dim GVIdeaGrid As GridView
            Dim headerRow As GridViewRow
            Dim dt As DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            usrCtrl = CType(ParentObj.FindControl("Thirdlevel"), UserControl)
            usrCtrl1 = CType(usrCtrl.FindControl("Secondlevel"), UserControl)
            GVIdeaGrid = CType(usrCtrl1.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrCtrl1.FindControl("lblerrmsg"), Label)
            headerRow = GVIdeaGrid.HeaderRow

            Dim txt_JobDetID As HiddenField = CType(headerRow.FindControl("txt_JobDetID"), HiddenField)
            Dim txt_StageID As HiddenField = CType(headerRow.FindControl("txt_StageID"), HiddenField)
            Dim txt_JobStatus As HiddenField = CType(headerRow.FindControl("txt_JobStatus"), HiddenField)
            'Dim txt_JobDate As TextBox = CType(headerRow.FindControl("txt_JobDate"), TextBox)

            dt = CType(HttpContext.Current.Session("SessProdEntry" + "_" + GID), DataTable)
            objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
            'Dim txtVoucherDate As TextBox = CType(ParentObj.FindControl("txtreqdt"), TextBox)
            'If CDate(txtVoucherDate.Text) <= CDate(txt_JobDate.Text) Then
            '    lblerrmsg.Text = "Voucher Date should be >= Job Date"
            '    Cancel = False
            'End If

            'If txt_JobStatus.Value = 1 Then
            '    lblerrmsg.Text = "Job Completed, Production Entry Not allowed"
            '    Cancel = False
            'ElseIf txt_JobStatus.Value > 1 Then
            '    lblerrmsg.Text = "Job is Not Open, contact System Administrator"
            '    Cancel = False
            'End If

            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If ConfigurationManager.AppSettings("ItemDuplication") <> 1 Then
                    If GVIdeaGrid.Rows(intIndex).Cells(7).Text = txt_JobDetID.Value And GVIdeaGrid.Rows(intIndex).Cells(10).Text = txt_StageID.Value Then
                        Cancel = False
                        lblerrmsg.Text = "Item - Duplication"
                        Exit For
                    End If
                End If
            Next


            'If Not dt Is Nothing Then
            '    If dt.Rows.Count > 0 Then
            '        If ConfigurationManager.AppSettings("ItemDuplication") <> 1 Then
            '            Dim dr() As DataRow
            '            dr = dt.Select("JobDetID=" & txt_JobDetID.Value & " AND StageID=" & txt_StageID.Value)
            '            If dr.Length >= 1 Then
            '                Cancel = False
            '                lblerrmsg.Text = "Item - Duplication"
            '            End If
            '        End If
            '    End If
            'End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete

    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit

    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        HideCol()
        objGridGen.sb_FocusTxt("txt_Barcode", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Return "SessProdEntry" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        'objGridGen.sbSelectMaxUomScale("SessProdEntry", usrctrThirdLevel)
        'objGridGen.sb_FocusDDL("txt_Barcode", ParentObj, usrctrlSecondLevel)
        'HideCol()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GV_AddBtn As New Button
            GV_AddBtn = CType(usrctrl1.FindControl("GridView_btnAdd"), Button)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    'Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    'End Sub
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

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
