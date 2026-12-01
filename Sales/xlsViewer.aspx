<%@ Page Language="VB" AutoEventWireup="false" CodeFile="xlsViewer.aspx.vb" Inherits="Sales_xlsViewer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
  <%--  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/handsontable@latest/dist/handsontable.full.min.css">
<script src="https://cdn.jsdelivr.net/npm/handsontable@latest/dist/handsontable.full.min.js"></script>

<div id="excelGrid" style="width:100%; height:500px;"></div>

<script>
    function loadExcelData(data) {

        const container = document.getElementById('excelGrid');

        new Handsontable(container, {
            data: data,
            rowHeaders: true,
            colHeaders: true,
            licenseKey: 'non-commercial-and-evaluation',

            // Excel-like features
            contextMenu: true,
            dropdownMenu: true,
            filters: true,
            manualColumnResize: true,
            manualRowResize: true
        });
    }--%>
<%--</script>--%>


        <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/handsontable@latest/dist/handsontable.full.min.css">
<script src="https://cdn.jsdelivr.net/npm/handsontable@latest/dist/handsontable.full.min.js"></script>
<input type="hidden" id="hdnExcelData" runat="server" />
<div id="excelContainer" style="width:98%; height:600px;overflow:auto;"></div>

<!-- Sheet Tabs -->
<div id="sheetTabs" style="margin-top:10px;"></div>

<script>
    let hot;
    let allSheets = {};
    window.onload = function () {
        var data = document.getElementById("hdnExcelData").value;

        if (data) {
            loadExcelSheets(JSON.parse(data));
        }
    };
    function loadExcelSheets(data) {
        
        allSheets = data;

        var sheetNames = Object.keys(data);

        // Create tabs
        var tabContainer = document.getElementById("sheetTabs");
        tabContainer.innerHTML = "";

        for (var i = 0; i < sheetNames.length; i++) {
            (function (sheet, index) {
                var btn = document.createElement("button");
                btn.innerText = sheet;
                btn.style.marginRight = "5px";

                btn.onclick = function (e) {
                    e.preventDefault();   // ✅ STOP postback
                    loadSheet(sheet);
                    return false;
                };

                tabContainer.appendChild(btn);

                // Load first sheet
                if (index === 0) {
                    loadSheet(sheet);
                }
            })(sheetNames[i], i);
        }
    }

    //function loadSheet(sheetName) {

    //    const container = document.getElementById('excelContainer');

    //    if (hot) {
    //        hot.destroy();
    //    }

    //    hot = new Handsontable(container, {
    //        data: allSheets[sheetName],
    //        rowHeaders: true,
    //        colHeaders: true,
    //        licenseKey: 'non-commercial-and-evaluation',

    //        // Excel-like features
    //        contextMenu: true,
    //        dropdownMenu: true,
    //        filters: true,
    //        manualColumnResize: true,
    //        manualRowResize: true
    //    });
    //}

    function loadSheet(sheetName) {

        var container = document.getElementById('excelContainer');

        var data = allSheets[sheetName];
        var plainData = data.map(row => 
         row.map(cell => (cell && typeof cell === 'object' ? cell.value : cell))
     );

        if (hot) {
            hot.destroy();
        }

        hot = new Handsontable(container, {
            data: plainData,
            rowHeaders: true,
            colHeaders: true,

            height: 'auto',   // ✅ AUTO HEIGHT (KEY FIX)
            width: '100%',

            licenseKey: 'non-commercial-and-evaluation',

           
            //cells: function (row, col) { var cellProperties = {}; var cell = data[row][col];
            //    if (cell && typeof cell === "object") 
            //    { cellProperties.renderer = function (instance, td, r, c, prop, value) 
            //    { td.innerText = cell.value || ""; if (cell.bg)
            //    { td.style.backgroundColor = "#" + cell.bg; } 
            //    if (cell.color) { td.style.color = "#" + cell.color; } return td; }; }
            //    return cellProperties; },

            contextMenu: true,
        dropdownMenu: true,
        filters: true,
        manualColumnResize: true,
        manualRowResize: true,
            
        });
    }
</script>

        <style>
#sheetTabs button {
    padding: 6px 12px;
    border: 1px solid #ccc;
    background: #f3f3f3;
    cursor: pointer;
}
#sheetTabs button:hover {
    background: #ddd;
}
</style>
    </div>
    </form>
</body>
</html>
