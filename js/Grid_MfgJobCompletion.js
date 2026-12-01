 var masterctrl="IdeatecTransaction";
 var contentholder="ContentPlaceHolder1";
 var ctrlstr=masterctrl +"_" + contentholder+"_" + "grdCConsumableCostGrid"+ "_"+"SECONDLEVEL" +"_";
 var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "grdCConsumableCostGrid"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
 
 var txtDescription;
 var txtValue;
 
 
 function fnGetGridElements()
 {
 txtDescription=document.getElementById(Gridctrlstr+"txt_Description");
 txtValue=document.getElementById(Gridctrlstr+"txt_Value");
 }
   
 function fnChange()
 {
 
 }
 
 
function fnGridValidate()
{
    var strerrmsg="";
    fnGetGridElements();
    fnElements();
    fnGridBtnCtrl(false, ctrlstr);
    
    var s;
    s=txtDescription.value
    if(trimAll(txtDescription.value)=="") 
        strerrmsg+="Description\n";
    
    fnreplacezero(txtValue);    
    if(trimAll(txtValue.value)=="") 
        strerrmsg+="Value\n";
        
   
        
    if(strerrmsg!="")
    {
        fnreplacezero(txtValue);
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstr);
        return false;
    }
    else
    {
        fnreplacezero(txtValue);
        
        if(fnIsValidNumber(txtValue.value)==false)
            txtValue.value="";
    
            txtValue.value=custRound(txtValue.value,RatePrecision);
        return true;
    }
}
 
 function ctrlColor()
{
    fnGetGridElements();
}

function fncolorgrid()
{
    fnGetGridElements();
}

function fnclearCtrl()
{
    fnGetGridElements();
    txtDescription.value="";
    txtValue.value="";
}