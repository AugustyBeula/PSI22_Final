// JScript File
    var masterctrl="IdeatecTransaction";
    var contentholder="ContentPlaceHolder1";
    var pageCtrlStr=masterctrl +"_" + contentholder+"_";
    var pageCtrlRPUsrCtr=masterctrl +"_" + contentholder+"_CustomerPropertyGRID_";
    var pageCtrlStrDataList =pageCtrlRPUsrCtr+"GVProperties_ctl01_";
    var pageCtrlStrDataListCont =pageCtrlRPUsrCtr+"GVProperties_ctl0";

    var txt_CustomerName;
    var txt_CustomerNameID;
    var hid_usrctrlCustomerName;
    var hidCustomerID;
    var cboPropertyGroup;
    var GVProperties;
    
        function fnUsrCtrlElement()
        {
            txt_CustomerName = document.getElementById(pageCtrlRPUsrCtr + "usrctrlCustName_txtsearch");
            txt_CustomerNameID = document.getElementById(pageCtrlRPUsrCtr + "usrctrlCustName_id");
            hid_usrctrlCustomerName=document.getElementById(pageCtrlRPUsrCtr+"hid_usrctrlCustName"); 
            hidCustomerID=document.getElementById(pageCtrlRPUsrCtr+"hidCustomerID"); 
            cboPropertyGroup=document.getElementById(pageCtrlRPUsrCtr+"cboPropertyGroup"); 
            GVProperties=document.getElementById(pageCtrlRPUsrCtr+"GVProperties"); 
        }

        function fnCustName()
        {
            
            fnUsrCtrlElement();
            hid_usrctrlCustomerName.value=txt_CustomerName.value
            hidCustomerID.value = document.getElementById(pageCtrlRPUsrCtr + "usrctrlCustName_id").value;
        }

        function fncustValidate()
        {
            fnUsrCtrlElement();
            txt_Param = document.getElementById(pageCtrlRPUsrCtr + "usrctrlCustName_webfnparam");
            hid_usrctrlCustomerName.value =txt_CustomerName.value;
        }

        function fnProperty()
        {
            postBackHiddenField(pageCtrlStr+"hid_usrctrlProperty");
        }


        function fnCustpropertyValidate()
        {
            fnUsrCtrlElement();

            if(cboPropertyGroup.value!="-1")
            {
                var lbl_property=new Array();
                var lbl_propertyvalue="";
            }
            for(inti=0;inti<=GVProperties.innerText.split(String.fromCharCode(10)).length-1;inti++)
            {
                lbl_propertyvalue=document.getElementById(pageCtrlStrDataListCont+(inti+1)+"_propertyvalue_webfnparam");
                lbl_propertyvalue.value ="," + document.getElementById(pageCtrlStrDataListCont+(inti+1)+"_lblpropertyid").innerText;
            }
        }

        function fnCustTextChange()
        {
            fnUsrCtrlElement();
            for(inti=0;inti<=GVProperties.innerText.split(String.fromCharCode(10)).length-1;inti++)
            {
                lbl_propertyvalue=document.getElementById(pageCtrlStrDataListCont+(inti+1)+"_propertyvalue_txtsearch");
                propertyvaluetxt=document.getElementById(pageCtrlStrDataListCont+(inti+1)+"_propertyvaluetxt");
                if(lbl_propertyvalue.value=="")
                    propertyvaluetxt.value=""
                else
                    propertyvaluetxt.value = lbl_propertyvalue.value;
            }
        }

        function fnCustpropertyName()
        {
            
            fnUsrCtrlElement();
            for(inti=0;inti<=GVProperties.innerText.split(String.fromCharCode(10)).length-1;inti++)
            {
                lbl_propertyvalue=document.getElementById(pageCtrlStrDataListCont+(inti+1)+"_propertyvalue_txtsearch");
                lbl_propertyvalueid=document.getElementById(pageCtrlStrDataListCont+(inti+1)+"_propertyvalue_id");            
                propertyvaluetxt=document.getElementById(pageCtrlStrDataListCont+(inti+1)+"_propertyvaluetxt");
                if(lbl_propertyvalue.value=="")
                    propertyvaluetxt.value = ""
                else
                    propertyvaluetxt.value = lbl_propertyvalue.value;
            }
        }


