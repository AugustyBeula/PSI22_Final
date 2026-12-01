// JScript File

var masterctrlP = "IdeatecTransaction";
var contentholderP = "ContentPlaceHolder1";
var ctrlstrP = masterctrlP + "_" + contentholderP + "_" + "SIXTHLEVEL" + "_" + "SECONDLEVEL" + "_";
var ctrlBasestrP = masterctrlP + "_" + contentholderP + "_";
var GridctrlstrP = masterctrlP + "_" + contentholderP + "_" + "SIXTHLEVEL" + "_" + "SECONDLEVEL" + "_" + "GV_IdeaGrid_ctl01_";
var txtPPartnumber;
var txtPPartnumberID;
var txtPItemId;
var txtPQty;
var txtPuom;
var txtPuomid;
var lblMsg;
var txtPUOMScale;
var txtPItem;

function fnPGetGridElements() {    
    txtPPartnumber = document.getElementById(GridctrlstrP + "txt_PPartNumber_txtsearch");
    txtPPartnumberID = document.getElementById(GridctrlstrP + "txt_PPartNumber_id");
    txtPItem = document.getElementById(GridctrlstrP + "txt_PItem");
    txtPItemId = document.getElementById(GridctrlstrP + "txt_PItemid");
    txtPQty = document.getElementById(GridctrlstrP + "txt_Pqty");
    txtPuom = document.getElementById(GridctrlstrP + "txt_Puom");
    txtPuomid = document.getElementById(GridctrlstrP + "txt_Puomid");
    txtPUOMScale = document.getElementById(GridctrlstrP + "txt_PUOMScale");
    txt_PQuotationID = document.getElementById(GridctrlstrP + "txt_PQuotationID");
    txt_PQuotationDetailID = document.getElementById(GridctrlstrP + "txt_PQuotationDetailID");
    txt_PItemDetailID = document.getElementById(GridctrlstrP + "txt_PItemDetailID");
    txt_PVoucherID = document.getElementById(GridctrlstrP + "txt_PVoucherID");
    txt_PVoucherDetailID = document.getElementById(GridctrlstrP + "txt_PVoucherDetailID");
    txt_PItemConsolidatedID = document.getElementById(GridctrlstrP + "txt_PItemConsolidatedID");
    txt_PDelFlg = document.getElementById(GridctrlstrP + "txt_PDelFlg");
    gv_IDP = document.getElementById(ctrlstrP + "GV_IdeaGrid");
}

function fnPGridValidate() {
    
    var strerrmsg = "";

    fnPGetGridElements();
    fnGridBtnCtrl(false, ctrlstrP);

    if (txt_PItemDetailID.value == "")
        txt_PItemDetailID.value = "0";

    if (txt_PQuotationDetailID.value == "")
        txt_PQuotationDetailID.value = "0";

    if (txt_PVoucherID.value == "")
        txt_PVoucherID.value = "0";

    if (txt_PVoucherDetailID.value == "")
        txt_PVoucherDetailID.value = "0";

    if (txt_PItemConsolidatedID.value == "")
        txt_PItemConsolidatedID.value = "0";

    if (txt_PDelFlg.value == "")
        txt_PDelFlg.value = "0";

    if (trimAll(txtPPartnumberID.value) == "")
            strerrmsg += "Part Number\n";

    if (trimAll(txtPItemId.value) == "")
        strerrmsg += "Item\n";

    if (fnIsValidNumber(txtPQty.value) == false)
        txtPQty.value = "";

    if (trimAll(txtPQty.value) == "")
        strerrmsg += "Qty must be greater than zero \n";

    if (txt_Consolidate.value == "0")
        strerrmsg += "Need To Select Proper Consolidate Item In SO Item Grid";

    var AddFlag = "";
    if (txt_Consolidate.value == "1")
    {
        if ((gv_IDP != null)) {
            if (gv_IDP.rows.length > 1)
            {
                for (i = 1; i <= gv_IDP.rows.length - 1; i++) {
                    if ((gv_IDP.rows[i].cells[6].innerHTML != "&nbsp;") && (gv_IDP.rows[i].cells[5].innerHTML != "&nbsp;"))
                        if ((txt_ItemID.value == gv_IDP.rows[i].cells[6].innerHTML) && (txt_Item_DetailId_Id.value == gv_IDP.rows[i].cells[5].innerHTML))
                        {
                        }
                        else
                        {
                            AddFlag = "1";
                        }
                }
            }
            else
            {
                if (txt_PItemDetailID.value > "0")
                if ((txt_ItemID.value == txt_PItemDetailID.value) && (txt_Item_DetailId_Id.value == txt_PQuotationDetailID.value));
                else
                    AddFlag = "1";
            }

            if (AddFlag == "1")
                strerrmsg += "Need To Select Correct SO Part Number\n"
    }
    }

    if (strerrmsg != "") {

        if (fnIsValidNumber(txtPQty.value) == false)
            txtPQty.value = "";

        alert("Enter Valid Data for.\n" + strerrmsg);
        fnGridBtnCtrl(true, ctrlstrP);
        return false;
    }
    else {
        fnreplacezero(txtPQty);


        if (fnIsValidNumber(txtPQty.value) == false)
            txtPQty.value = "";
        return true;
    }
}

//function fnSelectItem(selIndex) {
//    
//    var strerrmsg = "";
//    fnPGetGridElements();
//    if (selIndex == 1) {              
//        var Itemcode = new Array();
//        var strtxt = txtPPartnumber.value;
//        Itemcode = strtxt.split(",");
//        if (Itemcode.length > 1) {
//            txtPPartnumber.value = Itemcode[0];
//                var strParam = "";
//                strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 0);
//                fnCallWS("SearchList", strParam, "GetConsolidateGetItemData", fndirectresult)
//        }
//    }
//}

function fnPSelectItem(selIndex) {
    
    fnPGetGridElements();
    if (selIndex == 1) {
        var Itemcode = new Array();
        var strtxt = txtPPartnumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txtPPartnumber.value = Itemcode[0];
            SearchList.GetConsolidateGetItemData(Itemcode[0], fnPdirectresult)
        }
    }
}

function fnPdirectresult(result) {
    
    fnPGetGridElements();
    fnElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");

    if (stritems.length != 0) {

        txtPItem.value = stritems[0];
        txtPItemId.value = stritems[1];
        txtPuom.value = stritems[2];
        txtPuomid.value = stritems[3];
        txtPUOMScale.value = stritems[4];
        txt_PItemDetailID.value = hidItemDetailID.value;
        txt_PQuotationID.value = hidQuotationID.value;
        txt_PQuotationDetailID.value = hidQuotationDetailID.value;
    }
}

//function fndirectresult(result) {
//    
//    fnPGetGridElements();
//    var stritemdet = result;
//    var stritems = stritemdet.split("^");

//    if (stritems.length != 0) {

//        txtPItem.value = stritems[0];
//        txtPItemId.value = stritems[1];
//        txtPuom.value = stritems[2];
//        txtPuomid.value = stritems[3];
//        txtPUOMScale.value = stritems[5];
//    }
//}

function fnPclearCtrl() {
    
    fnPGetGridElements();
    txtPPartnumber.value = "";
    txtPPartnumberID.value = "";
    txtPItem.value = "";
    txtPItemId.value = "0";
    txtPQty.value = "";
    txtPuom.value = "";
    txtPuomid.value = "0";
    txtPUOMScale.value = "0";
}

function fnPvalidatepartnumber(selIndex) {
    var strerrmsg = "";
    fnPGetGridElements();

    if (trimAll(txt_Date.value) == "")
        strerrmsg += "Date \n";

    if (trimAll(txt_CustomerID.value) == "")
        strerrmsg += "Customer Name\n";

    if (strerrmsg != "") {
        alert("Enter Valid Data for.\n" + strerrmsg);
        txtPPartnumber.value = "";
        return false;
    }
    else {
        if (selIndex == 1) {
            //        txt_Param=document.getElementById(Gridctrlstr+"txt_PartNumber_webfnparam");
            //        txt_Customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            //        txt_Param.value="," + txt_Customerid.value +","+ hid_id.value +",'"+txt_Date.value+"'";
            return true;
        }
    }
}

function fnGeneral() {

}

function fnCloseGrid() {
    
    fnPGetGridElements();
    fnGetGridElements();
    var strerrmsg = "";
    
    if (trimAll(txtPPartnumberID.value) == "" || trimAll(txtPPartnumberID.value) == "0") {
    }
    else {
        strerrmsg += "Update the Consolidate Item Grid Details";
    }

    if (txt_Consolidate.value == "0")
        strerrmsg += "Need To Select Proper Consolidate Item In SO Item Grid";

    if (strerrmsg != "") {
        alert(strerrmsg);
        return false;
    }
    else {
        pnlConsolidateItems.style.display = "none";
        //fnUnlock();
        $(".fullscreenfadeConsItem").fadeOut(200);
        return true;
       
    }
}

function fnPChange() {
    fnPGetGridElements();
    txtPQty.value = custRound(txtPQty.value, txtPUOMScale.value);
}