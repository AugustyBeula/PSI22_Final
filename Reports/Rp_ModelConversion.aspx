<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="Rp_ModelConversion.aspx.vb" Inherits="Reports_Rp_ModelConversion" Title="Untitled Page" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxwgv" %>

<%@ Register Assembly="DevExpress.Web.v19.2, Version=19.2.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dxe" %>

<%@ Register TagPrefix="usrctrl" TagName="SearchList" Src="~/Usr_Ctrl/UsrCtrl_SearchListVer2.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_DateCompare.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>
    
    <script language='javascript' src="../js/ModelConversion.js" type="text/javascript"></script>

    
    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <services>
 <asp:ServiceReference Path="../WebService/SearchList.asmx"></asp:ServiceReference>
  </services>
    </asp:ScriptManager>

 
        <table border="0" cellpadding="0" cellspacing="0" width="85%" align="center" bgcolor="#ebf3fb"
        class="bor_table">
        <tr>
            <td class="head" bgcolor="#3c7eae" style="height: 20px">
                Item Conversion Report</td>
        </tr>
        <tr>
            <td height="20">
            <asp:HiddenField ID="hidCurrDt" runat="server" EnableViewState="false"></asp:HiddenField>
    <asp:HiddenField Id="hidSrcName" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidSrcId" runat="server" EnableViewState="false"></asp:HiddenField>
    <asp:HiddenField id="hidInchargeId" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidInchargeName" runat="server"></asp:HiddenField>
        <asp:HiddenField id="HidDesName" runat="server"></asp:HiddenField>
    <asp:HiddenField id="HidDesId" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidFromDate" runat="server"></asp:HiddenField>
    <asp:HiddenField id="hidToDate" runat="server"></asp:HiddenField>
            </td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblErrMsg" runat="server" CssClass="error_msg"></asp:Label></td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="70%" align="center">
                    <%--<tr>
<td class="lbl">Customer</td>
<td style="width: 220px"><asp:TextBox ID="txtCustomer" runat="server" CssClass="txtbox"></asp:TextBox></td>
<td class="lbl">Item</td>
<td><asp:TextBox ID="txtItem" CssClass="txtbox" runat="server"></asp:TextBox></td>

</tr>--%>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Date From</td>
                        <td style="width: 220px">
                            <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" width="81px"
                                maxlength="50" borderwidth="1px" type="text" readonly="readOnly" />&nbsp
                            <button style="width: 21px; height: 17px" id="btndtfrm" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                        <td class="lbl">
                            To Date</td>
                        <td>
                            <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" width="81px"
                                enabled="false" class="txtbox_date" type="text" readonly="readOnly">&nbsp
                            <button style="width: 21px; height: 17px" id="btnreqdt" type="reset" causesvalidation="false">
                                ...</button>
                        </td>
                    </tr>
                    <tr>
                        <td height="5" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Incharge</td>
                        <td colspan="4">
                            <usrctrl:SearchList ID="usrctrlIncharge" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" WebFunctionName="fnExecutives" WebServiceName="SearchList"
                                UsrCtrlListWidth="275" TabIndex="7" ItemSelectedJsFn="fnIncharge();" ValidateJsFn="fnInchargeValid();"></usrctrl:SearchList>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            Branch</td>
                        <td colspan="4">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" Width="200" TabIndex="1">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            S.PartNumber</td>
                        <td colspan="4">
                            <usrctrl:SearchList ID="usrctrlSItemName" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" WebServiceName="SearchList" WebFunctionName="GetItemData" ItemSelectedJsFn="fnItemSelectedsrc();"
                                UsrCtrlListWidth="275" TabIndex="7" ValidateJsFn="fnPartNumberValidate();"></usrctrl:SearchList>
                        </td>
                    </tr>
                    <tr>
                        <td class="lbl">
                            D.PartNumber</td>
                        <td colspan="4">
                            <usrctrl:SearchList ID="usrctrlDItemName" runat="server" MaxLength="50" UsrCtrlWidth="280"
                                ListHeight="170" DelayTime="250" WebServiceName="SearchList" WebFunctionName="GetItemData"
                                UsrCtrlListWidth="275" TabIndex="7" ItemSelectedJsFn="fnItemSelectedDes();" ValidateJsFn="fnPartNumberDS();"></usrctrl:SearchList>
                        </td>
                    </tr>
                    <tr>
                        <td height="15" colspan="4">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center" style="height: 22px">
                            <asp:Button ID="btnSearch" CssClass="btn" runat="server" Text="Search" OnClientClick="return fnDtValidate();"></asp:Button>&nbsp;<asp:Button
                                runat="server" CssClass="btn" ID="btnClear" Text="Clear" UseSubmitBehavior="False">
                            </asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <dxwgv:ASPxGridView ID="Grd_ModelConversionMas" KeyFieldName="ItemConversionID" runat="server"
                    Width="1200" Visible="true" DataSourceID="SqlDs_ModelConvMas" AutoGenerateColumns="false" >
             <Columns>
               
                        <dxwgv:GridViewDataColumn Caption="S.No" FieldName="SNo" Width="50">
                        </dxwgv:GridViewDataColumn>
                        <%--   <dxwgv:GridViewDataColumn FieldName="VNO" Caption="V.No" Width="25px">
                            <DataItemTemplate>
                                <asp:HyperLink ID="HL_Vno" runat="Server" Text='<%#Eval("VNO")%>' Target="_blank">
                                </asp:HyperLink>
                            </DataItemTemplate>
                        </dxwgv:GridViewDataColumn>--%>
                        <dxwgv:GridViewDataTextColumn  FieldName="VNO" Caption="V.No" Width="60">
                            <CellStyle HorizontalAlign="Center" >                       
                     </CellStyle>
                        <DataItemTemplate>
                                <asp:HyperLink ID="HL_Vno" runat="Server" Text='<%#Eval("VNO")%>' Target="_blank">
                                </asp:HyperLink>
                            </DataItemTemplate>
                         </dxwgv:GridViewDataTextColumn>      
                          <dxwgv:GridViewDataDateColumn Caption="Date" FieldName="Date" Width="90" PropertiesDateEdit-DisplayFormatString="dd-MMM-yyyy" Settings-AllowAutoFilter="false">
                        </dxwgv:GridViewDataDateColumn >
                        <dxwgv:GridViewDataColumn Caption="Stock Point" FieldName="StockPoint" Width="150">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Incharge" FieldName="Incharge" Width="100">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="S.PartNumber" FieldName="SrcName" Width="100">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="S.Qty" FieldName="SrcQty" Width="80">
                       <CellStyle HorizontalAlign="Right" >                       
                     </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="S.Value" FieldName="SrcValue" Width="100">
                           <CellStyle HorizontalAlign="Right" >                       
                     </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="D.PartNumber" FieldName="DesName" Width="100">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="D.Qty" FieldName="DesQty" Width="60">
                           <CellStyle HorizontalAlign="Right" >                       
                     </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="D.Value" FieldName="DesValue" Width="80">
                           <CellStyle HorizontalAlign="Right" >                       
                     </CellStyle>
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Purpose" FieldName="Purpose" Width="80">
                        </dxwgv:GridViewDataColumn>
                        <dxwgv:GridViewDataColumn Caption="Remarks" FieldName="Remarks" Width="100">
                        </dxwgv:GridViewDataColumn>
                    </Columns>
                    <Templates>
                        <DetailRow>
                            <dxwgv:ASPxGridView ID="Grd_ModelConvDetail" runat="server" Visible="true" Width="900" OnBeforePerformDataSelect="OnBfDSConvDetail"
                                  OnCustomColumnDisplayText="sb_DetailRecorNo"  AutoGenerateColumns ="false" >
                                <Columns>
                                    <dxwgv:GridViewDataColumn Caption="S.No" Width="60">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Action Type" FieldName="ActionType" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Part Number" FieldName="PartNumber" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Item Name" FieldName="ItemName" Width="120">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="UOM" FieldName="UOM" Width="50">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Cost" FieldName="CostPrice" Width="100">
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Qty" FieldName="Quantity" Width="100">
                                       <CellStyle HorizontalAlign="Right" >                       
                     </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                    <dxwgv:GridViewDataColumn Caption="Value" FieldName="Value" Width="100">
                                       <CellStyle HorizontalAlign="Right" >                       
                     </CellStyle>
                                    </dxwgv:GridViewDataColumn>
                                </Columns>
                               <SettingsBehavior ColumnResizeMode="Control"  />
                            </dxwgv:ASPxGridView>
                        </DetailRow>
                    </Templates>
                    <Settings ShowFilterBar="Visible" ShowFilterRow="true" ShowFilterRowMenu="true" ShowHeaderFilterButton="true" />
                    <SettingsDetail ShowDetailRow="true"  />
                    <SettingsBehavior ColumnResizeMode="Control"  />
                </dxwgv:ASPxGridView>
            </td>
            <tr>
            <td>
                <asp:SqlDataSource ID="SqlDs_ModelConvMas" runat="server" SelectCommand="Rp_S_ModelConversion_Master"
                    SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
                    ProviderName="System.Data.OleDb" CancelSelectOnNullParameter="false">
                    <SelectParameters>
                        <asp:Parameter Name="FromDate" DbType="datetime" />
                        <asp:Parameter Name="ToDate" DbType="datetime" />
                        <asp:Parameter Name="Incharge" DbType="int64" />
                        <asp:Parameter Name="Branch" DbType="int64" />
                        <asp:Parameter Name="SrcId" DbType="int64" />
                        <asp:Parameter Name="DesID" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
        <tr>
            <td>
                <asp:SqlDataSource ID="SqlDS_ModelConvDet" runat="server" SelectCommand="RP_S_ModelConversion_Detail"
                    SelectCommandType="StoredProcedure" ConnectionString="<%$appSettings:ConnectionInfo %>"
                    ProviderName="System.Data.OleDb" >
                    <SelectParameters>
                        <asp:Parameter Name="ItemConversionId" DbType="int64" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </td>
        </tr>
   </table>

    <table cellspacing="0" cellpadding="0" border="0" align="center" width="100%">
        <tr>
            <td>
                <dxwgv:ASPxGridViewExporter ID="gvexport_ModelConv" GridViewID="Grd_ModelConversionMas" runat="server">
                </dxwgv:ASPxGridViewExporter>
             </td>
        </tr>
        <tr>
            <td height="10">
            </td>
        </tr>
        <tr>
           <td class="lbl">
                <asp:Label ID="lblEMode" runat="server" Width="80" Text="Export Mode"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="cboEMode" runat="server" Width="116px">
                    <asp:ListItem Value="0">Master</asp:ListItem>
                    <asp:ListItem Value="1">Master &amp; Detail</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td class="lbl">
                <asp:Label ID="lblEType" runat="server" Width="80" Text="Export Type"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox">
                    <asp:ListItem Text="Select" Value="-1"></asp:ListItem>
                    <asp:ListItem Text="Csv" Value="1"></asp:ListItem>
                    <asp:ListItem Text="Pdf" Value="2"></asp:ListItem>
                    <asp:ListItem Text="Xls" Value="3"></asp:ListItem>
                    <asp:ListItem Text="Rtf" Value="4"></asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btn_Export" TabIndex="8" runat="server" CssClass="btn" Text="Export"
                    OnClick="btn_Export_Click"></asp:Button>
            </td>
        </tr>
        <tr>
            <td height="15">
            </td>
        </tr>
    </table>
    
    
    <br />
</asp:Content>
