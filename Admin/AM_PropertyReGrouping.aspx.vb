Imports System.Data
Partial Class Admin_AM_PropertyReGrouping
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess

    Private Sub sbFillPropertyGroups()
        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim arTblNm As New ArrayList
        Dim strParam As String = ""
        Dim dsCombo As New DataSet
        Try
            strParam = dbac.fn_concat("ID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 0, 0)
            arSql.Add("SP_00227_S_PropertyGroup_Property")
            arData.Add(strParam)
            arTblNm.Add("PropertyGroup")

            dsCombo = dbac.fn_sp_DataSetTblNm(arSql, arData, arTblNm)
            If Not dsCombo Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboPropertyGroups, "PropertyGroup", "PropertyGroup", dsCombo.Tables("PropertyGroup"))
                cboPropertyGroups.SelectedIndex = 0
            End If

            If cboPropertyGroups.Items.Count = 2 Then
                cboPropertyGroups.SelectedIndex = 1
            End If
        Catch ex As System.Exception
            lblErrorMsg.Text = ex.Message
        Finally
            arSql = Nothing
            arData = Nothing
            arTblNm = Nothing
            dsCombo = Nothing
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        If (Session("isSupervisor") = False) Then
            Response.Redirect("../General/GN_Rights.aspx")
        End If

        cboPropertyValueFilter.BackColor = System.Drawing.Color.FromArgb(226, 212, 244)
        lstItems.BackColor = System.Drawing.Color.FromArgb(226, 212, 244)
        lstSelectedItems.BackColor = System.Drawing.Color.FromArgb(228, 250, 212)
        cboPropertyValue.BackColor = System.Drawing.Color.FromArgb(228, 250, 212)
        lblErrorMsg.Text = ""

        If Not IsPostBack Then
            'sbFillPropertyGroups()
            btnUpdateReset_Click(Nothing, Nothing)
            SetCtrlFocus(cboPropertyGroups)
        End If
    End Sub

    Private Sub sbFillProperties()
        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim arTblNm As New ArrayList
        Dim strParam As String = ""
        Dim dsItems As New DataSet
        Try
            Dim ltItem As New ListItem("Select", -1)
            cboProperty.Items.Clear()
            cboPropertyValueFilter.Items.Clear()
            cboPropertyValue.Items.Clear()

            cboProperty.Items.Add(ltItem)
            cboPropertyValueFilter.Items.Add(ltItem)
            cboPropertyValue.Items.Add(ltItem)

            lstItems.Items.Clear()
            lstSelectedItems.Items.Clear()

            strParam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPropertyGroups.SelectedValue, 0)
            arSql.Add("SP_10221_S_Property")
            arData.Add(strParam)
            arTblNm.Add("Property")

            dsItems = dbac.fn_sp_DataSetTblNm(arSql, arData, arTblNm)
            If Not dsItems Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboProperty, "Name", "PropertyID", dsItems.Tables("Property"))
                cboProperty.SelectedIndex = 0
            End If

            If cboProperty.Items.Count = 2 Then
                cboProperty.SelectedIndex = 1
            End If

            If cboProperty.SelectedIndex > 0 Then
                cboProperty_SelectedIndexChanged(Nothing, Nothing)
            Else
                cboPropertyValue.Items.Add(New ListItem("Select", -1))
                cboPropertyValue.SelectedValue = -1

                cboPropertyValueFilter.Items.Add(New ListItem("Select", -1))
                cboPropertyValueFilter.SelectedValue = -1
            End If
        Catch ex As System.Exception
            lblErrorMsg.Text = ex.Message
        Finally
            arSql = Nothing
            arData = Nothing
            arTblNm = Nothing
            dsItems = Nothing
        End Try
    End Sub

    Private Sub sbFillItems()
        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim arTblNm As New ArrayList
        Dim strParam As String = ""
        Dim dsItems As New DataSet
        Dim strIgnoreItems As String = ""
        Dim intLoop As Integer

        Try
            lstItems.Items.Clear()
            cboPropertyValue.SelectedValue = "-1"

            For intLoop = 0 To lstSelectedItems.Items.Count - 1
                strIgnoreItems &= ", " & lstSelectedItems.Items(intLoop).Value
            Next

            If strIgnoreItems <> "" Then
                strIgnoreItems = Mid(strIgnoreItems, 3)
            End If

            strParam = dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPropertyGroups.SelectedValue, 1)
            strParam &= dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboProperty.SelectedValue, 1)
            strParam &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPropertyValueFilter.SelectedItem.Text, 1)
            strParam &= dbac.fn_concat("strIgnoreItems", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strIgnoreItems, 1)
            strParam &= dbac.fn_concat("ItemName", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtItem.Text, 0)

            arSql.Add("SP_02102_S_PropertyGroupItems")
            arData.Add(strParam)
            arTblNm.Add("Items")

            dsItems = dbac.fn_sp_DataSetTblNm(arSql, arData, arTblNm)
            If Not dsItems Is Nothing Then
                lstItems.DataSource = dsItems.Tables("Items")
                lstItems.DataTextField = "Name"
                lstItems.DataValueField = "ItemID"
                lstItems.DataBind()
            End If

        Catch ex As System.Exception
            lblErrorMsg.Text = ex.Message
        Finally
            arSql = Nothing
            arData = Nothing
            arTblNm = Nothing
            dsItems = Nothing
        End Try
    End Sub

    Private Sub sbFillPropertyValues()
        Dim arSql As New ArrayList
        Dim arData As New ArrayList
        Dim arTblNm As New ArrayList
        Dim strParam As String = ""
        Dim dsPropertyValues As New DataSet
        Try
            Dim ltItem As New ListItem("Select", -1)
            cboPropertyValueFilter.Items.Clear()
            cboPropertyValue.Items.Clear()

            cboPropertyValueFilter.Items.Add(ltItem)
            cboPropertyValue.Items.Add(ltItem)

            lstItems.Items.Clear()
            lstSelectedItems.Items.Clear()

            strParam = dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboProperty.SelectedValue, 0)
            arSql.Add("SP_10222_S_PropertyValues")
            arData.Add(strParam)
            arTblNm.Add("PropertyValues")

            dsPropertyValues = dbac.fn_sp_DataSetTblNm(arSql, arData, arTblNm)
            If Not dsPropertyValues Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboPropertyValue, "Value", "Property_DDLID", dsPropertyValues.Tables("PropertyValues"))
                dbac.sb_SelectInAssign_SI(cboPropertyValueFilter, "Value", "Property_DDLID", dsPropertyValues.Tables("PropertyValues"))
            End If

        Catch ex As System.Exception
            lblErrorMsg.Text = ex.Message
        Finally
            arSql = Nothing
            arData = Nothing
            arTblNm = Nothing
            dsPropertyValues = Nothing
        End Try
    End Sub

    Protected Sub btnLeft_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnLeft.Click
        Try
            Dim intSelectedIndexes() As Integer = lstItems.GetSelectedIndices
            Dim lst As ListItem
            Dim alListItems As New ArrayList

            Dim lngLoop As Long
            For lngLoop = 0 To intSelectedIndexes.Length - 1
                lst = lstItems.Items(intSelectedIndexes(lngLoop))
                alListItems.Add(lst)
            Next

            For lngLoop = 0 To alListItems.Count - 1
                lst = CType(alListItems.Item(lngLoop), ListItem)
                lstSelectedItems.Items.Add(lst)
                lstItems.Items.Remove(lst)
            Next

            lstSelectedItems.SelectedIndex = -1
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnRight_Click(ByVal sender As Object, ByVal e As System.Web.UI.ImageClickEventArgs) Handles btnRight.Click
        Try
            Dim intSelectedIndexes() As Integer = lstSelectedItems.GetSelectedIndices
            Dim lst As ListItem
            Dim alListItems As New ArrayList

            Dim lngLoop As Long
            For lngLoop = 0 To intSelectedIndexes.Length - 1
                lst = lstSelectedItems.Items(intSelectedIndexes(lngLoop))
                alListItems.Add(lst)
            Next

            For lngLoop = 0 To alListItems.Count - 1
                lst = CType(alListItems.Item(lngLoop), ListItem)
                lstItems.Items.Add(lst)
                lstSelectedItems.Items.Remove(lst)
            Next

            lstItems.SelectedIndex = -1
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub cboProperty_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboProperty.SelectedIndexChanged
        sbFillPropertyValues()
        txtItem.Text = ""
        upnlItemname.Update()
        SetCtrlFocus(cboPropertyValueFilter)
    End Sub

    Protected Sub cboPropertyGroups_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPropertyGroups.SelectedIndexChanged
        sbFillProperties()
        SetCtrlFocus(cboProperty)
    End Sub

    Protected Sub cboPropertyValueFilter_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPropertyValueFilter.SelectedIndexChanged
        lstItems.Items.Clear()
        cboPropertyValue.SelectedValue = "-1"
        txtItem.Text = ""
        upnlItemname.Update()
        SetCtrlFocus(cboPropertyValueFilter)
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim intLoop As Integer
        Dim strparam As String
        Try
            For intLoop = lstSelectedItems.Items.Count - 1 To 0 Step -1
                strparam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, lstSelectedItems.Items(intLoop).Value, 1)
                strparam &= dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, cboProperty.SelectedItem.Value, 1)
                strparam &= dbac.fn_concat("Value", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, cboPropertyValue.SelectedItem.Text, 0)
                lstSelectedItems.Items.RemoveAt(intLoop)
                dbac.fn_sp_Execute_Del("SP_02103_U_UpdatePropertyValues", strparam)
                lblErrorMsg.Text = "Updated Successfully."
            Next intLoop

            SetCtrlFocus(btnUpdate)
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnUpdateReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdateReset.Click
        Try
            lstItems.Items.Clear()
            lstSelectedItems.Items.Clear()
            cboPropertyValue.Items.Clear()
            cboPropertyValueFilter.Items.Clear()
            cboProperty.Items.Clear()
            
            sbFillPropertyGroups()
            If cboPropertyGroups.SelectedIndex > 0 Then
                cboPropertyGroups_SelectedIndexChanged(Nothing, Nothing)
            Else
                cboProperty.Items.Add(New ListItem("Select", -1))
                cboProperty.SelectedValue = -1
            End If
            txtItem.Text = ""
            'UpnlItem.Update()
            SetCtrlFocus(cboPropertyGroups)
        Catch ex As Exception
            lblErrorMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub SetCtrlFocus(ByVal ctl As Object)
        Dim SCMR As ScriptManager = ScriptManager.GetCurrent(Me.Page)
        SCMR.SetFocus(ctl)
    End Sub

    Protected Sub btnLoad_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoad.Click
        sbFillItems()
        SetCtrlFocus(btnLoad)
    End Sub
    Protected Sub sbItem(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidItem.ValueChanged
        sbFillItems()
        SetCtrlFocus(txtItem)
    End Sub
End Class