// JScript File
var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL" +"_" +"SECONDLEVEL" +"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_" ;
var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_"; 

var txt_PartNumber;
var txt_PartNumID;
var txt_Item;
var txt_ItemID;
var txt_uomid;
var txt_UOM;
var txt_UOMScale;
var txt_Qty;
var txt_SRDetailId;

// -- New Part Number Related Ctrl -- //        
var pnlPartNumber;
var lblItems;
var lblItemStock;
var hidNewItemID;
var hidNewPartNumber;
var hidOLDItemID;
var hidOLDPartNumber;
var hidStockFlag;
var btnOk;
var btnCancel;
// -- New Part Number Related Ctrl -- //    

function fnGetGridElements()
{
    
    txt_PartNumber = document.getElementById(Gridctrlstr + "txt_PartNum_txtsearch");
    txt_PartNumID = document.getElementById(Gridctrlstr + "txt_PartNum_id");
        //txt_Item=document.getElementById(Gridctrlstr+"txt_Item");
        txt_Item=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
        txt_ItemID = document.getElementById(Gridctrlstr + "txt_itemid");
        txt_uomid = document.getElementById(Gridctrlstr + "txt_uomid");
        txt_UOM = document.getElementById(Gridctrlstr + "txt_UOM");
        txt_UOMScale = document.getElementById(Gridctrlstr + "txt_UOMScale");
        txt_Qty = document.getElementById(Gridctrlstr + "txt_Qty");
        txt_STDetailId = document.getElementById(Gridctrlstr + "txt_SRDetailId");
    // -- New Part Number Related Ctrl -- //    
        pnlPartNumber = document.getElementById(pageCtrlBaseStr + "pnlPartNumber");
        lblItems = document.getElementById(pageCtrlBaseStr + "lblItems");
        lblItemStock = document.getElementById(pageCtrlBaseStr + "lblItemStock");
        hidNewItemID = document.getElementById(pageCtrlBaseStr + "hidNewItemID");
        hidNewPartNumber = document.getElementById(pageCtrlBaseStr + "hidNewPartNumber");
        hidOLDItemID = document.getElementById(pageCtrlBaseStr + "hidOLDItemID");
        hidOLDPartNumber = document.getElementById(pageCtrlBaseStr + "hidOLDPartNumber");
        hidStockFlag = document.getElementById(pageCtrlBaseStr + "hidStockFlag");
        btnCancel = document.getElementById(pageCtrlBaseStr + "btnCancel");
        btnOk = document.getElementById(pageCtrlBaseStr + "btnOk");
    // -- New Part Number Related Ctrl -- //   
    }
    function fnGridValidate()
        {
            var strerrmsg="";
            fnGetGridElements();
            fnGridBtnCtrl(false, ctrlstr);
            
            if(trimAll(txt_PartNumber.value)=="")
                        strerrmsg+="Part Number \n";
            if(trimAll(txt_Item.value)=="") 
                        strerrmsg+="Item\n";            
            if(trimAll(txt_Qty.value)=="") 
                        strerrmsg+="Qty\n";
            if(fnIsValidNumber(txt_Qty.value)==false || parseFloat(txt_Qty.value)<=0)
                        strerrmsg+="Qty Should be Greater than Zero \n";
            if(strerrmsg!="")
                {
                alert("Enter Valid Data for.\n" +strerrmsg);
                fnGridBtnCtrl(true, ctrlstr);
                return false;
                }
            else
                return true;          
                                              
        }
        function fnSelectItem(Index)
            {
            
                var strerrmsg="";
                fnGetGridElements();
                if(Index==1)
                    {
                        if(trimAll(txt_PartNumber.value)=="") 
                            strerrmsg+="Part Number\n";
                        if(strerrmsg!="")
                            {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                            }
                        // -- New Part Number Related Ctrl -- //            
                            var Itemcode = new Array();
                            var strtxt=txt_PartNumber.value;
                            Itemcode = strtxt.split(",");
                            if (Itemcode.length > 1) {

                                txt_PartNumber.value = Itemcode[0];
                                if (Itemcode[2] == txt_PartNumID.value) {
                                    var strParam = "";
                                    strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 0);
                                    fnCallWS("StockRequestService", strParam, "GetItem", fnresult)
                                }
                                else {
                                    pnlPartNumber.style.display = "table-cell";
                                    lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                                    hidNewItemID.value = Itemcode[2];
                                    hidNewPartNumber.value = Itemcode[3];
                                    hidOLDItemID.value = txt_PartNumID.value;
                                    hidOLDPartNumber.value = Itemcode[0];
                                    if (hidStockFlag.value == "1")
                                    {
                                        btnCancel.style.display = "none";
                                        btnOk.style.display = "none";
                                        strParam = txt_PartNumID.value + ',' + Itemcode[2];
                                        SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                                    }
                                }
                            }
                       // -- New Part Number Related Ctrl -- //    
                            //txt_Item.value=Itemcode[1];
                            //txt_ItemID.value=txt_PartNumID.value;
                    }
                if(Index==2)
                    {

                    var Itemcode = new Array();
                    var strtxt=txt_Item.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        txt_Item.value = Itemcode[0];
                        //                    txtItem.value=Itemcode[0];
                        txt_PartNumber.value = Itemcode[1];
                        txt_PartNumID.value = document.getElementById(Gridctrlstr + "txt_Item_id").value;
                        var strParam = "";
                        strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[1], 0);
                        //strParam +=fnconcat("CurDate" , OleDbTypeDBDate,txt_Date.value,1);
                        fnCallWS("StockRequestService", strParam, "GetItem", fnresult)
                    }
                    }
            }
            function fnresult(result)
                {
                 fnGetGridElements();
                 var stritemdetail=result;
                 var stritems=stritemdetail.split("^")
                 if(stritems.length !=0)
                    {
                    txt_Item.value=stritems[0];
                    txt_ItemID.value=stritems[1];
                    txt_uomid.value=stritems[2];
                    txt_UOM.value=stritems[3];
                    txt_UOMScale.value=stritems[4];
                    }
                }
                
           function fnChange(flag)
            {
             var strerrmsg="";
             fnGetGridElements();
             if(flag=="1")
                {
                 if(fnIsValidNumber(txt_Qty.value)==false)
                     txt_Qty.value="";
                 if(parseFloat(txt_Qty.value)<=0)
                    strerrmsg+="Qty Should be Greater than Zero \n";
                 if(strerrmsg!="")
                    {
                    fnreplacezero(txt_Qty);
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                    }
                 else
                    {
                    txt_Qty.value=custRound(txt_Qty.value,txt_UOMScale.value);
                    fnreplacezero(txt_Qty);
                    return true;
                    }      
                     
                }
            }  
              
            function fnvalidpartnumber()
                {
                    var strerrmsg="";
                    fnGetGridElements();
                    fnElements();
                    if(trimAll(txt_Date.value)=="")
                         strerrmsg+="Date \n";
                    if(trimAll(usrctrl_ExecutiveID.value)=="")
                         strerrmsg+="Request By \n";
                    if(trimAll(cbo_RequestTo.value)!="0")
                        {
                        if(trimAll(cbo_RequestTo.value)=="-1")
                        strerrmsg+="Request To \n";
                        } 
                   if(trimAll(cbo_Purpose.value)=="-1")
                       strerrmsg+="Purpose \n";
                   
                   if(strerrmsg!="")         
                    {
                        alert("Enter Valid Data for. \n" +strerrmsg);
                        txt_PartNumber.value="";
                        document.getElementById(pageCtrlBaseStr+"usrctrlExecutive_txtsearch").focus();
                        return false;
                    }
                    
                }

    function fnclearCtrl()
    {
        fnGetGridElements();
        txt_Item.value="";
        txt_ItemID.value="";
        txt_UOM.value="";
        txt_UOMScale.value="";
        txt_Qty.value="";
    }
// -- New Part Number Related Ctrl -- //    
    function fnReturnItemStock(result)
     {
      
        fnElements();
        lblItemStock.innerText ="";
        var stritemdet = result;
        var stritems = stritemdet.split("^");
        for (i = 0; i <= stritems.length - 1; i++) 
        {
            lblItemStock.innerText = lblItemStock.innerText + "\n" + stritems[i];
        }
        btnCancel.style.display = "table-cell";
        btnOk.style.display = "table-cell";
    }
    function fnPartnoSelect(flagIndex) {
    
        fnGetGridElements();
        fnElements();
        if (flagIndex == 0) {
            strParam = fnconcat("itemCode", OleDbTypeVarChar, hidOLDPartNumber.value, 0);
            fnCallWS("StockRequestService", strParam, "GetItem", fnresult)
        }
        else if (flagIndex == 1) {
            txt_PartNumID.value = hidNewItemID.value;
            txt_PartNumber.value = hidNewPartNumber.value;
            fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
            //strParam = fnconcat("itemCode", OleDbTypeVarChar, hidNewPartNumber.value, 0);
        }
        
        pnlPartNumber.style.display = "none";
        hidNewItemID.value = "";
        hidNewPartNumber.value = "";
        hidOLDItemID.value = "";
        hidOLDPartNumber.value = "";
    }
    // -- New Part Number Related Ctrl -- //

    function fndirectresultNew(result) {

        fnGetGridElements();
        lblItemStock.innerText = "";
        var stritemdet = result;
        var stritems = stritemdet.split("^");
        if (stritems.length != 0) {
            txt_PartNumber.value = stritems[1];
            txt_PartNumID.value = stritems[0];
            fnSelectItem(1);
        }
    }
