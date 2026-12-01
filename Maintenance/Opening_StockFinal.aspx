<%@ Page Language="VB" MasterPageFile="~/General/transaction.master" AutoEventWireup="false"
    CodeFile="Opening_StockFinal.aspx.vb" Inherits="Maintenance_Opening_StockFinal" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/OpeningST.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="~/js/Openingstock_Final.js?V=1.4"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>
                <asp:ScriptReference Path="~/js/usrctrl.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="uplnMain" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="853" class="bor_table" align="center">
                    <tr>
                        <td class="head">
                            Opening Stock
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:UpdatePanel ID="pnlHidden" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidPackCount" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidUpdateMod" runat="Server"></asp:HiddenField>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="Hiddate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidMaxUomScale" runat="server" />
                            <asp:HiddenField ID="hidGridFormat" runat="server" />
                            <asp:HiddenField ID="hidStartFY" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSoQty" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSoPack" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSoScale" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPODetailID" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                            <asp:HiddenField ID="HidSerialGridClear" runat="Server"></asp:HiddenField>                            
                            <input id="hidOtherDelete" type="hidden" runat="server" />   
                              <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidChangeIndex" runat="server"></asp:HiddenField>
                                    <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txtdate" runat="server" Visible="False" ReadOnly="true"></asp:TextBox>
                                            </td>
                                            <td class="lbl">
                                                Branch
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddBranch" runat="server" Width="100" CssClass="txtbox" TabIndex="1">
                                                </asp:DropDownList>
                                            </td>
                                            <td class="lbl">
                                                Stock Point
                                            </td>
                                            <td>
                                                 <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                                    <ContentTemplate>
                                                <asp:DropDownList ID="ddOpenStock" runat="server" Width="150" CssClass="txtbox" TabIndex="2">
                                                </asp:DropDownList>
                                                                        </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                <asp:Button runat="server" Visible="false" ID="btnLoadList" Text="Load List" CssClass="btn"
                                                    OnClientClick="fn_ItemPopup();" TabIndex="3" />
                                            </td>
                                            <td>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20" colspan="6">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6" align="center">
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                <asp:Label ID="lblerr" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="6">
                                                <input id="Hi_PID" type="hidden" runat="server" /><asp:Label ID="lblErrMSg" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                  <%--  <tr>
                        <td height="15">
                        </td>
                    </tr>--%>
                    <tr>
                        <td>
                         <table cellspacing="0" cellpadding="0" width="900" border="0">
                                    <tbody>
                                        <tr>
                                            <td>
                                            
                            <asp:UpdatePanel ID="upnlOpeningSTNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HidAllowedSoQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSNOGridDisplayFlag" runat="Server"></asp:HiddenField>
                                     <asp:HiddenField id="hid_RowStatus" runat="server" />
                                    <asp:Panel ID="pnlOpeningSTSNo" runat="server" CssClass="serialno">
                                        <table id="tblgrdOpeningSTSNo" class="bor_table" cellspacing="0" cellpadding="0"
                                            width="300" border="0" align="right">
                                            <tbody>
                                                <tr>
                                                    <td class="head">
                                                        Serial No
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="20">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:GridView ID="grdOpeningSTSNo" runat="server" AutoGenerateColumns="False">
                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                            <Columns>
                                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="OpeningSTSerialID">
                                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="VoucherID" HeaderText="VoucherID">
                                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID">
                                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="ItemID" HeaderText="ItemID">
                                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="SerialNo">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="75" TabIndex="0"
                                                                            MaxLength="50"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Quantity">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                            TabIndex="0" MaxLength="9"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="HSerialID" HeaderText="HSerialID">
                                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD">
                                                                    <ItemStyle CssClass="pad_width"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="New">
                                                                    <ItemTemplate>
                                                                        <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" runat="server" Text="New" />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:CommandField ShowDeleteButton="true" HeaderText="Delete"></asp:CommandField>
                                                            </Columns>
                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="15">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table cellspacing="0" cellpadding="0" width="120" align="center" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td>
                                                                        <asp:Button ID="btnSave" runat="server" Width="55" CssClass="btn" Text="Add" OnClientClick="fnSnoAdd();">
                                                                        </asp:Button>
                                                                    </td>
                                                                    <td>
                                                                        <input id="btnClear" class="btn" onclick="fnSnoAddClear();" type="button" value="Clear"
                                                                            runat="server" width="55" />
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td height="10">
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            </td>
                                            </tr>
                                            </tbody>
                                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlOpeningSTSNOSummary" runat="server" UpdateMode="Conditional"
                                Visible="false">
                                <ContentTemplate>
                                    <asp:GridView ID="grdOpeningSTSNOSummary" AutoGenerateColumns="False" runat="server">
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                        <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:BoundField DataField="VoucherSerialID" HeaderText="OpeningSTSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherID" HeaderText="VoucherID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ItemID" HeaderText="ItemID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="HSerialID" HeaderText="HSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                        </Columns>
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" UpdateMode="conditional" runat="server">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
      
    </div>
      <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color> 
         <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />      
</asp:Content>
