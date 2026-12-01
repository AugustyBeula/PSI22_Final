<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Ledger_Attribute.aspx.vb" Inherits="Masters_Ledger_Attribute" title="Ledger Attributes" %>

<%@ Register Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" TagName="usrctrl_GENAMDVC" TagPrefix="uc1" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
<asp:ScriptManager id="ScriptManager1" runat="server">
         <services>
<asp:ServiceReference Path="~/webservice/LedgerAttributeService.asmx"></asp:ServiceReference>
</services>
    
    <scripts>
<asp:ScriptReference Path="~/js/LedgerAttribute.js?v=1"></asp:ScriptReference>
<asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>
<asp:ScriptReference Path="../js/UsrCtrl.js" />
</scripts>
    </asp:ScriptManager>
<br />
 <asp:UpdatePanel ID="UpdatePanel1"   UpdateMode="Conditional" runat="server">
        <ContentTemplate>
<TABLE class="bor_table" cellSpacing=0 cellPadding=0 width="85%" align=center border=0>
<TBODY>
<TR>
<TD class="head" colSpan=2>Ledger Attribute</TD>
</TR>
<TR><TD colSpan=2 height=20></TD></TR>
<TR><TD class="lbl" width="105">Attribute Group</TD>
<TD>
<asp:TextBox ID="txtPropertyGroup" CssClass="txtbox_name" runat="server" TabIndex="1" onkeypress="return KeyValidateDelimiters(this,event)" maxLength=50 onchange="PropertyGroupChange()" Width="323"></asp:TextBox>
<INPUT id="h_PropIds" type=hidden name="hiddenField" runat="server" />
<asp:HiddenField id="ctrlstr" runat="server" Value="IdeatecMaster$ContentPlaceHolder1$"></asp:HiddenField> 
<asp:HiddenField id="h_PropIds2" runat="server" Value=""></asp:HiddenField></TD>
</TR>
<TR><TD height=25 colspan="2"></TD></TR>
<TR><TD colSpan=2><TABLE cellSpacing=0 cellPadding=0 width="90%" align=center border=0><TBODY><TR><TD width="75%"><TABLE cellSpacing=0 cellPadding=0 width="100%" align=center border=0><TBODY><TR><TD class="lblmsg1" width="8%">S.No</TD><TD style="HEIGHT: 19px" class="lblmsg1">Attribute Name</TD><TD style="HEIGHT: 19px" class="lblmsg1" colSpan=2>Attribute Type</TD></TR><TR><TD colSpan=4 height=10></TD></TR><TR><TD class="lblmsg_sno">1. </TD><TD><asp:TextBox id="txtProperty1" onfocus="return fnSetFlagSetDiv(1);" tabIndex=2 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType1" tabIndex=3 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(1);"><asp:ListItem Selected="True" Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD><INPUT id="h_Data1" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD style="HEIGHT: 5px" colSpan=4></TD></TR><TR><TD style="HEIGHT: 11px" class="lblmsg_sno">2. </TD><TD style="HEIGHT: 11px"><asp:TextBox id="txtProperty2" onfocus="return fnSetFlagSetDiv(2);" tabIndex=4 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD style="HEIGHT: 11px"><asp:DropDownList id="cboType2" tabIndex=5 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(2);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD style="HEIGHT: 11px"><INPUT id="h_Data2" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD colSpan=4 height=5></TD></TR><TR><TD class="lblmsg_sno">3. </TD><TD><asp:TextBox id="txtProperty3" onfocus="return fnSetFlagSetDiv(3);" tabIndex=6 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType3" tabIndex=7 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(3);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD><INPUT id="h_Data3" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD colSpan=4 height=5></TD></TR><TR><TD class="lblmsg_sno">4. </TD><TD style="HEIGHT: 24px"><asp:TextBox id="txtProperty4" onfocus="return fnSetFlagSetDiv(4);" tabIndex=8 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD style="HEIGHT: 24px"><asp:DropDownList id="cboType4" tabIndex=9 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(4);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD style="HEIGHT: 24px"><INPUT id="h_Data4" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD colSpan=4 height=5></TD></TR><TR><TD class="lblmsg_sno">5. </TD><TD><asp:TextBox id="txtProperty5" onfocus="return fnSetFlagSetDiv(5);" tabIndex=10 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType5" tabIndex=11 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(5);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD><INPUT id="h_Data5" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD colSpan=4 height=5></TD></TR><TR><TD class="lblmsg_sno">6. </TD><TD><asp:TextBox id="txtProperty6" onfocus="return fnSetFlagSetDiv(6);" tabIndex=12 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType6" tabIndex=13 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(6);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD><INPUT id="h_Data6" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD colSpan=4 height=5></TD></TR><TR><TD class="lblmsg_sno">7. </TD><TD><asp:TextBox id="txtProperty7" onfocus="return fnSetFlagSetDiv(7);" tabIndex=14 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType7" tabIndex=15 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(7);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD><INPUT id="h_Data7" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD style="HEIGHT: 6px" colSpan=4></TD></TR><TR><TD style="HEIGHT: 24px" class="lblmsg_sno">8. </TD><TD style="HEIGHT: 24px"><asp:TextBox id="txtProperty8" onfocus="return fnSetFlagSetDiv(8);" tabIndex=16 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD style="HEIGHT: 24px"><asp:DropDownList id="cboType8" tabIndex=17 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(8);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD style="HEIGHT: 24px"><INPUT id="h_Data8" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD colSpan=4 height=5></TD></TR><TR><TD class="lblmsg_sno">9. </TD><TD><asp:TextBox id="txtProperty9" onfocus="return fnSetFlagSetDiv(9);" tabIndex=18 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType9" tabIndex=19 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(9);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD><INPUT id="h_Data9" type=hidden name="hiddenField" runat="server" /></TD></TR><TR><TD colSpan=4 height=5></TD></TR><TR><TD class="lblmsg_sno">10. </TD><TD><asp:TextBox id="txtProperty10" onfocus="return fnSetFlagSetDiv(10);" tabIndex=20 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType10" tabIndex=21 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(10);"><asp:ListItem Value="0">Select</asp:ListItem>
<asp:ListItem Value="1">Text</asp:ListItem>
<asp:ListItem Value="2">Dropdown</asp:ListItem>
<asp:ListItem Value="3">Number</asp:ListItem>
</asp:DropDownList></TD><TD><INPUT id="h_Data10" type=hidden name="hiddenField" runat="server" /></TD></TR></TBODY></TABLE></TD><TD width="3%"></TD><TD vAlign=top width="25%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD height=20></TD></TR><TR><TD vAlign=top><DIV style="DISPLAY: none" id="maxlength"><TABLE cellSpacing=0 cellPadding=0 width="22%" border=0><TBODY><TR><TD class="lblmsg1">Max Length</TD></TR><TR><TD height=5></TD></TR><TR><TD><INPUT id="txtMaxLength" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxLength=3 /></TD></TR><TR><TD style="HEIGHT: 5px"></TD></TR><TR><TD align=center><INPUT id="btn_MaxSave" class="btn" onclick="TextBoxSave()" type=button value="Save" runat="server" />&nbsp;<INPUT id="btntextboxupdate" class="btn" onclick="TextBoxUpdate()" type=button value="Update" />&nbsp;<INPUT id="btntextboxdelete" class="btn" onclick="DeleteProperty()" type=button value="Delete" /> </TD></TR></TBODY></TABLE></DIV></TD><TD vAlign=top><DIV style="DISPLAY: none" id="precision"><TABLE cellSpacing=0 cellPadding=0 width="22%" border=0><TBODY><TR><TD class="lblmsg1">Precision</TD></TR><TR><TD><INPUT id="txtPrecision" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxLength=2 /></TD></TR><TR><TD height=5></TD></TR><TR><TD class="lblmsg1">Scale</TD></TR><TR><TD><INPUT id="txtScale" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxLength=1 /></TD></TR><TR><TD height=5></TD></TR><TR><TD align=center><INPUT id="btn_ScaleSave" class="btn" onclick="return NumberSave()" type=button value="Save" runat="server" />&nbsp;<INPUT id="btnnumberupdate" class="btn" onclick="NumberUpdate()" type=button value="Update" />&nbsp;<INPUT id="btnnumberdelete" class="btn" onclick="DeleteProperty()" type=button value="Delete" /></TD></TR><TR><TD height=10></TD></TR></TBODY></TABLE></DIV></TD><TD vAlign=top><DIV style="DISPLAY: none" id="values"><TABLE cellSpacing=0 cellPadding=0 width="22%" border=0><TBODY><TR><TD class="lblmsg1">Values</TD></TR><TR><TD height=5></TD></TR><TR><TD style="HEIGHT: 23px"><INPUT id="txtValues" class="txtbox" onkeypress="return KeyValidateDelimiters(this,event)" type=text maxLength=50 runat="server" /></TD></TR><TR><TD style="HEIGHT: 10px"></TD></TR><TR><TD align=center><INPUT id="btnValueAdd" class="btn" onclick="DDAddValues()" type=button value="Add" />&nbsp;<INPUT id="btnmodify" class="btn" onclick="ModifySelectedItem()" type=button value="Modify" />&nbsp;<INPUT id="btnValueRemove" class="btn" onclick="DDRemoveValues()" type=button value="Remove" /></TD></TR><TR><TD height=10></TD></TR><TR><TD><SELECT style="DISPLAY: list-item" id="lstvalues" class="lstbox" onchange="ItemSelected()" size=8> <OPTION></OPTION></SELECT> </TD></TR><TR><TD height=10></TD></TR><TR></TR><TR><TD style="HEIGHT: 18px" align=center><INPUT id="btn_ValueSave" class="btn" onclick="SaveDropDown()" type=button value="Save" runat="server" />&nbsp;<INPUT id="btnupdatedropdown" class="btn" onclick="UpdateDropDown()" type=button value="Update" />&nbsp;<INPUT id="btndeletedropdown" class="btn" onclick="DeleteProperty()" type=button value="Delete" /></TD></TR></TBODY></TABLE></DIV></TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE></TD></TR><TR><TD colSpan=2 height=20></TD></TR><TR><TD align=center colSpan=2><uc1:usrctrl_GENAMDVC id="AMDVC" runat="server"></uc1:usrctrl_GENAMDVC> </TD></TR></TBODY></TABLE>
</ContentTemplate>
        </asp:UpdatePanel>
<br />
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>

</asp:Content>

