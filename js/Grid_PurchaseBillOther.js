// JScript File
var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
var Gridctrlstrloc=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStroc =masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL" +"_";



function fnGridValidateOtherCharges()
            {
                     var strerrmsg="";
                     
                      txt_Description=document.getElementById(Gridctrlstrloc+"dd_OtherCharges");
                      txt_Amount=document.getElementById(Gridctrlstrloc+"txt_Amount");
                       
                      cbo_Tax=document.getElementById(Gridctrlstrloc+"dd_Tax");       
                      var ddoc = document.getElementById(Gridctrlstrloc+"dd_OtherCharges");   
                      var ddocid = document.getElementById(Gridctrlstrloc+"txt_OtherCharges");     
                      
                      if (ddoc!=null && ddocid!=null)
                      {
                          var OtherChgID = new Array();
                          var strSplit=ddoc.value;
                          OtherChgID = strSplit.split("/");
                      }          

                      fnTruncateDecimal(txt_Amount);

                        fnreplacezero(txt_Amount)

                        if(fnIsValidNumber(txt_Amount.value)==false)
                        txt_Amount.value="";
                        
                        if(trimAll(txt_Description.value)=="-1") 
                         strerrmsg+="Other Charge\n";
                  
                        if(parseFloat(txt_Amount.value)==0 || trimAll(txt_Amount.value)=="") 
                           strerrmsg+="Amount\n";
                         
                        if(OtherChgID[1]=="1")
                          {
                             if(trimAll(cbo_Tax.value)=="-1") 
                             strerrmsg+="Tax\n";    
                          }    
                     
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
                        return true;
            }
            
            
//function fnAssignVaTax()
//        {       
//            var ddTax = document.getElementById(Gridctrlstrloc+"dd_Tax");
//            var ddTaxID = document.getElementById(Gridctrlstrloc+"txt_Tax");
//            var txtTaxPercent = document.getElementById(Gridctrlstrloc+"txt_TaxPercent");
//            var chkIsvat = document.getElementById(PagectrlBasestr+"chkIsVat");
//            var chkIsGST = document.getElementById(PagectrlBasestr+"chkGST");
//            if (ddTax!=null && ddTaxID!=null)
//            {
//                var OtherChgTaxID = new Array();
//                var strTaxSplit=ddTax.value;
//                if(ddTax.value!="-1")
//                {
//                OtherChgTaxID = strTaxSplit.split("/");
//                ddTaxID.value = ddTax.value;//OtherChgTaxID[0];
//                txtTaxPercent.value=OtherChgTaxID[1];
//                }
//                else
//                {
//                ddTaxID.value = ddTax.value + "/" + 0;
//                txtTaxPercent.value=0;
//                }
//                
//                if(chkIsvat.checked==false)
//                {
//                ddTax.disabled=true;
//                ddTax.className="txtbox_bold";
//                }
//            }
//        }
        
//function fnAssignValOC()
//        {      
//            var ddoc = document.getElementById(Gridctrlstrloc+"dd_OtherCharges");
//            var ddocid = document.getElementById(Gridctrlstrloc+"txt_OtherCharges");
//            var ddTax = document.getElementById(Gridctrlstrloc+"dd_Tax");
//            var ddTaxID = document.getElementById(Gridctrlstrloc+"txt_Tax");
//            var txtTaxPercent = document.getElementById(Gridctrlstrloc+"txt_TaxPercent");
//            var chkIsvat = document.getElementById(PagectrlBasestr+"chkIsVat");
//            var txt_Amount=document.getElementById(Gridctrlstrloc+"txt_Amount");
//            var chkIsGST=document.getElementById(PagectrlBasestr+"chkGST"); 
//            

//            txt_Amount.value="";
//            ddTax.value="-1";
//            ddTaxID.value="-1";
//            txtTaxPercent.value="0";
//            if (ddoc!=null && ddocid!=null)
//            {
//                var OtherChgID = new Array();
//                var strSplit=ddoc.value;
//                OtherChgID = strSplit.split("/");
//                ddocid.value = ddoc.value;//OtherChgID[0];
//            }
//            if(OtherChgID[1]=="1")
//            {
//            postBackHiddenField(PagectrlBasestr+"hidOtherChargeTax");
//            if(chkIsvat.checked==false && chkIsGST.checked==false)
//            {
//            fnAssignVaTax();
//            ddTax.disabled=true;
//            ddTax.className="txtbox_bold";
//            }
//            else
//            {
//            ddTax.disabled=false;
//            ddTax.className="txtbox";
//            }
//            }
//            else
//            {
//                ddTax.value="-1";
//                ddTaxID.value = "-1";
//                txtTaxPercent.value=0;
//                ddTax.disabled=true;
//                ddTax.className="txtbox_bold";
//            }
//        }            

 function fnAssignValOC()
        {
         
            var ddoc = document.getElementById(Gridctrlstrloc+"dd_OtherCharges");
            var ddocid = document.getElementById(Gridctrlstrloc+"txt_OtherCharges");
            var ddTax = document.getElementById(Gridctrlstrloc+"dd_Tax");
            var ddTaxID = document.getElementById(Gridctrlstrloc+"txt_Tax");
            //var txtPrecent = document.getElementById(Gridctrlstrloc+"txt_precent");
            var txtTaxPercent = document.getElementById(Gridctrlstrloc+"txt_TaxPercent");
            var chkIsvat = document.getElementById(PagectrlBasestr+"chkIsVat");
            var chkIsGST = document.getElementById(PagectrlBasestr + "chkGST"); 
            var txt_Amount=document.getElementById(Gridctrlstrloc+"txt_Amount");
            //txtPrecent.value="";
            txt_Amount.value="";
            ddTax.value="-1";
            ddTaxID.value="-1";
            txtTaxPercent.value="0";
            if (ddoc!=null && ddocid!=null)
            {
                var OtherChgID = new Array();
                var strSplit=ddoc.value;
                OtherChgID = strSplit.split("/");
                ddocid.value = ddoc.value;//OtherChgID[0];
            }
            if(OtherChgID[1]=="1")
            {
                //txtPrecent.disabled=false;
                //txtPrecent.className="txtbox";
                postBackHiddenField(PagectrlBasestr+"hidOtherChargeTax");
                //txtPrecent.focus();
                txt_Amount.focus();
                if(chkIsvat.checked==false && chkIsGST.checked==false)
                {
                    fnAssignVaTax();
                    ddTax.disabled=true;
                    ddTax.className="txtbox_bold";
                }
                else
                {
                    ddTax.disabled=false;
                    ddTax.className="txtbox";
                }
                //txtPrecent.focus();
                txt_Amount.focus();
            }
            else
            {
                ddoc.focus();
                ddTax.value="-1";
                ddTaxID.value = "-1";
                txtTaxPercent.value=0;
                ddTax.disabled=true;
                //txtPrecent.disabled=true;
                ddTax.className="txtbox_bold";
                //txtPrecent.className="txtbox_bold";
                ddoc.focus();
            }
            
        }
        
        function fnAssignVaTax()
        {
            var ddTax = document.getElementById(Gridctrlstrloc+"dd_Tax");
            var ddTaxID = document.getElementById(Gridctrlstrloc+"txt_Tax");
            var txtTaxPercent = document.getElementById(Gridctrlstrloc+"txt_TaxPercent");
            var chkIsvat = document.getElementById(PagectrlBasestr+"chkIsVat");
            var chkIsGST = document.getElementById(PagectrlBasestr + "chkGST"); 
            if (ddTax!=null && ddTaxID!=null)
            {
                var OtherChgTaxID = new Array();
                var strTaxSplit=ddTax.value;
                if(ddTax.value!="-1")
                {
                OtherChgTaxID = strTaxSplit.split("/");
                ddTaxID.value = ddTax.value;//OtherChgTaxID[0];
                txtTaxPercent.value=OtherChgTaxID[1];
                }
                else
                {
                ddTaxID.value = ddTax.value + "/" + 0;
                txtTaxPercent.value=0;
                }
                
                if(chkIsvat.checked==false && chkIsGST.checked==false)
                {
                ddTax.disabled=true;
                ddTax.className="txtbox_bold";
                }
            }
        }
