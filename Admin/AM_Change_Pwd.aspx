<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="AM_Change_Pwd.aspx.vb" Inherits="Admin_User_Registration" title="User Registration" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<asp:ScriptManager id="ScriptManager1" runat="server">
<services>
<asp:ServiceReference Path="../WebService/ChangePwdService.asmx"></asp:ServiceReference>
</services>
<scripts>
<asp:ScriptReference Path="../Js/ChangePwd.js"></asp:ScriptReference>
<asp:ScriptReference Path="../Js/ideavalidation.js"></asp:ScriptReference>
<asp:ScriptReference Path="../Js/UsrCtrl.js"></asp:ScriptReference>
</scripts>
</asp:ScriptManager>
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<contenttemplate>
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width=500 align=center border=0><TBODY><TR><TD class="head">Change Password</TD></TR><TR><TD height=20><INPUT id="hid_pwd" type=hidden runat="server" /> <INPUT id="hid_IsSupervisor" type=hidden runat="server" /> </TD></TR><TR><TD><TABLE cellSpacing=0 cellPadding=0 width=500 align=center border=0><TBODY><TR><TD class="lbl"><asp:Label id="lblUsers" runat="server" Text="User"></asp:Label></TD><TD><usrctrl:SearchList id="txtAvailableUsers" tabIndex=1 runat="server" UsrCtrlListWidth="275" WebFunctionName="GetAvailableUser" WebServiceName="ChangePwdService" ItemSelectedJsFn="fnUserselected();" DelayTime="250" ListHeight="170" UsrCtrlWidth="200" MaxLength="50"></usrctrl:SearchList> <%--<asp:DropDownList id="cboAvailableUsers" tabIndex=1 runat="server" CssClass="txtbox"></asp:DropDownList>--%></TD></TR><TR><TD colSpan=2 height=5></TD></TR><TR><TD class="lbl">User Name</TD><TD><asp:TextBox id="txtUserName" tabIndex=2 runat="server" cssclass="txtbox" width="200"></asp:TextBox></TD></TR><TR><TD colSpan=2 height=5></TD></TR><TR><TD class="lbl">Password</TD><TD><asp:TextBox id="txtPassword" tabIndex=3 runat="server" MaxLength="50" TextMode="Password" CssClass="txtbox" width="200"></asp:TextBox></TD></TR><TR><TD colSpan=2 height=5></TD></TR>
<TR>
<TD class="lbl">Confirm Password</TD>
<TD><asp:TextBox id="txtConfirmPassword" MaxLength="50" tabIndex=4 runat="server" TextMode="Password" CssClass="txtbox"  width="200"></asp:TextBox>
</TD></TR><TR><TD colSpan=2 height=15></TD></TR></TBODY></TABLE></TD></TR><TR><TD align=center><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC></TD></TR></TBODY></TABLE>
</contenttemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>

