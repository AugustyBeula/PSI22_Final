fixMozillaZIndex=true; //Fixes Z-Index problem  with Mozilla browsers but causes odd scrolling problem, toggle to see if it helps
_menuCloseDelay=500;
_menuOpenDelay=150;
_subOffsetTop=2;
_subOffsetLeft=-2;

strCntVar = 1;

with(menuStyle=new mm_style()){
bordercolor="#3F7DAE";
borderstyle="solid";
borderwidth=1;
fontfamily="Verdana, Tahoma, Arial";
fontsize="70%";
fontstyle="normal";
headerbgcolor="#ffffff";
headercolor="#000000";
offbgcolor="#EAF2FD";
offcolor="#515151";
onbgcolor="#3F7DAE";
oncolor="#ffffff";
padding=5;
pagebgcolor="#82B6D7";
pagecolor="black";
separatorcolor="#2D729D";
separatorsize=1;
subimagepadding=2;
}

with(HeadermenuStyle=new mm_style()){
bordercolor="#3F7DAE";
borderstyle="solid";
borderwidth=0;
fontfamily="Verdana, Tahoma, Arial";
fontsize="70%";
fontstyle="normal";
headerbgcolor="#ffffff";
headercolor="#000000";
offbgcolor="#EAF2FD";
offcolor="#515151";
onbgcolor="#3F7DAE";
oncolor="#ffffff";
padding=5;
pagebgcolor="#82B6D7";
pagecolor="black";
separatorcolor="#2D729D";
separatorsize=1;
subimagepadding=2;
}

with(milonic=new menuname("Main Menu")){
alwaysvisible=1;
left=115;
orientation="horizontal";
style=HeadermenuStyle;
top=108;
itemwidth=75;
borderwidth=0;
align='center';
aI("text=;");
aI("showmenu=Masters;text=Masters;url=../General/Masters_Index.aspx");
aI("showmenu=Maintenance;text=Maintenance;url=../General/Maintenance_Index.aspx");
aI("showmenu=Design;text=Design;url=../General/Design_Index.aspx");
aI("showmenu=Manufacture;text=Manufacture;url=../General/Manufacture_Index.aspx");
aI("showmenu=Purchase;text=Purchase;url=../General/Purchase_index.aspx");
aI("showmenu=Sales;text=Sales;url=../General/Sales_index.aspx");
 aI("showmenu=Services;text=Services;url=../General/service_index.aspx");
 aI("showmenu=Stock;text=Stock;url=../General/stock_index.aspx");
aI("showmenu=GSTR;text=GSTR;url=../General/GSTR_index.aspx");
aI("showmenu=Finance;text=Finance;url=../General/FA_index.aspx");
//aI("showmenu=UploadtoVoucher;text=Upload to Voucher;url=../General/UploadtoVoucher_Index.aspx");
aI("showmenu=GeneralInOut;text=Gen Trans;url=../General/GenTrans_Index.aspx");
aI("showmenu=WebSales;text=Web Sales;url=../General/WebSales_Index.aspx");
aI("showmenu=Admin;text=Admin;url=../General/Admin_index.aspx");
aI("text=;");
}

with(milonic=new menuname("Masters")){
style=menuStyle;
itemwidth=100;
aI("showmenu=M_Admin;text=Admin;");
aI("showmenu=Branch;text=Branch;");
aI("showmenu=FinanceMasters;text=Finance;");
aI("showmenu=Centralized;text=Centralized;");
}


with(milonic=new menuname("Manufacture")){
style=menuStyle;
itemwidth=150;
aI("text=Work Order;url=../Manufacture/TN_WorkOrder.aspx")
aI("text=New Job Card;url=../Manufacture/TN_JobCard.aspx;");
aI("text=View Job Card;url=../Manufacture/TN_MfgViewJobs.aspx;");
aI("text=Production Issues;url=../Manufacture/TN_Production_Issues.aspx")
aI("text=Production Entry;url=../Manufacture/TN_ProductionEntry.aspx")
aI("text=Finished Goods Receipt;url=../Manufacture/TN_GoodsReceivedNote.aspx;");
aI("text=Production Return;url=../Manufacture/TN_Production_Return.aspx")
aI("text=Production Expenses;url=../Manufacture/TN_Production_Expenses.aspx")
}

with(milonic=new menuname("M_Admin")){
style=menuStyle;
itemwidth=100;
aI("text=Company;url=../Masters/Company.aspx;");
aI("text=Item Attribute;url=../Masters/Item_Attribute.aspx;");
aI("text=Item Property;url=../Masters/Item_Property.aspx;");
aI("text=Customer Property;url=../Masters/Customer_Property.aspx;");
aI("text=Ledger Attribute;url=../Masters/Ledger_Attribute.aspx;");
aI("text=Form Property;url=../Masters/Form_Property.aspx;");
aI("text=Module Form Property;url=../Masters/Module_Form_Property.aspx;");
}

with(milonic=new menuname("Branch")){
style=menuStyle;
itemwidth=100;
aI("text=Customer;url=../Masters/Customer.aspx");
aI("text=Executive;url=../Masters/Executive.aspx;");
aI("text=Supplier;url=../Masters/Supplier.aspx;");
}

with (milonic = new menuname("FinanceMasters")) {
    style = menuStyle;
    itemwidth = 100;
    aI("text=Ledger Master;url=../FA/TN_Ledger_Master.aspx;");
    aI("text=Ledger Type;url=../FA/TN_Ledger_Type.aspx;");
    aI("text=Voucher Type;url=../FA/TN_Voucher_Type.aspx;");
    aI("text=Digital Bill Voucher Template;url=../Admin/CreateTemplate.aspx;");


}
with(milonic=new menuname("Centralized")){
style=menuStyle;
itemwidth=100;
aI("text=Department;url=../Masters/Department.aspx;");
aI("text=Designation;url=../Masters/Designation.aspx;");
aI("text=Branch;url=../Masters/Branch.aspx;");
aI("text=Tax;url=../Masters/tax.aspx;");
aI("text=Tax Area;url=../Masters/Tax_area.aspx;");
aI("text=Machine Group;url=../Masters/Machine_group.aspx;");
aI("text=Machine Model;url=../Masters/Machine_modal.aspx;");
aI("text=DDL Master;url=../Masters/Item_Property_DDLE.aspx;");
aI("text=Customer DDL Master;url=../Masters/Customer_Property_DDLE.aspx;");
aI("text=Form DDL Master;url=../Masters/Form_Property_DDLE.aspx;");
aI("text=Complaint;url=../Masters/Complaint.aspx;");
aI("text=Service Status;url=../Masters/service_status.aspx;");
aI("text=Other Charge;url=../Masters/other_charge.aspx;");
aI("text=UOM;url=../Masters/uom.aspx");
aI("text=Item Single;url=../Masters/Item.aspx?SngMltid=1;");
aI("text=Item Multi;url=../Masters/Item.aspx?SngMltid=2;");
aI("text=Bank;url=../Masters/Bank.aspx;");
aI("text=Country;url=../Masters/country.aspx;");
aI("text=Currency;url=../Masters/currency.aspx;");
aI("text=Ports;url=../Masters/ports.aspx;");
aI("text=Stock Point;url=../Masters/stock_point.aspx;");
aI("text=HSN/SAC Master;url=../Masters/ComodityMaster.aspx;");
aI("text=Commodity Item Group;url=../Masters/CommodityItmGroup.aspx;");
aI("text=LedgerDDL Master;url=../Masters/Ledger_Property.aspx;");
aI("text=Ageing Definition - FA;url=../Masters/AgeingDefinition.aspx;");
aI("text=Ageing Definition - Stock;url=../Masters/StockAgeingDefinition.aspx;");
    aI("text=Chat Keywords;url=../Masters/Chatkeywords.aspx;");
}

with(milonic=new menuname("Maintenance")){
style=menuStyle;
itemwidth=150;
aI("text=Opening Stock;url=../Maintenance/Opening_StockFinal.aspx;");
aI("text=Item Pricing [Branch];url=../Maintenance/Item_Pricing_Final.aspx")
aI("text=Item Pricing [Common];url=../Maintenance/Item_Pricing_Final.aspx?BranchCommon=1")
aI("text=Item Pricing [Bulk];url=../Maintenance/ItemPricing_Bulk.aspx")
aI("text=Customer Item Rate;url=../Maintenance/TN_CustomerItemRate.aspx")
aI("text=Change Financial Year;url=../Maintenance/TN_Change_Finyear.aspx")
aI("text=Change Password;url=../admin/AM_Change_Pwd.aspx?MID=1;");
aI("text=Executive Target;url=../Maintenance/TN_Executives_Target.aspx")
}
if(strCntVar == 1)
{
with(milonic=new menuname("Design")){
style=menuStyle;
itemwidth=150;
aI("text=Master Formulation;url=../Maintenance/TN_ProductDesign.aspx;");
aI("text=Pre Costing;url=../Maintenance/TN_PreCosting.aspx;");
}
}

with(milonic=new menuname("Purchase")){
style=menuStyle;
aI("text=Purchase Order;url=../Purchase/TN_Purchase_Order.aspx?id=0;");
aI("text=DC Purchase;url=../Purchase/TN_DC_Purchase.aspx?id=0;");
aI("text=Purchase Bill;url=../Purchase/TN_Purchase_bill.aspx?id=0;");
aI("text=Purchase Receipt;url=../Purchase/TN_Purchase_Receipt.aspx;");
aI("text=DC Purchase Return;url=../Purchase/TN_DC_PurReturn.aspx;");
aI("text=Purchase Return;url=../Purchase/TN_Purchase_Return.aspx;");
aI("text=Payment Voucher;url=../Purchase/TN_Payment_Voucher.aspx;");
}

with(milonic=new menuname("Sales")){
style=menuStyle;
aI("text=Quotation;url=../Sales/TN_Quotation.aspx;");
aI("text=SO File Upload;url=../Admin/A_DuplicationCheck.aspx?Form=130;");
aI("text=SO Bill Vouching;url=../Admin/AM_UploadedFilesaspx.aspx?Form=130;");
aI("text=Sales Order;url=../Sales/TN_Sales_Order.aspx?id=0;");
aI("text=Sales Delivery;url=../Sales/TN_Sales_Delivery.aspx;");
aI("text=Delivery Return;url=../Sales/TN_Delivery_Return.aspx;");
aI("text=Proforma Invoice;url=../Sales/TN_Proforma_Invoice.aspx;");
aI("text=Proforma Invoice OLD;url=../Sales/TN_Proforma_Invoice_Old.aspx;");
aI("text=Invoice;url=../Sales/TN_InvoiceV1.aspx?id=0;");
aI("text=Sales Return;url=../Sales/TN_Sales_Return.aspx?id=0;");
aI("text=Receipt Voucher;url=../Sales/TN_Receipts.aspx;");

}

 with(milonic=new menuname("Services")){
 style=menuStyle;
 itemwidth=120;
aI("text=MRN;url=../service/TN_MachineRec_Notes.aspx;");
aI("text=Job;url=../service/TN_JobCardDetails.aspx");
aI("text=Spares Issue;url=../service/TN_Spares_Issues.aspx");
aI("text=Spares Return;url=../service/TN_Spares_Return.aspx");
aI("text=Machine Delivery;url=../service/TN_Machine_Delivery.aspx");
aI("text=Job Completion;url=../service/TN_JobCardDetails.aspx?PFlag=1");
}

with(milonic=new menuname("Stock")){
style=menuStyle;
itemwidth=162;
aI("text=Physical Stock;url=../Maintenance/Physical_StockFinal.aspx;")
aI("text=Stock Out Stock Point;url=../Stock/TN_Stock_Outward_Stock.aspx;");
aI("text=Stock In Stock Point;url=../stock/TN_StockInbranch.aspx?pathflag=1;");
aI("text=Stock Request;url=../Stock/TN_Stock_Request.aspx;");
aI("text=Stock Out Branch;url=../Stock/TN_Stock_Outward_Branch.aspx;");
aI("text=Stock In Branch;url=../stock/TN_StockInbranches.aspx?pathflag=1;");
aI("text=Ad-hoc Stock Out;url=../stock/TN_AdhocStock_Out.aspx;");
aI("text=Ad-hoc Stock In;url=../stock/TN_AdhocStock_IN.aspx;");
aI("text=Stock Modification;url=../stock/TN_Stock_Modification.aspx;");
aI("text=Item Conversion;url=../admin/AM_Item_Conversion.aspx;");
}

with(milonic=new menuname("Finance")){
style=menuStyle;
itemwidth=100;
//aI("text=Ledger Master;url=../FA/TN_Ledger_Master.aspx;");
//aI("text=Ledger Type;url=../FA/TN_Ledger_Type.aspx;");
aI("text=Openings;url=../FA/TN_Opening_Ledger.aspx;");
//aI("text=Voucher Type;url=../FA/TN_Voucher_Type.aspx;");
aI("text=Voucher;url=../FA/TN_Voucher.aspx;");
aI("text=Bank Reconciliation;url=../FA/TN_BankReconciliation.aspx;");
aI("text=Transaction Reconciliation;url=../FA/TN_TransactionReconciliation.aspx;");
aI("text=Audit;url=../admin/AM_AuditingFacility.aspx;");
aI("text=Bank Statement Upload;url=../FA/BankStatementUpload.aspx;");
    //aI("text=Bank Reconciliation;url=../FA/ReceivedChequeClearingStatus.aspx;");
aI("showmenu=Digital Bill Vouching;text=Digital Bill Vouching;url=../FA/TN_DigitalBillVouching.aspx;");

}

//with (milonic = new menuname("UploadtoVoucher")) {
//    style = menuStyle;
//    itemwidth = 100;
//    aI("text=File Uploader;url=../Admin/A_DuplicationCheck.aspx;");
//    aI("text=Voucher Template;url=../Admin/CreateTemplate.aspx;");
//    aI("text=Voucher Upload;url=../Admin/AM_UploadedFilesaspx.aspx;");
//    aI("text=Pending Voucher Files;url=../Admin/AM_PendingVoucherFiles.aspx;");

//}

with (milonic = new menuname("Digital Bill Vouching")) {
    style = menuStyle;
    itemwidth = 100;
    aI("text=Bill Upload;url=../Admin/A_DuplicationCheck.aspx;");
    aI("text=Bill Vouching;url=../Admin/AM_UploadedFilesaspx.aspx;");
    aI("text=Voucher Approvals;url=../Admin/AM_PendingVoucherFiles.aspx;");

}

with(milonic=new menuname("GeneralInOut")){
style=menuStyle;
itemwidth=115;
aI("text=General Inward;url=../GeneralInOut/General_Inward.aspx;");
aI("text=General Delivery;url=../GeneralInOut/General_Delivery.aspx;");
}


with(milonic=new menuname("Admin")){
style=menuStyle;
aI("text=Change Password;url=../admin/AM_Change_Pwd.aspx;");
aI("text=Executive Group Assign;url=../admin/AM_Group_ExeAssign.aspx;");
aI("text=Group Rights;url=../admin/UserGroupRights.aspx;");
aI("text=User Rights;url=../admin/AM_User_rights.aspx;");
aI("text=User Group;url=../admin/User_Group.aspx;");
//aI("text=Item Merging;url=../admin/AM_Item_Merging.aspx;");
aI("text=Ledger Merging;url=../admin/AM_LedgerMerging.aspx;");
aI("text=Ledger Binding;url=../FA/TN_Ledger_Binding.aspx;");
aI("text=FA - Carry Forward;url=../FA/TN_FA_CarryForward.aspx;");
aI("text=Stock - Carry Forward;url=../Admin/StockCarryForward.aspx;");
aI("text=Property Regrouping;url=../admin/AM_PropertyReGrouping.aspx;");
aI("text=Attribute Regrouping;url=../admin/AM_AttributeReGrouping.aspx;");
aI("text=Customer Merging;url=../admin/AM_CustomerMerging.aspx;");
aI("text=Vasool Settings;url=../admin/VasoolSettings.aspx;");
aI("text=Vasool Upload History;url=../admin/VasoolUploadHistory.aspx;");
//aI("text=GST Filing;url=../admin/GSTRFiling.aspx;");
//aI("text=GST Filing Report;url=../admin/GSTR1FilingReport.aspx;");
aI("text=aOptions Settings;url=../Masters/OptionSettings.aspx;");
aI("text=Logo Conversion;url=../Masters/Logo.aspx;");
}

with(milonic=new menuname("WebSales")){
style=menuStyle;
itemwidth=115;
//aI("text=Online Sale Orders;url=../WebSales/TN_OnlineSaleOrders.aspx;");
aI("text=Invoice;url=../WebSales/TN_OnlineSaleOrders.aspx?pathflag=1;");
aI("text=Despatch Advice;url=../WebSales/TN_Despatch_Advice.aspx;");
}


with (milonic = new menuname("GSTR")) {
    style = menuStyle;
    itemwidth = 120;
    aI("showmenu=G_Purchase;text=Purchase;");
    aI("showmenu=G_Sales;text=Sales;");
}

with (milonic = new menuname("G_Purchase")) {
    style = menuStyle;
    itemwidth = 115;
    aI("text=GSTR2B Download;url=../Purchase/GSTR2B.aspx;");
    aI("text=GSTR2B Reconciliation;url=../Purchase/TN_GSTR2B_Reconciliation.aspx;");
}

with (milonic = new menuname("G_Sales")) {
    style = menuStyle;
    itemwidth = 115;
    aI("text=GSTR1 Filing;url=../Admin/GSTRFiling.aspx;");
}

drawMenus();

