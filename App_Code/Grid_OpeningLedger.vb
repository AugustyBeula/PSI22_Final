Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_OpeningLedger
    Dim ParentObj As System.Web.UI.Control
    Dim dbac As New DBAccess.DBAccess
    Public Sub sb_LoadItems(ByVal GVIdeaGrid As GridView, ByVal hid_id As String, ByVal lblerrmsg As Label)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim dbac As New DBAccess.DBAccess

            Dim strparam As String
            'Dim txtLedger As TextBox
            Dim txtLedgerid As HiddenField
            Dim txtAmount As TextBox
            Dim ddLedType As DropDownList
            Dim ddLedType_ID As HiddenField
            Dim LedTypeID As HiddenField
            Dim txtOpeningId As HiddenField
            Dim txtDelFlg As HiddenField
            Dim ds1 As New DataSet
            Dim txtLedger As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Ledger"), Usr_Ctrl_SearchListVer2)



            'txtLedger = CType(headerRow.FindControl("txt_Ledger"), TextBox)
            txtLedgerid = CType(headerRow.FindControl("txt_Ledgerid"), HiddenField)
            txtAmount = CType(headerRow.FindControl("txt_Amount"), TextBox)

            ddLedType = CType(headerRow.FindControl("dd_LedType"), DropDownList)
            ddLedType_ID = CType(headerRow.FindControl("dd_LedType_ID"), HiddenField)
            LedTypeID = CType(headerRow.FindControl("LedType_ID"), HiddenField)

            txtOpeningId = CType(headerRow.FindControl("txt_OpeningId"), HiddenField)
            txtDelFlg = CType(headerRow.FindControl("txt_DelFlg"), HiddenField)
            ddLedType.Items.Clear()
            Dim ds As DataSet = New DataSet()
            Dim lblemsg As New Label
            Dim lstACT As New ListItem
            lstACT = New ListItem("CR", 1)
            ddLedType.Items.Add(lstACT)
            lstACT = New ListItem("DB", 2)
            ddLedType.Items.Add(lstACT)
            'strparam = ""
            'strparam = dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtLedger.UsrCtrlText, 0)
            'ds1 = dbac.fn_sp_DataSetTblNm("SP_01044_S_LedgerName", strparam, "ledname")
            'If Not ds1 Is Nothing Then
            '    If (ds1.Tables("ledname").Rows.Count > 0) Then
            '        txtLedgerid.Value = ds1.Tables("ledname").Rows(0)("FA_LedgerID")
            '        lblerrmsg.Text = ""
            '    Else
            '        txtLedgerid.Value = 0
            '        lblerrmsg.Text = "This Ledger does't exist"
            '    End If
            'End If
            'Dim strsplit As String = txtLedgerid.Value
            'Dim strLedID() As String = strsplit.Split(":")
            'NATHAN IDEATEC 1-7-2008
            Dim cboBranchId As DropDownList = CType(ParentObj.Parent.FindControl("cboBranchName"), DropDownList)
            strparam = ""
            strparam = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranchId.SelectedValue, 1) 'HttpContext.Current.Session("Branchid"), 1)
            'NATHAN IDEATEC 1-7-2008
            strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("Finyear"), 1)
            'strparam &= dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, HttpContext.Current.Session("offset"), 1)
            strparam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, txtLedgerid.Value, 0)
            ds = dbac.fn_sp_DataSetTblNm("SP_01043_S_OpenLedger", strparam, "Openled")

            If Not ds Is Nothing Then
                If (ds.Tables("Openled").Rows.Count > 0) Then

                    'NATHAN IDEATEC 1-7-2008
                    Dim dblAmount As Double
                    If Not IsDBNull((ds.Tables("Openled").Rows(0)("Amount"))) Then
                        dblAmount = (ds.Tables("Openled").Rows(0)("Amount"))
                    Else
                        dblAmount = 0
                    End If

                    If dblAmount < 0 Then
                        ddLedType.SelectedValue = 1
                        ddLedType_ID.Value = 1
                    Else
                        ddLedType.SelectedValue = 2
                        ddLedType_ID.Value = 2
                    End If
                    'NATHAN IDEATEC 1-7-2008
                    'If Not IsDBNull(ds.Tables("Openled").Rows(0)("Ledger")) Then
                    '    txtLedger.Text = ds.Tables("Openled").Rows(0)("Ledger")
                    'Else
                    '    txtLedger.Text = ""
                    'End If

                    'If Not IsDBNull(ds.Tables("Openled").Rows(0)("LedgerId")) Then
                    '    txtLedgerid.Value = ds.Tables("Openled").Rows(0)("LedgerId")
                    'Else
                    '    txtLedgerid.Value = 0
                    'End If


                    If Not IsDBNull(ds.Tables("Openled").Rows(0)("Amount")) Then
                        txtAmount.Text = Math.Abs(ds.Tables("Openled").Rows(0)("Amount"))
                    Else
                        txtAmount.Text = ""
                    End If


                    'If Not IsDBNull(ds.Tables("Openled").Rows(0)("LedType")) Then
                    '    ddLedType.Text = ds.Tables("Openled").Rows(0)("LedType")
                    'Else
                    '    ddLedType.Text = ""
                    'End If



                    If Not IsDBNull(ds.Tables("Openled").Rows(0)("OpeningID")) Then
                        txtOpeningId.Value = ds.Tables("Openled").Rows(0)("OpeningID")
                    Else
                        txtOpeningId.Value = "0"
                    End If

                    If Not IsDBNull(ds.Tables("Openled").Rows(0)("AllowDeletion")) Then
                        txtDelFlg.Value = ds.Tables("Openled").Rows(0)("AllowDeletion")
                    Else
                        txtDelFlg.Value = "0"
                    End If

                Else
                    txtAmount.Text = "0"
                    txtOpeningId.Value = "0"
                    txtDelFlg.Value = "0"
                End If
                Dim srcScriptManager As ScriptManager = CType(ParentObj.Parent.FindControl("ScriptManager1"), ScriptManager)
                srcScriptManager.SetFocus(txtAmount)
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal hid_id As String, ByVal lblerrmsg As Label)
        Try
            Dim dbac As New DBAccess.DBAccess
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable
            Dim ddLedType As DropDownList
            Dim hidLedType_ID As HiddenField
            ddLedType = CType(headerRow.FindControl("dd_LedType"), DropDownList)
            hidLedType_ID = CType(headerRow.FindControl("txt_Ledgerid"), HiddenField)
            ddLedType.Items.Clear()
            Dim lstACT As New ListItem
            lstACT = New ListItem("CR", 1)
            ddLedType.Items.Add(lstACT)
            lstACT = New ListItem("DB", 2)
            ddLedType.Items.Add(lstACT)

            If (hid_id <> "0" And hid_id <> Nothing) Then
                Dim ds As DataSet
                Dim strData As String = ""
                strData = dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id, 1)
                strData &= dbac.fn_concat("FA_FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)

                ds = dbac.fn_sp_DataSet("SP_FA_01046_S_OpeningLedger", strData)
                dt = ds.Tables(0)
                HttpContext.Current.Session("SessOpenLed" + "_" + GID) = dt
            End If

            Dim i As Integer, bolAllowDelete As Boolean

            For i = 0 To dt.Rows.Count - 1
                If dt.Rows(i)("AllowDeletion") = 1 Then
                    bolAllowDelete = False
                    Exit For
                Else
                    bolAllowDelete = True

                End If
            Next
            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'If Not bolAllowDelete Then
            '    Dim btnDelete As HtmlInputButton
            '    btnDelete = CType(amdvc.findcontrol("btnDel"), HtmlInputButton)
            '    btnDelete.Disabled = True
            'End If

            'Dim hidRightsRate As HiddenField
            'hidRightsRate = amdvc.FindControl("hid_Rate")

            'If (hidRightsRate.Value.ToLower = "y") Then
            '    '     txt_Rate.Attributes.Remove("disabled")
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            'End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Function fn_SelectUOMScale() As String
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            Dim dt As New DataTable
            dt = HttpContext.Current.Session("SessOpenLed" + "_" + GID)

        Catch ex As Exception
            Return "-1"
        End Try
    End Function

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
        ParentObj = varParentObj
    End Sub

    Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
        Dim GID As String = hidGID.Value
        Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Ledgerid"), HiddenField)
        Dim dt As DataTable = CType(HttpContext.Current.Session("SessOpenLed" + "_" + GID), DataTable)
        Dim dritem() As DataRow
        If dt.Rows.Count > 0 Then
            dritem = dt.Select("LedgerId=" & txtitemid.Value)
            If (dritem.Length >= 1) Then
                Cancel = False
                lblerrmsg.Text = "Ledger - Duplication"
            End If
        End If
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal lblerrmsg As Label)
        Try
            Cancel = True

            ''    Dim GVIdeaGrid As GridView
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)


            'Dim hidRightsRate As HiddenField
            'Dim txt_Rate As TextBox
            'Dim amdvc As Object
            'amdvc = ParentObj.Parent.FindControl("AMDVC")
            'hidRightsRate = amdvc.FindControl("hid_Rate")
            'txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            'If (hidRightsRate.Value.ToLower = "y") Then
            'Else
            '    txt_Rate.Attributes.Remove("disabled")
            '    txt_Rate.Attributes.Add("disabled", True)
            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sbgridFill(ByVal lblerrmsg As Label)
        Dim dt As New DataTable
        Try
            Dim hidGID As HiddenField = CType(ParentObj.Parent.FindControl("hidGID"), HiddenField)
            Dim GID As String = hidGID.Value
            If Not (HttpContext.Current.Session("SessOpenLed" + "_" + GID) Is Nothing) Then
                dt = CType(HttpContext.Current.Session("SessOpenLed" + "_" + GID), DataTable)
            End If
            If Not (HttpContext.Current.Session("FillGridOpen" + "_" + GID) Is Nothing) Then
                Dim strret As String = HttpContext.Current.Session("FillGridOpen" + "_" + GID)
                Dim strLedSplit() As String = strret.Split(":")
                Dim inti As Integer
                Dim strCurrentMode = ConfigurationManager.AppSettings("ModeFlagNm") & "='X'"
                dt.AcceptChanges()
                Dim dr As DataRow = dt.NewRow()
                dr("LedType") = "DB"
                dr("LedType_id") = 2
                dr("Ledger") = strLedSplit(5)
                dr("LedgerId") = strLedSplit(3)
                dr("OpeningID") = 0
                dr("Amount") = 0
                dr("AllowDeletion") = 0
                dr("ICURRENT_AMD") = "I"
                dt.Rows.Add(dr)
                dt.AcceptChanges()
                If (dt.Rows.Count >= 1) Then
                    Dim drDel() As DataRow
                    drDel = dt.Select(strCurrentMode)
                    If (drDel.Length >= 1) Then
                        For inti = 0 To drDel.Length - 1
                            Dim delIndex As Int16 = dt.Rows.IndexOf(drDel(inti))
                            dt.Rows(delIndex).Delete()
                        Next
                    End If
                    dt.AcceptChanges()
                End If
                dt.AcceptChanges()
                HttpContext.Current.Session("SessOpenLed" + "_" + GID) = dt
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_ControlClear(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
        Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
        Dim txtLedgerid As HiddenField
        Dim txtAmount As TextBox
        Dim ddLedType As DropDownList
        Dim ddLedType_ID As HiddenField
        Dim txtOpeningId As HiddenField
        Dim txtDelFlg As HiddenField
        Dim ds1 As New DataSet
        Dim pnlgrid As UpdatePanel = CType(ParentObj.Parent.FindControl("pnlGrid"), UpdatePanel)
        Dim txtLedger As Usr_Ctrl_SearchListVer2 = CType(headerRow.FindControl("txt_Ledger"), Usr_Ctrl_SearchListVer2)

        txtLedgerid = CType(headerRow.FindControl("txt_Ledgerid"), HiddenField)
        txtAmount = CType(headerRow.FindControl("txt_Amount"), TextBox)
        ddLedType = CType(headerRow.FindControl("dd_LedType"), DropDownList)
        ddLedType_ID = CType(headerRow.FindControl("dd_LedType_ID"), HiddenField)
        txtOpeningId = CType(headerRow.FindControl("txt_OpeningId"), HiddenField)
        txtDelFlg = CType(headerRow.FindControl("txt_DelFlg"), HiddenField)
        ddLedType.Items.Clear()
        txtLedger.UsrCtrlText = ""
        txtLedger.UsrCtrlValue = ""
        txtLedger.UsrCtrl_AcceptChanges()
        txtAmount.Text = ""
        ddLedType_ID.Value = ""
        txtOpeningId.Value = ""
        txtDelFlg.Value = ""
        Dim lstACT As New ListItem
        lstACT = New ListItem("CR", 1)
        ddLedType.Items.Add(lstACT)
        lstACT = New ListItem("DB", 2)
        ddLedType.Items.Add(lstACT)
        ddLedType_ID.Value = 1
        ' pnlgrid.Update()
    End Sub
End Class
