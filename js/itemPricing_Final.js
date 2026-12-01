
// JScript File
  var strService="itempricingservice";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var pageGridStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";

 
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtRate;
  var txtDate;
  var txtNewRate;
  var txtcurrentDate;
  var txtSalesRate;
  var txtNewSalesRate;
  var txtSalesDate;
  var txtNewStockRate;
  var txtStockRate;
  var txtStockDate;
  var gv_ID;
  var ddp_Branch;
  var Hid_ChangeIndex;
  var hid_Date;
  var div_date;
  var hid_div;
  var btn_LoadList;
  var lblMsg;
  var hidDateOver;
  var strcheckdate="";
  var hid_GridDate;
  var strCheckDatefn="";
  
  
//Nathan -5-Aug-2008 
  
var txt_PartNumber;
var txt_PartNumberID;
var txt_ItemName;
var txt_ItemNameID;
var txt_Itemid;
var txt_ItemRateId;
var txt_PurRate;
var txt_PurDate;
var txt_NewPurRate;
var txt_NewPurRateflag;
var txt_SalesRate;
var txt_SalesDate;
var txt_NewSalesRate;
var txt_SalNewRateflag;
var txt_StockRate;
var txt_StockDate;
var txt_NewStockRate;
var txt_StockNewRateflag;
var txt_BranchID;
var hidPurRate;
var hidSaleRate;
var hidStockRate;
var hidPurRateval;
var hidSalRateval;
var hidStockRateval;
var btn_Item;
// Comman Branch Variable
var hidBranchCommon;
  
//Nathan -5-Aug-2008 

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


            function fnElements()
            {
                txtPartnumber=document.getElementById(ctrlstr+"txt_Partnumber");
                txtItem=document.getElementById(ctrlstr+"txt_ItemName");
                txtItemId=document.getElementById(ctrlstr+"txt_ItemID");
                txtRate=document.getElementById(ctrlstr+"txt_PurRate");
                txtDate=document.getElementById(ctrlstr+"txt_PurDate");
                txtNewRate=document.getElementById(ctrlstr+"txt_NewPurRate");
                txtSalesRate=document.getElementById(ctrlstr+"txt_SalesRate");
                txtSalesDate=document.getElementById(ctrlstr+"txt_SalesDate");
                txtNewSalesRate=document.getElementById(ctrlstr+"txt_NewSalesRate");
                txtStockRate=document.getElementById(ctrlstr+"txt_StockRate");
                txtStockDate=document.getElementById(ctrlstr+"txt_StockDate");
                txtNewStockRate=document.getElementById(ctrlstr+"txt_NewStockRate");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                txtcurrentDate=document.getElementById(pageCtrlBaseStr+"txtreqdt");
                ddp_Branch=document.getElementById(pageCtrlBaseStr+"ddpBranch");
                Hid_ChangeIndex=document.getElementById(pageCtrlBaseStr+"HidChangeIndex");
                div_date=document.getElementById(pageCtrlBaseStr+"divdt");
                hid_div=document.getElementById(pageCtrlBaseStr+"hiddiv");
                hid_Date=document.getElementById(pageCtrlBaseStr+"hidDate");
                hidPurRate=document.getElementById(pageCtrlBaseStr+"hidPurRate");
                hidSaleRate=document.getElementById(pageCtrlBaseStr+"hidSaleRate");
                hidStockRate=document.getElementById(pageCtrlBaseStr+"hidStockRate");
                hidPurRateval=document.getElementById(pageCtrlBaseStr+"hidPurRateval");
                hidSalRateval=document.getElementById(pageCtrlBaseStr+"hidSalRateval");
                hidStockRateval=document.getElementById(pageCtrlBaseStr+"hidStockRateval");
                hidBranchCommon=document.getElementById(pageCtrlBaseStr+"hidBranchCommon");
                hidDateOver=document.getElementById(pageCtrlBaseStr+"hidDateOver");
                hid_GridDate = document.getElementById(pageCtrlBaseStr + "hid_GridDate");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
            }

            
            //Nathan -5-Aug-2008 
            function fnGridElements()
            {
                txt_PartNumber = document.getElementById(ctrlstr + "txt_PartNumber_txtsearch");
                txt_PartNumberID = document.getElementById(ctrlstr + "txt_PartNumber_id");
                //txt_ItemName=document.getElementById(ctrlstr+"txt_ItemName");
                txt_ItemName = document.getElementById(ctrlstr + "txt_ItemName_txtsearch");
                txt_ItemNameID = document.getElementById(ctrlstr + "txt_ItemName_id");
                txt_Itemid = document.getElementById(ctrlstr + "txt_Itemid");
                txt_ItemRateId = document.getElementById(ctrlstr + "txt_ItemRateId");
                txt_PurRate = document.getElementById(ctrlstr + "txt_PurRate");
                txt_PurDate = document.getElementById(ctrlstr + "txt_PurDate");
                txt_NewPurRate = document.getElementById(ctrlstr + "txt_NewPurRate");
                txt_NewPurRateflag = document.getElementById(ctrlstr + "txt_NewPurRateflag");
                txt_SalesRate = document.getElementById(ctrlstr + "txt_SalesRate");
                txt_SalesDate = document.getElementById(ctrlstr + "txt_SalesDate");
                txt_NewSalesRate = document.getElementById(ctrlstr + "txt_NewSalesRate");
                txt_SalNewRateflag = document.getElementById(ctrlstr + "txt_SalNewRateflag");
                txt_StockRate = document.getElementById(ctrlstr + "txt_StockRate");
                txt_StockDate = document.getElementById(ctrlstr + "txt_StockDate");
                txt_NewStockRate = document.getElementById(ctrlstr + "txt_NewStockRate");
                txt_StockNewRateflag = document.getElementById(ctrlstr + "txt_StockNewRateflag");
                txt_BranchID = document.getElementById(ctrlstr + "txt_BranchID");
                btn_Item=document.getElementById(ctrlstr+"btn_Item");
                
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
 
            //Nathan -5-Aug-2008 
            function fnvalidate()
            {
                fnElements();
                
                if(fnRestrictSplChars()==false)
                    return false;
                    
                var strerrmsg="";
                
                if(trimAll(hidBranchCommon.value)!="1")
                if(trimAll(ddp_Branch.value)=="-1")
                    strerrmsg+="Branch\n";

                if(gv_ID==null)
                    strerrmsg+="Item Details\n";
                if (gv_ID!=null)
                {  
                    if (gv_ID.rows.length<=1)
                        strerrmsg+="Item Details\n";
                }    

//                if(trimAll(hid_Date.value)!="" && trimAll(txtcurrentDate.value)!="" ) 
//                    if(fnCompareDt(txtcurrentDate.value,hid_Date.value)==1)
//                        strerrmsg+="Item Pricing Date should be Less than or Equal to Current Date\n";

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    return true;
            }
          
            function fnGridValidate()
            {
                var strerrmsg="";
                
                 if(fnRestrictSplChars()==false)
                    return false;
                    
                fnElements();
                fnGridElements();
                fnGridBtnCtrl(false, pageCtrlStr);
                 
                if(trimAll(txt_PartNumberID.value)=="") 
                    strerrmsg+="Part Number \n";

                fnreplacezero(txt_NewPurRate);
                if(fnIsValidNumber(txt_NewPurRate.value)==false)
                    txt_NewPurRate.value="";
                
                fnreplacezero(txt_NewSalesRate);
                if(fnIsValidNumber(txt_NewSalesRate.value)==false)
                    txt_NewSalesRate.value="";
                    
                fnreplacezero(txt_NewStockRate);
                if(fnIsValidNumber(txt_NewStockRate.value)==false)
                    txt_NewStockRate.value="";
                        
                fnsplit(hidPurRate,hidPurRateval)
                if(trimAll(hidPurRateval.value)=="1")                
                if((trimAll(txt_NewPurRate.value)=="") && (trimAll(txt_NewSalesRate.value)=="") && (trimAll(txt_NewStockRate.value)==""))
                if(trimAll(txt_NewPurRate.value)=="")
                    strerrmsg+="New purchase Rate ";
                
                if((trimAll(txt_NewPurRate.value)=="") && (trimAll(txt_NewSalesRate.value)==""))
                {
                    
                }
                else
                {
                    if((trimAll(txt_NewPurRate.value)!="") && (trimAll(txt_NewSalesRate.value)!=""))
                    {
                        if(parseFloat(txt_NewPurRate.value) > parseFloat(txt_NewSalesRate.value))
                        {   
                            strerrmsg+="Purchase Rate should be Less then New Sales Rate";
                        }
                    } 
                    else if((trimAll(txt_NewPurRate.value)!="") && (trimAll(txt_NewSalesRate.value)==""))
                    {
                        if (txt_SalesRate.value!="")
                            if(parseFloat(txt_NewPurRate.value) > parseFloat(txt_SalesRate.value))
                            {   
                                strerrmsg+="Purchase Rate should be Less then Last Sales Rate ";
                            }
                    }
                    else if((trimAll(txt_NewPurRate.value)=="") && (trimAll(txt_NewSalesRate.value)!=""))
                    {
                        if(txt_PurRate.value!="")
                            if(parseFloat(txt_PurRate.value) > parseFloat(txt_NewSalesRate.value))
                            {   
                                strerrmsg+="Sales Rate should be Greater then Last Purchase Rate";
                            }
                    }
                }                
                
                
                
//                if(trimAll(hidPurRateval.value)=="1")
//                    strerrmsg+=" (or) "
                    
                fnsplit(hidSaleRate,hidSalRateval)
                if(trimAll(hidSalRateval.value)=="1")
                {
                if((trimAll(txt_NewPurRate.value)=="") && (trimAll(txt_NewSalesRate.value)=="") && (trimAll(txt_NewStockRate.value)==""))
                {
                if(trimAll(hidPurRateval.value)=="1")
                    strerrmsg+=" (or) "
                    
                if(trimAll(txt_NewSalesRate.value)=="")
                    strerrmsg+=" New Sales Rate ";
                }
                }
//                if(trimAll(hidSalRateval.value)=="1")
//                    strerrmsg+=" (or) "
                    
                fnsplit(hidStockRate,hidStockRateval)
                if(trimAll(hidStockRateval.value)=="1")
                {
                if((trimAll(txt_NewPurRate.value)=="") && (trimAll(txt_NewSalesRate.value)=="") && (trimAll(txt_NewStockRate.value)==""))
                {
                if(trimAll(hidPurRateval.value)=="1" || trimAll(hidSalRateval.value)=="1")
                    strerrmsg+=" (or) "
                    
                if(trimAll(txt_NewStockRate.value)=="")
                    strerrmsg+=" New Stock Rate\n";
                }
                }    
                if(trimAll(txt_NewPurRate.value)!="")
                if(parseFloat(txt_NewPurRate.value)>999999999999999.99)
                     strerrmsg+="New Purchase Rate value is Large. it Should be in this format (99,99,99,99,99,99,999.99) \n";
                
                if(trimAll(txt_NewSalesRate.value)!="")
                if(parseFloat(txt_NewSalesRate.value)>999999999999999.99)
                     strerrmsg+="New Sales Rate value is Large. it Should be in this format (99,99,99,99,99,99,999.99) \n";
                                          
                if(trimAll(txt_NewStockRate.value)!="")
                if(parseFloat(txt_NewStockRate.value)>999999999999999.99)
                     strerrmsg+="New Stock Rate value is Large. it Should be in this format (99,99,99,99,99,99,999.99) \n";
                     
                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    fnGridBtnCtrl(true, pageCtrlStr);
                    return false;
                }
                else
                    txt_NewPurRate.value=custRound(txt_NewPurRate.value,RatePrecision);
                    txt_NewSalesRate.value=custRound(txt_NewSalesRate.value,RatePrecision);
                    txt_NewStockRate.value=custRound(txt_NewStockRate.value,RatePrecision);
                    return true;
            }
            
            function fnsplit(textbox,textbox1)
            {
                if ( trimAll(textbox.value)!="")
                {
                    var strpurRight = new Array();
                    var strtxt=textbox.value;
                    strpurRight = strtxt.split("_");
                    //textbox1.value=strpurRight[6];
                    textbox1.value="1";
                }
                else
                {
                    textbox1.value="0";
                }
            }
            
            function fnGeneral()
            {
            
            }
        
            function fnChange(flag)
            {
                var strerrmsg="";
                fnElements();
                fnGridElements();
                if(flag==1)
                {
                    if(trimAll(txt_NewPurRate.value)=="") 
                        strerrmsg+="Purchase Rate\n";
                    else if(parseFloat(txt_NewPurRate.value)!=0)
                        txt_NewPurRate.value=custRound(txt_NewPurRate.value,RatePrecision);
                        txt_NewPurRateflag.value="1";
                    
                }
                if(flag==2)
                {
                    if(trimAll(txt_NewSalesRate.value)=="") 
                        strerrmsg+="Sale Rate\n";
                    else if(parseFloat(txt_NewSalesRate.value)!=0)
                        txt_NewSalesRate.value=custRound(txt_NewSalesRate.value,RatePrecision);       
                    txt_SalNewRateflag.value="1";
                }
                if(flag==3)
                {
                    if(trimAll(txt_NewStockRate.value)=="") 
                        strerrmsg+="Stock Rate\n";
                    else if(parseFloat(txt_NewStockRate.value)!=0)
                        txt_NewStockRate.value=custRound(txt_NewStockRate.value,RatePrecision);       
                        txt_StockNewRateflag.value="1";
                }
                if(strerrmsg!="")
                {
                    fnreplacezero(txt_NewPurRate);
                    if(fnIsValidNumber(txt_NewPurRate.value)==false)
                        txt_NewPurRate.value="";
                    
                    fnreplacezero(txt_NewSalesRate);
                    if(fnIsValidNumber(txt_NewSalesRate.value)==false)
                        txt_NewSalesRate.value="";
                        
                    fnreplacezero(txt_NewStockRate);
                    if(fnIsValidNumber(txt_NewStockRate.value)==false)
                        txt_NewStockRate.value="";
                        
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    
                    fnreplacezero(txt_NewPurRate);
                    if(fnIsValidNumber(txt_NewPurRate.value)==false)
                        txt_NewPurRate.value="";
                    
                    fnreplacezero(txt_NewSalesRate);
                    if(fnIsValidNumber(txt_NewSalesRate.value)==false)
                        txt_NewSalesRate.value="";
                        
                    fnreplacezero(txt_NewStockRate);
                    if(fnIsValidNumber(txt_NewStockRate.value)==false)
                        txt_NewStockRate.value="";
                        
                    return true;
            }
        
            function fnservice()
            {    
                return strService;
            }
           
            function fnOpenPopUp()
            {      
                var strerrmsg="";
                txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
                ddp_Branch=document.getElementById(pageCtrlBaseStr+"ddpBranch");
                hidPurRate=document.getElementById(pageCtrlBaseStr+"hidPurRate");
                hidSaleRate=document.getElementById(pageCtrlBaseStr+"hidSaleRate");
                hidStockRate=document.getElementById(pageCtrlBaseStr+"hidStockRate");
                hidPurRateval=document.getElementById(pageCtrlBaseStr+"hidPurRateval");
                hidSalRateval=document.getElementById(pageCtrlBaseStr+"hidSalRateval");
                hidStockRateval=document.getElementById(pageCtrlBaseStr+"hidStockRateval");

                fnsplit(hidPurRate,hidPurRateval)
                fnsplit(hidSaleRate,hidSalRateval)
                fnsplit(hidStockRate,hidStockRateval)
                
                if (trimAll(hidBranchCommon.value)!="1")
                if (ddp_Branch.value=="-1")
                    strerrmsg+="Branch\n";

                if(trimAll(txt_Date.value)=="")
                    strerrmsg+="Date \n";

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                else
                    if (trimAll(hidBranchCommon.value)!="1")
                        window.open("../Search/GN_ItemPricingSearch.aspx?DtNm=SessItem&DetailFieldNm=PODetailId&chkRQ=1&ModIndex=1&Dt="+txt_Date.value +"&PR="+hidPurRateval.value +"&SR="+hidSalRateval.value+"&StkRate="+hidStockRateval.value+"&BranchID="+ddp_Branch.value+"&GUID="+ hidSessionId.value);
                    else
                        window.open("../Search/GN_ItemPricingSearch.aspx?DtNm=SessItem&DetailFieldNm=PODetailId&chkRQ=1&ModIndex=1&Dt=" + txt_Date.value + "&PR=" + hidPurRateval.value + "&SR=" + hidSalRateval.value + "&StkRate=" + hidStockRateval.value + "&BranchID=" + 0 + "&GUID=" + hidSessionId.value);
            }  
            
            
            function fndateCheck()
            {
                fnElements();
                
                
                fnsplit(hidPurRate,hidPurRateval)
                fnsplit(hidSaleRate,hidSalRateval)
                
                if(gv_ID!=null) 
                    if(gv_ID.rows.length<=1 || gv_ID==null)
                    {
                        strcheckdate +="Item Details \n"; 
                    }
                    else
                    {
                        if (gv_ID!=null)
                        { 
                            if(trimAll(hidPurRateval.value)=="1")
                            for(i=1;i<=gv_ID.rows.length-1;i++)
                            {
                                hid_GridDate.value = gv_ID.rows[i].cells[6].innerHTML;
                                if(trimAll(hid_GridDate.value)!="&nbsp;")
                                if(fnCompareDt(hid_GridDate.value,txtcurrentDate.value)==1)
                                    strcheckdate   = strcheckdate + "Last Purchase Date for this Part Number - " + gv_ID.rows[i].cells[1].innerHTML +  "\n";
                            }
                            
                            if(trimAll(hidSalRateval.value)=="1")
                            for(i=1;i<=gv_ID.rows.length-1;i++)
                            {
                                hid_GridDate.value = gv_ID.rows[i].cells[10].innerHTML;
                                if(trimAll(hid_GridDate.value)!="&nbsp;")
                                if(fnCompareDt(hid_GridDate.value,txtcurrentDate.value)==1)
                                    strcheckdate   = strcheckdate + "Last Sales Date for this Part Number - "  + gv_ID.rows[i].cells[1].innerHTML + "\n";
                            }
                        }
                    }
                    //strcheckdate=strCheckDatefn;
                    if(strcheckdate!="")
                    return false;
                    else
                    return true;
            }
            
            
            
            function CallWebMethod(methodType)
            {
                var lblMsg=document.getElementById("lblmsg");
                lblMsg.innerText ="";
                var stractive=true;
                var strinactive=false;
                fnElements();
                var strparam="";

                switch(methodType)
                {    
                    case "insert": 
                        break;

                    case "update":
                        ModeFlag=true;
                        var strretdate = fndateCheck();
                        if(strretdate==true)
                        {
                        if (trimAll(hidBranchCommon.value)!="1")
                        strparam =fnconcat("Branchid" , OleDbTypeInteger  , ddp_Branch.value,1);
                        else
                        strparam =fnconcat("Branchid" , OleDbTypeInteger  , 0,1);
                        strparam +=fnconcat("Date" , OleDbTypeDBDate  , txtcurrentDate.value,1);
                        return strparam + "^" + hidPurRateval.value + "^" + hidSalRateval.value + "^" + hidStockRateval.value + "^" + hidSessionId.value;
                        break;
                        }
                        else
                        alert( "Item Pricing Date should be >= \n " + strcheckdate);
                        strcheckdate="";
                        return "";
                        break;

                    case "delete":
                        strparam=fnconcat("Date" , OleDbTypeVarChar  , txtcurrentDate.value,1);
                        return strparam + "^" + hidSessionId.value;
                        break;

                    case "Search":
                        if (trimAll(hidBranchCommon.value)!="1")
                        return "../Search/Search2005INSTR.aspx?tgnm=sr_ItemPricing";
                        else
                        return "../Search/Search2005INSTR.aspx?tgnm=sr_ItemPricing_common";
                        break;

                    case "view":
                        return strparam;
                        break;

                    case "clear":
                        strparam="";
                        return  hidSessionId.value;;
                        break;
                }
            }
            
 
            
            function fnFormatGrid()
            {
                fnElements();
//                if(trimAll(hid_div.value)=="0")
//                    div_date.style.display="table-cell";                 
//                else
//                    div_date.style.display="none"; 
                    
                    
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
                var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
                var gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                if(gv_ID!=null)
                {
                    if(trimAll(hid_GridFormat.value)!="")
                    {
                        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                            fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                    }
                }
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();  
                    
                    fnload(1);              
            }
               
            function fnInsert(result)
            {
            
            }

            function fnUpdate(result)
            {
                var lblMsg=document.getElementById("lblmsg");
                var divamod=document.getElementById("divmod");
                var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
                if(result== -1  ||  result==-100)
                {
                    divamod.style.display="table-cell";
                    fnDisErr("ItemPricing", result, "Updation", "Updated",lblMsg  );
                }
                else
                {
                    if(result=="1")
                    {
                        fnDisErr("ItemPricing", result, "Updation", "Updated",lblMsg  );
                    }
                    else if(result!="")
                    {
                        divamod.style.display="table-cell";
                        lblMsg.innerText=result;
                    }
                }
            }
              
            function fnDelete(result)
            {
                var lblMsg=document.getElementById("lblmsg");
                if(result!="-1")
                    fnDisErr("ItemPricing:" , 1, "Deletion", "Deleted" ,lblMsg );
                else
                    fnDisErr("ItemPricing", "Deletion", "Deleted" ,lblMsg );
            }
        
    
            function fnclear()
            {    
                fnElements();
                fnGridElements();
                txtcurrentDate.value=hid_Date.value;
                var dateover = document.getElementById(pageCtrlBaseStr+"hidreateoverride"); 
                
                if(ModeFlag==true)
                {
                    txtDate.disabled=true;
                    if(ddp_Branch!=null)
                    ddp_Branch.disabled=true;
                    hid_div.value="0";
                    btn_Item.style.display="none";
                    if (gv_ID!=null) 
                    {         
                        for(i=0;i<gv_ID.rows.length;i++)
                        {
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                            gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                        }
                        gv_ID.disabled=true;
                    }

                    var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                    if(GridBtnAdd!=null)
                        GridBtnAdd.style.display="none";

                    var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                    if(GridBtnUpdate!=null)
                        GridBtnUpdate.style.display="none";

                    var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                    if(GridBtnClear!=null)
                        GridBtnClear.style.display="none";                                 
                }
                if(ModeFlag==false)
                {
                    
                    fnclearCtrl();
                    postBackHiddenField(ctrlBasestr+"hidSessclr");
                    hid_div.value="0";
                    if(trimAll(hidDateOver.value)=="1")
                        div_date.style.display="table-cell";
                    fnload(1);
                    //document.getElementById(ctrlstr+"txt_Partnumber_txtsearch").focus();
                }
            }

            function fnGeneral()
            {
                fnElements();
            }
                
            function fnView(result)
            {

            }
            
            function fnRetClear(result)
            { 

            } 
                
                 
            function fnSelectItem(selIndex)
            {
                var strerrmsg="";
                fnElements();
                fnGridElements();
                
                if(selIndex==1)
                {
                    if (trimAll(hidBranchCommon.value)!="1")
                    if(ddp_Branch.value=="-1")
                        strerrmsg+="Branch\n";

                    if(trimAll(txt_PartNumber.value)=="")
                        strerrmsg+="select Part Number:";

                    if(strerrmsg!="")
                    {
                        txt_PartNumber.value="";
                        alert("Enter Valid Data for.\n" +strerrmsg);
                        return false;
                    }
                   // -- New Part Number Related Ctrl -- //            
                    var Itemcode = new Array();
                    var strtxt=txt_PartNumber.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        txt_PartNumber.value = Itemcode[0];
                        if (Itemcode[2] == txt_PartNumberID.value) {
                            var strParam = "";
                            strParam = fnconcat("itemCode", OleDbTypeVarChar, Itemcode[0], 1);
                            strParam += fnconcat("CurDate", OleDbTypeDBDate, txtcurrentDate.value, 1);
                            if (trimAll(hidBranchCommon.value) != "1")
                                strParam += fnconcat("branchid", OleDbTypeInteger, ddp_Branch.value, 0);
                            else
                                strParam += fnconcat("branchid", OleDbTypeInteger, 0, 0);
                            fnCallWS("itempricingservice", strParam, "GetItemData", fndirectresult)
                        }
                        else {
                            pnlPartNumber.style.display = "table-cell";
                            lblItems.innerText = "Selected Part No '" + Itemcode[0] + "' is now available as New Part No '" + Itemcode[3] + "' \nIf you want to switch to New Part No'" + Itemcode[3] + "' \nPress OK"
                            hidNewItemID.value = Itemcode[2];
                            hidNewPartNumber.value = Itemcode[3];
                            hidOLDItemID.value = txt_PartNumberID.value;
                            hidOLDPartNumber.value = Itemcode[0];
                            if (hidStockFlag.value == "1") {
                                btnCancel.style.display = "none";
                                btnOk.style.display = "none";
                                strParam = txt_PartNumberID.value + ',' + Itemcode[2];
                                SearchList.fn_GetItemStock(strParam, fnReturnItemStock);
                            }
                        }
                    }
                   // -- New Part Number Related Ctrl -- //    
                    
                       
                }

                if (selIndex == 2) {
                    if (trimAll(hidBranchCommon.value) != "1")
                        if (ddp_Branch.value == "-1")
                            strerrmsg += "Branch\n";

                    if (trimAll(txt_ItemName.value) == "")
                        strerrmsg += "select Item:";

                    if (strerrmsg != "") {
                        txt_PartNumber.value = "";
                        alert("Enter Valid Data for.\n" + strerrmsg);
                        return false;
                    }
                    var Itemcode = new Array();
                    var strtxt = txt_ItemName.value;
                    Itemcode = strtxt.split(",");
                    txt_ItemName.value = Itemcode[0];
                    if (Itemcode[2] == txt_ItemNameID.value) {
                        var strParam = "";
                        strParam = fnconcat("itemName", OleDbTypeVarChar, Itemcode[0], 1);
                        strParam += fnconcat("CurDate", OleDbTypeDBDate, txtcurrentDate.value, 1);
                        if (trimAll(hidBranchCommon.value) != "1")
                            strParam += fnconcat("branchid", OleDbTypeInteger, ddp_Branch.value, 0);
                        else
                            strParam += fnconcat("branchid", OleDbTypeInteger, 0, 0);
                        fnCallWS("itempricingservice", strParam, "GetItemDetails", fndirectresult)
                    }
                }

            }

            function fndirectresult(result)
            {

                fnElements();
                fnGridElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");

                if (stritems.length !=0)
                {
                    fnTruncateDecimal(txt_PurRate);
                    fnTruncateDecimal(txt_SalesRate);
                    fnTruncateDecimal(txt_StockRate);

                    if (trimAll(hidBranchCommon.value)!="1")
                    txt_BranchID.value=stritems[0];
                    else
                    txt_BranchID.value=0;
                    txt_ItemName.value=stritems[1];
                    txt_Itemid.value=stritems[2];
                    txt_PurRate.value=stritems[3];;
                    txt_PurDate.value=stritems[4];
                    txt_ItemRateId.value=stritems[5];
                    txt_SalesRate.value=stritems[6];
                    txt_SalesDate.value=stritems[7];
                    txt_StockRate.value=stritems[8];
                    txt_StockDate.value = stritems[9];
                    txt_PartNumber.value = stritems[10];
                    txt_PartNumberID.value = stritems[2];

                    fnTruncateDecimal(txt_PurRate);
                    fnTruncateDecimal(txt_SalesRate);
                    fnTruncateDecimal(txt_StockRate);
                    fnreplacezero(txt_PurRate);
                    fnreplacezero(txt_SalesRate);
                    fnreplacezero(txt_StockRate);
                    
                    fnreplacezero(txt_NewPurRate);
                    fnreplacezero(txt_NewSalesRate);
                    fnreplacezero(txt_NewStockRate);
                }
            }
            
            
            function fnclearCtrl()
            {
                fnGridElements();
                txt_ItemName.value = "";
                txt_ItemNameID.value = "";
                txt_Itemid.value="";
                txt_ItemRateId.value="";
                txt_PurRate.value="";
                txt_PurDate.value="";
                txt_NewPurRate.value="";
                txt_NewPurRateflag.value="";
                txt_SalesRate.value="";
                txt_SalesDate.value="";
                txt_NewSalesRate.value="";
                txt_SalNewRateflag.value="";
                txt_StockRate.value="";
                txt_StockDate.value="";
                txt_NewStockRate.value="";
                txt_StockNewRateflag.value="";
                txt_BranchID.value="";
            }

            function fnvalidatepartnumber()
            {

            }
            
            function postBackHiddenField(hiddenFieldID) 
            {

                var hiddenField = $get(hiddenFieldID);
                if (hiddenField)
                {
                    hiddenField.value = (new Date()).getTime();
                    __doPostBack(hiddenFieldID,'');
                }
            }
            
            function fn_BranchChange()
            {
                fnElements();

                if (trimAll(hidBranchCommon.value)!="1")
                    if(ddp_Branch.value=="-1")
                        alert("Branch");

                if (trimAll(hidBranchCommon.value)!="1")
                if(ddp_Branch.value!="-1")
                {
                    Hid_ChangeIndex.value="2";
                    postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
                    return true;
                }
                    return false;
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
             
                fnGridElements();
                fnElements();
                if (flagIndex == 0) 
                {
                
                        strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,hidOLDPartNumber.value,1);
                        strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txtcurrentDate.value,1);
                        if (trimAll(hidBranchCommon.value)!="1")
                        strParam +=fnconcat("branchid" , OleDbTypeInteger  ,ddp_Branch.value,0);
                        else
                            strParam += fnconcat("branchid", OleDbTypeInteger, 0, 0);

                        fnCallWS("itempricingservice", strParam, "GetItemData", fndirectresult)
                }
                else if (flagIndex == 1) 
                {
                    txt_PartNumberID.value = hidNewItemID.value;
                    txt_PartNumber.value = hidNewPartNumber.value;
                    fnCallWS("SearchList", hidNewItemID.value, "fnGetPartno", fndirectresultNew)
//                    strParam =fnconcat("itemCode" , OleDbTypeVarChar  ,hidNewPartNumber.value,1);
//                    strParam +=fnconcat("CurDate" , OleDbTypeDBDate  ,txtcurrentDate.value,1);
//                    if (trimAll(hidBranchCommon.value)!="1")
//                    strParam +=fnconcat("branchid" , OleDbTypeInteger  ,ddp_Branch.value,0);
//                    else
//                    strParam +=fnconcat("branchid" , OleDbTypeInteger  ,0,0);
                }
                
                pnlPartNumber.style.display = "none";
                hidNewItemID.value = "";
                hidNewPartNumber.value = "";
                hidOLDItemID.value = "";
                hidOLDPartNumber.value = "";
            }
           // -- New Part Number Related Ctrl -- //




            function fndirectresultNew(result) {

                fnGridElements();
                lblItemStock.innerText = "";
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                if (stritems.length != 0) {
                    txt_PartNumber.value = stritems[1];
                    txt_PartNumberID.value = stritems[0];
                    fnSelectItem(1);
                }
            }

