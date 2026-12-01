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
Partial Class Masters_Item_Property_DDLE
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As DataSet
    Dim RGID As String()
    Dim guidString As String
    Dim RID As String
    Dim GID As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If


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

            specificRootName = "ItemPropertyDDLS"
          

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
                sb_ModuleDet()
                Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)
                hidmode.Value = "1"


                Me.ClientScript.RegisterStartupScript(Me.GetType, "close1", "<script language='javascript'>fnload(16);</script>")
                Dim btnAdd As HtmlInputButton = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
                Dim btnMod As HtmlInputButton = CType(AMDVC.FindControl("btnMod"), HtmlInputButton)
                Dim btnPrint As HtmlInputButton = CType(AMDVC.FindControl("btnPrint"), HtmlInputButton)
                Dim btnDel As HtmlInputButton = CType(AMDVC.FindControl("btnDel"), HtmlInputButton)
                Dim btnSearch As HtmlInputButton = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
                Dim btnClear As HtmlInputButton = CType(AMDVC.FindControl("btnClear"), HtmlInputButton)
                Dim btnReport As HtmlInputButton = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)


                'btnAdd.Visible = False
                'btnMod.Visible = True
                'btnPrint.Visible = False
                'btnDel.Visible = False
                'btnSearch.Visible = False
                'btnClear.Visible = True
                'btnReport.Visible = False


                btnAdd.Style.Add("display", "none")
                btnMod.Style.Add("display", "table-cell")
                btnPrint.Style.Add("display", "none")
                btnDel.Style.Add("display", "none")
                btnSearch.Style.Add("display", "none")
                btnClear.Style.Add("display", "table-cell")
                ' btnReport.Style.Add("display", "none")
                btnMod.Value = "Save"

                btnAdd.Style.Add("visibility", "hidden")
                btnPrint.Style.Add("visibility", "hidden")
                btnDel.Style.Add("visibility", "hidden")
                btnSearch.Style.Add("visibility", "hidden")
                ' btnReport.Style.Add("visibility", "hidden")

                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()


                Dim strparam As String = ""
                ArSQL.Add("SP_10220_S_PropertyGroup")
                ArParam.Add("")
                ArTblNm.Add("pg")
                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
                SetCtrlFocus(cboPropertyGroup)
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

                If Not ds Is Nothing Then
                    sb_Rights()
                    dbac.sb_SelectInAssign_SI(cboPropertyGroup, "PropertyGroup", "PropertyGroup", ds.Tables("pg")) 'Dhanam-05-Mar-2011
                    cboPropertyName.Items.Add(New ListItem("Select", -1))
                End If

                If cboPropertyGroup.Items.Count = 2 Then
                    hidselect_ValueChanged(sender, e)
                End If
            End If



            cboPropertyGroup.Attributes.Add("onchange", "fnGroupSelect()")
            cboPropertyName.Attributes.Add("onchange", "fnPropSelect()")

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

            'If (HidRights.Value.Trim = "") Then
            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.ITEMPropertyDDLS
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub hidreset_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try


            Dim gv As GridView, obj As Object


            Dim dt As System.Data.DataTable
            dt = CType(Session("ipddls" + "_" + hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            Session("ipddls" + "_" + hidGID.Value) = dt

            obj = FIRSTLEVEL.FindControl("SECONDLEVEL")
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            If Not gv Is Nothing Then
                If gv.Rows.Count > 0 Then
                    gv.FooterRow.Visible = False
                    gv.Rows(0).Visible = False
                End If
            End If

            'Dhanam
            If (cboPropertyGroup.Items.Count > "2") Then
                cboPropertyGroup.SelectedValue = "-1"
            Else
                cboPropertyGroup.SelectedIndex = "1"
                pnlPropertyGroup.Update()
            End If
            'Dhanam

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub hidselect_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)


        Dim gv As GridView, obj As Object


        Dim dt As System.Data.DataTable
        If Not Session("ipddls" + "_" + hidGID.Value) Is Nothing Then
            dt = CType(Session("ipddls" + "_" + hidGID.Value), System.Data.DataTable)
            dt.Rows.Clear()
            Session("ipddls" + "_" + hidGID.Value) = dt

            obj = FIRSTLEVEL.FindControl("SECONDLEVEL")
            obj.bolHeaderFlag = False
            obj.GridView_DataBind()
            obj.GridHeader()
            gv = CType(obj.FindControl("GV_IdeaGrid"), GridView)
            If Not gv Is Nothing Then
                If gv.Rows.Count > 0 Then
                    gv.FooterRow.Visible = False
                    gv.Rows(0).Visible = False
                End If
            End If

        End If
        

       



        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim dssel As DataSet

        Dim strparam As String = ""
        If hidpg.Value = "" Then
            If cboPropertyGroup.SelectedValue <> "-1" Then
                hidpg.Value = cboPropertyGroup.SelectedValue
            End If
        End If


        ArSQL.Add("SP_10221_S_Property")
        ArParam.Add(dbac.fn_concat("PropertyGroup", DBAccess.DBAccess.EnumDbtype.DbTypeVarChar, hidpg.Value, 0))
        ArTblNm.Add("p")

        dssel = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        If Not dssel Is Nothing Then

            dbac.sb_SelectInAssign_SI(cboPropertyName, "Name", "PropertyID", dssel.Tables("p"))
            If dssel.Tables("p").Rows.Count = 1 Then
                FillGrid(dssel.Tables("p").Rows(0)("PropertyID"))
                cboPropertyName.SelectedValue = dssel.Tables("p").Rows(0)("PropertyID")
            End If

        End If

        pnlPropertyName.Update()
        SetCtrlFocus(cboPropertyGroup)

        'CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
        'pnlCtrlAMDVC.Update()

    End Sub

    Private Sub FillGrid(ByVal PropertyID As Long)

        Dim ArSQL As ArrayList = New ArrayList()
        Dim ArParam As ArrayList = New ArrayList()
        Dim ArTblNm As ArrayList = New ArrayList()
        Dim dsgf As DataSet

        Dim strparam As String = ""

        ArSQL.Add("SP_10222_S_PropertyValues")
        ArParam.Add(dbac.fn_concat("PropertyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, PropertyID, 0))
        ArTblNm.Add("ipddls")

        dsgf = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)

        Session("ipddls" + "_" + hidGID.Value) = dsgf.Tables("ipddls")
        FIRSTLEVEL.gridFill()
        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ""
        CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).Style.Add("display", "none")
    End Sub

    Protected Sub hidselectprop_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        FillGrid(cboPropertyName.SelectedValue)
    End Sub

    Private Sub SetCtrlFocus(ByVal ctl As Object)
        Dim SCMR As ScriptManager = ScriptManager.GetCurrent(Me.Page)
        SCMR.SetFocus(ctl)
    End Sub
End Class