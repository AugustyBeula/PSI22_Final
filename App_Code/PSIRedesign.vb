Imports System.Collections.Generic
Imports System.Web

' Forms that use the PSI Enterprise Redesign (css/psi-redesign.css + the modern
' app bar in Usr_Ctrl/Header.ascx). Every other page keeps the classic PSI2013 look.
Public NotInheritable Class PSIRedesign

    Private Shared ReadOnly RedesignPages As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "~/Sales/TN_Sales_Order.aspx",
        "~/Sales/TN_Quotation.aspx",
        "~/Sales/TN_InvoiceV1.aspx",
        "~/Sales/TN_Proforma_Invoice.aspx",
        "~/Sales/TN_Proforma_Invoice_Old.aspx",
        "~/Sales/TN_Sales_Return.aspx",
        "~/Sales/TN_Sales_Delivery.aspx",
        "~/Sales/TN_Delivery_Return.aspx",
        "~/Sales/TN_Receipts.aspx",
        "~/FA/TN_Voucher.aspx",
        "~/FA/TN_BankReconciliation.aspx",
        "~/FA/TN_Opening_Ledger.aspx",
        "~/FA/TN_TransactionReconciliation.aspx",
        "~/FA/BankStatementUpload.aspx",
        "~/FA/TN_Ledger_Master.aspx",
        "~/FA/TN_Ledger_Type.aspx",
        "~/FA/TN_Voucher_Type.aspx",
        "~/Search/SearchLedger.aspx",
        "~/admin/AM_AuditingFacility.aspx",
        "~/admin/AM_AuditingDetails.aspx",
        "~/Admin/AM_UploadedFilesaspx.aspx",
        "~/Admin/A_DuplicationCheck.aspx",
        "~/Admin/CreateTemplate.aspx",
        "~/WebSales/TN_Despatch_Advice.aspx",
        "~/GeneralInOut/General_Inward.aspx",
        "~/GeneralInOut/General_Delivery.aspx",
        "~/Manufacture/TN_Production_Issues.aspx",
        "~/Manufacture/TN_GoodsReceivedNote.aspx",
        "~/Manufacture/TN_JobCard.aspx",
        "~/Manufacture/TN_ProductionDetails.aspx",
        "~/Manufacture/TN_MfgJob_Completion.aspx",
        "~/Purchase/TN_Purchase_Receipt.aspx",
        "~/Purchase/TN_Purchase_Order.aspx",
        "~/Purchase/TN_DC_Purchase.aspx",
        "~/Purchase/TN_DC_PurReturn.aspx",
        "~/Purchase/TN_Purchase_bill.aspx",
        "~/Purchase/TN_Purchase_Return.aspx",
        "~/Purchase/TN_Payment_Voucher.aspx",
        "~/Stock/TN_AdhocStock_IN.aspx",
        "~/Stock/TN_AdhocStock_Out.aspx",
        "~/Maintenance/TN_Change_Finyear.aspx",
        "~/Search/Search2005.aspx",
        "~/Search/Search2005INSTR.aspx",
        "~/Search/Search2005_NoSort.aspx",
        "~/FA/TN_DigitalBillVouching.aspx",
        "~/General/DB_CollectionCommandCenter.aspx",
         "~/Masters/ChatKeywords.aspx",
        "~/Masters/Company.aspx",
        "~/Masters/Customer.aspx",
        "~/Masters/Executive.aspx",
        "~/Masters/Supplier.aspx",
        "~/Masters/Department.aspx",
        "~/Masters/Branch.aspx",
        "~/Masters/Tax_area.aspx",
        "~/Masters/Designation.aspx",
        "~/Masters/Tax.aspx",
        "~/Masters/Machine_Group.aspx",
        "~/Masters/Machine_Modal.aspx",
        "~/Masters/Item_Property_DDLE.aspx",
        "~/Masters/Customer_Property_DDLE.aspx",
        "~/Masters/Form_Property_DDLE.aspx",
        "~/Masters/Complaint.aspx",
        "~/Masters/Service_Status.aspx",
        "~/Masters/Other_Charge.aspx",
        "~/Masters/UOM.aspx",
        "~/Masters/Item.aspx",
        "~/Masters/Bank.aspx",
        "~/Masters/Country.aspx",
        "~/Masters/Currency.aspx",
        "~/Masters/Ports.aspx",
        "~/Masters/Stock_Point.aspx",
        "~/Masters/ComodityMaster.aspx",
        "~/Masters/CommodityItmGroup.aspx",
        "~/Masters/Ledger_Property.aspx",
        "~/Masters/AgeingDefinition.aspx",
        "~/Masters/StockAgeingDefinition.aspx",
        "~/Masters/ImageUploadManager.aspx",
        "~/Masters/Item_Attribute.aspx",
        "~/Masters/Item_Property.aspx",
        "~/Masters/Customer_Property.aspx",
        "~/Masters/Ledger_Attribute.aspx",
        "~/Masters/Form_Property.aspx",
        "~/Masters/Module_Form_Property.aspx",
        "~/Reports/RP_ChatKeywords.aspx",
        "~/Reports/Rp_Quotation_Register.aspx",
        "~/Reports/RP_SalesOrderReg_DevEx.aspx",
        "~/Reports/RP_SalesDeliveryReg_DevEx.aspx",
        "~/Reports/RP_DCSalesReturnReg_Devexp.aspx",
        "~/Reports/RP_ProformaInvoiceReg_Devexp.aspx",
        "~/Reports/RP_SalesInvoiceRegisterNew.aspx",
        "~/Reports/RP_SalesReturnReg_DevEx.aspx",
        "~/Reports/RP_CancelEinvoiceRegister.aspx",
        "~/Reports/RP_QuatationStatusReport_DevEx.aspx",
        "~/Reports/RP_SalesOrderSatusDevExpress.aspx",
        "~/Reports/RP_DCSalePendingStatus.aspx",
        "~/Reports/RP_PurchaseOrderReg_Devexp.aspx"
    }

    Private Sub New()
    End Sub

    Public Shared Function IsRedesignPage() As Boolean
        Dim ctx As HttpContext = HttpContext.Current
        If ctx Is Nothing Then Return False
        Dim path As String = ctx.Request.AppRelativeCurrentExecutionFilePath
        ' Module landing pages (General/*_Index.aspx) use the redesign as well
        If path.StartsWith("~/General/", StringComparison.OrdinalIgnoreCase) AndAlso
           path.EndsWith("_Index.aspx", StringComparison.OrdinalIgnoreCase) Then Return True
        Return RedesignPages.Contains(path)
    End Function

End Class
