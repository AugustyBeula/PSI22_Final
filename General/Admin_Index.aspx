<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="Admin_Index.aspx.vb" Inherits="Admin_Admin_Index" Title="Admin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center" class="bor_table">
        <tr>
            <td class="head">
                Admin
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="540" align="center">
                    <tr>
                        <!--left-->
                        <td width="270" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="270">
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="232" align="center">
                                            <tr>
                                                <td>
                                                    <img src="../images/top_admin.gif" />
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
                                                                            <a href="../admin/AM_Change_Pwd.aspx" class="lbl_index">Change Password</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/AM_Group_ExeAssign.aspx" class="lbl_index">Executive Group Assign</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/UserGroupRights.aspx" class="lbl_index">Group Rights</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/AM_User_rights.aspx" class="lbl_index">User Rights</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/User_Group.aspx" class="lbl_index">User Group</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/AM_Item_Merging.aspx" class="lbl_index">Item Merging</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/AM_LedgerMerging.aspx" class="lbl_index">Ledger Merging</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../FA/TN_Ledger_Binding.aspx" class="lbl_index">Ledger Binding</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../FA/TN_FA_CarryForward.aspx" class="lbl_index">FA - Carry Forward</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/AM_PropertyReGrouping.aspx" class="lbl_index">Property Regrouping</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../admin/AM_CustomerMerging.aspx" class="lbl_index">Customer Merging</a>
                                                                        </td>
                                                                    </tr>
                                                                    <%--<tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../Reports/RP_ModelConversion.aspx" class="lbl_index">Item Conversion Report</a>
                                                                        </td>
                                                                    </tr>--%>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../Admin/VasoolSettings.aspx" class="lbl_index">Vasool Settings</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../Admin/VasoolUploadHistory.aspx" class="lbl_index">Vasool Upload History</a>
                                                                        </td>
                                                                    </tr>
                                                                      <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                  <%--  <tr>
                                                                        <td>
                                                                            <a href="../Admin/GSTRFiling.aspx" class="lbl_index">GST Filing</a>
                                                                        </td>
                                                                    </tr>
                                                                     <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../Admin/GSTR1FilingReport.aspx" class="lbl_index">GST Filing Report</a>
                                                                        </td>
                                                                    </tr>--%>
                                                                     <tr>
                                                                        <td>
                                                                            <a href="../Masters/OptionSettings.aspx" class="lbl_index">aOptions Settings</a>
                                                                        </td>
                                                                    </tr>
                                                                      <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                       <%--<tr>
                                                                        <td>
                                                                            <a href="../Admin/AM_AuditingFacility.aspx" class="lbl_index">Auditing Facility</a>
                                                                        </td>
                                                                    </tr>
                                                                      <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>--%>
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
                        </td>
                        <!--end left-->
                        <!--right-->
                        <td width="270" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="270">
                                <tr>
                                    <td>
                                        <table border="0" cellpadding="0" cellspacing="0" width="232" align="center">
                                            <tr>
                                                <td>
                                                    <img src="../images/top_status.gif" />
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
                                                                            <a href="../Reports/RP_TransLogReg.aspx" class="lbl_index">Transaction Log Report</a>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td height="10">
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../Reports/RP_EventLogReport.aspx" class="lbl_index">Event Log Report</a>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                            <td width="1" bgcolor="#437DAE">
                                                            </td>
                                                </tr>

                                                 <tr>
                                                        <td width="1" bgcolor="#437DAE">
                                                            </td>
                                                            <td bgcolor="#FFFFFF">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                                    <tr>
                                                         
                                                            <td height="10">
                                                            </td>
                                                        </tr>
                                                                    </table>
                                                                </td>
                                                         <td width="1" bgcolor="#437DAE">
                                                            </td>
                                                        </tr>

                                                 <tr>
                                                            <td width="1" bgcolor="#437DAE">
                                                            </td>
                                                            <td bgcolor="#FFFFFF">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="230">
                                                                    <tr>
                                                                        <td>
                                                                            <a href="../Reports/RP_GSTValidationReport.aspx" class="lbl_index">GST Validation Report</a>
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
                        </td>
                        <!--end right-->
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
