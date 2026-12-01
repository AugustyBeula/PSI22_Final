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
  var chkShowAll;
  //var txtRate;
  var txt_SPGravity;
  var hid_spiss;
  var txt_JobId;
  //var txt_BarCode;
  var txt_PKG;
  var txt_SerialNoType;
  var HidAllowedSoQty;
  var HidPackCount;
  var txt_JobRMPId;
  var HidUpdateMod;
  var chkShowAllBatch;
  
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

var HidPartNumber;
 
function fnGetGridElements()
{
    txtPartnumber=document.getElementById(PageGridCtrl+"txt_PartNumber_txtsearch");
    txtPartnumberid=document.getElementById(PageGridCtrl+"txt_PartNumber_id");
    txtItem=document.getElementById(PageGridCtrl+"txt_Item_txtsearch");
    txtItem_id=document.getElementById(PageGridCtrl+"txt_Item_id");
    txtItemId = document.getElementById(PageGridCtrl + "txt_Itemid");
    txtStockInBID=document.getElementById(PageGridCtrl+"txt_SIssDetailID");
    txtQty=document.getElementById(PageGridCtrl+"txt_QtyIssued");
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
    txt_JobId=document.getElementById(PageGridCtrl+"txt_JobId");
    txt_JobRMPId=document.getElementById(PageGridCtrl+"txt_JobRMPId");
    txt_SPGravity=document.getElementById(PageGridCtrl+"txt_SPGravity");
    
    //txt_BarCode=document.getElementById(PageGridCtrl+"txt_BarCode");
    txt_PKG=document.getElementById(PageGridCtrl+"txt_PKG");
    txt_SerialNoType = document.getElementById(PageGridCtrl + "txt_SerialNoType");
    txt_SerialNoName = document.getElementById(PageGridCtrl + "txt_SerialNoName");
    
    HidAllowedSoQty=document.getElementById(ctrlBasestr+"HidAllowedSoQty");
    HidPackCount=document.getElementById(ctrlBasestr+"HidPackCount");
    HidUpdateMod=document.getElementById(ctrlBasestr+"HidUpdateMod");
    hidShowAllItems=document.getElementById(ctrlBasestr+"hidShowAllItems");
    chkShowAllBatch=document.getElementById(ctrlBasestr+"chkShowAllBatch");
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

    HidPartNumber=document.getElementById(ctrlBasestr+"HidPartNumber");
}

function fnGridValidate()
{
    
    var strerrmsg="";
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    fnGetGridElements();
    fnElements();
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
    
    if (txt_PKG.value=="") 
      txt_PKG.value = 0
                        
//    if(parseFloat(txtuomid.value)!= parseFloat(txt_transuomid.value) && trimAll(txtPartnumber.value)!="")
//    if(trimAll(txt_SPGravity.value)=="" || trimAll(txt_SPGravity.value)=="0")
//       strerrmsg+="This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n";
     
    if(parseFloat(txtuomid.value)!= parseFloat(txt_transuomid.value) && trimAll(txtPartnumber.value)!="")
     {
        if((trimAll(txtuomid.value)==1 || trimAll(txtuomid.value)==2) && (trimAll(txt_transuomid.value)==1 || trimAll(txt_transuomid.value)==2))  
        {
         
        }
        else
        {
        strerrmsg+="Conversion Formula for 'Nos' and 'Meters' is not defined Call IDEATEC for Assistance. \n";
        }
    }

    var lblMsg=document.getElementById("lblmsg");
    lblMsg.innerText="";

    if(trimAll(txt_JobId.value)=="")
        txt_JobId.value="0";
    
    if(trimAll(txt_JobRMPId.value)=="")
        txt_JobRMPId.value="0";
        
//    if(trimAll(txt_SerialNoType.value)!="0")
//    if(HidSNoFlag.value == "")
//            strerrmsg+="SerialNo Details \n";
     if(trimAll(HidUpdateMod.value)=="0")
       {
         if(trimAll(txt_SerialNoType.value)!="0")
          if(grdSerialNo==null)            
             strerrmsg+="SerialNo Details \n";                
             
         if(trimAll(txt_SerialNoType.value)!="0")
           if(grdSerialNo!=null)
            {
            if(grdSerialNo.rows.length==0)
               strerrmsg+="SerialNo Details \n";
            }   
       } 
         
//       if(trimAll(HidUpdateMod.value)=="1")
//       { 
       if(trimAll(txt_SerialNoType.value)!="0")
        if (parseFloat(txtQty.value) != parseFloat(HidAllowedSoQty.value))
               strerrmsg+="Qty must be match with SerialNo Qty\n";
             
       if(trimAll(txt_SerialNoType.value)!="0")      
//        if(trimAll(txt_SerialNoType.value)=="2") 
           if(trimAll(txt_PKG.value)!=trimAll(HidPackCount.value))
              strerrmsg+="Pkg must be match with SerialNo Pkg\n";       
//       }       
                                      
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
        HidAllowedSoQty.value ="";        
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

//            if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
//            {
//            alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
//            return false;
//            }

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
        fnGetGridElements();
        fnElements();
        HidSNoFlag.value="";
        if(flag==1)
        {
            
            if(trimAll(txtPartnumber.value)=="")
            {  
                alert("Enter Part Number");
                return false;
            }

            //   postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
            //    var txt_JobNo="";
            //    txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo");
        // -- New Part Number Related Ctrl -- // 
            var Itemcode = new Array();
            var strtxt=txtPartnumber.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1) {
                txtPartnumber.value = Itemcode[0];
                var ItemID = txtPartnumberid.value;
                txtItem_id.value = txtPartnumberid.value;
                txt_JobNoid.value = document.getElementById(pageCtrlBaseStr + "txtJobNo_id").value;
                if (chkShowAll.checked) {
                    if (Itemcode[2] == txtPartnumberid.value) {
                        var strParam = "";
                        strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                        if (chkShowAll.checked == false)
                            strParam += fnconcat("JobId", OleDbTypeInteger, hid_jobid.value, 1);
                        else
                            strParam += fnconcat("JobId", OleDbTypeInteger, "", 1);

                        if (cbo_Stage.value == "-1")
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, "", 0);
                        else
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, cbo_Stage.value, 0);

                        //    strParam &=fnconcat("itemcode" , OleDbTypeVarChar  ,txt_JobNo.Value,0);
                        fnCallWS("ProductionIssuesService", strParam, "fn_GetItemData", "fn_RetItemDet")
                    }
                    else {
                        pnlPartNumber.style.display = "table-cell";
                        lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                        hidNewItemID.value = Itemcode[2];
                        hidNewPartNumber.value = Itemcode[3];
                        hidOLDItemID.value = txtPartnumberid.value;
                        hidOLDPartNumber.value = Itemcode[0];
                        if (hidStockFlag.value == "1") {
                            btnCancel.style.display = "none";
                            btnOk.style.display = "none";
                            strParam = txtPartnumberid.value + ',' + Itemcode[2];
                            SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                        }
                    }
                }
                else {
                    var strParam = "";
                    strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                    if (chkShowAll.checked == false)
                        strParam += fnconcat("JobId", OleDbTypeInteger, hid_jobid.value, 1);
                    else
                        strParam += fnconcat("JobId", OleDbTypeInteger, "", 1);

                    if (cbo_Stage.value == "-1")
                        strParam += fnconcat("JobStageID", OleDbTypeInteger, "", 0);
                    else
                        strParam += fnconcat("JobStageID", OleDbTypeInteger, cbo_Stage.value, 0);

                    //    strParam &=fnconcat("itemcode" , OleDbTypeVarChar  ,txt_JobNo.Value,0);
                    fnCallWS("ProductionIssuesService", strParam, "fn_GetItemData", "fn_RetItemDet")
                }
                if (issueAgainst.value == "0") {
                    if (Itemcode[2] == txtPartnumberid.value) {
                        var strParam = "";
                        strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                        if (chkShowAll.checked == false)
                            strParam += fnconcat("JobId", OleDbTypeInteger, hid_jobid.value, 1);
                        else
                            strParam += fnconcat("JobId", OleDbTypeInteger, "", 1);

                        if (cbo_Stage.value == "-1")
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, "", 0);
                        else
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, cbo_Stage.value, 0);

                        //    strParam &=fnconcat("itemcode" , OleDbTypeVarChar  ,txt_JobNo.Value,0);
                        fnCallWS("ProductionIssuesService", strParam, "fn_GetItemData", "fn_RetItemDet")
                    }
                    else {
                        pnlPartNumber.style.display = "table-cell";
                        lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                        hidNewItemID.value = Itemcode[2];
                        hidNewPartNumber.value = Itemcode[3];
                        hidOLDItemID.value = txtPartnumberid.value;
                        hidOLDPartNumber.value = Itemcode[0];
                        if (hidStockFlag.value == "1") {
                            btnCancel.style.display = "none";
                            btnOk.style.display = "none";
                            strParam = txtPartnumberid.value + ',' + Itemcode[2];
                            SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                        }
                    }
                }
            }
   // -- New Part Number Related Ctrl -- //   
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
             
//                if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
//                {
//                alert("This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n");
//                return false;
//                }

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
           
//            if(issueAgainst.value==0)
//            {
//                alert("Against Should be Procees Card");
//                return false;
//            }
            
//            if(trimAll(txt_BarCode.value)=="")
//            {
//                alert("Enter BarCode");
//                return false;
//            }
//            
//            var strParam="";
//            strParam =fnconcat("JobDetailID" , OleDbTypeInteger,txt_BarCode.value,0);
//            fnCallWS("ProductionIssuesService",strParam,"fnBarCodeDetails","fn_RetBarCodeDet")
        }
        if(flag==4)
        {
            
            if(trimAll(txtItem.value)=="")
            {  
                alert("Enter Item Name");
                return false;
            }

            //   postBackHiddenField(GridCtrlStr+'HiddenSecondLevel'); 
            //    var txt_JobNo="";
            //    txt_JobNo=document.getElementById(pageCtrlBaseStr+"txtJobNo");
        // -- New Part Number Related Ctrl -- // 
            var Itemcode = new Array();
            var strtxt=txtItem.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1) {
                txtItem.value = Itemcode[0];
                txtPartnumber.value = Itemcode[1];
                txtPartnumberid.value = txtItem_id.value;
                var ItemID = txtItem_id.value;
                txt_JobNoid.value = document.getElementById(pageCtrlBaseStr + "txtJobNo_id").value;
                if (chkShowAll.checked) {
                    if (Itemcode[2] == txtItem_id.value) {
                        var strParam = "";
                        strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[1], 1);
                        if (chkShowAll.checked == false)
                            strParam += fnconcat("JobId", OleDbTypeInteger, hid_jobid.value, 1);
                        else
                            strParam += fnconcat("JobId", OleDbTypeInteger, "", 1);

                        if (cbo_Stage.value == "-1")
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, "", 0);
                        else
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, cbo_Stage.value, 0);

                        //    strParam &=fnconcat("itemcode" , OleDbTypeVarChar  ,txt_JobNo.Value,0);
                        fnCallWS("ProductionIssuesService", strParam, "fn_GetItemData", "fn_RetItemDet")
                    }
                    //            else 
                    //            {
                    //            pnlPartNumber.style.display = "table-cell";
                    //            lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                    //            hidNewItemID.value = Itemcode[2];
                    //            hidNewPartNumber.value = Itemcode[3];
                    //            hidOLDItemID.value = txtPartnumberid.value;
                    //            hidOLDPartNumber.value = Itemcode[0];
                    //             if(hidStockFlag.value=="1")
                    //             {
                    //             btnCancel.style.display = "none";
                    //             btnOk.style.display = "none";
                    //             strParam = txtPartnumberid.value + ',' + Itemcode[2];
                    //             SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                    //             }
                    //            }
                }
                else {
                    var strParam = "";
                    strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[1], 1);
                    if (chkShowAll.checked == false)
                        strParam += fnconcat("JobId", OleDbTypeInteger, hid_jobid.value, 1);
                    else
                        strParam += fnconcat("JobId", OleDbTypeInteger, "", 1);

                    if (cbo_Stage.value == "-1")
                        strParam += fnconcat("JobStageID", OleDbTypeInteger, "", 0);
                    else
                        strParam += fnconcat("JobStageID", OleDbTypeInteger, cbo_Stage.value, 0);

                    //    strParam &=fnconcat("itemcode" , OleDbTypeVarChar  ,txt_JobNo.Value,0);
                    fnCallWS("ProductionIssuesService", strParam, "fn_GetItemData", "fn_RetItemDet")
                }
                if (issueAgainst.value == "0") {
                    if (ItemID == txtItem_id.value) {
                        var strParam = "";
                        strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[1], 1);
                        if (chkShowAll.checked == false)
                            strParam += fnconcat("JobId", OleDbTypeInteger, hid_jobid.value, 1);
                        else
                            strParam += fnconcat("JobId", OleDbTypeInteger, "", 1);

                        if (cbo_Stage.value == "-1")
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, "", 0);
                        else
                            strParam += fnconcat("JobStageID", OleDbTypeInteger, cbo_Stage.value, 0);

                        //    strParam &=fnconcat("itemcode" , OleDbTypeVarChar  ,txt_JobNo.Value,0);
                        fnCallWS("ProductionIssuesService", strParam, "fn_GetItemData", "fn_RetItemDet")
                    }
                    //            else 
                    //            {
                    //            pnlPartNumber.style.display = "table-cell";
                    //            lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                    //            hidNewItemID.value = Itemcode[2];
                    //            hidNewPartNumber.value = Itemcode[3];
                    //            hidOLDItemID.value = txtPartnumberid.value;
                    //            hidOLDPartNumber.value = Itemcode[0];
                    //             if(hidStockFlag.value=="1")
                    //             {
                    //             btnCancel.style.display = "none";
                    //             btnOk.style.display = "none";
                    //             strParam = txtPartnumberid.value + ',' + Itemcode[2];
                    //             SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                    //             }
                    //            }
                }
            }
   // -- New Part Number Related Ctrl -- //   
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
            txtStockInBID.value = stritems[2];
            txtQty.value = stritems[3];            
            txtuom.value= stritems[4];
            txtuomID1.value= stritems[5];
            txtuomid.value=stritems[5];
            txtUOMScale.value = stritems[6];
            txtDelFlg.value = stritems[7];            
            txt_BaseUomName.value=stritems[8];            
            txt_transuomid.value=stritems[9];
            txt_TransQty.value = stritems[10];
//            txt_SPGravity.value = stritems[11];
            txt_SPGravity.value = "1";
            txt_SerialNoType.value = stritems[12];
            txt_SerialNoName.value = stritems[14];
            
            HidUpdateMod.value="0";
//            txt_JobId.value = hid_jobid.value;
            
            if(issueAgainst.value=="1")
             {
              txt_JobId.value = hid_jobid.value;
              txt_JobRMPId.value = stritems[13];              
             } 
            else  
             {
              txt_JobId.value = "0";
              txt_JobRMPId.value = "0";
             } 
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);            
            fnreplacezero(txtQty);
        }
    }
    
    function fn_RetBarCodeDet(result)
    {
        fnElements();
        fnGetGridElements();
        var stritemdet = result;
        var stritems = stritemdet.split("^");

//        if(stritems[2]=="0" || stritems[2]=="")
//        {
//            alert("Invalid BarCode!");
//            txt_BarCode.focus();
//            return false;
//        }
        if(stritems.length !=0)
        {
            txtPartnumber.value=stritems[0];
            txtPartnumberid.value=stritems[2];
            txtItem.value = stritems[1];
            txtItemId.value = stritems[2];
            txtQty.value = stritems[3];
            txt_TransQty.value = stritems[3];
            txtuom.value= stritems[5];
            txt_BaseUomName.value=stritems[5];
            txtuomID1.value= stritems[4];
            txtuomid.value=stritems[4];
            txt_transuomid.value=stritems[4];
            txtUOMScale.value = stritems[6];
            txt_SPGravity.value = stritems[7];
            txt_JobId.value = hid_jobid.value;
            txt_JobRMPId.value = "";
            HidUpdateMod.value="0";
            txtQty.value=custRound(txtQty.value,txtUOMScale.value);
            fnreplacezero(txtQty);
        }
    }

                  
function fnvalidatepartnumber(selIndex)
{
    fnElements();
    fnGetGridElements();
    var strerrmsg = "";
if(selIndex == 1)
{    
    if(issueAgainst.value=="1")
    {
        if(trimAll(txt_JobNoid.value)=="")
        strerrmsg +="Job No \n";
        
        if(cbo_Stage.value=="-1")
          strerrmsg +="Stage \n";
  
    }

    if(cbo_StockPoint.value=="-1")
    {
        strerrmsg +="Stock Point \n";
    }

    if (strerrmsg != "")
    {
    
        alert("Enter following details\n" + strerrmsg);
         if(cbo_StockPoint.value=="-1")
             cbo_StockPoint.focus();
         else
          {   
           if(issueAgainst.value=="1")
             {
              if(trimAll(txt_JobNoid.value)=="")
                 txt_JobNo.focus();
             }
          }   
        return false;
    }
    else
    {       
        var strShowAll=0;
        if(chkShowAll.checked==true)
        strShowAll=1;
        else
        strShowAll=0;

        txt_Param = document.getElementById(PageGridCtrl+"txt_PartNumber_webfnparam");

        if(issueAgainst.value=="1")
        {
        txt_Param.value="," + txt_JobNoid.value + "," + issueAgainst.value + "," + strShowAll + "," + cbo_Stage.value;
        }
        else
        txt_Param.value="," + 0 + "," + issueAgainst.value + "," + strShowAll + "," + 0;
        return true;
    }
    }
    if(selIndex == 2)
    {    
    if(issueAgainst.value=="1")
    {
        if(trimAll(txt_JobNoid.value)=="")
        strerrmsg +="Job No \n";
        
        if(cbo_Stage.value=="-1")
          strerrmsg +="Stage \n";
  
    }

    if(cbo_StockPoint.value=="-1")
    {
        strerrmsg +="Stock Point \n";
    }

    if (strerrmsg != "")
    {
    
        alert("Enter following details\n" + strerrmsg);
         if(cbo_StockPoint.value=="-1")
             cbo_StockPoint.focus();
         else
          {   
           if(issueAgainst.value=="1")
             {
              if(trimAll(txt_JobNoid.value)=="")
                 txt_JobNo.focus();
             }
          }   
        return false;
    }
    else
    {       
        var strShowAll=0;
        if(chkShowAll.checked==true)
        strShowAll=1;
        else
        strShowAll=0;

        txt_Param = document.getElementById(PageGridCtrl+"txt_Item_webfnparam");

        if(issueAgainst.value=="1")
        {
        txt_Param.value="," + txt_JobNoid.value + "," + issueAgainst.value + "," + strShowAll + "," + cbo_Stage.value;
        }
        else
        txt_Param.value="," + 0 + "," + issueAgainst.value + "," + strShowAll + "," + 0;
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
        chkShowAllBatch.checked=false;
//        postBackHiddenField(ctrlBasestr+"hidSerialSessClear");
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

    function fnSerialnoPopup()
    {
        
        fnGetGridElements();
        fnElements();
        fnvalidatepartnumber()
        var strerrmsg = "";
       
                 
        if(trimAll(txt_PKG.value)=="0")
            txt_PKG.value="";
            
        if(trimAll(txtQty.value)=="0")
            txtQty.value="";
            
        if(trimAll(txtQty.value)=="")
            strerrmsg+="Quantity \n";                   
            
//        if(trimAll(txt_SPGravity.value)=="0" || trimAll(txt_SPGravity.value)=="")
//            strerrmsg+="This Item does not have Specify Gravity.\n Enter Specify Gravity in Item Master \n";
                                   
        if(trimAll(txt_SerialNoType.value)!="1")      
           if(trimAll(txt_PKG.value)=="")
                strerrmsg+="Packing \n";                   

        if(trimAll(txt_SerialNoType.value)=="0")
            strerrmsg+="This Item not valid for Serial No \n";

        if (strerrmsg != "")
        {
            alert("Enter following details\n" + strerrmsg);
            postBackHiddenField(ctrlBasestr+"hidSerialSessClear");
            return false;
        }
        else
        {
            HidSoQty.value="";
            HidSoPack.value="";
            HidSoScale.value="";
            HidItemID.value="";
            HidSODetailID.value="";
            HidPartNumber.value="";
            
            HidSoQty.value=txtQty.value;
            HidSoPack.value=txt_PKG.value;
            HidSoScale.value=txtUOMScale.value;
            HidItemID.value=txtItemId.value;
            HidPartNumber.value=txtPartnumber.value;
            
            if(issueAgainst.value == "0")
               HidSODetailID.value=0;
            else
               HidSODetailID.value=txt_JobRMPId.value;
             
            HidSNoType.value=txt_SerialNoType.value;
            HidSerialType.value = txt_SerialNoType.value;

            postBackHiddenField(ctrlBasestr+"HidSerialNo");
            return true;
        }
    }
    
    function fnSeSNoItemValidation()
    {       
        fnElements();
        
        var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
        var showAll;
        for(inti=0;inti<=grdSerialNo.rows.length;inti++)
        {
            if((inti + 2) < 10)
              strPrefix = "grdSerialNo_ctl0";
            else
              strPrefix="grdSerialNo_ctl";

            if(chkShowAllBatch.checked==true)
                showAll = 1
            else
                showAll = 0
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
            if (UsrCtrlSerialNo.value == "")
                {
                   UsrCtrlSerialNo.value = "";
                   txtSerialNo.value = "";
                }
            txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
            txtParam.value ="," + txtItemId.value + "," + txt_SerialNoType.value + "," + issueAgainst.value + "," + showAll + "," + txt_JobId.value + "," + txt_JobRMPId.value + "," + cbo_StockPoint.value;
        }
    }
    
    
    function fnSerialNoselected()
    {       
        
        var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
        var strerrmsg="";
        var txtSerialNo="";

        for(inti=0;inti<=grdSerialNo.rows.length-1;inti++)
        {
            if((inti + 2) < 10)
                strPrefix = "grdSerialNo_ctl0";
            else
                strPrefix="grdSerialNo_ctl";
            
            txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
            UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
            UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
            txtQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
            txtEHSerialID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtEHSerialID");
            txtHidQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
            
            var strQtySplit=UsrCtrlSerialNoID.value;
//            if(strQtySplit!="")
//            {
//                var strQty=strQtySplit.split(":");
//                
//                if(fnIsValidNumber(strQty[1])==true)
//                {
//                    txtEHSerialID.value=strQty[0];
//                    txtQty.value=strQty[1];
//                }
//            }
              if(strQtySplit!="")
              { 
                  var strQty=strQtySplit.split(":");

                  if(fnIsValidNumber(strQty[1])==true)
                  {
                       txtEHSerialID.value=strQty[0];
                       if (HidSerialType.value == "1")
                       {
                         txtQty.value=1;
                         txtHidQty.value=1;
                       }
                      else
                       {
                         txtQty.value=strQty[1];
                         txtHidQty.value=strQty[1];
                       }
                   }
               }
        
            txtSerialNo.value =UsrCtrlSerialNo.value;
        }
    }
   
    function fnSnoAdd()
    {        
        fnGetGridElements();
        fnElements();
        var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
        var strerrmsg="";
        var txtSerialNoQty="0.00";

       if(grdSerialNo!=null)
        for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
        {
        if((inti + 2) < 10)
        strPrefix = "grdSerialNo_ctl0";
        else
        strPrefix="grdSerialNo_ctl";

        txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
        txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
        UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
        UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
        txt_SnoHidQuantity=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
        txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);        
        
        if(trimAll(txtSerialNo.value)=="")
                strerrmsg="SerialNo should not be Empty \n";
                
        if(trimAll(txt_SnoQty.value)=="")
                strerrmsg= strerrmsg + "Quantity should not be Empty \n";
        
        if(trimAll(UsrCtrlSerialNoID.value)=="")
                strerrmsg= strerrmsg + "Invalid Serial No\n";
                
        if(parseInt(UsrCtrlSerialNoID.value)>=1)
          if(txt_SerialNoType.value=="3")
            {
              if(trimAll(txt_SnoHidQuantity.value)!="" && trimAll(txt_SnoQty.value)!="")
               {
                   if(parseFloat(txt_SnoQty.value)>parseFloat(txt_SnoHidQuantity.value))
                   strerrmsg= strerrmsg + txtSerialNo.value+ " - Quantity should be Less then Batch Quantity ("+txt_SnoHidQuantity.value+ ")\n";
               }
            } 
                
        if (strerrmsg != "")
        {
        
            alert("Enter Valid Data for \n"+ strerrmsg); 
            HidSNoFlag.value = "";          
            postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");            
            //postBackHiddenField(ctrlBasestr+"HidSerialNo");
            return false;
        }
        }
        
        if(trimAll(txt_transuomid.value)== trimAll(txtuomid.value))
            {
                 txtQty.value = txtSerialNoQty;
                 txt_TransQty.value = txtSerialNoQty;
            }
        else
            {   
                txtQty.value = txtSerialNoQty;
                fnUomConversion(txtuomid.value, txt_transuomid.value,txtSerialNoQty,0,txt_SPGravity.value,txt_BaseUomName.value, txtuom.value,txtItemId.value,cbo_StockPoint.value,hid_spiss.value,1,0,fnComConUOMDataresult);
            }
                
        txt_PKG.value = grdSerialNo.rows.length-1;
        HidSNoFlag.value="1";
        postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
       
    }
    
    function fnSnoAddClear()
    {
        lblQtyErrMsg=document.getElementById(pageCtrlBaseStr+"lblQtyErrMsg") 
        lblQtyErrMsg.value =""; 
        pnlSerialNo=document.getElementById(pageCtrlBaseStr+"pnlSerialNo");
        pnlSerialNo.style.display="none";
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
    function fnPartnoSelect(flagIndex)
     {
        
        fnGetGridElements();
        fnElements();
        if (flagIndex == 0) 
        {
            strParam =fnconcat("itemcode" , OleDbTypeVarChar  , hidOLDPartNumber.value,1);
            if (chkShowAll.checked==false)
              strParam +=fnconcat("JobId" , OleDbTypeInteger,hid_jobid.value,1);
            else
              strParam +=fnconcat("JobId" , OleDbTypeInteger,"",1);
            
             if(cbo_Stage.value=="-1")
               strParam +=fnconcat("JobStageID" , OleDbTypeInteger,"",0);
            else
               strParam +=fnconcat("JobStageID" , OleDbTypeInteger,cbo_Stage.value,0);
                
            //    strParam &=fnconcat("itemcode" , OleDbTypeVarChar  ,txt_JobNo.Value,0);

           fnCallWS("ProductionIssuesService", strParam, "fn_GetItemData", "fn_RetItemDet")    
        }
        else if (flagIndex == 1)
         {
            txtPartnumberid.value = hidNewItemID.value;
            txtPartnumber.value = hidNewPartNumber.value;
            fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//            strParam =fnconcat("itemcode" , OleDbTypeVarChar  , hidNewPartNumber.value,1);
//            if (chkShowAll.checked==false)
//              strParam +=fnconcat("JobId" , OleDbTypeInteger,hid_jobid.value,1);
//            else
//              strParam +=fnconcat("JobId" , OleDbTypeInteger,"",1);
//            
//             if(cbo_Stage.value=="-1")
//               strParam +=fnconcat("JobStageID" , OleDbTypeInteger,"",0);
//            else
//               strParam +=fnconcat("JobStageID" , OleDbTypeInteger,cbo_Stage.value,0);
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
            txtPartnumber.value = stritems[1];
            txtPartnumberid.value = stritems[0];
            fnSelectItem(1);
        }
    }
