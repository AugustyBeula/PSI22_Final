<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_MasterFormulation_Register.aspx.vb" Inherits="Reports_RP_MasterFormulation_Register"
    Title="Master Formulation Register Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2" Namespace="DevExpress.Web"
    TagPrefix="dxe" %>
<%@ Register TagPrefix="usrctrl" TagName="Header" Src="~/Usr_Ctrl/UsrCtrk_ItemSearchQuery_Stock_Property.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager runat="server">
        <Services>
            <asp:ServiceReference Path="../WebService/SearchList.asmx" />
        </Services>
    </asp:ScriptManager>
    <br />

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/Rp_MasterFormulation.js" type="text/javascript"></script>
    <table border="0" cellpadding="0" cellspacing="0" width="900" align="center" class="bor_table">
        <tr>
            <td class="head">Master Formulation Report</td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidFromDte" runat="server" />
                <asp:HiddenField ID="hidToDte" runat="server" />
            </td>
        </tr>
        <!--Top-->
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="900">
                    <tr>
                        <!--Left-->
                        <td width="450">
                            <table border="0" cellpadding="0" cellspacing="0" width="450">
                                <tr>
                                    <td class="lbl" width="90">Date From</td>
                                    <td width="130">
                                        <table>
                                            <tr>
                                                <td>
                                                    <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                                        maxlength="50" borderwidth="1px" type="text" readonly="readOnly" tabindex="1" /></td>
                                    </td>
                                    <td width="20"></td>
                                    <td>
                                        <button id="btndtfrm" value="..." type="reset" causesvalidation="false" class="btn"
                                            tabindex="2">
                                            ...</button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="lbl" width="30">To</td>
                        <td width="200">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly" tabindex="3">&nbsp;
                                        <button class="btn" id="btnreqdt" type="reset" value="..." causesvalidation="false"
                                            tabindex="4">
                                            ...</button></td>
                    </tr>
                </table>
            </td>
            <!--End Left-->
            <!--Right-->
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="450">
                    <tr>
                        <td height="30" colspan="2"></td>
                    </tr>
                </table>
            </td>
            <!--End Right-->
        </tr>
    </table>
    </td>
        </tr>
        <tr>
            <td height="10"></td>
        </tr>
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" width="900">
                <tr>
                    <td width="23"></td>
                    <td align="center" width="853" class="bor_table">
                        <usrctrl:Header ID="GRID" runat="server"></usrctrl:Header>
                    </td>
                    <td width="24"></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td height="20" align="center">
            <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
    </tr>
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                <tr>
                    <td>
                        <asp:Button runat="server" ID="btnSearch" CssClass="btn" Text="Search" Width="55"
                            TabIndex="7"></asp:Button></td>
                    <td>
                        <asp:Button runat="server" ID="btnClear" CssClass="btn" Text="Clear" Width="55" TabIndex="8"
                            OnClientClick="clearAll();"></asp:Button></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td height="15"></td>
    </tr>
    <!--End Top-->
    <!--Report-->
    <tr>
        <td>
            <table border="0" cellpadding="0" cellspacing="0" width="900">
                <tr>
                    <td>
                        <asp:Panel ID="pnlGrid" runat="server" Style="padding-left: 10px; padding-right: 10px;"
                            ScrollBars="Horizontal" Width="900">
                            <dxwgv:ASPxGridView ID="gv_MasterFormulation" AutoGenerateColumns="false" runat="server"
                                KeyFieldName="DesignID" Width="1170px" DataSourceID="SqlDS_MasterFormulation">
                                <Columns>
                                    <dxwgv:GridViewDataColumn Caption="S.No" Width="50Px" VisibleIndex="1">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Design No" FieldName="DesignNo" Width="130Px" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="Date" Caption="Date" VisibleIndex="3" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy"
                                        Visible="true" Width="80px" Settings-AllowAutoFilter="False" >
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn Caption="Process Loss%" FieldName="ProcessLossPercent"
                                        Width="95Px" VisibleIndex="4">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Direct Expenses" FieldName="DirectExpenses" Width="100Px"
                                        VisibleIndex="5">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Right">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Approved Status" FieldName="ApprovedStatus" Width="110Px"
                                        VisibleIndex="6">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataDateColumn FieldName="ApprovedDate" Caption="Approved Date" VisibleIndex="7"
                                        PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Visible="true" Width="94px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataDateColumn>
                                    <dxwgv:GridViewDataColumn Caption="Active Status" FieldName="ActiveStatus" Width="84Px"
                                        VisibleIndex="8">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Quality Std.Ref" FieldName="QualityStdRef" Width="173Px"
                                        VisibleIndex="9">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <Settings ShowFilterRow="true" ShowGroupPanel="true" ShowFilterRowMenu="true" ShowFooter="true"
                                    ShowFilterBar="Visible" ShowHeaderFilterButton="true" />
                                <SettingsBehavior ColumnResizeMode="Control" />
                                <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" ExportMode="All" />
                                <Templates>
                                    <DetailRow>
                                        <dxtc:ASPxPageControl ID="pclJobCardDet" runat="server">
                                            <TabPages>
                                                <dxtc:TabPage Text="Item Details">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_MasterFormuItem" AutoGenerateColumns="false" runat="server"
                                                                Width="820px" OnBeforePerformDataSelect="Sb_MasterFormuItem" DataSourceID="SqlDS_MasterFormuItem">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="170Px"
                                                                        VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="610Px" VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="50Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="60Px" VisibleIndex="4">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                                <dxtc:TabPage Text="Stage Details">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_MasterFormuStage" AutoGenerateColumns="false" runat="server"
                                                                Width="620px" OnBeforePerformDataSelect="Sb_MasterFormuStage" DataSourceID="SqlDS_MasterFormuStage">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="Stage" FieldName="Stage" Width="110Px" VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Production @" FieldName="ProductionType" Width="80Px"
                                                                        VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Unit/Contractor Name" FieldName="Contractor" Width="400Px"
                                                                        VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Expenses" FieldName="Expenses" Width="110Px" VisibleIndex="4">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Consumable Cost" FieldName="Consumable_Cost" Width="100Px"
                                                                        VisibleIndex="5">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                                <dxtc:TabPage Text="Raw Material Details">
                                                    <ContentCollection>
                                                        <dxw:ContentControl runat="server">
                                                            <dxwgv:ASPxGridView ID="gv_MasterFormuRawMatr" AutoGenerateColumns="false" runat="server"
                                                                Width="920px" OnBeforePerformDataSelect="Sb_MasterFormuRawMaterial" DataSourceID="SqlDS_MasterFormuRawMatrl">
                                                                <Columns>
                                                                    <dxwgv:GridViewDataColumn Caption="Stage" FieldName="Stage" Width="70Px" VisibleIndex="1">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="200Px"
                                                                        VisibleIndex="2">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="Item" Width="620Px" VisibleIndex="3">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Qty" Width="70Px" VisibleIndex="4">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Right">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="TransUOM" Width="50Px" VisibleIndex="5">
                                                                        <HeaderStyle HorizontalAlign="Center" />
                                                                        <CellStyle HorizontalAlign="Left">
                                                                        </CellStyle>
                                                                    </dxwgv:GridViewDataColumn>
                                                                </Columns>
                                                                <SettingsBehavior ColumnResizeMode="Control" />
                                                            </dxwgv:ASPxGridView>
                                                        </dxw:ContentControl>
                                                    </ContentCollection>
                                                </dxtc:TabPage>
                                            </TabPages>
                                        </dxtc:ASPxPageControl>
                                    </DetailRow>
                                </Templates>
                            </dxwgv:ASPxGridView>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <!--End Report-->
    <!--Bottom-->
    <tr>
        <td height="20"></td>
    </tr>
    <tr>
        <td>
            <table cellspacing="0" cellpadding="0" align="center" width="500">
                <tr>
                    <td colspan="6">
                        <dxwgv:ASPxGridViewExporter runat="server" ID="gvExp_MasterFormulation" GridViewID="gv_MasterFormulation">
                        </dxwgv:ASPxGridViewExporter>
                    </td>
                </tr>
                <tr>
                    <td width="100" height="38" class="lbl">
                        <asp:Label ID="lblEMode" runat="server" Text="Export Option"></asp:Label></td>
                    <td width="130">
                        <asp:DropDownList ID="cboEMode" runat="server" Width="120" CssClass="txtbox" TabIndex="8"
                            Height="20">
                            <asp:ListItem Value="0">Master</asp:ListItem>
                            <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td width="100" class="lbl">
                        <asp:Label ID="lblEType" runat="server" Text="Export Type"></asp:Label></td>
                    <td width="90">
                        <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="80" TabIndex="9"
                            Height="20">
                            <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                            <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                            <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                        </asp:DropDownList></td>
                    <td width="80">
                        <asp:Button ID="btn_export" runat="server" Text="Export" CssClass="btn" TabIndex="10"
                            OnClientClick="return fnExport();" /></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td height="20">
            <asp:SqlDataSource ID="SqlDS_MasterFormulation" runat="server" SelectCommand="RP_10504_S_MasterFormulation"
                SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                CancelSelectOnNullParameter="false">
                <SelectParameters>
                    <asp:Parameter Name="DateFrom" DbType="datetime" />
                    <asp:Parameter Name="DateTo" DbType="datetime" />
                    <asp:Parameter Name="ItemName" DbType="String" />
                    <asp:Parameter Name="ItemCode" DbType="String" />
                    <asp:Parameter Name="PropertyGroup" DbType="String" />
                    <asp:Parameter Name="strWHProp" DbType="String" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDS_MasterFormuItem" runat="server" SelectCommand="RP_10505_S_MasterFormulationItem"
                SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                CancelSelectOnNullParameter="false">
                <SelectParameters>
                    <asp:Parameter Name="DesignID" DbType="Int64" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDS_MasterFormuStage" runat="server" SelectCommand="RP_10506_S_MasterFormulationStage"
                SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                CancelSelectOnNullParameter="false">
                <SelectParameters>
                    <asp:Parameter Name="DesignID" DbType="Int64" />
                </SelectParameters>
            </asp:SqlDataSource>
            <asp:SqlDataSource ID="SqlDS_MasterFormuRawMatrl" runat="server" SelectCommand="RP_10507_S_MasterFormulationRawMtrl"
                SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                CancelSelectOnNullParameter="false">
                <SelectParameters>
                    <asp:Parameter Name="DesignID" DbType="Int64" />
                </SelectParameters>
            </asp:SqlDataSource>
        </td>
    </tr>
    <!--End Bottom-->
    </table>
    <br />
</asp:Content>
