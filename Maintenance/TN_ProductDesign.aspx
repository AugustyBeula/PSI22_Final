<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_ProductDesign.aspx.vb" Inherits="Maintenance_TN_ProcductDesign" Title="Approved Master Formulation" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GrdStage" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/ProductDesignService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="../js/UsrCtrl.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/ProductDesign.js?v=2.3"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/UOMConversion.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                    <tr>
                        <td class="head">Master Formulation</td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:UpdatePanel ID="pnlhid" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <input id="hidid" type="hidden" runat="server" />
                                    <input id="hiddate" type="hidden" runat="server" />
                                    <input id="hidyear" type="hidden" runat="server" />
                                    <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidApproval" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFormatStage" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidreateoverride" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidBaseItemClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidFillUOMs" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidExistAppDesignNo" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidIsExistAppDesign" Value="0" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidStageID" runat="server"></asp:HiddenField>
                                     <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <!--left-->
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                            <tr>
                                                <td class="lbl" width="100">Design No</td>
                                                <td width="110">
                                                    <asp:TextBox ID="txtDesignNo" runat="Server" TabIndex="1" CssClass="txtbox" MaxLength="10" Width="100"></asp:TextBox></td>
                                                <td colspan="2" width="190">
                                                    <asp:UpdatePanel ID="upIsActive" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="pnlIsActive" runat="Server">
                                                                <asp:CheckBox ID="chkIsActive" Checked="True" Text="IsActive" runat="Server" CssClass="lbl_chk" TabIndex="2"></asp:CheckBox>
                                                            </asp:Panel>
                                                            <asp:HiddenField ID="hidProcessLossPercent" runat="Server"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="3" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Part Number</td>
                                                <td colspan="3" width="300">
                                                    <asp:UpdatePanel ID="pnlPartNumber" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <usrctrl:SearchList ID="usrctrlPartNumber" TabIndex="5" runat="server" MaxLength="50" UsrCtrlWidth="260" ListHeight="170" DelayTime="250" ValidateJsFn="fnClearBasePartNumber()" ItemSelectedJsFn="fnSelectBaseItem()" WebServiceName="ProductDesignService" WebFunctionName="GetBasePartNo" UsrCtrlListWidth="264"></usrctrl:SearchList>
                                                            <asp:HiddenField ID="hidBaseItemID" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemCode" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemUOMID" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemUOMName" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemUOMScale" runat="Server"></asp:HiddenField>
                                                            <asp:HiddenField ID="hidBaseItemSPGravity" runat="Server"></asp:HiddenField>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="1" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Target Qty</td>
                                                <td width="110">
                                                    <asp:UpdatePanel ID="pnlTargetQty" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtTargetQty" runat="Server" Enabled="False" Text="" TabIndex="7" CssClass="txtbox" Width="100"></asp:TextBox>
                                                            <asp:HiddenField ID="hidBaseTransQty" runat="Server"></asp:HiddenField>
                                                            <%--<asp:TextBox ID="hidBaseTransQty" runat="Server"></asp:TextBox>--%>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td class="lbl" width="50">UOM</td>
                                                <td width="140">
                                                    <%--<asp:TextBox ID="txtUOM" runat="Server" tabIndex="6" Enabled="false" CssClass="txt_box"></asp:TextBox>--%>
                                                    <asp:UpdatePanel ID="pnlUOMs" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboUOM" OnChange="fnChangeDDnTXT();" runat="Server" CssClass="txtbox" Width="100" TabIndex="8">
                                                                <asp:ListItem Value="-1" Text="Select"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end left-->
                                    <!--right-->
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                            <tr>
                                               
                                                <td class="lbl" width="100">Date</td>
                                               
                                                <td colspan="3" width="300">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:TextBox ID="txtDate" TabIndex="3" runat="server" Enabled="false" MaxLength="50" BorderWidth="1px" CssClass="txtbox_disable"></asp:TextBox>&nbsp;
                                                            </td>
                                                             <td style="padding-bottom:20px;">
                                                                 <div style="position: absolute" id="divdt" runat="server">
                                                        <button id="btnDate" class="btn" tabindex="4" type="reset" causesvalidation="false">...</button></div>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    
                                                   
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="3" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Item</td>
                                                <td colspan="3" width="300">
                                                    <asp:TextBox ID="txtItem" runat="Server" TabIndex="6" Enabled="false" CssClass="txtbox" Width="266"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td height="3" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Process Loss%</td>
                                                <td width="120">
                                                    <asp:TextBox ID="txtProcessLossPercent" TabIndex="9" runat="Server" CssClass="txtbox" Width="100" MaxLength="5" onkeypress="return PrecessKeyDecimal(this,event)" OnChange="fnChangeProcessPercent();"></asp:TextBox></td>
                                                <%--<td class="lbl" width="70">SP. Gravity</td>--%>
                                                <td width="110">
                                                    <asp:UpdatePanel ID="pnlSPGravity" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtSPGravity" TabIndex="10" Enabled="False" runat="Server" CssClass="hiddencol" Width="73"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Direct Expenses</td>
                                                <td width="120">
                                                    <asp:TextBox ID="txtDirectExpenses" TabIndex="11" runat="Server" CssClass="txtbox" Width="100" MaxLength="5" onkeypress="return PrecessKeyDecimal(this,event)" OnChange="fnChangeProcessPercent();"></asp:TextBox></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--grid-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:UpdatePanel ID="uplStage" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:GrdStage ID="FIFTHLEVEL" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <!--end grid-->
                    <!--grid-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <!--end grid-->
                    <tr>
                        <td align="center">
                            <table border="0" cellpadding="0" cellspacing="0" width="290" align="center" class="bor_table" style="background-color: #D3E8FF">
                                <tr>
                                    <td height="7" colspan="5"></td>
                                </tr>
                                <tr>
                                    <td width="10"></td>
                                    <td>
                                        <asp:UpdatePanel ID="uplApproved" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:CheckBox ID="chkIsApproved" TabIndex="52" onclick="ApprovalChecked();" runat="server" CssClass="lblchkbox" Text="Is Approved?"></asp:CheckBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td class="lbl">Date</td>
                                    <td>
                                        <asp:UpdatePanel ID="uplApprovaldate" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtApprovaldate" TabIndex="53" runat="server" CssClass="txtbox_disable" Enabled="false" MaxLength="50"></asp:TextBox>
                                                        </td>
                                                             <td style="padding-bottom:20px;">
 <div style="position: absolute" id="divAppDate" runat="server">
                                                    <button id="btnAppDate" class="btn" tabindex="54" type="reset" causesvalidation="false">...</button>
                                                </div>
                                                        </td>
                                                    </tr>
                                                </table>
                                                
                                               
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td width="10"></td>
                                </tr>
                                <tr>
                                    <td height="7" colspan="5"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="800">
                                <tr>
                                    <!--left-->
                                    <td width="400" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="400">
                                            <tr>
                                                <td class="lbl">Quality Std.Ref</td>
                                                <td>
                                                    <asp:TextBox ID="txtQualityStdRef" TabIndex="55" runat="server" Width="255" CssClass="txtbox" MaxLength="1000" Height="100" TextMode="MultiLine"></asp:TextBox></td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end left-->
                                    <!--right-->
                                    <!--endright-->
                                </tr>

                            </table>
                        </td>
                    </tr>
                    <!--Part Number Panel-->
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlPartNewNumber" runat="server" CssClass="ANewPartNo">
                                        <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                            <tr>
                                                <td class="head">Available New Part Number</td>
                                            </tr>
                                            <tr>
                                                <td height="20">
                                                    <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                    <asp:HiddenField ID="hidStockFlag" runat="Server" Value="0"></asp:HiddenField>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="400">
                                                        <tr>
                                                            <td width="395" align="center">
                                                                <asp:Label ID="lblItems" runat="server" CssClass="error_msg"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20">
                                                                <asp:UpdateProgress ID="udpMsg" runat="server">
                                                                    <ProgressTemplate>
                                                                        <span class="error_msg">Inprogress...</span><img src="../images/Progress.gif" />&nbsp;
                                                                    </ProgressTemplate>
                                                                </asp:UpdateProgress>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="395" align="center">
                                                                <asp:Label ID="lblItemStock" runat="server" CssClass="msg_Green"></asp:Label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="170">
                                                                    <tr>
                                                                        <td>
                                                                            <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK" runat="Server" style="width: 80px;" tabindex="32" /></td>
                                                                        <td>
                                                                            <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel" runat="Server" style="width: 80px;" tabindex="33" /></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>
                                                                            <input id="btnOk1" class="btn" onclick="fnPartnoSelect1(1);" type="button" value="OK" runat="Server" style="width: 80px;" tabindex="32" /></td>
                                                                        <td>
                                                                            <input id="btnCancel1" class="btn" onclick="fnPartnoSelect1(0);" type="button" value="Cancel" runat="Server" style="width: 80px;" tabindex="33" /></td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="20"></td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--Part Number Panel-->
                    <tr>
                        <td height="20"></td>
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
                    <tr>
                        <td height="5"></td>
                    </tr>
                </table>
                <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
            </ContentTemplate>
        </asp:UpdatePanel>
        <br />
    </div>
</asp:Content>
