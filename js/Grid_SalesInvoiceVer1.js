var masterctrl="IdeatecTransaction";
var contentholder="ContentPlaceHolder1";
var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
var ctrlBasestr=masterctrl +"_" + contentholder+"_";
var ctrlSecondstr=masterctrl +"_" + contentholder+"_" +"THIRDLEVEL" +"_" ;
var Gridctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
 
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
  var txt_UOMScale;
  
  var txt_SerialNoType;
  var txt_SerialNoName;
  var hid_RowStatus;
  
   // -- New Part Number Related Ctrl -- //        
    var pnlPartNumber;
    var lblItems;
    var isvat;
    var IsForm17;
    var lblItemStock;
    var hidNewItemID;
    var hidNewPartNumber;
    var hidOLDItemID;
    var hidOLDPartNumber;
    var hidStockFlag;
    var btnOk;
    var btnCancel;
    // -- New Part Number Related Ctrl -- //    
    
    
    var txt_Item;
    var txt_ItemID;
    
    var txt_Service;
     var btn_Packing;
     
       var txt_HSN;
  var txt_CommodityID_id;
     
   var strerrmsg1="";
   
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
                hid_RowStatus.value="0";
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
//                txtItem.value = det[7];
                txt_FixedRate.value =custRound(det[8],RatePrecision);
                txtItemId.value = det[9];
                
                txt_Item.value=det[7];
                txt_ItemID.value=det[9];
                
                
                txtuom.value = det[10];
                txtuomid.value = det[11];
                txtQty.value =custRound(det[12],det[14]);
                txtAmount.value =custRound(det[13],RatePrecision);
                txt_UOMScale.value = det[14];
                
                txt_SerialNoType.value = det[15];
                txt_SerialNoName.value=det[16];
                txt_Service.value=det[17];
                txt_Description.value=det[18];
                DDL_PartNumber.value=det[19];
                DDL_PartNumberID.value=det[9];
                
                txt_CommodityID_id.value = det[20];
                txt_HSN.value = det[21];
                txt_HSN_id.value = det[20];
                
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
                
                  if(det[17] == 1)
                {
                 //txt_IDisPer.disabled=true;
//                 txt_CDisPer.disabled=true;
                // txtQty.disabled=true;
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
            ExecutiveSearchID.value="";
            else
            ExecutiveSearchID.value=det[1];
            ExecutiveSearch.value=det[2];
            }
            if(ExecutiveSearchID.value=="" || ExecutiveSearchID.value=="0")
            btnSalesNew.value="New";
            else
            btnSalesNew.value="View";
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
                hid_RowStatus.value="0";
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
//                txtItem.value = det[7];
                txt_FixedRate.value =custRound(det[8],RatePrecision);
                txtItemId.value = det[9];
                
                txt_Item.value=det[7];
                txt_ItemID.value=det[9];
                
                
                txtuom.value = det[10];
                txtuomid.value = det[11];
                txtQty.value =custRound(det[12],det[14]);
                txtAmount.value =custRound(det[13],RatePrecision);
                txt_UOMScale.value = det[14];
                txt_SerialNoType.value =det[15];
                txt_SerialNoName.value=det[16];
                txt_Service.value=det[17];
                txt_Description.value=det[18];
                
                DDL_PartNumber.value=det[19];
                //DDL_PartNumberID.value=det[9];
                txtPartnumber.value=det[19];
                
                txt_CommodityID_id.value = det[20];
                txt_HSN_id.value = det[20];

                txt_HSN.value = det[21];
                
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
                
                  if(det[17] == 1)
                {
                //txt_IDisPer.disabled=true;
//                txt_CDisPer.disabled=true;
                //txtQty.disabled=true;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
                }
                else
                {
                txt_IDisPer.disabled=false;
                txt_CDisPer.disabled=false;
                txtQty.disabled=false;
                txt_IDisPer.className="txtbox";
                txt_CDisPer.className="txtbox";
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
            fnElements();//session handling sabari-5-july-24;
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
            hidKrishitaxPercent=document.getElementById(pageCtrlBaseStr+"hidKrishitaxPercent");
            cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
            var IsVat;
            var IsForm17;
            
            if (chkisGST.checked==true)
                IsVat = 3;
            else if (ChkIsVat.checked==true)
                IsVat = 1;
            else 
                IsVat = 0;
                
            if(chkForm17.checked==true)
                IsForm17=1;
            else
                IsForm17=0;
            
            if(IsVat == 0 && cboTax.value == "-1" && chkisGST.checked==false)
            {
                alert("Select tax and try again");
                return false;                
            }
            
            if(hidcustomerid.value=="")
            {
                alert("Select Customer and try again");
                return false;                
            }
            
            if(cboStockPoint.value=="")
            {
                alert("Select StockPoint and try again");
            }
            
            switch(cboBillAgainst.value)
            {
                case "1":
                    window.open("../Search/InvoiceDirectItemSearchVer1.aspx?DtNm=SessSI&DetailFieldNm=InvDetailId&ModIndex=2&chkRQ=1&customerid=" + hidcustomerid.value + "&IsVat=" + IsVat + "&Date=" + txtDate.value + "&taxid=" + cboTax.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24;
                break;
                case "2":    
                    window.open("../Search/GN_SalesInvoiceSOSearchVer1.aspx?dtnm=SessSI&tgnm=sr_SalesInvoice_SO&dtfieldnm=Item_DetailId_id&pkfieldnm=IA09__SaleOrderDetailID&uomscale=IA12__Scale&IsVat=" + IsVat + "&Date='" + txtDate.value + "'&taxid=" + cboTax.value + "&customerid=" + hidcustomerid.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24;
                break;
                case "3":
                    window.open("../Search/SalesInvoiceDCSSearchVer1.aspx?dtnm=SessSI&tgnm=sr_SalesInvoice_DC&dtfieldnm=Item_DetailId_id&pkfieldnm=IA10__DCSaleDetailID&uomscale=IA13__Scale&IsVat=" + IsVat + "&Date='" + txtDate.value + "'&taxid=" + cboTax.value + "&customerid=" + hidcustomerid.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24;
                break;
                case "4":
                    window.open("../Search/GN_SalesInvoiceJobSearchVer1.aspx?dtnm=SessSI&tgnm=sr_SalesInvoice_JOB&dtfieldnm=ID&pkfieldnm=IA00__JobID&uomscale=IA06__Scale&IsVat=" + IsVat + "&Date='" + txtDate.value + "'&taxid=" + cboTax.value + "&servicetaxpercent=" + hidservicetaxpercent.value + "&servicetaxyesno=" + hidservicetaxyesno.value + "&customerid=" + hidcustomerid.value + "&customerTypeID=" + IsForm17 + "&swacchtaxpercent=" + hidswacchtaxpercent.value + "&krishtaxpercent=" + hidKrishitaxPercent.value + "&GUID=" + hidSessionId.value);//session handling sabari-5-july-24;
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
           
            fnGetGridElements();
            fnElements();
            cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
            cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
            txtReference=document.getElementById(pageCtrlBaseStr+"txtReference");                                              
            pLabour=document.getElementById(pageCtrlBaseStr+"pLabour");
            btnnewitem=document.getElementById(pageCtrlBaseStr+"btnnewitem"); 
            btnDcPurchase=document.getElementById(pageCtrlBaseStr+"btnDcPurchase");         
            btnnew=document.getElementById(pageCtrlBaseStr+"btnnew");
            pnlFOURTHLEVEL=document.getElementById(pageCtrlBaseStr+"pnlFOURTHLEVEL");
            pnlTHIRDLEVEL=document.getElementById(pageCtrlBaseStr+"pnlTHIRDLEVEL");
            
            invtypechange();
            fncolorgrid()
            
            if (cboBillAgainst.value=="1" || cboBillAgainst.value=="5")
            {
//                txtReference.disabled = true;                
                if(document.getElementById(masterctrl + "_" + contentholder  + "_" + "AMDVC_" +"ctrlmode").value=="1")
                {
                    document.getElementById(pageCtrlBaseStr+"btnnew").style.display = "none";     
                    document.getElementById(pageCtrlBaseStr+"btnSearch").style.display = "none";
                }
                else
                {
                    document.getElementById(pageCtrlBaseStr + "btnnew").style.display = "table-cell";
                    document.getElementById(pageCtrlBaseStr + "btnSearch").style.display = "table-cell";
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
            
            if (chk_Vat.checked == false && chkisGST.checked == false)
            {
                if (gv_ID1!= null)
                {
                    for(i=0;i<gv_ID1.rows.length;i++)
                    {
                        gv_ID1.rows[i].cells[gv_ID1.rows[i].cells.length-11].style.display="none";
                    }                      
                }
            }
            else
            {
                if (gv_ID1!= null)
                {
                    for(i=0;i<gv_ID1.rows.length;i++)
                    {
                        gv_ID1.rows[i].cells[gv_ID1.rows[i].cells.length - 11].style.display = "table-cell";
                    }                      
                }
            }
            
            if (cboBillAgainst.value=="4")
            {
                pLabour.style.display = "table-cell";
            }
            else
            {
                pLabour.style.display="none";
            }
            
            if (cboBillAgainst.value=="1" || cboBillAgainst.value=="5")
            {
                pnlFOURTHLEVEL.style.display = "table-cell";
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
                pnlTHIRDLEVEL.style.display = "table-cell";
            }
            if(trimAll(hidpb.value)=="" || trimAll(hidpb.value)=="0")
            {
            if (cboBillAgainst.value=="1" || cboBillAgainst.value=="2")
            {
                cboStockPoint.disabled=false;          
            }
            else
            {
                cboStockPoint.disabled=true;          
            }
            }
            
            if(cboBillAgainst.value=="1")
            {
                if(btn_Item!=null)
                    btn_Item.style.display = "table-cell"
                if(gv_ID!=null)
                {
                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows[i].cells[1].style.display="none";
                        gv_ID.rows[i].cells[3].style.display="none";
                        gv_ID.rows[i].cells[5].style.display = "table-cell";
                    }
                }
            }
            else
            {
                
                btn_InvNo=document.getElementById(Gridctrlstr+"btn_InvNo");
                if (cboBillAgainst.value != "4")
                    {
                     if(btn_InvNo!=null)
                        btn_InvNo.style.display="none";
                    }
                    else
                    {
                    if(btn_InvNo!=null)
                        btn_InvNo.style.display = "table-cell";
                    }
                    
                if(btn_Item!=null)
                btn_Item.style.display="none"
                    if(gv_ID!=null)
                    {
                        for(i=0;i<gv_ID.rows.length;i++)
                        {
                            gv_ID.rows[i].cells[1].style.display = "table-cell";
                            gv_ID.rows[i].cells[3].style.display = "table-cell";
                            gv_ID.rows[i].cells[5].style.display="none";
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
//            txtItem=document.getElementById(Gridctrlstr+"txt_Item");
//            txtItemId=document.getElementById(Gridctrlstr+"txt_ItemId");
            txtItemId = document.getElementById(Gridctrlstr + "txt_Itemid");
            txt_Item=document.getElementById(Gridctrlstr+"txt_Item_txtsearch");
            txt_ItemID=document.getElementById(Gridctrlstr+"txt_Item_id");
            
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

            taxpercent=document.getElementById(ctrlBasestr+"taxpercent")
            txt_FixedRate=document.getElementById(Gridctrlstr+"txt_FixedRate");
            txt_AmountVat=document.getElementById(Gridctrlstr+"txt_AmountVat");
            chk_Vat2= document.getElementById(ctrlBasestr+"chkIsVat");
            txt_RT=document.getElementById(Gridctrlstr+"txt_RT");
            txt_Item_DetailId_Id=document.getElementById(Gridctrlstr+"txt_Item_DetailId_Id");
            txt_UOMScale= document.getElementById(Gridctrlstr+"txt_UOMScale");
            
            txt_SerialNoType=document.getElementById(Gridctrlstr+"txt_SerialNoType");
            txt_Packing= document.getElementById(Gridctrlstr+"txt_PKG");
            HidSerialType=document.getElementById(ctrlBasestr+"HidSerialType");
            lblQtyErrMsg=document.getElementById(ctrlBasestr+"lblQtyErrMsg"); 
            HidSerialFlag=document.getElementById(ctrlBasestr+"HidSerialFlag");
            chkShowAllBatch=document.getElementById(ctrlBasestr+"chkShowAllBatch");
            hid_RowEdit=document.getElementById(ctrlBasestr+"hid_RowEdit");
            hid_RowStatus=document.getElementById(ctrlBasestr+"hid_RowStatus");
            txt_SerialNoName=document.getElementById(Gridctrlstr+"txt_SerialNoName");
            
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
            
            txt_Service = document.getElementById(Gridctrlstr + "txt_Service");   
            txt_Description = document.getElementById(Gridctrlstr + "txt_Description"); 
            btn_Packing=document.getElementById(Gridctrlstr+"btn_SerialNo");
             
            txt_HSN = document.getElementById(Gridctrlstr + "DDL_HSN_txtsearch");
            txt_HSN_id = document.getElementById(Gridctrlstr + "DDL_HSN_id");

            txt_CommodityID_id=document.getElementById(Gridctrlstr+"txt_CommodityID");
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
                
                if(txt_ItemID.value=="")
                    strerrmsg+="Item\n";
            } 
            else
            {  
                //Nathan  7-10-2008
                //txtNO.value= 0;   
                if(trimAll(txtPartnumberid.value)=="") 
                    strerrmsg+="Part Number\n";
            }
            
            if (cboBillAgainst2.value != "1")
            {
                if (trimAll(DDL_NOID.value)!="")
                if(trimAll(DDL_PartNumberID.value)=="")
                    strerrmsg+="Part Number \n";
            }

            if (trimAll(txt_HSN.value) == "")
                strerrmsg += "HSN/SAC\n";

            if (trimAll(txt_HSN.value) != "")
                if (trimAll(txt_HSN_id.value) == "")
                    strerrmsg += "HSN/SAC\n";
            
             var tc=txt_Description.value.length;
                        if(tc>1000)
                       strerrmsg+="Item Describtion length with in 1000 Characters\n"; 
             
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
            if (strerrmsg=="")
            {    
            if(fnSerialnoValidate()==false)
            {
               //strerrmsg +=strerrmsg1 
                fnGridBtnCtrl(true, ctrlstr);
                return false;
             }
             }
            if(trimAll(txt_Packing.value)=="")
                txt_Packing.value=0;
                
//            if((txt_Packing.value=="") && (txt_SerialNoType.value!="0"))
//                strerrmsg+="pkg\n";
            
            if(strerrmsg!="")
            {
                alert("Enter Valid Data for.\n" +strerrmsg);
                fnGridBtnCtrl(true, ctrlstr);
                return false;
            }
            else
            {
                HidSerialFlag.value="";
                fnTruncateDecimal(txtAmount);
                fnTruncateDecimal(txtRate);
                fnTruncateDecimal(txt_SaleRate);
                fnTruncateDecimal(txt_IDisPer);
                fnTruncateDecimal(txt_CDisPer);
                fnTruncateDecimal(txt_FixedRate);
                fnTruncateDecimal(txtQty);
                fnTruncateDecimal(txt_AmountVat);
                HidAllowedSoQty.value="";                
                return true;
            }
        }

        function fnChange()
        {
         
            var strerrmsg="";
             var isservice=0;
            fnGetGridElements();
            isservice = parseInt(txt_Service.value)           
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
                if (isservice == 1)
                {
                 txt_Packing.value=txtQty.value
                 txtAmount.value = salerate  * parseFloat(txtQty.value)
                }
                else
                {
                txtAmount.value = salerate  * parseFloat(txtQty.value)
                }
                ///txtAmount.value = salerate  * parseFloat(txtQty.value)
                //    txtAmount.value=custRound(txtAmount.value,2);         
                txt_SaleRate.value = salerate;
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
            
             if(chkisGST.checked==true)
               {
                txtRate.value= parseFloat(txt_FixedRate.value)
                fnTruncateDecimal(txtRate);
                }
                else
                {
                txtRate.value= parseFloat(txt_FixedRate.value) / (1 + (parseFloat(txt_AmountVat.value)/100))
                fnTruncateDecimal(txtRate);
                }
            
//            if(chk_Vat2.checked==true)
//            {
//                txtRate.value= parseFloat(txt_FixedRate.value) / (1 + (parseFloat(txt_AmountVat.value)/100))
//                fnTruncateDecimal(txtRate);
//            }
//            else
//            {
//                if (parseFloat(taxpercent.value)==0 || taxpercent.value =="")
//                {
//                    alert("Select tax first and try again");
//                    txt_FixedRate.value="0.00";
//                    return false;
//                }
//                strparam = cboTax.value + "#" + txt_FixedRate.value
//                fnCallWS("InvoiceServiceVer1",strparam,"sb_FixedrateTax","FixedrateTax")
//                
//                //txtRate.value= parseFloat(txt_FixedRate.value) / (1 + (parseFloat(cboTax.value)/100))
//                fnTruncateDecimal(txtRate);
//            }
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
            txtAmount.value = salerate  * parseFloat(txtQty.value)
            //    txtAmount.value=custRound(txtAmount.value,2);         
            txt_SaleRate.value = salerate;
            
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
            cboStockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
            txt_ChangeIndex.value=selIndex;
            var strerrmsg=""
            if(selIndex==1)
            {
                if(trimAll(DDL_NO.value)=="")
                    strerrmsg +=("No \n");
                    //umai 20-Dec-2014
                if (cboBillAgainst.value !=3 && cboBillAgainst.value!=4)
                if(cboStockPoint.value=="-1")
                {
                    alert("Select StockPoint");
                    return false;
                }                    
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
                       
                        fnCallWS("InvoiceServiceVer1",strparam,"GetSoDelData","AgainSodelresult")
                    }
//Nathan
//                    return true;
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
                       if(chkisGST.checked == true)
                             strparam += "^" + "2" + "^" + "0";
                        else if (ChkIsVat.checked==true)
                            strparam += "^" + "1" + "^" + "0";
                        else
                            strparam += "^" + "0" + "^" + cboTax.value;
                        fnCallWS("InvoiceServiceVer1",strparam,"GetSoData","AgainSodirectresult")
                    }
                    else if(cboBillAgainst.value=="3")
                    {
                        strparam  = fnconcat("DCSaleDetailID" , OleDbTypeBigInt  ,DDL_PartNumberID.value,1);
                        strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                        strparam += fnconcat("CurrentSaleID" , OleDbTypeBigInt  ,hidpb.value,1);
                        strparam += fnconcat("Form17" , OleDbTypeBigInt  ,IsForm17,0);
                        if(chkisGST.checked == true)
                            strparam += "^" + "2" + "^" + "0";
                        else if(ChkIsVat.checked==true)
                            strparam += "^" + "1" + "^" + "0";
                            else
                            strparam += "^" + "0" + "^" + cboTax.value;
                        fnCallWS("InvoiceServiceVer1",strparam,"GetDCSalData","AgainDCdirectresult")                    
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
                //umai 20-Dec-2014
                if (cboBillAgainst.value !=3 && cboBillAgainst.value!=4)
                if(cboStockPoint.value=="-1")
                {
                    alert("Select StockPoint");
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
                      isvat = 1;    
                                               
                      if (chkisGST.checked==true)
                        isvat=2                       
                    else if (ChkIsVat.checked==false)    
                        isvat = 0;
                    
                // -- New Part Number Related Ctrl -- //            
                    var Itemcode = new Array();
                    var strtxt=txtPartnumber.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        txtPartnumber.value = Itemcode[0];

                        if (chkForm17.checked == true)
                            IsForm17 = 1;
                        else
                            IsForm17 = 0;

                        if (Itemcode[2] == txtPartnumberid.value) {

                            var strParam = "";
                            var strParam = "'" + Itemcode[0] + "'," + hidcustomerid.value + ",'" + txtDate.value + "'," + isvat + "," + cboTax.value + "," + IsForm17
                            //InvoiceService.GetItemDetData(detpn[0],hidcustomerid.value,txtDate.value,isvat,cboTax.value,directresult)
                            fnCallWSParam("InvoiceServiceVer1", strParam, "GetItemDetData", "directresult")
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
                                var strParam = "";
                                strParam = txtPartnumberid.value + ',' + Itemcode[2];
                                SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                            }
                        }
                    }
               // -- New Part Number Related Ctrl -- //  
                    
                    
                }
            } 
            if (selIndex==4)
            {
            if(trimAll(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value)=="")
                {  
                    alert("Select Customer");
                    return false;
                }
                //umai 20-Dec-2014
                if (cboBillAgainst.value !=3 && cboBillAgainst.value!=4)
                if(cboStockPoint.value=="-1")
                {
                    alert("Select StockPoint");
                    return false;
                }
                if(trimAll(txt_ItemID.value)=="")
                {  
                    alert("Enter Item");
                    return false;
                }
                else
                {
                    fnElements();
                      isvat = 1;    
                                               
                      if (chkisGST.checked==true)
                        isvat=2                       
                    else if (ChkIsVat.checked==false)    
                        isvat = 0;
                    
                // -- New Part Number Related Ctrl -- // 
                
               if (cboBillAgainst.value=="1")
                           {
                    var Itemcode = new Array();
                    var strtxt=txt_Item.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        txt_Item.value = Itemcode[0];

                        if (chkForm17.checked == true)
                            IsForm17 = 1;
                        else
                            IsForm17 = 0;
                        var strParam = "";
                        var strParam = "'" + Itemcode[1] + "'," + hidcustomerid.value + ",'" + txtDate.value + "'," + isvat + "," + cboTax.value + "," + IsForm17
                        fnCallWSParam("InvoiceServiceVer1", strParam, "GetItemDetData", "directresult")
                    }
                   }
                      

               else if(cboBillAgainst.value=="2")
                    {
                            var Itemcode = new Array();
                    var strtxt=txt_Item.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        //                    DDL_NO.value = Itemcode[0];  
                        DDL_PartNumber.value = Itemcode[1];
                        DDL_PartNumberID.value = txt_ItemID.value;
                        txt_Item_DetailId_Id.value = txt_ItemID.value;
                        var strparam = ""
                        var IsForm17;
                        if (chkForm17.checked == true)
                            IsForm17 = 1;
                        else
                            IsForm17 = 0;
                        strparam = fnconcat("SaleorderDetailID", OleDbTypeBigInt, DDL_PartNumberID.value, 1);
                        strparam += fnconcat("Date", OleDbTypeDBDate, txtDate.value, 1);
                        strparam += fnconcat("CurrentSaleID", OleDbTypeBigInt, hidpb.value, 1);
                        strparam += fnconcat("Form17", OleDbTypeBigInt, IsForm17, 0);
                        if (chkisGST.checked == true)
                            strparam += "^" + "2" + "^" + "0";
                        else if (ChkIsVat.checked == true)
                            strparam += "^" + "1" + "^" + "0";
                        else
                            strparam += "^" + "0" + "^" + cboTax.value;
                        fnCallWS("InvoiceServiceVer1", strparam, "GetSoData", "AgainSodirectresult")
                    }
                    }
               else if(cboBillAgainst.value=="3")
                    {
                     var Itemcode = new Array();
                    var strtxt=txt_Item.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        //                    DDL_NO.value = Itemcode[0];  
                        DDL_PartNumber.value = Itemcode[1];
                        DDL_PartNumberID.value = txt_ItemID.value;
                        txt_Item_DetailId_Id.value = txt_ItemID.value;
                        var strparam = ""
                        var IsForm17;
                        if (chkForm17.checked == true)
                            IsForm17 = 1;
                        else
                            IsForm17 = 0;
                        strparam = fnconcat("DCSaleDetailID", OleDbTypeBigInt, DDL_PartNumberID.value, 1);
                        strparam += fnconcat("BranchID", OleDbTypeInteger, "BID", 1);
                        strparam += fnconcat("CurrentSaleID", OleDbTypeBigInt, hidpb.value, 1);
                        strparam += fnconcat("Form17", OleDbTypeBigInt, IsForm17, 0);
                        if (chkisGST.checked == true)
                            strparam += "^" + "2" + "^" + "0";
                        else if (ChkIsVat.checked == true)
                            strparam += "^" + "1" + "^" + "0";
                        else
                            strparam += "^" + "0" + "^" + cboTax.value;
                        fnCallWS("InvoiceServiceVer1", strparam, "GetDCSalData", "AgainDCdirectresult")
                    }
                    }
                }
            }

            if (selIndex == 5) {
               
                if (trimAll(txt_HSN_id.value) == "") {
                    alert("Enter HSN/SAC");
                    return false;
                }
                else {
                 
                   
                    document.getElementById(Gridctrlstr + "DDL_HSN_txtsearch").value = txt_HSN.value;
                    document.getElementById(Gridctrlstr + "DDL_HSN_id").value = txt_HSN_id.value;
                    document.getElementById(Gridctrlstr + "txt_CommodityID").value = txt_HSN_id.value;
                }
            }
            
            
//             if(selIndex==5) 
//    {
//    if(trimAll(DDL_HSN_id.value)=="")
//    {  
//    alert("Enter HSN/SAC");
//    return false;
//    }
//    else
//    {
//    document.getElementById(Gridctrlstr+"DDL_HSN_txtsearch").value=DDL_HSN.value;
//    document.getElementById(Gridctrlstr+"DDL_HSN_id").value=DDL_HSN_id.value;
//    document.getElementById(Gridctrlstr+"txt_CommodityID").value=DDL_HSN_id.value;
//    }
//    }
            
            
            //Nathan
//            var cboBillAgainst2=document.getElementById(pageCtrlBaseStr+"cboBillAgainst");
//            if(cboBillAgainst2.value != 1)  
//            postBackHiddenField(ctrlSecondstr+'HiddenSecondLevel');
        }

//        function AgainSodirectresult()
//        {
//            txt_Item_DetailId_Id.value=""
//        }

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
                hid_RowStatus.value="0";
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
//                txtItem.value = det[11];
                
                txt_Item.value=det[11];
                txt_ItemID.value=det[5];
                
                txt_AmountVat.value = det[12];
                txt_Taxid.value = det[13];
                txt_RT.value =det[14];
                taxpercent.value=det[12];
                
                txt_SerialNoType.value=det[15];
                txt_SerialNoName.value=det[16];
                txt_Service.value = det[17];
                txt_Description.value = det[18];
                txtPartnumber.value=det[19];
                txtPartnumberid.value=det[5];
                
                txt_CommodityID_id.value = det[20];
                txt_HSN_id.value = det[20];

                txt_HSN.value = det[21];
                
                DDL_NO.value="0";
                DDL_NOID.value="0";
                DDL_PartNumber.value="";
                DDL_PartNumberID.value="0";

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
                
                if (det[17] == "1")
                {
                  //txt_IDisPer.disabled=true;
//                  txt_CDisPer.disabled=true;
                  ///txtQty.disabled=true;
                  ///txtQty.value =1;
                  txt_Packing.disabled=true;
                 /// txt_Packing.value=txtQty.value ;
                  if(txtRate.value > "0")
                  {
                  txtAmount.value=parseFloat(txtQty.value) * parseFloat(txtRate.value);
                  }
                }
                else
                {
                  txt_IDisPer.disabled=false;
                  txt_CDisPer.disabled=false;
                  txtQty.disabled=false;                  
                  txt_Packing.disabled=false;                  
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
        
        function validatepartnumber(SelIndex)
        {   
            fnElements();
            fnGetGridElements(); 
            var DDLNOID=document.getElementById(Gridctrlstr+"DDL_NO_id");       
            var strerrmsg = "";
            if (SelIndex==1)
            {
              if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
               {
                strerrmsg+="Customer\n";       
                }
            //umai 20-Dec-2014
              if (cboBillAgainst.value !=3 && cboBillAgainst.value!=4)
                  if (cboStockPoint.value=="-1")
                     {
                      strerrmsg+="StockPoint\n";       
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
                      strerrmsg+="Invoice Date should be Less than or Equal to Current Date\n";
                    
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
            if (SelIndex==2)
            {
               if(document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value == "")
               {
                strerrmsg+="Customer\n";       
               }
            //umai 20-Dec-2014
               if (cboBillAgainst.value !=3 && cboBillAgainst.value!=4)
               if (cboStockPoint.value=="-1")
               {
                 strerrmsg+="StockPoint\n";       
               }
               if ((cboBillAgainst.value ==3 || cboBillAgainst.value==2 || cboBillAgainst.value==4 ))
                  if(document.getElementById(Gridctrlstr+"DDL_NO_id").value == "")
                  {
                    strerrmsg+="No \n";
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
                 strerrmsg+="Invoice Date should be Less than or Equal to Current Date\n";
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
                txt_Param = document.getElementById(Gridctrlstr+"txt_Item_webfnparam")
                txt_Param.value=",'" + DDL_NOID.value + "','" + hidpb.value + "','" + cboBillAgainst.value + "'"; 
                return true;
               }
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
                        gv_ID.rows[i].cells[11].className=CustomerRate ;
                        
                    if (gv_ID.rows[i].cells[23].innerText == "2")
                        gv_ID.rows[i].cells[11].className=ItemRate;
                        
                    if (gv_ID.rows[i].cells[23].innerText == "3")
                        gv_ID.rows[i].cells[11].className=WithOutItemRate;
                    
                    if (gv_ID.rows[i].cells[23].innerText == "4")
                        gv_ID.rows[i].cells[11].className=ChangedRate ;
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
                    
                    if(txt_Service .value==1)
                    {
                    txt_IDisPer.disabled=false;
                    txt_CDisPer.disabled=false;
                    
                    }
                    else
                    {
                    txt_IDisPer.disabled=false;
                    txt_CDisPer.disabled=false;
                    }
                    txt_IDisPer.className="txtbox";
                    txt_CDisPer.className="txtbox";
                }
                else if(txt_RT.value=="4")
                {
                    txt_FixedRate.className=ChangedRate ;
                   if(txt_Service .value==1)
                    {
                    txt_IDisPer.disabled=false;
                    txt_CDisPer.disabled=false;
                    }
                    else
                    {
                    txt_IDisPer.disabled=false;
                    txt_CDisPer.disabled=false;
                    }
                    txt_IDisPer.className="txtbox";
                    txt_CDisPer.className="txtbox";
                }
                else if(txt_RT.value=="3")
                {
                    txt_FixedRate.className=WithOutItemRate ;
                 if(txt_Service .value==1)
                    {
                    txt_IDisPer.disabled=false;
                    txt_CDisPer.disabled=false;
                    }
                    else
                    {
                    txt_IDisPer.disabled=false;
                    txt_CDisPer.disabled=false;
                    }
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
            var pnltaxsum=document.getElementById(pageCtrlBaseStr+"pnltaxsum")

            if(pnltaxsum==null)
                return

            if(gvtax!=null)
            {
                pnltaxsum.style.display = "table-cell"
            }
            else
            {
                pnltaxsum.style.display="none"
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
            //20-dec-2014 umai
            if (cboBillAgainst.value !=3 && cboBillAgainst.value!=4)
            if (cboStockPoint.value=="-1")
            {
                strerrmsg+="StockPoint\n";       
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
                strerrmsg+="Invoice Date should be Less than or Equal to Current Date\n";
            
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
            
        function validatePNo()
        {
            fnElements();
            fnGetGridElements();        
            var strerrmsg = "";
            var DDLNOID=document.getElementById(Gridctrlstr+"DDL_NO_id");
            
            if(document.getElementById(Gridctrlstr+"DDL_NO_id").value == "")
            {
                strerrmsg+="No \n";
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
                    strerrmsg+="Invoice Date should be Less than or Equal to Current Date\n";
            
            if (strerrmsg != "")
            {
                alert("Enter following details\n" + strerrmsg);
                if(document.getElementById(Gridctrlstr+"DDL_NO_id").value == "")
                {
                    document.getElementById(Gridctrlstr+"DDL_NO_txtsearch").focus();
                }
                return false;
            }
            else
            {       
                txt_Param = document.getElementById(Gridctrlstr+"DDL_PartNumber_webfnparam")
                txt_Param.value=",'" + DDL_NOID.value + "','" + hidpb.value + "','" + cboBillAgainst.value + "'";
                return true;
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
            if(flag==1 || flag==2 || flag==3)
            {
//                txtItem.value=""
                txtItemId.value=""
                txt_Item.value=""
                txt_ItemID.value=""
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
                txt_Packing.value="";
                txt_SerialNoName.value="";
                txt_CommodityID_id.value="";
                txt_HSN.value = "";
                txt_HSN_id.value = "";
            }
        }



function fnSerialnoValidate()
{      fnGetGridElements();
   strerrmsg1 ="";
    var txtSerialNoQty="0.00";
    
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    
    //umai 20-Dec-2014
    var cboBillAgainst=document.getElementById(pageCtrlBaseStr+"cboBillAgainst"); 
     if(txt_ItemID.value!="")
     {              
    if ((cboBillAgainst.value != "3") && (cboBillAgainst.value != "4"))
    {
    if(txt_SerialNoType.value!="" && txt_SerialNoType.value!="0")
        if(trimAll(HidSerialFlag.value)!="1")
            strerrmsg1="Serial Number details\n";

    if ((grdSerialNo!= null) && (txt_SerialNoType.value!="0"))
    {
        if (parseFloat(txtQty.value) != parseFloat(HidAllowedSoQty.value))
        {
            strerrmsg1+="Qty must be match with SerialNo Qty\n";
        }
        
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
            txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
    
            if(trimAll(UsrCtrlSerialNoID.value)=="")
                    strerrmsg1+= "SerialNo should not be Empty \n";
                    
            if(trimAll(txt_SnoQty.value)=="")
                    strerrmsg1+= "Quantity should not be Empty \n";
                    
            if (strerrmsg1 != "")
            {
                alert("Enter Valid Data for \n"+ strerrmsg1);
                return false;
            }
        }
    }
    //Avoid package mismatching 28-nov-2014 Umai
            if(trimAll(txt_SerialNoType.value)!="0")
            {
             if(parseFloat(txtQty.value) != parseFloat(HidAllowedSoQty.value))
               strerrmsg1+="Qty must be match with SerialNo Qty\n";

//             if(trimAll(txt_SerialNoType.value)=="2")
//             { 
               if(parseFloat(trimAll(txt_Packing.value))!=parseFloat(trimAll(HidSoPack.value)))
                  strerrmsg1+="Pkg must be match with SerialNo Pkg\n"; 
//             }
            }    
    }
    }
    if(strerrmsg1!="")
    {
        alert("Enter Valid Data for.\n" +strerrmsg1);
        return false;
    }
    else
        return true;
}


function fnSerialnoPopup()
{
    fnGetGridElements();
    fnElements();
    var strerrmsg = "";
    
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";
        
    if(trimAll(txtQty.value)=="0")
        txtQty.value="";
        
    if(trimAll(txtQty.value)=="")
        strerrmsg+="Quantity \n";                   
        
    if(trimAll(txt_Packing.value)=="")
        strerrmsg+="Packing \n";                   

    if(trimAll(txt_SerialNoType.value)=="0" || trimAll(txt_SerialNoType.value)=="")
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
        HidPartNumber.value="";
        HidSODetailID.value="";
        
        HidSoQty.value=txtQty.value;
        HidSoPack.value=txt_Packing.value;
        HidSoScale.value=txt_UOMScale.value;
        HidItemID.value=txt_ItemID.value;
        if(cboBillAgainst.value=="1")
        {
         HidPartNumber.value=txtPartnumber.value;
        }
        else
        {
         HidPartNumber.value=DDL_PartNumber.value;
        }
        HidSODetailID.value=DDL_PartNumberID.value;
        HidSNoType.value=txt_SerialNoType.value;
        HidSerialType.value=txt_SerialNoType.value;
//        if(hid_RowStatus.value!="1")
//        {
//        window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=DT_SalesINVSerialNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + "help: No; resizable: Yes; status: No;");
//        }  
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
        return true;
    }
}

function fnPacking()
{
    fnGetGridElements(); 
    if(trimAll(txt_Packing.value)=="0")
        txt_Packing.value="";

    if(trimAll(txt_Packing.value)!="")
        txt_Packing.value=parseInt(txt_Packing.value);
}

function fnSeSNoItemValidation()
{

////    fnGetGridElements();
//            fnElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    var cboBillAgainst=document.getElementById(ctrlBasestr+"cboBillAgainst");
    cboStockPoint=document.getElementById(ctrlBasestr+"cboStockPoint");
    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
    {
        if((inti + 2) < 10)
            strPrefix = "grdSerialNo_ctl0";
        else
            strPrefix="grdSerialNo_ctl";
            
         UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
         txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
         if (UsrCtrlSerialNo.value == "")
         {
            UsrCtrlSerialNo.value = "";
            txtSerialNo.value = "";
         }
        
        txtParam=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_webfnparam");
        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cboStockPoint.value + "," + chkShowAllBatch.checked + "," + document.getElementById(Gridctrlstr+"DDL_NO_id").value;
//////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + cboStockPoint.value;        
////        txtParam.value =","+txtItemId.value + "," + txt_SerialNoType.value + "," + DDL_NOID.value + "," + cboBillAgainst.value;
    }
//            fnCallWSParam("SearchList",txtItemId.value,"GetSerialNoItemID","fnSerialNo")
}
function fnSerialNo()
{
}
function fnSerialNoselected()
{
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    var strerrmsg="";
    var txtSerialNo="";
    var HidSerialType = document.getElementById(ctrlBasestr+"HidSerialType");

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
        txtHidQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
        txtEHSerialID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtEHSerialID");
        var strQtySplit=UsrCtrlSerialNoID.value;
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
        
         if(parseInt(txtEHSerialID.value)>0)
        {
        //UsrCtrlSerialNo.style.background="white";
        UsrCtrlSerialNo.style.color = "black";
        }
        else
        {
        //UsrCtrlSerialNo.style.background="white";
        UsrCtrlSerialNo.style.color = "red";
        }
        
        txtSerialNo.value =UsrCtrlSerialNo.value;
    }
}
    
    
function fnSerialNochange()
{
//    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
//    var strerrmsg="";
//    var txtSerialNo="";

//    for(inti=0;inti<=grdSerialNo.rows.length;inti++)
//    {
//    if((inti + 1) < 10)
//    strPrefix = "grdSerialNo_ctl0";
//    else
//    strPrefix="grdSerialNo_ctl";
//    
//    txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo");
//    UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
//    UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");
//    txtQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
//    var strQtySplit=UsrCtrlSerialNoID.value;
//    var strQty=strQtySplit.split(":");
//    txtQty.value=strQty[1];
//    txtSerialNo.value =UsrCtrlSerialNo.value;
//    }
}

function fnBatch()
{
   
//////    fnGetGridElements();
//////    strerrmsg = ""
//////    if(trimAll(txt_SerialNoType.value)!="3")
//////        strerrmsg ="This Item is not a Batch Item";

//////    if (strerrmsg != "")
//////    {
//////        alert("Enter following details\n" + strerrmsg);
//////        return false;
//////    }
//////    else
//////    {
//////        return true;
//////    }
}

function fnSnoAddClear()
{
    lblQtyErrMsg=document.getElementById(ctrlBasestr+"lblQtyErrMsg");        
//    lblQtyErrMsg.innerText ="";
    lblQtyErrMsg.value ="";
    pnlSerialNo=document.getElementById(ctrlBasestr+"pnlSerialNo");
    pnlSerialNo.style.display="none";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionClear");
}


function fnSnoAdd()
{
    fnGetGridElements();
    var grdSerialNo=document.getElementById(ctrlBasestr+"grdSerialNo");
    var strerrmsg="";
    var txtSerialNoQty="0.00";
    for(inti=0;inti<=grdSerialNo.rows.length-2;inti++)
    {
        if((inti + 2) < 10)
        strPrefix = "grdSerialNo_ctl0";
        else
        strPrefix="grdSerialNo_ctl";

        txtSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtSerialNo"); 
        txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
        txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
        txt_SnoHidQuantity=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_HidQuantity");
        UsrCtrlSerialNo=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_txtsearch");
        UsrCtrlSerialNoID=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_UsrCtrlSerialNo_id");

        if((trimAll(UsrCtrlSerialNoID.value)=="") || (trimAll(UsrCtrlSerialNoID.value)=="0"))
        strerrmsg= strerrmsg + "Valid SerialNo (or) SerialNo should not be Empty \n";

        if(parseInt(UsrCtrlSerialNoID.value)>=1)
            if(trimAll(txt_SnoQty.value)=="")
                strerrmsg= strerrmsg + txtSerialNo.value + " - Quantity should not be Empty \n";

        if(parseInt(UsrCtrlSerialNoID.value)>=1)
            if(txt_SerialNoType.value=="3")
            {
                if(trimAll(txt_SnoHidQuantity.value)!="" && trimAll(txt_SnoQty.value)!="")
                {
                    if(parseFloat(txt_SnoQty.value)>parseFloat(txt_SnoHidQuantity.value))
                        strerrmsg= strerrmsg + txtSerialNo.value+ " - Quantity should be Less then Batch Quantity ("+txt_SnoHidQuantity.value+ ")\n";
                }
            }         

    }

    if (strerrmsg != "")
    {
        HidSerialFlag.value="";
        //umai 24-Dec-2014
        alert("Enter Valid Data for \n"+ strerrmsg);
        postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd");
        return false;
    }

    txtQty.value = txtSerialNoQty;
    txt_Packing.value = grdSerialNo.rows.length -1
    HidSoPack.value=grdSerialNo.rows.length -1; 
    fnChange();
    HidSerialFlag.value="1";
    postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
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
    if (flagIndex == 0) 
    {
     if(chkForm17.checked==true)
          IsForm17=1;
     else
          IsForm17=0;
      strParam = "'" + hidOLDPartNumber.value + "'," + hidcustomerid.value + ",'" + txtDate.value + "'," + isvat + "," + cboTax.value + "," + IsForm17

      fnCallWSParam("InvoiceServiceVer1", strParam, "GetItemDetData", "directresult")
    }
    else if (flagIndex == 1)
     {
        txtPartnumberid.value = hidNewItemID.value;
        txtPartnumber.value = hidNewPartNumber.value;
        fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//        if(chkForm17.checked==true)
//          IsForm17=1;
//        else
//          IsForm17=0;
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