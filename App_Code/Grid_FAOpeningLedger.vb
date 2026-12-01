Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_FAOpeningLedger
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim dtOpeningLedger As DataTable
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim lblLoadMessage As Label = CType(ParentObj.Parent.FindControl("lblLoadMessage"), Label)
            Dim pnlLoadMessage As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlLoadMessage"), UpdatePanel)
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(HttpContext.Current.Session("SessOpenLed" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList
                    Dim strData As String = ""

                    strData = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ID, 1)
                    strData &= dbac.fn_concat("FA_FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                    astrData.Add(strData)
                    astrSql.Add("SP_FA_01046_S_OpeningLedger")
                    astrNme.Add("OpeningLed")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        If ds.Tables("OpeningLed").Rows.Count > 0 Then
                            dt = ds.Tables("OpeningLed")
                            HttpContext.Current.Session("SessOpenLed" + "_" + GID) = dt
                            usrctrlSecondLevel.GridViewDataBind("SessOpenLed" + "_" + GID)
                            objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
                        Else
                            lblLoadMessage.Text = "There is no Opening Ledgers in this Branch"
                            pnlLoadMessage.Update()
                        End If
                    Else
                        lblLoadMessage.Text = "There is no Opening Ledgers in this Branch"
                        pnlLoadMessage.Update()
                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If
            loadDropdown()
            ' objGridGen.sbSelectMaxUomScale("SessOpenLed", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            loadDropdown()
            objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessOpenLed", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        loadDropdown()
        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessOpenLed", usrctrThirdLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        ' loadDropdown()
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        loadDropdown()
        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
        ' objGridGen.sbSelectMaxUomScale("SessOpenLed", usrctrThirdLevel)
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
            Dim txtLedgerID As HiddenField = CType(headerRow.FindControl("txt_Ledgerid"), HiddenField)
            Dim dtAdhocSIN As DataTable = CType(HttpContext.Current.Session("SessOpenLed" + "_" + GID), DataTable)
            Dim dr() As DataRow

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtLedgerID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Ledger - Duplication"
                    Exit For
                End If
            Next

            'dr = dtAdhocSIN.Select("LedgerId=" & txtLedgerID.Value)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Ledger - Duplication"
            'End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dt As DataTable
        dt = CType(HttpContext.Current.Session("SessOpenLed" + "_" + GID), DataTable)
        If dt.Rows(intRow)("AllowDeletion") = 1 Then
            Cancel = False
        End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
            Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SessOpenLed" + "_" + GID), DataTable)

            Dim ddbLedType_id As DropDownList = CType(headerRow.FindControl("dd_LedType"), DropDownList)
            ddbLedType_id.SelectedValue = dtAdhocID.Rows(intRow)("LedType_id")
            objGridGen.sb_FocusTxt("txt_Amount", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear

        Cancel = False
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txtLedgerid As HiddenField
        Dim txtAmount As TextBox
        Dim ddLedType As DropDownList
        Dim ddLedType_ID As HiddenField
        Dim txtOpeningId As HiddenField
        Dim txtDelFlg As HiddenField
        Dim ds1 As New DataSet
        Dim pnlgrid As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGrid"), UpdatePanel)
        Dim txtLedger As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Ledger"), Usr_Ctrl_SearchListVer2)
        Dim lblLoadMessage As Label = CType(ParentObj.Parent.FindControl("lblLoadMessage"), Label)
        Dim pnlLoadMessage As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlLoadMessage"), UpdatePanel)
        txtLedgerid = CType(headerRow.FindControl("txt_Ledgerid"), HiddenField)
        txtAmount = CType(headerRow.FindControl("txt_Amount"), TextBox)
        ddLedType = CType(headerRow.FindControl("dd_LedType"), DropDownList)
        ddLedType_ID = CType(headerRow.FindControl("dd_LedType_ID"), HiddenField)
        txtOpeningId = CType(headerRow.FindControl("txt_OpeningId"), HiddenField)
        txtDelFlg = CType(headerRow.FindControl("txt_DelFlg"), HiddenField)
        ddLedType.Items.Clear()
        txtLedger.UsrCtrlText = ""
        txtLedger.UsrCtrlValue = ""
        txtLedger.UsrCtrl_AcceptChanges()
        txtAmount.Text = ""
        ddLedType_ID.Value = ""
        txtOpeningId.Value = ""
        txtDelFlg.Value = ""
        Dim lstACT As New ListItem
        lstACT = New ListItem("CR", 1)
        ddLedType.Items.Add(lstACT)
        lstACT = New ListItem("DB", 2)
        ddLedType.Items.Add(lstACT)
        ddLedType_ID.Value = 1

        lblLoadMessage.Text = ""
        pnlLoadMessage.Update()

        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessOpenLed", usrctrThirdLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessOpenLed" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        loadDropdown()
        objGridGen.sb_FocusDDL("txt_Ledger", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessOpenLed", usrctrThirdLevel)
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim ddLedType As DropDownList
        Dim hidLedType_ID As HiddenField
        ddLedType = CType(headerRow.FindControl("dd_LedType"), DropDownList)
        hidLedType_ID = CType(headerRow.FindControl("txt_Ledgerid"), HiddenField)
        ddLedType.Items.Clear()
        Dim lstACT As New ListItem
        lstACT = New ListItem("CR", 1)
        ddLedType.Items.Add(lstACT)
        lstACT = New ListItem("DB", 2)
        ddLedType.Items.Add(lstACT)
    End Sub

    Public Sub DisabledGridAdd(ByVal cbotype As DropDownList)
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            'Dim cbotype As DropDownList = CType(ParentObj.Parent.FindControl("cboType"), DropDownList)

            If cbotype.SelectedValue = 2 Then
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "viscol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "viscol"
            Else
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).HeaderStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).ItemStyle.CssClass = "hiddencol"
                GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 8).FooterStyle.CssClass = "hiddencol"
            End If
            If cbotype.SelectedValue = 1 Then
                btnGridAdd.Style.Add("display", "none")
            Else
                btnGridAdd.Style.Add("display", "table-cell")
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
