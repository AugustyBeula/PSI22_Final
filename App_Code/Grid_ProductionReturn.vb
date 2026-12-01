Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Web.UI.CssClassPropertyAttribute
Public Class Grid_ProductionReturn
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
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim cbostock As DropDownList = CType(ParentObj.Parent.FindControl("cboStockPoint"), DropDownList)
            Dim prdate As TextBox = CType(ParentObj.Parent.FindControl("txtreqdt"), TextBox)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hid_spiss As HtmlInputHidden = CType(headerRow.FindControl("hidspiss"), HtmlInputHidden)
            Dim dt As New DataTable
            Dim hidjobid As HiddenField = CType(Me.ParentObj.FindControl("hidjobid"), HiddenField)
            Dim grdJobDetails As GridView = CType(Me.ParentObj.FindControl("grdJobDetails"), GridView)
            Dim upnlGrdJobDet As UpdatePanel = CType(Me.ParentObj.FindControl("upnlGrdJobDet"), UpdatePanel)
            Dim ArSQL As New ArrayList
            Dim ArTblNm As New ArrayList
            Dim ArParam As New ArrayList
            Dim strGrdItemDet As String = ""

            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("ProdReturnflag") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_10810_S_ProdReturnDetails", dbac.fn_concat("ProductionReturnID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessProductionRtn" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessProductionRtn" + "_" + GID)
                objGridGen.sbSelectMaxUomScale("SessProductionRtn" + "_" + GID, usrctrThirdLevel)
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            End If

            If (HttpContext.Current.Request.QueryString("jobid") <> "0" And HttpContext.Current.Request.QueryString("jobid") <> Nothing) Then
                Dim dsJobId As DataSet


                strGrdItemDet = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("jobid"), 0)
                ArSQL.Add("SP_10422_S_grdJobDetails")
                ArTblNm.Add("grdJobDet")
                ArParam.Add(strGrdItemDet)

                strGrdItemDet = ""
                strGrdItemDet = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Enum_JobCardKeys.jckJobcardVsItems, 0)
                ArSQL.Add("SP_10423_JobCardVsItems")
                ArTblNm.Add("aOptions")
                ArParam.Add(strGrdItemDet)

                strGrdItemDet = ""
                strGrdItemDet = dbac.fn_concat("ProductionIssueId ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("jobid"), 0)
                ArSQL.Add("SP_10415_AutoFillGridItems")
                ArTblNm.Add("DetGrid")
                ArParam.Add(strGrdItemDet)

                dsJobId = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)


                If Not dsJobId Is Nothing Then

                    If LCase(dsJobId.Tables("aOptions").Rows(0)("Value")) = "one" Then
                        grdJobDetails.DataSource = dsJobId.Tables("grdJobDet")
                        grdJobDetails.DataBind()
                        grdJobDetails.Style.Add("display", "table-cell")
                        upnlGrdJobDet.Update()
                    End If

                End If

                dt = dsJobId.Tables("DetGrid")
                HttpContext.Current.Session("SessProductionRtn" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessProductionRtn" + "_" + GID)
                objGridGen.sbSelectMaxUomScale("SessProductionRtn" + "_" + GID, usrctrThirdLevel)
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

                Dim uclJobNo As Usr_Ctrl_SearchListVer2 = CType(Me.ParentObj.Parent.FindControl("txtJobNo"), Usr_Ctrl_SearchListVer2)
                Dim UpdatePaneljobno As UpdatePanel = CType(Me.ParentObj.Parent.FindControl("UpdatePaneljobno"), UpdatePanel)

                uclJobNo.UsrCtrlText = dt.Rows(0)("No")
                uclJobNo.UsrCtrlValue = dt.Rows(0)("jobid")
                uclJobNo.UsrCtrlEnabled = False
                uclJobNo.UsrCtrl_AcceptChanges()
                UpdatePaneljobno.Update()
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

            'Stock Checking While Row Deletion
            If bolAllowupdate = True Then
                Dim intIndex As Integer
                If dt.Rows.Count > 0 Then
                    Dim dsAllowDel As DataSet
                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    For intIndex = 0 To dt.Rows.Count - 1
                        strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                        strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbostock.SelectedItem.Value, 1)
                        strparam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, prdate.Text, 1)
                        strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                        strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                        strparam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 1)
                        strparam &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, 0, 1)
                        strparam &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.MFGPRODUCTIONRETURN, 1)
                        strparam &= dbac.fn_concat("Optional_Voucher", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                        astrData.Add(strparam)
                        astrSql.Add("sp_00841_S_Stock")
                        astrNme.Add("Stock" & CInt(intIndex))
                    Next
                    dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    For intIndex = 0 To dt.Rows.Count - 1
                        If dt.Rows(intIndex)("qty") > dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") Then
                            dt.Rows(intIndex)("AllowDeletion") = "1"
                            Dim btnDelete As HtmlInputButton
                            btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                            btnDelete.Disabled = True
                        End If
                    Next
                    dt.AcceptChanges()
                End If
            End If

            'Deletion Condition


            'If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("ProdIssueflag") <> Nothing) Then
            '    Dim strparam1 As String
            '    Dim arsql As New ArrayList
            '    Dim ardata As New ArrayList
            '    For i = 0 To dt.Rows.Count - 1
            '        strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
            '        strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
            '        strparam1 &= dbac.fn_concat("CurrentSparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0)
            '        ardata.Add(strparam1)
            '        arsql.Add("SP_00892_s_ChkQty")
            '    Next
            '    ds = dbac.fn_sp_DataSet(arsql, ardata)
            '    For i = 0 To dt.Rows.Count - 1
            '        If (Not ds Is Nothing) Then
            '            If (CInt(ds.Tables(i).Rows(0)("RetQty")) > 0) Then
            '                bolAllowDelete = False
            '            End If
            '        End If
            '    Next
            '    If Not bolAllowDelete Then
            '        Dim btnDelete As HtmlInputButton
            '        btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
            '        btnDelete.Disabled = True
            '    End If
            'End If
            'HideCol()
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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txtUomID As HiddenField = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            Dim txtTransUomID As HiddenField = CType(headerRow.FindControl("txt_transuomid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessProductionRtn" + "_" + GID), DataTable)
            Dim dritem() As DataRow
            'Umai 31-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtitemid.Value Then
                    Cancel = False
                    lblerrmsg1.Text = "Item - Duplication"
                    Exit For
                End If
            Next


            'If dt.Rows.Count > 0 Then
            '    'dritem = dt.Select("ItemId=" & txtitemid.Value & " And TransUOMID<>" & txtTransUomID.Value)
            '    dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        'lblerrmsg1.Text = "PartNumber - With same UOM should be allowed"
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
        objGridGen.sbSelectMaxUomScale("SessProductionRtn" + "_" + GID, usrctrThirdLevel)
        HideCol()
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessProductionRtn" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        HideCol()
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessProductionRtn" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        HideCol()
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
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessProductionRtn" + "_" + GID), DataTable)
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
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("ProdIssueflag") <> Nothing) Then
                Dim strparam1 As String
                Dim arsql As New ArrayList
                Dim ardata As New ArrayList
                Dim arTBNm As New ArrayList

                strparam1 = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                strparam1 &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("ItemId"), 1)
                strparam1 &= dbac.fn_concat("ProdIssueDetID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(intRow)("PIssDetailID"), 0)
                ardata.Add(strparam1)
                arsql.Add("SP_10419_S_ProdReturnQty")
                arTBNm.Add("Delflag")

                ds = dbac.fn_sp_DataSetTblNm(arsql, ardata, arTBNm)

                If (Not ds Is Nothing) Then
                    Cancel = False
                    Dim inti As Int16
                    If CDbl(ds.Tables("Delflag").Rows(0)("ProductionReturn_Quantity") > 0) Then
                        Cancel = False
                        lbex.Text = "Item - Already Refered"
                    Else
                        Cancel = True
                    End If
                End If
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        HideCol()
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessProductionRtn" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessProductionRtn" + "_" + GID, usrctrThirdLevel)
        'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        HideCol()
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
            objGridGen.sb_FocusTxt("txt_QtyIssued", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim issueAgainst As New DropDownList
            issueAgainst = CType(ParentObj.FindControl("cboIssueAgainst"), DropDownList)
            Dim ShowAll As New CheckBox
            ShowAll = CType(ParentObj.FindControl("chkShowAll"), CheckBox)

            Dim GV_AddBtn As New Button
            GV_AddBtn = CType(usrctrl1.FindControl("GridView_btnAdd"), Button)
            'If issueAgainst.SelectedValue = 1 And ShowAll.Checked = False Then
            '    GV_AddBtn.Style.Add("display", "none")
            'Else
            '    GV_AddBtn.Style.Add("display", "table-cell")
            'End If
            '
            'If ShowAll.Checked = True Then
            '    GV_AddBtn.Style.Add("display", "table-cell")
            'Else
            '    GV_AddBtn.Style.Add("display", "none")
            'End If

            'Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim lblerrmsg1 As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'Dim dt As DataTable = CType(HttpContext.Current.Session("SessProductionIss"), DataTable)
            'Dim dritem() As DataRow
            'If dt.Rows.Count > 0 Then
            '    dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg1.Text = "Item - Duplication"
            '    End If
            'End If
            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    'Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    'End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
