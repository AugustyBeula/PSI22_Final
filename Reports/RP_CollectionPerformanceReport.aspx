<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_CollectionPerformanceReport.aspx.vb" Inherits="Reports_RP_CollectionPerformanceReport" title="Collection Performance Report" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>
<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<%@ Register TagPrefix="UsrCtrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<br />
<script language="javascript" type="text/javascript" src="../js/ideavalidation.js"></script>
<script language="javascript" type="text/javascript" src="../js/calendar.js"></script>
<script language="javascript" type="text/javascript" src="../js/calendar-en.js"></script>
<script language="javascript" type="text/javascript" src="../js/calendar-setup.js"></script>
<script language="javascript" type="text/javascript" src="../js/calendar1.js"></script>
<script language="javascript" type="text/javascript" src="../js/CollectionPerformance.js"></script>
<asp:ScriptManager ID="ScriptManager1" runat="server">
<Services>
<asp:ServiceReference Path="../WebService/SearchList.asmx" />
</Services>
</asp:ScriptManager>
<asp:UpdatePanel ID="UpnlCollectionPerformance" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="1500" align="center" class="bor_table">
<tr>
<td class="head">Collection Performance Report</td>
</tr>
<tr>
<td height="15"></td>
</tr>
<tr>
<td>
<asp:HiddenField ID="hidExecutive" runat="server"/>
<asp:HiddenField ID="hidExecutiveID" runat="server" />
<asp:HiddenField ID="hidClear" runat="server" />
</td>
</tr>
<!--Top-->
<tr>
<td>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<!--Left-->
<td width="427" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="427">
<tr>
<td class="lbl" width="100">Invoice From</td>
<td width="157">
<asp:textbox id="txtInvDtFrom" tabIndex="1" runat="server" CssClass="txtbox_disable" MaxLength="50" enabled="false"></asp:textbox>&nbsp;<button id="btnInvDtFrom" class="btn" tabIndex="2" type="reset" causesvalidation="false">...</button>
<%--<input id="txtInvDtFrom" class="txtbox_disable" type="text" runat="server" readonly="readonly" maxlength="50" tabindex="1" />&nbsp;<button id="btnInvDtFrom" class="btn" type="reset" causesvalidation="false" tabindex="2">...</button>--%>
</td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl" width="100">Collection From</td>
<td width="157">
<asp:textbox id="txtCollDtFrom" tabIndex="5" runat="server" CssClass="txtbox_disable" MaxLength="50" enabled="false"></asp:textbox>&nbsp;<button id="btnCollDtFrom" class="btn" tabIndex="6" type="reset" causesvalidation="false">...</button>
<%--<input id="txtCollDtFrom" class="txtbox_disable" type="text" runat="server" readonly="readonly" maxlength="50" tabindex="5" />&nbsp;<button id="btnCollDtFrom" class="btn" type="reset" causesvalidation="false" tabindex="6">...</button>--%>
</td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl" width="100">Collection Days</td>
<td width="157"><asp:DropDownList ID="cboCollDays" TabIndex="9" runat="server" Width="50" CssClass="txtbox">
<asp:ListItem Selected="True" Value="-1">All</asp:ListItem>
<asp:ListItem Value="1">=</asp:ListItem>
<asp:ListItem Value="2"><=</asp:ListItem>
<asp:ListItem Value="3">>=</asp:ListItem>
</asp:DropDownList>&nbsp;<asp:TextBox ID="txtCollDays" TabIndex="10" runat="server" Width="80" CssClass="txtbox"></asp:TextBox>
</td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl" width="100">Branch</td>
<td width="157">
<asp:DropDownList ID="cboBranch" TabIndex="12" runat="server" Width="200" CssClass="txtbox"></asp:DropDownList>
</td>
</tr>
</table>
</td>
<!--End Left-->
<!--Right-->
<td width="426" valign="top">
<table border="0" cellpadding="0" cellspacing="0" width="426">
<tr>
<td class="lbl" width="90">Invoice To</td>
<td width="157">
<asp:textbox id="txtInvDtTo" tabIndex="3" runat="server" CssClass="txtbox_disable" MaxLength="50" enabled="false"></asp:textbox>&nbsp;<button id="btnInvDtTo" class="btn" tabIndex="4" type="reset" causesvalidation="false">...</button>
<%--<input id="txtInvDtTo" class="txtbox_disable" type="text" runat="server" readonly="readonly" maxlength="50" tabindex="3" />&nbsp;<button id="btnInvDtTo" class="btn" type="reset" causesvalidation="false" tabindex="4">...</button>--%>
</td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl" width="90">Collection To</td>
<td width="157">
<asp:textbox id="txtCollDtTo" tabIndex="7" runat="server" CssClass="txtbox_disable" MaxLength="50" enabled="false"></asp:textbox>&nbsp;<button id="btnCollDtTo" class="btn" tabIndex="8" type="reset" causesvalidation="false">...</button>
<%--<input id="txtCollDtTo" class="txtbox_disable" type="text" runat="server" readonly="readonly" maxlength="50" tabindex="7" />&nbsp;<button id="btnCollDtTo" class="btn" type="reset" causesvalidation="false" tabindex="8">...</button>--%>
</td>
</tr>
<tr>
<td height="5" colspan="2"></td>
</tr>
<tr>
<td class="lbl" width="90">Executive</td>
<td width="157">
<usrctrl:SearchList ID="uclExecutive" TabIndex="11" runat="server" UsrCtrlMaxLength="50" UsrCtrlWidth="250" ListHeight="170" DelayTime="250" ItemSelectedJsFn="fnSelectExeDet();" WebServiceName="SearchList" WebFunctionName="fnAllBranchExecutives" ValidateJsFn="fnClearExecutive();" />
</td>
</tr>
</table>
</td>
<!--End Right-->
</tr>
</table>
</td>
</tr>
<!--End Top-->
<tr>
<td height="20"></td>
</tr>

<!--middle-->
<tr>
<td>
<asp:UpdatePanel id="UplCtrl" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="853">
<tr>
<td align="right"><asp:Button id="btnSearch"  runat="server" CssClass="btn" Text="Search" Width="55" TabIndex="8" OnClientClick="return fnvalidate();"></asp:Button></td>
<td><asp:Button id="btnClear"  runat="server" CssClass="btn" Text="Clear" Width="55" TabIndex="9" OnClientClick="fnClear();"></asp:Button></td>
</tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
</td>
</tr>
<!--End Middle-->

<tr>
<td height="20"></td>
</tr>

<!--middle-->
<tr>
<td>
<asp:UpdatePanel ID="UpnlCPReport" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<table border="0" cellpadding="0" cellspacing="0" width="1000">
<tr>
<td>
    <dxwgv:ASPxGridView ID="gvwCollPerformance" ClientInstanceName="gvwCollPerformance" AutoGenerateColumns="false" KeyFieldName="(None)" runat="server" Width="1000">
    <Columns>
    <dxwgv:GridViewDataTextColumn Caption="S.NO" Visible="true" VisibleIndex="0" Width="30px">
    </dxwgv:GridViewDataTextColumn>
    
    <dxwgv:GridViewDataColumn FieldName="SaleID" Caption="SaleID" Visible="False" VisibleIndex="1" Width="30px">
    </dxwgv:GridViewDataColumn>
    
    <dxwgv:GridViewDataColumn FieldName="Executive" Caption="Executive" Visible="true" VisibleIndex="2" Width="120px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Left"></CellStyle>
    </dxwgv:GridViewDataColumn>
    
    <dxwgv:GridViewDataColumn FieldName="Customer" Caption="Customer" Visible="true" VisibleIndex="3" Width="200px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Left"></CellStyle>
    </dxwgv:GridViewDataColumn>
    
    <dxwgv:GridViewDataColumn FieldName="InvNo" Caption="Invoice No" Visible="true" VisibleIndex="4" Width="100px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Left"></CellStyle>
    </dxwgv:GridViewDataColumn>
    
    <dxwgv:GridViewDataDateColumn FieldName="InvDate" Caption="Invoice Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Visible="true" VisibleIndex="5" Width="100px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Left"></CellStyle>
    </dxwgv:GridViewDataDateColumn>
    
    <dxwgv:GridViewDataColumn FieldName="InvType" Caption="Invoice Type" Visible="true" VisibleIndex="6" Width="100px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Left"></CellStyle>
    </dxwgv:GridViewDataColumn>
    
    <dxwgv:GridViewDataColumn FieldName="InvAmt" Caption="Invoice Amount" Visible="true" VisibleIndex="7" Width="90px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Right"></CellStyle>
    </dxwgv:GridViewDataColumn>
    
    <dxwgv:GridViewDataColumn FieldName="Collection_Days" Caption="CollectionDays" Visible="true" VisibleIndex="7" Width="60px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Right"></CellStyle>
    </dxwgv:GridViewDataColumn>
    
    <dxwgv:GridViewDataDateColumn FieldName="LastCollectedDate" Caption="Last Collected Date" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Visible="true" VisibleIndex="8" Width="100px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Left"></CellStyle>
    </dxwgv:GridViewDataDateColumn>
    
    <dxwgv:GridViewDataColumn FieldName="WOUTAmount" Caption="Without Tax Amount" Visible="true" VisibleIndex="9" Width="100px">
    <HeaderStyle HorizontalAlign="Center" />
    <CellStyle HorizontalAlign="Right"></CellStyle>
    </dxwgv:GridViewDataColumn>
    </Columns>
    <Settings ShowFooter="True" ShowFilterBar="Visible" ShowFilterRowMenu="True" ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True"/>
    <SettingsBehavior ColumnResizeMode="Control" />
    <SettingsPager PageSize="10"></SettingsPager>
    </dxwgv:ASPxGridView>

</td>
</tr>
</table>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
<asp:AsyncPostBackTrigger ControlID="btnClear" EventName="Click" />
</Triggers>
</asp:UpdatePanel>
</td>
</tr>

<tr>
<td height="20"></td>
</tr>

<tr>
<td height="15"></td>
</tr>
<tr>
<td align="center"><asp:Label ID="lblerrmsg" CssClass="error_msg" runat="server" Text=""></asp:Label></td>
</tr>
<tr>
<td><UsrCtrl:Color ID="usrctrColor" runat="server" ></UsrCtrl:Color></td>
</tr>
</table>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>

