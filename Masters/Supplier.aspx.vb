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
Imports System.Xml
Imports System.Globalization
Imports System.IO

Partial Class Masters_Supplier
    Inherits System.Web.UI.Page
    Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess()
    Dim ds As DataSet
    Dim SupplierID As TextBox
    Dim strparam As String
    Dim modRights As New ModuleRights
    Dim ArSQL As ArrayList = New ArrayList()
    Dim ArParam As ArrayList = New ArrayList()
    Dim ArTblNm As ArrayList = New ArrayList()
    Dim dtGSTverification As New DataTable
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            'If Page.IsPostBack Then
            '    Exit Sub
            'End If
            Session("sessionquery") = "branchid=" & Session("branchid")
            Session("GeneralIndex") = Nothing
            Session("MasterIndex") = "2"
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrintDisable();</script>")


            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim specificRootName As String
            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
        
            If Not Page.IsPostBack Then
                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString
            End If

            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)
            specificRootName = "GD_Supplier"
        

            ' Construct the XPath query to select the specific root node For Item Grid
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")

            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
            End If
           

            'With retrys and delays Makes XML load easier while working in multiple systems at same time
            Dim maxRetries As Integer = 3
            Dim retryDelay As Integer = 2000 ' milliseconds
            Dim retryCount As Integer = 0
            While retryCount < maxRetries
                Try
                    Dim xmlFilePath As String = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8_New.xml"
                    xmlDoc.Save(xmlFilePath)
                    Exit While ' Exit loop if save is successful
                Catch ex As IOException
                    retryCount += 1
                    System.Threading.Thread.Sleep(retryDelay)
                End Try
            End While

            If retryCount >= maxRetries Then
                ' Handle failure after multiple retries
                MsgBox("Failed to save XML file after multiple retries.")
            End If



            If Session("sessSMdtGSTverification" + "_" + hidGID.Value) Is Nothing Then
                dtCollection()
            End If

            If Not IsPostBack Then
                LoadDropDown()
                ScriptManager1.SetFocus(txtName)
                HttpContext.Current.Session("Sesssupid" + "_" + hidGID.Value) = Nothing

                If (Not Request.QueryString("id") Is Nothing) Then
                    hid_id.Value = Request.QueryString("id")
                Else
                    hid_id.Value = 0
                End If
                pnlGSTVerification.Style.Add("display", "none")
                hidIsValidGST.Value = "0"
                hidStateCode.Value = "0"

            End If

            If (Not Request.QueryString("popup") Is Nothing) Then
                hidpopup.Value = Request.QueryString("popup").ToString()
                Session("Supplierflag") = 1
            Else
                hidpopup.Value = 0
            End If
            If Not Request.QueryString("Suppliername") Is Nothing Then
                txtName.Text = Request.QueryString("Suppliername")
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Session("Supplierflag") <> Nothing And hid_id.Value <> "0") Then
                hidmode.Value = Session("Supplierflag")
            Else
                hidmode.Value = "0"
            End If

            Me.RegisterStartupScript("closetest", "<script language='javascript'>fnload(1);</script>")

            Dim txtemail As TextBox
            Dim txtadd1 As TextBox
            Dim txtadd2 As TextBox
            Dim txtcity As TextBox
            Dim txtpincode As TextBox
            Dim txtphone2 As TextBox
            Dim txtfax As TextBox
            Dim txtmobile As TextBox
            Dim txtphone1 As TextBox

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If (hid_id.Value <> "0") Then
                'strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                'ds = dbac.fn_sp_DataSet("SP_00323_s_Suppliers", strparam)

                strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 0)
                ArSQL.Add("SP_00323_s_Suppliers")
                ArParam.Add(strparam)
                ArTblNm.Add("suppliers")
            End If
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)



            If Not ds Is Nothing Then
                sb_Rights()
                If (hid_id.Value <> "0") Then
                    If ds.Tables("suppliers").Rows.Count > 0 Then
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Name")) Then

                            txtName.Text = ds.Tables("suppliers").Rows(0)("Name")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Address1")) Then
                            'txtadd1 = CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox)
                            CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox).Text = ds.Tables("suppliers").Rows(0)("Address1")
                            'txtadd1.Text = ds.Tables("suppliers").Rows(0)("Address1")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Address1")) Then
                            txtadd1 = CType(ctrlcommunicationdetails.FindControl("txtAddress1"), TextBox)
                            txtadd1.Text = ds.Tables("suppliers").Rows(0)("Address1")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Address2")) Then
                            txtadd2 = CType(ctrlcommunicationdetails.FindControl("txtAddress2"), TextBox)
                            txtadd2.Text = ds.Tables("suppliers").Rows(0)("Address2")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("City")) Then
                            txtcity = CType(ctrlcommunicationdetails.FindControl("txtCity"), TextBox)
                            txtcity.Text = ds.Tables("suppliers").Rows(0)("City")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Pincode")) Then
                            txtpincode = CType(ctrlcommunicationdetails.FindControl("txtPincode"), TextBox)
                            txtpincode.Text = ds.Tables("suppliers").Rows(0)("Pincode")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Phone1")) Then
                            txtphone1 = CType(ctrlcommunicationdetails.FindControl("txtPhone1"), TextBox)
                            txtphone1.Text = ds.Tables("suppliers").Rows(0)("Phone1")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Phone2")) Then
                            txtphone2 = CType(ctrlcommunicationdetails.FindControl("txtPhone2"), TextBox)
                            txtphone2.Text = ds.Tables("suppliers").Rows(0)("Phone2")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Fax")) Then
                            txtfax = CType(ctrlcommunicationdetails.FindControl("txtFax"), TextBox)
                            txtfax.Text = ds.Tables("suppliers").Rows(0)("Fax")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Mobile")) Then
                            txtmobile = CType(ctrlcommunicationdetails.FindControl("txtMobile"), TextBox)
                            txtmobile.Text = ds.Tables("suppliers").Rows(0)("Mobile")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Email")) Then
                            txtemail = CType(ctrlcommunicationdetails.FindControl("txtEmail"), TextBox)
                            txtemail.Text = ds.Tables("suppliers").Rows(0)("Email")
                        End If


                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("TIN")) Then
                            txtTinNO.Text = ds.Tables("suppliers").Rows(0)("TIN")
                        End If
                        

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("StateID")) Then
                            cboStates.SelectedValue = ds.Tables("suppliers").Rows(0)("StateID")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("StateName")) Then
                            cboStates.Text = ds.Tables("suppliers").Rows(0)("StateName")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("PANNo")) Then
                            txt_PANNo.Text = ds.Tables("suppliers").Rows(0)("PANNo")
                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("GSTExempted")) Then
                            chkGST.Checked = ds.Tables("suppliers").Rows(0)("GSTExempted")
                            If chkGST.Checked = True Then
                                txt_ARNNo.Enabled = False
                                txt_GSTNo.Enabled = False
                                txt_ProvisionalID.Enabled = False
                                txt_ARNNo.Text = ""
                                txt_GSTNo.Text = ""
                                txt_ProvisionalID.Text = ""
                            End If
                        End If


                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("ARNNo")) Then
                            txt_ARNNo.Text = ds.Tables("suppliers").Rows(0)("ARNNo")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("GSTNo")) Then
                            txt_GSTNo.Text = ds.Tables("suppliers").Rows(0)("GSTNo")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("GSTScheme")) Then
                            ddl_GSTScheme.SelectedValue = ds.Tables("suppliers").Rows(0)("GSTScheme")

                            If ds.Tables("suppliers").Rows(0)("GSTScheme") = 1 Or ds.Tables("suppliers").Rows(0)("GSTScheme") = 2 Or ds.Tables("suppliers").Rows(0)("GSTScheme") = 5 Then
                                txt_GSTNo.Enabled = True
                                chkGST.Enabled = False
                            ElseIf ds.Tables("suppliers").Rows(0)("GSTScheme") = 3 Then
                                txt_GSTNo.Enabled = False
                                chkGST.Enabled = False
                            ElseIf ds.Tables("suppliers").Rows(0)("GSTScheme") = 4 Then
                                cboStates.Enabled = False
                                chkGST.Enabled = False
                            End If

                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("ProvisionalID")) Then
                            txt_ProvisionalID.Text = ds.Tables("suppliers").Rows(0)("ProvisionalID")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("MimeNo")) Then
                            txtMimeNo.Text = ds.Tables("suppliers").Rows(0)("MimeNo")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("PreSupplierID")) Then
                            txtSupplierId.Text = ds.Tables("suppliers").Rows(0)("PreSupplierID")
                        End If

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("CST")) Then
                            txtCST.Text = ds.Tables("suppliers").Rows(0)("CST")

                        End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Website")) Then
                            txtWebsite.Text = ds.Tables("suppliers").Rows(0)("Website")
                        End If
                        'If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Category")) Then
                        '    comboCategory.SelectedValue = ds.Tables("suppliers").Rows(0)("Category")
                        'End If
                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("Discount")) Then
                            txtDiscount.Text = ds.Tables("suppliers").Rows(0)("Discount")

                        End If
                        Dim bolActive As Boolean = ds.Tables("suppliers").Rows(0)("IsActive")
                        If bolActive = True Then
                            chkActive.Visible = True
                            chkActive.Checked = True
                        Else
                            chkActive.Visible = True
                            chkActive.Checked = False
                        End If

                        hidIsValidGST.Value = ds.Tables("suppliers").Rows(0)("isValidGSTNo")

                        If Not IsDBNull(ds.Tables("suppliers").Rows(0)("StateCode")) Then
                            hidStateCode.Value = ds.Tables("suppliers").Rows(0)("StateCode")
                        End If

                    End If
                End If
                'UpdatePanel1.Update()
            End If

            'If Not Page.IsPostBack Then
            '    sub_loaddropdown()
            'End If

            'Session("tagNm") = "GD_Supplier"
            'Gridhandle(sender, e)
            'Dim grdbtnAdd As Button = SECONDLEVEL.FindControl("GridView_btnAdd")
            'grdbtnAdd.Attributes.Add("OnClick", "return fnGridValidate();")
            'Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
            'btnsearch.Visible = True
        Catch ex As Exception
            'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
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

    'Protected Sub Gridhandle(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        SECONDLEVEL.bolAfterGridLoadCancel = True

    '        AddHandler SECONDLEVEL.AfterGridStaticRowLoad, AddressOf Me.AfterGridLoad

    '        AddHandler SECONDLEVEL.AfterRowAdd, AddressOf Me.AfterRowAdd
    '        AddHandler SECONDLEVEL.BeforeRowAdd, AddressOf Me.BeforeRowAdd

    '        AddHandler SECONDLEVEL.AfterRowUpdate, AddressOf Me.AfterRowUpdate

    '        AddHandler SECONDLEVEL.BeforeRowUpdate, AddressOf Me.BeforeRowUpdate


    '        AddHandler SECONDLEVEL.BeforeRowEdit, AddressOf Me.BeforeRowEdit
    '        AddHandler SECONDLEVEL.AfterRowEdit, AddressOf Me.AfterRowEdit

    '        AddHandler SECONDLEVEL.BeforeRowDelete, AddressOf Me.BeforeRowDelete
    '        AddHandler SECONDLEVEL.BeforeColumnUpdate, AddressOf Me.BeforeColumnUpdate
    '        AddHandler SECONDLEVEL.AfterColumnUpdate, AddressOf Me.AfterColumnUpdate
    '        AddHandler SECONDLEVEL.ControlClear, AddressOf Me.ControlClear
    '        AddHandler SECONDLEVEL.BeforeColumnEdit, AddressOf Me.BeforeColumnEdit
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub


    'Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
    '    Try
    '        SECONDLEVEL.bolAfterGridLoadCancel = True
    '        sb_Loaddata()
    '        UpdatePanel1.Update()

    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    'Sub AfterRowAdd(ByVal intInsertRowIndex As Int16)

    'End Sub
    'Sub BeforeRowAdd(ByVal intInsertRowIndex As Int16, ByRef Cancel As Boolean)
    '    Try
    '        Cancel = True
    '        Dim lbl As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lbl.Text = ""
    '        Dim txtSupplierName As TextBox = CType(Me.SECONDLEVEL.FindControl("txt_SupplierName"), TextBox)
    '        Dim dt As DataTable = CType(Session("Sesssupplier"), DataTable)
    '        Dim dr() As DataRow
    '        dr = dt.Select("SupplierName= '" & txtSupplierName.Text & "'")
    '        If (dr.Length >= 1) Then
    '            Cancel = False
    '            lbl.Text = "Contact Name - Duplication"
    '        End If

    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
    'Sub BeforeRowEdit(ByVal intInsertRowIndex As Int16, ByRef Cancel As Boolean)
    '    Cancel = True
    'End Sub
    'Sub BeforeRowUpdate(ByVal intInsertRowIndex As Int16, ByRef Cancel As Boolean)
    '    Cancel = True
    'End Sub
    'Sub AfterRowUpdate(ByVal intInsertRowIndex As Int16)
    'End Sub
    'Sub AfterRowEdit(ByVal intInsertRowIndex As Int16)
    'End Sub
    'Sub BeforeRowDelete(ByVal intDeleteRowIndex As Int16, ByRef Cancel As Boolean)
    '    Cancel = True
    'End Sub
    'Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
    'End Sub
    'Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)


    'End Sub
    'Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)
    '    'Dim lbl As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '    'lbl.Text = "Testing After Column Update Events  - After Column Update" & intRow & "" & intCol
    'End Sub
    'Sub ControlClear(ByRef Cancel As Boolean)
    '    Cancel = True
    'End Sub

    'Sub sb_Loaddata()
    '    dbac = New DBAccess.DBAccess()
    '    Dim ds As DataSet = New DataSet()
    '    Dim strparam As String

    '    Try



    '        If Not ds Is Nothing Then

    '            Session("Sesssupplier") = ds.Tables(1)

    '            Dim gv As GridView
    '            gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
    '            gv.DataSource = Session("Sesssupplier")
    '            gv.DataBind()


    '        End If
    '        UpdatePanel1.Update()
    '    Catch ex As Exception
    '        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
    '    End Try
    'End Sub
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
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.SUPPLIER
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            '   Session("Supplierflag") = Nothing
            If Not (Session("Sesssupplier" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("Sesssupplier" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("Sesssupplier" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            divActive.Style.Add("display", "none")
            ScriptManager1.SetFocus(txtName)
            txt_ARNNo.Enabled = True
            txt_GSTNo.Enabled = True
            txt_ProvisionalID.Enabled = True
            'chkActive.Checked = False

            Session("sessSMdtGSTverification" + "_" + hidGID.Value) = Nothing
            Session("sessSMGSTVerficationData" + "_" + hidGID.Value) = ""
            dtCollection()

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub hidPostBack_ValueChanged(sender As Object, e As EventArgs) Handles hidPostBack.ValueChanged

        Try
            pnlGSTVerification.Style.Add("display", "block")
            upnlGSTVerification.Update()

            Dim dtgst As New DataTable
            dtgst = Session("sessSMdtGSTverification" + "_" + hidGID.Value)

            If dtgst.Rows.Count > 0 Then
                gv_GST.Visible = True
                gv_GST.DataSource = dtgst
                gv_GST.DataBind()
                lblGSTVerification.Visible = False
                'btnAccept.Disabled = False

                btnAccept.Style.Add("display", "block")
                'btnCancel.Style.Add("display", "none")

            Else
                lblGSTVerification.Visible = True
                gv_GST.Visible = False
                'btnAccept.Disabled = True

                btnAccept.Style.Add("display", "none")
                btnCancel.Style.Add("display", "block")

            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Protected Sub hidColseGrid_ValueChanged(sender As Object, e As EventArgs) Handles hidColseGrid.ValueChanged
        'Dim strRegisterdate As String
        'Dim strupDatedDate As String
        'Dim tempdate As Date

        Try

            'hidErrmsg.Value = hidStrErrmsg.Value

            pnlGSTVerification.Style.Add("display", "none")
            upnlGSTVerification.Update()


            If Not hid_id.Value = "0" Then

                If hidIsValidGST.Value = "1" Then
                    Dim STRDATA As String
                    Dim ardata As New ArrayList
                    Dim ArSQLScript As ArrayList = New ArrayList()

                    STRDATA = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 1)
                    STRDATA &= dbac.fn_concat("isValid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidIsValidGST.Value, 1)
                    STRDATA &= dbac.fn_concat("IsCancel", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)


                    ardata.Add(STRDATA)
                    ArSQLScript.Add("USP_U_50077_mSupplier")
                    Dim result As String = dbac.fn_sp_Execute(ArSQLScript, ardata)
                End If

                dtGSTverification = Session("sessSMdtGSTverification" + "_" + hidGID.Value)

                If hidIsValidGST.Value = "0" And dtGSTverification.Rows.Count > 0 Then
                    Dim STRDATA As String
                    Dim ardata As New ArrayList
                    Dim ArSQLScript As ArrayList = New ArrayList()

                    STRDATA = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hid_id.Value, 1)
                    STRDATA &= dbac.fn_concat("isValid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidIsValidGST.Value, 1)
                    STRDATA &= dbac.fn_concat("IsCancel", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 0)


                    ardata.Add(STRDATA)
                    ArSQLScript.Add("USP_U_50077_mSupplier")
                    Dim result As String = dbac.fn_sp_Execute(ArSQLScript, ardata)
                End If

            End If


            'Dim STRDATA As String
            'Dim strAddress As String
            'Dim ardata As New ArrayList
            'Dim ArSQLScript As ArrayList = New ArrayList()

            'dtGSTverification = Session("sessSMdtGSTverification")


            'If dtGSTverification.Rows.Count > 0 Then
            '    STRDATA = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
            '    STRDATA &= dbac.fn_concat("GSTNoType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(2)("Value"), 1)
            '    STRDATA &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(1)("Value"), 1)
            '    STRDATA &= dbac.fn_concat("isValid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 1, 1)
            '    STRDATA &= dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtName.Text, 1)
            '    STRDATA &= dbac.fn_concat("CompanyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(0)("Value"), 1)

            '    If dtGSTverification.Rows(5)("Value") <> "" Then
            '        strAddress = dtGSTverification.Rows(5)("Value") & "," & dtGSTverification.Rows(6)("Value") & "," & dtGSTverification.Rows(7)("Value")
            '    Else
            '        strAddress = dtGSTverification.Rows(6)("Value") & "," & dtGSTverification.Rows(7)("Value")
            '    End If


            '    STRDATA &= dbac.fn_concat("Address", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strAddress, 1)

            '    strRegisterdate = ""
            '    If Not IsDBNull(dtGSTverification.Rows(3)("Value")) Then
            '        If dtGSTverification.Rows(3)("Value") <> "" Then
            '            tempdate = DateTime.ParseExact(dtGSTverification.Rows(3)("Value"), "dd/MM/yyyy", CultureInfo.InvariantCulture)
            '            strRegisterdate = FormatDateTime(tempdate, DateFormat.LongDate)
            '        End If
            '    End If

            '    strupDatedDate = ""
            '    If Not IsDBNull(dtGSTverification.Rows(4)("Value")) Then
            '        If dtGSTverification.Rows(4)("Value") <> "" Then
            '            tempdate = DateTime.ParseExact(dtGSTverification.Rows(4)("Value"), "dd/MM/yyyy", CultureInfo.InvariantCulture)
            '            strupDatedDate = FormatDateTime(tempdate, DateFormat.LongDate)
            '        End If
            '    End If

            '    STRDATA &= dbac.fn_concat("RegisteredDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strRegisterdate, 1)
            '    STRDATA &= dbac.fn_concat("LastUpdatedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strupDatedDate, 1)
            '    STRDATA &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, dtGSTverification.Rows(8)("Value"), 1)
            '    STRDATA &= dbac.fn_concat("VerificationData", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("sessSMGSTVerficationData"), 1)
            '    STRDATA &= dbac.fn_concat("VerificationDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            '    STRDATA &= dbac.fn_concat("VerifiedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(Session("empid")), 0)
            'Else
            '    STRDATA = dbac.fn_concat("Type", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 2, 1)
            '    STRDATA &= dbac.fn_concat("GSTNoType", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            '    STRDATA &= dbac.fn_concat("GSTNo", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_GSTNo.Text, 1)
            '    STRDATA &= dbac.fn_concat("isValid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 1)
            '    STRDATA &= dbac.fn_concat("Name", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtName.Text, 1)
            '    STRDATA &= dbac.fn_concat("CompanyName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            '    STRDATA &= dbac.fn_concat("Address", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            '    STRDATA &= dbac.fn_concat("RegisteredDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            '    STRDATA &= dbac.fn_concat("LastUpdatedDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, "", 1)
            '    STRDATA &= dbac.fn_concat("Status", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            '    STRDATA &= dbac.fn_concat("VerificationData", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, Session("sessSMGSTVerficationData"), 1)
            '    STRDATA &= dbac.fn_concat("VerificationDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, dbac.fn_LocalDtTime(Session("offset")), 1)
            '    STRDATA &= dbac.fn_concat("VerifiedBy", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, CInt(Session("empid")), 0)
            'End If

            'ardata.Add(STRDATA)
            'ArSQLScript.Add("USP_I_50074_zGST_VerificationStatus_Log")

            'Dim result As String = dbac.fn_sp_Execute(ArSQLScript, ardata)


        Catch ex As Exception

        End Try
    End Sub

    Protected Sub dtCollection()
        Try
            dtGSTverification.Columns.Add("Name", GetType(String))
            dtGSTverification.Columns.Add("Value", GetType(String))
            dtGSTverification.AcceptChanges()
            Session("sessSMdtGSTverification" + "_" + hidGID.Value) = dtGSTverification

        Catch ex As Exception

        End Try
    End Sub

End Class
