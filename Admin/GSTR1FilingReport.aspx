<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="true"
    CodeFile="GSTR1FilingReport.aspx.vb" Inherits="Masters_GSTR1FilingReport" Title="GST Filing XLS" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>
<%--<%@ Register Assembly="DevExpress.Web.v8.3, Version=8.3.4.0, Culture=neutral, PublicKeyToken=5377c8e3b72b4073"
    Namespace="DevExpress.Web" TagPrefix="dxw" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <style type="text/css">
        .dropdown {
            width: auto;
        }
    </style>

    <link href="../css/GSTFiling.css" rel="stylesheet" type="text/css" />
    <asp:ScriptManager ID="SM_GSTReport" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <script type="text/javascript" language="javascript">
        function showHide() {
            var pnl = document.getElementById("IdeatecMaster_ContentPlaceHolder1_Pnl_hideShow");
            var pnlExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_pnl_export");
            pnl.style.display = "none";
            pnlExport.style.display = "none";
            lbl_NilReturn.SetText("");

        }
        function fnvalidate() {
            var strerrmsg = "";
            var cboState = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboStates");
            var cboMonth = document.getElementById("IdeatecMaster_ContentPlaceHolder1_ddlmonth");
            if (cboState.selectedIndex == "0")
                strerrmsg += "State \n";

            if (cboMonth.selectedIndex == "0")
                strerrmsg += "Month \n";

            if (strerrmsg != "") {
                alert("Enter Valid Data for.\n" + strerrmsg);
                return false;
            }
            else
                return true;
        }
        function fnvalidateExport() {

            var strmsg = ""
            var cboExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboExport")
            //if (cboExport.value == "-1") {
            //    strmsg = "Export Type \n"
            //}

            if (strmsg != "") {
                var strerrmsg = "Enter Valid Data For .\n"
                alert(strerrmsg + strmsg);
                return false;
            }
            else
                return true;
        }

    </script>
    <asp:HiddenField ID="hidCurrDt" runat="server" />
    <table border="0" cellpadding="0" cellspacing="0" width="90%" class="bor_table"
        align="center">
        <tr>
            <td class="head">GSTR1 Filing Report
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="700" align="center">
                    <tr align="center">
                        <td colspan="3">
                            <asp:UpdatePanel ID="updMonth" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                <ContentTemplate>
                                    <table>
                                        <tr>
                                            <td class="lbl">State
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="200" TabIndex="1" onchange="showHide();">
                                                </asp:DropDownList>
                                            </td>
                                            <td class="lbl">Month
                                            </td>
                                            <td class="lbl">
                                                <asp:DropDownList ID="ddlmonth" runat="server" ClientInstanceName="ddlmonth" CssClass="txtbox" onchange="showHide();" Width="200"
                                                    TabIndex="2">
                                                    <%--  <Items>
                                                        <dxe:ListEditItem Text="Select" Value="-1"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Jan" Value="1"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Feb" Value="2"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Mar" Value="3"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Apr" Value="4"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="May" Value="5"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Jun" Value="6"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Jul" Value="7"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Aug" Value="8"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Sep" Value="9"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Oct" Value="10"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Nov" Value="11"></dxe:ListEditItem>
                                                        <dxe:ListEditItem Text="Dec" Value="12"></dxe:ListEditItem>
                                                    </Items>--%>
                                                </asp:DropDownList>
                                            </td>
                                            <%--   <td>
                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                    <ContentTemplate>
                                                        <dxe:ASPxLabel ID="lbl_Filed" runat="server" Font-Bold="true" ForeColor="green">
                                                        </dxe:ASPxLabel>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="ddlmonth" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>--%>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
            <td height="15" >
            </td>
        </tr>
                    <tr>
                        <td colspan="3" align="center">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="3" OnClientClick="return fnvalidate();" />

                                    </td>
                                    <td>
                                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" TabIndex="4" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" align="center">
                            <dxe:ASPxLabel ID="lbl_NilReturn" runat="server" Font-Bold="true" ClientInstanceName="lbl_NilReturn"
                                ForeColor="Red"
                                CssClass="lbl">
                            </dxe:ASPxLabel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>&nbsp;
            </td>
        </tr>
        <tr align="center">
            <td align="center">
                <asp:Panel ID="Pnl_hideShow" CssClass="hiddencol" runat="server">
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                        <ContentTemplate>
                            <table>
                                <tr>
                                    <td height="1" bgcolor="#92bdde" align="left">
                                        <asp:Menu ID="Menu1" Orientation="Horizontal" StaticMenuItemStyle-CssClass="tab"
                                            StaticSelectedStyle-CssClass="selectedtab" CssClass="tabs" runat="server" OnMenuItemClick="Menu1_MenuItemClick">
                                            <Items>
                                                <asp:MenuItem Text="B2B" Value="0" Selected="true"></asp:MenuItem>
                                                <asp:MenuItem Text="B2CL" Value="1"></asp:MenuItem>
                                                <asp:MenuItem Text="B2CS" Value="2"></asp:MenuItem>
                                                <asp:MenuItem Text="EXP" Value="3"></asp:MenuItem>
                                                <asp:MenuItem Text="HSN" Value="4"></asp:MenuItem>
                                                <asp:MenuItem Text="HSN(B2B)" Value="5"></asp:MenuItem>
                                                <asp:MenuItem Text="HSN(B2CS)" Value="6"></asp:MenuItem>
                                                <asp:MenuItem Text="Cross Check" Value="7"></asp:MenuItem>
                                            </Items>
                                        </asp:Menu>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <div>
                                            <asp:MultiView ID="MultiView1" ActiveViewIndex="0" runat="server">
                                                <asp:View ID="View1" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView1" runat="server" AutoGenerateColumns="true" Width="100%">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true" ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>

                                                </asp:View>
                                                <asp:View ID="View2" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView2" runat="server" AutoGenerateColumns="true" Width="100%">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View3" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView3" runat="server" AutoGenerateColumns="true" Width="100%">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View4" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView4" runat="server" AutoGenerateColumns="true" Width="100%">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View5" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dxwgv:ASPxGridView ID="GridView5" runat="server" AutoGenerateColumns="true" Width="100%">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dxwgv:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>

                                                 <asp:View ID="View6" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dx:ASPxGridView ID="GridView6" runat="server" AutoGenerateColumns="true" Width="100%">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dx:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View7" runat="server">
                                                    <table align="center" width="100%">
                                                        <tr>
                                                            <td>
                                                                <dx:ASPxGridView ID="GridView7" runat="server" AutoGenerateColumns="true" Width="100%">
                                                                    <Settings ShowFilterRow="true" ShowFilterBar="Visible" ShowFilterRowMenu="true" ShowGroupedColumns="true" ShowHeaderFilterButton="true"
                                                                        ShowGroupPanel="true" />
                                                                    <SettingsBehavior AllowDragDrop="true" AllowGroup="true" ColumnResizeMode="Control"
                                                                        AllowSort="true" />
                                                                    <SettingsPager AllButton-Visible="true" Mode="ShowPager">
                                                                    </SettingsPager>
                                                                </dx:ASPxGridView>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </asp:View>
                                                <asp:View ID="View8" runat="server">
                                                    <div style="border: solid 1px black; width: 700px; text-align: center;">
                                                        <table align="center" width="500">
                                                            <tr>
                                                                <td align="right" width="350">
                                                                    <asp:Label ID="lbl_b2b" runat="server" Text="B2B Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_colon1" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right" width="150">
                                                                    <asp:Label ID="lbl_b2bValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CL" runat="server" Text="B2CL Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon3" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CLValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CS" runat="server" Text="B2CS Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon2" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_B2CSValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right" width="350">
                                                                    <asp:Label ID="lbl_EXP" runat="server" Text="EXP Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon6" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right" width="150">
                                                                    <asp:Label ID="lbl_EXPValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_HSN" runat="server" Text="HSN Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon4" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_HSNValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_Crosscheck" runat="server" Text="( B2B Value + B2CL Value + B2CS Value + EXP Value ) - HSN Value" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Colon5" runat="server" Text=":" CssClass="lbl"></asp:Label>
                                                                </td>
                                                                <td align="right">
                                                                    <asp:Label ID="lbl_CrosscheckValue" runat="server" CssClass="lbl" Font-Bold="true"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </asp:View>
                                            </asp:MultiView>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Panel ID="pnl_export" runat="server" CssClass="hiddencol">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type" CssClass="lbl"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                                    <asp:ListItem Text="All" Value="-1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="B2B" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="B2CL" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="B2CS" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="EXP" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="HSN" Value="5"></asp:ListItem>
                                     <asp:ListItem Text="HSN(B2B)" Value="6"></asp:ListItem>
                                    <asp:ListItem Text="HSN(B2CS)" Value="7"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export" OnClientClick="return fnvalidateExport()"></asp:Button>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>

        </tr>
        <tr>
            <td height="10"></td>
        </tr>
        <%--<tr>
            <td>
                <dx:ASPxGridViewExporter runat="server" ID="Exporter1" GridViewID="GridView1"></dx:ASPxGridViewExporter>
        <dx:ASPxGridViewExporter runat="server" ID="Exporter2" GridViewID="GridView2"></dx:ASPxGridViewExporter>
        <dx:ASPxGridViewExporter runat="server" ID="Exporter3" GridViewID="GridView3"></dx:ASPxGridViewExporter>
        <dx:ASPxGridViewExporter runat="server" ID="Exporter4" GridViewID="GridView4"></dx:ASPxGridViewExporter>
            </td>
            <td>&nbsp;
            </td>
        </tr>--%>
    </table>
    <%--<asp:UpdatePanel ID="pnlProgress" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Panel runat="server" ID="Panel1" CssClass="hiddencol">
                <table>
                    <tr>
                        <td>
                            <asp:GridView ID="GridView1" HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
                                RowStyle-BackColor="#A1DCF2" AlternatingRowStyle-BackColor="White" AlternatingRowStyle-ForeColor="#000"
                                runat="server" AutoGenerateColumns="true">
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                    </tr>
                </table>
                <asp:Panel runat="server" ID="Panel2">
                    <table width="800px">
                        <tr>
                            <td>
                                <asp:GridView ID="GridView2" HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
                                    RowStyle-BackColor="#A1DCF2" AlternatingRowStyle-BackColor="White" AlternatingRowStyle-ForeColor="#000"
                                    runat="server" AutoGenerateColumns="true">
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel runat="server" ID="Panel3">
                    <table width="800px">
                        <tr>
                            <td>
                                <asp:GridView ID="GridView3" HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
                                    RowStyle-BackColor="#A1DCF2" AlternatingRowStyle-BackColor="White" AlternatingRowStyle-ForeColor="#000"
                                    runat="server" AutoGenerateColumns="true">
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel runat="server" ID="Panel4">
                    <table width="800px">
                          <tr>
                            <td style="background-color: green; border: 1px solid black" align="center">
                                <asp:Label ID="Label3" runat="server" Style="font-weight: bold; color: White;"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="GridView4" HeaderStyle-BackColor="#3AC0F2" HeaderStyle-ForeColor="White"
                                    RowStyle-BackColor="#A1DCF2" AlternatingRowStyle-BackColor="White" AlternatingRowStyle-ForeColor="#000"
                                    runat="server" AutoGenerateColumns="true">
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <br />
                <br />
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>--%>
    <br />
    <asp:UpdateProgress ID="udpMsg" runat="server">
        <ProgressTemplate>
            <img src="../images/Progress.gif" />&nbsp;
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>
