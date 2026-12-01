var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;

var cboFinYear;
var btnCarryForward;
var lblErrorMsg;
var chkBranch;
var lblBranch;
var cboBranch;

function fnElements()
{         
    cboFinYear=document.getElementById(ctrlBasestr+"cboFinYear");
    lblErrorMsg=document.getElementById(ctrlBasestr+"lblErrorMsg");
    btnCarryForward=document.getElementById(ctrlBasestr+"btnCarryForward");
    btnClear=document.getElementById(ctrlBasestr+"btnClear");
    chkBranch=document.getElementById(ctrlBasestr+"chkBranch");
    lblBranch=document.getElementById(ctrlBasestr+"lblBranch");
    cboBranch=document.getElementById(ctrlBasestr+"cboBranch");
}


function fnFinvalidate()
{ 
    var strerrmsg="";
    fnElements();

    if(cboFinYear.value=="-1") 
        strerrmsg+="FinYear \n";

    if(chkBranch.checked==true)
    if(cboBranch.value =="-1")
       strerrmsg+="Branch \n";
       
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

function fn_ChkBranch()
{
fnElements();
if(chkBranch.checked==true)
{
lblBranch.style.display ="table-cell";
cboBranch.style.display ="table-cell";
}
else
{
lblBranch.style.display ="none";
cboBranch.style.display ="none";
}

}

