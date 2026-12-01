<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Executives_Target.aspx.vb" Inherits="Maintenance_TN_Executives_Target" Title="Executives Target" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language="javascript" src="../js/ideavalidation.js"></script>
    <script language="javascript" src="../js/UsrCtrl.js"></script>
    <script language="javascript" src="../js/Executives_Target.js?v=1"></script>
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/SearchList.asmx" />
                <asp:ServiceReference Path="~/webservice/ExecutivesTarget_Service.asmx" />
            </Services>
        </asp:ScriptManager>

        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table class="bor_table" cellspacing="0" cellpadding="0" width="900" align="center" border="0">
                    <tbody>
                        <tr>
                            <td class="head">Executives Target</td>
                        </tr>
                        <tr>
                            <td height="15">
                                <asp:HiddenField ID="hid_TargetID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_ExecutiveID" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidId" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_Clear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_FinYear" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hid_ExeDetails" runat="server"></asp:HiddenField>
                            </td>
                        </tr>
                        <!--top-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                    <tbody>
                                        <tr>
                                            <!--left-->
                                            <td valign="top" width="450">
                                                <table cellspacing="0" cellpadding="0" width="450" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td colspan="4" height="5"></td>
                                                        </tr>
                                                        <tr>
                                                            <td class="lbl" width="105">Executive</td>
                                                            <td colspan="3">
                                                                <table cellspacing="0" cellpadding="0" width="345" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td width="283">
                                                                                <asp:UpdatePanel ID="UplExeName" runat="server" UpdateMode="conditional">
                                                                                    <ContentTemplate>
                                                                                        <usrctrl:SearchList ID="usrctrlExecutive" TabIndex="3" runat="server" MaxLength="50" UsrCtrlListWidth="275" WebFunctionName="fnAllBranchExecutives" WebServiceName="SearchList" ItemSelectedJsFn="fnSelectedItem()" DelayTime="250" ListHeight="170" UsrCtrlWidth="275"></usrctrl:SearchList>
                                                                                    </ContentTemplate>
                                                                                </asp:UpdatePanel>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <!--end left-->
                                            <!--right-->
                                            <td valign="top" width="450">
                                                <table cellspacing="0" cellpadding="0" width="450" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td class="lbl" width="109">Fin.Year</td>
                                                            <td>
                                                                <asp:DropDownList ID="cboFinYear" runat="server" TabIndex="4" Width="105" CssClass="txtbox"></asp:DropDownList>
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
                        <!--end top-->
                        <!--middle-->
                        <tr>
                            <td>
                                <table cellspacing="0" cellpadding="0" width="900" border="0">
                                    <tbody>
                                        <tr>
                                            <td height="20"></td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:UpdatePanel ID="UplgvwExeTarget" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:GridView ID="gvwExecutivesTarget" runat="server" TabIndex="5" AutoGenerateColumns="False" Width="400">
                                                            <RowStyle CssClass="grd_content"></RowStyle>
                                                            <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                            <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                            <Columns>
                                                                <asp:BoundField DataField="Month" HeaderText="Month">
                                                                    <ItemStyle CssClass="label_rht"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:BoundField DataField="TargetID" HeaderText="TargetID">
                                                                    <FooterStyle CssClass="hiddencol"></FooterStyle>
                                                                    <HeaderStyle CssClass="hiddencol"></HeaderStyle>
                                                                    <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                                </asp:BoundField>
                                                                <asp:TemplateField HeaderText="Target" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:TextBox ID="txtTarget" runat="server" TabIndex="6" onkeypress="return PrecessKeyDecimal(this,event);" CssClass="txtbox" Width="120" MaxLength="14"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="20"></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!--endmiddle-->
                        <!--bottom-->
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <tr>
                            <td align="center">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td height="20"></td>
                        </tr>
                        <!--end bottom-->
                    </tbody>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>

