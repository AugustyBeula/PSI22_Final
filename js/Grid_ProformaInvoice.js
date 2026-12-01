var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;

  var DDL_NO;
  var DDL_NOID;
  var DDL_PartNumber;
  var DDL_PartNumberID;
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtRate;
  var txtQty;
  var txtAmount;
  var txtuom;
  var txtuomid;
  var lblMsg;
  var txt_IDisPer;
  var txt_SaleRate;
  var txt_CDisPer;
  var txt_ChangeIndex;
  var btn_InvNo;
  var ddItem;
  var txtID;
  var txtNO;
  var SelItem; 
  var txt_CurrentQty;
  var txt_EnterableQty;
  var btn_Item;
  var taxpercent;
  var txt_FixedRate;
  var txt_AmountVat;
  var chk_Vat2;
  var txtPartnumberid;
  var pnlFOURTHLEVEL;
  var pnlTHIRDLEVEL;
  var txt_RT;
  var txt_Item_DetailId_Id;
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
  var txt_Service;  
  var txt_Spec;
  var txt_ItemId;
function AgainDCdirectresult(result)
{    
    fnGetGridElements();
    var txt_Taxid = document.getElementById(Gridctrlstr+"txt_Taxid");
    var txt_UOMScale= document.getElementById(Gridctrlstr+"txt_UOMScale");
    var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride");    
    var res = result;
    var det = res.split("^");
    
    if (det.length !=0)
    {
        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txt_SaleRate);
        fnTruncateDecimal(txt_IDisPer);
        fnTruncateDecimal(txt_CDisPer);
        fnTruncateDecimal(txt_FixedRate);
        fnTruncateDecimal(txtQty);
        fnTruncateDecimal(txt_AmountVat);
        
        if(rateover.value=="0")
        {       
//                    txtRate.disabled=true;
//                    txt_SaleRate.disabled=true;
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_FixedRate.disabled=true;
            txt_FixedRate.className="txtbox_bold";
//                    txtRate.className="txtbox_bold";
//                    txt_SaleRate.className="txtbox_bold";
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        } 
        else
        {       
//                    txtRate.disabled=false;
            //Ideatec 29-Jul-2008 Nathan
            //txt_SaleRate.disabled=false;
            //Ideatec 29-Jul-2008 Nathan
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_FixedRate.disabled=false; 
            txt_FixedRate.className="txtbox";
//                    txtRate.className="txtbox";
//                    txt_SaleRate.className="txtbox";
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";   
        }
        
        txt_AmountVat.value = det[0];
        txt_Taxid.value = det[1];
        txtRate.value = custRound(det[2],RatePrecision);
        txt_RT.value =det[3];
        txt_SaleRate.value = custRound(det[4],RatePrecision);
        txt_IDisPer.value = det[5];
        txt_CDisPer.value = det[6];
        txtItem.value = det[7];
        txt_FixedRate.value =custRound(det[8],RatePrecision);
        txtItemId.value = det[9];
        txtuom.value = det[10];
        txtuomid.value = det[11];
        txtQty.value =custRound(det[12],det[14]);
        txtAmount.value =custRound(det[13],RatePrecision);
        txt_UOMScale.value = det[14];
        txt_Service.value = det[15];
        txt_Spec.value=det[16];
        
        if(det[3]=="1")
        {
            txt_FixedRate.className=CustomerRate;
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        }
        else if(det[3]=="2")
        {
            txt_FixedRate.className=ItemRate ;
            
            if (rateover.value=="1")
            {        
                txt_IDisPer.disabled=false;
                txt_CDisPer.disabled=false;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
            }
        }
        else if(det[3]=="3")
        {
            txt_FixedRate.className=WithOutItemRate;
            
            if (rateover.value=="1")
            {        
                txt_IDisPer.disabled=false;
                txt_CDisPer.disabled=false;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
            }
        }
        
        if (det[15] == "1")
        {
          txt_IDisPer.disabled=false;
          txt_CDisPer.disabled=false;
          //txtQty.disabled=true;
          //txtQty.value =1;
          if (txt_SaleRate.value >0)
           {
           txtAmount.value = parseFloat(custRound(txt_SaleRate.value,RatePrecision))  * parseFloat(txtQty.value);
           txtAmount.value=custRound((txtAmount.value),RatePrecision);
           }
          txt_IDisPer.className="txtbox_bold";
          txt_CDisPer.className="txtbox_bold";
        }
        else{
         txt_IDisPer.disabled=false;
         txt_CDisPer.disabled=false;
         txtQty.disabled=false;
         txt_IDisPer.className="txtbox_bold";
         txt_CDisPer.className="txtbox_bold";
        }
        
        
        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txt_SaleRate);
        fnTruncateDecimal(txt_IDisPer);
        fnTruncateDecimal(txt_CDisPer);
        fnTruncateDecimal(txt_FixedRate);
        fnTruncateDecimal(txtQty);
        fnTruncateDecimal(txt_AmountVat)
        fnreplacezero(txtAmount);
        fnreplacezero(txtRate);
        fnreplacezero(txt_SaleRate);
        fnreplacezero(txt_IDisPer);
        fnreplacezero(txt_CDisPer);
        fnreplacezero(txt_FixedRate);
        fnreplacezero(txtQty);   
        fnreplacezero(txt_AmountVat)
    }
}
function AgainSodirectresult(result)
{    
    fnGetGridElements();
    var txt_Taxid = document.getElementById(Gridctrlstr+"txt_Taxid");
    var txt_UOMScale= document.getElementById(Gridctrlstr+"txt_UOMScale");
    var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride");    
    var res = result;
    var det = res.split("^");
    
    if (det.length !=0)
    {
        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txt_SaleRate);
        fnTruncateDecimal(txt_IDisPer);
        fnTruncateDecimal(txt_CDisPer);
        fnTruncateDecimal(txt_FixedRate);
        fnTruncateDecimal(txtQty);
        fnTruncateDecimal(txt_AmountVat);
        
        if(rateover.value=="0")
        {       
//                    txtRate.disabled=true;
//                    txt_SaleRate.disabled=true;
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_FixedRate.disabled=true;
            txt_FixedRate.className="txtbox_bold";
//                    txtRate.className="txtbox_bold";
//                    txt_SaleRate.className="txtbox_bold";
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        } 
        else
        {       
//                    txtRate.disabled=false;
            //Ideatec 29-Jul-2008 Nathan
            //txt_SaleRate.disabled=false;
            //Ideatec 29-Jul-2008 Nathan
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_FixedRate.disabled=false; 
            txt_FixedRate.className="txtbox";
//           txtRate.className="txtbox";
//           txt_SaleRate.className="txtbox";
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";   
        }
        
        txt_AmountVat.value = det[0];
        txt_Taxid.value = det[1];
        txtRate.value = custRound(det[2],RatePrecision);
        txt_RT.value =det[3];
        txt_SaleRate.value = custRound(det[4],RatePrecision);
        txt_IDisPer.value = det[5];
        txt_CDisPer.value = det[6];
        txtItem.value = det[7];
        txt_FixedRate.value =custRound(det[8],RatePrecision);
        txtItemId.value = det[9];
        txtuom.value = det[10];
        txtuomid.value = det[11];
        txtQty.value =custRound(det[12],det[14]);
        txtAmount.value =custRound(det[13],RatePrecision);
        txt_UOMScale.value = det[14];
        txt_Service.value=det[15];
        txt_Spec.value=det[16];
//        txtPartnumber.value =det[17]; 
//        DDL_PartNumber.value = det[17];
      
        
        if(det[3]=="1")
        {
            txt_FixedRate.className=CustomerRate;
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        }
        else if(det[3]=="2")
        {
            txt_FixedRate.className=ItemRate ;
            
            if (rateover.value=="1")
            {        
                txt_IDisPer.disabled=false;
                txt_CDisPer.disabled=false;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
            }
        }
        else if(det[3]=="3")
        {
            txt_FixedRate.className=WithOutItemRate;
            
            if (rateover.value=="1")
            {        
                txt_IDisPer.disabled=false;
                txt_CDisPer.disabled=false;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
            }
        }
        
        if (det[15] == "1")
        {
          txt_IDisPer.disabled=false;
          txt_CDisPer.disabled=false;
          //txtQty.disabled=true;
          //txtQty.value=1;
          if (txt_SaleRate.value >0)
           {
           txtAmount.value = parseFloat(custRound(txt_SaleRate.value,RatePrecision))  * parseFloat(txtQty.value);
           txtAmount.value=custRound((txtAmount.value),RatePrecision);
           }
          txt_IDisPer.className="txtbox_bold";
          txt_CDisPer.className="txtbox_bold";
        }
        else{
        txt_IDisPer.disabled=false;
        txt_CDisPer.disabled=false;
        txtQty.disabled=false;
        txt_IDisPer.className="txtbox_bold";
        txt_CDisPer.className="txtbox_bold";
        }
        
        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txt_SaleRate);
        fnTruncateDecimal(txt_IDisPer);
        fnTruncateDecimal(txt_CDisPer);
        fnTruncateDecimal(txt_FixedRate);
        fnTruncateDecimal(txtQty);
        fnTruncateDecimal(txt_AmountVat)
        fnreplacezero(txtAmount);
        fnreplacezero(txtRate);
        fnreplacezero(txt_SaleRate);
        fnreplacezero(txt_IDisPer);
        fnreplacezero(txt_CDisPer);
        fnreplacezero(txt_FixedRate);
        fnreplacezero(txtQty);   
        fnreplacezero(txt_AmountVat)
    }
}

//  Ideatec 29-Jul-2008 Nathan
//  var changedrate = "usrchange_rate"
//  var customerrate = "customer_rate"
//  var defaultrate = "withoutbranch_rate"

//  var branchrate = "txtbox"  
//  var branchrate = "txtbox_color"  
//  Ideatec 29-Jul-2008 Nathan  

function fnGeneral()
{
}

function fnOpenPopUp()
{
    txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
    chkForm17=document.getElementById(pageCtrlBaseStr+"chkForm17");
    cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
    txtDate=document.getElementById(pageCtrlBaseStr+"txtDate");
    cboTax=document.getElementById(pageCtrlBaseStr+"cboTax");
    ChkIsVat=document.getElementById(pageCtrlBaseStr+"ChkIsVat");
    hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
    hidservicetaxyesno=document.getElementById(pageCtrlBaseStr+"hidservicetaxyesno");
    hidservicetaxpercent=document.getElementById(pageCtrlBaseStr+"hidservicetaxpercent");
    hidswacchtaxpercent=document.getElementById(pageCtrlBaseStr+"hidswacchtaxpercent");
    hidkrishitaxpercent=document.getElementById(pageCtrlBaseStr+"hidkrishitaxpercent");
    chkisGST=document.getElementById(pageCtrlBaseStr+"chkisGST");
    var IsVat;
    var IsForm17;
    
    if (ChkIsVat.checked==true || chkisGST.checked==true)
        IsVat = 1;
    else
        IsVat = 0;
        
    if(chkForm17.checked==true)
        IsForm17=1;
    else
        IsForm17=0;
    
    if(IsVat == 0 && cboTax.value == "-1")
    {
        alert("Select tax and try again");
        return false;                
    }
    
    if(hidcustomerid.value=="")
    {
        alert("Select Customer and try again");
        return false;                
    }
    
    switch(cboBillAgainst.value)
    {
        case "1":
            window.open("../Search/ProformaInvoiceDirectItemSearchVer1.aspx?DtNm=SessProfInv&DetailFieldNm=ProInvDetailID&ModIndex=2&chkRQ=1&customerid=" + hidcustomerid.value + "&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24; );
        break;
        case "2":    
            window.open("../Search/GN_ProformaInvoiceSOSearchVer1.aspx?dtnm=SessProfInv&tgnm=sr_ProformaInvoice_SO&dtfieldnm=Item_DetailId_id&pkfieldnm=IA09__SaleOrderDetailID&uomscale=IA12__Scale&IsVat=" + IsVat + "&Date='" + txtDate.value + "'&taxid=" + cboTax.value + "&customerid=" + hidcustomerid.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24;);
        break;
        case "3":
            window.open("../Search/ProformaInvoiceDCSSearchVer1.aspx?dtnm=SessProfInv&tgnm=sr_ProformaInvoice_DC&dtfieldnm=Item_DetailId_id&pkfieldnm=IA10__DCSaleDetailID&uomscale=IA13__Scale&IsVat=" + IsVat + "&Date='" + txtDate.value + "'&taxid=" + cboTax.value + "&customerid=" + hidcustomerid.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24;);
            
        break;
        case "4":
            window.open("../Search/GN_ProformaInvoiceJobSearchVer1.aspx?dtnm=SessProfInv&tgnm=sr_ProformaInvoice_JOB&dtfieldnm=ID&pkfieldnm=IA00__JobID&uomscale=IA06__Scale&IsVat=" + IsVat + "&Date='" + txtDate.value + "'&taxid=" + cboTax.value + "&servicetaxpercent=" + hidservicetaxpercent.value + "&servicetaxyesno=" + hidservicetaxyesno.value + "&customerid=" + hidcustomerid.value + "&customerTypeID=" + IsForm17 + "&swacchtaxpercent=" + hidswacchtaxpercent.value + "&krishitaxpercent=" + hidkrishitaxpercent.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24;);
        break;  
    }
}

function fnTruncateDecimal(textbox)
{
    if (textbox.value!="")
    {
        var fx = parseFloat(textbox.value)
        //textbox.value= fx.toFixed(2);
    }
    else
    {
        textbox.value="0.00"
    }
    
    if (isNaN(textbox.value))
        textbox.value="0.00"
}  

function fnreplacezero(textbox)   
{
    if ( parseFloat(textbox.value)==0)
        textbox.value=""
}
 
function fnaggrid()
{
    fnGetGridElements()
    fnElements();
    cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
////    cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
    txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
    pLabour=document.getElementById(pageCtrlBaseStr+"pLabour");
    btnnewitem=document.getElementById(pageCtrlBaseStr+"btnnewitem"); 
    btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase"); 
    btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
    pnlFOURTHLEVEL=document.getElementById(pageCtrlBaseStr+"pnlFOURTHLEVEL");
    pnlTHIRDLEVEL=document.getElementById(pageCtrlBaseStr+"pnlTHIRDLEVEL");
    
    invtypechange();
    fncolorgrid()
    
    if (cboBillAgainst.value=="1" || cboBillAgainst.value=="5" || cboBillAgainst.value=="6")
    {
//                txtReference.disabled = true;                
        if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
        {
            document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "none";     
            document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";
        }
        else
        {
            document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "table-cell";     
            document.getElementById(pageCtrlBaseStr+"btnSearch").style.display ="table-cell";  
        }
    }
    else
    {
        txtReference.disabled = false;
        btnnew.style.display = "none";
        if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
        {
            document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";                 
        }
    }
    
    if (cboBillAgainst.value=="4") 
    {
        GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
        if(GridBtnAdd!=null)
            GridBtnAdd.style.display="none";
    }
    
    var gv_ID1=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    var chk_Vat= document.getElementById(pageCtrlBaseStr+"chkIsVat")
    
    if (chk_Vat.checked == false && chkisGST.checked==false)
    {
        if (gv_ID1!= null)
        {
            for(i=0;i<gv_ID1.rows.length;i++)
            {
                gv_ID1.rows[i].cells[gv_ID1.rows[i].cells.length - 8].style.display = "none";
            }                      
        }
    }
    else
    {
        if (gv_ID1!= null)
        {
            for(i=0;i<gv_ID1.rows.length;i++)
            {
                gv_ID1.rows[i].cells[gv_ID1.rows[i].cells.length - 8].style.display = "table-cell";
            }                      
        }
    }
    
    if (cboBillAgainst.value=="4")
    {
        pLabour.style.display="table-cell";
    }
    else
    {
        pLabour.style.display="none";
    }
    
    if (cboBillAgainst.value=="1" || cboBillAgainst.value=="5" || cboBillAgainst.value=="6")
    {
        pnlFOURTHLEVEL.style.display="table-cell";
    }
    else
    {
        pnlFOURTHLEVEL.style.display="none";
    }
    
    if (cboBillAgainst.value=="5")
    {
        pnlTHIRDLEVEL.style.display="none";
    }
    else
    {
        pnlTHIRDLEVEL.style.display="table-cell";
    }
////    if(trimAll(hidpb.value)=="" || trimAll(hidpb.value)=="0")
////    {
////    if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
////    {
////        cboStockPoint.disabled=false;          
////    }
////    else
////    {
////        cboStockPoint.disabled=true;          
////    }
////    }
    
    if(cboBillAgainst.value=="1" || cboBillAgainst.value=="6")
    {
        if(btn_Item!=null)
        btn_Item.style.display="table-cell"
        if(gv_ID!=null)
        {
            for(i=0;i<gv_ID.rows.length;i++)
            {
                gv_ID.rows[i].cells[1].style.display = "none";
                gv_ID.rows[i].cells[3].style.display = "none";
                gv_ID.rows[i].cells[5].style.display = "table-cell";
            }
        }
    }
    else
    { 
        if(btn_Item!=null)
        btn_Item.style.display="none"
            if(gv_ID!=null)
            {
                for(i=0;i<gv_ID.rows.length;i++)
                {
                    gv_ID.rows[i].cells[1].style.display = "table-cell";
                    gv_ID.rows[i].cells[3].style.display = "table-cell";
                    gv_ID.rows[i].cells[5].style.display = "none";
                }
            }
    }
}       

function fnGetGridElements()
{
    DDL_NO=document.getElementById(Gridctrlstr+"DDL_NO_txtsearch");
    DDL_NOID=document.getElementById(Gridctrlstr+"DDL_NO_id");
    DDL_PartNumber=document.getElementById(Gridctrlstr+"DDL_PartNumber_txtsearch");
    DDL_PartNumberID=document.getElementById(Gridctrlstr+"DDL_PartNumber_id");
    txtPartnumber=document.getElementById(Gridctrlstr+"DDL_PN_txtsearch");
    txtPartnumberid=document.getElementById(Gridctrlstr+"DDL_PN_id");
    txtItem=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
    txtItemId=document.getElementById(Gridctrlstr+"txt_Itemid");
    txt_ItemId=document.getElementById(Gridctrlstr+"txt_Item_id");
    txtRate=document.getElementById(Gridctrlstr+"txt_Rate");
    txtQty=document.getElementById(Gridctrlstr+"txt_Qty");
    txtuom=document.getElementById(Gridctrlstr+"txt_uom");
    txtuomid=document.getElementById(Gridctrlstr+"txt_uomid");
    txtAmount=document.getElementById(Gridctrlstr+"txt_Amount");
    txt_IDisPer=document.getElementById(Gridctrlstr+"txt_IDisPer");
    txt_SaleRate=document.getElementById(Gridctrlstr+"txt_SaleRate");
    txt_CDisPer=document.getElementById(Gridctrlstr+"txt_CDisPer");
    txt_ChangeIndex=document.getElementById(ctrlSecondstr+"txtChangeIndex");
    txtNO=document.getElementById(Gridctrlstr+"txt_NO");
    txtID=document.getElementById(Gridctrlstr+"txt_ID");
    ddItem=document.getElementById(Gridctrlstr+"dd_Item_DetailId");
    txt_CurrentQty=document.getElementById(Gridctrlstr+"txt_CurrentQty");
    btn_Item=document.getElementById(Gridctrlstr+"btn_Itm");
    txt_EnterableQty=document.getElementById(Gridctrlstr+"txt_EnterableQty");
    btn_InvNo=document.getElementById(Gridctrlstr+"btn_InvNo");

    taxpercent=document.getElementById(pageCtrlBaseStr+"taxpercent")
    txt_FixedRate=document.getElementById(Gridctrlstr+"txt_FixedRate");
    txt_AmountVat=document.getElementById(Gridctrlstr+"txt_AmountVat");
    chk_Vat2= document.getElementById(pageCtrlBaseStr+"chkIsVat");
    txt_RT=document.getElementById(Gridctrlstr+"txt_RT");
    txt_Item_DetailId_Id=document.getElementById(Gridctrlstr+"txt_Item_DetailId_Id");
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
    
    txt_Service=document.getElementById(Gridctrlstr+"txt_Service");
     txt_Spec=document.getElementById(Gridctrlstr+"txt_Spec");
    
}

function fnGridValidate()
{
    var strerrmsg="";
    fnGetGridElements();
    fnGridBtnCtrl(false, ctrlstr);
    var cboBillAgainst2=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
    var hidqtyoverride=document.getElementById(pageCtrlBaseStr+"hidqtyoverride");
    hidpb=document.getElementById(pageCtrlBaseStr+"hidpb");
    hidcustomerid=document.getElementById(pageCtrlBaseStr+"hidcustomerid");
    
    if(hidcustomerid.value=="")
    {
        strerrmsg+="Customer\n";
    }

    if (cboBillAgainst2.value != "1")
    {
        if (trimAll(DDL_NOID.value)=="")
            strerrmsg+="No\n";
        
//        if(txtItemId.value=="")
//            strerrmsg+="Item\n";
        
        if(txtItemId.value=="")
            strerrmsg+="Item\n";
    } 
    else
    {  
        //Nathan  7-10-2008
        //txtNO.value= 0;   
        if(trimAll(txtPartnumberid.value)=="") 
            strerrmsg+="Part Number\n";
            
        //        if(txtItemId.value=="")
//            strerrmsg+="Item\n";
        
        if(txtItemId.value=="")
            strerrmsg+="Item\n";
    }
    
    if (cboBillAgainst2.value != "1")
    {
        if (trimAll(DDL_NOID.value)!="")
        if(trimAll(DDL_PartNumberID.value)=="")
            strerrmsg+="Part Number \n";
    }
    
       var tc=txt_Spec.value.length;
                if(tc>1000)
                strerrmsg+="Spec length with in 1000 Characters\n";  
     
    if(parseFloat(txt_SaleRate.value)==0 || trimAll(txt_SaleRate.value)=="") 
        strerrmsg+="Sale Rate should be greater than zero\n";
    
    if(parseFloat(txt_FixedRate.value)==0 || trimAll(txt_FixedRate.value)=="") 
        strerrmsg+="Fixed Rate should be greater than zero\n";
    
    if(parseFloat(txtRate.value)==0 || trimAll(txtRate.value)=="") 
        strerrmsg+="Rate should be greater than zero\n";
    
    if(parseFloat(txtQty.value)==0 || trimAll(txtQty.value)=="") 
        strerrmsg+="Qty should be greater than zero\n";
    
    if(parseFloat(txtAmount.value)==0 || trimAll(txtAmount.value)=="") 
        strerrmsg+="Amount should be greater than zero\n";
    
    if(parseFloat(txt_IDisPer.value)>0 && parseFloat(txt_CDisPer.value)>0)
        strerrmsg+="Any One Discount \n";
        
    if(parseFloat(txt_IDisPer.value)>99.99)
        strerrmsg+="Item Discount Should be 99.99\n";
    
    if(parseFloat(txt_CDisPer.value)>99.99)
        strerrmsg+="Customer Discount Should be 99.99\n";
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        fnGridBtnCtrl(true, ctrlstr);
        return false;
    }
    else
    {
        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txt_SaleRate);
        fnTruncateDecimal(txt_IDisPer);
        fnTruncateDecimal(txt_CDisPer);
        fnTruncateDecimal(txt_FixedRate);
        fnTruncateDecimal(txtQty);
        fnTruncateDecimal(txt_AmountVat)
        return true;
    }
}

function fnChange()
{   
    var strerrmsg="";
    fnGetGridElements();
    fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnTruncateDecimal(txt_IDisPer);
    fnTruncateDecimal(txt_CDisPer);
    fnTruncateDecimal(txt_FixedRate);
    fnTruncateDecimal(txtQty);       
    fnTruncateDecimal(txt_AmountVat)
    var txtUOMScale = document.getElementById(Gridctrlstr+"txt_UOMScale");
    
    if(trimAll(txtRate.value)=="") 
        txtRate.value="0.00"
        
    if(trimAll(txtQty.value)=="") 
        txtQty.value="0.00"
        
    // txtRate.value=custRound(txtRate.value,2);
    if(parseFloat(txtQty.value)!=0)
        txtQty.value=custRound(txtQty.value,txtUOMScale.value);
        
    if(trimAll(strerrmsg)=="")
    {
        var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value)))
        txtAmount.value = custRound(salerate.toString(),RatePrecision)  * parseFloat(txtQty.value)
        txtAmount.value=custRound((txtAmount.value),RatePrecision);         
        txt_SaleRate.value = custRound(salerate.toString(),RatePrecision);
        //  txt_SaleRate.value=custRound(txt_SaleRate.value,2);
    }
    
    fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnreplacezero(txtAmount);
    fnreplacezero(txtRate);
    fnreplacezero(txt_SaleRate);
    fnreplacezero(txt_IDisPer);
    fnreplacezero(txt_CDisPer);
    fnreplacezero(txt_FixedRate);
    fnreplacezero(txtQty);       
    fnreplacezero(txt_AmountVat)
    
    if(strerrmsg!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg);
        return false;
    }
    else
        return true;
}

function fnChangeSaleRate()
{
    fnGetGridElements();
    fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnTruncateDecimal(txt_IDisPer);
    fnTruncateDecimal(txt_CDisPer);
    fnTruncateDecimal(txt_FixedRate);
    fnTruncateDecimal(txtQty);
    fnTruncateDecimal(txt_AmountVat);
    txtRate.value = parseFloat(txt_SaleRate.value) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value)) + ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value));
    // txtRate.value=custRound(txtRate.value,2);
    fnChange();
}

function changefixedrate()
{
    
    fnGetGridElements();
    fnElements();
    fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnTruncateDecimal(txt_IDisPer);
    fnTruncateDecimal(txt_CDisPer);
    fnTruncateDecimal(txt_FixedRate);
    fnTruncateDecimal(txtQty);
    fnTruncateDecimal(txt_AmountVat);
    txt_RT.value = "4"
    txt_FixedRate.className=ChangedRate ;
    
//    if(chk_Vat2.checked==true)
//    {
//        txtRate.value= parseFloat(txt_FixedRate.value) / (1 + (parseFloat(txt_AmountVat.value)/100))
        txtRate.value= parseFloat(txt_FixedRate.value); 
        fnTruncateDecimal(txtRate);
//    }
//    else
//    {
//        if (parseFloat(taxpercent.value)==0 || taxpercent.value =="")
//        {
//            alert("Select tax first and try again");
//            txt_FixedRate.value="0.00";
//            return false;
//        }
//        strparam = cboTax.value + "#" + txt_FixedRate.value
//        fnCallWS("ProformaInvoiceService",strparam,"sb_FixedrateTax","FixedrateTax")
//        
//        //txtRate.value= parseFloat(txt_FixedRate.value) / (1 + (parseFloat(cboTax.value)/100))
//        fnTruncateDecimal(txtRate);
//    }
    fnChange();
}

function FixedrateTax(result)
{
    fnGetGridElements();
    
    fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnTruncateDecimal(txt_IDisPer);
    fnTruncateDecimal(txt_CDisPer);
    fnTruncateDecimal(txt_FixedRate);
    fnTruncateDecimal(txtQty);       
    fnTruncateDecimal(txt_AmountVat)
    
    txtRate.value=result;
    var salerate =(parseFloat(txtRate.value) - ((parseFloat(txtRate.value)/100) * parseFloat(txt_IDisPer.value))- ((parseFloat(txtRate.value)/100) * parseFloat(txt_CDisPer.value)))
    txtAmount.value = salerate  * parseFloat(txtQty.value);
    txtAmount.value=custRound((txtAmount.value),RatePrecision);
    //    txtAmount.value=custRound(txtAmount.value,2);         
    txt_SaleRate.value = custRound(salerate,RatePrecision);
    
     fnTruncateDecimal(txtAmount);
    fnTruncateDecimal(txtRate);
    fnTruncateDecimal(txt_SaleRate);
    fnreplacezero(txtAmount);
    fnreplacezero(txtRate);
    fnreplacezero(txt_SaleRate);
    fnreplacezero(txt_IDisPer);
    fnreplacezero(txt_CDisPer);
    fnreplacezero(txt_FixedRate);
    fnreplacezero(txtQty);       
    fnreplacezero(txt_AmountVat)
    
}

function fnNewItem(result)
{
    var strItemid= result.split(":");
    txtPartnumber=document.getElementById(Gridctrlstr+"DDL_PN_txtsearch");
    txtPartnumber.value=strItemid[1];
    txtPartnumberid=document.getElementById(Gridctrlstr+"DDL_PN_id");
    txtPartnumberid.value=strItemid[0];
    fnSelectItem(3);
}
         
function fnSelectItem(selIndex)
{
    
    fnGetGridElements();
    fnElements();
    txt_ChangeIndex.value=selIndex;
    var strerrmsg=""
    if(selIndex==1)
    {
        if(trimAll(DDL_NO.value)=="")
            strerrmsg +=("No \n");
            
        if (strerrmsg != "")
        {
            alert("Enter Valid Data for: \n" + strerrmsg)
            return false; 
        }
        else
        {
//Nathan                
//                    var Itemcode = new Array();
//                    var strtxt=DDL_NO.value;
//                    Itemcode = strtxt.split("/");
//                    DDL_NO.value = Itemcode[0];                            
            txtID.value=DDL_NOID.value;
             if(cboBillAgainst.value=="2")
                    {
                            
                        strparam  = fnconcat("SaleorderID" , OleDbTypeBigInt  ,DDL_NOID.value,0);
                       
                        fnCallWS("ProformaInvoiceService",strparam,"GetSoDelData","AgainSodelresult")
                    }
//Nathan
            return true;
        }
    }

    if(selIndex==2)
    {
        if(trimAll(DDL_NOID.value)=="")
            strerrmsg +=("No \n");
        
        if(trimAll(DDL_PartNumberID.value)=="")
            strerrmsg +=("Part Number \n");
        
        if (strerrmsg != "")
        {
            alert("Enter Valid Data for: \n" + strerrmsg)
            return false; 
        }
        else
        {
            var Itemcode = new Array();
            var strtxt=DDL_PartNumber.value;
            Itemcode = strtxt.split(",");
//                    DDL_NO.value = Itemcode[0];  
            DDL_PartNumber.value=Itemcode[0];
            txt_Item_DetailId_Id.value=DDL_PartNumberID.value;
            var strparam =""
            var IsForm17;
                if(chkForm17.checked==true)
                    IsForm17=1;
                else
                    IsForm17=0;

            if(cboBillAgainst.value=="2")
            {
                    
                strparam  = fnconcat("SaleorderDetailID" , OleDbTypeBigInt  ,DDL_PartNumberID.value,1);
                strparam += fnconcat("Date" , OleDbTypeDBDate  ,txtDate.value,1);
                strparam += fnconcat("CurrentSaleID" , OleDbTypeBigInt  ,hidpb.value,1);
                strparam += fnconcat("Form17" , OleDbTypeBigInt  ,IsForm17,0);
                if (ChkIsVat.checked==true || chkisGST.checked==true)
                    strparam += "^" + "1" + "^" + "0";
                    else
                    strparam += "^" + "0" + "^" + cboTax.value;
                fnCallWS("ProformaInvoiceService",strparam,"GetSoData","AgainSodirectresult")
            }
            else if(cboBillAgainst.value=="3")
            {
                strparam  = fnconcat("DCSaleDetailID" , OleDbTypeBigInt  ,DDL_PartNumberID.value,1);
                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                strparam += fnconcat("CurrentSaleID" , OleDbTypeBigInt  ,hidpb.value,1);
                strparam += fnconcat("Form17" , OleDbTypeBigInt  ,IsForm17,0);
                if (ChkIsVat.checked==true || chkisGST.checked==true)
                    strparam += "^" + "1" + "^" + "0";
                    else
                    strparam += "^" + "0" + "^" + cboTax.value;
                fnCallWS("ProformaInvoiceService",strparam,"GetDCSalData","AgainDCdirectresult")                    
            }
            else if(cboBillAgainst.value="4")
            {
            
            }
           
        }
    }

    if(selIndex==3)
    {
        //if(trimAll(hidcustomerid.value)=="")
        if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="")
        {  
            alert("Select Customer");
            return false;
        }
        if(trimAll(txtPartnumberid.value)=="")
        {  
            alert("Enter Part Number");
            return false;
        }
        else
        {
            
            fnElements();
            // -- New Part Number Related Ctrl -- //   
                var isvat = 1;    
                if (ChkIsVat.checked==false && chkisGST.checked==false)    
                isvat = 0; 
                        
                var Itemcode = new Array();
                var strtxt=txtPartnumber.value;
                Itemcode = strtxt.split(",");
                if (Itemcode.length > 1) {
                    txtPartnumber.value = Itemcode[0];
                    txt_ItemId.value = Itemcode[2];
                    var IsForm17;
                    if (chkForm17.checked == true)
                        IsForm17 = 1;
                    else
                        IsForm17 = 0;
                    if (Itemcode[2] == txtPartnumberid.value) {
                        var strParam = "";
                        strParam = "'" + Itemcode[0] + "'," + hidcustomerid.value + ",'" + txtDate.value + "'," + isvat + "," + cboTax.value + "," + IsForm17
                        fnCallWSParam("ProformaInvoiceService", strParam, "GetItemDetData", "directresult")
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
                // -- New Part Number Related Ctrl -- //    
           }
    } 
    
    if(selIndex==4)
    {
        if (cboBillAgainst.value =="2" || cboBillAgainst.value =="3")
        {   
        if(trimAll(DDL_NOID.value)=="")
            strerrmsg +=("No \n");
        if (strerrmsg != "")
        {
            alert("Enter Valid Data for: \n" + strerrmsg)
            return false; 
        }
        }
        if (cboBillAgainst.value == "1" || cboBillAgainst.value == "6") {
            fnElements();

            var isvat = 1;
            if (ChkIsVat.checked == false && chkisGST.checked == false)
                isvat = 0;

            var Itemcode = new Array();
            var strtxt = txtItem.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1) {
                txtItem.value = Itemcode[0];
                txtPartnumber.value = Itemcode[1];
                txtPartnumberid.value = Itemcode[2];
                txtItemId.value = txtPartnumberid.value;

                var IsForm17;
                if (chkForm17.checked == true)
                    IsForm17 = 1;
                else
                    IsForm17 = 0;
                //                if (Itemcode[2] == txtPartnumberid.value) 
                //                {
                var strParam = "";
                strParam = "'" + Itemcode[1] + "'," + hidcustomerid.value + ",'" + txtDate.value + "'," + isvat + "," + cboTax.value + "," + IsForm17
                fnCallWSParam("ProformaInvoiceService", strParam, "GetItemDetData", "directresult")
                //                }
                //                else 
                //                {
                //                    pnlPartNumber.style.display = "table-cell";
                //                    lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"

                //                    hidNewItemID.value = Itemcode[2];
                //                    hidNewPartNumber.value = Itemcode[3];
                //                    hidOLDItemID.value = txtPartnumberid.value;
                //                    hidOLDPartNumber.value = Itemcode[0];
                //                    if(hidStockFlag.value=="1")
                //                    {
                //                    btnCancel.style.display = "none";
                //                    btnOk.style.display = "none";
                //                    strParam = txtPartnumberid.value + ',' + Itemcode[2];
                //                    SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                //                    }
                //                }
            }
        }
        else {
            var Itemcode = new Array();
            var strtxt = txtItem.value;
            Itemcode = strtxt.split(",");
            if (Itemcode.length > 1) {
                txtItem.value = Itemcode[0];
                //            txtPartnumber.value = Itemcode[1];
                DDL_PartNumber.value = Itemcode[1];
                //            txtPartnumberid.value = txt_ItemId.value;
                DDL_PartNumberID.value = txt_ItemId.value;
                txtItemId.value = DDL_PartNumberID.value;
                txt_Item_DetailId_Id.value = DDL_PartNumberID.value;
                var strparam = ""
                var IsForm17;
                if (chkForm17.checked == true)
                    IsForm17 = 1;
                else
                    IsForm17 = 0;

                if (cboBillAgainst.value == "2") {

                    strparam = fnconcat("SaleorderDetailID", OleDbTypeBigInt, DDL_PartNumberID.value, 1);
                    strparam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
                    strparam += fnconcat("CurrentSaleID", OleDbTypeBigInt, hidpb.value, 1);
                    strparam += fnconcat("Form17", OleDbTypeBigInt, IsForm17, 0);
                    if (ChkIsVat.checked == true || chkisGST.checked == true)
                        strparam += "^" + "1" + "^" + "0";
                    else
                        strparam += "^" + "0" + "^" + cboTax.value;
                    fnCallWS("ProformaInvoiceService", strparam, "GetSoData", "AgainSodirectresult")
                }

                else if (cboBillAgainst.value == "3") {
                    strparam = fnconcat("DCSaleDetailID", OleDbTypeBigInt, DDL_PartNumberID.value, 1);
                    strparam += fnconcat("BranchID", OleDbTypeInteger, "BID", 1);
                    strparam += fnconcat("CurrentSaleID", OleDbTypeBigInt, hidpb.value, 1);
                    strparam += fnconcat("Form17", OleDbTypeBigInt, IsForm17, 0);
                    if (ChkIsVat.checked == true || chkisGST.checked == true)
                        strparam += "^" + "1" + "^" + "0";
                    else
                        strparam += "^" + "0" + "^" + cboTax.value;
                    fnCallWS("ProformaInvoiceService", strparam, "GetDCSalData", "AgainDCdirectresult")
                }
                else if (cboBillAgainst.value = "4") {

                }

            }
        }

    }
    
    
    //Nathan
//            var cboBillAgainst2=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
//            if(cboBillAgainst2.value != 1)  
//            postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
}

//        function AgainSodirectresult()
//        {
//            txt_Item_DetailId_Id.value=""
//        }


function AgainSodelresult(result)
        {
       
        fnGetGridElements();
        fnElements();
         var res = result;
            var det = res.split("^");
            
            if (det.length !=0)
            {
            txtDeliveryAddress.value=det[0];
            if(det[1] == "" || det[1] == "0")
            {
            ExecutiveSearchID.value="";
            ExeMobileID.value="";
            }
            else
            {
            ExecutiveSearchID.value=det[1];
            fnExecutiveselected();
            }
            ExecutiveSearch.value=det[2];
            }
            if(ExecutiveSearchID.value=="" || ExecutiveSearchID.value=="0")
            btnSalesNew.value="New";
            else
            btnSalesNew.value="View";
        }
        
function directresult(result)
{      
               
    fnGetGridElements();
    var txt_Taxid = document.getElementById(Gridctrlstr+"txt_Taxid");
    var txt_UOMScale= document.getElementById(Gridctrlstr+"txt_UOMScale");
    var rateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride");    
    var res = result;
    var det = res.split("^");
    
    if (det.length !=0)
    {
        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txt_SaleRate);
        fnTruncateDecimal(txt_IDisPer);
        fnTruncateDecimal(txt_CDisPer);
        fnTruncateDecimal(txt_FixedRate);
        fnTruncateDecimal(txtQty);
        fnTruncateDecimal(txt_AmountVat);
        
        if(rateover.value=="0")
        {       
//                    txtRate.disabled=true;
//                    txt_SaleRate.disabled=true;
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_FixedRate.disabled=true;
            txt_FixedRate.className="txtbox_bold";
//                    txtRate.className="txtbox_bold";
//                    txt_SaleRate.className="txtbox_bold";
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        } 
        else
        {       
//                    txtRate.disabled=false;
            //Ideatec 29-Jul-2008 Nathan
            //txt_SaleRate.disabled=false;
            //Ideatec 29-Jul-2008 Nathan
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_FixedRate.disabled=false; 
            txt_FixedRate.className="txtbox";
//                    txtRate.className="txtbox";
//                    txt_SaleRate.className="txtbox";
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";   
        }
        txtRate.value = det[0];
        txt_SaleRate.value = det[1];
        txt_IDisPer.value = det[2];
        txt_CDisPer.value = det[3];
        txt_FixedRate.value = det[4];
        txtItemId.value = det[5];
        txtuom.value = det[6];
        txtuomid.value = det[7];
        txt_UOMScale.value = det[8];
        txtQty.value = det[9];
        txtAmount.value = det[10];
        txtItem.value = det[11];
        txt_AmountVat.value = det[12];
        txt_Taxid.value = det[13];
        txt_RT.value =det[14];
        taxpercent.value=det[12];
        txt_Service.value = det[15];
        DDL_NO.value="0";
        DDL_NOID.value="0";
        DDL_PartNumber.value="0";
        DDL_PartNumberID.value="0";
        txt_Spec.value=det[16];

        if(det[14]=="1")
        {
            txt_FixedRate.className=CustomerRate;
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        }
        else if(det[14]=="2")
        {
            txt_FixedRate.className=ItemRate ;
            
            if (rateover.value=="1")
            {        
                txt_IDisPer.disabled=false;
                txt_CDisPer.disabled=false;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
            }
        }
        else if(det[14]=="3")
        {
            txt_FixedRate.className=WithOutItemRate;
            
            if (rateover.value=="1")
            {        
                txt_IDisPer.disabled=false;
                txt_CDisPer.disabled=false;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
            }
        }
        
        if (det[15] == "1")
        {
           txt_IDisPer.disabled=false;
           txt_CDisPer.disabled=false;
           //txtQty.value=1;
          // txtQty.disabled=true;
           txt_IDisPer.className="txtbox_bold";
           txt_CDisPer.className="txtbox_bold";
           if (txt_SaleRate.value >0)
           {
           txtAmount.value = parseFloat(custRound(txt_SaleRate.value,RatePrecision))  * parseFloat(txtQty.value);
           txtAmount.value=custRound((txtAmount.value),RatePrecision);
           }
           fnTruncateDecimal(txtAmount);
        }
        else
        {
           txt_IDisPer.disabled=false;
           txt_CDisPer.disabled=false;
           txtQty.disabled=false;
           txt_IDisPer.className="txtbox_bold";
           txt_CDisPer.className="txtbox_bold";
        }
        
        fnTruncateDecimal(txtAmount);
        fnTruncateDecimal(txtRate);
        fnTruncateDecimal(txt_SaleRate);
        fnTruncateDecimal(txt_IDisPer);
        fnTruncateDecimal(txt_CDisPer);
        fnTruncateDecimal(txt_FixedRate);
        fnTruncateDecimal(txtQty);
        fnTruncateDecimal(txt_AmountVat)
        fnreplacezero(txtAmount);
        fnreplacezero(txtRate);
        fnreplacezero(txt_SaleRate);
        fnreplacezero(txt_IDisPer);
        fnreplacezero(txt_CDisPer);
        fnreplacezero(txt_FixedRate);
        fnreplacezero(txtQty);   
        fnreplacezero(txt_AmountVat)
    }
}

function validatepartnumber()
{
    fnElements();
    fnGetGridElements();        
    var strerrmsg = "";
    
    if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
    {
        strerrmsg+="Customer\n";       
    }
    
    var isvat = 1                               
    if (ChkIsVat.checked==false && chkisGST.checked==false)    
    {
        isvat = 0
        if(trimAll(cboTax.value)=="-1")
            strerrmsg+="Tax\n";
    }
    
    if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
        if(fnCompareDt(txtDate.value,hid_Date.value)==1)
            strerrmsg+="Proforma Invoice Date should be Less than or Equal to Current Date\n";
            
    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        return false;
    }
    else
    {       
        return true;
    }
}

function fncolorgrid()
{


    gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
    
    if (gv_ID!= null)
    {
        for(i=0;i<gv_ID.rows.length;i++)
        {            
            if (gv_ID.rows[i].cells[23].innerText == "1")
                gv_ID.rows[i].cells[11].className = CustomerRate;

            if (gv_ID.rows[i].cells[23].innerText == "2")
                gv_ID.rows[i].cells[11].className = ItemRate;

            if (gv_ID.rows[i].cells[23].innerText == "3")
                gv_ID.rows[i].cells[11].className = WithOutItemRate;

            if (gv_ID.rows[i].cells[23].innerText == "4")
                gv_ID.rows[i].cells[11].className = ChangedRate;
        }
        
        fnGetGridElements();
        if(txt_RT.value=="1")
        {
            txt_FixedRate.className=CustomerRate ;
            txt_IDisPer.disabled=true;
            txt_CDisPer.disabled=true;
            txt_IDisPer.className="txtbox_bold";
            txt_CDisPer.className="txtbox_bold";
        }
        else if(txt_RT.value=="0" || txt_RT.value=="2" )
        {
            txt_FixedRate.className=ItemRate ;
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";
        }
        else if(txt_RT.value=="4")
        {
            txt_FixedRate.className=ChangedRate ;
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";
        }
        else if(txt_RT.value=="3")
        {
            txt_FixedRate.className=WithOutItemRate ;
            txt_IDisPer.disabled=false;
            txt_CDisPer.disabled=false;
            txt_IDisPer.className="txtbox";
            txt_CDisPer.className="txtbox";
        }
    }
    fnreplacezero(txt_IDisPer);
    fnreplacezero(txt_CDisPer);
}

function fnFormatGrid()
{
    var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
    var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormat");
    var hidGridFormatLabour=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatLabour");
    var hidGridFormatOC=document.getElementById(masterctrl + "_" + contentholder + "_" + "hidGridFormatOC");
    
    if(trimAll(hid_GridFormat.value)!="")
    {
        var strData =hid_GridFormat.value; 
        fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
    }
    
    if(trimAll(hidGridFormatLabour.value)!="")
    {
        var strData =hidGridFormatLabour.value; 
        fnFormatIdeaGrid(pageCtrlStrLabour+"GV_IdeaGrid",strData,2);
    }
    
    if(trimAll(hidGridFormatOC.value)!="")
    {
        var strData =hidGridFormatOC.value; 
        fnFormatIdeaGrid(pageCtrlStroc+"GV_IdeaGrid",strData,2);
    }
    
    fnaggrid();
    assigndate();
    fncolorgrid();
    //fn_SetCtrlColors()
    fnSetServiceTaxPercent()
    fndisplaytaxsum();        
    var hidActiveCtrlColorReQ =document.getElementById(pageCtrlBaseStr +"FocusColoring1_hid_ActiveCtrlColorReQ");
    if(hidActiveCtrlColorReQ.value=="1")
        fn_SetCtrlColors();
        
        fnload(1);
}
      
function fnSetServiceTaxPercent()
{
    var  lblservice = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_FOURTHLEVEL_SECONDLEVEL_GV_IdeaGrid_ctl01_ctl03")
    var lblservicepercent = document.getElementById("IdeatecTransaction_ContentPlaceHolder1_hidservicetaxpercent")
    
    if (lblservice!=null && lblservicepercent!=null)
        lblservice.innerText =  "Service Tax @ " + lblservicepercent.value + "%"
}

function fndisplaytaxsum()
{
    var gvtax=document.getElementById(pageCtrlBaseStr+"gvtax")
    
    if(gvtax!=null)
    {
        document.getElementById(pageCtrlBaseStr+"pnltaxsum").style.display="table-cell"
    } 
    else
    {
        document.getElementById(pageCtrlBaseStr+"pnltaxsum").style.display="none"
    }
}
      
function validateSoNo()
{
    fnElements();
    fnGetGridElements();        
    var strerrmsg = "";
    var CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    
    if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
    {
        strerrmsg+="Customer\n";       
    }
    var isvat = 1                               
    if (ChkIsVat.checked==false && chkisGST.checked==false)    
    {
        isvat = 0
        if(trimAll(cboTax.value)=="-1")
        strerrmsg+="Tax\n";
    }
    
    if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
        if(fnCompareDt(txtDate.value,hid_Date.value)==1)
        strerrmsg+="Proforma Invoice Date should be Less than or Equal to Current Date\n";
    
    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
        {
            document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch").focus();
        }
        return false;
    }
    else
    {       
        txt_Param = document.getElementById(Gridctrlstr+"DDL_NO_webfnparam")
        txt_Param.value=",'" + CustomerID.value + "','" + hidpb.value + "','" + cboBillAgainst.value + "','" + txtDate.value + "'";
        return true;
    }
}
    
function validatePNo(SelIndex)
{
   fnElements();
    fnGetGridElements();        
    var strerrmsg = "";
    var DDLNOID=document.getElementById(Gridctrlstr+"DDL_NO_id");
    
    if (cboBillAgainst.value=="2" || cboBillAgainst.value=="3")
    {
    if(document.getElementById(Gridctrlstr+"DDL_NO_id").value == "")
    {
        strerrmsg+="No \n";
    }
    }
    var isvat = 1                               
    if (ChkIsVat.checked==false && chkisGST.checked==false)    
    {
        isvat = 0
        if(trimAll(cboTax.value)=="-1")
            strerrmsg+="Tax\n";
    }
    
    if(trimAll(hid_Date.value)!="" && trimAll(txtDate.value)!="" ) 
        if(fnCompareDt(txtDate.value,hid_Date.value)==1)
            strerrmsg+="Proforma Invoice Date should be Less than or Equal to Current Date\n";
    
    if (strerrmsg != "")
    {
        alert("Enter following details\n" + strerrmsg);
        return false;
////        if(document.getElementById(Gridctrlstr+"DDL_NO_id").value == "")
////        {
////            document.getElementById(Gridctrlstr+"DDL_NO_id").focus();
////        }
////        return false;
    }
    else
    {
    if (SelIndex==1)
    {       
        txt_Param = document.getElementById(Gridctrlstr+"DDL_PartNumber_webfnparam")
        txt_Param.value=",'" + DDL_NOID.value + "','" + hidpb.value + "','" + cboBillAgainst.value + "'";
        return true;
    }
    if (SelIndex==2)
    {       
        txt_Param = document.getElementById(Gridctrlstr+"txt_Item_webfnparam")
        txt_Param.value=",'" + DDL_NOID.value + "','" + hidpb.value + "','" + cboBillAgainst.value + "'";
        return true;
    }
    }
}

function clearboxes(flag)
{
    
    fnGetGridElements();
    var txt_Taxid = document.getElementById(Gridctrlstr+"txt_Taxid");
    var txt_UOMScale= document.getElementById(Gridctrlstr+"txt_UOMScale");
    var cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");

    if(flag==1)
    {
        DDL_PartNumber.value=""
        DDL_PartNumberID.value=""
    }
    if(flag==1 || flag==2)
    {
        txtItem.value=""
        txtItemId.value=""
        txtRate.value=""
        txtQty.value=""
        txtuom.value=""
        txtuomid.value=""
        txtAmount.value=""
        txt_IDisPer.value=""
        txt_SaleRate.value=""
        txt_CDisPer.value=""
        taxpercent.value=""
        txt_FixedRate.value=""
        txt_AmountVat.value=""
        txt_RT.value=""
        txt_Spec.value=""
    }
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
    var isvat = 1;    
    if (ChkIsVat.checked==false && chkisGST.checked==false)    
    isvat = 0; 
    
    var IsForm17;
    if(chkForm17.checked==true)
    IsForm17=1;
    else
    IsForm17=0;
                
    if (flagIndex == 0)
    {
        strParam = "'" + hidOLDPartNumber.value + "'," + hidcustomerid.value + ",'" + txtDate.value + "'," + isvat + "," + cboTax.value + "," + IsForm17
        fnCallWSParam("ProformaInvoiceService", strParam, "GetItemDetData", "directresult")
    }
    else if (flagIndex == 1)
     {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
        //        strParam = "'" + hidNewPartNumber.value + "'," + hidcustomerid.value + ",'" + txtDate.value + "'," + isvat + "," + cboTax.value + "," + IsForm17 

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
        fnSelectItem(3);
    }
}






