 

 
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
    
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtStockInSPID;
  var txtQty;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var gv_ID;
  var txtQtyReceive;
  var txtDelFlg;
  var Hid_PopUp;
  var txt_Date;
  var txtUOMScale;
 function fnOpenPopUp()
     {
            txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid StockInward Date");
                return false;
            }
          window.open("../Search/GN_StockIn_Search.aspx?DtNm=SessSPST&DetailFieldNm=StockInSPID&chkRQ=0&ModIndex=1&Dt="+txt_Date.value);
    
     }
 function fnGetGridElements()
         {
                    txtPartnumber=document.getElementById(PageGridCtrl+"txt_Partnumber");
                    txtItem=document.getElementById(PageGridCtrl+"txt_Item");
                    txtItemId=document.getElementById(PageGridCtrl+"txt_ItemId");
                    txtStockInSPID=document.getElementById(PageGridCtrl+"txt_StockInSPID");
                    txtQty=document.getElementById(PageGridCtrl+"txt_Qty");
                    txtuom=document.getElementById(PageGridCtrl+"txt_uom");
                    txtuomid=document.getElementById(PageGridCtrl+"txt_uomid");
                    txtUOMScale=document.getElementById(PageGridCtrl+"txt_UOMScale");
                    txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
                    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                  
          }
         function fnGridValidate()
            {
            
                var strerrmsg="";
                fnGetGridElements();
                fnGridBtnCtrl(false, pageCtrlStr);
                         
                if(trimAll(txtPartnumber.value)=="") 
                strerrmsg+="Part Number\n";

                if(trimAll(txtItem.value)=="") 
                strerrmsg+="Item\n";


                if(trimAll(txtQty.value)=="") 
                strerrmsg+="Qty\n";


                if(parseFloat(txtQty.value)==0) 
                strerrmsg+="Qty must be greater than zero\n";

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    fnGridBtnCtrl(true, pageCtrlStr);
                    return false;
                }
                else
                {
                return true;

                }
            }
        
        
        function fnChange()
        {
            var strerrmsg="";
            fnGetGridElements();
            
            
             if(trimAll(txtQty.value)=="" || parseFloat(txtQty.value)==0) 
             strerrmsg+="Qty\n";
             
             
            if(trimAll(txtQty.value)=="") 
            txtQty.value="0.00";   
               
 
            if(parseFloat(txtQty.value)!=0)
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            txtQty.focus(); 
            
            fnreplacezero(txtQty);

           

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
        
 
        function fnSelectItem() {

            fnElements();
            fnGetGridElements();

            if (trimAll(txtPartnumber.value) == "") {
                alert("Enter Part Number");
                return false;
            }

            var Itemcode = new Array();
            var strtxt = txtPartnumber.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1)
            {
             txtPartnumber.value = Itemcode[0];
             var strParam = "";
                strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                strParam += fnconcat("BranchID", OleDbTypeInteger, "BranchID", 1);
                strParam += fnconcat("CustomerID", OleDbTypeInteger, txt_CustomerID.value, 1);
                strParam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 0);
                fnCallWS("STInService", strParam, "fn_GetItemData", "fn_RetItemDet")

            }
        }
                  
                  
             
                    
          function fn_RetItemDet(result)
            {

                fnGetGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                 if (stritems.length !=0)
                    {
                            txtItem.value = stritems[0];
                            txtItemId.value = stritems[1];
                            txtQty.value = stritems[2];
                            txtuom.value = stritems[3];
                            txtuomid.value = stritems[4];
                            txtUOMScale.value = stritems[5];
                          //  txtDelFlg.value=stritems[8];
                            fnreplacezero(txtQty);
      
                         
                    }
                    
            }