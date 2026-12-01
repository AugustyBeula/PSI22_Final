Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_SpareIssues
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
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label)
        Try
            '    Dim txt_Itemid As HiddenField
            '    Dim txtItem As TextBox
            '    Dim txt_Rate As TextBox
            '    Dim txt_uom As TextBox
            '    Dim txt_uomid As HiddenField
            '    Dim txt_Amount As TextBox
            '    Dim txt_QtyIssued As TextBox
            '    Dim txtPartnumber As TextBox
            '    Dim txtUOMScale As HiddenField
            '    Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            '    Dim dbac As New DBAccess.DBAccess

            '    txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            '    txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            '    txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            '    txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            '    txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            '    txt_QtyIssued = CType(headerRow.FindControl("txt_QtyIssued"), TextBox)
            '    txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            '    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            '    txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            '    Dim ds As DataSet = New DataSet()


            '    Dim strparam As String = ""

            '    strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0)
            '    ds = dbac.fn_sp_DataSetTblNm("sp_00894_S_ItemsDet", strparam, "SIss")

            '    If Not ds Is Nothing Then
            '        If (ds.Tables("SIss").Rows.Count > 0) Then
            '            txtItem.Text = ds.Tables("SIss").Rows(0)("itemname")
            '            txt_Itemid.Value = ds.Tables("SIss").Rows(0)("itemid")
            '            txt_QtyIssued.Text = "0"
            '            txt_uom.Text = ds.Tables("SIss").Rows(0)("UOMName")
            '            txt_uomid.Value = ds.Tables("SIss").Rows(0)("UOMId")
            '            txtUOMScale.Value = ds.Tables("SIss").Rows(0)("uomscale")
            '        End If
            '    End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub


    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hid_spiss As HtmlInputHidden = CType(headerRow.FindControl("hidspiss"), HtmlInputHidden)
            Dim dt As New DataTable
            Dim hidjobid As HiddenField = CType(Me.ParentObj.FindControl("hidjobid"), HiddenField)

            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("SpareIssueflag") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_00896_s_SpareissuesDet", dbac.fn_concat("SparesIssueId ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0))
                If Not ds Is Nothing Then
                    If ds.Tables.Count > 0 Then
                        dt = ds.Tables(1)
                        HttpContext.Current.Session("SessSpareIss" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessSpareIss" + "_" + GID)
                        objGridGen.sbSelectMaxUomScale("SessSpareIss" + "_" + GID, usrctrThirdLevel)
                        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                    End If
                End If

            End If

            Dim i As Integer, bolAllowDelete, bolAllowupdate As Boolean

            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i)("AllowDeletion") = 1 Then
                    bolAllowDelete = False
                    bolAllowupdate = False
                    Exit For
                Else
                    bolAllowDelete = True
                    bolAllowupdate = True
                End If
            Next
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            If Not bolAllowDelete Then
                Dim btnDelete As HtmlInputButton
                btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                btnDelete.Disabled = True
            End If

            If Not bolAllowupdate Then
                Dim btnUpdate As HtmlInputButton
                btnUpdate = CType(amdvc.findcontrol("btnMod"), HtmlInputButton)
                btnUpdate.Disabled = True
            End If

            'Deletion Condition


            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("SpareIssueflag") <> Nothing) Then
                Dim strparam1 As String
                Dim arsql As New ArrayList
                Dim ardata As New ArrayList
                For i = 0 To dt.Rows.Count - 1
                    strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                    strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                    strparam1 &= dbac.fn_concat("CurrentSparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0)
                    ardata.Add(strparam1)
                    arsql.Add("SP_00892_s_ChkQty")
                Next
                ds = dbac.fn_sp_DataSet(arsql, ardata)
                For i = 0 To dt.Rows.Count - 1
                    If (Not ds Is Nothing) Then
                        If (CInt(ds.Tables(i).Rows(0)("RetQty")) > 0) Then
                            bolAllowDelete = False
                        End If
                    End If
                Next
                If Not bolAllowDelete Then
                    Dim btnDelete As HtmlInputButton
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSpareIss" + "_" + GID), DataTable)
            Dim dritem() As DataRow
            'Umai 30-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtitemid.Value Then
                    Cancel = False
                    lblerrmsg1.Text = "Item - Duplication"
                    Exit For
                End If
            Next

            'If dt.Rows.Count > 0 Then
            '    dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg1.Text = "Item - Duplication"
            '    End If
            'End If
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub




    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub



    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSpareIss" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSpareIss" + "_" + GID, usrctrThirdLevel)

        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSpareIss" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim i As Integer
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessSpareIss" + "_" + GID), DataTable)
            If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
                If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True
                Else
                    Cancel = False
                End If
            End If
            Dim hidjobid As HiddenField = CType(Me.ParentObj.FindControl("hidjobid"), HiddenField)
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            'Deletion Condition
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("SpareIssueflag") <> Nothing) Then
                Dim strparam1 As String
                Dim arsql As New ArrayList
                Dim ardata As New ArrayList
                Dim arTBNm As New ArrayList
                'For i = 0 To dtDC.Rows.Count - 1
                '    strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                '    strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(i)("ItemId"), 1)
                '    strparam1 &= dbac.fn_concat("CurrentSparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0)
                '    ardata.Add(strparam1)
                '    arsql.Add("SP_00892_s_ChkQty") 'SP_10263_S_SpareIssuRetQty
                'Next
                'ds = dbac.fn_sp_DataSet(arsql, ardata)
                'For i = 0 To dtDC.Rows.Count - 1
                strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("ItemId"), 1)
                strparam1 &= dbac.fn_concat("SparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
                ardata.Add(strparam1)
                arsql.Add("SP_10264_S_SpareIssuQty")
                arTBNm.Add("Delflag")
                'Next

                ds = dbac.fn_sp_DataSetTblNm(arsql, ardata, arTBNm)
                If (Not ds Is Nothing) Then
                    Cancel = False
                    Dim inti As Int16
                    'For inti = 0 To dtDC.Rows.Count - 1
                    If CDbl(dtDC.Rows(intRow)("Qty")) > CDbl(ds.Tables("Delflag").Rows(0)("IssuQty")) - CDbl(ds.Tables("Delflag1").Rows(0)("RetQty")) Then
                        Cancel = False
                    Else
                        Cancel = True
                    End If
                    'Next
                End If
            End If

            'Deletion Condition


            'Dim dvaq() As DataRow
            'dvaq = dbac.fn_UpdateDetail_Dt_DX(dt)
            'For intIndex = 0 To dvaq.Length - 1
            '    strData = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strJobID, 1)
            '    strData &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dvaq(intIndex)("ItemId"), 1)
            '    strData &= dbac.fn_concat("SparesReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strSparesReturnID, 0)
            '    arSQL.Add("SP_10263_S_SpareIssuRetQty")
            '    arData.Add(strData)
            '    arTBNm.Add("ISSRet" & CStr(intIndex))
            'Next

            'dsISSRet = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTBNm)

            'For intIndex = 0 To dvaq.Length - 1
            '    If CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex)).Rows(0)("IssuQty")) <= 0 Then
            '        strError &= dvaq(intIndex)("PartNumber") & "- Item Not issued for this Job"
            '    ElseIf dvaq(intIndex)("Qty") = CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex) & CStr(intIndex + 1)).Rows(0)("RetQty")) Then
            '        strError &= dvaq(intIndex)("PartNumber") & " - No pending Qty to Return"
            '    ElseIf dvaq(intIndex)("Qty") >= CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex) & CStr(intIndex + 1)).Rows(0)("RetQty")) Then
            '        strError &= dvaq(intIndex)("PartNumber") & " - Should be <= " & CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex)).Rows(0)("IssuQty")) - CDbl(dsISSRet.Tables("ISSRet" & CStr(intIndex) & CStr(intIndex + 1)).Rows(0)("RetQty")) & Chr(13)
            '    End If
            'Next


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub



    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim btn_Item As Button
        btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
        btn_Item.Enabled = True
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessSpareIss" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSpareIss" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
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
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button
            btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
            btn_Item.Enabled = False
            objGridGen.sb_FocusTxt("txt_QtyIssued", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub




    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
