Imports System.Data
Imports System.Data.SqlClient
Partial Class Reports_RP_JobCardNewPopup
    Inherits System.Web.UI.Page
    Dim JobID As Integer
    Dim dbac As New DBAccess.DBAccess
    Dim DS_Stage As New DataSet

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            If Not Request.QueryString("ID") Is Nothing Then
                JobID = Request.QueryString("ID")
                hidid.Value = Request.QueryString("ID")
            End If

            If Not IsPostBack Then
                Stage_Bind()
            End If

        Catch ex As Exception
            lblErrmsg.Text = ex.Message
        End Try
    End Sub
    Public Sub Stage_Bind()
        Try
            Dim strParm As String = ""
            strParm = dbac.fn_concat("JobID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, JobID, 0)
            DS_Stage = dbac.fn_sp_DataSet("RP_10486_S_JobCard_stage", strParm)
            dbac.sb_SelectInAssign(Me.ddStage, "Name", "StageID", DS_Stage.Tables(0))
            dbac.sb_SelectInList(Me.ddStage, -1)

        Catch ex As Exception
            lblErrmsg.Text = ex.Message
        End Try

    End Sub
    ''Protected Sub HidStage_ValueChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles hidStage.ValueChanged

    ''    Try

    ''        Page.ClientScript.RegisterStartupScript(Me.GetType(), "close", "<script language=javascript >window.opener.fnFindStage('" & ddStage.SelectedItem.Value & "');self.close();</script>")

    ''    Catch ex As EncoderFallbackException
    ''        lblErrmsg.Text = ex.Message
    ''    End Try
    ''End Sub
End Class
