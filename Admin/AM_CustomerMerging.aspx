<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="AM_CustomerMerging.aspx.vb" Inherits="Admin_AM_CustomerMerging" title="Customer Merging" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDSOR" Src="~/Usr_Ctrl/IdeaGrid_Purchase.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="GRIDDES" Src="~/Usr_Ctrl/IdeaGrid_Sales.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<asp:ScriptManager id="ScriptManager1" runat="server" AsyncPostBackTimeOut="300">
    <services>
        <asp:ServiceReference Path="~\WebService\CustomerMergingService.asmx"></asp:ServiceReference>
        <asp:ServiceReference Path="~\WebService\SearchList.asmx"></asp:ServiceReference>
</services>
</asp:ScriptManager>

<script language='javascript' src="../js/ideavalidation.js" ></script>
<script language='javascript' src="../js/calendar.js"></script>
<script language='javascript' src="../js/calendar-en.js"></script>
<script language='javascript' src="../js/calendar-setup.js"></script>
<script language='javascript' src="../js/CustomerMerging.js?v=1"></script>
<script language='javascript' src="../js/UsrCtrl.js"></script>
<asp:UpdatePanel id="pnlCustomerMerging" runat="server" ChildrenAsTriggers="False" UpdateMode="Conditional">
<contenttemplate>
<table class="bor_table" cellSpacing="0" cellPadding="0" width="800" align="center" border="0">
    <tr>
        <td class="head">Customer Merging</td>
    </tr>
    
    <tr>
        <td height="20"></td>
    </tr>
    
    <tr>
        <td>
            <table cellSpacing="0" cellPadding="0" width="800" border="0">
                <tr>
                    <td colSpan="2" height="5"></td>
                    
                </tr>
                
                <tr>
                    <td style="height: 19px"; align="center" colSpan="2">
                        <table cellSpacing="0" cellPadding="0" width="900" border="0">
                            <tr>
                                <td height="20">
                                    <asp:HiddenField id="hid_Cursor" runat="server"></asp:HiddenField> 
                                    <asp:HiddenField id="hid_GridFormat" runat="server"></asp:HiddenField> 
                                    <asp:HiddenField id="hid_SessClear" runat="server"></asp:HiddenField> 
                                    <asp:HiddenField id="hid_SessValidate" runat="server"></asp:HiddenField> 
                                      <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                </td>
                            </tr>
                       
                            <tr>
                                <td align="center">
                                    <usrctrl:GRIDSOR ID="THIRDLEVEL" runat="server" />
                                </td>
                            </tr>

                            <tr>
                                <td height="20">
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                <tr>
                    <td style="height:15px;" colspan="2"></td>
                </tr>
                
                <tr>
                    <td style="height: 19px"; align="center" colSpan="2">
                        <table cellSpacing="0" cellPadding="0" width="900" border="0">
                            <tr>
                                <td height="20">
                                </td>
                            </tr>
                       
                            <tr>
                                <td align="center">
                                   <usrctrl:GRIDDES ID="FOURTHLEVEL" runat="server" />
                                </td>
                            </tr>

                            <tr>
                                <td height="20">
                                </td>
                            </tr>
                        </table> 
                    </td>
                </tr>
                
                <tr>
                    <td style="height:15px;" colspan="2"></td>
                </tr>
                
                <tr>
                    <td align="center"  colSpan="2"></td>
                </tr>
                
                <tr>
                    <td align="center" colspan="2">
                        <asp:UpdatePanel id="pnlBtn" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <TABLE cellSpacing="0" cellPadding="0" width="200" align="center" border="0">
                                    <tbody> 
                                        <tr>
                                            <td style="height:19px">
                                                <asp:Button id="btnMerge" tabIndex=101 runat="server" onclientClick="fnClientValidate();" Text="Merge" CssClass="btn" Width="60"></asp:Button>
                                            </td>
                                            
                                            <td style="HEIGHT: 19px">
                                                <asp:Button id="btnClear" tabIndex=102 onclick="btnClear_Click" runat="server" Text="Clear" CssClass="btn" Width="60"></asp:Button>
                                            </td>
                                            
                                            <td style="HEIGHT: 19px">
                                                <asp:Button id="btnExit" tabIndex=104 onclick="btnExit_Click" runat="server" Text="Exit" CssClass="btn" Width="60"></asp:Button> 
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colSpan="4" height="20"></td>
                                        </tr>
                                    </tbody>
                                </TABLE>
                            </ContentTemplate>
                        </asp:UpdatePanel> 
                    </td>
                </tr>
                
                <tr>
                    <td align="center">
                        <asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:UpdateProgress id="udpMsg" runat="server">
                                <ProgressTemplate>
                                <IMG src="../images/Progress.gif" />&nbsp;
                                </ProgressTemplate>
                                </asp:UpdateProgress> 
                            </ContentTemplate>

                            <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="hid_SessValidate" EventName="ValueChanged"></asp:AsyncPostBackTrigger>
                            </Triggers>
                        </asp:UpdatePanel> 
                    </td>
                </tr>
                
                <tr>
                    <td colSpan="2">
                        <asp:UpdatePanel id="pnlErrMsg" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <table cellSpacing="0" cellPadding="0" width="700" align="center" border="0">
                                    <tbody>
                                        <tr>
                                            <td align="center">
                                                <asp:Label id="lblErrMsg" runat="server" cssclass="error_msg"></asp:Label> 
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="HEIGHT: 5px"></td>
                                        </tr>
<TR><TD align=center><asp:GridView id="gvwErrMsg" runat="server" Width="700px" AutoGenerateColumns="False">
<RowStyle CssClass="grd_content"></RowStyle>
<Columns>
<asp:BoundField DataField="TransactionID" HeaderText="Transaction"></asp:BoundField>
<asp:BoundField DataField="Field" HeaderText="Field"></asp:BoundField>
<asp:BoundField DataField="No" HeaderText="No"></asp:BoundField>
<asp:BoundField DataField="Date" HeaderText="Date"></asp:BoundField>
<asp:BoundField DataField="BranchID" HeaderText="Branch"></asp:BoundField>
<asp:BoundField DataField="VoucherType" HeaderText="Voucher Type"></asp:BoundField>
<asp:BoundField DataField="Description" HeaderText="Description"></asp:BoundField>
<asp:BoundField DataField="YEAR" HeaderText="Year"></asp:BoundField>
</Columns>
<HeaderStyle CssClass="grd_head"></HeaderStyle>
<AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
</asp:GridView></TD></TR>

                                    </tbody>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel> 
                    </td>
                </tr>
                
                 <tr>
                    <TD colSpan="2" height="15"></TD>
                </tr>
                
                
            </table>
        </td>
    </tr>
    
    <tr>
        <td class="hiddencol">
            <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC> 
        </td>
    </tr>
</table>
</contenttemplate> 
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>

