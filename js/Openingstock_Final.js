// JScript
  var strService="OpeningST";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var pageGridStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_"+"GV_IdeaGrid_ctl01" +"_";    
  
    
  var txtPartnumber;
  var txt_Rate;
  var txtItem;
  var txtItemId;
  var txtuom;
  var txtuomid;
  var Item_OpenStockID;
  var txtOpeningStock;
  var dd_Branch;
  var dd_OpenStock;
  var lblMsg;
  var grdload;
  var gv_ID;
  var Hid_ChangeIndex;
  var hid_year;
  var hid_date;
  var btn_item;
  var txtUOMScale;
  var txtPartnumberid;
  var txtBranchID;
  var txtStockPointID;
  var ModeF="";
  var btn_LoadList;
  var hid_GridFormat;
  var txt_Packing;
  var txt_SerialNoType;
  
  var HidSoQty;
  var HidSoPack;
  var HidSoScale;
  var HidItemID;
  var HidPODetailID;
  var HidSerialType;
  var HidUpdateMod;
  var txt_DelFlg;
  var HidPackCount;
  var HidAllowedSoQty;
  var txt_ExistingQty;
  var txt_ExistingPkg;
  var txt_SerialNoName;
   
  var hid_RowStatus;
  
  function fnstockpointchange()
  {
 
    postBackHiddenField(ctrlBasestr+"hidSessclr");
  }
  
  
  
//    function fn_ItemPopup()
//    {

//                    var strerrmsg="";
//                    fnElements();

//                    if(dd_Branch.value=="-1")
//                    strerrmsg+="Branch\n";

//                    if(dd_Branch.value!="-1")
//                    if(dd_OpenStock.value=="-1")
//                    strerrmsg+="Stock Point\n";             

//                     if(strerrmsg!="")
//                        {
//                            alert("Enter Valid Data for.\n" +strerrmsg);
//                            return false;
//                        }
//                    else
//                    window.open("../Search/GN_OpenStockItem.aspx?DtNm=SessOS&DetailFieldNm=SessOSID&chkRQ=0&ModIndex=1&PSOS=OS&branchid="+dd_Branch.value+"&SPid="+dd_OpenStock.value+"&dtFieldNm="+"openingstock");

//  
//     }

function fnvalidatepartnumber()
 {
      var strerrmsg="";
       fnElements();
       
       if(dd_Branch.value=="-1")
         strerrmsg+="Branch\n";
                    
       if(dd_OpenStock.value=="-1")
         strerrmsg+="Stock Point\n";
       
       if(strerrmsg!="")
         {
           alert("Enter Valid Data for.\n" +strerrmsg);
             return false;
         }
       else   
           return true;
 
 }
 function fnElements()
       {
                    
     txtPartnumber = document.getElementById(ctrlstr + "txt_PartNumber_txtsearch");
     txtPartnumberid = document.getElementById(ctrlstr + "txt_PartNumber_id");
     txtItem = document.getElementById(ctrlstr + "txt_Item");
     txtItemId = document.getElementById(ctrlstr + "txt_Itemid");
     txtuom = document.getElementById(ctrlstr + "txt_uom");
                dd_Branch=document.getElementById(ctrlBasestr+"ddBranch");
                dd_OpenStock=document.getElementById(ctrlBasestr+"ddOpenStock");
                Hid_ChangeIndex=document.getElementById(ctrlBasestr+"HidChangeIndex"); 
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                Item_OpenStockID = document.getElementById(ctrlstr + "txt_OpeningStockID");
                txtOpeningStock = document.getElementById(ctrlstr + "txt_OpeningStock");
                hid_year=document.getElementById(ctrlBasestr+"hidyear");
                hid_date=document.getElementById(ctrlBasestr+"Hiddate");
                txtUOMScale=document.getElementById(ctrlstr+"txt_UOMScale");
                txtBranchID = document.getElementById(ctrlstr + "txt_BranchID");
                txtStockPointID = document.getElementById(ctrlstr + "txt_StockPointID");
                btn_Item=document.getElementById(ctrlstr+"btn_Item");
                btn_LoadList=document.getElementById(ctrlBasestr+"btnLoadList");
                hid_GridFormat=document.getElementById(ctrlBasestr+"hidGridFormat");
                txt_Rate = document.getElementById(ctrlstr + "txt_Rate");
                txt_Packing = document.getElementById(ctrlstr + "txt_Packing");
                txt_SerialNoType = document.getElementById(ctrlstr + "txt_SerialNoType");
                txt_DelFlg = document.getElementById(ctrlstr + "txt_DelFlg");
                HidSoQty=document.getElementById(ctrlBasestr+"HidSoQty");
                HidSoPack=document.getElementById(ctrlBasestr+"HidSoPack");
                HidSoScale=document.getElementById(ctrlBasestr+"HidSoScale");
                HidItemID=document.getElementById(ctrlBasestr+"HidItemID");
                HidPODetailID=document.getElementById(ctrlBasestr+"HidPODetailID");
                HidSerialType=document.getElementById(ctrlBasestr+"HidSerialType");
                HidUpdateMod=document.getElementById(ctrlBasestr+"HidUpdateMod");
                
                HidPackCount=document.getElementById(ctrlBasestr+"HidPackCount");
                HidAllowedSoQty=document.getElementById(ctrlBasestr+"HidAllowedSoQty");
                txt_ExistingQty = document.getElementById(ctrlstr + "txt_ExistingQty");
                txt_ExistingPkg = document.getElementById(ctrlstr + "txt_ExistingPkg");
                txt_SerialNoName = document.getElementById(ctrlstr + "txt_SerialNoName");
                
                hid_RowStatus=document.getElementById(ctrlBasestr+"hid_RowStatus");
                hidSessionId = document.getElementById(ctrlBasestr + "hidGID");
          }
              
        function fnclearCtrl()
        {
            txtPartnumber.value="";
            txtPartnumberid.value="";
            txtItem.value="";
            txtItemId.value="";
            Item_OpenStockID.value="";
            txtOpeningStock.value="";
            txtuom.value="";
            txtBranchID.value="";
            txtStockPointID.value="";
            txtUOMScale.value="";
            txt_Rate.value="";
            txt_Packing.value="";
            txt_SerialNoType.value="";
            txt_DelFlg.value="";
        }
          
          function fnvalidate()
          {
                 
                    var strerrmsg="";
                    fnElements();
                    
                   if(fnRestrictSplChars()==false)
                  return false;
                                      
                    if(dd_Branch.value=="-1")
                       strerrmsg+="Branch\n";
                    
                    if(dd_Branch.value!="-1")
                    if(dd_OpenStock.value=="-1")
                       strerrmsg+="Stock Point\n";
                    
                     
                     if(gv_ID.rows.length<=1 || gv_ID==null )
                         strerrmsg+="Item Details\n";
                       
                       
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
                    fnElements();

                   if(fnRestrictSplChars()==false)
                  return false;
                                      
                    if(trimAll(txtPartnumber.value)=="") 
                    strerrmsg+="Part Number\n";

                    if(trimAll(txtPartnumber.value)!="") 
                    if(trimAll(txtPartnumberid.value)=="") 
                    strerrmsg+="Part Number\n";

                    if(trimAll(txtItem.value)=="") 
                    strerrmsg+="Item \n";

//                    var qty=HidAllowedSoQty.value;
//                    var pkg=HidPackCount.value;                    
//                    txt_Packing

                 //   if(trimAll(txtPartnumber.value)!="") 
                    if(trimAll(txtOpeningStock.value)=="" || parseFloat(txtOpeningStock.value)==0) 
                      strerrmsg+="Qty\n";
                    
                    if(trimAll(HidUpdateMod.value)=="0")
                     if(trimAll(txt_SerialNoType.value)>0)
                       {
                        strerrmsg+="You are selected serial Item so please give serial number \n";
                       } 
                    
                    if(trimAll(txt_SerialNoType.value)>0)
                     {
                       if(parseFloat(txtOpeningStock.value)!=parseFloat(HidAllowedSoQty.value))
                          strerrmsg+="Qty must be match with SerialNo Qty\n";
                    
                       if(trimAll(txt_SerialNoType.value)==2)
                          if(trimAll(txt_Packing.value)!=trimAll(HidPackCount.value))
                            strerrmsg+="Serial No Pkg and Item Pkg not same\n";
                     }  
                     
                   
                     
                       if(parseFloat(txtOpeningStock.value)!=0)
                          txtOpeningStock.value=custRound(txtOpeningStock.value,txtUOMScale.value);     

                                       
                    if(strerrmsg!="")
                    {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                    }
                    else
                    return true;
            }
        
        function fnChangeRate()
        {
            fnElements();
            txt_Rate.value=custRound(txt_Rate.value,RatePrecision);
        }
        function fnChange(flag)
        {
          
          var strerrmsg="";
          fnElements();
           if(flag=="1")
           {
            if(fnIsValidNumber(txtOpeningStock.value)==false)
                {
                    txtOpeningStock.value="";
                    return false;
                }   
      
         if(parseFloat(txtOpeningStock.value)!=0)
         txtOpeningStock.value=custRound(txtOpeningStock.value,txtUOMScale.value);
         }
        }
       
        
        function fnservice()
           {
                return strService;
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
        
                             return strparam + "^" + hidSessionId.value;
                               break;
                              
                        case "update":
                           
                                ModeFlag=true;
                                strparam=fnconcat("branchid" , OleDbTypeInteger  , dd_Branch.value,1);
                                strparam += fnconcat("Description" , OleDbTypeInteger , dd_OpenStock.value, 1);
                                strparam += fnconcat("PDate" , OleDbTypeDBDate , hid_date.value, 1);
                                strparam += fnconcat("Year" , OleDbTypeInteger  ,hid_year.value,1);
                                strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0); 
                          
                                return strparam + "^" + dd_OpenStock.value + "^" + hidSessionId.value;
                               break;
                      
                        case "delete":
                            return  hidSessionId.value;
                               break;
                         
                        case "Search":
                              return "../Search/Search2005_NoSort.aspx?tgnm=sr_OpeningStock";
                             // return "../Search/Search2005.aspx?tgnm=sr_OpeningStock";
                              break;
                               
                        case "view":
                               return strparam;
                               break;
                        case "clear":
                               
                                return  hidSessionId.value;
                                break;
                        case "Report":
                            window.open("../Reports/RP_OPeningStockStatement.aspx?RepType=OPSTOCK");
                            break;
                      }
        
            }
            
 
            
             function fnFormatGrid()
           {
           
              fnElements();
                var  hid_MaxUomScale=document.getElementById(masterctrl + "_" + contentholder + "_" + "THIRDLEVEL_hidMaxUomScale");
             //   var  hid_GridFormat=document.getElementById(masterctrl + "_" + contentholder + "_" + "hid_GridFormat");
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
                
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Opening Stock:", 1, "Insertion", "Inserted" ,lblMsg );
              fnclear();
              
              
          }

        function fnUpdate(result)
          {
           var lblMsg=document.getElementById("lblmsg");
           
            if(result==-1 || result== -100)
             {
               if(result != -1)
               fnDisErr("Opening Stock :",result,"Insertion & Updation","Inserted & Updated",lblMsg);
               else
               fnDisErr("Opening Stock :",result,"Insertion & Updation","Inserted & Updated",lblMsg);
             }
            else
             {
               if(fnIsValidNumber(result)==true)
                {
                  fnDisErr("Opening Stock:", 1, "Insertion & Updation", "Inserted & Updated" ,lblMsg );     
                }
               else
                {
                lblMsg.innerText=result; 
                } 
             } 
            }

        function fnDelete(result)
          {
      
              var lblMsg=document.getElementById("lblMsg");
              if(result!="-1")
              fnDisErr("Opening Stock:", 1, "Deletion", "Deleted" ,lblMsg );
              else
              fnDisErr("Opening Stock", "Deletion", "Deleted" ,lblMsg );
          }
        
    
        
    
             function fnclear()
           {
                    fnElements();

              //  dd_OpenStock.value="-1"
                    dd_OpenStock.disabled=true;
                     HidUpdateMod.value="0"
                     
                    if(ModeFlag==false)
                    {
                  // btn_LoadList.style.display="table-cell";
               //     dd_OpenStock.value="-1";
                    postBackHiddenField(ctrlBasestr+"hidSessclr");
                    ModeFlag=true;
                    }
                    if(ModeFlag==true)
                    {

                    for(i=0;i<gv_ID.rows.length;i++)
                    {
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                    gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                    gv_ID.disabled=true;

                //    dd_OpenStock.value="-1";



                    var  GridBtnAdd =document.getElementById( pageCtrlStr + "GridView_btnAdd");
                    if(GridBtnAdd!=null)
                    GridBtnAdd.style.display="none";
                  //  btn_LoadList.style.display="none";
                    
                    var GridBtnUpdate =document.getElementById( pageCtrlStr + "GridView_btnUpdate");
                    if(GridBtnUpdate!=null)
                    GridBtnUpdate.style.display="none";

                    var GridBtnClear=document.getElementById( pageCtrlStr + "btnClear");
                    if(GridBtnClear!=null)
                    GridBtnClear.style.display="none";
//                    btn_Item.style.display="none";
                    
                    ModeFlag=false;

                    } 
             //       dd_OpenStock.value="-1"
                   // dd_OpenStock.focus();
                    }            
      
                
                function fnView(result)
                {
                   
                  
             
                }
                       
                       
                       
            function fnGeneral()
                {
                fnload(1);
                fnElements();

                }         
                 
                function fnSelectItem()
                   {

                    var strerrmsg="";
                   
                    fnElements();

                    if(dd_Branch.value=="-1")
                    strerrmsg+="Branch\n";

                    if(dd_Branch.value!="-1")
                    if(dd_OpenStock.value=="-1")
                    strerrmsg+="Stock Point\n";

                    if(trimAll(txtPartnumber.value)=="")
                    strerrmsg+="select Part Number:";

                    if(strerrmsg!="")
                    {
                    txtPartnumber.value="";
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                    }
                     else
                    {
                    var Itemcode = new Array();
                    var strtxt=txtPartnumber.value;
                    Itemcode = strtxt.split(",");
                    if (Itemcode.length > 1) {
                        txtPartnumber.value = Itemcode[0];

                        var strParam = "";
                        strParam = fnconcat("itemcode", OleDbTypeVarChar, Itemcode[0], 1);
                        strParam += fnconcat("branchid", OleDbTypeInteger, dd_Branch.value, 1);
                        strParam += fnconcat("stockid", OleDbTypeInteger, dd_OpenStock.value, 1);
                        fnCallWS("OpeningST", strParam, "fn_GetItemData", "fn_RetItemDet")
                    }
                     }    
                  }
             
 
                 
          function fn_RetItemDet(result)
            {
                fnElements();
                var stritemdet = result;
                var stritems = stritemdet.split("^");
                txtItem.value = stritems[0];
                txtItemId.value = stritems[1];
                txtOpeningStock.value = stritems[2];
                Item_OpenStockID.value = stritems[3];
                txtuom.value = stritems[4];
                txtUOMScale.value = stritems[6];
                txt_Rate.value=stritems[7];
                txt_SerialNoType.value=stritems[8];
                HidSerialType.value=stritems[8];
                txt_DelFlg.value=0;
                HidUpdateMod.value="0"
                txt_Rate.value=custRound(txt_Rate.value,RatePrecision);
                txtBranchID.value=document.getElementById(ctrlBasestr+"ddBranch").value;
                txtStockPointID.value=document.getElementById(ctrlBasestr+"ddOpenStock").value;
                fnreplacezero(txtOpeningStock);    
                if(parseFloat(txtOpeningStock.value)!=0)
                txtOpeningStock.value=custRound(txtOpeningStock.value,txtUOMScale.value);
                txt_ExistingQty.value =stritems[2];
                if(parseFloat(txt_ExistingQty.value)!=0)
                txt_ExistingQty.value = custRound(txt_ExistingQty.value,txtUOMScale.value);  
                txt_ExistingPkg.value = stritems[9];
                txt_Packing.value = stritems[9];   
                txt_SerialNoName.value=stritems[10]; 
                
                hid_RowStatus.value="0";
           }
           
           
           
            function fnOpenPopUp()
        {
     
                var strerrmsg="";
                    fnElements();

                    if(dd_Branch.value=="-1")
                    strerrmsg+="Branch\n";

                    if(dd_Branch.value!="-1")
                    if(dd_OpenStock.value=="-1")
                    strerrmsg+="Stock Point\n";             

                     if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                    window.open("../Search/GN_OpenStockItem.aspx?DtNm=SessOS&DetailFieldNm=SessOSID&chkRQ=0&ModIndex=1&PSOS=OS&branchid="+dd_Branch.value+"&SPid="+dd_OpenStock.value+"&dtFieldNm="+"openingstock"+"finyear"+"&finyear="+hid_year.value);
                
     }   
     
     
function fnPacking()
{
//    fnElements();
//    if(trimAll(txt_SerialNoType.value)==2)
//    {
//    if(trimAll(txt_Packing.value)=="0")
//    {
//    if(trimAll(txt_Packing.value)=="")
//        txt_Packing.value="";
//    }
//    else
//    {
//        txt_Packing.value=parseInt(txt_Packing.value);
//    }
//    } 
//    else
//    {
//    if(trimAll(txt_Packing.value)=="")
//        txt_Packing.value="";

//    if(fnIsValidNumber(txt_Packing.value)==false)
//        txt_Packing.value="";
//    
//    if(trimAll(txt_Packing.value)!="")
//        txt_Packing.value=parseInt(txt_Packing.value); 
//    }

}

function fnSerialnoPopup()
{
    fnElements();
    var strerrmsg = "";

   if(trimAll(txtPartnumberid.value)=="")
    strerrmsg ="Part Number\n";

    if(trimAll(txtOpeningStock.value)=="")
    strerrmsg+="Quantity \n";             
    
    if(trimAll(txt_SerialNoType.value)=="0")
    strerrmsg+="This Item not valid for Serial No \n";
    
//   if(trimAll(txt_SerialNoType.value)==2)
    if(trimAll(txt_Packing.value)=="0" || trimAll(txt_Packing.value)=="") 
        strerrmsg+="Packing \n";

    if(trimAll(txt_SerialNoType.value)!=2)
        if(trimAll(txt_Packing.value)=="")
            txt_Packing.value=0;
        else
            txt_Packing.value=parseInt(txt_Packing.value);
            
            
    if (strerrmsg !="")
    {
        alert("Enter following details\n" + strerrmsg);
        return false;
    }
    else
    {
        HidSoQty.value="";
        HidSoPack.value="";
        HidSoScale.value="";
        HidItemID.value="";
        HidPODetailID.value="";
        HidSoQty.value=txtOpeningStock.value;
        HidSoPack.value=txt_Packing.value;
        HidSoScale.value=txtUOMScale.value;
        HidItemID.value=txtItemId.value;
                
//        HidPODetailID.value=ddPOItemid.value;

        if(hid_RowStatus.value!="1")
        {
        window.showModalDialog("../General/SnoFileUploader.aspx?SessNam=OpeningStockSNoAry","#1","dialogHeight:200px; dialogWidth:300px;"+"edge: Raised; center: Yes;" + 
                           "help: No; resizable: Yes; status: No;");
         }    
         
        postBackHiddenField(ctrlBasestr+"HidSerialNo");
        //return true;
    }  
  }
  
function fnSnoAddClear()
{
    fnElements()
    pnlOpeningSTSNo=document.getElementById(ctrlBasestr+"pnlOpeningSTSNo");
    pnlOpeningSTSNo.style.display="none";    
////    if(trimAll(Item_OpenStockID.value)!=0)
////      fnclearCtrl();      
//      
//    postBackHiddenField(ctrlBasestr+"HidSerialGridClear");
}


 function fnSnoAdd()
        {
            fnElements();
            var grdOpeningSTSNo=document.getElementById(ctrlBasestr+"grdOpeningSTSNo");
            var strerrmsg="";
            var txtSerialNoQty="0.00";
            if(grdOpeningSTSNo!=null)
             {
              for(inti=0;inti<=grdOpeningSTSNo.rows.length-2;inti++)
               {
                if((inti + 2) < 10)
                    strPrefix = "grdOpeningSTSNo_ctl0";
                else
                    strPrefix="grdOpeningSTSNo_ctl";

                 txt_SnoQty=document.getElementById(ctrlBasestr + strPrefix + (inti+2)+ "_txtQuantity");
                 txtSerialNoQty=parseFloat(txtSerialNoQty)+parseFloat(txt_SnoQty.value);
                }
               txtOpeningStock.value = txtSerialNoQty;
               txt_Packing.value = grdOpeningSTSNo.rows.length -1 
              }  
//            if(fnChange(1)==true)
//            {
             postBackHiddenField(ctrlBasestr+"HidSNoSessionAdd"); 
//            }
//            else
//            {
//                return false;
//            }
        }
        
        
