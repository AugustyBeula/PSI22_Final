var masterctrl = "IdeatecMaster";
var contentholder = "ContentPlaceHolder1";
var ctrlstr = masterctrl + "_" + contentholder + "_";

function Logo() {
    
    var fileUpload = document.getElementById(ctrlstr+"fileupload");
    var Filesize = 50000;
    var UploadSize = fileUpload.files[0].size;

    if (UploadSize >= Filesize) {
        alert("File Size Exceeds 50 KB.");
        return false;
    }
    else {
        postBackHiddenField(ctrlstr + 'hidLogoImage');
    }
}

function fnGeneral() {

}

function RequestHandlerload() {

}