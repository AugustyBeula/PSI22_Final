Imports System.Xml
Imports System.Data
Partial Class Masters_ItemPricing
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        Try
            Me.RegisterStartupScript("Physicaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "0"
            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
            btnupdate.Value = "Save"
            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
            ' btnsearch.Visible = False
            btnsearch.Style.Add("Display", "none")


            Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
            ' btnsearch.Visible = False
            btnReport.Style.Add("Display", "none")


            Dim grdbtnAdd As Button = SECONDLEVEL.FindControl("GridView_btnAdd")
            grdbtnAdd.Attributes.Add("OnClick", "return fnGridValidate();")
            ddpBranch.Attributes.Add("OnChange", "return fn_BranchChange();")
            '   btnLoadList.Attributes.Add("OnClick", "return fn_StockPointChange(4);")
            GRID1_Load(sender, e)
            If (Not Page.IsPostBack) Then
                Session("tagNm") = "GD_Itempricing"
                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub GRID1_Load(ByVal sender As Object, ByVal e As System.EventArgs)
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
            If (Not Page.IsPostBack) Then
                loadDropdown()
            End If
            'Dim btnpop As Button = Me.SECONDLEVEL.FindControl("btn_item")
            'btnpop.Attributes.Add("Onclick", "return fnOpenPopUp();")
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Sub AfterRowAdd(ByVal intInsertRowIndex As Int16)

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
            Dim dt As DataTable = CType(Session("SessItem"), DataTable)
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
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))



            strparam = ""

            ArSQL.Add("sp_s_00157_tmItemRates")
            ArParam.Add(strparam)
            ArTblNm.Add("IP")
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            'ds = dbac.fn_sp_DataSet("sp_s_00157_tmItemRates", strparam)
            If Not ds Is Nothing Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(ddpBranch, "Name", "BranchID", ds.Tables(3))  'IDEATEC  - 4-APR-2008
                ddpBranch.SelectedValue = Session("branchid")
                ddpBranch.Enabled = False
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub sb_LoadItems(ByVal sender As Object, ByVal e As System.EventArgs) Handles HiddenSecondLevel.ValueChanged
        Try

            Dim ds1 As DataSet = New DataSet()
            Dim strRet As String = ""
            Dim strparam As String = ""
            If (Session("PhysicalIndexPopup") = True) Then
                Dim gv As GridView
                gv = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                gv.DataSource = CType(Session("SessItem"), DataTable)
                gv.DataBind()
                UpdatePanel1.Update()
                Session("PhysicalIndexPopup") = False
                Exit Sub
            End If
            If (HidChangeIndex.Value = "1") Then
                Dim GVIdeaGrid As GridView
                GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
                Dim headerRow As GridViewRow = GVIdeaGrid.HeaderRow

                Dim PartNumber As TextBox = CType(headerRow.FindControl("txt_Partnumber"), TextBox)
                Dim txtItemName As TextBox = CType(headerRow.FindControl("txt_ItemName"), TextBox)
                Dim txtItemID As HiddenField = CType(headerRow.FindControl("txt_ItemID"), HiddenField)
                Dim txtPurRate As TextBox = CType(headerRow.FindControl("txt_PurRate"), TextBox)
                Dim txtPurDate As TextBox = CType(headerRow.FindControl("txt_PurDate"), TextBox)
                Dim txtNewPurRate As TextBox = CType(headerRow.FindControl("txt_NewPurRate"), TextBox)
                Dim txtSalesRate As TextBox = CType(headerRow.FindControl("txt_SalesRate"), TextBox)
                Dim txtSalesDate As TextBox = CType(headerRow.FindControl("txt_SalesDate"), TextBox)
                Dim txtNewSalesRate As TextBox = CType(headerRow.FindControl("txt_NewSalesRate"), TextBox)
                Dim txtStockRate As TextBox = CType(headerRow.FindControl("txt_StockRate"), TextBox)
                Dim txt_StockDate As TextBox = CType(headerRow.FindControl("txt_StockDate"), TextBox)
                Dim txt_NewStockRate As TextBox = CType(headerRow.FindControl("txt_NewStockRate"), TextBox)
                Dim hidBranchID As HiddenField = CType(headerRow.FindControl("txt_BranchID"), HiddenField)
                Dim txtItemRateId As HiddenField = CType(headerRow.FindControl("txt_ItemRateId"), HiddenField)

                Dim strdate As DateTime
                strparam = dbac.fn_concat("ItemCode", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, PartNumber.Text, 1)
                strparam &= dbac.fn_concat("CurrentDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtreqdt.Text, 1)
                strparam &= dbac.fn_concat("branchid", DBAccess.DBAccess.EnumDbtype.DbTypeNumeric, ddpBranch.SelectedItem.Value, 0)


                ds1 = dbac.fn_sp_DataSet("SP_00153_s_tmItemRates", strparam)

                Dim strdt As String = dbac.fn_LocalDt(Session("offset"))
                If Not ds1 Is Nothing Then

                    If (ds1.Tables(0).Rows.Count > 0) Then
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("Name")) Then
                            txtItemName.Text = ds1.Tables(0).Rows(0)("Name")
                        End If
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("ItemId")) Then
                            txtItemID.Value = ds1.Tables(0).Rows(0)("ItemId")
                        End If
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("PurRate")) Then
                            Dim arpurrate() As String
                            If (ds1.Tables(0).Rows(0)("PurRate").ToString.IndexOf("$") > -1) Then
                                arpurrate = ds1.Tables(0).Rows(0)("PurRate").ToString.Split("$")
                                txtPurRate.Text = arpurrate(0)
                                txtPurDate.Text = arpurrate(1)
                                If (txtPurDate.Text = txtreqdt.Text) Then
                                    txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                                End If
                            Else
                                txtPurRate.Text = 0
                                txtPurDate.Text = strdt
                            End If
                        Else
                            txtPurRate.Text = 0
                            txtPurDate.Text = strdt
                        End If
                        'If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
                        '    strdate = ds.Tables(0).Rows(0)("Date")
                        '    txtPurDate.Text = Format(strdate, "dd-MMM-yy")
                        'End If
                        If Not IsDBNull(ds1.Tables(0).Rows(0)("SaleRate")) Then
                            Dim arsalerate() As String
                            If (ds1.Tables(0).Rows(0)("SaleRate").ToString.IndexOf("$") > -1) Then
                                arsalerate = ds1.Tables(0).Rows(0)("SaleRate").ToString.Split("$")
                                txtSalesRate.Text = arsalerate(0)
                                txtSalesDate.Text = arsalerate(1)
                                If (txtSalesDate.Text = txtreqdt.Text) Then
                                    txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                                End If
                            Else
                                txtSalesRate.Text = 0
                                txtSalesDate.Text = strdt
                            End If
                        Else
                            txtSalesRate.Text = 0
                            txtSalesDate.Text = strdt
                        End If
                        'If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
                        '    txtSalesDate.Text = Format(strdate, "dd-MMM-yy")
                        'End If

                        If Not IsDBNull(ds1.Tables(0).Rows(0)("StockRate")) Then
                            '   txtStockRate.Text = ds.Tables(0).Rows(0)("StockRate")
                            Dim arstockrate() As String
                            If (ds1.Tables(0).Rows(0)("StockRate").ToString.IndexOf("$") > -1) Then
                                arstockrate = ds1.Tables(0).Rows(0)("StockRate").ToString.Split("$")
                                txtStockRate.Text = arstockrate(0)
                                txt_StockDate.Text = arstockrate(1)
                                If (txt_StockDate.Text = txtreqdt.Text) Then
                                    txtItemRateId.Value = ds1.Tables(0).Rows(0)("itemrateid")
                                End If
                            Else
                                txtStockRate.Text = 0
                                txt_StockDate.Text = strdt
                            End If
                        Else
                            txtStockRate.Text = 0
                            txt_StockDate.Text = strdt
                        End If
                        'If Not IsDBNull(ds.Tables(0).Rows(0)("Date")) Then
                        '    txt_StockDate.Text = Format(strdate, "dd-MMM-yy")
                        'End If
                        If ddpBranch.SelectedItem.Value = "-1" Then
                            hidBranchID.Value = 0
                        Else
                            hidBranchID.Value = ddpBranch.SelectedItem.Value
                        End If
                    End If
                End If
            End If
            If (HidChangeIndex.Value = "2") Then
                '  sb_LoadGrid()
            End If

            HidChangeIndex.Value = ""
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

   
    Sub sb_LoadGrid()
        Try
            dbac = New DBAccess.DBAccess()
            Dim ds2 As DataSet = New System.Data.DataSet()
            Dim grddisp As GridView
            grddisp = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim dt As DataTable
            dt = CType(Session("SessItem"), DataTable)
            dt.Rows.Clear()
            dt.AcceptChanges()
            Session("SessItem") = dt
            If (ddpBranch.SelectedValue <> "-1" And txtreqdt.Text.Trim <> "") Then
                Dim strparam As String = ""
                strparam = dbac.fn_concat("CurrentDate", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, txtreqdt.Text, 1)
                strparam &= dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ddpBranch.SelectedValue, 0)
                ds2 = dbac.fn_sp_DataSet("SP_00156_s_tmItemRates", strparam)
                If Not ds2 Is Nothing Then
                    Session("SessItem") = ds2.Tables(0)
                End If
            End If
            gridFill()
            UpdatePanel1.Update()

            UpdatePanelThird.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub ddpBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddpBranch.SelectedIndexChanged
        sessionclear()
    End Sub
    Public Sub gridFill()

        Try
            Dim GVIdeaGrid As GridView
            GVIdeaGrid = CType(Me.SECONDLEVEL.FindControl("GV_IdeaGrid"), GridView)
            Dim dt As DataTable

            dt = CType(Session("SessItem"), DataTable)
            If (dt.Rows.Count = 0 Or dt Is Nothing) Then
                Me.SECONDLEVEL.bolHeaderFlag = False
                Me.SECONDLEVEL.GridView_DataBind()
                Me.SECONDLEVEL.GridHeader()
                GVIdeaGrid.FooterRow.Visible = False
                GVIdeaGrid.Rows(0).Visible = False
            Else
                Me.SECONDLEVEL.GridViewDataBind("SessItem")
                'GVIdeaGrid.DataSource = dt
                'GVIdeaGrid.DataBind()
                If (GVIdeaGrid.Rows.Count >= 1) Then
                    Me.SECONDLEVEL.GridHeader()
                End If
            End If
            UpdatePanelThird.Update()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Protected Sub hidGridFill_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidGridFill.ValueChanged
        gridFill()
    End Sub

    Protected Sub btnLoadList_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadList.Click
        sb_LoadGrid()
    End Sub


    Private Sub sessionclear()
        Try
            If Not (Session("SessItem") Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessItem"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessItem") = dt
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
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If
            '            If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEMPRICING
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            If Not (Session("SessItem") Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessItem"), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessItem") = dt
            End If
            gridFill()
            txtreqdt.Text = Format(dbac.fn_LocalDt(Session("offset")), "dd-MMM-yy")
            '      ddpBranch.SelectedValue = "-1"
            'Dim GVbtnadd As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnAdd"), Button)
            'GVbtnadd.Visible = True
            'Dim GVbtnUpdate As Button = CType(Me.SECONDLEVEL.FindControl("GridView_btnUpdate"), Button)
            'GVbtnUpdate.Style.Add("display", "none")


            UpdatePanelThird.Update()
            ' Me.SECONDLEVEL.gridFill()
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(SECONDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_GridFill(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        gridFill()
    End Sub
    
End Class


