// JScript File
  var strService="PhysicalST";
  var masterctrl="IdeatecTransaction";
  var contentholder="ContentPlaceHolder1";
 // var ctrlstr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_";
    var ctrlstr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_"+ "GV_IdeaGrid_ctl01_";
  var ctrlBasestr=masterctrl +"_" + contentholder+"_"  ;
   var pageGridStr=masterctrl +"_" + contentholder+"_" + "SECONDLEVEL" +"_";
  var txtPartnumber;
  var txtItem;
  var txtItemId;
  var txtuom;
  var Item_OpenStockID;
  var txtPhysical;
  var ddp_Branch;
  var ddp_PhyStock;
  var lblMsg;
  var grdload;
  var txt_Date;
  var Hid_ChangeIndex;
  var txtItemPhysicalStockID;
  var hid_year;
  var txtUOMScale;
  var hid_Date;
  var ModeF="";
//  var txt_Discnt;
 
 function fnElements()
         {
     
                    txtPartnumber=document.getElementById(ctrlstr+"txt_Partnumber");
                    txtItem=document.getElementById(ctrlstr+"txt_Item");
                    txtPhysical=document.getElementById(ctrlstr+"txt_Physical");
                    txtItemId=document.getElementById(ctrlstr+"txt_ItemId");
                    txtuom=document.getElementById(ctrlstr+"txt_uom");
                    gv_ID=document.getElementById(pageGridStr+"GV_IdeaGrid");
                    ddp_Branch=document.getElementById(ctrlBasestr+"ddpBranch");
                    ddp_PhyStock=document.getElementById(ctrlBasestr+"ddpPhyStock");
                    
                    txt_Date=document.getElementById(ctrlBasestr+"txtreqdt");
                    Hid_ChangeIndex=document.getElementById(ctrlBasestr+"HidChangeIndex");
                    txtItemPhysicalStockID=document.getElementById(ctrlstr+"txt_ItemPhysicalStockID");
                    hid_year=document.getElementById(ctrlBasestr+"hidyear");
                    hid_Date=document.getElementById(ctrlBasestr+"hidDate");
                    txtUOMScale=document.getElementById(ctrlstr+"txt_UOMScale");
                    
          }
          
          function fnvalidate()
          {
                    
                    var strerrmsg="";
                    fnElements();
                    
                    fnBranchStockValidate();
                       
                     if(trimAll(hid_Date.value)!="" && trimAll(txt_Date.value)!="" ) 
                        if(fnCompareDt(txt_Date.value,hid_Date.value)==1)
                            strerrmsg+="Physical Stock Date should be Less than or Equal to Current Date\n";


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
                    
                     if(trimAll(txtPartnumber.value)=="") 
                        strerrmsg+="Part Number\n";
                        
                     if(trimAll(txtItem.value)=="") 
                        strerrmsg+="Item \n";
                        
                     if(trimAll(txtPartnumber.value)!="") 
                     if(trimAll(txtPhysical.value)=="")
                        strerrmsg+="Stock Point\n";
                        
                        
                     if(parseFloat(txtPhysical.value)!=0)
                        txtPhysical.value=custRound(txtPhysical.value,txtUOMScale.value);
                                                                   
                     if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                    else
                        return true;
            }
        
        
        
        function fnBranchStockValidate()
            {
         
                   var strerrmsg="";
                   fnElements();
                    
                     if(ddp_Branch.value=="-1")
                       strerrmsg+="Branch\n";
                    
                    if(ddp_Branch.value!="-1")
                    if(ddp_PhyStock.value=="-1")
                       strerrmsg+="Stock Point\n";             
                     
//                    
//                                                                   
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
        
        function fnOpenPopUp()
           {
             fnElements();
             strerrmsg="";
            if(ddp_Branch.value=="-1")
                       strerrmsg="Branch\n";
                    
                    if(ddp_Branch.value!="-1")
                    if(ddp_PhyStock.value=="-1")
                       strerrmsg+="Physcial Stock\n";             
                     
//                    
                                                                   
                     if(strerrmsg!="")
                        {
                            alert("Enter Valid Data for.\n" +strerrmsg);
                            return false;
                        }
                        else
                   window.open("GN_ItemSearch.aspx?FormId=PhyStock&bid="+ddp_Branch.value+"&sid="+ddp_PhyStock.value);
                   
             
           }
        
        function CallWebMethod(methodType)
            {
          
        
                 var lblMsg=document.getElementById("lblmsg");
                 lblMsg.innerText ="";
                
                 var stractive=true;
                 var strinactive=false;
                 //alert("Hai");
                 fnElements();
     
                 var strparam="";
                  switch(methodType)
                      {    
                         case "insert": 
                               return strparam;
                               break;
                              
                         case "update":
                               ModeFlag=true;
                               strparam=fnconcat("PDate" , OleDbTypeVarChar  , txt_Date.value,1);
                               strparam += fnconcat("BranchID" , OleDbTypeVarChar , ddp_Branch.value, 1);
                               strparam += fnconcat("StockPointID" , OleDbTypeVarChar , ddp_PhyStock.value, 1);
                               strparam += fnconcat("Year" , OleDbTypeInteger  ,hid_year.value,1);
                               strparam +=fnconcat("createdby", OleDbTypeInteger , "EID", 0); 
                               
                               return strparam;
                               break;
                               
                         case "delete":
                               strparam = fnconcat("BranchID" , OleDbTypeVarChar , ddp_Branch.value, 1);
                               strparam += fnconcat("StockPointID" , OleDbTypeVarChar , ddp_PhyStock.value, 1);
                               strparam +=fnconcat("PDate" , OleDbTypeVarChar  , txt_Date.value,0);
                               return strparam;
                               break;
                         
                         case "Search":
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
//               Sys.WebForms.PageRequestManager.getInstance().add_endRequest(fnpageload);
//                } 
//            
//            function fnpageload()
//                {
//                
//                      var ctrl_mode=document.getElementById(ctrlBasestr + "AMDVC_" +"ctrlmode");
//                      var  strck=ctrl_mode.value;
//                      fnElements();
//                     if(strck=="1")
//                        { 
////                        var divaadd=document.getElementById("divadd");
////                        divadd.style.display ="none";
////                  
////                        var divamod=document.getElementById("divmoddel");
////                        divamod.style.display="table-cell";
//                        }
//                }
           
           function fnFormatGrid()
           {
           }
              function fnGeneral()
             {
               
            }
            
        function fnInsert(result)
          { 
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Physcial Stock:", 1, "Insertion", "Inserted" ,lblMsg );
               fnclear();
              
          }

        function fnUpdate(result)
          {
              var lblMsg=document.getElementById("lblmsg");
              fnDisErr("Physcial Stock:", 1, "Insertion & Updation", "Inserted & Updated" ,lblMsg );
              fn_BranchChange();
          }

        function fnDelete(result)
          {
              var lblMsg=document.getElementById("lblmsg");
              if(result!="-1")
              fnDisErr("Physcial Stock:", 1, "Deletion", "Deleted" ,lblMsg );
              else
              fnDelDisErr("Physcial Stock", "Deletion", "Deleted",lblMsg  );
          }
        
    
//        function fnclear()
//           {    
//        
//                    fnElements();
//                   if(ModeFlag==false)
//                   {
//                    txtPartnumber.value=""
//                    txtItem.value="";
//                    txtPhysical.value="0";
//                    txtItemId.value="";
//                    txtuom.value="";
//                    ModeFlag=true;
//                    ddp_Branch.value="-1";
//                    ddp_PhyStock.value="-1";
//                    postBackHiddenField(ctrlBasestr+"hidSessclr");
//                    }
//                 if(ModeFlag==true)
//                        {      
//                  for(i=0;i<gv_ID.rows.length;i++)
//                   {
//                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
//                   gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
//                    }
//                      gv_ID.disabled=true;
//                      fnusctrl_Clear();
//                     var divamod=document.getElementById("divmod");
//                        divamod.style.display="table-cell";
//            
////                    var divaadd=document.getElementById("divadd");
////                    divaadd.style.display="none";
////                    var divamod=document.getElementById("divmoddel");
////                    divamod.style.display="table-cell";
//                    
//                 GridBtnAdd =document.getElementById(pageGridStr + "GridView_btnAdd");
//                 GridBtnAdd.style.display="none";
//                 GridBtnClear=document.getElementById(pageGridStr + "btnClear");
//                 GridBtnClear.style.display="none";
//               
//             }
            
  
  
    function fnclear()
           {
                 fnElements();
                 
                if(ModeFlag==false)
                {
                    txt_Date.value=fnRetLocalDt();
                    txtPartnumber.value=""
                    txtItem.value="";
                    txtPhysical.value="0";
                    txtItemId.value="";
                    txtuom.value="";
                    //ddp_Branch.value="-1";
                    ddp_PhyStock.value="-1";
                    postBackHiddenField(ctrlBasestr+"hidSessclr");
                    ModeFlag=true;
                 }
            if(ModeFlag==true)
                {
                                       
                for(i=0;i<gv_ID.rows.length;i++)
                    {
                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-1).style.display="none";
                        gv_ID.rows(i).cells(gv_ID.rows(i).cells.length-2).style.display="none";
                    }
                gv_ID.disabled=true;
//                GridBtnAdd =document.getElementById( pageGridStr + "GridView_btnAdd");
//               if(GridBtnAdd!=null)
//                GridBtnAdd.style.display="none";
//                GridBtnClear=document.getElementById( pageGridStr + "btnClear");
//                GridBtnClear.style.display="none";

                 var  GridBtnAdd =document.getElementById( pageGridStr + "GridView_btnAdd");
                 if(GridBtnAdd!=null)
                 GridBtnAdd.style.display="none";
                 
                 var GridBtnUpdate =document.getElementById( pageGridStr + "GridView_btnUpdate");
                 if(GridBtnUpdate!=null)
                 GridBtnUpdate.style.display="none";
                 
                 var GridBtnClear=document.getElementById( pageGridStr + "btnClear");
                 if(GridBtnClear!=null)
                 GridBtnClear.style.display="none";
                 
                 
                ModeFlag=false;
                }
             }            

                
                function fnView(result)
                {
                  
             
                }
             
                
                 
                 function fnSelectItem()
                   {

                      if(fnBranchStockValidate())
                      {
                      if(trimAll(txtPartnumber.value)=="")
                        {  
                            alert("Enter Part Number");
                            return false;
                        }
                       Hid_ChangeIndex.value="1";
                       postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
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
//                        if(ddp_Branch.value!="-1")
                       {
                            Hid_ChangeIndex.value="2";
                           postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
                            return true;

                        }
                      return false;
                    }
                    
                   function fn_StockPointChange(flag)
                      {
                   
                        fnElements();
                      //  if(ddp_PhyStock.selectedIndex!="-1")
                  
                           if (flag==4)
                            {
                             if(fnBranchStockValidate()==false)
                                return false;
                            }
                            Hid_ChangeIndex.value=flag;
                            postBackHiddenField(ctrlBasestr+"HiddenSecondLevel");
                            return true;
                       
                         }
        
                    
                 