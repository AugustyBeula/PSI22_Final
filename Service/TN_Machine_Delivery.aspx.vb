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
Partial Class Service_TN_Machine_Delivery
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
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
            lblLastVoucherNo.Text = lngsearchlist.fnLastVNO("tmMachineDeliveries")
            pnlLastVoucherNo.Update() 

            Me.ClientScript.RegisterStartupScript(Me.GetType, "SIDate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtreqdt',ifFormat:'dd-M-y',button:'btnreqdt',singleClick:false});</SCRIPT>")
            ' Session("sessionquery") = "branchid=" & Session("branchid")
            Session("sessionquery") = " tmMD.branchid=" & Session("branchid") & " and year=" & Session("Finyear")

            Session("PurchaseIndex") = Nothing
            Session("SalesIndex") = Nothing
            Session("GeneralIndex") = Nothing
            Session("ServiceIndex") = 6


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

            specificRootName = "GD_MachineDelivery"
      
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


            If Page.IsPostBack Then Exit Sub

            cboDelvType.Attributes.Add("onchange", "fndeltype();")

            If Not Request.QueryString("customerid") Is Nothing Then
                hidCustomerid.Value = Request.QueryString("customerid").ToString()
                usrctrlCustomer.UsrCtrlText = Request.QueryString("customername").ToString()
            End If
            hidyear.Value = Session("FinYear")
            hidDate.Value = dbac.fn_LocalDt(Session("timeoffset"))
            txtreqdt.Text = dbac.fn_LocalDt(Session("timeoffset"))

            If (Not Request.QueryString("id") Is Nothing) Then
                hidmdid.Value = Request.QueryString("id").ToString()
            Else
                hidmdid.Value = 0
            End If


            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            If (Session("MachDelflag") <> Nothing And Request.QueryString("id") <> 0) Then
                hidmode.Value = Session("MachDelflag")
            Else
                hidmode.Value = "0"
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")
            '            usrctrlCustomer.UsrCtrlEnabled = False

            If Not Page.IsPostBack Then
                HttpContext.Current.Session("SessMacDelID" + "_" + hidGID.Value) = Nothing
                Dim pn As TextBox = CType(usrctrlCustomer.FindControl("txtsearch"), TextBox)
                ScriptManager1.SetFocus(pn)

                hidGridFormat.Value = dbac.fnFormatGridVer1("GD_MachineDelivery", Server.MapPath(ConfigurationManager.AppSettings("GRIDXMLFILENM").ToString()))
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()
                Dim strparam As String = ""
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                If Request.QueryString("id") <> 0 And Session("MachDelflag") <> Nothing Then
                    strparam = dbac.fn_concat("MachineDeliveryID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Request.QueryString("id"), 1)
                    strparam &= dbac.fn_concat("Year", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("FinYear"), 0)
                    ArSQL.Add("SP_01005_S_MachineDelivery")
                    ArParam.Add(strparam)
                    ArTblNm.Add("MD")
                End If


                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()

                    'dbac.sb_SelectInAssign(cboStockPoint, "Name", "StockPointID", ds.Tables("StockPoint"))
                    'dbac.sb_SelectInList(cboStockPoint, -1)

                    'dbac.sb_SelectInAssign(cboIssuedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    'dbac.sb_SelectInList(cboIssuedBy, -1)

                    'dbac.sb_SelectInAssign(cboReceivedBy, "Name", "ExecutiveID", ds.Tables("Employee"))
                    'dbac.sb_SelectInList(cboReceivedBy, -1)

                    'If cboStockPoint.Items.Count = 2 Then
                    '    cboStockPoint.SelectedIndex = "1"
                    'End If

                    'If cboIssuedBy.Items.Count = 2 Then
                    '    cboIssuedBy.SelectedIndex = "1"
                    'End If
                    'If cboReceivedBy.Items.Count = 2 Then
                    '    cboReceivedBy.SelectedIndex = "1"
                    'End If


                    If Request.QueryString("id") <> 0 Then
                        If (ds.Tables("MD").Rows.Count > 0) Then
                            Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrint();</script>")


                            If hidyear.Value = ds.Tables("MD").Rows(0)("Year") Then
                                If Not IsDBNull(ds.Tables("MD").Rows(0)("No")) Then
                                    txtOupassNo.Text = ds.Tables("MD").Rows(0)("No")
                                    txtOupassNo.Enabled = False
                                End If
                            Else
                                If Not IsDBNull(ds.Tables("MD").Rows(0)("No")) Then
                                    txtOupassNo.Text = ds.Tables("MD").Rows(0)("No") & "/" & ds.Tables("MD").Rows(0)("Year")
                                    txtOupassNo.Enabled = False
                                End If
                            End If


                            'If Not IsDBNull(ds.Tables("MD").Rows(0)("No")) Then
                            '    txtOupassNo.Text = ds.Tables("MD").Rows(0)("No")
                            'End If
                            If Not IsDBNull(ds.Tables("MD").Rows(0)("VehicleNo")) Then
                                txtVehicleNo.Text = ds.Tables("MD").Rows(0)("VehicleNo")
                            End If
                            If Not IsDBNull(ds.Tables("MD").Rows(0)("CustomerName")) Then
                                usrctrlCustomer.UsrCtrlText = ds.Tables("MD").Rows(0)("CustomerName")
                                usrctrlCustomer.UsrCtrlValue = ds.Tables("MD").Rows(0)("CustomerID")
                                usrctrlCustomer.UsrCtrlEnabled = False
                            End If
                            If Not IsDBNull(ds.Tables("MD").Rows(0)("CustomerID")) Then
                                hidCustomerid.Value = ds.Tables("MD").Rows(0)("CustomerID")
                            End If

                            If Not IsDBNull(ds.Tables("MD").Rows(0)("Type")) Then
                                cboDelvType.SelectedValue = ds.Tables("MD").Rows(0)("Type")
                                cboDelvType.Enabled = False
                            End If

                            If Not IsDBNull(ds.Tables("MD").Rows(0)("Reference")) Then
                                txtReference.Text = ds.Tables("MD").Rows(0)("Reference")
                            End If

                            If Not IsDBNull(ds.Tables("MD").Rows(0)("Date")) Then
                                txtreqdt.Text = ds.Tables("MD").Rows(0)("Date")
                            End If

                            If Not IsDBNull(ds.Tables("MD").Rows(0)("Remarks")) Then
                                txtRemarks.Text = ds.Tables("MD").Rows(0)("Remarks")

                            End If
                            btnSearch.Style.Add("display", "none")
                            btnnew.Style.Add("display", "none")
                        End If
                    End If 'row count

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
            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MACHINEDELIVERY
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub



    Public Sub sessionclear(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_Deltype.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessMacDel" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessMacDel" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessMacDel" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            hidmode.Value = "0"
            THIRDLEVEL.sb_ctrlEnable()
            ScriptManager1.SetFocus(usrctrlCustomer.FindControl("txtsearch"))
            hidmdid.Value = "0"
        Catch ex As Exception

        End Try
    End Sub



    Public Sub sessioncleardeltype(ByVal sender As Object, ByVal e As EventArgs) Handles Hid_Deltypechange.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            If Not (Session("SessMacDel" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessMacDel" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessMacDel" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            hidmode.Value = "0"
            THIRDLEVEL.sb_ctrlEnable()
            hidmdid.Value = "0"
        Catch ex As Exception

        End Try
    End Sub
End Class
