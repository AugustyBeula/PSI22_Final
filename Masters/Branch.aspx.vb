Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security
Imports System.Web.UI
Imports System.Web.UI.WebControls
Imports System.Web.UI.WebControls.WebParts
Imports System.Web.UI.HtmlControls


Partial Public Class Masters_Branch
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As DataSet = New System.Data.DataSet()
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()

        If Not IsPostBack Then
            LoadDropDown()
        End If
        If (Not Request.QueryString("id") Is Nothing) Then
            hid_id.Value = Request.QueryString("id").ToString()
        Else
            hid_id.Value = 0
        End If

        sb_FocusTxt("txtName")
        Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
        If (Session("branchflag") <> Nothing And hid_id.Value <> "0") Then
            hidmode.Value = Session("branchflag")
            Session("branchflag") = Nothing
        Else
            hidmode.Value = "0"
        End If
        Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(2);</script>")
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()

        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

        Try
            Dim txtemail As TextBox
            Dim txtadd1 As TextBox
            Dim txtadd2 As TextBox
            Dim txtcity As TextBox
            Dim txtpincode As TextBox
            Dim txtphone2 As TextBox
            Dim txtfax As TextBox
            Dim txtmobile As TextBox
            Dim txtphone1 As TextBox
            Dim strSQL As ArrayList = New ArrayList()
            Dim strparam As String = ""

            ArSQL.Add("SP_01305_S_TaxArea")
            ArParam.Add(strparam)
            ArTblNm.Add("TaxAreas")

            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
            Else
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
            End If
            ArSQL.Add("USP_S_50084_BranchStockPoint")
            ArTblNm.Add("StockPoint")
            ArParam.Add(strparam)

            If (hid_id.Value <> "0") Then
                strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                ArSQL.Add("SP_00012_S_Branches")
                ArParam.Add(strparam)
                ArTblNm.Add("Branches")
            End If


            'Sathis - 28-May-2009
            ArSQL.Add("SP_FA_1060_S_LedgersForLedgerBinding")
            strparam = dbac.fn_concat("@BasicLedgerTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleEnum.EnumBasicLedgerTypes.bltBankBook, 0)
            ArParam.Add(strparam)
            ArTblNm.Add("BankLedgers")
            'Sathis - 28-May-2009

            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            If Not Page.IsPostBack Then
                dbac.sb_SelectInAssign_SI(cboTaxArea, "Name", "TaxAreaID", ds.Tables("TaxAreas"))
                dbac.sb_SelectInAssign_SI(cboBankLedger, "Name", "FA_LedgerID", ds.Tables("BankLedgers"))
                dbac.sb_SelectInAssign_SI(cbostockpoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                'Sathis - 28-May-2009
                'pnlStockPoint.Style.Add("display", "none")
                lblStockPoint.Style.Add("display", "none")
                cbostockpoint.Style.Add("display", "none")
                'If cbostockpoint.Items.Count > 2 Then
                '    If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                '        Dim i As Integer = 0
                '        For Each row As DataRow In ds.Tables("StockPoint").Rows
                '            Dim SID As Integer = CInt(row("BranchID"))
                '            i += 1
                '            If SID > 0 Then
                '                cbostockpoint.SelectedIndex = i
                '                HidSTkClear.Value = i
                '                Exit For
                '            End If
                '        Next
                '    End If
                'Else
                '    cbostockpoint.SelectedIndex = "1"
                'End If
            End If
            'If Not ds Is Nothing Then
            '    If (hid_id.Value <> "0") And HidSTkClear.Value = "1" Then
            '        dbac.sb_SelectInAssign_SI(cbostockpoint, "Name", "StockPointID", ds.Tables("StockPoint"))
            '        'Sathis - 28-May-2009

            '        If cbostockpoint.Items.Count > 2 Then
            '            If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
            '                Dim i As Integer = 0
            '                For Each row As DataRow In ds.Tables("StockPoint").Rows
            '                    Dim SID As Integer = CInt(row("BranchID"))
            '                    i += 1
            '                    If SID > 0 Then
            '                        cbostockpoint.SelectedIndex = i
            '                        Exit For
            '                    End If

            '                Next

            '            End If
            '        Else
            '            cbostockpoint.SelectedIndex = "1"
            '        End If
            '    End If
            'End If
            'strparam = dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
            'ds = dbac.fn_sp_DataSet("SP_00012_S_Branches", strparam)
            If Not ds Is Nothing Then
                sb_Rights()
                If (hid_id.Value <> "0") Then

                    lblStockPoint.Style.Add("display", "table-cell")
                    cbostockpoint.Style.Add("display", "table-cell")

                    dbac.sb_SelectInAssign_SI(cbostockpoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                    'Sathis - 28-May-2009

                    If cbostockpoint.Items.Count > 2 Then
                        If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                            Dim i As Integer = 0
                            For Each row As DataRow In ds.Tables("StockPoint").Rows
                                Dim SID As Integer = CInt(row("BranchID"))
                                i += 1
                                If SID > 0 Then
                                    cbostockpoint.SelectedIndex = i
                                    Exit For
                                End If

                            Next

                        End If
                    Else
                        cbostockpoint.SelectedIndex = "1"
                    End If

                    If (ds.Tables("Branches").Rows.Count > 0) Then
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Code")) Then
                            txtCode.Text = ds.Tables("Branches").Rows(0)("Code")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Name")) Then
                            txtName.Text = ds.Tables("Branches").Rows(0)("Name")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Address1")) Then
                            txtadd1 = CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox)
                            txtadd1.Text = ds.Tables("Branches").Rows(0)("Address1")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Address1")) Then
                            txtadd1 = CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox)
                            txtadd1.Text = ds.Tables("Branches").Rows(0)("Address1")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Address2")) Then
                            txtadd2 = CType(ctrlcommunicationdetails.FindControl("txtAddress2"), TextBox)
                            txtadd2.Text = ds.Tables("Branches").Rows(0)("Address2")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("City")) Then
                            txtcity = CType(ctrlcommunicationdetails.FindControl("txtCity"), TextBox)
                            txtcity.Text = ds.Tables("Branches").Rows(0)("City")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Pincode")) Then
                            txtpincode = CType(ctrlcommunicationdetails.FindControl("txtPincode"), TextBox)
                            txtpincode.Text = ds.Tables("Branches").Rows(0)("Pincode")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Phone1")) Then
                            txtphone1 = CType(ctrlcommunicationdetails.FindControl("txtPhone1"), TextBox)
                            txtphone1.Text = ds.Tables("Branches").Rows(0)("Phone1")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Phone2")) Then
                            txtphone2 = CType(ctrlcommunicationdetails.FindControl("txtPhone2"), TextBox)
                            txtphone2.Text = ds.Tables("Branches").Rows(0)("Phone2")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Fax")) Then
                            txtfax = CType(ctrlcommunicationdetails.FindControl("txtFax"), TextBox)
                            txtfax.Text = ds.Tables("Branches").Rows(0)("Fax")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Mobile")) Then
                            txtmobile = CType(ctrlcommunicationdetails.FindControl("txtMobile"), TextBox)
                            txtmobile.Text = ds.Tables("Branches").Rows(0)("Mobile")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("Email")) Then
                            txtemail = CType(ctrlcommunicationdetails.FindControl("txtEmail"), TextBox)
                            txtemail.Text = ds.Tables("Branches").Rows(0)("Email")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("TIN")) Then
                            txtTinNO.Text = ds.Tables("Branches").Rows(0)("TIN")
                        End If


                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("StateID")) Then
                            If ds.Tables("Branches").Rows(0)("StateID") = -1 Then
                                cboStates.Text = ""
                            Else
                                cboStates.Text = ds.Tables("Branches").Rows(0)("StateName")
                            End If
                            cboStates.SelectedValue = ds.Tables("Branches").Rows(0)("StateID")
                        End If

                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("PANNo")) Then
                            txt_PANNo.Text = ds.Tables("Branches").Rows(0)("PANNo")
                        End If

                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("ARNNo")) Then
                            txt_ARNNo.Text = ds.Tables("Branches").Rows(0)("ARNNo")
                        End If

                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("GSTNo")) Then
                            txt_GSTNo.Text = ds.Tables("Branches").Rows(0)("GSTNo")
                        End If

                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("ProvisionalID")) Then
                            txt_ProvisionalID.Text = ds.Tables("Branches").Rows(0)("ProvisionalID")
                        End If

                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("CST")) Then
                            txtCST.Text = ds.Tables("Branches").Rows(0)("CST")
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("ContactPerson")) Then
                            txtContactPerson.Text = ds.Tables("Branches").Rows(0)("ContactPerson")
                        End If

                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("TaxAreaID")) And Not IsDBNull(ds.Tables("Branches").Rows(0)("TaxArea")) Then
                            dbac.sb_SelectIn_AddList(cboTaxArea, ds.Tables("Branches").Rows(0)("TaxArea"), ds.Tables("Branches").Rows(0)("TaxAreaID"))
                        End If

                        'Sathis - 28-May-2009
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("FA_LedgerID_Bank")) And Not IsDBNull(ds.Tables("Branches").Rows(0)("LedgerName")) Then
                            dbac.sb_SelectIn_AddList(cboBankLedger, ds.Tables("Branches").Rows(0)("LedgerName"), ds.Tables("Branches").Rows(0)("FA_LedgerID_Bank"))
                        End If

                        'Dhanam -04-Jan-2011
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("ShortName")) Then
                            txtShortName.Text = ds.Tables("Branches").Rows(0)("ShortName")
                        End If

                        Dim bolActive As Boolean = ds.Tables("Branches").Rows(0)("IsActive")
                        If bolActive = True Then
                            chkActive.Visible = True
                            chkActive.Checked = True
                        Else
                            chkActive.Visible = True
                            chkActive.Checked = False
                        End If
                        If Not IsDBNull(ds.Tables("Branches").Rows(0)("StockPointID")) And Not IsDBNull(ds.Tables("Branches").Rows(0)("StockPoint")) Then
                            dbac.sb_SelectIn_AddList(cbostockpoint, ds.Tables("Branches").Rows(0)("StockPoint"), ds.Tables("Branches").Rows(0)("StockPointID"))
                            '      hidSessclr.Value = ds.Tables("Branches").Rows(0)("StockPoint")
                        Else
                            cbostockpoint.SelectedValue = -1
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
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

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.BRANCH
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Sub sb_FocusTxt(ByVal StrctrlNm As String)
        Try
            Dim txt_Ctrl As TextBox = CType(Me.txtName, TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(txt_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub loadDropDown()
        Try
            Dim ds As New DataSet
            ds = dbac.fn_sp_DataSet("SP_10943_S_mStates", "")
            dbac.sb_SelectInAssign(cboStates, "StateName", "stateID", ds.Tables(0))
        Catch ex As Exception

        End Try
    End Sub

End Class
