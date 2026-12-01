<%@ Page Language="VB" MaintainScrollPositionOnPostback="true" AutoEventWireup="true" MasterPageFile="~/General/Transaction.master"
    CodeFile="RP_ItemList_Properties.aspx.vb" Inherits="Reports_RP_ItemList_Properties"
    Title="Item List Properties" %>

<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<asp:Content ID="Content1" ContentPlaceHolderID="contentPlaceHolder1" runat="server">

    <script language='JavaScript' src="../js/RP_ItemList_Properties.js?v=1.5" type='text/javascript'></script>

    <script language='JavaScript' src="../js/UsrCtrl.js" type='text/javascript'></script>

    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>

    <script type="text/javascript">
        var tim = 0;
        window.onload = function (e) {
            reload();
        }
        function reload() {
            //     window.onload = function(e){ 

            tim = setInterval(function () {


                var hidLoad = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hidLoad");

                postBackHiddenField(PageContent + "hidLoad");

            }, 60000);

        }
        function canceltimer() {
            window.clearTimeout(tim);  // cancel the timer on each mousemove/click
            reload();  // and restart it
        }
        function setScroll(val) {
            canceltimer();
            document.getElementById("IdeatecTransaction_ContentPlaceHolder1_scrollPos").value = val.scrollTop;

        }

        function scrollTo(what) {

            if (what != "0")

                document.getElementById(what).scrollTop = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_scrollPos").value;

        }

    </script>


    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </services>
    </asp:ScriptManager>
    <br />

    <asp:UpdatePanel ID="UpdatePanelSecond" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
        <contenttemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="800" align="center" class="bor_table">
                <tbody>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td class="head">
                            Item List Properties
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:HiddenField ID="hidPropertyGroup" runat="server" />
                            <asp:HiddenField ID="hidFillGrid" runat="server" />
                              <asp:HiddenField ID="hidLoad" runat="server" />
                               <asp:HiddenField ID="hdnScrollTop" runat="server" Value="0" />
                                <asp:HiddenField ID="hidLoadRow" runat="server" />
                                  <asp:HiddenField ID="hidRow" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td align="center" class="hiddencol">
                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <table cellspacing="0" cellpadding="0" width="130" border="0" align="center">
                                <tbody>
                                    <tr>
                                        <td class="hiddencol">
                                            Status
                                        </td>
                                        <td style="height: 23px" class="hiddencol">
                                            <asp:DropDownList runat="server" ID="cboStatus" CssClass="txtbox" AutoPostBack="false">
                                                <asp:ListItem Value="-1">All</asp:ListItem>
                                                <asp:ListItem Value="1">Active</asp:ListItem>
                                                <asp:ListItem Value="0">InActive</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="15" colspan="2">
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <table align="center">
                                                <tr>
                                                    <td style="height: 18px" class="hiddencol">
                                                        <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" CssClass="btn"
                                                            Width="60" Text="Search"></asp:Button>
                                                    </td>
                                                    <td style="height: 18px" class="hiddencol">
                                                        <asp:Button ID="btnClear" runat="server" CssClass="btn" Width="60" Text="Clear">
                                                        </asp:Button>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                       <input id="scrollPos" runat="server" type="hidden" value="0" />

<%--<div id="autoScroll" style="width: 100%; overflow: auto;" onscroll="javascript:setScroll(this);" onmousemove = "canceltimer()";  onclick = "canceltimer();" runat="server" >--%>
                            <asp:UpdatePanel ID="UpdatePanel2" UpdateMode="Conditional" runat="server">
                                <ContentTemplate>
                                 
                                     <dxwgv:ASPxGridView ID="gvwItems" runat="server" AutoGenerateColumns="True" KeyFieldName="ItemID"
                                        SettingsPager-PageSize="10" ClientInstanceName="gvwItems" Width="848px"  >
                                        <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                            ShowGroupPanel="True" ShowHeaderFilterButton="True"    />
                                        <Styles>
                                            <Cell HorizontalAlign="Left">
                                            </Cell>
                                        </Styles>
                                        <SettingsPager AllButton-Visible="true">
                                        </SettingsPager>
                                    </dxwgv:ASPxGridView>
                                
                                </ContentTemplate>
                                <Triggers>
        <asp:AsyncPostBackTrigger ControlID="hidLoad" EventName="ValueChanged" />
    </Triggers> 
                            </asp:UpdatePanel>
                            <%--</div> --%>
                              
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    
                    
               <%--<tr>
                        <td height="15">
                        </td>
                    </tr>--%>      
                </tbody>
            </table>
        </contenttemplate>

    </asp:UpdatePanel>


            <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                <tr>
                    <td>
                        <dxwgv:ASPxGridViewExporter ID="gvexport_Item" GridViewID="gvwItems" TopMargin="19" LeftMargin="19" RightMargin="19" BottomMargin="19" MaxColumnWidth="100"
                            runat="server">
                            <PageHeader>
                                <Font Size="Smaller"></Font>
                            </PageHeader>
                            <PageFooter>
                                <Font Size="Smaller"></Font>
                            </PageFooter>
                        </dxwgv:ASPxGridViewExporter>
                    </td>
                </tr>
                <tr>
                    <td height="10"></td>
                </tr>
                <tr>
                    <td colspan="4">
                        <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
                            <tr>
                                <td class="lbl">
                                    <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                                        <%--   <asp:ListItem Text="Select" Value="-1"></asp:ListItem>--%>
                                        <%--<asp:ListItem Text="Csv" Value="1"></asp:ListItem>--%>
                                        <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Xls" Value="3" Selected="True"></asp:ListItem>
                                        <%--<asp:ListItem Text="Rtf" Value="4"></asp:ListItem>--%>
                                    </asp:DropDownList>
                                    <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export"></asp:Button>
                                </td>
                            </tr>

                        </table>
                    </td>

                </tr>
                <tr>
                    <td height="15"></td>
                </tr>
            </table>


    <br />
</asp:Content>
