<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Item_Property_DDLE.aspx.vb" Inherits="Masters_Item_Property_DDLE" Title="Item Property Dropdown List Editor" %>

<%@ Register Src="../Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" TagName="usrctrl_GENAMDVC_RightsVer2" TagPrefix="uc2" %>
<%@ Register Src="../Usr_Ctrl/ItemPropertyDDLS.ascx" TagName="ItemPropertyDDLS" TagPrefix="uc1" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<script language='javascript' type='text/javascript' src= ></script>--%>
    <script language='javascript' type='text/javascript' src="../js/ideavalidation.js"></script>
    <script language='javascript' type='text/javascript' src="../js/GRID_ItemPropertyDDLS.js"></script>
    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
    <script language='javascript' type='text/javascript' src='../js/ItemPropertyDDLS.js?v=1'></script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/ItemPropertyDDLSService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="pnlItemProperty" runat="server" ChildrenAsTriggers="False" RenderMode="Inline" UpdateMode="Conditional">
        <ContentTemplate>
            <br />
            <table class="bor_table" cellspacing="0" cellpadding="0" width="600" align="center" border="0">
                <tbody>
                    <tr>
                        <td class="head" colspan="2">Item Property Dropdown List Editor</td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20">
                            <asp:HiddenField ID="hidreset" runat="server" OnValueChanged="hidreset_ValueChanged"></asp:HiddenField>
                            <asp:HiddenField ID="hidselect" runat="server" OnValueChanged="hidselect_ValueChanged"></asp:HiddenField>
                            <asp:HiddenField ID="hidpg" runat="server" OnValueChanged="hidselect_ValueChanged"></asp:HiddenField>
                            <asp:HiddenField ID="hidpid" runat="server" OnValueChanged="hidselect_ValueChanged"></asp:HiddenField>
                            <asp:HiddenField ID="hidselectprop" runat="server" OnValueChanged="hidselectprop_ValueChanged"></asp:HiddenField>
                             <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">Property Group</td>
                        <td>
                            <asp:UpdatePanel ID="pnlPropertyGroup" runat="server" UpdateMode="Conditional" RenderMode="Inline" ChildrenAsTriggers="False">
                                <ContentTemplate>
                                    <asp:DropDownList ID="cboPropertyGroup" runat="server" Width="200" CssClass="txtbox" TabIndex="1"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="5"></td>
                    </tr>
                    <tr>
                        <td class="lbl">Property Name</td>
                        <td>
                            <asp:UpdatePanel ID="pnlPropertyName" runat="server" UpdateMode="Conditional" RenderMode="Inline" ChildrenAsTriggers="False">
                                <ContentTemplate>
                                    <asp:DropDownList ID="cboPropertyName" runat="server" Width="200" CssClass="txtbox" TabIndex="2"></asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <uc1:ItemPropertyDDLS ID="FIRSTLEVEL" runat="server"></uc1:ItemPropertyDDLS>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <uc2:usrctrl_GENAMDVC_RightsVer2 ID="AMDVC" runat="server" EnableTheming="true" EnableViewState="true" Visible="true"></uc2:usrctrl_GENAMDVC_RightsVer2>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20"></td>
                    </tr>
                </tbody>
            </table>
            <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
