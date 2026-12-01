
var Destinationmasterctrl="IdeatecTransaction";
var Destinationcontentholder="ContentPlaceHolder1";
var Destinationctrlstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" + "FOURTHLEVEL" +"_" +"SECONDLEVEL" +"_";
var DestinationctrlBasestr=Destinationmasterctrl +"_" + Destinationcontentholder+ "_" ;
var DestinationctrlSecondstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" +"FOURTHLEVEL" +"_" ;
var DestinationGridctrlstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     



    var txt_Ledger;
    var txt_LedgerID;
    var txt_FA_LedgerID;
    var txt_FA_LedgerType;
    var txt_LAIE;
    
            function fnGetDestinationGridElements()
            {
                txt_Ledger=document.getElementById(DestinationGridctrlstr+"txt_Ledger_txtsearch");
                txt_LedgerID=document.getElementById(DestinationGridctrlstr+"txt_Ledger_id");
                txt_FA_LedgerID=document.getElementById(DestinationGridctrlstr+"txt_FA_LedgerID");
                txt_FA_LedgerType=document.getElementById(DestinationGridctrlstr+"txt_FA_LedgerType");
                txt_LAIE=document.getElementById(DestinationGridctrlstr+"txt_LAIE");
            }
 
            function fnDestinationGridValidate()
            {

                var strerrmsg="";
                fnGetDestinationGridElements();
                fnGridBtnCtrl(false, Destinationctrlstr);
                    
                if(trimAll(txt_LedgerID.value)=="")
                    strerrmsg+="Ledger \n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for \n" +strerrmsg);
                    fnGridBtnCtrl(true, Destinationctrlstr);
                    return false;
                }
                else
                    return true;
            }
        
            function fnDestinationChange(flag)
            {
            
            }
        
            function fnDestinationSelectItem(selIndex)
            {
                
                
                var strerrmsg="";
                fnGetDestinationGridElements();
                if(selIndex==1)
                {

                    if(trimAll(txt_LedgerID.value)=="")
                        strerrmsg += "Ledger \n";

                    if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        txt_Ledger.value="";
                        return false;
                    }

                    var LType_LAIE = new Array();
                    var strtxt=txt_LedgerID.value;
                    LType_LAIE = strtxt.split(",");
                    txt_LedgerID.value = LType_LAIE[0];                            
                    txt_FA_LedgerID.value = txt_LedgerID.value;
                    if (txt_FA_LedgerType.value=="")
                    txt_FA_LedgerType.value = LType_LAIE[1];
                    
                    if (LType_LAIE[2] == 65)
                        txt_LAIE.value='Assets';
                    else if (LType_LAIE[2] == 73)
                        txt_LAIE.value='Incomes';
                    else if (LType_LAIE[2] == 76)
                        txt_LAIE.value='Liabilities';
                    else if (LType_LAIE[2] == 69)
                        txt_LAIE.value='Expenses';
                }

            }

            function fnDestinationclearCtrl()
            {
                fnGetDestinationGridElements();
                
                txt_Ledger.value="";
                txt_LedgerID.value="";
                txt_FA_LedgerID.value="";
                txt_FA_LedgerType.value="";
                txt_LAIE.value="";
            }

            function fnvalidateDestinationpartnumber()
            {
//                fnGetDestinationGridElements();
//                var strerrmsg="";
//                
//                if(strerrmsg=="")
//                {
//                    txt_Param=document.getElementById(DestinationGridctrlstr+"txt_PartNumber_webfnparam");
//                    txt_Param.value=",'" + cboPropertyGroup.value + "'";
//                    return true;
//                }

            }

