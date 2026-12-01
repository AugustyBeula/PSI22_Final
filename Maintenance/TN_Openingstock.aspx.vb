Imports System.Data
Imports System.Xml
Partial Class Opening_stock
    Inherits System.Web.UI.Page
    Dim DBAC As New DBAccess.DBAccess
    Dim PartNumber As TextBox
    Dim item As TextBox
    Dim itemid As HiddenField
    Dim OpeningstockID As HiddenField
    Dim OpeningStock As TextBox
    Dim UOM As TextBox
    Dim UOMId As HiddenField
    Dim BranchID As HiddenField
    Dim StockPointId As HiddenField
    Dim grddisp As GridView
    Dim ds As New DataSet
    Dim gv As GridView
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            ' Me.RegisterStartupScript("Openingdate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'txtreqdt',singleClick:false});</SCRIPT>")
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            hidyear.Value = Session("FinYear")
            Hiddate.Value = "04/01/" & Session("FinYear")
            txtDate.Text = Format(Now, "dd-MMM-yyyy")
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "1"
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(24);</script>")
            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
            'btnsearch.Visible = False
            btnsearch.Style.Add("display", "none") 'Visible = False
            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            'btndelete.Visible = False
            btndelete.Style.Add("display", "none") 'Visible = False
            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnupdate.Value = "Save"
            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "none")

            Session("tagNm") = "GD_Openingstock"
            Gridhandle(sender, e)
            Dim grdbtnAdd As Button = SECONDLEVEL.FindControl("GridView_btnAdd")
            grdbtnAdd.Attributes.Add("OnClick", "return fnGridValidate();")


            ddBranch.Attributes.Add("OnChange", "return fn_BranchChange();")
            ddOpenStock.Attributes.Add("OnChange", "return fn_StockPointChange(3);")
            btnLoadList.Attributes.Add("OnClick", "return fn_StockPointChange(4);")

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try

    End Sub
    Protected Sub Gridhandle(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            SECONDLEVEL.bolAfterGridLoadCancel = True
            AddHandler SECONDLEVEL.AfterGridStaticRowLoad, AddressOf Me.AfterGridLoad
            AddHandler SECONDLEVEL.AfterRowAdd, AddressOf Me.AfterRowAdd
            AddHandler SECONDLEVEL.BeforeRowAdd, AddressOf Me.BeforeRowAdd
            AddHandler SECONDLEVEL.AfterRowUpdate, AddressOf Me.AfterRowUpdate
            AddHandler SECONDLEVEL.BeforeRowUpdate, AddressOf Me.BeforeRowUpdate
            AddHandler SECONDLEVEL.BeforeRowEdit, AddressOf Me.BeforeRowEdit
            AddHandler SECONDLEVEL.AfterRowEdit, AddressOf Me.AfterRowEdit
            AddHandler SECONDLEVEL.BeforeRowDelete, AddressOf Me.BeforeRowDelete
            AddHandler SECONDLEVEL.BeforeColumnUpdate, AddressOf Me.BeforeColumnUpdate
            AddHandler SECONDLEVEL.AfterColumnUpdate, AddressOf Me.AfterColumnUpdate
            AddHandler SECONDLEVEL.ControlClear, AddressOf Me.ControlClear
            AddHandler SECONDLEVEL.BeforeColumnEdit, AddressOf Me.BeforeColumnEdit
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Sub AfterGridLoad(ByRef bolAfterGridLoadCancel As Boolean)
        Try
            SECONDLEVEL.bolAfterGridLoadCancel = True
            loadDropdown()
            sbSelectMaxUomScale("SessOS")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub


 
    Sub AfterRowAdd(ByVal intInsertRowIndex As Int16)
        sbSelectMaxUomScale("SessOS")

    End Sub
    Sub BeforeRowAdd(ByVal intInsertRowIndex As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True

            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim lbl As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbl.Text = ""
            Dim txtitemid As TextBox = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
            Dim dt As DataTable = CType(Session("SessOS"), DataTable)
            Dim dr() As DataRow
            dr = dt.Select("PartNumber='" & txtitemid.Text & "'")
            If (dr.Length >= 1) Then
                Cancel = False
                lbl.Text = "Item - Duplication"
            End If

        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub BeforeRowEdit(ByVal intInsertRowIndex As Int16, ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub BeforeRowUpdate(ByVal intInsertRowIndex As Int16, ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub AfterRowUpdate(ByVal intInsertRowIndex As Int16)
    End Sub
    Sub AfterRowEdit(ByVal intInsertRowIndex As Int16)
    End Sub
    Sub BeforeRowDelete(ByVal intDeleteRowIndex As Int16, ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Sub BeforeColumnEdit(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)
    End Sub
    Sub BeforeColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByRef Value As String)


    End Sub
    Sub AfterColumnUpdate(ByVal intRow As Int16, ByVal intCol As Int16, ByVal Value As String)
        'Dim lbl As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
        'lbl.Text = "Testing After Column Update Events  - After Column Update" & intRow & "" & intCol
    End Sub
    Sub ControlClear(ByRef Cancel As Boolean)
        Cancel = True
    End Sub
    Protected Sub loadDropdown()
        Try

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))


            ArSQL.Add("sp_s_00201_Stock")
            ArTblNm.Add("stock")
            ArParam.Add(strparam)

            ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            '  ds = DBAC.fn_sp_DataSet("sp_s_00201_Stock", strparam)
            If Not ds Is Nothing Then
                sb_Rights()
                DBAC.sb_SelectInAssign_SI(ddBranch, "Name", "BranchID", ds.Tables("stock"))     'IDEATEC  - 4-APR-2008
                ddBranch.SelectedValue = Session("branchid")
                ddBranch.Enabled = False
                ddOpenStock.Items.Insert(0, "Select")
                sb_loadSp()
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try

    End Sub
    Sub sb_loadSp()
        Try
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String
            strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedItem.Value, 0)
            ds2 = DBAC.fn_sp_DataSet("sp_s_00202_Stock", strparam)
            If Not ds Is Nothing Then
                DBAC.sb_SelectInAssign_SI(ddOpenStock, "Name", "StockPointID", ds2.Tables(0))       'IDEATEC  - 4-APR-2008
            Else
                ddOpenStock.Items.Clear()
            End If
            sb_LoadGrid()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddpBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddBranch.SelectedIndexChanged

        'Try
        '    DBAC = New DBAccess.DBAccess()
        '    Dim ds As DataSet = New System.Data.DataSet()
        '    Dim strparam As String
        '    strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedValue, 0)
        '    ds = DBAC.fn_sp_DataSet("sp_s_00202_Stock", strparam)
        '    If Not ds Is Nothing Then
        '        DBAC.sb_SelectInAssign(ddOpenStock, "Name", "StockPointID", ds.Tables(0))
        '    Else
        '        ddOpenStock.Items.Clear()
        '    End If
        'Catch ex As Exception
        '    Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
        '    lblerrmsg.Text = ex.Message
        'End Try
    End Sub
    Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try
            'If (Session("OpeningIndexPopup") = True) Then
            ''    Session("OpeningIndexPopup") = False
            'Dim gv As GridView
            'gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            'gv.DataSource = CType(Session("SessOS"), DataTable)
            'gv.DataBind()
            'UpdatePanel1.Update()
            'Session("OpeningIndexPopup") = False
            ''Exit Sub
            ''End If
            If (HidChangeIndex.Value = "1") Then

                Dim ds1 As DataSet = New DataSet()
                Dim GVIdeaGrid As New GridView
                GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

                PartNumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                item = CType(headerRow.FindControl("txt_Item"), TextBox)
                itemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
                OpeningStock = CType(headerRow.FindControl("txt_OpeningStock"), TextBox)
                OpeningstockID = CType(headerRow.FindControl("txt_OpeningStockID"), HiddenField)
                UOM = CType(headerRow.FindControl("txt_UOM"), TextBox)
                BranchID = CType(headerRow.FindControl("txt_BranchID"), HiddenField)
                StockPointId = CType(headerRow.FindControl("txt_StockPointID"), HiddenField)



                Dim strparam As String

                strparam = DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PartNumber.Text, 1)
                strparam &= DBAC.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, BranchID.Value, 1)
                strparam &= DBAC.fn_concat("stockid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, StockPointId.Value, 0)
                ds1 = DBAC.fn_sp_DataSet("sp_s_00203_Stock", strparam)
                If Not ds1 Is Nothing Then

                    If (ds1.Tables(0).Rows.Count > 0) Then
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("itemname")) Then
                            item.Text = ds1.Tables(0).Rows(0)("itemname").ToString()
                        End If
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("ITEMID")) Then
                            itemid.Value = ds1.Tables(0).Rows(0)("ITEMID").ToString()
                        End If

                        If Not IsDBNull(ds1.Tables(0).Rows(0)("Quantity")) Then
                            OpeningStock.Text = ds1.Tables(0).Rows(0)("Quantity").ToString
                        Else
                            OpeningStock.Text = 0
                        End If

                        If Not IsDBNull(ds1.Tables(0).Rows(0)("openstockid")) Then
                            OpeningstockID.Value = ds1.Tables(0).Rows(0)("openstockid").ToString()
                        Else
                            OpeningstockID.Value = 0
                        End If

                        If Not IsDBNull(ds1.Tables(0).Rows(0)("uomnm")) Then
                            UOM.Text = ds1.Tables(0).Rows(0)("uomnm").ToString()
                        End If
                        If ddBranch.SelectedItem.Value = "-1" Then
                            BranchID.Value = 0
                        Else
                            BranchID.Value = ddBranch.SelectedValue
                        End If
                        If ddOpenStock.SelectedItem.Value = "-1" Then
                            StockPointId.Value = 0
                        Else
                            StockPointId.Value = ddOpenStock.SelectedValue
                        End If
                    End If
                End If
            End If
            If (HidChangeIndex.Value = "2") Then
                Try
                    Dim ds2 As DataSet = New System.Data.DataSet()
                    Dim strparam As String
                    strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedItem.Value, 0)
                    ds2 = DBAC.fn_sp_DataSet("sp_s_00202_Stock", strparam)
                    If Not ds Is Nothing Then
                        DBAC.sb_SelectInAssign_SI(ddOpenStock, "Name", "StockPointID", ds2.Tables(0))       'IDEATEC  - 4-APR-2008
                    Else
                        ddOpenStock.Items.Clear()
                    End If
                    sb_LoadGrid()
                Catch ex As Exception
                    Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
                    lblerrmsg.Text = ex.Message
                End Try
            End If


            If (HidChangeIndex.Value = "3") Then
                sessionclear()
                ' sb_LoadGrid()
            End If

            If (HidChangeIndex.Value = "4") Then
                sessionclear()
                sb_LoadGrid()
            End If

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub ddopenStock_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
       
    End Sub
    'Private Sub sb_Loaddata()
    '    Try
    '        Dim strparam As String
    '        If ddOpenStock.SelectedItem.Text <> "Select" Then
    '            strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedValue, 1)
    '            strparam &= DBAC.fn_concat("StockpointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddOpenStock.SelectedValue, 0)
    '            ds = DBAC.fn_sp_DataSet("sp_s_00204_Stock", strparam)
    '            If Not ds Is Nothing Then
    '                grddisp = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
    '                Session("SessOS") = ds.Tables(0)
    '                grddisp.DataSource = ds.Tables(0)
    '                grddisp.DataBind()
    '                UpdatePanel1.Update()
    '            End If
    '        End If
    '    Catch ex As Exception
    '        Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
    '        lblerrmsg.Text = ex.Message
    '    End Try
    'End Sub


    Sub sb_LoadGrid()
        Try

            gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim dt As DataTable
            dt = CType(Session("SessOS"), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessOS") = dt
            If (ddBranch.SelectedValue <> "-1" And ddOpenStock.SelectedValue <> "-1") Then
                Dim strparam As String
                strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddBranch.SelectedValue, 1)
                strparam &= DBAC.fn_concat("StockpointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddOpenStock.SelectedValue, 0)

                ds = DBAC.fn_sp_DataSet("sp_s_00204_Stock", strparam)
                If Not ds Is Nothing Then
                    Session("SessOS") = ds.Tables(0)
                End If
            End If
            Me.SECONDLEVEL.GridViewDataBind("SessOS")
            gridFill()
            'gv.DataSource = CType(Session("SessOS"), DataTable)
            'gv.DataBind()
            UpdatePanel1.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim dt As DataTable

            dt = CType(Session("SessOS"), DataTable)
            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False

                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                GVIdeaGrid.DataSource = dt
                GVIdeaGrid.DataBind()
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub hidGridFill_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGridFill.ValueChanged
        gridFill()
    End Sub
    Sub sbSelectMaxUomScale(ByVal SessDtNm As String)
        Try
            Dim dtuom As New DataTable
            If (Not Session(SessDtNm) Is Nothing) Then
                dtuom = CType(Session(SessDtNm), DataTable)
                If (dtuom.Rows.Count > 0) Then
                    Dim aruom(dtuom.Rows.Count) As Int16
                    Dim lindex As Int16
                    For lindex = 0 To dtuom.Rows.Count - 1
                        If (Not IsDBNull(dtuom.Rows(lindex)("uomscale"))) Then
                            aruom(lindex) = dtuom.Rows(lindex)("uomscale")
                        Else
                            aruom(lindex) = 0
                        End If
                    Next
                    Array.Sort(aruom)
                    Array.Reverse(aruom)
                    hidMaxUomScale.Value = aruom(0)
                Else
                    hidMaxUomScale.Value = "0"
                End If
            Else
                hidMaxUomScale.Value = "0"
            End If
        Catch ex As Exception
            Dim lbex As Label = CType(Me.SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbex.Text = ex.Message
        End Try
    End Sub
    Private Sub sessionclear()
        Try
            If Not (Session("SessOS") Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessOS"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessOS") = dt
            End If
            gridFill()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sessionclear1(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        sessionclear()
    End Sub
    'Sub sb_Rights()
    '    Try
    '        If (ds.Tables("ModulesUserRights").Rows.Count > 0) Then
    '            DBAC.ModuleName = ds.Tables("ModulesUserRights").Rows(0)("Name")
    '            Me.Title = ds.Tables("ModulesUserRights").Rows(0)("PageTitle")
    '        End If

    '        If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
    '            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
    '        End If

    '        Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
    '        HidRights.Value = DBAC.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
    '        Dim strRights As String = HidRights.Value
    '        Dim arRights = strRights.Split("_")
    '        Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
    '        If (HidRights.Value.Trim = "") Then
    '            Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
    '        End If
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

            If (ds.Tables("ModulesUserRights1").Rows.Count = 0 And ds.Tables("ModulesUserRights2").Rows.Count = 0) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If

            Dim HidRights As HiddenField = CType(AMDVC.FindControl("hid_Rights"), HiddenField)
            HidRights.Value = dbac.fn_Get2DTString(ds.Tables("ModulesUserRights"), ds.Tables("ModulesUserRights1"), ds.Tables("ModulesUserRights2"), Session("isSupervisor"))
            Dim strRights As String = HidRights.Value
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            'If (strDateRights.ToLower = "y") Then
            '    divdt.Style.Add("Display", "table-cell")
            'Else
            '    divdt.Style.Add("Display", "none")
            'End If
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        DBAC.ModuleId = ModuleRights.ModuleEnumtype.OPENINGSTOCK
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
