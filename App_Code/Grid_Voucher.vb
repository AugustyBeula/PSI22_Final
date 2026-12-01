Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_Voucher
    Implements ITIdeaGRIDEvents

    Dim dbac As New DBAccess.DBAccess
    Dim ParentObj As Object
    Dim objSL As Object
    Dim lblerrmsg1 As Label
    Dim usrctrThirdLevel As New UserControl
    Dim usrctrlSecondLevel As New usrctrl_IdeaGridVer21
    Dim lblerrmsg As Label
    Dim objGridGen As New GridGen
    Dim ds As DataSet
    Public Sub DisabledGridAdd()
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "viscol"
            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "viscol"
            btnGridAdd.Style.Add("display", "table-cell")
            btnGridClear.Style.Add("display", "table-cell")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub loadtaxdropdown() Implements ITIdeaGRIDEvents.loadtaxdropdown

    End Sub
    Public Sub AfterColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByVal Value As String) Implements ITIdeaGRIDEvents.AfterColumnUpdate

    End Sub

    Public Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean) Implements ITIdeaGRIDEvents.AfterGridLoad
        Try

            Dim inti As Integer
            Dim strData As String = ""
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hid_div As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hiddiv"), HtmlInputHidden)

            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING - VIGNESHKANNAN -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            Dim dt As New DataTable
            '''dt = CType(HttpContext.Current.Session("SessAdhocStockIN"), DataTable)

            '''sathish
            ' ''If Not HttpContext.Current.Session("SessVOCTypeTemp") Is Nothing Then
            ' ''    Dim dtTemp As DataTable = CType(HttpContext.Current.Session("SessVOCTypeTemp"), DataTable)
            ' ''    HttpContext.Current.Session("SessVOCType") = dtTemp
            ' ''End If

            dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btnGridAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
            Dim btnGridClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
            ''Dim btnpopup As Button = CType(headerRow.FindControl("btn_item"), Button)
            'Dim RID As String = HttpContext.Current.Request.QueryString("ID")
            'Dim RGID() As String
            'RGID = RID.Split("~")
            'Dim ID As String = RGID(0)
            Dim ID As String = HttpContext.Current.Request.QueryString("ID")

            If Not ID Is Nothing Then
                If (ID <> "0" And Not HttpContext.Current.Session("Voucherflag") Is Nothing) Then

                    Dim astrData As New ArrayList
                    Dim astrSql As New ArrayList
                    Dim astrNme As New ArrayList

                    astrData.Add(dbac.fn_concat("FA_VoucherID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, ID, 0))
                    astrSql.Add("SP_FA_01077_S_Voucher")
                    astrNme.Add("Voucher")

                    ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                    Dim maxRetries As Integer = 2
                    Dim retryDelay As Integer = 1500 ' milliseconds
                    Dim retryCount As Integer = 0
                    If ds Is Nothing Then
                        While retryCount < maxRetries
                            ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)
                            If Not ds Is Nothing Then
                                Exit While
                            Else
                                retryCount += 1
                                System.Threading.Thread.Sleep(retryDelay)
                            End If
                        End While
                    End If


                    If Not ds Is Nothing Then
                        dt = ds.Tables("Voucher1")

                        For inti = 0 To dt.Rows.Count - 1
                            hid_div.Value = dt.Rows(inti)("BaseLedgerID")
                            If hid_div.Value = 1 Or hid_div.Value = 2 Then
                                Exit For
                            End If
                        Next

                        For inti = 0 To dt.Rows.Count - 1
                            strData = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("companyid"), 1)
                            strData &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 1)
                            strData &= dbac.fn_concat("LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dt.Rows(inti)("LedgerID"), 1)
                            strData &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, HttpContext.Current.Session("Branchid"), 0)
                            astrData.Add(strData)
                            astrSql.Add("SP_FA_01086_Closing")
                            astrNme.Add("ClosingBal" & CStr(inti))
                        Next

                        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrNme)

                        If Not ds Is Nothing Then

                            For inti = 0 To dt.Rows.Count - 1
                                If ds.Tables("ClosingBal" & CStr(inti)).Rows.Count > 0 Then
                                    If dt.Rows(inti)("ACType_id") = "1" Then
                                        'If ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount") < 0 Then
                                        '    dt.Rows(inti)("Closing") = Math.Abs(CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount")) * -1)
                                        'Else
                                        '    dt.Rows(inti)("Closing") = Math.Abs(CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount")))
                                        'End If

                                        If ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount") < 0 Then
                                            dt.Rows(inti)("Closing") = Math.Abs(CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount")) * -1) & " Cr"
                                        Else
                                            dt.Rows(inti)("Closing") = Math.Abs(CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount"))) & " Db"
                                        End If


                                    Else
                                        If ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount") < 0 Then
                                            dt.Rows(inti)("Closing") = Math.Abs(CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount")) * -1) & " Cr"
                                        Else
                                            dt.Rows(inti)("Closing") = Math.Abs(CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount"))) & " Db"
                                        End If

                                        'If CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount")) >= 0 Then
                                        '    dt.Rows(inti)("Closing") = CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount")) & " Db"
                                        'Else
                                        '    dt.Rows(inti)("Closing") = CDbl(ds.Tables("ClosingBal" & CStr(inti)).Rows(0)("Amount")) & " Cr"
                                        'End If

                                    End If
                                End If
                            Next
                        End If

                        'For inti = 0 To dt.Rows.Count - 1
                        '    If dt.Rows(inti)("Amount") < 0 Then
                        '        dt.Rows(inti)("Credit") = Math.Abs(dt.Rows(inti)("Amount"))
                        '        dt.Rows(inti)("ACType") = "CR"
                        '        dt.Rows(inti)("ACType_id") = 1
                        '    Else
                        '        dt.Rows(inti)("Debit") = dt.Rows(inti)("Amount")
                        '        dt.Rows(inti)("ACType") = "DR"
                        '        dt.Rows(inti)("ACType_id") = 2
                        '    End If
                        'Next
                        'dt.AcceptChanges()
                        HttpContext.Current.Session("SessVOCType" + "_" + GUID) = dt

                        If CInt(ds.Tables("Voucher").Rows(0)("External")) = 1 Then
                            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).HeaderStyle.CssClass = "hiddencol"
                            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).ItemStyle.CssClass = "hiddencol"
                            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 1).FooterStyle.CssClass = "hiddencol"
                            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).HeaderStyle.CssClass = "hiddencol"
                            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).ItemStyle.CssClass = "hiddencol"
                            GVIdeaGrid.Columns(GVIdeaGrid.Columns.Count - 2).FooterStyle.CssClass = "hiddencol"
                            btnGridAdd.Style.Add("display", "none")
                            btnGridClear.Style.Add("display", "none")
                            ' ''btnpopup.Style.Add("display", "none")
                        End If

                        '
                        usrctrlSecondLevel.GridViewDataBind("SessVOCType" + "_" + GUID)

                        If Not ds.Tables("Voucher2") Is Nothing Then
                            If ds.Tables("Voucher2").Rows.Count > 0 Then
                                Dim dtCostSummary As New DataTable
                                dtCostSummary = ds.Tables("Voucher2")
                                If dtCostSummary.Rows.Count > 0 Then
                                    HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID) = dtCostSummary
                                    sb_SerialAfterGridLoad()
                                End If
                            End If
                        End If
                        

                        If Not ds.Tables("Voucher3") Is Nothing Then
                            If ds.Tables("Voucher3").Rows.Count > 0 Then
                                Dim dtBillRefSummary As New DataTable
                                dtBillRefSummary = ds.Tables("Voucher3")
                                If dtBillRefSummary.Rows.Count > 0 Then
                                    HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID) = dtBillRefSummary
                                    sb_BillRefAfterGridLoad()

                                    If CInt(ds.Tables("Voucher").Rows(0)("External")) = 0 Then
                                        Dim intIndex As Integer, bolAllowDelete As Boolean
                                        For intIndex = 0 To dtBillRefSummary.Rows.Count - 1
                                            If Not IsDBNull(dtBillRefSummary.Rows(intIndex)("AllowDeletion")) Then
                                                If dtBillRefSummary.Rows(intIndex)("AllowDeletion") > 0 Then
                                                    bolAllowDelete = False
                                                    Exit For
                                                Else
                                                    bolAllowDelete = True
                                                End If
                                            End If
                                        Next
                                        Dim amdvc As Object
                                        amdvc = ParentObj.Parent.FindControl("AMDVC")
                                        If bolAllowDelete = False Then
                                            Dim btnDelete As HtmlInputButton
                                            btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
                                            btnDelete.Disabled = True
                                        End If
                                    End If
                                End If
                            End If
                        End If

                      

                        'For inti = 0 To dt.Rows.Count - 1
                        '    If CDbl(dt.Rows(inti)("Debit")) = 0 Then
                        '        dt.Rows(inti)("Debit") = ""
                        '    End If
                        '    If CDbl(dt.Rows(inti)("Credit")) = 0 Then
                        '        dt.Rows(inti)("Credit") = ""
                        '    End If
                        'Next

                        dt.AcceptChanges()
                        HttpContext.Current.Session("SessVOCType" + "_" + GUID) = dt
                        objGridGen.sb_FocusDDL("txt_LedgerName", ParentObj, usrctrlSecondLevel)

                    End If
                End If
            End If

            If (GVIdeaGrid.Rows.Count >= 1) Then
                usrctrlSecondLevel.GridHeader()
            End If

            loadDropdown()

            'objGridGen.sbSelectMaxUomScale("SessAdhocStockIN", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_SerialAfterGridLoad()
        Dim UpnlCstCentSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCstCentSummary"), UpdatePanel)
        Dim grdCostSummary As GridView = CType(ParentObj.Parent.FindControl("grdCostSummary"), GridView)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value
        Dim dtCostSummary As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + Guid), DataTable)
        grdCostSummary.DataSource = dtCostSummary
        grdCostSummary.DataBind()
        UpnlCstCentSummary.Update()
    End Sub

    Public Sub AfterRowAdd(ByVal intRowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowAdd

        Try
            Dim intIndex As Integer
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim AMDVC As UserControl
            Dim dt As New DataTable
            AMDVC = ParentObj.Parent.FindControl("AMDVC")
            Dim hid_BaseLedgerID As HiddenField = CType(headerRow.FindControl("txt_BaseLedgerID"), HiddenField)
            Dim hiddiv As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hiddiv"), HtmlInputHidden)
            Dim uplhid As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdatePanelHidden"), UpdatePanel)
            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)

            'For intIndex = 0 To dt.Rows.Count - 1
            '    If dt.Rows(intIndex)("Debit") = "" Then
            '        dt.Rows(intIndex)("Debit") = "0.00"
            '    End If
            '    If dt.Rows(intIndex)("Credit") = "" Then
            '        dt.Rows(intIndex)("Credit") = "0.00"
            '    End If
            'Next


            For intIndex = 0 To dt.Rows.Count - 1
                If dt.Rows(intIndex)("Debit") = "0.00" Then
                    dt.Rows(intIndex)("Debit") = ""
                End If
                If dt.Rows(intIndex)("Credit") = "0.00" Then
                    dt.Rows(intIndex)("Credit") = ""
                End If
            Next

            hid_BaseLedgerID.Value = ""
            hid_BaseLedgerID.Value = dt.Rows(intRowIndex)("BaseLedgerID")
            If hid_BaseLedgerID.Value = 1 Then
                hiddiv.Value = 1
                uplhid.Update()
            End If
            If hid_BaseLedgerID.Value = 2 Then
                hiddiv.Value = 2
                uplhid.Update()
            End If
            loadDropdown()
            objGridGen.sb_FocusDDL("txt_LedgerName", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessVOCType", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub AfterRowDelete(ByVal RowIndex As Short) Implements ITIdeaGRIDEvents.AfterRowDelete
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim AMDVC As UserControl
            Dim dt As New DataTable
            AMDVC = ParentObj.Parent.FindControl("AMDVC")
            Dim hiddiv As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hiddiv"), HtmlInputHidden)
            Dim hid_BaseLedgerID As HiddenField = CType(headerRow.FindControl("txt_BaseLedgerID"), HiddenField)
            Dim uplhid As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdatePanelHidden"), UpdatePanel)
            Dim hidRowDel As HiddenField = CType(ParentObj.Parent.FindControl("hidRowDel"), HiddenField)
            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
            Dim dvRow() As DataRow
            dvRow = dbac.fn_UpdateDetail_Dt_X(dt)
            If dvRow.Length > 0 Then

                hid_BaseLedgerID.Value = ""
                If RowIndex = 0 Then
                    hid_BaseLedgerID.Value = dt.Rows(RowIndex)("BaseLedgerID")
                Else
                    hid_BaseLedgerID.Value = dt.Rows(RowIndex - 1)("BaseLedgerID")
                End If

                If hid_BaseLedgerID.Value = 1 Then
                    hiddiv.Value = 1
                    uplhid.Update()
                End If
                If hid_BaseLedgerID.Value = 2 Then
                    hiddiv.Value = 2
                    uplhid.Update()
                End If
                hidRowDel.Value = 1
            End If

            objGridGen.sb_FocusDDL("txt_LedgerName", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessVOCType", usrctrThirdLevel)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value
            Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Debit As TextBox
            Dim txt_Credit As TextBox
            Dim txt_Closing As TextBox
            Dim hidClosing As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidClosing"), HtmlInputHidden)

            Dim hidUpDebit As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidUpDebit"), HtmlInputHidden)
            Dim hidUpCredit As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidUpCredit"), HtmlInputHidden)
            Dim UpdHid As UpdatePanel = CType(ParentObj.Parent.Findcontrol("UpdHid"), UpdatePanel)

            Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)
            Dim txt_LedgerID As HiddenField = CType(headerRow.FindControl("txt_LedgerID"), HiddenField)
            Dim HidLedgerID As HiddenField = CType(ParentObj.Parent.FindControl("HidLedgerID"), HiddenField)

            Dim ddACType As DropDownList
            ddACType = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
            txt_Debit = CType(headerRow.FindControl("txt_Debit"), TextBox)
            txt_Credit = CType(headerRow.FindControl("txt_Credit"), TextBox)
            txt_Closing = CType(headerRow.FindControl("txt_Closing"), TextBox)

            HidLedgerID.Value = txt_LedgerID.Value

            If Not IsDBNull(dtDCret.Rows(intRow)("ACType_Id")) Then
                If dtDCret.Rows(intRow)("ACType_Id") = 1 Then
                    txt_Debit.Enabled = False
                    txt_Credit.Enabled = True
                    ddACType.Attributes.Add("disabled", "table-cell")

                    'Dim dblCredit As Double
                    'dblCredit = RepZero(txt_Credit.Text)
                    'txt_Credit.Text = Math.Round(dblCredit, 2)

                End If
                If dtDCret.Rows(intRow)("ACType_Id") = 2 Then
                    txt_Debit.Enabled = True
                    txt_Credit.Enabled = False
                    ddACType.Attributes.Add("disabled", "table-cell")

                    'Dim dblDebit As Double
                    'dblDebit = RepZero(txt_Debit.Text)
                    'txt_Debit.Text = Math.Round(dblDebit, 2)
                End If
            End If

            If Not IsDBNull(dtDCret.Rows(intRow)("Debit")) And CDbl(Val(dtDCret.Rows(intRow)("Debit"))) = 0 Then
                txt_Debit.Text = ""
            End If
            If Not IsDBNull(dtDCret.Rows(intRow)("Credit")) And CDbl(Val(dtDCret.Rows(intRow)("Credit"))) = 0 Then
                txt_Credit.Text = ""
            End If

            If Trim(txt_Debit.Text) <> "" Then
                hidUpDebit.Value = txt_Debit.Text
            Else
                hidUpDebit.Value = 0
            End If

            If Trim(txt_Credit.Text) <> "" Then
                hidUpCredit.Value = txt_Credit.Text
            Else
                hidUpCredit.Value = 0
            End If

            If Trim(txt_Closing.Text) <> "" Then
                hidClosing.Value = txt_Closing.Text
            Else
                hidClosing.Value = 0
            End If

            UpdHid.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub


    ''Public Sub AfterRowEdit(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowEdit
    ''    Try
    ''        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
    ''        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

    ''        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessVOCType"), DataTable)
    ''        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
    ''        Dim txt_Debit As TextBox
    ''        Dim txt_Credit As TextBox
    ''        Dim txt_Closing As TextBox
    ''        Dim hidClosing As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidClosing"), HtmlInputHidden)

    ''        Dim hidUpDebit As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidUpDebit"), HtmlInputHidden)
    ''        Dim hidUpCredit As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidUpCredit"), HtmlInputHidden)

    ''        Dim ddACType As DropDownList
    ''        ddACType = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
    ''        txt_Debit = CType(headerRow.FindControl("txt_Debit"), TextBox)
    ''        txt_Credit = CType(headerRow.FindControl("txt_Credit"), TextBox)
    ''        txt_Closing = CType(headerRow.FindControl("txt_Closing"), TextBox)

    ''        If Not IsDBNull(dtDCret.Rows(intRow)("ACType_Id")) Then
    ''            If dtDCret.Rows(intRow)("ACType_Id") = 1 Then
    ''                txt_Debit.Enabled = False
    ''                txt_Credit.Enabled = True
    ''                ddACType.Attributes.Add("disabled", "table-cell")
    ''            End If
    ''            If dtDCret.Rows(intRow)("ACType_Id") = 2 Then
    ''                txt_Debit.Enabled = True
    ''                txt_Credit.Enabled = False
    ''                ddACType.Attributes.Add("disabled", "table-cell")
    ''            End If
    ''        End If

    ''        If Not IsDBNull(dtDCret.Rows(intRow)("Debit")) And CDbl(Val(dtDCret.Rows(intRow)("Debit"))) = 0 Then
    ''            txt_Debit.Text = ""
    ''        End If
    ''        If Not IsDBNull(dtDCret.Rows(intRow)("Credit")) And CDbl(Val(dtDCret.Rows(intRow)("Credit"))) = 0 Then
    ''            txt_Credit.Text = ""
    ''        End If


    ''        If Trim(txt_Debit.Text) <> "" Then
    ''            hidUpDebit.Value = txt_Debit.Text
    ''        Else
    ''            hidUpDebit.Value = 0
    ''        End If

    ''        If Trim(txt_Credit.Text) <> "" Then
    ''            hidUpCredit.Value = txt_Credit.Text
    ''        Else
    ''            hidUpCredit.Value = 0
    ''        End If

    ''        If Trim(txt_Closing.Text) <> "" Then


    ''            hidClosing.Value = txt_Closing.Text
    ''        Else
    ''            hidClosing.Value = 0
    ''        End If

    ''    Catch ex As Exception
    ''        lblerrmsg.Text = ex.Message
    ''    End Try

    ''End Sub

    Public Sub AfterRowUpdate(ByVal intRow As Short) Implements ITIdeaGRIDEvents.AfterRowUpdate
        objGridGen.sb_FocusDDL("txt_LedgerName", ParentObj, usrctrlSecondLevel)
        'objGridGen.sbSelectMaxUomScale("SessVOCType", usrctrThirdLevel)
    End Sub

    Public Sub BeforeColumnEdit(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnEdit

    End Sub

    Public Sub BeforeColumnUpdate(ByVal intRow As Short, ByVal intCol As Short, ByRef Value As String) Implements ITIdeaGRIDEvents.BeforeColumnUpdate

    End Sub

    Public Sub BeforeRowAdd(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowAdd
        Try
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
           

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dd_Actype As DropDownList
            Dim dd_Actype_ID As HiddenField
            Dim hid_LedgerID As HiddenField
            Dim txt_Debit As TextBox
            Dim txt_Credit As TextBox
            dd_Actype = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
            dd_Actype_ID = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
            hid_LedgerID = CType(headerRow.FindControl("txt_LedgerID"), HiddenField)
            txt_Debit = CType(headerRow.FindControl("txt_Debit"), TextBox)
            txt_Credit = CType(headerRow.FindControl("txt_Credit"), TextBox)
            Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)
            Dim cboVoucherType As DropDownList = CType(ParentObj.Parent.FindControl("cboVoucherType"), DropDownList)
            Dim txtPaidTo As TextBox = CType(ParentObj.Parent.FindControl("txtPaidTo"), TextBox)
            Dim uplPadito As UpdatePanel = CType(ParentObj.Parent.FindControl("uplPadito"), UpdatePanel)
            Dim txtClosing As TextBox = CType(headerRow.FindControl("txt_Closing"), TextBox)
            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            Dim dt As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
            Dim dr() As DataRow
            Dim dtFilter() As DataRow
            If dt.Rows.Count > 0 Then
                dtFilter = dt.Select("LedgerID=" & hid_LedgerID.Value)
            End If


            'Umai 29-oct-2014 Avoid duplication
            Dim intIndex As Integer
            For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
                If GVIdeaGrid.Rows(intIndex).Cells(4).Text = hid_LedgerID.Value Then
                    Cancel = False
                    lblerrmsg.Text = "Ledger - Duplication"
                    'sb_BillRefBeforeRowDelete(intRow)
                    Exit For
                Else
                    '''''For CostCentre
                    If Not dtFilter Is Nothing Then
                        If dtFilter.Length > 0 Then
                        Else
                            If Not HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) Is Nothing Then
                                Dim dtCostCentre As New DataTable
                                dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
                                If Not dtCostCentre Is Nothing Then
                                    If dtCostCentre.Rows.Count > 0 Then
                                        sb_SubgridBeforeRowAdd(intRow)
                                    End If
                                End If
                            End If

                            '''''For BillReference
                            If Not HttpContext.Current.Session("DT_BillReference" + "_" + GUID) Is Nothing Then
                                Dim dtBillReference As New DataTable
                                dtBillReference = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
                                If Not dtBillReference Is Nothing Then
                                    If dtBillReference.Rows.Count > 0 Then
                                        sb_BillRefBeforeRowAdd(intRow)
                                    End If
                                End If
                            End If
                        End If
                    Else
                        If Not HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) Is Nothing Then
                            Dim dtCostCentre As New DataTable
                            dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
                            If Not dtCostCentre Is Nothing Then
                                If dtCostCentre.Rows.Count > 0 Then
                                    sb_SubgridBeforeRowAdd(intRow)
                                End If
                            End If
                        End If

                        '''''For BillReference
                        If Not HttpContext.Current.Session("DT_BillReference" + "_" + GUID) Is Nothing Then
                            Dim dtBillReference As New DataTable
                            dtBillReference = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
                            If Not dtBillReference Is Nothing Then
                                If dtBillReference.Rows.Count > 0 Then
                                    sb_BillRefBeforeRowAdd(intRow)
                                End If
                            End If
                        End If
                    End If

                End If
            Next


            'dr = dt.Select("LedgerID=" & hid_LedgerID.Value)
            'If (dr.Length >= 1) Then
            '    Cancel = False
            '    lblerrmsg.Text = "Ledger - Duplication"
            'Else
            '    '''''For CostCentre
            '    If Not HttpContext.Current.Session("DT_VoucherCostCentre") Is Nothing Then
            '        Dim dtCostCentre As New DataTable
            '        dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre"), DataTable)
            '        If Not dtCostCentre Is Nothing Then
            '            If dtCostCentre.Rows.Count > 0 Then
            '                sb_SubgridBeforeRowAdd(intRow)
            '            End If
            '        End If
            '    End If

            '    '''''For BillReference
            '    If Not HttpContext.Current.Session("DT_BillReference") Is Nothing Then
            '        Dim dtBillReference As New DataTable
            '        dtBillReference = CType(HttpContext.Current.Session("DT_BillReference"), DataTable)
            '        If Not dtBillReference Is Nothing Then
            '            If dtBillReference.Rows.Count > 0 Then
            '                sb_BillRefBeforeRowAdd(intRow)
            '            End If
            '        End If
            '    End If

            'End If

            ' ''If txt_Debit.Text = "" Then
            ' ''    txt_Debit.Text = "0.00"
            ' ''End If
            ' ''If txt_Credit.Text = "" Then
            ' ''    txt_Credit.Text = "0.00"
            ' ''End If

            If txtClosing.Text = "" Then
                txtClosing.Text = "0.00"
            End If

            If txtClosing.Text = "" Then
                txtClosing.Text = "0.00"
            End If
            Dim FAVoucherTypeID() As String
            FAVoucherTypeID = cboVoucherType.SelectedValue.Split(":")

            If FAVoucherTypeID(0) = 2 Then
                If dd_Actype_ID.Value = 2 Then
                    If txtPaidTo.Text = "" Then
                        txtPaidTo.Text = txt_LedgerName.UsrCtrlText
                        uplPadito.Update()
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowDelete(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowDelete
        Try
            Cancel = True

            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value
            Dim intIndex As Integer
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
            Dim dtBillRefSummary As DataTable
            dtBillRefSummary = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID), DataTable)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label) '

            For intIndex = dtBillRefSummary.Rows.Count - 1 To 0 Step -1
                If dtBillRefSummary.Rows(intIndex)("LedgerID") = dtDC.Rows(intRow)("LedgerID") Then
                    '''If dtBillRefSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("FA_VoucherDetailsID") Then
                    If dtBillRefSummary.Rows(intIndex)("AllowDeletion") = 1 Then
                        Cancel = False
                        lblerrmsg.Text = "Can't Delete.. Particulars Already Reffered"
                    End If
                End If
            Next

            sb_SubgridBeforeRowDelete(intRow)
            sb_BillRefBeforeRowDelete(intRow)
        Catch ex As Exception
            lblerrmsg1.Text = ex.Message
        End Try
        
    End Sub

    Public Sub BeforeRowEdit(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowEdit
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Debit As TextBox
            Dim txt_Credit As TextBox
            Dim ddACType As DropDownList
            ddACType = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
          
            Dim btn_Debit As Button
            btn_Debit = CType(headerRow.FindControl("btn_Debit"), Button)
            Dim btn_Credit As Button
            btn_Credit = CType(headerRow.FindControl("btn_Credit"), Button)

            txt_Debit = RepNull(CType(headerRow.FindControl("txt_Debit"), TextBox))
            txt_Credit = RepNull(CType(headerRow.FindControl("txt_Credit"), TextBox))

            Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)

            sb_SubgridBeforeRowEdit(intRow)
            sb_BillRefBeforeRowEdit(intRow)

            If Not IsDBNull(dtDCret.Rows(intRow)("ACType_Id")) Then
                If Val(dtDCret.Rows(intRow)("ACType_Id")) = 1 Then
                    txt_Debit.Enabled = False
                    txt_Credit.Enabled = True
                    Dim dblCredit As Double
                    dblCredit = RepZero(txt_Credit.Text)
                    txt_Credit.Text = Math.Round(dblCredit, 2)
                    'ddACType.Attributes.Add("disabled", "none")
                    btn_Debit.Enabled = False
                    btn_Credit.Enabled = True
                    objGridGen.sb_FocusTxt("txt_Credit", ParentObj, usrctrlSecondLevel)
                End If
                If Val(dtDCret.Rows(intRow)("ACType_Id")) = 2 Then
                    txt_Debit.Enabled = True
                    txt_Credit.Enabled = False

                    Dim dblDebit As Double
                    dblDebit = RepZero(txt_Debit.Text)
                    txt_Debit.Text = Math.Round(dblDebit, 2)

                    btn_Debit.Enabled = True
                    btn_Credit.Enabled = False
                    'ddACType.Attributes.Add("disabled", "none")
                    objGridGen.sb_FocusTxt("txt_Debit", ParentObj, usrctrlSecondLevel)
                End If
            End If

            'txt_LedgerName.UsrCtrlEnabled = False
            'txt_LedgerName.UsrCtrl_AcceptChanges()
            txt_LedgerName.CtrlEnabled(False)
            Dim pnlCostCentre As Panel = CType(ParentObj.Parent.FindControl("pnlCostCentre"), Panel)
            Dim UpnlCostCentre As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCostCentre"), UpdatePanel)

            pnlCostCentre.Style.Add("Display", "None")
            UpnlCostCentre.Update()

            Dim pnlBillReference As Panel = CType(ParentObj.Parent.FindControl("pnlBillReference"), Panel)
            Dim UpnlBillReference As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillReference"), UpdatePanel)

            pnlBillReference.Style.Add("Display", "None")
            UpnlBillReference.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub BeforeRowUpdate(ByVal intRow As Short, ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.BeforeRowUpdate
        Try

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_Debit As TextBox
            Dim txt_Credit As TextBox
            txt_Debit = CType(headerRow.FindControl("txt_Debit"), TextBox)
            txt_Credit = CType(headerRow.FindControl("txt_Credit"), TextBox)
            Dim txtClosing As TextBox = CType(headerRow.FindControl("txt_Closing"), TextBox)

            sb_SubgridBeforeRowUpdate(intRow)
            sb_BillRefBeforeRowUpdate(intRow)

            If txt_Debit.Text = "" Then
                txt_Debit.Text = ""
            End If
            If txt_Credit.Text = "" Then
                txt_Credit.Text = ""
            End If

            ' ''If txt_Debit.Text = "" Then
            ' ''    txt_Debit.Text = ""
            ' ''ElseIf txt_Debit.Text <> "" Then
            ' ''    Dim dblDebit As Double
            ' ''    dblDebit = RepZero(txt_Debit.Text)
            ' ''    txt_Debit.Text = Math.Round(dblDebit, 2)
            ' ''End If

            ' ''If txt_Credit.Text = "" Then
            ' ''    txt_Credit.Text = ""
            ' ''ElseIf txt_Credit.Text <> "" Then
            ' ''    Dim dblCredit As Double
            ' ''    dblCredit = RepZero(txt_Credit.Text)
            ' ''    txt_Credit.Text = Math.Round(dblCredit, 2)
            ' ''End If

            If txtClosing.Text = "" Then
                txtClosing.Text = ""
            End If

            Dim usrctrl As New UserControl
            usrctrl = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
            Dim usrctrl1 As New UserControl
            usrctrl1 = CType(usrctrl.FindControl("Secondlevel"), UserControl)

            'Dim txt_LedgerName As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)
            'txt_LedgerName.UsrCtrlEnabled = True
            'txt_LedgerName.UsrCtrl_AcceptChanges()

            Cancel = True

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub ControlClear(ByRef Cancel As Boolean) Implements ITIdeaGRIDEvents.ControlClear
        Try
            'If Cancel = False Then
            Cancel = False
            'Else
            'Cancel = True
            'End If
            sb_SubgridControlClear()
            sb_BillRefControlClear()

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)

            Dim ddACType As DropDownList
            Dim ddACType_id As HiddenField
            Dim hid_LedgerID As HiddenField
            Dim hid_BaseLedgerID As HiddenField
            Dim hid_FAVoucherTypeID As HiddenField
            Dim txt_Debit As TextBox
            Dim txt_Credit As TextBox
            Dim txt_Closing As TextBox
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim AMDVC As UserControl
            AMDVC = ParentObj.Parent.FindControl("AMDVC")
            ddACType = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
            ddACType_id = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
            hid_LedgerID = CType(headerRow.FindControl("txt_LedgerID"), HiddenField)
            hid_BaseLedgerID = CType(headerRow.FindControl("txt_BaseLedgerID"), HiddenField)
            hid_FAVoucherTypeID = CType(headerRow.FindControl("txt_FA_VoucherTypeID"), HiddenField)
            txt_Debit = CType(headerRow.FindControl("txt_Debit"), TextBox)
            txt_Credit = CType(headerRow.FindControl("txt_Credit"), TextBox)
            txt_Closing = CType(headerRow.FindControl("txt_Closing"), TextBox)
            Dim txtLedger As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_LedgerName"), Usr_Ctrl_SearchListVer2)
            ddACType.Items.Clear()
            ddACType.Enabled = True
            txtLedger.UsrCtrlText = ""
            txtLedger.UsrCtrlValue = ""
            txtLedger.UsrCtrl_AcceptChanges()
            hid_LedgerID.Value = "0"
            hid_FAVoucherTypeID.Value = "0"
            hid_BaseLedgerID.Value = "0"
            txt_Debit.Text = ""
            txt_Credit.Text = ""
            txt_Closing.Text = ""
            loadDropdown()
            'ddACType.Style.Add("disabled", "none")
            objGridGen.sb_FocusDDL("txt_LedgerName", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessVOCType", usrctrThirdLevel)
            ddACType.Attributes.Remove("disabled")
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try


    End Sub

    Public Function fnSessionNm() As String Implements ITIdeaGRIDEvents.fnSessionNm
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value
        Return "SessVOCType" & "_" & GUID
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control) Implements ITIdeaGRIDEvents.GetParentObj
        ParentObj = varParentObj
        usrctrThirdLevel = CType(ParentObj.FindControl("ThirdLevel"), UserControl)
        usrctrlSecondLevel = CType(usrctrThirdLevel.FindControl("Secondlevel"), usrctrl_IdeaGridVer21)
    End Sub

    Public Sub GridFill() Implements ITIdeaGRIDEvents.GridFill

        Dim dt As New DataTable
        Dim hiddiv As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hiddiv"), HtmlInputHidden)
        Dim UpdatePanelHidden As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdatePanelHidden"), UpdatePanel)
        Try
            'If Not (HttpContext.Current.Session("SessVOCType") Is Nothing) Then
            '    dt = CType(HttpContext.Current.Session("SessVOCType"), DataTable)
            'End If
            'If Not (HttpContext.Current.Session("FillGridret") Is Nothing) Then

            '    Dim strret As String = HttpContext.Current.Session("FillGridret")
            '    Dim strLedSplit() As String = strret.Split(":")
            '    Dim i As Int16

            '    If strLedSplit(3) = 1 Then
            '        hiddiv.Value = 1
            '        UpdatePanelHidden.Update()
            '    End If
            '    If strLedSplit(3) = 2 Then
            '        hiddiv.Value = 2
            '        UpdatePanelHidden.Update()
            '    End If
            '    Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm") & "='X'"
            '    dt.AcceptChanges()

            '    Dim dr As DataRow = dt.NewRow()
            '    dr("ACType") = strLedSplit(5)
            '    dr("ACType_id") = strLedSplit(6)
            '    dr("LedgerName") = strLedSplit(7)
            '    dr("LedgerID") = strLedSplit(2)
            '    dr("BaseLedgerID") = strLedSplit(3)
            '    dr("FA_VoucherDetailsID") = 0
            '    dr("Debit") = 0
            '    dr("Credit") = 0
            '    dr("Closing") = 0
            '    dr("ICURRENT_AMD") = "I"
            '    dt.Rows.Add(dr)
            '    dt.AcceptChanges()
            '    If (dt.Rows.Count >= 1) Then
            '        Dim drDel() As DataRow
            '        drDel = dt.Select(strCurrentMode)
            '        If (drDel.Length >= 1) Then
            '            For i = 0 To drDel.Length - 1
            '                Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(i))
            '                dt.Rows(delIndex).Delete()
            '            Next
            '        End If
            '        dt.AcceptChanges()
            '    End If
            '    HttpContext.Current.Session("SessVOCType") = dt
            'End If
            loadDropdown()
            DisabledGridAdd()
            objGridGen.sb_FocusDDL("txt_LedgerName", ParentObj, usrctrlSecondLevel)
            'objGridGen.sbSelectMaxUomScale("SessVOCType", usrctrThirdLevel)

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try


    End Sub

    Public Sub loadDropdown() Implements ITIdeaGRIDEvents.loadDropdown
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

        Dim dt As DataTable
        Dim ddACType As DropDownList = CType(headerRow.FindControl("dd_ACTypeId"), DropDownList)
        Dim ddACType_ID As HiddenField = CType(headerRow.FindControl("dd_ACType_Id"), HiddenField)
        Dim hid_Debit As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidDebit"), HtmlInputHidden)
        Dim hid_Credit As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidCredit"), HtmlInputHidden)
        Dim uplhid As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdatePanelHidden"), UpdatePanel)
        Dim txtDebit As TextBox = CType(headerRow.FindControl("txt_Debit"), TextBox)
        Dim txtCredit As TextBox = CType(headerRow.FindControl("txt_Credit"), TextBox)
        Dim txtClosing As TextBox = CType(headerRow.FindControl("txt_Closing"), TextBox)

        Dim hidAccType As HiddenField = CType(ParentObj.Parent.FindControl("hidAccType"), HiddenField)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim inti As Int16
        Dim intACType As Int16 = 0
        Dim intAmount As Double = 0
        Dim intCRAmt, intDRAmt As Double
        Dim lstACT As New ListItem
        lstACT = New ListItem("CR", 1)
        ddACType.Items.Add(lstACT)
        lstACT = New ListItem("DB", 2)
        ddACType.Items.Add(lstACT)
        'ddACType.SelectedValue = 1
        'ddACType_ID.Value = 1

        dt = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)

        Dim dr() As DataRow
        dr = dbac.fn_UpdateDetail_Dt_DX(dt)
        If dr.Length = 0 Then
            If (hidAccType.Value = 1) Then
                ddACType.SelectedValue = 1
                ddACType_ID.Value = 1
            Else
                ddACType.SelectedValue = 2
                ddACType_ID.Value = 2
            End If
        Else

            If dt.Rows.Count >= 1 Then
                If Not IsDBNull(dt.Rows(dt.Rows.Count - 1).Item("ACType_id")) Then
                    intACType = CInt(dt.Rows(dt.Rows.Count - 1).Item("ACType_id"))
                End If
                For inti = 0 To dt.Rows.Count - 1
                    If Not IsDBNull(dt.Rows(inti).Item("Credit")) Then
                        If dt.Rows(inti).Item("Credit") = "" Then
                            intCRAmt += 0
                        Else
                            intCRAmt += Math.Round(CDec(dt.Rows(inti).Item("Credit")), 2)
                            'intCRAmt = Math.Abs(intCRAmt)
                        End If
                    End If
                    If Not IsDBNull(dt.Rows(inti).Item("Debit")) Then
                        If dt.Rows(inti).Item("Debit") = "" Then
                            intDRAmt += 0
                        Else
                            intDRAmt += Math.Round(CDec(dt.Rows(inti).Item("Debit")), 2)
                        End If
                    End If
                Next
                hid_Debit.Value = Math.Round(intDRAmt, 2)
                hid_Credit.Value = Math.Round(intCRAmt, 2)

                uplhid.Update()

                intAmount = Math.Round(intCRAmt, 2) - Math.Round(intDRAmt, 2)
                If intACType = 1 Then
                    If CDbl(hid_Credit.Value) >= CDbl(hid_Debit.Value) Then
                        ddACType.SelectedIndex = 1
                        ddACType_ID.Value = 2
                        If intAmount < 0 Then
                            txtDebit.Text = Math.Round(intAmount, 2) * -1
                        Else
                            txtDebit.Text = Math.Round(intAmount, 2)
                            'txtDebit.Text = intAmount
                        End If
                    Else
                        ddACType.SelectedIndex = 0
                        ddACType_ID.Value = 1
                        If intAmount < 0 Then
                            txtCredit.Text = Math.Round(intAmount, 2) * -1
                        Else
                            txtCredit.Text = Math.Round(intAmount, 2)
                            'txtCredit.Text = intAmount
                        End If
                    End If
                Else
                    If CDbl(hid_Debit.Value) >= CDbl(hid_Credit.Value) Then
                        ddACType.SelectedIndex = 0
                        ddACType_ID.Value = 1
                        If intAmount < 0 Then
                            txtCredit.Text = Math.Round(intAmount, 2) * -1
                        Else
                            txtCredit.Text = Math.Round(intAmount, 2)
                        End If
                    Else
                        ddACType.SelectedIndex = 1
                        ddACType_ID.Value = 2
                        If intAmount < 0 Then
                            txtDebit.Text = Math.Round(intAmount, 2) * -1
                        Else
                            txtDebit.Text = Math.Round(intAmount, 2)
                        End If
                    End If
                End If

                'If txtDebit.Text = "0" Then
                '    txtDebit.Text = ""
                'End If
                'If txtCredit.Text = "0" Then
                '    txtCredit.Text = ""
                'End If

                If txtClosing.Text = "0" Then
                    txtClosing.Text = ""
                End If
            End If
        End If
        ddACType.Attributes.Remove("disabled")
        ' ''Dim btnpopup As Button = CType(headerRow.FindControl("btn_item"), Button)
        ' ''If Not ds Is Nothing Then
        ' ''    If CInt(ds.Tables("Voucher").Rows(0)("External")) = 1 Then
        ' ''        btnpopup.Style.Add("display", "none")
        ' ''    End If
        ' ''End If
    End Sub

    Public Sub HideCol() Implements ITIdeaGRIDEvents.HideCol

    End Sub

    Public Sub sb_ctrlEnable() Implements ITIdeaGRIDEvents.sb_ctrlEnable
        Dim gvbtnAdd As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnAdd"), Button)
        Dim gvbtnUpdate As Button = CType(usrctrlSecondLevel.FindControl("GridView_btnUpdate"), Button)
        Dim gvbtnClear As Button = CType(usrctrlSecondLevel.FindControl("btnClear"), Button)
        gvbtnAdd.Visible = True
        gvbtnUpdate.Visible = False
        gvbtnClear.Visible = True
        Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
        lblerrmsg = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim intIndex As Int16
        For intIndex = 0 To GVIdeaGrid.Rows.Count - 1
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
            GVIdeaGrid.Rows(intIndex).Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        Next
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 1).CssClass = "viscol"
        GVIdeaGrid.HeaderRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        GVIdeaGrid.FooterRow.Cells(GVIdeaGrid.Columns.Count - 2).CssClass = "viscol"
        gvbtnAdd.CssClass = "btn"
        gvbtnUpdate.CssClass = "btn"
        gvbtnClear.CssClass = "btn"
    End Sub

    Public Sub sb_SubgridBeforeRowAdd(ByVal intRow As Short)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value
        Dim intIndex As Integer
        Dim grdCostSummary As GridView = CType(ParentObj.Parent.FindControl("grdCostSummary"), GridView)
        Dim dtCostSummary As New DataTable
        dtCostSummary = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID), DataTable)
        Dim grdCostCentre As GridView = CType(ParentObj.Parent.FindControl("grdCostCentre"), GridView)
        Dim dtCostCentre As New DataTable
        dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
        Dim UpnlCostCentre As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCostCentre"), UpdatePanel)
        Dim UpnlCstCentSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCstCentSummary"), UpdatePanel)

        If dtCostCentre.Rows.Count > 0 Then
            For intIndex = 0 To dtCostCentre.Rows.Count - 1
                dtCostSummary.ImportRow(dtCostCentre.Rows(intIndex))
            Next
            dtCostSummary.AcceptChanges()
        End If
        dtCostCentre.Rows.Clear()
        dtCostCentre.AcceptChanges()
        'CostCentre Row Item
        HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre
        grdCostCentre.DataSource = dtCostCentre
        grdCostCentre.DataBind()
        UpnlCostCentre.Update()
        'CostCentre Summary
        HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID) = dtCostSummary
        grdCostSummary.DataSource = dtCostSummary
        grdCostSummary.DataBind()
        ' ''grdCostSummary.Style.Add("display", "table-cell")
        UpnlCstCentSummary.Update()
    End Sub

    Public Sub sb_SubgridBeforeRowDelete(ByVal intRow As Short)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value
        Dim intIndex As Integer
        Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
        Dim grdCostSummary As GridView = CType(ParentObj.Parent.FindControl("grdCostSummary"), GridView)
        Dim dtCostSummary As New DataTable
        dtCostSummary = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID), DataTable)
        Dim grdCostCentre As GridView = CType(ParentObj.Parent.FindControl("grdCostCentre"), GridView)
        Dim dtCostCentre As New DataTable
        dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
        Dim UpnlCostCentre As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCostCentre"), UpdatePanel)
        Dim UpnlCstCentSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCstCentSummary"), UpdatePanel)


        For intIndex = dtCostSummary.Rows.Count - 1 To 0 Step -1
            If dtCostSummary.Rows(intIndex)("LedgerID") = dtDC.Rows(intRow)("LedgerID") Then
                '''If dtCostSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("FA_VoucherDetailsID") Then
                If dtCostSummary.Rows(intIndex)("CCDetailID") = 0 Then
                    dtCostSummary.Rows(intIndex).Delete()
                    dtCostSummary.AcceptChanges()
                Else
                    dtCostSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                    dtCostSummary.AcceptChanges()
                End If
            End If
        Next
        'CostCentre Summary
        HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID) = dtCostSummary
        grdCostSummary.DataSource = dtCostSummary
        grdCostSummary.DataBind()
        UpnlCstCentSummary.Update()
    End Sub

    Public Sub sb_SubgridBeforeRowEdit(ByVal intRow As Short)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim intIndex As Integer
        Dim dtCostCentre As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
        dtCostCentre.Rows.Clear()
        dtCostCentre.AcceptChanges()
        Dim dtCostSummary As DataTable = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID), DataTable)
        Dim UpnlCostCentre As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCostCentre"), UpdatePanel)
        Dim dblAmount As Double
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim HidCostDbCrAmt As HiddenField = CType(ParentObj.Parent.FindControl("HidCostDbCrAmt"), HiddenField)
        Dim hid_RowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RowEdit"), HiddenField)
        Dim UpdHid As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdHid"), UpdatePanel)

        Try

            For intIndex = 0 To dtCostSummary.Rows.Count - 1
                If RepNull(dtCostSummary.Rows(intIndex)("LedgerID")) = RepNull(dtDCret.Rows(intRow)("LedgerID")) Then
                    dtCostCentre.ImportRow(dtCostSummary.Rows(intIndex))
                End If
            Next
            dtCostCentre.AcceptChanges()

            If dtCostCentre.Rows.Count > 0 Then
                For intIndex = 0 To dtCostCentre.Rows.Count - 1
                    If dtCostCentre.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                        dtCostCentre.Rows(intIndex)("ICURRENT_AMD") = "U"
                        dblAmount = dblAmount + dtCostCentre.Rows(intIndex)("Amount")
                    End If
                Next

                dtCostCentre.AcceptChanges()
                HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre

                hid_RowEdit.Value = "1"
            Else
                hid_RowEdit.Value = "0"
            End If

            HidCostDbCrAmt.Value = dblAmount
            UpdHid.Update()
            UpnlCostCentre.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SubgridBeforeRowUpdate(ByVal intRow As Short)

        Try
            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value

            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim grdCostSummary As GridView = CType(ParentObj.Parent.FindControl("grdCostSummary"), GridView)
            Dim dtCostSummary As New DataTable
            dtCostSummary = CType(HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID), DataTable)
            Dim grdCostCentre As GridView = CType(ParentObj.Parent.FindControl("grdCostCentre"), GridView)
            Dim dtCostCentre As New DataTable
            dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
            Dim UpnlCostCentre As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCostCentre"), UpdatePanel)
            Dim UpnlCstCentSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCstCentSummary"), UpdatePanel)

            If dtCostCentre.Rows.Count > 0 Then

                For intIndexJ = 0 To dtCostSummary.Rows.Count - 1
                    For intIndex = 0 To dtCostCentre.Rows.Count - 1
                        If dtCostCentre.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                            If dtCostSummary.Rows(intIndexJ)("CCDetailID") > 0 Then
                                If dtCostSummary.Rows(intIndexJ)("CostCentreID") = dtCostCentre.Rows(intIndex)("CostCentreID") And dtCostSummary.Rows(intIndexJ)("LedgerID") = dtCostCentre.Rows(intIndex)("LedgerID") Then
                                    '''If dtCostSummary.Rows(intIndexJ)("CostCentreID") = dtCostCentre.Rows(intIndex)("CostCentreID") Then
                                    dtCostSummary.Rows(intIndexJ)("CostCentreName") = dtCostCentre.Rows(intIndex)("CostCentreName")
                                    dtCostSummary.Rows(intIndexJ)("Amount") = dtCostCentre.Rows(intIndex)("Amount")
                                    dtCostSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtCostCentre.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            Else
                                If dtCostSummary.Rows(intIndexJ)("VoucherDetailID") = dtCostCentre.Rows(intIndex)("VoucherDetailID") And dtCostSummary.Rows(intIndexJ)("CostCentreName") = dtCostCentre.Rows(intIndex)("CostCentreName") Then
                                    dtCostSummary.Rows(intIndexJ)("CostCentreName") = dtCostCentre.Rows(intIndex)("CostCentreName")
                                    dtCostSummary.Rows(intIndexJ)("Amount") = dtCostCentre.Rows(intIndex)("Amount")
                                    dtCostSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtCostCentre.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            End If
                        End If
                    Next
                Next

                For intIndex = 0 To dtCostCentre.Rows.Count - 1
                    ''If dtCostCentre.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                    ''    dtCostSummary.ImportRow(dtCostCentre.Rows(intIndex))
                    ''End If
                    If dtCostCentre.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtCostCentre.Rows(intIndex)("Amount")) > 0 And dtCostCentre.Rows(intIndex)("CostCentreName") <> "" Then
                            dtCostSummary.ImportRow(dtCostCentre.Rows(intIndex))
                            dtCostSummary.AcceptChanges()
                        End If
                    End If
                Next
                dtCostSummary.AcceptChanges()
            End If
            dtCostCentre.Rows.Clear()
            dtCostCentre.AcceptChanges()
            'CostCentre No Row Item
            HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre
            grdCostCentre.DataSource = dtCostCentre
            grdCostCentre.DataBind()
            UpnlCostCentre.Update()

            'CostCentre Summary
            If Not HttpContext.Current.Session("CostCentreSummDelFlag" + "_" + GUID) Is Nothing Then

                Dim strDel As String = HttpContext.Current.Session("CostCentreSummDelFlag" + "_" + GUID)
                Dim strDelSummaryFlag() As String = strDel.Split(",")
                Dim inti, intJ, intk As Integer
                intk = dtCostSummary.Rows.Count - 1
                For inti = intk To 0 Step -1
                    For intJ = 0 To strDelSummaryFlag.Length - 1
                        If CInt(dtCostSummary.Rows(inti)("CostCentreID")) = CInt(strDelSummaryFlag(intJ)) Then
                            dtCostSummary.Rows(inti).Delete()
                            dtCostSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next
                dtCostSummary.AcceptChanges()
            End If

            HttpContext.Current.Session("CostCentreSummDelFlag" + "_" + GUID) = Nothing
            HttpContext.Current.Session("DT_VoucherCostSummary" + "_" + GUID) = dtCostSummary
            grdCostSummary.DataSource = dtCostSummary
            grdCostSummary.DataBind()
            UpnlCstCentSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_SubgridControlClear()
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim grdCostCentre As GridView = CType(ParentObj.Parent.FindControl("grdCostCentre"), GridView)
        Dim lblQtyErrMsg As Label = CType(Me.ParentObj.FindControl("lblQtyErrMsg"), Label)

        Dim dtCostCentre As New DataTable
        dtCostCentre = CType(HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID), DataTable)
        Dim UpnlCostCentre As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlCostCentre"), UpdatePanel)
        Dim pnlCostCentre As Panel = CType(ParentObj.Parent.FindControl("pnlCostCentre"), Panel)
        If Not dtCostCentre Is Nothing Then
            dtCostCentre.Rows.Clear()
            dtCostCentre.AcceptChanges()
        End If
        lblQtyErrMsg.Text = ""
        HttpContext.Current.Session("DT_VoucherCostCentre" + "_" + GUID) = dtCostCentre
        grdCostCentre.DataSource = dtCostCentre
        grdCostCentre.DataBind()
        pnlCostCentre.Style.Add("display", "none")
        UpnlCostCentre.Update()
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

    Private Function RepZero(ByVal DtField As Object)
        Try
            ''If IsDBNull(DtField) Then

            If (IsDBNull(DtField) Or (DtField) = "") Then
                DtField = 0
                Return DtField
            Else
                Return DtField
            End If

        Catch ex As Exception
            Return DtField = 0
        End Try
    End Function

    Public Sub sb_BillRefAfterGridLoad()
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Try
            Dim UpnlBillRefSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillRefSummary"), UpdatePanel)
            Dim grdBillRefSummary As GridView = CType(ParentObj.Parent.FindControl("grdBillRefSummary"), GridView)
            Dim dtBillRefSummary As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID), DataTable)
            grdBillRefSummary.DataSource = dtBillRefSummary
            grdBillRefSummary.DataBind()
            UpnlBillRefSummary.Update()
        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try
        
    End Sub
    Public Sub sb_BillRefBeforeRowAdd(ByVal intRow As Short)
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Try
            Dim intIndex As Integer
            Dim grdBillRefSummary As GridView = CType(ParentObj.Parent.FindControl("grdBillRefSummary"), GridView)
            Dim dtBillRefSummary As New DataTable
            dtBillRefSummary = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID), DataTable)
            Dim grdBillReference As GridView = CType(ParentObj.Parent.FindControl("grdBillReference"), GridView)
            Dim dtBillReference As New DataTable
            dtBillReference = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
            Dim UpnlBillReference As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillReference"), UpdatePanel)
            Dim UpnlBillRefSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillRefSummary"), UpdatePanel)
            Dim pnlBillRefSummary As Panel = CType(ParentObj.Parent.FindControl("pnlBillRefSummary"), Panel)
            If dtBillReference.Rows.Count > 0 Then
                For intIndex = 0 To dtBillReference.Rows.Count - 1
                    If dtBillReference.Rows(intIndex)("ParticularsName") <> "" Then
                        dtBillRefSummary.ImportRow(dtBillReference.Rows(intIndex))
                    End If
                Next
                dtBillRefSummary.AcceptChanges()
            End If
            dtBillReference.Rows.Clear()
            dtBillReference.AcceptChanges()
            'BillReference Row Item
            HttpContext.Current.Session("DT_BillReference" + "_" + GUID) = dtBillReference
            grdBillReference.DataSource = dtBillReference
            grdBillReference.DataBind()
            UpnlBillReference.Update()
            'BillReference Summary
            HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID) = dtBillRefSummary

            grdBillRefSummary.DataSource = dtBillRefSummary
            grdBillRefSummary.DataBind()
            ' ''pnlBillRefSummary.Style.Add("Display", "table-cell")
            UpnlBillRefSummary.Update()
        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try
        
    End Sub

    Public Sub sb_BillRefBeforeRowDelete(ByVal intRow As Short)
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Try
            Dim intIndex As Integer
            Dim dtDC As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
            Dim grdBillRefSummary As GridView = CType(ParentObj.Parent.FindControl("grdBillRefSummary"), GridView)
            Dim dtBillRefSummary As DataTable
            dtBillRefSummary = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID), DataTable)
            Dim grdBillReference As GridView = CType(ParentObj.Parent.FindControl("grdBillReference"), GridView)
            Dim dtBillReference As New DataTable
            dtBillReference = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
            Dim UpnlBillReference As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillReference"), UpdatePanel)
            Dim UpnlBillRefSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillRefSummary"), UpdatePanel)
            Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label) '

            For intIndex = dtBillRefSummary.Rows.Count - 1 To 0 Step -1
                If dtBillRefSummary.Rows(intIndex)("LedgerID") = dtDC.Rows(intRow)("LedgerID") Then
                    '''If dtBillRefSummary.Rows(intIndex)("VoucherDetailID") = dtDC.Rows(intRow)("FA_VoucherDetailsID") Then
                    If dtBillRefSummary.Rows(intIndex)("AllowDeletion") = 0 Then
                        If dtBillRefSummary.Rows(intIndex)("FA_VoucherBRID") = 0 Then
                            dtBillRefSummary.Rows(intIndex).Delete()
                            dtBillRefSummary.AcceptChanges()
                        Else
                            dtBillRefSummary.Rows(intIndex)("ICURRENT_AMD") = "D"
                            dtBillRefSummary.AcceptChanges()
                        End If
                    Else
                        lblerrmsg.Text = "Can't Delete.. Particulars Already Reffered"
                    End If
                   
                End If
            Next
            'CostCentre Summary
            HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID) = dtBillRefSummary
            grdBillRefSummary.DataSource = dtBillRefSummary
            grdBillRefSummary.DataBind()
            UpnlBillRefSummary.Update()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub sb_BillRefBeforeRowEdit(ByVal intRow As Short)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Dim dtDCret As DataTable = CType(HttpContext.Current.Session("SessVOCType" + "_" + GUID), DataTable)
        Dim hidid As HtmlInputHidden = CType(ParentObj.Parent.FindControl("hidid"), HtmlInputHidden)
        Dim intIndex As Integer
        Dim dtBillReference As DataTable = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
        dtBillReference.Rows.Clear()
        dtBillReference.AcceptChanges()
        Dim dtBillRefSummary As DataTable = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID), DataTable)
        Dim UpnlBillReference As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillReference"), UpdatePanel)
        Dim dblAmount As Double
        Dim lblerrmsg As Label = CType(usrctrlSecondLevel.FindControl("lblerrmsg"), Label)
        Dim HidBillRefDbCrAmt As HiddenField = CType(ParentObj.Parent.FindControl("HidBillRefDbCrAmt"), HiddenField)
        Dim HidFillRefPopUp As HiddenField = CType(ParentObj.Parent.FindControl("HidFillRefPopUp"), HiddenField)
        Dim hid_RefRowEdit As HiddenField = CType(ParentObj.Parent.FindControl("hid_RefRowEdit"), HiddenField)
        Dim UpdHid As UpdatePanel = CType(ParentObj.Parent.FindControl("UpdHid"), UpdatePanel)

        Try

            For intIndex = 0 To dtBillRefSummary.Rows.Count - 1
                If RepNull(dtBillRefSummary.Rows(intIndex)("LedgerID")) = RepNull(dtDCret.Rows(intRow)("LedgerID")) Then
                    dtBillReference.ImportRow(dtBillRefSummary.Rows(intIndex))
                End If
            Next
            dtBillReference.AcceptChanges()

            If dtBillReference.Rows.Count > 0 Then
                For intIndex = 0 To dtBillReference.Rows.Count - 1
                    If dtBillReference.Rows(intIndex)("ICURRENT_AMD") <> "D" Then
                        dtBillReference.Rows(intIndex)("ICURRENT_AMD") = "U"
                        dblAmount = dblAmount + dtBillReference.Rows(intIndex)("Amount")
                    End If
                Next

                dtBillReference.AcceptChanges()
                HttpContext.Current.Session("DT_BillReference" + "_" + GUID) = dtBillReference

                hid_RefRowEdit.Value = "1"
            Else
                hid_RefRowEdit.Value = "0"
            End If
            HidFillRefPopUp.value = "1"
            HidBillRefDbCrAmt.Value = dblAmount
            UpdHid.Update()
            UpnlBillReference.Update()

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_BillRefBeforeRowUpdate(ByVal intRow As Short)
        Try
            Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
            Dim GUID As String = hidGUID.Value
            Dim intIndex As Integer
            Dim intIndexJ As Integer
            Dim grdBillRefSummary As GridView = CType(ParentObj.Parent.FindControl("grdBillRefSummary"), GridView)
            Dim dtBillRefSummary As New DataTable
            dtBillRefSummary = CType(HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID), DataTable)
            Dim grdBillReference As GridView = CType(ParentObj.Parent.FindControl("grdBillReference"), GridView)
            Dim dtBillReference As New DataTable
            dtBillReference = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
            Dim UpnlBillReference As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillReference"), UpdatePanel)
            Dim UpnlBillRefSummary As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillRefSummary"), UpdatePanel)

            Dim GVIdeaGrid As GridView = CType(usrctrlSecondLevel.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txt_LedgerID As HiddenField = CType(headerRow.FindControl("txt_LedgerID"), HiddenField)

            If dtBillReference.Rows.Count > 0 Then

                For intIndexJ = 0 To dtBillRefSummary.Rows.Count - 1
                    For intIndex = 0 To dtBillReference.Rows.Count - 1
                        If dtBillReference.Rows(intIndex)("ICURRENT_AMD") <> "I" Then
                            If dtBillRefSummary.Rows(intIndexJ)("FA_VoucherBRID") > 0 Then
                                If dtBillRefSummary.Rows(intIndexJ)("ParticularsName") = dtBillReference.Rows(intIndex)("ParticularsName") And dtBillRefSummary.Rows(intIndexJ)("LedgerID") = dtBillReference.Rows(intIndex)("LedgerID") Then
                                    '''If dtBillRefSummary.Rows(intIndexJ)("ParticularsID") = dtBillReference.Rows(intIndex)("ParticularsID") Then
                                    dtBillRefSummary.Rows(intIndexJ)("ParticularsName") = dtBillReference.Rows(intIndex)("ParticularsName")
                                    dtBillRefSummary.Rows(intIndexJ)("Amount") = dtBillReference.Rows(intIndex)("Amount")
                                    dtBillRefSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtBillReference.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            Else
                                If dtBillRefSummary.Rows(intIndexJ)("VoucherDetailID") = dtBillReference.Rows(intIndex)("VoucherDetailID") And dtBillRefSummary.Rows(intIndexJ)("ParticularsName") = dtBillReference.Rows(intIndex)("ParticularsName") Then
                                    dtBillRefSummary.Rows(intIndexJ)("ParticularsName") = dtBillReference.Rows(intIndex)("ParticularsName")
                                    dtBillRefSummary.Rows(intIndexJ)("Amount") = dtBillReference.Rows(intIndex)("Amount")
                                    dtBillRefSummary.Rows(intIndexJ)("ICURRENT_AMD") = dtBillReference.Rows(intIndex)("ICURRENT_AMD")
                                End If
                            End If
                        End If
                    Next
                Next

                For intIndex = 0 To dtBillReference.Rows.Count - 1
                    ''If dtBillReference.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                    ''    dtBillRefSummary.ImportRow(dtBillReference.Rows(intIndex))
                    ''End If
                    If dtBillReference.Rows(intIndex)("ICURRENT_AMD") = "I" Then
                        If Val(dtBillReference.Rows(intIndex)("Amount")) > 0 And dtBillReference.Rows(intIndex)("ParticularsName") <> "" Then
                            dtBillRefSummary.ImportRow(dtBillReference.Rows(intIndex))
                            dtBillRefSummary.AcceptChanges()
                        End If
                    End If
                Next
                dtBillRefSummary.AcceptChanges()
            Else
                If Not dtBillRefSummary Is Nothing Then
                    If dtBillRefSummary.Rows.Count > 0 Then
                        For intIndexJ = 0 To dtBillRefSummary.Rows.Count - 1
                            If dtBillRefSummary.Rows(intIndexJ)("LedgerID") = txt_LedgerID.Value Then
                                dtBillRefSummary.Rows(intIndexJ)("ICURRENT_AMD") = "D"
                            End If
                        Next
                    End If
                    dtBillRefSummary.AcceptChanges()
                End If
            End If

            dtBillReference.Rows.Clear()
            dtBillReference.AcceptChanges()
            'BillReference No Row Item
            HttpContext.Current.Session("DT_BillReference" + "_" + GUID) = dtBillReference
            grdBillReference.DataSource = dtBillReference
            grdBillReference.DataBind()
            UpnlBillReference.Update()

            'BillReference Summary
            If Not HttpContext.Current.Session("BillRefSummDelFlag" + "_" + GUID) Is Nothing Then

                Dim strDel As String = HttpContext.Current.Session("BillRefSummDelFlag" + "_" + GUID)
                Dim strDelSummaryFlag() As String = strDel.Split(",")
                Dim inti, intJ, intk As Integer
                intk = dtBillRefSummary.Rows.Count - 1
                For inti = intk To 0 Step -1
                    For intJ = 0 To strDelSummaryFlag.Length - 1
                        ' ''If CInt(dtBillRefSummary.Rows(inti)("ParticularsID")) = CInt(strDelSummaryFlag(intJ)) Then
                        If dtBillRefSummary.Rows(inti)("ParticularsID") = strDelSummaryFlag(intJ) Then
                            dtBillRefSummary.Rows(inti).Delete()
                            dtBillRefSummary.AcceptChanges()
                            Exit For
                        End If
                    Next
                Next
                dtBillRefSummary.AcceptChanges()
            End If

            HttpContext.Current.Session("BillRefSummDelFlag" + "_" + GUID) = Nothing
            HttpContext.Current.Session("DT_BillRefSummary" + "_" + GUID) = dtBillRefSummary
            grdBillRefSummary.DataSource = dtBillRefSummary
            grdBillRefSummary.DataBind()
            UpnlBillRefSummary.Update()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try

    End Sub

    Public Sub sb_BillRefControlClear()
        Dim lblRefErrMsg As Label = CType(Me.ParentObj.FindControl("lblRefErrMsg"), Label)
        Dim hidGUID As HiddenField = CType(ParentObj.Parent.FindControl("hidGUID"), HiddenField) ''''''--------FOR SESSION HANDLING -@ 05-Jul-2024---------''''''
        Dim GUID As String = hidGUID.Value

        Try
            Dim grdBillReference As GridView = CType(ParentObj.Parent.FindControl("grdBillReference"), GridView)
            Dim dtBillReference As New DataTable
            Dim UpnlBillReference As UpdatePanel = CType(ParentObj.Parent.FindControl("UpnlBillReference"), UpdatePanel)
            Dim pnlBillReference As Panel = CType(ParentObj.Parent.FindControl("pnlBillReference"), Panel)

            dtBillReference = CType(HttpContext.Current.Session("DT_BillReference" + "_" + GUID), DataTable)
            If Not dtBillReference Is Nothing Then
                dtBillReference.Rows.Clear()
                dtBillReference.AcceptChanges()
            End If
            lblRefErrMsg.Text = ""
            HttpContext.Current.Session("DT_BillReference" + "_" + GUID) = dtBillReference
            grdBillReference.DataSource = dtBillReference
            grdBillReference.DataBind()
            pnlBillReference.Style.Add("display", "none")
            UpnlBillReference.Update()
        Catch ex As Exception
            lblRefErrMsg.Text = ex.Message
        End Try

    End Sub
End Class
