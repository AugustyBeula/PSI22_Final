Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_OpeningStock
    Implements ITIdeaGRIDEvents
    Dim ds As New DataSet
    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen

    'Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal dd_OpenStock As String, ByVal dd_Branch As String)
    '    ',ByVal txtChangeIndex As TextBox,, ByVal hid_id As String,
    '    Try
    '        Dim PartNumber As TextBox
    '        Dim item As TextBox
    '        Dim OpeningStock As TextBox
    '        Dim UOM As TextBox
    '        Dim itemid As HiddenField
    '        Dim OpeningstockID As HiddenField
    '        Dim StockPointId As HiddenField
    '        Dim BranchID As HiddenField
    '        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
    '        Dim dbac As New DBAccess.DBAccess
    '        '    If (txtChangeIndex.Text = "1") Then
    '        Dim ds1 As DataSet = New DataSet()
    '        PartNumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
    '        item = CType(headerRow.FindControl("txt_Item"), TextBox)
    '        itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
    '        OpeningStock = CType(headerRow.FindControl("txt_OpeningStock"), TextBox)
    '        OpeningstockID = CType(headerRow.FindControl("txt_OpeningStockID"), HiddenField)
    '        UOM = CType(headerRow.FindControl("txt_UOM"), TextBox)
    '        BranchID = CType(headerRow.FindControl("txt_BranchID"), HiddenField)
    '        StockPointId = CType(headerRow.FindControl("txt_StockPointID"), HiddenField)
    '        Dim strparam As String
    '        strparam = dbac.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PartNumber.Text, 1)
    '        strparam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dd_Branch, 1)
    '        strparam &= dbac.fn_concat("stockid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, dd_OpenStock, 0)
    '        ds1 = dbac.fn_sp_DataSet("sp_s_00203_Stock", strparam)
    '        If Not ds1 Is Nothing Then

    '            If (ds1.Tables(0).Rows.Count > 0) Then
    '                If Not IsDBNull(ds1.Tables(0).Rows(0)("itemname")) Then
    '                    item.Text = ds1.Tables(0).Rows(0)("itemname").ToString()
    '                End If
    '                If Not IsDBNull(ds1.Tables(0).Rows(0)("ITEMID")) Then
    '                    itemid.Value = ds1.Tables(0).Rows(0)("ITEMID").ToString()
    '                End If

    '                If Not IsDBNull(ds1.Tables(0).Rows(0)("Quantity")) Then
    '                    OpeningStock.Text = ds1.Tables(0).Rows(0)("Quantity").ToString
    '                Else
    '                    OpeningStock.Text = 0
    '                End If

    '                If Not IsDBNull(ds1.Tables(0).Rows(0)("openstockid")) Then
    '                    OpeningstockID.Value = ds1.Tables(0).Rows(0)("openstockid").ToString()
    '                Else
    '                    OpeningstockID.Value = 0
    '                End If

    '                If Not IsDBNull(ds1.Tables(0).Rows(0)("uomnm")) Then
    '                    UOM.Text = ds1.Tables(0).Rows(0)("uomnm").ToString()
    '                End If

    '                If dd_Branch <> 0 Then
    '                    BranchID.Value = dd_Branch
    '                Else
    '                    BranchID.Value = 0
    '                End If
    '                If dd_OpenStock <> 0 Then
    '                    StockPointId.Value = dd_OpenStock
    '                Else
    '                    StockPointId.Value = 0
    '                End If

    '            End If
    '        End If
    '        ' End If

    '    Catch ex As Exception
    '        'Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        'lblerrmsg.Text = ex.Message
    '    End Try
    'End Sub



    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try
            Dim dbac As New DBAccess.DBAccess
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            'Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            'Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim dt, dtOpeningSTSno As New DataTable
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String

            'If Not HttpContext.Current.Session("SeessReAssignProdIssue") Is Nothing Then
            '    Dim dtTemp As New DataTable
            '    dtTemp = CType(HttpContext.Current.Session("SeessReAssignProdIssue"), DataTable)
            '    HttpContext.Current.Session("SessOS") = dtTemp
            'End If

            If HttpContext.Current.Session("Openingstockflag") <> Nothing And HttpContext.Current.Request.QueryString("id") <> "" Then
                'IdeaTec 28-Apr-2008 Nathan
                Dim strsplitDateSPB() As String = HttpContext.Current.Request.QueryString("id").ToString.Split("~")
                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(0), 1) 'Request.QueryString("id"), 0)
                strparam &= dbac.fn_concat("StockPointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(1), 1) 'Request.QueryString("id"), 0)
                strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
                ' strparam &= dbac.fn_concat("ItemOpenStockID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, strsplitDateSPB(2), 0) 'Request.QueryString("id"), 0)
                'strparam = dbac.fn_concat("ItemOpenStockID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Request.QueryString("id"), 0)
                ArSQL.Add("SP_00208_S_OpeningStock")
                ArParam.Add(strparam)
                ArTblNm.Add("OP")
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                dt = ds.Tables("OP")
                dtOpeningSTSno = ds.Tables("OP1")
                Dim intIndex As Integer
                Dim intIndexj As Integer

                'SerialNo Delete Button Locked handling
                For intIndex = 0 To dt.Rows.Count - 1
                    For intIndexj = 0 To dtOpeningSTSno.Rows.Count - 1
                        If dtOpeningSTSno.Rows(intIndexj)("VoucherLineID") = dt.Rows(intIndex)("ItemOpenStockID") Then
                            If dtOpeningSTSno.Rows(intIndexj)("AllowDeletion") = 1 Then
                                dt.Rows(intIndex)("AllowDeletion") = 1
                            End If
                        End If
                    Next
                Next
                'SerialNo Delete Button Locked handling

                HttpContext.Current.Session("SessOS" + "_" + GID) = dt
                usrctrlSecondLevel.GridViewDataBind("SessOS" + "_" + GID)
                If dtOpeningSTSno.Rows.Count > 0 Then
                    HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID) = dtOpeningSTSno
                    sb_SerialAfterGridLoad()
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
            objGridGen.sbSelectMaxUomScale("SessOS" + "_" + GID, usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try


    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessOS" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Dim usrctrl1 As New UserControl
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        If txt_SerialNoType.Value <> 0 Then
            sb_SerialAfterRowEdit(intRow)
        End If
    End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessOS" + "_" + GID, usrctrThirdLevel)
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
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessOS" + "_" + GID), DataTable)
            Dim dr() As DataRow
            dr = dt.Select("ItemID=" & txtItemID.Value)
            If (dr.Length >= 1) Then
                Cancel = False
                lblerrmsg.Text = "Item - Duplication"
            Else
                Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
                If txt_SerialNoType.Value <> 0 Then
                    sb_SerialBeforeRowAdd(intRow)
                End If
            End If

        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete

        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessOS" + "_" + GID), DataTable)
        If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
            sb_SerialBeforeRowDelete(intRow)
        End If

        Cancel = True
        'Dim dt As DataTable
        'dt = CType(HttpContext.Current.Session("SessOS"), DataTable)
        'If dt.Rows(intRow)("AllowDeletion") = 1 Then
        '    Cancel = False
        'End If
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Dim inti As Int16
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)
            'Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNo"), DataTable)
            'dtSerialNo.Rows.Clear()
            'dtSerialNo.AcceptChanges()
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessOS" + "_" + GID), DataTable)
            'objGridGen.sb_FocusTxt("txt_OpeningStock", ParentObj, usrctrlSecondLevel)
            'For inti = 0 To dt.Rows.Count - 1
            If IsDBNull(dt.Rows(intRow)("SerialNoType")) = False Then
                If CInt(dt.Rows(intRow)("SerialNoType")) <> 0 Then
                    sb_SerialBeforeRowEdit(intRow)
                End If
            End If
            'Next
            Cancel = True

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Dim usrctrl As New UserControl
        usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        Dim usrctrl1 As New UserControl
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)
        Dim lblerrmsg As Label = CType(usrctrl1.FindControl("lblerrmsg"), Label)
        Dim GVIdeaGrid As GridView = CType(usrctrl1.FindControl("GV_IdeaGrid"), GridView)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txt_SerialNoType As HiddenField = CType(headerRow.FindControl("txt_SerialNoType"), HiddenField)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessOS" + "_" + GID), DataTable)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
        If dtSerialNo.Rows.Count > 0 Then
            If txt_SerialNoType.Value <> 0 Then
                sb_SerialBeforeRowUpdate(intRow)
            End If
            Cancel = True
        Else
            If txt_SerialNoType.Value <> 0 Then
                Cancel = False
                lblerrmsg.Text = "Its Serial No Item"
            End If
        End If
        'Dim txt_SerialNoType As TextBox = CType(headerRow.FindControl("txt_SerialNoType"), TextBox)
        'If txt_SerialNoType.Text <> 0 Then
        '    sb_SerialBeforeRowUpdate(intRow)
        'End If

    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        sb_SerialControlClear()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessOS" + "_" + GID, usrctrThirdLevel)
    End Sub

    'Public Sub fngenPostback(ByVal intIndex As Short) Implements ITIdeaGRIDEvents.fngenPostback

    'End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Return "SessOS" + "_" + GID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        objGridGen.sb_FocusDDL("txt_PartNumber", ParentObj, usrctrlSecondLevel)
        objGridGen.sbSelectMaxUomScale("SessOS" + "_" + GID, usrctrThirdLevel)
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown

    End Sub



    'SerialNo Handle 

    Public Sub sb_SerialAfterGridLoad()
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim upnlOpeningSTSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTSNOSummary"), UpdatePanel)
        Dim grdOpeningSTSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNOSummary"), GridView)
        Dim dtSerialNO As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID), DataTable)
        Try
            grdOpeningSTSNOSummary.DataSource = dtSerialNO
            grdOpeningSTSNOSummary.DataBind()
            upnlOpeningSTSNOSummary.Update()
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
        Dim intIndex As Integer
        Dim grdOpeningSTSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtSnoSummary = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID), DataTable)
        Dim grdOpeningSTSNo As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
        Dim upnlOpeningSTNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTNo"), UpdatePanel)
        Dim upnlOpeningSTSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTSNOSummary"), UpdatePanel)

        If dtSerialNo.Rows.Count > 0 Then
            For intIndex = 0 To dtSerialNo.Rows.Count - 1
                dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
            Next
            dtSnoSummary.AcceptChanges()
        End If
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        'Serial No Row Item
        HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSerialNo
        grdOpeningSTSNo.DataSource = dtSerialNo
        grdOpeningSTSNo.DataBind()
        upnlOpeningSTNo.Update()
        'Serial No Summary
        HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID) = dtSnoSummary
        grdOpeningSTSNOSummary.DataSource = dtSnoSummary
        grdOpeningSTSNOSummary.DataBind()
        grdOpeningSTSNOSummary.Style.Add("display", "table-cell")
        upnlOpeningSTSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowDelete(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessOS" + "_" + GID), DataTable)
        Dim grdOpeningSTSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        dtSnoSummary = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID), DataTable)
        Dim grdOpeningSTSNo As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
        Dim upnlOpeningSTNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTNo"), UpdatePanel)
        Dim upnlOpeningSTSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTSNOSummary"), UpdatePanel)


        For intIndex = dtSnoSummary.Rows.Count - 1 To 0 Step -1
            If dtSnoSummary.Rows(intIndex)("ItemId") = dt.Rows(intRow)("ItemId") Then
                If dtSnoSummary.Rows(intIndex)("ItemId") = 0 Then
                    dtSnoSummary.Rows(intIndex).Delete()
                    dtSnoSummary.AcceptChanges()
                Else
                    dtSnoSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                    dtSnoSummary.AcceptChanges()
                End If
            End If
        Next
        'Serial No Summary
        HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID) = dtSnoSummary
        grdOpeningSTSNOSummary.DataSource = dtSnoSummary
        grdOpeningSTSNOSummary.DataBind()
        upnlOpeningSTSNOSummary.Update()
    End Sub

    Public Sub sb_SerialBeforeRowEdit(ByVal intRow As Short)
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessOS" + "_" + GID), DataTable)
        Dim HidUpdateMod As HiddenField = CType(ParentObj.Parent.FindControl("HidUpdateMod"), HiddenField)
        Dim pnlHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlHidden"), UpdatePanel)
        Dim HidSerialType As HiddenField = CType(ParentObj.Parent.FindControl("HidSerialType"), HiddenField)
        Dim intIndex As Integer
        Dim dtSerialNo As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        Dim dtSNoSummary As DataTable = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID), DataTable)
        Dim HidAllowedSoQty As HiddenField = CType(ParentObj.Parent.FindControl("HidAllowedSoQty"), HiddenField)
        Dim upnlOpeningSTNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTNo"), UpdatePanel)
        Dim pnlOpeningSTSNo As Panel = CType(ParentObj.Parent.FindControl("pnlOpeningSTSNo"), Panel)
        Dim dblQuantity As Double

        Dim hid_RowStatus As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowStatus"), HiddenField)

        For intIndex = 0 To dtSNoSummary.Rows.Count - 1
            If dtSNoSummary.Rows(intIndex)("ItemID") = dtDCret.Rows(intRow)("ItemID") Then
                dtSerialNo.ImportRow(dtSNoSummary.Rows(intIndex))
            End If
        Next
        dtSerialNo.AcceptChanges()

        For intIndex = 0 To dtSerialNo.Rows.Count - 1
            If dtSerialNo.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                dtSerialNo.Rows(intIndex)("ICURRENT_AMD") = "U"
                dblQuantity = dblQuantity + dtSerialNo.Rows(intIndex)("Quantity")
                HidUpdateMod.Value = "1"
                pnlHidden.Update()
            End If
        Next
        dtSerialNo.AcceptChanges()
        HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSerialNo
        HidAllowedSoQty.Value = dblQuantity

        hid_RowStatus.Value = "1"

        pnlOpeningSTSNo.Style.Add("display", "none")
        upnlOpeningSTNo.Update()
    End Sub

    Public Sub sb_SerialBeforeRowUpdate(ByVal intRow As Short)
        Dim intIndex As Integer
        Dim intIndexJ As Integer
        Dim grdOpeningSTSNOSummary As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNOSummary"), GridView)
        Dim dtSnoSummary As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtSnoSummary = CType(HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID), DataTable)
        Dim grdOpeningSTSNo As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNo"), GridView)
        Dim dtSerialNo As New DataTable
        dtSerialNo = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
        Dim upnlOpeningSTNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTNo"), UpdatePanel)
        Dim upnlOpeningSTSNOSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTSNOSummary"), UpdatePanel)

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
                            'If dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemID") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") Then
                            If dtSnoSummary.Rows(intIndexJ)("ItemID") = dtSerialNo.Rows(intIndex)("ItemId") And dtSnoSummary.Rows(intIndexJ)("SerialNo") = dtSerialNo.Rows(intIndex)("SerialNo") Then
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
                    dtSnoSummary.ImportRow(dtSerialNo.Rows(intIndex))
                End If
            Next
            dtSnoSummary.AcceptChanges()
        End If
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        'Serial No Row Item
        HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSerialNo
        grdOpeningSTSNo.DataSource = dtSerialNo
        grdOpeningSTSNo.DataBind()
        upnlOpeningSTNo.Update()
        'Serial No Summary
        If Not HttpContext.Current.Session("OpStockSummaryDelFlag" + "_" + GID) Is Nothing Then
            Dim strDel As String = HttpContext.Current.Session("OpStockSummaryDelFlag" + "_" + GID)
            Dim strDelSummaryFlag() As String = strDel.Split(",")

            Dim inti, intJ, intk As Integer
            intk = dtSnoSummary.Rows.Count - 1
            For inti = intk To 0 Step -1
                For intJ = 0 To strDelSummaryFlag.Length - 1
                    If Trim(dtSnoSummary.Rows(inti)("SerialNo")) = Trim(strDelSummaryFlag(intJ)) Then
                        dtSnoSummary.Rows(inti).Delete()
                        dtSnoSummary.AcceptChanges()
                        Exit For
                    End If
                Next
            Next
            dtSnoSummary.AcceptChanges()
        End If

        HttpContext.Current.Session("DT_OpeningSTSNoSummary" + "_" + GID) = dtSnoSummary
        grdOpeningSTSNOSummary.DataSource = dtSnoSummary
        grdOpeningSTSNOSummary.DataBind()
        upnlOpeningSTSNOSummary.Update()
        HttpContext.Current.Session("OpStockSummaryDelFlag" + "_" + GID) = Nothing
    End Sub

    Public Sub sb_SerialControlClear()
        Dim grdOpeningSTSNo As GridView = CType(ParentObj.Parent.FindControl("grdOpeningSTSNo"), GridView)
        Dim dtSerialNo As New DataTable
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        dtSerialNo = CType(HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID), DataTable)
        Dim upnlOpeningSTNo As UpdatePanel = CType(ParentObj.Parent.FindControl("upnlOpeningSTNo"), UpdatePanel)
        Dim pnlOpeningSTSNo As Panel = CType(ParentObj.Parent.FindControl("pnlOpeningSTSNo"), Panel)
        dtSerialNo.Rows.Clear()
        dtSerialNo.AcceptChanges()
        HttpContext.Current.Session("DT_OpeningSTSNo" + "_" + GID) = dtSerialNo
        grdOpeningSTSNo.DataSource = dtSerialNo
        grdOpeningSTSNo.DataBind()
        pnlOpeningSTSNo.Style.Add("display", "none")
        upnlOpeningSTNo.Update()
    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable

    End Sub
End Class
