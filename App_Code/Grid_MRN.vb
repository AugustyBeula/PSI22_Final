Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_MRN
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
        Try
            Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            Dim ddMachine As Usr_Ctrl_SearchListVer2
            Dim ddMachine_id As HiddenField
            Dim txt_Serialno As TextBox
            Dim txt_Jobno As TextBox
            Dim txt_JobID As HiddenField
            Dim txt_Complaint As TextBox
            Dim txt_Complaint_id As TextBox
            Dim txt_Spares_Estimate As TextBox
            Dim txt_Service_Estimate As TextBox
            Dim txt_Total_Amt As TextBox
            Dim txt_Remarks As TextBox
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim AMDVC As UserControl
            AMDVC = ParentObj.Parent.FindControl("AMDVC")
            ddMachine = CType(headerRow.FindControl("dd_MachineId"), Usr_Ctrl_SearchListVer2)
            ddMachine_id = CType(headerRow.FindControl("dd_MachineId_Id"), HiddenField)
            txt_Serialno = CType(headerRow.FindControl("txt_Serialno"), TextBox)
            txt_Jobno = CType(headerRow.FindControl("txt_Jobno"), TextBox)
            txt_JobID = CType(headerRow.FindControl("txt_JobID"), HiddenField)
            txt_Complaint = CType(headerRow.FindControl("txt_ComplaintId"), TextBox)
            txt_Complaint_id = CType(headerRow.FindControl("txt_ComplaintId_Id"), TextBox)
            txt_Spares_Estimate = CType(headerRow.FindControl("txt_Spares_Estimate"), TextBox)
            txt_Service_Estimate = CType(headerRow.FindControl("txt_Service_Estimate"), TextBox)
            txt_Total_Amt = CType(headerRow.FindControl("txt_TotalAmt"), TextBox)
            txt_Remarks = CType(headerRow.FindControl("txt_Remarks"), TextBox)
            If (txtChangeIndex.Text = "1") Then
                ddMachine_id.Value = ddMachine.UsrCtrlValue
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim inti As Integer
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim dd_Machine As DropDownList = CType(headerRow.FindControl("dd_MachineId"), DropDownList)
            Dim dt As New DataTable
            strparam = ""

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            'ds = dbac.fn_sp_DataSetTblNm("SP_00912_s_Machine", strparam, "Machine")
            'If Not ds Is Nothing Then
            '    dbac.sb_SelectInAssign_SI(dd_Machine, "Name", "MachineID", ds.Tables("Machine"))
            '    If ds.Tables("Machine").Rows.Count = 1 Then
            '        dbac.sb_SelectInList(dd_Machine, ds.Tables("Machine").Rows(0)("MachineID"))
            '    End If
            'End If
            Dim strmachine As Array
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_00916_S_MRN", dbac.fn_concat("MachineReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)

                'Complaint Session Set more than one Complaints ... Option
                ' ''Dim s As Integer
                ' ''Dim usrComplaint As Usr_Ctrl_SearchListVer2
                ' ''usrComplaint = CType(headerRow.FindControl("txt_ComplaintId"), Usr_Ctrl_SearchListVer2)

                ' ''For inti = 0 To dt.Rows.Count - 1
                ' ''    If Not dt.Rows(inti)("Complaint") Is Nothing Then
                ' ''        strmachine = Split(dt.Rows(inti)("Complaint"), ",")
                ' ''        '  usrComplaint.UsrCtrlText = strmachine(0)
                ' ''        If strmachine.Length > 1 Then
                ' ''            If Not strmachine(1) Is Nothing Then
                ' ''                If strmachine(1) <> "" Then
                ' ''                    dt.Rows(inti)("Complaint") = strmachine(0) & "..."
                ' ''                End If
                ' ''            End If
                ' ''        Else
                ' ''            dt.Rows(inti)("Complaint") = strmachine(0)
                ' ''        End If
                ' ''        dt.AcceptChanges()
                ' ''    End If
                ' ''Next
                ' ''dt.AcceptChanges()
                'Complaint Session Set more than one Complaints ... Option

                HttpContext.Current.Session("SessMRN" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessMRN" + "_" + GID)
                '  objGridGen.sbSelectMaxUomScale("SessMRN", usrctrThirdLevel)
                objGridGen.sb_FocusDDL("usrlistMachineId", ParentObj, usrctrlSecondLevel)

            End If

            Dim i As Integer, bolAllowDelete As Boolean

            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i)("AllowDeletion") = 1 Then
                    bolAllowDelete = False
                    Exit For
                Else
                    bolAllowDelete = True
                End If
            Next

            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If Not bolAllowDelete Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If



        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Sub BeforeRowAdd(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ddMachine As Usr_Ctrl_SearchListVer2
            Dim ddmachineid
            Dim ddMachine_id As HiddenField
            Dim txt_Serialno As TextBox
            ddMachine = CType(headerRow.FindControl("usrlistMachineId"), Usr_Ctrl_SearchListVer2)
            ddmachineid = CType(headerRow.FindControl("usrlistMachineId_id"), Usr_Ctrl_SearchListVer2)
            ddMachine_id = CType(headerRow.FindControl("dd_MachineId_Id"), HiddenField)
            txt_Serialno = CType(headerRow.FindControl("txt_Serialno"), TextBox)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessMRN" + "_" + GID), DataTable)
            Dim dr() As DataRow

            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = ddMachine_id.Value And GVIdeaGrid.Rows(intIndex).Cells(3).Text = txt_Serialno.Text Then
                    Cancel = False
                    lblerrmsg1.Text = "Machine - Duplication"
                    Exit For
                End If
            Next

            'dr = dt.Select("Machine_id=" & ddMachine_id.Value & " AND Serialno=" & txt_Serialno.Text)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg1.Text = "Machine - Duplication"
            'End If
            objGridGen.sb_FocusDDL("usrlistMachineId", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub



    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete



        objGridGen.sb_FocusDDL("usrlistMachineId", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate

        objGridGen.sb_FocusDDL("usrlistMachineId", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessMRN" + "_" + GID), DataTable)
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
        objGridGen.sb_FocusDDL("usrlistMachineId", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessMRN" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

        objGridGen.sb_FocusDDL("usrlistMachineId", ParentObj, usrctrlSecondLevel)
    End Sub

    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim strmachine
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            ''Cancel = True
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessMRN" + "_" + GID), DataTable)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim dd_Machine As Usr_Ctrl_SearchListVer2
            'dd_Machine = CType(headerRow.FindControl("txt_ComplaintId"), Usr_Ctrl_SearchListVer2)

            'If Not dt.Rows(0)("Complaint") Is Nothing Then
            '    strmachine = Split(dt.Rows(0)("Complaint"), ",")
            '    dd_Machine.UsrCtrlText = strmachine(0)
            '    dt.AcceptChanges()
            'End If


            ''Dim strparam As String = ""
            ''ds = dbac.fn_sp_DataSetTblNm("SP_00912_s_Machine", strparam, "Machine")
            ''If Not ds Is Nothing Then
            ''    dbac.sb_SelectInAssign_SI(dd_Machine, "Name", "MachineID", ds.Tables("Machine"))
            ''    'If ds.Tables("Machine").Rows.Count > 0 Then
            ''    '    dbac.sb_SelectIn_AddList(dd_Machine, dtDCret.Rows(intRow)("Machine"), dtDCret.Rows(intRow)("Machine_id"))
            ''    'End If
            ''End If
            ''  Dim dt As DataTable = CType(HttpContext.Current.Session("SessMRN"), DataTable)
            'shan ''If dt.Rows(intRow)("AllowSelection") = 0 Then
            ' ''    Cancel = True
            ' ''Else
            ' ''    Cancel = False
            ' ''End If
            objGridGen.sb_FocusTxt("txt_Spares_Estimate", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    'dont know
    'Sub sb_ControlClear(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
    '    Dim txt_Serialno As TextBox
    '    Dim txt_Jobno As TextBox
    '    Dim txt_JobID As HiddenField
    '    Dim txt_Complaint As TextBox
    '    Dim txt_Complaint_id As TextBox
    '    Dim txt_Spares_Estimate As TextBox
    '    Dim txt_Service_Estimate As TextBox
    '    Dim txt_Total_Amt As TextBox
    '    Dim txt_Remarks As TextBox
    '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
    '    Dim AMDVC As UserControl
    '    AMDVC = ParentObj.Parent.FindControl("AMDVC")
    '    txt_Serialno = CType(headerRow.FindControl("txt_Serialno"), TextBox)
    '    txt_Jobno = CType(headerRow.FindControl("txt_Jobno"), TextBox)
    '    txt_JobID = CType(headerRow.FindControl("txt_JobID"), HiddenField)
    '    txt_Complaint = CType(headerRow.FindControl("txt_ComplaintId"), TextBox)
    '    txt_Complaint_id = CType(headerRow.FindControl("txt_ComplaintId_Id"), TextBox)
    '    txt_Spares_Estimate = CType(headerRow.FindControl("txt_Spares_Estimate"), TextBox)
    '    txt_Service_Estimate = CType(headerRow.FindControl("txt_Service_Estimate"), TextBox)
    '    txt_Total_Amt = CType(headerRow.FindControl("txt_TotalAmt"), TextBox)
    '    txt_Remarks = CType(headerRow.FindControl("txt_Remarks"), TextBox)
    '    txt_Serialno.Text = ""
    '    txt_JobID.Value = "0"
    '    txt_Jobno.Text = "0"
    '    txt_Complaint.Text = ""
    '    txt_Complaint_id.Text = ""
    '    txt_Service_Estimate.Text = "0"
    '    txt_Spares_Estimate.Text = "0"
    '    txt_Total_Amt.Text = "0"
    '    txt_Remarks.Text = ""
    '    Dim dd_Machine As DropDownList = CType(headerRow.FindControl("dd_MachineId"), DropDownList)
    '    'Dim dt As New DataTable
    '    strparam = ""
    '    ds = dbac.fn_sp_DataSetTblNm("SP_00912_s_Machine", strparam, "Machine")
    '    If Not ds Is Nothing Then
    '        dbac.sb_SelectInAssign_SI(dd_Machine, "Name", "MachineID", ds.Tables("Machine"))
    '        If ds.Tables("Machine").Rows.Count = 1 Then
    '            dbac.sb_SelectInList(dd_Machine, ds.Tables("Machine").Rows(0)("MachineID"))
    '        End If
    '    End If
    'End Sub
    'dont know

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
