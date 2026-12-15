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


    <!-- Redesign: qsx header, Filter card and a Result card holding the year-wise grid, with
         Export at the card's top right. The grid keeps its tree-row colours/indents (page styles
         above); only its header, footer and border get the current theme (cpl-grid below).
         Original markup: RP_ComparativeProfitAndLossYearly_DevExp.aspx.bak_predesign. All control IDs unchanged. -->
    <link rel="stylesheet" href="../css/quotation-page.css?v=1" />
    <link rel="stylesheet" href="../css/report-redesign.css?v=7" />
    <style type="text/css">
        /* report-redesign.css hides a filter card that has no PnlDateFilter panel; keep it visible. */
        .qtn-app .qsx-filtercard { display: block !important; }
        /* Result card: Export tools on the right of the card heading; grid scrolls sideways. */
        .qtn-app .cpl-rescard .qs-section-hd { display: flex; align-items: center; }
        .qtn-app .cpl-export { margin-left: auto; display: flex; align-items: center; gap: 8px; font-weight: 600; text-transform: none; letter-spacing: 0; }
        .qtn-app .cpl-export span { color: #fff; width: auto !important; height: auto !important; }
        .qtn-app .cpl-export select { height: 24px; width: auto !important; min-width: 90px; border-radius: 4px; border: 1px solid #c9d7e5; color: #1d3b5a; }
        .qtn-app .cpl-export input.btn { height: 24px; padding: 0 14px; width: auto !important; border-radius: 6px;
            background: #fff !important; color: #2563eb !important; border: 1.5px solid #bfd3f6 !important; font-weight: 600; cursor: pointer; }
        .qtn-app .cpl-body { overflow-x: auto; }
        /* Grid: header / footer / border in the current theme; rows untouched (tree colours). */
        .qtn-app .cpl-body table[id$="grd_year"] { border: 1px solid #d6e2ee !important; border-radius: 8px; overflow: hidden; font-size: 13px;
            margin-left: auto !important; margin-right: auto !important; /* centred in the Result card */ }
        .qtn-app .cpl-body table[id$="grd_year"] td[class*="dxgvHeader"] {
            background: #24598c !important; background-image: none !important; color: #fff !important;
            font-weight: 600; border-color: #3a6d9e !important; padding: 5px 6px !important; white-space: nowrap;
        }
        .qtn-app .cpl-body table[id$="grd_year"] td[class*="dxgvHeader"] * { color: #fff !important; }
        .qtn-app .cpl-body table[id$="grd_year"] tr[class*="dxgvFooter"] > td { background: #1d4e7e !important; background-image: none !important; color: #fff !important; font-weight: 700; }
    </style>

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

    <div id="qsxFitRoot">
    <div class="qsx-page qtn-app">
        <div class="qsx-header">
            <div class="qsx-header__left">
                <div class="qsx-header__icon">&#128200;</div>
                <div>
                    <div class="qs-title">Comparitive Profit and Loss Account Year Wise DevExp</div>
                    <div class="qs-subtitle">Finance / Reports</div>
                </div>
            </div>
        </div>

        <div style="display: none;">
            <asp:HiddenField ID="hidFinStartDate" runat="server" />
            <asp:HiddenField ID="hidFinEndDate" runat="server" />
            <asp:HiddenField ID="hidCurrDt" runat="server" />
            <asp:HiddenField ID="hidDefaultEndDate" runat="server" />
        </div>

        <div class="qrg-err">
            <asp:Label ID="lblerrmsg" runat="server" CssClass="error_msg"></asp:Label>
        </div>

        <!--Filter-->
        <div class="qs-card qs-gap qsx-filtercard">
            <div class="qs-section-hd"><div class="qs-section-hd__dot"></div>Filter</div>
            <div class="qs-card__body">
                <div class="qrg-fgrid" style="--qrg-cols:2; --qrg-fw:240px;">
                    <span class="qs-label">Branch</span>
                    <div>
                        <asp:DropDownList ID="cboBranch" runat="server" CssClass="txtbox" TabIndex="1">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <span class="qs-label">Ledger Group</span>
                    <div>
                        <asp:DropDownList ID="cboLedgerGroup" runat="server" CssClass="txtbox" TabIndex="6">
                            <asp:ListItem Text="All" Value="-1"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <span class="qs-label">Date From</span>
                    <div class="qrg-date">
                        <input id="txtDateFrom" runat="server" class="txtbox_date" enabled="false" maxlength="50"
                            borderwidth="1px" type="text" readonly="readOnly" tabindex="2" />
                        <button id="btndtfrm" type="reset" causesvalidation="false" class="btn" tabindex="3" title="Pick date">&#128197;</button>
                    </div>
                    <span class="qs-label">Date To</span>
                    <div class="qrg-date">
                        <input id="txtDateTo" runat="server" borderwidth="1px" maxlength="50" enabled="false"
                            class="txtbox_date" type="text" readonly="readOnly" tabindex="4" />
                        <button id="btnreqdt" type="reset" causesvalidation="false" class="btn" tabindex="5" title="Pick date">&#128197;</button>
                    </div>

                    <span class="qs-label"></span>
                    <div>
                        <asp:CheckBox ID="chkHideZeroValues" runat="server" Text="Hide Zero Values" TabIndex="7" CssClass="lbl_chk" />
                    </div>
                </div>
                <div class="qrg-actions">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" TabIndex="8" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn" TabIndex="9" />
                </div>
            </div>
        </div>

        <!--Result-->
        <div class="qs-card qs-gap cpl-rescard">
            <div class="qs-section-hd">
                <div class="qs-section-hd__dot"></div>Result
                <div class="cpl-export">
                    <asp:Label ID="lblEType" runat="server" Text="Export"></asp:Label>
                    <asp:DropDownList ID="cboExport" runat="server" CssClass="txtbox" TabIndex="18">
                        <asp:ListItem Text="Pdf" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Xls" Value="2"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Button ID="btn_Export" TabIndex="19" runat="server" CssClass="btn" Text="Export"></asp:Button>
                </div>
            </div>
            <div class="qs-card__body cpl-body">
                <asp:UpdatePanel ID="UpnlgrdMaster" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:Panel ID="PnlMaster" runat="server" Wrap="False" Visible="false">
                            <dx:ASPxGridView ID="grd_year" runat="server" KeyFieldName="FA_LedgerID" Width="500px" EnableCallBacks="true" ClientInstanceName="grd_year" AutoGenerateColumns="true">
                                <SettingsPager Mode="ShowAllRecords">
                                </SettingsPager>
                                <SettingsBehavior AllowSort="False" />
                            </dx:ASPxGridView>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <dx:ASPxGridViewExporter ID="gvExport_DCPurchase" TopMargin="19" LeftMargin="19"
                    RightMargin="19" BottomMargin="19" runat="server">
                    <PageHeader>
                        <Font Size="Smaller"></Font>
                    </PageHeader>
                    <PageFooter>
                        <Font Size="Smaller"></Font>
                    </PageFooter>
                </dx:ASPxGridViewExporter>
            </div>
        </div>
    </div>
    </div>
</asp:Content>
