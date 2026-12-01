Imports Microsoft.VisualBasic
Imports System.Data
Public Class SalesDelivery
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
    Dim dtDCSales As New DataTable
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal txtChangeIndex As TextBox, ByVal hidcid As HtmlInputHidden, ByVal cboAgainst As DropDownList)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Itemid As HiddenField
            Dim txtItem As Usr_Ctrl_SearchListVer2
            Dim txt_Rate As TextBox
            Dim txt_uom As TextBox
            Dim txt_uomid As HiddenField
            Dim txt_Amount As TextBox
            Dim txt_Qty As TextBox
            Dim txtPartnumber As Usr_Ctrl_SearchListVer2
            Dim txtUOMScale As HiddenField
            Dim txtSOId As HiddenField
            Dim txtSONo As Usr_Ctrl_SearchListVer2
            Dim ddSOItems As Usr_Ctrl_SearchListVer2
            Dim txtSOItem_SODetailId_Id As HiddenField
            Dim txt_IDis As TextBox
            Dim txt_CDis As TextBox
            Dim txt_SalRate As TextBox
            Dim btn_SOID As Button
            Dim btn_PartNumber As Button
            Dim AMDVC As UserControl
            Dim inti As Int16 = cboAgainst.SelectedItem.Value
            AMDVC = ParentObj.Parent.FindControl("AMDVC")
            btn_SOID = CType(headerRow.FindControl("btn_SOID"), Button)
            btn_PartNumber = CType(headerRow.FindControl("btn_PNO"), Button)
            txt_SalRate = CType(headerRow.FindControl("txt_SalRate"), TextBox)
            txt_IDis = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            txt_CDis = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
            txtItem = CType(headerRow.FindControl("txt_Item"), Usr_Ctrl_SearchListVer2)
            txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), Usr_Ctrl_SearchListVer2)
            txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)

            txtSOId = CType(headerRow.FindControl("txt_SOID"), HiddenField)
            txtSONo = CType(headerRow.FindControl("txt_SONo"), Usr_Ctrl_SearchListVer2)
            ddSOItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)
            Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)

            If (txtChangeIndex.Text = "1") Then
                Dim ds As New DataSet
                Dim strdata As String
                Dim strsplit() As String
                strdata = txtSONo.UsrCtrlText
                strsplit = strdata.Split("/")
                strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(0), 1)
                If InStr(txtSONo.UsrCtrlText, "/") Then
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplit(1), 1)
                Else
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 1)
                strparam &= dbac.fn_concat("CurrentDCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                ds = dbac.fn_sp_DataSetTblNm("sp_00440_S_SalesOrderItems", strparam, "DCSalItems")
                txtChangeIndex.Text = "-1"
                If Not ds Is Nothing Then
                    txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), Usr_Ctrl_SearchListVer2)
                    '   dbac.sb_SelectInAssign(ddSOItems, "Name", "SaleOrderDetailID", ds.Tables("DCSalItems"))
                    If (ds.Tables("DCSalItems").Rows.Count > 0) Then
                        'txtSOId.Text = ds.Tables("DCSalItems").Rows(0)("saleorderid")
                        ddSOItems.Attributes.Remove("disabled")
                        txtSONo.Attributes.Add("disabled", True)
                        txtItem.Attributes.Add("disabled", True)
                    End If
                    objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
                    If ds.Tables("DCSalItems").Rows.Count = 1 Then
                        '  dbac.sb_SelectInList(ddSOItems, ds.Tables("DCSalItems").Rows(0)("SaleOrderDetailID"))
                        txtChangeIndex.Text = "2"
                    End If
                End If
            End If

            ''If (txtChangeIndex.Text = "2") Then
            ''    txtSOItem_SODetailId_Id = CType(headerRow.FindControl("txt_SOItem_SODetailId_Id"), HiddenField)
            ''    txtSOItem_SODetailId_Id.Value = ddSOItems.SelectedItem.Value
            ''    Dim ds As DataSet = New DataSet()
            ''    Dim strdata As String = ddSOItems.SelectedItem.Value
            ''    Dim strsplit() As String
            ''    strsplit = strdata.Split(":")
            ''    strparam = dbac.fn_concat("SaleOrderDetailID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplit(1), 1)
            ''    strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 1)
            ''    strparam &= dbac.fn_concat("CurrentDCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
            ''    ds = dbac.fn_sp_DataSet("sp_00438_S_SOItemsDet", strparam)
            ''    txtChangeIndex.Text = "-1"
            ''    If Not ds Is Nothing Then
            ''        If (ds.Tables(0).Rows.Count > 0) Then
            ''            txtSOId.Text = ds.Tables(0).Rows(0)("SaleOrderID")
            ''            txtItem.Text = ds.Tables(0).Rows(0)("ItemDesc")
            ''            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
            ''            txt_Rate.Text = ds.Tables(0).Rows(0)("rate")
            ''            txt_IDis.Text = ds.Tables(0).Rows(0)("IDisPer")
            ''            txt_CDis.Text = ds.Tables(1).Rows(0)("CDisPer")
            ''            Dim stridis As Double = Val(txt_Rate.Text) - (Val(txt_Rate.Text) / 100 * Val(txt_IDis.Text))
            ''            txt_SalRate.Text = stridis - (stridis / 100 * Val(txt_CDis.Text))
            ''            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
            ''            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
            ''            txt_Qty.Text = ds.Tables(0).Rows(0)("Deliverable_Qty")
            ''            txt_Amount.Text = Val(txt_Qty.Text) * Val(txt_SalRate.Text)
            ''            txtUOMScale.Value = ds.Tables(0).Rows(0)("uomsacle")
            ''        End If
            ''    End If
            ''    End If
            'If (txtChangeIndex.Text = "3") Then
            '    txtSOItem_SODetailId_Id = CType(headerRow.FindControl("txt_SOItem_SODetailId_Id"), HiddenField)
            '    txtSOItem_SODetailId_Id.Value = -1
            '    dbac.sb_SelectInAssign(ddSOItems, "Name", "SaleOrderDetailID", Nothing)
            '    Dim ds As DataSet = New DataSet()
            '    strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.UsrCtrlText, 1)
            '    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
            '    strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("timeoffset")), 1)
            '    strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 0)
            '    ds = dbac.fn_sp_DataSet("sp_00439_S_ItemsDet", strparam)
            '    Dim txtItems As TextBox = CType(headerRow.FindControl("txt_Item"), TextBox)

            '    txtChangeIndex.Text = "-1"
            '    '  dbac.sb_SelectInAssign(ddSOItems, "itemname", "itemid", ds.Tables(0))
            '    If Not ds Is Nothing Then
            '        If (ds.Tables(0).Rows.Count > 0) Then
            '            Dim lst As New ListItem(ds.Tables(0).Rows(0)("itemname"), ds.Tables(0).Rows(0)("itemid"))
            '            ddSOItems.Items.Clear()
            '            ddSOItems.Items.Add(lst)
            '            ddSOItems.SelectedValue = ds.Tables(0).Rows(0)("itemid")
            '            txtSOId.Attributes.Add("disabled", True)
            '            txtSOId.Text = "0"
            '            txtSONo.Text = "0"
            '            txtItems.Text = ds.Tables(0).Rows(0)("itemname")
            '            txt_Itemid.Value = ds.Tables(0).Rows(0)("itemid")
            '            txt_Rate.Text = ds.Tables(0).Rows(0)("SaleRate")
            '            txt_IDis.Text = ds.Tables(0).Rows(0)("IDisPer")
            '            txt_CDis.Text = ds.Tables(1).Rows(0)("CDisPer")
            '            Dim stridis As Double = Val(txt_Rate.Text) - (Val(txt_Rate.Text) / 100 * Val(txt_IDis.Text))
            '            txt_SalRate.Text = stridis - (stridis / 100 * Val(txt_CDis.Text))
            '            txt_uom.Text = ds.Tables(0).Rows(0)("uomname")
            '            txtUOMScale.Value = ds.Tables(0).Rows(0)("UOMScale")
            '            txt_uomid.Value = ds.Tables(0).Rows(0)("uomid")
            '            txt_Qty.Text = 0
            '            txt_Amount.Text = Val(txt_Qty.Text) * Val(txt_SalRate.Text)
            '        End If
            '    End If
            'End If
            Dim hidRightsRate As HiddenField
            hidRightsRate = AMDVC.FindControl("hid_Rate")

            Dim hidRightsQty As HiddenField
            hidRightsQty = AMDVC.FindControl("hid_Qty")

            If (hidRightsRate.Value.ToLower = "y") Then
                txt_Rate.Attributes.Remove("disabled")
            Else
                txt_Rate.Attributes.Add("disabled", True)
            End If
            If (hidRightsQty.Value.ToLower = "y") Then
                txt_Qty.Focus()
            End If
            If (hidRightsRate.Value.ToLower = "y") Then
                txt_Rate.Focus()
            End If

            sb_hidcoll(GVIdeaGrid, cboAgainst)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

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
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
            End If
            objGridGen.sbSelectMaxUomScale("SessDCSales" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intRowIndex As Int16) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
            End If
            objGridGen.sbSelectMaxUomScale("SessDCSales" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sbSelectMaxUomScale("SessDCSales" + "_" + GID, usrctrThirdLevel)
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)

            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
            End If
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
            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)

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
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowDelete(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)
            If Not IsDBNull(dtDC.Rows(intRow)("AllowDeletion")) Then
                If dtDC.Rows(intRow)("AllowDeletion") = 0 Then
                    Cancel = True
                    If CInt(dtDC.Rows(intRow)("SerialNoType")) <> 0 Then
                        sb_SerialBeforeRowDelete(intRow)
                    End If
                Else
                    Cancel = False
                    Dim inti As Int16
                    For inti = 0 To dtDC.Rows.Count - 1
                        If dtDC.Rows(intRow)("AllowDeletion") = 1 Then
                            lbex.Text = dtDC.Rows(intRow)("PartNumber") & " : " & "Cannot be deleted, already referred"
                        End If
                    Next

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

            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
            End If
            sb_SerialControlClear()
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

            Dim cboAgainst As DropDownList
            Dim btn_SOID As Button
            Dim btn_PartNumber As Button
            cboAgainst = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            btn_SOID = CType(headerRow.FindControl("btn_SOID"), Button)
            btn_PartNumber = CType(headerRow.FindControl("btn_PNO"), Button)

            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim ddSOItems As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)

            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            Dim dtDCSalesSNo As New DataTable
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)

            dt = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing) Then
                If (HttpContext.Current.Session("salesdeliveryflage") <> Nothing) Then
                    Dim ds As DataSet
                    strparam = dbac.fn_concat("DCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, HttpContext.Current.Request.QueryString("id"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                    ds = dbac.fn_sp_DataSetTblNm("SP_00434_S_tmSalesDelivery", strparam, "TMDCSales")
                    dt = ds.Tables("TMDCSales1")
                    dtDCSalesSNo = ds.Tables("TMDCSales3")
                    HttpContext.Current.Session("SessDCSales" + "_" + GID) = dt
                    usrctrlSecondLevel.GridViewDataBind("SessDCSales" + "_" + GID)
                    objGridGen.sbSelectMaxUomScale("SessDCSales" + "_" + GID, usrctrThirdLevel)
                End If

                If dtDCSalesSNo.Rows.Count > 0 Then
                    HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID) = dtDCSalesSNo
                    sb_SerialAfterGridLoad()
                End If

                Dim i As Integer, bolAllowDelete As Boolean
                If dt.Rows.Count > 0 Then
                    For i = 0 To dt.Rows.Count - 1
                        If dt.Rows(i)("ICURRENT_AMD") <> "X" Then
                            If dt.Rows(i)("AllowDeletion") = 1 Then
                                bolAllowDelete = True
                                Exit For
                            Else
                                bolAllowDelete = False
                            End If
                        End If
                    Next
                End If
                
                If bolAllowDelete = True Then
                    Dim amdvc As Object, btnDelete As HtmlInputButton
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                    btnDelete.Disabled = True
                End If
            End If



            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> "" And HttpContext.Current.Session("salesdeliveryflage") <> Nothing) Then
                If cboAgainst.SelectedItem.Value = "1" Then
                    objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
                Else
                    objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim txtSno As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_SONO"), Usr_Ctrl_SearchListVer2)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)
            Dim dr() As DataRow

            Dim txt_Detailid As HiddenField = CType(headerRow.FindControl("txt_SOItem_SODetailId_Id"), HiddenField)

            Dim ddSOItems As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)
            If cboAgainst.SelectedValue = 1 Then
                ' ddSOItems.Items.Clear()
                Dim ds As DataSet = New DataSet()
                Dim lblemsg As New Label
                Dim lstitem As New ListItem
                txtSno.UsrCtrlValue = 0 'shan
                txtSno.UsrCtrlText = 0 'shan
                txtSno.UsrCtrl_AcceptChanges()
                lstitem = New ListItem("Select", "-1")
                'ddSOItems.Items.Add(lstitem)
                'ddSOItems.DataBind()

            End If


            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If cboAgainst.SelectedValue = "1" Then
                    If GVIdeaGrid.Rows(intIndex).Cells(7).Text = txtitemid.Value Then
                        Cancel = False
                        lblerrmsg.Text = "Item - Duplication"
                        Exit For
                    Else
                        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                        If txt_SerialNoType.Value <> 0 Then
                            sb_SerialBeforeRowAdd(intRow)
                        End If
                    End If
                Else
                    If GVIdeaGrid.Rows(intIndex).Cells(4).Text = txt_Detailid.Value Then
                        Cancel = False
                        lblerrmsg.Text = "Item - Duplication"
                        Exit For
                    Else
                        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                        If txt_SerialNoType.Value <> 0 Then
                            sb_SerialBeforeRowAdd(intRow)
                        End If
                    End If
                End If
            Next


            'If cboAgainst.SelectedValue = 1 Then
            '    dr = dt.Select("ItemId=" & txtitemid.Value)
            'Else
            '    dr = dt.Select("ItemId=" & txtitemid.Value & " AND SONo=" & txtSno.UsrCtrlText)
            'End If
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Item - Duplication"
            'Else
            '    Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            '    If txt_SerialNoType.Value <> 0 Then
            '        sb_SerialBeforeRowAdd(intRow)
            '    End If
            'End If

            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
            End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim ddItems As Usr_Ctrl_SearchListVer2
            Dim hidcid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidcid"), HtmlInputHidden)
            Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
            Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)

            Dim txt_Rate As TextBox
            Dim txt_Qty As TextBox
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)

            'Dim dt As New DataTable
            ddItems = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)
            '   ddItems.Items.Clear()
            Dim usrAMDVC As UserControl
            Dim hidRightsRate As HiddenField
            usrAMDVC = ParentObj.Parent.FindControl("AMDVC")
            hidRightsRate = usrAMDVC.FindControl("hid_Rate")
            If (Not IsDBNull(dtDCret.Rows(intRow)("SONo"))) Then
                If (dtDCret.Rows(intRow)("SONo") <> "0") Then
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDCret.Rows(intRow)("SONo"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidcid.Value, 1)
                    strparam &= dbac.fn_concat("CurrentDCSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                    ds = dbac.fn_sp_DataSetTblNm("sp_00440_S_SalesOrderItems", strparam, "DCSalItems")
                End If
            End If
            If Not ds Is Nothing Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        '   ddItems.Items.Clear()
                        '   dbac.sb_SelectInAssign(ddItems, "Name", "SaleOrderDetailID", ds.Tables("DcSales"))
                        ' dbac.sb_SelectIn_AddList(ddItems, dtDCret.Rows(intRow)("SOItem_SODetailId"), dtDCret.Rows(intRow)("SOItem_SODetailId_id"))
                       
                        If (hidRightsRate.Value.ToLower = "y") Then
                            txt_Rate.Attributes.Remove("disabled")
                        Else
                            txt_Rate.Attributes.Add("disabled", True)
                        End If
                    Else
                        '   dbac.sb_SelectIn_AddList(ddItems, dtDCret.Rows(intRow)("SOItem_SODetailId"), dtDCret.Rows(intRow)("SOItem_SODetailId_id"))
                    End If
                Else
                    '    dbac.sb_SelectIn_AddList(ddItems, dtDCret.Rows(intRow)("SOItem_SODetailId"), dtDCret.Rows(intRow)("SOItem_SODetailId_id"))
                End If
            Else
                '  dbac.sb_SelectIn_AddList(ddItems, dtDCret.Rows(intRow)("SOItem_SODetailId"), dtDCret.Rows(intRow)("SOItem_SODetailId_id"))
            End If
            If (hidRightsRate.Value.ToLower = "y") Then
                objGridGen.sb_FocusTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
            End If

            If RepNull(dtDCret.Rows(intRow)("SerialNoType")) <> "0" Then
                sb_SerialBeforeRowEdit(intRow)
            End If

            If RepNull(dtDCret.Rows(intRow)("isService")) = 1 Then
                'txt_Qty.Attributes.Add("disabled", True)
            Else
                txt_Qty.Attributes.Add("disabled", False)
                txt_Qty.Attributes.Remove("disabled")
            End If

            Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            pnlSerialNo.Style.Add("Display", "None")
            upnlSerialNo.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessDCSales" + "_" + GID
    End Function
    Sub sb_GridFill() Implements ITIdeaGRIDEvents.GridFill
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboAgainst As DropDownList = CType(Me.ParentObj.FindControl("cboAgainst"), DropDownList)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            sb_hidcoll(GVIdeaGrid, cboAgainst)
            If cboAgainst.SelectedItem.Value = "1" Then
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("txt_SONo", ParentObj, usrctrlSecondLevel)
            End If
            objGridGen.sbSelectMaxUomScale("SessDCSales" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub


    Sub sb_hidcoll(ByVal GVIdeaGrid As GridView, ByVal cboAgainst As DropDownList)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim ddSOItems As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("dd_SOItem_SODetailId"), Usr_Ctrl_SearchListVer2)
        Dim btn_PartNumber As Button
        btn_PartNumber = CType(headerRow.FindControl("btn_PNO"), Button)
        If cboAgainst.SelectedItem.Value = "1" Then
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(2).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(2).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(2).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(4).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(4).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(4).FooterStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(6).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "viscol"
            ddSOItems.Attributes.Add("disabled", True)
            'btn_PartNumber.CssClass = "viscol"
            'btn_PartNumber.Attributes.Add("display", "table-cell")
        Else
            GVIdeaGrid.Columns(1).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(1).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(3).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(6).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(5).HeaderStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).ItemStyle.CssClass = "hiddencol"
            GVIdeaGrid.Columns(5).FooterStyle.CssClass = "hiddencol"
            '  btn_PartNumber.CssClass = "hiddencol"
            'btn_PartNumber.Attributes.Add("display", "none")
            ddSOItems.Attributes.Remove("disabled")
        End If
    End Sub


    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    'SerialNo Handle 
    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID), DataTable)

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
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)

        Try
            HidSerialType.Value = txt_SerialNoType.Value
            pnlHidden.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim intIndex As Integer
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            dtSnoSummary = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)

            If dtSerialNo.Rows.Count > 0 Then
                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(txtitemid.Value) Then
                        dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If

            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()
            'Serial No Summary
            HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID) = dtSnoSummary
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
        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim cboAgainst As DropDownList
        cboAgainst = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If cboAgainst.SelectedItem.Value = 1 Then
                If RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDC.Rows(intRow)("ItemId")) Then
                    If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                        dtSnoSummary.Rows(intIndex).Delete()
                        dtSnoSummary.AcceptChanges()
                    Else
                        If RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDC.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                            dtSnoSummary.AcceptChanges()
                        End If
                    End If
                End If
            Else
                If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("SOItem_SODetailId_id") And RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDC.Rows(intRow)("ItemId")) Then
                    If dtSnoSummary.Rows(intIndex)("VoucherSerialID") = 0 Then
                        dtSnoSummary.Rows(intIndex).Delete()
                        dtSnoSummary.AcceptChanges()
                    Else
                        If RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDC.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                            dtSnoSummary.AcceptChanges()
                        End If
                    End If
                End If
            End If
        Next
        'Serial No Summary
        HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtDCSales = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        Dim HidSoPack As HiddenField = CType(ParentObj.Parent.FindControl("HidSoPack"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim hid_RowStatus As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowStatus"), HiddenField)
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)

        Dim cboAgainst As DropDownList
        cboAgainst = CType(ParentObj.Parent.FindControl("cboAgainst"), DropDownList)

        Dim dblQuantity As Double

        Try


            If cboAgainst.SelectedItem.Value = 1 Then   ' 1= Direct, 2 = Sales Order
                For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                    If dtSNoSummary.Rows(intIndex)("VoucherLineID") = RepNull(dtDCSales.Rows(intRow)("DCSalesDetailId")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCSales.Rows(intRow)("ItemId")) Then
                        dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                    End If
                Next
            Else
                For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                    If dtSNoSummary.Rows(intIndex)("VoucherDetailID") = RepNull(dtDCSales.Rows(intRow)("SOItem_SODetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCSales.Rows(intRow)("ItemId")) Then
                        dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                    End If
                Next
            End If




            dtSerialNo.AcceptChanges()
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                    dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
                    dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
                End If
            Next
            dtSerialNo.AcceptChanges()
            HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo
            HidAllowedSoQty.Value = dblQuantity
            HidSoPack.Value = dtSerialNo.Rows.Count
            HidSerialFlag.Value = "1"
            hid_RowEdit.Value = "1"
            hid_RowStatus.Value = "1"
            upnlSerialNo.Update()
            pnlHidden.Update()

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
            dtSnoSummary = CType(HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessDCSales" + "_" + GID), DataTable)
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
                                ' ''If dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") Then
                                If dtSnoSummary.Rows(intIndexJ)("VoucherDetailID") = dtSerialNo.Rows(intIndex)("VoucherDetailID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") And dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemID") Then
                                    dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo")
                                    dtSnoSummary.Rows(intIndexJ)("Quantity") = dtSerialNo.Rows(intIndex)("Quantity")
                                    dtSnoSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtSerialNo.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            End If
                        End If
                    Next
                Next

                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(dtDC.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item
            HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("serialDCSummDelFlag" + "_" + GID) Is Nothing Then
                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("DT_SalesDCSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_SalesDCSerialNoID" + "_" + GID)
                End If

                Dim strDelF As String = HttpContext.Current.Session("serialDCSummDelFlag" + "_" + GID)
                Dim strDelSummaryFlag() As String = strDelF.Split(",")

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
                                HttpContext.Current.Session("DT_SalesDCSerialNoID" + "_" + GID) = strDelID
                            End If
                            dtSnoSummary.Rows(inti).Delete()
                            dtSnoSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next

                dtSnoSummary.AcceptChanges()
            End If

            HttpContext.Current.Session("serialDCSummDelFlag" + "_" + GID) = Nothing
            HttpContext.Current.Session("DT_SalesDeliverySNoSummary" + "_" + GID) = dtSnoSummary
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
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)

        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo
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
