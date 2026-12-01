 // JScript File
   var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlhstr =masterctrl+"_" + contentholder +"_"+"THIRDLEVEL"+"_"+"HiddenSecondLevel";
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
  var gv_ID;
  var txtQtyReceive;
  var txtCurrentQty;
  var Hid_PopUp;
  var txt_Date;
   var txtUOMScale;
 function fnOpenPopUp()
     {
            txt_Date=document.getElementById(ctrlBasestr+"txtDate");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid PO Date");
                return false;
            }
            //window.open("../General/GN_ItemSearch.aspx?DtNm=SessPO&DetailFieldNm=PODetailId&ModIndex=1&Dt="+txt_Date.value);
               window.open("../Search/GN_POItemSearch.aspx?DtNm=SessPO&DetailFieldNm=PODetailId&chkRQ=1&ModIndex=1&Dt="+txt_Date.value);
    //        window.open("../Test/TestPanel.aspx?DtNm=SessPO&DetailFieldNm=PODetailId&ModIndex=1&Dt="+txt_Date.value);
     }
 function fnGetGridElements()
         {
     
                    txtPartnumber=document.getElementById(Gridctrlstr+"txt_Partnumber");
                    txtItem=document.getElementById(Gridctrlstr+"txt_Item");
                    txtItemId=document.getElementById(Gridctrlstr+"txt_ItemId");
                    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
                    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
                    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
                    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
                    txtQtyReceive=document.getElementById(Gridctrlstr+"txt_QtyReceive");
                    txtCurrentQty=document.getElementById(Gridctrlstr+"txt_CurrentQty");
                    gv_ID=document.getElementById(ctrlstr+"GV_IdeaGrid");
                    txtUOMScale=document.getElementById(Gridctrlstr+"txt_UOMScale");
                    
               
            
          }
         function fnGridValidate()
            {
            
            
        
                     var strerrmsg="";
                     fnGetGridElements();
                    
                                 
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
             
                     if(trimAll(txtItem.value)=="") 
                        strerrmsg+="Item\n";
                     
                     if(trimAll(txtRate.value)=="") 
                        txtRate.value=0;
                   
                     if(trimAll(txtQty.value)=="") 
                       txtQty.value=0;
                   
                    if(parseFloat(txtRate.value)==0) 
                        strerrmsg+="Rate Should be Greater than Zero\n";
                        
                    if(parseFloat(txtQty.value)==0) 
                        strerrmsg+="Qty must be greater than zero\n";
                       
                    if(strerrmsg!="")
                        {
                            //txtPartnumber.focus();
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                    {
                        return true;
                        
                        }
            }
        
        
        function fnChange(flag)
        {
        
               var strerrmsg="";
               fnGetGridElements();
           
              if(flag=="1")
              {
                  if(trimAll(txtRate.value)=="") 
                           txtRate.value="0";
                  if(trimAll(txtRate.value)==0) 
                          strerrmsg+="Rate must be greater than zero\n";  
                  if(trimAll(txtQty.value)=="") 
                      txtQty.value="0";
                 txtRate.focus();
               }
               else
               {     
                 if(trimAll(txtRate.value)=="") 
                    txtRate.value="0";
                   if(trimAll(txtQty.value)=="") 
                      txtQty.value="0";
                     if(trimAll(txtQty.value)==0) 
                      strerrmsg+="Qty must be greater than zero\n";  
                        else if(parseFloat(txtQty.value)!=0)
                     txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                     txtQty.focus(); 
                }
                
                
//                        // To be Commented
//                          
//                               if(!fnNDecimalRate(txtRate.value))
//                                strerrmsg+="Rate - 99999.99 \n";
//                               if(!fnNDecimalQty(txtQty.value))
//                                strerrmsg+="Qty - 999999.99 \n";
//                                
//                       // To be Commented                                
                        
                        if(trimAll(strerrmsg)=="")
                        {
                        
                          // To be Commented
                              txtRate.value=custRound(txtRate.value,RatePrecision);
                              txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                         // To be Commented
                              txtAmount.value=  parseFloat(txtRate.value) * parseFloat(txtQty.value);
                                txtAmount.value=custRound( txtAmount.value,RatePrecision);
                        }
                       if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                           else
                           {
                           
                                return true;
                            }
        }
        
 
            
//           function postBackHiddenField(hiddenFieldID)
//                     {
//            
//                           var hiddenField = $get(hiddenFieldID);
//                           if (hiddenField) {
//                                                hiddenField.value = (new Date()).getTime();
//                                                __doPostBack(hiddenFieldID,'');
//                                            }
//                             
//                                     }

function fnTest()
{
alert("test");
return false;
}
 function fnTest1()
{
alert("test1");
return false;
}                
                 function fnSelectItem()
                   {
      
                      fnGetGridElements();
                      var test = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_THIRDLEVEL_SECONDLEVEL_GV_IdeaGrid_ctl01_DDL_Partnumber_txtsearch");
                      txtPartnumber.value=test.value;
                      if(trimAll(txtPartnumber.value)=="")
                        {  
                            alert("Enter Part Number");
                            return false;
                        }
             
                       postBackHiddenField(ctrlhstr);
                    
                        return false;
                  }