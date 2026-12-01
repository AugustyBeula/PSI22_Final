// JScript File
var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
var Gridctrlstrl=masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStrLabour =masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL" +"_";

 function fnTruncateDecimal2(textbox)
  {
  
    if (textbox.value!="")
    {
        var fx = parseFloat(textbox.value)
        //textbox.value= fx.toFixed(2);
    }
    else
    {
        textbox.value="0.00"
    }
       
    }  


function fnchangelc()
{


    hidservicetaxpercent=document.getElementById(pageCtrlBaseStr+"hidservicetaxpercent");
    
    var txt_Description=document.getElementById(Gridctrlstrl+"txt_Description");
    var txt_FAmount=document.getElementById(Gridctrlstrl+"txt_FAmount");
    var txt_LAmount=document.getElementById(Gridctrlstrl+"txt_LAmount");
    var txt_TAmount=document.getElementById(Gridctrlstrl+"txt_TAmount");
    var txt_Amount=document.getElementById(Gridctrlstrl+"txt_Amount");
    
    fnTruncateDecimal2(txt_TAmount);
fnTruncateDecimal2(txt_LAmount);
fnTruncateDecimal2(txt_FAmount);
fnTruncateDecimal2(txt_Amount);

    if(hidservicetaxpercent.value=="")
    {
        hidservicetaxpercent.value=0;
    }
   
    txt_LAmount.value= parseFloat(txt_FAmount.value) / (1 + (parseFloat(hidservicetaxpercent.value)/100))
    
    txt_TAmount.value = parseFloat(txt_FAmount.value) - parseFloat(txt_LAmount.value)
    
    txt_Amount.value = parseFloat(txt_TAmount.value) + parseFloat(txt_LAmount.value)

fnTruncateDecimal2(txt_TAmount);
fnTruncateDecimal2(txt_LAmount);
fnTruncateDecimal2(txt_FAmount);
fnTruncateDecimal2(txt_Amount);
}

function fnGridValidateLabour()
            {
         
                     var strerrmsg="";
                     
                      txt_Description=document.getElementById(Gridctrlstrl+"txt_Description");
                      txt_Amount=document.getElementById(Gridctrlstrl+"txt_FAmount");

                  
                     if(parseFloat(txt_Amount.value)==0 || trimAll(txt_Amount.value)=="") 
                       strerrmsg+="Amount\n";

                     if(trimAll(txt_Description.value)=="") 
                         strerrmsg+="Description\n";
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }