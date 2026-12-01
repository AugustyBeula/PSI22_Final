<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false" CodeFile="RP_Items.aspx.vb" Inherits="Reports_RP_Items" title="Item Report" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script language="javascript" type="text/javascript">
// <!CDATA[

function TABLE1_onclick() {

}

// ]]>
    </script>
<br />
    <table id="TABLE1" align="center" bgcolor="#ebf3fb" border="0" cellpadding="0" cellspacing="0"
        class="bor_table" onclick="return TABLE1_onclick()" width="85%">
        <tr>
            <td bgcolor="#3c7eae" class="head" colspan="4" style="height: 20px">
                Item Report</td>
        </tr>
        <tr>
            <td colspan="4" height="20">
            </td>
        </tr>
        <tr>
            <td class="lbl" > Item Code</td>
            <td><asp:TextBox ID="txtItemCode" runat="server" CssClass="txtbox"></asp:TextBox></td>
            <td class="lbl"> Item Name</td>
            <td><asp:TextBox ID="txtItemName" runat="server" CssClass="txtbox"></asp:TextBox> </td>
        </tr>
        <tr>
            <td colspan="4" height = "5">
            </td>
        </tr>
        <tr>
            <td class ="lbl" style="height: 19px"> Property Group</td>
            <td style="height: 19px"><asp:DropDownList runat="server"  ID="cboPropertyGroup" CssClass="txtbox" AutoPostBack="True" > </asp:DropDownList>  </td>
        </tr>
        <tr>
            <td colspan="4" style="height: 20px">
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4" style="height: 19px">
                <asp:Button ID="btnSearch" runat="server" CssClass="btn" Text="Search" />&nbsp;<asp:Button
                    ID="btnClear" runat="server" CssClass="btn" Text="Clear" /></td>
        </tr>
        <tr>
            <td colspan="4" style="height: 25px">
            </td>
        </tr>
        <!--Report-->
        <tr>
                <td colspan="4" align="center" > 
                   <table cellpadding="0" cellspacing="0">
                   <tr>
                      <td width="10px"></td>
                      <td align = "left">
                        <cr:crystalreportviewer id="CustomerReportViewer" runat="server"  autodatabind="true" HasGotoPageButton="False" ToolPanelView="None" HasSearchButton="False" HasToggleGroupTreeButton="False">
                    </cr:crystalreportviewer>
                  </td>
               </tr>
               </table>
            </td>
        </tr>
        <!--End Report-->
        <tr>
            <td colspan="4" height="25" align="center" >
                <asp:Label ID="lblerrmsg" runat="server" ></asp:Label>
            </td>
        </tr>
    </table>
	<br />
</asp:Content>

