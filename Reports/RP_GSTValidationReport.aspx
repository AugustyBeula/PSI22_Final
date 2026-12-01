
<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="RP_GSTValidationReport.aspx.vb" Inherits="Reports_RP_GSTValidationReport"
    Title="GST Validation Report" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>
    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>
    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    <script language='javascript' src="../js/RP_ReportSearch.js" type="text/javascript" ></script>
    <script language='javascript' src="../js/RP_GSTValidationReport.js" type="text/javascript"></script>
    <link href="../css/stylz.css" rel="stylesheet" type="text/css" />


<br />

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/WebService/SearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>

<table class="bor_table" cellspacing="0" cellpadding="0" border="0" width="850px" align="center">
        <tbody>
            <tr>
                <td class="head">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tbody>
                            <tr>
                                <td align="center">
                                    GST Validation Report
                                </td>
                                <td align="left">
                                    &nbsp;
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="20">
                    <asp:HiddenField ID="hidCurrDt" runat="server" />
                    <asp:HiddenField ID="hidDate" runat="server"></asp:HiddenField>
                </td>
            </tr>
            <tr>
                <td align="center">
                        <table align="center" width="900">
                            <tr>
                                <td width="450" valign="top" align="center">
                                    <table border="0" cellpadding="0" cellspacing="0" width="900" align="center">
                                    <tr>
                                    
                                    <td class="lbl" style="width: 175px" >
                                        &nbsp;</td>
                                    
                                    <td class="lbl" style="width: 71px" >
                                        <asp:Label id="lblDateFrom" BorderStyle="none" runat="server">Date From</asp:Label>

                                    </td>
                                    <td width="150">
                                        <input id="txtDateFrom" runat="server"  Width="80px" enabled="false" Class="txtbox_date" type ="text" readonly="readOnly" />&nbsp;
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" >...</button>
                                    </td>

                                    <td class="lbl" width="50"><asp:Label id="lblDateTo" BorderStyle="none" runat="server">Date To</asp:Label></td>
                                    <td style="width: 146px">
                                        <input id="txtDateTo" class="txtbox_date" type="text" runat="server" enabled="false" readonly="readOnly" width="80px"/>&nbsp;
                                        <button id="btndtto" class="btn"  type="reset" causesvalidation="false">...</button>

                                    </td>
                                    <td width="150">
                                        &nbsp;</td>
                                    </tr>
                                    </table>

                            </tr>
                            <tr>
                                <td height="20">

                                </td>

                            </tr>
                            <tr>
                                <td align="center" style="height: 27px" width="850px">
                                    <table align="center"  border="0" cellpadding="0" cellspacing="0" style="width: 884px">
                                        <tr>
                                            <td align="center" width="900px">
                                                <asp:Button ID="btnSearch" runat="server" CssClass="btn" OnClientClick=" return fnFromToDateCompare();" TabIndex="14" Text="Search" Width="55" />
                                                &nbsp;
                                                <asp:Button ID="btnClear" runat="server" CssClass="btn" OnClientClick="return  fnCustomizationWindowClear();" TabIndex="15" Text="Clear" Width="55" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                </td>
            </tr>
            <tr>
                <td style="height: 10px">
                </td>
            </tr>
            
            <tr>
                <td align="center">
                    <asp:Label runat="server" ID="lblErrMsg" CssClass="error_msg"></asp:Label>
                </td>
            </tr>

            <tr>
                <td>
                    <asp:UpdatePanel ID="uplGrid" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Panel ID="pnlGridsales" runat="server" Style="padding: 0 0 0 5px" ScrollBars="Horizontal">
                                <dxwgv:ASPxGridView ID="gvwGSTValidationViewer" runat="server" AutoGenerateColumns="False"
                                    Width="1300px" KeyFieldName="GSTVerID" ClientInstanceName="sbGSTVerID">
                                    <Columns>

                                        <dxwgv:GridViewDataColumn FieldName="GSTVerID" Caption="GSTVerID" Visible="false" Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                       
                                        <dxwgv:GridViewDataColumn FieldName="ValidationDoneFrom" Caption="Validated From" VisibleIndex="0"
                                            Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="GSTNoTYpe" Caption="GST Type" VisibleIndex="1"
                                            Width="80">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="GSTNo" Caption="GST Number" VisibleIndex="2"
                                            Width="120">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        
                                        <dxwgv:GridViewDataColumn FieldName="IsValidGSTNo" Caption="IsValid" VisibleIndex="4"
                                            Width="80">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="NameInMaster" Caption="NameInMaster" VisibleIndex="5"
                                            Width="200">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="CompanyName" Caption="Company Name" VisibleIndex="6"
                                            Width="200">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataColumn FieldName="Address" Caption="Address" VisibleIndex="7"
                                            Width="200">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataTextColumn FieldName="Registereddate" Caption="Registered Date" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="8" Settings-AllowHeaderFilter="False"
                                            Width="120">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dxwgv:GridViewDataTextColumn>

                                        
                                        <dxwgv:GridViewDataTextColumn FieldName="LastUpdatedDate" Caption="Last Updated Date" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="9" Settings-AllowHeaderFilter="False"
                                            Width="120">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dxwgv:GridViewDataTextColumn>

                                        <dxwgv:GridViewDataColumn FieldName="Status" Caption="Status" VisibleIndex="10"
                                            Width="70">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                        <dxwgv:GridViewDataTextColumn FieldName="Verificationdate" Caption="Date of validation" PropertiesTextEdit-DisplayFormatString="dd-MMM-yyyy"
                                            Settings-AllowAutoFilter="False" VisibleIndex="11" Settings-AllowHeaderFilter="False"
                                            Width="115">
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </dxwgv:GridViewDataTextColumn>

                                        <dxwgv:GridViewDataColumn FieldName="VerifiedBY" Caption="Verified BY" VisibleIndex="12"
                                            Width="80">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>

                                     
                                    </Columns>
                                    
                                    <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterBar="Visible" ShowFilterRowMenu="True"
                                        ShowGroupPanel="True" ShowHeaderFilterButton="True" />

                                    <Styles>
                                        <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                        </Header>
                                        <AlternatingRow BackColor="#B1D6FA">
                                        </AlternatingRow>
                                        <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                                        </Footer>
                                    </Styles>

                                    <SettingsPager AlwaysShowPager="true" Position="Bottom" AllButton-Visible="True">
                                    </SettingsPager>

                                    <SettingsBehavior ColumnResizeMode="Control" />
                                </dxwgv:ASPxGridView>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    <table cellspacing="0" cellpadding="0" width="500" align="center">
                        <tr>
                            <td colspan="6">
                                <dxwgv:ASPxGridViewExporter ID="gweGSTValidation" GridViewID="gvwGSTValidationViewer" TopMargin="19"
                                    runat="server" Landscape="True">
                                    <PageHeader>
                                        <Font Size="Smaller"></Font>
                                    </PageHeader>
                                    <PageFooter>
                                        <Font Size="Smaller"></Font>
                                    </PageFooter>
                                </dxwgv:ASPxGridViewExporter>
                            </td>
                        </tr>
                        <tr style="padding-left: 10px">
                            <td width="100" class="lbl">
                                &nbsp;</td>
                           
                            <td width="100" class="lbl">
                                <asp:Label ID="lblEType" runat="server" Text="Export Type" Width="80"></asp:Label>
                            </td>
                            <td width="90">
                                <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" Width="125" TabIndex="17">
                                    <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:Button ID="btn_Export" runat="server" Text="Export" TabIndex="18" OnClientClick="return fnExport();"
                                    CssClass="btn" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td height="10">
                </td>
            </tr>
    </table>
    <br />
  
</asp:Content>
