// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var Gridctrlstrloc=masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStroc =masterctrl +"_" + contentholder+"_" + "FIFTHLEVEL"+ "_"+"SECONDLEVEL" +"_";

        function fnAssignValOC()
        {
      
            var ddoc = document.getElementById(Gridctrlstrloc+"dd_OtherCharges");
            var ddocid = document.getElementById(Gridctrlstrloc+"txt_OtherCharges");
            var ddTax = document.getElementById(Gridctrlstrloc+"dd_Tax");
            var ddTaxID = document.getElementById(Gridctrlstrloc+"txt_Tax");
            //var txtPrecent = document.getElementById(Gridctrlstrloc+"txt_precent");
            var txtTaxPercent = document.getElementById(Gridctrlstrloc+"txt_TaxPercent");
            var chkIsvat = document.getElementById(pageCtrlBaseStr+"chkIsVat");
            var chkIsGST = document.getElementById(pageCtrlBaseStr+"chkisGST");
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
                postBackHiddenField(pageCtrlStr+"hidOtherChargeTax");
                //txtPrecent.focus();
                txt_Amount.focus();
                if(chkIsvat.checked==false && chkisGST.checked==false)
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
            var chkIsvat = document.getElementById(pageCtrlBaseStr+"chkIsVat");
            var chkIsGST = document.getElementById(pageCtrlBaseStr+"chkisGST");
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
                
                if(chkIsvat.checked==false && chkisGST.checked==false)
                {
                ddTax.disabled=true;
                ddTax.className="txtbox_bold";
                }
            }
        }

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
                //ddocid.value = ddoc.value;//OtherChgID[0];
            }
            fnTruncateDecimal(txt_Amount);
            fnreplacezero(txt_Amount)
            
            if(trimAll(txt_Description.value)=="-1") 
                strerrmsg+="Other Charge\n";
            
            if(OtherChgID[1]=="1")
            {
                if(trimAll(cbo_Tax.value)=="-1") 
                strerrmsg+="Tax\n";    
            }     

            if(fnIsValidNumber(txt_Amount.value)==false)
                txt_Amount.value="";
                
            if(parseFloat(txt_Amount.value)==0 || trimAll(txt_Amount.value)=="") 
                strerrmsg+="Amount\n";
                
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            else
                txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
                return true;
        }
        
//        function fnChangePercent()
//        {
//            fnElements();
//            var strerrmsg="";
//            txt_Amount=document.getElementById(Gridctrlstrloc+"txt_Amount");
//            var ddoc = document.getElementById(Gridctrlstrloc+"dd_OtherCharges");
//            var ddocid = document.getElementById(Gridctrlstrloc+"txt_OtherCharges");
//            //var txtPrecent = document.getElementById(Gridctrlstrloc+"txt_precent"); 
//            
//            //txtPrecent.value=custRound(txtPrecent.value,RatePrecision);  
//            
////            if(trimAll(txtPrecent.value)!="")
////            if(fn2Decimal_2(trimAll(txtPrecent.value))==false)
////                strerrmsg+="Percent Value Should be less than or equal to 99.99\n";
//            
//            if(gv_ID.rows.length<=1 || gv_ID==null )
//                strerrmsg+=("Item Grid Should be More one Row");

//            if(strerrmsg!="")
//            {
//                alert("Enter Valid Data for.\n" +strerrmsg);
//                //ddoc.value="-1"
//                //ddocid.value="0";
//                //txtPrecent.value="";
//                txt_Amount.focus();
//                //txtPrecent.focus();
//            }
//            else
//            {
//                
//                    
//                var strAmount="0";
//                for(i=1;i<=gv_ID.rows.length-2;i++)
//                {
//                   strAmount=(parseFloat(strAmount) + parseFloat(gv_ID.rows(i).cells(16).innerText));
//                }
//                txt_Amount.value=(parseFloat(strAmount)/100)*(parseFloat(txtPrecent.value));
//                txt_Amount.value=custRound(txt_Amount.value,RatePrecision);
//                
//                if(fnIsValidNumber(txt_Amount.value)==false)
//                    txt_Amount.value="";
//                    
////                txt_Amount.disabled=true;
////                txt_Amount.className="txtbox_bold";
//            }
//        }