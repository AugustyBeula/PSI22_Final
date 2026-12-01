fnOpenPopUp // JScript File
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
  var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
 
 
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtAmount;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var txt_IDisPer;
  var txt_SaleRate;
  var txt_CDisPer;
  var txt_CR;
  var txtPartnumberid;
  var txtUOMScale;
 function fnGeneral()
 {
 
 }
 
        function fnOpenPopUp()
        {
            fnElements()
                var strerrmsg="";
                txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
                hidcustomerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                if(trimAll(hidcustomerid.value)=="")
                {
                alert("Enter Customer Name");
                return false;
                }
                
                if(strerrmsg!="")
                {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
                }
                else
                    window.open("../Search/GN_ProInvItemSearch_Old.aspx?DtNm=SessPI&DetailFieldNm=PIDetailId&chkRQ=1&ModIndex=1&customerid=" + hidcustomerid.value + "&Dt=" + txt_Date.value + "&GUID=" + hidSessionId.value);
                return true;
                
     }   
     


 

 
     
     
 function fnGetGridElements()
         {
                    txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
                    txtPartnumber=document.getElementById(Gridctrlstr+"txt_PartNumber_txtsearch");
                    txtPartnumberid=document.getElementById(Gridctrlstr+"txt_PartNumber_id");
                    txtItem=document.getElementById(Gridctrlstr+"txt_Item");
                    txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
                    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
                    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
                    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
                    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
                    txt_IDisPer=document.getElementById(Gridctrlstr+"txt_IDisPer");
                    txt_SaleRate=document.getElementById(Gridctrlstr+"txt_SaleRate");
                    txt_CDisPer=document.getElementById(Gridctrlstr+"txt_CDisPer");
                    txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");
                    
    
            
          }
         function fnGridValidate()
            {
         
                        var strerrmsg="";
                        fnGetGridElements();
                        fnGridBtnCtrl(false, ctrlstr);


                        if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";

                        if(trimAll(txtItem.value)=="") 
                        strerrmsg+="Item\n";
                        
                        
//                        if(trimAll(txt_CDisPer.value)=="") 
//                        strerrmsg+="Discount Percent\n";
                        
                        

                        if(trimAll(txtRate.value)=="" || parseFloat(txtRate.value)==0) 
                        strerrmsg+="Rate\n";

                        if(trimAll(txtQty.value)=="" || parseFloat(txtQty.value)==0) 
                        strerrmsg+="Qty\n";


                        if(trimAll(txtAmount.value)=="") 
                        strerrmsg+="Amount\n";

                        
                        if(trimAll(txtPartnumber.value)!="") 
                        if(trimAll(txtPartnumberid.value)=="") 
                        strerrmsg+="Part Number\n";

                       if(parseFloat(txt_IDisPer.value)>0)           
                        {
                        txt_IDisPer.value=custRound(txt_IDisPer.value,RatePrecision); 
                        if(fn2Decimal_2(trimAll(txt_IDisPer.value))==false)
                            strerrmsg+="Item Discount Should be 99.99\n";
                        }
                     
                         if(parseFloat(txt_CDisPer.value)>0)           
                         {
                            txt_CDisPer.value=custRound(txt_CDisPer.value,RatePrecision); 
                            if(fn2Decimal_2(trimAll(txt_CDisPer.value))==false)
                                strerrmsg+="Customer Discount Should be 99.99\n";
                         }
                     
                       if(trimAll(txt_IDisPer.value)>0 && trimAll(txt_CDisPer.value)>0) 
                       strerrmsg+="Give any one Discount \n";  
                   
                   
                        if(strerrmsg!="")
                        {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        fnGridBtnCtrl(true, ctrlstr);
                        return false;
                        }
                        else
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txt_SaleRate);
                        fnTruncateDecimal(txt_IDisPer);
                        fnTruncateDecimal(txt_CDisPer);
                        fnTruncateDecimal(txtQty);
                        return true;
            }
        
        
//        function fnChange(flag)
//        {
//        
//            var strerrmsg="";
//            fnGetGridElements();
//           
//                 if(trimAll(txtRate.value)=="") 
//                    txtRate.value="";

//                if(fnIsValidNumber(txtRate.value)==false)
//                {
//                    txtRate.value="";
//                    txt_SaleRate.value="";
//                    txtAmount.value="";
//                    return false;
//                }

//                if(fnIsValidNumber(txt_IDisPer.value)==false || fnIsValidNumber(txt_CDisPer.value)==false)
//                {
//                    txt_CDisPer.value="";
//                    txt_IDisPer.value="";
//                    txt_SaleRate.value=txtRate.value;
//                    txtAmount.value="";
//                    return false;
//                }
//                if(fnIsValidNumber(txtQty.value)==false)
//                {
//                    txtQty.value="";
//                    txtAmount.value="";
//                    return false;
//                }   
//                if(trimAll(txtQty.value)=="") 
//                    txtQty.value="0.00"                        

//                if(trimAll(txt_IDisPer.value)=="") 
//                    txt_IDisPer.value="0.00"

//                if(trimAll(txt_SaleRate.value)=="") 
//                    txt_SaleRate.value="0.00"

//                if(trimAll(txt_CDisPer.value)=="") 
//                    txt_CDisPer.value="0.00"

//                if(parseFloat(txtQty.value)!=0)
//                    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
//                    
//                    

//              
//////                var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))

//////                txtAmount.value = (salerate - (salerate/100 * parseFloat(txt_CDisPer.value))) * parseFloat(txtQty.value)         
//////                txtAmount.value=custRound(txtAmount.value,2)
//////                txt_SaleRate.value = salerate;
//////                txt_SaleRate.value=custRound(txt_SaleRate.value,2)

//              //  var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
//              //  salerate=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)))              
//              
//              
//                 var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value)))
//                txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
//                txt_SaleRate.value = salerate;
//                
//                txtRate.value=custRound(txtRate.value,RatePrecision);
//                txtAmount.value=custRound(txtAmount.value,RatePrecision);
//                txt_SaleRate.value=custRound(txt_SaleRate.value,RatePrecision);
// 
//                fnreplacezero(txtAmount);
//                fnreplacezero(txtRate);
//                fnreplacezero(txt_SaleRate);
//                fnreplacezero(txt_IDisPer);
//                fnreplacezero(txt_CDisPer);
//                fnreplacezero(txtQty);      
//                
//              
//                fnTruncateDecimal(txt_SaleRate);
//             
//                
//                
//                if(flag=="2")
//                {
//                txt_CR.value="4";
//                }
//                
//                        
//            if(strerrmsg!="")
//            {
//             txtRate.value=custRound(txtRate.value,RatePrecision);
//             txtAmount.value=custRound(txtAmount.value,RatePrecision);
//             txt_SaleRate.value=custRound(txtAmount.value,RatePrecision);
//             alert("Enter Valid Data for.\n" +strerrmsg);
//            return false;
//            }
//            else
//            return true;
//        }
   
   

function fnChange(flage)
        {
            var strerrmsg="";
            fnGetGridElements();
        
            if(flage=="1")
            {
                if(fnIsValidNumber(txtRate.value)==false)
                    txtRate.value="";
                    
                if(trimAll(txtRate.value)=="") 
                    strerrmsg +="Rate \n";
                
                if(fnIsValidNumber(txtRate.value)==false)
                {
                    txtRate.value="";
                    txt_SaleRate.value="";
                    txtAmount.value="";
                }
                if(strerrmsg=="")
                    txt_CR.value="4";
            }
            if(flage=="2")
            {
                if(fnIsValidNumber(txtQty.value)==false)
                    txtQty.value="";

                if(trimAll(txtQty.value)=="") 
                    strerrmsg +="Qty \n";
            }
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                return false;
            }
            if(strerrmsg=="")
            {
                txtRate.value=custRound(txtRate.value,RatePrecision);
                txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                
                if(trimAll(txtRate.value)=="") 
                    txtRate.value="0.00"
                
                if(trimAll(txt_IDisPer.value)=="") 
                    txt_IDisPer.value="0.00"

                if(trimAll(txt_CDisPer.value)=="") 
                    txt_CDisPer.value="0.00"

                var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)))
                salerate=(salerate - (salerate/100 * parseFloat(txt_CDisPer.value)))              
                txtAmount.value =   parseFloat(salerate) * parseFloat(txtQty.value)         
                txt_SaleRate.value = salerate;
                txt_SaleRate.value=custRound(txt_SaleRate.value,RatePrecision);
                
                txtAmount.value =parseFloat(txt_SaleRate.value) * parseFloat(txtQty.value);
                txtAmount.value=custRound(txtAmount.value,RatePrecision);
              
                if (parseFloat(txt_IDisPer.value)>0)
                txt_IDisPer.value=custRound(txt_IDisPer.value,RatePrecision);
                if (parseFloat(txt_CDisPer.value)>0)
                txt_CDisPer.value=custRound(txt_CDisPer.value,RatePrecision);
                
                fnreplacezero(txtAmount);
                fnreplacezero(txtRate);
                fnreplacezero(txt_SaleRate);
                fnreplacezero(txt_IDisPer);
                fnreplacezero(txt_CDisPer);
                fnreplacezero(txtQty);       
                ctrlColor();
                if(fnIsValidNumber(txtAmount.value)==false)
                txtAmount.value="";
                return true;
            }
        }
           
   function fnChangeSaleRate()
   {
        fnGetGridElements();
        txtRate.value = parseFloat(txt_SaleRate.value) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value));
        txtRate.value=custRound(txtRate.value,2)
        fnChange();
   }
   
        
    
                 function fnSelectItem()
                   {
                     
                        fnElements();
                        fnGetGridElements();
                        //hid_customerid=document.getElementById(ctrlBasestr+"hidcustomerid");
                        txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                        var Itemcode = new Array();
                        var strtxt=txtPartnumber.value;
                        Itemcode = strtxt.split(",");
                        txtPartnumber.value = Itemcode[0];    

                        var strParam="";
                        strParam =fnconcat("itemcode" , OleDbTypeVarChar  ,Itemcode[0],1);
                        strParam +=fnconcat("BranchID" , OleDbTypeInteger, "BranchID",1);
                        strParam +=fnconcat("CustomerID" , OleDbTypeInteger ,txt_CustomerID.value,1);
                        strParam +=fnconcat("Date" , OleDbTypeDBDate  ,txtDate.value,0);
                        //fnCallWS("ProformaInvoiceService",strParam,"fn_GetItemData","fn_RetItemDet")
                        fnCallWS("ProformaInvoiceService_Old",strParam,"fn_GetItemData","fn_RetItemDet")
                        
                  }
                  
              function fn_RetItemDet(result)
            {

                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                 if (stritems.length !=0)
                    {
                    
                    
                     if(rateover.value=="0")
                        {       
                            txtRate.disabled=true;
                           // txt_SaleRate.disabled=true;
                            txt_IDisPer.disabled=true;
                            txt_CDisPer.disabled=true;



                            txtRate.className="txtbox_bold";
                            //txt_SaleRate.className="txtbox_bold";
                            txt_IDisPer.className="txtbox_bold";
                            txt_CDisPer.className="txtbox_bold";

                        } else
                        {       
                            txtRate.disabled=false;
                            //  txt_SaleRate.disabled=false;
                            txt_IDisPer.disabled=false;
                            txt_CDisPer.disabled=false;



                            txtRate.className="txtbox";
                            // txt_SaleRate.className="txtbox";
                            txt_IDisPer.className="txtbox";
                            txt_CDisPer.className="txtbox";   
                        }
                        
                 
                            txtItem.value = stritems[0];
                            txtItemId.value = stritems[1];
                            txtRate.value = stritems[2];
                            txt_SaleRate.value = stritems[3];
                            txt_IDisPer.value = stritems[4];
                            txt_CDisPer.value = stritems[5];
                            txtuom.value = stritems[6];
                            txtuomid.value = stritems[7];
                            txtQty.value = stritems[9];
                            txtUOMScale.value = stritems[8];
                            txt_CR.value =stritems[10];
                            ctrlColor();
                            txtRate.value=custRound(txtRate.value,RatePrecision);
                            txt_SaleRate.value=custRound(txt_SaleRate.value,RatePrecision);
                            fnreplacezero(txt_SaleRate);
                            fnreplacezero(txt_IDisPer);
                            fnreplacezero(txt_CDisPer);
                            fnreplacezero(txtQty);
                            fnreplacezero(txtAmount);
                            fnreplacezero(txtRate);
                         
                    }
                    
            }
            
            
              function fncolorgrid()
            {

                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            
                        if (gv_ID.rows[i].cells[14].innerText == "1")
                        gv_ID.rows[i].cells[5].className=CustomerRate;

                        if (gv_ID.rows[i].cells[14].innerText == "2")
                        gv_ID.rows[i].cells[5].className=ItemRate;

                        if (gv_ID.rows[i].cells[14].innerText == "3")
                        gv_ID.rows[i].cells[5].className=WithOutItemRate;

                        if (gv_ID.rows[i].cells[14].innerText == "4")
                        gv_ID.rows[i].cells[5].className=ChangedRate ;
                    }
                    fnGetGridElements();
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }
                  
                
                 
             function ctrlColor()
            {
                fnGetGridElements();
                var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
                if(txt_CR.value=="1")
                {
                    txtRate.className=CustomerRateCtrl;
                    txt_IDisPer.value="";
                    txt_CDisPer.value="";
                    txt_IDisPer.disabled=true;
                    txt_CDisPer.disabled=true; //shan
                  //  txt_CDisPer.disabled=true;
                    txt_IDisPer.className="txtbox_bold";
                    txt_CDisPer.className="txtbox_bold";
                }
                if(txt_CR.value=="2" )
                {
                    txtRate.className=ItemRateCtrl;
                    if(rateover.value=="1")
                    {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
                        txtRate.disabled=true;
                        txtRate.className=ItemRateCtrl_Bold;
                    }
                }
                if(txt_CR.value=="4")
                {
                    txtRate.className=ChangedRateCtrl;
                    if(rateover.value=="1")
                    {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
                        txtRate.disabled=true;
                        txtRate.className=ChangedRateCtrl_Bold;
                    }
                }
                if(txt_CR.value=="3")
                {
                    txtRate.className=WithOutItemRateCtrl;
                    if(rateover.value=="1")
                    {
                        txt_IDisPer.disabled=false;
                        txt_CDisPer.disabled=false;
                        txt_IDisPer.className="txtbox";
                        txt_CDisPer.className="txtbox";
                    }
                    else
                    {
                        txtRate.disabled=true;
                        txtRate.className=WithOutItemRateCtrl_Bold;
                    }
                }
            } 
                  
                  
                  
        
        function fnFormatGrid()
            {
               
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
                 var hidGridFormatOC=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatOC");
                var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if(gv_ID!=null)
                {
                if(trimAll(hid_GridFormat.value)!="")
                {
                var strData =hid_GridFormat.value  
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                }
                }
                
                
                if(trimAll(hidGridFormatOC.value)!="")
               {
                var strData =hidGridFormatOC.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(pageCtrlStroc+"GV_IdeaGrid",strData,2);
               }
              
                
                
                var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
                if(hidActiveCtrlColorReQ.value=="1")
                fn_SetCtrlColors();

                fncolorgrid();
                ctrlColor();
                fnload(1);
            }
            
            
        function fnvalidatepartnumber()
      {
       fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
      
       if (strerrmsg != "")
       {
         alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        return false;
       }
       else
       {       
        return true;
       }
      
      }
 