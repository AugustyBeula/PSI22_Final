
    var Destinationmasterctrl="IdeatecTransaction";
    var Destinationcontentholder="ContentPlaceHolder1";
    var Destinationctrlstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" + "FOURTHLEVEL" +"_" +"SECONDLEVEL" +"_";
    var DestinationctrlBasestr=Destinationmasterctrl +"_" + Destinationcontentholder+ "_" ;
    var DestinationctrlSecondstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" +"FOURTHLEVEL" +"_" ;
    var DestinationGridctrlstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

    var txt_desCustomer;
    var txt_desCustomerID;
       
    function fnGetDestinationGridElements()
    {
        txt_desCustomer=document.getElementById(DestinationGridctrlstr+"txt_desCustomer_txtsearch");
        txt_desCustomerID=document.getElementById(DestinationGridctrlstr+"txt_desCustomer_id");
        txtDesCustomerID=document.getElementById(DestinationGridctrlstr+"txt_desCustomerID");
        txt_desForm17=document.getElementById(DestinationGridctrlstr+"txt_desForm17");
    }
 
    function fnDestinationGridValidate()
    {

        var strerrmsg="";
        fnGetDestinationGridElements();
        fnGridBtnCtrl(false, Destinationctrlstr);
            
        if(trimAll(txt_desCustomerID.value)=="")
            strerrmsg+="Destination Customer \n";
        
        if(strerrmsg!="")
        {
            alert("Enter Valid Data for \n" +strerrmsg);
            fnGridBtnCtrl(true, Destinationctrlstr);
            return false;
        }
        else
            return true;
    }
        
    function fnDesCustSelectItem()
    {
        var strerrmsg="";
        fnGetDestinationGridElements();

            if(trimAll(txt_desCustomerID.value)=="")
            {
                   strerrmsg += "Destination Customer \n";
            }
//            else
//            {
//                txtDesCustomerID.value=txt_desCustomerID.value
//            }

            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                txt_desCustomerID.value="";
                return false;
            }
            
            var strParam="";
            strParam =fnconcat("CustomerID" , OleDbTypeInteger  ,txt_desCustomerID.value,1);
            strParam +=fnconcat("BranchID" , OleDbTypeInteger, "BranchID",0);
            fnCallWS("CustomerMergingService",strParam,"fn_GetDesCustomerData","fn_desCustDet")

    }
    
     function fn_desCustDet(result)
    {
         fnGetSourceGridElements();
         
         var strDesCustDet = result;
         var strCust=strDesCustDet.split("^");
         
         if(strCust.length !=0)
         {
            txt_desCustomer.value=strCust[0];
            txt_desCustomerID.value=strCust[1];
            txtDesCustomerID.value=strCust[1];
            txt_desForm17.value=strCust[2];
         }
         
    }




