Imports System.Xml
Imports System.Data
Partial Class Usr_Ctrl_IdeaSubGrid
    Inherits System.Web.UI.UserControl
    Dim intGenSubGridInterface As ITIdeaSubGridEvents
    Dim intsubGridModuleid As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        sb_LoadSubGridSession()
    End Sub

    Enum SubGridIndex
        CostCentre = 1
    End Enum
    Public Sub sb_LoadSubGridSession()
        Try
            Dim intSerialIndex As Int16
            intSerialIndex = Session("SubGridIndex")

            Select Case intSerialIndex
                Case SubGridIndex.CostCentre
                    Dim sb_ITCostCentre As New Grid_VoucherCostCentre
                    intGenSubGridInterface = CType(sb_ITCostCentre, ITIdeaSubGridEvents)

            End Select

            sb_LoadGridCol()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_LoadGridCol()
        Try
            intGenSubGridInterface.sb_GetParentObj(Me.Parent)
            intGenSubGridInterface.sb_LoadGridCol()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub grdSubGrid_RowCommand()
        Try
            intGenSubGridInterface.sb_GetParentObj(Me.Parent)
            intGenSubGridInterface.grdSubGrid_RowCommand()
        Catch ex As Exception

        End Try
        
    End Sub

    Public Sub grdSubGrid_RowDeleting(ByVal intind As Integer)
        Try
            intGenSubGridInterface.sb_GetParentObj(Me.Parent)
            intGenSubGridInterface.grdSubGrid_RowDeleting(intind)
        Catch ex As Exception

        End Try

    End Sub

    Public Sub sb_LoadGrid()
        Try
            intGenSubGridInterface.sb_GetParentObj(Me.Parent)
            intGenSubGridInterface.sb_LoadGrid()
        Catch ex As Exception

        End Try
        
    End Sub

    Public Sub sb_GridSessionAdd()
        Try
            intGenSubGridInterface.sb_GetParentObj(Me.Parent)
            intGenSubGridInterface.sb_GridSessionAdd()
        Catch ex As Exception

        End Try
    End Sub
End Class
