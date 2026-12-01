<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Stock_Outward_Branch.aspx.vb" Inherits="Stock_TN_Stock_Outward_Branch"
    Title="Stock Outward Branch" %>

<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language="JavaScript" type="text/javascript">
        window.onunload = function () {
            postBackHiddenField(pageCtrlStr + 'hidpageUnload');
        }
    </script>

    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../WebService/StockSOBService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
            <Scripts>
                <asp:ScriptReference Path="../js/UsrCtrl.js"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/StockOutB.js?v=1.8"></asp:ScriptReference>
                <asp:ScriptReference Path="../js/UOMConversion.js"></asp:ScriptReference>
            </Scripts>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr>
                        <td class="head">Stock Outward Branch
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:UpdatePanel ID="pnlhid" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hid_Formjj" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_Form57F3" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_FormRight" runat="server"></asp:HiddenField>
                                    <input id="hidid" type="hidden" runat="server" />
                                    <input id="hiddate" type="hidden" runat="server" />
                                    <input id="hidyear" type="hidden" runat="server" />
                                    <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidreateoverride" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidAoptions" runat="server" />
                                    <asp:HiddenField ID="Hid_against" runat="server" />
                                    <asp:HiddenField ID="hidAdhocStkOutBranch" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoSessionClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidStkInBDetailID" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSIBQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoType" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSerialSessClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidOtherDelete" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidPartNumber" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                                        <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                                    <asp:UpdatePanel ID="uplHidden" runat="server" UpdateMode="Conditional">

                                        <ContentTemplate>
                                            <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidStkfocus" runat="server" />
                                            <asp:HiddenField ID="hidfcs" runat="server" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--Left-->
                                    <td width="427" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td></td>
                                                <td colspan="3">
                                                    <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <table border="0" cellpadding="0" cellspacing="0" width="300">
                                                                <tr>
                                                                    <td width="108">
                                                                        <img src="../images/Last_VNO.gif" />
                                                                    </td>
                                                                    <td width="28">
                                                                        <img src="../images/arrow.gif" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">V.No
                                                </td>
                                                <td width="90">
                                                    <asp:TextBox ID="txtVNO" TabIndex="1" runat="server" CssClass="txtbox_no" Enabled="false"></asp:TextBox>
                                                </td>
                                                <td class="lbl" width="40">Date
                                                </td>
                                                <td width="196">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDate" TabIndex="2" runat="server" Enabled="false" MaxLength="50"
                                                                            CssClass="txtbox_disable" BorderWidth="1px"></asp:TextBox>
                                                                    </td>
                                                                    <td style="padding-bottom:20px;">
                                                                        <div style="position: absolute" id="divdt" runat="server">
                                                                            <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false">
                                                                                ...</button>
                                                                        </div>
                                                                    </td>
                                                                </tr>
                                                            </table>


                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Stock Point
                                                </td>
                                                <td colspan="3" width="327">
                                                    <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" CssClass="txtbox"
                                                                Width="239">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Branch To
                                                </td>
                                                <td colspan="3" width="327">
                                                    <asp:UpdatePanel ID="pnlBranchTO" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboBranchT0" TabIndex="7" runat="server" onchange="SelectBranchchange()"
                                                                CssClass="txtbox" Width="239">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Against
                                                </td>
                                                <td width="90">
                                                    <asp:UpdatePanel ID="pnlAgainst" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboAgainst" TabIndex="9" runat="server" CssClass="txtbox" onChange="SelectTextChange()"
                                                                Width="79" Enabled="False">
                                                                <asp:ListItem Value="1" Text="Direct"></asp:ListItem>
                                                                <asp:ListItem Value="2" Text="Request"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td colspan="2">
                                                    <asp:Panel ID="pRequestOn" runat="server">
                                                        <table border="0" cellpadding="0" cellspacing="0" width="236">
                                                            <tr>
                                                                <td class="lbl" class="hiddencol" width="40"></td>
                                                                <td width="196" class="hiddencol">
                                                                    <asp:UpdatePanel ID="uplRequestOn" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:DropDownList ID="cboRequestOn" TabIndex="10" runat="server" CssClass="txtbox"
                                                                                Width="105">
                                                                            </asp:DropDownList>
                                                                        </ContentTemplate>
                                                                    </asp:UpdatePanel>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--Left-->
                                    <!--Right-->
                                    <td width="426" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="426">
                                             <tr>
                                                            <td valign="bottom" height="30">
                                                                <asp:Label ID="lblStatus" runat="server" CssClass="status_lbl"></asp:Label>
                                                            </td>
                                                        </tr>
                                            <tr>
                                                <td height="30" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Reference
                                                </td>
                                                <td width="326">
                                                    <asp:UpdatePanel ID="pnlReference" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:TextBox ID="txtReference" CssClass="txtbox" MaxLength="50" runat="server" Width="256"
                                                                TabIndex="4"></asp:TextBox>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Incharge
                                                </td>
                                                <td width="326">
                                                    <asp:UpdatePanel ID="pnlIncharge" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboIncharge" TabIndex="6" runat="server" CssClass="txtbox"
                                                                Width="260">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Purpose
                                                </td>
                                                <td width="326">
                                                    <asp:UpdatePanel ID="UpnlPurpose" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboPurpose" runat="server" CssClass="txtbox" Width="260" TabIndex="8">
                                                                <asp:ListItem Value="-1">Select</asp:ListItem>
                                                                <asp:ListItem Value="1">For Sale/Purchase</asp:ListItem>
                                                                <asp:ListItem Value="2">Shipment</asp:ListItem>
                                                                <asp:ListItem Value="3">Transfer to branch/head office/consignment</asp:ListItem>
                                                                <asp:ListItem Value="4">For execution of works contract</asp:ListItem>
                                                                <asp:ListItem Value="5">For labour work/processing</asp:ListItem>
                                                                <asp:ListItem Value="6">For processing</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="100">Duration
                                                </td>
                                                <td width="326">
                                                    <asp:TextBox ID="txtDuration" TabIndex="11" runat="server" CssClass="txtbox" MaxLength="50"
                                                        Width="256"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end top-->
                    <!--middle-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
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
                            </table>
                        </td>
                    </tr>
                    <!--end middle-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--left-->
                                    <td width="427" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td class="lbl" width="90">Transport
                                                </td>
                                                <td width="317">
                                                    <asp:TextBox ID="txtTransport" TabIndex="35" runat="server" CssClass="txtbox" MaxLength="50"
                                                        Width="235"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="90">Process To Do
                                                </td>
                                                <td width="317">
                                                    <asp:TextBox ID="txtNatureProcess" TabIndex="37" runat="server" CssClass="txtbox"
                                                        MaxLength="50" Width="235"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="90">Prepared by
                                                </td>
                                                <td>
                                                    <usrctrl:SearchList ID="Preparedby" TabIndex="38" runat="server" DelayTime="250"
                                                        ListHeight="200" UsrCtrlWidth="233" UsrCtrlMaxLength="50" ItemSelectedJsFn=""
                                                        WebFunctionName="fnExecutives" WebServiceName="SearchList"></usrctrl:SearchList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="2"></td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="90">Checked by
                                                </td>
                                                <td>
                                                    <usrctrl:SearchList ID="Checkedby" TabIndex="39" runat="server" DelayTime="250" ListHeight="200"
                                                        UsrCtrlWidth="233" UsrCtrlMaxLength="50" ItemSelectedJsFn="" WebFunctionName="fnExecutives"
                                                        WebServiceName="SearchList"></usrctrl:SearchList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end Left-->
                                    <!--Right-->
                                    <td width="426" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0" width="426">
                                            <tr>
                                                <td class="lbl" width="100">Remarks
                                                </td>
                                                <td width="326">
                                                    <asp:TextBox ID="txtRemarks" TabIndex="40" runat="server" CssClass="txtbox" MaxLength="1000"
                                                        TextMode="multiline" Height="45" Width="256"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end Right-->
                                </tr>
                                <!--Part Number Panel-->
                                <tr>
                                    <td>
                                        <asp:UpdatePanel ID="upnlPartNumber" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="pnlPartNumber" runat="server" CssClass="ANewPartNo">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="410" class="bor_table">
                                                        <tr>
                                                            <td class="head">Available New Part Number
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20">
                                                                <asp:HiddenField ID="hidNewItemID" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidNewPartNumber" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidOLDItemID" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidOLDPartNumber" runat="Server"></asp:HiddenField>
                                                                <asp:HiddenField ID="hidStockFlag" runat="Server" Value="1"></asp:HiddenField>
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
                                                                                        <input id="btnOk" class="btn" onclick="fnPartnoSelect(1);" type="button" value="OK"
                                                                                            runat="Server" style="width: 80px;" tabindex="32" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <input id="btnCancel" class="btn" onclick="fnPartnoSelect(0);" type="button" value="Cancel"
                                                                                            runat="Server" style="width: 80px;" tabindex="33" />
                                                                                    </td>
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
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="400" align="center" class="bor_table">
                                <tr>
                                    <td height="10" colspan="3"></td>
                                </tr>
                                <tr>
                                    <td width="20"></td>
                                    <td width="100">
                                        <asp:CheckBox ID="chkFormJJ" runat="server" CssClass="lbl_chk" Text="Form JJ" TabIndex="41"></asp:CheckBox>
                                    </td>
                                    <td width="120">
                                        <asp:TextBox ID="txtFormJJ" TabIndex="42" runat="server" CssClass="txtbox" MaxLength="50"
                                            Width="100"></asp:TextBox>
                                    </td>
                                    <td width="170">
                                        <div id="div2" runat="server">
                                            <input id="btnFormJJ" class="btn" width="110px" onclick="fnFormJJPrint();" type="button"
                                                value="Print Form JJ" runat="Server" tabindex="43" />
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="5" colspan="3"></td>
                                </tr>
                                <tr class="hiddencol">
                                    <td width="20"></td>
                                    <td width="100">
                                        <asp:CheckBox ID="chkForm57f3" runat="server" CssClass="lbl_chk" Text="Form 57F3"
                                            TabIndex="44"></asp:CheckBox>
                                    </td>
                                    <td width="120">
                                        <asp:TextBox ID="txtForm57f3" TabIndex="45" runat="server" CssClass="txtbox" MaxLength="50"
                                            Width="100"></asp:TextBox>
                                    </td>
                                    <td width="140">
                                        <div id="div1" runat="server">
                                            <input id="btnForm57f3" class="btn" onclick="fnForm57Print();" width="110px" type="button"
                                                value="Print Form 57F3" runat="Server" tabindex="46" />
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="10" colspan="3"></td>
                                </tr>
                            </table>
                            <tr>
                                <td>
                                    <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:HiddenField ID="HidAllowedSNQty" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidStkOutBPack" runat="Server"></asp:HiddenField>
                                            <asp:Panel ID="pnlSerialNo" runat="server" CssClass="serialno">
                                                <table class="bor_table" cellspacing="0" cellpadding="0" width="250" border="0" align="right">
                                                    <tbody>
                                                        <tr>
                                                            <td class="head">Serial No
                                                            </td>
                                                        </tr>
                                                        <tr align="center">
                                                            <td height="20">
                                                                <asp:Panel ID="pnlShowAllItems" Style="display: none" runat="server">
                                                                    <table cellspacing="0" cellpadding="0" width="150" border="0">
                                                                        <tr align="center">
                                                                            <asp:CheckBox ID="chkShowAllBatch" Text="Show All Batch Items" runat="server" CssClass="lbl_red"></asp:CheckBox>
                                                                        </tr>
                                                                    </table>
                                                                </asp:Panel>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <asp:GridView ID="grdSerialNo" runat="server" AutoGenerateColumns="False">
                                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                                    <Columns>
                                                                        <asp:BoundField DataField="VoucherSerialID" HeaderText="StkOutBDetailID" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:BoundField DataField="VoucherDetailID" HeaderText="StkInBDetailID" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:TemplateField HeaderText="SerialListNo">
                                                                            <ItemTemplate>
                                                                                <usrctrl:SearchList ID="UsrCtrlSerialNo" ValidateJsFn="fnSeSNoItemValidation();"
                                                                                    runat="server" WebFunctionName="GetSerialNoDatawithRights" WebServiceName="SearchList"
                                                                                    ItemSelectedJsFn="fnSerialNoselected();" TextOnChangeJSFn="fnSerialNochange();"
                                                                                    DelayTime="250" ListHeight="170" MaxLength="50" UsrCtrlWidth="220"></usrctrl:SearchList>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="SerialNo" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtSerialNo" runat="server" CssClass="txtbox" Width="220" Enabled="false"
                                                                                    MaxLength="50"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Quantity">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtQuantity" runat="server" CssClass="txtbox" Width="75" onkeypress="return PrecessKeyDecimal(this,event)"
                                                                                    MaxLength="9"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="EHSerialID" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtEHSerialID" runat="server" CssClass="txtbox" Width="75" Enabled="false"
                                                                                    MaxLength="9"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:BoundField DataField="HSerialID" HeaderText="HSerialID" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:BoundField DataField="PartNumber" HeaderText="PartNumber" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                        <asp:TemplateField HeaderText="HidQuantity" HeaderStyle-CssClass="hiddencol" ItemStyle-CssClass="hiddencol">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="HidQuantity" runat="server" CssClass="txtbox" Width="75" MaxLength="50"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="New">
                                                                            <ItemTemplate>
                                                                                <asp:Button ID="btnNew" CssClass="btn" CommandName="ADD" OnClientClick="return fnBatch();"
                                                                                    runat="server" Text="New" />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:CommandField ShowDeleteButton="True" HeaderText="Delete"></asp:CommandField>
                                                                    </Columns>
                                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                                </asp:GridView>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="15"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table cellspacing="0" cellpadding="0" width="95" align="center" border="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td>
                                                                                <asp:Button ID="btnSave" runat="server" Text="Add" align="right" CssClass="btn" Width="50"
                                                                                    OnClientClick="fnSnoAdd();"></asp:Button>
                                                                            </td>
                                                                            <td>
                                                                                <asp:Button ID="btnClear" runat="server" Text="Clear" align="right" CssClass="btn"
                                                                                    Width="50" OnClientClick="fnSnoAddClear();"></asp:Button>
                                                                                <%--<input id="btnClear" runat="server" class="btn" width="50" onclick="fnSnoAddClear();" type="button" value="Clear" /></td>--%>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <asp:Label ID="lblQtyErrMsg" class="error_msg" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                        <%--<tr><td height="10"></td></tr>--%>
                                                    </tbody>
                                                </table>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td align="center">
                                    <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False">
                                                <RowStyle CssClass="grd_content"></RowStyle>
                                                <Columns>
                                                    <asp:BoundField DataField="VoucherSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="StkOutBDetailID">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="VoucherDetailID" HeaderStyle-CssClass="hiddencol" HeaderText="StkInBDetailID">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="VoucherID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherID">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="VoucherLineID" HeaderStyle-CssClass="hiddencol" HeaderText="VoucherLineID">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ItemID" HeaderStyle-CssClass="hiddencol" HeaderText="ItemID">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="PartNumber" HeaderText="PartNumber">
                                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="EHSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="EHSerialID">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="HSerialID" HeaderStyle-CssClass="hiddencol" HeaderText="HSerialID">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                        <ItemStyle CssClass="pad_width"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="ICURRENT_AMD" HeaderStyle-CssClass="hiddencol" HeaderText="ICURRENT_AMD">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="HidQuantity" HeaderStyle-CssClass="hiddencol" HeaderText="HidQuantity">
                                                        <ItemStyle CssClass="hiddencol"></ItemStyle>
                                                    </asp:BoundField>
                                                </Columns>
                                                <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td height="5"></td>
                            </tr>
                        </td>
                    </tr>
                    <!--end Bottom-->
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Panel ID="pnlAMDVC" runat="server">
                                <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        <input id="btnChkList" class="btn" onclick="fnChkList();" type="button" value="CheckList"
                                            runat="server" width="70" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
        <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
    </div>
</asp:Content>
