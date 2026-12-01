<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="UserGroupRights.aspx.vb" Inherits="UserGroupRights" Title="Group Rights" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language="javascript" type="text/javascript">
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

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Scripts>
            <asp:ScriptReference Path="../js/UserGroupRights.js"></asp:ScriptReference>
        </Scripts>
    </asp:ScriptManager>

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hidgridfill" runat="server"></asp:HiddenField>
            <table class="bor_table" cellspacing="0" cellpadding="0" width="75%" align="center" bgcolor="#ebf3fb" border="0">
                <tbody>
                    <tr>
                        <td class="head" bgcolor="#3c7eae" colspan="2">Group Rights</td>
                    </tr>
                    <tr>
                        <td colspan="2" height="15"></td>
                    </tr>
                    <tr>
                        <td style="height: 19px" align="center">
                            <asp:Label ID="lbluser" runat="server" Text="Groups" CssClass="lbl"></asp:Label>
                            <asp:DropDownList ID="ddusers" runat="server" CssClass="txtbox" onchange="fnGridfill();"></asp:DropDownList><asp:Label ID="lblModule" runat="server" Text="Modules" CssClass="lbl"></asp:Label><asp:DropDownList ID="cboModules" runat="server" onchange="fnGridfill();" CssClass="txtbox"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="5"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <asp:Label ID="lblerrmsg" runat="server" Text="" CssClass="error_msg"></asp:Label></td>
                    </tr>
                    <tr>
                        <td colspan="2" height="15"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:DataGrid ID="DbGrid" runat="server" AllowSorting="True" AutoGenerateColumns="False" Width="90%" BackColor="#7BB4DE" BorderColor="#3C7EAE">
                                <Columns>
                                    <asp:TemplateColumn HeaderText="SNo.">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <span class="lbl">
                                                <%# Container.Itemindex+1 &"." %>
                                            </span>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Module Description">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="ModuleName" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "NAME") %>' CssClass="lbl" />

                                        </ItemTemplate>



                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>

                                    <asp:TemplateColumn HeaderText="Module Group">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="ModulesGroup" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "ModuleGroup") %>' CssClass="lbl" />

                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Module URL" Visible="false">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="moduleid" CssClass="lbl" runat="server" Visible="TRUE" Text='<%# DataBinder.Eval(Container.DataItem, "moduleid") %>' />
                                            <asp:Label ID="PrivilegeID" CssClass="lbl" runat="server" Visible="TRUE" Text='<%# DataBinder.Eval(Container.DataItem, "PrivilegeID") %>' />

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="New">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkaddAll" type="checkbox" onclick="SelectAllCheckboxes(this, 1);" />New
									
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkadd" Enabled="true" runat="server"></asp:CheckBox>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Update">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkupdAll" type="checkbox" onclick="SelectAllCheckboxes(this, 2);" />Update
									
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkupd" Enabled="true" runat="server"></asp:CheckBox>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Delete">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkdelAll" type="checkbox" onclick="SelectAllCheckboxes(this, 3);" />Delete
									
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkdel" Enabled="true" runat="server"></asp:CheckBox>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="View">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkviewAll" type="checkbox" onclick="SelectAllCheckboxes(this, 4);" />View
									
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkview" Enabled="true" runat="server"></asp:CheckBox>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="Report">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkreportAll" type="checkbox" onclick="SelectAllCheckboxes(this, 5);" />Report
									
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkReport" Enabled="true" runat="server"></asp:CheckBox>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="QtyOR">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkQtyORAll" type="checkbox" onclick="SelectAllCheckboxes(this, 6);" />QtyOR
									
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkQtyOR" Enabled="true" runat="server"></asp:CheckBox>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="RateOR">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkRateORAll" type="checkbox" onclick="SelectAllCheckboxes(this, 7);" />RateOR
									
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkRateOR" Enabled="true" runat="server"></asp:CheckBox>

                                        </ItemTemplate>

                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>
                                    <asp:TemplateColumn HeaderText="DateOR">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="chkDateORAll" type="checkbox" onclick="SelectAllCheckboxes(this, 8);" />DateOR
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkDateOR" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>

                                    <asp:TemplateColumn HeaderText="Approval">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
                                        <HeaderTemplate>
                                            <input id="ChkApproval" type="checkbox" onclick="SelectAllCheckboxes(this, 9);" />Approval
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkApproval" Enabled="true" runat="server"></asp:CheckBox>
                                        </ItemTemplate>
                                        <HeaderStyle CssClass="lbl_grid"></HeaderStyle>
                                    </asp:TemplateColumn>

                                      <asp:TemplateColumn HeaderText="Form Property">
                                        <ItemStyle HorizontalAlign="Left" Font-Italic="False" Font-Strikeout="False" Font-Underline="False" Font-Overline="False" Font-Bold="False"></ItemStyle>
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
                        <td style="height: 6px" colspan="2"></td>
                    </tr>
                    <tr>
                        <td style="height: 26px" align="center">
                            <asp:Button ID="btn_Add" OnClick="btn_Add_Click" runat="server" Text="Save" CssClass="btn" BorderWidth="1px"></asp:Button>&nbsp;
                            <asp:Button ID="btn_delete" OnClick="btn_delete_Click" runat="server" Text="Delete" CssClass="btn" BorderWidth="1px"></asp:Button>
                            <asp:Button ID="btn_clear" OnClick="btn_clear_Click" runat="server" Text="Clear" CssClass="btn" BorderWidth="1px"></asp:Button>
                            <asp:TextBox ID="txtmode" runat="server" Visible="False"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td colspan="2" height="15" align="center">
                            <asp:Label ID="lblErrormsg" runat="server" Text="" CssClass="error_msg"></asp:Label></td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />

</asp:Content>

