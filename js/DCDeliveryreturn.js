
// JScript File
  var strService="DeliveryreturnService";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  var pageCtrlStr=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL" +"_";
  var ctrlstrgrid=masterctrl +"_" + contentholder+"_" + "THIRDLEVEL"+ "_"+"SECONDLEVEL_"+ "GV_IdeaGrid_ctl01_";
  var pageCtrlBaseStr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;

var txt_DCNO;
var txt_Date;
var txt_Reference;
var cbo_StockPoint;
var txt_Customer;
var txt_CustomerID;
var txt_Remarks;
var hid_year;
var hid_id;
var gv_ID;
var hid_cid;
var btnitem;
var hidqtyoverridable;
var hid_StockPoint;
var hid_Date;
var btnSearch;
  
    function fnservice()
           {    
                return strService;
           }
            function fnElements()
                {    
                hidqtyoverridable=document.getElementById(pageCtrlBaseStr+"hidqtyoverridable");
                txt_DCNO=document.getElementById(pageCtrlBaseStr+"txtDCNO");
                txt_Date=document.getElementById(pageCtrlBaseStr+"txtDate");
                txt_Reference=document.getElementById(pageCtrlBaseStr+"txtReference");
                cbo_StockPoint=document.getElementById(pageCtrlBaseStr+"cboStockPoint");
                txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                txt_Remarks=document.getElementById(pageCtrlBaseStr+"txtRemarks");
                hid_year = document.getElementById(pageCtrlBaseStr + "hidYear");
                hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
                hid_cid=document.getElementById(pageCtrlBaseStr+"hidcid");
                gv_ID=document.getElementById(pageCtrlStr+"GV_IdeaGrid");
                btnitem=document.getElementById(ctrlstrgrid+"btn_InvNo");
                hid_StockPoint=document.getElementById(pageCtrlBaseStr+"hidStockPoint");
                hid_Date = document.getElementById(pageCtrlBaseStr + "hiddate");
                btnSearch = document.getElementById(pageCtrlBaseStr + "btnSearch");
                hidSessionId = document.getElementById(pageCtrlBaseStr + "hidGID");
                }
          function fnvalidate()
       
            {
              
              var strerrmsg="";
              if(fnRestrictSplChars()==false)
              return false;
              fnElements();
                     
  

                   if(trimAll(txt_CustomerID.value)=="") 
                        strerrmsg+="Customer \n";
                        
                                                                   
                    if(cbo_StockPoint.value=="-1") 
                        strerrmsg+="StockPoint \n";
                    
                    if(trimAll(txt_Date.value)=="") 
                        strerrmsg+="Date \n";
                        
                    if(gv_ID.rows.length<=1 || gv_ID==null )
                       strerrmsg+="Delivery Return Details To The Grid\n";
                    
                    if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                    if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                        strerrmsg+="Date should be Less than or Equal to Current Date\n";
                    else
                    {
                        var strErrdt=fnChkFinDate(txt_Date.value,"Delivery Return");
                        if(strErrdt!="1")
                         strerrmsg +=strErrdt;
                    }
                                                          
                   var tc= txt_Remarks.value.length
                   if(trimAll(txt_Remarks.value)!="")
                   if(tc>1000) 
                        strerrmsg+="Remarks length with in 1000 Characters\n";
                   
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
     
          }
           function CallWebMethod(methodType)
            {
                 lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                 var stractive=true;
                 var strinactive=false;
                 
                 fnElements();
                 
                                  
                 var strparam="";
                 
                  switch(methodType)
                      {
                          case "insert":
                             
                                if(updateChecking()==true) 
                                {
                                ModeFlag=true;
                                strparam = fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("SYear" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("SDate" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , txt_CustomerID.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
//                                strparam += fnconcat("CreatedExecutiveID" , OleDbTypeInteger  ,"EID",0);
                                                                                                                                                                                                    
                                return strparam + "^" + hidqtyoverridable.value + "^" + hidSessionId.value;
                                break;
                                }
                                  else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                                                      
                        case "update":
                                if(updateChecking()==true) 
                                {
                                ModeFlag=true;
                                strparam = fnconcat("DCSaleReturnID" , OleDbTypeBigInt  ,hid_id.value,1);
                                strparam += fnconcat("BranchID" , OleDbTypeInteger  ,"BID",1);
                                strparam += fnconcat("SYear" , OleDbTypeInteger  , hid_year.value,1);
                                strparam += fnconcat("SDate" , OleDbTypeDBDate  , txt_Date.value,1);
                                strparam += fnconcat("Reference" , OleDbTypeVarChar  , txt_Reference.value,1);      
                                strparam += fnconcat("CustomerID" , OleDbTypeInteger , hid_cid.value,1);
                                strparam += fnconcat("TotalQuantity" , OleDbTypeNumeric ,"totqty",1);
                                strparam += fnconcat("TotalAmount" , OleDbTypeCurrency ,"totamt",1);
                                strparam += fnconcat("StockPointID" , OleDbTypeInteger  , cbo_StockPoint.value,1);
                                strparam += fnconcat("Remarks" , OleDbTypeVarChar  ,fnNewLineChar(txt_Remarks.value),1);
//                                strparam +=fnconcat("UpdatedDt",OleDbTypeDBDate, "dbdt", 1)
//                                strparam +=fnconcat("UpdatedBy", OleDbTypeInteger,"EID", 0)
                                
                                return strparam + "^" + hidqtyoverridable.value + "#" + hid_StockPoint.value + "^" + txt_DCNO.value + "^" + hidSessionId.value;
                               break;
                                 }
                                  else
                               {
                               alert("Update the Grid Details");
                               return "";
                                }   
                         
                        case "delete":
                              
                               ModeFlag=true;
                               strparam = fnconcat("DCSaleReturnID" , OleDbTypeBigInt  ,hid_id.value,0);
                               return strparam + "^" + txt_DCNO.value + "^" + hidSessionId.value;
                               break;
                                                                              
                          case "clear":
                              strparam = "clear" + "^" + hidSessionId.value;
                              return hidSessionId.value;
                                break;                                    
                              
                           case "Search":
                                  return "../Search/Search2005.aspx?tgnm=sr_Deliveryreturn";
                                  break;
                            
                           case "print":
                               window.open("../Reports/RP_DCSalesReturn.aspx?DCSaleReturnID="+hid_id.value);
                               break;
                               
                            case "Report":
                                window.open("../Reports/RP_DcSalesReturnReg.aspx");
                                  break;
                               
                      }
        
            }
            
            
        function fnInsert(result)
        { 
            var lblMsg=document.getElementById("lblmsg");
            var divaadd=document.getElementById("divadd");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divadd.style.display ="table-cell";
                if(result!="-1")
                fnDisErr("Delivery Return:"+result, 1, "Insertion", "Inserted" ,lblMsg );
                else
                fnDisErr("Delivery Return",result, "Insertion", "Inserted" ,lblMsg );
            }
            else
            {
                if(result.indexOf(":")!="-1")
                {
                    var sonoid= result.split(":");
                    txt_DCNO=document.getElementById(pageCtrlBaseStr+"txtDCNO");
                    if(fnIsValidNumber(sonoid[1])==true)
                    {
                        txt_DCNO.value = sonoid[1];
                        hid_id=document.getElementById(pageCtrlBaseStr+"hidid");
                        hid_id.value =  sonoid[0];
                        lblMsg.innerHTML ="<b>New  Delivery Return :"+ sonoid[1]+ " </b>  Successfully Saved."
                        fnclear();
                        fnAddctrlSetting();
                    }
                    else
                    {
                        lblMsg.innerText=result;
                        divadd.style.display ="table-cell";
                    }
                }
                else
                {
                    divadd.style.display ="table-cell";
                    lblMsg.innerText=result;
                }
            }     
        }     
              
              
        function fnUpdate(result)
        {

            
            lblMsg=document.getElementById("lblmsg");
            var divamod=document.getElementById("divmod");
            var lblAlertMsg=document.getElementById("lblAlertMsg");
                  if(lblAlertMsg!=null)
                  lblAlertMsg.innerHTML="";
            if(result== -1  ||  result==-100)
            {
                divamod.style.display="table-cell";
                fnDisErr("Delivery Return", result, "Updation", "Updated",lblMsg  );
                fnusrctrl_moddelBlock();
            }
            else
            {
                if(result>=1)
                {
                    fnDisErr("Delivery Return", result, "Updation", "Updated",lblMsg  );
                    fnctrlSetting();
                }
                else
                {
                    if(result.indexOf(",")!="-1")  //Stock Success - Item Deletion Checking 
                    {
                        if(fnIsValidNumber(result)==true) 
                        {
                            var arRetData = new Array();
                            arRetData= result.split(",");
                            if(arRetData[0]=VOUCHERRELOAD)
                            lblMsg.innerText=arRetData[1];
                            fnclear();
                            fnAddctrlSetting();
                            return;
                        }
                        else
                        {
                            divamod.style.display="table-cell";
                            lblMsg.innerText=result;
                        }
                    }
                    else
                    {
                        divamod.style.display="table-cell";
                        lblMsg.innerText=result;
                    }
                }
            }
        }
        function fnDelete(result)
          {
            lblMsg = document.getElementById("lblmsg");
            if (result.includes("already deleted")) {
                lblMsg.innerHTML = result
                return;
            }
                 fnDelDisErr("Delivery Return:", result, "Deletion", "Deleted",lblMsg);
          }
        
        
         function fnclear()
           {    
           
             fnElements();
             fnGetGridElements();
            if(ModeFlag==false) 
                   {
                    txt_DCNO.value="";
                    txt_Date.value=hid_Date.value;
                    txt_Reference.value=""; 
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customer.disabled=false;
                    txt_Customer_ID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                    txt_Customer_ID.disabled=false;
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                    txt_CustomerID.disabled=false;
                    txt_Customer.value="";
                    txt_CustomerID.value="";
               //     cbo_StockPoint.value="-1";
                    cbo_StockPoint.disabled = false;
                    if(btnSearch!=null)
                        btnSearch.style.display="table-cell";
                    txt_Remarks.value="";
                    hid_id.value="0";
                    hid_cid.value = "";
                    btn_SerialNo.disabled = false;
                    postBackHiddenField(pageCtrlBaseStr + "hid_SessClear");
                    postBackHiddenField(pageCtrlBaseStr + "HidSTkClear");
                    }
                if(ModeFlag==true) 
                {
                    btn_NoItem=document.getElementById(Gridctrlstr+"btn_NoItem");
                    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
                    txt_Customer.disabled=true;
                    txt_Customer_ID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_lstitems");
                    txt_Customer_ID.disabled=true;
                    txt_CustomerID=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
                    txt_CustomerID.disabled = true;
                    btn_SerialNo.disabled = true;
                    if(btnSearch!=null)
                        btnSearch.style.display = "none";
                    if(btn_NoItem!=null)
                        btn_NoItem.style.display="none";
                    cbo_StockPoint.disabled=true;
////                   btnitem.style.display="none";
                   for(i=0;i<gv_ID.rows.length;i++)
                   {
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-1].style.display="none";
                   gv_ID.rows[i].cells[gv_ID.rows[i].cells.length-2].style.display="none";
                    }
                      gv_ID.disabled=true;

////                 btnitem.style.display="none";
              
                   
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
                 
                 fnusctrl_Clear();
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
                        var strData =hid_GridFormat.value //"4$C$0~5$U$1~8$C$1";
                            fnFormatIdeaGrid(pageCtrlStr+"GV_IdeaGrid",strData,hid_MaxUomScale.value);
                    }
                }
               var hidActiveCtrlColorReQ =document.getElementById(masterctrl + "_" + contentholder + "_" + "GridColor_hid_ActiveCtrlColorReQ");
               if(hidActiveCtrlColorReQ.value=="1")
                    fn_SetCtrlColors();
                
                fncolorgrid();
                ctrlColor();
                fnload(1);
            }
         
          
            function fnGeneral()
               {
               }
 
           
            function fnOpenPopUp()
            {
                var strerrmsg="";
               fnElements();

                if(trimAll(txt_CustomerID.value)=="") 
                    strerrmsg+="Customer \n";  
                                      
                if(trimAll(txt_Date.value)=="")
                    strerrmsg+="Delivery Return Date\n";

                if(strerrmsg!="")
                {
                    alert("Enter Valid Data for.\n" +strerrmsg);
                    return false;
                }
                window.open("../Search/GN_DCSaleReturn_SonoSearch.aspx?DtNm=SessDCSalesRet&tgnm=sr_Deliveryreturn&dtfieldnm=DCSItem_DetailId_id&pkfieldnm=IA06__DCSItem_DetailId_id&uomscale=IA13__Uomscale&CustomerID="+txt_CustomerID.value);
            }


function fnCustomerSearch(flag)
  {
     if(flag==1)
     window.open("../General/GN_CustomerPopup.aspx?pathflag=1"); 
     if(flag==2)
     window.open("../Masters/Customer.aspx?popup=1"); 
     if(flag==3)
     window.open("../Masters/Item.aspx?popup=1"); 
  }
  
  function fncustomerAssign(result)
  {
    var strCustomerid= result.split(":");
    hid_customerid=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id");
    txt_Customer=document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_txtsearch");
    hid_customerid.value=strCustomerid[0];
    txt_Customer.value=strCustomerid[1];
    fncustomerselected();
  }
  
  
  function fncustomerselected()
  {
        fnElements();
        fnclearCtrl();
        document.getElementById(Gridctrlstr+"txt_BillNo_txtsearch").value="";
        document.getElementById(Gridctrlstr+"txt_BillNo_id").value="";
       
    if (gv_ID!=null)
   {  
        if (gv_ID.rows.length > 1)
        {
                    postBackHiddenField(pageCtrlBaseStr+'hid_SessClear');
                    hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
           
        }   
        else
        {
            hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value;
        }
    
   }
       hid_customerid.value = document.getElementById(pageCtrlBaseStr+"usrctrlCustomer_id").value; 
       postBackHiddenField(pageCtrlBaseStr+'hid_SessClear');
   

}



 function fnclearCtrl()
          {
            fnGetGridElements();
            txt_PartNumber.value="";
            txt_Item.value="";
            txtRate.value="";
            txtQty.value="";
            txtuom.value="";
            txtAmount.value="";
            txt_Packing.value ="";
            txt_SerialNoName.value="";
            txt_SORef.value="";
          }
          
          
          
          
        function fnclearCtrl1()
        {
            fnGetGridElements();
            txt_Item.value="";
            txtRate.value="";
            txtQty.value="";
            txtuom.value="";
            txtAmount.value="";
            txt_Packing.value ="";
            txt_SerialNoName.value="";
        }
        
        
        
         function updateChecking()
            {
              fnGetGridElements();
              if(trimAll(txt_Item.value)=="")
              return true;
              else
              return false;
            }
            
     function fnStockPointChanged(){                        
            postBackHiddenField("IdeatecTransaction_ContentPlaceHolder1_hid_SessClear");
      }