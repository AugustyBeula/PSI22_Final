Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Xml
Public Class Grid_Invoices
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
    Dim strParam As String = ""
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim cboVoucherType As DropDownList = CType(ParentObj.Parent.FindControl("cboSaleType"), DropDownList)
            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim dt As New DataTable
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            dt = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)
            'Dim DDL_HSN As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_HSN"), Usr_Ctrl_SearchListVer2)
            'DDL_HSN.Attributes.Add("disabled", "true")
            'DDL_HSN.UsrCtrl_AcceptChanges()

            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            txtqty.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            txt_Rate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim txt_IDisPer As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            txt_IDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_SaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            txt_SaleRate.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            Dim txt_CDisPer As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
            txt_CDisPer.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")

            Dim hidOnlineSaleOrderID As HiddenField = CType(ParentObj.Parent.FindControl("hidOnlineSaleOrderID"), HiddenField)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)

            Dim dtInvSNo As DataTable

            If Not HttpContext.Current.Request.QueryString("onlineID") Is Nothing Then
                strParam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidOnlineSaleOrderID.Value, 1)
                strParam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 0)
                ds = dbac.fn_sp_DataSetTblNm("SP_OL_00303_S_OnlSOInv", strParam, "OLSoMasDet")
                If Not ds Is Nothing Then
                    If ds.Tables("OLSoMasDet1").Rows.Count > 0 Then
                        dt = ds.Tables("OLSoMasDet1")
                        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                        HttpContext.Current.Session("SessSI" + "_" + GID) = dt
                        usrctrlSecondLevel.GridViewDataBind("SessSI" + "_" + GID)
                    Else
                        EmptyGridload()
                    End If

                    LoadTaxGrid()
                End If
                btnGridAdd.Style.Add("display", "none")
            End If

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0") Then

                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList
                    Dim strParam As String = ""

                    strParam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                    strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                    astrData.Add(strParam)
                    astrSql.Add("SP_00485_S_Sales")
                    astrNme.Add("SelPI")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then
                        If ds.Tables("SelPI1").Rows.Count > 0 Then
                            dt = ds.Tables("SelPI1")
                            dtInvSNo = ds.Tables("SelPI7")
                            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                            HttpContext.Current.Session("SessSI" + "_" + GID) = dt
                            usrctrlSecondLevel.GridViewDataBind("SessSI" + "_" + GID)
                            If Not dtInvSNo Is Nothing Then
                                If dtInvSNo.Rows.Count > 0 Then
                                    HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID) = dtInvSNo
                                    sb_SerialAfterGridLoad()
                                End If
                            End If
                        Else
                            EmptyGridload()
                        End If

                        'If cboagainst.SelectedValue = "1" Then
                        '    objGridGen.sb_FocusDDL("DDL_PN", ParentObj, usrctrlSecondLevel)
                        'Else
                        '    objGridGen.sb_FocusDDL("DDL_NO", ParentObj, usrctrlSecondLevel)
                        'End If
                    End If

                    Dim intIndex As Integer, bolAllowDelete As Boolean = True
                    If Not ds Is Nothing Then
                        If ds.Tables("SelPI1").Rows.Count > 0 Then
                            For intIndex = 0 To dt.Rows.Count - 1
                                If CInt(ds.Tables("SelPI").Rows(0)("Against")) <> 4 Then
                                    If Not IsDBNull(dt.Rows(intIndex)("AllowDeletion")) Then
                                        If dt.Rows(intIndex)("AllowDeletion") = 1 Then
                                            bolAllowDelete = False
                                            Exit For
                                        Else
                                            bolAllowDelete = True
                                        End If
                                    End If
                                End If
                                'Against Receipt
                                If dt.Rows(intIndex)("ReceiptAllowDeletion") = 1 Then
                                    bolAllowDelete = False
                                    Exit For
                                Else
                                    bolAllowDelete = True
                                End If
                            Next
                        End If
                        If ds.Tables("SelPI").Rows.Count > 0 Then
                            If ds.Tables("SelPI").Rows(0)("IRN") <> "" Then
                                bolAllowDelete = False
                            End If
                        End If
                    End If
                    Dim amdvc As Object
                    amdvc = ParentObj.Parent.FindControl("AMDVC")
                    If bolAllowDelete = False Then
                        Dim btnDelete As HtmlInputButton
                        btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                        cboGSTBillType.Enabled = False
                        btnDelete.Disabled = True
                    End If
                End If
            End If
            'Nathan 31-Jan-2009 Hidden
            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            objGridGen.sbSelectMaxUomScale("SessSI" + "_" + GID, usrctrThirdLevel) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            HideCol()
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Public Sub EmptyGridload()
        usrctrlSecondLevel.bolHeaderFlag = False
        usrctrlSecondLevel.GridView_DataBind()
        usrctrlSecondLevel.GridHeader()
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        GVIdeaGrid.FooterRow.Visible = False
        GVIdeaGrid.Rows(0).Visible = False
    End Sub
    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If cboagainst.SelectedValue = "1" Then
                objGridGen.sb_FocusDDL("DDL_PN", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("DDL_NO", ParentObj, usrctrlSecondLevel)
            End If
            LoadTaxGrid()
            HideCol()
            objGridGen.sbSelectMaxUomScale("SessSI" + "_" + GID, usrctrThirdLevel) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If cboagainst.SelectedValue = "1" Then
                objGridGen.sb_FocusDDL("DDL_PN", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("DDL_NO", ParentObj, usrctrlSecondLevel)
            End If
            LoadTaxGrid()
            HideCol()
            objGridGen.sbSelectMaxUomScale("SessSI" + "_" + GID, usrctrThirdLevel) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialAfterRowEdit(intRow)
            End If

            HideCol()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate

        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If cboagainst.SelectedValue = "1" Then
                objGridGen.sb_FocusDDL("DDL_PN", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("DDL_NO", ParentObj, usrctrlSecondLevel)
            End If
            LoadTaxGrid()
            HideCol()
            objGridGen.sbSelectMaxUomScale("SessSI" + "_" + GID, usrctrThirdLevel) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
            Dim txt_NO As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_NO"), Usr_Ctrl_SearchListVer2)
            Dim txt_Item_DetailId_Id As HiddenField = CType(headerRow.FindControl("txt_Item_DetailId_Id"), HiddenField)
            Dim txtsearchtxt As TextBox = CType(txt_NO.FindControl("txtsearch"), TextBox)
            Dim dtPurBill As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            Dim dr() As DataRow
            Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)

            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If cboagainst.SelectedValue = "1" Then
                    If GVIdeaGrid.Rows(intIndex).Cells(6).Text = txtItemID.Value Then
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
                    If GVIdeaGrid.Rows(intIndex).Cells(4).Text = txt_Item_DetailId_Id.Value Then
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


            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If hidEInvoice.Value = "1" Then
                If Not ID Is Nothing Then
                    If (ID <> "0") Then
                        HttpContext.Current.Session("EinvupdateStatus" + "_" + hidGID.Value) = 1
                    End If
                End If
            End If

            'If cboagainst.SelectedValue = "1" Then
            '    dr = dtPurBill.Select("ItemID=" & txtItemID.Value)
            'Else
            '    'dr = dtPurBill.Select("ItemID=" & txtItemID.Value & " AND NO=" & txtsearchtxt.Text)
            '    dr = dtPurBill.Select("Item_DetailId_id=" & txt_Item_DetailId_Id.Value)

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
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim dt As DataTable
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dt = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim lbex As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
        Dim pnlItemGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlItemGrid"), UpdatePanel)
        Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)

        If ddagainst.SelectedValue = 2 Then
            If dt.Rows(intRow)("Completed") = 2 Then
                Dim lblmsgdisplay As Label = CType(ParentObj.Parent.FindControl("lblmsgdisplay"), Label)
                Dim strNo() As String = dt.Rows(intRow)("no").ToString.Split("/")
                Cancel = False
                lblmsgdisplay.Text = " SO No " & strNo(0) & " : " & "was Short Closed "
                pnlItemGrid.Update()
                Exit Sub
            End If
        End If

        If Not IsDBNull(dt.Rows(intRow)("AllowDeletion")) Then
            If dt.Rows(intRow)("AllowDeletion") = 0 Then
                Cancel = True
                If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                    sb_SerialBeforeRowDelete(intRow)
                End If
            Else
                If dt.Rows(intRow)("AllowDeletion") = 1 Then
                    Cancel = False
                    Dim inti As Int16
                    For inti = 0 To dt.Rows.Count - 1
                        If dt.Rows(intRow)("AllowDeletion") = 1 Then
                            lbex.Text = dt.Rows(intRow)("PartNumber") & " : " & "Cannot be deleted, already referred"
                        End If
                    Next
                End If
            End If
        End If
        Dim ID As String = HttpContext.Current.Request.QueryString("ID")
        If hidEInvoice.Value = "1" Then
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    HttpContext.Current.Session("EinvupdateStatus" + "_" + hidGID.Value) = 1
                End If
            End If
        End If
       
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try

            ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Cancel = True

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim qtyover As HiddenField = CType(ParentObj.Parent.FindControl("hidqtyoverride"), HiddenField)
            Dim txt_Qty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)



            If qtyover.Value = "0" Then
                objGridGen.sb_CssTxt("txt_Rate", ParentObj, usrctrlSecondLevel)
                objGridGen.sb_CssTxt("txt_Qty", ParentObj, usrctrlSecondLevel)
                objGridGen.sb_CssTxt("txt_IDisPer", ParentObj, usrctrlSecondLevel)
                objGridGen.sb_CssTxt("txt_CDisPer", ParentObj, usrctrlSecondLevel)
                objGridGen.sb_CssTxt("txt_SaleRate", ParentObj, usrctrlSecondLevel)
                objGridGen.sb_CssTxt("txt_FixedRate", ParentObj, usrctrlSecondLevel)
            End If

            Dim dtAdhocID As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)


            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim txtSaleRate As TextBox = CType(headerRow.FindControl("txt_SaleRate"), TextBox)
            Dim txtFixedRate As TextBox = CType(headerRow.FindControl("txt_FixedRate"), TextBox)
            Dim txtidisc As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
            Dim txtcdisc As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)

            Dim hidreateoverride As HiddenField = CType(ParentObj.Parent.FindControl("hidreateoverride"), HiddenField)
            If hidreateoverride.Value = "0" Then
                txt_Rate.Attributes.Add("disabled", True)
                txtSaleRate.Attributes.Add("disabled", True)
                txtFixedRate.Attributes.Add("disabled", True)
                txtidisc.Attributes.Add("disabled", True)
                txtcdisc.Attributes.Add("disabled", True)
            End If
            Dim dtInv As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim dt As New DataTable

            Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If ddagainst.SelectedValue = "4" Then

                txt_Qty.Attributes.Add("disabled", True)
            ElseIf ddagainst.SelectedValue = "3" Then
                Dim strparam As String, ds As DataSet
                Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)

                If Not dtInv.Rows(intRow)("No").ToString.IndexOf("/") = -1 Then
                    Dim stryearpo() As String
                    stryearpo = dtInv.Rows(intRow)("No").ToString.Split("/")
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                Else
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtInv.Rows(intRow)("No"), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If

                Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0)

                ds = dbac.fn_sp_DataSetTblNm("sp_00486_S_DCSalesItems", strparam, "DCS")

                'If Not ds Is Nothing Then
                '    dt = ds.Tables("DCS")

                '    If dt.Rows.Count > 0 And dt.Rows.Count = dtInv.Rows.Count Then
                '        dbac.sb_SelectInAssign(ddItems, "ItemCode", "DCSaleDetailID", dt)
                '    Else
                '        ddItems.Items.Clear()
                '        dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                '    End If
                '    ddItems.Attributes.Add("disabled", True)
                'Else
                '    ddItems.Items.Clear()
                '    dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                '    ddItems.Attributes.Add("disabled", True)
                'End If


            ElseIf ddagainst.SelectedValue = "2" Then

                Dim strparam As String, ds As DataSet
                Dim hid_SupplierID As HiddenField = CType(ParentObj.Parent.FindControl("hidcustomerid"), HiddenField)




                If Not dtInv.Rows(intRow)("No").ToString.IndexOf("/") = -1 Then
                    Dim stryearpo() As String
                    stryearpo = dtInv.Rows(intRow)("No").ToString.Split("/")
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, stryearpo(0), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, stryearpo(1), 1)
                Else
                    strparam = dbac.fn_concat("no", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, dtInv.Rows(intRow)("No"), 1)
                    strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                End If

                Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
                strparam &= dbac.fn_concat("CustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hid_SupplierID.Value, 1)
                strparam &= dbac.fn_concat("CurrentSaleID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidin.Value, 0)

                ds = dbac.fn_sp_DataSetTblNm("sp_00492_S_SalesOrderItems", strparam, "DCS")
                dt = ds.Tables("DCS")

                'If Not ds Is Nothing Then
                '    dt = ds.Tables("DCS")

                '    If dt.Rows.Count > 0 And dt.Rows.Count = dtInv.Rows.Count Then
                '        dbac.sb_SelectInAssign(ddItems, "ItemCode", "SaleOrderDetailID", dt)
                '    Else
                '        ddItems.Items.Clear()
                '        dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))

                '    End If
                '    ddItems.Attributes.Add("disabled", True)
                'Else
                '    ddItems.Items.Clear()
                '    dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                'End If

            ElseIf ddagainst.SelectedValue = "1" Then

                'dtInv.Rows(intRow)("Item_DetailID_id") = dtInv.Rows(intRow)("ItemID") & ",0"
                'dtInv.Rows(intRow)("Item_DetailID_id") = dtInv.Rows(intRow)("ItemID")
                dtInv.Rows(intRow)("Item_DetailID_id") = dtInv.Rows(intRow)("Item_DetailID_id")
                dtInv.Rows(intRow)("No") = 0
                dtInv.Rows(intRow)("ID") = 0
                dtInv.AcceptChanges()
                HttpContext.Current.Session("SessSI" + "_" + GID) = dtInv ''----FOR SESSION HANDLING- 'Sabari-5-july-24

                'ddItems.Items.Clear()
                'dbac.sb_SelectIn_AddList(ddItems, dtInv.Rows(intRow)("Item_DetailId"), dtInv.Rows(intRow)("Item_DetailId_id"))
                'ddItems.Attributes.Add("disabled", True)

            End If

            If ddagainst.SelectedValue = 2 Then
                If dtAdhocID.Rows(intRow)("Completed") = 2 Then
                    Dim lblmsgdisplay As Label = CType(ParentObj.Parent.FindControl("lblmsgdisplay"), Label)
                    Dim pnlItemGrid As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlItemGrid"), UpdatePanel)
                    Dim strNo() As String = dtAdhocID.Rows(intRow)("no").ToString.Split("/")
                    Cancel = False
                    lblmsgdisplay.Text = " SO No " & strNo(0) & " : " & "was Short Closed "
                    pnlItemGrid.Update()
                    Exit Sub
                End If
            End If

            If RepNull(dtInv.Rows(intRow)("SerialNoType")) <> "0" Then
                sb_SerialBeforeRowEdit(intRow)
            End If

            'If RepNull(dtInv.Rows(intRow)("isService")) = 1 Then
            '    txt_Qty.Attributes.Add("disabled", True)
            'Else
            If ddagainst.SelectedValue = "4" Then
                txt_Qty.Attributes.Add("disabled", True)

            Else
                txt_Qty.Attributes.Add("disabled", False)
            End If

            txt_Qty.Attributes.Remove("disabled")
            'End If

            Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)

            pnlSerialNo.Style.Add("Display", "None")
            upnlSerialNo.Update()


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        If txt_SerialNoType.Value <> 0 Then
            sb_SerialBeforeRowUpdate(intRow)
        End If
        Cancel = True

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value

        Dim ID As String = HttpContext.Current.Request.QueryString("ID")
        Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)
        If hidEInvoice.Value = "1" Then
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    HttpContext.Current.Session("EinvupdateStatus" + "_" + hidGID.Value) = 1
                End If
            End If
        End If

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try

            sb_SerialControlClear()
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If cboagainst.SelectedValue = "1" Then
                objGridGen.sb_FocusDDL("DDL_PN", ParentObj, usrctrlSecondLevel)
            Else
                objGridGen.sb_FocusDDL("DDL_NO", ParentObj, usrctrlSecondLevel)
            End If
            LoadServiceTaxPercent()

            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            If cboagainst.SelectedValue = "4" Then
                btnGridAdd.Visible = False
            End If
            objGridGen.sbSelectMaxUomScale("SessSI" + "_" + GID, usrctrThirdLevel) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessSI" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)

    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
        If cboagainst.SelectedValue = "1" Then
            objGridGen.sb_FocusDDL("DDL_PN", ParentObj, usrctrlSecondLevel)
        Else
            objGridGen.sb_FocusDDL("DDL_NO", ParentObj, usrctrlSecondLevel)
        End If
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSI" + "_" + GID, usrctrThirdLevel) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        HideCol()
        FillLaborCharge()
        LoadTaxGrid()
        
    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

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
    Public Sub CalculateTotals()
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Try
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim hidGrandTotalAmount As HiddenField = CType(ParentObj.Parent.FindControl("hidGrandTotalAmount"), HiddenField)
            Dim lblGrandTotalAmount As Label = CType(ParentObj.Parent.FindControl("lblGrandTotalAmount"), Label)
            Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
            Dim intSameState As Integer

            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If

            LoadServiceTaxPercent()
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim dbltotothamt As Double, totalamt As Double, totaltaxamt As Double, j As Integer
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), System.Data.DataTable)
            Dim Dvaq() As Data.DataRow
            Dim dblTaxOtherCharge As Double = 0

            If Not HttpContext.Current.Session("SessSI" + "_" + GID) Is Nothing Then
                Dvaq = dt.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")

                For j = 0 To Dvaq.Length - 1
                    totalamt += Dvaq(j)("Amount")
                Next
            End If

            Dim dttax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            If Not HttpContext.Current.Session("InvTax" + "_" + GID) Is Nothing Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24

                Dvaq = dttax.Select("ICURRENT_AMD='I' OR ICURRENT_AMD='U' OR ICURRENT_AMD='N'")
                For j = 0 To Dvaq.Length - 1
                    If intSameState = 1 Then
                        'totalamt += Dvaq(j)("Ass.Value")
                        totaltaxamt += Dvaq(j)("Amount")
                    Else
                        If (Dvaq(j)("TaxTypeID") <> 3) Then
                            'totalamt += Dvaq(j)("Ass.Value")
                        End If
                        totaltaxamt += Dvaq(j)("Amount")
                    End If

                Next
            End If


            Dim dtother As System.Data.DataTable

            dtother = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24


            Dim intj As Integer

            If (Not HttpContext.Current.Session("DT_OthCharge" + "_" + GID) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dvaq = dtother.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    Dim strTaxableID() As String = Dvaq(intj)("OtherCharges_Id").ToString.Split("/")
                    If strTaxableID(1) = 1 Then
                        dblTaxOtherCharge += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    Else
                        dbltotothamt += Format(CDbl(Dvaq(intj)("OtherAmount")), "F")
                    End If

                    'For intj = 0 To Dvaq.Length - 1
                    '    dbltotothamt += CDbl(Dvaq(intj)("OtherAmount"))
                Next
            End If


            Dim dtlcg As System.Data.DataTable

            dtlcg = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), System.Data.DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalSBCTaxAmt As Decimal, totalKKCTaxAmt As Decimal

            If (Not HttpContext.Current.Session("InvLabChg" + "_" + GID) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dvaq = dtlcg.Select("ICURRENT_AMD<>'D' AND ICURRENT_AMD<>'X'")
                For intj = 0 To Dvaq.Length - 1
                    totalSeramt += CDbl(Dvaq(intj)("Amount_Item"))
                    totalSerTaxAmt += CDbl(Dvaq(intj)("Amount_Tax"))
                    totalSBCTaxAmt += CDbl(Dvaq(intj)("SwachhB_Cess_Amount"))
                    totalKKCTaxAmt += CDbl(Dvaq(intj)("Krishi_Kalyan_Cess_Amount"))
                Next
                Dim lblLabour As Label = CType(ParentObj.Parent.FindControl("lblLabour"), Label)
                Dim pnllblLabour As UpdatePanel = CType(ParentObj.Parent.FindControl("pnllblLabour"), UpdatePanel)

                If Dvaq.Length > 0 Then
                    lblLabour.Style.Add("display", "table-cell")
                Else
                    lblLabour.Style.Add("display", "none")
                End If

                pnllblLabour.Update()
            End If


            Dim pnlGridTotal As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGridTotal"), UpdatePanel)
            Dim gvtotal As GridView = CType(ParentObj.Parent.FindControl("gvtotal"), GridView)

            Dim dttot As New DataTable()
            Dim drtot As DataRow
            Dim Description As New DataColumn("Description")
            Dim Amount As New DataColumn("Amount")

            dttot.Columns.Add(Description)
            dttot.Columns.Add(Amount)

            drtot = dttot.NewRow
            drtot("Description") = "Total Amount"
            drtot("Amount") = Format(totalamt, "F")
            dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Tax Amount"
            'drtot("Amount") = Format(totaltaxamt, "F")
            'dttot.Rows.Add(drtot)

            'drtot = dttot.NewRow
            'drtot("Description") = "Total Other Amount"
            'drtot("Amount") = Format(dbltotothamt, "F")
            'dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Taxable Other Amount"
            drtot("Amount") = Format(dblTaxOtherCharge, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Tax Amount"
            drtot("Amount") = Format(totaltaxamt, "F")
            dttot.Rows.Add(drtot)

            drtot = dttot.NewRow
            drtot("Description") = "Total Non Taxable Other Amount"
            drtot("Amount") = Format(dbltotothamt, "F")
            dttot.Rows.Add(drtot)

            Dim ddagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
            If ddagainst.SelectedValue = "4" Or ddagainst.SelectedValue = "1" Or ddagainst.SelectedValue = "5" Then
                drtot = dttot.NewRow
                drtot("Description") = "Total Labour Charges"
                drtot("Amount") = Format(totalSeramt, "F")
                dttot.Rows.Add(drtot)

                Dim hidservicetaxyesno As HiddenField = CType(ParentObj.Parent.FindControl("hidservicetaxyesno"), HiddenField)

                If hidservicetaxyesno.Value = "yes" Then
                    drtot = dttot.NewRow
                    drtot("Description") = "Total Service Tax Amount"
                    drtot("Amount") = Format(totalSerTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total SwachhBCess Tax Amount"
                    drtot("Amount") = Format(totalSBCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                    drtot = dttot.NewRow
                    drtot("Description") = "Total KrishiKCess Tax Amount"
                    drtot("Amount") = Format(totalKKCTaxAmt, "F")
                    dttot.Rows.Add(drtot)
                End If
            End If

            Dim dbltamt As Double = 0
            dbltamt = Math.Round(dbltotothamt, 2) + Math.Round(totaltaxamt, 2) + Math.Round(totalamt, 2) + Math.Round(totalSeramt, 2) + Math.Round(totalSerTaxAmt, 2) + Math.Round(totalSBCTaxAmt, 2) + Math.Round(totalKKCTaxAmt, 2) + Math.Round(dblTaxOtherCharge, 2)

            drtot = dttot.NewRow
            drtot("Description") = "Sub Total Amount"
            drtot("Amount") = Format(dbltamt, "F")
            dttot.Rows.Add(drtot)
            Dim tot As Decimal = Format(dbltamt, "F")
            drtot = dttot.NewRow
            drtot("Description") = "Round Off"
            Dim strTot As String = CStr(tot)
            Dim strTotSplit() As String = strTot.Split(".")
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot) - (tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot) - (tot), "F")
                End If
            Else
                drtot("Amount") = 0
            End If
            dttot.Rows.Add(drtot)
            drtot = dttot.NewRow
            drtot("Description") = "Grand Total Amount"
            If strTotSplit.Length > 1 Then
                If CDbl(strTotSplit(1)) >= 50 Then
                    drtot("Amount") = Format(Math.Ceiling(tot), "F")
                Else
                    drtot("Amount") = Format(Math.Floor(tot), "F")
                End If
            Else
                drtot("Amount") = Format(tot, "F")
            End If

            hidGrandTotalAmount.Value = drtot("Amount")
            lblGrandTotalAmount.Text = hidGrandTotalAmount.Value
            pnlHidden.Update()

            dttot.Rows.Add(drtot)
            dttot.AcceptChanges()
            gvtotal.DataSource = dttot
            gvtotal.DataBind()
            pnlGridTotal.Update()

        Catch ex As Exception
            CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Public Sub LoadServiceTaxPercent()
        Try
            Dim sp As HiddenField = CType(ParentObj.Parent.FindControl("hidservicetaxpercent"), HiddenField)
            Dim obj As Object, FLEVEL As Object
            FLEVEL = ParentObj.Parent.FindControl("FOURTHLEVEL")
            obj = FLEVEL.FindControl("SECONDLEVEL")
            Dim GVIdeaGrid2 As GridView
            GVIdeaGrid2 = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            If Not GVIdeaGrid2.HeaderRow Is Nothing Then
                Dim headerRow2 As GridViewRow = GVIdeaGrid2.HeaderRow
                'Dim lblsp As Label = headerRow2.Cells(4).Controls(0)
                'Nathan 3-Mar-2009
                'lblsp.Text = "Service Tax @ " & sp.Value & "%"
            End If
        Catch ex As Exception
        End Try
    End Sub
    Public Sub FillLaborCharge()
        Try
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVLabor As GridView = CType(ParentObj.Parent.FindControl("gvLabour"), GridView)
            Dim pnlLabour As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlLabour"), UpdatePanel)
            Dim dtlcg As System.Data.DataTable
            dtlcg = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), System.Data.DataTable)
            Dim totalSeramt As Decimal, totalSerTaxAmt As Decimal, totalamt As Decimal, totalSBAmt As Decimal, totalKKCTaxAmt As Decimal, intj As Integer

            If (Not HttpContext.Current.Session("InvLabChg" + "_" + GID) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                For intj = 0 To dtlcg.Rows.Count - 1
                    totalSeramt += CDec(dtlcg.Rows(intj)("Amount_Item"))
                    totalSerTaxAmt += CDec(dtlcg.Rows(intj)("Amount_Tax"))
                    totalSBAmt += CDec(dtlcg.Rows(intj)("SwachhB_Cess_Amount"))
                    totalKKCTaxAmt += CDec(dtlcg.Rows(intj)("Krishi_Kalyan_Cess_Amount"))
                    totalamt += CDec(dtlcg.Rows(intj)("Amount"))
                Next
            End If
            Dim hidin As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)
            If hidin.Value <> "0" Then
                If (Not HttpContext.Current.Session("InvLabChg" + "_" + GID) Is Nothing) Then ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                    For intj = 0 To dtlcg.Rows.Count - 1
                        dtlcg.Rows(intj)("SNO") = intj + 1
                    Next
                End If
                dtlcg.AcceptChanges()
                HttpContext.Current.Session("InvLabChg" + "_" + GID) = dtlcg ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            End If
            GVLabor.Columns(3).FooterText = "Total"
            GVLabor.Columns(4).FooterText = Format(totalSeramt, "F")
            If GVLabor.Columns(6).Visible = True Then
                GVLabor.Columns(6).FooterText = Format(totalSerTaxAmt, "F")
            End If
            If GVLabor.Columns(8).Visible = True Then
                GVLabor.Columns(8).FooterText = Format(totalSBAmt, "F")
            End If
            If GVLabor.Columns(10).Visible = True Then
                GVLabor.Columns(10).FooterText = Format(totalKKCTaxAmt, "F")
            End If
            GVLabor.Columns(11).FooterText = Format(totalamt, "F")
            GVLabor.DataSource = CType(HttpContext.Current.Session("InvLabChg" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            GVLabor.DataBind()
            pnlLabour.Update()

        Catch ex As Exception
        End Try
    End Sub
    Sub LoadTaxGrid()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtPurBill As New DataTable
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            dtPurBill = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)

            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer

            Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)

            Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim dt As New DataTable
            Dim dtSess As New DataTable
            Dim dr As DataRow
            Dim intcnt As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            dt.Columns.Add("TaxType", GetType(String))
            dt.Columns.Add("%", GetType(Decimal))
            dt.Columns.Add("Ass.Value", GetType(Decimal))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("TaxID", GetType(Integer))
            dt.Columns.Add("TaxTypeID", GetType(Integer))
            dt.Columns.Add("SaleTaxID", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))

            If cboGSTBillType.SelectedValue = 1 Or cboGSTBillType.SelectedValue = 3 Or cboGSTBillType.SelectedValue = 5 Then
                If hidpb.Value <> "0" Then

                    If chkGST.Checked = True Then

                        If cboGSTBillType.SelectedValue = 1 Then
                            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                                intSameState = 2
                            Else
                                intSameState = 1
                            End If
                        Else
                            intSameState = 1
                        End If


                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                        For intcnt = 0 To Dv.Length - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            End If
                        Next

                        If Not dtOtherChgTax Is Nothing Then
                            Dim DvOther() As Data.DataRow
                            DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                            For intcnt = 0 To DvOther.Length - 1
                                Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                If strTaxID(0) <> "-1" Then
                                    If strTaxID(0) <> "" Then
                                        If Col.Contains(CStr(strTaxID(0))) = False Then
                                            Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        Else
                                            Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                            Dim strSplit As String() = strItem.Split("~")
                                            decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                            decAmt = Math.Round(CDbl(decAmt), 2)
                                            Col.Remove(CStr(strTaxID(0)))
                                            Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                        End If
                                    End If
                                End If
                            Next
                        End If

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                        Dim intj As Integer
                        If Not dtPurBillTax Is Nothing Then

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 And intSameState = 1 Then
                                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                        Dim strSplit As String() = strItem.Split("~")
                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        If intSameState = 1 Then
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                        Else
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                        End If
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.AcceptChanges()
                                    ElseIf (dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 3) And intSameState = 2 Then
                                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                        Dim strSplit As String() = strItem.Split("~")
                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        If intSameState = 1 Then
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                        Else
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                        End If
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                End If

                            Next

                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow

                                If intSameState = 1 Then
                                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND TaxTypeId=1")
                                Else
                                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND (Taxtypeid=2 or Taxtypeid =3)")
                                End If

                                For intcnt1 = 1 To intSameState
                                    If DvTaxAdd.Length = 0 Then
                                        dr = dtPurBillTax.NewRow
                                        'dr("%") = CDec(strSplit(1).ToString)
                                        dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        'dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        'dr("TaxID") = CInt(strSplit(2).ToString) 
                                        If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                            dr("%") = CDec(strSplit(1).ToString)
                                            dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                        Else
                                            dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                                            dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                            If intcnt1 = 1 Then
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                            Else
                                                dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                                dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                            End If
                                        End If
                                        dr("SaleTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                Next
                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                        Else
                            taxLoadtext()
                        End If
                    Else
                        If chkvat.Checked = True Then

                            Dim Dv() As Data.DataRow
                            Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                            For intcnt = 0 To Dv.Length - 1
                                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                    If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                        Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    Else
                                        Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                        Dim strSplit As String() = strItem.Split("~")
                                        decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                        Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                        Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                    End If
                                End If
                            Next

                            If Not dtOtherChgTax Is Nothing Then
                                Dim DvOther() As Data.DataRow
                                DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                For intcnt = 0 To DvOther.Length - 1
                                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                    If strTaxID(0) <> "-1" Then
                                        If strTaxID(0) <> "" Then
                                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            Else
                                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                                Dim strSplit As String() = strItem.Split("~")
                                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                                decAmt = Math.Round(CDbl(decAmt), 2)
                                                Col.Remove(CStr(strTaxID(0)))
                                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                                            End If
                                        End If
                                    End If
                                Next
                            End If

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                            Dim intj As Integer
                            If Not dtPurBillTax Is Nothing Then

                                'For intj = 0 To dtPurBillTax.Rows.Count - 1
                                '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                '        dtPurBillTax.AcceptChanges()
                                '    Else
                                '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                '        Dim strSplit As String() = strItem.Split("~")
                                '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                '        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                '        dtPurBillTax.AcceptChanges()
                                '    End If

                                'Next

                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    Else
                                        If dtPurBillTax.Rows(intj)("TaxTypeID") = 4 Then
                                            Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                            Dim strSplit As String() = strItem.Split("~")
                                            dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                            dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                            dtPurBillTax.AcceptChanges()

                                        Else
                                            dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                            dtPurBillTax.AcceptChanges()
                                        End If
                                    End If

                                Next


                                For intcnt = 1 To Col.Count

                                    Dim strItem As String = Col.Item(intcnt).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    Dim DvTaxAdd() As Data.DataRow


                                    DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "And TaxTypeid =4")

                                    If DvTaxAdd.Length = 0 Then
                                        dr = dtPurBillTax.NewRow
                                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                        dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dr("TaxID") = CInt(strSplit(2).ToString)
                                        dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                        dr("SaleTaxID") = 0
                                        dr("ICURRENT_AMD") = "I"
                                        dtPurBillTax.Rows.Add(dr)
                                        dtPurBillTax.AcceptChanges()
                                    End If

                                Next

                                dt = dtPurBillTax
                                HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                            Else
                                taxLoadtext()
                            End If

                        Else

                            If cbovat.SelectedValue <> "-1" Then

                                Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                                Dim intj As Integer
                                If Not dtPurBillTax Is Nothing Then


                                    For intj = 0 To dtPurBillTax.Rows.Count - 1
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    Next

                                    Dim Dv() As DataRow
                                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

                                    For intcnt = 0 To Dv.Length - 1
                                        If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                            decAmt = decAmt + Dv(intcnt)("Amount")
                                        End If
                                    Next

                                    'Other Charges Grid
                                    If Not dtOtherChgTax Is Nothing Then
                                        Dim DvOther() As Data.DataRow
                                        DvOther = dbac.fn_UpdateDetail_Dt_DX(dtOtherChgTax)
                                        For intcnt = 0 To DvOther.Length - 1
                                            Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                                            If strTaxID(0) <> "-1" Then
                                                If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                                    decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                                End If
                                            End If
                                        Next
                                    End If


                                    dr = dtPurBillTax.NewRow
                                    Dim ds As New DataSet
                                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                    dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                    dr("Amount") = Format(Math.Round(((decAmt / 100) * dr("%")), 2), "F")
                                    dr("TaxID") = cbovat.SelectedValue
                                    dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                    dr("SaleTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                    HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                                    dt = dtPurBillTax
                                Else
                                    taxLoadtext()
                                End If
                            End If
                        End If
                    End If


                Else
                    taxLoadtext()
                    dt = HttpContext.Current.Session("InvTax" + "_" + GID) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                End If

                Dim DVFin As DataView
                DVFin = dt.DefaultView
                DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
                Dim upnltaxsum As UpdatePanel = CType(ParentObj.Parent.FindControl("upnltaxsum"), UpdatePanel)
                Dim pnltaxsum As Panel = CType(ParentObj.Parent.FindControl("pnltaxsum"), Panel)
                'Redesigned pages (e.g. TN_InvoiceV1) dropped the pnltaxsum/upnltaxsum
                'toggle heading in favour of a static Tax Summary card, so guard for Nothing.
                If pnltaxsum IsNot Nothing Then
                    If DVFin.Count > 0 Then
                        pnltaxsum.Style.Add("display", "table-cell")
                    Else
                        pnltaxsum.Style.Add("display", "none")
                    End If
                    If upnltaxsum IsNot Nothing Then upnltaxsum.Update()
                End If
                gvtax.DataSource = DVFin
                gvtax.DataBind()
                pnltax.Update()
            End If
            CalculateTotals()
        Catch ex As Exception
            CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Sub LoadTaxGrid_Old()
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dtPurBill As New DataTable
            Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
            Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
            dtPurBill = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
            Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
            Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
            Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)

            Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
            Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
            Dim intSameState As Integer

            Dim dt As New DataTable
            Dim dtSess As New DataTable
            Dim dr As DataRow
            Dim intcnt As Int16 = 0
            Dim decAmt As Decimal
            Dim Col As New Collection

            dt.Columns.Add("TaxType", GetType(String))
            dt.Columns.Add("%", GetType(Decimal))
            dt.Columns.Add("Ass.Value", GetType(Decimal))
            dt.Columns.Add("Amount", GetType(Decimal))
            dt.Columns.Add("TaxID", GetType(Integer))
            dt.Columns.Add("TaxTypeID", GetType(Integer))
            dt.Columns.Add("SaleTaxID", GetType(Integer))
            dt.Columns.Add("ICURRENT_AMD", GetType(Char))

            If hidpb.Value <> "0" Then

                If chkGST.Checked = True Then

                    If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                        intSameState = 2
                    Else
                        intSameState = 1
                    End If

                    Dim Dv() As Data.DataRow
                    Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                    For intcnt = 0 To Dv.Length - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                            If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            Else
                                Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                            End If
                        End If
                    Next

                    Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable)
                    Dim intj As Integer
                    If Not dtPurBillTax Is Nothing Then

                        For intj = 0 To dtPurBillTax.Rows.Count - 1
                            If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                dtPurBillTax.AcceptChanges()
                            Else
                                If dtPurBillTax.Rows(intj)("TaxTypeID") = 1 And intSameState = 1 Then
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    If intSameState = 1 Then
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                    Else
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    End If
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                ElseIf (dtPurBillTax.Rows(intj)("TaxTypeID") = 2 Or dtPurBillTax.Rows(intj)("TaxTypeID") = 3) And intSameState = 2 Then
                                    Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                    Dim strSplit As String() = strItem.Split("~")
                                    dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    If intSameState = 1 Then
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString))), 2), "F")
                                    Else
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                    End If
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                End If
                            End If

                        Next

                        For intcnt = 1 To Col.Count

                            Dim strItem As String = Col.Item(intcnt).ToString
                            Dim strSplit As String() = strItem.Split("~")
                            Dim DvTaxAdd() As Data.DataRow

                            If intSameState = 1 Then
                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND TaxTypeId=1")
                            Else
                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "AND (Taxtypeid=2 or Taxtypeid =3)")
                            End If

                            For intcnt1 = 1 To intSameState
                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    'dr("%") = CDec(strSplit(1).ToString)
                                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    'dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    'dr("TaxID") = CInt(strSplit(2).ToString) 
                                    If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                                        dr("%") = CDec(strSplit(1).ToString)
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                                    Else
                                        dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                                        If intcnt1 = 1 Then
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                                        Else
                                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                                        End If
                                    End If
                                    dr("SaleTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If
                            Next
                        Next

                        dt = dtPurBillTax
                        HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax
                    Else
                        taxLoadtext()
                    End If
                Else
                    If chkvat.Checked = True Then

                        Dim Dv() As Data.DataRow
                        Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")
                        For intcnt = 0 To Dv.Length - 1
                            If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                                If Col.Contains(CStr(Dv(intcnt)("TaxID"))) = False Then
                                    Col.Add(Dv(intcnt)("Amount") & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                Else
                                    Dim strItem As String = Col.Item(CStr(Dv(intcnt)("TaxID")))
                                    Dim strSplit As String() = strItem.Split("~")
                                    decAmt = Dv(intcnt)("Amount") + CDec(strSplit(0).ToString)
                                    Col.Remove(CStr(Dv(intcnt)("TaxID")))
                                    Col.Add(decAmt & "~" & Dv(intcnt)("TaxPercent") & "~" & Dv(intcnt)("TaxID"), CStr(Dv(intcnt)("TaxID")))
                                End If
                            End If
                        Next

                        Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable)
                        Dim intj As Integer
                        If Not dtPurBillTax Is Nothing Then

                            'For intj = 0 To dtPurBillTax.Rows.Count - 1
                            '    If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                            '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                            '        dtPurBillTax.AcceptChanges()
                            '    Else
                            '        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                            '        Dim strSplit As String() = strItem.Split("~")
                            '        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                            '        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                            '        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                            '        dtPurBillTax.AcceptChanges()
                            '    End If

                            'Next

                            For intj = 0 To dtPurBillTax.Rows.Count - 1
                                If Col.Contains(CStr(dtPurBillTax.Rows(intj)("TaxID"))) = False Then
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Else
                                    If dtPurBillTax.Rows(intj)("TaxTypeID") = 4 Then
                                        Dim strItem As String = Col.Item(CStr(dtPurBillTax.Rows(intj)("TaxID"))).ToString
                                        Dim strSplit As String() = strItem.Split("~")
                                        dtPurBillTax.Rows(intj)("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                        dtPurBillTax.Rows(intj)("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "U"
                                        dtPurBillTax.AcceptChanges()

                                    Else
                                        dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                        dtPurBillTax.AcceptChanges()
                                    End If
                                End If

                            Next


                            For intcnt = 1 To Col.Count

                                Dim strItem As String = Col.Item(intcnt).ToString
                                Dim strSplit As String() = strItem.Split("~")
                                Dim DvTaxAdd() As Data.DataRow


                                DvTaxAdd = dtPurBillTax.Select("TaxID=" & CInt(strSplit(2).ToString) & "And TaxTypeid =4")

                                If DvTaxAdd.Length = 0 Then
                                    dr = dtPurBillTax.NewRow
                                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                                    dr("TaxID") = CInt(strSplit(2).ToString)
                                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                                    dr("SaleTaxID") = 0
                                    dr("ICURRENT_AMD") = "I"
                                    dtPurBillTax.Rows.Add(dr)
                                    dtPurBillTax.AcceptChanges()
                                End If

                            Next

                            dt = dtPurBillTax
                            HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax
                        Else
                            taxLoadtext()
                        End If

                    Else

                        If cbovat.SelectedValue <> "-1" Then

                            Dim dtPurBillTax As DataTable = CType(HttpContext.Current.Session("InvTax" + "_" + GID), DataTable)
                            Dim intj As Integer
                            If Not dtPurBillTax Is Nothing Then


                                For intj = 0 To dtPurBillTax.Rows.Count - 1
                                    dtPurBillTax.Rows(intj)("ICURRENT_AMD") = "D"
                                    dtPurBillTax.AcceptChanges()
                                Next

                                Dim Dv() As DataRow
                                Dv = dtPurBill.Select("ICURRENT_AMD<>'D'")

                                For intcnt = 0 To Dv.Length - 1
                                    If Not IsDBNull(Dv(intcnt)("Amount")) Then
                                        decAmt = decAmt + Dv(intcnt)("Amount")
                                    End If
                                Next


                                dr = dtPurBillTax.NewRow
                                Dim ds As New DataSet
                                Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                                ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                                dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                                dr("Ass.Value") = Format(Math.Round(decAmt, 2), "F")
                                dr("Amount") = Format(Math.Round(((decAmt / 100) * dr("%")), 2), "F")
                                dr("TaxID") = cbovat.SelectedValue
                                dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                                dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                                dr("SaleTaxID") = 0
                                dr("ICURRENT_AMD") = "I"
                                dtPurBillTax.Rows.Add(dr)
                                dtPurBillTax.AcceptChanges()
                                HttpContext.Current.Session("InvTax" + "_" + GID) = dtPurBillTax
                                dt = dtPurBillTax
                            Else
                                taxLoadtext()
                            End If
                        End If
                    End If
                End If


            Else
                taxLoadtext()
                dt = HttpContext.Current.Session("InvTax" + "_" + GID)
            End If

            Dim DVFin As DataView
            DVFin = dt.DefaultView
            DVFin.RowFilter = "ICURRENT_AMD='I' OR ICURRENT_AMD='U'"
            Dim upnltaxsum As UpdatePanel = CType(ParentObj.Parent.FindControl("upnltaxsum"), UpdatePanel)
            Dim pnltaxsum As Panel = CType(ParentObj.Parent.FindControl("pnltaxsum"), Panel)
            'Guard for redesigned pages that dropped the pnltaxsum/upnltaxsum toggle heading.
            If pnltaxsum IsNot Nothing Then
                If DVFin.Count > 0 Then
                    pnltaxsum.Style.Add("display", "table-cell")
                Else
                    pnltaxsum.Style.Add("display", "none")
                End If
                If upnltaxsum IsNot Nothing Then upnltaxsum.Update()
            End If
            gvtax.DataSource = DVFin
            gvtax.DataBind()
            pnltax.Update()
            CalculateTotals()
        Catch ex As Exception
            CType(ParentObj.Parent.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Public Sub taxLoadtext()
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtPurBill As New DataTable
        Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
        Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
        dtPurBill = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
        Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
        Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)

        Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
        Dim cboGSTBillType As DropDownList = CType(ParentObj.Parent.FindControl("cboGSTBillType"), DropDownList)
        Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
        Dim intSameState As Integer

        Dim dtOtherChgTax As DataTable = CType(HttpContext.Current.Session("DT_OthCharge" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim dt As New DataTable
        Dim dtSess As New DataTable
        Dim dr As DataRow
        Dim intcnt As Int16 = 0
        Dim decAmt As Decimal
        Dim Col As New Collection

        dt.Columns.Add("TaxType", GetType(String))
        dt.Columns.Add("%", GetType(Decimal))
        dt.Columns.Add("Ass.Value", GetType(Decimal))
        dt.Columns.Add("Amount", GetType(Decimal))
        dt.Columns.Add("TaxID", GetType(Integer))
        dt.Columns.Add("TaxTypeID", GetType(Integer))
        dt.Columns.Add("SaleTaxID", GetType(Integer))
        dt.Columns.Add("ICURRENT_AMD", GetType(Char))

        If chkGST.Checked = True Then

            If cboGSTBillType.SelectedValue = 1 Then
                If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                    intSameState = 2
                Else
                    intSameState = 1
                End If
            Else
                intSameState = 1
            End If

            For intcnt = 0 To dtPurBill.Rows.Count - 1
                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                        Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    Else
                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Dim strSplit As String() = strItem.Split("~")
                        decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    End If
                End If
            Next

            If Not dtOtherChgTax Is Nothing Then
                Dim DvOther() As Data.DataRow
                DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")

                For intcnt = 0 To DvOther.Length - 1
                    Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                    If strTaxID(0) <> "-1" Then
                        If strTaxID(0) <> "" Then
                            If Col.Contains(CStr(strTaxID(0))) = False Then
                                Col.Add(DvOther(intcnt)("OtherAmount") & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                            Else
                                Dim strItem As String = Col.Item(CStr(strTaxID(0)))
                                Dim strSplit As String() = strItem.Split("~")
                                decAmt = DvOther(intcnt)("OtherAmount") + CDec(strSplit(0).ToString)
                                decAmt = Math.Round(CDbl(decAmt), 2)
                                Col.Remove(CStr(strTaxID(0)))
                                Col.Add(decAmt & "~" & DvOther(intcnt)("TaxPercent") & "~" & strTaxID(0), CStr(strTaxID(0)))
                            End If
                        End If
                    End If
                Next
            End If


            dt.Rows.Clear()
            For intcnt = 1 To Col.Count
                For intcnt1 = 1 To intSameState
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    'dr("%") = CDec(strSplit(1).ToString)
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    'dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                    Else
                        dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                        If intcnt1 = 1 Then
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                        Else
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                        End If
                    End If
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next
            Next
            HttpContext.Current.Session("InvTax" + "_" + GID) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Else
            If chkvat.Checked = True Then

                For intcnt = 0 To dtPurBill.Rows.Count - 1
                    If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                        If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                            Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Else
                            Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Dim strSplit As String() = strItem.Split("~")
                            decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                            Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        End If
                    End If
                Next

                If Not dtOtherChgTax Is Nothing Then
                    Dim DvOther() As Data.DataRow
                    DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")
                    For intcnt = 0 To DvOther.Length - 1
                        Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                        If strTaxID(0) <> "-1" Then
                            If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                            End If
                        End If
                    Next
                End If

                dt.Rows.Clear()
                For intcnt = 1 To Col.Count
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next

                HttpContext.Current.Session("InvTax" + "_" + GID) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Else

                If cbovat.SelectedValue <> "-1" Then

                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                        End If
                    Next

                    If Not dtOtherChgTax Is Nothing Then
                        Dim DvOther() As Data.DataRow
                        DvOther = dtOtherChgTax.Select("ICURRENT_AMD<>'X'")
                        For intcnt = 0 To DvOther.Length - 1
                            Dim strTaxID() As String = DvOther(intcnt)("Tax_Id").ToString.Split("/")

                            If strTaxID(0) <> "-1" Then
                                If Not IsDBNull(DvOther(intcnt)("OtherAmount")) Then
                                    decAmt = decAmt + DvOther(intcnt)("OtherAmount")
                                End If
                            End If
                        Next
                    End If

                    dt.Rows.Clear()
                    dr = dt.NewRow
                    Dim ds As New DataSet
                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                    dr("TaxType") = ModuleEnum.GSTEnum.NONVAT.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.NONVAT
                    dr("Ass.Value") = decAmt
                    dr("Amount") = Format(Math.Round(((decAmt / 100) * dr("%")), 2), "F")
                    dr("TaxID") = cbovat.SelectedValue
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    HttpContext.Current.Session("InvTax" + "_" + GID) = dt ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                End If
            End If
        End If

    End Sub
    Public Sub taxLoadtext_Old()

        Dim dtPurBill As New DataTable
        Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
        Dim cbovat As DropDownList = CType(ParentObj.Parent.FindControl("cboTax"), DropDownList)
        dtPurBill = CType(HttpContext.Current.Session("SessSI"), DataTable)
        Dim gvtax As GridView = CType(ParentObj.Parent.FindControl("gvtax"), GridView)
        Dim pnltax As UpdatePanel = CType(ParentObj.Parent.FindControl("pnltax"), UpdatePanel)
        Dim hidpb As HiddenField = CType(ParentObj.Parent.FindControl("hidpb"), HiddenField)

        Dim chkGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
        Dim hidCustomerStateID As HiddenField = CType(ParentObj.Parent.FindControl("hidCustomerStateID"), HiddenField)
        Dim intSameState As Integer

        Dim dt As New DataTable
        Dim dtSess As New DataTable
        Dim dr As DataRow
        Dim intcnt As Int16 = 0
        Dim decAmt As Decimal
        Dim Col As New Collection

        dt.Columns.Add("TaxType", GetType(String))
        dt.Columns.Add("%", GetType(Decimal))
        dt.Columns.Add("Ass.Value", GetType(Decimal))
        dt.Columns.Add("Amount", GetType(Decimal))
        dt.Columns.Add("TaxID", GetType(Integer))
        dt.Columns.Add("TaxTypeID", GetType(Integer))
        dt.Columns.Add("SaleTaxID", GetType(Integer))
        dt.Columns.Add("ICURRENT_AMD", GetType(Char))

        If chkGST.Checked = True Then

            If CInt(hidCustomerStateID.Value) = CInt(HttpContext.Current.Session("BranchStateID")) Then
                intSameState = 2
            Else
                intSameState = 1
            End If

            For intcnt = 0 To dtPurBill.Rows.Count - 1
                If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                    If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                        Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    Else
                        Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Dim strSplit As String() = strItem.Split("~")
                        decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                        Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                    End If
                End If
            Next

            dt.Rows.Clear()
            For intcnt = 1 To Col.Count
                For intcnt1 = 1 To intSameState
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    'dr("%") = CDec(strSplit(1).ToString)
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    'dr("Amount") = ((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString))
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    If intSameState = 1 Then   'For applying GST Within Same or Different state Umai 24-Jun-2017
                        dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                        dr("TaxTypeID") = ModuleEnum.GSTEnum.IGST
                        dr("TaxType") = ModuleEnum.GSTEnum.IGST.ToString
                    Else
                        dr("%") = Format(Math.Round((CDec(strSplit(1).ToString) / 2), 2), "F")
                        dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * (CDec(strSplit(1).ToString) / 2)), 2), "F")
                        If intcnt1 = 1 Then
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.CGST
                            dr("TaxType") = ModuleEnum.GSTEnum.CGST.ToString
                        Else
                            dr("TaxTypeID") = ModuleEnum.GSTEnum.SGST
                            dr("TaxType") = ModuleEnum.GSTEnum.SGST.ToString
                        End If
                    End If
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next
            Next
            HttpContext.Current.Session("InvTax") = dt
        Else
            If chkvat.Checked = True Then

                For intcnt = 0 To dtPurBill.Rows.Count - 1
                    If Not IsDBNull(dtPurBill.Rows(intcnt)("TaxID")) Then
                        If Col.Contains(CStr(dtPurBill.Rows(intcnt)("TaxID"))) = False Then
                            Col.Add(dtPurBill.Rows(intcnt)("Amount") & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        Else
                            Dim strItem As String = Col.Item(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Dim strSplit As String() = strItem.Split("~")
                            decAmt = dtPurBill.Rows(intcnt)("Amount") + CDec(strSplit(0).ToString)
                            Col.Remove(CStr(dtPurBill.Rows(intcnt)("TaxID")))
                            Col.Add(decAmt & "~" & dtPurBill.Rows(intcnt)("TaxPercent") & "~" & dtPurBill.Rows(intcnt)("TaxID"), CStr(dtPurBill.Rows(intcnt)("TaxID")))
                        End If
                    End If
                Next

                dt.Rows.Clear()
                For intcnt = 1 To Col.Count
                    dr = dt.NewRow
                    Dim strItem As String = Col.Item(intcnt).ToString
                    Dim strSplit As String() = strItem.Split("~")
                    dr("%") = Format(Math.Round(CDec(strSplit(1).ToString), 2), "F")
                    dr("TaxType") = ModuleEnum.GSTEnum.IsVat.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.IsVat
                    dr("Ass.Value") = Format(Math.Round(CDec(strSplit(0).ToString), 2), "F")
                    dr("Amount") = Format(Math.Round(((CDec(strSplit(0).ToString) / 100) * CDec(strSplit(1).ToString)), 2), "F")
                    dr("TaxID") = CInt(strSplit(2).ToString)
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                Next

                HttpContext.Current.Session("InvTax") = dt

            Else

                If cbovat.SelectedValue <> "-1" Then

                    For intcnt = 0 To dtPurBill.Rows.Count - 1
                        If Not IsDBNull(dtPurBill.Rows(intcnt)("Amount")) Then
                            decAmt = decAmt + dtPurBill.Rows(intcnt)("Amount")
                        End If
                    Next

                    dt.Rows.Clear()
                    dr = dt.NewRow
                    Dim ds As New DataSet
                    Dim strparam As String = dbac.fn_concat("TaxID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cbovat.SelectedValue, 0)
                    ds = dbac.fn_sp_DataSetTblNm("SP_00022_S_mTax", strparam, "Tax")

                    dr("%") = ds.Tables("Tax").Rows(0)("Tax")
                    dr("TaxType") = ModuleEnum.GSTEnum.NonVat.ToString
                    dr("TaxTypeID") = ModuleEnum.GSTEnum.NonVat
                    dr("Ass.Value") = decAmt
                    dr("Amount") = Format(Math.Round(((decAmt / 100) * dr("%")), 2), "F")
                    dr("TaxID") = cbovat.SelectedValue
                    dr("SaleTaxID") = 0
                    dr("ICURRENT_AMD") = "I"
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    HttpContext.Current.Session("InvTax") = dt
                End If
            End If
        End If

    End Sub
    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim cboagainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
        Dim chkvat As CheckBox = CType(ParentObj.Parent.FindControl("chkIsVat"), CheckBox)
        Dim inti As Integer
        Dim txtPartnumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("DDL_PN"), Usr_Ctrl_SearchListVer2)
        Dim btn_Itm As Button = CType(headerRow.FindControl("btn_Itm"), Button)

        Dim txtService As HiddenField = CType(headerRow.FindControl("txt_Service"), HiddenField)
        Dim txt_PKG As TextBox = CType(headerRow.FindControl("txt_PKG"), TextBox)
        Dim txtidisc As TextBox = CType(headerRow.FindControl("txt_IDisPer"), TextBox)
        Dim txtcdisc As TextBox = CType(headerRow.FindControl("txt_CDisPer"), TextBox)
        Dim txt_Qty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)

        Dim chkisGST As CheckBox = CType(ParentObj.Parent.FindControl("chkisGST"), CheckBox)
        Dim hidIRN As HiddenField = CType(ParentObj.Parent.FindControl("hidIRN"), HiddenField)
        Dim hidEInvoice As HiddenField = CType(ParentObj.Parent.FindControl("hidEInvoice"), HiddenField)

        If cboagainst.SelectedValue = 1 Then
            headerRow.Cells(1).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(1).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(1).Style.Add("display", "none")
            Next
            'For inti = 0 To GVIdeaGrid.Rows.Count - 1
            '    If GVIdeaGrid.Rows(inti).Cells(22). = "1" Then
            '        GVIdeaGrid.Rows(inti).Cells(10).Style.Add("backgroundColor", "yellow")
            '    End If
            'Next
            headerRow.Cells(3).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(3).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(3).Style.Add("display", "none")
            Next

            headerRow.Cells(5).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(5).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(5).Style.Add("display", "table-cell")
            Next
        Else

            headerRow.Cells(5).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(5).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(5).Style.Add("display", "none")
            Next

            headerRow.Cells(3).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(3).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(3).Style.Add("display", "table-cell")
            Next

            headerRow.Cells(1).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(1).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(1).Style.Add("display", "table-cell")
            Next
        End If

        If (chkvat.Checked = False And chkisGST.Checked = False) Then
            headerRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 12).Style.Add("display", "none")
            Next
        Else
            headerRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 12).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 12).Style.Add("display", "table-cell")
            Next
        End If
        Dim cboVoucherType As DropDownList = CType(ParentObj.Parent.FindControl("cboSaleType"), DropDownList)
        Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
        If cboVoucherType.SelectedValue = 2 Then
            btnGridAdd.Style.Add("display", "none")
            btnGridClear.Style.Add("display", "none")

            headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
            Next

            headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
            Next
            If Not btn_Itm Is Nothing Then
                btn_Itm.Style.Add("display", "none")
            End If

        Else
            btnGridAdd.Style.Add("display", "table-cell")
            btnGridClear.Style.Add("display", "table-cell")
            If Not btn_Itm Is Nothing Then
                btn_Itm.Style.Add("display", "table-cell")
            End If

            headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "table-cell")
            Next

            headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "table-cell")
            GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "table-cell")
            For inti = 0 To GVIdeaGrid.Rows.Count - 1
                GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "table-cell")
            Next
        End If

        If Not HttpContext.Current.Request.QueryString("VoucherFinYear") Is Nothing Then
            If HttpContext.Current.Request.QueryString("VoucherFinYear") <> HttpContext.Current.Session("Finyear") Then
                headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                Next
            End If
        End If


        If txtService.Value = 1 Then
            txtidisc.Attributes.Add("disabled", True)
            txtcdisc.Attributes.Add("disabled", True)
            'txt_Qty.Attributes.Add("disabled", False)
            txt_Qty.Enabled = True
            txt_PKG.Attributes.Add("disabled", True)
        Else
            'txtidisc.Attributes.Add("disabled", False)
            'txtcdisc.Attributes.Add("disabled", False)
            'txt_Qty.Attributes.Add("disabled", False)
            'txt_PKG.Attributes.Add("disabled", False)
            txtidisc.Enabled = True
            txtcdisc.Enabled = True
            txt_Qty.Enabled = True
            txt_PKG.Enabled = True
        End If

        Dim btnSerialNo As Button = CType(headerRow.FindControl("btn_SerialNo"), Button)


        If hidEInvoice.Value = "1" Then
            If hidIRN.Value <> "" Then
                btnGridAdd.Style.Add("display", "none")
                btnGridClear.Style.Add("display", "none")

                headerRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 1).Style.Add("display", "none")
                Next

                headerRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                For inti = 0 To GVIdeaGrid.Rows.Count - 1
                    GVIdeaGrid.Rows(inti).Cells(headerRow.Cells.Count - 2).Style.Add("display", "none")
                Next
                If Not btn_Itm Is Nothing Then
                    btn_Itm.Style.Add("display", "none")
                End If
            End If
        End If

        'GVIdeaGrid.FooterRow.Cells(headerRow.Cells.Count - 10).Style.Add("display", "none")
        LoadServiceTaxPercent()
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub


    'SerialNo Handle 
    Public Sub sb_SerialAfterGridLoad()

        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID), DataTable)
        grdSNOSummary.DataSource = dtSerialNO
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()

    End Sub

    Public Sub sb_SerialAfterRowEdit(ByVal intRow As Short)
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        HidSerialType.Value = txt_SerialNoType.Value
        pnlHidden.Update()
    End Sub

    Public Sub sb_SerialBeforeRowAdd(ByVal intRow As Short)
        Dim intIndex As Integer
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)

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
        HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID) = dtSerialNo
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        upnlSerialNo.Update()
        'Serial No Summary
        HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        grdSNOSummary.Style.Add("display", "table-cell")
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
        Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID), DataTable)
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID), DataTable)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If dtSnoSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("Item_DetailId_id") And RepNull(dtSnoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDC.Rows(intRow)("ItemId")) Then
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
        Next
        'Serial No Summary
        HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID) = dtSnoSummary
        grdSNOSummary.DataSource = dtSnoSummary
        grdSNOSummary.DataBind()
        upnlSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        ' ''Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessSI"), DataTable)
        ' ''Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        ' ''Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        ' ''Dim intIndex As Integer
        ' ''Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSerialNo"), DataTable)
        ' ''dtSerialNo.Rows.Clear()
        ' ''dtSerialNo.AcceptChanges()
        ' ''Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary"), DataTable)
        ' ''Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        ' ''Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        ' ''Dim dblQuantity As Double
        ' ''Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)

        ' ''For intIndex = 0 To dtSNoSummary.Rows.Count - 1
        ' ''    If RepNull(dtSNoSummary.Rows(intIndex)("VoucherDetailID")) = RepNull(dtDCret.Rows(intRow)("Item_DetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCret.Rows(intRow)("ItemId")) Then
        ' ''        dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
        ' ''    End If
        ' ''Next
        ' ''dtSerialNo.AcceptChanges()
        ' ''For intIndex = 0 To dtSerialNo.Rows.Count - 1
        ' ''    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
        ' ''        dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
        ' ''        dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
        ' ''    End If
        ' ''Next
        ' ''dtSerialNo.AcceptChanges()
        ' ''HttpContext.Current.Session("DT_InvoiceSerialNo") = dtSerialNo
        ' ''HidAllowedSoQty.Value = dblQuantity
        ' ''HidSerialFlag.Value = 1

        ' ''upnlSerialNo.Update()
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim dblQuantity As Double
        Dim HidSerialFlag As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialFlag"), HiddenField)
        Dim hid_RowStatus As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowStatus"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim cboAgainst As DropDownList = CType(ParentObj.Parent.FindControl("cboBillAgainst"), DropDownList)
        Dim HidSoPack As HiddenField = CType(ParentObj.Parent.FindControl("HidSoPack"), HiddenField)

        Try

            If (cboAgainst.SelectedItem.Value = "1") Then
                For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                    If RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCret.Rows(intRow)("ItemId")) Then
                        dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
                    End If
                Next
            ElseIf (cboAgainst.SelectedItem.Value = "2") Then
                For intIndex = 0 To dtSNoSummary.Rows.Count - 1
                    If RepNull(dtSNoSummary.Rows(intIndex)("VoucherDetailID")) = RepNull(dtDCret.Rows(intRow)("Item_DetailId_id")) And RepNull(dtSNoSummary.Rows(intIndex)("ItemID")) = RepNull(dtDCret.Rows(intRow)("ItemId")) Then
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
            HttpContext.Current.Session("DT_SalesDCSerialNo" + "_" + GID) = dtSerialNo ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            HidAllowedSoQty.Value = dblQuantity
            HidSerialFlag.Value = 1

            HidSoPack.Value = dtSerialNo.Rows.Count

            hid_RowEdit.Value = "1"
            hid_RowStatus.Value = "1"

            upnlSerialNo.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)

        Try
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24

            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim grdSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdSNOSummary"), GridView)
            Dim dtSnoSummary As New DataTable
            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            dtSnoSummary = CType(HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID), DataTable)
            Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
            Dim dtSerialNo As New DataTable
            dtSerialNo = CType(HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID), DataTable)
            Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
            Dim upnlSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSNOSummary"), UpdatePanel)

            Dim dtSales As DataTable = CType(HttpContext.Current.Session("SessSI" + "_" + GID), DataTable)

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

                For intIndex = 0 To dtSerialNo.Rows.Count - 1
                    If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtSerialNo.Rows(intIndex)("Quantity")) > 0 And dtSerialNo.Rows(intIndex)("SerialNo") <> "" And RepNull(dtSerialNo.Rows(intIndex)("ItemID")) = RepNull(dtSales.Rows(intRow)("ItemId")) Then
                            dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                            dtSnoSummary.AcceptChanges()
                        End If
                    End If
                Next
                dtSnoSummary.AcceptChanges()
            End If
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
            'Serial No Row Item

            ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID) = dtSerialNo
            grdSerialNo.DataSource = dtSerialNo
            grdSerialNo.DataBind()
            upnlSerialNo.Update()

            'Serial No Summary
            If Not HttpContext.Current.Session("serialInvSummDelFlag" + "_" + GID) Is Nothing Then


                Dim strDelID As String = ""
                If Not HttpContext.Current.Session("DT_InvoiceSerialNoID" + "_" + GID) Is Nothing Then
                    strDelID = HttpContext.Current.Session("DT_InvoiceSerialNoID" + "_" + GID)
                End If

                Dim strDelF As String = HttpContext.Current.Session("serialInvSummDelFlag" + "_" + GID)
                ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                Dim strDelSummaryFlag() As String

                If strDelF <> "" Then
                    strDelSummaryFlag = strDelF.Split(",")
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
                                    HttpContext.Current.Session("DT_InvoiceSerialNoID" + "_" + GID) = strDelID ''----FOR SESSION HANDLING- 'Sabari-5-july-24
                                End If

                                dtSnoSummary.Rows(inti).Delete()
                                dtSnoSummary.AcceptChanges()
                                Exit For
                            End If
                        Next
                    Next
                    dtSnoSummary.AcceptChanges()
                End If
            End If

            HttpContext.Current.Session("serialInvSummDelFlag" + "_" + GID) = Nothing ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            HttpContext.Current.Session("DT_InvoiceSNoSummary" + "_" + GID) = dtSnoSummary ''----FOR SESSION HANDLING- 'Sabari-5-july-24
            grdSNOSummary.DataSource = dtSnoSummary
            grdSNOSummary.DataBind()
            upnlSNOSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SerialControlClear()
        ''----FOR SESSION HANDLING- 'Sabari-5-july-24

        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim grdSerialNo As GridView = CType(ParentObj.Parent.FindControl("grdSerialNo"), GridView)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID), DataTable) ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        Dim upnlSerialNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlSerialNo"), UpdatePanel)
        Dim pnlSerialNo As Panel = CType(ParentObj.Parent.FindControl("pnlSerialNo"), Panel)
        If Not dtSerialNo Is Nothing Then
            dtSerialNo.Rows.Clear()
            dtSerialNo.AcceptChanges()
        End If
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("DT_InvoiceSerialNo" + "_" + GID) = dtSerialNo ''----FOR SESSION HANDLING- 'Sabari-5-july-24
        grdSerialNo.DataSource = dtSerialNo
        grdSerialNo.DataBind()
        pnlSerialNo.Style.Add("display", "none")
        upnlSerialNo.Update()

    End Sub
End Class
