
window.onunload = function () {
    window.opener.fnImageAssign();
}

function ConfirmationBox(ImgName) {
    var result = confirm('Are you sure you want to delete ' + ImgName + ' Details');
    if (result) {
        return true;
    }
    else {
        return false;
    }
}

window.onload = function () {

    var ImgPv = document.getElementById("IdeatecMaster_ContentPlaceHolder1_ImgPv");
    var hid_Imght = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_Imght");
    var hid_ImgWidth = document.getElementById("IdeatecMaster_ContentPlaceHolder1_hid_ImgWidth");
    if (ImgPv != null) {
        if (ImgPv.href != "") {
            hid_Imght.value = ImgPv.height;
            hid_ImgWidth.value = ImgPv.width;
        }
    }
}

function Confirmationfalse() {
}