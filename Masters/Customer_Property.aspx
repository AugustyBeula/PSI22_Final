<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Customer_Property.aspx.vb" Inherits="Masters_Customer_Property" Title="Customer Property" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <!-- Redesign: same look as Masters/Item_Property.aspx (qsx header + cards).
         Original markup: Customer_Property.aspx.bak_predesign. All control IDs unchanged. -->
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

        /* CustomerProperty.js marks rows with inline colours it also reads back as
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
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/CustomerPropertyService.asmx"></asp:ServiceReference>
        </Services>
        <Scripts>
            <asp:ScriptReference Path="~/js/CustomerProperty.js?v=1.1"></asp:ScriptReference>
            <asp:ScriptReference Path="~/js/ideavalidation.js"></asp:ScriptReference>
            <asp:ScriptReference Path="../js/UsrCtrl.js" />
        </Scripts>
    </asp:ScriptManager>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#127991;</div>
                        <div>
                            <div class="qs-title">Customer Property</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-headcard qsx-ia-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Customer Group</div>
                    <div class="qs-card__body">
                        <div class="qs-form-row">
                            <div class="qs-form-row__label"><span class="qs-label">Customer Group</span></div>
                            <div class="qs-form-row__ctrl">
                            <asp:TextBox ID="txtPropertyGroup" runat="server" CssClass="txtbox_name" TabIndex="1" MaxLength="50" onkeypress="return KeyValidateDelimiters(this,event)" onchange="PropertyGroupChange()" Width="323"></asp:TextBox>
                            <input id="h_PropIds" type="hidden" name="hiddenField" runat="server" />
                            <asp:HiddenField ID="ctrlstr" runat="server" Value="IdeatecMaster$ContentPlaceHolder1$"></asp:HiddenField>
                            <asp:HiddenField ID="h_PropIds2" runat="server" Value=""></asp:HiddenField>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-ia-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Properties</div>
                    <div class="qs-card__body" id="qsxIABody">
                            <table cellspacing="0" cellpadding="0" width="90%" align="center" border="0">
                                <tbody>
                                    <tr>
                                        <td width="75%">
                                            <table cellspacing="0" cellpadding="0" width="100%" align="center" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td class="lblmsg1" width="8%">S.No</td>
                                                        <td class="lblmsg1">Property Name</td>
                                                        <td class="lblmsg1" colspan="2">Property Type</td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="10"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">1. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty1" onfocus="return fnSetFlagSetDiv(1);" TabIndex="2" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Enabled="False" Width="320px" MaxLength="50" CssClass="txtbox_name">Name</asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType1" TabIndex="3" runat="server" Enabled="False" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(1);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Selected="True" Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data1" type="hidden" value="20" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 5px" colspan="4"></td>
                                                    </tr>
                                                    <tr>
                                                        <td style="height: 11px" class="lblmsg_sno">2. </td>
                                                        <td style="height: 11px">
                                                            <asp:TextBox ID="txtProperty2" onfocus="return fnSetFlagSetDiv(2);" TabIndex="4" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td style="height: 11px">
                                                            <asp:DropDownList ID="cboType2" TabIndex="5" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(2);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td style="height: 11px">
                                                            <input id="h_Data2" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">3. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty3" onfocus="return fnSetFlagSetDiv(3);" TabIndex="6" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType3" TabIndex="7" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(3);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data3" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">4. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty4" onfocus="return fnSetFlagSetDiv(4);" TabIndex="8" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType4" TabIndex="9" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(4);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data4" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">5. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty5" onfocus="return fnSetFlagSetDiv(5);" TabIndex="10" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType5" TabIndex="11" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(5);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data5" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">6. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty6" onfocus="return fnSetFlagSetDiv(6);" TabIndex="12" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType6" TabIndex="13" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(6);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data6" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">7. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty7" onfocus="return fnSetFlagSetDiv(7);" TabIndex="14" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType7" TabIndex="15" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(7);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data7" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">8. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty8" onfocus="return fnSetFlagSetDiv(8);" TabIndex="16" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType8" TabIndex="17" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(8);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data8" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">9. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty9" onfocus="return fnSetFlagSetDiv(9);" TabIndex="18" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType9" TabIndex="19" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(9);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data9" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="4" height="5"></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="lblmsg_sno">10. </td>
                                                        <td>
                                                            <asp:TextBox ID="txtProperty10" onfocus="return fnSetFlagSetDiv(10);" TabIndex="20" onkeypress="return KeyValidateDelimiters(this,event)" runat="server" Width="320px" MaxLength="50" CssClass="txtbox"></asp:TextBox></td>
                                                        <td>
                                                            <asp:DropDownList ID="cboType10" TabIndex="21" runat="server" Width="150px" CssClass="txtbox" onchange="return fnSetFlagSetDiv(10);">
                                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">Text</asp:ListItem>
                                                                <asp:ListItem Value="2">Dropdown</asp:ListItem>
                                                                <asp:ListItem Value="3">Number</asp:ListItem>
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <input id="h_Data10" type="hidden" name="hiddenField" runat="server" /></td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                        <td width="3%"></td>
                                        <td width="25%">
                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                <tbody>
                                                    <tr>
                                                        <td valign="top">
                                                            <div style="display: none" id="maxlength">
                                                                <table cellspacing="0" cellpadding="0" width="22%" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td class="lblmsg1">Max Length</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <input id="txtMaxLength" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxlength="2" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="height: 5px"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <input id="btn_MaxSave" class="btn" onclick="TextBoxSave()" type="button" value="Save" runat="server" />&nbsp;<input id="btntextboxupdate" class="btn" onclick="    TextBoxUpdate()" type="button" value="Update" />&nbsp;<input id="btntextboxdelete" class="btn" onclick="    DeleteProperty()" type="button" value="Delete" />
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </div>
                                                        </td>
                                                        <td style="height: 250px" valign="top">
                                                            <div style="display: none" id="precision">
                                                                <table cellspacing="0" cellpadding="0" width="22%" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td class="lblmsg1">Precision</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <input id="txtPrecision" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxlength="2" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td class="lblmsg1">Scale</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <input id="txtScale" class="txtbox" onkeypress="return PrecessKeyNumeric(this,event)" type="textbox" maxlength="1" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <input id="btn_ScaleSave" class="btn" onclick="return NumberSave()" type="button" value="Save" runat="server" />&nbsp;<input id="btnnumberupdate" class="btn" onclick="    NumberUpdate()" type="button" value="Update" />&nbsp;<input id="btnnumberdelete" class="btn" onclick="    DeleteProperty()" type="button" value="Delete" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="10"></td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </div>
                                                        </td>
                                                        <td style="height: 250px" valign="top">
                                                            <div style="display: none" id="values">
                                                                <table cellspacing="0" cellpadding="0" width="22%" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td class="lblmsg1">Values</td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="5"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <input id="txtValues" class="txtbox" onkeypress="return KeyValidateDelimiters(this,event)" type="text" maxlength="50" runat="server" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="10"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="center">
                                                                                <input id="btnValueAdd" class="btn" onclick="DDAddValues()" type="button" value="Add" />&nbsp;<input id="btnmodify" class="btn" onclick="    ModifySelectedItem()" type="button" value="Modify" />&nbsp;<input id="btnValueRemove" class="btn" onclick="    DDRemoveValues()" type="button" value="Remove" /></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="10"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td>
                                                                                <select style="display: list-item" id="lstvalues" class="lstbox" onchange="ItemSelected()" size="8">
                                                                                    <option></option>
                                                                                </select>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td height="10"></td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td style="height: 18px" align="center">
                                                                                <input id="btn_ValueSave" class="btn" onclick="SaveDropDown()" type="button" value="Save" runat="server" />&nbsp;<input id="btnupdatedropdown" class="btn" onclick="    UpdateDropDown()" type="button" value="Update" />&nbsp;<input id="btndeletedropdown" class="btn" onclick="    DeleteProperty()" type="button" value="Delete" /></td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

