<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Customer_Property.aspx.vb" Inherits="Masters_Customer_Property" Title="Customer Property" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>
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
            <table class="bor_table" cellspacing="0" cellpadding="0" width="85%" align="center" border="0">
                <tbody>
                    <tr>
                        <td class="head" colspan="2">Customer Property</td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20"></td>
                    </tr>
                    <tr>
                        <td class="lbl" width="105">Customer Group</td>
                        <td>
                            <asp:TextBox ID="txtPropertyGroup" runat="server" CssClass="txtbox_name" TabIndex="1" MaxLength="50" onkeypress="return KeyValidateDelimiters(this,event)" onchange="PropertyGroupChange()" Width="323"></asp:TextBox>
                            <input id="h_PropIds" type="hidden" name="hiddenField" runat="server" />
                            <asp:HiddenField ID="ctrlstr" runat="server" Value="IdeatecMaster$ContentPlaceHolder1$"></asp:HiddenField>
                            <asp:HiddenField ID="h_PropIds2" runat="server" Value=""></asp:HiddenField>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="25"></td>
                    </tr>
                    <tr>
                        <td colspan="2">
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
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" height="20"></td>
                    </tr>
                    <tr>
                        <td align="center" colspan="2">
                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>

                        </td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
</asp:Content>

