Imports System.Data
Imports System.Xml
Partial Class Admin_StockCarryForward
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim dsbranch As New DataSet
    Dim ArSQL As New ArrayList
    Dim ArTblNm As New ArrayList
    Dim ArParam As New ArrayList
    Dim strParam As String = ""
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        If (Session("isSupervisor") = False) Then
            Response.Redirect("../General/GN_Rights.aspx")
        End If

        'sb_ModuleDet()
        'modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

        If (Not Page.IsPostBack) Then
            strParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeTinyInt, Session("CompanyID"), 0)
            ArSQL.Add("SP_00000_s_FinYear")
            ArParam.Add(strParam)
            ArTblNm.Add("Finyear")

            'strParam = ""
            'ArSQL.Add("SP_FA_01041_S_Branch")
            'ArParam.Add(strParam)
            'ArTblNm.Add("Branches")

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            Session("DS_FinYear") = ds

            'ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            'If Not ds Is Nothing Then
            '    If ds.Tables("Branches").Rows.Count > 0 Then
            '        dbac.sb_SelectInAssign_SI(cboBranch, "Name", "FA_BranchID", ds.Tables("Branches"))
            '    End If
            'End If
            sb_FocusDD("cboFinYear")

            LoadDropDown()
           
        End If

        If chkBranch.Checked = True Then
            cboBranch.Style.Add("display", "table-cell")
            lblBranch.Style.Add("display", "table-cell")
        Else
            cboBranch.Style.Add("display", "none")
            lblBranch.Style.Add("display", "none")
        End If
        If Not ds Is Nothing Then
            'sb_Rights()
        End If
    End Sub
    Sub LoadDropDown()
        Try
            Dim intIndex As Integer = 0
            Dim intIndexL As Integer = 1
            Dim intIndexC As Integer
            Dim LItem As New ListItem
            LItem = New ListItem("Select", -1)
            cboFinYear.Items.Add(LItem)
            If Not ds Is Nothing Then
                If ds.Tables("Finyear").Rows.Count > 0 Then
                    intIndexC = (CInt(ds.Tables("Finyear").Rows(0)("FirstFy")))
                    While intIndexC <= CInt(ds.Tables("Finyear").Rows(0)("LastFy"))
                        LItem = New ListItem(CInt(ds.Tables("Finyear").Rows(0)("FirstFy")) + intIndex & "-" & CInt(ds.Tables("Finyear").Rows(0)("FirstFy")) + intIndexL, CInt(ds.Tables("Finyear").Rows(0)("FirstFy")) + intIndex)
                        cboFinYear.Items.Add(LItem)
                        intIndex = intIndex + 1
                        intIndexL = intIndexL + 1
                        intIndexC = intIndexC + 1
                    End While
                End If
            End If

            strParam = ""
            ArSQL.Add("SP_FA_01041_S_Branch")
            ArParam.Add(strParam)
            ArTblNm.Add("Branches")

            dsbranch = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not dsbranch Is Nothing Then
                If dsbranch.Tables("Branches").Rows.Count > 0 Then
                    dbac.sb_SelectInAssign_SI(cboBranch, "Name", "FA_BranchID", dsbranch.Tables("Branches"))
                End If
            End If

        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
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
                'If dsRights.Tables("ModulesUserRights2").Rows.Count > 0 Then
                '    If dsRights.Tables("ModulesUserRights2").Rows(0)("New") = 1 Then
                '        btnSave.Visible = True
                '    Else
                '        btnSave.Visible = False
                '    End If
                'End If
            End If
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CURRENTFINYEAR
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Sub sb_FocusDD(ByVal StrctrlNm As String)
        Try
            Dim cbo_Ctrl As DropDownList = CType(Me.cboFinYear, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(cbo_Ctrl)
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            cboFinYear.SelectedValue = -1
            cboCarryForwardType.SelectedValue = 1
            lblErrorMsg.Text = ""
            chkBranch.Checked = False
            cboBranch.Style.Add("display", "none")
            lblBranch.Style.Add("display", "none")

            cboFinYear.Enabled = True
            cboCarryForwardType.Enabled = True
            chkBranch.Enabled = True
            cboBranch.Enabled = True
            btnCarryForward.Enabled = True
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboFinYear_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboFinYear.SelectedIndexChanged, cboCarryForwardType.SelectedIndexChanged
        lblErrorMsg.Text = ""
    End Sub
    Protected Sub btnCarryForward_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCarryForward.Click
        Dim dsBranches As New DataSet
        Dim intFYLoop As Integer
        Try
            ArSQL.Clear()
            ArParam.Clear()
            ArTblNm.Clear()
            ds = Session("DS_FinYear")
            If Not ds Is Nothing Then
                With ds.Tables("Finyear")
                    If .Rows.Count > 0 Then
                        If .Rows(0)("LastFY") = cboFinYear.SelectedValue Then lblErrorMsg.Text = "Cannot Carry Forward Stock from the Last Financial Year" : Exit Sub
                        'lngSearchList.fn_Event_Log(ModuleRights.ModuleEnumtype.CURRENTFINYEAR, "", "", 1, "Cannot Carry Forward Balances from the Last Financial Year")


                        'strParam = ""
                        'ArSQL.Add("SP_FA_01041_S_Branch")
                        'ArParam.Add(strParam)
                        'ArTblNm.Add("Branches")
                        'dsBranches = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                        'If Not dsBranches Is Nothing Then
                        '    For intBrLoop = 0 To dsBranches.Tables("Branches").Rows.Count - 1
                        Dim strmsg As String

                        If cboCarryForwardType.SelectedValue = 1 Then
                            strParam = ""
                            If chkBranch.Checked = True Then
                                strParam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedValue, 1)
                            Else
                                strParam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                            End If
                            strParam &= dbac.fn_concat("FinYearFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboFinYear.SelectedValue, 1)
                            strParam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)

                            ArSQL.Clear()
                            ArParam.Clear()
                            ArTblNm.Clear()

                            ArSQL.Add("SP_20372_ID_StockCarryForward")
                            ArParam.Add(strParam)
                            ArTblNm.Add("")

                            strmsg = dbac.fn_InsMasDet_RetAutos(ArSQL, ArParam, 720000)
                        Else
                            For intFYLoop = cboFinYear.SelectedValue To .Rows(0)("LastFY") - 1
                                strParam = ""
                                If chkBranch.Checked = True Then
                                    strParam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboBranch.SelectedValue, 1)
                                Else
                                    strParam &= dbac.fn_concat("FA_BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, "", 1)
                                End If
                                strParam &= dbac.fn_concat("FinYearFrom", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intFYLoop, 1)
                                strParam &= dbac.fn_concat("Created_ExecutiveID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)

                                ArSQL.Clear()
                                ArParam.Clear()
                                ArTblNm.Clear()

                                ArSQL.Add("SP_20372_ID_StockCarryForward")
                                ArParam.Add(strParam)
                                ArTblNm.Add("")

                                strmsg = dbac.fn_InsMasDet_RetAutos(ArSQL, ArParam, 720000)
                            Next
                        End If
                        '        Next
                        'End If

                        btnCarryForward.Style.Add("display", "table-cell")
                        btnClear.Style.Add("display", "table-cell")
                        pnlBtnCtrl.Update()
                        lblErrorMsg.Text = "Stock - Carry Forward done successfully."
                    End If
                End With
            End If

            cboFinYear.Enabled = False
            cboCarryForwardType.Enabled = False
            chkBranch.Enabled = False
            cboBranch.Enabled = False
            btnCarryForward.Enabled = False
        Catch ex As Exception
            Dim intYearFrom As Integer = IIf(cboCarryForwardType.SelectedValue = 1, cboFinYear.SelectedValue, intFYLoop)
            lblErrorMsg.Text = "Unable to Carry Forward the Stock From Year " & intYearFrom & " to " & intYearFrom + 1 & ". Cause - " & ex.Message
        End Try
    End Sub
End Class
