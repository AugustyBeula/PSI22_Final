// JScript File

var masterctrl="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_";
var gvwComodity;
var ddlTaxArea;
var lastCountry = null;

    function fnElements()
    {
         gvwComodity=document.getElementById(pageCtrlBaseStr+"gvwComodity");
         ddlTaxArea = document.getElementById(pageCtrlBaseStr+"ddlTaxArea");
    }

    function OnCountryChanged(s,e) 
    {

        var a = s;
        var hidTaxAreaID;
        hidTaxAreaID = document.getElementById(pageCtrlBaseStr+"hidTaxAreaID");
        hidTaxAreaID= s.lastSuccessValue;
        if (gvwComodity.GetEditor("Commoditycode").InCallback() )
            lastCountry = s.GetValue().toString();
        else 
            gvwComodity.GetEditor("Commoditycode").PerformCallback(s.GetValue().toString());
       
    }
    
    function OnEndCallback(s,e)
    {
        
        if (lastCountry)
        {
            gvwComodity.GetEditor("Commoditycode").PerformCallback(lastCountry);
            lastCountry = null;
        }
    }
    function btnSearch_Click()
    {
        fnElements();
        var strErrMsg;
        strErrMsg="";
        if (ddlTaxArea.value=="-1")
           strErrMsg+="Select the TaxArea";
        
        if (strErrMsg!="")
        {
         alert("Enter valid data for\n" + strErrMsg);
         return false;
        }
    }
    