// JScript File
//var strService="ItemPricingBulkService";
var masterctrl="IdeatecTransaction";
var masterctrlsec="IdeatecMaster";
var contentholder="ContentPlaceHolder1";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";
var PageContent="IdeatecTransaction_ContentPlaceHolder1_";

function fnElements()
{
    txtRate=document.getElementById(ctrlBasestr+"txtRate");
    txtreqdt=document.getElementById(ctrlBasestr+"txtreqdt");
    hid_SessClear=document.getElementById(ctrlBasestr+"hid_SessClear");
    hidCurrDate=document.getElementById(ctrlBasestr+"hidCurrDate");
    hid_MaxDate=document.getElementById(ctrlBasestr+"hid_MaxDate");
    lblMsg=document.getElementById(ctrlBasestr+"lblMsg");
    lblErrMsg=document.getElementById(ctrlBasestr+"lblErrMsg");
}

function fnGeneral()
{
}

//function CallWebMethod(methodType)
//{

//    lblMsg=document.getElementById(ctrlBasestr+"lblMsg");
//    lblMsg.innerText ="";
//    fnElements();
//    var strparam="";
//    
//    switch(methodType)
//    {    
//        case "insert": 
//            ModeFlag=true;
//            strparam =fnconcat("Branchid" , OleDbTypeInteger  , 0,1);
//            strparam +=fnconcat("RatePer" , OleDbTypeCurrency , txtRate.value,1);
//            strparam +=fnconcat("Date" , OleDbTypeDBDate , txtreqdt.value,0);
//            return strparam 
//            break;

//        case "update":
//            break;

//        case "delete":
//            break;

//        case "Search":
//            break;

//        case "view":
//            break;

//        case "clear":
//            strparam="";
//            return strparam;                 
//            break;
//    }
//        
//}

//function fnInsert(result)
//{
//    lblMsg=document.getElementById(ctrlBasestr+"lblMsg");
//    var divamod=document.getElementById("divadd");
//    var lblErrMsg=document.getElementById("lblErrMsg");
//    var arrprop = new Array();
//    var strretitem= new Array();
//    var res="";
//    
//    if(lblErrMsg!=null)
//        lblErrMsg.innerHTML="";
//      
//    if(result== -1  ||  result==-100)
//    {
//        divadd.style.display="table-cell";
//        fnDisErr("ItemPricing", result, "Insertion", "Inserted",lblMsg  );
//    }
//    else
//    {
//        if(result=="1")
//        {
//            fnDisErr("ItemPricing", result, "Insertion", "Inserted",lblMsg  );
//        }
//        else if(result!="")
//        {
//            divadd.style.display="table-cell";
//            arrprop = result.split("~");  
//            res = arrprop[0];
//            
//            var stritems = "";
//            if (arrprop.length >1)
//            {
//                stritems = arrprop[1];
//                strretitem = stritems.split("^");
//                
//                var notUpdItem ="";
//                notUpdItem+="For Following Items Sale Rate should be greater than Zero \n";
//                for (var prope = 0 ;prope < strretitem.length -1;prope++)
//                {
//                    notUpdItem+= trimAll(strretitem[prope]) + " \n";
//                } 
//                lblMsg.innerText=notUpdItem;
//            }
//            else
//            {
//                arrprop = result.split("#");  
//                res = arrprop[0];
//                
//                var stritems = "";
//                if (arrprop.length >1)
//                {
//                    stritems = arrprop[1];
//                    strretitem = stritems.split("^");
//                    var notUpdItem ="";
//                    notUpdItem+= "For Following Items Sale Rate is LESS than Purchase Rate [After Rate%] \n";
//                    for (var prope = 0 ;prope < strretitem.length -1;prope++)
//                    {
//                        notUpdItem+= trimAll(strretitem[prope]) + " \n";
//                    } 
//                    
//                    lblMsg.innerText= notUpdItem;
//                }
//                else
//                    lblMsg.innerText=res;
//            }
//            
//        }
//    }
//    
//}
        
        
function fnvalidate()
{ 
    var strerrmsg="";
    lblMsg=document.getElementById(ctrlBasestr+"lblMsg");
    lblMsg.innerText ="";
    fnElements();
    var strparam="";
    
    if(trimAll(txtreqdt.value)=="") 
        strerrmsg+="Select Date\n";
    
    if(trimAll(txtRate.value)=="") 
        strerrmsg+="Rate % \n";
        
    if(trimAll(txtRate.value) > 99.99) 
        strerrmsg+="Rate % must be less than or Equal to 99.99% \n"; 
 
    if (gvwItems.GetSelectedRowCount()== "0")
        strerrmsg+="Item Details \n";

    if (gvwItems.SelectedRowcount == 0)
        strerrmsg+="Item Details \n";
        
    if(trimAll(hidCurrDate.value)!="" && trimAll(txtreqdt.value)!="" ) 
    {
        if(fnCompareDt(txtreqdt.value,hidCurrDate.value)!=1)
            strerrmsg+="Given Date should be Greater than Current Date \n";
    }
    
//    if(trimAll(hid_MaxDate.value)!="" && trimAll(txtreqdt.value)!="" ) 
//    {
//        if(fnCompareDt(txtreqdt.value,hid_MaxDate.value)!=1)
//            strerrmsg+="Given Date should be Greater than Item Pricing Last Date " + hid_MaxDate.value + " \n";
//    }
    
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
    
}    

function fnservice()
{    
    return strService;
}

function PaymentNOofdaysChange()
{
    fnElements();
    lblMsg.innerText="";
    lblErrMsg.innerText="";
}
        
function fnClearAll()
{

    fnElements();
    if(ModeFlag==false)
    {
        txtRate.value="";
        txtreqdt.value="";
        txtRate.focus();
        hid_MaxDate.value="";
//        lblErrMsg==document.getElementById(ctrlBasestr+"lblErrMsg");
//        if(lblErrMsg!=null)
        lblMsg.innerText="";
        lblErrMsg.innerText="";
//        fnusctrl_Clear();
        
        postBackHiddenField(ctrlBasestr+"hid_SessClear");
    }
    
}
 
 
//function UpdateButtonText() 
//{
////if(gvwSupplierRegister.UnselectAllRowsOnPage())
////var text="Select";
////else
//// var text = "UnSelect";
//// btnsel.SetText(text);
//}

////function fnInsert(res)
////{
////    var lblMsg=document.getElementById("lblmsg");
////    var divamod=document.getElementById("divadd");
////    var lblErrMsg=document.getElementById("lblErrMsg");
////    var arrprop = new Array();
////    var strretitem= new Array();
////    var result="";
////    
////      if(lblErrMsg!=null)
////      lblErrMsg.innerHTML="";
////      
////    arrprop = res.split("#");  
////    result = arrprop[0];
////    
////    if(result== -1  ||  result==-100)
////    {
////        divadd.style.display="table-cell";
////        fnDisErr("ItemPricing", result, "Insertion", "Inserted",lblMsg  );
////    }
////    else
////    {
////        if(result=="1")
////        {
////            fnDisErr("ItemPricing", result, "Insertion", "Inserted",lblMsg  );
////        }
////        else if(result!="")
////        {
////            divadd.style.display="table-cell";
////            lblMsg.innerText=result;
////        }
////    }
////    
////    
////    
////    var stritems = "";
////    if (stritems.value !="" && arrprop.length >1)
////    {
////        stritems = arrprop[1];
////        strretitem = stritems.split("^");
////        var notUpdItem ="";
////        for (var prope = 0 ;prope < strretitem.length -1;prope++)
////        {
////            notUpdItem+= trimAll(strretitem[prope]) + " \n";
////        } 
////        notUpdItem+= "Sale Rate Must be greater than Purchase Rate ";
////        lblErrMsg.innerText=notUpdItem;
////    }
////}