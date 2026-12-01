var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;

var cboFinYear;
var btnCarryForward;
var lblErrorMsg;

function fnElements()
{         
    cboFinYear=document.getElementById(ctrlBasestr+"cboFinYear");
    lblErrorMsg=document.getElementById(ctrlBasestr+"lblErrorMsg");
    btnCarryForward=document.getElementById(ctrlBasestr+"btnCarryForward");
    btnClear=document.getElementById(ctrlBasestr+"btnClear");
}


function fnFinvalidate()
{ 

    var strerrmsg="";
    fnElements();

    if(cboFinYear.value=="-1") 
        strerrmsg+="FinYear \n";


    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    
    btnCarryForward.style.display="none";
    btnClear.style.display="none";
    return true;


}

function fnFormatGrid()
{
}
function fnGeneral()
{
}

function fnClearlbl()
{    
    fnElements();
    lblErrorMsg.innerHtml="";
}

