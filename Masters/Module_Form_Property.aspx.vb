Imports System
Imports System.Data
Imports DevExpress.Web
Partial Class Masters_Module_Form_Property
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim strparam As String = ""
        Dim dt As New DataTable
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        If Not ds Is Nothing Then
            sb_Rights()
        End If

        If Not Page.IsPostBack Then
            FillDataset()
        End If
    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.ModuleFormProperty
            hid_ModID.Value = dbac.ModuleId
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_Rights()
        Try
            If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
                dbac.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
                'Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
            End If
            If (Session("isSupervisor") = False) Then
                If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                    Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
                End If
            End If

            If ds.Tables("ModulesUserRights2").Rows.Count > 0 Then
                If ds.Tables("ModulesUserRights2").Rows(0)("UPDATE") = 1 Then
                    btn_Add.Style.Add("display", "table-cell")
                Else
                    btn_Add.Style.Add("display", "none")
                End If
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub FillDataset()
        Dim strPropSQL As String = ""
        Dim strTable As String = ""
        Dim strTemp_Customer As String = ""
        Dim strTemp_Item As String = ""
        Dim strSQL As String = ""
        Dim dsSD As New DataSet
        Dim StrParam As String
        Try
            Session("grd_MFProperty") = Nothing

            Dim strFDate As String = ""
            Dim strTDate As String = ""

            StrParam = ""

            strSQL = "USP_50114_S_FormProperty"

            'dbac.fn_ReportDataSet(strSQL, StrParam, dsSD, "grd_MFProperty")
            dsSD = dbac.fn_sp_DataSetTblNm(strSQL, StrParam, "grd_MFProperty")

            If Not dsSD Is Nothing Then
                If dsSD.Tables.Count > 0 Then
                    Session("grd_MFProperty") = dsSD.Tables(0)
                End If
            End If

            If Not Session("grd_MFProperty") Is Nothing Then
                sb_LoadReport()
            End If
        Catch ex As Exception
        End Try
    End Sub
    Private Sub sb_LoadReport()
        Try
            FormPropertyGroupload()
            If Not Session("grd_MFProperty") Is Nothing Then
                grd_MFProperty.DataSource = Session("grd_MFProperty")
                grd_MFProperty.SettingsPager.AlwaysShowPager = False
                grd_MFProperty.DataBind()
            End If

            For rowIndex As Integer = 0 To grd_MFProperty.VisibleRowCount - 1
                Dim colPropertyGroup As GridViewDataColumn = grd_MFProperty.Columns("FormPropertyGroup")
                Dim cmbPropertyGroup As ASPxComboBox = TryCast(grd_MFProperty.FindRowCellTemplateControl(rowIndex, colPropertyGroup, "cmbFormPropertyGroup"), ASPxComboBox)

                'cmbPropertyGroup.SelectedItem.Text = colPropertyGroup
                Dim FormPropertyID As String = grd_MFProperty.GetRowValues(rowIndex, "FormPropertyID").ToString()
                Dim FormPropertyGroupText As String = grd_MFProperty.GetRowValues(rowIndex, "FormPropertyGroupText").ToString()
                If FormPropertyID > 0 Then
                    cmbPropertyGroup.Enabled = False
                    cmbPropertyGroup.TextField = FormPropertyGroupText
                    cmbPropertyGroup.ValueField = FormPropertyGroupText
                    cmbPropertyGroup.Value = FormPropertyGroupText
                End If
            Next
            'grd_MFProperty.DataBind()
            'UPLGRD.Update()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub FormPropertyGroupload()
        Try
            Dim dtPropertyGroup As New DataTable
            dtPropertyGroup = Session("PropertyGroup")
            Dim dsT As New DataSet
            Dim strparam As String = ""
            dsT = dbac.fn_sp_DataSet("USP_50113_S_aFormProperties", strparam)
            dtPropertyGroup = dsT.Tables(0)
            dtPropertyGroup.AcceptChanges()
            Session("PropertyGroup") = dtPropertyGroup
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub grd_MFProperty_CustomColumnDisplayText(sender As Object, e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles grd_MFProperty.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.No" Then
                e.DisplayText = e.VisibleRowIndex.ToString + 1
            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub cmbFormPropertyGroup_Init(sender As Object, e As EventArgs)
        Dim PropertyGroup As ASPxComboBox = CType(sender, ASPxComboBox)

        If Cache("PropertyGroup") Is Nothing Then
            Cache("PropertyGroup") = Session("PropertyGroup")
        End If
        PropertyGroup.DataSource = Cache("PropertyGroup")
        'dbac.sb_SelectInAssign_SI(PropertyGroup, "PropertyGroup", "PropertyGroup", Cache("PropertyGroup"))
        PropertyGroup.DataBind()
    End Sub

    Protected Sub btn_Add_Click(sender As Object, e As EventArgs) Handles btn_Add.Click
        Dim alstrSQL As ArrayList = New ArrayList
        Dim alstrData As ArrayList = New ArrayList
        Dim strdata As String = ""
        Dim Reuslt As String = ""
        For rowIndex As Integer = 0 To grd_MFProperty.VisibleRowCount - 1

            Dim PropertyGroup As String = ""
            Dim colPropertyGroup As GridViewDataColumn = grd_MFProperty.Columns("FormPropertyGroup")
            Dim cmbPropertyGroup As ASPxComboBox = TryCast(grd_MFProperty.FindRowCellTemplateControl(rowIndex, colPropertyGroup, "cmbFormPropertyGroup"), ASPxComboBox)

            Dim FormPropertyID As String = grd_MFProperty.GetRowValues(rowIndex, "FormPropertyID").ToString()
            Dim FormModuleID As String = grd_MFProperty.GetRowValues(rowIndex, "FormModuleID").ToString()

            If Not cmbPropertyGroup Is Nothing Then
                If Not cmbPropertyGroup.SelectedItem Is Nothing Then
                    PropertyGroup = cmbPropertyGroup.SelectedItem.Value
                    strdata = dbac.fn_concat("FormPropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, FormPropertyID, 1)
                    strdata &= dbac.fn_concat("FormModuleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, FormModuleID, 1)
                    strdata &= dbac.fn_concat("GroupID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PropertyGroup, 0)
                    alstrSQL.Add("USP_50115_IU_FormProperty")
                    alstrData.Add(strdata)
                End If
            End If
        Next
        Reuslt = dbac.fn_sp_Execute(alstrSQL, alstrData)
        FillDataset()
        If Reuslt = 1 Then
            lblErrormsg.Text = "Data Updated Successfully"
            btn_Add.Style.Add("display", "none")
        Else
            lblErrormsg.Text = "No Data Selected"
        End If
    End Sub

    Protected Sub btn_clear_Click(sender As Object, e As EventArgs) Handles btn_clear.Click
        FillDataset()
        btn_Add.Style.Add("display", "table-cell")
        lblErrormsg.Text = ""
        Response.Redirect("../Masters/Module_Form_Property.aspx")
    End Sub
End Class
