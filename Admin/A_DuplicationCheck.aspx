<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="A_DuplicationCheck.aspx.vb" Inherits="Admin_A_DuplicationCheck" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script>
        function RequestHandlerload() {

        }
        function fnGeneral() {

        }


        function fnclearlbl() {

            var lblmsg = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_LblMessage")
            lblmsg.innerHTML = "";
        }
    </script>
    <script>
        function clearFile() {
            document.getElementById("<%= FileUpload1.ClientID %>").value = "";
        }
</script>

    <%-- Redesign (matches FA/TN_TransactionReconciliation.aspx / BankStatementUpload.aspx).
         Global redesign CSS is css/psi-redesign.css, loaded by the master because this page
         is listed in App_Code/PSIRedesign.vb. Original markup: A_DuplicationCheck.aspx.bak_predesign --%>
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy frame of the layout table. */
        .qtn-app table.qsx-maintable {
            table-layout: fixed;
            width: 100% !important;
            background: transparent !important;
            border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important;
            backdrop-filter: none !important;
        }

        /* Header buttons: Upload File (green) and Reset (white outline). */
        .qtn-app .qsx-header__actions { display: flex; align-items: center; gap: 6px; }
        .qtn-app .qsx-header__actions .btn {
            height: 26px !important;
            width: auto !important;
            min-width: 60px;
            padding: 0 12px !important;
            font-size: var(--qs-fs-sm) !important;
            border-radius: var(--qs-r-sm) !important;
            border: 1px solid rgba(255, 255, 255, .35) !important;
            background: rgba(255, 255, 255, .15) !important;
            color: #ffffff !important;
            box-shadow: none !important;
        }

            .qtn-app .qsx-header__actions input[id$="BtnUpload"] {
                background: linear-gradient(135deg, #15803d 0%, #16a34a 100%) !important;
                border-color: transparent !important;
            }

        /* Upload strip: Choose Form, Branch and the file picker on one centred line. */
        .qtn-app .qsx-filterbar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: center;
            gap: 10px 28px;
            padding: 6px 0;
        }

            .qtn-app .qsx-filterbar .qsx-filter {
                display: inline-flex;
                align-items: center;
                gap: 8px;
            }

            .qtn-app .qsx-filterbar select.txtbox {
                height: 28px;
                min-width: 160px;
            }

            .qtn-app .qsx-filterbar input[type="file"] {
                font-family: var(--qs-font);
                font-size: var(--qs-fs-sm);
                color: var(--qs-text);
            }

                .qtn-app .qsx-filterbar input[type="file"]::file-selector-button {
                    height: 28px;
                    padding: 0 14px;
                    margin-right: 10px;
                    border: none;
                    border-radius: var(--qs-r-sm);
                    background: var(--qs-grad-primary);
                    color: #ffffff;
                    font-family: var(--qs-font);
                    font-weight: 600;
                    cursor: pointer;
                }

        .qtn-app .qsx-msg { text-align: center; margin-top: 8px; }
        .qtn-app .qsx-msg span:empty { display: none; }

        /* Possible-duplicate list (shown after an upload finds matches). */
        .qtn-app .qsx-pending { margin-top: 10px; }
        .qtn-app .qsx-pending:not(:has(table, span:not(:empty), input)) { display: none; }
        .qtn-app .qsx-pending table td { padding: 8px 10px !important; border-top: 1px solid var(--qs-border-soft, #e2e8f0) !important; }
        .qtn-app .qsx-pending .btn,
        .qtn-app .qsx-pendingbar .btn { height: 26px; min-width: 60px; padding: 0 12px; margin-left: 4px; }
        .qtn-app .qsx-pendingbar { text-align: center; margin-top: 10px; }
    </style>

    <div id="qsxFitRoot">
        <div class="qsx-page qtn-app">
            <%-- Blue page-header card (matches Transaction Reconciliation). Upload File /
                 Reset were moved up here. --%>
            <div class="qsx-header">
                <div class="qsx-header__left">
                    <div class="qsx-header__icon">&#128228;</div>
                    <div>
                        <div class="qs-title"><asp:Literal ID="litPageTitle" runat="server" Text="Bill Upload"></asp:Literal></div>
                        <div class="qs-subtitle">Admin / Digital Bill Vouching</div>
                    </div>
                </div>
                <div class="qsx-header__right">
                    <div class="qsx-header__actions">
                        <asp:Button ID="BtnUpload" runat="server" CssClass="btn" TabIndex="4" Text="Upload File" />
                        <asp:Button ID="btnreset" runat="server" CssClass="btn" TabIndex="4" Text="Reset" />
                    </div>
                </div>
            </div>
    <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table qsx-maintable">
        <tr style="display: none;">
            <td class="head">Bill Upload
            </td>
        </tr>
        <tr>
            <td>
                  <asp:HiddenField id="HidRights" runat="server" />
            </td>
        </tr>
        <!--upload-->
        <tr>
            <td>
                <div class="qs-card qs-gap qsx-headcard">
                    <div class="qs-section-hd">
                        <div class="qs-section-hd__dot"></div>
                        Upload</div>
                    <div class="qs-card__body">
                        <div class="qsx-filterbar">
                            <div class="qsx-filter">
                                <asp:Label ID="lblName" Text="Choose Form" runat="server" CssClass="qs-label"></asp:Label>
                                <asp:DropDownList ID="DdlFormList" CssClass="txtbox" TabIndex="1" runat="server" onchange="fnclearlbl();">
                                    <%--[RP_00172_S_FormName_PdfUpload],Table -UploadedFiles,[tmImageProcessedManager]--%>
                                    <asp:ListItem Text="Voucher" Value="150"></asp:ListItem>
                                    <asp:ListItem Text="Sales Order" Value="130"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="qsx-filter">
                                <asp:Label ID="lblBranch" Text="Branch" runat="server" CssClass="qs-label"></asp:Label>
                                <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" onchange="fnclearlbl();" TabIndex="2" Width="272"></asp:DropDownList>
                            </div>
                            <asp:FileUpload ID="FileUpload1" TabIndex="3" runat="server" AllowMultiple="true" onchange="fnclearlbl();" />
                        </div>
                        <div class="qsx-msg">
                            <asp:Label ID="LblMessage" runat="server" ForeColor="Red"></asp:Label>
                        </div>
                        <div class="qsx-pending">
                            <asp:Label ID="LblPendingNote" runat="server" ForeColor="#b35c00" Visible="false"
                                Text="These file(s) look like bills already uploaded. View the uploaded file, then click Upload if it is a different bill or Cancel to skip it."></asp:Label>
                            <asp:Repeater ID="RptPending" runat="server">
                                <HeaderTemplate>
                                    <table border="0" cellpadding="4" cellspacing="0" width="100%">
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td align="left" style="color: #b35c00; border-top: 1px solid #ccc">
                                            <%# Eval("Message") %>
                                        </td>
                                        <td align="right" style="border-top: 1px solid #ccc; white-space: nowrap">
                                            <asp:HyperLink ID="LnkViewFile" runat="server" Text="View uploaded file" Target="_blank"
                                                NavigateUrl='<%# "A_DuplicationCheck.aspx?ViewFileID=" & Eval("MatchFileID") %>'
                                                Visible='<%# CInt(Eval("MatchFileID")) > 0 %>'></asp:HyperLink>
                                            <asp:Button ID="BtnUploadOne" runat="server" CssClass="btn" Text="Upload" CommandName="Upload" CommandArgument='<%# Eval("PendingKey") %>' />
                                            <asp:Button ID="BtnDiscardOne" runat="server" CssClass="btn" Text="Cancel" CommandName="Discard" CommandArgument='<%# Eval("PendingKey") %>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                    </table>
                                </FooterTemplate>
                            </asp:Repeater>
                            <div class="qsx-pendingbar">
                                <asp:Button ID="BtnUploadAnyway" runat="server" CssClass="btn" Text="Upload all" Visible="false" />
                                <asp:Button ID="BtnDiscard" runat="server" CssClass="btn" Text="Cancel all" Visible="false" />
                            </div>
                        </div>
                    </div>
                </div>
            </td>
        </tr>
        <!--end upload-->
    </table>
        </div>
    </div>
    <%-- /qsx-page /qsxFitRoot --%>
</asp:Content>
