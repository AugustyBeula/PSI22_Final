// JScript File
var ctrlstr=masterctrl +"_" + contentholder+"_" + "grdStagePlan" +"_";
var SPpageCtrlStr=masterctrl +"_" + contentholder+"_" + "grdStagePlan"+ "_"+"SECONDLEVEL" +"_";
var SPPageGridCtrl=masterctrl +"_" + contentholder+"_" + "grdStagePlan"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";

var txtStageName;
var txtStageNameID;
var txtStageCode;
var txtStageID;
var txtJobStageID;
var txtSPBaseItemID;
var txtSPRefDetailID;
var dd_ProdnType;
var txt_ProductionType_id;
var txt_ProductionPoint;
var txt_ProductionPointID;
var txt_ProdnPointID;
var txt_SPDelFlg;


function fnSPGridElements()
{
    txtStageName = document.getElementById(SPPageGridCtrl + "txt_StageName_txtsearch");
    txtStageNameID = document.getElementById(SPPageGridCtrl + "txt_StageName_id");
    txtStageCode = document.getElementById(SPPageGridCtrl + "txt_StageCode");
    txtStageID = document.getElementById(SPPageGridCtrl + "txt_StageID");
    txtJobStageID = document.getElementById(SPPageGridCtrl + "txt_JobStageID");
    txtSPBaseItemID = document.getElementById(SPPageGridCtrl + "txt_SPBaseItemID");
    txtSPRefDetailID = document.getElementById(SPPageGridCtrl + "txt_SPRefDetailID");
    
    dd_ProdnType= document.getElementById(SPPageGridCtrl + "dd_ProdnType");
    txt_ProductionType_id= document.getElementById(SPPageGridCtrl + "txt_ProductionType_id");
    txt_ProductionPoint = document.getElementById(SPPageGridCtrl + "txt_ProductionPoint_txtsearch");
    txt_ProductionPointID = document.getElementById(SPPageGridCtrl + "txt_ProductionPoint_id");
    txt_ProdnPointID= document.getElementById(SPPageGridCtrl + "txt_ProdnPointID");
    txt_SPDelFlg= document.getElementById(SPPageGridCtrl + "txt_SPDelFlg");
}

function fnSPGridValidate()
{
    
    fnSPGridElements();
    fnElements();
    fnGridBtnCtrl(false, SPpageCtrlStr);
    var strerrmsg="";

//////    if(trimAll(txtStageName.value)=="")
//////        strerrmsg+="Stage\n";
        
    if(trimAll(txtStageID.value)=="" || trimAll(txtStageName.value)=="" )
        strerrmsg+="Stage\n";
        
    if(trimAll(dd_ProdnType.value)=="" || trimAll(txt_ProductionType_id.value)=="" )
        strerrmsg+="Production@\n";
        
    if(trimAll(txt_ProductionPointID.value)=="" || trimAll(txt_ProdnPointID.value)=="" )
        strerrmsg+="Unit/ContractName\n";
              
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, SPpageCtrlStr);
        return false;
    }
    
    return true;
}

function fnValidateStage()
{
    fnSPGridElements();
    fnElements();
    
    if(cboBaseItems.value==-1)
    {
        alert('Select BaseItem');
        return false;
    }
}

////function fnStageSelectItem()
////{
////    fnSPGridElements();
////    fnElements();
////    
////    var strData = txtStageName.value.split(",");
////    txtStageName.value = strData[0];
////    txtStageCode.value = strData[1];
////    txtStageID.value = txtStageNameID.value;
////        
////    if(cboAgainst.value == 1)
////        txtSPBaseItemID.value = cboBaseItems.value;
////    else
////    {
////        var strSplit = cboBaseItems.value.split("^");
////        txtSPBaseItemID.value = strSplit[0];
////        txtSPRefDetailID.value = strSplit[1];
////    }
////    
////}

function fnStageSelectItem()
{
    
    fnSPGridElements();
    fnElements();
    
//    txtStageName.value = "";
//    txtStageCode.value = "";
//    txtStageID.value = "";
    
    var strData = txtStageName.value.split(",");
    if (strData.length > 1)
    {
        txtStageName.value = strData[0];
        txtStageCode.value = strData[1];
        txtStageID.value = txtStageNameID.value;

        if (cboAgainst.value == 1)
            txtSPBaseItemID.value = cboBaseItems.value;
        else {
            var strSplit = cboBaseItems.value.split("^");
            txtSPBaseItemID.value = strSplit[0];
            txtSPRefDetailID.value = strSplit[1];
        }

    }
    
}

function fnProdnSelect()
{
    fnSPGridElements();
    fnElements();
     
    if (txt_ProductionPointID.value != "")
        txt_ProdnPointID.value = txt_ProductionPointID.value;
    else
         txt_ProdnPointID.value = "";
   
}


function fnChange()
{
    var strerrmsg="";
    fnElements();
    fnSPGridElements();
    
    txt_ProductionPoint.value = "";
    txt_ProductionPointID.value = "";
    
    if(trimAll(dd_ProdnType.value)=="-1") 
        strerrmsg+="Production Type\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        txt_ProductionType_id.value=dd_ProdnType.value;
        return true;
    }
    
}

function fnvalidateProductionType()
{
    var strerrmsg="";
    fnElements();
    fnSPGridElements();
    
    if(trimAll(dd_ProdnType.value)=="-1") 
        strerrmsg+="Production Type\n";
     
    if(trimAll(dd_ProdnType.value)=="" || trimAll(txt_ProductionType_id.value)=="" )
        strerrmsg+="Production@\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        txt_Param=document.getElementById(SPPageGridCtrl + "txt_ProductionPoint_webfnparam");
        txt_Param.value=",'" + dd_ProdnType.value + "'"
        return true;
    }
}
