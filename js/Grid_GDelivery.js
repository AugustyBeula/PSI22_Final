var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
    var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
    var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
    var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
    var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
    var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          

    var txtItem;
    var txtItemID;
    var txtQty;
    var txtUom;
    var txtDueDate;
    var txtPaymentDetailId;
    var txtDelFlg;
 
        function fnGetGridElements()
            {
            txtItem = document.getElementById(PageGridCtrl + "txt_Item");
                txtItemID=document.getElementById(PageGridCtrl+"txt_ItemID");
                txtQty = document.getElementById(PageGridCtrl + "txt_qty");
                txtUom = document.getElementById(PageGridCtrl + "txt_UOM");
                txtDueDate = document.getElementById(PageGridCtrl + "txt_DueDate");
                txtPaymentDetailId=document.getElementById(PageGridCtrl+ "txt_PaymentDetailId");
                txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
             }
            


        function fnGridValidate()
        {
          
                var strerrmsg="";
                fnGetGridElements();
                fnElements();
                fnGridBtnCtrl(false, pageCtrlStr);

                if(trimAll(txtItem.value)=="")
                    strerrmsg+="Item\n"; 

                if(trimAll(txtQty.value)=="")  
                    strerrmsg+="Qty \n";
                    
                if(trimAll(txtQty.value)!="")     
                if(trimAll(txtQty.value)=="0")  
                   strerrmsg+="Qty Should be Greated than Zero\n";    
                    

                if(trimAll(txtUom.value)=="") 
                    strerrmsg+="UOM\n";

                if(trimAll(cboType.value)==2)
                { 
                if(trimAll(txtDueDate.value)=="") 
                    strerrmsg+="Due Date\n";
                
                if(trimAll(txtDueDate.value)!="") 
                    {
                        var retval =validateDateddMMMyyyy(trimAll(txtDueDate.value));
                        if(retval==false) 
                            strerrmsg+="Due Date format DD-MMM-YYYY(01-Jan-2008)\n";
                    }
                
                if(trimAll(txtDate.value)!="" && trimAll(txtDueDate.value)!="" ) 
                if(fnCompareDt(txtDate.value,txtDueDate.value)==1)
                    strerrmsg+="General Delivery DueDate should be Greater than or Equal to Current Date\n";
                }
                if(strerrmsg!="")
                    {
                        //txtPartnumber.focus();
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        fnGridBtnCtrl(true, pageCtrlStr);
                        return false;
                    }
                else
                    {
                        return true;
                    }
            }
        
        
        function fnChange(flag)
            {
                
            }

 
 
                 
        function fnSelectItem()
            {
               
            }
                  
        