<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="FA_Index.aspx.vb" Inherits="General_FA_Index" Title="Finance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center" class="bor_table">
        <tr>
            <td class="head">
                Finance
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center">
                    <tr>
                        <td width="20">
                        </td>
                        <!--left-->
                        <%--<td width="232" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="232" align="center">
                                            <tr>
                                                <td>
                                                    <img src="../images/Top_Master.jpg" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top">
                                                    <table border="0" cellspacing="0" cellpadding="0" width="232">
                                                        <tr>
                                                            <td width="1" bgcolor="#437DAE">
                                                            </td>
                                                            <td bgcolor="#FFFFFF">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../FA/TN_Ledger_Master.aspx" class="lbl_index">Ledger Master</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../FA/TN_Ledger_Type.aspx" class="lbl_index">Ledger Type</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../FA/TN_Voucher_Type.aspx" class="lbl_index">Voucher Type</a>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td width="1" bgcolor="#437DAE">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <img src="../images/bottom1.png" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>--%>
                        <!--end left-->
                        <!--middle-->
                        <td width="232" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>
                                        <img src="../images/top_transaction.gif" />
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" width="232">
                                            <tr>
                                                <td width="1" bgcolor="#437DAE">
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                        <tr>
                                                            <td>
                                                                <a href="../FA/TN_Opening_Ledger.aspx" class="lbl_index">Openings</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA/TN_Voucher.aspx" class="lbl_index">Voucher</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA/ReceivedChequeClearingStatus.aspx" class="lbl_index">Bank Reconciliation</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA/TN_TransactionReconciliation.aspx" class="lbl_index">Transaction Reconciliation</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                                        <td>
                                                                            <a href="../Admin/AM_AuditingFacility.aspx" class="lbl_index">Audit</a>
                                                                        </td>
                                                                    </tr>
                                                        <tr>
                                                                        <td height="10"></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../FA/BankStatementUpload.aspx" class="lbl_index">Bank Statement Upload</a>
                                                                        </td>
                                                                    </tr>
                                                        <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                          <tr>
                                                                        <td>
                                                                            <a href="../FA/TN_DigitalBillVouching.aspx" class="lbl_index">Digital Bill Vouching</a>
                                                                        </td>
                                                                    </tr>
                                                                      <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>

                                                    </table>
                                                </td>
                                                <td width="1" bgcolor="#437DAE">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <img src="../images/bottom1.png" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!--end middle-->
                        <!--right-->
                        <td width="232" valign="top">
                            <%-- <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>--%>
                            <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>
                                        <img src="../images/Reports_Header.jpg" />
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" width="232">
                                            <tr>
                                                <td width="1" bgcolor="#437DAE">
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                        <%--<tr>
                                                                        <td>
                                                                            <a href="../FA_Reports/RP_BooksandLedgers.aspx?pathflag=2" class="lbl_index">Books n
                                                                                Ledgers</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>--%>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FinYearWiseBooksAndLedgers.aspx?pathflag=2" class="lbl_index">
                                                                    Books n Ledgers(MultiYear) </a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <%-- <tr>
                                                                        <td>
                                                                            <a href="../FA_Reports/RP_BooksandLedgersGrouped.aspx?pathflag=2" class="lbl_index">
                                                                                Books n Ledgers(Grouped) </a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>--%>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_BooksandLedgersGroupedMultiYear.aspx?pathflag=2" class="lbl_index">
                                                                    Books n Ledgers(Grouped) MultiYear </a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_Registers.aspx" class="lbl_index">Registers</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_Outstandings.aspx" class="lbl_index">OutStandings</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_AgeingOutstandings.aspx" class="lbl_index">Ageing Outstandings
                                                                    OLD</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
    <td height="10">
    </td>
</tr>
<tr>
    <td>
        <a href="../FA_Reports/RP_AgeingOutstandingOLD_DevEx.aspx" class="lbl_index">Ageing Outstandings 
                 OLD DevEx</a>
    </td>
</tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <%--<tr>
<td><a href="../FA_Reports/RP_FA_AgeingOutstandings_Billwise.aspx" class="lbl_index">Ageing Outstandings BillWise</a></td>
</tr>
<tr>
<td height="10"></td>
</tr>--%>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_AgeingOutstanding_Devexp.aspx" class="lbl_index">Ageing Outstandings</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/Rp_ReferenceWiseOutstanding.aspx" class="lbl_index">ReferenceWise
                                                                    Outstanding</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_ConsolidatedSummary.aspx" class="lbl_index">Consolidated
                                                                    Summary</a>
                                                            </td>
                                                        </tr>
                                                         <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                         <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_CollectionFollowup.aspx" class="lbl_index">Collection
                                                                    Followup </a>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td width="1" bgcolor="#437DAE">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <img src="../images/bottom1.png" />
                                    </td>
                                </tr>
                            </table>
                            <%--          </td>
                                </tr>
                            </table>--%>
                        </td>
                        <!--end right-->
                        <td width="232" valign="top">
                            <%-- <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>--%>
                            <table border="0" cellpadding="0" cellspacing="0" width="232">
                                <tr>
                                    <td>
                                        <img src="../images/MIS_Header.jpg" />
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" width="232">
                                            <tr>
                                                <td width="1" bgcolor="#437DAE">
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_TrialBalance.aspx" class="lbl_index">Trial Balance</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_ProfitnLossAccount.aspx" class="lbl_index">Profit and Loss</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_ComparitiveProfitnLossAccount.aspx" class="lbl_index">Comparitive
                                                                    Profit & Loss Year wise</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                          <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_ComparativeProfitAndLossYearly_DevExp.aspx" class="lbl_index">Comparitive
                                                                    Profit & Loss Year wise DevExp</a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_ComparitiveProfitnLossAccountMonthWise.aspx" class="lbl_index">
                                                                    Monthwise Profit and Loss </a>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <a href="../FA_Reports/RP_FA_BalanceSheet.aspx" class="lbl_index">Balance Sheet</a>
                                                            </td>
                                                        </tr>
                                                         <tr>
     <td height="10">
     </td>
 </tr>
 <tr>
     <td>
         <a href="../Reports/RP_DailyBalanceLedgerReport.aspx" class="lbl_index">Daily Balance
             Ledger</a>
     </td>
 </tr>
                                                          <tr>
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                       
                                                    </table>
                                                </td>
                                                <td width="1" bgcolor="#437DAE">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <img src="../images/bottom1.png" />
                                    </td>
                                </tr>
                            </table>
                            <%--          </td>
                                </tr>
                            </table>--%>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
    </table>
    <br />
</asp:Content>
