// JScript File
 var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var ctrlstrPOP=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var ctrlBasestrPOP=masterctrl +"_" + contentholder+"_";
    var ctrlBasestr=masterctrl +"_" + contentholder+"_";
    var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
    var GridctrlstrPOP=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
    var ctrlhstr =masterctrl+"_" + contentholder +"_"+"THIRDLEVEL"+"_"+"HiddenSecondLevel";

function fnGetGridElementsPOP()
{
    txt_PorPItemName=document.getElementById(GridctrlstrPOP+"txt_PorPItemName_txtsearch");
    txt_PorPItemNameID=document.getElementById(GridctrlstrPOP+"txt_PorPItemName_id");
    txt_PorPWidth=document.getElementById(GridctrlstrPOP+"txt_PorPWidth_txtsearch");
    txt_PorPWidthID=document.getElementById(GridctrlstrPOP+"txt_PorPWidth_id");
    txt_PorPLength=document.getElementById(GridctrlstrPOP+"txt_PorPLength_txtsearch");
    txt_PorPLengthID=document.getElementById(GridctrlstrPOP+"txt_PorPLength_id");
    txt_PorPGGMic=document.getElementById(GridctrlstrPOP+"txt_PorPGGMic_txtsearch");
    txt_PorPGGMicID=document.getElementById(GridctrlstrPOP+"txt_PorPGGMic_id");
    txt_PorPSplOption=document.getElementById(GridctrlstrPOP+"txt_PorPSplOption_txtsearch");
    txt_PorPSplOptionID=document.getElementById(GridctrlstrPOP+"txt_PorPSplOption_id");
    txt_PorRName=document.getElementById(GridctrlstrPOP+"txt_PorRName_txtsearch");
    txt_PorRNameID=document.getElementById(GridctrlstrPOP+"txt_PorRName_id");
    
    txt_PorHModule=document.getElementById(GridctrlstrPOP+"txt_PorHModule_txtsearch");
    txt_PorHModuleID=document.getElementById(GridctrlstrPOP+"txt_PorHModule_id");
    txt_PorHSize=document.getElementById(GridctrlstrPOP+"txt_PorHSize_txtsearch");
    txt_PorHSizeID=document.getElementById(GridctrlstrPOP+"txt_PorHSize_id");
    txt_PorHColor=document.getElementById(GridctrlstrPOP+"txt_PorHColor_txtsearch");
    txt_PorHColorID=document.getElementById(GridctrlstrPOP+"txt_PorHColor_id");
    txt_PorHHook=document.getElementById(GridctrlstrPOP+"txt_PorHHook_txtsearch");
    txt_PorHHookID=document.getElementById(GridctrlstrPOP+"txt_PorHHook_id");
    txt_PorHSplOption=document.getElementById(GridctrlstrPOP+"txt_PorHSplOption_txtsearch");
    txt_PorHSplOptionID=document.getElementById(GridctrlstrPOP+"txt_PorHSplOption_id");
    
    txtPartnumber=document.getElementById(GridctrlstrPOP+"txt_PoPPartNumber_txtsearch");
    txtPartnumberID=document.getElementById(GridctrlstrPOP+"txt_PoPPartNumber_id");
    txtItem=document.getElementById(GridctrlstrPOP+"txt_PoPItem");
    txtItemId=document.getElementById(GridctrlstrPOP+"txt_PoPItemId");
    txtRate=document.getElementById(GridctrlstrPOP+"txt_PoPRate");
    txtQty=document.getElementById(GridctrlstrPOP+"txt_PoPQty");
    txtuom=document.getElementById(GridctrlstrPOP+"txt_PoPuom");
    txtuomid=document.getElementById(GridctrlstrPOP+"txt_PoPuomid");
    txtAmount=document.getElementById(GridctrlstrPOP+"txt_PoPAmount");
    txtUOMScale=document.getElementById(GridctrlstrPOP+"txt_PoPUOMScale");
    txt_CR=document.getElementById(GridctrlstrPOP+"txt_PoPCR");
    
    txt_TaxID=document.getElementById(GridctrlstrPOP+"txt_PoPTaxID");
    txt_taxpercent=document.getElementById(GridctrlstrPOP+"txt_PoPtaxpercent");
    txt_BaseUOM=document.getElementById(GridctrlstrPOP+"txt_PoPBaseUOM");
    txt_BaseUOMID=document.getElementById(GridctrlstrPOP+"txt_PoPBaseUOMID");
    txt_SPGravity=document.getElementById(GridctrlstrPOP+"txt_PoPSPGravity");
    txt_TransRate=document.getElementById(GridctrlstrPOP+"txt_PoPTransRate");
    txt_TransQty=document.getElementById(GridctrlstrPOP+"txt_PoPTransQty");
    txt_Packing=document.getElementById(GridctrlstrPOP+"txt_PoPPacking");

    
    gv_IDPOP=document.getElementById(ctrlstrPOP+"GV_IdeaGrid");
    hidPropertyid=document.getElementById(ctrlBasestrPOP+"hidPropertyid");
    txt_Date=document.getElementById(ctrlBasestrPOP+"txt_Date");
    txt_CustomerID=document.getElementById(ctrlBasestrPOP+"txt_CustomerID");
    
    
}
function fnFormatGrid()
{
            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
            var  hid_GridFormatPOP=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatPOP");
            
            if(trimAll(hid_GridFormatPOP.value)!="")
            {
                var strData =hid_GridFormatPOP.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(ctrlstrPOP+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
            }
             var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
            
            fncolorgridPOP();
            ctrlColorPOP();
            fnload(1);
   
}
function fnGeneral()
{
}
function fnvalidatepartnumberPOP()
{
    //fnElements();
    var strTypePoP;
    fnGetGridElementsPOP();
   if(hidPropertyid.value==1)
   {
        strTypePoP=1;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PoPPartNumber_webfnparam");
        txt_Param.value=",'" + strTypePoP + "','" + txt_PorPItemName.value + "','" + txt_PorPWidth.value + "','" + txt_PorPLength.value + "','" + txt_PorPGGMic.value + "','" + txt_PorPSplOption.value + "','" + txt_PorRName.value +"'";
   }
   if(hidPropertyid.value==2)
   {
        strTypePoP=2;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PoPPartNumber_webfnparam");
        txt_Param.value=",'" + strTypePoP + "','" + txt_PorPItemName.value + "','" + txt_PorPWidth.value + "','" + txt_PorPLength.value + "','" + txt_PorPGGMic.value + "','" + txt_PorPSplOption.value + "','" + txt_PorRName.value +"'";
   }
   if(hidPropertyid.value==3)
   {
        strTypePoP=3;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PoPPartNumber_webfnparam");
        txt_Param.value=",'" + strTypePoP + "','" + txt_PorHModule.value + "','" + txt_PorHSize.value + "','" + txt_PorHColor.value + "','" + txt_PorHHook.value + "','" + txt_PorHSplOption.value + "','" + txt_PorRName.value +"'";
   }
}
function fnvalidatePropertyList(flag)
{
    var strType,strPropertyID;
    if(flag==1)
    {
        strType=2;
        strPropertyID=1;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorPItemName_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==2)
    {
        strType=2;
        strPropertyID=2;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorPWidth_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==3)
    {
        strType=2;
        strPropertyID=3;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorPLength_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==4)
    {
        strType=2;
        strPropertyID=4;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorPGGMic_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==5)
    {
        strType=2;
        strPropertyID=5;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorPSplOption_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==6)
    {
        strType=2;
        strPropertyID=6;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorRName_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    
    if(flag==7)
    {
        strType=2;
        strPropertyID=7;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorHModule_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==8)
    {
        strType=2;
        strPropertyID=8;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorHSize_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==9)
    {
        strType=2;
        strPropertyID=9;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorHColor_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==10)
    {
        strType=2;
        strPropertyID=10;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorHHook_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
    if(flag==11)
    {
        strType=2;
        strPropertyID=11;
        txt_Param=document.getElementById(GridctrlstrPOP+"txt_PorHSplOption_webfnparam");
        txt_Param.value=",'" + strType + "','" + strPropertyID + "'";
    }
}




        function fnGridValidate()
        {
            var strerrmsg="";
            
            if(fnRestrictSplChars()==false)
                return false;
                
            fnGetGridElementsPOP();
//            fnElements();
            

            if(trimAll(txtPartnumberID.value)=="") 
                strerrmsg+="Part Number\n";
                
            if(trimAll(txtItem.value)=="") 
                strerrmsg+="Item\n";
                
//            if(parseFloat(txtRate.value)<=0)
//                txtRate.value="";
                
//            if(fnIsValidNumber(txtRate.value)==false)
//                txtRate.value="";
//                            
//            if(trimAll(txtRate.value)=="") 
//                strerrmsg+="Rate Should be Greater than Zero \n";
                
            if(fnIsValidNumber(txtQty.value)==false)
                txtQty.value="";
                
            if(trimAll(txtQty.value)=="") 
                strerrmsg+="Qty must be greater than zero \n";
                
//            if(fnIsValidNumber(txtAmount.value)==false)
//                txtAmount.value="";
//                
//            if(trimAll(txtAmount.value)=="") 
//                strerrmsg+="Amount\n";
                
//            if(trimAll(txtRate.value)=="") 
//                txtRate.value=0;
//                
//            if(trimAll(txtQty.value)=="") 
//                txtQty.value=0;
                
//            if(parseFloat(txtRate.value)==0) 
//                strerrmsg+="Rate Should be Greater than Zero\n";
//                
//            if(parseFloat(txtQty.value)==0) 
//                strerrmsg+="Qty must be greater than zero\n";
                
            if(strerrmsg!="")
            {
//                fnreplacezero(txtRate);
//                fnreplacezero(txtAmount);
                
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";
                
//                if(fnIsValidNumber(txtRate.value)==false)
//                    txtRate.value="";
//                
//                if(fnIsValidNumber(txtAmount.value)==false)
//                    txtAmount.value="";
                    
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            else
            {
//                fnreplacezero(txtRate);
//                fnreplacezero(txtAmount);
                fnreplacezero(txtQty);
                
                
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";
                
//                if(fnIsValidNumber(txtRate.value)==false)
//                    txtRate.value="";
//                
//                if(fnIsValidNumber(txtAmount.value)==false)
//                    txtAmount.value="";
                return true;
            }
        }
        
        function fnChange(flag)
        {
            var strerrmsg="";
            fnGetGridElementsPOP();
            if(flag=="1")
            {
//                if(fnIsValidNumber(txtRate.value)==false)
//                    txtRate.value="";
                
//                if(trimAll(txtRate.value)=="") 
//                     strerrmsg+="Rate Should be Greater than 0 \n";
                
                if(strerrmsg!="")
                {
//                    txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                    fnreplacezero(txtRate);
                    fnreplacezero(txtQty);
//                    fnreplacezero(txtAmount);
//                    if(fnIsValidNumber(txtAmount.value)==false)
//                        txtAmount.value="";
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                if(strerrmsg=="")
                {
                    txt_CR.value="4";
//                    txtRate.value=custRound(txtRate.value,RatePrecision);
                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
//                    txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                    txtAmount.value=custRound(txtAmount.value,RatePrecision);
//                    fnreplacezero(txtRate);
                    fnreplacezero(txtQty);
//                    fnreplacezero(txtAmount);
                    if(fnIsValidNumber(txtAmount.value)==false)
                        txtAmount.value="";
                        
                    return true;
                }
                    
            }
            if(flag=="2")
            {   
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";
                
                if(trimAll(txtQty.value)=="0") 
                     strerrmsg+="Qty Should be Greater than 0 \n";
                
                if(strerrmsg!="")
                {
//                    txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                    fnreplacezero(txtRate);
                    fnreplacezero(txtQty);
//                    fnreplacezero(txtAmount);
//                    if(fnIsValidNumber(txtAmount.value)==false)
//                        txtAmount.value="";
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                if(strerrmsg=="")
                {
//                    txtRate.value=custRound(txtRate.value,RatePrecision);
                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                    txt_TransQty.value=custRound(txtQty.value,txtUOMScale.value);
//                    txtAmount.value =parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                    txtAmount.value=custRound(txtAmount.value,RatePrecision);
//                    fnreplacezero(txtRate);
                    fnreplacezero(txtQty);
//                    fnreplacezero(txtAmount);
                    if(fnIsValidNumber(txtAmount.value)==false)
                        txtAmount.value="";
                    return true;
                }
            }
        }
        
        function fnSelectItem(selIndex)
        {
      
            var strerrmsg="";
            fnGetGridElementsPOP();
//            fnElements();
            //txt_ChangeIndex.value=selIndex;
            if(selIndex==1)
            {
                if(trimAll(txt_Date.value)=="")
                    strerrmsg+="Date \n"; 
                  //Ramakrishnan 06-Aug-2011  
//                if(trimAll(txt_CustomerID.value)=="") 
//                    strerrmsg+="Customer Name\n"; 
                    
                if(trimAll(txtPartnumber.value)=="") 
                    strerrmsg+="Part Number\n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    txtPartnumber.value="";
                    return false;
                }
                
                var Itemcode = new Array();
                var strtxt=txtPartnumber.value;
                Itemcode = strtxt.split(",");
                if(Itemcode.length!=0)
                txtPartnumber.value = Itemcode[0];                            
                var strParam="";
                strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,txtPartnumber.value,1);
                strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txt_Date.value,1);
                strParam +=fnconcat("CustomerID" , OleDbTypeInteger  ,txt_CustomerID.value,1);
                fnCallWS("SearchList",strParam,"GetItemDataPopup",fndirectresultPOP)
            }
        }
        
        function fndirectresultPOP(result)
            {

                fnGetGridElementsPOP();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
//                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                
                if (stritems.length !=0)
                {
                        
//                        if(rateover.value=="0")
//                        {       
//                            txtRate.disabled=true;
//                            txtRate.className="txtbox_bold";
//                        }
//                        else
//                        {
//                            txtRate.disabled=false;
//                            txtRate.className="txtbox";
//                        } 
                        fnTruncateDecimal(txtRate);
                        txtItem.value = stritems[0];
                        txtItemId.value = stritems[1];
                        //txtRate.value=stritems[2];
                        txtRate.value=0;
                        txtuom.value = stritems[3];
                        txtuomid.value = stritems[4];
                        txtUOMScale.value = stritems[5];
                        txt_CR.value=stritems[6];
                        
                        txt_TaxID.value=stritems[8];
                        txt_taxpercent.value=stritems[9];
                        txt_BaseUOM.value = stritems[3];
                        txt_BaseUOMID.value = stritems[4];
                        txt_SPGravity.value=stritems[7];
//                        txt_TransRate.value=custRound(stritems[2],RatePrecision);
                        
//                        fnTruncateDecimal(txtRate);
//                        fnreplacezero(txtRate);
                    }
                ctrlColorPOP();
            }
            
            function ctrlColorPOP()
            {
                fnGetGridElementsPOP();
//                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                if(txt_CR.value=="1")
                {
//                    txtRate.className=CustomerRateCtrl;
                }
                if(txt_CR.value=="2" )
                {
//                    txtRate.className=ItemRateCtrl;
                }
                if(txt_CR.value=="4")
                {
//                txtRate.className=ChangedRateCtrl;
                }
                if(txt_CR.value=="3")
                {
//                txtRate.className=WithOutItemRateCtrl;
                }
            }
            function fncolorgridPOP()
            {
                fnGetGridElementsPOP();
                gv_IDPOP=document.getElementById(ctrlstrPOP+"GV_IdeaGrid");
                if (gv_IDPOP!= null)
                {
                    for(i=0;i<gv_IDPOP.rows.length;i++)
                    {            
//                        if (gv_IDPOP.rows(i).cells(25).innerText == "1")
//                            gv_IDPOP.rows(i).cells(18).className=CustomerRate;

//                        if (gv_IDPOP.rows(i).cells(25).innerText == "2")
//                            gv_IDPOP.rows(i).cells(18).className=ItemRate;

//                        if (gv_IDPOP.rows(i).cells(25).innerText == "3")
//                            gv_IDPOP.rows(i).cells(18).className=WithOutItemRate;

//                        if (gv_IDPOP.rows(i).cells(25).innerText == "4")
//                            gv_IDPOP.rows(i).cells(18).className=ChangedRate ;
                    }
                    ctrlColorPOP();
//                    txtRate.style.cssClass="grid_color";
                }
            }
            function fnclearCtrl()
            {
                fnGetGridElementsPOP();
                txtPartnumber.value="";
                txtPartnumberID.value="";
                txtItem.value="";
                txtItemId.value="0";
                txtRate.value="0";
                txtQty.value="";
                txtuom.value="";
                txtuomid.value="0";
                txtAmount.value="";
                txtUOMScale.value="0";
                txt_CR.value="0";
            }
            
//           function fnGridPoP()
//           {
//            window.opener.postBackHiddenField(pageCtrlBaseStr+'hidGridFill');self.close();
//            }
           function fnGridPoP()
           {
                gv_ID=document.getElementById(ctrlstrPOP + "GV_IdeaGrid");
                if(gv_ID.rows.length<=1 || gv_ID==null)
                {
                    alert("There is no Item detail entered.");
                    return false;
                }
                window.opener.postBackHiddenField(pageCtrlBaseStr+'hidGridFillPoP');
                self.close();
            }
       
        function fnNewItemValidation()
        {
            fnGetGridElementsPOP();
            var strerrmsg="";
            if(trimAll(hidPropertyid.value)=="1")
            {
                window.open("../Masters/Item.aspx?DtNmID=1&Propertyid=POLYBAG&PorPItemNameID="+ txt_PorPItemNameID.value + "~" + txt_PorPItemName.value + "&PorPWidthID=" + txt_PorPWidthID.value + "~" + txt_PorPWidth.value + "&PorPLengthID=" + txt_PorPLengthID.value + "~" + txt_PorPLength.value + "&PorPGGMicID=" + txt_PorPGGMicID.value + "~" + txt_PorPGGMic.value  + "&PorPSplOptionID=" + txt_PorPSplOptionID.value + "~" + txt_PorPSplOption.value + "&PartNumber=" + txtPartnumber.value);
            }
            else if(trimAll(hidPropertyid.value)=="2")
            {
                window.open("../Masters/Item.aspx?DtNmID=1&Propertyid=RawMaterial&PorRNameID="+ txt_PorRName.value + "&PartNumber=" + txtPartnumber.value);
            }
            else if(trimAll(hidPropertyid.value)=="3")
            {
                window.open("../Masters/Item.aspx?DtNmID=1&Propertyid=HANGER&PorHModuleID="+txt_PorHModuleID.value + "~" + txt_PorHModule.value + "&PorHSizeID=" + txt_PorHSizeID.value + "~" + txt_PorHSize.value + "&PorHColorID=" + txt_PorHColorID.value + "~" + txt_PorHColor.value + "&PorHHookID=" + txt_PorHHookID.value + "~" + txt_PorHHook.value + "&PorHSplOptionID=" + txt_PorHSplOptionID.value + "~" + txt_PorHSplOption.value + "&PartNumber=" + txtPartnumber.value);
            }
        }
        
        function fnvalipart()
        {
            fnGetGridElementsPOP();
            if(trimAll(txtPartnumberID.value)=="")
            {
                divItem=document.getElementById(ctrlBasestrPOP+"divItem");
                divItem.style.display="table-cell";

                if(trimAll(hidPropertyid.value)==1)
                {
                    txtItem.value= txt_PorPItemName.value + "_" + txt_PorPWidth.value + "_" + txt_PorPLength.value + "_" + txt_PorPGGMic.value + "_" + txt_PorPSplOption.value;
                }
                else if(trimAll(hidPropertyid.value)==2)
                {
                    txtItem.value= txt_PorRName.value;
                }
                else if(trimAll(hidPropertyid.value)==3)
                {
                    txtItem.value= txt_PorHModule.value + "_" + txt_PorHSize.value + "_" + txt_PorHColor.value + "_" + txt_PorHHook.value + "_" + txt_PorHSplOption.value;
                }
            }
            else
            {
                divItem=document.getElementById(ctrlBasestrPOP+"divItem");
                divItem.style.display="none";
            }
        }
        
        
        function fnPartNumberF()
        {
        //if(fnvalidatepartnumberPOP()==true)
            
            var strTypePoP;
            var strSQLWhere;
            fnGetGridElementsPOP();
            if(hidPropertyid.value==1)
            {
                strTypePoP=1;
                if((trimAll(txt_PorPItemName.value)!="") &&  (trimAll(txt_PorPWidth.value)!="") && (trimAll(txt_PorPLength.value)!="") &&  (trimAll(txt_PorPGGMic.value)!= "") && (trimAll(txt_PorPSplOption.value)!=""))
                {
                    strSQLWhere= strTypePoP + "," + txt_PorPItemName.value + "," + txt_PorPWidth.value + "," + txt_PorPLength.value + "," + txt_PorPGGMic.value + "," + txt_PorPSplOption.value + "," + txt_PorRName.value;
                    fnCallWS("SearchList",strSQLWhere,"GetPartNumberFtrPoP",fnNewItemValidationPOP)
                }
            }
            if(hidPropertyid.value==2)
            {
                strTypePoP=2;
                if((trimAll(txt_PorRName.value)!=""))
                {
                    //strSQLWhere=strTypePoP + "," + txt_PorRName.value;
                    strSQLWhere= strTypePoP + "," + txt_PorPItemName.value + "," + txt_PorPWidth.value + "," + txt_PorPLength.value + "," + txt_PorPGGMic.value + "," + txt_PorPSplOption.value + "," + txt_PorRName.value;
                    fnCallWS("SearchList",strSQLWhere,"GetPartNumberFtrPoP",fnNewItemValidationPOP)
                }
            }
            if(hidPropertyid.value==3)
            {
                strTypePoP=3;
               
                if((trimAll(txt_PorHModule.value)!="") &&  (trimAll(txt_PorHSize.value)!="") && (trimAll(txt_PorHColor.value)!="") &&  (trimAll(txt_PorHHook.value)!= "") && (trimAll(txt_PorHSplOption.value)!=""))
                {
                strSQLWhere=strTypePoP + "," + txt_PorHModule.value + "," + txt_PorHSize.value + "," + txt_PorHColor.value + "," + txt_PorHHook.value + "," + txt_PorHSplOption.value + "," + txt_PorRName.value;
                fnCallWS("SearchList",strSQLWhere,"GetPartNumberFtrPoP",fnNewItemValidationPOP)
                }
            }
          
        }
        
        
        function fnNewItemValidationPOP(result)
        {
            
            fnGetGridElementsPOP();
            var strerrmsg="";
            var r;
            var stritemdet = result;
            var stritems = stritemdet.split(",");
            if(result!="")
            {
                if (stritems.length !=0)
                {
                    txtPartnumber.value=stritems[1];
                    txtPartnumberID.value=stritems[0];
                    txtItem.value=stritems[2];
                    txtItemId.value=stritems[0];
                    fnSelectItem(1);
                }
            }
            else
            {
                r = confirm("There is no PartNumber in combination for this Item. Do you want to Create a new?")
                if (r == true)
                {
                    if(trimAll(hidPropertyid.value)=="1")
                    {
                        window.open("../Masters/Item.aspx?DtNmID=1&Propertyid=POLYBAG&PorPItemNameID="+ txt_PorPItemNameID.value + "~" + txt_PorPItemName.value + "&PorPWidthID=" + txt_PorPWidthID.value + "~" + txt_PorPWidth.value + "&PorPLengthID=" + txt_PorPLengthID.value + "~" + txt_PorPLength.value + "&PorPGGMicID=" + txt_PorPGGMicID.value + "~" + txt_PorPGGMic.value  + "&PorPSplOptionID=" + txt_PorPSplOptionID.value + "~" + txt_PorPSplOption.value + "&PartNumber=" + txtPartnumber.value);
                    }
                    else if(trimAll(hidPropertyid.value)=="2")
                    {
                        window.open("../Masters/Item.aspx?DtNmID=1&Propertyid=RawMaterial&PorRNameID="+ txt_PorRName.value + "&PartNumber=" + txtPartnumber.value);
                    }
                    else if(trimAll(hidPropertyid.value)=="3")
                    {
                        window.open("../Masters/Item.aspx?DtNmID=1&Propertyid=HANGER&PorHModuleID="+txt_PorHModuleID.value + "~" + txt_PorHModule.value + "&PorHSizeID=" + txt_PorHSizeID.value + "~" + txt_PorHSize.value + "&PorHColorID=" + txt_PorHColorID.value + "~" + txt_PorHColor.value + "&PorHHookID=" + txt_PorHHookID.value + "~" + txt_PorHHook.value + "&PorHSplOptionID=" + txt_PorHSplOptionID.value + "~" + txt_PorHSplOption.value + "&PartNumber=" + txtPartnumber.value);
                    }
                }
            }
        }
        
        function fnNewItem(result)
         {
         
         }