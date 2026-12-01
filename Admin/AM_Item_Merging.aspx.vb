Imports System.Data
Imports DBAccess.DBAccess
Imports System.Xml
Imports System.IO
Partial Class Admin_AM_Item_Merging
    Inherits System.Web.UI.Page
    Private dbac As New DBAccess.DBAccess
    Private ds As New DataSet
    Private ostrParam As String
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If

        If (Session("isSupervisor") = False) Then
            Response.Redirect("../General/GN_Rights.aspx")
        End If

        Dim strParam As String = ""
        Session("PurchaseIndex") = "9"
        Session("SalesIndex") = "10"


        Dim ReportFileNameMainMaster As String
        Dim xmlDoc As New XmlDocument()
        Dim specificRootId As String
        Dim speRootIdOther As String
        Dim specificRootName As String
        Dim specificLbr As String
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
        specificRootName = "GD_SORITEMMerg"
        speRootIdOther = "GD_DESITEMMerg"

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


        If Not Page.IsPostBack Then
            ds = dbac.fn_sp_DataSet("SP_01298_S_PropertyGroup", strParam)

            If Not ds Is Nothing Then
                dbac.sb_SelectInAssign_SI(cboPropertyGroup, "PropertyGroup", "PropertyGroup", ds.Tables(0))
            End If
        End If
    End Sub

    Private Sub GetItemIDs()
        Dim strSourceItemID As String
        Dim intDestationItemID As Integer

        Dim strparam As String = ""
        Dim intIndex As Integer
        Dim dtSource As New DataTable
        dtSource = CType(HttpContext.Current.Session("SesssSourceItemMerging" + "_" + hidGID.Value), DataTable)
        Dim dtDestation As New DataTable
        dtDestation = CType(HttpContext.Current.Session("SesssDestinationItemMerging" + "_" + hidGID.Value), DataTable)

        strSourceItemID = ""
        intDestationItemID = 0

        If Not dtSource Is Nothing Then
            If dtSource.Rows.Count > 0 Then
                For intIndex = 0 To dtSource.Rows.Count - 1
                    strSourceItemID &= dtSource.Rows(intIndex)("ItemID") & ","
                Next
            End If
        End If

        If strSourceItemID > "" Then
            strSourceItemID = Left(strSourceItemID, Len(strSourceItemID) - 1)
        End If

        If Not dtDestation Is Nothing Then
            If dtDestation.Rows.Count > 0 Then
                intDestationItemID = dtDestation.Rows(0)("ItemID")
            End If
        End If

        ostrParam = ""
        'strSourceItemID = "2,3"
        'intDestationItemID = 1
        ostrParam &= dbac.fn_concat("SourceItems", CType(EnumDbtype.DbTypeVarChar, String), strSourceItemID, 1)
        ostrParam &= dbac.fn_concat("DestItem", CType(EnumDbtype.DbTypeInteger, Integer), intDestationItemID, 0)
    End Sub

    Public Sub Validate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessValidate.ValueChanged
        Dim dsIM As New DataSet
        Dim bolValidation As Boolean = False
        Dim intRow As Long
        Dim strErrMsg As String = ""
        Dim intCount As Integer = 1

        Try
            'lblErrMsg.Text = "Validation in process... please wait."
            'pnlErrMsg.Update()
            'pnlElements.Enabled = False

            'pnlItemMerging.Update()
            'Me.Form.Disabled = True
            'pnlItemMerging.Update()

            ClearErrMsgTable()

            GetItemIDs()
            dbac.fn_ReportDataSet("SP_01301_S_ItemMergingValidation", ostrParam, dsIM, "dtIM")

            gvwErrMsg.DataSource = dsIM.Tables("dtIM")
            gvwErrMsg.DataBind()

            If dsIM.Tables.Count = 0 Then
                lblErrMsg.Text = "Merging can not be done!.. Please Contact Ideatec Softwares (India) Pvt. Ltd."
                Exit Sub
            End If

            Session("ErrMsg") = dsIM.Tables("dtIM")

            If dsIM.Tables("dtIM").Rows.Count = 0 Then
                bolValidation = True
            Else
                lblErrMsg.Text = "Validation failed due to following reason."
            End If

            bolValidation = True
            If bolValidation Then
                lblErrMsg.Text = "Validation successfull. Merging in process...please wait."
                pnlErrMsg.Update()
                dsIM.Clear()
                dbac.fn_ReportDataSet("SP_01302_UD_ItemMerging", ostrParam, dsIM, "dtIM")

                If dsIM.Tables.Count = 0 Then
                    lblErrMsg.Text = "Merging can not be done!.. Please Contact Ideatec Softwares (India) Pvt. Ltd."
                    Exit Sub
                End If

                strErrMsg = ""
                For intRow = 0 To dsIM.Tables(0).Rows.Count - 1
                    If strErrMsg > "" Then
                        strErrMsg &= "<BR>"
                    End If
                    strErrMsg &= dsIM.Tables("dtIM").Rows(intRow)("TblName")
                Next

                If strErrMsg = "" Then
                    lblErrMsg.Text = "Merging successfull."
                Else
                    lblErrMsg.Text = "Merging failed due to following reason.<BR>" & strErrMsg
                End If
            End If
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        Finally
            pnlItemMerging.Update()
        End Try
    End Sub


    'Protected Sub btnMerge_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    Try
    '        Dim dsIM As New DataSet
    '        Dim intRow As Long
    '        Dim strErrMsg As String = ""

    '        lblErrMsg.Text = ""

    '        GetItemIDs()
    '        dbac.fn_ReportDataSet("SP_01302_UD_ItemMerging", ostrParam, dsIM, "dtIM")
    '        If Not dsIM Is Nothing Then
    '            If dsIM.Tables.Count > 0 Then
    '                For intRow = 0 To dsIM.Tables(0).Rows.Count - 1
    '                    If strErrMsg > "" Then
    '                        strErrMsg &= "<BR>"
    '                    End If
    '                    strErrMsg &= dsIM.Tables("dtIM").Rows(intRow)("TblName")
    '                Next
    '            End If
    '        End If

    '        If strErrMsg > "" Then
    '            lblErrMsg.Text = "There are some tables have not been convered in item merging:<BR>" & strErrMsg
    '        End If

    '    Catch ex As Exception
    '        lblErrMsg.Text = ex.Message
    '    End Try
    'End Sub

    Public Sub btnSessionClear(ByVal sender As Object, ByVal e As EventArgs) Handles hid_SessClear.ValueChanged
        Try
            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
            Dim dtErrMsg As DataTable = Nothing

            hidmode.Value = "0"
            Session("SesssDestinationItemMergingID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SesssDestinationItemMerging" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SesssDestinationItemMerging" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SesssDestinationItemMerging" + "_" + hidGID.Value) = dt
            End If
            Me.FOURTHLEVEL.gridFill()
            Me.FOURTHLEVEL.sb_ctrlEnable()
            Session("SesssSourceItemMergingID" + "_" + hidGID.Value) = Nothing
            If Not (Session("SesssSourceItemMerging" + "_" + hidGID.Value) Is Nothing) Then
                Dim dt As DataTable
                dt = CType(Session("SesssSourceItemMerging" + "_" + hidGID.Value), DataTable)
                dt.Rows.Clear()
                dt.AcceptChanges()
                Session("SesssSourceItemMerging" + "_" + hidGID.Value) = dt
            End If
            Me.THIRDLEVEL.gridFill()
            Me.THIRDLEVEL.sb_ctrlEnable()

            ClearErrMsgTable()

            lblErrMsg.Text = ""
            gvwErrMsg.DataSource = dtErrMsg
            gvwErrMsg.DataBind()
        Catch ex As Exception
            lblErrMsg.Text = ex.Message
        End Try
    End Sub

    Private Sub ClearErrMsgTable()
        Dim dtErrMsg As DataTable
        If Not (Session("ErrMsg") Is Nothing) Then
            dtErrMsg = CType(Session("ErrMsg"), DataTable)
            dtErrMsg.Rows.Clear()
            dtErrMsg.AcceptChanges()
            Session("ErrMsg") = dtErrMsg
            pnlErrMsg.Update()
        End If
    End Sub

    Protected Sub btnExit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExit.Click
        Response.Redirect("../General/Welcome.aspx")
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        If cboPropertyGroup.Items.Count = 2 Then
            cboPropertyGroup.SelectedIndex = 1
        ElseIf cboPropertyGroup.Items.Count >= 1 Then
            cboPropertyGroup.SelectedIndex = 0
        End If
        btnSessionClear(sender, e)
    End Sub

End Class