// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";

var cbo_AttributeGroups;
var lst_Items;
var lst_SelectedItems;
var hiddelid; 
var hidaddid; 
var btn_Left;
var btn_Right;
var usrctrlstr  =ctrlstr + "_" +"AMDVC"; 
var cboAttribute;
var cboAttributeValueFilter;
var cboAttributeValue;

var cboProperty;
var cboPropertyValueFilter;
var cboPropertyGroups;

function fnElements()
{
    cbo_AttributeGroups = document.getElementById(ctrlstr+"cboAttributeGroups");
    cboAttribute = document.getElementById(ctrlstr+"cboAttribute");
    cboAttributeValueFilter = document.getElementById(ctrlstr+"cboAttributeValueFilter");
    cboAttributeValue = document.getElementById(ctrlstr+"cboAttributeValue");
    lst_Items = document.getElementById(ctrlstr+"lstItems");
    lst_SelectedItems = document.getElementById(ctrlstr+"lstSelectedItems");
    btn_Left = document.getElementById(ctrlstr+"btnLeft");
    btn_Right = document.getElementById(ctrlstr+"btnRight");
    
    cboProperty = document.getElementById(ctrlstr+"cboProperty");
    cboPropertyValueFilter = document.getElementById(ctrlstr+"cboPropertyValueFilter");
    cboPropertyGroups = document.getElementById(ctrlstr+"cboPropertyGroups");
}


function bntLoad_Click()
{
    var strErr;
    strErr = "";

    fnElements();

    if (cbo_AttributeGroups.value == "-1" )
    {
        strErr += "\nAttribute Group";
    }

    if (cboAttribute.value == "-1" )
    {
        strErr += "\nAttribute";
    }

    if (cboAttributeValueFilter.value == "-1" )
    {
        strErr += "\nAttribute Value";
    }
    
    
    if (cboPropertyGroups.value == "-1" )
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
  if (lst_SelectedItems.options.length ==0)
  {
    strErr += "\nSelected Items";
  }
  
  if (cboAttributeValue.value=="-1")
  {
    strErr += "\nNew Attribute Value";
  }
  
  if (cboAttributeValue.value == cboAttributeValueFilter.value)
  {
    strErr += "\nNew Attribute value should be different from old Attribute value";
  }
  
  if (strErr != "")
  {
   alert("Enter valid data for " + strErr);
   return false;
  }
  else
    return true;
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

function fnSetBackgroundColour()
{
 fnElements();
 cboAttributeValueFilter.style.backgroundColor = "#E2D4FA";
 lst_Items.style.backgroundColor = "#E2D4FA";
 lst_SelectedItems.style.backgroundColor = "#E4FAD4";
 cboAttributeValue.style.backgroundColor = "#E4FAD4";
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

    cbo_AttributeGroups.value="-1";
    cbo_AttributeGroups.focus();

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