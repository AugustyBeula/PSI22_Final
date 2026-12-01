Imports System.Xml
Imports System.Data
Partial Class Usr_Ctrl_IdeaBillReferenceGrid
    Inherits System.Web.UI.UserControl
    Dim intGenBillRefGridInterface As ITIdeaBillRefGridEvents
    Dim intsubGridModuleid As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        sb_LoadBillRefGridSession()
    End Sub

    Enum SubGridIndex
        BillReference = 1
    End Enum
    Public Sub sb_LoadBillRefGridSession()
        Try
            Dim intSerialIndex As Int16
            intSerialIndex = Session("BillReferenceGridIndex")

            Select Case intSerialIndex
                Case SubGridIndex.BillReference
                    Dim sb_ITBillReference As New Grid_VoucherBillReference
                    intGenBillRefGridInterface = CType(sb_ITBillReference, ITIdeaBillRefGridEvents)

            End Select

            sb_LoadGridCol()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub sb_LoadGridCol()
        Try
            intGenBillRefGridInterface.sb_GetParentObj(Me.Parent)
            intGenBillRefGridInterface.sb_LoadGridCol()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub grdSubGrid_RowCommand()
        Try
            intGenBillRefGridInterface.sb_GetParentObj(Me.Parent)
            intGenBillRefGridInterface.grdBillRefGrid_RowCommand()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub grdSubGrid_RowDeleting(ByVal intind As Integer)
        Try
            intGenBillRefGridInterface.sb_GetParentObj(Me.Parent)
            intGenBillRefGridInterface.grdBillRefGrid_RowDeleting(intind)
        Catch ex As Exception

        End Try

    End Sub

    Public Sub sb_LoadGrid()
        Try
            intGenBillRefGridInterface.sb_GetParentObj(Me.Parent)
            intGenBillRefGridInterface.sb_LoadGrid()
        Catch ex As Exception

        End Try

    End Sub

    Public Sub sb_GridSessionAdd()
        Try
            intGenBillRefGridInterface.sb_GetParentObj(Me.Parent)
            intGenBillRefGridInterface.sb_GridSessionAdd()
        Catch ex As Exception

        End Try
    End Sub
End Class
