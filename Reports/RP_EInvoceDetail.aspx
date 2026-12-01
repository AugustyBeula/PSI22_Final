<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_EInvoceDetail.aspx.vb" Inherits="Reports_RP_EInvoceDetail" title="Untitled Page" %>

    
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="../webservice/FARepSearchList.asmx"></asp:ServiceReference>
        </Services>
    </asp:ScriptManager>
    <table border="0" cellpadding="0" cellspacing="0" width="780" align="center" class="bor_table">
        <tr>
            <td class="head">
                E Invoice
            </td>
        </tr>
       <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="780">
                    <tr>
                        <td width="40" style="height: 280px">
                        </td>
                        <td style="height: 280px" align="center">
                            <dx:ASPxGridView ID="gvEinvoice" KeyFieldName="" runat="server"
                                Width="" AutoGenerateColumns = "true">
                               
                            </dx:ASPxGridView>
                        </td>
                    </tr>                    
                </table>
            </td>
        </tr>
        <tr>
            <td height="20">
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
        <tr>
            <td>
                <dx:ASPxGridViewExporter ID="gvexport_EInvoice" GridViewID="gvEinvoice"
                    runat="server">
                </dx:ASPxGridViewExporter>
            </td>
        </tr>
        
    </table>
    <br />
</asp:Content>

