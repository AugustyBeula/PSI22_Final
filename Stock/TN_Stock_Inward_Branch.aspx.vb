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
Imports System.IO

Partial Class Stock_TN_Stock_Inward_Branch
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim strparam As String = ""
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
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmStockIn_Branches")
            pnlLastVoucherNo.Update()

            Me.ClientScript.RegisterStartupScript(Me.GetType, "PODate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")

            'Session("sessionquery") = " mSP.branchid=" & Session("branchid")
            Session("sessionquery") = " tmSISP.branchid=" & Session("branchid") & " and tmSISP.year=" & Session("Finyear")
            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("Stockindex") = "6"

            hidyear.Value = Session("FinYear")
            'txt_SupplierID.Value = Request.QueryString("Supplierid")
            'txtSupplier.Text = Request.QueryString("Suppliername")
            txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))

            'hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            If (Not Request.QueryString("id") Is Nothing) Then
                hidsob.Value = Request.QueryString("id").ToString()
            Else
                hidsob.Value = 0
            End If


            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            'If (Request.QueryString("FA_VFlag") = 1) Then
            '    'hidmode.Value = 1
            '    Session("StockInBflag") = 1
            'End If

            If (Session("StockInBflag") <> Nothing And Request.QueryString("inid") <> 0) Then
                hidsib.Value = Request.QueryString("inid").ToString()
                hidmode.Value = Session("StockInBflag")
            Else
                hidsib.Value = 0
                hidmode.Value = "0"
            End If

            If (Request.QueryString("FA_VFlag") = 1) Then
                hidmode.Value = 1
                Session("StockInBflag") = 1
            End If

            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")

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

            specificRootName = "GD_StockInBranch"
          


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
            If Not Page.IsPostBack Then

                HttpContext.Current.Session("SessSTBID" + "_" + hidGID.Value) = Nothing
                txtReference.Focus()
                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_StockInBranch", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("USP_S_50084_BranchStockPoint")
                ArTblNm.Add("StockPoint")
                ArParam.Add(strparam)


                ArSQL.Add("sp_00872_s_Employee")
                ArTblNm.Add("Employee")
                ArParam.Add(strparam)

                ArSQL.Add("sp_00875_s_Branches")
                ArTblNm.Add("Branches")
                ArParam.Add(strparam)

                strparam = ""
                ''     If (Session("PurchaseOrderflag") <> Nothing And Request.QueryString("id") <> 0) Then
                strparam = dbac.fn_concat("StockOutBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 0)
                ArSQL.Add("SP_00873_StockOutBDetails")
                ArParam.Add(strparam)
                ArTblNm.Add("STO")
                ''End If

                strparam = dbac.fn_concat("StockInBID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("inid"), 0)
                ArSQL.Add("SP_00874_StockInDetails")
                ArParam.Add(strparam)
                ArTblNm.Add("STI")

                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()

                    dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                    dbac.sb_SelectInList(cboStockPoint, -1)

                    dbac.sb_SelectInAssign(cboStockPointFrom, "Name", "StockPointID", ds.Tables("StockPoint"))
                    dbac.sb_SelectInList(cboStockPointFrom, -1)

                    dbac.sb_SelectInAssign(cboIncharge, "Name", "ExecutiveID", ds.Tables("Employee"))
                    dbac.sb_SelectInList(cboIncharge, -1)


                    dbac.sb_SelectInAssign(cboBranchFrom, "Name", "BranchID", ds.Tables("Branches"))
                    dbac.sb_SelectInList(cboBranchFrom, -1)

                    If cboStockPoint.Items.Count > 2 Then
                        If Not IsDBNull(ds.Tables("StockPoint").Rows(0)("BranchID")) Then
                            Dim i As Integer = 0
                            For Each row As DataRow In ds.Tables("StockPoint").Rows
                                Dim SID As Integer = CInt(row("BranchID"))
                                i += 1
                                If SID > 0 Then
                                    cboStockPoint.SelectedIndex = i
                                    Exit For
                                Else
                                    cboStockPoint.SelectedIndex = "0"
                                End If
                            Next
                        End If
                    Else
                        cboStockPoint.SelectedIndex = "1"
                    End If
                    If cboStockPointFrom.Items.Count = 2 Then
                        cboStockPointFrom.SelectedIndex = "1"
                    End If
                    If cboIncharge.Items.Count = 2 Then
                        cboIncharge.SelectedIndex = "1"
                    End If

                    If Request.QueryString("id") <> "0" Then
                        If (ds.Tables("STO").Rows.Count > 0) Then


                            If Not IsDBNull(ds.Tables("STO").Rows(0)("No")) Then
                                txtReferenceNo.Text = ds.Tables("STO").Rows(0)("No")
                                txtReferenceNo.Enabled = False
                            End If


                            If Not IsDBNull(ds.Tables("STO").Rows(0)("StockOutBID")) Then
                                Hidstockoutbid.Value = ds.Tables("STO").Rows(0)("StockOutBID")
                            End If


                            If Not IsDBNull(ds.Tables("STO").Rows(0)("StockPointId")) Then
                                'cboStockPointFrom.SelectedValue = ds.Tables("STO").Rows(0)("StockPointId")
                                dbac.sb_SelectIn_AddList(cboStockPointFrom, ds.Tables("STO").Rows(0)("StockPoint"), ds.Tables("STO").Rows(0)("StockPointId"))
                                cboStockPointFrom.Enabled = False
                            End If

                            'If Not IsDBNull(ds.Tables("STO").Rows(0)("ToBranchId")) Then
                            '    cboBranchFrom.SelectedValue = ds.Tables("STO").Rows(0)("ToBranchId")
                            '    cboBranchFrom.Enabled = False
                            'End If
                            If Not IsDBNull(ds.Tables("STO").Rows(0)("BranchId")) Then
                                '  cboBranchFrom.SelectedValue = ds.Tables("STO").Rows(0)("ToBranchId")
                                dbac.sb_SelectIn_AddList(cboBranchFrom, ds.Tables("STO").Rows(0)("branchname"), ds.Tables("STO").Rows(0)("BranchId"))
                                cboBranchFrom.Enabled = False
                            End If



                            If Not IsDBNull(ds.Tables("STO").Rows(0)("ExecutiveName")) Then
                                txtInchargeFrom.Text = ds.Tables("STO").Rows(0)("ExecutiveName")
                                txtInchargeFrom.Enabled = False
                            End If

                        End If 'row count
                        If Request.QueryString("inid") <> "0" Then

                            If (ds.Tables("STI").Rows.Count > 0) Then
                                Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                                If hidyear.Value = ds.Tables("STI").Rows(0)("Year") Then
                                    If Not IsDBNull(ds.Tables("STI").Rows(0)("No")) Then
                                        txtVNO.Text = ds.Tables("STI").Rows(0)("No")
                                    End If
                                Else
                                    If Not IsDBNull(ds.Tables("STI").Rows(0)("No")) Then
                                        txtVNO.Text = ds.Tables("STI").Rows(0)("No") & "/" & ds.Tables("STI").Rows(0)("Year")
                                    End If
                                End If

                                'If Not IsDBNull(ds.Tables("STI").Rows(0)("No")) Then
                                '    txtVNO.Text = ds.Tables("STI").Rows(0)("No")
                                'End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("ReferenceNo")) Then
                                    txtReferenceNo.Text = ds.Tables("STI").Rows(0)("ReferenceNo")
                                    txtReferenceNo.Enabled = False
                                End If


                                If Not IsDBNull(ds.Tables("STI").Rows(0)("StockOutBID")) Then
                                    Hidstockoutbid.Value = ds.Tables("STI").Rows(0)("StockOutBID")
                                End If


                                If Not IsDBNull(ds.Tables("STI").Rows(0)("Audited")) Then
                                    If ds.Tables("STI").Rows(0)("Audited") = 1 Then
                                        If (Session("isSupervisor") = False) Then
                                            Dim btndel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                                            Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                                            btndel.Disabled = True
                                            btnMod.Disabled = True
                                        End If
                                        lblStatus.Text = "Audited"
                                    Else
                                        lblStatus.Text = ""
                                    End If
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("Date")) Then
                                    txtreqdt.Text = Format(ds.Tables("STI").Rows(0)("Date"), "dd-MMM-yyyy")
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("Incharge_ExecutiveID")) Then
                                    'cboIncharge.SelectedItem.Value = ds.Tables("STI").Rows(0)("Incharge_ExecutiveID")
                                    dbac.sb_SelectIn_AddList(cboIncharge, ds.Tables("STI").Rows(0)("Incharge_Executive"), ds.Tables("STI").Rows(0)("Incharge_ExecutiveID"))
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("StockPointId")) Then
                                    cboStockPoint.SelectedValue = ds.Tables("STI").Rows(0)("StockPointId")
                                    hidStockPoint.Value = ds.Tables("STI").Rows(0)("StockPointId")
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("StockPointIdFrom")) Then
                                    ' cboStockPointFrom.SelectedValue = ds.Tables("STI").Rows(0)("StockPointIdFrom")
                                    dbac.sb_SelectIn_AddList(cboStockPointFrom, ds.Tables("STI").Rows(0)("FromstockpointNm"), ds.Tables("STI").Rows(0)("StockPointIdFrom"))
                                    cboStockPointFrom.Enabled = False
                                End If


                                'If Not IsDBNull(ds.Tables("STI").Rows(0)("FrombranchId")) Then
                                '    cboBranchFrom.SelectedValue = ds.Tables("STI").Rows(0)("FrombranchId")
                                '    cboBranchFrom.Enabled = False
                                'End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("FrombranchId")) Then
                                    ' cboBranchFrom.SelectedValue = ds.Tables("STI").Rows(0)("FrombranchId")
                                    dbac.sb_SelectIn_AddList(cboBranchFrom, ds.Tables("STI").Rows(0)("branchname"), ds.Tables("STI").Rows(0)("FrombranchId"))
                                    cboBranchFrom.Enabled = False
                                End If


                                If Not IsDBNull(ds.Tables("STI").Rows(0)("Reference")) Then
                                    txtReference.Text = ds.Tables("STI").Rows(0)("Reference")
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("ExecutiveName")) Then
                                    txtInchargeFrom.Text = ds.Tables("STI").Rows(0)("ExecutiveName")
                                    txtInchargeFrom.Enabled = False
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("Remarks")) Then
                                    txtRemarks.Text = ds.Tables("STI").Rows(0)("Remarks")
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("BranchID")) Then
                                    If CInt(Session("BranchID")) <> CInt(ds.Tables("STI").Rows(0)("BranchID")) Then
                                        pnlAMDVC.Style.Add("display", "none")
                                    End If
                                End If

                                If Not IsDBNull(ds.Tables("STI").Rows(0)("Year")) Then
                                    If ds.Tables("STI").Rows(0)("Year") <> Session("FinYear") Then
                                        pnlAMDVC.Style.Add("display", "none")
                                    End If
                                End If

                            End If 'data set nothing
                        End If
                    End If ' session checking
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_loadGrid(ByVal sender As Object, ByVal e As EventArgs) Handles hidGridFill.ValueChanged
        Me.THIRDLEVEL.gridFill()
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
                hidqtyoverridable.Value = "y"
            Else
                hidqtyoverridable.Value = "n"
            End If
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.STOCKINBRANCH
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
