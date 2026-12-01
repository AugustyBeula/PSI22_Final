// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var Gridctrlstrl=masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlStrLabour =masterctrl +"_" + contentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL" +"_";

        function fnchangelc()
        {
          
            hidservicetaxpercent=document.getElementById(pageCtrlBaseStr+"hidservicetaxpercent");
            hidswacchtaxpercent=document.getElementById(pageCtrlBaseStr+"hidswacchtaxpercent");
            hidKrishitaxPercent=document.getElementById(pageCtrlBaseStr+"hidKrishitaxPercent");
            var txt_Description=document.getElementById(Gridctrlstrl+"txt_Description");
            var txt_FAmount=document.getElementById(Gridctrlstrl+"txt_FAmount");
            var txt_LAmount=document.getElementById(Gridctrlstrl+"txt_LAmount");
            var txt_TAmount=document.getElementById(Gridctrlstrl+"txt_TAmount");
            var txt_Amount=document.getElementById(Gridctrlstrl+"txt_Amount");
            var txt_TAmtPer=document.getElementById(Gridctrlstrl+"txt_TAmountPer");
            var txt_SBAmount=document.getElementById(Gridctrlstrl+"txt_SBAmount");
            var txt_SBAmountPer=document.getElementById(Gridctrlstrl+"txt_SBAmountPer");
            var txt_KKAmount=document.getElementById(Gridctrlstrl+"txt_KKAmount");
            var txt_KKAmountPer=document.getElementById(Gridctrlstrl+"txt_KKAmountPer");
            fnTruncateDecimal(txt_TAmount);
            fnTruncateDecimal(txt_LAmount);
            fnTruncateDecimal(txt_FAmount);
            fnTruncateDecimal(txt_Amount);
            fnTruncateDecimal(txt_TAmtPer);
            fnTruncateDecimal(txt_SBAmount);
            fnTruncateDecimal(txt_SBAmountPer);
            fnTruncateDecimal(txt_KKAmount);
            fnTruncateDecimal(txt_KKAmountPer);
            
            if(hidservicetaxpercent.value=="")
            {
                hidservicetaxpercent.value=0;
            }
            
             if(hidswacchtaxpercent.value=="")
            {
                hidswacchtaxpercent.value=0;
            }
             if(hidKrishitaxPercent.value=="")
            {
                hidKrishitaxPercent.value=0;
            }
            
            txt_TAmtPer.value= Number( hidservicetaxpercent.value);
            txt_SBAmountPer.value=Number( hidswacchtaxpercent.value);
            txt_KKAmountPer.value=Number( hidKrishitaxPercent.value);
            txt_LAmount.value= parseFloat(txt_FAmount.value) / (1 + ((parseFloat(Number( hidservicetaxpercent.value) + Number( hidswacchtaxpercent.value)+ Number( hidKrishitaxPercent.value))/100)))
            txt_TAmount.value = (parseFloat(txt_LAmount.value) * parseFloat(Number( hidservicetaxpercent.value))) / 100
            txt_SBAmount.value=(parseFloat(txt_LAmount.value) * parseFloat(Number( hidswacchtaxpercent.value)))/100
            txt_KKAmount.value=(parseFloat(txt_LAmount.value) * parseFloat(Number( hidKrishitaxPercent.value)))/100
            txt_Amount.value = parseFloat(txt_TAmount.value) + parseFloat(txt_LAmount.value) + parseFloat(txt_SBAmount.value)+parseFloat(txt_KKAmount.value)
            
        
            fnTruncateDecimal(txt_TAmount);
            fnTruncateDecimal(txt_LAmount);
            fnTruncateDecimal(txt_FAmount);
            fnTruncateDecimal(txt_Amount);
            fnTruncateDecimal(txt_TAmtPer);
            fnTruncateDecimal(txt_SBAmount);
            fnTruncateDecimal(txt_SBAmountPer);
            fnTruncateDecimal(txt_KKAmount);
            fnTruncateDecimal(txt_KKAmountPer);
            //fnreplacezero(txt_TAmount)
            fnreplacezero(txt_LAmount)
            fnreplacezero(txt_FAmount)
            fnreplacezero(txt_Amount)
            //fnreplacezero(txt_TAmtPer);
             if(hidservicetaxpercent.value!=0)
             {
             fnreplacezero(txt_TAmount);
             fnreplacezero(txt_TAmtPer);
             }

            if (hidswacchtaxpercent.value != 0)
            {
            fnreplacezero(txt_SBAmount)
            fnreplacezero(txt_SBAmountPer);
            }
             if (hidKrishitaxPercent.value != 0)
            {
            fnreplacezero(txt_KKAmount)
            fnreplacezero(txt_KKAmountPer);
            }
        }

        function fnGridValidateLabour()
        {
            var strerrmsg="";
            fnGridBtnCtrl(false, pageCtrlStrLabour);
            //Ideatec 29-Jul-2008 Nathan
            if(fnRestrictSplChars()==false)
                return false;
            //Ideatec 29-Jul-2008 Nathan
            
            txt_Description=document.getElementById(Gridctrlstrl+"txt_Description");
            txt_Amount=document.getElementById(Gridctrlstrl+"txt_FAmount");
            
            if(parseFloat(txt_Amount.value)==0 || trimAll(txt_Amount.value)=="") 
                strerrmsg+="Fixed Amount\n";
                
            if(trimAll(txt_Description.value)=="") 
                strerrmsg+="Description\n";
                
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                fnGridBtnCtrl(true, pageCtrlStrLabour);
                return false;
            }
            else
                return true;
        }