 var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
   var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
 var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
 
 
 
 
  var txtPartnumber;
  var txtPartnumberId;
  var txtItem;
  var txtItemId;
  var txtQty;
  var txtAmount;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var txt_IDisPer;
  var txt_SaleRate;
  var txt_CDisPer;
  var txt_ChangeIndex;
  var txtID;
  var SelItem; 
  var btn_Item;
  var txtRate;
  var txt_CR;
  var txt_Service;
  var txtUOMScale;
 
 
 function fnOpenPopUp()
     {
  
          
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
         
  
 
     
     
 function fnGetGridElements()
   {
   
     txtPartnumber = document.getElementById(Gridctrlstr + "txt_Partnumber_txtsearch");
     txtPartnumberId = document.getElementById(Gridctrlstr + "txt_Partnumber_id");
     txtItem = document.getElementById(Gridctrlstr + "txt_Item");
     txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
     txtQty = document.getElementById(Gridctrlstr + "txt_Qty");
     txtuom = document.getElementById(Gridctrlstr + "txt_uom");
     txtuomid = document.getElementById(Gridctrlstr + "txt_uomid");
     txtAmount = document.getElementById(Gridctrlstr + "txt_Amount");
     txt_IDisPer = document.getElementById(Gridctrlstr + "txt_IDisPer");
     txt_SaleRate = document.getElementById(Gridctrlstr + "txt_SaleRate");
     txt_CDisPer = document.getElementById(Gridctrlstr + "txt_CDisPer");
                    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
                    txtID = document.getElementById(Gridctrlstr + "txt_ID");
                    txtRate = document.getElementById(Gridctrlstr + "txt_Rate");
                    txt_CR = document.getElementById(Gridctrlstr + "txt_CR");
                    txt_Service = document.getElementById(Gridctrlstr+"txt_Service");
                    txtUOMScale = document.getElementById(Gridctrlstr + "txt_UOMScale");
          }
 
 
 
 
 
 
 
    
function fnGridValidate()
            {        
                     var strerrmsg="";
                     fnGetGridElements();
                     fnGridBtnCtrl(false, ctrlstr);
                    
                        if(txtItem.value=="")
                            strerrmsg+="Item\n";
                   
                       if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
                        
                    
                        if(trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate\n";
                        
                        
                     if(trimAll(txtRate.value)=="" || parseFloat(txtRate.value)==0) 
                          strerrmsg+="Rate\n";
              
                      
                     
                        if(parseFloat(txtQty.value)==0 || trimAll(txtQty.value)=="") 
                            strerrmsg+="Qty\n";
                    
                  
                     if(parseFloat(txtAmount.value)==0 || trimAll(txtAmount.value)=="") 
                       strerrmsg+="Amount\n";
                     
//                    if(parseFloat(txt_IDisPer.value)>99.99)
//                            strerrmsg+="Item Discount > 100\n";
//                    
//                                      
//                    if(parseFloat(txt_CDisPer.value)>99.99)
//                            strerrmsg+="Customer Discount > 100\n";
                     
                     if(trimAll(txt_IDisPer.value)>0 && trimAll(txt_CDisPer.value)>0) 
                       strerrmsg+="Give any one Discount \n";          
                             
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
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            fnGridBtnCtrl(true, ctrlstr);
                            return false;
                        }
                    else
                    {
                    if(trimAll(txt_IDisPer.value)=="")
                        txt_IDisPer.value="0.00";
                    if(trimAll(txt_CDisPer.value)=="")
                        txt_CDisPer.value="0.00";   
                         
                        return true;
                    }
            }
        
        
        function fnChange()
        {
        
           var strerrmsg="";
           fnGetGridElements();
            var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");
        
                  if(trimAll(txtRate.value)=="") 
                         txtRate.value="0.00"
                                       
                   if(trimAll(txtQty.value)=="") 
                        txtQty.value="0.00"
                
                           if(parseFloat(txtQty.value)!=0)
                         txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                         txtRate.value=custRound(txtRate.value,2); 
                        if(trimAll(strerrmsg)=="")
                        {
                            
                            if(trimAll(txt_IDisPer.value)=="")
                                txt_IDisPer.value="0";
                            if(trimAll(txt_CDisPer.value)=="")
                                txt_CDisPer.value="0";

                            var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value)))
                            txtAmount.value = salerate  * parseFloat(txtQty.value) 
                            txtAmount.value=custRound(txtAmount.value,2);          
                            txt_SaleRate.value = salerate;
                            txt_SaleRate.value=custRound(txt_SaleRate.value,2);  
                            txt_CR.value="4";        
                            if(trimAll(txt_IDisPer.value)=="0")
                                txt_IDisPer.value="";
                            if(trimAll(txt_CDisPer.value)=="0")
                                txt_CDisPer.value="";
                   
                        }
                  
                  
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txt_SaleRate);
                  
                             if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                           else
                        return true;
        }
   
   
   function fnChangeSaleRate()
   {
        fnGetGridElements();
        txtRate.value = parseFloat(txt_SaleRate.value) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value));
        txtRate.value=custRound(txtRate.value,2); 
        fnChange();
   }
   
        
function fnFormatGrid()
              {
             
              var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
              var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
              var  hidGridFormatOC=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatOC");
        
         
            if(trimAll(hidGridFormatOC.value)!="")
              {
                var strData =hidGridFormatOC.value //"4$C$0~5$U$1~8$C$1";
                fnFormatIdeaGrid(ctrlstrgrid+"GV_IdeaGrid",strData,2);
              }
         
         
              if(trimAll(hid_GridFormat.value)!="")
              {
                var strData =hid_GridFormat.value; 
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
              }
                fn_SetCtrlColors();
                fnload(1);
                fncolorgrid();
                ctrlColor();
              }
              
              
              
                 function fncolorgrid()
            {

                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if (gv_ID!= null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {            
                        if (gv_ID.rows[i].cells[15].innerText == "1")
                        gv_ID.rows[i].cells[8].className=CustomerRate;

                        if (gv_ID.rows[i].cells[15].innerText == "2")
                        gv_ID.rows[i].cells[8].className=ItemRate;

                        if (gv_ID.rows[i].cells[15].innerText == "3")
                        gv_ID.rows[i].cells[8].className=WithOutItemRate;

                        if (gv_ID.rows[i].cells[15].innerText == "4")
                        gv_ID.rows[i].cells[8].className=ChangedRate ;
                    }
                    fnGetGridElements();
                    ctrlColor();
                    txtRate.style.cssClass="grid_color";
                }
            }
                
                
                 
             function ctrlColor()
            {
                fnGetGridElements();
               txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
                if(txt_CR.value=="1")
                {
                    txtRate.className=CustomerRateCtrl;
                 }
                if(txt_CR.value=="2" )
                {
                    txtRate.className=ItemRateCtrl;
                }
                if(txt_CR.value=="4")
                {
                    txtRate.className=ChangedRateCtrl;
                }
                if(txt_CR.value=="3")
                {
                    txtRate.className=WithOutItemRateCtrl;
                }
           } 
                  
                  
           function fnSelectItem()
             {
             fnGetGridElements();
             var Itemcode = new Array();
             var strtxt=txtPartnumber.value;
             Itemcode = strtxt.split(",");
             if (Itemcode.length > 0)
              {

             txtPartnumber.value = Itemcode[0];
             txtItem.value=Itemcode[1];
             txtItemId.value = txtPartnumberId.value;
             
             strParam = txtPartnumberId.value;
             
             fnCallWSParam("JobCompletionService",strParam,"GetItemDetData","directresult")
             }
           }
           
           function fnvalidateservice()
           {             
             return true;
           }   
           
           function directresult(result)
           {
             
              txtID.value = 0;
              
              var res = result;
              var det = res.split("^");
              
              txtuom.value =  det[0];
              txtuomid.value =  det[2];
              if (det[1] = 1)
              {
                txtQty.value = 1;
                txt_IDisPer.value =0;
                txt_CDisPer.value=0;
              }
              txt_Service.value = det[1];
              txtUOMScale.value = det[3];
           }    