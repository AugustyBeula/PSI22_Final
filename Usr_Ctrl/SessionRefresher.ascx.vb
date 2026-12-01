Partial Class Usr_Ctrl_SessionRefresher
    Inherits System.Web.UI.UserControl
    Private dblSessionPingTime As Double = 1
    Private bolDisable As Boolean = False
    Private intHoldSession As Int16 = 1
    Private intPingCount As Int16 = 1
    Private intPCnt As Integer
    Public Enum SessionHoldState
        HoldSessionForEver = 1
        HoldSessionUptoPings = 2
    End Enum
    Public Property SessionPingTime() As Double
        Get
            Return dblSessionPingTime
        End Get
        Set(ByVal value As Double)
            dblSessionPingTime = value
        End Set
    End Property
    Public Property RefreshDisable() As Boolean
        Get
            Return bolDisable
        End Get
        Set(ByVal value As Boolean)
            bolDisable = value
        End Set
    End Property
    Public Property HoldSession() As SessionHoldState
        Get
            Return intHoldSession
        End Get
        Set(ByVal value As SessionHoldState)
            intHoldSession = value
        End Set
    End Property
    Public Property HoldSessionUptoPings() As Int16
        Get
            Return intPingCount
        End Get
        Set(ByVal value As Int16)
            intPingCount = value
        End Set
    End Property

    Protected Sub tmrSessRefresh_Tick(ByVal sender As Object, ByVal e As System.EventArgs) Handles tmrSessRefresh.Tick

        tmrSessRefresh.Interval = dblSessionPingTime * 60000
        If intHoldSession = SessionHoldState.HoldSessionUptoPings Then
            intPCnt += 1
            If intPCnt >= intPingCount Then
                tmrSessRefresh.Enabled = False
                Exit Sub
            End If
        End If

        tmrSessRefresh.Enabled = Not bolDisable

        Dim rnd As New Random
        Session("tesT") = rnd.Next(1000000)

    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        tmrSessRefresh.Enabled = True
        tmrSessRefresh.Interval = dblSessionPingTime * 60000
    End Sub
End Class
