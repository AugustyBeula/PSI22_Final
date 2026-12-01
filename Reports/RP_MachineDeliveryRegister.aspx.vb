Imports System.Data
Imports System.Data.SqlClient
Imports DBAccess.DBAccess
Imports DevExpress.Web

Imports DevExpress.XtraPrinting
Imports DevExpress.Utils

Imports DevExpress.Data.Filtering
Imports DevExpress.Web.Export
Partial Class Reports_RP_MachineDeliveryRegister
    Inherits System.Web.UI.Page
    Dim ds As New DataSet
    Dim dbac As New DBAccess.DBAccess

    Dim modRights As New ModuleRights

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If (Session("empid") Is Nothing) Then
                Response.Redirect(ConfigurationManager.AppSettings("Sesserr"))
            End If
            sb_ModuleDet()

            If Not IsPostBack Then
                sb_databind()
            End If
            sb_datadisp()

            If Not Page.IsPostBack Then
                For Each column As GridViewColumn In gvwMachineDeliveryReg.Columns
                    Dim col As GridViewDataColumn = TryCast(column, GridViewDataColumn)
                    If col IsNot Nothing Then
                        For inti As Integer = 0 To gvwMachineDeliveryReg.VisibleRowCount - 1
                            Dim value As Object = gvwMachineDeliveryReg.GetRowValues(inti, col.FieldName)
                            If value IsNot Nothing Then
                                If Not TypeOf value Is DBNull Then
                                    If TypeOf value Is String Then
                                        col.Settings.AutoFilterCondition = AutoFilterCondition.Contains
                                        Exit For
                                    Else
                                        Exit For
                                    End If
                                End If
                            Else
                                Exit For
                            End If
                        Next
                    End If
                Next
            End If

            Dim ArSQL As ArrayList = New ArrayList()
            Dim ArParam As ArrayList = New ArrayList()
            Dim ArTblNm As ArrayList = New ArrayList()
            Dim strparam As String = ""

            modRights.sb_RightsProc(ArSQL, ArTblNm, ArParam, dbac.ModuleId, Session("empid"))
            ds = dbac.fn_sp_DataSetTblNm(ArSQL, ArParam, ArTblNm)
            sb_Rights()
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_databind()
        Try
            Dim strparam As String = ""
            
            strparam = dbac.fn_concat("FYear", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("finyear"), 1)
            strparam &= dbac.fn_concat("BranchID", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, Session("branchid"), 0)

            ds = dbac.fn_sp_DataSetTblNm("RP_02210_S_MachineDeliveryDetails", strparam, "MachineDeliveryReg")
            If Not ds Is Nothing Then
                Session("DS_MachineDeliveryReg") = ds
            End If

        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_datadisp()
        Try
            If Not Session("DS_MachineDeliveryReg") Is Nothing Then
                ds = CType(Session("DS_MachineDeliveryReg"), DataSet)
                If Not ds Is Nothing Then
                    If ds.Tables.Count > 0 Then
                        gvwMachineDeliveryReg.DataSource = ds.Tables("MachineDeliveryReg")
                        gvwMachineDeliveryReg.DataBind()
                    End If
                End If
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub gvwMachineDeliveryReg_CustomColumnDisplayText(ByVal sender As Object, ByVal e As DevExpress.Web.ASPxGridViewColumnDisplayTextEventArgs) Handles gvwMachineDeliveryReg.CustomColumnDisplayText
        Try
            If e.Column.Caption = "S.NO" Then
                e.DisplayText = e.VisibleRowIndex.ToString() + 1
            End If
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub
    Private Sub sb_ModuleDet()
        dbac.ModuleId = ModuleRights.ModuleEnumtype.MachineDeliveryRegister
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
        Catch ex As Exception
            lblerrmsg.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExport.Click
        Dim Ps As New PrintingSystemBase
        Dim Link As New GridViewLink(gweMachineDelivery)
        Ps = Link.CreatePS()
        Ps.PageSettings.Landscape = True
        Dim stream As New System.IO.MemoryStream()
        Ps.ExportToPdf(stream)
        WriteToResponse("MachineDeliveryRegister", True, "pdf", stream)
        stream.Close()
    End Sub
    Protected Sub WriteToResponse(ByVal fileName As String, ByVal saveAsFile As Boolean, ByVal fileFormat As String, ByVal stream As System.IO.MemoryStream)
        If Page Is Nothing OrElse Page.Response Is Nothing Then
            Return
        End If
        Dim disposition As String
        If saveAsFile Then
            disposition = "attachment"
        Else
            disposition = "inline"
        End If
        Page.Response.Clear()
        Page.Response.Buffer = False
        Page.Response.AppendHeader("Content-Type", String.Format("application/{0}", fileFormat))
        Page.Response.AppendHeader("Content-Transfer-Encoding", "binary")
        Page.Response.AppendHeader("Content-Disposition", String.Format("{0}; filename={1}.{2}", disposition, fileName, fileFormat))
        Page.Response.BinaryWrite(stream.GetBuffer())
        Page.Response.End()
    End Sub
End Class
