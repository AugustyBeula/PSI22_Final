<%@ Page Title="Quotation Status Report" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_QuatationStatusReport_DevEx.aspx.vb" Inherits="Reports_RP_QuatationStatusReport_DevEx" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>


<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js?v=1.1" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_QuotationStatusReport_DevEx.js?v=2.1" type="text/javascript"></script>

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


        function openNewWindows(QuotationID, SONo, Flag) {
            
            if ((SONo != "")) {
                var $dialog = null;
                var url = "../General/GN_QuotationStatusReg.aspx?QuotationID=" + QuotationID + "&Flag=" + Flag;
                OpenModalDialog(url);
            }
                //--------------------------------------------------------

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


    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">

        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanelSecond" width="1500px" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="1500px" bgcolor="#EBF3FB" class="bor_table"
                align="center">
                <tr>
                    <td class="head" style="width: 80%">
                        <table cellspacing="0" cellpadding="0" border="0" style="width: 50%">
                            <tbody>
                                <tr>
                                    <td style="width: 60px">
                                        <asp:UpdatePanel ID="uplFilter" style="width: 60px" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:CheckBox ID="chkFilters" onclick="fnGetIfFilters()" runat="server" Text="Filter"
                                                    TabIndex="1"></asp:CheckBox>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td bgcolor="#3C7EAE" style="width: 94%; padding-left: 450px" align="left">Quotation Status Report</td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                    <asp:HiddenField ID="hidFinStartDate" runat="server" />
                    <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                    <asp:HiddenField ID="hidFinEndDate" runat="server" />
                    <asp:HiddenField ID="HiddenField2" runat="server" />
                    <asp:HiddenField ID="hidFromDte" runat="server" />
                    <asp:HiddenField ID="hidToDte" runat="server" />
                    <asp:HiddenField ID="hidCustCheck" runat="server" />
                    <asp:HiddenField ID="hidCustCheckChanged" runat="server" />
                    <asp:HiddenField ID="HiddenField3" runat="server" />
                    <asp:HiddenField ID="hidcustomerid" runat="server"></asp:HiddenField>
                    <asp:HiddenField ID="HidFinYear" runat="server" />
                    <asp:HiddenField ID="hidCurDate" runat="server" />
                    <asp:HiddenField ID="hidScreenwidth" runat="server" />
                    <asp:HiddenField ID="hiddetail" runat="server" />


                </tr>
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlDateFilter" runat="server">
                            <table border="0" cellpadding="0" cellspacing="0" align="left">
                                <tr>
                                    <td colspan="6">
                                        <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td style="width: 820px">
                                        <table border="0" cellpadding="0" cellspacing="0" align="left" style="width: 166%">
                                            <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" align="left" style="width: 166%">
                                                        <tr>
                                                             <td class="lbl" width="70px">Customer</td>
                                                            <td width="250px">
                                                                <usrctrl:SearchList ID="usrctrlCustomer" runat="server" DelayTime="250" ItemSelectedJsFn="fnCustSelected();" ListHeight="75" MaxLength="50" TabIndex="1" UsrCtrlWidth="230" ValidateJsFn="fnCustomerValidate();" WebFunctionName="GetCustNewData" WebServiceName="SearchList" />
                                                                <asp:HiddenField ID="hidCustomer" runat="server" />
                                                            </td>
                                                            <td width="50px"></td>
                                                            <td class="lbl" style="align: left; width: 160px;">V.No From
                                                                  <asp:TextBox ID="txtVoucherFrom" runat="server" BorderWidth="1px" CssClass="txtbox" MaxLength="50" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" TabIndex="2" Width="81px"></asp:TextBox>
                                                            </td>
                                                            <td class="lbl" style="width: 145px">V.No To
                                                                  <asp:TextBox ID="txtVoucherTo" runat="server" BorderWidth="1px" CssClass="txtbox" MaxLength="50" onkeypress="if (isNaN( String.fromCharCode(event.keyCode) )) return false;" TabIndex="3" Width="81px"></asp:TextBox>
                                                            </td>
                                                            <td width="53px"></td>
                                                            <td class="lbl" style="width: 240px;">V.Date From
                                                                  <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                                                      maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />
                                                                &nbsp;
                                                                  <button id="btndtfrm" causesvalidation="false" class="btn" tabindex="4" type="reset" value="...">
                                                                      ...
                                                                  </button>
                                                                &nbsp;&nbsp;&nbsp; </td>
                                                            <td class="lbl" style="width: 70px">V.Date To</td>
                                                            <td>
                                                                <input id="txtDateTo" runat="server" borderwidth="1px" class="txtbox_date" enabled="false" maxlength="50" readonly="readOnly" type="text" width="81px">&nbsp;
                                                                  <button id="btnreqdt" causesvalidation="false" class="btn" tabindex="5" type="reset" value="..." width="20px">
                                                                      ...
                                                                  </button>
                                                                </input>
                                                            </td>
                                                           
                                                        </tr>
                                                    </table>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td colspan="6" height="15"></td>
                                            </tr>
                                           <%-- <tr>
                                                <td>
                                                    <table border="0" cellpadding="0" cellspacing="0" align="left" style="width: 166%">
                                                        <tr>
                                                            <td width="250px"></td>
                                                            <td class="lbl" width="70px">Customer</td>
                                                            <td width="250px">
                                                               
                                                            </td>
                                                            <td width="50px"></td>
                                                            <td class="lbl" width="70px">Order By</td>
                                                            <td style="width: 173px">
                                                                <asp:DropDownList ID="cboOrderBy" runat="server" CssClass="txtbox" TabIndex="6">
                                                                    <asp:ListItem Text="Q.No" Value="1"></asp:ListItem>
                                                                    <asp:ListItem Value="2">Q.Date</asp:ListItem>
                                                                    <asp:ListItem Value="3">Customer</asp:ListItem>
                                                                </asp:DropDownList>

                                                            </td>
                                                            <td width="43px"></td>
                                                            <td>
                                                                <td class="lbl" width="50px">Sort By</td>
                                                                <td>
                                                                    <asp:DropDownList ID="cboOrder" runat="server" CssClass="txtbox" TabIndex="7">
                                                                        <asp:ListItem Value="-1">Desc</asp:ListItem>
                                                                        <asp:ListItem Text="Asc" Value="1"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>--%>
                                        </table>

                                        <tr>
                                            <td colspan="2" height="10">&nbsp;</td>
                                        </tr>
                                <tr>
                                    <%--                                <td style="width: 50px"></td>--%>
                                    <td style="width: 820px; padding-left: 300px">
                                        <asp:Button ID="btnSearch" runat="server" Style="margin-left: 310px" CssClass="btn" OnClientClick="return fnvnovalidate();" TabIndex="6" Text="Search" Width="50px" />
                                        <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return fnctrlclear();" TabIndex="7" Text="Clear" Width="50px" />
                                    </td>
                                    <td colspan="1" align="right" style="width: 123px">&nbsp;</td>
                                    <td align="left" style="width: 114px">&nbsp;</td>
                                </tr>
                        </asp:Panel>
            </table>
            <%--  </td>
              
            
             </td>
                </tr>--%>
            <tr>
                <td height="10"></td>
            </tr>
            <tr>

                <td>

                    <dx:ASPxButton ID="buttonToggleCustomWindow" runat="server" Text="Show Customization Window"
                        AutoPostBack="false" TabIndex="20" ClientInstanceName="btnToggleCustomWindow">
                        <ClientSideEvents Click="function(s, e) {OnBtnToggleCustomWindowClick(s,e);}" />
                    </dx:ASPxButton>

                </td>
            </tr>
            <tr>
                <td height="15"></td>
            </tr>
            <tr>
                <td style="width: 1500px">
                    <table align="left">
                        <tr>
                            <td align="left">
                                <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:Panel ID="PnlMaster" runat="server" align="center" Width="4000px" ScrollBars="Horizontal">
                                            <dxwgv:ASPxGridView ID="gv_QuatationStat" ClientInstanceName="gv_QuatationStat" runat="server" AutoGenerateColumns="false">
                                                <ClientSideEvents CustomizationWindowCloseUp="OnCustomizationWindowCloseUp" />
                                                <settingscustomizationwindow enabled="True" />
                                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" HorizontalScrollBarMode="Visible"
                                                    ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                                <SettingsPager AllButton-Visible="true" PrevPageButton-Visible="true" PageSize="10"
                                                    NextPageButton-Visible="true">
                                                </SettingsPager>
                                                <Columns>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="S.No"  Settings-AllowAutoFilter="False" Settings-AllowSort="False" Settings-AllowGroup="False" Settings-AllowHeaderFilter="False" Width="50px">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Q.No" Width="70px" FieldName="QNo">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <a href='../Sales/TN_Quotation.aspx?id=<%# Eval("QuotationID")%> &amp;FA_VFlag=1'
                                                                target="_blank">
                                                                <%#Eval("QNo")%>
                                                            </a>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataDateColumn runat="Server" Caption="Date" Width="100px" Settings-AllowAutoFilter="false" SettingsHeaderFilter-DateRangePickerSettings-DisplayFormatString="DD-MMM-YYYY" FieldName="Date">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormat="Custom" EditFormatString="dd-MMM-yyyy">
                                                        </PropertiesDateEdit>
                                                    </dxwgv:GridViewDataDateColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Customer" Width="250px" FieldName="CustomerName">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Executive" Width="250px" FieldName="Executive">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Reference" Width="200px" FieldName="Reference">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Customer Reference" Width="200px" FieldName="CustomerReference">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Validity" Width="200px" FieldName="Validity">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Part No" Width="150px" FieldName="PartNumber">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Item" Width="150px" FieldName="ItemName">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="UOM" Width="100px" FieldName="UOM">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Quantity" Width="100px" FieldName="Quantity">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tax" Width="100px" FieldName="Tax">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Rate" Width="150px" FieldName="Rate">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Item Amount" Width="150px" FieldName="Amount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tax Amount" Width="150px" FieldName="TaxAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Other Amount" Width="150px" FieldName="OtherAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="SO No" Width="100px" FieldName="SONo">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <asp:HyperLink ID="SONo" runat="server" Text='' Target="_new" onclick='<%# String.Format(" openNewWindows({0}, ""{1}"", ""{2}"");", Eval("QuotationID"), Eval("SONo"), "1")%> '
                                                                onmouseover='cursor(this)'><u><%#Eval("SONo")%></u>
                                                            </asp:HyperLink>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="SO Qty" Width="100px" FieldName="SOQty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Inv No" Width="100px" FieldName="InvNo">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="center">
                                                        </CellStyle>
                                                        <DataItemTemplate>
                                                            <asp:HyperLink ID="InvNo" runat="server" Text='' Target="_new" onclick='<%# String.Format(" openNewWindows({0}, ""{1}"", ""{2}"");", Eval("QuotationID"), Eval("InvNo"), "2")%> '
                                                                onmouseover='cursor(this)'><u><%#Eval("InvNo")%></u>
                                                            </asp:HyperLink>
                                                        </DataItemTemplate>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Inv Qty" Width="100px" FieldName="InvQty">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Inv Amt" Width="150px" FieldName="InvAmt">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Qty" Width="100px" FieldName="TotalQuantity">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Amt" Width="100px" FieldName="TotalAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Tax Amt" Width="100px" FieldName="TotalTaxAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Tot Other Amt" Width="110px" FieldName="TotalOtherAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Grand Tot Amt" Width="150px" FieldName="GrandTotalAmount">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="Right">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                    <dxwgv:GridViewDataColumn runat="Server" Caption="Remarks" Width="200px" FieldName="Remarks">
                                                        <HeaderStyle HorizontalAlign="Center" />
                                                        <CellStyle HorizontalAlign="left">
                                                        </CellStyle>
                                                    </dxwgv:GridViewDataColumn>
                                                </Columns>
                                                <TotalSummary>
                                                    <dx:ASPxSummaryItem DisplayFormat="Grand Total : " FieldName="ItemName" ShowInColumn="Item"
                                                        ShowInGroupFooterColumn="true" SummaryType="Count" />
                                                    <dx:ASPxSummaryItem  FieldName="GrandTotalAmount"  ShowInColumn="Grand Tot Amt"
                                                         SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem  FieldName="TotalOtherAmount" ShowInColumn="TotalOtherAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem  FieldName="TotalTaxAmount" ShowInColumn="TotalTaxAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem  FieldName="TotalAmount" ShowInColumn="TotalAmount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="TotalQuantity" ShowInColumn="TotalQuantity"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="Quantity" ShowInColumn="Quantity"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem  FieldName="InvAmt" ShowInColumn="Inv Amt"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="InvQty" ShowInColumn="Inv Qty"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem  FieldName="Amount" ShowInColumn="Item Amount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem DisplayFormat="{0}" FieldName="SOQty" ShowInColumn="SO Qty"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem  FieldName="TaxAmount" ShowInColumn="Tax Amount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                    <dx:ASPxSummaryItem  FieldName="OtherAmount" ShowInColumn="Other Amount"
                                                        ShowInGroupFooterColumn="true" SummaryType="Sum" />
                                                </TotalSummary>
                                                <Styles>
                                                    <Header BackColor="#3c7eae" Font-Bold="true"></Header>
                                                    <AlternatingRow BackColor="#B1D6FA"></AlternatingRow>

                                                    <Footer HorizontalAlign="right" ForeColor="White" BackColor="#3c7eae" Font-Bold="true"></Footer>
                                                </Styles>

                                                <settingscustomizationwindow enabled="true" />

                                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                                <Settings ShowGroupPanel="true" ShowHeaderFilterButton="true" />
                                                <SettingsBehavior ColumnResizeMode="Control" />
                                            </dxwgv:ASPxGridView>
                                        </asp:Panel>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_Export" />
        </Triggers>
    </asp:UpdatePanel>
  <%--  <center>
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
    </center>--%>
    <table cellspacing="0" cellpadding="0" border="0" align="center" width="1500">
        <tr>
            <td style="width: 2000px">
                <table cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvExport_SaleReturnDev" TopMargin="19" LeftMargin="19"
                                RightMargin="19" BottomMargin="19" runat="server" GridViewID="gv_QuatationStat">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dx:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr align="center">
                        <td class="lbl">&nbsp;
                            <asp:Label ID="lblEType" runat="server" Width="650px" Text="Export" Height="16px"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="21">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="22" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td height="15"></td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>


</asp:Content>

