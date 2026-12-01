<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="AM_User_rights.aspx.vb" Inherits="Admin_User_Rights" Title="User Rights" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript">
        function SelectAllCheckboxes(chk, flag) {

            /*var oItem = spanChk.children;
            var theBox=oItem.item(0)*/
            xState = chk.checked;
            elm = document.aspnetForm.elements;
            for (i = 0; i < elm.length; i++) {
                if (flag == 1) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkadd") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
                if (flag == 2) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkupd") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }

                }
                if (flag == 3) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkdel") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }

                }
                if (flag == 4) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkview") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
                if (flag == 5) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkReport") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
                if (flag == 6) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkQtyOR") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
                if (flag == 7) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkRateOR") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
                if (flag == 8) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkDateOR") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
                if (flag == 9) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkApproval") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
                if (flag == 10) {
                    if (elm[i].type == "checkbox" && elm[i].id.indexOf("chkFormProperty") > -1) {
                        if (elm[i].checked != xState)
                            elm[i].checked = xState;
                    }
                }
            }

        }

        function fnFormatGrid() {
            var hidActiveCtrlColorReQ = document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
            if (hidActiveCtrlColorReQ.value == "1")
                fn_SetCtrlColors();

            //fnload(1);
        }
    </script>

    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
        <Scripts>
            <asp:ScriptReference Path="../js/ExecutiveRights.js?v=1.11"></asp:ScriptReference>
        </Scripts>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hidgridfill" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_memberid" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hid_moduleid" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidmember" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hidmodule" runat="server"></asp:HiddenField>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="90%" align="center"
                bgcolor="#ebf3fb" border="0">
                <tbody>
                    <tr>
                        <td class="head" bgcolor="#3c7eae" colspan="4">User Rights
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" height="20"></td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table cellspacing="0" cellpadding="0" width="700" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td class="lbl">Member List
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="updmember" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <usrctrl:SearchList ID="usrctrlExecutive" runat="server" MaxLength="50" UsrCtrlWidth="284" ValidateJsFn="fnmemberValidate();"
                                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnmemberSelected();" WebServiceName="SearchList"
                                                        WebFunctionName="GetMemberList" TextOnChangeJSFn="" UsrCtrlListWidth="284" TabIndex="1"></usrctrl:SearchList>
                                                    <%--<asp:DropDownList id="cboAvailableUsers" runat="server" CssClass="txtbox" onchange="fnGridfill();"></asp:DropDownList>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td class="lbl">Modules List
                                        </td>
                                        <td>
                                            <asp:UpdatePanel ID="updmodule" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <%--<asp:DropDownList id="cboModules" runat="server" CssClass="txtbox" onchange="fnGridfill();"></asp:DropDownList>--%>
                                                    <usrctrl:SearchList ID="usrctrlModule" runat="server" MaxLength="50" UsrCtrlWidth="284" ValidateJsFn="fnmemberValidate();"
                                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnmoduleSelected();" WebServiceName="SearchList"
                                                        WebFunctionName="GetmoduleList" TextOnChangeJSFn="" UsrCtrlListWidth="284" TabIndex="2"></usrctrl:SearchList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                     <tr>
                        <td colspan="4" height="10"></td>
                    </tr>
                    <%--<tr id="tr1" runat="server">
                        <td colspan="4" height="15"></td>
                    </tr>--%>
                    <tr id="tr2" runat="server" align="center">
                        <td>
                            <asp:Label ID="lblGroupMsg1" runat="server" ForeColor="#ff0000" Text="Member of this group  : " Font-Bold="true"></asp:Label>
                            
                        </td>
                        <td style="padding-left:5px;">
                            <asp:Label ID="lblGroupMsg2" runat="server" ForeColor="#003300" Font-Bold="true"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" height="15"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:DataGrid ID="DbGrid" runat="server" Width="90%" AutoGenerateColumns="False"
                                AllowSorting="True" BackColor="#7BB4DE" BorderColor="#3C7EAE">
                                <Columns>
                                    <asp:TemplateColumn HeaderText="SNo.">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <span class="lbl">
                                                <%# Container.Itemindex+1 &"." %>
                                            </span>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Module Description">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="ModuleName" runat="server" CssClass="lbl" Text='<%# DataBinder.Eval(Container.DataItem, "NAME") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Module Group">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="ModulesGroup" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ModuleGroup") %>'
                                                CssClass="lbl" />
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Module URL" Visible="false">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="moduleid" CssClass="lbl_grdcon" runat="server" Visible="TRUE" Text='<%# DataBinder.Eval(Container.DataItem, "moduleid") %>' />
                                            <asp:Label ID="PrivilegeID" CssClass="lbl_grdcon" runat="server" Visible="TRUE" Text='<%# DataBinder.Eval(Container.DataItem, "PrivilegeID") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="New">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkaddAll" type="checkbox" onclick="SelectAllCheckboxes(this, 1);" />New
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkadd" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Update">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkupdAll" type="checkbox" onclick="SelectAllCheckboxes(this, 2);" />Update
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkupd" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Delete">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkdelAll" type="checkbox" onclick="SelectAllCheckboxes(this, 3);" />Delete
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkdel" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="View">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkviewAll" type="checkbox" onclick="SelectAllCheckboxes(this, 4);" />View
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkview" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Report">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkreportAll" type="checkbox" onclick="SelectAllCheckboxes(this, 5);" />Report
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkReport" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="QtyOR">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkQtyORAll" type="checkbox" onclick="SelectAllCheckboxes(this, 6);" />QtyOR
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkQtyOR" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="RateOR">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkRateORAll" type="checkbox" onclick="SelectAllCheckboxes(this, 7);" />RateOR
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkRateOR" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="DateOR">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkDateORAll" type="checkbox" onclick="SelectAllCheckboxes(this, 8);" />DateOR
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDateOR" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Approval">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="ChkApproval" type="checkbox" onclick="SelectAllCheckboxes(this, 9);" />Approval
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproval" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Form Property">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False"
                                            Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="ChkFormProperty" type="checkbox" onclick="SelectAllCheckboxes(this, 10);" />Form Property
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkFormProperty" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                </Columns>
                            </asp:DataGrid>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 13px"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="4">
                            <asp:Button ID="btn_Add" runat="server" CssClass="btn" Text="Save" BorderWidth="1px" TabIndex="3"></asp:Button>
                            <asp:Button ID="btn_delete" runat="server" CssClass="btn" Text="Delete" BorderWidth="1px" TabIndex="4"></asp:Button>
                            <asp:Button ID="btn_clear" runat="server" CssClass="btn"
                                Text="Clear" BorderWidth="1px" TabIndex="5"></asp:Button>
                            <asp:TextBox ID="txtmode" runat="server" Visible="False" __designer:wfdid="w9"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td height="10" align="center">
                            <asp:Label ID="lblErrormsg" runat="server" CssClass="error_msg" Text=""></asp:Label>
                        </td>
                    </tr>
                    <%--<TR><TD align=center colSpan=2><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC> </TD></TR><TR><TD colSpan=2 height=20></TD></TR>--%>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
