Imports System.Data
Imports DevExpress.Web
Imports DevExpress.Data.Filtering
Imports DevExpress.XtraPrinting
Imports DevExpress.Utils
Imports DevExpress.Web.Export
Imports DevExpress.XtraGrid
Imports System.Globalization
Partial Class Reports_RP_CommonItemPricing
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim dsCP As New DataSet
    Dim modRights As New ModuleRights
    Dim alstrSQL As String
    Dim strdatetime As String
    Dim dsmR As New DataSet


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            strdatetime = dbac.fn_LocalDt(Session("offset"))
            hidCurrDt.Value = strdatetime
            Me.ClientScript.RegisterStartupScript(Me.GetType(), "txtDateFrom", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDateFrom',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")

            sb_ModuleDet()
            sb_Rights()

            Session("sessExporterName") = "gvwCommonItemPricing"

            If Not IsPostBack Then
                txtDateFrom.Value = hidCurrDt.Value
                'sb_FillDataset()
            ElseIf Not Session("DS_CP") Is Nothing Then
                sb_LoadReport()
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_FillDataset()
        Try
            'alstrSQL = "RP_1111_S_PriceListSalPur"
            Dim strparam As String = ""
            Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2
            Dim txt_Propertyusrctrltxt As TextBox
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim strPropSQL As String = ""
            Dim cbo_PropertyGroup As New DropDownList
            Dim gvPIndex As Integer
            Dim GVProperties As DataList

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)

            strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtDateFrom.Value, 1)

            If txt_ItemName.Text <> "" Then
                strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemName.Text, 1)
            Else
                strparam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If txt_ItemCode.Text <> "" Then
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txt_ItemCode.Text, 1)
            Else
                strparam &= dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            If Not cbo_PropertyGroup.SelectedItem Is Nothing Then
                If cbo_PropertyGroup.SelectedItem.Text <> "Select" Then
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cbo_PropertyGroup.SelectedItem.Text, 1)
                Else
                    strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
                End If
            Else
                strparam &= dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 1)
            End If

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                txt_Propertyusrctrl = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                txt_Propertyusrctrltxt = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
                txt_Propertyusrctrl.UsrCtrl_AcceptChanges()
            Next

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim lbl_Propertyid As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblpropertyid"), HtmlGenericControl)
                Dim lbl_name As HtmlGenericControl = CType(GVProperties.Items(gvPIndex).FindControl("lblname"), HtmlGenericControl)
                If (propertyvaluetxt.Value.Trim <> "") Then
                    If strPropSQL.Trim <> "" Then
                        strPropSQL = strPropSQL & " And "
                    End If
                    strPropSQL &= "  mIP.property" & lbl_Propertyid.InnerText & " = '" & propertyvaluetxt.Value & "' "
                End If
            Next

            If strPropSQL.Trim <> "" Then
                strparam &= dbac.fn_concat("strWHProp", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strPropSQL, 0)
            Else
                strparam &= dbac.fn_concat("strWHProp", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, "", 0)
            End If

            dsCP.Clear()
            'dbac.fn_ReportDataSet(alstrSQL, strparam, dsCP, "CommonItemPricing")
            dsCP = dbac.fn_sp_DataSetTblNm("RP_1111_S_PriceListSalPur", strparam, "CommonItemPricing")

            If Not dsCP Is Nothing Then
                Session("DS_CP") = dsCP
            End If





            'strparam = dbac.fn_concat("Date", DBAccess.DBAccess.EnumDbtype.DbTypeDate, txtDateFrom.Value, 1)
            ''strparam=dbac.fn_concat ("ItemName",DBAccess.DBAccess .EnumDbtype .DbTypeVarChar 

            'dsCP = dbac.fn_sp_DataSetTblNm("", strparam, "CommonItemPricing")

            'If Not dsCP Is Nothing Then
            '    Session("DS_CP") = dsCP
            'End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try

            If Not Session("DS_CP") Is Nothing Then
                dsCP = CType(Session("DS_CP"), DataSet)
            End If

            If Not dsCP Is Nothing Then
                gvwCommonItemPricing.DataSource = dsCP
                gvwCommonItemPricing.DataBind()
            Else
                gvwCommonItemPricing.DataSource = Nothing
                gvwCommonItemPricing.DataBind()
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.RP_COMMONITEMPRICING
            Dim strPath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strPath.Substring(strPath.LastIndexOf("/"))
            Dim ArSql As New ArrayList()
            Dim ArParam As New ArrayList()
            Dim ArTblNm As New ArrayList()
            modRights.sb_RightsProc(ArSql, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            dsmR = dbac.fn_sp_DataSetTblNm(ArSql, ArParam, ArTblNm)
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_Rights()
        Try
            If (dsmR.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = dsmR.Tables("ModulesUserRights").Rows(0)("Name")
                Me.Title = dsmR.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (dsmR.Tables("ModulesUserRights1").Rows.Count = 0 And dsmR.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
                If (dsmR.Tables("ModulesUserRights1").Rows.Count = 0 And dsmR.Tables("ModulesUserRights2").Rows.Count > 0) Then
                    If (dsmR.Tables("ModulesUserRights2").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If

                If (dsmR.Tables("ModulesUserRights2").Rows.Count = 0 And dsmR.Tables("ModulesUserRights1").Rows.Count > 0) Then
                    If (dsmR.Tables("ModulesUserRights1").Rows(0)("Report") = 0) Then
                        Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            sb_FillDataset()
            sb_LoadReport()
            Dim gvPIndex As Integer
            Dim GVProperties As DataList
            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)

            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            Dim txt_Name As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Name.FindControl("txtsearch"), TextBox)
            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            txt_ItemCode.Text = hid_PartNumber.Value
            txt_ItemName.Text = hid_ItemName.Value

            If hid_PartNumber.Value <> "" Then
                txt_ItemName.Enabled = False
            End If
            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = propertyvaluetxt.Value
            Next

            'For Each col As GridViewDataColumn In gvwCommonItemPricing.Columns
            '    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
            '    col.Settings.AutoFilterCondition = AutoFilterCondition.Equals
            'Next

            For Each column As GridViewColumn In gvwCommonItemPricing.Columns
                Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                If col IsNot Nothing Then
                    For inti As Integer = 0 To gvwCommonItemPricing.VisibleRowCount - 1
                        Dim value As Object = gvwCommonItemPricing.GetRowValues(inti, col.FieldName)
                        If value IsNot Nothing Then
                            If Not TypeOf value Is DBNull Then
                                If TypeOf value Is String Then
                                    col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                    Exit For
                                Else
                                    Exit For
                                End If
                            End If
                        Else
                            Exit For
                        End If
                    Next
                End If
            Next

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            txtDateFrom.Value = hidCurrDt.Value
            dsCP.Clear()
            'Session("DS_CP").clear()

            Dim gvPIndex As Integer
            Dim GVProperties As DataList
            Dim txt_PartNumber As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlPartNumber"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemCode As TextBox = CType(txt_PartNumber.FindControl("txtsearch"), TextBox)
            Dim txt_Item As Usr_Ctrl_SearchListVer2 = CType(Me.GRID.FindControl("usrctrlItemName"), Usr_Ctrl_SearchListVer2)
            Dim txt_ItemName As TextBox = CType(txt_Item.FindControl("txtsearch"), TextBox)
            Dim cbo_PropertyGroup As DropDownList
            txt_ItemCode.Text = ""
            txt_ItemName.Text = ""

            Dim hid_PartNumber As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlPartNumber"), HiddenField)
            Dim hid_ItemName As HiddenField = CType(Me.GRID.FindControl("hid_usrctrlItemName"), HiddenField)
            Dim hid_ItemId As HiddenField = CType(Me.GRID.FindControl("hidItemID"), HiddenField)
            hid_PartNumber.Value = ""
            hid_ItemName.Value = ""
            hid_ItemId.Value = ""

            GVProperties = CType(Me.GRID.FindControl("GVProperties"), DataList)
            GVProperties.DataSource = Nothing
            GVProperties.DataBind()
            cbo_PropertyGroup = CType(Me.GRID.FindControl("cboPropertyGroup"), DropDownList)
            cbo_PropertyGroup.SelectedValue = "-1"

            For gvPIndex = 0 To GVProperties.Items.Count - 1
                Dim propertyvaluetxt As HiddenField = CType(GVProperties.Items(gvPIndex).FindControl("propertyvaluetxt"), HiddenField)
                Dim txt_Propertyusrctrl As Usr_Ctrl_SearchListVer2 = CType(GVProperties.Items(gvPIndex).FindControl("propertyvalue"), Usr_Ctrl_SearchListVer2)
                Dim txt_Propertyusrctrltxt As TextBox = CType(txt_Propertyusrctrl.FindControl("txtsearch"), TextBox)
                txt_Propertyusrctrltxt.Text = ""
                propertyvaluetxt.Value = ""
            Next

            If cbo_PropertyGroup.Items.Count = 2 Then
                cbo_PropertyGroup.SelectedIndex = 1
            Else
                cbo_PropertyGroup.SelectedItem.Value = "-1"
            End If
            GRID.cboPropertyGroup_SelectedIndexChanged(sender, e)

            gvwCommonItemPricing.DataSource = ""
            gvwCommonItemPricing.DataBind()
            Dim i As Integer
            For i = 0 To gvwCommonItemPricing.Columns.Count - 1
                gvwCommonItemPricing.UnGroup(gvwCommonItemPricing.Columns(i))
            Next
            gvwCommonItemPricing.FilterExpression = ""

            Session("DS_CP") = Nothing

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

   
   
    'Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
    '    Try
    '        Dim ps As New PrintingSystem
    '        Dim link As New GridViewLink(gweCommonItemPricing)
    '        ps = link.CreatePS()
    '        ps.PageSettings.Landscape = True
    '        Dim stream As New System.IO.MemoryStream()
    '        ps.ExportToPdf(stream)
    '        WriteToResponse("export", True, "pdf", stream)
    '        stream.Close()
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try

    'End Sub
    'Protected Sub WriteToResponse(ByVal fileName As String, ByVal saveAsFile As Boolean, ByVal fileFormat As String, ByVal stream As System.IO.MemoryStream)
    '    Try
    '        If Page Is Nothing OrElse Page.Response Is Nothing Then
    '            Return
    '        End If
    '        Dim disposition As String
    '        If saveAsFile Then
    '            disposition = "attachment"
    '        Else
    '            disposition = "inline"
    '        End If
    '        Page.Response.Clear()
    '        Page.Response.Buffer = False
    '        Page.Response.AppendHeader("Content-Type", String.Format("application/{0}", fileFormat))
    '        Page.Response.AppendHeader("Content-Transfer-Encoding", "binary")
    '        Page.Response.AppendHeader("Content-Disposition", String.Format("{0}; filename={1}.{2}", disposition, fileName, fileFormat))
    '        Page.Response.BinaryWrite(stream.GetBuffer())
    '        Page.Response.End()
    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try

    'End Sub

    Protected Sub gvwCommonItemPricing_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwCommonItemPricing.CustomColumnDisplayText
        Dim hiIn As CultureInfo = New CultureInfo("hi-In")
        If e.Value Is DBNull.Value Then
            If e.Column.FieldName = "SaleRate" Or e.Column.FieldName = "PurchaseRate" Then
                e.DisplayText = "0.00"
            End If
        Else          
            If e.Column.FieldName = "SaleRate" Or e.Column.FieldName = "PurchaseRate" Then
                Dim price As Decimal = Convert.ToDecimal(e.Value)
                Dim precision As Int16 = e.Value.ToString.IndexOf(".") + 1
                If e.Value = "0" Then
                    e.DisplayText = "0.00"
                ElseIf e.Value.ToString.Substring(precision) = "00" Or precision = 0 Then
                    e.DisplayText = String.Format(hiIn, "{0:#,#.00;;""}", price)
                Else
                    If e.Value.ToString.Substring(precision + 1) = "0" Or e.Value.ToString.Substring(precision + 1) = "" Then
                        e.DisplayText = String.Format(hiIn, "{0:#,#.#0;;""}", price)
                    Else
                        e.DisplayText = String.Format(hiIn, "{0:#,#.##;;""}", price)
                    End If
                End If
            End If
        End If

    End Sub

    
End Class