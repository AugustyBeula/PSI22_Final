Imports Microsoft.VisualBasic
Imports System.Data

Public Class Grid_ConsolidateItemPopup
    Implements ITIdeaGRIDEvents
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrSIXTHLEVEL As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim ds As New DataSet
    Dim strparam As String

    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub

    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dbac As New DBAccess.DBAccess
            Dim hidso As HiddenField = CType(ParentObj.Parent.FindControl("hidso"), HiddenField)
            Dim astrData As New ArrayList
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim astrSql As New ArrayList
            Dim astrNme As New ArrayList
            Dim dt As New DataTable
            Dim dtPop As New DataTable
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_PItemid"), HiddenField)
            Dim hidItemDetailID As HiddenField = CType(ParentObj.Parent.FindControl("hidItemDetailID"), HiddenField)
            Dim hidQuotationID As HiddenField = CType(ParentObj.Parent.FindControl("hidQuotationID"), HiddenField)

            'dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails"), DataTable)
            'If (hidso.Value <> "0" And hidso.Value <> Nothing) Then
            '    strparam = dbac.fn_concat("VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidQuotationID.Value, 1)
            '    ds = dbac.fn_sp_DataSet("SP_00424_S_tmSalesOrder", strparam)
            '    If ds.Tables.Count > 0 Then
            '        HttpContext.Current.Session("SessConsolidateItemsPop") = ds.Tables(3)
            '    End If
            'End If

            If (HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) Is Nothing) Then
                Dim dtConSummary As New DataTable()
                Dim PartNumberS As New DataColumn("PartNumber")
                Dim ItemS As New DataColumn("Item")
                Dim ItemIdS As New DataColumn("ItemId")
                Dim QuotationIDS As New DataColumn("QuotationID")
                Dim QuotationDetailIDS As New DataColumn("QuotationDetailID")
                Dim ItemDetailIDS As New DataColumn("ItemDetailID")
                Dim QtyS As New DataColumn("Qty")
                Dim UOMS As New DataColumn("UOM")
                Dim UOMIdS As New DataColumn("UOMId")
                Dim uomscaleS As New DataColumn("uomscale")
                Dim VoucherIDS As New DataColumn("VoucherID")
                Dim VoucherDetailIDS As New DataColumn("VoucherDetailID")
                Dim ConsolidateItemIDS As New DataColumn("ConsolidateItemID")
                Dim AllowDeletionS As New DataColumn("AllowDeletion")
                Dim ICURRENT_AMDS As New DataColumn("ICURRENT_AMD")

                dtConSummary.Columns.Add(PartNumberS)
                dtConSummary.Columns.Add(ItemS)
                dtConSummary.Columns.Add(ItemIdS)
                dtConSummary.Columns.Add(QuotationIDS)
                dtConSummary.Columns.Add(QuotationDetailIDS)
                dtConSummary.Columns.Add(ItemDetailIDS)
                dtConSummary.Columns.Add(QtyS)
                dtConSummary.Columns.Add(UOMS)
                dtConSummary.Columns.Add(UOMIdS)
                dtConSummary.Columns.Add(uomscaleS)
                dtConSummary.Columns.Add(VoucherIDS)
                dtConSummary.Columns.Add(VoucherDetailIDS)
                dtConSummary.Columns.Add(ConsolidateItemIDS)
                dtConSummary.Columns.Add(AllowDeletionS)
                dtConSummary.Columns.Add(ICURRENT_AMDS)

                HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) = dtConSummary
            End If

            Dim ID As String = HttpContext.Current.Request.QueryString("ID")
            If Not ID Is Nothing Then
                If (ID <> "0") Then
                    Dim ds As DataSet
                    Dim dTS As DataTable

                    strParam = dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 1)
                    strParam &= dbac.fn_concat("SaleOrderID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                    astrData.Add(strParam)
                    astrSql.Add("SP_00424_S_tmSalesOrder")
                    astrNme.Add("SO")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    If Not ds Is Nothing Then

                        If Not ds.Tables("SO3") Is Nothing Then
                            dTS = ds.Tables("SO3")
                        End If

                        If dTS.Rows.Count > 0 Then
                            HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + GID) = dTS
                            'HttpContext.Current.Session("SessConsolidateItemsPop") = dTS
                            usrctrlSecondLevel.GridViewDataBind("SessConsolidateItemDetails" + "_" + GID)
                        End If

                    End If
                End If
            End If

            'If Not HttpContext.Current.Session("SessConsolidateItemsPop") Is Nothing Then
            '    dtPop = CType(HttpContext.Current.Session("SessConsolidateItemsPop"), DataTable)
            '    'HttpContext.Current.Session("SessConsolidateItemDetails") = HttpContext.Current.Session("SessConsolidateItemsPop")
            '    dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails"), DataTable)
            '    Dim dritem() As DataRow
            '    dritem = dtPop.Select("ItemDetailID=" & hidItemDetailID.Value)

            '    Dim drRemoveICur_AMD() As DataRow = dt.Select("ICURRENT_AMD='X'")
            '    If drRemoveICur_AMD.Length > 0 Then
            '        dt.Rows.Remove(drRemoveICur_AMD(0))
            '    End If
            '    dt.AcceptChanges()

            '    If dritem.Length = 0 Then
            '        dt.Rows.Clear()
            '        dt.AcceptChanges()
            '        HttpContext.Current.Session("SessConsolidateItemDetails") = dt
            '    Else
            '        'dt.Rows.Clear()
            '        If dt.Rows.Count > 1 Then
            '            For inti = 0 To dtPop.Rows.Count - 1
            '                If dtPop.Rows(inti)("ItemDetailID") = dritem(0)("ItemDetailID") Then
            '                    Dim dritemFill As DataRow = dt.NewRow()
            '                    dritemFill("PartNumber") = dtPop.Rows(inti)("PartNumber")
            '                    dritemFill("Item") = dtPop.Rows(inti)("Item")
            '                    dritemFill("ItemId") = dtPop.Rows(inti)("ItemId")
            '                    dritemFill("QuotationID") = dtPop.Rows(inti)("QuotationID")
            '                    dritemFill("QuotationDetailID") = dtPop.Rows(inti)("QuotationDetailID")
            '                    dritemFill("ItemDetailID") = dtPop.Rows(inti)("ItemDetailID")
            '                    dritemFill("Qty") = dtPop.Rows(inti)("Qty")
            '                    dritemFill("UOM") = dtPop.Rows(inti)("UOM")
            '                    dritemFill("UOMId") = dtPop.Rows(inti)("UOMId")
            '                    dritemFill("uomscale") = dtPop.Rows(inti)("uomscale")
            '                    dritemFill("VoucherID") = dtPop.Rows(inti)("VoucherID")
            '                    dritemFill("VoucherDetailID") = dtPop.Rows(inti)("VoucherDetailID")
            '                    dritemFill("ConsolidateItemID") = dtPop.Rows(inti)("ConsolidateItemID")
            '                    dritemFill("AllowDeletion") = dtPop.Rows(inti)("AllowDeletion")
            '                    dt.Rows.Add(dritemFill)
            '                End If
            '            Next
            '            dt.AcceptChanges()
            '            HttpContext.Current.Session("SessConsolidateItemDetails") = dt
            '            usrctrlSecondLevel.GridViewDataBind("SessConsolidateItemDetails")
            '        End If
            '    End If
            'End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sbSelectMaxUomScale("SessConsolidateItemDetails" + "_" + GID, usrctrSIXTHLEVEL)
            objGridGen.sb_FocusDDL("txt_PPartNumber", ParentObj, usrctrlSecondLevel)
            Dim dt As DataTable
            Dim dtPop As DataTable
            dt = HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + GID)
            dtPop = HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID)
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)

            If Not HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) Is Nothing Then
                Dim dritemAddFill As DataRow = dtPop.NewRow()
                dritemAddFill("PartNumber") = dt.Rows(intRowIndex)("PartNumber")
                dritemAddFill("Item") = dt.Rows(intRowIndex)("Item")
                dritemAddFill("ItemId") = dt.Rows(intRowIndex)("ItemId")
                dritemAddFill("QuotationID") = dt.Rows(intRowIndex)("QuotationID")
                dritemAddFill("QuotationDetailID") = dt.Rows(intRowIndex)("QuotationDetailID")
                dritemAddFill("ItemDetailID") = dt.Rows(intRowIndex)("ItemDetailID")
                dritemAddFill("Qty") = dt.Rows(intRowIndex)("Qty")
                dritemAddFill("UOM") = dt.Rows(intRowIndex)("UOM")
                dritemAddFill("UOMId") = dt.Rows(intRowIndex)("UOMId")
                dritemAddFill("uomscale") = dt.Rows(intRowIndex)("uomscale")
                If Val(dt.Rows(intRowIndex)("VoucherID") & "") Then
                    dritemAddFill("VoucherID") = 0
                Else
                    dritemAddFill("VoucherID") = dt.Rows(intRowIndex)("VoucherID")
                End If
                If Val(dt.Rows(intRowIndex)("VoucherDetailID") & "") Then
                    dritemAddFill("VoucherDetailID") = 0
                Else
                    dritemAddFill("VoucherDetailID") = dt.Rows(intRowIndex)("VoucherDetailID")
                End If
                If Val(dt.Rows(intRowIndex)("ConsolidateItemID") & "") Then
                    dritemAddFill("ConsolidateItemID") = 0
                Else
                    dritemAddFill("ConsolidateItemID") = dt.Rows(intRowIndex)("ConsolidateItemID")
                End If
                If Val(dt.Rows(intRowIndex)("AllowDeletion") & "") Then
                    dritemAddFill("AllowDeletion") = 0
                Else
                    dritemAddFill("AllowDeletion") = dt.Rows(intRowIndex)("AllowDeletion")
                End If
                dritemAddFill("ICURRENT_AMD") = dt.Rows(intRowIndex)("ICURRENT_AMD")
                dtPop.Rows.Add(dritemAddFill)
                dtPop.AcceptChanges()
                HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) = dtPop
                'Else
                '    HttpContext.Current.Session("SessConsolidateItemsPop") = dt
                '    dtPop = HttpContext.Current.Session("SessConsolidateItemsPop")
            End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            'Dim dt As DataTable
            'Dim dtPOP As DataTable
            'dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails"), DataTable)
            'dtPOP = CType(HttpContext.Current.Session("SessConsolidateItemsPop"), DataTable)

            'For inti = 0 To dtPOP.Rows.Count - 1
            '    If (dtPOP.Rows(inti)("ItemDetailID") = dt.Rows(RowIndex)("ItemDetailID")) And (dtPOP.Rows(inti)("QuotationDetailID") = dt.Rows(RowIndex)("QuotationDetailID")) Then
            '        dtPOP.Rows().Remove(dtPOP.Rows(inti))
            '    End If
            'Next
            'dtPOP.AcceptChanges()
            'HttpContext.Current.Session("SessConsolidateItemsPop") = dtPOP
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sbSelectMaxUomScale("SessConsolidateItemDetails" + "_" + GID, usrctrSIXTHLEVEL)
            objGridGen.sb_FocusDDL("txt_PPartNumber", ParentObj, usrctrlSecondLevel)

        Catch ex As Exception

        End Try
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit

    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sbSelectMaxUomScale("SessConsolidateItemDetails" + "_" + GID, usrctrSIXTHLEVEL)
            objGridGen.sb_FocusDDL("txt_PPartNumber", ParentObj, usrctrlSecondLevel)
            Dim dt As DataTable
            Dim dtPop As DataTable
            dt = HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + GID)
            dtPop = HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID)
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)

            If Not HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) Is Nothing Then
                For inti = dtPop.Rows.Count - 1 To 0 Step -1
                    If (dtPop.Rows(inti)("ItemDetailID") = dt.Rows(intRow)("ItemDetailID")) And (dtPop.Rows(inti)("QuotationDetailID") = dt.Rows(intRow)("QuotationDetailID")) And (dtPop.Rows(inti)("ItemID") = dt.Rows(intRow)("ItemID")) Then
                        dtPop.Rows(inti)("Qty") = dt.Rows(intRow)("Qty")
                        dtPop.AcceptChanges()
                        HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) = dtPop
                    End If
                Next
            End If

        Catch ex As Exception

        End Try

    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_PItemid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + GID), DataTable)
            Dim dr() As DataRow
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(3).Text = txtItemID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Item - Duplication"
                    Exit For
                End If
            Next



        Catch ex As Exception

        End Try

    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Cancel = True
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("SIXTHLEVEL"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim dtPOP As DataTable
        Dim dt As DataTable
        dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails" + "_" + GID), DataTable)
        dtPOP = CType(HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID), DataTable)

        'Dim strConsItemID As String = ""
        'strConsItemID = HttpContext.Current.Session("SessConsolidateItemDetailsID")

        For inti = dtPOP.Rows.Count - 1 To 0 Step -1
            If (dtPOP.Rows(inti)("ItemDetailID") = dt.Rows(intRow)("ItemDetailID")) And (dtPOP.Rows(inti)("QuotationDetailID") = dt.Rows(intRow)("QuotationDetailID")) And (dtPOP.Rows(inti)("ItemID") = dt.Rows(intRow)("ItemID")) Then
                'If dtPOP.Rows(inti)("ConsolidateItemID") > "0" Then
                '    If strConsItemID = "" Then
                '        strConsItemID = CType(dtPOP.Rows(inti)("ConsolidateItemID"), String)
                '    Else
                '        strConsItemID &= "," & CType(dtPOP.Rows(inti)("ConsolidateItemID"), String)
                '    End If
                '    HttpContext.Current.Session("SessConsolidateItemDetailsID") = strConsItemID
                'End If
                dtPOP.Rows(inti).Delete()
                'Exit For
            End If
        Next
        dtPOP.AcceptChanges()
        HttpContext.Current.Session("SessConsolidateItemsPop" + "_" + GID) = dtPOP

    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Cancel = True
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        objGridGen.sb_FocusTxt("txt_Pqty", ParentObj, usrctrlSecondLevel)
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Cancel = True
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear

        Cancel = False

        objGridGen.sb_FocusDDL("txt_PPartNumber", ParentObj, usrctrlSecondLevel)

        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_PPartNumber As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_PPartNumber"), Usr_Ctrl_SearchListVer2)
        Dim txt_PItem As TextBox = CType(headerRow.FindControl("txt_PItem"), TextBox)
        Dim txt_PItemid As HiddenField = CType(headerRow.FindControl("txt_PItemid"), HiddenField)
        Dim txt_PQuotationID As HiddenField = CType(headerRow.FindControl("txt_PQuotationID"), HiddenField)
        Dim txt_PQuotationDetailID As HiddenField = CType(headerRow.FindControl("txt_PQuotationDetailID"), HiddenField)
        Dim txt_PItemDetailID As HiddenField = CType(headerRow.FindControl("txt_PItemDetailID"), HiddenField)
        Dim txt_Pqty As TextBox = CType(headerRow.FindControl("txt_Pqty"), TextBox)

        Dim txt_Puom As TextBox = CType(headerRow.FindControl("txt_Puom"), TextBox)
        Dim txt_Puomid As HiddenField = CType(headerRow.FindControl("txt_Puomid"), HiddenField)
        Dim txt_PUOMScale As HiddenField = CType(headerRow.FindControl("txt_PUOMScale"), HiddenField)
        Dim txt_PVoucherID As HiddenField = CType(headerRow.FindControl("txt_PVoucherID"), HiddenField)
        Dim txt_PVoucherDetailID As HiddenField = CType(headerRow.FindControl("txt_PVoucherDetailID"), HiddenField)
        Dim txt_PItemConsolidatedID As HiddenField = CType(headerRow.FindControl("txt_PItemConsolidatedID"), HiddenField)
        Dim txt_PDelFlg As HiddenField = CType(headerRow.FindControl("txt_PDelFlg"), HiddenField)

        txt_PPartNumber.UsrCtrlText = ""
        txt_PPartNumber.UsrCtrlValue = ""
        txt_PPartNumber.UsrCtrlEnabled = True
        txt_PPartNumber.UsrCtrl_AcceptChanges()

        txt_PItem.Text = ""
        txt_PItemid.Value = ""
        txt_PQuotationID.Value = ""
        txt_PQuotationDetailID.Value = ""
        txt_PItemDetailID.Value = ""
        txt_Pqty.Text = ""
        txt_Puom.Text = ""
        txt_Puomid.Value = ""
        txt_PUOMScale.Value = ""
        txt_PVoucherID.Value = ""
        txt_PVoucherDetailID.Value = ""
        txt_PItemConsolidatedID.Value = ""
        txt_PDelFlg.Value = ""

    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessConsolidateItemDetails" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        Try
            ParentObj = varParentObj
            usrctrSIXTHLEVEL = CType(ParentObj.FindControl("SIXTHLEVEL"), UserControl)
            usrctrlSecondLevel = CType(usrctrSIXTHLEVEL.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sbSelectMaxUomScale("SessConsolidateItemDetails" + "_" + GID, usrctrSIXTHLEVEL)
        objGridGen.sb_FocusDDL("txt_PPartNumber", ParentObj, usrctrlSecondLevel)
        'sb_ConsolidateItem()
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    'Public Sub sb_ConsolidateItem()
    '    Try
    '        Dim dtPop As New DataTable
    '        Dim dt As New DataTable
    '        Dim hidItemDetailID As HiddenField = CType(ParentObj.Parent.FindControl("hidItemDetailID"), HiddenField)

    '        HttpContext.Current.Session("SessConsolidateItemDetails") = Nothing

    '        If Not HttpContext.Current.Session("SessConsolidateItemsPop") Is Nothing Then
    '            dtPop = CType(HttpContext.Current.Session("SessConsolidateItemsPop"), DataTable)
    '            'HttpContext.Current.Session("SessConsolidateItemDetails") = HttpContext.Current.Session("SessConsolidateItemsPop")
    '            dt = CType(HttpContext.Current.Session("SessConsolidateItemDetails"), DataTable)
    '            Dim dritem() As DataRow
    '            dritem = dtPop.Select("ItemDetailID=" & hidItemDetailID.Value)

    '            Dim drRemoveICur_AMD() As DataRow = dt.Select("ICURRENT_AMD='X'")
    '            If drRemoveICur_AMD.Length > 0 Then
    '                dt.Rows.Remove(drRemoveICur_AMD(0))
    '            End If
    '            dt.AcceptChanges()

    '            If dritem.Length = 0 Then
    '                dt.Rows.Clear()
    '                dt.AcceptChanges()
    '                HttpContext.Current.Session("SessConsolidateItemDetails") = dt
    '            Else
    '                'dt.Rows.Clear()
    '                If dt.Rows.Count > 1 Then
    '                    For inti = 0 To dtPop.Rows.Count - 1
    '                        If dtPop.Rows(inti)("ItemDetailID") = dritem(0)("ItemDetailID") Then
    '                            Dim dritemFill As DataRow = dt.NewRow()
    '                            dritemFill("PartNumber") = dtPop.Rows(inti)("PartNumber")
    '                            dritemFill("Item") = dtPop.Rows(inti)("Item")
    '                            dritemFill("ItemId") = dtPop.Rows(inti)("ItemId")
    '                            dritemFill("QuotationID") = dtPop.Rows(inti)("QuotationID")
    '                            dritemFill("QuotationDetailID") = dtPop.Rows(inti)("QuotationDetailID")
    '                            dritemFill("ItemDetailID") = dtPop.Rows(inti)("ItemDetailID")
    '                            dritemFill("Qty") = dtPop.Rows(inti)("Qty")
    '                            dritemFill("UOM") = dtPop.Rows(inti)("UOM")
    '                            dritemFill("UOMId") = dtPop.Rows(inti)("UOMId")
    '                            dritemFill("uomscale") = dtPop.Rows(inti)("uomscale")
    '                            dritemFill("VoucherID") = dtPop.Rows(inti)("VoucherID")
    '                            dritemFill("VoucherDetailID") = dtPop.Rows(inti)("VoucherDetailID")
    '                            dritemFill("ConsolidateItemID") = dtPop.Rows(inti)("ConsolidateItemID")
    '                            dritemFill("AllowDeletion") = dtPop.Rows(inti)("AllowDeletion")
    '                            dt.Rows.Add(dritemFill)
    '                        End If
    '                    Next
    '                    dt.AcceptChanges()
    '                    HttpContext.Current.Session("SessConsolidateItemDetails") = dt
    '                    usrctrlSecondLevel.GridViewDataBind("SessConsolidateItemDetails")
    '                End If
    '            End If
    '        End If

    '    Catch ex As Exception

    '    End Try
    'End Sub
End Class
