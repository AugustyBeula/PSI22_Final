Imports System.Xml
Imports System.Data
Partial Class Usr_Ctrl_IdeaSerialNo
    Inherits System.Web.UI.UserControl
    Dim intGenSerialNOInterface As ITIdeaSerialNoEvents
    Dim intSerialNoModuleID As Integer
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        sb_LoadSerialSession()
    End Sub

    Enum SerialIndex
        PurchaseReceiptSerialNo = 1
        InvoiceSerialNo = 2
        SalesDeliverySerialNo = 3
        OpeningST = 16
        ProductionIssuesSerialNo = 12
        StockModificationSerialNo = 17
        StockOutBranch = 13
        DCPurchaseSerialNo = 6
        DCPurchaseReturnSerialNo = 8
        PurchaseReturnSerialNo = 5
        DeliveryReturnSerialNo = 7
        SalesReturnSerialNo = 4
        ItemConversionSerialno = 21
        AdhocStockOut = 19
        AdhocStockIn = 20
        StockoutStockPoint = 32


    End Enum

    Public Sub sb_LoadSerialSession()
        Try
            Dim IntSerialIndex As Int16
            IntSerialIndex = Session("SerialIndex")
            Select Case IntSerialIndex

                Case SerialIndex.PurchaseReceiptSerialNo
                    Dim SB_ITPurchareReceiptSerailNo As New Grid_PurchareReceiptSerialNo
                    intGenSerialNOInterface = CType(SB_ITPurchareReceiptSerailNo, ITIdeaSerialNoEvents)

                Case SerialIndex.InvoiceSerialNo
                    Dim SB_ITInvoiceSerialNo As New Grid_InvoiceSerialNo
                    intGenSerialNOInterface = CType(SB_ITInvoiceSerialNo, ITIdeaSerialNoEvents)


                Case SerialIndex.ProductionIssuesSerialNo
                    Dim SB_ITProductionSerialNo As New Grid_ProductionIssuesSerialNo
                    intGenSerialNOInterface = CType(SB_ITProductionSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.StockModificationSerialNo
                    Dim SB_ITInvoiceSerialNo As New Grid_StockModificationSerialNo
                    intGenSerialNOInterface = CType(SB_ITInvoiceSerialNo, ITIdeaSerialNoEvents)


                Case SerialIndex.SalesReturnSerialNo
                    Dim SB_ITInvoiceSerialNo As New Grid_SalesReturnSerialNo
                    intGenSerialNOInterface = CType(SB_ITInvoiceSerialNo, ITIdeaSerialNoEvents)


                Case SerialIndex.SalesDeliverySerialNo
                    Dim SB_ITInvoiceSerialNo As New SalesDeliverySerialNo
                    intGenSerialNOInterface = CType(SB_ITInvoiceSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.DeliveryReturnSerialNo
                    Dim SB_ITDeliveryreturnSerialNo As New Grid_DeliveryreturnSerialNo
                    intGenSerialNOInterface = CType(SB_ITDeliveryreturnSerialNo, ITIdeaSerialNoEvents)


                Case SerialIndex.DCPurchaseSerialNo
                    Dim SB_ITDCPurchaseSerialNo As New Grid_DCPurchaseSerialNo
                    intGenSerialNOInterface = CType(SB_ITDCPurchaseSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.DCPurchaseReturnSerialNo
                    Dim SB_ITDCPurchaseReturnSerialNo As New DCPurchaseReturnSerialNo
                    intGenSerialNOInterface = CType(SB_ITDCPurchaseReturnSerialNo, ITIdeaSerialNoEvents)


                Case SerialIndex.PurchaseReturnSerialNo
                    Dim SB_ITPurchaseReturnSerialNo As New Grid_PurchaseReturnSerialNo
                    intGenSerialNOInterface = CType(SB_ITPurchaseReturnSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.ItemConversionSerialno
                    Dim SB_ITItemConversionSerialno As New Grid_ItemConversionSerialno
                    intGenSerialNOInterface = CType(SB_ITItemConversionSerialno, ITIdeaSerialNoEvents)

                Case SerialIndex.StockOutBranch
                    Dim SB_ITStockOutBSerialNo As New Grid_StockOutBSerialNo
                    intGenSerialNOInterface = CType(SB_ITStockOutBSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.OpeningST
                    Dim SB_ITOpeningSTSerialNo As New OpeningST_SerialNO
                    intGenSerialNOInterface = CType(SB_ITOpeningSTSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.AdhocStockOut
                    Dim SB_ITAdhocStockOutSerialNo As New Grid_AdhocStockOutSerialNo
                    intGenSerialNOInterface = CType(SB_ITAdhocStockOutSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.StockoutStockPoint
                    Dim SB_ITInvoiceSerialNo As New Grid_StockOutSPSerialNo
                    intGenSerialNOInterface = CType(SB_ITInvoiceSerialNo, ITIdeaSerialNoEvents)

                Case SerialIndex.AdhocStockIn
                    Dim SB_ITAdhocStockInSerialNo As New Grid_AdhocStockInSerialNo
                    intGenSerialNOInterface = CType(SB_ITAdhocStockInSerialNo, ITIdeaSerialNoEvents)
            End Select

            sb_LoadSerialNo()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub sb_LoadSerialNo()
        Try
            intGenSerialNOInterface.sb_GetParentObj(Me.Parent)
            intGenSerialNOInterface.sb_LoadSerialNo()
        Catch ex As Exception

        End Try
    End Sub


    Public Sub grdSerialNo_RowCommand()
        Try
            intGenSerialNOInterface.sb_GetParentObj(Me.Parent)
            intGenSerialNOInterface.grdSerialNo_RowCommand()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub sb_grdSerialNo_RowDeleting(ByVal intind As Integer)
        Try
            intGenSerialNOInterface.sb_GetParentObj(Me.Parent)
            intGenSerialNOInterface.sb_grdSerialNo_RowDeleting(intind)
        Catch ex As Exception

        End Try
    End Sub
    Public Sub sb_SerialNo()
        Try
            intGenSerialNOInterface.sb_GetParentObj(Me.Parent)
            intGenSerialNOInterface.sb_SerialNo()
        Catch ex As Exception

        End Try
    End Sub
    Public Sub sb_SNoSessionAdd()
        Try
            intGenSerialNOInterface.sb_GetParentObj(Me.Parent)
            intGenSerialNOInterface.sb_SNoSessionAdd()

        Catch ex As Exception

        End Try
    End Sub

End Class
