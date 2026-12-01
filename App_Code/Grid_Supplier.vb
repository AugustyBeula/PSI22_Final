Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_Supplier
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim ds As New DataSet
    Dim dt As New DataTable
    Dim strparam As String

    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByRef lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate

        objGridGen.sb_FocusTxt("txt_ContactName", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd


        objGridGen.sb_FocusTxt("txt_ContactName", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete

        objGridGen.sb_FocusTxt("txt_ContactName", ParentObj, usrctrlSecondLevel)

    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        objGridGen.sb_FocusTxt("txt_ContactName", ParentObj, usrctrlSecondLevel)
        Cancel = False
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim ddTitleSelectn As DropDownList = CType(headerRow.FindControl("dd_Title"), DropDownList)
        Dim ddTitleSelectn_ID As HiddenField = CType(headerRow.FindControl("dd_Title_ID"), HiddenField)
        Dim txtContactName As TextBox = CType(headerRow.FindControl("txt_ContactName"), TextBox)
        Dim txtPhone As TextBox = CType(headerRow.FindControl("txt_Phone"), TextBox)
        Dim txteMail As TextBox = CType(headerRow.FindControl("txt_eMail"), TextBox)
        Dim txtDesignation As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Designation"), Usr_Ctrl_SearchListVer2)
        Dim txtDesignation_HID As HiddenField = CType(headerRow.FindControl("txt_Designation_HID"), HiddenField)
      

        lblerrmsg.Text = ""
        ddTitleSelectn.Items.Clear()
        ddTitleSelectn.Enabled = True
     
        txtContactName.Text = ""
        txtPhone.Text = ""
        txteMail.Text = ""
        txtDesignation.UsrCtrlText = ""
        txtDesignation.UsrCtrlValue = ""
        txtDesignation.UsrCtrl_AcceptChanges()
        loadDropdown()

    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim ds As DataSet
            Dim astrData As New ArrayList
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hid_id"), HtmlInputHidden)
            Dim dbac As New DBAccess.DBAccess
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(HttpContext.Current.Session("Sesssupplier" + "_" + GID), DataTable)
            '   GVbtnAdd.Attributes.Add("onclick", "return fnGridValidate();")
            If (hidid.Value <> "0" And hidid.Value <> Nothing) Then
                If (HttpContext.Current.Session("Supplierflag") <> Nothing) Then
                    strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidid.Value, 0)
                    ds = dbac.fn_sp_DataSet("SP_00323_s_Suppliers", strparam)
                    HttpContext.Current.Session("Sesssupplier" + "_" + GID) = ds.Tables(1)
                    If ds.Tables(1).Rows.Count > 0 Then
                        usrctrlSecondLevel.GridViewDataBind("Sesssupplier" + "_" + GID)
                    End If
                    '  objGridGen.sb_FocusTxt("txt_ContactName", ParentObj, usrctrlSecondLevel)
                End If
            End If
            loadDropdown()

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Cancel = True
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow


            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim txtSupplierName As TextBox = CType(headerRow.FindControl("txt_ContactName"), TextBox)
            Dim dt As DataTable = CType(HttpContext.Current.Session("Sesssupplier" + "_" + GID), DataTable)
            Dim dr() As DataRow
            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(1).Text = txtSupplierName.Text Then
                    Cancel = False
                    lblerrmsg.Text = "Contact Name - Duplication"
                    Exit For
                End If
            Next


            'dr = dt.Select("ContactName= '" & txtSupplierName.Text & "'")
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Contact Name - Duplication"
            'End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            objGridGen.sb_FocusTxt("txt_ContactName", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "Sesssupplier" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            loadDropdown()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        Try
   
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ddTitleSelectn As DropDownList = CType(headerRow.FindControl("dd_Title"), DropDownList)
            Dim ddTitleSelectn_ID As HiddenField = CType(headerRow.FindControl("dd_Title_ID"), HiddenField)
            Dim ds As DataSet
            ds = dbac.fn_sp_DataSet("SP_00323_S_Title", "")
            If Not ds Is Nothing Then
                If ds.Tables(0).Rows.Count > 0 Then
                    dbac.sb_SelectInAssign_SI(ddTitleSelectn, "Title", "Title_ID", ds.Tables(0))
                End If
            End If

            'Dim uptpnl As UpdatePanel = CType(usrctrThirdLevel.FindControl("UpdatePanelSecond"), UpdatePanel)
            'uptpnl.Update()
        Catch ex As Exception
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
      

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
