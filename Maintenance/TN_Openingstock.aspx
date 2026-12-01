<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_Openingstock.aspx.vb" Inherits="Opening_stock" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGridVer10.ascx"%>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer1.1.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />

    <div >

        <asp:ScriptManager ID="ScriptManager1" runat="server">
            <services>
<asp:ServiceReference Path="~/webservice/OpeningST.asmx"></asp:ServiceReference>
</services>
            <scripts>
            
<asp:ScriptReference Path="~/js/Openingstock.js"></asp:ScriptReference>
<asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>
<asp:ScriptReference Path="~/js/usrctrl.js"></asp:ScriptReference>
</scripts>
        </asp:ScriptManager>
        <table border="0" cellpadding="0" cellspacing="0" width="90%" bgcolor="EBF3FB" class="bor_table" align="center">
        <tr><td class="head" bgcolor="#3C7EAE">Opening Stock</td></tr>
        <tr>  <asp:HiddenField id="hidGridFill" runat="server"></asp:HiddenField>
          <asp:HiddenField id="hidyear" runat="server"></asp:HiddenField>
          <asp:HiddenField id="Hiddate" runat="server"></asp:HiddenField>
         <asp:HiddenField ID="hidMaxUomScale" runat="server"/>
          
        <td height="10"></td>
        </tr>
        <tr><td>
        <asp:UpdatePanel ID="UpdatePanel1"   UpdateMode="Conditional" runat="server">
        <ContentTemplate>
         <asp:HiddenField id="hidSessclr" runat="server"></asp:HiddenField>
<asp:HiddenField id="HiddenSecondLevel" runat="server" OnValueChanged="sb_LoadItems">
</asp:HiddenField> 
<asp:HiddenField id="HidChangeIndex" runat="server"></asp:HiddenField> 
<TABLE style="WIDTH: 584px; HEIGHT: 152px" align=center><TBODY><TR><TD style="WIDTH: 287px; HEIGHT: 20px">&nbsp;<asp:TextBox id="txtDate" runat="server" Visible="False" ReadOnly="True"></asp:TextBox></TD><TD style="WIDTH: 275px; HEIGHT: 20px"><SPAN class="lbl">Branch:</SPAN> <asp:DropDownList id="ddBranch" runat="server" width="100" AutoPostBack="True" cssclass="txtbox"></asp:DropDownList></TD><TD style="WIDTH: 383px; HEIGHT: 20px"><SPAN class="lbl">Stock Point: </SPAN><asp:DropDownList id="ddOpenStock" runat="server" width="100" AutoPostBack="True" cssclass="txtbox" OnSelectedIndexChanged="ddopenStock_SelectedIndexChanged"></asp:DropDownList>

 <asp:Button runat="server" id="btnLoadList" text="Load List" cssclass="btn"/>
</TD></TR><TR><TD colSpan=3 height=10></TD></TR><TR align=center><TD style="WIDTH: 287px" colSpan=3><usrctrl:GRID id="SECONDLEVEL" runat="server"></usrctrl:GRID><BR /><asp:Label id="lblerr" runat="server"></asp:Label></TD></TR><TR><TD align=center colSpan=3><INPUT id="Hi_PID" type=hidden runat="server" /> <asp:Label id="lblErrMSg" runat="server"></asp:Label>&nbsp;
</TD></TR></TBODY></TABLE>
</ContentTemplate>
        </asp:UpdatePanel>
          <asp:UpdatePanel id="UpdatePanelCtrl" updatemode="conditional" runat="server">
<ContentTemplate>
 <usrctrl:AMDVC id="AMDVC" runat="server"></usrctrl:AMDVC>
</ContentTemplate>
</asp:UpdatePanel>
        <br /></td></tr></table>
        </div>
        <br />
</asp:Content>
