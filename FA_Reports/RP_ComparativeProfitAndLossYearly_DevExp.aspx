<%@ Page Title="Comparative ProfitLoss Year wise" Language="VB" MasterPageFile="~/General/Transaction.master" AutoEventWireup="false" CodeFile="RP_ComparativeProfitAndLossYearly_DevExp.aspx.vb" Inherits="FA_Reports_RP_ComparativeProfitAndLossYearly_DevExp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language='javascript' src="../js/RP_Date_RequestHandler.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-en.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar-setup.js" type="text/javascript"></script>

    <script language='javascript' src="../js/calendar1.js" type="text/javascript"></script>

    <script language='javascript' src="../js/ideavalidation.js" type="text/javascript"></script>

    <script language='javascript' src="../js/RP_FA_ComparativePandLyearwise_Devexp.js?v=1.3" type="text/javascript"></script>
    <style>
        /*.sub-row td {
            display: table-cell;
            color: black;
            border: 0.1px solid rgb(217, 217, 217);
            background-color: #f0e6ff;
            padding: 3px 2px;
            padding-left: 30px; 
        }

        .GChild-row td {
            display: table-cell;
            color: black;
            border: 0.1px solid rgb(217, 217, 217);
            background-color: #f0e6ff; 
            padding: 3px 2px; 
            padding-left: 80px;
        }

        .Child-row td {
            display: table-cell;
            color: black;
            border: 0.1px solid rgb(217, 217, 217);
            background-color: #edf4f5; 
            padding: 3px 2px;
            padding-left: 20px;
        }

        .expand-btn {
            cursor: pointer;
            border: none;
            background: none;
            font-size: 14px;
        }

        .row-value td {
            display: none;
        }*/

        /* Root Parent Row */


/* Direct Child Rows (Level 1) */
.Child-row td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 20px;

  
}

.Child-row1 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 20px;
  
}

.Child-row2 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
   padding-left: 40px;
}

.Child-row3 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 60px;
  
}

.Child-row4 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 80px;
  
}

.Child-row5 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 100px;

  
}

.Child-row6 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 120px;

  
}

.Child-row7 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 140px;

  
}

.Child-row8 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 160px;

  
}
.Child-row9 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 180px;

  
}

.Child-row10 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 200px;

  
}

.Child-row11 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 220px;

  
}

.Child-row12 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 240px;

  
}

.Child-row13 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 260px;

  
}

.Child-row14 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 280px;

  
}

.Child-row15 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 300px;

  
}


.Child-row16 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 320px;

  
}

.Child-row17 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 340px;

  
}
.Child-row18 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 360px;

  
}

.Child-row19 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 380px;

  
}.Child-row20 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #edf4f5;
    padding: 3px 2px;
     padding-left: 400px;

  
}



/* Sub-child Rows (Level 2) */
.sub-row td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #f0e6ff;
    padding: 3px 2px;
    padding-left: 30px !important;
}

/* Grandchild Rows (Level 3) */
.GChild-row td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #f8f0ff;
    padding: 3px 2px;
     padding-left: 80px;
    
}

.GChild-row1 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #a4bef5;
    padding: 3px 2px;
     padding-left: 40px;
}



.GChild-row2 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color:#d6bae0;
    padding: 3px 2px;
     padding-left: 60px;
    
}


.GChild-row3 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #f2edf7;
    padding: 3px 2px;
     padding-left: 80px;
}



.GChild-row4 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #e3cceb;
    padding: 3px 2px;
     padding-left: 100px;
    
}



.GChild-row5 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #d5cbf7;
    padding: 3px 2px;
     padding-left: 120px;
    
}



.GChild-row6 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #e1d9fa;
    padding: 3px 2px;
     padding-left: 140px;
    
}

.GChild-row7 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color:#f7daf0;
    padding: 3px 2px;
     padding-left: 160px;
    
}

.GChild-row8 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #a5baf0;
    padding: 3px 2px;
     padding-left: 180px;
    
}

.GChild-row9 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #eac3fa;
    padding: 3px 2px;
     padding-left: 200px;
    
}


.GChild-row10 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #F1E7E7;
    padding: 3px 2px;
     padding-left: 220px;
    
}
.GChild-row11 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #E69DB8;
    padding: 3px 2px;
     padding-left: 240px;
    
}
.GChild-row12 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #FFD0C7;
    padding: 3px 2px;
     padding-left: 260px;
    
}
.GChild-row13 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #FFFECE;
    padding: 3px 2px;
     padding-left: 280px;
    
}
.GChild-row14 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #f7daf0;
    padding: 3px 2px;
     padding-left: 300px;
    
}

.GChild-row15 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #f7daf0;
    padding: 3px 2px;
     padding-left: 320px;
    
}

.GChild-row16 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #FCD8CD;
    padding: 3px 2px;
     padding-left: 340px;
    
}

.GChild-row17 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #FEEBF6;
    padding: 3px 2px;
     padding-left: 360px;
    
}

.GChild-row18 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #EBD6FB;
    padding: 3px 2px;
     padding-left: 480px;
    
}


.GChild-row19 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #687FE5;
    padding: 3px 2px;
     padding-left: 500px;
    
}
.GChild-row20 td {
    display: table-cell;
    color: black;
    border: 0.1px solid #d9d9d9;
    background-color: #C0C9EE;
    padding: 3px 2px;
     padding-left: 520px;
    
}

/* Hide all rows that are not top-level initially */
tr[data-parent-id] {
    display: none;
}

/* Toggle expand/collapse button */
.expand-btn {
    cursor: pointer;
    border: none;
    background: none;
    font-size: 14px;
    color: #007bff;
    margin-right: 5px;
}

.expand-btn:hover {
    text-decoration: underline;
}

/* Optional: visually hide value rows */
.row-value td {
    display: none;
}

.hidden-column {
    display: none;
}

    </style>
    <%--<style>
          * {
            margin: 0 151 0 0;
            padding: 0;
            box-sizing: border-box;
        }



        #loader {
            position: fixed;
            width: 200%;
            height: 100%;
            background: #0b0430;
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 1000;
            flex-direction: column;
              top: 59px;
              left: -668px;
          }

        .circle {
            width: 215px;
            height: 196px;
            border-radius: 50%;
            background: #1e4edb;
            overflow: hidden;
            position: relative;
              top: 4px;
              left: 0px;
          }

        .wave {
            position: absolute;
            bottom: 0;
            width: 100%;
            height: 100%;
            background: #66ccff;
            transform: translateY(100%);
            transition: transform 0.2s linear;
            border-radius: 50%;
        }

        .percent {
            position: absolute;
            width: 100%;
            height: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-size: 2em;
            font-weight: bold;
            z-index: 2;
        }

        #blur
{  
    width: 100%;
    background-color: black;
    opacity: .5;
    filter: alpha(opacity=50);
    z-index: 120;
    height: 100%;
    position: absolute;
    top: 0;
    left: 0;
}
    </style>--%>
    <script>
        var intervalId = null;

        function startLoader() {
            
            var blur = document.getElementById("blur");
            var percentText = document.getElementById("percent");
            var wave = document.getElementById("wave");

            if (!blur || !percentText || !wave) {
                alert("Loader elements not found!");
                return;
            }

            // Reset values
            percentText.innerText = "0%";
            wave.style.transform = "translateY(100%)";
            blur.style.display = "flex";

            var percent = 0;

            if (intervalId !== null) {
                clearInterval(intervalId);
            }

            intervalId = setInterval(function () {
                if (percent >= 99) {
                    clearInterval(intervalId);
                    intervalId = null;
                } else {
                    percent++;
                    percentText.innerText = percent + "%";
                    wave.style.transform = "translateY(" + (100 - percent) + "%)";
                }
            }, 50);
        }

    </script>

    <style>
        #blur {
            position: fixed;
            top: 0px;
            bottom: 0px;
            left: 0px;
            right: -37px;
            background-color: #000;
            filter: alpha(opacity=50);
            opacity: 0.5;
            z-index: 1000;
            height: 100%;
            overflow: auto;
            align-items:center;
            justify-content: center;
        }

        #loader {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
        }

        .circle {
            width: 200px;
            height: 200px;
            border-radius: 50%;
            background: #3c7eae;
            overflow: hidden;
            position: relative;
            opacity: 1;
        }

        .percent {
            position: absolute;
            width: 100%;
            height: 100%;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #ed0eae;
            font-size: 2em;
            font-weight: bold;
            z-index: 3;
            opacity:2;
        }

        #wave {
            width: 100%;
            height: 100%;
            background: #23c1fa;
            position: absolute;
            bottom: 0;
            transform: translateY(100%);
            transition: transform 0.3s;
            z-index: 1;
            opacity: 1.8;
        }
    </style>

    <br />
    <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server">
    </asp:ScriptManager>
    <div id="blur" style="display: none;">
        <div id="loader">
            <div class="circle">
                <div id="percent" class="percent">0%</div>
                <div id="wave"></div>
            </div>
        </div>
    </div>
    <table border="0" cellpadding="0" cellspacing="0" width="100%" align="center" class="bor_table">
        <tr>
            <td class="head">Comparitive Profit and Loss Account Year Wise DevExp
            </td>
        </tr>
        <tr>
            <td height="20">
                <asp:HiddenField ID="hidFinStartDate" runat="server" />
                <asp:HiddenField ID="hidFinEndDate" runat="server" />
                <asp:HiddenField ID="hidCurrDt" runat="server" />
                <asp:HiddenField ID="hidDefaultEndDate" runat="server" />

            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="1200" align="center">
                    <tr>
                        <td class="lbl">Branch
                        </td>
                        <td style="margin-left: 120px; width: 160px;">
                            <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="1">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <%-- <td height="15">
                        </td>
                        --%>
                        <td class="lbl" width="30">From
                        </td>
                        <td width="130">
                            <table>
                                <tr>
                                    <td style="padding-top: 20px;padding-left:2px;">
                                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                                            borderwidth="1px" type="text" readonly="readOnly" tabindex="2" />&nbsp;
                                    </td>
                                    <td>
                                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="3">...</button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="lbl" width="30">To
                        </td>
                        <td width="130">
                            <table>
                                <tr>
                                    <td style="padding-top: 20px; padding-left:2px;">
                                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false"
                                            class="txtbox_date" type="text" readonly="readOnly" tabindex="4">&nbsp;
                                    </td>
                                    <td>
                                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="5">...</button>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td height="15"></td>
                        <td class="lbl" width="80">Ledger Group
                        </td>
                        <td style="margin-left: 120px; width: 160px;">
                            <asp:DropDownList ID="cboLedgerGroup" runat="server" CssClass="txtbox" TabIndex="6">
                                <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values" TabIndex="7"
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
            <td height="15"></td>
        </tr>
        <tr>
            <td style="height: 19px">
                <table border="0" cellpadding="0" cellspacing="0" width="120" align="center">
                    <tr>
                        <td>
                            <asp:Button ID="btnSearch" runat="server"  Text="Search" CssClass="btn" Width="55"
                                TabIndex="8" />
                        </td>
                        <td>
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" Width="55" TabIndex="9" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="15" colspan="4"></td>
        </tr>
        <tr>
            <td style="height: 15px"></td>
        </tr>
        <tr>
            <td align="center">
                <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="padding-right: 20px">
                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td width="60"></td>
                        <td>
                        <td align="left" style="padding-left: 30px">
                            <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="PnlMaster" runat="server" Wrap="False"  Visible="false">
                                        <dx:ASPxGridView ID="grd_year" runat="server" KeyFieldName="FA_LedgerID" Width="500px" EnableCallBacks="true" ClientInstanceName="grd_year" AutoGenerateColumns="true">
                                            <SettingsPager Mode="ShowAllRecords">
                                            </SettingsPager>
                                            <SettingsBehavior AllowSort="False" />
                                        </dx:ASPxGridView>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="20"></td>
        </tr>
       <%-- <tr>
            <td>
                   <div id="tree-grid"></div>
            </td>
         
        </tr>--%>


    </table>



    <%--    <center>
        <table>
             <tr>
                <td>
                    <asp:UpdateProgress ID="udpMsg" runat="server" AssociatedUpdatePanelID="UpnlgrdMaster" >
                        <ProgressTemplate>
                            <div id="blur">                          
                                <div id="loader" >
                                             <div class="circle">
                                                   <div class="percent" id="percent">0%</div>
                                                       <div class="wave" id="wave"></div>
                                                     </div>
                                              </div>
                                                                        </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                    &nbsp;
                </td>
            </tr>
        </table>
    </center>--%>
    <br />

    <table cellspacing="0" cellpadding="0" border="0" align="center" width="1100">
        <tr>
            <td style="width: 1300px">
                <table cellspacing="0" cellpadding="0" border="0">
                    <tr>
                        <td>
                            <dx:ASPxGridViewExporter ID="gvExport_DCPurchase" TopMargin="19" LeftMargin="19"
                                RightMargin="19" BottomMargin="19" runat="server">
                                <PageHeader>
                                    <Font Size="Smaller"></Font>
                                </PageHeader>
                                <PageFooter>
                                    <Font Size="Smaller"></Font>
                                </PageFooter>
                            </dx:ASPxGridViewExporter>
                        </td>
                    </tr>
                    <tr>
                        <td height="10"></td>
                    </tr>
                    <tr align="left">
                        <td class="lbl">&nbsp;
                            <asp:Label ID="lblEType" runat="server" Width="450px" Text="Export" Height="16px"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboExport" runat="server" Width="125" CssClass="txtbox" TabIndex="18">
                                <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button ID="btn_Export" TabIndex="19" runat="server" CssClass="btn" Text="Export"></asp:Button>
                        </td>
                    </tr>

                    <tr>
                        <td height="20"></td>
                    </tr>
                </table>
                <br />

</asp:Content>

