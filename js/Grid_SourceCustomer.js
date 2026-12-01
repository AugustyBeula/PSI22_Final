// JScript File


    var Sourcemasterctrl="IdeatecTransaction";
    var Sourcecontentholder="ContentPlaceHolder1";
    var Sourcectrlstr=Sourcemasterctrl +"_" + Sourcecontentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
    var SourcectrlBasestr=Sourcemasterctrl +"_" + Sourcecontentholder+ "_" ;
    var SourcectrlSecondstr=Sourcemasterctrl +"_" + Sourcecontentholder+"_" +"THIRDLEVEL" +"_" ;
    var SourceGridctrlstr=Sourcemasterctrl + "_" + Sourcecontentholder+ "_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

    var txt_SourceCustomer;
    var txt_srcCustomerID;
    var txtSrcCustomerID;
    var txt_srcForm17;

    function fnGetSourceGridElements()
    {
        txt_srcCustomer=document.getElementById(SourceGridctrlstr+"txt_srcCustomer_txtsearch");
        txt_srcCustomerID=document.getElementById(SourceGridctrlstr+"txt_srcCustomer_id");
        txtSrcCustomerID=document.getElementById(SourceGridctrlstr+"txt_srcCustomerID");
        txt_srcForm17=document.getElementById(SourceGridctrlstr+"txt_srcForm17");
    }
    
    
    function fnSourceGridValidate()
    {

        var strerrmsg="";
        fnGetSourceGridElements();
        fnGridBtnCtrl(false, Sourcectrlstr);

        if(trimAll(txt_srcCustomerID.value)=="")
        strerrmsg+="Source Customer \n";

        if(strerrmsg!="")
        {
        alert("Enter Valid Data for \n" +strerrmsg);
        fnGridBtnCtrl(true, Sourcectrlstr);
        return false;
        }
        else
        return true;
    }

    function fnSrcCustSelectItem()
    {
        var strerrmsg="";
        fnGetSourceGridElements();

            if(trimAll(txt_srcCustomerID.value)=="")
            strerrmsg += "Source Customer \n";

            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                txt_srcCustomerID.value="";
                return false;
            }
            
            //txtSrcCustomerID.value= txt_srcCustomerID.value;
            
            var strParam="";
            strParam =fnconcat("CustomerID" , OleDbTypeInteger  ,txt_srcCustomerID.value,1);
            strParam +=fnconcat("BranchID" , OleDbTypeInteger, "BranchID",0);
            fnCallWS("CustomerMergingService",strParam,"fn_GetSrcCustomerData","fn_srcCustDet")
    }
    
    function fn_srcCustDet(result)
    {
         fnGetSourceGridElements();
         
         var strSrcCustDet = result;
         var strCust=strSrcCustDet.split("^");
         
         if(strCust.length !=0)
         {
            txt_srcCustomer.value=strCust[0];
            txt_srcCustomerID.value=strCust[1];
            txtSrcCustomerID.value=strCust[1];
            txt_srcForm17.value=strCust[2];
         }
         
    }