<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="TN_AdhocStock_IN.aspx.vb" Inherits="Stock_TN_AdhocStock_IN" %>

<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Stock.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SeraialNOGRID" Src="~/Usr_Ctrl/IdeaSerialNo.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrl.js" type="text/javascript"></script>

    <script language='javascript' src="../js/AdhocStockIN.js?v=1.8" type="text/javascript"></script>

    <script language='javascript' src="../js/UOMConversion.js" type="text/javascript"></script>

    <script language="JavaScript" type="text/javascript">
        window.onunload = function () {
            
            postBackHiddenField(pageCtrlBaseStr + 'hidpageUnload');
        }
    </script>
    <style>
        div.show-image {
            position: relative;
            float: left;
            margin: 5px;
        }

            div.show-image:hover img {
                opacity: 0.5;
            }

            div.show-image:hover input {
                display: table-cell;
            }

            div.show-image input {
                position: absolute;
                display: none;
            }

                div.show-image input.update {
                    bottom: 0;
                    left: 0;
                    font-family: Verdana, Arial, Helvetica, sans-serif;
                    font-size: 10px;
                    background-color: #3C7EAE;
                    color: #FFFFFF;
                }

                div.show-image input.delete {
                    bottom: 0;
                    right: 0;
                    font-family: Verdana, Arial, Helvetica, sans-serif;
                    font-size: 10px;
                    background-color: #3C7EAE;
                    color: #FFFFFF;
                }

                div.show-image input.download {
                    bottom: 0;
                    left: 0;
                    width: 20px;
                    height: 20px;
                }

                div.show-image input.preview {
                    bottom: 0;
                    right: 0;
                    width: 20px;
                    height: 20px;
                }
    </style>

    <!-- Global redesign CSS is in css/stylz.css (loaded by the master); this
         page-scoped sheet makes Ad-hoc Stock IN match the Sales Order redesign. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        /* Neutralize the legacy .bor_table frame; pin the 853-wide layout table. */
        .qtn-app table.bor_table[width="853"] {
            table-layout: fixed; width: 100% !important;
            background: transparent !important; border: none !important;
            box-shadow: none !important;
            -webkit-backdrop-filter: none !important; backdrop-filter: none !important;
        }
        /* Line Items grid scrolls inside its own card, not the page. */
        .qtn-app table.qsx-gridwrap { table-layout: fixed; width: 100% !important; }
        #qsxLineBody { overflow-x: auto; overflow-y: hidden; max-width: 100%; width: 100%; }
        /* Flat solid grid headers. */
        .qtn-app .grd_head, .qtn-app td.grd_head, .qtn-app th.grd_head {
            background: #2563eb !important; background-image: none !important;
        }

        /* Header controls: shrink to fit; keep input-groups on one line. */
        .qtn-app .qsx-headcard .qsx-col,
        .qtn-app .qsx-headcard .qs-form-row__ctrl,
        .qtn-app .qsx-headcard .qsx-igrp,
        .qtn-app .qsx-headcard .qsx-sl { min-width: 0; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl select,
        .qtn-app .qsx-headcard .qs-form-row__ctrl input,
        .qtn-app .qsx-headcard .qs-form-row__ctrl textarea { max-width: 100%; box-sizing: border-box; }
        .qtn-app .qsx-headcard .qs-form-row__ctrl > input.txtbox { width: 100% !important; }
        .qtn-app .qsx-headcard .qsx-igrp { flex-wrap: nowrap; }
        .qtn-app .qsx-headcard .qsx-igrp > input.txtbox_disable { flex: 1 1 auto; min-width: 0; }
        .qtn-app .qsx-headcard .qsx-igrp > .btn,
        .qtn-app .qsx-headcard .qsx-igrp .btn,
        .qtn-app .qsx-headcard .qsx-igrp > div[id*="divdt"] { flex: 0 0 auto; }

        /* Available-New-Part-Number + Serial No popups → modern modal cards */
        .qtn-app .ANewPartNo, .qtn-app .serialno {
            position: fixed !important;
            left: 50% !important; top: 50% !important; right: auto !important; bottom: auto !important;
            transform: translate(-50%, -50%);
            z-index: 10000 !important; max-width: 94vw;
        }
        .qtn-app .ANewPartNo::before, .qtn-app .serialno::before {
            content: ""; position: fixed; inset: 0;
            background: rgba(15, 23, 42, .45); z-index: -1;
        }
        .qtn-app .ANewPartNo > table.bor_table, .qtn-app .serialno > table.bor_table {
            background: #ffffff !important; border: none !important;
            border-radius: 14px !important; box-shadow: 0 24px 60px rgba(2, 20, 60, .35) !important;
        }
        .qtn-app .ANewPartNo td.head, .qtn-app .serialno td.head {
            background: linear-gradient(135deg, #2563eb 0%, #3b82f6 100%) !important;
            color: #fff !important; font-weight: 600; font-size: 15px;
            padding: 13px 20px !important; border: none !important; border-radius: 14px 14px 0 0;
        }
    </style>
    <br />
    <div>
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
            <Services>
                <asp:ServiceReference Path="~/WebService/AdhocStockINService.asmx"></asp:ServiceReference>
                <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
            </Services>
        </asp:ScriptManager>
        <asp:UpdatePanel ID="pnlSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
            <ContentTemplate>
                <div id="qsxFitRoot"><div class="qsx-page qtn-app">
                <%-- Blue page-header card (matches the Sales Order redesign). The
                     action bar (AMDVC + Manage Image) and Last number were moved up here. --%>
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#128230;</div>
                        <div>
                            <div class="qs-title">Ad-hoc Stock IN</div>
                            <div class="qs-subtitle">Stock / Transaction Entry</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <asp:Panel ID="pnlAMDVC" runat="server">
                            <div class="qsx-header__actions qsx-header__actions--stack">
                                <div class="qsx-header__actions-row">
                                    <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="qsx-header__actions-row">
                                    <asp:Button ID="BtnManageimg" class="btn" runat="server" Text="Manage Image" OnClientClick="return fnManageImage();"></asp:Button>
                                </div>
                            </div>
                        </asp:Panel>
                        <span class="qsx-lastno" title="Last voucher number">
                            Last:&nbsp;
                            <asp:UpdatePanel ID="pnlLastVoucherNo" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <asp:Label ID="lblLastVoucherNo" runat="server" Text="12" CssClass="lbl_invoice"></asp:Label>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </span>
                    </div>
                </div>
                <table border="0" cellpadding="0" cellspacing="0" width="853" align="center" class="bor_table">
                    <tr style="display:none;">
                        <td class="head">Ad-hoc Stock IN
                        </td>
                    </tr>
                    <tr>
                        <td height="20">
                            <asp:UpdatePanel ID="pnlhid" runat="server" UpdateMode="conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="hidImage" runat="server" />
                                    <asp:HiddenField ID="hid_GridFormat" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_Year" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_Date" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_ID" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_SupplierID" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_SupplierChange" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                                    <input id="hid_Delgrid" type="hidden" runat="server" />
                                    <asp:HiddenField ID="hid_GenINNO" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hid_GenChange" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidGridFill" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidNameExe" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidNameExeID" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidAdhocStkOutBranch" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidreateoverride" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidqtyoverridable" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSPChange" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoSessionClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidStkInBDetailID" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidAdSIQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoType" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidItemID" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSerialNo" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidShowAllItems" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidSerialSessClear" runat="server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidSNoSessionAdd" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="HidUpv" runat="server" />
                                        <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>

                                    <asp:UpdatePanel ID="uplHidden" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:HiddenField ID="HidSerialFlag" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="HidSerialType" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hid_RowEdit" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidStkfocus" runat="server" />
                                            <asp:HiddenField ID="hidfcs" runat="server" />
                                            <asp:HiddenField ID="hid_RowStatus" runat="Server"></asp:HiddenField>
                                            <asp:HiddenField ID="hidpageUnload" runat="Server"></asp:HiddenField>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <input id="hid_ModID" type="hidden" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <!--top-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Header Details</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <!--Left-->
                                    <div class="qsx-col">
                                        <div class="qsx-topgrid">
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">INW No</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:TextBox ID="txtDCNo" TabIndex="1" runat="server" CssClass="txtbox_no"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="qs-form-row">
                                                <div class="qs-form-row__label"><span class="qs-label">Date</span></div>
                                                <div class="qs-form-row__ctrl">
                                                    <asp:UpdatePanel ID="UpdatePaneldate" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="qsx-igrp">
                                                                <asp:TextBox ID="txtDate" TabIndex="2" runat="server" MaxLength="50" CssClass="txtbox_disable" Enabled="false" BorderWidth="1px"></asp:TextBox>
                                                                <div style="position: relative; display: inline-block;" id="divdt" runat="server">
                                                                    <button id="btnDate" class="btn" tabindex="3" type="reset" causesvalidation="false" title="Pick date">&#128197;</button>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Received From</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:DropDownList ID="cboReceivedFrom" TabIndex="4" runat="server" CssClass="txtbox" onchange="fnSuCuExe();fnReceivedFrom();" Width="254">
                                                    <asp:ListItem Value="1">Supplier</asp:ListItem>
                                                    <asp:ListItem Value="2">Customer</asp:ListItem>
                                                    <asp:ListItem Value="3">Executive</asp:ListItem>
                                                    <asp:ListItem Value="4">Others</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Name</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-igrp">
                                                    <div class="qsx-sl">
                                                        <asp:TextBox ID="txtName" TabIndex="6" runat="server" CssClass="txtbox" Width="200" MaxLength="50"></asp:TextBox><usrctrl:SearchList ID="usrctrlSupplier" TabIndex="5" ValidateJsFn="fnSupplierValidate();" ItemSelectedJsFn="fnSupplierselected();" runat="server" MaxLength="50" WebServiceName="AdhocStockINService" WebFunctionName="GetSupCusExeData" DelayTime="250" ListHeight="170" UsrCtrlWidth="288" UsrCtrlListWidth="200"></usrctrl:SearchList>
                                                    </div>
                                                    <input id="btnSearch" class="btn" tabindex="7" onclick="fnSupplierSearch(1);" type="button" value="..." runat="server" />
                                                    <input id="btnNew" class="btn" tabindex="8" onclick="fnSupplierSearch(2);" type="button" value="New" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Stock Point</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlstockpoint" runat="server" UpdateMode="conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboStockPoint" TabIndex="9" runat="server" CssClass="txtbox" Width="200" Height="20"></asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Party's Ref No</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtPartyRefNo" TabIndex="11" runat="server" CssClass="txtbox" MaxLength="50" Width="200" Height="20"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Ad-hoc DC No</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="pnlGenINW" runat="Server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:DropDownList ID="cboAdhocDCNo" onchange="fningridfill();" TabIndex="13" runat="server" Height="20" CssClass="txtbox" Width="200"></asp:DropDownList>
                                                        <asp:DropDownList ID="cboAdhocDCNoUpdate" TabIndex="5" runat="server" CssClass="hiddencol"></asp:DropDownList>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Left-->
                                    <!--Right-->
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Reference</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtReference" TabIndex="5" runat="server" CssClass="txtbox" MaxLength="50" Width="186px"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Type</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:DropDownList ID="cboType" TabIndex="10" runat="server" CssClass="txtbox" onchange="fntype();">
                                                    <asp:ListItem Value="-1">Select</asp:ListItem>
                                                    <asp:ListItem Value="1">Return Receipt</asp:ListItem>
                                                    <asp:ListItem Value="2">Returnable</asp:ListItem>
                                                    <asp:ListItem Value="3">Non Returnable</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Party Incharge</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <div class="qsx-sl">
                                                    <usrctrl:SearchList ID="usrctrlNameExe" UsrCtrlListWidth="270" TabIndex="12" runat="server" UsrCtrlWidth="230" MaxLength="50" ListHeight="170" DelayTime="250" ValidateJsFn="fnValidateNameExe();" ItemSelectedJsFn="fnNameExeSelected();" WebServiceName="SearchList" WebFunctionName="GetSupCusExeCnct"></usrctrl:SearchList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Phone</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UplNumber" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox ID="txtNumber" TabIndex="14" runat="server" onkeypress="return PrecessKeyDecimal(this,event)" CssClass="txtbox" MaxLength="10" ReadOnly="true" Enabled="false" Width="230"></asp:TextBox>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Email</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:UpdatePanel ID="UplEmail" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:TextBox ID="txtEmail" runat="server" TabIndex="15" ReadOnly="true" Enabled="false" CssClass="txtbox" MaxLength="50" Width="230"></asp:TextBox>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>
                                    <!--End Right-->
                                    <!--Image / PDF media column-->
                                    <div class="qsx-head-media">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:UpdatePanel ID="UplImage" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <input id="hid_PImgURL" type="hidden" runat="server" />
                                                            <asp:HiddenField ID="hid_Imght" runat="server" />
                                                            <asp:HiddenField ID="hid_ImgWidth" runat="server" />
                                                            <asp:ImageButton ID="ImgBtnItem" runat="server" CssClass="hiddencol" OnClientClick="fnEnlargeView();" ToolTip="Click to Zoom Image" Visible="False" />
                                                            <div id="DivIMG" runat="server" class="show-image" style="width: 70px" visible="false">
                                                                <img id="Hvrimg" runat="server" style="width: 100%; height: 100%">
                                                                    <asp:ImageButton ID="btnhvrimgdownload" runat="server" CssClass="download" ImageUrl="~/images/downloaded.png" OnClientClick="fnEnlargeSave();" ToolTip="Click here to Download the image" />
                                                                    <asp:ImageButton ID="btnhvrimgview" runat="server" CssClass="preview" ImageUrl="~/images/view.png" OnClientClick="fnEnlargeView();" ToolTip="Click here to view the image" />
                                                                </img>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                                <td>
                                                    <asp:UpdatePanel ID="UpnlPdf" runat="server" ChildrenAsTriggers="false" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div id="DivPDF" runat="server" class="show-image" style="width: 70px" visible="false">
                                                                <img src="../images/download.png" style="width: 100%">
                                                                    <asp:ImageButton ID="btnhvrpdfdownload" runat="server" CssClass="download" ImageUrl="~/images/downloaded.png" OnClientClick="fnpdfdownload();" ToolTip="Click here to Download the pdf" />
                                                                    <asp:ImageButton ID="btnhvrpdfview" runat="server" CssClass="preview" ImageUrl="~/images/view.png" OnClientClick="fnpdfview();" ToolTip="Click here to view the pdf" />
                                                                </img>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                    <!--End media-->
                                </div><%-- /qsx-head-grid --%>
                                </div><%-- /qs-card__body --%>
                            </div><%-- /qs-card Header Details --%>
                        </td>
                    </tr>

                    <%--  <tr>
                                                <td height="5" colspan="2">
                                                </td>
                                            </tr>--%>

                    <!--end right-->

                    <!--endtop-->
                    <!--middle-->
                    <tr>
                        <td>
                            <table class="qsx-gridwrap" border="0" cellpadding="0" cellspacing="0" width="100%">
                                <tr>
                                    <td>
                                        <div class="qs-card qs-gap">
                                            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Line Items</div>
                                            <div class="qs-card__body" id="qsxLineBody" style="padding: 8px; overflow-x: auto; max-width: 100%;">
                                                <asp:UpdatePanel ID="pnlgrid" runat="Server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!--end middle-->
                    <!--bottom-->
                    <tr>
                        <td>
                            <div class="qs-card qs-gap qsx-headcard">
                                <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Incharge &amp; Narration</div>
                                <div class="qs-card__body">
                                <div class="qsx-head-grid">
                                    <div class="qsx-col">
                                        <div class="qs-form-row">
                                            <div class="qs-form-row__label"><span class="qs-label">Incharge</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:DropDownList ID="cboIncharge" TabIndex="40" runat="server" CssClass="txtbox"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="qsx-col">
                                        <div class="qs-form-row qs-form-row--top">
                                            <div class="qs-form-row__label"><span class="qs-label">Narration</span></div>
                                            <div class="qs-form-row__ctrl">
                                                <asp:TextBox ID="txtNarration" TabIndex="41" runat="server" CssClass="txtbox" MaxLength="1000" TextMode="MultiLine" Height="40px" Width="230"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                </div>
                            </div>
                        </td>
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
                                                                        <span class="error_msg">Inprogress...</span>
                                                                        <img src="../images/Progress.gif" />&nbsp;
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
                    <tr>
                        <td height="20"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="upnlSerialNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:HiddenField ID="HidAllowedSNQty" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidAdhocStkInPack" runat="Server"></asp:HiddenField>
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
                                                                <asp:BoundField DataField="VoucherSerialID" HeaderText="AdhocStockINDetailID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <%-- <asp:BoundField DataField="VoucherDetailID" HeaderText="AdhocStockOutDetailID" HeaderStyle-CssClass="hiddencol"
                                                                            ItemStyle-CssClass="hiddencol"></asp:BoundField>--%>
                                                                <asp:BoundField DataField="VoucherID" HeaderText="VoucherID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:BoundField DataField="ItemID" HeaderText="ItemID" HeaderStyle-CssClass="hiddencol"
                                                                    ItemStyle-CssClass="hiddencol"></asp:BoundField>
                                                                <asp:TemplateField HeaderText="SerialListNo">
                                                                    <ItemTemplate>
                                                                        <usrctrl:SearchList ID="UsrCtrlSerialNo" ValidateJsFn="fnSeSNoItemValidation();"
                                                                            runat="server" WebFunctionName="GetSerialNoDatawithRights" WebServiceName="AdhocStockINService"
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
                        <td>
                            <asp:UpdatePanel ID="upnlSNOSummary" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:GridView ID="grdSNOSummary" runat="server" AutoGenerateColumns="False">
                                        <RowStyle CssClass="grd_content"></RowStyle>
                                        <Columns>
                                            <asp:BoundField DataField="VoucherSerialID" HeaderText="AdhocStkInSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherID" HeaderText="VoucherID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="VoucherLineID" HeaderText="VoucherLineID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ItemID" HeaderText="ItemID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="SerialNo" HeaderText="SerialNo">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Quantity" HeaderText="Quantity">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="EHSerialID" HeaderText="EHSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="HSerialID" HeaderText="HSerialID">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="AllowDeletion" HeaderText="AllowDeletion">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ICURRENT_AMD" HeaderText="ICURRENT_AMD">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
                                            </asp:BoundField>
                                            <asp:BoundField DataField="HidQuantity" HeaderText="HidQuantity">
                                                <ItemStyle CssClass="pad_width"></ItemStyle>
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
                    </td> </tr>
                <!--end Bottom-->
                </table>
                </div></div><%-- /qsx-page /qsxFitRoot --%>
            </ContentTemplate>
        </asp:UpdatePanel>
        <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
        <br />
        <usrctrl:SeraialNOGRID ID="IDSerialNoGrid" runat="server" />
    </div>
</asp:Content>
