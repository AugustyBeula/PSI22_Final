//// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

    var txt_Currency;
    var txt_CurrencyID;
    var txt_LExchangeRate;
    var txt_LExchangeDate;
    var txt_NExchangeRate;
    var txt_ExchangeRateID;
    var txt_Currency_ID;
    var txt_DelFlg;
    

            function fnGetGridElements()
            {
                txt_Currency=document.getElementById(Gridctrlstr+"txt_Currency_txtsearch");
                txt_CurrencyID=document.getElementById(Gridctrlstr+"txt_Currency_id");
                txt_Currency_ID=document.getElementById(Gridctrlstr+"txt_CurrencyID");
                txt_LExchangeRate=document.getElementById(Gridctrlstr+"txt_LExchangeRate");
                txt_LExchangeDate=document.getElementById(Gridctrlstr+"txt_LExchangeDate");
                txt_NExchangeRate=document.getElementById(Gridctrlstr+"txt_NExchangeRate");
                txt_ExchangeRateID=document.getElementById(Gridctrlstr+"txt_ExchangeRateID");
                txt_DelFlg=document.getElementById(Gridctrlstr+"txt_DelFlg");
                txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
            }
          
 
            function fnGridValidate()
            {

                var strerrmsg="";
                fnGetGridElements();
                fnElements();
                
                if(trimAll(txtDate.value)=="")
                    strerrmsg+="Date \n";
                
                if(trimAll(txt_CurrencyID.value)=="")
                    strerrmsg+="Currency Name \n";
                    
                if(trimAll(txt_NExchangeRate.value)=="")
                    strerrmsg+="New Exchange Rate \n";
                        
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    return true;
            }
        
            function fnChange()
            {
                var strerrmsg="";
                fnGetGridElements();
                fnreplacezero(txt_NExchangeRate);
                if(fnIsValidNumber(txt_NExchangeRate.value)==false)
                    txt_NExchangeRate.value="";
                
            }
        
     
            function fnSelectItem(selIndex)
            {
                var strerrmsg="";
                fnElements();
                fnGetGridElements();
                txt_ChangeIndex.value=selIndex;

                    if(trimAll(txtDate.value)=="")
                        strerrmsg+="Date \n";
                    
                    if(trimAll(txt_Currency.value)=="")
                        strerrmsg+= "Currency Name \n";

                    if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        txt_Currency.value="";
                        return false;
                    }

                    var Currency = new Array();
                    var strtxt=txt_Currency.value;
                    Currency = strtxt.split(",");
                    txt_Currency.value = Currency[0];                            
                    var strParam="";
                    strParam =fnconcat("Currency" , OleDbTypeVarChar  ,Currency[0],1);
                    strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txtDate.value,0);
                    fnCallWS("ExchangeRateService",strParam,"GetExchangeData",fndirectresult)
              

            }

            function fnTruncateDecimal(textbox)
            {
                if (textbox.value!="")
                {
                    var fx = parseFloat(textbox.value)
                    textbox.value= fx.toFixed(2);
                }
                else
                {
                    textbox.value="0.00"
                }
            }  

            function fnreplacezero(textbox)   
            {
                if ( parseFloat(textbox.value)==0)
                    textbox.value=""
            }

            function fndirectresult(result)
            {

                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");

                if (stritems.length !=0)
                {
                    fnTruncateDecimal(txt_LExchangeRate);
                   

                    txt_Currency_ID.value = stritems[1];
                    txt_LExchangeRate.value = stritems[2];
                    txt_LExchangeDate.value = stritems[3];
                    txt_ExchangeRateID.value = stritems[4];
                    
//                    fnTruncateDecimal(txt_LExchangeRate);
                    fnreplacezero(txt_NExchangeRate);
                }
            }

            function fnclearCtrl()
            {
                fnGetGridElements();
                txt_Currency.value="";
                txt_CurrencyID.value="0";
                txt_Currency_ID.value="0";
                txt_LExchangeRate.value="";
                txt_LExchangeDate.value="";
                txt_NExchangeRate.value="";
                txt_ExchangeRateID.value="0";
            }

            function fnvalidatepartnumber()
            {

            }