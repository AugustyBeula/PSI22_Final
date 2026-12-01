Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_Complaints
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim strcomplaint As String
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
        usrctrThirdLevel = CType(ParentObj.FindControl("FIFTHLEVEL"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate

        objGridGen.sb_FocusDDL("usrctrl_Complaint", ParentObj, usrctrlSecondLevel)
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        objGridGen.sb_FocusDDL("usrctrl_Complaint", ParentObj, usrctrlSecondLevel)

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
        objGridGen.sb_FocusDDL("usrctrl_Complaint", ParentObj, usrctrlSecondLevel)

    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim GVIdeaGrid As GridView
        GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerrow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim usrcomplaints As Usr_Ctrl_SearchListVer2 = CType(headerrow.FindControl("usrctrl_Complaint"), Usr_Ctrl_SearchListVer2)
        Dim txtComplaintId As HiddenField = CType(headerrow.FindControl("txt_ComplaintIdpopup"), HiddenField)
        txtComplaintId.Value = "0"
        objGridGen.sb_FocusDDL("usrctrl_Complaint", ParentObj, usrctrlSecondLevel)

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
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then


                '  Dim txtAmount As TextBox = CType(headerRow.FindControl("txt_Amount"), TextBox)
                ' txtAmount.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

                'astrData.Add(dbac.fn_concat("PurchaseReceiptID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                'astrSql.Add("SP_00396_S_MTPurReceipt")
                'astrNme.Add("PurReceipt")
                'If (HttpContext.Current.Session("purreceipttflag") <> Nothing) Then
                '    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                '    If Not ds Is Nothing Then
                '        HttpContext.Current.Session("PurRep_OthCharge") = ds.Tables("PurReceipt2")
                '        If ds.Tables("PurReceipt2").Rows.Count > 0 Then
                '            usrctrlSecondLevel.GridViewDataBind("PurRep_OthCharge")
                '        End If
                '    End If
                objGridGen.sb_FocusDDL("usrctrl_Complaint", ParentObj, usrctrlSecondLevel)
            End If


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
            Dim txtcomplaintid As HiddenField = CType(headerRow.FindControl("txt_ComplaintIdpopup"), HiddenField)
            Dim dt As New DataTable
            dt = CType(HttpContext.Current.Session("SessComplaint"), System.Data.DataTable)
            Dim dr() As DataRow

            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(2).Text = txtcomplaintid.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Complaints - Duplication"
                    Exit For
                End If
            Next

            'If Not dt Is Nothing Then
            '    dr = dt.Select("Complaint_idpopup=" & txtcomplaintid.Value)
            '    If (dr.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Complaints - Duplication"
            '    End If
            'End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            objGridGen.sb_FocusDDL("usrctrl_Complaint", ParentObj, usrctrlSecondLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Return "SessComplaint"
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        objGridGen.sb_FocusDDL("usrctrl_Complaint", ParentObj, usrctrlSecondLevel)
    End Sub
    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
