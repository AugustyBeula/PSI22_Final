// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

function fnelement()
 {
   hid_ButtunStatus=document.getElementById(pageCtrlStr+"hidButtunStatus");
 }

function buttonStatus(status)
{
 fnelement();
 hid_ButtunStatus.value=status;
}