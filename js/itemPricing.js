
// JScript File
  var strService="itempricingservice";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
  //var ctrlstr= "THIRDLEVEL" +"_";
  var ctrlstr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_"+ "GV_IdeaGrid_ctl01_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
  var ctrlBasestrDollar=masterctrl +"$" + contentholder+"$" ;
  var pageGridStr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_";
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
//  var IUMode=false;
//  var txt_Date;

 var btn_LoadList;
  var lblMsg;
  

 function fnElements()
         {
                 
                    txtPartnumber=document.getElementById(ctrlstr+"txt_Partnumber");
                    txtItem=document.getElementById(ctrlstr+"txt_ItemName");
                    txtItemId=document.getElementById(ctrlstr+"txt_ItemID");
//                    txtcurrentDate=document.getElementById(ctrlBasestr+"txt_currentDate");
                    txtRate=document.getElementById(ctrlstr+"txt_PurRate");
                    txtDate=document.getElementById(ctrlstr+"txt_PurDate");
                    txtNewRate=document.getElementById(ctrlstr+"txt_NewPurRate");
                    txtSalesRate=document.getElementById(ctrlstr+"txt_SalesRate");
                    txtSalesDate=document.getElementById(ctrlstr+"txt_SalesDate");
                    txtNewSalesRate=document.getElementById(ctrlstr+"txt_NewSalesRate");
                    txtStockRate=document.getElementById(ctrlstr+"txt_StockRate");
                    txtStockDate=document.getElementById(ctrlstr+"txt_StockDate");
                    txtNewStockRate=document.getElementById(ctrlstr+"txt_NewStockRate");
                    gv_ID=document.getElementById(pageGridStr+"GV_IdeaGrid");
                    txtcurrentDate=document.getElementById(ctrlBasestr+"txtreqdt");
                    ddp_Branch=document.getElementById(ctrlBasestr+"ddpBranch");
                    Hid_ChangeIndex=document.getElementById(ctrlBasestr+"HidChangeIndex");
                  
                    

                  
        }
          
          function fnvalidate()
          {
               fnElements();
               var strerrmsg="";
               
               gv_ID=document.getElementById(pageGridStr+"GV_IdeaGrid");
              if(gv_ID==null)
                          strerrmsg+="Item Details\n";
                         if (gv_ID!=null)
                         {  
                             if (gv_ID.rows.length<=1)
                              strerrmsg+="Item Details\n";
                         }       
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
                                
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Item Code\n";
                        
                 if(trimAll(txtNewRate.value)=="")
                    txtNewRate.value="0"

                if(parseFloat(txtNewRate.value)==0)                        
                    strerrmsg+="New purchase Rate\n";

                if(trimAll(txtNewSalesRate.value)=="")
                    txtNewSalesRate.value="0"
                    
                if(parseFloat(txtNewSalesRate.value)==0) 
                    strerrmsg+="New Sales Rate\n";

                if(trimAll(txtNewStockRate.value)=="")
                    txtNewStockRate.value="0"
                    
                if(parseFloat(txtNewStockRate.value)==0) 
                    strerrmsg+="New Stock Rate\n";
                    if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }
            
             
               
        function fnGeneral()
        {
        }
        
        function fnChange()
        {
        
           var strerrmsg="";
           fnElements();
      
              if(trimAll(txtNewRate.value)=="") 
                        strerrmsg+="Rate\n";
                    else if(parseFloat(txtRate.value)!=0)
                       if(!fn2Decimal(txtRate.value))
                        strerrmsg+="Rate - 9999999.99 \n";
                    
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
           
//            function fnOpenPopUp()
//           {
//             fnElements();
//             window.open("../Masters/GN_ItemSearch.aspx?FormId=ItemP&datItem="+txtcurrentDate.value+"&bid="+ddp_Branch.value);
//             return true;
//           }
           
           
           function fnOpenPopUp()
     {      
            txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
            if(trimAll(txt_Date.value)=="")
            {
                alert("Enter Valid Item Pricing Date");
                return false;
            }
            //window.open("../General/GN_ItemSearch.aspx?DtNm=SessPO&DetailFieldNm=PODetailId&ModIndex=1&Dt="+txt_Date.value);
               window.open("../Search/GN_ItemPricingSearch.aspx?DtNm=SessItem&DetailFieldNm=PODetailId&chkRQ=1&ModIndex=1&Dt="+txt_Date.value);
    //        window.open("../Test/TestPanel.aspx?DtNm=SessPO&DetailFieldNm=PODetailId&ModIndex=1&Dt="+txt_Date.value);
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
                              ModeFlag=true;
                              strparam =fnconcat("Date" , OleDbTypeDBDate  , txtcurrentDate.value,1);
                              strparam +=fnconcat("Branchid" , OleDbTypeInteger  , ddp_Branch.value,1);
                              return strparam;
                              break;
                              
                        case "update":
                              return strparam;
                              break;

                        case "delete":
                              strparam=fnconcat("Date" , OleDbTypeVarChar  , txtcurrentDate.value,1);
                              return strparam;
                              break;
                         
                        case "Search":
                              return "Search.aspx?tgnm=sr_itempricing";
                              break;
                               
                        case "view":
                              return strparam;
                              break;
                              
                        case "clear":
                              strparam="";
                              return strparam;                 
                              break;

                      }
        
            }
            
//    function RequestHandlerload() 
//                {
//                
//                  Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);
//                } 
//             
//            function fnpageload()
//                {
//                      var ctrl_mode=document.getElementById(ctrlBasestr + "AMDVC_" +"ctrlmode");
//                      var  strck=ctrl_mode.value;
//                    if(strck=="1")
//                        { 
//                        var divaadd=document.getElementById("divadd");
//                        divadd.style.display ="none";
//                  
//                        var divamod=document.getElementById("divmoddel");
//                        divamod.style.display="table-cell";
//                        }
//                        strck="0";
//                }
            
              function fnFormatGrid()
           {
           }
           
//        function fnInsert(result)
//          { 
//             var lblMsg=document.getElementById("lblmsg");
//             alert(result);
////               if(!isNaN(result))
////              {
//              if(result!="-1")
//              fnDisErr("ItemPricing:" , 1, "Insertion & Updation", "Inserted & Updated" ,lblMsg );
//              else
//              fnDisErr("ItemPricing", "Insertion & Updation", "Inserted & Updated" ,lblMsg );
////              }
////               else
////              lblMsg.innerText =result;
//          }
  function fnInsert(result)
          {
              var lblMsg=document.getElementById("lblmsg");
               
              if(result== -1  ||  result==-100)
              {
               fnDisErr("ItemPricing", result, "Updation", "Updated",lblMsg  );
               }
               else
               {
                    if(result=="1")
                      {
                      fnDisErr("ItemPricing", result, "Updation", "Updated",lblMsg  );
                     }
                 else
                      lblMsg.innerText=result;
              }
            
          }
        function fnUpdate(result)
          {
        
              var lblMsg=document.getElementById("lblmsg");
              if(!isNaN(result))
              {
              if(result!="-1")
              fnDisErr("ItemPricing:" , 1, "Updation", "Updated" ,lblMsg );
              else
              fnDisErr("ItemPricing", "Updation", "Updated" ,lblMsg );
              }
              else
              lblMsg.innerText =result;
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
//                    txtItemId.value="";
//                    txtItem.value="";
                    txtcurrentDate.value=fnRetLocalDt();
//                    txtRate.value="";
//             
//                    txtNewRate.value="";
//                    txtSalesRate.value="";
//                    txtSalesDate.value="";
//                    txtNewSalesRate.value="";
//                    txtStockRate.value="";
//                    txtStockDate.value="";
//                    txtNewStockRate.value="";
              
                    
                    if(ModeFlag==true)
                    {
                    txtDate.disabled=true;
                    ddp_Branch.disabled=true;
                 
                    if (gv_ID!=null) 
                       {         
                      for(i=0;i<gv_ID.rows.length;i++)
                       {
                       gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
                       gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
                        }
                          gv_ID.disabled=true;
                       }
                   btn_LoadList=document.getElementById("IdeatecTransaction_ContentPlaceHolder1_btnLoadList");
                   btn_LoadList.style.display="none";

//                    var divaadd=document.getElementById("divadd");
//                    divaadd.style.display="table-cell";
//                    var divamod=document.getElementById("divmoddel");
//                    divamod.style.display="none";
                                                   
                  GridBtnAdd =document.getElementById(pageGridStr + "GridView_btnAdd");
                  if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                   GridBtnUpdate =document.getElementById(pageGridStr + "GridView_btnUpdate");
                   if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="table-cell";
                 GridBtnClear=document.getElementById(pageGridStr + "btnClear");
                  if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
              }
              else
              {
                postBackHiddenField(ctrlBasestr+"hidSessclr");
//                 GridBtnAdd =document.getElementById(pageGridStr + "GridView_btnAdd");
//                 GridBtnAdd.style.display="none";
//                 GridBtnUpdate =document.getElementById(pageGridStr + "GridView_btnUpdate");
//                 GridBtnUpdate.style.display="table-cell";
//                 GridBtnClear=document.getElementById(pageGridStr + "btnClear");
//                 GridBtnClear.style.display="none";
              
              }
                 
             }
            
            function fnchange()
            {
            //fnElements();
//            alert("tset");
             postBackHiddenField(ctrlBasestr+"hidSessclr");
            }
            
            
            
                function fnGeneral()
            {
               fnElements();
            //   txtcurrentDate.value =fnRetLocalDt();
            }
                
                
                function fnView(result)
                {
//                    if(result !="-1")
//                    {
//                        var strArray = result.split("~");
//                        txtItem.value=strArray[1];
//                            
//                        txtRate.value=strArray[2];
//                        txtDate.value=strArray[0];
//                        txtSalesRate.value=strArray[3];
//                        txtSalesDate.value=strArray[0];
//                        txtStockRate.value=strArray[4];
//                        txtStockDate.value=strArray[0];
////                        
//                    }
//                    else
//                    {
//                        txtItem.value="";
//                        txtItemId.value="";
//                        txtRate.value="";
//                        txtDate.value="";
//                    }
             
               
       
                }
                  function fnRetClear(result)
                  { 
                    
                       
                  } 
                
                 
                 function fnSelectItem()
                   {
                     var strerrmsg="";
                     fnElements();
                    
                     if(ddp_Branch.value=="-1")
                       strerrmsg+="Branch\n";
                    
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
                         Hid_ChangeIndex.value="1";
                         postBackHiddenField('IdeatecTransaction$ContentPlaceHolder1$HiddenSecondLevel');
                         return true;
                     }    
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
                        
                        if(ddp_Branch.value=="-1")
                            alert("Branch");
                        
                        if(ddp_Branch.value!="-1")
                        {
                           Hid_ChangeIndex.value="2";
                           postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
                            return true;

                        }
                      return false;
                    }
                    
                    
          