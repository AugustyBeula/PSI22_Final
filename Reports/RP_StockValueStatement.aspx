<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="RP_StockValueStatement.aspx.vb" Inherits="Reports_RP_StockValueStatement" Title="" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='JavaScript' src="../js/RP_StockValueStatement.js" type='text/javascript'></script>
    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>
    <br />
    <asp:ScriptManager ID="SM_OpeningStock" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="900" class="bor_table" align="center">
        <tr>
            <td class="head">
                <asp:Label ID="lblTitle" runat="Server"></asp:Label></td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="Hid_postback" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <td width="450">
                            <table border="0" cellpadding="0" cellspacing="0" width="520">
                                <tr>
                                    <td width="10"></td>
                                    <td class="lbl">Branch</td>
                                    <td>
                                        <asp:DropDownList ID="cboBranch" TabIndex="1" runat="server" onchange="fnbranch();" CssClass="txtbox" Width="180"></asp:DropDownList></td>
                                    <td class="lbl">Stock Point</td>
                                    <td>
                                        <asp:UpdatePanel ID="upl_StockPoint" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="cboStockPoint" TabIndex="2" runat="server" onchange="fnstockpoint();" CssClass="txtbox" Width="195"></asp:DropDownList>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="cboBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="20"></td>
                        <td width="360">
                            <table border="0" cellpadding="0" cellspacing="0" width="360">
                                <tr>
                                    <td class="lbl" width="10">Qty</td>
                                    <td>
                                        <asp:UpdatePanel ID="upl_Qty" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="cboQty" TabIndex="3" runat="server" CssClass="txtbox" Width="80">
                                                    <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                                    <asp:ListItem Value="1">=0</asp:ListItem>
                                                    <asp:ListItem Value="2"><>0</asp:ListItem>
                                                    <asp:ListItem Value="3">>0</asp:ListItem>
                                                    <asp:ListItem Value="4"><0</asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td width="10"></td>
                                    <td class="lbl">Status</td>
                                    <td>
                                        <asp:UpdatePanel ID="upl_ItemStatus" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="cboIsActive" TabIndex="4" runat="server" CssClass="txtbox" Width="80">
                                                    <asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
                                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                                    <asp:ListItem Value="0">InActive</asp:ListItem>
                                                </asp:DropDownList>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>

                                    <td>
                                        <div id="divDate" runat="server">
                                            <table border="0" cellpadding="0" cellspacing="0" width="150">
                                                <tr>
                                                    <td class="lbl">Date</td>
                                                    <td>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                     <input id="txtDtAsOn" class="txtbox_date" tabindex="4" readonly type="text" name="text" runat="server" width="90px" />
                                                                </td>
                                                                <td>
<button id="btnDtAsOn" class="btn" tabindex="5" onclick="return btnDt_onclick()" type="reset" causesvalidation="false">...</button>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                       
                                                        
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </td>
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
        <tr>
            <td>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="center" border="0">
                    <tbody>
                        <tr>
                            <td bgcolor="#9dc7f6" height="10"></td>
                        </tr>
                        <tr>
                            <td align="center" colspan="6">
                                <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="420" align="center" border="0">
                    <tbody>
                        <tr>
                            <td colspan="3" height="5"></td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td></td>
                        </tr>
                        <tr>
                            <td width="10"></td>
                            <td class="lbl">Order By</td>
                            <td>
                                <asp:RadioButton ID="optPartNumber" TabIndex="13" runat="server" CssClass="lbl_chk" GroupName="optOrderBy" Text="Part Number"></asp:RadioButton>
                                <asp:RadioButton ID="optName" runat="server" CssClass="lbl_chk" GroupName="optOrderBy" Text="Name" TabIndex="14"></asp:RadioButton>
                            </td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td style="padding-left: 10px">
                                <asp:UpdatePanel ID="upl_RepType" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:RadioButton ID="optConsolidated" TabIndex="15" runat="server" CssClass="lbl_chk" GroupName="optReport" Text="Consolidated"></asp:RadioButton>
                                        <asp:RadioButton ID="optDetailed" runat="server" CssClass="lbl_chk" GroupName="optReport" Text="Detailed" TabIndex="16"></asp:RadioButton>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="cboBranch" EventName="SelectedIndexChanged"></asp:AsyncPostBackTrigger>
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3" height="10"></td>
                            <td width="1" bgcolor="#3c7eae"></td>
                            <td></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="6" height="15"></td>
        </tr>
        <tr>
            <td align="center" colspan="6">
                <table cellspacing="0" cellpadding="0" width="130" border="0">
                    <tbody>
                        <tr>
                            <td>
                                <asp:Button ID="btnSearch" TabIndex="15" OnClientClick="return fnDtValidate();" runat="server" CssClass="btn" Width="60" Text="Search"></asp:Button></td>
                            <td>
                                <asp:Button ID="btnClear" TabIndex="16" runat="server" CssClass="btn" Width="60" Text="Clear"></asp:Button></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center" colspan="6">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table cellspacing="0" cellpadding="0" width="853" border="0">
                    <tbody>
                        <tr>
                            <td width="50"></td>
                            <td>
                                <CR:CrystalReportViewer ID="Stock" runat="server" HyperlinkTarget="_blank" AutoDataBind="true" EnableDrillDown="False" HasDrillUpButton="False" HasSearchButton="False" HasToggleGroupTreeButton="False" ToolPanelView="None"></CR:CrystalReportViewer>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
    </table>
    <br />
</asp:Content>
