// JScript File

var strerrmsg;
var transactionctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=transactionctrl +"_" + contentholder+"_";
var chkDetail;
var hidItem;
var tdItem;
var tdlblItm;

function fnElements()
{
 txt_Name=document.getElementById(ctrlstr+"usrctrlItem_txtsearch");
 hidItem=document.getElementById(ctrlstr+"hidItem");
 chkDetail=document.getElementById(ctrlstr+"chkDetail");
 tdItem=document.getElementById(ctrlstr+"tdItem");
 tdlblItm=document.getElementById(ctrlstr+"tdlblItm");
 
}
function fnItemSelected()
{
  fnElements();
  hidItem.value = document.getElementById(ctrlstr+"usrctrlItem_txtsearch").value;
}
function fnchkDetail()
{
 fnElements();
 if (chkDetail.checked == true)
 {
  tdlblItm.style.display="table-cell";
  tdItem.style.display="table-cell";
 }
 else
 {
  txt_Name.value="";
  hidItem.value="";
  tdlblItm.style.display="none";
  tdItem.style.display="none";
 }
}
 



