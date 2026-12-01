
// JScript File

 var transactionctrl="IdeatecTransaction";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlstr=transactionctrl +"_" + contentholder+"_";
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
  var usrctrlpartnumberlstItems;
  

            function fnElements()
                {   
                       usrctrlPartNumber=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_txtsearch");
                       usrctrlPartNumberid=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_id");
                       usrctrlpartnumberlstItems=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_lstitems");
                       usrctrlItem=document.getElementById(pageCtrlBaseStr+"usrctrlItem_txtsearch");
                       usrctrlItemid=document.getElementById(pageCtrlBaseStr+"usrctrlItem_id");
                       usrctrlItemidList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");
                       usrctrlExec=document.getElementById(pageCtrlBaseStr+"usrctrlExec_txtsearch");
                       usrctrlExecid=document.getElementById(pageCtrlBaseStr+"usrctrlExec_id");
                       hidPartNumber=document.getElementById(pageCtrlBaseStr+"hidPartNumber");
                       hidItem=document.getElementById(pageCtrlBaseStr+"hidItem");
                       hidExecutive=document.getElementById(pageCtrlBaseStr+"hidExec");
                       hidExecName=document.getElementById(pageCtrlBaseStr+"hidExecname");
                       hidItemID=document.getElementById(pageCtrlBaseStr+"hidItemID");
                }
                
                
         function fnItemselected()
        {
            fnElements();
            var ItemPartNumber =new Array();
            var strSplitTxt=usrctrlItem.value;
            ItemPartNumber=strSplitTxt.split(",");
            //usrctrlPartNumber.value = ItemPartNumber[1];
            usrctrlItem.value = ItemPartNumber[0];
            //hidPartNumber.value = ItemPartNumber[1];
            hidItem.value =ItemPartNumber[0];
        }
        
        
         
           function fnItemselectedPart()
        {
           
            fnElements();
            usrctrlItem.disabled = false; 
            var ItemPartNumber =new Array();
            var strSplitTxt=usrctrlPartNumber.value;
            ItemPartNumber=strSplitTxt.split(",");
            usrctrlPartNumber.value = ItemPartNumber[0];
            usrctrlItem.value = ItemPartNumber[1];
            hidPartNumber.value = ItemPartNumber[0];
            hidItem.value =ItemPartNumber[1];
            hidItemID.value=usrctrlPartNumberid.value;
            usrctrlItem.disabled = true;
            
        }
        
         function fnPartNumberValidate()
        {
            fnElements();
            txt_ParamPart=document.getElementById(pageCtrlBaseStr+"usrctrlPartNumber_webfnparam");
            if(trimAll(txt_ParamPart.value)=="")
            if(trimAll(usrctrlPartNumber.value)=="")
            {
                hidPartNumber.value="";
                hidItem.value="";
                hidItemID.value="";
                usrctrlPartNumberid.value="";
                usrctrlItem.value="";
                usrctrlItemid.value="";
                txt_ItemList=document.getElementById(pageCtrlBaseStr+"usrctrlItem_lstitems");
                txt_ItemList.disabled=false;
                usrctrlItem.disabled=false;
                
            }   
                
        }
        
        
        
        function fnExecutiveValidate()
        {
       
         fnElements();
           
             ExecutiveName=document.getElementById(pageCtrlBaseStr+"usrctrlExec_txtsearch")
            if (trimAll(ExecutiveName.value) == "")
            {
            hidExecutive.value = "";
            hidExecName.value = ""; 
            }
        }
        
        
        
         function fnExecutiveSelected()
        {
        
            fnElements();
            var strExecutive =document.getElementById(pageCtrlBaseStr+"usrctrlExec_txtsearch").value;
            var strSplit=strExecutive.split(",")
            var ExecutiveName= strSplit[0];
            document.getElementById(pageCtrlBaseStr+"usrctrlExec_txtsearch").value=ExecutiveName;

            hidExecutive.value =usrctrlExecid.value;
            hidExecName.value =ExecutiveName; 
        }
         
         
    function fnCustomerValidate() {     
       
       // fnElements();
        txtCustParm = document.getElementById(pageCtrlBaseStr + "usrctrlCustomer_txtsearch");
         hidCustomer=document.getElementById(pageCtrlBaseStr+"hidCustomer");
        if (trimAll(txtCustParm.value) == "")           
            hidCustomer.value = "";

    }
        function fnCustomerSelected()
        {
       
          usrctrlCustomer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
          hidCustomer=document.getElementById(pageCtrlBaseStr+"hidCustomer");
          hidCustomer.value=usrctrlCustomer.value;
        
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
            var strCustomerid= result.split(":");
            hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
            txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
         
            hid_customerid.value=strCustomerid[0];
            txt_Customer.value=strCustomerid[1];
         
            fnCustomerSelected();
        }
        function  fnTypechange(flag)
        {
//            cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
            cbochargetype=document.getElementById(pageCtrlBaseStr+"cbochargetype");
            lblChargeType=document.getElementById(pageCtrlBaseStr+"lblChargeType");
//            chkReportType=document.getElementById(pageCtrlBaseStr+"chkReportType");
//            hidoption = document.getElementById(pageCtrlBaseStr+"hidoption");
//            hidoption.value = 0;
//            if(flag==1)
//            { 
//                if(chkReportType.checked==true)
//                {
//                    if(cboBillAgainst.value == 2 || cboBillAgainst.value == 3)
//                    { 
                        cbochargetype.style.display = "none"; 
                        lblChargeType.style.display = "none"; 
//                    }  
//                    else if(cboBillAgainst.value == 5)
//                    {
//                        hidoption.value=2;
//                        cbochargetype.value=2;
//                        cbochargetype.disabled=true;
//                        cbochargetype.style.display = "table-cell"; 
//                        lblChargeType.style.display = "table-cell"; 
//                    
//                    } 
//                    else
//                    {
//                       cbochargetype.value=0; 
//                       cbochargetype.disabled=false;
//                       cbochargetype.style.display = "table-cell"; 
//                       lblChargeType.style.display = "table-cell";
//                       
//                    }
//                 }
//                 else
//                 {
//                    cbochargetype.style.display = "none"; 
//                    lblChargeType.style.display = "none"; 
//                    cbochargetype.value=0;      
//                 }    
//              
//                
//            }
//            else if(flag==3)
//            { 
//                if(chkReportType.checked==true)
//                {
//                    if(cboBillAgainst.value == 2 || cboBillAgainst.value == 3)
//                    { 
//                        cbochargetype.style.display = "none"; 
//                        lblChargeType.style.display = "none"; 
//                    }  
//                    else
//                    {
//                       //cbochargetype.value=0; 
//                       cbochargetype.style.display = "table-cell"; 
//                       lblChargeType.style.display = "table-cell";
//                       
//                    }
//                 }
//                 else
//                 {
//                    cbochargetype.style.display = "none"; 
//                    lblChargeType.style.display = "none"; 
//                    cbochargetype.value=0;      
//                 }    
//              
//                
//            }
//            else
//            {
//                 if(cboBillAgainst.value == 2 || cboBillAgainst.value == 3)
//                
//                { 
//                    cbochargetype.style.display = "none"; 
//                    lblChargeType.style.display = "none"; 
//                } 
//                else 
//                {
//                   cbochargetype.style.display = "table-cell"; 
//                   lblChargeType.style.display = "table-cell";
//                   
//                }
//                
//            
//            
//            
//            }
        }
         
        function fnchkchange(flag)
        {
      
        fnElements();
        chkReportType=document.getElementById(pageCtrlBaseStr+"chkReportType");
            cbochargetype=document.getElementById(pageCtrlBaseStr+"cbochargetype");
            lblChargeType=document.getElementById(pageCtrlBaseStr+"lblChargeType");
//            
//            if(chkReportType.checked==true)
//            {
//                if(flag==1)
//                {
//                    fnTypechange(3);
//                }
//                else
//                {
//                    fnTypechange(1);
//                }
//                
//            }    
//            else
//            {
                cbochargetype.style.display = "none"; 
                lblChargeType.style.display = "none"; 
                cbochargetype.vaue=0;  
                if(chkReportType.checked==true)
                {
                usrctrlPartNumber.disabled=false;
                usrctrlpartnumberlstItems.disabled=false;
                }
                else
                 {
                usrctrlPartNumber.disabled=true;
                usrctrlpartnumberlstItems.disabled=true;
                }
//            }     
        } 
        


function fnproformainvvoucherdate()
{

    strerrmsg=""
    var hid_CurrDt=document.getElementById(ctrlstr+"hidCurrDt");
    var txt_Date=document.getElementById(ctrlstr+"txtDateFrom");     
    var txt_DateTo=document.getElementById(ctrlstr+"txtDateTo");     
    var usrctrlVoucherNoFrm = document.getElementById(pageCtrlBaseStr + "txtVoucherFrom");
    var usrctrlVoucherNoTo = document.getElementById(pageCtrlBaseStr + "txtVoucherTo");
     if (trimAll(txt_Date.value)=="")
        strerrmsg+="Date From\n";
    if (trimAll(txt_DateTo.value)=="")
        strerrmsg+="Date To\n";     
    if(trimAll(txt_Date.value)!="" && trimAll(txt_DateTo.value)!="") 
    {
       if(fnCompareDt(txt_Date.value,hid_CurrDt.value)==1)
          strerrmsg="Date From should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_DateTo.value,hid_CurrDt.value)==1)
               strerrmsg="Date To should be Less than or equal to Current Date\n";
       else if(fnCompareDt(txt_Date.value,txt_DateTo.value)==1)
               strerrmsg="Date From should be less than Date To\n";
          
    } 
    if(trimAll(usrctrlVoucherNoFrm.value)!="" && trimAll(usrctrlVoucherNoTo.value)!="") 
    {   
     if (parseInt(usrctrlVoucherNoFrm.value) > parseInt(usrctrlVoucherNoTo.value))
        strerrmsg=("Voucher No From Should be less than Voucher No To");
      
      }    
    if(strerrmsg!="")
    {
        alert(strerrmsg);
        return false;
    }
    else
    {
    return true;
}
}
