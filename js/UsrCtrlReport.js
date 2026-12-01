// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";
var pageCtrlRPUsrCtrl=masterctrl +"_" + contentholder+"_GRID_";
var pageCtrlStrDataList =pageCtrlRPUsrCtrl+"GVProperties_ctl01_";
var pageCtrlStrDataListControl =pageCtrlRPUsrCtrl+"GVProperties_ctl0";

var txt_PartNumber;
var txt_PartNumberID;
var txt_ItemName;
var txt_ItemNameID;
var hid_usrctrlPartNumber;
var hid_usrctrlItemName;
var hidItemID;
var cboPropertyGroup;
var GVProperties
    function fnUsrCtrlElements()
{
        
        txt_PartNumber = document.getElementById(pageCtrlRPUsrCtrl + "usrctrlPartNumber_txtsearch");
        txt_PartNumberID = document.getElementById(pageCtrlRPUsrCtrl + "usrctrlPartNumber_id");
        txt_ItemName = document.getElementById(pageCtrlRPUsrCtrl + "usrctrlItemName_txtsearch");
        txt_ItemNameID = document.getElementById(pageCtrlRPUsrCtrl + "usrctrlItemName_id");
        hid_usrctrlPartNumber = document.getElementById(pageCtrlRPUsrCtrl + "hid_usrctrlPartNumber");
        hid_usrctrlItemName = document.getElementById(pageCtrlRPUsrCtrl + "hid_usrctrlItemName");
        hidItemID = document.getElementById(pageCtrlRPUsrCtrl + "hidItemID");
        cboPropertyGroup = document.getElementById(pageCtrlRPUsrCtrl + "cboPropertyGroup");
        GVProperties = document.getElementById(pageCtrlRPUsrCtrl + "GVProperties");
    }
    
    function fnPartNumber()
    {
        
        fnUsrCtrlElements();
        
        txt_PartNumberID.value = document.getElementById(pageCtrlRPUsrCtrl + "usrctrlPartNumber_id").value; 
        var Itemcode = new Array();
        var strtxt = txt_PartNumber.value;
        Itemcode = strtxt.split(",");
        if (Itemcode.length > 1) {
            txt_PartNumber.value = Itemcode[0];
            if (Itemcode[2] == txt_PartNumberID.value) {
                txt_ItemName.disabled = false;
                txt_PartNumber.value = Itemcode[0];
                txt_ItemName.value = Itemcode[1];
                txt_ItemNameID.value = txt_PartNumberID.value;
                hid_usrctrlPartNumber.value = txt_PartNumber.value
                hid_usrctrlItemName.value = txt_ItemName.value
                hidItemID.value = txt_PartNumberID.value;
                txt_ItemName.disabled = true;
            }
        else {
            var r;
            r = confirm("Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nDo you want to switch to New Part No '" + Itemcode[3] + "' \nOK - CANCEL")

            if (r == true) {

                txt_ItemName.disabled = false;
                txt_PartNumberID.value = Itemcode[2];
                txt_PartNumber.value = Itemcode[3];
                txt_ItemName.value = Itemcode[4];
                txt_ItemNameID.value = txt_PartNumberID.value;
                hid_usrctrlPartNumber.value = txt_PartNumber.value
                hid_usrctrlItemName.value = txt_ItemName.value
                hidItemID.value = txt_PartNumberID.value;
                txt_ItemName.disabled = true;
                SearchList.fnGetPartno(txt_PartNumberID.value, fndirectresultNew)
            }
            else {
                txt_ItemName.disabled = false;
                txt_PartNumber.value = Itemcode[0];
                txt_ItemName.value = Itemcode[1];
                txt_ItemNameID.value = txt_PartNumberID.value;
                hid_usrctrlPartNumber.value = txt_PartNumber.value
                hid_usrctrlItemName.value = txt_ItemName.value
                hidItemID.value = txt_PartNumberID.value;
                txt_ItemName.disabled = true;
            }

            }
        }

        function fndirectresultNew(result) {

            fnUsrCtrlElements();
            //lblItemStock.innerText = "";
            var stritemdet = result;
            var stritems = stritemdet.split("^");
            if (stritems.length != 0) {
                txt_PartNumber.value = stritems[1];
                txt_PartNumberID.value = stritems[0];
                fnPartNumber();
            }
        }
        
//        if(trimAll(txt_ItemName.value)=="")
//        {
            
//        }
        
    }
    function fnItemName()
    {
        fnUsrCtrlElements();
        //txt_ItemNameID.value = document.getElementById(pageCtrlRPUsrCtrl+"usrctrlItemName_id").value; 
        hid_usrctrlItemName.value=txt_ItemName.value
        hidItemID.value=document.getElementById(pageCtrlRPUsrCtrl+"usrctrlItemName_id").value; 
    }
    
    function fnitemValidate()
    {
        fnUsrCtrlElements();
        txt_Param=document.getElementById(pageCtrlRPUsrCtrl+"usrctrlItemName_webfnparam");
        hid_usrctrlItemName.value =txt_ItemName.value;
        hid_usrctrlPartNumber.value="";
        //document.getElementById(pageCtrlRPUsrCtrl+"hid_usrctrlItemName").value=document.getElementById(pageCtrlRPUsrCtrl+"usrctrlItemName_webfnparam").value; 
    }

    function fnProperty()
    {
        //fnElements();
        postBackHiddenField(pageCtrlStr+"hid_usrctrlProperty");
//      txt_PartNumber.value=hid_usrctrlPartNumber.value;
//      txt_ItemName.value=hid_usrctrlItemName.value;
//      txt_ItemNameID.value=hidItemID.value;
//      txt_PartNumberID.value=hidItemID.value;
//      if(trimAll(txt_PartNumber.value)!="")
//      txt_ItemName.disabled=true;
    }
    function fnPartNumberValidate()
    {
        fnUsrCtrlElements();
        txt_ParamPart=document.getElementById(pageCtrlRPUsrCtrl+"usrctrlPartNumber_webfnparam");
        if(trimAll(txt_ParamPart.value)=="")
        if(trimAll(txt_PartNumber.value)=="")
        {
            hid_usrctrlPartNumber.value="";
            txt_PartNumberID.value="";
            txt_ItemName.value="";
            txt_ItemNameID.value="";
            txt_ItemName.disabled=false;
        }   
            
    }
    
//    function fnpropertyvalueValidate()
//    {
//        fnElements();
//        if(cboPropertyGroup.value!="-1")
//        {
//            var lbl_property=new Array();
//            var lbl_propertyValue=new Array();
//            var lbl_propertyvalue="";
//            for(inti=1;inti<=GVProperties.rows.length-1;inti++)
//            {
//                //lblname
//                //lbl_property[inti]=document.getElementById(pageCtrlStrDataList+"lblpropertyid").innerText);
//            }
//            for(inti=1;inti<=GVProperties.rows.length-1;inti++)
//            {
//                lbl_propertyValue[inti]=GVProperties.rows[inti](document.getElementById(pageCtrlStrDataList+"propertyvalue_webfnparam").value);
//            }
//            
//            for(inti=1;inti<=GVProperties.rows.length-1;inti++)
//            {
//                if(lbl_propertyValue[inti].document.Script.even.keyCode!="")
//                {
//                    
//                }
//            }
//            
//        }
//    }


        function fnpropertyValidate()
    {
            
            fnUsrCtrlElements();

            if(cboPropertyGroup.value!="-1")
            {
                var lbl_property=new Array();
                var lbl_propertyvalue="";
            }
            for(inti=0;inti<=GVProperties.innerText.split(String.fromCharCode(10)).length-1;inti++)
            {
                lbl_propertyvalue=document.getElementById(pageCtrlStrDataListControl+(inti+1)+"_propertyvalue_webfnparam");
                lbl_propertyvalue.value = "," + document.getElementById(pageCtrlStrDataListControl + (inti + 1) + "_lblpropertyid").innerText;
            }
        }
        
        function fnTextChange()
        {
            fnUsrCtrlElements();
            for(inti=0;inti<=GVProperties.innerText.split(String.fromCharCode(10)).length-1;inti++)
            {
                lbl_propertyvalue=document.getElementById(pageCtrlStrDataListControl+(inti+1)+"_propertyvalue_txtsearch");
                //lbl_propertyvalueid=document.getElementById(pageCtrlStrDataListControl+(inti+1)+"_propertyvalue_id");            
                propertyvaluetxt=document.getElementById(pageCtrlStrDataListControl+(inti+1)+"_propertyvaluetxt");
                if(lbl_propertyvalue.value=="")
                    propertyvaluetxt.value=""
                else
                    propertyvaluetxt.value=lbl_propertyvalue.value;
            }
        }
        
        function fnpropertyName()
        {
            fnUsrCtrlElements();
            for(inti=0;inti<=GVProperties.innerText.split(String.fromCharCode(10)).length-1;inti++)
            {
                lbl_propertyvalue=document.getElementById(pageCtrlStrDataListControl+(inti+1)+"_propertyvalue_txtsearch");
                lbl_propertyvalueid=document.getElementById(pageCtrlStrDataListControl+(inti+1)+"_propertyvalue_id");            
                propertyvaluetxt=document.getElementById(pageCtrlStrDataListControl+(inti+1)+"_propertyvaluetxt");
                if(lbl_propertyvalue.value=="")
                    propertyvaluetxt.value=""
                else
                    propertyvaluetxt.value=lbl_propertyvalue.value;
            }
        }
     

