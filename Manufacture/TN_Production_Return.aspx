<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_Production_Return.aspx.vb" Inherits="Service_TN_Production_Return"
    Title="Production Return" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Manufacture.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' type="text/jscript" src="../js/ideavalidation.js"></script>

    <script language='javascript' type="text/jscript" src="../js/calendar.js"></script>

    <script language='javascript' type="text/jscript" src="../js/calendar-en.js"></script>

    <script language='javascript' type="text/jscript" src="../js/calendar-setup.js"></script>

    <script language='javascript' type="text/jscript" src="../js/ProductionReturn.js?v=2.2"></script>

    <script language='javascript' type="text/jscript" src="../js/UsrCtrl.js"></script>

    <script language='javascript' type="text/jscript" src="../js/UOMConversion.js"></script>

    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="../webservice/ProductionReturnService.asmx" />
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr>
                        <td class="head">
                            Production Return
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:HiddenField ID="hidspiss" runat="server" />
                            <asp:HiddenField ID="hidFillInfo" runat="server" />
                            <asp:HiddenField ID="hidFillInfo1" runat="server" />
                            <asp:HiddenField ID="hidqtyoverride" runat="server" />
                            <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidjobno" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidjobid" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chk" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidJob_chkpop" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFormat" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hiduomscale" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidyear" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="HidPopUp" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_JobDate" runat="server"></asp:HiddenField>
                            <asp:HiddenField ID="hid_ItemId" runat="server"></asp:HiddenField>
                                <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        </td>
                    </tr>
                    <!--Top-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--Left-->
                                    <td width="427">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td width="85">
                                                </td>
                                                <td colspan="3" width="342">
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
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="80">
                                                    V.No
                                                </td>
                                                <td width="100">
                                                    <asp:TextBox ID="txtVNo" TabIndex="1" runat="server" Width="100" CssClass="txtbox"
                                                        Enabled="false"></asp:TextBox>
                                                </td>
                                                <td class="lbl" width="50">
                                                    Date
                                                </td>
                                                <td width="197">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <table>
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtreqdt" TabIndex="2" runat="server" CssClass="txtbox_disable"
                                                                Enabled="false" MaxLength="50" BorderWidth="1px"></asp:TextBox>&nbsp;
                                                                    </td>
                                                                    <td style="padding-bottom: 20px;">
                                                                       <div style="position: absolute" id="divdt" runat="server">
                                                                    <button id="btnreqdt" class="btn" tabindex="3" type="reset" causesvalidation="false">
                                                                        ...</button>
                                                            </div>
                                                                </tr>
                                                            </table>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="2" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Stock Point
                                                </td>
                                                <td colspan="3">
                                                    <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboStockPoint" TabIndex="5" runat="server" Width="261" CssClass="txtbox">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="3" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    <asp:Label ID="lblJobNo" Width="65" runat="server" Text="Issue No"></asp:Label>
                                                </td>
                                                <td colspan="3">
                                                    <usrctrl:SearchList ID="usrctrlIssueNo" TabIndex="7" runat="server" MaxLength="50"
                                                        UsrCtrlWidth="100" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnFill();"
                                                        WebServiceName="ProductionReturnService" WebFunctionName="GetIssueNo" ValidateJsFn="fnValidateSDNO()">
                                                    </usrctrl:SearchList>
                                                </td>
                                                <td width="105">
                                                    <div id="divjobno" runat="server" visible="false">
                                                        <button id="btn_Jobno" class="btn" onclick="fnSelectPINO();" type="submit" causesvalidation="false"
                                                            tabindex="8">
                                                            LOAD</button>
                                                    </div>
                                                    <asp:HiddenField ID="txt_jobid" runat="server"></asp:HiddenField>
                                                </td>
                                                <tr>
                                                    <td colspan="3">
                                                        <asp:Label ID="lblmsg" runat="server" CssClass="lbl_red"></asp:Label>
                                                    </td>
                                                </tr>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Left-->
                                    <!--Right-->
                                    <td width="426">
                                        <table border="0" cellpadding="0" cellspacing="0" width="426">
                                            <tr>
                                                <td height="27">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Reference
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtReference" TabIndex="4" runat="server" Width="250" CssClass="txtbox"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="2" colspan="2">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Returned By
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="pnlReturnedBy" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboReturnedBy" TabIndex="6" runat="server" CssClass="txtbox"
                                                                Width="255">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="2" colspan="2">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Received By
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="pnlReceivedBy" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboReceivedBy" TabIndex="9" runat="server" CssClass="txtbox"
                                                                Width="255">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--End Top-->
                    <!--Middle-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <td height="10">
                                    </td>
                                </tr>
                                <tr bgcolor="#99CCFF" height="25">
                                    <td width="853">
                                        <table border="0" cellpadding="0" cellspacing="0" width="853">
                                            <tr>
                                                <td width="170">
                                                    <asp:UpdatePanel ID="UpdatepanelAgainst" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="Panel1" runat="server">
                                                                <table border="0" cellpadding="5" cellspacing="0" width="170">
                                                                    <tr>
                                                                        <td width="170">
                                                                            <asp:Label ID="lblAgainst1" Font-Size="Small" runat="server" Text="" Font-Name="Tahoma"
                                                                                Font-Bold="true"></asp:Label>
                                                                            <asp:HiddenField ID="hid_Against" runat="server"></asp:HiddenField>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td width="150">
                                                    <asp:UpdatePanel ID="pnlShift" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="shiftPanel" runat="server">
                                                                <table border="0" cellpadding="5" cellspacing="0" width="150">
                                                                    <tr>
                                                                        <td width="150">
                                                                            <asp:Label ID="lblShift1" Font-Size="small" runat="server" Text="" Font-Name="Tahoma"
                                                                                Font-Bold="true"></asp:Label>
                                                                        </td>
                                                                        <asp:UpdatePanel ID="UpdatepanelShift" runat="server" UpdateMode="conditional">
                                                                            <ContentTemplate>
                                                                                <asp:Panel ID="Panel5" runat="server">
                                                                                    <td>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td width="266">
                                                    <asp:UpdatePanel ID="pnlResource" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="ResourcePanel" runat="server">
                                                                <table border="0" cellpadding="5" cellspacing="0" width="266">
                                                                    <tr>
                                                                        <td width="266">
                                                                            <asp:Label ID="lblResource1" Font-Size="small" runat="server" Text="" Font-Name="Tahoma"
                                                                                Font-Bold="true"></asp:Label>
                                                                        </td>
                                                                        <asp:UpdatePanel ID="UpdatepanelResource" runat="server" UpdateMode="conditional">
                                                                            <ContentTemplate>
                                                                                <asp:Panel ID="Panel4" runat="server">
                                                                                    <td>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td width="266">
                                                    <asp:UpdatePanel ID="pnlStage" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="StagePanel" runat="server">
                                                                <table border="0" cellpadding="5" cellspacing="0" width="266">
                                                                    <tr>
                                                                        <td width="266">
                                                                            <asp:Label ID="lblStage1" Font-Size="small" runat="server" Text="" Font-Name="Tahoma"
                                                                                Font-Bold="true"></asp:Label>
                                                                        </td>
                                                                        <asp:UpdatePanel ID="UpdatepanelStage" runat="server" UpdateMode="conditional">
                                                                            <ContentTemplate>
                                                                                <asp:Panel ID="Panel3" runat="server">
                                                                                    <td>
                                                                                    </td>
                                                                                </asp:Panel>
                                                                            </ContentTemplate>
                                                                        </asp:UpdatePanel>
                                                                    </tr>
                                                                </table>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="15">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="upnlGrdJobDet" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:GridView runat="server" ID="grdJobDetails" AutoGenerateColumns="false">
                                                    <Columns>
                                                        <asp:BoundField HeaderText="ItemName" DataField="Name" ShowHeader="True">
                                                            <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle"></ItemStyle>
                                                        </asp:BoundField>
                                                        <asp:BoundField HeaderText="Batch Qty" DataField="Quantity" ShowHeader="True">
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                                        </asp:BoundField>
                                                    </Columns>
                                                    <RowStyle CssClass="grd_content"></RowStyle>
                                                    <HeaderStyle CssClass="grd_head"></HeaderStyle>
                                                    <AlternatingRowStyle CssClass="grd_altcolrs"></AlternatingRowStyle>
                                                </asp:GridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:UpdatePanel ID="upnlGrid" runat="server" UpdateMode="conditional">
                                            <ContentTemplate>
                                                <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--End Middle-->
                    <!--Bottom-->
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="853">
                                <tr>
                                    <!--Left-->
                                    <td width="427">
                                        <table border="0" cellpadding="0" cellspacing="0" width="427">
                                            <tr>
                                                <td class="lbl" width="78">
                                                    Remarks
                                                </td>
                                                <td width="349">
                                                    <asp:UpdatePanel ID="UpdatepanelRemark" runat="server" UpdateMode="conditional">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="Panel2" runat="server">
                                                                <asp:TextBox ID="txtRemarks" TabIndex="40" runat="server" Width="257" CssClass="txtbox"
                                                                    TextMode="MultiLine" Height="40"></asp:TextBox>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--End Left-->
                                    <!--Right-->
                                    <td width="426">
                                    </td>
                                    <!--End Right-->
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            </asp:Panel>
                        </td>
                    </tr>
                    <!--End Bottom-->
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    </div>
    <br />
</asp:Content>
