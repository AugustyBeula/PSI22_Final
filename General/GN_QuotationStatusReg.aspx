<%@ Page Language="VB" AutoEventWireup="false" CodeFile="GN_QuotationStatusReg.aspx.vb" Inherits="General_GN_QuotationStatusReg" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>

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

<!DOCTYPE html  PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <center>
        <title id="PopupTitle" runat="server"></title>
    </center>
    <link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />
    <link href="../css/stylz.css" rel="Stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
      <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="upnlstatus" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="divPostatus">
                <center>
                    <table border="0" cellpadding="0" cellspacing="0" width="500" align="center">
                        <tr>
                            <td>
                                <asp:HiddenField ID="hidTitle" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td height="20">
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dxwgv:ASPxGridView ID="grdQoStatus" runat="server" AutoGenerateColumns="false" DataSourceID="SqlDS_PendingPo"
                                    KeyFieldName="DCSaleID">
                                    <Columns>
                                       <%-- <dxwgv:GridViewDataColumn Caption="S.No" Width="30Px" VisibleIndex="1">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>--%>
                                        <dxwgv:GridViewDataColumn Caption="Type" FieldName="Type" Width="100Px" VisibleIndex="2">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Left">
                                            </CellStyle>
                                        </dxwgv:GridViewDataColumn>
                                        <dxwgv:GridViewDataTextColumn FieldName="Vno" Caption="V.No" VisibleIndex="3" Width="70px">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                            <DataItemTemplate>
                                                <a href='<%#Eval("URL")%>=<%# Eval("ID")%>&FA_VFlag=1' target="bor_blank">
                                                    <%#Eval("Vno")%>
                                                </a>
                                            </DataItemTemplate>
                                        </dxwgv:GridViewDataTextColumn>
                                        <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="BillDate" Width="80Px" VisibleIndex="4">
                                            <Settings AllowAutoFilter="False" />
                                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy" EditFormatString="dd-MMM-yyyy"
                                                EditFormat="Custom" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <CellStyle HorizontalAlign="Center">
                                            </CellStyle>
                                        </dxwgv:GridViewDataDateColumn>
                                    </Columns>
                                    <Styles>
                                        <Header BackColor="#3c7eae" Font-Bold="True" ForeColor="White">
                                        </Header>
                                        <AlternatingRow BackColor="#B1D6FA">
                                        </AlternatingRow>
                                        <Footer BackColor="#3c7eae">
                                        </Footer>
                                    </Styles>
                                </dxwgv:ASPxGridView>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:SqlDataSource ID="SqlDS_PendingPo" runat="server" SelectCommand="USP_S_50081_QuotationDetails"
                                    SelectCommandType="StoredProcedure" ProviderName="System.Data.OleDb" ConnectionString="<%$ appSettings:ConnectionInfo %>"
                                    CancelSelectOnNullParameter="false">
                                    <SelectParameters>
                                        <asp:Parameter Name="QuotationID" DbType="Int64" />
                                        <asp:Parameter Name="Flag" DbType="Int32" />
                                    </SelectParameters>
                                </asp:SqlDataSource>
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <br />
    <br />
    </div>
    </form>
</body>
</html>
