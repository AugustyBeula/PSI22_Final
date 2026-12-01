// JScript File

  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var GridCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var PageGridCtrl=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";          
  
  var txtPartnumber;
  var txtItem;
  var txtItem_id;
  var txtItemId;
  var txtStockInBID;
  var txtQty;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var gv_ID;
  var txtQtyReceive;
  var txtDelFlg;
  var Hid_PopUp;
  var txt_Date;
  var txtUOMScale;
  var txtPartnumberid;
  var txt_BaseUomName;
  var txt_TransQty;
  var txt_transuomid;
  var hid_JobDate;
  var txt_JobNoid;
  //var chkShowAll;
  //var txtRate;
  var txt_SPGravity;
  var hid_spiss;
  var txt_ProductionIssueDetailID;
  var txt_ProductionIssueID;
  var txt_ProductionReturnID;
 
function fnGetGridElements()
{
    txtPartnumber=document.getElementById(PageGridCtrl+"txt_PartNumber_txtsearch");
    txtPartnumberid=document.getElementById(PageGridCtrl+"txt_PartNumber_id");
    txtItem=document.getElementById(PageGridCtrl+"txt_Item_txtsearch");
    txtItem_id=document.getElementById(PageGridCtrl+"txt_Item_id");
    txtItemId = document.getElementById(PageGridCtrl + "txt_Itemid");
    txtStockInBID=document.getElementById(PageGridCtrl+"txt_PRtnDetailID");
    txtQty=document.getElementById(PageGridCtrl+"txt_QtyReturned");
    txtuom=document.getElementById(PageGridCtrl+"txt_uom_txtsearch");
    txt_BaseUomName=document.getElementById(PageGridCtrl+"txt_BaseUomName");
    txtuomID1=document.getElementById(PageGridCtrl+"txt_uom_id");
    txtuomid=document.getElementById(PageGridCtrl+"txt_uomid");
    txtUOMScale=document.getElementById(PageGridCtrl+"txt_UOMScale");
    txtDelFlg=document.getElementById(PageGridCtrl+"txt_DelFlg");
    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    txt_TransQty=document.getElementById(PageGridCtrl+"txt_TransQty");
    txt_transuomid=document.getElementById(PageGridCtrl+"txt_transuomid");
    hid_JobDate = document.getElementById(pageCtrlBaseStr+"hid_JobDate");
    txt_ProductionIssueDetailID=document.getElementById(PageGridCtrl+"txt_ProductionIssueDetailID");
    txt_SPGravity=document.getElementById(PageGridCtrl+"txt_SPGravity");
    txt_ProductionIssueID=document.getElementById(PageGridCtrl+"txt_ProductionIssueID");
    txt_ProductionReturnID=document.getElementById(PageGridCtrl+"txt_ProductionReturnID");
}

function fnGridValidate()
{
    var strerrmsg="";
    fnGetGridElements();
    fnGridBtnCtrl(false, pageCtrlStr);
    fnreplacezero(txtQty);

    if(trimAll(txtPartnumber.value)=="") 
    strerrmsg+="Part Number\n";

    if(trimAll(txtPartnumber.value)!="")  
    if(trimAll(txtPartnumberid.value)=="") 
    strerrmsg+="Part Number\n";

    if(trimAll(txtItem.value)=="") 
    strerrmsg+="Item\n";
    
    if(trimAll(txtItem.value)!="")  
    if(trimAll(txtItem_id.value)=="") 
    strerrmsg+="Item Name\n";

    if(trimAll(txtQty.value)=="") 
    strerrmsg+="Qty\n";

    if(parseFloat(txtQty.value)!=0)     
    if(parseFloat(txtQty.value)==0) 
    strerrmsg+="Qty must be greater than zero\n";
    
//    if((txt_Packing.value=="") && (txt_SerialNoType.value!="0"))
//       strerrmsg+="pkg\n"; 
    
//    if(parseFloat(txtuomid.value)!= parseFloat(txt_transuomid.value) && trimAll(txtPartnumber.value)!="")
//    if(trimAll(txt_SPGravity.value)=="" || trimAll(txt_SPGravity.value)=="0")
//       strerrmsg+="This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n";
     
//    if(parseFloat(txtuomid.value)!= parseFloat(txt_transuomid.value) && trimAll(txtPartnumber.value)!="")
//     {
//        if((trimAll(txtuomid.value)==1 || trimAll(txtuomid.value)==2) && (trimAll(txt_transuomid.value)==1 || trimAll(txt_transuomid.value)==2))  
//        {
//         
//        }
//        else
//        {
//        strerrmsg+="Conversion Formula for 'Nos' and 'Meters' is not defined Call IDEATEC for Assistance. \n";
//        }
//    }

    var lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText="";

//    if(trimAll(txt_JobId.value)=="")
//        txt_JobId.value="0";
        
    if(strerrmsg!="")
    {
        fnreplacezero(txtQty);
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, pageCtrlStr);
        return false;
    }
    else
        fnreplacezero(txtQty);
        if(fnIsValidNumber(txtQty.value)==false)
        txtQty.value="";
        return true;
}

        
function fnChange()
{
    var strerrmsg="";
    fnGetGridElements();
    fnElements();
    hid_spiss=document.getElementById(pageCtrlBaseStr+"hidspiss");

    if(trimAll(txtQty.value)=="") 
    strerrmsg+="Qty\n";  

    if(trimAll(txtQty.value)!="") 
    if(trimAll(txtQty.value)==0) 
    strerrmsg+="Qty must be greater than zero\n";  
    else if(parseFloat(txtQty.value)!=0)
    txtQty.value=custRound(txtQty.value,txtUOMScale.value);
    txtQty.focus();

    if(strerrmsg!="")
    {
        fnreplacezero(txtQty);
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
    {
        if(trimAll(txt_transuomid.value)== trimAll(txtuomid.value))//txtuomid-->Base UOM ID
        {
            txt_TransQty.value=txtQty.value;
        }
        else
        {

            if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
            {
            alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
            return false;
            }

            if(trimAll(txt_transuomid.value)=="" || trimAll(txt_transuomid.value)=="0")
            alert("Enter Valid UOM");
            else
            {
                fnUomConversion(txtuomid.value, txt_transuomid.value,txtQty.value,0,txt_SPGravity.value,txt_BaseUomName.value, txtuom.value,txtItemId.value,cbo_StockPoint.value,hid_spiss.value,1,0,fnComConUOMDataresult);
            }
        }
    }
}


    function fnSelectItem(flag)
{
        
                
        if(flag==1)
        {
            fnGetGridElements();
            if(trimAll(txtPartnumber.value)=="")
            {  
                alert("Enter Part Number");
                return false;
            }

            //postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
            var txt_JobNo="";
            txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo");

           var Itemcode = new Array();
            var strtxt=txtPartnumber.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1) {
                txtPartnumber.value = Itemcode[0];
                txtItem_id.value = txtPartnumberid.value;
                //txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_id").value;
                var strParam = "";
                strParam = fnconcat("ItemId", OleDbTypeVarChar, txtPartnumberid.value, 1);
                strParam += fnconcat("ProductionIssueID", OleDbTypeInteger, txt_JobNoid.value, 0);
                fnCallWS("ProductionReturnService", strParam, "fn_GetItemData", "fn_RetItemDet")
            }
        }

        if(flag==2)
        {
            var UOMScale= new Array();
            var strtxt=txtuom.value;
            UOMScale = strtxt.split(",");
            if(UOMScale.length>1)
            {
                txt_transuomid.value=txtuomID1.value;
                txtuom.value = UOMScale[0]; 
                txtUOMScale.value = UOMScale[1];
                txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            }

            if(trimAll(txt_transuomid.value)== trimAll(txtuomid.value))
            {
                 txt_TransQty.value=txtQty.value;
            }
            else
            {
             
                if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
                {
                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
                return false;
                }

                if(trimAll(txt_transuomid.value)=="" || trimAll(txt_transuomid.value)=="0")
                alert("Enter Valid UOM");
                else
                {
                fnUomConversion(txtuomid.value, txt_transuomid.value,txtQty.value,0,txt_SPGravity.value,txt_BaseUomName.value, txtuom.value,txtItemId.value,cbo_StockPoint.value,hid_spiss.value,1,0,fnComConUOMDataresult);
                }
            }
        }
        if(flag==3)
        {
            fnGetGridElements();
            if(trimAll(txtItem.value)=="")
            {  
                alert("Enter Item Name");
                return false;
            }

            //postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
            var txt_JobNo="";
            txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo");

           var Itemcode = new Array();
            var strtxt=txtItem.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1) {
                txtPartnumber.value = Itemcode[1];
                txtPartnumberid.value = txtItem_id.value;
                //txt_JobNoid.value=document.getElementById(pageCtrlBaseStr+"txtJobNo_id").value;
                var strParam = "";
                strParam = fnconcat("ItemId", OleDbTypeVarChar, txtPartnumberid.value, 1);
                strParam += fnconcat("ProductionIssueID", OleDbTypeInteger, txt_JobNoid.value, 0);
                fnCallWS("ProductionReturnService", strParam, "fn_GetItemData", "fn_RetItemDet")
            }
        }
    }
                  
                  

    function fn_RetItemDet(result)
    {
        
        fnElements();
        fnGetGridElements();
        var stritemdet = result;
        var stritems = stritemdet.split("^");

        if (stritems.length !=0)
        {
           txtItem.value = stritems[0];
            txtItemId.value = stritems[1];
            txtQty.value = stritems[3];
            txt_TransQty.value = stritems[10];
            txtuom.value= stritems[4];
            txt_BaseUomName.value=stritems[5];
            txtuomID1.value= stritems[6];
            txtuomid.value=stritems[6];
            txt_transuomid.value=stritems[9];
            txtUOMScale.value = stritems[7];
            txt_SPGravity.value = stritems[11];
            txt_ProductionIssueDetailID.value = stritems[15];
            txt_ProductionIssueID.value=stritems[13];
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            fnreplacezero(txtQty);
            document.getElementById(PageGridCtrl+"txt_QtyReturned").focus();
            document.getElementById(PageGridCtrl+"txt_uom_txtsearch").disabled=true;
        }
    }

                  
function fnvalidatepartnumber(selIndex)
{
 fnElements();
    fnGetGridElements();
    var strerrmsg = "";
    
if(selIndex == 1)
{
   
//    if(issueAgainst.value=="1")
//    {
    if(trimAll(txt_JobNoid.value)=="")
    strerrmsg +="Issue No \n";
//    }

    if(cbo_StockPoint.value=="-1")
    {
        strerrmsg +="Stock Point \n";
    }

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        return false;
    }
    else
    {       
//        var strShowAll=0;
//        if(chkShowAll.checked==true)
//        strShowAll=1;
//        else
//        strShowAll=0;

        txt_Param = document.getElementById(PageGridCtrl+"txt_PartNumber_webfnparam");

//        if(issueAgainst.value=="1")
//        {
//        txt_Param.value="," + txt_JobNoid.value + "," + issueAgainst.value + "," + strShowAll;
//        }
//        else
//        txt_Param.value="," + 0 + "," + issueAgainst.value + "," + strShowAll;
//        txt_Param.value="," + 0 + "," + 0 + "," + 0;

        txt_Param.value="," + txt_JobNoid.value;
        return true;
    }
    }
    if(selIndex == 2)
    {
    

//    if(issueAgainst.value=="1")
//    {
    if(trimAll(txt_JobNoid.value)=="")
    strerrmsg +="Issue No \n";
//    }

    if(cbo_StockPoint.value=="-1")
    {
        strerrmsg +="Stock Point \n";
    }

    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        return false;
    }
    else
    {       
//        var strShowAll=0;
//        if(chkShowAll.checked==true)
//        strShowAll=1;
//        else
//        strShowAll=0;

        txt_Param = document.getElementById(PageGridCtrl+"txt_Item_webfnparam");

//        if(issueAgainst.value=="1")
//        {
//        txt_Param.value="," + txt_JobNoid.value + "," + issueAgainst.value + "," + strShowAll;
//        }
//        else
//        txt_Param.value="," + 0 + "," + issueAgainst.value + "," + strShowAll;
//        txt_Param.value="," + 0 + "," + 0 + "," + 0;

        txt_Param.value="," + txt_JobNoid.value;
        return true;
    }
    }
}
        
        function fnValidateUOM()
        {
    fnGetGridElements();
        
        txt_Param = document.getElementById(PageGridCtrl+"txt_uom_webfnparam");
             //if(trimAll(txtRPartNumberID.value)!="")
            //{
            //alert(txtRPartNumberID.value);
                txt_Param.value=",'" + txtItemId.value + "'"
                return true;
            //}
        }
      
      
      
    function fnclearCtrl()
    {
        fnGetGridElements();        
        txtItem.value="";
        txtQty.value="";
        txtuom.value="";
    }
      
      
    function fnFormatGrid()
    {

        var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
        var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
        var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
        if(gv_ID!=null)
        {
            if(trimAll(hid_GridFormat.value)!="")
            {
                var strData=hid_GridFormat.value  
                fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
            }
        }
        var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
        if(hidActiveCtrlColorReQ.value=="1")
        fn_SetCtrlColors();
        fnload(1);
    }



function fnComConUOMDataresult(result)
{
    fnGetGridElements();
    var stritemdet = result;
    var stritems = stritemdet.split("^");

    if(result!="")
    {
        if (stritems.length !=0)
        {

            //fnTruncateDecimal(txt_TransRate);
            if(trimAll(txt_transuomid.value)!="")
            {
                txt_TransQty.value = stritems[0];
               // txt_TransRate.value = stritems[2];
                //txtRate.value = stritems[1];

                //txtAmount.value = parseFloat(txtRate.value) * parseFloat(txtQty.value);
//                if(fnIsValidNumber(txtAmount.value)==false)
//                {
//                    txtAmount.value="";
//                }
            }
            else
            {
                alert("Select Uom");
                //txt_TransUOM.value="";
            }

        }   
    }
    else
    {
    //txt_TransUOM.value="";
    txt_transuomid.value="";
    txt_TransQty.value="";
    //txtRate.value="";
    }

}