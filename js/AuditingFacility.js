//
var transactionctrl = "IdeatecTransaction";
var contentholder = "ContentPlaceHolder1";
var ctrlstr = transactionctrl + "_" + contentholder + "_";

var hid_CurrDt;
var txt_Date;
var txt_DateTo;
var cboVType;
var cboStatus;
var cboExport;
var hidFinStartDate;
var hidCurrDt1;
var hidBranchID;
var cboBranch;

function fnElements()
{
    hid_CurrDt = document.getElementById(ctrlstr + "hidCurrDt");
    txt_Date = document.getElementById(ctrlstr + "txtDateFrom");
    txt_DateTo = document.getElementById(ctrlstr + "txtDateTo");
    cboVType = document.getElementById(ctrlstr + "cboVType");
    cboStatus = document.getElementById(ctrlstr + "cboStatus");
    cboExport = document.getElementById(ctrlstr + "cboExport");
    hidFinStartDate = document.getElementById(ctrlstr + "hidFinStartDate");
    hidCurrDt1 = document.getElementById(ctrlstr + "hidCurrDt1");
    hidBranchID = document.getElementById(ctrlstr + "hidBranchID");
    cboBranch = document.getElementById(ctrlstr + "cboBranch");
    
}

function fnDatevalidate() {
    fnElements()
    strerrmsg = ""
   
    if (trimAll(cboVType.value) == "-1") {
        strerrmsg += "Select V.Type\n";
        }

    if (trimAll(txt_Date.value) != "") {
        if (fnCompareDt(txt_Date.value, hidCurrDt1.value) == 1) {
            strerrmsg += "Date From should be Less than or equal to Current Date\n";
        }
        //if (fnChkFinDate(txt_Date.value, "From ") != 1) {
        //    var strErrdt = fnChkFinDate(txt_Date.value, "From ");
        //    strerrmsg += strErrdt;
        //}
      
    }

    if (trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_DateTo.value, hidCurrDt1.value) == 1) {
            strerrmsg += "Date To should be Less than or equal to Current Date\n";
        }
        //if (fnChkFinDate(txt_DateTo.value, "To ") != 1) {
        //    var strErrdt = fnChkFinDate(txt_DateTo.value, "To ");
        //    strerrmsg += strErrdt;
        //}
    }

    if (trimAll(txt_Date.value) != "" && trimAll(txt_DateTo.value) != "") {
        if (fnCompareDt(txt_Date.value, txt_DateTo.value) == 1)
            strerrmsg += "Date From should be Less than or equal to Date To \n";
    }

    if (strerrmsg != "") {
        alert(strerrmsg);
        return false;
    }
    else

        return true;
}

function fnClear()
{
   
    fnElements();
    cboVType.value = "-1";
    cboStatus.value = "0";
    cboExport.value = "1";
    cboVType.disabled = false;
    cboStatus.disabled = false;
    cboExport.disabled = false;
    txt_Date.value = hidFinStartDate.value;
    txt_DateTo.value = hidCurrDt1.value;
    cboBranch.value = hidBranchID.value;
    cboBranch.disabled = false;
}

function OnBatchEditEndEditing(s, e) {
    //window.setTimeout(function () {
        //var price = s.batchEditApi.GetCellValue(e.visibleIndex, "Price");
    //var quantity = s.batchEditApi.GetCellValue(e.visibleIndex, "Quantity");
    
        s.batchEditApi.SetCellValue(e.visibleIndex, "AuditedBy", "", null, true);
        s.batchEditApi.SetCellValue(e.visibleIndex, "AuditedOn", "", null, true);
  //  }, 50);
}

function ReviewCheckChanged(s, e) {
    //var checked = s.GetChecked();
    //if (!checked) return;
    CIgrd_AuditingFacility.batchEditApi.SetCellValue(1, "AuditedBy", "");

}

function onValueChanged(s, e) {
    if (s.GetChecked()) {
        
        var vi = CIgrd_AuditingFacility.batchEditApi.GetRowVisibleIndices();
        //var rowcount = CIgrd_AuditingFacility.batchEditHelper.GetDataRowIndices();
        //var quantityPerUnit = grid.batchEditApi.GetCellValue(vi, "UnitsOnOrder");
        //var Udpgvw = document.getElementById(ctrlstr + "Udpgvw");

        //for (var i = 0; i < vi.length; i++) {

        CIgrd_AuditingFacility.batchEditApi.StartEdit(2, "AuditedBy");
        CIgrd_AuditingFacility.batchEditApi.SetCellValue(2, "AuditedBy", "", null, false);
        CIgrd_AuditingFacility.batchEditApi.EndEdit();

        //Udpgvw.Update();

        //}
                
    }
}

function hrefclose() {
    
}

function PostBackParentWindow() {

    __doPostBack(null, null);
}


function FromVoucher() {

        //var hidfromvoucher;
        //hidfromvoucher = document.getElementById(ctrlstr + "hidfromvoucher");
        //hidfromvoucher.value = "1"
        postBackHiddenField(ctrlstr + "hidfromvoucher");

}
