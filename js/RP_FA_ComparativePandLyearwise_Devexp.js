// JScript File
var transactionctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var ctrlstr = transactionctrl + "_" + contentholder + "_";
var strerrmsg;

var hidFinStartDate;
var hidFinEndDate;
var txtDateFrom;
var txtDateTo;
var cboLedgerTypes;
var cboBranch;
var chkHideZeroValues;
var ChkBranchwise;
var chkTradingPnL;
var divChkBranch;
var divChkTrading;



function fnElements() {
    hidFinStartDate = document.getElementById(ctrlstr + "hidFinStartDate");
    hidFinEndDate = document.getElementById(ctrlstr + "hidFinEndDate");
    txtDateFrom = document.getElementById(ctrlstr + "txtDateFrom");
    txtDateTo = document.getElementById(ctrlstr + "txtDateTo");
    cboLedgerTypes = document.getElementById(ctrlstr + "cboLedgerTypes");
    cboBranch = document.getElementById(ctrlstr + "cboBranch");
    chkHideZeroValues = document.getElementById(ctrlstr + "chkHideZeroValues");
    ChkBranchwise = document.getElementById(pageCtrlStr + "ChkBranchwise");
    chkTradingPnL = document.getElementById(pageCtrlStr + "chkTradingPnL");
    divChkBranch = document.getElementById(pageCtrlStr + "divChkBranch");
    divChkTrading = document.getElementById(pageCtrlStr + "divChkTrading");
}

function fnValidate() {
    fnElements();

    //    if(trimAll(txtDateFrom.value)=="") 
    //    {
    //        alert("From Date should not be empty.");
    //        txtDateFrom.focus();
    //        return false;
    //    }
    //    else if(trimAll(txtDateTo.value)=="") 
    //    {
    //        alert("To Date should not be empty.");
    //        txtDateTo.focus();
    //        return false;
    //    }

  
    if (fnCompareDt(txtDateFrom.value, hidFinStartDate.value) == 2 || fnCompareDt(txtDateFrom.value, hidFinEndDate.value) == 1) {
        alert("From Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
        return false;
    }
    else if (fnCompareDt(txtDateTo.value, hidFinStartDate.value) == 2 || fnCompareDt(txtDateTo.value, hidFinEndDate.value) == 1) {
        alert("To Date is Outside the Acceptable Range. Should be Between " + hidFinStartDate.value + " and " + hidFinEndDate.value);
        return false;
    }
    else if (fnCompareDt(txtDateFrom.value, txtDateTo.value) == 1) {
        alert("From Date should be Less than To Date\n");
        return false;
    }

    return true;
}

function fnClear() {
    fnElements();

    txtDateFrom.value = "";
    txtDateTo.value = "";
    cboLedgerTypes.value = "-1";
    cboBranch.value = "-1";
    chkHideZeroValues.checked = false;

    postBackHiddenField(ctrlstr + "hidClearReportViewer");

    return false;
}

function fnChkBranchwiseChanged() {
    fnElements();

    if (ChkBranchwise.checked) {
        cboBranch.value = -1;
        cboBranch.disabled = true;
        chkTradingPnL.checked = false;
        divChkTrading.disabled = true;
    }
    else {
        cboBranch.disabled = false;
        divChkTrading.disabled = false;
    }
}

function fnChkTradingChanged() {
    fnElements();

    if (chkTradingPnL.checked) {
        //cboBranch.disabled = false;
        ChkBranchwise.checked = false;
        divChkBranch.disabled = true;
    }
    else {
        divChkBranch.disabled = false;
    }
}




function btnSearchBLFinYear_Click() {
    
    var strErrMsg;
    var strErrdt;
    strErrMsg = "";
    fnElements();
    var hid_CurrDt = document.getElementById(ctrlstr + "hidCurrDt");

   



    if (trimAll(txtDateFrom.value) != "") {
        if (fnCompareDt(txtDateFrom.value, hid_CurrDt.value) == 1)
            strErrMsg = "From Date should be Less than or equal to Current Date \n";
    }
    //if (trimAll(txtDateTo.value) != "") {
    //    if (fnCompareDt(txtDateTo.value, hid_CurrDt.value) == 1)
    //        strErrMsg += "To Date should be Less than or equal to Current Date \n";
    //}

  

    if (trimAll(txtDateFrom.value) != "" && trimAll(txtDateTo.value) != "")

      

        if ( fnCompareDt(txtDateTo.value, hidFinEndDate.value) == 1) {
            alert("To Date should be Less than or equal to " + hidFinEndDate.value);
            return false;
        }



        if (fnCompareDt(txtDateFrom.value, txtDateTo.value) == 1) {
            strErrMsg += "From date should be less than or equal to To Date\n";
        }


    if (strErrMsg != "") {
        alert("Enter valid data for\n" + strErrMsg);
        return false;
    }
    startLoader();
    return true;
}

function expandRow_1(visibleIndex, event) {
    
    fnElements();
    console.log("Expanding row:", visibleIndex);

    // Select all sub-rows
    var subRows = document.querySelectorAll(".sub-row");
    console.log("Sub-rows found:", subRows.length, subRows);

    subRows.forEach(function (row) {
        console.log("Checking row ID:", row.id);

        var match = row.id.match(/DXDataRow(\d+)$/);
        if (!match) return;

        var rowIndex = parseInt(match[1], 10);
        console.log("Row index extracted:", rowIndex);

        if (rowIndex === visibleIndex + 1) {
            console.log("Toggling row:", row.id);

            // Toggle visibility properly
            row.style.display = (row.style.display === "none" || row.style.display === "") ? "table-row" : "none";
            visibleIndex += 1;

        }
    });
    hidButClick.value = 1;
    return false;

}

function expandRow(visibleIndex, event) {
    
    fnElements();
    console.log("Expanding row:", visibleIndex);

    var allRows = document.querySelectorAll("tr");
    console.log("All rows:", allRows.length);

    var targetGroupRows = [];
    var isTargetGroupOpen = false;
    var foundParent = false;

    // Step 1: Find sub-rows belonging to the clicked parent
    for (var i = 0; i < allRows.length; i++) {
        var row = allRows[i];
        var match = row.id.match(/DXDataRow(\d+)$/);
        if (!match) continue;

        var rowIndex = parseInt(match[1], 10);

        if (rowIndex === visibleIndex) {
            foundParent = true;
            continue;
        }

        if (foundParent) {
            if (row.classList.contains("sub-row")) {
                targetGroupRows.push(row);
               
                if (row.style.display === "table-row") {
                 //   indentRowsByLevel();
                    isTargetGroupOpen = true;
                }
            } else {
                // If we hit another parent row, stop collecting
                break;
            }
        }
    }



    // Step 2: Hide all sub-rows
    var allSubRows = document.querySelectorAll(".sub-row");
    allSubRows.forEach(function (row) {
        row.style.display = "none";
    });

    var allSubRows = document.querySelectorAll(".Child-row");
    allSubRows.forEach(function (row) {
        row.style.display = "none";
    });

    var allSubRows = document.querySelectorAll(".GChild-row");
    allSubRows.forEach(function (row) {
        row.style.display = "none";
    });

    // Step 3: If not already open, show this group
    if (!isTargetGroupOpen) {
        targetGroupRows.forEach(function (row) {
            row.style.display = "table-row";
        });
    }

    return false;
}

//function expandRowDI(visibleIndex, event) {
//    
//    fnElements();
//    console.log("Expanding row:", visibleIndex);

//    var allRows = document.querySelectorAll("tr");
//    console.log("All rows:", allRows.length);

//    var targetGroupRows = [];
//    var isTargetGroupOpen = false;
//    var isTargetGroupOpen1 = false;
//    var foundParent = false;

//    // Step 1: Find sub-rows belonging to the clicked parent
//    for (var i = 0; i < allRows.length; i++) {
//        var row = allRows[i];
//        var match = row.id.match(/DXDataRow(\d+)$/);
//        if (!match) continue;

//        var rowIndex = parseInt(match[1], 10);

//        if (rowIndex === visibleIndex) {
//            foundParent = true;
//            continue;
//        }

//        if (foundParent) {
//            if (row.classList.contains("Child-row")) {
//                targetGroupRows.push(row);
//                if (row.style.display === "table-row") {
//                    isTargetGroupOpen = true;
//                }
//            } else {
//                // If we hit another parent row, stop collecting
//                break;
//            }
//        }

//        if (foundParent) {
//            if (row.classList.contains("sub-row")) {
//                targetGroupRows.push(row);
//                if (row.style.display === "table-row") {
//                    isTargetGroupOpen1 = true;
//                }
//            } else {
//                // If we hit another parent row, stop collecting
//                break;
//            }
//        }
//    }

//    // Step 2: Hide all sub-rows
//    var allSubRows = document.querySelectorAll(".Child-row");
//    allSubRows.forEach(function (row) {
//        row.style.display = "none";
//    });

//    var allSubRows = document.querySelectorAll(".GChild-row");
//    allSubRows.forEach(function (row) {
//        row.style.display = "none";
//    });
//    var allSubRows = document.querySelectorAll(".sub-row");
//    allSubRows.forEach(function (row) {
//        row.style.display = "none";
//    });


//    // Step 3: If not already open, show this group
//    if (!isTargetGroupOpen) {
//        targetGroupRows.forEach(function (row) {
//            row.style.display = "table-row";
//        });
//    }

//    if (!isTargetGroupOpen1) {
//        targetGroupRows.forEach(function (row) {
//            row.style.display = "table-row";
//        });
//    }


//    return false;
//}

function expandRowDI(visibleIndex, event) {
    
    fnElements();
    console.log("Expanding row:", visibleIndex);

    var allRows = document.querySelectorAll("tr");
    console.log("All rows:", allRows.length);

    var targetGroupRows = [];
    var isTargetGroupOpen = false;
    var foundParent = false;

    // Step 1: Find child/sub-rows belonging to the clicked parent
    for (var i = 0; i < allRows.length; i++) {
        var row = allRows[i];
        var match = row.id.match(/DXDataRow(\d+)$/);
        if (!match) continue;

        var rowIndex = parseInt(match[1], 10);

        if (rowIndex === visibleIndex) {
            foundParent = true;
       
            continue;
        }

        if (foundParent) {
            if (/Child-row2|sub-row/i.test(row.className)) {
                targetGroupRows.push(row);

                if (row.style.display === "table-row") {
                    isTargetGroupOpen = true;
                }
            } else if (!/Child-row|sub-row|GChild-row/i.test(row.className)) {
                // Hit another parent row — stop processing
                break;
            }
        }


      
//        if (foundParent) {
//            // Stop when we hit another parent row
//            //if (!row.classList.contains("Child-row") &&
//            //    !row.classList.contains("sub-row") &&
//            //    !row.classList.contains("GChild-row")) {
//            //    break;
//            //}
//            if (!/Child-row|sub-row/i.test(row.className)) {
//    break;
//}
//            
//            targetGroupRows.push(row);
//          //  indentRowsByLevel();
//            if (row.style.display === "table-row") {
               
//                isTargetGroupOpen = true;
//            }
//        }
    }




    // Step 2: Hide all sub-level rows
    //document.querySelectorAll(".Child-row, .GChild-row, .sub-row").forEach(function (row) {
    //    row.style.display = "none";
    //});


    document.querySelectorAll("[class^='Child-row'], [class^='GChild-row'], [class^='sub-row']").forEach(function (row) {
        row.style.display = "none";
    });

    // Step 3: Show group if it's currently hidden
    if (!isTargetGroupOpen) {
        targetGroupRows.forEach(function (row) {
            row.style.display = "table-row";
        });
    }

    return false;
}




//function expandRowGchild(visibleIndex, event) {
//    
//    fnElements();

//    const allRows = document.querySelectorAll("tr");
//    let targetRowsToShow = [];
//    let isTargetOpen = false;
//    let foundClickedRow = false;
//    let clickedLevel = 0;

//    // Helper: extract numeric level from class like "Child-row3" or "GChild-row2"
//    function getRowLevel(className) {
//        const match = className.match(/(?:GChild)-row(\d+)/);
//        return match ? parseInt(match[1], 10) : 0;
//    }

//    for (let i = 0; i < allRows.length; i++) {
//        const row = allRows[i];
//        const match = row.id.match(/DXDataRow(\d+)$/);
//        if (!match) continue;

//        const rowIndex = parseInt(match[1], 10);

//        if (rowIndex === visibleIndex) {
//            foundClickedRow = true;
//            clickedLevel = getRowLevel(row.className);
//            continue;
//        }

//        if (foundClickedRow) {
//            const level = getRowLevel(row.className);
//            if (level > clickedLevel) {
//                targetRowsToShow.push(row);
//                if (row.style.display === "table-row") {
//                    isTargetOpen = true;
//                }
//            } else if (level <= clickedLevel && level > 0) {
//                // Stop collecting if we hit a row of same or higher level
//                break;
//            }
//        }
//    }

//    // Step 1: Hide all rows that are of type Child-row or GChild-row
//    allRows.forEach(function (row) {
//        if (row.className.match(/(?:GChild)-row\d+/)) {
//            row.style.display = "none";
//        }
//    });

//    // Step 2: Show the relevant deeper-level rows (only if not already open)
//    if (!isTargetOpen) {
//        targetRowsToShow.forEach(function (row) {
//            row.style.display = "table-row";
//        });
//    }

//    return false;
//}





function toggleExpand(button, rowIndex) {
    // Expand or collapse logic (you can call your expandRow function here if needed)
   // expandRow(rowIndex, event);
   // toggleGroupRows(button)
    expandRowDI(rowIndex, event);
   
    // Toggle the image
    var img = button.querySelector("img");
    //if (img.src.includes("IncomeExpand.png")) {
    //    img.src = "../images/IncomeCollapse.png";
    //    img.alt = "Collapse";
    //} else {
        img.src = "../images/IncomeExpand.png";
        img.alt = "Expand";
    //}

}

function toggleExpandDI(button, rowIndex) {
    // Expand or collapse logic (you can call your expandRow function here if needed)
  //  toggleGroupRows(button)
    expandRowDI(rowIndex, event);
 
    // Toggle the image
    var img = button.querySelector("img");
    //if (img.src.includes("IncomeExpand.png")) {
    //    img.src = "../images/IncomeCollapse.png";
    //    img.alt = "Collapse";
    //} else {
        img.src = "../images/IncomeExpand.png";
        img.alt = "Expand";
    //}

}

function toggleExpandExp(button, rowIndex) {
    // Expand or collapse logic (you can call your expandRow function here if needed)
   // expandRow(rowIndex, event);
    
    //toggleGroupRows(button)
    expandRowDI(rowIndex, event);
 
    // Toggle the image
    var img = button.querySelector("img");
    //if (img.src.includes("ExpenseExpand.png")) {
    //    img.src = "../images/ExpenseCollapse.png";
    //    img.alt = "Collapse";
    //} else {
        img.src = "../images/ExpenseExpand.png";
        img.alt = "Expand";

        
       
    //}

}





function toggleExpand_others(btn) {
    // Expand or collapse logic (you can call your expandRow function here if needed)
    //expandRowGchild(rowIndex, event);

    // Toggle the image

   
    var img = btn.querySelector("img");
    //if (img.src.includes("Expand.png")) {
    //    img.src = "../images/Collapse.png";
    //    img.alt = "Collapse";
    //} else {
        img.src = "../images/Expand.png";
        img.alt = "Expand";
    //}
    toggleGroupRows(btn)

    // toggleExpandDI(button, rowIndex);

}


function toggleRows(row) {
    var currentLevel = parseInt(row.getAttribute("data-level"));
    var nextRow = row.nextElementSibling;

    while (nextRow && nextRow.hasAttribute("data-level")) {
        var rowLevel = parseInt(nextRow.getAttribute("data-level"));

        if (rowLevel <= currentLevel) break;

        if (rowLevel === currentLevel + 1) {
            nextRow.classList.toggle("hidden");
        } else if (rowLevel > currentLevel + 1) {
            // Always hide grandchildren unless their parent is expanded again
            nextRow.classList.add("hidden");
        }

        nextRow = nextRow.nextElementSibling;
    }
}




//function toggleRowGroup(rowId) {
//    
//    var parentRow = document.querySelector('tr[data-id="' + rowId + '"]');
//    if (!parentRow) return;

//    var isOpen = parentRow.getAttribute("data-expanded") === "true";
//    var childRows = document.querySelectorAll('tr[data-parent-id="' + rowId + '"]');

//    for (var i = 0; i < childRows.length; i++) {
//        var row = childRows[i];
//        row.style.display = isOpen ? "none" : "table-row";

//        // Recursively collapse children if closing
//        if (isOpen) {
//            var childId = row.getAttribute("data-id");
//            toggleRowGroup(childId);
//        }
//    }

//    parentRow.setAttribute("data-expanded", (!isOpen).toString());
//}


function indentRowsByLevel() {
    const allRows = document.querySelectorAll("tr[id^='DXDataRow']");

    allRows.forEach(function (row) {
        const level = parseInt(row.getAttribute("data-level"), 10);
        if (!isNaN(level)) {
            const indentPx = level * 20;
            row.cells[0].style.setProperty("padding-left", indentPx + "px", "important");
        }
    });
}


//function toggleGroupRows(btn) {
//    var row = btn.closest("tr");
//    var clickedGroupSno = row.getAttribute("data-groupsno");

//    if (!clickedGroupSno) {
//        console.warn("Missing data-groupsno on clicked row");
//        return;
//    }

//    var show = row.getAttribute("data-expanded") !== "true";
//    row.setAttribute("data-expanded", show ? "true" : "false");

//    var allRows = document.querySelectorAll("tr[data-groupsno]");

//    allRows.forEach(function (r) {
//        var rowGroupSno = r.getAttribute("data-groupsno");

//        // Skip if same row
//        if (r === row) return;

//        // Toggle only child rows (nested levels)
//        if (rowGroupSno.startsWith(clickedGroupSno + ".")) {
//            r.style.display = show ? "table-row" : "none";

//            // Reset their expand state when hiding
//            if (!show) {
//                r.setAttribute("data-expanded", "false");
//            }
//        }
//    });
//}

//function toggleGroupRows(btn) {
//    
//    var row = btn.closest("tr");
//    var clickedGroupSno = row.getAttribute("data-groupsno");
//    if (!clickedGroupSno) return;

//    var show = row.getAttribute("data-expanded") !== "true";
//    row.setAttribute("data-expanded", show ? "true" : "false");

//    var allRows = document.querySelectorAll("tr[data-groupsno]");

//    allRows.forEach(function (r) {
//        var rowGroupSno = r.getAttribute("data-groupsno");
//        if (!rowGroupSno || r === row) return;

//        // Match all descendants (not just direct children)
//        if (rowGroupSno.startsWith(clickedGroupSno + ".")) {
//            r.style.display = show ? "table-row" : "none";

//            // If hiding, also collapse descendants to ensure consistent behavior
//            if (!show) {
//                r.setAttribute("data-expanded", "false");
//            }
//        }
//    });
//}

//function toggleGroupRows(btn) {
//    var row = btn.closest("tr");
//    var clickedGroupSno = row.getAttribute("data-groupsno");
//    if (!clickedGroupSno) return;

//    var show = row.getAttribute("data-expanded") !== "true";
//    row.setAttribute("data-expanded", show ? "true" : "false");

//    var allRows = document.querySelectorAll("tr[data-groupsno]");

//    allRows.forEach(function (r) {
//        var rowGroupSno = r.getAttribute("data-groupsno");
//        if (!rowGroupSno || r === row) return;

//        // If descendant of clicked row
//        if (rowGroupSno.startsWith(clickedGroupSno + ".")) {
//            if (show) {
//                // Show if expanding
//                // Only show if its direct parent is expanded
//                const parentSno = getParentGroupSno(rowGroupSno);
//                const parentRow = document.querySelector(`tr[data-groupsno='${parentSno}']`);
//                const parentExpanded = parentRow ? parentRow.getAttribute("data-expanded") === "true" : false;

//                r.style.display = parentExpanded ? "table-row" : "none";
//            } else {
//                // Hide and collapse all descendants
//                r.style.display = "none";
//                r.setAttribute("data-expanded", "false");
//            }
//        }
//    });
//}

//function getParentGroupSno(groupSno) {
//    const parts = groupSno.split(".");
//    parts.pop(); // Remove last part
//    return parts.join(".");
//}





//function toggleGroupRows(btn) {
//    const row = btn.closest("tr");
//    const clickedGroupSno = row.getAttribute("data-groupsno");
//    if (!clickedGroupSno) return;

//    const isCurrentlyExpanded = row.getAttribute("data-expanded") === "true";
//    const newExpandedState = !isCurrentlyExpanded;

//    row.setAttribute("data-expanded", newExpandedState ? "true" : "false");

//    const allRows = document.querySelectorAll("tr[data-groupsno]");

//    allRows.forEach(function (r) {
//        const rowGroupSno = r.getAttribute("data-groupsno");
//        if (!rowGroupSno || r === row) return;

//        // If it's a descendant (starts with parent + '.')
//        if (rowGroupSno.startsWith(clickedGroupSno + ".")) {
//            r.style.display = newExpandedState ? "table-row" : "none";

//            // If collapsing, reset all children's expanded state too
//            if (!newExpandedState) {
//                r.setAttribute("data-expanded", "false");
//            }
//        }
//    });
//}

function toggleGroupRows(btn) {
    
    const row = btn.closest("tr");
    const clickedGroupSno = row.getAttribute("data-groupsno");
    if (!clickedGroupSno) return;

    const isCurrentlyExpanded = row.getAttribute("data-expanded") === "true";
    const newExpandedState = !isCurrentlyExpanded;

    row.setAttribute("data-expanded", newExpandedState ? "true" : "false");

    const allRows = document.querySelectorAll("tr[data-groupsno]");
    const clickedDepth = clickedGroupSno.split(".").length;

    allRows.forEach(function (r) {
        const rowGroupSno = r.getAttribute("data-groupsno");
        if (!rowGroupSno || r === row) return;

        const isDescendant = rowGroupSno.startsWith(clickedGroupSno + ".");
        const childDepth = rowGroupSno.split(".").length;

        if (isDescendant) {
            // Collapse all descendants
            r.style.display = "none";
            r.setAttribute("data-expanded", "false");

            // If we're expanding and it's an immediate child (1 level deeper)
            if (newExpandedState && childDepth === clickedDepth + 1) {
                r.style.display = "table-row";
            }
        }
    });
}

