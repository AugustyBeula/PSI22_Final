Imports System.Data
Imports System.Xml
Partial Class Maintenance_TN_Change_Finyear
    Inherits System.Web.UI.Page
    Dim dbac As New DBAccess.DBAccess
    Dim modRights As New ModuleRights
    Dim ds As New DataSet
    Dim ArSQL As New ArrayList
    Dim ArTblNm As New ArrayList
    Dim ArParam As New ArrayList
    Dim strParam As String = ""

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If (Session("empid") Is Nothing) Then
            Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
        End If
        sb_ModuleDet()
        modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
        strParam = dbac.fn_concat("CompanyID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("CompanyID"), 0)
        ArSQL.Add("SP_00000_s_FinYear")
        ArParam.Add(strParam)
        ArTblNm.Add("Finyear")
        txtCurrentFin.Text = Session("FinYear") & "-" & CInt(Session("FinYear")) + 1

        ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
        sb_FocusDD("cboFinYear")
        'AMDVC.Attributes.Add("display", "none")
        Dim btnAdd As HtmlInputButton
        btnAdd = CType(AMDVC.FindControl("btnAdd"), HtmlInputButton)
        btnAdd.Style("display") = "none"
        Dim btnList As HtmlInputButton
        btnList = CType(AMDVC.FindControl("btnSearch"), HtmlInputButton)
        btnList.Style("display") = "none"
        Dim btnClear As HtmlInputButton
        btnClear = CType(AMDVC.FindControl("btnClear"), HtmlInputButton)
        btnClear.Style("display") = "none"
        Dim btnReport As HtmlInputButton
        btnReport = CType(AMDVC.FindControl("btnReport"), HtmlInputButton)
        btnReport.Style("display") = "none"
        If (Not Page.IsPostBack) Then
            LoadDropDown()
        End If
        If Not ds Is Nothing Then
            sb_Rights()
        End If
    End Sub
    Sub LoadDropDown()
        Try
            Dim intIndex As Integer = 0
            Dim intIndexL As Integer = 1
            Dim intIndexC As Integer
            Dim LItem As New ListItem
            LItem = New ListItem("Select", -1)
            cboFinYear.Items.Add(LItem)
            If Not ds Is Nothing Then
                If ds.Tables("Finyear").Rows.Count > 0 Then
                    intIndexC = (CInt(ds.Tables("Finyear").Rows(0)("FirstFy")))
                    While intIndexC <= CInt(ds.Tables("Finyear").Rows(0)("LastFy"))
                        LItem = New ListItem(CInt(ds.Tables("Finyear").Rows(0)("FirstFy")) + intIndex & "-" & CInt(ds.Tables("Finyear").Rows(0)("FirstFy")) + intIndexL, CInt(ds.Tables("Finyear").Rows(0)("FirstFy")) + intIndex)
                        cboFinYear.Items.Add(LItem)
                        intIndex = intIndex + 1
                        intIndexL = intIndexL + 1
                        intIndexC = intIndexC + 1
                    End While
                End If
            End If

        Catch ex As Exception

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

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.CURRENTFINYEAR
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub

    Protected Sub btnCurrentFinYear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCurrentFinYear.Click

        If cboFinYear.SelectedValue <> "-1" Then
            Session("FinYear") = cboFinYear.SelectedValue
            sb_SetFinYear()
        End If
        'Session("FinYearStDt") = Session("FinYear")
        'Session("FinYearEndDt") = Session("FinYear") + 1
        'txtCurrentFin.Text = Session("FinYear") & "-" & CInt(Session("FinYear")) + 1
        If cboFinYear.SelectedValue <> "-1" Then
            Response.Redirect("../welcomMenu.aspx")

        End If
    End Sub

    Public Sub sb_SetFinYear()
        Try


            Dim fnYear As New FinYear
            Dim strDt() As String = fnYear.fn_SetFinancialDate().Split("~")
            '  hidStartDt.Value = strDt(0)
            Session("FinYearStDt") = strDt(0)
            '  hidEndDt.Value = strDt(1)
            Session("FinYearEndDt") = strDt(1)
        Catch ex As Exception

        End Try

    End Sub
    Sub sb_FocusDD(ByVal StrctrlNm As String)
        Try
            Dim cbo_Ctrl As DropDownList = CType(Me.cboFinYear, DropDownList)
            Dim scr As ScriptManager = CType(Me.ScriptManager1, ScriptManager)
            scr.SetFocus(cbo_Ctrl)
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub
End Class
