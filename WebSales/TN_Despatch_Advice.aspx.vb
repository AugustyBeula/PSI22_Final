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

Partial Class Sales_TN_Despatch_Advice
    Inherits System.Web.UI.Page
    Dim dbac As DBAccess.DBAccess = New DBAccess.DBAccess()
    Dim ds As DataSet
    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            Dim hidmode As HiddenField = CType(AMDVC.FindControl("ctrlmode"), HiddenField)

            Me.ClientScript.RegisterStartupScript(Me.GetType, "disdate", "<SCRIPT type=text/javascript>Calendar.setup({inputField:'IdeatecTransaction_ContentPlaceHolder1_txtDespatchDate',ifFormat:'dd-M-y',button:'btnDespatchreqdt',singleClick:false});</SCRIPT>")

            hidCurrentDt.Value = dbac.fn_LocalDt(Session("offset"))
            hidempid.Value = Session("empid")
            Session("sessionquery") = " tmS.branchid=" & Session("branchid") & " and year=" & Session("FinYear") & " and DespatchRefNo IS NOT NULL and DespatchDate IS NOT NULL and DespatchThrough IS NOT NULL "

            If (Not Request.QueryString("id") Is Nothing) Then
                hidSaleID.Value = Request.QueryString("id")
            Else
                hidSaleID.Value = 0
            End If


            If (Session("Despatchflag") <> Nothing And hidSaleID.Value <> "0") Then
                hidmode.Value = Session("Despatchflag")
                Session("Despatchflag") = Nothing
            Else
                hidmode.Value = "0"
            End If
            Me.ClientScript.RegisterStartupScript(Me.GetType, "Load", "<script language='javascript'>fnload(1);</script>")


            If Not Page.IsPostBack Then

                Dim strparam As String = ""
                Dim ArSQL As ArrayList = New ArrayList()
                Dim ArParam As ArrayList = New ArrayList()
                Dim ArTblNm As ArrayList = New ArrayList()

                modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))

                If (hidSaleID.Value <> "0") Then
                    strparam = dbac.fn_concat("SaleID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, hidSaleID.Value, 0)
                    ArSQL.Add("SP_10704_S_DespatchAdvice")
                    ArParam.Add(strparam)
                    ArTblNm.Add("Sales")
                End If
                ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
                If Not ds Is Nothing Then
                    sb_Rights()
                End If
                Me.ClientScript.RegisterStartupScript(Me.GetType, "Print", "<script language='javascript'>fnPrintDisable();</script>")

                If (hidSaleID.Value <> "0") Then
                    If Not ds Is Nothing Then
                        If (ds.Tables("Sales").Rows.Count > 0) Then
                            If Not IsDBNull(ds.Tables("Sales").Rows(0)("NO")) Then
                                usrctrlInvoiceNo.UsrCtrlText = ds.Tables("Sales").Rows(0)("NO")
                                usrctrlInvoiceNo.UsrCtrlEnabled = False
                                usrctrlInvoiceNo.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("Sales").Rows(0)("SaleID")) Then
                                usrctrlInvoiceNo.UsrCtrlValue = ds.Tables("Sales").Rows(0)("SaleID")
                                usrctrlInvoiceNo.UsrCtrl_AcceptChanges()
                            End If
                            If Not IsDBNull(ds.Tables("Sales").Rows(0)("Date")) Then
                                txtDate.Text = ds.Tables("Sales").Rows(0)("Date")
                            End If
                            If Not IsDBNull(ds.Tables("Sales").Rows(0)("Name")) Then
                                txtCustomer.Text = ds.Tables("Sales").Rows(0)("Name")
                            End If
                            If Not IsDBNull(ds.Tables("Sales").Rows(0)("DespatchRefNo")) Then
                                txtDespatchRefNo.Text = ds.Tables("Sales").Rows(0)("DespatchRefNo")
                            End If
                            If Not IsDBNull(ds.Tables("Sales").Rows(0)("DespatchDate")) Then
                                txtDespatchDate.Text = ds.Tables("Sales").Rows(0)("DespatchDate")
                            End If
                            If Not IsDBNull(ds.Tables("Sales").Rows(0)("DespatchThrough")) Then
                                txtDespatchThru.Text = ds.Tables("Sales").Rows(0)("DespatchThrough")
                            End If
                        End If
                    End If
                End If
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

            If (HidRights.Value.Trim = "" Or HidRights.Value.ToUpper = ConfigurationManager.AppSettings("ErrorString")) Then
                Response.Redirect(ConfigurationManager.AppSettings("SessRightserr"))
            End If
        Catch ex As Exception
            CType(Me.AMDVC.FindControl("lblctrlerrmsg"), HtmlGenericControl).InnerText = ex.Message
        End Try
    End Sub

    Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.DESPATCHADVICE
        Dim strpath As String = Request.CurrentExecutionFilePath.ToString
        dbac.ModuleURL = strpath.Substring(strpath.LastIndexOf("/") + 1)
    End Sub
End Class
