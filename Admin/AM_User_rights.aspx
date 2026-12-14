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

    <style type="text/css">
        /* ── Modern redesign for User Rights (same look as Group Rights) (layout only; all controls/IDs unchanged) ── */
        .ugr-page { max-width:1280px; margin:0 auto; padding:4px 18px 24px; font-family:'Segoe UI',system-ui,-apple-system,sans-serif; color-scheme:light; }
        .ugr-header { display:flex; align-items:center; gap:12px; padding:16px 20px; margin-bottom:16px; border-radius:16px; color:#fff;
                      background:linear-gradient(135deg,#1d4ed8 0%,#2563eb 45%,#3b82f6 100%); box-shadow:0 10px 26px rgba(37,99,235,.25); }
        .ugr-header__ico { width:38px; height:38px; border-radius:10px; background:rgba(255,255,255,.18); display:flex; align-items:center; justify-content:center; font-size:18px; flex-shrink:0; }
        .ugr-header__title { font-size:17px; font-weight:700; line-height:1.2; }
        .ugr-header__sub { font-size:12px; opacity:.85; }
        .ugr-card { background:#fff; border:1px solid #e5e7eb; border-radius:14px; box-shadow:0 6px 20px rgba(2,6,23,.07); margin-bottom:16px; overflow:hidden; }
        .ugr-card__hd { display:flex; align-items:center; gap:8px; padding:10px 16px; font-size:12px; font-weight:700; letter-spacing:.04em; text-transform:uppercase; color:#fff;
                        background:linear-gradient(90deg,#2563eb,#60a5fa); }
        .ugr-dot { width:6px; height:6px; border-radius:50%; background:#fff; display:inline-block; }
        .ugr-filter { display:flex; flex-wrap:wrap; gap:16px 28px; padding:18px 20px 8px; }
        .ugr-filter__item { display:flex; align-items:center; gap:10px; }
        .ugr-filter__item .lbl { font-size:13px; font-weight:600; color:#334155; white-space:nowrap; }
        html body .ugr-page .ugr-filter select { min-width:240px; height:36px !important; padding:0 10px !important; border:1.5px solid #cbd5e1 !important; border-radius:8px !important;
                        background:#fff !important; color:#0f172a !important; font-size:13px !important; }
        html body .ugr-page .ugr-filter select:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        .ugr-msg { text-align:center; padding:0 16px 10px; }
        .ugr-msg .error_msg:empty, .error_msg:empty, .alert_msg:empty, .msg_Green:empty { display:none !important; }

        /* Rights grid: scrolls inside the card with a sticky header row */
        .ugr-gridwrap { max-height:calc(100vh - 330px); min-height:200px; overflow:auto; }
        html body .ugr-gridwrap table[id$="DbGrid"] { width:100% !important; border-collapse:separate !important; border-spacing:0; background:#fff !important; border:0 !important; font-size:13px; }
        html body .ugr-gridwrap table[id$="DbGrid"] tr:first-child td { position:sticky; top:0; z-index:2; background:#eff6ff !important; color:#1e3a8a !important;
                        font-weight:700; font-size:12px; padding:8px 6px; border-bottom:1px solid #bfdbfe !important; white-space:normal; vertical-align:middle; }
        html body .ugr-gridwrap table[id$="DbGrid"] tr:first-child td input[type="checkbox"] { margin-right:4px; vertical-align:middle; }
        html body .ugr-gridwrap table[id$="DbGrid"] tr td { background:#fff !important; padding:6px 8px; border:0 !important; border-bottom:1px solid #eef2f7 !important; color:#0f172a; }
        html body .ugr-gridwrap table[id$="DbGrid"] tr:nth-child(even) td { background:#f8fafc !important; }
        html body .ugr-gridwrap table[id$="DbGrid"] tr:not(:first-child):hover td { background:#eff6ff !important; }
        html body .ugr-gridwrap table[id$="DbGrid"] .lbl { color:#0f172a !important; font-size:13px; }
        html body .ugr-gridwrap table[id$="DbGrid"] input[type="checkbox"] { width:15px; height:15px; accent-color:#2563eb; cursor:pointer; }

        /* Save / Delete / Clear */
        .ugr-actions { display:flex; justify-content:center; gap:10px; padding:14px 16px; border-top:1px solid #e5e7eb; background:#f8fafc; }
        html body .ugr-page input.ugr-btn { min-width:96px; height:34px; padding:0 18px; border:none !important; border-radius:8px; color:#fff !important; font-size:13px; font-weight:600; cursor:pointer;
                        background-image:none !important; transition:opacity .15s, box-shadow .15s; }
        html body .ugr-page input.ugr-btn:hover { opacity:.92; box-shadow:0 6px 16px rgba(2,6,23,.18); }
        html body .ugr-page input.ugr-btn--save { background:#16a34a !important; }
        html body .ugr-page input.ugr-btn--del { background:#dc2626 !important; }
        html body .ugr-page input.ugr-btn--clear { background:#64748b !important; }
    </style>
    <style type="text/css">
        /* User Rights extras: search lists in the Selection card must not be clipped */
        .ugr-card--sel { overflow:visible; position:relative; z-index:20; }
        .ugr-card--sel .ugr-card__hd { border-radius:14px 14px 0 0; }
        .ugr-filter__item table { width:auto !important; }
        html body .ugr-page .ugr-filter input[type="text"] { width:284px !important; height:36px !important; padding:0 10px !important; border:1.5px solid #cbd5e1 !important;
            border-radius:8px !important; background:#fff !important; color:#0f172a !important; font-size:13px !important; box-sizing:border-box; }
        html body .ugr-page .ugr-filter input[type="text"]:focus { border-color:#2563eb !important; box-shadow:0 0 0 3px rgba(37,99,235,.15) !important; outline:none; }
        .ugr-filter__item select, .ugr-filter__item [id$="lstSearch"] { z-index:60; }
        /* Search drop-down list (ListBox lstitems): undo the one-line select rule, show as a proper floating list */
        html body .ugr-page .ugr-filter select[id$="lstitems"] { width:284px !important; min-width:284px; height:170px !important; padding:4px 0 !important; margin-top:4px;
            border:1.5px solid #93c5fd !important; border-radius:8px !important; background:#fff !important; color:#0f172a !important; font-size:13px !important;
            box-shadow:0 12px 28px rgba(2,6,23,.18) !important; box-sizing:border-box; overflow-y:auto; }
        html body .ugr-page .ugr-filter select[id$="lstitems"] option { padding:5px 10px; }
        html body .ugr-page .ugr-filter select[id$="lstitems"] option:checked { background:#2563eb linear-gradient(0deg,#2563eb,#2563eb); color:#fff; }
        .ugr-groupmsg { width:auto !important; margin:0 auto 8px !important; }
        .ugr-groupmsg td { padding:2px 4px; font-size:13px; }
    </style>    <br />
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
            <div class="ugr-page">
                <div class="ugr-header">
                    <div class="ugr-header__ico">&#128100;</div>
                    <div>
                        <div class="ugr-header__title">User Rights</div>
                        <div class="ugr-header__sub">Admin / Rights for each user, module-wise</div>
                    </div>
                </div>

                <div class="ugr-card ugr-card--sel">
                    <div class="ugr-card__hd"><span class="ugr-dot"></span>Selection</div>
                    <div class="ugr-filter">
                                        <div class="ugr-filter__item">
                                        <span class="lbl">Member List</span>
                                            <asp:UpdatePanel ID="updmember" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <usrctrl:SearchList ID="usrctrlExecutive" runat="server" MaxLength="50" UsrCtrlWidth="284" ValidateJsFn="fnmemberValidate();"
                                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnmemberSelected();" WebServiceName="SearchList"
                                                        WebFunctionName="GetMemberList" TextOnChangeJSFn="" UsrCtrlListWidth="284" TabIndex="1"></usrctrl:SearchList>
                                                    <%--<asp:DropDownList id="cboAvailableUsers" runat="server" CssClass="txtbox" onchange="fnGridfill();"></asp:DropDownList>--%>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                        <div class="ugr-filter__item">
                                        <span class="lbl">Modules List</span>
                                            <asp:UpdatePanel ID="updmodule" runat="server" UpdateMode="Conditional">
                                                <ContentTemplate>
                                                    <%--<asp:DropDownList id="cboModules" runat="server" CssClass="txtbox" onchange="fnGridfill();"></asp:DropDownList>--%>
                                                    <usrctrl:SearchList ID="usrctrlModule" runat="server" MaxLength="50" UsrCtrlWidth="284" ValidateJsFn="fnmemberValidate();"
                                                        ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnmoduleSelected();" WebServiceName="SearchList"
                                                        WebFunctionName="GetmoduleList" TextOnChangeJSFn="" UsrCtrlListWidth="284" TabIndex="2"></usrctrl:SearchList>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                    </div>
                    <%--<tr id="tr1" runat="server">
                        <td colspan="4" height="15"></td>
                    </tr>--%>
                    <table class="ugr-groupmsg" cellspacing="0" cellpadding="0" border="0">
                    <tr id="tr2" runat="server" align="center">
                        <td>
                            <asp:Label ID="lblGroupMsg1" runat="server" ForeColor="#ff0000" Text="Member of this group  : " Font-Bold="true"></asp:Label>

                        </td>
                        <td style="padding-left:5px;">
                            <asp:Label ID="lblGroupMsg2" runat="server" ForeColor="#003300" Font-Bold="true"></asp:Label>
                        </td>
                    </tr>
                    </table>
                    <div class="ugr-msg"><asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg" Text=""></asp:Label></div>
                </div>

                <div class="ugr-card">
                    <div class="ugr-card__hd"><span class="ugr-dot"></span>Module Rights</div>
                    <div class="ugr-gridwrap">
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
                    </div>
                    <div class="ugr-actions">
                            <asp:Button ID="btn_Add" runat="server" CssClass="btn ugr-btn ugr-btn--save" Text="Save" BorderWidth="1px" TabIndex="3"></asp:Button>
                            <asp:Button ID="btn_delete" runat="server" CssClass="btn ugr-btn ugr-btn--del" Text="Delete" BorderWidth="1px" TabIndex="4"></asp:Button>
                            <asp:Button ID="btn_clear" runat="server" CssClass="btn ugr-btn ugr-btn--clear"
                                Text="Clear" BorderWidth="1px" TabIndex="5"></asp:Button>
                            <asp:TextBox ID="txtmode" runat="server" Visible="False" __designer:wfdid="w9"></asp:TextBox>
                    </div>
                    <div class="ugr-msg"><asp:Label ID="lblErrormsg" runat="server" CssClass="error_msg" Text=""></asp:Label></div>
                    <%--<TR><TD align=center colSpan=2><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC> </TD></TR><TR><TD colSpan=2 height=20></TD></TR>--%>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
