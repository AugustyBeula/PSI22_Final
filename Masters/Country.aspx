<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Country.aspx.vb" Inherits="Masters_Country" title="Country"%>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC"	Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script language='javascript' type='text/javascript' src='../js/Country.js?v=1'></script>
<script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
<asp:ScriptManager id="ScriptManager1" runat="server"><services>
<asp:ServiceReference Path="~/webservice/CountryService.asmx"></asp:ServiceReference>
</services></asp:ScriptManager>
<br />
<asp:UpdatePanel id="UpdatePanel1" runat="server">
<contenttemplate>
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width=500 align=center border=0>
<TBODY>
<TR>
<TD class="head">Country</TD>
</TR>
<TR><TD height=20><INPUT id="hid_id" type=hidden runat="server" /></TD></TR>
<TR>
<TD>
<TABLE cellSpacing=0 cellPadding=0 width=500 border=0>
<TBODY>
<TR>
<TD class="lbl" width=100>Name</TD>
<TD width=300><asp:TextBox id="txtName" tabIndex=1 runat="server" CssClass="txtbox_name" MaxLength="50" Width="300"></asp:TextBox></TD>
<TD width="100"><DIV id="divActive"><asp:CheckBox id="chkActive" tabIndex=2 runat="server" CssClass="lblchkbox" Text="Active?" Visible="false"></asp:CheckBox></DIV></TD>
</TR>
<TR><TD colSpan=3 height=5></TD></TR>
<TR>
<TD class="lbl">Alias</TD>
<TD colSpan=2><asp:TextBox id="txtAlias" tabIndex=3 runat="server" CssClass="txtbox_name" MaxLength="5" Width="150"></asp:TextBox></TD>
</TR>
<TR><TD colSpan=3 height=5></TD></TR>
<TR>
<TD class="lbl">Currency</TD>
<TD colSpan=2><asp:DropDownList id="cboCurrencyID" tabIndex=4 runat="server" CssClass="txtbox" Width="155"></asp:DropDownList></TD>
</TR>
</TBODY>
</TABLE>
</TD>
</TR>
<TR><TD height=20></TD></TR>
<TR><TD align=center><usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC></TD></TR>
<TR><TD height=5></TD></TR>
</TBODY>
</TABLE>
</contenttemplate>
</asp:UpdatePanel>
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>
<br />
</asp:Content>

