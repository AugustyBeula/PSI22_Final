Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_StockOutB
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
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox)
        Try
            'Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            'Dim txtPartnumber As TextBox
            'Dim txtItem As TextBox
            'Dim txt_Itemid As HiddenField
            'Dim txt_Qty As TextBox
            'Dim txt_Rate As TextBox
            'Dim txt_Amount As TextBox
            'Dim txtUOMScale As HiddenField
            'Dim txtStockOutSPID As HiddenField
            'Dim txt_Uom As TextBox
            'Dim txt_Uomid As HiddenField
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim AMDVC As UserControl
            'AMDVC = ParentObj.Parent.FindControl("AMDVC")
            'txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            'txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            'txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            'txt_Uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            'txt_Uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            'txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            'txtStockOutSPID = CType(headerRow.FindControl("txt_StockOutSPID"), HiddenField)
            'txt_Amount = CType(headerRow.FindControl("txt_Amount"), TextBox)

            'strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 1)
            'strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("timeoffset")), 0)
            'ds = dbac.fn_sp_DataSetTblNm("sp_00854_S_ItemsDet", strparam, "stockitemdet")
            'If (txtChangeIndex.Text = "1") Then
            '    txtChangeIndex.Text = "-1"
            '    If Not ds Is Nothing Then
            '        If (ds.Tables("stockitemdet").Rows.Count > 0) Then
            '            txtItem.Text = ds.Tables("stockitemdet").Rows(0)("itemname")
            '            txt_Itemid.Value = ds.Tables("stockitemdet").Rows(0)("itemid")
            '            txt_Qty.Text = "0"
            '            txt_Rate.Text = ds.Tables("stockitemdet").Rows(0)("StockRate")
            '            txt_Uom.Text = ds.Tables("stockitemdet").Rows(0)("UOMName")
            '            txt_Uomid.Value = ds.Tables("stockitemdet").Rows(0)("UOMId")
            '            txtUOMScale.Value = ds.Tables("stockitemdet").Rows(0)("uomscale")
            '            txt_Amount.Text = Val(txt_Qty.Text) * Val(txt_Rate.Text)
            '        End If
            '    End If
            'End If

            'AMDVC = ParentObj.Parent.FindControl("AMDVC")
            'Dim hidRightsRate As HiddenField
            'hidRightsRate = AMDVC.FindControl("hid_Rate")

            'If (hidRightsRate.Value.ToLower = "y") Then
            '    txt_Rate.Attributes.Remove("disabled")
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            'End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObjCal(ByRef varParentObj As System.Web.UI.Control)
        Try
            ParentObj = varParentObj
            usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterRowUpdate(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            'Selvakumar - 25-Mar-2011
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_RQNo", ParentObj, usrctrlSecondLevel)
            End If
            'Selvakumar - 25-Mar-2011

            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSOB" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            'Selvakumar - 25-Mar-2011
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_RQNo", ParentObj, usrctrlSecondLevel)
            End If
            'Selvakumar - 25-Mar-2011
            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSOB" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            'Selvakumar - 25-Mar-2011
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_RQNo", ParentObj, usrctrlSecondLevel)
            End If
            'Selvakumar - 25-Mar-2011

            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessSOB" + "_" + GID, usrctrThirdLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowEdit(ByVal intRow As Int16) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If hid_RateOverRide.Value = 1 Then
                'txt_Rate.CssClass = "txtbox"
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
                txt_Rate.CssClass = "txtbox_bold"
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            End If

            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowUpdate(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowUpdate(intRow)
            End If

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)

            txt_PartNumber.CtrlEnabled(False)
            txt_Item.CtrlEnabled(False)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Cancel = True
            Dim dt As DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(HttpContext.Current.Session("SessSOB" + "_" + GID), DataTable)
            If dt.Rows(intRow)("AllowDeletion") = 1 Then
                Cancel = False
            Else
                Cancel = True
                If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                    sb_SerialBeforeRowDelete(intRow)
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate
        Try

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try
            Dim btn_Item As Button
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            'Selvakumar - 25-Mar-2011
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_RQNo", ParentObj, usrctrlSecondLevel)
            End If
            sb_SerialControlClear()
            'Selvakumar - 25-Mar-2011
            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
            btn_Item.Enabled = True
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dt As New DataTable
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList) 'Selvakumar -28-Mar-2011
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim i As Integer
            Dim bolAllowDelete As Boolean = True
            Dim bolAllowUpdate As Boolean = True
            'Dim hid_RateOverRide As HiddenField = CType(ParentObj.parent.findControl("hidreateoverride"), HiddenField)
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            Dim dtStkOutBSNo As New DataTable


            Dim usrAMDVC As UserControl

            dt = CType(HttpContext.Current.Session("SessSOB" + "_" + GID), DataTable)

            If (HttpContext.Current.Session("SOBranchflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                If (HttpContext.Current.Session("SOBranchflag") <> Nothing) Then
                    Dim ds As DataSet
                    strparam = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                    'ds = dbac.fn_sp_DataSet("SP_00857_S_SOBranch", dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 0))
                    ds = dbac.fn_sp_DataSetTblNm("SP_00857_S_SOBranch", strparam, "SOBranch")
                    dt = ds.Tables("SOBranch1")
                    If Not ds.Tables("SOBranch2") Is Nothing Then
                        dtStkOutBSNo = ds.Tables("SOBranch2")
                    End If
                    HttpContext.Current.Session("SessSOB" + "_" + GID) = dt
                    usrctrlSecondLevel.GridViewDataBind("SessSOB" + "_" + GID)
                    objGridGen.sbSelectMaxUomScale("SessSOB" + "_" + GID, usrctrThirdLevel)
                End If
                

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next

               
                If dtStkOutBSNo.Rows.Count > 0 Then
                    HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID) = dtStkOutBSNo
                    sb_SerialAfterGridLoad()
                End If


                usrAMDVC = ParentObj.FindControl("AMDVC")
                If Not bolAllowDelete Then
                    Dim btnDelete As HtmlInputButton
                    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If

                

                ' Update button lock, when the Quantity fully updated in Stock in SP 
                Dim Dvaq() As Data.DataRow
                Dim intCnt As Integer
                Dim strdata As String
                Dvaq = dbac.fn_UpdateDetail_Dt_X(dt)
                bolAllowUpdate = True
                If HttpContext.Current.Request.QueryString("id") <> "0" Then

                    For intCnt = 0 To Dvaq.Length - 1
                        If (Dvaq(intCnt)("StockOutBDetailID") <> "0") Then
                            strdata = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
                            strdata &= dbac.fn_concat("itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Dvaq(intCnt)("itemid"), 0)
                            ds = Nothing
                            ds = dbac.fn_sp_DataSetTblNm("sp_00861_S_SOBranchQty", strdata, "QtyRec")
                            If (Not ds Is Nothing) Then
                                If Dvaq(intCnt)("Qty") > 0 Then
                                    If CInt(Dvaq(intCnt)("Qty")) = CInt(ds.Tables("QtyRec").Rows(0)("Quantity_Received")) Then
                                        bolAllowUpdate = False
                                        If bolAllowDelete <> False Then
                                            bolAllowDelete = False
                                        End If
                                    End If
                                End If
                            Else
                                bolAllowUpdate = True
                                If bolAllowDelete <> False Then
                                    bolAllowDelete = True
                                End If
                            End If
                        End If
                    Next
                End If

                If Not bolAllowUpdate Then
                    Dim btnUpdate As HtmlInputButton
                    btnUpdate = CType(usrAMDVC.FindControl("btnMod"), HtmlInputButton)
                    btnUpdate.Disabled = True
                    HideCol()
                End If
                If Not bolAllowDelete Then
                    Dim btnDelete As HtmlInputButton
                    btnDelete = CType(usrAMDVC.FindControl("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
                ' Update button lock, when the Quantity fully updated in Stock in SP
            End If

            If (hid_RateOverRide.Value = "1") Then
                'txt_Rate.CssClass = "txtbox"
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
                txt_Rate.CssClass = "txtbox_bold"
            End If


            'Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            'Selvakumar - 25-Mar-2011
            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Session("SOBranchflag") <> Nothing) Then
                If cboAgainst.SelectedItem.Value = "1" Then
                    objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                Else
                    objGridGen.sb_FocusDDL("txt_RQNo", ParentObj, usrctrlSecondLevel)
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
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            'Selvakumar 28-Mar-2011
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim txtRQNo As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_RQNo"), Usr_Ctrl_SearchListVer2)

            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSOB"), DataTable)
            Dim dritem() As DataRow
            Dim txt_RQDetailId As HiddenField = CType(headerRow.FindControl("txt_RQDetailId"), HiddenField)

            If cboAgainst.SelectedValue = 1 Then
                Dim lstitem As New ListItem
                txtRQNo.UsrCtrlValue = 0
                txtRQNo.UsrCtrlText = 0
                txtRQNo.UsrCtrl_AcceptChanges()
                lstitem = New ListItem("Select", "-1")
            End If
            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If cboAgainst.SelectedValue = "1" Then
                    If GVIdeaGrid.Rows(intIndex).Cells(7).Text = txtitemid.Value Then
                        Cancel = False
                        lblerrmsg.Text = "Item - Duplication"
                        Exit For
                    End If
                Else
                    If GVIdeaGrid.Rows(intIndex).Cells(4).Text = txt_RQDetailId.Value Then
                        Cancel = False
                        lblerrmsg.Text = "Item - Duplication"
                        Exit For
                    End If
                End If
            Next

            'If dt.Rows.Count > 0 Then
            '    If cboAgainst.SelectedValue = 1 Then
            '        dritem = dt.Select("ItemId=" & txtitemid.Value)
            '    Else
            '        dritem = dt.Select("ItemId=" & txtitemid.Value & " AND RQNo=" & txtRQNo.UsrCtrlText)
            '    End If
            '    If (dritem.Length >= 1) Then
            '        Cancel = False
            '        lblerrmsg.Text = "Item - Duplication"
            '    End If
            'End If

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowAdd(intRow)
            End If

            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_RQNo", ParentObj, usrctrlSecondLevel)
            End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim dtStkOutB As DataTable = CType(HttpContext.Current.Session("SessSOB" + "_" + GID), DataTable)
            Dim btn_Item As Button
            btn_Item = CType(headerRow.FindControl("btn_Item"), Button)
            btn_Item.Enabled = False
            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'hidRightsRate = amdvc.FindControl("hid_Rate")
            'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            'If (hidRightsRate.Value.ToLower = "y") Then
            '    objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            '    txt_Rate.CssClass = "txtbox_bold"
            '    objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            'End If
            Dim hid_RateOverRide As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hid_RateOverRide.Value = 1 Then
                'txt_Rate.CssClass = "txtbox"
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
                txt_Rate.CssClass = "txtbox_bold"
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            End If

            If RepNull(dtStkOutB.Rows(intRow)("SerialNoType")) <> "0" Then
                sb_SerialBeforeRowEdit(intRow)
            End If

            'objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessSOB" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sbSelectMaxUomScale("SessSOB" + "_" + GID, usrctrThirdLevel)
            '  If HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Request.QueryString("StockOutSPflag") <> Nothing Then
            'objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            '   End If



            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            'Selvakumar - 25-Mar-2011
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_RQNo", ParentObj, usrctrlSecondLevel)
            End If
            'Selvakumar - 25-Mar-2011

            Dim inti As Integer
            If GVIdeaGrid.Rows.Count >= 1 Then
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    If GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).Text <> "&nbsp;" Then
                        If GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).Text <= 0 Then
                            GVIdeaGrid.Rows(inti).Cells(GVIdeaGrid.Columns.Count - 9).CssClass = "usrchange_ratezerored"
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub


    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
        GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"

        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)


        If hidid.Value <> "0" Then
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            'btnGridAdd.Style.Add("display", "hiddencol")
            btnGridAdd.CssClass = "hiddencol"

            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
            'btnGridClear.Style.Add("display", "hiddencol")
            btnGridClear.CssClass = "hiddencol"

            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PartNumber"), Usr_Ctrl_SearchListVer2)
            usrSL.UsrCtrlEnabled = False

            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            btn_Item.CssClass = "hiddencol"

        End If
        'GVIdeaGrid.Enabled = False
        'headerRow.Enabled = False



    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub

    Sub sb_hidcoll(ByVal GVIdeaGrid As GridView, ByVal cboAgainst As DropDownList)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        If cboAgainst.SelectedItem.Value = "1" Then
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(2).ItemStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(2).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(4).ItemStyle.CssClass = "hiddencol"
            'GVIdeaGrid.Columns(4).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "viscol"
        Else
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "hiddencol"
        End If
    End Sub

    'SerialNo Handle 
    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID), DataTable)

        Try
            grdSNOSummary.DataSource = dtSerialNO
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SerialAfterRowEdit(ByVal intRow As Short)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        Dim uplHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("uplHidden"), UpdatePanel)

        Try
            HidSerialType.Value = txt_SerialNoType.Value
            uplHidden.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)

        Try '
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim intIndex As Integer
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Itemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)

            If dtSerialNo.Rows.Count > 0 Then
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(txt_Itemid.Value) Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If

            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            grdSNOSummary.Style.Add("display", "table-cell")
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtStkOutB As DataTable = CType(HttpContext.Current.Session("SessSOB" + "_" + GID), DataTable)

        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            ' ''If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtAdhocStk.Rows(intRow)("AdhocStockInDetailID") Then
            ''''If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtStkOutB.Rows(intRow)("VoucherDetailID")) And RepNull(dtSnoSummary.Rows(intIndex)("ItemId")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
            ' ''If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtStkOutB.Rows(intRow)("RQItem_RQDetailId_id")) And RepNull(dtSnoSummary.Rows(intIndex)("ItemId")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
            If RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
                If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                    dtSnoSummary.Rows(intIndex).Delete()
                    dtSnoSummary.AcceptChanges()
                Else
                    dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                    dtSnoSummary.AcceptChanges()
                End If
            End If
        Next
        'Serial No Summary
        HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedSNQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSNQty"), HiddenField)
        Dim hidStkOutBPack As HiddenField = CType(ParentObj.Parent.FindControl("hidStkOutBPack"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim uplHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("uplHidden"), UpdatePanel)
        Dim dtStkOutB As DataTable = CType(HttpContext.Current.Session("SessSOB" + "_" + GID), DataTable)

        Dim dblQuantity As Double

        Try

            For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                If cboAgainst.SelectedValue = 2 Then
                    If RepNull(dtSNoSummary.Rows(intIndex)("VoucherDetailID")) = RepNull(dtStkOutB.Rows(intRow)("RQItem_RQDetailId_id")) Then
                        dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                    End If
                Else
                    '''If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtStkOutB.Rows(intRow)("RQItem_RQDetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
                    If RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtStkOutB.Rows(intRow)("ItemId")) Then
                        dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                    End If
                End If

            Next
            dtSerialNo.AcceptChanges()
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
                    dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
                End If
            Next
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID) = dtSerialNo
            HidAllowedSNQty.Value = dblQuantity
            hidStkOutBPack.Value = dtSerialNo.Rows.Count
            HidSerialFlag.Value = "1"
            hid_RowEdit.Value = "1"
            upnlSerialNo.Update()
            uplHidden.Update()
            HttpContext.Current.Session("SessStkOutBSerialNoTempID" + "_" + GID) = Nothing
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)
        Try
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID), DataTable)

            Dim dtSOB As New DataTable
            dtSOB = CType(HttpContext.Current.Session("SessSOB" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

            If dtSerialNo.Rows.Count > 0 Then

                For intIndexJ = 0 To dtSnoSummary.Rows.Count - 1
                    For intIndex = 0 To dtSerialNo.Rows.Count - 1
                        If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                            If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") > 0 Then
                                If dtSnoSummary.Rows(intIndexJ)("VoucherSerialID") = dtSerialNo.Rows(intIndex)("VoucherSerialID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            Else
                                If dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") And dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            End If
                        End If
                    Next
                Next

                If Not HttpContext.Current.Session("SessStkOutBSerialNoTempID" + "_" + GID) Is Nothing Then
                    If Not HttpContext.Current.Session("SessStkOutSerialNoID" + "_" + GID) Is Nothing Then
                        HttpContext.Current.Session("SessStkOutSerialNoID" + "_" + GID) &= "," & HttpContext.Current.Session("SessStkOutBSerialNoTempID" + "_" + GID)
                        HttpContext.Current.Session("SessStkOutBSerialNoTempID" + "_" + GID) = Nothing
                    Else
                        HttpContext.Current.Session("SessStkOutSerialNoID" + "_" + GID) = HttpContext.Current.Session("SessStkOutBSerialNoTempID" + "_" + GID)
                        HttpContext.Current.Session("SessStkOutBSerialNoTempID" + "_" + GID) = Nothing
                    End If
                End If

                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(dtSOB.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("SessStkOutSummDelFlag" + "_" + GID) Is Nothing Then

                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("SessStkOutSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("SessStkOutSerialNoID" + "_" + GID)
                End If

                Dim strDel As String = HttpContext.Current.Session("SessStkOutSummDelFlag" + "_" + GID)
                Dim strDelSummaryFlag() As String = strDel.Split(",")

                Dim inti, intJ, intk As Integer
                intk = dtSnoSummary.Rows.Count - 1
                For inti = intk To 0 Step -1
                    For intJ = 0 To strDelSummaryFlag.Length - 1
                        If CInt(dtSnoSummary.Rows(inti)("EHSerialID")) = CInt(strDelSummaryFlag(intJ)) Then

                            If dtSnoSummary.Rows(inti)("VoucherSerialID") <> 0 Then
                                If strDelID = "" Then
                                    strDelID = CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                                Else
                                    strDelID &= "," & CType(dtSnoSummary.Rows(inti)("HSerialID"), String)
                                End If
                                HttpContext.Current.Session("SessStkOutSerialNoID" + "_" + GID) = strDelID
                            End If

                            dtSnoSummary.Rows(inti).Delete()
                            dtSnoSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next
                dtSnoSummary.AcceptChanges()
            End If
            HttpContext.Current.Session("SessStkOutSummDelFlag" + "_" + GID) = Nothing
            HttpContext.Current.Session("SessStkOutBSerialNoSummary" + "_" + GID) = dtSnoSummary
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SerialControlClear()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        hid_RowEdit.Value = "0"
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("SessStkOutBSerialNo" + "_" + GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()


    End Sub

    Private Function RepNull(ByVal DtField As Object)
        Try
            If IsDBNull(DtField) Then
                DtField = ""
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function

End Class
