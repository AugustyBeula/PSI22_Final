<%@ Page Title="Digital Bill Vouching" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="TN_DigitalBillVouching.aspx.vb" Inherits="FA_TN_DigitalBillVouching" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%-- stylz.css is already loaded (versioned) by the master; a second un-versioned
         link here served a STALE cached copy that overrode the fresh one, so CSS
         updates (e.g. the pulsing count badge) didn't appear on this page. Removed. --%>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>

        </Services>
    </asp:ScriptManager>
    <script>
        // Transaction.master's <body onload> calls RequestHandlerload();fnGeneral();
        // This hub page includes no item-search control / grid JS that defines them,
        // so without these stubs the onload chain throws "... is not defined".
        function RequestHandlerload() { }
        function fnGeneral() { }
        window.addEventListener("focus", function () {
            location.reload();
        });
        function billuploadClick() {
            window.open("../Admin/A_DuplicationCheck.aspx", "_blank");
        }
        function billVouchingClick() {
            window.open("../Admin/AM_UploadedFilesaspx.aspx", "_blank");
        }
        function VoucherApprovalClick() {
            window.open("../Admin/AM_PendingVoucherFiles.aspx", "_blank");
        }
        function ReportClick() {
            window.open("../Reports/RP_VoucherUploadRegister.aspx", "_blank");
        }
    </script>
    <asp:UpdatePanel ID="uplMain" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
        <ContentTemplate>
            <table class="bor_table qsx-hub" align="center" cellspacing="0" cellpadding="0" width="1200px" border="0">
                <tbody>
                    <tr>
                        <td class="head">Digital Bill Vouching
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                            <asp:HiddenField ID="HidRights" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table border="0" cellpadding="0" cellspacing="0" width="600" align="center">
                                <tr>
                                    <td width="20"></td>
                                    <!--left-->
                                    <td width="252" valign="top" align="center">
                                        <table border="0" cellpadding="0" cellspacing="0" width="252">
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" width="232" align="center" class="bor_table" style="background-color: #FFFFFF; border-radius: 5px">
                                                        <tr>
                                                            <td class="head">Bill Upload
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">                                                           
                                                                <asp:Button runat="server" ID="btnbillupload" Text="Bill Upload" OnClientClick="billuploadClick();" CssClass="btn" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="30"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="padding-left: 15px">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="232" align="center" class="bor_table" style="background-color: #FFFFFF; border-radius: 5px">
                                                        <tr>
                                                            <td class="head">Bill Vouching
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" style="padding-left: 50px">
                                                                <div style="display: flex; align-items: center;">
                                                                    <asp:Button runat="server" ID="btnbillvouching" Text="Bill Vouching" OnClientClick="billVouchingClick();" CssClass="btn" />
                                                                    <img src="../images/Remaining.gif" height="20" width="40" />&nbsp&nbsp    
                                                                    <asp:Label ID="lblBillVouchingCount" class="error_msg" runat="server"></asp:Label>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="30"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="padding-left: 15px">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="232" align="center" class="bor_table" style="background-color: #FFFFFF; border-radius: 5px">
                                                        <tr>
                                                            <td class="head">Voucher Approvals
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="20"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center" style="padding-left: 35px">
                                                                <div style="display: flex; align-items: center;">
                                                                    <asp:Button runat="server" ID="btnVoucherApprovals" Text="Voucher Approvals" OnClientClick="VoucherApprovalClick();" CssClass="btn" />
                                                                    <img src="../images/Remaining.gif" height="20" width="40" />&nbsp&nbsp     
                                                                     <asp:Label ID="lblVoucherApprovals" class="error_msg" runat="server"></asp:Label>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="30"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td style="padding-left: 15px">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="232" align="center" class="bor_table" style="background-color: #FFFFFF; border-radius: 5px">
                                                        <tr>
                                                            <td class="head">Reports
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                           <td height="20"></td>
                                                        </tr>
                                                        <tr>
                                                            <td align="center">
                                                                <asp:Button runat="server" ID="BtnReport" Text="Digital Bill Vouching Register" OnClientClick="ReportClick();" CssClass="btn" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td height="30"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="10"></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                </tbody>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>

