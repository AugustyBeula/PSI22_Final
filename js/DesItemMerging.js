
var Destinationmasterctrl="IdeatecTransaction";
var Destinationcontentholder="ContentPlaceHolder1";
var Destinationctrlstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" + "FOURTHLEVEL" +"_" +"SECONDLEVEL" +"_";
var DestinationctrlBasestr=Destinationmasterctrl +"_" + Destinationcontentholder+ "_" ;
var DestinationctrlSecondstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" +"FOURTHLEVEL" +"_" ;
var DestinationGridctrlstr=Destinationmasterctrl +"_" + Destinationcontentholder+"_" + "FOURTHLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     



    var txt_DestinationPartNumber;
    var txt_DestinationPartNumberID;
    var txt_DestinationItem;
    var txt_DestinationItemID;
    var txt_UOM;
    var cboPropertyGroup;
    
            function fnGetDestinationGridElements()
            {
                txt_DestinationPartNumber=document.getElementById(DestinationGridctrlstr+"txt_PartNumber_txtsearch");
                txt_DestinationPartNumberID=document.getElementById(DestinationGridctrlstr+"txt_PartNumber_id");
                txt_DestinationItem=document.getElementById(DestinationGridctrlstr+"txt_Item");
                txt_DestinationItemID=document.getElementById(DestinationGridctrlstr+"txt_ItemID");
                txt_DestinationUOM=document.getElementById(DestinationGridctrlstr+"txt_UOM");
                cboPropertyGroup=document.getElementById(DestinationctrlBasestr+"cboPropertyGroup");
//                txt_ChangeIndex=document.getElementById(DestinationctrlBasestr+"txtChangeIndex");
            }
 
            function fnDestinationGridValidate()
            {

                var strerrmsg="";
                fnGetDestinationGridElements();
                if(cboPropertyGroup.value=="-1")
                    strerrmsg+="Property Group \n";
                    
                if(cboPropertyGroup.value!="-1")
                    if(trimAll(txt_DestinationPartNumberID.value)=="")
                        strerrmsg+="Part Number \n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for \n" +strerrmsg);
                    return false;
                }
                else
                    return true;
            }
        
            function fnDestinationChange(flag)
            {
            
            }
        
     
            function fnDestinationSelectItem(selIndex)
            {
                var strerrmsg="";
                fnGetDestinationGridElements();
                if(selIndex==1)
                {

                    if(trimAll(txt_DestinationPartNumberID.value)=="")
                        strerrmsg += "Part Number \n";

                    if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        txt_DestinationPartNumber.value="";
                        return false;
                    }

                    var Itemcode = new Array();
                    var strtxt=txt_DestinationPartNumber.value;
                    Itemcode = strtxt.split(",");
                    txt_DestinationPartNumber.value = Itemcode[0];                            
                    txt_DestinationItem.value=Itemcode[1]
                    txt_DestinationItemID.value=txt_DestinationPartNumberID.value;
                    txt_DestinationUOM.value=Itemcode[2];
                }

            }

            function fnDestinationclearCtrl()
            {
                txt_DestinationPartNumber.value="";
                txt_DestinationPartNumberID.value="";
                txt_DestinationItem.value="";
                txt_DestinationItemID.value="0";
                txt_DestinationUOM.value="";
            }

            function fnvalidateDestinationpartnumber()
            {
                fnGetDestinationGridElements();
                var strerrmsg="";
                
                if(cboPropertyGroup.value=="-1")
                    strerrmsg+="Property Group \n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    cboPropertyGroup.focus();
                    return false;
                }
                else
                {
                txt_DestationParam=document.getElementById(DestinationGridctrlstr+"txt_PartNumber_webfnparam");
                txt_DestationParam.value=",'" + cboPropertyGroup.value + "'";
                return true;
                }

            }