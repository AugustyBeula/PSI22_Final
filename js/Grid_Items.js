// JScript File
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

var ctrlstr = masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_";
//IdeatecMaster$ContentPlaceHolder1$THIRDLEVEL$SECONDLEVEL$GridView_btnAdd

var txt_Code;
var txt_DisplayName;
var txt_Id;
function fnGetGridElements()
    {
    txt_Code=document.getElementById(Gridctrlstr+"txt_Code");
    txt_DisplayName=document.getElementById(Gridctrlstr+"txt_DisplayName");
    txt_Id=document.getElementById(Gridctrlstr+"txt_Id");
    }    
function fnGridValidate()
    {
    var strerrmsg="";   
    fnGetGridElements();
    fnGridBtnCtrl(false, ctrlstr);
    if(trimAll(txt_Code.value)=="")
        strerrmsg+="Item Code\n";
    if(trimAll(txt_DisplayName.value)=="")
        strerrmsg+="Display Name\n";
    if(strerrmsg!="")
        {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstr);
        return false;
        }
    else
        return true;
    }    


function blockSpecialChars(e) {
    
    var key = e.key;

    // Block comma, single quote, double quote
    if (key === "," || key === "'" || key === '"') {
        return false;
    }

    return true;
}

function validateInput(txt) {
    
    // Remove comma, single quote, double quote
    txt.value = txt.value.replace(/[,'""]/g, '');
}
