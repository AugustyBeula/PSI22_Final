<%@ Page Title="Cancelled EInvoice Register" Language="VB" MasterPageFile="~/General/Transaction.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="RP_CancelEinvoiceRegister.aspx.vb" Inherits="Reports_RP_CancelEinvoiceRegister" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<%@ Register TagPrefix="usrctrl" TagName="CustomerProperty" Src="~/Usr_Ctrl/UsrCtrk_CustProperty_Search.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_CancelEinvoiceReg.js?v=1.6" type="text/javascript"></script>

    <script language='javascript' src="../js/UsrCtrlCustProperty.js" type="text/javascript"></script>

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/UsrCtrlReport.js?V=1" type="text/javascript"></script>

    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js" type="text/jscript"></script>

    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8.1/jquery-ui.min.js"
        type="text/jscript"></script>

    <link rel="stylesheet" href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.7.2/themes/redmond/jquery-ui.css"
        type="text/css" />

    <script type="text/javascript">

        //--------------------------------------------------------------------------
        var $dialog = null;
        var sno = "";
        jQuery.showModalDialog = function (options) {

            var defaultOptns = {
                url: null,
                dialogArguments: null,
                height: 'auto',
                width: 'auto',
                position: "fixed",
                scrollable: true,
                onClose: function () { },
                returnValue: null,
                doPostBackAfterCloseCallback: false,
                postBackElementId: null
            };


            var fns = {
                close: function () {
                    opts.returnValue = $dialog.returnValue;
                    $dialog = null;
                    opts.onClose();
                    if (opts.doPostBackAfterCloseCallback) {
                        postBackForm(opts.postBackElementId);
                    }
                },
                adjustWidth: function () { $frame.css("width", "100%"); }
            };

            // build main options before element iteration

            var opts = $.extend({}, defaultOptns, options);

            var $frame = $('<iframe id="iframeDialog" />');

            if (opts.scrollable)
                $frame.css('overflow', 'auto');

            $frame.css({
                'padding': 0,
                'margin': 0,
                'padding-bottom': 10,
                'position': "absolute",
                'top': "45px",
                'left': "0px"
            });

            var $dialogWindow = $frame.dialog({
                autoOpen: true,
                modal: true,
                width: 500,
                height: 300,
                position: "fixed",
                align: 'center',

                overlay: {
                    opacity: 0.5,
                    background: "black"
                },
                close: fns.close,
                resizeStop: fns.adjustWidth
            });

            $frame.attr('src', opts.url);
            fns.adjustWidth();

            $frame.load(function () {
                if ($dialogWindow) {
                    var maxTitleLength = 50;
                    var title = $(this).contents().find("title").html();

                    if (title.length > maxTitleLength) {
                        title = title.substring(0, maxTitleLength) + '...';
                    }
                    $dialogWindow.dialog('option', 'title', title);
                    $dialogWindow.dialog('option', 'position', 'top');
                }
            });

            $dialog = new Object();
            $dialog.dialogArguments = opts.dialogArguments;
            $dialog.dialogWindow = $dialogWindow;
            $dialog.returnValue = null;
        }

        function postBackForm(targetElementId) {
            var theform;
            theform = document.forms[0];
            theform.__EVENTTARGET.value = targetElementId;
            theform.__EVENTARGUMENT.value = "";
            theform.submit();
        }

        // function to open THE POPUP
        function OpenModalDialog(url) {
            $.showModalDialog({
                url: url,
                dialogArguments: 'www.extremedev.blogspot.com',
                height: 800,
                width: 800,
                scrollable: false,
                onClose: function () { var returnedValue = this.returnValue; }
            });
        }




        //----------------------------------------------------------------------


        function openNewWindows(SaleID, No, Flag) {
            
            if ((No != "")) {
                var $dialog = null;
                var url = "../General/GN_SalesInvoiceRegister.aspx?SaleID=" + SaleID + "&Flag=" + Flag;
                OpenModalDialog(url);
            }
                //--------------------------------------------------------

            else
                return false;

        }

        function openNewWindows1(Flag, DCSaleID, No) {


            if ((No != "")) {

                //            var arrdata = new Array();
                //            arrdata = DCSaleID.split(",");

                //            for (var k1 = 0; k1 <= arrdata.length - 1; k1++) {
                //                var id;
                //                var id1;
                //                id += id1[k1];
                //                var $dialog = null;
                //                var url = "../General/GN_SalesInvoiceRegister.aspx?SaleID=" + id.value + "&Flag=" + Flag;
                //                OpenModalDialog(url);
                //            }

                var $dialog = null;
                var url = "../General/GN_SalesInvoiceRegister.aspx?SaleID=" + DCSaleID + "&Flag=" + Flag;
                OpenModalDialog(url);

            }
            else
                return false;
        }


        function OpenModalDialog(url) {

            $.showModalDialog({
                url: url,
                dialogArguments: 'www.extremedev.blogspot.com',
                height: 500,
                width: 350,
                scrollable: false
            });
        }
        function cursor(e, sno) {
            if (e.disabled == false)
                e.style.cursor = "hand";
        }

    </script>

    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server" AsyncPostBackTimeout ="360000">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1200" align="center" class="bor_table">
                <tr>
                    <td>
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <asp:HiddenField ID="hidFinStartDate" runat="server" />
                        <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                        <asp:HiddenField ID="hidFinEndDate" runat="server" />
                        <asp:HiddenField ID="hidFromDte" runat="server" />
                        <asp:HiddenField ID="hidToDte" runat="server" />
                        <asp:HiddenField ID="hidctrlclear" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hdnScreenwid" runat="server" />
                        <asp:HiddenField ID="hdnScreeheight" runat="server" />
                        <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidagainst" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hiditem" runat="server" />
                        <asp:HiddenField ID="hidPartNumber" runat="server" />
                        <asp:HiddenField ID="hidCustomer" runat="server" />
                        <asp:HiddenField ID="hidCustName" runat="server" />
                        <asp:HiddenField ID="hidDetail" runat="server" />
                        <asp:HiddenField ID="hidItemID" runat="server" />
                        <asp:HiddenField ID="hidAgainstRefNo" runat="server" />
                        <asp:HiddenField ID="hidCustCheck" runat="server" />
                        <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                        <asp:HiddenField ID="Hidmonth" runat="server" />
                        <asp:HiddenField ID="HidFinYear" runat="server" />
                        <asp:HiddenField ID="hidProperyGroup" runat="server" />
                        <asp:HiddenField ID="hidPropertycheck" runat="server" />

                    </td>
                </tr>
                <tr>
                    <td class="head" align="left">
                        <table cellspacing="0" cellpadding="0" border="0" align="left" style="width: 1538px">
                            <tr>
                                <td align="Left" width="400px">
                                    <asp:UpdatePanel ID="uplFilter" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                                TabIndex="0"></asp:CheckBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td id="name" runat="server" align="left" width="800">
                                    Cancelled EInvoice Register 
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr align="left">
                    <td style="padding-left:20px">
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" width="1200">
                                <tr>
                                    <td height="10">
                                    </td>
                                </tr>
                                <tr>
                                    <!--left-->
                                    <td width="300" valign="top">
                                        <table border="0" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td class="lbl">
                                                    Branch
                                                </td>
                                                <td width="100">
                                                    <asp:UpdatePanel ID="UpnlBranch" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:DropDownList ID="cboBranch" TabIndex="1" runat="server" CssClass="txtbox" Width="100">
                                                            </asp:DropDownList>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    V.No From
                                                </td>
                                                <td width="100">
                                                    <asp:TextBox runat="server" ID="txtVoucherFrom" CssClass="txtbox" Width="100" TabIndex="7"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="lbl">
                                                   Invoice Type
                                                </td>
                                                <td width="50">
                                                    <asp:DropDownList ID="ddlinvType" runat="server" CssClass="txtbox" Width="100" TabIndex="11">
                                                        <asp:ListItem Value="0">All</asp:ListItem>
                                                        <asp:ListItem Value="1">Cash</asp:ListItem>
                                                        <asp:ListItem Value="2">Credit</asp:ListItem>
                                                        <%--<asp:ListItem Value="4">OnLineSales</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                             <tr>
                                                <td class="lbl">
                                                    is Service
                                                </td>
                                                <td width="50">
                                                    <asp:DropDownList ID="ddlService" runat="server" CssClass="txtbox" Width="100" TabIndex="15">
                                                        <asp:ListItem Value="0">All</asp:ListItem>
                                                        <asp:ListItem Value="1">Yes</asp:ListItem>
                                                        <asp:ListItem Value="2">No</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="400" valign="top" style="padding-right:25px;">
                                        <table border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td class="lbl" width="50">
                                                    Month
                                                </td>
                                                <td style="width: 100px">
                                                    <asp:DropDownList ID="ddlmonth" runat="server" AutoPostBack="False" CssClass="txtbox"
                                                        onchange="endOfMonth();" Width="100" TabIndex="2">
                                                        <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                                        <asp:ListItem Text="Apr" Value="1"></asp:ListItem>
                                                        <asp:ListItem Text="May" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="Jun" Value="3"></asp:ListItem>
                                                        <asp:ListItem Text="Jul" Value="4"></asp:ListItem>
                                                        <asp:ListItem Text="Aug" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="Sep" Value="6"></asp:ListItem>
                                                        <asp:ListItem Text="Oct" Value="7"></asp:ListItem>
                                                        <asp:ListItem Text="Nov" Value="8"></asp:ListItem>
                                                        <asp:ListItem Text="Dec" Value="9"></asp:ListItem>
                                                        <asp:ListItem Text="Jan" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="Feb" Value="11"></asp:ListItem>
                                                        <asp:ListItem Text="Mar" Value="12"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="0" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl" width="20" style="padding-top:7px;">
                                                   V.No To
                                                </td>
                                                <td width="100" style="padding-top:7px;">
                                                    <asp:TextBox runat="server" ID="txtVoucherTo" CssClass="txtbox" Width="102" TabIndex="8"></asp:TextBox>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="5" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="padding-left: 5.5em;" width="200">
                                                    <asp:CheckBox ID="ChkCust" runat="server" Checked="True" CssClass="lbl_chk" OnClick="fnchkCust();"
                                                        TabIndex="12" Text="Include Customer Details" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" height="4">
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--endleft-->
                                    <!--right-->
                                    <td width="300" valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td class="lbl" width="100">
                                                    Date From
                                                </td>
                                                <td width="245">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="80px"
                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="3" />&nbsp;
                                                            </td>
                                                            <td>
                                                                <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="4">
                                                        ...</button>
                                                            </td>
                                                        </tr>
                                                    </table>                                                  
                                                </td>
                                            </tr>
                                            <tr>
                                                <td height="4" colspan="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="lbl">
                                                    Against
                                                </td>
                                                <td style="width: 110px">
                                                    <asp:DropDownList ID="cboBillAgainst" runat="server" CssClass="txtbox" TabIndex="9"
                                                        Width="100" onchange="fnTypechange();">
                                                        <asp:ListItem Value="0">All</asp:ListItem>
                                                        <asp:ListItem Value="1">Direct</asp:ListItem>
                                                        <asp:ListItem Value="2">Sales Order</asp:ListItem>
                                                        <asp:ListItem Value="3">DC Sales</asp:ListItem>
                                                        <asp:ListItem Value="4">Job No</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" height="5">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="padding-left: 6em">
                                                    <asp:CheckBox ID="chkReportType" runat="server" CssClass="lbl_chk" Text="Detailed"
                                                        Checked="True" TabIndex="13" OnClick="fnchkchange();" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td width="300" valign="top">
                                        <table border="0" cellspacing="0" cellpadding="0" >
                                            <tr align="left">
                                                <td class="lbl">
                                                    Date To
                                                </td>
                                                <td width="135">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <input id="txtDateTo" runat="server" borderwidth="1px" class="txtbox_date" enabled="false"
                                                        maxlength="50" readonly="readOnly" tabindex="5" type="text" width="80px" />&nbsp;
                                                            </td>
                                                            <td>
                                                                <button id="btnreqdt" causesvalidation="false" class="btn" tabindex="6" type="reset">
                                                        ...
                                                    </button>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" height="5">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblAgainstRefNo" runat="server" Text="A.RefNo" CssClass="lbl"></asp:Label>
                                                </td>
                                                <td>
                                                    <usrctrl:SearchList ID="usrctrlAgainstRefNo" TabIndex="10" runat="server" ValidateJsFn="fnAgainstRefNoValidate();"
                                                        ItemSelectedJsFn="fnAgainstRefNoselected();" DelayTime="250" ListHeight="200"
                                                        UsrCtrlWidth="252" UsrCtrlMaxLength="50" WebFunctionName="fnGetCancelInvAgainstRefNo"
                                                        WebServiceName="SearchList"></usrctrl:SearchList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" height="4">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="padding-left: 2.8em">
                                                    <asp:CheckBox ID="ChkItem" runat="server" AutoPostBack="true" Checked="True" CssClass="lbl_chk"
                                                        TabIndex="14" Width="200px" Text="Include Item Property Infos" OnClick="fnchkItem();" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <!--end right-->
                                </tr>
                                <tr>
                                    <td height="20">
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="padding-left: 7em">
                         <asp:UpdatePanel ID="upnlcusproperty" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PanelDateFilter2" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td class="bor_table">
                                        <usrctrl:CustomerProperty ID="CustomerPropertyGRID" runat="server"></usrctrl:CustomerProperty>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                                            </ContentTemplate>
                             </asp:UpdatePanel>                        
                    </td>
                </tr>
                <tr>
                    <td height="10">
                    </td>
                </tr>
                <tr>
                    <td align="left" style="padding-left: 4em">
                        <asp:UpdatePanel ID="upnlproperty" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                        <asp:Panel ID="PanelDateFilter3" runat="server">
                            <table class="bor_table" cellspacing="0" cellpadding="0" width="800" align="left"
                                border="0">
                                <tbody>
                                    <tr>
                                        <td bgcolor="#9dc7f6" height="10">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="6">
                                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </asp:Panel>
                                                </ContentTemplate>
                                        </asp:UpdatePanel>
                    </td>
                </tr>
                <%--<tr>
                    <td>
                        <table width="300" align="center">
                            <tr>
                                <td class="lbl">
                                    Order By
                                </td>
                                <td>
                                    <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="17">
                                        <asp:ListItem Value="1">Voucher No</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>--%>
                <%--<tr>
                    <td>
                        <asp:Panel ID="PanelDateFilter4" runat="server">
                            <table cellspacing="0" cellpadding="0" border="0" align="left" width="1500">
                                <tr>
                                    <td height="10">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dxwgv:ASPxGridViewExporter ID="gvexp_SD2" TopMargin="19" LeftMargin="19" RightMargin="19"
                                            BottomMargin="19" runat="server">
                                            <PageHeader>
                                                <Font Size="Smaller"></Font>
                                            </PageHeader>
                                            <PageFooter>
                                                <Font Size="Smaller"></Font>
                                            </PageFooter>
                                        </dxwgv:ASPxGridViewExporter>
                                    </td>
                                    <td class="lbl">
                                        &nbsp;
                                        <asp:Label ID="lblEType2" runat="server" Width="80" Text="Export Type"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboExport2" runat="server" Width="125" CssClass="txtbox" TabIndex="16">
                                            <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                        </asp:DropDownList>
                                        &nbsp;
                                        <asp:Button ID="btn_export2" TabIndex="17" runat="server" CssClass="btn" Text="Export">
                                        </asp:Button>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>--%>
                <tr>
                    <td align="left" style="padding-left: 30em">
                        <asp:Panel ID="PanelDateFilter4" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" width="120" align="left">
                                <tr>
                                    <td height="15">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button runat="server" ID="btn_Search" CssClass="btn" Text="Search" Width="55"
                                            OnClientClick="return fnDatevalidate();" TabIndex="16"></asp:Button>
                                    </td>
                                    <td>
                                        <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" OnClick="btnClear_Click"
                                            OnClientClick="return fnctrlclear();" TabIndex="17"></asp:Button>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="8">
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <table border="0" cellpadding="0" cellspacing="0" width="1000">
                            <tr>
                                <td align="left">
                                    <dx:ASPxButton TabIndex="18" ID="btShowCustomizationWindow" AutoPostBack="false"
                                        runat="server" Text="Show Customization Window" Style="height: 10px;" BackColor="#cccccc"
                                        ClientInstanceName="btShowColumnChooser">
                                        <ClientSideEvents Click="function (s, e) {onShowChooserClick(s,e);}" />
                                    </dx:ASPxButton>
                                </td>
                            </tr>
                            <tr>
                                <td height="5">
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlSDMaster" runat="server">
                                                <dx:ASPxGridView ID="gv_SDMaster" AutoGenerateColumns="false" ClientInstanceName="gv_SDMaster" Settings-HorizontalScrollBarMode="Visible"
                                                    runat="server" TabIndex="19" KeyFieldName="SaleID" Width="2680">
                                                    <SettingsPager AlwaysShowPager="true" Mode="ShowAllRecords">
                                                    </SettingsPager>
                                                    <SettingsCustomizationWindow Enabled="true" />
                                                    <Columns>
                                                        <dx:GridViewDataColumn Caption="S.No" FieldName="SNO" Width="50Px" VisibleIndex="0">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataTextColumn FieldName="Year" Caption="Year" VisibleIndex="1" Width="70px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataColumn Caption="Month" FieldName="Month" Width="100Px" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Branch" FieldName="Branch" Width="100Px" VisibleIndex="3">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Invoice Type" FieldName="InvType" Width="120Px" VisibleIndex="4">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataTextColumn FieldName="No" Caption="V.No" VisibleIndex="5" Width="70px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                           <%-- <DataItemTemplate>
                                                                <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &RptFlag=1' target="bor_blank">
                                                                    <%#Eval("No")%>
                                                                </a>
                                                            </DataItemTemplate>--%>
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100" VisibleIndex="6">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataDateColumn>
                                                         <dx:GridViewDataDateColumn Caption="Cancel Date" FieldName="IRNCancelDate" Width="100" VisibleIndex="7">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataDateColumn>
                                                        <dx:GridViewDataColumn Caption="Cancel Reason" FieldName="CancelledReason" Width="120Px"
                                                            VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                    
                                                         <dx:GridViewDataColumn Caption="Ack No" FieldName="Ackno" Width="120Px"
                                                            VisibleIndex="9">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>   
                                                            <dx:GridViewDataDateColumn Caption="Ack Date" FieldName="Ackdate" Width="100" VisibleIndex="10">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataDateColumn> 
                                                            <dx:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="120Px"
                                                            VisibleIndex="11">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>        
                                                        <dx:GridViewDataColumn Caption="Customer" FieldName="Customer" Width="160" VisibleIndex="12">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust Address" FieldName="Address" Width="100"
                                                            VisibleIndex="13">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust City" FieldName="City" Width="100" VisibleIndex="14">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust State" FieldName="State" Width="100" VisibleIndex="15">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust GSTNo" FieldName="GSTNo" Width="100" VisibleIndex="16">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Executive" FieldName="Executive" Width="100" VisibleIndex="17">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Against" FieldName="Against" Width="90" VisibleIndex="18">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataTextColumn Caption="Against Ref Nos" FieldName="AgainstRefNos" Width="130Px"
                                                            VisibleIndex="19">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            </dx:GridViewDataTextColumn>
                                                            <%--<DataItemTemplate>
                                                                <asp:HyperLink ID="AgainstRefNos" runat="server" Text='' Target="_new" onclick='<%# String.Format(" openNewWindows({0}, ""{1}"", ""{2}"");", Eval("SaleID"), Eval("AgainstRefNos"), Eval("Flag")) %> '
                                                                    NavigateUrl="" onmouseover='cursor(this)'><u><%#Eval("AgainstRefNos")%></u>
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>--%>
                                                        
                                                        <dx:GridViewDataTextColumn Caption="DC SO No" FieldName="DCSONo" Width="90Px"
                                                            VisibleIndex="20">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            </dx:GridViewDataTextColumn>
                                                           <%-- <DataItemTemplate>
                                                                <asp:HyperLink ID="DCSONo" runat="server" Text='' Target="_new" onclick='<%# String.Format(" openNewWindows1({0}, ""{1}"", ""{2}"");", "4", Eval("DCSaleID"), Eval("DCSONo")) %> '
                                                                    NavigateUrl="" onmouseover='cursor(this)'><u><%#Eval("DCSONo")%></u>
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>--%>
                                                        
                                                        <%--<dx:GridViewDataColumn Caption="Customer PO Nos" FieldName="CustomerPONos" Width="125Px"
                                                            VisibleIndex="17">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>--%>
                                                        <dx:GridViewDataColumn Caption="Stock Point" FieldName="StockPoint" Width="120"
                                                            VisibleIndex="21">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <%--<dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="50" VisibleIndex="19">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dxwgv:GridViewDataColumn>--%>
                                                        <dx:GridViewDataColumn Caption="Tot Inv Qty" FieldName="TotInvQty" Width="100Px"
                                                            VisibleIndex="22">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Tot Item Amount" FieldName="TotItemAmount" Width="135Px"
                                                            VisibleIndex="23">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Tot Tax Amount" FieldName="TotTaxAmount" Width="130Px"
                                                            VisibleIndex="24">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Tot Other Charges" FieldName="TotOtherCharges" Width="140Px"
                                                            VisibleIndex="25">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="RoundOff Amount" FieldName="RoundOffAmount" Width="140Px"
                                                            VisibleIndex="26">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Total Inv Amount" FieldName="TotalInvAmount" Width="135Px"
                                                            VisibleIndex="27">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Sal Ret Nos" FieldName="SaleRetNos" Width="100Px" VisibleIndex="28">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                            <%--<DataItemTemplate>
                                                                <asp:HyperLink ID="SaleRetNos" runat="server" Text='' Target="_new" onclick='<%# String.Format(" openNewWindows({0}, ""{1}"", ""{2}"");", Eval("SaleID"), Eval("SaleRetNos"), "5") %> '
                                                                    NavigateUrl="" onmouseover='cursor(this)'><u><%#Eval("SaleRetNos")%></u>
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>--%>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Sal Ret Qty" FieldName="SaleRetQty" Width="120Px"
                                                            VisibleIndex="29">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="180Px" VisibleIndex="30">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                    </Columns>
                                                    <Styles>
                                                        <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                        </Header>
                                                        <AlternatingRow BackColor="#B1D6FA">
                                                        </AlternatingRow>
                                                        <Footer BackColor="#3c7eae">
                                                        </Footer>
                                                    </Styles>
                                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                    <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <ClientSideEvents CustomizationWindowCloseUp="gv_SDMaster_CustomizationWindowCloseUp" />
                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="StockPoint" ShowInColumn="StockPoint"
                                                            ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotInvQty" ShowInColumn="Tot Inv Qty"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />                                                            
                                                              <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotItemAmount" ShowInColumn="Tot Item Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                              <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotTaxAmount" ShowInColumn="Tot Tax Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                              <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotOtherCharges" ShowInColumn="Tot Other Charges"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                              <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="RoundOffAmount" ShowInColumn="RoundOff Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />                                                            
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalInvAmount" ShowInColumn="Total Inv Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="SaleRetQty" ShowInColumn="Sal Ret Qty"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    </TotalSummary>
                                                    <Styles Footer-Font-Bold="true" Footer-HorizontalAlign="Right">
                                                    </Styles>
                                                </dx:ASPxGridView>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <asp:UpdatePanel ID="UpnlgrdDetail" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="PnlSDDetail" runat="server">
                                                <dx:ASPxGridView ID="gv_SDDetail" AutoGenerateColumns="false" ClientInstanceName="gv_SDDetail"
                                                    runat="server" KeyFieldName="SaleID" TabIndex="19" Width="3390">
                                                    <SettingsCustomizationWindow Enabled="true" />
                                                    <SettingsPager AlwaysShowPager="true" Mode="ShowAllRecords">
                                                    </SettingsPager>
                                                    <Columns>
                                                        <dx:GridViewDataColumn Caption="S.No" FieldName="SNO" Width="60Px" VisibleIndex="0">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataTextColumn FieldName="Year" Caption="Year" VisibleIndex="1" Width="80px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataColumn Caption="Month" FieldName="Month" Width="100Px" VisibleIndex="2">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Branch" FieldName="Branch" Width="100Px" VisibleIndex="3">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                         <dx:GridViewDataColumn Caption="Invoice Type" FieldName="InvType" Width="130Px" VisibleIndex="4">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataTextColumn FieldName="No" Caption="V.No" VisibleIndex="5" Width="70px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                           <%-- <DataItemTemplate>
                                                                <a href='../Sales/TN_InvoiceV1.aspx?id=<%# Eval("SaleID")%> &RptFlag=1' target="bor_blank">
                                                                    <%#Eval("No")%>
                                                                </a>
                                                            </DataItemTemplate>--%>
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="100" VisibleIndex="6">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataDateColumn>
                                                        <dx:GridViewDataDateColumn Caption="Cancel Date" FieldName="IRNCancelDate" Width="100" VisibleIndex="7">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataDateColumn>
                                                    
                                                          <dx:GridViewDataColumn Caption="Ack No" FieldName="AckNo" Width="120Px"
                                                            VisibleIndex="8">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>   
                                                            <dx:GridViewDataDateColumn Caption="Ack Date" FieldName="AckDate" Width="100" VisibleIndex="9">
                                                            <Settings AllowAutoFilter="False" />
                                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                                EditFormat="Custom" />
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                        </dx:GridViewDataDateColumn>
                                                            <dx:GridViewDataColumn Caption="Reference" FieldName="Reference" Width="120Px"
                                                            VisibleIndex="10">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>                                                     
                                                        <dx:GridViewDataColumn Caption="Customer" FieldName="Customer" Width="160" VisibleIndex="11">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust Address" FieldName="Address" Width="100"
                                                            VisibleIndex="12">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust City" FieldName="City" Width="100" VisibleIndex="13">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust State" FieldName="State" Width="100" VisibleIndex="14">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Cust GSTNo" FieldName="GSTNo" Width="160" VisibleIndex="15">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Executive" FieldName="Executive" Width="100" VisibleIndex="16">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Against" FieldName="Against" Width="90" VisibleIndex="17">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataTextColumn FieldName="AgainstRefNos" Caption="Against Ref Nos"
                                                            VisibleIndex="18" Width="130Px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <%--<DataItemTemplate>
                                                                <a href='<%#Eval("URL")%>=<%#Eval("ID")%>&RptFlag=1' target="bor_blank">
                                                                    <%#Eval("AgainstRefNos")%>
                                                                </a>
                                                            </DataItemTemplate>--%>
                                                        </dx:GridViewDataTextColumn>
                                                        <dx:GridViewDataTextColumn FieldName="DCSONo" Caption="DC SO No"
                                                            VisibleIndex="19" Width="120Px">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Center">
                                                            </CellStyle>
                                                            <%--<DataItemTemplate>
                                                                <a href='../Sales/TN_Sales_Order.aspx?id=<%# Eval("ID1")%> &RptFlag=1' target="bor_blank">
                                                                    <%#Eval("DCSONo")%>
                                                                </a>
                                                            </DataItemTemplate>--%>
                                                        </dx:GridViewDataTextColumn>
                                                        <%--<dx:GridViewDataColumn Caption="Customer PO Nos" FieldName="CustomerPONos" Width="125Px"
                                                            VisibleIndex="17">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>--%>
                                                        <dx:GridViewDataColumn Caption="Stock Point" FieldName="StockPoint" Width="100"
                                                            VisibleIndex="20">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="120Px"
                                                            VisibleIndex="21">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Item" FieldName="Item" Width="200" VisibleIndex="22">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="THREADS - Articel No" FieldName="Articel" Width="200"
                                                            VisibleIndex="23">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="THREADS - Tkt" FieldName="Tkt" Width="200" VisibleIndex="24">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="THREADS - Quality" FieldName="Quality" Width="200"
                                                            VisibleIndex="25">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="THREADS - Brand" FieldName="Brand" Width="200"
                                                            VisibleIndex="26">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="THREADS - Shade" FieldName="Shade" Width="200"
                                                            VisibleIndex="27">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="THREADS - Size" FieldName="Size" Width="200" VisibleIndex="28">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="THREADS - Color Group" FieldName="Color" Width="200"
                                                            VisibleIndex="29">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="GENERAL ITMES - Name" FieldName="GName" Width="200"
                                                            VisibleIndex="30">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="80" VisibleIndex="31">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Qty" FieldName="Qty" Width="80Px" VisibleIndex="32">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Sale Rate" FieldName="SaleRate" Width="90Px"
                                                            VisibleIndex="33">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Item Amount" FieldName="ItemAmount" Width="130Px"
                                                            VisibleIndex="34">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Tax %" FieldName="Tax" Width="80Px"
                                                            VisibleIndex="35">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Tax Amount" FieldName="TaxAmount" Width="100Px"
                                                            VisibleIndex="36">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Other Amounts" FieldName="OtherAmounts" Width="130Px"
                                                            VisibleIndex="37">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Tot Item Amount" FieldName="TotItemAmount" Width="130Px"
                                                            VisibleIndex="38">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn> 
                                                        <dx:GridViewDataColumn Caption="Sale Ret Nos" FieldName="SaleRetNos" Width="120Px"
                                                            VisibleIndex="39">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                            <%--<DataItemTemplate>
                                                                <asp:HyperLink ID="SaleRetNos" runat="server" Text='' Target="_new" onclick='<%# String.Format(" openNewWindows({0}, ""{1}"", ""{2}"");", Eval("SaleID"), Eval("SaleRetNos"), "5") %> '
                                                                    NavigateUrl="" onmouseover='cursor(this)'><u><%#Eval("SaleRetNos")%></u>
                                                                </asp:HyperLink>
                                                            </DataItemTemplate>--%>
                                                        </dx:GridViewDataColumn>
                                                        <dx:GridViewDataColumn Caption="Sale Ret Qty" FieldName="SaleRetQty" Width="105Px"
                                                            VisibleIndex="40">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                          <dx:GridViewDataColumn Caption="Total Inv Qty" FieldName="TotInvQty" Width="130Px"
                                                            VisibleIndex="41">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn> 
                                                          <dx:GridViewDataColumn Caption="Total Inv Amount" FieldName="TotalInvAmount" Width="140Px"
                                                            VisibleIndex="42">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Right">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn> 
                                                        <dx:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="200Px" VisibleIndex="43">
                                                            <HeaderStyle HorizontalAlign="Center" />
                                                            <CellStyle HorizontalAlign="Left">
                                                            </CellStyle>
                                                        </dx:GridViewDataColumn>
                                                    </Columns>
                                                    <Styles>
                                                        <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                                        </Header>
                                                        <AlternatingRow BackColor="#B1D6FA">
                                                        </AlternatingRow>
                                                        <Footer BackColor="#3c7eae">
                                                        </Footer>
                                                    </Styles>
                                                    <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true" HorizontalScrollBarMode="Visible"
                                                        ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                    <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                    <SettingsBehavior ColumnResizeMode="Control" />
                                                    <TotalSummary>
                                                        <dx:ASPxSummaryItem DisplayFormat="Total : " FieldName="UOM" ShowInColumn="UOM"
                                                            ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="Qty" ShowInColumn="Qty"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="ItemAmount" ShowInColumn="Item Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TaxAmount" ShowInColumn="Tax Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="OtherAmounts" ShowInColumn="Other Amounts"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotItemAmount" ShowInColumn="Tot Item Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="SaleRetQty" ShowInColumn="Sale Ret Qty"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                        <dx:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalInvQty" ShowInColumn="Total Inv Qty"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                      <%--  <dxwgv:ASPxSummaryItem DisplayFormat="{0:n2}" FieldName="TotalInvAmount" ShowInColumn="Total Inv Amount"
                                                            ShowInGroupFooterColumn="true" SummaryType="Sum" />--%>
                                                    </TotalSummary>
                                                    <Styles Footer-Font-Bold="true" Footer-HorizontalAlign="Right">
                                                    </Styles>
                                                    <ClientSideEvents CustomizationWindowCloseUp="gv_SDDetail_CustomizationWindowCloseUp" />
                                                </dx:ASPxGridView>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="20">
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <center>
        <table>
            <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpdatePanelSecond">
                        <ProgressTemplate>
                            <div id="progressBackgroundFilter">
                            </div>
                            <div id="processMessage">
                                Loading…<br />
                                <br />
                                <img src="../images/Progress.gif" alt="" id="Progress" /></div>
                            &nbsp;
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>
    <table cellspacing="0" cellpadding="0" border="0" align="center" width="1500">
        <tr>
            <td>
                <dx:ASPxGridViewExporter ID="gvexp_SD" TopMargin="19" LeftMargin="19" RightMargin="19"
                    BottomMargin="19" runat="server">
                    <PageHeader>
                        <Font Size="Smaller"></Font>
                    </PageHeader>
                    <PageFooter>
                        <Font Size="Smaller"></Font>
                    </PageFooter>
                </dx:ASPxGridViewExporter>
            </td>
            <td class="lbl">
                &nbsp;
                <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="20">
                    <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                    <%-- <asp:ListItem Text="Csv" Value="1"></asp:ListItem>--%>
                    <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    <%--<asp:ListItem Text="Rtf" Value="4"></asp:ListItem>--%>
                </asp:DropDownList>
                &nbsp;
                <asp:Button ID="btn_export" TabIndex="21" runat="server" CssClass="btn" Text="Export">
                </asp:Button>
            </td>
        </tr>
    </table>
    <br />
</asp:Content>

