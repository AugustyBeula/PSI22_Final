<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="AM_PropertyReGrouping.aspx.vb" Inherits="Admin_AM_PropertyReGrouping"
    Title="Property Re-Grouping" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='JavaScript' src='../js/PropertyReGrouping.js?v=1' type='text/javascript'></script>

    <script language='JavaScript' src='../js/ideavalidation.js' type='text/javascript'></script>

    <script language='JavaScript' src='../js/UsrCtrl.js' type='text/javascript'></script>

    <%--<asp:ScriptReference Path="../Js/ideavalidation.js">
<asp:ScriptReference Path="../Js/UsrCtrl.js">--%>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/PropertyReGroupingService.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="1253" align="center"
                border="0">
                <tbody>
                    <tr>
                        <td class="head">
                            Property Re-Grouping
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="HiddendrpPropertygroup" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HiddendrpPropertyValue" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidItem" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" align="center" border="0" style="width: 779px">
                                <tbody>
                                    <tr>
                                        <td class="lbl">
                                            Property Groups
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="cboPropertyGroups" TabIndex="1" runat="server" AutoPostBack="True"
                                                CssClass="txtbox">
                                            </asp:DropDownList>
                                        </td>
                                        <td class="lbl">
                                            Property
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="pnlProperties" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="cboProperty" runat="server" AutoPostBack="True" CssClass="txtbox"
                                                        TabIndex="2">
                                                        <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="cboPropertyGroups" EventName="SelectedIndexChanged">
                                                    </asp:AsyncPostBackTrigger>
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl">
                                            Property Value
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="pnlPropertyValues" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="cboPropertyValueFilter" runat="server" AutoPostBack="True"
                                                        CssClass="txtbox" TabIndex="3">
                                                        <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                                    </asp:AsyncPostBackTrigger>
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td style="height: 19px" align="center">
                                            <asp:Button ID="btnLoad" TabIndex="4" runat="Server" Width="60" OnClientClick="return bntLoad_Click();"
                                                CssClass="btn" Text="Load"></asp:Button>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="20">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="1200" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td style="width: 525px">
                                        </td>
                                        <!--left-->
                                        <td valign="top">
                                            <table cellspacing="0" cellpadding="0" width="575" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="lbl_pro_group" style="height: 11px">
                                                        <asp:UpdatePanel ID="upnlItemname" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:Label ID="lblItems" runat="server" Width="50px" Text="Items"></asp:Label>
                                                            Item Name
                                                            <asp:TextBox ID="txtItem" runat="server" AutoPostBack="true" CssClass="txtbox" onchange="fnItem();" 
                                                                TabIndex="5"></asp:TextBox>
                                                               <%-- <asp:UpdatePanel ID="UpnlItem" runat="server">
                                                                </asp:UpdatePanel>--%>
                                                                </ContentTemplate>
                                                                </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="5">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:UpdatePanel ID="pnlItems" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <asp:ListBox ID="lstItems" TabIndex="6" Width="570" runat="server" CssClass="listbox"
                                                                        SelectionMode="Multiple" __designer:wfdid="w1"></asp:ListBox>
                                                                </ContentTemplate>
                                                                <Triggers>
                                                                    <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
                                                                    <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
                                                                    <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                                                    </asp:AsyncPostBackTrigger>
                                                                    <asp:AsyncPostBackTrigger ControlID="cboPropertyValueFilter" EventName="SelectedIndexChanged">
                                                                    </asp:AsyncPostBackTrigger>
                                                                </Triggers>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                        <!--end left-->
                                        <!--middle-->
                                        <td valign="middle" align="center">
                                            <table cellspacing="0" cellpadding="0" width="50" align="center" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td>
                                                            <asp:ImageButton ID="btnLeft" TabIndex="7" OnClientClick="return fnbtnLeft_Click();"
                                                                OnClick="btnLeft_Click" runat="server" ImageUrl="../images/arrow.jpg"></asp:ImageButton>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="10">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:ImageButton ID="btnRight" TabIndex="8" OnClientClick="return fnbtnRight_Click();"
                                                                runat="server" ImageUrl="../images/arrow1.jpg"></asp:ImageButton>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                        <!--endmiddle-->
                                        <!--right-->
                                        <td>
                                            <table cellspacing="0" cellpadding="0" width="575" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="lbl_pro_group">
                                                            <asp:Label ID="lblSelectedItems" runat="server" Text="Selected Items"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td height="5">
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:UpdatePanel ID="pnlSelectedItems" runat="server" UpdateMode="Conditional">
                                                                <ContentTemplate>
                                                                    <asp:ListBox ID="lstSelectedItems" runat="server" Width="570" CssClass="listbox"
                                                                        SelectionMode="Multiple" TabIndex="9"></asp:ListBox>
                                                                </ContentTemplate>
                                                                <Triggers>
                                                                    <asp:AsyncPostBackTrigger ControlID="btnLeft" EventName="Click"></asp:AsyncPostBackTrigger>
                                                                    <asp:AsyncPostBackTrigger ControlID="btnRight" EventName="Click"></asp:AsyncPostBackTrigger>
                                                                    <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                                                    </asp:AsyncPostBackTrigger>
                                                                    <asp:AsyncPostBackTrigger ControlID="cboPropertyValueFilter" EventName="SelectedIndexChanged">
                                                                    </asp:AsyncPostBackTrigger>
                                                                </Triggers>
                                                            </asp:UpdatePanel>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                        <!--end right-->
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="750" border="0">
                                <tbody>
                                    <tr>
                                        <td class="lbl" width="145">
                                            <asp:Label ID="lblPropertyValue" runat="server" Text="New Property Value"></asp:Label>
                                        </td>
                                        <td width="605">
                                            <asp:UpdatePanel ID="pnlPropertyValue" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <asp:DropDownList ID="cboPropertyValue" TabIndex="10" runat="server" CssClass="txtbox"
                                                        Width="274" __designer:wfdid="w1">
                                                        <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="cboProperty" EventName="SelectedIndexChanged">
                                                    </asp:AsyncPostBackTrigger>
                                                    <asp:AsyncPostBackTrigger ControlID="cboPropertyValueFilter" EventName="SelectedIndexChanged">
                                                    </asp:AsyncPostBackTrigger>
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:UpdateProgress ID="udpMsg" runat="server">
                                        <ProgressTemplate>
                                            <img src="../images/Progress.gif" />&nbsp;
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                        </td>
                    </tr>
                    <tr>
                        <td class="hiddencol" align="center">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="0" cellpadding="0" width="120" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnUpdate" TabIndex="11" runat="server" CssClass="btn" Text="Update"
                                                OnClientClick="return btnUpdate_Click();" Width="55"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button ID="btnUpdateReset" TabIndex="12" runat="server" CssClass="btn" Text="Reset"
                                                Width="55" onClientlick="return btnUpdateReset_Click();"></asp:Button>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label ID="lblErrorMsg" runat="server" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
