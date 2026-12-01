Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_ProductDesignStage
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
    Dim hiddenID As String
    Private Parent As Control

    'Sub New()
    '    ' TODO: Complete member initialization 
    'End Sub

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable

            ' ''If Not HttpContext.Current.Session("SeessTemp") Is Nothing Then
            ' ''    Dim dtTemp As New DataTable
            ' ''    dtTemp = CType(HttpContext.Current.Session("SeessTemp"), DataTable)
            ' ''    HttpContext.Current.Session("SessProdDesStage") = dtTemp
            ' ''End If
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            hiddenID = hidGID.Value
            '       GetGuidvalue()
            dt = CType(HttpContext.Current.Session("SessProdDesStage" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dd_ProductionType As DropDownList = CType(headerRow.FindControl("dd_ProductionType"), DropDownList)
            Dim dd_ProductionType_ID As HiddenField = CType(headerRow.FindControl("dd_ProductionTypeId"), HiddenField)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
            Dim usrStage As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Stage"), Usr_Ctrl_SearchListVer2)
            Dim usrProductionPoint As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_ProductionPoint"), Usr_Ctrl_SearchListVer2)
            Dim usrAMDVC As UserControl
            If (HttpContext.Current.Session("ProductDesignflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_02212_S_ProductDesign", dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(3)
                HttpContext.Current.Session("SessProdDesStage" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessProdDesStage" + "_" + GID)

                If CType(ds.Tables(0).Rows(0)("Approved"), Boolean) = True Then
                    btnGridAdd.Style.Add("display", "none")
                    btnGridClear.Style.Add("display", "none")
                    usrStage.UsrCtrlEnabled = False
                    usrProductionPoint.UsrCtrlEnabled = False
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "hiddencol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "hiddencol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "hiddencol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"

                Else
                    btnGridAdd.Style.Add("display", "table-cell")
                    btnGridClear.Style.Add("display", "table-cell")
                    usrStage.UsrCtrlEnabled = True
                    usrProductionPoint.UsrCtrlEnabled = True
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
                    GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"

                End If

                'For i = 0 To dt.Rows.Count - 1
                '    If dt.Rows(i)("AllowDeletion") = 1 Then
                '        bolAllowDelete = False
                '        Exit For
                '    Else
                '        bolAllowDelete = True
                '    End If
                'Next

                'usrAMDVC = ParentObj.FindControl("AMDVC")
                'If Not bolAllowDelete Then
                '    Dim btnDelete As HtmlInputButton
                '    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                '    btnDelete.Disabled = True
                'End If


                'If Not bolAllowUpdate Then
                '    Dim btnUpdate As HtmlInputButton
                '    btnUpdate = CType(usrAMDVC.FindControl("btnMod"), HtmlInputButton)
                '    btnUpdate.Disabled = True
                'End If

                'If Not bolAllowDelete Then
                '    Dim btnDelete As HtmlInputButton
                '    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                '    btnDelete.Disabled = True
                'End If

            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If
            loadDropdown()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
        Dim usrStage As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Stage"), Usr_Ctrl_SearchListVer2)
        Dim usrProductionPoint As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_ProductionPoint"), Usr_Ctrl_SearchListVer2)
        loadDropdown()
        btnGridAdd.Style.Add("display", "table-cell")
        btnGridClear.Style.Add("display", "table-cell")
        usrStage.UsrCtrlEnabled = True
        usrProductionPoint.UsrCtrlEnabled = True
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"
        objGridGen.sb_FocusDDL("txt_Stage", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        objGridGen.sb_FocusDDL("txt_Stage", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        objGridGen.sb_FocusDDL("txt_Stage", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dt As DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dd_ProductionType As DropDownList = CType(headerRow.FindControl("dd_ProductionType"), DropDownList)
            Dim dd_ProductionType_ID As HiddenField = CType(headerRow.FindControl("dd_ProductionTypeId"), HiddenField)

            Dim txt_StageId As HiddenField
            txt_StageId = CType(headerRow.FindControl("txt_StageId"), HiddenField)

            dt = CType(HttpContext.Current.Session("SessProdDesStage" + "_" + GID), DataTable)
            Dim drStage() As DataRow

            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txt_StageId.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Stage - Duplication"
                    Exit For
                End If
            Next

            'If dt.Rows.Count > 0 Then
            '    drStage = dt.Select("Stage_Id=" & txt_StageId.Value)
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
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As DataTable
            Dim dtItemDet As DataTable
            dt = CType(HttpContext.Current.Session("SessProdDesStage" + "_" + GID), DataTable)

            

            Dim txt_StageId As HiddenField
            txt_StageId = CType(headerRow.FindControl("txt_StageId"), HiddenField)

            dtItemDet = CType(HttpContext.Current.Session("SessAMF" + "_" + GID), DataTable)
            Dim drStage() As DataRow
            Dim drItem() As DataRow
            Dim i As Integer
            Dim j As Integer
            If dtItemDet.Rows.Count > 0 Then
                If txt_StageId.Value <> "" And txt_StageId.Value <> "0" Then
                    drStage = dtItemDet.Select("ItemStage_Id=" & txt_StageId.Value & "AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                    If (drStage.Length >= 1) Then
                        Cancel = False
                        lblerrmsg.Text = "Stage - Refered"
                    End If
                Else
                    drStage = dtItemDet.Select("ItemStage_Id=" & dt.Rows(intRow)("Stage_Id") & "AND ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                    If drStage.Length > 0 Then
                        Cancel = False
                        lblerrmsg.Text = "Stage - Refered"
                        Exit Sub
                    End If

                End If
            End If
           
                If dt.Rows(intRow)("AllowDeletion") = 1 Then
                    Cancel = False
                    lblerrmsg.Text = "This Stage Refered in Raw Material Detailsssssss"
                End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SessProdDesStage" + "_" + GID), DataTable)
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
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim dd_ProductionType As DropDownList
        Dim dd_ProductionType_ID As HiddenField

        Dim txt_StageId As HiddenField
        Dim txt_ProductionPointId As HiddenField
        Dim txt_DesignStageID As HiddenField
        Dim txt_Expenses As TextBox
        Dim txt_Consumable_Cost As TextBox


        Dim dbac As New DBAccess.DBAccess

        dd_ProductionType = CType(headerRow.FindControl("dd_ProductionType"), DropDownList)
        dd_ProductionType_ID = CType(headerRow.FindControl("dd_ProductionTypeId"), HiddenField)


        Dim txt_Stage As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Stage"), Usr_Ctrl_SearchListVer2)
        txt_StageId = CType(headerRow.FindControl("txt_StageId"), HiddenField)
        Dim txt_ProductionPoint As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_ProductionPoint"), Usr_Ctrl_SearchListVer2)
        txt_ProductionPointId = CType(headerRow.FindControl("txt_ProductionPointId"), HiddenField)
        txt_DesignStageID = CType(headerRow.FindControl("txt_DesignStageID"), HiddenField)
        txt_Expenses = CType(headerRow.FindControl("txt_Expenses"), TextBox)
        txt_Consumable_Cost = CType(headerRow.FindControl("txt_Consumable Cost"), TextBox)

        dd_ProductionType.CssClass = "txtbox"
        dd_ProductionType.Enabled = True
        txt_Stage.UsrCtrlText = ""
        txt_Stage.UsrCtrlValue = ""
        txt_Stage.UsrCtrl_AcceptChanges()
        txt_StageId.Value = "0"


        txt_ProductionPoint.UsrCtrlText = ""
        txt_ProductionPoint.UsrCtrlValue = ""
        txt_ProductionPoint.UsrCtrl_AcceptChanges()
        txt_ProductionPointId.Value = "0"
        txt_DesignStageID.Value = "0"
        txt_Expenses.Text = ""
        txt_Consumable_Cost.Text = ""
        loadDropdown()
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessProdDesStage" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        loadDropdown()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
      
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dt As DataTable
        Dim dd_ProductionType As DropDownList = CType(headerRow.FindControl("dd_ProductionType"), DropDownList)
        Dim dd_ProductionType_ID As HiddenField = CType(headerRow.FindControl("dd_ProductionTypeId"), HiddenField)
        Dim lstACT As New ListItem
        dt = CType(HttpContext.Current.Session("SessProdDesStage" + "_" + GID), DataTable)
        dd_ProductionType.Items.Clear()
        lstACT = New ListItem("InHouse", 1)
        dd_ProductionType.Items.Add(lstACT)
        lstACT = New ListItem("Contractor", 2)
        dd_ProductionType.Items.Add(lstACT)
        dd_ProductionType_ID.Value = 1
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub



    '' Constructor to accept Parent Control
    'Public Sub New(ByVal parent As Control)
    '    Me.Parent = parent
    'End Sub

    'Public Function GetGuidvalue() As String
    '    'If parent IsNot Nothing Then

    '    Dim hidGID As HiddenField = TryCast(Parent.FindControl("hidGID"), HiddenField)
    '    'If hidGID IsNot Nothing Then
    '    Return hidGID.Value
    '    'End If
    '    'End If
    '    Return String.Empty
    'End Function

    'Public Function Guidvalue()
    '    'Dim hidGID As HiddenField = TryCast(Me.ParentObj.FindControl("hidGID"), HiddenField)
    '    '' = HttpContext.Current.Request.QueryString("guid")
    '    '' Return guid
    '    '   Dim hidGID As HiddenField=
    'End Function

End Class
