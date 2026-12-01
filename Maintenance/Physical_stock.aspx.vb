Imports System.Data
Imports System.Xml
Partial Class Physical_stock_
    Inherits System.Web.UI.Page
    Dim DBAC As New DBAccess.DBAccess
    Dim txtPartNumber As TextBox
    Dim txtitem As TextBox
    Dim hiditemid As HiddenField
    Dim hiditemPhystockID As HiddenField
    Dim txtPhysicalStock As TextBox
    Dim txtUOM As TextBox
    Dim hidUOMId As HiddenField
    Dim hidBranchID As HiddenField
    Dim hidStockPointId As HiddenField
    Dim hidModeflag As HiddenField
    Dim gv As GridView
    Dim ds As New DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            hidyear.Value = Session("FinYear")
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "1"
            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
            btnsearch.Style.Add("display", "none") 'Visible = False
            Dim btnAdd As HtmlInputButton = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
            btnAdd.Style.Add("display", "none")

            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnupdate.Value = "Save"
            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "none")
            txtreqdt.Text = DBAC.fn_LocalDt(Session("timeoffset"))
            hidDate.Value = DBAC.fn_LocalDt(Session("timeoffset"))
            Session("tagNm") = "GD_Physicalstock"
            Gridhandle(sender, e)
            Me.RegisterStartupScript("Physicaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.RegisterStartupScript("close1", "<script language='javascript'>fnload(1);</script>")
            Dim grdbtnAdd As Button = SECONDLEVEL.FindControl("GridView_btnAdd")
            grdbtnAdd.Attributes.Add("OnClick", "return fnGridValidate();")
            ddpBranch.Attributes.Add("OnChange", "return fn_BranchChange();")
            ddpPhyStock.Attributes.Add("OnChange", "return fn_StockPointChange(3);")
            '  ddpBranch.Attributes.Add("OnChange", "return fn_sessionclear();")
            btnLoadList.Attributes.Add("OnClick", "return fn_StockPointChange(4);")
           
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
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
            'Dim txtPhysicalStock As TextBox = Me.SECONDLEVEL.FindControl("txt_Physical")
            'txtPhysicalStock.Attributes.Add("onkeypress", "return PrecessKeyDecimal(this,event);")
            'Dim btnpop As Button = Me.SECONDLEVEL.FindControl("btn_item")
            'btnpop.Attributes.Add("Onclick", "return fnOpenPopUp();")
            '   If (Request.QueryString("id") <> "0" And Request.QueryString("id") <> Nothing) Then
            ' SECONDLEVEL.GridViewDataBind("SessPS")
            'End If
            sbSelectMaxUomScale("SessPS")
         
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intInsertRowIndex As Int16)
        sbSelectMaxUomScale("SessPS")
    End Sub
    Sub BeforeRowAdd(ByVal intInsertRowIndex As Int16, ByRef Cancel As Boolean)
        Try
            Cancel = True
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

            Dim lbl As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lbl.Text = ""
            Dim txtitemid As HiddenField = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
            Dim dt As DataTable = CType(Session("SessPS"), DataTable)
            Dim dr() As DataRow
            dr = dt.Select("ItemId=" & txtitemid.Value)
            If (dr.Length >= 1) Then
                Cancel = False
                lbl.Text = "Item - Duplication"
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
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


            'DBAC = New DBAccess.DBAccess()
            'Dim ds As DataSet = New System.Data.DataSet()
            strparam = ""
            '   ds = DBAC.fn_sp_DataSet("sp_s_00191_Stock", strparam)

            ArSQL.Add("sp_s_00191_Stock")
            ArParam.Add(strparam)
            ArTblNm.Add("PS")
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, DBAC.ModuleId, Session("empid"))
            ds = DBAC.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not ds Is Nothing Then
                sb_Rights()
                DBAC.sb_SelectInAssign_SI(ddpBranch, "Name", "BranchID", ds.Tables(3))  'IDEATEC  - 4-APR-2008
                ddpBranch.SelectedValue = Session("branchid")
                ddpBranch.Enabled = False
                HidChangeIndex.Value = 2
                sb_loadstockpoint()
            End If

            gridFill()

            'SECONDLEVEL.GridViewDataBind("SessPS")
            UpdatePanel1.Update()

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadItems(ByVal sender As Object, ByVal e As EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try
            DBAC = New DBAccess.DBAccess()

            If (HidChangeIndex.Value = "1") Then
                Dim ds1 As DataSet = New DataSet()
                Dim GVIdeaGrid As GridView
                GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

                txtPartNumber = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                txtitem = CType(headerRow.FindControl("txt_Item"), TextBox)
                hiditemid = CType(headerRow.FindControl("txt_Itemid"), HiddenField)
                hiditemPhystockID = CType(headerRow.FindControl("txt_ItemphysicalStockID"), HiddenField)
                txtPhysicalStock = CType(headerRow.FindControl("txt_Physical"), TextBox)
                txtUOM = CType(headerRow.FindControl("txt_uom"), TextBox)
                hidBranchID = CType(headerRow.FindControl("txt_BranchID"), HiddenField)
                hidStockPointId = CType(headerRow.FindControl("txt_StockPointID"), HiddenField)


                Dim strparam As String
                strparam = DBAC.fn_concat("itemcode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, txtPartNumber.Text, 1)
                strparam &= DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ddpBranch.SelectedItem.Value, 1)
                strparam &= DBAC.fn_concat("StockPointid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ddpPhyStock.SelectedItem.Value, 1)
                strparam &= DBAC.fn_concat("Currentdate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtreqdt.Text, 0)

                ' ds = DBAC.fn_sp_DataSet("sp_s_00193_Stock", strparam)
                ds1 = DBAC.fn_sp_DataSet("sp_s_00195_Stock", strparam)

                If Not ds1 Is Nothing Then

                    If (ds1.Tables(0).Rows.Count > 0) Then
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("itemname")) Then
                            txtitem.Text = ds1.Tables(0).Rows(0)("itemname").ToString()
                        End If
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("ITEMID")) Then
                            hiditemid.Value = ds1.Tables(0).Rows(0)("ITEMID").ToString()
                        End If
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("uomnm")) Then
                            txtUOM.Text = ds1.Tables(0).Rows(0)("uomnm").ToString()
                        End If


                        If Not IsDBNull(ds1.Tables(0).Rows(0)("Quantity")) Then
                            txtPhysicalStock.Text = ds1.Tables(0).Rows(0)("Quantity").ToString()
                            '  hidModeflag.Value = "U"
                        Else
                            txtPhysicalStock.Text = 0
                            ' hidModeflag.Value = "I"
                        End If


                        If Not IsDBNull(ds1.Tables(0).Rows(0)("itemphysicalstockid")) Then
                            hiditemPhystockID.Value = ds1.Tables(0).Rows(0)("itemphysicalstockid").ToString()

                        Else
                            hiditemPhystockID.Value = 0
                        End If



                        If ddpBranch.SelectedItem.Value = "-1" Then
                            hidBranchID.Value = 0
                        Else
                            hidBranchID.Value = ddpBranch.SelectedItem.Value
                        End If
                        If ddpPhyStock.SelectedItem.Value = "-1" Then
                            hidStockPointId.Value = 0
                        Else
                            hidStockPointId.Value = ddpPhyStock.SelectedItem.Value
                        End If
                    End If
                End If
            End If
            If (HidChangeIndex.Value = "2") Then
                Try
                    DBAC = New DBAccess.DBAccess()
                    Dim ds2 As DataSet = New System.Data.DataSet()
                    Dim strparam As String
                    strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpBranch.SelectedItem.Value, 0)
                    ds2 = DBAC.fn_sp_DataSet("sp_s_00192_Stock", strparam)
                    If Not ds2 Is Nothing Then
                        DBAC.sb_SelectInAssign_SI(ddpPhyStock, "Name", "StockPointID", ds2.Tables(0))   'IDEATEC  - 4-APR-2008
                    Else
                        ddpPhyStock.Items.Clear()
                    End If
                    sessionclear()
                    ' sb_LoadGrid()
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
    Sub sb_loadstockpoint()
        Try
            DBAC = New DBAccess.DBAccess()
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim strparam As String
            strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpBranch.SelectedItem.Value, 0)
            ds2 = DBAC.fn_sp_DataSet("sp_s_00192_Stock", strparam)
            If Not ds2 Is Nothing Then
                DBAC.sb_SelectInAssign_SI(ddpPhyStock, "Name", "StockPointID", ds2.Tables(0))   'IDEATEC  - 4-APR-2008
            Else
                ddpPhyStock.Items.Clear()
            End If
            sessionclear()
            ' sb_LoadGrid()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub sb_LoadGrid()
        Try

            gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim dt As DataTable
            dt = CType(Session("SessPS"), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessPS") = dt
            If (ddpBranch.SelectedValue <> "-1" And ddpPhyStock.SelectedValue <> "-1" And txtreqdt.Text.Trim <> "") Then
                Dim strparam As String
                strparam = DBAC.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpBranch.SelectedValue, 1)
                strparam &= DBAC.fn_concat("StockpointID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpPhyStock.SelectedValue, 1)
                strparam &= DBAC.fn_concat("PDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtreqdt.Text, 0)
                ds = DBAC.fn_sp_DataSet("sp_s_00194_Stock", strparam)
                If Not ds Is Nothing Then
                    Session("SessPS") = ds.Tables(0)
                End If
            End If
            Me.SECONDLEVEL.GridViewDataBind("SessPS")
            ' Me.SECONDLEVEL.GridView_DataBind()
            gridFill()

            'gv.DataSource = CType(Session("SessPS"), DataTable)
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

            dt = CType(Session("SessPS"), DataTable)
            Dim dr() As DataRow
            Dim strCurrentmode As String = ConfigurationManager.AppSettings("ModeFlagNm") & "<>'X'"
            dr = dt.Select(strCurrentmode)
            If (dr.Length = 0 Or dr Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                'Me.SECONDLEVEL.GridViewDataBind("SessPS")
                'GVIdeaGrid.DataSource = dt
                'GVIdeaGrid.DataBind()
                'If (GVIdeaGrid.Rows.Count >= 1) Then
                '    Me.SECONDLEVEL.GridHeader()
                'End If
            End If

            dr = dt.Select("ItemPhysicalstockid=0") ' & ItemPhysicalid.Value) 
            If (dr.Length >= 1) Then
                Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                btndelete.Style.Add("display", "none")
                '  btndelete.Visible = False
            Else
                Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                btndelete.Visible = True
            End If
            ' UpdatePanel2.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub hidGridFill_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGridFill.ValueChanged
        gridFill()
    End Sub

    Private Sub sessionclear()
        Try
            If Not (Session("SessPS") Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessPS"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPS") = dt
            End If
            gridFill()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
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
        DBAC.ModuleId = ModuleRights.ModuleEnumtype.PHYSICALSTOCK
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Dim dt As DataTable
            If Not (Session("SessPS") Is Nothing) Then

                dt = CType(Session("SessPS"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessPS") = dt
                gridFill()
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

End Class
