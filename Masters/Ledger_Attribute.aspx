<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Ledger_Attribute.aspx.vb" Inherits="Masters_Ledger_Attribute" title="Ledger Attributes" %>

<%@ Register Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" TagName="usrctrl_GENAMDVC" TagPrefix="uc1" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <!-- Redesign: same look as Masters/Customer_Property.aspx (qsx header + cards).
         Original markup: Ledger_Attribute.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-ia-card { max-width: 1180px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-ia-card .qs-card__body { --qs-col-label: 130px; padding: 14px 22px 18px; }
        .qtn-app .qsx-ia-card .qs-form-row { min-height: 42px; align-items: center; }
        .qtn-app .qsx-ia-card .qs-form-row__label { justify-content: flex-end; text-align: right; }

        /* txtbox_name is not in the theme's input list → style it like the others */
        .qtn-app input.txtbox_name {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); color: var(--qs-text);
            background: var(--qs-surface-raised); border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm);
            box-shadow: var(--qs-shadow-inset); outline: none; padding: 0 8px; height: 26px; box-sizing: border-box;
            width: 100% !important; max-width: 420px; transition: var(--qs-transition);
        }
        .qtn-app input.txtbox_name:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }

        /* Attributes list: S.No | Attribute Name | Attribute Type, plus the
           Max Length / Precision / Values panel the script shows on the right */
        /* list sized to its columns (no empty space after Attribute Type) */
        .qtn-app #qsxIABody > table { width: auto !important; border-collapse: collapse; margin: 0; }
        .qtn-app #qsxIABody td { padding: 0; }
        .qtn-app #qsxIABody td[width="75%"] { width: auto; vertical-align: top; }
        .qtn-app #qsxIABody td[width="75%"] > table { width: auto !important; }
        .qtn-app #qsxIABody td[width="3%"] { width: 24px; min-width: 24px; }
        .qtn-app #qsxIABody td[width="25%"] { width: auto; }
        /* wider gap between Attribute Name and Attribute Type */
        .qtn-app #qsxIABody td[width="75%"] > table tr > td:nth-child(2) { padding-right: 40px !important; }
        .qtn-app #qsxIABody td[width="75%"] > table tr > td:nth-child(3) { padding-right: 14px !important; }
        .qtn-app #qsxIABody td[width="75%"] > table tr > td:nth-child(4) { width: 0; }
        .qtn-app #qsxIABody td.lblmsg1 {
            background: #24598c !important; color: #fff !important; font-family: var(--qs-font);
            font-size: 12px; font-weight: 600; padding: 7px 10px !important; height: auto !important; text-align: left;
        }
        .qtn-app #qsxIABody td[width="75%"] > table tr:first-child > td:first-child { border-radius: 8px 0 0 8px; text-align: center; }
        .qtn-app #qsxIABody td[width="75%"] > table tr:first-child > td:last-child { border-radius: 0 8px 8px 0; }
        .qtn-app #qsxIABody td.lblmsg_sno {
            text-align: center; font-family: var(--qs-font); font-size: 12px; font-weight: 700; color: #24598c;
            width: 8%; height: 36px;
        }
        .qtn-app #qsxIABody td[width="75%"] input.txtbox { width: 340px !important; height: 26px; box-sizing: border-box; }
        .qtn-app #qsxIABody td.lblmsg_sno { min-width: 56px; }
        .qtn-app #qsxIABody td[width="75%"] select.txtbox { width: 180px !important; height: 26px; box-sizing: border-box; }
        .qtn-app #qsxIABody td[width="75%"] tr:has(> td.lblmsg_sno):nth-child(4n+3) > td { background: #f7fafd; }

        /* LedgerAttribute.js marks rows with inline colours it also reads back as
           state ("yellow" = row being edited, "cyan" = saved attribute), so the
           script is left alone and the colours are repainted here in the theme. */
        .qtn-app #qsxIABody input[style*="yellow" i], .qtn-app #qsxIABody select[style*="yellow" i] {
            background: #dbeafe !important; border-color: #2563eb !important;
            box-shadow: 0 0 0 3px rgba(37,99,235,.15) !important; color: #10324f !important; font-weight: 600;
        }
        .qtn-app #qsxIABody input[style*="cyan" i], .qtn-app #qsxIABody select[style*="cyan" i] {
            background: #e8f1fb !important; border-color: #9bb7d3 !important; color: #10324f !important;
        }

        /* Row 1 (Name / Text) is fixed and disabled; same width as the other rows */
        .qtn-app #qsxIABody td[width="75%"] input.txtbox_name { width: 340px !important; max-width: none; }
        .qtn-app #qsxIABody input.txtbox_name[disabled], .qtn-app #qsxIABody select[disabled] { background: #f1f5f9 !important; font-weight: 600; color: #334155; }

        /* side panel */
        .qtn-app #qsxIABody #maxlength, .qtn-app #qsxIABody #precision, .qtn-app #qsxIABody #values {
            background: #f7fafd; border: 1px solid #d6e2ee; border-radius: 8px; padding: 12px 14px; min-width: 260px;
        }
        .qtn-app #qsxIABody #maxlength table, .qtn-app #qsxIABody #precision table, .qtn-app #qsxIABody #values table { width: 100% !important; }
        .qtn-app #qsxIABody #maxlength td.lblmsg1, .qtn-app #qsxIABody #precision td.lblmsg1, .qtn-app #qsxIABody #values td.lblmsg1 {
            background: none !important; color: #24598c !important; padding: 4px 0 !important;
            text-transform: uppercase; letter-spacing: .04em; border-radius: 0 !important;
        }
        .qtn-app #qsxIABody #maxlength input.txtbox, .qtn-app #qsxIABody #precision input.txtbox, .qtn-app #qsxIABody #values input.txtbox {
            width: 100% !important; height: 26px; box-sizing: border-box;
        }
        .qtn-app #qsxIABody #values select.lstbox {
            width: 100% !important; border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm); padding: 4px; box-sizing: border-box;
            font-family: var(--qs-font); font-size: 12px;
        }
        .qtn-app #qsxIABody td[align="center"] { padding-top: 6px !important; }
        .qtn-app #qsxIABody td[align="center"] input.btn { margin: 0 2px; }
    </style>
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
<div id="qsxFitRoot">
<div class="qsx-page qtn-app">
    <div class="qsx-header">
        <div class="qsx-header__left">
            <div class="qsx-header__icon">&#127991;</div>
            <div>
                <div class="qs-title">Ledger Attribute</div>
                <div class="qs-subtitle">Masters</div>
            </div>
        </div>
        <div class="qsx-header__right">
            <div class="qsx-header__actions">
                <uc1:usrctrl_GENAMDVC id="AMDVC" runat="server"></uc1:usrctrl_GENAMDVC>
            </div>
        </div>
    </div>

    <div class="qs-card qs-gap qsx-headcard qsx-ia-card">
        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Attribute Group</div>
        <div class="qs-card__body">
            <div class="qs-form-row">
                <div class="qs-form-row__label"><span class="qs-label">Attribute Group</span></div>
                <div class="qs-form-row__ctrl">
<asp:TextBox ID="txtPropertyGroup" CssClass="txtbox_name" runat="server" TabIndex="1" onkeypress="return KeyValidateDelimiters(this,event)" maxLength=50 onchange="PropertyGroupChange()" Width="323"></asp:TextBox>
<INPUT id="h_PropIds" type=hidden name="hiddenField" runat="server" />
<asp:HiddenField id="ctrlstr" runat="server" Value="IdeatecMaster$ContentPlaceHolder1$"></asp:HiddenField> 
<asp:HiddenField id="h_PropIds2" runat="server" Value=""></asp:HiddenField>
                </div>
            </div>
        </div>
    </div>

    <div class="qs-card qs-gap qsx-ia-card">
        <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Attributes</div>
        <div class="qs-card__body" id="qsxIABody"><TABLE cellSpacing=0 cellPadding=0 width="90%" align=center border=0><TBODY><TR><TD width="75%"><TABLE cellSpacing=0 cellPadding=0 width="100%" align=center border=0><TBODY><TR><TD class="lblmsg1" width="8%">S.No</TD><TD style="HEIGHT: 19px" class="lblmsg1">Attribute Name</TD><TD style="HEIGHT: 19px" class="lblmsg1" colSpan=2>Attribute Type</TD></TR><TR><TD colSpan=4 height=10></TD></TR><TR><TD class="lblmsg_sno">1. </TD><TD><asp:TextBox id="txtProperty1" onfocus="return fnSetFlagSetDiv(1);" tabIndex=2 onkeypress="return KeyValidateDelimiters(this,event)" runat="server" CssClass="txtbox" MaxLength="50" Width="320px"></asp:TextBox></TD><TD><asp:DropDownList id="cboType1" tabIndex=3 runat="server" CssClass="txtbox" Width="150px" onchange="return fnSetFlagSetDiv(1);"><asp:ListItem Selected="True" Value="0">Select</asp:ListItem>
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
</asp:DropDownList></TD><TD><INPUT id="h_Data10" type=hidden name="hiddenField" runat="server" /></TD></TR></TBODY></TABLE></TD><TD width="3%"></TD><TD vAlign=top width="25%"><TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD height=20></TD></TR><TR><TD vAlign=top><DIV style="DISPLAY: none" id="maxlength"><TABLE cellSpacing=0 cellPadding=0 width="22%" border=0><TBODY><TR><TD class="lblmsg1">Max Length</TD></TR><TR><TD height=5></TD></TR><TR><TD><INPUT id="txtMaxLength" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxLength=3 /></TD></TR><TR><TD style="HEIGHT: 5px"></TD></TR><TR><TD align=center><INPUT id="btn_MaxSave" class="btn" onclick="TextBoxSave()" type=button value="Save" runat="server" />&nbsp;<INPUT id="btntextboxupdate" class="btn" onclick="TextBoxUpdate()" type=button value="Update" />&nbsp;<INPUT id="btntextboxdelete" class="btn" onclick="DeleteProperty()" type=button value="Delete" /> </TD></TR></TBODY></TABLE></DIV></TD><TD vAlign=top><DIV style="DISPLAY: none" id="precision"><TABLE cellSpacing=0 cellPadding=0 width="22%" border=0><TBODY><TR><TD class="lblmsg1">Precision</TD></TR><TR><TD><INPUT id="txtPrecision" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxLength=2 /></TD></TR><TR><TD height=5></TD></TR><TR><TD class="lblmsg1">Scale</TD></TR><TR><TD><INPUT id="txtScale" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxLength=1 /></TD></TR><TR><TD height=5></TD></TR><TR><TD align=center><INPUT id="btn_ScaleSave" class="btn" onclick="return NumberSave()" type=button value="Save" runat="server" />&nbsp;<INPUT id="btnnumberupdate" class="btn" onclick="NumberUpdate()" type=button value="Update" />&nbsp;<INPUT id="btnnumberdelete" class="btn" onclick="DeleteProperty()" type=button value="Delete" /></TD></TR><TR><TD height=10></TD></TR></TBODY></TABLE></DIV></TD><TD vAlign=top><DIV style="DISPLAY: none" id="values"><TABLE cellSpacing=0 cellPadding=0 width="22%" border=0><TBODY><TR><TD class="lblmsg1">Values</TD></TR><TR><TD height=5></TD></TR><TR><TD style="HEIGHT: 23px"><INPUT id="txtValues" class="txtbox" onkeypress="return KeyValidateDelimiters(this,event)" type=text maxLength=50 runat="server" /></TD></TR><TR><TD style="HEIGHT: 10px"></TD></TR><TR><TD align=center><INPUT id="btnValueAdd" class="btn" onclick="DDAddValues()" type=button value="Add" />&nbsp;<INPUT id="btnmodify" class="btn" onclick="ModifySelectedItem()" type=button value="Modify" />&nbsp;<INPUT id="btnValueRemove" class="btn" onclick="DDRemoveValues()" type=button value="Remove" /></TD></TR><TR><TD height=10></TD></TR><TR><TD><SELECT style="DISPLAY: list-item" id="lstvalues" class="lstbox" onchange="ItemSelected()" size=8> <OPTION></OPTION></SELECT> </TD></TR><TR><TD height=10></TD></TR><TR></TR><TR><TD style="HEIGHT: 18px" align=center><INPUT id="btn_ValueSave" class="btn" onclick="SaveDropDown()" type=button value="Save" runat="server" />&nbsp;<INPUT id="btnupdatedropdown" class="btn" onclick="UpdateDropDown()" type=button value="Update" />&nbsp;<INPUT id="btndeletedropdown" class="btn" onclick="DeleteProperty()" type=button value="Delete" /></TD></TR></TBODY></TABLE></DIV></TD></TR></TBODY></TABLE></TD></TR></TBODY></TABLE>
        </div>
    </div>
</div></div><%-- /qsx-page /qsxFitRoot --%>
</ContentTemplate>
        </asp:UpdatePanel>
<br />
<usrctrl:Color id="GridColor" runat="server"></usrctrl:Color>

</asp:Content>

