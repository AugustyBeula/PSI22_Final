// JScript File
var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
var Gridctrlstrl=masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL" +"_" +"SECONDLEVEL" +"_";
function fnchangelc()
{
    
    
    var txt_Description=document.getElementById(Gridctrlstrl+"txt_Description");
    var txt_Amount=document.getElementById(Gridctrlstrl+"txt_Amount");
   if(parseFloat(txt_Amount.value)>0)
   txt_Amount.value=custRound(txt_Amount.value,RatePrecision);     

}

function fnGridValidateLabour()
            {
         
                     var strerrmsg="";
                     fnGridBtnCtrl(false, ctrlstrgrid);
                     
                      txt_Description=document.getElementById(Gridctrlstrl+"txt_Description");
                      txt_Amount=document.getElementById(Gridctrlstrl+"txt_Amount");

                  
                     if(parseFloat(txt_Amount.value)==0 || trimAll(txt_Amount.value)=="") 
                       strerrmsg+="Amount\n";

                     if(trimAll(txt_Description.value)=="") 
                         strerrmsg+="Description\n";
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstrgrid);
                            return false;
                        }
                    else
                        return true;
            }