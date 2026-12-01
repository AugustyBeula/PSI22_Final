<%@ Page Language="VB" MasterPageFile="~/General/MasterPage.master" AutoEventWireup="false"
    CodeFile="VasoolUploadHistory.aspx.vb" Inherits="Admin_VasoolUploadHistory" Title="Untitled Page" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
function fnvalidate()
{

var strmsg=""
var cboExport = document.getElementById("IdeatecMaster_ContentPlaceHolder1_cboExport")
if (cboExport.value == "-1"){
strmsg="Export Type \n"
}

if (strmsg != "")
{
var strerrmsg="Enter Valid Data For .\n"
alert(strerrmsg+strmsg);
return false;
}
else
return true;
}
    </script>

    <br />
    <table cellpadding="0" cellspacing="0" class="bor_table" width="700" align="center">
        <tr>
            <td class="head" colspan="3" align="center">
                Vasool Upload History
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <dx:ASPxGridView ID="GV_VasoolHistory" ClientInstanceName="GV_VasoolHistory" runat="server"
                    DataSourceID="Sql_vasoolUploadhistory" AutoGenerateColumns="false" Width="630">
                    <Settings  ShowHeaderFilterButton="true"  />
                    <Columns>
                        <dx:GridViewDataColumn Caption="S.No" FieldName="SNo" VisibleIndex="0" Width="80">
                        </dx:GridViewDataColumn>
                        <dx:GridViewDataDateColumn FieldName="PrepareDate" Caption="Initiated On" Width="180"    
                            VisibleIndex="1">
                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy  hh:mm tt">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn FieldName="UploadDate" Caption="Completed On" Width="180" 
                            VisibleIndex="2">
                            <PropertiesDateEdit DisplayFormatString="dd-MMM-yyyy  hh:mm tt" EncodeHtml="false"  >
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataColumn Caption="Status" Width="100" FieldName="UploadStatus"
                            VisibleIndex="3" CellStyle-HorizontalAlign="Left">
                        </dx:GridViewDataColumn>
                        <dx:GridViewDataColumn Caption="Attempts" FieldName="Attempt" VisibleIndex="4" Width="80">
                        </dx:GridViewDataColumn>
                    </Columns>
                </dx:ASPxGridView>
            </td>
        </tr>
        <tr>
            <td colspan="3">
                &nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="3" align="center">
                <table align="center">
                    <tr>
                    <td>
                       <asp:Label ID="lblExpType" runat="server" Text="Export Type" CssClass="lbl" ></asp:Label>
                    </td>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvexport_uploadhistory" GridViewID="GV_VasoolHistory" FileName="VasoolUploadHistory"
                                runat="server">
                            </dx:ASPxGridViewExporter>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                                <asp:ListItem Text="Select" Value="-1" Selected="True" ></asp:ListItem>
                                <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                              
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export"
                                OnClientClick="return fnvalidate()"></asp:Button>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <br />
    <asp:SqlDataSource runat="server" ID="Sql_vasoolUploadhistory" SelectCommandType="StoredProcedure"
        SelectCommand="SP_20370_S_vUploadLog" ConnectionString="<%$appSettings:ConnectionInfo %>"
        ProviderName="System.Data.OleDb"></asp:SqlDataSource>
</asp:Content>
