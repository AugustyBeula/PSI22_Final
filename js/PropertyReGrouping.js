// JScript File
var strService="PropertyReGroupingService";
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";

var cbo_PropertyGroups;
var lst_Items;
var lst_SelectedItems;
var hiddelid; 
var hidaddid; 
var btn_Left;
var btn_Right;
var usrctrlstr  =ctrlstr + "_" +"AMDVC"; 
var cboProperty;

function fnservice()
{
    return strService;
}

function fnElements()
{
    cbo_PropertyGroups = document.getElementById(ctrlstr+"cboPropertyGroups");
    cboProperty = document.getElementById(ctrlstr+"cboProperty");
    cboPropertyValueFilter = document.getElementById(ctrlstr+"cboPropertyValueFilter");
    cboPropertyValue = document.getElementById(ctrlstr+"cboPropertyValue");
    lst_Items = document.getElementById(ctrlstr+"lstItems");
    lst_SelectedItems = document.getElementById(ctrlstr+"lstSelectedItems");
    btn_Left = document.getElementById(ctrlstr+"btnLeft");
    btn_Right = document.getElementById(ctrlstr+"btnRight");
    txtItem = document.getElementById(ctrlstr+"txtItem");
}

function fnvalidate()
{
    var strerrmsg="";
    fnElements();

    if(cbo_PropertyGroups.value=="-1")
        strerrmsg+="PropertyGroup\n";

    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
}


function CallWebMethod(methodType)
{

    var lblMsg=document.getElementById("lblMsg");
    lblMsg.innerText ="";

    var stractive=true;
    var strinactive=false;

    fnElements();

    var strparam=""

    switch(methodType)
    {

        case "insert":

            return strparam;
            break;

        case "update":

//            strparam=fnconcat("UserGroupID" , OleDbTypeInteger  , cbo_AvailableGroups.value,1);
//            strparam += fnconcat("ExecutiveID" , OleDbTypeInteger , hidaddid.value,1);
//            strparam += fnconcat("UserGroupExecutiveID" , OleDbTypeInteger , hiddelid.value,0);
//            return strparam;
//            break;

        case "delete":

            //                              strparam = fnconcat("UserGroupID" , OleDbTypeInteger , hidid.value,0);
            return strparam;
            break;

        case "Search":

            //                                  return "../Search.aspx?tgnm=sr_UserGroup";
            break;
    }

}


function fnInsert(result)
{ 
    var lblMsg=document.getElementById("lblMsg");
    fnDisErr("Property value", result, "Insertion", "Inserted" ,lblMsg );
}

function fnUpdate(result)
{
    var lblMsg=document.getElementById("lblMsg");
    fnDisErr("Property value", result, "Updation", "Updated",lblMsg  );
}

function fnDelete(result)
{
    var lblMsg=document.getElementById("lblMsg");
    fnDelDisErr("Property value", result, "Deletion", "Deleted",lblMsg  );
}


function fnclear()
{

    fnElements();

    if(cbo_AvailableGroups.value!="-1")
    {
        lst_SelectedItems.style.display="none";
        lst_Items.style.display="none";
        lbl_Items.style.display="none";
        lbl_SelectedItems.style.display="none";
        var divimgbtn=document.getElementById("imgbtn");
        divimgbtn.style.display="none";
    }

    cbo_PropertyGroups.value="-1";
    cbo_PropertyGroups.focus();

//    var divaadd=document.getElementById("divadd");
//    divaadd.style.display="none";
//    var divamod=document.getElementById("divmoddel");
//    divamod.style.display="table-cell";
}

function fnFormatGrid()
{

}

function fnGeneral()
{

}
function bntLoad_Click()
{
 var strErr;
 strErr = "";
 
 fnElements();
  
  if (cbo_PropertyGroups.value == "-1" )
  {
    strErr += "\nProperty Group";
  }

  if (cboProperty.value == "-1" )
  {
    strErr += "\nProperty";
  }

 if (cboPropertyValueFilter.value == "-1" )
  {
    strErr += "\nProperty Value";
  }   
  
  if (strErr != "")
  {
   alert("Enter valid data for " + strErr);
   return false;
  }
  else
    return true;
}

function btnUpdate_Click()
{
  var strErr;
  strErr = "";

  fnElements();
  
   if (cbo_PropertyGroups.value == "-1" )
  {
    strErr = "\nProperty Group";
  }
  
   if (cboProperty.value == "-1" )
  {
    strErr += "\nProperty";
  }
  
   if (cboPropertyValueFilter.value == "-1" )
  {
    strErr += "\nProperty Value";
  }   
  
  if (lst_SelectedItems.options.length ==0)
  {
    strErr += "\nSelected Items";
  }
  
  if (cboPropertyValue.value=="-1")
  {
    strErr += "\nNew Property Value";
  }

  if (cboPropertyValue.value == cboPropertyValueFilter.value)
  {
    strErr += "\nNew property value should be different from old property value";
  }
  
  if (strErr != "")
  {
   alert("Enter valid data for " + strErr);
   return false;
  }
  else
    return true;
}

function fnSetBackgroundColour()
{
 fnElements();
 cboPropertyValueFilter.style.backgroundColor = "#E2D4FA";
 lst_Items.style.backgroundColor = "#E2D4FA";
 lst_SelectedItems.style.backgroundColor = "#E4FAD4";
 cboPropertyValue.style.backgroundColor = "#E4FAD4";
}

function fnbtnLeft_Click()
{
  fnElements(); 
  
  var optsLength = lst_Items.options.length;
  var bolStatus = false;
  
  for(var i=0;i<optsLength;i++)
  {
    if(lst_Items.options[i].selected == true)
    {
       return true;
       break;
    }
  }
   
    alert("Select the item in Items List");
    return false;
}


function fnbtnRight_Click()
{
  fnElements(); 
  
  var optsLength = lst_SelectedItems.options.length;
  var bolStatus = false;
  
  for(var i=0;i<optsLength;i++)
  {
    if(lst_SelectedItems.options[i].selected == true)
    {
       return true;
       break;
    }
  }
   
    alert("Select the item in Selected Items List");
    return false;
}

function fnItem()
{
postBackHiddenField(ctrlBasestr+"hidItem");
}