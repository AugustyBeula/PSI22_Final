<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_CommonItemPricing.aspx.vb" Inherits="Reports_RP_CommonItemPricing" Title="Common Item Pricing" %>

<%@ Register TagPrefix="usrctrl" TagName="GridExporter" Src="~/Usr_Ctrl/GRIDExport.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>


<%--<%@ Register Assembly ="DevExpress.XtraRichEdit.v8.3,Version=8.3.4.0, Culture=neutral, PublicKeyToken=5377c8e3b72b4073"
    Namespace ="DevExpress.XtraRichEdit" TagPrefix ="dxre" %>--%>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_DateCompare_Job.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_CommonItemPricing.js" type="text/javascript"></script>
    <script language='javascript' src="../js/UsrCtrlReport.js" type="text/javascript"></script>
    <br />
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <br />
    <table border="0" cellpadding="0" cellspacing="0" width="500" align="center" class="bor_table">
        <tr>
            <td class="head" colspan="4">Common Item Pricing</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidCurrDt" runat="server" />
            </td>
        </tr>
        <tr>
            <td height="15" colspan="4"></td>
        </tr>
        <tr>
            <td height="15" colspan="4"></td>
        </tr>
        <tr>
            <td colspan="4">
                <asp:Label ID="lblDate" runat="server" Text="Date" CssClass="lbl">
                </asp:Label>
                <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px" maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp
                <button id="btnDate" type="reset" causesvalidation="false" class="btn">...</button>
            </td>
        </tr>
        <tr>
            <td height="15" colspan="4"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800" class="bor_table" align="center">
                    <tr>
                        <td height="12" bgcolor="A0C6F7"></td>
                    </tr>
                    <tr>
                        <td align="center">
                            <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
        <tr>
            <td colspan="4">
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55" TabIndex="9" OnClientClick="return fnDtValidate();"></asp:Button></td>
                        <td>
                            <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="10"></asp:Button></td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <%--<tr>
<td align="center"> 
<dxe:ASPxButton ID="btnExport" runat="server" HorizontalAlign="Center" text="Export" tabindex="9" AutoPostBack="true" CssFilePath="~/css/stylz.css" CssPostfix="css" CssClass="btn" width="60px" height="17px">
</dxe:ASPxButton>
</td>
</tr>--%>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label runat="server" ID="lblerrmsg" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td height="15" colspan="4"></td>
        </tr>
        <tr>
            <td align="Center" colspan="4">
                <dxwgv:ASPxGridView ID="gvwCommonItemPricing" runat="server" AutoGenerateColumns="False"
                    Width="500px" ClientInstanceName="gvwCommonItemPricing">
                    <Columns>
                        <%--        <dxwgv:GridViewDataColumn FieldName ="" Caption ="" Visible ="true" VisibleIndex ="0" Width="100">
        <HeaderStyle HorizontalAlign ="Center" />
        <CellStyle HorizontalAlign ="Left" >
        </CellStyle>
        </dxwgv:GridViewDataColumn>--%>
                        <dxwgv:GridViewDataColumn FieldName="PartNumber" Caption="Part Number" Visible="true"
                            VisibleIndex="0" Width="150">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="ItemName" Caption="Item Name" Visible="true"
                            VisibleIndex="1" Width="400">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="ItemID" Caption="ItemID" Visible="false" VisibleIndex="2"
                            Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Left">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="SaleRate" Caption="Sale Rate" Visible="true"
                            VisibleIndex="4" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn FieldName="PurchaseRate" Caption="Purchase Rate" Visible="true"
                            VisibleIndex="3" Width="100">
                            <HeaderStyle HorizontalAlign="Center" />
                            <CellStyle HorizontalAlign="Right">
                            </CellStyle>
                        </dxwgv:GridViewDataColumn>
                    </Columns>
                    <Settings ShowFooter="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFilterRow="True"
                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                </dxwgv:ASPxGridView>
            </td>
        </tr>
        <tr>
            <td height="10" colspan="4"></td>
        </tr>
        <%--<tr>
<td>
<dxwgv:ASPxGridViewExporter ID="gweCommonItemPricing" GridViewID ="gvwCommonItemPricing" runat="server">
</dxwgv:ASPxGridViewExporter>
</td>
</tr>--%>
        <tr>
            <td>
                <usrctrl:GridExporter ID="gvwExporter" runat="server"></usrctrl:GridExporter>
            </td>
        </tr>
        <%--<tr>
<tr>
<td>
<dxwgv:ASPxGridViewExporter ID ="gweCommonItemPricing" GridViewID ="gvwCommonItemPricing" runat="server">
</dxwgv:ASPxGridViewExporter>
</td>
</tr>--%>
        <%--        <triggers>
<asp:PostBackTrigger ControlID="gvwExporter" />
</triggers>--%>
        <tr>
            <td height="10" colspan="4"></td>
        </tr>
    </table>
</asp:Content>


