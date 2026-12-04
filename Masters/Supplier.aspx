<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="Supplier.aspx.vb" Inherits="Masters_Supplier" Title="Supplier" %>

<%@ Register TagPrefix="usrctrl" TagName="communicationdetails" Src="~/Usr_Ctrl/communicationdetails.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <script language='javascript' type='text/javascript' src='../js/ideavalidation.js'></script>

    <script language='javascript' type='text/javascript' src='../js/supplier.js?V=1.5.5'></script>


    <!-- Redesign: same look as Masters/Customer.aspx (qsx header + card).
         Original markup: Supplier.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-sup-card { width: fit-content; min-width: 760px; max-width: 100%; margin-left: auto; margin-right: auto; box-sizing: border-box; }
        .qtn-app .qsx-sup-card > .qs-card__body { padding: 8px 22px 18px; --qsx-cols: 100px 181px 50px 190px; }
        .qtn-app .qsx-sup-sub {
            display: flex; align-items: center; gap: 8px; margin: 10px 0 8px;
            font-family: var(--qs-font); font-size: 12px; font-weight: 700; letter-spacing: .04em; text-transform: uppercase; color: #24598c;
        }
        .qtn-app .qsx-sup-sub::after { content: ""; flex: 1 1 auto; height: 1px; background: #d6e2ee; }
        .qtn-app .qsx-sup-block { width: max-content; max-width: 100%; margin-left: auto; margin-right: auto; }

        /* label | box grid (Name, Website, Registration Details) */
        .qtn-app .qsx-cr-grid { display: grid; grid-template-columns: var(--qsx-cols); column-gap: 10px; row-gap: 8px; align-items: center; }
        .qtn-app .qsx-cr-span3 { grid-column: 2 / -1; }
        .qtn-app .qsx-cr-l, .qtn-app .qsx-cr-l span {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label);
        }
        .qtn-app .qsx-cr-l { text-align: right; line-height: 1.25; white-space: nowrap; }
        .qtn-app .qsx-cr-c { min-width: 0; display: flex; align-items: center; gap: 8px; min-height: 28px; }
        .qtn-app .qsx-cr-c input[type="text"], .qtn-app .qsx-cr-c select { width: 100% !important; height: 26px; box-sizing: border-box; }
        .qtn-app .qsx-cr-pair input[type="text"] { flex: 1 1 0; }
        .qtn-app .qsx-cr-pair > span, .qtn-app .qsx-cr-unit > span { color: #64748b; }
        .qtn-app .qsx-cr-c input[id$="txtSupplierId"] { flex: 0 0 auto; width: 80px !important; }
        .qtn-app .qsx-cr-c input[id$="txtName"] { flex: 1 1 auto; }
        .qtn-app .qsx-cr-c input[id$="txtDiscount"] { flex: 0 0 auto; width: 85px !important; }
        .qtn-app .qsx-cr-c:has([id$="btnGSTValid"]) { overflow: visible; }
        .qtn-app .qsx-cr-c input[id$="txt_GSTNo"] { flex: 1 1 auto; width: auto !important; min-width: 0; }
        .qtn-app .qsx-cr-c input[id$="btnGSTValid"] { height: 26px !important; padding: 0 12px !important; line-height: 24px; box-sizing: border-box; flex: 0 0 auto; margin: 0 !important; }
        .qtn-app .qsx-sup-card .lblchkbox { white-space: nowrap; }
        .qtn-app .qsx-sup-card .lblchkbox label {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label); margin-left: 4px;
        }
        .qtn-app .qsx-sup-card input[type="checkbox"] { accent-color: #24598c; vertical-align: middle; }

        /* Communication Details user control: same label | box rows */
        .qtn-app .qsx-sup-comm > table, .qtn-app .qsx-sup-comm > table > tbody { display: block; width: 100% !important; }
        .qtn-app .qsx-sup-comm tr:not(:has(> td.lbl)) { display: none; }
        .qtn-app .qsx-sup-comm tr:has(> td.lbl) {
            display: grid; grid-template-columns: var(--qsx-cols); column-gap: 10px; align-items: center;
            min-height: 26px; margin-bottom: 8px; width: max-content;
        }
        .qtn-app .qsx-sup-comm td { display: block; padding: 0 !important; width: auto !important; min-width: 0; }
        .qtn-app .qsx-sup-comm td[colspan="3"] { grid-column: 2 / -1; }
        .qtn-app .qsx-sup-comm td.lbl {
            text-align: right !important; white-space: nowrap; background: none !important;
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); font-weight: 600; color: var(--qs-text-label);
        }
        .qtn-app .qsx-sup-comm input[type="text"] { width: 100% !important; height: 26px; box-sizing: border-box; }

        /* txtbox_name is not in the theme's input list; style it the same */
        .qtn-app .qsx-sup-card input.txtbox_name {
            font-family: var(--qs-font); font-size: var(--qs-fs-sm); color: var(--qs-text);
            background: var(--qs-surface-raised); border: 1.5px solid var(--qs-border); border-radius: var(--qs-r-sm);
            box-shadow: var(--qs-shadow-inset); outline: none; padding: 0 8px; height: 26px; box-sizing: border-box;
        }
        .qtn-app .qsx-sup-card input.txtbox_name:focus { border-color: var(--qs-accent); box-shadow: var(--qs-focus-ring), var(--qs-shadow-inset); }

        /* Contact Details grid: steel-blue header like the other grids */
        .qtn-app .qsx-sup-contact { margin: 16px 0 4px; display: flex; justify-content: flex-start; }
        .qtn-app .qsx-sup-card .lbl_gridHeading { font-family: var(--qs-font); font-size: 12px; font-weight: 700; letter-spacing: .04em; color: #24598c; text-transform: uppercase; }
        .qtn-app .qsx-sup-card .grd_head, .qtn-app .qsx-sup-card .grd_head td, .qtn-app .qsx-sup-card .grd_head th {
            background: #24598c !important; background-image: none !important; color: #fff !important; border-color: #3a6d9e !important;
            font-family: var(--qs-font); font-size: 12px; font-weight: 600;
        }
        .qtn-app .qsx-sup-card .grd_content > td { background: #fff; }
        .qtn-app .qsx-sup-card .grd_altcolrs > td { background: #e8f1fb; }
    </style>
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SupplierService.asmx" />
        </Services>
        <Scripts>
        </Scripts>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="true"
        runat="server">
        <ContentTemplate>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128666;</div>
                        <div>
                            <div class="qs-title">Supplier</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-sup-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Supplier Details</div>
                    <div class="qs-card__body">
                        <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidpopup" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hid_country" runat="server"></asp:HiddenField>
                        <asp:TextBox ID="txt_id" runat="server" Visible="false"></asp:TextBox>
                        <asp:HiddenField ID="hidSupplierid" runat="server"></asp:HiddenField>
                        <input id="hid_id" type="hidden" runat="server" />
                        <asp:HiddenField ID="hidIsValidGST" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="hidStateCode" runat="server" />  
                         <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                        <!-- Name + Communication Details + Website -->
                        <div class="qsx-sup-block">
                            <div class="qsx-cr-grid">
                                <div class="qsx-cr-l">Name</div>
                                <div class="qsx-cr-c qsx-cr-span3">
                                    <asp:TextBox ID="txtName" runat="server" MaxLength="90" CssClass="txtbox_name" TabIndex="1"
                                        Width="255"></asp:TextBox>
                                    <asp:TextBox ID="txtSupplierId" runat="server" CssClass="txtbox_bold" Width="68"
                                        Enabled="false"></asp:TextBox>
                                    <div id="divActive" runat="server">
                                        <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Visible="false"
                                            Text="Active?" TabIndex="2"></asp:CheckBox>
                                    </div>
                                </div>
                            </div>
                            <div class="qsx-sup-sub">Communication Details</div>
                            <div class="qsx-sup-comm">
                                <usrctrl:communicationdetails ID="ctrlcommunicationdetails" runat="server"></usrctrl:communicationdetails>
                            </div>
                            <div class="qsx-cr-grid">
                                <div class="qsx-cr-l">Website</div>
                                <div class="qsx-cr-c qsx-cr-span3">
                                    <asp:TextBox ID="txtWebsite" runat="server" CssClass="txtbox" Width="328" TabIndex="15"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <!-- Contact Details -->
                        <div class="qsx-sup-contact">
                            <asp:HiddenField ID="HiddenSecondLevel" runat="server"></asp:HiddenField>
                            <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                        </div>

                        <!-- Government Registrations Details -->
                        <div class="qsx-sup-block">
                            <div class="qsx-sup-sub">Government Registrations Details</div>
                            <div class="qsx-cr-grid">
                                <div class="qsx-cr-l">TIN No / CST</div>
                                <div class="qsx-cr-c qsx-cr-span3 qsx-cr-pair">
                                    <asp:TextBox ID="txtTinNO" TabIndex="28" MaxLength="50" runat="server" CssClass="txtbox_no"
                                        Width="156"></asp:TextBox><span>/</span><asp:TextBox ID="txtCST" runat="server" TabIndex="29"
                                            MaxLength="50" CssClass="txtbox_no" Width="156"></asp:TextBox>
                                </div>

                                <div class="qsx-cr-l"><asp:Label ID="lblSchme" runat="server" Text="GST Scheme"></asp:Label></div>
                                <div class="qsx-cr-c">
                                    <asp:DropDownList ID="ddl_GSTScheme" runat="server" CssClass="txtbox" onchange="GSTSchemeChanged()" Width="150" TabIndex="30">
                                        <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Composition" Value="2" ></asp:ListItem>
                                        <asp:ListItem Text="UnRegistered" Value="3" ></asp:ListItem>
                                        <asp:ListItem Text="Overseas" Value="4" ></asp:ListItem>
                                        <asp:ListItem Text="SEZ" Value="5" ></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="qsx-cr-l"></div>
                                <div class="qsx-cr-c"></div>

                                <div class="qsx-cr-l"><asp:Label ID="lbl_states" runat="server" Text="State"></asp:Label></div>
                                <div class="qsx-cr-c">
                                    <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="150" TabIndex="30" onchange="fnStateChange();">
                                    </asp:DropDownList>
                                </div>
                                <div class="qsx-cr-l"><asp:Label ID="lbl_PanNo" runat="server" Text="PAN No"></asp:Label></div>
                                <div class="qsx-cr-c">
                                    <asp:TextBox ID="txt_PANNo" TabIndex="31" runat="server" MaxLength="10" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                        Width="150"></asp:TextBox>
                                </div>

                                <div class="qsx-cr-l"></div>
                                <div class="qsx-cr-c">
                                    <asp:CheckBox ID="chkGST" runat="server" CssClass="lblchkbox" Text="GST Exempted"
                                        TabIndex="32" onclick="FnChkGSTChanged();"></asp:CheckBox>
                                </div>
                                <div class="qsx-cr-l"></div>
                                <div class="qsx-cr-c"></div>

                                <div class="qsx-cr-l"><asp:Label ID="lblARN" runat="server" Text="ARN No"></asp:Label></div>
                                <div class="qsx-cr-c">
                                    <asp:TextBox ID="txt_ARNNo" TabIndex="33" runat="server" MaxLength="15" CssClass="txtbox " onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                        Width="150"></asp:TextBox>
                                </div>
                                <div class="qsx-cr-l"><asp:Label ID="lbl_GST" runat="server" Text="GST No"></asp:Label></div>
                                <div class="qsx-cr-c">
                                    <asp:TextBox ID="txt_GSTNo" TabIndex="34" runat="server" MaxLength="15" CssClass="txtbox " onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                        Width="150" onkeyup="GSTNoOnchange();"></asp:TextBox>
                                    <asp:Button id="btnGSTValid" runat="server" Text="Validate" CssClass="btn" tabindex="50" OnClientClick="fnGSTPopUp();" />
                                    <div id="divProgress" style="position: absolute" runat="server">
                                        <asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:UpdateProgress id="UpdateProgress1" runat="server">
                                                    <ProgressTemplate>
                                                        <div id="processMessage">
                                                            Validating...<br />
                                                            <br />
                                                            <img src="../images/Progress.gif" alt="" />&nbsp;
                                                        </div>
                                                    </ProgressTemplate>
                                                </asp:UpdateProgress>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="btnGSTValid" EventName="Click"></asp:AsyncPostBackTrigger>
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>

                                <div class="qsx-cr-l"><asp:Label ID="lbl_ProvisionalID" runat="server" Text="GST Provisional ID"></asp:Label></div>
                                <div class="qsx-cr-c">
                                    <asp:TextBox ID="txt_ProvisionalID" TabIndex="35" runat="server" MaxLength="15" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                        Width="150"></asp:TextBox>
                                </div>
                                <div class="qsx-cr-l"><asp:Label ID="lbl_Discount" runat="server" Text="Discount"></asp:Label></div>
                                <div class="qsx-cr-c qsx-cr-unit">
                                    <asp:TextBox ID="txtDiscount" Width="75" TabIndex="36" onkeypress="return PrecessKeyDecimal(this,event)"
                                        runat="server" MaxLength="5" CssClass="txtbox_no"></asp:TextBox><span>%</span>
                                </div>

                                <div class="qsx-cr-l"><asp:Label ID="lblMimeNo" runat="server" Text="MSME No"></asp:Label></div>
                                <div class="qsx-cr-c">
                                    <asp:TextBox ID="txtMimeNo" TabIndex="36" runat="server" MaxLength="50" CssClass="txtbox"
                                        Width="150"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- GST verification popup (unchanged) -->
                <asp:UpdatePanel ID="upnlGSTVerification" runat="server" ChildrenAsTriggers="false"
                UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="pnlGSTVerification" runat="server" CssClass="CollectionPlan">
                            <table border="0" cellpadding="0" cellspacing="0" width="700" class="bor_table">
                                <tr>
                                    <td class="head">
                                        GST Number Verification
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    <table border="0" cellpadding="0" cellspacing="0" align="center">
                                        <tr>
                                            <td>
                                                <asp:UpdatePanel ID="UpnlgvGST" runat="server" ChildrenAsTriggers="false"
                                                    UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div id="PnlGrid" runat="server">
                                                            <dx:ASPxGridView ID="gv_GST" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_GST"
                                                                EnableCallBacks="true"  Settings-ShowStatusBar="Visible"
                                                                Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="700">
                                                                <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                                                    Footer-CssClass="grd_head">
                                                                </Styles>
                                                                <SettingsPager Mode="ShowAllRecords">
                                                                </SettingsPager>
                                                                
                                                                <Columns>
                                                                    <dx:GridViewDataColumn Caption="Description" FieldName="Name" >
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Data" FieldName="Value">
                                                                    </dx:GridViewDataColumn>
                                                                </Columns>
                                                                
                                                            </dx:ASPxGridView>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </table>

                                    </td>
                                 
                                    </tr>

                                <td align="center">
                                    <asp:Label ID="lblGSTVerification" runat="server" Text="GST number not found" Font-Bold="true" ></asp:Label>
                                </td>

                                <tr>
                               <td height="20">
                                    <asp:HiddenField ID="hidPostBack" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidColseGrid" runat="Server"></asp:HiddenField>
                                </td>
                            </tr>

               
                            <tr>
                                <td>
                                    <table align="center" border="0" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td >
                                                <input id="btnAccept" class="btn" onclick="fnAccept();" type="button" value="Accept"
                                                    runat="Server" style="width: 80px;" tabindex="94" />
                                            </td>
                                            <td width="20px"></td>
                                            <td >
                                                <input id="btnCancel" class="btn" onclick="fnCancel();" type="button" value="Cancel"
                                                    runat="Server" style="width: 80px;" tabindex="94" />
                                            </td>

                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" colspan="3"></td>
                            </tr>

                            </table>

                        </asp:Panel>
                    </ContentTemplate>

                </asp:UpdatePanel>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
