// JScript File
var strService="CompanyService";
var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_";
var usrctrlstr="ctrlcommunicationdetails_";


var btnSelect;
 btnsel=document.getElementById(ctrlstr+"btnsel");

//function fnBtnClick(s,e) 
//{
// if (gvwSupplierRegister.Selection.Count()>0)
//  {
//   gvwSupplierRegister.UnselectAllRowsOnPage();
//  } 
//  else 
//  {
//  gvwSupplierRegister.SelectAllRowsOnPage();
//  }
//}

function UpdateButtonText() 
{
if(gvwSupplierRegister.UnselectAllRowsOnPage())
var text="Select";
else
 var text = "UnSelect";
 btnsel.SetText(text);
}

function GetSelectionmsg()
{
var scount; 
scount=gvwSupplierRegister.GetSelectedRowCount();
if (scount==0)
{
alert("Select the Supplier to Print Supplier Selection");
return false;
}
else
return true;
}
function GetEvaluationmsg()
{
var scount; 
scount=gvwSupplierRegister.GetSelectedRowCount();
if (scount==0)
{
alert("Select the Supplier to Print Supplier Evaluation");
return false;
}
else
return true;
}

