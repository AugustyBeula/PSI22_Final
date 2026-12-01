// JScript File

 
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var usrctrlPartNumber;
  var usrctrlPartNumberid;
  var usrctrlItem;
  var usrctrlItemid;
  var hidPartNumber;
  var hidItem;
  var hidExecutive;
  var hidExecName;
  var usrctrlExec;
  var usrctrlExecid;
  var strCheckParam;
  var usrctrlCustomer;
  var hidCustomer;
  

        function fnElements()
        {    
            usrctrlPartNumber=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_txtsearch");
            usrctrlPartNumberid=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_id");
            usrctrlItem=document.getElementById(pageCtrlBaseStr+"usrctrlItem_txtsearch");
            usrctrlItemid=document.getElementById(pageCtrlBaseStr+"usrctrlItem_id");
            usrctrlItemidList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");
            usrctrlExec=document.getElementById(pageCtrlBaseStr+"usrctrlExec_txtsearch");
            usrctrlExecid=document.getElementById(pageCtrlBaseStr+"usrctrlExec_id");
            hidPartNumber=document.getElementById(pageCtrlBaseStr+"hidPartNumber");
            hidItem=document.getElementById(pageCtrlBaseStr+"hidItem");
            hidExecutive=document.getElementById(pageCtrlBaseStr+"hidExec");
            hidExecName=document.getElementById(pageCtrlBaseStr+"hidExecname");
         }
                
                
         function fnItemselected()
        {
            fnElements();
            var ItemPartNumber =new Array();
            var strSplitTxt=usrctrlItem.value;
            ItemPartNumber=strSplitTxt.split(",");
            usrctrlPartNumber.value = ItemPartNumber[1];
            usrctrlItem.value = ItemPartNumber[0];
            hidPartNumber.value = ItemPartNumber[1];
            hidItem.value =ItemPartNumber[0];
        }
        
        
          function fnItemselectedPart()
        {
            fnElements();
            var ItemPartNumber =new Array();
            var strSplitTxt=usrctrlPartNumber.value;
            ItemPartNumber=strSplitTxt.split(",");
            usrctrlPartNumber.value = ItemPartNumber[0];
            usrctrlItem.value = ItemPartNumber[1];
            hidPartNumber.value = ItemPartNumber[0];
            hidItem.value =ItemPartNumber[1];
           
        }
        
         function fnExecutiveSelected()
        {
            fnElements();           
            hidExecutive.value =usrctrlExecid.value;
            hidExecName.value =usrctrlExec.value; 
        }
         
        function fnMechanicSelected()
        {
          usrctrlCustomer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
          hidMechanic=document.getElementById(pageCtrlBaseStr+"hidMechanic");
          hidMechanic.value=usrctrlCustomer.value;
        }
         
         
        function fnSupplierSelected()
        {
        
          usrctrlSupplier=document.getElementById(pageCtrlBaseStr+"usrctrlSupplier_txtsearch");
          hidSupplier=document.getElementById(pageCtrlBaseStr+"hidSupplier");
          hidSupplier.value=usrctrlSupplier.value;
        
        }
        function fnCustomerSearch(flag)
        {
            if(flag==1)
                window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
            if(flag==2)
                window.open("../Masters/Customer.aspx?popup=1&custname=" + document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").value );
            if(flag==3)
                window.open("../Masters/Item.aspx?popup=1"); 
        }
  
        function fncustomerAssign(result)
        {
            var strMechid= result.split(":");
            hid_Mechanicid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txt_Mechanic=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
         
            hid_Mechanicid.value=strMechid[0];
            txt_Mechanic.value=strMechid[1];
         
            fnMechanicSelected();
        }
         
        