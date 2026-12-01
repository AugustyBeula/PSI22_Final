Imports Microsoft.VisualBasic
Imports System.Data
Public Class Grid_MachineSupplierGroup
    Dim ParentObj As System.Web.UI.Control
    Dim dt As New DataTable
    Dim strparam As String
    Dim ds As New DataSet
    Dim dbac As New DBAccess.DBAccess
    Sub sb_AferGridLoad(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByVal suppid As String)
        Try

            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim btn_Item As Button = CType(headerRow.FindControl("btn_Item"), Button)
            Dim txtqty As TextBox = CType(headerRow.FindControl("txt_Qty"), TextBox)
            Dim txt_Rate As TextBox = CType(headerRow.FindControl("txt_Rate"), TextBox)
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()

            If suppid <> "0" And HttpContext.Current.Session("SupplierMachineItemflag") <> Nothing Then
                ArParam.Add(dbac.fn_concat("Supplierid", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, suppid, 0))
                ArSQL.Add("SP_013028_S_MachineGroups")
                ArTblNm.Add("MG")
                ArParam.Add(strparam)
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                dt = ds.Tables("MG")
                HttpContext.Current.Session("SessSuppMachGroup") = dt
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub GetParentObj(ByRef varParentObj As System.Web.UI.Control)
        ParentObj = varParentObj
    End Sub

    Sub sb_beforerowadd(ByVal GVIdeaGrid As GridView, ByVal lblerrmsg As Label, ByRef Cancel As Boolean)
        Try
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            Dim txtmachinegroupid As HiddenField = CType(headerRow.FindControl("txt_MachineGroupID"), HiddenField)
            Dim dt As DataTable = CType(HttpContext.Current.Session("SessSuppMachGroup"), DataTable)

            ''strparam = dbac.fn_concat("SupplierID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, suppid, 1)
            ''strparam &= dbac.fn_concat("MachineID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, txtitemid.Value, 0)

            ''ds = dbac.fn_sp_DataSetTblNm("sp_01309_S_SupplierMachineChk", strparam, "chkitem")
            ''If Not ds Is Nothing Then

            ''    If dt.Rows.Count > 0 Then
            ''        If (dt.Rows(0)(0) > 0) Then
            ''            Cancel = False
            ''            lblerrmsg.Text = "Item - Duplication"
            ''        End If
            ''    End If
            ''End If
            'Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            'Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            'Dim dt As DataTable = CType(HttpContext.Current.Session("SessMMIB"), DataTable)
            Dim dritem() As DataRow
            If dt.Rows.Count > 0 Then
                dritem = dt.Select("MachineGroupID=" & txtmachinegroupid.Value)
                If (dritem.Length >= 1) Then
                    Cancel = False
                    lblerrmsg.Text = "Machine Group - Duplication"
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intRow As Int16, ByRef Cancel As Boolean, ByVal lblerrmsg As Label, ByVal GVIdeaGrid As GridView)
        Try
            Cancel = True

            '    Dim GVIdeaGrid As GridView
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow
            GVIdeaGrid = CType(headerRow.FindControl("GV_IdeaGrid"), GridView)


            Dim hidRightsRate As HiddenField
            Dim txt_Rate As TextBox
            Dim amdvc As Object
            amdvc = ParentObj.Parent.FindControl("AMDVC")
            hidRightsRate = amdvc.FindControl("hid_Rate")
            txt_Rate = CType(headerRow.FindControl("txt_Rate"), TextBox)

            If (hidRightsRate.Value.ToLower = "y") Then
            Else
                txt_Rate.Attributes.Remove("disabled")
                txt_Rate.Attributes.Add("disabled", True)
            End If


        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

End Class
