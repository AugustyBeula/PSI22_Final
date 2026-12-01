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
Partial Class Stock_TN_Stock_Request
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim ds As New DataSet
    Dim modRights As New ModuleRights
    Dim strSearchList As New SearchList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Session("empid") Is Nothing Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            lblLastRequestNo.Text = strSearchList.fnLastVNO("tmStockRequests")
            pnlLastVoucherNo.Update()

            Me.ClientScript.RegisterStartupScript(Me.GetType, "Date", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDate',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            Me.ClientScript.RegisterStartupScript(Me.GetType, "DueDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDueDate',ifFormat:'dd-M-y',button:'btnduedate',singleClick:false});</SCRIPT>")

            Session("Stockindex") = "15"
            Session("sessionquery") = "tmSR.BranchID=" & Session("BranchID") & " and Year=" & Session("FinYear")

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

            specificRootName = "GD_StockRequest"
           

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

            If Page.IsPostBack Then
                Exit Sub
            End If

            If (Not Request.QueryString("id") Is Nothing And Request.QueryString("id") <> 0) Then
                hidsr.Value = Request.QueryString("id")
            Else
                hidsr.Value = 0
            End If
            hidpyear.Value = Session("FinYear")

            hidCurrDt.Value = dbac.fn_LocalDt(Session("timeoffset"))
            txtDate.Text = dbac.fn_LocalDt(Session("timeoffset"))

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If (Not Session("SalesRequestflag") Is Nothing And hidsr.Value <> 0) Then
                hidmode.Value = Session("SalesRequestflag")
                If Page.IsPostBack Then
                    Session("SalesRequestflag") = Nothing
                End If
            Else
                hidmode.Value = 0
            End If


          
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Loadctrl", "<script language='javascript'>fnload(1);</script>")

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""
            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

            If Not Page.IsPostBack Then

                divCancelled.Style.Add("display", "none")
                divShortClose.Style.Add("display", "none")
                pnlPartNumber.Style.Add("display", "none")
                strparam = dbac.fn_concat("Branchid", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("BranchID"), 0)
                ArSQL.Add("SP_10905_S_SR_Branches")
                ArTblNm.Add("Branches")
                ArParam.Add(strparam)

                ArSQL.Add("SP_10906_S_Aoptions")
                ArTblNm.Add("AOptions")
                ArParam.Add("")

                ArSQL.Add("SP_10907_S_Purpose")
                ArTblNm.Add("Purpose")
                ArParam.Add("")
                cboRequestTo.Focus()
                'sb_FocusDDL("usrctrlExecutive")
            End If

            If (Not Session("SalesRequestflag") Is Nothing And hidsr.Value <> 0) Then
                strparam = dbac.fn_concat("StockRequestID", DBAccess.DBAccess.EnumDbtype.DbTypeBigInt, hidsr.Value, 0)
                ArSQL.Add("SP_10910_S_tmStockRequests")
                ArTblNm.Add("StkRequest")
                ArParam.Add(strparam)
            End If

            If (ArSQL.Count > 0) Then
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                Session("DS") = ds
            End If


            If Not ds Is Nothing Then
                sb_Rights()
                If Not Page.IsPostBack Then
                    If (ds.Tables("AOptions").Rows.Count > 0) Then
                        hidAoptions.Value = OptionValue(ds.Tables("AOptions"), 162)
                        If hidAoptions.Value = "ALL" Then
                            If (ds.Tables("Branches").Rows.Count > 0) Then
                                cboRequestTo.Items.Add(New ListItem("Select", -1))
                                cboRequestTo.Items.Add(New ListItem("ALL", 0))
                                For intLoop As Integer = 0 To ds.Tables("Branches").Rows.Count - 1
                                    cboRequestTo.Items.Add(New ListItem(ds.Tables("Branches").Rows(intLoop)("Name"), ds.Tables("Branches").Rows(intLoop)("BranchID")))
                                Next
                                'dbac.sb_SelectInAssign(cboRequestTo, "Name", "BranchID", ds.Tables("Branches"))
                                'dbac.sb_SelectInList(cboRequestTo, -1)
                                'cboRequestTo.Items(1).Text = "ALL"
                                'cboRequestTo.Items(1).Value = 0
                                cboRequestTo.SelectedIndex = 1
                                cboRequestTo.Enabled = False
                                sb_FocusDDL("usrctrlExecutive")
                            End If
                        ElseIf hidAoptions.Value = "BRANCH" Then
                            If (ds.Tables("Branches").Rows.Count > 0) Then
                                dbac.sb_SelectInAssign(cboRequestTo, "Name", "BranchID", ds.Tables("Branches"))
                                dbac.sb_SelectInList(cboRequestTo, -1)
                                
                            End If
                        ElseIf hidAoptions.Value = "OPTIONAL" Then
                            If (ds.Tables("Branches").Rows.Count > 0) Then
                                cboRequestTo.Items.Add(New ListItem("Select", -1))
                                cboRequestTo.Items.Add(New ListItem("ALL", 0))
                                For intLoop As Integer = 0 To ds.Tables("Branches").Rows.Count - 1
                                    cboRequestTo.Items.Add(New ListItem(ds.Tables("Branches").Rows(intLoop)("Name"), ds.Tables("Branches").Rows(intLoop)("BranchID")))
                                Next

                                'dbac.sb_SelectInAssign(cboRequestTo, "Name", "BranchID", ds.Tables("Branches"))
                                'dbac.sb_SelectInList(cboRequestTo, -1)
                                'cboRequestTo.Items(1).Text = "ALL"
                                'cboRequestTo.Items(1).Value = 0
                            End If
                        End If
                    End If
                    If ds.Tables("Purpose").Rows.Count > 0 Then
                        dbac.sb_SelectInAssign(cboPurpose, "Name", "SRPurposeID", ds.Tables("Purpose"))
                        dbac.sb_SelectInList(cboPurpose, -1)
                    End If
                End If
            End If

            If Not ds Is Nothing Then
                If (Not Session("SalesRequestflag") Is Nothing And hidsr.Value <> 0) Then
                    If ds.Tables("StkRequest").Rows.Count > 0 Then
                        Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Year")) Then
                            If hidpyear.Value = ds.Tables("StkRequest").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("No")) Then
                                    txtRNO.Text = ds.Tables("StkRequest").Rows(0)("No")
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("No")) Then
                                    txtRNO.Text = ds.Tables("StkRequest").Rows(0)("No") & "/" & txtRNO.Text = ds.Tables("StkRequest").Rows(0)("Year")
                                End If
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Date")) Then
                            txtDate.Text = Format(ds.Tables("StkRequest").Rows(0)("Date"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Request_ExecutiveID")) Then
                            usrctrlExecutive.UsrCtrlValue = ds.Tables("StkRequest").Rows(0)("Request_ExecutiveID")
                            usrctrlExecutive.UsrCtrl_AcceptChanges()
                        End If
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("RequestBy")) Then
                            usrctrlExecutive.UsrCtrlText = ds.Tables("StkRequest").Rows(0)("RequestBy")
                            usrctrlExecutive.UsrCtrl_AcceptChanges()
                        End If

                        Dim intReqTo As Integer

                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("RequestToBranchID")) Then
                            'cboRequestTo.SelectedItem.Value = ds.Tables("StkRequest").Rows(0)("RequestToBranchID")
                            dbac.sb_SelectIn_AddList(cboRequestTo, ds.Tables("StkRequest").Rows(0)("RequestTo"), ds.Tables("StkRequest").Rows(0)("RequestToBranchID"))
                            intReqTo = CInt(ds.Tables("StkRequest").Rows(0)("RequestToBranchID"))
                        End If


                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("PurposeID")) Then
                            dbac.sb_SelectIn_AddList(cboPurpose, ds.Tables("StkRequest").Rows(0)("Purpose"), ds.Tables("StkRequest").Rows(0)("PurposeID"))
                        End If

                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("DueDate")) Then
                            txtDueDate.Text = Format(ds.Tables("StkRequest").Rows(0)("DueDate"), "dd-MMM-yyyy")
                        End If
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Remarks")) Then
                            txtRemarks.Text = ds.Tables("StkRequest").Rows(0)("Remarks")
                        End If
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Completed")) Then
                            If ds.Tables("StkRequest").Rows(0)("Completed") = 0 Then
                                chkCompleted.Checked = False
                            Else
                                chkCompleted.Checked = True
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Cancelled")) Then
                            If ds.Tables("StkRequest").Rows(0)("Cancelled") = 0 Then
                                chkCancel.Checked = False
                            Else
                                chkCancel.Checked = True
                            End If
                        End If



                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("RaiseStock")) Then
                            Dim intRaiseStock As Integer = CInt(ds.Tables("StkRequest").Rows(0)("RaiseStock"))
                            If intRaiseStock = 1 Then
                                cboRequestTo.Enabled = False
                                usrctrlExecutive.UsrCtrlEnabled = False
                                usrctrlExecutive.UsrCtrl_AcceptChanges()
                            ElseIf intReqTo = 0 Then
                                cboRequestTo.Enabled = False
                            Else
                                cboRequestTo.Enabled = True
                            End If
                        End If



                        If (CInt(ds.Tables("StkRequest").Rows(0)("Completed")) = 0 And CInt(ds.Tables("StkRequest").Rows(0)("Cancelled")) = 0) Then
                            lblStatus.Text = "Open"
                        ElseIf CInt(ds.Tables("StkRequest").Rows(0)("Completed")) = 1 Then
                            lblStatus.Text = "Completed"
                        ElseIf CInt(ds.Tables("StkRequest").Rows(0)("Completed")) = 2 Then
                            lblStatus.Text = "Short Close"
                        ElseIf CInt(ds.Tables("StkRequest").Rows(0)("Cancelled")) = 1 Then
                            lblStatus.Text = "Cancelled"
                        End If

                        Dim intCompleted As Integer = 0
                        Dim intCancelled As Integer = 0
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Completed")) Then
                            intCompleted = CInt(ds.Tables("StkRequest").Rows(0)("Completed"))
                            If CInt(ds.Tables("StkRequest").Rows(0)("Completed")) = 1 Then
                                divShortClose.Style.Add("display", "none")
                                divCancelled.Style.Add("display", "none")
                                hidStatusComplete.Value = 1
                            ElseIf CInt(ds.Tables("StkRequest").Rows(0)("Completed")) = 2 Then
                                divShortClose.Style.Add("display", "table-cell")
                                divCancelled.Style.Add("display", "none")
                                chkShortClose.Checked = True
                                chkCancelled.Checked = False
                            End If
                        End If
                        If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("Cancelled")) Then
                            intCancelled = CInt(ds.Tables("StkRequest").Rows(0)("Cancelled"))
                            If CInt(ds.Tables("StkRequest").Rows(0)("Cancelled")) = 1 Then
                                chkShortClose.Checked = False
                                chkCancelled.Checked = True
                                divShortClose.Style.Add("display", "none")
                                divCancelled.Style.Add("display", "table-cell")
                            End If
                        End If

                        If intCompleted = 0 And intCancelled = 0 Then
                            If Not IsDBNull(ds.Tables("StkRequest").Rows(0)("RaiseStock")) Then
                                Dim RaiseStock As Integer = CInt(ds.Tables("StkRequest").Rows(0)("RaiseStock"))
                                If RaiseStock = 1 Then
                                    divShortClose.Style.Add("display", "table-cell")
                                    divCancelled.Style.Add("display", "none")
                                Else
                                    divShortClose.Style.Add("display", "none")
                                    divCancelled.Style.Add("display", "table-cell")
                                End If
                            End If
                        End If

                        'Dim bolAllowApproval As Boolean = False
                        'If ds.Tables("StkRequest1").Rows.Count > 0 Then
                        '    For intRow As Integer = 0 To ds.Tables("StkRequest1").Rows.Count - 1
                        '        If Not IsDBNull(ds.Tables("StkRequest1").Rows(intRow)("AllowDeletion")) Then
                        '            If Val(ds.Tables("StkRequest1").Rows(intRow)("AllowDeletion")) <> 0 Then
                        '                bolAllowApproval = True
                        '                Exit For
                        '            End If
                        '        End If
                        '    Next
                        'End If
                    End If
                End If
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.StockRequest
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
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

            If (arRights(7).ToLower = "y") Then
                divdt.Style.Add("Display", "table-cell")
            Else
                divdt.Style.Add("Display", "none")
            End If

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Protected Sub SessionClear(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidSessClear.valuechanged
        Try
            'cboRequestTo.Items.Remove("All")
            'cboRequestTo.Items.RemoveAt()
            If Not Session("SessStockRequest" + "_" + hidGID.Value) Is Nothing Then
                Dim dt As DataTable
                dt = CType(HttpContext.Current.Session("SessStockRequest" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                HttpContext.Current.Session("SessStockRequest" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()
            cboRequestTo.Focus()
            'sb_FocusDDL("usrctrlExecutive")
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Private Function OptionValue(ByVal dt As DataTable, ByVal intkey As Integer)
        Dim dr() As DataRow
        Dim str As String = ""
        dr = dt.Select("[Key]=" & intkey)
        If dr.Length > 0 Then
            str = UCase(dr(0)("Value"))
        End If
        Return str
    End Function
    Sub sb_FocusDDL(ByVal strctlnm As String)
        Try
            Dim usrSL As Usr_Ctrl_SearchListVer2 = CType(Me.usrctrlExecutive, Usr_Ctrl_SearchListVer2)
            Dim pn As TextBox = CType(usrSL.FindControl("txtsearch"), TextBox)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(pn)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
