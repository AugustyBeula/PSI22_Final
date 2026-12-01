// JScript File

var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlStr=masterctrl +"_" + contentholder+"_";

var cbo_Branch;
var cbo_StockPoint;
var opt_SPConsolidated;
var opt_SPDetailed;
var opt_BRConsolidated;
var opt_BRDetailed;
var fillStockPoint=false;
var txt_DtAsOn;
var txt_DtFrom;
var txt_DtTo;

function fnelement(FormID)
 {
     cbo_Branch=document.getElementById(pageCtrlStr+"cboBranch");
     cbo_StockPoint=document.getElementById(pageCtrlStr+"cboStockPoint");
     opt_Consolidated=document.getElementById(pageCtrlStr+"optConsolidated");
     opt_Detailed=document.getElementById(pageCtrlStr+"optDetailed");
     
     if(FormID==1) // '1' - Stock Statement;
     {
        txt_DtAsOn=document.getElementById(pageCtrlStr+"txtDtAsOn");
     }
     else  //'2'- refers stock Rgister
     {
        txt_DtFrom=document.getElementById(pageCtrlStr+"txtDtFrom");
        txt_DtTo=document.getElementById(pageCtrlStr+"txtDtTo");
     }
 }

function fnDtValidate()
{
    
  fnelement(1);
  var strErrMsg;
  var strErrdt;
  strErrMsg="";
 
    if (txt_DtAsOn == null)
       return true;
    
     if (trimAll(txt_DtAsOn.value)=="")
        strErrMsg  = strErrMsg + "Date \n";
        
     var strErrdt=fnChkFinDate(txt_DtAsOn.value,"");
     if(strErrdt!="1")
       strErrMsg += strErrdt; 
        
     if (strErrMsg!="")
     {
      alert("Validation\n" + strErrMsg);
      return false;
     }
     return true;
}

// Validating the stock register Date
function fnDtValidateSR() 
{
  fnelement(2);
 
     var strErrMsg;
     var strErrdt;
     strErrMsg="";
     
     if (trimAll(txt_DtFrom.value)=="")
      strErrMsg  = strErrMsg + "From Date \n";

     if (trimAll(txt_DtFrom.value)=="")
        strErrMsg  = strErrMsg + "To Date \n";
  
       if(trimAll(txt_DtFrom.value)!="" && trimAll(txt_DtTo.value)!="" ) 
        if(fnCompareDt(txt_DtFrom.value,txt_DtTo.value)==1)
            strErrMsg+="From date should be less than or equal to To Date\n";
        else
        {
            var strErrdt=fnChkFinDate(txt_DtFrom.value,"From");
            if(strErrdt!="1")
                strErrMsg += strErrdt; 
                
            var strErrdt=fnChkFinDate(txt_DtTo.value,"To");
            if(strErrdt!="1")
                strErrMsg +=strErrdt;
        }
  
     if (strErrMsg!="")
     {
      alert("Validation\n" + strErrMsg);
      return false;
     }
      return true;

}

function fnbranch()
  {
    fnelement(1);
     if(cbo_Branch.value=="-1")
     {
        cbo_StockPoint.value="-1"
        cbo_StockPoint.disabled=true;
     }
     else
     {
        cbo_StockPoint.disabled=false;
        postBackHiddenField(pageCtrlStr+"Hid_postback");
     }
  }

function fnstockpoint()
{
    fnelement(1);

    if(cbo_StockPoint.value == "-1")
    {
        opt_Consolidated.disabled = false;
        opt_Detailed.disabled = false;
    }
    else
    {
        opt_Consolidated.checked = true;
        opt_Consolidated.disabled = true;
        opt_Detailed.disabled = true;
    }
}

function fnresult(result)
{
    fnelement(1);
    if(result!="") 
    {
        var strRes = result;
        var arRes = new Array();
    
        arRes = strRes.split(",");
        AddItem(cbo_StockPoint,"All","-1"); 
        
        
        for(var i=0;i<arRes.length;i++)
        {
            var arRes2 = new Array();
                arRes2 = arRes[i].split('~');
            AddItem(cbo_StockPoint,arRes2[0],arRes2[1]);
        }
        
    }
    
    if(cbo_StockPoint.length < 3)
    {
        if(cbo_StockPoint.length==2)
        {
            cbo_StockPoint.options[1].selected=true;
        }
        opt_SPConsolidated.disabled = true;
        opt_SPDetailed.disabled = true;
        cbo_StockPoint.disabled = true;
        opt_SPDetailed.checked = true;
    } 
    else
    {
        opt_SPConsolidated.disabled = false;
        opt_SPDetailed.disabled = false;
        cbo_StockPoint.disabled = false;
        opt_SPConsolidated.checked = true;
    }
    opt_BRConsolidated.disabled = true;
    opt_BRDetailed.disabled = true;
}

function AddItem(objListBox, strText,strId)
{
  var newOpt;
  newOpt = document.createElement("OPTION");
  newOpt = new Option(strText,strId);
  newOpt.id = strId;
  objListBox.add(newOpt);
}
    
function RemoveAllFromlist(objListBox)
{
    for (var i = objListBox.length - 1; i>=0; i--) 
        objListBox.remove(i);
}

function fnFormatGrid()
{
              
}
             
function fnGeneral()
{
  
}