Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_MachineDelivery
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

    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal hid_customerid As Integer, ByVal cbo_DelvType As String)
        Try
            ''Dim txtJobNoid As HiddenField
            ''Dim txtJobNo As TextBox
            ''Dim txtMachine As TextBox
            ''Dim txtSerialNo As TextBox
            ''Dim txtMachineid As HiddenField
            ''Dim txtMDDetailID As HiddenField
            ''Dim txtMRNId As HiddenField
            ''Dim txtMRNNo As TextBox
            ''Dim txtMRNDate As TextBox
            ''Dim txtInvNo As TextBox
            ''Dim txt_InvId As HiddenField


            ''Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            ''Dim dbac As New DBAccess.DBAccess

            ''txtJobNo = CType(headerRow.FindControl("txt_JobNo"), TextBox)
            ''txtJobNoid = CType(headerRow.FindControl("txt_JobNoid"), HiddenField)
            ''txtMachine = CType(headerRow.FindControl("txt_Machine"), TextBox)

            ''txtMachineid = CType(headerRow.FindControl("txt_Machineid"), HiddenField)
            ''txtSerialNo = CType(headerRow.FindControl("txt_SerialNo"), TextBox)
            ''txtMDDetailID = CType(headerRow.FindControl("txt_MDDetailID"), HiddenField)
            ''txtMRNId = CType(headerRow.FindControl("txt_MRNId"), HiddenField)
            ''txtMRNNo = CType(headerRow.FindControl("txt_MRNNo"), TextBox)
            ''txtMRNDate = CType(headerRow.FindControl("txt_MRNDate"), TextBox)
            ''txtInvNo = CType(headerRow.FindControl("txt_InvNo"), TextBox)
            ''txt_InvId = CType(headerRow.FindControl("txt_InvId"), HiddenField)
            ''Dim ds As DataSet = New DataSet()


            ''Dim strparam As String = ""

            ''strparam = dbac.fn_concat("Customerid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_customerid, 1)
            ''strparam &= dbac.fn_concat("jobBranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("branchid"), 1)
            ''strparam &= dbac.fn_concat("jobyear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            ''strparam &= dbac.fn_concat("Jobno", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtJobNo.Text, 0)

            ''If cbo_DelvType = 1 Then
            ''    ds = dbac.fn_sp_DataSetTblNm("SP_01001_s_JobNo", strparam, "Job")
            ''Else
            ''    ds = dbac.fn_sp_DataSetTblNm("SP_01001_s_JobNoReturn", strparam, "Job")
            ''End If

            ''If Not ds Is Nothing Then
            ''    If (ds.Tables("Job").Rows.Count > 0) Then
            ''        txtJobNoid.Value = ds.Tables("Job").Rows(0)("Jobid")
            ''    End If
            ''End If


            ''strparam = ""
            ''strparam = dbac.fn_concat("Jobid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtJobNoid.Value, 0)
            ''ds = dbac.fn_sp_DataSetTblNm("SP_01002_s_JobDetails", strparam, "JobNo")

            ''If Not ds Is Nothing Then
            ''    If (ds.Tables("JobNo").Rows.Count > 0) Then
            ''        txtJobNoid.Value = ds.Tables("JobNo").Rows(0)("Jobid")
            ''        txtMachine.Text = ds.Tables("JobNo").Rows(0)("MachineName")
            ''        txtMachineid.Value = ds.Tables("JobNo").Rows(0)("MachineId")
            ''        txtSerialNo.Text = ds.Tables("JobNo").Rows(0)("SerialNo")
            ''        txtMRNNo.Text = ds.Tables("JobNo").Rows(0)("MachineReceiptNo")
            ''        txtMRNId.Value = ds.Tables("JobNo").Rows(0)("MachineReceiptId")
            ''        txtMRNDate.Text = ds.Tables("JobNo").Rows(0)("MRNDate")
            ''        'txtInvNo.Text = ds.Tables("JobNo").Rows(0)("InvNo")
            ''        'txtMRNId.Value = ds.Tables("JobNo").Rows(0)("Invid")

            ''        If Not IsDBNull(ds.Tables("JobNo").Rows(0)("InvNo")) Then
            ''            txtInvNo.Text = ds.Tables("JobNo").Rows(0)("InvNo")
            ''        Else
            ''            txtInvNo.Text = ""
            ''        End If
            ''        'If Not IsDBNull(ds.Tables("JobNo").Rows(0)("Invid")) > 0 Is Nothing Then
            ''        '    txtMRNId.Value = ds.Tables("JobNo").Rows(0)("Invid")
            ''        'Else
            ''        txtMRNId.Value = 0
            ''        'End If


            ''    End If
            ''End If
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
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hid_spiss As HtmlInputHidden = CType(headerRow.FindControl("hidspiss"), HtmlInputHidden)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("MachDelflag") <> Nothing) Then
                Dim ds As DataSet
                strparam = dbac.fn_concat("MachineDeliveryID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 1)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                ds = dbac.fn_sp_DataSet("SP_01005_S_MachineDelivery", strparam)
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessMacDel" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessMacDel" + "_" + GID)
                objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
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
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim txtjobnoid As HiddenField = CType(headerRow.FindControl("txt_JobNoid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessMacDel" + "_" + GID), DataTable)
            Dim dritem() As DataRow

            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtjobnoid.Value Then
                    Cancel = False
                    lblerrmsg1.Text = "Job No - Duplication"
                    Exit For
                End If
            Next


            'If dt.Rows.Count > 0 Then
            '    dritem = dt.Select("JobNoid=" & txtjobnoid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg1.Text = "Job No - Duplication"
            '    End If
            'End If
            objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub



    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete



        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate

        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessMacDel" + "_" + GID), DataTable)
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
        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessMacDel" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

        objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)
    End Sub

    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            '    Cancel = True

            '    '    Dim GVIdeaGrid As GridView
            '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            '    GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)


            '    Dim hidRightsRate As HiddenField
            '    Dim txt_Rate As TextBox
            '    Dim amdvc As Object
            '    amdvc = ParentObj.Parent.FindControl("AMDVC")
            '    hidRightsRate = amdvc.FindControl("hid_Rate")
            '    txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            '    If (hidRightsRate.Value.ToLower = "y") Then
            '    Else
            '        txt_Rate.Attributes.Remove("disabled")
            '        txt_Rate.Attributes.Add("disabled", True)
            '    End If
            objGridGen.sb_FocusDDL("txt_JobNo", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub







    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
