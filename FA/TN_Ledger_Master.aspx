<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="TN_Ledger_Master.aspx.vb" Inherits="FA_TN_Ledger_Master" Title="Ledger Master" %>

<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language="javascript" src="../js/Ledger.js?v=1.2" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/webservice/LedgerService.asmx" />
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="conditional">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="920" align="center" class="bor_table">
                    <tr>
                        <td class="head">Ledger Master</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hid_id" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidReserved" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidLAIE" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidFillGroupNames" runat="server"></asp:HiddenField>
                            <input id="hidPayParty" type="hidden" runat="server" />
                            <input id="hidRecParty" type="hidden" runat="server" />
                            <input id="hidBankAC" type="hidden" runat="server" />
                            <input id="HidVoucherRaiseFlag" type="hidden" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <!--left-->
                                    <td width="500" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                                            <tr>
                                                <td class="lbl" width="90">Name</td>
                                                <td width="255">
                                                    <asp:TextBox ID="txtName" TabIndex="1" runat="server" Width="246" CssClass="txtbox"></asp:TextBox></td>
                                                <td width="155">
                                                    <div id="divGroup" runat="server">
                                                        <asp:CheckBox ID="chkGroup" TabIndex="2" runat="server" CssClass="lbl_chk" Text="Group?"></asp:CheckBox>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Group Name</td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="cboGroupName" TabIndex="3" runat="server" Width="250" CssClass="txtbox"></asp:DropDownList></td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Ledger Type</td>
                                                <td>
                                                    <asp:DropDownList ID="cboLedgerType" TabIndex="4" runat="server" Width="250" CssClass="txtbox"></asp:DropDownList></td>
                                                <td>
                                                    <input id="btnAddress" class="btn" tabindex="5" type="button" value="Address" runat="server" /></td>
                                            </tr>
                                            <tr>
                                                <td class="hiddencol" visible="false">Out Standings</td>
                                                <td class="hiddencol" visible="false" colspan="2">
                                                    <asp:DropDownList ID="cboOutStandings" TabIndex="6" runat="server" Width="250" CssClass="txtbox">
                                                        <asp:ListItem Value="1">By Balance Only</asp:ListItem>
                                                        <asp:ListItem Value="2">Bill By Bill Adjustments</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">Branch</td>
                                                <td colspan="2">
                                                    <asp:DropDownList ID="cboBranch" TabIndex="7" runat="server" Width="250" CssClass="txtbox"></asp:DropDownList></td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl"></td>
                                                <td colspan="2">
                                                    <asp:CheckBox ID="chkRequireBR" TabIndex="8" runat="server" CssClass="lbl_chk" Text="RequiresBR?"></asp:CheckBox>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td height="5" colspan="3"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <div id="divaddress" runat="server">
                                                        <table cellspacing="0" cellpadding="0" width="500" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td class="lbl" width="90">Address1</td>
                                                                    <td width="410">
                                                                        <asp:TextBox ID="txtAddress1" TabIndex="8" runat="server" Width="246" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Address2</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtAddress2" TabIndex="9" runat="server" Width="246" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">City</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtCity" TabIndex="10" runat="server" Width="246" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Pincode</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtPincode" TabIndex="11" runat="server" Width="246" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="4" height="5"></td>
                                                                </tr>
                                                                <tr>
                                                                    <td class="lbl">Phone</td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtPhone" TabIndex="12" runat="server" Width="246" CssClass="txtbox"></asp:TextBox></td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Left-->
                                    <!--Right-->
                                    <td width="420" valign="top" style="padding-right: 20px;">
                                        <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="420" border="0">
                                            <tbody>
                                                <tr>
                                                    <td height="10" colspan="2"></td>
                                                </tr>
                                                <tr>
                                                    <td class="lbl" width="200">Ledger Attribute Group</td>
                                                    <td width="320">
                                                        <asp:DropDownList ID="CboAttributeGroup" TabIndex="15" runat="server" onChange="LoadAttributes()" CssClass="txtbox" Width="180"></asp:DropDownList></td>
                                                </tr>
                                                <tr>
                                                    <td height="10" colspan="2"></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <table cellspacing="0" cellpadding="0" cssclass="bor_table" width="420" align="center" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td style="height: 20px" class="subhead_item">Attributes</td>
                                                                </tr>
                                                                <tr>
                                                                    <td colspan="2">
                                                                        <table id="table1" class="bor_table" cellspacing="0" cellpadding="0" width="420" align="center" border="0">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td>
                                                                                        <asp:Panel Style="display: none" ID="pnlspace1" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="15"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty1" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td id="td88"></td>
                                                                                                        <td id="td25" class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName1" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                        </td>
                                                                                                        <td align="left" width="150">
                                                                                                            <asp:Panel ID="divdd1" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm1" class="txtbox" tabindex="16" contenteditable="true" onchange="PropertiesOnChange(1)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum1" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber1" class="txtbox" tabindex="16" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(1)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt1" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText1" class="txtbox" tabindex="16" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(1)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail1" runat="server" CssClass="lbl_property1"></asp:Label></td>
                                                                                                        <td>
                                                                                                            <input id="txtdata1" type="hidden" name="hidden" runat="server" /></td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode1" type="hidden" name="hidden" runat="server" /></td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace2" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty2" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td id="td79"></td>
                                                                                                        <td id="td33" class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName2" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td32" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd2" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm2" class="txtbox" tabindex="17" onchange="PropertiesOnChange(2)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum2" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber2" class="txtbox" tabindex="17" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(2)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt2" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText2" class="txtbox" tabindex="17" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(2)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail2" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata2" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode2" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_propertyData" type="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>

                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace3" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty3" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td id="td81"></td>
                                                                                                        <td id="td48" class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName3" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td41" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd3" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm3" class="txtbox" tabindex="18" onchange="PropertiesOnChange(3)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum3" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber3" class="txtbox" tabindex="18" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(3)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt3" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText3" class="txtbox" tabindex="18" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(3)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail3" runat="server" CssClass="lbl_property1"></asp:Label></td>
                                                                                                        <td>
                                                                                                            <input id="txtdata3" type="hidden" name="hidden" runat="server" /></td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode3" type="hidden" name="hidden" runat="server" /></td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace4" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty4" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td id="td86"></td>
                                                                                                        <td id="td2" class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName4" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td10" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd4" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm4" class="txtbox" tabindex="19" onchange="PropertiesOnChange(4)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum4" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber4" class="txtbox" tabindex="19" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(4)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt4" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText4" class="txtbox" tabindex="19" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(4)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail4" runat="server" CssClass="lbl_property1"></asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata4" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode4" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace5" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty5" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td id="td84"></td>
                                                                                                        <td id="td24" class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName5" runat="server" CssClass="lbl_property"></asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td22" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd5" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm5" class="txtbox" tabindex="20" onchange="PropertiesOnChange(5)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum5" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber5" class="txtbox" tabindex="20" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(5)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt5" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText5" class="txtbox" tabindex="20" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(5)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail5" runat="server" CssClass="lbl_property1">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata5" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode5" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace6" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty6" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td id="td80"></td>
                                                                                                        <td id="td26" class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName6" runat="server" CssClass="lbl_property">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td35" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd6" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm6" class="txtbox" tabindex="21" onchange="PropertiesOnChange(6)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum6" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber6" class="txtbox" tabindex="21" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(6)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt6" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText6" class="txtbox" tabindex="21" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(6)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail6" runat="server" CssClass="lbl_property1">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata6" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode6" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace7" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty7" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td id="td85"></td>
                                                                                                        <td id="td47" class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName7" runat="server" CssClass="lbl_property">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td7" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd7" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm7" class="txtbox" tabindex="22" onchange="PropertiesOnChange(7)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum7" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber7" class="txtbox" tabindex="22" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(7)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt7" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText7" class="txtbox" tabindex="22" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(7)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail7" runat="server" CssClass="lbl_property1">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata7" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode7" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace8" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty8" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td></td>
                                                                                                        <td class="lbl_property" width="150">
                                                                                                            <asp:Label ID="lblName8" runat="server" CssClass="lbl_property">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td4" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd8" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm8" class="txtbox" tabindex="23" onchange="PropertiesOnChange(8)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum8" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber8" class="txtbox" tabindex="23" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(8)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt8" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText8" class="txtbox" tabindex="23" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(8)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail8" runat="server" CssClass="lbl_property1">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata8" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode8" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace9" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty9" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td></td>
                                                                                                        <td width="160">
                                                                                                            <asp:Label ID="lblName9" runat="server" CssClass="lbl_property2">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td23" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd9" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm9" class="txtbox" tabindex="24" onchange="PropertiesOnChange(9)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum9" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber9" class="txtbox" tabindex="24" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(9)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt9" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText9" class="txtbox" tabindex="24" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(9)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail9" runat="server" CssClass="lbl_property1">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata9" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode9" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: none" ID="pnlspace10" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <asp:Panel Style="display: none" ID="pnlProperty10" runat="server">
                                                                                            <table cellspacing="0" cellpadding="0" width="100%" border="0">
                                                                                                <tbody>
                                                                                                    <tr>
                                                                                                        <td></td>
                                                                                                        <td width="160">
                                                                                                            <asp:Label ID="lblName10" runat="server" CssClass="lbl_property2">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td id="td28" align="left" width="150" runat="server">
                                                                                                            <asp:Panel ID="divdd10" runat="server">
                                                                                                                <select style="visibility: hidden; width: 305px" id="cboDropdowm10" class="txtbox" tabindex="25" onchange="PropertiesOnChange(10)" name="Select" runat="server"></select>
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divnum10" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtNumber10" class="txtbox" tabindex="25" onkeypress="return PrecessKeyDecimal(this,event)" type="text" onchange="PropertiesOnChange(10)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                            <asp:Panel ID="divtxt10" runat="server">
                                                                                                                <input style="visibility: hidden; width: 300px" id="txtText10" class="txtbox" tabindex="25" onkeypress="return KeyValidateDelimiters(this,event)" type="text" onchange="PropertiesOnChange(10)" size="40" name="text2" runat="server" />
                                                                                                            </asp:Panel>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <asp:Label ID="lblDetail10" runat="server" CssClass="lbl_property1">
                                                                                                            </asp:Label>
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="txtdata10" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                        <td>
                                                                                                            <input id="hid_Pmode10" type="hidden" name="hidden" runat="server" />
                                                                                                        </td>
                                                                                                    </tr>
                                                                                                </tbody>
                                                                                            </table>
                                                                                        </asp:Panel>
                                                                                        <br />
                                                                                        <asp:Panel Style="display: table-cell" ID="pnlspace11" runat="server">
                                                                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                <tr>
                                                                                                    <td height="10"></td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </asp:Panel>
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
                                            </tbody>
                                        </table>
                                    </td>
                                    <!--End Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>

