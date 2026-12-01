Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_JobDetail
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As System.Web.UI.Control
    Dim ds As DataSet = New DataSet()
    Dim strparam As String = ""
    Dim intRow As Int16
    Dim lblerrmsg As New Label
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim objGridGen As New GridGen


    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox)

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value


            Dim dd_Complaint As DropDownList = CType(headerRow.FindControl("dd_ComplaintId"), DropDownList)
            Dim dt As New DataTable
            Dim dsdrop As DataSet
            strparam = ""

            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("sp_00981_s_JobCard", dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessJobDetail" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessJobDetail" + "_" + GID)
            End If
            objGridGen.sb_FocusDDL("usrctrlComplaint", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try


    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ddComplaint As DropDownList
            Dim ddComplaint_id As TextBox
            ddComplaint = CType(headerRow.FindControl("dd_ComplaintId"), DropDownList)
            ddComplaint_id = CType(headerRow.FindControl("dd_Complaint_Id"), TextBox)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessJobDetail" + "_" + GID), DataTable)
            Dim dr() As DataRow

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = ddComplaint_id.Text Then
                    Cancel = False
                    lblerrmsg1.Text = "Complaint - Duplication"
                    Exit For
                End If
            Next

            'dr = dt.Select("Complaint_id=" & ddComplaint_id.Text)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg1.Text = "Complaint - Duplication"
            'End If

            objGridGen.sb_FocusDDL("usrctrlComplaint", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub




    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub



    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete



        objGridGen.sb_FocusDDL("usrctrlComplaint", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate

        objGridGen.sb_FocusDDL("usrctrlComplaint", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessJobDetail" + "_" + GID), DataTable)
            If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
                If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True
                Else
                    Cancel = False
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub



    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim dd_Complaint As DropDownList = CType(headerRow.FindControl("dd_ComplaintId"), DropDownList)
        Dim txtJobComplaintID As TextBox = CType(headerRow.FindControl("txt_JobComplaintID"), TextBox)
        Dim dt As New DataTable
        strparam = ""
        txtJobComplaintID.Text = "0"
        ds = dbac.fn_sp_DataSetTblNm("SP_00984_s_Complaint", strparam, "Complaints")
        If Not ds Is Nothing Then
            dbac.sb_SelectInAssign_SI(dd_Complaint, "Name", "ComplaintID", ds.Tables("Complaints"))
            If ds.Tables("Complaints").Rows.Count = 1 Then
                dbac.sb_SelectInList(dd_Complaint, ds.Tables("Complaints").Rows(0)("ComplaintID"))
            End If
        End If
        objGridGen.sb_FocusDDL("usrctrlComplaint", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessJobDetail" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        objGridGen.sb_FocusDDL("usrctrlComplaint", ParentObj, usrctrlSecondLevel)
    End Sub

    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        'Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        'Dim dd_Complaint As DropDownList = CType(headerRow.FindControl("dd_ComplaintId"), DropDownList)
        'Dim txtJobComplaintID As TextBox = CType(headerRow.FindControl("txt_JobComplaintID"), TextBox)
        'strparam = ""
        'txtJobComplaintID.Text = "0"
        'ds = dbac.fn_sp_DataSetTblNm("SP_00984_s_Complaint", strparam, "Complaints")
        'If Not ds Is Nothing Then
        '    dbac.sb_SelectInAssign_SI(dd_Complaint, "Name", "ComplaintID", ds.Tables("Complaints"))
        '    If ds.Tables("Complaints").Rows.Count = 1 Then
        '        dbac.sb_SelectInList(dd_Complaint, ds.Tables("Complaints").Rows(0)("ComplaintID"))
        '    End If
        'End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessMRN" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dd_Complaint As Usr_Ctrl_SearchListVer2
            dd_Complaint = CType(headerRow.FindControl("dd_ComplaintId"), Usr_Ctrl_SearchListVer2)
            'dd_Machine.Items.Clear()
            Dim strparam As String = ""
            ds = dbac.fn_sp_DataSetTblNm("SP_00984_s_Complaint", strparam, "Complaints")
            'If Not ds Is Nothing Then
            '    dbac.sb_SelectInAssign_SI(dd_Complaint, "Name", "ComplaintID", ds.Tables("Complaints"))
            '    If ds.Tables("Complaints").Rows.Count > 0 Then
            '        dbac.sb_SelectIn_AddList(dd_Complaint, dtDCret.Rows(intRow)("Complaint"), dtDCret.Rows(intRow)("Complaint_id"))
            '    End If
            'End If
            Try
                Cancel = True
            Catch ex As Exception
                lblerrmsg.Text = ex.Message
            End Try

            ' objGridGen.sb_FocusTxt("txt_QtyIssued", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_disabledGrid(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal GVbtnAdd As Button, ByVal GVbtnClear As Button)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        GVIdeaGrid.Enabled = False
        GVbtnAdd.Enabled = False
        GVbtnClear.Enabled = False
    End Sub


    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
