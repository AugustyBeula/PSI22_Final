Imports System.Data
Imports System.IO

Partial Class Admin_CreateTemplate
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""

        ArSQL.Add("sp_FA_01072_S_VoucherTypes")
        ArParam.Add(strparam)
        ArTblNm.Add("VoucherTypes")
        btnView.Visible = False
        sb_ModuleDet()



        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

        ' modRights.sb_aoptions(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
        modRights.sb_aDefaultvalues(ArSQL, ArTblNm, ArParam, dbac.ModuleId)
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)


        If (Not Request.QueryString("id") Is Nothing) Then
            hidTemplateId.Value = Request.QueryString("id").ToString()
            ArSQL.Add("USP_S_CreateTemplate")
            strparam = dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidTemplateId.Value, 0)
            ArParam.Add(strparam)
            ArTblNm.Add("Templates")

        Else
            hidTemplateId.Value = 0
        End If
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        If Not ds Is Nothing Then
            If (Not Page.IsPostBack) Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(cboVoucherType, "Name", "FA_VoucherTypeID", ds.Tables("VoucherTypes"))
                chkActive.Visible = False
                '    LoadFiles()
                If Not ds.Tables("Templates") Is Nothing Then
                    If ds.Tables("Templates").Rows.Count > 0 Then



                        '   cboVoucherType.SelectedItem.Value = VoucherType.id
                        cboVoucherType.SelectedValue = ds.Tables("Templates").Rows(0)("FA_VoucherTypeID")

                        cboVoucherType.Enabled = False
                        hidvoucher_ValueChanged(sender, e)
                        txtName.Text = ds.Tables("Templates").Rows(0)("TemplateName")
                        txtName.Enabled = False
                        If Not IsDBNull(ds.Tables("Templates").Rows(0)("AcTypeID")) And ds.Tables("Templates").Rows(0)("AcTypeID") <> "" Then
                            Dim vtypeCredit = ds.Tables("Templates").AsEnumerable().Where(Function(s) s("AcTypeID") = 1).Select(Function(a) a("CreditLedgerId")).Distinct.ToList()
                            Dim vtypedebit = ds.Tables("Templates").AsEnumerable().Where(Function(s) s("AcTypeID") = 2).Select(Function(a) a("CreditLedgerId")).Distinct.ToList()

                            'For Each item As ListItem In cbocredit.Items
                            '    Dim credit() As String = item.Value.Split(":")
                            '    If vtypeCredit.Contains(credit(0)) Then
                            '        item.Selected = True
                            '    End If
                            'Next

                            Dim selectedItems As New List(Of ListItem)
                            Dim unSelectedItems As New List(Of ListItem)

                            ' Separate selected & unselected
                            For Each item As ListItem In cbocredit.Items
                                Dim credit() As String = item.Value.Split(":")
                                If vtypeCredit.Contains(credit(0)) Then
                                    item.Selected = True
                                End If
                                Dim newItem As New ListItem(item.Text, item.Value)
                                newItem.Selected = item.Selected

                                If item.Selected Then
                                    selectedItems.Add(newItem)
                                Else
                                    unSelectedItems.Add(newItem)
                                End If
                            Next

                            ' Clear existing items
                            cbocredit.Items.Clear()

                            ' Add selected items first
                            For Each item As ListItem In selectedItems
                                cbocredit.Items.Add(item)
                            Next

                            ' Add remaining items
                            For Each item As ListItem In unSelectedItems
                                cbocredit.Items.Add(item)
                            Next

                            'For Each item As ListItem In cboDebit.Items
                            '    Dim Debit() As String = item.Value.Split(":")
                            '    If vtypedebit.Contains(Debit(0)) Then
                            '        item.Selected = True
                            '    End If
                            'Next



                            Dim selectedItemsdebit As New List(Of ListItem)
                            Dim unSelectedItemsdebit As New List(Of ListItem)

                            ' Separate selected & unselected
                            For Each item As ListItem In cboDebit.Items
                                Dim Debit() As String = item.Value.Split(":")
                                If vtypedebit.Contains(Debit(0)) Then
                                    item.Selected = True
                                End If
                                Dim newItemdebit As New ListItem(item.Text, item.Value)
                                newItemdebit.Selected = item.Selected

                                If item.Selected Then
                                    selectedItemsdebit.Add(newItemdebit)
                                Else
                                    unSelectedItemsdebit.Add(newItemdebit)
                                End If
                            Next

                            ' Clear existing items
                            cboDebit.Items.Clear()

                            ' Add selected items first
                            For Each item As ListItem In selectedItemsdebit
                                cboDebit.Items.Add(item)
                            Next

                            ' Add remaining items
                            For Each item As ListItem In unSelectedItemsdebit
                                cboDebit.Items.Add(item)
                            Next

                        End If
                        If ds.Tables("Templates").Rows(0)("IsActive") = 1 Then
                            chkActive.Checked = True
                        Else
                            chkActive.Checked = False
                        End If

                        chkActive.Visible = True
                        btnAdd.Visible = False
                        If (Session("IsSupervisor") = False) Then
                            If ds.Tables("ModulesUserRights1").Rows.Count > 0 Then
                                If ds.Tables("ModulesUserRights1").Rows(0)("Update") = 0 Then
                                    btnupdate.Visible = False
                                Else
                                    btnupdate.Visible = True
                                    btnreset.Visible = True
                                End If


                            ElseIf ds.Tables("ModulesUserRights2").Rows.Count > 0 Then
                                If ds.Tables("ModulesUserRights2").Rows(0)("Update") = 0 Then
                                    btnupdate.Visible = False
                                Else
                                    btnupdate.Visible = True
                                    btnreset.Visible = True
                                End If
                            End If
                        Else
                            btnupdate.Visible = True
                        End If
                            '   btnupdate.Visible = True



                            If (Not Request.QueryString("id") Is Nothing) Then
                                btnAdd.Visible = False
                            End If
                        End If
                    End If
                End If

            End If

    End Sub
    Sub sb_Rights()

        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            'If (Session("isSupervisor") = False) Then
            '    If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
            '        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))

            '    End If
            'End If

            If (Session("IsSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                Else

                    HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
                    Dim strRights As String = HidRights.Value
                    Dim arRights = strRights.Split("_")

                    If (arRights(0).ToLower = "n" And arRights(1).ToLower = "n" And arRights(3).ToLower = "n") Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    Else
                        If (arRights(0).ToLower = "n") Then
                            btnAdd.Visible = False
                            btnupdate.Visible = False
                            btnreset.Visible = True
                        Else
                            btnAdd.Visible = True
                            btnupdate.Visible = False
                            btnreset.Visible = True
                        End If
                        If (arRights(1).ToLower = "n") Then
                            btnupdate.Visible = False
                        Else
                            If hidTemplateId.Value <> 0 Then
                                btnupdate.Visible = True
                                btnreset.Visible = True
                            End If
                        End If
                        If (arRights(3).ToLower = "n") Then
                            btnList.Visible = False
                        End If
                    End If
                End If
            End If






                '  End If

                '   sb_OptionalChanges(True)
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_ModuleDet()
        Dim a = ModuleRights.ModuleEnumtype.CreateTemplate
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CreateTemplate
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Private Sub LoadFiles()
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        Dim Searchtest As String = ""

        Dim DsCredit As New DataSet
        ArSQL.Add("USP_S_TemplateList")
        Dim vtype() As String = cboVoucherType.SelectedValue.Split(":")

        strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(vtype(0)), 0)
        ArParam.Add(strparam)
        ArTblNm.Add("TemplateList")
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        gvwTemplates.DataSource = ds
        gvwTemplates.DataBind()


        'If gvwTemplates.VisibleRowCount = 0 Then
        '    lblerrmsg.Text = "No file to Display !!!!!"
        '    lblerrmsg.Style.Add("color", "Black")
        '    lblerrmsg.CssClass = "lbl"
        'End If
    End Sub

    Protected Sub hidvoucher_ValueChanged(sender As Object, e As EventArgs) Handles hidvoucher.ValueChanged
        Dim DsCredit As New DataSet
        Dim DsDebit As New DataSet

        Dim Searchtest As String = ""
        Dim Vid As String = cboVoucherType.SelectedValue
        Dim IntVid() As String = Vid.Split(":")
        DsCredit = GetVoucherlist(1, IntVid(0), Searchtest)
        DsDebit = GetVoucherlist(2, IntVid(0), Searchtest)

        If Not DsCredit Is Nothing Then

            cbocredit.Items.Clear()

            ' Check if data exists
            If DsCredit IsNot Nothing AndAlso DsCredit.Tables.Count > 0 Then
                Dim table As DataTable = DsCredit.Tables("openLedger")

                ' Loop through the rows and add options dynamically
                For Each row As DataRow In table.Rows
                    Dim listItem As New ListItem()
                    listItem.Text = row("Name").ToString() ' Adjust column name
                    listItem.Value = row("FA_LedgerID").ToString() ' Adjust column name
                    cbocredit.Items.Add(listItem)
                Next
            End If


            For Each item As ListItem In cbocredit.Items
                item.Selected = False
            Next

            Dim selectedValues As New List(Of String)()
            Dim hiddenValues As String = hidCreaditchk.Value

            If Not String.IsNullOrEmpty(hiddenValues) Then
                selectedValues.AddRange(hiddenValues.Split(","c))
            End If
            For Each item As ListItem In cbocredit.Items
                If selectedValues.Contains(item.Value) Then
                    item.Selected = True
                End If
            Next

        End If


        If Not DsDebit Is Nothing Then

            cboDebit.Items.Clear()

            ' Check if data exists
            If DsDebit IsNot Nothing AndAlso DsDebit.Tables.Count > 0 Then
                Dim table As DataTable = DsDebit.Tables("openLedger")

                ' Loop through the rows and add options dynamically
                For Each row As DataRow In table.Rows
                    Dim listItem As New ListItem()
                    listItem.Text = row("Name").ToString() ' Adjust column name
                    listItem.Value = row("FA_LedgerID").ToString() ' Adjust column name
                    cboDebit.Items.Add(listItem)
                Next
            End If


            For Each item As ListItem In cboDebit.Items
                item.Selected = False
            Next

            Dim selectedValues As New List(Of String)()
            Dim hiddenValues As String = hidCreaditchk.Value

            If Not String.IsNullOrEmpty(hiddenValues) Then
                selectedValues.AddRange(hiddenValues.Split(","c))
            End If
            For Each item As ListItem In cboDebit.Items
                If selectedValues.Contains(item.Value) Then
                    item.Selected = True
                End If
            Next

        End If

        UpdatePanel1.Update()


    End Sub

    Private Function GetVoucherlist(ACtype As Integer, FA_VoucherTypeID As Integer, Searchtest As String) As DataSet
        Dim ds As Data.DataSet
        Dim strparam As String = ""
        Dim astrData As New ArrayList
        Dim astrSql As New ArrayList
        Dim astrtblnm As New ArrayList
        strparam = dbac.fn_concat("ACtype", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ACtype, 1)
        strparam &= dbac.fn_concat("FA_VoucherTypeID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, FA_VoucherTypeID, 1)
        strparam &= dbac.fn_concat("LedgerName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Searchtest, 1)
        strparam &= dbac.fn_concat("FinYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, HttpContext.Current.Session("FinYear"), 0)
        astrData.Add(strparam)
        astrSql.Add("USP_VoucherLedgerSearch_Template")
        astrtblnm.Add("OpenLedger")
        ds = dbac.fn_sp_DataSetTblNm(astrSql, astrData, astrtblnm)
        Return ds
    End Function

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            Dim strparam As String = ""
            Dim StrResult As String
            Dim vType As String = cboVoucherType.SelectedValue
            Dim VouType() As String = vType.Split(":")
            Dim ledgerIds As New List(Of String)
            Dim LedTypeCr As New List(Of String)
            Dim LedTypeDr As New List(Of String)
            Dim StrErrmsg As String = ""
            Dim ledgerIdsdebit As New List(Of String)

            If txtName.Text = "" Then
                StrErrmsg = "Template Name <br>"
            End If

            If cboVoucherType.SelectedValue = "-1" Then
                StrErrmsg += "Voucher Type <br>"
            End If

            Dim selectedValuesCredit As String() = Request.Form.GetValues(cbocredit.UniqueID)
            Dim selectedValuesDebit As String() = Request.Form.GetValues(cboDebit.UniqueID)

            'If selectedValuesCredit Is Nothing Then
            '    StrErrmsg += "Credit Ledgers <br>"
            'End If

            'If selectedValuesDebit Is Nothing Then
            '    StrErrmsg += "Debit Ledgers <br>"
            'End If

            If StrErrmsg <> "" Then
                Dim msg As String = "Please fill the following <br><br>" & StrErrmsg
                'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',text:'Enter the following details\n '" & StrErrmsg & "'});}, 50);", True)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',html:'" & msg & "'});}, 50);", True)
            Else

                If Not selectedValuesCredit Is Nothing Then
                    For Each i In selectedValuesCredit
                        Dim parts() As String = i.Split(":"c)
                        Dim type As String = 1
                        ledgerIds.Add(parts(0))
                        LedTypeCr.Add(type)
                    Next
                    If ledgerIds IsNot Nothing Then
                        hidCreaditchk.Value = String.Join(",", ledgerIds)
                        hidledTypechk.Value = String.Join(",", LedTypeCr)
                    Else
                        hidledTypechk.Value = ""
                    End If
                End If

                If Not selectedValuesDebit Is Nothing Then
                    For Each i In selectedValuesDebit
                        Dim parts() As String = i.Split(":"c)
                        ledgerIdsdebit.Add(parts(0))
                        Dim type As String = 2
                        LedTypeDr.Add(type)
                    Next
                    If ledgerIdsdebit IsNot Nothing Then
                        hidCreaditchk.Value &= ","
                        hidCreaditchk.Value &= String.Join(",", ledgerIdsdebit)
                        hidledTypechk.Value &= ","
                        hidledTypechk.Value &= String.Join(",", LedTypeDr)
                    Else
                        hidledTypechk.Value = ""
                    End If
                End If
                strparam = dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
                strparam &= dbac.fn_concat("TemplateName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtName.Text, 1)
                strparam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VouType(0), 1)
                strparam &= dbac.fn_concat("CreditledgerId", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidCreaditchk.Value, 1)
                strparam &= dbac.fn_concat("LedgerACType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidledTypechk.Value, 1)
                strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                StrResult = dbac.fn_sp_Execute("USP_IU_CreateTemplate", strparam)
                ' WriteLog(StrResult)
                If StrResult = "1" Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'success',title: 'Added!',text:'Data has been Added successfully.'});}, 50);", True)
                    btnAdd.Visible = False
                ElseIf StrResult.Contains("Already Exists") Or StrResult = "-1" Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',text:'Template Duplication found!.'});}, 50);", True)

                Else
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'error',title: 'Error!',text:'Error During Insertion.'});}, 50);", True)
                End If
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'error',title: 'Error!',text:'Error During Insertion.'});}, 50);", True)
        End Try

    End Sub

    Protected Sub hidCreaditchk_ValueChanged(sender As Object, e As EventArgs) Handles hidCreaditchk.ValueChanged

    End Sub

    Protected Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click
        Response.Redirect("CreateTemplate.aspx")
    End Sub


    Protected Sub btnList_Click(sender As Object, e As EventArgs) Handles btnList.Click
        Response.Redirect("../Search/Search2005.aspx?tgnm=sr_CreateTemplate")
    End Sub

    'Protected Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
    '    Try
    '        Dim strparam As String = ""
    '        Dim StrResult As String
    '        Dim vType As String = cboVoucherType.SelectedValue
    '        Dim VouType() As String = vType.Split(":")
    '        Dim ledgerIds As New List(Of String)
    '        Dim ledgerIdsdebit As New List(Of String)

    '        Dim selectedValuesCredit As String() = Request.Form.GetValues(cbocredit.UniqueID)
    '        Dim selectedValuesDebit As String() = Request.Form.GetValues(cboDebit.UniqueID)
    '        For Each i In selectedValuesCredit
    '            Dim parts() As String = i.Split(":"c)
    '            ledgerIds.Add(parts(0))
    '        Next
    '        If ledgerIds IsNot Nothing Then
    '            hidCreaditchk.Value = String.Join(",", ledgerIds)
    '        Else
    '            hidCreaditchk.Value = ""
    '        End If



    '        For Each i In selectedValuesDebit
    '            Dim parts() As String = i.Split(":"c)
    '            ledgerIdsdebit.Add(parts(0))
    '        Next
    '        If ledgerIdsdebit IsNot Nothing Then
    '            hidDebitchk.Value = String.Join(",", ledgerIdsdebit)
    '        Else
    '            hidDebitchk.Value = ""
    '        End If
    '        strparam = dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
    '        strparam &= dbac.fn_concat("TemplateName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtName.Text, 1)
    '        strparam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VouType(0), 1)
    '        strparam &= dbac.fn_concat("CreditledgerId", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidCreaditchk.Value, 1)
    '        strparam &= dbac.fn_concat("DebitledgerId", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidDebitchk.Value, 1)
    '        If chkActive.Checked Then
    '            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)
    '        Else
    '            strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
    '        End If


    '        StrResult = dbac.fn_sp_Execute("USP_IU_CreateTemplate", strparam)
    '        If StrResult = "1" Then
    '            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'success',title: 'Added!',text:'Data has been Updated successfully.'});}, 50);", True)
    '        Else
    '            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'error',title: 'Error!',text:'Error During Insertion.'});}, 50);", True)
    '        End If
    '    Catch ex As Exception
    '        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'error',title: 'Error!',text:'Error During Insertion.'});}, 50);", True)
    '    End Try

    'End Sub

    Protected Sub btnupdate_Click(sender As Object, e As EventArgs) Handles btnupdate.Click
        Try
            Dim strparam As String = ""
            Dim StrResult As String
            Dim vType As String = cboVoucherType.SelectedValue
            Dim VouType() As String = vType.Split(":")
            Dim ledgerIds As New List(Of String)
            Dim LedTypeCr As New List(Of String)
            Dim LedTypeDr As New List(Of String)
            Dim StrErrmsg As String = ""
            Dim ledgerIdsdebit As New List(Of String)

            If txtName.Text = "" Then
                StrErrmsg = "Template Name <br>"
            End If

            If cboVoucherType.SelectedValue = "-1" Then
                StrErrmsg += "Voucher Type <br>"
            End If

            Dim selectedValuesCredit As String() = Request.Form.GetValues(cbocredit.UniqueID)
            Dim selectedValuesDebit As String() = Request.Form.GetValues(cboDebit.UniqueID)

            'If selectedValuesCredit Is Nothing Then
            '    StrErrmsg += "Credit Ledgers <br>"
            'End If

            'If selectedValuesDebit Is Nothing Then
            '    StrErrmsg += "Debit Ledgers <br>"
            'End If

            If StrErrmsg <> "" Then
                Dim msg As String = "Please fill the following <br><br>" & StrErrmsg
                'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',text:'Enter the following details\n '" & StrErrmsg & "'});}, 50);", True)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'warning!',html:'" & msg & "'});}, 50);", True)
            Else

                If Not selectedValuesCredit Is Nothing Then
                    For Each i In selectedValuesCredit
                        Dim parts() As String = i.Split(":"c)
                        Dim type As String = 1
                        ledgerIds.Add(parts(0))
                        LedTypeCr.Add(type)
                    Next
                    If ledgerIds IsNot Nothing Then
                        hidCreaditchk.Value = String.Join(",", ledgerIds)
                        hidledTypechk.Value = String.Join(",", LedTypeCr)
                    Else
                        hidledTypechk.Value = ""
                    End If
                End If

                If Not selectedValuesDebit Is Nothing Then
                    For Each i In selectedValuesDebit
                        Dim parts() As String = i.Split(":"c)
                        ledgerIdsdebit.Add(parts(0))
                        Dim type As String = 2
                        LedTypeDr.Add(type)
                    Next
                    If ledgerIdsdebit IsNot Nothing Then
                        hidCreaditchk.Value &= ","
                        hidCreaditchk.Value &= String.Join(",", ledgerIdsdebit)
                        hidledTypechk.Value &= ","
                        hidledTypechk.Value &= String.Join(",", LedTypeDr)
                    Else
                        hidledTypechk.Value = ""
                    End If
                End If
                strparam = dbac.fn_concat("TemplateId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidTemplateId.Value, 1)
                strparam &= dbac.fn_concat("TemplateName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtName.Text, 1)
                strparam &= dbac.fn_concat("VoucherTypeId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, VouType(0), 1)
                strparam &= dbac.fn_concat("CreditledgerId", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidCreaditchk.Value, 1)
                strparam &= dbac.fn_concat("LedgerACType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidledTypechk.Value, 1)
                If chkActive.Checked = True Then
                    strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)

                Else
                    strparam &= dbac.fn_concat("IsActive", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)

                End If

                StrResult = dbac.fn_sp_Execute("USP_IU_CreateTemplate", strparam)
                If StrResult = "1" Then
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'success',title: 'Updated!',text:'Data has been Updated successfully.'});}, 50);", True)
                    btnupdate.Visible = False

                Else
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'error',title: 'Error!',text:'Error During Insertion.'});}, 50);", True)
                End If
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'error',title: 'Error!',text:'Error During Insertion.'});}, 50);", True)
        End Try
    End Sub



    Protected Sub cboVoucherType_TextChanged(sender As Object, e As EventArgs) Handles cboVoucherType.TextChanged
        LoadFiles()
        If cboVoucherType.SelectedValue <> "-1" Then
            btnView.Visible = True
            pnltemplate.Visible = True
        Else
            btnView.Visible = False
            pnltemplate.Visible = False
            lblerrmsg.Text = ""
        End If
    End Sub

    Protected Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click
        If gvwTemplates.Rows.Count = 0 Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Swal", "setTimeout(function() {Swal.fire({icon: 'warning',title: 'No Template found!',text:''});}, 50);", True)
        End If

    End Sub


    Public Sub WriteLog(message As String)
        Try
            Dim logPath As String = HttpContext.Current.Server.MapPath("~/Logs/LogFile.txt")

            Dim logMessage As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & " - " & message

            File.AppendAllText(logPath, logMessage & Environment.NewLine)

        Catch ex As Exception
            ' Optional: handle error
        End Try
    End Sub
End Class
