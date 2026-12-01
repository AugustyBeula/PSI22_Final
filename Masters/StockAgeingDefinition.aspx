<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="StockAgeingDefinition.aspx.vb" Inherits="Masters_StockAgeingDefinition" Title="Ageing Definition - Stock" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='JavaScript' src="../js/StockAgeingDefinition.js?v=1" type='text/javascript'></script>

    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/StockAgeingDefinition.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="600" align="center" class="bor_table">
                <tbody>
                    <tr>
                        <td class="head">
                            Ageing Definition - Stock
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <input id="hidid" type="hidden" runat="server" />
                            <asp:HiddenField ID="hid_TypeID" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_TypeVal" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_SessClear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidPostbackSave" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_Setfocus" runat="server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="500" border="0">
                                <tbody>
                                    <tr>
                                        <td align="left" class="lbl" width="125">
                                            Name
                                        </td>
                                        <td width="375">
                                            <asp:TextBox ID="txtName" TabIndex="1" runat="server" Width="300" MaxLength="50"
                                                CssClass="txtbox_name"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" height="5">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="lbl" width="125">
                                            Default Start
                                        </td>
                                        <td width="375">
                                            <asp:TextBox ID="txtdefaultstart" TabIndex="2" runat="server" Enabled="false" Width="100"
                                                onkeypress="return PrecessKeyDecimal(this,event)" onblur="return fnGridvalidate(this);"
                                                MaxLength="50" CssClass="txtbox_name">0</asp:TextBox>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlHeaderPricelist" runat="server" HorizontalAlign="center" CssClass="ScrollGrid_header"
                                        >
                                       <%-- ScrollBars="auto" BorderStyle="none" Width="500px" Height="200px"--%>
                                        <asp:GridView ID="gvwAgentCommission" runat="server" AutoGenerateColumns="False"
                                            ShowHeader="true" AllowSorting="True" Width="500px">
                                            <RowStyle CssClass="grd_content"></RowStyle>
                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:BoundField DataField="RowID" HeaderStyle-CssClass="hiddencol">
                                                    <ItemStyle CssClass="hiddencol" />
                                                </asp:BoundField>
                                                <asp:BoundField DataField="StartPeriod" HeaderText="Start Period" HeaderStyle-Width="100">
                                                    <ItemStyle CssClass="pad_width" Width="100" HorizontalAlign="center"></ItemStyle>
                                                </asp:BoundField>
                                                <asp:TemplateField HeaderText="End Period" HeaderStyle-Width="100">
                                                    <ItemStyle CssClass="pad_width" Width="100" HorizontalAlign="center"></ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtEndPeriod" runat="server" Style="text-align: right" CssClass="txtbox"
                                                            Width="90" onkeypress="return PrecessKeyNumeric(this,event)" onblur="return fnGridvalidate(this);"
                                                            MaxLength="4" TabIndex="3" onChange="fnSetFocus()" AutoPostBack="false"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Description" HeaderStyle-Width="200">
                                                    <ItemStyle CssClass="pad_width" Width="200" HorizontalAlign="center"></ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtDesc" Enabled="false" runat="server" Style="text-align: left"
                                                            CssClass="txtbox" Width="190" MaxLength="50" TabIndex="6"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:CommandField DeleteText="Delete" ShowDeleteButton="True" HeaderStyle-Width="80">
                                                </asp:CommandField>
                                            </Columns>
                                        </asp:GridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="uplAMDVC" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                      <tr>
                        <td height="10">
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
