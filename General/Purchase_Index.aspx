<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Purchase_Index.aspx.vb" Inherits="Purchase_Purchase_Index" Title="Purchase" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="850" align="center" class="bor_table">
        <tr>
            <td class="head">Purchase</td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center">
                    <tr>
                        <td width="20"></td>
                        <!--Left-->
                        <td width="232" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>
                                        <img src="../images/top_transaction.gif" /></td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" width="232">
                                            <tr>
                                                <td width="1" bgcolor="#437DAE"></td>
                                                <td bgcolor="#FFFFFF">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                        <tr>
                                                            <td><a href="../Purchase/TN_Purchase_Order.aspx?id=0" class="lbl_index">Purchase Order</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Purchase/TN_DC_Purchase.aspx?id=0" class="lbl_index">DC Purchase</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Purchase/TN_Purchase_bill.aspx?id=0" class="lbl_index">Purchase Bill</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Purchase/TN_Purchase_Receipt.aspx" class="lbl_index">Purchase Receipt</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Purchase/TN_DC_PurReturn.aspx" class="lbl_index">DC Purchase Return</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Purchase/TN_Purchase_Return.aspx" class="lbl_index">Purchase Return</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Purchase/TN_Payment_Voucher.aspx" class="lbl_index">Payment Voucher</a></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td width="1" bgcolor="#437DAE"></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <img src="../images/bottom1.png" /></td>
                                </tr>
                            </table>
                        </td>
                        <!--End Left-->
                        <!--middle-->
                        <td width="232" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>
                                        <img src="../images/top_reports.gif" /></td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" width="232">
                                            <tr>
                                                <td width="1" bgcolor="#437DAE"></td>
                                                <td bgcolor="#FFFFFF">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseOrderReg.aspx" class="lbl_index">Purchase Order Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseOrderReg_Devexp.aspx" class="lbl_index">Purchase Order Register New</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_DcPurchaseReg.aspx" class="lbl_index">DC Purchase Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_DCPurchaseReg_DevEx.aspx" class="lbl_index">DC Purchase Register New</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseRegister.aspx" class="lbl_index">Purchase Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseRegister_Devexp.aspx" class="lbl_index">Purchase Register New</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseBillReg.aspx" class="lbl_index">Purchase Bill Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseBillRegister_DevEx.aspx" class="lbl_index">Purchase Bill Register New</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseReceiptReg.aspx" class="lbl_index">Purchase Receipt Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseReceiptReg_Devexp.aspx" class="lbl_index">Purchase Receipt Register New</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_DcPurchaseReturnReg.aspx" class="lbl_index">DC Purchase Return Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_DC_PurchaseReturnRegister_DevEx.aspx" class="lbl_index">DC Purchase Return Register New</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseReturnReg.aspx" class="lbl_index">Purchase Return Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseReturn_DevEx.aspx" class="lbl_index">Purchase Return Register New</a></td>
                                                        </tr>

                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../General/pageunderconstruction.aspx" class="lbl_index">Payment Voucher Register</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../Reports/RP_PurchaseRatehistory.aspx" class="lbl_index">Item Purchase Rate History</a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td width="1" bgcolor="#437DAE"></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <img src="../images/bottom1.png" /></td>
                                </tr>
                            </table>
                        </td>
                        <!--end middle-->
                        <!--right-->
                        <td width="232" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>
                                        <img src="../images/top_status.gif" /></td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" width="232">
                                            <tr>
                                                <td width="1" bgcolor="#437DAE"></td>
                                                <td bgcolor="#FFFFFF">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                        <%--<tr>
<td><a href="../Reports/RP_PurchaseOrderStatus.aspx" class="lbl_index">Purchase Order Status</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>--%>
                                                        <tr>
                                                            <td><a href="../Reports/RP_PurchaseOrderStatus_Devexp.aspx" class="lbl_index">Purchase Order Status New</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_DCPurchaseBillStatus.aspx" class="lbl_index">DC Purchase Bill Status</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_InputVatReg.aspx?flag=1" class="lbl_index">Tax Report [Input]</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_InputVatReg.aspx?flag=0" class="lbl_index">Tax Report [Output]</a></td>
                                                        </tr>
                                                        <%--<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_PaymentBillwise.aspx" class="lbl_index">Payable Billwise</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>
<tr>
<td><a href="../Reports/RP_PaymentSimple.aspx" class="lbl_index">Payable Simple</a></td>
</tr>--%>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/Rp_vatPercentReport.aspx" class="lbl_index">VAT Annexure-A1</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_TaxReportOutput.aspx" class="lbl_index">VAT Annexure-A2</a></td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10"></td>
                                                        </tr>
                                                        <tr>
                                                            <td><a href="../Reports/RP_VATAnnexureIA.aspx" class="lbl_index">VAT Annexure-IA</a></td>
                                                        </tr>
                                                        <tr>
                                                    </table>
                                                </td>
                                                <td width="1" bgcolor="#437DAE"></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <img src="../images/bottom1.png" /></td>
                                </tr>
                            </table>
                        </td>
                        <!--end right-->
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="30"></td>
        </tr>
    </table>
    <br />
</asp:Content>

