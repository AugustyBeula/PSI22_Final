Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_SpareReturn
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
            'Dim txt_Itemid As HiddenField
            'Dim txtItem As TextBox
            'Dim txt_Rate As TextBox
            'Dim txt_uom As TextBox
            'Dim txt_uomid As HiddenField
            'Dim txt_Amount As TextBox
            'Dim txt_Qty As TextBox
            'Dim txtPartnumber As TextBox
            'Dim txtUOMScale As HiddenField
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim dbac As New DBAccess.DBAccess

            'txtItem = CType(headerRow.FindControl("txt_Item"), TextBox)
            'txt_Itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)
            'txt_uom = CType(headerRow.FindControl("txt_uom"), TextBox)
            'txt_uomid = CType(headerRow.FindControl("txt_uomid"), HiddenField)
            'txt_Qty = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'txt_Amount = CType(headerRow.FindControl("txt_amount"), TextBox)
            'txtPartnumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            'txtUOMScale = CType(headerRow.FindControl("txt_UOMScale"), HiddenField)
            'Dim ds As DataSet = New DataSet()


            'Dim strparam As String = ""

            'strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartnumber.Text, 0)
            'ds = dbac.fn_sp_DataSetTblNm("sp_00943_S_ItemsDet", strparam, "SPRtn")

            'If Not ds Is Nothing Then
            '    If (ds.Tables("SPRtn").Rows.Count > 0) Then
            '        txtItem.Text = ds.Tables("SPRtn").Rows(0)("itemname")
            '        txt_Itemid.Value = ds.Tables("SPRtn").Rows(0)("itemid")
            '        txt_Qty.Text = "0"
            '        txt_uom.Text = ds.Tables("SPRtn").Rows(0)("UOMName")
            '        txt_uomid.Value = ds.Tables("SPRtn").Rows(0)("UOMId")
            '        txtUOMScale.Value = ds.Tables("SPRtn").Rows(0)("uomscale")
            '    End If
            'End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_AferGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim i As Integer, bolAllowDelete, bolAllowupdate As Boolean
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim dbac As New DBAccess.DBAccess
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim dt As New DataTable
            Dim intIndex As Integer
            Dim hidid As String = HttpContext.Current.Request.QueryString("id")
            Dim hidjobid As HiddenField = CType(Me.ParentObj.FindControl("hidjobid"), HiddenField)
            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("SpareRtnflag") <> Nothing) Then
                Dim ds As DataSet
                ds = dbac.fn_sp_DataSet("SP_00948_s_SpareReturnDet", dbac.fn_concat("SparesReturnID ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0))
                dt = ds.Tables(1)
                HttpContext.Current.Session("SessSpareRtn" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessSpareRtn" + "_" + GID)
                objGridGen.sbSelectMaxUomScale("SessSpareRtn" + "_" + GID, usrctrThirdLevel)
                objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

                If HttpContext.Current.Session("IsOnlineSales") <> 0 Then
                    fnNegativeStock_WithOLSOPendingQty(dbac.fn_LocalDtTime(HttpContext.Current.Session("offset")), hidid)
                End If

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


                If bolAllowDelete = True Then
                    ' Allow Delete Checking
                    If dt.Rows.Count > 0 Then
                        Dim dsAllowDel As DataSet
                        Dim astrData As New ArrayList
                        Dim astrSql As New ArrayList
                        Dim astrNme As New ArrayList
                        Dim strParam As String = ""
                        For intIndex = 0 To dt.Rows.Count - 1
                            strParam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("BranchID"), 1)
                            strParam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ds.Tables(0).Rows(0)("Stockpointid"), 1)
                            strParam &= dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDt(HttpContext.Current.Session("offset")), 1)
                            strParam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                            strParam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                            strParam &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(intIndex)("itemID"), 0)
                            astrData.Add(strParam)
                            astrSql.Add("sp_00841_S_Stock")
                            astrNme.Add("Stock" & CInt(intIndex))
                        Next
                        dsAllowDel = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                        For intIndex = 0 To dt.Rows.Count - 1
                            If dsAllowDel.Tables("stock" & CInt(intIndex)).Rows(0)("Stock") <= 0 Then
                                dt.Rows(intIndex)("AllowDeletion") = "1"
                            End If
                        Next
                        dt.AcceptChanges()
                    End If
                End If

                For i = 0 To dt.Rows.Count - 1
                    If dt.Rows(i)("AllowDeletion") = 1 Then
                        bolAllowDelete = False
                        Exit For
                    Else
                        bolAllowDelete = True
                    End If
                Next
            End If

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


            If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("SpareRtnflag") <> Nothing) Then
                Dim strparam1 As String
                Dim arsql As New ArrayList
                Dim ardata As New ArrayList
                For i = 0 To dt.Rows.Count - 1
                    strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                    strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dt.Rows(i)("ItemId"), 1)
                    strparam1 &= dbac.fn_concat("CurrentSparesReturnID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0)
                    ardata.Add(strparam1)
                    arsql.Add("SP_00949_s_ChkQty")
                Next
                ds = dbac.fn_sp_DataSet(arsql, ardata)
                For i = 0 To dt.Rows.Count - 1
                    If (Not ds Is Nothing) Then
                        If (CInt(ds.Tables(i).Rows(0)("ReturnableQty")) > 0) Then
                            bolAllowDelete = True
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
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSpareRtn" + "_" + GID), DataTable)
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
        objGridGen.sbSelectMaxUomScale("SessSpareRtn" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSpareRtn" + "_" + GID, usrctrThirdLevel)

        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSpareRtn" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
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
        If (HttpContext.Current.Request.QueryString("id") <> "0" And HttpContext.Current.Request.QueryString("id") <> Nothing And HttpContext.Current.Session("SpareRtnflag") <> Nothing) Then
            Dim strparam1 As String
            Dim arsql As New ArrayList
            Dim ardata As New ArrayList
            For i = 0 To dtDC.Rows.Count - 1
                strparam1 = dbac.fn_concat("JobId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidjobid.Value, 1)
                strparam1 &= dbac.fn_concat("Itemid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, dtDC.Rows(i)("ItemId"), 1)
                strparam1 &= dbac.fn_concat("CurrentSparesIssueID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0)
                ardata.Add(strparam1)
                arsql.Add("SP_00949_s_ChkQty")
            Next
            ds = dbac.fn_sp_DataSet(arsql, ardata)
            If (Not ds Is Nothing) Then
                Cancel = False
                Dim inti As Int16
                For inti = 0 To dtDC.Rows.Count - 1
                    If (ds.Tables(inti).Rows.Count > 0) Then
                        'lbex.Text = dtDC.Rows(intRow)("PartNumber") & " : " & "cannot be removed, already referred in Spares Return"
                    Else
                        Cancel = True
                    End If
                Next
            End If
        End If

        'Deletion Condition

    End Sub



    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessSpareRtn" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub
    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessSpareRtn" + "_" + GID, usrctrThirdLevel)
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
    End Sub

    Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        loadDropdown()
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value

            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            hidRightsRate = amdvc.FindControl("hid_Rate")
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            If (hidRightsRate.Value.ToLower = "y") Then
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
            End If
            objGridGen.sb_FocusTxt("txt_Qty", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    Public Sub fnNegativeStock_WithOLSOPendingQty(ByVal strAsOnDate As String, ByVal strVoucherID As String)
        Dim strParams As String
        Dim strErrMsg As String = ""

        Dim dt As DataTable
        Dim dsStock As DataSet
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim arData As New ArrayList
        Dim arSQL As New ArrayList
        Dim arTblNm As New ArrayList

        dt = CType(HttpContext.Current.Session("SessSpareRtn" + "_" + GID), DataTable)

        If dt.Rows.Count > 0 Then
            For intI As Integer = 0 To dt.Rows.Count - 1
                strParams = dbac.fn_concat("AsOnDate", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAsOnDate, 1)
                strParams &= dbac.fn_concat("FYear ", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                strParams &= dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(intI)("ItemID"), 1)
                strParams &= dbac.fn_concat("IsBook", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, 1, 1) 'IsBook = 1 -->Not To consider Re OrderLevel
                strParams &= dbac.fn_concat("IgnoreVoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strVoucherID, 1)
                strParams &= dbac.fn_concat("IgnoreModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SPARERETURNS, 0)

                arData.Add(strParams)
                arSQL.Add("SP_OL_00002_S_CheckStockAvail")
                arTblNm.Add("Stock" & CStr(intI))
            Next
            dsStock = dbac.fn_sp_DataSetTblNm(arSQL, arData, arTblNm)
            If Not dsStock Is Nothing Then
                For intLoop As Integer = 0 To dt.Rows.Count - 1
                    If dsStock.Tables("Stock" & CStr(intLoop)).Rows.Count > 0 Then
                        If CDbl(dsStock.Tables("Stock" & CStr(intLoop)).Rows(0)("Stock")) < 0 Then
                            dt.Rows(intLoop)("AllowDeletion") = 1
                        End If
                    End If
                Next
                dt.AcceptChanges()
            End If
        End If
    End Sub
End Class
