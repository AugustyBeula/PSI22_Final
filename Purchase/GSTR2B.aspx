<%@ Page Title="GSTR2B Download" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="GSTR2B.aspx.vb" Inherits="Purchase_GSTR2B" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/GSTR2B.js?v=2.6" type="text/javascript"></script>

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <%--<asp:ServiceReference Path="~/WebService/GSTR2BService.asmx"></asp:ServiceReference>--%>
        </Services>
    </asp:ScriptManager>

    <!-- Redesign: qsx header and one card (Return Period, Request for OTP / Reset, message), OTP popup as a
         centred card. Original markup: GSTR2B.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        .qtn-app .qsx-filtercard { display: block !important; position: relative; z-index: 20; overflow: visible !important; }
        .qtn-app .qsx-filtercard .qs-card__body { overflow: visible !important; }
        .qtn-app .g2b-card { max-width: 520px; margin-left: auto; margin-right: auto; }
        .qtn-app .g2b-grid.qrg-fgrid { grid-template-columns: max-content 160px; justify-content: center; column-gap: 14px; }
        .qtn-app .g2b-grid select.txtbox { width: 100% !important; height: 30px; box-sizing: border-box; }
        /* Buttons sized like the header Save / List / Reset buttons on the master pages. */
        .qtn-app .g2b-card .qrg-actions .btn,
        .fullscreenfadeReqOTP .g2b-pop__ft .btn {
            height: 26px !important; min-width: 60px; width: auto !important;
            padding: 0 12px !important; font-size: var(--qs-fs-sm, 12px) !important;
            line-height: 24px !important; border-radius: var(--qs-r-sm, 6px) !important;
            margin: 0 3px !important; box-sizing: border-box;
        }
        .qtn-app .g2b-msg { text-align: center; margin-top: 10px; }
        .qtn-app .g2b-msg .error_msg:empty { display: none; }

        /* OTP popup: dim the page and centre a card on it (stylz.css offsets it with fixed padding). */
        .fullscreenfadeReqOTP { padding: 0 !important; overflow-y: auto !important; }
        .fullscreenfadeReqOTP #ReqOTPPop { width: 320px; max-width: calc(100% - 32px); margin: 18vh auto 0; }
        .fullscreenfadeReqOTP .g2b-pop {
            background: #fff; border-radius: 12px; overflow: hidden;
            box-shadow: 0 18px 48px rgba(15, 23, 42, .28); font-family: inherit;
        }
        .fullscreenfadeReqOTP .g2b-pop__hd {
            background: #24598c; color: #fff; font-weight: 700; font-size: 14px;
            padding: 12px 16px;
        }
        .fullscreenfadeReqOTP .g2b-pop__body { padding: 20px 16px 8px; display: flex; align-items: center; justify-content: center; gap: 10px; }
        .fullscreenfadeReqOTP .g2b-pop__body .lbl { font-weight: 600; }
        .fullscreenfadeReqOTP .g2b-pop__body input.txtbox {
            width: 150px; height: 32px; box-sizing: border-box; border-radius: 6px;
            text-align: center; letter-spacing: 4px; font-size: 15px;
        }
        .fullscreenfadeReqOTP .g2b-pop__ft { padding: 12px 16px 18px; text-align: center; }
    </style>

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <div style="display: none;">
                <asp:HiddenField ID="hidtxn" runat="server" />
            </div>

            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128229;</div>
                        <div>
                            <div class="qs-title">GSTR2B Download</div>
                            <div class="qs-subtitle">Purchase</div>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-filtercard g2b-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Return Period</div>
                    <div class="qs-card__body">
                        <div class="qrg-fgrid g2b-grid">
                            <span class="qs-label">Rtn Prd</span>
                            <div>
                                <asp:UpdatePanel ID="upnlddlrtrnprd" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlRtrnPrd" TabIndex="1" runat="server" CssClass="txtbox" Width="95"></asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <asp:UpdatePanel ID="upnlbtnReqOTP" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                            <ContentTemplate>
                                <div class="qrg-actions">
                                    <asp:Button ID="btnRequestOTP" Text="Request for OTP" TabIndex="2" runat="server" CssClass="btn" OnClientClick="return fnRequestOTP();" />
                                    <asp:Button ID="btnreset" Text="Reset" TabIndex="3" runat="server" CssClass="btn" OnClientClick="return fnReset();" />
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="g2b-msg">
                            <asp:UpdatePanel ID="Upnlmsg" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>
                                    <asp:Label ID="lblmsg" CssClass="error_msg" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
            </div>

            <div class="fullscreenfadeReqOTP" style="display: none; overflow-y: scroll;">
                <div id="ReqOTPPop">
                    <asp:Panel ID="pnlReqOTP" runat="server" CssClass="ReqOTPPop">
                        <div class="g2b-pop">
                            <div class="g2b-pop__hd">Enter OTP</div>
                            <div class="g2b-pop__body">
                                <asp:Label ID="lblReqOTP" Text="OTP" runat="server" CssClass="lbl"></asp:Label>
                                <asp:TextBox ID="txtReqOTP" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" MaxLength="6"
                                    runat="server" TabIndex="4" CssClass="txtbox"></asp:TextBox>
                            </div>
                            <div class="g2b-pop__ft">
                                <asp:Button ID="btnReqOTPAdd" runat="server" TabIndex="5" Width="45" CssClass="btn" Text="OK"
                                    OnClientClick="return btnGetOTPOK();"></asp:Button>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>