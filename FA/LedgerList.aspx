<%@ Page Language="VB" AutoEventWireup="false" CodeFile="LedgerList.aspx.vb" Inherits="FA_LedgerList" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxtc" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<link href="../css/stylz.css" rel="stylesheet" type="text/css" />
<link href="../css/GridStyle.css" rel="stylesheet" type="text/css" />

<script src="../js/DarkTheme.js?v=1.1" type="text/javascript"></script>
<script src="../js/LedgerList.js" type="text/javascript"></script>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script>
        function OnBtnClientClick(s, e) {
            window.parent.fnHidepopupEscalate();
        }
    </script>

    <style type="text/css">
        .pos {
            width: 596px;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
        <br />
         <div>
            <table align="center" class="bor_table" width="700px" border="0" cellpadding="0" cellspacing="0" >
                <asp:HiddenField ID="hidListDark" runat="server" />
                <tr>
                        <td class="head">Ledger List</td>
                    </tr>
                 <tr>
                    <td>
                       <asp:HiddenField ID="hidLedgerTypeID" runat="server" />
                    </td>
                </tr>
                
                <tr>
                    <td height="20"></td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="PnlLedgerList" runat="server" Width="700px">
                            <dxwgv:ASPxGridView ID="gvLedgerList" runat="server" AutoGenerateColumns="false" ClientInstanceName="gvLedgerList"
                                EnableCallBacks="true" KeyFieldName="SaleEscalateID" Settings-ShowStatusBar="Visible"
                                Width="700px">
                                <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                    Footer-CssClass="grd_head">
                                </Styles>
                                <SettingsPager PageSize="10" AllButton-Visible="true" AlwaysShowPager="true">
                                </SettingsPager>
                                <Columns>

                                    <dxwgv:GridViewDataColumn Caption="FA_LedgerID" FieldName="FA_LedgerID" Visible="false">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>

                                    <dxwgv:GridViewDataColumn Caption="Ledger Name" FieldName="LedgerName" VisibleIndex="1">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                         <DataItemTemplate>
                                                <a href='../FA/TN_Ledger_Master.aspx?id=<%# Eval("FA_LedgerID") & "&ctrlmode=1"%>'
                                                    target="bor_blank">
                                                    <%#Eval("LedgerName")%>
                                                </a>
                                            </DataItemTemplate>
                                    </dxwgv:GridViewDataColumn>
                                     <dxwgv:GridViewDataColumn Caption="Group Name" FieldName="GroupName" VisibleIndex="2">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                     <dxwgv:GridViewDataColumn Caption="LAIE" FieldName="LAIE" VisibleIndex="3">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <CellStyle HorizontalAlign="Left">
                                        </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                                <Styles>
                                    <Header BackColor="#3C7FAF" Font-Bold="True" ForeColor="White">
                                    </Header>
                                    <AlternatingRow BackColor="#B1D6FA">
                                    </AlternatingRow>
                                    <Footer BackColor="#3C7FAF" ForeColor="White" HorizontalAlign="Right">
                                    </Footer>
                                </Styles>   
                                <Settings ShowFooter="True" ShowFilterRow="True" ShowFilterRowMenu="True"
                                 ShowHeaderFilterButton="True" />                             
                            </dxwgv:ASPxGridView>
                        </asp:Panel>
                    </td>
                </tr>
                 <tr>
                    <td height="20"></td>
                </tr>
                <tr>

                    <td height="15" align="center">
                        <table align="center">
                            <tr>
                                <td align="center">
                                    <input id="btnLedgerModify" class="btn" tabindex="79" type="button" onclick="fnLedgerList();"
                                                                value="Assign/Release" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>
                 <tr>
                    <td height="20"></td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>

