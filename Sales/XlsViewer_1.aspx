<%@ Page Language="VB" AutoEventWireup="false" CodeFile="XlsViewer_1.aspx.vb" Inherits="Sales_XlsViewer_1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
   <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/handsontable@latest/dist/handsontable.full.min.css">
<script src="https://cdn.jsdelivr.net/npm/handsontable@latest/dist/handsontable.full.min.js"></script>
        <input type="hidden" id="hdnExcelData" runat="server" />
<div id="excelContainer" style="width:98%; height:600px;overflow:auto;position:relative;"></div>
<div id="sheetTabs" style="margin-top:10px;"></div>

<script>
    let hot;
    let allSheets = {};
    let currentSheet = "";

    // LOAD DATA
    window.onload = function () {
        var data = document.getElementById("hdnExcelData").value;
        if (data) {
            loadExcelSheets(JSON.parse(data));
        }
    };

    function loadExcelSheets(data) {

        allSheets = data;

        var sheetNames = Object.keys(data);
        var tabContainer = document.getElementById("sheetTabs");
        tabContainer.innerHTML = "";

        for (var i = 0; i < sheetNames.length; i++) {

            (function (sheet, index) {

                var btn = document.createElement("button");
                btn.innerText = sheet;

                btn.onclick = function (e) {
                    e.preventDefault();
                    loadSheet(sheet);
                    return false;
                };

                tabContainer.appendChild(btn);

                if (index === 0) {
                    loadSheet(sheet);
                }

            })(sheetNames[i], i);
        }
    }

    function loadSheet(sheetName) {
        
        currentSheet = sheetName;

        const container = document.getElementById('excelContainer');

        if (hot) {
            hot.destroy();
        }

        hot = new Handsontable(container, {
            data: allSheets[sheetName].data,
            rowHeaders: true,
            colHeaders: true,
            licenseKey: 'non-commercial-and-evaluation',
            height: 'auto',   // ✅ AUTO HEIGHT (KEY FIX)
            width: '100%',
            contextMenu: true,
            dropdownMenu: true,
            filters: true,
            manualColumnResize: true,
            manualRowResize: true,

            // ✅ FIX OBJECT DISPLAY
            cells: function (row, col) {
                return {
                    renderer: function (instance, td, row, col, prop, value) {

                        Handsontable.renderers.TextRenderer.apply(this, arguments);

                        let cellData = allSheets[currentSheet].data[row]?.[col];

                        // reset styles first
                        td.style.backgroundColor = "";
                        td.style.color = "";

                        if (cellData && typeof cellData === "object") {

                            // ✅ set value properly
                            td.innerText = cellData.value ?? "";

                            // ✅ apply background color safely
                            if (cellData.bg && cellData.bg.length === 8) {
                                let hex = cellData.bg.substring(2);

                                if (hex !== "000000" && hex !== "FFFFFF") {
                                    td.style.backgroundColor = "#" + hex;
                                }
                            }

                        } else {
                            td.innerText = value ?? "";
                        }
                    }
                };
            },

            // ✅ IMAGE RENDERING
            afterRender: function () {

                var container = document.getElementById('excelContainer');

                // remove old images
                var oldImages = container.querySelectorAll(".excel-img");
                for (var i = 0; i < oldImages.length; i++) {
                    oldImages[i].parentNode.removeChild(oldImages[i]);
                }

                requestAnimationFrame(function () {

                    var images = allSheets[currentSheet].images || [];

                    for (var i = 0; i < images.length; i++) {

                        var imgData = images[i];

                        var cell = hot.getCell(imgData.row, imgData.col);
                        if (!cell) continue;

                        var img = document.createElement("img");
                        img.src = "data:image/png;base64," + imgData.base64;
                        img.className = "excel-img";

                        // ✅ ES5-safe positioning
                        img.style.position = "absolute";
                        img.style.top = cell.offsetTop + "px";
                        img.style.left = cell.offsetLeft + "px";
                        img.style.width = cell.offsetWidth + "px";
                        img.style.height = cell.offsetHeight + "px";

                        container.appendChild(img);
                    }

                });
            }});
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

#excelContainer {
    position: relative;   /* MUST */
}

.excel-img {
    position: absolute;
    z-index: 10;
    pointer-events: none;
}
</style>

    </div>
    </form>
</body>
</html>
