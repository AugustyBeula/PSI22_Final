<%@ Page Title="" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_FA_ComparitiveProfitnLossAccountMonthWise_DevExp.aspx.vb" Inherits="FA_Reports_RP_FA_ComparitiveProfitnLossAccountMonthWise_DevExp" %>


<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



      <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_FA_ComparitiveProfitLossMonthWise.js?v=1" type="text/javascript"></script>
    <%--  --%>
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="1000" align="center" class="bor_table">
        <tr>
            <td class="head">Monthwise Profit and Loss Account 
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="780" align="center">
                    <tr>
                        <td class="lbl">Branch
                        </td>
                        <td style="margin-left: 120px; width: 219px;">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="1">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <%-- <td height="15">
                        </td>
                        --%>
                        <td class="lbl" width="40">From
                        </td>
                        <td width="200">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                borderwidth="1px" type="text" readonly="readOnly" tabindex="2" />&nbsp;
                            <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="3">...</button>
                        </td>
                        <td class="lbl" width="40">To
                        </td>
                        <td width="200">
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false"
                                class="txtbox_date" type="text" readonly="readOnly" tabindex="4">&nbsp;
                            <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="5">...</button>
                        </td>
                        <td height="15"></td>
                        <td width="200">
                            <asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values" TabIndex="6"
                                CssClass="lbl_chk" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="130" align="center" class="bor_table">
                    <tr>
                        <td colspan="8" align="center">
                            <div id="divChkDetailed" runat="server">
                                <asp:CheckBox ID="ChkDetailed" runat="server" Text="Detailed" TabIndex="7" CssClass="lbl_chk" /></div>
                        </td>
                    </tr>
                </table>
            </td>

        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" Width="55"
                                TabIndex="7" OnClientClick="return fnValidate();" />
                        </td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="8" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15" colspan="4"></td>
        </tr>
        <tr>
            <td height="15"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="800">
                    <tr>
                        <td width="60"></td>
                 <td>
                       <td align="left">
                                        <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Panel ID="PnlMaster" runat="server" Wrap="False" Width="4000px">
                                                    <dx:ASPxTreeView ID="grdmonth" runat="server" AutoGenerateColumns="true" Width="100%">
                                                        

                                                    </dx:ASPxTreeView>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

    <%--<dx:ASPxTreeList ID="treeList3" runat="server" AutoGenerateColumns="true" DataSourceID="DepartmentsDataSource" Width="100%" KeyFieldName="ID" ParentFieldName="ParentID">
        <columns>
            <dx:TreeListDataColumn FieldName="DepartmentName" Caption="Department" />
            <dx:TreeListDataColumn FieldName="Budget" DisplayFormat="{0:C}" />
            <dx:TreeListDataColumn FieldName="Location" />
            <dx:TreeListDataColumn FieldName="Phone1" Caption="Phone" />
            <dx:TreeListDataColumn FieldName="ID" Visible="False">
                <CellStyle CssClass="highlightedCell" />
            </dx:TreeListDataColumn>
            <dx:TreeListDataColumn FieldName="ParentID" Visible="False">
                <CellStyle CssClass="highlightedCell" />
            </dx:TreeListDataColumn>
        </columns>
        <settingsbehavior expandcollapseaction="NodeDblClick" />
    </dx:ASPxTreeList>--%>
</td>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
    </table>
    <br />
</asp:Content>

