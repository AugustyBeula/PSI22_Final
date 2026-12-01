Imports System.Xml
Imports System.IO
Imports System.Data
Partial Class Maintenance_Item_Pricing_Final
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim intStockpointID As Int16
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Physicaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If (Request.QueryString("BranchCommon") <> Nothing And Request.QueryString("BranchCommon") <> 0) Then
                hidBranchCommon.Value = Request.QueryString("BranchCommon")
                'Dhanam-04-Jan-2011
                lblhead.Text = "Item Pricing-Common"
                'Dhanam-04-Jan-2011
            Else
                hidBranchCommon.Value = 0
            End If
            If Request.QueryString("id") <> Nothing And Request.QueryString("id") <> "" Then
                Dim strsplitDateSPB() As String = Request.QueryString("id").ToString.Split("~")
                intStockpointID = strsplitDateSPB(0)
                If strsplitDateSPB(0) = "0" Then
                    hidBranchCommon.Value = "1"
                    'Dhanam-04-Jan-2011
                    lblhead.Text = "Item Pricing-Common"
                    'Dhanam-04-Jan-2011
                Else
                    hidBranchCommon.Value = 0
                End If
            End If
            If hidBranchCommon.Value = "1" Then
                ddpBranch.Visible = False
                lbl_Branch.Visible = False
                Session("sessionquery") = " tmItemRates.branchid=0"
            Else
                Session("sessionquery") = " tmItemRates.branchid=" & Session("branchid")
            End If

            sb_ModuleDet()

            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            txtreqdt.Enabled = False
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            hidmode.Value = "1"
            Dim btnsearch As HtmlInputButton = CType(AMDVC.FindControl("btnsearch"), HtmlInputButton)
            btnsearch.Value = "List"

            Dim btnupdate As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
            btnupdate.Value = "Save"
            Dim btndelete As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
            btndelete.Disabled = True
            Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
            btnPrint.Style.Add("display", "none")
            Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
            btnReport.Style.Add("Display", "none")

            'Me.RegisterStartupScript("PrintDisable", "<script language='javascript'> fnPrintDisable();</script>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")
            'IdeaTec 30-Apr-2008 Nathan


            hiddiv.Value = "0"
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("Masterindex") = "4"
            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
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

            specificRootName = "GD_Itempricing"
          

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
            If (Not Page.IsPostBack) Then
                loadDropdown()
                Session("tagNm") = "GD_Itempricing"
                txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))
                Session("SessItemID" + "_" + hidGID.Value) = Nothing
                pnlPartNumber.Style.Add("display", "none")
            End If


            'User Rights
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            'User Rights
            strparam = ""

            If Session("ItemPricingflag") <> Nothing And Request.QueryString("id") <> "" Then
                Dim strsplitDateSPB() As String = Request.QueryString("id").ToString.Split("~")
                intStockpointID = strsplitDateSPB(0)
                txtreqdt.Text = strsplitDateSPB(1) 'Request.QueryString("id")
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(0), 1) 'ddpBranch.SelectedItem.Value, 1)
                strparam &= dbac.fn_concat("date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strsplitDateSPB(1), 0) 'Request.QueryString("id"), 0)
                ArSQL.Add("SP_00155_S_ItemPricing")
                ArParam.Add(strparam)
                ArTblNm.Add("ITP")
                '                hidBranchCommon.Value = strsplitDateSPB(0)
                If hidBranchCommon.Value <> "1" Then
                    ddpBranch.Enabled = False
                    ddpBranch.SelectedValue = intStockpointID
                Else
                    ddpBranch.Visible = False
                    lbl_Branch.Visible = False
                End If
                divdt.Style.Add("display", "none")
                hiddiv.Value = "1"
            End If
            'If Session("ItemPricingCommonflag") <> Nothing And Request.QueryString("id") <> "" Then
            '    Dim strsplitDateSPB() As String = Request.QueryString("id").ToString.Split("~")
            '    intStockpointID = strsplitDateSPB(0)
            '    txtreqdt.Text = strsplitDateSPB(1) 'Request.QueryString("id")
            '    strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, strsplitDateSPB(0), 1) 'ddpBranch.SelectedItem.Value, 1)
            '    strparam &= dbac.fn_concat("date", DBAccess.DBAccess.EnumDbtype.DbTypeDBDate, strsplitDateSPB(1), 0) 'Request.QueryString("id"), 0)
            '    ArSQL.Add("SP_00155_S_ItemPricing")
            '    ArParam.Add(strparam)
            '    ArTblNm.Add("ITP")
            '    hidBranchCommon.Value = strsplitDateSPB(2)
            '    If hidBranchCommon.Value <> "1" Then
            '        ddpBranch.Enabled = False
            '        ddpBranch.SelectedValue = intStockpointID
            '    Else
            '        ddpBranch.Visible = False
            '        lbl_Branch.Visible = False
            '    End If
            '    divdt.Style.Add("display", "none")
            '    hiddiv.Value = "1"
            'End If


            ' Nathan 5-Aug-2008
            sb_RateRights()
            ' Nathan 5-Aug-2008


        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    ' Nathan 5-Aug-2008
    Sub sb_RateRights()
        Dim dsRights As New DataSet
        Dim ArSQL As New ArrayList
        Dim ArTblNm As New ArrayList
        Dim ArParam As New ArrayList
        Dim strParam As String = ""

        ArTblNm.Add("PurRate")
        ArSQL.Add("SP_00261_S_UserRights")
        strparam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.PURCHASERATE, 1)
        strparam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
        ArParam.Add(strparam)

        ArTblNm.Add("SaleRate")
        ArSQL.Add("SP_00261_S_UserRights")
        strparam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.SALERATE, 1)
        strparam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
        ArParam.Add(strparam)

        ArTblNm.Add("StockRate")
        ArSQL.Add("SP_00261_S_UserRights")
        strparam = dbac.fn_concat("ModuleId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleEnumtype.STOCKRATE, 1)
        strparam &= dbac.fn_concat("ExecutiveId", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("empid"), 0)
        ArParam.Add(strParam)

        dsRights = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)



        hidPurRate.Value = dbac.fn_Get2DTString(dsRights.Tables("PurRate"), dsRights.Tables("PurRate1"), dsRights.Tables("PurRate2"), Session("isSupervisor"))
        hidSaleRate.Value = dbac.fn_Get2DTString(dsRights.Tables("SaleRate"), dsRights.Tables("SaleRate1"), dsRights.Tables("SaleRate2"), Session("isSupervisor"))
        'hidStockRate.Value = dbac.fn_Get2DTString(dsRights.Tables("StockRate"), dsRights.Tables("StockRate1"), dsRights.Tables("StockRate2"), Session("isSupervisor"))
        If (Session("isSupervisor") = False) Then
            If hidPurRate.Value = "" And hidSaleRate.Value = "" Then 'And hidStockRate.Value = "" Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        End If
    End Sub
    ' Nathan 5-Aug-2008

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
            If Not ds Is Nothing Then
                sb_Rights()
                dbac.sb_SelectInAssign_SI(ddpBranch, "Name", "BranchID", ds.Tables(3))  'IDEATEC  - 4-APR-2008
                ddpBranch.SelectedValue = Session("branchid")
                ddpBranch.Enabled = False
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(Me.THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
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
            Dim arRights = strRights.Split("_")
            Dim strDateRights As String = arRights(ConfigurationManager.AppSettings("dtRightsIndex"))
            If (strDateRights.ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
                hidDateOver.Value = "1"
            Else
                divdt.Style.Add("Display", "none")
                hidDateOver.Value = "0"
            End If
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        If hidBranchCommon.Value = 1 Then
            dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEMPRICINGCOMMAN
        Else
            dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEMPRICING
        End If
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Session("SessItemID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessItem" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessItem" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessItem" + "_" + hidGID.Value) = dt
            End If

            Me.THIRDLEVEL.sb_ctrlEnable()
            Me.THIRDLEVEL.gridFill()
            If hidBranchCommon.Value = "1" Then
                ddpBranch.Visible = False
                lbl_Branch.Visible = False
                Session("ItemPricingCommonflag") = Nothing
            Else
                Session("ItemPricingflag") = Nothing
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(Me.THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub sb_GridFill(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub

    Protected Sub ddpBranch_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddpBranch.SelectedIndexChanged
        hidbranchid.Value = ddpBranch.SelectedItem.Value
    End Sub
End Class
