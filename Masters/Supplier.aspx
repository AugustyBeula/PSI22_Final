<%@ Page Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false"
    CodeFile="Supplier.aspx.vb" Inherits="Masters_Supplier" Title="Supplier" %>

<%@ Register TagPrefix="usrctrl" TagName="communicationdetails" Src="~/Usr_Ctrl/communicationdetails.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="AMDVC" Src="~/Usr_Ctrl/usrctrl_GENAMDVC_RightsVer2.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="GRID" Src="~/Usr_Ctrl/IdeaGrid_Master.ascx" %>
<%@ Register TagPrefix="usrctrl" TagName="Color" Src="~/Usr_Ctrl/FocusColoring.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />

    <script language='javascript' type='text/javascript' src='../js/UsrCtrl.js'></script>

    <script language='javascript' type='text/javascript' src='../js/ideavalidation.js'></script>

    <script language='javascript' type='text/javascript' src='../js/supplier.js?V=1.5.5'></script>

    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
        <Services>
            <asp:ServiceReference Path="~/webservice/SupplierService.asmx" />
        </Services>
        <Scripts>
        </Scripts>
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" ChildrenAsTriggers="true"
        runat="server">
        <ContentTemplate>
            <table border="0" cellpadding="0" cellspacing="0" width="600" class="bor_table" align="center">
                <tr>
                    <td class="head">
                        Supplier
                    </td>
                </tr>
                <tr>
                    <td height="20">
                        <asp:HiddenField ID="hidSessclr" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hidpopup" runat="server"></asp:HiddenField>
                        <asp:HiddenField ID="hid_country" runat="server"></asp:HiddenField>
                        <asp:TextBox ID="txt_id" runat="server" Visible="false"></asp:TextBox>
                        <asp:HiddenField ID="hidSupplierid" runat="server"></asp:HiddenField>
                        <input id="hid_id" type="hidden" runat="server" />
                        <asp:HiddenField ID="hidIsValidGST" runat="Server"></asp:HiddenField>
                        <asp:HiddenField ID="hidStateCode" runat="server" />  
                         <asp:HiddenField ID="hidGID" runat="Server"></asp:HiddenField>
                      
                    </td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="0" cellspacing="0" width="700">
                            <tr>
                                <td colspan="2">
                                    <table border="0" cellpadding="0" cellspacing="0" width="700">
                                        <tr>
                                            <td class="lbl" width="190">
                                                Name
                                            </td>
                                            <td align="left" width="260">
                                                <asp:TextBox ID="txtName" runat="server" MaxLength="90" CssClass="txtbox_name" TabIndex="1"
                                                    Width="255"></asp:TextBox>
                                            </td>
                                            <td width="75">
                                                <asp:TextBox ID="txtSupplierId" runat="server" CssClass="txtbox_bold" Width="68"
                                                    Enabled="false"></asp:TextBox>
                                            </td>
                                            <td width="175">
                                                <div id="divActive" runat="server">
                                                    <asp:CheckBox ID="chkActive" runat="server" CssClass="lblchkbox" Visible="false"
                                                        Text="Active?" TabIndex="2"></asp:CheckBox>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td height="15" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center">
                                    <usrctrl:communicationdetails ID="ctrlcommunicationdetails" runat="server"></usrctrl:communicationdetails>
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td class="lbl" width="190">
                                    Website
                                </td>
                                <td width="510">
                                    <asp:TextBox ID="txtWebsite" runat="server" CssClass="txtbox" Width="328" TabIndex="15"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td height="15" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center">
                                    <asp:HiddenField ID="HiddenSecondLevel" runat="server"></asp:HiddenField>
                                    <usrctrl:GRID ID="THIRDLEVEL" runat="server"></usrctrl:GRID>
                                </td>
                            </tr>
                            <tr>
                                <td height="15" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" class="subhead">
                                    Government Registrations Details
                                </td>
                            </tr>
                            <tr>
                                <td height="10" colspan="2">
                                </td>
                            </tr>
                            <tr>
                                <td class="lbl" width="191">
                                    TIN No / CST
                                </td>
                                <td width="509">
                                    <asp:TextBox ID="txtTinNO" TabIndex="28" MaxLength="50" runat="server" CssClass="txtbox_no"
                                        Width="156"></asp:TextBox>&nbsp;/&nbsp;<asp:TextBox ID="txtCST" runat="server" TabIndex="29"
                                            MaxLength="50" CssClass="txtbox_no" Width="156"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td height="5" colspan="2">
                                </td>
                            </tr>
                            <%--<tr>
<td class="lbl">Discount</td>
<td class="lbl_dis"><div><asp:TextBox id="txtDiscount"   Width="75" TabIndex="31" onkeypress="return PrecessKeyDecimal(this,event)" runat="server" MaxLength="5" CssClass="txtbox_no"></asp:TextBox> %</div></td>
</tr>--%>
                            <tr>
                                <td colspan="2">
                                    <table width="600" align="center">
                                    <tr>
                                    <td align="right" >
                                              <asp:Label ID="lblSchme" runat="server" Text="GST Scheme" CssClass="lbl"></asp:Label>
                                           </td>
                                           <td>                                   
                                          
                                                     <asp:DropDownList ID="ddl_GSTScheme" runat="server" CssClass="txtbox" onchange="GSTSchemeChanged()" Width="150" TabIndex="30">
                                                     <asp:ListItem Text="Select" Value="0" Selected="True"></asp:ListItem>
                                                     <asp:ListItem Text="Regular" Value="1"></asp:ListItem>
                                                     <asp:ListItem Text="Composition" Value="2" ></asp:ListItem>
                                                     <asp:ListItem Text="UnRegistered" Value="3" ></asp:ListItem>
                                                     <asp:ListItem Text="Overseas" Value="4" ></asp:ListItem>
                                                     <asp:ListItem Text="SEZ" Value="5" ></asp:ListItem>
                                                </asp:DropDownList>
                                            
                                           </td>
                                    </tr>
                                        <tr>
                                           
                                            <td align="right">
                                                <asp:Label ID="lbl_states" runat="server" Text="State" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="cboStates" runat="server" CssClass="txtbox" Width="150" TabIndex="30"  onchange="fnStateChange();">
                                                </asp:DropDownList>
                                            </td>
                                            <td align="right">
                                                <asp:Label ID="lbl_PanNo" runat="server" Text="PAN No" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txt_PANNo" TabIndex="31" runat="server" MaxLength="10" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                    Width="150"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                            </td>
                                            <td align="left">
                                                <asp:CheckBox ID="chkGST" runat="server" CssClass="lblchkbox" Text="GST Exempted"
                                                    TabIndex="32" onclick="FnChkGSTChanged();"></asp:CheckBox>
                                            </td>
                                            <td colspan="2">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right">
                                                <asp:Label ID="lblARN" runat="server" Text="ARN No" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txt_ARNNo" TabIndex="33" runat="server" MaxLength="15" CssClass="txtbox " onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                    Width="150"></asp:TextBox>
                                            </td>
                                            <td align="right">
                                                <asp:Label ID="lbl_GST" runat="server" Text="GST No" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <table border="0" cellpadding="0" cellspacing="0" width="200">
                                                    <tr>
                                                    <td>
                                                            <asp:TextBox ID="txt_GSTNo" TabIndex="34" runat="server" MaxLength="15" CssClass="txtbox " onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                                Width="150"  onkeyup="GSTNoOnchange();"></asp:TextBox>
                                                    </td>

                                                        <td align="left">
                                                                <asp:Button id="btnGSTValid" runat="server" Text="Validate" CssClass="btn" tabindex="50" OnClientClick="fnGSTPopUp();"    />
                                                        </td>

                                                         <td align="center">
                                                                <div id="divProgress" style="position: absolute" runat="server">
                                                        <asp:UpdatePanel id="pnlProgressImage" runat="server" UpdateMode="Conditional" >
                                                            <ContentTemplate>
                                                                <asp:UpdateProgress id="UpdateProgress1" runat="server">
                                                                <ProgressTemplate>
                                                                    <div id="processMessage">
                                                                Validating…<br />
                                                                <br />
                                                                <img src="../images/Progress.gif" alt=""  />&nbsp;
                                                                </ProgressTemplate>
                                                                </asp:UpdateProgress> 
                                                            </ContentTemplate>

                                                            <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="btnGSTValid"  EventName="Click" ></asp:AsyncPostBackTrigger>
                                                            </Triggers>
                                                        </asp:UpdatePanel> 
                                                                </div>
                                                            </td>

                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <%--  <tr>
                                <td height="2" colspan="4">
                                </td>
                            </tr>--%>
                                        <tr>
                                            <td align="right">
                                                <asp:Label ID="lbl_ProvisionalID" runat="server" Text="GST Provisional ID" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txt_ProvisionalID" TabIndex="35" runat="server" MaxLength="15" CssClass="txtbox" onkeypress="return ProcessKeyAlfaNumericNew(this,event)"
                                                    Width="150"></asp:TextBox>
                                            </td>
                                            <td align="right">
                                                <asp:Label ID="lbl_Discount" runat="server" Text="Discount" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <div class="lbl_dis">
                                                    <asp:TextBox ID="txtDiscount" Width="75" TabIndex="36" onkeypress="return PrecessKeyDecimal(this,event)"
                                                        runat="server" MaxLength="5" CssClass="txtbox_no"></asp:TextBox>
                                                    %
                                                </div>
                                            </td>
                                        </tr>
                                          <tr>
                                <td  colspan="2">
                                </td>
                            </tr>
                            <tr>
                                            <td align="right">
                                                <asp:Label ID="lblMimeNo" runat="server" Text="MSME No" CssClass="lbl"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtMimeNo" TabIndex="36" runat="server" MaxLength="50" CssClass="txtbox" 
                                                    Width="150"></asp:TextBox>
                                            </td>
                                            </tr> 
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td height="20">
                    </td>
                </tr>

    <!-- Pop UP -->

        <tr>
        <td>

                <asp:UpdatePanel ID="upnlGSTVerification" runat="server" ChildrenAsTriggers="false"
                UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="pnlGSTVerification" runat="server" CssClass="CollectionPlan">
                            <table border="0" cellpadding="0" cellspacing="0" width="700" class="bor_table">
                                <tr>
                                    <td class="head">
                                        GST Number Verification
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    <table border="0" cellpadding="0" cellspacing="0" align="center">
                                        <tr>
                                            <td>
                                                <asp:UpdatePanel ID="UpnlgvGST" runat="server" ChildrenAsTriggers="false"
                                                    UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div id="PnlGrid" runat="server">
                                                            <dx:ASPxGridView ID="gv_GST" runat="server" AutoGenerateColumns="false" ClientInstanceName="gv_GST"
                                                                EnableCallBacks="true"  Settings-ShowStatusBar="Visible"
                                                                Settings-ShowFooter="true" SettingsBehavior-AllowSort="false" Width="700">
                                                                <Styles AlternatingRow-CssClass="grd_altcolrs" Row-CssClass="grd_content" Header-CssClass="grd_head"
                                                                    Footer-CssClass="grd_head">
                                                                </Styles>
                                                                <SettingsPager Mode="ShowAllRecords">
                                                                </SettingsPager>
                                                                
                                                                <Columns>
                                                                    <dx:GridViewDataColumn Caption="Description" FieldName="Name" >
                                                                    </dx:GridViewDataColumn>
                                                                    <dx:GridViewDataColumn Caption="Data" FieldName="Value">
                                                                    </dx:GridViewDataColumn>
                                                                </Columns>
                                                                
                                                            </dx:ASPxGridView>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </td>
                                        </tr>
                                    </table>

                                    </td>
                                 
                                    </tr>

                                <td align="center">
                                    <asp:Label ID="lblGSTVerification" runat="server" Text="GST number not found" Font-Bold="true" ></asp:Label>
                                </td>

                                <tr>
                               <td height="20">
                                    <asp:HiddenField ID="hidPostBack" runat="Server"></asp:HiddenField>
                                    <asp:HiddenField ID="hidColseGrid" runat="Server"></asp:HiddenField>
                                </td>
                            </tr>

               
                            <tr>
                                <td>
                                    <table align="center" border="0" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td >
                                                <input id="btnAccept" class="btn" onclick="fnAccept();" type="button" value="Accept"
                                                    runat="Server" style="width: 80px;" tabindex="94" />
                                            </td>
                                            <td width="20px"></td>
                                            <td >
                                                <input id="btnCancel" class="btn" onclick="fnCancel();" type="button" value="Cancel"
                                                    runat="Server" style="width: 80px;" tabindex="94" />
                                            </td>

                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" colspan="3"></td>
                            </tr>

                            </table>

                        </asp:Panel>
                    </ContentTemplate>

                </asp:UpdatePanel>

        </td>
    </tr>
                      
    <!--End PopUp--->

                <tr>
                    <td align="center">
                        <asp:UpdatePanel ID="UpdatePanelCtrl" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <usrctrl:AMDVC ID="AMDVC" runat="server"></usrctrl:AMDVC>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td height="5">
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <usrctrl:Color ID="GridColor" runat="server"></usrctrl:Color>
    <br />
</asp:Content>
