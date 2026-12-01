<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="Item_Pricing_Final.aspx.vb" Inherits="Maintenance_Item_Pricing_Final" Title="Item Pricing" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/MasterGrid_ITEMA.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/itemPricing_Final.js?v=1.2"></script>
    <script language='javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' src="../js/calendar.js"></script>
    <script language='javascript' src="../js/calendar-en.js"></script>
    <script language='javascript' src="../js/calendar-setup.js"></script>
    <script language='javascript' src="../js/Usrctrl.js"></script>
    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/itempricingservice.asmx"></asp:ServiceReference>
            <asp:ServiceReference Path="../webservice/SearchList.asmx" />
        </Services>
        <Scripts>
        </Scripts>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="85%" align="center" bgcolor="#ebf3fb" border="0">
                <tbody>
                    <%--Dhanam-04-Jan-2011--%>
                    <%--Start--%>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="lblhead" runat="server" class="head" Text="Item Pricing-Branch" Width="100%" ForeColor="White">
                            </asp:Label>
                        </td>
                    </tr>
                    <%--End--%>
                    <%--Dhanam-04-Jan-2011--%>
                    <tr>
                        <td height="20">
                            <input id="hidDate" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidChangeIndex" runat="server"></asp:HiddenField>
                            <input id="hidbranchid" type="hidden" runat="server" />
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hiddiv" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidPurRate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSaleRate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidStockRate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidPurRateval" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidSalRateval" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidStockRateval" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidBranchCommon" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDateOver" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_GridDate" runat="Server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="80%" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td class="lbl" width="20%">Select Date</td>
                                        <td width="20%">
                                            <asp:UpdatePanel ID="UpdatePanelDate" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtreqdt" TabIndex="1" runat="server" CssClass="txtbox_disable" BorderWidth="1px" MaxLength="50" Width="81px"></asp:TextBox>&nbsp;</td>
                                                            <td style="padding-bottom: 20px;">
                                                                <div style="position: absolute" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" tabindex="2" type="reset" causesvalidation="false">...</button></div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td align="right">
                                            <asp:Label ID="lbl_Branch" class="lbl" runat="server" Text="Branch"></asp:Label></td>
                                        <td>
                                            <asp:DropDownList ID="ddpBranch" TabIndex="3" runat="server" CssClass="txtbox"></asp:DropDownList>
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td height="20"></td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="updatepanelgrid" runat="server">
                                <ContentTemplate>
                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--Part Number Panel-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                        <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                            <tr>
                                                <td class="head">Available New Part Number</td>
                                            </tr>
                                            <tr>
                                                <td height="20">
                                                    <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidStockFlag" runat="Server" Value="0"></asp:HiddenField>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                        <tr>
                                                            <td width="395" align="center">
                                                                <asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20">
                                                                <asp:UpdateProgress ID="udpMsg" runat="server">
                                                                    <ProgressTemplate>
                                                                        <span class="error_msg">Inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                                                                    </ProgressTemplate>
                                                                </asp:UpdateProgress>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="395" align="center">
                                                                <asp:Label ID="lblItemStock" runat="server" CssClass="msg_Green"></asp:Label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="170">
                                                                    <tr>
                                                                        <td>
                                                                            <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK" runat="Server" style="width: 80px;" tabindex="32" /></td>
                                                                        <td>
                                                                            <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel" runat="Server" style="width: 80px;" tabindex="33" /></td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20"></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--Part Number Panel-->
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

