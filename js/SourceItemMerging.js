var Sourcemasterctrl="IdeatecTransaction";
var Sourcecontentholder="ContentPlaceHolder1";
var Sourcectrlstr=Sourcemasterctrl +"_" + Sourcecontentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var SourcectrlBasestr=Sourcemasterctrl +"_" + Sourcecontentholder+ "_" ;
var SourcectrlSecondstr=Sourcemasterctrl +"_" + Sourcecontentholder+"_" +"THIRDLEVEL" +"_" ;
var SourceGridctrlstr=Sourcemasterctrl + "_" + Sourcecontentholder+ "_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";     

    var txt_PartNumber;
    var txt_PartNumberID;
    var txt_Item;
    var txt_ItemID;
    var txt_UOM;
    var cboPropertyGroup;
    
            function fnGetSourceGridElements()
            {
                txt_PartNumber=document.getElementById(SourceGridctrlstr+"txt_PartNumber_txtsearch");
                txt_PartNumberID=document.getElementById(SourceGridctrlstr+"txt_PartNumber_id");
                txt_Item=document.getElementById(SourceGridctrlstr+"txt_Item");
                txt_ItemID=document.getElementById(SourceGridctrlstr+"txt_ItemID");
                txt_UOM=document.getElementById(SourceGridctrlstr+"txt_UOM");
                cboPropertyGroup=document.getElementById(SourcectrlBasestr+"cboPropertyGroup");
                txt_ChangeIndex=document.getElementById(SourcectrlSecondstr+"txtChangeIndex");
            }
 
            function fnSourceGridValidate()
            {

                var strerrmsg="";
                fnGetSourceGridElements();
                if(cboPropertyGroup.value=="-1")
                    strerrmsg+="Property Group \n";
                    
                if(cboPropertyGroup.value!="-1")
                    if(trimAll(txt_PartNumberID.value)=="")
                        strerrmsg+="Part Number \n";
                
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for \n" +strerrmsg);
                    return false;
                }
                else
                    return true;
            }
        
            function fnSourceChange(flag)
            {
            
            }
        
            function fnSourceSelectItem(selIndex)
            {
                var strerrmsg="";
                fnGetSourceGridElements();
                if(selIndex==1)
                {

                    if(trimAll(txt_PartNumberID.value)=="")
                        strerrmsg += "Part Number \n";

                    if(strerrmsg!="")
                    {
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        txt_PartNumber.value="";
                        return false;
                    }

                    var Itemcode = new Array();
                    var strtxt=txt_PartNumber.value;
                    Itemcode = strtxt.split(",");
                    txt_PartNumber.value = Itemcode[0];                            
                    txt_Item.value=Itemcode[1]
                    txt_ItemID.value=txt_PartNumberID.value;
                    txt_UOM.value=Itemcode[2];
                }

            }

            function fnSourceclearCtrl()
            {
                txt_PartNumber.value="";
                txt_PartNumberID.value="";
                txt_Item.value="";
                txt_ItemID.value="0";
                txt_UOM.value="";
            }

            function fnvalidateSourcepartnumber()
            {
                fnGetSourceGridElements();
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
                txt_Param=document.getElementById(SourceGridctrlstr+"txt_PartNumber_webfnparam");
                txt_Param.value=",'" + cboPropertyGroup.value + "'";
                return true;
                }

            }