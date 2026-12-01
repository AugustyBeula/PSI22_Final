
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
  var txt_ChangeIndex;
  var btn_InvNo;
  var ddItem;
  var txtID;
  var txtNO;
  var SelItem; 
  var txt_CurrentQty;
  var txt_EnterableQty;
  var btn_Item;
  var taxpercent;
  var txt_FixedRate;
  var txt_AmountVat;
  var chk_Vat2;
  var txtPartnumberid;
  var pnlFOURTHLEVEL;
  var txt_CR
  
 function fnGeneral()
 {
 
 }
 
 function fnOpenPopUp()
     {
     
            cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
            txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
            cboTax=document.getElementById(pageCtrlBaseStr+"cboTax");
            ChkIsVat=document.getElementById(pageCtrlBaseStr+"ChkIsVat");
            hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
            hidservicetaxyesno=document.getElementById(pageCtrlBaseStr+"hidservicetaxyesno");
            hidservicetaxpercent=document.getElementById(pageCtrlBaseStr+"hidservicetaxpercent");
            
            var IsVat;
            
            if (ChkIsVat.checked==true)
                IsVat = 1;
            else
                IsVat = 0;
                
            
            if(IsVat == 0 && cboTax.value == "-1")
               {
                    alert("Select tax and try again");
                    return false;                
               }
               
            if(hidcustomerid.value=="")
            {
                    alert("Select Customer and try again");
                    return false;                
            }
            
            
              switch(cboBillAgainst.value)
            {
                case "1":
                    window.open("../Search/InvoiceDirectItemSearch.aspx?DtNm=SessSI&DetailFieldNm=InvDetailId&ModIndex=2&chkRQ=1&customerid=" + hidcustomerid.value + "&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value );
                    break;
                case "2":    
                    window.open("../Search/GN_SalesInvoiceSOSearch.aspx?dtnm=SessSI&tgnm=sr_SalesInvoice_SO&dtfieldnm=Item_DetailId_id&pkfieldnm=IA09__SaleOrderDetailID&uomscale=IA12__Scale&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value + "&customerid=" + hidcustomerid.value);
                    break;
                case "3":
                    window.open("../Search/SalesInvoiceDCSSearch.aspx?dtnm=SessSI&tgnm=sr_SalesInvoice_DC&dtfieldnm=Item_DetailId_id&pkfieldnm=IA10__DCSaleDetailID&uomscale=IA13__Scale&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value + "&customerid=" + hidcustomerid.value);
                    break;
                case "4":
                    window.open("../Search/GN_SalesInvoiceJobSearch.aspx?dtnm=SessSI&tgnm=sr_SalesInvoice_JOB&dtfieldnm=ID&pkfieldnm=IA00__JobID&uomscale=IA06__Scale&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value + "&servicetaxpercent=" + hidservicetaxpercent.value + "&servicetaxyesno=" + hidservicetaxyesno.value + "&customerid=" + hidcustomerid.value);
                    break;  
                    
            }
            
            
            
            
     }
     
     
   function fnTruncateDecimal(textbox)
  {
  
    if (textbox.value!="")
    {
        var fx = parseFloat(textbox.value)
        //textbox.value= fx.toFixed(2);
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
         
         
            function fnaggrid()
                {
                    fnGetGridElements()
                    fnElements();
             
                         
                    
            cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
            cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
            txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
            pLabour=document.getElementById(pageCtrlBaseStr+"pLabour");
            btnnewitem=document.getElementById(pageCtrlBaseStr+"btnnewitem"); 
            btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase"); 
            btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
            pnlFOURTHLEVEL=document.getElementById(pageCtrlBaseStr+"pnlFOURTHLEVEL");
            invtypechange();
            
            fncolorgrid()
            
            
            if (cboBillAgainst.value=="1")
            {
                txtReference.disabled = true;                
               if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
                {
                    document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "none";     
                    document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";
                }
                else
                {
                    document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "table-cell";     
                     document.getElementById(pageCtrlBaseStr+"btnSearch").style.display ="table-cell";  
                }
            }
            else
            {
                txtReference.disabled = false;
                btnnew.style.display = "none";
                 if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
                 {
                    document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";                 
                 }
            }
          var gv_ID1=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
          var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat")
          
          
          if (chk_Vat.checked == false)
          {
                if (gv_ID1!= null)
                   {
                        for(i=0;i<gv_ID1.rows.length;i++)
                        {
                            gv_ID1.rows(i).cells(gv_ID1.rows(i).cells.length-5).style.display="none";
                   
                        }                      
                    }
          }
          else
          {
                if (gv_ID1!= null)
                   {
                        for(i=0;i<gv_ID1.rows.length;i++)
                        {
                            gv_ID1.rows(i).cells(gv_ID1.rows(i).cells.length-5).style.display="table-cell";
                   
                        }                      
                    }
          
          }
          
          if (cboBillAgainst.value=="4")
            {
                pLabour.style.display="table-cell";
            }
            else
            {
                pLabour.style.display="none";
               
            }
            
            if (cboBillAgainst.value=="1")
            {
                pnlFOURTHLEVEL.style.display="table-cell";
            }
            else
            {
                pnlFOURTHLEVEL.style.display="none";
               
            }
          
          if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
          {
            cboStockPoint.disabled=false;          
          }
          else
          {
            cboStockPoint.disabled=true;          
          }
           
                    if(cboBillAgainst.value=="1")
                        {
                            btn_Item.style.display="table-cell"
                            
                            if(gv_ID!=null)
                                {
                                    for(i=0;i<gv_ID.rows.length;i++)
                                        {
                                            gv_ID.rows(i).cells(0).style.display="none";
                                            gv_ID.rows(i).cells(2).style.display="none";
                                            gv_ID.rows(i).cells(4).style.display="table-cell";
                                        }
                                     
                                }
                        }
                    else
                        {
                          btn_Item.style.display="none"
                            if(gv_ID!=null)
                                {
                                    for(i=0;i<gv_ID.rows.length;i++)
                                        {
                                            gv_ID.rows(i).cells(0).style.display="table-cell";
                                            gv_ID.rows(i).cells(2).style.display="table-cell";
                                            gv_ID.rows(i).cells(4).style.display="none";
                                        }
                                }
                        }
                        
                        
                       
             }       
      
 
     
     
 function fnGetGridElements()
         {
                    txtPartnumber=document.getElementById(Gridctrlstr+"DDL_PN_txtsearch");
                    txtPartnumberid=document.getElementById(Gridctrlstr+"DDL_PN_id");
                    txtItem=document.getElementById(Gridctrlstr+"txt_Item");
                    txtItemId=document.getElementById(Gridctrlstr+"txt_ItemId");
                    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
                    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
                    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
                    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
                    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
                    txt_IDisPer=document.getElementById(Gridctrlstr+"txt_IDisPer");
                    txt_SaleRate=document.getElementById(Gridctrlstr+"txt_SaleRate");
                    txt_CDisPer=document.getElementById(Gridctrlstr+"txt_CDisPer");
                    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
                    txtNO=document.getElementById(Gridctrlstr+"txt_NO");
                    txtID=document.getElementById(Gridctrlstr+"txt_ID");
                    ddItem=document.getElementById(Gridctrlstr+"dd_Item_DetailId");
                    txt_CurrentQty=document.getElementById(Gridctrlstr+"txt_CurrentQty");
                    btn_Item=document.getElementById(Gridctrlstr+"btn_Itm");
                     txt_EnterableQty=document.getElementById(Gridctrlstr+"txt_EnterableQty");
                     btn_InvNo=document.getElementById(Gridctrlstr+"btn_InvNo");
                     
                     taxpercent=document.getElementById(pageCtrlBaseStr+"taxpercent")
                     txt_FixedRate=document.getElementById(Gridctrlstr+"txt_FixedRate");
                     txt_AmountVat=document.getElementById(Gridctrlstr+"txt_AmountVat");
                     chk_Vat2= document.getElementById(pageCtrlBaseStr+"chkIsVat")
                     txt_CR=document.getElementById(Gridctrlstr+"txt_CR");
          }
    
function fnGridValidate()
            {
         
                     var strerrmsg="";
                     fnGetGridElements();
                    
                    
                    var cboBillAgainst2=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
                    var hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
                    hidpb=document.getElementById(pageCtrlBaseStr+"hidpb");
                    hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
                   
                   if(hidcustomerid.value=="")
                    {
                        strerrmsg+="Customer\n";
                    
                    }
                   
                                    
                    
                    if (cboBillAgainst2.value != "1")
                    {
                                            
                        if (trimAll(txtNO.value)=="0")
                            strerrmsg+="No\n";
                        
                        if(ddItem.value=="")
                            strerrmsg+="Item\n";
                     } 
                     else
                     {  
                        txtNO.value= 0;   
                       if(trimAll(txtPartnumberid.value)=="") 
                        strerrmsg+="Part Number\n";
                     }  
                    
                                               
                        if(parseFloat(txt_SaleRate.value)==0 || trimAll(txt_SaleRate.value)=="") 
                        strerrmsg+="Sale Rate should be greater than zero\n";
                        
                        if(parseFloat(txt_FixedRate.value)==0 || trimAll(txt_FixedRate.value)=="") 
                        strerrmsg+="Fixed Rate should be greater than zero\n";
                        
                        if(parseFloat(txtRate.value)==0 || trimAll(txtRate.value)=="") 
                        strerrmsg+="Rate should be greater than zero\n";
                    
                     
                        if(parseFloat(txtQty.value)==0 || trimAll(txtQty.value)=="") 
                            strerrmsg+="Qty should be greater than zero\n";
                    
                  
                     if(parseFloat(txtAmount.value)==0 || trimAll(txtAmount.value)=="") 
                       strerrmsg+="Amount should be greater than zero\n";

                    if(parseFloat(txt_IDisPer.value)>99.99)
                            strerrmsg+="Item Discount > 100\n";
                    
                                      
                    if(parseFloat(txt_CDisPer.value)>99.99)
                            strerrmsg+="Customer Discount > 100\n";
                             
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                    {
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txt_SaleRate);
                        fnTruncateDecimal(txt_IDisPer);
                        fnTruncateDecimal(txt_CDisPer);
                        fnTruncateDecimal(txt_FixedRate);
                        fnTruncateDecimal(txtQty);
                        fnTruncateDecimal(txt_AmountVat)
                        return true;
                    }
                        
            }
        
        
        function fnChange()
        {
        
           var strerrmsg="";
           fnGetGridElements();
           
            fnTruncateDecimal(txtAmount);
            fnTruncateDecimal(txtRate);
            fnTruncateDecimal(txt_SaleRate);
            fnTruncateDecimal(txt_IDisPer);
            fnTruncateDecimal(txt_CDisPer);
            fnTruncateDecimal(txt_FixedRate);
            fnTruncateDecimal(txtQty);       
            fnTruncateDecimal(txt_AmountVat)
           
           
            var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");
              if(trimAll(txtRate.value)=="") 
                         txtRate.value="0.00"
                                       
               if(trimAll(txtQty.value)=="") 
                        txtQty.value="0.00"
                        
                       // txtRate.value=custRound(txtRate.value,2);
                        
                        
                           if(parseFloat(txtQty.value)!=0)
                      txtQty.value=custRound(txtQty.value,txtUOMScale.value);
                        
                        if(trimAll(strerrmsg)=="")
                        {
                            
                            var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value)))
                            txtAmount.value = salerate  * parseFloat(txtQty.value)
                         //    txtAmount.value=custRound(txtAmount.value,2);         
                            txt_SaleRate.value = salerate;
                           //  txt_SaleRate.value=custRound(txt_SaleRate.value,2);
                                                       
                        }
                  
                  
                        fnTruncateDecimal(txtAmount);
                        fnTruncateDecimal(txtRate);
                        fnTruncateDecimal(txt_SaleRate);
                  
                  
                  
                               fnreplacezero(txtAmount);
                               fnreplacezero(txtRate);
                               fnreplacezero(txt_SaleRate);
                               fnreplacezero(txt_IDisPer);
                               fnreplacezero(txt_CDisPer);
                               fnreplacezero(txt_FixedRate);
                               fnreplacezero(txtQty);       
                               fnreplacezero(txt_AmountVat)
                  
                  
                  
                  
                  
                  
                  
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
        
        fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnTruncateDecimal(txt_IDisPer);
    fnTruncateDecimal(txt_CDisPer);
    fnTruncateDecimal(txt_FixedRate);
    fnTruncateDecimal(txtQty);
     fnTruncateDecimal(txt_AmountVat);
        
        
        txtRate.value = parseFloat(txt_SaleRate.value) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value));
        // txtRate.value=custRound(txtRate.value,2);
        fnChange();
   }
   
   function changefixedrate()
   {
                    fnGetGridElements();
                     
                     
                     fnTruncateDecimal(txtAmount);
                    fnTruncateDecimal(txtRate);
                    fnTruncateDecimal(txt_SaleRate);
                    fnTruncateDecimal(txt_IDisPer);
                    fnTruncateDecimal(txt_CDisPer);
                    fnTruncateDecimal(txt_FixedRate);
                    fnTruncateDecimal(txtQty);
                     fnTruncateDecimal(txt_AmountVat);
                     
                     txt_CR.value = "2"
                      txt_FixedRate.style.backgroundColor="0EDA9E";
                     
                    if(chk_Vat2.checked==true)
                    {
                       
                        txtRate.value= parseFloat(txt_FixedRate.value) / (1 + (parseFloat(txt_AmountVat.value)/100))
                        
                        fnTruncateDecimal(txtRate);
                    }
                    else
                    {
                        if (parseFloat(taxpercent.value)==0 || taxpercent.value =="")
                        {
                            alert("Select tax first and try again");
                            txt_FixedRate.value="0.00";
                            return false;
                        }
                        txtRate.value= parseFloat(txt_FixedRate.value) / (1 + (parseFloat(taxpercent.value)/100))
                        fnTruncateDecimal(txtRate);
                    }
                    
                    fnChange();
   
   }
        
   function fnNewItem(result)
  {
    var strItemid= result.split(":");
    txtPartnumber=document.getElementById(Gridctrlstr+"DDL_PN_txtsearch");
    txtPartnumber.value=strItemid[1];
    txtPartnumberid=document.getElementById(Gridctrlstr+"DDL_PN_id");
    txtPartnumberid.value=strItemid[0];
    fnSelectItem(3);
  }
                 
         function fnSelectItem(selIndex)
                   {
                             
                     fnGetGridElements();
                      
                        txt_ChangeIndex.value=selIndex;
                                               
                        if(selIndex==1)
                        {
                         if(trimAll(txtNO.value)=="")
                            {  
                                alert("Enter Number");
                                return false;
                            }
                    
                         }
                         
                         
                         if(selIndex==2)
                         {
                           if(trimAll(txtNO.value)=="0")
                            {  
                                alert("Enter Number");
                                return false;
                            }
                            if(ddItem.value=="-1" || ddItem.value=="")
                            {  
                                alert("Select an Item");
                                return false;
                            }
                    
                         }
                         
                       if(selIndex==3)
                         {
                          if(trimAll(txtPartnumberid.value)=="")
                            {  
                                alert("Enter Part Number");
                                return false;
                            }
                           else
                           {
                           
                                fnElements();
                                 
                                                                
                                 var isvat = 1;                               
                                 
                                 if (ChkIsVat.checked==false)    
                                     isvat = 0;
                                
                                var detpn = new Array();
                                var txt=txtPartnumber.value;
                                detpn = txt.split(",");
                                txtPartnumber.value = detpn[0];                            
                                
                                InvoiceService.GetItemData(detpn[0],hidcustomerid.value,txtDate.value,isvat,cboTax.value,directresult)
                           }
                    
                         } 
                            var cboBillAgainst2=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
                           
                           if(cboBillAgainst2.value != 1)  
                            postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
                 }


function directresult(result)
{

    fnGetGridElements();
    
    var txt_Taxid = document.getElementById(Gridctrlstr+"txt_Taxid");
    var txt_UOMScale= document.getElementById(Gridctrlstr+"txt_UOMScale");
    var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride");    
    var res = result;
    var det = res.split("^");
    
if (det.length !=0)
{

    fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnTruncateDecimal(txt_IDisPer);
    fnTruncateDecimal(txt_CDisPer);
    fnTruncateDecimal(txt_FixedRate);
    fnTruncateDecimal(txtQty);
     fnTruncateDecimal(txt_AmountVat);
    
    if(rateover.value=="0")
    {       
        txtRate.disabled=true;
        txt_SaleRate.disabled=true;
        txt_IDisPer.disabled=true;
        txt_CDisPer.disabled=true;
        txt_FixedRate.disabled=true;
        
        txt_FixedRate.className="txtbox_bold";
        txtRate.className="txtbox_bold";
        txt_SaleRate.className="txtbox_bold";
        txt_IDisPer.className="txtbox_bold";
        txt_CDisPer.className="txtbox_bold";
        
    } else
    {       
        txtRate.disabled=false;
        txt_SaleRate.disabled=false;
        txt_IDisPer.disabled=false;
        txt_CDisPer.disabled=false;
        txt_FixedRate.disabled=false; 
        
         txt_FixedRate.className="txtbox";
        txtRate.className="txtbox";
        txt_SaleRate.className="txtbox";
        txt_IDisPer.className="txtbox";
        txt_CDisPer.className="txtbox";   
    }
    
    
    txtRate.value = det[0];
    txt_SaleRate.value = det[1];
    txt_IDisPer.value = det[2];
    txt_CDisPer.value = det[3];
    txt_FixedRate.value = det[4];
    txtItemId.value = det[5];
    txtuom.value = det[6];
    txtuomid.value = det[7];
    txt_UOMScale.value = det[8];
    txtQty.value = det[9];
    txtAmount.value = det[10];
    txtItem.value = det[11];
    txt_AmountVat.value = det[12];
    txt_Taxid.value = det[13];
    txt_CR.value =det[14];
    
    if(det[14]=="1")
    {
        txt_FixedRate.style.backgroundColor="EFBB6A";
        txt_IDisPer.disabled=true;
        txt_CDisPer.disabled=true;
        txt_IDisPer.className="txtbox_bold";
        txt_CDisPer.className="txtbox_bold";
    }
    else
    {
        txt_FixedRate.style.backgroundColor="white";
        if (rateover.value=="1")
        {        
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";
        }
    }
    
    fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnTruncateDecimal(txt_IDisPer);
    fnTruncateDecimal(txt_CDisPer);
    fnTruncateDecimal(txt_FixedRate);
    fnTruncateDecimal(txtQty);
     fnTruncateDecimal(txt_AmountVat)
    
    fnreplacezero(txtAmount);
    fnreplacezero(txtRate);
   fnreplacezero(txt_SaleRate);
   fnreplacezero(txt_IDisPer);
   fnreplacezero(txt_CDisPer);
   fnreplacezero(txt_FixedRate);
   fnreplacezero(txtQty);   
    fnreplacezero(txt_AmountVat)
}
    
}

function clearboxes()
{

    fnGetGridElements();
    
    var txt_Taxid = document.getElementById(Gridctrlstr+"txt_Taxid");
    var txt_UOMScale= document.getElementById(Gridctrlstr+"txt_UOMScale");

    txtRate.value = "";
    txt_SaleRate.value = "";
    txt_IDisPer.value = "";
    txt_CDisPer.value ="";
    txt_FixedRate.value = "";
    txtItemId.value = "";
    txtuom.value = "";
    txtuomid.value = "";
    txt_UOMScale.value = "";
    txtQty.value = "";
    txtAmount.value = "";
    txtItem.value = "";
    txt_AmountVat.value = "";
    txt_Taxid.value = "";
    txt_FixedRate.style.backgroundColor="white";
    
    txtPartnumber=document.getElementById(Gridctrlstr+"DDL_PN_txtsearch");
    txtPartnumber.value="";
    txtPartnumberid=document.getElementById(Gridctrlstr+"DDL_PN_id");
    txtPartnumberid.value="";

}


function validatepartnumber()
{

       fnElements();
       fnGetGridElements();        
         
                                 
     var strerrmsg = "";
     
      if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
      {
        strerrmsg+="Customer\n";       
      }
     
     var isvat = 1                               
     if (ChkIsVat.checked==false)    
        {
            isvat = 0
            
            if(trimAll(cboTax.value)=="-1")
            strerrmsg+="Tax\n";
        }

    if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
    if(fnCompareDt(txtDate.value,hid_Date.value)==1)
        strerrmsg+="Invoice Date should be Less than or Equal to Current Date\n";
    
    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        return false;
    }
    else
    {       
        return true;
    }

}


function fncolorgrid()
{
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    if (gv_ID!= null)
    {
        for(i=0;i<gv_ID.rows.length;i++)
        {            
            if (gv_ID.rows(i).cells(21).innerText == "1")
                gv_ID.rows(i).cells(9).style.backgroundColor="EFBB6A";
                
             if (gv_ID.rows(i).cells(21).innerText == "2")
                gv_ID.rows(i).cells(9).style.backgroundColor="0EDA9E";
        }
        
        fnGetGridElements();
    
        if(txt_CR.value=="1")
        {
            txt_FixedRate.style.backgroundColor="EFBB6A";
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        }
        else if(txt_CR.value=="0")
        {
            txt_FixedRate.style.backgroundColor="white";
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";
        }
        
        else if(txt_CR.value=="2")
        {
            txt_FixedRate.style.backgroundColor="0EDA9E";
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";
        }
    }
    
    
     fnreplacezero(txt_IDisPer);
     fnreplacezero(txt_CDisPer);
}


function fnFormatGrid()
        {
        
            var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
              var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
            var hidGridFormatLabour=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatLabour");
              if(trimAll(hid_GridFormat.value)!="")
              {
                var strData =hid_GridFormat.value; 
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
              }
              
              if(trimAll(hidGridFormatLabour.value)!="")
              {
                var strData =hidGridFormatLabour.value; 
                fnFormatIdeaGrid(pageCtrlStrLabour+"GV_IdeaGrid",strData,2);
              }
              
              fnaggrid();
              assigndate();
              fncolorgrid();
              fnload(1);
              }