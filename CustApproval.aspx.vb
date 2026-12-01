Imports System
Imports System.Web
Imports System.Data
Imports System.Data.OleDb
Partial Class CustApproval
    Inherits System.Web.UI.Page
    Dim CustomerID As Integer
    Dim ConStr As String = ConfigurationManager.AppSettings("ConnectionInfo").ToString
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not IsPostBack Then
                If Not Request.QueryString("CustID") Is Nothing Then
                    If Request.QueryString("CustID") <> "" Then
                        CustomerID = CInt(Request.QueryString("CustID"))
                    End If
                End If
            End If
  
            If CustomerID > 0 Then
                sb_CheckFacility(CustomerID)
            End If
        Catch ex As Exception

        End Try
    End Sub
    Sub sb_CheckFacility(ByVal CustID As Integer)
        Try
            Dim AppStatus As Integer
            Dim Customer As String = ""
            Dim ds As New DataSet
            Dim con As OleDbConnection = New OleDbConnection(ConStr)
            con.Open()
            Dim cmd As OleDbCommand = New OleDbCommand("USP_S_CustCheckFacility", con)
            cmd.CommandType = CommandType.StoredProcedure
            cmd.Parameters.AddWithValue("@CustID", CustID)
            Dim da As OleDbDataAdapter = New OleDbDataAdapter(cmd)
            da.Fill(ds, "ds_AppStatus")
            If Not ds Is Nothing Then
                If Not ds.Tables("ds_AppStatus") Is Nothing Then
                    If ds.Tables("ds_AppStatus").Rows.Count > 0 Then
                        AppStatus = CInt(ds.Tables("ds_AppStatus").Rows(0)("ApStatus"))
                        Customer = CStr(ds.Tables("ds_AppStatus").Rows(0)("Customer"))
                    End If
                    cmd.ExecuteScalar()

                    If AppStatus = -1 Then
                        LblMsg.Text = "Sorry! " + Customer + " Customer is not available to approve."
                    ElseIf AppStatus > 0 Then
                        LblMsg.Text = "Welcome! " + Customer + " Customer is approved Sucessfully"
                    Else
                        LblMsg.Text = "Welcome! " + Customer + " Customer is already approved."
                    End If

                End If
            End If
            con.Close()
        Catch ex As Exception

        End Try
    End Sub
End Class
