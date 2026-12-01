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
Imports System.IO

Partial Class Maintenance_TN_ProcductDesign
    Inherits System.Web.UI.Page

    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim intindex, intADelet As Int16
    Dim lngsearchlist As New SearchList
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

            Session("MasterIndex") = "6"
            Session("ManufacturIndex") = "7"
            Session("GeneralIndex") = Nothing
            Me.ClientScript.RegisterStartupScript(Me.GetType, "closedate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnDate',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Approvaldate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtApprovaldate',ifFormat:'dd-M-y',button:'btnAppDate',singleClick:false});</SCRIPT>")
            hidyear.Value = Session("Finyear")
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))
            hiddate.Value = dbac.fn_LocalDt(Session("timeoffset"))

            If Not IsPostBack Then
                pnlPartNewNumber.Style.Add("display", "none")
                If (Not Request.QueryString("id") Is Nothing) Then
                    hidid.Value = Request.QueryString("id").ToString()
                    If (Not Request.QueryString("IsPopup") Is Nothing) Then
                        Session("ProductDesignflag") = 1
                    End If
                Else
                    hidid.Value = 0
                End If
            End If

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (hidid.Value <> 0 And Session("ProductDesignflag") <> Nothing) Then
                hidmode.Value = Session("ProductDesignflag")
            Else
                hidmode.Value = "0"
            End If

            'Me.RegisterStartupScript("close3", "<script language='javascript'>fnload(1);</script>")

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            ArParam.Add(dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, ModuleRights.ModuleOptions.ProcessLossPercent, 0))
            ArSQL.Add("SP_00502_S_GetKeyOptions")
            ArTblNm.Add("Options")

            Dim ReportFileNameMainMaster As String
            Dim xmlDoc As New XmlDocument()
            Dim speRootIdOther As String
            Dim specificRootName As String

            Dim xpathQuery As String
            Dim specificRootNode As XmlNode
            Dim sessionDtNameNode As XmlNode
            Dim sessionDelIdNameNode As XmlNode
            Dim xpathQueryother As String
            Dim specificRootNodeother As XmlNode
            Dim sessionDtNameNodeother As XmlNode
            Dim sessionDtDelNodeother As XmlNode


            If Not Page.IsPostBack Then

                Dim guid As Guid = guid.NewGuid()     ' Generate a new GUID
                guidString = guid.ToString()
                hidGID.Value = guidString

            End If



            'Loading XML
            ReportFileNameMainMaster = Server.MapPath("~\xml") & "\IdeaGridXMLFileVer8.xml"
            xmlDoc.Load(ReportFileNameMainMaster)
            HttpContext.Current.Session("guid") = hidGID.Value
            specificRootName = "GD_ProductDesign"
            speRootIdOther = "GD_ProductDesignStages"

            ' Construct the XPath query to select the specific root node For Item Grid
            xpathQuery = String.Format("//{0}", specificRootName)
            specificRootNode = xmlDoc.SelectSingleNode(xpathQuery)
            ' Select the nodes to be updated
            sessionDtNameNode = specificRootNode.SelectSingleNode("properties/SessionDtName")
            sessionDelIdNameNode = specificRootNode.SelectSingleNode("properties/SessionDelIdName")


            ' Construct the XPath query to select the specific root node for Othercharges
            xpathQueryother = String.Format("//{0}", speRootIdOther)
            specificRootNodeother = xmlDoc.SelectSingleNode(xpathQueryother)
            ' Select the nodes to be updated
            sessionDtNameNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDtName")
            sessionDtDelNodeother = specificRootNodeother.SelectSingleNode("properties/SessionDelIdName")


            ' Check if nodes are found and update their values by appending the GUID
            If sessionDtNameNode IsNot Nothing Then
                sessionDtNameNode.InnerText &= "_" & hidGID.Value
            End If

            If sessionDelIdNameNode IsNot Nothing Then
                sessionDelIdNameNode.InnerText &= "_" & hidGID.Value
            End If
            If sessionDtNameNodeother IsNot Nothing Then
                sessionDtNameNodeother.InnerText &= "_" & hidGID.Value
            End If

            If sessionDtDelNodeother IsNot Nothing Then
                sessionDtDelNodeother.InnerText &= "_" & hidGID.Value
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

            'Dim service As New ProductDesignService
            'Dim hidValue As String = service.GetHiddenValue(hidGID.Value)

            Response.Cookies("UserGUID").Value = hidGID.Value


            If (Not Page.IsPostBack) Then
                HttpContext.Current.Session("SessPDesignID" + "_" + hidGID.Value) = Nothing
                HttpContext.Current.Session("SessProdDesStageID" + "_" + hidGID.Value) = Nothing
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_ProductDesign", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                hidGridFormatStage.Value = dbac.fnFormatGridVer1("GD_ProductDesignStages", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                ScriptManager1.SetFocus(txtDesignNo)
            End If


            If (hidid.Value <> "0") Then
                strparam = dbac.fn_concat("DesignID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidid.Value, 0)
                ArSQL.Add("SP_02212_S_ProductDesign")
                ArTblNm.Add("ProductDesign")
                ArParam.Add(strparam)
            End If

            If (ArSQL.Count > 0) Then
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            End If


            If Not ds Is Nothing Then
                sb_Rights()

                If ds.Tables("Options").Rows.Count > 0 Then
                    hidProcessLossPercent.Value = ds.Tables("Options").Rows(0)("Value")
                    If Not Page.IsPostBack Then txtProcessLossPercent.Text = hidProcessLossPercent.Value
                End If

                If (hidid.Value <> "0" And Session("ProductDesignflag") <> Nothing) Then
                    pnlIsActive.Style.Add("display", "table-cell")
                    If (ds.Tables("ProductDesign").Rows.Count > 0) Then

                        With ds.Tables("ProductDesign")
                            'Me.RegisterStartupScript("Print", "<script language='javascript'>fnPrint();</script>")

                            If Not IsDBNull(.Rows(0)("DesignNo")) Then
                                txtDesignNo.Text = .Rows(0)("DesignNo")
                            End If

                            If Not IsDBNull(.Rows(0)("Date")) Then
                                txtDate.Text = Format(.Rows(0)("Date"), "dd-MMM-yyyy")
                            End If

                            If Not IsDBNull(.Rows(0)("ItemID")) And Not IsDBNull(.Rows(0)("ItemCode")) Then
                                usrctrlPartNumber.UsrCtrlValue = .Rows(0)("ItemID")
                                usrctrlPartNumber.UsrCtrlText = .Rows(0)("ItemCode")
                                usrctrlPartNumber.UsrCtrlEnabled = False
                                usrctrlPartNumber.UsrCtrl_AcceptChanges()
                                txtItem.Text = .Rows(0)("ItemName")
                            End If

                            If (ds.Tables("ProductDesign2").Rows.Count > 0) Then
                                hidExistAppDesignNo.Value = ds.Tables("ProductDesign2").Rows(0)("DesignNo")
                                hidIsExistAppDesign.Value = "1"
                            End If

                            If Not IsDBNull(.Rows(0)("UOMID")) Then
                                hidBaseItemUOMID.Value = .Rows(0)("UOMID")
                            End If

                            If Not IsDBNull(.Rows(0)("UOMName")) Then
                                hidBaseItemUOMName.Value = .Rows(0)("UOMName")
                                'txtUOM.Text = .Rows(0)("UOMName")
                            End If

                            If Not IsDBNull(.Rows(0)("UOMScale")) Then
                                hidBaseItemUOMScale.Value = .Rows(0)("UOMScale")
                            End If

                            If Not IsDBNull(.Rows(0)("BaseItemSPGravity")) Then
                                hidBaseItemSPGravity.Value = .Rows(0)("BaseItemSPGravity")
                            End If

                            If Not IsDBNull(.Rows(0)("DesignQuantity")) Then
                                txtTargetQty.Text = .Rows(0)("DesignQuantity")
                            End If

                            If Not IsDBNull(.Rows(0)("Trans_DesignQuantity")) Then
                                hidBaseTransQty.Value = .Rows(0)("Trans_DesignQuantity")
                            End If

                            'If Not IsDBNull(.Rows(0)("SPGravity")) Then
                            '    txtSPGravity.Text = .Rows(0)("SPGravity")
                            'End If

                            If Not IsDBNull(.Rows(0)("DirectExpenses")) Then
                                txtDirectExpenses.Text = .Rows(0)("DirectExpenses")

                            End If

                            If Not IsDBNull(.Rows(0)("Trans_UOMID")) Then
                                cboUOM.Items.Clear()
                                Dim lstItem As New ListItem(.Rows(0)("Trans_UOMName"), .Rows(0)("Trans_UOMID"))
                                cboUOM.Items.Add(lstItem)
                                cboUOM.Enabled = False
                            End If

                            If Not IsDBNull(.Rows(0)("ProcessLossPercent")) Then
                                txtProcessLossPercent.Text = .Rows(0)("ProcessLossPercent")

                            End If

                            If Not IsDBNull(.Rows(0)("IsActive")) Then
                                chkIsActive.Checked = .Rows(0)("IsActive")
                            End If

                            If Not IsDBNull(.Rows(0)("QualityStdRef")) Then
                                txtQualityStdRef.Text = .Rows(0)("QualityStdRef")
                            End If

                            txtApprovaldate.Text = ""

                            Dim bolApproved As Boolean = .Rows(0)("Approved")
                            If bolApproved = True Then
                                chkIsApproved.Checked = True
                                If hidApproval.Value <> "0" Then divAppDate.Style.Add("display", "table-cell")
                            Else
                                chkIsApproved.Checked = False
                                divAppDate.Style.Add("display", "none")
                            End If

                            If Not IsDBNull(.Rows(0)("ApprovedDate")) Then
                                txtApprovaldate.Text = Format(.Rows(0)("ApprovedDate"), "dd-MMM-yyyy")
                                uplApprovaldate.Update()
                            End If

                            If CType(.Rows(0)("Approved"), Boolean) = True Or .Rows(0)("AllowDeletion") > 0 Then
                                Dim btnDelete As HtmlInputButton = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
                                btnDelete.Disabled = True
                            End If
                            'umai 12-dec-2014 Precosting form design I button clicking hide all amdvc controls
                            If Request.QueryString("PreCostFlag") = 1 Then
                                Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                                Dim btnDelete As HtmlInputButton = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
                                Dim btnClear As HtmlInputButton = CType(Me.AMDVC.FindControl("btnClear"), HtmlInputButton)
                                Dim btnList As HtmlInputButton = CType(Me.AMDVC.FindControl("btnSearch"), HtmlInputButton)
                                btnUpdate.Disabled = True
                                btnDelete.Disabled = True
                                btnClear.Disabled = True
                                btnList.Disabled = True
                            Else
                                Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                                Dim btnDelete As HtmlInputButton = CType(Me.AMDVC.FindControl("btnDel"), HtmlInputButton)
                                Dim btnClear As HtmlInputButton = CType(Me.AMDVC.FindControl("btnClear"), HtmlInputButton)
                                Dim btnList As HtmlInputButton = CType(Me.AMDVC.FindControl("btnSearch"), HtmlInputButton)
                                btnUpdate.Disabled = False
                                btnDelete.Disabled = False
                                btnClear.Disabled = False
                                btnList.Disabled = False
                            End If

                            'If CType(.Rows(0)("Approved"), Boolean) = True Then
                            '    txtItem.Enabled = False
                            '    txtDesignNo.Enabled = False
                            '    txtProcessLossPercent.Enabled = False
                            '    txtSPGravity.Enabled = False
                            '    txtItem.Enabled = False
                            '    txtSPGravity.Enabled = False
                            '    txtTargetQty.Enabled = False
                            '    chkIsActive.Enabled = False

                            '    Dim btnUpdate As HtmlInputButton = CType(Me.AMDVC.FindControl("btnMod"), HtmlInputButton)
                            '    btnUpdate.Disabled = True
                            'End If

                        End With
                    End If
                Else
                    pnlIsActive.Style.Add("display", "none")
                End If
            Else
                pnlIsActive.Style.Add("display", "none")
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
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
            Else
                divdt.Style.Add("Display", "none")
            End If
            If (arRights(5).ToLower = "y") Then
                hidqtyoverridable.Value = "1"
            Else
                hidqtyoverridable.Value = "0"
            End If
            If (arRights(6).ToLower = "y") Then
                hidreateoverride.Value = "1"
            Else
                hidreateoverride.Value = "0"
            End If

            If (arRights(8).ToLower = "y") Then
                hidApproval.Value = "1"
                chkIsApproved.Enabled = True
                If chkIsApproved.Checked = True Then
                    divAppDate.Style.Add("display", "table-cell")
                Else
                    divAppDate.Style.Add("display", "none")
                End If
            Else
                hidApproval.Value = "0"
                chkIsApproved.Enabled = False
                divAppDate.Style.Add("display", "none")
            End If

            uplApproved.Update()

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        Try
            dbac.ModuleId = ModuleRights.ModuleEnumtype.PRODUCTDESIGN
            Dim strpath As String = Request.CurrentExecutionFilePath.ToString
            dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
    End Sub

    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles hidSessclr.ValueChanged
        Try
            Session("ProductDesignflag") = Nothing
            HttpContext.Current.Session("SessPDesignID" + "_" + hidGID.Value) = Nothing
            HttpContext.Current.Session("SessProdDesStageID" + "_" + hidGID.Value) = Nothing
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            
            hidmode.Value = "0"
            hidid.Value = "0"
            'Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            sbGridClear()

            cboUOM.Items.Clear()
            cboUOM.Items.Add(New ListItem("Select", -1))
            cboUOM.Enabled = True
            pnlUOMs.Update()

            usrctrlPartNumber.UsrCtrlEnabled = True
            usrctrlPartNumber.UsrCtrl_AcceptChanges()
            pnlPartNumber.Update()

            chkIsActive.Checked = True
            pnlIsActive.Style.Add("display", "none")
            upIsActive.Update()

            UpdatePanelCtrl.Update()
            hidmode.Value = "0"
            pnlhid.Update()

            ScriptManager1.SetFocus(txtDesignNo)

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Private Sub sbGridClear()
        Try
            If Not (Session("SessAMF" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessAMF" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessAMF" + "_" + hidGID.Value) = dt
            End If

            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()

            If Not (Session("SessProdDesStage" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessProdDesStage" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessProdDesStage" + "_" + hidGID.Value) = dt
            End If

            Me.FIFTHLEVEL.gridFill()
            Me.FIFTHLEVEL.sb_ctrlEnable()

        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Public Sub sbBaseItemClear(ByVal sender As Object, ByVal e As EventArgs) Handles hidBaseItemClear.ValueChanged
        sbGridClear()
    End Sub

    Protected Sub hidFillUOMs_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidFillUOMs.ValueChanged
        Dim strParam As String = ""
        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim dsUOMs As DataSet
        Try
            usrctrlPartNumber.UsrCtrlText = hidBaseItemCode.Value
            usrctrlPartNumber.UsrCtrlValue = hidBaseItemID.Value
            usrctrlPartNumber.UsrCtrl_AcceptChanges()

            cboUOM.Items.Clear()

            strParam = dbac.fn_concat("ItemID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, usrctrlPartNumber.UsrCtrlValue, 0)
            ArSQL.Add("SP_02217_BaseItemUOMs")
            ArTblNm.Add("UOMs")
            ArParam.Add(strParam)

            dsUOMs = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

            If Not dsUOMs Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboUOM, "UOMName", "UOMID", dsUOMs.Tables("UOMs"))
                cboUOM.SelectedValue = hidBaseItemUOMID.Value
                cboUOM.Enabled = False
                pnlUOMs.Update()
            End If
        Catch ex As Exception
            Dim lblerrmsg As Label = CType(THIRDLEVEL.FindControl("lblerrmsg"), Label)
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
End Class
