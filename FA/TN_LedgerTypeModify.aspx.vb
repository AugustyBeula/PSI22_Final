Imports System.Data
Partial Class FA_TN_LedgerTypeModify
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex, intADelet As Int16
    Dim dsCRLedgerType As New DataSet
    Dim dsDBLedgerType As New DataSet
    Dim strcon As String = ConfigurationManager.AppSettings("sqlConnection")
    Dim strParam As String = ""
    Dim conStr As String = ConfigurationManager.AppSettings("ConnectionInfo").ToString

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "test", "<script language='javascript'>RequestHandlerload();</script>")
           
            hidyear.Value = Session("Finyear")

            'If Not IsPostBack Then
            '    If (Not Request.QueryString("id") Is Nothing) Then
            '        hidid.Value = Request.QueryString("id").ToString()
            '    Else
            '        hidid.Value = "0"
            '    End If
            'End If
            'Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            'If (Session("VoucTypeflag") <> Nothing And hidid.Value <> "0") Then
            '    hidmode.Value = Session("VoucTypeflag")
            'Else
            '    hidmode.Value = "0"
            'End If

            If Page.IsPostBack Then
                Exit Sub
            End If

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            strparam = dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerTypeID"), 0)
            ArSQL.Add("USP_00072_S_LedgerType")
            ArParam.Add(strparam)
            ArTblNm.Add("LT")

            'strparam = dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerTypeID"), 0)
            'ArSQL.Add("USP_00071_S_LedgerList")
            'ArParam.Add(strparam)
            'ArTblNm.Add("LedList")

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Dim LstCR As New ListItem
            'LstCR = New ListItem("Non Classifieds", 0)
            Dim LstDB As New ListItem
            'LstDB = New ListItem("Non Classifieds", 0)


            'If (Not Page.IsPostBack) Then
            '    chklstCR.DataSource = ds.Tables("Ledgers")
            '    chklstCR.DataTextField = "Name"
            '    chklstCR.DataValueField = "FA_LedgerID"
            '    chklstCR.DataBind()
            '    chklstCR.Items.Add(LstCR)
            '    chklstDB.DataSource = ds.Tables("Ledgers")
            '    chklstDB.DataTextField = "Name"
            '    chklstDB.DataValueField = "FA_LedgerID"
            '    chklstDB.DataBind()
            '    chklstDB.Items.Add(LstDB)
            '    hid_ChkCount.Value = chklstCR.Items.Count - 1
            'End If
            'sb_Focustxt("txtName")
            If Not ds Is Nothing Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(cboLedgerType, "Name", "FA_LedgerTypeID", ds.Tables("LT"))
                'If (hidid.Value <> "0") Then
                '    If ds.Tables("Vouchers").Rows.Count > 0 Then

                ' Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")

                'If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("DebitLedgerTypeIDs")) Then

                ArSQL.Clear()
                ArParam.Clear()
                ArTblNm.Clear()
                strparam = dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerTypeID"), 0)
                ArSQL.Add("USP_00074_S_AssignLedgerList")
                ArParam.Add(strparam)
                ArTblNm.Add("LedList")
                dsDBLedgerType = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                chklstDB.DataSource = dsDBLedgerType.Tables("LedList")
                chklstDB.DataTextField = "Name"
                chklstDB.DataValueField = "FA_LedgerID"
                chklstDB.DataBind()
                hid_ChkDBCount.Value = chklstDB.Items.Count

                'End If



                'If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("CreditLedgerTypeIDs")) Then

                ArSQL.Clear()
                ArParam.Clear()
                ArTblNm.Clear()
                strparam = dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerTypeID"), 0)
                ArSQL.Add("USP_00073_S_AvailableLedgerList")
                ArParam.Add(strparam)
                ArTblNm.Add("LedList")
                dsCRLedgerType = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                chklstCR.DataSource = dsCRLedgerType.Tables("LedList")
                chklstCR.DataTextField = "Name"
                chklstCR.DataValueField = "FA_LedgerID"
                chklstCR.DataBind()
                hid_ChkCRCount.Value = chklstCR.Items.Count
                'End If


                'If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("Name")) Then
                'txtName.Text = ds.Tables("Vouchers").Rows(0)("Name")
                'End If


                'If Not ds.Tables("LedList") Is Nothing Then
                '    'If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("CreditLedgerTypeIDs")) Then
                '    '    Dim strCRID As String
                '    '    Dim strSplitCRID() As String
                '    '    Dim inti, intj As Int16
                '    '    strCRID = ds.Tables("Vouchers").Rows(0)("CreditLedgerTypeIDs")
                '    '    hidCRID.Value = ds.Tables("Vouchers").Rows(0)("CreditLedgerTypeIDs")
                '    '    strSplitCRID = strCRID.Split(",")
                '    'For inti = 0 To UBound(strSplitCRID)
                '    For intj = 0 To chklstCR.Items.Count - 1
                '        If chklstCR.Items(intj).Value = strSplitCRID(inti) Then
                '            chklstCR.Items(intj).Selected = True
                '        End If
                '    Next
                '    'Next
                UpdatePanelChklstCR.Update()
                'End If

                'If Not IsDBNull(ds.Tables("Vouchers").Rows(0)("DebitLedgerTypeIDs")) Then
                '    Dim strDBID As String
                '    Dim strSplitDBID() As String
                '    Dim inti, intj As Int16
                '    Dim bolItemadded As Boolean
                '    Dim bolReCheck As Boolean
                '    bolReCheck = False
                '    strDBID = ds.Tables("Vouchers").Rows(0)("DebitLedgerTypeIDs")
                '    hidDBID.Value = ds.Tables("Vouchers").Rows(0)("DebitLedgerTypeIDs")
                '    strSplitDBID = strDBID.Split(",")
                '    For inti = 0 To UBound(strSplitDBID)
                '        bolItemadded = False
                '        For intj = 0 To chklstDB.Items.Count - 1
                '            If chklstDB.Items(intj).Value = strSplitDBID(inti) Then
                '                chklstDB.Items(intj).Selected = True
                '                bolItemadded = True

                '            End If
                '        Next


                '    Next
                UpdatePanelChklstDB.Update()
                'End If
            End If

            If (Not Page.IsPostBack) Then
                chklstCR.DataSource = dsCRLedgerType.Tables("LedList")
                chklstCR.DataTextField = "Name"
                chklstCR.DataValueField = "FA_LedgerID"
                chklstCR.DataBind()
                hid_ChkCRCount.Value = chklstCR.Items.Count
                chklstDB.DataSource = dsDBLedgerType.Tables("LedList")
                chklstDB.DataTextField = "Name"
                chklstDB.DataValueField = "FA_LedgerID"
                chklstDB.DataBind()
                hid_ChkDBCount.Value = chklstDB.Items.Count
            End If

            '    End If
            'End If
        Catch ex As Exception
        End Try
    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If

            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            'If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            'End If

            'Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            'HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            'Dim strRights As String = HidRights.Value
            'Dim arRights = strRights.Split("_")
            'Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            ''If (strDateRights.ToLower = "y") Then
            ''    divdt.Style.Add("Display", "table-cell")
            ''Else
            ''    divdt.Style.Add("Display", "none")
            ''End If
            ''If (arRights(5).ToLower = "y") Then
            ''    hidqtyoverridable.Value = "1"
            ''Else
            ''    hidqtyoverridable.Value = "0"
            ''End If
            'If (HidRights.Value.Trim = "") Then
            '    If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
            '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            '    End If
            'End If
        Catch ex As Exception
            'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.VOUCHERTYPES
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_FillCRALL(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Dim inti As Int16
        Dim strAddID As String = ""
        If HidChangeIndex.Value = 2 Then
            If chkCR.Checked = True Then
                For inti = 0 To chklstCR.Items.Count - 1
                    chklstCR.Items(inti).Selected = True
                    strAddID &= "," & chklstCR.Items(inti).Value
                Next
            Else
                For inti = 0 To chklstCR.Items.Count - 1
                    chklstCR.Items(inti).Selected = False
                Next

            End If
            UpdatePanelChklstCR.Update()
            If chkCR.Checked = True Then
                Dim strretID As String
                strretID = strAddID.Substring(1, strAddID.Length - 1)
                hidCRID.Value = strretID
            Else
                hidCRID.Value = ""
            End If

        End If
        If HidChangeIndex.Value = 1 Then
            If chkDB.Checked = True Then
                For inti = 0 To chklstDB.Items.Count - 1
                    chklstDB.Items(inti).Selected = True
                    strAddID &= "," & chklstDB.Items(inti).Value
                Next
            Else
                For inti = 0 To chklstDB.Items.Count - 1
                    chklstDB.Items(inti).Selected = False
                Next
            End If
            UpdatePanelChklstDB.Update()
            If chkDB.Checked = True Then
                Dim strretID As String
                strretID = strAddID.Substring(1, strAddID.Length - 1)
                hidDBID.Value = strretID
            Else
                hidDBID.Value = ""
            End If
        End If


        If HidChangeIndex.Value = 3 Then

            For inti = 0 To chklstDB.Items.Count - 1
                chklstDB.Items(inti).Selected = False
            Next
            'For inti = 0 To chklstCR.Items.Count - 1
            '    chklstCR.Items(inti).Selected = False
            'Next

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            Dim LstCR As New ListItem
            LstCR = New ListItem("Non Classifieds", 0)

            Dim LstDB As New ListItem
            LstDB = New ListItem("Non Classifieds", 0)

            Dim dsLedgerType As New DataSet
            ArSQL.Clear()
            ArParam.Clear()
            ArTblNm.Clear()
            strparam = ""
            ArSQL.Add("SP_FA_01031_S_Ledgers")
            ArParam.Add(strparam)
            ArTblNm.Add("LedgerType")
            dsLedgerType = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            chklstDB.DataSource = dsLedgerType.Tables("LedgerType")
            chklstDB.DataTextField = "Name"
            chklstDB.DataValueField = "FA_LedgerTypeID"
            chklstDB.DataBind()
            chklstDB.Items.Add(LstDB)


            chklstCR.DataSource = dsLedgerType.Tables("LedgerType")
            chklstCR.DataTextField = "Name"
            chklstCR.DataValueField = "FA_LedgerTypeID"
            chklstCR.DataBind()
            chklstCR.Items.Add(LstCR)

            hidDBID.Value = "0"
            hidCRID.Value = "0"
            UpdatePanelChklstCR.Update()
            UpdatePanelChklstDB.Update()
        End If
        'Session("VoucTypeflag") = Nothing
        'Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        'hidmode.Value = Session("VoucTypeflag")
        'Me.RegisterStartupScript("close3", "<script language='javascript'>fnload(1);</script>")
    End Sub

    Sub sb_FillChk(ByVal sender As Object, ByVal e As EventArgs) Handles hidChk.ValueChanged
        Dim inti As Int16
        Dim strAddID As String = ""
        'If HidChangeIndex.Value = 2 Then
        '    For inti = 0 To chklstCR.Items.Count - 1
        '        If chklstCR.Items(inti).Selected = True Then
        '            strAddID &= "," & chklstCR.Items(inti).Value
        '        End If
        '    Next
        '    UpdatePanelChklstCR.Update()
        '    If strAddID.Length >= 2 Then
        '        Dim strretID As String
        '        strretID = strAddID.Substring(1, strAddID.Length - 1)
        '        hidCRID.Value = strretID
        '    Else
        '        hidCRID.Value = ""
        '    End If
        'End If

        'If HidChangeIndex.Value = 1 Then
        '    For inti = 0 To chklstDB.Items.Count - 1
        '        If chklstDB.Items(inti).Selected = True Then
        '            strAddID &= "," & chklstDB.Items(inti).Value
        '        End If
        '    Next
        '    UpdatePanelChklstDB.Update()
        '    If strAddID.Length >= 2 Then
        '        Dim strretID As String
        '        strretID = strAddID.Substring(1, strAddID.Length - 1)
        '        hidDBID.Value = strretID
        '    Else
        '        hidDBID.Value = ""
        '    End If
        'End If
    End Sub
    Sub sb_Focustxt(ByVal StrctrlNm As String)
        Try
            'Dim usrSL As TextBox = CType(Me.txtName, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            'scr.SetFocus(usrSL)
        Catch ex As Exception
            'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            Dim strAddID As String = ""
            For inti = 0 To chklstDB.Items.Count - 1
                If chklstDB.Items(inti).Selected = True Then
                    strAddID &= "," & chklstDB.Items(inti).Value
                End If
            Next
            UpdatePanelChklstDB.Update()
            If strAddID.Length >= 2 Then
                Dim strretID As String
                strretID = strAddID.Substring(1, strAddID.Length - 1)
                hidDBID.Value = strretID
            Else
                hidDBID.Value = ""
            End If

            Dim strAddID1 As String = ""
            For inti = 0 To chklstCR.Items.Count - 1
                If chklstCR.Items(inti).Selected = True Then
                    strAddID1 &= "," & chklstCR.Items(inti).Value
                End If
            Next
            UpdatePanelChklstCR.Update()
            If strAddID1.Length >= 2 Then
                Dim strretID1 As String
                strretID1 = strAddID1.Substring(1, strAddID1.Length - 1)
                hidCRID.Value = strretID1
            Else
                hidCRID.Value = ""
            End If

            Dim hidFA_LedgerType As String = cboLedgerType.SelectedValue
            Dim hidLedgerType() As String
            hidLedgerType = hidFA_LedgerType.Split(":")

            Dim hidFA_LedgerTypeID As Integer = hidLedgerType(0)
            Dim hidBasic_FA_LedgerTypeID As Integer = hidLedgerType(1)

            If hidDBID.Value <> "" Then
                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                Dim hidDB() As String
                hidDB = hidDBID.Value.Split(",")

                For intj As Integer = 0 To hidDB.Length - 1
                    strParam = ""
                    strParam = dbac.fn_concat("FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidFA_LedgerTypeID, 1)
                    strParam &= dbac.fn_concat("Basic_FA_LedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidBasic_FA_LedgerTypeID, 1)
                    strParam &= dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidDB(intj), 0)
                    Dim Res = dbac.fn_sp_ExecuteScalar("USP_00075_U_mFA_Ledgers_Assign", strParam)
                Next

                dbac.CommitDBTransaction()
                lblmsg.Visible = True
                lblmsg.Text = "Ledger Type Modify Updated successfully"
                btnUpdate.Enabled = False
                Upnlmsg.Update()
            End If

            If hidCRID.Value <> "" Then
                dbac.OpenDatabase()
                dbac.BeginDBTransaction()

                Dim hidCR() As String
                hidCR = hidCRID.Value.Split(",")

                For intj As Integer = 0 To hidCR.Length - 1
                    strParam = ""
                    strParam = dbac.fn_concat("FA_LedgerID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidCR(intj), 0)
                    Dim Res = dbac.fn_sp_ExecuteScalar("USP_00076_U_mFA_Ledgers_Modify", strParam)
                Next

                dbac.CommitDBTransaction()
                lblmsg.Visible = True
                lblmsg.Text = "Ledger Type Modify Updated successfully"
                btnUpdate.Enabled = False
                Upnlmsg.Update()
            End If

        Catch ex As Exception
            lblmsg.Visible = True
            lblmsg.Text = "Error During Updation"
            btnUpdate.Enabled = True
            Upnlmsg.Update()
        End Try
    End Sub

    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Try
            chkDB.Checked = False
            For inti = 0 To chklstDB.Items.Count - 1
                If chklstDB.Items(inti).Selected = True Then
                    chklstDB.Items(inti).Selected = False
                End If
            Next
            chkCR.Checked = False
            For inti = 0 To chklstCR.Items.Count - 1
                If chklstCR.Items(inti).Selected = True Then
                    chklstCR.Items(inti).Selected = False
                End If
            Next

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            ArSQL.Clear()
            ArParam.Clear()
            ArTblNm.Clear()
            strparam = dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerTypeID"), 0)
            ArSQL.Add("USP_00074_S_AssignLedgerList")
            ArParam.Add(strparam)
            ArTblNm.Add("LedList")
            dsDBLedgerType = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            chklstDB.DataSource = dsDBLedgerType.Tables("LedList")
            chklstDB.DataTextField = "Name"
            chklstDB.DataValueField = "FA_LedgerID"
            chklstDB.DataBind()
            hid_ChkDBCount.Value = chklstDB.Items.Count

            ArSQL.Clear()
            ArParam.Clear()
            ArTblNm.Clear()
            strparam = dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("LedgerTypeID"), 0)
            ArSQL.Add("USP_00073_S_AvailableLedgerList")
            ArParam.Add(strparam)
            ArTblNm.Add("LedList")
            dsCRLedgerType = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            chklstCR.DataSource = dsCRLedgerType.Tables("LedList")
            chklstCR.DataTextField = "Name"
            chklstCR.DataValueField = "FA_LedgerID"
            chklstCR.DataBind()
            hid_ChkCRCount.Value = chklstCR.Items.Count

            UpdatePanelChklstDB.Update()
            UpdatePanelChklstCR.Update()
            lblmsg.Visible = False
            lblmsg.Text = ""
            btnUpdate.Enabled = True
            Upnlmsg.Update()
        Catch ex As Exception

        End Try
    End Sub
End Class
