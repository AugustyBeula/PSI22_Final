Imports System
Imports System.Data
Imports System.Web.UI

Partial Class WelcomMenu
    Inherits System.Web.UI.Page

    ' ------------------------------------------------------------------
    ' Chatbot display name.
    ' Driven by aOptions key 232 ("ChatbotName"): whatever Value is stored
    ' there becomes the assistant's name everywhere in the UI (header title,
    ' launcher tooltip, greeting). Falls back to "Astra" if the option is
    ' missing / blank / unreadable. Read once per request and cached.
    ' ------------------------------------------------------------------
    Private _botName As String = Nothing

    Protected ReadOnly Property BotName() As String
        Get
            If _botName Is Nothing Then
                _botName = "Astra"   ' fallback
                Try
                    Dim dbac As New DBAccess.DBAccess
                    Dim prm As String = dbac.fn_concat("Key", DBAccess.DBAccess.EnumDbtype.DbTypeInteger, 232, 0)
                    Dim ds As DataSet = dbac.fn_sp_DataSetTblNm("SP_01304_S_AOptions", prm, "DT")
                    If ds IsNot Nothing AndAlso ds.Tables("DT") IsNot Nothing AndAlso ds.Tables("DT").Rows.Count > 0 Then
                        Dim v As Object = ds.Tables("DT").Rows(0)("Value")
                        If v IsNot Nothing AndAlso Not IsDBNull(v) AndAlso v.ToString().Trim().Length > 0 Then
                            _botName = v.ToString().Trim()
                        End If
                    End If
                Catch
                    ' keep the fallback name
                End Try
            End If
            Return _botName
        End Get
    End Property

    ' HTML-encoded name, for markup text / attributes.
    Protected ReadOnly Property BotNameHtml() As String
        Get
            Return Server.HtmlEncode(BotName)
        End Get
    End Property

    ' JavaScript-string-safe name, for embedding inside a JS string literal.
    Protected ReadOnly Property BotNameJs() As String
        Get
            Return BotName.Replace("\", "\\").Replace("""", "\""").Replace("'", "\'").Replace(vbCr, "").Replace(vbLf, "")
        End Get
    End Property

    ''' <summary>
    ''' Page_Load: runs on every request.
    ''' Binds the logged-in user's display name to the header badge.
    ''' </summary>
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindUserInfo()
        End If
    End Sub

    ''' <summary>
    ''' Reads the current user's name from Session and writes it to the
    ''' Literal control in the header badge.
    ''' Replace "UserName" with whatever key your app stores in Session.
    ''' </summary>
    Private Sub BindUserInfo()
        Dim userName As String = String.Empty

        ' --- Primary: executive display name set at login ---
        If Session("empname") IsNot Nothing Then
            userName = Session("empname").ToString()
        End If

        ' --- Fallback: login username ---
        If String.IsNullOrEmpty(userName) AndAlso Session("loginname") IsNot Nothing Then
            userName = Session("loginname").ToString()
        End If

        ' --- Last resort: Windows identity ---
        If String.IsNullOrEmpty(userName) AndAlso User.Identity.IsAuthenticated Then
            userName = User.Identity.Name
            Dim backslash As Integer = userName.LastIndexOf("\"c)
            If backslash >= 0 Then
                userName = userName.Substring(backslash + 1)
            End If
        End If

        ' --- Default if nothing is found ---
        If String.IsNullOrEmpty(userName) Then
            userName = "Guest"
        End If

        litUserName.Text = Server.HtmlEncode(userName)

        ' --- Company Name ---
        Dim companyName As String = "OneSource - Perfect Systems Integrator"
        If Session("companynm") IsNot Nothing AndAlso Not String.IsNullOrEmpty(Session("companynm").ToString()) Then
            companyName = Session("companynm").ToString()
        End If
        litCompanyName.Text = Server.HtmlEncode(companyName)

        ' --- Login Date & Time ---
        Dim loginDT As String = String.Empty
        If Session("logindatetime") IsNot Nothing Then
            loginDT = Session("logindatetime").ToString()
        End If
        litLoginDT.Text = Server.HtmlEncode(loginDT)

        ' --- Logged-in Branch ---
        If Session("branchnm") IsNot Nothing Then
            litBranch.Text = Server.HtmlEncode(Session("branchnm").ToString())
        End If

        ' --- Working Financial Year (e.g. 2026-2027) ---
        If Session("FinYear") IsNot Nothing Then
            litFinYear.Text = Server.HtmlEncode(Session("FinYear").ToString() & "-" & (CInt(Session("FinYear")) + 1).ToString())
        End If
    End Sub

End Class
