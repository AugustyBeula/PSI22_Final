Imports System.Data
Imports System.Xml
Imports System.IO
Partial Class Admin_AM_CustomerMerging
    Inherits System.Web.UI.Page
    Private dbac As New DBAccess.DBAccess
    Private ds As DataSet
    Public arData As ArrayList
    Public arSQL As ArrayList
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If

            If (Session("isSupervisor") = False) Then
                Response.Redirect("../General/GN_Rights.aspx")
            End If
            Session("PurchaseIndex") = "11"
            Session("SalesIndex") = "12"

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

            specificRootName = "GD_SourceCustomerMerge"
            speRootIdOther = "GD_DestinationCustomer"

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
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Public Sub btnSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            Dim dtErrMsg As DataTable = Nothing

            hidmode.Value = "0"

            Session("SessDesCustMergingID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessDesCustMerging" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessDesCustMerging" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessDesCustMerging" + "_" + hidGID.Value) = dt
            End If
            Me.FOURTHLEVEL.gridFill()
            Me.FOURTHLEVEL.sb_ctrlEnable()

            Session("SessSrcCustMergingID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SessSrcCustMerging" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SessSrcCustMerging" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SessSrcCustMerging" + "_" + hidGID.Value) = dt

            End If

            Session("dtError" + "_" + hidGID.Value) = Nothing
            If Not (Session("dtError" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("dtError" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("dtError" + "_" + hidGID.Value) = dt
            End If
            gvwErrMsg.DataSource = Session("dtError" + "_" + hidGID.Value)
            gvwErrMsg.DataBind()

            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()

           
            btnMerge.Enabled = True
            lblErrMsg.Text = ""
            pnlErrMsg.Update()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Try
            btnSessionClear(sender, e)
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Try
            Response.Redirect("../General/Welcome.aspx")
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub
    Public Sub Validate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessValidate.ValueChanged
        Dim dsCustMerge As New DataSet
        Dim bolValidation As Boolean = False
        Dim strErrMsg As String = ""
        Dim intForm17Validation As Integer
        Dim intCount As Integer = 1
        Try
            intForm17Validation = GetCustomerIDs()
            If intForm17Validation = 0 Then
                lblErrMsg.Text = "Merging can not be done!.. Check Form17 for Source and Destionation customers"
                Exit Sub
            End If
            Dim intIndex As Integer
            strErrMsg = dbac.fn_sp_Execute(arSQL, arData, 6000)

            If Val(strErrMsg) >= 1 Then
                lblErrMsg.Text = "Customer Merging done successfully"
                btnMerge.Enabled = False
            Else
                If strErrMsg = "-1" Then
                    lblErrMsg.Text = "Merging can not be done!.. Please Contact Ideatec Softwares (India) Pvt. Ltd."
                    Exit Sub
                End If

                Dim dtError As New DataTable()
                Dim drTransactionID As New DataColumn("TransactionID")
                Dim drField As New DataColumn("Field")
                Dim drNo As New DataColumn("No")
                Dim drDATE As New DataColumn("DATE")
                Dim drBranchID As New DataColumn("BranchID")
                Dim drVoucherType As New DataColumn("VoucherType")
                Dim drDescription As New DataColumn("Description")
                Dim drYEAR As New DataColumn("YEAR")

                dtError.Columns.Add(drTransactionID)
                dtError.Columns.Add(drField)
                dtError.Columns.Add(drNo)
                dtError.Columns.Add(drDATE)
                dtError.Columns.Add(drBranchID)
                dtError.Columns.Add(drVoucherType)
                dtError.Columns.Add(drDescription)
                dtError.Columns.Add(drYEAR)

                Dim LedgerValidation() As String = strErrMsg.Split("~")
                Dim dr As DataRow
                For intIndex = 0 To LedgerValidation.Length - 1
                    Dim strSplitDatas As String = LedgerValidation(intIndex)
                    Dim LedgerValidation1 = strSplitDatas.Split("$")

                    dr = dtError.NewRow
                    dr("TransactionID") = LedgerValidation1(0)
                    dr("Field") = LedgerValidation1(1)
                    dr("No") = LedgerValidation1(2)
                    dr("DATE") = LedgerValidation1(3)
                    dr("BranchID") = LedgerValidation1(4)
                    dr("VoucherType") = LedgerValidation1(5)
                    dr("Description") = LedgerValidation1(6)
                    dr("YEAR") = LedgerValidation1(7)
                    dtError.Rows.Add(dr)
                Next
                dtError.AcceptChanges()
                lblErrMsg.Text = "Merging failed"
                If Not dtError Is Nothing Then
                    If dtError.Rows.Count > 0 Then
                        Session("dtError" + "_" + hidGID.Value) = dtError
                        gvwErrMsg.DataSource = dtError
                        gvwErrMsg.DataBind()
                    End If
                End If
                
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        Finally
            pnlCustomerMerging.Update()
        End Try
    End Sub
    Private Function GetCustomerIDs() As Integer
        Dim strSrcCustID As String = ""
        Dim intDesCustID As Integer = 0
        Dim strParam As String = ""
        Dim intSrcForm17 As Integer
        Dim intDesForm17 As Integer

        Dim dtSource As DataTable = CType(HttpContext.Current.Session("SessSrcCustMerging" + "_" + hidGID.Value), DataTable)
        Dim dtDestation As DataTable = CType(HttpContext.Current.Session("SessDesCustMerging" + "_" + hidGID.Value), DataTable)

        If Not dtSource Is Nothing Then
            If dtSource.Rows.Count > 0 Then
                For intIndex As Integer = 0 To dtSource.Rows.Count - 1
                    strSrcCustID &= dtSource.Rows(intIndex)("srcCustomerID") & ","
                    intSrcForm17 &= dtSource.Rows(intIndex)("srcForm17") & ","
                Next
            End If
        End If

        If strSrcCustID <> "" Then
            strSrcCustID = Left(strSrcCustID, Len(strSrcCustID) - 1)
        End If

        If Not dtDestation Is Nothing Then
            If dtDestation.Rows.Count > 0 Then
                intDesCustID = dtDestation.Rows(0)("desCustomerID")
                intDesForm17 = dtDestation.Rows(0)("desForm17")
            End If
        End If

        Dim drRow() As DataRow
        drRow = dtSource.Select("srcForm17 <>" & intDesForm17)

        If drRow.Length >= 1 Then
            Return 0
        End If

        arData = New ArrayList
        arSQL = New ArrayList

        strParam = dbac.fn_concat("SrcCustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, strSrcCustID, 1)
        strParam &= dbac.fn_concat("DesCustomerID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, intDesCustID, 0)

        arData.Add(strParam)
        arSQL.Add("SP_10601_U_CustomerMerging")

        Return 1
    End Function
End Class
