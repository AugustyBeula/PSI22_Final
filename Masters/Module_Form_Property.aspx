<%@ Page Title="Module Form Property" Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="Module_Form_Property.aspx.vb" Inherits="Masters_Module_Form_Property" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- Redesign: same look as Masters/Form_Property.aspx (qsx header + cards).
         Original markup: Module_Form_Property.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <style type="text/css">
        .qtn-app .qsx-mfp-card { max-width: 1180px; margin-left: auto; margin-right: auto; }
        .qtn-app .qsx-mfp-card .qs-card__body { padding: 14px 22px 18px; display: flex; justify-content: center; }

        /* grid: same skin as the report grids / Form Property list */
        .qtn-app .qfu-grid { border: 1px solid #d6e2ee !important; border-radius: 8px; overflow: hidden; font-size: 15px; font-family: var(--qs-font); width: 640px !important; max-width: 100%; }
        .qtn-app .qfu-grid td[class*="dxgvHeader"] {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            font-size: 14px; font-weight: 600; padding: 10px 14px !important; border-color: #3a6d9e !important;
            text-transform: none;
        }
        .qtn-app .qfu-grid td[class*="dxgvHeader"] td { color: #fff !important; }
        .qtn-app .qfu-grid tr[class*="dxgvDataRow"] > td { padding: 6px 14px !important; line-height: 22px; border-color: #e3ebf3 !important; vertical-align: middle; }
        .qtn-app .qfu-grid tr[class*="dxgvDataRow"], .qtn-app .qfu-grid tr[class*="dxgvDataRow"] > td { background-color: #ffffff !important; }
        .qtn-app .qfu-grid tr[class*="dxgvDataRowAlt"], .qtn-app .qfu-grid tr[class*="dxgvDataRowAlt"] > td { background-color: #e8f1fb !important; }
        .qtn-app .qfu-grid tr[class*="dxgvDataRow"]:hover > td { background-color: #fff2d6 !important; }
        .qtn-app .qfu-grid tr[class*="dxgvDataRow"] > td:first-child { font-weight: 700; color: #24598c; }
        .qtn-app .qfu-grid [class*="dxgvEmptyDataRow"] > td { background: #fff !important; color: #6b819a !important; }

        /* wider Form Property Group column and combo; larger combo text */
        .qtn-app .qfu-grid table[id*="cmbFormPropertyGroup"][class*="dxeButtonEdit"] { width: 140px !important; height: 26px; }
        .qtn-app .qfu-grid table[id*="cmbFormPropertyGroup"][class*="dxeButtonEdit"] input { font-size: 12px !important; }
        /* Form Property Group combo keeps the DevExpress look (as in the original page);
           only the arrow button takes the grid header's steel blue */
        .qtn-app .qfu-grid table[id*="cmbFormPropertyGroup"]:not([class*="dxeDisabled"]) td[class*="dxeButtonEditButton"] {
            background: #24598c !important; background-image: none !important; border-color: #1d4e7e !important;
        }
        .qtn-app .qfu-grid table[id*="cmbFormPropertyGroup"]:not([class*="dxeDisabled"]) td[class*="dxeButtonEditButton"]:hover,
        .qtn-app .qfu-grid table[id*="cmbFormPropertyGroup"]:not([class*="dxeDisabled"]) td[class*="dxeButtonEditButton"][class*="Pressed"] {
            background: #1d4e7e !important;
        }
        .qtn-app .qfu-grid table[id*="cmbFormPropertyGroup"][class*="dxeButtonEdit"]:not([class*="dxeDisabled"]) { border-color: #24598c !important; }
    </style>

    <br />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:HiddenField ID="hid_ModID" runat="server"></asp:HiddenField>
            <div id="qsxFitRoot">
            <div class="qsx-page qtn-app">
                <div class="qsx-header">
                    <div class="qsx-header__left">
                        <div class="qsx-header__icon">&#127991;</div>
                        <div>
                            <div class="qs-title">Module Form Property</div>
                            <div class="qs-subtitle">Masters</div>
                        </div>
                    </div>
                    <div class="qsx-header__right">
                        <div class="qsx-header__actions">
                            <asp:Label ID="lblErrormsg" runat="server" CssClass="error_msg" Text=""></asp:Label>
                            <asp:Button ID="btn_Add" runat="server" CssClass="btn" Text="Save" BorderWidth="1px" TabIndex="3"></asp:Button>
                            <asp:Button ID="btn_clear" runat="server" CssClass="btn"
                                Text="Clear" BorderWidth="1px" TabIndex="5"></asp:Button>
                        </div>
                    </div>
                </div>

                <div class="qs-card qs-gap qsx-mfp-card">
                    <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Form Property Groups</div>
                    <div class="qs-card__body">
                            <dx:ASPxGridView ID="grd_MFProperty" runat="server" ClientInstanceName="grd_MFProperty" CssClass="qfu-grid" SettingsBehavior-AllowHeaderFilter="false" SettingsBehavior-AllowSort="false"
                                AutoGenerateColumns="false" EnableViewState="true" TabIndex="0" Styles-Header-BackColor="#3c7eae" Styles-Header-ForeColor="White" Styles-Header-Font-Bold="true" SettingsPager-Mode="ShowAllRecords">
                                <Columns>
                                    <dx:GridViewDataColumn Caption="S.No" VisibleIndex="1" Width="10px" Settings-AllowSort="False">
                                        <Settings AllowSort="False" AllowAutoFilter="False" AllowGroup="False" AllowFilterBySearchPanel="False" ShowInFilterControl="False" AllowHeaderFilter="False" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Center">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="FormPropertyID" FieldName="FormPropertyID" Visible="false"
                                        Width="100px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="Form Description" FieldName="FormDescription" VisibleIndex="2"
                                        Width="300px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="FormModuleID" FieldName="FormModuleID" Visible="false"
                                        Width="100px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="FormPropertyGroupText" FieldName="FormPropertyGroupText" Visible="false"
                                        Width="100px">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                    <dx:GridViewDataColumn Caption="Form Property Group" FieldName="FormPropertyGroup" VisibleIndex="3" Width="150px" Settings-AllowAutoFilter="False" Settings-AllowHeaderFilter="False">
                                        <DataItemTemplate>
                                            <dx:ASPxComboBox CssClass="txtbox" ID="cmbFormPropertyGroup" ClientInstanceName="cmbFormPropertyGroup" runat="server" OnInit="cmbFormPropertyGroup_Init" TextField="PropertyGroup" ValueField="PropertyGroup"
                                                Width="140px" ValueType="System.String" EnableCallbackMode="true">
                                            </dx:ASPxComboBox>
                                        </DataItemTemplate>
                                        <HeaderStyle HorizontalAlign="center" />
                                        <CellStyle HorizontalAlign="center">
                                        </CellStyle>
                                    </dx:GridViewDataColumn>
                                </Columns>
                                <Styles>
                                    <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                    </Header>
                                    <AlternatingRow BackColor="#B1D6FA">
                                    </AlternatingRow>
                                    <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="left">
                                    </Footer>
                                </Styles>
                            </dx:ASPxGridView>
                    </div>
                </div>
            </div></div><%-- /qsx-page /qsxFitRoot --%>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
