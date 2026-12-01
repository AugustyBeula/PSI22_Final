// JScript File
var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
var Gridctrlstrloc=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStroc =masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL" +"_";


 
function fnAssignValOC()
{

                      var ddoc = document.getElementById(Gridctrlstrloc+"dd_OtherCharges");
                      var ddocid = document.getElementById(Gridctrlstrloc+"txt_OtherCharges");


                        if (ddoc!=null && ddocid!=null)
                        {
                           ddocid.value = ddoc.value; 
                        }
}


function fnGridValidateOtherCharges()
            {       
                     var strerrmsg="";                    
                     
                     fnGridBtnCtrl(false, pageCtrlStroc);                     
                     
                      txt_Description=document.getElementById(Gridctrlstrloc+"dd_OtherCharges");
                      txt_Amount=document.getElementById(Gridctrlstrloc+"txt_Amount");
                            

                      fnTruncateDecimal(txt_Amount);

                        fnreplacezero(txt_Amount)

                        if(fnIsValidNumber(txt_Amount.value)==false)
                        txt_Amount.value="";
                        
                        if(trimAll(txt_Description.value)=="-1") 
                         strerrmsg+="Other Charge\n";
                  
                     if(parseFloat(txt_Amount.value)==0 || trimAll(txt_Amount.value)=="") 
                       strerrmsg+="Amount\n";

                     
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, pageCtrlStroc);
                            return false;
                        }
                    else
                        txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
                        return true;
            }