// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var GridctrlstrlocE=masterctrl +"_" + contentholder+"_" + "SIXTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStrocE=masterctrl +"_" + contentholder+"_" + "SIXTHLEVEL"+ "_"+"SECONDLEVEL" +"_";


 
function fnAssignValOE()
{

                      var ddoc = document.getElementById(GridctrlstrlocE+"dd_OtherCharges");
                      var ddocid = document.getElementById(GridctrlstrlocE+"txt_OtherCharges");


                        if (ddoc!=null && ddocid!=null)
                        {
                           ddocid.value = ddoc.value; 
                        }
}


function fnGridValidateOtherExpenses()
            {
         
                     var strerrmsg="";
                     fnGridBtnCtrl(false, pageCtrlStrocE);
                     
                      txt_Description=document.getElementById(GridctrlstrlocE+"dd_OtherCharges");
                      txt_Amount=document.getElementById(GridctrlstrlocE+"txt_Amount");
                            

                      fnTruncateDecimal(txt_Amount);

                        fnreplacezero(txt_Amount)

                        if(fnIsValidNumber(txt_Amount.value)==false)
                        txt_Amount.value="";
                        
                        if(trimAll(txt_Description.value)=="-1") 
                         strerrmsg+="Other Expense\n";
                  
                     if(parseFloat(txt_Amount.value)==0 || trimAll(txt_Amount.value)=="") 
                       strerrmsg+="Amount\n";

                     
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, pageCtrlStrocE);
                            return false;
                        }
                    else
                        txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
                        return true;
            }

