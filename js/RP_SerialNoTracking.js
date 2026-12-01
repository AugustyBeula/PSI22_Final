// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var pageCtrlBaseStr=masterctrl +"_" + contentholder +"_"  ;

var ddltype;
var cboExport;
var txtSerialNo;
var cboItem;
var hidItemChanged;
var hidSerialLostfocus;
var hidExportclick;
function RequestHandlerload()
{
}

function fnGeneral()
{
}

function fnElements()
{     
    ddltype =document.getElementById(pageCtrlBaseStr+"ddltype");
    cboExport = document.getElementById(pageCtrlBaseStr+ "cboExport");
    txtSerialNo= document.getElementById(pageCtrlBaseStr+ "txtSerialNo");
    cboItem= document.getElementById(pageCtrlBaseStr+ "cboItem");
    hidSerialLostfocus= document.getElementById(pageCtrlBaseStr+ "hidSerialLostfocus");
    hidItemChanged= document.getElementById(pageCtrlBaseStr+ "hidItemChanged");
    hidExportclick= document.getElementById(pageCtrlBaseStr+ "hidExportclick");
}

function fnExportclick() 
{
    fnElements();
    var strerrmsg="";
    
    if (gvwSerialNo.cpRowCount <= 0) 
    {
        alert("No details found to Export \n");
        return false;
    }
    
    if(cboExport.value=="" || cboExport.value=="-1") 
    {
        strerrmsg+="Export Type \n";     
    }
        
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for\n" +strerrmsg);
        return false;
    }
    else
    {
        Callback.PerformCallback();
        LoadingPanel.Show(); 
//        postBackHiddenField(pageCtrlBaseStr+"hidExportclick");
        return true;  
    }
}

function fnSearchValidate() 
{
    
    fnElements();
    var strerrmsg="";
    
    if(trimAll(txtSerialNo.value)=="") 
    {
        strerrmsg+="SerialNo \n"; 
    }
    
    if(cboItem.options.length > 0)
    {
        if(cboItem.value=="" || cboItem.value=="-1") 
        {
            strerrmsg+="Item \n";     
        }
    }
      
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for\n" +strerrmsg);
        return false;
    }
    else
    {
        return true;  
    }
}

function fnSerialNoItemSearch()
{
    fnElements();
    var strerrmsg="";
    postBackHiddenField(pageCtrlBaseStr+"hidSerialLostfocus");
    return true;
}

function fncboItemSelectedIndexChanged()
{
    fnElements();
    postBackHiddenField(pageCtrlBaseStr+"hidItemChanged");
    return true;
}

function fnClear()
{
    fnElements();
    cboExport.value="-1";
    txtSerialNo.value="";
    return true;
}

